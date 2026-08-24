using System.Collections.Generic;
using RimWorld;
using Verse;
using BrokenPlankFramework;
using UnityEngine;
using System;
using System.Linq;

namespace ConstructCaptureCubes
{
    public static class ThingDefGenerator_CaptureCubePrefabs
    {
        public static IEnumerable<ThingDef> ImpliedPrefabDefs(bool hotReload = false)
        {
            foreach(StructureDef item in DefDatabase<StructureDef>.AllDefsListForReading)
            {
                if(item.canBePrefab)
                {
                    if(item.isThrowable)
                    {
                        yield return MakeThrowable(item, hotReload);
                    }
                    else
                    {
                        yield return MakeBuilding(item, hotReload);
                    }
                }
            }
        }

        private static ThingDef MakeBuilding(StructureDef item, bool hotReload)
        {
            //ModLog.Log("Making def");
            string defName = "CCC_CaptureCubePrefab_"+item.defName;
            ThingDef thingDef = hotReload ? (DefDatabase<ThingDef>.GetNamed(defName, errorOnFail: false) ?? new ThingDef()) : new ThingDef();

            //ModLog.Log("Making graphicData");
            thingDef.graphicData = new GraphicData();
            thingDef.graphicData.texPath = "ConstructCaptureCubes/Things/Building/Building_CaptureCube";
            thingDef.graphicData.graphicClass = typeof(Graphic_Single);
            thingDef.graphicData.drawSize = new Vector2(1f, 1f);
            thingDef.graphicData.shadowData = new ShadowData()
            {
                volume = new Vector3(0.65f, 0.45f, 0.8f)
            };
            thingDef.graphicData.drawRotated = false;

            //ModLog.Log("Making misc");
            thingDef.drawerType = DrawerType.MapMeshAndRealTime;
            thingDef.thingClass = typeof(Building);
            thingDef.category = ThingCategory.Building;
            thingDef.soundImpactDefault = CCC_DefOf.BulletImpact_Metal;
            thingDef.selectable = true;
            thingDef.terrainAffordanceNeeded = TerrainAffordanceDefOf.Light;
            thingDef.repairEffect = CCC_DefOf.Repair;
            thingDef.leaveResourcesWhenKilled = true;
            thingDef.filthLeaving = ThingDefOf.Filth_RubbleBuilding;
            thingDef.killedLeavings = new List<ThingDefCountClass>();
            thingDef.killedLeavings.Add(new ThingDefCountClass(ThingDefOf.ChunkSlagSteel, 2));
            thingDef.altitudeLayer = AltitudeLayer.Building;
            thingDef.passability = Traversability.PassThroughOnly;
            thingDef.pathCost = 50;
            thingDef.noRightClickDraftAttack = true;
            thingDef.size = new IntVec2(1, 1);
            thingDef.fillPercent = 0.4f;
            thingDef.stackLimit = 1;
            thingDef.tradeability = Tradeability.All;
            thingDef.tradeNeverGenerateStacked = true;
            thingDef.tradeNeverStack = true;
            thingDef.tickerType = TickerType.Normal;

            //ModLog.Log("Making building");
            thingDef.building = new BuildingProperties();
            thingDef.building.isInert = true;
            thingDef.building.canPlaceOverImpassablePlant = true;
            thingDef.building.ai_chillDestination = false;
            thingDef.building.wakeDormantPawnsOnConstruction = false;
            thingDef.building.artificialForMeditationPurposes = true;
            thingDef.building.buildingTags = new List<string>();
            thingDef.building.buildingTags.Add("Misc");

            //ModLog.Log("Making misc");
            //thingDef.designationCategory = CCC_DefOf.Misc;
            thingDef.minifiedDef = ThingDefOf.MinifiedThing;
            thingDef.techLevel = TechLevel.Industrial;
            thingDef.thingCategories = new List<ThingCategoryDef>();
            thingDef.thingCategories.Add(CCC_DefOf.BuildingsMisc);

            thingDef.placeWorkers = new List<Type>(CCC_DefOf.CCC_CaptureCubeAdvanced.placeWorkers);

            //ModLog.Log("Making comps");
            thingDef.modContentPack = item.modContentPack;
            thingDef.comps = new List<CompProperties>();
            thingDef.comps.Add(new CompProperties_BuildingPackager
            {
                effect = EffecterDefOf.ConstructMetal,
                interval = 1,
                structure = item,
                destroyAfterUnpackage = true,
                canClear = true
            });

            //ModLog.Log("Making setMakerTags");
            thingDef.thingSetMakerTags = new List<string>();
            thingDef.thingSetMakerTags.Add("NotForGuests");
            thingDef.thingSetMakerTags.Add("RewardStandardMidFreq");

            //ModLog.Log("Making statBases");
            thingDef.SetStatBaseValue(StatDefOf.MarketValue, GetMarketValue(item));
            thingDef.SetStatBaseValue(StatDefOf.MaxHitPoints, 250);
            thingDef.SetStatBaseValue(StatDefOf.Mass, 20f);
            thingDef.SetStatBaseValue(StatDefOf.Flammability, 0f);
            thingDef.SetStatBaseValue(StatDefOf.WorkToBuild, 1000);
            thingDef.SetStatBaseValue(StatDefOf.SellPriceFactor, 0.7f);

            
            thingDef.defName = defName;
            thingDef.label = "CaptureCubePrefabLabel".Translate(item.label);
            thingDef.description = "CaptureCubePrefabDescription".Translate(item.LabelCap + "\n\n" + item.description);

            return thingDef;
        }

