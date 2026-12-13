using CP;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class LearnPhenomenaSubWindowDialog : global::Sekai.SubWindowDialog
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage _itemImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UIPartsCommonBalloon _balloon;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _button;

		private string _balloonText;

		public void Setup(string balloonText, global::UnityEngine.Texture image)
		{
			_balloon.Initialize();
			_button.RemoveAllAndAddListener(OnClick);
			_itemImage.texture = image;
			messageBodyText.text = global::Sekai.WordingManager.GetFormat("MSG_LEARN_PHENOMENA", balloonText);
			_balloonText = balloonText;
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("se_get_blueprint");
		}

		private void OnClick()
		{
			_balloon.Setup(_balloonText);
		}

		private void OnDestroy()
		{
			_itemImage.texture = null;
		}
	}
}
