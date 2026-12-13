using CP;
using Sekai.ApiData;

namespace Sekai.Mysekai
{
	public sealed class MysekaiGateMaterialGroupModel
	{
		private global::Sekai.ApiData.MasterMysekaiGateMaterialGroup MasterMysekaiGateMaterialGroup { get; }

		private MysekaiMaterialModel MysekaiMaterialModel { get; }

		public global::Sekai.UserResource UserResource => MysekaiMaterialModel.UserResource;

		public int ResourceQuantity => MasterMysekaiGateMaterialGroup.quantity;

		public bool IsMeetRequiredCount { get; }

		public MysekaiGateMaterialGroupModel(int id)
		{
			MasterMysekaiGateMaterialGroup = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiGateMaterialGroup(id);
			MysekaiMaterialModel = new MysekaiMaterialModel(MasterMysekaiGateMaterialGroup.mysekaiMaterialId);
			global::Sekai.UserResource userResource = MysekaiMaterialModel.UserResource;
			global::Sekai.ApiData.MasterMysekaiGateMaterialGroup masterMysekaiGateMaterialGroup = MasterMysekaiGateMaterialGroup;
			IsMeetRequiredCount = userResource.quantity >= masterMysekaiGateMaterialGroup.quantity;
		}
	}
}
