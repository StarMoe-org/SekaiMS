using System;
using System.Collections.Generic;
using System.Linq;
using FUnit.GameObjectExtensions;
using UnityEngine;

namespace FUnit
{
	[global::System.SerializableAttribute]
	public class DrivenKeySerializer
	{
		[global::System.SerializableAttribute]
		public class SerializedKeyframe
		{
			public float time;

			public float value;

			public float inTangent;

			public float outTangent;

			public float inWeight;

			public float outWeight;

			public int weightedMode;

			public static SerializedKeyframe FromKeyframe(global::UnityEngine.Keyframe sourceKeyframe)
			{
				SerializedKeyframe serializedKeyframe = new SerializedKeyframe();
				global::UnityEngine.Keyframe keyframe = sourceKeyframe;
				serializedKeyframe.time = keyframe.time;
				serializedKeyframe.value = keyframe.value;
				serializedKeyframe.inTangent = keyframe.inTangent;
				serializedKeyframe.outTangent = keyframe.outTangent;
				serializedKeyframe.inWeight = keyframe.inWeight;
				serializedKeyframe.outWeight = keyframe.outWeight;
				serializedKeyframe.weightedMode = (int)keyframe.weightedMode;
				return serializedKeyframe;
			}
		}

		[global::System.SerializableAttribute]
		public class SerializedDrivenKey
		{
			public string driver = "";

			public string driverAttribute = "";

			public string driven = "";

			public string drivenAttribute = "";

			public SerializedKeyframe[] curve = global::System.Array.Empty<SerializedKeyframe>();
		}

		public const string IdentifierToken = "FU_DrivenKeys";

		public const int SupportedVersion = 2;

		public string identifier = "FU_DrivenKeys";

		public int version = 2;

		public SerializedDrivenKey[] drivenKeys = global::System.Array.Empty<SerializedDrivenKey>();

		public static DrivenKeySerializer CreateFromController(DrivenKeyController controller)
		{
			DrivenKeySerializer drivenKeySerializer;
			if (controller == null)
			{
				drivenKeySerializer = null;
			}
			else
			{
				DrivenKey[] array = controller.drivenKeys;
				if (array != null)
				{
					if (array.Length == 0)
					{
						drivenKeySerializer = null;
					}
					else
					{
						SerializedDrivenKey[] array2 = (from sourceDrivenKey in array
							where sourceDrivenKey.driver != null && sourceDrivenKey.driven != null
							select new SerializedDrivenKey
							{
								driver = sourceDrivenKey.driver.name,
								driverAttribute = sourceDrivenKey.driverAttribute.ToString(),
								driven = sourceDrivenKey.driven.name,
								drivenAttribute = sourceDrivenKey.drivenAttribute.ToString(),
								curve = sourceDrivenKey.animationCurve.keys.Select(SerializedKeyframe.FromKeyframe).ToArray()
							}).ToArray();
						if (array2.Length == 0)
						{
							drivenKeySerializer = null;
						}
						else
						{
							drivenKeySerializer = new DrivenKeySerializer();
							drivenKeySerializer.drivenKeys = array2;
						}
					}
				}
				else
				{
					drivenKeySerializer = null;
				}
			}
			return drivenKeySerializer;
		}

		public bool VerifyHeader()
		{
			if (!(identifier != "FU_DrivenKeys"))
			{
				int num = version;
				if (num == 2)
				{
					return true;
				}
				global::UnityEngine.Debug.LogError($"versionが無効です: {num}\n（正しくは{2}）");
				return false;
			}
			global::UnityEngine.Debug.LogError("identifierが無効です: " + identifier + "\n（正しくはFU_DrivenKeys）");
			return false;
		}

