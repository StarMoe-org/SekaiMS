using CP.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class MissionCellView : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private UIPartsGauge progresGauge;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh progressText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh missionText;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject completeLabelObj;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage cellBaceImage;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform rewardThumbnailRoot;

		public global::UnityEngine.RectTransform RewardThumbnailRoot => rewardThumbnailRoot;

		public void SetProgress(int current, int max)
		{
			progresGauge.Setup((current >= 0) ? ((current <= max) ? current : max) : 0, max);
			if (progressText != null)
			{
				progressText.text = ((current >= 0) ? ((current <= max) ? current : max) : 0) + "/" + (int)max;
			}
		}

		public void SetMissionContent(string contentText)
		{
			missionText.text = contentText.ChangeNonBreakingSpace();
		}

		public void SetCompleteLabel(bool isComplete)
		{
			completeLabelObj.SetActive(isComplete);
			global::Sekai.UI.CustomImage customImage = cellBaceImage;
			float a;
			float b2;
			float g2;
			float r2;
			if (isComplete)
			{
				global::UnityEngine.Color color = ColorUtility.Create("#ffffee");
				float r = color.r;
				float g = color.g;
				float b = color.b;
				a = color.a;
				b2 = b;
				g2 = g;
				r2 = r;
			}
			else
			{
				r2 = 1f;
				g2 = 1f;
				b2 = 1f;
				a = 1f;
			}
			customImage.color = new global::UnityEngine.Color
			{
				r = r2,
				g = g2,
				b = b2,
				a = a
			};
		}
	}
}
