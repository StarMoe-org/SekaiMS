using System;
using System.Collections.Generic;
using System.Threading;

namespace Sekai.Mysekai
{
	public class NPCAvatarStateMachine : global::System.IDisposable
	{
		public NPCActionStateType CurrentStateType => NPCActionStateType.Idle;

		public NPCActionStateType BeforeState => NPCActionStateType.Idle;

		public global::System.Collections.Generic.IReadOnlyDictionary<global::Sekai.Mysekai.NPCActionStateType, global::Sekai.Mysekai.NPCAvatarStateBase> StateBehaviours { get; } = new global::System.Collections.Generic.Dictionary<global::Sekai.Mysekai.NPCActionStateType, global::Sekai.Mysekai.NPCAvatarStateBase>();

		public INPCAvatarState CurrentState => null;

		public void Setup(NPCAvatarPresenter presenter, NPCAvatarModel model, global::System.Threading.CancellationToken ct)
		{
		}

		public void OnUpdate()
		{
		}

		public void ChangeStatus(NPCActionStateType status, global::System.Threading.CancellationToken objectiveCancelToken = default(global::System.Threading.CancellationToken))
		{
		}

		public void ChangeStatusTypeOnly(NPCActionStateType status)
		{
		}

		public void Dispose()
		{
		}
	}
}
