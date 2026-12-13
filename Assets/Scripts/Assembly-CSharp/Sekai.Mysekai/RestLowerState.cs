using Cysharp.Threading.Tasks;
using Sekai.Mysekai.Multi;
using Sekai.Mysekai.NPCAloneAction;

namespace Sekai.Mysekai
{
	public class RestLowerState : NPCLowerStateBase
	{
		private const float DEFAULT_REST_DURATION = 5f;

		private readonly float _restDuration;

		private global::Sekai.Mysekai.NPCAloneAction.NPCAloneActionController _aloneActionController;

		public override bool CanInterrupt => true;

		public RestLowerState(NPCAvatarPresenter presenter, NPCAvatarModel model, NPCUpperStateResult arrivalContext, float restDuration = 5f)
			: base(presenter, model, arrivalContext)
		{
			_restDuration = restDuration;
		}

		protected override void OnEnter()
		{
			_presenter.Stop();
			_presenter.ChangeStateTypeOnly(NPCActionStateType.Rest);
			if (global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.IsOwner())
			{
				_aloneActionController = new global::Sekai.Mysekai.NPCAloneAction.NPCAloneActionController();
				NPCAvatarModel model = _model;
				_aloneActionController.Execute(model.CharacterUnitId).Forget();
			}
		}

		protected override void OnUpdate()
		{
			if (_elapsedTime >= _restDuration)
			{
				IsComplete = true;
			}
		}

		protected override void OnExit()
		{
			_aloneActionController?.Dispose(_model.CharacterUnitId);
			_aloneActionController = null;
		}
	}
}
