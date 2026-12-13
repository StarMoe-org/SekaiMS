using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.Extensions;
using Sekai.Mysekai.Event;
using Sekai.Mysekai.Multi;

using Sekai.Mysekai.Site;
using UnityEngine;

namespace Sekai.Mysekai.ActionButton
{
	public class MysekaiActionButtonsPresenter
	{
		private const float ACTION_BUTTON_INPUT_INTERVAL = 0.3f;

		private SelectFixtureHeadUpDisplayPresenter _selectFixtureHeadUpDisplayPresenter;

		private readonly MysekaiActionButtonsView _actionButtonsView;

		private readonly MysekaiActionButtonsModel _model;

		private global::Sekai.SubWindowDialog _fixtureActionWarning;

		private global::Sekai.Mysekai.PlayerActionButtonType _prevActionButtonType;

		private float _prevActionButtonInputTime;

		private (global::Sekai.Mysekai.PlayerActionButtonType actionButtonType, global::Sekai.Mysekai.MysekaiUniqueID uid) FirstShowButtonStack
		{
			get
			{
				(global::Sekai.Mysekai.PlayerActionButtonType, global::Sekai.Mysekai.MysekaiUniqueID) tuple;
				if (_model.OnShowButtonStack.IsNullOrEmpty())
				{
					tuple = default;
					tuple = (global::Sekai.Mysekai.PlayerActionButtonType.None, null);
				}
				else
				{
					tuple = _model.OnShowButtonStack[0];
				}
				return tuple;
			}
		}

		public global::System.Collections.Generic.IReadOnlyList<(global::Sekai.Mysekai.PlayerActionButtonType actionButtonType, global::Sekai.Mysekai.MysekaiUniqueID uid)> OnShowButtonStack => _model.OnShowButtonStack;

		public MysekaiActionButtonsPresenter(MysekaiActionButtonsView actionButtonsView, global::Sekai.Mysekai.SelectFixtureHeadUpDisplayView viewSelectFixtureHeadUpDisplayView)
		{
			_actionButtonsView = actionButtonsView;
			_model = new MysekaiActionButtonsModel();
			_selectFixtureHeadUpDisplayPresenter = new SelectFixtureHeadUpDisplayPresenter(viewSelectFixtureHeadUpDisplayView);
		}

		public void Update()
		{
			_selectFixtureHeadUpDisplayPresenter.Update();
		}

		public void Setup()
		{
			SetupButtons();
			_actionButtonsView.HideAllButtons();
			_selectFixtureHeadUpDisplayPresenter.SetupSelectFixtureHeadUpDisplay();
			_model.OnResetFollowTarget = _selectFixtureHeadUpDisplayPresenter.ResetFollowTarget;
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Register(global::Sekai.Mysekai.MysekaiEventType.UpdateTalkActionButtonState, OnReceiveUpdateTalkButtonState);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Register(global::Sekai.Mysekai.MysekaiEventType.HideActionHeadUpDisplay, OnReceiveHideActionHeadUpDisplay);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Register(global::Sekai.Mysekai.MysekaiEventType.TweetUI, OnReceiveTweetUI);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Register(global::Sekai.Mysekai.MysekaiEventType.ActionButtonRefresh, OnReceiveActionButtonRefresh);
		}

		private void OnReceiveHideActionHeadUpDisplay(global::Sekai.Mysekai.MysekaiEventDataBase obj)
		{
			if (obj.EventType == global::Sekai.Mysekai.MysekaiEventType.HideActionHeadUpDisplay)
			{
				ResetFollowTargetHeadUpDisplay();
			}
		}

		private void OnReceiveUpdateTalkButtonState(global::Sekai.Mysekai.MysekaiEventDataBase obj)
		{
			if (obj != null && obj is global::Sekai.Mysekai.Event.UpdateTalkActionButtonStateEventData)
			{
				global::Sekai.Mysekai.Event.UpdateTalkActionButtonStateEventData updateTalkActionButtonStateEventData = obj as global::Sekai.Mysekai.Event.UpdateTalkActionButtonStateEventData;
				UpdateShowButtonStack(isSwitch: false);
			}
		}

		private void OnReceiveActionButtonRefresh(global::Sekai.Mysekai.MysekaiEventDataBase obj)
		{
			if (obj.EventType == global::Sekai.Mysekai.MysekaiEventType.ActionButtonRefresh && obj is global::Sekai.Mysekai.ActionButtonEventData)
			{
				global::Sekai.Mysekai.ActionButtonEventData actionButtonEventData = obj as global::Sekai.Mysekai.ActionButtonEventData;
				RemoveNotCollisionObject();
				UpdateShowButtonStack(isSwitch: false);
				_actionButtonsView.UpdateButtonsView((global::Sekai.Mysekai.PlayerActionButtonType[])actionButtonEventData.DisableActionButtonTypes);
			}
		}

		private void OnReceiveTweetUI(global::Sekai.Mysekai.MysekaiEventDataBase obj)
		{
			if (obj.EventType != global::Sekai.Mysekai.MysekaiEventType.TweetUI)
			{
				return;
			}
			if (!(obj is global::Sekai.Mysekai.TweetHUDEvent))
			{
				throw new global::System.InvalidCastException();
			}
			global::Sekai.Mysekai.TweetHUDEvent tweetHUDEvent = obj as global::Sekai.Mysekai.TweetHUDEvent;
			global::System.Collections.Generic.List<(global::Sekai.Mysekai.PlayerActionButtonType, global::Sekai.Mysekai.MysekaiUniqueID)> onShowButtonStack = _model.OnShowButtonStack;
			if (onShowButtonStack.Count == 0)
			{
				return;
			}
			(global::Sekai.Mysekai.PlayerActionButtonType actionButtonType, global::Sekai.Mysekai.MysekaiUniqueID uid) target = onShowButtonStack.First();
			if (target.actionButtonType != global::Sekai.Mysekai.PlayerActionButtonType.Talk)
			{
				return;
			}
			if (tweetHUDEvent.State)
			{
				SetTweetSelecting(target, tweetHUDEvent);
				return;
			}
			MysekaiActionButtonsModel model = _model;
			_selectFixtureHeadUpDisplayPresenter.ChangeSelectFixture(global::Sekai.Mysekai.PlayerActionButtonType.Talk, target.uid, model.PrevSelectingUID, isSwitch: false, () =>
			{
				GetAction(target.actionButtonType)?.Invoke();
			});
		}

