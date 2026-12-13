using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Beebyte.Obfuscator;
using CP;
using Cysharp.Threading.Tasks;
using ReSekai.Decompiler;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class AvatarEmoticonParticleView : global::UnityEngine.MonoBehaviour, global::System.IDisposable, IAvatarEmoticonView
	{
		[global::UnityEngine.SerializeField]
		[global::UnityEngine.TooltipAttribute("再生時に呼び出す関数のタイプ\nPlaySE:SEを再生、カンマ区切りでランダムなSEを再生\nStopSE:PlaySEで再生したSEを停止\nFadePlaySE:SEをフェード付きで再生\nFadeSEVolume:SEのボリュームをフェード\nFadeStopSE:SEをフェード付きで停止")]
		private AvatarEmoticonLabelType _labelType;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.TooltipAttribute("再生時に呼び出す関数に渡す文字列\nPlaySE:cueName, cueName,\nStopSE:入れても何もしない\nFadePlaySE:cueName, fadeTime, 音量\nFadeSEVolume:fadeTime, 音量\nFadeStopSE:fadeTime")]
		private string _input;

		private const float DESTROY_DELAY_TIME = 1f;

		[global::UnityEngine.SerializeField]
		private AvatarEmoticonRootType _avatarEmoticonRootType;

		[global::UnityEngine.SerializeField]
		private bool _keepPosition;

		private bool _isDestroyed;

		private global::UnityEngine.Camera _camera;

		private global::UnityEngine.GameObject _rootGameObject;

		private global::System.Collections.Generic.List<global::UnityEngine.ParticleSystem> _particleSystems = new global::System.Collections.Generic.List<global::UnityEngine.ParticleSystem>();

		private global::Sekai.AnimationClipSoundEvent _animationClipSoundEvent;

		private bool _isPlaySe = true;

		private uint _seId;

		public bool IsDestroyed => _isDestroyed;

		public AvatarEmoticonViewType AvatarEmoticonViewType => AvatarEmoticonViewType.Particle;

		public AvatarEmoticonRootType AvatarEmoticonRootType => _avatarEmoticonRootType;

		public string Name => name;

		public void Setup(global::UnityEngine.GameObject rootGameObject, global::UnityEngine.Camera camera = null, bool isPlaySe = true)
		{
			_particleSystems = GetComponentsInChildren<global::UnityEngine.ParticleSystem>().ToList();
			_camera = ((camera == null) ? global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.FieldCamera.ViewCamera : camera);
			_rootGameObject = rootGameObject;
			_particleSystems.ForEach((global::UnityEngine.ParticleSystem particleSystem) =>
			{
				particleSystem.Play();
			});
			_isPlaySe = isPlaySe;
			SetupPlayLabel();
			SetupAnimationClipSoundEvent();
		}

		private void SetupPlayLabel()
		{
			AvatarEmoticonLabelType labelType = _labelType;
			if ((uint)labelType <= 4u)
			{
				switch (labelType)
				{
				case AvatarEmoticonLabelType.FadeStopSE:
					FadeStopSe(_input);
					break;
				case AvatarEmoticonLabelType.FadeSEVolume:
					FadeSeVolume(_input);
					break;
				case AvatarEmoticonLabelType.FadePlaySE:
					FadePlaySe(_input);
					break;
				case AvatarEmoticonLabelType.StopSE:
					StopSe();
					break;
				default:
					PlaySe(_input);
					break;
				}
			}
		}

		private void SetupAnimationClipSoundEvent()
		{
			_animationClipSoundEvent = GetComponentInChildren<global::Sekai.AnimationClipSoundEvent>();
			if (!(_animationClipSoundEvent == null))
			{
				_animationClipSoundEvent.OnPlaySeAction = PlaySe;
				_animationClipSoundEvent.OnStopSeAction = StopSe;
				_animationClipSoundEvent.OnFadePlaySeAction = FadePlaySe;
				_animationClipSoundEvent.OnFadeSeVolumeAction = FadeSeVolume;
				_animationClipSoundEvent.OnFadeStopSeAction = FadeStopSe;
			}
		}

		private void Update()
		{
			if (_camera == null || !_keepPosition)
			{
				return;
			}
			global::UnityEngine.Vector3 position = _camera.transform.position;
			global::UnityEngine.Vector3 position2 = _rootGameObject.transform.position;
			global::UnityEngine.Vector3 forward = _rootGameObject.transform.forward;
			float num;
			if ((float)global::System.Math.Sqrt(((position.z - position2.z) * (position.z - position2.z) + ((position.x - position2.x) * (position.x - position2.x) + 0f)) * (forward.z * forward.z + (forward.x * forward.x + 0f))) < 1E-15f)
			{
				num = 0f;
			}
			else
			{
				float num7;
				if (!(((position.z - position2.z) * forward.z + ((position.x - position2.x) * forward.x + 0f)) / (float)global::System.Math.Sqrt(((position.z - position2.z) * (position.z - position2.z) + ((position.x - position2.x) * (position.x - position2.x) + 0f)) * (forward.z * forward.z + (forward.x * forward.x + 0f))) < -1f))
				{
					float num2 = ((position.z - position2.z) * forward.z + ((position.x - position2.x) * forward.x + 0f)) / (float)global::System.Math.Sqrt(((position.z - position2.z) * (position.z - position2.z) + ((position.x - position2.x) * (position.x - position2.x) + 0f)) * (forward.z * forward.z + (forward.x * forward.x + 0f)));
					float num3 = 1f;
					float num4 = num2;
					uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
					uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
					num7 = ((num4 == num3) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | num6)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : ((!(num4 < num3)) ? num3 : num4))))));
				}
				else
				{
					num7 = -1f;
				}
				num = (float)global::ReSekai.Decompiler.NativeImports.acos(num7) * 57.29578f;
			}
			transform.localRotation = global::UnityEngine.Quaternion.Euler(new global::UnityEngine.Vector3
			{
				x = ((!((position.x - position2.x) * forward.z - (position.z - position2.z) * forward.x < 0f)) ? num : (-num)) * (-(float)3.141592653589793 / 180f)
			} * 57.29578f);
		}

		public async global::Cysharp.Threading.Tasks.UniTask DestroyGameObject(global::System.Threading.CancellationToken ct)
		{
			if (!_isDestroyed)
			{
				_isDestroyed = true;
				_particleSystems.ForEach((global::UnityEngine.ParticleSystem particle) =>
				{
					particle.Stop();
				});
				await WaitAndDelete(ct);
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask WaitAndDelete(global::System.Threading.CancellationToken ct)
		{
			await global::Cysharp.Threading.Tasks.UniTask.Delay(1000, ignoreTimeScale: false, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, ct);
			StopSe();
			UnityEngine.Object.Destroy(gameObject);
		}

		public void Dispose()
		{
			DisposeAsync(this.GetCancellationTokenOnDestroy()).Forget();
		}

		public async global::Cysharp.Threading.Tasks.UniTask DisposeAsync(global::System.Threading.CancellationToken ct)
		{
			await DestroyGameObject(ct);
		}

		public void DisposeImmediate()
		{
			if (!_isDestroyed)
			{
				_isDestroyed = true;
				_particleSystems.ForEach((global::UnityEngine.ParticleSystem particle) =>
				{
					particle.Stop();
				});
				StopSe();
				UnityEngine.Object.Destroy(gameObject);
			}
		}

		public void SetEmoticonRootType(AvatarEmoticonRootType emoticonRootType)
		{
			_avatarEmoticonRootType = emoticonRootType;
		}

		public void SetIsPlaySe(bool isPlaySe)
		{
			_isPlaySe = isPlaySe;
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void PlaySe(string input)
		{
			if (!string.IsNullOrEmpty(input) && _isPlaySe)
			{
				_seId = global::Sekai.SoundUtility.PlayRandomSe3d(input, ((!global::CP.GameObjectUtility.IsNull(_rootGameObject)) ? _rootGameObject.transform : transform).position);
			}
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void StopSe()
		{
			if (_isPlaySe)
			{
				global::Sekai.SoundUtility.StopSe(_seId);
			}
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void FadePlaySe(string input)
		{
			if (_isPlaySe)
			{
				global::Sekai.SoundUtility.FadePlaySe(input);
			}
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void FadeSeVolume(string input)
		{
			if (_isPlaySe)
			{
				global::Sekai.SoundUtility.FadeSeVolume(input);
			}
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void FadeStopSe(string input)
		{
			if (_isPlaySe)
			{
				global::Sekai.SoundUtility.FadeStopSe(input);
			}
		}
	}
}
