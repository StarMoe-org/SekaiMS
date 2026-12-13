using System;
using System.Collections.Generic;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.ApiData;
using Sekai.Extensions;
using Sekai.Mysekai;
using Sekai.UI;
using Sekai.Utility;
using UnityEngine;

namespace Sekai
{
	public class ScreenLayerMysekaiDeliveryInformationView : global::UnityEngine.MonoBehaviour
	{
		private const string LOGO_SPRITE_ASSET_NAME = "birthday_logo";

		private const string RULE_SLIDE_SPRITE_ASSET_NAME = "birthday_rule_slide";

		private const string GARLAND_SPRITE_ASSET_NAME = "birthday_garland";

		private const string CRACKER_SPRITE_ASSET_NAME = "birthday_cracker";

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.CanvasGroup _canvasGroup;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage _logoImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage _ruleImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _informationButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _rewardInfoButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _gatheringEndTimeText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _craftMaterialEndTimeText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _partyEndTimeText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.Mysekai.MysekaiBlueprint3DPreview _3dPreview;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform _craftThumbnailRoot;

		[global::UnityEngine.SerializeField]
		private global::Sekai.Mysekai.UIPartsFixtureThumbnail _craftThumbnail;

		[global::UnityEngine.SerializeField]
		private UIPartsItemThumbnail _rewardThumbnail;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _missionTitle;

		[global::UnityEngine.SerializeField]
		private UIPartsGauge _rewardGauge;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _rewardAmountText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _firstSwitchButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _secondSwitchButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh[] _switchLeftText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh[] _switchRightText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage _leftGarlandImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage _rightGarlandImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage _leftCrackerImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage _rightCrackerImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _rewardCountText;

		private global::Sekai.ApiData.MasterBirthdayParty _currentMasterBirthdayParty;

		private AssetBundleLoader _assetBundleLoader;

		public void Setup(global::System.Action onClickInfoButton, global::System.Action onClickRewardInfoButton)
		{
			_informationButton.RemoveAllAndAddListener(onClickInfoButton);
			_rewardInfoButton.RemoveAllAndAddListener(onClickRewardInfoButton);
			HideSwitchButtons();
		}

