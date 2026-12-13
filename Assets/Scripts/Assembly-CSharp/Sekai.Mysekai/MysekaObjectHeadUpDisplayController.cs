using System;
using System.Collections.Generic;
using System.Linq;
using Sekai.Mysekai.Site;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class MysekaObjectHeadUpDisplayController : global::UnityEngine.MonoBehaviour, global::System.IDisposable
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform _objectAttentionRoot;

		[global::UnityEngine.SerializeField]
		private ObjectAttentionHeadUpDisplay _objectAttentionHeadUpDisplayPrefab;

		private readonly global::System.Collections.Generic.Dictionary<global::Sekai.Mysekai.MysekaiUniqueID, global::Sekai.Mysekai.ObjectAttentionHeadUpDisplay> _objectAttentionHUDList = new global::System.Collections.Generic.Dictionary<global::Sekai.Mysekai.MysekaiUniqueID, global::Sekai.Mysekai.ObjectAttentionHeadUpDisplay>();

		public void Refresh()
		{
			if (MysekaiUtility.IsNormalGameAtOwnerMysekai())
			{
				RefreshAttentionHUDs();
			}
			else
			{
				HideAll();
			}
		}

		public ObjectAttentionHeadUpDisplay CreateObjectAttentionIcon(MysekaiUniqueID uid, global::UnityEngine.Transform target, global::UnityEngine.Vector3 offset, global::Sekai.MysekaiSiteType siteType)
		{
			if (!_objectAttentionHUDList.TryGetValue(uid, out var _))
			{
				ObjectAttentionHeadUpDisplay objectAttentionHeadUpDisplay = UnityEngine.Object.Instantiate(_objectAttentionHeadUpDisplayPrefab, _objectAttentionRoot);
				objectAttentionHeadUpDisplay.Setup(uid, target, offset, siteType);
				_objectAttentionHUDList[uid] = objectAttentionHeadUpDisplay;
			}
			return _objectAttentionHUDList[uid];
		}

		public void RemoveObjectAttentionIcon(MysekaiUniqueID uniqueId)
		{
			if (_objectAttentionHUDList.TryGetValue(uniqueId, out var value))
			{
				value.Hide();
				UnityEngine.Object.Destroy(value.gameObject);
				bool flag = _objectAttentionHUDList.Remove(uniqueId);
			}
		}

		public void Dispose()
		{
			ClearConvertFixtureList();
		}

		private void RefreshAttentionHUDs()
		{
			global::Sekai.Mysekai.Site.SiteManager instance = global::Sekai.Mysekai.Site.SiteManager.Instance;
			if (instance == null)
			{
				return;
			}
			foreach (ObjectAttentionHeadUpDisplay value in _objectAttentionHUDList.Values)
			{
				value.SetupView(instance.CurrentSiteType);
				value.Refresh();
			}
		}

		private void HideAll()
		{
			foreach (ObjectAttentionHeadUpDisplay value in _objectAttentionHUDList.Values)
			{
				value.Hide();
			}
		}

		private void ClearConvertFixtureList()
		{
			MysekaiUniqueID[] array = _objectAttentionHUDList.Keys.ToArray();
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
					global::System.Collections.Generic.Dictionary<global::Sekai.Mysekai.MysekaiUniqueID, global::Sekai.Mysekai.ObjectAttentionHeadUpDisplay> objectAttentionHUDList = _objectAttentionHUDList;
					if (objectAttentionHUDList == null)
					{
						throw new global::System.NullReferenceException();
					}
					MysekaiUniqueID key = array[(nint)num2];
					UnityEngine.Object.Destroy(objectAttentionHUDList[key].gameObject);
					bool flag = _objectAttentionHUDList.Remove(key);
					int num4 = array.Length;
					if (num2 + 1L >= num4)
					{
						break;
					}
					num2++;
					num3 = (uint)num4;
				}
				_objectAttentionHUDList.Clear();
			}
			else
			{
				_objectAttentionHUDList.Clear();
			}
		}
	}
}
