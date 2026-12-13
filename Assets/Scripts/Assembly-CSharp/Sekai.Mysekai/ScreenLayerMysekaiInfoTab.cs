using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai
{
	public sealed class ScreenLayerMysekaiInfoTab : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomToggle _toggle;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage _offImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage _onImage;

		public void Setup()
		{
			global::Sekai.UI.CustomToggle toggle = _toggle;
			_offImage.SetActive(!toggle.isOn);
			global::Sekai.UI.CustomToggle toggle2 = _toggle;
			_onImage.SetActive(toggle2.isOn);
		}
	}
}
