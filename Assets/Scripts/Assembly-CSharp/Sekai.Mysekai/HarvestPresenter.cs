using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using DG.Tweening;
using ReSekai.Decompiler;
using Sekai.Api;
using Sekai.ApiData;
using Sekai.Extensions;
using Sekai.FSM;
using Sekai.Mysekai.Site;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class HarvestPresenter : global::System.IDisposable
	{
		[StructLayout((LayoutKind)3)]
		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		internal struct _003C_003Ec__DisplayClass102_0
		{
			public global::System.Collections.Generic.Dictionary<global::Sekai.MysekaiStaminaType, int> coefficientMap;
		}

		[StructLayout((LayoutKind)3)]
		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private struct _003CDecreaseStaminaAnimation_003Ed__124 : global::System.Runtime.CompilerServices.IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public global::Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public HarvestPresenter _003C_003E4__this;

			public float awaitTime;

			internal global::Cysharp.Threading.Tasks.UniTask.Awaiter _003C_003Eu__1;

			public void MoveNext()
			{
				global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter6 = default;
				bool flag4 = default;
				bool flag3 = default;
				global::System.Exception ex2 = default;
				bool flag5 = default;
				try
				{
					int num = _003C_003E1__state;
					HarvestPresenter harvestPresenter = _003C_003E4__this;
					float num2 = default;
					int num3;
					global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter2 = default;
					int num4 = default;
					bool flag = default;
					if (num != 0)
					{
						if (num == 1)
						{
							goto IL_0424;
						}
						global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeCreate(ref harvestPresenter._staminaGageUIAnimationCancellationTokenSource);
						num2 = awaitTime;
						num3 = 0;
					}
					else
					{
						global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						_003C_003E1__state = -1;
						awaiter2 = awaiter;
						num4 = -1;
						flag = true;
						num3 = 1;
					}
					bool flag2 = default;
					flag3 = default;
					try
					{
						switch (num3)
						{
						default:
						{
							flag2 = (uint)num >> 31 != 0;
							global::System.TimeSpan delayTimeSpan = global::System.TimeSpan.FromSeconds(num2);
							global::System.Threading.CancellationTokenSource staminaGageUIAnimationCancellationTokenSource = harvestPresenter._staminaGageUIAnimationCancellationTokenSource;
							flag2 = (uint)num >> 31 != 0;
							flag2 = (uint)num >> 31 != 0;
							global::System.Threading.CancellationToken token = staminaGageUIAnimationCancellationTokenSource.Token;
							flag2 = (uint)num >> 31 != 0;
							global::Cysharp.Threading.Tasks.UniTask task = global::Cysharp.Threading.Tasks.UniTask.Delay(delayTimeSpan, ignoreTimeScale: false, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, token);
							flag2 = (uint)num >> 31 != 0;
							if (task.Status != global::Cysharp.Threading.Tasks.UniTaskStatus.Pending)
							{
								global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter3 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task);
								int num5 = num;
								flag = (uint)num >> 31 != 0;
								num4 = num5;
								awaiter2 = awaiter3;
								break;
							}
							_003C_003E1__state = 0;
							_003C_003Eu__1 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task);
							num = 0;
							flag2 = false;
							global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter4 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task);
							num = 0;
							flag2 = false;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter4, ref this);
							return;
						}
						case 1:
							break;
						}
						num = num4;
						flag2 = flag;
						awaiter2.GetResult();
						num = num4;
						flag3 = flag;
					}
					catch (global::System.Exception ex)
					{
						if (!(ex is global::System.OperationCanceledException))
						{
							throw ex;
						}
						flag3 = flag2;
					}
					int num6;
					if (!harvestPresenter._staminaGageUIAnimationCancellationTokenSource.IsCancellationRequested)
					{
						if (num == 1)
						{
							goto IL_0424;
						}
						num6 = 0;
						goto IL_0465;
					}
					goto end_IL_0006;
					IL_0869:
					if (ex2 != null)
					{
						throw ex2;
					}
					goto end_IL_0006;
					IL_0834:
					harvestPresenter._avatarPresenter.HarvestPlayerPresenter.ResetActiveStamina();
					goto IL_0869;
					IL_0424:
					global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter5 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					_003C_003E1__state = -1;
					awaiter6 = awaiter5;
					flag4 = true;
					num6 = 1;
					IL_0465:
					bool flag6;
					try
					{
						switch (num6)
						{
						default:
						{
							PlayerAvatarPresenter avatarPresenter = harvestPresenter._avatarPresenter;
							flag5 = flag3;
							HarvestPlayerPresenter harvestPlayerPresenter = avatarPresenter.HarvestPlayerPresenter;
							flag5 = flag3;
							flag5 = flag3;
							StaminaData userMysekaiStamina = harvestPlayerPresenter.UserMysekaiStamina;
							PlayerAvatarPresenter avatarPresenter2 = harvestPresenter._avatarPresenter;
							flag5 = flag3;
							HarvestPlayerPresenter harvestPlayerPresenter2 = avatarPresenter2.HarvestPlayerPresenter;
							flag5 = flag3;
							HarvestPlayerModel harvestPlayerModel = harvestPlayerPresenter2.HarvestPlayerModel;
							flag5 = flag3;
							StaminaData activeStamina = harvestPlayerModel.ActiveStamina;
							flag5 = flag3;
							StaminaData prevData = userMysekaiStamina + activeStamina;
							global::System.Threading.CancellationTokenSource staminaGageUIAnimationCancellationTokenSource2 = harvestPresenter._staminaGageUIAnimationCancellationTokenSource;
							flag5 = flag3;
							HarvestPlayerHeadUpDisplay harvestPlayerHeadUpDisplay = harvestPresenter._harvestPlayerHeadUpDisplay;
							flag5 = flag3;
							global::System.Threading.CancellationToken token2 = staminaGageUIAnimationCancellationTokenSource2.Token;
							flag5 = flag3;
							flag5 = flag3;
							global::Cysharp.Threading.Tasks.UniTask task2 = harvestPlayerHeadUpDisplay.DecreaseStaminaAnimation(userMysekaiStamina, prevData, token2);
							flag5 = flag3;
							flag5 = flag3;
							if (task2.Status != global::Cysharp.Threading.Tasks.UniTaskStatus.Pending)
							{
								global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter7 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task2);
								flag4 = flag3;
								awaiter6 = awaiter7;
								break;
							}
							_003C_003E1__state = 1;
							_003C_003Eu__1 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task2);
							flag5 = false;
							global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter8 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task2);
							flag5 = false;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter8, ref this);
							return;
						}
						case 1:
							break;
						}
						flag5 = flag4;
						awaiter6.GetResult();
						flag5 = flag4;
						HarvestPlayerHeadUpDisplay harvestPlayerHeadUpDisplay2 = harvestPresenter._harvestPlayerHeadUpDisplay;
						flag5 = flag4;
						flag5 = flag4;
						harvestPlayerHeadUpDisplay2.Hide();
						flag6 = flag4;
					}
					catch (global::System.Exception ex3)
					{
						try
						{
							if (!(ex3 is global::System.OperationCanceledException))
							{
								throw ex3;
							}
						}
						catch (global::System.Exception ex4)
						{
							ex2 = ex4;
							if (flag5)
							{
								goto IL_0834;
							}
							goto IL_0869;
						}
						flag6 = flag5;
					}
					if (flag6)
					{
						ex2 = null;
						goto IL_0834;
					}
					ex2 = null;
					goto IL_0869;
					end_IL_0006:;
				}
				catch (global::System.Exception exception)
				{
					_003C_003E1__state = -2;
					_003C_003Et__builder.SetException(exception);
					return;
				}
				_003C_003E1__state = -2;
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
		private struct _003CStartBulkHarvestAsync_003Ed__57 : global::System.Runtime.CompilerServices.IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public global::Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public HarvestPresenter _003C_003E4__this;

			internal global::System.Threading.CancellationToken _003CcancellationToken_003E5__2;

			internal StaminaData _003CcurrentStamina_003E5__3;

			internal bool _003CisStaminaShortage_003E5__4;

			internal bool _003CisToolShortage_003E5__5;

			internal global::System.Collections.Generic.List<global::Sekai.Mysekai.ToolDataModel> _003CbeforeTools_003E5__6;

			internal global::Cysharp.Threading.Tasks.UniTask _003CfadeInTask_003E5__7;

			internal BulkHarvestExecuteResult _003Cresult_003E5__8;

			internal bool _003CisRefreshedOnCurrentSite_003E5__9;

			internal global::Cysharp.Threading.Tasks.UniTask.Awaiter _003C_003Eu__1;

			internal global::Cysharp.Threading.Tasks.UniTask<global::Sekai.Mysekai.BulkHarvestExecuteResult>.Awaiter _003C_003Eu__2;

			internal global::Cysharp.Threading.Tasks.UniTask<bool>.Awaiter _003C_003Eu__3;

			public void MoveNext()
			{
				bool flag = default;
				int num2;
				try
				{
					int num = _003C_003E1__state;
					HarvestPresenter harvestPresenter = _003C_003E4__this;
					if (!((uint)num < 8u))
					{
						harvestPresenter.RemoveBulkHarvestJoyStickCancelEvent();
						if (harvestPresenter._bulkHarvestPhase == BulkHarvestPhase.Charging)
						{
							harvestPresenter.RefreshBulkHarvestButtonAvailability();
							if (harvestPresenter._harvestModel.BulkHarvestUnavailableReason == BulkHarvestUnavailableReason.None)
							{
								harvestPresenter._bulkHarvestPhase = BulkHarvestPhase.Executing;
								MysekaiUtility.ForceResetJoyStick();
								MysekaiUtility.EnableJoyStick(isEnable: false);
								goto IL_0129;
							}
							harvestPresenter.ShowBulkHarvestUnavailableNotice();
							harvestPresenter.CancelBulkHarvestMotionForUnavailable();
						}
						goto end_IL_0006;
					}
					IL_0129:
					try
					{
						try
						{
							global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter9;
							global::Cysharp.Threading.Tasks.UniTask<bool>.Awaiter awaiter6;
							global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter5;
							global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter8;
							global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter13;
							global::Cysharp.Threading.Tasks.UniTask<global::Sekai.Mysekai.BulkHarvestExecuteResult>.Awaiter awaiter12;
							global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter;
							if ((uint)num <= 7u)
							{
								switch (num)
								{
								case 7:
									break;
								case 6:
									awaiter9 = _003C_003Eu__1;
									_003C_003Eu__1 = default;
									_003C_003E1__state = -1;
									flag = true;
									goto IL_0dc3;
								case 5:
									awaiter6 = _003C_003Eu__3;
									_003C_003Eu__3 = default;
									_003C_003E1__state = -1;
									flag = true;
									goto IL_0c61;
								case 4:
									awaiter5 = _003C_003Eu__1;
									_003C_003Eu__1 = default;
									_003C_003E1__state = -1;
									flag = true;
									goto IL_0b5d;
								case 3:
									awaiter8 = _003C_003Eu__1;
									_003C_003Eu__1 = default;
									_003C_003E1__state = -1;
									flag = true;
									goto IL_126b;
								case 2:
									awaiter13 = _003C_003Eu__1;
									_003C_003Eu__1 = default;
									_003C_003E1__state = -1;
									flag = true;
									goto IL_1141;
								case 1:
									awaiter12 = _003C_003Eu__2;
									_003C_003Eu__2 = default;
									_003C_003E1__state = -1;
									flag = true;
									goto IL_0a24;
								default:
									goto IL_02f6;
								}
								awaiter = _003C_003Eu__1;
								_003C_003Eu__1 = default;
								_003C_003E1__state = -1;
								flag = true;
								goto IL_0fb8;
							}
							flag = (uint)num >> 31 != 0;
							flag = (uint)num >> 31 != 0;
							harvestPresenter.DisableBulkHarvestTapScreen();
							flag = (uint)num >> 31 != 0;
							global::System.Threading.CancellationTokenSource bulkHarvestCancellationTokenSource = harvestPresenter._bulkHarvestCancellationTokenSource;
							flag = (uint)num >> 31 != 0;
							flag = (uint)num >> 31 != 0;
							_003CcancellationToken_003E5__2 = bulkHarvestCancellationTokenSource.Token;
							flag = (uint)num >> 31 != 0;
							flag = (uint)num >> 31 != 0;
							HarvestUserDataManager instance = HarvestUserDataManager.Instance;
							flag = (uint)num >> 31 != 0;
							flag = (uint)num >> 31 != 0;
							global::Cysharp.Threading.Tasks.UniTask task = instance.WaitHarvestSync();
							global::System.Threading.CancellationToken cancellationToken = _003CcancellationToken_003E5__2;
							flag = (uint)num >> 31 != 0;
							global::Cysharp.Threading.Tasks.UniTask task2 = task.AttachExternalCancellation(cancellationToken);
							flag = (uint)num >> 31 != 0;
							global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter3;
							if (task2.Status != global::Cysharp.Threading.Tasks.UniTaskStatus.Pending)
							{
								global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter2 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task2);
								flag = (uint)num >> 31 != 0;
								awaiter3 = awaiter2;
								goto IL_063d;
							}
							_003C_003E1__state = 0;
							_003C_003Eu__1 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task2);
							flag = false;
							global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter4 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task2);
							flag = false;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter4, ref this);
							flag = false;
							num2 = 16;
							goto end_IL_0129;
							IL_0b5d:
							awaiter5.GetResult();
							harvestPresenter.StopBulkHarvestMotion();
							global::Cysharp.Threading.Tasks.UniTask<bool> task3 = harvestPresenter.ApplyBulkHarvestResultAsync();
							if (task3.Status != global::Cysharp.Threading.Tasks.UniTaskStatus.Pending)
							{
								awaiter6 = new global::Cysharp.Threading.Tasks.UniTask<bool>.Awaiter(in task3);
								goto IL_0c61;
							}
							_003C_003E1__state = 5;
							_003C_003Eu__3 = new global::Cysharp.Threading.Tasks.UniTask<bool>.Awaiter(in task3);
							flag = false;
							global::Cysharp.Threading.Tasks.UniTask<bool>.Awaiter awaiter7 = new global::Cysharp.Threading.Tasks.UniTask<bool>.Awaiter(in task3);
							flag = false;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter7, ref this);
							flag = false;
							num2 = 16;
							goto end_IL_0129;
							IL_126b:
							awaiter8.GetResult();
							harvestPresenter.ReattachPlayerToolModel();
							harvestPresenter.RefreshBulkHarvestButtonAvailability();
							if (_003Cresult_003E5__8.IsPassInvalid)
							{
								harvestPresenter.ShowBulkHarvestPassExpiredDialog();
								num2 = 4;
							}
							else
							{
								MysekaiUtility.ShowSimpleMessageDialog("WORD_ERROR", "MSG_ERROR_TO_HOME", () =>
								{
									global::Sekai.OutGameController.BootData.BootScreenType = global::Sekai.MenuScreenType.Home;
									global::CP.SingletonMonoBehaviour<global::Sekai.SceneManager>.Instance.RequestScene(global::Sekai.SceneManager.Scene.OutGame);
								});
								num2 = 4;
							}
							goto end_IL_0129;
							IL_0c61:
							if (_003CisRefreshedOnCurrentSite_003E5__9 = awaiter6.GetResult())
							{
								harvestPresenter.RefreshBulkHarvestButtonAvailability();
								harvestPresenter.LoadBulkHarvestRewardSEBundleIfNeeded();
							}
							global::Cysharp.Threading.Tasks.UniTask task4 = harvestPresenter.FadeOutBulkHarvestAsync(_003CcancellationToken_003E5__2);
							if (task4.Status != global::Cysharp.Threading.Tasks.UniTaskStatus.Pending)
							{
								awaiter9 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task4);
							}
							else
							{
								_003C_003E1__state = 6;
								_003C_003Eu__1 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task4);
								flag = false;
								global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter10 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task4);
								flag = false;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter10, ref this);
								flag = false;
								num2 = 16;
								goto end_IL_0129;
							}
							IL_0dc3:
							awaiter9.GetResult();
							if (!_003CisRefreshedOnCurrentSite_003E5__9)
							{
								num2 = 4;
							}
							else
							{
								harvestPresenter.PlayBulkHarvestCompleteEffectAsync(_003CcancellationToken_003E5__2).Forget();
								harvestPresenter.PlayBulkHarvestRewardSEAsync(_003CcancellationToken_003E5__2).Forget();
								global::Cysharp.Threading.Tasks.UniTask task5 = harvestPresenter.ShowBulkHarvestResultPopAsync(((BulkHarvestExecuteResult)_003Cresult_003E5__8).Response, _003CisStaminaShortage_003E5__4, _003CisToolShortage_003E5__5, _003CcancellationToken_003E5__2);
								if (task5.Status != global::Cysharp.Threading.Tasks.UniTaskStatus.Pending)
								{
									awaiter = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task5);
									goto IL_0fb8;
								}
								_003C_003E1__state = 7;
								_003C_003Eu__1 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task5);
								flag = false;
								global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter11 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task5);
								flag = false;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter11, ref this);
								flag = false;
								num2 = 16;
							}
							goto end_IL_0129;
							IL_0a24:
							_003Cresult_003E5__8 = awaiter12.GetResult();
							if (_003Cresult_003E5__8.IsSuccess)
							{
								global::Cysharp.Threading.Tasks.UniTask task6 = _003CfadeInTask_003E5__7;
								if (task6.Status != global::Cysharp.Threading.Tasks.UniTaskStatus.Pending)
								{
									awaiter5 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task6);
									goto IL_0b5d;
								}
								_003C_003E1__state = 4;
								_003C_003Eu__1 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task6);
								flag = false;
								global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter14 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task6);
								flag = false;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter14, ref this);
								flag = false;
								num2 = 16;
							}
							else
							{
								global::Cysharp.Threading.Tasks.UniTask task7 = _003CfadeInTask_003E5__7;
								if (task7.Status != global::Cysharp.Threading.Tasks.UniTaskStatus.Pending)
								{
									awaiter13 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task7);
									goto IL_1141;
								}
								_003C_003E1__state = 2;
								_003C_003Eu__1 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task7);
								flag = false;
								global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter15 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task7);
								flag = false;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter15, ref this);
								flag = false;
								num2 = 16;
							}
							goto end_IL_0129;
							IL_02f6:
							awaiter3 = _003C_003Eu__1;
							_003C_003Eu__1 = default;
							_003C_003E1__state = -1;
							flag = true;
							IL_063d:
							awaiter3.GetResult();
							_003CcurrentStamina_003E5__3 = harvestPresenter._harvestPlayerPresenter.UserMysekaiStamina;
							PlayerAvatarPresenter avatarPresenter = harvestPresenter._avatarPresenter;
							harvestPresenter._harvestModel.CalculateOrderedTargets(avatarPresenter.Position, _003CcurrentStamina_003E5__3, harvestPresenter._harvestPlayerPresenter.HarvestPlayerModel);
							HarvestModel harvestModel = harvestPresenter._harvestModel;
							_003CisStaminaShortage_003E5__4 = harvestModel.ExistsStaminaShortageExcludedTarget;
							_003CisToolShortage_003E5__5 = harvestModel.ExistsToolShortageExcludedTarget;
							if (((global::System.Collections.Generic.IReadOnlyCollection<global::Sekai.Mysekai.BulkHarvestTarget>)(global::System.Collections.ObjectModel.ReadOnlyCollection<global::Sekai.Mysekai.BulkHarvestTarget>)harvestModel.OrderedTargets).Count != 0)
							{
								_003CbeforeTools_003E5__6 = harvestPresenter.SnapshotBulkHarvestToolStates();
								global::Sekai.Api.PostUserMysekaiBulkHarvestApi postUserMysekaiBulkHarvestApi = new global::Sekai.Api.PostUserMysekaiBulkHarvestApi(userMysekaiSiteBulkHarvestRequest: harvestPresenter._harvestModel.CreateBulkHarvestRequest(_003CcurrentStamina_003E5__3), userId: global::CP.SingletonMonoBehaviour<global::Sekai.UserAccountManager>.Instance.Data.UserId);
								harvestPresenter._isBulkHarvestFadeSignalFired = false;
								_003CfadeInTask_003E5__7 = harvestPresenter.FadeInBulkHarvestAsync(harvestPresenter.TryJumpBulkHarvestMotion("Finish"), _003CcancellationToken_003E5__2);
								global::Cysharp.Threading.Tasks.UniTask<global::Sekai.Mysekai.BulkHarvestExecuteResult> task8 = new BulkHarvestService().Execute(postUserMysekaiBulkHarvestApi, _003CcancellationToken_003E5__2);
								if (task8.Status != global::Cysharp.Threading.Tasks.UniTaskStatus.Pending)
								{
									awaiter12 = new global::Cysharp.Threading.Tasks.UniTask<global::Sekai.Mysekai.BulkHarvestExecuteResult>.Awaiter(in task8);
									goto IL_0a24;
								}
								_003C_003E1__state = 1;
								_003C_003Eu__2 = new global::Cysharp.Threading.Tasks.UniTask<global::Sekai.Mysekai.BulkHarvestExecuteResult>.Awaiter(in task8);
								flag = false;
								global::Cysharp.Threading.Tasks.UniTask<global::Sekai.Mysekai.BulkHarvestExecuteResult>.Awaiter awaiter16 = new global::Cysharp.Threading.Tasks.UniTask<global::Sekai.Mysekai.BulkHarvestExecuteResult>.Awaiter(in task8);
								flag = false;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter16, ref this);
								flag = false;
								num2 = 16;
							}
							else
							{
								harvestPresenter.CancelBulkHarvestMotionForUnavailable();
								num2 = 4;
							}
							goto end_IL_0129;
							IL_1141:
							awaiter13.GetResult();
							harvestPresenter.StopBulkHarvestMotion();
							global::Cysharp.Threading.Tasks.UniTask task9 = harvestPresenter.FadeOutBulkHarvestAsync(_003CcancellationToken_003E5__2);
							if (task9.Status != global::Cysharp.Threading.Tasks.UniTaskStatus.Pending)
							{
								awaiter8 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task9);
								goto IL_126b;
							}
							_003C_003E1__state = 3;
							_003C_003Eu__1 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task9);
							flag = false;
							global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter17 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task9);
							flag = false;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter17, ref this);
							flag = false;
							num2 = 16;
							goto end_IL_0129;
							IL_0fb8:
							awaiter.GetResult();
							harvestPresenter.ShowBulkHarvestConsumedStaminaAsync(_003CcurrentStamina_003E5__3).Forget();
							harvestPresenter.NoticeBulkHarvestTools(_003CbeforeTools_003E5__6);
							_003CcancellationToken_003E5__2 = default;
							_003CbeforeTools_003E5__6 = null;
							goto IL_1422;
							end_IL_0129:;
						}
						catch (global::System.Exception ex)
						{
							if (!(ex is global::System.OperationCanceledException))
							{
								throw ex;
							}
							num2 = 33;
						}
						goto end_IL_0129_2;
						IL_1422:
						_003CfadeInTask_003E5__7 = default;
						_003Cresult_003E5__8 = default;
						num2 = 33;
						end_IL_0129_2:;
					}
					finally
					{
						if (flag)
						{
							harvestPresenter.EnableBulkHarvestTapScreen();
							if (!harvestPresenter._isBulkHarvestScreenFading)
							{
								MysekaiUtility.EnableJoyStick(isEnable: true);
								harvestPresenter.EnableBulkHarvestGesture();
								if (harvestPresenter._bulkHarvestPhase == BulkHarvestPhase.Executing)
								{
									harvestPresenter.ReturnBulkHarvestCameraSmoothly();
									if (harvestPresenter._bulkHarvestPhase == BulkHarvestPhase.Executing)
									{
										harvestPresenter._bulkHarvestPhase = BulkHarvestPhase.None;
									}
								}
							}
							else
							{
								global::Sekai.ScreenManager.Instance.FadeIn(new global::UnityEngine.Color
								{
									r = 1f,
									g = 1f,
									b = 1f
								}, 0f, 0.3f);
								harvestPresenter._isBulkHarvestScreenFading = false;
								MysekaiUtility.EnableJoyStick(isEnable: true);
								harvestPresenter.EnableBulkHarvestGesture();
								if (harvestPresenter._bulkHarvestPhase == BulkHarvestPhase.Executing)
								{
									harvestPresenter.ReturnBulkHarvestCameraSmoothly();
									if (harvestPresenter._bulkHarvestPhase == BulkHarvestPhase.Executing)
									{
										harvestPresenter._bulkHarvestPhase = BulkHarvestPhase.None;
									}
								}
							}
						}
					}
					goto IL_16d4;
					end_IL_0006:;
				}
				catch (global::System.Exception exception)
				{
					_003C_003E1__state = -2;
					_003C_003Et__builder.SetException(exception);
					return;
				}
				goto IL_17a9;
				IL_16d4:
				if ((((1L << num2) & 1L) | (long)((((ulong)(1L << num2) >> 4) & 1L) << 4) | (long)((((ulong)(1L << num2) >> 33) & 1L) << 33)) == 0L)
				{
					return;
				}
				IL_17a9:
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetResult();
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			public void SetStateMachine(global::System.Runtime.CompilerServices.IAsyncStateMachine stateMachine)
			{
				_003C_003Et__builder.SetStateMachine(stateMachine);
			}
		}

		private const float BULK_HARVEST_FADE_TIME = 0.3f;

		private const float BULK_HARVEST_COMPLETE_EFFECT_TIMEOUT_SEC = 4f;

		private BulkHarvestPhase _bulkHarvestPhase;

		private BulkHarvestToolTimelineView _bulkHarvestToolTimelineView;

		private bool _isBulkHarvestFadeSignalRegistered;

		private bool _isBulkHarvestFadeSignalFired;

		private bool _isBulkHarvestScreenFading;

		private bool _isBulkHarvestCameraActive;

		private bool _isBulkHarvestCameraAnimatorAdded;

		private bool _isBulkHarvestToolItemAttached;

		private bool _isBulkHarvestGestureDisabled;

		private bool _isBulkHarvestTapScreenDisabled;

		private UnityEngine.Object _bulkHarvestTapScreenOwner;

		private bool _isBulkHarvestButtonVisibleByColorfulPass;

		private global::System.Threading.CancellationTokenSource _bulkHarvestCancellationTokenSource;

		private HarvestModel _harvestModel;

		private readonly float _staminaGageAwaitTime;

		private HarvestPlayerHeadUpDisplay _harvestPlayerHeadUpDisplay;

		private readonly PlayerAvatarPresenter _avatarPresenter;

		private global::System.Threading.CancellationTokenSource _harvestPlayerHUDCancellationTokenSource;

		private global::System.Threading.CancellationTokenSource _staminaGageUIAnimationCancellationTokenSource;

		private const int TOOL_SELECTOR_OPEN_COUNT = 2;

		private bool _isSustain;

		private ToolDataModel _prevBrokenTool;

		private global::System.Threading.CancellationTokenSource balloonAnimationcts;

		private global::System.Collections.Generic.List<global::Sekai.Mysekai.HarvestBaseView> _collisionObjects;

		private global::System.Threading.CancellationTokenSource _playerEndMotionCts;

		private int _playHarvestActionCallId;

		private bool IsBulkHarvestButtonVisible
		{
			get
			{
				if (_isBulkHarvestButtonVisibleByColorfulPass)
				{
					return !MysekaiTutorialManager.IsTutorial;
				}
				return false;
			}
		}

		private ScreenLayerMysekaiHarvest ScreenLayerMysekaiHarvest => global::Sekai.ScreenManager.Instance.GetLayerComponent<ScreenLayerMysekaiHarvest>(global::Sekai.MenuScreenType.MysekaiHarvest);

		private ScreenLayerMysekaiHUD ScreenLayerMysekaiHUD => global::Sekai.ScreenManager.Instance.GetLayerComponent<ScreenLayerMysekaiHUD>(global::Sekai.MenuScreenType.MysekaiHUD);

		private HarvestPlayerPresenter _harvestPlayerPresenter => _avatarPresenter.HarvestPlayerPresenter;

		private bool TryPromoteBulkHarvestButtonVisibleByColorfulPass()
		{
			if (!_isBulkHarvestButtonVisibleByColorfulPass)
			{
				if (!MysekaiUtility.HasMysekaiColorfulPass())
				{
					return false;
				}
				_isBulkHarvestButtonVisibleByColorfulPass = true;
				return true;
			}
			return false;
		}

		public void TryShowBulkHarvestRuleSlide()
		{
			if (!MysekaiTutorialManager.IsTutorial && MysekaiUtility.HasMysekaiColorfulPass())
			{
				
			}
		}

		private void InitializeBulkHarvest()
		{
			global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeCreate(ref _bulkHarvestCancellationTokenSource);
			ScreenLayerMysekaiHarvest.onBulkHarvestLongPressStart = OnBulkHarvestLongPressStart;
			ScreenLayerMysekaiHarvest.onBulkHarvestLongPressComplete = OnBulkHarvestAction;
			ScreenLayerMysekaiHarvest.onBulkHarvestLongPressCancel = OnBulkHarvestLongPressCancel;
			ScreenLayerMysekaiHarvest.onClickBulkHarvestActionCannotButton = OnClickBulkHarvestActionCannotButton;
			_isBulkHarvestButtonVisibleByColorfulPass = MysekaiUtility.HasMysekaiColorfulPass();
			ScreenLayerMysekaiHarvest.ShowBulkHarvestActionButton(IsBulkHarvestButtonVisible);
			_harvestModel.LoadFromLocalSettings();
			RefreshBulkHarvestButtonAvailability();
		}

		private void OnRefreshBulkHarvestAvailability(MysekaiEventDataBase eventData)
		{
			if (eventData != null && eventData is RefreshBulkHarvestAvailabilityEventData && eventData is RefreshBulkHarvestAvailabilityEventData refreshBulkHarvestAvailabilityEventData)
			{
				HarvestModel harvestModel = _harvestModel;
				if (refreshBulkHarvestAvailabilityEventData.SiteId == harvestModel.SiteId && _bulkHarvestPhase != BulkHarvestPhase.Executing)
				{
					RefreshBulkHarvestButtonAvailability();
				}
			}
		}

		private void OnChangeBulkHarvestTargetSetting(MysekaiEventDataBase eventData)
		{
			if (eventData != null && eventData is ChangeBulkHarvestTargetSettingEventData && eventData is ChangeBulkHarvestTargetSettingEventData changeBulkHarvestTargetSettingEventData)
			{
				HarvestModel harvestModel = _harvestModel;
				if (changeBulkHarvestTargetSettingEventData.SiteId == harvestModel.SiteId)
				{
					harvestModel.LoadFromLocalSettings();
					RefreshBulkHarvestButtonAvailability();
				}
			}
		}

		private void OnUpdateHarvestUserForBulkHarvest(MysekaiEventDataBase eventData)
		{
			if (_bulkHarvestPhase != BulkHarvestPhase.Executing)
			{
				RefreshBulkHarvestButtonAvailability();
			}
		}

		private void OnUpdateHarvestObjectForBulkHarvest(MysekaiEventDataBase eventData)
		{
			if (eventData != null && eventData is UpdateHarvestObjectEventData && eventData is UpdateHarvestObjectEventData updateHarvestObjectEventData)
			{
				HarvestModel harvestModel = _harvestModel;
				if (updateHarvestObjectEventData.SiteId == harvestModel.SiteId)
				{
					RefreshBulkHarvestButtonAvailability();
				}
			}
		}

		private void OnClickBulkHarvestActionCannotButton()
		{
			if (_harvestModel.BulkHarvestUnavailableReason != BulkHarvestUnavailableReason.None)
			{
				ShowBulkHarvestCannotBalloonAsync().Forget();
			}
		}

		private void RefreshBulkHarvestButtonAvailability()
		{
			bool flag = TryPromoteBulkHarvestButtonVisibleByColorfulPass();
			PlayerAvatarPresenter avatarPresenter = _avatarPresenter;
			_harvestModel.RecalculateBulkHarvestAvailability(avatarPresenter.Position, _avatarPresenter.HarvestPlayerPresenter.UserMysekaiStamina, _avatarPresenter.HarvestPlayerPresenter.HarvestPlayerModel);
			ScreenLayerMysekaiHarvest.ShowBulkHarvestActionButton(IsBulkHarvestButtonVisible);
			ScreenLayerMysekaiHarvest.SetBulkHarvestActionButtonExecutable(_harvestModel.BulkHarvestUnavailableReason == BulkHarvestUnavailableReason.None);
			if (flag)
			{
				TryShowBulkHarvestRuleSlide();
			}
		}

		private global::Cysharp.Threading.Tasks.UniTask ShowBulkHarvestCannotBalloonAsync()
		{
			BulkHarvestUnavailableReason bulkHarvestUnavailableReason = _harvestModel.BulkHarvestUnavailableReason;
			if ((uint)(bulkHarvestUnavailableReason + -1) <= 5u)
			{
				if (((59u >> (int)(bulkHarvestUnavailableReason + -1)) & 1) == 0)
				{
					return global::Cysharp.Threading.Tasks.UniTask.CompletedTask;
				}
				string text = ((_harvestModel.BulkHarvestUnavailableReason == BulkHarvestUnavailableReason.PassExpired) ? "MSG_MYSEKAI_BULK_HARVEST_CANNOT_PASS_EXPIRED" : ((_harvestModel.BulkHarvestUnavailableReason == BulkHarvestUnavailableReason.PossessionLimit) ? "MSG_MYSEKAI_BULK_HARVEST_CANNOT_POSSESSION_LIMIT" : ((_harvestModel.BulkHarvestUnavailableReason == BulkHarvestUnavailableReason.TreasureBoxNotSynced) ? "MSG_MYSEKAI_BULK_HARVEST_CANNOT_PASS_EXPIRED" : ((_harvestModel.BulkHarvestUnavailableReason == BulkHarvestUnavailableReason.StaminaShortage) ? "MSG_MYSEKAI_BULK_HARVEST_CANNOT_STAMINA_SHORTAGE" : ((_harvestModel.BulkHarvestUnavailableReason != BulkHarvestUnavailableReason.ToolShortage) ? "MSG_MYSEKAI_BULK_HARVEST_CANNOT_NO_TARGET" : "MSG_MYSEKAI_BULK_HARVEST_CANNOT_TOOL_SHORTAGE")))));
				if (text == null)
				{
					return global::Cysharp.Threading.Tasks.UniTask.CompletedTask;
				}
				return ScreenLayerMysekaiHarvest.ShowBulkHarvestCannotBalloonAsync(global::Sekai.WordingManager.Get(text));
			}
			return global::Cysharp.Threading.Tasks.UniTask.CompletedTask;
		}

		private void ShowBulkHarvestUnavailableNotice()
		{
			if (_harvestModel.BulkHarvestUnavailableReason == BulkHarvestUnavailableReason.PassExpired)
			{
				ShowBulkHarvestPassExpiredDialog();
			}
			else
			{
				ShowBulkHarvestCannotBalloonAsync().Forget();
			}
		}

		private void ShowBulkHarvestPassExpiredDialog()
		{
			MysekaiUtility.ShowSimpleMessageDialog("WORD_ERROR", "BODY_MYSEKAI_BULK_HARVEST_CANNOT_PASS_EXPIRED_DIALOG", null);
		}

		private void CancelBulkHarvestMotionForUnavailable()
		{
			if (TryJumpBulkHarvestMotion("Cancel"))
			{
				_bulkHarvestPhase = BulkHarvestPhase.Canceling;
				return;
			}
			_bulkHarvestPhase = BulkHarvestPhase.None;
			EnableBulkHarvestGesture();
		}

		private void OnBulkHarvestAction()
		{
			StartBulkHarvestAsync().Forget();
		}

		private void OnBulkHarvestLongPressStart()
		{
			if (_bulkHarvestPhase != BulkHarvestPhase.Executing && _harvestModel.BulkHarvestUnavailableReason == BulkHarvestUnavailableReason.None && global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.CurrentState != PlayerActionState.Harvest)
			{
				_bulkHarvestPhase = BulkHarvestPhase.Charging;
				MysekaiUtility.ForceResetJoyStick();
				DisableBulkHarvestGesture();
				RemoveBulkHarvestJoyStickCancelEvent();
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Register(MysekaiEventType.JoyStick, OnReceiveJoyStickDuringBulkHarvest);
				PlayBulkHarvestMotion();
				UpdateBulkHarvestChargeGaugeAsync().Forget();
			}
		}

		private void OnReceiveJoyStickDuringBulkHarvest(MysekaiEventDataBase eventData)
		{
			if (eventData != null && eventData is JoyStickEventData && (eventData as JoyStickEventData).State != InputState.END)
			{
				ScreenLayerMysekaiHarvest.CancelBulkHarvestLongPress();
				_bulkHarvestPhase = BulkHarvestPhase.CancelingImmediately;
				StopBulkHarvestMotion();
				CleanupBulkHarvestCamera(inheritsCurrentPose: true);
				_bulkHarvestPhase = BulkHarvestPhase.None;
			}
		}

		private void CancelBulkHarvestForSiteMove()
		{
			if ((_bulkHarvestPhase | BulkHarvestPhase.Executing) != BulkHarvestPhase.Executing)
			{
				ScreenLayerMysekaiHarvest?.CancelBulkHarvestLongPress();
				_bulkHarvestPhase = BulkHarvestPhase.CancelingImmediately;
				StopBulkHarvestMotion();
				CleanupBulkHarvestCamera(inheritsCurrentPose: true);
				PlayerAvatarPresenter avatarPresenter = _avatarPresenter;
				_bulkHarvestPhase = BulkHarvestPhase.None;
				avatarPresenter.HarvestPlayerPresenter.HidePlayerToolModel();
			}
		}

		private void StopBulkHarvestMotionImmediately()
		{
			_bulkHarvestPhase = BulkHarvestPhase.CancelingImmediately;
			StopBulkHarvestMotion();
			CleanupBulkHarvestCamera(inheritsCurrentPose: true);
			_bulkHarvestPhase = BulkHarvestPhase.None;
		}

		private void RemoveBulkHarvestJoyStickCancelEvent()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Remove(MysekaiEventType.JoyStick, OnReceiveJoyStickDuringBulkHarvest);
		}

		private void DisableBulkHarvestGesture()
		{
			if (!_isBulkHarvestGestureDisabled)
			{
				_isBulkHarvestGestureDisabled = true;
				MysekaiUtility.EnableGestureLayer(isEnable: false);
			}
		}

		private void EnableBulkHarvestGesture()
		{
			if (_isBulkHarvestGestureDisabled)
			{
				_isBulkHarvestGestureDisabled = false;
				MysekaiUtility.EnableGestureLayer(isEnable: true);
			}
		}

		private void DisableBulkHarvestTapScreen()
		{
			if (!_isBulkHarvestTapScreenDisabled)
			{
				ScreenLayerMysekaiHarvest screenLayerMysekaiHarvest = ScreenLayerMysekaiHarvest;
				global::Sekai.ScreenManager.Instance.DisableTapScreen(screenLayerMysekaiHarvest, global::Sekai.DisplayLayerType.Layer_UI);
				_bulkHarvestTapScreenOwner = screenLayerMysekaiHarvest;
				_isBulkHarvestTapScreenDisabled = true;
			}
		}

		private void EnableBulkHarvestTapScreen()
		{
			if (_isBulkHarvestTapScreenDisabled)
			{
				global::Sekai.ScreenManager.Instance.EnableTapScreen(_bulkHarvestTapScreenOwner, global::Sekai.DisplayLayerType.Layer_UI);
				_isBulkHarvestTapScreenDisabled = false;
				_bulkHarvestTapScreenOwner = null;
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask UpdateBulkHarvestChargeGaugeAsync()
		{
			global::System.Threading.CancellationToken cancellationToken = _bulkHarvestCancellationTokenSource.Token;
			_harvestPlayerHeadUpDisplay.ShowBulkHarvestChargeGauge();
			try
			{
				while (ScreenLayerMysekaiHarvest.IsBulkHarvestLongPressing)
				{
					_harvestPlayerHeadUpDisplay.UpdateBulkHarvestChargeGauge(ScreenLayerMysekaiHarvest.BulkHarvestLongPressProgress);
					await global::Cysharp.Threading.Tasks.UniTask.Yield(cancellationToken);
				}
			}
			finally
			{
				_harvestPlayerHeadUpDisplay.HideBulkHarvestChargeGauge();
			}
		}

		private void OnBulkHarvestLongPressCancel()
		{
			if (_bulkHarvestPhase != BulkHarvestPhase.Executing)
			{
				if (TryJumpBulkHarvestMotion("Cancel"))
				{
					_bulkHarvestPhase = BulkHarvestPhase.Canceling;
					return;
				}
				_bulkHarvestPhase = BulkHarvestPhase.None;
				EnableBulkHarvestGesture();
			}
		}

		private void PlayBulkHarvestMotion()
		{
			if (_bulkHarvestToolTimelineView == null)
			{
				LoadBulkHarvestToolTimelineView();
				if (_bulkHarvestToolTimelineView == null)
				{
					return;
				}
			}
			SetupBulkHarvestCamera();
			AttachBulkHarvestToolItem();
			_bulkHarvestToolTimelineView.ResetForPlay();
			_bulkHarvestToolTimelineView.Play();
		}

		private void AttachBulkHarvestToolItem()
		{
			_avatarPresenter.HarvestPlayerPresenter.ShowBulkHarvestToolModel();
			global::UnityEngine.GameObject bulkHarvestModelObject = _avatarPresenter.HarvestPlayerPresenter._avatarHarvestView.BulkHarvestModelObject;
			if (_isBulkHarvestToolItemAttached = bulkHarvestModelObject != null)
			{
				_avatarPresenter.HarvestPlayerPresenter.HidePlayerToolModel();
				_bulkHarvestToolTimelineView.BindFixtureAnimator(bulkHarvestModelObject);
				_bulkHarvestToolTimelineView.BindToolEffect(bulkHarvestModelObject);
			}
		}

		private void DetachBulkHarvestToolItem()
		{
			if (_isBulkHarvestToolItemAttached)
			{
				PlayerAvatarPresenter avatarPresenter = _avatarPresenter;
				_isBulkHarvestToolItemAttached = false;
				avatarPresenter.HarvestPlayerPresenter.HideBulkHarvestToolModel();
			}
		}

		private void ReattachPlayerToolModel()
		{
			ToolDataModel toolDataModel = _avatarPresenter.HarvestPlayerPresenter.SelectToolDataModel();
			if (toolDataModel == null)
			{
				return;
			}
			MysekaiUniqueID mysekaiUniqueID = _avatarPresenter.HarvestPlayerPresenter.TargetHarvestObjectUid();
			if (mysekaiUniqueID == null)
			{
				return;
			}
			HarvestObjectPresenter harvestObjectPresenter = HarvestObjectDataManager.Instance.GetHarvestObjectPresenter(mysekaiUniqueID);
			if (harvestObjectPresenter != null)
			{
				HarvestObjectModel harvestObjectModel = harvestObjectPresenter.HarvestObjectModel;
				if (harvestObjectModel != null)
				{
					_avatarPresenter.HarvestPlayerPresenter.ShowPlayerToolModel(toolDataModel, harvestObjectModel.MysekaiSiteHarvestFixtureType);
				}
			}
		}

		private void SetupBulkHarvestCamera()
		{
			if (!_isBulkHarvestCameraActive && _bulkHarvestToolTimelineView.HasFieldCameraWork)
			{
				FieldCameraManager instance = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance;
				_isBulkHarvestCameraActive = true;
				instance.View.transform.SetParent(_avatarPresenter.PlayerAvatarView.Step, worldPositionStays: true);
				_bulkHarvestToolTimelineView.BindFieldCamera(instance.View, out var isAnimatorAdded);
				_isBulkHarvestCameraAnimatorAdded = isAnimatorAdded;
				CameraStateType currentState = instance.FieldCamera.CurrentState;
				FieldCamera fieldCamera = instance.FieldCamera;
				if (currentState == CameraStateType.BulkHarvest)
				{
					fieldCamera.ForceChangeState(CameraStateType.BulkHarvest);
				}
				else
				{
					fieldCamera.ChangeState(CameraStateType.BulkHarvest);
				}
			}
		}

		private void DetachBulkHarvestCameraFromTimeline()
		{
			if (_isBulkHarvestCameraActive)
			{
				FieldCameraManager instance = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance;
				_bulkHarvestToolTimelineView?.UnbindFieldCamera();
				if (_isBulkHarvestCameraAnimatorAdded)
				{
					_isBulkHarvestCameraAnimatorAdded = false;
					instance.View.gameObject.RemoveComponentIfExists<global::UnityEngine.Animator>();
				}
				instance.View.transform.SetParent(instance.Parent, worldPositionStays: true);
				instance.ResetAll();
				global::Sekai.FSM.IState currentStateInstance = instance.FieldCamera.CurrentStateInstance;
				if (currentStateInstance != null && currentStateInstance is BulkHarvestCameraState)
				{
					(currentStateInstance as BulkHarvestCameraState).HoldLastAppliedPose();
				}
			}
		}

		private void CleanupBulkHarvestCamera(bool inheritsCurrentPose)
		{
			if (!_isBulkHarvestCameraActive)
			{
				return;
			}
			DetachBulkHarvestCameraFromTimeline();
			_isBulkHarvestCameraActive = false;
			FieldCameraManager instance = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance;
			if (inheritsCurrentPose)
			{
				global::Sekai.FSM.IState currentStateInstance = instance.FieldCamera.CurrentStateInstance;
				if (currentStateInstance == null)
				{
					ReturnCameraToNormalIfBulkHarvestState();
					return;
				}
				if (!(currentStateInstance is BulkHarvestCameraState))
				{
					ReturnCameraToNormalIfBulkHarvestState();
					return;
				}
				(currentStateInstance as BulkHarvestCameraState).InheritPoseOnExit();
			}
			ReturnCameraToNormalIfBulkHarvestState();
		}

		private void ReturnBulkHarvestCameraSmoothly()
		{
			if (!_isBulkHarvestCameraActive)
			{
				return;
			}
			DetachBulkHarvestCameraFromTimeline();
			_isBulkHarvestCameraActive = false;
			global::Sekai.FSM.IState currentStateInstance = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.FieldCamera.CurrentStateInstance;
			if (currentStateInstance != null)
			{
				if (!(currentStateInstance is BulkHarvestCameraState))
				{
					ReturnCameraToNormalIfBulkHarvestState();
				}
				else
				{
					(currentStateInstance as BulkHarvestCameraState).StartReturnBlend();
				}
			}
			else
			{
				ReturnCameraToNormalIfBulkHarvestState();
			}
		}

		private void ReturnCameraToNormalIfBulkHarvestState()
		{
			FieldCamera fieldCamera = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.FieldCamera;
			if (fieldCamera.CurrentState == CameraStateType.BulkHarvest)
			{
				fieldCamera.ChangeState(CameraStateType.Normal);
			}
		}

		private void OnBulkHarvestTimelineStopped()
		{
			RemoveBulkHarvestJoyStickCancelEvent();
			if (_bulkHarvestPhase != BulkHarvestPhase.Executing)
			{
				EnableBulkHarvestGesture();
				switch (_bulkHarvestPhase)
				{
				case BulkHarvestPhase.Executing:
					DetachBulkHarvestCameraFromTimeline();
					break;
				default:
					ReturnBulkHarvestCameraSmoothly();
					break;
				case BulkHarvestPhase.CancelingImmediately:
					CleanupBulkHarvestCamera(inheritsCurrentPose: true);
					break;
				}
			}
			else
			{
				DetachBulkHarvestCameraFromTimeline();
			}
			DetachBulkHarvestToolItem();
			if (_bulkHarvestPhase != BulkHarvestPhase.Executing)
			{
				ReattachPlayerToolModel();
			}
			DestroyBulkHarvestToolTimeline();
			if (_bulkHarvestPhase != BulkHarvestPhase.Executing)
			{
				_bulkHarvestPhase = BulkHarvestPhase.None;
			}
		}

		private void DestroyBulkHarvestToolTimeline()
		{
			if (!(_bulkHarvestToolTimelineView == null))
			{
				_bulkHarvestToolTimelineView = null;
				_avatarPresenter.PlayerAvatarView?.ClearStepItemObject();
			}
		}

		private void LoadBulkHarvestToolTimelineView()
		{
			PlayerAvatarPresenter avatarPresenter = _avatarPresenter;
			HarvestModel harvestModel = _harvestModel;
			if (harvestModel == null)
			{
				throw new global::System.NullReferenceException();
			}
			PlayerAvatarView playerAvatarView = avatarPresenter.PlayerAvatarView;
			string bulkHarvestToolTimelineAssetBundleName = harvestModel.BulkHarvestToolTimelineAssetBundleName;
			if (_harvestModel == null)
			{
				throw new global::System.NullReferenceException();
			}
			playerAvatarView.UpdateStepItemObject(bulkHarvestToolTimelineAssetBundleName, "tl_bulk_harvest_main");
			if (playerAvatarView.StepItemObject == null)
			{
				return;
			}
			_bulkHarvestToolTimelineView = playerAvatarView.StepItemObject.GetComponent<BulkHarvestToolTimelineView>();
			if (_bulkHarvestToolTimelineView == null)
			{
				string bulkHarvestToolTimelineAssetBundleName2 = _harvestModel.BulkHarvestToolTimelineAssetBundleName;
				if (_harvestModel == null)
				{
					throw new global::System.NullReferenceException();
				}
				global::CP.LogUtility.LogError("ツール制御PrefabにBulkHarvestToolTimelineViewがアタッチされていません : bundle=" + bulkHarvestToolTimelineAssetBundleName2 + ", file=" + "tl_bulk_harvest_main");
			}
			else
			{
				_bulkHarvestToolTimelineView.Setup(playerAvatarView, OnBulkHarvestTimelineStopped);
				_isBulkHarvestFadeSignalRegistered = _bulkHarvestToolTimelineView.RegisterSignalReaction(OnBulkHarvestFadeSignal);
			}
		}

		private bool TryJumpBulkHarvestMotion(string jumpName)
		{
			if (!(_bulkHarvestToolTimelineView == null))
			{
				if (!_bulkHarvestToolTimelineView.IsPlaying)
				{
					return false;
				}
				_bulkHarvestToolTimelineView.JumpTo(jumpName);
				return true;
			}
			return false;
		}

		private void StopBulkHarvestMotion()
		{
			if (_bulkHarvestToolTimelineView != null)
			{
				_bulkHarvestToolTimelineView.Stop();
			}
		}

		private void OnBulkHarvestFadeSignal()
		{
			_isBulkHarvestFadeSignalFired = true;
		}

		[global::System.Runtime.CompilerServices.AsyncStateMachineAttribute(typeof(_003CStartBulkHarvestAsync_003Ed__57))]
		private global::Cysharp.Threading.Tasks.UniTask StartBulkHarvestAsync()
		{
			_003CStartBulkHarvestAsync_003Ed__57 obj = new _003CStartBulkHarvestAsync_003Ed__57
			{
				_003C_003E1__state = -1,
				_003C_003E4__this = this
			};
			obj.MoveNext();
			return ((global::Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder)obj._003C_003Et__builder).Task;
		}

		private async global::Cysharp.Threading.Tasks.UniTask FadeInBulkHarvestAsync(bool waitsFadeSignal, global::System.Threading.CancellationToken cancellationToken)
		{
			if (waitsFadeSignal && _isBulkHarvestFadeSignalRegistered)
			{
				await global::Cysharp.Threading.Tasks.UniTask.WhenAny(global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => _isBulkHarvestFadeSignalFired, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, cancellationToken), _bulkHarvestToolTimelineView.WaitForTimelineEnd(cancellationToken));
			}
			_isBulkHarvestScreenFading = true;
			bool isFadeInCompleted = false;
			global::Sekai.ScreenManager.Instance.FadeIn(onFinish: () =>
			{
				isFadeInCompleted = true;
			}, color: new global::UnityEngine.Color
			{
				r = 1f,
				g = 1f,
				b = 1f,
				a = 1f
			}, delay: 0f, duration: 0.3f);
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => isFadeInCompleted, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, cancellationToken);
		}

		private async global::Cysharp.Threading.Tasks.UniTask PlayBulkHarvestCompleteEffectAsync(global::System.Threading.CancellationToken cancellationToken)
		{
			string bulkHarvestCompleteEffectAssetBundleName = _harvestModel.BulkHarvestCompleteEffectAssetBundleName;
			if (_harvestModel == null)
			{
				throw new global::System.NullReferenceException();
			}
			global::UnityEngine.GameObject gameObject = global::Sekai.AssetBundleUtility.LoadAsset<global::UnityEngine.GameObject>(bulkHarvestCompleteEffectAssetBundleName, "fx_aggregation_01");
			if (gameObject == null)
			{
				return;
			}
			global::UnityEngine.GameObject effect = UnityEngine.Object.Instantiate(gameObject, _avatarPresenter.Position, global::UnityEngine.Quaternion.identity);
			try
			{
				global::UnityEngine.ParticleSystem[] particleSystems = effect.GetComponentsInChildren<global::UnityEngine.ParticleSystem>();
				global::UnityEngine.ParticleSystem[] array = particleSystems;
				if (array.Length >= 1)
				{
					long num = 0L;
					int num2 = 0;
					while (true)
					{
						array[(nint)num].Play();
						if (num2 + 1 >= array.Length)
						{
							break;
						}
						num = (uint)(num2 + 1);
						num2++;
					}
				}
				global::Cysharp.Threading.Tasks.UniTask uniTask = global::Cysharp.Threading.Tasks.UniTask.WaitWhile(() =>
				{
					global::UnityEngine.ParticleSystem[] array2 = particleSystems;
					int num3 = array2.Length;
					if (num3 < 1)
					{
						return num3 > 0;
					}
					bool result = num3 > 0;
					long num4 = 0L;
					int num5;
					while (true)
					{
						global::UnityEngine.ParticleSystem particleSystem = array2[(nint)num4];
						if (particleSystem != null && particleSystem.IsAlive(withChildren: true))
						{
							return result;
						}
						num5 = array2.Length;
						if (num4 + 1L >= num5)
						{
							break;
						}
						long num6 = num4 + 1L;
						result = num4 + 1L < num5;
						num4 = num6;
					}
					return num4 + 1L < num5;
				}, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, cancellationToken);
				await global::Cysharp.Threading.Tasks.UniTask.WhenAny(uniTask, global::Cysharp.Threading.Tasks.UniTask.Delay(global::System.TimeSpan.FromSeconds(4.0), ignoreTimeScale: false, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, cancellationToken));
			}
			finally
			{
				if (effect != null)
				{
					UnityEngine.Object.Destroy(effect);
				}
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask PlayBulkHarvestRewardSEAsync(global::System.Threading.CancellationToken cancellationToken)
		{
			if (IsBulkHarvestRewardSEConfigured())
			{
				await DelayBulkHarvestEffectTimeAsync(global::Sekai.ClientConfig.Mysekai.PlayBulkHarvestRewardSETime, cancellationToken);
				global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySE(global::Sekai.ClientConfig.Mysekai.BulkHarvestRewardCueFileName);
			}
		}

		private void LoadBulkHarvestRewardSEBundleIfNeeded()
		{
			if (IsBulkHarvestRewardSEConfigured())
			{
				string bulkHarvestRewardSEAssetBundleName = _harvestModel.BulkHarvestRewardSEAssetBundleName;
				if (!global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.IsLoadedSoundBundle(bulkHarvestRewardSEAssetBundleName))
				{
					global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.LoadSoundBundle(bulkHarvestRewardSEAssetBundleName);
				}
			}
		}

		private bool IsBulkHarvestRewardSEConfigured()
		{
			if (string.IsNullOrEmpty(global::Sekai.ClientConfig.Mysekai.BulkHarvestRewardAcbFileName))
			{
				return false;
			}
			return !string.IsNullOrEmpty(global::Sekai.ClientConfig.Mysekai.BulkHarvestRewardCueFileName);
		}

		private global::Cysharp.Threading.Tasks.UniTask DelayBulkHarvestEffectTimeAsync(float seconds, global::System.Threading.CancellationToken cancellationToken)
		{
			float num = 0f;
			uint num2 = (uint)global::System.BitConverter.SingleToInt32Bits(seconds);
			uint num3 = (uint)global::System.BitConverter.SingleToInt32Bits(num);
			return global::Cysharp.Threading.Tasks.UniTask.Delay(global::System.TimeSpan.FromSeconds((seconds == num) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 & num3)) : (((num2 & 0x7FFFFFFF) > 2139095040 && (num2 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040 && (num3 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : (((num2 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : ((!(seconds > num)) ? num : seconds)))))), ignoreTimeScale: false, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, cancellationToken);
		}

		private async global::Cysharp.Threading.Tasks.UniTask FadeOutBulkHarvestAsync(global::System.Threading.CancellationToken cancellationToken)
		{
			bool isFadeOutCompleted = false;
			global::Sekai.ScreenManager.Instance.FadeIn(onFinish: () =>
			{
				isFadeOutCompleted = true;
			}, color: new global::UnityEngine.Color
			{
				r = 1f,
				g = 1f,
				b = 1f
			}, delay: 0f, duration: 0.3f);
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => isFadeOutCompleted, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, cancellationToken);
			_isBulkHarvestScreenFading = false;
		}

		private async global::Cysharp.Threading.Tasks.UniTask<bool> ApplyBulkHarvestResultAsync()
		{
			bool result;
			if (global::Sekai.Mysekai.Site.SiteManager.Instance.GetCurrentSiteId() == _harvestModel.SiteId)
			{
				ISiteController site = global::Sekai.Mysekai.Site.SiteManager.Instance.GetSite(_harvestModel.SiteId);
				if (site != null && site is HarvestSiteController)
				{
					await (site as HarvestSiteController).RespawnFixtures(_harvestModel.SiteId);
					if (global::Sekai.Mysekai.Site.SiteManager.Instance.GetCurrentSiteId() == _harvestModel.SiteId)
					{
						global::System.Collections.Generic.List<global::Sekai.Mysekai.HarvestBaseView> collisionObjects = _collisionObjects;
						if (collisionObjects != null)
						{
							_ = collisionObjects.Count;
							collisionObjects.Clear();
						}
						ScreenLayerMysekaiHarvest.HideHarvestUI();
						_harvestPlayerHeadUpDisplay.Hide();
						_avatarPresenter.HarvestPlayerPresenter.HidePlayerToolModel();
						global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.ObjectCollisionManager>.Instance.TriggerOnEnterCollisions();
						result = true;
						return result;
					}
				}
			}
			result = false;
			return result;
		}

		private async global::Cysharp.Threading.Tasks.UniTask ShowBulkHarvestResultPopAsync(global::Sekai.ApiData.UserMysekaiSiteBulkHarvestResponse response, bool isStaminaShortage, bool isToolShortage, global::System.Threading.CancellationToken cancellationToken)
		{
			if (response == null)
			{
				return;
			}
			global::System.Collections.Generic.List<global::Sekai.UserResource> obtainedDropResources = response.obtainedDropResources;
			if (obtainedDropResources == null || obtainedDropResources.Count == 0)
			{
				return;
			}
			global::Sekai.ChainDialogPlayer chainDialogPlayer = global::Sekai.ScreenManager.Instance.CreateChainDialogPlayer();
			global::System.Collections.Generic.List<global::Sekai.UserResource> list = new global::System.Collections.Generic.List<global::Sekai.UserResource>();
			global::System.Collections.Generic.List<global::Sekai.UserResource> list2 = new global::System.Collections.Generic.List<global::Sekai.UserResource>();
			global::System.Collections.Generic.List<global::Sekai.UserResource> list3 = new global::System.Collections.Generic.List<global::Sekai.UserResource>();
			global::System.Collections.Generic.List<global::Sekai.UserResource> list4 = new global::System.Collections.Generic.List<global::Sekai.UserResource>();
			global::System.Collections.Generic.List<global::Sekai.UserResource> list5 = new global::System.Collections.Generic.List<global::Sekai.UserResource>();
			foreach (global::Sekai.UserResource item in obtainedDropResources)
			{
				switch (item.resourceType)
				{
				case "mysekai_blueprint":
					list.Add(item);
					break;
				case "mysekai_music_record":
					list3.Add(item);
					break;
				case "mysekai_item":
					switch (new MysekaiItemModel(item.resourceId).MysekaiItemType)
					{
					case global::Sekai.MysekaiItemType.surplus_music_record:
						list4.Add(item);
						break;
					default:
						list5.Add(item);
						break;
					case global::Sekai.MysekaiItemType.surplus_blueprint:
						list2.Add(item);
						break;
					}
					break;
				default:
					list5.Add(item);
					break;
				}
			}
			if (list.Any())
			{
				global::Sekai.UIUtility.ShowMysekaiGetResourceSubWindowDialog(chainDialogPlayer, list, "MSG_RECEIVED_REWARD");
			}
			if (list3.Any())
			{
				global::Sekai.UIUtility.ShowMysekaiGetResourceSubWindowDialog(chainDialogPlayer, list3, "MSG_RECEIVED_REWARD");
			}
			if (list2.Any())
			{
				global::Sekai.UIUtility.ShowMysekaiGetResourceSubWindowDialog(chainDialogPlayer, list2, "MSG_RECEIVED_REWARD");
			}
			if (list4.Any())
			{
				global::Sekai.UIUtility.ShowMysekaiGetResourceSubWindowDialog(chainDialogPlayer, list4, "MSG_RECEIVED_REWARD");
			}
			if (list5.Any())
			{
				global::Sekai.ChainDialogPlayer chainDialogPlayer2 = chainDialogPlayer;
				string empty = string.Empty;
				MysekaiBulkHarvestRewardDialog mysekaiBulkHarvestRewardDialog = chainDialogPlayer2.Chain1ButtonDialog<MysekaiBulkHarvestRewardDialog>(global::Sekai.DialogType.MysekaiBulkHarvestRewardDialog, "WORD_REWARD", empty, empty, null);
				if (mysekaiBulkHarvestRewardDialog != null)
				{
					mysekaiBulkHarvestRewardDialog.Setup(list5, isStaminaShortage, isToolShortage, global::Sekai.DialogBase.OpenSE.Reward);
				}
			}
			await DelayBulkHarvestEffectTimeAsync(global::Sekai.ClientConfig.Mysekai.ShowBulkHarvestRewardDialogTime, cancellationToken);
			bool isFinishedShowReward = false;
			chainDialogPlayer.Play(null, () =>
			{
				isFinishedShowReward = true;
			});
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => isFinishedShowReward, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, cancellationToken);
		}

		private async global::Cysharp.Threading.Tasks.UniTask ShowBulkHarvestConsumedStaminaAsync(StaminaData beforeStamina)
		{
			StaminaData userMysekaiStamina = _harvestPlayerPresenter.UserMysekaiStamina;
			int normal = beforeStamina.normal;
			if (beforeStamina.enhance + normal + beforeStamina.boost <= userMysekaiStamina.boost + userMysekaiStamina.normal + userMysekaiStamina.enhance)
			{
				return;
			}
			global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeCreate(ref _staminaGageUIAnimationCancellationTokenSource);
			global::System.Threading.CancellationToken token = _staminaGageUIAnimationCancellationTokenSource.Token;
			try
			{
				_harvestPlayerHeadUpDisplay.Show();
				await _harvestPlayerHeadUpDisplay.DecreaseStaminaAnimationOverGages(beforeStamina, userMysekaiStamina, _staminaGageAwaitTime, token);
				_harvestPlayerHeadUpDisplay.Hide();
			}
			catch (global::System.Exception ex)
			{
				if (ex is global::System.OperationCanceledException)
				{
					return;
				}
				throw ex;
			}
		}

		private global::System.Collections.Generic.List<global::Sekai.Mysekai.ToolDataModel> SnapshotBulkHarvestToolStates()
		{
			global::System.Collections.ObjectModel.ReadOnlyCollection<global::Sekai.Mysekai.ToolDataModel> readOnlyCollection = (global::System.Collections.ObjectModel.ReadOnlyCollection<global::Sekai.Mysekai.ToolDataModel>)_avatarPresenter.HarvestPlayerPresenter.HarvestPlayerModel.UserToolList;
			global::System.Collections.Generic.List<global::Sekai.Mysekai.ToolDataModel> list = new global::System.Collections.Generic.List<global::Sekai.Mysekai.ToolDataModel>(((global::System.Collections.Generic.IReadOnlyCollection<global::Sekai.Mysekai.ToolDataModel>)readOnlyCollection).Count);
			foreach (ToolDataModel item in (global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.ToolDataModel>)readOnlyCollection)
			{
				list.Add(new ToolDataModel(item.MasterMysekaiTool, item.Durability, item.ToolQuantity));
			}
			return list;
		}

		private void NoticeBulkHarvestTools(global::System.Collections.Generic.List<global::Sekai.Mysekai.ToolDataModel> beforeTools)
		{
			float toolAlertRate = global::Sekai.ClientConfig.Mysekai.ToolAlertRate;
			foreach (ToolDataModel beforeTool in beforeTools)
			{
				HarvestPlayerPresenter harvestPlayerPresenter = _avatarPresenter.HarvestPlayerPresenter;
				global::Sekai.ApiData.MasterMysekaiTool masterMysekaiTool = beforeTool.MasterMysekaiTool;
				ToolDataModel toolDataModel = harvestPlayerPresenter.HarvestPlayerModel.GetToolDataModel(masterMysekaiTool.id);
				int num;
				int num2;
				if (toolDataModel != null)
				{
					num = toolDataModel.Durability;
					if (toolDataModel != null)
					{
						num2 = toolDataModel.ToolQuantity;
						goto IL_0111;
					}
				}
				else
				{
					num = 0;
				}
				num2 = 0;
				IL_0111:
				if (num2 < beforeTool.ToolQuantity)
				{
					MysekaiUtility.NoticeBrokenTool(masterMysekaiTool);
					continue;
				}
				int maxDurability = masterMysekaiTool.maxDurability;
				if ((float)beforeTool.Durability / (float)maxDurability >= toolAlertRate && (float)num / (float)maxDurability < toolAlertRate)
				{
					MysekaiUtility.NoticeWearOutTool(masterMysekaiTool);
				}
			}
		}

		private void DisposeBulkHarvest()
		{
			EnableBulkHarvestTapScreen();
			ScreenLayerMysekaiHarvest.onBulkHarvestLongPressStart = null;
			ScreenLayerMysekaiHarvest.onBulkHarvestLongPressComplete = null;
			ScreenLayerMysekaiHarvest.onBulkHarvestLongPressCancel = null;
			ScreenLayerMysekaiHarvest.onClickBulkHarvestActionCannotButton = null;
			global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose(ref _bulkHarvestCancellationTokenSource);
			_staminaGageUIAnimationCancellationTokenSource.SafeCancel();
			RemoveBulkHarvestJoyStickCancelEvent();
			EnableBulkHarvestGesture();
			CleanupBulkHarvestCamera(inheritsCurrentPose: false);
			ReturnCameraToNormalIfBulkHarvestState();
			DetachBulkHarvestToolItem();
			DestroyBulkHarvestToolTimeline();
			_bulkHarvestPhase = BulkHarvestPhase.None;
		}

		public HarvestPresenter(int siteId)
		{
			_harvestModel = new HarvestModel(siteId);
			_avatarPresenter = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player;
			_staminaGageAwaitTime = global::Sekai.ClientConfig.Mysekai.StaminaUIAnimationAwaitTime;
		}

		public void Initialize()
		{
			SetupEvent();
			global::Sekai.UserDataManager instance = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance;
			HarvestPlayerModel harvestPlayerModel = _avatarPresenter.HarvestPlayerPresenter.HarvestPlayerModel;
			global::Sekai.ApiData.UserMysekaiStamina userMysekaiStamina = instance.UserMysekaiStamina;
			harvestPlayerModel.UpdateStamina(userMysekaiStamina);
			MysekaiPlayerRankUpData.InitializeData(global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.Information.userGamedata.rank);
			_avatarPresenter.HarvestPlayerPresenter.OnUpdateHarvestPresenter = OnUpdate;
			_avatarPresenter.HarvestPlayerPresenter.OnCollisionExitHarvestPresenter = OnCollisionExit;
			_avatarPresenter.HarvestPlayerPresenter.OnCollisionEnterHarvestPresenter = OnCollisionEnter;
			ScreenLayerMysekaiHarvest.OnScreenStartAction = Refresh;
			ScreenLayerMysekaiHarvest.onClickHarvestActionButton = () =>
			{
				OnHarvestAction(HarvestToolState.Start).Forget();
			};
			ScreenLayerMysekaiHarvest.onClickHarvestActionCannotButton = () =>
			{
				OnHarvestActionCannot().Forget();
			};
			RefreshUserData();
			InitializeBulkHarvest();
			ScreenLayerMysekaiHarvest.SelectedToolView.OnClickSelectedToolButton = OnOpenToolSelector;
			ScreenLayerMysekaiHarvest.ToolSelectorViewController.OnClickToolIcon = ChangeTool;
			ScreenLayerMysekaiHarvest.ToolSelectorViewController.OnClickCoverAction = () =>
			{
				ChangeTool(ScreenLayerMysekaiHarvest.ToolSelectorViewController.GetCurrentTool());
			};
			_harvestPlayerHeadUpDisplay = ScreenLayerMysekaiHUD.HarvestPlayerHeadUpDisplay;
			_harvestPlayerHeadUpDisplay.Init();
			int normalStamina = userMysekaiStamina.normalStamina;
			int enhanceStamina = userMysekaiStamina.enhanceStamina;
			int boostStamina = userMysekaiStamina.boostStamina;
			StaminaData staminaData = default;
			(float, float, float) staminaGageRate = HarvestUtility.GetStaminaGageRate(new StaminaData(normalStamina, enhanceStamina, boostStamina));
			bool flag = MysekaiUtility.HasMysekaiColorfulPass();
			HarvestPlayerHeadUpDisplay harvestPlayerHeadUpDisplay = _harvestPlayerHeadUpDisplay;
			int boostStamina2 = userMysekaiStamina.boostStamina;
			float staminaRate = default;
			if (flag)
			{
				staminaRate = ((boostStamina2 <= 0) ? staminaGageRate.Item2 : staminaGageRate.Item3);
			}
			else if (boostStamina2 <= 0)
			{
				(staminaRate, _, _) = staminaGageRate;
			}
			else
			{
				staminaRate = staminaGageRate.Item3;
			}
			harvestPlayerHeadUpDisplay.UpdateStaminaDecreaseGage(staminaRate);
			global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeCreate(ref _harvestPlayerHUDCancellationTokenSource);
			HarvestPlayerPresenter harvestPlayerPresenter = _avatarPresenter.HarvestPlayerPresenter;
			_harvestPlayerHeadUpDisplay.SetupStaminaGage(harvestPlayerPresenter.UserMysekaiStamina);
			_collisionObjects = new global::System.Collections.Generic.List<global::Sekai.Mysekai.HarvestBaseView>();
		}

		private void SetupEvent()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Register(MysekaiEventType.UpdateHarvestUser, UpdateHarvestUserData);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Register(MysekaiEventType.UpdateHarvestObject, UpdateHarvestObjectData);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Register(MysekaiEventType.HarvestAnimationEvent, OnAnimationEvent);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Register(MysekaiEventType.CreateHarvestLogData, CreateHarvestLogData);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Register(MysekaiEventType.ChangeGameState, OnChangeGameState);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Register(MysekaiEventType.RefreshBulkHarvestAvailability, OnRefreshBulkHarvestAvailability);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Register(MysekaiEventType.ChangeBulkHarvestTargetSetting, OnChangeBulkHarvestTargetSetting);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Register(MysekaiEventType.UpdateHarvestUser, OnUpdateHarvestUserForBulkHarvest);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Register(MysekaiEventType.UpdateHarvestObject, OnUpdateHarvestObjectForBulkHarvest);
		}

		public void Refresh()
		{
			RefreshUserData();
			RefreshHarvestView();
			RefreshBulkHarvestButtonAvailability();
		}

		private void RefreshUserData()
		{
			MysekaiLocalCacheData mysekaiLocalCacheData = MysekaiLocalCacheData.LocalFromStorage();
			PlayerAvatarPresenter avatarPresenter = _avatarPresenter;
			global::System.Collections.Generic.Dictionary<global::Sekai.MysekaiToolType, int> toolUseHistory = mysekaiLocalCacheData.ToolUseHistory;
			HarvestPlayerPresenter harvestPlayerPresenter = avatarPresenter.HarvestPlayerPresenter;
			global::Sekai.ApiData.UserMysekaiTool[] userMysekaiTools = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiTools;
			global::Sekai.ApiData.MasterMysekaiTool[] mysekaiTools = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiTools();
			harvestPlayerPresenter.HarvestPlayerModel.RefreshUsedTool(toolUseHistory, userMysekaiTools, mysekaiTools);
			_avatarPresenter.HarvestPlayerPresenter.RefreshUserDataFromServer(global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiStamina, global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiTools, global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiTools(), HarvestUserDataManager.Instance.GetUnSynchronizedStaminaData());
		}

		private void RefreshHarvestView()
		{
			if (!(_avatarPresenter.HarvestPlayerPresenter.HarvestPlayerModel.HarvestPlayerLocalData.TargetHarvestBaseView?.UniqueId == null))
			{
				HarvestBaseView harvestBaseView = _collisionObjects.FirstOrDefault((HarvestBaseView x) =>
				{
					HarvestBaseView targetHarvestBaseView = _avatarPresenter.HarvestPlayerPresenter.HarvestPlayerModel.HarvestPlayerLocalData.TargetHarvestBaseView;
					return x.UniqueId == targetHarvestBaseView?.UniqueId;
				});
				if (!(harvestBaseView == null))
				{
					OnChangeTargetHarvestObject(harvestBaseView);
				}
			}
		}

		private void OnChangeGameState(MysekaiEventDataBase obj)
		{
			if (obj == null || !(obj is ChangeGameStateEventData))
			{
				return;
			}
			ChangeGameStateEventData changeGameStateEventData = obj as ChangeGameStateEventData;
			GameStateType nextState = changeGameStateEventData.NextState;
			if (nextState == GameStateType.LearnSiteEnvironment)
			{
				if (MysekaiTutorialManager.IsTutorial)
				{
					return;
				}
				SiteEnvironmentUtility.ExecuteReleaseAPI(_harvestModel.SiteId);
				PlayLearnEnvironment(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiPhenomena(global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.TodayMysekaiPhenomenaId)).Forget();
				nextState = changeGameStateEventData.NextState;
			}
			if (nextState == GameStateType.SiteMove)
			{
				CancelBulkHarvestForSiteMove();
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask PlayLearnEnvironment(global::Sekai.ApiData.MasterMysekaiPhenomena phenomena)
		{
			await new LearnSiteEnvironmentEffectPlayer(phenomena).Play();
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.GameStateManager>.Instance.ChangeState(GameStateType.Normal);
			TryShowBulkHarvestRuleSlide();
		}

		private void OnOpenToolSelector()
		{
			global::System.Collections.Generic.List<global::Sekai.Mysekai.ToolDataModel> targetTools = _avatarPresenter.HarvestPlayerPresenter.HarvestPlayerModel.GetTargetTools();
			if (targetTools == null || targetTools.Count >= 2)
			{
				global::System.Collections.Generic.List<global::Sekai.Mysekai.ToolDataModel> list = targetTools.Distinct((ToolDataModel x) => x.MasterMysekaiTool.id).ToList();
				ToolDataModel selectTool = _avatarPresenter.HarvestPlayerPresenter.SelectToolDataModel();
				int selectToolIndex = list.FindIndex((ToolDataModel x) =>
				{
					global::Sekai.ApiData.MasterMysekaiTool masterMysekaiTool = x.MasterMysekaiTool;
					global::Sekai.ApiData.MasterMysekaiTool masterMysekaiTool2 = selectTool.MasterMysekaiTool;
					return masterMysekaiTool.id == masterMysekaiTool2.id;
				});
				ScreenLayerMysekaiHarvest.ToolSelectorViewController.Show(list, selectToolIndex);
				ScreenLayerMysekaiHarvest.SelectedToolView.Hide();
				ScreenLayerMysekaiHarvest.SetToolSelectorOpen(isOpen: true);
			}
		}

		private void UpdateHarvestUserData(MysekaiEventDataBase mysekaiEventDataBase)
		{
			_avatarPresenter.HarvestPlayerPresenter.RefreshUserDataFromServer(global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiStamina, global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiTools, global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiTools(), HarvestUserDataManager.Instance.GetUnSynchronizedStaminaData());
		}

		private void UpdateHarvestObjectData(MysekaiEventDataBase mysekaiEventDataBase)
		{
			if (mysekaiEventDataBase != null && mysekaiEventDataBase is UpdateHarvestObjectEventData && mysekaiEventDataBase is UpdateHarvestObjectEventData updateHarvestObjectEventData)
			{
				HarvestObjectDataManager.Instance.GetHarvestObjectPresenter(positionX: updateHarvestObjectEventData.PositionX, positionZ: updateHarvestObjectEventData.PositionZ, siteId: updateHarvestObjectEventData.SiteId)?.SynchronizedTargetBeforeDropItems();
			}
		}

		private void OnAnimationEvent(MysekaiEventDataBase mysekaiEventDataBase)
		{
			if (mysekaiEventDataBase == null || !(mysekaiEventDataBase is HarvestAnimationEventData) || !(mysekaiEventDataBase is HarvestAnimationEventData harvestAnimationEventData))
			{
				return;
			}
			if (_avatarPresenter.HarvestPlayerPresenter.HarvestPlayerModel.ExistsTargetHarvestBase)
			{
				StaminaData userMysekaiStamina = _avatarPresenter.HarvestPlayerPresenter.UserMysekaiStamina;
				MysekaiUniqueID mysekaiUniqueID = _avatarPresenter.HarvestPlayerPresenter.TargetHarvestObjectUid();
				if (mysekaiUniqueID == null)
				{
					return;
				}
				HarvestObjectPresenter harvestObjectPresenter = HarvestObjectDataManager.Instance.GetHarvestObjectPresenter(mysekaiUniqueID);
				if (harvestObjectPresenter == null || harvestObjectPresenter.HarvestObjectModel.HarvestFixtureStatus == global::Sekai.UserMysekaiSiteHarvestFixtureStatus.harvested)
				{
					return;
				}
				switch (harvestAnimationEventData.AnimationEventType)
				{
				case AnimationEventType.EffectOnly:
					PlayDamageEffect(userMysekaiStamina.IsHasBoostStaminaOrEnhanceStamina);
					return;
				case AnimationEventType.PostStartAction:
				{
					MysekaiUniqueID uid = _avatarPresenter.HarvestPlayerPresenter.TargetHarvestObjectUid();
					HarvestObjectDataManager.Instance.GetHarvestObjectPresenter(uid).PostStartAction();
					return;
				}
				}
				global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeCreate(ref _harvestPlayerHUDCancellationTokenSource);
				OnReceiveHarvestAnimationEvent(userMysekaiStamina, harvestObjectPresenter);
				StaminaData userMysekaiStamina2 = _avatarPresenter.HarvestPlayerPresenter.UserMysekaiStamina;
				StaminaData staminaData = _avatarPresenter.HarvestPlayerPresenter.BeforeUserMysekaiStamina - userMysekaiStamina2;
				bool flag = global::Sekai.EventBreakTimeUtility.IsBreakTimeOverMaxWithLocal();
				int localBreakTimePointIncrease = HarvestUserDataManager.Instance.GetLocalBreakTimePointIncrease();
				int increaseAmount = CalculateBreakTimePointIncrease(staminaData, harvestObjectPresenter.MysekaiSiteHarvestFixtureType);
				int serverBreakTimePoint = HarvestUserDataManager.Instance.GetServerBreakTimePoint();
				int num = global::Sekai.EventBreakTimeUtility.CalculateUpdatedLocalIncrease(increaseAmount, localBreakTimePointIncrease);
				if (num - localBreakTimePointIncrease >= 1)
				{
					HarvestUserDataManager.Instance.AddBreakTimeLocalIncreaseStack(num - localBreakTimePointIncrease, serverBreakTimePoint);
				}
				if (global::Sekai.EventBreakTimeUtility.CheckCrossedBorder(serverBreakTimePoint + localBreakTimePointIncrease, HarvestUserDataManager.Instance.GetLocalBreakTimePointIncrease() + serverBreakTimePoint))
				{
					EventBreakTimeNotificationManager.Instance.ShowBorderNotification();
				}
				if (NeedsShowEventBreakTimeNotification(!flag))
				{
					EventBreakTimeNotificationManager.Instance.ShowBreakTimeNotification();
					global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.ChangeState(PlayerActionState.Idle);
				}
				_avatarPresenter.HarvestPlayerPresenter.AddActiveStamina(staminaData);
				UpdateStaminaViewAnimation(_harvestPlayerHUDCancellationTokenSource.Token).Forget();
				DecreaseStaminaAnimation(_staminaGageAwaitTime).Forget();
			}
			else
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.ActionData.SetInterceptFlag(flag: true);
				_harvestPlayerHeadUpDisplay.Hide();
			}
		}

		private void PostStartPlayerActionToObject(HarvestObjectPresenter targetObjectPresenter)
		{
			targetObjectPresenter.PostStartAction();
		}

		private bool NeedsShowEventBreakTimeNotification(bool wasUnderMaxBeforeHarvest)
		{
			if (!MysekaiTutorialManager.IsTutorial && wasUnderMaxBeforeHarvest)
			{
				return global::Sekai.EventBreakTimeUtility.IsBreakTimeOverMaxWithLocal();
			}
			return false;
		}

		private int CalculateBreakTimePointIncrease(StaminaData staminaCost, global::Sekai.MysekaiSiteHarvestFixtureType fixtureType)
		{
			global::Sekai.UserEventBreakTime userEventBreakTime = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetUserEventBreakTime();
			int num;
			if (userEventBreakTime != null)
			{
				global::Sekai.MasterEvent masterEvent = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterEvent(userEventBreakTime.eventId);
				if (masterEvent == null)
				{
					num = 0;
				}
				else if (!((int?)masterEvent.eventBreakTimeId).HasValue)
				{
					num = 0;
				}
				else
				{
					global::System.Collections.Generic.List<global::Sekai.ApiData.MasterEventBreakTimeMysekaiStamina> masterEventBreakTimeMysekaiStaminas = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterEventBreakTimeMysekaiStaminas(masterEvent.eventBreakTimeId.Value);
					global::System.Collections.Generic.Dictionary<global::Sekai.MysekaiStaminaType, int> dictionary;
					if (masterEventBreakTimeMysekaiStaminas == null)
					{
						dictionary = null;
					}
					else
					{
						dictionary = new global::System.Collections.Generic.Dictionary<global::Sekai.MysekaiStaminaType, int>();
						foreach (global::Sekai.ApiData.MasterEventBreakTimeMysekaiStamina item in masterEventBreakTimeMysekaiStaminas)
						{
							if (item.EventBreakTimeHarvestFixtureType == (global::Sekai.EventBreakTimeHarvestFixtureType)(((fixtureType != global::Sekai.MysekaiSiteHarvestFixtureType.birthday_plant) ? 1 : 0) & 1) && !dictionary.ContainsKey(item.MysekaiStaminaType))
							{
								dictionary[item.MysekaiStaminaType] = item.breakTimePoint;
							}
						}
					}
					_003C_003Ec__DisplayClass102_0 obj;
					if (staminaCost.boost >= 1)
					{
						obj = new _003C_003Ec__DisplayClass102_0
						{
							coefficientMap = dictionary
						};
						num = _003CCalculateBreakTimePointIncrease_003Eg__GetCoefficient_007C102_0(global::Sekai.MysekaiStaminaType.boost, ref obj) * staminaCost.boost;
					}
					else
					{
						_003C_003Ec__DisplayClass102_0 obj2 = new _003C_003Ec__DisplayClass102_0
						{
							coefficientMap = dictionary
						};
						num = 0;
						obj = obj2;
					}
					if (staminaCost.enhance >= 1)
					{
						num += _003CCalculateBreakTimePointIncrease_003Eg__GetCoefficient_007C102_0(global::Sekai.MysekaiStaminaType.enhance, ref obj) * staminaCost.enhance;
					}
					if (staminaCost.normal >= 1)
					{
						num += _003CCalculateBreakTimePointIncrease_003Eg__GetCoefficient_007C102_0(global::Sekai.MysekaiStaminaType.normal, ref obj) * staminaCost.normal;
					}
				}
			}
			else
			{
				num = 0;
			}
			return num;
		}

		private void ChangeTool(ToolDataModel toolDataModel)
		{
			ScreenLayerMysekaiHarvest.ToolSelectorViewController.Hide();
			ScreenLayerMysekaiHarvest.SetToolSelectorOpen(isOpen: false);
			HarvestPlayerPresenter harvestPlayerPresenter = _avatarPresenter.HarvestPlayerPresenter;
			if (toolDataModel != null)
			{
				harvestPlayerPresenter.HarvestPlayerModel.SetSelectTool(toolDataModel);
				MysekaiUniqueID mysekaiUniqueID = _avatarPresenter.HarvestPlayerPresenter.TargetHarvestObjectUid();
				if (mysekaiUniqueID == null)
				{
					return;
				}
				HarvestObjectPresenter harvestObjectPresenter = HarvestObjectDataManager.Instance.GetHarvestObjectPresenter(mysekaiUniqueID);
				if (harvestObjectPresenter != null)
				{
					HarvestObjectModel harvestObjectModel = harvestObjectPresenter.HarvestObjectModel;
					if (harvestObjectModel != null)
					{
						_avatarPresenter.HarvestPlayerPresenter.ShowPlayerToolModel(toolDataModel, harvestObjectModel.MysekaiSiteHarvestFixtureType);
						global::Sekai.UserMysekaiSiteHarvestFixtureStatus harvestFixtureStatus = harvestObjectModel.HarvestFixtureStatus;
						ScreenLayerMysekaiHarvest.SelectedToolView.gameObject.SetActive(harvestFixtureStatus != global::Sekai.UserMysekaiSiteHarvestFixtureStatus.harvested);
						ScreenLayerMysekaiHarvest.SelectedToolView.UpdateContent(toolDataModel);
						ScreenLayerMysekaiHarvest.ToolSelectorViewController.UpdateToolName(toolDataModel.MasterMysekaiTool, isFadeHide: true);
						global::System.Collections.Generic.Dictionary<global::Sekai.MysekaiToolType, int> usedTools = _avatarPresenter.HarvestPlayerPresenter.HarvestPlayerModel.GetUsedTools();
						MysekaiLocalCacheData.LocalFromStorage().ToolUseHistory = usedTools;
						MysekaiLocalCacheData.SaveToStorage();
					}
				}
			}
			else
			{
				harvestPlayerPresenter.HidePlayerToolModel();
			}
		}

		private bool CanTutorialHarvest(ToolDataModel selectTool, global::Sekai.ApiData.MasterMysekaiSiteHarvestFixture targetObjectMaster)
		{
			int usedStamina = GetUsedStamina(selectTool, targetObjectMaster);
			if (global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.StaminaLimited.CanHarvest(targetObjectMaster.id, usedStamina))
			{
				return true;
			}
			if (!global::Sekai.ScreenManager.Instance.GetActiveDialog<global::Sekai.MysekaiAlertSubWindowDialog>())
			{
				global::Sekai.MysekaiAlertSubWindowDialog mysekaiAlertSubWindowDialog = global::Sekai.ScreenManager.Instance.ShowSubWindowDialog<global::Sekai.MysekaiAlertSubWindowDialog>(global::Sekai.WordingManager.Get("MSG_TUTORIAL_HARVEST_LIMIT"), null, allowCloseExternal: false, global::Sekai.DialogType.MysekaiAlertSubWindowDialog);
			}
			return false;
		}

		private async global::Cysharp.Threading.Tasks.UniTask OnHarvestAction(HarvestToolState harvestToolState = HarvestToolState.None)
		{
			if (_bulkHarvestPhase == BulkHarvestPhase.None)
			{
				if (!ScreenLayerMysekaiHarvest.IsCoolDown)
				{
					await PlayHarvestAction().SuppressCancellationThrow();
				}
				else
				{
					_isSustain = true;
				}
			}
		}

		private void ChangeStaminaAisac(StaminaData staminaData)
		{
			bool isHasBoostStaminaOrEnhanceStamina = ((StaminaData)staminaData).IsHasBoostStaminaOrEnhanceStamina;
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.UpdateMysekaiAisacSE("MYSEKAI_BOOST_STAMINA", (!isHasBoostStaminaOrEnhanceStamina) ? 0f : 1f);
		}

		private async global::Cysharp.Threading.Tasks.UniTask PlayHarvestAction()
		{
			HarvestToolState harvestToolState = HarvestToolState.None;
			MysekaiUniqueID mysekaiUniqueID = _avatarPresenter.HarvestPlayerPresenter.TargetHarvestObjectUid();
			if (mysekaiUniqueID == null)
			{
				global::CP.LogUtility.LogError("対象の採取オブジェクトが取得できない");
				return;
			}
			HarvestObjectPresenter targetObjectPresenter = HarvestObjectDataManager.Instance.GetHarvestObjectPresenter(mysekaiUniqueID);
			if (targetObjectPresenter != null)
			{
				global::Sekai.ApiData.MasterMysekaiSiteHarvestFixture masterMysekaiSiteHarvestFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiSiteHarvestFixtures().FirstOrDefault((global::Sekai.ApiData.MasterMysekaiSiteHarvestFixture x) =>
				{
					HarvestObjectModel harvestObjectModel3 = targetObjectPresenter.HarvestObjectModel;
					return x.id == harvestObjectModel3.MysekaiSiteAreaFixtureId;
				});
				if (masterMysekaiSiteHarvestFixture != null)
				{
					HarvestObjectModel targetHarvestObjectModel = HarvestObjectDataManager.Instance.GetHarvestObjectPresenter(_avatarPresenter.HarvestPlayerPresenter.TargetHarvestObjectUid())?.HarvestObjectModel;
					HarvestObjectModel harvestObjectModel = targetHarvestObjectModel;
					if (harvestObjectModel != null)
					{
						if (harvestObjectModel.HarvestFixtureStatus == global::Sekai.UserMysekaiSiteHarvestFixtureStatus.harvested)
						{
							global::CP.LogUtility.LogError($"対象のModelが破壊済みです UID:{harvestObjectModel.Uid}");
							return;
						}
						ToolDataModel selectTool;
						if (ScreenLayerMysekaiHarvest.ToolSelectorViewController.IsOpenToolSelector)
						{
							selectTool = ScreenLayerMysekaiHarvest.ToolSelectorViewController.GetCurrentTool();
							ChangeTool(selectTool);
						}
						else
						{
							selectTool = _avatarPresenter.HarvestPlayerPresenter.SelectToolDataModel();
							ChangeTool(selectTool);
						}
						if (MysekaiTutorialManager.IsTutorial && !CanTutorialHarvest(selectTool, masterMysekaiSiteHarvestFixture))
						{
							return;
						}
						StaminaData userMysekaiStamina = _avatarPresenter.HarvestPlayerPresenter.UserMysekaiStamina;
						bool flag = CanAttackRemainStamina(selectTool, masterMysekaiSiteHarvestFixture, targetHarvestObjectModel);
						if (!userMysekaiStamina.IsEmptyStamina && flag)
						{
							ToolDataModel toolDataModel = selectTool;
							if (toolDataModel != null && harvestToolState == HarvestToolState.None)
							{
								harvestToolState = ((!HarvestUtility.IsSustainableTool(toolDataModel.MasterMysekaiTool.id)) ? HarvestToolState.Loop : HarvestToolState.Start);
							}
							int playHarvestActionCallId = _playHarvestActionCallId;
							_playHarvestActionCallId = playHarvestActionCallId + 1;
							int callId = playHarvestActionCallId + 1;
							global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.GameStateManager>.Instance.ChangeState(GameStateType.Harvest);
							global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.ChangeState(PlayerActionState.Harvest);
							global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.ActionData.SetInterceptFlag(flag: false);
							PlayerAvatarPresenter avatarPresenter = _avatarPresenter;
							HarvestObjectPresenter harvestObjectPresenter = targetObjectPresenter;
							avatarPresenter.HarvestPlayerPresenter.ChangeCameraModeFromFixtureType(harvestObjectPresenter.MysekaiSiteHarvestFixtureType);
							ScreenLayerMysekaiHarvest.EnableMysekaiHarvestButton(enable: false);
							ChangeStaminaAisac(userMysekaiStamina);
							global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeCreate(ref _playerEndMotionCts);
							global::System.Threading.CancellationTokenSource playerEndMotionCts = _playerEndMotionCts;
							try
							{
								if (harvestToolState == HarvestToolState.Start)
								{
									await _avatarPresenter.HarvestPlayerPresenter.PrePlayerHarvestMotion(targetObjectPresenter, targetHarvestObjectModel.MysekaiSiteHarvestFixtureType, playerEndMotionCts.Token);
									_avatarPresenter.HarvestPlayerPresenter.PlayHarvestMotion(selectTool, harvestToolState).Forget();
									await PlayAnimationHarvestUI(selectTool, harvestToolState);
									harvestToolState = HarvestToolState.Loop;
								}
								float animationSpeed = _avatarPresenter.HarvestPlayerPresenter.GetAnimationSpeed();
								_avatarPresenter.HarvestPlayerPresenter.SetAnimationSpeed(animationSpeed);
								_avatarPresenter.HarvestPlayerPresenter.HarvestPlayerModel.IsAutoChangedTool = false;
								do
								{
									await _avatarPresenter.HarvestPlayerPresenter.PrePlayerHarvestMotion(targetObjectPresenter, targetHarvestObjectModel.MysekaiSiteHarvestFixtureType, playerEndMotionCts.Token);
									_avatarPresenter.HarvestPlayerPresenter.PlayHarvestMotion(selectTool, harvestToolState).Forget();
									float animationSpeed2 = _avatarPresenter.HarvestPlayerPresenter.GetAnimationSpeed();
									_avatarPresenter.HarvestPlayerPresenter.SetAnimationSpeed(animationSpeed2);
									_staminaGageUIAnimationCancellationTokenSource.SafeCancel();
									_harvestPlayerHeadUpDisplay.Show();
									targetObjectPresenter.OnPlayerActionStart(animationSpeed2);
									if (_avatarPresenter.HarvestPlayerPresenter.HarvestPlayerModel.UserMysekaiStaminaLocal.GetStamina().IsHasBoostStaminaOrEnhanceStamina)
									{
										global::UnityEngine.Vector3 position = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.Position;
										global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EffectManager>.Instance.Emit(EffectType.UseBoostOrEnhanceStaminaPlayerEffect, position);
									}
									await PlayAnimationHarvestUI(selectTool, harvestToolState);
								}
								while (CanContinueAction());
								global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.ActionData.SetInterceptFlag(flag: true);
								if (harvestToolState != HarvestToolState.None && !playerEndMotionCts.IsCancellationRequested)
								{
									await _avatarPresenter.HarvestPlayerPresenter.PlayHarvestEndMotion(targetObjectPresenter, selectTool, HarvestToolState.End, playerEndMotionCts);
								}
								HarvestObjectModel harvestObjectModel2 = HarvestObjectDataManager.Instance.GetHarvestObjectPresenter(_avatarPresenter.HarvestPlayerPresenter.TargetHarvestObjectUid())?.HarvestObjectModel;
								if (harvestObjectModel2 != null && harvestObjectModel2.HarvestFixtureStatus != global::Sekai.UserMysekaiSiteHarvestFixtureStatus.harvested)
								{
									UpdateHarvestUI(harvestObjectModel2);
									return;
								}
								global::System.Collections.Generic.List<global::Sekai.Mysekai.HarvestBaseView> collisionObjects = _collisionObjects;
								_ = collisionObjects.Count;
								collisionObjects.Clear();
								ScreenLayerMysekaiHarvest.HideHarvestUI();
								global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.ObjectCollisionManager>.Instance.TriggerOnEnterCollisions();
								return;
							}
							finally
							{
								if (_playHarvestActionCallId != callId)
								{
									if (_playerEndMotionCts == playerEndMotionCts)
									{
										global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose(ref _playerEndMotionCts);
									}
								}
								else
								{
									global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.ActionData.SetInterceptFlag(flag: true);
									global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.ChangeState(PlayerActionState.Idle);
									global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.GameStateManager>.Instance.ChangeState(GameStateType.Normal);
									_avatarPresenter.HarvestPlayerPresenter.ChangeCameraMode(CameraStateType.Normal);
									_isSustain = false;
									ScreenLayerMysekaiHarvest.EnableMysekaiHarvestButton(enable: true);
									_avatarPresenter.HarvestPlayerPresenter.SetAnimationSpeed(1f);
									if (!CheckNeedHideTool(selectTool))
									{
										if (_playerEndMotionCts == playerEndMotionCts)
										{
											global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose(ref _playerEndMotionCts);
										}
									}
									else
									{
										_avatarPresenter.HarvestPlayerPresenter.HidePlayerToolModel();
										if (_playerEndMotionCts == playerEndMotionCts)
										{
											global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose(ref _playerEndMotionCts);
										}
									}
								}
							}
						}
						_harvestPlayerHeadUpDisplay.LackOfStamina();
						global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySE("se_emo_surprise");
					}
					else
					{
						global::CP.LogUtility.LogError("対象のModelが取得できません");
					}
				}
				else
				{
					global::CP.LogUtility.LogError($"対象のMasterが取得できない ID:{targetObjectPresenter.HarvestObjectModel.MysekaiSiteAreaFixtureId}");
				}
			}
			else
			{
				global::CP.LogUtility.LogError($"対象のPresenterが取得できない UID:{mysekaiUniqueID}");
			}
		}

		private bool CheckNeedHideTool(ToolDataModel selectTool)
		{
			if (selectTool != null)
			{
				if (selectTool.ToolType == global::Sekai.MysekaiToolType.none)
				{
					return false;
				}
				return _collisionObjects.OfType<HarvestBaseView>().All((HarvestBaseView x) => HarvestUtility.MaterialTypeToToolType(x.MysekaiSiteHarvestFixtureType) == global::Sekai.MysekaiToolType.none);
			}
			return false;
		}

		private async global::Cysharp.Threading.Tasks.UniTask OnHarvestActionCannot()
		{
			balloonAnimationcts?.Cancel();
			balloonAnimationcts = new global::System.Threading.CancellationTokenSource();
			balloonAnimationcts.Token.ThrowIfCancellationRequested();
			global::UnityEngine.CanvasGroup balloonCg = ScreenLayerMysekaiHarvest.ToolNotHaveBalloon.GetComponent<global::UnityEngine.CanvasGroup>();
			ScreenLayerMysekaiHarvest.ToolNotHaveBalloon.MessageText = global::Sekai.WordingManager.Get("MSG_NOT_HAVE_TOOL");
			ScreenLayerMysekaiHarvest.ToolNotHaveBalloon.Enable = true;
			balloonCg.alpha = 0f;
			await balloonCg.DOFade(1f, 0.1f).ToAwaiter();
			await global::Cysharp.Threading.Tasks.UniTask.Delay(global::System.TimeSpan.FromSeconds(2.0), ignoreTimeScale: false, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, balloonAnimationcts.Token);
			balloonCg.alpha = 0f;
			await balloonCg.DOFade(1f, 0.1f).ToAwaiter(balloonAnimationcts.Token);
			ScreenLayerMysekaiHarvest.ToolNotHaveBalloon.Enable = false;
		}

		private bool CanAttackRemainStamina(ToolDataModel selectTool, global::Sekai.ApiData.MasterMysekaiSiteHarvestFixture targetObjectMaster, HarvestObjectModel targetObjectModel)
		{
			StaminaData stamina = _avatarPresenter.HarvestPlayerPresenter.HarvestPlayerModel.UserMysekaiStaminaLocal.GetStamina();
			if (selectTool != null)
			{
				if (targetObjectModel.IsLastAttack || targetObjectModel.Hp > 0)
				{
					if (stamina.SumStamina < selectTool.MasterMysekaiTool.attackPower)
					{
						return stamina.SumStamina >= targetObjectModel.Hp;
					}
					return true;
				}
				return stamina.SumStamina >= targetObjectMaster.lastAttackStamina;
			}
			return stamina.SumStamina >= targetObjectMaster.lastAttackStamina;
		}

		private int GetUsedStamina(ToolDataModel selectTool, global::Sekai.ApiData.MasterMysekaiSiteHarvestFixture targetObjectMaster)
		{
			return selectTool?.MasterMysekaiTool.attackPower ?? targetObjectMaster.lastAttackStamina;
		}

		private async global::Cysharp.Threading.Tasks.UniTask PlayAnimationHarvestUI(ToolDataModel selectTool, HarvestToolState harvestToolState = HarvestToolState.None)
		{
			MysekaiUniqueID mysekaiUniqueID = _avatarPresenter.HarvestPlayerPresenter.TargetHarvestObjectUid();
			if (mysekaiUniqueID == null)
			{
				return;
			}
			HarvestObjectModel harvestObjectModel = HarvestObjectDataManager.Instance.GetHarvestObjectPresenter(mysekaiUniqueID)?.HarvestObjectModel;
			await ScreenLayerMysekaiHarvest.ClickHarvestButton(selectTool, harvestObjectModel.MysekaiSiteHarvestFixtureType, _avatarPresenter.HarvestPlayerPresenter.UserMysekaiStamina, harvestToolState);
			if (_avatarPresenter.HarvestPlayerPresenter.HarvestPlayerModel.ExistsTargetHarvestBase)
			{
				if (selectTool == null || selectTool.ToolQuantity <= 0)
				{
					_avatarPresenter.HarvestPlayerPresenter.HidePlayerToolModel();
				}
			}
			else
			{
				_harvestPlayerHeadUpDisplay.Hide();
			}
		}

		private bool CanContinueAction()
		{
			if (ScreenLayerMysekaiHarvest.HarvestActionButton.IsLongTap || _isSustain)
			{
				PlayerAvatarPresenter avatarPresenter = _avatarPresenter;
				_isSustain = false;
				MysekaiUniqueID mysekaiUniqueID = avatarPresenter.HarvestPlayerPresenter.TargetHarvestObjectUid();
				if (!(mysekaiUniqueID == null))
				{
					HarvestObjectModel targetObjectModel = HarvestObjectDataManager.Instance.GetHarvestObjectPresenter(mysekaiUniqueID)?.HarvestObjectModel;
					HarvestObjectModel harvestObjectModel = targetObjectModel;
					if (harvestObjectModel != null)
					{
						if (harvestObjectModel.HarvestFixtureStatus != global::Sekai.UserMysekaiSiteHarvestFixtureStatus.harvested)
						{
							HarvestPlayerPresenter harvestPlayerPresenter = _avatarPresenter.HarvestPlayerPresenter;
							if (!harvestPlayerPresenter.HarvestPlayerModel.IsAutoChangedTool)
							{
								ToolDataModel toolDataModel = harvestPlayerPresenter.SelectToolDataModel();
								if (toolDataModel == null)
								{
									return false;
								}
								if (toolDataModel.ToolQuantity >= 1)
								{
									global::Sekai.ApiData.MasterMysekaiSiteHarvestFixture masterMysekaiSiteHarvestFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiSiteHarvestFixtures().FirstOrDefault((global::Sekai.ApiData.MasterMysekaiSiteHarvestFixture x) =>
									{
										HarvestObjectModel harvestObjectModel2 = targetObjectModel;
										return x.id == harvestObjectModel2.MysekaiSiteAreaFixtureId;
									});
									if (masterMysekaiSiteHarvestFixture != null)
									{
										if ((!MysekaiTutorialManager.IsTutorial || CanTutorialHarvest(toolDataModel, masterMysekaiSiteHarvestFixture)) && !_avatarPresenter.HarvestPlayerPresenter.UserMysekaiStamina.IsEmptyStamina)
										{
											return CanAttackRemainStamina(toolDataModel, masterMysekaiSiteHarvestFixture, targetObjectModel);
										}
									}
									else
									{
										global::CP.LogUtility.LogError($"{targetObjectModel.MysekaiSiteAreaFixtureId}がマスターデータに存在しません");
									}
								}
							}
						}
					}
					else
					{
						global::CP.LogUtility.LogError($"{mysekaiUniqueID}のモデルが存在しません");
					}
				}
			}
			return false;
		}

		private void UpdateHarvestUI(HarvestObjectModel targetObjectModel)
		{
			int targetToolCount = _avatarPresenter.HarvestPlayerPresenter.HarvestPlayerModel.GetTargetTools()?.Count ?? 0;
			ToolDataModel toolDataModel = _avatarPresenter.HarvestPlayerPresenter.SelectToolDataModel();
			global::Sekai.UserMysekaiSiteHarvestFixtureStatus harvestFixtureStatus = targetObjectModel.HarvestFixtureStatus;
			ScreenLayerMysekaiHarvest screenLayerMysekaiHarvest = ScreenLayerMysekaiHarvest;
			if (harvestFixtureStatus == global::Sekai.UserMysekaiSiteHarvestFixtureStatus.harvested)
			{
				screenLayerMysekaiHarvest.HideHarvestUI();
				return;
			}
			screenLayerMysekaiHarvest.ShowHarvestUI(toolDataModel, targetToolCount, targetObjectModel.MysekaiSiteHarvestFixtureType, _harvestPlayerHUDCancellationTokenSource.Token).Forget();
			StaminaData userMysekaiStamina = _avatarPresenter.HarvestPlayerPresenter.UserMysekaiStamina;
			if (userMysekaiStamina.IsEmptyStamina)
			{
				_harvestPlayerHeadUpDisplay.Show();
			}
			bool flag = HarvestUtility.HasToolRequiredForHarvest(toolDataModel, targetObjectModel.MysekaiSiteHarvestFixtureType);
			bool flag2 = HasStaminaAvailableForHarvest(targetObjectModel, userMysekaiStamina, toolDataModel);
			ScreenLayerMysekaiHarvest.HarvestActionButton.SetActionButtonEnable(flag);
			HarvestActionButton harvestActionButton = ScreenLayerMysekaiHarvest.HarvestActionButton;
			if (harvestActionButton is null)
			{
				throw new global::System.NullReferenceException();
			}
			harvestActionButton.SetCover(!flag || !flag2);
			ScreenLayerMysekaiHarvest.HarvestActionCannotButton.SetActive(!flag);
		}

		private bool HasStaminaAvailableForHarvest(HarvestObjectModel harvestObjectModel, StaminaData staminaData, ToolDataModel selectTool)
		{
			if (harvestObjectModel.Hp == 0 && harvestObjectModel.HarvestFixtureStatus != global::Sekai.UserMysekaiSiteHarvestFixtureStatus.harvested)
			{
				return harvestObjectModel.LastAttackStamina <= ((StaminaData)staminaData).SumStamina;
			}
			global::Sekai.MysekaiSiteHarvestFixtureType mysekaiSiteHarvestFixtureType = harvestObjectModel.MysekaiSiteHarvestFixtureType;
			if ((uint)mysekaiSiteHarvestFixtureType >= 2u)
			{
				if ((uint)(mysekaiSiteHarvestFixtureType + -2) > 7u)
				{
					throw new global::System.ArgumentOutOfRangeException();
				}
			}
			else if (selectTool != null)
			{
				return selectTool.MasterMysekaiTool.attackPower <= ((StaminaData)staminaData).SumStamina;
			}
			return false;
		}

		private void OnCollisionEnter(ICollisionObject collisionObject)
		{
			if (collisionObject != null && collisionObject is HarvestBaseView)
			{
				HarvestBaseView item = collisionObject as HarvestBaseView;
				if (!_collisionObjects.Contains(item))
				{
					_collisionObjects.Add(item);
				}
			}
		}

		private void OnCollisionExit(ICollisionObject collisionObject)
		{
			if (collisionObject != null && collisionObject is HarvestBaseView)
			{
				HarvestBaseView item = collisionObject as HarvestBaseView;
				if (_collisionObjects.Contains(item))
				{
					bool flag = _collisionObjects.Remove(item);
				}
			}
			if (_collisionObjects.Count != 0)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.ObjectCollisionManager>.Instance.TriggerOnEnterCollisions();
				return;
			}
			ScreenLayerMysekaiHarvest.HideHarvestUI();
			_harvestPlayerHeadUpDisplay.Hide();
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player?.HarvestPlayerPresenter?.HidePlayerToolModel();
		}

		private void OnUpdate()
		{
			MysekaiUniqueID mysekaiUniqueID = _avatarPresenter.HarvestPlayerPresenter.HarvestPlayerModel.HarvestPlayerLocalData.TargetHarvestBaseView?.UniqueId;
			HarvestBaseView harvestBaseView;
			if (_collisionObjects.Any())
			{
				harvestBaseView = _collisionObjects.OrderBy(GetHarvestTargetPriority).First();
				if (!(harvestBaseView.UniqueId != mysekaiUniqueID))
				{
					return;
				}
			}
			else
			{
				if (!(_avatarPresenter.HarvestPlayerPresenter.HarvestPlayerModel.HarvestPlayerLocalData.TargetHarvestBaseView?.UniqueId != null))
				{
					return;
				}
				harvestBaseView = null;
			}
			OnChangeTargetHarvestObject(harvestBaseView);
		}

		private float GetHarvestTargetPriority(HarvestBaseView view)
		{
			global::UnityEngine.Vector3 position = _avatarPresenter.Position;
			global::UnityEngine.Vector3 position2 = _avatarPresenter.Position;
			global::UnityEngine.Vector3 forward = _avatarPresenter.Forward;
			global::UnityEngine.Vector3 forward2 = _avatarPresenter.Forward;
			global::UnityEngine.Vector3 position3 = view.Position;
			global::UnityEngine.Vector3 position4 = view.Position;
			float num;
			if ((float)global::System.Math.Sqrt((forward.x * forward.x + forward2.z * forward2.z) * ((position3.x - position.x) * (position3.x - position.x) + (position4.z - position2.z) * (position4.z - position2.z))) < 1E-15f)
			{
				num = 0f;
			}
			else
			{
				float num7;
				if (!((forward.x * (position3.x - position.x) + forward2.z * (position4.z - position2.z)) / (float)global::System.Math.Sqrt((forward.x * forward.x + forward2.z * forward2.z) * ((position3.x - position.x) * (position3.x - position.x) + (position4.z - position2.z) * (position4.z - position2.z))) < -1f))
				{
					float num2 = (forward.x * (position3.x - position.x) + forward2.z * (position4.z - position2.z)) / (float)global::System.Math.Sqrt((forward.x * forward.x + forward2.z * forward2.z) * ((position3.x - position.x) * (position3.x - position.x) + (position4.z - position2.z) * (position4.z - position2.z)));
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
			return ((position3.x - position.x) * (position3.x - position.x) + (position4.z - position2.z) * (position4.z - position2.z)) * num;
		}

		private void OnChangeTargetHarvestObject(HarvestBaseView harvestView)
		{
			_avatarPresenter.HarvestPlayerPresenter.OnChangeTargetHarvestObject(harvestView);
			ToolDataModel toolDataModel = _avatarPresenter.HarvestPlayerPresenter.SelectToolDataModel();
			HarvestObjectPresenter harvestObjectPresenter = HarvestObjectDataManager.Instance.GetHarvestObjectPresenter(_avatarPresenter.HarvestPlayerPresenter.TargetHarvestObjectUid());
			if (harvestObjectPresenter != null)
			{
				ChangeTool(toolDataModel);
				UpdateHarvestUI(harvestObjectPresenter.HarvestObjectModel);
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask UpdateStaminaViewAnimation(global::System.Threading.CancellationToken cancellationToken)
		{
			StaminaData userMysekaiStamina = _harvestPlayerPresenter.UserMysekaiStamina;
			StaminaData beforeUserMysekaiStamina = _harvestPlayerPresenter.BeforeUserMysekaiStamina;
			await _harvestPlayerHeadUpDisplay.StaminaViewAnimation(beforeUserMysekaiStamina, userMysekaiStamina, cancellationToken);
		}

		[global::System.Runtime.CompilerServices.AsyncStateMachineAttribute(typeof(_003CDecreaseStaminaAnimation_003Ed__124))]
		private global::Cysharp.Threading.Tasks.UniTask DecreaseStaminaAnimation(float awaitTime)
		{
			_003CDecreaseStaminaAnimation_003Ed__124 obj = new _003CDecreaseStaminaAnimation_003Ed__124
			{
				_003C_003E1__state = -1,
				_003C_003E4__this = this,
				awaitTime = awaitTime
			};
			obj.MoveNext();
			return ((global::Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder)obj._003C_003Et__builder).Task;
		}

		private void CreateHarvestLogData(MysekaiEventDataBase obj)
		{
			if (obj == null || !(obj is CreateHarvestLogEventData) || !(obj is CreateHarvestLogEventData createHarvestLogEventData))
			{
				return;
			}
			NoticeTool(createHarvestLogEventData);
			HarvestObjectModel targetHarvestModel = HarvestObjectDataManager.Instance.GetHarvestObjectPresenter(createHarvestLogEventData.TargetObjectUid)?.HarvestObjectModel;
			HarvestObjectModel harvestObjectModel = targetHarvestModel;
			if (harvestObjectModel != null)
			{
				if (harvestObjectModel.IsDestroyedByLastAttack)
				{
					return;
				}
				HarvestStackData actionData = new HarvestStackData(harvestObjectModel, createHarvestLogEventData.MasterMysekaiTool, createHarvestLogEventData.UseStamina, createHarvestLogEventData.TargetObjectDamage, createHarvestLogEventData.IsLastAttack);
				HarvestUserDataManager.Instance.EnqueueActionStack(actionData);
				if (MysekaiTutorialManager.IsTutorial)
				{
					global::Sekai.ApiData.MasterMysekaiSiteHarvestFixture masterMysekaiSiteHarvestFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiSiteHarvestFixtures().FirstOrDefault((global::Sekai.ApiData.MasterMysekaiSiteHarvestFixture x) =>
					{
						HarvestObjectModel harvestObjectModel2 = targetHarvestModel;
						return x.id == harvestObjectModel2.MysekaiSiteAreaFixtureId;
					});
					if (masterMysekaiSiteHarvestFixture == null)
					{
						targetHarvestModel.SetDestroyedByLastAttack();
						return;
					}
					global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.StaminaLimited.AddLocalUsedStamina(stamina: createHarvestLogEventData.UseStamina.normal, mysekaiSiteHarvestFixtureId: masterMysekaiSiteHarvestFixture.id);
				}
				targetHarvestModel.SetDestroyedByLastAttack();
			}
			else
			{
				global::CP.LogUtility.LogError($"採取オブジェクト[{createHarvestLogEventData.TargetObjectUid}]が存在しません");
			}
		}

		private void NoticeTool(CreateHarvestLogEventData data)
		{
			if (data.MasterMysekaiTool == null)
			{
				return;
			}
			float toolAlertRate = global::Sekai.ClientConfig.Mysekai.ToolAlertRate;
			HarvestPlayerPresenter harvestPlayerPresenter = _avatarPresenter.HarvestPlayerPresenter;
			global::Sekai.ApiData.MasterMysekaiTool masterMysekaiTool = data.MasterMysekaiTool;
			ToolDataModel toolDataModel = harvestPlayerPresenter.HarvestPlayerModel.GetToolDataModel(masterMysekaiTool.id);
			if (toolDataModel == null)
			{
				return;
			}
			int toolDurability = HarvestUserDataManager.Instance.GetToolDurability(data.MasterMysekaiTool.id, toolDataModel.Durability);
			global::Sekai.ApiData.MasterMysekaiTool masterMysekaiTool2 = data.MasterMysekaiTool;
			int maxDurability = masterMysekaiTool2.maxDurability;
			if ((float)toolDurability / (float)maxDurability >= toolAlertRate && (float)(toolDurability + -1) / (float)maxDurability < toolAlertRate)
			{
				MysekaiUtility.NoticeWearOutTool(masterMysekaiTool2);
			}
			else if ((float)(toolDurability + -1) / (float)maxDurability <= 0f && IsDifferentTool(toolDataModel))
			{
				if (toolDataModel.ToolQuantity <= 1)
				{
					_avatarPresenter.HarvestPlayerPresenter.TryChangeOtherTool(toolDataModel, ChangeTool);
				}
				MysekaiUtility.NoticeBrokenTool(data.MasterMysekaiTool);
				_prevBrokenTool = toolDataModel;
			}
		}

		private bool IsDifferentTool(ToolDataModel currentTool)
		{
			ToolDataModel prevBrokenTool = _prevBrokenTool;
			if (prevBrokenTool != null)
			{
				global::Sekai.ApiData.MasterMysekaiTool masterMysekaiTool = prevBrokenTool.MasterMysekaiTool;
				global::Sekai.ApiData.MasterMysekaiTool masterMysekaiTool2 = currentTool.MasterMysekaiTool;
				if (masterMysekaiTool.id != masterMysekaiTool2.id)
				{
					return true;
				}
				return prevBrokenTool.ToolQuantity != currentTool.ToolQuantity;
			}
			return true;
		}

		private void OnReceiveHarvestAnimationEvent(StaminaData currentStamina, HarvestObjectPresenter targetObjectPresenter)
		{
			ToolDataModel toolDataModel = _avatarPresenter.HarvestPlayerPresenter.SelectToolDataModel();
			int decreaseHp = targetObjectPresenter.OnDamage(_avatarPresenter.HarvestPlayerPresenter.GetTargetToolDamage(toolDataModel), toolDataModel?.MasterMysekaiTool.toolLevel ?? 0, ((StaminaData)currentStamina).IsHasBoostStaminaOrEnhanceStamina);
			_avatarPresenter.HarvestPlayerPresenter.OnHarvestPlayerActionHit(toolDataModel, decreaseHp);
			UpdateHarvestUI(targetObjectPresenter.HarvestObjectModel);
			if (toolDataModel != null)
			{
				ShakeHarvestCamera(toolDataModel);
			}
		}

		private void PlayDamageEffect(bool isUseBoostStaminaOrEnhanceStamina)
		{
			MysekaiUniqueID mysekaiUniqueID = _avatarPresenter.HarvestPlayerPresenter.TargetHarvestObjectUid();
			if (mysekaiUniqueID == null)
			{
				return;
			}
			HarvestObjectPresenter harvestObjectPresenter = HarvestObjectDataManager.Instance.GetHarvestObjectPresenter(mysekaiUniqueID);
			if (harvestObjectPresenter != null)
			{
				ToolDataModel toolDataModel = _avatarPresenter.HarvestPlayerPresenter.SelectToolDataModel();
				if (toolDataModel != null)
				{
					harvestObjectPresenter.PlayDamageEffectForIndefinite(toolDataModel.MasterMysekaiTool.toolLevel, isUseBoostStaminaOrEnhanceStamina);
					ShakeHarvestCamera(toolDataModel);
				}
				else
				{
					harvestObjectPresenter.PlayDamageEffectForIndefinite(0, isUseBoostStaminaOrEnhanceStamina);
				}
			}
		}

		private void ShakeHarvestCamera(ToolDataModel selectTool)
		{
			bool flag = HarvestUtility.IsSustainableTool(selectTool.MasterMysekaiTool.id);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.FieldCamera.ShakeCamera((!flag) ? 0.03f : 0.015f, 0.2f, 3, fadeOut: true);
		}

		public void Dispose()
		{
			ScreenLayerMysekaiHarvest.onClickHarvestActionButton = null;
			DisposeBulkHarvest();
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Remove(MysekaiEventType.UpdateHarvestUser, UpdateHarvestUserData);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Remove(MysekaiEventType.UpdateHarvestObject, UpdateHarvestObjectData);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Remove(MysekaiEventType.HarvestAnimationEvent, OnAnimationEvent);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Remove(MysekaiEventType.CreateHarvestLogData, CreateHarvestLogData);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Remove(MysekaiEventType.ChangeGameState, OnChangeGameState);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Remove(MysekaiEventType.RefreshBulkHarvestAvailability, OnRefreshBulkHarvestAvailability);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Remove(MysekaiEventType.ChangeBulkHarvestTargetSetting, OnChangeBulkHarvestTargetSetting);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Remove(MysekaiEventType.UpdateHarvestUser, OnUpdateHarvestUserForBulkHarvest);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Remove(MysekaiEventType.UpdateHarvestObject, OnUpdateHarvestObjectForBulkHarvest);
		}

		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private static int _003CCalculateBreakTimePointIncrease_003Eg__GetCoefficient_007C102_0(global::Sekai.MysekaiStaminaType staminaType, ref _003C_003Ec__DisplayClass102_0 P_1)
		{
			global::System.Collections.Generic.Dictionary<global::Sekai.MysekaiStaminaType, int> dictionary = P_1.coefficientMap;
			int value;
			if (dictionary != null)
			{
				return (!dictionary.TryGetValue(staminaType, out value)) ? 1 : value;
			}
			return 1;
		}
	}
}
