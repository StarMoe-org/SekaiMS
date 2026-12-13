using CP.Extensions;
using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterMysekaiBlueprint
	{
		[global::MessagePack.IgnoreMemberAttribute]
		private global::Sekai.MysekaiCraftType? _mysekaiCraftTypeEnum;

		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("mysekaiCraftType")]
		public string mysekaiCraftType;

		[global::MessagePack.KeyAttribute("craftTargetId")]
		public int craftTargetId;

		[global::MessagePack.KeyAttribute("isEnableSketch")]
		public bool isEnableSketch;

		[global::MessagePack.KeyAttribute("isObtainedByConvert")]
		public bool isObtainedByConvert;

		[global::MessagePack.KeyAttribute("craftCountLimit")]
		public int craftCountLimit;

		[global::MessagePack.KeyAttribute("isAvailableWithoutPossession")]
		public bool isAvailableWithoutPossession;

		[global::MessagePack.IgnoreMemberAttribute]
		public global::Sekai.MysekaiCraftType MysekaiCraftType
		{
			get
			{
				if (!((global::Sekai.MysekaiCraftType?)_mysekaiCraftTypeEnum).HasValue)
				{
					global::Sekai.MysekaiCraftType value = this.mysekaiCraftType.TryGetEnum<global::Sekai.MysekaiCraftType>();
					global::Sekai.MysekaiCraftType? mysekaiCraftType = null;
					_mysekaiCraftTypeEnum = value;
				}
				return _mysekaiCraftTypeEnum.Value;
			}
		}

		public bool IsFixtureType()
		{
			return MysekaiCraftType == global::Sekai.MysekaiCraftType.mysekai_fixture;
		}
	}
}
