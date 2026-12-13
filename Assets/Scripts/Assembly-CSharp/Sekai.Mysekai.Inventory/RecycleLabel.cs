using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai.Inventory
{
	public class RecycleLabel : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _text;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage _background;

		public void Setup(bool isRecycle)
		{
			global::UnityEngine.GameObject gameObject = base.gameObject;
			if (isRecycle)
			{
				gameObject.SetActive(value: false);
				return;
			}
			gameObject.SetActive(value: true);
			_text.SetWordingText("WORD_CAN_NOT_RECYCLED");
		}
	}
}
