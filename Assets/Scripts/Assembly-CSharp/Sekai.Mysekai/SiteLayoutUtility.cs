using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.ApiData;
using Sekai.Extensions;
using Sekai.Mysekai.HUD;
using Sekai.Mysekai.Multi;
using Sekai.Mysekai.Site;
using UnityEngine;

namespace Sekai.Mysekai
{
	public static class SiteLayoutUtility
	{
		[StructLayout((LayoutKind)3)]
		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		internal struct _003C_003Ec__DisplayClass62_0
		{
			public global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureController> stackedFixtures;
		}

		public static float ROTATE_CAMERA_DURATION = 0.5f;

		public static global::Sekai.Mysekai.HUD.GridType GetGridType(MysekaiLayoutType layoutType)
		{
			if ((byte)((byte)((uint)layoutType >> (1 & 7)) & (byte)1) << 1 == 0)
			{
				if ((byte)((byte)((uint)layoutType >> (4 & 7)) & (byte)1) << 4 == 0)
				{
					if ((byte)((byte)((uint)layoutType >> (5 & 7)) & (byte)1) << 5 == 0)
					{
						if ((byte)((uint)layoutType >> (7 & 7)) << 7 == 0)
						{
							if ((byte)((byte)((uint)layoutType >> (6 & 7)) & (byte)1) << 6 == 0)
							{
								global::CP.LogUtility.LogError($"不正なlayoutTypeを指定してグリッドのタイプを取得しようとしました : {layoutType}");
								return global::Sekai.Mysekai.HUD.GridType.None;
							}
							return global::Sekai.Mysekai.HUD.GridType.Right;
						}
						return global::Sekai.Mysekai.HUD.GridType.Left;
					}
					return global::Sekai.Mysekai.HUD.GridType.Back;
				}
				return global::Sekai.Mysekai.HUD.GridType.Front;
			}
			return global::Sekai.Mysekai.HUD.GridType.Floor;
		}

		public static GridData GetGridData(int siteId, MysekaiLayoutType layoutType)
		{
			GridData[] gridDataAll = global::Sekai.Mysekai.Site.SiteManager.Instance.GetGridDataAll(siteId);
			if (gridDataAll.IsNullOrEmpty())
			{
				return null;
			}
			return gridDataAll.FirstOrDefault((GridData data) => data.LayoutType == layoutType);
		}

