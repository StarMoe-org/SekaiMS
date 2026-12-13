using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FUnit.GameObjectExtensions
{
	public static class GameObjectUtil
	{
		public enum SearchOption
		{
			None,
			IgnoreNamespace
		}

		private const global::System.StringComparison NameComparison = global::System.StringComparison.OrdinalIgnoreCase;

		private static char[] namespaceSeparator;

		private static global::UnityEngine.SceneManagement.Scene cachedScene;

		public static void SetScene(global::UnityEngine.SceneManagement.Scene scene)
		{
			cachedScene = scene;
		}

		private static global::UnityEngine.SceneManagement.Scene GetScene()
		{
			if (cachedScene.IsValid())
			{
				return cachedScene;
			}
			return global::UnityEngine.SceneManagement.SceneManager.GetActiveScene();
		}

		public static T AcquireComponent<T>(this global::UnityEngine.GameObject gameObject, bool createIfNotFound = false) where T : global::UnityEngine.Component
		{
			if (gameObject.TryGetComponent<T>(out var component))
			{
				return component;
			}
			if (createIfNotFound)
			{
				return gameObject.AddComponent<T>();
			}
			return null;
		}

		public static global::System.Collections.Generic.IList<global::UnityEngine.Transform> GetAllSceneTransforms()
		{
			global::UnityEngine.GameObject[] rootGameObjects = GetScene().GetRootGameObjects();
			global::System.Collections.Generic.List<global::UnityEngine.Transform> list = new global::System.Collections.Generic.List<global::UnityEngine.Transform>();
			if (rootGameObjects.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					list.AddRange(rootGameObjects[(nint)num].GetComponentsInChildren<global::UnityEngine.Transform>(includeInactive: true));
					if (num2 + 1 >= rootGameObjects.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
				return list;
			}
			return list;
		}

		public static global::System.Collections.Generic.IList<T> FindComponentsOfType<T>() where T : global::UnityEngine.Component
		{
			global::System.Collections.Generic.List<T> list = new global::System.Collections.Generic.List<T>();
			global::UnityEngine.SceneManagement.Scene scene = GetScene();
			if (scene.isLoaded)
			{
				global::UnityEngine.GameObject[] rootGameObjects = scene.GetRootGameObjects();
				if (rootGameObjects.Length < 1)
				{
					return list;
				}
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					list.AddRange(rootGameObjects[(nint)num].GetComponentsInChildren<T>(includeInactive: true));
					if (num2 + 1 >= rootGameObjects.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
				return list;
			}
			return list;
		}

		public static global::System.Collections.Generic.IList<global::UnityEngine.Object> FindComponentsOfType(global::System.Type type)
		{
			global::UnityEngine.GameObject[] rootGameObjects = GetScene().GetRootGameObjects();
			global::System.Collections.Generic.List<global::UnityEngine.Object> list = new global::System.Collections.Generic.List<global::UnityEngine.Object>();
			if (rootGameObjects.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					list.AddRange(rootGameObjects[(nint)num].GetComponentsInChildren(type, includeInactive: true));
					if (num2 + 1 >= rootGameObjects.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
				return list;
			}
			return list;
		}

		public static bool AcquireComponentInChildren<T>(this global::UnityEngine.GameObject gameObject, ref T ioComponent, bool createIfNotFound = false) where T : global::UnityEngine.Component
		{
			if (ioComponent == null)
			{
				ioComponent = gameObject.GetComponentInChildren<T>();
			}
			if (ioComponent == null && createIfNotFound)
			{
				ioComponent = gameObject.AddComponent<T>();
			}
			return ioComponent != null;
		}

		public static string GetPath(this global::UnityEngine.Transform transform, global::UnityEngine.Transform rootNode = null)
		{
			if (!(transform == rootNode))
			{
				if (transform == null)
				{
					return "";
				}
				if (transform.parent == rootNode)
				{
					return transform.name;
				}
				return ConcatenatePath(GetNames(transform, rootNode));
			}
			return "";
			static string ConcatenatePath(global::System.Collections.Generic.List<string> names)
			{
				int count = names.Count;
				switch (count)
				{
				case 0:
					return "";
				default:
				{
					global::System.Text.StringBuilder stringBuilder = new global::System.Text.StringBuilder(GetBuilderCapacity(names));
					global::System.Text.StringBuilder stringBuilder2 = stringBuilder.Append(names[count + -1]);
					if (count + -2 >= 0)
					{
						int num = count + -1;
						while (true)
						{
							global::System.Text.StringBuilder stringBuilder3 = stringBuilder.Append('/');
							global::System.Text.StringBuilder stringBuilder4 = stringBuilder.Append(names[num + -1]);
							if (num + -1 <= 0)
							{
								break;
							}
							num += -1;
						}
						return stringBuilder.ToString();
					}
					return stringBuilder.ToString();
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
			static global::System.Collections.Generic.List<string> GetNames(global::UnityEngine.Transform transform3, UnityEngine.Object obj)
			{
				global::System.Collections.Generic.List<string> list = new global::System.Collections.Generic.List<string>(20);
				global::UnityEngine.Transform transform2 = transform3;
				while (transform2 != obj)
				{
					if (!(transform2 != null))
					{
						return list;
					}
					list.Add(transform2.name);
					transform2 = transform2.parent;
				}
				return list;
			}
		}

		public static global::System.Collections.Generic.IList<global::UnityEngine.Transform> GetAllBones(this global::UnityEngine.GameObject rootObject)
		{
			global::UnityEngine.SkinnedMeshRenderer[] componentsInChildren = rootObject.GetComponentsInChildren<global::UnityEngine.SkinnedMeshRenderer>(includeInactive: true);
			global::System.Collections.Generic.HashSet<global::UnityEngine.Transform> hashSet = new global::System.Collections.Generic.HashSet<global::UnityEngine.Transform>();
			if (componentsInChildren.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					global::UnityEngine.Transform[] bones = componentsInChildren[(nint)num].bones;
					int num3 = bones.Length;
					if (num3 >= 1)
					{
						long num4 = 0L;
						uint num5 = (uint)num3;
						while (true)
						{
							if ((uint)num4 >= num5)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							if (hashSet == null)
							{
								throw new global::System.NullReferenceException();
							}
							bool flag = hashSet.Add(bones[(nint)num4]);
							int num6 = bones.Length;
							if (num4 + 1L >= num6)
							{
								break;
							}
							num4++;
							num5 = (uint)num6;
						}
					}
					if (num2 + 1 >= componentsInChildren.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
			}
			foreach (global::UnityEngine.Transform boneRootChild in GetBoneRootChildren(rootObject.transform))
			{
				bool flag2 = hashSet.Add(boneRootChild);
			}
			return new global::System.Collections.Generic.List<global::UnityEngine.Transform>(hashSet);
			static void AddChildren(global::System.Collections.Generic.List<global::UnityEngine.Transform> list, global::UnityEngine.Transform parent)
			{
				int childCount = parent.childCount;
				if (childCount >= 1)
				{
					int num7 = 0;
					while (true)
					{
						list.AddRange(parent.GetChild(num7).GetComponentsInChildren<global::UnityEngine.Transform>(includeInactive: true));
						if (childCount == num7 + 1)
						{
							break;
						}
						num7++;
					}
				}
			}
			static global::System.Collections.Generic.IList<global::UnityEngine.Transform> GetBoneRootChildren(global::UnityEngine.Transform rootTransform)
			{
				global::System.Collections.Generic.List<global::UnityEngine.Transform> list = new global::System.Collections.Generic.List<global::UnityEngine.Transform>();
				int childCount = rootTransform.childCount;
				if (childCount >= 1)
				{
					int num7 = 0;
					while (true)
					{
						global::UnityEngine.Transform child = rootTransform.GetChild(num7);
						if (!(child.name != "Reference"))
						{
							AddChildren(list, child);
						}
						if (childCount == num7 + 1)
						{
							break;
						}
						num7++;
					}
					return list;
				}
				return list;
			}
		}

		public static global::System.Collections.Generic.IList<global::UnityEngine.Transform> FindAllChildrenBySubstring(this global::UnityEngine.GameObject rootObject, string substring)
		{
			global::System.Collections.Generic.List<global::UnityEngine.Transform> list = new global::System.Collections.Generic.List<global::UnityEngine.Transform>();
			rootObject.FindAllChildrenBySubstring(substring, list);
			return list;
		}

		public static void FindAllChildrenBySubstring(this global::UnityEngine.GameObject rootObject, string substring, global::System.Collections.Generic.ICollection<global::UnityEngine.Transform> outChildren)
		{
			global::UnityEngine.Transform[] componentsInChildren = rootObject.GetComponentsInChildren<global::UnityEngine.Transform>();
			int num = componentsInChildren.Length;
			if (num < 1)
			{
				return;
			}
			if (num == 0)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			long num2 = 0L;
			int num3 = 0;
			while (true)
			{
				global::UnityEngine.Transform transform = componentsInChildren[(nint)num2];
				if (transform.name.Contains(substring, global::System.StringComparison.OrdinalIgnoreCase))
				{
					outChildren.Add(transform);
				}
				if (num3 + 1 == num)
				{
					return;
				}
				if ((uint)(num3 + 1) >= (uint)componentsInChildren.Length)
				{
					break;
				}
				num2 = (uint)(num3 + 1);
				num3++;
			}
			throw new global::System.IndexOutOfRangeException();
		}

		public static global::UnityEngine.Transform FindBoneByAnySubstring(this global::UnityEngine.GameObject rootObject, string[] substrings)
		{
			int num = substrings.Length;
			global::UnityEngine.Transform transform;
			if (num >= 1)
			{
				if ((long)(uint)num == 0L)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				long num2 = 0L;
				while (true)
				{
					transform = rootObject.FindBoneBySubstring(substrings[(nint)num2]);
					if (transform != null)
					{
						break;
					}
					if ((uint)num + -1L == num2)
					{
						transform = null;
						break;
					}
					if ((uint)(num2 + 1L) >= (uint)substrings.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					num2++;
				}
			}
			else
			{
				transform = null;
			}
			return transform;
		}

		public static global::UnityEngine.Transform FindBoneBySubstring(this global::UnityEngine.GameObject rootObject, string substring)
		{
			global::System.Collections.Generic.IEnumerator<global::UnityEngine.Transform> enumerator = rootObject.GetAllBones().GetEnumerator();
			global::UnityEngine.Transform transform;
			global::System.Exception ex2;
			try
			{
				while (enumerator.MoveNext())
				{
					transform = enumerator.Current;
					if (transform.name.Contains(substring, global::System.StringComparison.OrdinalIgnoreCase))
					{
						goto IL_009d;
					}
				}
			}
			catch (global::System.Exception ex)
			{
				ex2 = ex;
				goto IL_00d3;
			}
			ex2 = null;
			IL_00d3:
			if (enumerator != null)
			{
				transform = null;
				goto IL_00f5;
			}
			transform = null;
			goto IL_0104;
			IL_009d:
			if (enumerator != null)
			{
				ex2 = null;
				goto IL_00f5;
			}
			ex2 = null;
			IL_0104:
			if (ex2 == null)
			{
				return transform;
			}
			throw ex2;
			IL_00f5:
			enumerator.Dispose();
			goto IL_0104;
		}

		public static global::UnityEngine.Transform FindBoneByName(this global::UnityEngine.GameObject rootObject, string name)
		{
			global::System.Collections.Generic.IEnumerator<global::UnityEngine.Transform> enumerator = rootObject.GetAllBones().GetEnumerator();
			global::UnityEngine.Transform transform;
			global::System.Exception ex2;
			try
			{
				while (enumerator.MoveNext())
				{
					transform = enumerator.Current;
					if (transform.name.Equals(name, global::System.StringComparison.OrdinalIgnoreCase))
					{
						goto IL_009d;
					}
				}
			}
			catch (global::System.Exception ex)
			{
				ex2 = ex;
				goto IL_00d3;
			}
			ex2 = null;
			IL_00d3:
			if (enumerator != null)
			{
				transform = null;
				goto IL_00f5;
			}
			transform = null;
			goto IL_0104;
			IL_009d:
			if (enumerator != null)
			{
				ex2 = null;
				goto IL_00f5;
			}
			ex2 = null;
			IL_0104:
			if (ex2 == null)
			{
				return transform;
			}
			throw ex2;
			IL_00f5:
			enumerator.Dispose();
			goto IL_0104;
		}

		public static global::UnityEngine.Transform FindChildByName(this global::UnityEngine.GameObject root, string name, SearchOption searchOptions = SearchOption.IgnoreNamespace)
		{
			return root.FindChildComponentByName<global::UnityEngine.Transform>(name, searchOptions);
		}

		public static T FindObjectByName<T>(this global::System.Collections.Generic.IList<T> unityObjects, string nameToFind, SearchOption searchOptions = SearchOption.IgnoreNamespace) where T : UnityEngine.Object
		{
			bool flag = unityObjects.TryFindObjectByName(nameToFind, out var result, searchOptions);
			return result;
		}

		public static bool TryFindObjectByName<T>(this global::System.Collections.Generic.IList<T> unityObjects, string nameToFind, out T result, SearchOption searchOptions = SearchOption.IgnoreNamespace) where T : UnityEngine.Object
		{
			string value = ((searchOptions == SearchOption.IgnoreNamespace) ? RemoveNamespaceFromName(nameToFind) : nameToFind);
			int count = unityObjects.Count;
			bool result2;
			if (count >= 1)
			{
				int num = 0;
				result2 = true;
				while (true)
				{
					T val = unityObjects[num];
					if (!(val == null))
					{
						string text = val.name;
						if (searchOptions == SearchOption.IgnoreNamespace)
						{
							text = RemoveNamespaceFromName(text);
						}
						if (text.Equals(value, global::System.StringComparison.OrdinalIgnoreCase))
						{
							result = val;
							break;
						}
					}
					if (num + 1 != count)
					{
						int num2 = num + 1;
						result2 = num + 1 < count;
						num = num2;
						continue;
					}
					result2 = num + 1 < count;
					result = null;
					break;
				}
			}
			else
			{
				result2 = false;
				result = null;
			}
			return result2;
		}

		public static bool LazyTryFindChild(this global::UnityEngine.Transform root, string fullChildPath, string childName, ref global::System.Collections.Generic.IDictionary<string, global::UnityEngine.Transform> nameToChildMap, out global::UnityEngine.Transform child)
		{
			child = root.Find(fullChildPath);
			if (child != null)
			{
				return true;
			}
			global::System.Collections.Generic.IDictionary<string, global::UnityEngine.Transform> dictionary = nameToChildMap;
			if (dictionary == null)
			{
				nameToChildMap = root.GetComponentsInChildren<global::UnityEngine.Transform>(includeInactive: true).BuildNameToObjectMap();
				dictionary = nameToChildMap;
			}
			return dictionary.TryGetValue(childName, out child);
		}

		public static T FindChildComponentByName<T>(this global::UnityEngine.GameObject rootObject, string nameToFind, SearchOption searchOptions = SearchOption.IgnoreNamespace) where T : global::UnityEngine.Component
		{
			return rootObject.GetComponentsInChildren<T>(includeInactive: true).FindObjectByName(nameToFind, searchOptions);
		}

		public static global::System.Collections.Generic.IDictionary<string, T> BuildNameToComponentMap<T>(this global::UnityEngine.GameObject rootObject, bool includeInactive, bool removeNamespace = true, bool ignoreCase = true) where T : global::UnityEngine.Component
		{
			return rootObject.GetComponentsInChildren<T>(includeInactive).BuildNameToObjectMap(removeNamespace, ignoreCase);
		}

		public static global::System.Collections.Generic.IDictionary<string, T> BuildNameToObjectMap<T>(this global::System.Collections.Generic.IList<T> unityObjects, bool removeNamespace = true, bool ignoreCase = true) where T : UnityEngine.Object
		{
			int count = unityObjects.Count;
			global::System.Collections.Generic.Dictionary<string, T> dictionary;
			if (ignoreCase)
			{
				dictionary = new global::System.Collections.Generic.Dictionary<string, T>(count, global::System.StringComparer.OrdinalIgnoreCase);
				if (removeNamespace)
				{
					goto IL_0084;
				}
			}
			else
			{
				dictionary = new global::System.Collections.Generic.Dictionary<string, T>(count);
				if (removeNamespace)
				{
					goto IL_0084;
				}
			}
			foreach (T unityObject in unityObjects)
			{
				T current = unityObject;
				dictionary[current.name] = current;
			}
			return dictionary;
			IL_0084:
			foreach (T unityObject2 in unityObjects)
			{
				T current2 = unityObject2;
				dictionary[RemoveNamespaceFromName(current2.name)] = current2;
			}
			return dictionary;
		}

		public static global::System.Collections.Generic.IList<T> FindChildComponentsByName<T>(this global::UnityEngine.GameObject root, string[] names, SearchOption searchOptions = SearchOption.IgnoreNamespace) where T : global::UnityEngine.Component
		{
			T[] componentsInChildren = root.GetComponentsInChildren<T>();
			global::System.Collections.Generic.List<T> list = new global::System.Collections.Generic.List<T>();
			int num = componentsInChildren.Length;
			if (num >= 1)
			{
				long num2 = 0L;
				int num3 = 0;
				while (true)
				{
					T item = componentsInChildren[(nint)num2];
					string childName = item.gameObject.name;
					if (searchOptions == SearchOption.IgnoreNamespace)
					{
						childName = RemoveNamespaceFromName(childName);
						if (global::System.Array.Exists(names, (string searchName) => RemoveNamespaceFromName(searchName).Equals(childName, global::System.StringComparison.OrdinalIgnoreCase)))
						{
							list.Add(item);
						}
					}
					else if (global::System.Array.Exists(names, (string searchName) => searchName.Equals(childName, global::System.StringComparison.OrdinalIgnoreCase)))
					{
						list.Add(item);
					}
					if (num == num3 + 1)
					{
						break;
					}
					num2 = (uint)(num3 + 1);
					num3++;
				}
				return list;
			}
			return list;
		}

		public static global::System.Collections.Generic.List<T> FindChildComponentsByRegularExpression<T>(this global::UnityEngine.GameObject rootObject, string pattern, global::System.Text.RegularExpressions.RegexOptions regexOptions = global::System.Text.RegularExpressions.RegexOptions.IgnoreCase, bool includeInactive = true) where T : global::UnityEngine.Component
		{
			global::System.Collections.Generic.List<T> list = new global::System.Collections.Generic.List<T>();
			global::System.Text.RegularExpressions.Regex regex = new global::System.Text.RegularExpressions.Regex(pattern, regexOptions);
			T[] componentsInChildren = rootObject.GetComponentsInChildren<T>(includeInactive);
			int num = componentsInChildren.Length;
			if (num >= 1)
			{
				if (num == 0)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				long num2 = 0L;
				int num3 = 0;
				while (true)
				{
					T item = componentsInChildren[(nint)num2];
					if (regex.IsMatch(item.name))
					{
						list.Add(item);
					}
					if (num + -1 == num3)
					{
						return list;
					}
					if ((uint)(num3 + 1) >= (uint)componentsInChildren.Length)
					{
						break;
					}
					num2 = (uint)(num3 + 1);
					num3++;
				}
				throw new global::System.IndexOutOfRangeException();
			}
			return list;
		}

		public static global::System.Collections.Generic.IList<global::UnityEngine.Transform> FindChildrenByName(this global::UnityEngine.GameObject root, string[] names, SearchOption searchOptions = SearchOption.IgnoreNamespace)
		{
			return root.FindChildComponentsByName<global::UnityEngine.Transform>(names, searchOptions);
		}

		public static global::UnityEngine.GameObject FindByInstanceID(int instanceIDToFind)
		{
			global::System.Collections.Generic.IList<global::UnityEngine.Transform> list = FindComponentsOfType<global::UnityEngine.Transform>();
			int count = list.Count;
			global::UnityEngine.GameObject gameObject;
			if (count >= 1)
			{
				int num = 0;
				while (true)
				{
					gameObject = list[num].gameObject;
					if (gameObject.GetInstanceID() == instanceIDToFind)
					{
						break;
					}
					if (num + 1 != count)
					{
						num++;
						continue;
					}
					gameObject = null;
					break;
				}
			}
			else
			{
				gameObject = null;
			}
			return gameObject;
		}

		public static string RemoveNamespaceFromName(string name)
		{
			int num = ((name != null) ? name : "").LastIndexOf(':');
			if (num != -1)
			{
				return ((name != null) ? name : "").Substring(num + 1);
			}
			return (name != null) ? name : "";
		}

		public static int GetTransformDepth(this global::UnityEngine.Transform transform)
		{
			global::UnityEngine.Transform transform2 = transform;
			int num = 0;
			while (transform2 != null)
			{
				transform2 = transform2.parent;
				num++;
			}
			return num;
		}

		[global::System.Diagnostics.ConditionalAttribute("ENABLE_PROFILING")]
		private static void BeginProfileSample(string name)
		{
		}

		[global::System.Diagnostics.ConditionalAttribute("ENABLE_PROFILING")]
		private static void EndProfileSample()
		{
		}
	}
}
