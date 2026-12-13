using System;
using UnityEngine;

namespace Sekai.Mysekai
{
	[global::UnityEngine.ExecuteAlways]
	public sealed class OnGuiCallbackHandler : global::UnityEngine.MonoBehaviour
	{
		public global::System.Action OnGuiAction { get; set; }

		public static OnGuiCallbackHandler Create()
		{
			global::UnityEngine.GameObject gameObject = new global::UnityEngine.GameObject("OnGuiCallbackHandler");
			gameObject.hideFlags = global::UnityEngine.HideFlags.HideAndDontSave;
			return gameObject.AddComponent<OnGuiCallbackHandler>();
		}

		public void Destroy()
		{
			UnityEngine.Object.DestroyImmediate(gameObject);
		}

		private void OnGUI()
		{
			OnGuiAction?.Invoke();
		}
	}
}
