using UnityEngine;

namespace Sekai.Mysekai
{
	public abstract class NPCLowerStateBase : INPCHFSMState
	{
		protected readonly NPCAvatarPresenter _presenter;

		protected readonly NPCAvatarModel _model;

		protected readonly NPCUpperStateResult _arrivalContext;

		protected float _elapsedTime;

		public float ElapsedTime => _elapsedTime;

		public bool IsComplete { get; protected set; }

		public virtual bool CanInterrupt => true;

		public virtual bool CanBeRecruited => true;

		public virtual bool BlocksPhotoShotCapture => false;

		public virtual bool IsMultiCharacterAction => false;

		protected NPCLowerStateBase(NPCAvatarPresenter presenter, NPCAvatarModel model, NPCUpperStateResult arrivalContext)
		{
			_presenter = presenter;
			_model = model;
			_arrivalContext = arrivalContext;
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

		protected abstract void OnEnter();

		protected abstract void OnUpdate();

		protected abstract void OnExit();

		public virtual void OnPresenterStateChanged(NPCActionStateType stateType)
		{
		}
	}
}
