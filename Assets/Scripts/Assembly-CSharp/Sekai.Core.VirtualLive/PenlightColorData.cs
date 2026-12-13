using CP;
using Sekai.ApiData;
using UnityEngine;
using UnityEngine.U2D;

namespace Sekai.Core.VirtualLive
{
	public struct PenlightColorData
	{
		private const string CharacterIconAtlasName = "CharacterIconAtlas";

		private const string PenlightIconAtlasName = "IconPenlightAtlas";

		private const string UnitIconAtlasName = "LiveUnitIconAtlas";

		private const string CharacterSmallIconAtlasPath = "Common/Atlas/CharacterSmallIconAtlas";

		private const string PenlightIconAtlasPath = "Common/Atlas/PenlightIconAtlas";

		private const string VirtualLiveAtlasPath = "Common/Atlas/VirtualLiveAtlas";

		public static readonly PenlightColorData OffMode;

		public static readonly PenlightColorData Piapro;

		public readonly global::UnityEngine.U2D.SpriteAtlas PenlightIconAtlas;

		public readonly global::UnityEngine.U2D.SpriteAtlas SpriteAtlas;

		public global::Sekai.MasterPenlightColorModel MasterPenlightColor { get; private set; }

		public global::Sekai.MasterSubGameCharacterPenlightColorModel SubGameCharacterPenlightColor { get; private set; }

		public bool ExistMasterPenlightColor
		{
			get
			{
				if (MasterPenlightColor != null)
				{
					return MasterPenlightColor.IsExist;
				}
				return false;
			}
		}

		public bool ExistSubGameCharacterPenlightColor
		{
			get
			{
				if (SubGameCharacterPenlightColor != null)
				{
					return SubGameCharacterPenlightColor.IsExist;
				}
				return false;
			}
		}

		public string IconImageName { get; }

		public string PenlightIconImageName { get; }

		public int Id { get; private set; }

		public bool IsOff { get; private set; }

		public PenlightColorData(global::Sekai.MasterPenlightColorModel masterPenlightColor, global::Sekai.MasterSubGameCharacterPenlightColorModel subGameCharacterPenlightColor)
		{
			this = default;
			IconImageName = "";
			PenlightIconImageName = "";
			PenlightIconAtlas = global::UnityEngine.Resources.Load<global::UnityEngine.U2D.SpriteAtlas>("Common/Atlas/PenlightIconAtlas");
			if (masterPenlightColor != null && masterPenlightColor.IsExist)
			{
				Id = masterPenlightColor.Id;
				MasterPenlightColor = masterPenlightColor;
				IsOff = Id == -1;
				SubGameCharacterPenlightColor = new global::Sekai.MasterSubGameCharacterPenlightColorModel(null);
				IconImageName = MasterPenlightColor.SmallIconName;
				PenlightIconImageName = masterPenlightColor.PenlightIconName;
				SpriteAtlas = global::UnityEngine.Resources.Load<global::UnityEngine.U2D.SpriteAtlas>((MasterPenlightColor.CharacterId != 0) ? "Common/Atlas/CharacterSmallIconAtlas" : "Common/Atlas/VirtualLiveAtlas");
				return;
			}
			global::Sekai.MasterSubGameCharacterPenlightColorModel masterSubGameCharacterPenlightColorModel = subGameCharacterPenlightColor;
			if (masterSubGameCharacterPenlightColorModel != null && masterSubGameCharacterPenlightColorModel.IsExist)
			{
				Id = subGameCharacterPenlightColor.Id;
				SubGameCharacterPenlightColor = subGameCharacterPenlightColor;
				IsOff = Id == -1;
				MasterPenlightColor = new global::Sekai.MasterPenlightColorModel(null);
				IconImageName = SubGameCharacterPenlightColor.SmallIconName;
				PenlightIconImageName = SubGameCharacterPenlightColor.PenlightIconName;
				global::Sekai.MasterSubGameCharacterPenlightColorModel masterSubGameCharacterPenlightColorModel2 = subGameCharacterPenlightColor;
				if (masterSubGameCharacterPenlightColorModel2.CellType == global::Sekai.VirtualLivePenlightSelector.SubGameCharacterCellType.child)
				{
					global::Sekai.Character2DModel character2DModel = new global::Sekai.Character2DModel((masterSubGameCharacterPenlightColorModel2.Character2dId == 0) ? global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterSubGameCharacterPenlightColors().First((global::Sekai.ApiData.MasterSubGameCharacterPenlightColor color) =>
					{
						global::Sekai.MasterSubGameCharacterPenlightColorModel masterSubGameCharacterPenlightColorModel3 = subGameCharacterPenlightColor;
						return color.penlightColorDisplayPositionTypeId == masterSubGameCharacterPenlightColorModel3.PenlightColorDisplayPositionTypeId && color.character2dId != 0;
					}).character2dId : subGameCharacterPenlightColor.Character2dId);
					if (character2DModel.Exist)
					{
						SpriteAtlas = global::Sekai.AssetBundleUtility.LoadAsset<global::UnityEngine.U2D.SpriteAtlas>(global::Sekai.AssetBundleNames.GetUIPartsCharacterIconAssetBundleName(character2DModel.CharacterIconAssetBundleName), "CharacterIconAtlas");
						PenlightIconAtlas = global::Sekai.AssetBundleUtility.LoadAsset<global::UnityEngine.U2D.SpriteAtlas>("virtual_live/icon_penlight_atlas", "IconPenlightAtlas");
						return;
					}
					global::CP.LogUtility.LogError("Character2DModelがnullです");
					Id = 0;
					MasterPenlightColor = new global::Sekai.MasterPenlightColorModel(null);
					SubGameCharacterPenlightColor = new global::Sekai.MasterSubGameCharacterPenlightColorModel(null);
					IsOff = true;
					SpriteAtlas = new global::UnityEngine.U2D.SpriteAtlas();
				}
				else
				{
					SpriteAtlas = global::Sekai.AssetBundleUtility.LoadAsset<global::UnityEngine.U2D.SpriteAtlas>("virtual_live/live_unit_icon_atlas", "LiveUnitIconAtlas");
					PenlightIconAtlas = global::Sekai.AssetBundleUtility.LoadAsset<global::UnityEngine.U2D.SpriteAtlas>("virtual_live/icon_penlight_atlas", "IconPenlightAtlas");
				}
			}
			else
			{
				Id = 0;
				MasterPenlightColor = new global::Sekai.MasterPenlightColorModel(null);
				SubGameCharacterPenlightColor = new global::Sekai.MasterSubGameCharacterPenlightColorModel(null);
				IsOff = true;
				SpriteAtlas = new global::UnityEngine.U2D.SpriteAtlas();
			}
		}

