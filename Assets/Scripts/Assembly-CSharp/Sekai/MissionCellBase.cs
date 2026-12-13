using System;
using Beebyte.Obfuscator;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class MissionCellBase : global::Sekai.UI.ListViewItem
	{
		[global::UnityEngine.SerializeField]
		protected MissionCellView missionCellView;

		protected global::UnityEngine.RectTransform RewardThumbnailRoot => missionCellView.RewardThumbnailRoot;

		public global::System.Action<global::Sekai.MissionCellBase> OnClick { get; set; }

		protected void SetProgress(int current, int max)
		{
			missionCellView.SetProgress(current, max);
		}

		protected void SetMissionContent(string contentText)
		{
			missionCellView.SetMissionContent(contentText);
		}

		protected void SetCompleteLabel(bool isComplete)
		{
			missionCellView.SetCompleteLabel(isComplete);
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void OnClickCell()
		{
			OnClick?.Invoke(this);
		}
	}
}
