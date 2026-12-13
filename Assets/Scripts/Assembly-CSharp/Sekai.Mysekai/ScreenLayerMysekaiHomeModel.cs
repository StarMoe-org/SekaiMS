using System;
using CP;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;
using Sekai.Mysekai.Multi;


namespace Sekai.Mysekai
{
	public class ScreenLayerMysekaiHomeModel
	{
		public bool IsOwner { get; private set; }

		public string UserName { get; private set; }

		public MysekaiUniqueID SelectUID { get; private set; }

		public ScreenLayerMysekaiHomeModel()
		{
			IsOwner = global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.IsOwner();
			UserName = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiMultiplayController>.Instance.MysekaiUserName;
		}

		public void SetSelectUID(MysekaiUniqueID uniqueID)
		{
			SelectUID = uniqueID;
		}

		public bool IsAllowedToEdit()
		{
			
			return IsOwner;
		}

		public bool IsMysekaiHousingCompetitionSubmit()
		{
			
		 return default; }

		

		public void ChangeReviewStatus()
		{
			
		}

		public async global::Cysharp.Threading.Tasks.UniTask ExecuteReviewAPI(global::System.Action onFinish = null)
		{
			
		}
	}
}
