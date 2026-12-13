using CP;
using Cysharp.Threading.Tasks;
using Sekai.ApiData;
using Sekai.Mysekai;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class MysekaiSketchDialog : Common2ButtonDialog
	{
		public const int WHITE_BLUEPRINT_CONSUMPTION = 1;

		[global::UnityEngine.SerializeField]
		private global::Sekai.Mysekai.UIPartsBlueprintThumbnail _blueprintThumbnail;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _txtLabel;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _whiteBluePrintConsumption;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _currWhiteBluePrintCount;

		private bool status;

		private UserResource _userResource;

		public async global::Cysharp.Threading.Tasks.UniTask Setup(string description, UserResource userResource)
		{
			MysekaiSketchDialog CS_0024_003C_003E8__locals8 = this;
			if (description != "")
			{
				CS_0024_003C_003E8__locals8._txtLabel.text = description;
			}
			CS_0024_003C_003E8__locals8._userResource = userResource;
			global::Sekai.Mysekai.MysekaiItemModel mysekaiItemModel = new global::Sekai.Mysekai.MysekaiItemModel(MysekaiItemType.white_blueprint);
			CS_0024_003C_003E8__locals8._whiteBluePrintConsumption.text = 1.ToString();
			int quantity = mysekaiItemModel.Quantity;
			CS_0024_003C_003E8__locals8._currWhiteBluePrintCount.text = quantity.ToString();
			CS_0024_003C_003E8__locals8.SetCellData();
			global::Sekai.ApiData.MasterMysekaiBlueprint masterMysekaiBlueprint = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiBlueprints().FirstOrDefault((global::Sekai.ApiData.MasterMysekaiBlueprint x) =>
			{
				UserResource userResource2 = CS_0024_003C_003E8__locals8._userResource;
				return x.craftTargetId == userResource2.resourceId;
			});
			if (masterMysekaiBlueprint != null)
			{
				int quantity2 = mysekaiItemModel.Quantity;
				CS_0024_003C_003E8__locals8.positiveButton.enabled = quantity2 >= 1 && masterMysekaiBlueprint.isEnableSketch;
			}
			else
			{
				global::CP.LogUtility.LogError("blueprint is null !!  blueprintID: " + CS_0024_003C_003E8__locals8._userResource.resourceId);
			}
		}

		private void SetCellData()
		{
			_blueprintThumbnail.Setup(_userResource);
			global::Sekai.ApiData.MasterMysekaiFixture masterFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixture(_userResource.resourceId);
			if (masterFixture != null)
			{
				_txtLabel.SetText(string.Format(WordingManager.Get("FORMAT_MYSEKAI_BLUEPRINT_NAME"), masterFixture.name));
			}
			else
			{
				global::CP.LogUtility.LogError("fixture is null !!  fixtureID: " + _userResource.resourceId);
			}
		}
	}
}
