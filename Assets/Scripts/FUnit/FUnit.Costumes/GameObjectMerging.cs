using System;
using System.Collections.Generic;
using System.Text;
using FUnit.DrivenKeyControllerExtensions;
using FUnit.GameObjectExtensions;
using UnityEngine;
using UnityEngine.Animations;

namespace FUnit.Costumes
{
	internal static class GameObjectMerging
	{
		private static class TransformPathCacher
		{
			private const int WorkspaceCapacity = 30;

			public static global::System.Collections.Generic.IDictionary<global::UnityEngine.Transform, string> BuildTransformToPathMap(global::UnityEngine.Transform root)
			{
				return BuildTransformToPathMap(root, root.GetComponentsInChildren<global::UnityEngine.Transform>(includeInactive: true));
			}

			public static global::System.Collections.Generic.IDictionary<global::UnityEngine.Transform, string> BuildTransformToPathMap(global::UnityEngine.Transform root, global::UnityEngine.Transform[] transforms)
			{
				global::System.Collections.Generic.IDictionary<global::UnityEngine.Transform, string> nameMap = BuildTransformToNameMap(transforms);
				if (transforms == null)
				{
					throw new global::System.NullReferenceException();
				}
				global::System.Collections.Generic.List<string> workspace = new global::System.Collections.Generic.List<string>(30);
				global::System.Text.StringBuilder builder = new global::System.Text.StringBuilder();
				global::System.Collections.Generic.Dictionary<global::UnityEngine.Transform, string> dictionary = new global::System.Collections.Generic.Dictionary<global::UnityEngine.Transform, string>(transforms.Length);
				if (transforms.Length >= 1)
				{
					long num = 0L;
					while (true)
					{
						global::UnityEngine.Transform transform = transforms[(nint)num];
						dictionary[transform] = GetPath(nameMap, builder, workspace, root, transform);
						if (num + 1L >= transforms.Length)
						{
							break;
						}
						num++;
					}
					return dictionary;
				}
				return dictionary;
			}

			public static global::System.Collections.Generic.IDictionary<string, global::UnityEngine.Transform> BuildPathToTransformMap(global::UnityEngine.Transform root)
			{
				return BuildPathToTransformMap(root, root.GetComponentsInChildren<global::UnityEngine.Transform>(includeInactive: true));
			}

			public static global::System.Collections.Generic.IDictionary<string, global::UnityEngine.Transform> BuildPathToTransformMap(global::UnityEngine.Transform root, global::UnityEngine.Transform[] transforms)
			{
				global::System.Collections.Generic.IDictionary<global::UnityEngine.Transform, string> nameMap = BuildTransformToNameMap(transforms);
				if (transforms == null)
				{
					throw new global::System.NullReferenceException();
				}
				global::System.Collections.Generic.List<string> workspace = new global::System.Collections.Generic.List<string>(30);
				global::System.Text.StringBuilder builder = new global::System.Text.StringBuilder();
				global::System.Collections.Generic.Dictionary<string, global::UnityEngine.Transform> dictionary = new global::System.Collections.Generic.Dictionary<string, global::UnityEngine.Transform>(comparer: global::System.StringComparer.OrdinalIgnoreCase, capacity: transforms.Length);
				if (transforms.Length >= 1)
				{
					long num = 0L;
					while (true)
					{
						global::UnityEngine.Transform transform = transforms[(nint)num];
						string path = GetPath(nameMap, builder, workspace, root, transform);
						if (!string.IsNullOrWhiteSpace(path))
						{
							dictionary[path] = transform;
						}
						if (num + 1L >= transforms.Length)
						{
							break;
						}
						num++;
					}
					return dictionary;
				}
				return dictionary;
			}

