namespace Sekai.Mysekai
{
	public class NPCAvatarInterruptData
	{
		public NPCObjectiveType NpcObjectiveType { get; private set; }

		public bool CanInterrupt { get; private set; }

		public NPCAvatarInterruptData(bool canInterrupt, NPCObjectiveType npcObjectiveBase)
		{
			NpcObjectiveType = npcObjectiveBase;
			CanInterrupt = canInterrupt;
		}
	}
}
