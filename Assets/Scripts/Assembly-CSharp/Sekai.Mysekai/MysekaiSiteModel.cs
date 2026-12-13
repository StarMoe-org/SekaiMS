using System.Runtime.CompilerServices;
using System.Diagnostics;
using System.Collections;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using CP;
using Sekai.ApiData;
using Sekai.Extensions;
using UnityEngine;
using UnityEngine.AI;

namespace Sekai.Mysekai
{
	public class MysekaiSiteModel
	{
		internal MysekaiSiteDataModel _dataModel;

		private global::System.Collections.Generic.HashSet<global::Sekai.Mysekai.LayoutedPutCostData> _layoutedPutCostDataList;

		public global::System.Collections.Generic.List<global::Sekai.Mysekai.GridData> GridDataList => _dataModel.GridDataList;

		public LocationTable LocationTable => _dataModel.LocationTable;

		public int SiteId => _dataModel.MasterMysekaiSite.id;

		public global::Sekai.MysekaiSiteType SiteType => _dataModel.MasterMysekaiSite.SiteType;

		public global::Sekai.MysekaiSiteCategory SiteCategory => _dataModel.MasterMysekaiSite.SiteCategory;

		public global::Sekai.ApiData.MysekaiFixtureSurfaceAppearanceData SurfaceAppearanceFloorData => _dataModel.SurfaceAppearanceFloorData;

		public global::Sekai.ApiData.MysekaiFixtureSurfaceAppearanceData SurfaceAppearanceWallData => _dataModel.SurfaceAppearanceWallData;

		public global::UnityEngine.Vector3 SitePosition => _dataModel.SitePosition;

		public string AssetBundleName => _dataModel.MasterMysekaiSite.assetbundleName;

		public global::System.Collections.Generic.List<global::Sekai.Mysekai.GridPosition> WalkableGridPositionList => _dataModel.WalkableGridPositionList;

		public global::System.Collections.Generic.HashSet<global::Sekai.Mysekai.LayoutedPutCostData> LayoutedPutCostDataList => _layoutedPutCostDataList;

		public bool IsIndoor => (uint)(SiteType + -1) < 3u;

		public MysekaiSiteModel()
		{
		}

		public MysekaiSiteModel(MysekaiSiteModel source)
		{
			if (source == null)
			{
				return;
			}
			_dataModel = new MysekaiSiteDataModel
			{
				MasterMysekaiSite = source._dataModel.MasterMysekaiSite,
				SitePosition = source._dataModel.SitePosition,
				SurfaceAppearanceFloorData = source._dataModel.SurfaceAppearanceFloorData,
				SurfaceAppearanceWallData = source._dataModel.SurfaceAppearanceWallData,
				GridDataList = new global::System.Collections.Generic.List<global::Sekai.Mysekai.GridData>(source._dataModel.GridDataList),
				WalkableGridPositionList = new global::System.Collections.Generic.List<global::Sekai.Mysekai.GridPosition>(source._dataModel.WalkableGridPositionList),
				LocationTable = source._dataModel.LocationTable
			};
			_layoutedPutCostDataList = new global::System.Collections.Generic.HashSet<global::Sekai.Mysekai.LayoutedPutCostData>();
			foreach (LayoutedPutCostData layoutedPutCostData2 in source._layoutedPutCostDataList)
			{
				LayoutedPutCostData layoutedPutCostData = new LayoutedPutCostData(layoutedPutCostData2.FixtureId, layoutedPutCostData2.ColorId);
				foreach (string uniqueID in layoutedPutCostData2.UniqueIDList)
				{
					layoutedPutCostData.AddUniqueID(uniqueID);
				}
				bool flag = _layoutedPutCostDataList.Add(layoutedPutCostData);
			}
		}

		public void Initialize(global::Sekai.ApiData.MasterMysekaiSite masterMysekaiSite)
		{
			MysekaiSiteDataModel mysekaiSiteDataModel = new MysekaiSiteDataModel();
			mysekaiSiteDataModel.GridDataList = new global::System.Collections.Generic.List<global::Sekai.Mysekai.GridData>();
			mysekaiSiteDataModel.WalkableGridPositionList = new global::System.Collections.Generic.List<global::Sekai.Mysekai.GridPosition>();
			mysekaiSiteDataModel.MasterMysekaiSite = masterMysekaiSite;
			int positionX = masterMysekaiSite.positionX;
			int positionY = masterMysekaiSite.positionY;
			int positionZ = masterMysekaiSite.positionZ;
			mysekaiSiteDataModel.SitePosition = new global::UnityEngine.Vector3
			{
				x = positionX,
				y = positionY,
				z = positionZ
			};
			_dataModel = mysekaiSiteDataModel;
			_layoutedPutCostDataList = new global::System.Collections.Generic.HashSet<global::Sekai.Mysekai.LayoutedPutCostData>();
		}

		public void CreateGridData(MysekaiLayoutType layoutType, global::UnityEngine.Vector3Int size)
		{
			if (_dataModel.GridDataList.IsNullOrEmpty() || !_dataModel.GridDataList.Any((GridData data) => data.LayoutType == layoutType))
			{
				GridData gridData = new GridData();
				gridData.SetupGridData(layoutType, size);
				_dataModel.GridDataList.Add(gridData);
				_dataModel.LocationTable = new LocationTable(MysekaiConstants.TILE_SIZE);
				ValueObjectConvertExtensions.Setup(_dataModel.LocationTable);
			}
		}

		public void RefreshGridData(MysekaiLayoutType layoutType, global::UnityEngine.Vector3Int size)
		{
			GridData gridData = _dataModel.GridDataList.FirstOrDefault((GridData data) => data.LayoutType == layoutType);
			if (gridData == null)
			{
				gridData = new GridData();
				gridData.SetupGridData(layoutType, size);
				_dataModel.GridDataList.Add(gridData);
			}
			TileDataDictionary tileDataDictionary = new TileDataDictionary(gridData.TileList);
			gridData.SetupGridData(layoutType, size);
			foreach (global::System.Collections.Generic.KeyValuePair<global::Sekai.Mysekai.GridPosition, global::Sekai.Mysekai.TileData> item in tileDataDictionary)
			{
				gridData.TileList.TryAdd(item.Key);
			}
			_dataModel.LocationTable = new LocationTable(MysekaiConstants.TILE_SIZE);
			ValueObjectConvertExtensions.Setup(_dataModel.LocationTable);
		}

