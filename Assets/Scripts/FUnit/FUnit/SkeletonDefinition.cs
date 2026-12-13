using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using FUnit.GameObjectExtensions;
using UnityEngine;

namespace FUnit
{
	public class SkeletonDefinition
	{
		[StructLayout((LayoutKind)3)]
		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		internal struct _003C_003Ec__DisplayClass71_0
		{
			public string configurationText;
		}

		private readonly global::System.Collections.Generic.IDictionary<global::UnityEngine.HumanBodyBones, string> humanBodyBoneMap;

		private readonly global::System.Collections.Generic.List<string> spineBones;

		private readonly global::System.Collections.Generic.List<string> allBones;

		public string HipBone { get; }

		public string LeftUpperLeg { get; }

		public string LeftLowerLeg { get; }

		public string LeftFoot { get; }

		public string LeftToes { get; }

		public string RightUpperLeg { get; }

		public string RightLowerLeg { get; }

		public string RightFoot { get; }

		public string RightToes { get; }

		public string BottomSpine => spineBones[0];

		public string TopSpine
		{
			get
			{
				global::System.Collections.Generic.List<string> list = spineBones;
				return list[list.Count + -1];
			}
		}

		public global::System.Collections.Generic.IList<string> SpineBones => spineBones;

		public int SpineBoneCount => spineBones.Count;

		public string LeftShoulder { get; }

		public string LeftUpperArm { get; }

		public string LeftLowerArm { get; }

		public string LeftHand { get; }

		public string RightShoulder { get; }

		public string RightUpperArm { get; }

		public string RightLowerArm { get; }

		public string RightHand { get; }

		public string Neck { get; }

		public string Head { get; }

		public global::System.Collections.Generic.IList<string> AllBones => allBones;

		private static global::System.Collections.Generic.IDictionary<string, string> GetDefaultMapping()
		{
			global::System.Collections.Generic.Dictionary<string, string> dictionary = new global::System.Collections.Generic.Dictionary<string, string>(global::System.StringComparer.OrdinalIgnoreCase);
			dictionary.Add("Chest", "Spine1");
			dictionary.Add("Head", "Head");
			dictionary.Add("Hips", "Hips");
			dictionary.Add("LeftFoot", "LeftFoot");
			dictionary.Add("LeftHand", "LeftHand");
			dictionary.Add("LeftHandIndex3", "LeftHandIndex3");
			dictionary.Add("LeftHandIndex4_end", "LeftHandIndex4_end");
			dictionary.Add("LeftHandMiddle3", "LeftHandMiddle3");
			dictionary.Add("LeftHandMiddle4_end", "LeftHandMiddle4_end");
			dictionary.Add("LeftHandPinky3", "LeftHandPinky3");
			dictionary.Add("LeftHandPinky4_end", "LeftHandPinky4_end");
			dictionary.Add("LeftHandRing3", "LeftHandRing3");
			dictionary.Add("LeftHandRing4_end", "LeftHandRing4_end");
			dictionary.Add("LeftHandThumb3", "LeftHandThumb3");
			dictionary.Add("LeftHandThumb4_end", "LeftHandThumb4_end");
			dictionary.Add("LeftIndexDistal", "LeftHandIndex2");
			dictionary.Add("LeftIndexIntermediate", "LeftHandIndex1");
			dictionary.Add("LeftIndexProximal", "LeftHandIndex");
			dictionary.Add("LeftLittleDistal", "LeftHandPinky2");
			dictionary.Add("LeftLittleIntermediate", "LeftHandPinky1");
			dictionary.Add("LeftLittleProximal", "LeftHandPinky");
			dictionary.Add("LeftLowerArm", "LeftForeArm");
			dictionary.Add("LeftLowerLeg", "LeftLeg");
			dictionary.Add("LeftMiddleDistal", "LeftHandMiddle2");
			dictionary.Add("LeftMiddleIntermediate", "LeftHandMiddle1");
			dictionary.Add("LeftMiddleProximal", "LeftHandMiddle");
			dictionary.Add("LeftRingDistal", "LeftHandRing2");
			dictionary.Add("LeftRingIntermediate", "LeftHandRing1");
			dictionary.Add("LeftRingProximal", "LeftHandRing");
			dictionary.Add("LeftShoulder", "LeftShoulder");
			dictionary.Add("LeftThumbDistal", "LeftHandThumb3");
			dictionary.Add("LeftThumbIntermediate", "LeftHandThumb2");
			dictionary.Add("LeftThumbProximal", "LeftHandThumb1");
			dictionary.Add("LeftToeBase_end", "LeftToeBase_end");
			dictionary.Add("LeftToes", "LeftToeBase");
			dictionary.Add("LeftUpperArm", "LeftArm");
			dictionary.Add("LeftUpperLeg", "LeftUpLeg");
			dictionary.Add("Neck", "Neck");
			dictionary.Add("RightFoot", "RightFoot");
			dictionary.Add("RightHand", "RightHand");
			dictionary.Add("RightHandIndex3", "RightHandIndex3");
			dictionary.Add("RightHandIndex4_end", "RightHandIndex4_end");
			dictionary.Add("RightHandMiddle3", "RightHandMiddle3");
			dictionary.Add("RightHandMiddle4_end", "RightHandMiddle4_end");
			dictionary.Add("RightHandPinky3", "RightHandPinky3");
			dictionary.Add("RightHandPinky4_end", "RightHandPinky4_end");
			dictionary.Add("RightHandRing3", "RightHandRing3");
			dictionary.Add("RightHandRing4_end", "RightHandRing4_end");
			dictionary.Add("RightHandThumb3", "RightHandThumb3");
			dictionary.Add("RightHandThumb4_end", "RightHandThumb4_end");
			dictionary.Add("RightIndexDistal", "RightHandIndex2");
			dictionary.Add("RightIndexIntermediate", "RightHandIndex1");
			dictionary.Add("RightIndexProximal", "RightHandIndex");
			dictionary.Add("RightLittleDistal", "RightHandPinky2");
			dictionary.Add("RightLittleIntermediate", "RightHandPinky1");
			dictionary.Add("RightLittleProximal", "RightHandPinky");
			dictionary.Add("RightLowerArm", "RightForeArm");
			dictionary.Add("RightLowerLeg", "RightLeg");
			dictionary.Add("RightMiddleDistal", "RightHandMiddle2");
			dictionary.Add("RightMiddleIntermediate", "RightHandMiddle1");
			dictionary.Add("RightMiddleProximal", "RightHandMiddle");
			dictionary.Add("RightRingDistal", "RightHandRing2");
			dictionary.Add("RightRingIntermediate", "RightHandRing1");
			dictionary.Add("RightRingProximal", "RightHandRing");
			dictionary.Add("RightShoulder", "RightShoulder");
			dictionary.Add("RightThumbDistal", "RightHandThumb3");
			dictionary.Add("RightThumbIntermediate", "RightHandThumb2");
			dictionary.Add("RightThumbProximal", "RightHandThumb1");
			dictionary.Add("RightToeBase_end", "RightToeBase_end");
			dictionary.Add("RightToes", "RightToeBase");
			dictionary.Add("RightUpperArm", "RightArm");
			dictionary.Add("RightUpperLeg", "RightUpLeg");
			dictionary.Add("Spine", "Spine");
			dictionary.Add("Spine3", "Spine3");
			dictionary.Add("UpperChest", "Spine2");
			return dictionary;
		}

