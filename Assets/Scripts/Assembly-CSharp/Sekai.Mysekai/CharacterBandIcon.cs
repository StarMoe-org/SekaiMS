using CP;
using Sekai.UI;
using UnityEngine;
using UnityEngine.U2D;

namespace Sekai.Mysekai
{
	public sealed class CharacterBandIcon : global::UnityEngine.MonoBehaviour
	{
		private const string SUB_CHARACTER_ICON_ATLAS_ASSET_BUNDLE = "character_icon/sub_character";

		private const string SUB_CHARACTER_ICON_ATLAS_FILE_NAME = "SubCharacterIconAtlas";

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage _iconImage;

		private global::Sekai.AssetBundleLoader _assetBundleLoader;

		public void Setup(int gameCharacterUnitId)
		{
			global::Sekai.MasterCharacter2D masterCharacter2D = global::Sekai.CharacterUtility.ConvertGameCharacterUnitToCharacter2D(gameCharacterUnitId);
			if (masterCharacter2D == null)
			{
				Hide();
			}
			Setup(new global::Sekai.Character2DModel(masterCharacter2D));
		}

		public void Setup(global::Sekai.Character2DModel character2D)
		{
			global::Sekai.SDGameCharacterIconConfiguration sDGameCharacterIconConfiguration = new global::Sekai.SDGameCharacterIconConfiguration(character2D, global::Sekai.UIPartsCharacterIcon.Size.Manual, global::Sekai.SDGameCharacterIconConfiguration.IconType.WithFrame);
			if (character2D.CharacterType == global::Sekai.Character2DModel.Character2DType.sub_game_character)
			{
				global::Sekai.AssetBundleLoader assetBundleLoader = _assetBundleLoader;
				global::UnityEngine.U2D.SpriteAtlas spriteAtlas;
				if (assetBundleLoader == null)
				{
					_assetBundleLoader = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundle("character_icon/sub_character");
					spriteAtlas = _assetBundleLoader.LoadResource<global::UnityEngine.U2D.SpriteAtlas>("SubCharacterIconAtlas");
				}
				else
				{
					spriteAtlas = assetBundleLoader.LoadResource<global::UnityEngine.U2D.SpriteAtlas>("SubCharacterIconAtlas");
				}
				if (spriteAtlas == null)
				{
					return;
				}
				_iconImage.sprite = spriteAtlas.GetSprite(((global::Sekai.IUIPartsCharacterIconConfiguration)sDGameCharacterIconConfiguration).IconSpriteName);
			}
			else
			{
				_iconImage.SpriteName = ((global::Sekai.IUIPartsCharacterIconConfiguration)sDGameCharacterIconConfiguration).IconSpriteName;
			}
			Show();
		}

		public void Show()
		{
			gameObject.SetActive(value: true);
		}

		public void Hide()
		{
			gameObject.SetActive(value: false);
		}

		private void OnDestroy()
		{
			Dispose();
		}

		public void Dispose()
		{
			_iconImage.sprite = null;
			if (_assetBundleLoader != null)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.Dispose("character_icon/sub_character");
				_assetBundleLoader = null;
			}
		}
	}
}
