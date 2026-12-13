using System;
using System.Collections.Generic;
using Beebyte.Obfuscator;
using CP;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai
{
	public sealed class MysekaiBulkHarvestRewardDialog : global::Sekai.Common1ButtonDialog
	{
		private const float SETUP_LIST_VIEW_DELAY_TIME = 0.01f;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.ListView _listView;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _shortageTextRoot;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _staminaShortageText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _toolShortageText;

		private global::System.Collections.Generic.List<global::Sekai.UserResource> _resources;

		public void Setup(global::System.Collections.Generic.List<global::Sekai.UserResource> resources, bool isStaminaShortage, bool isToolShortage, global::Sekai.DialogBase.OpenSE se)
		{
			_resources = resources;
			openSE = se;
			global::UnityEngine.GameObject shortageTextRoot = _shortageTextRoot;
			if (shortageTextRoot is null)
			{
				throw new global::System.NullReferenceException();
			}
			shortageTextRoot.SetActive(isStaminaShortage || isToolShortage);
			_staminaShortageText.gameObject.SetActive(isStaminaShortage);
			_toolShortageText.gameObject.SetActive(isToolShortage);
			if (!IsChain)
			{
				base.Open();
				SetupListView();
			}
		}

		public override void OpenFromChain()
		{
			base.Open();
			SetupListView();
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public override void Open()
		{
		}

		private void SetupListView()
		{
			global::CP.SystemUtility.DelayCall(this, () =>
			{
				_listView.OnCreateCell = OnCreateCell;
				global::System.Collections.Generic.List<global::Sekai.UserResource> resources = _resources;
				_listView.CreateViewItem(resources.Count);
				_listView.SetContentPosition(global::UnityEngine.Vector2.zero);
			}, 0.01f);
		}

		private void OnCreateCell(global::Sekai.UI.ListViewItem item, int listIndex)
		{
			global::Sekai.UserResource resource = _resources[listIndex];
			((global::Sekai.UIPartsThumbnailRewardListCell)item).Setup(resource);
		}
	}
}
