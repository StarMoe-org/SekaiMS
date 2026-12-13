using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class TitleUnitList : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _title;

		public void Setup(string title)
		{
			_title.text = title;
		}
	}
}
