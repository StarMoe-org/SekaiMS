using System;
using System.Collections.Generic;
using CP;
using Sekai.Api;
using Sekai.ApiData;
using Sekai.Mysekai.Multi;

namespace Sekai.Mysekai
{
	public class MysekaiRoomKickoutService
	{
		private enum MysekaiKickConfirmDialogButtonType
		{
			Cancel,
			Kick,
			KickAndBlock
		}

		public void ExecuteKickout(string otherUserId)
		{
			global::System.Collections.Generic.Dictionary<string, global::System.Action> dictionary = new global::System.Collections.Generic.Dictionary<string, global::System.Action>();
			dictionary.Add(MysekaiKickConfirmDialogButtonType.Cancel.ToString(), null);
			dictionary.Add(MysekaiKickConfirmDialogButtonType.Kick.ToString(), () =>
			{
				this.ExecutePostUserMysekaiRoomKickoutApi(false, otherUserId);
			});
			dictionary.Add(MysekaiKickConfirmDialogButtonType.KickAndBlock.ToString(), () =>
			{
				this.ExecutePostUserMysekaiRoomKickoutApi(true, otherUserId);
			});
			MysekaiKickConfirmDialog mysekaiKickConfirmDialog = global::Sekai.ScreenManager.Instance.ShowMultiButtonDialog<MysekaiKickConfirmDialog>(global::Sekai.DialogType.MysekaiKickConfirmDialog, dictionary);
		}

		private void ExecutePostUserMysekaiRoomKickoutApi(bool withBlock, string otherUserId)
		{
			global::Sekai.ApiData.UserMysekaiRoomKickoutRequest userMysekaiRoomKickoutRequest = new global::Sekai.ApiData.UserMysekaiRoomKickoutRequest();
			userMysekaiRoomKickoutRequest.roomId = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room.RoomId;
			userMysekaiRoomKickoutRequest.targetUserId = global::CP.TextUtility.StringToLong(otherUserId);
			userMysekaiRoomKickoutRequest.withBlock = withBlock;
			global::Sekai.Api.PostUserMysekaiRoomKickoutApi caller = new global::Sekai.Api.PostUserMysekaiRoomKickoutApi(mysekaiOwnerUserId: global::CP.TextUtility.StringToLong(global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room.MysekaiOwnerId), userId: global::CP.SingletonMonoBehaviour<global::Sekai.UserAccountManager>.Instance.Data.UserId, userMysekaiRoomKickoutRequest: userMysekaiRoomKickoutRequest);
			global::Sekai.APICoreParam aPICoreParam = global::Sekai.APIExecutor.Instance.Execute(caller, (global::Sekai.APICore<global::Sekai.ApiData.UserMysekaiRoomKickoutRequest, global::Sekai.SuiteUser> result) =>
			{
				if (result.Result.State == global::Sekai.APIState.SuccessComplete)
				{
					string messageBody = global::Sekai.WordingManager.Get(withBlock ? "MSG_PLAYER_KICKOUT_AND_BLOCK_RESULT" : "MSG_PLAYER_KICKOUT_RESULT");
					global::Sekai.ScreenManager.Instance.ShowSubWindowDialog<global::Sekai.SubWindowDialog>(messageBody, null, allowCloseExternal: true, global::Sekai.DialogType.SubWindowDialog, global::Sekai.DisplayLayerType.Layer_Overlay);
				}
			}, null, global::Sekai.APICoreParam.AfterErrorDetectionType.Ok, global::Sekai.APICoreParam.AfterInterruptionType.Restart);
		}
	}
}
