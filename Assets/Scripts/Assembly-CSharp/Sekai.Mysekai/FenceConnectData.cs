using System;
using System.Collections.Generic;
using CP;

namespace Sekai.Mysekai
{
	public class FenceConnectData
	{
		private enum ConnectDirection
		{
			None,
			Virtual,
			Horizontal
		}

		private int _fixtureId;

		internal FixtureLayoutData _layoutData;

		private GridData _grid;

		private global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureController> _fenceList;

		private global::System.Collections.Generic.Dictionary<global::Sekai.Mysekai.ConnectType, global::Sekai.Mysekai.FenceConnectData.ConnectDirection> _connectMap { get; } = new global::System.Collections.Generic.Dictionary<global::Sekai.Mysekai.ConnectType, global::Sekai.Mysekai.FenceConnectData.ConnectDirection>();

		private global::System.Collections.Generic.Dictionary<global::Sekai.Mysekai.Direction, global::System.Collections.Generic.Dictionary<global::Sekai.Mysekai.ConnectType, global::Sekai.Mysekai.GridPosition>> DirectionToConnectList = new global::System.Collections.Generic.Dictionary<global::Sekai.Mysekai.Direction, global::System.Collections.Generic.Dictionary<global::Sekai.Mysekai.ConnectType, global::Sekai.Mysekai.GridPosition>>();

		public Direction Direction => _layoutData.Direction;

		private GridPosition PositionUR
		{
			get
			{
				FixtureLayoutData layoutData = _layoutData;
				GridPosition min = layoutData.Min;
				GridPosition max = layoutData.Max;
				GridPosition max2 = layoutData.Max;
				max2.Y = min.Y;
				max2.Z = (sbyte)((byte)max.Z + (byte)1);
				return max2;
			}
		}

		private GridPosition PositionUL
		{
			get
			{
				FixtureLayoutData layoutData = _layoutData;
				GridPosition max = layoutData.Max;
				GridPosition max2 = layoutData.Max;
				sbyte y = _layoutData.Min.Y;
				GridPosition result = max2;
				result.X = (sbyte)((byte)max.X + (byte)byte.MaxValue);
				result.Y = y;
				result.Z = (sbyte)((byte)max.Z + (byte)1);
				return result;
			}
		}

		private GridPosition PositionDR
		{
			get
			{
				FixtureLayoutData layoutData = _layoutData;
				GridPosition min = layoutData.Min;
				GridPosition min2 = layoutData.Min;
				min2.X = (sbyte)((byte)min.X + (byte)1);
				min2.Z = (sbyte)((byte)min.Z + (byte)byte.MaxValue);
				return min2;
			}
		}

		private GridPosition PositionDL
		{
			get
			{
				FixtureLayoutData layoutData = _layoutData;
				GridPosition min = layoutData.Min;
				GridPosition min2 = layoutData.Min;
				min2.Z = (sbyte)((byte)min.Z + (byte)byte.MaxValue);
				return min2;
			}
		}

		private GridPosition PositionRU
		{
			get
			{
				FixtureLayoutData layoutData = _layoutData;
				GridPosition max = layoutData.Max;
				GridPosition max2 = layoutData.Max;
				sbyte y = _layoutData.Min.Y;
				GridPosition result = max2;
				result.X = (sbyte)((byte)max.X + (byte)1);
				result.Y = y;
				return result;
			}
		}

		private GridPosition PositionRD
		{
			get
			{
				FixtureLayoutData layoutData = _layoutData;
				GridPosition max = layoutData.Max;
				GridPosition max2 = layoutData.Max;
				sbyte y = _layoutData.Min.Y;
				GridPosition result = max2;
				result.X = (sbyte)((byte)max.X + (byte)1);
				result.Y = y;
				result.Z = (sbyte)((byte)max.Z + (byte)byte.MaxValue);
				return result;
			}
		}

		private GridPosition PositionLU
		{
			get
			{
				FixtureLayoutData layoutData = _layoutData;
				GridPosition min = layoutData.Min;
				GridPosition min2 = layoutData.Min;
				min2.X = (sbyte)((byte)min.X + (byte)byte.MaxValue);
				min2.Z = (sbyte)((byte)min.Z + (byte)1);
				return min2;
			}
		}

		private GridPosition PositionLD
		{
			get
			{
				FixtureLayoutData layoutData = _layoutData;
				GridPosition min = layoutData.Min;
				GridPosition min2 = layoutData.Min;
				min2.X = (sbyte)((byte)min.X + (byte)byte.MaxValue);
				return min2;
			}
		}

