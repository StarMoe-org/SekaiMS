using System.Collections.Generic;
using CP;

namespace Sekai.Mysekai
{
	public static class NPCAvatarVoiceUtility
	{
		public static global::System.Collections.Generic.List<string> LoadedVoiceAssetNames { get; } = new global::System.Collections.Generic.List<string>();

		private static void LoadVoice(string assetBundleName)
		{
			if (global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.ExistsBundleFile(assetBundleName) && !global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.IsLoadedSoundBundle(assetBundleName))
			{
				OnLoadAssetBundle(global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.LoadSoundBundle(assetBundleName), assetBundleName);
			}
		}

		private static void OnLoadAssetBundle(bool result, string assetBundleName)
		{
			if (result)
			{
				LoadedVoiceAssetNames.Add(assetBundleName);
			}
		}

		public static void UnLoadVoices()
		{
			foreach (string item in LoadedVoiceAssetNames)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.UnloadSoundBundle(item);
			}
		}

		public static void LoadTalkVoiceAssetBundle(string assetBundleName)
		{
			LoadVoice(assetBundleName);
		}
	}
}
