using System;
using System.Collections.Generic;
using CP;
using Sekai.Extensions;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class GridData
	{
		public MysekaiLayoutType LayoutType { get; private set; }

		public TileDataDictionary TileList { get; private set; } = new TileDataDictionary();

		public global::UnityEngine.Vector3Int TileCount { get; private set; } = new global::UnityEngine.Vector3Int(52, 10, 52);

		public GridBound GridBound { get; private set; }

		public global::System.Collections.Generic.HashSet<global::Sekai.Mysekai.MysekaiUniqueID> FixtureUIDList { get; private set; } = new global::System.Collections.Generic.HashSet<global::Sekai.Mysekai.MysekaiUniqueID>();

		public void SetupGridData(MysekaiLayoutType layoutType, global::UnityEngine.Vector3Int size)
		{
			TileDataDictionary tileDataDictionary = TileList;
			LayoutType = layoutType;
			tileDataDictionary.Allocate(size);
			TileCount = size;
			if (((((size.x & 1) | (int)((uint)size.x >> 31 << 31)) == 1) ? (((int)((uint)((size.x < 0) ? (size.x + 1) : size.x) >> 1 << 1) >> 1) + 1) : ((int)((uint)((size.x < 0) ? (size.x + 1) : size.x) >> 1 << 1) >> 1)) >= 1)
			{
				int num = 0 - ((((size.x & 1) | (int)((uint)size.x >> 31 << 31)) == 1) ? (((int)((uint)((size.x < 0) ? (size.x + 1) : size.x) >> 1 << 1) >> 1) + 1) : ((int)((uint)((size.x < 0) ? (size.x + 1) : size.x) >> 1 << 1) >> 1));
				int y = size.y;
				int num2 = num;
				while (true)
				{
					if (((((size.z & 1) | (int)((uint)size.z >> 31 << 31)) == 1) ? (((int)((uint)((size.z < 0) ? (size.z + 1) : size.z) >> 1 << 1) >> 1) + 1) : ((int)((uint)((size.z < 0) ? (size.z + 1) : size.z) >> 1 << 1) >> 1)) >= 1)
					{
						int num3 = 0 - ((((size.z & 1) | (int)((uint)size.z >> 31 << 31)) == 1) ? (((int)((uint)((size.z < 0) ? (size.z + 1) : size.z) >> 1 << 1) >> 1) + 1) : ((int)((uint)((size.z < 0) ? (size.z + 1) : size.z) >> 1 << 1) >> 1));
						while (true)
						{
							if (y >= 1)
							{
								int num4 = 0;
								while (true)
								{
									TileDataDictionary tileDataDictionary2 = TileList;
									GridPosition gridPosition = default;
									tileDataDictionary2.TryAdd(new GridPosition(num2, num4, num3));
									int x = ((global::UnityEngine.Vector3Int)TileCount).x;
									y = ((global::UnityEngine.Vector3Int)TileCount).y;
									if (num4 + 1 >= y)
									{
										break;
									}
									num4++;
								}
							}
							if (num3 + 1 == ((((size.z & 1) | (int)((uint)size.z >> 31 << 31)) == 1) ? (((int)((uint)((size.z < 0) ? (size.z + 1) : size.z) >> 1 << 1) >> 1) + 1) : ((int)((uint)((size.z < 0) ? (size.z + 1) : size.z) >> 1 << 1) >> 1)))
							{
								break;
							}
							num3++;
						}
					}
					if (num2 + 1 >= ((((size.x & 1) | (int)((uint)size.x >> 31 << 31)) == 1) ? (((int)((uint)((size.x < 0) ? (size.x + 1) : size.x) >> 1 << 1) >> 1) + 1) : ((int)((uint)((size.x < 0) ? (size.x + 1) : size.x) >> 1 << 1) >> 1)))
					{
						break;
					}
					num2++;
				}
			}
			GridPosition min = default;
			min = new GridPosition(0 - ((((size.x & 1) | (int)((uint)size.x >> 31 << 31)) == 1) ? (((int)((uint)((size.x < 0) ? (size.x + 1) : size.x) >> 1 << 1) >> 1) + 1) : ((int)((uint)((size.x < 0) ? (size.x + 1) : size.x) >> 1 << 1) >> 1)), 0, 0 - ((((size.z & 1) | (int)((uint)size.z >> 31 << 31)) == 1) ? (((int)((uint)((size.z < 0) ? (size.z + 1) : size.z) >> 1 << 1) >> 1) + 1) : ((int)((uint)((size.z < 0) ? (size.z + 1) : size.z) >> 1 << 1) >> 1)));
			int y2 = ((global::UnityEngine.Vector3Int)TileCount).y;
			GridPosition max = default;
			max = new GridPosition(((((size.x & 1) | (int)((uint)size.x >> 31 << 31)) == 1) ? (((int)((uint)((size.x < 0) ? (size.x + 1) : size.x) >> 1 << 1) >> 1) + 1) : ((int)((uint)((size.x < 0) ? (size.x + 1) : size.x) >> 1 << 1) >> 1)) + -1, y2 + -1, ((((size.z & 1) | (int)((uint)size.z >> 31 << 31)) == 1) ? (((int)((uint)((size.z < 0) ? (size.z + 1) : size.z) >> 1 << 1) >> 1) + 1) : ((int)((uint)((size.z < 0) ? (size.z + 1) : size.z) >> 1 << 1) >> 1)) + -1);
			GridBound gridBound = default;
			GridBound = new GridBound(min, max);
		}

		public void AddTileData(int fixtureId, MysekaiUniqueID uId, FixtureLayoutData layoutData, global::System.Collections.Generic.List<global::Sekai.Mysekai.GridBound> addUsingGridBoundList)
		{
			FixtureLayoutData fixtureLayoutData;
			if (!BitUtility.HasAnyFlag(layoutData.LayoutType, MysekaiLayoutType.wall))
			{
				fixtureLayoutData = layoutData;
			}
			else
			{
				fixtureLayoutData = new FixtureLayoutData(FieldUtility.ConvertPositionToWallPosition(layoutData.LayoutType, layoutData.Center), layoutData.GridSize, layoutType: layoutData.LayoutType, direction: layoutData.Direction);
				fixtureLayoutData.InitializeTiles();
			}
			TileDataDictionary tileDataDictionary = TileList;
			GridPosition min = fixtureLayoutData.Min;
			if (tileDataDictionary.ContainsKey(min))
			{
				if (!TileList.GetValue(min).IsExists)
				{
					bool flag = FixtureUIDList.Add(uId);
					AddGridSizeTileData(fixtureId, uId, fixtureLayoutData, min);
					AddUsingGridTileData(fixtureId, uId, fixtureLayoutData, addUsingGridBoundList);
				}
				else
				{
					global::CP.LogUtility.LogError($"すでに家具が設定されています min={min.ToVector3Int()}");
				}
			}
			else
			{
				global::CP.LogUtility.LogError($"範囲外に設置しようとしました min={min.ToVector3Int()}");
			}
		}

		public void AddJointData(int fixtureId, MysekaiUniqueID uId, FixtureLayoutData layoutData)
		{
			TileDataDictionary tileDataDictionary = TileList;
			GridPosition min = layoutData.Min;
			if (tileDataDictionary.ContainsKey(min))
			{
				if (!TileList.GetValue(min).IsExists)
				{
					bool flag = FixtureUIDList.Add(uId);
					AddTileData(fixtureId, uId, layoutData, min);
					if (layoutData.GetCurrentGridSize().x < 1)
					{
						return;
					}
					GridPosition gridPosition = default;
					int num = 0;
					while (true)
					{
						if (layoutData.GetCurrentGridSize().z >= 1)
						{
							int num2 = 0;
							while (true)
							{
								AddJointData(new GridPosition(num + min.X, 0, min.Z + num2), uId);
								if (num2 + 1 >= layoutData.GetCurrentGridSize().z)
								{
									break;
								}
								num2++;
							}
						}
						if (num + 1 >= layoutData.GetCurrentGridSize().x)
						{
							break;
						}
						num++;
					}
				}
				else
				{
					global::CP.LogUtility.LogError($"すでに家具が設定されています min={min.ToVector3Int()}");
				}
			}
			else
			{
				global::CP.LogUtility.LogError($"範囲外に設置しようとしました min={min.ToVector3Int()}");
			}
		}

		private void AddGridSizeTileData(int fixtureId, MysekaiUniqueID uId, FixtureLayoutData layoutData, GridPosition min)
		{
			if (layoutData.GetCurrentGridSize().x < 1)
			{
				return;
			}
			GridPosition gridPosition = default;
			int num = 0;
			while (true)
			{
				if (layoutData.GetCurrentGridSize().z >= 1)
				{
					int num2 = 0;
					while (true)
					{
						if (layoutData.GetCurrentGridSize().y >= 1)
						{
							int num3 = 0;
							while (true)
							{
								GridPosition center = layoutData.Center;
								AddTileData(fixtureId, uId, layoutData, new GridPosition(num + min.X, num3 + center.Y, num2 + min.Z));
								if (num3 + 1 >= layoutData.GetCurrentGridSize().y)
								{
									break;
								}
								num3++;
							}
						}
						if (num2 + 1 >= layoutData.GetCurrentGridSize().z)
						{
							break;
						}
						num2++;
					}
				}
				if (num + 1 >= layoutData.GetCurrentGridSize().x)
				{
					break;
				}
				num++;
			}
		}

		private void AddUsingGridTileData(int fixtureId, MysekaiUniqueID uId, FixtureLayoutData layoutData, global::System.Collections.Generic.List<global::Sekai.Mysekai.GridBound> addUsingGridBoundList)
		{
			if (addUsingGridBoundList.IsNullOrEmpty())
			{
				return;
			}
			global::System.Collections.Generic.List<global::Sekai.Mysekai.GridBound>.Enumerator enumerator = addUsingGridBoundList.GetEnumerator();
			GridPosition key = default;
			try
			{
				while (enumerator.MoveNext())
				{
					GridBound current = enumerator.Current;
					int num = 0;
					while (true)
					{
						sbyte num2 = ((current.Max.Z <= current.Min.Z) ? current.Max.Z : current.Min.Z);
						int num3 = ((current.Max.Z - current.Min.Z == 0) ? 1 : (((current.Max.Z - current.Min.Z < 0) ? (-(current.Max.Z - current.Min.Z)) : (current.Max.Z - current.Min.Z)) + 1));
						int num4 = num2;
						while (true)
						{
							GridPosition center = layoutData.Center;
							key = new GridPosition(num + ((current.Max.X <= current.Min.X) ? current.Max.X : current.Min.X), center.Y, num4);
							AddTileData(fixtureId, uId, layoutData, key);
							if (num3 == 1)
							{
								break;
							}
							num4++;
							num3 += -1;
						}
						if (num + 1 == ((current.Max.X - current.Min.X == 0) ? 1 : (((current.Max.X - current.Min.X < 0) ? (-(current.Max.X - current.Min.X)) : (current.Max.X - current.Min.X)) + 1)))
						{
							break;
						}
						num++;
					}
				}
			}
			finally
			{
				enumerator.Dispose();
			}
		}

		private void AddTileData(int fixtureId, MysekaiUniqueID uId, FixtureLayoutData layoutData, GridPosition key)
		{
			if (TileList.ContainsKey(key))
			{
				TileList.TryAdd(key, fixtureId, uId, layoutData);
			}
		}

		private void AddJointData(GridPosition key, MysekaiUniqueID uid)
		{
			if (TileList.ContainsKey(key))
			{
				TileList.TryAddJointData(key, uid);
			}
		}

		public void RemoveTileData(MysekaiUniqueID uniqueID)
		{
			bool flag = FixtureUIDList.Remove(uniqueID);
			TileList.RemoveTileData(uniqueID);
		}

		public void RemoveTileData(MysekaiUniqueID uniqueID, GridBound bound)
		{
			bool flag = FixtureUIDList.Remove(uniqueID);
			TileList.RemoveTileData(uniqueID, bound);
		}

		public void RemoveJointData(GridPosition min, global::UnityEngine.Vector3Int size, MysekaiUniqueID uid)
		{
			if (TileList.ContainsKey(min))
			{
				bool flag = FixtureUIDList.Remove(uid);
				if (size.x < 1)
				{
					return;
				}
				GridPosition gridPosition = default;
				int num = 0;
				while (true)
				{
					if (size.z >= 1)
					{
						sbyte num2 = min.Z;
						int num3 = size.z;
						int num4 = num2;
						while (true)
						{
							gridPosition = new GridPosition(num + min.X, 0, num4);
							TileList.RemoveJointData(gridPosition, uid);
							if (num3 == 1)
							{
								break;
							}
							num4++;
							num3 += -1;
						}
					}
					if (num + 1 == size.x)
					{
						break;
					}
					num++;
				}
			}
			else
			{
				global::CP.LogUtility.LogError($"範囲外が指定されました min={min.ToVector3Int()}");
			}
		}

		public void RemoveAllTileData()
		{
			TileList.RemoveAllTileData();
			FixtureUIDList.Clear();
		}

		public TileData GetTileData(GridPosition gridPosition)
		{
			if (TileList.ContainsKey(gridPosition))
			{
				return TileList.GetValue(gridPosition);
			}
			return TileData.Null;
		}

		public GridData Clone()
		{
			GridData gridData = new GridData();
			gridData.LayoutType = LayoutType;
			gridData.TileCount = TileCount;
			gridData.GridBound = ((GridBound)GridBound).Clone();
			gridData.FixtureUIDList = new global::System.Collections.Generic.HashSet<global::Sekai.Mysekai.MysekaiUniqueID>(FixtureUIDList);
			gridData.TileList = new TileDataDictionary();
			foreach (global::System.Collections.Generic.KeyValuePair<global::Sekai.Mysekai.GridPosition, global::Sekai.Mysekai.TileData> item in TileList)
			{
				FixtureLayoutData layoutData = item.Value.LayoutData;
				FixtureLayoutData layoutData2 = ((layoutData != null) ? new FixtureLayoutData(gridSize: layoutData.GridSize, gridPosition: layoutData.Center, direction: layoutData.Direction, layoutType: layoutData.LayoutType) : null);
				TileDataDictionary tileDataDictionary = gridData.TileList;
				int fixtureId = item.Value.FixtureId;
				MysekaiUniqueID uId = item.Value.UId;
				if (tileDataDictionary == null)
				{
					throw new global::System.NullReferenceException();
				}
				tileDataDictionary.TryAdd(item.Key, fixtureId, uId, layoutData2);
			}
			return gridData;
		}
	}
}
