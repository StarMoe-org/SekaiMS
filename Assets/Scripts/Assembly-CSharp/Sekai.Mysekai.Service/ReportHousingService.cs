using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.Api;
using Sekai.ApiData;
using Sekai.Service;

namespace Sekai.Mysekai.Service
{
	public sealed class ReportHousingService : global::Sekai.Service.ServiceBase
	{
		private readonly long _userId;

		private readonly long _reportedUserId;

		private readonly string _location;

		private readonly string[] _communityReportTypes;

		private readonly global::System.Collections.Generic.List<string> _housingReportPartTypes;

		public ReportHousingService(long reportedUserId, string location, global::Sekai.CommunityReportUtility.CommunityReportType[] communityReportTypes, global::Sekai.UserMysekaiHousingReportPartType[] housingReportPartTypes)
		{
			long userId = global::CP.SingletonMonoBehaviour<global::Sekai.UserAccountManager>.Instance.Data.UserId;
			_location = location;
			_userId = userId;
			_reportedUserId = reportedUserId;
			_communityReportTypes = communityReportTypes.Select((global::Sekai.CommunityReportUtility.CommunityReportType x) => x.ToString()).ToArray();
			_housingReportPartTypes = housingReportPartTypes.Select((global::Sekai.UserMysekaiHousingReportPartType x) => x.ToString()).ToList();
		}

		public async global::Cysharp.Threading.Tasks.UniTask<bool> ExecuteAsync()
		{
			status = global::Sekai.Service.ServiceBase.Status.None;
			global::Sekai.ApiData.UserReportMysekaiHousingRequest userReportMysekaiHousingRequest = new global::Sekai.ApiData.UserReportMysekaiHousingRequest();
			global::Sekai.UserReportReason userReportReason = new global::Sekai.UserReportReason();
			userReportReason.userReportLocation = _location;
			userReportReason.userReportReasonTypes = _communityReportTypes;
			userReportMysekaiHousingRequest.userReportReason = userReportReason;
			userReportMysekaiHousingRequest.userMysekaiHousingReportPartTypes = _housingReportPartTypes;
			global::Sekai.Api.PostUserReportMysekaiHousingApi caller = new global::Sekai.Api.PostUserReportMysekaiHousingApi(_userId, _reportedUserId, userReportMysekaiHousingRequest);
			global::Sekai.APIExecutor.Instance.Execute(caller, OnFinishAPI, OnInterruption, global::Sekai.APICoreParam.AfterErrorDetectionType.Ok, global::Sekai.APICoreParam.AfterInterruptionType.Restart);
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => (uint)status >> 1 << 1 == 2);
			bool result;
			try
			{
				Check();
			}
			catch (global::System.Exception ex)
			{
				if (ex is global::Sekai.Service.ServiceException)
				{
					global::CP.LogUtility.LogException(ex);
					result = false;
					return result;
				}
				throw ex;
			}
			result = true;
			return result;
		}

		private void OnFinishAPI(global::Sekai.APICore<global::Sekai.ApiData.UserReportMysekaiHousingRequest, global::Sekai.EmptyResponse> apiCore)
		{
			if (apiCore.CurrentState == global::Sekai.APIState.SuccessComplete)
			{
				status = global::Sekai.Service.ServiceBase.Status.Success;
			}
		}

		private void OnInterruption()
		{
			status = global::Sekai.Service.ServiceBase.Status.Error;
		}
	}
}
