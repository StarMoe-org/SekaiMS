using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using Sekai.Mysekai.Site;
using UnityEngine;

namespace Sekai.Mysekai
{
	public sealed class MysekaFixtureHeadUpDisplayController : global::UnityEngine.MonoBehaviour, global::System.IDisposable
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform _fixtureAttentionRoot;

		[global::UnityEngine.SerializeField]
		private FixtureAttentionHeadUpDisplay _fixtureAttentionHeadUpDisplayPrefab;

		private readonly global::System.Collections.Generic.Dictionary<global::Sekai.Mysekai.MysekaiUniqueID, global::Sekai.Mysekai.FixtureAttentionHeadUpDisplay> _convertFixtureAttentionHUDList = new global::System.Collections.Generic.Dictionary<global::Sekai.Mysekai.MysekaiUniqueID, global::Sekai.Mysekai.FixtureAttentionHeadUpDisplay>();

		public void Refresh()
		{
			if (MysekaiUtility.IsNormalGameAtOwnerMysekai())
			{
				ShowAtCurrentSite();
				RefreshConvertFixture();
			}
			else
			{
				HideAll();
			}
		}

		private void ShowAtCurrentSite()
		{
			global::Sekai.Mysekai.Site.SiteManager instance = global::Sekai.Mysekai.Site.SiteManager.Instance;
			if (instance == null)
			{
				return;
			}
			foreach (FixtureAttentionHeadUpDisplay value in _convertFixtureAttentionHUDList.Values)
			{
				value.SetupView(instance.CurrentSiteType);
			}
		}

		private void HideAll()
		{
			foreach (FixtureAttentionHeadUpDisplay value in _convertFixtureAttentionHUDList.Values)
			{
				value.Hide();
			}
		}

		private void RefreshConvertFixture()
		{
			if (global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiConvertSlotStateDetector>.Instance.HasCompleteSlot)
			{
				global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiUniqueID> list = new global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiUniqueID>();
				foreach (FixtureController systemFixture in global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetSystemFixtureList(global::Sekai.MysekaiSystemFixtureType.convert))
				{
					if (systemFixture.LocatedSiteType == global::Sekai.Mysekai.Site.SiteManager.Instance.CurrentSiteType)
					{
						list.Add(systemFixture.UId);
					}
				}
				foreach (MysekaiUniqueID item in list)
				{
					FixtureAttentionHeadUpDisplay fixtureAttentionHeadUpDisplay;
					if (_convertFixtureAttentionHUDList.TryGetValue(item, out var value))
					{
						fixtureAttentionHeadUpDisplay = value;
					}
					else
					{
						fixtureAttentionHeadUpDisplay = UnityEngine.Object.Instantiate(_fixtureAttentionHeadUpDisplayPrefab, _fixtureAttentionRoot);
						fixtureAttentionHeadUpDisplay.Setup(item);
						_convertFixtureAttentionHUDList[item] = fixtureAttentionHeadUpDisplay;
					}
					fixtureAttentionHeadUpDisplay.Refresh();
				}
				MysekaiUniqueID[] array = _convertFixtureAttentionHUDList.Keys.ToArray();
				if (array.Length < 1)
				{
					return;
				}
				long num = 0L;
				while (true)
				{
					MysekaiUniqueID mysekaiUniqueID = array[(nint)num];
					if (!list.Contains(mysekaiUniqueID))
					{
						UnityEngine.Object.Destroy(_convertFixtureAttentionHUDList[mysekaiUniqueID].gameObject);
						bool flag = _convertFixtureAttentionHUDList.Remove(mysekaiUniqueID);
					}
					if (num + 1L >= array.Length)
					{
						break;
					}
					num++;
				}
			}
			else
			{
				ClearConvertFixtureList();
			}
		}

		private void ClearConvertFixtureList()
		{
			MysekaiUniqueID[] array = _convertFixtureAttentionHUDList.Keys.ToArray();
			int num = array.Length;
			if (num >= 1)
			{
				long num2 = 0L;
				uint num3 = (uint)num;
				while (true)
				{
					if ((uint)num2 >= num3)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					global::System.Collections.Generic.Dictionary<global::Sekai.Mysekai.MysekaiUniqueID, global::Sekai.Mysekai.FixtureAttentionHeadUpDisplay> convertFixtureAttentionHUDList = _convertFixtureAttentionHUDList;
					if (convertFixtureAttentionHUDList == null)
					{
						throw new global::System.NullReferenceException();
					}
					MysekaiUniqueID key = array[(nint)num2];
					UnityEngine.Object.Destroy(convertFixtureAttentionHUDList[key].gameObject);
					bool flag = _convertFixtureAttentionHUDList.Remove(key);
					int num4 = array.Length;
					if (num2 + 1L >= num4)
					{
						break;
					}
					num2++;
					num3 = (uint)num4;
				}
				_convertFixtureAttentionHUDList.Clear();
			}
			else
			{
				_convertFixtureAttentionHUDList.Clear();
			}
		}

		public void Dispose()
		{
			ClearConvertFixtureList();
		}
	}
}
