using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai.Inventory
{
	public class DescriptionTextView : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject descriptionParent;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh descriptionText;

		public void Setup(string data)
		{
			descriptionText.SetText(data);
		}
	}
}