		public static bool CanPutFloor(MysekaiLayoutType layoutType, FixtureController fixture, SiteLayoutEditor editor)
		{
			if (MysekaiFixtureUtility.IsPlant(fixture.FixtureId))
			{
				return CanPutFloorCasePlant(fixture, editor);
			}
			if (!MysekaiFixtureUtility.IsRug(fixture.FixtureId))
			{
				if (CanPutFloorGridSize(layoutType, fixture, editor))
				{
					if (!CanPutFloorAddUsingBoundList(layoutType, fixture, editor))
					{
						return false;
					}
					global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureController> stackedFixtures = GetStackedFixtures(fixture);
					if (stackedFixtures.IsNullOrEmpty())
					{
						return true;
					}
					global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureController>.Enumerator enumerator = stackedFixtures.GetEnumerator();
					int num;
					while (true)
					{
						bool flag;
						try
						{
							if (enumerator.MoveNext())
							{
								flag = CanPutStackedFixture(layoutType, enumerator.Current, editor, stackedFixtures);
								goto IL_01be;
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
						num = 10;
						IL_01f1:
						enumerator.Dispose();
						break;
						IL_01be:
						if (flag)
						{
							continue;
						}
						num = 9;
						goto IL_01f1;
					}
					return num != 9;
				}
				return false;
			}
			return CanPutFloorCaseRug(fixture, editor);
		}

		private static bool CanPutFloorGridSize(MysekaiLayoutType layoutType, FixtureController fixture, SiteLayoutEditor editor)
		{
			GridBound boundingBox = fixture.BoundingBox;
			global::UnityEngine.Vector3Int currentGridSize = fixture.CurrentGridSize;
			global::System.Collections.Generic.IList<global::Sekai.Mysekai.GridBound> unavailableZone = GetUnavailableZone(editor.Model.SiteId, layoutType, MysekaiUtility.GetMysekaiRank());
			if (currentGridSize.x >= 1)
			{
				int num = 0;
				while (true)
				{
					if (currentGridSize.z >= 1)
					{
						int num2 = 0;
						while (true)
						{
							GridPosition gridPosition = default;
							gridPosition = new GridPosition(num, 0, num2);
							GridPosition target = boundingBox.Min + gridPosition;
							global::System.Collections.Generic.IEnumerator<global::Sekai.Mysekai.GridBound> enumerator;
							global::System.Exception ex2;
							int num3;
							if (CanPutFloor(layoutType, fixture, editor, target))
							{
								if (target.Y >= 1 && !CanPutOnBaseFixture(layoutType, fixture, target, editor))
								{
									return false;
								}
								if (unavailableZone.IsNullOrEmpty())
								{
									goto IL_0353;
								}
								enumerator = unavailableZone.GetEnumerator();
								try
								{
									while (enumerator.MoveNext())
									{
										if (enumerator.Current.IntersectsXZ(new global::UnityEngine.Vector2Int(target.X, target.Z)))
										{
											goto IL_027b;
										}
									}
								}
								catch (global::System.Exception ex)
								{
									ex2 = ex;
									if (enumerator != null)
									{
										num3 = 0;
										goto IL_02ec;
									}
									num3 = 0;
									goto IL_02fb;
								}
								if (enumerator != null)
								{
									ex2 = null;
									num3 = 8;
									goto IL_02ec;
								}
								ex2 = null;
								num3 = 8;
								goto IL_02fb;
							}
							return false;
							IL_0353:
							if (num2 + 1 == currentGridSize.z)
							{
								break;
							}
							num2++;
							continue;
							IL_02fb:
							if (ex2 == null)
							{
								if ((num3 | 8) == 8)
								{
									goto IL_0353;
								}
								return false;
							}
							throw ex2;
							IL_027b:
							if (enumerator != null)
							{
								ex2 = null;
								num3 = 11;
							}
							else
							{
								ex2 = null;
								num3 = 11;
								goto IL_02fb;
							}
							IL_02ec:
							enumerator.Dispose();
							goto IL_02fb;
						}
					}
					if (num + 1 == currentGridSize.x)
					{
						break;
					}
					num++;
				}
				return true;
			}
			return true;
		}

		private static bool CanPutFloorAddUsingBoundList(MysekaiLayoutType layoutType, FixtureController fixture, SiteLayoutEditor editor)
		{
			global::System.Collections.Generic.List<global::Sekai.Mysekai.GridBound> addUsingGridBoundList = fixture.GetAddUsingGridBoundList();
			GridPosition min = fixture.LayoutData.Min;
			MysekaiSiteModel model = editor.Model;
			GridPosition gridPosition = default;
			TileData tileData = model.GetTileData(layoutType, new GridPosition(min.X, 0, min.Z));
			MysekaiUniqueID mysekaiUniqueID = ((!tileData.IsNotNull) ? null : tileData.UId);
			bool flag = fixture.UId != mysekaiUniqueID;
			if (MysekaiFixtureUtility.IsPutTarget(fixture.FixtureId) && tileData.FixtureId != -1)
			{
				bool flag2 = MysekaiFixtureUtility.IsPutBase(tileData.FixtureId);
			}
			if (addUsingGridBoundList == null)
			{
				return true;
			}
			global::System.Collections.Generic.List<global::Sekai.Mysekai.GridBound>.Enumerator enumerator = addUsingGridBoundList.GetEnumerator();
			GridPosition target = default;
			int num5;
			while (true)
			{
				IL_01a1:
				try
				{
					if (enumerator.MoveNext())
					{
						int num = 0;
						while (true)
						{
							IL_01d5:
							sbyte num2 = ((enumerator.Current.Max.Z <= enumerator.Current.Min.Z) ? enumerator.Current.Max.Z : enumerator.Current.Min.Z);
							int num3 = ((enumerator.Current.Max.Z - enumerator.Current.Min.Z == 0) ? 1 : (((enumerator.Current.Max.Z - enumerator.Current.Min.Z < 0) ? (-(enumerator.Current.Max.Z - enumerator.Current.Min.Z)) : (enumerator.Current.Max.Z - enumerator.Current.Min.Z)) + 1));
							int num4 = num2;
							while (true)
							{
								target = new GridPosition(num + ((enumerator.Current.Max.X <= enumerator.Current.Min.X) ? enumerator.Current.Max.X : enumerator.Current.Min.X), 0, num4);
								if (!CanPutFloor(layoutType, fixture, editor, target))
								{
									break;
								}
								if (num3 != 1)
								{
									num4++;
									num3 += -1;
									continue;
								}
								if (num + 1 == ((enumerator.Current.Max.X - enumerator.Current.Min.X == 0) ? 1 : (((enumerator.Current.Max.X - enumerator.Current.Min.X < 0) ? (-(enumerator.Current.Max.X - enumerator.Current.Min.X)) : (enumerator.Current.Max.X - enumerator.Current.Min.X)) + 1)))
								{
									goto IL_01a1;
								}
								num++;
								goto IL_01d5;
							}
							break;
						}
						num5 = 15;
						goto IL_0669;
					}
				}
				catch (global::System.Exception ex)
				{
					enumerator.Dispose();
					if (ex == null)
					{
						num5 = 0;
						break;
					}
					throw;
				}
				num5 = 7;
				IL_0669:
				enumerator.Dispose();
				break;
			}
			return num5 != 15;
		}

		private static bool CanPutStackedFixture(MysekaiLayoutType layoutType, FixtureController fixture, SiteLayoutEditor editor, global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureController> ignoreList)
		{
			GridBound boundingBox = fixture.BoundingBox;
			global::UnityEngine.Vector3Int currentGridSize = fixture.CurrentGridSize;
			if (!editor.Model.GetTileData(layoutType, fixture.BoundingBox.Max).IsNull)
			{
				if (currentGridSize.x >= 1)
				{
					int num = 0;
					while (true)
					{
						if (currentGridSize.z >= 1)
						{
							int num2 = 0;
							while (true)
							{
								GridPosition gridPosition = default;
								gridPosition = new GridPosition(num, 0, num2);
								GridPosition gridPosition2 = boundingBox.Min + gridPosition;
								TileData tileData = editor.Model.GetTileData(layoutType, gridPosition2);
								if (tileData.IsNull)
								{
									return false;
								}
								if (IsExistsObj(tileData, fixture) && !IsIgnoreTarget(ignoreList, tileData.UId))
								{
									return false;
								}
								if (currentGridSize.z == num2 + 1)
								{
									break;
								}
								num2++;
							}
						}
						if (num + 1 == currentGridSize.x)
						{
							break;
						}
						num++;
					}
					return true;
				}
				return true;
			}
			return false;
		}

		private static bool IsIgnoreTarget(global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureController> ignoreList, MysekaiUniqueID targetUid)
		{
			bool flag;
			int num;
			using (global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureController>.Enumerator enumerator = ignoreList.GetEnumerator())
			{
				while (true)
				{
					flag = enumerator.MoveNext();
					if (!flag)
					{
						num = 5;
						break;
					}
					if (!(enumerator.Current.UId == targetUid))
					{
						continue;
					}
					num = 4;
					break;
				}
			}
			return flag && num == 4;
		}

		private static bool CanPutFloor(MysekaiLayoutType layoutType, FixtureController fixture, SiteLayoutEditor editor, GridPosition target)
		{
			TileData tileData = editor.Model.GetTileData(layoutType, target);
			if (!tileData.IsNull)
			{
				if (IsExistsObj(tileData, fixture))
				{
					return false;
				}
				return !IsExistsJointObject(tileData, fixture);
			}
			return false;
		}

		private static bool CanPutOnBaseFixture(MysekaiLayoutType layoutType, FixtureController fixture, GridPosition target, SiteLayoutEditor editor)
		{
			if (ValidateBasicPlacementConditions(fixture, target, layoutType, editor))
			{
				GridPosition gridPosition = default;
				GridPosition gridPosition2 = target - new GridPosition(0, 1, 0);
				TileData tileData = editor.Model.GetTileData(layoutType, gridPosition2);
				FixtureController fixtureController = (tileData.IsNotNull ? global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetFixture(tileData.UId) : null);
				if (fixtureController == null)
				{
					fixtureController = null;
				}
				return ValidateStackingAndSpace(fixture, target, layoutType, editor, fixtureController);
			}
			return false;
		}

		private static bool ValidateBasicPlacementConditions(FixtureController fixture, GridPosition target, MysekaiLayoutType layoutType, SiteLayoutEditor editor)
		{
			if (MysekaiFixtureUtility.IsPutTarget(fixture.FixtureId))
			{
				GridPosition gridPosition = default;
				GridPosition gridPosition2 = target - new GridPosition(0, 1, 0);
				return IsExistsObj(editor.Model.GetTileData(layoutType, gridPosition2), fixture);
			}
			return false;
		}

		private static FixtureController CreateDebugDummyFixtureIfNeeded(TileData underTileData, out bool isDummy)
		{
			isDummy = false;
			return null;
		}

		private static bool ValidateStackingAndSpace(FixtureController fixture, GridPosition target, MysekaiLayoutType layoutType, SiteLayoutEditor editor, FixtureController baseFixture)
		{
			if (CanStack(target, baseFixture))
			{
				global::UnityEngine.Vector3Int currentGridSize = fixture.CurrentGridSize;
				GridPosition gridPosition = default;
				GridPosition gridPosition2 = target + new GridPosition(0, currentGridSize.y + -1, 0);
				return editor.Model.GetTileData(layoutType, gridPosition2).IsNotNull;
			}
			return false;
		}

		private static FixtureController GetUnderFixture(MysekaiLayoutType layoutType, GridPosition target, SiteLayoutEditor editor)
		{
			GridPosition gridPosition = default;
			GridPosition gridPosition2 = target - new GridPosition(0, 1, 0);
			TileData tileData = editor.Model.GetTileData(layoutType, gridPosition2);
			if (tileData.IsNotNull)
			{
				return global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetFixture(tileData.UId);
			}
			return null;
		}

		private static bool CanPutFloorCasePlant(FixtureController fixture, SiteLayoutEditor editor)
		{
			global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiLayoutType> list = new global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiLayoutType>();
			list.Add(MysekaiLayoutType.floor);
			list.Add(MysekaiLayoutType.rug);
			int num;
			using (global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiLayoutType>.Enumerator enumerator = list.GetEnumerator())
			{
				while (true)
				{
					if (!enumerator.MoveNext())
					{
						num = 6;
						break;
					}
					MysekaiLayoutType current = enumerator.Current;
					if (!CanPutFloorGridSize(current, fixture, editor))
					{
						num = 5;
						break;
					}
					if (CanPutFloorAddUsingBoundList(current, fixture, editor))
					{
						continue;
					}
					num = 5;
					break;
				}
			}
			return num != 5;
		}

		private static bool CanPutFloorCaseRug(FixtureController fixture, SiteLayoutEditor editor)
		{
			global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiLayoutType> list = new global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiLayoutType>();
			list.Add(MysekaiLayoutType.floor);
			list.Add(MysekaiLayoutType.rug);
			GridBound boundingBox = fixture.BoundingBox;
			global::UnityEngine.Vector3Int currentGridSize = fixture.CurrentGridSize;
			bool flag;
			if (currentGridSize.x >= 1)
			{
				int num = 0;
				flag = true;
				while (true)
				{
					if (!(currentGridSize.z < 1))
					{
						int num2 = 0;
						while (true)
						{
							foreach (MysekaiLayoutType item in list)
							{
								GridPosition gridPosition = default;
								gridPosition = new GridPosition(num, 0, num2);
								GridPosition gridPosition2 = boundingBox.Min + gridPosition;
								TileData tileData = editor.Model.GetTileData(item, gridPosition2);
								if (!tileData.IsNull && (!IsExistsObj(tileData, fixture) || (!MysekaiFixtureUtility.IsRug(tileData.FixtureId) && !MysekaiFixtureUtility.IsPlant(tileData.FixtureId))))
								{
									continue;
								}
								goto end_IL_00a8;
							}
							if (num2 + 1 == currentGridSize.z)
							{
								goto IL_0265;
							}
							num2++;
							continue;
							end_IL_00a8:
							break;
						}
						break;
					}
					IL_0265:
					if (num + 1 != currentGridSize.x)
					{
						int num3 = num + 1;
						flag = num + 1 < currentGridSize.x;
						num = num3;
						continue;
					}
					flag = num + 1 < currentGridSize.x;
					break;
				}
			}
			else
			{
				flag = false;
			}
			return !flag;
		}

		public static GridBound GetGridBound(int siteId)
		{
			int mysekaiRank = MysekaiUtility.GetMysekaiRank();
			global::UnityEngine.Vector3Int siteGridCount = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiSiteLayout(siteId, MysekaiLayoutType.floor, mysekaiRank).SiteGridCount;
			GridBound gridBound = default;
			return new GridBound(siteGridCount);
		}

		public static bool CanSaveJointObject(MysekaiLayoutType layoutType, FixtureController fixture, SiteLayoutEditor editor)
		{
			if (fixture == null)
			{
				return false;
			}
			if (editor == null)
			{
				return false;
			}
			TileData tileData = editor.Model.GetTileData(layoutType, fixture.Center);
			if (tileData.IsNullOrEmpty)
			{
				return false;
			}
			return !(tileData.UId != fixture.UId);
		}

		public static bool CanPutWall(MysekaiLayoutType layoutType, FixtureController fixture, SiteLayoutEditor editor)
		{
			FixtureLayoutData fixtureLayoutData = new FixtureLayoutData(FieldUtility.ConvertPositionToWallPosition(layoutType, fixture.Center), fixture.GridSizeOrigin, Direction.Front, layoutType);
			fixtureLayoutData.ConvertToWallLayout();
			GridPosition min = fixtureLayoutData.Min;
			GridPosition min2 = fixtureLayoutData.Min;
			sbyte y = fixtureLayoutData.Center.Y;
			sbyte z = fixtureLayoutData.Center.Z;
			GridPosition gridPosition = default;
			gridPosition = new GridPosition(min.X, y, min2.Z);
			global::UnityEngine.Vector3Int gridSizeOrigin = fixture.GridSizeOrigin;
			global::System.Collections.Generic.IList<global::Sekai.Mysekai.GridBound> unavailableZone = GetUnavailableZone(editor.Model.SiteId, layoutType, MysekaiUtility.GetMysekaiRank());
			if (gridSizeOrigin.x >= 1)
			{
				int num = 0;
				while (true)
				{
					if (gridSizeOrigin.z >= 1)
					{
						int num2 = 0;
						while (true)
						{
							if (gridSizeOrigin.y >= 1)
							{
								int num3 = 0;
								while (true)
								{
									GridPosition gridPosition2 = default;
									GridPosition gridPosition3 = gridPosition + new GridPosition(num, num3, num2);
									TileData tileData = editor.Model.GetTileData(layoutType, gridPosition3);
									if (tileData.IsNull)
									{
										return false;
									}
									if (IsExistsObj(tileData, fixture))
									{
										return false;
									}
									global::System.Exception ex2;
									int num4;
									if (!unavailableZone.IsNullOrEmpty())
									{
										global::System.Collections.Generic.IEnumerator<global::Sekai.Mysekai.GridBound> enumerator = unavailableZone.GetEnumerator();
										try
										{
											while (enumerator.MoveNext())
											{
												if (enumerator.Current.IntersectsXY(new global::UnityEngine.Vector2Int(gridPosition3.X, gridPosition3.Y)))
												{
													goto IL_034a;
												}
											}
										}
										catch (global::System.Exception ex)
										{
											ex2 = ex;
											if (enumerator != null)
											{
												num4 = 0;
												enumerator.Dispose();
												goto IL_03ca;
											}
											num4 = 0;
											goto IL_03ca;
										}
										if (enumerator != null)
										{
											ex2 = null;
											num4 = 10;
											enumerator.Dispose();
											goto IL_03ca;
										}
										ex2 = null;
										num4 = 10;
										goto IL_03ca;
										IL_034a:
										if (enumerator != null)
										{
											ex2 = null;
											num4 = 13;
											enumerator.Dispose();
											goto IL_03ca;
										}
										ex2 = null;
										num4 = 13;
										goto IL_03ca;
									}
									IL_040d:
									if (num3 + 1 == gridSizeOrigin.y)
									{
										break;
									}
									num3++;
									continue;
									IL_03ca:
									if (ex2 == null)
									{
										if (num4 != 10)
										{
											return false;
										}
										goto IL_040d;
									}
									throw ex2;
								}
							}
							if (num2 + 1 == gridSizeOrigin.z)
							{
								break;
							}
							num2++;
						}
					}
					if (num + 1 == gridSizeOrigin.x)
					{
						break;
					}
					num++;
				}
				return true;
			}
			return true;
		}

		private static bool CanStack(GridPosition grid, FixtureController baseFixture)
		{
			if (baseFixture != null)
			{
				if (!MysekaiFixtureUtility.IsPutBase(baseFixture.FixtureId))
				{
					return false;
				}
				global::System.Collections.Generic.List<global::Sekai.Mysekai.StackEnableData> stackEnableData = baseFixture.StackEnableData;
				if (stackEnableData.IsNullOrEmpty())
				{
					return false;
				}
				global::System.Collections.Generic.List<global::Sekai.Mysekai.StackEnableData>.Enumerator enumerator = stackEnableData.GetEnumerator();
				bool flag2;
				int num;
				while (true)
				{
					bool flag;
					try
					{
						flag = enumerator.MoveNext();
					}
					catch (global::System.Exception ex)
					{
						enumerator.Dispose();
						if (ex == null)
						{
							flag2 = false;
							num = 0;
							break;
						}
						throw;
					}
					if (flag)
					{
						if ((byte)enumerator.Current.TilePosition.X != (byte)grid.X || (byte)enumerator.Current.TilePosition.Z != (byte)grid.Z)
						{
							continue;
						}
						bool flag3 = enumerator.Current.IsEnable;
						num = 7;
						flag2 = flag3;
					}
					else
					{
						flag2 = false;
						num = 8;
					}
					enumerator.Dispose();
					break;
				}
				return flag2 && num == 7;
			}
			return false;
		}

		public static bool HasStackedFixtureCrossingMultipleBaseFixtures(FixtureController baseFixture, MysekaiLayoutType layoutType, MysekaiSiteModel model)
		{
			if (baseFixture == null)
			{
				return false;
			}
			if (model == null)
			{
				return false;
			}
			if (MysekaiFixtureUtility.IsPutBase(baseFixture.FixtureId))
			{
				global::System.Collections.Generic.HashSet<global::Sekai.Mysekai.MysekaiUniqueID> hashSet = baseFixture.GetStackFixtureUidList();
				if (hashSet == null)
				{
					hashSet = new global::System.Collections.Generic.HashSet<global::Sekai.Mysekai.MysekaiUniqueID>();
				}
				GridBound boundingBox = baseFixture.BoundingBox;
				global::UnityEngine.Vector3Int currentGridSize = baseFixture.CurrentGridSize;
				foreach (MysekaiUniqueID item in hashSet)
				{
					FixtureController fixture = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetFixture(item);
					if (global::CP.GameObjectUtility.IsNull(fixture) || !IsStackedFixtureOutsideOfBase(fixture, boundingBox.Min, currentGridSize))
					{
						continue;
					}
					return true;
				}
				if (currentGridSize.x < 1)
				{
					return false;
				}
				GridPosition gridPosition = default;
				int num = 0;
				while (true)
				{
					if (currentGridSize.z >= 1)
					{
						sbyte num2 = boundingBox.Min.Z;
						int num3 = currentGridSize.z;
						int num4 = num2;
						while (true)
						{
							gridPosition = new GridPosition(num + boundingBox.Min.X, currentGridSize.y + boundingBox.Min.Y, num4);
							TileData tileData = model.GetTileData(layoutType, gridPosition);
							if (!tileData.IsNull && tileData.IsExists && !hashSet.Contains(tileData.UId))
							{
								return true;
							}
							if (num3 == 1)
							{
								break;
							}
							num4++;
							num3 += -1;
						}
					}
					if (num + 1 == currentGridSize.x)
					{
						break;
					}
					num++;
				}
				return false;
			}
			return false;
		}

		private static bool IsStackedFixtureOutsideOfBase(FixtureController stackedFixture, GridPosition baseMin, global::UnityEngine.Vector3Int baseSize)
		{
			GridBound boundingBox = stackedFixture.BoundingBox;
			global::UnityEngine.Vector3Int currentGridSize = stackedFixture.CurrentGridSize;
			if (boundingBox.Min.X >= baseMin.X && currentGridSize.x + boundingBox.Min.X <= baseSize.x + baseMin.X)
			{
				return (boundingBox.Min.Z < baseMin.Z) | (currentGridSize.z + boundingBox.Min.Z > baseSize.z + baseMin.Z);
			}
			return true;
		}

		public static bool IsExistsObj(TileData tileData, FixtureController target)
		{
			TileData tileData2 = tileData;
			if (!tileData2.IsNull)
			{
				if (!tileData2.IsExists)
				{
					return false;
				}
				if (global::CP.GameObjectUtility.IsNull(target))
				{
					return true;
				}
				return target.UId != tileData2.UId;
			}
			return false;
		}

		private static bool IsExistsJointObject(TileData tileData, FixtureController fixture)
		{
			if (!MysekaiFixtureUtility.IsJoint(fixture.FixtureId))
			{
				TileData tileData2 = tileData;
				if (tileData2.IsNull)
				{
					return false;
				}
				return tileData2.IsJointExists;
			}
			return false;
		}

		public static bool IsNearWall(int siteId, GridPosition position, MysekaiLayoutType targetType)
		{
			GridData gridData = GetGridData(siteId, MysekaiLayoutType.floor);
			if (gridData == null)
			{
				return false;
			}
			global::UnityEngine.Vector3Int tileCount = gridData.GridBound.TileCount;
			GridPosition min = gridData.GridBound.Min;
			GridPosition max = gridData.GridBound.Max;
			GridPosition gridPosition = default;
			gridPosition = new GridPosition(tileCount);
			GridPosition gridPosition2 = min + gridPosition;
			if (targetType <= MysekaiLayoutType.wall_back)
			{
				if (targetType == MysekaiLayoutType.wall_front)
				{
					return (byte)position.Z == (byte)min.Z;
				}
				if (targetType == MysekaiLayoutType.wall_back)
				{
					return gridPosition2.Z + -1 == position.Z;
				}
			}
			else
			{
				if (targetType == MysekaiLayoutType.wall_right)
				{
					return gridPosition2.X + -1 == position.X;
				}
				if (targetType == MysekaiLayoutType.wall_left)
				{
					return (byte)position.X == (byte)min.X;
				}
			}
			return false;
		}

		public static Direction GetDirectionFromLayerType(MysekaiLayoutType layoutType)
		{
			if (layoutType <= MysekaiLayoutType.wall_back)
			{
				return (Direction)((byte)(((layoutType == MysekaiLayoutType.wall_front) ? 1 : 0) & 1) << (1 & 7));
			}
			return (Direction)(((layoutType == MysekaiLayoutType.wall_right) ? 1 : ((layoutType == MysekaiLayoutType.wall_left) ? 3 : 0)) & 0xFF);
		}

		public static global::Sekai.ApiData.UserMysekaiSiteHousingLayout GetUserMysekaiSiteHousingLayout(int mysekaiSiteId)
		{
			if (MysekaiMultiplayController.IsVisiting())
			{
				if (global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiMultiplayController>.Instance.UserMysekaiSiteHousingLayouts == null)
				{
					return global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetUserMysekaiSiteHousingLayouts(mysekaiSiteId);
				}
				return global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiMultiplayController>.Instance.UserMysekaiSiteHousingLayouts.FirstOrDefault((global::Sekai.ApiData.UserMysekaiSiteHousingLayout layout) => layout.mysekaiSiteId == mysekaiSiteId);
			}
			return global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetUserMysekaiSiteHousingLayouts(mysekaiSiteId);
		}

		public static MysekaiLayoutType GetReverseWallLayerType(MysekaiLayoutType layoutType)
		{
			if (layoutType <= MysekaiLayoutType.wall_back)
			{
				return (layoutType != MysekaiLayoutType.wall_front) ? MysekaiLayoutType.wall_front : MysekaiLayoutType.wall_back;
			}
			return (MysekaiLayoutType)(((layoutType == MysekaiLayoutType.wall_right) ? (-128) : ((layoutType != MysekaiLayoutType.wall_left) ? 16 : 64)) & 0xFF);
		}

		public static void UpdateConnectFence(int siteId)
		{
			UpdateConnectFence(GetGridData(siteId, MysekaiLayoutType.floor));
		}

		public static void UpdateConnectFence(GridData gridData)
		{
			if (gridData == null)
			{
				return;
			}
			int x = gridData.GridBound.TileCount.x;
			int z = gridData.GridBound.TileCount.z;
			GridPosition min = gridData.GridBound.Min;
			global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureController> list = new global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureController>();
			foreach (FixtureController item in global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetAllFixture())
			{
				if (item.FixtureHandleType == global::Sekai.MysekaiFixtureHandleType.fence)
				{
					list.Add(item);
				}
			}
			if (x >= 1)
			{
				GridPosition gridPosition = default;
				int num = 0;
				while (true)
				{
					if (z >= 1)
					{
						sbyte num2 = min.Z;
						int num3 = z;
						int num4 = num2;
						while (true)
						{
							TileData tileData = gridData.GetTileData(new GridPosition(num + min.X, 0, num4));
							if (!tileData.IsNullOrEmpty && MysekaiFixtureUtility.IsFence(tileData.FixtureId))
							{
								FixtureController fixture = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetFixture(tileData.UId);
								if (fixture != null)
								{
									ConnectFence(fixture, gridData, list);
								}
							}
							if (num3 == 1)
							{
								break;
							}
							num4++;
							num3 += -1;
						}
					}
					if (num + 1 == x)
					{
						break;
					}
					num++;
				}
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiFenceDrawManager>.Instance.RefreshFenceMatrix(list);
			}
			else
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiFenceDrawManager>.Instance.RefreshFenceMatrix(list);
			}
		}

		public static void UpdateConnectFence(GridData gridData, global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureController> fixtures)
		{
			if (gridData == null)
			{
				return;
			}
			foreach (FixtureController fixture in fixtures)
			{
				ConnectFence(fixture, gridData, fixtures);
			}
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiFenceDrawManager>.Instance.RefreshFenceMatrix(fixtures);
		}

		private static void ConnectFence(FixtureController targetFixture, GridData gridData, global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureController> targets)
		{
			FenceConnectData connectData = new FenceConnectData(targetFixture.FixtureId, targetFixture.LayoutData, gridData, targets);
			FenceView componentInChildren = targetFixture.ViewObject.GetComponentInChildren<FenceView>();
			if (!(componentInChildren == null))
			{
				FenceController fenceController = new FenceController(connectData, componentInChildren);
				fenceController.UpdateConnectData();
				fenceController.Connect();
			}
		}

		public static void UpdateConnectRoad(int siteId)
		{
			UpdateConnectRoad(GetGridData(siteId, MysekaiLayoutType.road));
		}

		public static void UpdateConnectRoad(GridData gridData)
		{
			if (gridData == null)
			{
				return;
			}
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiRoadDrawManager>.Instance.ClearRoadCache();
			int x = gridData.GridBound.TileCount.x;
			if (x >= 1)
			{
				GridPosition min = gridData.GridBound.Min;
				int z = gridData.GridBound.TileCount.z;
				GridPosition gridPosition = default;
				int num = 0;
				while (true)
				{
					if (z >= 1)
					{
						sbyte num2 = min.Z;
						int num3 = z;
						int num4 = num2;
						while (true)
						{
							TileData tileData = gridData.GetTileData(new GridPosition(num + min.X, 0, num4));
							if (!tileData.IsNullOrEmpty && MysekaiFixtureUtility.IsRoad(tileData.FixtureId))
							{
								FixtureController fixture = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetFixture(tileData.UId);
								if (!global::CP.GameObjectUtility.IsNull(fixture))
								{
									RoadView componentInChildren = fixture.ViewObject.GetComponentInChildren<RoadView>();
									componentInChildren.UpdateView(tileData.FixtureId, gridData, tileData.LayoutData);
									global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiRoadDrawManager>.Instance.RegisterRoad(fixture.FixtureId, fixture.ColorId, componentInChildren);
								}
							}
							if (num3 == 1)
							{
								break;
							}
							num4++;
							num3 += -1;
						}
					}
					if (num + 1 == x)
					{
						break;
					}
					num++;
				}
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiRoadDrawManager>.Instance.RefreshRendering();
			}
			else
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiRoadDrawManager>.Instance.RefreshRendering();
			}
		}

