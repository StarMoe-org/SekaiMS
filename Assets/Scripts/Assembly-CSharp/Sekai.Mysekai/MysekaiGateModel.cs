using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CP;
using Sekai.ApiData;
using Sekai.Extensions;
using UnityEngine;

namespace Sekai.Mysekai
{
	public sealed class MysekaiGateModel
	{
		[global::System.SerializableAttribute]
		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private sealed class _003C_003Ec
		{
			public static readonly _003C_003Ec _003C_003E9 = new _003C_003Ec();

			public static global::System.Func<global::Sekai.ApiData.MasterMysekaiGateLevel, int> _003C_003E9__106_0;

			public static global::System.Func<global::Sekai.Mysekai.MysekaiGateMaterialGroupModel, bool> _003C_003E9__107_0;

			public static global::System.Func<global::System.Collections.Generic.KeyValuePair<int, float>, float> _003C_003E9__108_2;

			public static global::System.Func<global::Sekai.ApiData.MasterMysekaiGateCharacterLottery, int> _003C_003E9__108_3;

			public static global::System.Func<global::Sekai.ApiData.MasterMysekaiGateCharacterLottery, int> _003C_003E9__108_1;

			public static global::System.Func<global::Sekai.ApiData.MasterMysekaiGateMaterialGroup, global::Sekai.Mysekai.MysekaiGateMaterialGroupModel> _003C_003E9__111_0;

			public static global::System.Func<global::Sekai.ApiData.UserMysekaiGateCharacter, bool> _003C_003E9__112_0;

			internal int _003CInitializeGateLevelProperties_003Eb__106_0(global::Sekai.ApiData.MasterMysekaiGateLevel x)
			{
				return x.level;
			}

			internal bool _003CInitializeMaterialProperties_003Eb__107_0(MysekaiGateMaterialGroupModel x)
			{
				return x.IsMeetRequiredCount;
			}

			internal float _003CInitializeVisitCharacterProperties_003Eb__108_2(global::System.Collections.Generic.KeyValuePair<int, float> x)
			{
				return x.Value;
			}

			internal int _003CInitializeVisitCharacterProperties_003Eb__108_3(global::Sekai.ApiData.MasterMysekaiGateCharacterLottery x)
			{
				return x.gameCharacterUnitId;
			}

			internal int _003CInitializeVisitCharacterProperties_003Eb__108_1(global::Sekai.ApiData.MasterMysekaiGateCharacterLottery x)
			{
				return x.gameCharacterUnitId;
			}

			internal MysekaiGateMaterialGroupModel _003CSetupMaterialGroupModels_003Eb__111_0(global::Sekai.ApiData.MasterMysekaiGateMaterialGroup x)
			{
				return new MysekaiGateMaterialGroupModel(x.id);
			}

			internal bool _003CSetupInInvitation_003Eb__112_0(global::Sekai.ApiData.UserMysekaiGateCharacter x)
			{
				return x.isReservation;
			}
		}

		private float _putTime;

		private global::Sekai.ApiData.UserMysekaiGate UserMysekaiGate { get; set; }

		private global::Sekai.ApiData.MasterMysekaiGate MasterMysekaiGate { get; }

		public int MysekaiGateId { get; private set; }

		public string GateName { get; private set; }

		public global::Sekai.UnitType UnitType { get; private set; }

		public bool IsSettingArea { get; private set; }

		public int CurrentGateLevel { get; private set; }

		public int NextGateLevel { get; private set; }

		public int MaxGateLevel { get; private set; }

		public MysekaiGateMaterialGroupModel[] MaterialGroupModels { get; private set; }

		public bool IsEnoughMaterial { get; private set; }

		public bool IsAbleToLevelUp { get; private set; }

		public bool IsMaxLevel { get; private set; }

		public int VisitCharacterCount { get; private set; }

		public global::System.Collections.Generic.Dictionary<int, float> CharacterVisitCountRateDictionary { get; private set; }

