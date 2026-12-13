using System;
using Sekai.Mysekai.Data;
using Sekai.Mysekai.Rendering;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class SiteTreasureShadowViewModel
	{
		private static class PropertyId
		{
			public static readonly int TreasurePositionArray = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_MysekaiTreasurePositionArray");

			public static readonly int ShadowEdgeSmoothness = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_MysekaiTreasureShadowEdgeSmoothness");

			public static readonly int ShadowIntensityArray = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_MysekaiTreasureShadowIntensityArray");
		}

		private const int TREASURE_SHAODW_MAX_COUNT = 2;

		public readonly global::Sekai.Mysekai.Data.TreasureShadowData[] TreasureShadows;

		public readonly global::UnityEngine.Vector4[] _treasurePositionArray = new global::UnityEngine.Vector4[2];

		public readonly float[] _shadowIntensityArray = new float[2];

		private global::Sekai.Mysekai.Data.MysekaiGraphicsConfig _graphicsConfig;

		public int ShadowCount => 2;

		static SiteTreasureShadowViewModel()
		{
			global::UnityEngine.Vector4[] array = new global::UnityEngine.Vector4[2];
			float[] array2 = new float[2];
			int num = array.Length;
			int num2 = 0;
			bool flag = true;
			while (true)
			{
				if ((uint)num2 >= (uint)num)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				array[num2] = default;
				array2[num2] = 0f;
				if (!flag)
				{
					break;
				}
				num2 = 1;
				flag = false;
			}
			global::UnityEngine.Shader.SetGlobalVectorArray(PropertyId.TreasurePositionArray, array);
			global::UnityEngine.Shader.SetGlobalFloatArray(PropertyId.ShadowIntensityArray, array2);
		}

		public SiteTreasureShadowViewModel()
		{
			TreasureShadows = new global::Sekai.Mysekai.Data.TreasureShadowData[2];
			global::Sekai.Mysekai.Data.TreasureShadowData[] treasureShadows = TreasureShadows;
			long num = 0L;
			while (true)
			{
				if (num >= treasureShadows.Length)
				{
					return;
				}
				global::Sekai.Mysekai.Data.TreasureShadowData treasureShadowData = new global::Sekai.Mysekai.Data.TreasureShadowData();
				if (treasureShadowData != null)
				{
					object obj = treasureShadowData;
					if (((!treasureShadows.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
					{
						break;
					}
				}
				treasureShadows[(nint)num] = treasureShadowData;
				treasureShadows = TreasureShadows;
				num++;
			}
			throw new global::System.ArrayTypeMismatchException();
		}

		public void Blit()
		{
			long num = 0L;
			bool flag = true;
			while (true)
			{
				global::Sekai.Mysekai.Data.TreasureShadowData treasureShadowData = TreasureShadows[(nint)num];
				if (treasureShadowData == null)
				{
					throw new global::System.NullReferenceException();
				}
				global::UnityEngine.Vector4[] treasurePositionArray = _treasurePositionArray;
				if ((uint)num >= (uint)treasurePositionArray.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				float x = treasureShadowData.TreasurePosition.x;
				float y = treasureShadowData.TreasurePosition.y;
				float z = treasureShadowData.TreasurePosition.z;
				treasurePositionArray[(nint)num] = new global::UnityEngine.Vector4
				{
					x = x,
					y = y,
					z = z
				};
				_shadowIntensityArray[(nint)num] = treasureShadowData.ShadowIntensity;
				if (!flag)
				{
					break;
				}
				num = 1L;
				flag = false;
			}
			if (_graphicsConfig == null)
			{
				_graphicsConfig = MysekaiGraphicsConfigLoader.LoadFromResource();
			}
			if (_graphicsConfig != null)
			{
				global::Sekai.Mysekai.Rendering.MysekaiShaderUtility.SetGlobalFloatSafe(value: _graphicsConfig.TreasureShadowSettingsData.EdgeSmoothness, nameId: PropertyId.ShadowEdgeSmoothness);
			}
			global::Sekai.Mysekai.Rendering.MysekaiShaderUtility.SetGlobalVectorArraySafe(PropertyId.TreasurePositionArray, _treasurePositionArray, 0f);
			global::Sekai.Mysekai.Rendering.MysekaiShaderUtility.SetGlobalFloatArraySafe(PropertyId.ShadowIntensityArray, _shadowIntensityArray, 0f);
		}
	}
}
