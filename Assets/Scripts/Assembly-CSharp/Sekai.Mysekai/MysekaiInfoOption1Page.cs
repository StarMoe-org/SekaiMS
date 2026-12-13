using System;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;
using UnityEngine.Serialization;

namespace Sekai.Mysekai
{
	public sealed class MysekaiInfoOption1Page : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("_blockListButton")]
		private global::Sekai.UI.CustomButton _voiceDLButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _voiceDLText;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _bulkHarvestTargetSettingRoot;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _bulkHarvestTargetSettingButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomIndexToggleGroup _mysekaiVisitSettingToggleGroup;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomIndexToggleGroup _mysekaiImageQualityToggleGroup;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomIndexToggleGroup _mysekaiFPSSettingToggleGroup;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomIndexToggleGroup _mysekaiConvertFixtureNotificationSettingToggleGroup;

		public void Setup(global::System.Action onClickVoiceDL, global::System.Action<int> onMysekaiVisitSettingToggleGroupOnSelectedIndexChanged, int mysekaiRoomAcceptUserType)
		{
			_voiceDLButton.RemoveAllAndAddListener(onClickVoiceDL);
			_mysekaiVisitSettingToggleGroup.SelectedIndex = mysekaiRoomAcceptUserType;
			_mysekaiVisitSettingToggleGroup.SetSelectedIndexWithoutNotify(mysekaiRoomAcceptUserType);
			_mysekaiVisitSettingToggleGroup.OnSelectedIndexChanged = onMysekaiVisitSettingToggleGroupOnSelectedIndexChanged;
		}

		public void SetupBulkHarvestTargetSetting(bool isVisible, global::System.Action onClickBulkHarvestTargetSetting)
		{
			_bulkHarvestTargetSettingRoot.SetActive(isVisible);
			if (isVisible)
			{
				_bulkHarvestTargetSettingButton.RemoveAllAndAddListener(onClickBulkHarvestTargetSetting);
			}
		}

		public void SetupImageQualityToogle(global::System.Action<int> onMysekaiImageQualityToggleGroupOnSelectedIndexChanged, int index)
		{
			_mysekaiImageQualityToggleGroup.SelectedIndex = index;
			_mysekaiImageQualityToggleGroup.SetSelectedIndexWithoutNotify(index);
			_mysekaiImageQualityToggleGroup.OnSelectedIndexChanged = onMysekaiImageQualityToggleGroupOnSelectedIndexChanged;
		}

		public void SetupMysekaiFpsQualityToogle(global::System.Action<int> onMysekaiFpsQualityToggleGroupOnSelectedIndexChanged, int index)
		{
			_mysekaiFPSSettingToggleGroup.SelectedIndex = index;
			_mysekaiFPSSettingToggleGroup.SetSelectedIndexWithoutNotify(index);
			_mysekaiFPSSettingToggleGroup.OnSelectedIndexChanged = onMysekaiFpsQualityToggleGroupOnSelectedIndexChanged;
		}

		public void SetupConvertFixtureNotificationToogle(global::System.Action<int> onConvertFixtureNotificationToggleGroupOnSelectedIndexChanged, int index)
		{
			_mysekaiConvertFixtureNotificationSettingToggleGroup.SelectedIndex = index;
			_mysekaiConvertFixtureNotificationSettingToggleGroup.SetSelectedIndexWithoutNotify(index);
			_mysekaiConvertFixtureNotificationSettingToggleGroup.OnSelectedIndexChanged = onConvertFixtureNotificationToggleGroupOnSelectedIndexChanged;
		}

		/// <summary>
		/// SekaiMS: hides the sections that do nothing here: visits (no multiplayer), the converter's done notice (the
		/// converter is cropped) and the voice bulk download (SekaiMS's own download brought the voices with the rest).
		/// A section sits under its own root, as the bulk harvest one (<see cref="_bulkHarvestTargetSettingRoot"/>) does: climb
		/// from the control to that depth; if that holds a kept setting too, only the control goes.
		/// </summary>
		public void HideUnusedSections()
		{
			int depth = Depth(_bulkHarvestTargetSettingRoot.transform);
			foreach (global::UnityEngine.Component control in new global::UnityEngine.Component[] { _mysekaiVisitSettingToggleGroup, _mysekaiConvertFixtureNotificationSettingToggleGroup, _voiceDLButton })
			{
				global::UnityEngine.Transform section = control.transform;
				while (section != null && Depth(section) > depth)
				{
					section = section.parent;
				}
				bool shared = section == null || section == transform || _bulkHarvestTargetSettingRoot.transform.IsChildOf(section)
					|| _mysekaiImageQualityToggleGroup.transform.IsChildOf(section) || _mysekaiFPSSettingToggleGroup.transform.IsChildOf(section);
				(shared ? control.gameObject : section.gameObject).SetActive(false);
			}
		}

		private int Depth(global::UnityEngine.Transform t)
		{
			int depth = 0;
			for (; t != null && t != transform; t = t.parent)
			{
				depth++;
			}
			return depth;
		}

		public void SetVoiceDLButtonState(bool isDLFinish)
		{
			_voiceDLText.SetText(global::Sekai.WordingManager.Get((!isDLFinish) ? "WORD_BULK_DOWNLOAD" : "WORD_DOWNLOADED"));
			_voiceDLButton.enabled = !isDLFinish;
		}
	}
}
