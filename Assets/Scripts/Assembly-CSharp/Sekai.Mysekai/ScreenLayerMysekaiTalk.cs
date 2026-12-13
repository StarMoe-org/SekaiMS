using System;
using System.Collections.Generic;
using System.Runtime.ExceptionServices;
using System.Text;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using Sekai.ApiData;
using Sekai.Extensions;
using Sekai.Mysekai.Talk;
using Sekai.Scenario;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class ScreenLayerMysekaiTalk : global::Sekai.ScreenLayer, IMySekaiTalkUIView
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _labelText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _contentText;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _autoSignal;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _endIconObj;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.CanvasGroup _talkWindowCanvasGroup;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _menuButton;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.CanvasGroup _menuButtonCanvasGroup;

		[global::UnityEngine.SerializeField]
		private global::Sekai.ScenarioMenu _menu;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _hideUIButton;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.CanvasGroup _hideUIButtonCanvasGroup;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _screenShotButton;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.CanvasGroup _screenShotButtonCanvasGroup;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Vector2 _hideUIButtonPositionInDefault;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Vector2 _hideUIButtonPositionInScreenShot;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Vector2 _screenShotButtonPositionInDefault;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Vector2 _screenShotButtonPositionInScreenShot;

		[global::UnityEngine.SerializeField]
		private global::Sekai.ScreenShotUxGenerator _screenShotUx;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _clickAreaInOutGame;

		[global::UnityEngine.SerializeField]
		private MysekaiTalkOutGameCharacterList _outGameCharacterListPrefab;

		private global::DG.Tweening.Tweener _textTweener;

		private bool _isPlayingTextAnimation;

		private readonly int _showingTextIntervalTimeMs = 50;

		private readonly float _hideTalkWindowFadeTime = 0.5f;

		private readonly float _showTalkWindowFadeTime = 0.3f;

		private readonly float _nextTalkIntervalTime = 2f;

		private readonly float _autoHideUISecondInScreenShot = 3f;

		private bool _isClicked;

		private float _nextTalkInterval;

		private bool _isPlayingVoice;

		private readonly global::Sekai.Scenario.ScenarioPlayerData playerData = new global::Sekai.Scenario.ScenarioPlayerData();

		private global::DG.Tweening.Sequence _onScreenShotModeTween;

		private global::DG.Tweening.Sequence _switchUIInScreenShotModeTween;

		private global::System.Threading.CancellationTokenSource _cancellationTokenSource = new global::System.Threading.CancellationTokenSource();

		private MysekaiTalkOutGameCharacterList _outGameCharacterList;

		public global::System.Action ClickEvent { get; set; }

		public global::System.Action SkipEvent { get; set; }

		public bool IsPlayingTextAnimation => _isPlayingTextAnimation;

		public bool IsAutoMode => playerData.IsAutoMode;

		public static async global::Cysharp.Threading.Tasks.UniTask PlayAsyncInOutGame(global::Sekai.ApiData.MasterMysekaiCharacterTalk masterMysekaiTalk)
		{
			global::Sekai.MenuScreenType talkScreenType = global::Sekai.MenuScreenType.MysekaiTalk;
			global::Sekai.ScreenManager.Instance.AddScreen(talkScreenType);
			ScreenLayerMysekaiTalk talkUI = global::Sekai.ScreenManager.Instance.GetLayerComponent<ScreenLayerMysekaiTalk>(talkScreenType);
			global::Sekai.ScreenManager.Instance.DisableTapScreen(talkUI);
			global::Sekai.Character2DModel[] character2DModelList = talkUI.CreateAllCharacter2DModelList(masterMysekaiTalk);
			await talkUI.SetupOutGameCharacterList(character2DModelList);
			talkUI.ScreenBootDone();
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => (uint)talkUI.state > 2u);
			talkUI.ResetTexts();
			global::Sekai.ScreenManager.Instance.EnableTapScreen(talkUI);
			object obj = null;
			try
			{
				using global::Sekai.Mysekai.Talk.MySekaiTalkEngine mysekaiEngine = new global::Sekai.Mysekai.Talk.MySekaiTalkEngine();
				ScreenLayerMysekaiTalk screenLayerMysekaiTalk = talkUI;
				global::Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener(onClick: mysekaiEngine.OnClick, self: screenLayerMysekaiTalk._clickAreaInOutGame);
				await mysekaiEngine.InitializeInOutGameAsync(talkUI, masterMysekaiTalk, MysekaiUtility.GetCharacterUnitIdsFromCharacterGroupId(masterMysekaiTalk.mysekaiGameCharacterUnitGroupId));
			}
			catch (global::System.Exception ex)
			{
				try
				{
					try
					{
						if (ex != null && ex is global::System.Exception)
						{
							goto IL_0673;
						}
					}
					catch (global::System.Exception)
					{
					}
					throw ex;
					IL_0673:
					bool flag = ex is global::System.OperationCanceledException;
					if (flag && flag)
					{
						throw ex;
					}
					global::CP.LogUtility.LogException(ex);
				}
				catch (global::System.Exception ex3)
				{
					if (!(ex3 is object))
					{
						throw ex3;
					}
					obj = ex3;
				}
			}
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => !global::Sekai.ScreenManager.Instance.IsUILayerWorking);
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => !global::Sekai.ScreenManager.Instance.IsPlayFading);
			global::Sekai.ScreenManager.Instance.RemoveScreen(talkScreenType);
			object obj2 = obj;
			if (obj2 == null)
			{
				return;
			}
			if (obj2 is global::System.Exception)
			{
				global::System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(obj2 as global::System.Exception).Throw();
				/*Error near IL_0972: leave MoveNext - await not detected correctly*/;
			}
			throw (global::System.Exception)obj2;
		}

		private global::Sekai.Character2DModel[] CreateAllCharacter2DModelList(global::Sekai.ApiData.MasterMysekaiCharacterTalk masterMysekaiTalk)
		{
			global::System.Collections.Generic.List<global::Sekai.Character2DModel> list = new global::System.Collections.Generic.List<global::Sekai.Character2DModel>();
			foreach (int item in MysekaiUtility.GetCharacterUnitIdsFromCharacterGroupId(masterMysekaiTalk.mysekaiGameCharacterUnitGroupId))
			{
				global::Sekai.MasterGameCharacterUnit characterUnit = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterGameCharacterUnit(item);
				global::Sekai.MasterCharacter2D masterCharacter2D = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetAllMasterCharacter2D().FirstOrDefault((global::Sekai.MasterCharacter2D character2d) =>
				{
					global::Sekai.MasterGameCharacterUnit masterGameCharacterUnit = characterUnit;
					return character2d.characterId == masterGameCharacterUnit.gameCharacterId && character2d.UnitType == characterUnit.UnitType;
				});
				if (masterCharacter2D != null)
				{
					list.Add(new global::Sekai.Character2DModel(masterCharacter2D));
				}
				else
				{
					global::CP.LogUtility.LogError($"キャラクターUnitID {item} のキャラクター2Dが見つかりません。");
				}
			}
			global::System.Collections.Generic.IEnumerable<global::Sekai.ApiData.MasterMysekaiCharacterTalkCondition> mysekaiCharacterTalkConditions = masterMysekaiTalk.GetMysekaiCharacterTalkConditions();
			if (!mysekaiCharacterTalkConditions.IsNullOrEmpty())
			{
				foreach (global::Sekai.ApiData.MasterMysekaiCharacterTalkCondition item2 in mysekaiCharacterTalkConditions)
				{
					if (item2.CharacterTalkConditionType != global::Sekai.MysekaiCharacterTalkConditionType.mysekai_fixture_id)
					{
						continue;
					}
					global::Sekai.ApiData.MasterMysekaiFixture masterFixture = item2.GetMasterFixture();
					if (masterFixture == null)
					{
						continue;
					}
					foreach (global::Sekai.ApiData.MasterMysekaiFixtureCharacter2d masterMysekaiFixtureCharacter2d in global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiFixtureCharacter2ds(masterFixture.id))
					{
						global::Sekai.MasterCharacter2D masterCharacter2D2 = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCharacter2D(masterMysekaiFixtureCharacter2d.character2dId);
						if (masterCharacter2D2 != null)
						{
							list.Add(new global::Sekai.Character2DModel(masterCharacter2D2));
						}
					}
				}
			}
			return list.ToArray();
		}

		private async global::Cysharp.Threading.Tasks.UniTask SetupOutGameCharacterList(global::Sekai.Character2DModel[] character2DModelList)
		{
			if (_outGameCharacterList == null)
			{
				_outGameCharacterList = UnityEngine.Object.Instantiate(_outGameCharacterListPrefab, transform);
				_outGameCharacterList.SetAsFirstSibling();
			}
			await _outGameCharacterList.SetAsync(character2DModelList);
		}

		protected override void OnBoot(global::Sekai.ScreenLayer.BootArgBase bootData)
		{
			if (global::CP.SingletonMonoBehaviour<global::Sekai.SceneManager>.Instance.CurrentScene != global::Sekai.SceneManager.Scene.OutGame)
			{
				ScreenBootDone();
			}
		}

		protected override void OnInitComponent()
		{
			InitializeMenu();
		}

		private void InitializeMenu()
		{
			global::Sekai.ScenarioMenu.ViewData viewData = new global::Sekai.ScenarioMenu.ViewData(playerData, OnClickAutoMode, null, null, null, OnClickAllSkip, null, null, () =>
			{
				HideMenuAndShowMenuButton();
			});
			_menu.Setup(viewData);
			global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeCreate(ref _cancellationTokenSource);
			_menuButton.RemoveAllAndAddListener(() =>
			{
				ShowMenuAndHideMenuButton();
			});
			_hideUIButton.RemoveAllAndAddListener(OnClickHideUI);
			_autoSignal.gameObject.SetActive(playerData.IsAutoMode);
			_talkWindowCanvasGroup.gameObject.SetActive(value: true);
			ShowTalkWindow();
			HideMenuAndShowMenuButton(immediately: true);
			SetPlayersNameVisible(isShow: false);
			_screenShotButton.RemoveAllAndAddListener(OnClickScreenShotButton);
			SetupOutGame(global::CP.SingletonMonoBehaviour<global::Sekai.SceneManager>.Instance.CurrentScene == global::Sekai.SceneManager.Scene.OutGame);
		}

		private void SetupOutGame(bool isOutGame)
		{
			_clickAreaInOutGame.gameObject.SetActive(isOutGame);
			_hideUIButton.gameObject.SetActive(!isOutGame);
			_screenShotButton.gameObject.SetActive(!isOutGame);
		}

		public async global::Cysharp.Threading.Tasks.UniTask ShowTextAsync(string text, global::System.Action onEnd = null)
		{
			global::UnityEngine.GameObject endIconObj = _endIconObj;
			_isClicked = false;
			_isPlayingTextAnimation = true;
			endIconObj.gameObject.SetActive(value: false);
			global::System.Text.StringBuilder sb = new global::System.Text.StringBuilder();
			int currentIndex = 0;
			while (currentIndex < text.Length)
			{
				if (_cancellationTokenSource.Token.IsCancellationRequested)
				{
					return;
				}
				if (!_isClicked)
				{
					sb.Append(text[currentIndex]);
					_contentText.SetText(sb.ToString());
					currentIndex++;
					if (await global::Cysharp.Threading.Tasks.UniTask.Delay(millisecondsDelay: _showingTextIntervalTimeMs, cancellationToken: _cancellationTokenSource.Token).SuppressCancellationThrow())
					{
						return;
					}
					continue;
				}
				_contentText.SetText(text);
				_isClicked = false;
				break;
			}
			global::UnityEngine.GameObject endIconObj2 = _endIconObj;
			_isPlayingTextAnimation = false;
			endIconObj2.SetActive(value: true);
			onEnd?.Invoke();
		}

		public void OnClick()
		{
			if (!playerData.IsHideUI)
			{
				_isClicked = true;
			}
		}

		public async global::Cysharp.Threading.Tasks.UniTask WaitClicked()
		{
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(IsWaitClick, global::Cysharp.Threading.Tasks.PlayerLoopTiming.PostLateUpdate);
			_isClicked = false;
			_nextTalkInterval = 0f;
		}

		private bool IsWaitClick()
		{
			if (playerData.IsAutoMode)
			{
				if (((IsNextTalkIntervalEnd() ? ((_isPlayingVoice ? 1 : 0) ^ 1) : 0) | (_isClicked ? 1 : 0)) == 0)
				{
					return false;
				}
			}
			else if (!_isClicked)
			{
				return false;
			}
			return !_isPlayingTextAnimation;
		}

		private bool IsNextTalkIntervalEnd()
		{
			if (playerData.IsAutoMode)
			{
				if (!_isPlayingVoice)
				{
					if (_isPlayingTextAnimation)
					{
						_nextTalkInterval = 0f;
						return false;
					}
					float nextTalkInterval = _nextTalkInterval;
					float deltaTime = global::UnityEngine.Time.deltaTime;
					float nextTalkIntervalTime = _nextTalkIntervalTime;
					_nextTalkInterval = nextTalkInterval + deltaTime;
					if (!(nextTalkInterval + deltaTime >= nextTalkIntervalTime))
					{
						return false;
					}
					_nextTalkInterval = nextTalkIntervalTime;
					return true;
				}
				_nextTalkInterval = 0f;
				return false;
			}
			return true;
		}

		public void SetIsPlayingVoice(bool flag)
		{
			_isPlayingVoice = flag;
		}

		public void ResetTexts()
		{
			_contentText.SetText("");
			_labelText.SetText("");
		}

		public void Label(string label)
		{
			_labelText.SetText(label);
		}

		private void OnClickAutoMode()
		{
			SetAutoMode(!playerData.IsAutoMode);
		}

		private void SetAutoMode(bool enable)
		{
			playerData.IsAutoMode = enable;
			_autoSignal.gameObject.SetActive(playerData.IsAutoMode);
			_menu.Refresh(playerData);
		}

		private void OnClickAllSkip()
		{
			SetAutoMode(enable: false);
			global::Sekai.ScenarioAllSkipConfirmDialog scenarioAllSkipConfirmDialog = global::Sekai.ScreenManager.Instance.Show2ButtonDialog<global::Sekai.ScenarioAllSkipConfirmDialog>(global::Sekai.DialogType.ScenarioAllSkipConfirmDialog, "WORD_STORY_SKIP_TITLE", "MSG_STORY_SKIP_BODY", "WORD_SKIP", "WORD_CANCEL", () =>
			{
				SkipEvent?.Invoke();
				HideMenuAndShowMenuButton();
			}, null, global::Sekai.DisplayLayerType.Layer_Overlay);
		}

		private void OnClickHideUI()
		{
			SetHideUI(!playerData.IsHideUI);
		}

		private void SetHideUI(bool isHide)
		{
			playerData.IsHideUI = isHide;
			if (isHide)
			{
				SetAutoMode(enable: false);
				HideMenuButton();
			}
			else
			{
				ShowMenuButton();
			}
			if (!isHide)
			{
				MysekaiUtility.ResetScreenShotMode();
			}
			else
			{
				MysekaiUtility.SetScreenShotMode(OnUIScreenShotModeEventData.SituationType.Talk);
			}
			SetScreenShotMode(playerData.IsHideUI);
			_talkWindowCanvasGroup.gameObject.SetActive(!playerData.IsHideUI);
		}

		private void HideMenuAndMenuButton(bool immediately = false)
		{
			HideMenuButton(immediately);
		}

		private void ShowMenuAndHideMenuButton(bool immediately = false)
		{
			HideMenuButton(immediately);
			_menu.Open();
		}

		private void HideMenuButton(bool immediately = false)
		{
			int num = _menuButtonCanvasGroup.DOKill(complete: true);
			global::DG.Tweening.Tweener tweener = _menuButtonCanvasGroup.DOFade(0f, (!immediately) ? 0.1f : 0f);
			_menuButtonCanvasGroup.interactable = false;
			_menuButtonCanvasGroup.blocksRaycasts = false;
		}

		public void HideMenuAndShowMenuButton(bool immediately = false)
		{
			ShowMenuButton(immediately);
			_menu.Close(immediately);
		}

		private void ShowMenuButton(bool immediately = false)
		{
			int num = _menuButtonCanvasGroup.DOKill(complete: true);
			global::DG.Tweening.Tweener tweener = _menuButtonCanvasGroup.DOFade(1f, (!immediately) ? 0.1f : 0f);
			_menuButtonCanvasGroup.interactable = true;
			_menuButtonCanvasGroup.blocksRaycasts = true;
		}

		public void HideTalkWindow()
		{
			_talkWindowCanvasGroup.DOFade(0f, _hideTalkWindowFadeTime);
		}

		public void ShowTalkWindow()
		{
			float alpha = _talkWindowCanvasGroup.alpha;
			float epsilon = global::UnityEngine.Mathf.Epsilon;
			float num = global::System.Math.Abs(1f - alpha);
			float num2 = global::System.Math.Abs(alpha);
			float num3 = 1f;
			float num4 = num2;
			uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
			uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
			float num12;
			if (((num4 == num3) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 & num6)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num6)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num5)) : ((!(num4 > num3)) ? num3 : num4)))))) * 1E-06f > epsilon * 8f)
			{
				float num7 = global::System.Math.Abs(alpha);
				float num8 = 1f;
				float num9 = num7;
				uint num10 = (uint)global::System.BitConverter.SingleToInt32Bits(num9);
				uint num11 = (uint)global::System.BitConverter.SingleToInt32Bits(num8);
				num12 = ((num9 == num8) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 & num11)) : (((num10 & 0x7FFFFFFF) > 2139095040 && (num10 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040 && (num11 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040) ? (((num11 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num11)) : (((num11 & 0x7FFFFFFF) > 2139095040) ? (((num10 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num10)) : ((!(num9 > num8)) ? num8 : num9)))))) * 1E-06f;
			}
			else
			{
				num12 = epsilon * 8f;
			}
			if (!(num < num12))
			{
				_talkWindowCanvasGroup.DOFade(1f, _showTalkWindowFadeTime);
			}
		}

		private void SetScreenShotMode(bool isScreenShotMode)
		{
			bool flag = isScreenShotMode;
			EventDispatcher instance = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance;
			global::System.Action<global::Sekai.Mysekai.MysekaiEventDataBase> action = OnReceiveGestureInputInScreenShotMode;
			if (flag)
			{
				instance.Register(MysekaiEventType.Gesture, action);
			}
			else
			{
				instance.Remove(MysekaiEventType.Gesture, action);
			}
			_hideUIButtonCanvasGroup.ignoreParentGroups = isScreenShotMode;
			_screenShotButtonCanvasGroup.ignoreParentGroups = isScreenShotMode;
			KillScreenShotModeTween();
			_onScreenShotModeTween = global::DG.Tweening.DOTween.Sequence();
			bool flag2 = isScreenShotMode;
			global::DG.Tweening.Sequence sequence = global::DG.Tweening.TweenSettingsExtensions.Append(_onScreenShotModeTween, _hideUIButtonCanvasGroup.DOFade(flag2 ? 0.5f : 1f, 0.2f));
			global::DG.Tweening.Sequence sequence2 = global::DG.Tweening.TweenSettingsExtensions.Join(_onScreenShotModeTween, _screenShotButtonCanvasGroup.DOFade(flag2 ? 0.5f : 1f, 0.2f));
			global::UnityEngine.Transform transform = _hideUIButton.transform;
			global::UnityEngine.RectTransform target = ((transform is not null) ? (transform as global::UnityEngine.RectTransform) : null);
			bool flag3 = isScreenShotMode;
			global::UnityEngine.Vector2 hideUIButtonPositionInDefault = _hideUIButtonPositionInDefault;
			global::UnityEngine.Vector2 hideUIButtonPositionInScreenShot = _hideUIButtonPositionInScreenShot;
			global::DG.Tweening.Sequence sequence3 = _onScreenShotModeTween.Join(target.DOAnchorPos(flag3 ? hideUIButtonPositionInScreenShot : hideUIButtonPositionInDefault, 0.2f).SetEase(global::DG.Tweening.Ease.OutCubic));
			global::UnityEngine.Transform transform2 = _screenShotButton.transform;
			global::UnityEngine.RectTransform target2 = ((transform2 is not null) ? (transform2 as global::UnityEngine.RectTransform) : null);
			bool flag4 = isScreenShotMode;
			global::UnityEngine.Vector2 screenShotButtonPositionInDefault = _screenShotButtonPositionInDefault;
			global::UnityEngine.Vector2 screenShotButtonPositionInScreenShot = _screenShotButtonPositionInScreenShot;
			global::DG.Tweening.Sequence sequence4 = _onScreenShotModeTween.Join(target2.DOAnchorPos(flag4 ? screenShotButtonPositionInScreenShot : screenShotButtonPositionInDefault, 0.2f).SetEase(global::DG.Tweening.Ease.OutCubic));
			global::DG.Tweening.Sequence sequence5 = _onScreenShotModeTween.OnComplete(() =>
			{
				if (isScreenShotMode)
				{
					ScreenLayerMysekaiTalk screenLayerMysekaiTalk = this;
					screenLayerMysekaiTalk.SetUIInScreenShotMode(shows: false, screenLayerMysekaiTalk._autoHideUISecondInScreenShot);
				}
			});
			_onScreenShotModeTween.Play();
		}

		private void SetUIInScreenShotMode(bool shows, float delaySecond = 0f)
		{
			KillScreenShotModeTween();
			_switchUIInScreenShotModeTween = global::DG.Tweening.DOTween.Sequence();
			global::DG.Tweening.Sequence sequence = _switchUIInScreenShotModeTween.SetDelay(delaySecond);
			bool flag = shows;
			global::DG.Tweening.Sequence sequence2 = global::DG.Tweening.TweenSettingsExtensions.Append(_switchUIInScreenShotModeTween, _hideUIButtonCanvasGroup.DOFade(flag ? 0.5f : 0f, 0.2f));
			global::DG.Tweening.Sequence sequence3 = global::DG.Tweening.TweenSettingsExtensions.Join(_switchUIInScreenShotModeTween, _screenShotButtonCanvasGroup.DOFade(flag ? 0.5f : 0f, 0.2f));
			global::DG.Tweening.Sequence sequence4 = _switchUIInScreenShotModeTween.OnComplete(() =>
			{
				if (shows)
				{
					ScreenLayerMysekaiTalk screenLayerMysekaiTalk = this;
					screenLayerMysekaiTalk.SetUIInScreenShotMode(shows: false, screenLayerMysekaiTalk._autoHideUISecondInScreenShot);
				}
			});
			_switchUIInScreenShotModeTween.Play();
		}

		private void AutoHideUIInScreenShotMode()
		{
			SetUIInScreenShotMode(shows: false, _autoHideUISecondInScreenShot);
		}

		private void KillScreenShotModeTween()
		{
			_onScreenShotModeTween?.Kill();
			_switchUIInScreenShotModeTween?.Kill();
		}

		private void OnReceiveGestureInputInScreenShotMode(MysekaiEventDataBase data)
		{
			if (data != null && data is GestureEventData && (data as GestureEventData).State == InputState.BEGAN)
			{
				SetUIInScreenShotMode(shows: true);
			}
		}

		private void OnClickScreenShotButton()
		{
			
		}

		private void TakeScreenShotAsync()
		{
			global::UnityEngine.Camera viewCamera = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.FieldCamera.ViewCamera;
			if (viewCamera == null)
			{
				global::CP.LogUtility.LogError("fieldViewCameraが存在しません");
				return;
			}
			_screenShotUx.PlayUx();
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("SE_PHOTO");
			new global::Sekai.MysekaiScreenshotController(viewCamera).TakeMysekaiScreenshotAsync(this.GetCancellationTokenOnDestroy()).Forget();
		}

		private void SetPlayersNameVisible(bool isShow)
		{
			ScreenLayerMysekaiHUD layerComponent = global::Sekai.ScreenManager.Instance.GetLayerComponent<ScreenLayerMysekaiHUD>(global::Sekai.MenuScreenType.MysekaiHUD);
			if (layerComponent == null)
			{
				return;
			}
			foreach (MysekaiPlayerHUD playerHUDLayer in layerComponent.GetPlayerHUDLayers())
			{
				if (isShow)
				{
					playerHUDLayer.SetShowFlag();
				}
				else
				{
					playerHUDLayer.SetHideFlag();
				}
			}
		}

		public void SetClickAreaInOutGame(global::System.Action onClick)
		{
			_clickAreaInOutGame.RemoveAllAndAddListener(onClick);
		}

		protected override void OnExitStart()
		{
			base.OnExitStart();
			if (playerData.IsHideUI)
			{
				SetHideUI(isHide: false);
			}
		}

		protected override void OnExited()
		{
			global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose(ref _cancellationTokenSource);
			SetPlayersNameVisible(isShow: true);
			base.OnExited();
		}
	}
}
