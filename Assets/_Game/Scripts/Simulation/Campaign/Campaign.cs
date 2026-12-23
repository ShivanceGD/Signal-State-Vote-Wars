using System;
using System.Collections.Generic;

namespace SignalState.Simulation
{
    /// <summary>Purpose: the one entry point to the simulation: day actions (broadcasts, influencers), the War Room night, dawn, and Election Day.</summary>
    /// <remarks>Usage: <c>Campaign.New(config, seed)</c> or <c>new Campaign(config, loadedState)</c>; the game's CampaignRunner and the balance bot both drive it.
    /// Notes: all randomness comes from <see cref="State"/>.rngState, so a saved campaign replays identically. Not thread-safe.</remarks>
    public partial class Campaign
    {
        public SimConfig Config { get; }
        public CampaignState State { get; }
        private readonly SimRandom _rng;

        public Campaign(SimConfig config, CampaignState state)
        {
            Config = config;
            State = state;
            _rng = new SimRandom((ulong)state.rngState);
        }

        /// <summary>Purpose: start a new campaign on Day 1 (the Prologue, Day 0, is a story scene).</summary>
        public static Campaign New(SimConfig config, ulong seed)
        {
            var state = IslandGenerator.Create(config, seed);
            state.day = 1;
            return new Campaign(config, state);
        }

        public bool InCustody => State.custodyDaysLeft > 0;
        public bool Hoarse => State.voice < Config.broadcast.hoarseBelow;
        public RegimeStance Stance => RegimeAI.Stance(Config, State.awareness);
        public int Act => CampaignClock.Act(Config, State);
        public int ActDistrict => CampaignClock.ActDistrict(Config, State.day);

        // ───────────────────────── Day ─────────────────────────

        /// <summary>Purpose: check whether a broadcast is allowed right now.</summary>
        /// <returns>Empty string if allowed, otherwise the reason.</returns>
        public string CanBroadcast(BroadcastPlan plan, int district)
        {
            var b = Config.broadcast;
            if (InCustody) return "Wren is in custody.";
            if (State.electionHeld) return "The election is over.";
            if (State.districts[district].lockdown) return "This area is in lockdown for the rest of the day.";
            if (plan.correctionOf >= 0)
            {
                // The Correction card (GDD §6.4): a Short broadcast that carries nothing else.
                var claim = FactDesk.Find(State, plan.correctionOf);
                if (claim == null || !FactDesk.InFile(claim)) return "That claim is no longer in the Fact Desk's file.";
                if (plan.length != BroadcastLength.Short) return "A correction is a Short broadcast.";
                if (plan.evidence.Count > 0) return "A correction carries no evidence cards.";
            }
            if (State.voice < b.voiceCost[(int)plan.length]) return "Not enough Voice.";
            if (plan.length == BroadcastLength.Long && State.voice < b.longNeedsVoice) return "Too hoarse for a Long broadcast.";
            if (plan.evidence.Count > b.maxEvidence) return $"At most {b.maxEvidence} evidence cards.";
            var need = new int[4];
            foreach (var e in plan.evidence) need[(int)e]++;
            for (int i = 0; i < 4; i++) if (need[i] > State.resources.evidence[i]) return $"No {(EvidenceKind)i} card in hand.";
            if (plan.localIssue >= 0 && !State.localIssues[plan.localIssue].discovered) return "That local issue has not been discovered.";
            if (plan.voice == VoiceSource.LocalInfluencer)
            {
                if (plan.influencer < 0 || !State.influencers[plan.influencer].won) return "That influencer has not lent their voice.";
                if (State.integrity < b.influencersRefuseBelow) return "Influencers refuse to lend their voice to a station they don't trust.";
            }
            return "";
        }

