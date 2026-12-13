using CP;
using Sekai.ApiData;

namespace Sekai.Mysekai
{
	public class FixtureSelectorEventData : MysekaiEventDataBase
	{
		public class CustomHonorFixtureEventData
		{
			public int Level { get; private set; }

			public int WordID { get; private set; }

			public bool IsReverse { get; private set; }

			public global::Sekai.HonorViewType HonorViewType { get; private set; }

			public bool IsBondsHonor { get; private set; }

			public int MissionProgress { get; private set; }

			public int HonorBackgroundId { get; private set; }

			public int HonorWordId { get; private set; }

			public CustomHonorFixtureEventData(int level, int wordID, bool isBondsHonor, bool isReverse, global::Sekai.HonorViewType honorViewType, int missionProgress, int honorBackgroundId = 0, int honorWordId = 0)
			{
				Level = level;
				WordID = wordID;
				HonorViewType = honorViewType;
				MissionProgress = missionProgress;
				HonorBackgroundId = honorBackgroundId;
				IsBondsHonor = isBondsHonor;
				IsReverse = isReverse;
				HonorWordId = honorWordId;
			}
		}

		public readonly global::Sekai.ApiData.MasterMysekaiFixtureMainGenre MysekaiFixtureMainGenre;

		public readonly global::Sekai.ApiData.MasterMysekaiFixtureSubGenre MysekaiFixtureSubGenre;

		public bool IsNeedCustom = true;

		public CustomHonorFixtureEventData CustomHonorEventData;

		public readonly int PhotoSeq;

		public readonly int PhotoFlameID;

		public global::Sekai.ApiData.MasterMysekaiFixture MasterFixture { get; set; }

		public int MysekaiFixtureMainGenreId => MysekaiFixtureMainGenre.id;

		public int MysekaiFixtureSubGenreId => MysekaiFixtureSubGenre.id;

		public int FixtureId => MasterFixture.id;

		public int TextureId { get; private set; }

		public int ResourceId { get; private set; }

		public int CustomFixtureId { get; private set; }

		public int CardID { get; private set; }

		public bool IsTraining { get; private set; }

		public int AttachFixtureAngle { get; private set; }

		public int? musicAssetVariantId { get; private set; }

		public string PhotoImagePath { get; private set; }

		public FixtureSelectorEventData(global::Sekai.ApiData.MasterMysekaiFixtureMainGenre mainGenre)
			: base(MysekaiEventType.FixtureSelector)
		{
			MysekaiFixtureMainGenre = mainGenre;
		}

		public FixtureSelectorEventData(UIPartsFixtureThumbnail.FixtureThumbnailData data)
			: base(MysekaiEventType.FixtureSelector)
		{
			MasterFixture = data.MasterFixture;
			TextureId = data.TextureId;
			MysekaiFixtureMainGenre = data.MysekaiFixtureMainGenre;
			MysekaiFixtureSubGenre = data.MysekaiFixtureSubGenre;
			if (MasterFixture.FixtureType == global::Sekai.MysekaiFixtureType.canvas)
			{
				if (((int?)data.cardId).HasValue)
				{
					CardID = data.cardId.Value;
				}
				if (((bool?)data.isSpecialTraining).HasValue)
				{
					IsTraining = data.isSpecialTraining.Value;
				}
			}
		}

		public FixtureSelectorEventData(int fixtureId, int textureId)
			: base(MysekaiEventType.FixtureSelector)
		{
			MasterFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixture(fixtureId);
			TextureId = textureId;
			MysekaiFixtureMainGenre = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiFixtureMainGenre(MasterFixture.mysekaiFixtureMainGenreId);
			MysekaiFixtureSubGenre = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiFixtureSubGenre(MasterFixture.mysekaiFixtureSubGenreId);
		}

		public FixtureSelectorEventData(int fixtureId, int textureId, int resourceId, int customFixtureId, int level, int attachFixtureAngle, bool isBondsHonor = false, int wordID = 0, int? musicAssetVariantId = null, string photoImagePath = "", int photoSeq = 0, int photoFlameID = 0, bool isHonorReverse = false, global::Sekai.HonorViewType honorViewType = global::Sekai.HonorViewType.none, int missionProgress = 0, int honorBackgroundId = 0, int honorWordId = 0)
			: base(MysekaiEventType.FixtureSelector)
		{
			MasterFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixture(fixtureId);
			TextureId = textureId;
			ResourceId = resourceId;
			CustomFixtureId = customFixtureId;
			MysekaiFixtureMainGenre = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiFixtureMainGenre(MasterFixture.mysekaiFixtureMainGenreId);
			MysekaiFixtureSubGenre = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiFixtureSubGenre(MasterFixture.mysekaiFixtureSubGenreId);
			CustomHonorEventData = new CustomHonorFixtureEventData(level, wordID, isBondsHonor, isHonorReverse, honorViewType, missionProgress, honorBackgroundId, honorWordId);
			PhotoImagePath = photoImagePath;
			this.musicAssetVariantId = musicAssetVariantId;
			PhotoSeq = photoSeq;
			PhotoFlameID = photoFlameID;
			AttachFixtureAngle = attachFixtureAngle;
		}

		public bool IsCustomFixtureAndNeedCustom()
		{
			if (MasterFixture.FixtureType == global::Sekai.MysekaiFixtureType.custom)
			{
				return IsNeedCustom;
			}
			return false;
		}

		public bool IsCanvas()
		{
			return MasterFixture.FixtureType == global::Sekai.MysekaiFixtureType.canvas;
		}
	}
}