		public static void UpdateConnectRoad(GridData gridData, global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureController> fixtures)
		{
			if (gridData == null)
			{
				return;
			}
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiRoadDrawManager>.Instance.ClearRoadCache();
			foreach (FixtureController fixture in fixtures)
			{
				ConnectRoad(fixture, gridData);
			}
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiRoadDrawManager>.Instance.RefreshRendering();
		}

		private static void ConnectRoad(FixtureController targetFixture, GridData gridData)
		{
			RoadView componentInChildren = targetFixture.ViewObject.GetComponentInChildren<RoadView>();
			if (!(componentInChildren == null))
			{
				componentInChildren.UpdateView(targetFixture.FixtureId, gridData, targetFixture.LayoutData);
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiRoadDrawManager>.Instance.RegisterRoad(targetFixture.FixtureId, targetFixture.ColorId, componentInChildren);
			}
		}

		public static bool IsAnimationSpaceEnforcedFixture(int fixtureId)
		{
			if (MysekaiFixtureUtility.IsHomeFixture(fixtureId))
			{
				return true;
			}
			return MysekaiFixtureUtility.IsGateFixture(fixtureId);
		}

		public static GridPosition CalculateRotatedPosition(GridPosition tilePos, GridPosition centerPos, Direction direction)
		{
			GridPosition gridPosition = tilePos - centerPos;
			int z;
			int x;
			if (direction != Direction.Right)
			{
				if (direction != Direction.Back)
				{
					if (direction == Direction.Left)
					{
						sbyte num = gridPosition.Z;
						z = 0 - gridPosition.X;
						x = num;
					}
					else
					{
						sbyte num2 = gridPosition.X;
						z = gridPosition.Z;
						x = num2;
					}
				}
				else
				{
					int num3 = 0 - gridPosition.X;
					z = 0 - gridPosition.Z;
					x = num3;
				}
			}
			else
			{
				int num4 = 0 - gridPosition.Z;
				z = gridPosition.X;
				x = num4;
			}
			GridPosition gridPosition2 = default;
			return centerPos + new GridPosition(x, gridPosition.Y, z);
		}

