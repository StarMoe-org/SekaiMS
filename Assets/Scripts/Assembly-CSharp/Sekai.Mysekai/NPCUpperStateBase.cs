using UnityEngine;

namespace Sekai.Mysekai
{
	public abstract class NPCUpperStateBase : INPCHFSMState
	{
		protected const float NAVMESH_WAIT_TIMEOUT_SECONDS = 5f;

		protected const float ALREADY_ARRIVED_DISTANCE = 0.3f;

		protected readonly NPCAvatarPresenter _presenter;

		protected readonly NPCAvatarModel _model;

		protected float _elapsedTime;

		public bool IsComplete { get; protected set; }

		public virtual bool CanInterrupt => true;

		public bool CanBeRecruited { get; set; } = true;

		protected NPCUpperStateBase(NPCAvatarPresenter presenter, NPCAvatarModel model)
		{
			_presenter = presenter;
			_model = model;
		}

		public void Enter()
		{
			_elapsedTime = 0f;
			IsComplete = false;
			OnEnter();
		}

		public void Update()
		{
			_elapsedTime += global::UnityEngine.Time.deltaTime;
			OnUpdate();
		}

		public void Exit()
		{
			OnExit();
		}

		public abstract NPCUpperStateResult GetResult();

		protected abstract void OnEnter();

		protected abstract void OnUpdate();

		protected abstract void OnExit();
	}
}