        /// <summary>Purpose: the Composer's preview: expected Support change per constituency as a range (GDD §6.1).</summary>
        /// <returns>Pairs of (min, max) average change, indexed by constituency.</returns>
        public (float min, float max)[] Preview(BroadcastPlan plan, IReadOnlyList<ReachEntry> reach, int district)
        {
            var sum = new float[State.constituencies.Count];
            var n = new int[State.constituencies.Count];
            float voiceCond = Hoarse ? Config.broadcast.hoarseMultiplier : 1f;
            float anticipation = Anticipation(district);
            var corrected = plan.correctionOf >= 0 ? FactDesk.Find(State, plan.correctionOf) : null;
            foreach (var r in reach)
            {
                var h = State.households[r.household];
                if (plan.correctionOf >= 0)
                {
                    // A correction only takes back what the claim gave.
                    int at = corrected != null ? Array.IndexOf(corrected.households, h.id) : -1;
                    if (at >= 0) sum[h.constituency] -= corrected.supportGiven[at];
                }
                else sum[h.constituency] += BroadcastResolver.SupportDelta(State, Config, h, plan, r.clarity, voiceCond, anticipation);
                n[h.constituency]++;
            }
            var result = new (float, float)[sum.Length];
            for (int i = 0; i < sum.Length; i++)
            {
                float avg = n[i] > 0 ? sum[i] / State.constituencies[i].householdCount : 0f;
                result[i] = (avg * 0.75f, avg * 1.25f); // a range, not an exact number (GDD §6.1)
            }
            return result;
        }

        /// <summary>Purpose: air a broadcast to the given households.</summary>
        /// <param name="reach">Households that can hear it and the Clarity at each.</param>
        /// <param name="district">The district Wren broadcasts from (Heat goes here).</param>
        public BroadcastResult Broadcast(BroadcastPlan plan, IReadOnlyList<ReachEntry> reach, int district)
        {
            string reason = CanBroadcast(plan, district);
            if (reason.Length > 0) return BroadcastResult.Fail(reason);

            var b = Config.broadcast;
            var s = State;
            var dist = s.districts[district];
            float voiceCond = Hoarse ? b.hoarseMultiplier : 1f;
            float anticipation = Anticipation(district);
            s.voice = SimMath.Clamp(s.voice - b.voiceCost[(int)plan.length], 0f, b.voiceMax);
            foreach (var e in plan.evidence) s.resources.evidence[(int)e]--;

            var result = new BroadcastResult { success = true, supportByConstituency = new float[s.constituencies.Count] };
            if (plan.correctionOf >= 0) return AirCorrection(plan, reach, dist, result);
            var reached = new List<int>();
            var given = new List<float>();
            float fear = BroadcastResolver.FearDelta(Config, plan.tone);
            string why = "Heard Lantern Radio on " + (plan.localIssue >= 0 ? s.localIssues[plan.localIssue].name.ToLowerInvariant() : plan.issue.ToString().ToLowerInvariant());
            foreach (var r in reach)
            {
                if (r.clarity <= 0f) continue;
                var h = s.households[r.household];
                float delta = BroadcastResolver.SupportDelta(s, Config, h, plan, r.clarity, voiceCond, anticipation);
                h.support = SimMath.ClampSupport(h.support + delta);
                h.fear = SimMath.Clamp100(h.fear + fear * r.clarity);
                h.interest = SimMath.Clamp100(h.interest + b.interestPerBroadcast);
                if (plan.OnlyTrueClaims) h.trust = SimMath.Clamp100(h.trust + b.trustPerTrueBroadcast);
                h.lastReason = why;
                h.lastBroadcastDay = s.day;
                result.supportByConstituency[h.constituency] += delta;
                reached.Add(h.id);
                given.Add(delta);
            }
            for (int i = 0; i < result.supportByConstituency.Length; i++)
                result.supportByConstituency[i] /= s.constituencies[i].householdCount;
            result.householdsReached = reached.Count;

            // Facts on the same issue bury older claims (GDD §6.4); done before this broadcast files its own.
            if (plan.evidence.Contains(EvidenceKind.Fact)) result.claimsBuried = FactDesk.Bury(s, (int)plan.issue, plan.localIssue, reached);

            // Integrity, claims for the Fact Desk, rumours and quotes (GDD §6.3, §6.4, §6.7).
            var quote = new Quote { id = s.nextQuoteId++, day = s.day, text = plan.text };
            s.quotes.Add(quote);
            int risky = 0;
            foreach (var e in plan.evidence) if (e == EvidenceKind.Rumour || e == EvidenceKind.Fabrication) risky++;
            foreach (var e in plan.evidence)
            {
                float cost = b.evidenceIntegrityCost[(int)e];
                s.integrity = SimMath.Clamp100(s.integrity - cost);
                result.integrityChange -= cost;
                if (e != EvidenceKind.Rumour && e != EvidenceKind.Fabrication) continue;
                var share = new float[given.Count];
                for (int i = 0; i < share.Length; i++) share[i] = given[i] / risky;
                int claimId = s.nextClaimId++;
                s.claims.Add(new AiredClaim { id = claimId, kind = e, dayAired = s.day, households = reached.ToArray(), supportGiven = share, text = plan.text, issue = (int)plan.issue, localIssue = plan.localIssue, lenaRecorded = IsAboard(CrewMember.Lena), isTrue = e == EvidenceKind.Rumour && FactDesk.RumourIsTrue(s, Config, claimId) });
                if (e == EvidenceKind.Rumour)
                {
                    var frontier = reached.Count > 30 ? reached.GetRange(0, 30) : reached;
                    s.rumours.Add(new RumourWave { quoteId = quote.id, nightsLeft = Config.opinion.rumourNights, supportPerStep = Config.opinion.rumourSupportPerStep, frontier = frontier.ToArray() });
                }
            }

            AddHeat(plan, dist, result);
            dist.knowsLantern = true;
            dist.lastBroadcastDay = s.day;
            dist.strongBroadcastRecently = plan.length != BroadcastLength.Short;
            s.lastBroadcastDay = s.day;
            s.broadcastsToday++;
            Sync();
            return result;
        }

