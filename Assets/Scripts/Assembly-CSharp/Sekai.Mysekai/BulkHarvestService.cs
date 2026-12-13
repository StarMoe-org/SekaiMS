using System;
using System.Collections.Generic;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.Api;
using Sekai.ApiData;
using Sekai.Extensions;
using Sekai.Service;

namespace Sekai.Mysekai
{
	public class BulkHarvestService : global::Sekai.Service.ServiceBase
	{
		public const string ERROR_CODE_PASS_INVALID = "mysekai_colorful_pass_invalid";

		private global::Sekai.ApiData.UserMysekaiSiteBulkHarvestResponse _apiResponse;

		private bool _isInterrupted;

		public async global::Cysharp.Threading.Tasks.UniTask<global::Sekai.Mysekai.BulkHarvestExecuteResult> Execute(global::Sekai.Api.PostUserMysekaiBulkHarvestApi postUserMysekaiBulkHarvestApi, global::System.Threading.CancellationToken cancellationToken)
		{
			_apiResponse = null;
			status = global::Sekai.Service.ServiceBase.Status.None;
			_isInterrupted = false;
			global::Sekai.APICoreParam apiCoreParam = null;
			global::Sekai.ApiData.UserMysekaiSiteBulkHarvestResponse apiResponse;
			BulkHarvestExecuteResult result;
			try
			{
				apiCoreParam = global::Sekai.APIExecutor.Instance.Execute(postUserMysekaiBulkHarvestApi, OnFinishAPI, OnInterruption, global::Sekai.APICoreParam.AfterErrorDetectionType.Through, global::Sekai.APICoreParam.AfterInterruptionType.Stay, showLoadingIndicator: false, enableExecutingTap: true);
				await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => (uint)status >> 1 << 1 == 2, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, cancellationToken);
				Check();
				apiResponse = _apiResponse;
			}
			catch (global::System.Exception ex)
			{
				string text;
				if (((!(ex is global::System.OperationCanceledException)) ? 8 : 7) != 7)
				{
					if (ex != null && ex is global::Sekai.Service.ServiceException)
					{
						global::Sekai.APICoreParam aPICoreParam = apiCoreParam;
						if (aPICoreParam != null)
						{
							global::Sekai.ClientErrorResponse convertedErrorResponse = aPICoreParam.ConvertedErrorResponse;
							if (convertedErrorResponse != null)
							{
								text = convertedErrorResponse.ErrorCode;
								result = new BulkHarvestExecuteResult(null, text);
								goto IL_031e;
							}
						}
					}
					result = default;
					text = null;
				}
				else
				{
					result = default;
					return result;
				}
				IL_031e:
				if (_isInterrupted)
				{
					result = default;
				}
				else if (!(text == "mysekai_colorful_pass_invalid"))
				{
					global::CP.LogUtility.LogException(ex);
				}
				return result;
			}
			result = new BulkHarvestExecuteResult(apiResponse, null);
			return result;
		}

		private void OnFinishAPI(global::Sekai.APICore<global::Sekai.ApiData.UserMysekaiSiteBulkHarvestRequest, global::Sekai.ApiData.UserMysekaiSiteBulkHarvestResponse> apiCore)
		{
			if (apiCore.CurrentState == global::Sekai.APIState.SuccessComplete)
			{
				status = global::Sekai.Service.ServiceBase.Status.Success;
				_apiResponse = apiCore.Response;
				global::Sekai.ApiData.UserMysekaiSiteBulkHarvestResponse response = apiCore.Response;
				UpdateHarvestUser(response.updatedResources, response.playerRankRewards);
				HarvestUserDataManager.Instance.SetHarvestInBreakTime(apiCore.Response.isInBreakTime);
			}
			else
			{
				status = global::Sekai.Service.ServiceBase.Status.Error;
			}
			httpStatusCode = apiCore.HttpInfo.ResultInfo.StatusCode;
		}

		private void OnInterruption()
		{
			_isInterrupted = true;
			status = global::Sekai.Service.ServiceBase.Status.Error;
		}

		private void UpdateHarvestUser(global::Sekai.SuiteUser updatedResources, global::System.Collections.Generic.List<global::Sekai.UserResource> playerRankRewards)
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UpdateAll(updatedResources);
			if (!playerRankRewards.IsNullOrEmpty())
			{
				MysekaiPlayerRankUpData.UpdateData(updatedResources.userGamedata.rank, playerRankRewards);
			}
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.UpdateHarvestUser, new UpdateHarvestUserEventData());
		}
	}
}
