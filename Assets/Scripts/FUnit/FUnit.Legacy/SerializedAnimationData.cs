using System;
using UnityEngine;

namespace FUnit.Legacy
{
	[global::System.SerializableAttribute]
	public class SerializedAnimationData
	{
		public string id;

		public int version;

		public int length;

		public float frameRate;

		public MorphAnimationLoader.SerializedBlendShapeAnimation blendShapeAnimation;

		public OnOffPartsAnimation.SerializedVisibleAnimation visibleAnimation;

		public CharaCameraAnimation.SerializedCameraAnimation cameraAnimation;

		public static SerializedAnimationData FromJson(string jsonText)
		{
			SerializedAnimationData serializedAnimationData;
			if (jsonText != null)
			{
				if (!jsonText.StartsWith("{"))
				{
					serializedAnimationData = null;
				}
				else
				{
					serializedAnimationData = global::UnityEngine.JsonUtility.FromJson<SerializedAnimationData>(jsonText);
					if (serializedAnimationData == null)
					{
						return null;
					}
					if (serializedAnimationData.id != "FU_AnimData")
					{
						return null;
					}
					if ((uint)serializedAnimationData.version >> 1 << 1 != 2)
					{
						serializedAnimationData = null;
					}
					else
					{
						AssignLengthAndFrameRate(serializedAnimationData);
					}
				}
			}
			else
			{
				serializedAnimationData = null;
			}
			return serializedAnimationData;
		}

		private static void AssignLengthAndFrameRate(SerializedAnimationData newData)
		{
			if (newData.version > 2)
			{
				return;
			}
			MorphAnimationLoader.SerializedBlendShapeAnimation serializedBlendShapeAnimation = newData.blendShapeAnimation;
			if (serializedBlendShapeAnimation == null)
			{
				OnOffPartsAnimation.SerializedVisibleAnimation serializedVisibleAnimation = newData.visibleAnimation;
				if (serializedVisibleAnimation != null)
				{
					newData.length = serializedVisibleAnimation.length;
					newData.frameRate = serializedVisibleAnimation.frameRate;
					return;
				}
				CharaCameraAnimation.SerializedCameraAnimation serializedCameraAnimation = newData.cameraAnimation;
				if (serializedCameraAnimation != null)
				{
					newData.length = serializedCameraAnimation.length;
					newData.frameRate = serializedCameraAnimation.frameRate;
				}
			}
			else
			{
				newData.length = serializedBlendShapeAnimation.length;
				newData.frameRate = serializedBlendShapeAnimation.frameRate;
			}
		}
	}
}