		public void SetupSwitchButtons(global::Sekai.ApiData.MasterBirthdayParty first, global::Sekai.ApiData.MasterBirthdayParty second, global::System.Action onClickRightButton, global::System.Action onClickLeftButton)
		{
			MasterGameCharacterUnit masterGameCharacterUnit = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterGameCharacterUnit(first.gameCharacterUnitId);
			MasterGameCharacterUnit masterGameCharacterUnit2 = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterGameCharacterUnit(second.gameCharacterUnitId);
			MasterGameCharacter masterGameCharacter = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterGameCharacter(masterGameCharacterUnit.gameCharacterId);
			MasterGameCharacter masterGameCharacter2 = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterGameCharacter(masterGameCharacterUnit2.gameCharacterId);
			string format = WordingManager.Get((masterGameCharacter.UnitType != UnitType.piapro) ? "WORD_BIRTHDAY_HAPPY_BIRTHDAY" : "WORD_BIRTHDAY_HAPPY_ANNIVERSARY");
			string format2 = WordingManager.Get((masterGameCharacter2.UnitType != UnitType.piapro) ? "WORD_BIRTHDAY_HAPPY_BIRTHDAY" : "WORD_BIRTHDAY_HAPPY_ANNIVERSARY");
			global::Sekai.UI.CustomTextMesh[] switchLeftText = _switchLeftText;
			if (switchLeftText.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					switchLeftText[(nint)num].text = string.Format(format, masterGameCharacter.FullName);
					if (num2 + 1 >= switchLeftText.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
			}
			global::Sekai.UI.CustomTextMesh[] switchRightText = _switchRightText;
			if (switchRightText.Length >= 1)
			{
				long num3 = 0L;
				int num4 = 0;
				while (true)
				{
					switchRightText[(nint)num3].text = string.Format(format2, masterGameCharacter2.FullName);
					if (num4 + 1 >= switchRightText.Length)
					{
						break;
					}
					num3 = (uint)(num4 + 1);
					num4++;
				}
			}
			_firstSwitchButton.RemoveAllAndAddListener(onClickLeftButton);
			_secondSwitchButton.RemoveAllAndAddListener(onClickRightButton);
			onClickLeftButton();
		}

		public void UpdateView(global::Sekai.ApiData.MasterBirthdayParty masterBirthdayPartyList, global::Sekai.ApiData.MasterBirthdayPartyMysekaiFixture[] fixtures, global::Sekai.ApiData.MasterBirthdayPartyDeliveryTotalReward[] rewards)
		{
			_currentMasterBirthdayParty = masterBirthdayPartyList;
			UpdateTimeDisplay();
			UpdateScreen().Forget();
			Update3DPreview(fixtures.FirstOrDefault());
			UpdateCraftFixtures(fixtures);
			UpdateReward(rewards);
		}

		private async global::Cysharp.Threading.Tasks.UniTask UpdateScreen()
		{
			_canvasGroup.alpha = 0f;
			try
			{
				_assetBundleLoader = await AssetBundleUtility.LoadOrDownloadAsync(AssetBundleNames.GetMysekaiBirthdayPartyAssetBundleName(_currentMasterBirthdayParty.assetbundleName), destroyCancellationToken);
				AssetBundleLoader assetBundleLoader = _assetBundleLoader;
				if (assetBundleLoader != null)
				{
					_logoImage.sprite = assetBundleLoader.LoadResource<global::UnityEngine.Sprite>("birthday_logo");
					AssetBundleLoader assetBundleLoader2 = _assetBundleLoader;
					_ruleImage.sprite = assetBundleLoader2.LoadResource<global::UnityEngine.Sprite>("birthday_rule_slide");
					global::UnityEngine.Sprite sprite = _assetBundleLoader.LoadResource<global::UnityEngine.Sprite>("birthday_cracker");
					if (sprite != null)
					{
						_leftCrackerImage.sprite = sprite;
						_rightCrackerImage.sprite = sprite;
					}
					global::UnityEngine.Sprite sprite2 = _assetBundleLoader.LoadResource<global::UnityEngine.Sprite>("birthday_garland");
					if (sprite2 != null)
					{
						_leftGarlandImage.sprite = sprite2;
						_rightGarlandImage.sprite = sprite2;
					}
					_canvasGroup.alpha = 1f;
				}
			}
			catch (global::System.Exception)
			{
				global::CP.LogUtility.LogError("誕生日詳細画面のリソースロードに失敗しました");
				throw;
			}
		}

		private void UpdateTimeDisplay()
		{
			global::System.DateTime dateTime = TimeUtility.TimestampToDateTime(_currentMasterBirthdayParty.startAt);
			global::System.DateTime dateTime2 = TimeUtility.TimestampToDateTime(_currentMasterBirthdayParty.closedAt);
			global::System.DateTime dateTime3 = TimeUtility.TimestampToDateTime(_currentMasterBirthdayParty.birthdayStartAt);
			global::System.DateTime dateTime4 = dateTime3.AddMinutes(-1.0);
			global::System.DateTime currentTime = TimeUtility.GetCurrentTime();
			string text = string.Format(WordingManager.Get("MSG_MYSEKAI_BIRTHDAY_PARTY_END"));
			_gatheringEndTimeText.text = ((!(dateTime4 < currentTime)) ? string.Format(WordingManager.Get("WORD_MYSEKAI_BIRTHDAY_PARTY_DATE_PERIOD"), dateTime, dateTime4) : text);
			_craftMaterialEndTimeText.text = ((!(dateTime2 < currentTime)) ? string.Format(WordingManager.Get("WORD_MYSEKAI_BIRTHDAY_PARTY_DATE_PERIOD"), dateTime, dateTime2) : text);
			global::Sekai.UI.CustomTextMesh partyEndTimeText = _partyEndTimeText;
			if (!(dateTime2 < currentTime))
			{
				text = string.Format(WordingManager.Get("WORD_MYSEKAI_BIRTHDAY_PARTY_DATE_PERIOD"), dateTime3, dateTime2);
			}
			partyEndTimeText.text = text;
		}

		private void Update3DPreview(global::Sekai.ApiData.MasterBirthdayPartyMysekaiFixture fixture)
		{
			if (fixture != null)
			{
				global::Sekai.ApiData.MasterMysekaiBlueprint mysekaiBlueprintByFixtureId = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiBlueprintByFixtureId(fixture.mysekaiFixtureId);
				if (mysekaiBlueprintByFixtureId != null)
				{
					_3dPreview.SetupAsync(mysekaiBlueprintByFixtureId, 1).Forget();
				}
			}
		}

		private void UpdateCraftFixtures(global::Sekai.ApiData.MasterBirthdayPartyMysekaiFixture[] fixtures)
		{
			if (fixtures.IsNullOrEmpty())
			{
				return;
			}
			ClearThumbnailRoot(_craftThumbnailRoot);
			if (fixtures.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				global::Sekai.ApiData.MasterBirthdayPartyMysekaiFixture masterBirthdayPartyMysekaiFixture = fixtures[(nint)num];
				global::Sekai.Mysekai.UIPartsFixtureThumbnail uIPartsFixtureThumbnail = UnityEngine.Object.Instantiate(_craftThumbnail, _craftThumbnailRoot);
				uIPartsFixtureThumbnail.gameObject.SetActive(value: true);
				global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData fixtureThumbnailData = new global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData(masterBirthdayPartyMysekaiFixture.mysekaiFixtureId);
				uIPartsFixtureThumbnail.Setup(fixtureThumbnailData, null);
				uIPartsFixtureThumbnail.RegisterOnLongPress(() =>
				{
					global::Sekai.Mysekai.FixtureDescriptionDialog.Show(fixtureThumbnailData.MasterFixture, 0, isSpecialTraining: false, 1, global::Sekai.UI.SeType.Decide);
				});
				uIPartsFixtureThumbnail.Interactable = true;
				uIPartsFixtureThumbnail.VisibleInnerText = false;
				if (num2 + 1 >= fixtures.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		public void ClearThumbnailRoot(global::UnityEngine.Transform root)
		{
			foreach (global::UnityEngine.Transform item in root)
			{
				item.GetComponentInChildren<global::Sekai.Mysekai.UIPartsFixtureThumbnail>().Unload();
				UnityEngine.Object.Destroy(item.gameObject);
			}
		}

		public void UpdateSwitchButtons(bool isLeft)
		{
			_secondSwitchButton.SetActive(!isLeft);
			_firstSwitchButton.SetActive(isLeft);
		}

		public void HideSwitchButtons()
		{
			_secondSwitchButton.SetActive(isActive: false);
			_firstSwitchButton.SetActive(isActive: false);
		}

		private void UpdateReward(global::Sekai.ApiData.MasterBirthdayPartyDeliveryTotalReward[] rewards)
		{
			if (rewards.IsNullOrEmpty())
			{
				return;
			}
			global::Sekai.ApiData.UserBirthdayParty userBirthdayParty = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetUserBirthdayParty(_currentMasterBirthdayParty.id);
			global::Sekai.ApiData.MasterBirthdayPartyDeliveryTotalReward masterBirthdayPartyDeliveryTotalReward;
			int num4;
			if (userBirthdayParty != null)
			{
				int num = rewards.Length;
				if (num >= 1)
				{
					int num2 = 0;
					long num3 = 0L;
					while (true)
					{
						if (num == num2)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						masterBirthdayPartyDeliveryTotalReward = rewards[(nint)num3];
						num4 = userBirthdayParty.obtainedMysekaiMaterialCount;
						if (num4 < masterBirthdayPartyDeliveryTotalReward.requirement)
						{
							break;
						}
						if (num != num2 + 1)
						{
							num3 = (uint)(num2 + 1);
							num2++;
							continue;
						}
						masterBirthdayPartyDeliveryTotalReward = rewards.LastOrDefault();
						num4 = masterBirthdayPartyDeliveryTotalReward.requirement;
						break;
					}
				}
				else
				{
					masterBirthdayPartyDeliveryTotalReward = rewards.LastOrDefault();
					num4 = masterBirthdayPartyDeliveryTotalReward.requirement;
				}
			}
			else
			{
				masterBirthdayPartyDeliveryTotalReward = rewards.FirstOrDefault();
				num4 = 0;
			}
			SetupRewardCell(masterBirthdayPartyDeliveryTotalReward, num4);
		}

		private void SetupRewardCell(global::Sekai.ApiData.MasterBirthdayPartyDeliveryTotalReward masterTotalReward, int currentTotalPoint)
		{
			_missionTitle.text = WordingManager.GetFormat("MSG_BIRTHDAY_MISSION_TEXT", masterTotalReward.requirement);
			global::Sekai.UI.CustomTextMesh rewardAmountText = _rewardAmountText;
			int now = currentTotalPoint;
			rewardAmountText.text = now + "/" + masterTotalReward.requirement;
			_rewardGauge.Setup(now, masterTotalReward.requirement);
			global::System.Collections.Generic.List<global::Sekai.UserResource> resources = global::Sekai.Utility.ResourceBoxUtility.GetResources(masterTotalReward.resourceBoxId, "birthday_party_delivery_total_reward");
			_rewardThumbnail.Setup(resources.First());
			global::Sekai.UI.CustomTextMesh rewardCountText = _rewardCountText;
			int count = resources.Count;
			global::UnityEngine.GameObject gameObject = rewardCountText.gameObject;
			if (count < 2)
			{
				gameObject.SetActive(value: false);
				return;
			}
			gameObject.SetActive(value: true);
			global::Sekai.UI.CustomTextMesh rewardCountText2 = _rewardCountText;
			object[] array = new object[1];
			object obj = resources.Count + -1;
			if (obj != null)
			{
				array[0] = obj;
				rewardCountText2.text = WordingManager.GetFormat("WORD_OTHER_KIND_COUNT", array);
			}
			else
			{
				array[0] = obj;
				rewardCountText2.text = WordingManager.GetFormat("WORD_OTHER_KIND_COUNT", array);
			}
		}

		public void Dispose()
		{
			if (_assetBundleLoader != null)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.DisposeImmediate(_assetBundleLoader.AssetName, unloadLoadedAssets: true);
				_assetBundleLoader = null;
			}
			if (_3dPreview != null)
			{
				_3dPreview.Dispose();
			}
			ClearThumbnailRoot(_craftThumbnailRoot);
		}
	}
}
