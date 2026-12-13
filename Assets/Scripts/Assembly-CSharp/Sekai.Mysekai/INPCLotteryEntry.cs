namespace Sekai.Mysekai
{
	public interface INPCLotteryEntry
	{
		float Percent { get; }

		bool TryCreatePlan(out NPCObjectivePlan plan);
	}
}
