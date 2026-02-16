using HarmonyLib;
using Timberborn.WorkSystemUI;
using UnityEngine.UIElements;

namespace FreeWill.Patches
{
    [HarmonyPatch]
    public static class WorkSystemUIPatches
    {
        private static Label _titleLabel;

        [HarmonyPostfix]
        [HarmonyPatch(typeof(WorkingHoursPanel), "Load")]
        public static void Load_Postfix(WorkingHoursPanel __instance)
        {
            var root = Traverse.Create(__instance).Field("_root").GetValue<VisualElement>();
            if (root == null)
                return;

            _titleLabel = root.Q<Label>("Text");

            var plusButton = root.Q<Button>("Plus");
            var minusButton = root.Q<Button>("Minus");
            if (plusButton != null)
                plusButton.style.display = DisplayStyle.None;
            if (minusButton != null)
                minusButton.style.display = DisplayStyle.None;

            if (_titleLabel != null)
            {
                _titleLabel.text = "Free Will";
                _titleLabel.style.minWidth = 70;
                _titleLabel.style.unityTextAlign = UnityEngine.TextAnchor.MiddleCenter;
            }
        }

        [HarmonyPrefix]
        [HarmonyPatch(typeof(WorkingHoursPanel), "IncreaseHours")]
        public static bool IncreaseHours_Prefix()
        {
            return false;
        }

        [HarmonyPrefix]
        [HarmonyPatch(typeof(WorkingHoursPanel), "DecreaseHours")]
        public static bool DecreaseHours_Prefix()
        {
            return false;
        }

        [HarmonyPrefix]
        [HarmonyPatch(typeof(WorkingHoursPanel), "UpdateTitle")]
        public static bool UpdateTitle_Prefix()
        {
            if (_titleLabel != null)
                _titleLabel.text = "Free Will";
            return false;
        }
    }
}
