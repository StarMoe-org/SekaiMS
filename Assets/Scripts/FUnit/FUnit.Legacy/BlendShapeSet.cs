using System;
using System.Collections.Generic;
using FUnit.GameObjectExtensions;
using UnityEngine;

namespace FUnit.Legacy
{
	[global::System.SerializableAttribute]
	public class BlendShapeSet : IMorphObjectMapper
	{
		public class RendererAndTargetIndex
		{
			public readonly global::UnityEngine.SkinnedMeshRenderer rendererComponent;

			public readonly int targetIndex;

			public readonly int targetCount;

			public RendererAndTargetIndex(global::UnityEngine.SkinnedMeshRenderer rendererComponent, int targetIndex, int targetCount)
			{
				this.rendererComponent = rendererComponent;
				this.targetIndex = targetIndex;
				this.targetCount = targetCount;
			}
		}

		[global::System.SerializableAttribute]
		internal struct BlendShapeNames
		{
			public string baseObjectName;

			public string[] targetNames;
		}

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.SkinnedMeshRenderer[] blendShapeRenderers = global::System.Array.Empty<global::UnityEngine.SkinnedMeshRenderer>();

		[global::UnityEngine.SerializeField]
		private BlendShapeNames[] blendShapeNames = global::System.Array.Empty<BlendShapeNames>();

		[global::UnityEngine.SerializeField]
		private int[] blendShapeTargetCounts = global::System.Array.Empty<int>();

		private global::System.Collections.Generic.Dictionary<string, string[]> blendShapeNameMap = new global::System.Collections.Generic.Dictionary<string, string[]>();

		private global::System.Collections.Generic.Dictionary<string, int> blendShapeRendererMap = new global::System.Collections.Generic.Dictionary<string, int>();

		private global::System.Collections.Generic.Dictionary<string, int> blendShapeTargetMap = new global::System.Collections.Generic.Dictionary<string, int>();

		public int BaseObjectCount => blendShapeRenderers.Length;

		public global::UnityEngine.SkinnedMeshRenderer GetRenderer(string rendererName)
		{
			int num = FindObjectNameInMap(blendShapeRendererMap, rendererName);
			if ((uint)num >> 31 << 31 == 0)
			{
				return blendShapeRenderers[num];
			}
			return null;
		}

		public global::UnityEngine.SkinnedMeshRenderer GetRenderer(int inIndex)
		{
			if ((uint)inIndex >> 31 << 31 == 0)
			{
				global::UnityEngine.SkinnedMeshRenderer[] array = blendShapeRenderers;
				if (array.Length <= inIndex)
				{
					return null;
				}
				return array[inIndex];
			}
			return null;
		}