		public void AddTileData(MysekaiLayoutType layoutType, int fixtureId, MysekaiUniqueID uId, FixtureLayoutData layoutData, global::System.Collections.Generic.List<global::Sekai.Mysekai.GridBound> addUsingGridBoundList)
		{
			GetGridData(layoutType).AddTileData(fixtureId, uId, layoutData, addUsingGridBoundList);
		}

		public void AddJointData(MysekaiLayoutType layoutType, int fixtureId, MysekaiUniqueID uId, FixtureLayoutData layoutData)
		{
			GetGridData(layoutType)?.AddJointData(fixtureId, uId, layoutData);
		}

		public void SetSurfaceAppearanceFloorId(int fixtureId, int textureId)
		{
			MysekaiSiteDataModel dataModel = _dataModel;
			global::Sekai.ApiData.MysekaiFixtureSurfaceAppearanceData mysekaiFixtureSurfaceAppearanceData = new global::Sekai.ApiData.MysekaiFixtureSurfaceAppearanceData();
			mysekaiFixtureSurfaceAppearanceData.mysekaiFixtureSurfaceAppearanceType = global::Sekai.MysekaiFixtureSurfaceAppearanceType.floor_appearance.ToString();
			mysekaiFixtureSurfaceAppearanceData.mysekaiFixtureId = fixtureId;
			mysekaiFixtureSurfaceAppearanceData.textureId = textureId;
			dataModel.SurfaceAppearanceFloorData = mysekaiFixtureSurfaceAppearanceData;
			_dataModel.SurfaceAppearanceFloorData.ConvertToEnum();
			_dataModel.SurfaceAppearanceFloorData.CalculatePutCost();
		}

		public void SetSurfaceAppearanceWallId(int fixtureId, int textureId)
		{
			MysekaiSiteDataModel dataModel = _dataModel;
			global::Sekai.ApiData.MysekaiFixtureSurfaceAppearanceData mysekaiFixtureSurfaceAppearanceData = new global::Sekai.ApiData.MysekaiFixtureSurfaceAppearanceData();
			mysekaiFixtureSurfaceAppearanceData.mysekaiFixtureSurfaceAppearanceType = global::Sekai.MysekaiFixtureSurfaceAppearanceType.wall_appearance.ToString();
			mysekaiFixtureSurfaceAppearanceData.mysekaiFixtureId = fixtureId;
			mysekaiFixtureSurfaceAppearanceData.textureId = textureId;
			dataModel.SurfaceAppearanceWallData = mysekaiFixtureSurfaceAppearanceData;
			_dataModel.SurfaceAppearanceWallData.ConvertToEnum();
			_dataModel.SurfaceAppearanceWallData.CalculatePutCost();
		}

		public void ResetSurfaceAppearanceFloorData()
		{
			_dataModel.SurfaceAppearanceFloorData = null;
		}

		public void ResetSurfaceAppearanceWallData()
		{
			_dataModel.SurfaceAppearanceWallData = null;
		}

		public void RemoveTileData(MysekaiLayoutType layoutType, MysekaiUniqueID uniqueID)
		{
			GetGridData(layoutType)?.RemoveTileData(uniqueID);
		}

		public void RemoveJointData(MysekaiLayoutType layoutType, GridPosition center, global::UnityEngine.Vector3Int size, MysekaiUniqueID uid)
		{
			GetGridData(layoutType)?.RemoveJointData(center, size, uid);
		}

		public void ClearAllTileData()
		{
			if (_dataModel.GridDataList.IsNullOrEmpty())
			{
				return;
			}
			foreach (GridData gridData in _dataModel.GridDataList)
			{
				gridData.RemoveAllTileData();
			}
		}

