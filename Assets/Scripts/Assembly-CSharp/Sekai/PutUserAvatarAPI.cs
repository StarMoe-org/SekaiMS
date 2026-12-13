using System;
using CP;

namespace Sekai
{
	public class PutUserAvatarAPI : APICaller<UserAvatarRequest, UserAvatarResponse>
	{
		private UserAvatarRequest request;

		public PutUserAvatarAPI(UserAvatarRequest request)
		{
			this.request = request;
		}

		public override string Execute(APICore<UserAvatarRequest, UserAvatarResponse>.OnAPIEventHandler onCallBackResponse)
		{
			if (onCallBackResponse != null)
			{
				global::System.Delegate obj = global::System.Delegate.Combine(onFinishAPI, onCallBackResponse);
				if (obj is not null)
				{
					if (!(obj is APICore<UserAvatarRequest, UserAvatarResponse>.OnAPIEventHandler onAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
					onFinishAPI = onAPIEventHandler;
					if (!(obj is APICore<UserAvatarRequest, UserAvatarResponse>.OnAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
				}
				else
				{
					onFinishAPI = null;
				}
			}
			return Call($"user/{(global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.Information.userRegistration.userId.ToString())}/avatar", APICoreParam.Method.PUT, request, OnCallBack);
		}

		private void OnCallBack(APICore<UserAvatarRequest, UserAvatarResponse> apiCore)
		{
			if (apiCore.Result.State == APIState.SuccessComplete)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UpdateAll(apiCore.Response.updatedResources);
			}
			onFinishAPI?.Invoke(apiCore);
		}
	}
}
