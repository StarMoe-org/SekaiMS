using CP;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class AudioSourceRepeater : global::UnityEngine.MonoBehaviour
	{
		private string _seName;

		public void Initialize(string seName)
		{
			_seName = seName;
			InvokeRepeating("PlaySound", 0f, 2f);
		}

		private void PlaySound()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.Play3DSE(_seName, global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.FieldCamera.Model.Listener, transform.position);
		}

		private void OnDestroy()
		{
			CancelInvoke("PlaySound");
		}
	}
}
