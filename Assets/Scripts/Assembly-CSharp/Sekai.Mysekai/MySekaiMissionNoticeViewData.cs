namespace Sekai.Mysekai
{
	public class MySekaiMissionNoticeViewData : NoticeViewDataBase
	{
		public int MissionId { get; set; }

		public string MissionName { get; set; }

		public int BeforeProgress { get; set; }

		public int AfterProgress { get; set; }

		public int MaxProgress { get; set; }

		public bool IsUpdate { get; set; }

		public bool IsComplete => AfterProgress >= MaxProgress;
	}
}
