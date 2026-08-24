using Verse;
using RimWorld;

namespace ConstructCaptureCubes
{
    [DefOf]
    public static class CCC_DefOf
    {
        static CCC_DefOf()
		{
			DefOfHelper.EnsureInitializedInCtor(typeof(CCC_DefOf));
		}

        public static ThingCategoryDef BuildingsMisc;

        public static DesignationCategoryDef Misc;

        public static ThingDef CCC_CaptureCubeAdvanced;

        public static ThingDef CCC_Proj_Packager;

        public static SoundDef BulletImpact_Metal;

        public static SoundDef Interact_Grenade;

        public static SoundDef ThrowGrenade;

        public static EffecterDef Repair;

        public static WeaponClassDef Ranged;
    }
}