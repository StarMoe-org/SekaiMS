using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using CP;
using CP.Extensions;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;
using Sekai.ApiData;
using Sekai.Extensions;
using Sekai.Mysekai.Multi;
using Sekai.Mysekai.Site;
using Sekai.Scripts.Mysekai.Fixture.Constants;
using UnityEngine;
using UnityEngine.AI;

namespace Sekai.Mysekai
{
	public static class MysekaiFixtureUtility
	{
		private const float DOOR_THRESHOLD = 0.03f;

		private static readonly global::Sekai.MysekaiFixtureHandleType[] BlockMysekaiFixtureHandleTypes;

		private static readonly global::System.Collections.Generic.Dictionary<global::Sekai.Scripts.Mysekai.Fixture.Constants.AdditionalTextureConstants.AdditionalTextureType, string[]> AdditionalTextureSuffixes;

		private static global::Sekai.Mysekai.Site.FixturePutEffect _fixturePutEffect;

		public static Direction RotationToDirection(global::UnityEngine.Vector3 rotation)
		{
			return RotationToDirection(rotation.y);
		}

		public static Direction RotationToDirection(float yaw)
		{
			int num40;
			if ((float)global::System.Math.Ceiling((!(yaw < 0f)) ? yaw : (yaw + 360f)) != float.PositiveInfinity)
			{
				float num = (float)global::System.Math.Ceiling((!(yaw < 0f)) ? yaw : (yaw + 360f));
				ushort num2 = (ushort)(((num == num) ? ((!(num < 2.1474836E+09f)) ? int.MaxValue : ((num > -2.1474836E+09f) ? ((int)num) : int.MinValue)) : 0) & 0xFFFF);
				float num3 = (float)global::System.Math.Ceiling((!(yaw < 0f)) ? yaw : (yaw + 360f));
				uint num4 = (uint)((ulong)(((num3 == num3) ? ((!(num3 < 2.1474836E+09f)) ? int.MaxValue : ((num3 > -2.1474836E+09f) ? ((int)num3) : int.MinValue)) : 0) * -1240768329L) >> 32);
				float num5 = (float)global::System.Math.Ceiling((!(yaw < 0f)) ? yaw : (yaw + 360f));
				ushort num6 = (ushort)(((uint)((int)num4 + ((num5 == num5) ? ((!(num5 < 2.1474836E+09f)) ? int.MaxValue : ((num5 > -2.1474836E+09f) ? ((int)num5) : int.MinValue)) : 0)) >> 8) & 0xFFFF);
				float num7 = (float)global::System.Math.Ceiling((!(yaw < 0f)) ? yaw : (yaw + 360f));
				uint num8 = (uint)((ulong)(((num7 == num7) ? ((!(num7 < 2.1474836E+09f)) ? int.MaxValue : ((num7 > -2.1474836E+09f) ? ((int)num7) : int.MinValue)) : 0) * -1240768329L) >> 32);
				float num9 = (float)global::System.Math.Ceiling((!(yaw < 0f)) ? yaw : (yaw + 360f));
				uint num10 = (uint)((ulong)((short)(ushort)(num2 - (ushort)((ushort)(num6 + (ushort)((uint)((int)num8 + ((num9 == num9) ? ((!(num9 < 2.1474836E+09f)) ? int.MaxValue : ((num9 > -2.1474836E+09f) ? ((int)num9) : int.MinValue)) : 0)) >> 31)) * (ushort)360)) * -1240768329L) >> 32);
				float num11 = (float)global::System.Math.Ceiling((!(yaw < 0f)) ? yaw : (yaw + 360f));
				ushort num12 = (ushort)(((num11 == num11) ? ((!(num11 < 2.1474836E+09f)) ? int.MaxValue : ((num11 > -2.1474836E+09f) ? ((int)num11) : int.MinValue)) : 0) & 0xFFFF);
				float num13 = (float)global::System.Math.Ceiling((!(yaw < 0f)) ? yaw : (yaw + 360f));
				uint num14 = (uint)((ulong)(((num13 == num13) ? ((!(num13 < 2.1474836E+09f)) ? int.MaxValue : ((num13 > -2.1474836E+09f) ? ((int)num13) : int.MinValue)) : 0) * -1240768329L) >> 32);
				float num15 = (float)global::System.Math.Ceiling((!(yaw < 0f)) ? yaw : (yaw + 360f));
				ushort num16 = (ushort)(((uint)((int)num14 + ((num15 == num15) ? ((!(num15 < 2.1474836E+09f)) ? int.MaxValue : ((num15 > -2.1474836E+09f) ? ((int)num15) : int.MinValue)) : 0)) >> 8) & 0xFFFF);
				float num17 = (float)global::System.Math.Ceiling((!(yaw < 0f)) ? yaw : (yaw + 360f));
				uint num18 = (uint)((ulong)(((num17 == num17) ? ((!(num17 < 2.1474836E+09f)) ? int.MaxValue : ((num17 > -2.1474836E+09f) ? ((int)num17) : int.MinValue)) : 0) * -1240768329L) >> 32);
				float num19 = (float)global::System.Math.Ceiling((!(yaw < 0f)) ? yaw : (yaw + 360f));
				int num20 = (int)((uint)((int)num10 + (int)(short)(ushort)(num12 - (ushort)((ushort)(num16 + (ushort)((uint)((int)num18 + ((num19 == num19) ? ((!(num19 < 2.1474836E+09f)) ? int.MaxValue : ((num19 > -2.1474836E+09f) ? ((int)num19) : int.MinValue)) : 0)) >> 31)) * (ushort)360))) >> 6 << 6) >> 6;
				float num21 = (float)global::System.Math.Ceiling((!(yaw < 0f)) ? yaw : (yaw + 360f));
				ushort num22 = (ushort)(((num21 == num21) ? ((!(num21 < 2.1474836E+09f)) ? int.MaxValue : ((num21 > -2.1474836E+09f) ? ((int)num21) : int.MinValue)) : 0) & 0xFFFF);
				float num23 = (float)global::System.Math.Ceiling((!(yaw < 0f)) ? yaw : (yaw + 360f));
				uint num24 = (uint)((ulong)(((num23 == num23) ? ((!(num23 < 2.1474836E+09f)) ? int.MaxValue : ((num23 > -2.1474836E+09f) ? ((int)num23) : int.MinValue)) : 0) * -1240768329L) >> 32);
				float num25 = (float)global::System.Math.Ceiling((!(yaw < 0f)) ? yaw : (yaw + 360f));
				ushort num26 = (ushort)(((uint)((int)num24 + ((num25 == num25) ? ((!(num25 < 2.1474836E+09f)) ? int.MaxValue : ((num25 > -2.1474836E+09f) ? ((int)num25) : int.MinValue)) : 0)) >> 8) & 0xFFFF);
				float num27 = (float)global::System.Math.Ceiling((!(yaw < 0f)) ? yaw : (yaw + 360f));
				uint num28 = (uint)((ulong)(((num27 == num27) ? ((!(num27 < 2.1474836E+09f)) ? int.MaxValue : ((num27 > -2.1474836E+09f) ? ((int)num27) : int.MinValue)) : 0) * -1240768329L) >> 32);
				float num29 = (float)global::System.Math.Ceiling((!(yaw < 0f)) ? yaw : (yaw + 360f));
				uint num30 = (uint)((ulong)((short)(ushort)(num22 - (ushort)((ushort)(num26 + (ushort)((uint)((int)num28 + ((num29 == num29) ? ((!(num29 < 2.1474836E+09f)) ? int.MaxValue : ((num29 > -2.1474836E+09f) ? ((int)num29) : int.MinValue)) : 0)) >> 31)) * (ushort)360)) * -1240768329L) >> 32);
				float num31 = (float)global::System.Math.Ceiling((!(yaw < 0f)) ? yaw : (yaw + 360f));
				ushort num32 = (ushort)(((num31 == num31) ? ((!(num31 < 2.1474836E+09f)) ? int.MaxValue : ((num31 > -2.1474836E+09f) ? ((int)num31) : int.MinValue)) : 0) & 0xFFFF);
				float num33 = (float)global::System.Math.Ceiling((!(yaw < 0f)) ? yaw : (yaw + 360f));
				uint num34 = (uint)((ulong)(((num33 == num33) ? ((!(num33 < 2.1474836E+09f)) ? int.MaxValue : ((num33 > -2.1474836E+09f) ? ((int)num33) : int.MinValue)) : 0) * -1240768329L) >> 32);
				float num35 = (float)global::System.Math.Ceiling((!(yaw < 0f)) ? yaw : (yaw + 360f));
				ushort num36 = (ushort)(((uint)((int)num34 + ((num35 == num35) ? ((!(num35 < 2.1474836E+09f)) ? int.MaxValue : ((num35 > -2.1474836E+09f) ? ((int)num35) : int.MinValue)) : 0)) >> 8) & 0xFFFF);
				float num37 = (float)global::System.Math.Ceiling((!(yaw < 0f)) ? yaw : (yaw + 360f));
				uint num38 = (uint)((ulong)(((num37 == num37) ? ((!(num37 < 2.1474836E+09f)) ? int.MaxValue : ((num37 > -2.1474836E+09f) ? ((int)num37) : int.MinValue)) : 0) * -1240768329L) >> 32);
				float num39 = (float)global::System.Math.Ceiling((!(yaw < 0f)) ? yaw : (yaw + 360f));
				num40 = num20 + (int)((uint)((int)num30 + (int)(short)(ushort)(num32 - (ushort)((ushort)(num36 + (ushort)((uint)((int)num38 + ((num39 == num39) ? ((!(num39 < 2.1474836E+09f)) ? int.MaxValue : ((num39 > -2.1474836E+09f) ? ((int)num39) : int.MinValue)) : 0)) >> 31)) * (ushort)360))) >> 31);
			}
			else
			{
				num40 = -1;
			}
			return (Direction)(num40 & 0xFF);
		}