		public static GridPosition AdjustRotatePosition(GridPosition tilePos, global::UnityEngine.Vector3Int size, Direction direction)
		{
			GridPosition gridPosition;
			if (direction != Direction.Right)
			{
				if (direction != Direction.Back)
				{
					if (direction != Direction.Left)
					{
						return tilePos;
					}
					gridPosition = default;
					gridPosition = new GridPosition(0, 0, (((size.x <= size.z) ? size.z : size.x) + -1) & ~((int)((uint)(((size.x <= size.z) ? size.z : size.x) + -1) >> 31 << 31) >> 31));
					return tilePos + gridPosition;
				}
				gridPosition = default;
				gridPosition = new GridPosition((((size.x <= size.z) ? size.z : size.x) + -1) & ~((int)((uint)(((size.x <= size.z) ? size.z : size.x) + -1) >> 31 << 31) >> 31), 0, (((size.x <= size.z) ? size.z : size.x) + -1) & ~((int)((uint)(((size.x <= size.z) ? size.z : size.x) + -1) >> 31 << 31) >> 31));
				return tilePos + gridPosition;
			}
			gridPosition = default;
			gridPosition = new GridPosition((((size.x <= size.z) ? size.z : size.x) + -1) & ~((int)((uint)(((size.x <= size.z) ? size.z : size.x) + -1) >> 31 << 31) >> 31), 0, 0);
			return tilePos + gridPosition;
		}

