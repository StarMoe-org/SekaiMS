using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.ApiData;
using Sekai.Extensions;
using Sekai.Mysekai.Multi;
using Sekai.Mysekai.Service;
using Sekai.Mysekai.Timeline;
using Sekai.Service;
using UnityEngine;

namespace Sekai.Mysekai
{
	public sealed class MysekaiGateUtility
	{
		[global::System.SerializableAttribute]
		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private sealed class _003C_003Ec
		{
			public static readonly _003C_003Ec _003C_003E9 = new _003C_003Ec();

			public static global::System.Func<global::Sekai.Mysekai.MysekaiGateViewType, global::Sekai.Mysekai.MysekaiGateTabListCell.ViewData> _003C_003E9__3_0;

			public static global::System.Func<global::Sekai.ApiData.MasterMysekaiGate, bool> _003C_003E9__5_0;

			public static global::System.Func<global::Sekai.ApiData.MasterMysekaiGate, global::Sekai.Mysekai.MysekaiGateModel> _003C_003E9__5_1;

			public static global::System.Func<global::Sekai.ApiData.MasterMysekaiGate, bool> _003C_003E9__6_0;

			public static global::System.Func<global::Sekai.ApiData.MasterMysekaiGate, global::Sekai.Mysekai.MysekaiGateModel> _003C_003E9__6_1;

			public static global::System.Func<global::Sekai.ApiData.MasterMysekaiGate, bool> _003C_003E9__9_0;

			public static global::System.Func<global::Sekai.ApiData.MasterMysekaiGate, global::Sekai.Mysekai.MysekaiGateModel> _003C_003E9__9_1;

			public static global::System.Func<global::Sekai.ApiData.MasterMysekaiGate, bool> _003C_003E9__10_0;

			public static global::System.Func<global::Sekai.Mysekai.MysekaiGateMaterialGroupModel, global::Sekai.Mysekai.MysekaiGateLevelUpMaterialCell.ViewData> _003C_003E9__19_0;

			public static global::System.Func<global::Sekai.ApiData.UserMysekaiGate, bool> _003C_003E9__20_0;

			public static global::System.Func<global::Sekai.ApiData.UserMysekaiGate, bool> _003C_003E9__29_0;

			public static global::System.Func<global::Sekai.ApiData.UserMysekaiGateCharacter, bool> _003C_003E9__29_1;

			public static global::System.Func<global::Sekai.ApiData.MasterMysekaiGateSkin, global::Sekai.Mysekai.MysekaiGateSkinModel> _003C_003E9__30_0;

			public static global::System.Func<global::Sekai.Mysekai.MysekaiGateMaterialGroupModel, global::Sekai.Mysekai.MysekaiGateLevelUpMaterialCell.ViewData> _003C_003E9__32_0;

			public static global::System.Func<global::Sekai.ApiData.MasterMysekaiGateCharacterLottery, int> _003C_003E9__33_0;

			public static global::System.Func<int, int> _003C_003E9__33_1;

			public static global::System.Func<global::Sekai.Mysekai.NPCAvatarPresenter, int> _003C_003E9__55_0;

			internal MysekaiGateTabListCell.ViewData _003CCreateTabListCellViewDataArray_003Eb__3_0(MysekaiGateViewType x)
			{
				return new MysekaiGateTabListCell.ViewData(x, GetTabListCellName(x));
			}

			internal bool _003CCreateUnitListCellViewDataArray_003Eb__5_0(global::Sekai.ApiData.MasterMysekaiGate x)
			{
				return x.GateType != global::Sekai.MysekaiGateType.shuffle;
			}

			internal MysekaiGateModel _003CCreateUnitListCellViewDataArray_003Eb__5_1(global::Sekai.ApiData.MasterMysekaiGate x)
			{
				return CreateMysekaiGateModel(x.id);
			}

			internal bool _003CCreateUnitListCellViewDataArrayForTutorial_003Eb__6_0(global::Sekai.ApiData.MasterMysekaiGate x)
			{
				return x.GateType != global::Sekai.MysekaiGateType.shuffle;
			}

			internal MysekaiGateModel _003CCreateUnitListCellViewDataArrayForTutorial_003Eb__6_1(global::Sekai.ApiData.MasterMysekaiGate x)
			{
				return CreateMysekaiGateModel(x.id);
			}

			internal bool _003CCreateShuffleListCellViewDataArray_003Eb__9_0(global::Sekai.ApiData.MasterMysekaiGate x)
			{
				return x.GateType == global::Sekai.MysekaiGateType.shuffle;
			}

			internal MysekaiGateModel _003CCreateShuffleListCellViewDataArray_003Eb__9_1(global::Sekai.ApiData.MasterMysekaiGate x)
			{
				return CreateMysekaiGateModel(x.id);
			}

			internal bool _003CGetShuffleGateCharacterVisitCountRateDictionary_003Eb__10_0(global::Sekai.ApiData.MasterMysekaiGate x)
			{
				return x.GateType != global::Sekai.MysekaiGateType.shuffle;
			}

			internal MysekaiGateLevelUpMaterialCell.ViewData _003CCreateMysekaiGateUnitDetailInfoViewDataModel_003Eb__19_0(MysekaiGateMaterialGroupModel x)
			{
				return new MysekaiGateLevelUpMaterialCell.ViewData(x.UserResource, x.ResourceQuantity);
			}

			internal bool _003CGetGateModelInSetting_003Eb__20_0(global::Sekai.ApiData.UserMysekaiGate x)
			{
				return x.isSettingAtHomeSite;
			}

			internal bool _003CIsAllowedToReserve_003Eb__29_0(global::Sekai.ApiData.UserMysekaiGate x)
			{
				return x.isSettingAtHomeSite;
			}

			internal bool _003CIsAllowedToReserve_003Eb__29_1(global::Sekai.ApiData.UserMysekaiGateCharacter x)
			{
				return x.isReservation;
			}

			internal MysekaiGateSkinModel _003CCreateMysekaiGateSkinModelArray_003Eb__30_0(global::Sekai.ApiData.MasterMysekaiGateSkin x)
			{
				return CreateMysekaiGateSkinModel(x.id);
			}

			internal MysekaiGateLevelUpMaterialCell.ViewData _003CCreateMysekaiGateSkinDetailInfoViewDataModel_003Eb__32_0(MysekaiGateMaterialGroupModel x)
			{
				return new MysekaiGateLevelUpMaterialCell.ViewData(x.UserResource, x.ResourceQuantity);
			}

			internal int _003CGetVisitingGameCharacterUnitIdList_003Eb__33_0(global::Sekai.ApiData.MasterMysekaiGateCharacterLottery x)
			{
				return x.gameCharacterUnitId;
			}

			internal int _003CGetVisitingGameCharacterUnitIdList_003Eb__33_1(int x)
			{
				return x;
			}

			internal int _003CDisposeAllVisitingNPC_003Eb__55_0(NPCAvatarPresenter npc)
			{
				return npc.CharacterUnitId;
			}
		}

