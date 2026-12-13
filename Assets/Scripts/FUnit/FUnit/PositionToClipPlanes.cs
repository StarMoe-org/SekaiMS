using System;
using UnityEngine;

namespace FUnit
{
	public class PositionToClipPlanes : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.TooltipAttribute("対象のカメラ")]
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Camera targetCamera;

		[global::UnityEngine.TooltipAttribute("ニアクリップのみ適用します。trueの場合はファークリップは変更されません。")]
		public bool applyNearOnly;

		[global::UnityEngine.TooltipAttribute("万が一アニメ情報が不正になっている場合の対象として、カメラのクリップ値を指定した数値に制限するか否か。")]
		[global::UnityEngine.HeaderAttribute("制限")]
		public bool enforceLimits = true;

		[global::UnityEngine.TooltipAttribute("enforceLimitsがtrueの時のニアクリップの下限")]
		public float minNearClip = 0.1f;

		[global::UnityEngine.TooltipAttribute("enforceLimitsがtrueの時のファークリップの上限")]
		public float maxFarClip = 1000f;

		[global::UnityEngine.HeaderAttribute("デフォルト値")]
		[global::UnityEngine.TooltipAttribute("ニアクリップのデフォルト値")]
		public float defaultNearClip = 0.1f;

		[global::UnityEngine.TooltipAttribute("ファークリップのデフォルト値")]
		public float defaultFarClip = 1000f;

		[global::UnityEngine.HeaderAttribute("スケール値")]
		[global::UnityEngine.TooltipAttribute("アニメデータの座標からニアクリップへのスケール値")]
		public float nearScale = 1f;

		[global::UnityEngine.TooltipAttribute("アニメデータの座標からファークリップへのスケール値")]
		public float farScale = 1f;

		[global::UnityEngine.HeaderAttribute("オフセット値")]
		[global::UnityEngine.TooltipAttribute("ニアクリップに足されるオフセット値")]
		public float nearOffset;

		[global::UnityEngine.TooltipAttribute("ファークリップに足されるオフセット値")]
		public float farOffset;

		private global::UnityEngine.Transform cachedTransform;

		private bool hasTargetCamera;

		[global::UnityEngine.ContextMenu("デフォルト値をカメラから取得")]
		public void SetDefaultsFromCamera()
		{
			if (!(targetCamera == null))
			{
				float nearClipPlane = targetCamera.nearClipPlane;
				global::UnityEngine.Camera camera = targetCamera;
				defaultNearClip = nearClipPlane;
				defaultFarClip = camera.farClipPlane;
			}
		}

		public void ResetClipValues()
		{
			ResetClipValues(defaultNearClip, defaultFarClip);
		}

		public void ResetClipValues(float nearClip, float farClip)
		{
			cachedTransform = transform;
			cachedTransform.localPosition = new global::UnityEngine.Vector3
			{
				x = nearClip,
				y = farClip
			};
			nearScale = 1f;
			farScale = 1f;
			nearOffset = 0f;
			farOffset = 0f;
			LateUpdate();
		}

		private void OnValidate()
		{
			hasTargetCamera = targetCamera != null;
		}

		private void Awake()
		{
			cachedTransform = transform;
		}

		private void Start()
		{
			cachedTransform = transform;
			hasTargetCamera = targetCamera != null;
		}

		private void LateUpdate()
		{
			if (!hasTargetCamera)
			{
				return;
			}
			global::UnityEngine.Vector3 localPosition = cachedTransform.localPosition;
			float num = nearScale;
			float num2 = nearOffset;
			float num8;
			if (!enforceLimits)
			{
				float num3 = num2 + global::System.Math.Abs(num * localPosition.x);
				float num4 = 0.0001f;
				float num5 = num3;
				uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num5);
				uint num7 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
				num8 = ((num5 == num4) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 & num7)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num7 & 0x7FFFFFFF) > 2139095040 && (num7 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? (((num7 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num7)) : (((num7 & 0x7FFFFFFF) > 2139095040) ? (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num6)) : ((!(num5 > num4)) ? num4 : num5))))));
			}
			else
			{
				float num9 = minNearClip;
				float num10 = num2 + global::System.Math.Abs(num * localPosition.x);
				float num11 = 0.0001f;
				float num12 = num10;
				uint num13 = (uint)global::System.BitConverter.SingleToInt32Bits(num12);
				uint num14 = (uint)global::System.BitConverter.SingleToInt32Bits(num11);
				float num20;
				if (((num12 == num11) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 & num14)) : (((num13 & 0x7FFFFFFF) > 2139095040 && (num13 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : (((num14 & 0x7FFFFFFF) > 2139095040 && (num14 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | 0x400000)) : (((num13 & 0x7FFFFFFF) > 2139095040) ? (((num14 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num14)) : (((num14 & 0x7FFFFFFF) > 2139095040) ? (((num13 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num13)) : ((!(num12 > num11)) ? num11 : num12)))))) > num9)
				{
					float num15 = num2 + global::System.Math.Abs(num * localPosition.x);
					float num16 = 0.0001f;
					float num17 = num15;
					uint num18 = (uint)global::System.BitConverter.SingleToInt32Bits(num17);
					uint num19 = (uint)global::System.BitConverter.SingleToInt32Bits(num16);
					num20 = ((num17 == num16) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 & num19)) : (((num18 & 0x7FFFFFFF) > 2139095040 && (num18 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : (((num19 & 0x7FFFFFFF) > 2139095040 && (num19 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | 0x400000)) : (((num18 & 0x7FFFFFFF) > 2139095040) ? (((num19 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num19)) : (((num19 & 0x7FFFFFFF) > 2139095040) ? (((num18 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num18)) : ((!(num17 > num16)) ? num16 : num17))))));
				}
				else
				{
					num20 = num9;
				}
				num8 = num20;
			}
			targetCamera.nearClipPlane = num8;
			if (!applyNearOnly)
			{
				float num21 = farScale;
				float num22 = farOffset;
				float farClipPlane;
				if (!enforceLimits)
				{
					farClipPlane = ((!(num22 + global::System.Math.Abs(localPosition.y * num21) > num8 + 0.0001f)) ? (num8 + 0.0001f) : (num22 + global::System.Math.Abs(localPosition.y * num21)));
				}
				else
				{
					float num23 = maxFarClip;
					farClipPlane = ((!(((!(num22 + global::System.Math.Abs(localPosition.y * num21) > num8 + 0.0001f)) ? (num8 + 0.0001f) : (num22 + global::System.Math.Abs(localPosition.y * num21))) < num23)) ? num23 : ((!(num22 + global::System.Math.Abs(localPosition.y * num21) > num8 + 0.0001f)) ? (num8 + 0.0001f) : (num22 + global::System.Math.Abs(localPosition.y * num21))));
				}
				targetCamera.farClipPlane = farClipPlane;
			}
		}

		private void OnDisable()
		{
			ResetClipValues(defaultNearClip, defaultFarClip);
		}

		private void OnDestroy()
		{
			ResetClipValues(defaultNearClip, defaultFarClip);
		}
	}
}
