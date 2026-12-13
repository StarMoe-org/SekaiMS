using System.Text.RegularExpressions;
using CP;
using NaughtyAttributes;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class WallView : global::UnityEngine.MonoBehaviour
	{
		private bool _isSetup;

		private global::UnityEngine.MaterialPropertyBlock _materialPropertyBlock;

		[global::NaughtyAttributes.ShowNonSerializedFieldAttribute]
		private global::UnityEngine.Renderer _wallRenderer;

		private void Setup()
		{
			_isSetup = true;
			_materialPropertyBlock = new global::UnityEngine.MaterialPropertyBlock();
			_wallRenderer = GetComponentInChildren<global::UnityEngine.Renderer>();
			if (_wallRenderer == null)
			{
				global::CP.LogUtility.LogError("壁材からレンダラーが取得できません " + gameObject.name);
			}
		}

		public void ChangeWallAppearance(global::UnityEngine.Texture2D texture, string assetBundleName)
		{
			if (!_isSetup)
			{
				Setup();
			}
			if (!(_wallRenderer == null))
			{
				if (texture == null)
				{
					global::CP.LogUtility.LogError("指定されたテクスチャがnullなので、壁の見た目が変更できません " + gameObject.name);
					return;
				}
				_wallRenderer.GetPropertyBlock(_materialPropertyBlock);
				SetWallMaterialParam(assetBundleName, _materialPropertyBlock, texture);
				texture.requestedMipmapLevel = 0;
				_materialPropertyBlock.SetTexture(ShaderPropertyId.MainTex, texture);
				_wallRenderer.SetPropertyBlock(_materialPropertyBlock);
			}
		}

		private void SetWallMaterialParam(string assetBundleName, global::UnityEngine.MaterialPropertyBlock materialPropertyBlock, global::UnityEngine.Texture2D texture)
		{
			bool flag = int.TryParse(global::System.Text.RegularExpressions.Regex.Match(texture.name, assetBundleName).Groups[1].Value, out var result);
			int num = ((result == 0) ? 1 : result);
			materialPropertyBlock.SetInt(ShaderPropertyId.ObjectShader.MainTextureUV, (num + -1 != 2) ? ((((num + -1 == 1) ? 1 : 0) & 1) << 1) : 3);
		}
	}
}
