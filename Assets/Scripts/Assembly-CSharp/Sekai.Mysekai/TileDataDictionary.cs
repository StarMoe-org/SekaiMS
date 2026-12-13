using System.Runtime.CompilerServices;
using System.Diagnostics;
using System.Collections;
using System;
using System.Collections.Generic;
using CP;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class TileDataDictionary
	{
		private bool[] _keys = global::System.Array.Empty<bool>();

		private TileData[] _tiles = global::System.Array.Empty<TileData>();

		private global::UnityEngine.Vector3Int _minPosition;

		private global::UnityEngine.Vector3Int _maxPosition;

		private global::UnityEngine.Vector3Int _tileCount;

		private readonly global::System.Collections.Generic.HashSet<global::Sekai.Mysekai.GridPosition> _tempGroundPositions = new global::System.Collections.Generic.HashSet<global::Sekai.Mysekai.GridPosition>();

		private readonly global::System.Collections.Generic.HashSet<global::Sekai.Mysekai.GridPosition> _tempWallPositions = new global::System.Collections.Generic.HashSet<global::Sekai.Mysekai.GridPosition>();

		public global::UnityEngine.Vector3Int Size { get; private set; }

		public int ArrayLength { get; private set; }

		public TileDataDictionary()
		{
		}

		public TileDataDictionary(TileDataDictionary dict)
		{
			Allocate(dict.Size);
			if (dict._tiles == null || dict.ArrayLength < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = -32;
			while (true)
			{
				bool[] keys = dict._keys;
				if ((uint)num >= (uint)keys.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				bool[] keys2 = _keys;
				if ((uint)num >= (uint)keys2.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				keys2[(nint)(num2 + 32L)] = keys[(nint)(num2 + 32L)];
				TileData[] tiles = dict._tiles;
				if ((uint)num >= (uint)tiles.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				TileData[] tiles2 = _tiles;
				if ((uint)num >= (uint)tiles2.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				tiles2[(nint)num] = tiles[(nint)num];
				if (num + 1L >= dict.ArrayLength)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		internal void Allocate(global::UnityEngine.Vector3Int tileCount)
		{
			int x = ((global::UnityEngine.Vector3Int)_tileCount).x;
			int y = ((global::UnityEngine.Vector3Int)_tileCount).y;
			if (x == tileCount.x && y == tileCount.y && ((global::UnityEngine.Vector3Int)_tileCount).z == tileCount.z)
			{
				return;
			}
			int x2 = ((global::UnityEngine.Vector3Int)_minPosition).x;
			int y2 = ((global::UnityEngine.Vector3Int)_minPosition).y;
			global::UnityEngine.Vector3Int minPosition = _minPosition;
			int z = ((global::UnityEngine.Vector3Int)_minPosition).z;
			TileData[] tiles = _tiles;
			bool[] keys = _keys;
			int x3 = ((global::UnityEngine.Vector3Int)Size).x;
			int y3 = ((global::UnityEngine.Vector3Int)Size).y;
			global::UnityEngine.Vector3Int vector3Int = Size;
			int z2 = ((global::UnityEngine.Vector3Int)Size).z;
			_minPosition.x = 0 - ((((tileCount.x & 1) | (int)((uint)tileCount.x >> 31 << 31)) == 1) ? (((int)((uint)((tileCount.x < 0) ? (tileCount.x + 1) : tileCount.x) >> 1 << 1) >> 1) + 1) : ((int)((uint)((tileCount.x < 0) ? (tileCount.x + 1) : tileCount.x) >> 1 << 1) >> 1));
			_minPosition.y = 0;
			int x4 = ((global::UnityEngine.Vector3Int)_minPosition).x;
			int y4 = ((global::UnityEngine.Vector3Int)_minPosition).y;
			_minPosition.z = 0 - ((((tileCount.z & 1) | (int)((uint)tileCount.z >> 31 << 31)) == 1) ? (((int)((uint)((tileCount.z < 0) ? (tileCount.z + 1) : tileCount.z) >> 1 << 1) >> 1) + 1) : ((int)((uint)((tileCount.z < 0) ? (tileCount.z + 1) : tileCount.z) >> 1 << 1) >> 1));
			_maxPosition = new global::UnityEngine.Vector3Int(((((tileCount.x & 1) | (int)((uint)tileCount.x >> 31 << 31)) == 1) ? (((int)((uint)((tileCount.x < 0) ? (tileCount.x + 1) : tileCount.x) >> 1 << 1) >> 1) + 1) : ((int)((uint)((tileCount.x < 0) ? (tileCount.x + 1) : tileCount.x) >> 1 << 1) >> 1)) + -1, tileCount.y + -1, ((((tileCount.z & 1) | (int)((uint)tileCount.z >> 31 << 31)) == 1) ? (((int)((uint)((tileCount.z < 0) ? (tileCount.z + 1) : tileCount.z) >> 1 << 1) >> 1) + 1) : ((int)((uint)((tileCount.z < 0) ? (tileCount.z + 1) : tileCount.z) >> 1 << 1) >> 1)) + -1);
			int x5 = ((global::UnityEngine.Vector3Int)_maxPosition).x;
			int y5 = ((global::UnityEngine.Vector3Int)_maxPosition).y;
			_tileCount = tileCount;
			int x6 = global::UnityEngine.Vector3Int.one.x;
			int y6 = global::UnityEngine.Vector3Int.one.y;
			int z3 = global::UnityEngine.Vector3Int.one.z;
			Size = new global::UnityEngine.Vector3Int(x6 + (x5 - x4), y6 + (y5 - y4), z3 + (((((tileCount.z & 1) | (int)((uint)tileCount.z >> 31 << 31)) == 1) ? (((int)((uint)((tileCount.z < 0) ? (tileCount.z + 1) : tileCount.z) >> 1 << 1) >> 1) + 1) : ((int)((uint)((tileCount.z < 0) ? (tileCount.z + 1) : tileCount.z) >> 1 << 1) >> 1)) + -1 + ((((tileCount.z & 1) | (int)((uint)tileCount.z >> 31 << 31)) == 1) ? (((int)((uint)((tileCount.z < 0) ? (tileCount.z + 1) : tileCount.z) >> 1 << 1) >> 1) + 1) : ((int)((uint)((tileCount.z < 0) ? (tileCount.z + 1) : tileCount.z) >> 1 << 1) >> 1))));
			ArrayLength = (z3 + (((((tileCount.z & 1) | (int)((uint)tileCount.z >> 31 << 31)) == 1) ? (((int)((uint)((tileCount.z < 0) ? (tileCount.z + 1) : tileCount.z) >> 1 << 1) >> 1) + 1) : ((int)((uint)((tileCount.z < 0) ? (tileCount.z + 1) : tileCount.z) >> 1 << 1) >> 1)) + -1 + ((((tileCount.z & 1) | (int)((uint)tileCount.z >> 31 << 31)) == 1) ? (((int)((uint)((tileCount.z < 0) ? (tileCount.z + 1) : tileCount.z) >> 1 << 1) >> 1) + 1) : ((int)((uint)((tileCount.z < 0) ? (tileCount.z + 1) : tileCount.z) >> 1 << 1) >> 1)))) * (x6 + (x5 - x4)) * (y6 + (y5 - y4));
			_tiles = new TileData[(z3 + (((((tileCount.z & 1) | (int)((uint)tileCount.z >> 31 << 31)) == 1) ? (((int)((uint)((tileCount.z < 0) ? (tileCount.z + 1) : tileCount.z) >> 1 << 1) >> 1) + 1) : ((int)((uint)((tileCount.z < 0) ? (tileCount.z + 1) : tileCount.z) >> 1 << 1) >> 1)) + -1 + ((((tileCount.z & 1) | (int)((uint)tileCount.z >> 31 << 31)) == 1) ? (((int)((uint)((tileCount.z < 0) ? (tileCount.z + 1) : tileCount.z) >> 1 << 1) >> 1) + 1) : ((int)((uint)((tileCount.z < 0) ? (tileCount.z + 1) : tileCount.z) >> 1 << 1) >> 1)))) * (x6 + (x5 - x4)) * (y6 + (y5 - y4))];
			_keys = new bool[ArrayLength];
			if (tiles.Length == 0 || keys.Length == 0 || z2 < 1)
			{
				return;
			}
			int num = 0;
			long num2 = 0L;
			while (true)
			{
				if (y3 >= 1)
				{
					int num3 = 0;
					long num4 = 0L;
					while (true)
					{
						if (x3 >= 1)
						{
							int num5 = 0;
							uint num6 = 0u;
							long num7 = 0L;
							while (true)
							{
								GridPosition gridPosition = default;
								gridPosition = new GridPosition(x2 + num5, num3 + y2, z + num);
								int index = GetIndex(gridPosition, minPosition, vector3Int);
								int index2 = GetIndex(gridPosition, _minPosition, Size);
								bool[] keys2;
								try
								{
									if ((uint)index >= (uint)tiles.Length)
									{
										throw new global::System.IndexOutOfRangeException();
									}
									TileData[] tiles2 = _tiles;
									if ((uint)index2 >= (uint)tiles2.Length)
									{
										throw new global::System.IndexOutOfRangeException();
									}
									tiles2[index2] = tiles[index];
									if ((uint)index >= (uint)keys.Length)
									{
										throw new global::System.IndexOutOfRangeException();
									}
									keys2 = _keys;
									if ((uint)index2 >= (uint)keys2.Length)
									{
										throw new global::System.IndexOutOfRangeException();
									}
								}
								catch (global::System.Exception)
								{
									object[] array = new object[8];
									object obj = vector3Int;
									if (obj == null)
									{
										obj = null;
									}
									array[0] = obj;
									object obj2 = Size;
									if (obj2 == null)
									{
										obj2 = null;
									}
									array[1] = obj2;
									object obj3 = new global::UnityEngine.Vector3Int(num5, num3 | (int)num6, num);
									if (obj3 == null)
									{
										obj3 = null;
									}
									array[2] = obj3;
									object obj4 = gridPosition;
									if (obj4 == null)
									{
										obj4 = null;
									}
									array[3] = obj4;
									array[4] = index;
									array[5] = index2;
									array[6] = minPosition;
									array[7] = _minPosition;
									global::CP.LogUtility.LogError(string.Format("古い配列のコピーを行うときに例外が発生しました\noldSize={0} newSize={1} index={2} gridPosition={3} oldIndex={4} newIndex={5}\noldMinPosition={6} minPositon={7}", array));
									goto IL_1556;
								}
								keys2[index2] = keys[index];
								IL_1556:
								if ((uint)x3 == num7 + 1L)
								{
									break;
								}
								num5++;
								num6 = (uint)((ulong)(num7 + 1L) >> 32);
								num7++;
							}
						}
						if (num4 + 1L == (uint)y3)
						{
							break;
						}
						num3++;
						num4++;
					}
				}
				if (num2 + 1L == (uint)z2)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		public bool ContainsKey(GridPosition key)
		{
			if (IsOutside(key))
			{
				return false;
			}
			int index = GetIndex(key, _minPosition, Size);
			return _keys[index];
		}

		private bool IsOutside(GridPosition key)
		{
			if (((global::UnityEngine.Vector3Int)_minPosition).x <= key.X)
			{
				if (((global::UnityEngine.Vector3Int)_maxPosition).x < key.X)
				{
					return true;
				}
				if (((global::UnityEngine.Vector3Int)_minPosition).y > key.Y)
				{
					return true;
				}
				if (((global::UnityEngine.Vector3Int)_maxPosition).y < key.Y)
				{
					return true;
				}
				if (((global::UnityEngine.Vector3Int)_minPosition).z > key.Z)
				{
					return true;
				}
				return ((global::UnityEngine.Vector3Int)_maxPosition).z < key.Z;
			}
			return true;
		}

		public global::System.Collections.Generic.HashSet<global::Sekai.Mysekai.GridPosition> GetTilesOnGroundAsList()
		{
			_tempGroundPositions.Clear();
			int z = ((global::UnityEngine.Vector3Int)Size).z;
			if (z >= 1)
			{
				long num = (long)((uint)((global::UnityEngine.Vector3Int)Size).x | ((ulong)(uint)((global::UnityEngine.Vector3Int)Size).y << 32));
				int num2 = 0;
				int num3 = 0;
				while (true)
				{
					if ((int)(num & 0xFFFFFFFFL) >= 1)
					{
						int num4 = 0;
						while (true)
						{
							if (_keys[num2 + num4])
							{
								int z2 = ((global::UnityEngine.Vector3Int)_minPosition).z;
								int x = ((global::UnityEngine.Vector3Int)_minPosition).x;
								GridPosition gridPosition = default;
								gridPosition = new GridPosition(num4 + x, 0, z2 + num3);
								bool flag = _tempGroundPositions.Add(gridPosition);
								num = (long)((uint)((global::UnityEngine.Vector3Int)Size).x | ((ulong)(uint)((global::UnityEngine.Vector3Int)Size).y << 32));
							}
							if (num4 + 1 >= (int)(num & 0xFFFFFFFFL))
							{
								break;
							}
							num4++;
						}
						z = ((global::UnityEngine.Vector3Int)Size).z;
						num2 += num4 + 1;
					}
					if (num3 + 1 >= z)
					{
						break;
					}
					num2 += ((int)((ulong)num >> 32) + -1) * (int)(num & 0xFFFFFFFFL);
					num3++;
				}
				return _tempGroundPositions;
			}
			return _tempGroundPositions;
		}

		public global::System.Collections.Generic.HashSet<global::Sekai.Mysekai.GridPosition> GetTilesOnWallAsList()
		{
			_tempWallPositions.Clear();
			int x = ((global::UnityEngine.Vector3Int)Size).x;
			int y = ((global::UnityEngine.Vector3Int)Size).y;
			if (y >= 1)
			{
				long num = (long)((uint)x | ((ulong)(uint)y << 32));
				int num2 = 0;
				int num3 = 0;
				while (true)
				{
					if ((int)(num & 0xFFFFFFFFL) >= 1)
					{
						int num4 = 0;
						while (true)
						{
							if (_keys[num2 + num4])
							{
								int x2 = ((global::UnityEngine.Vector3Int)_minPosition).x;
								int y2 = ((global::UnityEngine.Vector3Int)_minPosition).y;
								GridPosition gridPosition = default;
								gridPosition = new GridPosition(num4 + x2, y2 + num3, 0);
								bool flag = _tempWallPositions.Add(gridPosition);
								num = (long)((uint)((global::UnityEngine.Vector3Int)Size).x | ((ulong)(uint)((global::UnityEngine.Vector3Int)Size).y << 32));
							}
							if (num4 + 1 >= (int)(num & 0xFFFFFFFFL))
							{
								break;
							}
							num4++;
						}
						num2 += num4 + 1;
					}
					if (num3 + 1 >= (int)((ulong)num >> 32))
					{
						break;
					}
					num3++;
				}
				return _tempWallPositions;
			}
			return _tempWallPositions;
		}

		[global::System.Runtime.CompilerServices.IteratorStateMachineAttribute(typeof(_003CGetEnumerator_003Ed__22))]
		public global::System.Collections.Generic.IEnumerator<global::System.Collections.Generic.KeyValuePair<global::Sekai.Mysekai.GridPosition, global::Sekai.Mysekai.TileData>> GetEnumerator()
		{
			_003CGetEnumerator_003Ed__22 obj = new _003CGetEnumerator_003Ed__22(0);
			obj._003C_003E4__this = this;
			return obj;
		}

		public TileData GetValue(GridPosition p)
		{
			int index = GetIndex(p, _minPosition, Size);
			if (_keys[index])
			{
				return _tiles[index];
			}
			throw new global::System.Collections.Generic.KeyNotFoundException("未定義のキーから値を取り出そうとしました");
		}

		public bool TryGetValue(GridPosition p, out TileData o)
		{
			TileData tileData;
			bool result;
			if (!IsOutside(p))
			{
				int index = GetIndex(p, _minPosition, Size);
				if (!_keys[index])
				{
					tileData = TileData.Null;
					result = false;
				}
				else
				{
					tileData = _tiles[index];
					result = true;
				}
			}
			else
			{
				tileData = TileData.Null;
				result = false;
			}
			o = tileData;
			return result;
		}

		public void TryAdd(GridPosition p)
		{
			if (IsOutside(p))
			{
				global::CP.LogUtility.LogError($"範囲外のTileDataを追加しようとしました X={p.X} Y={p.Y} Z={p.Z} Size:{Size} Min:={_minPosition} MAX:{_maxPosition}");
			}
			else
			{
				int num = GetIndex(minPosition: _minPosition, gridSize: Size, position: p);
				_keys[num] = true;
				TileData[] tiles = _tiles;
				int num2 = tiles.Length;
				if (tiles[num].IsNull)
				{
					_tiles[num] = TileDataFactory.Create();
				}
			}
		}

		public void TryAdd(GridPosition p, int fixtureId, MysekaiUniqueID uId, FixtureLayoutData layoutData)
		{
			if (IsOutside(p))
			{
				global::CP.LogUtility.LogError($"範囲外のTileDataを追加しようとしました X={p.X} Y={p.Y} Z={p.Z} Size:{Size} Min:={_minPosition} MAX:{_maxPosition}");
				return;
			}
			int num = GetIndex(minPosition: _minPosition, gridSize: Size, position: p);
			_keys[num] = true;
			TileData[] tiles = _tiles;
			int num2 = tiles.Length;
			if (tiles[num].IsNull)
			{
				_tiles[num] = TileDataFactory.Create();
			}
			TileData[] tiles2 = _tiles;
			int num3 = tiles2.Length;
			tiles2[num].Set(uId, fixtureId, layoutData);
		}

		public void TryAddJointData(GridPosition p, MysekaiUniqueID uid)
		{
			if (IsOutside(p))
			{
				global::CP.LogUtility.LogError($"範囲外のTileDataに追加しようとしました X={p.X} Y={p.Y} Z={p.Z} ");
				return;
			}
			int num = GetIndex(minPosition: _minPosition, gridSize: Size, position: p);
			_keys[num] = true;
			TileData[] tiles = _tiles;
			int num2 = tiles.Length;
			if (tiles[num].IsNull)
			{
				_tiles[num] = TileDataFactory.Create();
			}
			TileData[] tiles2 = _tiles;
			int num3 = tiles2.Length;
			tiles2[num].SetJointData(uid);
		}

		public void RemoveJointData(GridPosition p, MysekaiUniqueID uid)
		{
			if (!IsOutside(p))
			{
				int index = GetIndex(p, _minPosition, Size);
				if (_keys[index])
				{
					TileData[] tiles = _tiles;
					int num = tiles.Length;
					tiles[index].RemoveJointData(uid);
				}
			}
		}

		public void Resize(global::UnityEngine.Vector3Int tileCount)
		{
			Allocate(tileCount);
		}

		public void RemoveAllTileData()
		{
			int num = ArrayLength;
			if (num < 1)
			{
				return;
			}
			long num2 = 0L;
			int num3 = -32;
			long num4 = 0L;
			while (true)
			{
				bool[] keys = _keys;
				if ((uint)num2 >= (uint)keys.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				if (keys[(nint)(num3 + 32L)])
				{
					TileData[] tiles = _tiles;
					if ((uint)num2 >= (uint)tiles.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					tiles[(nint)num4].Clear();
					num = ArrayLength;
				}
				if (num2 + 1L >= num)
				{
					break;
				}
				num2++;
				num3++;
				num4++;
			}
		}

		private static int GetIndex(int xi, int yi, int zi, global::UnityEngine.Vector3Int size)
		{
			return xi + (yi + size.y * zi) * size.x;
		}

		private static int GetIndex(GridPosition position, global::UnityEngine.Vector3Int minPosition, global::UnityEngine.Vector3Int gridSize)
		{
			return position.X - minPosition.x + (position.Y - minPosition.y + (position.Z - minPosition.z) * gridSize.y) * gridSize.x;
		}

		private static GridPosition GetPosition(global::UnityEngine.Vector3Int index, global::UnityEngine.Vector3Int minPosition)
		{
			GridPosition gridPosition = default;
			return new GridPosition(minPosition.x + index.x, minPosition.y + index.y, minPosition.z + index.z);
		}

		private static GridPosition GetGroundPosition(int xIndex, int zIndex, int minPositionX, int minPositionZ)
		{
			GridPosition gridPosition = default;
			return new GridPosition(minPositionX + xIndex, 0, minPositionZ + zIndex);
		}

		private static GridPosition GetWallPosition(int xi, int yi, int minPositionX, int minPositionY)
		{
			GridPosition gridPosition = default;
			return new GridPosition(minPositionX + xi, minPositionY + yi, 0);
		}

		public void RemoveTileData(MysekaiUniqueID uniqueID, GridBound bound)
		{
			for (int num = bound.Min.Z; num <= bound.Max.Z; num++)
			{
				for (int num2 = bound.Min.Y; num2 <= bound.Max.Y; num2++)
				{
					for (int num3 = bound.Min.X; num3 <= bound.Max.X; num3++)
					{
						GridPosition gridPosition = default;
						int index = GetIndex(new GridPosition(num3, num2, num), _minPosition, Size);
						if (_keys[index])
						{
							TileData[] tiles = _tiles;
							int num4 = tiles.Length;
							if (tiles[index].IsExists)
							{
								TileData[] tiles2 = _tiles;
								int num5 = tiles2.Length;
								if (tiles2[index].UId == uniqueID)
								{
									TileData[] tiles3 = _tiles;
									int num6 = tiles3.Length;
									tiles3[index].Clear();
								}
							}
						}
					}
				}
			}
		}

		public void RemoveTileData(MysekaiUniqueID uniqueID)
		{
			if (ArrayLength < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = -32;
			long num3 = 0L;
			while (true)
			{
				bool[] keys = _keys;
				if ((uint)num >= (uint)keys.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				if (keys[(nint)(num2 + 32L)])
				{
					TileData[] tiles = _tiles;
					if ((uint)num >= (uint)tiles.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if (tiles[(nint)num3].IsExists)
					{
						TileData[] tiles2 = _tiles;
						if ((uint)num >= (uint)tiles2.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						if (tiles2[(nint)num3].UId == uniqueID)
						{
							TileData[] tiles3 = _tiles;
							if ((uint)num >= (uint)tiles3.Length)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							tiles3[(nint)num3].Clear();
						}
					}
				}
				if (num + 1L >= ArrayLength)
				{
					break;
				}
				num++;
				num2++;
				num3++;
			}
		}

		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private sealed class _003CGetEnumerator_003Ed__22 : global::System.Collections.Generic.IEnumerator<global::System.Collections.Generic.KeyValuePair<global::Sekai.Mysekai.GridPosition, global::Sekai.Mysekai.TileData>>, global::System.Collections.IEnumerator, global::System.IDisposable
		{
			internal int _003C_003E1__state;

			internal global::System.Collections.Generic.KeyValuePair<global::Sekai.Mysekai.GridPosition, global::Sekai.Mysekai.TileData> _003C_003E2__current;

			public TileDataDictionary _003C_003E4__this;

			internal int _003Ccounter_003E5__2;

			internal int _003Czi_003E5__3;

			internal int _003Cyi_003E5__4;

			internal int _003Cxi_003E5__5;

			global::System.Collections.Generic.KeyValuePair<global::Sekai.Mysekai.GridPosition, global::Sekai.Mysekai.TileData> global::System.Collections.Generic.IEnumerator<global::System.Collections.Generic.KeyValuePair<global::Sekai.Mysekai.GridPosition, global::Sekai.Mysekai.TileData>>.Current
			{
				[global::System.Diagnostics.DebuggerHiddenAttribute]
				get
				{
					return _003C_003E2__current;
				}
			}

			object global::System.Collections.IEnumerator.Current
			{
				[global::System.Diagnostics.DebuggerHiddenAttribute]
				get
				{
					return _003C_003E2__current;
				}
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			public _003CGetEnumerator_003Ed__22(int _003C_003E1__state)
			{
				this._003C_003E1__state = _003C_003E1__state;
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			void global::System.IDisposable.Dispose()
			{
			}

			public bool MoveNext()
			{
				int num3 = default;
				int num = _003C_003E1__state;
				TileDataDictionary tileDataDictionary = _003C_003E4__this;
				if (num != 1)
				{
					if (num != 0)
					{
						return false;
					}
					_003C_003E1__state = -1;
					_003Ccounter_003E5__2 = 0;
					_003Czi_003E5__3 = 0;
					goto IL_0193;
				}
				int num2 = _003Cxi_003E5__5;
				_003C_003E1__state = -1;
				IL_0097:
				_003Cxi_003E5__5 = num2 + 1;
				num2++;
				goto IL_00c1;
				IL_012a:
				if (num3 >= ((global::UnityEngine.Vector3Int)tileDataDictionary.Size).y)
				{
					int num4 = _003Czi_003E5__3;
					_003Czi_003E5__3 = num4 + 1;
					num = num4 + 1;
					goto IL_0193;
				}
				_003Cxi_003E5__5 = 0;
				num2 = 0;
				IL_00c1:
				if (num2 >= ((global::UnityEngine.Vector3Int)tileDataDictionary.Size).x)
				{
					int num5 = _003Cyi_003E5__4;
					_003Cyi_003E5__4 = num5 + 1;
					num3 = num5 + 1;
					goto IL_012a;
				}
				int num6 = _003Ccounter_003E5__2;
				_003Ccounter_003E5__2 = num6 + 1;
				if (!tileDataDictionary._keys[num6])
				{
					goto IL_0097;
				}
				TileData[] tiles = tileDataDictionary._tiles;
				int num7 = _003Czi_003E5__3;
				int num8 = _003Cyi_003E5__4;
				int x = ((global::UnityEngine.Vector3Int)tileDataDictionary._minPosition).x;
				int y = ((global::UnityEngine.Vector3Int)tileDataDictionary._minPosition).y;
				int z = ((global::UnityEngine.Vector3Int)tileDataDictionary._minPosition).z;
				TileData value = tiles[num6];
				GridPosition gridPosition = default;
				gridPosition = new GridPosition(num2 + x, num8 + y, z + num7);
				global::System.Collections.Generic.KeyValuePair<global::Sekai.Mysekai.GridPosition, global::Sekai.Mysekai.TileData> keyValuePair = default;
				_003C_003E2__current = new global::System.Collections.Generic.KeyValuePair<global::Sekai.Mysekai.GridPosition, global::Sekai.Mysekai.TileData>(gridPosition, value);
				_003C_003E1__state = 1;
				return true;
				IL_0193:
				if (num >= ((global::UnityEngine.Vector3Int)tileDataDictionary.Size).z)
				{
					return false;
				}
				_003Cyi_003E5__4 = 0;
				num3 = 0;
				goto IL_012a;
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			void global::System.Collections.IEnumerator.Reset()
			{
				throw new global::System.NotSupportedException();
			}
		}
	}
}
