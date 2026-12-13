namespace Sekai.Mysekai
{
	public interface INPCHFSMState
	{
		bool IsComplete { get; }

		bool CanInterrupt { get; }

		void Enter();

		void Update();

		void Exit();
	}
}