		public int[] VisitGameCharacterUnitIdArray { get; private set; }

		public string AssetBundleName { get; private set; }

		public int MysekaiGateSkinId { get; private set; }

		public bool InInvitation => GameCharacterUnitIdInInvitation > 0;

		public int GameCharacterUnitIdInInvitation { get; private set; }

		public MysekaiGateSkinModel MysekaiGateSkinModel { get; private set; }

		public bool HasSetupOnce { get; private set; }

		public bool HasLevel { get; private set; }

		public float PowerBonusRate { get; private set; }

		public bool IsShuffleGate { get; private set; }

		public MysekaiGateModel(int mysekaiGateId)
		{
			_putTime = global::UnityEngine.Time.time;
			MasterMysekaiGate = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiGateById(mysekaiGateId);
			SetupMasterData();
			SetupUserData();
		}

		public MysekaiGateModel(global::Sekai.UnitType unitType)
		{
			MasterMysekaiGate = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiGateByUnitType(unitType);
			SetupMasterData();
			SetupUserData();
		}

		public MysekaiGateModel(global::Sekai.ApiData.UserMysekaiGate userMysekaiGate)
		{
			_putTime = global::UnityEngine.Time.time;
			MasterMysekaiGate = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiGateById(userMysekaiGate.mysekaiGateId);
			SetupMasterData();
			UserMysekaiGate = userMysekaiGate;
			InitializeAllProperties();
		}

		private void SetupMasterData()
		{
			global::Sekai.ApiData.MasterMysekaiGate masterMysekaiGate = MasterMysekaiGate;
			MysekaiGateId = masterMysekaiGate.id;
			GateName = masterMysekaiGate.name;
			global::Sekai.ApiData.MasterMysekaiGate masterMysekaiGate2 = MasterMysekaiGate;
			UnitType = masterMysekaiGate2.UnitType;
			IsShuffleGate = MysekaiGateUtility.IsShuffleGate(masterMysekaiGate2);
			global::Sekai.ApiData.MasterMysekaiGateLevel[] mysekaiGateLevels = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiGateLevels(MysekaiGateId);
			HasLevel = mysekaiGateLevels != null && mysekaiGateLevels.Length != 0;
		}

		public void SetupUserData(global::Sekai.ApiData.UserMysekaiGate userMysekaiGate)
		{
			UserMysekaiGate = userMysekaiGate;
			InitializeAllProperties();
		}

		public void SetupUserData()
		{
			UserMysekaiGate = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetUserMysekaiGateById(MysekaiGateId);
			InitializeAllProperties();
		}

		private void InitializeAllProperties()
		{
			global::Sekai.ApiData.UserMysekaiGate userMysekaiGate = UserMysekaiGate;
			HasSetupOnce = userMysekaiGate != null;
			bool flag = userMysekaiGate != null && userMysekaiGate.isSettingAtHomeSite;
			bool flag2 = HasLevel;
			IsSettingArea = flag;
			if (flag2)
			{
				InitializeGateLevelProperties();
				InitializeMaterialProperties();
			}
			else
			{
				InitializeLevellessDefaults();
			}
			InitializeVisitCharacterProperties();
			InitializeSkinProperties();
			SetupInInvitation();
		}

		private void InitializeBasicProperties()
		{
			global::Sekai.ApiData.UserMysekaiGate userMysekaiGate = UserMysekaiGate;
			HasSetupOnce = userMysekaiGate != null;
			IsSettingArea = userMysekaiGate != null && userMysekaiGate.isSettingAtHomeSite;
		}

