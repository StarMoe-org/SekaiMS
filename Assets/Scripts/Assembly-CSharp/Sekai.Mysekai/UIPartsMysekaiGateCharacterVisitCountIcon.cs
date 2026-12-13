using System;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai
{
	public sealed class UIPartsMysekaiGateCharacterVisitCountIcon : global::UnityEngine.MonoBehaviour, global::System.IDisposable
	{
		private const string VISIT_COUNT_ICON_NAME_FORMAT = "icon_people_{0}_wh";

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UITextureLoader _characterVisitCountIcon;

		public void Setup(int characterVisitCount)
		{
			_characterVisitCountIcon.LoadSync("mysekai/ui/mysekai_gate", $"icon_people_{characterVisitCount}_wh", () =>
			{
				_characterVisitCountIcon.RawImage.SetNativeSize();
			});
		}

		public void Dispose()
		{
			_characterVisitCountIcon.HideTargetGraphic();
			_characterVisitCountIcon.Unload();
		}
	}
}