		public static GridPosition CalculateRotatedPosition(GridPosition tilePos, GridPosition centerPos, GridPosition size, Direction direction)
		{
			GridPosition gridPosition = tilePos - centerPos;
			int z;
			int x;
			if (direction != Direction.Right)
			{
				if (direction != Direction.Back)
				{
					if (direction == Direction.Left)
					{
						sbyte num = gridPosition.Z;
						z = ((size.X <= size.Z) ? size.Z : size.X) + -1 - gridPosition.X;
						x = num;
					}
					else
					{
						sbyte num2 = gridPosition.X;
						z = gridPosition.Z;
						x = num2;
					}
				}
				else
				{
					int num3 = ((size.X <= size.Z) ? size.Z : size.X) + -1 - gridPosition.X;
					z = ((size.X <= size.Z) ? size.Z : size.X) + -1 - gridPosition.Z;
					x = num3;
				}
			}
			else
			{
				int num4 = ((size.X <= size.Z) ? size.Z : size.X) + -1 - gridPosition.Z;
				z = gridPosition.X;
				x = num4;
			}
			GridPosition gridPosition2 = default;
			return centerPos + new GridPosition(x, gridPosition.Y, z);
		}

		public static GridPosition CalculateRotateRightPosition(GridPosition tilePos, GridPosition centerPos, GridPosition size)
		{
			GridPosition gridPosition = tilePos - centerPos;
			GridPosition result = default;
			result = new GridPosition(gridPosition.Z, tilePos.Y, ((size.X <= size.Z) ? size.Z : size.X) + (gridPosition.X ^ -1));
			return result;
		}

		public static async global::Cysharp.Threading.Tasks.UniTask<global::Sekai.ApiData.UserMysekaiHousingEditLayoutResponse> SaveLayoutAsync(int siteId, MysekaiSiteModel model, int? phenomenaId)
		{
			global::Sekai.ApiData.UserMysekaiHousingEditLayoutResponse result = await new MysekaiLayoutEditService().PostUserMysekaiSaveLayout(siteId, model, phenomenaId);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room.SendUpdateMysekaiSiteLayout(siteId);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureSiteLayoutedManager>.Instance.SyncByUserData();
			return result;
		}

		public static void ShowLongTouchGauge(global::UnityEngine.Vector2 touchPos, FixtureController fixtureController)
		{
			fixtureController?.SetLongPressHighlight(on: true);
			ShowLongTouchGauge(touchPos);
		}

		private static void ShowLongTouchGauge(global::UnityEngine.Vector2 touchPos)
		{
			ScreenLayerSiteEditMode layerComponent = global::Sekai.ScreenManager.Instance.GetLayerComponent<ScreenLayerSiteEditMode>(global::Sekai.MenuScreenType.SiteEditMode);
			if (!(layerComponent == null))
			{
				layerComponent.ShowLongTouchGauge(touchPos);
			}
		}

		public static void HideLongTouchGauge(FixtureController fixtureController)
		{
			fixtureController?.SetLongPressHighlight(on: false);
			HideLongTouchGauge();
		}

		private static void HideLongTouchGauge()
		{
			ScreenLayerSiteEditMode layerComponent = global::Sekai.ScreenManager.Instance.GetLayerComponent<ScreenLayerSiteEditMode>(global::Sekai.MenuScreenType.SiteEditMode);
			if (!(layerComponent == null))
			{
				layerComponent.HideLongTouchGauge();
			}
		}

		public static async global::Cysharp.Threading.Tasks.UniTask ChangeGate(global::System.Threading.CancellationToken ct = default(global::System.Threading.CancellationToken))
		{
			ISiteController site = global::Sekai.Mysekai.Site.SiteManager.Instance.GetSite(global::Sekai.MysekaiSiteType.home_site);
			HomeSiteController homeSiteController = ((site == null || !(site is HomeSiteController)) ? null : (site as HomeSiteController));
			if (!(homeSiteController == null))
			{
				await homeSiteController.UpdateGateModelAsync(ct);
			}
		}

		public static void GetDeadZoneBounds(global::Sekai.Mysekai.HUD.Grid2DTileTable result, SiteLayoutEditor siteLayoutEditor, MysekaiLayoutType layoutType)
		{
			global::System.Collections.Generic.IList<global::Sekai.Mysekai.GridBound> unavailableZone = GetUnavailableZone(siteLayoutEditor.Model.SiteId, layoutType, MysekaiUtility.GetMysekaiRank());
			global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureController>.Enumerator enumerator2;
			if (!unavailableZone.IsNullOrEmpty())
			{
				using (global::System.Collections.Generic.IEnumerator<global::Sekai.Mysekai.GridBound> enumerator = unavailableZone.GetEnumerator())
				{
					GridBound gridBound = default;
					GridPosition max = default;
					GridPosition min = default;
					while (enumerator.MoveNext())
					{
						GridBound current = enumerator.Current;
						if (BitUtility.HasAnyFlag(layoutType, MysekaiLayoutType.wall_front | MysekaiLayoutType.wall_right))
						{
							min = new GridPosition((int)(sbyte)(~(byte)current.Max.X), (int)current.Min.Y, (int)current.Min.Z);
							max = new GridPosition((int)(sbyte)(~(byte)current.Min.X), (int)current.Max.Y, (int)current.Max.Z);
							result.AddState(new GridBound(min, max).ToGrid2D(layoutType), global::Sekai.Mysekai.HUD.GridFillState.FixtureExist);
						}
						else
						{
							result.AddState(current.ToGrid2D(layoutType), global::Sekai.Mysekai.HUD.GridFillState.FixtureExist);
						}
					}
				}
				enumerator2 = siteLayoutEditor.View.Fixtures.GetEnumerator();
			}
			else
			{
				enumerator2 = siteLayoutEditor.View.Fixtures.GetEnumerator();
			}
			try
			{
				while (enumerator2.MoveNext())
				{
					FixtureController current2 = enumerator2.Current;
					if ((siteLayoutEditor.Model.GetPlacedLayoutType(current2.UId) & layoutType) == 0)
					{
						continue;
					}
					result.AddState(current2.BoundingBox.ToGrid2D(layoutType), global::Sekai.Mysekai.HUD.GridFillState.FixtureExist);
					foreach (GridBound addUsingGridBound in current2.GetAddUsingGridBoundList())
					{
						result.AddState(addUsingGridBound.ToGrid2D(layoutType), global::Sekai.Mysekai.HUD.GridFillState.FixtureExist);
					}
				}
			}
			finally
			{
				enumerator2.Dispose();
			}
		}

