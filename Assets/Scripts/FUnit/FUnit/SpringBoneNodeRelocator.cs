using System;
using System.Collections.Generic;
using FUnit.GameObjectExtensions;
using UnityEngine;

namespace FUnit
{
	public class SpringBoneNodeRelocator : global::UnityEngine.MonoBehaviour
	{
		[global::System.SerializableAttribute]
		public class SpringBoneEntry
		{
			public SpringBone springBone;

			public string tailMarker;

			public string pivotNode;

			public string[] sphereColliders;

			public string[] capsuleColliders;

			public string[] panelColliders;

			public static SpringBoneEntry CreateFromBone(SpringBone springBone)
			{
				return new SpringBoneEntry(springBone);
			}

			public static void RelocateNodes(global::UnityEngine.GameObject root, global::System.Collections.Generic.IList<global::FUnit.SpringBoneNodeRelocator.SpringBoneEntry> relocators)
			{
				global::System.Collections.Generic.IDictionary<string, global::UnityEngine.Transform> map = root.BuildNameToComponentMap<global::UnityEngine.Transform>(includeInactive: true);
				global::System.Collections.Generic.IDictionary<string, global::FUnit.SpringSphereCollider> map2 = root.BuildNameToComponentMap<SpringSphereCollider>(includeInactive: true);
				global::System.Collections.Generic.IDictionary<string, global::FUnit.SpringCapsuleCollider> map3 = root.BuildNameToComponentMap<SpringCapsuleCollider>(includeInactive: true);
				global::System.Collections.Generic.IDictionary<string, global::FUnit.SpringPanelCollider> map4 = root.BuildNameToComponentMap<SpringPanelCollider>(includeInactive: true);
				foreach (SpringBoneEntry relocator in relocators)
				{
					SpringBone springBone = relocator.springBone;
					springBone.tailMarker = FindChild(map, relocator.tailMarker, root);
					springBone.pivotNode = FindChild(map, relocator.pivotNode, root);
					springBone.sphereColliders = FindComponents<SpringSphereCollider>(map2, relocator.sphereColliders, root);
					springBone.capsuleColliders = FindComponents<SpringCapsuleCollider>(map3, relocator.capsuleColliders, root);
					springBone.panelColliders = FindComponents<SpringPanelCollider>(map4, relocator.panelColliders, root);
				}
				static global::UnityEngine.Transform FindChild(global::System.Collections.Generic.IDictionary<string, global::UnityEngine.Transform> dictionary, string name, global::UnityEngine.GameObject gameObject)
				{
					if (string.IsNullOrWhiteSpace(name))
					{
						return null;
					}
					if (dictionary.TryGetValue(name, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("<b>" + gameObject.name + "</b> : 子供が見つかりません: <b>" + name + "</b>", gameObject);
					return null;
				}
				static T[] FindComponents<T>(global::System.Collections.Generic.IDictionary<string, T> dictionary, string[] names, global::UnityEngine.GameObject gameObject)
				{
					if (names != null)
					{
						if (names.Length == 0)
						{
							return global::System.Array.Empty<T>();
						}
						global::System.Collections.Generic.List<T> list = new global::System.Collections.Generic.List<T>(names.Length);
						int num = names.Length;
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
								if (dictionary == null)
								{
									throw new global::System.NullReferenceException();
								}
								string text = names[(nint)num2];
								if (dictionary.TryGetValue(text, out var valueLocal2))
								{
									list.Add(valueLocal2);
								}
								else
								{
									global::UnityEngine.Debug.LogError($"<b>{gameObject}</b> : 子供が見つかりません: <b>{text}</b>", gameObject);
								}
								int num4 = names.Length;
								if (num2 + 1L >= num4)
								{
									break;
								}
								num2++;
								num3 = (uint)num4;
							}
							return list.ToArray();
						}
						return list.ToArray();
					}
					return global::System.Array.Empty<T>();
				}
			}

