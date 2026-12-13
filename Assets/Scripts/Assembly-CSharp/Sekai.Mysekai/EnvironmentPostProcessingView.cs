using CP;
using UnityEngine;
using UnityEngine.Rendering;

namespace Sekai.Mysekai
{
	public class EnvironmentPostProcessingView : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Rendering.Volume _volume;

		private bool _isErrorLog;

		private global::UnityEngine.Rendering.VolumeProfile Profile
		{
			get
			{
				return SiteEnvironmentViewModel.Instance.CurrentPostProcessingProfile;
			}
			set
			{
				SiteEnvironmentViewModel.Instance.CurrentPostProcessingProfile = value;
			}
		}

		public bool GetOrAddComponent<T>(out T component) where T : global::UnityEngine.Rendering.VolumeComponent
		{
			if (Profile == null)
			{
				component = null;
				return false;
			}
			if (!Profile.Has<T>())
			{
				T val = Profile.Add<T>();
			}
			return Profile.TryGet<T>(out component);
		}

		public void SetProfile(global::UnityEngine.Rendering.VolumeProfile profile)
		{
			if (_volume == null)
			{
				global::CP.LogUtility.LogError("Volume が null です");
				return;
			}
			Profile = profile;
			_volume.profile = profile;
		}

		public void Clear()
		{
			_volume.profile = null;
		}
	}
}
