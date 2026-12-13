using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class MysekaiGateInvitationUnitTabItem : global::Sekai.UI.GenericTabItem<global::Sekai.Mysekai.MysekaiGateInvitationUnitTabData>
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage _unitIconImage;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _offPartsRoot;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _onPartsRoot;

		protected override void RefreshInternal()
		{
			MysekaiGateInvitationUnitTabData data = _data;
			_unitIconImage.SpriteName = data.IconSpriteName;
			ApplySelected();
		}

		public override void ApplySelected()
		{
			base.ApplySelected();
			bool isSelected = IsSelected;
			if (_offPartsRoot != null)
			{
				_offPartsRoot.SetActive(!isSelected);
			}
			if (_onPartsRoot != null)
			{
				_onPartsRoot.SetActive(isSelected);
			}
		}
	}
}
