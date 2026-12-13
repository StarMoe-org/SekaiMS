using CP;
using Sekai.ApiData;

namespace Sekai.Mysekai
{
	public class MysekaiTalkData
	{
		private global::Sekai.ApiData.MasterMysekaiCharacterTalk _masterMysekaiCharacterTalk;

		public int TalkCharacterCount;

		public int MysekaiMasterCharacterTalkId { get; }

		public bool IsRead { get; private set; }

		public global::Sekai.ApiData.MasterMysekaiCharacterTalk MasterMysekaiCharacterTalk
		{
			get
			{
				global::Sekai.ApiData.MasterMysekaiCharacterTalk masterMysekaiCharacterTalk = _masterMysekaiCharacterTalk;
				if (masterMysekaiCharacterTalk == null)
				{
					_masterMysekaiCharacterTalk = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiCharacterTalk(MysekaiMasterCharacterTalkId);
					masterMysekaiCharacterTalk = _masterMysekaiCharacterTalk;
				}
				int talkCharacterCount = masterMysekaiCharacterTalk.GetMysekaiGameCharacterUnitGroup().None0GameCharacterUnitIds.Length;
				global::Sekai.ApiData.MasterMysekaiCharacterTalk masterMysekaiCharacterTalk2 = _masterMysekaiCharacterTalk;
				TalkCharacterCount = talkCharacterCount;
				return masterMysekaiCharacterTalk2;
			}
		}

		public void MarkAsRead()
		{
			IsRead = true;
		}

		public MysekaiTalkData(global::Sekai.ApiData.UserMysekaiCharacterTalkWithReadHistory talkData)
		{
			MysekaiMasterCharacterTalkId = talkData.mysekaiCharacterTalkId;
			IsRead = talkData.isRead;
		}

		public MysekaiTalkData(int talkId)
		{
			MysekaiMasterCharacterTalkId = talkId;
			IsRead = false;
		}

		public void UpdateRead(bool state)
		{
			IsRead = state;
		}
	}
}
