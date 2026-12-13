using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using CP;
using Coffee.UIExtensions;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using Sekai.Extensions;
using Sekai.Rendering.Mysekai;
using Sekai.UI;
using UnityEngine;
using UnityEngine.UI;

namespace Sekai.Mysekai
{
	public sealed class MysekaiPhotoShotView : global::UnityEngine.MonoBehaviour, global::System.IDisposable
	{
		private static readonly float HORIZONTAL_RANGE = 600f;

		private static readonly float VERTICAL_RANGE = 700f;

		private static readonly int FilmDisplayCountMax = 999;

		private const float CALL_DISTANCE = 12f;

		private static readonly string OverlayTexName = "overlay_photoshot_screen";

		private static readonly string FrameTexName = "frame_PhotoShot";

		private static readonly string LineCornerTexName = "line_cornerguide_photoshot";

		private static readonly string PhotoShotBaseTexName = "btn_photoshot_gr_h180";

		private static readonly string CallCharacterTexName = "icon_callout_wh";

		private static readonly string PhotoShotIconTexName = "icon_camera_wh_h80";

		private static readonly string PhotoShotIconBaseTexName = "btn_circle120_lgr";

		private static readonly string PhotoEffectIconTexName = "icon_cameraEffect_h56";

		private static readonly string CallCharacterButtonParticleName = "fx_mysekai_photo_shot_call_character_pt";

		private static readonly string CallCharacterWaveParticleName = "fx_mysekai_photo_shot_call_character_wave";

		private static readonly string TripodIconName = "icon_tripod_wh_h44";

		private static readonly string PhotoAlbumIconName = "icon_photoalbum_wh_h42";

		private static readonly string DofTextImageName = "txt_photoshot_blur";

		private static readonly string RemainCountTextImageName = "txt_photoshot_filmCount";

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.CanvasGroup _canvasGroup;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage _overlayImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage _frameImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage[] _lineCornerImageList;

		[global::UnityEngine.SerializeField]
		private PhotoShotPlayerHeadUpDisplay _playerHeadUpDisplay;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsToggle _switchEditModeToggle;

		[global::UnityEngine.SerializeField]
		private global::Sekai.VirtualLiveAvatarMotionSelector _avatarMotionSelector;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage _photoShotBaseImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage _photoShotIconImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _photoShotButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage _photoShotCoverBaseImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage _photoShotIconCoverImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _photoShotCoverButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _callCharacterButton;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _callCharacterButtonCover;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage _callCharacterButtonIcon;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage _callCharacterButtonCoverIcon;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.UI.Graphic[] _callCharacterButtonGraphics;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.MultiButtonTapEffect _callCharacterButtonTapEffect;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform _callCharacterWaveParticleRoot;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage[] _iconBaseImageList;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage _photoEffectIconImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _openAvatarMotionSelectorButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _showsSelectPhotoEffectDialogButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _openPhotoAlbumButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomSlider _dofAdjustSlider;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage[] _tripodIconList;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage _photoAlbumIcon;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _remainFilmCount;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage _remainFilmCountBg;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage _dofTextImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage _remainCountTextImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.TutorialGuide _callCharacterTutorialGuidePrefab;

		private global::Coffee.UIExtensions.UIParticle _callCharacterButtonParticle;

		private global::Coffee.UIExtensions.UIParticle _callCharacterWaveParticle;

		private global::System.Action<bool> _onSwitchEditMode;

		private global::System.Action<int> _onSelectAvatarMotion;

		private global::System.Action _onShowsSelectPhotoEffectDialog;

		private global::System.Action<float> _onAdjustDof;

		private global::System.Action<global::UnityEngine.Texture2D> _onPhotoShot;

		private global::UnityEngine.GameObject _callCharacterButtonParticleObj;

		private global::System.Threading.CancellationTokenSource _callCharacterCancellationTokenSource;