		private const string POST_IMAGE_NAME_FORMAT = "img_post_{0}";

		private const string POST_IMAGE_NAME_SHUFFLE = "img_post_sff";

		public static string GetPostImageName(global::Sekai.UnitType unitType, MysekaiGateViewType viewType)
		{
			if (viewType == MysekaiGateViewType.Shuffle)
			{
				return "img_post_sff";
			}
			return $"img_post_{(global::Sekai.UnitUtility.GetImageRuleName(unitType))}";
		}

		public static MysekaiGateTabListCell.ViewData[] CreateTabListCellViewDataArray()
		{
			global::System.Array values = global::System.Enum.GetValues(typeof(MysekaiGateViewType));
			MysekaiGateViewType[] array;
			if (values != null)
			{
				array = values as MysekaiGateViewType[];
				if (array == null)
				{
					throw new global::System.InvalidCastException();
				}
			}
			else
			{
				array = null;
			}
			return array.Select((MysekaiGateViewType x) => new MysekaiGateTabListCell.ViewData(x, GetTabListCellName(x))).ToArray();
		}

		public static string GetTabListCellName(MysekaiGateViewType viewType)
		{
			return global::Sekai.WordingManager.Get(viewType switch
			{
				MysekaiGateViewType.Unit => "WORD_GATE_CONTENT_UNIT", 
				MysekaiGateViewType.Shuffle => "WORD_GATE_CONTENT_SHUFFLE", 
				_ => throw new global::System.ArgumentOutOfRangeException(), 
			});
		}

		public static MysekaiGateUnitListCell.ViewData[] CreateUnitListCellViewDataArray(int defaultGateId, global::System.Action<int> onSelected)
		{
			return (from x in global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiGates()
				where x.GateType != global::Sekai.MysekaiGateType.shuffle
				select CreateMysekaiGateModel(x.id)).Select((MysekaiGateModel x) =>
			{
				int mysekaiGateId = x.MysekaiGateId;
				return new MysekaiGateUnitListCell.ViewData(isSelected: mysekaiGateId == defaultGateId, gateId: mysekaiGateId, unitType: x.UnitType, isSettingArea: x.IsSettingArea, canSelect: true, onSelected: onSelected, thumbnailAssetBundleName: global::Sekai.AssetBundleNames.GetMysekaiGateLargeThumbnailName(x.AssetBundleName), thumbnailFileName: x.AssetBundleName);
			}).ToArray();
		}

		public static MysekaiGateUnitListCell.ViewData[] CreateUnitListCellViewDataArrayForTutorial(int defaultGateId, global::System.Action<int> onSelected)
		{
			return (from x in global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiGates()
				where x.GateType != global::Sekai.MysekaiGateType.shuffle
				select CreateMysekaiGateModel(x.id)).Select((MysekaiGateModel x) =>
			{
				bool flag = CanSelectMysekaiGateForTutorial(x.UnitType);
				return new MysekaiGateUnitListCell.ViewData(x.MysekaiGateId, x.UnitType, x.IsSettingArea, flag, flag, onSelected, global::Sekai.AssetBundleNames.GetMysekaiGateLargeThumbnailName(x.AssetBundleName), x.AssetBundleName);
			}).ToArray();
		}

		private static bool CanSelectMysekaiGateForTutorial(global::Sekai.UnitType unitType)
		{
			int sectionId = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.SectionId;
			if ((uint)(sectionId + -6) > 18u)
			{
				return false;
			}
			switch (sectionId + -6)
			{
			case 1:
				return false;
			case 4:
				return false;
			case 5:
				return false;
			case 8:
				return false;
			case 9:
				return false;
			case 12:
				return false;
			case 13:
				return false;
			case 16:
				return false;
			case 17:
				return false;
			case 18:
				return true;
			case 14:
			case 15:
				return unitType == global::Sekai.UnitType.light_sound;
			case 10:
			case 11:
				return unitType == global::Sekai.UnitType.street;
			case 6:
			case 7:
				return unitType == global::Sekai.UnitType.idol;
			case 2:
			case 3:
				return unitType == global::Sekai.UnitType.school_refusal;
			default:
				return unitType == global::Sekai.UnitType.theme_park;
			}
		}

		public static bool IsShuffleGate(global::Sekai.ApiData.MasterMysekaiGate masterMysekaiGate)
		{
			return masterMysekaiGate.GateType == global::Sekai.MysekaiGateType.shuffle;
		}

