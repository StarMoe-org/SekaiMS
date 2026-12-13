using System;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.ApiData;
using UnityEngine;

namespace Sekai.Mysekai
{
	public static class MysekaiResourceUtility
	{
		private static global::Sekai.ChainDialogPlayer _chainDialogPlayer { get; set; }

		public static void Initialize()
		{
			_chainDialogPlayer = null;
		}

		public static global::Sekai.UIPartsThumbnail CreatePlayerStatusThumbnail(global::Sekai.MysekaiNormalMissionRewardType playerStatusType, global::UnityEngine.Transform parent)
		{
			string text = (((uint)(playerStatusType + -1) >= 4u) ? string.Empty : (playerStatusType switch
			{
				global::Sekai.MysekaiNormalMissionRewardType.mysekai_material_possession => "item_material_storageadd", 
				global::Sekai.MysekaiNormalMissionRewardType.mysekai_fixture_possession => "item_fixture_storageadd", 
				global::Sekai.MysekaiNormalMissionRewardType.mysekai_convert_fixture_level => "item_convertfurniture_lvup", 
				_ => "item_mysekairankexp", 
			}));
			return CreatePlayerStatusThumbnail(global::Sekai.AssetBundleNames.GetMysekaiPlayerStatusThumbnail(text), text, parent);
		}

		public static global::Sekai.UIPartsThumbnail CreatePlayerStatusThumbnail(global::Sekai.ApiData.MasterMysekaiNormalMissionReward reward, global::UnityEngine.Transform parent)
		{
			global::Sekai.UIPartsThumbnail uIPartsThumbnail = CreatePlayerStatusThumbnail(reward.NormalMissionRewardType, parent);
			if (reward.NormalMissionRewardType == global::Sekai.MysekaiNormalMissionRewardType.mysekai_rank_obtained_exp)
			{
				global::Sekai.ApiData.MasterMysekaiNormalMissionRewardMysekaiRankObtainedExp masterMysekaiNormalMissionRewardMysekaiRankObtainedExp = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiNormalMissionRewardMysekaiRankObtainedExp(reward.externalId);
				if (masterMysekaiNormalMissionRewardMysekaiRankObtainedExp == null)
				{
					return uIPartsThumbnail;
				}
				uIPartsThumbnail.VisibleInnerText = true;
				uIPartsThumbnail.SetQuantity(masterMysekaiNormalMissionRewardMysekaiRankObtainedExp.quantity);
			}
			return uIPartsThumbnail;
		}

		public static global::Sekai.UIPartsThumbnail CreatePlayerStatusThumbnail(string assetbundleName, string fileName, global::UnityEngine.Transform parent)
		{
			global::Sekai.UIPartsItemThumbnail uIPartsItemThumbnail = global::CP.GameObjectUtility.Instantiate<global::Sekai.UIPartsItemThumbnail>(global::UnityEngine.Resources.Load<global::UnityEngine.GameObject>("UI/UIParts/UIPartsItemThumbnail"), parent);
			uIPartsItemThumbnail.Setup(assetbundleName, fileName);
			uIPartsItemThumbnail.Interactable = false;
			return uIPartsItemThumbnail;
		}

		public static string GetPlayerStatusWord(global::Sekai.MysekaiNormalMissionRewardType playerStatusType)
		{
			if ((uint)(playerStatusType + -1) <= 3u)
			{
				return global::Sekai.WordingManager.Get((playerStatusType + -1) switch
				{
					global::Sekai.MysekaiNormalMissionRewardType.mysekai_convert_fixture_level => "WORD_SEKAI_RANK_EXP", 
					global::Sekai.MysekaiNormalMissionRewardType.mysekai_fixture_possession => "WORD_TRADE_MACHINE_LEVEL_UP", 
					global::Sekai.MysekaiNormalMissionRewardType.mysekai_material_possession => "WORD_FIXTURE_POSSESSION", 
					_ => "WORD_MATERIAL_POSSESSION", 
				});
			}
			return string.Empty;
		}