		public void Setup(global::Sekai.AssetBundleLoader assetBundleLoader, bool isEditAvatarMode, global::System.Action<bool> onSwitchEditMode, global::System.Action<int> onSelectAvatarMotion, global::System.Action onShowsSelectPhotoEffectDialog, global::System.Action onShowPhotoAlbum, global::System.Action<float> onAdjustDof, global::System.Action<global::UnityEngine.Texture2D> onPhotoShot, bool enableCallCharacterTutorialGuide)
		{
			SetupImages(assetBundleLoader);
			SetupSwitchEditModeToggle(isEditAvatarMode);
			_openAvatarMotionSelectorButton.enabled = isEditAvatarMode;
			_openAvatarMotionSelectorButton.RemoveAllAndAddListener(OpenAvatarMotionSelector);
			_showsSelectPhotoEffectDialogButton.RemoveAllAndAddListener(OnShowsSelectPhotoEffectDialog);
			_photoShotButton.RemoveAllAndAddListener(OnPhotoShot);
			_photoShotCoverButton.RemoveAllAndAddListener(OnEmptyPhotoShot);
			_callCharacterButton.enabled = enableCallCharacterTutorialGuide;
			_callCharacterButtonCover.SetActive(!enableCallCharacterTutorialGuide);
			_callCharacterButton.RemoveAllAndAddListener(OnCallCharacter);
			_openPhotoAlbumButton.RemoveAllAndAddListener(onShowPhotoAlbum);
			_onSwitchEditMode = onSwitchEditMode;
			_onSelectAvatarMotion = onSelectAvatarMotion;
			_onShowsSelectPhotoEffectDialog = onShowsSelectPhotoEffectDialog;
			_onAdjustDof = onAdjustDof;
			_onPhotoShot = onPhotoShot;
			_playerHeadUpDisplay.Setup();
			SetupAvatarMotionSelector();
			SetupDofAdjustSlider();
			UpdateRemainFilmCount();
		}

