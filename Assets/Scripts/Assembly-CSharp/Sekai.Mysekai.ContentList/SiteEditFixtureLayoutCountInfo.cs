using System;
using CP;
using Sekai.UI;
using UnityEngine;
using uPalette.Generated;

namespace Sekai.Mysekai.ContentList
{
	public sealed class SiteEditFixtureLayoutCountInfo : global::UnityEngine.MonoBehaviour
	{
		private const float NORMAL_LAYOUT_MODE_POS = 32f;

		private const float JOIN_LAYOUT_MODE_POS = 170f;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _layoutInfoText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _layoutCountText;

		public void Refresh(ContentListType contentListType)
		{
			if ((uint)contentListType <= 4u)
			{
				_layoutInfoText.SetText(global::Sekai.WordingManager.Get("MSG_MYSEKAI_LAYOUT_COST"));
				int currentSiteTotalPutCost = global::Sekai.Mysekai.SiteEditModeUtility.GetCurrentSiteTotalPutCost();
				int fixturePutLimitPutCost = global::Sekai.Mysekai.SiteEditModeUtility.GetFixturePutLimitPutCost();
				_layoutCountText.SetText(FormatLayoutCountText(currentSiteTotalPutCost, fixturePutLimitPutCost));
				Show();
			}
			else
			{
				Hide();
			}
		}

		public void RefreshWithPlanning(ContentListType contentListType, int fixtureId, int colorId, int planningCount)
		{
			if ((uint)contentListType <= 4u)
			{
				_layoutInfoText.SetText(global::Sekai.WordingManager.Get("MSG_MYSEKAI_LAYOUT_COST"));
				int currentTotalPutCostIncludingPlanning = global::Sekai.Mysekai.SiteEditModeUtility.GetCurrentTotalPutCostIncludingPlanning(fixtureId, colorId, planningCount);
				int fixturePutLimitPutCost = global::Sekai.Mysekai.SiteEditModeUtility.GetFixturePutLimitPutCost();
				_layoutCountText.SetText(FormatLayoutCountText(currentTotalPutCostIncludingPlanning, fixturePutLimitPutCost));
				Show();
			}
			else
			{
				Hide();
			}
		}

		public void ChangeNormalEditModeView()
		{
			global::UnityEngine.Transform transform = gameObject.transform;
			if (transform is not null)
			{
				global::UnityEngine.RectTransform rectTransform = transform as global::UnityEngine.RectTransform;
				if (!global::CP.GameObjectUtility.IsNull(rectTransform))
				{
					global::UnityEngine.Vector2 anchoredPosition = rectTransform.anchoredPosition;
					rectTransform.anchoredPosition = new global::UnityEngine.Vector2
					{
						x = anchoredPosition.x,
						y = 32f
					};
				}
			}
			else if (!global::CP.GameObjectUtility.IsNull<global::UnityEngine.RectTransform>(null))
			{
				throw new global::System.NullReferenceException();
			}
		}

		public void ChangeJointEditModeView()
		{
			global::UnityEngine.Transform transform = gameObject.transform;
			if (transform is not null)
			{
				global::UnityEngine.RectTransform rectTransform = transform as global::UnityEngine.RectTransform;
				if (!global::CP.GameObjectUtility.IsNull(rectTransform))
				{
					global::UnityEngine.Vector2 anchoredPosition = rectTransform.anchoredPosition;
					rectTransform.anchoredPosition = new global::UnityEngine.Vector2
					{
						x = anchoredPosition.x,
						y = 170f
					};
				}
			}
			else if (!global::CP.GameObjectUtility.IsNull<global::UnityEngine.RectTransform>(null))
			{
				throw new global::System.NullReferenceException();
			}
		}

		public void Show()
		{
			gameObject.SetActive(value: true);
		}

		public void Hide()
		{
			gameObject.SetActive(value: false);
		}

		private string FormatLayoutCountText(int currentCost, int limitCost)
		{
			string format;
			object arg;
			object arg2;
			if (currentCost < limitCost)
			{
				format = global::Sekai.WordingManager.Get("FORMAT_MYSEKAI_PUT_LIMIT");
				arg = currentCost;
				arg2 = limitCost;
			}
			else
			{
				string arg3 = UnityEngine.ColorUtility.ToHtmlStringRGB(global::Sekai.PaletteUtility.GetColor(global::uPalette.Generated.ColorEntry.text_pk));
				format = global::Sekai.WordingManager.Get("FORMAT_MYSEKAI_PUT_LIMIT");
				string text = $"<color=#{arg3}>{currentCost}</color>";
				arg2 = limitCost;
				arg = text;
			}
			return string.Format(format, arg, arg2);
		}
	}
}
