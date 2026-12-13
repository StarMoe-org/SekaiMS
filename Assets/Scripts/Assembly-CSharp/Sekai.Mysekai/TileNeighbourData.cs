using System;
using System.Collections.Generic;
using CP;

namespace Sekai.Mysekai
{
	public struct TileNeighbourData
	{
		private readonly GridPosition _position;

		private readonly int _fixtureId;

		private readonly GridData _grid;

		public bool CanConnectL
		{
			get
			{
				sbyte x = _position.X;
				sbyte z = _position.Z;
				GridPosition gridPosition = default;
				return CanConnect(new GridPosition(x + -1, 0, z));
			}
		}

		public bool CanConnectR
		{
			get
			{
				sbyte x = _position.X;
				sbyte z = _position.Z;
				GridPosition gridPosition = default;
				return CanConnect(new GridPosition(x + 1, 0, z));
			}
		}

		public bool CanConnectU
		{
			get
			{
				sbyte z = _position.Z;
				sbyte x = _position.X;
				GridPosition gridPosition = default;
				return CanConnect(new GridPosition(x, 0, z + 1));
			}
		}

		public bool CanConnectD
		{
			get
			{
				sbyte z = _position.Z;
				sbyte x = _position.X;
				GridPosition gridPosition = default;
				return CanConnect(new GridPosition(x, 0, z + -1));
			}
		}

		public bool CanConnectRU
		{
			get
			{
				sbyte x = _position.X;
				sbyte z = _position.Z;
				GridPosition gridPosition = default;
				return CanConnect(new GridPosition(x + 1, 0, z + 1));
			}
		}

		public bool CanConnectRD
		{
			get
			{
				sbyte x = _position.X;
				sbyte z = _position.Z;
				GridPosition gridPosition = default;
				return CanConnect(new GridPosition(x + 1, 0, z + -1));
			}
		}

		public bool CanConnectLU
		{
			get
			{
				sbyte x = _position.X;
				sbyte z = _position.Z;
				GridPosition gridPosition = default;
				return CanConnect(new GridPosition(x + -1, 0, z + 1));
			}
		}

		public bool CanConnectLD
		{
			get
			{
				sbyte x = _position.X;
				sbyte z = _position.Z;
				GridPosition gridPosition = default;
				return CanConnect(new GridPosition(x + -1, 0, z + -1));
			}
		}

		private bool CanConnect(GridPosition target)
		{
			TileData tileData = _grid.GetTileData(target);
			if (!tileData.IsNull)
			{
				if (!tileData.IsJointExists)
				{
					return false;
				}
				global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiUniqueID>.Enumerator enumerator = tileData.JointFixtureUIDs.GetEnumerator();
				bool flag;
				int num;
				while (true)
				{
					int fixtureId;
					try
					{
						flag = enumerator.MoveNext();
						if (flag)
						{
							FixtureController fixture = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetFixture(enumerator.Current);
							if (global::CP.GameObjectUtility.IsNull(fixture))
							{
								continue;
							}
							fixtureId = fixture.FixtureId;
							goto IL_0153;
						}
					}
					catch (global::System.Exception ex)
					{
						enumerator.Dispose();
						if (ex == null)
						{
							flag = false;
							num = 0;
							break;
						}
						throw;
					}
					num = 7;
					IL_0199:
					enumerator.Dispose();
					break;
					IL_0153:
					if (fixtureId != _fixtureId)
					{
						continue;
					}
					num = 6;
					goto IL_0199;
				}
				return flag && num == 6;
			}
			return false;
		}

		public TileNeighbourData(GridPosition position, int fixtureId, GridData grid)
		{
			_position = position;
			_fixtureId = fixtureId;
			_grid = grid;
		}
	}
}
