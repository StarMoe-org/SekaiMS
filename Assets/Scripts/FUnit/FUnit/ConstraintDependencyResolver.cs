using System;
using System.Collections.Generic;
using UnityEngine;

namespace FUnit
{
	public static class ConstraintDependencyResolver
	{
		internal struct Node
		{
			public IFUnitConstraint constraint;

			public global::UnityEngine.Transform item;

			public global::System.Collections.Generic.IList<global::UnityEngine.Transform> dependencies;

			public Node(IFUnitConstraint constraint, global::UnityEngine.Transform item, global::System.Collections.Generic.IList<global::UnityEngine.Transform> dependencies)
			{
				this.constraint = constraint;
				this.item = item;
				this.dependencies = dependencies;
			}

			public static int Compare(Node x, Node y)
			{
				bool flag = x.dependencies.Contains(y.item);
				if (flag != y.dependencies.Contains(x.item))
				{
					return flag ? 1 : (-1);
				}
				return string.Compare(x.item.name, y.item.name, global::System.StringComparison.OrdinalIgnoreCase);
			}
		}

		public static IFUnitConstraint[] ResolveConstraints(global::System.Collections.Generic.IList<global::FUnit.IFUnitConstraint> sourceConstraints)
		{
			return GetDeepNodeConstraints(GetSortedDeepNodes(GetShallowNodes(sourceConstraints)));
			static void FindDependencies(UnityEngine.Object item, global::System.Collections.Generic.List<global::FUnit.ConstraintDependencyResolver.Node> nodes, global::System.Collections.Generic.HashSet<global::UnityEngine.Transform> dependencies)
			{
				foreach (Node node2 in nodes)
				{
					if (!(node2.item != item))
					{
						foreach (global::UnityEngine.Transform dependency in node2.dependencies)
						{
							if (!dependencies.Contains(dependency))
							{
								bool flag = dependencies.Add(dependency);
								FindDependencies(dependency, nodes, dependencies);
							}
						}
					}
				}
			}
			static IFUnitConstraint[] GetDeepNodeConstraints(global::System.Collections.Generic.List<global::FUnit.ConstraintDependencyResolver.Node> deepNodes)
			{
				int count = deepNodes.Count;
				IFUnitConstraint[] array = new IFUnitConstraint[count];
				if (count >= 1)
				{
					int num = 0;
					long num2 = 0L;
					while (true)
					{
						Node node = deepNodes[num];
						if (array == null)
						{
							throw new global::System.NullReferenceException();
						}
						if (node.constraint != null && !(node.constraint is IFUnitConstraint))
						{
							throw new global::System.ArrayTypeMismatchException();
						}
						array[(nint)num2] = node.constraint;
						if ((uint)count == num2 + 1L)
						{
							break;
						}
						num++;
						num2++;
					}
					return array;
				}
				return array;
			}
			static global::System.Collections.Generic.List<global::FUnit.ConstraintDependencyResolver.Node> GetShallowNodes(global::System.Collections.Generic.IList<global::FUnit.IFUnitConstraint> list2)
			{
				global::System.Collections.Generic.List<global::FUnit.ConstraintDependencyResolver.Node> list = new global::System.Collections.Generic.List<global::FUnit.ConstraintDependencyResolver.Node>(list2.Count);
				foreach (IFUnitConstraint itemLocal2 in list2)
				{
					if (itemLocal2.IsValid())
					{
						global::UnityEngine.Transform constrainedObject = itemLocal2.GetConstrainedObject();
						global::System.Collections.Generic.IList<global::UnityEngine.Transform> dependenciesLocal2 = itemLocal2.FindDependencies();
						Node node = default;
						list.Add(new Node(itemLocal2, constrainedObject, dependenciesLocal2));
					}
					else
					{
						global::UnityEngine.Debug.LogError("無効なコンストレイント");
					}
				}
				return list;
			}
			static global::System.Collections.Generic.List<global::FUnit.ConstraintDependencyResolver.Node> GetSortedDeepNodes(global::System.Collections.Generic.List<global::FUnit.ConstraintDependencyResolver.Node> shallowNodes)
			{
				global::System.Collections.Generic.List<global::FUnit.ConstraintDependencyResolver.Node> list = new global::System.Collections.Generic.List<global::FUnit.ConstraintDependencyResolver.Node>();
				foreach (Node shallowNode in shallowNodes)
				{
					global::System.Collections.Generic.HashSet<global::UnityEngine.Transform> hashSet = new global::System.Collections.Generic.HashSet<global::UnityEngine.Transform>();
					FindDependencies(shallowNode.item, shallowNodes, hashSet);
					global::System.Collections.Generic.List<global::UnityEngine.Transform> dependenciesLocal3 = new global::System.Collections.Generic.List<global::UnityEngine.Transform>(hashSet);
					Node node = default;
					list.Add(new Node(shallowNode.constraint, shallowNode.item, dependenciesLocal3));
				}
				list.Sort(Node.Compare);
				return list;
			}
		}
	}
}