			private static string GetPath(global::System.Collections.Generic.IDictionary<global::UnityEngine.Transform, string> nameMap, global::System.Text.StringBuilder builder, global::System.Collections.Generic.List<string> workspace, global::UnityEngine.Transform root, global::UnityEngine.Transform child)
			{
				if (child == root)
				{
					return "";
				}
				if (child.parent == root)
				{
					return nameMap[child];
				}
				int count = workspace.Count;
				workspace.Clear();
				global::UnityEngine.Transform transform = child;
				while (transform != root)
				{
					workspace.Add(nameMap[transform]);
					transform = transform.parent;
				}
				return ConcatenatePath(builder, workspace);
				static string ConcatenatePath(global::System.Text.StringBuilder stringBuilder2, global::System.Collections.Generic.List<string> names)
				{
					int count2 = names.Count;
					switch (count2)
					{
					case 0:
						return "";
					default:
					{
						global::System.Text.StringBuilder stringBuilder = stringBuilder2.Clear();
						int num = GetBuilderCapacity(names);
						int capacity = stringBuilder2.Capacity;
						stringBuilder2.Capacity = ((num <= capacity) ? capacity : num);
						global::System.Text.StringBuilder stringBuilder3 = stringBuilder2.Append(names[count2 + -1]);
						if (count2 + -2 >= 0)
						{
							int num2 = count2 + -1;
							while (true)
							{
								global::System.Text.StringBuilder stringBuilder4 = stringBuilder2.Append('/');
								global::System.Text.StringBuilder stringBuilder5 = stringBuilder2.Append(names[num2 + -1]);
								if (num2 + -1 <= 0)
								{
									break;
								}
								num2 += -1;
							}
							return stringBuilder2.ToString();
						}
						return stringBuilder2.ToString();
					}
					case 1:
						return names[0];
					}
				}
				static int GetBuilderCapacity(global::System.Collections.Generic.List<string> names)
				{
					global::System.Collections.Generic.List<string>.Enumerator enumerator = names.GetEnumerator();
					int num = 20;
					try
					{
						while (enumerator.MoveNext())
						{
							string current = enumerator.Current;
							if (current == null)
							{
								throw new global::System.NullReferenceException();
							}
							num = num + current.Length + 1;
						}
						return num;
					}
					finally
					{
						enumerator.Dispose();
					}
				}
			}
		}

		internal struct TransformWithCachedPath
		{
			public global::UnityEngine.Transform transform;

			public string path;

			public string parentPath;

			public TransformWithCachedPath(global::UnityEngine.Transform transform, string path, string parentPath)
			{
				this.transform = transform;
				this.path = path;
				this.parentPath = parentPath;
			}

			public override string ToString()
			{
				return path;
			}
		}

