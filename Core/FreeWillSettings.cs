using ModSettings.Common;
using ModSettings.Core;
using Timberborn.Modding;
using Timberborn.SettingsSystem;

namespace FreeWill.Core
{
    public class FreeWillSettings : ModSettingsOwner
    {
        private static FreeWillSettings _instance;

        public static FreeWillSettings Instance => _instance;

        public override string ModId => "FreeWill";

        public override ModSettingsContext ChangeableOn => ModSettingsContext.All;

        public ModSetting<int> NeedThreshold { get; } =
            (ModSetting<int>)new RangeIntModSetting(
                30, 5, 50,
                ModSettingDescriptor.CreateLocalized("FreeWill.Settings.NeedThreshold")
                    .SetLocalizedTooltip("FreeWill.Settings.NeedThresholdTooltip"));

        public ModSetting<bool> GuaranteedBreeding { get; } =
            new ModSetting<bool>(
                true,
                ModSettingDescriptor.CreateLocalized("FreeWill.Settings.GuaranteedBreeding")
                    .SetLocalizedTooltip("FreeWill.Settings.GuaranteedBreedingTooltip"));

        public float NeedThresholdFloat => NeedThreshold.Value / 100f;

        public FreeWillSettings(
            ISettings settings,
            ModSettingsOwnerRegistry modSettingsOwnerRegistry,
            ModRepository modRepository)
            : base(settings, modSettingsOwnerRegistry, modRepository)
        {
            _instance = this;
        }
    }
}
