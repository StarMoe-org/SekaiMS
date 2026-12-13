using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.ApiData;
using Sekai.Extensions;
using Sekai.Mysekai.Multi;
using UnityEngine;

namespace Sekai.Mysekai
{
	public sealed class MysekaiBGMManager : MysekaiSingletonMonoBehaviour<MysekaiBGMManager>, global::System.IDisposable
	{
		private global::Sekai.OutGameBGMController _bgmController;

		private const float FADE_TIME = 2f;

		private float _currentVolume;

		private float _targetVolume;

		private float _fadeStartTime;

		private bool _isFading;

		private global::System.Threading.CancellationTokenSource _fadeCancellationTokenSource;

		private global::Sekai.MysekaiSiteType? _PlayingMusicPlaySettingSiteType;

		public float InitialVolume { get; private set; }

		public bool IsPaused => _bgmController.IsPaused;

		public bool IsSiteBGMPlaying => !((global::Sekai.MysekaiSiteType?)_PlayingMusicPlaySettingSiteType).HasValue;

		public global::Sekai.MysekaiSiteType? PlayingMusicPlaySettingSiteType
		{
			get
			{
				return _PlayingMusicPlaySettingSiteType;
			}
			private set
			{
				_PlayingMusicPlaySettingSiteType = value;
			}
		}

		public override void OnInitialize()
		{
			base.OnInitialize();
			Setup();
		}

		public override void OnFinalize()
		{
			Dispose();
			base.OnFinalize();
		}

