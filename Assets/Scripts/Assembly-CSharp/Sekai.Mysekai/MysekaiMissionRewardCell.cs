using CP;
using Sekai.UI;
using Sekai.Utility;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class MysekaiMissionRewardCell : global::Sekai.UI.ListViewItem
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _rewardNameText;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform _imageRoot;

		public void Setup(MysekaiMissionRewardDetailData data)
		{
			global::CP.GameObjectUtility.DestroyInTransform(_imageRoot.transform);
			global::Sekai.UIPartsThumbnail uIPartsThumbnail;
			if (data.RewardType != MysekaiMissionRewardDetailData.Type.PlayerStatus)
			{
				if (data.RewardType != MysekaiMissionRewardDetailData.Type.ResourceBox)
				{
					if (data.RewardType != MysekaiMissionRewardDetailData.Type.UserResource)
					{
						uIPartsThumbnail = null;
					}
					else
					{
						uIPartsThumbnail = global::Sekai.Utility.ResourceBoxUtility.CreateThumbnail(transform: _imageRoot.transform, resource: data.UserResource);
						_rewardNameText.SetText(global::Sekai.Utility.ResourceBoxUtility.GetResourceName(data.UserResource));
					}
				}
				else
				{
					uIPartsThumbnail = global::Sekai.Utility.ResourceBoxUtility.CreateThumbnail(transform: _imageRoot, box: data.ResourceBox, thumbnailSize: global::Sekai.UIPartsThumbnail.Size.S);
					_rewardNameText.SetText(data.ResourceBox.name);
				}
			}
			else
			{
				uIPartsThumbnail = MysekaiResourceUtility.CreatePlayerStatusThumbnail(parent: _imageRoot.transform, reward: data.PlayerStatus);
				global::Sekai.MysekaiNormalMissionRewardType normalMissionRewardType = data.PlayerStatus.NormalMissionRewardType;
				_rewardNameText.SetText(MysekaiResourceUtility.GetPlayerStatusWord(normalMissionRewardType));
			}
			if (uIPartsThumbnail != null)
			{
				uIPartsThumbnail.Stretch();
			}
		}
	}
}