        /// <summary>Purpose: air the Correction card: the claim is withdrawn (<see cref="FactDesk.Retract"/>); the broadcast still costs its Voice and draws its Heat, but moves no other opinion.</summary>
        private BroadcastResult AirCorrection(BroadcastPlan plan, IReadOnlyList<ReachEntry> reach, District dist, BroadcastResult result)
        {
            var s = State;
            var inRange = new List<int>();
            foreach (var r in reach) if (r.clarity > 0f) inRange.Add(r.household);
            float before = s.integrity;
            var change = FactDesk.Retract(s, Config, FactDesk.Find(s, plan.correctionOf), inRange);
            for (int i = 0; i < inRange.Count; i++)
            {
                var h = s.households[inRange[i]];
                h.lastBroadcastDay = s.day;
                result.supportByConstituency[h.constituency] += change[i];
            }
            for (int i = 0; i < result.supportByConstituency.Length; i++)
                result.supportByConstituency[i] /= s.constituencies[i].householdCount;
            result.householdsReached = inRange.Count;
            result.integrityChange = s.integrity - before;
            result.retracted = true;
            AddHeat(plan, dist, result);
            dist.knowsLantern = true;
            dist.lastBroadcastDay = s.day;
            s.lastBroadcastDay = s.day;
            s.broadcastsToday++;
            Sync();
            return result;
        }

