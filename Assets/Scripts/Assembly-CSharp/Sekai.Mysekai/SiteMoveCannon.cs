using DG.Tweening;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class SiteMoveCannon : global::UnityEngine.MonoBehaviour
	{
		public enum CannonAnimation
		{
			Start,
			End
		}

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Animator _cannonAnimator;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _cannonObject;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.ParticleSystem _fireEffect;

		private const string CANNON_ANIMATION_NAME = "fixture_u000_site_cannon001_o";

		private void Awake()
		{
			Initialize();
		}

		private void Initialize()
		{
			_cannonAnimator.enabled = false;
			_cannonObject.SetActive(value: false);
			_fireEffect.Stop();
		}

		public void PlayAnimation(CannonAnimation animation)
		{
			if (!_cannonObject.activeSelf)
			{
				_cannonObject.SetActive(value: true);
			}
			_cannonAnimator.enabled = true;
			_cannonObject.transform.localScale = global::UnityEngine.Vector3.one;
			switch (animation)
			{
			case CannonAnimation.Start:
				_cannonAnimator.Play("fixture_u000_site_cannon001_o");
				break;
			case CannonAnimation.End:
				_cannonObject.transform.DOScale(global::UnityEngine.Vector3.zero, 0.5f).SetEase(global::DG.Tweening.Ease.InBack).OnComplete(() =>
				{
					global::UnityEngine.Object.Destroy(gameObject);
				});
				break;
			}
		}

		public void PlayEffect()
		{
			_fireEffect.Play();
		}
	}
}
