using MelonLoader;
using HarmonyLib;
using UnityEngine;

[assembly: MelonInfo(typeof(SymmetricalFlips.SymmetricalFlipsMod), "Symmetrical Flips", "1.0.0", "Melechtna")]
[assembly: MelonGame("", "")]

namespace SymmetricalFlips
{
    public class SymmetricalFlipsMod : MelonMod
    {
        public override void OnInitializeMelon()
        {
            LoggerInstance.Msg("SymmetricalFlips loaded — enabling symmetrical probability.");

            var harmony = new HarmonyLib.Harmony("melechtna.symmetricalflips");
            harmony.PatchAll();
        }
    }
}