		public FenceConnectData(int fixtureId, FixtureLayoutData layoutData, GridData gridData, global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureController> fenceList)
		{
			_fixtureId = fixtureId;
			_layoutData = layoutData;
			_grid = gridData;
			_fenceList = fenceList;
			Initialize();
		}

		private void Initialize()
		{
			foreach (object value in global::System.Enum.GetValues(typeof(ConnectType)))
			{
				if (value == null)
				{
					throw new global::System.NullReferenceException();
				}
				ConnectType reference = (ConnectType)value;
				_connectMap.Add(reference, ConnectDirection.None);
			}
			foreach (object value2 in global::System.Enum.GetValues(typeof(Direction)))
			{
				if (value2 == null)
				{
					throw new global::System.NullReferenceException();
				}
				Direction direction = (Direction)value2;
				DirectionToConnectList[direction] = GetConnectTypeToPosition(direction);
			}
		}

		public void Update()
		{
			FixtureLayoutData layoutData = _layoutData;
			global::System.Collections.Generic.Dictionary<global::Sekai.Mysekai.ConnectType, global::Sekai.Mysekai.GridPosition> dictionary = DirectionToConnectList[layoutData.Direction];
			foreach (object value2 in global::System.Enum.GetValues(typeof(ConnectType)))
			{
				if (value2 == null)
				{
					throw new global::System.NullReferenceException();
				}
				ConnectType connectType = (ConnectType)value2;
				if (dictionary.TryGetValue(connectType, out var value))
				{
					UpdateConnectData(connectType, value);
					continue;
				}
				throw new global::System.ArgumentOutOfRangeException();
			}
		}

		private void UpdateConnectData(ConnectType type, GridPosition position)
		{
			_connectMap[type] = ConnectDirection.None;
			TileData tileData = _grid.GetTileData(position);
			if (!tileData.IsNull && tileData.IsJointExists)
			{
				FixtureController fixture = GetFixture(tileData.JointFixtureUIDs.First());
				if (!global::CP.GameObjectUtility.IsNull(fixture) && fixture._model.FixtureId == _fixtureId)
				{
					int value = ((fixture.FixtureDirection == Direction.Front) ? 2 : ((fixture.FixtureDirection != Direction.Back) ? 1 : 2));
					_connectMap[type] = (ConnectDirection)value;
				}
			}
		}

		public bool IsExists(ConnectType target)
		{
			return _connectMap[target] != ConnectDirection.None;
		}

		public bool IsParallel(ConnectType target)
		{
			FixtureLayoutData layoutData = _layoutData;
			global::System.Collections.Generic.Dictionary<global::Sekai.Mysekai.ConnectType, global::Sekai.Mysekai.FenceConnectData.ConnectDirection> dictionary = _connectMap;
			Direction direction = layoutData.Direction;
			ConnectDirection connectDirection = dictionary[target];
			return (((((int)(direction & Direction.Left) | ((byte)((uint)direction >> (2 & 7)) << 2)) != 0) ? (((connectDirection == ConnectDirection.Virtual) ? 1 : 0) & 1) : (((connectDirection == ConnectDirection.Horizontal) ? 1 : 0) & 1)) & 0xFF) != 0;
		}

		private bool IsSameMysekaiUid(ConnectType left, ConnectType right)
		{
			FixtureLayoutData layoutData = _layoutData;
			global::System.Collections.Generic.Dictionary<global::Sekai.Mysekai.ConnectType, global::Sekai.Mysekai.GridPosition> dictionary = DirectionToConnectList[layoutData.Direction];
			TileData tileData = _grid.GetTileData(dictionary[left]);
			if (!tileData.IsNull)
			{
				if (!tileData.IsJointExists)
				{
					return false;
				}
				TileData tileData2 = _grid.GetTileData(dictionary[right]);
				if (tileData2.IsNull)
				{
					return false;
				}
				if (!tileData2.IsJointExists)
				{
					return false;
				}
				global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiUniqueID>.Enumerator enumerator = tileData.JointFixtureUIDs.GetEnumerator();
				bool flag = false;
				int num;
				while (true)
				{
					try
					{
						if (enumerator.MoveNext())
						{
							using (global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiUniqueID>.Enumerator enumerator2 = tileData2.JointFixtureUIDs.GetEnumerator())
							{
								while (true)
								{
									if (!enumerator2.MoveNext())
									{
										num = 6;
										break;
									}
									if (!(enumerator2.Current == enumerator.Current))
									{
										continue;
									}
									num = 10;
									flag = true;
									break;
								}
							}
							goto IL_0291;
						}
					}
					catch (global::System.Exception ex)
					{
						enumerator.Dispose();
						if (ex == null)
						{
							num = 0;
							break;
						}
						throw;
					}
					num = 11;
					IL_02c2:
					enumerator.Dispose();
					break;
					IL_0291:
					if (num == 6)
					{
						continue;
					}
					goto IL_02c2;
				}
				return flag && num == 10;
			}
			return false;
		}

