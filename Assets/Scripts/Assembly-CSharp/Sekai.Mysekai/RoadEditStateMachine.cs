using System;
using Sekai.FSM;

namespace Sekai.Mysekai
{
	public class RoadEditStateMachine : global::Sekai.FSM.StateMachine<global::Sekai.Mysekai.SubEditType>
	{
		public RoadEditStateMachine(RoadEditState editor)
			: base(global::System.Enum.GetValues(typeof(SubEditType)).Length)
		{
			SetUp(editor);
		}

		private void SetUp(RoadEditState editor)
		{
			Add(SubEditType.Planning, new RoadEditPlanningState(editor));
			Add(SubEditType.Confirm, new RoadEditConfirmState(editor));
			Add(SubEditType.Select, new RoadEditSelectState(editor));
		}

		public IRoadEditState GetCurrentIRoadEditState()
		{
			global::Sekai.FSM.IState state = CurrentState;
			IRoadEditState roadEditState;
			if (state != null)
			{
				roadEditState = state as IRoadEditState;
				if (roadEditState == null)
				{
					throw new global::System.InvalidCastException();
				}
			}
			else
			{
				roadEditState = null;
			}
			return roadEditState;
		}
	}
}
