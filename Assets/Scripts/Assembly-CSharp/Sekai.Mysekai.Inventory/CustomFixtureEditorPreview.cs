using System;
using System.Linq;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.ApiData;
using Sekai.Constants;
using Sekai.CustomProfile;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai.Inventory
{
	public class CustomFixtureEditorPreview : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private float _previewScale = 0.9f;

		private const int _rotateAngle = 45;

		[global::UnityEngine.SerializeField]
		private global::Sekai.Mysekai.Object3DPreview _object3DPreview;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _applyButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _fixtureName;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UIPartsSelectCost _slider;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _canNotSetupLabel;

		private Sekai.Constants.ResourceType _resourceType;

		private int _fixtureID;

		private object _selectedObj;

		private global::UnityEngine.GameObject clone;

		private global::Sekai.Mysekai.FixtureController fixtureController;

		private global::System.Action<global::Sekai.Mysekai.FixtureSelectorEventData> _callBack;

		private int _currAttachFixtureAngle;

		private global::Sekai.UserResource _currData;

		private global::Sekai.HonorUtility.ViewData _currHonorData;

		private global::Sekai.BondsUtility.BondsHonorStruct _currBondsHonorData;

		private global::Sekai.ApiData.UserMysekaiPhoto _currPhotoData;

		private bool _isAllowedToSetup;

		private bool _isNeedRotator;

		public async global::Cysharp.Threading.Tasks.UniTask Setup(object obj, global::Sekai.ApiData.MasterMysekaiCustomFixture masterCustomFixture, Sekai.Constants.ResourceType resourceType, global::System.Action<global::Sekai.Mysekai.FixtureSelectorEventData> callBack, bool isAllowedToSetup, global::System.Threading.CancellationToken ct)
		{
			_callBack = callBack;
			_selectedObj = obj;
			_resourceType = resourceType;
			_fixtureID = masterCustomFixture.mysekaiFixtureId;
			_isAllowedToSetup = isAllowedToSetup;
			_isNeedRotator = CanRotateAttachedFixture(masterCustomFixture);
			if (clone != null)
			{
				UnityEngine.Object.Destroy(clone);
			}
			if (_selectedObj != null)
			{
				string value = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixture(masterCustomFixture.mysekaiFixtureId)?.name;
				_fixtureName.SetText(value);
				_fixtureName.gameObject.SetActive(value: true);
				SetupApplyButton();
				SetupSelectSlider();
				await SetModel(_resourceType, ct);
			}
			else
			{
				SetupEmpty();
			}
		}

		public void SetupEmpty()
		{
			if (clone != null)
			{
				UnityEngine.Object.Destroy(clone);
			}
			_applyButton.enabled = false;
			_slider.gameObject.SetActive(value: false);
			_fixtureName.gameObject.SetActive(value: false);
			_object3DPreview.Release();
			_object3DPreview.HideLoadingCircle();
		}

		private void SetupApplyButton()
		{
			_applyButton.SetActive(isActive: true);
			_applyButton.enabled = _isAllowedToSetup;
			_canNotSetupLabel.SetActive(!_isAllowedToSetup);
			_applyButton.RemoveAllAndAddListener(OnClickApplyButton);
		}

		private void OnClickApplyButton()
		{
			global::Sekai.Mysekai.FixtureSelectorEventData obj = SetFixtureSelectorEventData();
			global::Sekai.ScreenManager.Instance.HideBackground();
			_callBack?.Invoke(obj);
		}

		private bool CanRotateAttachedFixture(global::Sekai.ApiData.MasterMysekaiCustomFixture mysekaiCustomFixture)
		{
			if (mysekaiCustomFixture != null)
			{
				global::Sekai.ApiData.MasterMysekaiFixture masterFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixture(mysekaiCustomFixture.mysekaiFixtureId);
				if (masterFixture == null)
				{
					return false;
				}
				if ((masterFixture.SettableLayoutType | global::Sekai.MysekaiSettableLayoutType.wall_appearance) == global::Sekai.MysekaiSettableLayoutType.wall_appearance)
				{
					return false;
				}
				global::Sekai.MysekaiCustomFixtureOrnamentType mysekaiCustomFixtureOrnamentType = mysekaiCustomFixture.MysekaiCustomFixtureOrnamentType;
				return ((int)(mysekaiCustomFixtureOrnamentType & global::Sekai.MysekaiCustomFixtureOrnamentType.mysekai_photo) | (int)((uint)mysekaiCustomFixtureOrnamentType >> 2 << 2)) == 0;
			}
			return false;
		}

		private global::Sekai.Mysekai.FixtureSelectorEventData SetFixtureSelectorEventData()
		{
			Sekai.Constants.ResourceType resourceType = _resourceType;
			string photoImagePath = string.Empty;
			int photoSeq;
			int num;
			int level;
			int attachFixtureAngle;
			int wordID;
			int photoFlameID;
			bool isHonorReverse;
			global::Sekai.HonorViewType honorViewType;
			int missionProgress;
			int honorBackgroundId;
			int honorWordId;
			switch (resourceType)
			{
			case Sekai.Constants.ResourceType.mysekai_photo:
			{
				global::Sekai.ApiData.UserMysekaiPhoto currPhotoData = _currPhotoData;
				photoImagePath = currPhotoData.imagePath;
				photoSeq = currPhotoData.seq;
				num = currPhotoData.mysekaiPhotoDecorationId;
				level = 0;
				attachFixtureAngle = 0;
				wordID = 0;
				photoFlameID = num;
				isHonorReverse = false;
				honorViewType = global::Sekai.HonorViewType.none;
				missionProgress = 0;
				honorBackgroundId = 0;
				honorWordId = 0;
				break;
			}
			case Sekai.Constants.ResourceType.mysekai_music_record:
			{
				object selectedObj = _selectedObj;
				if (selectedObj != null && selectedObj is global::Sekai.Mysekai.MysekaiMusicRecordModel)
				{
					num = (selectedObj as global::Sekai.Mysekai.MysekaiMusicRecordModel).SelectedId;
					attachFixtureAngle = 0;
					level = 0;
					wordID = 0;
					photoSeq = 0;
					photoFlameID = 0;
					isHonorReverse = false;
					honorViewType = global::Sekai.HonorViewType.none;
					missionProgress = 0;
					honorBackgroundId = 0;
					honorWordId = 0;
				}
				else
				{
					num = 0;
					level = 0;
					attachFixtureAngle = 0;
					wordID = 0;
					photoSeq = 0;
					photoFlameID = 0;
					isHonorReverse = false;
					honorViewType = global::Sekai.HonorViewType.none;
					missionProgress = 0;
					honorBackgroundId = 0;
					honorWordId = 0;
				}
				break;
			}
			case Sekai.Constants.ResourceType.bonds_honor:
			{
				bool isReverse = _currBondsHonorData.isReverse;
				wordID = _currBondsHonorData.wordId;
				num = _currBondsHonorData.honorId;
				level = _currBondsHonorData.level;
				honorViewType = _currBondsHonorData.honorViewType;
				bool flag = isReverse;
				honorWordId = 0;
				honorBackgroundId = 0;
				missionProgress = 0;
				isHonorReverse = flag;
				photoFlameID = 0;
				photoSeq = 0;
				attachFixtureAngle = 0;
				break;
			}
			default:
				num = _currData.resourceId;
				attachFixtureAngle = _currAttachFixtureAngle;
				level = 0;
				wordID = 0;
				photoSeq = 0;
				photoFlameID = 0;
				isHonorReverse = false;
				honorViewType = global::Sekai.HonorViewType.none;
				missionProgress = 0;
				honorBackgroundId = 0;
				honorWordId = 0;
				break;
			case Sekai.Constants.ResourceType.honor:
			{
				global::Sekai.HonorUtility.ViewData currHonorData = _currHonorData;
				global::Sekai.MasterHonor masterData = currHonorData.MasterData;
				level = currHonorData.UserData.level;
				num = masterData.id;
				missionProgress = global::Sekai.HonorUtility.TryFindUserHonorMissionProgress(userHonorMissions: global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetHonorMissionMap().Values.ToArray(), masterHonor: _currHonorData.MasterData);
				global::Sekai.HonorUtility.ViewData currHonorData2 = _currHonorData;
				honorBackgroundId = currHonorData2.HonorBackgroundId;
				honorWordId = currHonorData2.HonorWordId;
				attachFixtureAngle = 0;
				wordID = 0;
				photoSeq = 0;
				photoFlameID = 0;
				isHonorReverse = false;
				honorViewType = global::Sekai.HonorViewType.none;
				break;
			}
			}
			int fixtureId = fixtureController.FixtureId;
			int colorId = fixtureController.ColorId;
			global::Sekai.Mysekai.FixtureCustomData customData = fixtureController.CustomData;
			global::Sekai.Mysekai.FixtureSelectorEventData fixtureSelectorEventData = new global::Sekai.Mysekai.FixtureSelectorEventData(musicAssetVariantId: fixtureController.CustomData.MusicAssetVariantId, fixtureId: fixtureId, textureId: colorId, resourceId: num, customFixtureId: customData.CustomFixtureId, level: level, attachFixtureAngle: attachFixtureAngle, isBondsHonor: _resourceType == Sekai.Constants.ResourceType.bonds_honor, wordID: wordID, photoImagePath: photoImagePath, photoSeq: photoSeq, photoFlameID: photoFlameID, isHonorReverse: isHonorReverse, honorViewType: honorViewType, missionProgress: missionProgress, honorBackgroundId: honorBackgroundId, honorWordId: honorWordId);
			fixtureSelectorEventData.IsNeedCustom = false;
			return fixtureSelectorEventData;
		}

		private void SetupSelectSlider()
		{
			global::Sekai.UI.UIPartsSelectCost slider = _slider;
			_currAttachFixtureAngle = 0;
			slider.gameObject.SetActive(_isNeedRotator);
			if (_isNeedRotator)
			{
				global::Sekai.UI.UIPartsSelectCost.ViewData data = new global::Sekai.UI.UIPartsSelectCost.ViewData(0, -45, 45, OnChangedConvertCount);
				_slider.Setup(data);
			}
		}

		private void OnChangedConvertCount(int count)
		{
			RotateAttachedFixture(count);
		}

		private async global::Cysharp.Threading.Tasks.UniTask SetModel(Sekai.Constants.ResourceType resourceType, global::System.Threading.CancellationToken ct)
		{
			switch (resourceType)
			{
			case Sekai.Constants.ResourceType.honor:
			{
				object selectedObj4 = _selectedObj;
				if (selectedObj4 != null)
				{
					_currHonorData = selectedObj4 as global::Sekai.HonorUtility.ViewData;
					if (selectedObj4 is global::Sekai.HonorUtility.ViewData)
					{
					}
				}
				else
				{
					_currHonorData = null;
				}
				break;
			}
			default:
			{
				object selectedObj3 = _selectedObj;
				if (selectedObj3 != null)
				{
					_currData = selectedObj3 as global::Sekai.UserResource;
					if (selectedObj3 is global::Sekai.UserResource)
					{
					}
				}
				else
				{
					_currData = null;
				}
				break;
			}
			case Sekai.Constants.ResourceType.bonds_honor:
			{
				object selectedObj2 = _selectedObj;
				if (selectedObj2 == null)
				{
					throw new global::System.NullReferenceException();
				}
				_currBondsHonorData = (global::Sekai.BondsUtility.BondsHonorStruct)selectedObj2;
				break;
			}
			case Sekai.Constants.ResourceType.mysekai_photo:
			{
				object selectedObj = _selectedObj;
				if (selectedObj != null)
				{
					_currPhotoData = selectedObj as global::Sekai.ApiData.UserMysekaiPhoto;
					if (selectedObj is global::Sekai.ApiData.UserMysekaiPhoto)
					{
					}
				}
				else
				{
					_currPhotoData = null;
				}
				break;
			}
			}
			switch (resourceType)
			{
			case Sekai.Constants.ResourceType.mysekai_photo:
			{
				global::Sekai.ApiData.UserMysekaiPhoto currPhotoData = _currPhotoData;
				if (currPhotoData != null)
				{
					clone = await CreatePhotoModel(currPhotoData.imagePath, currPhotoData.seq, currPhotoData.mysekaiPhotoDecorationId, ct);
					break;
				}
				global::CP.LogUtility.LogError("PhotoData is null");
				return;
			}
			case Sekai.Constants.ResourceType.mysekai_music_record:
			{
				object selectedObj5 = _selectedObj;
				if (selectedObj5 != null && selectedObj5 is global::Sekai.Mysekai.MysekaiMusicRecordModel)
				{
					clone = await CreateMusicRecordModel(selectedObj5 as global::Sekai.Mysekai.MysekaiMusicRecordModel, ct);
				}
				break;
			}
			case Sekai.Constants.ResourceType.bonds_honor:
				clone = await CreateBondsHonorModel(_currBondsHonorData.honorId, _currBondsHonorData.level, _currBondsHonorData.wordId, _currBondsHonorData.honorViewType, ct);
				break;
			case Sekai.Constants.ResourceType.custom_profile_collection_resource:
				clone = await CreateCollectionPenlightModel(_currData.resourceId, global::Sekai.MysekaiCustomFixtureOrnamentType.custom_profile_resource_collection, ct);
				break;
			case Sekai.Constants.ResourceType.penlight:
				clone = await CreateCollectionPenlightModel(_currData.resourceId, global::Sekai.MysekaiCustomFixtureOrnamentType.penlight, ct);
				break;
			case Sekai.Constants.ResourceType.honor:
			{
				int honorLevel = _currHonorData.UserData?.level ?? 1;
				int missionProgress = global::Sekai.HonorUtility.TryFindUserHonorMissionProgress(userHonorMissions: global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetHonorMissionMap().Values.ToArray(), masterHonor: _currHonorData.MasterData);
				global::Sekai.HonorUtility.ViewData currHonorData = _currHonorData;
				clone = await CreateHonorModel(currHonorData.MasterData.id, honorLevel, missionProgress, currHonorData.HonorBackgroundId, currHonorData.HonorWordId, ct);
				break;
			}
			}
			_object3DPreview.Setup(clone, _isNeedRotator, CalcPreviewScale(), 0.5f, fixtureController);
			_object3DPreview.gameObject.SetActive(value: true);
		}

		private float CalcPreviewScale()
		{
			global::UnityEngine.Rect rect = (_object3DPreview.transform as global::UnityEngine.RectTransform).rect;
			float previewSize = _object3DPreview.PreviewSize;
			float previewScale = _previewScale;
			return rect.width / previewSize * previewScale;
		}

		private void RotateAttachedFixture(int angle)
		{
			global::Sekai.Mysekai.FixtureController fixtureController = this.fixtureController;
			_currAttachFixtureAngle = angle;
			fixtureController.RotateCustomFixtureAttach(angle);
		}

		private async global::Cysharp.Threading.Tasks.UniTask<global::UnityEngine.GameObject> CreateCollectionPenlightModel(int resourceId, global::Sekai.MysekaiCustomFixtureOrnamentType fixtureOrnamentType, global::System.Threading.CancellationToken ct)
		{
			global::Sekai.CustomProfile.MasterResource masterResource = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.CustomProfileResourcesTable[Sekai.CustomProfile.ResourceType.collection].FirstOrDefault((global::Sekai.CustomProfile.MasterResource item) => item.id == resourceId);
			global::Sekai.ApiData.MasterMysekaiCustomFixture masterCustomFixture;
			if (fixtureOrnamentType != global::Sekai.MysekaiCustomFixtureOrnamentType.custom_profile_resource_collection)
			{
				if (fixtureOrnamentType != global::Sekai.MysekaiCustomFixtureOrnamentType.penlight)
				{
					global::CP.LogUtility.LogError("Unknown fixtureOrnamentType:   " + fixtureOrnamentType);
					goto IL_0278;
				}
				masterCustomFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCustomFixture(_fixtureID, fixtureOrnamentType);
			}
			else
			{
				masterCustomFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCustomFixture(_fixtureID, fixtureOrnamentType, masterResource.CustomProfileResourceCollectionType);
			}
			global::UnityEngine.GameObject result;
			if (masterCustomFixture != null)
			{
				fixtureController = await global::Sekai.Mysekai.FixtureFactory.CreateCustomFixtureAsync(masterCustomFixture.id, resourceId, new global::Sekai.Mysekai.MysekaiUniqueID(), global::Sekai.Mysekai.MysekaiLayoutType.none, 0, ct);
				result = fixtureController.ViewObject;
				return result;
			}
			IL_0278:
			global::CP.LogUtility.LogError("fixtureOrnamentType: " + fixtureOrnamentType.ToString() + "  _fixtureID:  " + _fixtureID + "   CollectionType: " + masterResource.customProfileResourceCollectionType);
			result = null;
			return result;
		}

		private async global::Cysharp.Threading.Tasks.UniTask<global::UnityEngine.GameObject> CreateMusicRecordModel(global::Sekai.Mysekai.MysekaiMusicRecordModel recordModel, global::System.Threading.CancellationToken ct)
		{
			global::Sekai.ApiData.MasterMysekaiCustomFixture masterCustomFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCustomFixture(_fixtureID, global::Sekai.MysekaiCustomFixtureOrnamentType.mysekai_music_record);
			fixtureController = await global::Sekai.Mysekai.FixtureFactory.CreateCustomRecordJacketFixtureAsync(masterCustomFixture.id, recordModel.JacketResourceInfo.Item2, recordModel.SelectedId, new global::Sekai.Mysekai.MysekaiUniqueID(), global::Sekai.Mysekai.MysekaiLayoutType.none, recordModel.MusicAssetVariantId, ct);
			return fixtureController.ViewObject;
		}

		private async global::Cysharp.Threading.Tasks.UniTask<global::UnityEngine.GameObject> CreateHonorModel(int resourceId, int honorLevel, int missionProgress, int honorBackgroundId = 0, int honorWordId = 0, global::System.Threading.CancellationToken token = default(global::System.Threading.CancellationToken))
		{
			fixtureController = await global::Sekai.Mysekai.FixtureFactory.CreateCustomHonorFixtureAsync(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCustomFixture(_fixtureID, global::Sekai.MysekaiCustomFixtureOrnamentType.honor).id, resourceId, honorLevel, missionProgress, new global::Sekai.Mysekai.MysekaiUniqueID(), global::Sekai.Mysekai.MysekaiLayoutType.none, token, honorBackgroundId, honorWordId);
			return fixtureController.ViewObject;
		}

		private async global::Cysharp.Threading.Tasks.UniTask<global::UnityEngine.GameObject> CreateBondsHonorModel(int resourceId, int honorLevel, int wordID, global::Sekai.HonorViewType viewType, global::System.Threading.CancellationToken token = default(global::System.Threading.CancellationToken))
		{
			fixtureController = await global::Sekai.Mysekai.FixtureFactory.CreateCustomBondsHonorFixtureAsync(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCustomFixture(_fixtureID, global::Sekai.MysekaiCustomFixtureOrnamentType.bonds_honor).id, resourceId, viewType, honorLevel, wordID, new global::Sekai.Mysekai.MysekaiUniqueID(), global::Sekai.Mysekai.MysekaiLayoutType.none, token);
			return fixtureController.ViewObject;
		}

		private async global::Cysharp.Threading.Tasks.UniTask<global::UnityEngine.GameObject> CreatePhotoModel(string texPath, int photoSeq, int photoFilmId, global::System.Threading.CancellationToken token = default(global::System.Threading.CancellationToken))
		{
			fixtureController = await global::Sekai.Mysekai.FixtureFactory.CreateCustomPhotoFixtureAsync(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCustomFixture(_fixtureID, global::Sekai.MysekaiCustomFixtureOrnamentType.mysekai_photo).id, texPath, photoSeq, photoFilmId, new global::Sekai.Mysekai.MysekaiUniqueID(), global::Sekai.Mysekai.MysekaiLayoutType.none, token);
			return fixtureController.ViewObject;
		}

		public void Release()
		{
			fixtureController?.Dispose();
			_object3DPreview.Release();
		}
	}
}
