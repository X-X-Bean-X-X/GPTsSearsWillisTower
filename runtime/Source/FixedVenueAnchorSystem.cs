using System;
using System.Collections.Generic;
using Game;
using Game.Common;
using Game.Prefabs;
using Game.Tools;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;

namespace GPTSearsDiningFixedPlacement
{
    // The paid buildings and helper-created operating properties all use the tower's
    // authored local origin. Native BuildingPrefab relocation can ground-project a
    // paid upgrade, while nested operating buildings can retain their old pose.
    // Repair only these exact fixed-origin children. The native Updated pipeline
    // then refreshes their meshes, markers and access. Never move the tower itself.
    public sealed partial class FixedVenueAnchorSystem : GameSystemBase
    {
        EntityQuery roots, properties;
        PrefabSystem prefabs;
        Entity towerPrefab;
        readonly HashSet<Entity> fixedPrefabs=new HashSet<Entity>();
        readonly Dictionary<Entity,Game.Objects.Transform> previous=new Dictionary<Entity,Game.Objects.Transform>();
        readonly Dictionary<Entity,Game.Objects.Transform> changed=new Dictionary<Entity,Game.Objects.Transform>();
        bool ready;
        public static int CorrectedProperties { get; private set; }
        public static string LastFailure { get; private set; }

        protected override void OnCreate()
        {
            base.OnCreate();
            prefabs=World.GetExistingSystemManaged<PrefabSystem>();
            roots=GetEntityQuery(ComponentType.ReadOnly<Game.Buildings.Building>(),ComponentType.ReadOnly<Game.Buildings.InstalledUpgrade>(),ComponentType.ReadOnly<PrefabRef>(),ComponentType.ReadOnly<Game.Objects.Transform>(),ComponentType.Exclude<Owner>(),ComponentType.Exclude<Deleted>(),ComponentType.Exclude<Temp>());
            properties=GetEntityQuery(ComponentType.ReadOnly<Game.Buildings.Building>(),ComponentType.ReadOnly<Owner>(),ComponentType.ReadOnly<PrefabRef>(),ComponentType.ReadOnly<Game.Objects.Transform>(),ComponentType.Exclude<Deleted>(),ComponentType.Exclude<Temp>());
            RequireForUpdate(roots);
        }
        protected override void OnGameLoadingComplete(Colossal.Serialization.Entities.Purpose purpose,GameMode mode)
        {
            base.OnGameLoadingComplete(purpose,mode);
            ready=false;towerPrefab=Entity.Null;fixedPrefabs.Clear();previous.Clear();changed.Clear();LastFailure=null;
        }
        bool Prepare()
        {
            fixedPrefabs.Clear();towerPrefab=Entity.Null;
            using(var q=EntityManager.CreateEntityQuery(ComponentType.ReadOnly<PrefabData>()))
            using(var es=q.ToEntityArray(Allocator.Temp))foreach(var e in es)
            {
                if(!prefabs.TryGetPrefab<PrefabBase>(EntityManager.GetComponentData<PrefabData>(e),out var p))continue;
                string cid=p?.asset?.id.guid.ToString();
                if(cid==Mod.TowerCID)towerPrefab=e;
                if(cid==Mod.DiningCID||cid=="02065886573163cc6a95c713889d6ab1"||cid=="ee3f418cce0bb36ec7438a77212a4582"||cid=="92a56d7914a8b8dabfd08f8180758af6"||cid=="b65a3b85d5b50ecb4172fe82363361a6"||GalleriaSpec.Index(cid)>=0)fixedPrefabs.Add(e);
            }
            return towerPrefab!=Entity.Null&&fixedPrefabs.Count==16;
        }
        bool TowerOwner(Entity property,out Entity root)
        {
            root=property;
            for(int depth=0;depth<5&&EntityManager.Exists(root);depth++)
            {
                if(EntityManager.HasComponent<PrefabRef>(root)&&EntityManager.GetComponentData<PrefabRef>(root).m_Prefab==towerPrefab&&!EntityManager.HasComponent<Owner>(root))return true;
                if(!EntityManager.HasComponent<Owner>(root))return false;
                var next=EntityManager.GetComponentData<Owner>(root).m_Owner;
                if(next==root)return false;root=next;
            }
            return false;
        }
        static bool Same(Game.Objects.Transform a,Game.Objects.Transform b)=>
            math.distancesq(a.m_Position,b.m_Position)<0.00000001f&&math.abs(math.dot(math.normalizesafe(a.m_Rotation).value,math.normalizesafe(b.m_Rotation).value))>0.9999999f;
        protected override void OnUpdate()
        {
            if(!Mod.IsPatched||Game.SceneFlow.GameManager.instance.gameMode!=GameMode.Game)return;
            if(!ready){EntityManager.CompleteAllTrackedJobs();ready=Prepare();if(!ready)return;}
            changed.Clear();
            using(var es=roots.ToEntityArray(Allocator.Temp))foreach(var e in es)
            {
                if(EntityManager.GetComponentData<PrefabRef>(e).m_Prefab!=towerPrefab)continue;
                var at=EntityManager.GetComponentData<Game.Objects.Transform>(e);
                if(!previous.TryGetValue(e,out var old)||!Same(at,old)){previous[e]=at;changed[e]=at;}
            }
            if(changed.Count==0)return;
            EntityManager.CompleteAllTrackedJobs();int count=0;
            using(var es=properties.ToEntityArray(Allocator.Temp))foreach(var e in es)
            {
                if(!fixedPrefabs.Contains(EntityManager.GetComponentData<PrefabRef>(e).m_Prefab)||!TowerOwner(e,out var root)||!changed.TryGetValue(root,out var at))continue;
                var actual=EntityManager.GetComponentData<Game.Objects.Transform>(e);
                if(Same(actual,at))continue;
                EntityManager.SetComponentData(e,at);
                if(!EntityManager.HasComponent<Updated>(e))EntityManager.AddComponent<Updated>(e);
                if(!EntityManager.HasComponent<BatchesUpdated>(e))EntityManager.AddComponent<BatchesUpdated>(e);
                count++;
            }
            CorrectedProperties+=count;
            if(count>0)Mod.Log.Info("Restored "+count+" fixed venue/property anchors after tower loading or relocation. Native business state preserved.");
        }
    }
}
