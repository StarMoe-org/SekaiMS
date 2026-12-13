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
using Sekai.Mysekai.Multi;
using Sekai.Mysekai.Site;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class HarvestSiteController : global::UnityEngine.MonoBehaviour, ISiteController
	{
		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		internal sealed class _003C_003Ec__DisplayClass24_0
		{
			public global::Sekai.ApiData.UserMysekaiSiteHarvestFixture harvestFixture;

			internal bool _003CGenerateUnclaimedDropItemsAsync_003Eb__0(global::Sekai.ApiData.UserMysekaiSiteHarvestResourceDrop x)
			{
				global::Sekai.ApiData.UserMysekaiSiteHarvestFixture userMysekaiSiteHarvestFixture = harvestFixture;
				if (x.positionX == userMysekaiSiteHarvestFixture.positionX)
				{
					return x.positionZ == userMysekaiSiteHarvestFixture.positionZ;
				}
				return false;
			}
		}

		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		internal sealed class _003C_003Ec__DisplayClass25_0
		{
			public global::Sekai.ApiData.UserMysekaiSiteHarvestFixture userMysekaiSiteHarvestFixture;

			internal bool _003CLoadFixtureParallelAsync_003Eb__0(global::Sekai.ApiData.MasterMysekaiSiteHarvestFixture x)
			{
				global::Sekai.ApiData.UserMysekaiSiteHarvestFixture userMysekaiSiteHarvestFixture = this.userMysekaiSiteHarvestFixture;
				return x.id == userMysekaiSiteHarvestFixture.mysekaiSiteHarvestFixtureId;
			}
		}

		[StructLayout((LayoutKind)3)]
		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private struct _003CGenerateUnclaimedDropItemsAsync_003Ed__24 : global::System.Runtime.CompilerServices.IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public global::Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public global::Sekai.ApiData.UserMysekaiHarvestMap userMysekaiHarvest;

			public global::System.Threading.CancellationToken ct;

			internal _003C_003Ec__DisplayClass24_0 _003C_003E8__1;

			public global::UnityEngine.Transform siteTransform;

			public HarvestSiteController _003C_003E4__this;

			internal global::System.Collections.Generic.List<global::Cysharp.Threading.Tasks.UniTask> _003CcreateDropItemTasks_003E5__2;

			internal global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiSiteHarvestFixture>.Enumerator _003C_003E7__wrap2;

			internal global::Cysharp.Threading.Tasks.UniTask.Awaiter _003C_003Eu__1;

			public void MoveNext()
			{
				global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter6 = default;
				global::System.Collections.Generic.List<global::Cysharp.Threading.Tasks.UniTask> tasks = default;
				try
				{
					int num = _003C_003E1__state;
					HarvestSiteController harvestSiteController = _003C_003E4__this;
					int num2;
					int num3 = default;
					bool flag2 = default;
					global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter2 = default;
					bool flag3 = default;
					int num4 = default;
					if (num != 0)
					{
						if (num == 1)
						{
							goto IL_076c;
						}
						_003CcreateDropItemTasks_003E5__2 = new global::System.Collections.Generic.List<global::Cysharp.Threading.Tasks.UniTask>();
						_003C_003E7__wrap2 = userMysekaiHarvest.userMysekaiSiteHarvestFixtures.GetEnumerator();
						bool flag = (uint)num >> 31 != 0;
						num2 = 0;
						num3 = num;
						flag2 = flag;
					}
					else
					{
						global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						_003C_003E1__state = -1;
						awaiter2 = awaiter;
						flag3 = true;
						num4 = -1;
						num2 = 1;
					}
					bool flag4 = default;
					int num5 = default;
					global::System.Exception ex2;
					try
					{
						switch (num2)
						{
						case 1:
						{
							flag4 = flag3;
							num5 = num4;
							awaiter2.GetResult();
							flag4 = flag3;
							num5 = num4;
							if (ct.IsCancellationRequested)
							{
								flag4 = flag3;
								num5 = num4;
								break;
							}
							global::Sekai.ApiData.UserMysekaiHarvestMap userMysekaiHarvestMap = userMysekaiHarvest;
							flag4 = flag3;
							num5 = num4;
							global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiSiteHarvestResourceDrop> userMysekaiSiteHarvestResourceDrops = userMysekaiHarvestMap.userMysekaiSiteHarvestResourceDrops;
							_003C_003Ec__DisplayClass24_0 CS_0024_003C_003E8__locals1 = _003C_003E8__1;
							flag4 = flag3;
							num5 = num4;
							global::System.Func<global::Sekai.ApiData.UserMysekaiSiteHarvestResourceDrop, bool> predicate = (global::Sekai.ApiData.UserMysekaiSiteHarvestResourceDrop x) =>
							{
								global::Sekai.ApiData.UserMysekaiSiteHarvestFixture userMysekaiSiteHarvestFixture2 = CS_0024_003C_003E8__locals1.harvestFixture;
								return x.positionX == userMysekaiSiteHarvestFixture2.positionX && x.positionZ == userMysekaiSiteHarvestFixture2.positionZ;
							};
							flag4 = flag3;
							num5 = num4;
							flag4 = flag3;
							num5 = num4;
							global::System.Collections.Generic.IEnumerable<global::Sekai.ApiData.UserMysekaiSiteHarvestResourceDrop> source = userMysekaiSiteHarvestResourceDrops.Where(predicate);
							flag4 = flag3;
							num5 = num4;
							global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiSiteHarvestResourceDrop> targetResourceDrops = source.ToList();
							_003C_003Ec__DisplayClass24_0 obj = _003C_003E8__1;
							flag4 = flag3;
							num5 = num4;
							global::Sekai.ApiData.UserMysekaiSiteHarvestFixture userMysekaiSiteHarvestFixture = obj.harvestFixture;
							flag4 = flag3;
							num5 = num4;
							flag4 = flag3;
							num5 = num4;
							HarvestSiteModel harvestSiteModel = harvestSiteController._harvestSiteModel;
							flag4 = flag3;
							num5 = num4;
							int hp = userMysekaiSiteHarvestFixture.hp;
							global::System.Collections.Generic.List<global::Cysharp.Threading.Tasks.UniTask> list = _003CcreateDropItemTasks_003E5__2;
							int positionX = userMysekaiSiteHarvestFixture.positionX;
							int positionZ = userMysekaiSiteHarvestFixture.positionZ;
							global::UnityEngine.Transform transform = siteTransform;
							flag4 = flag3;
							num5 = num4;
							int siteId = harvestSiteModel.SiteId;
							flag4 = flag3;
							num5 = num4;
							global::Cysharp.Threading.Tasks.UniTask item = HarvestUtility.CreateUnclaimedDropItems(targetResourceDrops, hp, new global::UnityEngine.Vector3
							{
								x = positionX,
								z = positionZ
							}, transform, siteId);
							flag4 = flag3;
							num5 = num4;
							flag4 = flag3;
							num5 = num4;
							list.Add(item);
							_003C_003E8__1 = null;
							flag4 = flag3;
							num5 = num4;
							flag2 = flag3;
							num3 = num4;
							goto default;
						}
						default:
						{
							flag4 = flag2;
							num5 = num3;
							if (!_003C_003E7__wrap2.MoveNext())
							{
								flag4 = flag2;
								num5 = num3;
								break;
							}
							flag4 = flag2;
							num5 = num3;
							flag4 = flag2;
							num5 = num3;
							_003C_003E8__1 = new _003C_003Ec__DisplayClass24_0();
							flag4 = flag2;
							num5 = num3;
							_003C_003Ec__DisplayClass24_0 obj2 = _003C_003E8__1;
							flag4 = flag2;
							num5 = num3;
							obj2.harvestFixture = ((global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiSiteHarvestFixture>.Enumerator)_003C_003E7__wrap2).Current;
							flag4 = flag2;
							num5 = num3;
							flag4 = flag2;
							num5 = num3;
							global::Cysharp.Threading.Tasks.UniTask task = global::Cysharp.Threading.Tasks.UniTask.DelayFrame(1);
							flag4 = flag2;
							num5 = num3;
							flag4 = flag2;
							num5 = num3;
							if (task.Status != global::Cysharp.Threading.Tasks.UniTaskStatus.Pending)
							{
								global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter3 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task);
								bool flag5 = flag2;
								num4 = num3;
								flag3 = flag5;
								awaiter2 = awaiter3;
								goto case 1;
							}
							_003C_003E1__state = 0;
							_003C_003Eu__1 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task);
							flag4 = false;
							num5 = 0;
							global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter4 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task);
							flag4 = false;
							num5 = 0;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter4, ref this);
							return;
						}
						}
					}
					catch (global::System.Exception ex)
					{
						ex2 = ex;
						goto IL_06db;
					}
					ex2 = null;
					IL_06db:
					if (flag4)
					{
						_003C_003E7__wrap2.Dispose();
					}
					tasks = default;
					int num6;
					if (ex2 == null)
					{
						_003C_003E7__wrap2 = default;
						if (num5 == 1)
						{
							goto IL_076c;
						}
						tasks = _003CcreateDropItemTasks_003E5__2;
						num6 = 1;
						goto IL_07bd;
					}
					throw ex2;
					IL_076c:
					global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter5 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					_003C_003E1__state = -1;
					awaiter6 = awaiter5;
					num6 = 0;
					IL_07bd:
					try
					{
						switch (num6)
						{
						case 1:
						{
							global::Cysharp.Threading.Tasks.UniTask task2 = global::Cysharp.Threading.Tasks.UniTask.WhenAll(tasks).AttachExternalCancellation(ct);
							if (task2.Status != global::Cysharp.Threading.Tasks.UniTaskStatus.Pending)
							{
								awaiter6 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task2);
								break;
							}
							_003C_003E1__state = 1;
							_003C_003Eu__1 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task2);
							global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter7 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task2);
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter7, ref this);
							return;
						}
						}
						awaiter6.GetResult();
					}
					catch (global::System.Exception ex3)
					{
						bool flag6 = ex3 is global::System.OperationCanceledException;
						if (!flag6)
						{
						}
						if (!flag6)
						{
							global::CP.LogUtility.LogException(ex3);
						}
					}
				}
				catch (global::System.Exception exception)
				{
					_003C_003E1__state = -2;
					_003CcreateDropItemTasks_003E5__2 = null;
					_003C_003Et__builder.SetException(exception);
					return;
				}
				_003C_003E1__state = -2;
				_003CcreateDropItemTasks_003E5__2 = null;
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
		private struct _003CGenerateUnclaimedTreasureBox_003Ed__29 : global::System.Runtime.CompilerServices.IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public global::Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public int siteId;

			public global::UnityEngine.Transform siteTransform;

			internal global::Cysharp.Threading.Tasks.UniTask.Awaiter _003C_003Eu__1;

			public void MoveNext()
			{
				bool flag2 = default;
				try
				{
					int num = _003C_003E1__state;
					global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter2 = default;
					bool flag = default;
					int num2;
					if (num == 0)
					{
						global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						_003C_003E1__state = -1;
						awaiter2 = awaiter;
						flag = true;
						num2 = 1;
					}
					else
					{
						if (HarvestUserDataManager.Instance.ExistsUnspawnTresureBox())
						{
							HarvestUserDataManager.Instance.StartSpawnTreasureBox(siteId);
							PublishRefreshBulkHarvestAvailability(siteId);
							num2 = 0;
							goto IL_00d2;
						}
						goto end_IL_0006;
					}
					IL_00d2:
					try
					{
						switch (num2)
						{
						default:
						{
							flag2 = (uint)num >> 31 != 0;
							flag2 = (uint)num >> 31 != 0;
							global::System.Collections.Generic.List<global::Cysharp.Threading.Tasks.UniTask> list = new global::System.Collections.Generic.List<global::Cysharp.Threading.Tasks.UniTask>();
							flag2 = (uint)num >> 31 != 0;
							HarvestUserDataManager instance = HarvestUserDataManager.Instance;
							flag2 = (uint)num >> 31 != 0;
							flag2 = (uint)num >> 31 != 0;
							global::System.Collections.Generic.IEnumerable<global::Sekai.ApiData.UserMysekaiTreasureBox> unspawnTresureBoxes = instance.GetUnspawnTresureBoxes();
							flag2 = (uint)num >> 31 != 0;
							flag2 = (uint)num >> 31 != 0;
							global::System.Collections.Generic.IEnumerator<global::Sekai.ApiData.UserMysekaiTreasureBox> enumerator = unspawnTresureBoxes.GetEnumerator();
							try
							{
								while (enumerator.MoveNext())
								{
									global::Sekai.ApiData.UserMysekaiTreasureBox current = enumerator.Current;
									HarvestUserDataManager.Instance.StartTresureBox(current);
									PaperAirplanePresenter paperAirplanePresenter = global::CP.GameObjectUtility.Instantiate<PaperAirplanePresenter>(global::Sekai.AssetBundleUtility.LoadAsset<global::UnityEngine.GameObject>("mysekai/site/field/object/paper_airplane", "paper_airplane"), siteTransform);
									global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.ObjectCollisionManager>.Instance.RegisterTarget(paperAirplanePresenter.PaperAirplaneView);
									list.Add(paperAirplanePresenter.Setup(new MysekaiUniqueID(), current, siteTransform, siteId));
								}
							}
							finally
							{
								if ((uint)num >> 31 << 31 == 0)
								{
									flag2 = (uint)num >> 31 != 0;
								}
								else if (enumerator == null)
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
							global::Cysharp.Threading.Tasks.UniTask task = global::Cysharp.Threading.Tasks.UniTask.WhenAll(list);
							flag2 = (uint)num >> 31 != 0;
							if (task.Status != global::Cysharp.Threading.Tasks.UniTaskStatus.Pending)
							{
								global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter3 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task);
								flag = (uint)num >> 31 != 0;
								awaiter2 = awaiter3;
								break;
							}
							_003C_003E1__state = 0;
							_003C_003Eu__1 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task);
							flag2 = false;
							global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter4 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task);
							flag2 = false;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter4, ref this);
							return;
						}
						case 1:
							break;
						}
						flag2 = flag;
						awaiter2.GetResult();
					}
					catch (global::System.Exception ex)
					{
						try
						{
							bool flag3 = ex is global::System.OperationCanceledException;
							if (!flag3)
							{
							}
							if (!flag3)
							{
								global::CP.LogUtility.LogException(ex);
							}
						}
						finally
						{
							if (flag2)
							{
								HarvestUserDataManager.Instance.FinishSpawnTreasureBox(siteId);
								PublishRefreshBulkHarvestAvailability(siteId);
							}
						}
						goto end_IL_0006;
					}
					global::System.Exception ex2;
					if (flag)
					{
						ex2 = null;
						HarvestUserDataManager.Instance.FinishSpawnTreasureBox(siteId);
						PublishRefreshBulkHarvestAvailability(siteId);
					}
					else
					{
						ex2 = null;
					}
					if (ex2 != null)
					{
						throw ex2;
					}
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
		private struct _003CLoadFixtureParallelAsync_003Ed__25 : global::System.Runtime.CompilerServices.IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public global::Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public global::Sekai.ApiData.UserMysekaiHarvestMap userMysekaiHarvestMap;

			public global::System.Threading.CancellationToken ct;

			public HarvestSiteController _003C_003E4__this;

			internal _003C_003Ec__DisplayClass25_0 _003C_003E8__1;

			public global::UnityEngine.Transform siteTransform;

			internal global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiSiteHarvestFixture>.Enumerator _003C_003E7__wrap1;

			internal global::Cysharp.Threading.Tasks.UniTask.Awaiter _003C_003Eu__1;

			public void MoveNext()
			{
				global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter2 = default;
				bool flag4 = default;
				global::System.Exception ex = default;
				int num3;
				try
				{
					int num = _003C_003E1__state;
					HarvestSiteController harvestSiteController = _003C_003E4__this;
					bool flag5 = default;
					global::System.Exception ex4;
					if (num == 0 || this.userMysekaiHarvestMap != null)
					{
						bool flag = default;
						try
						{
							int num2;
							bool flag3 = default;
							if (num != 0)
							{
								global::Sekai.ApiData.UserMysekaiHarvestMap userMysekaiHarvestMap = this.userMysekaiHarvestMap;
								flag = (uint)num >> 31 != 0;
								global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiSiteHarvestFixture> userMysekaiSiteHarvestFixtures = userMysekaiHarvestMap.userMysekaiSiteHarvestFixtures;
								flag = (uint)num >> 31 != 0;
								flag = (uint)num >> 31 != 0;
								_003C_003E7__wrap1 = userMysekaiSiteHarvestFixtures.GetEnumerator();
								flag = (uint)num >> 31 != 0;
								if (num != 0)
								{
									bool flag2 = (uint)num >> 31 != 0;
									num2 = 0;
									flag3 = flag2;
									goto IL_0214;
								}
							}
							global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter = _003C_003Eu__1;
							_003C_003Eu__1 = default;
							_003C_003E1__state = -1;
							awaiter2 = awaiter;
							flag4 = true;
							num2 = 1;
							goto IL_0214;
							IL_07d1:
							if (flag5)
							{
								flag = flag5;
								_003C_003E7__wrap1.Dispose();
							}
							if (ex != null)
							{
								flag = flag5;
								throw ex;
							}
							goto end_IL_0093;
							IL_07a0:
							flag5 = false;
							ex = null;
							num3 = 9;
							goto IL_07d1;
							IL_0214:
							try
							{
								switch (num2)
								{
								case 1:
									flag5 = flag4;
									awaiter2.GetResult();
									flag5 = flag4;
									if (!ct.IsCancellationRequested)
									{
										try
										{
											HarvestObjectPresenter harvestObjectPresenter = new HarvestObjectPresenter();
											HarvestObjectDataManager.Instance.AddHarvestObjectPresenter(harvestObjectPresenter);
											harvestSiteController._harvestSiteModel.AddHarvestObject(harvestObjectPresenter);
											Sekai.Mysekai.HarvestSiteController._003C_003Ec__DisplayClass25_0 _003C_003E8__1Capture = _003C_003E8__1;
											global::Sekai.ApiData.MasterMysekaiSiteHarvestFixture masterMysekaiSiteHarvestFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiSiteHarvestFixtures().FirstOrDefault((global::Sekai.ApiData.MasterMysekaiSiteHarvestFixture x) =>
											{
												global::Sekai.ApiData.UserMysekaiSiteHarvestFixture userMysekaiSiteHarvestFixture = _003C_003E8__1Capture.userMysekaiSiteHarvestFixture;
												return x.id == userMysekaiSiteHarvestFixture.mysekaiSiteHarvestFixtureId;
											});
											if (masterMysekaiSiteHarvestFixture != null)
											{
												if (!harvestSiteController._navMeshField.gameObject.activeSelf)
												{
													harvestSiteController._navMeshField.gameObject.SetActive(value: true);
												}
												_003C_003Ec__DisplayClass25_0 obj = _003C_003E8__1;
												global::Sekai.ApiData.UserMysekaiHarvestMap userMysekaiHarvestMap2 = this.userMysekaiHarvestMap;
												harvestObjectPresenter.Setup(obj.userMysekaiSiteHarvestFixture, masterMysekaiSiteHarvestFixture, userMysekaiHarvestMap2.mysekaiSiteId, siteTransform);
												if (!harvestSiteController.SiteView.IsShow)
												{
													harvestObjectPresenter.Hide();
												}
												goto IL_0571;
											}
											flag3 = flag4;
										}
										catch (global::System.Exception exception)
										{
											flag5 = flag4;
											flag5 = flag4;
											flag5 = flag4;
											flag5 = flag4;
											global::CP.LogUtility.LogException(exception);
											goto IL_0571;
										}
										goto default;
									}
									flag5 = flag4;
									goto end_IL_0214;
								default:
									{
										flag5 = flag3;
										if (_003C_003E7__wrap1.MoveNext())
										{
											flag5 = flag3;
											flag5 = flag3;
											_003C_003E8__1 = new _003C_003Ec__DisplayClass25_0();
											flag5 = flag3;
											_003C_003Ec__DisplayClass25_0 obj2 = _003C_003E8__1;
											flag5 = flag3;
											obj2.userMysekaiSiteHarvestFixture = ((global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiSiteHarvestFixture>.Enumerator)_003C_003E7__wrap1).Current;
											flag5 = flag3;
											global::System.Threading.CancellationToken cancellationToken = ct;
											flag5 = flag3;
											global::Cysharp.Threading.Tasks.UniTask task = global::Cysharp.Threading.Tasks.UniTask.DelayFrame(1, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, cancellationToken);
											flag5 = flag3;
											flag5 = flag3;
											if (task.Status != global::Cysharp.Threading.Tasks.UniTaskStatus.Pending)
											{
												global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter3 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task);
												flag4 = flag3;
												awaiter2 = awaiter3;
												goto case 1;
											}
											_003C_003E1__state = 0;
											_003C_003Eu__1 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task);
											flag5 = false;
											global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter4 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task);
											flag5 = false;
											_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter4, ref this);
											break;
										}
										flag5 = flag3;
										goto end_IL_0214;
									}
									IL_0571:
									_003C_003E8__1 = null;
									flag5 = flag4;
									flag3 = flag4;
									goto default;
								}
								goto IL_07a0;
								end_IL_0214:;
							}
							catch (global::System.Exception ex2)
							{
								ex = ex2;
								num3 = 0;
								goto IL_07d1;
							}
							ex = null;
							num3 = 16;
							goto IL_07d1;
							end_IL_0093:;
						}
						catch (global::System.Exception ex3)
						{
							ex4 = ex3;
							flag5 = flag;
							num3 = 0;
							goto IL_08d3;
						}
						if ((num3 | 0x10) != 16)
						{
							ex4 = null;
						}
						else
						{
							_003C_003E7__wrap1 = default;
							ex4 = null;
							num3 = 17;
						}
					}
					else
					{
						global::CP.LogUtility.LogError("userMysekaiHarvestMap is null");
						goto end_IL_0006;
					}
					IL_08d3:
					if (flag5 && !ct.IsCancellationRequested)
					{
						try
						{
							PublishRefreshBulkHarvestAvailability(this.userMysekaiHarvestMap.mysekaiSiteId);
						}
						catch (global::System.Exception exception2)
						{
							global::CP.LogUtility.LogException(exception2);
						}
					}
					if (ex4 == null)
					{
						goto IL_0a75;
					}
					throw ex4;
					end_IL_0006:;
				}
				catch (global::System.Exception exception3)
				{
					_003C_003E1__state = -2;
					_003C_003Et__builder.SetException(exception3);
					return;
				}
				goto IL_0a91;
				IL_0a75:
				if (num3 != 17)
				{
					return;
				}
				IL_0a91:
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetResult();
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			public void SetStateMachine(global::System.Runtime.CompilerServices.IAsyncStateMachine stateMachine)
			{
				_003C_003Et__builder.SetStateMachine(stateMachine);
			}
		}

		private NavMeshField _navMeshField;

		private HarvestPresenter _harvestPresenter;

		private global::UnityEngine.GameObject _fieldRoot;

		private const string _paperAirPlanePrefabName = "paper_airplane";

		private HarvestSiteModel _harvestSiteModel;

		public MysekaiSiteView SiteView { get; private set; }

		public MysekaiSiteModel SiteModel => _harvestSiteModel;

		public FootSEController FootSeController { get; private set; }

		public async global::Cysharp.Threading.Tasks.UniTask Initialize(global::Sekai.MysekaiSiteType mysekaiSiteType)
		{
			await Initialize(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiSite(mysekaiSiteType).id);
		}

		public async global::Cysharp.Threading.Tasks.UniTask Initialize(int targetSiteId)
		{
			_harvestSiteModel = new HarvestSiteModel();
			global::Sekai.ApiData.MasterMysekaiSite masterMysekaiSite = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiSite(targetSiteId);
			global::Sekai.ApiData.MasterMysekaiSite masterMysekaiSite2 = masterMysekaiSite;
			if (masterMysekaiSite2 == null)
			{
				return;
			}
			_harvestSiteModel.Initialize(masterMysekaiSite2);
			await SetupField(masterMysekaiSite.id);
			_harvestPresenter = new HarvestPresenter(masterMysekaiSite.id);
			FootSeController = new FootSEController(gridData: global::Sekai.Mysekai.Site.SiteManager.Instance.GetGridDataAll(masterMysekaiSite.id), meshFilter: SiteView.SoundWaveMesh);
			// SekaiMS: no server lays out the field's harvest objects; MSHarvest does, once the field's NavMesh is built.
			await global::Sekai.MSPlayer.MSHarvest.EnsureMapAsync(masterMysekaiSite.id, transform, gameObject.GetCancellationTokenOnDestroy());
			global::Sekai.ApiData.UserMysekaiHarvestMap userMysekaiHarvestMap = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiHarvestMaps.FirstOrDefault((global::Sekai.ApiData.UserMysekaiHarvestMap x) => x.mysekaiSiteId == targetSiteId);
			if (userMysekaiHarvestMap != null)
			{
				LoadFixtureParallelAsync(userMysekaiHarvestMap, transform, gameObject.GetCancellationTokenOnDestroy()).Forget();
				if (!MysekaiTutorialManager.IsTutorial)
				{
					GenerateUnclaimedTreasureBox(targetSiteId, transform).Forget();
				}
				GenerateUnclaimedDropItemsAsync(userMysekaiHarvestMap, transform, gameObject.GetCancellationTokenOnDestroy()).Forget();
				HideSite();
			}
		}

		public async global::Cysharp.Threading.Tasks.UniTask RespawnFixtures(int targetSiteId)
		{
			global::Sekai.ApiData.UserMysekaiHarvestMap userMysekaiHarvestMap = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiHarvestMaps.FirstOrDefault((global::Sekai.ApiData.UserMysekaiHarvestMap x) => x.mysekaiSiteId == targetSiteId);
			DestroyFixtures(transform);
			_navMeshField.gameObject.SetActive(value: true);
			await global::Cysharp.Threading.Tasks.UniTask.WhenAll(LoadFixtureParallelAsync(userMysekaiHarvestMap, transform, gameObject.GetCancellationTokenOnDestroy()), GenerateUnclaimedDropItemsAsync(userMysekaiHarvestMap, transform, gameObject.GetCancellationTokenOnDestroy()));
		}

		private async global::Cysharp.Threading.Tasks.UniTask RespawnFixturesAsync()
		{
			global::Sekai.ApiData.UserMysekaiHarvestMap userMysekaiHarvestMap = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiHarvestMaps.FirstOrDefault((global::Sekai.ApiData.UserMysekaiHarvestMap x) =>
			{
				HarvestSiteModel harvestSiteModel = _harvestSiteModel;
				return x.mysekaiSiteId == harvestSiteModel.SiteId;
			});
			await global::Cysharp.Threading.Tasks.UniTask.WhenAll(LoadFixtureParallelAsync(userMysekaiHarvestMap, transform, gameObject.GetCancellationTokenOnDestroy()), GenerateUnclaimedDropItemsAsync(userMysekaiHarvestMap, transform, gameObject.GetCancellationTokenOnDestroy()));
		}

		public global::Cysharp.Threading.Tasks.UniTask UpdateSite()
		{
			return global::Cysharp.Threading.Tasks.UniTask.CompletedTask;
		}

		public void RefreshUI()
		{
			_harvestPresenter.Refresh();
		}

		private void SetupNavMeshField(int siteId)
		{
			if (!global::CP.GameObjectUtility.IsNull(_navMeshField))
			{
				return;
			}
			global::UnityEngine.GameObject gameObject = new global::UnityEngine.GameObject();
			gameObject.name = "NavMeshRoot";
			gameObject.transform.SetParent(transform);
			global::Sekai.ApiData.MasterMysekaiSiteLevel[] mysekaiSiteLevels = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiSiteLevels(siteId);
			string formatMessage;
			if (mysekaiSiteLevels.Length > 0)
			{
				global::Sekai.ApiData.MasterMysekaiSiteLevel masterMysekaiSiteLevel = mysekaiSiteLevels.FirstOrDefault((global::Sekai.ApiData.MasterMysekaiSiteLevel x) => x.mysekaiSiteId == siteId);
				global::Sekai.ApiData.MasterMysekaiSiteLayout masterMysekaiSiteLayout = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiSiteLayout(masterMysekaiSiteLevel.id, MysekaiLayoutType.floor);
				if (masterMysekaiSiteLayout != null)
				{
					global::Sekai.ApiData.MasterMysekaiSite masterMysekaiSite = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiSite(siteId);
					if (masterMysekaiSite != null)
					{
						global::Sekai.MysekaiSiteType siteType = masterMysekaiSite.SiteType;
						_navMeshField = gameObject.AddComponent<NavMeshField>();
						_navMeshField.Initialize(siteType, masterMysekaiSiteLayout.width, masterMysekaiSiteLayout.height, masterMysekaiSiteLayout.depth);
						return;
					}
					formatMessage = $"siteId={siteId}のマスターデータが取得できませんでした";
				}
				else
				{
					formatMessage = $"siteId={siteId}のマスターデータが取得できませんでした";
				}
			}
			else
			{
				formatMessage = $"siteId={siteId}のマスターデータが取得できませんでした";
			}
			global::CP.LogUtility.LogError(formatMessage);
		}

		private async global::Cysharp.Threading.Tasks.UniTask SetupField(int siteId)
		{
			global::UnityEngine.Transform transform = this.transform;
			transform.localPosition = _harvestSiteModel.SitePosition;
			if (global::CP.GameObjectUtility.IsNull(_fieldRoot))
			{
				global::UnityEngine.GameObject gameObject = new global::UnityEngine.GameObject();
				gameObject.name = "FieldRoot";
				_fieldRoot = gameObject;
				_fieldRoot.transform.SetParent(transform);
				_fieldRoot.transform.localPosition = global::UnityEngine.Vector3.zero;
			}
			global::CP.GameObjectUtility.DestroyInTransform(_fieldRoot.transform);
			global::System.Threading.CancellationToken cancellationTokenOnDestroy = this.gameObject.GetCancellationTokenOnDestroy();
			if (!cancellationTokenOnDestroy.IsCancellationRequested && !(await global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.HarvestSiteResourceManager>.Instance.TryLoad(siteId, cancellationTokenOnDestroy).SuppressCancellationThrow()))
			{
				global::UnityEngine.GameObject gameObject2 = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.HarvestSiteResourceManager>.Instance.GetSiteResource(siteId)?.SitePrefab;
				if (global::CP.GameObjectUtility.IsNull(gameObject2))
				{
					global::CP.LogUtility.LogError($"土台オブジェクトのPrefabがロードできなかったため、土台オブジェクトが作成できません siteId={siteId}");
					return;
				}
				SiteView = global::CP.GameObjectUtility.Instantiate(gameObject2, _fieldRoot.transform).GetComponent<MysekaiSiteView>();
				SetupNavMeshField(siteId);
			}
		}

		public void SetupLockAtCameraBounds()
		{
			global::UnityEngine.Vector3 position = _navMeshField.transform.position;
			int invisibleGridCount = global::Sekai.ClientConfig.Mysekai.InvisibleGridCount;
			float x = _navMeshField.Bounds.extents.x;
			float z = _navMeshField.Bounds.extents.z;
			float x2 = MysekaiConstants.TILE_SIZE.x;
			float z2 = MysekaiConstants.TILE_SIZE.z;
			FieldCameraModel model = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.FieldCamera.Model;
			global::UnityEngine.Bounds lookAtBounds = model.LookAtBounds;
			lookAtBounds.center = position;
			model.LookAtBounds = lookAtBounds;
			global::UnityEngine.Bounds lookAtBounds2 = model.LookAtBounds;
			global::UnityEngine.Vector3 extents = default;
			float num = x + x - x2 * (float)invisibleGridCount;
			float num2 = 0f;
			float num3 = num;
			uint num4 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
			uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num2);
			extents.x = ((num3 == num2) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 & num5)) : (((num4 & 0x7FFFFFFF) > 2139095040 && (num4 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040) ? (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num5)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? (((num4 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num4)) : ((!(num3 > num2)) ? num2 : num3)))))) * 0.5f;
			float num6 = z + z - z2 * (float)invisibleGridCount;
			float num7 = 0f;
			float num8 = num6;
			uint num9 = (uint)global::System.BitConverter.SingleToInt32Bits(num8);
			uint num10 = (uint)global::System.BitConverter.SingleToInt32Bits(num7);
			extents.z = ((num8 == num7) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 & num10)) : (((num9 & 0x7FFFFFFF) > 2139095040 && (num9 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040 && (num10 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num9 & 0x7FFFFFFF) > 2139095040) ? (((num10 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num10)) : (((num10 & 0x7FFFFFFF) > 2139095040) ? (((num9 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num9)) : ((!(num8 > num7)) ? num7 : num8)))))) * 0.5f;
			lookAtBounds2.extents = extents;
			model.LookAtBounds = lookAtBounds2;
			FieldCamera fieldCamera = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.FieldCamera;
			NavMeshField navMeshField = _navMeshField;
			FieldCameraModel model2 = fieldCamera.Model;
			float z3 = navMeshField.Bounds.extents.z;
			float x3 = navMeshField.Bounds.extents.x;
			global::UnityEngine.Bounds maxLookAtBounds = model2.MaxLookAtBounds;
			maxLookAtBounds.center = position;
			model2.MaxLookAtBounds = maxLookAtBounds;
			global::UnityEngine.Bounds maxLookAtBounds2 = model2.MaxLookAtBounds;
			maxLookAtBounds2.extents = new global::UnityEngine.Vector3
			{
				x = (x3 + x3) * 0.5f,
				z = (z3 + z3) * 0.5f
			};
			model2.MaxLookAtBounds = maxLookAtBounds2;
		}

		[global::System.Runtime.CompilerServices.AsyncStateMachineAttribute(typeof(_003CGenerateUnclaimedDropItemsAsync_003Ed__24))]
		private global::Cysharp.Threading.Tasks.UniTask GenerateUnclaimedDropItemsAsync(global::Sekai.ApiData.UserMysekaiHarvestMap userMysekaiHarvest, global::UnityEngine.Transform siteTransform, global::System.Threading.CancellationToken ct)
		{
			_003CGenerateUnclaimedDropItemsAsync_003Ed__24 obj = new _003CGenerateUnclaimedDropItemsAsync_003Ed__24
			{
				_003C_003E1__state = -1,
				userMysekaiHarvest = userMysekaiHarvest,
				ct = ct,
				siteTransform = siteTransform,
				_003C_003E4__this = this
			};
			obj.MoveNext();
			return ((global::Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder)obj._003C_003Et__builder).Task;
		}

		[global::System.Runtime.CompilerServices.AsyncStateMachineAttribute(typeof(_003CLoadFixtureParallelAsync_003Ed__25))]
		private global::Cysharp.Threading.Tasks.UniTask LoadFixtureParallelAsync(global::Sekai.ApiData.UserMysekaiHarvestMap userMysekaiHarvestMap, global::UnityEngine.Transform siteTransform, global::System.Threading.CancellationToken ct)
		{
			_003CLoadFixtureParallelAsync_003Ed__25 obj = new _003CLoadFixtureParallelAsync_003Ed__25
			{
				_003C_003E1__state = -1,
				userMysekaiHarvestMap = userMysekaiHarvestMap,
				ct = ct,
				_003C_003E4__this = this,
				siteTransform = siteTransform
			};
			obj.MoveNext();
			return ((global::Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder)obj._003C_003Et__builder).Task;
		}

		public async global::Cysharp.Threading.Tasks.UniTask DestroySiteHarvestFixturesAsync()
		{
			global::System.Threading.CancellationToken ct = this.GetCancellationTokenOnDestroy();
			foreach (HarvestObjectPresenter removeFixturePresenter in (global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.HarvestObjectPresenter>)(global::System.Collections.Generic.List<global::Sekai.Mysekai.HarvestObjectPresenter>)_harvestSiteModel.HarvestObjects)
			{
				await global::Cysharp.Threading.Tasks.UniTask.DelayFrame(1, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, ct);
				if (ct.IsCancellationRequested)
				{
					return;
				}
				HarvestObjectDataManager.Instance.RemoveMysekaiDropItemModels(removeFixturePresenter.HarvestObjectModel);
				HarvestObjectDataManager.Instance.RemoveHarvestObjectPresenter(removeFixturePresenter);
				removeFixturePresenter.Dispose();
			}
			_harvestSiteModel.ClearHarvestObjects();
			DestroyDropItemViewAll();
		}

		public void TriggerHarvestRespawn()
		{
			_harvestSiteModel.SetHarvestRespawn(isRespawn: true);
		}

		public void DestroyDropItemViewAll()
		{
			MysekaiAreaDropItemView[] componentsInChildren = transform.GetComponentsInChildren<MysekaiAreaDropItemView>();
			if (componentsInChildren == null || componentsInChildren.Length < 1)
			{
				return;
			}
			long num = 0L;
			while (true)
			{
				MysekaiAreaDropItemView mysekaiAreaDropItemView = componentsInChildren[(nint)num];
				if (!(mysekaiAreaDropItemView == null) && !(mysekaiAreaDropItemView.gameObject == null))
				{
					UnityEngine.Object.Destroy(mysekaiAreaDropItemView.gameObject);
				}
				if (num + 1L >= componentsInChildren.Length)
				{
					break;
				}
				num++;
			}
		}

		[global::System.Runtime.CompilerServices.AsyncStateMachineAttribute(typeof(_003CGenerateUnclaimedTreasureBox_003Ed__29))]
		private global::Cysharp.Threading.Tasks.UniTask GenerateUnclaimedTreasureBox(int siteId, global::UnityEngine.Transform siteTransform)
		{
			_003CGenerateUnclaimedTreasureBox_003Ed__29 obj = new _003CGenerateUnclaimedTreasureBox_003Ed__29
			{
				_003C_003E1__state = -1,
				siteId = siteId,
				siteTransform = siteTransform
			};
			obj.MoveNext();
			return ((global::Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder)obj._003C_003Et__builder).Task;
		}

		private static void PublishRefreshBulkHarvestAvailability(int siteId)
		{
			if (global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.ExistsInstance)
			{
				RefreshBulkHarvestAvailabilityEventData eventData = new RefreshBulkHarvestAvailabilityEventData(siteId);
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.RefreshBulkHarvestAvailability, eventData);
			}
		}

		private void DestroyFixtures(global::UnityEngine.Transform siteTransform)
		{
			HarvestObjectDataManager.Instance.RemoveAllHarvestObjectPresenter();
			HarvestObjectDataManager.Instance.RemoveAllDropItem();
			MysekaiAreaDropItemView[] componentsInChildren = siteTransform.GetComponentsInChildren<MysekaiAreaDropItemView>();
			if (componentsInChildren != null)
			{
				if (componentsInChildren.Length < 1)
				{
					_harvestSiteModel.ClearHarvestObjects();
					return;
				}
				long num = 0L;
				while (true)
				{
					MysekaiAreaDropItemView mysekaiAreaDropItemView = componentsInChildren[(nint)num];
					if (!(mysekaiAreaDropItemView == null) && !(mysekaiAreaDropItemView.gameObject == null))
					{
						UnityEngine.Object.Destroy(mysekaiAreaDropItemView.gameObject);
					}
					if (num + 1L >= componentsInChildren.Length)
					{
						break;
					}
					num++;
				}
				_harvestSiteModel.ClearHarvestObjects();
			}
			else
			{
				_harvestSiteModel.ClearHarvestObjects();
			}
		}

		public async global::Cysharp.Threading.Tasks.UniTask OnEnterSite()
		{
			global::Sekai.ScreenManager.Instance.ChangeUIScreen(global::Sekai.MenuScreenType.MysekaiHarvest);
			HarvestPresenter harvestPresenter = _harvestPresenter;
			if (harvestPresenter == null)
			{
				_harvestPresenter = new HarvestPresenter(_harvestSiteModel.SiteId);
				harvestPresenter = _harvestPresenter;
			}
			harvestPresenter.Initialize();
			_navMeshField.gameObject.SetActive(value: true);
			await SetupBGM();
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room.SendPlayerPlace(_harvestSiteModel.SiteType);
			global::Sekai.Mysekai.Site.SiteManager.Instance?.HideOtherSite(_harvestSiteModel.SiteType);
		}

		public global::Cysharp.Threading.Tasks.UniTask OnExitSite()
		{
			_navMeshField.gameObject.SetActive(value: false);
			_harvestPresenter?.Dispose();
			return global::Cysharp.Threading.Tasks.UniTask.CompletedTask;
		}

		public global::Cysharp.Threading.Tasks.UniTask CleanupCurrentSite(global::System.Threading.CancellationToken token)
		{
			return global::Cysharp.Threading.Tasks.UniTask.CompletedTask;
		}

		public async global::Cysharp.Threading.Tasks.UniTask PrepareForNextSite(global::System.Threading.CancellationToken token)
		{
			global::Sekai.ScreenManager.Instance.RemoveScreen(global::Sekai.MenuScreenType.MysekaiHarvest);
			HarvestSiteModel harvestSiteModel = _harvestSiteModel;
			if (harvestSiteModel.NeedHarvestRespawn)
			{
				harvestSiteModel.SetHarvestRespawn(isRespawn: false);
				await RespawnFixturesAsync();
			}
		}

		public async global::Cysharp.Threading.Tasks.UniTask OnFinishEnterAsync()
		{
			foreach (HarvestObjectPresenter item in (global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.HarvestObjectPresenter>)(global::System.Collections.Generic.List<global::Sekai.Mysekai.HarvestObjectPresenter>)_harvestSiteModel.HarvestObjects)
			{
				item?.Show();
			}
			if (MysekaiTutorialManager.IsTutorial)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.TryExecuteProcess(23, 3);
				if (global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.SectionId == 19 && _harvestSiteModel.SiteType == global::Sekai.MysekaiSiteType.grassland)
				{
					GenerateUnclaimedTreasureBox(_harvestSiteModel.SiteId, transform).Forget();
				}
			}
			else if (SiteEnvironmentUtility.HasTodayEnvironment())
			{
				_harvestPresenter?.TryShowBulkHarvestRuleSlide();
			}
			else
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.GameStateManager>.Instance.ChangeState(GameStateType.LearnSiteEnvironment);
			}
			await global::Cysharp.Threading.Tasks.UniTask.CompletedTask;
		}

		private async global::Cysharp.Threading.Tasks.UniTask SetupBGM()
		{
			await global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiBGMManager>.Instance.PlayBGMAsync(_harvestSiteModel.SiteId, SiteEnvironmentUtility.GetSiteEnvironmentId(_harvestSiteModel.SiteId), this.GetCancellationTokenOnDestroy()).SuppressCancellationThrow();
		}

		public GridData[] GetGridDataAll()
		{
			return _harvestSiteModel.GetGridDataAll();
		}

		public void ShowSite()
		{
			try
			{
				SiteView?.ShowSite(isActiveFixtures: false);
				foreach (HarvestObjectPresenter item in (global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.HarvestObjectPresenter>)(global::System.Collections.Generic.List<global::Sekai.Mysekai.HarvestObjectPresenter>)_harvestSiteModel.HarvestObjects)
				{
					item?.Show();
				}
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
		}

		public void HideSite()
		{
			SiteView?.HideSite(isDeactiveFixtures: false);
			foreach (HarvestObjectPresenter item in (global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.HarvestObjectPresenter>)(global::System.Collections.Generic.List<global::Sekai.Mysekai.HarvestObjectPresenter>)_harvestSiteModel.HarvestObjects)
			{
				item?.Hide();
			}
		}

		public bool IsInWater()
		{
			return false;
		}

		public void RebuildNavMeshSurface()
		{
		}

		public int GetCurrentTotalPutCost()
		{
			return _harvestSiteModel.GetTotalLayoutedCost();
		}

		public void DestroyObject()
		{
			UnityEngine.Object.Destroy(gameObject);
		}

		public global::Cysharp.Threading.Tasks.UniTask OnPreRemoveSite(global::System.Threading.CancellationToken token)
		{
			return global::Cysharp.Threading.Tasks.UniTask.CompletedTask;
		}
	}
}
