using System;
using System.Collections.Generic;
using CP;
using JetBrains.Annotations;
using NaughtyAttributes;
using Sekai.Mysekai.Data;
using Sekai.Rendering.Mysekai;
using UnityEngine;

namespace Sekai.Mysekai.HUD
{
	public class WallTileGridController : global::UnityEngine.MonoBehaviour, global::System.IDisposable
	{
		[global::NaughtyAttributes.ShowNonSerializedFieldAttribute]
		private GridType _gridType;

		[global::JetBrains.Annotations.CanBeNullAttribute]
		private Grid2DFaceUber _tileGrid;

		private readonly global::System.Collections.Generic.List<global::Sekai.Mysekai.HUD.FloatingGridFace> _floatingGridFaces = new global::System.Collections.Generic.List<global::Sekai.Mysekai.HUD.FloatingGridFace>();

		private Grid2DModel _model;

		private global::Sekai.Mysekai.Data.MaterialRenderingSettings _settings;

		private global::Sekai.Mysekai.GridBound _bound;

		private TileGridViewModel _viewModel;

		public Grid2DModel Model => _model;

		private MysekaiGridSettings Settings => MysekaiGridManager.Settings;

		public GridType GridType => _gridType;

		private MaterialLibrary MaterialLibrary => MysekaiGridManager.Settings.WallMaterialLibrary;

		public void Setup(global::Sekai.Mysekai.GridBound bound, Grid2DModel model, GridType gridType)
		{
			Grid2DFaceUber tileGrid = _tileGrid;
			_gridType = gridType;
			if (tileGrid is null)
			{
				_tileGrid = GridFactory.CreateGrid2DFaceUber(transform);
				tileGrid = _tileGrid;
			}
			if (tileGrid != null)
			{
				_tileGrid.transform.localPosition = global::UnityEngine.Vector3.zero;
			}
			name += _gridType;
			_model = model;
			_bound = bound;
			if (_model != null)
			{
				_viewModel = new TileGridViewModel(_gridType);
				if (_settings == null)
				{
					_settings = global::Sekai.Mysekai.MysekaiGraphicsConfigLoader.LoadFromResource().GetMaterialRenderingSettings(global::Sekai.Rendering.Mysekai.ShaderAttribute.WallGrid);
				}
				RebuildMesh(_model, _viewModel);
			}
			else
			{
				global::CP.LogUtility.LogError("WallGridModel が 設定されていません");
			}
		}

		public void Refresh(Grid2DModel model)
		{
			_model = model;
			Grid2DModel model2 = _model;
			if (model2 != null)
			{
				TileGridViewModel viewModel = _viewModel;
				viewModel.RefreshViewModel(0f);
				RebuildMesh(model2, viewModel);
			}
			else
			{
				global::CP.LogUtility.LogError("WallGridModel が 設定されていません");
			}
		}

		private void RebuildMesh(Grid2DModel model, TileGridViewModel viewModel)
		{
			if (_tileGrid != null)
			{
				_tileGrid.Setup(model, _gridType, MysekaiGridManager.Settings.WallMaterialLibrary.UberMaterial);
			}
			RefreshFloatingGrid(model, viewModel);
		}

		private void RefreshFloatingGrid(Grid2DModel model, TileGridViewModel viewModel)
		{
			bool canPlaceFixture = model.CanPlaceFixture;
			MaterialLibrary wallMaterialLibrary = MysekaiGridManager.Settings.WallMaterialLibrary;
			global::Sekai.Mysekai.GridBound[] floatingGridBounds = model.FloatingGridBounds;
			int num;
			bool flag;
			if (floatingGridBounds != null)
			{
				num = floatingGridBounds.Length;
				flag = (uint)num >> 31 != 0;
			}
			else
			{
				num = 0;
				flag = false;
			}
			global::System.Collections.Generic.List<global::Sekai.Mysekai.HUD.FloatingGridFace> floatingGridFaces = _floatingGridFaces;
			global::UnityEngine.Material material = (canPlaceFixture ? wallMaterialLibrary.FloatingHighlightGridSafe : wallMaterialLibrary.FloatingHighlightGridAlert);
			long num2 = 0L;
			int num3 = 0;
			int count;
			while (true)
			{
				count = floatingGridFaces.Count;
				if ((uint)(num & ~((int)((flag ? 1u : 0u) << 31) >> 31)) == num2)
				{
					break;
				}
				if (num2 >= count)
				{
					floatingGridFaces.Add(GridFactory.CreateFloatingGridFace(transform));
				}
				_floatingGridFaces[num3].Refresh(model.FloatingGridBounds[(nint)num2], gridType: _gridType, material: material, fixtureStackHeight: viewModel.FixtureStackHeight);
				_floatingGridFaces[num3].gameObject.SetActive(value: true);
				floatingGridFaces = _floatingGridFaces;
				num2++;
				num3++;
			}
			if (count <= num)
			{
				return;
			}
			while (true)
			{
				floatingGridFaces[num].gameObject.SetActive(value: false);
				floatingGridFaces = _floatingGridFaces;
				if (num + 1 >= floatingGridFaces.Count)
				{
					break;
				}
				num++;
			}
		}

		public void SetShow()
		{
			gameObject.SetActive(value: true);
		}

		public void SetHide()
		{
			gameObject.SetActive(value: false);
		}

		public void Dispose()
		{
			if (_tileGrid != null)
			{
				_tileGrid.Dispose();
			}
		}
	}
}