		public static MysekaiPlayerStatusUpdateDialog ShowPlayerStatusUpdateDialog(global::Sekai.MysekaiNormalMissionRewardType playerStatusType, string before, string after)
		{
			return ShowPlayerStatusUpdateDialog(CreatePlayerStatusUpdateDialogViewData(playerStatusType, before, after));
		}

		public static MysekaiPlayerStatusUpdateDialog CreateChainPlayerStatusUpdateDialog(global::Sekai.ChainDialogPlayer chainDialogPlayer, global::Sekai.MysekaiNormalMissionRewardType playerStatusType, string before, string after)
		{
			return CreateChainPlayerStatusUpdateDialog(chainDialogPlayer, CreatePlayerStatusUpdateDialogViewData(playerStatusType, before, after));
		}

		private static MysekaiPlayerStatusUpdateDialog.ViewData CreatePlayerStatusUpdateDialogViewData(global::Sekai.MysekaiNormalMissionRewardType playerStatusType, string before, string after)
		{
			MysekaiPlayerStatusUpdateDialog.ViewData viewData;
			switch (playerStatusType)
			{
			case global::Sekai.MysekaiNormalMissionRewardType.mysekai_convert_fixture_level:
			{
				string mysekaiPlayerStatusThumbnail = global::Sekai.AssetBundleNames.GetMysekaiPlayerStatusThumbnail("item_convertfurniture_lvup");
				string imageResourceName = "item_convertfurniture_lvup";
				string description = global::Sekai.WordingManager.Get("MSG_TRADE_MACHINE_LEVEL_UP");
				viewData = default;
				viewData = new MysekaiPlayerStatusUpdateDialog.ViewData(mysekaiPlayerStatusThumbnail, imageResourceName, description, before, after);
				break;
			}
			default:
				viewData = default;
				break;
			case global::Sekai.MysekaiNormalMissionRewardType.mysekai_fixture_possession:
			{
				string mysekaiPlayerStatusThumbnail = global::Sekai.AssetBundleNames.GetMysekaiPlayerStatusThumbnail("item_fixture_storageadd");
				string imageResourceName = "item_fixture_storageadd";
				string description = global::Sekai.WordingManager.Get("MSG_FIXTURE_POSSESSION");
				viewData = default;
				viewData = new MysekaiPlayerStatusUpdateDialog.ViewData(mysekaiPlayerStatusThumbnail, imageResourceName, description, before, after);
				break;
			}
			case global::Sekai.MysekaiNormalMissionRewardType.mysekai_material_possession:
			{
				string mysekaiPlayerStatusThumbnail = global::Sekai.AssetBundleNames.GetMysekaiPlayerStatusThumbnail("item_material_storageadd");
				string imageResourceName = "item_material_storageadd";
				string description = global::Sekai.WordingManager.Get("MSG_MATERIAL_POSSESSION");
				viewData = default;
				viewData = new MysekaiPlayerStatusUpdateDialog.ViewData(mysekaiPlayerStatusThumbnail, imageResourceName, description, before, after);
				break;
			}
			}
			return viewData;
		}

		public static MysekaiPlayerStatusUpdateDialog ShowPlayerStatusUpdateDialog(MysekaiPlayerStatusUpdateDialog.ViewData data)
		{
			MysekaiPlayerStatusUpdateDialog mysekaiPlayerStatusUpdateDialog = global::Sekai.ScreenManager.Instance.ShowSubWindowDialog<MysekaiPlayerStatusUpdateDialog>(null, null, allowCloseExternal: true, global::Sekai.DialogType.MysekaiPlayerStatusUpdateDialog);
			mysekaiPlayerStatusUpdateDialog.Setup(data);
			return mysekaiPlayerStatusUpdateDialog;
		}

		public static MysekaiPlayerStatusUpdateDialog CreateChainPlayerStatusUpdateDialog(global::Sekai.ChainDialogPlayer chainDialogPlayer, MysekaiPlayerStatusUpdateDialog.ViewData data)
		{
			MysekaiPlayerStatusUpdateDialog mysekaiPlayerStatusUpdateDialog = chainDialogPlayer.ChainSubWindowDialog<MysekaiPlayerStatusUpdateDialog>(null, null, allowCloseExternal: true, global::Sekai.DialogType.MysekaiPlayerStatusUpdateDialog);
			mysekaiPlayerStatusUpdateDialog.Setup(data);
			return mysekaiPlayerStatusUpdateDialog;
		}

