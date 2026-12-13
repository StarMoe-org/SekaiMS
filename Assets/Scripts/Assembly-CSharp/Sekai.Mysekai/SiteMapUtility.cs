using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using Sekai.ApiData;
using Sekai.Mysekai.Site;
using UnityEngine;
using uPalette.Generated;

namespace Sekai.Mysekai
{
	public static class SiteMapUtility
	{
		private const int POINTS_COUNT = 10;

		public static global::UnityEngine.Vector3[] GeneratePathFromCurve(global::UnityEngine.AnimationCurve heightCurve, global::UnityEngine.Vector3 startPosition, global::UnityEngine.Vector3 endPosition)
		{
			global::UnityEngine.Vector3[] array;
			if (heightCurve != null)
			{
				if (heightCurve.length == 0)
				{
					array = null;
				}
				else
				{
					array = new global::UnityEngine.Vector3[10];
					float time = heightCurve[heightCurve.length + -1].time;
					int num = 0;
					long num2 = 0L;
					while (true)
					{
						float num3 = heightCurve.Evaluate(time * ((float)num / 9f));
						global::UnityEngine.Vector3[] array2 = array;
						nint num4 = (nint)num2;
						global::UnityEngine.Vector3 vector = default;
						float x = startPosition.x;
						float num5 = endPosition.x - startPosition.x;
						float num11;
						if (!((float)num / 9f < 0f))
						{
							float num6 = (float)num / 9f;
							float num7 = 1f;
							float num8 = num6;
							uint num9 = (uint)global::System.BitConverter.SingleToInt32Bits(num8);
							uint num10 = (uint)global::System.BitConverter.SingleToInt32Bits(num7);
							num11 = ((num8 == num7) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | num10)) : (((num9 & 0x7FFFFFFF) > 2139095040 && (num9 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040 && (num10 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num9 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : ((!(num8 < num7)) ? num7 : num8))))));
						}
						else
						{
							num11 = 0f;
						}
						vector.x = x + num5 * num11;
						float y = startPosition.y;
						float num12 = endPosition.y - startPosition.y;
						float num18;
						if (!((float)num / 9f < 0f))
						{
							float num13 = (float)num / 9f;
							float num14 = 1f;
							float num15 = num13;
							uint num16 = (uint)global::System.BitConverter.SingleToInt32Bits(num15);
							uint num17 = (uint)global::System.BitConverter.SingleToInt32Bits(num14);
							num18 = ((num15 == num14) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | num17)) : (((num16 & 0x7FFFFFFF) > 2139095040 && (num16 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | 0x400000)) : (((num17 & 0x7FFFFFFF) > 2139095040 && (num17 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 | 0x400000)) : (((num16 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | 0x400000)) : (((num17 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 | 0x400000)) : ((!(num15 < num14)) ? num14 : num15))))));
						}
						else
						{
							num18 = 0f;
						}
						vector.y = y + num12 * num18 + num3;
						float z = startPosition.z;
						float num19 = endPosition.z - startPosition.z;
						float num25;
						if (!((float)num / 9f < 0f))
						{
							float num20 = (float)num / 9f;
							float num21 = 1f;
							float num22 = num20;
							uint num23 = (uint)global::System.BitConverter.SingleToInt32Bits(num22);
							uint num24 = (uint)global::System.BitConverter.SingleToInt32Bits(num21);
							num25 = ((num22 == num21) ? global::System.BitConverter.Int32BitsToSingle((int)(num23 | num24)) : (((num23 & 0x7FFFFFFF) > 2139095040 && (num23 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num23 | 0x400000)) : (((num24 & 0x7FFFFFFF) > 2139095040 && (num24 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num24 | 0x400000)) : (((num23 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num23 | 0x400000)) : (((num24 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num24 | 0x400000)) : ((!(num22 < num21)) ? num21 : num22))))));
						}
						else
						{
							num25 = 0f;
						}
						vector.z = z + num19 * num25;
						array2[num4] = vector;
						if (num2 + 1L == 10L)
						{
							break;
						}
						num++;
						num2++;
					}
				}
			}
			else
			{
				array = null;
			}
			return array;
		}

		public static bool IsReleasedMysekaiSiteOnNow(global::Sekai.MysekaiSiteType currentSiteType)
		{
			int currentMysekaiRank = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiGamedata.mysekaiRank;
			global::System.Collections.Generic.IEnumerator<global::Sekai.ApiData.MasterMysekaiRankRelease> enumerator = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.MasterMysekaiRankReleases.Where((global::Sekai.ApiData.MasterMysekaiRankRelease x) => x.MysekaiRankReleaseType == global::Sekai.MysekaiRankReleaseType.mysekai_site_level && currentMysekaiRank == x.mysekaiRank).GetEnumerator();
			bool flag;
			global::System.Exception ex2;
			try
			{
				while (true)
				{
					flag = enumerator.MoveNext();
					if (!flag)
					{
						break;
					}
					global::Sekai.ApiData.MasterMysekaiRankRelease current = enumerator.Current;
					global::Sekai.ApiData.MasterMysekaiSiteLevel masterMysekaiSiteLevel = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiSiteLevel(current.externalId);
					global::Sekai.ApiData.MasterMysekaiSite masterMysekaiSite = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiSite(masterMysekaiSiteLevel.mysekaiSiteId);
					if (masterMysekaiSite.SiteType == currentSiteType && masterMysekaiSite.SiteCategory == global::Sekai.MysekaiSiteCategory.harvest)
					{
						goto IL_016d;
					}
				}
			}
			catch (global::System.Exception ex)
			{
				ex2 = ex;
				goto IL_01a3;
			}
			ex2 = null;
			IL_01a3:
			if (enumerator != null)
			{
				flag = false;
				goto IL_01cd;
			}
			flag = false;
			goto IL_01dc;
			IL_016d:
			if (enumerator != null)
			{
				ex2 = null;
				goto IL_01cd;
			}
			ex2 = null;
			IL_01dc:
			if (ex2 == null)
			{
				return flag;
			}
			throw ex2;
			IL_01cd:
			enumerator.Dispose();
			goto IL_01dc;
		}

		public static bool IsReleasedMysekaiSite(global::Sekai.MysekaiSiteType currentSiteType)
		{
			int currentMysekaiRank = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiGamedata.mysekaiRank;
			global::System.Collections.Generic.IEnumerator<global::Sekai.ApiData.MasterMysekaiRankRelease> enumerator = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.MasterMysekaiRankReleases.Where((global::Sekai.ApiData.MasterMysekaiRankRelease x) => x.MysekaiRankReleaseType == global::Sekai.MysekaiRankReleaseType.mysekai_site_level && x.mysekaiRank <= currentMysekaiRank).GetEnumerator();
			bool flag;
			global::System.Exception ex2;
			try
			{
				while (true)
				{
					flag = enumerator.MoveNext();
					if (!flag)
					{
						break;
					}
					global::Sekai.ApiData.MasterMysekaiRankRelease current = enumerator.Current;
					global::Sekai.ApiData.MasterMysekaiSiteLevel masterMysekaiSiteLevel = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiSiteLevel(current.externalId);
					global::Sekai.ApiData.MasterMysekaiSite masterMysekaiSite = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiSite(masterMysekaiSiteLevel.mysekaiSiteId);
					if (masterMysekaiSite.SiteType == currentSiteType && masterMysekaiSite.SiteCategory == global::Sekai.MysekaiSiteCategory.harvest)
					{
						goto IL_016d;
					}
				}
			}
			catch (global::System.Exception ex)
			{
				ex2 = ex;
				goto IL_01a3;
			}
			ex2 = null;
			IL_01a3:
			if (enumerator != null)
			{
				flag = false;
				goto IL_01cd;
			}
			flag = false;
			goto IL_01dc;
			IL_016d:
			if (enumerator != null)
			{
				ex2 = null;
				goto IL_01cd;
			}
			ex2 = null;
			IL_01dc:
			if (ex2 == null)
			{
				return flag;
			}
			throw ex2;
			IL_01cd:
			enumerator.Dispose();
			goto IL_01dc;
		}

		public static int GetMysekaiSiteReleaseRank(global::Sekai.MysekaiSiteType currentSiteType)
		{
			global::Sekai.ApiData.MasterMysekaiRankRelease[] masterMysekaiRankReleases = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.MasterMysekaiRankReleases;
			if (masterMysekaiRankReleases.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				global::Sekai.ApiData.MasterMysekaiRankRelease masterMysekaiRankRelease;
				while (true)
				{
					masterMysekaiRankRelease = masterMysekaiRankReleases[(nint)num];
					global::Sekai.ApiData.MasterMysekaiSiteLevel masterMysekaiSiteLevel = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiSiteLevel(masterMysekaiRankRelease.externalId);
					if (global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiSite(masterMysekaiSiteLevel.mysekaiSiteId).SiteType == currentSiteType)
					{
						break;
					}
					if (num2 + 1 < masterMysekaiRankReleases.Length)
					{
						num = (uint)(num2 + 1);
						num2++;
						continue;
					}
					return -1;
				}
				return masterMysekaiRankRelease.mysekaiRank;
			}
			return -1;
		}

		public static global::Sekai.ApiData.MasterMysekaiRankRelease GetReleasedHarvestSite(int currentMysekaiRank)
		{
			global::System.Collections.Generic.IEnumerable<global::Sekai.ApiData.MasterMysekaiRankRelease> enumerable = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.MasterMysekaiRankReleases.Where((global::Sekai.ApiData.MasterMysekaiRankRelease x) => x.MysekaiRankReleaseType == global::Sekai.MysekaiRankReleaseType.mysekai_site_level && x.mysekaiRank <= currentMysekaiRank);
			global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiRankRelease> list = new global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiRankRelease>();
			foreach (global::Sekai.ApiData.MasterMysekaiRankRelease item in enumerable)
			{
				global::Sekai.ApiData.MasterMysekaiSiteLevel masterMysekaiSiteLevel = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiSiteLevel(item.externalId);
				if (global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiSite(masterMysekaiSiteLevel.mysekaiSiteId).SiteCategory == global::Sekai.MysekaiSiteCategory.harvest && item.mysekaiRank <= currentMysekaiRank)
				{
					list.Add(item);
				}
			}
			return list.OrderByDescending((global::Sekai.ApiData.MasterMysekaiRankRelease x) => x.mysekaiRank).FirstOrDefault();
		}

		public static void NotifyHarvestSiteTreasureBoxSpawned()
		{
			int siteId = global::Sekai.Mysekai.Site.SiteManager.Instance.GetCurrentSite().SiteModel.SiteId;
			MysekaiUtility.DefaultNotice(string.Format(arg0: global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiSite(siteId)?.name, format: global::Sekai.WordingManager.Get("MSG_TREASURE_BOX_NOTICE")), "mysekai/icon/harvest_icon", "icon_treasurebox_h72", global::uPalette.Generated.ColorEntry.base_wh, "se_ui_notice_treasurebox");
		}

		public static void NotifyPaperAirplaneFlying()
		{
			MysekaiUtility.DefaultNotice(global::Sekai.WordingManager.Get("WORD_TRESURE_BOX_NOTIFICATION"), "mysekai/icon/harvest_icon", "icon_paperplane_h72", global::uPalette.Generated.ColorEntry.base_wh, "se_ui_notice_treasurebox");
		}
	}
}
