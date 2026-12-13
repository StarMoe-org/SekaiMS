using System;
using System.Collections.Generic;
using FUnit.GameAssetLoading;
using UnityEngine;
using UnityEngine.Timeline;

namespace FUnit
{
	[global::System.SerializableAttribute]
	[global::UnityEngine.CreateAssetMenuAttribute(menuName = "FlightUnit/DanceTemplate")]
	public class DanceTemplate : global::UnityEngine.ScriptableObject
	{
		[global::System.SerializableAttribute]
		public class AnimatorBinding
		{
			public string track;

			public string group;

			public string defaultAsset;

			public AnimatorBinding(string track, string group, string defaultAsset)
			{
				this.track = track;
				this.group = group;
				this.defaultAsset = defaultAsset;
			}

			public AnimatorBinding Clone()
			{
				return new AnimatorBinding(track, group, defaultAsset);
			}
		}

		public const string StageTrack = "Stage";

		[global::UnityEngine.HeaderAttribute("表示名")]
		[global::UnityEngine.TooltipAttribute("ゲーム内表示名")]
		public string displayName;

		[global::UnityEngine.HeaderAttribute("Mayaのカメラ情報")]
		public MayaCameraAperture mayaCameraAperture = new MayaCameraAperture();

		[global::UnityEngine.HeaderAttribute("サブカメラ")]
		public global::UnityEngine.Vector2[] subCameraSensorSizes = global::System.Array.Empty<global::UnityEngine.Vector2>();

		[global::UnityEngine.HeaderAttribute("ステージ")]
		[global::UnityEngine.TooltipAttribute("ダンスビュワーで最初に選択されるステージ名")]
		public string defaultStage;

		[global::UnityEngine.TooltipAttribute("ステージ全体の移動値")]
		public global::UnityEngine.Vector3 stageOffset;

		[global::UnityEngine.TooltipAttribute("曲の標準衣装。ダンスビュワーで「曲衣装」ボタンを押すと選択されます。空の場合は Default になります。")]
		[global::UnityEngine.HeaderAttribute("衣装")]
		public string defaultCostume;

		[global::UnityEngine.HeaderAttribute("インカム配置")]
		[global::UnityEngine.TooltipAttribute("インカムが表示されるキャラのポジション")]
		public string[] intercomPositions;

		[global::UnityEngine.HeaderAttribute("バインディング情報")]
		public AnimatorBinding[] characterBindings;

		public AnimatorBinding[] propBindings;

		[global::UnityEngine.HeaderAttribute("目線比率情報")]
		public EyeLookData[] eyeLookDatas;

		public string GetTimelineName()
		{
			string text = name;
			if (text.EndsWith("Template", global::System.StringComparison.OrdinalIgnoreCase))
			{
				int length = "Template".Length;
				return text.Substring(0, text.Length - length);
			}
			return text;
		}

		public string GetTimelinePath()
		{
			return "Timelines/Dance/" + name.Substring(0, "Template".Length - name.Length);
		}

		public string GetEffectTimelinePath()
		{
			return GetTimelinePath().GetEffectTimelinePathFromTimelinePath();
		}

		public global::UnityEngine.Timeline.TimelineAsset LoadTimeline()
		{
			string timelinePath = GetTimelinePath();
			if (string.IsNullOrWhiteSpace(timelinePath))
			{
				return null;
			}
			return global::FUnit.GameAssetLoading.GameAssets.Load<global::UnityEngine.Timeline.TimelineAsset>(timelinePath);
		}

		public void CopyPropertiesTo(DanceTemplate targetTemplate)
		{
			targetTemplate.displayName = displayName;
			MayaCameraAperture mayaCameraAperture = new MayaCameraAperture();
			mayaCameraAperture.cameraAperture = this.mayaCameraAperture.cameraAperture;
			targetTemplate.mayaCameraAperture = mayaCameraAperture;
			targetTemplate.subCameraSensorSizes = CloneArray<global::UnityEngine.Vector2>(subCameraSensorSizes);
			targetTemplate.defaultStage = defaultStage;
			targetTemplate.stageOffset = stageOffset;
			targetTemplate.defaultCostume = defaultCostume;
			targetTemplate.intercomPositions = CloneArray<string>(intercomPositions);
			targetTemplate.characterBindings = CloneArray<AnimatorBinding>(characterBindings);
			targetTemplate.propBindings = CloneArray<AnimatorBinding>(propBindings);
			targetTemplate.eyeLookDatas = CloneArray<EyeLookData>(eyeLookDatas);
			static T[] CloneArray<T>(T[] array)
			{
				T[] array2;
				if (array != null)
				{
					object obj = array.Clone();
					if (obj != null)
					{
						array2 = obj as T[];
						if (array2 == null)
						{
							throw new global::System.InvalidCastException();
						}
					}
					else
					{
						array2 = null;
					}
				}
				else
				{
					array2 = global::System.Array.Empty<T>();
				}
				return array2;
			}
		}