			public void RelocateNodes(global::UnityEngine.GameObject root)
			{
				global::UnityEngine.GameObject rootObject = FindRoot(root, springBone);
				springBone.tailMarker = FindChild(rootObject, tailMarker);
				string name = pivotNode;
				springBone.pivotNode = FindChild(rootObject, name);
				string[] componentNames = sphereColliders;
				springBone.sphereColliders = FindComponents<SpringSphereCollider>(rootObject, componentNames);
				string[] componentNames2 = capsuleColliders;
				springBone.capsuleColliders = FindComponents<SpringCapsuleCollider>(rootObject, componentNames2);
				string[] componentNames3 = panelColliders;
				springBone.panelColliders = FindComponents<SpringPanelCollider>(rootObject, componentNames3);
				static global::UnityEngine.Transform FindChild(global::UnityEngine.GameObject root2, string text)
				{
					if (string.IsNullOrEmpty(text))
					{
						return null;
					}
					return root2.FindChildByName(text);
				}
				static T[] FindComponents<T>(global::UnityEngine.GameObject gameObject, string[] array) where T : global::UnityEngine.Component
				{
					if (array != null)
					{
						T[] componentsInChildren = gameObject.GetComponentsInChildren<T>(includeInactive: true);
						global::System.Collections.Generic.List<T> list = new global::System.Collections.Generic.List<T>(array.Length);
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
								if (componentsInChildren.Length >= 1)
								{
									string text = array[(nint)num2];
									long num4 = 0L;
									int num5 = 0;
									while (true)
									{
										T item = componentsInChildren[(nint)num4];
										if (item.name == text)
										{
											list.Add(item);
											break;
										}
										if (num5 + 1 >= componentsInChildren.Length)
										{
											break;
										}
										num4 = (uint)(num5 + 1);
										num5++;
									}
								}
								int num6 = array.Length;
								if (num2 + 1L >= num6)
								{
									break;
								}
								num2++;
								num3 = (uint)num6;
							}
							return list.ToArray();
						}
						return list.ToArray();
					}
					return global::System.Array.Empty<T>();
				}
			}

			public override string ToString()
			{
				if (springBone != null)
				{
					return springBone.name;
				}
				return "<null>";
			}

			private SpringBoneEntry(SpringBone springBone)
			{
				this.springBone = springBone;
				tailMarker = ((!(springBone.tailMarker != null)) ? "" : springBone.tailMarker.name);
				pivotNode = ((!(springBone.pivotNode != null)) ? "" : springBone.pivotNode.name);
				sphereColliders = GetComponentNames<SpringSphereCollider>(springBone.sphereColliders);
				capsuleColliders = GetComponentNames<SpringCapsuleCollider>(springBone.capsuleColliders);
				panelColliders = GetComponentNames<SpringPanelCollider>(springBone.panelColliders);
				static string[] GetComponentNames<T>(T[] components) where T : global::UnityEngine.Component
				{
					if (components != null)
					{
						global::System.Collections.Generic.List<string> list = new global::System.Collections.Generic.List<string>(components.Length);
						if (components.Length >= 1)
						{
							long num = 0L;
							while (true)
							{
								T val = components[(nint)num];
								if (val != null)
								{
									list.Add(val.name);
								}
								if (num + 1L >= components.Length)
								{
									break;
								}
								num++;
							}
							return list.ToArray();
						}
						return list.ToArray();
					}
					return global::System.Array.Empty<string>();
				}
			}

			private static global::UnityEngine.GameObject FindRoot(global::UnityEngine.GameObject inputRoot, global::UnityEngine.Component springBone)
			{
				if (inputRoot != null)
				{
					return inputRoot;
				}
				SpringManager componentInParent = springBone.GetComponentInParent<SpringManager>();
				return ((!(componentInParent != null)) ? ((global::UnityEngine.Component)springBone.transform.root) : ((global::UnityEngine.Component)componentInParent)).gameObject;
			}
		}

		public SpringBoneEntry[] entries;

		public void RelocateNodes(global::UnityEngine.GameObject rootObject = null)
		{
			SpringBoneEntry[] array = entries;
			if (array == null || array.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				array[(nint)num].RelocateNodes(rootObject);
				if (num2 + 1 >= array.Length)
				{
					break;
				}
				num++;
				num2++;
			}
		}
	}
}