		public static void MergeHierarchy(global::UnityEngine.Transform sourceRoot, global::UnityEngine.Transform destinationRoot)
		{
			TransformWithCachedPath[] sourceChildren = CacheChildPaths(sourceRoot);
			TransformWithCachedPath[] array = CacheChildPaths(destinationRoot);
			global::System.Collections.Generic.List<global::FUnit.Costumes.GameObjectMerging.TransformWithCachedPath> list = FindChildrenToMove(sourceRoot, sourceChildren, array);
			global::System.Collections.Generic.IDictionary<string, global::UnityEngine.Transform> dictionary = BuildPathToTransformMap(array);
			foreach (TransformWithCachedPath item2 in list)
			{
				global::UnityEngine.Transform parent = dictionary[item2.parentPath];
				item2.transform.parent = parent;
			}
			static global::System.Collections.Generic.IDictionary<string, global::UnityEngine.Transform> BuildPathToTransformMap(TransformWithCachedPath[] transforms)
			{
				if (transforms == null)
				{
					throw new global::System.NullReferenceException();
				}
				global::System.Collections.Generic.Dictionary<string, global::UnityEngine.Transform> dictionary2 = new global::System.Collections.Generic.Dictionary<string, global::UnityEngine.Transform>(transforms.Length);
				int num = transforms.Length;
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
						if (dictionary2 == null)
						{
							throw new global::System.NullReferenceException();
						}
						global::UnityEngine.Transform transform = transforms[(nint)num2].transform;
						dictionary2[transforms[(nint)num2].path] = transform;
						int num4 = transforms.Length;
						if (num2 + 1L >= num4)
						{
							break;
						}
						num2++;
						num3 = (uint)num4;
					}
					return dictionary2;
				}
				return dictionary2;
			}
			static TransformWithCachedPath[] CacheChildPaths(global::UnityEngine.Transform root)
			{
				global::UnityEngine.Transform[] componentsInChildren = root.GetComponentsInChildren<global::UnityEngine.Transform>(includeInactive: true);
				int numLocal2 = componentsInChildren.Length;
				global::System.Collections.Generic.IDictionary<global::UnityEngine.Transform, string> dictionary2Local2 = TransformPathCacher.BuildTransformToPathMap(root, componentsInChildren);
				TransformWithCachedPath[] array2 = new TransformWithCachedPath[numLocal2];
				if (numLocal2 >= 1)
				{
					int num2Local2 = 0;
					long num3Local2 = 0L;
					while (true)
					{
						if ((uint)num2Local2 >= (uint)componentsInChildren.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						if (dictionary2Local2 == null)
						{
							throw new global::System.NullReferenceException();
						}
						global::UnityEngine.Transform transform = componentsInChildren[(nint)num3Local2];
						string path = dictionary2Local2[transform];
						global::UnityEngine.Transform parent2 = transform.parent;
						string parentPath = ((parent2 != null) ? ((!dictionary2Local2.TryGetValue(parent2, out var value)) ? "" : value) : "");
						TransformWithCachedPath transformWithCachedPath = default;
						array2[(nint)num3Local2] = new TransformWithCachedPath(transform, path, parentPath);
						if (num2Local2 + 1 == numLocal2)
						{
							break;
						}
						num3Local2 = (uint)(num2Local2 + 1);
						num2Local2++;
					}
					return array2;
				}
				return array2;
			}
			static global::System.Collections.Generic.List<global::FUnit.Costumes.GameObjectMerging.TransformWithCachedPath> FindChildrenToMove(global::UnityEngine.Transform sourceRoot2, TransformWithCachedPath[] array2, TransformWithCachedPath[] destinationChildren)
			{
				if (array2 == null)
				{
					throw new global::System.NullReferenceException();
				}
				global::System.Collections.Generic.List<global::FUnit.Costumes.GameObjectMerging.TransformWithCachedPath> list2 = new global::System.Collections.Generic.List<global::FUnit.Costumes.GameObjectMerging.TransformWithCachedPath>(array2.Length);
				if (array2.Length >= 1)
				{
					long numLocal3 = 0L;
					while (true)
					{
						TransformWithCachedPath item = array2[(nint)numLocal3];
						if (ShouldMoveChild(sourceRoot2, array2[(nint)numLocal3], destinationChildren))
						{
							list2.Add(item);
						}
						if (numLocal3 + 1L >= array2.Length)
						{
							break;
						}
						numLocal3++;
					}
					return list2;
				}
				return list2;
			}
			static bool ShouldMoveChild(global::UnityEngine.Transform transform, TransformWithCachedPath sourceChild, TransformWithCachedPath[] destinationChildren)
			{
				uint num2Local3;
				bool flag;
				if (!(transform == sourceChild.transform))
				{
					int numLocal4 = destinationChildren.Length;
					if (numLocal4 < 1)
					{
						num2Local3 = (uint)numLocal4;
						goto IL_0110;
					}
					long num3Local3 = 0L;
					while (true)
					{
						string path = destinationChildren[(nint)num3Local3].path;
						if (sourceChild.path == path)
						{
							break;
						}
						int num4 = destinationChildren.Length;
						if (num3Local3 + 1L < num4)
						{
							num3Local3++;
							continue;
						}
						num2Local3 = (uint)num4;
						goto IL_0110;
					}
					flag = false;
				}
				else
				{
					flag = false;
				}
				return flag;
				IL_0110:
				if ((int)num2Local3 < 1)
				{
					flag = false;
				}
				else
				{
					long num5 = 0L;
					while (true)
					{
						string path2 = destinationChildren[(nint)num5].path;
						flag = sourceChild.parentPath == path2;
						if (flag || num5 + 1L >= destinationChildren.Length)
						{
							break;
						}
						num5++;
					}
				}
				return flag;
			}
		}

