using System.Collections.Generic;
using System.IO;
using Beebyte.Obfuscator;
using CP;
using Sekai.Extensions;
using Sekai.Mysekai.Site;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class DoorSeView : global::UnityEngine.MonoBehaviour
	{
		private readonly global::System.Collections.Generic.HashSet<string> _soundBundles = new global::System.Collections.Generic.HashSet<string>();

		private readonly global::System.Collections.Generic.HashSet<string> _failedSoundBundles = new global::System.Collections.Generic.HashSet<string>();

		private bool _isOpenSeEnabled = true;

		private void OnDestroy()
		{
			UnloadSe();
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void PlayDoorOpenSe(string seName)
		{
			bool isOpenSeEnabled = _isOpenSeEnabled;
			_isOpenSeEnabled = true;
			if (isOpenSeEnabled)
			{
				PlayDoorSe(seName, "se_door_open");
			}
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void PlayDoorCloseSe(string seName)
		{
			PlayDoorSe(seName, "se_door_close");
		}

		public void SetOpenSeEnabled(bool isEnabled)
		{
			_isOpenSeEnabled = isEnabled;
		}

		public void PreloadDoorSeBundles()
		{
			if (!global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.ExistsInstance)
			{
				return;
			}
			global::UnityEngine.Animator component = GetComponent<global::UnityEngine.Animator>();
			if (component == null)
			{
				return;
			}
			global::UnityEngine.RuntimeAnimatorController runtimeAnimatorController = component.runtimeAnimatorController;
			if (runtimeAnimatorController == null)
			{
				return;
			}
			global::UnityEngine.AnimationClip[] animationClips = runtimeAnimatorController.animationClips;
			if (animationClips.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				global::UnityEngine.AnimationEvent[] events = animationClips[(nint)num].events;
				if (events.Length >= 1)
				{
					long num3 = 0L;
					int num4 = 0;
					while (true)
					{
						global::UnityEngine.AnimationEvent animationEvent = events[(nint)num3];
						if (animationEvent.functionName == "PlayDoorOpenSe" || animationEvent.functionName == "PlayDoorCloseSe")
						{
							PreloadDoorSeBundleIfNeeded(animationEvent);
						}
						if (num4 + 1 >= events.Length)
						{
							break;
						}
						num3 = (uint)(num4 + 1);
						num4++;
					}
				}
				if (num2 + 1 >= animationClips.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		private bool ConsumeOpenSeDeclaration()
		{
			bool isOpenSeEnabled = _isOpenSeEnabled;
			_isOpenSeEnabled = true;
			return isOpenSeEnabled;
		}

		private void PlayDoorSe(string seName, string fallbackCueName)
		{
			if (CanPlayDoorSe())
			{
				string text = ResolveDoorCueName(seName, fallbackCueName);
				if (!text.IsNullOrEmpty())
				{
					global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot(text);
				}
			}
		}

		private bool CanPlayDoorSe()
		{
			if (global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.ExistsInstance)
			{
				if (!global::Sekai.Mysekai.Site.SiteManager.IsExistInstance)
				{
					return false;
				}
				ISiteController currentSite = global::Sekai.Mysekai.Site.SiteManager.Instance.GetCurrentSite();
				if (global::CP.GameObjectUtility.IsNull(currentSite))
				{
					return false;
				}
				MysekaiSiteView siteView = currentSite.SiteView;
				if (global::CP.GameObjectUtility.IsNull(siteView))
				{
					return false;
				}
				RoomController room = siteView.Room;
				if (room == null)
				{
					return false;
				}
				global::UnityEngine.GameObject door = room.Door;
				if (global::CP.GameObjectUtility.IsNull(door))
				{
					return false;
				}
				return transform.IsChildOf(door.transform);
			}
			return false;
		}

		private string ResolveDoorCueName(string seName, string fallbackCueName)
		{
			if (seName.IsNullOrEmpty())
			{
				return fallbackCueName;
			}
			if (IsSoundBundlePath(seName))
			{
				string text = seName.Replace('\\', '/');
				if (!TryLoadDoorSeBundle(text))
				{
					return fallbackCueName;
				}
				string fileName = global::System.IO.Path.GetFileName(text);
				return (!global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.ExistsCueName(fileName)) ? fallbackCueName : fileName;
			}
			return seName;
		}

		private void PreloadDoorSeBundleIfNeeded(global::UnityEngine.AnimationEvent animationEvent)
		{
			string stringParameter = animationEvent.stringParameter;
			if (!stringParameter.IsNullOrEmpty() && IsSoundBundlePath(stringParameter))
			{
				TryLoadDoorSeBundle(stringParameter.Replace('\\', '/'));
			}
		}

		private static bool IsSoundBundlePath(string seName)
		{
			if (seName.Contains("/"))
			{
				return true;
			}
			return seName.Contains("\\");
		}

		private bool TryLoadDoorSeBundle(string soundBundleName)
		{
			if (!_soundBundles.Contains(soundBundleName))
			{
				if (!_failedSoundBundles.Contains(soundBundleName))
				{
					if (global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.LoadSoundBundleRefCount(soundBundleName))
					{
						bool flag = _soundBundles.Add(soundBundleName);
						return true;
					}
					global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.UnloadSoundBundleRefCount(soundBundleName);
					bool flag2 = _failedSoundBundles.Add(soundBundleName);
					return false;
				}
				return false;
			}
			return true;
		}

		private void UnloadSe()
		{
			if (global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.ExistsInstance)
			{
				foreach (string soundBundle in _soundBundles)
				{
					global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.UnloadSoundBundleRefCount(soundBundle);
				}
			}
			_soundBundles.Clear();
		}
	}
}