		public static int DirectionToRotation(Direction direction)
		{
			return (int)direction * 90;
		}

		public static int RotationCountToRotation(int count)
		{
			int length = global::System.Enum.GetValues(typeof(Direction)).Length;
			int num = count;
			int num2 = count;
			int num3 = length;
			int num4 = num2;
			return (num - num3 switch
			{
				0 => 0, 
				-1 => -num4, 
				_ => num4 / num3, 
			} * length) * 90;
		}

		public static bool IsCustomFixture(int fixtureId)
		{
			global::Sekai.ApiData.MasterMysekaiFixture masterFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixture(fixtureId);
			if (masterFixture == null)
			{
				return false;
			}
			return masterFixture.FixtureType == global::Sekai.MysekaiFixtureType.custom;
		}

		public static bool IsCustomFixture(global::Sekai.ApiData.MasterMysekaiBlueprint masterMysekaiBlueprint)
		{
			if (masterMysekaiBlueprint.IsFixtureType())
			{
				global::Sekai.ApiData.MasterMysekaiFixture masterFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixture(masterMysekaiBlueprint.craftTargetId);
				if (masterFixture == null)
				{
					return false;
				}
				return masterFixture.FixtureType == global::Sekai.MysekaiFixtureType.custom;
			}
			return false;
		}

		public static CanvasSizeType GetCanvasTextureType(string assetbundleName)
		{
			if (global::System.Text.RegularExpressions.Regex.IsMatch(assetbundleName, "large"))
			{
				return CanvasSizeType.L;
			}
			if (global::System.Text.RegularExpressions.Regex.IsMatch(assetbundleName, "medium"))
			{
				return CanvasSizeType.M;
			}
			bool flag = global::System.Text.RegularExpressions.Regex.IsMatch(assetbundleName, "small");
			return CanvasSizeType.S;
		}

		public static global::Sekai.ApiData.MasterMysekaiCustomFixture GetSampleCustomFixture(int fixtureId)
		{
			try
			{
				return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCustomFixtures().FirstOrDefault((global::Sekai.ApiData.MasterMysekaiCustomFixture x) => x.mysekaiFixtureId == fixtureId);
			}
			catch (global::System.Exception)
			{
				return null;
			}
		}

		public static bool IsCollectionFixture(global::Sekai.MysekaiCustomFixtureType fixtureType)
		{
			return (uint)fixtureType < 3u;
		}

		public static bool IsNotPlaceFixture(int fixtureId)
		{
			return (uint)global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixture(fixtureId).SettableLayoutType >> 1 << 1 == 4;
		}

		public static bool IsSelectableFixture(int fixtureId)
		{
			if (IsHomeFixture(fixtureId))
			{
				return true;
			}
			return IsNotPlaceFixture(fixtureId);
		}

		public static bool IsAppearance(int fixtureId)
		{
			global::Sekai.ApiData.MasterMysekaiFixture masterFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixture(fixtureId);
			if (masterFixture == null)
			{
				return false;
			}
			return (uint)masterFixture.SettableLayoutType >> 1 << 1 == 4;
		}

		public static bool IsFloorAppearance(int fixtureId)
		{
			global::Sekai.ApiData.MasterMysekaiFixture masterFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixture(fixtureId);
			if (masterFixture == null)
			{
				return false;
			}
			return masterFixture.SettableLayoutType == global::Sekai.MysekaiSettableLayoutType.floor_appearance;
		}

		public static bool IsWallAppearance(int fixtureId)
		{
			global::Sekai.ApiData.MasterMysekaiFixture masterFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixture(fixtureId);
			if (masterFixture == null)
			{
				return false;
			}
			return masterFixture.SettableLayoutType == global::Sekai.MysekaiSettableLayoutType.wall_appearance;
		}

		public static bool IsFloorSettableType(int fixtureId)
		{
			global::Sekai.ApiData.MasterMysekaiFixture masterFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixture(fixtureId);
			if (masterFixture == null)
			{
				return false;
			}
			return masterFixture.SettableLayoutType == global::Sekai.MysekaiSettableLayoutType.floor;
		}

		public static bool IsRugSettableType(int fixtureId)
		{
			global::Sekai.ApiData.MasterMysekaiFixture masterFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixture(fixtureId);
			if (masterFixture == null)
			{
				return false;
			}
			return masterFixture.SettableLayoutType == global::Sekai.MysekaiSettableLayoutType.rug;
		}

		public static bool IsWallSettableType(int fixtureId)
		{
			global::Sekai.ApiData.MasterMysekaiFixture masterFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixture(fixtureId);
			if (masterFixture == null)
			{
				return false;
			}
			return masterFixture.SettableLayoutType == global::Sekai.MysekaiSettableLayoutType.wall;
		}

		public static bool IsYoungPlant(int fixtureId)
		{
			global::Sekai.ApiData.MasterMysekaiFixture masterFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixture(fixtureId);
			if (masterFixture != null)
			{
				if (masterFixture.FixtureType != global::Sekai.MysekaiFixtureType.plant)
				{
					return false;
				}
				return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiFixturePlants().Any((global::Sekai.ApiData.MasterMysekaiFixturePlant x) => x.beforeMysekaiFixtureId == fixtureId);
			}
			return false;
		}

		public static bool IsPlant(int fixtureId)
		{
			global::Sekai.ApiData.MasterMysekaiFixture masterFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixture(fixtureId);
			if (masterFixture != null)
			{
				global::Sekai.MysekaiFixtureType fixtureType = masterFixture.FixtureType;
				if (fixtureType == global::Sekai.MysekaiFixtureType.house_plant)
				{
					return masterFixture != null;
				}
				return fixtureType == global::Sekai.MysekaiFixtureType.plant;
			}
			return masterFixture != null;
		}

		public static bool IsRoad(int fixtureId)
		{
			return IsSelectMysekaiFixtureHandleType(global::Sekai.MysekaiFixtureHandleType.road, fixtureId);
		}

		public static bool IsFence(int fixtureId)
		{
			return IsSelectMysekaiFixtureHandleType(global::Sekai.MysekaiFixtureHandleType.fence, fixtureId);
		}

		public static bool IsBlock(int fixtureId)
		{
			return IsSelectMysekaiFixtureHandleType(BlockMysekaiFixtureHandleTypes, fixtureId);
		}

		public static bool IsTransparentBlock(int fixtureId)
		{
			return IsSelectMysekaiFixtureHandleType(global::Sekai.MysekaiFixtureHandleType.block_transparent, fixtureId);
		}

		public static bool IsSelectMysekaiFixtureHandleType(global::Sekai.MysekaiFixtureHandleType selectType, int fixtureId)
		{
			global::Sekai.ApiData.MasterMysekaiFixture masterFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixture(fixtureId);
			if (masterFixture == null)
			{
				return false;
			}
			return masterFixture.FixtureHandleType == selectType;
		}

		public static bool IsSelectMysekaiFixtureHandleType(global::Sekai.MysekaiFixtureHandleType[] selectTypes, int fixtureId)
		{
			global::Sekai.ApiData.MasterMysekaiFixture masterFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixture(fixtureId);
			if (masterFixture != null)
			{
				return selectTypes.Contains(masterFixture.FixtureHandleType);
			}
			return false;
		}

		public static bool IsJoint(int fixtureId)
		{
			if (IsRoad(fixtureId))
			{
				return true;
			}
			return IsFence(fixtureId);
		}

		public static bool IsRug(int fixtureId)
		{
			global::Sekai.ApiData.MasterMysekaiFixture masterFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixture(fixtureId);
			if (masterFixture == null)
			{
				return false;
			}
			return masterFixture.SettableLayoutType == global::Sekai.MysekaiSettableLayoutType.rug;
		}

		public static bool IsCraftTool(int fixtureId)
		{
			global::Sekai.ApiData.MasterMysekaiFixture masterFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixture(fixtureId);
			if (masterFixture == null)
			{
				return false;
			}
			global::Sekai.ApiData.MasterMysekaiSystemFixture masterSystemFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterSystemFixture(masterFixture);
			if (masterSystemFixture == null)
			{
				return false;
			}
			return masterSystemFixture.MysekaiSystemFixtureType == global::Sekai.MysekaiSystemFixtureType.craft_tool;
		}

		public static bool IsMysekaiInfo(int fixtureId)
		{
			global::Sekai.ApiData.MasterMysekaiFixture masterFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixture(fixtureId);
			if (masterFixture == null)
			{
				return false;
			}
			global::Sekai.ApiData.MasterMysekaiSystemFixture masterSystemFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterSystemFixture(masterFixture);
			if (masterSystemFixture == null)
			{
				return false;
			}
			return masterSystemFixture.MysekaiSystemFixtureType == global::Sekai.MysekaiSystemFixtureType.mysekai_information;
		}

		public static bool IsMusicPlay(int fixtureId)
		{
			global::Sekai.ApiData.MasterMysekaiFixture masterFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixture(fixtureId);
			if (masterFixture == null)
			{
				return false;
			}
			global::Sekai.ApiData.MasterMysekaiSystemFixture masterSystemFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterSystemFixture(masterFixture);
			if (masterSystemFixture == null)
			{
				return false;
			}
			return masterSystemFixture.MysekaiSystemFixtureType == global::Sekai.MysekaiSystemFixtureType.music_play;
		}

		public static bool IsConvertFixture(int fixtureId)
		{
			global::Sekai.ApiData.MasterMysekaiFixture masterFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixture(fixtureId);
			if (masterFixture == null)
			{
				return false;
			}
			global::Sekai.ApiData.MasterMysekaiSystemFixture masterSystemFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterSystemFixture(masterFixture);
			if (masterSystemFixture == null)
			{
				return false;
			}
			return masterSystemFixture.MysekaiSystemFixtureType == global::Sekai.MysekaiSystemFixtureType.convert;
		}

