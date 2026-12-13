using System.Collections.Generic;
using CP;
using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterMysekaiMaterial : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("seq")]
		public int seq;

		[global::MessagePack.KeyAttribute("mysekaiMaterialType")]
		public string mysekaiMaterialType;

		[global::MessagePack.KeyAttribute("name")]
		public string name;

		[global::MessagePack.KeyAttribute("pronunciation")]
		public string pronunciation;

		[global::MessagePack.KeyAttribute("description")]
		public string description;

		[global::MessagePack.KeyAttribute("mysekaiMaterialRarityType")]
		public string mysekaiMaterialRarityType;

		[global::MessagePack.KeyAttribute("iconAssetbundleName")]
		public string iconAssetbundleName;

		[global::MessagePack.KeyAttribute("modelAssetbundleName")]
		public string modelAssetbundleName;

		[global::MessagePack.KeyAttribute("mysekaiPhenomenaGroupId")]
		public int mysekaiPhenomenaGroupId;

		[global::MessagePack.KeyAttribute("mysekaiSiteIds")]
		public global::System.Collections.Generic.List<int> mysekaiSiteIds;

		[global::MessagePack.IgnoreMemberAttribute]
		public global::Sekai.MysekaiMaterialType MysekaiMaterialType { get; private set; }

		[global::MessagePack.IgnoreMemberAttribute]
		public global::Sekai.MysekaiMaterialRarityType MysekaiMaterialRarityType { get; private set; }

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
			MysekaiMaterialType = global::CP.TextUtility.StringToEnum(mysekaiMaterialType, global::Sekai.MysekaiMaterialType.wood);
			MysekaiMaterialRarityType = global::CP.TextUtility.StringToEnum(mysekaiMaterialRarityType, global::Sekai.MysekaiMaterialRarityType.rarity_1);
		}
	}
}
