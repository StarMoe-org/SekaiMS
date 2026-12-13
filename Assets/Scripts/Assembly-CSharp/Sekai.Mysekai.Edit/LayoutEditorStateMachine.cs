using System;
using Sekai.FSM;

namespace Sekai.Mysekai.Edit
{
	public class LayoutEditorStateMachine : global::Sekai.FSM.StateMachine<global::Sekai.Mysekai.Edit.EditTarget>
	{
		public LayoutEditorStateMachine(global::Sekai.Mysekai.SiteLayoutEditor editor)
			: base(global::System.Enum.GetValues(typeof(EditTarget)).Length)
		{
			SetUp(editor);
		}

		private void SetUp(global::Sekai.Mysekai.SiteLayoutEditor editor)
		{
			Add(EditTarget.Floor, new global::Sekai.Mysekai.FloorEditState(editor));
			Add(EditTarget.Wall, new global::Sekai.Mysekai.WallEditState(editor));
			Add(EditTarget.Fence, new global::Sekai.Mysekai.FenceEditState(editor));
			Add(EditTarget.Road, new global::Sekai.Mysekai.RoadEditState(editor));
			Add(EditTarget.SiteEnvironment, new global::Sekai.Mysekai.SiteEnvironmentEditState(editor));
		}

		public void OnExit()
		{
			CurrentState?.OnExit();
		}
	}
}
