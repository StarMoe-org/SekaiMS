using System;
using System.Collections.Generic;
using UnityEngine;

namespace FUnit.Legacy
{
	public class FacialPresetController : global::UnityEngine.MonoBehaviour
	{
		private class Preset
		{
			private readonly global::System.Collections.Generic.List<global::FUnit.Legacy.FacialPresetController.PresetObjectInfo> toggleObjects;

			private readonly global::System.Collections.Generic.List<global::FUnit.Legacy.FacialPresetController.PresetBlendShapeInfo> blendShapes;

			private Preset(global::System.Collections.Generic.List<global::FUnit.Legacy.FacialPresetController.PresetObjectInfo> sourceToggleObjects, global::System.Collections.Generic.List<global::FUnit.Legacy.FacialPresetController.PresetBlendShapeInfo> sourceBlendShapes)
			{
				toggleObjects = sourceToggleObjects;
				blendShapes = sourceBlendShapes;
			}

			public void Apply()
			{
				toggleObjects.ForEach((PresetObjectInfo item) =>
				{
					item.Apply();
				});
				blendShapes.ForEach((PresetBlendShapeInfo item) =>
				{
					item.Apply();
				});
			}

			public static Preset BuildFromEntry(global::UnityEngine.GameObject rootObject, BlendShapeSet blendShapeSet, global::System.Collections.Generic.IList<string> entryValues)
			{
				global::System.Collections.Generic.List<global::FUnit.Legacy.FacialPresetController.PresetObjectInfo> list = new global::System.Collections.Generic.List<global::FUnit.Legacy.FacialPresetController.PresetObjectInfo>();
				global::System.Collections.Generic.List<global::FUnit.Legacy.FacialPresetController.PresetBlendShapeInfo> list2 = new global::System.Collections.Generic.List<global::FUnit.Legacy.FacialPresetController.PresetBlendShapeInfo>();
				global::System.Collections.Generic.IEnumerator<string> enumerator = entryValues.GetEnumerator();
				global::System.Exception ex2;
				int num;
				try
				{
					while (enumerator.MoveNext())
					{
						PresetObjectSourceInfo presetObjectSourceInfo = PresetObjectSourceInfo.ParseFromString(enumerator.Current);
						if (presetObjectSourceInfo == null || BuildBlendShapeEntry(blendShapeSet, presetObjectSourceInfo, list2) || BuildToggleObjectEntry(rootObject, presetObjectSourceInfo, list))
						{
							continue;
						}
						global::UnityEngine.Debug.LogError("Facial Preset: Can't find " + presetObjectSourceInfo.namePattern);
						goto IL_013b;
					}
				}
				catch (global::System.Exception ex)
				{
					ex2 = ex;
					if (enumerator != null)
					{
						num = 0;
						enumerator.Dispose();
						goto IL_01bb;
					}
					num = 0;
					goto IL_01bb;
				}
				if (enumerator != null)
				{
					ex2 = null;
					num = 7;
					enumerator.Dispose();
					goto IL_01bb;
				}
				ex2 = null;
				num = 7;
				goto IL_01bb;
				IL_013b:
				if (enumerator != null)
				{
					ex2 = null;
					num = 6;
					enumerator.Dispose();
				}
				else
				{
					ex2 = null;
					num = 6;
				}
				IL_01bb:
				if (ex2 == null)
				{
					if (num != 7)
					{
						return null;
					}
					return new Preset(list, list2);
				}
				throw ex2;
			}

			private static bool BuildBlendShapeEntry(BlendShapeSet blendShapeSet, PresetObjectSourceInfo sourceInfo, global::System.Collections.Generic.List<global::FUnit.Legacy.FacialPresetController.PresetBlendShapeInfo> newBlendShapes)
			{
				if (blendShapeSet != null)
				{
					BlendShapeSet.RendererAndTargetIndex rendererAndTargetIndex = blendShapeSet.FindRendererAndIndexFromTargetName(sourceInfo.namePattern);
					if (rendererAndTargetIndex == null)
					{
						return false;
					}
					global::UnityEngine.SkinnedMeshRenderer renderer = rendererAndTargetIndex.rendererComponent;
					int targetIndex = rendererAndTargetIndex.targetIndex;
					int num = newBlendShapes.FindIndex((PresetBlendShapeInfo item) => item.RendererComponent == renderer);
					if (num == -1)
					{
						num = newBlendShapes.Count;
						newBlendShapes.Add(new PresetBlendShapeInfo(renderer, rendererAndTargetIndex.targetCount));
					}
					newBlendShapes[num].SetTargetWeight(targetIndex, sourceInfo.weight);
					return true;
				}
				return false;
			}