		private void SetupImages(global::Sekai.AssetBundleLoader assetBundleLoader)
		{
			if (assetBundleLoader == null)
			{
				return;
			}
			_overlayImage.sprite = assetBundleLoader.LoadResource<global::UnityEngine.Sprite>(OverlayTexName);
			_frameImage.sprite = assetBundleLoader.LoadResource<global::UnityEngine.Sprite>(FrameTexName);
			_callCharacterButtonParticleObj = UnityEngine.Object.Instantiate(assetBundleLoader.LoadResource<global::UnityEngine.GameObject>(CallCharacterButtonParticleName), _callCharacterButton.transform, worldPositionStays: true);
			_callCharacterButtonParticle = _callCharacterButtonParticleObj.GetComponentInChildren<global::Coffee.UIExtensions.UIParticle>();
			_callCharacterButtonParticle.gameObject.SetActive(value: false);
			_callCharacterButtonParticleObj.transform.localPosition = global::UnityEngine.Vector3.zero;
			_callCharacterButtonIcon.texture = assetBundleLoader.LoadResource<global::UnityEngine.Texture2D>(CallCharacterTexName);
			_callCharacterButtonCoverIcon.texture = assetBundleLoader.LoadResource<global::UnityEngine.Texture2D>(CallCharacterTexName);
			SetupCallCharacterWaveParticle(assetBundleLoader);
			global::Sekai.UI.CustomImage[] lineCornerImageList = _lineCornerImageList;
			if (lineCornerImageList.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					lineCornerImageList[(nint)num].sprite = assetBundleLoader.LoadResource<global::UnityEngine.Sprite>(LineCornerTexName);
					if (num2 + 1 >= lineCornerImageList.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
			}
			_photoShotBaseImage.texture = assetBundleLoader.LoadResource<global::UnityEngine.Texture2D>(PhotoShotBaseTexName);
			_photoShotIconImage.texture = assetBundleLoader.LoadResource<global::UnityEngine.Texture2D>(PhotoShotIconTexName);
			_photoShotCoverBaseImage.texture = assetBundleLoader.LoadResource<global::UnityEngine.Texture2D>(PhotoShotBaseTexName);
			_photoShotIconCoverImage.texture = assetBundleLoader.LoadResource<global::UnityEngine.Texture2D>(PhotoShotIconTexName);
			global::Sekai.UI.CustomRawImage[] iconBaseImageList = _iconBaseImageList;
			if (iconBaseImageList.Length >= 1)
			{
				long num3 = 0L;
				int num4 = 0;
				while (true)
				{
					iconBaseImageList[(nint)num3].texture = assetBundleLoader.LoadResource<global::UnityEngine.Texture2D>(PhotoShotIconBaseTexName);
					if (num4 + 1 >= iconBaseImageList.Length)
					{
						break;
					}
					num3 = (uint)(num4 + 1);
					num4++;
				}
			}
			_photoEffectIconImage.texture = assetBundleLoader.LoadResource<global::UnityEngine.Texture2D>(PhotoEffectIconTexName);
			global::Sekai.UI.CustomImage[] tripodIconList = _tripodIconList;
			if (tripodIconList.Length >= 1)
			{
				long num5 = 0L;
				int num6 = 0;
				while (true)
				{
					tripodIconList[(nint)num5].sprite = assetBundleLoader.LoadResource<global::UnityEngine.Sprite>(TripodIconName);
					if (num6 + 1 >= tripodIconList.Length)
					{
						break;
					}
					num5 = (uint)(num6 + 1);
					num6++;
				}
			}
			_photoAlbumIcon.sprite = assetBundleLoader.LoadResource<global::UnityEngine.Sprite>(PhotoAlbumIconName);
			_dofTextImage.texture = assetBundleLoader.LoadResource<global::UnityEngine.Texture2D>(DofTextImageName);
			_remainCountTextImage.texture = assetBundleLoader.LoadResource<global::UnityEngine.Texture2D>(RemainCountTextImageName);
		}

		private void SetupCallCharacterWaveParticle(global::Sekai.AssetBundleLoader assetBundleLoader)
		{
			_callCharacterWaveParticleRoot.DestroyAllChildren();
			global::UnityEngine.GameObject gameObject = assetBundleLoader.LoadResource<global::UnityEngine.GameObject>(CallCharacterWaveParticleName);
			object[] args;
			string formatMessage;
			if (global::CP.GameObjectUtility.IsNull(gameObject))
			{
				args = global::System.Array.Empty<object>();
				formatMessage = "キャラクター呼び出し波紋パーティクルPrefabがnullです。";
			}
			else
			{
				global::UnityEngine.GameObject gameObject2 = UnityEngine.Object.Instantiate(gameObject, _callCharacterWaveParticleRoot);
				gameObject2.transform.position = _callCharacterButton.transform.position;
				_callCharacterWaveParticle = gameObject2.GetComponentInChildren<global::Coffee.UIExtensions.UIParticle>(includeInactive: true);
				if (!global::CP.GameObjectUtility.IsNull(_callCharacterWaveParticle))
				{
					_callCharacterWaveParticle.Clear();
					_callCharacterWaveParticle.Stop();
					_callCharacterWaveParticle.gameObject.SetActive(value: false);
					return;
				}
				args = global::System.Array.Empty<object>();
				formatMessage = "キャラクター呼び出し波紋パーティクルがnullです。";
			}
			global::CP.LogUtility.LogError(formatMessage, args);
		}

		public void ShowCallCharacterTutorialGuide()
		{
			object[] args;
			string formatMessage;
			if (_callCharacterTutorialGuidePrefab == null)
			{
				args = global::System.Array.Empty<object>();
				formatMessage = "キャラクター呼び出しチュートリアルガイドPrefabがnullです。";
			}
			else
			{
				global::Sekai.TutorialGuide guide = global::CP.GameObjectUtility.Instantiate<global::Sekai.TutorialGuide>(_callCharacterTutorialGuidePrefab.gameObject, global::Sekai.ScreenManager.Instance.GetLayerObject(global::Sekai.DisplayLayerType.Layer_Loading).transform);
				if (!(guide == null))
				{
					global::Sekai.UI.CustomButton callCharacterButton = _callCharacterButton;
					guide.SetupTapNavigate(callCharacterButton.gameObject, onClickCover: () =>
					{
						guide.RestoreTargetButton();
						guide.Kill();
					}, balloonText: global::Sekai.WordingManager.Get("MSG_MYSEKAI_TUTORIAL_CALL_CHARACTER_IN_PHOTO_MODE"), positionOffset: new global::UnityEngine.Vector2
					{
						y = 40f
					}, targetButton: null, cursorType: global::Sekai.UIPartsTutorialCursor.CursorType.Balloon);
					return;
				}
				args = global::System.Array.Empty<object>();
				formatMessage = "キャラクター呼び出しチュートリアルガイドがnullです。";
			}
			global::CP.LogUtility.LogError(formatMessage, args);
		}

		private void Update()
		{
			global::UnityEngine.Transform spine = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.PlayerAvatarView.Spine;
			if (!(spine == null))
			{
				_playerHeadUpDisplay.UpdatePosition(spine.position);
			}
		}

		public void SwitchPlayerHeadUpDisplay(bool show)
		{
			PhotoShotPlayerHeadUpDisplay playerHeadUpDisplay = _playerHeadUpDisplay;
			if (show)
			{
				playerHeadUpDisplay.Show();
			}
			else
			{
				playerHeadUpDisplay.Hide();
			}
		}

		private void SwitchAvatarMotionSelector(bool isAvatarMode)
		{
			_openAvatarMotionSelectorButton.enabled = isAvatarMode;
		}

		private void SetupSwitchEditModeToggle(bool isEditAvatarMode)
		{
			_switchEditModeToggle.Setup((!isEditAvatarMode) ? global::Sekai.UIPartsToggleBase.State.Off : global::Sekai.UIPartsToggleBase.State.On);
			_switchEditModeToggle.OnToggleOn = () =>
			{
				_onSwitchEditMode?.Invoke(obj: true);
			};
			_switchEditModeToggle.OnToggleOff = () =>
			{
				_onSwitchEditMode?.Invoke(obj: false);
			};
		}

		public void RefreshSwitchEditModeToggle(bool isEditAvatarMode)
		{
			_switchEditModeToggle.Setup((!isEditAvatarMode) ? global::Sekai.UIPartsToggleBase.State.Off : global::Sekai.UIPartsToggleBase.State.On);
		}

		public void UpdateRemainFilmCount()
		{
			int mysekaiPhotoFilmCount = MysekaiPhotoShotUtility.GetMysekaiPhotoFilmCount();
			_remainFilmCount.SetNumericReplaceIfExceedsThreshold(mysekaiPhotoFilmCount, FilmDisplayCountMax, global::Sekai.WordingManager.Get("WORD_MYSEKAI_ITEM_MAX"));
			_remainFilmCountBg.SetActive(mysekaiPhotoFilmCount < 1);
			_photoShotButton.enabled = mysekaiPhotoFilmCount > 0;
		}

		public void SwitchEditMode(bool isEditAvatarMode)
		{
			_openAvatarMotionSelectorButton.enabled = isEditAvatarMode;
		}

		private void OnSwitchEditMode(bool isEditAvatarMode)
		{
			_onSwitchEditMode?.Invoke(isEditAvatarMode);
		}

		private void SetupAvatarMotionSelector()
		{
			_avatarMotionSelector.Setup();
			_avatarMotionSelector.OnClickEmote = OnSelectedAvatarMotion;
		}

		private void OnSelectedAvatarMotion(int motionId)
		{
			_onSelectAvatarMotion?.Invoke(motionId);
		}

		private void OpenAvatarMotionSelector()
		{
			_avatarMotionSelector.Open();
		}

		private void OnShowsSelectPhotoEffectDialog()
		{
			_onShowsSelectPhotoEffectDialog?.Invoke();
		}

		private void OnPhotoShot()
		{
			if (global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.ExistsInstance)
			{
				global::Sekai.VirtualLiveAvatarMotionSelector avatarMotionSelector = _avatarMotionSelector;
				if (avatarMotionSelector.IsOpen)
				{
					avatarMotionSelector.Close();
				}
				MysekaiScreenShotCreator mysekaiScreenShotCreator = new MysekaiScreenShotCreator(global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.FieldCamera.GetComponent<global::UnityEngine.Camera>());
				global::UnityEngine.Rect rect = _frameImage.rectTransform.rect;
				float scaleFactor = global::Sekai.ScreenManager.Instance.RootCanvas.scaleFactor;
				int width;
				if (rect.width * scaleFactor == float.PositiveInfinity)
				{
					width = int.MinValue;
				}
				else
				{
					float num = rect.width * scaleFactor;
					width = ((num == num) ? ((!(num < 2.1474836E+09f)) ? int.MaxValue : ((num > -2.1474836E+09f) ? ((int)num) : int.MinValue)) : 0);
				}
				int height;
				if (rect.height * scaleFactor == float.PositiveInfinity)
				{
					height = int.MinValue;
				}
				else
				{
					float num2 = rect.height * scaleFactor;
					height = ((num2 == num2) ? ((!(num2 < 2.1474836E+09f)) ? int.MaxValue : ((num2 > -2.1474836E+09f) ? ((int)num2) : int.MinValue)) : 0);
				}
				global::UnityEngine.Texture2D obj = mysekaiScreenShotCreator.CaptureScreenShot(width, height);
				global::Sekai.MSPlayer.MSShot.SavePhotoCopy(obj);
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.ChangeGameState, new ChangeGameStateEventData(GameStateType.PhotoShot));
				_onPhotoShot?.Invoke(obj);
				return;
			}
			throw new global::System.ArgumentException("FieldCameraManagerのインスタンスが存在しません。");
		}