		public static void FixUpBones(global::System.Collections.Generic.IList<global::UnityEngine.SkinnedMeshRenderer> renderers, global::UnityEngine.Transform sourceRoot, global::UnityEngine.Transform destinationRoot)
		{
			global::System.Collections.Generic.IDictionary<global::UnityEngine.Transform, string> sourceMap = TransformPathCacher.BuildTransformToPathMap(sourceRoot);
			using (global::System.Collections.Generic.IEnumerator<global::UnityEngine.SkinnedMeshRenderer> enumerator = renderers.GetEnumerator())
			{
				global::System.Collections.Generic.IDictionary<string, global::UnityEngine.Transform> destinationMap = null;
				while (enumerator.MoveNext())
				{
					global::UnityEngine.SkinnedMeshRenderer current = enumerator.Current;
					current.bones = RelocateBones(ref destinationMap, destinationRoot, sourceMap, sourceRoot, current.bones);
					current.rootBone = FindDestinationBone(ref destinationMap, destinationRoot, sourceMap, sourceRoot, current.rootBone);
				}
			}
			static global::UnityEngine.Transform FindDestinationBone(ref global::System.Collections.Generic.IDictionary<string, global::UnityEngine.Transform> reference, global::UnityEngine.Transform transform2, global::System.Collections.Generic.IDictionary<global::UnityEngine.Transform, string> dictionary, global::UnityEngine.Transform transformToFind, global::UnityEngine.Transform oldBone)
			{
				global::UnityEngine.Transform transform;
				if (IsTransformInAncestors(oldBone, transformToFind))
				{
					string text = dictionary[oldBone];
					transform = transform2.Find(text);
					if (!(transform != null))
					{
						global::UnityEngine.Debug.LogWarning("<b>" + transform2.name + "</b> : Findで子供が見つかりません: <b>" + text + "</b>\nマップを試します", transform2.gameObject);
						global::System.Collections.Generic.IDictionary<string, global::UnityEngine.Transform> dictionary2 = reference;
						if (dictionary2 == null)
						{
							reference = TransformPathCacher.BuildPathToTransformMap(transform2);
							dictionary2 = reference;
						}
						if (dictionary2.TryGetValue(text, out var value))
						{
							transform = value;
						}
						else
						{
							global::UnityEngine.Debug.LogError("ボーンが見つかりません: <b>" + text + "</b>");
							transform = oldBone;
						}
					}
				}
				else
				{
					transform = oldBone;
				}
				return transform;
			}
			static bool IsTransformInAncestors(global::UnityEngine.Transform currentTransform, UnityEngine.Object transformToFind)
			{
				global::UnityEngine.Transform transform = currentTransform;
				bool flag;
				while (true)
				{
					flag = transform != null;
					if (!flag)
					{
						break;
					}
					if (transform == transformToFind)
					{
						return flag;
					}
					transform = transform.parent;
				}
				return flag;
			}
			static global::UnityEngine.Transform[] RelocateBones(ref global::System.Collections.Generic.IDictionary<string, global::UnityEngine.Transform> destinationMap2, global::UnityEngine.Transform destinationRoot2, global::System.Collections.Generic.IDictionary<global::UnityEngine.Transform, string> sourceMap2, global::UnityEngine.Transform sourceRoot2, global::UnityEngine.Transform[] oldBones)
			{
				int num = oldBones.Length;
				global::UnityEngine.Transform[] array = new global::UnityEngine.Transform[num];
				if (num >= 1)
				{
					long num2 = 0L;
					while (true)
					{
						global::UnityEngine.Transform transform = FindDestinationBone(ref destinationMap2, destinationRoot2, sourceMap2, sourceRoot2, oldBones[(nint)num2]);
						if (array == null)
						{
							throw new global::System.NullReferenceException();
						}
						if (transform is not null && !(transform is global::UnityEngine.Transform))
						{
							throw new global::System.ArrayTypeMismatchException();
						}
						array[(nint)num2] = transform;
						if ((uint)num == num2 + 1L)
						{
							break;
						}
						num2++;
					}
					return array;
				}
				return array;
			}
		}