		private void SetTweetSelecting((global::Sekai.Mysekai.PlayerActionButtonType actionButtonType, global::Sekai.Mysekai.MysekaiUniqueID uid) target, global::Sekai.Mysekai.TweetHUDEvent tweetEvent)
		{
			global::Sekai.Mysekai.NPCAvatarPresenter nPCAvatarPresenter = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.FindNPC(target.uid);
			if (nPCAvatarPresenter.TalkData == null || nPCAvatarPresenter.TalkData.NPCAvatarCharacters.Any((global::Sekai.Mysekai.NPCAvatarPresenter npc) =>
			{
				global::Sekai.Mysekai.TweetHUDEvent tweetHUDEvent = tweetEvent;
				return npc.CharacterUnitId != tweetHUDEvent.CharacterUnitId;
			}) || !nPCAvatarPresenter.IsTweeting)
			{
				return;
			}
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(global::Sekai.Mysekai.MysekaiEventType.TweetSelecting, new global::Sekai.Mysekai.TweetSelectingEvent(global::Sekai.Mysekai.MysekaiEventType.TweetSelecting, state: true, nPCAvatarPresenter.UniqueID, (bool enable) =>
			{
				if (enable)
				{
					OnCharacterTalk();
				}
			}));
			ResetFollowTargetHeadUpDisplay();
		}

		public MysekaiActionButtonBase GetButtonView(global::Sekai.Mysekai.PlayerActionButtonType actionButtonType)
		{
			return _actionButtonsView.GetView(actionButtonType);
		}

		private void SetupButtons()
		{
			MysekaiActionButtonBase[] actionButtonBases = _actionButtonsView.ActionButtonBases;
			int num = actionButtonBases.Length;
			if (num < 1)
			{
				return;
			}
			int num2 = 0;
			long num3 = 0L;
			while (true)
			{
				if ((uint)num2 >= (uint)num)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				MysekaiActionButtonsModel model = _model;
				if (model == null)
				{
					throw new global::System.NullReferenceException();
				}
				MysekaiActionButtonBase mysekaiActionButtonBase = actionButtonBases[(nint)num3];
				mysekaiActionButtonBase.Setup(model.OnShowButtonStack, GetAction(mysekaiActionButtonBase._type));
				num = actionButtonBases.Length;
				if (num2 + 1 >= num)
				{
					break;
				}
				num3 = (uint)(num2 + 1);
				num2++;
			}
		}

		private void UpdateShowButtonStack(bool isSwitch)
		{
			if (_model.OnShowButtonStack.IsNullOrEmpty())
			{
				ShowAddButtonOnly();
				_selectFixtureHeadUpDisplayPresenter.ResetFollowTarget();
				return;
			}
			(global::Sekai.Mysekai.PlayerActionButtonType, global::Sekai.Mysekai.MysekaiUniqueID) firstShowButtonStack = FirstShowButtonStack;
			RegistrationPlayerLookAtData(firstShowButtonStack.Item2);
			RegistrationPlayerTarget(firstShowButtonStack.Item2);
			ShowActionButton(firstShowButtonStack.Item1, firstShowButtonStack.Item2, isSwitch);
		}

		private void RegistrationPlayerTarget(global::Sekai.Mysekai.MysekaiUniqueID uid)
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.ActionData.SetTargetUniqueID(uid);
		}

