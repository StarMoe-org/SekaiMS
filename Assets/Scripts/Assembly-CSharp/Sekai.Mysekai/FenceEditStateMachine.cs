using System;
using Sekai.FSM;

namespace Sekai.Mysekai
{
	public class FenceEditStateMachine : global::Sekai.FSM.StateMachine<global::Sekai.Mysekai.SubEditType>
	{
		public FenceEditStateMachine(FenceEditState editor)
			: base(global::System.Enum.GetValues(typeof(SubEditType)).Length)
		{
			SetUp(editor);
		}

		private void SetUp(FenceEditState editor)
		{
			Add(SubEditType.Planning, new FenceEditPlanningState(editor));
			Add(SubEditType.Confirm, new FenceEditConfirmState(editor));
			Add(SubEditType.Select, new FenceEditSelectState(editor));
		}

		public IFenceEditState GetCurrentIFenceEditState()
		{
			global::Sekai.FSM.IState state = CurrentState;
			IFenceEditState fenceEditState;
			if (state != null)
			{
				fenceEditState = state as IFenceEditState;
				if (fenceEditState == null)
				{
					throw new global::System.InvalidCastException();
				}
			}
			else
			{
				fenceEditState = null;
			}
			return fenceEditState;
		}
	}
}
