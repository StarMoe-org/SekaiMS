using System;
using CP;
using JetBrains.Annotations;
using Sekai.ApiData;
using Sekai.Constants;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class UIPartsFixtureThumbnail : global::Sekai.UIPartsItemThumbnail
	{
		public class FixtureThumbnailData
		{
			public int quantity;

			public readonly global::Sekai.ApiData.MasterMysekaiFixture MasterFixture;

			[global::JetBrains.Annotations.CanBeNullAttribute]
			public readonly global::Sekai.ApiData.MasterMysekaiFixtureAnotherColor MasterFixtureAnotherColor;

			public readonly FixtureColorData ColorData;

			public readonly int TextureId = 1;

			public readonly global::Sekai.ApiData.MasterMysekaiFixtureMainGenre MysekaiFixtureMainGenre;

			public readonly global::Sekai.ApiData.MasterMysekaiFixtureSubGenre MysekaiFixtureSubGenre;

			public int? cardId;

			public bool? isSpecialTraining;

			public long? lastObtainedAt;

			public readonly bool IsDefault;

			public readonly bool ShowsInPlacedLabel;

			public int MysekaiFixtureMainGenreId => MysekaiFixtureMainGenre?.id ?? 0;

			public int MysekaiFixtureSubGenreId => MysekaiFixtureSubGenre?.id ?? 0;

			public bool IsMission { get; private set; }

			public string ThumbnailAssetBunldeName { get; }

			public string ThumbnailFileName { get; }

			public bool IsAnotherColor()
			{
				return TextureId != 1;
			}

			public FixtureThumbnailData(int fixtureId)
			{
				TextureId = 1;
				MasterFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixture(fixtureId);
				MasterFixtureAnotherColor = null;
				ColorData = FixtureColorDataFactory.Create(MasterFixture, MasterFixtureAnotherColor, TextureId);
				MysekaiFixtureMainGenre = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiFixtureMainGenre(MasterFixture.mysekaiFixtureMainGenreId);
				MysekaiFixtureSubGenre = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiFixtureSubGenre(MasterFixture.mysekaiFixtureSubGenreId);
				quantity = 1;
				IsDefault = true;
				ThumbnailAssetBunldeName = MysekaiFixtureUtility.GetFixtureThumbnailAssetBundleName(MasterFixture, TextureId);
				ThumbnailFileName = MysekaiFixtureUtility.GetFixtureThumbnailFileName(MasterFixture, TextureId);
			}

			public FixtureThumbnailData(global::Sekai.ApiData.UserMysekaiFixture fixture)
			{
				TextureId = fixture.textureId;
				MasterFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixture(fixture.mysekaiFixtureId);
				MasterFixtureAnotherColor = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixtureAnotherColor(fixture.mysekaiFixtureId, TextureId);
				ColorData = FixtureColorDataFactory.Create(MasterFixture, MasterFixtureAnotherColor, TextureId);
				MysekaiFixtureMainGenre = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiFixtureMainGenre(MasterFixture.mysekaiFixtureMainGenreId);
				MysekaiFixtureSubGenre = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiFixtureSubGenre(MasterFixture.mysekaiFixtureSubGenreId);
				int num = fixture.quantity;
				global::Sekai.ApiData.MasterMysekaiFixture masterFixture = MasterFixture;
				quantity = num;
				ThumbnailAssetBunldeName = MysekaiFixtureUtility.GetFixtureThumbnailAssetBundleName(masterFixture, TextureId);
				ThumbnailFileName = MysekaiFixtureUtility.GetFixtureThumbnailFileName(MasterFixture, TextureId);
			}

			public FixtureThumbnailData(int fixtureId, int textureId, int quantity, bool showsInPlacedLabel = false, bool isMission = false)
			{
				TextureId = textureId;
				MasterFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixture(fixtureId);
				MasterFixtureAnotherColor = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixtureAnotherColor(fixtureId, TextureId);
				ColorData = FixtureColorDataFactory.Create(MasterFixture, MasterFixtureAnotherColor, TextureId);
				MysekaiFixtureMainGenre = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiFixtureMainGenre(MasterFixture.mysekaiFixtureMainGenreId);
				MysekaiFixtureSubGenre = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiFixtureSubGenre(MasterFixture.mysekaiFixtureSubGenreId);
				this.quantity = quantity;
				ShowsInPlacedLabel = showsInPlacedLabel;
				IsMission = isMission;
				ThumbnailAssetBunldeName = MysekaiFixtureUtility.GetFixtureThumbnailAssetBundleName(MasterFixture, TextureId);
				ThumbnailFileName = MysekaiFixtureUtility.GetFixtureThumbnailFileName(MasterFixture, TextureId);
			}

			public FixtureThumbnailData(global::Sekai.ApiData.UserMysekaiCanvas canvas)
			{
				TextureId = 1;
				MasterFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixture(canvas.mysekaiFixtureId);
				MasterFixtureAnotherColor = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixtureAnotherColor(canvas.mysekaiFixtureId, TextureId);
				ColorData = FixtureColorDataFactory.Create(MasterFixture, MasterFixtureAnotherColor, TextureId);
				MysekaiFixtureMainGenre = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiFixtureMainGenre(MasterFixture.mysekaiFixtureMainGenreId);
				MysekaiFixtureSubGenre = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiFixtureSubGenre(MasterFixture.mysekaiFixtureSubGenreId);
				quantity = canvas.quantity;
				int value = canvas.cardId;
				int? num = null;
				cardId = value;
				bool value2 = canvas.isSpecialTraining;
				bool? flag = null;
				isSpecialTraining = value2;
				long value3 = canvas.lastObtainedAt;
				long? num2 = null;
				num2 = value3;
				global::Sekai.ApiData.MasterMysekaiFixture masterFixture = MasterFixture;
				lastObtainedAt = num2;
				ThumbnailAssetBunldeName = MysekaiFixtureUtility.GetFixtureThumbnailAssetBundleName(masterFixture, TextureId);
				ThumbnailFileName = MysekaiFixtureUtility.GetFixtureThumbnailFileName(MasterFixture, TextureId);
			}

			public FixtureThumbnailData(int fixtureId, int cardId, bool isSpecialTraining, int quantity, bool showsInPlacedLabel = false, bool isMission = false)
			{
				TextureId = 1;
				MasterFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixture(fixtureId);
				MasterFixtureAnotherColor = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixtureAnotherColor(fixtureId, TextureId);
				ColorData = FixtureColorDataFactory.Create(MasterFixture, MasterFixtureAnotherColor, TextureId);
				MysekaiFixtureMainGenre = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiFixtureMainGenre(MasterFixture.mysekaiFixtureMainGenreId);
				MysekaiFixtureSubGenre = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiFixtureSubGenre(MasterFixture.mysekaiFixtureSubGenreId);
				this.quantity = quantity;
				int? num = null;
				this.cardId = cardId;
				bool? flag = null;
				flag = isSpecialTraining;
				ShowsInPlacedLabel = showsInPlacedLabel;
				IsMission = isMission;
				this.isSpecialTraining = flag;
				ThumbnailAssetBunldeName = MysekaiFixtureUtility.GetFixtureThumbnailAssetBundleName(MasterFixture, TextureId);
				ThumbnailFileName = MysekaiFixtureUtility.GetFixtureThumbnailFileName(MasterFixture, TextureId);
			}
		}

		[global::UnityEngine.SerializeField]
		protected global::Sekai.UI.CustomRawImage _subThumbnailImage;

		private FixtureThumbnailData _fixtureThumbnailData;

		public global::Sekai.ApiData.MasterMysekaiFixture MasterFixture => _fixtureThumbnailData?.MasterFixture;

		public int TextureId => _fixtureThumbnailData?.TextureId ?? 1;

		public int? CardId => _fixtureThumbnailData.cardId;

		public bool? IsSpecialTraining => _fixtureThumbnailData.isSpecialTraining;

		public void Setup(FixtureThumbnailData fixtureThumbnailData, global::System.Action onClick, global::System.Action<global::Sekai.AssetManager.BundleElement> onSuccess = null, global::System.Action<global::Sekai.AssetManager.BundleElement> onError = null)
		{
			if (_subThumbnailImage != null)
			{
				_subThumbnailImage.gameObject.SetActive(value: false);
			}
			_fixtureThumbnailData = fixtureThumbnailData;
			global::Sekai.ApiData.MasterMysekaiFixture masterFixture = fixtureThumbnailData.MasterFixture;
			global::Sekai.UserResource userResource = new global::Sekai.UserResource();
			userResource.resourceId = masterFixture?.id ?? 0;
			userResource.resourceType = global::Sekai.Constants.ResourceType.mysekai_fixture.ToString();
			userResource.resourceLevel = 0;
			userResource.quantity = fixtureThumbnailData.quantity;
			SetupMysekaiFixture(userResource, _fixtureThumbnailData?.TextureId ?? 1, onSuccess, onError);
			button.RemoveAllAndAddListener(onClick);
			Interactable = true;
			if (masterFixture != null && masterFixture.FixtureType == global::Sekai.MysekaiFixtureType.canvas && ((int?)_fixtureThumbnailData.cardId).HasValue)
			{
				SetCanvasSubIcon();
			}
		}

		public void RegisterOnLongPress(global::System.Action onLongPress)
		{
			button.OnLongPressEvent = onLongPress;
		}

		private void SetCanvasSubIcon()
		{
			if (!(_subThumbnailImage == null))
			{
				_subThumbnailImage.gameObject.SetActive(value: true);
				global::Sekai.MasterCard masterCard = global::Sekai.CardUtility.GetMasterCard(_fixtureThumbnailData.cardId.Value);
				FixtureThumbnailData fixtureThumbnailData = _fixtureThumbnailData;
				string text = (((bool?)fixtureThumbnailData.isSpecialTraining).HasValue ? ((!fixtureThumbnailData.isSpecialTraining.Value) ? "_normal" : "_after_training") : "_normal");
				global::UnityEngine.Texture2D texture = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundle<global::UnityEngine.Texture2D>(global::Sekai.AssetBundleNames.GetCharacterThumbnailName(), masterCard.assetbundleName + text);
				_subThumbnailImage.texture = texture;
			}
		}

		public void Setup(FixtureThumbnailData fixtureThumbnailData, global::Sekai.UI.SeType seType = global::Sekai.UI.SeType.MysekaiSelect)
		{
			_fixtureThumbnailData = fixtureThumbnailData;
			global::Sekai.UserResource userResource = new global::Sekai.UserResource();
			userResource.resourceId = fixtureThumbnailData.MasterFixture.id;
			userResource.resourceType = global::Sekai.Constants.ResourceType.mysekai_fixture.ToString();
			userResource.resourceLevel = 0;
			userResource.quantity = fixtureThumbnailData.quantity;
			SetupMysekaiFixture(userResource, _fixtureThumbnailData?.TextureId ?? 1, null, null);
		}

		public void SetInnerTextColor(global::UnityEngine.Color color)
		{
			SetInnerColor(color);
		}

		public void UpdateQuantity(int newQuantity)
		{
			FixtureThumbnailData fixtureThumbnailData = _fixtureThumbnailData;
			if (fixtureThumbnailData != null)
			{
				fixtureThumbnailData.quantity = newQuantity;
				global::UnityEngine.Color fONT_COLOR_PINK = global::Sekai.ColorUtility.FONT_COLOR_PINK2;
				global::UnityEngine.Color fONT_COLOR_BLACK = global::Sekai.ColorUtility.FONT_COLOR_BLACK;
				SetQuantityWithColor(newQuantity, (newQuantity >= 1) ? fONT_COLOR_BLACK : fONT_COLOR_PINK);
			}
		}
	}
}