		private void InitializeGateLevelProperties()
		{
			global::Sekai.ApiData.MasterMysekaiGateLevel[] mysekaiGateLevels = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiGateLevels(MysekaiGateId);
			float num;
			if (mysekaiGateLevels.IsNullOrEmpty())
			{
				MaxGateLevel = 1;
				CurrentGateLevel = 1;
				NextGateLevel = 1;
				IsMaxLevel = true;
				num = 0f;
			}
			else
			{
				int num2 = mysekaiGateLevels.Max((global::Sekai.ApiData.MasterMysekaiGateLevel x) => x.level);
				global::Sekai.ApiData.UserMysekaiGate userMysekaiGate = UserMysekaiGate;
				MaxGateLevel = num2;
				int num3 = global::System.Math.Min((CurrentGateLevel = userMysekaiGate?.mysekaiGateLevel ?? 1) + 1, num2);
				int num4 = CurrentGateLevel;
				int num5 = MaxGateLevel;
				NextGateLevel = num3;
				int mysekaiGateId = MysekaiGateId;
				IsMaxLevel = num4 >= num5;
				num = MysekaiGateUtility.GetPowerBonusRate(mysekaiGateId, num4);
			}
			PowerBonusRate = num;
		}

		private void InitializeMaterialProperties()
		{
			global::Sekai.ApiData.MasterMysekaiGateLevel masterMysekaiGateLevel = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiGateLevel(gateLevel: NextGateLevel, mysekaiGateId: MysekaiGateId);
			bool flag2;
			if (masterMysekaiGateLevel != null)
			{
				SetupMaterialGroupModels(masterMysekaiGateLevel);
				bool flag = MaterialGroupModels.All((MysekaiGateMaterialGroupModel x) => x.IsMeetRequiredCount);
				flag2 = HasSetupOnce;
				IsEnoughMaterial = flag;
				if (flag2)
				{
					flag2 = !IsMaxLevel && flag;
				}
			}
			else
			{
				MaterialGroupModels = global::System.Array.Empty<MysekaiGateMaterialGroupModel>();
				IsEnoughMaterial = true;
				flag2 = false;
			}
			IsAbleToLevelUp = flag2;
		}

		private void InitializeVisitCharacterProperties()
		{
			global::System.Func<global::Sekai.ApiData.MasterMysekaiGateCharacterLottery, int> func;
			global::System.Collections.Generic.IEnumerable<global::Sekai.ApiData.MasterMysekaiGateCharacterLottery> source;
			if (IsShuffleGate)
			{
				CharacterVisitCountRateDictionary = MysekaiGateUtility.GetShuffleGateCharacterVisitCountRateDictionary();
				VisitCharacterCount = ((CharacterVisitCountRateDictionary.Count >= 1) ? CharacterVisitCountRateDictionary.OrderByDescending((global::System.Collections.Generic.KeyValuePair<int, float> x) => x.Value).First().Key : 0);
				global::Sekai.ApiData.MasterMysekaiGateCharacterLottery[] masterMysekaiGateCharacterLottery = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiGateCharacterLottery(MysekaiGateId);
				func = (global::Sekai.ApiData.MasterMysekaiGateCharacterLottery x) => x.gameCharacterUnitId;
				source = masterMysekaiGateCharacterLottery;
			}
			else
			{
				if (!HasLevel)
				{
					return;
				}
				global::Sekai.ApiData.MasterMysekaiGateLevel masterMysekaiGateLevel = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiGateLevel(gateLevel: NextGateLevel, mysekaiGateId: MysekaiGateId);
				int visitCharacterCount = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiGateCharacterVisitCountRate(masterMysekaiGateLevel.mysekaiGateCharacterVisitCountRateId).VisitCharacterCount;
				int mysekaiGateId = MysekaiGateId;
				int gateLevel = CurrentGateLevel;
				VisitCharacterCount = visitCharacterCount;
				CharacterVisitCountRateDictionary = MysekaiGateUtility.GetCharacterVisitCountRateDictionary(mysekaiGateId, gateLevel);
				source = from x in global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiGateCharacterLottery(MysekaiGateId)
					where x.visitableMysekaiGateLevel <= CurrentGateLevel
					select x;
				func = (global::Sekai.ApiData.MasterMysekaiGateCharacterLottery x) => x.gameCharacterUnitId;
			}
			VisitGameCharacterUnitIdArray = source.Select(func).ToArray();
		}

