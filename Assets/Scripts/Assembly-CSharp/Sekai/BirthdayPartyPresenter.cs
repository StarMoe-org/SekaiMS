using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using ReSekai.Decompiler;
using Sekai.ApiData;
using Sekai.Extensions;
using Sekai.Mysekai;
using Sekai.Mysekai.Multi;
using Sekai.Mysekai.Site;
using Sekai.Service;
using Sekai.Utility;
using UnityEngine;

namespace Sekai
{
	public class BirthdayPartyPresenter : global::System.IDisposable
	{
		[StructLayout((LayoutKind)3)]
		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private struct _003CExecuteAsync_003Ed__13 : global::System.Runtime.CompilerServices.IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public global::Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public BirthdayPartyPresenter _003C_003E4__this;

			public int masterBirthdayPartyId;

			public global::Sekai.Mysekai.FixtureController targetFixture;

			internal global::Sekai.ApiData.MasterMysekaiSystemFixture _003CmasterSystemFixture_003E5__2;

			internal bool _003CisActioned_003E5__3;

			internal UserResource[] _003Crewards_003E5__4;

			internal global::Cysharp.Threading.Tasks.UniTask<bool>.Awaiter _003C_003Eu__1;

			internal global::Cysharp.Threading.Tasks.UniTask<global::Sekai.ApiData.UserMysekaiSystemFixtureActionResponse>.Awaiter _003C_003Eu__2;

			internal global::Cysharp.Threading.Tasks.UniTask.Awaiter _003C_003Eu__3;