			private static bool BuildToggleObjectEntry(global::UnityEngine.GameObject rootObject, PresetObjectSourceInfo sourceInfo, global::System.Collections.Generic.List<global::FUnit.Legacy.FacialPresetController.PresetObjectInfo> newToggleObjects)
			{
				global::UnityEngine.Renderer[] array = global::System.Array.FindAll(rootObject.GetComponentsInChildren<global::UnityEngine.Renderer>(includeInactive: true), (global::UnityEngine.Renderer renderer3) => global::FUnit.StringUtil.GlobMatch(renderer3.name, sourceInfo.namePattern));
				int num = array.Length;
				if (num >= 1)
				{
					long num2 = 0L;
					while (true)
					{
						if ((uint)num2 >= (uint)array.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						global::UnityEngine.Renderer renderer = array[(nint)num2];
						bool flag = newToggleObjects.Exists((PresetObjectInfo item) => item.RendererComponent == renderer);
						global::UnityEngine.Renderer renderer2 = renderer;
						if (flag)
						{
							global::UnityEngine.Debug.LogWarning("Facial Preset: object already exists:" + renderer2.name);
						}
						else
						{
							newToggleObjects.Add(new PresetObjectInfo(renderer2));
						}
						num = array.Length;
						if (num2 + 1L >= num)
						{
							break;
						}
						num2++;
					}
					return num != 0;
				}
				return num != 0;
			}
		}

		internal class PresetObjectInfo
		{
			public global::UnityEngine.Renderer RendererComponent { get; }

			public PresetObjectInfo(global::UnityEngine.Renderer sourceRenderer)
			{
				RendererComponent = sourceRenderer;
			}

			public void Apply()
			{
				RendererComponent.enabled = true;
			}
		}

		internal class PresetBlendShapeInfo
		{
			private readonly float[] targetWeights;

			public global::UnityEngine.SkinnedMeshRenderer RendererComponent { get; }

			public PresetBlendShapeInfo(global::UnityEngine.SkinnedMeshRenderer sourceRenderer, int targetCount)
			{
				RendererComponent = sourceRenderer;
				targetWeights = new float[targetCount];
			}

			public void Apply()
			{
				RendererComponent.enabled = true;
				float[] array = targetWeights;
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					int num3 = array.Length;
					if (num >= num3)
					{
						return;
					}
					if ((uint)num >= (uint)num3)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					global::UnityEngine.SkinnedMeshRenderer skinnedMeshRenderer = RendererComponent;
					if (skinnedMeshRenderer is null)
					{
						break;
					}
					skinnedMeshRenderer.SetBlendShapeWeight(num2, array[(nint)num]);
					array = targetWeights;
					num++;
					num2++;
				}
				throw new global::System.NullReferenceException();
			}

			public void SetTargetWeight(int targetIndex, float weight)
			{
				if ((uint)targetIndex >> 31 << 31 == 0)
				{
					float[] array = targetWeights;
					if (array.Length > targetIndex)
					{
						array[targetIndex] = weight;
					}
				}
			}
		}

		private class PresetObjectSourceInfo
		{
			public readonly string namePattern;

			public readonly float weight;

			private PresetObjectSourceInfo(string namePattern, float weight)
			{
				this.namePattern = namePattern;
				this.weight = weight;
			}

			public static PresetObjectSourceInfo ParseFromString(string sourceString)
			{
				string[] array = sourceString.Trim().Split(',');
				int num = array.Length;
				float result;
				if (num != 0)
				{
					return new PresetObjectSourceInfo(weight: (num < 2) ? 100f : ((!float.TryParse(array[1], out result)) ? 100f : result), namePattern: array[0]);
				}
				return null;
			}
		}

		public global::UnityEngine.TextAsset facialPresetSetup;

		private global::System.Collections.Generic.Dictionary<string, global::FUnit.Legacy.FacialPresetController.Preset> facialPresets = new global::System.Collections.Generic.Dictionary<string, global::FUnit.Legacy.FacialPresetController.Preset>();

		private MultiBlendShapeAnimator blendShapeAnimator;

		public global::System.Collections.Generic.IList<string> GetPresetNames()
		{
			return new global::System.Collections.Generic.List<string>(facialPresets.Keys);
		}

		public bool ApplyPreset(string presetName)
		{
			bool flag = facialPresets.TryGetValue(presetName, out var value);
			if (flag)
			{
				if (blendShapeAnimator != null)
				{
					blendShapeAnimator.enableAnimation = false;
				}
				value.Apply();
			}
			return flag;
		}

		public void LoadFromSetupText(string setupText)
		{
			blendShapeAnimator = GetComponent<MultiBlendShapeAnimator>();
			global::System.Collections.Generic.Dictionary<string, global::FUnit.Legacy.FacialPresetController.Preset> dictionary = new global::System.Collections.Generic.Dictionary<string, global::FUnit.Legacy.FacialPresetController.Preset>();
			global::FUnit.SectionalDatabase.Section section = global::FUnit.SectionalDatabase.FromText(setupText).GetSection("preset");
			BlendShapeSet blendShapeSet = GetBlendShapeSet();
			if (section != null)
			{
				foreach (global::FUnit.SectionalDatabase.SectionEntry entry in section.Entries)
				{
					Preset preset = Preset.BuildFromEntry(gameObject, blendShapeSet, entry.Values);
					if (preset != null)
					{
						dictionary[entry.Name] = preset;
					}
				}
			}
			facialPresets = dictionary;
		}

		private BlendShapeSet GetBlendShapeSet()
		{
			if (!(blendShapeAnimator != null))
			{
				return null;
			}
			return blendShapeAnimator.BlendShapes;
		}

		private void Awake()
		{
			facialPresets = new global::System.Collections.Generic.Dictionary<string, global::FUnit.Legacy.FacialPresetController.Preset>();
			if (facialPresetSetup != null)
			{
				LoadFromSetupText(facialPresetSetup.text);
			}
		}
	}
}
