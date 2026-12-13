using System;
using ReSekai.Decompiler;
using UnityEngine;

namespace FUnit
{
	[global::UnityEngine.ExecuteInEditMode]
	public class ToonDistanceFade : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.TooltipAttribute("キャラを描画するカメラ")]
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Camera charaCamera;

		[global::UnityEngine.TooltipAttribute("頭の平均縦幅（メートル）")]
		public float baseHeadSize = 0.25f;

		[global::UnityEngine.TooltipAttribute("キャラクターの頭が画面のこの縦幅のこの倍率以下だとトゥーンが入り始めます")]
		[global::UnityEngine.RangeAttribute(0f, 1f)]
		public float toonDistanceStart = 0.125f;

		[global::UnityEngine.RangeAttribute(0f, 1f)]
		[global::UnityEngine.TooltipAttribute("トゥーンが入るフェードの幅")]
		public float toonDistanceRange = 0.03f;

		private static int toonDistanceStartId;

		private static int toonDistanceEndId;

		private static int toonDistanceScaleId;

		private bool hasCamera;

		public global::UnityEngine.Camera CharacterCamera
		{
			get
			{
				return charaCamera;
			}
			set
			{
				charaCamera = value;
				hasCamera = charaCamera != null;
			}
		}

		private static global::UnityEngine.Camera FindCamera(global::UnityEngine.GameObject gameObject)
		{
			global::UnityEngine.Camera camera;
			if (gameObject.TryGetComponent<global::UnityEngine.Camera>(out var component))
			{
				camera = component;
			}
			else
			{
				camera = global::UnityEngine.Camera.main;
				if (!(camera != null))
				{
					global::UnityEngine.Camera[] allCameras = global::UnityEngine.Camera.allCameras;
					camera = ((allCameras.Length == 0) ? null : allCameras[0]);
				}
			}
			return camera;
		}

		private void OnValidate()
		{
			hasCamera = charaCamera != null;
		}

		private void Start()
		{
			if (charaCamera == null)
			{
				charaCamera = FindCamera(gameObject);
			}
			hasCamera = charaCamera != null;
			toonDistanceStartId = global::UnityEngine.Shader.PropertyToID("_ToonDistanceStart");
			toonDistanceEndId = global::UnityEngine.Shader.PropertyToID("_ToonDistanceEnd");
			toonDistanceScaleId = global::UnityEngine.Shader.PropertyToID("_ToonDistanceScale");
		}

		private void LateUpdate()
		{
			if (hasCamera)
			{
				bool usePhysicalProperties = charaCamera.usePhysicalProperties;
				global::UnityEngine.Camera camera = charaCamera;
				float num = ((!usePhysicalProperties) ? camera.fieldOfView : global::UnityEngine.Camera.FocalLengthToFieldOfView(camera.focalLength, charaCamera.sensorSize.y));
				float num2 = toonDistanceStart;
				float num3 = toonDistanceRange;
				float num4 = baseHeadSize;
				float num5 = 0.001f;
				float num6 = num3;
				uint num7 = (uint)global::System.BitConverter.SingleToInt32Bits(num6);
				uint num8 = (uint)global::System.BitConverter.SingleToInt32Bits(num5);
				toonDistanceRange = ((num6 == num5) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 & num8)) : (((num7 & 0x7FFFFFFF) > 2139095040 && (num7 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : (((num8 & 0x7FFFFFFF) > 2139095040 && (num8 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : (((num7 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : (((num8 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : ((!(num6 > num5)) ? num5 : num6))))));
				float num9 = global::ReSekai.Decompiler.NativeImports.sinf(num * ((float)3.141592653589793 / 180f));
				global::UnityEngine.Shader.SetGlobalFloat(toonDistanceStartId, num2);
				int nameID = toonDistanceEndId;
				float num10 = 0.001f;
				float num11 = num3;
				uint num12 = (uint)global::System.BitConverter.SingleToInt32Bits(num11);
				uint num13 = (uint)global::System.BitConverter.SingleToInt32Bits(num10);
				global::UnityEngine.Shader.SetGlobalFloat(nameID, num2 - ((num11 == num10) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 & num13)) : (((num12 & 0x7FFFFFFF) > 2139095040 && (num12 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : (((num13 & 0x7FFFFFFF) > 2139095040 && (num13 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : (((num12 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : (((num13 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : ((!(num11 > num10)) ? num10 : num11)))))));
				global::UnityEngine.Shader.SetGlobalFloat(toonDistanceScaleId, num4 / num9);
			}
		}
	}
}
