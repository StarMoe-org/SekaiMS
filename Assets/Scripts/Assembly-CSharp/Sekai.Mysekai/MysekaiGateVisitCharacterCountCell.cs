using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai
{
	public sealed class MysekaiGateVisitCharacterCountCell : global::UnityEngine.MonoBehaviour
	{
		public class ViewData
		{
			public string Level { get; }

			public string VisitCharacterCount { get; }

			public ViewData(string level, string visitCharacterCount)
			{
				Level = level;
				VisitCharacterCount = visitCharacterCount;
			}
		}

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _levelText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _visitCharacterCountText;

		public void Setup(ViewData viewData)
		{
			_levelText.SetText(viewData.Level);
			_visitCharacterCountText.SetText(viewData.VisitCharacterCount);
		}
	}
}
