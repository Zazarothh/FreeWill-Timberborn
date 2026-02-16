using System;
using System.Collections.Generic;
using FreeWill.Services;
using HarmonyLib;
using Timberborn.NeedBehaviorSystem;
using Timberborn.NeedSpecs;

namespace FreeWill.Patches
{
    [HarmonyPatch]
    public static class NeedProviderPatches
    {
        [HarmonyPostfix]
        [HarmonyPatch(typeof(DistrictNeedBehaviorService), "AddNeedBehavior",
            new Type[] { typeof(IReadOnlyList<InstantEffectSpec>), typeof(NeedBehavior) })]
        public static void AddInstant(DistrictNeedBehaviorService __instance,
            IReadOnlyList<InstantEffectSpec> effects)
        {
            for (int i = 0; i < effects.Count; i++)
                NeedProviderTracker.AddProvider(__instance, effects[i].NeedId);
        }

        [HarmonyPostfix]
        [HarmonyPatch(typeof(DistrictNeedBehaviorService), "AddNeedBehavior",
            new Type[] { typeof(IReadOnlyList<ContinuousEffectSpec>), typeof(NeedBehavior) })]
        public static void AddContinuous(DistrictNeedBehaviorService __instance,
            IReadOnlyList<ContinuousEffectSpec> effects)
        {
            for (int i = 0; i < effects.Count; i++)
                NeedProviderTracker.AddProvider(__instance, effects[i].NeedId);
        }

        [HarmonyPostfix]
        [HarmonyPatch(typeof(DistrictNeedBehaviorService), "RemoveNeedBehavior",
            new Type[] { typeof(IReadOnlyList<InstantEffectSpec>), typeof(NeedBehavior) })]
        public static void RemoveInstant(DistrictNeedBehaviorService __instance,
            IReadOnlyList<InstantEffectSpec> effects)
        {
            for (int i = 0; i < effects.Count; i++)
                NeedProviderTracker.RemoveProvider(__instance, effects[i].NeedId);
        }

        [HarmonyPostfix]
        [HarmonyPatch(typeof(DistrictNeedBehaviorService), "RemoveNeedBehavior",
            new Type[] { typeof(IReadOnlyList<ContinuousEffectSpec>), typeof(NeedBehavior) })]
        public static void RemoveContinuous(DistrictNeedBehaviorService __instance,
            IReadOnlyList<ContinuousEffectSpec> effects)
        {
            for (int i = 0; i < effects.Count; i++)
                NeedProviderTracker.RemoveProvider(__instance, effects[i].NeedId);
        }
    }
}