		public static void FixUpSpringBones(global::UnityEngine.GameObject rootObject, global::FUnit.SpringBone[] sourceSpringBones)
		{
			if (!rootObject.TryGetComponent<global::FUnit.SpringManager>(out var component))
			{
				return;
			}
			component.FindSpringBones();
			global::FUnit.SpringBoneNodeRelocator.SpringBoneEntry.RelocateNodes(rootObject, BuildRelocators(sourceSpringBones));
			global::FUnit.SpringBone[] componentsInChildren = component.GetComponentsInChildren<global::FUnit.SpringBone>(includeInactive: true);
			if (componentsInChildren.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				componentsInChildren[(nint)num].RemoveNullColliders();
				if (num2 + 1 >= componentsInChildren.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
			static global::FUnit.SpringBoneNodeRelocator.SpringBoneEntry[] BuildRelocators(global::FUnit.SpringBone[] springBones)
			{
				int num3 = springBones.Length;
				global::FUnit.SpringBoneNodeRelocator.SpringBoneEntry[] array = new global::FUnit.SpringBoneNodeRelocator.SpringBoneEntry[num3];
				if (num3 >= 1)
				{
					long num4 = 0L;
					while (true)
					{
						global::FUnit.SpringBoneNodeRelocator.SpringBoneEntry springBoneEntry = global::FUnit.SpringBoneNodeRelocator.SpringBoneEntry.CreateFromBone(springBones[(nint)num4]);
						if (array == null)
						{
							throw new global::System.NullReferenceException();
						}
						if (springBoneEntry != null && !(springBoneEntry is global::FUnit.SpringBoneNodeRelocator.SpringBoneEntry))
						{
							throw new global::System.ArrayTypeMismatchException();
						}
						array[(nint)num4] = springBoneEntry;
						if ((uint)num3 == num4 + 1L)
						{
							break;
						}
						num4++;
					}
					return array;
				}
				return array;
			}
		}

		public static void MergeControllerConstraints(global::UnityEngine.GameObject oldRoot, global::UnityEngine.GameObject newRoot)
		{
			if (oldRoot.TryGetComponent<global::FUnit.ConstraintController>(out var component))
			{
				global::System.Collections.Generic.IDictionary<string, global::UnityEngine.Transform> newChildMap = BuildNameToTransformMap(newRoot.GetComponentsInChildren<global::UnityEngine.Transform>(includeInactive: true));
				global::System.Collections.Generic.List<global::FUnit.FUnitOrientConstraint> list = BuildNewOrientConstraints(component, newRoot, newChildMap);
				global::System.Collections.Generic.List<global::FUnit.FUnitAimConstraint> list2 = BuildNewAimConstraints(component, newRoot, newChildMap);
				global::System.Collections.Generic.List<global::FUnit.FUnitPointConstraint> list3 = BuildNewPointConstraints(component, newRoot, newChildMap);
				int count = list.Count;
				int count2 = list2.Count;
				if (list3.Count + (count + count2) != 0)
				{
					global::FUnit.ConstraintController constraintController = newRoot.AcquireComponent<global::FUnit.ConstraintController>(createIfNotFound: true);
					constraintController.pointConstraints = list3.ToArray();
					constraintController.orientConstraints = list.ToArray();
					constraintController.aimConstraints = list2.ToArray();
				}
			}
			static global::System.Collections.Generic.List<T> AddExistingConstraints<T>(global::System.Collections.Generic.List<T> newConstraints, T[] existingConstraints) where T : global::FUnit.IFUnitConstraint
			{
				if (existingConstraints != null)
				{
					if (existingConstraints.Length < 1)
					{
						return newConstraints;
					}
					long num = 0L;
					while (true)
					{
						T val = existingConstraints[(nint)num];
						if (IsConstraintValid(val))
						{
							newConstraints.Add(val);
						}
						if (num + 1L >= existingConstraints.Length)
						{
							break;
						}
						num++;
					}
					return newConstraints;
				}
				return newConstraints;
			}
			static global::System.Collections.Generic.List<global::FUnit.FUnitAimConstraint> BuildNewAimConstraints(global::FUnit.ConstraintController oldConstraintController, global::UnityEngine.GameObject gameObject, global::System.Collections.Generic.IDictionary<string, global::UnityEngine.Transform> newChildMap2)
			{
				global::FUnit.FUnitAimConstraint[] array = oldConstraintController.aimConstraints;
				if (array == null)
				{
					array = global::System.Array.Empty<global::FUnit.FUnitAimConstraint>();
				}
				global::System.Collections.Generic.List<global::FUnit.FUnitAimConstraint> list4 = new global::System.Collections.Generic.List<global::FUnit.FUnitAimConstraint>();
				if (gameObject.TryGetComponent<global::FUnit.ConstraintController>(out var component2))
				{
					list4 = AddExistingConstraints<global::FUnit.FUnitAimConstraint>(list4, component2.aimConstraints);
				}
				if (array.Length >= 1)
				{
					long numLocal2 = 0L;
					while (true)
					{
						global::FUnit.FUnitAimConstraint fUnitAimConstraint = array[(nint)numLocal2];
						if (IsConstraintValid(fUnitAimConstraint) && IsConstraintValid(RelocateConstraintObjects2(fUnitAimConstraint, gameObject, newChildMap2)))
						{
							list4.Add(fUnitAimConstraint);
						}
						if (numLocal2 + 1L >= array.Length)
						{
							break;
						}
						numLocal2++;
					}
					return list4;
				}
				return list4;
			}
			static global::System.Collections.Generic.List<global::FUnit.FUnitOrientConstraint> BuildNewOrientConstraints(global::FUnit.ConstraintController oldConstraintController, global::UnityEngine.GameObject gameObject, global::System.Collections.Generic.IDictionary<string, global::UnityEngine.Transform> newChildMap2)
			{
				global::FUnit.FUnitOrientConstraint[] arrayLocal2 = oldConstraintController.orientConstraints;
				if (arrayLocal2 == null)
				{
					arrayLocal2 = global::System.Array.Empty<global::FUnit.FUnitOrientConstraint>();
				}
				global::System.Collections.Generic.List<global::FUnit.FUnitOrientConstraint> list4Local2 = new global::System.Collections.Generic.List<global::FUnit.FUnitOrientConstraint>();
				if (gameObject.TryGetComponent<global::FUnit.ConstraintController>(out var component2))
				{
					list4Local2 = AddExistingConstraints<global::FUnit.FUnitOrientConstraint>(list4Local2, component2.orientConstraints);
				}
				if (arrayLocal2.Length >= 1)
				{
					long numLocal3 = 0L;
					while (true)
					{
						global::FUnit.FUnitOrientConstraint fUnitOrientConstraint = arrayLocal2[(nint)numLocal3];
						if (IsConstraintValid(fUnitOrientConstraint) && IsConstraintValid(RelocateConstraintObjects(fUnitOrientConstraint, gameObject, newChildMap2)))
						{
							list4Local2.Add(fUnitOrientConstraint);
						}
						if (numLocal3 + 1L >= arrayLocal2.Length)
						{
							break;
						}
						numLocal3++;
					}
					return list4Local2;
				}
				return list4Local2;
			}
			static global::System.Collections.Generic.List<global::FUnit.FUnitPointConstraint> BuildNewPointConstraints(global::FUnit.ConstraintController oldConstraintController, global::UnityEngine.GameObject gameObject, global::System.Collections.Generic.IDictionary<string, global::UnityEngine.Transform> newChildMap2)
			{
				global::FUnit.FUnitPointConstraint[] arrayLocal3 = oldConstraintController.pointConstraints;
				if (arrayLocal3 == null)
				{
					arrayLocal3 = global::System.Array.Empty<global::FUnit.FUnitPointConstraint>();
				}
				global::System.Collections.Generic.List<global::FUnit.FUnitPointConstraint> list4Local3 = new global::System.Collections.Generic.List<global::FUnit.FUnitPointConstraint>();
				if (gameObject.TryGetComponent<global::FUnit.ConstraintController>(out var component2))
				{
					list4Local3 = AddExistingConstraints<global::FUnit.FUnitPointConstraint>(list4Local3, component2.pointConstraints);
				}
				if (arrayLocal3.Length >= 1)
				{
					long numLocal4 = 0L;
					while (true)
					{
						global::FUnit.FUnitPointConstraint fUnitPointConstraint = arrayLocal3[(nint)numLocal4];
						if (IsConstraintValid(fUnitPointConstraint) && IsConstraintValid(RelocateConstraintObjects3(fUnitPointConstraint, gameObject, newChildMap2)))
						{
							list4Local3.Add(fUnitPointConstraint);
						}
						if (numLocal4 + 1L >= arrayLocal3.Length)
						{
							break;
						}
						numLocal4++;
					}
					return list4Local3;
				}
				return list4Local3;
			}
			static global::UnityEngine.Transform[] FindTransformsInNewRoot(global::UnityEngine.Transform[] transforms, UnityEngine.Object obj, global::System.Collections.Generic.IDictionary<string, global::UnityEngine.Transform> dictionary)
			{
				int numLocal5 = transforms.Length;
				global::UnityEngine.Transform[] arrayLocal4 = new global::UnityEngine.Transform[numLocal5];
				if (numLocal5 >= 1)
				{
					long num2 = 0L;
					int num3 = 0;
					while (true)
					{
						string name = transforms[(nint)num2].name;
						if (!dictionary.TryGetValue(name, out var value))
						{
							global::UnityEngine.Debug.LogWarning($"MergeControllerConstraints: <b>{obj}</b> : " + "ターゲットが見つかりません: <b>" + name + "</b>", obj);
						}
						if (arrayLocal4 == null)
						{
							throw new global::System.NullReferenceException();
						}
						if (value is not null && !(value is global::UnityEngine.Transform))
						{
							throw new global::System.ArrayTypeMismatchException();
						}
						arrayLocal4[(nint)num2] = value;
						if (num3 + 1 == numLocal5)
						{
							break;
						}
						num2 = (uint)(num3 + 1);
						num3++;
					}
					return arrayLocal4;
				}
				return arrayLocal4;
			}
			static bool IsConstraintValid(global::FUnit.IFUnitConstraint testConstraint)
			{
				return testConstraint?.IsValid() ?? false;
			}
			static global::FUnit.FUnitOrientConstraint RelocateConstraintObjects(global::FUnit.FUnitOrientConstraint constraint, UnityEngine.Object newRoot2, global::System.Collections.Generic.IDictionary<string, global::UnityEngine.Transform> dictionary)
			{
				bool flag = dictionary.TryGetValue(constraint.constrainedObject.name, out var value);
				constraint.constrainedObject = value;
				constraint.targets = FindTransformsInNewRoot(constraint.targets, newRoot2, dictionary);
				return constraint;
			}
			static global::FUnit.FUnitAimConstraint RelocateConstraintObjects2(global::FUnit.FUnitAimConstraint constraint, UnityEngine.Object newRoot2, global::System.Collections.Generic.IDictionary<string, global::UnityEngine.Transform> dictionary)
			{
				bool flag = dictionary.TryGetValue(constraint.constrainedObject.name, out var value);
				constraint.constrainedObject = value;
				constraint.targets = FindTransformsInNewRoot(constraint.targets, newRoot2, dictionary);
				return constraint;
			}
			static global::FUnit.FUnitPointConstraint RelocateConstraintObjects3(global::FUnit.FUnitPointConstraint constraint, UnityEngine.Object newRoot2, global::System.Collections.Generic.IDictionary<string, global::UnityEngine.Transform> dictionary)
			{
				bool flag = dictionary.TryGetValue(constraint.constrainedObject.name, out var value);
				constraint.constrainedObject = value;
				constraint.targets = FindTransformsInNewRoot(constraint.targets, newRoot2, dictionary);
				return constraint;
			}
		}

		public static void MergeUnityConstraints(global::UnityEngine.GameObject oldRoot, global::UnityEngine.GameObject newRoot)
		{
			global::UnityEngine.Animations.ParentConstraint[] componentsInChildren = oldRoot.GetComponentsInChildren<global::UnityEngine.Animations.ParentConstraint>(includeInactive: true);
			if (componentsInChildren.Length == 0)
			{
				return;
			}
			global::System.Collections.Generic.IDictionary<string, global::UnityEngine.Transform> dictionary = BuildNameToTransformMap(newRoot.GetComponentsInChildren<global::UnityEngine.Transform>(includeInactive: true));
			if (componentsInChildren.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				global::UnityEngine.Animations.ParentConstraint parentConstraint = componentsInChildren[(nint)num];
				global::System.Collections.Generic.List<global::UnityEngine.Animations.ConstraintSource> list = new global::System.Collections.Generic.List<global::UnityEngine.Animations.ConstraintSource>(parentConstraint.sourceCount);
				parentConstraint.GetSources(list);
				if (list.Count >= 1)
				{
					int num3 = 0;
					while (true)
					{
						global::UnityEngine.Animations.ConstraintSource value = list[num3];
						if (!(value.sourceTransform == null))
						{
							string name = value.sourceTransform.name;
							if (!dictionary.TryGetValue(name, out var value2))
							{
								global::UnityEngine.Debug.LogWarning("MergeUnityConstraints: <b>" + newRoot.name + "</b> : 子供が見つかりません: <b>" + name + "</b>", newRoot);
							}
							value.sourceTransform = value2;
							list[num3] = value;
						}
						if (num3 + 1 >= list.Count)
						{
							break;
						}
						num3++;
					}
				}
				parentConstraint.SetSources(list);
				if (num2 + 1 >= componentsInChildren.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		public static void MergeDrivenKeys(global::UnityEngine.GameObject oldRoot, global::UnityEngine.GameObject newRoot)
		{
			if (!oldRoot.TryGetComponent<global::FUnit.DrivenKeyController>(out var component))
			{
				return;
			}
			global::FUnit.DrivenKey[] drivenKeys = component.drivenKeys;
			if (drivenKeys == null || drivenKeys.Length == 0)
			{
				return;
			}
			global::System.Collections.Generic.IDictionary<string, global::UnityEngine.Transform> newChildMap = BuildNameToTransformMap(newRoot.GetComponentsInChildren<global::UnityEngine.Transform>(includeInactive: true));
			global::FUnit.DrivenKey[] array = GetKeysToTransfer(component.drivenKeys, newChildMap);
			if (array.Length != 0)
			{
				global::FUnit.DrivenKeyController drivenKeyController = newRoot.AcquireComponent<global::FUnit.DrivenKeyController>(createIfNotFound: true);
				global::FUnit.DrivenKey[] drivenKeys2 = drivenKeyController.drivenKeys;
				if (drivenKeys2 != null)
				{
					if (drivenKeys2.Length == 0)
					{
						drivenKeyController.drivenKeys = array;
					}
					else
					{
						global::System.Collections.Generic.List<global::FUnit.DrivenKey> list = new global::System.Collections.Generic.List<global::FUnit.DrivenKey>(drivenKeys2);
						list.AddRange(array);
						drivenKeyController.drivenKeys = list.ToArray();
					}
				}
				else
				{
					drivenKeyController.drivenKeys = array;
				}
				drivenKeyController.InitializeKeys();
			}
			ReportInvalidKeys(newRoot, newChildMap, component);
			static global::FUnit.DrivenKey[] GetKeysToTransfer(global::FUnit.DrivenKey[] oldKeys, global::System.Collections.Generic.IDictionary<string, global::UnityEngine.Transform> dictionary)
			{
				if (oldKeys == null)
				{
					throw new global::System.NullReferenceException();
				}
				global::System.Collections.Generic.List<global::FUnit.DrivenKey> list2 = new global::System.Collections.Generic.List<global::FUnit.DrivenKey>(oldKeys.Length);
				if (oldKeys.Length >= 1)
				{
					long num = 0L;
					while (true)
					{
						global::FUnit.DrivenKey drivenKey = oldKeys[(nint)num];
						if (drivenKey.IsValid())
						{
							bool flag = dictionary.TryGetValue(drivenKey.driver.name, out var value);
							bool flag2 = dictionary.TryGetValue(drivenKey.driven.name, out var value2);
							if (flag && flag2)
							{
								global::FUnit.DrivenKey drivenKey2 = new global::FUnit.DrivenKey
								{
									animationCurve = drivenKey.animationCurve,
									driver = value,
									driverAttribute = drivenKey.driverAttribute,
									driven = value2,
									drivenAttribute = drivenKey.drivenAttribute
								};
								if (drivenKey2.IsValid())
								{
									list2.Add(drivenKey2);
								}
							}
						}
						if (num + 1L >= oldKeys.Length)
						{
							break;
						}
						num++;
					}
					return list2.ToArray();
				}
				return list2.ToArray();
			}
			static void ReportInvalidKeys(global::UnityEngine.GameObject gameObject, global::System.Collections.Generic.IDictionary<string, global::UnityEngine.Transform> dictionary, global::FUnit.DrivenKeyController oldKeyController)
			{
				global::FUnit.DrivenKey[] drivenKeys3 = oldKeyController.drivenKeys;
				if (drivenKeys3.Length >= 1)
				{
					long num = 0L;
					while (true)
					{
						global::FUnit.DrivenKey drivenKey = drivenKeys3[(nint)num];
						if (!drivenKey.IsValid() || !dictionary.ContainsKey(drivenKey.driver.name) || !dictionary.ContainsKey(drivenKey.driven.name))
						{
							global::UnityEngine.Debug.LogError($"ドリブンキー移植失敗： <b>{drivenKey}</b> " + "(<b>" + oldKeyController.name + "</b> → <b>" + gameObject.name + "</b>)", oldKeyController.gameObject);
						}
						if (num + 1L >= drivenKeys3.Length)
						{
							break;
						}
						num++;
					}
				}
			}
		}

		private static global::System.Collections.Generic.IDictionary<string, global::UnityEngine.Transform> BuildNameToTransformMap(global::UnityEngine.Transform[] transforms)
		{
			global::System.Collections.Generic.Dictionary<string, global::UnityEngine.Transform> dictionary = new global::System.Collections.Generic.Dictionary<string, global::UnityEngine.Transform>(transforms.Length);
			if (transforms.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					global::UnityEngine.Transform transform = transforms[(nint)num];
					dictionary[transform.name] = transform;
					if (num2 + 1 >= transforms.Length)
					{
						break;
					}
					num++;
					num2++;
				}
				return dictionary;
			}
			return dictionary;
		}

		private static global::System.Collections.Generic.IDictionary<global::UnityEngine.Transform, string> BuildTransformToNameMap(global::UnityEngine.Transform[] transforms)
		{
			global::System.Collections.Generic.Dictionary<global::UnityEngine.Transform, string> dictionary = new global::System.Collections.Generic.Dictionary<global::UnityEngine.Transform, string>(transforms.Length);
			if (transforms.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					global::UnityEngine.Transform transform = transforms[(nint)num];
					dictionary[transform] = transform.name;
					if (num2 + 1 >= transforms.Length)
					{
						break;
					}
					num++;
					num2++;
				}
				return dictionary;
			}
			return dictionary;
		}
	}
}
