using UnityEngine;
using ModSettings;
using MelonLoader;

namespace CozyCushions
{
    internal class CozyCushionsettings : JsonModSettings
    {
        [Section("Hotkeys")]

        [Name("Sit down / stand up")]
        [Description("Aim at pillows, beds, bedrolls, benches, chairs, stools, cured hides/pelts, toilets")]
        public KeyCode interactButton = KeyCode.Mouse2;

        [Name("Stand up")]
        [Description("If you don't want to aim at the pillow when standing up, use this button.")]
        public KeyCode standupButton = KeyCode.Delete;


        [Name("Buffs")]
        [Description("Enable different buffs while sitting")]
        public bool enableBuffs = true;


        protected override void OnConfirm()
        {
            base.OnConfirm();
        }
    }

    internal static class Settings
    {
        public static CozyCushionsettings options;

        public static void OnLoad()
        {
            options = new CozyCushionsettings();
            options.AddToModSettings("CozyCushions");
        }
    }
}
