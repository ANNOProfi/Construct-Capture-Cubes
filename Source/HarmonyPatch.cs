using HarmonyLib;
using Verse;

namespace ConstructCaptureCubes
{
    [StaticConstructorOnStartup]
    public class CCC_HarmonyPatch : Mod
    {
        public CCC_HarmonyPatch(ModContentPack content) : base(content)
        {
            new Harmony("ANNOProfi.ConstructCaptureCubes").PatchAll();
        }
    }
}