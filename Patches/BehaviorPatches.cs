using System.Reflection;
using FreeWill.Services;
using HarmonyLib;
using Timberborn.BeaverBehavior;
using Timberborn.BehaviorSystem;
using Timberborn.NeedBehaviorSystem;
using Timberborn.WorkSystem;

namespace FreeWill.Patches
{
    [HarmonyPatch]
    public static class BehaviorPatches
    {
        private static readonly MethodInfo UpdateRefuseWorkMethod =
            AccessTools.Method(typeof(WorkRefuser), "UpdateRefuseWork");

        [HarmonyPostfix]
        [HarmonyPatch(typeof(CriticalNeederRootBehavior), nameof(CriticalNeederRootBehavior.Decide))]
        public static void CriticalNeederDecide_Postfix(CriticalNeederRootBehavior __instance, Decision __result)
        {
            if (FreeWillDecisionService.Instance == null)
                return;

            if (__result.ShouldReleaseNow)
                return;

            var worker = __instance.GetComponent<Worker>();
            if (worker != null && worker.Employed)
            {
                FreeWillDebugger.LogRefusalReason(__instance,
                    "CriticalNeeder preempted Worker — forcing unemploy");
                worker.Unemploy();
            }

            // Also update RefusesWork so WorkplaceAssigner doesn't immediately re-employ
            var workRefuser = __instance.GetComponent<WorkRefuser>();
            if (workRefuser != null && !workRefuser.RefusesWork)
                UpdateRefuseWorkMethod?.Invoke(workRefuser, null);
        }

        [HarmonyPrefix]
        [HarmonyPatch(typeof(WorkerRootBehavior), nameof(WorkerRootBehavior.Decide))]
        public static bool Decide_Prefix(WorkerRootBehavior __instance)
        {
            if (FreeWillDecisionService.Instance == null)
                return true;

            var workRefuser = __instance.GetComponent<WorkRefuser>();
            if (workRefuser != null)
                UpdateRefuseWorkMethod?.Invoke(workRefuser, null);

            FreeWillDebugger.LogDecideState(__instance);

            return true;
        }

        [HarmonyPostfix]
        [HarmonyPatch(typeof(WorkRefuser), "ShouldRefuseWork")]
        public static void ShouldRefuseWork_Postfix(WorkRefuser __instance, ref bool __result)
        {
            if (__result) return;

            var decisionService = FreeWillDecisionService.Instance;
            if (decisionService == null) return;

            var behaviorManager = __instance.GetComponent<BehaviorManager>();
            if (behaviorManager != null &&
                (behaviorManager.IsRunningBehavior<NeedBehavior>() ||
                 behaviorManager.IsRunningBehavior<EssentialNeedBehavior>()))
            {
                __result = true;
                FreeWillDebugger.LogRefusalReason(__instance, "NeedBehavior currently running");
                return;
            }

            if (!decisionService.ShouldBeaverWork(__instance))
            {
                __result = true;
                FreeWillDebugger.LogRefusalReason(__instance, decisionService.GetRefusalDetail(__instance));
            }
        }

        [HarmonyPrefix]
        [HarmonyPatch(typeof(BeaverNeedBehaviorPicker), "ItIsTimeForEssentialAction")]
        public static bool ItIsTimeForEssentialAction_Prefix(
            ref bool __result,
            float essentialActionPoints,
            AppraisedAction nonEssentialAction)
        {
            if (FreeWillDecisionService.Instance == null)
                return true;

            // At night: always pick sleep if available — sends beavers home (enables breeding)
            if (FreeWillDecisionService.Instance.IsNighttime && essentialActionPoints > 0f)
            {
                __result = true;
                return false;
            }

            // During day: pick essential action (sleep) only when at least as urgent as alternatives
            __result = essentialActionPoints > 0f &&
                       essentialActionPoints >= nonEssentialAction.Points;
            return false;
        }

        [HarmonyPrefix]
        [HarmonyPatch(typeof(DistrictNeedBehaviorService), nameof(DistrictNeedBehaviorService.PickBestAction))]
        public static void PickBestAction_Prefix(ref float hoursLeftForNonEssentialActions)
        {
            if (FreeWillDecisionService.Instance != null)
                hoursLeftForNonEssentialActions = float.MaxValue;
        }
    }
}