		public static MysekaiGateShuffleListCell.ViewData[] CreateShuffleListCellViewDataArray(int defaultGateId, global::System.Action<int> onSelected)
		{
			bool canSelect = (byte)(sbyte)((MysekaiTutorialManager.IsTutorial ? 1u : 0u) ^ 1u) != 0;
			return (from x in global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiGates()
				where x.GateType == global::Sekai.MysekaiGateType.shuffle
				select CreateMysekaiGateModel(x.id)).Select((MysekaiGateModel x) =>
			{
				bool flag = canSelect;
				return new MysekaiGateShuffleListCell.ViewData(isSelected: flag && x.MysekaiGateId == defaultGateId, gateId: x.MysekaiGateId, gateName: x.GateName, isSettingArea: x.IsSettingArea, canSelect: flag, onSelected: onSelected, thumbnailAssetBundleName: global::Sekai.AssetBundleNames.GetMysekaiGateLargeThumbnailName(x.AssetBundleName), thumbnailFileName: x.AssetBundleName);
			}).ToArray();
		}

		public static global::System.Collections.Generic.Dictionary<int, float> GetShuffleGateCharacterVisitCountRateDictionary()
		{
			global::System.Collections.Generic.IEnumerator<global::Sekai.ApiData.MasterMysekaiGate> enumerator = (from x in global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiGates()
				where x.GateType != global::Sekai.MysekaiGateType.shuffle
				select x).GetEnumerator();
			int num = 0;
			try
			{
				while (enumerator.MoveNext())
				{
					global::Sekai.ApiData.MasterMysekaiGate current = enumerator.Current;
					int num2 = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetUserMysekaiGateById(current.id)?.mysekaiGateLevel ?? 1;
					if (num2 > num)
					{
						num = num2;
					}
				}
			}
			finally
			{
				enumerator?.Dispose();
			}
			return new global::System.Collections.Generic.Dictionary<int, float>();
		}

		public static MysekaiGateShuffleDetailInfoViewDataModel CreateMysekaiGateShuffleDetailInfoViewDataModel(MysekaiGateModel mysekaiGateModel, global::System.Action<global::Sekai.Mysekai.MysekaiGateModel> onSetupGate, global::System.Action<global::Sekai.Mysekai.MysekaiGateModel> onShowDetailGate)
		{
			return new MysekaiGateShuffleDetailInfoViewDataModel(mysekaiGateModel, onSetupGate, onShowDetailGate);
		}

		public static float GetPowerBonusRate(int mysekaiGateId, int gateLevel)
		{
			return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiGateLevel(mysekaiGateId, gateLevel)?.powerBonusRate ?? 0f;
		}

		public static global::System.Collections.Generic.Dictionary<int, float> GetCharacterVisitCountRateDictionary(int mysekaiGateId, int gateLevel)
		{
			global::Sekai.ApiData.MasterMysekaiGateLevel mysekaiGateLevel = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiGateLevel(mysekaiGateId, gateLevel);
			if (mysekaiGateLevel != null)
			{
				global::Sekai.ApiData.MasterMysekaiGateCharacterVisitCountRate masterMysekaiGateCharacterVisitCountRate = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiGateCharacterVisitCountRate(mysekaiGateLevel.mysekaiGateCharacterVisitCountRateId);
				if (masterMysekaiGateCharacterVisitCountRate == null)
				{
					return new global::System.Collections.Generic.Dictionary<int, float>();
				}
				return masterMysekaiGateCharacterVisitCountRate.CharacterVisitCountRateDictionary;
			}
			return new global::System.Collections.Generic.Dictionary<int, float>();
		}

		public static MysekaiGateSkinListCell.ViewData[] CreateSKinListCellViewDataArray(MysekaiGateModel selectedMysekaiGateModel, MysekaiGateSkinModel selectedMysekaiGateSkinModel, global::System.Action<global::Sekai.Mysekai.MysekaiGateSkinModel> onSelected)
		{
			return (from x in CreateMysekaiGateSkinModelArray(selectedMysekaiGateModel)
				select CreateSKinListCellViewData(selectedMysekaiGateModel, selectedMysekaiGateSkinModel, x, onSelected)).ToArray();
		}

		private static MysekaiGateSkinListCell.ViewData CreateSKinListCellViewData(MysekaiGateModel selectedMysekaiGateModel, MysekaiGateSkinModel selectedMysekaiGateSkinModel, MysekaiGateSkinModel mysekaiGateSkinModel, global::System.Action<global::Sekai.Mysekai.MysekaiGateSkinModel> onSelected)
		{
			MysekaiGateSkinModel mysekaiGateSkinModel2 = mysekaiGateSkinModel;
			global::Sekai.UnitType unitType = mysekaiGateSkinModel2.UnitType;
			bool isAbleToSetup = unitType == global::Sekai.UnitType.any || unitType == selectedMysekaiGateModel.UnitType;
			int mysekaiGateSkinId = mysekaiGateSkinModel2.MysekaiGateSkinId;
			return new MysekaiGateSkinListCell.ViewData(mysekaiGateSkinId, mysekaiGateSkinId == selectedMysekaiGateModel.MysekaiGateSkinId, mysekaiGateSkinId == selectedMysekaiGateSkinModel.MysekaiGateSkinId, !mysekaiGateSkinModel2.IsReleased, mysekaiGateSkinModel2.IsAbleToRelease, isAbleToSetup, () =>
			{
				onSelected?.Invoke(mysekaiGateSkinModel);
			}, global::Sekai.AssetBundleNames.GetMysekaiGateThumbnailName(mysekaiGateSkinModel.AssetBundleName), mysekaiGateSkinModel.AssetBundleName);
		}

