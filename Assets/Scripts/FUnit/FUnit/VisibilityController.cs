using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace FUnit
{
	public class VisibilityController : global::UnityEngine.MonoBehaviour
	{
		[global::System.SerializableAttribute]
		public class ObjectSet
		{
			public readonly string name;

			public readonly string group;

			public readonly global::UnityEngine.Transform[] objects;

			public ObjectSet(string name, string group, global::System.Collections.Generic.IList<global::UnityEngine.Transform> objects)
			{
				this.name = name;
				this.group = group;
				this.objects = objects.ToArray();
			}

			public bool IsVisible()
			{
				global::UnityEngine.Transform[] array = objects;
				if (array.Length != 0)
				{
					return array[0].gameObject.activeInHierarchy;
				}
				return false;
			}

			public void SetVisible(bool shouldShow)
			{
				global::UnityEngine.Transform[] array = objects;
				if (array.Length < 1)
				{
					return;
				}
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					array[(nint)num].gameObject.SetActive(shouldShow);
					if (num2 + 1 >= array.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
			}
		}

		public ObjectSet[] objectSets;

		private global::System.Collections.Generic.Dictionary<string, global::FUnit.VisibilityController.ObjectSet> setMap;

		private string[] groups;

		public global::System.Collections.Generic.IList<string> GetGroupList()
		{
			string[] array = groups;
			if (array == null)
			{
				BuildGroupList();
				array = groups;
			}
			return array;
		}

		public global::System.Collections.Generic.IList<global::FUnit.VisibilityController.ObjectSet> GetSetsInGroup(string groupName)
		{
			return objectSets.Where((ObjectSet objSet) => objSet.group == groupName).ToArray();
		}

		public void SetObjectSetVisible(string setName, bool shouldShow)
		{
			global::System.Collections.Generic.Dictionary<string, global::FUnit.VisibilityController.ObjectSet> dictionary = setMap;
			if (dictionary != null)
			{
				if (dictionary.Count == 0)
				{
					BuildMap();
				}
			}
			else
			{
				BuildMap();
			}
			if (setMap.TryGetValue(setName, out var value))
			{
				value.SetVisible(shouldShow);
			}
		}

		private void BuildGroupList()
		{
			global::System.Collections.Generic.Dictionary<string, int> dictionary = new global::System.Collections.Generic.Dictionary<string, int>();
			ObjectSet[] array = objectSets;
			if (array.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					dictionary[array[(nint)num].group] = 1;
					if (num2 + 1 >= array.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
			}
			groups = new string[dictionary.Keys.Count];
			dictionary.Keys.CopyTo(groups, 0);
		}

		private void BuildMap()
		{
			BuildGroupList();
			if (objectSets == null)
			{
				objectSets = global::System.Array.Empty<ObjectSet>();
			}
			setMap = new global::System.Collections.Generic.Dictionary<string, global::FUnit.VisibilityController.ObjectSet>();
			ObjectSet[] array = objectSets;
			if (array.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				ObjectSet objectSet = array[(nint)num];
				setMap[objectSet.name] = objectSet;
				if (num2 + 1 >= array.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		private void Start()
		{
			BuildMap();
		}
	}
}
