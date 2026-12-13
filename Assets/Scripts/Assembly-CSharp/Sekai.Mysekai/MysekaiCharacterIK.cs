using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using ReSekai.Decompiler;
using Sekai.Extensions;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class MysekaiCharacterIK : global::UnityEngine.MonoBehaviour
	{
		[StructLayout((LayoutKind)3)]
		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private struct _003CSetIKTargetAsync_003Ed__48 : global::System.Runtime.CompilerServices.IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public global::Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

			public MysekaiCharacterIK _003C_003E4__this;

			public global::System.Threading.CancellationToken ct;

			public global::UnityEngine.Transform target;

			internal global::System.Threading.CancellationTokenSource _003ClinkedCts_003E5__2;

			internal global::Cysharp.Threading.Tasks.UniTask.Awaiter _003C_003Eu__1;

			public void MoveNext()
			{
				int num4;
				bool result;
				try
				{
					int num = _003C_003E1__state;
					MysekaiCharacterIK CS_0024_003C_003E8__locals15 = _003C_003E4__this;
					int num2;
					global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter2 = default;
					bool flag = default;
					int num3 = default;
					global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter3 = default;
					bool flag2 = default;
					if ((uint)num >= 2u)
					{
						CS_0024_003C_003E8__locals15._isMovingAsync = true;
						global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose(ref CS_0024_003C_003E8__locals15._cancellationTokenSource);
						global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeCreate(ref CS_0024_003C_003E8__locals15._cancellationTokenSource);
						_003ClinkedCts_003E5__2 = global::System.Threading.CancellationTokenSource.CreateLinkedTokenSource(ct, CS_0024_003C_003E8__locals15._cancellationTokenSource.Token);
						CS_0024_003C_003E8__locals15.Target = target;
						num2 = 0;
					}
					else
					{
						global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						_003C_003E1__state = -1;
						if (num != 0)
						{
							awaiter2 = awaiter;
							flag = true;
							num3 = 2;
							num2 = 1;
						}
						else
						{
							awaiter3 = awaiter;
							flag2 = true;
							num3 = 3;
							num2 = 1;
						}
					}
					bool flag3 = default;
					bool flag4 = default;
					global::System.Exception ex5;
					try
					{
						global::System.Threading.CancellationTokenSource cancellationTokenSource = default;
						switch (num2)
						{
						default:
							flag3 = (uint)num >> 31 != 0;
							cancellationTokenSource = _003ClinkedCts_003E5__2;
							num3 = ((cancellationTokenSource != null) ? 1 : 0);
							break;
						case 1:
							break;
						}
						global::System.Exception ex3;
						try
						{
							switch (num3)
							{
							case 1:
							{
								flag4 = (uint)num >> 31 != 0;
								global::System.Threading.CancellationToken token = cancellationTokenSource.Token;
								flag4 = (uint)num >> 31 != 0;
								global::Cysharp.Threading.Tasks.UniTask task = global::Cysharp.Threading.Tasks.UniTask.Yield(token);
								flag4 = (uint)num >> 31 != 0;
								if (task.Status != global::Cysharp.Threading.Tasks.UniTaskStatus.Pending)
								{
									global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter4 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task);
									flag2 = (uint)num >> 31 != 0;
									awaiter3 = awaiter4;
									goto case 3;
								}
								_003C_003E1__state = 0;
								_003C_003Eu__1 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task);
								flag4 = false;
								global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter5 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task);
								flag4 = false;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter5, ref this);
								return;
							}
							default:
								flag4 = (uint)num >> 31 != 0;
								throw new global::System.NullReferenceException();
							case 3:
							{
								flag4 = flag2;
								awaiter3.GetResult();
								flag4 = flag2;
								global::System.Func<bool> predicate = () =>
								{
									float x = CS_0024_003C_003E8__locals15._currentLookAtPosition.x;
									float y = CS_0024_003C_003E8__locals15._currentLookAtPosition.y;
									float z = CS_0024_003C_003E8__locals15._currentLookAtPosition.z;
									float x2 = CS_0024_003C_003E8__locals15._lastLookAtPosition.x;
									float y2 = CS_0024_003C_003E8__locals15._lastLookAtPosition.y;
									float z2 = CS_0024_003C_003E8__locals15._lastLookAtPosition.z;
									return (double)(float)global::System.Math.Sqrt((z - z2) * (z - z2) + ((x - x2) * (x - x2) + (y - y2) * (y - y2))) <= 0.2;
								};
								flag4 = flag2;
								global::System.Threading.CancellationTokenSource cancellationTokenSource2 = _003ClinkedCts_003E5__2;
								if (cancellationTokenSource2 != null)
								{
									flag4 = flag2;
									global::System.Threading.CancellationToken token2 = cancellationTokenSource2.Token;
									flag4 = flag2;
									global::Cysharp.Threading.Tasks.UniTask task2 = global::Cysharp.Threading.Tasks.UniTask.WaitUntil(predicate, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, token2);
									flag4 = flag2;
									global::System.TimeSpan timeout = global::System.TimeSpan.FromSeconds(0.30000001192092896);
									flag4 = flag2;
									global::Cysharp.Threading.Tasks.UniTask task3 = task2.Timeout(timeout);
									flag4 = flag2;
									flag4 = flag2;
									if (task3.Status != global::Cysharp.Threading.Tasks.UniTaskStatus.Pending)
									{
										global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter6 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task3);
										flag = flag2;
										awaiter2 = awaiter6;
										break;
									}
									_003C_003E1__state = 1;
									_003C_003Eu__1 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task3);
									flag4 = false;
									global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter7 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task3);
									flag4 = false;
									_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter7, ref this);
									return;
								}
								flag4 = flag2;
								throw new global::System.NullReferenceException();
							}
							case 2:
								break;
							}
							flag4 = flag;
							awaiter2.GetResult();
						}
						catch (global::System.Exception ex)
						{
							try
							{
								bool flag5 = ex is global::System.OperationCanceledException;
								if (!flag5 && !(ex is global::System.TimeoutException))
								{
									throw ex;
								}
								if (flag5)
								{
									CS_0024_003C_003E8__locals15.LookForward();
								}
								else
								{
									CS_0024_003C_003E8__locals15.LookForward();
								}
							}
							catch (global::System.Exception ex2)
							{
								ex3 = ex2;
								num4 = 0;
								goto IL_0685;
							}
							ex3 = null;
							num4 = 12;
							IL_0685:
							if (flag4)
							{
								goto IL_0713;
							}
							goto IL_074e;
						}
						if (flag)
						{
							ex3 = null;
							flag4 = flag;
							num4 = 13;
						}
						else
						{
							ex3 = null;
							num4 = 13;
							flag4 = flag;
							goto IL_074e;
						}
						IL_0713:
						if (CS_0024_003C_003E8__locals15 is not null)
						{
							CS_0024_003C_003E8__locals15._isMovingAsync = false;
						}
						else
						{
							flag3 = flag4;
							throw new global::System.NullReferenceException();
						}
						IL_074e:
						if (ex3 != null)
						{
							flag3 = flag4;
							throw ex3;
						}
					}
					catch (global::System.Exception ex4)
					{
						ex5 = ex4;
						if (!flag3)
						{
							num4 = 0;
							result = false;
							goto IL_0988;
						}
						num4 = 0;
						result = false;
						goto IL_094b;
					}
					if (num4 != 13)
					{
						if (flag4)
						{
							ex5 = null;
							result = false;
							goto IL_094b;
						}
						ex5 = null;
						result = false;
					}
					else
					{
						if (flag4)
						{
							ex5 = null;
							num4 = 12;
							result = true;
							goto IL_094b;
						}
						ex5 = null;
						num4 = 12;
						result = true;
					}
					IL_0988:
					if (ex5 != null)
					{
						throw ex5;
					}
					goto end_IL_0006;
					IL_094b:
					((global::System.IDisposable)_003ClinkedCts_003E5__2)?.Dispose();
					goto IL_0988;
					end_IL_0006:;
				}
				catch (global::System.Exception exception)
				{
					_003C_003E1__state = -2;
					_003ClinkedCts_003E5__2 = null;
					_003C_003Et__builder.SetException(exception);
					return;
				}
				if (num4 == 12)
				{
					_003C_003E1__state = -2;
					_003ClinkedCts_003E5__2 = null;
					_003C_003Et__builder.SetResult(result);
				}
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			public void SetStateMachine(global::System.Runtime.CompilerServices.IAsyncStateMachine stateMachine)
			{
				_003C_003Et__builder.SetStateMachine(stateMachine);
			}
		}

		private int _characterUnitID;

		private global::UnityEngine.Animator _animator;

		private const float OFFSET = 1f;

		private global::UnityEngine.Transform _headTransform;

		private float _weight = 0.78f;

		private float _bodyWeight;

		private float _headWeight = 0.9f;

		private float _eyeWeight;

		private float _clampWeight = 0.78f;

		private float _maxXAngle = 45f;

		private float _minXAngle = -45f;

		private float _maxYAngle = 60.5f;

		private float _minYAngle = -30f;

		private float _maxZAngle = 0.6f;

		private float _minZAngle = 0.5f;

		private const float HEAD_OFFSET = 0.2f;

		private const float STACK_DISTANCE = 0.1f;

		private const int MAX_QUEUE_COUNT = 10;

		private global::UnityEngine.Vector3 _startPos;

		private global::UnityEngine.Vector3 _lookAtPos;

		private global::UnityEngine.Vector3 _currentTargetPos;

		private global::UnityEngine.Vector3 _currentPos;

		private bool _isEnabledIK;

		private readonly float _weightTransitionSpeed = 1f;

		public static float IKSpeed = 1.3f;

		private global::UnityEngine.Vector3 _currentLookAtPosition;

		private float _currentLookAtBackToDefaultTime;

		private global::UnityEngine.Vector3 _nextQueuePosition;

		private bool _isSettingLookAtPosition;

		private readonly global::System.Collections.Generic.Queue<global::UnityEngine.Vector3> _targetPositions = new global::System.Collections.Generic.Queue<global::UnityEngine.Vector3>();

		private bool _isInitialized;

		private global::UnityEngine.Vector3 _lastLookAtPosition;

		private bool _isMovingAsync;

		private global::System.Threading.CancellationTokenSource _cancellationTokenSource;

		private global::UnityEngine.Transform _modelHipTransform;

		private const float LOOK_AT_TIMEOUT_SECOND = 0.3f;

		public global::UnityEngine.Transform Target { get; private set; }

		public bool IsEnabledIK => _isEnabledIK;

		public bool IsMovingAsync => _isMovingAsync;

		private void Start()
		{
			_animator = GetComponent<global::UnityEngine.Animator>();
			_cancellationTokenSource = new global::System.Threading.CancellationTokenSource();
			_headTransform = _animator.GetBoneTransform(global::UnityEngine.HumanBodyBones.Head);
			NPCAvatarView component = GetComponent<NPCAvatarView>();
			if (component == null)
			{
				global::CP.LogUtility.LogError("NPCAvatarViewが見つかりませんでした。");
				return;
			}
			_modelHipTransform = component.HipObject.transform;
			_startPos = GetStartPos();
			_currentTargetPos = _startPos;
			global::CP.SystemUtility.DelayCall(global::CP.SingletonMonoBehaviour<global::CP.SingletonManager>.Instance, () =>
			{
				_isInitialized = true;
			}, 0.1f);
		}

		public void SetCharacterUnitID(int characterUnitID)
		{
			_characterUnitID = characterUnitID;
		}

		private global::UnityEngine.Vector3 GetStartPos()
		{
			global::UnityEngine.Vector3 position = _modelHipTransform.position;
			global::UnityEngine.Vector3 forward = _modelHipTransform.forward;
			global::UnityEngine.Vector3 position2 = _headTransform.position;
			return new global::UnityEngine.Vector3
			{
				x = position.x + forward.x,
				y = position2.y + 0.2f,
				z = position.z + forward.z
			};
		}

		public void SetIKTarget(global::UnityEngine.Transform target)
		{
			global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeCreate(ref _cancellationTokenSource);
			Target = target;
		}

		[global::System.Runtime.CompilerServices.AsyncStateMachineAttribute(typeof(_003CSetIKTargetAsync_003Ed__48))]
		public global::Cysharp.Threading.Tasks.UniTask<bool> SetIKTargetAsync(global::UnityEngine.Transform target, global::System.Threading.CancellationToken ct)
		{
			_003CSetIKTargetAsync_003Ed__48 obj = new _003CSetIKTargetAsync_003Ed__48
			{
				_003C_003E1__state = -1,
				_003C_003E4__this = this,
				ct = ct,
				target = target
			};
			obj.MoveNext();
			return ((global::Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder<bool>)obj._003C_003Et__builder).Task;
		}

		public void EnableIK()
		{
			_isEnabledIK = true;
		}

		public void DisableIK()
		{
			Target = null;
			_isEnabledIK = false;
		}

		private void OnAnimatorIK(int layerIndex)
		{
			if (_animator == null)
			{
				return;
			}
			if (_isInitialized)
			{
				_animator.SetLookAtPosition(_currentTargetPos);
				_isInitialized = false;
			}
			MysekaiUtility.DrawRay(_lastLookAtPosition, global::UnityEngine.Vector3.up, new global::UnityEngine.Color
			{
				r = 1f,
				a = 1f
			}, 0.1f);
			float currentLookAtBackToDefaultTime = _currentLookAtBackToDefaultTime;
			bool isEnabledIK = _isEnabledIK;
			float currentLookAtBackToDefaultTime2;
			if (!(currentLookAtBackToDefaultTime < 0f))
			{
				float num = 1f;
				float num2 = currentLookAtBackToDefaultTime;
				uint num3 = (uint)global::System.BitConverter.SingleToInt32Bits(num2);
				uint num4 = (uint)global::System.BitConverter.SingleToInt32Bits(num);
				currentLookAtBackToDefaultTime2 = ((num2 == num) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | num4)) : (((num3 & 0x7FFFFFFF) > 2139095040 && (num3 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040 && (num4 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : ((!(num2 < num)) ? num : num2))))));
			}
			else
			{
				currentLookAtBackToDefaultTime2 = 0f;
			}
			_currentLookAtBackToDefaultTime = currentLookAtBackToDefaultTime2;
			float num10;
			if (!isEnabledIK)
			{
				float num9;
				if (!(currentLookAtBackToDefaultTime < 0f))
				{
					float num5 = 1f;
					float num6 = currentLookAtBackToDefaultTime;
					uint num7 = (uint)global::System.BitConverter.SingleToInt32Bits(num6);
					uint num8 = (uint)global::System.BitConverter.SingleToInt32Bits(num5);
					num9 = ((num6 == num5) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | num8)) : (((num7 & 0x7FFFFFFF) > 2139095040 && (num7 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : (((num8 & 0x7FFFFFFF) > 2139095040 && (num8 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : (((num7 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : (((num8 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : ((!(num6 < num5)) ? num5 : num6))))));
				}
				else
				{
					num9 = 0f;
				}
				num10 = num9;
			}
			else
			{
				bool flag = Target == null;
				num10 = _currentLookAtBackToDefaultTime;
				if (!flag)
				{
					float weightTransitionSpeed = _weightTransitionSpeed;
					float deltaTime = global::UnityEngine.Time.deltaTime;
					global::UnityEngine.Animator animator = _animator;
					float currentLookAtBackToDefaultTime3;
					if (!(num10 + weightTransitionSpeed * deltaTime < 0f))
					{
						float num11 = num10 + weightTransitionSpeed * deltaTime;
						float num12 = 1f;
						float num13 = num11;
						uint num14 = (uint)global::System.BitConverter.SingleToInt32Bits(num13);
						uint num15 = (uint)global::System.BitConverter.SingleToInt32Bits(num12);
						currentLookAtBackToDefaultTime3 = ((num13 == num12) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | num15)) : (((num14 & 0x7FFFFFFF) > 2139095040 && (num14 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | 0x400000)) : (((num15 & 0x7FFFFFFF) > 2139095040 && (num15 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | 0x400000)) : (((num14 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | 0x400000)) : (((num15 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | 0x400000)) : ((!(num13 < num12)) ? num12 : num13))))));
					}
					else
					{
						currentLookAtBackToDefaultTime3 = 0f;
					}
					_currentLookAtBackToDefaultTime = currentLookAtBackToDefaultTime3;
					float bodyWeight = _bodyWeight;
					float headWeight = _headWeight;
					float eyeWeight = _eyeWeight;
					float clampWeight = _clampWeight;
					float weight = _weight;
					float num21;
					if (!(num10 + weightTransitionSpeed * deltaTime < 0f))
					{
						float num16 = num10 + weightTransitionSpeed * deltaTime;
						float num17 = 1f;
						float num18 = num16;
						uint num19 = (uint)global::System.BitConverter.SingleToInt32Bits(num18);
						uint num20 = (uint)global::System.BitConverter.SingleToInt32Bits(num17);
						num21 = ((num18 == num17) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | num20)) : (((num19 & 0x7FFFFFFF) > 2139095040 && (num19 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | 0x400000)) : (((num20 & 0x7FFFFFFF) > 2139095040 && (num20 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num20 | 0x400000)) : (((num19 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | 0x400000)) : (((num20 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num20 | 0x400000)) : ((!(num18 < num17)) ? num17 : num18))))));
					}
					else
					{
						num21 = 0f;
					}
					float num28;
					if (!(num21 < 0f))
					{
						float num27;
						if (!(num10 + weightTransitionSpeed * deltaTime < 0f))
						{
							float num22 = num10 + weightTransitionSpeed * deltaTime;
							float num23 = 1f;
							float num24 = num22;
							uint num25 = (uint)global::System.BitConverter.SingleToInt32Bits(num24);
							uint num26 = (uint)global::System.BitConverter.SingleToInt32Bits(num23);
							num27 = ((num24 == num23) ? global::System.BitConverter.Int32BitsToSingle((int)(num25 | num26)) : (((num25 & 0x7FFFFFFF) > 2139095040 && (num25 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num25 | 0x400000)) : (((num26 & 0x7FFFFFFF) > 2139095040 && (num26 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num26 | 0x400000)) : (((num25 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num25 | 0x400000)) : (((num26 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num26 | 0x400000)) : ((!(num24 < num23)) ? num23 : num24))))));
						}
						else
						{
							num27 = 0f;
						}
						num28 = num27 + -1f;
					}
					else
					{
						num28 = -1f;
					}
					float num34;
					if (!(num10 + weightTransitionSpeed * deltaTime < 0f))
					{
						float num29 = num10 + weightTransitionSpeed * deltaTime;
						float num30 = 1f;
						float num31 = num29;
						uint num32 = (uint)global::System.BitConverter.SingleToInt32Bits(num31);
						uint num33 = (uint)global::System.BitConverter.SingleToInt32Bits(num30);
						num34 = ((num31 == num30) ? global::System.BitConverter.Int32BitsToSingle((int)(num32 | num33)) : (((num32 & 0x7FFFFFFF) > 2139095040 && (num32 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num32 | 0x400000)) : (((num33 & 0x7FFFFFFF) > 2139095040 && (num33 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num33 | 0x400000)) : (((num32 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num32 | 0x400000)) : (((num33 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num33 | 0x400000)) : ((!(num31 < num30)) ? num30 : num31))))));
					}
					else
					{
						num34 = 0f;
					}
					float num41;
					if (!(num34 < 0f))
					{
						float num40;
						if (!(num10 + weightTransitionSpeed * deltaTime < 0f))
						{
							float num35 = num10 + weightTransitionSpeed * deltaTime;
							float num36 = 1f;
							float num37 = num35;
							uint num38 = (uint)global::System.BitConverter.SingleToInt32Bits(num37);
							uint num39 = (uint)global::System.BitConverter.SingleToInt32Bits(num36);
							num40 = ((num37 == num36) ? global::System.BitConverter.Int32BitsToSingle((int)(num38 | num39)) : (((num38 & 0x7FFFFFFF) > 2139095040 && (num38 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num38 | 0x400000)) : (((num39 & 0x7FFFFFFF) > 2139095040 && (num39 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num39 | 0x400000)) : (((num38 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num38 | 0x400000)) : (((num39 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num39 | 0x400000)) : ((!(num37 < num36)) ? num36 : num37))))));
						}
						else
						{
							num40 = 0f;
						}
						num41 = num40 + -1f;
					}
					else
					{
						num41 = -1f;
					}
					float num47;
					if (!(num10 + weightTransitionSpeed * deltaTime < 0f))
					{
						float num42 = num10 + weightTransitionSpeed * deltaTime;
						float num43 = 1f;
						float num44 = num42;
						uint num45 = (uint)global::System.BitConverter.SingleToInt32Bits(num44);
						uint num46 = (uint)global::System.BitConverter.SingleToInt32Bits(num43);
						num47 = ((num44 == num43) ? global::System.BitConverter.Int32BitsToSingle((int)(num45 | num46)) : (((num45 & 0x7FFFFFFF) > 2139095040 && (num45 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num45 | 0x400000)) : (((num46 & 0x7FFFFFFF) > 2139095040 && (num46 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num46 | 0x400000)) : (((num45 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num45 | 0x400000)) : (((num46 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num46 | 0x400000)) : ((!(num44 < num43)) ? num43 : num44))))));
					}
					else
					{
						num47 = 0f;
					}
					float num54;
					if (!(num47 < 0f))
					{
						float num53;
						if (!(num10 + weightTransitionSpeed * deltaTime < 0f))
						{
							float num48 = num10 + weightTransitionSpeed * deltaTime;
							float num49 = 1f;
							float num50 = num48;
							uint num51 = (uint)global::System.BitConverter.SingleToInt32Bits(num50);
							uint num52 = (uint)global::System.BitConverter.SingleToInt32Bits(num49);
							num53 = ((num50 == num49) ? global::System.BitConverter.Int32BitsToSingle((int)(num51 | num52)) : (((num51 & 0x7FFFFFFF) > 2139095040 && (num51 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num51 | 0x400000)) : (((num52 & 0x7FFFFFFF) > 2139095040 && (num52 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num52 | 0x400000)) : (((num51 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num51 | 0x400000)) : (((num52 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num52 | 0x400000)) : ((!(num50 < num49)) ? num49 : num50))))));
						}
						else
						{
							num53 = 0f;
						}
						num54 = num53 + -1f;
					}
					else
					{
						num54 = -1f;
					}
					animator.SetLookAtWeight(weight, bodyWeight, (num28 * (num41 * num54) + 1f) * headWeight, eyeWeight, clampWeight);
					_isSettingLookAtPosition = false;
					TargetAnimatorIK();
					ClampBoneAngle();
					return;
				}
			}
			float weightTransitionSpeed2 = _weightTransitionSpeed;
			float deltaTime2 = global::UnityEngine.Time.deltaTime;
			global::UnityEngine.Animator animator2 = _animator;
			float currentLookAtBackToDefaultTime4;
			if (!(num10 - weightTransitionSpeed2 * deltaTime2 < 0f))
			{
				float num55 = num10 - weightTransitionSpeed2 * deltaTime2;
				float num56 = 1f;
				float num57 = num55;
				uint num58 = (uint)global::System.BitConverter.SingleToInt32Bits(num57);
				uint num59 = (uint)global::System.BitConverter.SingleToInt32Bits(num56);
				currentLookAtBackToDefaultTime4 = ((num57 == num56) ? global::System.BitConverter.Int32BitsToSingle((int)(num58 | num59)) : (((num58 & 0x7FFFFFFF) > 2139095040 && (num58 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num58 | 0x400000)) : (((num59 & 0x7FFFFFFF) > 2139095040 && (num59 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num59 | 0x400000)) : (((num58 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num58 | 0x400000)) : (((num59 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num59 | 0x400000)) : ((!(num57 < num56)) ? num56 : num57))))));
			}
			else
			{
				currentLookAtBackToDefaultTime4 = 0f;
			}
			_currentLookAtBackToDefaultTime = currentLookAtBackToDefaultTime4;
			float bodyWeight2 = _bodyWeight;
			float headWeight2 = _headWeight;
			float eyeWeight2 = _eyeWeight;
			float clampWeight2 = _clampWeight;
			float weight2 = _weight;
			float num65;
			if (!(num10 - weightTransitionSpeed2 * deltaTime2 < 0f))
			{
				float num60 = num10 - weightTransitionSpeed2 * deltaTime2;
				float num61 = 1f;
				float num62 = num60;
				uint num63 = (uint)global::System.BitConverter.SingleToInt32Bits(num62);
				uint num64 = (uint)global::System.BitConverter.SingleToInt32Bits(num61);
				num65 = ((num62 == num61) ? global::System.BitConverter.Int32BitsToSingle((int)(num63 | num64)) : (((num63 & 0x7FFFFFFF) > 2139095040 && (num63 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num63 | 0x400000)) : (((num64 & 0x7FFFFFFF) > 2139095040 && (num64 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num64 | 0x400000)) : (((num63 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num63 | 0x400000)) : (((num64 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num64 | 0x400000)) : ((!(num62 < num61)) ? num61 : num62))))));
			}
			else
			{
				num65 = 0f;
			}
			float num72;
			if (!(num65 < 0f))
			{
				float num71;
				if (!(num10 - weightTransitionSpeed2 * deltaTime2 < 0f))
				{
					float num66 = num10 - weightTransitionSpeed2 * deltaTime2;
					float num67 = 1f;
					float num68 = num66;
					uint num69 = (uint)global::System.BitConverter.SingleToInt32Bits(num68);
					uint num70 = (uint)global::System.BitConverter.SingleToInt32Bits(num67);
					num71 = ((num68 == num67) ? global::System.BitConverter.Int32BitsToSingle((int)(num69 | num70)) : (((num69 & 0x7FFFFFFF) > 2139095040 && (num69 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num69 | 0x400000)) : (((num70 & 0x7FFFFFFF) > 2139095040 && (num70 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num70 | 0x400000)) : (((num69 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num69 | 0x400000)) : (((num70 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num70 | 0x400000)) : ((!(num68 < num67)) ? num67 : num68))))));
				}
				else
				{
					num71 = 0f;
				}
				num72 = num71 + -1f;
			}
			else
			{
				num72 = -1f;
			}
			float num78;
			if (!(num10 - weightTransitionSpeed2 * deltaTime2 < 0f))
			{
				float num73 = num10 - weightTransitionSpeed2 * deltaTime2;
				float num74 = 1f;
				float num75 = num73;
				uint num76 = (uint)global::System.BitConverter.SingleToInt32Bits(num75);
				uint num77 = (uint)global::System.BitConverter.SingleToInt32Bits(num74);
				num78 = ((num75 == num74) ? global::System.BitConverter.Int32BitsToSingle((int)(num76 | num77)) : (((num76 & 0x7FFFFFFF) > 2139095040 && (num76 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num76 | 0x400000)) : (((num77 & 0x7FFFFFFF) > 2139095040 && (num77 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num77 | 0x400000)) : (((num76 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num76 | 0x400000)) : (((num77 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num77 | 0x400000)) : ((!(num75 < num74)) ? num74 : num75))))));
			}
			else
			{
				num78 = 0f;
			}
			float num85;
			if (!(num78 < 0f))
			{
				float num84;
				if (!(num10 - weightTransitionSpeed2 * deltaTime2 < 0f))
				{
					float num79 = num10 - weightTransitionSpeed2 * deltaTime2;
					float num80 = 1f;
					float num81 = num79;
					uint num82 = (uint)global::System.BitConverter.SingleToInt32Bits(num81);
					uint num83 = (uint)global::System.BitConverter.SingleToInt32Bits(num80);
					num84 = ((num81 == num80) ? global::System.BitConverter.Int32BitsToSingle((int)(num82 | num83)) : (((num82 & 0x7FFFFFFF) > 2139095040 && (num82 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num82 | 0x400000)) : (((num83 & 0x7FFFFFFF) > 2139095040 && (num83 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num83 | 0x400000)) : (((num82 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num82 | 0x400000)) : (((num83 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num83 | 0x400000)) : ((!(num81 < num80)) ? num80 : num81))))));
				}
				else
				{
					num84 = 0f;
				}
				num85 = num84 + -1f;
			}
			else
			{
				num85 = -1f;
			}
			float num91;
			if (!(num10 - weightTransitionSpeed2 * deltaTime2 < 0f))
			{
				float num86 = num10 - weightTransitionSpeed2 * deltaTime2;
				float num87 = 1f;
				float num88 = num86;
				uint num89 = (uint)global::System.BitConverter.SingleToInt32Bits(num88);
				uint num90 = (uint)global::System.BitConverter.SingleToInt32Bits(num87);
				num91 = ((num88 == num87) ? global::System.BitConverter.Int32BitsToSingle((int)(num89 | num90)) : (((num89 & 0x7FFFFFFF) > 2139095040 && (num89 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num89 | 0x400000)) : (((num90 & 0x7FFFFFFF) > 2139095040 && (num90 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num90 | 0x400000)) : (((num89 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num89 | 0x400000)) : (((num90 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num90 | 0x400000)) : ((!(num88 < num87)) ? num87 : num88))))));
			}
			else
			{
				num91 = 0f;
			}
			float num98;
			if (!(num91 < 0f))
			{
				float num97;
				if (!(num10 - weightTransitionSpeed2 * deltaTime2 < 0f))
				{
					float num92 = num10 - weightTransitionSpeed2 * deltaTime2;
					float num93 = 1f;
					float num94 = num92;
					uint num95 = (uint)global::System.BitConverter.SingleToInt32Bits(num94);
					uint num96 = (uint)global::System.BitConverter.SingleToInt32Bits(num93);
					num97 = ((num94 == num93) ? global::System.BitConverter.Int32BitsToSingle((int)(num95 | num96)) : (((num95 & 0x7FFFFFFF) > 2139095040 && (num95 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num95 | 0x400000)) : (((num96 & 0x7FFFFFFF) > 2139095040 && (num96 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num96 | 0x400000)) : (((num95 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num95 | 0x400000)) : (((num96 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num96 | 0x400000)) : ((!(num94 < num93)) ? num93 : num94))))));
				}
				else
				{
					num97 = 0f;
				}
				num98 = num97 + -1f;
			}
			else
			{
				num98 = -1f;
			}
			animator2.SetLookAtWeight(weight2, bodyWeight2, (num72 * (num85 * num98) + 1f) * headWeight2, eyeWeight2, clampWeight2);
			LookForward();
		}

		private float EaseOutCubic(float t)
		{
			float num4;
			if (!(t < 0f))
			{
				float num = 1f;
				uint num2 = (uint)global::System.BitConverter.SingleToInt32Bits(t);
				uint num3 = (uint)global::System.BitConverter.SingleToInt32Bits(num);
				num4 = ((t == num) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | num3)) : (((num2 & 0x7FFFFFFF) > 2139095040 && (num2 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040 && (num3 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : (((num2 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : ((!(t < num)) ? num : t)))))) + -1f;
			}
			else
			{
				num4 = -1f;
			}
			float num8;
			if (!(t < 0f))
			{
				float num5 = 1f;
				uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(t);
				uint num7 = (uint)global::System.BitConverter.SingleToInt32Bits(num5);
				num8 = ((t == num5) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | num7)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num7 & 0x7FFFFFFF) > 2139095040 && (num7 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num7 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : ((!(t < num5)) ? num5 : t)))))) + -1f;
			}
			else
			{
				num8 = -1f;
			}
			float num12;
			if (!(t < 0f))
			{
				float num9 = 1f;
				uint num10 = (uint)global::System.BitConverter.SingleToInt32Bits(t);
				uint num11 = (uint)global::System.BitConverter.SingleToInt32Bits(num9);
				num12 = ((t == num9) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | num11)) : (((num10 & 0x7FFFFFFF) > 2139095040 && (num10 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040 && (num11 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : ((!(t < num9)) ? num9 : t)))))) + -1f;
			}
			else
			{
				num12 = -1f;
			}
			return num4 * (num8 * num12) + 1f;
		}

		private void ClampBoneAngle()
		{
			global::UnityEngine.Vector3 localEulerAngles = _animator.GetBoneTransform(global::UnityEngine.HumanBodyBones.Head).localEulerAngles;
			float maxXAngle = _maxXAngle;
			float maxYAngle = _maxYAngle;
			global::UnityEngine.Animator animator = _animator;
			float minXAngle = _minXAngle;
			float minYAngle = _minYAngle;
			animator.GetBoneTransform(global::UnityEngine.HumanBodyBones.Head).localEulerAngles = new global::UnityEngine.Vector3
			{
				x = (((uint)(global::System.BitConverter.SingleToInt32Bits(((uint)(global::System.BitConverter.SingleToInt32Bits((!(localEulerAngles.x > 180f)) ? localEulerAngles.x : (localEulerAngles.x + -360f)) & 0x7FFFFFFF) > 2139095040u || maxXAngle < ((!(localEulerAngles.x > 180f)) ? localEulerAngles.x : (localEulerAngles.x + -360f))) ? maxXAngle : ((!(localEulerAngles.x > 180f)) ? localEulerAngles.x : (localEulerAngles.x + -360f))) & 0x7FFFFFFF) <= 2139095040u && !((((uint)(global::System.BitConverter.SingleToInt32Bits((!(localEulerAngles.x > 180f)) ? localEulerAngles.x : (localEulerAngles.x + -360f)) & 0x7FFFFFFF) > 2139095040u || maxXAngle < ((!(localEulerAngles.x > 180f)) ? localEulerAngles.x : (localEulerAngles.x + -360f))) ? maxXAngle : ((!(localEulerAngles.x > 180f)) ? localEulerAngles.x : (localEulerAngles.x + -360f))) < minXAngle)) ? (((uint)(global::System.BitConverter.SingleToInt32Bits((!(localEulerAngles.x > 180f)) ? localEulerAngles.x : (localEulerAngles.x + -360f)) & 0x7FFFFFFF) > 2139095040u || maxXAngle < ((!(localEulerAngles.x > 180f)) ? localEulerAngles.x : (localEulerAngles.x + -360f))) ? maxXAngle : ((!(localEulerAngles.x > 180f)) ? localEulerAngles.x : (localEulerAngles.x + -360f))) : minXAngle),
				y = (((uint)(global::System.BitConverter.SingleToInt32Bits(((uint)(global::System.BitConverter.SingleToInt32Bits((!(localEulerAngles.y > 180f)) ? localEulerAngles.y : (localEulerAngles.y + -360f)) & 0x7FFFFFFF) > 2139095040u || maxYAngle < ((!(localEulerAngles.y > 180f)) ? localEulerAngles.y : (localEulerAngles.y + -360f))) ? maxYAngle : ((!(localEulerAngles.y > 180f)) ? localEulerAngles.y : (localEulerAngles.y + -360f))) & 0x7FFFFFFF) <= 2139095040u && !((((uint)(global::System.BitConverter.SingleToInt32Bits((!(localEulerAngles.y > 180f)) ? localEulerAngles.y : (localEulerAngles.y + -360f)) & 0x7FFFFFFF) > 2139095040u || maxYAngle < ((!(localEulerAngles.y > 180f)) ? localEulerAngles.y : (localEulerAngles.y + -360f))) ? maxYAngle : ((!(localEulerAngles.y > 180f)) ? localEulerAngles.y : (localEulerAngles.y + -360f))) < minYAngle)) ? (((uint)(global::System.BitConverter.SingleToInt32Bits((!(localEulerAngles.y > 180f)) ? localEulerAngles.y : (localEulerAngles.y + -360f)) & 0x7FFFFFFF) > 2139095040u || maxYAngle < ((!(localEulerAngles.y > 180f)) ? localEulerAngles.y : (localEulerAngles.y + -360f))) ? maxYAngle : ((!(localEulerAngles.y > 180f)) ? localEulerAngles.y : (localEulerAngles.y + -360f))) : minYAngle)
			};
		}

		private CharacterIKWeightData GetCharacterIKWeightData(float current)
		{
			float headWeight = _headWeight;
			float weight = _weight;
			float bodyWeight = _bodyWeight;
			float eyeWeight = _eyeWeight;
			float clampWeight = _clampWeight;
			return new CharacterIKWeightData
			{
				Weight = weight,
				BodyWeight = bodyWeight,
				HeadWeight = headWeight * current,
				EyeWeight = eyeWeight,
				ClampWeight = clampWeight
			};
		}

		private void NotTargetAnimatorIK()
		{
			LookForward();
		}

		private void TargetAnimatorIK()
		{
			global::UnityEngine.Vector3 vector = RotateAroundYAxis(1f, CalculateDirection(Target.position));
			global::UnityEngine.Vector3 position = _headTransform.position;
			global::UnityEngine.Vector3 position2 = Target.position;
			global::UnityEngine.Transform modelHipTransform = _modelHipTransform;
			float minZAngle = _minZAngle;
			global::UnityEngine.Vector3 position3 = modelHipTransform.position;
			global::UnityEngine.Transform modelHipTransform2 = _modelHipTransform;
			float maxZAngle = _maxZAngle;
			global::UnityEngine.Vector3 position4 = modelHipTransform2.position;
			SetLookAtPosition(new global::UnityEngine.Vector3
			{
				x = vector.x,
				y = ((position.y + 0.2f + position2.y < minZAngle + position3.y) ? (minZAngle + position3.y) : ((!(position.y + 0.2f + position2.y > maxZAngle + position4.y)) ? (position.y + 0.2f + position2.y) : (maxZAngle + position4.y))),
				z = vector.z
			});
		}

		private global::UnityEngine.Vector3 CalculateDirection(global::UnityEngine.Vector3 targetPos)
		{
			global::UnityEngine.Vector3 position = _modelHipTransform.position;
			global::UnityEngine.Vector3 position2 = _modelHipTransform.position;
			float z;
			float y;
			float x;
			if ((float)global::System.Math.Sqrt((targetPos.x - position.x) * (targetPos.x - position.x) + 0f + (targetPos.z - position2.z) * (targetPos.z - position2.z)) > 1E-05f)
			{
				float num = (targetPos.x - position.x) / (float)global::System.Math.Sqrt((targetPos.x - position.x) * (targetPos.x - position.x) + 0f + (targetPos.z - position2.z) * (targetPos.z - position2.z));
				float num2 = 0f / (float)global::System.Math.Sqrt((targetPos.x - position.x) * (targetPos.x - position.x) + 0f + (targetPos.z - position2.z) * (targetPos.z - position2.z));
				z = (targetPos.z - position2.z) / (float)global::System.Math.Sqrt((targetPos.x - position.x) * (targetPos.x - position.x) + 0f + (targetPos.z - position2.z) * (targetPos.z - position2.z));
				y = num2;
				x = num;
			}
			else
			{
				x = global::UnityEngine.Vector3.zero.x;
				y = global::UnityEngine.Vector3.zero.y;
				z = global::UnityEngine.Vector3.zero.z;
			}
			return new global::UnityEngine.Vector3
			{
				x = x,
				y = y,
				z = z
			};
		}

		private void SetLookAtPosition(global::UnityEngine.Vector3 targetPos)
		{
			if (_isSettingLookAtPosition)
			{
				return;
			}
			global::System.Collections.Generic.Queue<global::UnityEngine.Vector3> targetPositions = _targetPositions;
			_isSettingLookAtPosition = true;
			if (targetPositions.Count >= 1)
			{
				global::UnityEngine.Vector3 queueLastPosition = targetPositions.LastOrDefault();
				global::System.Collections.Generic.List<global::UnityEngine.Vector3> list = GenerateComplementPositions(targetPos, queueLastPosition);
				if ((float)global::System.Math.Sqrt((queueLastPosition.z - targetPos.z) * (queueLastPosition.z - targetPos.z) + ((queueLastPosition.x - targetPos.x) * (queueLastPosition.x - targetPos.x) + (queueLastPosition.y - targetPos.y) * (queueLastPosition.y - targetPos.y))) >= 0.1f)
				{
					if (_targetPositions.Count >= 10)
					{
						LookForward();
					}
					foreach (global::UnityEngine.Vector3 item in list)
					{
						_targetPositions.Enqueue(item);
					}
				}
			}
			else
			{
				targetPositions.Enqueue(targetPos);
			}
			global::System.Collections.Generic.Queue<global::UnityEngine.Vector3> targetPositions2 = _targetPositions;
			if (targetPositions2.Count >= 1)
			{
				_nextQueuePosition = targetPositions2.Dequeue();
			}
			global::UnityEngine.Vector3 currentLookAtPosition = _currentLookAtPosition;
			global::UnityEngine.Transform modelHipTransform = _modelHipTransform;
			_currentTargetPos = currentLookAtPosition;
			global::UnityEngine.Vector3 position = modelHipTransform.position;
			float x = _nextQueuePosition.x;
			float y = _nextQueuePosition.y;
			float z = _nextQueuePosition.z;
			if ((float)global::System.Math.Sqrt((position.z - z) * (position.z - z) + ((position.x - x) * (position.x - x) + (position.y - y) * (position.y - y))) != 1f)
			{
				global::UnityEngine.Transform modelHipTransform2 = _modelHipTransform;
				float y2 = _nextQueuePosition.y;
				float z2 = _nextQueuePosition.z;
				float x2 = _nextQueuePosition.x;
				global::UnityEngine.Vector3 position2 = modelHipTransform2.position;
				float num2;
				float num3;
				if ((float)global::System.Math.Sqrt((z2 - position2.z) * (z2 - position2.z) + ((x2 - position2.x) * (x2 - position2.x) + (y2 - position2.y) * (y2 - position2.y))) > 1E-05f)
				{
					float num = (x2 - position2.x) / (float)global::System.Math.Sqrt((z2 - position2.z) * (z2 - position2.z) + ((x2 - position2.x) * (x2 - position2.x) + (y2 - position2.y) * (y2 - position2.y)));
					num2 = (z2 - position2.z) / (float)global::System.Math.Sqrt((z2 - position2.z) * (z2 - position2.z) + ((x2 - position2.x) * (x2 - position2.x) + (y2 - position2.y) * (y2 - position2.y)));
					num3 = num;
				}
				else
				{
					num3 = global::UnityEngine.Vector3.zero.x;
					num2 = global::UnityEngine.Vector3.zero.z;
				}
				global::UnityEngine.Vector3 position3 = _modelHipTransform.position;
				_nextQueuePosition = new global::UnityEngine.Vector3
				{
					x = num3 + position3.x,
					y = y2,
					z = num2 + position3.z
				};
			}
			if (_targetPositions.Any())
			{
				_lastLookAtPosition = _targetPositions.LastOrDefault();
			}
			else
			{
				_lastLookAtPosition = _nextQueuePosition;
			}
			float x3 = _currentLookAtPosition.x;
			float y3 = _currentLookAtPosition.y;
			float z3 = _currentLookAtPosition.z;
			float x4 = _nextQueuePosition.x;
			float y4 = _nextQueuePosition.y;
			float z4 = _nextQueuePosition.z;
			float deltaTime = global::UnityEngine.Time.deltaTime;
			float iKSpeed = IKSpeed;
			global::UnityEngine.Transform modelHipTransform3 = _modelHipTransform;
			global::UnityEngine.Vector3 currentLookAtPosition2 = default;
			float num4 = x4 - x3;
			float num10;
			if (!(deltaTime * iKSpeed < 0f))
			{
				float num5 = deltaTime * iKSpeed;
				float num6 = 1f;
				float num7 = num5;
				uint num8 = (uint)global::System.BitConverter.SingleToInt32Bits(num7);
				uint num9 = (uint)global::System.BitConverter.SingleToInt32Bits(num6);
				num10 = ((num7 == num6) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | num9)) : (((num8 & 0x7FFFFFFF) > 2139095040 && (num8 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : (((num9 & 0x7FFFFFFF) > 2139095040 && (num9 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : (((num8 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : (((num9 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : ((!(num7 < num6)) ? num6 : num7)))))) + -1f;
			}
			else
			{
				num10 = -1f;
			}
			float num16;
			if (!(deltaTime * iKSpeed < 0f))
			{
				float num11 = deltaTime * iKSpeed;
				float num12 = 1f;
				float num13 = num11;
				uint num14 = (uint)global::System.BitConverter.SingleToInt32Bits(num13);
				uint num15 = (uint)global::System.BitConverter.SingleToInt32Bits(num12);
				num16 = ((num13 == num12) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | num15)) : (((num14 & 0x7FFFFFFF) > 2139095040 && (num14 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | 0x400000)) : (((num15 & 0x7FFFFFFF) > 2139095040 && (num15 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | 0x400000)) : (((num14 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | 0x400000)) : (((num15 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | 0x400000)) : ((!(num13 < num12)) ? num12 : num13)))))) + -1f;
			}
			else
			{
				num16 = -1f;
			}
			float num22;
			if (!(deltaTime * iKSpeed < 0f))
			{
				float num17 = deltaTime * iKSpeed;
				float num18 = 1f;
				float num19 = num17;
				uint num20 = (uint)global::System.BitConverter.SingleToInt32Bits(num19);
				uint num21 = (uint)global::System.BitConverter.SingleToInt32Bits(num18);
				num22 = ((num19 == num18) ? global::System.BitConverter.Int32BitsToSingle((int)(num20 | num21)) : (((num20 & 0x7FFFFFFF) > 2139095040 && (num20 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num20 | 0x400000)) : (((num21 & 0x7FFFFFFF) > 2139095040 && (num21 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num21 | 0x400000)) : (((num20 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num20 | 0x400000)) : (((num21 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num21 | 0x400000)) : ((!(num19 < num18)) ? num18 : num19)))))) + -1f;
			}
			else
			{
				num22 = -1f;
			}
			float num46;
			if (!(num10 * (num16 * num22) + 1f < 0f))
			{
				float num28;
				if (!(deltaTime * iKSpeed < 0f))
				{
					float num23 = deltaTime * iKSpeed;
					float num24 = 1f;
					float num25 = num23;
					uint num26 = (uint)global::System.BitConverter.SingleToInt32Bits(num25);
					uint num27 = (uint)global::System.BitConverter.SingleToInt32Bits(num24);
					num28 = ((num25 == num24) ? global::System.BitConverter.Int32BitsToSingle((int)(num26 | num27)) : (((num26 & 0x7FFFFFFF) > 2139095040 && (num26 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num26 | 0x400000)) : (((num27 & 0x7FFFFFFF) > 2139095040 && (num27 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num27 | 0x400000)) : (((num26 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num26 | 0x400000)) : (((num27 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num27 | 0x400000)) : ((!(num25 < num24)) ? num24 : num25)))))) + -1f;
				}
				else
				{
					num28 = -1f;
				}
				float num34;
				if (!(deltaTime * iKSpeed < 0f))
				{
					float num29 = deltaTime * iKSpeed;
					float num30 = 1f;
					float num31 = num29;
					uint num32 = (uint)global::System.BitConverter.SingleToInt32Bits(num31);
					uint num33 = (uint)global::System.BitConverter.SingleToInt32Bits(num30);
					num34 = ((num31 == num30) ? global::System.BitConverter.Int32BitsToSingle((int)(num32 | num33)) : (((num32 & 0x7FFFFFFF) > 2139095040 && (num32 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num32 | 0x400000)) : (((num33 & 0x7FFFFFFF) > 2139095040 && (num33 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num33 | 0x400000)) : (((num32 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num32 | 0x400000)) : (((num33 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num33 | 0x400000)) : ((!(num31 < num30)) ? num30 : num31)))))) + -1f;
				}
				else
				{
					num34 = -1f;
				}
				float num40;
				if (!(deltaTime * iKSpeed < 0f))
				{
					float num35 = deltaTime * iKSpeed;
					float num36 = 1f;
					float num37 = num35;
					uint num38 = (uint)global::System.BitConverter.SingleToInt32Bits(num37);
					uint num39 = (uint)global::System.BitConverter.SingleToInt32Bits(num36);
					num40 = ((num37 == num36) ? global::System.BitConverter.Int32BitsToSingle((int)(num38 | num39)) : (((num38 & 0x7FFFFFFF) > 2139095040 && (num38 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num38 | 0x400000)) : (((num39 & 0x7FFFFFFF) > 2139095040 && (num39 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num39 | 0x400000)) : (((num38 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num38 | 0x400000)) : (((num39 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num39 | 0x400000)) : ((!(num37 < num36)) ? num36 : num37)))))) + -1f;
				}
				else
				{
					num40 = -1f;
				}
				float num41 = num28 * (num34 * num40) + 1f;
				float num42 = 1f;
				float num43 = num41;
				uint num44 = (uint)global::System.BitConverter.SingleToInt32Bits(num43);
				uint num45 = (uint)global::System.BitConverter.SingleToInt32Bits(num42);
				num46 = ((num43 == num42) ? global::System.BitConverter.Int32BitsToSingle((int)(num44 | num45)) : (((num44 & 0x7FFFFFFF) > 2139095040 && (num44 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num44 | 0x400000)) : (((num45 & 0x7FFFFFFF) > 2139095040 && (num45 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num45 | 0x400000)) : (((num44 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num44 | 0x400000)) : (((num45 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num45 | 0x400000)) : ((!(num43 < num42)) ? num42 : num43))))));
			}
			else
			{
				num46 = 0f;
			}
			currentLookAtPosition2.x = x3 + num4 * num46;
			float num47 = y4 - y3;
			float num53;
			if (!(deltaTime * iKSpeed < 0f))
			{
				float num48 = deltaTime * iKSpeed;
				float num49 = 1f;
				float num50 = num48;
				uint num51 = (uint)global::System.BitConverter.SingleToInt32Bits(num50);
				uint num52 = (uint)global::System.BitConverter.SingleToInt32Bits(num49);
				num53 = ((num50 == num49) ? global::System.BitConverter.Int32BitsToSingle((int)(num51 | num52)) : (((num51 & 0x7FFFFFFF) > 2139095040 && (num51 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num51 | 0x400000)) : (((num52 & 0x7FFFFFFF) > 2139095040 && (num52 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num52 | 0x400000)) : (((num51 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num51 | 0x400000)) : (((num52 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num52 | 0x400000)) : ((!(num50 < num49)) ? num49 : num50)))))) + -1f;
			}
			else
			{
				num53 = -1f;
			}
			float num59;
			if (!(deltaTime * iKSpeed < 0f))
			{
				float num54 = deltaTime * iKSpeed;
				float num55 = 1f;
				float num56 = num54;
				uint num57 = (uint)global::System.BitConverter.SingleToInt32Bits(num56);
				uint num58 = (uint)global::System.BitConverter.SingleToInt32Bits(num55);
				num59 = ((num56 == num55) ? global::System.BitConverter.Int32BitsToSingle((int)(num57 | num58)) : (((num57 & 0x7FFFFFFF) > 2139095040 && (num57 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num57 | 0x400000)) : (((num58 & 0x7FFFFFFF) > 2139095040 && (num58 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num58 | 0x400000)) : (((num57 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num57 | 0x400000)) : (((num58 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num58 | 0x400000)) : ((!(num56 < num55)) ? num55 : num56)))))) + -1f;
			}
			else
			{
				num59 = -1f;
			}
			float num65;
			if (!(deltaTime * iKSpeed < 0f))
			{
				float num60 = deltaTime * iKSpeed;
				float num61 = 1f;
				float num62 = num60;
				uint num63 = (uint)global::System.BitConverter.SingleToInt32Bits(num62);
				uint num64 = (uint)global::System.BitConverter.SingleToInt32Bits(num61);
				num65 = ((num62 == num61) ? global::System.BitConverter.Int32BitsToSingle((int)(num63 | num64)) : (((num63 & 0x7FFFFFFF) > 2139095040 && (num63 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num63 | 0x400000)) : (((num64 & 0x7FFFFFFF) > 2139095040 && (num64 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num64 | 0x400000)) : (((num63 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num63 | 0x400000)) : (((num64 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num64 | 0x400000)) : ((!(num62 < num61)) ? num61 : num62)))))) + -1f;
			}
			else
			{
				num65 = -1f;
			}
			float num89;
			if (!(num53 * (num59 * num65) + 1f < 0f))
			{
				float num71;
				if (!(deltaTime * iKSpeed < 0f))
				{
					float num66 = deltaTime * iKSpeed;
					float num67 = 1f;
					float num68 = num66;
					uint num69 = (uint)global::System.BitConverter.SingleToInt32Bits(num68);
					uint num70 = (uint)global::System.BitConverter.SingleToInt32Bits(num67);
					num71 = ((num68 == num67) ? global::System.BitConverter.Int32BitsToSingle((int)(num69 | num70)) : (((num69 & 0x7FFFFFFF) > 2139095040 && (num69 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num69 | 0x400000)) : (((num70 & 0x7FFFFFFF) > 2139095040 && (num70 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num70 | 0x400000)) : (((num69 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num69 | 0x400000)) : (((num70 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num70 | 0x400000)) : ((!(num68 < num67)) ? num67 : num68)))))) + -1f;
				}
				else
				{
					num71 = -1f;
				}
				float num77;
				if (!(deltaTime * iKSpeed < 0f))
				{
					float num72 = deltaTime * iKSpeed;
					float num73 = 1f;
					float num74 = num72;
					uint num75 = (uint)global::System.BitConverter.SingleToInt32Bits(num74);
					uint num76 = (uint)global::System.BitConverter.SingleToInt32Bits(num73);
					num77 = ((num74 == num73) ? global::System.BitConverter.Int32BitsToSingle((int)(num75 | num76)) : (((num75 & 0x7FFFFFFF) > 2139095040 && (num75 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num75 | 0x400000)) : (((num76 & 0x7FFFFFFF) > 2139095040 && (num76 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num76 | 0x400000)) : (((num75 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num75 | 0x400000)) : (((num76 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num76 | 0x400000)) : ((!(num74 < num73)) ? num73 : num74)))))) + -1f;
				}
				else
				{
					num77 = -1f;
				}
				float num83;
				if (!(deltaTime * iKSpeed < 0f))
				{
					float num78 = deltaTime * iKSpeed;
					float num79 = 1f;
					float num80 = num78;
					uint num81 = (uint)global::System.BitConverter.SingleToInt32Bits(num80);
					uint num82 = (uint)global::System.BitConverter.SingleToInt32Bits(num79);
					num83 = ((num80 == num79) ? global::System.BitConverter.Int32BitsToSingle((int)(num81 | num82)) : (((num81 & 0x7FFFFFFF) > 2139095040 && (num81 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num81 | 0x400000)) : (((num82 & 0x7FFFFFFF) > 2139095040 && (num82 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num82 | 0x400000)) : (((num81 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num81 | 0x400000)) : (((num82 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num82 | 0x400000)) : ((!(num80 < num79)) ? num79 : num80)))))) + -1f;
				}
				else
				{
					num83 = -1f;
				}
				float num84 = num71 * (num77 * num83) + 1f;
				float num85 = 1f;
				float num86 = num84;
				uint num87 = (uint)global::System.BitConverter.SingleToInt32Bits(num86);
				uint num88 = (uint)global::System.BitConverter.SingleToInt32Bits(num85);
				num89 = ((num86 == num85) ? global::System.BitConverter.Int32BitsToSingle((int)(num87 | num88)) : (((num87 & 0x7FFFFFFF) > 2139095040 && (num87 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num87 | 0x400000)) : (((num88 & 0x7FFFFFFF) > 2139095040 && (num88 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num88 | 0x400000)) : (((num87 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num87 | 0x400000)) : (((num88 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num88 | 0x400000)) : ((!(num86 < num85)) ? num85 : num86))))));
			}
			else
			{
				num89 = 0f;
			}
			currentLookAtPosition2.y = y3 + num47 * num89;
			float num90 = z4 - z3;
			float num96;
			if (!(deltaTime * iKSpeed < 0f))
			{
				float num91 = deltaTime * iKSpeed;
				float num92 = 1f;
				float num93 = num91;
				uint num94 = (uint)global::System.BitConverter.SingleToInt32Bits(num93);
				uint num95 = (uint)global::System.BitConverter.SingleToInt32Bits(num92);
				num96 = ((num93 == num92) ? global::System.BitConverter.Int32BitsToSingle((int)(num94 | num95)) : (((num94 & 0x7FFFFFFF) > 2139095040 && (num94 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num94 | 0x400000)) : (((num95 & 0x7FFFFFFF) > 2139095040 && (num95 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num95 | 0x400000)) : (((num94 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num94 | 0x400000)) : (((num95 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num95 | 0x400000)) : ((!(num93 < num92)) ? num92 : num93)))))) + -1f;
			}
			else
			{
				num96 = -1f;
			}
			float num102;
			if (!(deltaTime * iKSpeed < 0f))
			{
				float num97 = deltaTime * iKSpeed;
				float num98 = 1f;
				float num99 = num97;
				uint num100 = (uint)global::System.BitConverter.SingleToInt32Bits(num99);
				uint num101 = (uint)global::System.BitConverter.SingleToInt32Bits(num98);
				num102 = ((num99 == num98) ? global::System.BitConverter.Int32BitsToSingle((int)(num100 | num101)) : (((num100 & 0x7FFFFFFF) > 2139095040 && (num100 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num100 | 0x400000)) : (((num101 & 0x7FFFFFFF) > 2139095040 && (num101 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num101 | 0x400000)) : (((num100 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num100 | 0x400000)) : (((num101 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num101 | 0x400000)) : ((!(num99 < num98)) ? num98 : num99)))))) + -1f;
			}
			else
			{
				num102 = -1f;
			}
			float num108;
			if (!(deltaTime * iKSpeed < 0f))
			{
				float num103 = deltaTime * iKSpeed;
				float num104 = 1f;
				float num105 = num103;
				uint num106 = (uint)global::System.BitConverter.SingleToInt32Bits(num105);
				uint num107 = (uint)global::System.BitConverter.SingleToInt32Bits(num104);
				num108 = ((num105 == num104) ? global::System.BitConverter.Int32BitsToSingle((int)(num106 | num107)) : (((num106 & 0x7FFFFFFF) > 2139095040 && (num106 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num106 | 0x400000)) : (((num107 & 0x7FFFFFFF) > 2139095040 && (num107 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num107 | 0x400000)) : (((num106 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num106 | 0x400000)) : (((num107 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num107 | 0x400000)) : ((!(num105 < num104)) ? num104 : num105)))))) + -1f;
			}
			else
			{
				num108 = -1f;
			}
			float num132;
			if (!(num96 * (num102 * num108) + 1f < 0f))
			{
				float num114;
				if (!(deltaTime * iKSpeed < 0f))
				{
					float num109 = deltaTime * iKSpeed;
					float num110 = 1f;
					float num111 = num109;
					uint num112 = (uint)global::System.BitConverter.SingleToInt32Bits(num111);
					uint num113 = (uint)global::System.BitConverter.SingleToInt32Bits(num110);
					num114 = ((num111 == num110) ? global::System.BitConverter.Int32BitsToSingle((int)(num112 | num113)) : (((num112 & 0x7FFFFFFF) > 2139095040 && (num112 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num112 | 0x400000)) : (((num113 & 0x7FFFFFFF) > 2139095040 && (num113 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num113 | 0x400000)) : (((num112 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num112 | 0x400000)) : (((num113 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num113 | 0x400000)) : ((!(num111 < num110)) ? num110 : num111)))))) + -1f;
				}
				else
				{
					num114 = -1f;
				}
				float num120;
				if (!(deltaTime * iKSpeed < 0f))
				{
					float num115 = deltaTime * iKSpeed;
					float num116 = 1f;
					float num117 = num115;
					uint num118 = (uint)global::System.BitConverter.SingleToInt32Bits(num117);
					uint num119 = (uint)global::System.BitConverter.SingleToInt32Bits(num116);
					num120 = ((num117 == num116) ? global::System.BitConverter.Int32BitsToSingle((int)(num118 | num119)) : (((num118 & 0x7FFFFFFF) > 2139095040 && (num118 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num118 | 0x400000)) : (((num119 & 0x7FFFFFFF) > 2139095040 && (num119 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num119 | 0x400000)) : (((num118 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num118 | 0x400000)) : (((num119 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num119 | 0x400000)) : ((!(num117 < num116)) ? num116 : num117)))))) + -1f;
				}
				else
				{
					num120 = -1f;
				}
				float num126;
				if (!(deltaTime * iKSpeed < 0f))
				{
					float num121 = deltaTime * iKSpeed;
					float num122 = 1f;
					float num123 = num121;
					uint num124 = (uint)global::System.BitConverter.SingleToInt32Bits(num123);
					uint num125 = (uint)global::System.BitConverter.SingleToInt32Bits(num122);
					num126 = ((num123 == num122) ? global::System.BitConverter.Int32BitsToSingle((int)(num124 | num125)) : (((num124 & 0x7FFFFFFF) > 2139095040 && (num124 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num124 | 0x400000)) : (((num125 & 0x7FFFFFFF) > 2139095040 && (num125 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num125 | 0x400000)) : (((num124 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num124 | 0x400000)) : (((num125 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num125 | 0x400000)) : ((!(num123 < num122)) ? num122 : num123)))))) + -1f;
				}
				else
				{
					num126 = -1f;
				}
				float num127 = num114 * (num120 * num126) + 1f;
				float num128 = 1f;
				float num129 = num127;
				uint num130 = (uint)global::System.BitConverter.SingleToInt32Bits(num129);
				uint num131 = (uint)global::System.BitConverter.SingleToInt32Bits(num128);
				num132 = ((num129 == num128) ? global::System.BitConverter.Int32BitsToSingle((int)(num130 | num131)) : (((num130 & 0x7FFFFFFF) > 2139095040 && (num130 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num130 | 0x400000)) : (((num131 & 0x7FFFFFFF) > 2139095040 && (num131 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num131 | 0x400000)) : (((num130 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num130 | 0x400000)) : (((num131 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num131 | 0x400000)) : ((!(num129 < num128)) ? num128 : num129))))));
			}
			else
			{
				num132 = 0f;
			}
			currentLookAtPosition2.z = z3 + num90 * num132;
			_currentLookAtPosition = currentLookAtPosition2;
			global::UnityEngine.Vector3 position4 = modelHipTransform3.position;
			float x5 = _currentLookAtPosition.x;
			float y5 = _currentLookAtPosition.y;
			float z5 = _currentLookAtPosition.z;
			global::UnityEngine.Vector3 forward = _modelHipTransform.forward;
			global::UnityEngine.Vector3 forward2 = _modelHipTransform.forward;
			float z6;
			float y6;
			float x6;
			if ((float)global::System.Math.Sqrt(forward.x * forward.x + 0f + forward2.z * forward2.z) > 1E-05f)
			{
				float num133 = forward.x / (float)global::System.Math.Sqrt(forward.x * forward.x + 0f + forward2.z * forward2.z);
				float num134 = 0f / (float)global::System.Math.Sqrt(forward.x * forward.x + 0f + forward2.z * forward2.z);
				z6 = forward2.z / (float)global::System.Math.Sqrt(forward.x * forward.x + 0f + forward2.z * forward2.z);
				y6 = num134;
				x6 = num133;
			}
			else
			{
				x6 = global::UnityEngine.Vector3.zero.x;
				y6 = global::UnityEngine.Vector3.zero.y;
				z6 = global::UnityEngine.Vector3.zero.z;
			}
			global::UnityEngine.Transform modelHipTransform4 = _modelHipTransform;
			float y7 = _currentLookAtPosition.y;
			float z7 = _currentLookAtPosition.z;
			float x7 = _currentLookAtPosition.x;
			global::UnityEngine.Vector3 position5 = modelHipTransform4.position;
			float z8;
			float y8;
			float x8;
			if ((float)global::System.Math.Sqrt((z7 - position5.z) * (z7 - position5.z) + ((x7 - position5.x) * (x7 - position5.x) + (y7 - position5.y) * (y7 - position5.y))) > 1E-05f)
			{
				float num135 = (x7 - position5.x) / (float)global::System.Math.Sqrt((z7 - position5.z) * (z7 - position5.z) + ((x7 - position5.x) * (x7 - position5.x) + (y7 - position5.y) * (y7 - position5.y)));
				float num136 = (y7 - position5.y) / (float)global::System.Math.Sqrt((z7 - position5.z) * (z7 - position5.z) + ((x7 - position5.x) * (x7 - position5.x) + (y7 - position5.y) * (y7 - position5.y)));
				z8 = (z7 - position5.z) / (float)global::System.Math.Sqrt((z7 - position5.z) * (z7 - position5.z) + ((x7 - position5.x) * (x7 - position5.x) + (y7 - position5.y) * (y7 - position5.y)));
				y8 = num136;
				x8 = num135;
			}
			else
			{
				x8 = global::UnityEngine.Vector3.zero.x;
				y8 = global::UnityEngine.Vector3.zero.y;
				z8 = global::UnityEngine.Vector3.zero.z;
			}
			CullDeadZone(new global::UnityEngine.Vector3
			{
				x = x6,
				y = y6,
				z = z6
			}, new global::UnityEngine.Vector3
			{
				x = x8,
				y = y8,
				z = z8
			});
			float epsilon = global::UnityEngine.Mathf.Epsilon;
			float num137 = global::System.Math.Abs(1f - (float)global::System.Math.Sqrt((position4.z - z5) * (position4.z - z5) + ((position4.x - x5) * (position4.x - x5) + (position4.y - y5) * (position4.y - y5))));
			float num138 = global::System.Math.Abs((float)global::System.Math.Sqrt((position4.z - z5) * (position4.z - z5) + ((position4.x - x5) * (position4.x - x5) + (position4.y - y5) * (position4.y - y5))));
			float num139 = 1f;
			float num140 = num138;
			uint num141 = (uint)global::System.BitConverter.SingleToInt32Bits(num140);
			uint num142 = (uint)global::System.BitConverter.SingleToInt32Bits(num139);
			float num148;
			if (((num140 == num139) ? global::System.BitConverter.Int32BitsToSingle((int)(num141 & num142)) : (((num141 & 0x7FFFFFFF) > 2139095040 && (num141 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num141 | 0x400000)) : (((num142 & 0x7FFFFFFF) > 2139095040 && (num142 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num142 | 0x400000)) : (((num141 & 0x7FFFFFFF) > 2139095040) ? (((num142 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num141 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num142)) : (((num142 & 0x7FFFFFFF) > 2139095040) ? (((num141 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num142 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num141)) : ((!(num140 > num139)) ? num139 : num140)))))) * 1E-06f > epsilon * 8f)
			{
				float num143 = global::System.Math.Abs((float)global::System.Math.Sqrt((position4.z - z5) * (position4.z - z5) + ((position4.x - x5) * (position4.x - x5) + (position4.y - y5) * (position4.y - y5))));
				float num144 = 1f;
				float num145 = num143;
				uint num146 = (uint)global::System.BitConverter.SingleToInt32Bits(num145);
				uint num147 = (uint)global::System.BitConverter.SingleToInt32Bits(num144);
				num148 = ((num145 == num144) ? global::System.BitConverter.Int32BitsToSingle((int)(num146 & num147)) : (((num146 & 0x7FFFFFFF) > 2139095040 && (num146 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num146 | 0x400000)) : (((num147 & 0x7FFFFFFF) > 2139095040 && (num147 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num147 | 0x400000)) : (((num146 & 0x7FFFFFFF) > 2139095040) ? (((num147 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num146 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num147)) : (((num147 & 0x7FFFFFFF) > 2139095040) ? (((num146 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num147 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num146)) : ((!(num145 > num144)) ? num144 : num145)))))) * 1E-06f;
			}
			else
			{
				num148 = epsilon * 8f;
			}
			if (!(num137 < num148))
			{
				global::UnityEngine.Transform modelHipTransform5 = _modelHipTransform;
				float y9 = _currentLookAtPosition.y;
				float z9 = _currentLookAtPosition.z;
				float x9 = _currentLookAtPosition.x;
				global::UnityEngine.Vector3 position6 = modelHipTransform5.position;
				float num150;
				float num151;
				if ((float)global::System.Math.Sqrt((z9 - position6.z) * (z9 - position6.z) + ((x9 - position6.x) * (x9 - position6.x) + (y9 - position6.y) * (y9 - position6.y))) > 1E-05f)
				{
					float num149 = (x9 - position6.x) / (float)global::System.Math.Sqrt((z9 - position6.z) * (z9 - position6.z) + ((x9 - position6.x) * (x9 - position6.x) + (y9 - position6.y) * (y9 - position6.y)));
					num150 = (z9 - position6.z) / (float)global::System.Math.Sqrt((z9 - position6.z) * (z9 - position6.z) + ((x9 - position6.x) * (x9 - position6.x) + (y9 - position6.y) * (y9 - position6.y)));
					num151 = num149;
				}
				else
				{
					num151 = global::UnityEngine.Vector3.zero.x;
					num150 = global::UnityEngine.Vector3.zero.z;
				}
				global::UnityEngine.Vector3 position7 = _modelHipTransform.position;
				_currentLookAtPosition = new global::UnityEngine.Vector3
				{
					x = num151 + position7.x,
					y = y9,
					z = num150 + position7.z
				};
			}
			global::UnityEngine.Vector3 position8 = _headTransform.position;
			global::UnityEngine.Animator animator = _animator;
			_currentLookAtPosition.y = position8.y + 0.2f;
			float z10 = _currentLookAtPosition.z;
			float x10 = _currentLookAtPosition.x;
			animator.SetLookAtPosition(new global::UnityEngine.Vector3
			{
				x = x10,
				y = position8.y + 0.2f,
				z = z10
			});
			_isSettingLookAtPosition = false;
		}

		private void CullDeadZone(global::UnityEngine.Vector3 characterForward, global::UnityEngine.Vector3 toCurrentLookAt)
		{
			float num;
			if ((float)global::System.Math.Sqrt((characterForward.z * characterForward.z + (characterForward.x * characterForward.x + characterForward.y * characterForward.y)) * (toCurrentLookAt.z * toCurrentLookAt.z + (toCurrentLookAt.x * toCurrentLookAt.x + 0f))) < 1E-15f)
			{
				num = 0f;
			}
			else
			{
				float num7;
				if (!((characterForward.z * toCurrentLookAt.z + (characterForward.y * 0f + characterForward.x * toCurrentLookAt.x)) / (float)global::System.Math.Sqrt((characterForward.z * characterForward.z + (characterForward.x * characterForward.x + characterForward.y * characterForward.y)) * (toCurrentLookAt.z * toCurrentLookAt.z + (toCurrentLookAt.x * toCurrentLookAt.x + 0f))) < -1f))
				{
					float num2 = (characterForward.z * toCurrentLookAt.z + (characterForward.y * 0f + characterForward.x * toCurrentLookAt.x)) / (float)global::System.Math.Sqrt((characterForward.z * characterForward.z + (characterForward.x * characterForward.x + characterForward.y * characterForward.y)) * (toCurrentLookAt.z * toCurrentLookAt.z + (toCurrentLookAt.x * toCurrentLookAt.x + 0f)));
					float num3 = 1f;
					float num4 = num2;
					uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
					uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
					num7 = ((num4 == num3) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | num6)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : ((!(num4 < num3)) ? num3 : num4))))));
				}
				else
				{
					num7 = -1f;
				}
				num = (float)global::ReSekai.Decompiler.NativeImports.acos(num7) * 57.29578f;
			}
			if (num > _maxXAngle)
			{
				float maxXAngle = _maxXAngle;
				float minXAngle = _minXAngle;
				global::UnityEngine.Vector3 vector = global::UnityEngine.Quaternion.AngleAxis(axis: global::UnityEngine.Vector3.up, angle: (!(characterForward.z * toCurrentLookAt.x - characterForward.x * toCurrentLookAt.z > 0f)) ? minXAngle : maxXAngle) * characterForward;
				global::UnityEngine.Vector3 position = _modelHipTransform.position;
				global::UnityEngine.Vector3 position2 = _modelHipTransform.position;
				float x = _currentLookAtPosition.x;
				float y = _currentLookAtPosition.y;
				float z = _currentLookAtPosition.z;
				_currentLookAtPosition = new global::UnityEngine.Vector3
				{
					x = position.x + vector.x * (float)global::System.Math.Sqrt((position2.z - z) * (position2.z - z) + ((position2.x - x) * (position2.x - x) + (position2.y - y) * (position2.y - y))),
					y = position.y + vector.y * (float)global::System.Math.Sqrt((position2.z - z) * (position2.z - z) + ((position2.x - x) * (position2.x - x) + (position2.y - y) * (position2.y - y))),
					z = position.z + vector.z * (float)global::System.Math.Sqrt((position2.z - z) * (position2.z - z) + ((position2.x - x) * (position2.x - x) + (position2.y - y) * (position2.y - y)))
				};
			}
		}

		private global::System.Collections.Generic.List<global::UnityEngine.Vector3> GenerateComplementPositions(global::UnityEngine.Vector3 nextTargetPosition, global::UnityEngine.Vector3 queueLastPosition)
		{
			global::System.Collections.Generic.List<global::UnityEngine.Vector3> list = new global::System.Collections.Generic.List<global::UnityEngine.Vector3>();
			global::UnityEngine.Vector3 position = _modelHipTransform.position;
			global::UnityEngine.Vector3 position2 = _modelHipTransform.position;
			float num = global::ReSekai.Decompiler.NativeImports.atan2f(nextTargetPosition.z - position.z, nextTargetPosition.x - position.x);
			float num2 = global::ReSekai.Decompiler.NativeImports.atan2f(queueLastPosition.z - position2.z, queueLastPosition.x - position2.x);
			if (!(global::System.Math.Abs(num * 57.29578f - num2 * 57.29578f) >= 90f))
			{
				list.Add(nextTargetPosition);
			}
			else
			{
				int num3 = 1;
				float sine = default;
				float cosine = default;
				while (true)
				{
					float num4 = num * 57.29578f;
					float num5 = num2 * 57.29578f - num * 57.29578f;
					float num11;
					if (!((float)num3 * 0.25f < 0f))
					{
						float num6 = (float)num3 * 0.25f;
						float num7 = 1f;
						float num8 = num6;
						uint num9 = (uint)global::System.BitConverter.SingleToInt32Bits(num8);
						uint num10 = (uint)global::System.BitConverter.SingleToInt32Bits(num7);
						num11 = ((num8 == num7) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | num10)) : (((num9 & 0x7FFFFFFF) > 2139095040 && (num9 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040 && (num10 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num9 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : ((!(num8 < num7)) ? num7 : num8))))));
					}
					else
					{
						num11 = 0f;
					}
					global::ReSekai.Decompiler.NativeImports.sincosf((num4 + num5 * num11) * ((float)3.141592653589793 / 180f), ref sine, ref cosine);
					list.Add(new global::UnityEngine.Vector3
					{
						x = (float)global::System.Math.Sqrt((nextTargetPosition.z - position.z) * (nextTargetPosition.z - position.z) + ((nextTargetPosition.x - position.x) * (nextTargetPosition.x - position.x) + (nextTargetPosition.y - position.y) * (nextTargetPosition.y - position.y))) * cosine,
						y = nextTargetPosition.y,
						z = (float)global::System.Math.Sqrt((nextTargetPosition.z - position.z) * (nextTargetPosition.z - position.z) + ((nextTargetPosition.x - position.x) * (nextTargetPosition.x - position.x) + (nextTargetPosition.y - position.y) * (nextTargetPosition.y - position.y))) * sine
					});
					if (num3 + 1 == 4)
					{
						break;
					}
					num3++;
				}
				foreach (global::UnityEngine.Vector3 item in list)
				{
					MysekaiUtility.DrawRay(item, global::UnityEngine.Vector3.up, new global::UnityEngine.Color
					{
						r = 1f,
						b = 1f,
						a = 1f
					}, 0.1f);
				}
			}
			return list;
		}

		private global::UnityEngine.Vector3 RotateAroundYAxis(float radius, global::UnityEngine.Vector3 direction)
		{
			global::UnityEngine.Vector3 position = _animator.transform.position;
			return new global::UnityEngine.Vector3
			{
				x = direction.x * radius + position.x,
				y = direction.y * radius + position.y,
				z = direction.z * radius + position.z
			};
		}

		private void LookForward()
		{
			if (!_isSettingLookAtPosition)
			{
				SetLookAtPosition(GetStartPos());
			}
		}

		public void ResetIK()
		{
			Target = null;
			_isEnabledIK = false;
		}

		public void SetModelHipTransform(global::UnityEngine.Transform modelTransform)
		{
			_modelHipTransform = modelTransform;
		}
	}
}
