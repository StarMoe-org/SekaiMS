using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using UnityEngine;

namespace Sekai.Mysekai.HUD
{
	[global::UnityEngine.CreateAssetMenuAttribute]
	public class GridColorProfileTable : global::UnityEngine.ScriptableObject
	{
		[global::System.SerializableAttribute]
		public class Element
		{
			[global::UnityEngine.SerializeField]
			private string _key;

			[global::UnityEngine.SerializeField]
			private string _displayName;

			[global::UnityEngine.SerializeField]
			private GridColorProfile _profile;

			public string Key => _key;

			public string DisplayName => _displayName;

			public GridColorProfile Profile => _profile;

			public Element(string displayName, string key, GridColorProfile profile)
			{
				_displayName = displayName;
				_key = key;
				_profile = profile;
			}
		}

		[global::UnityEngine.SerializeField]
		private global::System.Collections.Generic.List<global::Sekai.Mysekai.HUD.GridColorProfileTable.Element> _elements = new global::System.Collections.Generic.List<global::Sekai.Mysekai.HUD.GridColorProfileTable.Element>();

		public global::System.Collections.Generic.IReadOnlyList<global::Sekai.Mysekai.HUD.GridColorProfileTable.Element> Elements => _elements;

		public void AddNewElement(Element element)
		{
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public GridColorProfile GetGridColorProfile(string colorKey)
		{
			global::System.Collections.Generic.List<global::Sekai.Mysekai.HUD.GridColorProfileTable.Element>.Enumerator enumerator = _elements.GetEnumerator();
			GridColorProfile result;
			while (true)
			{
				bool flag;
				try
				{
					if (enumerator.MoveNext())
					{
						flag = enumerator.Current.Key == colorKey;
						goto IL_0099;
					}
				}
				catch (global::System.Exception ex)
				{
					enumerator.Dispose();
					if (ex == null)
					{
						goto IL_00e1;
					}
					throw;
				}
				enumerator.Dispose();
				goto IL_00e1;
				IL_0099:
				if (!flag)
				{
					continue;
				}
				result = enumerator.Current.Profile;
				enumerator.Dispose();
				break;
				IL_00e1:
				result = _elements[0]?.Profile;
				break;
			}
			return result;
		}
	}
}
