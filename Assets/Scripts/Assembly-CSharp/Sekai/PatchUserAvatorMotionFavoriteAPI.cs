using System;
using CP;

namespace Sekai
{
	public class PatchUserAvatorMotionFavoriteAPI : APICaller<UserAvatarMotionFavoriteRequest, UserAvatarMotionFavoriteResponse>
	{
		private UserAvatarMotionFavoriteRequest request;

		public PatchUserAvatorMotionFavoriteAPI(UserAvatarMotionFavoriteRequest request)
		{
			this.request = request;
		}

		public override string Execute(APICore<UserAvatarMotionFavoriteRequest, UserAvatarMotionFavoriteResponse>.OnAPIEventHandler onCallBackResponse)
		{
			if (onCallBackResponse != null)
			{
				global::System.Delegate obj = global::System.Delegate.Combine(onFinishAPI, onCallBackResponse);
				if (obj is not null)
				{
					if (!(obj is APICore<UserAvatarMotionFavoriteRequest, UserAvatarMotionFavoriteResponse>.OnAPIEventHandler onAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
					onFinishAPI = onAPIEventHandler;
					if (!(obj is APICore<UserAvatarMotionFavoriteRequest, UserAvatarMotionFavoriteResponse>.OnAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
				}
				else
				{
					onFinishAPI = null;
				}
			}
			return Call("user/" + global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.Information.userGamedata.userId + "/avatar-motion-favorite", APICoreParam.Method.PATCH, request, OnCallBack);
		}

		private void OnCallBack(APICore<UserAvatarMotionFavoriteRequest, UserAvatarMotionFavoriteResponse> apiCore)
		{
			if (apiCore.Result.State == APIState.SuccessComplete)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UpdateAll(apiCore.Response.updatedResources);
			}
			onFinishAPI?.Invoke(apiCore);
		}
	}
}
