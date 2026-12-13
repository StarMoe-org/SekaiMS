using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CP;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnityEngine;
using UnityEngine.AI;

namespace Sekai.Mysekai
{
	public class MoveToFixtureUpperState : NPCUpperStateBase
	{
		[StructLayout((LayoutKind)3)]
		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private struct _003CMoveToTargetCoreAsync_003Ed__14 : global::System.Runtime.CompilerServices.IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public global::Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public MoveToFixtureUpperState _003C_003E4__this;

			internal global::UnityEngine.AI.NavMeshAgent _003Cagent_003E5__2;

			internal float _003CnavMeshWaitStartTime_003E5__3;

			internal float _003CoriginalStoppingDistance_003E5__4;

			internal global::Cysharp.Threading.Tasks.YieldAwaitable.Awaiter _003C_003Eu__1;

			internal float _003CstallSeconds_003E5__5;

			internal global::UnityEngine.Vector3 _003CstallAnchorPosition_003E5__6;

			public void MoveNext()
			{
				MoveToFixtureUpperState moveToFixtureUpperState;
				int num2;
				try
				{
					int num = _003C_003E1__state;
					moveToFixtureUpperState = _003C_003E4__this;
					global::Cysharp.Threading.Tasks.YieldAwaitable.Awaiter awaiter;
					bool flag;
					if (num == 0)
					{
						awaiter = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						_003C_003E1__state = -1;
						num = -1;
						flag = true;
						goto IL_01a9;
					}
					if ((uint)(num + -1) < 2u)
					{
						flag = (uint)num >> 31 != 0;
						goto IL_0411;
					}
					_003Cagent_003E5__2 = moveToFixtureUpperState._presenter.NavMeshAgent;
					if (!(_003Cagent_003E5__2 == null) && _003Cagent_003E5__2.isActiveAndEnabled)
					{
						_003CnavMeshWaitStartTime_003E5__3 = global::UnityEngine.Time.time;
						flag = (uint)num >> 31 != 0;
						goto IL_0295;
					}
					goto end_IL_0006;
					IL_0d6c:
					moveToFixtureUpperState._isMoving = false;
					moveToFixtureUpperState._moveStatus = AvatarMoveStatus.InValid;
					IL_0e2c:
					global::System.Exception ex;
					if (!flag)
					{
						ex = null;
						num2 = 6;
					}
					else
					{
						ex = null;
						num2 = 6;
						goto IL_0e82;
					}
					IL_0f23:
					if (ex == null)
					{
						goto IL_0fbd;
					}
					throw ex;
					IL_0411:
					global::UnityEngine.Vector3 position4;
					global::UnityEngine.Vector3 position5;
					try
					{
						global::Cysharp.Threading.Tasks.YieldAwaitable.Awaiter awaiter2;
						if (num != 1)
						{
							if (num == 2)
							{
								awaiter2 = _003C_003Eu__1;
								_003C_003Eu__1 = default;
								_003C_003E1__state = -1;
								flag = true;
								goto IL_0a45;
							}
							moveToFixtureUpperState._presenter.StartNavMeshWalk(moveToFixtureUpperState._arrivalPosition);
							goto IL_0536;
						}
						global::Cysharp.Threading.Tasks.YieldAwaitable.Awaiter awaiter3 = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						_003C_003E1__state = -1;
						flag = true;
						goto IL_04f6;
						IL_0a45:
						awaiter2.GetResult();
						if (!moveToFixtureUpperState._isMoving)
						{
							goto IL_0e2c;
						}
						if (!_003Cagent_003E5__2.isActiveAndEnabled)
						{
							goto IL_0d6c;
						}
						goto IL_06c5;
						IL_04f6:
						awaiter3.GetResult();
						if (moveToFixtureUpperState._isMoving)
						{
							goto IL_0536;
						}
						goto IL_0e2c;
						IL_06c5:
						if (!(_003Cagent_003E5__2.remainingDistance > _003Cagent_003E5__2.stoppingDistance))
						{
							goto IL_0af7;
						}
						if (!moveToFixtureUpperState._actionPointPosition.HasValue)
						{
							global::UnityEngine.Vector3 position = moveToFixtureUpperState._presenter.Position;
							global::UnityEngine.Vector3 globalPosition = moveToFixtureUpperState._targetFixture.GlobalPosition;
							if ((float)global::System.Math.Sqrt((position.z - globalPosition.z) * (position.z - globalPosition.z) + ((position.x - globalPosition.x) * (position.x - globalPosition.x) + (position.y - globalPosition.y) * (position.y - globalPosition.y))) <= 0.8f)
							{
								goto IL_0af7;
							}
						}
						global::UnityEngine.Vector3 position2 = moveToFixtureUpperState._presenter.Position;
						float x = _003CstallAnchorPosition_003E5__6.x;
						float y = _003CstallAnchorPosition_003E5__6.y;
						float z = _003CstallAnchorPosition_003E5__6.z;
						if ((float)global::System.Math.Sqrt((position2.z - z) * (position2.z - z) + ((position2.x - x) * (position2.x - x) + (position2.y - y) * (position2.y - y))) > 0.05f)
						{
							_003CstallAnchorPosition_003E5__6 = moveToFixtureUpperState._presenter.Position;
							_003CstallSeconds_003E5__5 = 0f;
						}
						else
						{
							float num3 = _003CstallSeconds_003E5__5;
							float deltaTime = global::UnityEngine.Time.deltaTime;
							_003CstallSeconds_003E5__5 = num3 + deltaTime;
							if (num3 + deltaTime >= 3f)
							{
								goto IL_0af7;
							}
						}
						awaiter2 = global::Cysharp.Threading.Tasks.UniTask.Yield().GetAwaiter();
						if (awaiter2.IsCompleted)
						{
							goto IL_0a45;
						}
						_003C_003E1__state = 2;
						_003C_003Eu__1 = awaiter2;
						flag = false;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
						return;
						IL_0536:
						if (_003Cagent_003E5__2.pathPending)
						{
							awaiter3 = global::Cysharp.Threading.Tasks.UniTask.Yield().GetAwaiter();
							if (awaiter3.IsCompleted)
							{
								goto IL_04f6;
							}
							_003C_003E1__state = 1;
							_003C_003Eu__1 = awaiter3;
							flag = false;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter3, ref this);
							return;
						}
						if (_003Cagent_003E5__2.hasPath && _003Cagent_003E5__2.pathStatus != global::UnityEngine.AI.NavMeshPathStatus.PathInvalid)
						{
							_003CstallSeconds_003E5__5 = 0f;
							_003CstallAnchorPosition_003E5__6 = moveToFixtureUpperState._presenter.Position;
							goto IL_06c5;
						}
						global::UnityEngine.Vector3 position3 = moveToFixtureUpperState._presenter.Position;
						float x2 = moveToFixtureUpperState._arrivalPosition.x;
						float y2 = moveToFixtureUpperState._arrivalPosition.y;
						float z2 = moveToFixtureUpperState._arrivalPosition.z;
						float num4 = _003CoriginalStoppingDistance_003E5__4;
						if (!((float)global::System.Math.Sqrt((position3.z - z2) * (position3.z - z2) + ((position3.x - x2) * (position3.x - x2) + (position3.y - y2) * (position3.y - y2))) <= num4 + 0.3f))
						{
							NPCAvatarPresenter presenter = moveToFixtureUpperState._presenter;
							moveToFixtureUpperState._moveStatus = AvatarMoveStatus.NoneRoute;
							position4 = presenter.Position;
						}
						else
						{
							position4 = moveToFixtureUpperState._presenter.Position;
						}
						goto end_IL_0411;
						IL_0af7:
						if (_003Cagent_003E5__2.isActiveAndEnabled && _003Cagent_003E5__2.isOnNavMesh)
						{
							_003Cagent_003E5__2.ResetPath();
						}
						position5 = moveToFixtureUpperState._presenter.Position;
						goto IL_0d8e;
						end_IL_0411:;
					}
					catch (global::System.Exception ex2)
					{
						ex = ex2;
						if (!flag)
						{
							num2 = 0;
							goto IL_0f23;
						}
						num2 = 0;
						goto IL_0e82;
					}
					moveToFixtureUpperState._arrivalPosition = position4;
					moveToFixtureUpperState._isMoving = false;
					goto IL_0e2c;
					IL_0d8e:
					moveToFixtureUpperState._arrivalPosition = position5;
					moveToFixtureUpperState._isMoving = false;
					_003CstallAnchorPosition_003E5__6 = default;
					if (flag)
					{
						ex = null;
						num2 = 32;
						goto IL_0e82;
					}
					ex = null;
					num2 = 32;
					goto IL_0f23;
					IL_01a9:
					awaiter.GetResult();
					if (!moveToFixtureUpperState._isMoving)
					{
						goto IL_10d2;
					}
					if (!(!(global::UnityEngine.Time.time - _003CnavMeshWaitStartTime_003E5__3 > 5f) && !(_003Cagent_003E5__2 == null) && _003Cagent_003E5__2.isActiveAndEnabled))
					{
						goto end_IL_0006;
					}
					IL_0295:
					if (!_003Cagent_003E5__2.isOnNavMesh)
					{
						awaiter = global::Cysharp.Threading.Tasks.UniTask.Yield().GetAwaiter();
						if (awaiter.IsCompleted)
						{
							goto IL_01a9;
						}
						_003C_003E1__state = 0;
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					if (!moveToFixtureUpperState._isMoving)
					{
						goto IL_10d2;
					}
					_003CoriginalStoppingDistance_003E5__4 = _003Cagent_003E5__2.stoppingDistance;
					if (moveToFixtureUpperState._actionPointPosition.HasValue)
					{
						_003Cagent_003E5__2.stoppingDistance = 0.01f;
					}
					goto IL_0411;
					IL_0e82:
					if (moveToFixtureUpperState._actionPointPosition.HasValue && _003Cagent_003E5__2 != null)
					{
						_003Cagent_003E5__2.stoppingDistance = _003CoriginalStoppingDistance_003E5__4;
					}
					goto IL_0f23;
					end_IL_0006:;
				}
				catch (global::System.Exception exception)
				{
					_003C_003E1__state = -2;
					_003Cagent_003E5__2 = null;
					_003C_003Et__builder.SetException(exception);
					return;
				}
				moveToFixtureUpperState._moveStatus = AvatarMoveStatus.InValid;
				moveToFixtureUpperState._isMoving = false;
				goto IL_10d2;
				IL_0fbd:
				if (!((uint)num2 <= 32u && (((1L << num2) & 1L) | (long)((((ulong)(1L << num2) >> 6) & 1L) << 6) | (long)((((ulong)(1L << num2) >> 32) & 1L) << 32)) != 0L))
				{
					return;
				}
				IL_10d2:
				_003C_003E1__state = -2;
				_003Cagent_003E5__2 = null;
				_003C_003Et__builder.SetResult();
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			public void SetStateMachine(global::System.Runtime.CompilerServices.IAsyncStateMachine stateMachine)
			{
				_003C_003Et__builder.SetStateMachine(stateMachine);
			}
		}

