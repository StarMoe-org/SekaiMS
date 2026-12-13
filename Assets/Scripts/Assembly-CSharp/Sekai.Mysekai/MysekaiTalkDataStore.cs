using System.Collections.Generic;
using System.Linq;
using CP;
using Sekai.ApiData;
using Sekai.Extensions;
using Sekai.Mysekai.Multi;

namespace Sekai.Mysekai
{
	public class MysekaiTalkDataStore : MysekaiSingletonMonoBehaviour<MysekaiTalkDataStore>
	{
		private global::System.Collections.Generic.IReadOnlyList<global::Sekai.Mysekai.MysekaiTalkData> _talkList = new global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiTalkData>();

		public global::System.Collections.Generic.IReadOnlyList<global::Sekai.Mysekai.MysekaiTalkData> TalkList => _talkList;

		private void UpdateTalkList(global::System.Collections.Generic.ICollection<global::Sekai.Mysekai.MysekaiTalkData> talkList)
		{
			_talkList = talkList.ToList();
			if (_talkList.Count == 0 || MysekaiTutorialManager.IsTutorial)
			{
				return;
			}
			long userId = global::CP.SingletonMonoBehaviour<global::Sekai.UserAccountManager>.Instance.Data.UserId;
			if (global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room != null && global::CP.SingletonMonoBehaviour<global::Sekai.MultiplayCore>.Instance.Room != null && global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.IsOwner())
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room.SendNPCTalkDataMessage(userId.ToString(), _talkList.Select((MysekaiTalkData talk) => talk.MysekaiMasterCharacterTalkId).ToArray());
			}
		}

		public void MarkTalkAsRead(int talkId)
		{
			_talkList.FirstOrDefault((MysekaiTalkData data) => data.MysekaiMasterCharacterTalkId == talkId)?.UpdateRead(state: true);
		}

		public void SetTalkList(global::System.Collections.Generic.ICollection<global::Sekai.ApiData.UserMysekaiCharacterTalkWithReadHistory> talkData)
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTalkDataStore>.Instance.UpdateTalkList(talkData.ToMysekaiTalkData());
		}

		public void SetTalkList(global::System.Collections.Generic.ICollection<global::Sekai.Mysekai.MysekaiTalkData> talkData)
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTalkDataStore>.Instance.UpdateTalkList(talkData);
		}

		public void UpdateTalkList(global::System.Collections.Generic.ICollection<global::Sekai.ApiData.UserMysekaiCharacterTalkWithReadHistory> unReadHistories, global::System.Collections.Generic.ICollection<global::Sekai.ApiData.UserMysekaiCharacterTalkWithReadHistory> addTalkIds, global::System.Collections.Generic.ICollection<int> deleteTalkIds)
		{
			global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiTalkData> list = _talkList.Where((MysekaiTalkData talk) =>
			{
				global::System.Collections.Generic.ICollection<int> collection = deleteTalkIds;
				return collection == null || !collection.Contains(talk.MysekaiMasterCharacterTalkId);
			}).ToList();
			int[] source = list.Select((MysekaiTalkData talk) => talk.MysekaiMasterCharacterTalkId).ToArray();
			if (!addTalkIds.IsNullOrEmpty())
			{
				foreach (global::Sekai.ApiData.UserMysekaiCharacterTalkWithReadHistory addTalkId in addTalkIds)
				{
					if (!source.Contains(addTalkId.mysekaiCharacterTalkId))
					{
						list.Add(addTalkId.ToMysekaiTalkData());
					}
				}
			}
			if (!unReadHistories.IsNullOrEmpty())
			{
				foreach (global::Sekai.ApiData.UserMysekaiCharacterTalkWithReadHistory unReadHistory in unReadHistories)
				{
					if (!source.Contains(unReadHistory.mysekaiCharacterTalkId))
					{
						list.Add(unReadHistory.ToMysekaiTalkData());
					}
				}
			}
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTalkDataStore>.Instance.UpdateTalkList(list);
		}

		public void UpdateForTutorialTalkList()
		{
			global::Sekai.ApiData.UserMysekaiCharacterTalkWithReadHistory[] data = (from masterTutorialTalk in global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiTutorialFixtureCharacterTalks()
				select new global::Sekai.ApiData.UserMysekaiCharacterTalkWithReadHistory
				{
					isRead = false,
					mysekaiCharacterTalkId = masterTutorialTalk.mysekaiCharacterTalkId
				}).ToArray();
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTalkDataStore>.Instance.UpdateTalkList(data.ToMysekaiTalkData());
		}

		public void UpdateReadData(int talkId)
		{
			_talkList.FirstOrDefault((MysekaiTalkData talk) => talk.MysekaiMasterCharacterTalkId == talkId)?.UpdateRead(state: true);
		}
	}
}