        /// <summary>Purpose: the Heat a broadcast adds to its district, the DF boats it draws, Lockdown and Awareness (GDD §6.5, §10.1).</summary>
        private void AddHeat(BroadcastPlan plan, District dist, BroadcastResult result)
        {
            var b = Config.broadcast;
            var s = State;
            float heat = b.heat[(int)plan.length] * (dist.relays > 0 ? b.relayHeatShare : 1f) * HeatMultiplier;
            dist.heat = Math.Min(dist.heat + heat, b.heatMax);
            result.heatAfter = dist.heat;
            result.dfBoats = dist.heat >= b.heatTwoDfBoats ? 2 : dist.heat >= b.heatDfBoat ? 1 : 0;
            float aware = (float)Math.Floor(dist.heat / Config.regime.broadcastAwarenessHeatDivisor);
            if (dist.heat >= b.heatLockdown && !dist.lockdown) { dist.lockdown = true; aware += Config.regime.lockdownAwareness; }
            result.lockdown = dist.lockdown;
            RegimeAI.AddAwareness(s, Config, aware);

        }

        /// <summary>Purpose: Anticipation multiplier for a district after 1–2 quiet days that followed a strong broadcast (GDD §6.6).</summary>
        public float Anticipation(int district)
        {
            var d = State.districts[district];
            int quiet = State.day - d.lastBroadcastDay - 1;
            var b = Config.broadcast;
            return d.strongBroadcastRecently && quiet >= b.anticipationMinDays && quiet <= b.anticipationMaxDays ? b.anticipationMultiplier : 1f;
        }

        /// <summary>Purpose: win an influencer over in conversation; their network gets a one-off boost (GDD §5.3 step 2).</summary>
        /// <remarks>Notes: P0 rule (proposed): the influencer must already lean Lantern (Support ≥ 0).</remarks>
        public bool TryWinInfluencer(int influencer, out string reason)
        {
            var inf = State.influencers[influencer];
            reason = "";
            if (inf.won) { reason = "Already won."; return false; }
            if (inf.arrested) { reason = "They are in a regime cell."; return false; }
            if (State.households[inf.household].support < 0f) { reason = "They aren't ready to listen yet."; return false; }
            inf.won = true;
            foreach (int hh in inf.network)
            {
                var h = State.households[hh];
                h.support = SimMath.ClampSupport(h.support + Config.opinion.influencerWinBonus);
                h.lastReason = $"{inf.name} spoke up for Lantern Radio";
            }
            Sync();
            return true;
        }

        /// <summary>Purpose: a local issue was learned in conversation; it becomes an Issue card (GDD §5.2).</summary>
        public void DiscoverLocalIssue(int localIssue) => State.localIssues[localIssue].discovered = true;

        /// <summary>Purpose: add evidence cards found on foot, from quests or from crew (GDD §6.1).</summary>
        public void GainEvidence(EvidenceKind kind, int count = 1) => State.resources.evidence[(int)kind] += count;

        /// <summary>Purpose: Wren is seized by a patrol (GDD §7.3) or a gambit: custody starts tonight.</summary>
        /// <returns>Custody length in days.</returns>
        /// <remarks>Notes: while Wren is already held, a second call changes nothing and returns the days left.</remarks>
        public int Capture()
        {
            if (InCustody) return State.custodyDaysLeft;
            int days = RegimeAI.CustodyDays(State, Config);
            State.custodyDaysLeft = days;
            State.captures++;
            RegimeAI.AddAwareness(State, Config, Config.regime.captureAwareness);
            State.log.Add($"LANTERN RADIO VOICE IN CUSTODY. {days} DAYS EXPECTED.");
            return days;
        }

        /// <summary>Purpose: Lie Low instead of a full day: Awareness down, Voice fully restored (GDD §3.2).</summary>
        public NightReport LieLow()
        {
            RegimeAI.LieLow(State, Config);
            State.voice = Config.broadcast.voiceMax;
            return EndDay(true);
        }

        /// <summary>Purpose: Heat falls in real time, faster in areas Wren has left (GDD §6.5).</summary>
        /// <param name="realSeconds">Real seconds since the last call (day time only).</param>
        /// <param name="presentDistrict">The district Wren is in, or −1.</param>
        /// <remarks>Notes: a Lockdown stays for the rest of the day even when the Heat under it has fallen.</remarks>
        public void CoolHeat(float realSeconds, int presentDistrict)
        {
            var b = Config.broadcast;
            foreach (var d in State.districts)
            {
                if (d.heat <= 0f) continue;
                float perMinute = d.id == presentDistrict ? b.heatDecayPerMinute : b.heatDecayAwayPerMinute;
                d.heat = Math.Max(0f, d.heat - perMinute * realSeconds / 60f);
            }
        }

