using CP;
using CP.Extensions;
using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MysekaiFixtureSurfaceAppearanceData : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		[global::MessagePack.KeyAttribute("mysekaiFixtureSurfaceAppearanceType")]
		public string mysekaiFixtureSurfaceAppearanceType;

		[global::MessagePack.KeyAttribute("mysekaiFixtureId")]
		public int mysekaiFixtureId;

		[global::MessagePack.KeyAttribute("textureId")]
		public int textureId;

		[global::MessagePack.IgnoreMemberAttribute]
		public global::Sekai.MysekaiFixtureSurfaceAppearanceType SurfaceAppearanceType { get; private set; }

		[global::MessagePack.IgnoreMemberAttribute]
		public int PutCost { get; private set; }

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
			SurfaceAppearanceType = mysekaiFixtureSurfaceAppearanceType.TryGetEnum(ignoreCase: true, global::Sekai.MysekaiFixtureSurfaceAppearanceType.floor_appearance);
		}

		public void ConvertToEnum()
		{
			SurfaceAppearanceType = mysekaiFixtureSurfaceAppearanceType.TryGetEnum(ignoreCase: true, global::Sekai.MysekaiFixtureSurfaceAppearanceType.floor_appearance);
		}

		public void CalculatePutCost()
		{
			MasterMysekaiFixture masterFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixture(mysekaiFixtureId);
			if (masterFixture != null)
			{
				PutCost = masterFixture.firstPutCost;
			}
		}

		public MysekaiFixtureSurfaceAppearanceData Clone()
		{
			return global::MessagePack.MessagePackSerializer.Deserialize<MysekaiFixtureSurfaceAppearanceData>(global::MessagePack.MessagePackSerializer.Serialize(this));
		}
	}
}
