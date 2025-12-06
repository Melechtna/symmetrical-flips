using HarmonyLib;
using TMPro;
using UnityEngine;

namespace SymmetricalFlips
{
    [HarmonyPatch(typeof(ShopButton), "Update")]
    public static class ShopButtonTextPatch
    {
        public static void Postfix(ShopButton __instance)
        {
            foreach (var tmp in __instance.GetComponentsInChildren<TMP_Text>(true))
            {
                if (tmp.text.Contains("+5%"))
                {
                    tmp.text = tmp.text.Replace("+5%", "+7.5%");
                }
            }
        }
    }
}
