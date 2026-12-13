using System;
using System.Collections.Generic;
using UnityEngine;

namespace FUnit.Kisekae
{
	[global::System.SerializableAttribute]
	[global::UnityEngine.CreateAssetMenuAttribute(menuName = "FlightUnit/Kisekae/MultiTransformRecordSet")]
	public class MultiTransformRecordSet : global::UnityEngine.ScriptableObject
	{
		[global::UnityEngine.TooltipAttribute("各キャラのトランスフォーム情報")]
		[global::UnityEngine.SerializeField]
		private global::System.Collections.Generic.List<global::FUnit.Kisekae.TransformRecordSet> transformRecordSets;

		private const global::System.StringComparison NameComparison = global::System.StringComparison.OrdinalIgnoreCase;

		public int Count => transformRecordSets?.Count ?? 0;

		public global::System.Collections.Generic.List<global::FUnit.Kisekae.TransformRecordSet> TransformRecordSets => transformRecordSets;

		public global::System.Collections.Generic.IList<string> GetSetNames()
		{
			global::System.Collections.Generic.List<global::FUnit.Kisekae.TransformRecordSet> list = transformRecordSets;
			if (list != null)
			{
				global::System.Collections.Generic.HashSet<string> hashSet = new global::System.Collections.Generic.HashSet<string>(list.Count, global::System.StringComparer.OrdinalIgnoreCase);
				foreach (TransformRecordSet transformRecordSet in transformRecordSets)
				{
					if (transformRecordSet != null)
					{
						bool flag = hashSet.Add(transformRecordSet.name);
					}
				}
				return new global::System.Collections.Generic.List<string>(hashSet);
			}
			return global::System.Array.Empty<string>();
		}

		public void SetTransformRecordSets(global::System.Collections.Generic.IList<global::FUnit.Kisekae.TransformRecordSet> newSets)
		{
			transformRecordSets = CleanSets(newSets);
		}

		public void AssignSet(TransformRecordSet set)
		{
			if (set != null)
			{
				transformRecordSets = CleanSets(AddOrReplaceSet(transformRecordSets, set));
			}
			static global::System.Collections.Generic.List<global::FUnit.Kisekae.TransformRecordSet> AddOrReplaceSet(global::System.Collections.Generic.List<global::FUnit.Kisekae.TransformRecordSet> sets, TransformRecordSet newSet)
			{
				global::System.Collections.Generic.List<global::FUnit.Kisekae.TransformRecordSet> list = ((sets != null) ? sets : new global::System.Collections.Generic.List<global::FUnit.Kisekae.TransformRecordSet>());
				int num = FindSetIndex(list, newSet.name);
				if (num != -1)
				{
					list[num] = newSet;
				}
				else
				{
					list.Add(newSet);
				}
				return list;
			}
		}

		public TransformRecordSet FindSet(string nameToFind)
		{
			global::System.Collections.Generic.List<global::FUnit.Kisekae.TransformRecordSet> list = transformRecordSets;
			if (list != null)
			{
				global::System.Collections.Generic.List<global::FUnit.Kisekae.TransformRecordSet>.Enumerator enumerator = list.GetEnumerator();
				while (true)
				{
					bool flag;
					try
					{
						if (!enumerator.MoveNext())
						{
							break;
						}
						flag = string.Equals(nameToFind, enumerator.Current.name, global::System.StringComparison.OrdinalIgnoreCase);
					}
					catch (global::System.Exception ex)
					{
						enumerator.Dispose();
						if (ex == null)
						{
							return null;
						}
						throw;
					}
					if (!flag)
					{
						continue;
					}
					((global::System.Collections.Generic.List<global::FUnit.Kisekae.TransformRecordSet>.Enumerator)enumerator).Dispose();
					return enumerator.Current;
				}
				enumerator.Dispose();
				return null;
			}
			return null;
		}

		private static int FindSetIndex(global::System.Collections.Generic.IList<global::FUnit.Kisekae.TransformRecordSet> sets, string setName)
		{
			int count = sets.Count;
			int num;
			if (count >= 1)
			{
				num = 0;
				while (!string.Equals(setName, sets[num].name, global::System.StringComparison.OrdinalIgnoreCase))
				{
					if (num + 1 != count)
					{
						num++;
						continue;
					}
					num = -1;
					break;
				}
			}
			else
			{
				num = -1;
			}
			return num;
		}

		private static global::System.Collections.Generic.List<global::FUnit.Kisekae.TransformRecordSet> CleanSets(global::System.Collections.Generic.IList<global::FUnit.Kisekae.TransformRecordSet> sets)
		{
			if (sets != null)
			{
				int count = sets.Count;
				global::System.Collections.Generic.HashSet<string> hashSet = new global::System.Collections.Generic.HashSet<string>(count, global::System.StringComparer.OrdinalIgnoreCase);
				global::System.Collections.Generic.List<global::FUnit.Kisekae.TransformRecordSet> list = new global::System.Collections.Generic.List<global::FUnit.Kisekae.TransformRecordSet>(count);
				if (count < 1)
				{
					return list;
				}
				int num = 0;
				while (true)
				{
					TransformRecordSet transformRecordSet = sets[num];
					if (transformRecordSet != null && hashSet.Add(transformRecordSet.name))
					{
						list.Add(transformRecordSet);
					}
					if (num + 1 == count)
					{
						break;
					}
					num++;
				}
				return list;
			}
			return new global::System.Collections.Generic.List<global::FUnit.Kisekae.TransformRecordSet>();
		}
	}
}