		private void InitializeLevellessDefaults()
		{
			MaxGateLevel = 0;
			CurrentGateLevel = 0;
			NextGateLevel = 0;
			IsEnoughMaterial = false;
			IsAbleToLevelUp = false;
			PowerBonusRate = 0f;
			IsMaxLevel = true;
			VisitCharacterCount = 0;
			MaterialGroupModels = global::System.Array.Empty<MysekaiGateMaterialGroupModel>();
			CharacterVisitCountRateDictionary = new global::System.Collections.Generic.Dictionary<int, float>();
			VisitGameCharacterUnitIdArray = global::System.Array.Empty<int>();
		}

		private void InitializeSkinProperties()
		{
			MysekaiGateSkinModel mysekaiGateSkinModel;
			if (IsShuffleGate)
			{
				MysekaiGateSkinId = 0;
				MysekaiGateSkinModel = GetDefaultGateSkinModel();
				mysekaiGateSkinModel = MysekaiGateSkinModel;
			}
			else
			{
				global::Sekai.ApiData.UserMysekaiGate userMysekaiGate = UserMysekaiGate;
				MysekaiGateSkinModel mysekaiGateSkinModel2;
				if (userMysekaiGate != null)
				{
					int num = (MysekaiGateSkinId = userMysekaiGate.mysekaiGateSkinId);
					mysekaiGateSkinModel2 = ((num > 0) ? new MysekaiGateSkinModel(num) : GetDefaultGateSkinModel());
				}
				else
				{
					MysekaiGateSkinId = 0;
					mysekaiGateSkinModel2 = GetDefaultGateSkinModel();
				}
				MysekaiGateSkinModel = mysekaiGateSkinModel2;
				mysekaiGateSkinModel = MysekaiGateSkinModel;
			}
			AssetBundleName = mysekaiGateSkinModel.AssetBundleName;
		}

		private void SetupMaterialGroupModels(global::Sekai.ApiData.MasterMysekaiGateLevel mysekaiGateLevel)
		{
			if (!IsMaxLevel)
			{
				try
				{
					MaterialGroupModels = (from x in global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiGateMaterialGroups(mysekaiGateLevel.mysekaiGateMaterialGroupId)
						select new MysekaiGateMaterialGroupModel(x.id)).ToArray();
					return;
				}
				catch (global::System.Exception exception)
				{
					global::CP.LogUtility.LogException(exception);
				}
			}
			MaterialGroupModels = global::System.Array.Empty<MysekaiGateMaterialGroupModel>();
		}

		private void SetupInInvitation()
		{
			if (!HasSetupOnce)
			{
				return;
			}
			global::Sekai.ApiData.UserMysekaiGateCharacter[] userMysekaiGateCharacter = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetUserMysekaiGateCharacter(MysekaiGateId);
			if (userMysekaiGateCharacter != null)
			{
				global::Sekai.ApiData.UserMysekaiGateCharacter userMysekaiGateCharacter2 = userMysekaiGateCharacter.FirstOrDefault((global::Sekai.ApiData.UserMysekaiGateCharacter x) => x.isReservation);
				if (userMysekaiGateCharacter2 != null)
				{
					GameCharacterUnitIdInInvitation = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiGameCharacterUnitGroup(userMysekaiGateCharacter2.mysekaiGameCharacterUnitGroupId)?.GameCharacterUnitIds.FirstOrDefault() ?? 0;
				}
			}
		}

		public MysekaiGateSkinModel GetDefaultGateSkinModel()
		{
			return new MysekaiGateSkinModel(MasterMysekaiGate);
		}

		public float GetElapsedTime()
		{
			return global::UnityEngine.Time.time - _putTime;
		}

		public void ResetPutTime()
		{
			_putTime = global::UnityEngine.Time.time;
		}
	}
}
