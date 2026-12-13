using CP;
using Cysharp.Threading.Tasks;
using Sekai.Api;
using Sekai.ApiData;
using Sekai.Service;

namespace Sekai.Mysekai.Service
{
	public sealed class MysekaiPhotoSetToMysekaiInfoAPIService : global::Sekai.Service.ServiceBase
	{
		public async global::Cysharp.Threading.Tasks.UniTask ExecuteSettingAsync(int userMysekaiPhotoSeq)
		{
			await ExecuteCoreAsync(userMysekaiPhotoSeq);
		}

		public async global::Cysharp.Threading.Tasks.UniTask ExecuteReleaseAsync()
		{
			await ExecuteCoreAsync(null);
		}

		private async global::Cysharp.Threading.Tasks.UniTask ExecuteCoreAsync(int? userMysekaiPhotoSeq)
		{
			status = global::Sekai.Service.ServiceBase.Status.None;
			global::Sekai.ApiData.UserMysekaiPhotoSetToMysekaiInfoRequest userMysekaiPhotoSetToMysekaiInfoRequest = new global::Sekai.ApiData.UserMysekaiPhotoSetToMysekaiInfoRequest();
			userMysekaiPhotoSetToMysekaiInfoRequest.userMysekaiPhotoSeq = userMysekaiPhotoSeq;
			global::Sekai.Api.PatchUserMysekaiPhotoSetToMysekaiInfoApi caller = new global::Sekai.Api.PatchUserMysekaiPhotoSetToMysekaiInfoApi(global::CP.SingletonMonoBehaviour<global::Sekai.UserAccountManager>.Instance.Data.UserId, userMysekaiPhotoSetToMysekaiInfoRequest);
			global::Sekai.APIExecutor.Instance.Execute(caller, OnFinishAPI, OnInterruption, global::Sekai.APICoreParam.AfterErrorDetectionType.RetryCancel, global::Sekai.APICoreParam.AfterInterruptionType.Stay, showLoadingIndicator: false);
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => (uint)status >> 1 << 1 == 2);
			Check();
		}

		private void OnFinishAPI(global::Sekai.APICore<global::Sekai.ApiData.UserMysekaiPhotoSetToMysekaiInfoRequest, global::Sekai.SuiteUser> apiCore)
		{
			if (apiCore.CurrentState == global::Sekai.APIState.SuccessComplete)
			{
				status = global::Sekai.Service.ServiceBase.Status.Success;
				global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UpdateAll(apiCore.Response);
			}
		}

		private void OnInterruption()
		{
			status = global::Sekai.Service.ServiceBase.Status.Error;
		}
	}
}
