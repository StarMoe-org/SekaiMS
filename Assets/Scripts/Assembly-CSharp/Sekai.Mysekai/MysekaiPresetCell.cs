using System;
using Sekai.ApiData;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;
using UnityEngine.UI;

namespace Sekai.Mysekai
{
	public class MysekaiPresetCell : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage _presetImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsLoadingCircle _loadingObject;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _lockObject;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomInputFieldTextMesh _layoutNameLabel;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _penIcon;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _selectedObj;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton button;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.UI.AspectRatioFitter _aspectRatioFitter;

		private global::Sekai.ApiData.UserMysekaiSiteHousingPresetSlot _slotData;

		public bool IsCellLock { get; private set; }

		public int SlotID { get; private set; }

		public string ThumbnailPath => _slotData?.thumbnailPath;

		public void SetSelect(bool isSelected)
		{
			_selectedObj.SetActive(isSelected);
		}

		public void Setup(global::Sekai.ApiData.UserMysekaiSiteHousingPresetSlot slotData, int slotID, bool isLock, global::System.Action<global::Sekai.Mysekai.MysekaiPresetCell> clickEvent, global::System.Action<int, string> onEndEditName)
		{
			StopAllCoroutines();
			_slotData = slotData;
			SlotID = slotID;
			bool flag = isLock;
			global::UnityEngine.GameObject lockObject = _lockObject;
			IsCellLock = flag;
			lockObject.SetActive(flag);
			button.RemoveAllAndAddListener(() =>
			{
				clickEvent(this);
			});
			bool flag2 = isLock;
			_layoutNameLabel.enabled = !flag2 && slotData != null;
			bool flag3 = isLock;
			_penIcon.SetActive(!flag3 && slotData != null);
			_layoutNameLabel.onEndEdit.RemoveAllListeners();
			_layoutNameLabel.onEndEdit.AddListener((string str) =>
			{
				OnEditSlotName(slotData, isLock, onEndEditName, str);
			});
			global::Sekai.ApiData.UserMysekaiSiteHousingPresetSlot slotData2 = _slotData;
			if (slotData2 != null)
			{
				string text = slotData2.name;
				if (text != null)
				{
					_layoutNameLabel.text = text;
					return;
				}
			}
			_layoutNameLabel.text = global::Sekai.WordingManager.Get("WORD_PRESET_SLOT_NAME") + (int)slotID;
		}

		private void OnEditSlotName(global::Sekai.ApiData.UserMysekaiSiteHousingPresetSlot slotData, bool isLock, global::System.Action<int, string> onEndEditName, string str)
		{
			if (slotData == null || isLock)
			{
				return;
			}
			if (string.IsNullOrEmpty(str))
			{
				string messageBody = global::Sekai.WordingManager.Get("MSG_ERROR_NAME_INPUT_MIN");
				global::Sekai.SubWindowDialog subWindowDialog = global::Sekai.ScreenManager.Instance.ShowSubWindowDialog<global::Sekai.SubWindowDialog>(messageBody);
			}
			else
			{
				if (!global::Sekai.NGWordChecker.CheckNGWords(str))
				{
					_layoutNameLabel.text = str;
					onEndEditName?.Invoke(SlotID, str);
					return;
				}
				global::Sekai.NGWordChecker.ShowNGWordSubWindow();
			}
			string text = _slotData.name;
			if (text != null)
			{
				_layoutNameLabel.text = text;
			}
		}

		public void SetLoading(bool isLoading)
		{
			_loadingObject.gameObject.SetActive(isLoading);
			_presetImage.gameObject.SetActive(value: true);
			if (isLoading)
			{
				ClearCache();
			}
		}

		public void ClearCache()
		{
			if (_presetImage.texture != null)
			{
				UnityEngine.Object.Destroy(_presetImage.texture);
				_presetImage.texture = null;
			}
		}

		public void SetTexture(global::UnityEngine.Texture2D texture)
		{
			if (texture == null)
			{
				ClearCache();
				_presetImage.gameObject.SetActive(value: false);
			}
			else
			{
				_presetImage.texture = texture;
				_aspectRatioFitter.aspectRatio = (float)texture.width / (float)texture.height;
				SetLoading(isLoading: false);
			}
		}

		public global::UnityEngine.Texture2D GetTexture()
		{
			global::UnityEngine.Texture texture = _presetImage.texture;
			if (texture is not null)
			{
				return texture as global::UnityEngine.Texture2D;
			}
			return null;
		}

		public string GetLayoutName()
		{
			return _layoutNameLabel.text;
		}

		public bool HasData()
		{
			return _slotData != null;
		}

		public int GetCurrentPhenomenaId()
		{
			return _slotData?.mysekaiPhenomenaId ?? 0;
		}
	}
}
