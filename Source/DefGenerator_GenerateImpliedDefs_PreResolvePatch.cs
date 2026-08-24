using HarmonyLib;
using RimWorld;
using Verse;
using System.Linq;

namespace ConstructCaptureCubes
{
    [HarmonyPatch(typeof(DefGenerator), nameof(DefGenerator.GenerateImpliedDefs_PreResolve))]
    public static class DefGenerator_GenerateImpliedDefs_PreResolvePatch
    {
        private static void Postfix(ref bool hotReload)
        {
            //ModLog.Log("Patching DefGenerator");
            foreach(ThingDef item in ThingDefGenerator_CaptureCubePrefabs.ImpliedPrefabDefs(hotReload))
            {
                DefGenerator.AddImpliedDef(item, hotReload);
            }

            foreach (ThingDef item2 in ThingDefGenerator_Buildings.ImpliedBlueprintAndFrameDefs(true))
            {
                if(DefDatabase<ThingDef>.GetNamed(item2.defName, errorOnFail: false) == null)
                {
                    DefGenerator.AddImpliedDef(item2, true);
                }
            }

            DirectXmlCrossRefLoader.ResolveAllWantedCrossReferences(FailMode.Silent);
        }
    }
}