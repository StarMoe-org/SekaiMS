using System;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;
using UnityEngine.UI;

namespace Sekai.Scenario
{
	public class ScenarioBookMarkButton : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton bookMarkButton;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject bookMarkButtonCover;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.UI.Graphic[] bookMarkGraphics;

		public void Setup(bool enabledBookMark, bool canBookMark, bool isSettingBookMark)
		{
			global::UnityEngine.GameObject gameObject = bookMarkButtonCover;
			if (gameObject is null)
			{
				throw new global::System.NullReferenceException();
			}
			gameObject.SetActive(!enabledBookMark || !canBookMark);
			global::Sekai.UI.CustomButton customButton = bookMarkButton;
			if (customButton is null)
			{
				throw new global::System.NullReferenceException();
			}
			customButton.enabled = enabledBookMark && canBookMark && !isSettingBookMark;
			global::UnityEngine.UI.Graphic[] array = bookMarkGraphics;
			if (array.Length < 1)
			{
				return;
			}
			global::UnityEngine.Color cOLOR_BASE_PK = global::Sekai.ColorUtility.COLOR_BASE_PK;
			global::UnityEngine.Color cOLOR_BASE_DBL = global::Sekai.ColorUtility.COLOR_BASE_DBL;
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				array[(nint)num].color = ((!isSettingBookMark) ? cOLOR_BASE_DBL : cOLOR_BASE_PK);
				if (num2 + 1 >= array.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		public void SetCallback(global::System.Action callback)
		{
			bookMarkButton.RemoveAllAndAddListener(() =>
			{
				callback?.Invoke();
			});
		}
	}
}