		public static bool IsSystemFixture(int fixtureId, global::Sekai.MysekaiSystemFixtureType systemFixtureType)
		{
			global::Sekai.ApiData.MasterMysekaiFixture masterFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixture(fixtureId);
			if (masterFixture == null)
			{
				return false;
			}
			global::Sekai.ApiData.MasterMysekaiSystemFixture masterSystemFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterSystemFixture(masterFixture);
			if (masterSystemFixture == null)
			{
				return false;
			}
			return masterSystemFixture.MysekaiSystemFixtureType == systemFixtureType;
		}

		public static bool IsAvatarDressUpFixture(int fixtureId)
		{
			global::Sekai.ApiData.MasterMysekaiFixture masterFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixture(fixtureId);
			if (masterFixture == null)
			{
				return false;
			}
			global::Sekai.ApiData.MasterMysekaiSystemFixture masterSystemFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterSystemFixture(masterFixture);
			if (masterSystemFixture == null)
			{
				return false;
			}
			return masterSystemFixture.MysekaiSystemFixtureType == global::Sekai.MysekaiSystemFixtureType.avatar_dress_up;
		}

		public static bool IsSecretShopFixture(int fixtureId)
		{
			global::Sekai.ApiData.MasterMysekaiSystemFixture masterSystemFixtureByFixtureId = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterSystemFixtureByFixtureId(fixtureId);
			if (masterSystemFixtureByFixtureId == null)
			{
				return false;
			}
			return masterSystemFixtureByFixtureId.MysekaiSystemFixtureType == global::Sekai.MysekaiSystemFixtureType.blueprint_shop;
		}

		public static bool IsPutBase(int fixtureId)
		{
			global::Sekai.ApiData.MasterMysekaiFixture masterFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixture(fixtureId);
			if (masterFixture == null)
			{
				return false;
			}
			global::Sekai.MysekaiFixturePutType fixturePutType = masterFixture.FixturePutType;
			return ((int)(fixturePutType & global::Sekai.MysekaiFixturePutType.put_target) | (int)((uint)fixturePutType >> 2 << 2)) == 0;
		}

		public static bool IsPutTarget(int fixtureId)
		{
			global::Sekai.ApiData.MasterMysekaiFixture masterFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixture(fixtureId);
			if (masterFixture == null)
			{
				return false;
			}
			return (uint)(masterFixture.FixturePutType + -1) < 2u;
		}

		public static bool IsGimmickFixture(int fixtureId)
		{
			global::Sekai.ApiData.MasterMysekaiFixture masterFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixture(fixtureId);
			if (masterFixture == null)
			{
				return false;
			}
			global::Sekai.MysekaiFixturePlayerActionType fixturePlayerActionType = masterFixture.FixturePlayerActionType;
			return ((int)(fixturePlayerActionType & global::Sekai.MysekaiFixturePlayerActionType.loop) | (int)((uint)fixturePlayerActionType >> 2 << 2)) == 1;
		}

		public static bool IsLoopGimmickFixture(int fixtureId)
		{
			global::Sekai.ApiData.MasterMysekaiFixture masterFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixture(fixtureId);
			if (masterFixture == null)
			{
				return false;
			}
			return masterFixture.FixturePlayerActionType == global::Sekai.MysekaiFixturePlayerActionType.loop;
		}

		public static bool IsOneShotGimmickFixture(int fixtureId)
		{
			global::Sekai.ApiData.MasterMysekaiFixture masterFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixture(fixtureId);
			if (masterFixture == null)
			{
				return false;
			}
			return masterFixture.FixturePlayerActionType == global::Sekai.MysekaiFixturePlayerActionType.one_shot;
		}

		public static bool IsTimeLineFixture(int fixtureId)
		{
			global::Sekai.ApiData.MasterMysekaiFixture masterFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixture(fixtureId);
			if (masterFixture == null)
			{
				return false;
			}
			return masterFixture.FixturePlayerActionType == global::Sekai.MysekaiFixturePlayerActionType.timeline;
		}

		public static bool IsBirthDayCutSceneFixture(int fixtureId)
		{
			global::Sekai.ApiData.MasterMysekaiSystemFixture masterSystemFixtureByFixtureId = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterSystemFixtureByFixtureId(fixtureId);
			if (masterSystemFixtureByFixtureId != null)
			{
				if (masterSystemFixtureByFixtureId.MysekaiSystemFixtureType != global::Sekai.MysekaiSystemFixtureType.birthday)
				{
					return false;
				}
				int externalId = masterSystemFixtureByFixtureId.externalId;
				global::Sekai.ApiData.MasterBirthdayParty masterBirthdayParty = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterBirthdayParty(externalId);
				if (masterBirthdayParty == null)
				{
					return false;
				}
				return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiBirthdayCutSceneByExternalId(masterBirthdayParty.id) != null;
			}
			return false;
		}

		public static bool IsBirthDayFixture(int fixtureId)
		{
			global::Sekai.ApiData.MasterMysekaiSystemFixture masterSystemFixtureByFixtureId = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterSystemFixtureByFixtureId(fixtureId);
			if (masterSystemFixtureByFixtureId == null)
			{
				return false;
			}
			return masterSystemFixtureByFixtureId.MysekaiSystemFixtureType == global::Sekai.MysekaiSystemFixtureType.birthday;
		}

		public static bool IsSystemFixture(int fixtureId)
		{
			return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterSystemFixtureByFixtureId(fixtureId) != null;
		}

		public static bool IsChest(int fixtureId)
		{
			global::Sekai.ApiData.MasterMysekaiFixture masterFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixture(fixtureId);
			if (masterFixture == null)
			{
				return false;
			}
			global::Sekai.ApiData.MasterMysekaiSystemFixture masterSystemFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterSystemFixture(masterFixture);
			if (masterSystemFixture == null)
			{
				return false;
			}
			return masterSystemFixture.MysekaiSystemFixtureType == global::Sekai.MysekaiSystemFixtureType.chest;
		}

		public static bool IsWarpPointFixture(int fixtureId)
		{
			return false;
		}

		public static bool IsHomeFixture(int fixtureId)
		{
			global::Sekai.ApiData.MasterMysekaiFixture masterFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixture(fixtureId);
			if (masterFixture != null)
			{
				return IsHomeFixture(masterFixture);
			}
			return false;
		}

		public static bool IsHomeFixture(global::Sekai.ApiData.MasterMysekaiFixture masterFixture)
		{
			global::Sekai.ApiData.MasterMysekaiSystemFixture masterSystemFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterSystemFixture(masterFixture);
			if (masterSystemFixture == null)
			{
				return false;
			}
			return masterSystemFixture.MysekaiSystemFixtureType == global::Sekai.MysekaiSystemFixtureType.home;
		}

		public static bool IsFloorAppearanceFixture(int fixtureId)
		{
			global::Sekai.ApiData.MasterMysekaiFixture masterFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixture(fixtureId);
			if (masterFixture == null)
			{
				return false;
			}
			global::Sekai.MysekaiFixtureType fixtureType = masterFixture.FixtureType;
			return masterFixture.SettableLayoutType == global::Sekai.MysekaiSettableLayoutType.floor_appearance && fixtureType == global::Sekai.MysekaiFixtureType.surface_appearance;
		}

		public static bool IsWallAppearanceFixture(int fixtureId)
		{
			global::Sekai.ApiData.MasterMysekaiFixture masterFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixture(fixtureId);
			if (masterFixture == null)
			{
				return false;
			}
			global::Sekai.MysekaiFixtureType fixtureType = masterFixture.FixtureType;
			return masterFixture.SettableLayoutType == global::Sekai.MysekaiSettableLayoutType.wall_appearance && fixtureType == global::Sekai.MysekaiFixtureType.surface_appearance;
		}

		public static bool IsGateFixture(int fixtureId)
		{
			global::Sekai.ApiData.MasterMysekaiFixture masterFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixture(fixtureId);
			if (masterFixture == null)
			{
				return false;
			}
			return masterFixture.FixtureType == global::Sekai.MysekaiFixtureType.gate;
		}

		public static bool IsGateFixture(global::Sekai.ApiData.MasterMysekaiFixture masterFixture)
		{
			if (masterFixture == null)
			{
				return false;
			}
			return masterFixture.FixtureType == global::Sekai.MysekaiFixtureType.gate;
		}

		public static MysekaiFixturePlaceableFlags GetFixturePlaceableFlags(int fixtureId)
		{
			global::Sekai.ApiData.MasterMysekaiFixture masterFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixture(fixtureId);
			if (masterFixture == null)
			{
				return MysekaiFixturePlaceableFlags.None;
			}
			global::Sekai.MysekaiSettableLayoutType settableLayoutType = masterFixture.SettableLayoutType;
			global::Sekai.MysekaiSettableLayoutType mysekaiSettableLayoutType = (((settableLayoutType | global::Sekai.MysekaiSettableLayoutType.wall_appearance) == global::Sekai.MysekaiSettableLayoutType.wall_appearance) ? (settableLayoutType | global::Sekai.MysekaiSettableLayoutType.wall_appearance) : global::Sekai.MysekaiSettableLayoutType.wall);
			return (MysekaiFixturePlaceableFlags)((int)((!((settableLayoutType == global::Sekai.MysekaiSettableLayoutType.floor_appearance) | ((uint)(settableLayoutType + -1) < 2u))) ? mysekaiSettableLayoutType : (mysekaiSettableLayoutType | global::Sekai.MysekaiSettableLayoutType.rug)) | ((((uint)(settableLayoutType + -1) < 2u) ? 1 : 0) & 1));
		}

