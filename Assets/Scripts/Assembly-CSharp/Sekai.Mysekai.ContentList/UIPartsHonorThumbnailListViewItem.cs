using System;
using System.Linq;
using CP;
using Sekai.Constants;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai.ContentList
{
	public class UIPartsHonorThumbnailListViewItem : global::Sekai.UI.ListViewItem
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsHonorImage honor;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton honorButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsBondsHonorImage bondsHonor;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton bondsHonorButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.RankLive.UIPartsRankLiveHonorImage _rankHonor;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _rankHonorButton;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject selected;

		public void Setup(global::Sekai.UserResource userResource, global::System.Action<global::Sekai.UserResource> onClick)
		{
			honor.KillIfLoading();
			bondsHonor.KillIfLoading();
			_rankHonor.KillIfLoading();
			honor.gameObject.SetActive(value: false);
			bondsHonor.gameObject.SetActive(value: false);
			_rankHonor.gameObject.SetActive(value: false);
			switch (userResource.ResourceType)
			{
			case global::Sekai.Constants.ResourceType.honor:
				SetupHonor(userResource, onClick);
				break;
			case global::Sekai.Constants.ResourceType.bonds_honor:
				SetupBondsHonor(userResource, onClick);
				break;
			}
		}

		private void SetupHonor(global::Sekai.UserResource userResource, global::System.Action<global::Sekai.UserResource> onClick)
		{
			global::Sekai.MasterHonor masterHonor = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterHonor(userResource.resourceId);
			if (global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterHonorGroup(masterHonor.groupId).honorType == "rank_match")
			{
				
				
				_rankHonor.SetScale(global::Sekai.UIPartsHonorImage.Size.S);
				_rankHonorButton.RemoveAllAndAddListener(() =>
				{
					onClick?.Invoke(userResource);
				});
				return;
			}
			int clearCount = global::Sekai.HonorUtility.TryFindUserHonorMissionProgress(masterHonor, global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetHonorMissionMap().Values.ToArray());
			global::Sekai.UserResource userResource2 = userResource;
			honor.Refresh(masterHonor, userResource2.resourceLevel, clearCount, global::Sekai.HonorSlot.main);
			honor.SetScale(global::Sekai.UIPartsHonorImage.Size.S);
			honorButton.onClick.RemoveAllListeners();
			honorButton.onClick.AddListener(() =>
			{
				onClick?.Invoke(userResource);
			});
		}

		private void SetupBondsHonor(global::Sekai.UserResource userResource, global::System.Action<global::Sekai.UserResource> onClick)
		{
			global::Sekai.MasterBondsHonor masterBondsHonor = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterBondsHonor(userResource.resourceId);
			global::Sekai.MasterBondsHonorWord masterBondsHonorWord = global::Sekai.BondsUtility.FindMasterBondsHonorWords(masterBondsHonor.bondsGroupId)[0];
			global::Sekai.UserResource userResource2 = userResource;
			bondsHonor.Refresh(masterBondsHonor, global::Sekai.HonorViewType.none, masterBondsHonorWord.id, userResource2.resourceLevel, global::Sekai.HonorSlot.main);
			bondsHonor.SetScale(global::Sekai.UIPartsHonorImage.Size.S);
			bondsHonorButton.onClick.RemoveAllListeners();
			bondsHonorButton.onClick.AddListener(() =>
			{
				onClick?.Invoke(userResource);
			});
		}

		public void SetSelected(bool isSelected)
		{
			selected.SetActive(isSelected);
		}
	}
}
