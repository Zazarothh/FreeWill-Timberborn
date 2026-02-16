using FreeWill.Core;
using HarmonyLib;
using Timberborn.Reproduction;

namespace FreeWill.Patches
{
    [HarmonyPatch]
    public static class BreedingPatches
    {
        [HarmonyPrefix]
        [HarmonyPatch(typeof(ProcreationHouse), "CheckProcreationChance")]
        public static bool CheckProcreationChance_Prefix(ref bool __result)
        {
            if (FreeWillSettings.Instance == null ||
                !FreeWillSettings.Instance.GuaranteedBreeding.Value)
                return true;

            __result = true;
            return false;
        }

        [HarmonyPrefix]
        [HarmonyPatch(typeof(ProcreationHouse), "CanProcreate")]
        public static bool CanProcreate_Prefix(ref bool __result)
        {
            if (FreeWillSettings.Instance == null ||
                !FreeWillSettings.Instance.GuaranteedBreeding.Value)
                return true;

            __result = true;
            return false;
        }
    }
}
