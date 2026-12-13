namespace FUnit.Legacy
{
	public interface IMorphObjectMapper
	{
		int GetBaseObjectIndex(string inRendererName);

		int GetTargetIndex(int inBaseObjectIndex, string inTargetName);
	}
}
