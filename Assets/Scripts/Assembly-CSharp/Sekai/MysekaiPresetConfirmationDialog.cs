using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class MysekaiPresetConfirmationDialog : Common2ButtonDialog
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage _presetImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _messageText;

		public void Setup(global::UnityEngine.Texture2D image, string message, string positiveButtonText)
		{
			_presetImage.texture = image;
			_messageText.text = message;
			positiveButtonLabelMesh.text = positiveButtonText;
		}
	}
}