		public DrivenKeyController BuildController(global::UnityEngine.GameObject rootObject)
		{
			DrivenKeyController drivenKeyController;
			if (VerifyHeader())
			{
				global::System.Collections.Generic.List<global::FUnit.DrivenKey> list = BuildKeys(rootObject);
				if (list.Count == 0)
				{
					drivenKeyController = null;
				}
				else
				{
					drivenKeyController = rootObject.AddComponent<DrivenKeyController>();
					drivenKeyController.drivenKeys = list.ToArray();
				}
			}
			else
			{
				drivenKeyController = null;
			}
			return drivenKeyController;
		}

		public bool RebuildController(DrivenKeyController controller)
		{
			if (!(controller == null))
			{
				if (!VerifyHeader())
				{
					return false;
				}
				controller.drivenKeys = BuildKeys(controller.gameObject).ToArray();
				return true;
			}
			return false;
		}

		private static global::UnityEngine.AnimationCurve BuildCurve(global::System.Collections.Generic.IList<global::FUnit.DrivenKeySerializer.SerializedKeyframe> curve)
		{
			global::System.Collections.Generic.List<global::UnityEngine.Keyframe> list = new global::System.Collections.Generic.List<global::UnityEngine.Keyframe>(curve.Count);
			foreach (SerializedKeyframe item in curve)
			{
				float time = item.time;
				float value = item.value;
				float inTangent = item.inTangent;
				float outTangent = item.outTangent;
				float inWeight = item.inWeight;
				float outWeight = item.outWeight;
				global::UnityEngine.Keyframe keyframe = default;
				keyframe = new global::UnityEngine.Keyframe(time, value, inTangent, outTangent, inWeight, outWeight);
				keyframe.weightedMode = (global::UnityEngine.WeightedMode)item.weightedMode;
				list.Add(keyframe);
			}
			if (list.Count != 0)
			{
				return new global::UnityEngine.AnimationCurve(list.ToArray());
			}
			global::UnityEngine.Debug.LogError("カーブにキーがありません");
			return null;
		}

		private static DrivenKey.DrivenAttribute AttributeFromString(string attributeString)
		{
			int num;
			if (!string.IsNullOrWhiteSpace(attributeString))
			{
				num = 0;
				while (!attributeString.Equals(((DrivenKey.DrivenAttribute)num).ToString(), global::System.StringComparison.OrdinalIgnoreCase))
				{
					if (num + 1 != 10)
					{
						num++;
						continue;
					}
					num = 0;
					break;
				}
			}
			else
			{
				num = 0;
			}
			return (DrivenKey.DrivenAttribute)num;
		}

		private global::System.Collections.Generic.List<global::FUnit.DrivenKey> BuildKeys(global::UnityEngine.GameObject rootObject)
		{
			global::System.Collections.Generic.List<global::FUnit.DrivenKey> list = new global::System.Collections.Generic.List<global::FUnit.DrivenKey>(drivenKeys.Length);
			SerializedDrivenKey[] array = drivenKeys;
			if (array.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					SerializedDrivenKey serializedDrivenKey = array[(nint)num];
					global::UnityEngine.Transform transform = rootObject.FindChildByName(serializedDrivenKey.driver);
					DrivenKey.DrivenAttribute driverAttribute = AttributeFromString(serializedDrivenKey.driverAttribute);
					global::UnityEngine.Transform transform2 = rootObject.FindChildByName(serializedDrivenKey.driven);
					DrivenKey.DrivenAttribute drivenAttribute = AttributeFromString(serializedDrivenKey.drivenAttribute);
					global::UnityEngine.AnimationCurve animationCurve = BuildCurve(serializedDrivenKey.curve);
					if (transform != null)
					{
						bool flag = transform2 != null;
						if (animationCurve != null && flag)
						{
							DrivenKey drivenKey = new DrivenKey();
							drivenKey.driver = transform;
							drivenKey.driverAttribute = driverAttribute;
							drivenKey.driven = transform2;
							drivenKey.animationCurve = animationCurve;
							drivenKey.drivenAttribute = drivenAttribute;
							list.Add(drivenKey);
						}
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
	}
}
