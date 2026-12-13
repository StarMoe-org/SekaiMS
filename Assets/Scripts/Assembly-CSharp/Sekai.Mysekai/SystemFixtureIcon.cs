using CP;
using Cysharp.Threading.Tasks;
using Sekai.ApiData;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class SystemFixtureIcon : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		protected global::Sekai.UI.UITextureLoader textureLoader;

		public async global::Cysharp.Threading.Tasks.UniTask Setup(global::Sekai.MysekaiSystemFixtureType systemFixtureType)
		{
			global::Sekai.ApiData.MasterMysekaiSystemFixtureTypeIcon masterSystemFixtureTypeIcon = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterSystemFixtureTypeIcon(systemFixtureType);
			if (masterSystemFixtureTypeIcon != null)
			{
				string mysekaiSystemFixtureTypeName = global::Sekai.AssetBundleNames.GetMysekaiSystemFixtureTypeName(masterSystemFixtureTypeIcon.assetBundleName);
				string assetBundleName = masterSystemFixtureTypeIcon.assetBundleName;
				if (textureLoader == null)
				{
					gameObject.SetActive(value: false);
					return;
				}
				if (textureLoader.RawImage == null)
				{
					gameObject.SetActive(value: false);
					return;
				}
				if (textureLoader.BundleName == mysekaiSystemFixtureTypeName && textureLoader.FileName == assetBundleName)
				{
					gameObject.SetActive(value: true);
					return;
				}
				await textureLoader.LoadAsync(mysekaiSystemFixtureTypeName, assetBundleName);
				gameObject.SetActive(value: true);
			}
			else
			{
				gameObject.SetActive(value: false);
			}
		}

		public async global::Cysharp.Threading.Tasks.UniTask Setup(global::Sekai.ApiData.MasterMysekaiFixture masterMysekaiFixture)
		{
			if (masterMysekaiFixture != null)
			{
				global::Sekai.ApiData.MasterMysekaiSystemFixture masterSystemFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterSystemFixture(masterMysekaiFixture);
				if (masterSystemFixture != null)
				{
					global::Sekai.MysekaiSystemFixtureType mysekaiSystemFixtureType = masterSystemFixture.MysekaiSystemFixtureType;
					if (mysekaiSystemFixtureType != global::Sekai.MysekaiSystemFixtureType.birthday || MysekaiBirthdayPartyUtility.IsWithinBirthdayTimeByFixtureId(masterMysekaiFixture.id))
					{
						await Setup(mysekaiSystemFixtureType);
					}
					else
					{
						gameObject.SetActive(value: false);
					}
					return;
				}
			}
			gameObject.SetActive(value: false);
		}

		public void SetActive(bool value)
		{
			gameObject.SetActive(value);
		}
	}
}