		public static MysekaiGateModel CreateMysekaiGateModel(int mysekaiGateId)
		{
			return new MysekaiGateModel(mysekaiGateId);
		}

		public static MysekaiGateModel CreateMysekaiGateModel(global::Sekai.UnitType unitType)
		{
			return new MysekaiGateModel(unitType);
		}

		public static MysekaiGateModel CreateMysekaiGateModel(global::Sekai.ApiData.UserMysekaiGate userMysekaiGate)
		{
			return new MysekaiGateModel(userMysekaiGate);
		}

		public static MysekaiGateUnitDetailInfoViewDataModel CreateMysekaiGateUnitDetailInfoViewDataModel(MysekaiGateModel mysekaiGateModel, global::System.Action<global::Sekai.Mysekai.MysekaiGateModel> onLevelUpGate, global::System.Action<global::Sekai.Mysekai.MysekaiGateModel> onSetupGate, global::System.Action<global::Sekai.Mysekai.MysekaiGateModel> onShowDetailGate)
		{
			return new MysekaiGateUnitDetailInfoViewDataModel(mysekaiGateModel, mysekaiGateModel.MaterialGroupModels.Select((MysekaiGateMaterialGroupModel x) => new MysekaiGateLevelUpMaterialCell.ViewData(x.UserResource, x.ResourceQuantity)).ToArray(), onLevelUpGate, onSetupGate, onShowDetailGate);
		}

		public static MysekaiGateModel GetGateModelInSetting()
		{
			if (MysekaiMultiplayController.IsVisiting())
			{
				return CreateMysekaiGateModel(global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiMultiplayController>.Instance.UserMysekaiGateData);
			}
			global::Sekai.ApiData.UserMysekaiGate userMysekaiGate = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiGates.FirstOrDefault((global::Sekai.ApiData.UserMysekaiGate x) => x.isSettingAtHomeSite);
			if (userMysekaiGate != null)
			{
				return CreateMysekaiGateModel(userMysekaiGate.mysekaiGateId);
			}
			return null;
		}

		public static int GetCharacterReservationIntervalDay()
		{
			return global::System.TimeSpan.FromHours(GetCharacterReservationIntervalHour()).Days;
		}

		public static int GetCharacterReservationIntervalHour()
		{
			return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterConfigToInt("mysekai_gate_character_reservation_interval_hour");
		}

		public static int GetGateChangeIntervalDay()
		{
			return global::System.TimeSpan.FromHours(GetGateChangeIntervalHour()).Days;
		}

		public static int GetGateChangeIntervalHour()
		{
			return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterConfigToInt("mysekai_gate_change_interval_hour");
		}

		public static bool IsAllowedToChangeGate()
		{
			if (MysekaiTutorialManager.IsTutorial)
			{
				return true;
			}
			return GetChangeGateWaitingTime() <= global::System.TimeSpan.Zero;
		}

		public static global::System.TimeSpan GetChangeGateWaitingTime()
		{
			global::Sekai.ApiData.UserMysekaiGateCommonInfo userMysekaiGateCommonInfo = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiGateCommonInfo;
			if (userMysekaiGateCommonInfo != null)
			{
				return global::Sekai.TimeUtility.TimestampToDateTime(userMysekaiGateCommonInfo.lastMysekaiGateChangedAt).AddHours(GetGateChangeIntervalHour()) - global::Sekai.TimeUtility.GetCurrentTime();
			}
			return global::System.TimeSpan.Zero;
		}

		public static global::System.TimeSpan GetReserveWaitingTime()
		{
			global::Sekai.ApiData.UserMysekaiGateCommonInfo userMysekaiGateCommonInfo = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiGateCommonInfo;
			if (userMysekaiGateCommonInfo != null)
			{
				return global::Sekai.TimeUtility.TimestampToDateTime(userMysekaiGateCommonInfo.lastMysekaiGateCharacterReservedAt).AddHours(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterConfigToInt("mysekai_gate_character_reservation_interval_hour")) - global::Sekai.TimeUtility.GetCurrentTime();
			}
			return global::System.TimeSpan.Zero;
		}

		public static bool IsValidInvitation()
		{
			if (MysekaiTutorialManager.IsTutorial)
			{
				return false;
			}
			return MysekaiUtility.HasMysekaiColorfulPass();
		}

		public static bool IsAllowedToReserve()
		{
			global::Sekai.ApiData.UserMysekaiGate userMysekaiGate = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiGates.FirstOrDefault((global::Sekai.ApiData.UserMysekaiGate x) => x.isSettingAtHomeSite);
			if (userMysekaiGate != null)
			{
				global::Sekai.ApiData.UserMysekaiGateCharacter[] userMysekaiGateCharacter = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetUserMysekaiGateCharacter(userMysekaiGate.mysekaiGateId);
				if (userMysekaiGateCharacter != null)
				{
					if (!userMysekaiGateCharacter.Any((global::Sekai.ApiData.UserMysekaiGateCharacter x) => x.isReservation))
					{
						return GetReserveWaitingTime() <= global::System.TimeSpan.Zero;
					}
					return false;
				}
				return GetReserveWaitingTime() <= global::System.TimeSpan.Zero;
			}
			return false;
		}

		public static MysekaiGateSkinModel[] CreateMysekaiGateSkinModelArray(MysekaiGateModel mysekaiGateModel)
		{
			global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiGateSkinModel> list = new global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiGateSkinModel>();
			list.Add(mysekaiGateModel.GetDefaultGateSkinModel());
			list.AddRange(from x in global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiGateSkins()
				select CreateMysekaiGateSkinModel(x.id));
			return list.ToArray();
		}

