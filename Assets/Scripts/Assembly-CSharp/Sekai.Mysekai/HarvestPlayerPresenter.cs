using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.ApiData;
using Sekai.Extensions;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class HarvestPlayerPresenter : global::System.IDisposable
	{
		internal readonly PlayerAvatarHarvestView _avatarHarvestView;

		public HarvestPlayerModel HarvestPlayerModel { get; }

		public StaminaData UserMysekaiStamina => HarvestPlayerModel.UserMysekaiStaminaLocal.GetStamina();

		public StaminaData BeforeUserMysekaiStamina
		{
			get
			{
				HarvestPlayerModel harvestPlayerModel = HarvestPlayerModel;
				UserStaminaLocalData userStaminaLocalData = harvestPlayerModel.BeforeUserMysekaiStaminaLocal;
				if (userStaminaLocalData == null)
				{
					userStaminaLocalData = harvestPlayerModel.UserMysekaiStaminaLocal;
				}
				return userStaminaLocalData.GetStamina();
			}
		}

		public global::System.Action OnUpdateHarvestPresenter { get; set; }

		public global::System.Action<global::Sekai.Mysekai.ICollisionObject> OnCollisionEnterHarvestPresenter { get; set; }

		public global::System.Action<global::Sekai.Mysekai.ICollisionObject> OnCollisionExitHarvestPresenter { get; set; }

		public bool IsAutoChangedTool
		{
			get
			{
				return HarvestPlayerModel.IsAutoChangedTool;
			}
			set
			{
				HarvestPlayerModel.IsAutoChangedTool = value;
			}
		}

		public HarvestPlayerPresenter(PlayerAvatarView playerAvatarView)
		{
			HarvestPlayerModel = new HarvestPlayerModel();
			_avatarHarvestView = new PlayerAvatarHarvestView(playerAvatarView);
		}

		public void UpdateStamina(global::Sekai.ApiData.UserMysekaiStamina userMysekaiStamina)
		{
			HarvestPlayerModel.UpdateStamina(userMysekaiStamina);
		}

		public async global::Cysharp.Threading.Tasks.UniTask PrePlayerHarvestMotion(HarvestObjectPresenter harvestObjectPresenter, global::Sekai.MysekaiSiteHarvestFixtureType mysekaiSiteHarvestFixtureType, global::System.Threading.CancellationToken cancellationToken)
		{
			if ((uint)mysekaiSiteHarvestFixtureType <= 9u)
			{
				if ((((1 << (int)mysekaiSiteHarvestFixtureType) & 7) | (int)((((uint)(1 << (int)mysekaiSiteHarvestFixtureType) >> 5) & 0x1F) << 5)) != 0)
				{
					return;
				}
				HarvestPlayerPresenter harvestPlayerPresenter = this;
				MysekaiUniqueID uid = harvestPlayerPresenter.HarvestPlayerModel.HarvestPlayerLocalData.TargetHarvestBaseView?.UniqueId;
				if (HarvestObjectDataManager.Instance.GetHarvestObjectPresenter(uid) != null)
				{
					global::UnityEngine.Vector3 position = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.Position;
					global::UnityEngine.Vector3 position2 = harvestObjectPresenter.Position;
					float num3;
					float num4;
					float num5;
					if ((float)global::System.Math.Sqrt((position.z - position2.z) * (position.z - position2.z) + ((position.x - position2.x) * (position.x - position2.x) + (position.y - position2.y) * (position.y - position2.y))) > 1E-05f)
					{
						float num = (position.x - position2.x) / (float)global::System.Math.Sqrt((position.z - position2.z) * (position.z - position2.z) + ((position.x - position2.x) * (position.x - position2.x) + (position.y - position2.y) * (position.y - position2.y)));
						float num2 = (position.y - position2.y) / (float)global::System.Math.Sqrt((position.z - position2.z) * (position.z - position2.z) + ((position.x - position2.x) * (position.x - position2.x) + (position.y - position2.y) * (position.y - position2.y)));
						num3 = (position.z - position2.z) / (float)global::System.Math.Sqrt((position.z - position2.z) * (position.z - position2.z) + ((position.x - position2.x) * (position.x - position2.x) + (position.y - position2.y) * (position.y - position2.y)));
						num4 = num2;
						num5 = num;
					}
					else
					{
						num5 = global::UnityEngine.Vector3.zero.x;
						num4 = global::UnityEngine.Vector3.zero.y;
						num3 = global::UnityEngine.Vector3.zero.z;
					}
					global::UnityEngine.Vector3 position3 = harvestObjectPresenter.Position;
					harvestPlayerPresenter._avatarHarvestView.RotateTargetObject(harvestObjectPresenter.Position, cancellationToken).Forget();
					AvatarDataStore instance = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance;
					await this.AutoMoveForTargetPosition(instance.Player, new global::UnityEngine.Vector3
					{
						x = num5 * 0.6f + position3.x,
						y = num4 * 0.6f + position3.y,
						z = num3 * 0.6f + position3.z
					}, 0.3f, cancellationToken);
				}
				return;
			}
			throw new global::System.ArgumentOutOfRangeException("mysekaiSiteHarvestFixtureType", mysekaiSiteHarvestFixtureType, null);
		}

		private async global::Cysharp.Threading.Tasks.UniTask AutoMoveForTargetPosition(PlayerAvatarPresenter player, global::UnityEngine.Vector3 position, float destinationThreshold, global::System.Threading.CancellationToken cancellationToken)
		{
			PlayerActionState state = player.CurrentState;
			player.ActionData.SetInterceptFlag(flag: true);
			player.ChangeStateAutoMove(position, destinationThreshold);
			player.ActionData.SetInterceptFlag(flag: false);
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => player.CurrentState != PlayerActionState.AutoMove, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, cancellationToken);
			player.ActionData.SetInterceptFlag(flag: true);
			player.ChangeState(state);
			player.ActionData.SetInterceptFlag(flag: false);
			cancellationToken.ThrowIfCancellationRequested();
		}

		public async global::Cysharp.Threading.Tasks.UniTask PlayHarvestMotion(ToolDataModel selectTool, HarvestToolState harvestToolState = HarvestToolState.None, global::System.Threading.CancellationTokenSource cts = null)
		{
			MysekaiUniqueID uid = HarvestPlayerModel.HarvestPlayerLocalData.TargetHarvestBaseView?.UniqueId;
			HarvestObjectPresenter harvestObjectPresenter = HarvestObjectDataManager.Instance.GetHarvestObjectPresenter(uid);
			if (harvestObjectPresenter != null)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.ChangeState(PlayerActionState.Harvest);
				global::System.Threading.CancellationToken cancellationToken = cts?.Token ?? default(global::System.Threading.CancellationToken);
				global::Cysharp.Threading.Tasks.UniTask uniTask = _avatarHarvestView.PlayAnimation(harvestObjectPresenter, selectTool, harvestToolState, cancellationToken);
				global::Cysharp.Threading.Tasks.UniTask uniTask2 = global::Cysharp.Threading.Tasks.UniTask.WaitWhile(() => global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.CurrentState == PlayerActionState.Harvest, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, cancellationToken);
				global::Cysharp.Threading.Tasks.UniTask uniTask3 = global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => !global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.FieldCamera.IsLock, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, cancellationToken);
				await global::Cysharp.Threading.Tasks.UniTask.WhenAll(global::Cysharp.Threading.Tasks.UniTask.WhenAny(uniTask, uniTask2), uniTask3);
			}
		}

		public async global::Cysharp.Threading.Tasks.UniTask PlayHarvestEndMotion(HarvestObjectPresenter targetPresenter, ToolDataModel selectTool, HarvestToolState harvestToolState = HarvestToolState.None, global::System.Threading.CancellationTokenSource cts = null)
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.ActionData.SetInterceptFlag(flag: true);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.ChangeState(PlayerActionState.Harvest);
			global::System.Threading.CancellationToken cancellationToken = cts?.Token ?? default(global::System.Threading.CancellationToken);
			global::Cysharp.Threading.Tasks.UniTask uniTask = _avatarHarvestView.PlayAnimation(targetPresenter, selectTool, harvestToolState, cancellationToken);
			global::Cysharp.Threading.Tasks.UniTask uniTask2 = global::Cysharp.Threading.Tasks.UniTask.WaitWhile(() => global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.CurrentState == PlayerActionState.Harvest, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, cancellationToken);
			await global::Cysharp.Threading.Tasks.UniTask.WhenAny(uniTask, uniTask2);
		}

		public void SetAnimationSpeed(float animationSpeed)
		{
			_avatarHarvestView.SetAnimationSpeed(animationSpeed);
		}

		public float GetAnimationSpeed()
		{
			if (UserMysekaiStamina.enhance <= 0)
			{
				if (UserMysekaiStamina.boost >= 1)
				{
					return global::Sekai.ClientConfig.Mysekai.BoostStaminaAnimationSpeed;
				}
				return 1f;
			}
			return global::Sekai.ClientConfig.Mysekai.BoostStaminaAnimationSpeed;
		}

		public void ChangeCameraModeFromFixtureType(global::Sekai.MysekaiSiteHarvestFixtureType harvestFixtureType)
		{
			if ((uint)harvestFixtureType < 10u)
			{
				ChangeCameraMode(harvestFixtureType switch
				{
					global::Sekai.MysekaiSiteHarvestFixtureType.wood => CameraStateType.Normal, 
					global::Sekai.MysekaiSiteHarvestFixtureType.mineral => CameraStateType.Normal, 
					global::Sekai.MysekaiSiteHarvestFixtureType.plant => CameraStateType.Normal, 
					global::Sekai.MysekaiSiteHarvestFixtureType.treasure_box_transport => CameraStateType.Normal, 
					global::Sekai.MysekaiSiteHarvestFixtureType.treasure_box_fixed => CameraStateType.Normal, 
					global::Sekai.MysekaiSiteHarvestFixtureType.other => CameraStateType.Normal, 
					global::Sekai.MysekaiSiteHarvestFixtureType.tone => CameraStateType.HarvestTone, 
					_ => CameraStateType.Normal, 
				});
				return;
			}
			throw new global::System.ArgumentOutOfRangeException();
		}

		public void ChangeCameraMode(CameraStateType stateType)
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.FieldCamera.ChangeState(stateType);
		}

		public void OnHarvestPlayerActionHit(ToolDataModel selectTool, int decreaseHp)
		{
			MysekaiUniqueID uid = HarvestPlayerModel.HarvestPlayerLocalData.TargetHarvestBaseView?.UniqueId;
			HarvestObjectPresenter harvestObjectPresenter = HarvestObjectDataManager.Instance.GetHarvestObjectPresenter(uid);
			if (!global::CP.GameObjectUtility.IsNull(harvestObjectPresenter))
			{
				StaminaData stamina = HarvestPlayerModel.UserMysekaiStaminaLocal.GetStamina();
				HarvestPlayerModel.SetBeforeUserMysekaiStamina(stamina);
				HarvestPlayerModel.DecreaseStamina(decreaseHp);
				HarvestPlayerModel.DecreaseToolDurability();
				StaminaData useStamina = stamina - HarvestPlayerModel.UserMysekaiStaminaLocal.GetStamina();
				global::Sekai.ApiData.MasterMysekaiTool masterMysekaiTool = selectTool?.MasterMysekaiTool;
				EventDispatcher instance = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance;
				HarvestObjectModel harvestObjectModel = harvestObjectPresenter.HarvestObjectModel;
				instance.Publish(MysekaiEventType.CreateHarvestLogData, new CreateHarvestLogEventData(harvestObjectModel.Uid, useStamina, masterMysekaiTool, decreaseHp, harvestObjectModel.IsLastAttack));
				HarvestPlayerModel.DecreaseCountAndResetDurability();
			}
		}

		public ToolDataModel SelectToolDataModel()
		{
			return HarvestPlayerModel.HarvestPlayerLocalData.SelectToolDataModel;
		}

		public void SetSelectToolDataModel(ToolDataModel selectToolDataModel)
		{
			HarvestPlayerModel.SetSelectTool(selectToolDataModel);
		}

		public int GetTargetToolDamage(ToolDataModel toolDataModel)
		{
			if (HarvestPlayerModel == null)
			{
				throw new global::System.NullReferenceException();
			}
			return toolDataModel?.MasterMysekaiTool.attackPower ?? 1;
		}

		public global::System.Collections.Generic.List<global::Sekai.Mysekai.ToolDataModel> GetTargetTools()
		{
			return HarvestPlayerModel.GetTargetTools();
		}

		public MysekaiUniqueID TargetHarvestObjectUid()
		{
			HarvestPlayerLocalData harvestPlayerLocalData;
			try
			{
				HarvestPlayerModel harvestPlayerModel = HarvestPlayerModel;
				harvestPlayerLocalData = harvestPlayerModel.HarvestPlayerLocalData;
				MysekaiUniqueID targetHarvestUid = harvestPlayerModel.TargetHarvestUid;
			}
			catch (global::System.Exception ex)
			{
				global::CP.LogUtility.LogError("ターゲットUidが取得できませんでした " + ex.Message);
				return null;
			}
			return harvestPlayerLocalData.TargetHarvestBaseView?.UniqueId;
		}

		public void ShowPlayerToolModel(ToolDataModel currentTool, global::Sekai.MysekaiSiteHarvestFixtureType mysekaiSiteHarvestFixtureType)
		{
			_avatarHarvestView.ShowToolModel(currentTool, mysekaiSiteHarvestFixtureType);
		}

		public void HidePlayerToolModel()
		{
			_avatarHarvestView.HideToolModel();
		}

		public void ShowBulkHarvestToolModel()
		{
			_avatarHarvestView.ShowBulkHarvestToolModel();
		}

		public void HideBulkHarvestToolModel()
		{
			_avatarHarvestView.HideBulkHarvestToolModel();
		}

		public global::UnityEngine.GameObject GetBulkHarvestToolModelObject()
		{
			return _avatarHarvestView.BulkHarvestModelObject;
		}

		public void OnUpdate()
		{
			OnUpdateHarvestPresenter?.Invoke();
		}

		public void OnCollisionEnter(ICollisionObject collisionObject)
		{
			_avatarHarvestView.OnCollisionEnter(collisionObject);
			if (collisionObject != null && collisionObject is HarvestBaseView)
			{
				OnCollisionEnterHarvestPresenter?.Invoke(collisionObject as HarvestBaseView);
			}
		}

		public global::System.Collections.Generic.Dictionary<global::Sekai.MysekaiToolType, int> GetUsedTool()
		{
			return HarvestPlayerModel.GetUsedTools();
		}

		public void RefreshUserDataFromServer(global::Sekai.ApiData.UserMysekaiStamina userMysekaiStamina, global::Sekai.ApiData.UserMysekaiTool[] toolList, global::Sekai.ApiData.MasterMysekaiTool[] masterMysekaiTools, StaminaData unSynchronizedStamina)
		{
			HarvestPlayerModel.RefreshUserDataFromServer(userMysekaiStamina, toolList, masterMysekaiTools, unSynchronizedStamina);
		}

		public void RefreshUsedTool(global::System.Collections.Generic.Dictionary<global::Sekai.MysekaiToolType, int> usedTools, global::Sekai.ApiData.UserMysekaiTool[] userMysekaiTools, global::Sekai.ApiData.MasterMysekaiTool[] masterMysekaiTools)
		{
			HarvestPlayerModel.RefreshUsedTool(usedTools, userMysekaiTools, masterMysekaiTools);
		}

		public void OnCollisionExit(ICollisionObject collisionObject)
		{
			HarvestPlayerModel.SetTargetHarvestBaseView(null);
			_avatarHarvestView.OnCollisionExit(collisionObject);
			OnCollisionExitHarvestPresenter?.Invoke(collisionObject);
		}

		public void OnChangeTargetHarvestObject(HarvestBaseView harvestView)
		{
			bool flag = harvestView == null;
			HarvestPlayerLocalData harvestPlayerLocalData = HarvestPlayerModel.HarvestPlayerLocalData;
			if (flag)
			{
				harvestPlayerLocalData.TargetHarvestBaseView = null;
				return;
			}
			harvestPlayerLocalData.TargetHarvestBaseView = harvestView;
			HarvestObjectPresenter harvestObjectPresenter = HarvestObjectDataManager.Instance.GetHarvestObjectPresenter(harvestView.UniqueId);
			if (harvestObjectPresenter != null)
			{
				HarvestObjectModel harvestObjectModel = harvestObjectPresenter.HarvestObjectModel;
				HarvestPlayerModel.SetAppropriateToolData(harvestObjectModel.MysekaiSiteHarvestFixtureType);
				HarvestPlayerLocalData harvestPlayerLocalData2 = HarvestPlayerModel.HarvestPlayerLocalData;
				HarvestObjectModel harvestObjectModel2 = harvestObjectPresenter.HarvestObjectModel;
				_avatarHarvestView.ShowToolModel(harvestPlayerLocalData2.SelectToolDataModel, harvestObjectModel2.MysekaiSiteHarvestFixtureType);
			}
		}

		public void ResetActiveStamina()
		{
			HarvestPlayerModel.ResetActiveStamina();
		}

		public void AddActiveStamina(StaminaData staminaData)
		{
			HarvestPlayerModel harvestPlayerModel = HarvestPlayerModel;
			StaminaData activeStamina = harvestPlayerModel.ActiveStamina;
			harvestPlayerModel.AddActiveStamina(staminaData);
		}

		public StaminaData GetActiveStamina()
		{
			return HarvestPlayerModel.ActiveStamina;
		}

		public void TryChangeOtherTool(ToolDataModel toolDataModel, global::System.Action<global::Sekai.Mysekai.ToolDataModel> onChangeTool)
		{
			global::System.Collections.Generic.List<global::Sekai.Mysekai.ToolDataModel> targetTools = HarvestPlayerModel.GetTargetTools();
			if (targetTools.IsNullOrEmpty())
			{
				return;
			}
			ToolDataModel toolDataModel2;
			if (targetTools.Count > 1)
			{
				global::System.Collections.Generic.List<global::Sekai.Mysekai.ToolDataModel> list = targetTools.Distinct((ToolDataModel x) => x.MasterMysekaiTool.id).ToList();
				int num = list.FindIndex((ToolDataModel x) =>
				{
					global::Sekai.ApiData.MasterMysekaiTool masterMysekaiTool = x.MasterMysekaiTool;
					global::Sekai.ApiData.MasterMysekaiTool masterMysekaiTool2 = toolDataModel.MasterMysekaiTool;
					return masterMysekaiTool.id == masterMysekaiTool2.id;
				});
				toolDataModel2 = list[(num + 1 < list.Count) ? (num + 1) : 0];
			}
			else
			{
				toolDataModel2 = targetTools.FirstOrDefault((ToolDataModel tool) =>
				{
					global::Sekai.ApiData.MasterMysekaiTool masterMysekaiTool = tool.MasterMysekaiTool;
					global::Sekai.ApiData.MasterMysekaiTool masterMysekaiTool2 = toolDataModel.MasterMysekaiTool;
					return masterMysekaiTool.id != masterMysekaiTool2.id;
				});
			}
			if (toolDataModel2 != null)
			{
				HarvestPlayerModel.IsAutoChangedTool = true;
				onChangeTool?.Invoke(toolDataModel2);
			}
		}

		public void Dispose()
		{
			OnCollisionEnterHarvestPresenter = null;
			OnCollisionExitHarvestPresenter = null;
			HarvestPlayerModel?.Dispose();
		}
	}
}
