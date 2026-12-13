using System;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.Extensions;
using Sekai.Scripts;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class FixtureCharacterBehavior
	{
		private enum BehaviorType
		{
			WAIT,
			RANDOM_ACTION,
			TARGETING,
			TALKING,
			LAYOUT_EDIT
		}

		private static readonly float MIN_DELAY_TIME = 5f;

		private static readonly float MAX_DELAY_TIME = 10f;

		private static readonly int GRID_BORDER_NUM = 5;

		private readonly FixtureView _fixtureView;

		private readonly FixtureModel _fixtureModel;

		private BehaviorType _currentBehaviorType;

		private float _elapsedTime;

		private bool _isUpdating;

		private float _currentDelayTime;

		private global::System.Threading.CancellationTokenSource _cts;

		public FixtureCharacterBehavior(FixtureView fixtureView, FixtureModel fixtureModel)
		{
			_fixtureView = fixtureView;
			_fixtureModel = fixtureModel;
			_isUpdating = false;
			SetupDelayTime();
		}

		public async global::Cysharp.Threading.Tasks.UniTask StartUpdate()
		{
			if (_isUpdating)
			{
				return;
			}
			_isUpdating = true;
			global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeCreate(ref _cts);
			try
			{
				while (_isUpdating)
				{
					UpdateBehavior();
					_fixtureView.UpdateMouth();
					await global::Cysharp.Threading.Tasks.UniTask.Yield(global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, _cts.Token);
				}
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

		public void StopUpdate()
		{
			_isUpdating = false;
			global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose(ref _cts);
		}

		private void UpdateBehavior()
		{
			BehaviorType currentBehaviorType = _currentBehaviorType;
			if ((uint)currentBehaviorType <= 4u)
			{
				switch (currentBehaviorType)
				{
				case BehaviorType.LAYOUT_EDIT:
					UpdateLayoutEditBehavior();
					break;
				case BehaviorType.TALKING:
					UpdateTalkingBehavior();
					break;
				case BehaviorType.TARGETING:
					UpdateTargetingBehavior();
					break;
				case BehaviorType.RANDOM_ACTION:
					UpdateRandomActionBehavior();
					break;
				default:
					UpdateWaitBehavior();
					break;
				}
			}
		}

		private void SetupDelayTime()
		{
			_currentDelayTime = UnityEngine.Random.Range(MIN_DELAY_TIME, MAX_DELAY_TIME);
		}

		private void UpdateWaitBehavior()
		{
			if (ChangeLayoutEditBehaviorIfNeeded())
			{
				return;
			}
			FixtureView fixtureView;
			if (GetNpcTargetingSelf() != null)
			{
				fixtureView = _fixtureView;
				_currentBehaviorType = BehaviorType.TARGETING;
			}
			else
			{
				LookAtToDirection(_fixtureModel.LayoutData.Direction);
				float elapsedTime = _elapsedTime;
				float deltaTime = global::UnityEngine.Time.deltaTime;
				float currentDelayTime = _currentDelayTime;
				_elapsedTime = elapsedTime + deltaTime;
				if (!(elapsedTime + deltaTime < currentDelayTime))
				{
					if (!IsAnimationPlaying(FixtureIdleAnimationState.RANDOM_ACTION))
					{
						_fixtureView.ChangeNotTalkAnimation();
						_elapsedTime = 0f;
						SetupDelayTime();
						_currentBehaviorType = BehaviorType.RANDOM_ACTION;
					}
					return;
				}
				if (IsAnimationPlaying(FixtureIdleAnimationState.WAIT))
				{
					return;
				}
				fixtureView = _fixtureView;
			}
			fixtureView.ChangeIdleIfNeeded();
		}

		private bool IsAnimationPlaying(FixtureIdleAnimationState state)
		{
			global::Sekai.Scripts.FixtureIdleAnimationController fixtureIdleAnimationController = _fixtureView.GetFixtureIdleAnimationController();
			if (!global::CP.GameObjectUtility.IsNull(fixtureIdleAnimationController))
			{
				if (!fixtureIdleAnimationController.IsAnimation())
				{
					return false;
				}
				return _fixtureView.GetFixtureIdleAnimationState() == state;
			}
			return false;
		}

		private void UpdateRandomActionBehavior()
		{
			if (ChangeLayoutEditBehaviorIfNeeded())
			{
				return;
			}
			if (GetNpcTargetingSelf() != null)
			{
				_currentBehaviorType = BehaviorType.TARGETING;
				_elapsedTime = 0f;
				SetupDelayTime();
				_fixtureView.ChangeIdleIfNeeded();
			}
			else if (_fixtureView.GetFixtureIdleAnimationController() == null)
			{
				float elapsedTime = _elapsedTime;
				float deltaTime = global::UnityEngine.Time.deltaTime;
				float currentDelayTime = _currentDelayTime;
				_elapsedTime = elapsedTime + deltaTime;
				if (!(elapsedTime + deltaTime < currentDelayTime))
				{
					_currentBehaviorType = BehaviorType.WAIT;
					_elapsedTime = 0f;
				}
			}
			else
			{
				global::Sekai.Scripts.FixtureIdleAnimationController fixtureIdleAnimationController = _fixtureView.GetFixtureIdleAnimationController();
				if (global::CP.GameObjectUtility.IsNull(fixtureIdleAnimationController) || !fixtureIdleAnimationController.IsAnimation())
				{
					FixtureModel fixtureModel = _fixtureModel;
					_currentBehaviorType = BehaviorType.WAIT;
					LookAtToDirection(fixtureModel.LayoutData.Direction);
				}
			}
		}

		private void UpdateTargetingBehavior()
		{
			if (ChangeLayoutEditBehaviorIfNeeded())
			{
				return;
			}
			NPCAvatarPresenter npcTargetingSelf = GetNpcTargetingSelf();
			if (npcTargetingSelf != null)
			{
				if (global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.GameStateManager>.Instance.CurrentType == GameStateType.Talk)
				{
					_currentBehaviorType = BehaviorType.TALKING;
					return;
				}
				if (IsInAreaNpc(npcTargetingSelf))
				{
					if (CanChangeTalkWaitAnimation())
					{
						_fixtureView.ChangeTalkWaitAnimation();
					}
					LookAtToNpc(npcTargetingSelf);
					return;
				}
				global::Sekai.Scripts.FixtureIdleAnimationController fixtureIdleAnimationController = _fixtureView.GetFixtureIdleAnimationController();
				if (!global::CP.GameObjectUtility.IsNull(fixtureIdleAnimationController))
				{
					if (!fixtureIdleAnimationController.IsAnimation())
					{
						_fixtureView.ChangeIdleIfNeeded();
					}
				}
				else
				{
					_fixtureView.ChangeIdleIfNeeded();
				}
			}
			else
			{
				FixtureModel fixtureModel = _fixtureModel;
				_currentBehaviorType = BehaviorType.WAIT;
				FixtureLayoutData layoutData = fixtureModel.LayoutData;
				_fixtureView.LookAtToDirection(layoutData.Direction, 0.5f);
			}
		}

		private bool CanChangeTalkWaitAnimation()
		{
			global::Sekai.Scripts.FixtureIdleAnimationController fixtureIdleAnimationController = _fixtureView.GetFixtureIdleAnimationController();
			if (!global::CP.GameObjectUtility.IsNull(fixtureIdleAnimationController))
			{
				if (!fixtureIdleAnimationController.IsAnimation())
				{
					return true;
				}
				return _fixtureView.GetFixtureIdleAnimationState() != FixtureIdleAnimationState.TALK_WAIT;
			}
			return true;
		}

		private void UpdateTalkingBehavior()
		{
			if (ChangeLayoutEditBehaviorIfNeeded())
			{
				return;
			}
			if (global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.GameStateManager>.Instance.CurrentType == GameStateType.Talk)
			{
				if (_fixtureView.GetFixtureIdleAnimationState() != FixtureIdleAnimationState.TALK_WAIT)
				{
					return;
				}
				global::Sekai.Scripts.FixtureIdleAnimationController fixtureIdleAnimationController = _fixtureView.GetFixtureIdleAnimationController();
				if (!global::CP.GameObjectUtility.IsNull(fixtureIdleAnimationController))
				{
					if (!fixtureIdleAnimationController.IsAnimation())
					{
						_fixtureView.ChangeTalkWaitAnimation();
					}
				}
				else
				{
					_fixtureView.ChangeTalkWaitAnimation();
				}
			}
			else
			{
				FixtureView fixtureView = _fixtureView;
				_currentBehaviorType = BehaviorType.WAIT;
				fixtureView.ChangeIdleIfNeeded();
			}
		}

		private void UpdateLayoutEditBehavior()
		{
			if (global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.GameStateManager>.Instance.CurrentType != GameStateType.Edit)
			{
				_currentBehaviorType = BehaviorType.WAIT;
			}
		}

		private bool ChangeLayoutEditBehaviorIfNeeded()
		{
			GameStateType currentType = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.GameStateManager>.Instance.CurrentType;
			if (currentType == GameStateType.Edit)
			{
				FixtureModel fixtureModel = _fixtureModel;
				_currentBehaviorType = BehaviorType.LAYOUT_EDIT;
				FixtureLayoutData layoutData = fixtureModel.LayoutData;
				_fixtureView.ForceSetRotation(layoutData.Direction);
				_fixtureView.ChangeInitializeFixtureIdleAnimation();
			}
			return currentType == GameStateType.Edit;
		}

		private bool HasTargetingNpc()
		{
			return GetNpcTargetingSelf() != null;
		}

		private NPCAvatarPresenter GetNpcTargetingSelf()
		{
			foreach (NPCAvatarPresenter nPC in global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.NPCList)
			{
				FixtureController targetFixture = nPC.TargetFixture;
				if (targetFixture == null)
				{
					NPCAvatarAITalkData talkData = nPC.TalkData;
					if (talkData == null)
					{
						continue;
					}
					targetFixture = talkData.TargetFixture;
					if (targetFixture == null)
					{
						continue;
					}
				}
				FixtureModel model = targetFixture._model;
				MysekaiUniqueID uId = targetFixture.UId;
				FixtureModel fixtureModel = _fixtureModel;
				if (fixtureModel == null)
				{
					throw new global::System.NullReferenceException();
				}
				if (model.FixtureId != fixtureModel.FixtureId)
				{
					continue;
				}
				return nPC;
			}
			return null;
		}

		private bool IsInAreaNpc(NPCAvatarPresenter npc)
		{
			global::UnityEngine.Vector3 position = _fixtureView.Position;
			global::UnityEngine.Vector3 position2 = npc.Position;
			float x = MysekaiConstants.TILE_SIZE.x;
			float y = MysekaiConstants.TILE_SIZE.y;
			float z = MysekaiConstants.TILE_SIZE.z;
			int gRID_BORDER_NUM = GRID_BORDER_NUM;
			return !((float)global::System.Math.Sqrt((position2.z - position.z) * (position2.z - position.z) + ((position2.x - position.x) * (position2.x - position.x) + 0f)) > (float)global::System.Math.Sqrt(x * x + y * y + z * z) * (float)gRID_BORDER_NUM);
		}

		private void LookAtToNpc(NPCAvatarPresenter npc)
		{
			global::UnityEngine.Vector3 position = _fixtureView.Position;
			global::UnityEngine.Vector3 position2 = npc.Position;
			float z;
			float y;
			float x;
			if ((float)global::System.Math.Sqrt((position.z - position2.z) * (position.z - position2.z) + ((position.x - position2.x) * (position.x - position2.x) + 0f)) > 1E-05f)
			{
				float num = (position.x - position2.x) / (float)global::System.Math.Sqrt((position.z - position2.z) * (position.z - position2.z) + ((position.x - position2.x) * (position.x - position2.x) + 0f));
				float num2 = 0f / (float)global::System.Math.Sqrt((position.z - position2.z) * (position.z - position2.z) + ((position.x - position2.x) * (position.x - position2.x) + 0f));
				z = (position.z - position2.z) / (float)global::System.Math.Sqrt((position.z - position2.z) * (position.z - position2.z) + ((position.x - position2.x) * (position.x - position2.x) + 0f));
				y = num2;
				x = num;
			}
			else
			{
				x = global::UnityEngine.Vector3.zero.x;
				y = global::UnityEngine.Vector3.zero.y;
				z = global::UnityEngine.Vector3.zero.z;
			}
			_fixtureView.transform.rotation = global::UnityEngine.Quaternion.Lerp(_fixtureView.transform.rotation, global::UnityEngine.Quaternion.LookRotation(new global::UnityEngine.Vector3
			{
				x = x,
				y = y,
				z = z
			}), global::UnityEngine.Time.deltaTime * 5f);
		}

		private void LookAtToDirection(Direction direction)
		{
			global::UnityEngine.Quaternion rotation = _fixtureView.transform.rotation;
			global::UnityEngine.Vector3 vector = rotation.eulerAngles;
			global::UnityEngine.Vector3 vector2 = vector;
			global::UnityEngine.Vector3 vector3 = rotation.eulerAngles;
			global::UnityEngine.Vector3 vector4 = vector3;
			global::UnityEngine.Quaternion b = global::UnityEngine.Quaternion.Euler(vector2.x, (float)((int)direction * 90), vector4.z);
			_fixtureView.transform.rotation = global::UnityEngine.Quaternion.Lerp(rotation, b, global::UnityEngine.Time.deltaTime * 5f);
		}
	}
}
