using System;
using CP;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.AI;

namespace Sekai.Mysekai
{
	public class MoveToPlayerUpperState : NPCUpperStateBase
	{
		private bool _isMoving;

		private readonly global::UnityEngine.Transform _playerTransform;

		private global::UnityEngine.Vector3 _arrivalPosition;

		private AvatarMoveStatus _moveStatus = AvatarMoveStatus.Success;

		public override bool CanInterrupt => true;

		public MoveToPlayerUpperState(NPCAvatarPresenter presenter, NPCAvatarModel model, global::UnityEngine.Transform playerTransform)
			: base(presenter, model)
		{
			_playerTransform = playerTransform;
		}

		protected override void OnEnter()
		{
			if (_playerTransform == null)
			{
				NPCAvatarPresenter presenter = _presenter;
				_moveStatus = AvatarMoveStatus.InValid;
				_arrivalPosition = presenter.Position;
				_isMoving = false;
			}
			else
			{
				global::UnityEngine.Transform playerTransform = _playerTransform;
				_isMoving = true;
				_arrivalPosition = playerTransform.position;
				MoveToPlayerAsync().Forget();
			}
		}

		protected override void OnUpdate()
		{
			if (!_isMoving)
			{
				IsComplete = true;
			}
		}

		protected override void OnExit()
		{
			NPCAvatarPresenter presenter = _presenter;
			_isMoving = false;
			global::UnityEngine.AI.NavMeshAgent navMeshAgent = presenter.NavMeshAgent;
			if (navMeshAgent != null && navMeshAgent.isActiveAndEnabled && navMeshAgent.isOnNavMesh)
			{
				navMeshAgent.ResetPath();
			}
		}

		public override NPCUpperStateResult GetResult()
		{
			return new NPCUpperStateResult(NPCUpperStateType.MoveToPlayer, _arrivalPosition, null, null, _moveStatus);
		}

		private async global::Cysharp.Threading.Tasks.UniTaskVoid MoveToPlayerAsync()
		{
			try
			{
				await MoveToPlayerCoreAsync();
			}
			catch (global::System.Exception arg)
			{
				global::CP.LogUtility.LogError($"[HFSM] 移動処理で予期しない例外が発生しました: {arg}");
				_moveStatus = AvatarMoveStatus.InValid;
			}
			finally
			{
				_isMoving = false;
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask MoveToPlayerCoreAsync()
		{
			global::UnityEngine.AI.NavMeshAgent agent = _presenter.NavMeshAgent;
			if (!(agent == null || !agent.isActiveAndEnabled))
			{
				float navMeshWaitStartTime = global::UnityEngine.Time.time;
				while (!agent.isOnNavMesh)
				{
					await global::Cysharp.Threading.Tasks.UniTask.Yield();
					if (!_isMoving)
					{
						return;
					}
					if (!(global::UnityEngine.Time.time - navMeshWaitStartTime > 5f) && !(agent == null) && agent.isActiveAndEnabled)
					{
						continue;
					}
					goto IL_05fa;
				}
				if (!_isMoving)
				{
					return;
				}
				_presenter.SetupMoveNavMesh();
				_presenter.ChangeState(NPCActionStateType.AutoMove);
				agent.SetDestination(_arrivalPosition);
				while (agent.pathPending)
				{
					await global::Cysharp.Threading.Tasks.UniTask.Yield();
					if (_isMoving)
					{
						continue;
					}
					return;
				}
				global::UnityEngine.Vector3 position;
				if (agent.hasPath && agent.pathStatus != global::UnityEngine.AI.NavMeshPathStatus.PathInvalid)
				{
					while (agent.remainingDistance > agent.stoppingDistance)
					{
						await global::Cysharp.Threading.Tasks.UniTask.Yield();
						if (!_isMoving)
						{
							return;
						}
						if (agent.isActiveAndEnabled)
						{
							continue;
						}
						goto IL_05fa;
					}
					position = _presenter.Position;
				}
				else
				{
					NPCAvatarPresenter presenter = _presenter;
					_moveStatus = AvatarMoveStatus.NoneRoute;
					position = presenter.Position;
				}
				_arrivalPosition = position;
				_isMoving = false;
				return;
			}
			IL_05fa:
			_moveStatus = AvatarMoveStatus.InValid;
			_isMoving = false;
			return;
		}
	}
}
