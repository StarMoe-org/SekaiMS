namespace Sekai.Mysekai
{
	public class NpcBehaviourEditorDebugData
	{
		public NPCAvatarStateMachine StateMachine;

		public NPCAvatarView View;

		public NPCAvatarModel Model;

		public NpcBehaviourEditorDebugData(NPCAvatarStateMachine stateMachine, NPCAvatarView view, NPCAvatarModel model)
		{
			StateMachine = stateMachine;
			View = view;
			Model = model;
		}
	}
}
