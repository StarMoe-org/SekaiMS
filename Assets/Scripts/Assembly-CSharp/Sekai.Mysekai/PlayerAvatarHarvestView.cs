using System;
using System.Collections.Generic;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using ReSekai.Decompiler;
using Sekai.ApiData;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class PlayerAvatarHarvestView
	{
		private const string BULK_HARVEST_TOOL_MODEL_FILE_NAME = "mdl_site_tool_hammer01";

		private readonly PlayerAvatarView _view;

		private global::UnityEngine.GameObject _currentUseToolModelObject;

		private global::UnityEngine.GameObject _bulkHarvestModelObject;

		private readonly global::System.Collections.Generic.Dictionary<int, global::UnityEngine.GameObject> _toolModelCache = new global::System.Collections.Generic.Dictionary<int, global::UnityEngine.GameObject>();

		public global::UnityEngine.GameObject BulkHarvestModelObject => _bulkHarvestModelObject;

		public PlayerAvatarHarvestView(PlayerAvatarView view)
		{
			_view = view;
		}

		public void ShowToolModel(ToolDataModel toolDataModel, global::Sekai.MysekaiSiteHarvestFixtureType mysekaiSiteHarvestFixtureType)
		{
			if (toolDataModel == null || toolDataModel.ToolQuantity == 0)
			{
				return;
			}
			if ((uint)mysekaiSiteHarvestFixtureType >= 2u)
			{
				if ((uint)(mysekaiSiteHarvestFixtureType + -2) > 7u)
				{
					throw new global::System.ArgumentOutOfRangeException("mysekaiSiteHarvestFixtureType", mysekaiSiteHarvestFixtureType, null);
				}
			}
			else
			{
				LoadOrCreateToolModel(toolDataModel);
			}
		}

		public void HideToolModel()
		{
			foreach (global::UnityEngine.GameObject value in _toolModelCache.Values)
			{
				value.SetActive(value: false);
			}
			_currentUseToolModelObject = null;
		}

		private void LoadOrCreateToolModel(ToolDataModel toolDataModel)
		{
			foreach (global::UnityEngine.GameObject value3 in _toolModelCache.Values)
			{
				value3.SetActive(value: false);
			}
			global::Sekai.ApiData.MasterMysekaiTool masterMysekaiTool = toolDataModel.MasterMysekaiTool;
			if (_toolModelCache.TryGetValue(masterMysekaiTool.id, out var value))
			{
				_currentUseToolModelObject = value;
				_currentUseToolModelObject.SetActive(value: true);
			}
			else
			{
				global::UnityEngine.GameObject value2 = CreateToolModel(toolDataModel, _view.RightArm);
				global::Sekai.ApiData.MasterMysekaiTool masterMysekaiTool2 = toolDataModel.MasterMysekaiTool;
				_toolModelCache.Add(masterMysekaiTool2.id, value2);
			}
		}

		private global::UnityEngine.GameObject CreateToolModel(ToolDataModel toolDataModel, global::UnityEngine.Transform parent)
		{
			global::UnityEngine.GameObject gameObject = global::Sekai.AssetBundleUtility.LoadAsset<global::UnityEngine.GameObject>("mysekai/tool/" + toolDataModel.MasterMysekaiTool.assetbundleName, toolDataModel.MasterMysekaiTool.assetbundleName);
			if (gameObject == null)
			{
				global::CP.LogUtility.LogError("ツールモデルのロードエラー " + toolDataModel.MasterMysekaiTool.assetbundleName);
				return null;
			}
			return global::CP.GameObjectUtility.Instantiate(gameObject, parent);
		}

		public async global::Cysharp.Threading.Tasks.UniTask PlayAnimation(HarvestObjectPresenter targetObject, ToolDataModel selectTool, HarvestToolState harvestToolState = HarvestToolState.None, global::System.Threading.CancellationToken cancellationToken = default(global::System.Threading.CancellationToken))
		{
			global::Sekai.MysekaiSiteHarvestFixtureType mysekaiSiteHarvestFixtureType = targetObject.HarvestObjectModel.MysekaiSiteHarvestFixtureType;
			if ((uint)mysekaiSiteHarvestFixtureType <= 9u)
			{
				PlayerAvatarHarvestView playerAvatarHarvestView = this;
				if ((((1 << (int)mysekaiSiteHarvestFixtureType) & 7) | (int)((((uint)(1 << (int)mysekaiSiteHarvestFixtureType) >> 5) & 1) << 5) | (int)((((uint)(1 << (int)mysekaiSiteHarvestFixtureType) >> 7) & 7) << 7)) != 0)
				{
					if (harvestToolState != HarvestToolState.End)
					{
						playerAvatarHarvestView.RotatePlayerForTargetObject(targetObject.Position, cancellationToken).Forget();
					}
				}
				else if ((((uint)(1 << (int)mysekaiSiteHarvestFixtureType) >> 3) & 3) << 3 == 0)
				{
					if (playerAvatarHarvestView == null)
					{
						throw new global::System.NullReferenceException();
					}
					this.RotatePlayerForCamera(cancellationToken);
				}
				playerAvatarHarvestView.PlayHarvestAnimation(targetObject.MysekaiSiteHarvestFixtureType, selectTool, harvestToolState);
				await playerAvatarHarvestView.WaitAnimationEnd(selectTool, targetObject.MysekaiSiteHarvestFixtureType, cancellationToken, harvestToolState);
				return;
			}
			throw new global::System.ArgumentOutOfRangeException();
		}

		public void SetAnimationSpeed(float animationSpeed)
		{
			_view.UpdateAnimationSpeed(animationSpeed);
		}

		private void PlayHarvestAnimation(global::Sekai.MysekaiSiteHarvestFixtureType mysekaiSiteHarvestFixtureType, ToolDataModel toolDataModel, HarvestToolState harvestToolState = HarvestToolState.None)
		{
			string harvestAnimationName = HarvestUtility.GetHarvestAnimationName(mysekaiSiteHarvestFixtureType, toolDataModel, harvestToolState);
			if (!string.IsNullOrEmpty(harvestAnimationName))
			{
				_view.PlayAnimation(harvestAnimationName);
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask RotatePlayerForTargetObject(global::UnityEngine.Vector3 targetObjectPosition, global::System.Threading.CancellationToken token)
		{
			global::UnityEngine.Vector3 position = _view.transform.position;
			targetObjectPosition.y = position.y;
			PlayerAvatarView view = _view;
			float x = targetObjectPosition.x;
			float z = targetObjectPosition.z;
			global::UnityEngine.Vector3 position2 = view.transform.position;
			global::UnityEngine.Vector3 vector = global::UnityEngine.Quaternion.LookRotation(new global::UnityEngine.Vector3
			{
				x = x - position2.x,
				y = position.y - position2.y,
				z = z - position2.z
			}).eulerAngles;
			global::UnityEngine.Vector3 vector2 = vector;
			await _view.transform.DORotate(new global::UnityEngine.Vector3
			{
				y = vector2.y
			}, 0.2f).SetEase(global::DG.Tweening.Ease.Linear).ToAwaiter(token);
		}

		public async global::Cysharp.Threading.Tasks.UniTask RotateTargetObject(global::UnityEngine.Vector3 targetObjectPosition, global::System.Threading.CancellationToken token)
		{
			global::UnityEngine.Vector3 position = _view.transform.position;
			float x = targetObjectPosition.x;
			float y = targetObjectPosition.y;
			float z = targetObjectPosition.z;
			float num3;
			float num4;
			float num5;
			if ((float)global::System.Math.Sqrt((position.z - z) * (position.z - z) + ((position.x - x) * (position.x - x) + (position.y - y) * (position.y - y))) > 1E-05f)
			{
				float num = (position.z - z) / (float)global::System.Math.Sqrt((position.z - z) * (position.z - z) + ((position.x - x) * (position.x - x) + (position.y - y) * (position.y - y)));
				float num2 = (position.x - x) / (float)global::System.Math.Sqrt((position.z - z) * (position.z - z) + ((position.x - x) * (position.x - x) + (position.y - y) * (position.y - y)));
				num3 = (position.y - y) / (float)global::System.Math.Sqrt((position.z - z) * (position.z - z) + ((position.x - x) * (position.x - x) + (position.y - y) * (position.y - y)));
				num4 = num2;
				num5 = num;
			}
			else
			{
				num4 = global::UnityEngine.Vector3.zero.x;
				num3 = global::UnityEngine.Vector3.zero.y;
				num5 = global::UnityEngine.Vector3.zero.z;
			}
			float x2 = targetObjectPosition.x;
			float y2 = targetObjectPosition.y;
			float z2 = targetObjectPosition.z;
			float num7;
			float num8;
			if ((float)global::System.Math.Sqrt((z2 - (num5 * 0.6f + z2)) * (z2 - (num5 * 0.6f + z2)) + ((x2 - (num4 * 0.6f + x2)) * (x2 - (num4 * 0.6f + x2)) + (y2 - (num3 * 0.6f + y2)) * (y2 - (num3 * 0.6f + y2)))) > 1E-05f)
			{
				float num6 = (z2 - (num5 * 0.6f + z2)) / (float)global::System.Math.Sqrt((z2 - (num5 * 0.6f + z2)) * (z2 - (num5 * 0.6f + z2)) + ((x2 - (num4 * 0.6f + x2)) * (x2 - (num4 * 0.6f + x2)) + (y2 - (num3 * 0.6f + y2)) * (y2 - (num3 * 0.6f + y2))));
				num7 = (x2 - (num4 * 0.6f + x2)) / (float)global::System.Math.Sqrt((z2 - (num5 * 0.6f + z2)) * (z2 - (num5 * 0.6f + z2)) + ((x2 - (num4 * 0.6f + x2)) * (x2 - (num4 * 0.6f + x2)) + (y2 - (num3 * 0.6f + y2)) * (y2 - (num3 * 0.6f + y2))));
				num8 = num6;
			}
			else
			{
				num7 = global::UnityEngine.Vector3.zero.x;
				num8 = global::UnityEngine.Vector3.zero.z;
			}
			global::UnityEngine.Vector3 forward = _view.transform.forward;
			float num9 = global::ReSekai.Decompiler.NativeImports.acosf(num8 * forward.z + (num7 * forward.x + 0f));
			global::UnityEngine.Quaternion quaternion = global::UnityEngine.Quaternion.Euler(0f, (!(num7 * forward.z - num8 * forward.x < 0f)) ? (num9 * 57.29578f) : (-(num9 * 57.29578f)), 0f);
			global::UnityEngine.Transform transform = _view.transform;
			global::UnityEngine.Quaternion rotation = _view.transform.rotation;
			await transform.DORotateQuaternion(new global::UnityEngine.Quaternion
			{
				x = quaternion.y * rotation.z + (quaternion.w * rotation.x + quaternion.x * rotation.w) - quaternion.z * rotation.y,
				y = quaternion.z * rotation.x + (quaternion.w * rotation.y + quaternion.y * rotation.w) - quaternion.x * rotation.z,
				z = quaternion.x * rotation.y + (quaternion.w * rotation.z + quaternion.z * rotation.w) - quaternion.y * rotation.x,
				w = quaternion.w * rotation.w - quaternion.x * rotation.x - quaternion.y * rotation.y - quaternion.z * rotation.z
			}, 0.2f).SetEase(global::DG.Tweening.Ease.Linear).ToAwaiter()
				.ToUniTask(token);
		}

		private void RotatePlayerForCamera(global::System.Threading.CancellationToken token)
		{
			global::UnityEngine.Vector3 eulerAngles = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.PlayerAvatarView.transform.eulerAngles;
			global::UnityEngine.Vector3 position = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.FieldCamera.ViewCamera.transform.position;
			global::UnityEngine.Vector3 position2 = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.PlayerAvatarView.transform.position;
			PlayerAvatarView playerAvatarView = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.PlayerAvatarView;
			if (playerAvatarView is null)
			{
				throw new global::System.NullReferenceException();
			}
			float num = global::ReSekai.Decompiler.NativeImports.atan2f(position.x - position2.x, position.z - position2.z);
			playerAvatarView.transform.DORotate(new global::UnityEngine.Vector3
			{
				x = eulerAngles.x,
				y = num * 57.29578f,
				z = eulerAngles.z
			}, 0.6f).ToAwaiter(token);
		}

		private async global::Cysharp.Threading.Tasks.UniTask WaitAnimationEnd(ToolDataModel toolDataModel, global::Sekai.MysekaiSiteHarvestFixtureType fixtureType, global::System.Threading.CancellationToken cancellationToken, HarvestToolState harvestToolState = HarvestToolState.None)
		{
			await global::Cysharp.Threading.Tasks.UniTask.Delay(global::System.TimeSpan.FromSeconds(HarvestUtility.GetHarvestActionTime(toolDataModel, fixtureType, harvestToolState)), ignoreTimeScale: false, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, cancellationToken);
		}

		public void ShowBulkHarvestToolModel()
		{
			if (global::CP.GameObjectUtility.IsNull(_bulkHarvestModelObject))
			{
				_bulkHarvestModelObject = CreateBulkHarvestModel();
			}
			_bulkHarvestModelObject.SetActive(value: true);
		}

		public void HideBulkHarvestToolModel()
		{
			if (!global::CP.GameObjectUtility.IsNull(_bulkHarvestModelObject))
			{
				_bulkHarvestModelObject.SetActive(value: false);
			}
		}

		private global::UnityEngine.GameObject CreateBulkHarvestModel()
		{
			global::UnityEngine.GameObject gameObject = global::Sekai.AssetBundleUtility.LoadAsset<global::UnityEngine.GameObject>("mysekai/tool/mdl_site_tool_hammer01", "mdl_site_tool_hammer01.prefab");
			if (gameObject == null)
			{
				global::CP.LogUtility.LogError("ツールモデルのロードエラー mdl_site_tool_hammer01");
				return null;
			}
			return global::CP.GameObjectUtility.Instantiate(gameObject, _view.RightArm);
		}

		public void OnCollisionEnter(ICollisionObject mysekaiCollisionObject)
		{
			if (mysekaiCollisionObject.CollisionType != MysekaiCollisionType.Harvest)
			{
				return;
			}
			if (mysekaiCollisionObject is MysekaiAreaDropItemView)
			{
				MysekaiAreaDropItemView mysekaiAreaDropItemView = mysekaiCollisionObject as MysekaiAreaDropItemView;
				MysekaiDropItemModel mysekaiDropItemModel = HarvestObjectDataManager.Instance.GetMysekaiDropItemModel(mysekaiAreaDropItemView.UniqueId);
				if (!HarvestUserDataManager.Instance.CanCollectResource(quantity: mysekaiDropItemModel.Quantity, resourceType: mysekaiDropItemModel.ResourceTypeEnum, resourceId: mysekaiDropItemModel.ResourceId))
				{
					HarvestUtility.NoticeCollectItem(mysekaiDropItemModel);
				}
				MysekaiDropItemManager.Instance.AddDropItem(mysekaiAreaDropItemView);
			}
			else if (mysekaiCollisionObject is ISingleActionObject singleActionObject)
			{
				singleActionObject.OnCollisionEnter();
			}
			else if (mysekaiCollisionObject is IMultiActionObject multiActionObject)
			{
				multiActionObject.OnHarvestAreaEnter();
			}
		}

		public void OnCollisionExit(ICollisionObject mysekaiCollisionObject)
		{
			if (mysekaiCollisionObject != null && mysekaiCollisionObject is MysekaiAreaDropItemView)
			{
				MysekaiDropItemManager.Instance.RemoveDropItem(mysekaiCollisionObject as MysekaiAreaDropItemView);
			}
			else if (mysekaiCollisionObject is ISingleActionObject singleActionObject)
			{
				singleActionObject.OnCollisionExit();
			}
			else if (mysekaiCollisionObject is IMultiActionObject multiActionObject)
			{
				multiActionObject.OnHarvestAreaExit();
			}
		}
	}
}
