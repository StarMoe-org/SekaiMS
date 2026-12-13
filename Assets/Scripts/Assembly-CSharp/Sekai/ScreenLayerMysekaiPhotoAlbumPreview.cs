using System;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.Mysekai;
using UnityEngine;

namespace Sekai
{
	public class ScreenLayerMysekaiPhotoAlbumPreview : ScreenLayer
	{
		public class BootArg : BootArgBase
		{
			public readonly int PhotoSeq;

			public BootArg(int photoSeq)
			{
				PhotoSeq = photoSeq;
			}
		}

		[global::UnityEngine.SerializeField]
		private global::Sekai.Mysekai.MysekaiPhotoAlbumPreview _photoAlbumPreview;

		protected override void OnBoot(BootArgBase bootArg)
		{
			global::Sekai.Mysekai.MysekaiUtility.HideMysekaiMultiplayUI();
			OnBootAsync(bootArg).Forget();
		}

		private async global::Cysharp.Threading.Tasks.UniTask OnBootAsync(BootArgBase bootArgBase)
		{
			try
			{
				if (bootArgBase == null || !(bootArgBase is BootArg))
				{
					throw new global::System.ArgumentException("BootArgが設定されていません.");
				}
				await _photoAlbumPreview.SetupAsync((bootArgBase as BootArg).PhotoSeq);
				_photoAlbumPreview.Show();
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
				_photoAlbumPreview.Hide();
			}
			ScreenBootDone();
		}

		protected override void OnInitComponent()
		{
		}

		protected override void OnScreenStart()
		{
		}

		protected override void OnFinishStartAnimation()
		{
		}

		public override void OnWillExit()
		{
			global::Sekai.Mysekai.MysekaiUtility.ShowMysekaiMultiplayUI();
			ScreenWillExitDone();
		}

		protected override void OnExitStart()
		{
		}

		protected override void OnExited()
		{
		}

		protected override void OnExitScene()
		{
		}
	}
}
