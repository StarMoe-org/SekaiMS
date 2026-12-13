namespace Sekai.Mysekai
{
	public interface IReservationHostLowerState
	{
		NPCAvatarAITalkData ActiveTalkData { get; }

		bool IsAcceptingArrivals();
	}
}
