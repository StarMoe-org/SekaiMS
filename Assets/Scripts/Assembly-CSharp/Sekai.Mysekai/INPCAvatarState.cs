namespace Sekai.Mysekai
{
	public interface INPCAvatarState
	{
		NPCActionStateType CurrentActionStateType { get; }

		bool CanIntercept { get; }

		void Enter();

		void End();
	}
}
