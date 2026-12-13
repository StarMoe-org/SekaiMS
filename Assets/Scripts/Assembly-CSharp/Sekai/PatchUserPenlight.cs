using System;
using CP;

namespace Sekai
{
	public class PatchUserPenlight : APICaller<UserPenlightRequest, UserPenlightResponse>
	{
		private UserPenlightRequest request;

		public PatchUserPenlight(UserPenlightRequest request)
		{
			this.request = request;
		}

		public override string Execute(APICore<UserPenlightRequest, UserPenlightResponse>.OnAPIEventHandler onCallBackResponse)
		{
			if (onCallBackResponse != null)
			{
				global::System.Delegate obj = global::System.Delegate.Combine(onFinishAPI, onCallBackResponse);
				if (obj is not null)
				{
					if (!(obj is APICore<UserPenlightRequest, UserPenlightResponse>.OnAPIEventHandler onAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
					onFinishAPI = onAPIEventHandler;
					if (!(obj is APICore<UserPenlightRequest, UserPenlightResponse>.OnAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
				}
				else
				{
					onFinishAPI = null;
				}
			}
			return Call("user/" + request.userId + "/penlight/" + request.penlightId, APICoreParam.Method.PATCH, request, OnCallBack);
		}

		private void OnCallBack(APICore<UserPenlightRequest, UserPenlightResponse> apiCore)
		{
			if (apiCore.Result.State == APIState.SuccessComplete)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UpdateAll(apiCore.Response.updatedResources);
			}
			onFinishAPI?.Invoke(apiCore);
		}
	}
}
