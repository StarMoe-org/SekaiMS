namespace Sekai.Mysekai
{
	public class MysekaiRankUpEventData : MysekaiEventDataBase
	{
		public int NextRank { get; private set; }

		public MysekaiRankUpEventData(int rank)
			: base(MysekaiEventType.MysekaiRankUp)
		{
			NextRank = rank;
		}
	}
}