		public string GetBoneName(global::UnityEngine.HumanBodyBones boneIndicator)
		{
			return GetDictionaryItem(humanBodyBoneMap, boneIndicator);
		}

		public global::UnityEngine.Transform GetBone(global::UnityEngine.Transform rootObject, global::UnityEngine.HumanBodyBones boneIndicator)
		{
			string boneName = GetBoneName(boneIndicator);
			if (boneName.Length >= 1)
			{
				return rootObject.gameObject.FindChildByName(boneName);
			}
			return null;
		}

		public static SkeletonDefinition LoadDefaultSkeleton()
		{
			return new SkeletonDefinition(GetDefaultMapping());
		}

		public static SkeletonDefinition LoadFromConfiguration(string configurationText)
		{
			if (string.IsNullOrWhiteSpace(configurationText))
			{
				return null;
			}
			_003C_003Ec__DisplayClass71_0 obj = new _003C_003Ec__DisplayClass71_0
			{
				configurationText = configurationText
			};
			return new SkeletonDefinition(_003CLoadFromConfiguration_003Eg__BuildDictionaryFromConfiguration_007C71_0(ref obj));
		}

		private static string GetDictionaryItem<T>(global::System.Collections.Generic.IDictionary<T, string> dictionary, T key, string defaultValue = "")
		{
			string value;
			return dictionary.TryGetValue(key, out value) ? value : defaultValue;
		}

