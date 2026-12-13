using CP;
using Sekai;
using Sekai.ApiData;

public static class MysekaiCanvasUtility
{
	public static readonly int CanvasMaterialId = -1;

	public static readonly string CanvasMaterialAssetbundleName = "item_chr_blank";

	public static bool IsEnoughMaterial(int characterId)
	{
		global::Sekai.ApiData.MasterMysekaiMaterialGameCharacterRelation characterRelation = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiMaterialGameCharacterRelation().FirstOrDefault((global::Sekai.ApiData.MasterMysekaiMaterialGameCharacterRelation x) => x.gameCharacterId == characterId);
		if (characterRelation != null)
		{
			global::Sekai.ApiData.UserMysekaiMaterial userMysekaiMaterial = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiMaterials.FirstOrDefault((global::Sekai.ApiData.UserMysekaiMaterial material) =>
			{
				global::Sekai.ApiData.MasterMysekaiMaterialGameCharacterRelation masterMysekaiMaterialGameCharacterRelation = characterRelation;
				return material.mysekaiMaterialId == masterMysekaiMaterialGameCharacterRelation.mysekaiMaterialId;
			});
			if (userMysekaiMaterial == null)
			{
				return false;
			}
			return userMysekaiMaterial.quantity > 0;
		}
		global::CP.LogUtility.LogError("characterRelation is null  characterId: " + characterId);
		return false;
	}
}
