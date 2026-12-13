using System;
using Sekai.ApiData;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class BulkHarvestTargetSettingCheckBox : global::UnityEngine.MonoBehaviour
	{
		private const string ALL_LABEL_TEXT_KEY = "WORD_ALL";

		private const string SELECT_ALL_LABEL_TEXT_KEY = "WORD_SELECT_ALL";

		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsCheckBox _checkBox;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _text;

		public bool Check
		{
			get
			{
				return _checkBox.Check;
			}
			set
			{
				_checkBox.Check = value;
			}
		}

		public bool CheckDefaultValue
		{
			get
			{
				return _checkBox.Check;
			}
			set
			{
				_checkBox.CheckDefaultValue = value;
			}
		}

		public global::System.Action<bool> OnCheckValueChanged
		{
			get
			{
				return _checkBox.OnCheckValueChanged;
			}
			set
			{
				_checkBox.OnCheckValueChanged = value;
			}
		}

		public global::Sekai.ApiData.MasterMysekaiSiteBulkHarvestTarget MysekaiSiteBulkHarvestTarget { get; private set; }

		public void Setup(global::Sekai.ApiData.MasterMysekaiSiteBulkHarvestTarget target)
		{
			MysekaiSiteBulkHarvestTarget = target;
			_text.text = ((target == null) ? string.Empty : target.name);
		}

		public void SetupAsAll()
		{
			MysekaiSiteBulkHarvestTarget = null;
			_text.text = global::Sekai.WordingManager.Get("WORD_ALL");
		}

		public void SetupAsSelectAll()
		{
			MysekaiSiteBulkHarvestTarget = null;
			_text.text = global::Sekai.WordingManager.Get("WORD_SELECT_ALL");
		}

		public void SetVisible(bool isVisible)
		{
			gameObject.SetActive(isVisible);
		}
	}
}