		public RendererAndTargetIndex FindRendererAndIndexFromTargetName(string targetName)
		{
			foreach (global::System.Collections.Generic.KeyValuePair<string, string[]> itemLocal2 in blendShapeNameMap)
			{
				if (!global::System.Array.Exists(match: (string item) => targetName.Equals(item, global::System.StringComparison.OrdinalIgnoreCase), array: itemLocal2.Value))
				{
					continue;
				}
				int num = blendShapeRendererMap[itemLocal2.Key];
				global::UnityEngine.SkinnedMeshRenderer[] array = blendShapeRenderers;
				if ((uint)num >= (uint)array.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				global::System.Collections.Generic.Dictionary<string, int> dictionary = blendShapeTargetMap;
				if (dictionary == null)
				{
					throw new global::System.NullReferenceException();
				}
				string key = targetName;
				global::UnityEngine.SkinnedMeshRenderer skinnedMeshRenderer = array[num];
				int num2 = dictionary[key];
				bool flag = skinnedMeshRenderer != null;
				if (num2 == -1)
				{
					return null;
				}
				if (!flag)
				{
					return null;
				}
				return new RendererAndTargetIndex(skinnedMeshRenderer, num2, GetTargetCount(num));
			}
			return null;
		}

		public int GetBaseObjectIndex(string inRendererName)
		{
			return FindObjectNameInMap(blendShapeRendererMap, inRendererName);
		}

		public int GetTargetCount(int inBaseObjectIndex)
		{
			if ((uint)inBaseObjectIndex >> 31 << 31 == 0)
			{
				int[] array = blendShapeTargetCounts;
				if (array.Length <= inBaseObjectIndex)
				{
					return 0;
				}
				return array[inBaseObjectIndex];
			}
			return 0;
		}

		public int GetTargetIndex(int inBaseObjectIndex, string inTargetName)
		{
			return FindObjectNameInMap(blendShapeTargetMap, inTargetName);
		}

		public int GetTargetIndex(string inTargetName)
		{
			return FindObjectNameInMap(blendShapeTargetMap, inTargetName);
		}

		public string GetTargetName(int baseObjectIndex, int targetIndex)
		{
			if ((uint)baseObjectIndex >> 31 << 31 == 0)
			{
				BlendShapeNames[] array = blendShapeNames;
				int num = array.Length;
				if (num <= baseObjectIndex)
				{
					return "";
				}
				if ((uint)baseObjectIndex >= (uint)num)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				if ((uint)targetIndex >> 31 << 31 != 0)
				{
					return "";
				}
				string[] targetNames = array[baseObjectIndex].targetNames;
				if (targetNames.Length <= targetIndex)
				{
					return "";
				}
				return targetNames[targetIndex];
			}
			return "";
		}

		public void RebuildDictionaries()
		{
			int num = blendShapeRenderers.Length;
			blendShapeRendererMap = new global::System.Collections.Generic.Dictionary<string, int>(num);
			if (num >= 1)
			{
				long num2 = 0L;
				int num3 = 0;
				while (true)
				{
					global::UnityEngine.SkinnedMeshRenderer skinnedMeshRenderer = blendShapeRenderers[(nint)num2];
					blendShapeRendererMap.Add(skinnedMeshRenderer.name, num3);
					if (num == num3 + 1)
					{
						break;
					}
					num2 = (uint)(num3 + 1);
					num3++;
				}
			}
			blendShapeTargetMap = new global::System.Collections.Generic.Dictionary<string, int>(GetTotalTargetNameCount(blendShapeNames));
			if (num >= 1)
			{
				long num4 = 0L;
				int num5 = 0;
				while (true)
				{
					string[] targetNames = blendShapeNames[(nint)num4].targetNames;
					int num6 = targetNames.Length;
					if (num6 >= 1)
					{
						if ((long)(uint)num6 == 0L)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						long num7 = 0L;
						int num8 = 0;
						while (true)
						{
							global::System.Collections.Generic.Dictionary<string, int> dictionary = blendShapeTargetMap;
							if (dictionary == null)
							{
								throw new global::System.NullReferenceException();
							}
							dictionary.Add(targetNames[(nint)num7], num8);
							if ((uint)num6 + -1L == num7)
							{
								break;
							}
							if ((uint)(num7 + 1L) >= (uint)targetNames.Length)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							num7++;
							num8++;
						}
					}
					if (num5 + 1 == num)
					{
						break;
					}
					num4 = (uint)(num5 + 1);
					num5++;
				}
			}
			blendShapeNameMap = new global::System.Collections.Generic.Dictionary<string, string[]>(num);
			if (num < 1)
			{
				return;
			}
			long num9 = 0L;
			while (true)
			{
				BlendShapeNames[] array = blendShapeNames;
				if ((uint)num9 >= (uint)array.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				global::System.Collections.Generic.Dictionary<string, string[]> dictionary2 = blendShapeNameMap;
				if (dictionary2 == null)
				{
					throw new global::System.NullReferenceException();
				}
				dictionary2.Add(array[(nint)num9].baseObjectName, array[(nint)num9].targetNames);
				if ((uint)num == num9 + 1L)
				{
					break;
				}
				num9++;
			}
			static int GetTotalTargetNameCount(BlendShapeNames[] blendShapeNames)
			{
				int num10 = blendShapeNames.Length;
				if (num10 >= 1)
				{
					int num11 = 0;
					long num12 = 0L;
					int num13 = 0;
					int num14;
					while (true)
					{
						if (num10 == num11)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						num14 = blendShapeNames[(nint)num12].targetNames.Length;
						if (num10 == num11 + 1)
						{
							break;
						}
						num12 = (uint)(num11 + 1);
						num11++;
						num13 += num14;
					}
					return num13 + num14;
				}
				return 0;
			}
		}

		public void HideTargetRenderers(global::UnityEngine.GameObject rootObject)
		{
			DisableRenderersByName(rootObject, new global::System.Collections.Generic.List<string>(blendShapeTargetMap.Keys));
		}

		public void ResetAllTargets()
		{
			global::UnityEngine.SkinnedMeshRenderer[] array = blendShapeRenderers;
			long num = 0L;
			int num2 = 0;
			while (num < array.Length)
			{
				global::UnityEngine.SkinnedMeshRenderer skinnedMeshRenderer = array[(nint)num];
				int targetCount = GetTargetCount(num2);
				if (targetCount >= 1)
				{
					int num3 = 0;
					while (true)
					{
						skinnedMeshRenderer.SetBlendShapeWeight(num3, 0f);
						if (targetCount == num3 + 1)
						{
							break;
						}
						num3++;
					}
				}
				array = blendShapeRenderers;
				num++;
				num2++;
			}
		}

		private static void DisableRenderersByName(global::UnityEngine.GameObject inRootObject, global::System.Collections.Generic.IList<string> inNameList)
		{
			foreach (string inName in inNameList)
			{
				global::UnityEngine.Renderer renderer = inRootObject.FindChildComponentByName<global::UnityEngine.Renderer>(inName);
				if (renderer != null)
				{
					renderer.enabled = false;
				}
			}
		}

		private static int FindObjectNameInMap(global::System.Collections.Generic.Dictionary<string, int> inMap, string inName)
		{
			if (inMap.TryGetValue(inName, out var value))
			{
				return value;
			}
			string a = global::FUnit.GameObjectExtensions.GameObjectUtil.RemoveNamespaceFromName(inName);
			global::System.Collections.Generic.Dictionary<string, int>.Enumerator enumerator = inMap.GetEnumerator();
			while (true)
			{
				bool flag;
				try
				{
					if (enumerator.MoveNext())
					{
						flag = string.Equals(a, global::FUnit.GameObjectExtensions.GameObjectUtil.RemoveNamespaceFromName(enumerator.Current.Key), global::System.StringComparison.OrdinalIgnoreCase);
						goto IL_00e9;
					}
				}
				catch (global::System.Exception ex)
				{
					enumerator.Dispose();
					if (ex == null)
					{
						break;
					}
					throw;
				}
				enumerator.Dispose();
				break;
				IL_00e9:
				if (!flag)
				{
					continue;
				}
				((global::System.Collections.Generic.Dictionary<string, int>.Enumerator)enumerator).Dispose();
				return enumerator.Current.Value;
			}
			return -1;
		}

		private static string RemoveNamespacesFromTargetName(string inObjectName)
		{
			string[] array = inObjectName.Split(new char[1] { '.' }, global::System.StringSplitOptions.None);
			int num = array.Length;
			if (num == 0)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			return array[num + -1];
		}
	}
}
