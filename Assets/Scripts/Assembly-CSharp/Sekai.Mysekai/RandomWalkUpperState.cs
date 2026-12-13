using System;
using CP;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.AI;

namespace Sekai.Mysekai
{
	public class RandomWalkUpperState : NPCUpperStateBase
	{
		private const float RANDOM_WALK_RADIUS = 5f;

		private const int MAX_SAMPLE_ATTEMPTS = 10;

		private bool _isMoving;

		private global::UnityEngine.Vector3 _arrivalPosition;

		public override bool CanInterrupt => true;

		public RandomWalkUpperState(NPCAvatarPresenter presenter, NPCAvatarModel model)
			: base(presenter, model)
		{
		}

		protected override void OnEnter()
		{
			_isMoving = true;
			_arrivalPosition = PickRandomPosition();
			MoveToRandomPositionAsync().Forget();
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
			return new NPCUpperStateResult(NPCUpperStateType.RandomWalk, _arrivalPosition);
		}

		private global::UnityEngine.Vector3 PickRandomPosition()
		{
			global::UnityEngine.Vector3 position = _presenter.Position;
			global::UnityEngine.Vector3 avoidDirection = GetAvoidDirection(position);
			int num = 0;
			while (true)
			{
				float num10;
				float y2;
				float num11;
				if ((uint)num <= 4u)
				{
					float x = global::UnityEngine.Vector3.zero.x;
					float y = global::UnityEngine.Vector3.zero.y;
					float z = global::UnityEngine.Vector3.zero.z;
					if (!((avoidDirection.z - z) * (avoidDirection.z - z) + ((avoidDirection.x - x) * (avoidDirection.x - x) + (0f - y) * (0f - y)) < 9.9999994E-11f))
					{
						global::UnityEngine.Vector3 insideUnitSphere = UnityEngine.Random.insideUnitSphere;
						float num4;
						float num5;
						float num6;
						if ((float)global::System.Math.Sqrt((avoidDirection.z + insideUnitSphere.z * 0.5f) * (avoidDirection.z + insideUnitSphere.z * 0.5f) + ((avoidDirection.x + insideUnitSphere.x * 0.5f) * (avoidDirection.x + insideUnitSphere.x * 0.5f) + 0f)) > 1E-05f)
						{
							float num2 = (avoidDirection.x + insideUnitSphere.x * 0.5f) / (float)global::System.Math.Sqrt((avoidDirection.z + insideUnitSphere.z * 0.5f) * (avoidDirection.z + insideUnitSphere.z * 0.5f) + ((avoidDirection.x + insideUnitSphere.x * 0.5f) * (avoidDirection.x + insideUnitSphere.x * 0.5f) + 0f));
							float num3 = 0f / (float)global::System.Math.Sqrt((avoidDirection.z + insideUnitSphere.z * 0.5f) * (avoidDirection.z + insideUnitSphere.z * 0.5f) + ((avoidDirection.x + insideUnitSphere.x * 0.5f) * (avoidDirection.x + insideUnitSphere.x * 0.5f) + 0f));
							num4 = (avoidDirection.z + insideUnitSphere.z * 0.5f) / (float)global::System.Math.Sqrt((avoidDirection.z + insideUnitSphere.z * 0.5f) * (avoidDirection.z + insideUnitSphere.z * 0.5f) + ((avoidDirection.x + insideUnitSphere.x * 0.5f) * (avoidDirection.x + insideUnitSphere.x * 0.5f) + 0f));
							num5 = num3;
							num6 = num2;
						}
						else
						{
							num6 = global::UnityEngine.Vector3.zero.x;
							num5 = global::UnityEngine.Vector3.zero.y;
							num4 = global::UnityEngine.Vector3.zero.z;
						}
						float num7 = UnityEngine.Random.Range(2.5f, 5f);
						float num8 = num6 * num7;
						float num9 = position.y + num5 * num7;
						num10 = num4 * num7;
						y2 = num9;
						num11 = num8;
						goto IL_0430;
					}
				}
				global::UnityEngine.Vector2 insideUnitCircle = UnityEngine.Random.insideUnitCircle;
				float num12 = insideUnitCircle.x * 5f;
				float num13 = position.y + 0f;
				num10 = insideUnitCircle.y * 5f;
				y2 = num13;
				num11 = num12;
				IL_0430:
				if (global::UnityEngine.AI.NavMesh.SamplePosition(new global::UnityEngine.Vector3
				{
					x = position.x + num11,
					y = y2,
					z = position.z + num10
				}, out var hit, 1f, -1))
				{
					float x2 = global::UnityEngine.Vector3.zero.x;
					float y3 = global::UnityEngine.Vector3.zero.y;
					float z2 = global::UnityEngine.Vector3.zero.z;
					if ((avoidDirection.z - z2) * (avoidDirection.z - z2) + ((avoidDirection.x - x2) * (avoidDirection.x - x2) + (0f - y3) * (0f - y3)) < 9.9999994E-11f)
					{
						position = ((global::UnityEngine.AI.NavMeshHit)hit).position;
						break;
					}
					global::UnityEngine.AI.NavMeshHit navMeshHit = hit;
					global::UnityEngine.Vector3 position2 = navMeshHit.position;
					if (!((float)global::System.Math.Sqrt((position2.z - position.z) * (position2.z - position.z) + ((position2.x - position.x) * (position2.x - position.x) + (position2.y - position.y) * (position2.y - position.y))) < 1f))
					{
						position = navMeshHit.position;
						break;
					}
				}
				if (num + 1 == 10)
				{
					break;
				}
				num++;
			}
			return position;
		}

