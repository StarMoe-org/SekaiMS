using System;
using JetBrains.Annotations;
using UnityEngine;

namespace Sekai.Mysekai.HUD
{
	public class WallGridController : global::UnityEngine.MonoBehaviour, global::System.IDisposable
	{
		private bool _isSetup;

		[global::JetBrains.Annotations.CanBeNullAttribute]
		private WallLineGridController _lineGridController;

		[global::JetBrains.Annotations.CanBeNullAttribute]
		private WallTileGridController[] _tileGridControllers;

		private static readonly GridType[] GridTypes = new GridType[4]
		{
			GridType.Front,
			GridType.Back,
			GridType.Right,
			GridType.Left
		};

		public void Setup(global::Sekai.Mysekai.GridBound bound, WallGridModel gridModel)
		{
			WallLineGridController lineGridController = _lineGridController;
			_isSetup = true;
			if (lineGridController is null)
			{
				_lineGridController = GridFactory.CreateWallLineGridController(base.transform);
				lineGridController = _lineGridController;
			}
			if (lineGridController != null)
			{
				_lineGridController.CreateLineMesh(bound);
			}
			if (_tileGridControllers == null)
			{
				_tileGridControllers = new WallTileGridController[GridTypes.Length];
				long num = 8L;
				long num2 = 0L;
				while (num + -8L < GridTypes.Length)
				{
					GridType[] gridTypes = GridTypes;
					if ((uint)(num + -8L) >= (uint)gridTypes.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					WallTileGridController[] tileGridControllers = _tileGridControllers;
					if ((uint)(num + -8L) >= (uint)tileGridControllers.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					WallTileGridController wallTileGridController = tileGridControllers[(nint)num2];
					GridType gridType = gridTypes[(nint)(num + -8L)];
					if (wallTileGridController is null)
					{
						WallTileGridController wallTileGridController2 = GridFactory.CreateWallTileGridController(base.transform);
						if (wallTileGridController2 is not null)
						{
							object obj = wallTileGridController2;
							if (((!tileGridControllers.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
							{
								throw new global::System.ArrayTypeMismatchException();
							}
						}
						if ((uint)(num + -8L) >= (uint)tileGridControllers.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						tileGridControllers[(nint)num2] = wallTileGridController2;
						tileGridControllers = _tileGridControllers;
					}
					if ((uint)(num + -8L) >= (uint)tileGridControllers.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					tileGridControllers[(nint)num2]?.Setup(bound, gridModel.GetModel(gridType), gridType);
					num++;
					num2++;
				}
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
		}

		public void SetShow()
		{
			if (!_isSetup)
			{
				return;
			}
			if (_lineGridController != null)
			{
				_lineGridController.SetShow();
			}
			WallTileGridController[] tileGridControllers = _tileGridControllers;
			if (tileGridControllers == null || tileGridControllers.Length < 1)
			{
				return;
			}
			long num = 0L;
			while (true)
			{
				WallTileGridController wallTileGridController = tileGridControllers[(nint)num];
				if (!(wallTileGridController == null))
				{
					wallTileGridController.SetShow();
				}
				if (num + 1L >= tileGridControllers.Length)
				{
					break;
				}
				num++;
			}
		}

		public void SetHide()
		{
			if (!_isSetup)
			{
				return;
			}
			if (_lineGridController != null)
			{
				_lineGridController.SetHide();
			}
			WallTileGridController[] tileGridControllers = _tileGridControllers;
			if (tileGridControllers == null || tileGridControllers.Length < 1)
			{
				return;
			}
			long num = 0L;
			while (true)
			{
				WallTileGridController wallTileGridController = tileGridControllers[(nint)num];
				if (!(wallTileGridController == null))
				{
					wallTileGridController.SetHide();
				}
				if (num + 1L >= tileGridControllers.Length)
				{
					break;
				}
				num++;
			}
		}

		public void RefreshLineView(global::Sekai.Mysekai.GridBound bound)
		{
			if (_isSetup && _lineGridController != null)
			{
				_lineGridController.CreateLineMesh(bound);
			}
		}

		public void RefreshTileView(WallGridModel wallModel)
		{
			if (!_isSetup)
			{
				return;
			}
			WallTileGridController[] tileGridControllers = _tileGridControllers;
			if (tileGridControllers == null || tileGridControllers.Length < 1)
			{
				return;
			}
			long num = 0L;
			while (true)
			{
				WallTileGridController wallTileGridController = tileGridControllers[(nint)num];
				if (!(wallTileGridController == null))
				{
					wallTileGridController.Refresh(wallModel.GetModel(wallTileGridController.GridType));
				}
				if (num + 1L >= tileGridControllers.Length)
				{
					break;
				}
				num++;
			}
		}

		public void Dispose()
		{
			_lineGridController?.Dispose();
			WallTileGridController[] tileGridControllers = _tileGridControllers;
			if (tileGridControllers == null)
			{
				return;
			}
			int num = tileGridControllers.Length;
			if (num < 1)
			{
				return;
			}
			long num2 = 0L;
			uint num3 = (uint)num;
			while (true)
			{
				WallTileGridController wallTileGridController = tileGridControllers[(nint)num2];
				if (wallTileGridController is not null)
				{
					wallTileGridController.Dispose();
					num3 = (uint)tileGridControllers.Length;
				}
				if (num2 + 1L >= (int)num3)
				{
					break;
				}
				num2++;
			}
		}
	}
}
