using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai
{
	public sealed class MysekaiGateVisitGameCharacterUnitCell : global::UnityEngine.MonoBehaviour
	{
		public class ViewData
		{
			public string Title { get; }

			public int[] VisitCharacterIdArray { get; }

			public ViewData(string title, int[] visitCharacterIdArray)
			{
				Title = title;
				VisitCharacterIdArray = visitCharacterIdArray;
			}
		}

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _titleText;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform _characterIconRoot;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsDeformationCharacterIcon _characterIconPrefab;

		public void Setup(ViewData viewData)
		{
			_titleText.SetText(viewData.Title);
			_characterIconRoot.DestroyAllChildren();
			int[] visitCharacterIdArray = viewData.VisitCharacterIdArray;
			if (visitCharacterIdArray.Length < 1)
			{
				return;
			}
			long num = 0L;
			while (true)
			{
				int characterId = visitCharacterIdArray[(nint)num];
				global::UnityEngine.Object.Instantiate(_characterIconPrefab, _characterIconRoot).CharacterId = characterId;
				if (num + 1L >= visitCharacterIdArray.Length)
				{
					break;
				}
				num++;
			}
		}
	}
}
