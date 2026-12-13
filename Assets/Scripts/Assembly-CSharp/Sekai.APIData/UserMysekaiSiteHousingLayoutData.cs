using System.Collections.Generic;
using CP;
using CP.Extensions;
using MessagePack;
using Sekai.Mysekai;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserMysekaiSiteHousingLayoutData : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		[global::MessagePack.KeyAttribute("mysekaiLayoutType")]
		public string mysekaiLayoutType;

		[global::MessagePack.KeyAttribute("mysekaiFixtures")]
		public global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiFixtureLayout> mysekaiFixtures;

		[global::MessagePack.KeyAttribute("mysekaiCustomFixturePhotos")]
		public global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiCustomFixturePhotoLayout> mysekaiCustomFixturePhotos;

		[global::MessagePack.KeyAttribute("mysekaiCanvases")]
		public global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiCanvasLayout> mysekaiCanvases;

		[global::MessagePack.KeyAttribute("mysekaiCustomFixtureCollections")]
		public global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiCustomFixtureCollectionLayout> mysekaiCustomFixtureCollections;

		[global::MessagePack.KeyAttribute("mysekaiCustomFixturePenlights")]
		public global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiCustomFixturePenlightLayout> mysekaiCustomFixturePenlights;

		[global::MessagePack.KeyAttribute("mysekaiCustomFixtureHonors")]
		public global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiCustomFixtureHonorLayout> mysekaiCustomFixtureHonors;

		[global::MessagePack.KeyAttribute("mysekaiCustomFixtureBondsHonors")]
		public global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiCustomFixtureBondsHonorLayout> mysekaiCustomFixtureBondsHonors;

		[global::MessagePack.KeyAttribute("mysekaiCustomFixtureRecordJackets")]
		public global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiCustomFixtureRecordJacketLayout> mysekaiCustomFixtureRecordJackets;

		[global::MessagePack.KeyAttribute("mysekaiGrowingPlants")]
		public global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiGrowingPlantLayout> mysekaiGrowingPlants;

		[global::MessagePack.IgnoreMemberAttribute]
		public global::Sekai.Mysekai.MysekaiLayoutType LayoutType { get; set; }

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
			LayoutType = mysekaiLayoutType.TryGetEnum(ignoreCase: true, global::Sekai.Mysekai.MysekaiLayoutType.none);
		}

		public static UserMysekaiSiteHousingLayoutData CreateLayoutData(global::Sekai.Mysekai.GridData gridData)
		{
			UserMysekaiSiteHousingLayoutData userMysekaiSiteHousingLayoutData = new UserMysekaiSiteHousingLayoutData();
			userMysekaiSiteHousingLayoutData.mysekaiLayoutType = gridData.LayoutType.ToString().ToLower();
			userMysekaiSiteHousingLayoutData.mysekaiFixtures = new global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiFixtureLayout>();
			userMysekaiSiteHousingLayoutData.mysekaiCustomFixturePhotos = new global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiCustomFixturePhotoLayout>();
			userMysekaiSiteHousingLayoutData.mysekaiCanvases = new global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiCanvasLayout>();
			userMysekaiSiteHousingLayoutData.mysekaiCustomFixtureCollections = new global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiCustomFixtureCollectionLayout>();
			userMysekaiSiteHousingLayoutData.mysekaiCustomFixturePenlights = new global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiCustomFixturePenlightLayout>();
			userMysekaiSiteHousingLayoutData.mysekaiCustomFixtureHonors = new global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiCustomFixtureHonorLayout>();
			userMysekaiSiteHousingLayoutData.mysekaiCustomFixtureBondsHonors = new global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiCustomFixtureBondsHonorLayout>();
			userMysekaiSiteHousingLayoutData.mysekaiGrowingPlants = new global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiGrowingPlantLayout>();
			userMysekaiSiteHousingLayoutData.mysekaiCustomFixtureRecordJackets = new global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiCustomFixtureRecordJacketLayout>();
			foreach (global::Sekai.Mysekai.MysekaiUniqueID fixtureUID in gridData.FixtureUIDList)
			{
				global::Sekai.Mysekai.FixtureController fixture = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetFixture(fixtureUID);
				if (fixture == null)
				{
					continue;
				}
				if (global::Sekai.Mysekai.MysekaiFixtureUtility.IsYoungPlant(fixture.FixtureId))
				{
					userMysekaiSiteHousingLayoutData.mysekaiGrowingPlants.Add(new UserMysekaiGrowingPlantLayout(fixture));
				}
				else if (global::Sekai.Mysekai.MysekaiFixtureUtility.IsCustomFixturePenlight(fixture.CustomData.CustomFixtureId))
				{
					userMysekaiSiteHousingLayoutData.mysekaiCustomFixturePenlights.Add(new UserMysekaiCustomFixturePenlightLayout(fixture));
				}
				else if (global::Sekai.Mysekai.MysekaiFixtureUtility.IsCustomFixtureHonor(fixture.CustomData.CustomFixtureId))
				{
					userMysekaiSiteHousingLayoutData.mysekaiCustomFixtureHonors.Add(new UserMysekaiCustomFixtureHonorLayout(fixture));
				}
				else if (global::Sekai.Mysekai.MysekaiFixtureUtility.IsCustomFixtureBondsHonor(fixture.CustomData.CustomFixtureId))
				{
					userMysekaiSiteHousingLayoutData.mysekaiCustomFixtureBondsHonors.Add(new UserMysekaiCustomFixtureBondsHonorLayout(fixture));
				}
				else if (global::Sekai.Mysekai.MysekaiFixtureUtility.IsCustomFixtureCollection(fixture.CustomData.CustomFixtureId))
				{
					userMysekaiSiteHousingLayoutData.mysekaiCustomFixtureCollections.Add(new UserMysekaiCustomFixtureCollectionLayout(fixture));
				}
				else if (global::Sekai.Mysekai.MysekaiFixtureUtility.IsCanvasFixture(fixture.FixtureId))
				{
					userMysekaiSiteHousingLayoutData.mysekaiCanvases.Add(new UserMysekaiCanvasLayout(fixture));
				}
				else if (global::Sekai.Mysekai.MysekaiFixtureUtility.IsCustomFixtureRecordJacket(fixture.CustomData.CustomFixtureId))
				{
					UserMysekaiCustomFixtureRecordJacketLayout userMysekaiCustomFixtureRecordJacketLayout = UserMysekaiCustomFixtureRecordJacketLayout.CreateUserMysekaiRecordJacketLayout(fixture);
					if (userMysekaiCustomFixtureRecordJacketLayout != null)
					{
						userMysekaiSiteHousingLayoutData.mysekaiCustomFixtureRecordJackets.Add(userMysekaiCustomFixtureRecordJacketLayout);
					}
				}
				else if (global::Sekai.Mysekai.MysekaiFixtureUtility.IsCustomFixturePhoto(fixture.CustomData.CustomFixtureId))
				{
					userMysekaiSiteHousingLayoutData.mysekaiCustomFixturePhotos.Add(new UserMysekaiCustomFixturePhotoLayout(fixture));
				}
				else
				{
					userMysekaiSiteHousingLayoutData.mysekaiFixtures.Add(new UserMysekaiFixtureLayout(fixture));
				}
			}
			return userMysekaiSiteHousingLayoutData;
		}

		public void RemoveFixture(string mysekaiUniqueId)
		{
			foreach (UserMysekaiFixtureLayout mysekaiFixture in mysekaiFixtures)
			{
				if (!(mysekaiFixture.mysekaiUniqueId == mysekaiUniqueId))
				{
					continue;
				}
				bool flag = mysekaiFixtures.Remove(mysekaiFixture);
				return;
			}
			foreach (UserMysekaiCustomFixturePhotoLayout mysekaiCustomFixturePhoto in mysekaiCustomFixturePhotos)
			{
				if (!(mysekaiCustomFixturePhoto.mysekaiUniqueId == mysekaiUniqueId))
				{
					continue;
				}
				bool flag2 = mysekaiCustomFixturePhotos.Remove(mysekaiCustomFixturePhoto);
				return;
			}
			foreach (UserMysekaiCanvasLayout mysekaiCanvase in mysekaiCanvases)
			{
				if (!(mysekaiCanvase.mysekaiUniqueId == mysekaiUniqueId))
				{
					continue;
				}
				bool flag3 = mysekaiCanvases.Remove(mysekaiCanvase);
				return;
			}
			foreach (UserMysekaiCustomFixtureCollectionLayout mysekaiCustomFixtureCollection in mysekaiCustomFixtureCollections)
			{
				if (!(mysekaiCustomFixtureCollection.mysekaiUniqueId == mysekaiUniqueId))
				{
					continue;
				}
				bool flag4 = mysekaiCustomFixtureCollections.Remove(mysekaiCustomFixtureCollection);
				return;
			}
			foreach (UserMysekaiCustomFixturePenlightLayout mysekaiCustomFixturePenlight in mysekaiCustomFixturePenlights)
			{
				if (!(mysekaiCustomFixturePenlight.mysekaiUniqueId == mysekaiUniqueId))
				{
					continue;
				}
				bool flag5 = mysekaiCustomFixturePenlights.Remove(mysekaiCustomFixturePenlight);
				return;
			}
			foreach (UserMysekaiCustomFixtureHonorLayout mysekaiCustomFixtureHonor in mysekaiCustomFixtureHonors)
			{
				if (!(mysekaiCustomFixtureHonor.mysekaiUniqueId == mysekaiUniqueId))
				{
					continue;
				}
				bool flag6 = mysekaiCustomFixtureHonors.Remove(mysekaiCustomFixtureHonor);
				return;
			}
			foreach (UserMysekaiCustomFixtureBondsHonorLayout mysekaiCustomFixtureBondsHonor in mysekaiCustomFixtureBondsHonors)
			{
				if (!(mysekaiCustomFixtureBondsHonor.mysekaiUniqueId == mysekaiUniqueId))
				{
					continue;
				}
				bool flag7 = mysekaiCustomFixtureBondsHonors.Remove(mysekaiCustomFixtureBondsHonor);
				return;
			}
			foreach (UserMysekaiGrowingPlantLayout mysekaiGrowingPlant in mysekaiGrowingPlants)
			{
				if (!(mysekaiGrowingPlant.mysekaiUniqueId == mysekaiUniqueId))
				{
					continue;
				}
				bool flag8 = mysekaiGrowingPlants.Remove(mysekaiGrowingPlant);
				return;
			}
			foreach (UserMysekaiCustomFixtureRecordJacketLayout mysekaiCustomFixtureRecordJacket in mysekaiCustomFixtureRecordJackets)
			{
				if (!(mysekaiCustomFixtureRecordJacket.mysekaiUniqueId == mysekaiUniqueId))
				{
					continue;
				}
				bool flag9 = mysekaiCustomFixtureRecordJackets.Remove(mysekaiCustomFixtureRecordJacket);
				break;
			}
		}

		public int GetFixtureLayoutCount()
		{
			int num = mysekaiFixtures.Count((UserMysekaiFixtureLayout fixture) => !global::Sekai.Mysekai.MysekaiFixtureUtility.IsJoint(fixture.mysekaiFixtureId));
			global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiCustomFixturePhotoLayout> list = mysekaiCustomFixturePhotos;
			global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiCanvasLayout> list2 = mysekaiCanvases;
			global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiCustomFixtureCollectionLayout> list3 = mysekaiCustomFixtureCollections;
			global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiCustomFixturePenlightLayout> list4 = mysekaiCustomFixturePenlights;
			global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiCustomFixtureHonorLayout> list5 = mysekaiCustomFixtureHonors;
			global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiCustomFixtureBondsHonorLayout> list6 = mysekaiCustomFixtureBondsHonors;
			global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiGrowingPlantLayout> list7 = mysekaiGrowingPlants;
			global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiCustomFixtureRecordJacketLayout> list8 = mysekaiCustomFixtureRecordJackets;
			return list.Count + num + list2.Count + list3.Count + list4.Count + list5.Count + list6.Count + list7.Count + list8.Count;
		}

		public int GetFixtureJointLayoutCount()
		{
			return mysekaiFixtures.Count((UserMysekaiFixtureLayout fixture) => global::Sekai.Mysekai.MysekaiFixtureUtility.IsJoint(fixture.mysekaiFixtureId));
		}

		public UserMysekaiSiteHousingLayoutData Clone()
		{
			return global::MessagePack.MessagePackSerializer.Deserialize<UserMysekaiSiteHousingLayoutData>(global::MessagePack.MessagePackSerializer.Serialize(this));
		}

		public void RenewMysekaiUniqueId()
		{
			foreach (UserMysekaiFixtureLayout mysekaiFixture in mysekaiFixtures)
			{
				mysekaiFixture.mysekaiUniqueId = new global::Sekai.Mysekai.MysekaiUniqueID().ToString();
			}
			foreach (UserMysekaiCustomFixturePhotoLayout mysekaiCustomFixturePhoto in mysekaiCustomFixturePhotos)
			{
				mysekaiCustomFixturePhoto.mysekaiUniqueId = new global::Sekai.Mysekai.MysekaiUniqueID().ToString();
			}
			foreach (UserMysekaiCanvasLayout mysekaiCanvase in mysekaiCanvases)
			{
				mysekaiCanvase.mysekaiUniqueId = new global::Sekai.Mysekai.MysekaiUniqueID().ToString();
			}
			foreach (UserMysekaiCustomFixtureCollectionLayout mysekaiCustomFixtureCollection in mysekaiCustomFixtureCollections)
			{
				mysekaiCustomFixtureCollection.mysekaiUniqueId = new global::Sekai.Mysekai.MysekaiUniqueID().ToString();
			}
			foreach (UserMysekaiCustomFixturePenlightLayout mysekaiCustomFixturePenlight in mysekaiCustomFixturePenlights)
			{
				mysekaiCustomFixturePenlight.mysekaiUniqueId = new global::Sekai.Mysekai.MysekaiUniqueID().ToString();
			}
			foreach (UserMysekaiCustomFixtureHonorLayout mysekaiCustomFixtureHonor in mysekaiCustomFixtureHonors)
			{
				mysekaiCustomFixtureHonor.mysekaiUniqueId = new global::Sekai.Mysekai.MysekaiUniqueID().ToString();
			}
			foreach (UserMysekaiCustomFixtureBondsHonorLayout mysekaiCustomFixtureBondsHonor in mysekaiCustomFixtureBondsHonors)
			{
				mysekaiCustomFixtureBondsHonor.mysekaiUniqueId = new global::Sekai.Mysekai.MysekaiUniqueID().ToString();
			}
			foreach (UserMysekaiCustomFixtureRecordJacketLayout mysekaiCustomFixtureRecordJacket in mysekaiCustomFixtureRecordJackets)
			{
				mysekaiCustomFixtureRecordJacket.mysekaiUniqueId = new global::Sekai.Mysekai.MysekaiUniqueID().ToString();
			}
		}
	}
}
