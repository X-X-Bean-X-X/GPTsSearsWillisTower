using System;
using System.Collections.Generic;
using Game;
using Game.Common;
using Game.Prefabs;
using Game.Tools;
using Game.Buildings;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using UnityEngine;

namespace GPTSearsDiningFixedPlacement
{
    // Registered once at cold mod startup, after native company initialization.
    // Incremental Created-company query; one existing-company pass after loading.
    public sealed partial class VenueCompanyProfileSystem : GameSystemBase
    {
        EntityQuery createdCompanies, allCompanies, renterEvents;
        PrefabSystem prefabs;
        Game.UI.NameSystem names;
        Entity hotelProfile, mortonsProfile;
        readonly Entity[] galleryProfiles = new Entity[11];
        readonly Dictionary<Entity,string> pendingNames=new Dictionary<Entity,string>();
        public static int Assignments { get; private set; }
        const string HotelCID = "02065886573163cc6a95c713889d6ab1";
        const string MortonsCID = "ee3f418cce0bb36ec7438a77212a4582";
        const string DiningCID = "e2b12ef33be8fe9c4a65bc385c768d37";
        static string VenueLabel(string cid) => cid == HotelCID ? "Grand Utopia Hotel" : (cid == DiningCID ? "World Class Dining with a View" : "Morton's Steakhouse");
        protected override void OnCreate()
        {
            base.OnCreate();
            prefabs = World.GetExistingSystemManaged<PrefabSystem>();
            names = World.GetExistingSystemManaged<Game.UI.NameSystem>();
            createdCompanies = GetEntityQuery(ComponentType.ReadOnly<Created>(), ComponentType.ReadOnly<Game.Companies.CompanyData>(), ComponentType.ReadOnly<PrefabRef>(), ComponentType.Exclude<Deleted>(), ComponentType.Exclude<Temp>());
            allCompanies = GetEntityQuery(ComponentType.ReadOnly<Game.Companies.CompanyData>(), ComponentType.ReadOnly<Game.Buildings.PropertyRenter>(), ComponentType.ReadOnly<PrefabRef>(), ComponentType.Exclude<Deleted>(), ComponentType.Exclude<Temp>());
            renterEvents = GetEntityQuery(ComponentType.ReadOnly<Game.Common.Event>(), ComponentType.ReadOnly<RentersUpdated>());
            RequireForUpdate(GetEntityQuery(
                new EntityQueryDesc { All = new[] { ComponentType.ReadOnly<Created>(), ComponentType.ReadOnly<Game.Companies.CompanyData>(), ComponentType.ReadOnly<PrefabRef>() }, None = new[] { ComponentType.ReadOnly<Deleted>(), ComponentType.ReadOnly<Temp>() } },
                new EntityQueryDesc { All = new[] { ComponentType.ReadOnly<Game.Common.Event>(), ComponentType.ReadOnly<RentersUpdated>() } }));
        }
        string CID(Entity entity)
        {
            // Missing native prefab references have a negative PrefabData index.
            // Global rental-company queries can encounter them in older saves;
            // they cannot identify a supported tower venue and must not be indexed.
            if (!EntityManager.Exists(entity) || !EntityManager.HasComponent<PrefabRef>(entity)) return null;
            var reference = EntityManager.GetComponentData<PrefabRef>(entity);
            if (!prefabs.TryGetPrefab<PrefabBase>(reference, out var prefab)) return null;
            return prefab?.asset?.id.guid.ToString();
        }
        bool Same<T>(Entity a, Entity b) where T : unmanaged, IComponentData
        {
            bool ah = EntityManager.HasComponent<T>(a), bh = EntityManager.HasComponent<T>(b);
            return ah == bh && (!ah || JsonUtility.ToJson(EntityManager.GetComponentData<T>(a)) == JsonUtility.ToJson(EntityManager.GetComponentData<T>(b)));
        }
        protected override void OnGameLoadingComplete(Colossal.Serialization.Entities.Purpose purpose, GameMode mode)
        {
            base.OnGameLoadingComplete(purpose, mode);
            hotelProfile = mortonsProfile = Entity.Null;
            pendingNames.Clear();
            Array.Clear(galleryProfiles,0,galleryProfiles.Length);
            if (mode != GameMode.Game || !Mod.IsPatched) return;
            EntityManager.CompleteAllTrackedJobs();
            using (var query = EntityManager.CreateEntityQuery(ComponentType.ReadOnly<PrefabData>(), ComponentType.ReadOnly<LeisureProfileData>(), ComponentType.ReadOnly<IndustrialProcessData>() ))
            using (var entities = query.ToEntityArray(Allocator.Temp)) foreach (var entity in entities)
            {
                if (!prefabs.TryGetPrefab<CompanyPrefab>(EntityManager.GetComponentData<PrefabData>(entity), out var prefab) || prefab == null || prefab.zone != Game.Zones.AreaType.None || EntityManager.GetComponentData<LeisureProfileData>(entity).m_LeisurePoints != 255 || EntityManager.HasComponent<CommercialCompanyData>(entity) || EntityManager.HasComponent<IndustrialCompanyData>(entity)) continue;
                if (prefab.name == "GPT's Sears | Willis Tower - Grand Utopia Hotel Operating Profile" && prefab.asset?.id.guid.ToString() == "b523065b8bc3795e7b15bad2e20efb4c") hotelProfile = entity;
                if (prefab.name == "GPT's Sears | Willis Tower - Morton's Steakhouse Operating Profile" && prefab.asset?.id.guid.ToString() == "563679a87af86d7fcc96b2ff7af0899b") mortonsProfile = entity;
                for(int i=0;i<11;i++) if(prefab.asset?.id.guid.ToString()==GalleriaSpec.Slots[i].CompanyCID) galleryProfiles[i]=entity;
            }
            if (hotelProfile == Entity.Null || mortonsProfile == Entity.Null) { Mod.Log.Warn("Maximum-appeal venue profiles missing; automatic profile assignment is inactive."); return; }
            using (var entities = allCompanies.ToEntityArray(Allocator.Temp)) foreach (var entity in entities) Assign(entity);
        }
        protected override void OnUpdate()
        {
            if (!Mod.IsPatched || hotelProfile == Entity.Null || mortonsProfile == Entity.Null) return;
            EntityManager.CompleteAllTrackedJobs();
            using (var entities = createdCompanies.ToEntityArray(Allocator.Temp)) foreach (var entity in entities) Assign(entity);
            using (var events = renterEvents.ToComponentDataArray<RentersUpdated>(Allocator.Temp)) foreach (var item in events)
            {
                var property = item.m_Property;
                if (!EntityManager.Exists(property) || !EntityManager.HasBuffer<Game.Buildings.Renter>(property)) continue;
                var renters = EntityManager.GetBuffer<Game.Buildings.Renter>(property, true);
                for (int i = 0; i < renters.Length; i++) Assign(renters[i].m_Renter);
            }
        }
        void EnsureVenueName(Entity company, string cid, int slot)
        {
            // Preserve any player-entered name. Replace only the native random-brand fallback.
            if (names != null && !names.TryGetCustomName(company, out var priorName))
                pendingNames[company] = slot>=0 ? "Skyline Galleria | "+GalleriaSpec.Slots[slot].Label : VenueLabel(cid);
        }
        internal void FlushPendingNames()
        {
            if(pendingNames.Count==0||names==null)return;
            foreach(var item in pendingNames)
            {
                if(!EntityManager.Exists(item.Key)||EntityManager.HasComponent<Deleted>(item.Key)||names.TryGetCustomName(item.Key,out var existing))continue;
                names.SetCustomName(item.Key,item.Value);
            }
            pendingNames.Clear();
        }
        void Assign(Entity company)
        {
            if (!EntityManager.HasComponent<Game.Buildings.PropertyRenter>(company) || !EntityManager.HasComponent<Game.Companies.CommercialCompany>(company)) return;
            var property = EntityManager.GetComponentData<Game.Buildings.PropertyRenter>(company).m_Property;
            string cid = CID(property);
            int slot=GalleriaSpec.Index(cid);
            if ((cid != HotelCID && cid != MortonsCID && cid != DiningCID && slot<0) || !EntityManager.HasComponent<Owner>(property) || !EntityManager.HasComponent<Game.Buildings.Building>(property)) return;
            var owner = EntityManager.GetComponentData<Owner>(property).m_Owner;
            if(slot>=0){ if(CID(owner)!=GalleriaSpec.GalleriaCID || !EntityManager.HasComponent<Owner>(owner))return; owner=EntityManager.GetComponentData<Owner>(owner).m_Owner; }
            if (CID(owner) != Mod.TowerCID || !EntityManager.HasComponent<Game.Objects.Transform>(owner) || !EntityManager.HasComponent<Game.Objects.Transform>(property)) return;
            var a = EntityManager.GetComponentData<Game.Objects.Transform>(owner); var b = EntityManager.GetComponentData<Game.Objects.Transform>(property);
            if (math.length(math.rotate(math.inverse(a.m_Rotation), b.m_Position - a.m_Position)) > 0.005f) return;
            var target = slot>=0 ? galleryProfiles[slot] : (cid == HotelCID ? hotelProfile : mortonsProfile);
            var original = EntityManager.GetComponentData<PrefabRef>(company).m_Prefab;
            if (!EntityManager.Exists(target) || !EntityManager.HasComponent<IndustrialProcessData>(original)) return;
            if (original == target) { EnsureVenueName(company, cid, slot); return; }
            var output = EntityManager.GetComponentData<IndustrialProcessData>(original).m_Output.m_Resource;
            if (output != (slot>=0 ? GalleriaSpec.Slots[slot].Resource : (cid == HotelCID ? Game.Economy.Resource.Lodging : Game.Economy.Resource.Meals))) return;
            if (!Same<IndustrialProcessData>(original, target) || !Same<WorkplaceData>(original, target) || !Same<Game.Companies.ServiceCompanyData>(original, target) || !Same<VisitLocationPerCellData>(original, target) || !Same<LeisureProviderData>(original, target) || !Same<Game.Companies.StorageLimitData>(original, target) || !Same<Game.Companies.TransportCompanyData>(original, target)) { Mod.Log.Warn("Venue company differs from its reviewed profile; assignment skipped."); return; }
            EntityManager.SetComponentData(company, new PrefabRef { m_Prefab = target });
            EnsureVenueName(company, cid, slot);
            Assignments++;
            Mod.Log.Info("Applied isolated maximum base appeal to native " + (slot>=0 ? GalleriaSpec.Slots[slot].Label : VenueLabel(cid)) + " company " + company.Index + ".");
        }
    }
    public sealed partial class VenueCompanyNameSystem : GameSystemBase
    {
        protected override void OnUpdate(){if(Mod.IsPatched)World.GetExistingSystemManaged<VenueCompanyProfileSystem>()?.FlushPendingNames();}
    }
}
