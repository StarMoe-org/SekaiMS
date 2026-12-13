using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.Api;
using Sekai.ApiData;
using Sekai.Mysekai;

namespace Sekai.Service
{
	public class MysekaiBirthdayPartyGatherService : ServiceBase
	{
		private const int RETRY_COUNT = 3;

		private global::Sekai.ApiData.UserBirthdayPartyGatherResponse _apiResponse;

		public async global::Cysharp.Threading.Tasks.UniTask<global::Sekai.ApiData.UserBirthdayPartyGatherResponse> ExecuteGather(global::Sekai.ApiData.MasterBirthdayParty[] birthdayParties, global::System.Collections.Generic.IReadOnlyList<global::Sekai.Mysekai.MysekaiDropItemModel> gatherItems, global::System.Threading.CancellationToken ct)
		{
			if (gatherItems.Any((global::Sekai.Mysekai.MysekaiDropItemModel item) => !birthdayParties.Any((global::Sekai.ApiData.MasterBirthdayParty x) =>
			{
				global::Sekai.Mysekai.MysekaiDropItemModel mysekaiDropItemModel = item;
				return x.deliveryRewardMysekaiMaterialId == mysekaiDropItemModel.ResourceId;
			})))
			{
				global::CP.LogUtility.LogError("誕生日パーティーの収集アイテムに、開催中の誕生日パーティーに紐づいていないアイテムが含まれています。");
				gatherItems = gatherItems.Where((global::Sekai.Mysekai.MysekaiDropItemModel item) => birthdayParties.Any((global::Sekai.ApiData.MasterBirthdayParty x) =>
				{
					global::Sekai.Mysekai.MysekaiDropItemModel mysekaiDropItemModel = item;
					return x.deliveryRewardMysekaiMaterialId == mysekaiDropItemModel.ResourceId;
				})).ToList();
			}
			global::System.Collections.Generic.Dictionary<int, int> source = (from item in gatherItems
				group item by birthdayParties.First((global::Sekai.ApiData.MasterBirthdayParty x) =>
				{
					global::Sekai.Mysekai.MysekaiDropItemModel mysekaiDropItemModel = item;
					return x.deliveryRewardMysekaiMaterialId == mysekaiDropItemModel.ResourceId;
				}).id).ToDictionary((global::System.Linq.IGrouping<int, global::Sekai.Mysekai.MysekaiDropItemModel> group) => group.Key, (global::System.Linq.IGrouping<int, global::Sekai.Mysekai.MysekaiDropItemModel> group) => group.Sum((global::Sekai.Mysekai.MysekaiDropItemModel item) => item.Quantity));
			global::Sekai.ApiData.UserBirthdayPartyGatherRequest userBirthdayPartyGatherRequest = new global::Sekai.ApiData.UserBirthdayPartyGatherRequest();
			userBirthdayPartyGatherRequest.contents = source.Select((global::System.Collections.Generic.KeyValuePair<int, int> pair) => new global::Sekai.ApiData.UserBirthdayPartyGatherRequestContent
			{
				birthdayPartyId = pair.Key,
				gatheredCount = pair.Value
			}).ToList();
			global::Sekai.ApiData.UserBirthdayPartyGatherRequest request = userBirthdayPartyGatherRequest;
			int retryCount = 0;
			global::Sekai.ApiData.UserBirthdayPartyGatherResponse userBirthdayPartyGatherResponse;
			while (true)
			{
				if (!ct.IsCancellationRequested)
				{
					userBirthdayPartyGatherResponse = await ExecuteAPI(request, ct);
					if (userBirthdayPartyGatherResponse != null)
					{
						break;
					}
					int num = retryCount;
					retryCount = num + 1;
					if (num + 1 <= 2)
					{
						continue;
					}
				}
				userBirthdayPartyGatherResponse = null;
				break;
			}
			return userBirthdayPartyGatherResponse;
		}

		private async global::Cysharp.Threading.Tasks.UniTask<global::Sekai.ApiData.UserBirthdayPartyGatherResponse> ExecuteAPI(global::Sekai.ApiData.UserBirthdayPartyGatherRequest request, global::System.Threading.CancellationToken ct)
		{
			global::Sekai.ApiData.UserBirthdayPartyGatherResponse result;
			try
			{
				_apiResponse = null;
				status = Status.None;
				global::Sekai.APIExecutor.Instance.Execute(new global::Sekai.Api.PutUserMysekaiBirthdayPartyGatherApi(global::CP.SingletonMonoBehaviour<global::Sekai.UserAccountManager>.Instance.Data.UserId, request), OnFinishAPI, null, global::Sekai.APICoreParam.AfterErrorDetectionType.Through, global::Sekai.APICoreParam.AfterInterruptionType.Stay);
				await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => (uint)status >> 1 << 1 == 2, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, ct);
			}
			catch (global::System.Exception ex)
			{
				if (ex is global::System.OperationCanceledException)
				{
					result = null;
					return result;
				}
				throw ex;
			}
			if (status != Status.Success)
			{
				result = null;
			}
			else
			{
				result = _apiResponse;
				return result;
			}
			return result;
		}

		private void OnFinishAPI(global::Sekai.APICore<global::Sekai.ApiData.UserBirthdayPartyGatherRequest, global::Sekai.ApiData.UserBirthdayPartyGatherResponse> apiCore)
		{
			_apiResponse = apiCore.Response;
			httpStatusCode = apiCore.HttpInfo.ResultInfo.StatusCode;
			Status status;
			if (apiCore.CurrentState == global::Sekai.APIState.SuccessComplete)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UpdateAll(apiCore.Response.updatedResources);
				status = Status.Success;
			}
			else
			{
				status = Status.Error;
			}
			base.status = status;
		}
	}
}
