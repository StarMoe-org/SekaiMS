using System;
using Sekai.ApiData;
using Sekai.Constants;

namespace Sekai.Mysekai
{
	public sealed class MysekaiCustomFixtureEditorBootData : global::Sekai.ScreenLayer.BootArgBase
	{
		public readonly global::Sekai.MysekaiSettableLayoutType SettableLayoutType;

		public readonly global::Sekai.Constants.ResourceType AttachedResourceType;

		public readonly global::Sekai.UserResource AttachedResource;

		public readonly MysekaiMusicRecordModel AttachedRecordModel;

		public readonly global::Sekai.HonorUtility.ViewData AttachedHonorData;

		public readonly global::Sekai.BondsUtility.BondsHonorStruct AttachedBondsHonorData;

		public readonly global::Sekai.ApiData.UserMysekaiPhoto AttachedPhotoData;

		public global::System.Action<global::Sekai.Mysekai.FixtureSelectorEventData> OnSelectFixture { get; private set; }

		public global::System.Action OnClose { get; private set; }

		public MysekaiCustomFixtureEditorBootData(CustomFixtureOrnamentData customFixtureOrnamentData, global::System.Action<global::Sekai.Mysekai.FixtureSelectorEventData> onSelectFixture, global::System.Action onClose)
		{
			SettableLayoutType = customFixtureOrnamentData.SettableLayoutType;
			object ornamentData = customFixtureOrnamentData.OrnamentData;
			if (ornamentData != null)
			{
				if (ornamentData is global::Sekai.UserResource)
				{
					global::Sekai.UserResource userResource = ornamentData as global::Sekai.UserResource;
					global::Sekai.Constants.ResourceType resourceType = userResource.ResourceType;
					AttachedResource = userResource;
					AttachedResourceType = resourceType;
					ornamentData = customFixtureOrnamentData.OrnamentData;
					if (ornamentData != null)
					{
						if (ornamentData is MysekaiMusicRecordModel)
						{
							goto IL_014e;
						}
						if (ornamentData is global::Sekai.ApiData.UserMysekaiPhoto)
						{
							goto IL_0214;
						}
						if (ornamentData is MysekaiCustomFixtureOrnamentHonorData)
						{
							goto IL_0295;
						}
					}
				}
				else
				{
					if (ornamentData is MysekaiMusicRecordModel)
					{
						goto IL_014e;
					}
					if (ornamentData is global::Sekai.ApiData.UserMysekaiPhoto)
					{
						goto IL_0214;
					}
					if (ornamentData is MysekaiCustomFixtureOrnamentHonorData)
					{
						goto IL_0295;
					}
				}
			}
			IL_030a:
			OnSelectFixture = onSelectFixture;
			OnClose = onClose;
			return;
			IL_014e:
			AttachedRecordModel = ornamentData as MysekaiMusicRecordModel;
			AttachedResourceType = global::Sekai.Constants.ResourceType.mysekai_music_record;
			ornamentData = customFixtureOrnamentData.OrnamentData;
			if (ornamentData != null)
			{
				if (ornamentData is global::Sekai.ApiData.UserMysekaiPhoto)
				{
					goto IL_0214;
				}
				if (ornamentData is MysekaiCustomFixtureOrnamentHonorData)
				{
					goto IL_0295;
				}
			}
			goto IL_030a;
			IL_0295:
			MysekaiCustomFixtureOrnamentHonorData mysekaiCustomFixtureOrnamentHonorData = ornamentData as MysekaiCustomFixtureOrnamentHonorData;
			global::Sekai.HonorUtility.ViewData honorData = mysekaiCustomFixtureOrnamentHonorData.HonorData;
			if (honorData != null)
			{
				AttachedHonorData = honorData;
				AttachedResourceType = global::Sekai.Constants.ResourceType.honor;
			}
			else
			{
				AttachedResourceType = global::Sekai.Constants.ResourceType.bonds_honor;
				AttachedBondsHonorData = mysekaiCustomFixtureOrnamentHonorData.BondsHonorData;
			}
			goto IL_030a;
			IL_0214:
			AttachedPhotoData = ornamentData as global::Sekai.ApiData.UserMysekaiPhoto;
			AttachedResourceType = global::Sekai.Constants.ResourceType.mysekai_photo;
			ornamentData = customFixtureOrnamentData.OrnamentData;
			if (ornamentData != null && ornamentData is MysekaiCustomFixtureOrnamentHonorData)
			{
				goto IL_0295;
			}
			goto IL_030a;
		}

		public void Dispose()
		{
			OnSelectFixture = null;
			OnClose = null;
		}
	}
}
