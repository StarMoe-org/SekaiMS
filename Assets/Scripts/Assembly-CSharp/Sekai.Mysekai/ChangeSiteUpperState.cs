using System;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.Mysekai.Site;
using UnityEngine;
using UnityEngine.AI;

namespace Sekai.Mysekai
{
	public class ChangeSiteUpperState : NPCUpperStateBase
	{
		private static readonly float DOOR_NAVMESH_SAMPLE_DISTANCE = MysekaiConstants.TILE_SCALE;

		private const float DOOR_NAVMESH_SAMPLE_FALLBACK_DISTANCE = 4f;

		private bool _isMoving;

		private global::UnityEngine.Vector3 _arrivalPosition;

		private AvatarMoveStatus _moveStatus = AvatarMoveStatus.Success;

		public override bool CanInterrupt => false;

		public ChangeSiteUpperState(NPCAvatarPresenter presenter, NPCAvatarModel model, global::UnityEngine.Vector3 doorPosition)
			: base(presenter, model)
		{
			_arrivalPosition = doorPosition;
		}

		protected override void OnEnter()
		{
			_isMoving = true;
			MoveToDoorAsync().Forget();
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
			return new NPCUpperStateResult(NPCUpperStateType.ChangeSite, _arrivalPosition, null, null, _moveStatus);
		}

		private async global::Cysharp.Threading.Tasks.UniTaskVoid MoveToDoorAsync()
		{
			try
			{
				await MoveToDoorCoreAsync();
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

		private async global::Cysharp.Threading.Tasks.UniTask MoveToDoorCoreAsync()
		{
			global::UnityEngine.AI.NavMeshAgent agent;
			if (!IsPlayerSiteMismatch())
			{
				agent = _presenter.NavMeshAgent;
				if (!(agent == null) && agent.isActiveAndEnabled)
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
						_moveStatus = AvatarMoveStatus.InValid;
						_isMoving = false;
						return;
					}
					global::UnityEngine.AI.NavMeshHit navMeshHit;
					if (global::UnityEngine.AI.NavMesh.SamplePosition(_arrivalPosition, out var hit, DOOR_NAVMESH_SAMPLE_DISTANCE, -1))
					{
						navMeshHit = hit;
					}
					else
					{
						if (!global::UnityEngine.AI.NavMesh.SamplePosition(_arrivalPosition, out var hit2, 4f, -1))
						{
							goto IL_03aa;
						}
						navMeshHit = hit2;
					}
					_arrivalPosition = navMeshHit.position;
					goto IL_03aa;
				}
			}
			_moveStatus = AvatarMoveStatus.InValid;
			_isMoving = false;
			return;
			IL_03aa:
			if (!_isMoving)
			{
				return;
			}
			_presenter.SetupMoveNavMesh(NPCAvatarMoveSpeedType.Run);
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
			if (!agent.hasPath || agent.pathStatus == global::UnityEngine.AI.NavMeshPathStatus.PathInvalid)
			{
				global::UnityEngine.AI.NavMeshPath navMeshPath = new global::UnityEngine.AI.NavMeshPath();
				if (!global::UnityEngine.AI.NavMesh.CalculatePath(_presenter.Position, _arrivalPosition, -1, navMeshPath) || navMeshPath.corners.Length == 0)
				{
					NPCAvatarPresenter presenter = _presenter;
					_moveStatus = AvatarMoveStatus.NoneRoute;
					position = presenter.Position;
					goto IL_0796;
				}
				agent.SetPath(navMeshPath);
			}
			while (agent.remainingDistance > agent.stoppingDistance)
			{
				await global::Cysharp.Threading.Tasks.UniTask.Yield();
				if (!_isMoving)
				{
					return;
				}
				if (agent.isActiveAndEnabled && !IsPlayerSiteMismatch())
				{
					continue;
				}
				_moveStatus = AvatarMoveStatus.InValid;
				_isMoving = false;
				return;
			}
			position = _presenter.Position;
			IL_0796:
			_arrivalPosition = position;
			_isMoving = false;
			return;
		}

		private bool IsPlayerSiteMismatch()
		{
			global::Sekai.Mysekai.Site.SiteManager instance = global::Sekai.Mysekai.Site.SiteManager.Instance;
			NPCAvatarPresenter presenter = _presenter;
			return instance.CurrentSiteType != presenter.TargetMoveSiteType;
		}
	}
}
