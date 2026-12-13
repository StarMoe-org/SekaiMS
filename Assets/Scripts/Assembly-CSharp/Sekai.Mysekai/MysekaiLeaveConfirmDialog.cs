using System;
using System.Collections.Generic;
using CP;
using Sekai.UI;

namespace Sekai.Mysekai
{
	public class MysekaiLeaveConfirmDialog : global::Sekai.CommonMultiButtonDialog
	{
		public const string CancelButtonKey = "Cancel";

		public const string LeaveButtonKey = "Leave";

		public const string GoToVisitTopButtonKey = "GoToVisitTop";

		private bool _isOnClosedInvoked;

		public new global::System.Action OnClosed { get; set; }

		public static MysekaiLeaveConfirmDialog Show(string confirmMessage, global::System.Action onLeave, global::System.Action onClose = null)
		{
			MysekaiLeaveConfirmDialog dialog = null;
			global::System.Collections.Generic.Dictionary<string, global::System.Action> dictionary = new global::System.Collections.Generic.Dictionary<string, global::System.Action>();
			dictionary.Add("Cancel", null);
			dictionary.Add("Leave", () =>
			{
				MysekaiLeaveConfirmDialog mysekaiLeaveConfirmDialog = dialog;
				if (mysekaiLeaveConfirmDialog is not null)
				{
					mysekaiLeaveConfirmDialog._isOnClosedInvoked = true;
				}
				onLeave?.Invoke();
			});
			dictionary.Add("GoToVisitTop", () =>
			{
				MysekaiLeaveConfirmDialog mysekaiLeaveConfirmDialog = dialog;
				if (mysekaiLeaveConfirmDialog is not null)
				{
					mysekaiLeaveConfirmDialog._isOnClosedInvoked = true;
				}
				global::Sekai.ScreenManager.Instance.PushUIScreen(global::Sekai.MenuScreenType.MysekaiVisitTop);
			});
			dialog = global::Sekai.ScreenManager.Instance.ShowMultiButtonDialog<MysekaiLeaveConfirmDialog>(global::Sekai.DialogType.MysekaiLeaveConfirmDialog, dictionary, global::Sekai.DisplayLayerType.Layer_Overlay);
			if (dialog == null)
			{
				global::CP.LogUtility.LogError("MysekaiLeaveConfirmDialog のプレファブを取得できませんでした");
				return null;
			}
			dialog.ApplyMessageBody(confirmMessage);
			dialog.OnClosed = onClose;
			return dialog;
		}

		private void SuppressOnClosed()
		{
			_isOnClosedInvoked = true;
		}

		private void ApplyMessageBody(string text)
		{
			if (!(messageBodyTextMesh == null))
			{
				global::Sekai.UI.CustomTextMesh customTextMesh = messageBodyTextMesh;
				customTextMesh.UseWordingKey = false;
				customTextMesh.SetText(text);
			}
		}

		protected override void OnHardwareBackKeyProcess()
		{
			Close();
		}

		private void OnDestroy()
		{
			if (!_isOnClosedInvoked)
			{
				global::System.Action action = OnClosed;
				_isOnClosedInvoked = true;
				action?.Invoke();
			}
		}
	}
}
