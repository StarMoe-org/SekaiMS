using System;
using System.Collections.Generic;
using CP;
using CriWare;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class MysekaiSoundObjectManager : MysekaiSingletonMonoBehaviour<MysekaiSoundObjectManager>
	{
		private readonly global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiSoundObject> MysekaiSoundObjectList = new global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiSoundObject>();

		private string _preSoundName = string.Empty;

		private string _currentSoundName = string.Empty;

		private float _currentVolume;

		private uint _currentPlaybackId;

		private void Update()
		{
			OnUpdateSoundObject();
		}

		private void OnUpdate()
		{
			OnUpdateSoundObject();
		}

		private void OnUpdateSoundObject()
		{
			(MysekaiSoundObject, float) nearestSoundObject = GetNearestSoundObject(global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.GetViewTransform().position);
			if (nearestSoundObject.Item1 == null)
			{
				return;
			}
			if (!(_preSoundName == string.Empty) && !(_currentSoundName == string.Empty))
			{
				if (_preSoundName == _currentSoundName)
				{
					float currentVolume = _currentVolume;
					float epsilon = global::UnityEngine.Mathf.Epsilon;
					if (!(global::System.Math.Abs(nearestSoundObject.Item2 - currentVolume) < ((!(((!(global::System.Math.Abs(currentVolume) > global::System.Math.Abs(nearestSoundObject.Item2))) ? global::System.Math.Abs(nearestSoundObject.Item2) : global::System.Math.Abs(currentVolume)) * 1E-06f > epsilon * 8f)) ? (epsilon * 8f) : (((!(global::System.Math.Abs(currentVolume) > global::System.Math.Abs(nearestSoundObject.Item2))) ? global::System.Math.Abs(nearestSoundObject.Item2) : global::System.Math.Abs(currentVolume)) * 1E-06f))))
					{
						_currentVolume = nearestSoundObject.Item2;
						UpdateSEValue(global::Sekai.ApplicationLocalSettings.LoadFromStorage().SystemVolume.Se * nearestSoundObject.Item2);
					}
				}
				else
				{
					_preSoundName = _currentSoundName;
					global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.Stop(_currentPlaybackId, requireCallBack: false);
					_currentPlaybackId = PlaySE(nearestSoundObject.Item1.SoundName, 0f);
				}
			}
			else
			{
				_currentPlaybackId = PlaySE(nearestSoundObject.Item1.SoundName, 0f);
				_currentSoundName = (_preSoundName = nearestSoundObject.Item1.SoundName);
			}
		}

		public void RegisterTargetObject(MysekaiSoundObject mysekaiSoundObject)
		{
			MysekaiSoundObjectList.Add(mysekaiSoundObject);
		}

		public void RemoveTargetObject(MysekaiSoundObject mysekaiSoundObject)
		{
			MysekaiSoundObjectList.Remove(mysekaiSoundObject);
		}

		private (MysekaiSoundObject, float) GetNearestSoundObject(global::UnityEngine.Vector3 playerPosition)
		{
			global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiSoundObject>.Enumerator enumerator = MysekaiSoundObjectList.GetEnumerator();
			float num = -2.1474836E+09f;
			MysekaiSoundObject item = null;
			try
			{
				while (enumerator.MoveNext())
				{
					MysekaiSoundObject current = enumerator.Current;
					float num2 = current.CalculateSoundVolume(playerPosition);
					if (num2 > num)
					{
						num = num2;
						item = current;
					}
				}
			}
			finally
			{
				enumerator.Dispose();
			}
			(MysekaiSoundObject, float) tuple = default;
			return (item, num);
		}

		private uint PlaySE(string cueName, float volume)
		{
			uint num = global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySE(cueName, 0f, 0f, 6);
			global::CriWare.CriAtomExPlayback? playback = global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.GetPlayback(num);
			return num;
		}

		private void UpdateSEValue(float volume)
		{
			global::CriWare.CriAtomExPlayback? playback = global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.GetPlayback(_currentPlaybackId);
			if (playback.HasValue)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.SetSoundEffectPlayerVolume(playback.Value, 6, volume);
			}
		}
	}
}
