using CP;
using FancyScrollView;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;
using UnityEngine.Serialization;

namespace Sekai.Mysekai
{
	public sealed class MysekaiBGMSelectChangeVocalListCell : global::FancyScrollView.FancyScrollRectCell<global::Sekai.Mysekai.MysekaiBGMSelectChangeVocalListCellData>
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _captionText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _vocalText;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _lockedObject;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("lockButton")]
		private global::Sekai.UI.CustomButton _lockButton;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("balloon")]
		private global::Sekai.UI.UIPartsReleaseConditionsBalloon _balloon;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _selectedObject;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _selectedbutton;

		public override void UpdateContent(MysekaiBGMSelectChangeVocalListCellData cellData)
		{
			_captionText.SetText(cellData.Caption);
			SetVocalText(cellData.VocalText);
			if (cellData.IsReleased)
			{
				_lockedObject.SetActive(value: false);
				_selectedbutton.RemoveAllAndAddListener(cellData.OnSelected);
			}
			else
			{
				global::Sekai.MasterReleaseCondition rc = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterReleaseCondition(cellData.ReleaseConditionId);
				_balloon.Initialize();
				_lockButton.RemoveAllAndAddListener(() =>
				{
					OnClickLock(rc);
				});
				_balloon.gameObject.SetActive(value: false);
				_lockedObject.SetActive(value: true);
				_selectedbutton.RemoveAllListeners();
			}
			_selectedObject.SetActive(cellData.IsSelected);
		}

		private void SetVocalText(string vocalStr)
		{
			global::Sekai.UI.CustomTextMesh vocalText = _vocalText;
			int length = vocalStr.Length;
			float fontSize = vocalText.FontSize;
			global::UnityEngine.Rect rect = _vocalText.rectTransform.rect;
			_vocalText.SetText((fontSize * (float)length <= rect.width) ? vocalStr : global::Sekai.MusicUtility.ConvertNamesTextToMultiLineText(vocalStr));
		}

		private void OnClickLock(global::Sekai.MasterReleaseCondition releaseCondition)
		{
			_balloon.gameObject.SetActive(value: true);
			global::Sekai.UI.UIPartsReleaseConditionsBalloon.ViewData viewData = new global::Sekai.UI.UIPartsReleaseConditionsBalloon.ViewData((releaseCondition.ReleaseConditionType != global::Sekai.ReleaseConditionType.music_shop) ? global::Sekai.WordingManager.Get("WARD_EXCHANGE_ANOTHER_VOCAL") : releaseCondition.sentence);
			_balloon.Setup(viewData);
			_balloon.Show();
		}

		private void OnDestroy()
		{
			_lockButton.RemoveAllListeners();
			_selectedbutton.RemoveAllListeners();
		}
	}
}