		public static void GetInteractiveAreaBounds(global::Sekai.Mysekai.HUD.Grid2DTileTable outputTable, SiteLayoutEditor owner, MysekaiLayoutType layoutType)
		{
			foreach (FixtureController fixture in owner.View.Fixtures)
			{
				if (owner.Model.GetPlacedLayoutType(fixture.UId) == layoutType)
				{
					GetInteractiveAreaBound(outputTable, owner, layoutType, fixture);
				}
			}
		}

		public static void GetInteractiveAreaBounds(global::Sekai.Mysekai.HUD.Grid2DTileTable outputTable, SiteLayoutEditor owner, global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.HUD.Grid2DBound> highlightBounds, MysekaiLayoutType layoutType, FixtureController editFixture)
		{
			if (editFixture != null)
			{
				GetInteractiveAreaBound(outputTable, owner, highlightBounds, layoutType, editFixture, editFixture);
			}
			foreach (FixtureController fixture in owner.View.Fixtures)
			{
				if (!(fixture.UId == editFixture?.UId) && owner.Model.GetPlacedLayoutType(fixture.UId) == layoutType)
				{
					GetInteractiveAreaBound(outputTable, owner, highlightBounds, layoutType, editFixture, fixture);
				}
			}
		}

		private static void GetInteractiveAreaBound(global::Sekai.Mysekai.HUD.Grid2DTileTable outputTable, SiteLayoutEditor owner, global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.HUD.Grid2DBound> highlightBounds, MysekaiLayoutType layoutType, FixtureController editFixture, FixtureController fixture)
		{
			AddInteractiveAreaStatesToTable(outputTable, owner, highlightBounds, layoutType, editFixture, fixture, fixture.GetMotionAreaBoundList());
			if (MysekaiBirthdayPartyUtility.IsWithinBirthdayTimeByFixtureId(fixture.FixtureId))
			{
				AddInteractiveAreaStatesToTable(outputTable, owner, highlightBounds, layoutType, editFixture, fixture, fixture.GetCutsceneAreaBoundList());
			}
		}

		private static void AddInteractiveAreaStatesToTable(global::Sekai.Mysekai.HUD.Grid2DTileTable outputTable, SiteLayoutEditor owner, global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.HUD.Grid2DBound> highlightBounds, MysekaiLayoutType layoutType, FixtureController editFixture, FixtureController fixture, global::System.Collections.Generic.List<global::Sekai.Mysekai.GridBound> gridBounds)
		{
			if (gridBounds.IsNullOrEmpty())
			{
				return;
			}
			if (owner.HasBoundBoxListOtherFixture(fixture, layoutType, gridBounds))
			{
				foreach (GridBound gridBound in gridBounds)
				{
					outputTable.AddState(gridBound.ToGrid2D(layoutType), global::Sekai.Mysekai.HUD.GridFillState.MotionDisableArea);
				}
				return;
			}
			if (editFixture != null && editFixture.UId != fixture.UId)
			{
				foreach (GridBound gridBound2 in gridBounds)
				{
					global::Sekai.Mysekai.HUD.Grid2DBound grid2DBound = gridBound2.ToGrid2D(layoutType);
					if (!IsOverlappingBounds(fixture.BoundingBox.ToGrid2D(layoutType), highlightBounds) && !IsOverlappingBounds(grid2DBound, highlightBounds))
					{
						outputTable.AddState(grid2DBound, global::Sekai.Mysekai.HUD.GridFillState.MotionArea);
					}
					else
					{
						outputTable.AddState(grid2DBound, global::Sekai.Mysekai.HUD.GridFillState.MotionDisableArea);
					}
				}
				return;
			}
			foreach (GridBound gridBound3 in gridBounds)
			{
				outputTable.AddState(gridBound3.ToGrid2D(layoutType), global::Sekai.Mysekai.HUD.GridFillState.MotionArea);
			}
		}

		private static void GetInteractiveAreaBound(global::Sekai.Mysekai.HUD.Grid2DTileTable outputTable, SiteLayoutEditor owner, MysekaiLayoutType layoutType, FixtureController fixture)
		{
			AddInteractiveAreaStatesToTable(outputTable, owner, layoutType, fixture, fixture.GetMotionAreaBoundList());
			if (MysekaiBirthdayPartyUtility.IsWithinBirthdayTimeByFixtureId(fixture.FixtureId))
			{
				AddInteractiveAreaStatesToTable(outputTable, owner, layoutType, fixture, fixture.GetCutsceneAreaBoundList());
			}
		}

		private static void AddInteractiveAreaStatesToTable(global::Sekai.Mysekai.HUD.Grid2DTileTable outputTable, SiteLayoutEditor owner, MysekaiLayoutType layoutType, FixtureController fixture, global::System.Collections.Generic.List<global::Sekai.Mysekai.GridBound> boundList)
		{
			if (owner.HasBoundBoxListOtherFixture(fixture, layoutType, boundList))
			{
				foreach (GridBound bound in boundList)
				{
					outputTable.AddState(bound.ToGrid2D(layoutType), global::Sekai.Mysekai.HUD.GridFillState.MotionDisableArea);
				}
				return;
			}
			foreach (GridBound bound2 in boundList)
			{
				outputTable.AddState(bound2.ToGrid2D(layoutType), global::Sekai.Mysekai.HUD.GridFillState.MotionArea);
			}
		}

		public static global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.HUD.Grid2DBound> CalculateOverlappingBounds(global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.HUD.Grid2DBound> boundsA, global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.HUD.Grid2DBound> boundsB)
		{
			global::Sekai.Mysekai.HUD.Grid2DPosition grid2DPosition = default;
			global::Sekai.Mysekai.HUD.Grid2DPosition grid2DPosition2 = default;
			global::System.Collections.Generic.List<global::Sekai.Mysekai.HUD.Grid2DBound> list = new global::System.Collections.Generic.List<global::Sekai.Mysekai.HUD.Grid2DBound>();
			foreach (global::Sekai.Mysekai.HUD.Grid2DBound item in boundsA)
			{
				foreach (global::Sekai.Mysekai.HUD.Grid2DBound item2 in boundsB)
				{
					grid2DPosition = new global::Sekai.Mysekai.HUD.Grid2DPosition(new global::UnityEngine.Vector2Int((int)(global::System.Math.Max(item.Min.X, item2.Min.X) & 0xFFFFFFFFL), global::System.Math.Max(item.Min.Y, item2.Min.Y)));
					grid2DPosition2 = new global::Sekai.Mysekai.HUD.Grid2DPosition(new global::UnityEngine.Vector2Int((int)(global::System.Math.Min(item.Max.X, item2.Max.X) & 0xFFFFFFFFL), global::System.Math.Min(item.Max.Y, item2.Max.Y)));
					if (grid2DPosition.X <= grid2DPosition2.X && grid2DPosition.Y <= grid2DPosition2.Y)
					{
						global::Sekai.Mysekai.HUD.Grid2DBound grid2DBound = default;
						list.Add(new global::Sekai.Mysekai.HUD.Grid2DBound(grid2DPosition, grid2DPosition2));
					}
				}
			}
			return list;
		}