		public static MysekaiFixturePlaceableFlags GetFixturePlaceableFlags(global::Sekai.ApiData.MasterMysekaiFixture masterMysekaiFixture)
		{
			if (masterMysekaiFixture == null)
			{
				return MysekaiFixturePlaceableFlags.None;
			}
			global::Sekai.MysekaiSettableLayoutType settableLayoutType = masterMysekaiFixture.SettableLayoutType;
			global::Sekai.MysekaiSettableLayoutType mysekaiSettableLayoutType = (((settableLayoutType | global::Sekai.MysekaiSettableLayoutType.wall_appearance) == global::Sekai.MysekaiSettableLayoutType.wall_appearance) ? (settableLayoutType | global::Sekai.MysekaiSettableLayoutType.wall_appearance) : global::Sekai.MysekaiSettableLayoutType.wall);
			return (MysekaiFixturePlaceableFlags)((int)((!((settableLayoutType == global::Sekai.MysekaiSettableLayoutType.floor_appearance) | ((uint)(settableLayoutType + -1) < 2u))) ? mysekaiSettableLayoutType : (mysekaiSettableLayoutType | global::Sekai.MysekaiSettableLayoutType.rug)) | ((((uint)(settableLayoutType + -1) < 2u) ? 1 : 0) & 1));
		}

		public static bool IsCurrentFixtureMysekaiSettableSiteType(global::Sekai.ApiData.MasterMysekaiFixture masterMysekaiFixture, global::Sekai.MysekaiSiteType mysekaiSiteType)
		{
			if (masterMysekaiFixture == null)
			{
				return false;
			}
			global::Sekai.MysekaiSettableSiteType settableSiteType = masterMysekaiFixture.SettableSiteType;
			bool flag;
			if (settableSiteType != global::Sekai.MysekaiSettableSiteType.room)
			{
				if (settableSiteType != global::Sekai.MysekaiSettableSiteType.home)
				{
					if (settableSiteType == global::Sekai.MysekaiSettableSiteType.any)
					{
						return true;
					}
					return false;
				}
				flag = mysekaiSiteType != global::Sekai.MysekaiSiteType.home_site;
			}
			else
			{
				if (mysekaiSiteType == global::Sekai.MysekaiSiteType.first_floor)
				{
					return true;
				}
				flag = (uint)mysekaiSiteType >> 1 << 1 != 2;
			}
			return !flag;
		}

		public static bool CanCleanUp(int fixtureId)
		{
			if (IsGateFixture(fixtureId))
			{
				return false;
			}
			return !IsHomeFixture(fixtureId);
		}

		public static bool IsCustomFixturePhoto(int customFixtureId)
		{
			global::Sekai.ApiData.MasterMysekaiCustomFixture masterCustomFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCustomFixture(customFixtureId);
			if (masterCustomFixture == null)
			{
				return false;
			}
			return masterCustomFixture.MysekaiCustomFixtureOrnamentType == global::Sekai.MysekaiCustomFixtureOrnamentType.mysekai_photo;
		}

		public static bool IsCanvasFixture(int fixtureId)
		{
			global::Sekai.ApiData.MasterMysekaiFixture masterFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixture(fixtureId);
			if (masterFixture == null)
			{
				return false;
			}
			return masterFixture.FixtureType == global::Sekai.MysekaiFixtureType.canvas;
		}

		public static bool IsCustomFixtureCollection(int customFixtureId)
		{
			global::Sekai.ApiData.MasterMysekaiCustomFixture masterCustomFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCustomFixture(customFixtureId);
			if (masterCustomFixture == null)
			{
				return false;
			}
			return masterCustomFixture.MysekaiCustomFixtureOrnamentType == global::Sekai.MysekaiCustomFixtureOrnamentType.custom_profile_resource_collection;
		}

		public static bool IsCustomFixturePenlight(int customFixtureId)
		{
			global::Sekai.ApiData.MasterMysekaiCustomFixture masterCustomFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCustomFixture(customFixtureId);
			if (masterCustomFixture == null)
			{
				return false;
			}
			return masterCustomFixture.MysekaiCustomFixtureOrnamentType == global::Sekai.MysekaiCustomFixtureOrnamentType.penlight;
		}

		public static bool IsCustomFixtureHonor(int customFixtureId)
		{
			global::Sekai.ApiData.MasterMysekaiCustomFixture masterCustomFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCustomFixture(customFixtureId);
			if (masterCustomFixture == null)
			{
				return false;
			}
			return masterCustomFixture.MysekaiCustomFixtureOrnamentType == global::Sekai.MysekaiCustomFixtureOrnamentType.honor;
		}

		public static bool IsCustomFixtureBondsHonor(int customFixtureId)
		{
			global::Sekai.ApiData.MasterMysekaiCustomFixture masterCustomFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCustomFixture(customFixtureId);
			if (masterCustomFixture == null)
			{
				return false;
			}
			return masterCustomFixture.MysekaiCustomFixtureOrnamentType == global::Sekai.MysekaiCustomFixtureOrnamentType.bonds_honor;
		}

		public static bool IsCustomFixtureRecordJacket(int customFixtureId)
		{
			global::Sekai.ApiData.MasterMysekaiCustomFixture masterCustomFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCustomFixture(customFixtureId);
			if (masterCustomFixture == null)
			{
				return false;
			}
			return masterCustomFixture.MysekaiCustomFixtureOrnamentType == global::Sekai.MysekaiCustomFixtureOrnamentType.mysekai_music_record;
		}

		public static int GetMysekaiGateFixtureId()
		{
			return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixtures().FirstOrDefault((global::Sekai.ApiData.MasterMysekaiFixture fixture) => fixture.FixtureType == global::Sekai.MysekaiFixtureType.gate)?.id ?? 0;
		}

		public static MysekaiLayoutType GetPutLayoutType(int fixtureId)
		{
			if (IsNotPlaceFixture(fixtureId))
			{
				return MysekaiLayoutType.none;
			}
			if (IsWallSettableType(fixtureId))
			{
				return MysekaiLayoutType.wall;
			}
			if (IsRugSettableType(fixtureId))
			{
				return MysekaiLayoutType.rug;
			}
			return (!IsRoad(fixtureId)) ? MysekaiLayoutType.floor : MysekaiLayoutType.road;
		}

		public static bool IsFiltered([global::JetBrains.Annotations.NotNullAttribute] global::Sekai.ApiData.MasterMysekaiFixture masterMysekaiFixture, MysekaiFixtureFilteredData fixtureFilteredData)
		{
			if (fixtureFilteredData != null)
			{
				if (!IsNotCreated(masterMysekaiFixture, fixtureFilteredData))
				{
					return false;
				}
				if (!ContainsTag(masterMysekaiFixture, fixtureFilteredData.TagIds))
				{
					return false;
				}
				return ContainsCharacter(masterMysekaiFixture, fixtureFilteredData);
			}
			return false;
		}

		private static bool ContainsCharacter(global::Sekai.ApiData.MasterMysekaiFixture masterMysekaiFixture, MysekaiFixtureFilteredData fixtureFilteredData)
		{
			int[] unCheckedCharacterIds = fixtureFilteredData.UnCheckedCharacterIds;
			if (unCheckedCharacterIds.IsNullOrEmpty())
			{
				return true;
			}
			global::System.Collections.Generic.List<global::Sekai.Mysekai.ReactionCharacter> list = GetFixtureReactionData(masterMysekaiFixture.id)?.ReactionCharacter;
			if (list.IsNullOrEmpty())
			{
				return false;
			}
			int[] source = list.SelectMany((ReactionCharacter x) => x.CharacterUnitIds).Distinct().ToArray();
			int[] checkedCharacterIds = global::Sekai.CharacterUtility.UncheckedCharacterUnitIdsToCheckedCharacterUnitIds(unCheckedCharacterIds);
			return source.Any((int reactionCharacterId) => checkedCharacterIds.Contains(reactionCharacterId));
		}

		private static bool IsNotCreated(global::Sekai.ApiData.MasterMysekaiFixture masterMysekaiFixture, MysekaiFixtureFilteredData fixtureFilteredData)
		{
			if (fixtureFilteredData.IsNotCreatedFilter)
			{
				global::Sekai.MysekaiFixtureType fixtureType = masterMysekaiFixture.FixtureType;
				global::Sekai.UserDataManager instance = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance;
				int id = masterMysekaiFixture.id;
				if (fixtureType == global::Sekai.MysekaiFixtureType.canvas)
				{
					if (instance.GetUserMysekaiCanvas(id) == null)
					{
						return true;
					}
				}
				else if (instance.GetUserMysekaiFixture(id) == null)
				{
					return true;
				}
				return false;
			}
			return true;
		}

		public static bool ContainsTag(global::Sekai.ApiData.MasterMysekaiFixture masterMysekaiFixture, int[] tagIds)
		{
			if (tagIds.IsNullOrEmpty())
			{
				return true;
			}
			global::Sekai.ApiData.MasterMysekaiFixture masterMysekaiFixture2 = masterMysekaiFixture;
			if (masterMysekaiFixture2 == null)
			{
				return false;
			}
			if (masterMysekaiFixture2.FixtureTagIds.IsNullOrEmpty())
			{
				return false;
			}
			return tagIds.Any((int tagId) => masterMysekaiFixture.FixtureTagIds.Contains(tagId));
		}

		public static bool ContainsWord(global::Sekai.ApiData.MasterMysekaiFixture masterMysekaiFixture, string word)
		{
			if (!string.IsNullOrEmpty(word))
			{
				if (masterMysekaiFixture.name.RemoveSpace().ContainsOptions(word, global::System.Globalization.CompareOptions.IgnoreCase | global::System.Globalization.CompareOptions.IgnoreKanaType | global::System.Globalization.CompareOptions.IgnoreWidth))
				{
					return true;
				}
				return masterMysekaiFixture.pronunciation.RemoveSpace().ContainsOptions(word, global::System.Globalization.CompareOptions.IgnoreCase | global::System.Globalization.CompareOptions.IgnoreKanaType | global::System.Globalization.CompareOptions.IgnoreWidth);
			}
			return true;
		}

