using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Sekai
{
	public static class MysekaiScreenShotUtility
	{
		public static void OnClickScreenShotButton(global::UnityEngine.Camera camera, ScreenShotUxGenerator screenShotUx, global::System.Threading.CancellationToken token)
		{
			// SekaiMS: the body was empty in the decompiled game; it runs the game's own screenshot below.
			TakeMysekaiScreenShotAsync(camera, screenShotUx, token);
		}

		private static void TakeMysekaiScreenShotAsync(global::UnityEngine.Camera camera, ScreenShotUxGenerator screenShotUx, global::System.Threading.CancellationToken token)
		{
			screenShotUx.PlayUx();
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("SE_PHOTO");
			new MysekaiScreenshotController(camera).TakeMysekaiScreenshotAsync(token).Forget();
		}
	}
}
