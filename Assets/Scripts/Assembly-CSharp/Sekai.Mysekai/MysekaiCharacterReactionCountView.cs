using System;
using CP;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;
using Sekai.ApiData;
using Sekai.Constants;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class MysekaiCharacterReactionCountView : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _infoButtonParent;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _infoButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _countText;

		[global::JetBrains.Annotations.CanBeNullAttribute]
		private global::Sekai.ApiData.MasterMysekaiBlueprint _selectedBlueprint;

		private global::System.Func<int?> _getSelectedTextureId;

		public void Setup(global::Sekai.ApiData.MasterMysekaiBlueprint masterMysekaiBlueprint, global::System.Func<int?> getSelectedTextureId)
		{
			_selectedBlueprint = masterMysekaiBlueprint;
			_getSelectedTextureId = getSelectedTextureId;
			if (masterMysekaiBlueprint != null)
			{
				SetReactionUI(MysekaiUserDataUtility.GetReactionCount(_selectedBlueprint));
				_infoButton.RemoveAllAndAddListener(OnClickInfoButton);
			}
			else
			{
				SetActive(flag: false);
			}
		}

		private void SetReactionUI(int reactionCount)
		{
			global::Sekai.UI.CustomTextMesh countText = _countText;
			string text2;
			if (reactionCount > 0)
			{
				object[] array = new object[1];
				string text = ((int)reactionCount).ToString();
				if (text != null)
				{
					array[0] = text;
					text2 = global::Sekai.WordingManager.GetFormat("WORD_NUMBER_OF_PEPLE", array);
				}
				else
				{
					array[0] = text;
					text2 = global::Sekai.WordingManager.GetFormat("WORD_NUMBER_OF_PEPLE", array);
				}
			}
			else
			{
				text2 = global::Sekai.WordingManager.Get("WORD_NONE");
			}
			countText.text = text2;
			_infoButtonParent.SetActive(reactionCount > 0);
			SetActive(flag: true);
		}

		public void SetupEmpty()
		{
			SetActive(flag: false);
		}

		public void SetActive(bool flag)
		{
			gameObject.SetActive(flag);
		}

		private void OnClickInfoButton()
		{
			global::Sekai.ApiData.MasterMysekaiBlueprint selectedBlueprint = _selectedBlueprint;
			if (selectedBlueprint != null)
			{
				switch (selectedBlueprint.MysekaiCraftType)
				{
				default:
					throw new global::System.ArgumentOutOfRangeException();
				case global::Sekai.MysekaiCraftType.mysekai_tool:
					OpenToolDescriptionDialog(_selectedBlueprint);
					break;
				case global::Sekai.MysekaiCraftType.mysekai_fixture:
				case global::Sekai.MysekaiCraftType.mysekai_canvas:
					OpenFixtureDescriptionDialog(_selectedBlueprint);
					break;
				}
			}
		}

		private void OpenFixtureDescriptionDialog(global::Sekai.ApiData.MasterMysekaiBlueprint blueprint)
		{
			global::Sekai.ApiData.MasterMysekaiFixture masterFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixture(blueprint.craftTargetId);
			if (masterFixture != null)
			{
				FixtureDescriptionDialog fixtureDescriptionDialog = global::Sekai.ScreenManager.Instance.Show1ButtonDialog<FixtureDescriptionDialog>(global::Sekai.DialogType.FixtureDescriptionDialog, null);
				int? num = _getSelectedTextureId();
				global::Sekai.ApiData.MasterMysekaiFixtureGameCharacterGroupPerformanceBonus mysekaiFixtureGameCharacterGroupPerformanceBonusByFixtureId = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiFixtureGameCharacterGroupPerformanceBonusByFixtureId(masterFixture.id);
				fixtureDescriptionDialog.Setup(masterFixtureBonus: (mysekaiFixtureGameCharacterGroupPerformanceBonusByFixtureId == null) ? null : new global::Sekai.MasterMysekaiFixtureGameCharacterGroupPerformanceBonusModel(mysekaiFixtureGameCharacterGroupPerformanceBonusByFixtureId), fixtureId: masterFixture.id, textureId: (!num.HasValue) ? 1 : num.GetValueOrDefault(), isSelectCharacterTab: true).Forget();
			}
			else
			{
				global::CP.LogUtility.LogError($"MysekaiFixtureが見つかりません id: {blueprint.craftTargetId}");
			}
		}

		private void OpenToolDescriptionDialog(global::Sekai.ApiData.MasterMysekaiBlueprint blueprint)
		{
			global::Sekai.ApiData.MasterMysekaiTool mysekaiTool = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiTool(blueprint.craftTargetId);
			int quantity = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiTools.FirstOrDefault((global::Sekai.ApiData.UserMysekaiTool v) =>
			{
				global::Sekai.ApiData.MasterMysekaiBlueprint masterMysekaiBlueprint = blueprint;
				return v.mysekaiToolId == masterMysekaiBlueprint.craftTargetId;
			})?.quantity ?? 0;
			global::Sekai.UserResource userResource = new global::Sekai.UserResource();
			userResource.resourceType = global::Sekai.Constants.ResourceType.mysekai_tool.ToString();
			int id = mysekaiTool.id;
			userResource.quantity = quantity;
			userResource.resourceId = id;
			string description = mysekaiTool.description;
			global::Sekai.ScreenManager.Instance.Show1ButtonDialog<global::Sekai.ItemDetailDialog>(global::Sekai.DialogType.ItemDetailDialog, null).Setup(userResource, description);
		}

		private void OnDestroy()
		{
			Dispose();
		}

		public void Dispose()
		{
			_infoButton.RemoveAllListeners();
			_selectedBlueprint = null;
			_getSelectedTextureId = null;
		}
	}
}