		public static void ShowFieldPlacementEffect(FixtureController[] fixtureControllers, bool clone = false)
		{
			if (fixtureControllers.IsNullOrEmpty())
			{
				return;
			}
			int num = fixtureControllers.Length;
			int num2 = global::UnityEngine.Vector3Int.zero.x;
			int num3 = global::UnityEngine.Vector3Int.zero.y;
			int num4 = global::UnityEngine.Vector3Int.zero.z;
			if (num < 1)
			{
				ShowFieldPutCenterEffect(fixtureControllers, global::UnityEngine.Vector3Int.zero, clone);
				return;
			}
			global::UnityEngine.Vector3Int zero = global::UnityEngine.Vector3Int.zero;
			global::UnityEngine.Vector3Int zero2 = global::UnityEngine.Vector3Int.zero;
			ulong num5 = (uint)num2 | ((ulong)(uint)num3 << 32);
			global::UnityEngine.Vector3Int vector3Int = zero2;
			global::UnityEngine.Vector3Int size = zero;
			int num6 = 0;
			FixtureController fixtureController = null;
			RoadEditPlanningDirection roadEditPlanningDirection = RoadEditPlanningDirection.None;
			long num7 = 0L;
			while (true)
			{
				FixtureController fixtureController2 = fixtureControllers[(nint)num7];
				RoadEditPlanningDirection direction = GetDirection(roadEditPlanningDirection, fixtureController, fixtureController2);
				if (roadEditPlanningDirection == RoadEditPlanningDirection.None || fixtureController == null || roadEditPlanningDirection == direction)
				{
					if ((uint)direction > 3u)
					{
						global::CP.LogUtility.LogError($"Unknown direction: {direction}");
						fixtureController2 = fixtureController;
						goto IL_0546;
					}
					int y;
					int z;
					int x;
					switch (direction)
					{
					case RoadEditPlanningDirection.Both:
						break;
					case RoadEditPlanningDirection.Vertical:
						if (fixtureController != null)
						{
							GridPosition center3 = fixtureController2.Center;
							GridPosition center4 = fixtureController.Center;
							num4 = ((center3.Z - center4.Z < 0) ? (-(center3.Z - center4.Z)) : (center3.Z - center4.Z)) + num4;
						}
						else
						{
							num4 += fixtureController2.CurrentGridSize.z;
						}
						vector3Int = new global::UnityEngine.Vector3Int(num2, num3, num4);
						roadEditPlanningDirection = RoadEditPlanningDirection.Vertical;
						goto IL_0546;
					case RoadEditPlanningDirection.Horizontal:
						if (fixtureController != null)
						{
							GridPosition center = fixtureController2.Center;
							GridPosition center2 = fixtureController.Center;
							int num8 = ((center.X - center2.X < 0) ? (-(center.X - center2.X)) : (center.X - center2.X)) + (int)(num5 & 0xFFFFFFFFL);
							num5 = (uint)(((center.X - center2.X < 0) ? (-(center.X - center2.X)) : (center.X - center2.X)) + (int)(num5 & 0xFFFFFFFFL));
							num2 = num8;
						}
						else
						{
							global::UnityEngine.Vector3Int currentGridSize = fixtureController2.CurrentGridSize;
							int num9 = (int)(num5 & 0xFFFFFFFFL) + currentGridSize.x;
							num5 = (uint)((int)(num5 & 0xFFFFFFFFL) + currentGridSize.x);
							num2 = num9;
						}
						vector3Int = new global::UnityEngine.Vector3Int(num2, num3, num4);
						roadEditPlanningDirection = RoadEditPlanningDirection.Horizontal;
						goto IL_0546;
					default:
						vector3Int = fixtureController2.CurrentGridSize;
						y = vector3Int.y;
						z = vector3Int.z;
						x = vector3Int.x;
						num5 = (uint)vector3Int.x | ((ulong)(uint)vector3Int.y << 32);
						num2 = x;
						num4 = z;
						num3 = y;
						roadEditPlanningDirection = RoadEditPlanningDirection.None;
						goto IL_0546;
					}
				}
				ShowDifferentDirectionEffect(fixtureControllers, num6, size, clone);
				return;
				IL_0546:
				if (num7 + 1L >= fixtureControllers.Length)
				{
					break;
				}
				num7++;
				fixtureController = fixtureController2;
				num6++;
				size = vector3Int;
				continue;
			}
			ShowFieldPutCenterEffect(fixtureControllers, vector3Int, clone);
		}

		private static void ShowDifferentDirectionEffect(FixtureController[] fixtureControllers, int index, global::UnityEngine.Vector3Int size, bool clone)
		{
			ShowFieldPutCenterEffect(fixtureControllers[..index], size, clone);
			ShowFieldPlacementEffect(fixtureControllers[index..], clone: true);
		}

		private static RoadEditPlanningDirection GetDirection(RoadEditPlanningDirection prevDirection, FixtureController prevFixture, FixtureController currentFixture)
		{
			if (prevFixture != null)
			{
				GridPosition center = prevFixture.Center;
				GridPosition center2 = currentFixture.Center;
				GridPosition center3 = prevFixture.Center;
				GridPosition center4 = currentFixture.Center;
				if ((byte)center.X != (byte)center2.X && (byte)center3.Z != (byte)center4.Z)
				{
					if ((uint)prevDirection < 3u)
					{
						return 3 - prevDirection;
					}
					global::CP.LogUtility.LogError($"Unknown direction: {prevDirection}");
					return RoadEditPlanningDirection.None;
				}
				return ((byte)center.X != (byte)center2.X) ? RoadEditPlanningDirection.Horizontal : (((byte)center3.Z == (byte)center4.Z) ? RoadEditPlanningDirection.Both : RoadEditPlanningDirection.Vertical);
			}
			return RoadEditPlanningDirection.None;
		}

		private static void ShowFieldPutCenterEffect(FixtureController[] fixtureControllers, global::UnityEngine.Vector3Int size, bool clone = false)
		{
			ShowFieldPutEffect(size, GetCenter(fixtureControllers), fixtureControllers.First().PutSoundId, clone);
		}

		private static global::UnityEngine.Vector3 GetCenter(FixtureController[] fixtures)
		{
			int num = fixtures.Length;
			float num2 = global::UnityEngine.Vector3.zero.y;
			float num3 = global::UnityEngine.Vector3.zero.z;
			float num4 = global::UnityEngine.Vector3.zero.x;
			if (num >= 1)
			{
				long num5 = 0L;
				int num6 = 0;
				global::UnityEngine.Vector3 globalPosition;
				while (true)
				{
					globalPosition = fixtures[(nint)num5].GlobalPosition;
					num = fixtures.Length;
					if (num6 + 1 >= num)
					{
						break;
					}
					ulong num7 = (uint)(num6 + 1);
					int num8 = num6 + 1;
					float num9 = num4 + globalPosition.x;
					float num10 = num2 + globalPosition.y;
					num3 += globalPosition.z;
					num2 = num10;
					num4 = num9;
					num6 = num8;
					num5 = (long)num7;
				}
				float num11 = num4 + globalPosition.x;
				float num12 = num2 + globalPosition.y;
				num3 += globalPosition.z;
				num2 = num12;
				num4 = num11;
				return new global::UnityEngine.Vector3
				{
					x = num4 / (float)num,
					y = num2 / (float)num,
					z = num3 / (float)num
				};
			}
			return new global::UnityEngine.Vector3
			{
				x = num4 / (float)num,
				y = num2 / (float)num,
				z = num3 / (float)num
			};
		}

		public static void ShowFieldPutEffect(global::UnityEngine.Vector3Int gridSize, global::UnityEngine.Vector3 position, int putSoundId, bool clone = false)
		{
			if (_fixturePutEffect == null)
			{
				_fixturePutEffect = global::Sekai.Mysekai.Site.FixturePutEffect.Create();
			}
			_fixturePutEffect.ShowFieldPutEffect(gridSize, position, putSoundId, clone).Forget();
		}

		public static void ShowWallPutEffect(global::UnityEngine.Vector3Int currentGridSize, global::UnityEngine.Vector3 globalPosition, Direction layoutDataDirection, int modelPutSoundId)
		{
			if (_fixturePutEffect == null)
			{
				_fixturePutEffect = global::Sekai.Mysekai.Site.FixturePutEffect.Create();
			}
			_fixturePutEffect.ShowWallPutEffect(currentGridSize, globalPosition, layoutDataDirection, modelPutSoundId).Forget();
		}

		public static string GetSurfaceAppearanceAssetBundleName(int fixtureId)
		{
			global::Sekai.ApiData.MasterMysekaiFixture masterFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixture(fixtureId);
			if (masterFixture != null)
			{
				return masterFixture.assetbundleName;
			}
			return global::Sekai.ClientConfig.Mysekai.DefaultMyRoomAssetBundleName;
		}

		public static bool IsOnOtherFixture(FixtureController targetController)
		{
			if (IsWallSettableType(targetController.FixtureId))
			{
				return false;
			}
			return targetController.GetGridPosition().Y > 0;
		}

		public static FixtureController GetUnderFixture(global::Sekai.MysekaiSiteType siteType, MysekaiLayoutType layoutType, FixtureController fixtureController)
		{
			ISiteController site = global::Sekai.Mysekai.Site.SiteManager.Instance.GetSite(siteType);
			if (site == null)
			{
				return null;
			}
			GridData gridData = site.SiteModel.GetGridData(layoutType);
			if (gridData == null)
			{
				return null;
			}
			GridPosition min = fixtureController.LayoutData.Min;
			GridPosition max = fixtureController.LayoutData.Max;
			sbyte num = min.X;
			GridPosition gridPosition = default;
			for (int num2 = num; num2 <= max.X; num2++)
			{
				for (int num3 = min.Z; num3 <= max.Z; num3++)
				{
					TileData tileData = gridData.GetTileData(new GridPosition(num2, min.Y + -1, num3));
					if (!tileData.IsNullOrEmpty && !(tileData.UId == fixtureController.UId))
					{
						FixtureController fixture = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetFixture(tileData.UId);
						if (fixture != null)
						{
							return fixture;
						}
					}
				}
			}
			return null;
		}

