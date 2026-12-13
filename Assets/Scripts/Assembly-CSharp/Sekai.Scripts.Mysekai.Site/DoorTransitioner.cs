using System;
using CP;
using UnityEngine;

namespace Sekai.Scripts.Mysekai.Site
{
	public class DoorTransitioner : global::UnityEngine.MonoBehaviour
	{
		private const float ROTATE_ANGLE_TO = -90f;

		private const float ROTATE_ANGLE_FROM = 50f;

		private const float ROTATE_DURING = 1f;

		private const float TARGET_SCALE = 0.75f;

		private const float START_SCALE = 15f;

		[global::UnityEngine.SerializeField]
		private SiteWipeController _siteWipeController;

		[global::UnityEngine.SerializeField]
		private global::Sekai.TweenRotation _tweenRotation;

		private global::System.Action _onFinished;

		private void Awake()
		{
			Initialized();
		}

		private void EnableWipe(bool isEnable)
		{
			_siteWipeController.gameObject.SetActive(isEnable);
		}

		public void Initialized()
		{
			_siteWipeController.gameObject.SetActive(value: false);
		}

		private void InitComponent()
		{
			_siteWipeController.gameObject.SetActive(value: true);
		}

		public void FadeIn(global::UnityEngine.Vector3 position, global::System.Action onFinished)
		{
			transform.SetAsLastSibling();
			_onFinished = onFinished;
			InitComponent();
			_siteWipeController.FadeIn(onFinished: OnFinishedFadeIn, duration: 1f, position: new global::UnityEngine.Vector2
			{
				x = position.x,
				y = position.y
			}, targetScale: 0.75f, currentScale: 15f);
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("se_transition_start");
		}

		public void FadeOut(global::UnityEngine.Vector3 position, global::System.Action onFinished)
		{
			transform.SetAsLastSibling();
			_onFinished = onFinished;
			InitComponent();
			_siteWipeController.FadeOut(onFinished: OnFinishedFadeOut, duration: 1f, position: new global::UnityEngine.Vector2
			{
				x = position.x,
				y = position.y
			}, targetScale: 15f, currentScale: 0.75f);
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("se_transition_end");
		}

		private void OnFinishedFadeIn()
		{
			_siteWipeController.gameObject.SetActive(value: false);
			global::CP.SystemUtility.SafeCallback(_onFinished);
		}

		private void OnFinishedFadeOut()
		{
			global::CP.SystemUtility.SafeCallback(_onFinished);
		}
	}
}
