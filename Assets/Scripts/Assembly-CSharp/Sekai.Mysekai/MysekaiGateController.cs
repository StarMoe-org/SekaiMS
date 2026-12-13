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
using Sekai.ApiData;
using Sekai.Extensions;
using Sekai.Mysekai.Multi;
using Sekai.Mysekai.Site;
using Sekai.Mysekai.Timeline;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class MysekaiGateController : global::System.IDisposable
	{
		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		internal sealed class _003C_003Ec__DisplayClass13_0
		{
			public int gatherMinCharacterUnitId;

			public global::System.Func<int, bool> _003C_003E9__1;

			public global::System.Func<int, bool> _003C_003E9__2;

			internal bool _003CPlaceCharactersForEntry_003Eb__1(int id)
			{
				return gatherMinCharacterUnitId != id;
			}

			internal bool _003CPlaceCharactersForEntry_003Eb__2(int id)
			{
				return gatherMinCharacterUnitId != id;
			}
		}

		[StructLayout((LayoutKind)3)]
		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private struct _003CPlaceCharactersForEntry_003Ed__13 : global::System.Runtime.CompilerServices.IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public global::Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public global::System.Collections.Generic.ICollection<int> unitIds;

			public MysekaiGateController _003C_003E4__this;

			public global::System.Threading.CancellationToken ct;

			public global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> placedCharacters;

			internal _003C_003Ec__DisplayClass13_0 _003C_003E8__1;

			internal int[] _003CgatherCharacterIds_003E5__2;

			internal global::System.Collections.Generic.IEnumerable<int> _003CrandomPositionCharacterIds_003E5__3;

			internal global::UnityEngine.Vector3 _003CtargetPos_003E5__4;

			internal global::Cysharp.Threading.Tasks.UniTask<global::Sekai.Mysekai.NPCAvatarPresenter>.Awaiter _003C_003Eu__1;

			internal global::System.Collections.Generic.IEnumerator<int> _003C_003E7__wrap4;

			internal global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> _003C_003E7__wrap5;

			internal global::Cysharp.Threading.Tasks.UniTask.Awaiter _003C_003Eu__2;

			public void MoveNext()
			{
				global::Cysharp.Threading.Tasks.UniTask<global::Sekai.Mysekai.NPCAvatarPresenter>.Awaiter awaiter5 = default;
				bool flag2 = default;
				global::System.Exception ex3 = default;
				global::System.Exception ex2 = default;
				global::System.Exception ex = default;
				bool flag7 = default;
				global::Cysharp.Threading.Tasks.UniTask<global::Sekai.Mysekai.NPCAvatarPresenter>.Awaiter awaiter7 = default;
				bool flag6 = default;
				bool flag5 = default;
				bool flag4 = default;
				bool flag3 = default;
				try
				{
					int num = _003C_003E1__state;
					MysekaiGateController mysekaiGateController = _003C_003E4__this;
					bool flag;
					if ((uint)num <= 5u)
					{
						switch (num)
						{
						case 2:
							break;
						case 3:
							flag = (uint)num >> 31 != 0;
							goto IL_0577;
						case 4:
							flag = (uint)num >> 31 != 0;
							goto IL_0577;
						default:
							goto IL_00e9;
						case 5:
							goto IL_0d44;
						case 1:
							goto IL_11f4;
						}
						flag = (uint)num >> 31 != 0;
						goto IL_0577;
					}
					_003C_003E8__1 = new _003C_003Ec__DisplayClass13_0();
					_003CgatherCharacterIds_003E5__2 = unitIds.OrderBy((int _) => global::System.Guid.NewGuid()).Take(UnityEngine.Random.Range(2, unitIds.Count + 1)).ToArray();
					_003C_003E8__1.gatherMinCharacterUnitId = _003CgatherCharacterIds_003E5__2.Min();
					_003CrandomPositionCharacterIds_003E5__3 = unitIds.Except(_003CgatherCharacterIds_003E5__2);
					global::Cysharp.Threading.Tasks.UniTask<global::Sekai.Mysekai.NPCAvatarPresenter> task = mysekaiGateController.PlaceCharacterAtRandomPosition(_003C_003E8__1.gatherMinCharacterUnitId, ct);
					global::Cysharp.Threading.Tasks.UniTask<global::Sekai.Mysekai.NPCAvatarPresenter>.Awaiter awaiter2;
					if (task.Status != global::Cysharp.Threading.Tasks.UniTaskStatus.Pending)
					{
						global::Cysharp.Threading.Tasks.UniTask<global::Sekai.Mysekai.NPCAvatarPresenter>.Awaiter awaiter = new global::Cysharp.Threading.Tasks.UniTask<global::Sekai.Mysekai.NPCAvatarPresenter>.Awaiter(in task);
						flag = (uint)num >> 31 != 0;
						awaiter2 = awaiter;
						goto IL_041d;
					}
					_003C_003E1__state = 0;
					_003C_003Eu__1 = new global::Cysharp.Threading.Tasks.UniTask<global::Sekai.Mysekai.NPCAvatarPresenter>.Awaiter(in task);
					global::Cysharp.Threading.Tasks.UniTask<global::Sekai.Mysekai.NPCAvatarPresenter>.Awaiter awaiter3 = new global::Cysharp.Threading.Tasks.UniTask<global::Sekai.Mysekai.NPCAvatarPresenter>.Awaiter(in task);
					_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter3, ref this);
					return;
					IL_11f4:
					global::Cysharp.Threading.Tasks.UniTask<global::Sekai.Mysekai.NPCAvatarPresenter>.Awaiter awaiter4 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					_003C_003E1__state = -1;
					awaiter5 = awaiter4;
					flag2 = true;
					int num2 = 1;
					goto IL_1235;
					IL_14d8:
					if (flag3)
					{
						_003C_003E7__wrap4?.Dispose();
					}
					if (ex != null)
					{
						throw ex;
					}
					_003C_003E7__wrap4 = null;
					goto end_IL_0006;
					IL_0ca7:
					int num3;
					if (ex2 == null)
					{
						_003C_003E7__wrap4 = null;
						_003C_003E7__wrap4 = _003CrandomPositionCharacterIds_003E5__3.GetEnumerator();
						if (num == 5)
						{
							goto IL_0d44;
						}
						flag4 = flag;
						num3 = 0;
						goto IL_0d85;
					}
					throw ex2;
					IL_10b2:
					if (ex3 != null)
					{
						throw ex3;
					}
					_003C_003E7__wrap4 = null;
					goto end_IL_0006;
					IL_0d85:
					try
					{
						switch (num3)
						{
						default:
						{
							global::System.Collections.Generic.IEnumerator<int> enumerator = _003C_003E7__wrap4;
							flag5 = flag4;
							flag5 = flag4;
							if (!enumerator.MoveNext())
							{
								break;
							}
							global::System.Collections.Generic.IEnumerator<int> enumerator2 = _003C_003E7__wrap4;
							flag5 = flag4;
							flag5 = flag4;
							int current = enumerator2.Current;
							_003C_003E7__wrap5 = placedCharacters;
							flag5 = flag4;
							flag5 = flag4;
							global::System.Threading.CancellationToken cancellationToken = ct;
							flag5 = flag4;
							global::Cysharp.Threading.Tasks.UniTask<global::Sekai.Mysekai.NPCAvatarPresenter> task2 = mysekaiGateController.PlaceCharacterAtRandomPosition(current, cancellationToken);
							flag5 = flag4;
							flag5 = flag4;
							if (task2.Status != global::Cysharp.Threading.Tasks.UniTaskStatus.Pending)
							{
								global::Cysharp.Threading.Tasks.UniTask<global::Sekai.Mysekai.NPCAvatarPresenter>.Awaiter awaiter6 = new global::Cysharp.Threading.Tasks.UniTask<global::Sekai.Mysekai.NPCAvatarPresenter>.Awaiter(in task2);
								flag6 = flag4;
								awaiter7 = awaiter6;
								goto case 1;
							}
							_003C_003E1__state = 5;
							_003C_003Eu__1 = new global::Cysharp.Threading.Tasks.UniTask<global::Sekai.Mysekai.NPCAvatarPresenter>.Awaiter(in task2);
							flag5 = false;
							global::Cysharp.Threading.Tasks.UniTask<global::Sekai.Mysekai.NPCAvatarPresenter>.Awaiter awaiter8 = new global::Cysharp.Threading.Tasks.UniTask<global::Sekai.Mysekai.NPCAvatarPresenter>.Awaiter(in task2);
							flag5 = false;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter8, ref this);
							return;
						}
						case 1:
						{
							flag5 = flag6;
							NPCAvatarPresenter result = awaiter7.GetResult();
							flag5 = flag6;
							global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> list = _003C_003E7__wrap5;
							flag5 = flag6;
							mysekaiGateController.AddPlacedCharacter(list, result);
							_003C_003E7__wrap5 = null;
							flag5 = flag6;
							flag4 = flag6;
							goto default;
						}
						}
					}
					catch (global::System.Exception ex4)
					{
						ex3 = ex4;
						if (flag5)
						{
							goto IL_107b;
						}
						goto IL_10b2;
					}
					if (flag4)
					{
						ex3 = null;
						goto IL_107b;
					}
					ex3 = null;
					goto IL_10b2;
					IL_0577:
					try
					{
						global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter9;
						global::Cysharp.Threading.Tasks.UniTask<global::Sekai.Mysekai.NPCAvatarPresenter>.Awaiter awaiter10;
						if (num != 2)
						{
							if (num != 3)
							{
								if (num != 4)
								{
									goto IL_06d9;
								}
								awaiter9 = _003C_003Eu__2;
								_003C_003Eu__2 = default;
								_003C_003E1__state = -1;
								flag = true;
								num = -1;
								goto IL_0bd3;
							}
							awaiter10 = _003C_003Eu__1;
							_003C_003Eu__1 = default;
							_003C_003E1__state = -1;
							flag = true;
							num = -1;
							goto IL_0a7a;
						}
						global::Cysharp.Threading.Tasks.UniTask<global::Sekai.Mysekai.NPCAvatarPresenter>.Awaiter awaiter11 = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						_003C_003E1__state = -1;
						flag = true;
						num = -1;
						goto IL_0679;
						IL_0bd3:
						awaiter9.GetResult();
						goto IL_06d9;
						IL_0a7a:
						mysekaiGateController.AddPlacedCharacter(character: awaiter10.GetResult(), placedCharacters: _003C_003E7__wrap5);
						_003C_003E7__wrap5 = null;
						global::Cysharp.Threading.Tasks.UniTask task3 = global::Cysharp.Threading.Tasks.UniTask.Yield(ct);
						if (task3.Status != global::Cysharp.Threading.Tasks.UniTaskStatus.Pending)
						{
							awaiter9 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task3);
							goto IL_0bd3;
						}
						_003C_003E1__state = 4;
						_003C_003Eu__2 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task3);
						flag = false;
						num = 4;
						global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter12 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task3);
						flag = false;
						num = 4;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter12, ref this);
						return;
						IL_0679:
						mysekaiGateController.AddPlacedCharacter(character: awaiter11.GetResult(), placedCharacters: _003C_003E7__wrap5);
						_003C_003E7__wrap5 = null;
						IL_06d9:
						if (_003C_003E7__wrap4.MoveNext())
						{
							int current2 = _003C_003E7__wrap4.Current;
							float characterOverlapDistance = global::Sekai.ClientConfig.Mysekai.CharacterOverlapDistance;
							float tILE_SCALE = MysekaiConstants.TILE_SCALE;
							float characterCommunicationDistance = global::Sekai.ClientConfig.Mysekai.CharacterCommunicationDistance;
							global::UnityEngine.Vector3 notPlacedFloorInTargetRange = global::Sekai.Mysekai.Site.SiteManager.Instance.GetSite(global::Sekai.MysekaiSiteType.home_site).SiteModel.GetNotPlacedFloorInTargetRange(_003CtargetPos_003E5__4, global::Sekai.MysekaiSiteType.home_site, characterOverlapDistance + tILE_SCALE, characterCommunicationDistance);
							_003C_003E7__wrap5 = placedCharacters;
							if (notPlacedFloorInTargetRange.z * notPlacedFloorInTargetRange.z + (notPlacedFloorInTargetRange.x * notPlacedFloorInTargetRange.x + notPlacedFloorInTargetRange.y * notPlacedFloorInTargetRange.y) < 9.9999994E-11f)
							{
								global::Cysharp.Threading.Tasks.UniTask<global::Sekai.Mysekai.NPCAvatarPresenter> task4 = mysekaiGateController.PlaceCharacterAtRandomPosition(current2, ct);
								if (task4.Status != global::Cysharp.Threading.Tasks.UniTaskStatus.Pending)
								{
									awaiter11 = new global::Cysharp.Threading.Tasks.UniTask<global::Sekai.Mysekai.NPCAvatarPresenter>.Awaiter(in task4);
									goto IL_0679;
								}
								_003C_003E1__state = 2;
								_003C_003Eu__1 = new global::Cysharp.Threading.Tasks.UniTask<global::Sekai.Mysekai.NPCAvatarPresenter>.Awaiter(in task4);
								flag = false;
								num = 2;
								global::Cysharp.Threading.Tasks.UniTask<global::Sekai.Mysekai.NPCAvatarPresenter>.Awaiter awaiter13 = new global::Cysharp.Threading.Tasks.UniTask<global::Sekai.Mysekai.NPCAvatarPresenter>.Awaiter(in task4);
								flag = false;
								num = 2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter13, ref this);
								return;
							}
							global::Cysharp.Threading.Tasks.UniTask<global::Sekai.Mysekai.NPCAvatarPresenter> task5 = mysekaiGateController.PlaceCharacterAtPosition(current2, notPlacedFloorInTargetRange, ct);
							if (task5.Status != global::Cysharp.Threading.Tasks.UniTaskStatus.Pending)
							{
								awaiter10 = new global::Cysharp.Threading.Tasks.UniTask<global::Sekai.Mysekai.NPCAvatarPresenter>.Awaiter(in task5);
								goto IL_0a7a;
							}
							_003C_003E1__state = 3;
							_003C_003Eu__1 = new global::Cysharp.Threading.Tasks.UniTask<global::Sekai.Mysekai.NPCAvatarPresenter>.Awaiter(in task5);
							flag = false;
							num = 3;
							global::Cysharp.Threading.Tasks.UniTask<global::Sekai.Mysekai.NPCAvatarPresenter>.Awaiter awaiter14 = new global::Cysharp.Threading.Tasks.UniTask<global::Sekai.Mysekai.NPCAvatarPresenter>.Awaiter(in task5);
							flag = false;
							num = 3;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter14, ref this);
							return;
						}
					}
					catch (global::System.Exception ex5)
					{
						ex2 = ex5;
						if (flag)
						{
							goto IL_0c6a;
						}
						goto IL_0ca7;
					}
					if (flag)
					{
						ex2 = null;
						goto IL_0c6a;
					}
					ex2 = null;
					goto IL_0ca7;
					IL_1235:
					try
					{
						switch (num2)
						{
						default:
						{
							global::System.Collections.Generic.IEnumerator<int> enumerator3 = _003C_003E7__wrap4;
							flag3 = flag7;
							flag3 = flag7;
							if (!enumerator3.MoveNext())
							{
								break;
							}
							global::System.Collections.Generic.IEnumerator<int> enumerator4 = _003C_003E7__wrap4;
							flag3 = flag7;
							flag3 = flag7;
							int current3 = enumerator4.Current;
							_003C_003E7__wrap5 = placedCharacters;
							flag3 = flag7;
							flag3 = flag7;
							global::System.Threading.CancellationToken cancellationToken2 = ct;
							flag3 = flag7;
							global::Cysharp.Threading.Tasks.UniTask<global::Sekai.Mysekai.NPCAvatarPresenter> task6 = mysekaiGateController.PlaceCharacterAtRandomPosition(current3, cancellationToken2);
							flag3 = flag7;
							flag3 = flag7;
							if (task6.Status != global::Cysharp.Threading.Tasks.UniTaskStatus.Pending)
							{
								global::Cysharp.Threading.Tasks.UniTask<global::Sekai.Mysekai.NPCAvatarPresenter>.Awaiter awaiter15 = new global::Cysharp.Threading.Tasks.UniTask<global::Sekai.Mysekai.NPCAvatarPresenter>.Awaiter(in task6);
								flag2 = flag7;
								awaiter5 = awaiter15;
								goto case 1;
							}
							_003C_003E1__state = 1;
							_003C_003Eu__1 = new global::Cysharp.Threading.Tasks.UniTask<global::Sekai.Mysekai.NPCAvatarPresenter>.Awaiter(in task6);
							flag3 = false;
							global::Cysharp.Threading.Tasks.UniTask<global::Sekai.Mysekai.NPCAvatarPresenter>.Awaiter awaiter16 = new global::Cysharp.Threading.Tasks.UniTask<global::Sekai.Mysekai.NPCAvatarPresenter>.Awaiter(in task6);
							flag3 = false;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter16, ref this);
							return;
						}
						case 1:
						{
							flag3 = flag2;
							NPCAvatarPresenter result2 = awaiter5.GetResult();
							flag3 = flag2;
							global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> list2 = _003C_003E7__wrap5;
							flag3 = flag2;
							mysekaiGateController.AddPlacedCharacter(list2, result2);
							_003C_003E7__wrap5 = null;
							flag3 = flag2;
							flag7 = flag2;
							goto default;
						}
						}
					}
					catch (global::System.Exception ex6)
					{
						ex = ex6;
						goto IL_14d8;
					}
					flag3 = flag7;
					ex = null;
					goto IL_14d8;
					IL_00e9:
					awaiter2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					_003C_003E1__state = -1;
					num = -1;
					flag = true;
					IL_041d:
					NPCAvatarPresenter result3 = awaiter2.GetResult();
					mysekaiGateController.AddPlacedCharacter(placedCharacters, result3);
					if (result3 != null)
					{
						global::UnityEngine.Vector3 position = result3.Position;
						_003C_003Ec__DisplayClass13_0 CS_0024_003C_003E8__locals1 = _003C_003E8__1;
						_003CtargetPos_003E5__4 = position;
						_003C_003E7__wrap4 = _003CgatherCharacterIds_003E5__2.Where((int id) => CS_0024_003C_003E8__locals1.gatherMinCharacterUnitId != id).GetEnumerator();
						goto IL_0577;
					}
					Sekai.Mysekai.MysekaiGateController._003C_003Ec__DisplayClass13_0 _003C_003E8__1Capture = _003C_003E8__1;
					_003C_003E7__wrap4 = global::System.Linq.Enumerable.Where(unitIds, (int id) => _003C_003E8__1Capture.gatherMinCharacterUnitId != id).GetEnumerator();
					if (num == 1)
					{
						goto IL_11f4;
					}
					flag7 = flag;
					num2 = 0;
					goto IL_1235;
					IL_0c6a:
					_003C_003E7__wrap4?.Dispose();
					goto IL_0ca7;
					IL_0d44:
					global::Cysharp.Threading.Tasks.UniTask<global::Sekai.Mysekai.NPCAvatarPresenter>.Awaiter awaiter17 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					_003C_003E1__state = -1;
					awaiter7 = awaiter17;
					flag6 = true;
					num3 = 1;
					goto IL_0d85;
					IL_107b:
					_003C_003E7__wrap4?.Dispose();
					goto IL_10b2;
					end_IL_0006:;
				}
				catch (global::System.Exception exception)
				{
					_003C_003E1__state = -2;
					_003C_003E8__1 = null;
					_003CgatherCharacterIds_003E5__2 = null;
					_003CrandomPositionCharacterIds_003E5__3 = null;
					_003C_003Et__builder.SetException(exception);
					return;
				}
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003CgatherCharacterIds_003E5__2 = null;
				_003CrandomPositionCharacterIds_003E5__3 = null;
				_003C_003Et__builder.SetResult();
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			public void SetStateMachine(global::System.Runtime.CompilerServices.IAsyncStateMachine stateMachine)
			{
				_003C_003Et__builder.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private struct _003CSetupNPC_003Ed__25 : global::System.Runtime.CompilerServices.IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public global::Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

			public global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiGateCharacter> userCharacters;

			public MysekaiGateController _003C_003E4__this;

			public global::System.Threading.CancellationToken ct;

			internal global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiGateCharacter>.Enumerator _003C_003E7__wrap1;

			internal global::Sekai.ApiData.UserMysekaiGateCharacter _003CuserCharacter_003E5__3;

			internal int[] _003C_003E7__wrap3;

			internal int _003C_003E7__wrap4;

			internal global::Cysharp.Threading.Tasks.UniTask<bool>.Awaiter _003C_003Eu__1;

			public void MoveNext()
			{
				bool flag3 = default;
				bool flag4 = default;
				global::System.Exception ex = default;
				bool flag5 = default;
				long num3;
				try
				{
					int num = _003C_003E1__state;
					MysekaiGateController mysekaiGateController = _003C_003E4__this;
					global::Cysharp.Threading.Tasks.UniTask<bool>.Awaiter awaiter2 = default;
					bool flag = default;
					int num2;
					if (num == 0)
					{
						global::Cysharp.Threading.Tasks.UniTask<bool>.Awaiter awaiter = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						_003C_003E1__state = -1;
						awaiter2 = awaiter;
						flag = true;
						num2 = 1;
						goto IL_01a7;
					}
					flag3 = default;
					if (!(global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.UserId != global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room.MysekaiOwnerId))
					{
						_003C_003E7__wrap1 = userCharacters.GetEnumerator();
						bool flag2 = (uint)num >> 31 != 0;
						num2 = 0;
						flag3 = flag2;
						goto IL_01a7;
					}
					goto end_IL_0006;
					IL_0703:
					if (ex == null)
					{
						goto IL_0791;
					}
					throw ex;
					IL_0694:
					if (!flag4)
					{
						ex = null;
						num3 = 4L;
						goto IL_0703;
					}
					ex = null;
					num3 = 4L;
					IL_06f2:
					_003C_003E7__wrap1.Dispose();
					goto IL_0703;
					IL_01a7:
					try
					{
						int num5;
						int[] array;
						int num6;
						int num7;
						int characterUnitId;
						global::Cysharp.Threading.Tasks.UniTask<bool> task;
						global::Cysharp.Threading.Tasks.UniTask<bool>.Awaiter awaiter4;
						switch (num2)
						{
						case 1:
						{
							flag5 = flag;
							if (awaiter2.GetResult())
							{
								break;
							}
							int num4 = _003C_003E7__wrap4;
							_003C_003E7__wrap4 = num4 + 1;
							num5 = num4 + 1;
							flag5 = flag;
							goto IL_0233;
						}
						default:
							{
								flag5 = flag3;
								if (_003C_003E7__wrap1.MoveNext())
								{
									_003CuserCharacter_003E5__3 = ((global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiGateCharacter>.Enumerator)_003C_003E7__wrap1).Current;
									flag5 = flag3;
									flag5 = flag3;
									global::Sekai.ApiData.UserMysekaiGateCharacter gateCharacter = _003CuserCharacter_003E5__3;
									flag5 = flag3;
									int[] characterUnitIds = mysekaiGateController.GetCharacterUnitIds(gateCharacter);
									flag5 = flag3;
									if (characterUnitIds.IsNullOrEmpty())
									{
										flag4 = flag3;
										goto IL_0694;
									}
									_003C_003E7__wrap3 = characterUnitIds;
									flag5 = flag3;
									_003C_003E7__wrap4 = 0;
									num5 = 0;
									flag5 = flag3;
									goto IL_0233;
								}
								goto end_IL_01a7;
							}
							IL_0233:
							if (num5 >= _003C_003E7__wrap3.Length)
							{
								_003C_003E7__wrap3 = null;
								_003CuserCharacter_003E5__3 = null;
								flag3 = flag5;
								goto default;
							}
							array = _003C_003E7__wrap3;
							num6 = _003C_003E7__wrap4;
							num7 = array.Length;
							characterUnitId = array[num6];
							global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayNPCController>.Instance.CreateNPC(characterUnitId, 1, _003CuserCharacter_003E5__3.visitCount);
							task = global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.IsExistNPC(characterUnitId), global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, ct).SuppressCancellationThrow();
							if (task.Status != global::Cysharp.Threading.Tasks.UniTaskStatus.Pending)
							{
								global::Cysharp.Threading.Tasks.UniTask<bool>.Awaiter awaiter3 = new global::Cysharp.Threading.Tasks.UniTask<bool>.Awaiter(in task);
								flag = flag5;
								awaiter2 = awaiter3;
								goto case 1;
							}
							_003C_003E1__state = 0;
							_003C_003Eu__1 = new global::Cysharp.Threading.Tasks.UniTask<bool>.Awaiter(in task);
							flag5 = false;
							awaiter4 = new global::Cysharp.Threading.Tasks.UniTask<bool>.Awaiter(in task);
							flag5 = false;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter4, ref this);
							num3 = 12L;
							goto IL_0791;
						}
						flag4 = flag;
						goto IL_0694;
						end_IL_01a7:;
					}
					catch (global::System.Exception ex2)
					{
						ex = ex2;
						if (!flag5)
						{
							num3 = 0L;
							goto IL_0703;
						}
						num3 = 0L;
						goto IL_06f2;
					}
					if (flag3)
					{
						ex = null;
						num3 = 14L;
						goto IL_06f2;
					}
					ex = null;
					num3 = 14L;
					goto IL_0703;
					end_IL_0006:;
				}
				catch (global::System.Exception exception)
				{
					_003C_003E1__state = -2;
					_003C_003Et__builder.SetException(exception);
					return;
				}
				bool result = false;
				goto IL_086f;
				IL_0791:
				if ((int)(((ulong)num3 >> 1) & 0x7FFFFFFFL) != 7)
				{
					if ((int)(((ulong)num3 >> 1) & 0x7FFFFFFFL) == 2)
					{
						result = false;
						goto IL_086f;
					}
					if ((int)(((ulong)num3 >> 1) & 0x7FFFFFFFL) != 0)
					{
						return;
					}
				}
				_003C_003E7__wrap1 = default;
				result = true;
				IL_086f:
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetResult(result);
				return;
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			public void SetStateMachine(global::System.Runtime.CompilerServices.IAsyncStateMachine stateMachine)
			{
				_003C_003Et__builder.SetStateMachine(stateMachine);
			}
		}

		private const string GATE_STAY_EFFECT = "fx_fixture_home_gate_stay";

		private bool _isOccurredCameFirstTime;

		public static bool IsVisitingCharacterFromGate { get; private set; }

		public MysekaiGateController()
		{
			IsVisitingCharacterFromGate = false;
		}

		public async global::Cysharp.Threading.Tasks.UniTask SetupNpcVisitingAsync(bool visitingFromGate, global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiGateCharacter> userMysekaiGateCharacters, global::System.Threading.CancellationToken ct, global::System.Action onCameFirstTime = null, bool hasReturnedFromOtherRoom = false)
		{
			if (userMysekaiGateCharacters.IsNullOrEmpty() || ct.IsCancellationRequested)
			{
				return;
			}
			bool flag = visitingFromGate;
			global::System.Threading.CancellationToken ct2 = ct;
			if (!flag)
			{
				await SetupNPCVisiting(userMysekaiGateCharacters, ct2, onCameFirstTime);
			}
			else
			{
				await ShowCharacterFromGate(userMysekaiGateCharacters, ct2);
			}
			if (global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.NPCList.IsNullOrEmpty())
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "NPCがいない状態で挨拶設定を試みています");
			}
			else
			{
				if (!hasReturnedFromOtherRoom)
				{
					return;
				}
				foreach (NPCAvatarPresenter nPC in global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.NPCList)
				{
					nPC.SetCompleteFirstTalk();
				}
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask SetupNPCVisiting(global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiGateCharacter> userMysekaiGateCharacters, global::System.Threading.CancellationToken ct, global::System.Action onCameFirstTime = null)
		{
			if (await SetupNPC(userMysekaiGateCharacters, ct) && !(await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.NPCList.Any(), global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, ct).SuppressCancellationThrow()))
			{
				int[] unitIds = MysekaiUtility.GetCharacterUnitIdsFromCharacterGroupIds(userMysekaiGateCharacters.Select((global::Sekai.ApiData.UserMysekaiGateCharacter character) => character.mysekaiGameCharacterUnitGroupId).ToArray()).ToArray();
				await AppearCharacterRandomPositions(unitIds, ct);
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room.SendNpcSpawnFlagsPayload(unitIds, npcSpawnFlag: true);
				if (!_isOccurredCameFirstTime)
				{
					_isOccurredCameFirstTime = true;
					onCameFirstTime?.Invoke();
				}
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask<bool> TryShowCharacterGoToGateAsync(global::System.Threading.CancellationToken ct)
		{
			bool result;
			if (global::Sekai.Mysekai.Site.SiteManager.Instance.CurrentSiteType == global::Sekai.MysekaiSiteType.home_site)
			{
				global::Cysharp.Threading.Tasks.UniTask uniTask = global::Cysharp.Threading.Tasks.UniTask.WaitWhile(() =>
				{
					GameStateManager instance = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.GameStateManager>.Instance;
					if (instance is null)
					{
						throw new global::System.NullReferenceException();
					}
					return instance.CurrentType == GameStateType.Edit;
				}, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, ct);
				global::Cysharp.Threading.Tasks.UniTask uniTask2 = global::Cysharp.Threading.Tasks.UniTask.WaitWhile(() => global::Sekai.ScreenManager.Instance.GetCurrentUIScreenType() != global::Sekai.MenuScreenType.MysekaiHome, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, ct);
				await global::Cysharp.Threading.Tasks.UniTask.WhenAll(uniTask, uniTask2);
				FixtureController gateFixture = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetGateFixture();
				NPCAvatarPresenter targetCharacter = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.NPCList.RandomPick();
				global::UnityEngine.Camera viewCamera = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.FieldCamera.ViewCamera;
				global::Sekai.ApiData.MasterMysekaiCutScene masterMysekaiCutScene = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiCutScene(targetCharacter.CharacterUnitId, global::Sekai.MysekaiCutSceneConditionType.mysekai_character_talk_character_leave_game_character_unit_id);
				if (masterMysekaiCutScene != null)
				{
					await CutSceneExecutor.PlayAsync(new int[1] { targetCharacter.CharacterUnitId }, masterMysekaiCutScene.id, gateFixture.ViewObject.transform, useAlreadyExistCharacter: true, viewCamera, hidePlayer: false, showUI: true, () =>
					{
						return this.OnStartCutSceneAsync(targetCharacter);
					}, OnEndCutSceneAsync);
					result = true;
				}
				else
				{
					await OnEndCutSceneAsync();
					result = false;
				}
			}
			else
			{
				result = false;
			}
			return result;
		}

		private global::Cysharp.Threading.Tasks.UniTask OnStartCutSceneAsync(NPCAvatarPresenter targetCharacter)
		{
			foreach (NPCAvatarPresenter item in global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.NPCList.Where((NPCAvatarPresenter npc) => npc != targetCharacter))
			{
				item.HideAndCancelObjective();
			}
			return global::Cysharp.Threading.Tasks.UniTask.CompletedTask;
		}

		private global::Cysharp.Threading.Tasks.UniTask OnEndCutSceneAsync()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room.SendNpcSpawnFlagsPayload(global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.NPCList.Select((NPCAvatarPresenter npc) => npc.CharacterUnitId).ToArray(), npcSpawnFlag: false, showsEffect: false);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room.DestroySpawnedNetworkNPCObject();
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Timeline.FixtureTimelineDataStore>.Instance.ClearNpcFixtureTimelineAll();
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.DisposeNPCAll();
			return global::Cysharp.Threading.Tasks.UniTask.CompletedTask;
		}

		private async global::Cysharp.Threading.Tasks.UniTask AppearCharacterRandomPositions(global::System.Collections.Generic.ICollection<int> unitIds, global::System.Threading.CancellationToken ct)
		{
			global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> placedCharacters = new global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter>();
			try
			{
				await PlaceCharactersForEntry(unitIds, placedCharacters, ct);
				StartPlacedCharacterActions(placedCharacters);
			}
			finally
			{
				WakeRemainingEntryStandbyCharacters(placedCharacters);
			}
		}

		[global::System.Runtime.CompilerServices.AsyncStateMachineAttribute(typeof(_003CPlaceCharactersForEntry_003Ed__13))]
		private global::Cysharp.Threading.Tasks.UniTask PlaceCharactersForEntry(global::System.Collections.Generic.ICollection<int> unitIds, global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> placedCharacters, global::System.Threading.CancellationToken ct)
		{
			_003CPlaceCharactersForEntry_003Ed__13 obj = new _003CPlaceCharactersForEntry_003Ed__13
			{
				_003C_003E1__state = -1,
				unitIds = unitIds,
				_003C_003E4__this = this,
				ct = ct,
				placedCharacters = placedCharacters
			};
			obj.MoveNext();
			return ((global::Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder)obj._003C_003Et__builder).Task;
		}

		private void AddPlacedCharacter(global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> placedCharacters, NPCAvatarPresenter character)
		{
			if (character != null)
			{
				placedCharacters.Add(character);
			}
		}

		private void StartPlacedCharacterActions(global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> placedCharacters)
		{
			global::System.Collections.Generic.HashSet<int> shownCharacterUnitIds = new global::System.Collections.Generic.HashSet<int>();
			foreach (NPCAvatarPresenter placedCharacter in placedCharacters)
			{
				if (!placedCharacter.IsEntryStandby)
				{
					continue;
				}
				NPCObjectivePlan nPCObjectivePlan = placedCharacter.TryDecideObjectivePlan();
				ShowForEntryOnce(placedCharacter, shownCharacterUnitIds);
				if (IsActionPointPlaceablePlan(nPCObjectivePlan))
				{
					PlaceAtActionPoint(placedCharacter, nPCObjectivePlan);
					foreach (NPCAvatarPresenter nPCAvatarCharacter in nPCObjectivePlan.TalkData.NPCAvatarCharacters)
					{
						if (nPCAvatarCharacter != null && nPCAvatarCharacter.CharacterUnitId != placedCharacter.CharacterUnitId && nPCAvatarCharacter.IsEntryStandby)
						{
							ShowForEntryOnce(nPCAvatarCharacter, shownCharacterUnitIds);
							PlaceAtActionPoint(nPCAvatarCharacter, nPCObjectivePlan);
						}
					}
					placedCharacter.StartWithPlan(nPCObjectivePlan);
				}
				else
				{
					placedCharacter.StartWithPlan(nPCObjectivePlan);
				}
			}
		}

		private bool IsActionPointPlaceablePlan(NPCObjectivePlan plan)
		{
			if (plan != null)
			{
				if (plan.TargetFixture == null)
				{
					return false;
				}
				NPCAvatarAITalkData talkData = plan.TalkData;
				if (talkData == null)
				{
					return false;
				}
				if (talkData.NPCAvatarCharacters == null)
				{
					return false;
				}
				return plan.ActionPointPosition.HasValue;
			}
			return false;
		}

		private void ShowForEntryOnce(NPCAvatarPresenter character, global::System.Collections.Generic.HashSet<int> shownCharacterUnitIds)
		{
			if (shownCharacterUnitIds.Add(character.CharacterUnitId))
			{
				character.Show();
			}
		}

		private void PlaceAtActionPoint(NPCAvatarPresenter character, NPCObjectivePlan plan)
		{
			global::UnityEngine.Vector3? vector = character.GetActionPointPositionFromTalkData(talkData: plan.TalkData, fixture: plan.TargetFixture);
			if (vector.HasValue)
			{
				character.ForceSetPosition(vector.Value);
				if (character.TryGetActionPointStartLocRotationY(plan.TargetFixture, plan.TalkData, out var rotationY))
				{
					character.SetLocalRotation(global::UnityEngine.Quaternion.Euler(0f, rotationY, 0f));
				}
			}
		}

		private void WakeRemainingEntryStandbyCharacters(global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> placedCharacters)
		{
			foreach (NPCAvatarPresenter placedCharacter in placedCharacters)
			{
				if (placedCharacter != null && placedCharacter.IsEntryStandby && !placedCharacter.IsDisposed())
				{
					placedCharacter.Show();
					placedCharacter.StartWithPlan(null);
				}
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask<global::Sekai.Mysekai.NPCAvatarPresenter> PlaceCharacterAtRandomPosition(int characterId, global::System.Threading.CancellationToken ct)
		{
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.IsExistNPC(characterId), global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, ct);
			NPCAvatarPresenter character = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.FindNPC(characterId);
			NPCAvatarPresenter result;
			if (character != null)
			{
				ISiteController site = global::Sekai.Mysekai.Site.SiteManager.Instance.GetSite(global::Sekai.MysekaiSiteType.home_site);
				if (site == null)
				{
					result = null;
				}
				else
				{
					site.SiteModel.UpdateWalkableGridPositionList();
					global::UnityEngine.Vector3 randomPosition = GetRandomPosition(site);
					await global::Cysharp.Threading.Tasks.UniTask.WaitWhile(() => !character.IsInitialized(), global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, ct);
					PlaceCharacterForEntry(character, randomPosition);
					result = character;
				}
			}
			else
			{
				result = null;
			}
			return result;
		}

		private void PlaceCharacterForEntry(NPCAvatarPresenter character, global::UnityEngine.Vector3 position)
		{
			character.EnterEntryStandby();
			character.ForceSetPosition(position);
		}

		private global::UnityEngine.Vector3 GetRandomPosition(ISiteController siteController)
		{
			global::System.Collections.Generic.List<global::Sekai.Mysekai.GridPosition> walkableGridPositionList = siteController.SiteModel.WalkableGridPositionList;
			float z;
			float y2;
			float x2;
			if (walkableGridPositionList.Any())
			{
				global::UnityEngine.Vector3 vector = walkableGridPositionList.RandomPick().ToFieldPosition().ToVector3();
				float x = vector.x;
				float y = vector.y;
				z = vector.z;
				y2 = y;
				x2 = x;
			}
			else
			{
				x2 = global::UnityEngine.Vector3.zero.x;
				y2 = global::UnityEngine.Vector3.zero.y;
				z = global::UnityEngine.Vector3.zero.z;
			}
			return new global::UnityEngine.Vector3
			{
				x = x2,
				y = y2,
				z = z
			};
		}

		private async global::Cysharp.Threading.Tasks.UniTask<global::Sekai.Mysekai.NPCAvatarPresenter> PlaceCharacterAtPosition(int characterId, global::UnityEngine.Vector3 position, global::System.Threading.CancellationToken ct)
		{
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.IsExistNPC(characterId), global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, ct);
			NPCAvatarPresenter character = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.FindNPC(characterId);
			NPCAvatarPresenter result;
			if (character != null)
			{
				await global::Cysharp.Threading.Tasks.UniTask.WaitWhile(() => !character.IsInitialized(), global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, ct);
				PlaceCharacterForEntry(character, position);
				result = character;
			}
			else
			{
				result = null;
			}
			return result;
		}

		private async global::Cysharp.Threading.Tasks.UniTask<bool> TryRestorePositions(global::System.Collections.Generic.ICollection<int> unitIds, global::System.Threading.CancellationToken ct)
		{
			MysekaiCharacterPositionCacheData data = MysekaiCharacterPositionCacheData.LoadFromStorage();
			bool result;
			if (data != null)
			{
				foreach (int unitId in unitIds)
				{
					await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.IsExistNPC(unitId), global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, ct);
					NPCAvatarPresenter nPCAvatarPresenter = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.FindNPC(unitId);
					if (nPCAvatarPresenter != null && data.CharacterPositionData.TryGetValue(unitId, out var value))
					{
						nPCAvatarPresenter.ForceSetPosition(value);
						nPCAvatarPresenter.Show();
					}
				}
				result = true;
			}
			else
			{
				result = false;
			}
			return result;
		}

		[global::System.Runtime.CompilerServices.AsyncStateMachineAttribute(typeof(_003CSetupNPC_003Ed__25))]
		private global::Cysharp.Threading.Tasks.UniTask<bool> SetupNPC(global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiGateCharacter> userCharacters, global::System.Threading.CancellationToken ct)
		{
			_003CSetupNPC_003Ed__25 obj = new _003CSetupNPC_003Ed__25
			{
				_003C_003E1__state = -1,
				userCharacters = userCharacters,
				_003C_003E4__this = this,
				ct = ct
			};
			obj.MoveNext();
			return ((global::Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder<bool>)obj._003C_003Et__builder).Task;
		}

		private int[] GetCharacterUnitIds(global::Sekai.ApiData.UserMysekaiGateCharacter gateCharacter)
		{
			return MysekaiUtility.GetCharacterUnitIdsFromCharacterGroupId(gateCharacter.mysekaiGameCharacterUnitGroupId).ToList().ToArray();
		}

		private async global::Cysharp.Threading.Tasks.UniTask ShowCharacterFromGate(global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiGateCharacter> userMysekaiGateCharacters, global::System.Threading.CancellationToken ct)
		{
			SetVisitingCharacterFromGateStatusStart();
			if (await SetupNPC(userMysekaiGateCharacters, ct))
			{
				await PlayGateCharacterAppearTimeline(global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetGateFixture(), MysekaiUtility.GetCharacterUnitIdsFromCharacterGroupIds(userMysekaiGateCharacters.Select((global::Sekai.ApiData.UserMysekaiGateCharacter userMysekaiGateCharacter) => userMysekaiGateCharacter.mysekaiGameCharacterUnitGroupId).ToArray()).ToArray(), ct);
				SetVisitingCharacterFromGateStatusEnd();
			}
			else
			{
				SetVisitingCharacterFromGateStatusEnd();
			}
		}

		private void SetVisitingCharacterFromGateStatusStart()
		{
			IsVisitingCharacterFromGate = true;
			VisitingCharacterFromGateStatusChangedEventData eventData = new VisitingCharacterFromGateStatusChangedEventData(VisitingCharacterFromGateStatusChangedEventData.StatusChangedEnum.Start);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.VisitingCharacterFromGateStatusChanged, eventData);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.ActionButtonRefresh, new ActionButtonEventData(new PlayerActionButtonType[1] { PlayerActionButtonType.BirthdayCutScene }));
		}

		private void SetVisitingCharacterFromGateStatusEnd()
		{
			IsVisitingCharacterFromGate = false;
			VisitingCharacterFromGateStatusChangedEventData eventData = new VisitingCharacterFromGateStatusChangedEventData(VisitingCharacterFromGateStatusChangedEventData.StatusChangedEnum.End);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.VisitingCharacterFromGateStatusChanged, eventData);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.ActionButtonRefresh, new ActionButtonEventData());
		}

		private void SetVisitingCharacterFromGateFlag(bool flag)
		{
			IsVisitingCharacterFromGate = flag;
		}

		private async global::Cysharp.Threading.Tasks.UniTask PlayGateCharacterAppearTimeline(FixtureController gate, int[] characterUnitIds, global::System.Threading.CancellationToken ct)
		{
			if (characterUnitIds.IsNullOrEmpty())
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "サーバで抽選されたキャラクターがいないのでゲートから出現できません");
				return;
			}
			try
			{
				await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.IsExistNPCAll(characterUnitIds), global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, ct);
				NPCAvatarPresenter firstCharacter = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.FindNPC(characterUnitIds.First());
				gate.ShowEffect("fx_fixture_home_gate_stay");
				NPCAvatarPresenter nPCAvatarPresenter = firstCharacter;
				if (this == null)
				{
					throw new global::System.NullReferenceException();
				}
				await PlayGateCharacterAppearTimelineInternal("mysekai/fixture_timeline/mdl_non0006_gate_lon1", "tl_visitgate_w_001", gate, nPCAvatarPresenter.CharacterUnitId, ct);
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room.SendNpcSpawnFlagPayload(firstCharacter.CharacterUnitId, npcSpawnFlag: true);
				await global::Cysharp.Threading.Tasks.UniTask.Delay(1000, ignoreTimeScale: false, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, ct);
				int[] array = characterUnitIds;
				if (array.Length >= 2)
				{
					global::System.Collections.Generic.List<int> list = array.ToList();
					list.RemoveAt(0);
					list.Remove(list.Count + -1);
					global::System.Collections.Generic.List<int>.Enumerator enumerator = list.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							int characterUnitId = ((global::System.Collections.Generic.List<int>.Enumerator)enumerator).Current;
							TryCancelIfFixtureActionGate();
							await PlayGateCharacterAppearTimelineInternal("mysekai/fixture_timeline/mdl_non0006_gate_lon1", "tl_visitgate_w_002", gate, characterUnitId, ct);
							global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room.SendNpcSpawnFlagPayload(characterUnitId, npcSpawnFlag: true);
							await global::Cysharp.Threading.Tasks.UniTask.Delay(1000, ignoreTimeScale: false, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, ct);
						}
					}
					finally
					{
						enumerator.Dispose();
					}
				}
				gate.HideEffect("fx_fixture_home_gate_stay", ct).Forget();
				await PlayCloseGateAsync("mysekai/fixture_timeline/mdl_non0006_gate_lon1", "tl_visitgate_w_003", gate, ct);
			}
			catch (global::System.Exception ex)
			{
				bool flag = ex is global::System.OperationCanceledException;
				if (!flag)
				{
				}
				if (!flag)
				{
					global::CP.LogUtility.LogException(ex);
				}
			}
		}

		private bool TryCancelIfFixtureActionGate()
		{
			global::Sekai.Mysekai.Timeline.FixtureTimelineData fixtureTimelineData = global::System.Linq.Enumerable.FirstOrDefault((global::System.Collections.Generic.List<global::Sekai.Mysekai.Timeline.FixtureTimelineData>)global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Timeline.FixtureTimelineDataStore>.Instance.NpcFixtureTimelineDataList, (global::Sekai.Mysekai.Timeline.FixtureTimelineData data) => data.Controller.FixtureUID == global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetGateFixture().UId);
			if (fixtureTimelineData == null)
			{
				return false;
			}
			NPCAvatarPresenter mainCharacter = fixtureTimelineData.MainCharacter;
			if (mainCharacter.TryCancelCurrentObjective())
			{
				mainCharacter.ForceUpdateObjective();
				return true;
			}
			return false;
		}

		private async global::Cysharp.Threading.Tasks.UniTask PlayGateCharacterAppearTimelineInternal(string timelineAssetBundleName, string timelineAssetName, FixtureController gate, int characterUnitId, global::System.Threading.CancellationToken ct)
		{
			NPCAvatarPresenter character = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.FindNPC(characterUnitId);
			int characterUnitId2 = character.CharacterUnitId;
			global::System.Collections.Generic.List<global::Sekai.Mysekai.Multi.FixtureNpcActionLocateData> list = new global::System.Collections.Generic.List<global::Sekai.Mysekai.Multi.FixtureNpcActionLocateData>();
			list.Add(new global::Sekai.Mysekai.Multi.FixtureNpcActionLocateData
			{
				gameCharacterUnitId = characterUnitId2
			});
			global::System.Collections.Generic.List<global::Sekai.Mysekai.Multi.FixtureNpcActionLocateData> dataList = list;
			NPCAvatarPresenter npc = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.FindNPC(characterUnitId2);
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("se_gate_chime");
			await global::Cysharp.Threading.Tasks.UniTask.Delay(global::System.TimeSpan.FromSeconds(0.2), ignoreTimeScale: false, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, ct);
			NPCAvatarPresenter nPCAvatarPresenter = character;
			MysekaiUniqueID uId = gate.UId;
			NPCAvatarPresenter mainCharacter = character;
			global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> list2 = new global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter>();
			list2.Add(npc);
			nPCAvatarPresenter.ForceUpdateObjectiveImmediatelyTimeline(timelineAssetBundleName, timelineAssetName, uId, mainCharacter, list2, dataList);
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => global::System.Linq.Enumerable.Any((global::System.Collections.Generic.List<global::Sekai.Mysekai.Timeline.FixtureTimelineData>)global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Timeline.FixtureTimelineDataStore>.Instance.NpcFixtureTimelineDataList, (global::Sekai.Mysekai.Timeline.FixtureTimelineData data) => data.ActionPresenters.Contains(character)), global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, ct);
			await global::Cysharp.Threading.Tasks.UniTask.WaitWhile(() => global::System.Linq.Enumerable.Any((global::System.Collections.Generic.List<global::Sekai.Mysekai.Timeline.FixtureTimelineData>)global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Timeline.FixtureTimelineDataStore>.Instance.NpcFixtureTimelineDataList, (global::Sekai.Mysekai.Timeline.FixtureTimelineData data) => data.ActionPresenters.Contains(character)), global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, ct);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.ReleaseUsingFixture(characterUnitId, gate);
		}

		private async global::Cysharp.Threading.Tasks.UniTask PlayCloseGateAsync(string timelineAssetBundleName, string timelineAssetName, FixtureController gate, global::System.Threading.CancellationToken ct)
		{
			await global::Sekai.Mysekai.Timeline.FixtureTimelineFactory.ImmediateCreateFixtureTimelineForWithoutNPCAsync(timelineAssetBundleName, timelineAssetName, gate, ct);
		}

		public void Dispose()
		{
			IsVisitingCharacterFromGate = false;
		}
	}
}
