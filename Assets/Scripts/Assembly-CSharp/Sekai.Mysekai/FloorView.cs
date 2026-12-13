using System.Text.RegularExpressions;
using CP;
using JetBrains.Annotations;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class FloorView : global::UnityEngine.MonoBehaviour
	{
		private bool _isSetup;

		private global::UnityEngine.MaterialPropertyBlock _materialPropertyBlock;

		[global::JetBrains.Annotations.CanBeNullAttribute]
		private global::UnityEngine.Renderer _floorRenderer;

		private void Setup()
		{
			_isSetup = true;
			_materialPropertyBlock = new global::UnityEngine.MaterialPropertyBlock();
			_floorRenderer = GetComponentInChildren<global::UnityEngine.Renderer>();
			if (_floorRenderer == null)
			{
				global::CP.LogUtility.LogError("床材からレンダラーが取得できません " + gameObject.name);
			}
		}

		public void ChangeFloorAppearance(global::UnityEngine.Texture2D texture, string assetBundleName)
		{
			if (!_isSetup)
			{
				Setup();
			}
			if (!(_floorRenderer == null))
			{
				if (texture == null)
				{
					global::CP.LogUtility.LogError("指定されたテクスチャがnullなので、床の見た目が変更できません " + gameObject.name);
					return;
				}
				_floorRenderer.GetPropertyBlock(_materialPropertyBlock);
				SetFloorMaterialParam(assetBundleName, _materialPropertyBlock, texture);
				texture.requestedMipmapLevel = 0;
				_materialPropertyBlock.SetTexture(ShaderPropertyId.MainTex, texture);
				_floorRenderer.SetPropertyBlock(_materialPropertyBlock);
			}
		}

		private void SetFloorMaterialParam(string assetBundleName, global::UnityEngine.MaterialPropertyBlock materialPropertyBlock, global::UnityEngine.Texture2D texture)
		{
			bool flag = int.TryParse(global::System.Text.RegularExpressions.Regex.Match(texture.name, assetBundleName).Groups[1].Value, out var result);
			int num = ((result == 0) ? 1 : result);
			materialPropertyBlock.SetInt(ShaderPropertyId.ObjectShader.UVSelection, (num + -1 != 2) ? (((num + -1 == 1) ? 1 : 0) & 1) : (num + -1));
		}
	}
}
