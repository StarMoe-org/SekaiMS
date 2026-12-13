using System;
using System.Linq;
using CP;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;
using UnityEngine.UI;

namespace Sekai.Mysekai
{
	public sealed class ScreenLayerMysekaiGateInvitationView : global::UnityEngine.MonoBehaviour, global::System.IDisposable
	{
		private const string TITLE_FRAME_IMAGE_NAME = "txt_invitation_line_lgr";

		private const string BG_CORNER_IMAGE_NAME = "bg_corner_r16_wh";

		private const string BG_LINE_DIAGONAL_IMAGE_NAME = "bg_line_diagonal_wh";

		private const string TO_TEXT_IMAGE_NAME = "txt_to_double";

		private const string BG_POSTAGESTAMP_IMAGE_NAME = "bg_postagestamp";

		private const string VIEW_IN_ANIMATION_STATE_NAME = "clip_mysekai_gate_invitation";

		private const string UNIT_TAB_ICON_SPRITE_NAME_FORMAT = "icon_unit_{0}_wh";

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.CanvasGroup _fadeCanvasGroup;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage _titleFrameImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UnitLogoLoader _unitLogoLoader;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage[] _bgCornerImageArray;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage[] _bgLineDiagonalImageArray;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage _toTextImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _toCharacterNameText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage _bgPostagestampImage;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.UI.Graphic[] _unitColorGraphicArray;

		[global::UnityEngine.SerializeField]
		private MysekaiGateInvitationSelectionCell[] _invitationSelectionCellArray;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsBalloon _reserveWaitingTimeBalloon;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _reserveButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _cancelReserveButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _invitationMessageText;

		[global::UnityEngine.SerializeField]
		private MysekaiGateInvitationPostView _postView;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _infoButton;

		[global::UnityEngine.SerializeField]
		private MysekaiGateInvitationUnitTabList _unitTabList;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Animator _viewAnimator;

		private global::Sekai.ScreenLayerMysekaiGateInvitationViewModel _viewModel;

		private global::Sekai.AssetBundleLoader _assetBundleLoader;

		private long _lastReserveWaitingSeconds = -1L;

		public void Setup(global::Sekai.ScreenLayerMysekaiGateInvitationViewModel viewModel)
		{
			_viewModel = viewModel;
			_assetBundleLoader = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundle("mysekai/ui/mysekai_gate");
			SetupImages();
			SetupPost();
			SetupUnitTabList();
			Refresh();
		}

		public void SetupAnimation()
		{
			_postView.RefreshAnimation();
		}

		public void SetEnableViewAnimator(bool enable)
		{
			_viewAnimator.enabled = enable;
		}

		public void PlayViewInAnimationWithSE()
		{
			if (_viewAnimator.enabled)
			{
				uint num = global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySE("se_invitation_prepare");
				_viewAnimator.Play("clip_mysekai_gate_invitation", 0, 0f);
			}
		}