		public static MysekaiGateSkinModel CreateMysekaiGateSkinModel(int mysekaiGateSkinId)
		{
			return new MysekaiGateSkinModel(mysekaiGateSkinId);
		}

		public static MysekaiGateSkinDetailInfoViewDataModel CreateMysekaiGateSkinDetailInfoViewDataModel(MysekaiGateModel mysekaiGateModel, MysekaiGateSkinModel mysekaiGateSkinModel, global::System.Action<global::Sekai.Mysekai.MysekaiGateSkinModel> onReleaseGateSkin, global::System.Action<global::Sekai.Mysekai.MysekaiGateSkinModel> onChangeGateSkin)
		{
			MysekaiGateLevelUpMaterialCell.ViewData[] releaseMaterialCellViewDataArray = mysekaiGateSkinModel.MaterialGroupModels?.Select((MysekaiGateMaterialGroupModel x) => new MysekaiGateLevelUpMaterialCell.ViewData(x.UserResource, x.ResourceQuantity)).ToArray();
			global::Sekai.UnitType unitType = mysekaiGateSkinModel.UnitType;
			string notSetupMessage;
			bool isAbleToSetup;
			if (unitType != global::Sekai.UnitType.any)
			{
				if (unitType == mysekaiGateModel.UnitType)
				{
					notSetupMessage = string.Empty;
					isAbleToSetup = true;
				}
				else
				{
					notSetupMessage = string.Format(global::Sekai.WordingManager.Get("MSG_MYSEKAI_GATE_SKIN_NOT_SETUP"), CreateMysekaiGateModel(mysekaiGateSkinModel.UnitType)?.GateName);
					isAbleToSetup = false;
				}
			}
			else
			{
				notSetupMessage = string.Empty;
				isAbleToSetup = true;
			}
			return new MysekaiGateSkinDetailInfoViewDataModel(mysekaiGateSkinModel, mysekaiGateSkinModel.IsReleased, mysekaiGateModel.MysekaiGateSkinId == mysekaiGateSkinModel.MysekaiGateSkinId, isAbleToSetup, notSetupMessage, releaseMaterialCellViewDataArray, onReleaseGateSkin, onChangeGateSkin);
		}

		public static int[] GetVisitingGameCharacterUnitIdList(int mysekaiGateId)
		{
			return (from x in global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiGateCharacterLottery(mysekaiGateId)
				select x.gameCharacterUnitId into x
				orderby x
				select x).ToArray();
		}

		public static MysekaiGateDetailDialogViewDataModel CreateMysekaiGateDetailDialogViewDataModel(MysekaiGateModel mysekaiGateModel)
		{
			if (mysekaiGateModel != null)
			{
				return new MysekaiGateDetailDialogViewDataModel(mysekaiGateModel.GateName, mysekaiGateModel.CurrentGateLevel, global::Sekai.AssetBundleNames.GetMysekaiGateLargeThumbnailName(mysekaiGateModel.AssetBundleName), mysekaiGateModel.AssetBundleName, mysekaiGateModel.UnitType, mysekaiGateModel.CharacterVisitCountRateDictionary, mysekaiGateModel.PowerBonusRate, mysekaiGateModel.IsMaxLevel, mysekaiGateModel.IsShuffleGate);
			}
			throw new global::System.ArgumentNullException("mysekaiGateModelがnullです.");
		}

		private static MysekaiGateInvitationListCell.ViewData CreateInvitationListCellViewData(MysekaiGateModel settingMysekaiGateModel, MysekaiItemModel selectedMysekaiItemModel, MysekaiItemModel mysekaiItemModel, global::System.Action onSelected)
		{
			return new MysekaiGateInvitationListCell.ViewData(inInvitation: settingMysekaiGateModel.InInvitation, isSelected: mysekaiItemModel.MysekaiItemId == selectedMysekaiItemModel.MysekaiItemId, userResource: mysekaiItemModel.UserResource, onSelected: onSelected);
		}

		public static MysekaiGateInvitationDetailInfoViewDataModel CreateMysekaiGateInvitationDetailInfoViewDataModel(MysekaiGateModel settingMysekaiGateModel, MysekaiItemModel selectedMysekaiItemModel, global::System.Action<global::Sekai.Mysekai.MysekaiGateModel, global::Sekai.Mysekai.MysekaiItemModel> onDecide)
		{
			MysekaiItemModel mysekaiItemModel = selectedMysekaiItemModel;
			if (mysekaiItemModel != null)
			{
				string mysekaiItemPreview = global::Sekai.AssetBundleNames.GetMysekaiItemPreview(mysekaiItemModel.IconAssetBundleName);
				MysekaiItemModel mysekaiItemModel2 = selectedMysekaiItemModel;
				return new MysekaiGateInvitationDetailInfoViewDataModel(inInvitation: settingMysekaiGateModel.InInvitation, mysekaiItemModel: mysekaiItemModel, thumbnailAssetBundleName: mysekaiItemPreview, thumbnailFileName: mysekaiItemModel2.IconAssetBundleName, onDecide: () =>
				{
					onDecide?.Invoke(settingMysekaiGateModel, selectedMysekaiItemModel);
				});
			}
			MysekaiGateModel mysekaiGateModel = settingMysekaiGateModel;
			string empty = string.Empty;
			return new MysekaiGateInvitationDetailInfoViewDataModel(null, empty, empty, mysekaiGateModel.InInvitation, null);
		}

