using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.ApiData;
using Sekai.Mysekai.Site;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class SiteNameGroupView : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UIPartsCommonButton[] _nameButtons;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UIPartsCommonBalloon[] _lockInfoBalloons;

		public void Setup(int resourceId, string resourceType, global::System.Collections.Generic.List<int> mysekaiSiteIds, global::System.Func<global::Cysharp.Threading.Tasks.UniTask> onChangeSite)
		{
			global::Sekai.UI.UIPartsCommonBalloon[] lockInfoBalloons = _lockInfoBalloons;
			if (lockInfoBalloons.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					lockInfoBalloons[(nint)num].gameObject.SetActive(value: false);
					if (num2 + 1 >= lockInfoBalloons.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
			}
			global::Sekai.ApiData.MasterMysekaiSite[] array = mysekaiSiteIds.Select((int x) => global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiSite(x)).ToArray();
			global::Sekai.UI.UIPartsCommonButton[] nameButtons = _nameButtons;
			long num3 = 4L;
			int num4 = 4;
			while (true)
			{
				int num5 = nameButtons.Length;
				if (num3 + -4L >= num5)
				{
					break;
				}
				if ((uint)(num3 + -4L) >= (uint)num5)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				global::Sekai.UI.UIPartsCommonBalloon[] lockInfoBalloons2 = _lockInfoBalloons;
				if ((uint)(num3 + -4L) >= (uint)lockInfoBalloons2.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				int num6 = array.Length;
				global::Sekai.UI.UIPartsCommonButton uIPartsCommonButton = nameButtons[(nint)(num3 + -4L)];
				global::UnityEngine.GameObject gameObject;
				bool active;
				if (num3 + -4L < num6)
				{
					global::Sekai.UI.UIPartsCommonBalloon uIPartsCommonBalloon = lockInfoBalloons2[(nint)(num3 + -4L)];
					global::Sekai.ApiData.MasterMysekaiSite site = array[(nint)(num3 + -4L)];
					bool flag = SiteMapUtility.IsReleasedMysekaiSite(site.SiteType);
					if (flag)
					{
						uIPartsCommonBalloon.Hide(useAnimation: false);
					}
					else
					{
						int mysekaiSiteReleaseRank = SiteMapUtility.GetMysekaiSiteReleaseRank(site.SiteType);
						uIPartsCommonBalloon.Setup(global::Sekai.WordingManager.GetFormat("WORD_RANK_REACHING_BY_RELEASE", mysekaiSiteReleaseRank));
						uIPartsCommonButton.RemoveTapEffect();
						uIPartsCommonBalloon.Hide(useAnimation: false);
					}
					uIPartsCommonButton.CustomButton.CoverImage.gameObject.SetActive(!flag);
					uIPartsCommonButton.SetText(site.name);
					int index = num4 + -4;
					uIPartsCommonButton.RemoveAllAndAddListener(() =>
					{
						OnClickNameButton(resourceId, resourceType, index, site, onChangeSite);
					});
					gameObject = uIPartsCommonButton.gameObject;
					active = true;
				}
				else
				{
					gameObject = uIPartsCommonButton.gameObject;
					active = false;
				}
				gameObject.SetActive(active);
				nameButtons = _nameButtons;
				num3++;
				num4++;
			}
			SetupTutorialButtonEnable();
		}

		private void SetupTutorialButtonEnable()
		{
			if (!MysekaiTutorialManager.IsTutorial || MysekaiMenuUIContent.TutorialEnableMap)
			{
				return;
			}
			global::Sekai.UI.UIPartsCommonButton[] nameButtons = _nameButtons;
			int num = 0;
			long num2 = 0L;
			while (num < nameButtons.Length)
			{
				global::Sekai.UI.UIPartsCommonButton uIPartsCommonButton = nameButtons[(nint)num2];
				if (uIPartsCommonButton.gameObject.activeSelf && !uIPartsCommonButton.CustomButton.CoverImage.gameObject.activeSelf)
				{
					uIPartsCommonButton.CustomButton.enabled = false;
					uIPartsCommonButton.CustomButton.ShowCover();
					global::CP.GameObjectUtility.DestroyInTransform(uIPartsCommonButton.CustomButton.CoverImage.transform);
				}
				nameButtons = _nameButtons;
				num++;
				num2++;
			}
		}

		private void OnClickNameButton(int resourceId, string resourceType, int index, global::Sekai.ApiData.MasterMysekaiSite site, global::System.Func<global::Cysharp.Threading.Tasks.UniTask> onChangeSite)
		{
			if (SiteMapUtility.IsReleasedMysekaiSite(site.SiteType))
			{
				if (global::Sekai.Mysekai.Site.SiteManager.Instance.CurrentSiteType != site.SiteType)
				{
					ShowLockedInfoBalloon(-1);
					ShowSiteChangeDialog(resourceId, resourceType, site, onChangeSite);
				}
			}
			else
			{
				ShowLockedInfoBalloon(index);
			}
		}

		private void ShowLockedInfoBalloon(int index)
		{
			global::Sekai.UI.UIPartsCommonBalloon[] lockInfoBalloons = _lockInfoBalloons;
			int num = 0;
			long num2 = 0L;
			while (num < lockInfoBalloons.Length)
			{
				global::Sekai.UI.UIPartsCommonBalloon uIPartsCommonBalloon = lockInfoBalloons[(nint)num2];
				if (index == num && uIPartsCommonBalloon.IsHide)
				{
					uIPartsCommonBalloon.gameObject.SetActive(value: true);
					uIPartsCommonBalloon.Show();
				}
				else
				{
					uIPartsCommonBalloon.Hide();
				}
				lockInfoBalloons = _lockInfoBalloons;
				num++;
				num2++;
			}
		}

		private void ShowSiteChangeDialog(int resourceId, string resourceType, global::Sekai.ApiData.MasterMysekaiSite site, global::System.Func<global::Cysharp.Threading.Tasks.UniTask> onChangeSite)
		{
			bool flag = MysekaiUtility.IsDropMaterialSite(resourceId, resourceType, site);
			global::Sekai.Common2ButtonDialog common2ButtonDialog = global::Sekai.ScreenManager.Instance.Show2ButtonDialog<global::Sekai.Common2ButtonDialog>(global::Sekai.DialogType.Common2ButtonDialog, null, "WORD_MOVE", null, () =>
			{
				OnChangeSite(site, onChangeSite);
			}, null);
			object[] array = new object[1];
			string text = site.name;
			if (text != null)
			{
				array[0] = text;
				common2ButtonDialog.SetWordingText((!flag) ? "WORD_IS_TO_MOVING_NOT_DROP" : "WORD_IS_TO_MOVING", array);
			}
			else
			{
				array[0] = text;
				common2ButtonDialog.SetWordingText((!flag) ? "WORD_IS_TO_MOVING_NOT_DROP" : "WORD_IS_TO_MOVING", array);
			}
		}

		private void OnChangeSite(global::Sekai.ApiData.MasterMysekaiSite site, global::System.Func<global::Cysharp.Threading.Tasks.UniTask> onChangeSite)
		{
			MysekaiUtility.ChangeSiteProcessAsync(site.SiteType, onChangeSite, default, this).Forget();
		}
	}
}
