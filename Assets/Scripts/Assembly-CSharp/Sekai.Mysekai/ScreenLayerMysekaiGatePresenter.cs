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

namespace Sekai.Mysekai
{
	public sealed class ScreenLayerMysekaiGatePresenter
	{
		[StructLayout((LayoutKind)3)]
		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private struct _003CExecuteChangeGateSkinProcessAsync_003Ed__43 : global::System.Runtime.CompilerServices.IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public global::Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public MysekaiGateSkinModel mysekaiGateSkinModel;

			internal global::System.Threading.CancellationTokenSource _003Ccts_003E5__2;

			internal global::Cysharp.Threading.Tasks.UniTask.Awaiter _003C_003Eu__1;

			public void MoveNext()
			{
				bool flag6 = default;
				try
				{
					int num = _003C_003E1__state;
					MysekaiGateSkinModel mysekaiGateSkinModel = default;
					int num2;
					global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter2 = default;
					bool flag = default;
					global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter3 = default;
					bool flag2 = default;
					if ((uint)num >= 2u)
					{
						_003Ccts_003E5__2 = new global::System.Threading.CancellationTokenSource();
						mysekaiGateSkinModel = this.mysekaiGateSkinModel;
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
							num2 = 1;
						}
						else
						{
							awaiter3 = awaiter;
							flag2 = true;
							num2 = 2;
						}
					}
					bool flag3 = default;
					global::System.Exception ex2 = default;
					bool flag4 = default;
					int num3;
					global::System.Exception ex3 = default;
					bool flag5 = default;
					try
					{
						switch (num2)
						{
						default:
						{
							flag3 = (uint)num >> 31 != 0;
							global::Cysharp.Threading.Tasks.UniTask task = MysekaiGateUtility.ExecutePutUserMysekaiGateSkinChangeApi(mysekaiGateSkinModel);
							flag3 = (uint)num >> 31 != 0;
							if (task.Status != global::Cysharp.Threading.Tasks.UniTaskStatus.Pending)
							{
								global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter4 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task);
								flag2 = (uint)num >> 31 != 0;
								awaiter3 = awaiter4;
								goto case 2;
							}
							_003C_003E1__state = 0;
							_003C_003Eu__1 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task);
							flag3 = false;
							global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter5 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task);
							flag3 = false;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter5, ref this);
							return;
						}
						case 2:
						{
							flag3 = flag2;
							awaiter3.GetResult();
							flag3 = flag2;
							MysekaiGateUtility.FadeOutLayer();
							global::System.Threading.CancellationTokenSource cancellationTokenSource = _003Ccts_003E5__2;
							flag3 = flag2;
							flag3 = flag2;
							global::System.Threading.CancellationToken token = cancellationTokenSource.Token;
							flag3 = flag2;
							global::Cysharp.Threading.Tasks.UniTask task2 = MysekaiGateUtility.ChangeGateAction(token);
							flag3 = flag2;
							flag3 = flag2;
							if (task2.Status != global::Cysharp.Threading.Tasks.UniTaskStatus.Pending)
							{
								global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter6 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task2);
								flag = flag2;
								awaiter2 = awaiter6;
								break;
							}
							_003C_003E1__state = 1;
							_003C_003Eu__1 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task2);
							flag3 = false;
							global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter7 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task2);
							flag3 = false;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter7, ref this);
							return;
						}
						case 1:
							break;
						}
						flag3 = flag;
						awaiter2.GetResult();
					}
					catch (global::System.Exception ex)
					{
						if (!flag3)
						{
							ex2 = ex;
							flag4 = flag3;
							num3 = 0;
						}
						else
						{
							ex3 = ex;
							flag5 = flag3;
							num3 = 1;
						}
						goto IL_04a3;
					}
					if (flag)
					{
						ex3 = null;
						flag5 = flag;
						num3 = 1;
					}
					else
					{
						ex2 = null;
						flag4 = flag;
						num3 = 0;
					}
					IL_04a3:
					global::System.Exception ex5;
					try
					{
						switch (num3)
						{
						case 1:
						{
							global::System.Threading.CancellationTokenSource cancellationTokenSource2 = _003Ccts_003E5__2;
							flag6 = flag5;
							flag6 = flag5;
							cancellationTokenSource2.Dispose();
							flag6 = flag5;
							MysekaiGateUtility.FadeInLayer();
							ex2 = ex3;
							flag4 = flag5;
							break;
						}
						}
						if (ex2 != null)
						{
							flag6 = flag4;
							throw ex2;
						}
					}
					catch (global::System.Exception ex4)
					{
						ex5 = ex4;
						if (flag6)
						{
							((global::System.IDisposable)_003Ccts_003E5__2)?.Dispose();
							goto IL_060c;
						}
						goto IL_060c;
					}
					if (flag4)
					{
						ex5 = null;
						((global::System.IDisposable)_003Ccts_003E5__2)?.Dispose();
					}
					else
					{
						ex5 = null;
					}
					IL_060c:
					if (ex5 != null)
					{
						throw ex5;
					}
					_003Ccts_003E5__2 = null;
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

		private readonly MysekaiGateTabListController _tabListController;

		private readonly MysekaiGateListViewController _listViewController;

		private readonly MysekaiGateDetailInfoViewController _detailInfoViewController;

		private MysekaiGateViewType _currentViewType;

		private MysekaiGateModel _selectedGateModel;

		private MysekaiGateSkinModel _selectedGateSkinModel;

		private global::System.Action _onLevelUpGate;

		private global::System.Action<global::Sekai.Mysekai.MysekaiGateSkinModel> _onSkinReleased;

		private global::System.Threading.CancellationToken _ct;

		public ScreenLayerMysekaiGatePresenter(MysekaiGateTabListController tabListController, MysekaiGateListViewController listViewController, MysekaiGateDetailInfoViewController detailInfoViewController)
		{
			_tabListController = tabListController;
			_listViewController = listViewController;
			_detailInfoViewController = detailInfoViewController;
		}

		public void Setup(global::System.Threading.CancellationToken destroyCancellationToken, global::System.Action onLevelUpGate, global::System.Action<global::Sekai.Mysekai.MysekaiGateSkinModel> onSkinReleased)
		{
			_ct = destroyCancellationToken;
			SetupSelectedModel(MysekaiGateUtility.GetGateModelInSetting());
			_currentViewType = (_selectedGateModel.IsShuffleGate ? MysekaiGateViewType.Shuffle : MysekaiGateViewType.Unit);
			SetupView();
			SwitchView();
			_onLevelUpGate = onLevelUpGate;
			_onSkinReleased = onSkinReleased;
		}

		public void Refresh()
		{
			SetupView();
		}

		private void SetupView()
		{
			SetupTabList();
			SetupListView();
			SetupDetailInfoView();
		}

		private void SetupDefaultSelectedModel()
		{
			SetupSelectedModel(MysekaiGateUtility.GetGateModelInSetting());
		}

		private void SetupSelectedModel(MysekaiGateModel mysekaiGateModel)
		{
			_selectedGateModel = mysekaiGateModel;
			_selectedGateSkinModel = mysekaiGateModel.MysekaiGateSkinModel;
		}

		private void SetupTabList()
		{
			_tabListController.Setup(_currentViewType, OnChangedViewType);
		}

		private void SwitchView()
		{
			_listViewController.SwitchListView(_currentViewType);
			_detailInfoViewController.SwitchDetailInfoView(_currentViewType);
		}

		private void SetupListView()
		{
			MysekaiGateViewType currentViewType = _currentViewType;
			switch (currentViewType)
			{
			case MysekaiGateViewType.Unit:
				SetupUnitListView();
				break;
			default:
				throw new global::System.ArgumentOutOfRangeException("_currentViewType", currentViewType, null);
			case MysekaiGateViewType.Shuffle:
				SetupShuffleListView();
				break;
			}
		}

		private void SetupUnitListView()
		{
			MysekaiGateUnitListCell.ViewData[] unitListCellViewDataArray = ((!MysekaiTutorialManager.IsTutorial) ? MysekaiGateUtility.CreateUnitListCellViewDataArray(_selectedGateModel.MysekaiGateId, OnSelectedUnitListCell) : CreateTutorialUnitList());
			_listViewController.Setup(unitListCellViewDataArray);
		}

		private MysekaiGateUnitListCell.ViewData[] CreateTutorialUnitList()
		{
			MysekaiGateUnitListCell.ViewData[] array = MysekaiGateUtility.CreateUnitListCellViewDataArrayForTutorial(_selectedGateModel.MysekaiGateId, OnSelectedUnitListCell);
			int num = array.Length;
			if (num >= 1)
			{
				int num2 = 0;
				long num3 = 0L;
				while (true)
				{
					if (num == num2)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					MysekaiGateUnitListCell.ViewData viewData = array[(nint)num3];
					if (!viewData.IsSelected)
					{
						if (num == num2 + 1)
						{
							break;
						}
						num3 = (uint)(num2 + 1);
						num2++;
						continue;
					}
					_selectedGateModel = MysekaiGateUtility.CreateMysekaiGateModel(viewData.GateId);
					break;
				}
			}
			return array;
		}

		private void SetupShuffleListView()
		{
			MysekaiGateShuffleListCell.ViewData[] shuffleListCellViewDataArray = MysekaiGateUtility.CreateShuffleListCellViewDataArray(_selectedGateModel.MysekaiGateId, OnSelectedShuffleListCell);
			_listViewController.Setup(shuffleListCellViewDataArray);
		}

		private void SetupShuffleDetailInfoView()
		{
			MysekaiGateShuffleDetailInfoViewDataModel viewDataModel = MysekaiGateUtility.CreateMysekaiGateShuffleDetailInfoViewDataModel(_selectedGateModel, OnSetupGate, OnShowDetailGate);
			_detailInfoViewController.Setup(viewDataModel);
		}

		private void OnSelectedShuffleListCell(int mysekaiGateId)
		{
			_selectedGateModel = MysekaiGateUtility.CreateMysekaiGateModel(mysekaiGateId);
			SetupShuffleListView();
			SetupShuffleDetailInfoView();
		}

		private void SetupSkinListView()
		{
			MysekaiGateSkinListCell.ViewData[] skinListCellViewDataArray = MysekaiGateUtility.CreateSKinListCellViewDataArray(MysekaiGateUtility.GetGateModelInSetting(), _selectedGateSkinModel, OnSelectedSkinListCell);
			_listViewController.Setup(skinListCellViewDataArray);
		}

		private void SetupDetailInfoView()
		{
			MysekaiGateViewType currentViewType = _currentViewType;
			switch (currentViewType)
			{
			case MysekaiGateViewType.Unit:
				SetupUnitDetailInfoView();
				break;
			default:
				throw new global::System.ArgumentOutOfRangeException("_currentViewType", currentViewType, null);
			case MysekaiGateViewType.Shuffle:
				SetupShuffleDetailInfoView();
				break;
			}
		}

		private void SetupUnitDetailInfoView()
		{
			MysekaiGateUnitDetailInfoViewDataModel viewDataModel = MysekaiGateUtility.CreateMysekaiGateUnitDetailInfoViewDataModel(_selectedGateModel, OnLevelUpGate, OnSetupGate, OnShowDetailGate);
			_detailInfoViewController.Setup(viewDataModel);
		}

		private void SetupSkinDetailInfoView()
		{
			MysekaiGateSkinDetailInfoViewDataModel viewDataModel = MysekaiGateUtility.CreateMysekaiGateSkinDetailInfoViewDataModel(MysekaiGateUtility.GetGateModelInSetting(), _selectedGateSkinModel, OnReleaseGateSkin, OnChangeGateSkin);
			_detailInfoViewController.Setup(viewDataModel);
		}

		private void OnChangedViewType(MysekaiGateViewType viewType)
		{
			MysekaiGateDetailInfoViewController detailInfoViewController = _detailInfoViewController;
			_currentViewType = viewType;
			detailInfoViewController.Release();
			UpdateSelectedModelForViewType(viewType);
			SetupView();
			SwitchView();
		}

		private void UpdateSelectedModelForViewType(MysekaiGateViewType viewType)
		{
			switch (viewType)
			{
			case MysekaiGateViewType.Unit:
				SelectDefaultUnitGateModel();
				break;
			case MysekaiGateViewType.Shuffle:
				SelectDefaultShuffleGateModel();
				break;
			}
		}

		private void SelectDefaultUnitGateModel()
		{
			MysekaiGateModel mysekaiGateModel = MysekaiGateUtility.GetGateModelInSetting();
			if (mysekaiGateModel == null || mysekaiGateModel.IsShuffleGate)
			{
				global::Sekai.ApiData.MasterMysekaiGate masterMysekaiGate = (from x in global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiGates()
					orderby x.id
					select x).FirstOrDefault((global::Sekai.ApiData.MasterMysekaiGate x) => !MysekaiGateUtility.IsShuffleGate(x));
				mysekaiGateModel = ((masterMysekaiGate == null) ? MysekaiGateUtility.GetGateModelInSetting() : MysekaiGateUtility.CreateMysekaiGateModel(masterMysekaiGate.id));
			}
			SetupSelectedModel(mysekaiGateModel);
		}

		private void SelectDefaultShuffleGateModel()
		{
			global::Sekai.ApiData.MasterMysekaiGate masterMysekaiGate = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiGates().FirstOrDefault((global::Sekai.ApiData.MasterMysekaiGate x) => MysekaiGateUtility.IsShuffleGate(x));
			if (masterMysekaiGate != null)
			{
				_selectedGateModel = MysekaiGateUtility.CreateMysekaiGateModel(masterMysekaiGate.id);
			}
		}

		private void OnSelectedUnitListCell(int mysekaiGateId)
		{
			_selectedGateModel = MysekaiGateUtility.CreateMysekaiGateModel(mysekaiGateId);
			SetupUnitListView();
			SetupUnitDetailInfoView();
		}

		private void OnLevelUpGate(MysekaiGateModel mysekaiGateModel)
		{
			global::Sekai.ScreenManager.Instance.Show2ButtonDialog<MysekaiGateLevelUpConfirmDialog>(global::Sekai.DialogType.MysekaiGateLevelUpConfirmDialog, () =>
			{
				ExecuteLevelUpGateProcessAsync(mysekaiGateModel).Forget();
			}, null).Setup(mysekaiGateModel);
		}

		private void OnSetupGate(MysekaiGateModel mysekaiGateModel)
		{
			if (MysekaiTutorialManager.IsTutorial)
			{
				ShowChangeGateConfirmDialogTutorial(mysekaiGateModel);
			}
			else
			{
				ShowChangeGateConfirmDialog(mysekaiGateModel);
			}
		}

		private void ShowChangeGateConfirmDialogTutorial(MysekaiGateModel mysekaiGateModel)
		{
			global::Sekai.Common2ButtonDialog common2ButtonDialog = global::Sekai.ScreenManager.Instance.Show2ButtonDialog<global::Sekai.Common2ButtonDialog>(global::Sekai.DialogType.Common2ButtonDialog, null, "WORD_OK", "WORD_CANCEL", () =>
			{
				ExecuteChangeGateProcessAsync(mysekaiGateModel).Forget();
			}, null, global::Sekai.DisplayLayerType.Layer_Dialog, global::Sekai.DialogSize.Small);
			object[] array = new object[1];
			string gateName = mysekaiGateModel.GateName;
			if (gateName != null)
			{
				array[0] = gateName;
				common2ButtonDialog.SetMessageBodyText(global::Sekai.WordingManager.GetFormat("FORMAT_MSG_CONFIRM_GATE_CHANGE_TUTORIAL", array));
			}
			else
			{
				array[0] = gateName;
				common2ButtonDialog.SetMessageBodyText(global::Sekai.WordingManager.GetFormat("FORMAT_MSG_CONFIRM_GATE_CHANGE_TUTORIAL", array));
			}
		}

		private void ShowChangeGateConfirmDialog(MysekaiGateModel mysekaiGateModel)
		{
			object[] array;
			string key;
			if (mysekaiGateModel.IsShuffleGate)
			{
				array = new object[1];
				object obj = MysekaiGateUtility.GetGateChangeIntervalDay();
				if (obj != null)
				{
					if (!(obj is object))
					{
						throw new global::System.ArrayTypeMismatchException();
					}
					array[0] = obj;
					key = "MSG_CONFIRM_SHUFFLE_GATE_CHANGE";
				}
				else
				{
					array[0] = obj;
					key = "MSG_CONFIRM_SHUFFLE_GATE_CHANGE";
				}
			}
			else
			{
				array = new object[2];
				string gateName = mysekaiGateModel.GateName;
				if (gateName != null && !(gateName is object))
				{
					throw new global::System.ArrayTypeMismatchException();
				}
				array[0] = gateName;
				object obj3 = MysekaiGateUtility.GetGateChangeIntervalDay();
				if (obj3 != null)
				{
					if (!(obj3 is object))
					{
						throw new global::System.ArrayTypeMismatchException();
					}
					array[1] = obj3;
					key = "FORMAT_MSG_CONFIRM_GATE_CHANGE";
				}
				else
				{
					array[1] = obj3;
					key = "FORMAT_MSG_CONFIRM_GATE_CHANGE";
				}
			}
			string format = global::Sekai.WordingManager.GetFormat(key, array);
			global::Sekai.ScreenManager.Instance.Show2ButtonDialog<global::Sekai.Common2ButtonDialog>(global::Sekai.DialogType.Common2ButtonMediumDialog, null, "WORD_OK", "WORD_CANCEL", () =>
			{
				ExecuteChangeGateProcessAsync(mysekaiGateModel).Forget();
			}, null, global::Sekai.DisplayLayerType.Layer_Dialog, global::Sekai.DialogSize.Medium).SetMessageBodyText(format);
		}

		private async global::Cysharp.Threading.Tasks.UniTask ExecuteLevelUpGateProcessAsync(MysekaiGateModel mysekaiGateModel)
		{
			if (await MysekaiGateUtility.ExecutePostUserMysekaiGateLevelUpApi(mysekaiGateModel))
			{
				UpdateSelectedModel();
				_onLevelUpGate?.Invoke();
			}
		}

		public async global::Cysharp.Threading.Tasks.UniTask PlayLevelUpEffectAsync(global::System.Threading.CancellationToken cancellationToken = default(global::System.Threading.CancellationToken))
		{
			await _detailInfoViewController.PlayLevelUpEffectAsync(cancellationToken);
		}

		private async global::Cysharp.Threading.Tasks.UniTask ExecuteChangeGateProcessAsync(MysekaiGateModel mysekaiGateModel)
		{
			(bool, global::Sekai.ApiData.UserMysekaiGateCharacterVisitResponse) tuple = await MysekaiGateUtility.ExecutePostUserMysekaiGateChangeApi(mysekaiGateModel, _ct);
			if (!tuple.Item1)
			{
				return;
			}
			global::Sekai.ApiData.UserMysekaiGateCharacterVisitResponse item = tuple.Item2;
			global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiGateCharacter> list;
			if (item != null)
			{
				list = item.userMysekaiGateCharacters;
				if (list != null)
				{
					goto IL_01b4;
				}
			}
			list = new global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiGateCharacter>();
			IL_01b4:
			global::Sekai.MysekaiBootData bootData = SceneMysekai.BootData;
			if (bootData != null)
			{
				bootData.UserMysekaiGateCharacters = list;
			}
			global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiCharacterTalkWithReadHistory> list2;
			if (item != null)
			{
				list2 = item.mysekaiCharacterTalkWithReadHistories;
				if (list2 != null)
				{
					goto IL_0237;
				}
			}
			list2 = new global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiCharacterTalkWithReadHistory>();
			IL_0237:
			await MysekaiGateUtility.ExecuteChangeGateProcessAsync(list2, list, _ct);
		}

		private void OnShowDetailGate(MysekaiGateModel mysekaiGateModel)
		{
			try
			{
				MysekaiGateDetailDialogViewDataModel viewDataModel = MysekaiGateUtility.CreateMysekaiGateDetailDialogViewDataModel(mysekaiGateModel);
				global::Sekai.ScreenManager.Instance.Show1ButtonDialog<MysekaiGateDetailDialog>(global::Sekai.DialogType.MysekaiGateDetailDialog, null).Setup(viewDataModel);
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
		}

		private void OnSelectedSkinListCell(MysekaiGateSkinModel mysekaiGateSkinModel)
		{
			_selectedGateSkinModel = mysekaiGateSkinModel;
			SetupSkinListView();
			SetupSkinDetailInfoView();
		}

		private void OnReleaseGateSkin(MysekaiGateSkinModel mysekaiGateSkinModel)
		{
			global::Sekai.Common2ButtonDialog common2ButtonDialog = global::Sekai.ScreenManager.Instance.Show2ButtonDialog<global::Sekai.Common2ButtonDialog>(global::Sekai.DialogType.Common2ButtonDialog, string.Empty, "WORD_OK", "WORD_CANCEL", () =>
			{
				ExecuteCreateGateSkinProcessAsync(mysekaiGateSkinModel).Forget();
			}, null, global::Sekai.DisplayLayerType.Layer_Dialog, global::Sekai.DialogSize.Small);
			object[] array = new object[1];
			string gateSkinName = mysekaiGateSkinModel.GateSkinName;
			if (gateSkinName != null)
			{
				array[0] = gateSkinName;
				common2ButtonDialog.SetWordingText("MSG_MYSEKAI_GATE_SKIN_RELEASE_CONFIRM", array);
			}
			else
			{
				array[0] = gateSkinName;
				common2ButtonDialog.SetWordingText("MSG_MYSEKAI_GATE_SKIN_RELEASE_CONFIRM", array);
			}
		}

		private void OnChangeGateSkin(MysekaiGateSkinModel mysekaiGateSkinModel)
		{
			ExecuteChangeGateSkinProcessAsync(mysekaiGateSkinModel).Forget();
		}

		[global::System.Runtime.CompilerServices.AsyncStateMachineAttribute(typeof(_003CExecuteChangeGateSkinProcessAsync_003Ed__43))]
		private global::Cysharp.Threading.Tasks.UniTask ExecuteChangeGateSkinProcessAsync(MysekaiGateSkinModel mysekaiGateSkinModel)
		{
			_003CExecuteChangeGateSkinProcessAsync_003Ed__43 obj = new _003CExecuteChangeGateSkinProcessAsync_003Ed__43
			{
				_003C_003E1__state = -1,
				mysekaiGateSkinModel = mysekaiGateSkinModel
			};
			obj.MoveNext();
			return ((global::Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder)obj._003C_003Et__builder).Task;
		}

		private async global::Cysharp.Threading.Tasks.UniTask ExecuteCreateGateSkinProcessAsync(MysekaiGateSkinModel mysekaiGateSkinModel)
		{
			await MysekaiGateUtility.ExecutePostUserMysekaiGateSkinCreateApi(mysekaiGateSkinModel);
			UpdateSelectedModel();
			_onSkinReleased?.Invoke(mysekaiGateSkinModel);
		}

		public async global::Cysharp.Threading.Tasks.UniTask PlaySkinReleaseEffectAsync(int mysekaiGateSkinId, global::System.Threading.CancellationToken cancellationToken = default(global::System.Threading.CancellationToken))
		{
			await _listViewController.PlaySkinReleaseEffectAsync(mysekaiGateSkinId, cancellationToken);
		}

		private void UpdateSelectedModel()
		{
			_selectedGateModel?.SetupUserData();
			_selectedGateSkinModel?.SetupUserData();
		}

		public void Release()
		{
			_detailInfoViewController.Release();
			_selectedGateModel = null;
			_selectedGateSkinModel = null;
		}

		private void ReleaseDetailInfoViewController()
		{
			_detailInfoViewController.Release();
		}
	}
}
