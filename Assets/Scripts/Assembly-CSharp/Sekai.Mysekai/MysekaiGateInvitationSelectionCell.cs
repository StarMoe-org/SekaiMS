using System;
using CP;
using DG.Tweening;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai
{
	public sealed class MysekaiGateInvitationSelectionCell : global::UnityEngine.MonoBehaviour, global::System.IDisposable
	{
		public class ViewData
		{
			private readonly global::System.Action _onSelected;

			public int GameCharacterUnitId { get; }

			public bool InInvitation { get; }

			public bool IsSelected { get; private set; }

			public bool IsSelectable { get; }

			public bool IsHighlighted
			{
				get
				{
					if (IsSelected)
					{
						return true;
					}
					return InInvitation;
				}
			}

			public ViewData(int gameCharacterUnitId, bool inInvitation, bool isSelected, bool isSelectable, global::System.Action onSelected)
			{
				_onSelected = onSelected;
				GameCharacterUnitId = gameCharacterUnitId;
				InInvitation = inInvitation;
				IsSelected = isSelected;
				IsSelectable = isSelectable;
			}

			public void SetSelected(bool isSelected)
			{
				IsSelected = isSelected;
			}

			public void InvokeOnSelected()
			{
				_onSelected?.Invoke();
			}
		}

		private const string CHARACTER_SD_FILE_NAME_FORMAT = "chr_sp_{0}";

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _button;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UITextureLoader _thumbnailLoader;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage _characterBaseImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage[] _characterNameImageArray;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage[] _selectedObjArray;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsBalloon _inInvitationBalloon;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.GraphicButtonTapEffect _tapEffect;

		private ViewData _viewData;

		private global::DG.Tweening.Tweener _highlightTween;

		public void Setup(ViewData viewData)
		{
			_viewData = viewData;
			RefreshSelected();
			_inInvitationBalloon.Enable = viewData.InInvitation;
			SetupCharacterInfo();
			SetupHighlight();
			SetupButton();
		}

		public void RefreshSelected(int selectedGameCharacterUnitId)
		{
			ViewData viewData = _viewData;
			viewData.SetSelected(viewData.GameCharacterUnitId == selectedGameCharacterUnitId);
			RefreshSelected();
			SetupHighlight();
			RefreshButton();
		}

		private void RefreshSelected()
		{
			global::Sekai.UI.CustomImage[] selectedObjArray = _selectedObjArray;
			int num = selectedObjArray.Length;
			if (num < 1)
			{
				return;
			}
			int num2 = 0;
			long num3 = 0L;
			while (true)
			{
				if ((uint)num2 >= (uint)num)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				ViewData viewData = _viewData;
				if (viewData == null)
				{
					throw new global::System.NullReferenceException();
				}
				selectedObjArray[(nint)num3].SetActive(viewData.IsSelected);
				num = selectedObjArray.Length;
				if (num2 + 1 >= num)
				{
					break;
				}
				num3 = (uint)(num2 + 1);
				num2++;
			}
		}

		private void SetupCharacterInfo()
		{
			int gameCharacterUnitId = _viewData.GameCharacterUnitId;
			_thumbnailLoader.Load("character_sd_l", $"chr_sp_{gameCharacterUnitId}");
			SetupCharacterNameImage(gameCharacterUnitId);
		}

		private void SetupHighlight()
		{
			global::UnityEngine.Color characterUnitColor = global::Sekai.CharacterUtility.GetCharacterUnitColor(_viewData.GameCharacterUnitId);
			_tapEffect.SetEffectColor(characterUnitColor);
			_tapEffect.KillFadeTween();
			ViewData viewData = _viewData;
			float a;
			float b2;
			float g2;
			float r2;
			if (viewData.IsSelected)
			{
				float r = characterUnitColor.r;
				float g = characterUnitColor.g;
				float b = characterUnitColor.b;
				a = characterUnitColor.a;
				b2 = b;
				g2 = g;
				r2 = r;
			}
			else if (viewData.InInvitation)
			{
				float r3 = characterUnitColor.r;
				float g3 = characterUnitColor.g;
				float b3 = characterUnitColor.b;
				a = characterUnitColor.a;
				b2 = b3;
				g2 = g3;
				r2 = r3;
			}
			else
			{
				r2 = global::Sekai.ColorUtility.WHITE_ALPHA_1.r;
				g2 = global::Sekai.ColorUtility.WHITE_ALPHA_1.g;
				b2 = global::Sekai.ColorUtility.WHITE_ALPHA_1.b;
				a = global::Sekai.ColorUtility.WHITE_ALPHA_1.a;
			}
			_highlightTween?.Kill();
			_highlightTween = _characterBaseImage.DOColor(new global::UnityEngine.Color
			{
				r = r2,
				g = g2,
				b = b2,
				a = a
			}, 0.2f);
		}

		private void SetupCharacterNameImage(int gameCharacterUnitId)
		{
			int masterCharacterId = global::Sekai.CharacterUtility.GetMasterCharacterId(gameCharacterUnitId);
			global::UnityEngine.Texture texture = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundle<global::UnityEngine.Texture>(global::Sekai.AssetBundleNames.GetCharacterLabelHorizontalAssetBundleName(), global::Sekai.AssetBundleNames.GetCharacterHorizontalLabelFileNameByCharacterId(masterCharacterId));
			global::Sekai.UI.CustomRawImage[] characterNameImageArray = _characterNameImageArray;
			if (characterNameImageArray.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				global::Sekai.UI.CustomRawImage customRawImage = characterNameImageArray[(nint)num];
				customRawImage.texture = texture;
				customRawImage.SetNativeSize();
				if (num2 + 1 >= characterNameImageArray.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		private void SetupButton()
		{
			RefreshButton();
			_button.RemoveAllAndAddListener(_viewData.InvokeOnSelected);
		}

		private void RefreshButton()
		{
			ViewData viewData = _viewData;
			bool isSelected = viewData.IsSelected;
			_button.interactable = !isSelected && viewData.IsSelectable;
			ViewData viewData2 = _viewData;
			bool isSelectable = viewData2.IsSelectable;
			_button.enabled = isSelectable || viewData2.InInvitation;
		}

		public void Show()
		{
			gameObject.SetActive(value: true);
		}

		public void Hide()
		{
			gameObject.SetActive(value: false);
		}

		public void Dispose()
		{
			_highlightTween?.Kill();
			_highlightTween = null;
			_viewData = null;
		}
	}
}
