using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using JetBrains.Annotations;
using NaughtyAttributes;
using UnityEngine;

namespace Sekai.Mysekai.HUD
{
	public class MysekaiGridController : global::UnityEngine.MonoBehaviour, global::System.IDisposable
	{
		[global::NaughtyAttributes.ShowNonSerializedFieldAttribute]
		private global::Sekai.MysekaiSiteType _siteType;

		[global::UnityEngine.SerializeField]
		private FloorGridController _floorGridController;

		[global::UnityEngine.SerializeField]
		private WallGridController _wallGridController;

		private global::Sekai.Mysekai.GridBound _boundCache;

		private GridPoleController _lightPoleController;

		private GridModel _gridModel;

		private global::Sekai.Mysekai.MysekaiLayoutType _layoutType = global::Sekai.Mysekai.MysekaiLayoutType.none;

		private bool _isSetup;

		public float FixtureStackHeight { get; private set; }

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public static MysekaiGridController Create(global::Sekai.MysekaiSiteType siteType, global::UnityEngine.Transform parent, global::Sekai.Mysekai.GridBound bound)
		{
			MysekaiGridController mysekaiGridController = GridFactory.CreateGridController(parent);
			if (mysekaiGridController == null)
			{
				mysekaiGridController = null;
			}
			else
			{
				mysekaiGridController.SetUp(siteType, bound);
				mysekaiGridController.transform.SetParent(parent, worldPositionStays: false);
			}
			return mysekaiGridController;
		}

		private void SetUp(global::Sekai.MysekaiSiteType siteType, global::Sekai.Mysekai.GridBound bound)
		{
			if (!_isSetup)
			{
				_siteType = siteType;
				_isSetup = true;
				CreateModel(bound);
				SetupGridPole();
				SetupGrid(bound);
				_floorGridController.SetHide();
				_wallGridController.SetHide();
				_lightPoleController.SetHide();
			}
		}

		public void Dispose()
		{
			_floorGridController?.Dispose();
			_wallGridController?.Dispose();
		}

		private void CreateModel(global::Sekai.Mysekai.GridBound bound)
		{
			_gridModel = new GridModel(bound);
		}

		private void SetupGrid(global::Sekai.Mysekai.GridBound bound)
		{
			_boundCache = bound;
			_wallGridController.Setup(bound, _gridModel.WallGridModel);
			_floorGridController.Setup(bound, _gridModel.FloorGridModel);
			MysekaiGridSettings settings = MysekaiGridManager.Settings;
			global::UnityEngine.Transform transform = _floorGridController.transform;
			float positionY = settings.PositionY;
			transform.localPosition = new global::UnityEngine.Vector3
			{
				y = positionY
			};
			global::UnityEngine.Transform transform2 = _wallGridController.transform;
			float positionY2 = settings.PositionY;
			transform2.localPosition = new global::UnityEngine.Vector3
			{
				y = positionY2
			};
		}

		private void SetupGridPole()
		{
			if (!(_lightPoleController != null))
			{
				_lightPoleController = gameObject.AddComponent<GridPoleController>();
				_lightPoleController.Setup(transform);
			}
		}

		public void ReAllocate(global::Sekai.Mysekai.GridBound bound)
		{
			_boundCache = bound;
			CreateModel(bound);
		}

		public void RefreshGridView(bool updateTile = true, bool updateLine = false, float fixtureStackHeight = 0f)
		{
			GridModel gridModel = _gridModel;
			_wallGridController.RefreshTileView(gridModel.WallGridModel);
			GridModel gridModel2 = _gridModel;
			_floorGridController.RefreshTileView(gridModel2.FloorGridModel, fixtureStackHeight);
			FixtureStackHeight = fixtureStackHeight;
			if (updateLine)
			{
				_floorGridController.RefreshLineView(_boundCache);
				_wallGridController.RefreshLineView(_boundCache);
			}
		}

		public void ResetFill()
		{
			_gridModel.ResetFill();
		}

		public void SetFocus(global::Sekai.Mysekai.SiteLayoutEditor siteLayoutEditor, global::Sekai.Mysekai.MysekaiLayoutType layoutType, bool canPlaceFixture, [global::JetBrains.Annotations.CanBeNullAttribute] global::Sekai.Mysekai.FixtureController editFixture)
		{
			_gridModel.SetFocus(siteLayoutEditor, layoutType, canPlaceFixture, editFixture, out var highlightBound);
			if (editFixture != null)
			{
				RefreshGridView(updateTile: false, updateLine: false, global::Sekai.Mysekai.MysekaiFixtureUtility.GetUnderFixture(siteLayoutEditor.Model.SiteType, layoutType, editFixture)?.StackHeight ?? 0f);
				global::Sekai.Mysekai.GridBound roomBound = siteLayoutEditor.Model.GetGridData(layoutType)?.GridBound ?? default(global::Sekai.Mysekai.GridBound);
				GridModel gridModel = _gridModel;
				_lightPoleController.Refresh(gridModel.FloorGridModel, highlightBound, roomBound);
			}
			else
			{
				RefreshGridView(updateTile: false);
				_lightPoleController.SetHide();
			}
		}