		private global::UnityEngine.Vector3 GetAvoidDirection(global::UnityEngine.Vector3 currentPosition)
		{
			float num = global::UnityEngine.Vector3.zero.x;
			float num2 = global::UnityEngine.Vector3.zero.z;
			foreach (NPCAvatarPresenter nPC in global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.NPCList)
			{
				if (nPC == _presenter)
				{
					continue;
				}
				global::UnityEngine.Vector3 position = nPC.Position;
				if ((currentPosition.z - position.z) * (currentPosition.z - position.z) + ((currentPosition.x - position.x) * (currentPosition.x - position.x) + (currentPosition.y - position.y) * (currentPosition.y - position.y)) < 2.25f && (currentPosition.z - position.z) * (currentPosition.z - position.z) + ((currentPosition.x - position.x) * (currentPosition.x - position.x) + (currentPosition.y - position.y) * (currentPosition.y - position.y)) > 0.001f)
				{
					float num4;
					float num5;
					if ((float)global::System.Math.Sqrt((currentPosition.z - position.z) * (currentPosition.z - position.z) + ((currentPosition.x - position.x) * (currentPosition.x - position.x) + (currentPosition.y - position.y) * (currentPosition.y - position.y))) > 1E-05f)
					{
						float num3 = (currentPosition.x - position.x) / (float)global::System.Math.Sqrt((currentPosition.z - position.z) * (currentPosition.z - position.z) + ((currentPosition.x - position.x) * (currentPosition.x - position.x) + (currentPosition.y - position.y) * (currentPosition.y - position.y)));
						num4 = (currentPosition.z - position.z) / (float)global::System.Math.Sqrt((currentPosition.z - position.z) * (currentPosition.z - position.z) + ((currentPosition.x - position.x) * (currentPosition.x - position.x) + (currentPosition.y - position.y) * (currentPosition.y - position.y)));
						num5 = num3;
					}
					else
					{
						num5 = global::UnityEngine.Vector3.zero.x;
						num4 = global::UnityEngine.Vector3.zero.z;
					}
					num += num5;
					num2 += num4;
				}
			}
			return new global::UnityEngine.Vector3
			{
				x = num,
				z = num2
			};
		}

		private async global::Cysharp.Threading.Tasks.UniTaskVoid MoveToRandomPositionAsync()
		{
			try
			{
				await MoveToRandomPositionCoreAsync();
			}
			catch (global::System.Exception arg)
			{
				global::CP.LogUtility.LogError($"[HFSM] 移動処理で予期しない例外が発生しました: {arg}");
			}
			finally
			{
				_isMoving = false;
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask MoveToRandomPositionCoreAsync()
		{
			global::UnityEngine.AI.NavMeshAgent agent = _presenter.NavMeshAgent;
			if (!(agent == null) && agent.isActiveAndEnabled)
			{
				float navMeshWaitStartTime = global::UnityEngine.Time.time;
				do
				{
					if (agent.isOnNavMesh)
					{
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
								goto end_IL_0241;
							}
							position = _presenter.Position;
						}
						else
						{
							position = _presenter.Position;
						}
						_arrivalPosition = position;
						break;
					}
					await global::Cysharp.Threading.Tasks.UniTask.Yield();
					if (!_isMoving)
					{
						return;
					}
					continue;
					end_IL_0241:
					break;
				}
				while (!(global::UnityEngine.Time.time - navMeshWaitStartTime > 5f) && !(agent == null) && agent.isActiveAndEnabled);
			}
			_isMoving = false;
		}
	}
}
