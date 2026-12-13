using CP;
using Cysharp.Threading.Tasks;
using Sekai.ApiData;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;
using UnityEngine.UI;

namespace Sekai.Mysekai
{
	public sealed class MysekaiInfoRankPage : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage _filmRawImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage[] _tapeImages;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _selectedPhotoButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsPhotoFramePreview _photoFramePreview;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _mysekaiRankText;

		[global::UnityEngine.SerializeField]
		private UIPartsMysekaiRankGauge _mysekaiRankGauge;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _fixtureMyRoomPutLimitCostText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _fixtureHomePutLimitCostText;

		public void Setup(MysekaiInfoRankPageViewDataModel viewDataModel)
		{
			int mysekaiRank = viewDataModel.MysekaiRank;
			_mysekaiRankText.SetText(mysekaiRank.ToString());
			_mysekaiRankGauge.Setup(viewDataModel.RankGaugeViewDataModel);
			int fixtureHomePutLimitPutCost = viewDataModel.FixtureHomePutLimitPutCost;
			_fixtureHomePutLimitCostText.SetText(fixtureHomePutLimitPutCost.ToString());
			_fixtureMyRoomPutLimitCostText.SetText(global::Sekai.WordingManager.GetFormat("MSG_MYSEKAI_FIXTURE_MYROOM_LAYOUT_COST", viewDataModel.FixtureMyRoomPutLimitPutCost));
			_selectedPhotoButton.RemoveAllAndAddListener(viewDataModel.OnSelectedPhoto);
			SetupPhotoAsync().Forget();
			if (MysekaiTutorialManager.IsTutorial)
			{
				_selectedPhotoButton.enabled = false;
			}
		}

		public void SetupFilmImage(global::UnityEngine.Texture2D filmTexture)
		{
			bool flag = filmTexture != null;
			_filmRawImage.texture = ((!flag) ? null : filmTexture);
			_filmRawImage.enabled = flag;
		}

		public void SetupTapeImage(global::UnityEngine.Sprite tapeSprite)
		{
			bool flag = tapeSprite != null;
			global::Sekai.UI.CustomImage[] tapeImages = _tapeImages;
			if (tapeImages.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				global::Sekai.UI.CustomImage customImage = tapeImages[(nint)num];
				customImage.sprite = ((!flag) ? null : tapeSprite);
				customImage.type = global::UnityEngine.UI.Image.Type.Sliced;
				customImage.enabled = flag;
				if (num2 + 1 >= tapeImages.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask SetupPhotoAsync()
		{
			int settingPhotoSeq = MysekaiInfoUtility.GetSettingPhotoSeq();
			global::Sekai.ApiData.UserMysekaiPhoto userMysekaiPhoto = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetUserMysekaiPhoto(settingPhotoSeq);
			global::Sekai.ApiData.UserMysekaiPhoto userMysekaiPhoto2 = userMysekaiPhoto;
			if (userMysekaiPhoto2 == null)
			{
				_photoFramePreview.Hide();
				return;
			}
			global::UnityEngine.Texture2D photoTexture = await MysekaiPhotoAlbumUtility.GetCacheOrDownloadPhotoThumbnailTexture(userMysekaiPhoto2.imagePath);
			_photoFramePreview.Setup(photoTexture, userMysekaiPhoto.mysekaiPhotoDecorationId);
			_photoFramePreview.Show();
		}
	}
}