		public static void AdjustStackPosition(global::Sekai.MysekaiSiteType siteType, MysekaiLayoutType layoutType, FixtureController fixtureController)
		{
			if (IsPutTarget(fixtureController.FixtureId))
			{
				FixtureController underFixture = GetUnderFixture(siteType, layoutType, fixtureController);
				if (underFixture != null)
				{
					fixtureController.AdjustStackPosition(underFixture.StackHeight);
				}
			}
		}

		public static void AdjustStackPosition(FixtureController stackFixture)
		{
			if (IsPutTarget(stackFixture.FixtureId))
			{
				FixtureController fixture = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetFixture(stackFixture.GetUnderFixtureUid());
				if (fixture != null)
				{
					stackFixture.AdjustStackPosition(fixture.StackHeight);
				}
			}
		}

		public static bool HasDefaultDataFixture(int genreId)
		{
			return (genreId == 11) | ((uint)(genreId + -7) < 2u);
		}

		public static bool IsActionButtonTypeAvailable(PlayerActionButtonType actionButtonType, MysekaiUniqueID uniqueId)
		{
			if (CheckTargetSite(uniqueId))
			{
				if ((uint)actionButtonType <= 23u)
				{
					switch (actionButtonType)
					{
					default:
						return false;
					case PlayerActionButtonType.None:
						return false;
					case PlayerActionButtonType.GateInvitation:
						return CanShowGateInvitationButton();
					case PlayerActionButtonType.BirthdayCutScene:
						// SekaiMS: a birthday cake's party needs the event's server data (gather, delivery), as festival_garden does.
						return false;
					case PlayerActionButtonType.LeaveMysekai:
						return CanShowLeaveMysekaiButton();
					case PlayerActionButtonType.OpenSecretShop:
						// SekaiMS: the blueprint shop (laptop fixtures) sells for crystals through the game's servers; all is owned.
						return false;
					case PlayerActionButtonType.OpenOtherMysekai:
						// SekaiMS: single player; visiting another player's MySEKAI goes through the game's servers.
						return false;
					case PlayerActionButtonType.OpenAvatarDressUp:
						return !MysekaiTutorialManager.IsTutorial;
					case PlayerActionButtonType.ChangeActionTarget:
						return true;
					case PlayerActionButtonType.OpenMysekaiConvert:
						// SekaiMS: the converter turns materials into resource boxes over hours; everything is owned already.
						return false;
					case PlayerActionButtonType.OpenMysekaiBGMSelect:
						return CanShowBGMSelectButton();
					case PlayerActionButtonType.OpenMysekaiInfo:
						return CanShowMysekaiInfoButton();
					case PlayerActionButtonType.OpenCraftTool:
						return CanShowCraftToolButton();
					case PlayerActionButtonType.GateEdit:
						return CanShowGateEditButton();
					case PlayerActionButtonType.OpenChest:
						return CanShowChestButton();
					case PlayerActionButtonType.HouseEntry:
					case PlayerActionButtonType.GoHomeSite:
						return CanShowHouseEntryButton();
					case PlayerActionButtonType.GimmickFixture:
					case PlayerActionButtonType.TimelineFixture:
						return CanShowFixtureActionButton(uniqueId);
					case PlayerActionButtonType.Talk:
						return CanShowTalkActionButton(uniqueId);
					case (PlayerActionButtonType)4:
					case (PlayerActionButtonType)13:
					case PlayerActionButtonType.Dash:
					case PlayerActionButtonType.Sketch:
					case PlayerActionButtonType.Delivery:
						break;
					}
				}
				global::CP.LogUtility.LogError($"想定しないPlayerActionButtonType届きました({actionButtonType})");
				throw new global::System.ArgumentOutOfRangeException($"想定しないPlayerActionButtonType届きました({actionButtonType})");
			}
			return false;
		}

		private static bool CanShowBirthdayCutSceneButton(MysekaiUniqueID uniqueId)
		{
			if (!MysekaiMultiplayController.IsVisiting())
			{
				if (global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.GameStateManager>.Instance.HasContext(MysekaiContextType.Birthday))
				{
					return false;
				}
				FixtureController fixture = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetFixture(uniqueId);
				if (fixture == null)
				{
					return false;
				}
				return MysekaiBirthdayPartyUtility.IsWithinBirthdayTimeByFixtureId(fixture.FixtureId);
			}
			return false;
		}

		private static bool CheckTargetSite(MysekaiUniqueID uniqueId)
		{
			FixtureController fixture = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetFixture(uniqueId);
			if (fixture == null || fixture.LocatedSiteType == global::Sekai.Mysekai.Site.SiteManager.Instance.CurrentSiteType)
			{
				NPCAvatarPresenter nPCAvatarPresenter = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.NPCList.FirstOrDefault((NPCAvatarPresenter character) => character.UniqueID == uniqueId);
				if (nPCAvatarPresenter != null)
				{
					if (nPCAvatarPresenter.CurrentSiteType != global::Sekai.Mysekai.Site.SiteManager.Instance.CurrentSiteType)
					{
						return false;
					}
					return true;
				}
				return true;
			}
			return false;
		}

		private static bool CanShowFixtureActionButton(MysekaiUniqueID uniqueID)
		{
			FixtureController fixture = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetFixture(uniqueID);
			if (fixture != null)
			{
				if (fixture.ActionPoints.IsNullOrEmpty())
				{
					return true;
				}
				global::Sekai.Mysekai.Multi.FixturePlayerActionLocateData nearestPlayerLocatorIndex = fixture.GetNearestPlayerLocatorIndex(global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.Position, fixture.UId);
				if (!global::UnityEngine.AI.NavMesh.SamplePosition(fixture.ActionPoints[nearestPlayerLocatorIndex.index].StartLoc.transform.position, out var hit, 3f, -1))
				{
					return false;
				}
				return MoveUtility.CanNavmeshMoveTargetPosition(global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.Position, ((global::UnityEngine.AI.NavMeshHit)hit).position);
			}
			global::CP.LogUtility.LogError($"家具アクションを実行しようとしましたが家具が見つかりません. uniqueID:{uniqueID}");
			return false;
		}

		private static bool CanShowTalkActionButton(MysekaiUniqueID uniqueID)
		{
			if (CanShowTutorialTalkButton())
			{
				return global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.NPCList.FirstOrDefault((NPCAvatarPresenter npc) => npc.UniqueID == uniqueID) != null;
			}
			return false;
		}

		private static bool CanShowHouseEntryButton()
		{
			if (CanShowTutorialHouseEntryButton())
			{
				if (global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.GameStateManager>.Instance.CurrentType != GameStateType.Normal)
				{
					return false;
				}
				return CanMoveDoorActionPoint();
			}
			return false;
		}

		private static bool CanShowTutorialHouseEntryButton()
		{
			if (MysekaiTutorialManager.IsTutorial)
			{
				int sectionId = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.SectionId;
				if ((uint)(sectionId + -1) <= 9u)
				{
					switch (sectionId + -1)
					{
					case 2:
						return false;
					case 3:
						return false;
					case 9:
						if (global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.Seq != 2)
						{
							break;
						}
						return false;
					case 4:
						if (global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.Seq == 2)
						{
							return false;
						}
						return global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.Seq != 3;
					default:
						if (global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.Seq == 2)
						{
							return false;
						}
						if (global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.Seq == 3)
						{
							return false;
						}
						return global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.Seq != 4;
					case 1:
					case 5:
					case 6:
					case 7:
					case 8:
						break;
					}
				}
			}
			return true;
		}

		private static bool CanShowTutorialTalkButton()
		{
			if (MysekaiTutorialManager.IsTutorial)
			{
				if (global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.SectionId != 1)
				{
					return true;
				}
				if (global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.Seq != 4)
				{
					return true;
				}
				return false;
			}
			return true;
		}

		private static bool CanMoveDoorActionPoint()
		{
			global::Sekai.MysekaiSiteType currentSiteType = global::Sekai.Mysekai.Site.SiteManager.Instance.CurrentSiteType;
			global::UnityEngine.Transform transform;
			if (currentSiteType != global::Sekai.MysekaiSiteType.home_site)
			{
				if ((uint)(currentSiteType + -1) > 2u)
				{
					return false;
				}
				transform = global::Sekai.Mysekai.Site.SiteManager.Instance.GetSite(global::Sekai.Mysekai.Site.SiteManager.Instance.CurrentSiteType).SiteView.Room.DoorActionPoint;
			}
			else
			{
				transform = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetHouseView().InsideDoorActionPoint;
			}
			return MoveUtility.CanNavmeshMoveTargetPosition(targetPosition: transform.position, fromPosition: global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.Position, threshold: 0.03f);
		}

		private static bool CanShowChestButton()
		{
			if (MysekaiMultiplayController.IsVisiting())
			{
				return false;
			}
			return !MysekaiTutorialManager.IsTutorial;
		}

		private static bool CanShowGateEditButton()
		{
			if (CanShowTutorialGateEditButton())
			{
				return !MysekaiMultiplayController.IsVisiting();
			}
			return false;
		}

		private static bool CanShowGateInvitationButton()
		{
			if (CanShowGateEditButton())
			{
				return MysekaiGateUtility.IsValidInvitation();
			}
			return false;
		}

