using System;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai
{
	[global::UnityEngine.RequireComponent(typeof(global::Sekai.UI.CustomButton))]
	public class MysekaiCustomButton : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _button;

		public global::Sekai.UI.CustomButton Button => _button;

		public void SetActive(bool isActive)
		{
			_button.gameObject.SetActive(isActive);
		}

		public void RemoveAllAndAddListener(global::System.Action action)
		{
			_button.RemoveAllAndAddListener(action);
		}
	}
}
