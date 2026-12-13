using System;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.Mysekai;
using Sekai.Mysekai.Multi;
using UnityEngine;

namespace Sekai
{
	public class ScreenLayerMysekaiSecretShop : ScreenLayer
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.Mysekai.MysekaiSecretShopPresenter _mysekaiSecretShopPresenter;

		protected override void OnBoot(BootArgBase bootArg)
		{
			global::Sekai.Mysekai.MysekaiUtility.SetMysekaiCommonEnable(isEnable: false);
			global::Sekai.Mysekai.Multi.PlayerPropertyConst.PlayerStatusIconType playerStatusIconType = global::Sekai.Mysekai.MysekaiUtility.ConvertActionButtonTypeToStatusIconType(global::Sekai.Mysekai.PlayerActionButtonType.OpenSecretShop);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room.SendPlayerStatusIconType(playerStatusIconType);
			BootProcess();
		}

		private void BootProcess()
		{
			try
			{
				_mysekaiSecretShopPresenter.Setup();
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
				ScreenManager.Instance.BackUIScreen();
				return;
			}
			ScreenBootDone();
		}

		protected override void OnInitComponent()
		{
			_mysekaiSecretShopPresenter.RefreshItemListView();
			_mysekaiSecretShopPresenter.StartupProcessAsync().Forget();
		}

		protected override void OnScreenStart()
		{
		}

		protected override void OnFinishStartAnimation()
		{
		}

		public override void OnWillExit()
		{
			ScreenWillExitDone();
		}

		protected override void OnExitStart()
		{
			_mysekaiSecretShopPresenter.PlayCloseAnimationAsync(ScreenExitDone).Forget();
		}

		protected override void OnExited()
		{
			_mysekaiSecretShopPresenter.Dispose();
			global::Sekai.Mysekai.MysekaiUtility.SetMysekaiCommonEnable(isEnable: true);
		}

		protected override void OnExitScene()
		{
		}
	}
}
