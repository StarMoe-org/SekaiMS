using System;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.Mysekai.Service;

namespace Sekai.Mysekai
{
	public sealed class MysekaiInfoUtility
	{
		public static bool TryMoveScreenLayerMysekaiInfo()
		{
			bool flag = global::Sekai.ScreenManager.Instance.IsActiveScreen(global::Sekai.MenuScreenType.MysekaiInfo);
			if (!flag)
			{
				global::Sekai.ScreenLayerMysekaiInfoBootData bootArg = new global::Sekai.ScreenLayerMysekaiInfoBootData(new MysekaiInfoRankPageViewDataModel(new MysekaiRankGaugeViewDataModel(new MysekaiRankModel()), MoveScreenLayerMysekaiPhotoSelect));
				global::Sekai.ScreenManager.Instance.PushUIScreen(global::Sekai.MenuScreenType.MysekaiInfo, bootArg);
			}
			return !flag;
		}

		public static int GetSettingPhotoSeq()
		{
			return global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiGamedata.userMysekaiPhotoSeq;
		}

		private static void MoveScreenLayerMysekaiPhotoSelect()
		{
			global::Sekai.ScreenManager.Instance.PushUIScreen(global::Sekai.MenuScreenType.MysekaiPhotoSelect);
		}

		public static async global::Cysharp.Threading.Tasks.UniTask<bool> ExecuteSettingAPIAsync(int userMysekaiPhotoSeq)
		{
			bool result;
			try
			{
				await new global::Sekai.Mysekai.Service.MysekaiPhotoSetToMysekaiInfoAPIService().ExecuteSettingAsync(userMysekaiPhotoSeq);
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
				result = false;
				return result;
			}
			result = true;
			return result;
		}

		public static async global::Cysharp.Threading.Tasks.UniTask<bool> ExecuteReleaseAPIAsync()
		{
			bool result;
			try
			{
				await new global::Sekai.Mysekai.Service.MysekaiPhotoSetToMysekaiInfoAPIService().ExecuteReleaseAsync();
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
				result = false;
				return result;
			}
			result = true;
			return result;
		}
	}
}
