using System;
using Sekai.ApiData;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class DebugFixtureCell : global::Sekai.UI.ListViewItem
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _nameText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UITextureLoader _textureLoader;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _frame;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _button;

		private global::System.Action<string> _onClick;

		private string _fixtureName;

		private const string GATE_THUMBNAIL_PREFIX = "_gate";

		public string FixtureName => _fixtureName;

		public void Setup(string fixtureName, global::System.Action<string> onClick)
		{
			_fixtureName = fixtureName;
			_nameText.text = _fixtureName;
			bool flag = _fixtureName.Contains("_gate");
			string fixtureName2 = _fixtureName;
			string assetBundleName = ((!flag) ? global::Sekai.AssetBundleNames.GetMysekaiFixtureThumbnail(fixtureName2) : global::Sekai.AssetBundleNames.GetMysekaiGateThumbnailName(fixtureName2));
			_textureLoader.Load(assetBundleName, _fixtureName);
			_frame.SetActive(value: false);
			_button.RemoveAllAndAddListener(OnClick);
			_onClick = onClick;
		}

		public void Setup(global::Sekai.ApiData.MasterMysekaiFixture fixture, global::System.Action<string> onClick)
		{
			_fixtureName = fixture.id.ToString();
			_nameText.text = fixture.name;
			bool flag = fixture.assetbundleName.Contains("_gate");
			string assetbundleName = fixture.assetbundleName;
			string assetBundleName = ((!flag) ? global::Sekai.AssetBundleNames.GetMysekaiFixtureThumbnail(assetbundleName) : global::Sekai.AssetBundleNames.GetMysekaiGateThumbnailName(assetbundleName));
			_textureLoader.Load(assetBundleName, fixture.assetbundleName);
			_frame.SetActive(value: false);
			_button.RemoveAllAndAddListener(OnClick);
			_onClick = onClick;
		}

		public void SetSelected(bool isSelected)
		{
			_frame.SetActive(isSelected);
		}

		private void OnClick()
		{
			_onClick?.Invoke(_fixtureName);
			global::UnityEngine.GameObject frame = _frame;
			frame.SetActive(!frame.activeSelf);
		}
	}
}
