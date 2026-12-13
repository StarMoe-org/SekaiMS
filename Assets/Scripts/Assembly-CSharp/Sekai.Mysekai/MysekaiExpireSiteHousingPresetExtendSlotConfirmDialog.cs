using System;
using CP;
using Cysharp.Threading.Tasks;

using Sekai.Extensions;
using Sekai.Mysekai.Service;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai
{
	public sealed class MysekaiExpireSiteHousingPresetExtendSlotConfirmDialog : global::Sekai.DialogBase
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _messageText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _cancelButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _deleteButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _toCrystalShopButton;

		private global::System.Action<bool> _onConfirmed;

		public void Setup(global::System.Action<bool> onConfirmed)
		{
			_onConfirmed = onConfirmed;
			SetupMessage();
			_cancelButton.RemoveAllAndAddListener(OnCancel);
			_deleteButton.RemoveAllAndAddListener(OnDelete);
			_toCrystalShopButton.RemoveAllAndAddListener(OnToCrystalShop);
		}

		private void SetupMessage()
		{
			string value = string.Format(global::Sekai.WordingManager.Get("FORMAT_MYSEKAI_EXPIRE_SITE_HOUSING_PRESET_EXTEND_SLOT_CONFIRM"), global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiColorfulPass().mysekaiSiteHousingPresetSlotExpireDays);
			_messageText.SetText(value);
		}

		private void OnCancel()
		{
			_onConfirmed?.Invoke(obj: false);
			Close();
		}

		private void OnDelete()
		{
			ShowConfirmDeleteDialog();
		}

		private void ShowConfirmDeleteDialog()
		{
			global::Sekai.Common2ButtonDialog common2ButtonDialog = global::Sekai.ScreenManager.Instance.Show2ButtonDialog<global::Sekai.Common2ButtonDialog>(global::Sekai.DialogType.Common2ButtonDialog, "MYSEKAI_EXPIRE_SITE_HOUSING_PRESET_EXTEND_SLOT_CONFIRM", "WORD_OK", "WORD_CANCEL", () =>
			{
				DeleteProcessAsync().Forget();
			}, null, global::Sekai.DisplayLayerType.Layer_Dialog, global::Sekai.DialogSize.Small);
		}

		private async global::Cysharp.Threading.Tasks.UniTask DeleteProcessAsync()
		{
			try
			{
				await new global::Sekai.Mysekai.Service.MysekaiHousingPresetExpireExtendedSlotDeleteService().ExecuteAsync(this.GetCancellationTokenOnDestroy());
				_onConfirmed?.Invoke(obj: true);
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
				_onConfirmed?.Invoke(obj: false);
			}
			finally
			{
				Close();
			}
		}

		private void OnToCrystalShop()
		{
			_onConfirmed?.Invoke(obj: false);
			
			global::Sekai.ScreenManager.Instance.PushUIScreen(global::Sekai.MenuScreenType.CrystalShop);
			Close();
		}

		protected override void OnCloseExternal()
		{
			_onConfirmed?.Invoke(obj: false);
			Close();
			base.OnCloseExternal();
		}

		public override void Close()
		{
			_onConfirmed = null;
			base.Close();
		}
	}
}