		public bool CanConnect(PoleType type)
		{
			if ((uint)type <= 8u)
			{
				return type switch
				{
					PoleType.LEFT_DOWN => CanConnectLeftDown(), 
					PoleType.LEFT_UP => CanConnectLeftUp(), 
					PoleType.LEFT => CanConnectLeft(), 
					PoleType.RIGHT_DOWN => CanConnectRightDown(), 
					PoleType.RIGHT_UP => CanConnectRightUp(), 
					PoleType.RIGHT => CanConnectRight(), 
					PoleType.CENTER_DOWN => CanConnectCenterDown(), 
					PoleType.CENTER_UP => CanConnectCenterUp(), 
					_ => CanConnectCenter(), 
				};
			}
			return false;
		}

		public bool CanConnectCenter()
		{
			bool flag = CanConnectRight();
			bool flag2 = CanConnectLeft();
			bool flag3 = CanConnectCenterUp();
			bool flag4 = CanConnectCenterDown();
			if (!flag3 && !flag4)
			{
				return !flag || !flag2;
			}
			return true;
		}

		internal bool CanConnectCenterUp()
		{
			if (IsExists(ConnectType.UP_LEFT))
			{
				if (!IsExists(ConnectType.UP_RIGHT))
				{
					return false;
				}
				if (IsSameMysekaiUid(ConnectType.UP_LEFT, ConnectType.UP_RIGHT))
				{
					return true;
				}
				if (IsParallel(ConnectType.UP_LEFT))
				{
					return true;
				}
				return IsParallel(ConnectType.UP_RIGHT);
			}
			return false;
		}

		internal bool CanConnectRightUp()
		{
			if (!IsExists(ConnectType.UP_RIGHT))
			{
				return false;
			}
			if (IsExists(ConnectType.RIGHT_UP))
			{
				if (!IsExists(ConnectType.RIGHT_DOWN))
				{
					return false;
				}
				if (IsSameMysekaiUid(ConnectType.UP_LEFT, ConnectType.UP_RIGHT))
				{
					return false;
				}
				return !IsParallel(ConnectType.RIGHT_UP);
			}
			return false;
		}

		internal bool CanConnectLeftUp()
		{
			if (IsExists(ConnectType.UP_LEFT))
			{
				if (!IsExists(ConnectType.LEFT_UP))
				{
					return false;
				}
				if (!IsExists(ConnectType.LEFT_DOWN))
				{
					return false;
				}
				return !IsSameMysekaiUid(ConnectType.UP_LEFT, ConnectType.UP_RIGHT);
			}
			return false;
		}

		internal bool CanConnectRight()
		{
			if (IsExists(ConnectType.RIGHT_UP))
			{
				if (!IsExists(ConnectType.RIGHT_DOWN))
				{
					return false;
				}
				if (!IsSameMysekaiUid(ConnectType.RIGHT_UP, ConnectType.RIGHT_DOWN))
				{
					if (!IsParallel(ConnectType.RIGHT_UP))
					{
						return true;
					}
					return !IsParallel(ConnectType.RIGHT_DOWN);
				}
				return true;
			}
			return false;
		}

		internal bool CanConnectLeft()
		{
			if (IsExists(ConnectType.LEFT_UP))
			{
				if (!IsExists(ConnectType.LEFT_DOWN))
				{
					return false;
				}
				if (!IsSameMysekaiUid(ConnectType.LEFT_UP, ConnectType.LEFT_DOWN))
				{
					if (!IsParallel(ConnectType.LEFT_UP))
					{
						return true;
					}
					return !IsParallel(ConnectType.LEFT_DOWN);
				}
				return true;
			}
			return false;
		}

		internal bool CanConnectCenterDown()
		{
			if (IsExists(ConnectType.DOWN_LEFT))
			{
				if (!IsExists(ConnectType.DOWN_RIGHT))
				{
					return false;
				}
				if (!IsSameMysekaiUid(ConnectType.DOWN_LEFT, ConnectType.DOWN_RIGHT))
				{
					if (IsParallel(ConnectType.DOWN_LEFT))
					{
						return true;
					}
					return IsParallel(ConnectType.DOWN_RIGHT);
				}
				return true;
			}
			return false;
		}

		internal bool CanConnectRightDown()
		{
			if (IsExists(ConnectType.DOWN_RIGHT))
			{
				if (!IsExists(ConnectType.RIGHT_DOWN))
				{
					return false;
				}
				if (!IsExists(ConnectType.RIGHT_UP))
				{
					return false;
				}
				return !IsSameMysekaiUid(ConnectType.DOWN_LEFT, ConnectType.DOWN_RIGHT);
			}
			return false;
		}

