using FreeWill.Services;
using HarmonyLib;
using Timberborn.WorkSystem;

namespace FreeWill.Patches
{
    /// <summary>
    /// Makes the global work schedule always report "working hours",
    /// since Free Will replaces time-based scheduling with wellbeing-based decisions.
    /// Falls back to vanilla schedule if the decision service failed to initialize.
    /// </summary>
    [HarmonyPatch]
    public static class WorkingHoursPatches
    {
        [HarmonyPostfix]
        [HarmonyPatch(typeof(WorkingHoursManager), nameof(WorkingHoursManager.AreWorkingHours), MethodType.Getter)]
        public static void AreWorkingHours_Postfix(ref bool __result)
        {
            if (FreeWillDecisionService.Instance != null)
                __result = true;
        }
    }
}
