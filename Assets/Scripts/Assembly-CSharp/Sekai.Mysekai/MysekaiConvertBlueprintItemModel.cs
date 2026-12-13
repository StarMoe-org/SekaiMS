using System;
using CP;
using Sekai.ApiData;

namespace Sekai.Mysekai
{
	public sealed class MysekaiConvertBlueprintItemModel : MysekaiConvertItemModelBase
	{
		public readonly (string, string) ThumbnailAssetBundleName;

		public readonly global::Sekai.MysekaiConvertItemObtainMysekaiBlueprintType ObtainMysekaiBlueprintType;

		private readonly global::Sekai.ApiData.MasterMysekaiConvertItemObtainMysekaiBlueprint _masterMysekaiConvertItemObtainMysekaiBlueprint;

		public bool IsRandomBox
		{
			get
			{
				global::Sekai.MysekaiConvertItemObtainMysekaiBlueprintType obtainMysekaiBlueprintType = ObtainMysekaiBlueprintType;
				if (obtainMysekaiBlueprintType != global::Sekai.MysekaiConvertItemObtainMysekaiBlueprintType.random)
				{
					return obtainMysekaiBlueprintType == global::Sekai.MysekaiConvertItemObtainMysekaiBlueprintType.mysekai_fixture_main_genre_choice;
				}
				return true;
			}
		}

		public bool IsWhiteBlueprint => ObtainMysekaiBlueprintType == global::Sekai.MysekaiConvertItemObtainMysekaiBlueprintType.white_blueprint;

		public MysekaiConvertBlueprintItemModel(global::Sekai.ApiData.MasterMysekaiConvertItem masterMysekaiConvertItem, global::Sekai.ApiData.MasterMysekaiConvertItemObtainMysekaiBlueprint masterMysekaiConvertItemObtainMysekaiBlueprint, int choiceId = 0)
			: base(masterMysekaiConvertItem)
		{
			if (masterMysekaiConvertItemObtainMysekaiBlueprint != null)
			{
				_masterMysekaiConvertItemObtainMysekaiBlueprint = masterMysekaiConvertItemObtainMysekaiBlueprint;
				global::Sekai.ApiData.MasterMysekaiConvertItemObtainMysekaiBlueprint masterMysekaiConvertItemObtainMysekaiBlueprint2 = _masterMysekaiConvertItemObtainMysekaiBlueprint;
				ChoiceId = choiceId;
				ObtainMysekaiBlueprintType = masterMysekaiConvertItemObtainMysekaiBlueprint2.ObtainMysekaiBlueprintType;
				ObtainedItemName = GetItemName();
				ObtainedItemDescription = GetObtainedItemDescription();
				ThumbnailAssetBundleName = GetThumbnailAssetBundleName();
				Setup(1);
				return;
			}
			throw new global::System.ArgumentNullException("masterMysekaiConvertItemObtainMysekaiBlueprint is null");
		}

		private string GetItemName()
		{
			global::Sekai.MysekaiConvertItemObtainMysekaiBlueprintType obtainMysekaiBlueprintType = ObtainMysekaiBlueprintType;
			if (obtainMysekaiBlueprintType != global::Sekai.MysekaiConvertItemObtainMysekaiBlueprintType.white_blueprint)
			{
				return global::Sekai.WordingManager.Get(obtainMysekaiBlueprintType switch
				{
					global::Sekai.MysekaiConvertItemObtainMysekaiBlueprintType.random => "WORD_CONVERT_ITEM_SURPLUS_BLUEPRINT_RANDOM", 
					global::Sekai.MysekaiConvertItemObtainMysekaiBlueprintType.mysekai_fixture_main_genre_choice => "WORD_CONVERT_ITEM_SURPLUS_BLUEPRINT_FIXTURE_MAIN_GENRE_CHOICE", 
					_ => throw new global::System.ArgumentOutOfRangeException(string.Format("{0} is not defined in {1}", obtainMysekaiBlueprintType, "MysekaiConvertItemObtainMysekaiBlueprintType")), 
				});
			}
			return new MysekaiItemModel(global::Sekai.MysekaiItemType.white_blueprint).ItemName;
		}

