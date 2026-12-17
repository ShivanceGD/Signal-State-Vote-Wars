namespace SignalState.Simulation
{
    /// <summary>Purpose: the regime's nightly check of aired Rumours and Fabrications, and the exposure backlash (GDD §6.4).</summary>
    /// <remarks>Notes: rolls use the campaign's seeded SimRandom, so reloading a save never changes an exposure.</remarks>
    public static class FactDesk
    {
        /// <returns>The chance tonight that the regime exposes this claim.</returns>
        public static float ExposureChance(CampaignState s, SimConfig c, AiredClaim claim)
        {
            var b = c.broadcast;
            int age = s.day - claim.dayAired;
            if (b.factDeskStopAfterDays >= 0 && age > b.factDeskStopAfterDays) return 0f;
            float chance = b.factDeskBase + b.factDeskPerDay * age + (s.lenaInCrew ? 0f : b.factDeskNoLena);
            if (claim.lenaRecorded) chance -= c.boat.lenaStationExposureCut;
            chance = SimMath.Clamp(chance, 0f, b.factDeskMax);
            if (claim.kind == EvidenceKind.Rumour) chance *= b.factDeskRumourFactor;
            return chance;
        }

        /// <summary>Purpose: check every unexposed claim once; expose the ones that fail.</summary>
        /// <param name="extraChecks">Extra checks from the regime's "expose a claim" move.</param>
        /// <returns>Number of claims exposed.</returns>
        public static int RunChecks(CampaignState s, SimConfig c, SimRandom rng, int extraChecks = 0)
        {
            int exposed = 0;
            for (int pass = 0; pass <= extraChecks; pass++)
                foreach (var claim in s.claims)
                {
                    if (claim.exposed || claim.verified) continue;
                    if (rng.Chance(ExposureChance(s, c, claim)))
                    {
                        Expose(s, c, claim);
                        exposed++;
                    }
                }
            return exposed;
        }

        /// <summary>Purpose: reverse the claim's Support at the backlash rate, cost Integrity, and log the rebuttal.</summary>
        public static void Expose(CampaignState s, SimConfig c, AiredClaim claim)
        {
            claim.exposed = true;
            for (int i = 0; i < claim.households.Length; i++)
            {
                var h = s.households[claim.households[i]];
                h.support = SimMath.ClampSupport(h.support - claim.supportGiven[i] * c.broadcast.exposureBacklash);
                h.lastReason = "State radio exposed a Lantern " + (claim.kind == EvidenceKind.Fabrication ? "lie" : "rumour");
            }
            s.integrity = SimMath.Clamp100(s.integrity - c.broadcast.integrityExposed);
            s.log.Add($"FACT DESK: state radio mocks a Lantern {claim.kind.ToString().ToLowerInvariant()} aired on day {claim.dayAired}.");
            s.log.Add("FACT DESK: " + Rebuttal(claim));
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