		private void Setup()
		{
			_bgmController = new global::Sekai.OutGameBGMController();
			_currentVolume = (InitialVolume = global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.GetCurrentBGMVolume());
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		private global::Sekai.ApiData.UserMysekaiMusicPlayFixtureSetting GetUserMysekaiMusicPlayFixtureSetting(int mysekaiSiteId)
		{
			if (global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.ExistsInstance)
			{
				return global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room?.GetMusicPlayFixtureSetting(mysekaiSiteId);
			}
			return null;
		}

		public async global::Cysharp.Threading.Tasks.UniTask PlayBGMAsync(int mysekaiSiteId, MysekaiMusicRecordModel musicRecordModel, global::System.Threading.CancellationToken ct = default(global::System.Threading.CancellationToken))
		{
			_PlayingMusicPlaySettingSiteType = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiSite(mysekaiSiteId)?.SiteType;
			await LoadAndPlayAsync(musicRecordModel, isFadeLoop: false, ct);
		}

		public async global::Cysharp.Threading.Tasks.UniTask PlayBGMAsync(int mysekaiSiteId, global::System.Threading.CancellationToken ct = default(global::System.Threading.CancellationToken))
		{
			try
			{
				await PlayBGMAsync(mysekaiSiteId, SiteEnvironmentUtility.GetSiteEnvironmentId(mysekaiSiteId), ct);
			}
			catch (global::System.Exception ex)
			{
				if (ex is global::System.OperationCanceledException)
				{
					return;
				}
				throw ex;
			}
		}

		public async global::Cysharp.Threading.Tasks.UniTask PlayBGMAsync(int mysekaiSiteId, int phenomenaId, global::System.Threading.CancellationToken ct = default(global::System.Threading.CancellationToken))
		{
			if (!(await TryPlayUserSettingBGM(mysekaiSiteId, ct)))
			{
				PlayDefaultBGMAsync(mysekaiSiteId, phenomenaId, ct).Forget();
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask<bool> TryPlayUserSettingBGM(int mysekaiSiteId, global::System.Threading.CancellationToken ct = default(global::System.Threading.CancellationToken))
		{
			global::Sekai.ApiData.MasterMysekaiSite masterMysekaiSite = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiSite(mysekaiSiteId);
			bool result;
			if (masterMysekaiSite != null && (uint)masterMysekaiSite.SiteCategory <= 1u)
			{
				global::Sekai.ApiData.UserMysekaiMusicPlayFixtureSetting userMysekaiMusicPlayFixtureSetting = GetUserMysekaiMusicPlayFixtureSetting(mysekaiSiteId);
				if (userMysekaiMusicPlayFixtureSetting != null)
				{
					int mysekaiMusicRecordId = userMysekaiMusicPlayFixtureSetting.mysekaiMusicRecordId;
					int musicVocalId = userMysekaiMusicPlayFixtureSetting.musicVocalId;
					MysekaiMusicRecordModel mysekaiMusicRecordModel;
					try
					{
						mysekaiMusicRecordModel = new MysekaiMusicRecordModel(mysekaiMusicRecordId, musicVocalId);
					}
					catch (global::System.Exception exception)
					{
						global::CP.LogUtility.LogException(exception);
						result = false;
						return result;
					}
					string item = mysekaiMusicRecordModel.BGMResourceInfo.Item1;
					string item2 = mysekaiMusicRecordModel.BGMResourceInfo.Item2;
					if (!(item == null) || !(item2 == null))
					{
						await PlayBGMAsync(mysekaiSiteId, mysekaiMusicRecordModel, ct);
						result = true;
						return result;
					}
				}
			}
			result = false;
			return result;
		}

		public async global::Cysharp.Threading.Tasks.UniTask StartFade(float targetVolume)
		{
			float time = global::UnityEngine.Time.time;
			float currentFrameTime = time;
			if (_isFading)
			{
				float fadeStartTime = _fadeStartTime;
				float epsilon = global::UnityEngine.Mathf.Epsilon;
				if (global::System.Math.Abs(time - fadeStartTime) < ((!(((!(global::System.Math.Abs(fadeStartTime) > global::System.Math.Abs(time))) ? global::System.Math.Abs(time) : global::System.Math.Abs(fadeStartTime)) * 1E-06f > epsilon * 8f)) ? (epsilon * 8f) : (((!(global::System.Math.Abs(fadeStartTime) > global::System.Math.Abs(time))) ? global::System.Math.Abs(time) : global::System.Math.Abs(fadeStartTime)) * 1E-06f)))
				{
					_targetVolume = targetVolume;
					return;
				}
			}
			global::System.Threading.CancellationTokenSource fadeCancellationTokenSource = _fadeCancellationTokenSource;
			if (fadeCancellationTokenSource != null)
			{
				fadeCancellationTokenSource.Cancel();
				await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => !_isFading);
			}
			global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeCreate(ref _fadeCancellationTokenSource);
			float fadeStartTime2 = currentFrameTime;
			_targetVolume = targetVolume;
			_fadeStartTime = fadeStartTime2;
			float currentBGMVolume = global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.GetCurrentBGMVolume();
			global::System.Threading.CancellationTokenSource fadeCancellationTokenSource2 = _fadeCancellationTokenSource;
			_currentVolume = currentBGMVolume;
			_isFading = true;
			await FadeBGM(fadeCancellationTokenSource2.Token).SuppressCancellationThrow();
		}

		private async global::Cysharp.Threading.Tasks.UniTask FadeBGM(global::System.Threading.CancellationToken cancellationToken)
		{
			try
			{
				float startVolume = _currentVolume;
				while (_isFading && !cancellationToken.IsCancellationRequested)
				{
					float time = global::UnityEngine.Time.time;
					float targetVolume = _targetVolume;
					float fadeStartTime = _fadeStartTime;
					float num = startVolume;
					MysekaiBGMManager mysekaiBGMManager = this;
					float num2 = targetVolume - num;
					float num8;
					if (!((time - fadeStartTime) * 0.5f < 0f))
					{
						float num3 = (time - fadeStartTime) * 0.5f;
						float num4 = 1f;
						float num5 = num3;
						uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num5);
						uint num7 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
						num8 = ((num5 == num4) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | num7)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num7 & 0x7FFFFFFF) > 2139095040 && (num7 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num7 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : ((!(num5 < num4)) ? num4 : num5))))));
					}
					else
					{
						num8 = 0f;
					}
					float num9 = 0f;
					float num10 = num8;
					uint num11 = (uint)global::System.BitConverter.SingleToInt32Bits(num10);
					uint num12 = (uint)global::System.BitConverter.SingleToInt32Bits(num9);
					float currentVolume;
					if (!(num + num2 * ((num10 == num9) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 & num12)) : (((num11 & 0x7FFFFFFF) > 2139095040 && (num11 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num12 & 0x7FFFFFFF) > 2139095040 && (num12 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num12 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : ((!(num10 > num9)) ? num9 : num10)))))) < 0f))
					{
						float num13 = targetVolume - num;
						float num19;
						if (!((time - fadeStartTime) * 0.5f < 0f))
						{
							float num14 = (time - fadeStartTime) * 0.5f;
							float num15 = 1f;
							float num16 = num14;
							uint num17 = (uint)global::System.BitConverter.SingleToInt32Bits(num16);
							uint num18 = (uint)global::System.BitConverter.SingleToInt32Bits(num15);
							num19 = ((num16 == num15) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 | num18)) : (((num17 & 0x7FFFFFFF) > 2139095040 && (num17 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 | 0x400000)) : (((num18 & 0x7FFFFFFF) > 2139095040 && (num18 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : (((num17 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 | 0x400000)) : (((num18 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : ((!(num16 < num15)) ? num15 : num16))))));
						}
						else
						{
							num19 = 0f;
						}
						float num20 = 0f;
						float num21 = num19;
						uint num22 = (uint)global::System.BitConverter.SingleToInt32Bits(num21);
						uint num23 = (uint)global::System.BitConverter.SingleToInt32Bits(num20);
						float num24 = num + num13 * ((num21 == num20) ? global::System.BitConverter.Int32BitsToSingle((int)(num22 & num23)) : (((num22 & 0x7FFFFFFF) > 2139095040 && (num22 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num22 | 0x400000)) : (((num23 & 0x7FFFFFFF) > 2139095040 && (num23 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num23 | 0x400000)) : (((num22 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num22 | 0x400000)) : (((num23 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num23 | 0x400000)) : ((!(num21 > num20)) ? num20 : num21))))));
						float num25 = 1f;
						float num26 = num24;
						uint num27 = (uint)global::System.BitConverter.SingleToInt32Bits(num26);
						uint num28 = (uint)global::System.BitConverter.SingleToInt32Bits(num25);
						currentVolume = ((num26 == num25) ? global::System.BitConverter.Int32BitsToSingle((int)(num27 | num28)) : (((num27 & 0x7FFFFFFF) > 2139095040 && (num27 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num27 | 0x400000)) : (((num28 & 0x7FFFFFFF) > 2139095040 && (num28 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num28 | 0x400000)) : (((num27 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num27 | 0x400000)) : (((num28 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num28 | 0x400000)) : ((!(num26 < num25)) ? num25 : num26))))));
					}
					else
					{
						currentVolume = 0f;
					}
					mysekaiBGMManager._currentVolume = currentVolume;
					global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.SetBGMVolume(_currentVolume);
					float currentVolume2 = _currentVolume;
					float targetVolume2 = _targetVolume;
					float epsilon = global::UnityEngine.Mathf.Epsilon;
					if (global::System.Math.Abs(targetVolume2 - currentVolume2) < ((!(((!(global::System.Math.Abs(currentVolume2) > global::System.Math.Abs(targetVolume2))) ? global::System.Math.Abs(targetVolume2) : global::System.Math.Abs(currentVolume2)) * 1E-06f > epsilon * 8f)) ? (epsilon * 8f) : (((!(global::System.Math.Abs(currentVolume2) > global::System.Math.Abs(targetVolume2))) ? global::System.Math.Abs(targetVolume2) : global::System.Math.Abs(currentVolume2)) * 1E-06f)))
					{
						_isFading = false;
					}
					await global::Cysharp.Threading.Tasks.UniTask.Yield(global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, cancellationToken);
				}
				if (!cancellationToken.IsCancellationRequested)
				{
					global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.SetBGMVolume(_targetVolume);
				}
			}
			finally
			{
				global::System.Threading.CancellationTokenSource fadeCancellationTokenSource = _fadeCancellationTokenSource;
				_isFading = false;
				if (fadeCancellationTokenSource != null)
				{
					fadeCancellationTokenSource.Dispose();
					_fadeCancellationTokenSource = null;
				}
			}
		}

		public async global::Cysharp.Threading.Tasks.UniTask PlayDefaultBGMAsync(int mysekaiSiteId, int phenomenaId, global::System.Threading.CancellationToken ct = default(global::System.Threading.CancellationToken))
		{
			if (phenomenaId == global::Sekai.ClientConfig.Mysekai.DeliveryPhenomenaId)
			{
				global::Sekai.ApiData.MasterMysekaiSiteBgm mysekaiSiteBgm = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiSiteBgm(mysekaiSiteId, global::Sekai.MysekaiPhenomenaBrightnessType.normal);
				if (mysekaiSiteBgm != null)
				{
					await PlayDefaultBGMAsync(global::Sekai.AssetBundleNames.GetBgmName(mysekaiSiteBgm.assetbundleName), mysekaiSiteBgm.cue, ct);
				}
				return;
			}
			global::Sekai.ApiData.MasterMysekaiPhenomena mysekaiPhenomena = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiPhenomena(phenomenaId);
			if (mysekaiPhenomena == null)
			{
				return;
			}
			if (mysekaiPhenomena.PhenomenaBrightnessType != global::Sekai.MysekaiPhenomenaBrightnessType.none)
			{
				global::Sekai.ApiData.MasterMysekaiSiteBgm mysekaiSiteBgm2 = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiSiteBgm(mysekaiSiteId, mysekaiPhenomena.PhenomenaBrightnessType);
				if (mysekaiSiteBgm2 != null)
				{
					await PlayDefaultBGMAsync(global::Sekai.AssetBundleNames.GetBgmName(mysekaiSiteBgm2.assetbundleName), mysekaiSiteBgm2.cue, ct);
				}
			}
			else
			{
				global::Sekai.ApiData.MasterMysekaiPhenomenaBgm mysekaiPhenomenaBgm = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiPhenomenaBgm(phenomenaId);
				if (mysekaiPhenomenaBgm != null)
				{
					await PlayDefaultBGMAsync(global::Sekai.AssetBundleNames.GetBgmName(mysekaiPhenomenaBgm.assetbundleName), mysekaiPhenomenaBgm.cue, ct);
				}
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask PlayDefaultBGMAsync(string assetBundleName, string bgmName, global::System.Threading.CancellationToken ct = default(global::System.Threading.CancellationToken))
		{
			_PlayingMusicPlaySettingSiteType = null;
			await LoadAndPlayAsync(assetBundleName, bgmName, isFadeLoop: false, 0f, ct);
		}

		public async global::Cysharp.Threading.Tasks.UniTask<bool> LoadAndPlayAsync(MysekaiMusicRecordModel musicRecordModel, bool isFadeLoop = false, global::System.Threading.CancellationToken ct = default(global::System.Threading.CancellationToken))
		{
			return await LoadAndPlayAsync(musicRecordModel.BGMResourceInfo.Item1, musicRecordModel.BGMResourceInfo.Item2, isFadeLoop, musicRecordModel.FillerSec, ct);
		}

		public async global::Cysharp.Threading.Tasks.UniTask<bool> LoadAndPlayAsync(string assetBundleName, string bgmName, bool isFadeLoop = false, float startTime = 0f, global::System.Threading.CancellationToken ct = default(global::System.Threading.CancellationToken))
		{
			bool result;
			if (await LoadBgmIfNeeded(assetBundleName, ct))
			{
				_bgmController.LoadAndPlayAsync(assetBundleName, bgmName, isFadeLoop, startTime, 1);
				result = true;
			}
			else
			{
				result = false;
			}
			return result;
		}

		private async global::Cysharp.Threading.Tasks.UniTask<bool> LoadBgmIfNeeded(string assetBundleName, global::System.Threading.CancellationToken ct = default(global::System.Threading.CancellationToken))
		{
			return !global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.CheckNeedsDownload(assetBundleName) || !(await global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.DownloadAssetBundleAsync(assetBundleName, showDLIndicator: false, ct).SuppressCancellationThrow()).Item1;
		}

		public void ResumeBGM()
		{
			_bgmController.ResumeBGM();
		}

		public void PauseBGM()
		{
			_bgmController.PauseBGM();
		}

		public void SetFadeTime(float fadeTime)
		{
			_bgmController.FadeTime = fadeTime;
		}

		public void Dispose()
		{
			global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose(ref _fadeCancellationTokenSource);
			_bgmController?.UnloadAll();
			_bgmController = null;
		}

		public override bool IsDontDestroy()
		{
			return false;
		}

		public bool IsPlayingBGM(string assetBundleName, string bgmName)
		{
			return _bgmController.IsPlayingBGM(assetBundleName, bgmName);
		}

		protected override void OnDestroy()
		{
			Dispose();
			base.OnDestroy();
		}
	}
}
