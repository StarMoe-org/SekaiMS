using CP;
using Sekai.ApiData;
using Sekai.Utility;

namespace Sekai.Mysekai
{
	public sealed class MysekaiConvertNormalItemModel : MysekaiConvertItemModelBase
	{
		public readonly global::Sekai.MasterResourceBox ObtainResourceBox;

		public MysekaiConvertNormalItemModel(global::Sekai.ApiData.MasterMysekaiConvertItem masterMysekaiConvertItem)
			: base(masterMysekaiConvertItem)
		{
			ObtainResourceBox = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterResourceBox("mysekai_convert_obtain", masterMysekaiConvertItem.externalId);
			Setup(1);
		}

		public override void Setup(int convertCount)
		{
			base.Setup(convertCount);
			_obtainUserResources = global::Sekai.Utility.ResourceBoxUtility.GetResources(ObtainResourceBox, convertCount).ToArray();
			int obtainedItemQuantity;
			if (ObtainResourceBox.HasMultipleDetails)
			{
				ObtainedItemName = ObtainResourceBox.name;
				obtainedItemQuantity = convertCount;
			}
			else
			{
				ObtainedItemName = global::Sekai.Utility.ResourceBoxUtility.GetResourceName(SingleObtainResource);
				obtainedItemQuantity = SingleObtainResource.quantity * convertCount;
			}
			ObtainedItemQuantity = obtainedItemQuantity;
			ObtainedItemDescription = GetObtainedItemDescription();
		}

		protected override string GetObtainedItemDescription()
		{
			if (ObtainResourceBox.HasMultipleDetails)
			{
				return ObtainResourceBox.description;
			}
			return global::Sekai.Utility.ResourceBoxUtility.GetResourceDescription(SingleObtainResource);
		}
	}
}
