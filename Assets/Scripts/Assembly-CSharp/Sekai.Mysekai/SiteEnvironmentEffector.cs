using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Sekai.Mysekai
{
	[global::UnityEngine.ExecuteInEditMode]
	public class SiteEnvironmentEffector : global::UnityEngine.MonoBehaviour
	{
		public enum RotationType
		{
			Normal,
			Fix
		}

		[global::UnityEngine.SerializeField]
		private float _timeUntilDestroy = 2f;

		[global::UnityEngine.SerializeField]
		private RotationType _initializeRotateType;

		private global::UnityEngine.ParticleSystem[] _particleSystems;

		private RotationType _rotationType;

		public void Setup(RotationType rotationType = RotationType.Normal)
		{
			_particleSystems = GetComponentsInChildren<global::UnityEngine.ParticleSystem>();
			_rotationType = rotationType;
			if (rotationType == RotationType.Fix && transform.parent == null)
			{
				_rotationType = RotationType.Normal;
			}
		}

		public void Setup()
		{
			_particleSystems = GetComponentsInChildren<global::UnityEngine.ParticleSystem>();
			if ((_rotationType = _initializeRotateType) == RotationType.Fix && transform.parent == null)
			{
				_rotationType = RotationType.Normal;
			}
		}

		public void Play()
		{
			global::UnityEngine.ParticleSystem[] particleSystems = _particleSystems;
			if (particleSystems == null || particleSystems.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				particleSystems[(nint)num].Play();
				if (num2 + 1 >= particleSystems.Length)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		public void Stop(bool immediate = false)
		{
			global::UnityEngine.ParticleSystem[] particleSystems = _particleSystems;
			if (particleSystems == null)
			{
				return;
			}
			if (particleSystems.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					particleSystems[(nint)num].Stop();
					if (num2 + 1 >= particleSystems.Length)
					{
						break;
					}
					num++;
					num2++;
				}
			}
			if (immediate)
			{
				global::UnityEngine.Object.Destroy(gameObject);
			}
			else
			{
				DestroyOnTime().Forget();
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask DestroyOnTime()
		{
			float time = 0f;
			float num;
			float timeUntilDestroy;
			while (true)
			{
				bool flag = IsActiveParticle();
				num = time;
				if (!flag)
				{
					timeUntilDestroy = _timeUntilDestroy;
					break;
				}
				float deltaTime = global::UnityEngine.Time.deltaTime;
				time = num + deltaTime;
				timeUntilDestroy = _timeUntilDestroy;
				if (num + deltaTime >= timeUntilDestroy)
				{
					num += deltaTime;
					break;
				}
				await global::Cysharp.Threading.Tasks.UniTask.Yield();
			}
			if (num < timeUntilDestroy)
			{
				int millisecondsDelay;
				if (timeUntilDestroy - num == float.PositiveInfinity)
				{
					millisecondsDelay = 0;
				}
				else
				{
					float num2 = timeUntilDestroy - num;
					millisecondsDelay = ((num2 == num2) ? ((!(num2 < 2.1474836E+09f)) ? int.MaxValue : ((num2 > -2.1474836E+09f) ? ((int)num2) : int.MinValue)) : 0) * 1000;
				}
				await global::Cysharp.Threading.Tasks.UniTask.Delay(millisecondsDelay);
			}
			if (!(this == null) && !(gameObject == null))
			{
				global::UnityEngine.Object.Destroy(gameObject);
			}
		}

		private bool IsActiveParticle()
		{
			global::UnityEngine.ParticleSystem[] particleSystems = _particleSystems;
			int num = particleSystems.Length;
			if (num < 1)
			{
				return num > 0;
			}
			bool result = num > 0;
			long num2 = 0L;
			int num3;
			while (true)
			{
				global::UnityEngine.ParticleSystem particleSystem = particleSystems[(nint)num2];
				if (particleSystem != null && particleSystem.isPlaying)
				{
					return result;
				}
				num3 = particleSystems.Length;
				if (num2 + 1L >= num3)
				{
					break;
				}
				long num4 = num2 + 1L;
				result = num2 + 1L < num3;
				num2 = num4;
			}
			return num2 + 1L < num3;
		}

		private void Update()
		{
			if (_rotationType == RotationType.Fix)
			{
				transform.localRotation = global::UnityEngine.Quaternion.Inverse(transform.parent.rotation);
			}
		}
	}
}
