using System;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai.ContentList
{
	public class ContentListSelectTab : global::UnityEngine.MonoBehaviour
	{
		public enum TabGroupType
		{
			OutDoor,
			Floor,
			Wall,
			Preset
		}

		[global::UnityEngine.SerializeField]
		protected global::Sekai.UI.UIPartsTabGroup tabGroup;

		private TabGroupType[] _tabGroupTypes;

		public void Setup(TabGroupType[] tabGroupTypes)
		{
			_tabGroupTypes = tabGroupTypes;
			global::Sekai.UIPartsSelectorCell.ViewData[] array = new global::Sekai.UIPartsSelectorCell.ViewData[tabGroupTypes.Length];
			if (array.Length >= 1)
			{
				int num = 8;
				long num2 = 8L;
				long num3 = 0L;
				while (true)
				{
					global::Sekai.UIPartsSelectorCell.ViewData viewData = new global::Sekai.UIPartsSelectorCell.ViewData(num + -8);
					viewData.SelectBannerName = GetBannerName(_tabGroupTypes[(nint)(num2 + -8L)]);
					if (!(viewData is global::Sekai.UIPartsSelectorCell.ViewData))
					{
						break;
					}
					if ((uint)(num2 + -8L) >= (uint)array.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					array[(nint)num3] = viewData;
					if (num2 + -7L < array.Length)
					{
						num++;
						num2++;
						num3++;
						continue;
					}
					tabGroup.Setup(0, array);
					return;
				}
				throw new global::System.ArrayTypeMismatchException();
			}
			tabGroup.Setup(0, array);
		}

		private string GetBannerName(TabGroupType tabGroupType)
		{
			if ((uint)tabGroupType <= 3u)
			{
				return global::Sekai.WordingManager.Get(tabGroupType switch
				{
					TabGroupType.Preset => "WORD_PRESET", 
					TabGroupType.Wall => "WORD_WALL", 
					_ => "WORD_FLOOR", 
				});
			}
			_003CPrivateImplementationDetails_003E.ThrowSwitchExpressionException(tabGroupType);
			throw null;
		}
	}
}
