using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class MainCommunicationLowerState : NPCLowerStateBase, ISomeCharacterCommunicationLowerState
	{
		private enum Phase
		{
			Communicating,
			Done
		}

		private Phase _phase;

		private float _phaseTimer;

		private global::System.Collections.Generic.IReadOnlyList<global::Sekai.Mysekai.NPCAvatarPresenter> _subCharacters;

		private readonly global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> _recruitedSubCharacters = new global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter>();

		public override bool CanInterrupt => true;

		public override bool IsMultiCharacterAction => true;

		public MainCommunicationLowerState(NPCAvatarPresenter presenter, NPCAvatarModel model, NPCUpperStateResult arrivalContext)
			: base(presenter, model, arrivalContext)
		{
		}

		public void SetSubCharacters(global::System.Collections.Generic.IReadOnlyList<global::Sekai.Mysekai.NPCAvatarPresenter> subCharacters)
		{
			_subCharacters = subCharacters;
		}

		protected override void OnEnter()
		{
			global::System.Collections.Generic.IReadOnlyList<global::Sekai.Mysekai.NPCAvatarPresenter> subCharacters = _subCharacters;
			_phase = Phase.Done;
			_phaseTimer = 0f;
			if (subCharacters == null || subCharacters.Count == 0)
			{
				return;
			}
			global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> recruitedSubCharacters = _recruitedSubCharacters;
			int count = recruitedSubCharacters.Count;
			recruitedSubCharacters.Clear();
			foreach (NPCAvatarPresenter subCharacter in _subCharacters)
			{
				NPCHFSMController hFSMController = subCharacter.HFSMController;
				if (hFSMController != null && hFSMController.CanBeRecruited && subCharacter.TryCancelCurrentObjective())
				{
					SubCommunicationLowerState lowerState = new SubCommunicationLowerState(subCharacter, subCharacter.Model, null);
					subCharacter.HFSMController.ForceTransitionToLower(lowerState);
					_recruitedSubCharacters.Add(subCharacter);
				}
			}
			_presenter.ChangeStateTypeOnly(NPCActionStateType.SomeCharacterCommunication);
			_presenter.Stop();
			global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> list = new global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter>(_recruitedSubCharacters);
			list.Add(_presenter);
			global::UnityEngine.Vector3 centerPosition = MysekaiTalkUtility.GetCenterPosition(list);
			foreach (NPCAvatarPresenter item in list)
			{
				item.DoLookAtAsync(centerPosition, MysekaiUtility.GetRotateTime(item, centerPosition)).Forget();
			}
			_presenter.ChangeNpcAvatarSomeCharacterCommunicationStateType(NPCAvatarSomeCharacterCommunicationStateType.InProgress);
			_presenter.PlaySomeCharacterCommunication();
			_phase = Phase.Communicating;
		}

		protected override void OnUpdate()
		{
			Phase phase = _phase;
			switch (phase)
			{
			case Phase.Communicating:
				UpdateCommunicating();
				break;
			case Phase.Done:
				IsComplete = (phase & (Phase)0xFF) != 0;
				break;
			}
		}

		private void UpdateCommunicating()
		{
			float phaseTimer = _phaseTimer;
			float deltaTime = global::UnityEngine.Time.deltaTime;
			_phaseTimer = phaseTimer + deltaTime;
			if (!(phaseTimer + deltaTime < (float)NPCAvatarSomeCharacterCommunicationExecutor.WaitTimeAfterGathering))
			{
				_phase = Phase.Done;
			}
		}

		protected override void OnExit()
		{
			_presenter.ChangeNpcAvatarSomeCharacterCommunicationStateType(NPCAvatarSomeCharacterCommunicationStateType.Done);
			_presenter.EndSomeCharacterCommunication();
			foreach (NPCAvatarPresenter recruitedSubCharacter in _recruitedSubCharacters)
			{
				recruitedSubCharacter.SetLastSomeCharacterCommunicationTime(global::UnityEngine.Time.time);
				bool flag = recruitedSubCharacter.TryCancelCurrentObjective();
			}
			_presenter.SetLastSomeCharacterCommunicationTime(global::UnityEngine.Time.time);
			_presenter.ActionModel?.SetSkipNextRest(skip: true);
		}
	}
}