		public void RemoveTileDataAll()
		{
			if (_dataModel.GridDataList.IsNullOrEmpty())
			{
				return;
			}
			foreach (GridData gridData in _dataModel.GridDataList)
			{
				gridData.RemoveAllTileData();
			}
			global::System.Collections.Generic.List<global::Sekai.Mysekai.GridData> gridDataList = _dataModel.GridDataList;
			int count = gridDataList.Count;
			gridDataList.Clear();
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public GridData GetGridData(MysekaiLayoutType layoutType)
		{
			if (!_dataModel.GridDataList.IsNullOrEmpty())
			{
				global::System.Collections.Generic.List<global::Sekai.Mysekai.GridData>.Enumerator enumerator = _dataModel.GridDataList.GetEnumerator();
				while (true)
				{
					try
					{
						if (enumerator.MoveNext())
						{
							if (enumerator.Current == null)
							{
								throw new global::System.NullReferenceException();
							}
							goto IL_00d4;
						}
					}
					catch (global::System.Exception ex)
					{
						enumerator.Dispose();
						if (ex == null)
						{
							break;
						}
						throw;
					}
					enumerator.Dispose();
					break;
					IL_00d4:
					if (enumerator.Current.LayoutType != layoutType)
					{
						continue;
					}
					((global::System.Collections.Generic.List<global::Sekai.Mysekai.GridData>.Enumerator)enumerator).Dispose();
					return enumerator.Current;
				}
			}
			return null;
		}

		public global::UnityEngine.Vector3 ClampToFloorBounds(global::UnityEngine.Vector3 lookAt)
		{
			GridData gridData = GetGridData(MysekaiLayoutType.floor);
			MysekaiSiteDataModel dataModel = _dataModel;
			GridPosition min = gridData.GridBound.Min;
			float x = dataModel.SitePosition.x;
			float z = dataModel.SitePosition.z;
			global::UnityEngine.Vector3 vector = min.ToFieldPosition().ToVector3();
			global::UnityEngine.Vector3 vector2 = gridData.GridBound.Max.ToFieldPosition().ToVector3();
			return new global::UnityEngine.Vector3
			{
				x = ((lookAt.x < x + vector.x) ? (x + vector.x) : ((!(lookAt.x > x + vector2.x)) ? lookAt.x : (x + vector2.x))),
				y = lookAt.y,
				z = ((lookAt.z < z + vector.z) ? (z + vector.z) : ((!(lookAt.z > z + vector2.z)) ? lookAt.z : (z + vector2.z)))
			};
		}

		public GridData[] GetGridDataAll()
		{
			return _dataModel.GridDataList.ToArray();
		}

		public TileData GetTileData(MysekaiLayoutType layoutType, GridPosition gridPosition)
		{
			return GetGridData(layoutType)?.GetTileData(gridPosition) ?? TileData.Null;
		}

		public TileData GetPlacedTileData(MysekaiLayoutType layoutType, MysekaiUniqueID uid)
		{
			TileData result = default;
			if (_dataModel.GridDataList.IsNullOrEmpty())
			{
				result = TileData.Null;
				return result;
			}
			GridData gridData = GetGridData(layoutType);
			if (gridData == null)
			{
				result = TileData.Null;
				return result;
			}
			global::System.Collections.Generic.IEnumerator<global::System.Collections.Generic.KeyValuePair<global::Sekai.Mysekai.GridPosition, global::Sekai.Mysekai.TileData>> enumerator = gridData.TileList.GetEnumerator();
			global::System.Collections.Generic.KeyValuePair<global::Sekai.Mysekai.GridPosition, global::Sekai.Mysekai.TileData> current;
			global::System.Exception ex2;
			int num;
			try
			{
				while (enumerator.MoveNext())
				{
					current = enumerator.Current;
					result = current.Value;
					if (!result.IsExists)
					{
						continue;
					}
					result = current.Value;
					if (result.UId.Equals(uid))
					{
						goto IL_0184;
					}
				}
			}
			catch (global::System.Exception ex)
			{
				ex2 = ex;
				if (enumerator != null)
				{
					num = 0;
					goto IL_0202;
				}
				num = 0;
				goto IL_0211;
			}
			if (enumerator != null)
			{
				ex2 = null;
				num = 7;
			}
			else
			{
				ex2 = null;
				num = 7;
				goto IL_0211;
			}
			IL_0202:
			enumerator.Dispose();
			goto IL_0211;
			IL_0184:
			result = current.Value;
			if (enumerator != null)
			{
				ex2 = null;
				num = 6;
				goto IL_0202;
			}
			ex2 = null;
			num = 6;
			IL_0211:
			if (ex2 == null)
			{
				if (num == 7)
				{
					result = TileData.Null;
				}
				else if (num != 6)
				{
					result = TileData.Null;
					return result;
				}
				return result;
			}
			throw ex2;
		}

		public MysekaiLayoutType GetPlacedLayoutType(MysekaiUniqueID uid)
		{
			MysekaiLayoutType result;
			if (!_dataModel.GridDataList.IsNullOrEmpty())
			{
				using (global::System.Collections.Generic.List<global::Sekai.Mysekai.GridData>.Enumerator enumerator = _dataModel.GridDataList.GetEnumerator())
				{
					while (true)
					{
						if (!enumerator.MoveNext())
						{
							result = MysekaiLayoutType.none;
							break;
						}
						GridData current = enumerator.Current;
						if (current.FixtureUIDList.IsNullOrEmpty())
						{
							continue;
						}
						global::System.Collections.Generic.HashSet<global::Sekai.Mysekai.MysekaiUniqueID>.Enumerator enumerator2 = current.FixtureUIDList.GetEnumerator();
						global::System.Exception ex2;
						int num;
						while (true)
						{
							bool flag;
							try
							{
								if (enumerator2.MoveNext())
								{
									flag = enumerator2.Current.Equals(uid);
									goto IL_014d;
								}
							}
							catch (global::System.Exception ex)
							{
								ex2 = ex;
								num = 0;
								goto IL_019a;
							}
							ex2 = null;
							num = 3;
							goto IL_019a;
							IL_014d:
							if (!flag)
							{
								continue;
							}
							result = current.LayoutType;
							ex2 = null;
							num = 7;
							break;
							IL_019a:
							result = MysekaiLayoutType.none;
							break;
						}
						enumerator2.Dispose();
						if (ex2 != null)
						{
							throw ex2;
						}
						if (num == 3)
						{
							continue;
						}
						break;
					}
				}
			}
			else
			{
				result = MysekaiLayoutType.none;
			}
			return result;
		}

		public global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiUniqueID> GetPlacedFixtureUniqueIdList(MysekaiLayoutType layoutType)
		{
			return _dataModel.GridDataList.Where((GridData x) => BitUtility.HasAnyFlag(value: x.LayoutType, flag: layoutType)).SelectMany((GridData x) => x.FixtureUIDList).ToList();
		}

		public MysekaiLayoutType GetFirstEditWallType()
		{
			float yaw = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.FieldCamera.Yaw;
			int length = global::System.Enum.GetValues(typeof(Direction)).Length;
			int num;
			if (yaw == float.PositiveInfinity)
			{
				num = -23860929;
			}
			else
			{
				float num2 = yaw;
				uint num3 = (uint)((ulong)(((num2 == num2) ? ((!(num2 < 2.1474836E+09f)) ? int.MaxValue : ((num2 > -2.1474836E+09f) ? ((int)num2) : int.MinValue)) : 0) * -1240768329L) >> 32);
				float num4 = yaw;
				int num5 = (int)((uint)((int)num3 + ((num4 == num4) ? ((!(num4 < 2.1474836E+09f)) ? int.MaxValue : ((num4 > -2.1474836E+09f) ? ((int)num4) : int.MinValue)) : 0)) >> 6 << 6) >> 6;
				float num6 = yaw;
				uint num7 = (uint)((ulong)(((num6 == num6) ? ((!(num6 < 2.1474836E+09f)) ? int.MaxValue : ((num6 > -2.1474836E+09f) ? ((int)num6) : int.MinValue)) : 0) * -1240768329L) >> 32);
				float num8 = yaw;
				num = num5 + (int)((uint)((int)num7 + ((num8 == num8) ? ((!(num8 < 2.1474836E+09f)) ? int.MaxValue : ((num8 > -2.1474836E+09f) ? ((int)num8) : int.MinValue)) : 0)) >> 31);
			}
			int num9 = num;
			int num10 = length;
			int num11 = num9;
			int num12 = ~(num10 switch
			{
				0 => 0, 
				-1 => -num11, 
				_ => num11 / num10, 
			} * length);
			int num13;
			if (yaw == float.PositiveInfinity)
			{
				num13 = -23860929;
			}
			else
			{
				float num14 = yaw;
				uint num15 = (uint)((ulong)(((num14 == num14) ? ((!(num14 < 2.1474836E+09f)) ? int.MaxValue : ((num14 > -2.1474836E+09f) ? ((int)num14) : int.MinValue)) : 0) * -1240768329L) >> 32);
				float num16 = yaw;
				int num17 = (int)((uint)((int)num15 + ((num16 == num16) ? ((!(num16 < 2.1474836E+09f)) ? int.MaxValue : ((num16 > -2.1474836E+09f) ? ((int)num16) : int.MinValue)) : 0)) >> 6 << 6) >> 6;
				float num18 = yaw;
				uint num19 = (uint)((ulong)(((num18 == num18) ? ((!(num18 < 2.1474836E+09f)) ? int.MaxValue : ((num18 > -2.1474836E+09f) ? ((int)num18) : int.MinValue)) : 0) * -1240768329L) >> 32);
				float num20 = yaw;
				num13 = num17 + (int)((uint)((int)num19 + ((num20 == num20) ? ((!(num20 < 2.1474836E+09f)) ? int.MaxValue : ((num20 > -2.1474836E+09f) ? ((int)num20) : int.MinValue)) : 0)) >> 31);
			}
			if ((uint)(num12 + num13) <= 2u)
			{
				uint num21 = 8392768u;
				int num22;
				if (yaw == float.PositiveInfinity)
				{
					num22 = -23860929;
				}
				else
				{
					float num23 = yaw;
					uint num24 = (uint)((ulong)(((num23 == num23) ? ((!(num23 < 2.1474836E+09f)) ? int.MaxValue : ((num23 > -2.1474836E+09f) ? ((int)num23) : int.MinValue)) : 0) * -1240768329L) >> 32);
					float num25 = yaw;
					int num26 = (int)((uint)((int)num24 + ((num25 == num25) ? ((!(num25 < 2.1474836E+09f)) ? int.MaxValue : ((num25 > -2.1474836E+09f) ? ((int)num25) : int.MinValue)) : 0)) >> 6 << 6) >> 6;
					float num27 = yaw;
					uint num28 = (uint)((ulong)(((num27 == num27) ? ((!(num27 < 2.1474836E+09f)) ? int.MaxValue : ((num27 > -2.1474836E+09f) ? ((int)num27) : int.MinValue)) : 0) * -1240768329L) >> 32);
					float num29 = yaw;
					num22 = num26 + (int)((uint)((int)num28 + ((num29 == num29) ? ((!(num29 < 2.1474836E+09f)) ? int.MaxValue : ((num29 > -2.1474836E+09f) ? ((int)num29) : int.MinValue)) : 0)) >> 31);
				}
				int num30 = num22;
				int num31 = length;
				int num32 = num30;
				int num33 = ~((((num31 switch
				{
					0 => 0, 
					-1 => -num32, 
					_ => num32 / num31, 
				}) & 0x1FFFFF) * (length & 0x1FFFFF)) & 0x1FFFFF) & 0x1FFFFF;
				int num34;
				if (yaw == float.PositiveInfinity)
				{
					num34 = -23860929;
				}
				else
				{
					float num35 = yaw;
					uint num36 = (uint)((ulong)(((num35 == num35) ? ((!(num35 < 2.1474836E+09f)) ? int.MaxValue : ((num35 > -2.1474836E+09f) ? ((int)num35) : int.MinValue)) : 0) * -1240768329L) >> 32);
					float num37 = yaw;
					int num38 = (int)((uint)((int)num36 + ((num37 == num37) ? ((!(num37 < 2.1474836E+09f)) ? int.MaxValue : ((num37 > -2.1474836E+09f) ? ((int)num37) : int.MinValue)) : 0)) >> 6 << 6) >> 6;
					float num39 = yaw;
					uint num40 = (uint)((ulong)(((num39 == num39) ? ((!(num39 < 2.1474836E+09f)) ? int.MaxValue : ((num39 > -2.1474836E+09f) ? ((int)num39) : int.MinValue)) : 0) * -1240768329L) >> 32);
					float num41 = yaw;
					num34 = num38 + (int)((uint)((int)num40 + ((num41 == num41) ? ((!(num41 < 2.1474836E+09f)) ? int.MaxValue : ((num41 > -2.1474836E+09f) ? ((int)num41) : int.MinValue)) : 0)) >> 31);
				}
				return (MysekaiLayoutType)((num21 >> (((num33 + (num34 & 0x1FFFFF)) & 0x1FFFFF) << 3)) & 0xFF);
			}
			return MysekaiLayoutType.wall_back;
		}

		public MysekaiLayoutType GetNextEditWallType(MysekaiLayoutType currentType)
		{
			if (currentType <= MysekaiLayoutType.wall_back)
			{
				return (MysekaiLayoutType)(((currentType == MysekaiLayoutType.wall_front) ? (-128) : ((currentType != MysekaiLayoutType.wall_back) ? 32 : 64)) & 0xFF);
			}
			return (currentType != MysekaiLayoutType.wall_right) ? MysekaiLayoutType.wall_back : MysekaiLayoutType.wall_front;
		}

		public global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.FieldPosition> GetNPCWalkableFloorPositions()
		{
			return _dataModel.WalkableGridPositionList.Select((GridPosition x) => x.ToFieldPosition());
		}

		[global::System.Runtime.CompilerServices.IteratorStateMachineAttribute(typeof(_003CGetMoveableGridPositions_003Ed__51))]
		private global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.GridPosition> GetMoveableGridPositions(MysekaiLayoutType type)
		{
			_003CGetMoveableGridPositions_003Ed__51 obj = new _003CGetMoveableGridPositions_003Ed__51(-2);
			obj._003C_003E4__this = this;
			obj._003C_003E3__type = type;
			return obj;
		}

		private bool IsMoveableTile(TileData tile, int x, int z)
		{
			TileData tileData = tile;
			if (MysekaiFixtureUtility.IsGateFixture(tileData.FixtureId))
			{
				FixtureController fixture = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetFixture(tileData.UId);
				if (!global::CP.GameObjectUtility.IsNull(fixture))
				{
					if (!fixture.IsInAddUsingGridXZ(new global::UnityEngine.Vector2Int(x, z)))
					{
						return false;
					}
					return true;
				}
				return false;
			}
			return MysekaiFixtureUtility.IsTransparentBlock(tileData.FixtureId);
		}

		[global::System.Runtime.CompilerServices.IteratorStateMachineAttribute(typeof(_003CGetPlacedPositions_003Ed__53))]
		private global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.GridPosition> GetPlacedPositions(MysekaiLayoutType type)
		{
			_003CGetPlacedPositions_003Ed__53 obj = new _003CGetPlacedPositions_003Ed__53(-2);
			obj._003C_003E4__this = this;
			obj._003C_003E3__type = type;
			return obj;
		}

		public global::UnityEngine.Vector3 GetNotPlacedFloorInTargetRange(global::UnityEngine.Vector3 position, global::Sekai.MysekaiSiteType siteType, float minFieldDistance, float maxFieldDistance)
		{
			global::Sekai.ApiData.MasterMysekaiSite masterMysekaiSite = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiSite(siteType);
			int positionX = masterMysekaiSite.positionX;
			int positionY = masterMysekaiSite.positionY;
			int positionZ = masterMysekaiSite.positionZ;
			GridPosition startPosition = new global::UnityEngine.Vector3
			{
				x = position.x - (float)positionX,
				y = position.y - (float)positionY,
				z = position.z - (float)positionZ
			}.ToGridPosition();
			float tILE_SCALE = MysekaiConstants.TILE_SCALE;
			float tILE_SCALE2 = MysekaiConstants.TILE_SCALE;
			int minDistance;
			if ((float)global::System.Math.Ceiling(minFieldDistance / tILE_SCALE) == float.PositiveInfinity)
			{
				minDistance = int.MinValue;
			}
			else
			{
				float num = (float)global::System.Math.Ceiling(minFieldDistance / tILE_SCALE);
				minDistance = ((num == num) ? ((!(num < 2.1474836E+09f)) ? int.MaxValue : ((num > -2.1474836E+09f) ? ((int)num) : int.MinValue)) : 0);
			}
			int maxDistance;
			if ((float)global::System.Math.Ceiling(maxFieldDistance / tILE_SCALE2) == float.PositiveInfinity)
			{
				maxDistance = int.MinValue;
			}
			else
			{
				float num2 = (float)global::System.Math.Ceiling(maxFieldDistance / tILE_SCALE2);
				maxDistance = ((num2 == num2) ? ((!(num2 < 2.1474836E+09f)) ? int.MaxValue : ((num2 > -2.1474836E+09f) ? ((int)num2) : int.MinValue)) : 0);
			}
			(bool, global::UnityEngine.Vector3) tuple = SearchMovableFloorPositionInTargetRange(startPosition, minDistance, maxDistance);
			return tuple.Item1 ? tuple.Item2 : default(global::UnityEngine.Vector3);
		}

		public global::UnityEngine.Vector3 GetRandomNotPlacedFloorPosition(global::UnityEngine.Vector3 position, global::Sekai.MysekaiSiteType siteType, int minMoveDistance, int maxMoveDistance)
		{
			global::Sekai.ApiData.MasterMysekaiSite masterMysekaiSite = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiSite(siteType);
			int positionX = masterMysekaiSite.positionX;
			int positionY = masterMysekaiSite.positionY;
			int positionZ = masterMysekaiSite.positionZ;
			(bool, global::UnityEngine.Vector3) tuple = SearchMovableFloorPositionInTargetRange(new global::UnityEngine.Vector3
			{
				x = position.x - (float)positionX,
				y = position.y - (float)positionY,
				z = position.z - (float)positionZ
			}.ToGridPosition(), minMoveDistance, maxMoveDistance);
			return tuple.Item1 ? tuple.Item2 : position;
		}

		public (bool, global::UnityEngine.Vector3) SearchMovableFloorPositionInTargetRange(GridPosition startPosition, int minDistance, int maxDistance)
		{
			GridPosition[] source = _dataModel.WalkableGridPositionList.Except(GetPlayerAndNPCPosition()).ToArray();
			(bool, global::UnityEngine.Vector3) tuple;
			global::System.Exception ex2;
			int num;
			if (source.Any())
			{
				int minDistanceSquared = minDistance * minDistance;
				int maxDistanceSquared = global::System.Math.Min(maxDistance * maxDistance, int.MaxValue);
				global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.GridPosition> source2 = source.Where((GridPosition pos) =>
				{
					GridPosition gridPosition = pos - startPosition;
					int num2 = minDistanceSquared;
					if (gridPosition.Z * gridPosition.Z + gridPosition.X * gridPosition.X < num2)
					{
						return false;
					}
					int num3 = maxDistanceSquared;
					return gridPosition.Z * gridPosition.Z + gridPosition.X * gridPosition.X <= num3;
				});
				global::Sekai.ApiData.MasterMysekaiSite masterMysekaiSite = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiSite(SiteType);
				int positionX = masterMysekaiSite.positionX;
				int positionY = masterMysekaiSite.positionY;
				int positionZ = masterMysekaiSite.positionZ;
				global::UnityEngine.Vector3 vector = startPosition.ToFieldPosition().ToVector3();
				global::System.Collections.Generic.IEnumerator<global::Sekai.Mysekai.GridPosition> enumerator = source2.OrderBy((GridPosition _) => global::System.Guid.NewGuid()).Take(5).GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						global::UnityEngine.Vector3 vector2 = enumerator.Current.ToFieldPosition().ToVector3();
						if (!global::UnityEngine.AI.NavMesh.SamplePosition(maxDistance: MysekaiConstants.TILE_SCALE, sourcePosition: new global::UnityEngine.Vector3
						{
							x = vector2.x + (float)positionX,
							y = vector2.y + (float)positionY,
							z = vector2.z + (float)positionZ
						}, hit: out var hit, areaMask: -1))
						{
							continue;
						}
						global::UnityEngine.AI.NavMeshPath path = new global::UnityEngine.AI.NavMeshPath();
						global::UnityEngine.AI.NavMeshHit navMeshHit = hit;
						if (!global::UnityEngine.AI.NavMesh.CalculatePath(targetPosition: navMeshHit.position, sourcePosition: new global::UnityEngine.Vector3
						{
							x = vector.x + (float)positionX,
							y = vector.y + (float)positionY,
							z = vector.z + (float)positionZ
						}, areaMask: -1, path: path))
						{
							continue;
						}
						global::UnityEngine.Vector3 position = navMeshHit.position;
						tuple = default;
						tuple = (true, position);
						goto IL_03ef;
					}
				}
				catch (global::System.Exception ex)
				{
					ex2 = ex;
					if (enumerator != null)
					{
						tuple = default;
						num = 0;
						goto IL_0484;
					}
					tuple = default;
					num = 0;
					goto IL_0493;
				}
				if (enumerator != null)
				{
					tuple = default;
					num = 7;
					ex2 = null;
				}
				else
				{
					tuple = default;
					num = 7;
					ex2 = null;
					goto IL_0493;
				}
				IL_0484:
				enumerator.Dispose();
				goto IL_0493;
				IL_03ef:
				if (enumerator != null)
				{
					ex2 = null;
					num = 6;
					goto IL_0484;
				}
				ex2 = null;
				num = 6;
				goto IL_0493;
			}
			IL_052c:
			tuple = default;
			tuple = (false, default);
			return tuple;
			IL_0493:
			if (ex2 == null)
			{
				if (num == 7)
				{
					tuple = default;
					tuple = (false, default);
				}
				else if (num != 6)
				{
					goto IL_052c;
				}
				return tuple;
			}
			throw ex2;
		}

