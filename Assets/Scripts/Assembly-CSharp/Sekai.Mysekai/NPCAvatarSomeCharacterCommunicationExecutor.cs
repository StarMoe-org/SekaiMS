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
using DG.Tweening;
using Sekai.Extensions;
using UnityEngine;

namespace Sekai.Mysekai
{
	public static class NPCAvatarSomeCharacterCommunicationExecutor
	{
		[global::System.SerializableAttribute]
		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private sealed class _003C_003Ec
		{
			public static readonly _003C_003Ec _003C_003E9 = new _003C_003Ec();

			public static global::System.Func<global::Sekai.Mysekai.NPCAvatarPresenter, bool> _003C_003E9__5_0;

			public static global::System.Func<global::Sekai.Mysekai.NPCAvatarPresenter, bool> _003C_003E9__5_2;

			public static global::System.Func<global::Sekai.Mysekai.NPCAvatarPresenter, bool> _003C_003E9__5_1;

			public static global::System.Func<global::Sekai.Mysekai.NPCAvatarPresenter, bool> _003C_003E9__6_2;

			public static global::System.Func<global::Sekai.Mysekai.NPCAvatarPresenter, bool> _003C_003E9__6_3;

			public static global::System.Func<global::Sekai.Mysekai.NPCAvatarSomeCharacterCommunicationGroup, global::System.Collections.Generic.IReadOnlyList<global::Sekai.Mysekai.NPCAvatarPresenter>> _003C_003E9__9_0;

			internal bool _003CExecuteAsync_003Eb__5_0(NPCAvatarPresenter npc)
			{
				return npc.CurrentStateType == NPCActionStateType.SomeCharacterCommunication;
			}

			internal bool _003CExecuteAsync_003Eb__5_2(NPCAvatarPresenter presenter)
			{
				return presenter.CurrentStateType != NPCActionStateType.SomeCharacterCommunication;
			}

			internal bool _003CExecuteAsync_003Eb__5_1(NPCAvatarPresenter npc)
			{
				return npc.CurrentStateType != NPCActionStateType.SomeCharacterCommunication;
			}

			internal bool _003CDoSomeCommunicationAsync_003Eb__6_2(NPCAvatarPresenter npc)
			{
				return npc.CurrentStateType == NPCActionStateType.SomeCharacterCommunication;
			}

			internal bool _003CDoSomeCommunicationAsync_003Eb__6_3(NPCAvatarPresenter npc)
			{
				return npc.CurrentStateType == NPCActionStateType.Talk;
			}

			internal global::System.Collections.Generic.IReadOnlyList<global::Sekai.Mysekai.NPCAvatarPresenter> _003CIsAnyCharacterExecuting_003Eb__9_0(NPCAvatarSomeCharacterCommunicationGroup group)
			{
				return group.NPCAvatarPresenters;
			}
		}

		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		internal sealed class _003C_003Ec__DisplayClass6_0
		{
			public global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> allNPCs;

			public NPCAvatarPresenter mainCharacter;

			internal bool _003CDoSomeCommunicationAsync_003Eb__0()
			{
				return allNPCs.All((NPCAvatarPresenter npc) => npc.CurrentStateType == NPCActionStateType.SomeCharacterCommunication);
			}

			internal bool _003CDoSomeCommunicationAsync_003Eb__1()
			{
				return allNPCs.Any((NPCAvatarPresenter npc) => npc.CurrentStateType == NPCActionStateType.Talk);
			}

			internal bool _003CDoSomeCommunicationAsync_003Eb__4(NPCAvatarSomeCharacterCommunicationGroup g)
			{
				return g.NPCAvatarPresenters.Contains(mainCharacter);
			}
		}

		[StructLayout((LayoutKind)3)]
		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private struct _003CDoSomeCommunicationAsync_003Ed__6 : global::System.Runtime.CompilerServices.IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public global::Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

			public NPCAvatarPresenter mainCharacter;

			public global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> subCharacters;

			public global::System.Threading.CancellationToken ct;

			internal _003C_003Ec__DisplayClass6_0 _003C_003E8__1;

