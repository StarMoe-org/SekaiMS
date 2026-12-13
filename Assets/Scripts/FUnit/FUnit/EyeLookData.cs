using System;
using UnityEngine;

namespace FUnit
{
	[global::System.SerializableAttribute]
	[global::UnityEngine.CreateAssetMenuAttribute(menuName = "FlightUnit/EyeLookData")]
	public class EyeLookData : global::UnityEngine.ScriptableObject
	{
		[global::UnityEngine.HeaderAttribute("Limits")]
		public float uMin = -0.1f;

		public float uMax = 0.1f;

		public float vMin = -0.04f;

		public float vMax = 0.005f;

		[global::UnityEngine.HeaderAttribute("Highlight Limits")]
		public float rightHighlightUMin = -0.1f;

		public float rightHighlightUMax = 0.1f;

		public float leftHighlightUMin = -0.1f;

		public float leftHighlightUMax = 0.1f;

		public float highlightVMin = -0.04f;

		public float highlightVMax = 0.005f;

		[global::UnityEngine.HeaderAttribute("Animation")]
		public bool applyLimitsToAnimation = true;

		public global::UnityEngine.Vector2 animationEyeRatio = new global::UnityEngine.Vector2
		{
			x = 1f,
			y = 1f
		};

		public float helperPositionScale = -150f;

		public float animationLookAtToggleTime = 1.2f;

		[global::UnityEngine.HeaderAttribute("Auto Look")]
		public float sidePivotScale = -0.2f;

		public float upPivotScale = 0.1f;

		public float maxUVPerSecond = 0.8f;

		[global::UnityEngine.HeaderAttribute("Material Properties")]
		public string leftEyeMaterialToken = "eye_l";

		public string rightEyeMaterialToken = "eye_r";

		public string offsetScalePropName = "g_UVOffsetScale";

		public string rotationPropName = "g_UVRotation";

		public string highlightOffsetPropName = "g_UVHighlightOffset";

		public string mirrorHighlightPropName = "_MirrorHighlight";

		public string mirrorHighlightShaderKeyword = "MIRROR_HIGHLIGHT";
	}
}
