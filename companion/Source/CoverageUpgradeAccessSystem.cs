// The four authored zero-footprint coverage upgrades share their owner's entrances.
// Native FindTargets stops at a present but empty SpawnLocationElement buffer.
// Removing only that empty buffer lets it use the existing native Owner fallback.
using System;
using System.Collections.Generic;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using Game;
using Game.Common;
using Game.Prefabs;
namespace GPTSearsDiningFixedPlacement {
public partial class CoverageUpgradeAccessSystem : GameSystemBase {
    EntityQuery query; PrefabSystem prefabs; float nextCheck;
    static readonly Dictionary<string,float3> Profiles = new Dictionary<string,float3> {
        {"c15d7d2adf0ee64b777c01b90db7e5d0",new float3(1500,5000,5)},
        {"da34059e06f067eb30f028adc36afcc1",new float3(2500,7500,5)},
        {"22c31ab7462d05522f89afe83f821617",new float3(2500,7500,5)},
        {"ecb8c1e0cd47d5fc8710397d23becb42",new float3(750,3000,2)}
    };
    protected override void OnCreate() {
        base.OnCreate(); prefabs=World.GetOrCreateSystemManaged<PrefabSystem>();
        query=GetEntityQuery(ComponentType.ReadOnly<Game.Buildings.ServiceUpgrade>(),ComponentType.ReadOnly<Owner>(),ComponentType.ReadOnly<PrefabRef>(),ComponentType.ReadOnly<Game.Net.CoverageServiceType>(),ComponentType.ReadOnly<Game.Buildings.SpawnLocationElement>(),ComponentType.Exclude<Deleted>(),ComponentType.Exclude<Game.Tools.Temp>());
        RequireForUpdate(query);
    }
    protected override void OnGamePreload(Colossal.Serialization.Entities.Purpose purpose,GameMode mode) {base.OnGamePreload(purpose,mode);nextCheck=0;}
    protected override void OnUpdate() {
        if(!Mod.IsPatched||Game.SceneFlow.GameManager.instance.isGameLoading)return;
        float now=UnityEngine.Time.realtimeSinceStartup;if(now<nextCheck)return;nextCheck=now+1f;
        var barrier=World.GetExistingSystemManaged<ModificationEndBarrier>();if(barrier==null)return;
        EntityCommandBuffer commands=default;bool commandsCreated=false;
        using(var entities=query.ToEntityArray(Allocator.Temp))foreach(var entity in entities){
            if(EntityManager.GetBuffer<Game.Buildings.SpawnLocationElement>(entity,true).Length!=0)continue;
            var definition=EntityManager.GetComponentData<PrefabRef>(entity).m_Prefab;
            var prefab=prefabs.GetPrefab<PrefabBase>(definition);string cid=prefab?.asset?.id.guid.ToString();
            if(cid==null||!Profiles.TryGetValue(cid,out var expected)||!EntityManager.HasComponent<CoverageData>(definition))continue;
            var data=EntityManager.GetComponentData<CoverageData>(definition);
            if(math.any(new float3(data.m_Range,data.m_Capacity,data.m_Magnitude)!=expected))continue;
            var owner=EntityManager.GetComponentData<Owner>(entity).m_Owner;
            if(!EntityManager.Exists(owner)||EntityManager.HasComponent<Deleted>(owner)||EntityManager.HasComponent<Game.Tools.Temp>(owner)||!EntityManager.HasComponent<PrefabRef>(owner)||!EntityManager.HasBuffer<Game.Buildings.InstalledUpgrade>(owner)||!EntityManager.HasBuffer<Game.Buildings.SpawnLocationElement>(owner)||EntityManager.GetBuffer<Game.Buildings.SpawnLocationElement>(owner,true).Length==0)continue;
            var ownerPrefab=prefabs.GetPrefab<PrefabBase>(EntityManager.GetComponentData<PrefabRef>(owner).m_Prefab);
            if(ownerPrefab?.asset?.id.guid.ToString()!=Mod.TowerCID)continue;
            bool installed=false;foreach(var upgrade in EntityManager.GetBuffer<Game.Buildings.InstalledUpgrade>(owner,true))if(upgrade.m_Upgrade==entity){installed=true;break;}
            if(!installed)continue;
            EntityManager.CompleteAllTrackedJobs();
            // Preserve native pending command order; the barrier owns playback/disposal.
            if(!commandsCreated){commands=barrier.CreateCommandBuffer();commandsCreated=true;}
            commands.RemoveComponent<Game.Buildings.SpawnLocationElement>(entity);
            Mod.Log.Info("Queued native owner-entrance fallback for tower coverage upgrade: "+prefab.name);
        }
    }
}}