		private static bool CanShowTutorialGateEditButton()
		{
			if (MysekaiTutorialManager.IsTutorial)
			{
				if (global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.SectionId != 24 || global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.Seq != 3)
				{
					int sectionId = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.SectionId;
					if ((uint)(sectionId + -6) > 18u)
					{
						return false;
					}
					return ((314573u >> sectionId + -6) & 1) != 0;
				}
				return false;
			}
			return true;
		}

		private static bool CanShowLeaveMysekaiButton()
		{
			if (MysekaiTutorialManager.IsTutorial)
			{
				return false;
			}
			return MysekaiMultiplayController.IsVisiting();
		}

		private static bool CanShowTutorialLeaveMysekaiButton()
		{
			return !MysekaiTutorialManager.IsTutorial;
		}

		private static bool CanShowCraftToolButton()
		{
			if (CanShowTutorialCraftToolButton())
			{
				return !MysekaiMultiplayController.IsVisiting();
			}
			return false;
		}

		private static bool CanShowTutorialCraftToolButton()
		{
			if (MysekaiTutorialManager.IsTutorial)
			{
				return (uint)(global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.SectionId + -1) > 2u;
			}
			return true;
		}

		private static bool CanShowMysekaiInfoButton()
		{
			if (MysekaiMultiplayController.IsVisiting())
			{
				return false;
			}
			return !MysekaiTutorialManager.IsTutorial;
		}

		private static bool CanShowBGMSelectButton()
		{
			return !MysekaiMultiplayController.IsVisiting();
		}

		private static bool CanShowConvertButton()
		{
			if (MysekaiMultiplayController.IsVisiting())
			{
				return false;
			}
			return !MysekaiTutorialManager.IsTutorial;
		}

		private static bool CanShowAvatarDressUpButton()
		{
			return !MysekaiTutorialManager.IsTutorial;
		}

		private static bool CanShowSelectShopButton()
		{
			if (MysekaiMultiplayController.IsVisiting())
			{
				return false;
			}
			return !MysekaiTutorialManager.IsTutorial;
		}

		public static string GetGridSizeText(global::Sekai.ApiData.MasterMysekaiFixture masterMysekaiFixture)
		{
			global::Sekai.MysekaiSettableLayoutType settableLayoutType = masterMysekaiFixture.SettableLayoutType;
			global::Sekai.ApiData.MasterMysekaiFixture.MasterGridSize gridSize = masterMysekaiFixture.gridSize;
			object[] array;
			int num;
			string text;
			if ((uint)(settableLayoutType + -1) < 3u)
			{
				array = new object[2];
				object obj = gridSize.width;
				if (obj != null)
				{
					if (!(obj is object))
					{
						throw new global::System.ArrayTypeMismatchException();
					}
					array[0] = obj;
					num = gridSize.depth;
				}
				else
				{
					array[0] = obj;
					num = gridSize.depth;
				}
			}
			else
			{
				if (settableLayoutType != global::Sekai.MysekaiSettableLayoutType.wall)
				{
					text = null;
					return text;
				}
				array = new object[2];
				object obj3 = gridSize.width;
				if (obj3 != null)
				{
					if (!(obj3 is object))
					{
						throw new global::System.ArrayTypeMismatchException();
					}
					array[0] = obj3;
					num = gridSize.height;
				}
				else
				{
					array[0] = obj3;
					num = gridSize.height;
				}
			}
			object obj5 = num;
			if (obj5 != null && ((!array.GetType().GetElementType().IsInstanceOfType(obj5)) ? null : obj5) == null)
			{
				throw new global::System.ArrayTypeMismatchException();
			}
			array[1] = obj5;
			text = global::Sekai.WordingManager.GetFormat("FORMAT_MYSEKAI_SITE_LAYOUT_SIZE", array);
			if (masterMysekaiFixture.FixtureType == global::Sekai.MysekaiFixtureType.custom)
			{
				if (!IsCustomFixtureGridSizeVariable(masterMysekaiFixture))
				{
					return text;
				}
				text += "～";
			}
			return text;
		}

		public static string GetLayoutCostText(global::Sekai.ApiData.MasterMysekaiFixture masterFixture)
		{
			if (masterFixture != null)
			{
				return GetLayoutCostText(masterFixture.firstPutCost, masterFixture.secondPutCost);
			}
			return string.Empty;
		}

		public static string GetLayoutCostText(int firstPutCost, int secondPutCost)
		{
			if (firstPutCost <= 0 && secondPutCost <= 0)
			{
				return string.Empty;
			}
			string text;
			object[] array;
			if (secondPutCost > 0)
			{
				text = global::Sekai.WordingManager.Get("MSG_MYSEKAI_FIXTURE_PUT_COST");
				array = new object[2];
				object obj = firstPutCost;
				if (obj != null && !(obj is object))
				{
					throw new global::System.ArrayTypeMismatchException();
				}
				array[0] = obj;
				object obj2 = secondPutCost;
				if (obj2 != null)
				{
					if (!(obj2 is object))
					{
						throw new global::System.ArrayTypeMismatchException();
					}
					array[1] = obj2;
				}
				else
				{
					array[1] = obj2;
				}
			}
			else
			{
				text = global::Sekai.WordingManager.Get("MSG_MYSEKAI_FIXTURE_SINGLE_PUT_COST");
				array = new object[1];
				object obj4 = firstPutCost;
				if (obj4 != null)
				{
					if (!(obj4 is object))
					{
						throw new global::System.ArrayTypeMismatchException();
					}
					array[0] = obj4;
				}
				else
				{
					array[0] = obj4;
				}
			}
			return global::CP.TextUtility.FormatText(text, array);
		}

		private static bool IsCustomFixtureGridSizeVariable(global::Sekai.ApiData.MasterMysekaiFixture masterMysekaiFixture)
		{
			global::Sekai.ApiData.MasterMysekaiCustomFixture masterMysekaiCustomFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCustomFixtureList(masterMysekaiFixture.id).FirstOrDefault();
			if (masterMysekaiCustomFixture != null)
			{
				global::Sekai.MysekaiCustomFixtureType mysekaiCustomFixtureType = masterMysekaiCustomFixture.MysekaiCustomFixtureType;
				if (mysekaiCustomFixtureType == global::Sekai.MysekaiCustomFixtureType.collection_stage)
				{
					return masterMysekaiCustomFixture != null;
				}
				return (uint)(mysekaiCustomFixtureType + -1) < 2u;
			}
			return masterMysekaiCustomFixture != null;
		}

		public static int GetReactionCharacterCount(int fixtureId)
		{
			FixtureReactionData fixtureReactionData = GetFixtureReactionData(fixtureId);
			if (fixtureReactionData != null)
			{
				global::System.Collections.Generic.List<global::Sekai.Mysekai.ReactionCharacter> reactionCharacter = fixtureReactionData.ReactionCharacter;
				if (reactionCharacter.IsNullOrEmpty())
				{
					return 0;
				}
				return reactionCharacter.SelectMany((ReactionCharacter x) => x.CharacterUnitIds).Distinct().Count();
			}
			return 0;
		}