		public static string GetMysekaiBlueprintName(int blueprintId)
		{
			global::Sekai.ApiData.MasterMysekaiBlueprint mysekaiBlueprint = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiBlueprint(blueprintId);
			if (mysekaiBlueprint != null)
			{
				string format;
				string name;
				switch (mysekaiBlueprint.MysekaiCraftType)
				{
				default:
					return string.Empty;
				case global::Sekai.MysekaiCraftType.mysekai_tool:
				{
					global::Sekai.ApiData.MasterMysekaiTool mysekaiTool = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiTool(mysekaiBlueprint.craftTargetId);
					if (mysekaiTool == null)
					{
						return string.Empty;
					}
					format = global::Sekai.WordingManager.Get("FORMAT_MYSEKAI_BLUEPRINT_NAME");
					name = mysekaiTool.name;
					break;
				}
				case global::Sekai.MysekaiCraftType.mysekai_fixture:
				case global::Sekai.MysekaiCraftType.mysekai_canvas:
				{
					global::Sekai.ApiData.MasterMysekaiFixture masterFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixture(mysekaiBlueprint.craftTargetId);
					if (masterFixture == null)
					{
						return string.Empty;
					}
					format = global::Sekai.WordingManager.Get("FORMAT_MYSEKAI_BLUEPRINT_NAME");
					name = masterFixture.name;
					break;
				}
				}
				return string.Format(format, name);
			}
			return string.Empty;
		}

		private static void PlayDropItemSound(global::Sekai.ApiData.MasterMysekaiMaterial mysekaiMaterial)
		{
			global::Sekai.SoundManager instance;
			string cueName;
			if (mysekaiMaterial.MysekaiMaterialType == global::Sekai.MysekaiMaterialType.tone)
			{
				instance = global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance;
				cueName = "se_get_rare_material";
			}
			else
			{
				instance = global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance;
				cueName = ((mysekaiMaterial.MysekaiMaterialRarityType >= global::Sekai.MysekaiMaterialRarityType.rarity_2) ? "se_get_rare_material" : "se_get_material");
			}
			instance.PlaySEOneShot(cueName);
		}

