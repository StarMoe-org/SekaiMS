using System;
using JetBrains.Annotations;
using UnityEngine;

namespace Sekai.Mysekai.HUD
{
	public class FloorGridController : global::UnityEngine.MonoBehaviour, global::System.IDisposable
	{
		private bool _isSetup;

		private global::Sekai.Mysekai.GridBound _bound;

		[global::JetBrains.Annotations.CanBeNullAttribute]
		private FloorLineGridController _lineGridController;

		[global::JetBrains.Annotations.CanBeNullAttribute]
		private FloorTileGridController _tileGridController;

		public void Setup(global::Sekai.Mysekai.GridBound bound, Grid2DModel gridModel)
		{
			FloorLineGridController lineGridController = _lineGridController;
			_isSetup = true;
			_bound = bound;
			if (lineGridController is null)
			{
				_lineGridController = GridFactory.CreateFloorLineGridController(base.transform);
			}
			if (_tileGridController is null)
			{
				_tileGridController = GridFactory.CreateFloorTileGridController(base.transform);
			}
			if (_lineGridController != null)
			{
				_lineGridController.RefreshView(bound);
			}
			if (_tileGridController != null)
			{
				_tileGridController.Setup(gridModel);
			}
			MysekaiGridSettings settings = MysekaiGridManager.Settings;
			if (_lineGridController != null)
			{
				global::UnityEngine.Transform transform = _lineGridController.transform;
				float positionY = settings.PositionY;
				transform.localPosition = new global::UnityEngine.Vector3
				{
					y = positionY
				};
			}
			if (_tileGridController != null)
			{
				global::UnityEngine.Transform transform2 = _tileGridController.transform;
				float positionY2 = settings.PositionY;
				transform2.localPosition = new global::UnityEngine.Vector3
				{
					y = positionY2
				};
			}
		}

		public void SetShow()
		{
			if (_isSetup)
			{
				if (_lineGridController != null)
				{
					_lineGridController.SetShow();
				}
				if (_tileGridController != null)
				{
					_tileGridController.SetShow();
				}
			}
		}

		public void SetHide()
		{
			if (_isSetup)
			{
				if (_lineGridController != null)
				{
					_lineGridController.SetHide();
				}
				if (_tileGridController != null)
				{
					_tileGridController.SetHide();
				}
			}
		}

		public void RefreshLineView(global::Sekai.Mysekai.GridBound bound)
		{
			if (_isSetup && _lineGridController != null)
			{
				_lineGridController.RefreshView(bound);
			}
		}

		public void RefreshTileView(Grid2DModel gridModel, float fixtureStackHeight = 0f)
		{
			if (_isSetup && _tileGridController != null)
			{
				_tileGridController.RefreshView(gridModel, fixtureStackHeight);
			}
		}

		public void Dispose()
		{
			_tileGridController?.Dispose();
			_lineGridController?.Dispose();
		}
	}
}