		internal bool CanConnectLeftDown()
		{
			if (IsExists(ConnectType.DOWN_LEFT))
			{
				if (!IsExists(ConnectType.LEFT_DOWN))
				{
					return false;
				}
				if (!IsExists(ConnectType.LEFT_UP))
				{
					return false;
				}
				if (IsSameMysekaiUid(ConnectType.DOWN_LEFT, ConnectType.DOWN_RIGHT))
				{
					return false;
				}
				return !IsParallel(ConnectType.LEFT_DOWN);
			}
			return false;
		}

		private global::System.Collections.Generic.Dictionary<global::Sekai.Mysekai.ConnectType, global::Sekai.Mysekai.GridPosition> GetConnectTypeToPosition(Direction direction)
		{
			if (direction <= Direction.Right)
			{
				global::System.Collections.Generic.Dictionary<global::Sekai.Mysekai.ConnectType, global::Sekai.Mysekai.GridPosition> dictionary;
				GridPosition value;
				switch (direction)
				{
				case Direction.Right:
					dictionary = new global::System.Collections.Generic.Dictionary<global::Sekai.Mysekai.ConnectType, global::Sekai.Mysekai.GridPosition>();
					dictionary.Add(ConnectType.UP_LEFT, PositionLD);
					dictionary.Add(ConnectType.UP_RIGHT, PositionLU);
					dictionary.Add(ConnectType.RIGHT_UP, PositionUL);
					dictionary.Add(ConnectType.RIGHT_DOWN, PositionUR);
					dictionary.Add(ConnectType.DOWN_LEFT, PositionRD);
					dictionary.Add(ConnectType.DOWN_RIGHT, PositionRU);
					dictionary.Add(ConnectType.LEFT_UP, PositionDL);
					value = PositionDR;
					break;
				case Direction.Back:
					dictionary = new global::System.Collections.Generic.Dictionary<global::Sekai.Mysekai.ConnectType, global::Sekai.Mysekai.GridPosition>();
					dictionary.Add(ConnectType.UP_LEFT, PositionDR);
					dictionary.Add(ConnectType.UP_RIGHT, PositionDL);
					dictionary.Add(ConnectType.RIGHT_UP, PositionLD);
					dictionary.Add(ConnectType.RIGHT_DOWN, PositionLU);
					dictionary.Add(ConnectType.DOWN_LEFT, PositionUR);
					dictionary.Add(ConnectType.DOWN_RIGHT, PositionUL);
					dictionary.Add(ConnectType.LEFT_UP, PositionRD);
					value = PositionRU;
					break;
				case Direction.Left:
					dictionary = new global::System.Collections.Generic.Dictionary<global::Sekai.Mysekai.ConnectType, global::Sekai.Mysekai.GridPosition>();
					dictionary.Add(ConnectType.UP_LEFT, PositionRU);
					dictionary.Add(ConnectType.UP_RIGHT, PositionRD);
					dictionary.Add(ConnectType.RIGHT_UP, PositionDR);
					dictionary.Add(ConnectType.RIGHT_DOWN, PositionDL);
					dictionary.Add(ConnectType.DOWN_LEFT, PositionLU);
					dictionary.Add(ConnectType.DOWN_RIGHT, PositionLD);
					dictionary.Add(ConnectType.LEFT_UP, PositionUR);
					value = PositionUL;
					break;
				default:
					dictionary = new global::System.Collections.Generic.Dictionary<global::Sekai.Mysekai.ConnectType, global::Sekai.Mysekai.GridPosition>();
					dictionary.Add(ConnectType.UP_LEFT, PositionUL);
					dictionary.Add(ConnectType.UP_RIGHT, PositionUR);
					dictionary.Add(ConnectType.RIGHT_UP, PositionRU);
					dictionary.Add(ConnectType.RIGHT_DOWN, PositionRD);
					dictionary.Add(ConnectType.DOWN_LEFT, PositionDL);
					dictionary.Add(ConnectType.DOWN_RIGHT, PositionDR);
					dictionary.Add(ConnectType.LEFT_UP, PositionLU);
					value = PositionLD;
					break;
				}
				dictionary.Add(ConnectType.LEFT_DOWN, value);
				return dictionary;
			}
			throw new global::System.ArgumentOutOfRangeException("direction", direction, null);
		}

		private FixtureController GetFixture(MysekaiUniqueID uId)
		{
			foreach (FixtureController fence in _fenceList)
			{
				if (!(fence._model.UId == uId))
				{
					continue;
				}
				return fence;
			}
			return null;
		}
	}
}
