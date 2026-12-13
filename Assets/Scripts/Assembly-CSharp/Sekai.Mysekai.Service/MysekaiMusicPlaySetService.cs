using CP;
using Cysharp.Threading.Tasks;
using Sekai.Api;
using Sekai.ApiData;
using Sekai.Service;

namespace Sekai.Mysekai.Service
{
	public sealed class MysekaiMusicPlaySetService : global::Sekai.Service.ServiceBase
	{
		public async global::Cysharp.Threading.Tasks.UniTask Execute(int mysekaiSiteId, int musicPlayFixtureId, int musicPlayFixtureColorId, global::Sekai.Mysekai.MysekaiMusicRecordModel musicRecordModel)
		{
			status = global::Sekai.Service.ServiceBase.Status.None;
			global::Sekai.ApiData.UserMysekaiMusicPlaySetRequest userMysekaiMusicPlaySetRequest = new global::Sekai.ApiData.UserMysekaiMusicPlaySetRequest();
			userMysekaiMusicPlaySetRequest.mysekaiSiteId = mysekaiSiteId;
			userMysekaiMusicPlaySetRequest.mysekaiMusicRecordId = musicRecordModel.SelectedId;
			int? musicVocalId = musicRecordModel.MusicVocalId;
			userMysekaiMusicPlaySetRequest.isInstrumental = false;
			userMysekaiMusicPlaySetRequest.musicVocalId = musicVocalId;
			userMysekaiMusicPlaySetRequest.mysekaiFixtureId = musicPlayFixtureId;
			userMysekaiMusicPlaySetRequest.textureId = musicPlayFixtureColorId;
			global::Sekai.Api.PutUserMysekaiMusicPlaySetApi caller = new global::Sekai.Api.PutUserMysekaiMusicPlaySetApi(global::CP.SingletonMonoBehaviour<global::Sekai.UserAccountManager>.Instance.Data.UserId, userMysekaiMusicPlaySetRequest);
			global::Sekai.APIExecutor.Instance.Execute(caller, OnFinishAPI, null, global::Sekai.APICoreParam.AfterErrorDetectionType.RetryCancel, global::Sekai.APICoreParam.AfterInterruptionType.Stay, showLoadingIndicator: false);
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => (uint)status >> 1 << 1 == 2);
			Check();
		}

		private void OnFinishAPI(global::Sekai.APICore<global::Sekai.ApiData.UserMysekaiMusicPlaySetRequest, global::Sekai.SuiteUser> apiCore)
		{
			if (apiCore.CurrentState == global::Sekai.APIState.SuccessComplete)
			{
				status = global::Sekai.Service.ServiceBase.Status.Success;
				global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UpdateAll(apiCore.Response);
			}
			else
			{
				httpStatusCode = apiCore.HttpInfo.ResultInfo.StatusCode;
				status = global::Sekai.Service.ServiceBase.Status.Error;
			}
		}
	}
}