		public static async global::Cysharp.Threading.Tasks.UniTask ShowSendInvitationDialog(int gameCharacterUnitId, MysekaiGateViewType viewType)
		{
			try
			{
				global::UnityEngine.GameObject gameObject = global::Sekai.AssetBundleUtility.LoadGameObject("mysekai/ui/mysekai_gate", "AnimRoot");
				if (!global::CP.GameObjectUtility.IsNull(gameObject))
				{
					MysekaiGateSendInvitationSubWindowDialog dialog = global::Sekai.ScreenManager.Instance.ShowSubWindowDialog<MysekaiGateSendInvitationSubWindowDialog>(null, null, allowCloseExternal: true, global::Sekai.DialogType.MysekaiGateSendInvitationSubWindowDialog);
					dialog.Setup(gameCharacterUnitId, gameObject, viewType);
					await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => dialog.CurrentState == global::Sekai.DialogState.Closed);
				}
			}
			finally
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.Dispose("mysekai/ui/mysekai_gate", unloadLoadedAssets: false);
			}
		}

		public static void ShowNotInvitationExpiredPassDialog(global::System.Action onClickOK)
		{
			global::Sekai.Common1ButtonDialog common1ButtonDialog = global::Sekai.ScreenManager.Instance.Show1ButtonDialog<global::Sekai.Common1ButtonDialog>(global::Sekai.DialogType.Common1ButtonDialog, "MSG_NOT_INVITATION_EXPIRED_PASS", "WORD_OK", onClickOK, global::Sekai.DisplayLayerType.Layer_Dialog, global::Sekai.DialogSize.Small);
		}

		public static void ShowNotCancelInvitationExpiredPassDialog(global::System.Action onClickOK)
		{
			global::Sekai.Common1ButtonDialog common1ButtonDialog = global::Sekai.ScreenManager.Instance.Show1ButtonDialog<global::Sekai.Common1ButtonDialog>(global::Sekai.DialogType.Common1ButtonDialog, "MSG_NOT_CANCEL_INVITATION_EXPIRED_PASS", "WORD_OK", onClickOK, global::Sekai.DisplayLayerType.Layer_Dialog, global::Sekai.DialogSize.Small);
		}

		public static void ShowSendInvitationConfirmDialog(int characterUnitId, global::System.Action onClickOK, global::System.Action onClickCancel)
		{
			global::Sekai.Common2ButtonDialog common2ButtonDialog = global::Sekai.ScreenManager.Instance.Show2ButtonDialog<global::Sekai.Common2ButtonDialog>(global::Sekai.DialogType.Common2ButtonDialog, string.Empty, "WORD_SEND", "WORD_CANCEL", onClickOK, onClickCancel, global::Sekai.DisplayLayerType.Layer_Dialog, global::Sekai.DialogSize.Small);
			global::Sekai.MasterGameCharacter masterGameCharacter = global::Sekai.CharacterUtility.GetMasterGameCharacter(global::Sekai.CharacterUtility.GetMasterCharacterId(characterUnitId));
			object[] array = new object[2];
			string text;
			if (masterGameCharacter != null)
			{
				text = masterGameCharacter.FullName;
				if (text == null)
				{
					text = null;
				}
			}
			else
			{
				text = null;
			}
			array[0] = text;
			object obj = GetCharacterReservationIntervalDay();
			if (obj != null)
			{
				array[1] = obj;
				common2ButtonDialog.SetWordingText("MSG_MYSEKAI_GATE_SEND_INVITATION_CONFIRM", array);
			}
			else
			{
				array[1] = obj;
				common2ButtonDialog.SetWordingText("MSG_MYSEKAI_GATE_SEND_INVITATION_CONFIRM", array);
			}
		}

		public static async global::Cysharp.Threading.Tasks.UniTask ShowSendInvitationCompletedDialog(int gameCharacterUnitId)
		{
			MysekaiGateSendInvitationCompletedViewDataModel viewDataModel = new MysekaiGateSendInvitationCompletedViewDataModel(gameCharacterUnitId);
			MysekaiGateSendInvitationCompletedDialog dialog = global::Sekai.ScreenManager.Instance.ShowSubWindowDialog<MysekaiGateSendInvitationCompletedDialog>(null, null, allowCloseExternal: true, global::Sekai.DialogType.MysekaiGateSendInvitationCompletedDialog);
			dialog.Setup(viewDataModel);
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => dialog.CurrentState == global::Sekai.DialogState.Closed);
		}

		public static void ShowCancelInvitationConfirmDialog(int characterUnitId, global::System.Action onClickOK, global::System.Action onClickCancel)
		{
			global::Sekai.MasterGameCharacter masterGameCharacter = global::Sekai.CharacterUtility.GetMasterGameCharacter(global::Sekai.CharacterUtility.GetMasterCharacterId(characterUnitId));
			if (masterGameCharacter != null)
			{
				global::Sekai.Common2ButtonDialog common2ButtonDialog = global::Sekai.ScreenManager.Instance.Show2ButtonDialog<global::Sekai.Common2ButtonDialog>(global::Sekai.DialogType.Common2ButtonDialog, string.Empty, "WORD_CANCEL_INVITATION", "WORD_CANCEL", onClickOK, onClickCancel, global::Sekai.DisplayLayerType.Layer_Dialog, global::Sekai.DialogSize.Small);
				object[] array = new object[1];
				string fullName = masterGameCharacter.FullName;
				if (fullName != null)
				{
					array[0] = fullName;
					common2ButtonDialog.SetWordingText("FORMAT_MSG_CONFIRM_CANCEL_INVITATION", array);
				}
				else
				{
					array[0] = fullName;
					common2ButtonDialog.SetWordingText("FORMAT_MSG_CONFIRM_CANCEL_INVITATION", array);
				}
			}
			else
			{
				global::CP.LogUtility.LogError($"キャラクターマスタが存在しません。characterUnitId: {characterUnitId}");
			}
		}

		public static void ShowCancelInvitationCompleteDialog()
		{
			global::Sekai.ScreenManager.Instance.ShowSubWindowDialog<global::Sekai.SubWindowDialog>(global::Sekai.WordingManager.Get("MSG_COMPLETE_CANCEL_INVITATION"));
		}

		public static async global::Cysharp.Threading.Tasks.UniTask<bool> ExecutePostUserMysekaiGateLevelUpApi(MysekaiGateModel mysekaiGateModel)
		{
			bool result;
			try
			{
				await new global::Sekai.Mysekai.Service.MysekaiGateLevelUpService().Execute(mysekaiGateModel);
			}
			catch (global::System.Exception ex)
			{
				if (ex is global::Sekai.Service.ServiceException)
				{
					global::CP.LogUtility.LogException(ex);
					result = false;
					return result;
				}
				throw ex;
			}
			result = true;
			return result;
		}

		public static async global::Cysharp.Threading.Tasks.UniTask<(bool, global::Sekai.ApiData.UserMysekaiGateCharacterVisitResponse)> ExecutePostUserMysekaiGateChangeApi(MysekaiGateModel mysekaiGateModel, global::System.Threading.CancellationToken ct)
		{
			global::Sekai.ApiData.UserMysekaiGateCharacterVisitResponse item2;
			bool item3;
			try
			{
				(bool, global::Sekai.ApiData.UserMysekaiGateCharacterVisitResponse) tuple = await new global::Sekai.Mysekai.Service.MysekaiGateChangeService().ExecuteAsync(mysekaiGateModel, ct);
				bool item = tuple.Item1;
				item2 = tuple.Item2;
				item3 = item;
			}
			catch (global::System.Exception ex)
			{
				if (!(ex is global::Sekai.Service.ServiceException))
				{
					throw ex;
				}
				global::CP.LogUtility.LogException(ex);
				(bool, global::Sekai.ApiData.UserMysekaiGateCharacterVisitResponse) tuple2 = (false, null);
				bool item4 = tuple2.Item1;
				item2 = tuple2.Item2;
				item3 = item4;
			}
			return new global::System.ValueTuple<bool, global::Sekai.ApiData.UserMysekaiGateCharacterVisitResponse>
			{
				Item1 = item3,
				Item2 = item2
			};
		}

		public static async global::Cysharp.Threading.Tasks.UniTask ExecutePutUserMysekaiGateSkinChangeApi(MysekaiGateSkinModel mysekaiGateSkinModel)
		{
			try
			{
				await new global::Sekai.Mysekai.Service.MysekaiGateSkinChangeService().Execute(mysekaiGateSkinModel);
			}
			catch (global::System.Exception ex)
			{
				if (ex is global::Sekai.Service.ServiceException)
				{
					global::CP.LogUtility.LogException(ex);
					return;
				}
				throw ex;
			}
		}

		public static async global::Cysharp.Threading.Tasks.UniTask ExecutePostUserMysekaiGateSkinCreateApi(MysekaiGateSkinModel mysekaiGateSkinModel)
		{
			try
			{
				await new global::Sekai.Mysekai.Service.MysekaiGateSkinCreateService().Execute(mysekaiGateSkinModel);
			}
			catch (global::System.Exception ex)
			{
				if (ex is global::Sekai.Service.ServiceException)
				{
					global::CP.LogUtility.LogException(ex);
					return;
				}
				throw ex;
			}
		}

		public static async global::Cysharp.Threading.Tasks.UniTask<global::Sekai.ApiData.UserMysekaiGateCharacterVisitResponse> ExecutePostUserMysekaiGateReserveApi(int gameCharacterUnitId)
		{
			global::Sekai.ApiData.UserMysekaiGateCharacterVisitResponse result;
			try
			{
				result = await new global::Sekai.Mysekai.Service.MysekaiGateReserveService().Execute(gameCharacterUnitId);
			}
			catch (global::System.Exception ex)
			{
				if (!(ex is global::Sekai.Service.ServiceException))
				{
					throw ex;
				}
				global::CP.LogUtility.LogException(ex);
				result = null;
			}
			return result;
		}

		public static async global::Cysharp.Threading.Tasks.UniTask<bool> ExecuteMysekaiGateReserveCancelApiAsync()
		{
			bool result;
			try
			{
				await new global::Sekai.Mysekai.Service.MysekaiGateReserveCancelService().ExecuteAsync();
			}
			catch (global::System.Exception ex)
			{
				if (ex is global::Sekai.Service.ServiceException)
				{
					global::CP.LogUtility.LogException(ex);
					result = false;
					return result;
				}
				throw ex;
			}
			result = true;
			return result;
		}

		public static async global::Cysharp.Threading.Tasks.UniTask TutorialExecutePostUserMysekaiGateChangeApi(int mysekaiGateId, global::System.Threading.CancellationToken ct)
		{
			MysekaiGateModel mysekaiGateModel = CreateMysekaiGateModel(mysekaiGateId);
			try
			{
				await new global::Sekai.Mysekai.Service.MysekaiGateChangeService().ExecuteAsync(mysekaiGateModel, ct);
			}
			catch (global::System.Exception ex)
			{
				if (ex is global::Sekai.Service.ServiceException)
				{
					global::CP.LogUtility.LogException(ex);
					global::CP.LogUtility.LogError("チュートリアル用のゲート変更に失敗しました。");
					return;
				}
				throw ex;
			}
			await SiteLayoutUtility.ChangeGate(ct);
		}

		public static async global::Cysharp.Threading.Tasks.UniTask ExecuteChangeGateProcessAsync(global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiCharacterTalkWithReadHistory> mysekaiCharacterTalkIds, global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiGateCharacter> userMysekaiGateCharacters, global::System.Threading.CancellationToken ct)
		{
			try
			{
				if (!MysekaiTutorialManager.IsTutorial)
				{
					global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room.SendAllNPCWarpAndDestroy();
					if (!(await TryShowGoHomeCutSceneAsync(default)))
					{
						DisposeAllVisitingNPC();
						global::Sekai.ScreenManager.Instance.ChangeUIScreen(global::Sekai.MenuScreenType.MysekaiHome);
					}
				}
				FadeOutLayer();
				await ChangeGateAction(ct);
				if (!MysekaiTutorialManager.IsTutorial)
				{
					StartCharacterAppearanceAsync(mysekaiCharacterTalkIds, userMysekaiGateCharacters, ct).Forget();
				}
			}
			finally
			{
				FadeInLayer();
			}
		}

		public static async global::Cysharp.Threading.Tasks.UniTask<bool> TryShowGoHomeCutSceneAsync(global::System.Threading.CancellationToken ct)
		{
			FixtureController gateFixture = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetGateFixture();
			bool result;
			if (global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.NPCList.Count != 0)
			{
				NPCAvatarPresenter nPCAvatarPresenter = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.NPCList.RandomPick();
				FieldCamera fieldCamera = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.FieldCamera;
				int characterUnitId = nPCAvatarPresenter.CharacterUnitId;
				global::UnityEngine.Camera viewCamera = fieldCamera.ViewCamera;
				int targetCharacterId = characterUnitId;
				global::Sekai.ApiData.MasterMysekaiCutScene masterMysekaiCutScene = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiCutScene(targetCharacterId, global::Sekai.MysekaiCutSceneConditionType.mysekai_character_talk_character_leave_game_character_unit_id);
				if (masterMysekaiCutScene != null)
				{
					DisposeAllVisitingNPC();
					await CutSceneExecutor.PlayAsync(new int[1] { targetCharacterId }, masterMysekaiCutScene.id, gateFixture.ViewObject.transform, useAlreadyExistCharacter: false, viewCamera, hidePlayer: true, showUI: true, () => OnStartCutSceneAsync(targetCharacterId), OnEndGoHomeCutScene);
					result = true;
					return result;
				}
			}
			result = false;
			return result;
		}

		private static global::Cysharp.Threading.Tasks.UniTask OnStartCutSceneAsync(int targetCharacterId)
		{
			foreach (NPCAvatarPresenter item in global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.NPCList.Where((NPCAvatarPresenter npc) => npc.CharacterUnitId != targetCharacterId))
			{
				item.HideAndCancelObjective();
			}
			return global::Cysharp.Threading.Tasks.UniTask.CompletedTask;
		}

		private static global::Cysharp.Threading.Tasks.UniTask OnEndGoHomeCutScene()
		{
			DisposeAllVisitingNPC();
			return global::Cysharp.Threading.Tasks.UniTask.CompletedTask;
		}

		private static void DisposeAllVisitingNPC()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room.SendNpcSpawnFlagsPayload(global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.NPCList.Select((NPCAvatarPresenter npc) => npc.CharacterUnitId).ToArray(), npcSpawnFlag: false, showsEffect: false);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room.DestroySpawnedNetworkNPCObject();
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Timeline.FixtureTimelineDataStore>.Instance.ClearNpcFixtureTimelineAll();
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.DisposeNPCAll();
		}

		private static async global::Cysharp.Threading.Tasks.UniTask StartCharacterAppearanceAsync(global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiCharacterTalkWithReadHistory> mysekaiCharacterTalkIds, global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiGateCharacter> userMysekaiGateCharacters, global::System.Threading.CancellationToken ct)
		{
			try
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTalkDataStore>.Instance.SetTalkList(mysekaiCharacterTalkIds);
				await new MysekaiGateController().SetupNpcVisitingAsync(visitingFromGate: true, userMysekaiGateCharacters, ct);
			}
			catch (global::System.Exception ex)
			{
				bool flag = ex is global::System.OperationCanceledException;
				if (!flag)
				{
				}
				if (!flag)
				{
					global::CP.LogUtility.LogException(ex);
				}
			}
		}

		public static void FadeOutLayer()
		{
			global::Sekai.ScreenManager.Instance.FadeOutLayer(global::Sekai.DisplayLayerType.Layer_UI, 0f, 0.03f);
			global::Sekai.ScreenManager.Instance.FadeOutLayer(global::Sekai.DisplayLayerType.Layer_BG, 0f, 0.03f);
			global::Sekai.ScreenManager.Instance.FadeOutLayer(global::Sekai.DisplayLayerType.Layer_Header, 0f, 0.03f);
		}

		public static void FadeInLayer()
		{
			global::Sekai.ScreenManager.Instance.FadeInLayer(global::Sekai.DisplayLayerType.Layer_UI, 0f, 0.03f);
			global::Sekai.ScreenManager.Instance.FadeInLayer(global::Sekai.DisplayLayerType.Layer_BG, 0f, 0.03f);
			global::Sekai.ScreenManager.Instance.FadeInLayer(global::Sekai.DisplayLayerType.Layer_Header, 0f, 0.03f);
		}

		public static async global::Cysharp.Threading.Tasks.UniTask ChangeGateAction(global::System.Threading.CancellationToken ct)
		{
			global::Sekai.ScreenManager.Instance.BackUIScreen();
			await SiteLayoutUtility.ChangeGate(ct);
			await global::Cysharp.Threading.Tasks.UniTask.Delay(global::System.TimeSpan.FromSeconds(1.0), ignoreTimeScale: false, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, ct);
		}

		public static bool IsVisitingCharacterFromGate()
		{
			return MysekaiGateController.IsVisitingCharacterFromGate;
		}
	}
}
