using System;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.Extensions;
using Sekai.Mysekai.ActionButton;
using Sekai.Mysekai.Multi;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class ScreenLayerMysekaiHarvest : global::Sekai.ScreenLayer
	{
		[global::UnityEngine.SerializeField]
		private MysekaiMenuUIContent _menuUIContent;

		[global::UnityEngine.SerializeField]
		private SelectedToolView _selectedToolView;

		[global::UnityEngine.SerializeField]
		private ToolSelectorViewController _toolSelectorViewController;

		[global::UnityEngine.SerializeField]
		private HarvestActionButton _harvestActionButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsBalloon _toolNotHaveBalloon;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _harvestActionCannotButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.Mysekai.ActionButton.MysekaiDashActionButton _dashButton;

		[global::UnityEngine.SerializeField]
		private BulkHarvestActionButton _bulkHarvestActionButton;

		private bool _isCoolDown;

		public SelectedToolView SelectedToolView => _selectedToolView;

		public ToolSelectorViewController ToolSelectorViewController => _toolSelectorViewController;

		public HarvestActionButton HarvestActionButton => _harvestActionButton;

		public global::Sekai.UIPartsBalloon ToolNotHaveBalloon => _toolNotHaveBalloon;

		public global::Sekai.UI.CustomButton HarvestActionCannotButton => _harvestActionCannotButton;

		public global::System.Action onClickHarvestActionButton { get; set; }

		public global::System.Action onBulkHarvestLongPressStart { get; set; }

		public global::System.Action onBulkHarvestLongPressComplete { get; set; }

		public global::System.Action onBulkHarvestLongPressCancel { get; set; }

		public global::System.Action onClickBulkHarvestActionCannotButton { get; set; }

		public bool IsBulkHarvestLongPressing => _bulkHarvestActionButton.IsPressing;

		public float BulkHarvestLongPressProgress => _bulkHarvestActionButton.PressProgress;

		public global::System.Action onClickHarvestActionCannotButton { get; set; }

		public global::System.Action OnScreenStartAction { get; set; }

		public bool IsCoolDown => _isCoolDown;

		public void SetBulkHarvestActionButtonExecutable(bool isExecutable)
		{
			_bulkHarvestActionButton.SetExecutable(isExecutable);
		}

		public global::Cysharp.Threading.Tasks.UniTask ShowBulkHarvestCannotBalloonAsync(string message)
		{
			return _bulkHarvestActionButton.ShowCannotBalloonAsync(message);
		}

		public void CancelBulkHarvestLongPress()
		{
			_bulkHarvestActionButton.CancelPress();
		}

		protected override void OnBoot(global::Sekai.ScreenLayer.BootArgBase bootArg)
		{
			if (global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.Exsits)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room.SendPlayerStatusIconType(global::Sekai.Mysekai.Multi.PlayerPropertyConst.PlayerStatusIconType.None);
			}
			ScreenBootDone();
		}

		protected override void OnInitComponent()
		{
			Setup();
			if (MysekaiTutorialManager.IsTutorial)
			{
				bool flag = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.TryExecuteProcess(2, 3);
			}
			global::Sekai.ScreenManager instance = global::Sekai.ScreenManager.Instance;
			global::System.Delegate obj = global::System.Delegate.Combine(instance.OnExecuteMysekaiBackKeyProcess, new global::System.Action(MysekaiUtility.OnBackKey));
			if (obj is not null && !(obj is global::System.Action))
			{
				throw new global::System.InvalidCastException();
			}
			instance.OnExecuteMysekaiBackKeyProcess = obj as global::System.Action;
		}

		private void Setup()
		{
			SetupCommonUIContent();
			_dashButton.Setup(null, null);
			_dashButton.ShowWithAnimation();
			MysekaiUtility.ShowMysekaiMultiplayUI();
		}

		private void SetupCommonUIContent()
		{
			MysekaiMenuUIContent.ContentData contentData = new MysekaiMenuUIContent.ContentData(null, showsSiteMapButton: true);
			_menuUIContent.Setup(contentData);
		}

		protected override void OnScreenStart()
		{
			_harvestActionButton.HarvestButtonInteraction.OnPressButton = OnClickHarvestActionButton;
			_harvestActionCannotButton.RemoveAllAndAddListener(OnClickHarvestActionCannotButton);
			_bulkHarvestActionButton.Setup();
			_bulkHarvestActionButton.RegisterActions(OnBulkHarvestLongPressStart, OnBulkHarvestLongPressComplete, OnBulkHarvestLongPressCancel, OnClickBulkHarvestActionCannotButton);
			CheckAndNotifyMaxBreakPoint();
			_selectedToolView.Setup();
			_toolSelectorViewController.SetUp();
			HideHarvestUI();
			OnScreenStartAction?.Invoke();
		}

		private void OnClickHarvestActionButton()
		{
			if (!_bulkHarvestActionButton.IsPressing)
			{
				onClickHarvestActionButton?.Invoke();
			}
		}

		private void OnClickHarvestActionCannotButton()
		{
			onClickHarvestActionCannotButton?.Invoke();
		}

		private void OnBulkHarvestLongPressStart()
		{
			if (_harvestActionButton.IsLongTap)
			{
				_bulkHarvestActionButton.CancelPress();
			}
			else
			{
				onBulkHarvestLongPressStart?.Invoke();
			}
		}

		private void OnBulkHarvestLongPressComplete()
		{
			onBulkHarvestLongPressComplete?.Invoke();
		}

		private void OnBulkHarvestLongPressCancel()
		{
			onBulkHarvestLongPressCancel?.Invoke();
		}

		public void ShowBulkHarvestActionButton(bool isShow)
		{
			_bulkHarvestActionButton.SetAvailable(isShow);
		}

		public void SetToolSelectorOpen(bool isOpen)
		{
			_bulkHarvestActionButton.SetToolSelectorOpen(isOpen);
		}

		private void OnClickBulkHarvestActionCannotButton()
		{
			onClickBulkHarvestActionCannotButton?.Invoke();
		}

		public void EnableMysekaiHarvestButton(bool enable)
		{
			_menuUIContent.SetInteractableMenuButton(enable);
			_menuUIContent.SetInteractableMissionButton(enable);
			_menuUIContent.SetInteractableSiteMap(enable);
			_selectedToolView.SetInteractable(enable);
		}

		public async global::Cysharp.Threading.Tasks.UniTask ShowHarvestUI(ToolDataModel toolDataModel, int targetToolCount, global::Sekai.MysekaiSiteHarvestFixtureType materialType, global::System.Threading.CancellationToken ct)
		{
			UpdateToolView(toolDataModel, targetToolCount, materialType);
			await _harvestActionButton.UpdateToolIcon(materialType, ct);
			_harvestActionButton.SetActive(isActive: true);
		}

		private void UpdateToolView(ToolDataModel toolDataModel, int targetToolCount, global::Sekai.MysekaiSiteHarvestFixtureType materialType)
		{
			_toolSelectorViewController.gameObject.SetActive(value: false);
			_bulkHarvestActionButton.SetToolSelectorOpen(isOpen: false);
			bool flag = HarvestUtility.IsToolRequiredForHarvest(materialType);
			if (toolDataModel != null)
			{
				if (!flag)
				{
					_selectedToolView.Hide();
					return;
				}
				if (toolDataModel.ToolQuantity <= 0)
				{
					_selectedToolView.Hide();
					return;
				}
				_selectedToolView.UpdateContent(toolDataModel);
				_selectedToolView.Show();
				SelectedToolView selectedToolView = _selectedToolView;
				if (targetToolCount < 2)
				{
					selectedToolView.HideArrowImage();
				}
				else
				{
					selectedToolView.ShowArrowImage();
				}
			}
			else
			{
				_selectedToolView.Hide();
			}
		}

		public void HideHarvestUI()
		{
			_toolSelectorViewController.gameObject.SetActive(value: false);
			_bulkHarvestActionButton.SetToolSelectorOpen(isOpen: false);
			_selectedToolView.Hide();
			_harvestActionButton.SetActive(isActive: false);
		}

		public async global::Cysharp.Threading.Tasks.UniTask ClickHarvestButton(ToolDataModel selectToolData, global::Sekai.MysekaiSiteHarvestFixtureType fixtureType, StaminaData staminaData, HarvestToolState harvestToolState = HarvestToolState.None)
		{
			float harvestActionTime = HarvestUtility.GetHarvestActionTime(selectToolData, fixtureType, harvestToolState);
			float num = ((staminaData.enhance > 0 || staminaData.boost >= 1) ? global::Sekai.ClientConfig.Mysekai.BoostStaminaAnimationSpeed : 1f);
			_isCoolDown = true;
			await global::Cysharp.Threading.Tasks.UniTask.Delay(global::System.TimeSpan.FromSeconds(harvestActionTime / num));
			_isCoolDown = false;
		}

		private void ShowDashButton()
		{
			_dashButton.ShowWithAnimation();
		}

		private void HideDashButton()
		{
			_dashButton.HideWithAnimation();
		}

		private void Dispose()
		{
			_toolSelectorViewController.Dispose();
			_selectedToolView.Dispose();
			_bulkHarvestActionButton.Dispose();
		}

		protected override void OnFinishStartAnimation()
		{
		}

		public override void OnWillExit()
		{
			global::Sekai.ScreenManager instance = global::Sekai.ScreenManager.Instance;
			global::System.Delegate obj = global::System.Delegate.Remove(instance.OnExecuteMysekaiBackKeyProcess, new global::System.Action(MysekaiUtility.OnBackKey));
			if (obj is not null && !(obj is global::System.Action))
			{
				throw new global::System.InvalidCastException();
			}
			instance.OnExecuteMysekaiBackKeyProcess = obj as global::System.Action;
			ScreenWillExitDone();
		}

		protected override void OnExitStart()
		{
		}

		protected override void OnExited()
		{
		}

		protected override void OnExitScene()
		{
			Dispose();
		}

		private void OnDestroy()
		{
			Dispose();
		}

		private void CheckAndNotifyMaxBreakPoint()
		{
			if (HarvestUserDataManager.Instance.HasVisitedHarvestSiteInCurrentSession)
			{
				return;
			}
			HarvestUserDataManager.Instance.HasVisitedHarvestSiteInCurrentSession = true;
			if (MysekaiTutorialManager.IsTutorial || !global::Sekai.EventBreakTimeUtility.IsEventBreakPointOverMaxValueWithTimeDecrease())
			{
				return;
			}
			ScreenLayerMysekaiNotice screenLayerMysekaiNotice = UnityEngine.Object.FindObjectOfType<ScreenLayerMysekaiNotice>();
			if (screenLayerMysekaiNotice != null)
			{
				screenLayerMysekaiNotice.NoticeEventBreakTimeMaxPoint();
			}
		}
	}
}