		public static FixtureReactionData GetFixtureReactionData(int fixtureId)
		{
			try
			{
				global::Sekai.AssetBundleLoader assetBundleLoader = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundle("mysekai/system/fixture_reaction_data");
				if (assetBundleLoader.AssetBundleLoadState == global::Sekai.AssetLoader.LoadState.Error)
				{
					global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "家具リアクションデータのアセットバンドルのロードに失敗しました. assetBundleName:mysekai/system/fixture_reaction_data");
					return null;
				}
				FixtureReactionDataSet fixtureReactionDataSet = assetBundleLoader.LoadResource<FixtureReactionDataSet>("fixture_reaction_data.asset");
				if (!(fixtureReactionDataSet == null))
				{
					global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.DisposeWaitOfFrame(assetBundleLoader);
					return fixtureReactionDataSet.FixturerRactions.FirstOrDefault((FixtureReactionData x) => x.FixtureId == fixtureId);
				}
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "家具リアクションデータのロードに失敗しました. resourceName:fixture_reaction_data.asset");
			}
			catch (global::System.Exception ex)
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"家具リアクションデータの取得に失敗しました. fixtureId:{fixtureId} error:{ex}\n{ex.StackTrace}");
				return null;
			}
			return null;
		}

		public static async global::Cysharp.Threading.Tasks.UniTask<global::Sekai.Mysekai.FixtureReactionData> GetFixtureReactionDataAsync(int fixtureId, global::System.Threading.CancellationToken token)
		{
			FixtureReactionData result;
			try
			{
				await CheckAndDownloadFixtureReactionData(token);
				global::Sekai.AssetBundleLoader assetBundleLoader = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundle("mysekai/system/fixture_reaction_data");
				if (assetBundleLoader.AssetBundleLoadState == global::Sekai.AssetLoader.LoadState.Error)
				{
					global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "家具リアクションデータのアセットバンドルのロードに失敗しました. assetBundleName:mysekai/system/fixture_reaction_data");
					result = null;
					return result;
				}
				FixtureReactionDataSet fixtureReactionDataSet = assetBundleLoader.LoadResource<FixtureReactionDataSet>("fixture_reaction_data.asset");
				if (fixtureReactionDataSet == null)
				{
					global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "家具リアクションデータのロードに失敗しました. assetBundleName:mysekai/system/fixture_reaction_data");
					result = null;
					return result;
				}
				global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.DisposeWaitOfFrame(assetBundleLoader);
				result = fixtureReactionDataSet.FixturerRactions.FirstOrDefault((FixtureReactionData x) => x.FixtureId == fixtureId);
			}
			catch (global::System.Exception ex)
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"家具リアクションデータの取得に失敗しました. fixtureId:{fixtureId} error:{ex}\n{ex.StackTrace}");
				result = null;
			}
			return result;
		}

		private static async global::System.Threading.Tasks.Task CheckAndDownloadFixtureReactionData(global::System.Threading.CancellationToken token)
		{
			if (global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.CheckNeedsDownload("mysekai/system/fixture_reaction_data"))
			{
				bool isFinished = false;
				global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.DownloadAssetBundle("mysekai/system/fixture_reaction_data", showDLIndicator: false, (global::Sekai.AssetManager.BundleElement bundleElement) =>
				{
					isFinished = true;
				});
				await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => isFinished, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, token);
			}
		}

		public static global::UnityEngine.Texture2D LoadTexture(global::Sekai.AssetBundleLoader fixtureLoader, string baseTextureName, int textureId)
		{
			return LoadTexture(fixtureLoader, $"{baseTextureName}_{textureId}");
		}

		public static global::UnityEngine.Texture2D LoadTexture(global::Sekai.AssetBundleLoader fixtureLoader, string baseTextureName)
		{
			global::UnityEngine.Texture2D texture2D = fixtureLoader.LoadResource<global::UnityEngine.Texture2D>(baseTextureName);
			bool flag = texture2D == null;
			return texture2D;
		}

		[global::JetBrains.Annotations.CanBeNullAttribute]
		public static global::UnityEngine.Texture2D LoadEmissionColorVariationTexture(global::Sekai.AssetBundleLoader fixtureLoader, string baseTextureName, int textureId)
		{
			string[] array = AdditionalTextureSuffixes[global::Sekai.Scripts.Mysekai.Fixture.Constants.AdditionalTextureConstants.AdditionalTextureType.Emission];
			global::UnityEngine.Texture2D texture2D;
			if (array.Length >= 1)
			{
				long num = 0L;
				while (true)
				{
					texture2D = LoadTexture(fixtureLoader, $"{baseTextureName}_emi_{array[(nint)num]}_{textureId}");
					if (texture2D != null)
					{
						break;
					}
					if (num + 1L < array.Length)
					{
						num++;
						continue;
					}
					texture2D = null;
					break;
				}
			}
			else
			{
				texture2D = null;
			}
			return texture2D;
		}

		public static global::System.Collections.Generic.Dictionary<global::Sekai.Scripts.Mysekai.Fixture.Constants.AdditionalTextureConstants.AdditionalTextureType, global::System.Collections.Generic.List<global::UnityEngine.Texture2D>> LoadAdditionalTextures(global::Sekai.AssetBundleLoader fixtureLoader, string baseTextureName, int textureId)
		{
			global::System.Collections.Generic.Dictionary<global::Sekai.Scripts.Mysekai.Fixture.Constants.AdditionalTextureConstants.AdditionalTextureType, global::System.Collections.Generic.List<global::UnityEngine.Texture2D>> dictionary = new global::System.Collections.Generic.Dictionary<global::Sekai.Scripts.Mysekai.Fixture.Constants.AdditionalTextureConstants.AdditionalTextureType, global::System.Collections.Generic.List<global::UnityEngine.Texture2D>>();
			global::System.Collections.Generic.List<global::UnityEngine.Texture2D> list = new global::System.Collections.Generic.List<global::UnityEngine.Texture2D>();
			list.Add(LoadEmissionColorVariationTexture(fixtureLoader, baseTextureName, textureId));
			dictionary[global::Sekai.Scripts.Mysekai.Fixture.Constants.AdditionalTextureConstants.AdditionalTextureType.Emission] = list;
			dictionary[global::Sekai.Scripts.Mysekai.Fixture.Constants.AdditionalTextureConstants.AdditionalTextureType.MultiUVScroll] = new global::System.Collections.Generic.List<global::UnityEngine.Texture2D>();
			string[] array = AdditionalTextureSuffixes[global::Sekai.Scripts.Mysekai.Fixture.Constants.AdditionalTextureConstants.AdditionalTextureType.MultiUVScroll];
			if (array.Length >= 1)
			{
				long num = 0L;
				while (true)
				{
					global::UnityEngine.Texture2D texture2D = LoadTexture(fixtureLoader, $"{baseTextureName}_{array[(nint)num]}_{textureId}");
					if (texture2D != null)
					{
						dictionary[global::Sekai.Scripts.Mysekai.Fixture.Constants.AdditionalTextureConstants.AdditionalTextureType.MultiUVScroll].Add(texture2D);
					}
					if (num + 1L >= array.Length)
					{
						break;
					}
					num++;
				}
				return dictionary;
			}
			return dictionary;
		}

		public static bool HasFixtureBonus(int fixtureId)
		{
			global::Sekai.ApiData.MasterMysekaiFixtureGameCharacterGroupPerformanceBonus[] mysekaiFixtureGameCharacterGroupPerformanceBonuses = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiFixtureGameCharacterGroupPerformanceBonuses();
			global::Sekai.ApiData.MasterMysekaiFixture masterFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixture(fixtureId);
			return mysekaiFixtureGameCharacterGroupPerformanceBonuses?.Any((global::Sekai.ApiData.MasterMysekaiFixtureGameCharacterGroupPerformanceBonus x) =>
			{
				global::Sekai.ApiData.MasterMysekaiFixture masterMysekaiFixture = masterFixture;
				int id = x.id;
				bool flag;
				int num;
				if (masterMysekaiFixture == null)
				{
					flag = false;
					num = 0;
				}
				else
				{
					int mysekaiFixtureGameCharacterGroupPerformanceBonusId = masterMysekaiFixture.mysekaiFixtureGameCharacterGroupPerformanceBonusId;
					int? num2 = null;
					num2 = mysekaiFixtureGameCharacterGroupPerformanceBonusId;
					bool hasValue = num2.HasValue;
					num = num2.GetValueOrDefault();
					flag = hasValue;
				}
				return flag && id == num;
			}) ?? false;
		}

		public static void SetWallTextureAndMaterial(global::Sekai.AssetBundleLoader loader, string assetBundleName, global::System.Collections.Generic.List<global::Sekai.Mysekai.WallView> wallViews)
		{
			global::UnityEngine.Texture2D texture2D = loader.FindAssetByPattern<global::UnityEngine.Texture2D>(loader, new global::System.Text.RegularExpressions.Regex(assetBundleName));
			if (texture2D == null)
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "テクスチャがロードできないため、壁材の見た目が変更できませんでした assetBundleName=" + assetBundleName);
				return;
			}
			foreach (WallView wallView in wallViews)
			{
				wallView.ChangeWallAppearance(texture2D, assetBundleName);
			}
		}

		public static void SetFloorTextureAndMaterial(global::Sekai.AssetBundleLoader loader, string assetBundleName, FloorView floorView)
		{
			global::UnityEngine.Texture2D texture2D = loader.FindAssetByPattern<global::UnityEngine.Texture2D>(loader, new global::System.Text.RegularExpressions.Regex(assetBundleName));
			if (texture2D == null)
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "テクスチャがロードできないため、床材の見た目が変更できませんでした assetBundleName=" + assetBundleName);
			}
			else
			{
				floorView.ChangeFloorAppearance(texture2D, assetBundleName);
			}
		}

		public static string GetFixtureThumbnailAssetBundleName(global::Sekai.ApiData.MasterMysekaiFixture fixture, int textureId)
		{
			if (IsAppearance(fixture.id))
			{
				return global::Sekai.AssetBundleNames.GetMysekaiSurfaceAppearanceThumbnail(fixture.assetbundleName);
			}
			if (fixture.FixtureType == global::Sekai.MysekaiFixtureType.plant)
			{
				return global::Sekai.AssetBundleNames.GetMysekaiFixturePlantThumbnail(fixture.assetbundleName, fixture.id, textureId);
			}
			return global::Sekai.AssetBundleNames.GetMysekaiFixtureThumbnail($"{fixture.assetbundleName}_{textureId}");
		}

		public static string GetFixtureThumbnailFileName(global::Sekai.ApiData.MasterMysekaiFixture fixture, int textureId)
		{
			if (!IsFloorAppearance(fixture.id))
			{
				if (IsWallAppearance(fixture.id))
				{
					return $"tex_{fixture.assetbundleName}_wall_appearance_{textureId}";
				}
				global::Sekai.MysekaiFixtureType fixtureType = fixture.FixtureType;
				string assetbundleName = fixture.assetbundleName;
				if (fixtureType == global::Sekai.MysekaiFixtureType.plant)
				{
					return $"{assetbundleName}_{fixture.id}_{textureId}";
				}
				return $"{assetbundleName}_{textureId}";
			}
			return $"tex_{fixture.assetbundleName}_floor_appearance_{textureId}";
		}

		public static bool IsListUncountedFixtures(int mysekaiFixtureId)
		{
			if (!IsBlock(mysekaiFixtureId))
			{
				if (IsHomeFixture(mysekaiFixtureId))
				{
					return true;
				}
				return IsGateFixture(mysekaiFixtureId);
			}
			return true;
		}

		static MysekaiFixtureUtility()
		{
			global::Sekai.MysekaiFixtureHandleType[] array = new global::Sekai.MysekaiFixtureHandleType[2];
			int num = array.Length;
			array[0] = global::Sekai.MysekaiFixtureHandleType.block;
			array[1] = global::Sekai.MysekaiFixtureHandleType.block_transparent;
			BlockMysekaiFixtureHandleTypes = array;
			AdditionalTextureSuffixes = new global::System.Collections.Generic.Dictionary<global::Sekai.Scripts.Mysekai.Fixture.Constants.AdditionalTextureConstants.AdditionalTextureType, string[]>
			{
				{
					global::Sekai.Scripts.Mysekai.Fixture.Constants.AdditionalTextureConstants.AdditionalTextureType.Emission,
					new string[3] { "always", "dark", "bright" }
				},
				{
					global::Sekai.Scripts.Mysekai.Fixture.Constants.AdditionalTextureConstants.AdditionalTextureType.MultiUVScroll,
					new string[3] { "dep1", "dep2", "dep3" }
				}
			};
			_fixturePutEffect = null;
		}
	}
}