		public static string FindAssetNameForTrack(global::System.Collections.Generic.IList<global::FUnit.DanceTemplate.AnimatorBinding> animatorBindings, string groupName, string trackName, global::System.StringComparison comparisonType = global::System.StringComparison.OrdinalIgnoreCase)
		{
			if (animatorBindings != null)
			{
				int count = animatorBindings.Count;
				if (groupName != null)
				{
					if (count < 1)
					{
						return null;
					}
					int num = 0;
					while (true)
					{
						if (animatorBindings[num].track.Equals(trackName, comparisonType) && animatorBindings[num].group.Equals(groupName, comparisonType))
						{
							return animatorBindings[num].defaultAsset;
						}
						if (num + 1 == count)
						{
							break;
						}
						num++;
					}
					return null;
				}
				if (count < 1)
				{
					return null;
				}
				int num2 = 0;
				while (!animatorBindings[num2].track.Equals(trackName, comparisonType))
				{
					if (num2 + 1 != count)
					{
						num2++;
						continue;
					}
					return null;
				}
				return animatorBindings[num2].defaultAsset;
			}
			return null;
		}

		public global::System.Collections.Generic.IList<global::FUnit.DanceTemplate.AnimatorBinding> GetValidCharacterPropBindings()
		{
			global::System.Collections.Generic.List<global::FUnit.DanceTemplate.AnimatorBinding> list = new global::System.Collections.Generic.List<global::FUnit.DanceTemplate.AnimatorBinding>(propBindings.Length);
			AnimatorBinding[] array = propBindings;
			if (array.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					AnimatorBinding animatorBinding = array[(nint)num];
					string track = animatorBinding.track;
					if (!"Stage".Equals(track, global::System.StringComparison.OrdinalIgnoreCase) && DoCharacterBindingsContainTrack(characterBindings, track))
					{
						list.Add(animatorBinding);
					}
					if (num2 + 1 >= array.Length)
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

		public global::System.Collections.Generic.IList<global::FUnit.DanceTemplate.AnimatorBinding> GetStagePropBindings()
		{
			global::System.Collections.Generic.List<global::FUnit.DanceTemplate.AnimatorBinding> list = new global::System.Collections.Generic.List<global::FUnit.DanceTemplate.AnimatorBinding>(propBindings.Length);
			AnimatorBinding[] array = propBindings;
			if (array.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					AnimatorBinding animatorBinding = array[(nint)num];
					if ("Stage".Equals(animatorBinding.track, global::System.StringComparison.OrdinalIgnoreCase))
					{
						list.Add(animatorBinding);
					}
					if (num2 + 1 >= array.Length)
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

		public global::System.Collections.Generic.IList<global::FUnit.DanceTemplate.AnimatorBinding> GetOrphanedPropBindings()
		{
			global::System.Collections.Generic.List<global::FUnit.DanceTemplate.AnimatorBinding> list = new global::System.Collections.Generic.List<global::FUnit.DanceTemplate.AnimatorBinding>(propBindings.Length);
			AnimatorBinding[] array = propBindings;
			if (array.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					AnimatorBinding animatorBinding = array[(nint)num];
					string track = animatorBinding.track;
					if (!"Stage".Equals(track, global::System.StringComparison.OrdinalIgnoreCase) && !DoCharacterBindingsContainTrack(characterBindings, track))
					{
						list.Add(animatorBinding);
					}
					if (num2 + 1 >= array.Length)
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

		public global::System.Collections.Generic.IList<global::FUnit.DanceTemplate.AnimatorBinding> GetStandalonePropBindings()
		{
			global::System.Collections.Generic.List<global::FUnit.DanceTemplate.AnimatorBinding> list = new global::System.Collections.Generic.List<global::FUnit.DanceTemplate.AnimatorBinding>(propBindings.Length);
			AnimatorBinding[] array = propBindings;
			if (array.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					AnimatorBinding animatorBinding = array[(nint)num];
					if (!DoCharacterBindingsContainTrack(characterBindings, animatorBinding.track))
					{
						list.Add(animatorBinding);
					}
					if (num2 + 1 >= array.Length)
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

		private static bool DoCharacterBindingsContainTrack(AnimatorBinding[] characterBindings, string track)
		{
			int num = characterBindings.Length;
			if (num < 1)
			{
				return num > 0;
			}
			bool result = num > 0;
			int num2 = 0;
			long num3 = 0L;
			int num4;
			while (true)
			{
				if (string.Equals(track, characterBindings[(nint)num3].track, global::System.StringComparison.OrdinalIgnoreCase))
				{
					return result;
				}
				num4 = characterBindings.Length;
				if (num2 + 1 >= num4)
				{
					break;
				}
				ulong num5 = (uint)(num2 + 1);
				int num6 = num2 + 1;
				result = num2 + 1 < num4;
				num2 = num6;
				num3 = (long)num5;
			}
			return num2 + 1 < num4;
		}
	}
}
