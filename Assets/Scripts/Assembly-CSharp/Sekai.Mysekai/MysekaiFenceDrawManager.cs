using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using CP;
using JetBrains.Annotations;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class MysekaiFenceDrawManager : MysekaiSingletonMonoBehaviour<MysekaiFenceDrawManager>
	{
		private readonly global::System.Collections.Generic.Dictionary<global::Sekai.MysekaiFixtureId, global::Sekai.Mysekai.FixtureColorDataCollection> _colorDataCollectionDict = new global::System.Collections.Generic.Dictionary<global::Sekai.MysekaiFixtureId, global::Sekai.Mysekai.FixtureColorDataCollection>();

		private readonly global::System.Collections.Generic.Dictionary<global::Sekai.MysekaiFixtureId, global::UnityEngine.Material> _fenceMaterialDict = new global::System.Collections.Generic.Dictionary<global::Sekai.MysekaiFixtureId, global::UnityEngine.Material>();

		private readonly global::System.Collections.Generic.Dictionary<global::Sekai.MysekaiFixtureId, global::Sekai.Mysekai.ColorFenceDrawDataCollection> _fenceDrawDataDict = new global::System.Collections.Generic.Dictionary<global::Sekai.MysekaiFixtureId, global::Sekai.Mysekai.ColorFenceDrawDataCollection>();

		private readonly global::System.Collections.Generic.Dictionary<global::Sekai.Mysekai.FenceMeshDrawData, global::Sekai.Mysekai.MysekaiFenceMeshInstancingDrawer> _drawers = new global::System.Collections.Generic.Dictionary<global::Sekai.Mysekai.FenceMeshDrawData, global::Sekai.Mysekai.MysekaiFenceMeshInstancingDrawer>();

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		private FixtureColorDataCollection GetFixtureColorDataCollectionDict(global::Sekai.MysekaiFixtureId fixtureId)
		{
			FixtureColorDataCollection value;
			return (!_colorDataCollectionDict.TryGetValue(fixtureId, out value)) ? null : value;
		}

		protected override void OnDestroy()
		{
			base.OnDestroy();
			_fenceMaterialDict.Clear();
			_colorDataCollectionDict.Clear();
			_fenceDrawDataDict.Clear();
		}

		private void Update()
		{
			Render();
		}

		public void Render()
		{
			foreach (global::System.Collections.Generic.KeyValuePair<global::Sekai.Mysekai.FenceMeshDrawData, global::Sekai.Mysekai.MysekaiFenceMeshInstancingDrawer> drawer in _drawers)
			{
				drawer.Value.Render();
			}
		}

		private void RefreshFenceDrawers(ColorFenceDrawDataCollection data)
		{
			foreach (global::System.Collections.Generic.KeyValuePair<global::Sekai.MysekaiFixtureColorId, global::Sekai.Mysekai.ColorFenceDrawData> colorVariationData in data.colorVariationDatas)
			{
				RefreshFenceColorVariationDrawers(colorVariationData.Value);
			}
		}

		private void RefreshFenceColorVariationDrawers(ColorFenceDrawData data)
		{
			foreach (global::System.Collections.Generic.KeyValuePair<global::UnityEngine.Mesh, global::Sekai.Mysekai.FenceMeshDrawData> meshData in data.meshDatas)
			{
				RefreshFenceDrawer(meshData.Value);
			}
		}

		private void RefreshFenceDrawer(FenceMeshDrawData data)
		{
			MysekaiFenceMeshInstancingDrawer mysekaiFenceMeshInstancingDrawer;
			if (_drawers.TryGetValue(data, out var value))
			{
				mysekaiFenceMeshInstancingDrawer = value;
			}
			else
			{
				mysekaiFenceMeshInstancingDrawer = new global::UnityEngine.GameObject("MysekaiFenceMeshInstancingDrawer").AddComponent<MysekaiFenceMeshInstancingDrawer>();
				mysekaiFenceMeshInstancingDrawer.transform.SetParent(transform);
				_drawers.Add(data, mysekaiFenceMeshInstancingDrawer);
				mysekaiFenceMeshInstancingDrawer.Setup(data.texture, data.material, data.mesh);
			}
			mysekaiFenceMeshInstancingDrawer.BindTransforms(data.transforms);
			mysekaiFenceMeshInstancingDrawer.UpdateMatrix();
		}

		private void UnregisterTransforms()
		{
			foreach (global::System.Collections.Generic.KeyValuePair<global::Sekai.MysekaiFixtureId, global::Sekai.Mysekai.ColorFenceDrawDataCollection> item in _fenceDrawDataDict)
			{
				item.Value.UnregisterTransforms();
			}
		}

		public void RegisterColorData(global::Sekai.MysekaiFixtureId fixtureId, FixtureColorDataCollection colorDataCollection, [global::JetBrains.Annotations.CanBeNullAttribute] global::UnityEngine.Material material)
		{
			if (!_fenceMaterialDict.TryGetValue(fixtureId, out var value) || !(value != null))
			{
				if (material != null)
				{
					material.enableInstancing = true;
				}
				_fenceMaterialDict[fixtureId] = material;
				_colorDataCollectionDict[fixtureId] = colorDataCollection;
			}
		}

		private void RegisterFenceTransform(FixtureController fixtureController)
		{
			global::Sekai.MysekaiFixtureId fixtureId = (global::Sekai.MysekaiFixtureId)fixtureController._model.FixtureId;
			global::Sekai.MysekaiFixtureColorId colorId = (global::Sekai.MysekaiFixtureColorId)fixtureController._model.ColorId;
			if (!fixtureController.ViewObject.TryGetComponent<FenceView>(out var component))
			{
				return;
			}
			global::UnityEngine.MeshFilter[] meshFilters = component.MeshFilters;
			if (meshFilters.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				global::UnityEngine.MeshFilter meshFilter = meshFilters[(nint)num];
				global::UnityEngine.Mesh sharedMesh = meshFilter.sharedMesh;
				if (sharedMesh == null)
				{
					global::CP.LogUtility.LogError("Meshが外れたFenceが存在します 階層: " + global::CP.GameObjectUtility.GetHierarchyPath(meshFilter.transform));
				}
				else
				{
					bool flag = GetOrAddFenceDrawData(fixtureId, colorId, sharedMesh).transforms.Add(meshFilter.transform);
				}
				if (num2 + 1 >= meshFilters.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		[JetBrains.Annotations.NotNull]
		private FenceMeshDrawData GetOrAddFenceDrawData(global::Sekai.MysekaiFixtureId fixtureId, global::Sekai.MysekaiFixtureColorId colorId, global::UnityEngine.Mesh mesh)
		{
			ColorFenceDrawDataCollection colorFenceDrawDataCollection;
			if (_fenceDrawDataDict.TryGetValue(fixtureId, out var value))
			{
				colorFenceDrawDataCollection = value;
			}
			else
			{
				colorFenceDrawDataCollection = new ColorFenceDrawDataCollection();
				_fenceDrawDataDict.Add(fixtureId, colorFenceDrawDataCollection);
			}
			ColorFenceDrawData colorFenceDrawData;
			if (colorFenceDrawDataCollection.colorVariationDatas.TryGetValue(colorId, out var value2))
			{
				colorFenceDrawData = value2;
			}
			else
			{
				colorFenceDrawData = new ColorFenceDrawData();
				colorFenceDrawDataCollection.colorVariationDatas.Add(colorId, colorFenceDrawData);
			}
			FenceMeshDrawData fenceMeshDrawData;
			if (colorFenceDrawData.meshDatas.TryGetValue(mesh, out var value3))
			{
				fenceMeshDrawData = value3;
			}
			else
			{
				if (_fenceMaterialDict.TryGetValue(fixtureId, out var value4))
				{
					bool flag = value4 == null;
				}
				FixtureColorDataCollection fixtureColorDataCollectionDict = GetFixtureColorDataCollectionDict(fixtureId);
				int num = ((global::Sekai.MysekaiFixtureColorId)colorId).AsArrayIndex();
				fenceMeshDrawData = new FenceMeshDrawData((fixtureColorDataCollectionDict == null) ? null : fixtureColorDataCollectionDict.Colors[num]?.Texture, value4, mesh);
				colorFenceDrawData.meshDatas.Add(mesh, fenceMeshDrawData);
			}
			return fenceMeshDrawData;
		}

		public void RefreshFenceMatrix([global::JetBrains.Annotations.ItemNotNullAttribute] global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.FixtureController> fixtures)
		{
			UnregisterTransforms();
			foreach (FixtureController fixture in fixtures)
			{
				if (fixture._model.FixtureHandleType == global::Sekai.MysekaiFixtureHandleType.fence)
				{
					RegisterFenceTransform(fixture);
				}
			}
			foreach (global::System.Collections.Generic.KeyValuePair<global::Sekai.MysekaiFixtureId, global::Sekai.Mysekai.ColorFenceDrawDataCollection> item in _fenceDrawDataDict)
			{
				RefreshFenceDrawers(item.Value);
			}
		}

		public void UpdateFenceMatrix()
		{
			foreach (global::System.Collections.Generic.KeyValuePair<global::Sekai.Mysekai.FenceMeshDrawData, global::Sekai.Mysekai.MysekaiFenceMeshInstancingDrawer> drawer in _drawers)
			{
				drawer.Value.UpdateMatrix();
			}
		}

		public void Show()
		{
			foreach (global::System.Collections.Generic.KeyValuePair<global::Sekai.Mysekai.FenceMeshDrawData, global::Sekai.Mysekai.MysekaiFenceMeshInstancingDrawer> drawer in _drawers)
			{
				if (drawer.Value is null)
				{
					throw new global::System.NullReferenceException();
				}
				drawer.Value.Show();
			}
		}

		public void Hide()
		{
			foreach (global::System.Collections.Generic.KeyValuePair<global::Sekai.Mysekai.FenceMeshDrawData, global::Sekai.Mysekai.MysekaiFenceMeshInstancingDrawer> drawer in _drawers)
			{
				if (drawer.Value is null)
				{
					throw new global::System.NullReferenceException();
				}
				drawer.Value.Hide();
			}
		}
	}
}
