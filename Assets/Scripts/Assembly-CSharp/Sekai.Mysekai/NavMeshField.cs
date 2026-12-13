using System;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.ApiData;
using UnityEngine;
using UnityEngine.AI;

namespace Sekai.Mysekai
{
	public class NavMeshField : global::UnityEngine.MonoBehaviour
	{
		private global::UnityEngine.AI.NavMeshSurface _surface;

		private readonly global::UnityEngine.Vector3 EntranceSize = new global::UnityEngine.Vector3
		{
			x = 5f,
			z = 5f
		};

		private int _siteId;

		private global::UnityEngine.Bounds _Bounds;

		private readonly global::UnityEngine.Vector3 _siteCenter = global::UnityEngine.Vector3.zero;

		private const int HOME_SITE_TILE_SIZE = 100;

		public global::UnityEngine.Bounds Bounds
		{
			get
			{
				return _Bounds;
			}
			private set
			{
				_Bounds = value;
			}
		}

		public void Initialize(int siteId, global::System.Action onCompletedRebuildNavMesh = null)
		{
			if (global::CP.GameObjectUtility.IsNull(_surface))
			{
				_surface = gameObject.AddComponent<global::UnityEngine.AI.NavMeshSurface>();
			}
			InitializeNavMesh(siteId, _surface);
			transform.localPosition = global::UnityEngine.Vector3.zero;
			global::UnityEngine.AI.NavMeshSurface surface = _surface;
			surface.collectObjects = global::UnityEngine.AI.CollectObjects.Volume;
			surface.agentTypeID = MysekaiUtility.GetMysekaiAgentTypeId();
			_surface.layerMask = global::UnityEngine.LayerMask.GetMask("MysekaiNavMeshBuildTarget");
			_surface.useGeometry = global::UnityEngine.AI.NavMeshCollectGeometry.PhysicsColliders;
			int mysekaiRank = MysekaiUtility.GetMysekaiRank();
			global::Sekai.ApiData.MasterMysekaiSiteLayout masterMysekaiSiteLayout = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiSiteLayout(_siteId, MysekaiLayoutType.floor, mysekaiRank);
			int x;
			int z;
			if (masterMysekaiSiteLayout != null)
			{
				x = masterMysekaiSiteLayout.SiteGridCount.x;
				int y = masterMysekaiSiteLayout.SiteGridCount.y;
				z = masterMysekaiSiteLayout.SiteGridCount.z;
			}
			else
			{
				x = global::UnityEngine.Vector3Int.zero.x;
				int y2 = global::UnityEngine.Vector3Int.zero.y;
				z = global::UnityEngine.Vector3Int.zero.z;
			}
			float x2 = MysekaiConstants.TILE_SIZE.x;
			SetUp(x2 * (float)x, MysekaiConstants.NAVMESH_DATA_AREA_HEIGHT, MysekaiConstants.TILE_SIZE.z * (float)z, onCompletedRebuildNavMesh);
		}

		public async global::Cysharp.Threading.Tasks.UniTask InitializeAsync(int siteId)
		{
			if (global::CP.GameObjectUtility.IsNull(_surface))
			{
				_surface = gameObject.AddComponent<global::UnityEngine.AI.NavMeshSurface>();
			}
			InitializeNavMesh(siteId, _surface);
			transform.localPosition = global::UnityEngine.Vector3.zero;
			global::UnityEngine.AI.NavMeshSurface surface = _surface;
			surface.collectObjects = global::UnityEngine.AI.CollectObjects.Volume;
			surface.agentTypeID = MysekaiUtility.GetMysekaiAgentTypeId();
			_surface.layerMask = global::UnityEngine.LayerMask.GetMask("MysekaiNavMeshBuildTarget");
			_surface.useGeometry = global::UnityEngine.AI.NavMeshCollectGeometry.PhysicsColliders;
			await SetUpAsync(siteId);
		}