		private static GridPosition[] GetPlayerAndNPCPosition()
		{
			global::System.Collections.Generic.List<global::Sekai.Mysekai.GridPosition> list = new global::System.Collections.Generic.List<global::Sekai.Mysekai.GridPosition>();
			foreach (PlayerAvatarPresenter item in (global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.PlayerAvatarPresenter>)(global::System.Collections.Generic.List<global::Sekai.Mysekai.PlayerAvatarPresenter>)global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.PlayerList)
			{
				GridPosition currentSiteGridPosition = item.GetCurrentSiteGridPosition();
				if (!(currentSiteGridPosition == GridPosition.INVALID_VALUE))
				{
					list.Add(currentSiteGridPosition);
				}
			}
			list.AddRange(global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.NPCList.Select((NPCAvatarPresenter npc) => npc.GetCurrentSiteGridPosition()));
			return list.ToArray();
		}

		public void UpdateWalkableGridPositionList()
		{
			global::System.Collections.Generic.List<global::Sekai.Mysekai.GridPosition> list = GetMoveableGridPositions(MysekaiLayoutType.floor).ToList();
			global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.GridPosition> placedPositions = GetPlacedPositions(MysekaiLayoutType.rug);
			global::System.Collections.Generic.List<global::Sekai.Mysekai.GridPosition> list2 = new global::System.Collections.Generic.List<global::Sekai.Mysekai.GridPosition>();
			global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureController>.Enumerator enumerator = (from fixtureController in global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetAllFixture()
				where fixtureController.LocatedSiteType == SiteType && fixtureController.FixtureType == global::Sekai.MysekaiFixtureType.system
				select fixtureController).ToList().GetEnumerator();
			GridPosition gridPosition = default;
			try
			{
				while (enumerator.MoveNext())
				{
					FixtureController current = enumerator.Current;
					GridPosition gridPosition2 = current.GetGridPosition();
					global::Sekai.MysekaiSystemFixtureType? systemFixtureType = current.SystemFixtureType;
					gridPosition = new GridPosition((systemFixtureType.HasValue && (long)(uint)systemFixtureType.GetValueOrDefault() == 2L) ? 1 : 2, 0, (systemFixtureType.HasValue && (long)(uint)systemFixtureType.GetValueOrDefault() == 2L) ? 1 : 2);
					GridPosition gridPosition3 = current.BoundingBox.Min - gridPosition;
					GridPosition gridPosition4 = current.BoundingBox.Max + gridPosition;
					for (int num = gridPosition3.X; num <= gridPosition4.X; num++)
					{
						for (int num2 = gridPosition3.Z; num2 <= gridPosition4.Z; num2++)
						{
							GridPosition gridPosition5 = default;
							list2.Add(new GridPosition(num, gridPosition2.Y, num2));
						}
					}
				}
			}
			finally
			{
				enumerator.Dispose();
			}
			list.AddRange(placedPositions);
			global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.GridPosition> enumerable = list.Distinct().Except(list2);
			global::System.Collections.Generic.List<global::Sekai.Mysekai.GridPosition> list3 = new global::System.Collections.Generic.List<global::Sekai.Mysekai.GridPosition>();
			foreach (GridPosition item in enumerable)
			{
				global::UnityEngine.Vector3 vector = item.ToFieldPosition().ToVector3();
				MysekaiSiteDataModel dataModel = _dataModel;
				float x = dataModel.SitePosition.x;
				float y = dataModel.SitePosition.y;
				float z = dataModel.SitePosition.z;
				if (global::UnityEngine.AI.NavMesh.SamplePosition(new global::UnityEngine.Vector3
				{
					x = vector.x + x,
					y = vector.y + y,
					z = vector.z + z
				}, out var _, 0.01f, -1))
				{
					list3.Add(item);
				}
			}
			_dataModel.WalkableGridPositionList = list3.ToList();
		}

