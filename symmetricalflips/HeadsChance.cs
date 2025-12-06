using HarmonyLib;

namespace SymmetricalFlips
{
    [HarmonyPatch(typeof(ShopButton), "IncreaseHeadsChance")]
    public static class HeadsChancePatch
    {

        // Just override the amount before it runs.
        public static void Prefix(ref float amount)
        {
            amount = 0.075f;
        }
    }
}