		private void SetupImages()
		{
			global::Sekai.ScreenLayerMysekaiGateInvitationViewModel viewModel = _viewModel;
			_unitLogoLoader.Load(viewModel.UnitType);
			global::Sekai.AssetBundleLoader assetBundleLoader = _assetBundleLoader;
			_titleFrameImage.texture = assetBundleLoader.LoadResource<global::UnityEngine.Texture2D>("txt_invitation_line_lgr");
			global::Sekai.AssetBundleLoader assetBundleLoader2 = _assetBundleLoader;
			_toTextImage.texture = assetBundleLoader2.LoadResource<global::UnityEngine.Texture2D>("txt_to_double");
			global::Sekai.AssetBundleLoader assetBundleLoader3 = _assetBundleLoader;
			_bgPostagestampImage.texture = assetBundleLoader3.LoadResource<global::UnityEngine.Texture2D>("bg_postagestamp");
			global::Sekai.UI.CustomRawImage[] bgCornerImageArray = _bgCornerImageArray;
			int num = bgCornerImageArray.Length;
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
					global::Sekai.AssetBundleLoader assetBundleLoader4 = _assetBundleLoader;
					bgCornerImageArray[(nint)num3].texture = assetBundleLoader4.LoadResource<global::UnityEngine.Texture2D>("bg_corner_r16_wh");
					num = bgCornerImageArray.Length;
					if (num2 + 1 >= num)
					{
						break;
					}
					num3 = (uint)(num2 + 1);
					num2++;
				}
			}
			global::Sekai.UI.CustomImage[] bgLineDiagonalImageArray = _bgLineDiagonalImageArray;
			int num4 = bgLineDiagonalImageArray.Length;
			if (num4 >= 1)
			{
				int num5 = 0;
				long num6 = 0L;
				while (true)
				{
					if ((uint)num5 >= (uint)num4)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					global::Sekai.AssetBundleLoader assetBundleLoader5 = _assetBundleLoader;
					global::Sekai.UI.CustomImage customImage = bgLineDiagonalImageArray[(nint)num6];
					customImage.sprite = assetBundleLoader5.LoadResource<global::UnityEngine.Sprite>("bg_line_diagonal_wh");
					customImage.type = global::UnityEngine.UI.Image.Type.Sliced;
					num4 = bgLineDiagonalImageArray.Length;
					if (num5 + 1 >= num4)
					{
						break;
					}
					num6 = (uint)(num5 + 1);
					num5++;
				}
			}
			global::UnityEngine.UI.Graphic[] unitColorGraphicArray = _unitColorGraphicArray;
			if (unitColorGraphicArray.Length < 1)
			{
				return;
			}
			long num7 = 0L;
			int num8 = 0;
			while (true)
			{
				global::UnityEngine.UI.Graphic graphic = unitColorGraphicArray[(nint)num7];
				global::UnityEngine.Color color = graphic.color;
				graphic.color = global::Sekai.UnitUtility.GetUnitColor(_viewModel.UnitType);
				graphic.SetOpacity(color.a);
				if (num8 + 1 >= unitColorGraphicArray.Length)
				{
					break;
				}
				num7 = (uint)(num8 + 1);
				num8++;
			}
		}

		private void SetupPost()
		{
			global::Sekai.ScreenLayerMysekaiGateInvitationViewModel viewModel = _viewModel;
			_postView.Setup(viewModel.UnitType, viewModel.GateViewType, _viewModel.InInvitation);
		}

		private void RefreshPost()
		{
			global::Sekai.ScreenLayerMysekaiGateInvitationViewModel viewModel = _viewModel;
			_postView.Refresh(viewModel.InInvitation);
		}

		private void DisposePost()
		{
			_postView.Dispose();
		}

		public void Refresh()
		{
			RefreshUnitVisuals();
			RefreshCharacterSelectCells();
			RefreshReserveWaitingTimeBalloon();
			RefreshUnitTabListVisible();
			SetupReserveButton();
			SetupCancelReserveButton();
			SetupInfoButton();
			RefreshToCharacterName();
			RefreshInvitationMessage();
			RefreshPost();
		}

		public void RefreshSelectCharacter()
		{
			global::Sekai.ScreenLayerMysekaiGateInvitationViewModel viewModel = _viewModel;
			for (long num = 0L; num < viewModel.VisitGameCharacterUnitIdArray.Length; num++)
			{
				MysekaiGateInvitationSelectionCell[] invitationSelectionCellArray = _invitationSelectionCellArray;
				if (num < invitationSelectionCellArray.Length)
				{
					invitationSelectionCellArray[(nint)num].RefreshSelected(viewModel.SelectedGameCharacterUnitId);
					viewModel = _viewModel;
				}
			}
			RefreshToCharacterName();
			SetupReserveButton();
			SetupCancelReserveButton();
		}

		private void Update()
		{
			_viewModel?.InvokeOnRefreshReserveWaitingTime();
		}

		public void RefreshReserveWaitingTime()
		{
			RefreshReserveWaitingTimeBalloon();
			RefreshUnitTabListVisible();
		}

		internal void RefreshReserveWaitingTimeBalloon()
		{
			if (_reserveWaitingTimeBalloon == null)
			{
				return;
			}
			global::Sekai.ScreenLayerMysekaiGateInvitationViewModel viewModel = _viewModel;
			global::Sekai.UIPartsBalloon reserveWaitingTimeBalloon;
			bool enable;
			if (viewModel != null)
			{
				if (!viewModel.IsWaitingToReserve)
				{
					reserveWaitingTimeBalloon = _reserveWaitingTimeBalloon;
					_lastReserveWaitingSeconds = -1L;
					enable = false;
				}
				else
				{
					double totalSeconds = _viewModel.ReserveWaitingTime.TotalSeconds;
					long lastReserveWaitingSeconds = _lastReserveWaitingSeconds;
					long num;
					if (totalSeconds == double.PositiveInfinity)
					{
						num = long.MinValue;
					}
					else
					{
						double num2 = totalSeconds;
						num = ((num2 != num2) ? 0L : ((!(num2 < 9.223372036854776E+18)) ? long.MaxValue : ((num2 > -9.223372036854776E+18) ? ((long)num2) : long.MinValue)));
					}
					if (num != lastReserveWaitingSeconds)
					{
						long lastReserveWaitingSeconds2;
						if (totalSeconds == double.PositiveInfinity)
						{
							lastReserveWaitingSeconds2 = long.MinValue;
						}
						else
						{
							double num3 = totalSeconds;
							lastReserveWaitingSeconds2 = ((num3 != num3) ? 0L : ((!(num3 < 9.223372036854776E+18)) ? long.MaxValue : ((num3 > -9.223372036854776E+18) ? ((long)num3) : long.MinValue)));
						}
						_lastReserveWaitingSeconds = lastReserveWaitingSeconds2;
						global::Sekai.UIPartsBalloon reserveWaitingTimeBalloon2 = _reserveWaitingTimeBalloon;
						object[] array = new object[1];
						long secTime;
						if (totalSeconds == double.PositiveInfinity)
						{
							secTime = long.MinValue;
						}
						else
						{
							double num4 = totalSeconds;
							secTime = ((num4 != num4) ? 0L : ((!(num4 < 9.223372036854776E+18)) ? long.MaxValue : ((num4 > -9.223372036854776E+18) ? ((long)num4) : long.MinValue)));
						}
						string text = global::Sekai.TimeUtility.SecToTimeString(secTime);
						if (text != null)
						{
							array[0] = text;
							reserveWaitingTimeBalloon2.MessageText = global::Sekai.WordingManager.GetFormat("MSG_MYSEKAI_GATE_INVITATION_COOLDOWN", array);
						}
						else
						{
							array[0] = text;
							reserveWaitingTimeBalloon2.MessageText = global::Sekai.WordingManager.GetFormat("MSG_MYSEKAI_GATE_INVITATION_COOLDOWN", array);
						}
					}
					reserveWaitingTimeBalloon = _reserveWaitingTimeBalloon;
					enable = true;
				}
			}
			else
			{
				reserveWaitingTimeBalloon = _reserveWaitingTimeBalloon;
				_lastReserveWaitingSeconds = -1L;
				enable = false;
			}
			reserveWaitingTimeBalloon.Enable = enable;
		}

		private void RefreshCharacterSelectCells()
		{
			MysekaiGateInvitationSelectionCell[] invitationSelectionCellArray = _invitationSelectionCellArray;
			global::Sekai.ScreenLayerMysekaiGateInvitationViewModel viewModel;
			long num3;
			if (invitationSelectionCellArray.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					invitationSelectionCellArray[(nint)num].Hide();
					if (num2 + 1 >= invitationSelectionCellArray.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
				viewModel = _viewModel;
				num3 = 0L;
			}
			else
			{
				viewModel = _viewModel;
				num3 = 0L;
			}
			while (true)
			{
				int[] visitGameCharacterUnitIdArray = viewModel.VisitGameCharacterUnitIdArray;
				if (num3 >= visitGameCharacterUnitIdArray.Length)
				{
					break;
				}
				if (num3 < _invitationSelectionCellArray.Length)
				{
					MysekaiGateInvitationSelectionCell.ViewData viewData = CreateCharacterSelectCellViewData(visitGameCharacterUnitIdArray[(nint)num3]);
					_invitationSelectionCellArray[(nint)num3].Setup(viewData);
					_invitationSelectionCellArray[(nint)num3].Show();
					viewModel = _viewModel;
				}
				num3++;
			}
		}

		private MysekaiGateInvitationSelectionCell.ViewData CreateCharacterSelectCellViewData(int gameCharacterUnitId)
		{
			int gameCharacterUnitId2 = gameCharacterUnitId;
			global::Sekai.ScreenLayerMysekaiGateInvitationViewModel viewModel = _viewModel;
			return new MysekaiGateInvitationSelectionCell.ViewData(gameCharacterUnitId, viewModel.GameCharacterUnitIdInInvitation == gameCharacterUnitId, viewModel.SelectedGameCharacterUnitId == gameCharacterUnitId, viewModel.IsSelectable, () =>
			{
				_viewModel.InvokeOnSelectCharacter(gameCharacterUnitId2);
			});
		}

		private void RefreshToCharacterName()
		{
			global::Sekai.ScreenLayerMysekaiGateInvitationViewModel viewModel = _viewModel;
			_toCharacterNameText.SetText(viewModel.GetToGameCharacterName());
		}

		private void RefreshInvitationMessage()
		{
			global::Sekai.ScreenLayerMysekaiGateInvitationViewModel viewModel = _viewModel;
			_invitationMessageText.SetActive(viewModel.ShowsInvitationMessage);
		}

		private void OnSelectCharacter(int gameCharacterUnitId)
		{
			_viewModel.InvokeOnSelectCharacter(gameCharacterUnitId);
		}

		private void SetupReserveButton()
		{
			global::Sekai.ScreenLayerMysekaiGateInvitationViewModel viewModel = _viewModel;
			_reserveButton.SetActive(!viewModel.InInvitation);
			global::Sekai.ScreenLayerMysekaiGateInvitationViewModel viewModel2 = _viewModel;
			_reserveButton.enabled = viewModel2.IsAllowedToReserve;
			_reserveButton.RemoveAllAndAddListener(_viewModel.InvokeOnReserve);
		}

		private void SetupCancelReserveButton()
		{
			global::Sekai.ScreenLayerMysekaiGateInvitationViewModel viewModel = _viewModel;
			_cancelReserveButton.SetActive(viewModel.InInvitation);
			_cancelReserveButton.RemoveAllAndAddListener(_viewModel.InvokeOnCancelReserve);
		}

		private void SetupInfoButton()
		{
			_infoButton.RemoveAllAndAddListener(_viewModel.InvokeOnClickInfo);
		}

		private void SetupUnitTabList()
		{
			if (_unitTabList == null)
			{
				return;
			}
			if (_viewModel.IsShuffleGate)
			{
				RefreshUnitTabListVisible();
				MysekaiGateInvitationUnitTabData[] dataArray = _viewModel.ShuffleGateUnitTypes.Select((global::Sekai.UnitType ut, int i) => new MysekaiGateInvitationUnitTabData(i, ut, $"icon_unit_{(global::Sekai.UnitUtility.GetImageRuleName(ut))}_wh")).ToArray();
				_unitTabList.Setup(dataArray, _viewModel.InvokeOnSwitchUnit, _viewModel.CurrentUnitIndex);
				_unitTabList.Refresh();
			}
			else
			{
				_unitTabList.Hide();
			}
		}

		internal void RefreshUnitTabListVisible()
		{
			if (!(_unitTabList == null))
			{
				bool showsUnitTabList = _viewModel.ShowsUnitTabList;
				MysekaiGateInvitationUnitTabList unitTabList = _unitTabList;
				if (showsUnitTabList)
				{
					unitTabList.Show();
				}
				else
				{
					unitTabList.Hide();
				}
			}
		}

		private void RefreshUnitVisuals()
		{
			global::Sekai.ScreenLayerMysekaiGateInvitationViewModel viewModel = _viewModel;
			_unitLogoLoader.Load(viewModel.UnitType);
			global::UnityEngine.UI.Graphic[] unitColorGraphicArray = _unitColorGraphicArray;
			if (unitColorGraphicArray.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					global::UnityEngine.UI.Graphic graphic = unitColorGraphicArray[(nint)num];
					global::UnityEngine.Color color = graphic.color;
					graphic.color = global::Sekai.UnitUtility.GetUnitColor(_viewModel.UnitType);
					graphic.SetOpacity(color.a);
					if (num2 + 1 >= unitColorGraphicArray.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
			}
			global::Sekai.ScreenLayerMysekaiGateInvitationViewModel viewModel2 = _viewModel;
			_postView.RefreshAppearance(viewModel2.UnitType, viewModel2.GateViewType);
		}

		private void SetCanvasGroupInteractivity(bool isActive)
		{
			_fadeCanvasGroup.interactable = isActive;
			_fadeCanvasGroup.blocksRaycasts = isActive;
		}

		public async global::Cysharp.Threading.Tasks.UniTask FadeInAsync()
		{
			global::Sekai.ScreenManager.Instance.FadeInLayer(global::Sekai.DisplayLayerType.Layer_BG, 0f, 0.2f);
			global::Sekai.ScreenManager.Instance.FadeInLayer(global::Sekai.DisplayLayerType.Layer_Header, 0f, 0.2f);
			SetCanvasGroupInteractivity(isActive: true);
			await _fadeCanvasGroup.DOFade(1f, 0.2f).ToAwaiter();
		}

		public async global::Cysharp.Threading.Tasks.UniTask FadeOutAsync()
		{
			global::Sekai.ScreenManager.Instance.FadeOutLayer(global::Sekai.DisplayLayerType.Layer_BG, 0f, 0.2f);
			global::Sekai.ScreenManager.Instance.FadeOutLayer(global::Sekai.DisplayLayerType.Layer_Header, 0f, 0.2f);
			SetCanvasGroupInteractivity(isActive: false);
			await _fadeCanvasGroup.DOFade(0f, 0.2f).ToAwaiter();
		}

		public void Dispose()
		{
			_viewModel?.Dispose();
			_viewModel = null;
			_titleFrameImage.texture = null;
			_toTextImage.texture = null;
			_bgPostagestampImage.texture = null;
			global::Sekai.UI.CustomRawImage[] bgCornerImageArray = _bgCornerImageArray;
			if (bgCornerImageArray.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					bgCornerImageArray[(nint)num].texture = null;
					if (num2 + 1 >= bgCornerImageArray.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
			}
			global::Sekai.UI.CustomImage[] bgLineDiagonalImageArray = _bgLineDiagonalImageArray;
			if (bgLineDiagonalImageArray.Length >= 1)
			{
				long num3 = 0L;
				int num4 = 0;
				while (true)
				{
					bgLineDiagonalImageArray[(nint)num3].sprite = null;
					if (num4 + 1 >= bgLineDiagonalImageArray.Length)
					{
						break;
					}
					num3 = (uint)(num4 + 1);
					num4++;
				}
			}
			_postView.Dispose();
			_unitTabList?.Dispose();
			_invitationSelectionCellArray.ForEach((MysekaiGateInvitationSelectionCell x) =>
			{
				x.Dispose();
			});
			global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.DisposeImmediate(_assetBundleLoader.BundleName, unloadLoadedAssets: true);
		}
	}
}