		public void SetFocus(global::Sekai.Mysekai.SiteLayoutEditor siteLayoutEditor, global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.GridBound> highlightBounds, global::Sekai.Mysekai.MysekaiLayoutType layoutType, bool canPlaceFixture)
		{
			_gridModel.SetFocus(siteLayoutEditor, highlightBounds, layoutType, canPlaceFixture, out var floatingGridBound);
			RefreshGridView(updateTile: false);
			global::Sekai.Mysekai.GridBound roomBound = siteLayoutEditor.Model.GetGridData(layoutType)?.GridBound ?? default(global::Sekai.Mysekai.GridBound);
			GridModel gridModel = _gridModel;
			_lightPoleController.Refresh(gridModel.FloorGridModel, floatingGridBound, roomBound);
		}

		public void SetFocus(global::Sekai.Mysekai.SiteLayoutEditor siteLayoutEditor, global::Sekai.Mysekai.MysekaiLayoutType layoutType, bool canPlaceFixture)
		{
			_gridModel.SetFocus(siteLayoutEditor, layoutType, canPlaceFixture);
			RefreshGridView(updateTile: false);
			_lightPoleController.SetHide();
		}

		private void SetShowLightPole(global::Sekai.Mysekai.MysekaiLayoutType layoutType)
		{
			bool flag = global::Sekai.Mysekai.BitUtility.HasAnyFlag(layoutType, global::Sekai.Mysekai.MysekaiLayoutType.floor | global::Sekai.Mysekai.MysekaiLayoutType.rug);
			GridPoleController lightPoleController = _lightPoleController;
			if (flag)
			{
				lightPoleController.SetShow();
			}
			else
			{
				lightPoleController.SetHide();
			}
		}

		private void SetShowGrid(global::Sekai.Mysekai.MysekaiLayoutType layoutType)
		{
			if (global::Sekai.Mysekai.BitUtility.HasFlag(global::Sekai.Mysekai.MysekaiLayoutType.wall, layoutType))
			{
				_wallGridController.SetShow();
			}
			else
			{
				if (global::Sekai.Mysekai.BitUtility.HasFlag(global::Sekai.Mysekai.MysekaiLayoutType.field, layoutType))
				{
					_floorGridController.SetShow();
					_wallGridController.SetHide();
					return;
				}
				_wallGridController.SetHide();
			}
			_floorGridController.SetHide();
		}

		public void UpdateLightPole(global::Sekai.Mysekai.LayoutEditEventData data)
		{
			bool lightPoleShow = GetLightPoleShow(data);
			GridPoleController lightPoleController = _lightPoleController;
			if (lightPoleShow)
			{
				lightPoleController.SetShow();
			}
			else
			{
				lightPoleController.SetHide();
			}
		}

		private bool GetLightPoleShow(global::Sekai.Mysekai.LayoutEditEventData data)
		{
			if (global::Sekai.Mysekai.BitUtility.HasAnyFlag(_layoutType, global::Sekai.Mysekai.MysekaiLayoutType.wall))
			{
				return false;
			}
			global::Sekai.Mysekai.EditActionType actionType = data.ActionType;
			if ((uint)actionType < 16u)
			{
				return ((156u >> (int)actionType) & 1) != 0;
			}
			throw new global::System.ArgumentOutOfRangeException($"想定外のActionTypeです(GetLightPoleShow) : actionType={data.ActionType}");
		}

		public void SetShow(global::Sekai.Mysekai.MysekaiLayoutType layoutType)
		{
			_layoutType = layoutType;
			SetShowGrid(layoutType);
			SetShowLightPole(_layoutType);
		}

		public void SetHide()
		{
			_floorGridController.SetHide();
			_wallGridController.SetHide();
			_lightPoleController.SetHide();
		}

		public void ChangeLayoutType(global::Sekai.Mysekai.MysekaiLayoutType layoutType)
		{
			_layoutType = layoutType;
			SetShowGrid(layoutType);
			SetShowLightPole(layoutType);
		}

		public void FillHidedFixtureGrid(global::Sekai.Mysekai.SiteLayoutEditor siteLayoutEditor, global::Sekai.Mysekai.MysekaiLayoutType layoutType)
		{
			_gridModel.ResetFill();
			SetFocus(siteLayoutEditor, layoutType, canPlaceFixture: true);
			RefreshGridView(updateTile: false);
		}
	}
}
