using System;
using CP;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.AI;

namespace Sekai.Mysekai
{
	public class MoveToPositionUpperState : NPCUpperStateBase
	{
		private bool _isMoving;

		private bool _isMoveCompleted;

		private global::UnityEngine.Vector3 _arrivalPosition;

		private AvatarMoveStatus _moveStatus = AvatarMoveStatus.Success;

		private readonly bool _toleratesNoneRoute;

		public override bool CanInterrupt => true;

		public MoveToPositionUpperState(NPCAvatarPresenter presenter, NPCAvatarModel model, global::UnityEngine.Vector3 targetPosition, bool toleratesNoneRoute = false)
			: base(presenter, model)
		{
			_arrivalPosition = targetPosition;
			_toleratesNoneRoute = toleratesNoneRoute;
		}

		protected override void OnEnter()
		{
			_isMoving = true;
			_isMoveCompleted = false;
			MoveToPositionAsync().Forget();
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
			if (!_isMoveCompleted || _moveStatus != AvatarMoveStatus.Success)
			{
				_presenter.ActionModel?.DissolvePendingRecruitedSubCharacters("メイン移動中断");
			}
			NPCAvatarPresenter presenter = _presenter;
			_isMoving = false;
			global::UnityEngine.AI.NavMeshAgent navMeshAgent = presenter.NavMeshAgent;
			if (navMeshAgent != null && navMeshAgent.isActiveAndEnabled && navMeshAgent.isOnNavMesh)
			{
				navMeshAgent.ResetPath();
			}
		}

		private bool IsHandoffToLower()
		{
			if (_isMoveCompleted)
			{
				return _moveStatus == AvatarMoveStatus.Success;
			}
			return false;
		}

		public override NPCUpperStateResult GetResult()
		{
			return new NPCUpperStateResult(NPCUpperStateType.MoveToPosition, _arrivalPosition, null, null, _moveStatus);
		}

		private async global::Cysharp.Threading.Tasks.UniTaskVoid MoveToPositionAsync()
		{
			try
			{
				await MoveToPositionCoreAsync();
			}
			catch (global::System.Exception arg)
			{
				global::CP.LogUtility.LogError($"[HFSM] 移動処理で予期しない例外が発生しました: {arg}");
				_moveStatus = AvatarMoveStatus.InValid;
			}
			finally
			{
				_isMoving = false;
				_isMoveCompleted = true;
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask MoveToPositionCoreAsync()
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
					goto IL_0726;
				}
				if (!_isMoving)
				{
					return;
				}
				_presenter.StartNavMeshWalk(_arrivalPosition);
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
						goto IL_0726;
					}
					position = _presenter.Position;
				}
				else
				{
					global::UnityEngine.Vector3 position2 = _presenter.Position;
					float x = _arrivalPosition.x;
					float y = _arrivalPosition.y;
					float z = _arrivalPosition.z;
					float stoppingDistance = agent.stoppingDistance;
					if (!((float)global::System.Math.Sqrt((position2.z - z) * (position2.z - z) + ((position2.x - x) * (position2.x - x) + (position2.y - y) * (position2.y - y))) <= stoppingDistance + 0.3f))
					{
						if (_toleratesNoneRoute)
						{
							position = _presenter.Position;
						}
						else
						{
							NPCAvatarPresenter presenter = _presenter;
							_moveStatus = AvatarMoveStatus.NoneRoute;
							position = presenter.Position;
						}
					}
					else
					{
						position = _presenter.Position;
					}
				}
				_arrivalPosition = position;
				_isMoving = false;
				return;
			}
			IL_0726:
			_moveStatus = AvatarMoveStatus.InValid;
			_isMoving = false;
			return;
		}
	}
}