        private static ThingDef MakeThrowable(StructureDef item, bool hotReload)
        {
            //ModLog.Log("Making def");
            string defName = "CCC_CaptureCubePrefabThrowable_"+item.defName;
            ThingDef thingDef = hotReload ? (DefDatabase<ThingDef>.GetNamed(defName, errorOnFail: false) ?? new ThingDef()) : new ThingDef();

            //ModLog.Log("Making graphicData");
            thingDef.graphicData = new GraphicData();
            thingDef.graphicData.texPath = "ConstructCaptureCubes/Things/Projectile/CaptureCubeThrowable";
            thingDef.graphicData.graphicClass = typeof(Graphic_Single);
            thingDef.graphicData.onGroundRandomRotateAngle = 35;
            thingDef.graphicData.drawSize = new Vector2(0.75f, 0.75f);

            thingDef.Verbs.Add(new VerbProperties
            {
                label = "unpackage",
                verbClass = typeof(Verb_LaunchProjectilePackager),
                hasStandardCommand = true,
                range = 15f,
                warmupTime = 0.5f,
                noiseRadius = 4,
                soundCast = CCC_DefOf.ThrowGrenade,
                targetParams = new TargetingParameters
                {
                    canTargetLocations = true
                },
                defaultProjectile = CCC_DefOf.CCC_Proj_Packager,
                burstShotCount = 1,
                onlyManualCast = true,
                violent = false
            });

            thingDef.thingClass = typeof(ThingWithComps);
            thingDef.category = ThingCategory.Item;
            thingDef.uiIconScale = 1f;
            thingDef.soundInteract = CCC_DefOf.Interact_Grenade;
            thingDef.techLevel = TechLevel.Industrial;
            thingDef.stackLimit = 1;
            thingDef.tradeability = Tradeability.All;
            thingDef.tradeNeverGenerateStacked = true;
            thingDef.tradeNeverStack = true;
            thingDef.tickerType = TickerType.Normal;
            thingDef.altitudeLayer = AltitudeLayer.Item;
            thingDef.selectable = true;
            thingDef.drawerType = DrawerType.MapMeshOnly;
            thingDef.drawGUIOverlay = true;
            thingDef.alwaysHaulable = true;
            thingDef.useHitPoints = true;
            thingDef.pathCost = 14;
            thingDef.rotatable = false;
            thingDef.weaponClasses = new List<WeaponClassDef>();
            thingDef.weaponClasses.Add(CCC_DefOf.Ranged);
            thingDef.thingCategories = new List<ThingCategoryDef>();
            thingDef.thingCategories.Add(ThingCategoryDefOf.Items);
            thingDef.equipmentType = EquipmentType.Primary;

            thingDef.comps = new List<CompProperties>();
            thingDef.comps.Add(new CompProperties_Forbiddable());
            thingDef.comps.Add(new CompProperties()
            {
                compClass = typeof(CompEquippable)
            });
            thingDef.comps.Add(new CompProperties_BuildingPackager
            {
                compClass = typeof(CompBuildingPackagerThrowable),
                effect = EffecterDefOf.ConstructMetal,
                interval = 1,
                structure = item,
                destroyAfterUnpackage = true,
                canClear = false
            });
            
            thingDef.SetStatBaseValue(StatDefOf.Mass, 1f);
            thingDef.SetStatBaseValue(StatDefOf.RangedCooldownFactor, 1.66f);
            thingDef.SetStatBaseValue(StatDefOf.MarketValue, GetMarketValue(item));
            thingDef.SetStatBaseValue(StatDefOf.MaxHitPoints, 250);
            thingDef.SetStatBaseValue(StatDefOf.SellPriceFactor, 0.2f);
            thingDef.SetStatBaseValue(StatDefOf.Beauty, -3);
            thingDef.SetStatBaseValue(StatDefOf.DeteriorationRate, 2);

            thingDef.defName = defName;
            thingDef.label = "CaptureCubePrefabLabel".Translate(item.label);
            thingDef.description = "CaptureCubePrefabDescription".Translate(item.LabelCap + "\n\n" + item.description);

            return thingDef;
        }

        private static int GetMarketValue(StructureDef structure)
        {
            int value = structure.cellData.Count;

            foreach(CellData cellData in structure.cellData)
            {
                //ModLog.Log("Checking cellData "+cellData.relativePosition.ToString());
                if(cellData.floorDef != null)
                {
                    //ModLog.Log("Getting value for "+cellData.floorDef.defName);
                    value += (int)(cellData.floorDef.GetStatValueAbstract(StatDefOf.MarketValue)/2);
                }

                foreach(BuildingData building in cellData.buildings)
                {
                    //ModLog.Log("Getting value for "+building.def.defName);
                    value += (int)(building.def.GetStatValueAbstract(StatDefOf.MarketValue, building.stuff)/2);
                }

                foreach(ItemData item in cellData.items)
                {
                    //ModLog.Log("Getting value for "+item.def.defName);
                    value += (int)(item.def.GetStatValueAbstract(StatDefOf.MarketValue, item.stuff)/2);
                }
            }

            ModLog.Log("Value for structure "+structure.defName+": "+value.ToString());

            return value switch
            {
                <= 500 => 500,
                <= 1500 => 1500,
                <= 3000 => 3000,
                <= 7500 => 7500,
                _ => 0,
            };
        }
    }
}