		private void OnEmptyPhotoShot()
		{
			MysekaiPhotoShotUtility.ShowMysekaiPhotoFilmEmptyDialog();
		}

		private void OnCallCharacter()
		{
			OnCallCharacterAsync().Forget();
		}

		private async global::Cysharp.Threading.Tasks.UniTask OnCallCharacterAsync()
		{
			SetNpcPhotoMode();
			await PlayCallCharacterEffectAsync();
		}

		private void SetNpcPhotoMode()
		{
			global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> visibleNPC = GetVisibleNPC();
			global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> list = visibleNPC.Where((NPCAvatarPresenter npc) =>
			{
				global::UnityEngine.Vector3 position = npc.Position;
				global::UnityEngine.Vector3 position2 = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.FieldCamera.ViewCamera.transform.position;
				return (float)global::System.Math.Sqrt((position.z - position2.z) * (position.z - position2.z) + ((position.x - position2.x) * (position.x - position2.x) + (position.y - position2.y) * (position.y - position2.y))) < 12f;
			}).ToList();
			if (visibleNPC.Count < 1)
			{
				return;
			}
			foreach (NPCAvatarPresenter item in list)
			{
				item.ForceChangePhotoMode();
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.PhotoShotCallCharacter, new PhotoShotCallCharacterEventData(MysekaiEventType.Gesture, item.CharacterUnitId));
				item.SetBlinkEnabled(isEnable: true);
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask PlayCallCharacterEffectAsync()
		{
			_callCharacterButton.enabled = false;
			_callCharacterButtonTapEffect.KillFadeTween();
			_callCharacterButtonGraphics.ForEach((global::UnityEngine.UI.Graphic x) =>
			{
				x.color = global::Sekai.ColorUtility.COLOR_TAP_GN_1;
			});
			if (!global::CP.GameObjectUtility.IsNull(_callCharacterWaveParticle))
			{
				_callCharacterWaveParticle.gameObject.SetActive(value: true);
				_callCharacterWaveParticle.Play();
			}
			if (!global::CP.GameObjectUtility.IsNull(_callCharacterButtonParticle))
			{
				_callCharacterButtonParticle.gameObject.SetActive(value: true);
				global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeCreate(ref _callCharacterCancellationTokenSource);
				await global::Sekai.Extensions.UIParticleExtensions.PlayAsync(_callCharacterButtonParticle, _callCharacterCancellationTokenSource.Token);
				global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose(ref _callCharacterCancellationTokenSource);
			}
			if (!global::CP.GameObjectUtility.IsNull(_callCharacterWaveParticle))
			{
				_callCharacterWaveParticle.Stop();
				_callCharacterWaveParticle.gameObject.SetActive(value: false);
			}
			if (!global::CP.GameObjectUtility.IsNull(_callCharacterButtonParticle))
			{
				_callCharacterButtonParticle.Stop();
				_callCharacterButtonParticle.gameObject.SetActive(value: false);
			}
			_callCharacterButton.enabled = true;
			global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeCreate(ref _callCharacterCancellationTokenSource);
			await global::Cysharp.Threading.Tasks.UniTask.WhenAll(_callCharacterButtonGraphics.Select((global::UnityEngine.UI.Graphic x) => x.DOColor(global::Sekai.ColorUtility.COLOR_BASE_WH, 0.2f).ToAwaiter().ToUniTask(_callCharacterCancellationTokenSource.Token)));
			global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose(ref _callCharacterCancellationTokenSource);
		}

		private global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> GetVisibleNPC()
		{
			global::UnityEngine.Camera viewCamera = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.FieldCamera.ViewCamera;
			global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> list = new global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter>();
			float hORIZONTAL_RANGE = HORIZONTAL_RANGE;
			int width = global::UnityEngine.Screen.width;
			float vERTICAL_RANGE = VERTICAL_RANGE;
			int height = global::UnityEngine.Screen.height;
			foreach (NPCAvatarPresenter nPC in global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.NPCList)
			{
				if (CheckNPCPositionBoundingBox(viewCamera, nPC, hORIZONTAL_RANGE / (float)width, vERTICAL_RANGE / (float)height))
				{
					list.Add(nPC);
				}
			}
			return list;
		}

		private static bool CheckNPCPositionBoundingBox(global::UnityEngine.Camera viewCamera, NPCAvatarPresenter npc, float horizontalRange, float verticalRange)
		{
			global::UnityEngine.SkinnedMeshRenderer[] componentsInChildren = npc.GetViewTransform().GetComponentsInChildren<global::UnityEngine.SkinnedMeshRenderer>();
			if (componentsInChildren == null)
			{
				return false;
			}
			global::System.Collections.Generic.List<global::UnityEngine.Bounds> list = new global::System.Collections.Generic.List<global::UnityEngine.Bounds>();
			if (componentsInChildren.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					list.Add(componentsInChildren[(nint)num].bounds);
					if (num2 + 1 >= componentsInChildren.Length)
					{
						break;
					}
					num++;
					num2++;
				}
			}
			if (list.Count != 0)
			{
				global::System.Collections.Generic.List<global::UnityEngine.Bounds>.Enumerator enumerator = list.GetEnumerator();
				bool flag;
				int num7;
				while (true)
				{
					IL_0154:
					try
					{
						flag = enumerator.MoveNext();
						if (flag)
						{
							global::UnityEngine.Vector3[] array = new global::UnityEngine.Vector3[8];
							int num3 = array.Length;
							array[0] = new global::UnityEngine.Vector3
							{
								x = enumerator.Current.center.x - enumerator.Current.extents.x,
								y = enumerator.Current.center.y - enumerator.Current.extents.y,
								z = enumerator.Current.center.z - enumerator.Current.extents.z
							};
							if (num3 == 1)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							array[1] = new global::UnityEngine.Vector3
							{
								x = enumerator.Current.center.x - enumerator.Current.extents.x,
								y = enumerator.Current.center.y - enumerator.Current.extents.y,
								z = enumerator.Current.center.z + enumerator.Current.extents.z
							};
							array[2] = new global::UnityEngine.Vector3
							{
								x = enumerator.Current.center.x - enumerator.Current.extents.x,
								y = enumerator.Current.center.y + enumerator.Current.extents.y,
								z = enumerator.Current.center.z - enumerator.Current.extents.z
							};
							if (num3 == 3)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							array[3] = new global::UnityEngine.Vector3
							{
								x = enumerator.Current.center.x - enumerator.Current.extents.x,
								y = enumerator.Current.center.y + enumerator.Current.extents.y,
								z = enumerator.Current.center.z + enumerator.Current.extents.z
							};
							array[4] = new global::UnityEngine.Vector3
							{
								x = enumerator.Current.center.x + enumerator.Current.extents.x,
								y = enumerator.Current.center.y - enumerator.Current.extents.y,
								z = enumerator.Current.center.z - enumerator.Current.extents.z
							};
							if (num3 == 5)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							array[5] = new global::UnityEngine.Vector3
							{
								x = enumerator.Current.center.x + enumerator.Current.extents.x,
								y = enumerator.Current.center.y - enumerator.Current.extents.y,
								z = enumerator.Current.center.z + enumerator.Current.extents.z
							};
							array[6] = new global::UnityEngine.Vector3
							{
								x = enumerator.Current.center.x + enumerator.Current.extents.x,
								y = enumerator.Current.center.y + enumerator.Current.extents.y,
								z = enumerator.Current.center.z - enumerator.Current.extents.z
							};
							if (num3 == 7)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							array[7] = new global::UnityEngine.Vector3
							{
								x = enumerator.Current.center.x + enumerator.Current.extents.x,
								y = enumerator.Current.center.y + enumerator.Current.extents.y,
								z = enumerator.Current.center.z + enumerator.Current.extents.z
							};
							if (num3 < 1)
							{
								continue;
							}
							long num4 = 0L;
							uint num5 = (uint)num3;
							while (true)
							{
								if ((uint)num4 >= num5)
								{
									throw new global::System.IndexOutOfRangeException();
								}
								if (viewCamera is null)
								{
									throw new global::System.NullReferenceException();
								}
								global::UnityEngine.Vector3 vector = viewCamera.WorldToViewportPoint(array[(nint)num4]);
								if (vector.x >= 0.5f - horizontalRange * 0.5f && vector.x <= horizontalRange * 0.5f + 0.5f && vector.y >= 0.5f - verticalRange * 0.5f && vector.y <= verticalRange * 0.5f + 0.5f && vector.z > 0f)
								{
									break;
								}
								int num6 = array.Length;
								if (num4 + 1L >= num6)
								{
									goto IL_0154;
								}
								num4++;
								num5 = (uint)num6;
							}
							num7 = 11;
							goto IL_0b02;
						}
					}
					catch (global::System.Exception ex)
					{
						enumerator.Dispose();
						if (ex == null)
						{
							flag = false;
							num7 = 0;
							break;
						}
						throw;
					}
					num7 = 12;
					IL_0b02:
					enumerator.Dispose();
					break;
				}
				return flag && num7 == 11;
			}
			return false;
		}

