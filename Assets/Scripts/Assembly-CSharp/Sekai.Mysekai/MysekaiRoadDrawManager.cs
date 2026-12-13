using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class MysekaiRoadDrawManager : MysekaiSingletonMonoBehaviour<MysekaiRoadDrawManager>
	{
		private const float TIMEOUT_TIME = 30f;

		private const string MATERIAL_ASSET_NAME = "mat_common_road_instancing";

		private const string MATERIAL_RESOURCE_PATH = "OnDemand/mysekai/fixture/road_common/material/mat_common_road_instancing";

		private const string MATERIAL_BUNDLE_NAME = "mysekai/fixture/road_common";

		private readonly global::System.Collections.Generic.Dictionary<global::Sekai.MysekaiFixtureId, global::Sekai.Mysekai.FixtureColorDataCollection> _colorDataCollectionDict = new global::System.Collections.Generic.Dictionary<global::Sekai.MysekaiFixtureId, global::Sekai.Mysekai.FixtureColorDataCollection>();

		private global::UnityEngine.Material _templateMaterial;

		private readonly global::System.Collections.Generic.HashSet<global::Sekai.Mysekai.MysekaiRoadInstancingDrawer> _drawerHashSet = new global::System.Collections.Generic.HashSet<global::Sekai.Mysekai.MysekaiRoadInstancingDrawer>();

		private MysekaiMaterialBuilder _materialBuilder;

		[global::System.Diagnostics.ConditionalAttribute("UNITY_EDITOR")]
		public void OnShaderCompiled()
		{
			foreach (MysekaiRoadInstancingDrawer item in _drawerHashSet)
			{
				if (!(item == null))
				{
					item.BindMaterialGraphicsBuffer();
				}
			}
		}

		public void RegisterColorData(int fixtureId, FixtureColorDataCollection colorDataCollection)
		{
			_colorDataCollectionDict[(global::Sekai.MysekaiFixtureId)fixtureId] = colorDataCollection;
		}

		public async global::Cysharp.Threading.Tasks.UniTask Setup(bool useAssetBundle = true, global::System.Threading.CancellationToken ct = default(global::System.Threading.CancellationToken))
		{
			_materialBuilder = new MysekaiMaterialBuilder();
			await LoadMaterial(useAssetBundle, ct);
			if (_templateMaterial == null)
			{
				global::CP.LogUtility.LogError($"マテリアルがロードできなかったため、GPUインスタンシングで道を描画できません useAssetBundle={useAssetBundle}");
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask LoadMaterial(bool useAssetBundle, global::System.Threading.CancellationToken ct)
		{
			if (useAssetBundle)
			{
				using global::System.Threading.CancellationTokenSource cancellationTokenSource = global::System.Threading.CancellationTokenSource.CreateLinkedTokenSource(ct, new global::Cysharp.Threading.Tasks.TimeoutController().Timeout(global::System.TimeSpan.FromSeconds(30.0)));
				_templateMaterial = await global::Sekai.AssetBundleUtility.LoadOrDownloadAsset_Old<global::UnityEngine.Material>("mysekai/fixture/road_common", "mat_common_road_instancing", disposeAssetBundle: false, cancellationTokenSource.Token);
				if (cancellationTokenSource.IsCancellationRequested)
				{
					return;
				}
				if (_templateMaterial == null)
				{
					_templateMaterial = global::UnityEngine.Resources.Load<global::UnityEngine.Material>("OnDemand/mysekai/fixture/road_common/material/mat_common_road_instancing");
					_ = _templateMaterial == null;
				}
				if (_templateMaterial != null)
				{
					_materialBuilder.BuildMaterial(_templateMaterial);
					_templateMaterial.SetPhenomenaLighting(on: true);
				}
			}
			else
			{
				_templateMaterial = global::UnityEngine.Resources.Load<global::UnityEngine.Material>("OnDemand/mysekai/fixture/road_common/material/mat_common_road_instancing");
				_ = _templateMaterial == null;
			}
		}

		public void RegisterRoad(int fixtureId, int colorId, RoadCell roadCell, global::UnityEngine.Texture2D texture, global::UnityEngine.Mesh mesh)
		{
			if (texture == null)
			{
				global::CP.LogUtility.LogError("RoadCellを登録しようとしましたが、テクスチャが存在しないため描画できません");
			}
			else
			{
				GetOrCreateDrawer((global::Sekai.MysekaiFixtureId)fixtureId, (global::Sekai.MysekaiFixtureColorId)colorId, mesh)?.RegisterRoad(roadCell);
			}
		}

		public void RegisterRoad(int fixtureId, int colorId, RoadView roadView)
		{
			roadView.SetupRenderer(preview: false);
			GetOrCreateDrawer((global::Sekai.MysekaiFixtureId)fixtureId, (global::Sekai.MysekaiFixtureColorId)colorId, roadView.RoadMesh)?.RegisterRoad(roadView);
		}

		[global::JetBrains.Annotations.CanBeNullAttribute]
		private MysekaiRoadInstancingDrawer GetOrCreateDrawer(global::Sekai.MysekaiFixtureId fixtureId, global::Sekai.MysekaiFixtureColorId colorId, global::UnityEngine.Mesh mesh)
		{
			MysekaiRoadInstancingDrawer mysekaiRoadInstancingDrawer;
			if (_colorDataCollectionDict.TryGetValue(fixtureId, out var value))
			{
				FixtureColorData fixtureColorData = value.Get(colorId);
				if (fixtureColorData != null)
				{
					mysekaiRoadInstancingDrawer = FindDrawer(fixtureId, colorId);
					if (mysekaiRoadInstancingDrawer != null)
					{
						if (fixtureColorData.Texture == null)
						{
							global::CP.LogUtility.LogError($"道のカラバリのテクスチャが破棄されています fixtureId={fixtureId} colorId={colorId}");
						}
						mysekaiRoadInstancingDrawer.Setup(fixtureId, colorId, fixtureColorData.Texture, _templateMaterial, mesh);
					}
					else
					{
						mysekaiRoadInstancingDrawer = new global::UnityEngine.GameObject("MysekaiRoadInstancingDrawer").AddComponent<MysekaiRoadInstancingDrawer>();
						mysekaiRoadInstancingDrawer.transform.SetParent(transform, worldPositionStays: false);
						mysekaiRoadInstancingDrawer.Setup(fixtureId, colorId, fixtureColorData.Texture, _templateMaterial, mesh);
						bool flag = _drawerHashSet.Add(mysekaiRoadInstancingDrawer);
					}
				}
				else
				{
					global::CP.LogUtility.LogError($"カラバリデータが取得できないため、道を描画できません fixtureId={fixtureId} colorId={colorId}");
					mysekaiRoadInstancingDrawer = null;
				}
			}
			else
			{
				global::CP.LogUtility.LogError($"カラバリデータのコレクションが登録されていないため、道を描画できません fixtureId={fixtureId}");
				mysekaiRoadInstancingDrawer = null;
			}
			return mysekaiRoadInstancingDrawer;
		}

		public void RefreshRendering()
		{
			foreach (MysekaiRoadInstancingDrawer item in _drawerHashSet)
			{
				item.ReAllocateBuffer();
			}
		}

		private void Dispose()
		{
			_colorDataCollectionDict.Clear();
			foreach (MysekaiRoadInstancingDrawer item in _drawerHashSet)
			{
				if (!(item == null))
				{
					item.Dispose();
					UnityEngine.Object.Destroy(item.gameObject);
				}
			}
			_drawerHashSet.Clear();
		}

		private void Update()
		{
			Render();
		}

		public void Render()
		{
			foreach (MysekaiRoadInstancingDrawer item in _drawerHashSet)
			{
				item.OnUpdate();
			}
		}

		protected override void OnDestroy()
		{
			Dispose();
			base.OnDestroy();
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		private MysekaiRoadInstancingDrawer FindDrawer(global::Sekai.MysekaiFixtureId fixtureId, global::Sekai.MysekaiFixtureColorId colorId)
		{
			foreach (MysekaiRoadInstancingDrawer item in _drawerHashSet)
			{
				if (!(item.FixtureId == fixtureId) || !(item.FixtureColorId == colorId))
				{
					continue;
				}
				return item;
			}
			return null;
		}

		public void RefreshRoadMatrix()
		{
			foreach (MysekaiRoadInstancingDrawer item in _drawerHashSet)
			{
				item.RefreshRoadMatrix();
			}
		}

		public void ClearRoadCache()
		{
			foreach (MysekaiRoadInstancingDrawer item in _drawerHashSet)
			{
				item.ClearRoadCache();
			}
		}
	}
}
