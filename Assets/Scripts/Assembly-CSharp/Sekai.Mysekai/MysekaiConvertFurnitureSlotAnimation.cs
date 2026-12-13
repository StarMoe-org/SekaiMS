using UnityEngine;

namespace Sekai.Mysekai
{
	[global::UnityEngine.RequireComponent(typeof(global::UnityEngine.Animator))]
	public sealed class MysekaiConvertFurnitureSlotAnimation : global::UnityEngine.MonoBehaviour
	{
		private const string STATE_NAME = "Play";

		private global::UnityEngine.Animator _animator;

		private float _animCurrentNormalizedTime;

		public void Setup()
		{
			_animator = GetComponent<global::UnityEngine.Animator>();
		}

		public void Play()
		{
			_animator.enabled = true;
			_animator.Play("Play", 0, _animCurrentNormalizedTime);
		}

		public void Pause()
		{
			float normalizedTime = _animator.GetCurrentAnimatorStateInfo(0).normalizedTime;
			global::UnityEngine.Animator animator = _animator;
			_animCurrentNormalizedTime = normalizedTime;
			animator.enabled = false;
		}
	}
}