		public void AddLayoutedPutCostData(int fixtureId, int colorID, string uniqueID)
		{
			LayoutedPutCostData layoutedPutCostData = GetLayoutedPutCostData(fixtureId, colorID);
			if (layoutedPutCostData == null)
			{
				layoutedPutCostData = new LayoutedPutCostData(fixtureId, colorID);
				bool flag = _layoutedPutCostDataList.Add(layoutedPutCostData);
			}
			layoutedPutCostData.AddUniqueID(uniqueID);
		}

		public void RemoveLayoutedPutCostData(int fixtureId, int colorID, string uniqueID)
		{
			GetLayoutedPutCostData(fixtureId, colorID)?.RemoveUniqueID(uniqueID);
		}

		public void RemoveAllLayoutedPutCostData()
		{
			_layoutedPutCostDataList.Clear();
			_layoutedPutCostDataList = null;
		}

		private LayoutedPutCostData GetLayoutedPutCostData(int fixtureId, int colorID)
		{
			foreach (LayoutedPutCostData layoutedPutCostData in _layoutedPutCostDataList)
			{
				if (layoutedPutCostData.LayoutedDataIndex != fixtureId + colorID * 1000000)
				{
					continue;
				}
				return layoutedPutCostData;
			}
			return null;
		}

		public int GetTotalLayoutedCost()
		{
			global::System.Collections.Generic.HashSet<global::Sekai.Mysekai.LayoutedPutCostData>.Enumerator enumerator = _layoutedPutCostDataList.GetEnumerator();
			int num = 0;
			try
			{
				while (enumerator.MoveNext())
				{
					num = enumerator.Current.PutCost + num;
				}
			}
			finally
			{
				enumerator.Dispose();
			}
			MysekaiSiteDataModel dataModel = _dataModel;
			global::Sekai.ApiData.MysekaiFixtureSurfaceAppearanceData surfaceAppearanceWallData = dataModel.SurfaceAppearanceWallData;
			if (surfaceAppearanceWallData != null)
			{
				num = surfaceAppearanceWallData.PutCost + num;
			}
			global::Sekai.ApiData.MysekaiFixtureSurfaceAppearanceData surfaceAppearanceFloorData = dataModel.SurfaceAppearanceFloorData;
			if (surfaceAppearanceFloorData != null)
			{
				num = surfaceAppearanceFloorData.PutCost + num;
			}
			return num;
		}

		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private sealed class _003CGetMoveableGridPositions_003Ed__51 : global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.GridPosition>, global::System.Collections.IEnumerable, global::System.Collections.Generic.IEnumerator<global::Sekai.Mysekai.GridPosition>, global::System.Collections.IEnumerator, global::System.IDisposable
		{
			internal int _003C_003E1__state;

			internal GridPosition _003C_003E2__current;

			internal int _003C_003El__initialThreadId;

			public MysekaiSiteModel _003C_003E4__this;

			internal MysekaiLayoutType type;

			public MysekaiLayoutType _003C_003E3__type;

			internal GridData _003CrugGridData_003E5__2;

			internal global::UnityEngine.Vector3Int _003CtileCount_003E5__3;

			internal int _003Cx_003E5__4;

			internal int _003Cz_003E5__5;

			GridPosition global::System.Collections.Generic.IEnumerator<global::Sekai.Mysekai.GridPosition>.Current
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
			public _003CGetMoveableGridPositions_003Ed__51(int _003C_003E1__state)
			{
				this._003C_003E1__state = _003C_003E1__state;
				_003C_003El__initialThreadId = System.Environment.CurrentManagedThreadId;
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			void global::System.IDisposable.Dispose()
			{
			}

			public bool MoveNext()
			{
				int num = _003C_003E1__state;
				MysekaiSiteModel mysekaiSiteModel = _003C_003E4__this;
				int x;
				int z;
				int num3;
				GridPosition gridPosition;
				if (num != 1)
				{
					if (num == 0)
					{
						_003C_003E1__state = -1;
						_003CrugGridData_003E5__2 = mysekaiSiteModel.GetGridData(type);
						GridData gridData = _003CrugGridData_003E5__2;
						if (gridData != null)
						{
							x = gridData.TileCount.x;
							int y = gridData.TileCount.y;
							global::UnityEngine.Vector3Int tileCount = gridData.TileCount;
							z = gridData.TileCount.z;
							_003CtileCount_003E5__3 = tileCount;
							_003Cx_003E5__4 = 0 - x;
							int num2 = 0 - x;
							gridPosition = default;
							num3 = num2;
							goto IL_0222;
						}
					}
					return false;
				}
				_003C_003E1__state = -1;
				gridPosition = default;
				goto IL_0171;
				IL_0222:
				if (num3 >= x + -1)
				{
					return false;
				}
				int num4 = 0 - z;
				IL_01b3:
				_003Cz_003E5__5 = num4;
				if (num4 >= z + -1)
				{
					x = ((global::UnityEngine.Vector3Int)_003CtileCount_003E5__3).x;
					_003Cx_003E5__4 = num3 + 1;
					num3++;
					goto IL_0222;
				}
				gridPosition = new GridPosition(num3, 0, num4);
				if (_003CrugGridData_003E5__2.TileList.TryGetValue(gridPosition, out var o))
				{
					TileData tile = o;
					if (!tile.IsExists)
					{
						_003C_003E2__current = gridPosition;
						_003C_003E1__state = 1;
						return true;
					}
					if (mysekaiSiteModel.IsMoveableTile(tile, _003Cx_003E5__4, _003Cz_003E5__5))
					{
						_003C_003E2__current = gridPosition;
						_003C_003E1__state = 1;
						return true;
					}
				}
				IL_0171:
				num3 = _003Cx_003E5__4;
				int num5 = _003Cz_003E5__5;
				z = ((global::UnityEngine.Vector3Int)_003CtileCount_003E5__3).z;
				num4 = num5 + 1;
				goto IL_01b3;
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			void global::System.Collections.IEnumerator.Reset()
			{
				throw new global::System.NotSupportedException();
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			global::System.Collections.Generic.IEnumerator<global::Sekai.Mysekai.GridPosition> global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.GridPosition>.GetEnumerator()
			{
				_003CGetMoveableGridPositions_003Ed__51 obj;
				if (_003C_003E1__state == -2)
				{
					if (_003C_003El__initialThreadId != System.Environment.CurrentManagedThreadId)
					{
						obj = new _003CGetMoveableGridPositions_003Ed__51(0)
						{
							_003C_003E4__this = _003C_003E4__this
						};
					}
					else
					{
						_003C_003E1__state = 0;
						obj = this;
					}
				}
				else
				{
					obj = new _003CGetMoveableGridPositions_003Ed__51(0)
					{
						_003C_003E4__this = _003C_003E4__this
					};
				}
				obj.type = _003C_003E3__type;
				return obj;
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			global::System.Collections.IEnumerator global::System.Collections.IEnumerable.GetEnumerator()
			{
				return ((global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.GridPosition>)this).GetEnumerator();
			}
		}

		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private sealed class _003CGetPlacedPositions_003Ed__53 : global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.GridPosition>, global::System.Collections.IEnumerable, global::System.Collections.Generic.IEnumerator<global::Sekai.Mysekai.GridPosition>, global::System.Collections.IEnumerator, global::System.IDisposable
		{
			internal int _003C_003E1__state;

			internal GridPosition _003C_003E2__current;

			internal int _003C_003El__initialThreadId;

			public MysekaiSiteModel _003C_003E4__this;

			internal MysekaiLayoutType type;

			public MysekaiLayoutType _003C_003E3__type;

			internal GridData _003CrugGridData_003E5__2;

			internal global::UnityEngine.Vector3Int _003CtileCount_003E5__3;

			internal int _003Cx_003E5__4;

			internal int _003Cz_003E5__5;

			GridPosition global::System.Collections.Generic.IEnumerator<global::Sekai.Mysekai.GridPosition>.Current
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
			public _003CGetPlacedPositions_003Ed__53(int _003C_003E1__state)
			{
				this._003C_003E1__state = _003C_003E1__state;
				_003C_003El__initialThreadId = System.Environment.CurrentManagedThreadId;
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			void global::System.IDisposable.Dispose()
			{
			}

			public bool MoveNext()
			{
				int num = _003C_003E1__state;
				int x;
				int z;
				int num3;
				GridPosition gridPosition;
				if (num != 1)
				{
					if (num == 0)
					{
						MysekaiSiteModel mysekaiSiteModel = _003C_003E4__this;
						_003C_003E1__state = -1;
						_003CrugGridData_003E5__2 = mysekaiSiteModel.GetGridData(type);
						GridData gridData = _003CrugGridData_003E5__2;
						if (gridData != null)
						{
							x = gridData.TileCount.x;
							int y = gridData.TileCount.y;
							global::UnityEngine.Vector3Int tileCount = gridData.TileCount;
							z = gridData.TileCount.z;
							_003CtileCount_003E5__3 = tileCount;
							_003Cx_003E5__4 = 0 - x;
							int num2 = 0 - x;
							gridPosition = default;
							num3 = num2;
							goto IL_0222;
						}
					}
					return false;
				}
				_003C_003E1__state = -1;
				gridPosition = default;
				goto IL_0171;
				IL_0222:
				if (num3 >= x + -1)
				{
					return false;
				}
				int num4 = 0 - z;
				IL_01b3:
				_003Cz_003E5__5 = num4;
				if (num4 >= z + -1)
				{
					x = ((global::UnityEngine.Vector3Int)_003CtileCount_003E5__3).x;
					_003Cx_003E5__4 = num3 + 1;
					num3++;
					goto IL_0222;
				}
				gridPosition = new GridPosition(num3, 0, num4);
				if (!(!_003CrugGridData_003E5__2.TileList.TryGetValue(gridPosition, out var o) || !((TileData)o).IsExists))
				{
					_003C_003E2__current = gridPosition;
					_003C_003E1__state = 1;
					return true;
				}
				IL_0171:
				num3 = _003Cx_003E5__4;
				int num5 = _003Cz_003E5__5;
				z = ((global::UnityEngine.Vector3Int)_003CtileCount_003E5__3).z;
				num4 = num5 + 1;
				goto IL_01b3;
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			void global::System.Collections.IEnumerator.Reset()
			{
				throw new global::System.NotSupportedException();
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			global::System.Collections.Generic.IEnumerator<global::Sekai.Mysekai.GridPosition> global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.GridPosition>.GetEnumerator()
			{
				_003CGetPlacedPositions_003Ed__53 obj;
				if (_003C_003E1__state == -2)
				{
					if (_003C_003El__initialThreadId != System.Environment.CurrentManagedThreadId)
					{
						obj = new _003CGetPlacedPositions_003Ed__53(0)
						{
							_003C_003E4__this = _003C_003E4__this
						};
					}
					else
					{
						_003C_003E1__state = 0;
						obj = this;
					}
				}
				else
				{
					obj = new _003CGetPlacedPositions_003Ed__53(0)
					{
						_003C_003E4__this = _003C_003E4__this
					};
				}
				obj.type = _003C_003E3__type;
				return obj;
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			global::System.Collections.IEnumerator global::System.Collections.IEnumerable.GetEnumerator()
			{
				return ((global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.GridPosition>)this).GetEnumerator();
			}
		}
	}
}
