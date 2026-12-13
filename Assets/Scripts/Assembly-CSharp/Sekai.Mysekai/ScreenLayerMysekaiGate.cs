using System;
using CP;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Sekai.Mysekai
{
	public sealed class ScreenLayerMysekaiGate : global::Sekai.ScreenLayer
	{
		[global::UnityEngine.SerializeField]
		private MysekaiGateTabListController _tabListController;

		[global::UnityEngine.SerializeField]
		private MysekaiGateListViewController _gateListViewController;

		[global::UnityEngine.SerializeField]
		private MysekaiGateDetailInfoViewController _detailInfoViewController;

		private ScreenLayerMysekaiGatePresenter _presenter;

		protected override void OnBoot(global::Sekai.ScreenLayer.BootArgBase bootArg)
		{
			MysekaiGateTabListController tabListController = _tabListController;
			MysekaiGateListViewController gateListViewController = _gateListViewController;
			MysekaiGateDetailInfoViewController detailInfoViewController = _detailInfoViewController;
			try
			{
				_presenter = new ScreenLayerMysekaiGatePresenter(tabListController, gateListViewController, detailInfoViewController);
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
				global::Sekai.ScreenManager.Instance.BackUIScreen();
				return;
			}
			ScreenBootDone();
		}

		protected override void OnInitComponent()
		{
			Setup();
		}

		private void Setup()
		{
			_presenter.Setup(destroyCancellationToken, () =>
			{
				OnLevelUpGate().Forget();
			}, (MysekaiGateSkinModel x) =>
			{
				OnSkinReleased(x).Forget();
			});
		}

		private async global::Cysharp.Threading.Tasks.UniTask OnLevelUpGate()
		{
			global::Sekai.ScreenManager.Instance.DisableTapScreen(this);
			await _presenter.PlayLevelUpEffectAsync(this.GetCancellationTokenOnDestroy());
			global::Sekai.ScreenManager.Instance.EnableTapScreen(this);
			_presenter.Refresh();
		}

		private async global::Cysharp.Threading.Tasks.UniTask OnSkinReleased(MysekaiGateSkinModel mysekaiGateSkinModel)
		{
			global::Sekai.ScreenManager.Instance.DisableTapScreen(this);
			await _presenter.PlaySkinReleaseEffectAsync(mysekaiGateSkinModel.MysekaiGateSkinId, this.GetCancellationTokenOnDestroy());
			global::Sekai.ScreenManager.Instance.EnableTapScreen(this);
			global::Sekai.ScreenManager.Instance.ShowSubWindowDialog<MysekaiGateSkinReleaseDialog>(global::Sekai.WordingManager.Get("MSG_MYSEKAI_GATE_SKIN_RELEASE"), null, allowCloseExternal: true, global::Sekai.DialogType.MysekaiGateSkinReleaseDialog).Setup(mysekaiGateSkinModel);
			_presenter.Refresh();
		}

		protected override void OnExited()
		{
			_presenter?.Release();
		}
	}
}
