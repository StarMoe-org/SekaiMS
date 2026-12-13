using System;
using System.Collections;
using CP;
using CP.Extensions;

namespace Sekai.Honor
{
	public sealed class UIPartsHonorImageViewModel
	{
		private readonly global::Sekai.MasterHonor _masterHonor;

		private readonly global::Sekai.MasterHonorGroup _masterHonorGroup;

		private readonly uint _honorLevel;

		private global::System.Collections.IEnumerator _loadFrameLoaderHandle;

		public global::Sekai.AssetBundleLoader FrameLoader { get; private set; }

		public string MasterHonorAssetBundleName => _masterHonor.assetbundleName;

		public UIPartsHonorImageViewModel(global::Sekai.MasterHonor masterHonor, uint honorLevel)
		{
			_masterHonor = masterHonor;
			_masterHonorGroup = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterHonorGroup(masterHonor.groupId);
			_honorLevel = honorLevel;
		}

		public global::System.Collections.IEnumerator LoadAssetBundle()
		{
			KillIfLoading();
			if (EnableDedicatedFrame() || _masterHonorGroup.honorType == "birthday")
			{
				FrameLoader = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundleAsync(global::Sekai.AssetBundleNames.GetHonorFrameBundleName(_masterHonorGroup.frameName), null);
				_loadFrameLoaderHandle = FrameLoader.WaitForLoadedAssetBundle();
				yield return global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.StartCoroutine(_loadFrameLoaderHandle);
				_loadFrameLoaderHandle = null;
			}
		}

		public void UnloadAssetBundle()
		{
			KillIfLoading();
			if (FrameLoader != null)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.DisposeWaitOfFrame(FrameLoader);
				FrameLoader = null;
			}
		}

		public void KillIfLoading()
		{
			if (_loadFrameLoaderHandle != null)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.StopCoroutine(_loadFrameLoaderHandle);
			}
			_loadFrameLoaderHandle = null;
		}

		public string GetAssetBundleName()
		{
			global::Sekai.MasterHonorGroup masterHonorGroup = _masterHonorGroup;
			string text;
			if (masterHonorGroup != null && !string.IsNullOrEmpty(masterHonorGroup.backgroundAssetbundleName))
			{
				text = _masterHonorGroup.backgroundAssetbundleName;
			}
			else
			{
				bool flag = _masterHonor.IsLiveMasterHonor();
				global::Sekai.MasterHonor masterHonor = _masterHonor;
				if (flag)
				{
					global::Sekai.MasterHonorLevel masterHonorLevel = masterHonor.levels.FirstOrDefault((global::Sekai.MasterHonorLevel x) => x.level == _honorLevel);
					if (masterHonorLevel == null)
					{
						global::Sekai.MasterHonorLevel[] levels = _masterHonor.levels;
						int num = levels.Length;
						if (num == 0)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						text = levels[num + -1]?.assetbundleName;
					}
					else
					{
						text = masterHonorLevel.assetbundleName;
					}
					if (text == null)
					{
						text = string.Empty;
					}
				}
				else
				{
					text = masterHonor.assetbundleName;
				}
			}
			return text;
		}

		public global::Sekai.MasterHonorGroup GetMasterHonorGroup()
		{
			return _masterHonorGroup;
		}

		public global::Sekai.HonorRarity GetHonorRarity()
		{
			global::Sekai.HonorRarity? rarity = _masterHonor.Rarity;
			global::Sekai.MasterHonor masterHonor = _masterHonor;
			if (rarity.HasValue)
			{
				return masterHonor.Rarity.Value;
			}
			global::Sekai.MasterHonorLevel masterHonorLevel = masterHonor.levels.FirstOrDefault((global::Sekai.MasterHonorLevel x) => x.level == _honorLevel);
			if (masterHonorLevel == null)
			{
				global::Sekai.MasterHonorLevel[] levels = _masterHonor.levels;
				int num = levels.Length;
				if (num == 0)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				masterHonorLevel = levels[num + -1];
			}
			return masterHonorLevel.HonorRarity;
		}

		public global::Sekai.HonorType? TryGetHonorType()
		{
			global::Sekai.MasterHonorGroup masterHonorGroup = _masterHonorGroup;
			global::Sekai.HonorType? honorType;
			if (masterHonorGroup != null)
			{
				global::Sekai.HonorType value = masterHonorGroup.honorType.TryGetEnum<global::Sekai.HonorType>();
				honorType = null;
				honorType = value;
			}
			else
			{
				honorType = null;
			}
			return honorType;
		}

		public string GetMasterHonorGroupType()
		{
			return _masterHonorGroup?.honorType;
		}

		public bool IsMedalDisplayed()
		{
			global::Sekai.MasterHonorGroup masterHonorGroup = _masterHonorGroup;
			if (masterHonorGroup != null)
			{
				return masterHonorGroup.isMedalDisplayed;
			}
			return false;
		}

		public bool EnableDedicatedFrame()
		{
			bool flag = _masterHonorGroup.honorType == "birthday";
			bool flag2 = _masterHonorGroup.frameName.IsNullOrEmpty();
			if (flag)
			{
				if (!flag2)
				{
					return GetHonorRarity() != global::Sekai.HonorRarity.low;
				}
			}
			else if (!flag2)
			{
				if (GetHonorRarity() == global::Sekai.HonorRarity.high)
				{
					return true;
				}
				return GetHonorRarity() == global::Sekai.HonorRarity.highest;
			}
			return false;
		}
	}
}