		public static bool IsOverlappingBounds(global::Sekai.Mysekai.HUD.Grid2DBound boundsA, global::Sekai.Mysekai.HUD.Grid2DBound boundsB)
		{
			sbyte b = global::System.Math.Max(boundsA.Min.X, boundsB.Min.X);
			sbyte b2 = global::System.Math.Max(boundsA.Min.Y, boundsB.Min.Y);
			global::Sekai.Mysekai.HUD.Grid2DPosition grid2DPosition = default;
			grid2DPosition = new global::Sekai.Mysekai.HUD.Grid2DPosition(new global::UnityEngine.Vector2Int((int)(b & 0xFFFFFFFFL), b2));
			sbyte b3 = global::System.Math.Min(boundsA.Max.X, boundsB.Max.X);
			sbyte b4 = global::System.Math.Min(boundsA.Max.Y, boundsB.Max.Y);
			global::Sekai.Mysekai.HUD.Grid2DPosition grid2DPosition2 = default;
			grid2DPosition2 = new global::Sekai.Mysekai.HUD.Grid2DPosition(new global::UnityEngine.Vector2Int((int)(b3 & 0xFFFFFFFFL), b4));
			return grid2DPosition.X <= grid2DPosition2.X && grid2DPosition.Y <= grid2DPosition2.Y;
		}

		public static bool IsOverlappingBounds(global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.HUD.Grid2DBound> boundsA, global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.HUD.Grid2DBound> boundsB)
		{
			global::System.Collections.Generic.IEnumerator<global::Sekai.Mysekai.HUD.Grid2DBound> enumerator = boundsA.GetEnumerator();
			bool flag = default;
			bool flag2;
			int num;
			global::System.Exception ex4;
			try
			{
				flag = false;
				flag2 = false;
				while (true)
				{
					flag = flag2;
					if (!enumerator.MoveNext())
					{
						break;
					}
					flag = flag2;
					global::Sekai.Mysekai.HUD.Grid2DBound current = enumerator.Current;
					flag = false;
					flag = flag2;
					global::System.Collections.Generic.IEnumerator<global::Sekai.Mysekai.HUD.Grid2DBound> enumerator2 = boundsB.GetEnumerator();
					global::System.Exception ex2;
					try
					{
						while (enumerator2.MoveNext())
						{
							if (IsOverlappingBounds(current, enumerator2.Current))
							{
								goto IL_0138;
							}
						}
					}
					catch (global::System.Exception ex)
					{
						ex2 = ex;
						num = 0;
						goto IL_0169;
					}
					ex2 = null;
					num = 2;
					goto IL_0169;
					IL_0138:
					ex2 = null;
					num = 6;
					flag2 = true;
					IL_0169:
					if (enumerator2 != null)
					{
						flag = flag2;
						enumerator2.Dispose();
					}
					if (ex2 == null)
					{
						if ((num | 2) != 2)
						{
							goto IL_021d;
						}
						continue;
					}
					flag = flag2;
					throw ex2;
				}
			}
			catch (global::System.Exception ex3)
			{
				ex4 = ex3;
				if (enumerator != null)
				{
					num = 0;
					enumerator.Dispose();
					goto IL_02ab;
				}
				num = 0;
				goto IL_02ab;
			}
			if (enumerator != null)
			{
				ex4 = null;
				num = 7;
				flag = flag2;
				enumerator.Dispose();
				goto IL_02ab;
			}
			ex4 = null;
			num = 7;
			flag = flag2;
			goto IL_02ab;
			IL_021d:
			if (enumerator != null)
			{
				ex4 = null;
				flag = flag2;
				enumerator.Dispose();
			}
			else
			{
				ex4 = null;
				flag = flag2;
			}
			IL_02ab:
			if (ex4 == null)
			{
				return num == 6 && flag;
			}
			throw ex4;
		}

		public static bool IsOverlappingBounds(global::Sekai.Mysekai.HUD.Grid2DBound boundA, global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.HUD.Grid2DBound> boundsB)
		{
			global::System.Collections.Generic.IEnumerator<global::Sekai.Mysekai.HUD.Grid2DBound> enumerator = boundsB.GetEnumerator();
			bool flag;
			global::System.Exception ex2;
			try
			{
				while (true)
				{
					flag = enumerator.MoveNext();
					if (!flag)
					{
						break;
					}
					if (IsOverlappingBounds(boundA, enumerator.Current))
					{
						goto IL_007e;
					}
				}
			}
			catch (global::System.Exception ex)
			{
				ex2 = ex;
				goto IL_00b4;
			}
			ex2 = null;
			IL_00b4:
			if (enumerator != null)
			{
				flag = false;
				goto IL_00de;
			}
			flag = false;
			goto IL_00ed;
			IL_007e:
			if (enumerator != null)
			{
				ex2 = null;
				goto IL_00de;
			}
			ex2 = null;
			IL_00ed:
			if (ex2 == null)
			{
				return flag;
			}
			throw ex2;
			IL_00de:
			enumerator.Dispose();
			goto IL_00ed;
		}

		public static global::System.Collections.Generic.IList<global::Sekai.Mysekai.GridBound> GetUnavailableZone(int siteId, MysekaiLayoutType layoutType, int mysekaiRank)
		{
			global::Sekai.ApiData.MasterMysekaiSiteLayout masterMysekaiSiteLayout = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiSiteLayout(siteId, layoutType, mysekaiRank);
			if (masterMysekaiSiteLayout == null)
			{
				return null;
			}
			global::System.Collections.Generic.IList<global::Sekai.ApiData.MasterMysekaiSiteHousingLayoutUnavailableZone> masterMysekaiSiteHousingLayoutUnavailableZones = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiSiteHousingLayoutUnavailableZones(masterMysekaiSiteLayout.id);
			if (masterMysekaiSiteHousingLayoutUnavailableZones.IsNullOrEmpty())
			{
				return null;
			}
			global::System.Collections.Generic.List<global::Sekai.Mysekai.GridBound> list = new global::System.Collections.Generic.List<global::Sekai.Mysekai.GridBound>();
			using global::System.Collections.Generic.IEnumerator<global::Sekai.ApiData.MasterMysekaiSiteHousingLayoutUnavailableZone> enumerator = masterMysekaiSiteHousingLayoutUnavailableZones.GetEnumerator();
			GridPosition max = default;
			GridPosition min = default;
			while (enumerator.MoveNext())
			{
				global::Sekai.ApiData.MasterMysekaiSiteHousingLayoutUnavailableZone current = enumerator.Current;
				int startZ = current.startZ;
				int width = current.width;
				int startX = current.startX;
				int startY = current.startY;
				int height = current.height;
				int depth = current.depth;
				min = new GridPosition(y: global::System.Math.Min(startY, startY + height + -1), x: (startX >= startX + width + -1) ? (startX + width + -1) : startX, z: (startZ >= startZ + depth + -1) ? (startZ + depth + -1) : startZ);
				max = new GridPosition(y: global::System.Math.Max(startY, startY + height + -1), x: (startX <= startX + width + -1) ? (startX + width + -1) : startX, z: (startZ <= startZ + depth + -1) ? (startZ + depth + -1) : startZ);
				GridBound gridBound = default;
				list.Add(new GridBound(min, max));
			}
			return list;
		}

		public static bool IsOverlapJointObject(GridData gridData, GridPosition min, int fixtureId, global::UnityEngine.Vector3Int size)
		{
			if (size.x >= 1)
			{
				sbyte b = 0;
				int num = 0;
				while (true)
				{
					if (size.z >= 1)
					{
						sbyte b2 = 0;
						int num2 = 0;
						while (true)
						{
							GridPosition gridPosition = default;
							TileData tileData = gridData.GetTileData(min + new GridPosition(b, 0, b2));
							if (!tileData.IsNull)
							{
								if (tileData.JointFixtureUIDs.IsNullOrEmpty())
								{
									return false;
								}
								foreach (MysekaiUniqueID jointFixtureUID in tileData.JointFixtureUIDs)
								{
									FixtureController fixture = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetFixture(jointFixtureUID);
									if (fixture == null)
									{
										return false;
									}
									if (fixture.FixtureId == fixtureId)
									{
										continue;
									}
									return false;
								}
								if (num2 + 1 == size.z)
								{
									break;
								}
								b2 = (sbyte)((byte)b2 + (byte)1);
								num2++;
								continue;
							}
							return false;
						}
					}
					if (num + 1 == size.x)
					{
						break;
					}
					b = (sbyte)((byte)b + (byte)1);
					num++;
				}
				return true;
			}
			return true;
		}