		public void Initialize(global::Sekai.MysekaiSiteType siteType, float width, float height, float depth, global::System.Action onCompletedRebuildNavMesh = null)
		{
			if (global::CP.GameObjectUtility.IsNull(_surface))
			{
				_surface = gameObject.AddComponent<global::UnityEngine.AI.NavMeshSurface>();
			}
			InitializeNavMesh(siteType, _surface);
			transform.localPosition = global::UnityEngine.Vector3.zero;
			global::UnityEngine.AI.NavMeshSurface surface = _surface;
			surface.collectObjects = global::UnityEngine.AI.CollectObjects.Volume;
			surface.agentTypeID = MysekaiUtility.GetMysekaiAgentTypeId();
			_surface.layerMask = global::UnityEngine.LayerMask.GetMask("MysekaiNavMeshBuildTarget");
			_surface.useGeometry = global::UnityEngine.AI.NavMeshCollectGeometry.PhysicsColliders;
			SetUp(width, height, depth, onCompletedRebuildNavMesh);
		}

		public async global::Cysharp.Threading.Tasks.UniTask SetUpAsync(int siteId)
		{
			_siteId = siteId;
			int mysekaiRank = MysekaiUtility.GetMysekaiRank();
			global::Sekai.ApiData.MasterMysekaiSiteLayout masterMysekaiSiteLayout = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiSiteLayout(_siteId, MysekaiLayoutType.floor, mysekaiRank);
			int x;
			int z;
			if (masterMysekaiSiteLayout != null)
			{
				x = masterMysekaiSiteLayout.SiteGridCount.x;
				z = masterMysekaiSiteLayout.SiteGridCount.z;
			}
			else
			{
				x = global::UnityEngine.Vector3Int.zero.x;
				z = global::UnityEngine.Vector3Int.zero.z;
			}
			global::UnityEngine.AI.NavMeshSurface surface = _surface;
			float z2 = MysekaiConstants.TILE_SIZE.z;
			float x2 = MysekaiConstants.TILE_SIZE.x;
			float nAVMESH_DATA_AREA_HEIGHT = MysekaiConstants.NAVMESH_DATA_AREA_HEIGHT;
			surface.size = new global::UnityEngine.Vector3
			{
				x = x2 * (float)x,
				y = nAVMESH_DATA_AREA_HEIGHT,
				z = z2 * (float)z
			};
			_surface.center = _siteCenter;
			await RebuildNavMesh();
			await global::Cysharp.Threading.Tasks.UniTask.Yield();
			float agentRadius = _surface.GetBuildSettings().agentRadius;
			global::UnityEngine.AI.NavMeshSurface surface2 = _surface;
			global::UnityEngine.AI.NavMeshData navMeshData = surface2.navMeshData;
			if (navMeshData is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::UnityEngine.Vector3 center = surface2.center;
			global::UnityEngine.Bounds sourceBounds = navMeshData.sourceBounds;
			_Bounds.center = center;
			_Bounds.extents = new global::UnityEngine.Vector3
			{
				x = (sourceBounds.extents.x + sourceBounds.extents.x - (agentRadius + agentRadius)) * 0.5f,
				y = (sourceBounds.extents.y + sourceBounds.extents.y) * 0.5f,
				z = (sourceBounds.extents.z + sourceBounds.extents.z - (agentRadius + agentRadius)) * 0.5f
			};
		}

		public async global::Cysharp.Threading.Tasks.UniTask SetUpMyRoomField(int siteId, global::System.Threading.CancellationToken token = default(global::System.Threading.CancellationToken))
		{
			_siteId = siteId;
			int mysekaiRank = MysekaiUtility.GetMysekaiRank();
			global::Sekai.ApiData.MasterMysekaiSiteLayout masterMysekaiSiteLayout = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiSiteLayout(_siteId, MysekaiLayoutType.floor, mysekaiRank);
			int x;
			int z;
			if (masterMysekaiSiteLayout != null)
			{
				x = masterMysekaiSiteLayout.SiteGridCount.x;
				z = masterMysekaiSiteLayout.SiteGridCount.z;
			}
			else
			{
				x = global::UnityEngine.Vector3Int.zero.x;
				z = global::UnityEngine.Vector3Int.zero.z;
			}
			global::UnityEngine.AI.NavMeshSurface surface = _surface;
			if (surface is null)
			{
				throw new global::System.NullReferenceException();
			}
			float z2 = EntranceSize.z;
			float x2 = EntranceSize.x;
			float y = EntranceSize.y;
			float x3 = MysekaiConstants.TILE_SIZE.x;
			float z3 = MysekaiConstants.TILE_SIZE.z;
			float nAVMESH_DATA_AREA_HEIGHT = MysekaiConstants.NAVMESH_DATA_AREA_HEIGHT;
			surface.size = new global::UnityEngine.Vector3
			{
				x = x3 * (float)x + x2,
				y = nAVMESH_DATA_AREA_HEIGHT + y,
				z = z3 * (float)z + z2
			};
			_surface.center = _siteCenter;
			await RebuildNavMesh(token);
			float agentRadius = _surface.GetBuildSettings().agentRadius;
			global::UnityEngine.AI.NavMeshSurface surface2 = _surface;
			global::UnityEngine.AI.NavMeshData navMeshData = surface2.navMeshData;
			if (navMeshData is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::UnityEngine.Vector3 center = surface2.center;
			global::UnityEngine.Bounds sourceBounds = navMeshData.sourceBounds;
			_Bounds.center = center;
			_Bounds.extents = new global::UnityEngine.Vector3
			{
				x = (sourceBounds.extents.x + sourceBounds.extents.x - (agentRadius + agentRadius)) * 0.5f,
				y = (sourceBounds.extents.y + sourceBounds.extents.y) * 0.5f,
				z = (sourceBounds.extents.z + sourceBounds.extents.z - (agentRadius + agentRadius)) * 0.5f
			};
		}

		public void SetUp(float width, float height, float depth, global::System.Action onCompleted = null)
		{
			_surface.size = new global::UnityEngine.Vector3
			{
				x = width,
				y = height,
				z = depth
			};
			_surface.center = _siteCenter;
			RebuildNavMesh().ContinueWith((bool _) =>
			{
				RebuildNavMeshOnCompleted(onCompleted);
			}).Forget();
		}

		private void RebuildNavMeshOnCompleted(global::System.Action onCompleted)
		{
			float agentRadius = _surface.GetBuildSettings().agentRadius;
			global::UnityEngine.AI.NavMeshSurface surface = _surface;
			global::UnityEngine.AI.NavMeshData navMeshData = surface.navMeshData;
			if (navMeshData is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::UnityEngine.Vector3 center = surface.center;
			global::UnityEngine.Bounds sourceBounds = navMeshData.sourceBounds;
			_Bounds.center = center;
			_Bounds.extents = new global::UnityEngine.Vector3
			{
				x = (sourceBounds.extents.x + sourceBounds.extents.x - (agentRadius + agentRadius)) * 0.5f,
				y = (sourceBounds.extents.y + sourceBounds.extents.y) * 0.5f,
				z = (sourceBounds.extents.z + sourceBounds.extents.z - (agentRadius + agentRadius)) * 0.5f
			};
			onCompleted?.Invoke();
		}

		private static void InitializeNavMesh(int siteId, global::UnityEngine.AI.NavMeshSurface surface)
		{
			global::Sekai.ApiData.MasterMysekaiSite masterMysekaiSite = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiSite(siteId);
			if (masterMysekaiSite != null)
			{
				InitializeNavMesh(masterMysekaiSite.SiteType, surface);
				return;
			}
			surface.overrideVoxelSize = true;
			surface.voxelSize = 0.01f;
		}

		private static void InitializeNavMesh(global::Sekai.MysekaiSiteType siteType, global::UnityEngine.AI.NavMeshSurface surface)
		{
			if ((uint)siteType >= 4u)
			{
				surface.overrideVoxelSize = true;
				surface.voxelSize = (((uint)(siteType + -4) <= 4u) ? 0.05f : 0.01f);
				return;
			}
			surface.overrideVoxelSize = true;
			surface.voxelSize = 0.01f;
			surface.overrideTileSize = true;
			surface.tileSize = 100;
		}

		public async global::Cysharp.Threading.Tasks.UniTask<bool> RebuildNavMesh(global::System.Threading.CancellationToken token = default(global::System.Threading.CancellationToken))
		{
			bool result;
			try
			{
				bool flag = _surface.navMeshData != null;
				global::UnityEngine.AI.NavMeshSurface surface = _surface;
				if (flag)
				{
					await surface.UpdateNavMesh(surface.navMeshData).ToUniTask(null, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, token);
				}
				else
				{
					surface.BuildNavMesh();
				}
			}
			catch (global::System.Exception ex)
			{
				if (ex is global::System.OperationCanceledException)
				{
					global::CP.LogUtility.LogError("ナビメッシュビルドがキャンセルされました！ > " + ex.Message);
					result = false;
					return result;
				}
				throw ex;
			}
			result = true;
			return result;
		}
	}
}
