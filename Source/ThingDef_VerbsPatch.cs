using HarmonyLib;
using Verse;
using RimWorld;
using System.Collections.Generic;

namespace ConstructCaptureCubes
{
    [HarmonyPatch(typeof(ThingDef))]
    public static class ThingDef_VerbsPatch
    {
        [HarmonyPatch(nameof(ThingDef.Verbs), MethodType.Getter)]
        [HarmonyPostfix]
        private static void VerbsGetter(ref List<VerbProperties> ___verbs, ref List<VerbProperties> __result)
        {
            if(___verbs == null)
            {
                //ModLog.Log("Patching verbGetter");
                ___verbs = new List<VerbProperties>();

                __result = ___verbs;
            }
        }
    }
}