		private SkeletonDefinition(global::System.Collections.Generic.IDictionary<string, string> boneNameMap)
		{
			global::System.Collections.Generic.IDictionary<global::UnityEngine.HumanBodyBones, string> newMap = BuildHumanBoneBodyMap(boneNameMap);
			global::System.Collections.Generic.IEnumerable<string> source = from item in new global::UnityEngine.HumanBodyBones[3]
				{
					global::UnityEngine.HumanBodyBones.Spine,
					global::UnityEngine.HumanBodyBones.Chest,
					global::UnityEngine.HumanBodyBones.UpperChest
				}
				where newMap.ContainsKey(item)
				select newMap[item];
			humanBodyBoneMap = newMap;
			HipBone = GetDictionaryItem(newMap, global::UnityEngine.HumanBodyBones.Hips);
			LeftUpperLeg = GetDictionaryItem(newMap, global::UnityEngine.HumanBodyBones.LeftUpperLeg);
			LeftLowerLeg = GetDictionaryItem(newMap, global::UnityEngine.HumanBodyBones.LeftLowerLeg);
			LeftFoot = GetDictionaryItem(newMap, global::UnityEngine.HumanBodyBones.LeftFoot);
			LeftToes = GetDictionaryItem(newMap, global::UnityEngine.HumanBodyBones.LeftToes);
			RightUpperLeg = GetDictionaryItem(newMap, global::UnityEngine.HumanBodyBones.RightUpperLeg);
			RightLowerLeg = GetDictionaryItem(newMap, global::UnityEngine.HumanBodyBones.RightLowerLeg);
			RightFoot = GetDictionaryItem(newMap, global::UnityEngine.HumanBodyBones.RightFoot);
			RightToes = GetDictionaryItem(newMap, global::UnityEngine.HumanBodyBones.RightToes);
			LeftShoulder = GetDictionaryItem(newMap, global::UnityEngine.HumanBodyBones.LeftShoulder);
			LeftUpperArm = GetDictionaryItem(newMap, global::UnityEngine.HumanBodyBones.LeftUpperArm);
			LeftLowerArm = GetDictionaryItem(newMap, global::UnityEngine.HumanBodyBones.LeftLowerArm);
			LeftHand = GetDictionaryItem(newMap, global::UnityEngine.HumanBodyBones.LeftHand);
			Neck = GetDictionaryItem(newMap, global::UnityEngine.HumanBodyBones.Neck);
			Head = GetDictionaryItem(newMap, global::UnityEngine.HumanBodyBones.Head);
			RightShoulder = GetDictionaryItem(newMap, global::UnityEngine.HumanBodyBones.RightShoulder);
			RightUpperArm = GetDictionaryItem(newMap, global::UnityEngine.HumanBodyBones.RightUpperArm);
			RightLowerArm = GetDictionaryItem(newMap, global::UnityEngine.HumanBodyBones.RightLowerArm);
			RightHand = GetDictionaryItem(newMap, global::UnityEngine.HumanBodyBones.RightHand);
			spineBones = source.ToList();
			allBones = boneNameMap.Values.Where((string item) => item.Length > 0).ToList();
			static global::System.Collections.Generic.IDictionary<global::UnityEngine.HumanBodyBones, string> BuildHumanBoneBodyMap(global::System.Collections.Generic.IDictionary<string, string> boneDictionary)
			{
				global::System.Collections.Generic.Dictionary<global::UnityEngine.HumanBodyBones, string> map = new global::System.Collections.Generic.Dictionary<global::UnityEngine.HumanBodyBones, string>();
				int num = 0;
				while (true)
				{
					if (boneDictionary.TryGetValue(((global::UnityEngine.HumanBodyBones)num).ToString(), out var value))
					{
						map[(global::UnityEngine.HumanBodyBones)num] = value;
					}
					if (num + 1 == 55)
					{
						break;
					}
					num++;
				}
				foreach (global::System.Collections.Generic.KeyValuePair<global::UnityEngine.HumanBodyBones, string> itemLocal2 in new global::System.Collections.Generic.Dictionary<global::UnityEngine.HumanBodyBones, string>
				{
					{
						global::UnityEngine.HumanBodyBones.RightUpperArm,
						"RightArm"
					},
					{
						global::UnityEngine.HumanBodyBones.RightLowerArm,
						"RightForeArm"
					},
					{
						global::UnityEngine.HumanBodyBones.RightUpperLeg,
						"RightUpLeg"
					},
					{
						global::UnityEngine.HumanBodyBones.RightLowerLeg,
						"RightLeg"
					},
					{
						global::UnityEngine.HumanBodyBones.Chest,
						"Spine1"
					},
					{
						global::UnityEngine.HumanBodyBones.UpperChest,
						"Spine2"
					}
				}.Where((global::System.Collections.Generic.KeyValuePair<global::UnityEngine.HumanBodyBones, string> item) => !map.ContainsKey(item.Key)))
				{
					if (boneDictionary.TryGetValue(itemLocal2.Key.ToString(), out var value2))
					{
						map[itemLocal2.Key] = value2;
					}
				}
				return map;
			}
		}

		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private static global::System.Collections.Generic.IDictionary<string, string> _003CLoadFromConfiguration_003Eg__BuildDictionaryFromConfiguration_007C71_0(ref _003C_003Ec__DisplayClass71_0 P_0)
		{
			global::System.Collections.Generic.Dictionary<string, string> dictionary = new global::System.Collections.Generic.Dictionary<string, string>();
			string[] array = P_0.configurationText.Split("\r\n".ToCharArray());
			if (array.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					string[] array2 = array[(nint)num].Trim().Split(" \t".ToCharArray());
					if (array2.Length >= 2)
					{
						dictionary[array2[0].Trim()] = array2[1].Trim();
					}
					if (num2 + 1 >= array.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
				return dictionary;
			}
			return dictionary;
		}
	}
}
