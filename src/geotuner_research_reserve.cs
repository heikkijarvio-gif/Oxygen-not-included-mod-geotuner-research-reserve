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

    [HarmonyPatch(typeof(GeoTuner), "TriggerSoundsForGeyserChange")]
    internal static class GeoTunerSoundsPatch
    {
        private static bool Prefix(GeoTuner.Instance smi)
        {
            var geyser = smi.GetAssignedGeyser();
            if (geyser == null)
                return true;

            // Harmony can initialize GeoTuner before the game's sound table loads.
            // Resolve missing cached paths once the sound is actually needed.
            switch (geyser.configuration.geyserType.shape)
            {
                case GeyserConfigurator.GeyserShape.Liquid:
                    if (string.IsNullOrEmpty(GeoTuner.liquidGeyserTuningSoundPath))
                        GeoTuner.liquidGeyserTuningSoundPath = GlobalAssets.GetSound("GeoTuner_Tuning_Geyser");
                    return !string.IsNullOrEmpty(GeoTuner.liquidGeyserTuningSoundPath);
                case GeyserConfigurator.GeyserShape.Gas:
                    if (string.IsNullOrEmpty(GeoTuner.gasGeyserTuningSoundPath))
                        GeoTuner.gasGeyserTuningSoundPath = GlobalAssets.GetSound("GeoTuner_Tuning_Vent");
                    return !string.IsNullOrEmpty(GeoTuner.gasGeyserTuningSoundPath);
                case GeyserConfigurator.GeyserShape.Molten:
                    if (string.IsNullOrEmpty(GeoTuner.metalGeyserTuningSoundPath))
                        GeoTuner.metalGeyserTuningSoundPath = GlobalAssets.GetSound("GeoTuner_Tuning_Volcano");
                    return !string.IsNullOrEmpty(GeoTuner.metalGeyserTuningSoundPath);
                default:
                    return true;
            }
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