		private bool _isMoving;

		private readonly FixtureController _targetFixture;

		private readonly global::UnityEngine.Vector3? _actionPointPosition;

		private global::UnityEngine.Vector3 _arrivalPosition;

		private AvatarMoveStatus _moveStatus = AvatarMoveStatus.Success;

		private const float ACTION_POINT_ARRIVAL_STOPPING_DISTANCE = 0.01f;

		public override bool CanInterrupt => true;

		public MoveToFixtureUpperState(NPCAvatarPresenter presenter, NPCAvatarModel model, FixtureController targetFixture, global::UnityEngine.Vector3? actionPointPosition = null)
			: base(presenter, model)
		{
			_targetFixture = targetFixture;
			_actionPointPosition = actionPointPosition;
		}

		protected override void OnEnter()
		{
			FixtureController targetFixture = _targetFixture;
			_isMoving = true;
			float z;
			float y2;
			float x2;
			if (targetFixture != null)
			{
				if (!_actionPointPosition.HasValue)
				{
					global::UnityEngine.Vector3 globalPosition = targetFixture.GlobalPosition;
					float x = globalPosition.x;
					float y = globalPosition.y;
					z = globalPosition.z;
					y2 = y;
					x2 = x;
					goto IL_012e;
				}
			}
			else if (!_actionPointPosition.HasValue)
			{
				_moveStatus = AvatarMoveStatus.InValid;
				_isMoving = false;
				return;
			}
			y2 = _actionPointPosition.GetValueOrDefault().y;
			z = _actionPointPosition.GetValueOrDefault().z;
			x2 = _actionPointPosition.GetValueOrDefault().x;
			IL_012e:
			NPCAvatarPresenter presenter = _presenter;
			_arrivalPosition = new global::UnityEngine.Vector3
			{
				x = x2,
				y = y2,
				z = z
			};
			presenter.TargetFixture = _targetFixture;
			MoveToTargetAsync().Forget();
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
			if (_moveStatus != AvatarMoveStatus.Success || _isMoving)
			{
				_presenter.ActionModel?.DissolvePendingRecruitedSubCharacters("メイン移動中断");
			}
			NPCAvatarPresenter presenter = _presenter;
			_isMoving = false;
			presenter.TargetFixture = null;
			_targetFixture?.Unreserve(_presenter);
			global::UnityEngine.AI.NavMeshAgent navMeshAgent = _presenter.NavMeshAgent;
			if (navMeshAgent != null && navMeshAgent.isActiveAndEnabled && navMeshAgent.isOnNavMesh)
			{
				navMeshAgent.ResetPath();
			}
		}

		public override NPCUpperStateResult GetResult()
		{
			return new NPCUpperStateResult(NPCUpperStateType.MoveToFixture, _arrivalPosition, _targetFixture, null, _moveStatus);
		}

		private async global::Cysharp.Threading.Tasks.UniTaskVoid MoveToTargetAsync()
		{
			try
			{
				await MoveToTargetCoreAsync();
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

		[global::System.Runtime.CompilerServices.AsyncStateMachineAttribute(typeof(_003CMoveToTargetCoreAsync_003Ed__14))]
		private global::Cysharp.Threading.Tasks.UniTask MoveToTargetCoreAsync()
		{
			_003CMoveToTargetCoreAsync_003Ed__14 obj = new _003CMoveToTargetCoreAsync_003Ed__14
			{
				_003C_003E1__state = -1,
				_003C_003E4__this = this
			};
			obj.MoveNext();
			return ((global::Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder)obj._003C_003Et__builder).Task;
		}
	}
}
