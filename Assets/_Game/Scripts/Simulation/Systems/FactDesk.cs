namespace SignalState.Simulation
{
    /// <summary>Purpose: the regime's Fact Desk: a file of aired Rumours and Fabrications, a limited number of investigations each night, and what exposure costs (GDD §6.4).</summary>
    /// <remarks>Notes: rolls use the campaign's seeded SimRandom, so reloading a save never changes an exposure.</remarks>
    public static class FactDesk
    {
        /// <returns>The chance that an investigation exposes this claim (0 for a Rumour that is true).</returns>
        public static float ExposureChance(CampaignState s, SimConfig c, AiredClaim claim)
        {
            var b = c.broadcast;
            if (claim.kind == EvidenceKind.Rumour && claim.isTrue) return 0f;
            float chance = claim.kind == EvidenceKind.Fabrication ? b.factDeskFabricationChance : b.factDeskRumourChance;
            if (s.lenaInCrew) chance -= b.factDeskLenaCut;
            if (claim.lenaRecorded) chance -= c.boat.lenaStationExposureCut;
            chance -= claim.buried * b.factDeskBuryCut;
            return System.Math.Max(chance * b.factDeskChanceFactor, b.factDeskMinChance);
        }

        /// <summary>True once the Fact Desk is working: from its opening night, and never on Election Day or Count Night.</summary>
        public static bool IsOpen(CampaignState s, SimConfig c) => s.day >= c.broadcast.factDeskOpensDay && s.day < s.electionDay;

        /// <summary>True for a claim still in the file.</summary>
        public static bool InFile(AiredClaim claim) => !claim.exposed && !claim.verified && !claim.cold && !claim.retracted;

        /// <summary>Purpose: whether a Rumour aired as claim <paramref name="claimId"/> is true.</summary>
        /// <remarks>Notes: fixed by the campaign seed and the claim's id, without using the campaign's generator, so airing a Rumour never shifts any other roll.</remarks>
        public static bool RumourIsTrue(CampaignState s, SimConfig c, int claimId)
        {
            ulong x = (ulong)s.seed * 0x9E3779B97F4A7C15UL + (ulong)(claimId + 1) * 0xBF58476D1CE4E5B9UL;
            x ^= x >> 31; x *= 0x94D049BB133111EBUL; x ^= x >> 29;
            return (x % 10000UL) / 10000f < c.broadcast.rumourTrueChance;
        }

        /// <summary>Purpose: tonight's investigations: the most-heard claims in the file get one roll each; a claim that survives, or waits too long, goes cold.</summary>
        /// <param name="extraChecks">Extra investigations from the regime pressing the Fact Desk.</param>
        /// <returns>Number of claims exposed.</returns>
        public static int RunChecks(CampaignState s, SimConfig c, SimRandom rng, int extraChecks = 0)
        {
            if (!IsOpen(s, c)) return 0;
            var b = c.broadcast;
            int exposed = 0;
            for (int n = b.factDeskChecksPerNight + extraChecks; n > 0; n--)
            {
                AiredClaim pick = null;
                foreach (var claim in s.claims)
                {
                    if (!InFile(claim) || claim.lastCheckedDay == s.day) continue;
                    // The claim the most households heard; the newest wins a tie.
                    if (pick == null || claim.households.Length > pick.households.Length || (claim.households.Length == pick.households.Length && claim.id > pick.id)) pick = claim;
                }
                if (pick == null) break;
                float chance = ExposureChance(s, c, pick);
                pick.lastCheckedDay = s.day;
                if (chance > 0f && rng.Chance(chance)) { Expose(s, c, pick); exposed++; }
                // Hardline: a survivor is kept for one more roll on a later night. A true Rumour is simply dropped.
                else if (chance > 0f && b.factDeskReopenSurvivors && !pick.reopened) pick.reopened = true;
                else pick.cold = true;
            }
            // Claims nobody got to in time. Nights are counted from the airing, or from the opening night for claims aired before it.
            if (b.factDeskColdAfterNights >= 0)
                foreach (var claim in s.claims)
                    if (InFile(claim) && s.day - System.Math.Max(claim.dayAired, b.factDeskOpensDay) + 1 >= b.factDeskColdAfterNights) claim.cold = true;
            return exposed;
        }

        /// <summary>Purpose: take back the Support the claim gave, cost those households Trust, cost Integrity, and log the rebuttal.</summary>
        public static void Expose(CampaignState s, SimConfig c, AiredClaim claim)
        {
            claim.exposed = true;
            for (int i = 0; i < claim.households.Length; i++)
            {
                var h = s.households[claim.households[i]];
                h.support = SimMath.ClampSupport(h.support - claim.supportGiven[i] * c.broadcast.exposureBacklash);
                h.trust = SimMath.Clamp100(h.trust - c.broadcast.exposureTrustLoss);
                h.lastReason = "State radio exposed a Lantern " + (claim.kind == EvidenceKind.Fabrication ? "lie" : "rumour");
            }
            s.integrity = SimMath.Clamp100(s.integrity - c.broadcast.integrityExposed);
            s.log.Add($"FACT DESK: state radio mocks a Lantern {claim.kind.ToString().ToLowerInvariant()} aired on day {claim.dayAired}.");
            s.log.Add("FACT DESK: " + Rebuttal(claim));
        }

        /// <summary>Purpose: withdraw a claim on air (the Correction card, GDD §6.4): it leaves the file; the households in range lose the Support it gave them, and no more, and gain a little Trust; Integrity rises.</summary>
        /// <param name="inRange">Ids of the households the correction reaches.</param>
        /// <returns>The Support change per household of <paramref name="inRange"/> (zero for one the claim never reached).</returns>
        public static float[] Retract(CampaignState s, SimConfig c, AiredClaim claim, System.Collections.Generic.IReadOnlyList<int> inRange)
        {
            var change = new float[inRange.Count];
            for (int i = 0; i < inRange.Count; i++)
            {
                int at = System.Array.IndexOf(claim.households, inRange[i]);
                if (at < 0) continue;
                var h = s.households[inRange[i]];
                float before = h.support;
                h.support = SimMath.ClampSupport(h.support - claim.supportGiven[at]);
                h.trust = SimMath.Clamp100(h.trust + c.broadcast.retractTrust);
                h.lastReason = "Lantern Radio corrected itself on air";
                change[i] = h.support - before;
            }
            claim.retracted = true;
            s.integrity = SimMath.Clamp100(s.integrity + c.broadcast.integrityRetracted);
            s.log.Add($"CORRECTION: Lantern Radio withdrew a {claim.kind.ToString().ToLowerInvariant()} aired on day {claim.dayAired}.");
            return change;
        }

        /// <summary>Purpose: a Fact broadcast buries every claim in the file on the same issue that reached one of the same constituencies (GDD §6.4).</summary>
        /// <returns>How many claims were buried a step.</returns>
        public static int Bury(CampaignState s, int issue, int localIssue, System.Collections.Generic.IReadOnlyList<int> reached)
        {
            var heard = new System.Collections.Generic.HashSet<int>();
            foreach (int id in reached) heard.Add(s.households[id].constituency);
            int buried = 0;
            foreach (var claim in s.claims)
            {
                if (!InFile(claim) || claim.localIssue != localIssue || (localIssue < 0 && claim.issue != issue)) continue;
                bool same = false;
                foreach (int id in claim.households) if (heard.Contains(s.households[id].constituency)) { same = true; break; }
                if (same) { claim.buried++; buried++; }
            }
            return buried;
        }

        /// <returns>The claim with this id, or null.</returns>
        public static AiredClaim Find(CampaignState s, int claimId)
        {
            foreach (var claim in s.claims) if (claim.id == claimId) return claim;
            return null;
        }

        // Marr's Fact Desk voice: dry, amused, never shouting (Bible Part 10). Picked by claim id so replays match.
        private static readonly string[] Mockery =
        {
            "\"Our friends on the pirate wavelength said, and I quote, '{0}'. We checked. Goodnight.\"",
            "\"'{0}.' A lovely story. The ledgers tell a duller one, and the ledgers are open to all.\"",
            "\"The Lantern would like you to believe '{0}'. The Lantern would like a great many things.\"",
            "\"Tonight's correction: '{0}' is untrue. Tomorrow's will be, too, I expect.\"",
        };

        /// <summary>Purpose: the state radio's mocking rebuttal line for an exposed claim (shown in telegrams and the newspaper).</summary>
        public static string Rebuttal(AiredClaim claim)
        {
            string said = string.IsNullOrEmpty(claim.text) ? "the island is being robbed" : claim.text;
            return string.Format(Mockery[(claim.id & 0x7fffffff) % Mockery.Length], said);
        }
    }
}
