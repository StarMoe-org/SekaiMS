using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class MysekaiBGMSelectView : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		public MysekaiBGMPlayerView bgmPlayerView;

		[global::UnityEngine.SerializeField]
		public global::Sekai.MusicSelect musicSelect;

		[global::UnityEngine.SerializeField]
		public global::Sekai.MusicSelectUnitTabList categoryTabList;

		[global::UnityEngine.SerializeField]
		public global::Sekai.UI.CustomDropdown sortDropDown;

		[global::UnityEngine.SerializeField]
		public global::Sekai.FreeWordFilterContent freeWordFilterContent;

		[global::UnityEngine.SerializeField]
		public global::Sekai.UI.CustomButton filterButton;

		[global::UnityEngine.SerializeField]
		public global::Sekai.UI.CustomImage filterOnImage;

		[global::UnityEngine.SerializeField]
		public global::Sekai.UI.CustomImage filterOffImage;
	}
}
