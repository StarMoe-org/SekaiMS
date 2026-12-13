using System;
using System.Collections.Generic;
using UnityEngine;

namespace FUnit.SpringBoneJobs
{
	internal static class SpringBoneTransformCollector
	{
		private readonly struct SortItem
		{
			public readonly global::UnityEngine.Transform transform;

			private readonly global::System.Collections.Generic.HashSet<global::UnityEngine.Transform> ancestors;

			public SortItem(global::UnityEngine.Transform transform)
			{
				this.transform = transform;
				ancestors = new global::System.Collections.Generic.HashSet<global::UnityEngine.Transform>();
				AddAncestors(transform, transform.parent, ancestors);
				if (transform.TryGetComponent<global::FUnit.SpringBone>(out var component))
				{
					AddAncestors(transform, component.pivotNode, ancestors);
				}
				static void AddAncestors(global::UnityEngine.Transform original, global::UnityEngine.Transform parent, global::System.Collections.Generic.HashSet<global::UnityEngine.Transform> ancestors)
				{
					global::UnityEngine.Transform transform2 = parent;
					while (true)
					{
						if (!(transform2 != null))
						{
							return;
						}
						if (transform2.TryGetComponent<global::FUnit.SpringBone>(out var component2) && !ancestors.Contains(component2.pivotNode))
						{
							AddAncestors(original, component2.pivotNode, ancestors);
						}
						if (transform2 == original)
						{
							break;
						}
						bool flag = ancestors.Add(transform2);
						transform2 = transform2.parent;
					}
					global::UnityEngine.Debug.LogError($"SpringBone dependency loop found: <b>{original}</b> <b>{transform2}</b>", original.gameObject);
				}
			}

			public static int Compare(SortItem a, SortItem b)
			{
				if (b.ancestors.Contains(a.transform))
				{
					return -1;
				}
				if (a.ancestors.Contains(b.transform))
				{
					return 1;
				}
				return a.ancestors.Count.CompareTo(b.ancestors.Count);
			}

			public override string ToString()
			{
				string name = transform.name;
				return (name != null) ? name : "";
			}
		}

		public static global::UnityEngine.Transform[] CollectSpringBoneTransforms(global::UnityEngine.Component root)
		{
			global::System.Collections.Generic.HashSet<global::UnityEngine.Transform> hashSet = new global::System.Collections.Generic.HashSet<global::UnityEngine.Transform>();
			global::FUnit.SpringBone[] componentsInChildren = root.GetComponentsInChildren<global::FUnit.SpringBone>(includeInactive: true);
			int count;
			global::System.Collections.Generic.List<global::FUnit.SpringBoneJobs.SpringBoneTransformCollector.SortItem> list;
			global::System.Collections.Generic.HashSet<global::UnityEngine.Transform>.Enumerator enumerator;
			if (componentsInChildren.Length >= 1)
			{
				long num = 0L;
				while (true)
				{
					GetBoneDependencies(hashSet, componentsInChildren[(nint)num]);
					if (num + 1L >= componentsInChildren.Length)
					{
						break;
					}
					num++;
				}
				count = hashSet.Count;
				list = new global::System.Collections.Generic.List<global::FUnit.SpringBoneJobs.SpringBoneTransformCollector.SortItem>(count);
				enumerator = hashSet.GetEnumerator();
			}
			else
			{
				count = hashSet.Count;
				list = new global::System.Collections.Generic.List<global::FUnit.SpringBoneJobs.SpringBoneTransformCollector.SortItem>(count);
				enumerator = hashSet.GetEnumerator();
			}
			try
			{
				while (enumerator.MoveNext())
				{
					global::UnityEngine.Transform current = enumerator.Current;
					SortItem sortItem = default;
					list.Add(new SortItem(current));
				}
			}
			finally
			{
				enumerator.Dispose();
			}
			list.Sort(SortItem.Compare);
			global::UnityEngine.Transform[] array = new global::UnityEngine.Transform[count];
			if (count >= 1)
			{
				int num2 = 0;
				long num3 = 0L;
				while (true)
				{
					SortItem sortItem2 = list[num2];
					if (array == null)
					{
						throw new global::System.NullReferenceException();
					}
					if (sortItem2.transform is not null && !(sortItem2.transform is global::UnityEngine.Transform))
					{
						throw new global::System.ArrayTypeMismatchException();
					}
					array[(nint)num3] = sortItem2.transform;
					if ((uint)count == num3 + 1L)
					{
						break;
					}
					num2++;
					num3++;
				}
				return array;
			}
			return array;
			static void AddNonSpringParents(global::System.Collections.Generic.HashSet<global::UnityEngine.Transform> dependencies, global::UnityEngine.Transform node)
			{
				if (!(node == null))
				{
					bool flag = dependencies.Add(node);
					if (!(node.GetComponentInParent<global::FUnit.SpringBone>() == null))
					{
						global::UnityEngine.Transform transform = node;
						global::FUnit.SpringBone component;
						while (transform != null && transform.TryGetComponent<global::FUnit.SpringBone>(out component))
						{
							bool flag2 = dependencies.Add(transform);
							transform = transform.parent;
						}
					}
				}
			}
			static void GetBoneDependencies(global::System.Collections.Generic.HashSet<global::UnityEngine.Transform> dependencies, global::FUnit.SpringBone bone)
			{
				global::UnityEngine.Transform transform = bone.transform;
				AddNonSpringParents(dependencies, transform.parent);
				AddNonSpringParents(dependencies, bone.pivotNode);
				dependencies.Add(transform);
			}
		}
	}
}
