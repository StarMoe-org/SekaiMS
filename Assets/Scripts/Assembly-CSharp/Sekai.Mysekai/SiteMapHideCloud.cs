using System;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class SiteMapHideCloud : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _button;

		public void SetupCloud(global::System.Action action)
		{
			_button.RemoveAllAndAddListener(() =>
			{
				action?.Invoke();
			});
		}
	}
}