		protected override string GetObtainedItemDescription()
		{
			MysekaiItemModel mysekaiItemModel;
			try
			{
				global::Sekai.MysekaiConvertItemObtainMysekaiBlueprintType obtainMysekaiBlueprintType = ObtainMysekaiBlueprintType;
				switch (obtainMysekaiBlueprintType)
				{
				case global::Sekai.MysekaiConvertItemObtainMysekaiBlueprintType.random:
					return global::Sekai.WordingManager.Get("MSG_CONVERT_BLUEPRINT_RANDOM_BOX_DESCRIPTION");
				default:
					throw new global::System.ArgumentOutOfRangeException(string.Format("{0} is not defined in {1}", obtainMysekaiBlueprintType, "MysekaiConvertItemObtainMysekaiBlueprintType"));
				case global::Sekai.MysekaiConvertItemObtainMysekaiBlueprintType.mysekai_fixture_main_genre_choice:
					return string.Format(global::Sekai.WordingManager.Get("MSG_CONVERT_BLUEPRINT_RANDOM_BOX_CHOICE_DESCRIPTION"), global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.MasterMysekaiConvertItemObtainMysekaiBlueprintChoices.First((global::Sekai.ApiData.MasterMysekaiConvertItemObtainMysekaiBlueprintChoice x) => x.id == ChoiceId)?.name);
				case global::Sekai.MysekaiConvertItemObtainMysekaiBlueprintType.white_blueprint:
					mysekaiItemModel = new MysekaiItemModel(global::Sekai.MysekaiItemType.white_blueprint);
					break;
				}
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
				return string.Empty;
			}
			return mysekaiItemModel.Description;
		}

		private (string, string) GetThumbnailAssetBundleName()
		{
			global::Sekai.MysekaiConvertItemObtainMysekaiBlueprintType obtainMysekaiBlueprintType = ObtainMysekaiBlueprintType;
			string text;
			string item;
			if (obtainMysekaiBlueprintType != global::Sekai.MysekaiConvertItemObtainMysekaiBlueprintType.white_blueprint)
			{
				text = obtainMysekaiBlueprintType switch
				{
					global::Sekai.MysekaiConvertItemObtainMysekaiBlueprintType.random => "blueprint_randombox_all", 
					global::Sekai.MysekaiConvertItemObtainMysekaiBlueprintType.mysekai_fixture_main_genre_choice => $"blueprint_randombox_{ChoiceId}", 
					_ => throw new global::System.ArgumentOutOfRangeException(string.Format("{0} is not defined in {1}", obtainMysekaiBlueprintType, "MysekaiConvertItemObtainMysekaiBlueprintType")), 
				};
				item = "mysekai/ui/mysekai_convert_furniture";
			}
			else
			{
				text = new MysekaiItemModel(global::Sekai.MysekaiItemType.white_blueprint).IconAssetBundleName;
				item = global::Sekai.AssetBundleNames.GetMysekaiItemThumbnail(text);
			}
			(string, string) tuple = default;
			return (item, text);
		}

		public override void Setup(int convertCount)
		{
			base.Setup(convertCount);
			int quantity = _masterMysekaiConvertItemObtainMysekaiBlueprint.quantity;
			global::Sekai.MysekaiConvertItemObtainMysekaiBlueprintType obtainMysekaiBlueprintType = ObtainMysekaiBlueprintType;
			ObtainedItemQuantity = quantity * convertCount;
			if (obtainMysekaiBlueprintType == global::Sekai.MysekaiConvertItemObtainMysekaiBlueprintType.white_blueprint)
			{
				global::Sekai.UserResource userResource = new global::Sekai.UserResource(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiItem(global::Sekai.MysekaiItemType.white_blueprint), ObtainedItemQuantity);
				global::Sekai.UserResource[] array = new global::Sekai.UserResource[1];
				if (userResource != null)
				{
					array[0] = userResource;
					_obtainUserResources = array;
				}
				else
				{
					array[0] = userResource;
					_obtainUserResources = array;
				}
			}
		}
	}
}
