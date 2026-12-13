using System;

namespace Sekai.Mysekai
{
	public sealed class MysekaiGateInvitationDetailInfoViewDataModel : IMysekaiGateDetailInfoViewDataModel
	{
		public MysekaiItemModel MysekaiItemModel { get; }

		public global::System.Action OnDecide { get; }

		public string ThumbnailAssetBundleName { get; }

		public string ThumbnailFileName { get; }

		public bool InInvitation { get; }

		public bool IsEmpty { get; }

		public bool IsAbleToDecide { get; }

		public MysekaiGateInvitationDetailInfoViewDataModel(MysekaiItemModel mysekaiItemModel, string thumbnailAssetBundleName, string thumbnailFileName, bool inInvitation, global::System.Action onDecide)
		{
			MysekaiItemModel = mysekaiItemModel;
			ThumbnailAssetBundleName = thumbnailAssetBundleName;
			ThumbnailFileName = thumbnailFileName;
			OnDecide = onDecide;
			InInvitation = inInvitation;
			IsEmpty = mysekaiItemModel == null;
			IsAbleToDecide = mysekaiItemModel != null && !InInvitation;
		}

		public void InvokeOnDecide()
		{
			OnDecide?.Invoke();
		}
	}
}
