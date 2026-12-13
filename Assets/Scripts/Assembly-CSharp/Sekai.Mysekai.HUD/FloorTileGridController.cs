using System;
using System.Collections.Generic;
using CP;
using JetBrains.Annotations;
using Sekai.Mysekai.Data;
using Sekai.Rendering.Mysekai;
using UnityEngine;

namespace Sekai.Mysekai.HUD
{
	public class FloorTileGridController : global::UnityEngine.MonoBehaviour, global::System.IDisposable
	{
		[global::JetBrains.Annotations.CanBeNullAttribute]
		private Grid2DFaceUber _tileGrid;

		private readonly global::System.Collections.Generic.List<global::Sekai.Mysekai.HUD.FloatingGridFace> _floatingGridFaces = new global::System.Collections.Generic.List<global::Sekai.Mysekai.HUD.FloatingGridFace>();

		private Grid2DModel _model;

		private global::Sekai.Mysekai.Data.MaterialRenderingSettings _settings;

		private GridType _gridType;

		private TileGridViewModel _viewModel;

		public Grid2DModel Model => _model;

		private MysekaiGridSettings Settings => MysekaiGridManager.Settings;

		private MaterialLibrary MaterialLibrary => MysekaiGridManager.Settings.FloorMaterialLibrary;

		public void Setup(Grid2DModel model)
		{
			if (_tileGrid is null)
			{
				_tileGrid = GridFactory.CreateGrid2DFaceUber(transform);
			}
			_model = model;
			_gridType = GridType.Floor;
			if (_model != null)
			{
				_viewModel = new TileGridViewModel(_gridType);
				if (_settings == null)
				{
					_settings = global::Sekai.Mysekai.MysekaiGraphicsConfigLoader.LoadFromResource().GetMaterialRenderingSettings(global::Sekai.Rendering.Mysekai.ShaderAttribute.FloorGrid);
				}
				RebuildMesh(_model, _viewModel);
			}
			else
			{
				global::CP.LogUtility.LogError("セットアップを実行しようとしましたが、Grid2DModel が nullです");
			}
		}

		public void RefreshView(Grid2DModel model)
		{
			RefreshView(model, _viewModel.FixtureStackHeight);
		}

		public void RefreshView(Grid2DModel model, float fixtureStackHeight)
		{
			_model = model;
			Grid2DModel model2 = _model;
			if (model2 != null)
			{
				TileGridViewModel viewModel = _viewModel;
				viewModel.RefreshViewModel(fixtureStackHeight);
				RebuildMesh(model2, viewModel);
			}
			else
			{
				global::CP.LogUtility.LogError("リフレッシュを実行しようとしましたが、Grid2DModel が nullです");
			}
		}

		private void RebuildMesh(Grid2DModel model, TileGridViewModel viewModel)
		{
			if (_tileGrid != null)
			{
				_tileGrid.Setup(model, _gridType, MysekaiGridManager.Settings.FloorMaterialLibrary.UberMaterial);
			}
			RefreshFloatingGrid(model, viewModel);
		}

		private void RefreshFloatingGrid(Grid2DModel model, TileGridViewModel viewModel)
		{
			bool canPlaceFixture = model.CanPlaceFixture;
			MaterialLibrary floorMaterialLibrary = MysekaiGridManager.Settings.FloorMaterialLibrary;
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
			global::UnityEngine.Material material = (canPlaceFixture ? floorMaterialLibrary.FloatingHighlightGridSafe : floorMaterialLibrary.FloatingHighlightGridAlert);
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
			if (count > num)
			{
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
			if (_tileGrid != null)
			{
				_tileGrid.Setup(model, _gridType, MysekaiGridManager.Settings.FloorMaterialLibrary.UberMaterial);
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
			foreach (FloatingGridFace floatingGridFace in _floatingGridFaces)
			{
				floatingGridFace?.Dispose();
			}
		}
	}
}
