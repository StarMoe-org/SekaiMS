using System;
using CP;
using Sekai.ApiData;
using Sekai.Mysekai.Site;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class DeliveryInformationObjectView : DeliveryCollisionObjectView
	{
		[global::UnityEngine.SerializeField]
		private float _offsetY;

		private ObjectAttentionHeadUpDisplay _hudIcon;

		public void OnEnter()
		{
			global::Sekai.ApiData.MasterBirthdayParty[] masterBirthdayPartiesInMysekaiJoinTime = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterBirthdayPartiesInMysekaiJoinTime();
			global::Sekai.BirthdayPartyReadInformationCacheData saveData = global::Sekai.BirthdayPartyReadInformationCacheData.LoadFromStorage();
			if (masterBirthdayPartiesInMysekaiJoinTime.Any((global::Sekai.ApiData.MasterBirthdayParty master) => !saveData.readIdList.Contains(master.id)))
			{
				ScreenLayerMysekaiHUD layerComponent = global::Sekai.ScreenManager.Instance.GetLayerComponent<ScreenLayerMysekaiHUD>(global::Sekai.MenuScreenType.MysekaiHUD);
				MysekaiUniqueID uniqueId = UniqueId;
				global::UnityEngine.Transform target = transform;
				float offsetY = _offsetY;
				_hudIcon = layerComponent.CreateObjectHeadUpDisplayIcon(siteType: global::Sekai.Mysekai.Site.SiteManager.Instance.CurrentSiteType, uid: uniqueId, target: target, offset: new global::UnityEngine.Vector3
				{
					y = offsetY
				});
			}
		}

		public void OnExit()
		{
			if (_hudIcon != null)
			{
				global::Sekai.ScreenManager.Instance.GetLayerComponent<ScreenLayerMysekaiHUD>(global::Sekai.MenuScreenType.MysekaiHUD).RemoveObjectHeadUpDisplayIcon(_hudIcon);
			}
		}

		public void OnInteract()
		{
			global::Sekai.ApiData.MasterBirthdayParty[] masterBirthdayPartiesInMysekaiJoinTime = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterBirthdayPartiesInMysekaiJoinTime();
			global::Sekai.BirthdayPartyReadInformationCacheData birthdayPartyReadInformationCacheData = global::Sekai.BirthdayPartyReadInformationCacheData.LoadFromStorage();
			int num = masterBirthdayPartiesInMysekaiJoinTime.Length;
			if (num >= 1)
			{
				int num2 = 0;
				long num3 = 0L;
				while (true)
				{
					if ((uint)num2 >= (uint)num)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if (birthdayPartyReadInformationCacheData == null)
					{
						throw new global::System.NullReferenceException();
					}
					global::Sekai.ApiData.MasterBirthdayParty masterBirthdayParty = masterBirthdayPartiesInMysekaiJoinTime[(nint)num3];
					if (!birthdayPartyReadInformationCacheData.readIdList.Contains(masterBirthdayParty.id))
					{
						birthdayPartyReadInformationCacheData.readIdList.Add(masterBirthdayParty.id);
					}
					num = masterBirthdayPartiesInMysekaiJoinTime.Length;
					if (num2 + 1 >= num)
					{
						break;
					}
					num3 = (uint)(num2 + 1);
					num2++;
				}
			}
			global::Sekai.BirthdayPartyReadInformationCacheData.SaveToStorage(birthdayPartyReadInformationCacheData);
			if (_hudIcon != null)
			{
				global::Sekai.ScreenManager.Instance.GetLayerComponent<ScreenLayerMysekaiHUD>(global::Sekai.MenuScreenType.MysekaiHUD).RemoveObjectHeadUpDisplayIcon(_hudIcon);
			}
		}
	}
}
