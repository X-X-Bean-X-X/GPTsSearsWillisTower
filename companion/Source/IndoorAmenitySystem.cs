using System;using System.Collections.Generic;using Game;using Game.Common;using Game.Prefabs;using Game.Tools;using Unity.Collections;using Unity.Entities;using Unity.Mathematics;
namespace GPTSearsDiningFixedPlacement {
// Two native visitor-only children. Paid parent properties and companies are never edited.
public sealed partial class IndoorAmenitySystem:GameSystemBase {
 static readonly string[] Parents={"02065886573163cc6a95c713889d6ab1",GalleriaSpec.GalleriaCID};
 static readonly string[] Lounges={"92a56d7914a8b8dabfd08f8180758af6","b65a3b85d5b50ecb4172fe82363361a6"};
 PrefabSystem prefabs;readonly Entity[] parentPrefabs=new Entity[2],loungePrefabs=new Entity[2];
 EntityQuery buildings,extensions;readonly HashSet<Entity> reviewed=new HashSet<Entity>();
 readonly List<Entity> definitions=new List<Entity>();readonly List<Entity> awaiting=new List<Entity>();bool ready;
 public static int SubmittedAmenities{get;private set;}public static int VerifiedAmenities{get;private set;}public static string LastFailure{get;private set;}
 protected override void OnCreate(){base.OnCreate();prefabs=World.GetExistingSystemManaged<PrefabSystem>();
 buildings=GetEntityQuery(ComponentType.ReadOnly<Game.Buildings.Building>(),ComponentType.ReadOnly<Owner>(),ComponentType.ReadOnly<PrefabRef>(),ComponentType.ReadOnly<Game.Objects.Transform>(),ComponentType.Exclude<Deleted>(),ComponentType.Exclude<Temp>());
 extensions=GetEntityQuery(ComponentType.ReadOnly<Game.Buildings.Extension>(),ComponentType.ReadOnly<Owner>(),ComponentType.ReadOnly<PrefabRef>(),ComponentType.ReadOnly<Game.Objects.Transform>(),ComponentType.Exclude<Deleted>(),ComponentType.Exclude<Temp>());}
 string CID(Entity e)=>EntityManager.Exists(e)&&EntityManager.HasComponent<PrefabRef>(e)?prefabs.GetPrefab<PrefabBase>(EntityManager.GetComponentData<PrefabRef>(e).m_Prefab)?.asset?.id.guid.ToString():null;
 void Fail(string s){LastFailure=s;Mod.Log.Warn(s);}
 protected override void OnGameLoadingComplete(Colossal.Serialization.Entities.Purpose purpose,GameMode mode){base.OnGameLoadingComplete(purpose,mode);ready=false;reviewed.Clear();definitions.Clear();awaiting.Clear();Array.Clear(parentPrefabs,0,2);Array.Clear(loungePrefabs,0,2);SubmittedAmenities=VerifiedAmenities=0;LastFailure=null;if(mode!=GameMode.Game||!Mod.IsPatched)return;
 EntityManager.CompleteAllTrackedJobs();using(var q=EntityManager.CreateEntityQuery(ComponentType.ReadOnly<PrefabData>()))using(var es=q.ToEntityArray(Allocator.Temp))foreach(var e in es){if(!prefabs.TryGetPrefab<PrefabBase>(EntityManager.GetComponentData<PrefabData>(e),out var p)||p?.asset==null)continue;string cid=p.asset.id.guid.ToString();for(int i=0;i<2;i++){
 if(cid==Parents[i])parentPrefabs[i]=e;if(cid!=Lounges[i])continue;
 var lp=p.GetComponent<Game.Prefabs.LeisureProvider>();var ap=p.GetComponent<LeisureProfile>();var visit=p.GetComponent<VisitLocation>();
 if(!(p is BuildingPrefab)||!EntityManager.HasComponent<BuildingData>(e)||lp==null||lp.m_LeisureType!=Game.Agents.LeisureType.CityIndoors||lp.m_Efficiency!=50||ap==null||ap.m_LeisureTier!=LeisureTier.Custom||ap.m_CustomLeisurePoints!=byte.MaxValue||visit?.m_Capacity!=20||p.GetComponent<BuildingProperties>()!=null||p.GetComponent<ServiceUpgrade>()!=null||p.GetComponent<UIObject>()!=null){Fail("Indoor amenity definition differs from reviewed visitor-only profile.");return;}loungePrefabs[i]=e;}}
 ready=parentPrefabs[0]!=Entity.Null&&parentPrefabs[1]!=Entity.Null&&loungePrefabs[0]!=Entity.Null&&loungePrefabs[1]!=Entity.Null;
 if(!ready)Fail("Indoor lounge definitions missing; paid venues preserved without mutation.");}
 bool Installed(Entity parent,out Entity root){root=Entity.Null;if(!EntityManager.Exists(parent)||EntityManager.HasComponent<Deleted>(parent)||!EntityManager.HasComponent<Owner>(parent))return false;root=EntityManager.GetComponentData<Owner>(parent).m_Owner;if(CID(root)!=Mod.TowerCID||!EntityManager.HasBuffer<Game.Buildings.InstalledUpgrade>(root)||!EntityManager.HasComponent<Game.Objects.Transform>(root))return false;bool installed=false;foreach(var u in EntityManager.GetBuffer<Game.Buildings.InstalledUpgrade>(root,true))installed|=u.m_Upgrade==parent;if(!installed)return false;var r=EntityManager.GetComponentData<Game.Objects.Transform>(root);var p=EntityManager.GetComponentData<Game.Objects.Transform>(parent);return math.distance(r.m_Position,p.m_Position)<.005f&&math.abs(math.dot(r.m_Rotation.value,p.m_Rotation.value))>.99999f;}
 int Count(Entity parent,int i){int count=0;using(var es=buildings.ToEntityArray(Allocator.Temp))foreach(var e in es)if(EntityManager.GetComponentData<Owner>(e).m_Owner==parent&&EntityManager.GetComponentData<PrefabRef>(e).m_Prefab==loungePrefabs[i])count++;return count;}
 void Review(Entity parent,int i){if(reviewed.Contains(parent)||!Installed(parent,out var root))return;reviewed.Add(parent);EntityManager.CompleteAllTrackedJobs();int count=Count(parent,i);if(count>1){Fail("Duplicate owned Indoor lounges; automatic changes stopped.");return;}if(count==1){VerifiedAmenities++;return;}
 if(!EntityManager.HasBuffer<Game.Objects.SubObject>(parent))EntityManager.AddBuffer<Game.Objects.SubObject>(parent);
 var t=EntityManager.GetComponentData<Game.Objects.Transform>(root);var d=EntityManager.CreateEntity(ComponentType.ReadWrite<CreationDefinition>(),ComponentType.ReadWrite<ObjectDefinition>(),ComponentType.ReadWrite<Updated>());
 EntityManager.SetComponentData(d,new CreationDefinition{m_Prefab=loungePrefabs[i],m_Owner=parent,m_Flags=CreationFlags.Permanent,m_RandomSeed=unchecked(parent.Index*397+i*31+701)});
 EntityManager.SetComponentData(d,new ObjectDefinition{m_Position=t.m_Position,m_Rotation=t.m_Rotation,m_LocalPosition=float3.zero,m_LocalRotation=quaternion.identity,m_Scale=new float3(1),m_IsDecoration=false,m_ParentMesh=-1,m_GroupIndex=0,m_Probability=100,m_PrefabSubIndex=-1});definitions.Add(d);awaiting.Add(parent);SubmittedAmenities++;Mod.Log.Info("Submitted one native owned Indoor lounge for "+Parents[i]);}
 protected override void OnUpdate(){if(!ready||!Mod.IsPatched)return;
 if(awaiting.Count>0){EntityManager.CompleteAllTrackedJobs();foreach(var p in awaiting){if(!Installed(p,out var root))continue;int i=EntityManager.GetComponentData<PrefabRef>(p).m_Prefab==parentPrefabs[0]?0:1;if(Count(p,i)==1)VerifiedAmenities++;else Fail("Native Indoor creation incomplete or duplicate; retries suppressed.");}awaiting.Clear();}
 using(var es=buildings.ToEntityArray(Allocator.Temp))foreach(var e in es)if(EntityManager.GetComponentData<PrefabRef>(e).m_Prefab==parentPrefabs[0])Review(e,0);
 using(var es=extensions.ToEntityArray(Allocator.Temp))foreach(var e in es)if(EntityManager.GetComponentData<PrefabRef>(e).m_Prefab==parentPrefabs[1])Review(e,1);}
 internal void CleanupDefinitions(){if(definitions.Count==0)return;EntityManager.CompleteAllTrackedJobs();foreach(var e in definitions)if(EntityManager.Exists(e)&&EntityManager.HasComponent<CreationDefinition>(e))EntityManager.DestroyEntity(e);definitions.Clear();}
}
public sealed partial class IndoorAmenityCleanupSystem:GameSystemBase {protected override void OnUpdate(){if(Mod.IsPatched)World.GetExistingSystemManaged<IndoorAmenitySystem>()?.CleanupDefinitions();}}
}
