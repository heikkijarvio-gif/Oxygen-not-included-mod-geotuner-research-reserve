using System;
using System.Runtime.CompilerServices;
using HarmonyLib;
using KMod;

namespace GeotunerResearchReserve
{
    public sealed class Mod : UserMod2 { }

    [HarmonyPatch(typeof(GeoTuner), "InitializeStates")]
    internal static class GeoTunerStatesPatch
    {
        private static void Postfix(GeoTuner.OperationalState ___operational)
        {
            var broadcasting = ___operational.geyserSelected.broadcasting;
            broadcasting.Update("Research reserve", ResearchReserve.Update);
            broadcasting.Exit(ResearchReserve.Stop);
        }
    }

    internal static class ResearchReserve
    {
        private sealed class Pending
        {
            internal Geyser Target;
            internal Chore Chore;
        }

        private static readonly ConditionalWeakTable<GeoTuner.Instance, Pending> Jobs =
            new ConditionalWeakTable<GeoTuner.Instance, Pending>();

        internal static void Update(GeoTuner.Instance tuner, float dt)
        {
            var geyser = tuner.GetAssignedGeyser();
            float duration = tuner.enhancementDuration;
            float remaining = GeoTuner.GetRemainingExpiraionTime(tuner);
            bool ready = geyser != null && duration > 0f && remaining > 0f &&
                remaining <= duration && tuner.operational.IsOperational &&
                GeoTuner.WorkRequirementsMet(tuner);

            Pending pending;
            if (Jobs.TryGetValue(tuner, out pending))
            {
                if (!ready || pending.Target != geyser || pending.Chore == null ||
                    pending.Chore.provider == null)
                {
                    Stop(tuner);
                }
                else
                {
                    return;
                }
            }

            if (!ready)
                return;

            pending = new Pending { Target = geyser };
            Jobs.Add(tuner, pending);
            try
            {
                pending.Chore = new WorkChore<GeoTunerWorkable>(
                    Db.Get().ChoreTypes.Research, tuner.workable,
                    on_complete: chore => Complete(tuner, pending, chore));
            }
            catch
            {
                Jobs.Remove(tuner);
                throw;
            }
        }

        private static void Complete(GeoTuner.Instance tuner, Pending pending, Chore chore)
        {
            Pending current;
            if (!Jobs.TryGetValue(tuner, out current) || current != pending)
                return;

            Jobs.Remove(tuner);
            float duration = tuner.enhancementDuration;
            float remaining = GeoTuner.GetRemainingExpiraionTime(tuner);
            if (tuner.GetAssignedGeyser() != pending.Target || !tuner.operational.IsOperational ||
                duration <= 0f || remaining <= 0f || remaining > duration ||
                !GeoTuner.WorkRequirementsMet(tuner))
                return;

            // Match the vanilla research completion cost, then bank one charge.
            tuner.storage.ConsumeAllIgnoringDisease();
            tuner.sm.expirationTimer.Set(Math.Min(remaining + duration, 2f * duration), tuner);
        }

        internal static void Stop(GeoTuner.Instance tuner)
        {
            Pending pending;
            if (!Jobs.TryGetValue(tuner, out pending))
                return;

            Jobs.Remove(tuner);
            if (pending.Chore != null && pending.Chore.provider != null)
                pending.Chore.Cancel("Geotuner reserve research stopped");
        }
    }
}
