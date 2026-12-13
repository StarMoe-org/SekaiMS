using System.Threading;
using Beebyte.Obfuscator;
using CP;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Sekai.Mysekai
{
	[global::UnityEngine.ExecuteInEditMode]
	public class AvatarEmoticonSpriteView : global::UnityEngine.MonoBehaviour, IAvatarEmoticonView
	{
		[global::UnityEngine.SerializeField]
		[global::UnityEngine.TooltipAttribute("再生時に呼び出す関数のタイプ\nPlaySE:SEを再生、カンマ区切りでランダムなSEを再生\nStopSE:PlaySEで再生したSEを停止\nFadePlaySE:SEをフェード付きで再生\nFadeSEVolume:SEのボリュームをフェード\nFadeStopSE:SEをフェード付きで停止")]
		private AvatarEmoticonLabelType _labelType;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.TooltipAttribute("再生時に呼び出す関数に渡す文字列\nPlaySE:cueName, cueName,\nStopSE:入れても何もしない\nFadePlaySE:cueName, fadeTime, 音量\nFadeSEVolume:fadeTime, 音量\nFadeStopSE:fadeTime")]
		private string _input;

		private const float DESTROY_DELAY_TIME = 1f;

		private const string LOOP_END_FLAG_NAME = "LOOP_END_FLAG";

		private static readonly int LoopEndFlag = global::UnityEngine.Animator.StringToHash("LOOP_END_FLAG");

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Animator _animator;

		private bool _isDestroyed;

		private global::Sekai.AnimationClipSoundEvent _animationClipSoundEvent;

		private bool _isPlaySe = true;

		private uint _seId;

		public global::UnityEngine.Transform TargetTransform { get; private set; }

		public bool IsDestroyed => _isDestroyed;

		public AvatarEmoticonViewType AvatarEmoticonViewType => AvatarEmoticonViewType.Sprite;

		public string Name => name;

		public void Setup(global::UnityEngine.GameObject rootGameObject, global::UnityEngine.Camera targetCamera, bool isPlaySE)
		{
			transform.SetParent(rootGameObject.transform, worldPositionStays: false);
			transform.localPosition = global::UnityEngine.Vector3.zero;
			_isPlaySe = isPlaySE;
			SetupPlayLabel();
			SetupAnimationClipSoundEvent();
			TargetTransform = ((targetCamera == null) ? global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.FieldCamera.ViewCamera : targetCamera).gameObject.transform;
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

		private async global::Cysharp.Threading.Tasks.UniTask EndAsync(global::System.Threading.CancellationToken ct)
		{
			if (_isDestroyed || _animator == null)
			{
				return;
			}
			_animator.SetBool(LoopEndFlag, value: true);
			await global::Cysharp.Threading.Tasks.UniTask.Yield(ct);
			if (!(_animator == null) && !(_animator.gameObject == null))
			{
				float length = _animator.GetCurrentAnimatorStateInfo(0).length;
				int millisecondsDelay;
				if (length == float.PositiveInfinity)
				{
					millisecondsDelay = 0;
				}
				else
				{
					float num = length;
					millisecondsDelay = ((num == num) ? ((!(num < 2.1474836E+09f)) ? int.MaxValue : ((num > -2.1474836E+09f) ? ((int)num) : int.MinValue)) : 0) * 1000;
				}
				await global::Cysharp.Threading.Tasks.UniTask.Delay(millisecondsDelay, ignoreTimeScale: false, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, ct);
			}
		}

		public async global::Cysharp.Threading.Tasks.UniTask DisposeAsync(global::System.Threading.CancellationToken ct)
		{
			await DestroyGameObject(ct);
		}

		public void DisposeImmediate()
		{
			if (!_isDestroyed && !global::CP.GameObjectUtility.IsNull(gameObject))
			{
				StopSe();
				global::UnityEngine.Object.Destroy(gameObject);
				_isDestroyed = true;
			}
		}

		public async global::Cysharp.Threading.Tasks.UniTask DestroyGameObject(global::System.Threading.CancellationToken ct)
		{
			if (!_isDestroyed)
			{
				await WaitAndDelete(default);
				_isDestroyed = true;
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask WaitAndDelete(global::System.Threading.CancellationToken ct)
		{
			if (!_isDestroyed && !global::CP.GameObjectUtility.IsNull(gameObject))
			{
				StopSe();
				await EndAsync(this.GetCancellationTokenOnDestroy());
				global::UnityEngine.Object.Destroy(gameObject);
			}
		}

		private void Update()
		{
			if (!global::CP.GameObjectUtility.IsNull(TargetTransform))
			{
				LookAt(TargetTransform.position);
			}
		}

		private void LookAt(global::UnityEngine.Vector3 target)
		{
			global::UnityEngine.Vector3 position = base.transform.position;
			global::UnityEngine.Transform transform = base.transform;
			global::UnityEngine.Vector3 position2 = base.transform.position;
			transform.rotation = global::UnityEngine.Quaternion.LookRotation(new global::UnityEngine.Vector3
			{
				x = position2.x - (target.x + target.x - position.x),
				y = position2.y - (target.y + target.y - position.y),
				z = position2.z - (target.z + target.z - position.z)
			});
		}

		public void Dispose()
		{
			DisposeAsync(this.GetCancellationTokenOnDestroy()).Forget();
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
				_seId = global::Sekai.SoundUtility.PlayRandomSe3d(input, transform.position);
			}
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void PlaySe3d(string input, global::UnityEngine.Vector3 position)
		{
			if (!string.IsNullOrEmpty(input) && _isPlaySe)
			{
				_seId = global::Sekai.SoundUtility.PlayRandomSe3d(input, position);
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
			if (!string.IsNullOrEmpty(input) && _isPlaySe)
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
