using CP;
using Sekai.ApiData;

namespace Sekai.Mysekai
{
	public sealed class MysekaiMaterialModel
	{
		private global::Sekai.ApiData.MasterMysekaiMaterial MasterMysekaiMaterial { get; }

		public global::Sekai.UserResource UserResource { get; }

		public MysekaiMaterialModel(int resoruceId)
		{
			MasterMysekaiMaterial = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiMaterial(resoruceId);
			UserResource = new global::Sekai.UserResource(quantity: MysekaiUserDataUtility.GetMaterialCount(resoruceId), master: MasterMysekaiMaterial);
		}
	}
}
