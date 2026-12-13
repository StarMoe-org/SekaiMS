using System.Collections.Generic;
using CP;
using JetBrains.Annotations;
using Sekai.Scripts.Mysekai.Fixture.Constants;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class FixtureColorData
	{
		public readonly int ColorTextureId = 1;

		public readonly global::UnityEngine.Texture2D Texture;

		[global::JetBrains.Annotations.CanBeNullAttribute]
		public readonly global::UnityEngine.Texture2D EmissionTexture;

		public readonly global::System.Collections.Generic.Dictionary<global::Sekai.Scripts.Mysekai.Fixture.Constants.AdditionalTextureConstants.AdditionalTextureType, global::System.Collections.Generic.List<global::UnityEngine.Texture2D>> AdditionalTextures = new global::System.Collections.Generic.Dictionary<global::Sekai.Scripts.Mysekai.Fixture.Constants.AdditionalTextureConstants.AdditionalTextureType, global::System.Collections.Generic.List<global::UnityEngine.Texture2D>>();

		public readonly global::UnityEngine.Color IconColor = new global::UnityEngine.Color
		{
			r = 0.5f,
			g = 0.5f,
			b = 0.5f,
			a = 1f
		};

		public readonly bool IsSetDisableCover;

		public FixtureColorData(global::UnityEngine.Texture2D texture, [global::JetBrains.Annotations.CanBeNullAttribute] global::System.Collections.Generic.Dictionary<global::Sekai.Scripts.Mysekai.Fixture.Constants.AdditionalTextureConstants.AdditionalTextureType, global::System.Collections.Generic.List<global::UnityEngine.Texture2D>> additionalTexturesDict)
		{
			Texture = texture;
			AdditionalTextures = additionalTexturesDict;
		}

		public FixtureColorData(global::UnityEngine.Texture2D texture, [global::JetBrains.Annotations.CanBeNullAttribute] global::System.Collections.Generic.Dictionary<global::Sekai.Scripts.Mysekai.Fixture.Constants.AdditionalTextureConstants.AdditionalTextureType, global::System.Collections.Generic.List<global::UnityEngine.Texture2D>> additionalTexturesDict, string colorCode, int colorTextureId, bool isSetDisableCover = false)
		{
			int colorTextureId2;
			if (colorTextureId > 0)
			{
				colorTextureId2 = colorTextureId;
			}
			else
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"不正なcolorTextureIdが指定されました : colorTextureId = {colorTextureId}");
				colorTextureId2 = 1;
			}
			global::UnityEngine.Color iconColor;
			global::UnityEngine.Color color;
			if (string.IsNullOrEmpty(colorCode))
			{
				iconColor = new global::UnityEngine.Color
				{
					r = 1f,
					g = 1f,
					b = 1f,
					a = 1f
				};
			}
			else if (UnityEngine.ColorUtility.TryParseHtmlString(colorCode, out color))
			{
				iconColor = color;
			}
			else
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "おかしなカラーコードが家具関連のマスタに指定されています : colorCode=" + colorCode);
				iconColor = new global::UnityEngine.Color
				{
					r = 1f,
					b = 1f,
					a = 1f
				};
			}
			Texture = texture;
			AdditionalTextures = additionalTexturesDict;
			IsSetDisableCover = isSetDisableCover;
			ColorTextureId = colorTextureId2;
			IconColor = iconColor;
		}
	}
}