		private void SetupDofAdjustSlider()
		{
			global::Sekai.Rendering.Mysekai.MysekaiCameraCaptureBridge.DofIntensity = 0f;
			_dofAdjustSlider.onValueChanged.AddListener(OnAdjustDof);
		}

		private void OnAdjustDof(float value)
		{
			_onAdjustDof?.Invoke(value);
		}

		public void RefreshDofAdjustSlider()
		{
			_dofAdjustSlider.value = global::Sekai.Rendering.Mysekai.MysekaiCameraCaptureBridge.DofIntensity;
		}

		public void Show()
		{
			_canvasGroup.alpha = 1f;
			_canvasGroup.interactable = true;
			_canvasGroup.blocksRaycasts = true;
		}

		public void Hide()
		{
			_canvasGroup.alpha = 0f;
			_canvasGroup.interactable = false;
			_canvasGroup.blocksRaycasts = false;
		}

		public void Dispose()
		{
			global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose(ref _callCharacterCancellationTokenSource);
			UnityEngine.Object.Destroy(_callCharacterButtonParticleObj);
			_callCharacterWaveParticleRoot.DestroyAllChildren();
			_onSwitchEditMode = null;
			_onSelectAvatarMotion = null;
			_onShowsSelectPhotoEffectDialog = null;
			_onAdjustDof = null;
			_onPhotoShot = null;
		}
	}
}
