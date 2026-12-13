using System;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using ReSekai.Decompiler;
using UnityEngine;
using UnityEngine.AI;

namespace Sekai.Mysekai
{
	public class MysekaiAreaTreasureBoxView : HarvestBaseView, ISingleActionObject, ISectorCollisionObject, ICollisionObject
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.ParticleSystem _treasureBoxNormalCutEffect;

		private global::UnityEngine.Vector3 _createPosition;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Animator _treasureBoxAnimator;

		[global::UnityEngine.SerializeField]
		private float _angle;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.AI.NavMeshObstacle _treasureBoxLidNavMeshObstacle;

		private readonly global::System.Threading.CancellationTokenSource _cancellationTokenSource = new global::System.Threading.CancellationTokenSource();

		private static readonly int Open = global::UnityEngine.Animator.StringToHash("open");

		private static readonly int Opened = global::UnityEngine.Animator.StringToHash("opened");

		public float Angle
		{
			get
			{
				return _angle;
			}
			set
			{
				_angle = value;
			}
		}

		public override async global::Cysharp.Threading.Tasks.UniTask OnPlayerActionStart(float animationSpeed)
		{
			_treasureBoxAnimator.speed = animationSpeed;
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("se_spawn_tresure_open");
		}

		public override async global::Cysharp.Threading.Tasks.UniTask ChangeAfterObject()
		{
			_treasureBoxLidNavMeshObstacle.enabled = true;
			await global::Cysharp.Threading.Tasks.UniTask.Delay(global::System.TimeSpan.FromSeconds(2.0), ignoreTimeScale: false, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, _cancellationTokenSource.Token).SuppressCancellationThrow();
			_treasureBoxNormalCutEffect.Stop();
		}

		public override void ForceChangeAfterObject()
		{
			_treasureBoxAnimator.SetBool(Opened, value: true);
			_treasureBoxLidNavMeshObstacle.enabled = true;
		}

		public void PlayDamageEffect()
		{
			if (!(transform == null))
			{
				_treasureBoxNormalCutEffect.Play();
				_treasureBoxAnimator.SetBool(Open, value: true);
			}
		}

		public void PlaySE()
		{
		}

		public void BoostOrEnhanceStaminaDamageEffect()
		{
		}

		public void OnCollisionEnter()
		{
		}

		public void OnCollisionExit()
		{
		}

		public async global::Cysharp.Threading.Tasks.UniTask PostStartAction()
		{
			global::UnityEngine.Vector3 position = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.Position;
			global::UnityEngine.Vector3 position2 = transform.position;
			float x;
			float y;
			if ((float)global::System.Math.Sqrt((position.z - position2.z) * (position.z - position2.z) + ((position.x - position2.x) * (position.x - position2.x) + 0f)) > 1E-05f)
			{
				float num = (position.x - position2.x) / (float)global::System.Math.Sqrt((position.z - position2.z) * (position.z - position2.z) + ((position.x - position2.x) * (position.x - position2.x) + 0f));
				x = (position.z - position2.z) / (float)global::System.Math.Sqrt((position.z - position2.z) * (position.z - position2.z) + ((position.x - position2.x) * (position.x - position2.x) + 0f));
				y = num;
			}
			else
			{
				y = global::UnityEngine.Vector3.zero.x;
				x = global::UnityEngine.Vector3.zero.z;
			}
			float num2 = global::ReSekai.Decompiler.NativeImports.atan2f(y, x);
			global::UnityEngine.Vector3 eulerAngles = transform.eulerAngles;
			float y2;
			if (!(num2 * 57.29578f + 180f < eulerAngles.y))
			{
				y2 = num2 * 57.29578f + 180f;
			}
			else
			{
				float num3 = num2 * 57.29578f + 180f;
				while (num3 + 360f < eulerAngles.y)
				{
					num3 += 360f;
				}
				y2 = num3 + 360f;
			}
			await transform.DORotate(new global::UnityEngine.Vector3
			{
				y = y2
			}, 0.2f).ToAwaiter();
		}

		public override void Dispose()
		{
			global::System.Threading.CancellationTokenSource cancellationTokenSource = _cancellationTokenSource;
			if (cancellationTokenSource != null)
			{
				cancellationTokenSource.Cancel();
				_cancellationTokenSource?.Dispose();
			}
		}
	}
}