		public static PenlightColorData GetRandom(global::Sekai.UnitType unitType = global::Sekai.UnitType.piapro)
		{
			global::Sekai.MasterPenlightColorModel masterPenlightColor = new global::Sekai.MasterPenlightColorModel(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetRandomMasterPenlightColor(unitType));
			PenlightColorData penlightColorData = default;
			return new PenlightColorData(masterPenlightColor, null);
		}

		public void Build(int penlightColorId, int subGameCharacterPenlightColorId)
		{
			global::Sekai.MasterPenlightColor masterPenlightColor;
			if (penlightColorId > 0 || subGameCharacterPenlightColorId >= 1)
			{
				if (penlightColorId != 0)
				{
					masterPenlightColor = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterPenlightColor(penlightColorId);
					if (subGameCharacterPenlightColorId != 0)
					{
						goto IL_00d8;
					}
					if (masterPenlightColor != null)
					{
						goto IL_010a;
					}
				}
				else if (subGameCharacterPenlightColorId != 0)
				{
					masterPenlightColor = null;
					goto IL_00d8;
				}
			}
			goto IL_01b6;
			IL_00d8:
			global::Sekai.ApiData.MasterSubGameCharacterPenlightColor subGameCharacterPenlightColor = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetSubGameCharacterPenlightColor(subGameCharacterPenlightColorId);
			if (masterPenlightColor != null)
			{
				goto IL_010a;
			}
			bool flag;
			if (subGameCharacterPenlightColor != null)
			{
				Id = subGameCharacterPenlightColor.id;
				MasterPenlightColor = null;
				SubGameCharacterPenlightColor = new global::Sekai.MasterSubGameCharacterPenlightColorModel(subGameCharacterPenlightColor);
				flag = false;
				IsOff = flag;
				return;
			}
			IL_01b6:
			Id = OffMode.Id;
			MasterPenlightColor = OffMode.MasterPenlightColor;
			SubGameCharacterPenlightColor = null;
			flag = OffMode.IsOff;
			IsOff = flag;
			return;
			IL_010a:
			Id = masterPenlightColor.id;
			MasterPenlightColor = new global::Sekai.MasterPenlightColorModel(masterPenlightColor);
			SubGameCharacterPenlightColor = null;
			flag = false;
			IsOff = flag;
			return;
		}

		static PenlightColorData()
		{
			global::Sekai.MasterPenlightColorModel masterPenlightColorModel = global::Sekai.MasterPenlightColorModel.CreateDummyModel(-1, "#445566");
			global::Sekai.MasterSubGameCharacterPenlightColorModel masterSubGameCharacterPenlightColorModel = global::Sekai.MasterSubGameCharacterPenlightColorModel.CreateDummyModel(-1, "#445566");
			OffMode = new PenlightColorData
			{
				MasterPenlightColor = masterPenlightColorModel,
				SubGameCharacterPenlightColor = masterSubGameCharacterPenlightColorModel,
				Id = -1,
				IsOff = true
			};
			global::Sekai.MasterPenlightColorModel masterPenlightColorModel2 = global::Sekai.MasterPenlightColorModel.CreateDummyModel(1, "#FFFFFF", global::Sekai.UnitType.piapro);
			Piapro = new PenlightColorData
			{
				MasterPenlightColor = masterPenlightColorModel2,
				Id = 1
			};
		}
	}
}
