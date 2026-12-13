using System;
using System.Runtime.CompilerServices;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;
using UnityEngine.UI;

namespace Sekai.Mysekai
{
	public sealed class MysekaiBGMPlayerView : global::UnityEngine.MonoBehaviour
	{
		private const string RECORD_ANIMATION_NAME = "fx_mysekai_bgm_select_record";

		private const string BG_SPRITE_NAME = "bg_mysekai_music_player";

		private const string BG_BOTTOM_SPRITE_NAME = "bg_mysekai_music_player_bottom";

		private const string RECORD_BASE_TEXTURE_NAME = "bg_base_circle_h240_wh";

		private const string SET_ON_BGM_BUTTON_TEXTURE_NAME = "btn_bgm_set_on";

		private const string SET_OFF_BGM_BUTTON_TEXTURE_NAME = "btn_bgm_set_off";

		private const string VOCAL_CHANGE_BUTTON_TEXTURE_NAME = "btn_mysekai_vocal_change";

		private const string PLAY_OFF_TEXTURE_NAME = "icon_mysekai_music_prayer_off";

		private const string PLAY_ON_TEXTURE_NAME = "icon_mysekai_music_prayer_on";

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage _jacketThumbnailImage;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _jacketShadow;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsBlurMusicJacket _blurJacket;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _collaborationObj;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _collaborationText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.MusicInfoContent _musicInfoContent;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject[] _playingObjects;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject[] _stoppedObjects;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _switchPlayStatusButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _changeVocalButton;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform _recordAnimationTransform;

		[global::UnityEngine.SerializeField]
		private SystemFixtureIcon _systemFixtureIcon;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage[] _recordBaseImageArray;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage _bgImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage _bgBottomImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage _setOnBgmButtonImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage _setOffBgmButtonImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage _changeVocalButtonImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage _playOffImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage _playOnImage;

		private bool _recordAnimationIsPlayRecord;

		private bool _recordAnimationIsSlideIn;

		private MysekaiBGMRecordPlayer _recordAnimation;

		private global::Sekai.LruAssetCacheHandle<global::UnityEngine.Object> _jacketCacheHandle;

		private global::System.Action _onPlayBGM;

		private global::System.Action _onStopBGM;

		private global::Sekai.AssetBundleLoader _assetBundleLoader;

		public void Init(global::System.Action onPlayBgm, global::System.Action onStopBgm)
		{
			_blurJacket.Initialize();
			_systemFixtureIcon.Setup(global::Sekai.MysekaiSystemFixtureType.music_play).Forget();
			SetupImages();
			_recordAnimation = UnityEngine.Object.Instantiate(_assetBundleLoader.LoadResource<global::UnityEngine.GameObject>("fx_mysekai_bgm_select_record"), _recordAnimationTransform).AddComponent<MysekaiBGMRecordPlayer>();
			_recordAnimation.Setup(onPlayBgm, onStopBgm);
			_onPlayBGM = onPlayBgm;
			_onStopBGM = onStopBgm;
			_recordAnimationIsPlayRecord = false;
			_recordAnimationIsSlideIn = false;
		}

		public void LoadAssetBundle()
		{
			_assetBundleLoader = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundle("mysekai/ui/mysekai_bgm_select");
		}

		public void Setup(MysekaiBGMPlayerViewDataModel viewDataModel)
		{
			if (viewDataModel != null)
			{
				LoadJacket(viewDataModel.JacketAssetBundleName, viewDataModel.JacketAssetBundleFileName).Forget();
				_musicInfoContent.Setup(viewDataModel.MusicInfoContentViewData);
				SetPlayingObjectsActive(viewDataModel.IsSettingMusic);
				_switchPlayStatusButton.enabled = true;
				_switchPlayStatusButton.RemoveAllAndAddListener(viewDataModel.OnSwitchPlayStatus);
				_changeVocalButton.enabled = viewDataModel.IsAllowedToChangeVocal;
				if (viewDataModel.IsAllowedToChangeVocal)
				{
					_changeVocalButton.RemoveAllAndAddListener(viewDataModel.OnChangeVocal);
				}
				SetCollaborationText(viewDataModel);
			}
			else
			{
				SetupEmpty();
			}
		}