		public static void NoticeCollectItem(string resourceType, int resourceId, int quantity)
		{
			string empty = string.Empty;
			global::Sekai.ChainDialogPlayer chainDialogPlayer;
			global::System.Action onFinish;
			switch (resourceType)
			{
			case "mysekai_material":
			{
				global::Sekai.ApiData.MasterMysekaiMaterial masterMysekaiMaterial = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiMaterial(resourceId);
				if (masterMysekaiMaterial != null)
				{
					empty = masterMysekaiMaterial.name;
					string mysekaiMaterialPreview = global::Sekai.AssetBundleNames.GetMysekaiMaterialPreview(masterMysekaiMaterial.iconAssetbundleName);
					string text = masterMysekaiMaterial.iconAssetbundleName;
					bool flag = HarvestUserDataManager.Instance.CanCollectMaterial(resourceId, quantity);
					bool flag2 = HarvestUserDataManager.Instance.IsNewGetMaterial(resourceId);
					int materialCount = HarvestUserDataManager.Instance.GetMaterialCount(resourceId);
					if (flag2)
					{
						HarvestUserDataManager.Instance.MarkEarnedMaterial(resourceId);
					}
					PlayDropItemSound(masterMysekaiMaterial);
					MysekaiUtility.NoticeCollectItem(empty, mysekaiMaterialPreview, text, quantity, !flag, flag2, (uint)(masterMysekaiMaterial.MysekaiMaterialRarityType + -1) < 3u);
				}
				break;
			}
			case "mysekai_blueprint":
			{
				global::Sekai.ApiData.MasterMysekaiBlueprint mysekaiBlueprint = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiBlueprint(resourceId);
				if (mysekaiBlueprint == null)
				{
					break;
				}
				switch (mysekaiBlueprint.MysekaiCraftType)
				{
				case global::Sekai.MysekaiCraftType.mysekai_fixture:
					if (global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixture(mysekaiBlueprint.craftTargetId) == null)
					{
						return;
					}
					break;
				case global::Sekai.MysekaiCraftType.mysekai_tool:
					if (global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiTool(mysekaiBlueprint.craftTargetId) != null)
					{
						break;
					}
					return;
				}
				string mysekaiCategoryIconName = global::Sekai.AssetBundleNames.GetMysekaiCategoryIconName("icon_blueprint");
				if (_chainDialogPlayer == null)
				{
					_chainDialogPlayer = global::Sekai.ScreenManager.Instance.CreateChainDialogPlayer();
				}
				global::Sekai.UserResource userResource2;
				if (global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.HasMysekaiBlueprint(mysekaiBlueprint.id))
				{
					global::Sekai.ApiData.MasterMysekaiItem mysekaiItem3 = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiItem(global::Sekai.MysekaiItemType.surplus_blueprint);
					userResource2 = new global::Sekai.UserResource();
					int id2 = mysekaiItem3.id;
					userResource2.resourceLevel = 1;
					userResource2.resourceId = id2;
					userResource2.resourceType = "mysekai_item";
				}
				else
				{
					userResource2 = new global::Sekai.UserResource();
					userResource2.resourceId = resourceId;
					userResource2.resourceLevel = 1;
					userResource2.resourceType = resourceType;
				}
				userResource2.quantity = quantity;
				_chainDialogPlayer.ChainSubWindowDialog<MysekaiGetResourceSubWindowDialog>(null, null, allowCloseExternal: true, global::Sekai.DialogType.MysekaiGetResourceSubWindowDialog).Setup(userResource2, null).Forget();
				chainDialogPlayer = _chainDialogPlayer;
				if (chainDialogPlayer.Status == global::Sekai.ChainDialogPlayer.PlayStatus.Play)
				{
					break;
				}
				onFinish = () =>
				{
					_chainDialogPlayer = null;
				};
				goto IL_0a79;
			}
			case "mysekai_fixture":
			{
				global::Sekai.ApiData.MasterMysekaiFixture masterFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixture(resourceId);
				if (masterFixture != null)
				{
					global::Sekai.MysekaiFixtureType fixtureType = masterFixture.FixtureType;
					empty = masterFixture.name;
					string assetbundleName = masterFixture.assetbundleName;
					string mysekaiMaterialPreview;
					string text;
					if (fixtureType == global::Sekai.MysekaiFixtureType.plant)
					{
						mysekaiMaterialPreview = global::Sekai.AssetBundleNames.GetMysekaiFixturePlantPreviewImage(assetbundleName, masterFixture.id);
						text = $"{masterFixture.assetbundleName}_{masterFixture.id}";
					}
					else
					{
						mysekaiMaterialPreview = global::Sekai.AssetBundleNames.GetMysekaiFixtureThumbnail(assetbundleName);
						text = masterFixture.assetbundleName;
					}
					global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("se_get_material");
					MysekaiUtility.NoticeCollectItem(empty, mysekaiMaterialPreview, text, quantity, isLimit: false, isNew: false, isRare: false);
				}
				break;
			}
			case "mysekai_item":
			{
				global::Sekai.ApiData.MasterMysekaiItem mysekaiItem2 = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiItem(resourceId);
				if (mysekaiItem2 != null)
				{
					empty = mysekaiItem2.name;
					string mysekaiMaterialPreview = global::Sekai.AssetBundleNames.GetMysekaiItemPreview(mysekaiItem2.iconAssetbundleName);
					string text = mysekaiItem2.iconAssetbundleName;
					global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("se_get_material");
					MysekaiUtility.NoticeCollectItem(empty, mysekaiMaterialPreview, text, quantity, isLimit: false, isNew: false, isRare: true);
				}
				break;
			}
			case "mysekai_music_record":
			{
				global::Sekai.ApiData.MasterMysekaiMusicRecord masterMysekaiMusicRecord = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiMusicRecord(resourceId);
				if (masterMysekaiMusicRecord == null)
				{
					break;
				}
				switch (masterMysekaiMusicRecord.MusicTrackType)
				{
				case global::Sekai.MysekaiMusicTrackType.music:
				{
					global::Sekai.MasterMusicAll masterMusicAll = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMusicAll(masterMysekaiMusicRecord.externalId);
					if (masterMusicAll == null)
					{
						return;
					}
					if (masterMusicAll.music == null)
					{
						throw new global::System.NullReferenceException();
					}
					string musicJacketThumbnailName = global::Sekai.AssetBundleNames.GetMusicJacketThumbnailName();
					if (masterMusicAll.music == null)
					{
						throw new global::System.NullReferenceException();
					}
					break;
				}
				case global::Sekai.MysekaiMusicTrackType.music_sound_track:
				{
					global::Sekai.ApiData.MasterMusicSoundTrack masterMusicSoundTrack = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMusicSoundTrack(masterMysekaiMusicRecord.externalId);
					if (masterMusicSoundTrack == null)
					{
						return;
					}
					global::Sekai.ApiData.MasterMusicSoundTrackCategory masterMusicSoundTrackCategory = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMusicSoundTrackCategory(masterMusicSoundTrack.musicSoundTrackCategoryId);
					if (masterMusicSoundTrackCategory != null)
					{
						string mysekaiMusicRecordSoundtrackJacketName = global::Sekai.AssetBundleNames.GetMysekaiMusicRecordSoundtrackJacketName(masterMusicSoundTrackCategory.assetbundleName);
					}
					break;
				}
				}
				if (_chainDialogPlayer == null)
				{
					_chainDialogPlayer = global::Sekai.ScreenManager.Instance.CreateChainDialogPlayer();
				}
				global::Sekai.UserResource userResource;
				if (global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.HasMysekaiMusicRecord(masterMysekaiMusicRecord.id))
				{
					global::Sekai.ApiData.MasterMysekaiItem mysekaiItem = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiItem(global::Sekai.MysekaiItemType.surplus_music_record);
					userResource = new global::Sekai.UserResource();
					int id = mysekaiItem.id;
					userResource.resourceLevel = 1;
					userResource.resourceId = id;
					userResource.resourceType = "mysekai_item";
				}
				else
				{
					userResource = new global::Sekai.UserResource();
					userResource.resourceId = resourceId;
					userResource.resourceLevel = 1;
					userResource.resourceType = resourceType;
				}
				userResource.quantity = quantity;
				_chainDialogPlayer.ChainSubWindowDialog<MysekaiGetResourceSubWindowDialog>(null, null, allowCloseExternal: true, global::Sekai.DialogType.MysekaiGetResourceSubWindowDialog).Setup(userResource, null).Forget();
				chainDialogPlayer = _chainDialogPlayer;
				if (chainDialogPlayer.Status == global::Sekai.ChainDialogPlayer.PlayStatus.Play)
				{
					break;
				}
				onFinish = () =>
				{
					_chainDialogPlayer = null;
				};
				goto IL_0a79;
			}
			case "material":
			{
				global::Sekai.MasterMaterial masterMaterial = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMaterial(resourceId);
				if (masterMaterial != null)
				{
					empty = masterMaterial.name;
					string text = $"material{masterMaterial.id}";
					string mysekaiMaterialPreview = global::Sekai.AssetBundleNames.GetMysekaiMaterialPreview(text);
					global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("se_get_material");
					MysekaiUtility.NoticeCollectItem(empty, mysekaiMaterialPreview, text, quantity, isLimit: false, isNew: false, isRare: false);
				}
				break;
			}
			default:
				{
					MysekaiUtility.NoticeCollectItem(empty, empty, empty, quantity, isLimit: false, isNew: false, isRare: false);
					break;
				}
				IL_0a79:
				chainDialogPlayer.Play(null, onFinish);
				break;
			}
		}
	}
}
