using System;
using Sekai.Mysekai.ContentList;
using UnityEngine;

namespace Sekai.Mysekai
{
	[global::System.SerializableAttribute]
	public class ContentListSelectorCellSettingData
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.Mysekai.ContentList.ContentListType _listType;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Sprite _sprite;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Sprite _disableSprite;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Color _selectColor = new global::UnityEngine.Color
		{
			r = 1f,
			g = 1f,
			b = 1f,
			a = 1f
		};

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Color _unselectColor = new global::UnityEngine.Color
		{
			r = 1f,
			g = 1f,
			b = 1f,
			a = 1f
		};

		public global::Sekai.Mysekai.ContentList.ContentListType ListType => _listType;

		public global::UnityEngine.Sprite Sprite => _sprite;

		public global::UnityEngine.Sprite DisableSprite => _disableSprite;

		public global::UnityEngine.Color SelectColor => _selectColor;

		public global::UnityEngine.Color UnselectColor => _unselectColor;
	}
}