        // ───────────────────────── Night: War Room ─────────────────────────

        /// <returns>Action Points available tonight (GDD §9.1); reduced while Wren is in custody (§10.6).</returns>
        public int ActionPoints
        {
            get
            {
                var w = Config.warRoom;
                int ap = w.crewAp + Math.Min(State.resources.volunteers / w.volunteersPerAp, w.maxVolunteerAp);
                if (InCustody) ap = (int)Math.Floor(ap * Config.regime.custodyAutopilotEfficiency);
                return ap + State.extraApTonight - State.apUsedTonight;
            }
        }

        public WarRoomOutcome Order(WarRoomOrder o)
        {
            var w = Config.warRoom;
            var s = State;
            var r = s.resources;
            int k = (int)o.kind;
            if (w.apCost[k] > ActionPoints) return new WarRoomOutcome { message = "Not enough Action Points." };
            if (w.paperCost[k] > r.paper) return new WarRoomOutcome { message = "Not enough Paper." };
            if (w.partsCost[k] > r.parts) return new WarRoomOutcome { message = "Not enough Parts." };
            if (w.fundsCost[k] > r.funds) return new WarRoomOutcome { message = "Not enough Funds." };

            var outcome = new WarRoomOutcome { success = true };
            switch (o.kind)
            {
                case WarRoomActionKind.PrintLeaflets:
                    s.constituencies[o.constituency].pendingSupport += w.leafletSupport;
                    RegimeAI.AddAwareness(s, Config, Config.regime.leafletAwareness);
                    s.loudNight = true;
                    outcome.message = "Leaflets will be on doorsteps by morning.";
                    break;
                case WarRoomActionKind.BuildRelay:
                    s.districts[o.district].relays++;
                    outcome.message = "A relay tower goes up in the dark.";
                    break;
                case WarRoomActionKind.ScoutPatrols:
                    s.districts[o.district].scouted = true;
                    outcome.message = "Tomorrow's patrol routes are marked on the chart.";
                    break;
                case WarRoomActionKind.SmuggleSupplies:
                    r.fuel += w.smuggleFuel; r.paper += w.smugglePaper; r.parts += w.smuggleParts;
                    outcome.message = "Pell's run came back heavy.";
                    break;
                case WarRoomActionKind.ProtectInfluencer:
                    s.influencers[o.influencer].protectedTonight = true;
                    outcome.message = "Someone will sit up with them tonight.";
                    break;
                case WarRoomActionKind.OrganiseRally:
                    s.constituencies[o.constituency].pendingSupport += w.rallySupport;
                    s.constituencies[o.constituency].pendingInterest += w.rallyInterest;
                    RegimeAI.AddAwareness(s, Config, Config.regime.rallyAwareness);
                    s.loudNight = true;
                    outcome.message = "Word goes out: a rally tomorrow.";
                    break;
                case WarRoomActionKind.Investigate:
                    if (o.claim >= 0)
                    {
                        var claim = s.claims.Find(x => x.id == o.claim);
                        if (claim == null || claim.exposed || claim.kind != EvidenceKind.Rumour) return new WarRoomOutcome { message = "Nothing to investigate there." };
                        if (claim.isTrue)
                        {
                            claim.verified = true;
                            s.integrity = SimMath.Clamp100(s.integrity + Config.broadcast.integrityVerified);
                            outcome.message = "Lena confirmed it. The rumour stands as fact.";
                        }
                        else outcome.message = "Lena checked it. The rumour is false, and it is still in the Fact Desk's file.";
                    }
                    else
                    {
                        if (r.evidence[(int)EvidenceKind.Rumour] == 0) return new WarRoomOutcome { message = "No rumour to investigate." };
                        r.evidence[(int)EvidenceKind.Rumour]--;
                        r.evidence[(int)EvidenceKind.Fact]++;
                        outcome.message = "Lena turned a rumour into a fact.";
                    }
                    break;
                case WarRoomActionKind.Canvass:
                    outcome.poll = ElectionSystem.PollOne(s, Config, _rng, o.constituency, Config.election.canvassMargin);
                    ForConstituency(o.constituency, h => h.interest = SimMath.Clamp100(h.interest + w.canvassInterest));
                    outcome.message = $"Canvass of {s.constituencies[o.constituency].name}: Lantern {outcome.poll.lanternShare:0}% (±{outcome.poll.margin:0}).";
                    break;
                case WarRoomActionKind.RegistrationDrive:
                    if (!CampaignClock.RegisterOpen(Config, s.day)) return new WarRoomOutcome { message = "The register is closed." };
                    int added = ElectionSystem.RegistrationDrive(s, Config, o.constituency);
                    outcome.message = $"{added} more households on the register in {s.constituencies[o.constituency].name}.";
                    break;
                case WarRoomActionKind.TrainPollWatchers:
                    if (r.volunteers < w.watchersPerTraining) return new WarRoomOutcome { message = "Not enough Volunteers." };
                    r.volunteers -= w.watchersPerTraining;
                    r.pollWatchersUnassigned += w.watchersPerTraining;
                    outcome.message = $"{w.watchersPerTraining} more Poll Watchers trained.";
                    break;
                case WarRoomActionKind.FreePrisoner:
                    if (o.influencer >= 0) { s.influencers[o.influencer].arrested = false; outcome.message = "They're out, and they're angry."; }
                    else if (InCustody) { s.custodyDaysLeft = Math.Max(1, s.custodyDaysLeft - 2); outcome.message = "The crew found a lawyer. Custody shortened."; }
                    else return new WarRoomOutcome { message = "No one to free." };
                    break;
                case WarRoomActionKind.Sabotage:
                    s.districts[o.district].sabotagedUntilDay = s.day + w.sabotageDays;
                    outcome.message = "A searchlight will stay dark for a while.";
                    break;
            }
            s.apUsedTonight += w.apCost[k];
            r.paper -= w.paperCost[k];
            r.parts -= w.partsCost[k];
            r.funds -= w.fundsCost[k];
            Sync();
            return outcome;
        }