		private void SetCollaborationText(MysekaiBGMPlayerViewDataModel viewDataModel)
		{
			if (viewDataModel.MusicCollaborationId != 0)
			{
				global::Sekai.MasterMusicCollaboration masterMusicCollaboration = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMusicCollaboration(viewDataModel.MusicCollaborationId);
				if (masterMusicCollaboration == null)
				{
					_collaborationObj.SetActive(value: false);
					return;
				}
				_collaborationText.text = masterMusicCollaboration.label;
				_collaborationObj.SetActive(value: true);
				global::UnityEngine.Transform transform = _collaborationText.transform;
				global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::UnityEngine.UI.LayoutRebuilder).TypeHandle);
				global::UnityEngine.UI.LayoutRebuilder.ForceRebuildLayoutImmediate((transform is not null) ? (transform as global::UnityEngine.RectTransform) : null);
			}
			else
			{
				_collaborationObj.SetActive(value: false);
			}
		}

		private void SetupImages()
		{
			global::Sekai.AssetBundleLoader assetBundleLoader = _assetBundleLoader;
			_bgImage.sprite = assetBundleLoader.LoadResource<global::UnityEngine.Sprite>("bg_mysekai_music_player");
			_bgImage.type = global::UnityEngine.UI.Image.Type.Sliced;
			global::Sekai.AssetBundleLoader assetBundleLoader2 = _assetBundleLoader;
			_bgBottomImage.sprite = assetBundleLoader2.LoadResource<global::UnityEngine.Sprite>("bg_mysekai_music_player_bottom");
			_bgBottomImage.type = global::UnityEngine.UI.Image.Type.Sliced;
			global::Sekai.UI.CustomRawImage[] recordBaseImageArray = _recordBaseImageArray;
			int num = recordBaseImageArray.Length;
			if (num >= 1)
			{
				int num2 = 0;
				long num3 = 0L;
				while (true)
				{
					if ((uint)num2 >= (uint)num)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					global::Sekai.AssetBundleLoader assetBundleLoader3 = _assetBundleLoader;
					recordBaseImageArray[(nint)num3].texture = assetBundleLoader3.LoadResource<global::UnityEngine.Texture2D>("bg_base_circle_h240_wh");
					num = recordBaseImageArray.Length;
					if (num2 + 1 >= num)
					{
						break;
					}
					num3 = (uint)(num2 + 1);
					num2++;
				}
			}
			global::Sekai.AssetBundleLoader assetBundleLoader4 = _assetBundleLoader;
			_setOnBgmButtonImage.texture = assetBundleLoader4.LoadResource<global::UnityEngine.Texture2D>("btn_bgm_set_on");
			global::Sekai.AssetBundleLoader assetBundleLoader5 = _assetBundleLoader;
			_setOffBgmButtonImage.texture = assetBundleLoader5.LoadResource<global::UnityEngine.Texture2D>("btn_bgm_set_off");
			global::Sekai.AssetBundleLoader assetBundleLoader6 = _assetBundleLoader;
			_changeVocalButtonImage.texture = assetBundleLoader6.LoadResource<global::UnityEngine.Texture2D>("btn_mysekai_vocal_change");
			global::Sekai.AssetBundleLoader assetBundleLoader7 = _assetBundleLoader;
			_playOffImage.texture = assetBundleLoader7.LoadResource<global::UnityEngine.Texture2D>("icon_mysekai_music_prayer_off");
			global::Sekai.AssetBundleLoader assetBundleLoader8 = _assetBundleLoader;
			_playOnImage.texture = assetBundleLoader8.LoadResource<global::UnityEngine.Texture2D>("icon_mysekai_music_prayer_on");
		}

		private void SetupEmpty()
		{
			_jacketThumbnailImage.texture = null;
			_jacketThumbnailImage.enabled = false;
			_jacketShadow.SetActive(value: false);
			_blurJacket.gameObject.SetActive(value: false);
			_switchPlayStatusButton.enabled = false;
			_changeVocalButton.enabled = false;
			_musicInfoContent.SetupEmpty();
			SetPlayingObjectsActive(isActive: false);
			_collaborationObj.SetActive(value: false);
		}

		private void SetPlayingObjectsActive(bool isActive)
		{
			global::UnityEngine.GameObject[] playingObjects = _playingObjects;
			if (playingObjects.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					playingObjects[(nint)num].SetActive(isActive);
					if (num2 + 1 >= playingObjects.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
			}
			global::UnityEngine.GameObject[] stoppedObjects = _stoppedObjects;
			if (stoppedObjects.Length < 1)
			{
				return;
			}
			long num3 = 0L;
			int num4 = 0;
			while (true)
			{
				stoppedObjects[(nint)num3].SetActive(!isActive);
				if (num4 + 1 >= stoppedObjects.Length)
				{
					break;
				}
				num3 = (uint)(num4 + 1);
				num4++;
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask LoadJacket(string assetBundleName, string fileName)
		{
			_jacketThumbnailImage.texture = null;
			_jacketThumbnailImage.enabled = false;
			_jacketShadow.SetActive(value: false);
			_blurJacket.gameObject.SetActive(value: false);
			_blurJacket.enabled = false;
			_blurJacket.Release();
			_jacketCacheHandle.Dispose();
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::Sekai.LruAssetCache).TypeHandle);
			_jacketCacheHandle = global::Sekai.LruAssetCache.MusicJacket.GetHandle((assetBundleName, fileName));
			global::Sekai.LruAssetCacheHandle<global::UnityEngine.Object>.Result result = await _jacketCacheHandle.GetResultAsync();
			if (!result.isError)
			{
				UnityEngine.Object loadedObjectWhenSucceeded = result.loadedObjectWhenSucceeded;
				_jacketThumbnailImage.enabled = true;
				_jacketThumbnailImage.texture = ((loadedObjectWhenSucceeded is null) ? null : (loadedObjectWhenSucceeded as global::UnityEngine.Texture2D));
				_jacketShadow.SetActive(value: true);
				_blurJacket.gameObject.SetActive(value: true);
				_blurJacket.LoadJacketAsync(assetBundleName, fileName).Forget();
				_blurJacket.enabled = true;
			}
		}

		public async global::Cysharp.Threading.Tasks.UniTask PlayInAsync(global::System.Threading.CancellationToken token)
		{
			if (!token.IsCancellationRequested && !_recordAnimationIsSlideIn)
			{
				MysekaiBGMRecordPlayer recordAnimation = _recordAnimation;
				_recordAnimationIsSlideIn = true;
				await recordAnimation.SlideInAsync();
			}
		}

		public void SetPlaying()
		{
			MysekaiBGMRecordPlayer recordAnimation = _recordAnimation;
			_recordAnimationIsPlayRecord = true;
			_recordAnimationIsSlideIn = true;
			recordAnimation.SetPlaying();
		}

		public async global::Cysharp.Threading.Tasks.UniTask PlayOutAsync(global::System.Threading.CancellationToken token)
		{
			if (!token.IsCancellationRequested && _recordAnimationIsSlideIn)
			{
				_recordAnimationIsSlideIn = false;
				if (_recordAnimation != null)
				{
					await _recordAnimation.SlideOutAsync(token);
				}
			}
		}

		public async global::Cysharp.Threading.Tasks.UniTask PlayResumeAsync(global::System.Threading.CancellationToken token)
		{
			if (token.IsCancellationRequested)
			{
				return;
			}
			await PlayInAsync(token);
			if (!token.IsCancellationRequested)
			{
				if (_recordAnimationIsPlayRecord)
				{
					_onPlayBGM?.Invoke();
					return;
				}
				MysekaiBGMRecordPlayer recordAnimation = _recordAnimation;
				_recordAnimationIsPlayRecord = true;
				await recordAnimation.PlayRecordAsync(token);
			}
		}

		public void LoopRecord()
		{
			MysekaiBGMRecordPlayer recordAnimation = _recordAnimation;
			_recordAnimationIsPlayRecord = true;
			recordAnimation.LoopRecord();
		}

		public async global::Cysharp.Threading.Tasks.UniTask PlayPauseAsync(global::System.Threading.CancellationToken token)
		{
			if (!token.IsCancellationRequested)
			{
				if (_recordAnimationIsPlayRecord)
				{
					MysekaiBGMRecordPlayer recordAnimation = _recordAnimation;
					_recordAnimationIsPlayRecord = false;
					await recordAnimation.StopRecordAsync(token);
				}
				else
				{
					_onStopBGM?.Invoke();
				}
			}
		}

		public void Dispose()
		{
			if (!global::CP.GameObjectUtility.IsNull(_bgImage.sprite))
			{
				global::UnityEngine.Resources.UnloadAsset(_bgImage.sprite);
				_bgImage.sprite = null;
			}
			if (!global::CP.GameObjectUtility.IsNull(_bgBottomImage.sprite))
			{
				global::UnityEngine.Resources.UnloadAsset(_bgBottomImage.sprite);
				_bgBottomImage.sprite = null;
			}
			if (!global::CP.GameObjectUtility.IsNull(_setOnBgmButtonImage.texture))
			{
				global::UnityEngine.Resources.UnloadAsset(_setOnBgmButtonImage.texture);
				_setOnBgmButtonImage.texture = null;
			}
			if (!global::CP.GameObjectUtility.IsNull(_setOffBgmButtonImage.texture))
			{
				global::UnityEngine.Resources.UnloadAsset(_setOffBgmButtonImage.texture);
				_setOffBgmButtonImage.texture = null;
			}
			if (!global::CP.GameObjectUtility.IsNull(_changeVocalButtonImage.texture))
			{
				global::UnityEngine.Resources.UnloadAsset(_changeVocalButtonImage.texture);
				_changeVocalButtonImage.texture = null;
			}
			if (!global::CP.GameObjectUtility.IsNull(_playOffImage.texture))
			{
				global::UnityEngine.Resources.UnloadAsset(_playOffImage.texture);
				_playOffImage.texture = null;
			}
			if (!global::CP.GameObjectUtility.IsNull(_playOnImage.texture))
			{
				global::UnityEngine.Resources.UnloadAsset(_playOnImage.texture);
				_playOnImage.texture = null;
			}
			global::Sekai.UI.CustomRawImage[] recordBaseImageArray = _recordBaseImageArray;
			if (recordBaseImageArray.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					global::Sekai.UI.CustomRawImage customRawImage = recordBaseImageArray[(nint)num];
					if (!global::CP.GameObjectUtility.IsNull(customRawImage.texture))
					{
						global::UnityEngine.Resources.UnloadAsset(customRawImage.texture);
						customRawImage.texture = null;
					}
					if (num2 + 1 >= recordBaseImageArray.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
			}
			_jacketCacheHandle.Dispose();
			_blurJacket.Release();
			if (_recordAnimation != null)
			{
				_recordAnimation.Dispose();
				_recordAnimation = null;
			}
			_recordAnimationTransform.DestroyAllChildren();
			_onPlayBGM = null;
			_onStopBGM = null;
			global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.DisposeImmediate(_assetBundleLoader.AssetName, unloadLoadedAssets: true);
		}
	}
}