			public void MoveNext()
			{
				int num;
				BirthdayPartyPresenter birthdayPartyPresenter = default;
				bool flag = default;
				global::System.Exception ex3;
				int num3;
				try
				{
					num = _003C_003E1__state;
					birthdayPartyPresenter = _003C_003E4__this;
					global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter18;
					global::Cysharp.Threading.Tasks.UniTask<bool>.Awaiter awaiter9;
					global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter8;
					global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter13;
					global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter25;
					global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter24;
					global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter11;
					global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter6;
					global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter5;
					global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter23;
					global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter16;
					global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter15;
					global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter22;
					global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter21;
					global::Cysharp.Threading.Tasks.UniTask<global::Sekai.ApiData.UserMysekaiSystemFixtureActionResponse>.Awaiter awaiter20;
					global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter;
					if ((uint)num <= 16u)
					{
						switch (num)
						{
						case 16:
							break;
						case 15:
							awaiter18 = _003C_003Eu__3;
							_003C_003Eu__3 = default;
							_003C_003E1__state = -1;
							flag = true;
							goto IL_1cfe;
						case 14:
							awaiter9 = _003C_003Eu__1;
							_003C_003Eu__1 = default;
							_003C_003E1__state = -1;
							flag = true;
							goto IL_1bf1;
						case 13:
							awaiter8 = _003C_003Eu__3;
							_003C_003Eu__3 = default;
							_003C_003E1__state = -1;
							flag = true;
							goto IL_1a03;
						case 12:
							awaiter13 = _003C_003Eu__3;
							_003C_003Eu__3 = default;
							_003C_003E1__state = -1;
							flag = true;
							goto IL_18ec;
						case 11:
							awaiter25 = _003C_003Eu__3;
							_003C_003Eu__3 = default;
							_003C_003E1__state = -1;
							flag = true;
							goto IL_17e3;
						case 10:
							awaiter24 = _003C_003Eu__3;
							_003C_003Eu__3 = default;
							_003C_003E1__state = -1;
							flag = true;
							goto IL_16ef;
						case 9:
							awaiter11 = _003C_003Eu__3;
							_003C_003Eu__3 = default;
							_003C_003E1__state = -1;
							flag = true;
							goto IL_15a3;
						case 8:
							awaiter6 = _003C_003Eu__3;
							_003C_003Eu__3 = default;
							_003C_003E1__state = -1;
							flag = true;
							goto IL_149c;
						case 7:
							awaiter5 = _003C_003Eu__3;
							_003C_003Eu__3 = default;
							_003C_003E1__state = -1;
							flag = true;
							goto IL_13a8;
						case 6:
							awaiter23 = _003C_003Eu__3;
							_003C_003Eu__3 = default;
							_003C_003E1__state = -1;
							flag = true;
							goto IL_1277;
						case 5:
							awaiter16 = _003C_003Eu__3;
							_003C_003Eu__3 = default;
							_003C_003E1__state = -1;
							flag = true;
							goto IL_10ae;
						case 4:
							awaiter15 = _003C_003Eu__3;
							_003C_003Eu__3 = default;
							_003C_003E1__state = -1;
							flag = true;
							goto IL_0f90;
						case 3:
							awaiter22 = _003C_003Eu__3;
							_003C_003Eu__3 = default;
							_003C_003E1__state = -1;
							flag = true;
							goto IL_0e89;
						case 2:
							awaiter21 = _003C_003Eu__3;
							_003C_003Eu__3 = default;
							_003C_003E1__state = -1;
							flag = true;
							goto IL_0d85;
						case 1:
							awaiter20 = _003C_003Eu__2;
							_003C_003Eu__2 = default;
							_003C_003E1__state = -1;
							flag = true;
							goto IL_09e2;
						default:
							goto IL_03f1;
						}
						awaiter = _003C_003Eu__3;
						_003C_003Eu__3 = default;
						_003C_003E1__state = -1;
						flag = true;
						goto IL_1e1c;
					}
					flag = (uint)num >> 31 != 0;
					int num2 = masterBirthdayPartyId;
					global::Sekai.Mysekai.FixtureController fixtureController = targetFixture;
					flag = (uint)num >> 31 != 0;
					birthdayPartyPresenter.Initialize(num2, fixtureController);
					flag = (uint)num >> 31 != 0;
					MasterDataManager instance = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance;
					global::Sekai.Mysekai.FixtureController fixtureController2 = targetFixture;
					flag = (uint)num >> 31 != 0;
					flag = (uint)num >> 31 != 0;
					int fixtureId = fixtureController2.FixtureId;
					flag = (uint)num >> 31 != 0;
					flag = (uint)num >> 31 != 0;
					_003CmasterSystemFixture_003E5__2 = instance.GetMasterSystemFixtureByFixtureId(fixtureId);
					flag = (uint)num >> 31 != 0;
					global::Cysharp.Threading.Tasks.UniTask<bool>.Awaiter awaiter3;
					if (_003CmasterSystemFixture_003E5__2 != null)
					{
						flag = (uint)num >> 31 != 0;
						UserDataManager instance2 = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance;
						global::Sekai.ApiData.MasterMysekaiSystemFixture masterMysekaiSystemFixture = _003CmasterSystemFixture_003E5__2;
						flag = (uint)num >> 31 != 0;
						flag = (uint)num >> 31 != 0;
						int id = masterMysekaiSystemFixture.id;
						flag = (uint)num >> 31 != 0;
						bool isActioned = (_003CisActioned_003E5__3 = instance2.IsActionedSystemFixture(id));
						flag = (uint)num >> 31 != 0;
						flag = (uint)num >> 31 != 0;
						global::Cysharp.Threading.Tasks.UniTask<bool> task = birthdayPartyPresenter.ShowConfirmDialog(isActioned);
						flag = (uint)num >> 31 != 0;
						if (task.Status != global::Cysharp.Threading.Tasks.UniTaskStatus.Pending)
						{
							global::Cysharp.Threading.Tasks.UniTask<bool>.Awaiter awaiter2 = new global::Cysharp.Threading.Tasks.UniTask<bool>.Awaiter(in task);
							flag = (uint)num >> 31 != 0;
							awaiter3 = awaiter2;
							goto IL_0839;
						}
						_003C_003E1__state = 0;
						_003C_003Eu__1 = new global::Cysharp.Threading.Tasks.UniTask<bool>.Awaiter(in task);
						flag = false;
						global::Cysharp.Threading.Tasks.UniTask<bool>.Awaiter awaiter4 = new global::Cysharp.Threading.Tasks.UniTask<bool>.Awaiter(in task);
						flag = false;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter4, ref this);
						goto IL_21aa;
					}
					object[] args = global::System.Array.Empty<object>();
					flag = (uint)num >> 31 != 0;
					global::CP.LogUtility.LogError("誕生日のカットシーンを再生しようとしましたが、MasterSystemFixtureにマスターデータに存在しませんでした。", args);
					goto end_IL_0006;
					IL_13a8:
					awaiter5.GetResult();
					global::Cysharp.Threading.Tasks.UniTask task2 = birthdayPartyPresenter.FadeOutAsync(1f);
					if (task2.Status != global::Cysharp.Threading.Tasks.UniTaskStatus.Pending)
					{
						awaiter6 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task2);
						goto IL_149c;
					}
					_003C_003E1__state = 8;
					_003C_003Eu__3 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task2);
					flag = false;
					global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter7 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task2);
					flag = false;
					_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter7, ref this);
					goto IL_21aa;
					IL_1a03:
					awaiter8.GetResult();
					global::Sekai.Mysekai.ISiteController currentSite = global::Sekai.Mysekai.Site.SiteManager.Instance.GetCurrentSite();
					global::Cysharp.Threading.Tasks.UniTask<bool> task3 = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiBGMManager>.Instance.PlayBGMAsync(currentSite.SiteModel.SiteId, global::Sekai.Mysekai.SiteEnvironmentUtility.GetSiteEnvironmentId(currentSite.SiteModel.SiteId), birthdayPartyPresenter._cancellationTokenSource.Token).SuppressCancellationThrow();
					if (task3.Status != global::Cysharp.Threading.Tasks.UniTaskStatus.Pending)
					{
						awaiter9 = new global::Cysharp.Threading.Tasks.UniTask<bool>.Awaiter(in task3);
						goto IL_1bf1;
					}
					_003C_003E1__state = 14;
					_003C_003Eu__1 = new global::Cysharp.Threading.Tasks.UniTask<bool>.Awaiter(in task3);
					flag = false;
					global::Cysharp.Threading.Tasks.UniTask<bool>.Awaiter awaiter10 = new global::Cysharp.Threading.Tasks.UniTask<bool>.Awaiter(in task3);
					flag = false;
					_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter10, ref this);
					goto IL_21aa;
					IL_149c:
					awaiter6.GetResult();
					global::Cysharp.Threading.Tasks.UniTask task4 = global::Sekai.Mysekai.MysekaiPlayerTalkAction.ForceBirthdayPartyTalk(birthdayPartyPresenter._masterBirthdayParty, 3);
					if (task4.Status != global::Cysharp.Threading.Tasks.UniTaskStatus.Pending)
					{
						awaiter11 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task4);
						goto IL_15a3;
					}
					_003C_003E1__state = 9;
					_003C_003Eu__3 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task4);
					flag = false;
					global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter12 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task4);
					flag = false;
					_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter12, ref this);
					goto IL_21aa;
					IL_18ec:
					awaiter13.GetResult();
					birthdayPartyPresenter.DeleteBirthdayCharacters();
					global::Cysharp.Threading.Tasks.UniTask task5 = birthdayPartyPresenter.RestoreCharacters();
					if (task5.Status != global::Cysharp.Threading.Tasks.UniTaskStatus.Pending)
					{
						awaiter8 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task5);
						goto IL_1a03;
					}
					_003C_003E1__state = 13;
					_003C_003Eu__3 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task5);
					flag = false;
					global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter14 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task5);
					flag = false;
					_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter14, ref this);
					goto IL_21aa;
					IL_0f90:
					awaiter15.GetResult();
					birthdayPartyPresenter.SetCharacterWaitTalkObjective(2);
					birthdayPartyPresenter.RegisterBackKeyProcess();
					global::Cysharp.Threading.Tasks.UniTask task6 = birthdayPartyPresenter.WaitEndBirthdayPartyAsync();
					if (task6.Status != global::Cysharp.Threading.Tasks.UniTaskStatus.Pending)
					{
						awaiter16 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task6);
						goto IL_10ae;
					}
					_003C_003E1__state = 5;
					_003C_003Eu__3 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task6);
					flag = false;
					global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter17 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task6);
					flag = false;
					_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter17, ref this);
					goto IL_21aa;
					IL_1bf1:
					bool result = awaiter9.GetResult();
					birthdayPartyPresenter.DisposeBirthdayBgm();
					global::Cysharp.Threading.Tasks.UniTask task7 = birthdayPartyPresenter.FadeOutAsync(1f);
					if (task7.Status != global::Cysharp.Threading.Tasks.UniTaskStatus.Pending)
					{
						awaiter18 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task7);
						goto IL_1cfe;
					}
					_003C_003E1__state = 15;
					_003C_003Eu__3 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task7);
					flag = false;
					global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter19 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task7);
					flag = false;
					_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter19, ref this);
					goto IL_21aa;
					IL_0e89:
					awaiter22.GetResult();
					global::Cysharp.Threading.Tasks.UniTask task8 = global::Sekai.Mysekai.MysekaiPlayerTalkAction.ForceBirthdayPartyTalk(birthdayPartyPresenter._masterBirthdayParty, 1);
					if (task8.Status != global::Cysharp.Threading.Tasks.UniTaskStatus.Pending)
					{
						awaiter15 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task8);
						goto IL_0f90;
					}
					_003C_003E1__state = 4;
					_003C_003Eu__3 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task8);
					flag = false;
					global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter26 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task8);
					flag = false;
					_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter26, ref this);
					goto IL_21aa;
					IL_03f1:
					awaiter3 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					_003C_003E1__state = -1;
					flag = true;
					IL_0839:
					if (!awaiter3.GetResult())
					{
						goto IL_2203;
					}
					_003Crewards_003E5__4 = null;
					if (_003CisActioned_003E5__3)
					{
						goto IL_0a5b;
					}
					global::Sekai.Service.MysekaiSystemFixtureActionService mysekaiSystemFixtureActionService = new global::Sekai.Service.MysekaiSystemFixtureActionService();
					global::Sekai.ApiData.MasterMysekaiSystemFixture masterMysekaiSystemFixture2 = _003CmasterSystemFixture_003E5__2;
					global::Cysharp.Threading.Tasks.UniTask<global::Sekai.ApiData.UserMysekaiSystemFixtureActionResponse> task9 = mysekaiSystemFixtureActionService.ExecuteAPI(masterMysekaiSystemFixture2.id, birthdayPartyPresenter._cancellationTokenSource.Token);
					if (task9.Status != global::Cysharp.Threading.Tasks.UniTaskStatus.Pending)
					{
						awaiter20 = new global::Cysharp.Threading.Tasks.UniTask<global::Sekai.ApiData.UserMysekaiSystemFixtureActionResponse>.Awaiter(in task9);
						goto IL_09e2;
					}
					_003C_003E1__state = 1;
					_003C_003Eu__2 = new global::Cysharp.Threading.Tasks.UniTask<global::Sekai.ApiData.UserMysekaiSystemFixtureActionResponse>.Awaiter(in task9);
					flag = false;
					global::Cysharp.Threading.Tasks.UniTask<global::Sekai.ApiData.UserMysekaiSystemFixtureActionResponse>.Awaiter awaiter27 = new global::Cysharp.Threading.Tasks.UniTask<global::Sekai.ApiData.UserMysekaiSystemFixtureActionResponse>.Awaiter(in task9);
					flag = false;
					_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter27, ref this);
					goto IL_21aa;
					IL_1cfe:
					awaiter18.GetResult();
					global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.GameStateManager>.Instance.RemoveContext(global::Sekai.Mysekai.MysekaiContextType.Birthday);
					global::Cysharp.Threading.Tasks.UniTask task10 = birthdayPartyPresenter.UpdateUI();
					if (task10.Status != global::Cysharp.Threading.Tasks.UniTaskStatus.Pending)
					{
						awaiter = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task10);
						goto IL_1e1c;
					}
					_003C_003E1__state = 16;
					_003C_003Eu__3 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task10);
					flag = false;
					global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter28 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task10);
					flag = false;
					_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter28, ref this);
					goto IL_21aa;
					IL_10ae:
					awaiter16.GetResult();
					ScreenManager instance3 = ScreenManager.Instance;
					global::System.Delegate obj = global::System.Delegate.Remove(instance3.OnExecuteMysekaiBackKeyProcess, new global::System.Action(birthdayPartyPresenter.OnBackKeyForBirthday));
					if (obj is not null && !(obj is global::System.Action))
					{
						throw new global::System.InvalidCastException();
					}
					instance3.OnExecuteMysekaiBackKeyProcess = obj as global::System.Action;
					birthdayPartyPresenter.SetCharacterCantTalkState();
					global::Cysharp.Threading.Tasks.UniTask task11 = birthdayPartyPresenter.FadeInAsync(1f);
					if (task11.Status != global::Cysharp.Threading.Tasks.UniTaskStatus.Pending)
					{
						awaiter23 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task11);
						goto IL_1277;
					}
					_003C_003E1__state = 6;
					_003C_003Eu__3 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task11);
					flag = false;
					global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter29 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task11);
					flag = false;
					_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter29, ref this);
					goto IL_21aa;
					IL_15a3:
					awaiter11.GetResult();
					birthdayPartyPresenter.ShowCharacterEndMotion().Forget();
					global::Cysharp.Threading.Tasks.UniTask task12 = global::Cysharp.Threading.Tasks.UniTask.Delay(2000, ignoreTimeScale: false, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, birthdayPartyPresenter._cancellationTokenSource.Token);
					if (task12.Status != global::Cysharp.Threading.Tasks.UniTaskStatus.Pending)
					{
						awaiter24 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task12);
						goto IL_16ef;
					}
					_003C_003E1__state = 10;
					_003C_003Eu__3 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task12);
					flag = false;
					global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter30 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task12);
					flag = false;
					_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter30, ref this);
					goto IL_21aa;
					IL_09e2:
					global::Sekai.ApiData.UserMysekaiSystemFixtureActionResponse result2 = awaiter20.GetResult();
					if (result2 == null)
					{
						goto IL_2203;
					}
					_003Crewards_003E5__4 = result2.obtainedResources.ToArray();
					goto IL_0a5b;
					IL_1e1c:
					awaiter.GetResult();
					global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room.SetPlayerStateSyncEnabled(enabled: true);
					global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiMultiplayPlayerController>.Instance.ShowOtherPlayers(global::Sekai.Mysekai.Site.SiteManager.Instance.CurrentSiteType);
					global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room.SendAvatarVisible(isVisible: true);
					global::Sekai.Mysekai.MysekaiUtility.ShowMysekaiMultiplayUI();
					if (!_003Crewards_003E5__4.IsNullOrEmpty())
					{
						ScreenManager.Instance.ShowSubWindowDialog<CommonRewardSubWindowDialog>(null, null, allowCloseExternal: true, DialogType.CommonRewardSubWindowDialog).Setup(_003Crewards_003E5__4, 0, DialogBase.OpenSE.Reward);
					}
					_003CmasterSystemFixture_003E5__2 = null;
					_003Crewards_003E5__4 = null;
					goto IL_21c7;
					IL_0a5b:
					if (global::CP.SingletonMonoBehaviour<global::Sekai.MultiplayCore>.Instance.IsConnected)
					{
						global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.OnError = birthdayPartyPresenter.OnErrorDisconnected;
						global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.GameStateManager>.Instance.AddContext(global::Sekai.Mysekai.MysekaiContextType.Birthday);
						global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiMultiplayPlayerController>.Instance.HideAllOtherPlayers();
						global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room.SetPlayerStateSyncEnabled(enabled: false);
						global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room.SendAvatarVisible(isVisible: false);
						global::Sekai.Mysekai.MysekaiUtility.HideMysekaiMultiplayUI();
						global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiMultiplayPlayerController>.Instance.HidePlayerInfo();
						ScreenManager.Instance.OnExecuteMysekaiBackKeyProcess = null;
						global::Cysharp.Threading.Tasks.UniTask task13 = birthdayPartyPresenter.PlayCutSceneAsync(birthdayPartyPresenter.OnStartFadeInCallBack, birthdayPartyPresenter.OnEndFadeOutCallback);
						if (task13.Status != global::Cysharp.Threading.Tasks.UniTaskStatus.Pending)
						{
							awaiter21 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task13);
							goto IL_0d85;
						}
						_003C_003E1__state = 2;
						_003C_003Eu__3 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task13);
						flag = false;
						global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter31 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task13);
						flag = false;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter31, ref this);
						goto IL_21aa;
					}
					global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.OpenErrorDialog();
					goto IL_2203;
					IL_1277:
					awaiter23.GetResult();
					birthdayPartyPresenter.EnableStopWhenIdleState(state: false);
					birthdayPartyPresenter.PutAndLookPlayerBesideFixture();
					global::Cysharp.Threading.Tasks.UniTask task14 = global::Cysharp.Threading.Tasks.UniTask.Delay(500);
					if (task14.Status != global::Cysharp.Threading.Tasks.UniTaskStatus.Pending)
					{
						awaiter5 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task14);
						goto IL_13a8;
					}
					_003C_003E1__state = 7;
					_003C_003Eu__3 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task14);
					flag = false;
					global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter32 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task14);
					flag = false;
					_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter32, ref this);
					goto IL_21aa;
					IL_16ef:
					awaiter24.GetResult();
					global::Cysharp.Threading.Tasks.UniTask task15 = birthdayPartyPresenter.FadeInAsync(2f);
					if (task15.Status != global::Cysharp.Threading.Tasks.UniTaskStatus.Pending)
					{
						awaiter25 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task15);
					}
					else
					{
						_003C_003E1__state = 11;
						_003C_003Eu__3 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task15);
						flag = false;
						global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter33 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task15);
						flag = false;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter33, ref this);
						goto IL_21aa;
					}
					IL_17e3:
					awaiter25.GetResult();
					birthdayPartyPresenter.EnableStopWhenIdleState(state: true);
					global::Cysharp.Threading.Tasks.UniTask task16 = birthdayPartyPresenter.RemoveCharactersActionButton();
					if (task16.Status != global::Cysharp.Threading.Tasks.UniTaskStatus.Pending)
					{
						awaiter13 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task16);
						goto IL_18ec;
					}
					_003C_003E1__state = 12;
					_003C_003Eu__3 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task16);
					flag = false;
					global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter34 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task16);
					flag = false;
					_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter34, ref this);
					goto IL_21aa;
					IL_0d85:
					awaiter21.GetResult();
					birthdayPartyPresenter.CacheBirthdayBgm();
					global::Cysharp.Threading.Tasks.UniTask task17 = birthdayPartyPresenter.ChangeUIForBirthday();
					if (task17.Status != global::Cysharp.Threading.Tasks.UniTaskStatus.Pending)
					{
						awaiter22 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task17);
						goto IL_0e89;
					}
					_003C_003E1__state = 3;
					_003C_003Eu__3 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task17);
					flag = false;
					global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter35 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task17);
					flag = false;
					_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter35, ref this);
					goto IL_21aa;
					end_IL_0006:;
				}
				catch (global::System.Exception ex)
				{
					try
					{
						if (!(ex is global::System.OperationCanceledException))
						{
							throw ex;
						}
						if (birthdayPartyPresenter == null)
						{
							throw new global::System.NullReferenceException();
						}
					}
					catch (global::System.Exception ex2)
					{
						ex3 = ex2;
						num3 = 0;
						goto IL_221d;
					}
					goto IL_21c7;
				}
				flag = (uint)num >> 31 != 0;
				goto IL_2203;
				IL_221d:
				try
				{
					if (flag)
					{
						global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.GameStateManager>.Instance.RemoveContext(global::Sekai.Mysekai.MysekaiContextType.Birthday);
						birthdayPartyPresenter.ResetBackKeyProcess();
						global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.OnError = null;
					}
					if (ex3 != null)
					{
						throw ex3;
					}
				}
				catch (global::System.Exception exception)
				{
					_003C_003E1__state = -2;
					_003C_003Et__builder.SetException(exception);
					return;
				}
				if ((uint)num3 <= 49u && (((1L << num3) & 1L) | (long)((((ulong)(1L << num3) >> 21) & 1L) << 21) | (long)((((ulong)(1L << num3) >> 49) & 1L) << 49)) != 0L)
				{
					_003C_003E1__state = -2;
					_003C_003Et__builder.SetResult();
				}
				return;
				IL_21aa:
				flag = false;
				ex3 = null;
				num3 = 23;
				goto IL_221d;
				IL_2203:
				ex3 = null;
				num3 = 21;
				goto IL_221d;
				IL_21c7:
				ex3 = null;
				num3 = 49;
				goto IL_221d;
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			public void SetStateMachine(global::System.Runtime.CompilerServices.IAsyncStateMachine stateMachine)
			{
				_003C_003Et__builder.SetStateMachine(stateMachine);
			}
		}

		private const float DEFAULT_OFFSET_ANGLE = 30f;

		private const float DEFAULT_LENGTH = 0.75f;

		private const int NIGO_MIKU_GAME_CHARACTER_UNIT_ID = 31;

		private const float NIGO_MIKU_OFFSET_ANGLE = 49f;

		private const float NIGO_MIKU_LENGTH = 0.94f;

		private global::Sekai.ApiData.MasterBirthdayParty _masterBirthdayParty;

		private MasterGameCharacter _masterGameCharacter;

		private global::System.Threading.CancellationTokenSource _cancellationTokenSource;

		private global::Sekai.Mysekai.FixtureController _targetFixture;

		private bool _birthdayEndFlag;

		private string _birhdayBgm;

		public static bool IsExecutable(global::Sekai.Mysekai.MysekaiUniqueID fixtureUid, out global::Sekai.ApiData.MasterBirthdayParty masterBirthDayParty)
		{
			global::Sekai.Mysekai.FixtureController fixture = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetFixture(fixtureUid);
			global::Sekai.ApiData.MasterMysekaiSystemFixture masterSystemFixtureByFixtureId = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterSystemFixtureByFixtureId(fixture.FixtureId);
			if (masterSystemFixtureByFixtureId != null)
			{
				int externalId = masterSystemFixtureByFixtureId.externalId;
				global::Sekai.ApiData.MasterBirthdayParty masterBirthdayParty = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterBirthdayParty(externalId);
				if (masterBirthdayParty != null)
				{
					masterBirthDayParty = masterBirthdayParty;
					return true;
				}
				global::CP.LogUtility.LogError($"誕生日のカットシーンを再生しようとしましたが、MasterBirthdayPartyにマスターデータに存在しませんでした。externalId: {externalId}");
				masterBirthDayParty = null;
				return false;
			}
			global::CP.LogUtility.LogError("誕生日のカットシーンを再生しようとしましたが、MasterSystemFixtureにマスターデータに存在しませんでした。");
			masterBirthDayParty = null;
			return false;
		}

		[global::System.Runtime.CompilerServices.AsyncStateMachineAttribute(typeof(_003CExecuteAsync_003Ed__13))]
		public global::Cysharp.Threading.Tasks.UniTask ExecuteAsync(int masterBirthdayPartyId, global::Sekai.Mysekai.FixtureController targetFixture)
		{
			_003CExecuteAsync_003Ed__13 obj = new _003CExecuteAsync_003Ed__13
			{
				_003C_003E1__state = -1,
				_003C_003E4__this = this,
				masterBirthdayPartyId = masterBirthdayPartyId,
				targetFixture = targetFixture
			};
			obj.MoveNext();
			return ((global::Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder)obj._003C_003Et__builder).Task;
		}

		private void EnableStopWhenIdleState(bool state)
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.FindNPC(_masterBirthdayParty.gameCharacterUnitId).SetEnableStopWhenIdleState(state);
		}

		private void CacheBirthdayBgm()
		{
			_birhdayBgm = global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.GetCurrentBGMName();
		}

		private void DisposeBirthdayBgm()
		{
			if (global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.IsLoadedSoundBundle("mysekai/sound/bgm/" + _birhdayBgm))
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.UnloadSoundBundle("mysekai/sound/bgm/" + _birhdayBgm);
			}
		}

		private void SetCharacterCantTalkState()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.FindNPC(_masterBirthdayParty.gameCharacterUnitId)?.SetTalkEnabled(state: false);
		}

		private async global::Cysharp.Threading.Tasks.UniTask ShowCharacterEndMotion()
		{
			BirthdayEndCharacterMotionData birthdayEndCharacterMotionData = (await AssetBundleUtility.LoadOrDownloadAssetAsync<BirthdayEndCharacterMotionDataList>("mysekai/birthday/birthday_end_character_motion_data_list", "BirthdayEndCharacterMotionDataList", disposeAssetBundle: true)).BirthdayEndCharacterMotionDatas.FirstOrDefault((BirthdayEndCharacterMotionData data) =>
			{
				global::Sekai.ApiData.MasterBirthdayParty masterBirthdayParty = _masterBirthdayParty;
				return data.CharacterId == masterBirthdayParty.gameCharacterUnitId;
			});
			global::Sekai.Mysekai.NPCAvatarPresenter nPCAvatarPresenter = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.FindNPC(_masterBirthdayParty.gameCharacterUnitId);
			if (birthdayEndCharacterMotionData != null)
			{
				if (nPCAvatarPresenter != null)
				{
					nPCAvatarPresenter.ChangeEyePattern(birthdayEndCharacterMotionData.EyeName);
					nPCAvatarPresenter.ChangeLipSyncPattern(birthdayEndCharacterMotionData.MouthName);
					await nPCAvatarPresenter.ChangeAnimation(birthdayEndCharacterMotionData.MotionName, hasExitTime: true);
				}
				else
				{
					global::CP.LogUtility.LogError("誕生日会のキャラクターの手を振るモーションを再生しようとしましたが、NPCを見つけられませんでした。");
				}
			}
			else
			{
				global::CP.LogUtility.LogError("誕生日会のキャラクターの手を振るモーションを再生しようとしましたが、MasterBirthdayPartyのマスターデータに存在しませんでした。");
			}
		}

		private void CreateBirthdayCharacter()
		{
			global::Sekai.Mysekai.NPCAvatarView nPCAvatarView = global::Sekai.Utility.AvatarUtility.CreateAndSetupNPCAvatarView(_masterBirthdayParty.gameCharacterUnitId, 1, null);
			if (!(nPCAvatarView == null))
			{
				global::Sekai.Mysekai.AvatarFactory.CreateNPCAvatarForMulti(_masterBirthdayParty.gameCharacterUnitId, nPCAvatarView, 1).Show();
			}
		}

		private void DestroyCharacters()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room.SendAllNpcWarpImmediatelyAndDestroy(new global::Sekai.Mysekai.Multi.NpcLeavePayload
			{
				type = 1
			});
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.DestroySpawnedNpcImmediately();
		}

		private async global::Cysharp.Threading.Tasks.UniTask RestoreCharacters()
		{
			global::Sekai.Mysekai.SceneMysekai activeSceneComponent = global::CP.SingletonMonoBehaviour<global::Sekai.SceneManager>.Instance.GetActiveSceneComponent<global::Sekai.Mysekai.SceneMysekai>();
			if (activeSceneComponent == null)
			{
				global::CP.LogUtility.LogError("SceneMysekai is not found. Cannot restore NPC.");
				return;
			}
			global::Cysharp.Threading.Tasks.TimeoutController timeoutController = new global::Cysharp.Threading.Tasks.TimeoutController();
			global::System.Threading.CancellationTokenSource tokenSource = global::System.Threading.CancellationTokenSource.CreateLinkedTokenSource(token2: timeoutController.Timeout(global::System.TimeSpan.FromSeconds(30.0)), token1: _cancellationTokenSource.Token);
			try
			{
				await activeSceneComponent.RestoreNpcAsync(tokenSource.Token);
				tokenSource.Token.ThrowIfCancellationRequested();
			}
			catch (global::System.Exception)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.OpenErrorDialog();
			}
			finally
			{
				timeoutController.Dispose();
				global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose(ref tokenSource);
			}
		}

		private void DeleteBirthdayCharacters()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.DisposeNPCAll();
		}

		private async global::Cysharp.Threading.Tasks.UniTask<bool> ShowConfirmDialog(bool isActioned)
		{
			return (!isActioned) ? (await ShowFirstConfirmDialog()) : (await ShowAfterSecondTimeConfirmDialog());
		}

		private async global::Cysharp.Threading.Tasks.UniTask<bool> ShowAfterSecondTimeConfirmDialog()
		{
			bool isOk = false;
			bool dialogSelectFlag = false;
			ScreenManager.Instance.Show2ButtonDialog<Common2ButtonDialog>(DialogType.Common2ButtonDialog, string.Empty, "WORD_OK", "WORD_CANCEL", () =>
			{
				isOk = true;
				dialogSelectFlag = true;
			}, () =>
			{
				dialogSelectFlag = true;
			}, DisplayLayerType.Layer_Dialog, DialogSize.Small).SetWordingText("WORD_MYSEKAI_BIRTHDAY_PARTY_REMEMBER_CONFIRM", _masterGameCharacter.givenName);
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => dialogSelectFlag, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, _cancellationTokenSource.Token);
			return isOk;
		}

		private async global::Cysharp.Threading.Tasks.UniTask<bool> ShowFirstConfirmDialog()
		{
			bool isOk = false;
			bool dialogSelectFlag = false;
			ScreenManager.Instance.Show2ButtonDialog<Common2ButtonDialog>(DialogType.Common2ButtonDialog, string.Empty, "WORD_START_BIRTHDAY_PARTY", "WORD_CANCEL", () =>
			{
				isOk = true;
				dialogSelectFlag = true;
			}, () =>
			{
				dialogSelectFlag = true;
			}, DisplayLayerType.Layer_Dialog, DialogSize.Small).SetWordingText("WORD_MYSEKAI_BIRTHDAY_PARTY_CONFIRM", _masterGameCharacter.givenName);
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => dialogSelectFlag, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, _cancellationTokenSource.Token);
			return isOk;
		}

		private async global::Cysharp.Threading.Tasks.UniTask WaitCharacterTalk()
		{
			global::Sekai.Mysekai.NPCAvatarPresenter targetNPC = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.FindNPC(_masterBirthdayParty.gameCharacterUnitId);
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => targetNPC.CurrentStateType == global::Sekai.Mysekai.NPCActionStateType.Talk, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, _cancellationTokenSource.Token);
			HideCharacterTalkIcon();
			await global::Cysharp.Threading.Tasks.UniTask.WaitWhile(() => targetNPC.CurrentStateType == global::Sekai.Mysekai.NPCActionStateType.Talk, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, _cancellationTokenSource.Token);
		}

		private void HideCharacterTalkIcon()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.FindNPC(_masterBirthdayParty.gameCharacterUnitId).SetEnableTalkIcon(enable: false);
		}

		private async global::Cysharp.Threading.Tasks.UniTask ChangeUIForBirthday()
		{
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => !ScreenManager.Instance.IsUILayerWorking, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, _cancellationTokenSource.Token);
			ScreenLayerMysekaiHome layerComponent = ScreenManager.Instance.GetLayerComponent<ScreenLayerMysekaiHome>(MenuScreenType.MysekaiHome);
			if (layerComponent != null)
			{
				layerComponent.UpdateUI();
				layerComponent.SetOnClickEndBirthdayPartyButton(() =>
				{
					OnClickBackButton().Forget();
				});
			}
			global::Sekai.Mysekai.ScreenLayerMysekaiMyRoom layerComponent2 = ScreenManager.Instance.GetLayerComponent<global::Sekai.Mysekai.ScreenLayerMysekaiMyRoom>(MenuScreenType.MysekaiMyRoom);
			if (layerComponent2 != null)
			{
				layerComponent2.UpdateUI();
				layerComponent2.SetOnClickEndBirthdayPartyButton(() =>
				{
					OnClickBackButton().Forget();
				});
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask RemoveCharactersActionButton()
		{
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => !ScreenManager.Instance.IsUILayerWorking, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, _cancellationTokenSource.Token);
			global::Sekai.Mysekai.NPCAvatarPresenter nPCAvatarPresenter = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.FindNPC(_masterBirthdayParty.gameCharacterUnitId);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.ObjectCollisionManager>.Instance.RemoveCollisionObject((global::Sekai.Mysekai.NPCAvatarView)nPCAvatarPresenter.CollisionObject);
		}

		private async global::Cysharp.Threading.Tasks.UniTask UpdateUI()
		{
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => !ScreenManager.Instance.IsUILayerWorking, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, _cancellationTokenSource.Token);
			ScreenLayerMysekaiHome layerComponent = ScreenManager.Instance.GetLayerComponent<ScreenLayerMysekaiHome>(MenuScreenType.MysekaiHome);
			if (layerComponent != null)
			{
				layerComponent.UpdateUI();
			}
			global::Sekai.Mysekai.ScreenLayerMysekaiMyRoom layerComponent2 = ScreenManager.Instance.GetLayerComponent<global::Sekai.Mysekai.ScreenLayerMysekaiMyRoom>(MenuScreenType.MysekaiMyRoom);
			if (layerComponent2 != null)
			{
				layerComponent2.UpdateUI();
			}
		}

		private void RegisterBackKeyProcess()
		{
			ScreenManager.Instance.OnExecuteMysekaiBackKeyProcess = null;
			ScreenManager instance = ScreenManager.Instance;
			global::System.Delegate obj = global::System.Delegate.Combine(instance.OnExecuteMysekaiBackKeyProcess, new global::System.Action(OnBackKeyForBirthday));
			if (obj is not null && !(obj is global::System.Action))
			{
				throw new global::System.InvalidCastException();
			}
			instance.OnExecuteMysekaiBackKeyProcess = obj as global::System.Action;
		}

		private void ResetBackKeyProcess()
		{
			ScreenManager.Instance.OnExecuteMysekaiBackKeyProcess = null;
			if (global::Sekai.Mysekai.Site.SiteManager.Instance.CurrentSiteCategory != MysekaiSiteCategory.housing_home)
			{
				if (global::Sekai.Mysekai.Site.SiteManager.Instance.CurrentSiteCategory == MysekaiSiteCategory.housing_room)
				{
					global::Sekai.Mysekai.ScreenLayerMysekaiMyRoom layerComponent = ScreenManager.Instance.GetLayerComponent<global::Sekai.Mysekai.ScreenLayerMysekaiMyRoom>(MenuScreenType.MysekaiMyRoom);
					if (layerComponent != null)
					{
						layerComponent.RegisterBackKeyProcess();
					}
				}
			}
			else
			{
				ScreenLayerMysekaiHome layerComponent2 = ScreenManager.Instance.GetLayerComponent<ScreenLayerMysekaiHome>(MenuScreenType.MysekaiHome);
				if (layerComponent2 != null)
				{
					layerComponent2.RegisterBackKeyProcess();
				}
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask OnClickBackButton()
		{
			if (IsEnableClickBackKey() && await ShowCloseBirthdayConfirmDialog())
			{
				global::Sekai.Mysekai.MysekaiBirthdayPartyContext context = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.GameStateManager>.Instance.GetContext<global::Sekai.Mysekai.MysekaiBirthdayPartyContext>();
				if (context != null)
				{
					context.SetAfterClosedStateType();
					_birthdayEndFlag = true;
					await UpdateUI();
				}
			}
		}

		private bool IsEnableClickBackKey()
		{
			return (uint)global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.GameStateManager>.Instance.CurrentType < 2u;
		}

		private void OnBackKeyForBirthday()
		{
			OnClickBackButton().Forget();
		}

		private async global::Cysharp.Threading.Tasks.UniTask<bool> ShowCloseBirthdayConfirmDialog()
		{
			bool isOk = false;
			bool dialogSelectFlag = false;
			ScreenManager.Instance.Show2ButtonDialog<Common2ButtonDialog>(DialogType.Common2ButtonDialog, "WORD_MYSEKAI_BIRTHDAY_PARTY_CLOSE_CONFIRM", "WORD_OK", "WORD_CANCEL", () =>
			{
				isOk = true;
				dialogSelectFlag = true;
			}, () =>
			{
				dialogSelectFlag = true;
			}, DisplayLayerType.Layer_Dialog, DialogSize.Small);
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => dialogSelectFlag, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, _cancellationTokenSource.Token);
			return isOk;
		}

		private void OnCancel()
		{
		}

		private void ShowCharacterTalkIcon()
		{
			ScreenLayerMysekaiHome layerComponent = ScreenManager.Instance.GetLayerComponent<ScreenLayerMysekaiHome>(MenuScreenType.MysekaiHome);
			int num = ((layerComponent != null) ? (((layerComponent.GetCurrentActionButtonType().actionButtonType == global::Sekai.Mysekai.PlayerActionButtonType.Talk) ? 1 : 0) & 1) : 0);
			global::Sekai.Mysekai.ScreenLayerMysekaiMyRoom layerComponent2 = ScreenManager.Instance.GetLayerComponent<global::Sekai.Mysekai.ScreenLayerMysekaiMyRoom>(MenuScreenType.MysekaiMyRoom);
			if (layerComponent2 != null)
			{
				num = ((layerComponent2.GetCurrentActionButtonType().actionButtonType == global::Sekai.Mysekai.PlayerActionButtonType.Talk) ? 1 : 0) & 1;
			}
			global::Sekai.Mysekai.NPCAvatarPresenter nPCAvatarPresenter = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.FindNPC(_masterBirthdayParty.gameCharacterUnitId);
			if (nPCAvatarPresenter == null)
			{
				return;
			}
			nPCAvatarPresenter.SetEnableTalkIcon(enable: true);
			if (num != 0)
			{
				global::Sekai.Mysekai.ScreenLayerMysekaiHUD layerComponent3 = ScreenManager.Instance.GetLayerComponent<global::Sekai.Mysekai.ScreenLayerMysekaiHUD>(MenuScreenType.MysekaiHUD);
				if (layerComponent3 != null)
				{
					layerComponent3.InvisibleTalkIcon(nPCAvatarPresenter);
				}
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask WaitEndBirthdayPartyAsync()
		{
			if (!_cancellationTokenSource.IsCancellationRequested)
			{
				await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => _birthdayEndFlag, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, _cancellationTokenSource.Token);
			}
		}

		private void SetCharacterWaitTalkObjective(int seq)
		{
			global::Sekai.ApiData.MasterBirthdayPartyScenario masterBirthdayScenario = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterBirthdayScenario(_masterBirthdayParty.id, seq);
			if (masterBirthdayScenario == null)
			{
				return;
			}
			string lua = masterBirthdayScenario.lua;
			global::Sekai.Mysekai.NPCAvatarPresenter nPCAvatarPresenter = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.FindNPC(_masterBirthdayParty.gameCharacterUnitId);
			if (nPCAvatarPresenter != null)
			{
				if (!nPCAvatarPresenter.TryCancelCurrentObjective())
				{
					global::CP.LogUtility.LogError("誕生日会で会話待ちのキャンセルができませんでした");
				}
				nPCAvatarPresenter.SetBirthdayLua(lua);
				nPCAvatarPresenter.ForceUpdateBirthdayWaitTalk();
			}
			else
			{
				global::CP.LogUtility.LogError("誕生日のカットシーンを再生しようとしましたが、キャラクターが見つかりませんでした。");
			}
		}

		private void PutCharacterBesideFixture()
		{
			global::UnityEngine.Vector3 globalPosition = _targetFixture.GlobalPosition;
			int gameCharacterUnitId = _masterBirthdayParty.gameCharacterUnitId;
			float sine = default;
			float cosine = default;
			global::ReSekai.Decompiler.NativeImports.sincosf((GetFixtureAngle() + ((gameCharacterUnitId != 31) ? 30f : 49f)) / 180f * (float)3.141592653589793, ref sine, ref cosine);
			global::Sekai.Mysekai.NPCAvatarPresenter nPCAvatarPresenter = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.FindNPC(_masterBirthdayParty.gameCharacterUnitId);
			if (nPCAvatarPresenter != null)
			{
				nPCAvatarPresenter.ForceSetPosition(new global::UnityEngine.Vector3
				{
					x = globalPosition.x + ((gameCharacterUnitId != 31) ? 0.75f : 0.94f) * cosine,
					y = globalPosition.y + 0f,
					z = globalPosition.z - ((gameCharacterUnitId != 31) ? 0.75f : 0.94f) * sine
				});
				if (global::Sekai.Mysekai.Site.SiteManager.Instance.CurrentSiteType != nPCAvatarPresenter.CurrentSiteType)
				{
					nPCAvatarPresenter.UpdateCurrentSiteType(global::Sekai.Mysekai.Site.SiteManager.Instance.CurrentSiteType);
				}
				global::UnityEngine.Vector3 forward = _targetFixture.ViewObject.transform.forward;
				nPCAvatarPresenter.SetLocalRotation(global::UnityEngine.Quaternion.LookRotation(new global::UnityEngine.Vector3
				{
					x = -forward.x,
					y = -forward.y,
					z = -forward.z
				}));
			}
			else
			{
				global::CP.LogUtility.LogError("誕生日のカットシーンを再生しようとしましたが、キャラクターが見つかりませんでした。");
			}
		}

		private float GetFixtureAngle()
		{
			global::Sekai.Mysekai.Direction fixtureDirection = _targetFixture.FixtureDirection;
			if (fixtureDirection < (global::Sekai.Mysekai.Direction)4)
			{
				return (fixtureDirection == global::Sekai.Mysekai.Direction.Front) ? 0f : ((fixtureDirection == global::Sekai.Mysekai.Direction.Left) ? 90f : ((fixtureDirection != global::Sekai.Mysekai.Direction.Back) ? 270f : 180f));
			}
			throw new global::System.ArgumentOutOfRangeException();
		}

		private async global::Cysharp.Threading.Tasks.UniTask PlayCutSceneAsync(global::System.Func<global::Cysharp.Threading.Tasks.UniTask> onStartFadeInCallBack, global::System.Func<global::Cysharp.Threading.Tasks.UniTask> onEndFadeOutCallback)
		{
			global::Sekai.ApiData.MasterMysekaiCutScene masterMysekaiBirthdayCutSceneByExternalId = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiBirthdayCutSceneByExternalId(_masterBirthdayParty.id);
			await global::Sekai.Mysekai.CutSceneExecutor.PlayAsync(new int[1] { _masterBirthdayParty.gameCharacterUnitId }, cutSceneId: masterMysekaiBirthdayCutSceneByExternalId.id, startTransform: _targetFixture.ViewObject.transform, useAlreadyExistCharacter: true, camera: global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.FieldCamera.ViewCamera, hidePlayer: false, showUI: true, onStartFadeInCallBack: onStartFadeInCallBack, onEndFadeOutCallback: onEndFadeOutCallback, onSkip: null, restoreBGM: false);
		}

		private async global::Cysharp.Threading.Tasks.UniTask OnStartFadeInCallBack()
		{
			await DownloadVoiceAsync();
			DestroyCharacters();
			CreateBirthdayCharacter();
		}

		private async global::Cysharp.Threading.Tasks.UniTask DownloadVoiceAsync()
		{
			global::Cysharp.Threading.Tasks.UniTask<global::Sekai.AssetBundleLoader> uniTask = AssetBundleUtility.LoadOrDownloadAsync($"mysekai/talk/birthday/voice/{(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiBirthdayCutSceneByExternalId(_masterBirthdayParty.id).timelineAssetbundleName)}", _cancellationTokenSource.Token);
			await global::Cysharp.Threading.Tasks.UniTask.WhenAll<AssetBundleLoader>(uniTask);
		}

		private global::Cysharp.Threading.Tasks.UniTask OnEndFadeOutCallback()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.FindNPC(_masterBirthdayParty.gameCharacterUnitId).Show();
			PutCharacterBesideFixture();
			ScreenLayerMysekaiHome layerComponent = ScreenManager.Instance.GetLayerComponent<ScreenLayerMysekaiHome>(MenuScreenType.MysekaiHome);
			if (layerComponent != null)
			{
				layerComponent.HideUI();
			}
			global::Sekai.Mysekai.ScreenLayerMysekaiMyRoom layerComponent2 = ScreenManager.Instance.GetLayerComponent<global::Sekai.Mysekai.ScreenLayerMysekaiMyRoom>(MenuScreenType.MysekaiMyRoom);
			if (layerComponent2 != null)
			{
				layerComponent2.HideUI();
			}
			PutAndLookPlayerBesideFixture();
			return global::Cysharp.Threading.Tasks.UniTask.CompletedTask;
		}

		private void PutAndLookPlayerBesideFixture()
		{
			global::UnityEngine.Vector3 globalPosition = _targetFixture.GlobalPosition;
			float sine = default;
			float cosine = default;
			global::ReSekai.Decompiler.NativeImports.sincosf(GetFixtureAngle() / 180f * (float)3.141592653589793, ref sine, ref cosine);
			global::Sekai.Mysekai.PlayerAvatarPresenter player = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player;
			player.PlayerAvatarView.ForceSetPosition(new global::UnityEngine.Vector3
			{
				x = globalPosition.x - sine * 0.5f,
				y = globalPosition.y + 0f,
				z = globalPosition.z - cosine * 0.5f
			});
			player.LookAt(_targetFixture.GlobalPosition);
		}

		private async global::Cysharp.Threading.Tasks.UniTask FadeInAsync(float fadeTime)
		{
			bool fadeInFlag = false;
			ScreenManager.Instance.FadeIn(duration: fadeTime, onFinish: () =>
			{
				fadeInFlag = true;
			}, color: new global::UnityEngine.Color
			{
				a = 1f
			}, delay: 0f);
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => fadeInFlag, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, _cancellationTokenSource.Token);
		}

		private async global::Cysharp.Threading.Tasks.UniTask FadeOutAsync(float fadeTime)
		{
			bool fadeOutFlag = false;
			ScreenManager.Instance.FadeOut(default, 0f, fadeTime, () =>
			{
				fadeOutFlag = true;
			});
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => fadeOutFlag, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, _cancellationTokenSource.Token);
		}

		private void Initialize(int masterBirthdayPartyId, global::Sekai.Mysekai.FixtureController targetFixture)
		{
			_masterBirthdayParty = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterBirthdayParty(masterBirthdayPartyId);
			object arg;
			string format;
			if (_masterBirthdayParty != null)
			{
				MasterGameCharacterUnit masterGameCharacterUnit = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterGameCharacterUnit(_masterBirthdayParty.gameCharacterUnitId);
				if (masterGameCharacterUnit != null)
				{
					_masterGameCharacter = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterGameCharacter(masterGameCharacterUnit.gameCharacterId);
					if (_masterGameCharacter != null)
					{
						_cancellationTokenSource = new global::System.Threading.CancellationTokenSource();
						_targetFixture = targetFixture;
						return;
					}
					arg = masterGameCharacterUnit.gameCharacterId;
					format = "誕生日のカットシーンを再生しようとしましたが、MasterGameCharacterにマスターデータに存在しませんでした。gameCharacterId: {0}";
				}
				else
				{
					arg = _masterBirthdayParty.gameCharacterUnitId;
					format = "誕生日のカットシーンを再生しようとしましたが、MasterGameCharacterUnitにマスターデータに存在しませんでした。gameCharacterUnitId: {0}";
				}
			}
			else
			{
				arg = masterBirthdayPartyId;
				format = "誕生日のカットシーンを再生しようとしましたが、MasterBirthdayPartyにマスターデータに存在しませんでした。masterBirthdayParthId: {0}";
			}
			global::CP.LogUtility.LogError(string.Format(format, arg));
		}

		private void OnErrorDisconnected()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.OpenErrorDialog();
		}

		public void Dispose()
		{
		}
	}
}