			internal global::System.Threading.CancellationTokenSource _003ClinkedCancellationTokenSource_003E5__2;

			internal global::System.Threading.CancellationToken _003ClinkedCancellationToken_003E5__3;

			internal global::Cysharp.Threading.Tasks.UniTask.Awaiter _003C_003Eu__1;

			internal global::Cysharp.Threading.Tasks.YieldAwaitable.Awaiter _003C_003Eu__2;

			internal global::Cysharp.Threading.Tasks.UniTask<int>.Awaiter _003C_003Eu__3;

			public void MoveNext()
			{
				int num2;
				bool flag5;
				try
				{
					int num = _003C_003E1__state;
					if ((uint)num >= 4u)
					{
						_003C_003E8__1 = new _003C_003Ec__DisplayClass6_0();
						_003C_003E8__1.mainCharacter = mainCharacter;
						_003C_003E8__1.allNPCs = new global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter>(subCharacters) { _003C_003E8__1.mainCharacter };
					}
					bool flag = default;
					bool flag2 = default;
					bool flag3 = default;
					bool flag4;
					global::System.Exception ex7;
					try
					{
						if ((uint)num > 3u)
						{
							global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> list = subCharacters;
							flag = (uint)num >> 31 != 0;
							flag2 = false;
							flag = (uint)num >> 31 != 0;
							flag2 = false;
							global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter>.Enumerator enumerator = list.GetEnumerator();
							global::System.Exception ex2;
							while (true)
							{
								try
								{
									if (enumerator.MoveNext())
									{
										if (enumerator.Current.TryCancelCurrentObjective())
										{
											enumerator.Current.SetCanInterruptTalkData(enable: true, NPCObjectiveType.SubSomeCharacterCommunication);
										}
										continue;
									}
								}
								catch (global::System.Exception ex)
								{
									ex2 = ex;
									break;
								}
								ex2 = null;
								break;
							}
							if ((uint)num >> 31 << 31 != 0)
							{
								flag = (uint)num >> 31 != 0;
								flag2 = false;
								enumerator.Dispose();
							}
							if (ex2 != null)
							{
								flag = (uint)num >> 31 != 0;
								flag2 = false;
								throw ex2;
							}
							_003C_003Ec__DisplayClass6_0 obj = _003C_003E8__1;
							flag = (uint)num >> 31 != 0;
							flag2 = false;
							global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> npcAvatarPresenters = obj.allNPCs;
							flag = (uint)num >> 31 != 0;
							flag2 = false;
							flag = (uint)num >> 31 != 0;
							flag2 = false;
							NPCAvatarSomeCharacterCommunicationGroup nPCAvatarSomeCharacterCommunicationGroup = new NPCAvatarSomeCharacterCommunicationGroup(npcAvatarPresenters);
							global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarSomeCharacterCommunicationGroup> communicationGroups = _communicationGroups;
							flag = (uint)num >> 31 != 0;
							flag2 = false;
							communicationGroups.Add(nPCAvatarSomeCharacterCommunicationGroup);
							flag = (uint)num >> 31 != 0;
							flag2 = false;
							global::System.Threading.CancellationTokenSource cancellationTokenSource = nPCAvatarSomeCharacterCommunicationGroup.CancellationTokenSource;
							flag = (uint)num >> 31 != 0;
							flag2 = false;
							global::System.Threading.CancellationToken token = ct;
							flag = (uint)num >> 31 != 0;
							flag2 = false;
							global::System.Threading.CancellationToken token2 = cancellationTokenSource.Token;
							flag = (uint)num >> 31 != 0;
							flag2 = false;
							_003ClinkedCancellationTokenSource_003E5__2 = global::System.Threading.CancellationTokenSource.CreateLinkedTokenSource(token, token2);
							flag = (uint)num >> 31 != 0;
							flag2 = false;
						}
						global::System.Exception ex4;
						try
						{
							global::Cysharp.Threading.Tasks.YieldAwaitable.Awaiter awaiter5;
							global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter3;
							global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter;
							if ((uint)num <= 3u)
							{
								switch (num)
								{
								case 3:
									break;
								case 2:
									goto IL_061b;
								case 1:
									awaiter5 = _003C_003Eu__2;
									_003C_003Eu__2 = default;
									_003C_003E1__state = -1;
									flag3 = true;
									goto IL_09e8;
								default:
									awaiter3 = _003C_003Eu__1;
									_003C_003Eu__1 = default;
									_003C_003E1__state = -1;
									flag3 = true;
									goto IL_097a;
								}
								awaiter = _003C_003Eu__1;
								_003C_003Eu__1 = default;
								_003C_003E1__state = -1;
								flag3 = true;
								goto IL_0d00;
							}
							global::System.Threading.CancellationTokenSource cancellationTokenSource2 = _003ClinkedCancellationTokenSource_003E5__2;
							flag3 = (uint)num >> 31 != 0;
							flag3 = (uint)num >> 31 != 0;
							_003ClinkedCancellationToken_003E5__3 = cancellationTokenSource2.Token;
							flag3 = (uint)num >> 31 != 0;
							_003C_003Ec__DisplayClass6_0 obj2 = _003C_003E8__1;
							flag3 = (uint)num >> 31 != 0;
							NPCAvatarPresenter nPCAvatarPresenter = obj2.mainCharacter;
							flag3 = (uint)num >> 31 != 0;
							flag3 = (uint)num >> 31 != 0;
							nPCAvatarPresenter.ChangeState(NPCActionStateType.SomeCharacterCommunication);
							_003C_003Ec__DisplayClass6_0 obj3 = _003C_003E8__1;
							flag3 = (uint)num >> 31 != 0;
							global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> characters = obj3.allNPCs;
							global::System.Threading.CancellationToken cancellationToken = _003ClinkedCancellationToken_003E5__3;
							flag3 = (uint)num >> 31 != 0;
							global::Cysharp.Threading.Tasks.UniTask task = RotateCenter(characters, cancellationToken);
							flag3 = (uint)num >> 31 != 0;
							if (task.Status != global::Cysharp.Threading.Tasks.UniTaskStatus.Pending)
							{
								global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter2 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task);
								flag3 = (uint)num >> 31 != 0;
								awaiter3 = awaiter2;
							}
							else
							{
								_003C_003E1__state = 0;
								_003C_003Eu__1 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task);
								flag3 = false;
								global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter4 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task);
								flag3 = false;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter4, ref this);
								goto end_IL_0596;
							}
							IL_097a:
							awaiter3.GetResult();
							awaiter5 = global::Cysharp.Threading.Tasks.UniTask.Yield().GetAwaiter();
							if (awaiter5.IsCompleted)
							{
								goto IL_09e8;
							}
							_003C_003E1__state = 1;
							_003C_003Eu__2 = awaiter5;
							flag3 = false;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter5, ref this);
							goto end_IL_0596;
							IL_0d00:
							awaiter.GetResult();
							DissolveCharacters(_003C_003E8__1.allNPCs);
							goto IL_0dc4;
							IL_09e8:
							awaiter5.GetResult();
							global::Cysharp.Threading.Tasks.UniTask uniTask = global::Cysharp.Threading.Tasks.UniTask.Delay(WaitTimeAfterGathering * 1000, ignoreTimeScale: false, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, _003ClinkedCancellationToken_003E5__3);
							Sekai.Mysekai.NPCAvatarSomeCharacterCommunicationExecutor._003C_003Ec__DisplayClass6_0 _003C_003E8__1Capture = _003C_003E8__1;
							global::Cysharp.Threading.Tasks.UniTask uniTask2 = global::Cysharp.Threading.Tasks.UniTask.WaitWhile(() => _003C_003E8__1Capture.allNPCs.All((NPCAvatarPresenter npc) => npc.CurrentStateType == NPCActionStateType.SomeCharacterCommunication), global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, _003ClinkedCancellationToken_003E5__3);
							global::Cysharp.Threading.Tasks.UniTask<int> task2 = global::Cysharp.Threading.Tasks.UniTask.WhenAny(uniTask, uniTask2);
							global::Cysharp.Threading.Tasks.UniTask<int>.Awaiter awaiter6;
							if (task2.Status != global::Cysharp.Threading.Tasks.UniTaskStatus.Pending)
							{
								awaiter6 = new global::Cysharp.Threading.Tasks.UniTask<int>.Awaiter(in task2);
								goto IL_0bd1;
							}
							_003C_003E1__state = 2;
							_003C_003Eu__3 = new global::Cysharp.Threading.Tasks.UniTask<int>.Awaiter(in task2);
							flag3 = false;
							global::Cysharp.Threading.Tasks.UniTask<int>.Awaiter awaiter7 = new global::Cysharp.Threading.Tasks.UniTask<int>.Awaiter(in task2);
							flag3 = false;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter7, ref this);
							goto end_IL_0596;
							IL_061b:
							awaiter6 = _003C_003Eu__3;
							_003C_003Eu__3 = default;
							_003C_003E1__state = -1;
							flag3 = true;
							IL_0bd1:
							int result = awaiter6.GetResult();
							Sekai.Mysekai.NPCAvatarSomeCharacterCommunicationExecutor._003C_003Ec__DisplayClass6_0 _003C_003E8__1Capture2 = _003C_003E8__1;
							global::Cysharp.Threading.Tasks.UniTask task3 = global::Cysharp.Threading.Tasks.UniTask.WaitWhile(() => _003C_003E8__1Capture2.allNPCs.Any((NPCAvatarPresenter npc) => npc.CurrentStateType == NPCActionStateType.Talk), global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, _003ClinkedCancellationToken_003E5__3);
							if (task3.Status != global::Cysharp.Threading.Tasks.UniTaskStatus.Pending)
							{
								awaiter = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task3);
								goto IL_0d00;
							}
							_003C_003E1__state = 3;
							_003C_003Eu__1 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task3);
							flag3 = false;
							global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter8 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task3);
							flag3 = false;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter8, ref this);
							end_IL_0596:;
						}
						catch (global::System.Exception ex3)
						{
							ex4 = ex3;
							flag4 = true;
							num2 = 0;
							flag5 = false;
							goto IL_0e1f;
						}
						flag3 = false;
						ex4 = null;
						flag4 = false;
						num2 = 13;
						flag5 = false;
						goto IL_0e1f;
						IL_0dc4:
						ex4 = null;
						flag4 = false;
						num2 = 17;
						flag5 = true;
						IL_0e1f:
						if (flag3)
						{
							global::System.Threading.CancellationTokenSource cancellationTokenSource3 = _003ClinkedCancellationTokenSource_003E5__2;
							if (cancellationTokenSource3 != null)
							{
								flag = flag3;
								flag2 = flag5;
								((global::System.IDisposable)cancellationTokenSource3).Dispose();
							}
						}
						if (ex4 != null)
						{
							flag = flag3;
							flag2 = flag5;
							throw ex4;
						}
					}
					catch (global::System.Exception ex5)
					{
						try
						{
							if (!(ex5 is global::System.OperationCanceledException))
							{
								throw ex5;
							}
						}
						catch (global::System.Exception ex6)
						{
							ex7 = ex6;
							flag3 = flag;
							num2 = 0;
							flag5 = flag2;
							goto IL_0fd7;
						}
						flag3 = flag;
						goto IL_0fb4;
					}
					if (flag4)
					{
						goto IL_0fb4;
					}
					ex7 = null;
					IL_0fd7:
					if (flag3)
					{
						Sekai.Mysekai.NPCAvatarSomeCharacterCommunicationExecutor._003C_003Ec__DisplayClass6_0 _003C_003E8__1Capture3 = _003C_003E8__1;
						NPCAvatarSomeCharacterCommunicationGroup nPCAvatarSomeCharacterCommunicationGroup2 = _communicationGroups.FirstOrDefault((NPCAvatarSomeCharacterCommunicationGroup g) => g.NPCAvatarPresenters.Contains(_003C_003E8__1Capture3.mainCharacter));
						if (nPCAvatarSomeCharacterCommunicationGroup2 != null)
						{
							global::System.Collections.Generic.IEnumerator<global::Sekai.Mysekai.NPCAvatarPresenter> enumerator2 = nPCAvatarSomeCharacterCommunicationGroup2.NPCAvatarPresenters.GetEnumerator();
							try
							{
								while (enumerator2.MoveNext())
								{
									enumerator2.Current.SetLastSomeCharacterCommunicationTime(global::UnityEngine.Time.time);
								}
							}
							finally
							{
								if (flag3)
								{
									enumerator2?.Dispose();
								}
							}
							bool flag6 = _communicationGroups.Remove(nPCAvatarSomeCharacterCommunicationGroup2);
						}
					}
					if (ex7 != null)
					{
						throw ex7;
					}
					goto end_IL_0006;
					IL_0fb4:
					ex7 = null;
					num2 = 17;
					flag5 = false;
					goto IL_0fd7;
					end_IL_0006:;
				}
				catch (global::System.Exception exception)
				{
					_003C_003E1__state = -2;
					_003C_003E8__1 = null;
					_003C_003Et__builder.SetException(exception);
					return;
				}
				if (num2 == 17)
				{
					_003C_003E1__state = -2;
					_003C_003E8__1 = null;
					_003C_003Et__builder.SetResult(flag5);
				}
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			public void SetStateMachine(global::System.Runtime.CompilerServices.IAsyncStateMachine stateMachine)
			{
				_003C_003Et__builder.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private struct _003CExecuteAsync_003Ed__5 : global::System.Runtime.CompilerServices.IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public global::Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

			public global::System.Threading.CancellationToken objectiveCancellationToken;

			public global::System.Collections.Generic.IReadOnlyList<global::Sekai.Mysekai.NPCAvatarPresenter> nearNpcs;

			public NPCAvatarPresenter mainCharacter;

			internal global::System.Threading.CancellationTokenSource _003CctSource_003E5__2;

			internal global::Cysharp.Threading.Tasks.UniTask<bool>.Awaiter _003C_003Eu__1;

			public void MoveNext()
			{
				bool result;
				try
				{
					int num = _003C_003E1__state;
					global::System.Threading.CancellationTokenSource cancellationTokenSource = default;
					int num2;
					global::Cysharp.Threading.Tasks.UniTask<bool>.Awaiter awaiter2 = default;
					bool flag = default;
					if (num != 0)
					{
						_003CctSource_003E5__2 = global::System.Threading.CancellationTokenSource.CreateLinkedTokenSource(_mysekaiCancellationToken, objectiveCancellationToken);
						cancellationTokenSource = _003CctSource_003E5__2;
						num2 = ((cancellationTokenSource != null) ? 1 : 0);
					}
					else
					{
						global::Cysharp.Threading.Tasks.UniTask<bool>.Awaiter awaiter = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						_003C_003E1__state = -1;
						awaiter2 = awaiter;
						flag = true;
						num2 = 2;
					}
					bool flag2 = default;
					bool flag4;
					global::System.Exception ex2;
					try
					{
						global::System.Threading.CancellationToken token;
						global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> subCharacters;
						NPCAvatarPresenter nPCAvatarPresenter;
						global::Cysharp.Threading.Tasks.UniTask<bool> task;
						global::Cysharp.Threading.Tasks.UniTask<bool>.Awaiter awaiter4;
						switch (num2)
						{
						case 1:
						{
							flag2 = (uint)num >> 31 != 0;
							token = cancellationTokenSource.Token;
							flag2 = (uint)num >> 31 != 0;
							token.ThrowIfCancellationRequested();
							flag2 = (uint)num >> 31 != 0;
							flag2 = (uint)num >> 31 != 0;
							global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> list = new global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter>();
							global::System.Collections.Generic.IReadOnlyList<global::Sekai.Mysekai.NPCAvatarPresenter> source = nearNpcs;
							global::System.Func<global::Sekai.Mysekai.NPCAvatarPresenter, bool> func = _003C_003Ec._003C_003E9__5_0;
							if (func == null)
							{
								_003C_003Ec CS_0024_003C_003E8__locals0 = _003C_003Ec._003C_003E9;
								flag2 = (uint)num >> 31 != 0;
								func = (NPCAvatarPresenter npc) => npc.CurrentStateType == NPCActionStateType.SomeCharacterCommunication;
								flag2 = (uint)num >> 31 != 0;
								_003C_003Ec._003C_003E9__5_0 = func;
								flag2 = (uint)num >> 31 != 0;
							}
							flag2 = (uint)num >> 31 != 0;
							if (!source.All(func))
							{
								global::System.Collections.Generic.IReadOnlyList<global::Sekai.Mysekai.NPCAvatarPresenter> source2 = nearNpcs;
								global::System.Func<global::Sekai.Mysekai.NPCAvatarPresenter, bool> func2 = _003C_003Ec._003C_003E9__5_1;
								if (func2 == null)
								{
									_003C_003Ec CS_0024_003C_003E8__locals1 = _003C_003Ec._003C_003E9;
									flag2 = (uint)num >> 31 != 0;
									func2 = (NPCAvatarPresenter npc) => npc.CurrentStateType != NPCActionStateType.SomeCharacterCommunication;
									flag2 = (uint)num >> 31 != 0;
									_003C_003Ec._003C_003E9__5_1 = func2;
									flag2 = (uint)num >> 31 != 0;
								}
								flag2 = (uint)num >> 31 != 0;
								global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.NPCAvatarPresenter> source3 = source2.Where(func2);
								flag2 = (uint)num >> 31 != 0;
								subCharacters = source3.ToList();
								goto IL_088d;
							}
							flag2 = (uint)num >> 31 != 0;
							flag2 = (uint)num >> 31 != 0;
							global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarSomeCharacterCommunicationGroup> list2 = new global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarSomeCharacterCommunicationGroup>();
							global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarSomeCharacterCommunicationGroup> communicationGroups = _communicationGroups;
							flag2 = (uint)num >> 31 != 0;
							flag2 = (uint)num >> 31 != 0;
							global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarSomeCharacterCommunicationGroup>.Enumerator enumerator = communicationGroups.GetEnumerator();
							try
							{
								while (enumerator.MoveNext())
								{
									NPCAvatarSomeCharacterCommunicationGroup current = enumerator.Current;
									if (!current.NPCAvatarPresenters.Any((NPCAvatarPresenter presenter) => presenter.CurrentStateType != NPCActionStateType.SomeCharacterCommunication) && current.NPCAvatarPresenters.Intersect(nearNpcs).Any())
									{
										list2.Add(current);
									}
								}
							}
							finally
							{
								if ((uint)num >> 31 << 31 == 0)
								{
									flag2 = (uint)num >> 31 != 0;
								}
								else
								{
									flag2 = (uint)num >> 31 != 0;
									enumerator.Dispose();
									flag2 = (uint)num >> 31 != 0;
								}
							}
							if (list2.Any())
							{
								flag2 = (uint)num >> 31 != 0;
								NPCAvatarSomeCharacterCommunicationGroup nPCAvatarSomeCharacterCommunicationGroup = list2.RandomPick();
								flag2 = (uint)num >> 31 != 0;
								global::System.Collections.Generic.IReadOnlyList<global::Sekai.Mysekai.NPCAvatarPresenter> nPCAvatarPresenters = nPCAvatarSomeCharacterCommunicationGroup.NPCAvatarPresenters;
								flag2 = (uint)num >> 31 != 0;
								subCharacters = nPCAvatarPresenters.ToList();
								global::System.Threading.CancellationTokenSource cancellationTokenSource2 = nPCAvatarSomeCharacterCommunicationGroup.CancellationTokenSource;
								flag2 = (uint)num >> 31 != 0;
								flag2 = (uint)num >> 31 != 0;
								cancellationTokenSource2.Cancel();
								goto IL_088d;
							}
							goto end_IL_00a6;
						}
						default:
							flag2 = (uint)num >> 31 != 0;
							throw new global::System.NullReferenceException();
						case 2:
							break;
							IL_088d:
							nPCAvatarPresenter = mainCharacter;
							flag2 = (uint)num >> 31 != 0;
							task = DoSomeCommunicationAsync(nPCAvatarPresenter, subCharacters, token);
							flag2 = (uint)num >> 31 != 0;
							if (task.Status != global::Cysharp.Threading.Tasks.UniTaskStatus.Pending)
							{
								global::Cysharp.Threading.Tasks.UniTask<bool>.Awaiter awaiter3 = new global::Cysharp.Threading.Tasks.UniTask<bool>.Awaiter(in task);
								flag = (uint)num >> 31 != 0;
								awaiter2 = awaiter3;
								break;
							}
							_003C_003E1__state = 0;
							_003C_003Eu__1 = new global::Cysharp.Threading.Tasks.UniTask<bool>.Awaiter(in task);
							flag2 = false;
							awaiter4 = new global::Cysharp.Threading.Tasks.UniTask<bool>.Awaiter(in task);
							flag2 = false;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter4, ref this);
							return;
						}
						flag2 = flag;
						result = awaiter2.GetResult();
						flag4 = flag;
						goto IL_0aff;
						end_IL_00a6:;
					}
					catch (global::System.Exception ex)
					{
						ex2 = ex;
						if (!flag2)
						{
							result = false;
							goto IL_0b74;
						}
						result = false;
						((global::System.IDisposable)_003CctSource_003E5__2)?.Dispose();
						goto IL_0b74;
					}
					bool flag3 = (uint)num >> 31 != 0;
					result = false;
					flag4 = flag3;
					goto IL_0aff;
					IL_0b74:
					if (ex2 != null)
					{
						throw ex2;
					}
					goto end_IL_0006;
					IL_0aff:
					if (flag4)
					{
						ex2 = null;
						((global::System.IDisposable)_003CctSource_003E5__2)?.Dispose();
						goto IL_0b74;
					}
					ex2 = null;
					goto IL_0b74;
					end_IL_0006:;
				}
				catch (global::System.Exception exception)
				{
					_003C_003E1__state = -2;
					_003CctSource_003E5__2 = null;
					_003C_003Et__builder.SetException(exception);
					return;
				}
				_003C_003E1__state = -2;
				_003CctSource_003E5__2 = null;
				_003C_003Et__builder.SetResult(result);
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			public void SetStateMachine(global::System.Runtime.CompilerServices.IAsyncStateMachine stateMachine)
			{
				_003C_003Et__builder.SetStateMachine(stateMachine);
			}
		}

		public static int WaitTimeAfterGathering = 15;

		private static global::System.Threading.CancellationToken _mysekaiCancellationToken;

		private static global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarSomeCharacterCommunicationGroup> _communicationGroups = new global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarSomeCharacterCommunicationGroup>();

		public static void Initialize(global::System.Threading.CancellationToken ct)
		{
			_mysekaiCancellationToken = ct;
			_communicationGroups = new global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarSomeCharacterCommunicationGroup>();
		}

		public static bool HasNearCharacter(global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> nearNPCs, int characterUnitId)
		{
			int count = nearNPCs.Count;
			nearNPCs.Clear();
			global::UnityEngine.Vector3 position = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.FindNPC(characterUnitId).Position;
			foreach (NPCAvatarPresenter nPC in global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.NPCList)
			{
				if (nPC.CharacterUnitId == characterUnitId || !nPC.CanExecuteSomeCharacterCommunicationSub())
				{
					continue;
				}
				global::UnityEngine.Vector3 position2 = nPC.Position;
				if (global::Sekai.ClientConfig.Mysekai.CharacterOverlapDistance < (float)global::System.Math.Sqrt((position2.z - position.z) * (position2.z - position.z) + ((position2.x - position.x) * (position2.x - position.x) + (position2.y - position.y) * (position2.y - position.y))))
				{
					float characterCommunicationDistance = global::Sekai.ClientConfig.Mysekai.CharacterCommunicationDistance;
					if ((float)global::System.Math.Sqrt((position2.z - position.z) * (position2.z - position.z) + ((position2.x - position.x) * (position2.x - position.x) + (position2.y - position.y) * (position2.y - position.y))) <= characterCommunicationDistance)
					{
						nearNPCs.Add(nPC);
					}
				}
			}
			return nearNPCs.Any();
		}

		[global::System.Runtime.CompilerServices.AsyncStateMachineAttribute(typeof(_003CExecuteAsync_003Ed__5))]
		public static global::Cysharp.Threading.Tasks.UniTask<bool> ExecuteAsync(global::System.Threading.CancellationToken objectiveCancellationToken, NPCAvatarPresenter mainCharacter, global::System.Collections.Generic.IReadOnlyList<global::Sekai.Mysekai.NPCAvatarPresenter> nearNpcs)
		{
			_003CExecuteAsync_003Ed__5 obj = new _003CExecuteAsync_003Ed__5
			{
				_003C_003E1__state = -1,
				objectiveCancellationToken = objectiveCancellationToken,
				nearNpcs = nearNpcs,
				mainCharacter = mainCharacter
			};
			obj.MoveNext();
			return ((global::Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder<bool>)obj._003C_003Et__builder).Task;
		}

		[global::System.Runtime.CompilerServices.AsyncStateMachineAttribute(typeof(_003CDoSomeCommunicationAsync_003Ed__6))]
		private static global::Cysharp.Threading.Tasks.UniTask<bool> DoSomeCommunicationAsync(NPCAvatarPresenter mainCharacter, global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> subCharacters, global::System.Threading.CancellationToken ct)
		{
			_003CDoSomeCommunicationAsync_003Ed__6 obj = new _003CDoSomeCommunicationAsync_003Ed__6
			{
				_003C_003E1__state = -1,
				mainCharacter = mainCharacter,
				subCharacters = subCharacters,
				ct = ct
			};
			obj.MoveNext();
			return ((global::Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder<bool>)obj._003C_003Et__builder).Task;
		}

		private static async global::Cysharp.Threading.Tasks.UniTask RotateCenter(global::System.Collections.Generic.ICollection<global::Sekai.Mysekai.NPCAvatarPresenter> characters, global::System.Threading.CancellationToken ct)
		{
			global::UnityEngine.Vector3 centerPosition = MysekaiTalkUtility.GetCenterPosition(characters);
			global::System.Collections.Generic.List<global::Cysharp.Threading.Tasks.UniTask> list = new global::System.Collections.Generic.List<global::Cysharp.Threading.Tasks.UniTask>();
			foreach (NPCAvatarPresenter character in characters)
			{
				global::UnityEngine.Vector3 forward = character.GetViewTransform().forward;
				global::UnityEngine.Vector3 position = character.Position;
				float num = global::UnityEngine.Vector3.SignedAngle(axis: global::UnityEngine.Vector3.up, from: forward, to: new global::UnityEngine.Vector3
				{
					x = centerPosition.x - position.x,
					y = centerPosition.y - position.y,
					z = centerPosition.z - position.z
				});
				list.Add(character.DoLookAtAsync(centerPosition, global::System.Math.Abs((!(num < 0f)) ? num : (num + 180f)) / 90f, ct, global::DG.Tweening.Ease.OutQuad));
			}
			await global::Cysharp.Threading.Tasks.UniTask.WhenAll(list);
		}

		private static void DissolveCharacters(global::System.Collections.Generic.ICollection<global::Sekai.Mysekai.NPCAvatarPresenter> characters)
		{
			foreach (NPCAvatarPresenter character in characters)
			{
				if (character.CurrentStateType == NPCActionStateType.SomeCharacterCommunication)
				{
					character.EndSomeCharacterCommunication();
					character.ForceUpdateRandomWalkBackObjective();
					character.SetCanInterruptTalkData(enable: true, NPCObjectiveType.RandomMove);
				}
			}
		}

		public static bool IsAnyCharacterExecuting(params NPCAvatarPresenter[] nearNPCs)
		{
			return _communicationGroups.Select((NPCAvatarSomeCharacterCommunicationGroup group) => group.NPCAvatarPresenters).ToArray().Any((global::System.Collections.Generic.IReadOnlyList<global::Sekai.Mysekai.NPCAvatarPresenter> communicatingCharacter) => communicatingCharacter.Intersect(nearNPCs).Any());
		}
	}
}