        // ───────────────────────── Night: regime turn, simulation, dawn ─────────────────────────

        /// <summary>Purpose: end the day: quiet-day check, regime turn, Fact Desk, overnight opinion changes, income, sleep, then dawn of the next day.</summary>
        public NightReport EndDay() => EndDay(false);

        /// <param name="liedLow">The day was a Lie Low day: its own Awareness drop replaces the nightly fall.</param>
        private NightReport EndDay(bool liedLow)
        {
            var s = State;
            var c = Config;
            var report = new NightReport { dayEnded = s.day };

            if (!liedLow) RegimeAI.NightlyDecay(s, c, s.broadcastsToday == 0 && !s.loudNight);

            int extraChecks = 0;
            foreach (var move in RegimeAI.ChooseMoves(s, c, _rng))
            {
                extraChecks += RegimeAI.Apply(s, c, move);
                report.regimeMoves.Add(move);
                s.log.Add(move.telegram);
            }
            report.claimsExposed = FactDesk.RunChecks(s, c, _rng, extraChecks);

            if (InCustody)
                foreach (var d in s.districts)
                    if (d.knowsLantern) ForDistrict(d.id, h => h.support = SimMath.ClampSupport(h.support - c.regime.custodySupportLossPerNight));

            OpinionSim.RunNight(s, c, _rng);

            int silent = s.day - s.lastBroadcastDay;
            if (silent >= c.broadcast.rumoursOfCaptureDays && s.lastBroadcastDay > 0)
            {
                foreach (var d in s.districts)
                    if (d.knowsLantern) ForDistrict(d.id, h => OpinionSim.AddRegimeFear(h, c.broadcast.rumoursOfCaptureFear, "State radio says Lantern Radio's voice was caught"));
                s.log.Add("STATE RADIO: 'THE PIRATE VOICE HAS BEEN SILENCED.'");
            }

            // Income from constituencies the Lantern leads (proposed, GDD §11.3).
            foreach (var con in s.constituencies)
                if (AverageSupport(con.id) > 0f) { s.resources.funds += c.warRoom.fundsPerLedSeat; s.resources.volunteers += c.warRoom.volunteersPerLedSeat; }

            s.voice = SimMath.Clamp(s.voice + (s.sleepingAboard ? c.broadcast.voiceSleepAboard : c.broadcast.voiceSleep), 0f, c.broadcast.voiceMax);
            s.shaken = false;

            string hullNote = RepairHullOvernight();
            if (hullNote.Length > 0) s.log.Add("LIGHTHOUSE: " + hullNote);

            // Dawn.
            s.day++;
            if (s.custodyDaysLeft > 0) s.custodyDaysLeft--;
            s.broadcastsToday = 0;
            s.apUsedTonight = 0;
            s.extraApTonight = 0;
            if (s.wantedDays > 0) s.wantedDays--;
            RechargeGadgets();
            s.loudNight = false;
            foreach (var d in s.districts) { d.heat = 0f; d.lockdown = false; d.scouted = false; }
            foreach (var inf in s.influencers) inf.protectedTonight = false;
            foreach (var con in s.constituencies)
            {
                if (con.pendingSupport != 0f || con.pendingInterest != 0f)
                {
                    float sup = con.pendingSupport, intr = con.pendingInterest;
                    ForConstituency(con.id, h =>
                    {
                        h.support = SimMath.ClampSupport(h.support + sup);
                        h.interest = SimMath.Clamp100(h.interest + intr);
                        h.lastReason = intr > 0 ? "Went to a Lantern rally" : "Found a Lantern leaflet on the doorstep";
                    });
                }
                con.pendingSupport = 0f;
                con.pendingInterest = 0f;
                con.curfewTomorrow = false;
            }
            if (CampaignClock.IsSunday(c, s.day))
            {
                report.newspaper = ElectionSystem.Poll(s, c, _rng, c.election.pollMargin);
                report.newspaperSeats = ElectionSystem.ProjectedSeats(report.newspaper);
                s.lastNewspaper = report.newspaper;
            }
            report.telegrams.AddRange(s.log);
            s.log.Clear();
            Sync();
            return report;
        }

        /// <summary>Purpose: Election Day: assign Poll Watchers from the plan and hold the vote (GDD §4.8–4.9).</summary>
        public ElectionResult HoldElection(ElectionDayPlan plan)
        {
            var result = ElectionSystem.Hold(State, Config, _rng, plan);
            Sync();
            return result;
        }

        public float AverageSupport(int constituency)
        {
            var con = State.constituencies[constituency];
            float sum = 0f;
            for (int i = con.firstHousehold; i < con.firstHousehold + con.householdCount; i++) sum += State.households[i].support;
            return sum / con.householdCount;
        }

        private void ForConstituency(int constituency, Action<Household> act)
        {
            var con = State.constituencies[constituency];
            for (int i = con.firstHousehold; i < con.firstHousehold + con.householdCount; i++) act(State.households[i]);
        }

        private void ForDistrict(int district, Action<Household> act)
        {
            foreach (var h in State.households) if (h.district == district) act(h);
        }

        /// <summary>Purpose: write the generator state back so a save taken now replays identically.</summary>
        private void Sync() => State.rngState = (long)_rng.State;
    }
}