		public static bool IsOverlapJointObject(GridData gridData, GridPosition min, MysekaiUniqueID targetUid, int fixtureId, global::UnityEngine.Vector3Int size)
		{
			if (size.x >= 1)
			{
				sbyte b = 0;
				int num = 0;
				while (true)
				{
					if (size.z >= 1)
					{
						sbyte b2 = 0;
						int num2 = 0;
						while (true)
						{
							GridPosition gridPosition = default;
							TileData tileData = gridData.GetTileData(min + new GridPosition(b, 0, b2));
							if (!tileData.IsNull)
							{
								if (tileData.JointFixtureUIDs.IsNullOrEmpty())
								{
									return false;
								}
								foreach (MysekaiUniqueID jointFixtureUID in tileData.JointFixtureUIDs)
								{
									if (jointFixtureUID == targetUid)
									{
										return false;
									}
									FixtureController fixture = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetFixture(jointFixtureUID);
									if (fixture == null)
									{
										return false;
									}
									if (fixture.FixtureId == fixtureId)
									{
										continue;
									}
									return false;
								}
								if (num2 + 1 == size.z)
								{
									break;
								}
								b2 = (sbyte)((byte)b2 + (byte)1);
								num2++;
								continue;
							}
							return false;
						}
					}
					if (num + 1 == size.x)
					{
						break;
					}
					b = (sbyte)((byte)b + (byte)1);
					num++;
				}
				return true;
			}
			return true;
		}

		public static GridPosition GetTouchedTile(global::UnityEngine.Ray ray)
		{
			global::System.Collections.Generic.IEnumerator<global::UnityEngine.RaycastHit> enumerator = (from hit in global::UnityEngine.Physics.RaycastAll(ray.origin, ray.direction, float.PositiveInfinity)
				orderby ((global::UnityEngine.RaycastHit)hit).distance
				select hit).GetEnumerator();
			GridPosition gridPosition;
			global::System.Exception ex2;
			int num;
			try
			{
				while (enumerator.MoveNext())
				{
					global::UnityEngine.RaycastHit current = enumerator.Current;
					if (!current.collider.gameObject.CompareTag("RaycastTargetGroup"))
					{
						continue;
					}
					gridPosition = FieldPosition.FromRaycastHit(ownerPosition: global::Sekai.Mysekai.Site.SiteManager.Instance.GetCurrentSite().SiteView.transform.position, hit: current).ToGridPosition();
					if (gridPosition != GridPosition.INVALID_VALUE)
					{
						goto IL_01f7;
					}
				}
			}
			catch (global::System.Exception ex)
			{
				ex2 = ex;
				if (enumerator != null)
				{
					gridPosition = default;
					num = 0;
					goto IL_028c;
				}
				gridPosition = default;
				num = 0;
				goto IL_029b;
			}
			if (enumerator != null)
			{
				gridPosition = default;
				num = 6;
				ex2 = null;
				goto IL_028c;
			}
			gridPosition = default;
			num = 6;
			ex2 = null;
			IL_029b:
			if (ex2 == null)
			{
				if (num == 6)
				{
					gridPosition = GridPosition.INVALID_VALUE;
				}
				return gridPosition;
			}
			throw ex2;
			IL_028c:
			enumerator.Dispose();
			goto IL_029b;
			IL_01f7:
			if (enumerator != null)
			{
				ex2 = null;
				num = 5;
				goto IL_028c;
			}
			ex2 = null;
			num = 5;
			goto IL_029b;
		}

		public static global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureController> GetStackedFixtures(FixtureController baseObject)
		{
			global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureController> stackedFixtures = new global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureController>();
			_003C_003Ec__DisplayClass62_0 obj = new _003C_003Ec__DisplayClass62_0
			{
				stackedFixtures = stackedFixtures
			};
			_003CGetStackedFixtures_003Eg__AddStackedFixture_007C62_0(baseObject, ref obj);
			return obj.stackedFixtures;
		}

		public static MysekaiLayoutStatus IsValidPutStatus(SiteLayoutEditor editor, MysekaiSiteModel model, FixtureController fixture)
		{
			MysekaiLayoutType placedLayoutType = model.GetPlacedLayoutType(fixture.UId);
			if (fixture.GetSettableLayoutType() != global::Sekai.MysekaiSettableLayoutType.wall)
			{
				if (MysekaiFixtureUtility.IsJoint(fixture.FixtureId))
				{
					if (CanSaveJointObject(placedLayoutType, fixture, editor))
					{
						return MysekaiLayoutStatus.Success;
					}
				}
				else if (CanPutFloor(placedLayoutType, fixture, editor))
				{
					return MysekaiLayoutStatus.Success;
				}
				return MysekaiLayoutStatus.Error_Layout;
			}
			return (MysekaiLayoutStatus)(((!CanPutWall(placedLayoutType, fixture, editor)) ? 1 : 0) & 1);
		}

		public static void SetDefaultFloorAppearanceId(MysekaiSiteModel siteModel)
		{
			siteModel.SetSurfaceAppearanceFloorId(global::Sekai.ClientConfig.Mysekai.MyRoomDefaultFloorAppearanceId, 1);
		}

		public static void SetFloorAppearanceIdFromFirstFloor(MysekaiSiteModel siteModel)
		{
			global::Sekai.ApiData.MasterMysekaiSite masterMysekaiSite = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiSite(global::Sekai.MysekaiSiteType.first_floor);
			if (masterMysekaiSite != null)
			{
				global::Sekai.ApiData.UserMysekaiSiteHousingLayout userMysekaiSiteHousingLayout = GetUserMysekaiSiteHousingLayout(masterMysekaiSite.id);
				if (userMysekaiSiteHousingLayout == null)
				{
					SetDefaultFloorAppearanceId(siteModel);
					return;
				}
				global::Sekai.ApiData.MysekaiFixtureSurfaceAppearanceData floorAppearanceData = userMysekaiSiteHousingLayout.GetFloorAppearanceData();
				if (floorAppearanceData == null)
				{
					SetDefaultFloorAppearanceId(siteModel);
				}
				else
				{
					siteModel.SetSurfaceAppearanceFloorId(floorAppearanceData.mysekaiFixtureId, floorAppearanceData.textureId);
				}
			}
			else
			{
				SetDefaultFloorAppearanceId(siteModel);
			}
		}

		public static void SetDefaultWallAppearanceId(MysekaiSiteModel siteModel)
		{
			siteModel.SetSurfaceAppearanceWallId(global::Sekai.ClientConfig.Mysekai.MyRoomDefaultWallAppearanceId, 1);
		}

		public static void SetWallAppearanceIdFromFirstFloor(MysekaiSiteModel siteModel)
		{
			global::Sekai.ApiData.MasterMysekaiSite masterMysekaiSite = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiSite(global::Sekai.MysekaiSiteType.first_floor);
			if (masterMysekaiSite != null)
			{
				global::Sekai.ApiData.UserMysekaiSiteHousingLayout userMysekaiSiteHousingLayout = GetUserMysekaiSiteHousingLayout(masterMysekaiSite.id);
				if (userMysekaiSiteHousingLayout == null)
				{
					SetDefaultWallAppearanceId(siteModel);
					return;
				}
				global::Sekai.ApiData.MysekaiFixtureSurfaceAppearanceData wallAppearanceData = userMysekaiSiteHousingLayout.GetWallAppearanceData();
				if (wallAppearanceData == null)
				{
					SetDefaultWallAppearanceId(siteModel);
				}
				else
				{
					siteModel.SetSurfaceAppearanceWallId(wallAppearanceData.mysekaiFixtureId, wallAppearanceData.textureId);
				}
			}
			else
			{
				SetDefaultWallAppearanceId(siteModel);
			}
		}

		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private static void _003CGetStackedFixtures_003Eg__AddStackedFixture_007C62_0(FixtureController fixture, ref _003C_003Ec__DisplayClass62_0 P_1)
		{
			global::System.Collections.Generic.HashSet<global::Sekai.Mysekai.MysekaiUniqueID> stackFixtureUidList = fixture.GetStackFixtureUidList();
			if (stackFixtureUidList.IsNullOrEmpty())
			{
				return;
			}
			foreach (MysekaiUniqueID item in stackFixtureUidList)
			{
				FixtureController fixture2 = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetFixture(item);
				if (fixture2 != null && !P_1.stackedFixtures.Contains(fixture2))
				{
					P_1.stackedFixtures.Add(fixture2);
					if (!fixture2.GetStackFixtureUidList().IsNullOrEmpty())
					{
						_003CGetStackedFixtures_003Eg__AddStackedFixture_007C62_0(fixture2, ref P_1);
					}
				}
			}
		}
	}
}
