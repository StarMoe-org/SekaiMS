using System.Threading;
using CP;
using Cysharp.Threading.Tasks;

namespace Sekai
{
	public class MysekaiAlertSubWindowDialog : SubWindowDialog
	{
		public override void Open()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("se_mysekai_ui_cancel");
			base.OpenAnimation();
			global::CP.SystemUtility.DelayCall(this, () =>
			{
				Close();
			}, 0.75f);
		}

		public override async global::Cysharp.Threading.Tasks.UniTask HideAsync(global::System.Threading.CancellationToken ct = default(global::System.Threading.CancellationToken))
		{
			SetDisplayed(isActive: false);
			if (animation != null)
			{
				await animation.CloseAnimation(0.5f, ct);
			}
		}
	}
}