		private void RegistrationPlayerLookAtData(global::Sekai.Mysekai.MysekaiUniqueID uid)
		{
			global::Sekai.Mysekai.FixtureController fixture = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetFixture(uid);
			if (fixture != null)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.ActionData.SetLookAtTarget(fixture.ViewObject);
			}
		}

		private void ShowAddButtonOnly()
		{
			MysekaiActionButtonsModel model = _model;
			_actionButtonsView.ShowAddButtonOnly(model.AddButtonTypes);
		}

		public void ResetFollowTargetHeadUpDisplay()
		{
			_selectFixtureHeadUpDisplayPresenter.ResetFollowTarget();
		}

		private void SetLockActionButton(bool isLock)
		{
			MysekaiActionButtonsModel model = _model;
			model.HideChangeButton = isLock;
			model.BlockStackChange = isLock;
			SetChangeButton();
		}

		public void AddShowButtonStack(global::Sekai.Mysekai.ICollisionObject collisionObject, bool isPriority = false)
		{
			if (_model.BlockStackChange)
			{
				return;
			}
			global::Sekai.Mysekai.PlayerActionButtonType playerActionButtonType = GetPlayerActionButtonType(collisionObject);
			if (!global::Sekai.Mysekai.MysekaiFixtureUtility.IsActionButtonTypeAvailable(playerActionButtonType, collisionObject.UniqueId))
			{
				return;
			}
			global::Sekai.Mysekai.MysekaiUniqueID uniqueId = collisionObject.UniqueId;
			if (IsCanActionFixture(collisionObject))
			{
				if (!IsCanActionNPC(collisionObject))
				{
					return;
				}
				global::System.Collections.Generic.List<(global::Sekai.Mysekai.PlayerActionButtonType, global::Sekai.Mysekai.MysekaiUniqueID)> onShowButtonStack = _model.OnShowButtonStack;
				(global::Sekai.Mysekai.PlayerActionButtonType, global::Sekai.Mysekai.MysekaiUniqueID) tuple = default;
				if (!onShowButtonStack.Contains((playerActionButtonType, uniqueId)))
				{
					global::System.Collections.Generic.List<(global::Sekai.Mysekai.PlayerActionButtonType, global::Sekai.Mysekai.MysekaiUniqueID)> onShowButtonStack2 = _model.OnShowButtonStack;
					if (isPriority)
					{
						(global::Sekai.Mysekai.PlayerActionButtonType, global::Sekai.Mysekai.MysekaiUniqueID) tuple2 = default;
						onShowButtonStack2.Insert(0, (playerActionButtonType, uniqueId));
					}
					else
					{
						(global::Sekai.Mysekai.PlayerActionButtonType, global::Sekai.Mysekai.MysekaiUniqueID) tuple3 = default;
						onShowButtonStack2.Add((playerActionButtonType, uniqueId));
					}
				}
				UpdateShowButtonStack(isSwitch: false);
			}
			else
			{
				RemoveShowButtonStack(collisionObject);
			}
		}

		private bool IsCanActionNPC(global::Sekai.Mysekai.ICollisionObject collisionObject)
		{
			global::Sekai.Mysekai.NPCAvatarView nPCAvatarView = ((collisionObject != null) ? (collisionObject as global::Sekai.Mysekai.NPCAvatarView) : null);
			if (nPCAvatarView == null)
			{
				return true;
			}
			global::Sekai.Mysekai.NPCAvatarPresenter nPCAvatarPresenter = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.FindNPC(nPCAvatarView.CharacterUnitId);
			if (nPCAvatarPresenter == null)
			{
				return false;
			}
			if (nPCAvatarPresenter.GetViewTransform().gameObject.activeSelf)
			{
				return nPCAvatarPresenter.IsVisible;
			}
			return false;
		}

		private bool IsCanActionFixture(global::Sekai.Mysekai.ICollisionObject collisionObject)
		{
			global::Sekai.Mysekai.FixtureView fixtureView = ((collisionObject != null) ? (collisionObject as global::Sekai.Mysekai.FixtureView) : null);
			if (!(fixtureView == null))
			{
				global::Sekai.Mysekai.FixtureController fixture = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetFixture(fixtureView.UniqueId);
				if (global::Sekai.Mysekai.MysekaiFixtureUtility.IsTimeLineFixture(fixture.FixtureId))
				{
					if (fixture.IsPlayableActionPoints())
					{
						return fixture.CanPlayerTimelineAction();
					}
					return false;
				}
				if (global::Sekai.Mysekai.MysekaiFixtureUtility.IsGimmickFixture(fixture.FixtureId))
				{
					return true;
				}
				global::Sekai.MysekaiFixtureType fixtureType = fixture.FixtureType;
				if (fixtureType == global::Sekai.MysekaiFixtureType.system)
				{
					return true;
				}
				return fixtureType == global::Sekai.MysekaiFixtureType.gate;
			}
			return true;
		}

		public void RemoveShowButtonStack(global::Sekai.Mysekai.ICollisionObject collisionObject)
		{
			if (_model.BlockStackChange)
			{
				return;
			}
			global::Sekai.Mysekai.PlayerActionButtonType playerActionButtonType = GetPlayerActionButtonType(collisionObject);
			global::Sekai.Mysekai.MysekaiUniqueID uniqueId = collisionObject.UniqueId;
			global::System.Collections.Generic.List<(global::Sekai.Mysekai.PlayerActionButtonType, global::Sekai.Mysekai.MysekaiUniqueID)> onShowButtonStack = _model.OnShowButtonStack;
			(global::Sekai.Mysekai.PlayerActionButtonType, global::Sekai.Mysekai.MysekaiUniqueID) tuple = default;
			if (onShowButtonStack.Contains((playerActionButtonType, uniqueId)))
			{
				if (playerActionButtonType == global::Sekai.Mysekai.PlayerActionButtonType.Talk)
				{
					global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(global::Sekai.Mysekai.MysekaiEventType.TweetSelecting, new global::Sekai.Mysekai.TweetSelectingEvent(global::Sekai.Mysekai.MysekaiEventType.TweetSelecting, state: false, uniqueId, null));
				}
				global::System.Collections.Generic.List<(global::Sekai.Mysekai.PlayerActionButtonType, global::Sekai.Mysekai.MysekaiUniqueID)> onShowButtonStack2 = _model.OnShowButtonStack;
				(global::Sekai.Mysekai.PlayerActionButtonType, global::Sekai.Mysekai.MysekaiUniqueID) tuple2 = default;
				bool flag = onShowButtonStack2.Remove((playerActionButtonType, uniqueId));
				UpdateShowButtonStack(isSwitch: false);
			}
		}

		private void ShowActionButton(global::Sekai.Mysekai.PlayerActionButtonType actionButtonType, global::Sekai.Mysekai.MysekaiUniqueID uid, bool isSwitch)
		{
			global::Sekai.Mysekai.PlayerActionButtonType actionButtonType2 = actionButtonType;
			MysekaiActionButtonsModel model = _model;
			_actionButtonsView.ShowButton(actionButtonType, model.AddButtonTypes);
			global::System.Collections.Generic.List<global::Sekai.Mysekai.PlayerActionButtonType> list = GetAddButton(actionButtonType2)?.Where((global::Sekai.Mysekai.PlayerActionButtonType buttonType) => global::Sekai.Mysekai.MysekaiFixtureUtility.IsActionButtonTypeAvailable(buttonType, uid)).ToList();
			if (!list.IsNullOrEmpty())
			{
				_actionButtonsView.UpdateAddButtons(list);
			}
			PlayPrevActionButtonAction(_prevActionButtonType);
			MysekaiActionButtonsModel model2 = _model;
			_selectFixtureHeadUpDisplayPresenter.ChangeSelectFixture(actionButtonType2, uid, model2.PrevSelectingUID, isSwitch, () =>
			{
				GetAction(actionButtonType2)?.Invoke();
			});
			SetChangeButton();
			_model.UpdateSelectingUID(uid);
			_prevActionButtonType = actionButtonType2;
		}

		private void PlayPrevActionButtonAction(global::Sekai.Mysekai.PlayerActionButtonType prevActionButtonType)
		{
			OnChangePrevActionButtonAction(prevActionButtonType, _model.PrevSelectingUID);
		}

		private void OnChangePrevActionButtonAction(global::Sekai.Mysekai.PlayerActionButtonType prevActionButtonType, global::Sekai.Mysekai.MysekaiUniqueID uid)
		{
			if (prevActionButtonType != global::Sekai.Mysekai.PlayerActionButtonType.Talk)
			{
				return;
			}
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(global::Sekai.Mysekai.MysekaiEventType.TweetSelecting, new global::Sekai.Mysekai.TweetSelectingEvent(global::Sekai.Mysekai.MysekaiEventType.TweetSelecting, state: false, uid, (bool enable) =>
			{
				if (enable)
				{
					OnCharacterTalk();
				}
			}));
		}

		private global::System.Collections.Generic.List<global::Sekai.Mysekai.PlayerActionButtonType> GetAddButton(global::Sekai.Mysekai.PlayerActionButtonType actionButtonType)
		{
			global::System.Collections.Generic.List<global::Sekai.Mysekai.PlayerActionButtonType> list;
			switch (actionButtonType)
			{
			case global::Sekai.Mysekai.PlayerActionButtonType.GateEdit:
				list = new global::System.Collections.Generic.List<global::Sekai.Mysekai.PlayerActionButtonType>();
				list.Add(global::Sekai.Mysekai.PlayerActionButtonType.OpenOtherMysekai);
				list.Add(global::Sekai.Mysekai.PlayerActionButtonType.GateInvitation);
				break;
			default:
				list = null;
				break;
			case global::Sekai.Mysekai.PlayerActionButtonType.LeaveMysekai:
				list = new global::System.Collections.Generic.List<global::Sekai.Mysekai.PlayerActionButtonType>();
				list.Add(global::Sekai.Mysekai.PlayerActionButtonType.OpenOtherMysekai);
				break;
			}
			return list;
		}

		private void SetChangeButton()
		{
			MysekaiActionButtonsModel model = _model;
			bool changeButton = !model.HideChangeButton && model.OnShowButtonStack.Count > 1;
			_actionButtonsView.SetChangeButton(changeButton);
		}

		public void HideAllActionButton()
		{
			_actionButtonsView.HideAllButtons();
		}

		private void HideActionButtonIgnoreAddButtons()
		{
			MysekaiActionButtonsModel model = _model;
			_actionButtonsView.HideActionButtonIgnoreAddButtons(model.AddButtonTypes);
		}

		public void RemoveUnusedShowButtonStack()
		{
			int num = _model.OnShowButtonStack.RemoveAll(((global::Sekai.Mysekai.PlayerActionButtonType actionButtonType, global::Sekai.Mysekai.MysekaiUniqueID uid) x) => x.uid == null || !global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room.HasLastUseTimelineFixtureData(x.uid.ToString()));
			HideActionButtonIgnoreAddButtons();
			ResetFollowTargetHeadUpDisplay();
			UpdateShowButtonStack(isSwitch: false);
		}

		public void ShowDashButton()
		{
			if (!_model.AddButtonTypes.Contains(global::Sekai.Mysekai.PlayerActionButtonType.Dash))
			{
				_model.AddButtonTypes.Add(global::Sekai.Mysekai.PlayerActionButtonType.Dash);
			}
			MysekaiActionButtonsModel model = _model;
			_actionButtonsView.UpdateAddButtons(model.AddButtonTypes);
		}

		public void HideDashButton()
		{
			if (_model.AddButtonTypes.Contains(global::Sekai.Mysekai.PlayerActionButtonType.Dash))
			{
				bool flag = _model.AddButtonTypes.Remove(global::Sekai.Mysekai.PlayerActionButtonType.Dash);
			}
			_actionButtonsView.HideButton(global::Sekai.Mysekai.PlayerActionButtonType.Dash);
		}

		public void Dispose()
		{
			_actionButtonsView.Dispose();
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Remove(global::Sekai.Mysekai.MysekaiEventType.UpdateTalkActionButtonState, OnReceiveUpdateTalkButtonState);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Remove(global::Sekai.Mysekai.MysekaiEventType.HideActionHeadUpDisplay, OnReceiveHideActionHeadUpDisplay);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Remove(global::Sekai.Mysekai.MysekaiEventType.TweetUI, OnReceiveTweetUI);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Remove(global::Sekai.Mysekai.MysekaiEventType.ActionButtonRefresh, OnReceiveActionButtonRefresh);
		}

		public global::System.Action GetAction(global::Sekai.Mysekai.PlayerActionButtonType actionButtonType)
		{
			if ((uint)actionButtonType <= 23u)
			{
				switch (actionButtonType)
				{
				case global::Sekai.Mysekai.PlayerActionButtonType.GateInvitation:
					return OnGateInvitation;
				case global::Sekai.Mysekai.PlayerActionButtonType.BirthdayCutScene:
					return () =>
					{
						OnClickBirthdayCutScene().Forget();
					};
				case global::Sekai.Mysekai.PlayerActionButtonType.LeaveMysekai:
					return OnClickLeaveMysekai;
				case global::Sekai.Mysekai.PlayerActionButtonType.GoHomeSite:
					return () =>
					{
						ChangeSite(global::Sekai.MysekaiSiteType.home_site);
					};
				case global::Sekai.Mysekai.PlayerActionButtonType.OpenSecretShop:
					return OnOpenSecretShop;
				case global::Sekai.Mysekai.PlayerActionButtonType.Dash:
					return OnDash;
				case global::Sekai.Mysekai.PlayerActionButtonType.OpenAvatarDressUp:
					return OnOpenAvatarDressUp;
				case global::Sekai.Mysekai.PlayerActionButtonType.OpenOtherMysekai:
					return OnOpenOtherMysekai;
				case global::Sekai.Mysekai.PlayerActionButtonType.ChangeActionTarget:
					return OnChangeActionTarget;
				case global::Sekai.Mysekai.PlayerActionButtonType.OpenMysekaiConvert:
					return OnOpenMysekaiConvert;
				case global::Sekai.Mysekai.PlayerActionButtonType.OpenMysekaiBGMSelect:
					return OnOpenMysekaiBGMSelect;
				case global::Sekai.Mysekai.PlayerActionButtonType.OpenMysekaiInfo:
					return OnOpenMysekaiInfo;
				case global::Sekai.Mysekai.PlayerActionButtonType.OpenCraftTool:
					return OnOpenCraftTool;
				case global::Sekai.Mysekai.PlayerActionButtonType.GateEdit:
					return OnGateEdit;
				case global::Sekai.Mysekai.PlayerActionButtonType.OpenChest:
					return OnOpenChest;
				case global::Sekai.Mysekai.PlayerActionButtonType.HouseEntry:
					return OnHouseEntry;
				case global::Sekai.Mysekai.PlayerActionButtonType.TimelineFixture:
					return OnTimelineFixture;
				case global::Sekai.Mysekai.PlayerActionButtonType.GimmickFixture:
					return OnGimmickFixture;
				case global::Sekai.Mysekai.PlayerActionButtonType.Talk:
					return OnCharacterTalk;
				default:
					return null;
				case (global::Sekai.Mysekai.PlayerActionButtonType)4:
				case (global::Sekai.Mysekai.PlayerActionButtonType)13:
				case global::Sekai.Mysekai.PlayerActionButtonType.Sketch:
				case global::Sekai.Mysekai.PlayerActionButtonType.Delivery:
					break;
				}
			}
			throw new global::System.ArgumentOutOfRangeException("actionButtonType", actionButtonType, null);
		}

		private async global::Cysharp.Threading.Tasks.UniTask OnClickBirthdayCutScene()
		{
			if (IsCantActionButtonInput() || !global::Sekai.BirthdayPartyPresenter.IsExecutable(FirstShowButtonStack.uid, out var masterBirthDayParty))
			{
				return;
			}
			global::Sekai.Mysekai.FixtureController fixture = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetFixture(FirstShowButtonStack.uid);
			if (global::Sekai.Mysekai.MysekaiBirthdayPartyUtility.IsWithinBirthdayStartTime(masterBirthDayParty.id))
			{
				if (!fixture.IsCutsceneAreaOverlap && fixture.IsCutsceneAreaWithinGrid)
				{
					using (global::Sekai.BirthdayPartyPresenter birthdayPartyPresenter = new global::Sekai.BirthdayPartyPresenter())
					{
						await birthdayPartyPresenter.ExecuteAsync(masterBirthDayParty.id, fixture);
						return;
					}
				}
				global::Sekai.DialogUtility.ShowCommonSubWindowDialog(global::Sekai.WordingManager.Get("MSG_MYSEKAI_BIRTHDAY_PARTY_AREA_OVERLAP"));
			}
			else
			{
				global::Sekai.DialogUtility.ShowCommon1ButtonDialog("MSG_MYSEKAI_BIRTHDAY_PARTY_CLOSED");
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(global::Sekai.Mysekai.MysekaiEventType.ActionButtonRefresh, new global::Sekai.Mysekai.ActionButtonEventData());
			}
		}

		private void ChangeSite(global::Sekai.MysekaiSiteType type)
		{
			if (!IsCantActionButtonInput())
			{
				global::Sekai.Mysekai.Event.ChangeSiteEventData eventData = new global::Sekai.Mysekai.Event.ChangeSiteEventData(type, global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.SiteEnvironmentManager>.Instance.CurrentPhenomenaId);
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(global::Sekai.Mysekai.MysekaiEventType.ChangeSite, eventData);
			}
		}

		private void SendPlayerStatusIconType(global::Sekai.Mysekai.PlayerActionButtonType playerActionButtonType)
		{
			global::Sekai.Mysekai.Multi.PlayerPropertyConst.PlayerStatusIconType playerStatusIconType = global::Sekai.Mysekai.MysekaiUtility.ConvertActionButtonTypeToStatusIconType(playerActionButtonType);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room.SendPlayerStatusIconType(playerStatusIconType);
		}

		private void OnCharacterTalk()
		{
			if (!IsCantActionButtonInput())
			{
				global::Sekai.Mysekai.NPCAvatarPresenter nPCAvatarPresenter = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.FindNPC(FirstShowButtonStack.uid);
				if (global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.IsOwner())
				{
					OnClickPlayerTalkAction(nPCAvatarPresenter).Forget();
					SendPlayerStatusIconType(global::Sekai.Mysekai.PlayerActionButtonType.Talk);
					global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room.SendNPCTalkRequest(global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.UserId, nPCAvatarPresenter.CharacterUnitId);
					global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayNPCController>.Instance.UpdateTalkingNPC(nPCAvatarPresenter.CharacterUnitId, global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.UserId);
				}
				else
				{
					global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room.SendNPCTalkRequest(global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.UserId, nPCAvatarPresenter.CharacterUnitId);
				}
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask OnClickPlayerTalkAction(global::Sekai.Mysekai.NPCAvatarPresenter npc)
		{
			await global::Sekai.Mysekai.MysekaiPlayerTalkAction.OnClickPlayerTalkAction(npc);
			RemoveNotCollisionObject();
		}

		private void OnGimmickFixture()
		{
			if (!IsCantActionButtonInput() && !ShowDisableFixtureActionDialogIfNeeded())
			{
				global::Sekai.Mysekai.MysekaiPlayerFixtureAction.OnClickGimmickAction(FirstShowButtonStack.uid);
				SendPlayerStatusIconType(global::Sekai.Mysekai.PlayerActionButtonType.GimmickFixture);
			}
		}

		private void OnTimelineFixture()
		{
			if (IsCantActionButtonInput() || ShowDisableFixtureActionDialogIfNeeded())
			{
				return;
			}
			if (!_model.OnShowButtonStack.IsNullOrEmpty())
			{
				(global::Sekai.Mysekai.PlayerActionButtonType, global::Sekai.Mysekai.MysekaiUniqueID) firstShowButtonStack = FirstShowButtonStack;
				global::Sekai.Mysekai.FixtureController fixture = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetFixture(firstShowButtonStack.Item2);
				if (fixture == null)
				{
					return;
				}
				global::Sekai.Mysekai.FixtureView fixtureView = (global::Sekai.Mysekai.FixtureView)fixture.CollisionObject;
				if (fixtureView is null || !IsCanActionFixture(fixtureView))
				{
					return;
				}
			}
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Register(global::Sekai.Mysekai.MysekaiEventType.Gesture, OnReceiveGestureTimelineFixture);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Register(global::Sekai.Mysekai.MysekaiEventType.JoyStick, OnReceiveJoyStickTimelineFixture);
			TimelineFixtureProcess();
			SendPlayerStatusIconType(global::Sekai.Mysekai.PlayerActionButtonType.TimelineFixture);
		}

		private void TimelineFixtureProcess()
		{
			global::Sekai.Mysekai.MysekaiUtility.SetScreenShotMode(global::Sekai.Mysekai.OnUIScreenShotModeEventData.SituationType.TimelineFixture);
			_actionButtonsView.gameObject.SetActive(value: false);
			try
			{
				(global::Sekai.Mysekai.PlayerActionButtonType, global::Sekai.Mysekai.MysekaiUniqueID) firstShowButtonStack = FirstShowButtonStack;
				global::Sekai.Mysekai.FixtureController fixture = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetFixture(firstShowButtonStack.Item2);
				if (fixture != null)
				{
					AddShowButtonStack((global::Sekai.Mysekai.FixtureView)fixture.CollisionObject, isPriority: true);
				}
			}
			catch (global::System.Exception ex)
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"TimelineFixtureProcess Error: {ex}, \n{ex.StackTrace}");
			}
			_model.OnResetFollowTarget?.Invoke();
			SetLockActionButton(isLock: true);
			global::Sekai.Mysekai.MysekaiPlayerFixtureAction.OnClickTimelineFixtureAction(FirstShowButtonStack.uid);
			TimelineFixtureFinishAsync().Forget();
		}

		private void OnReceiveGestureTimelineFixture(global::Sekai.Mysekai.MysekaiEventDataBase data)
		{
			if (data != null && data is global::Sekai.Mysekai.GestureEventData && data is global::Sekai.Mysekai.GestureEventData { State: var state } gestureEventData && state == global::Sekai.Mysekai.InputState.END && gestureEventData.Gesture == global::Sekai.Mysekai.GestureType.TAP)
			{
				TimelineFixtureProcess();
				RemoveTimelineFixtureEvents();
			}
		}

		private void OnReceiveJoyStickTimelineFixture(global::Sekai.Mysekai.MysekaiEventDataBase data)
		{
			TimelineFixtureProcess();
			RemoveTimelineFixtureEvents();
		}

		private void RemoveTimelineFixtureEvents()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Remove(global::Sekai.Mysekai.MysekaiEventType.Gesture, OnReceiveGestureTimelineFixture);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Remove(global::Sekai.Mysekai.MysekaiEventType.JoyStick, OnReceiveJoyStickTimelineFixture);
		}

		private async global::Cysharp.Threading.Tasks.UniTask TimelineFixtureFinishAsync()
		{
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.CurrentState != global::Sekai.Mysekai.PlayerActionState.UseTimelineFixture);
			RemoveNotCollisionObject();
			SetLockActionButton(isLock: false);
			HideActionButtonIgnoreAddButtons();
			RemoveTimelineFixtureEvents();
			global::Sekai.Mysekai.MysekaiUtility.ResetScreenShotMode();
			_actionButtonsView.gameObject.SetActive(value: true);
			global::Sekai.Mysekai.MysekaiUtility.EnableJoyStick(isEnable: true);
		}

		private void OnHouseEntry()
		{
			if (!IsCantActionButtonInput())
			{
				global::Sekai.Mysekai.Event.ChangeSiteEventData eventData = new global::Sekai.Mysekai.Event.ChangeSiteEventData(global::Sekai.MysekaiSiteType.first_floor, global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.SiteEnvironmentManager>.Instance.CurrentPhenomenaId);
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(global::Sekai.Mysekai.MysekaiEventType.ChangeSite, eventData);
			}
		}

		private void OnOpenChest()
		{
			if (!IsCantActionButtonInput())
			{
				global::Sekai.ScreenManager.Instance.PushUIScreen(global::Sekai.MenuScreenType.MysekaiInventory);
				SendPlayerStatusIconType(global::Sekai.Mysekai.PlayerActionButtonType.OpenChest);
			}
		}

		private void OnGateEdit()
		{
			if (!IsCantActionButtonInput() && (!global::Sekai.Mysekai.MysekaiTutorialManager.IsTutorial || (!global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.TryExecuteProcess(8, 2) && !global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.TryExecuteProcess(12, 2) && !global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.TryExecuteProcess(16, 2) && !global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.TryExecuteProcess(20, 2) && !global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.TryExecuteProcess(24, 2))))
			{
				global::Sekai.ScreenLayerMysekaiGateBootData bootArg = new global::Sekai.ScreenLayerMysekaiGateBootData(OnUpdateGateModel);
				global::Sekai.ScreenManager.Instance.PushUIScreen(global::Sekai.MenuScreenType.MysekaiGate, bootArg);
				SendPlayerStatusIconType(global::Sekai.Mysekai.PlayerActionButtonType.GateEdit);
			}
		}

		private void OnUpdateGateModel()
		{
			global::Sekai.ScreenManager.Instance.BackUIScreen();
			global::Sekai.Mysekai.MysekaiUtility.OnUpdateGateModel();
		}

		private void OnGateInvitation()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room.SendPlayerStatusIconType(global::Sekai.Mysekai.Multi.PlayerPropertyConst.PlayerStatusIconType.Invitation);
			global::Sekai.ScreenManager.Instance.PushUIScreen(global::Sekai.MenuScreenType.MysekaiGateInvitation, new global::Sekai.Mysekai.ScreenLayerMysekaiGateInvitation.BootArg());
		}

		private void OnOpenCraftTool()
		{
			if (!IsCantActionButtonInput())
			{
				global::Sekai.ScreenManager.Instance.PushUIScreen(global::Sekai.MenuScreenType.MysekaiCraft);
				SendPlayerStatusIconType(global::Sekai.Mysekai.PlayerActionButtonType.OpenCraftTool);
			}
		}

		private void OnOpenMysekaiInfo()
		{
			if (!IsCantActionButtonInput() && global::Sekai.Mysekai.MysekaiInfoUtility.TryMoveScreenLayerMysekaiInfo())
			{
				SendPlayerStatusIconType(global::Sekai.Mysekai.PlayerActionButtonType.OpenMysekaiInfo);
			}
		}

		private void OnOpenMysekaiBGMSelect()
		{
			if (!IsCantActionButtonInput())
			{
				if (global::Sekai.Mysekai.MysekaiTutorialManager.IsTutorial && !global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.IsOpenMusicPlayer())
				{
					global::Sekai.Common1ButtonDialog common1ButtonDialog = global::Sekai.ScreenManager.Instance.Show1ButtonDialog<global::Sekai.Common1ButtonDialog>(global::Sekai.DialogType.Common1ButtonDialog, "MSG_TUTORIAL_REQUIRE_RECORD", "WORD_OK", null);
					return;
				}
				global::Sekai.Mysekai.MysekaiBGMSelectUtility.MoveScreenLayerMysekaiBGMSelect(global::Sekai.Mysekai.Site.SiteManager.Instance.GetCurrentSiteId(), global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetFixture(FirstShowButtonStack.uid));
				SendPlayerStatusIconType(global::Sekai.Mysekai.PlayerActionButtonType.OpenMysekaiBGMSelect);
			}
		}

		private void OnOpenMysekaiConvert()
		{
			if (!IsCantActionButtonInput())
			{
				global::Sekai.Mysekai.MysekaiConvertUtility.MoveScreenLayerMysekaiConvert();
				SendPlayerStatusIconType(global::Sekai.Mysekai.PlayerActionButtonType.OpenMysekaiConvert);
			}
		}

		private void OnChangeActionTarget()
		{
			if (!IsCantActionButtonInput())
			{
				RemoveNotCollisionObject();
				if (_model.OnShowButtonStack.Count >= 2)
				{
					(global::Sekai.Mysekai.PlayerActionButtonType, global::Sekai.Mysekai.MysekaiUniqueID) firstShowButtonStack = FirstShowButtonStack;
					_model.OnShowButtonStack.RemoveAt(0);
					_model.OnShowButtonStack.Add(firstShowButtonStack);
					UpdateShowButtonStack(isSwitch: true);
					SetChangeButton();
				}
			}
		}

		private void RemoveNotCollisionObject()
		{
			MysekaiActionButtonsModel model = _model;
			int count = model.OnShowButtonStack.Count;
			if (count + -1 >= 0)
			{
				int num = count + -1;
				while (true)
				{
					(global::Sekai.Mysekai.PlayerActionButtonType, global::Sekai.Mysekai.MysekaiUniqueID) tuple = model.OnShowButtonStack[num];
					bool flag = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.ObjectCollisionManager>.Instance.IsCollisionObject(tuple.Item2);
					global::System.Collections.Generic.List<(global::Sekai.Mysekai.PlayerActionButtonType, global::Sekai.Mysekai.MysekaiUniqueID)> onShowButtonStack = _model.OnShowButtonStack;
					if (flag)
					{
						if (global::Sekai.Mysekai.MysekaiFixtureUtility.IsActionButtonTypeAvailable(onShowButtonStack[num].Item1, tuple.Item2))
						{
							goto IL_013d;
						}
						onShowButtonStack = _model.OnShowButtonStack;
					}
					onShowButtonStack.RemoveAt(num);
					IL_013d:
					if (num + -1 < 0)
					{
						break;
					}
					model = _model;
					num += -1;
				}
			}
			SetChangeButton();
			MysekaiActionButtonsModel model2 = _model;
			if (model2.OnShowButtonStack.Count == 0)
			{
				model2.OnResetFollowTarget?.Invoke();
			}
		}

		private void OnOpenOtherMysekai()
		{
			if (!IsCantActionButtonInput())
			{
				global::Sekai.ScreenManager.Instance.PushUIScreen(global::Sekai.MenuScreenType.MysekaiVisitTop);
			}
		}

		private void OnOpenAvatarDressUp()
		{
			if (!IsCantActionButtonInput())
			{
				global::Sekai.ScreenManager.Instance.PushUIScreen(global::Sekai.MenuScreenType.MysekaiAvatarCostumeSetting);
				SendPlayerStatusIconType(global::Sekai.Mysekai.PlayerActionButtonType.OpenAvatarDressUp);
			}
		}

		private static void OnDash()
		{
			global::Sekai.Mysekai.PlayerAvatarPresenter player;
			global::Sekai.Mysekai.PlayerActionState state;
			switch (global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.CurrentState)
			{
			default:
				return;
			case global::Sekai.Mysekai.PlayerActionState.Move:
				player = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player;
				state = global::Sekai.Mysekai.PlayerActionState.Dash;
				break;
			case global::Sekai.Mysekai.PlayerActionState.Dash:
				player = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player;
				state = global::Sekai.Mysekai.PlayerActionState.Move;
				break;
			}
			player.ChangeState(state);
		}

		private void OnOpenSecretShop()
		{
			if (!IsCantActionButtonInput())
			{
				global::Sekai.Mysekai.MysekaiSecretShopUtility.ShowSecretShopScreen();
				SendPlayerStatusIconType(global::Sekai.Mysekai.PlayerActionButtonType.OpenSecretShop);
			}
		}

		private void OnClickLeaveMysekai()
		{
			if (!IsCantActionButtonInput())
			{
				SendPlayerStatusIconType(global::Sekai.Mysekai.PlayerActionButtonType.LeaveMysekai);
				global::Sekai.Mysekai.MysekaiLeaveConfirmDialog.Show(GetLeaveMysekaiMessage(), () =>
				{
					global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.JoinMysekai().Forget();
				}, () =>
				{
					global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room.SendPlayerStatusIconType(global::Sekai.Mysekai.Multi.PlayerPropertyConst.PlayerStatusIconType.None);
				});
			}
		}

		private string GetLeaveMysekaiMessage()
		{
			string format;
			string arg;
			{
				format = global::Sekai.WordingManager.Get("MSG_CONFIRM_LEAVE_MYSEKAI");
				arg = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiMultiplayController>.Instance.MysekaiUserName;
			}
			return string.Format(format, arg);
		}

		public void ResetFollowTarget()
		{
			_selectFixtureHeadUpDisplayPresenter.ResetFollowTarget();
		}

		private global::Sekai.Mysekai.PlayerActionButtonType GetPlayerActionButtonType(global::Sekai.Mysekai.ICollisionObject target)
		{
			global::Sekai.Mysekai.MysekaiCollisionType collisionType = target.CollisionType;
			if ((uint)collisionType <= 3u)
			{
				switch (collisionType)
				{
				case global::Sekai.Mysekai.MysekaiCollisionType.Harvest:
					return global::Sekai.Mysekai.PlayerActionButtonType.None;
				case global::Sekai.Mysekai.MysekaiCollisionType.Gimmick:
					if (target is global::Sekai.Mysekai.PlayerActionSensor)
					{
						return MysekaiPlayerActionTypeToPlayerActionButtonType((target as global::Sekai.Mysekai.PlayerActionSensor).PlayerActionType);
					}
					goto IL_02b4;
				case global::Sekai.Mysekai.MysekaiCollisionType.Character:
					return global::Sekai.Mysekai.PlayerActionButtonType.Talk;
				default:
					{
						if (!(target is global::Sekai.Mysekai.FixtureView))
						{
							global::Sekai.Mysekai.FixtureManager instance = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance;
							throw new global::System.NullReferenceException();
						}
						global::Sekai.Mysekai.FixtureView fixtureView = target as global::Sekai.Mysekai.FixtureView;
						global::Sekai.Mysekai.FixtureController fixture = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetFixture(fixtureView.UniqueId);
						if (fixture == null)
						{
							return global::Sekai.Mysekai.PlayerActionButtonType.None;
						}
						if (!global::Sekai.Mysekai.MysekaiFixtureUtility.IsGimmickFixture(fixture.FixtureId))
						{
							if (global::Sekai.Mysekai.MysekaiFixtureUtility.IsTimeLineFixture(fixture.FixtureId))
							{
								return global::Sekai.Mysekai.PlayerActionButtonType.TimelineFixture;
							}
							if (!global::Sekai.Mysekai.MysekaiBirthdayPartyUtility.IsWithinBirthdayTimeByFixtureId(fixture.FixtureId))
							{
								global::System.Collections.Generic.List<(global::Sekai.Mysekai.PlayerActionButtonType, global::Sekai.Mysekai.MysekaiUniqueID)> onShowButtonStack = _model.OnShowButtonStack;
								global::Sekai.Mysekai.MysekaiUniqueID uniqueId = ((global::Sekai.Mysekai.ICollisionObject)fixtureView).UniqueId;
								(global::Sekai.Mysekai.PlayerActionButtonType, global::Sekai.Mysekai.MysekaiUniqueID) tuple = default;
								if (onShowButtonStack.Contains((global::Sekai.Mysekai.PlayerActionButtonType.BirthdayCutScene, uniqueId)))
								{
									return global::Sekai.Mysekai.PlayerActionButtonType.BirthdayCutScene;
								}
								return MysekaiPlayerActionTypeToPlayerActionButtonType(fixtureView.PlayerActionType);
							}
							return global::Sekai.Mysekai.PlayerActionButtonType.BirthdayCutScene;
						}
						goto IL_02b4;
					}
					IL_02b4:
					return global::Sekai.Mysekai.PlayerActionButtonType.GimmickFixture;
				}
			}
			throw new global::System.ArgumentOutOfRangeException();
		}

		private static global::Sekai.Mysekai.PlayerActionButtonType MysekaiPlayerActionTypeToPlayerActionButtonType(global::Sekai.Mysekai.MysekaiPlayerActionType actionType)
		{
			bool flag = global::Sekai.Mysekai.MysekaiMultiplayController.IsVisiting();
			if ((uint)actionType <= 13u)
			{
				switch (actionType)
				{
				case global::Sekai.Mysekai.MysekaiPlayerActionType.Home:
					return global::Sekai.Mysekai.PlayerActionButtonType.HouseEntry;
				case global::Sekai.Mysekai.MysekaiPlayerActionType.Entrance:
					return global::Sekai.Mysekai.PlayerActionButtonType.HouseEntry;
				case global::Sekai.Mysekai.MysekaiPlayerActionType.SecretShop:
					return global::Sekai.Mysekai.PlayerActionButtonType.OpenSecretShop;
				case global::Sekai.Mysekai.MysekaiPlayerActionType.AvatarDressUp:
					return global::Sekai.Mysekai.PlayerActionButtonType.OpenAvatarDressUp;
				case global::Sekai.Mysekai.MysekaiPlayerActionType.Convert:
					return global::Sekai.Mysekai.PlayerActionButtonType.OpenMysekaiConvert;
				case global::Sekai.Mysekai.MysekaiPlayerActionType.MusicPlay:
					return global::Sekai.Mysekai.PlayerActionButtonType.OpenMysekaiBGMSelect;
				case global::Sekai.Mysekai.MysekaiPlayerActionType.MysekaiInfo:
					return global::Sekai.Mysekai.PlayerActionButtonType.OpenMysekaiInfo;
				case global::Sekai.Mysekai.MysekaiPlayerActionType.CraftTool:
					return global::Sekai.Mysekai.PlayerActionButtonType.OpenCraftTool;
				case global::Sekai.Mysekai.MysekaiPlayerActionType.Chest:
					return global::Sekai.Mysekai.PlayerActionButtonType.OpenChest;
				case global::Sekai.Mysekai.MysekaiPlayerActionType.Door:
					return global::Sekai.Mysekai.PlayerActionButtonType.GoHomeSite;
				case global::Sekai.Mysekai.MysekaiPlayerActionType.Gate:
					return (!flag) ? global::Sekai.Mysekai.PlayerActionButtonType.GateEdit : global::Sekai.Mysekai.PlayerActionButtonType.LeaveMysekai;
				case global::Sekai.Mysekai.MysekaiPlayerActionType.Furniture:
					return global::Sekai.Mysekai.PlayerActionButtonType.GimmickFixture;
				default:
					return global::Sekai.Mysekai.PlayerActionButtonType.None;
				case global::Sekai.Mysekai.MysekaiPlayerActionType.WarpPoint:
					break;
				}
			}
			throw new global::System.ArgumentOutOfRangeException("actionType", actionType, null);
		}

		private bool ShowDisableFixtureActionDialogIfNeeded()
		{
			global::Sekai.Mysekai.PlayerAvatarPresenter playerAvatarPresenter = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.FindPlayer(global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room.MysekaiOwnerId);
			if (playerAvatarPresenter != null)
			{
				if (playerAvatarPresenter.AudienceAvatarInfo.Place.Value != global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.AudienceAvatarInfo.Place.Value)
				{
					return false;
				}
				if (playerAvatarPresenter.CurrentState != global::Sekai.Mysekai.PlayerActionState.Edit)
				{
					return false;
				}
				if (_fixtureActionWarning != null)
				{
					_fixtureActionWarning.Close();
					_fixtureActionWarning = null;
				}
				_fixtureActionWarning = global::Sekai.ScreenManager.Instance.ShowSubWindowDialog<global::Sekai.SubWindowDialog>(global::Sekai.WordingManager.Get("MSG_FIXTURE_ACTION_WARNING_OWNER_EDIT_MODE"), null, allowCloseExternal: true, global::Sekai.DialogType.SubWindowDialog, global::Sekai.DisplayLayerType.Layer_Overlay);
				return true;
			}
			return false;
		}

		private bool IsCantActionButtonInput()
		{
			float time = global::UnityEngine.Time.time;
			float prevActionButtonInputTime = _prevActionButtonInputTime;
			if (!(time - prevActionButtonInputTime < 0.3f))
			{
				_prevActionButtonInputTime = global::UnityEngine.Time.time;
			}
			return time - prevActionButtonInputTime < 0.3f;
		}
	}
}
