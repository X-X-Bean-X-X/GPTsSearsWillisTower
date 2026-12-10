using System;
using System.IO;
using System.Reflection;
using System.Security.Cryptography;
using Colossal.Logging;
using Game;
using Game.Common;
using Game.Modding;
using Game.Prefabs;
using Game.Tools;
using HarmonyLib;

[assembly: AssemblyVersion("0.4.11.0")]
[assembly: AssemblyFileVersion("0.4.11.0")]

namespace GPTSearsDiningFixedPlacement
{
    // Local trial. Native fixed placement and isolated company profile assignments.
    // Galleria creates native owned-building definition requests. No company replacement, resource, worker or price writes.
    public sealed class Mod : IMod
    {
        public const string Id = "X_Bean_X.GPTSearsDiningFixedPlacement";
        public const string Title = "GPT's Sears | Willis Tower - Venue Fixed Placement";
        public const string DiningCID = "e2b12ef33be8fe9c4a65bc385c768d37";
        public const string TowerCID = "a35421977826c1b2999c61a80899741e";
        public const string SupportedGameSHA256 = "7e90cbafeccca140f70e91fd7f57c5c4bda5c1a7797187eb01bc05f6593b2760";
        internal static readonly ILog Log = LogManager.GetLogger(Id).SetShowsErrorsInUI(false);
        private Harmony harmony;
        public static bool IsPatched { get; private set; }
        public static int SuccessfulRoutes { get; private set; }
        public static string LastRoutedPrefab { get; private set; }

        public void OnLoad(UpdateSystem updateSystem)
        {
            string gamePath = typeof(UpgradeToolSystem).Assembly.Location;
            using (var stream = File.OpenRead(gamePath))
            using (var hash = SHA256.Create())
            {
                string actual = BitConverter.ToString(hash.ComputeHash(stream)).Replace("-", "").ToLowerInvariant();
                if (actual != SupportedGameSHA256)
                {
                    Log.Warn("Dining placement trial was not activated: this game assembly has not been reviewed.");
                    return;
                }
            }
            harmony = new Harmony(Id);
            BundleIdentity.Install(harmony);
            harmony.Patch(AccessTools.Method(typeof(ToolSystem), nameof(ToolSystem.ActivatePrefabTool), new[] { typeof(PrefabBase) }),
                prefix: new HarmonyMethod(typeof(Mod).GetMethod(nameof(BeforeActivatePrefabTool), BindingFlags.Static | BindingFlags.NonPublic)));
            IsPatched = true;
            updateSystem.UpdateAfter<VenueCompanyProfileSystem, Game.Citizens.CompanyInitializeSystem>(SystemUpdatePhase.Modification5);
            updateSystem.UpdateBefore<GalleriaBusinessSystem, Game.Tools.GenerateObjectsSystem>(SystemUpdatePhase.Modification1);
            updateSystem.UpdateAt<VenueCompanyNameSystem>(SystemUpdatePhase.UIUpdate);
            updateSystem.UpdateAt<GalleriaDefinitionCleanupSystem>(SystemUpdatePhase.ModificationEnd);
            updateSystem.UpdateBefore<FixedVenueAnchorSystem, Game.Tools.GenerateObjectsSystem>(SystemUpdatePhase.Modification1);
            updateSystem.UpdateBefore<IndoorAmenitySystem, Game.Tools.GenerateObjectsSystem>(SystemUpdatePhase.Modification1);
            updateSystem.UpdateAt<IndoorAmenityCleanupSystem>(SystemUpdatePhase.ModificationEnd);
            updateSystem.UpdateAt<CoverageUpgradeAccessSystem>(SystemUpdatePhase.ModificationEnd);
            Log.Info(Title + " 0.4.11 bundled runtime loaded; fixed tool selection, isolated venue and retail profiles, native Galleria property lifecycle.");
        }

        public void OnDispose()
        {
            harmony?.UnpatchAll(Id);
            harmony = null;
            IsPatched = false;
            var world = Unity.Entities.World.DefaultGameObjectInjectionWorld;
            if (world != null && world.IsCreated)
            {
                var profiles = world.GetExistingSystemManaged<VenueCompanyProfileSystem>();
                if (profiles != null) profiles.Enabled = false;
                var naming=world.GetExistingSystemManaged<VenueCompanyNameSystem>();if(naming!=null)naming.Enabled=false;
                var gallery=world.GetExistingSystemManaged<GalleriaBusinessSystem>(); if(gallery!=null)gallery.Enabled=false;
                var cleanup=world.GetExistingSystemManaged<GalleriaDefinitionCleanupSystem>();if(cleanup!=null)cleanup.Enabled=false;
                var anchors=world.GetExistingSystemManaged<FixedVenueAnchorSystem>();if(anchors!=null)anchors.Enabled=false;
                var indoor=world.GetExistingSystemManaged<IndoorAmenitySystem>();if(indoor!=null)indoor.Enabled=false;
                var indoorCleanup=world.GetExistingSystemManaged<IndoorAmenityCleanupSystem>();if(indoorCleanup!=null)indoorCleanup.Enabled=false;
                var coverageAccess=world.GetExistingSystemManaged<CoverageUpgradeAccessSystem>();if(coverageAccess!=null)coverageAccess.Enabled=false;
            }
        }

        private static bool IsSupportedVenue(string cid) => cid == DiningCID ||
            cid == "02065886573163cc6a95c713889d6ab1" || cid == "ee3f418cce0bb36ec7438a77212a4582";

        private static bool BeforeActivatePrefabTool(ToolSystem __instance, PrefabBase prefab, ref bool __result)
        {
            if (!(prefab is BuildingPrefab dining) || !IsSupportedVenue(dining.asset?.id.guid.ToString()))
                return true;

            var world = __instance.World;
            var tools = __instance;
            if (tools == null || tools.actionMode.IsEditor())
                return true;

            var upgrade = dining.GetComponent<ServiceUpgrade>();
            if (upgrade?.m_Buildings == null || upgrade.m_Buildings.Length != 1 ||
                upgrade.m_Buildings[0]?.asset?.id.guid.ToString() != TowerCID || !upgrade.m_ForbidMultiple)
                return true;

            var em = __instance.EntityManager;
            var prefabs = world.GetExistingSystemManaged<PrefabSystem>();
            var selected = tools.selected;
            if (!em.Exists(selected) || em.HasComponent<Deleted>(selected) || em.HasComponent<Temp>(selected) ||
                !em.HasComponent<PrefabRef>(selected) ||
                prefabs.GetPrefab<PrefabBase>(em.GetComponentData<PrefabRef>(selected).m_Prefab)?.asset?.id.guid.ToString() != TowerCID)
                return true;

            var definition = prefabs.GetEntity(dining);
            if (!em.Exists(definition) || !em.HasComponent<BuildingData>(definition) ||
                !em.HasComponent<PlaceableObjectData>(definition) || !em.HasComponent<ServiceUpgradeData>(definition))
                return true;

            var fixedTool = world.GetExistingSystemManaged<UpgradeToolSystem>();
            if (fixedTool == null)
                return true;

            // The normal fixed tool now owns preview, validation, purchase, cost,
            // creation, duplicate prevention and removal. We create no entities.
            fixedTool.prefab = dining;
            tools.activeTool = fixedTool;
            __result = true;
            SuccessfulRoutes++;
            LastRoutedPrefab = dining.name;
            Log.Info("Routed the tower's paid venue purchase to the native fixed-upgrade tool: " + dining.name);
            return false;
        }
    }
}

