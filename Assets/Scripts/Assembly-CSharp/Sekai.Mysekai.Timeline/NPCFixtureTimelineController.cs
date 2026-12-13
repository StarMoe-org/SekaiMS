using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.ApiData;
using Sekai.Mysekai.Multi;
using UnityEngine;
using UnityEngine.AI;

namespace Sekai.Mysekai.Timeline
{
	public class NPCFixtureTimelineController : global::System.IDisposable
	{
		private const float EXIT_SEARCH_DISTANCE = 3f;

		private const float EXIT_HOLD_SECONDS = 1f;

		private const float EXIT_LOCATOR_POSITION_CHANGE_THRESHOLD = 0.05f;

		private const float EXIT_LOCATOR_ROTATION_CHANGE_THRESHOLD_DEGREES = 5f;

		private NPCFixtureTimelineView _view;

		private bool _skipTrackOffsetSanitize;

		private global::Sekai.Mysekai.FixtureController _targetFixture;

		private global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> _actionCharacters;

		private global::System.Collections.Generic.List<global::Sekai.Mysekai.Multi.FixtureNpcActionLocateData> _fixtureNpcActionLocateDataList;

		private readonly global::System.Collections.Generic.Dictionary<int, global::UnityEngine.Vector3> _beforeActionPositions = new global::System.Collections.Generic.Dictionary<int, global::UnityEngine.Vector3>();

		private global::UnityEngine.Transform _avatarRoot;

		private global::System.Action _onEndCallback;

		public bool IsInValid;

		public string ErrorMessage = "";

		public global::System.Collections.Generic.List<string> _loadSoundBundles;

		private global::Sekai.AssetBundleLoader _timelineAssetBundleLoader;

		private static readonly global::System.Collections.Concurrent.ConcurrentDictionary<string, global::System.Threading.SemaphoreSlim> _bundleLoadLocks = new global::System.Collections.Concurrent.ConcurrentDictionary<string, global::System.Threading.SemaphoreSlim>();

		private const float WALK_MOVE_MIN_DISTANCE = 0.15f;

		private const float POSITION_SNAP_EPSILON = 0.01f;

		public static readonly float WALK_MOVE_MAX_DISTANCE = 0.5f;

		private const float SLIDE_WALK_BLEND_SECONDS = 0.1f;

		public bool IsPlaying => _view.IsPlaying;

		public global::Sekai.Mysekai.MysekaiUniqueID FixtureUID => _targetFixture.UId;

		private static async global::Cysharp.Threading.Tasks.UniTask<global::Sekai.AssetBundleLoader> LoadTimelineBundleExclusiveAsync(string bundleName, global::System.Threading.CancellationToken ct)
		{
			global::Sekai.AssetBundleLoader assetBundleLoader;
			if (!string.IsNullOrEmpty(bundleName))
			{
				global::System.Threading.SemaphoreSlim bundleLock = _bundleLoadLocks.GetOrAdd(bundleName, (string _) => new global::System.Threading.SemaphoreSlim(1, 1));
				await bundleLock.WaitAsync(ct);
				try
				{
					assetBundleLoader = await global::Sekai.AssetBundleUtility.LoadOrDownloadAsync(bundleName, global::System.Threading.CancellationToken.None);
					if (ct.IsCancellationRequested && assetBundleLoader != null)
					{
						global::Sekai.AssetBundleUtility.UnloadAssetBundle(bundleName);
						assetBundleLoader = null;
					}
				}
				finally
				{
					bundleLock.Release();
				}
			}
			else
			{
				assetBundleLoader = null;
			}
			return assetBundleLoader;
		}

		public async global::Cysharp.Threading.Tasks.UniTask SetupAsync(string timelineAssetBundleName, string timelineFileName, global::Sekai.Mysekai.FixtureController fixture, global::System.Collections.Generic.ICollection<global::Sekai.Mysekai.NPCAvatarPresenter> characters, global::Sekai.Mysekai.NPCAvatarPresenter mainCharacter, global::System.Collections.Generic.List<global::Sekai.Mysekai.Multi.FixtureNpcActionLocateData> fixtureNpcActionLocateDataList, global::System.Action onEndCallback = null, global::System.Threading.CancellationToken ct = default(global::System.Threading.CancellationToken))
		{
			_actionCharacters = characters.ToList();
			_fixtureNpcActionLocateDataList = fixtureNpcActionLocateDataList;
			_avatarRoot = null;
			bool isCommonTimeline = characters.Count == 1;
			_actionCharacters = characters.ToList();
			_onEndCallback = onEndCallback;
			_targetFixture = fixture;
			fixture.FixtureTimelineDispose += Dispose;
			if (CanPlayFixtureTimeline(characters, fixture))
			{
				SetIsInFixtureTimeline(value: true);
				SetCharacterEnableTalk(characters, enable: false);
				foreach (global::Sekai.Mysekai.NPCAvatarPresenter character in characters)
				{
					character.SetIKEnabled(isOn: false);
				}
				CaptureBeforeActionPositions();
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Timeline.FixtureTimelineDataStore>.Instance.Add(mainCharacter, characters, this);
				try
				{
					UnloadExistingAssetBundle();
					_timelineAssetBundleLoader = await LoadTimelineBundleExclusiveAsync(timelineAssetBundleName, ct);
					global::Sekai.AssetBundleLoader timelineAssetBundleLoader = _timelineAssetBundleLoader;
					if (timelineAssetBundleLoader != null)
					{
						global::UnityEngine.GameObject gameObject = timelineAssetBundleLoader.LoadResource<global::UnityEngine.GameObject>(timelineFileName);
						if (gameObject == null)
						{
							IsInValid = true;
							Dispose();
							ErrorMessage = "家具反応がプレイできませんでした timelineAssetBundleName: " + timelineAssetBundleName + ", timelineFileName: " + timelineFileName + "\";";
						}
						else
						{
							SetUpView(gameObject, fixture, isCommonTimeline);
						}
					}
					else
					{
						IsInValid = true;
						Dispose();
						ErrorMessage = "家具反応がプレイできませんでした timelineAssetBundleName: " + timelineAssetBundleName;
					}
					return;
				}
				catch (global::System.Exception ex)
				{
					if (ex is object)
					{
						UnloadExistingAssetBundle();
						SetIsInFixtureTimeline(value: false);
						throw;
					}
					throw ex;
				}
			}
			IsInValid = true;
			Dispose();
			ErrorMessage = "家具反応がプレイできませんでした 他のキャラクターが使用している可能性があります";
		}

		public async global::Cysharp.Threading.Tasks.UniTask SetupWithoutNPCAsync(string timelineAssetBundleName, string timelineFileName, global::Sekai.Mysekai.FixtureController fixture, global::System.Action onEndCallback = null, global::System.Threading.CancellationToken ct = default(global::System.Threading.CancellationToken))
		{
			_onEndCallback = onEndCallback;
			_targetFixture = fixture;
			fixture.FixtureTimelineDispose += Dispose;
			try
			{
				UnloadExistingAssetBundle();
				_timelineAssetBundleLoader = await LoadTimelineBundleExclusiveAsync(timelineAssetBundleName, ct);
				global::Sekai.AssetBundleLoader timelineAssetBundleLoader = _timelineAssetBundleLoader;
				if (timelineAssetBundleLoader != null)
				{
					global::UnityEngine.GameObject gameObject = timelineAssetBundleLoader.LoadResource<global::UnityEngine.GameObject>(timelineFileName);
					if (gameObject == null)
					{
						IsInValid = true;
						ErrorMessage = "家具反応がプレイできませんでした timelineAssetBundleName: " + timelineAssetBundleName + ", timelineFileName: " + timelineFileName + "\";";
					}
					else
					{
						SetUpView(gameObject, fixture, isCommonTimeline: false);
					}
				}
				else
				{
					IsInValid = true;
					ErrorMessage = "家具反応がプレイできませんでした timelineAssetBundleName: " + timelineAssetBundleName;
				}
			}
			catch (global::System.Exception ex)
			{
				if (ex is object)
				{
					UnloadExistingAssetBundle();
					throw;
				}
				throw ex;
			}
		}

		private void UnloadExistingAssetBundle()
		{
			global::Sekai.AssetBundleLoader timelineAssetBundleLoader = _timelineAssetBundleLoader;
			if (timelineAssetBundleLoader != null)
			{
				global::Sekai.AssetBundleUtility.UnloadAssetBundle(timelineAssetBundleLoader.BundleName);
				_timelineAssetBundleLoader = null;
			}
		}

		private void LoadSound()
		{
			global::System.Collections.Generic.List<string> loadSoundBundles = _loadSoundBundles;
			if (loadSoundBundles == null)
			{
				return;
			}
			foreach (string item in loadSoundBundles)
			{
				bool flag = global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.LoadSoundBundleRefCount(item);
			}
		}

		private void DisposeSound()
		{
			global::System.Collections.Generic.List<string> loadSoundBundles = _loadSoundBundles;
			if (loadSoundBundles == null)
			{
				return;
			}
			foreach (string item in loadSoundBundles)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.UnloadSoundBundleRefCount(item);
			}
			global::System.Collections.Generic.List<string> loadSoundBundles2 = _loadSoundBundles;
			int count = loadSoundBundles2.Count;
			loadSoundBundles2.Clear();
		}

		private void OnErrorSetUp(global::System.Collections.Generic.ICollection<global::Sekai.Mysekai.NPCAvatarPresenter> characters)
		{
			Dispose();
		}

		private bool CanPlayFixtureTimeline(global::System.Collections.Generic.ICollection<global::Sekai.Mysekai.NPCAvatarPresenter> npcAvatarPresenters, global::Sekai.Mysekai.FixtureController fixtureController)
		{
			global::System.Collections.Generic.IEnumerator<global::Sekai.Mysekai.NPCAvatarPresenter> enumerator;
			global::System.Exception ex2;
			bool result;
			if (global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.IsOwner())
			{
				enumerator = npcAvatarPresenters.GetEnumerator();
				bool flag;
				try
				{
					do
					{
						flag = enumerator.MoveNext();
					}
					while (flag && fixtureController.IsBookCharacter(enumerator.Current.CharacterUnitId));
				}
				catch (global::System.Exception ex)
				{
					ex2 = ex;
					if (enumerator != null)
					{
						result = true;
						goto IL_0120;
					}
					result = true;
					goto IL_012f;
				}
				if (enumerator != null)
				{
					result = !flag;
					ex2 = null;
					goto IL_0120;
				}
				result = !flag;
				ex2 = null;
			}
			else
			{
				return true;
			}
			IL_012f:
			if (ex2 == null)
			{
				return result;
			}
			throw ex2;
			IL_0120:
			enumerator.Dispose();
			goto IL_012f;
		}

		private void SetUpView(global::UnityEngine.GameObject obj, global::Sekai.Mysekai.FixtureController fixture, bool isCommonTimeline)
		{
			_view = global::CP.GameObjectUtility.Instantiate(obj, _targetFixture.ViewObject.transform, isWorldSpace: false).GetComponent<NPCFixtureTimelineView>();
			_view.Setup();
			if (_skipTrackOffsetSanitize)
			{
				_view.SkipTrackOffsetSanitize();
			}
			bool flag = HasExitLocatorChange();
			NPCFixtureTimelineView view = _view;
			if (flag)
			{
				view.SkipEaseOutInject();
			}
			view.BindFixture((global::Sekai.Mysekai.FixtureView)fixture.CollisionObject);
			global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> actionCharacters = _actionCharacters;
			if (actionCharacters != null)
			{
				if (actionCharacters.Count >= 1)
				{
					BindNPCList(actionCharacters.ToArray(), isCommonTimeline);
					actionCharacters = _actionCharacters;
					if (actionCharacters == null)
					{
						goto IL_01bf;
					}
				}
				if (actionCharacters.Count > 1)
				{
					SetOnEnterLoopProcess();
				}
			}
			IL_01bf:
			_loadSoundBundles = _view.CollectSeBundle();
			LoadSound();
		}

		private bool HasExitLocatorRotationChange(global::Sekai.Mysekai.FixtureAttachPoint actionPoint)
		{
			if (!(actionPoint?.StartLoc == null))
			{
				if (actionPoint.EndLoc == null)
				{
					return false;
				}
				global::UnityEngine.Vector3 vector = actionPoint.StartLoc.transform.rotation.eulerAngles;
				global::UnityEngine.Vector3 vector2 = vector;
				global::UnityEngine.Vector3 vector3 = actionPoint.EndLoc.transform.rotation.eulerAngles;
				global::UnityEngine.Vector3 vector4 = vector3;
				float num6;
				if (!(vector4.y - vector2.y + (float)global::System.Math.Floor((vector4.y - vector2.y) / 360f) * -360f < 0f))
				{
					float num = vector4.y - vector2.y + (float)global::System.Math.Floor((vector4.y - vector2.y) / 360f) * -360f;
					float num2 = 360f;
					float num3 = num;
					uint num4 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
					uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num2);
					num6 = ((num3 == num2) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | num5)) : (((num4 & 0x7FFFFFFF) > 2139095040 && (num4 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : ((!(num3 < num2)) ? num2 : num3))))));
				}
				else
				{
					num6 = 0f;
				}
				float value;
				if (num6 > 180f)
				{
					float num12;
					if (!(vector4.y - vector2.y + (float)global::System.Math.Floor((vector4.y - vector2.y) / 360f) * -360f < 0f))
					{
						float num7 = vector4.y - vector2.y + (float)global::System.Math.Floor((vector4.y - vector2.y) / 360f) * -360f;
						float num8 = 360f;
						float num9 = num7;
						uint num10 = (uint)global::System.BitConverter.SingleToInt32Bits(num9);
						uint num11 = (uint)global::System.BitConverter.SingleToInt32Bits(num8);
						num12 = ((num9 == num8) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | num11)) : (((num10 & 0x7FFFFFFF) > 2139095040 && (num10 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040 && (num11 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : ((!(num9 < num8)) ? num8 : num9))))));
					}
					else
					{
						num12 = 0f;
					}
					value = num12 + -360f;
				}
				else if (!(vector4.y - vector2.y + (float)global::System.Math.Floor((vector4.y - vector2.y) / 360f) * -360f < 0f))
				{
					float num13 = vector4.y - vector2.y + (float)global::System.Math.Floor((vector4.y - vector2.y) / 360f) * -360f;
					float num14 = 360f;
					float num15 = num13;
					uint num16 = (uint)global::System.BitConverter.SingleToInt32Bits(num15);
					uint num17 = (uint)global::System.BitConverter.SingleToInt32Bits(num14);
					value = ((num15 == num14) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | num17)) : (((num16 & 0x7FFFFFFF) > 2139095040 && (num16 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | 0x400000)) : (((num17 & 0x7FFFFFFF) > 2139095040 && (num17 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 | 0x400000)) : (((num16 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | 0x400000)) : (((num17 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 | 0x400000)) : ((!(num15 < num14)) ? num14 : num15))))));
				}
				else
				{
					value = 0f;
				}
				return global::System.Math.Abs(value) >= 5f;
			}
			return false;
		}

		private bool HasExitLocatorChange()
		{
			global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> actionCharacters = _actionCharacters;
			if (actionCharacters == null)
			{
				return false;
			}
			if (_fixtureNpcActionLocateDataList != null)
			{
				global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter>.Enumerator enumerator = actionCharacters.GetEnumerator();
				bool flag;
				int num;
				while (true)
				{
					global::UnityEngine.Vector3 position;
					global::UnityEngine.Vector3 position2;
					try
					{
						if (enumerator.MoveNext())
						{
							if (!TryGetActionPoint(enumerator.Current.CharacterUnitId, out var actionPoint) || actionPoint.StartLoc == null || actionPoint.EndLoc == null)
							{
								continue;
							}
							if (HasExitLocatorRotationChange(actionPoint))
							{
								goto IL_0282;
							}
							position = actionPoint.StartLoc.transform.position;
							position2 = actionPoint.EndLoc.transform.position;
							goto IL_01e1;
						}
					}
					catch (global::System.Exception ex)
					{
						enumerator.Dispose();
						if (ex == null)
						{
							flag = false;
							num = 0;
							break;
						}
						throw;
					}
					flag = false;
					num = 8;
					IL_02b2:
					enumerator.Dispose();
					break;
					IL_01e1:
					if (!((float)global::System.Math.Sqrt((position.z - position2.z) * (position.z - position2.z) + ((position.x - position2.x) * (position.x - position2.x) + (position.y - position2.y) * (position.y - position2.y))) >= 0.05f))
					{
						continue;
					}
					IL_0282:
					flag = true;
					num = 7;
					goto IL_02b2;
				}
				return flag && num == 7;
			}
			return false;
		}

		private void SetOnEnterLoopProcess()
		{
			_view.SetOnEnterLoopProcess(OnPlayLoopBehaviour, OnEndLoopBehaviour);
		}

		private void OnPlayLoopBehaviour()
		{
			global::Sekai.Mysekai.NPCAvatarPresenter nPCAvatarPresenter = _actionCharacters.FirstOrDefault((global::Sekai.Mysekai.NPCAvatarPresenter npc) => npc.TalkData.IsSomeNpcFixtureAction);
			if (global::CP.GameObjectUtility.IsNull(nPCAvatarPresenter) || nPCAvatarPresenter.TalkData == null)
			{
				return;
			}
			global::Sekai.ApiData.MasterMysekaiCharacterTalkPreAction masterMysekaiCharacterTalkPreActionByTalkId = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiCharacterTalkPreActionByTalkId(nPCAvatarPresenter.TalkData.MasterMysekaiCharacterTalk.id);
			if (masterMysekaiCharacterTalkPreActionByTalkId != null)
			{
				int mysekaiCharacterTalkTweetId = masterMysekaiCharacterTalkPreActionByTalkId.mysekaiCharacterTalkTweetId;
				global::Sekai.ApiData.MasterMysekaiCharacterTalkTweet masterMysekaiCharacterTalkTweet = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiCharacterTalkTweet(mysekaiCharacterTalkTweetId);
				global::UnityEngine.GameObject gameObject = new global::UnityEngine.GameObject($"tweet_transform tweet_id{mysekaiCharacterTalkTweetId}");
				gameObject.transform.position = CalcCenterPos(_actionCharacters);
				global::Sekai.Mysekai.NPCTweetUtility.FlushLog();
				string text = string.Join(",", _actionCharacters.Select((global::Sekai.Mysekai.NPCAvatarPresenter c) => c.CharacterUnitId));
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(global::Sekai.Mysekai.MysekaiEventType.TweetUI, new global::Sekai.Mysekai.TweetHUDEvent(global::Sekai.Mysekai.MysekaiEventType.TweetUI, nPCAvatarPresenter.CharacterUnitId, masterMysekaiCharacterTalkTweet.text, state: true, gameObject.transform, nPCAvatarPresenter.CurrentSiteType));
			}
		}

		private void OnEndLoopBehaviour()
		{
			global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> actionCharacters = _actionCharacters;
			if (actionCharacters != null)
			{
				string text = string.Join(",", actionCharacters.Select((global::Sekai.Mysekai.NPCAvatarPresenter c) => c.CharacterUnitId));
			}
			DisposeTweet();
		}

		private void DisposeTweet()
		{
			global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> actionCharacters = _actionCharacters;
			if (actionCharacters == null || !actionCharacters.Any())
			{
				return;
			}
			foreach (global::Sekai.Mysekai.NPCAvatarPresenter actionCharacter in _actionCharacters)
			{
				if (actionCharacter == null)
				{
					break;
				}
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(global::Sekai.Mysekai.MysekaiEventType.TweetUI, new global::Sekai.Mysekai.TweetHUDEvent(global::Sekai.Mysekai.MysekaiEventType.TweetUI, actionCharacter.CharacterUnitId, "", state: false, null, actionCharacter.CurrentSiteType));
			}
		}

		private global::UnityEngine.Vector3 CalcCenterPos(global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> npcs)
		{
			float num = global::UnityEngine.Vector3.zero.x;
			float num2 = global::UnityEngine.Vector3.zero.y;
			float num3 = global::UnityEngine.Vector3.zero.z;
			foreach (global::Sekai.Mysekai.NPCAvatarPresenter npc in npcs)
			{
				global::UnityEngine.Vector3 position = npc.HipTransform.position;
				float num4 = num + position.x;
				float num5 = num2 + position.y;
				num3 += position.z;
				num2 = num5;
				num = num4;
			}
			int count = npcs.Count;
			return new global::UnityEngine.Vector3
			{
				x = num / (float)count,
				y = num2 / (float)count,
				z = num3 / (float)count
			};
		}

		private async global::Cysharp.Threading.Tasks.UniTask RotateTargetAsync(global::UnityEngine.Vector3 position, global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> actionCharacters)
		{
			global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter>.Enumerator enumerator = actionCharacters.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					await ((global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter>.Enumerator)enumerator).Current.DoLookAtAsync(position, 1f);
				}
			}
			finally
			{
				enumerator.Dispose();
			}
		}

		private void RotateTarget(global::UnityEngine.Vector3 position, global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> actionCharacter)
		{
			foreach (global::Sekai.Mysekai.NPCAvatarPresenter item in actionCharacter)
			{
				item.LookAt(position);
			}
		}

		private void AlignCharactersToActionPointRotation()
		{
			foreach (global::Sekai.Mysekai.NPCAvatarPresenter actionCharacter in _actionCharacters)
			{
				if (TryGetActionPointStartLocY(actionCharacter, out var startLocY))
				{
					global::UnityEngine.Transform viewTransform = actionCharacter.GetViewTransform();
					if (viewTransform is not null)
					{
						global::UnityEngine.Vector3 vector = viewTransform.rotation.eulerAngles;
						global::UnityEngine.Vector3 vector2 = vector;
					}
					actionCharacter.ClearFixtureActionEndFacing();
					actionCharacter.KillRotationTween();
					actionCharacter.SetLocalRotation(global::UnityEngine.Quaternion.Euler(0f, startLocY, 0f));
				}
			}
		}

		private bool TryGetActionPoint(int characterUnitId, out global::Sekai.Mysekai.FixtureAttachPoint actionPoint)
		{
			actionPoint = null;
			if (_targetFixture != null)
			{
				global::System.Collections.Generic.List<global::Sekai.Mysekai.Multi.FixtureNpcActionLocateData> fixtureNpcActionLocateDataList = _fixtureNpcActionLocateDataList;
				if (fixtureNpcActionLocateDataList == null)
				{
					return false;
				}
				int num = 0;
				global::Sekai.Mysekai.Multi.FixtureNpcActionLocateData fixtureNpcActionLocateData;
				while (true)
				{
					if (num >= fixtureNpcActionLocateDataList.Count)
					{
						return false;
					}
					fixtureNpcActionLocateData = fixtureNpcActionLocateDataList[num];
					if (fixtureNpcActionLocateData.gameCharacterUnitId == characterUnitId)
					{
						break;
					}
					fixtureNpcActionLocateDataList = _fixtureNpcActionLocateDataList;
					num++;
				}
				if ((uint)fixtureNpcActionLocateData.index >> 31 << 31 != 0)
				{
					return false;
				}
				if (_targetFixture.ActionPoints.Count <= fixtureNpcActionLocateData.index)
				{
					return false;
				}
				actionPoint = _targetFixture.ActionPoints[fixtureNpcActionLocateData.index];
				return actionPoint != null;
			}
			return false;
		}

		private bool TryGetActionPointStartLocY(global::Sekai.Mysekai.NPCAvatarPresenter character, out float startLocY)
		{
			startLocY = 0f;
			if (TryGetActionPoint(character.CharacterUnitId, out var actionPoint))
			{
				if (actionPoint.StartLoc == null)
				{
					return false;
				}
				global::UnityEngine.Vector3 vector = actionPoint.StartLoc.transform.rotation.eulerAngles;
				startLocY = vector.y;
				return true;
			}
			return false;
		}

		private void LogCharactersFacing(string stage)
		{
			foreach (global::Sekai.Mysekai.NPCAvatarPresenter actionCharacter in _actionCharacters)
			{
				bool flag = actionCharacter.GetViewTransform() == null;
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask PlayTimelineAsync(float timeoutTime, global::System.Threading.CancellationToken ct, bool startedFixtureTimelineOccured = false)
		{
			if (_view == null)
			{
				global::CP.LogUtility.LogError("タイムラインが存在しませんでした");
			}
			else
			{
				await _view.PlayAsyncForNPC(timeoutTime, _actionCharacters, ct);
			}
		}

		public async global::Cysharp.Threading.Tasks.UniTask MoveAndPlayTimelineAsync(float timeoutTime, bool startedFixtureTimelineOccured, global::System.Threading.CancellationToken ct)
		{
			bool isSetUsing = false;
			try
			{
				global::System.Collections.Generic.List<int> characterIds = _actionCharacters.Select((global::Sekai.Mysekai.NPCAvatarPresenter character) => character.CharacterUnitId).ToList();
				isSetUsing = IsUsingActionSlot(_targetFixture, _actionCharacters, _fixtureNpcActionLocateDataList);
				bool flag = _targetFixture.IsOtherCharacterUsing(characterIds);
				bool flag2 = isSetUsing;
				if (flag2 | flag)
				{
					if (!flag2)
					{
						ReleaseActionSlot();
					}
					global::Sekai.Mysekai.NPCAvatarPresenter nPCAvatarPresenter = _actionCharacters.First();
					this.SendFixtureTimelineCancel(nPCAvatarPresenter.CharacterUnitId);
					ForceUpdateObjectiveCharacters(_actionCharacters);
					Dispose();
					return;
				}
				SetActionSlot(_targetFixture, _actionCharacters, _fixtureNpcActionLocateDataList, flag: true);
				SetEnableNavMeshAgent(state: false, _actionCharacters);
				_avatarRoot = null;
				SetActionCharacterIKEnable(enable: false);
				await MoveCharactersToStartLocAsync(ct);
				SetActionCharactersNormalIdleMotion();
				AlignCharactersToActionPointRotation();
				SetStartLocPosition(_targetFixture, _actionCharacters, _fixtureNpcActionLocateDataList);
				LogCharactersFacing(null);
				await PlayTimelineAsync(timeoutTime, ct, startedFixtureTimelineOccured);
				LogCharactersFacing(null);
				RepinActionCharactersIdleMotionAsync().Forget();
				ChangeStateNPCs(_actionCharacters, global::Sekai.Mysekai.NPCActionStateType.FixtureActionIdle);
				SetParentBefore(_actionCharacters, _avatarRoot);
				this.SetEndLocPosition(_targetFixture, _actionCharacters, _fixtureNpcActionLocateDataList);
				await global::Cysharp.Threading.Tasks.UniTask.Delay(global::System.TimeSpan.FromSeconds(1.0), ignoreTimeScale: false, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, ct);
				await MoveToBeforePositionAsync(ct);
				SetEnableNavMeshAgent(state: true, _actionCharacters);
				if (!isSetUsing)
				{
					ReleaseActionSlot();
				}
				ForceUpdateObjectiveCharacters(_actionCharacters);
				Dispose();
				if (global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.ExistsInstance && global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room != null)
				{
					global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room.SendNPCFixtureTimelineLoopEndOccuredMessage(_actionCharacters.First().CharacterUnitId);
				}
			}
			catch (global::System.Exception ex)
			{
				if (ex is global::System.OperationCanceledException)
				{
					if (!isSetUsing)
					{
						ReleaseActionSlot();
					}
					global::Sekai.Mysekai.NPCAvatarPresenter nPCAvatarPresenter2 = _actionCharacters.First();
					this.SendFixtureTimelineCancel(nPCAvatarPresenter2.CharacterUnitId);
					ForceUpdateObjectiveCharacters(_actionCharacters);
					Dispose();
					return;
				}
				throw ex;
			}
		}

		private void SetActionCharactersNormalIdleMotion()
		{
			foreach (global::Sekai.Mysekai.NPCAvatarPresenter actionCharacter in _actionCharacters)
			{
				actionCharacter.ChangeAnimation("mov_cw_normal_idle001", hasExitTime: false, 0.5f, 1f, playEndAnimation: false).Forget();
			}
		}

		private void RepinActionCharactersIdleMotion()
		{
			RepinActionCharactersIdleMotionAsync().Forget();
		}

		private async global::Cysharp.Threading.Tasks.UniTask RepinActionCharactersIdleMotionAsync()
		{
			RepinActionCharactersIdleMotionOnce();
			await global::Cysharp.Threading.Tasks.UniTask.Yield();
			RepinActionCharactersIdleMotionOnce();
		}

		private void RepinActionCharactersIdleMotionOnce()
		{
			foreach (global::Sekai.Mysekai.NPCAvatarPresenter actionCharacter in _actionCharacters)
			{
				actionCharacter.RepinIdleMotion();
			}
		}

		private void SetActionCharacterIKEnable(bool enable)
		{
			foreach (global::Sekai.Mysekai.NPCAvatarPresenter actionCharacter in _actionCharacters)
			{
				actionCharacter.SetIKEnabled(enable);
			}
		}

		private void SendFixtureTimelineCancel(int characterUnitId)
		{
			if (global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.ExistsInstance && global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room != null)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room.SendTimelineFixtureCancel(characterUnitId);
			}
		}

		private void ReleaseActionSlot()
		{
			if (global::CP.GameObjectUtility.IsNull(_targetFixture.ViewObject))
			{
				return;
			}
			SetActionSlot(_targetFixture, _actionCharacters, _fixtureNpcActionLocateDataList, flag: false);
			foreach (global::Sekai.Mysekai.NPCAvatarPresenter actionCharacter in _actionCharacters)
			{
				global::Sekai.Mysekai.NPCAvatarPresenter character = actionCharacter;
				if (character.TalkData != null && character.TalkData.FixtureNpcActionLocateDataList != null)
				{
					global::Sekai.Mysekai.Multi.FixtureNpcActionLocateData fixtureNpcActionLocateData = character.TalkData.FixtureNpcActionLocateDataList.FirstOrDefault((global::Sekai.Mysekai.Multi.FixtureNpcActionLocateData actionPoint) => character.CharacterUnitId == actionPoint.gameCharacterUnitId);
					if (fixtureNpcActionLocateData.gameCharacterUnitId != 0)
					{
						global::Sekai.Mysekai.NPCAvatarPresenter nPCAvatarPresenter = character;
						_targetFixture.SetActionPointUsingState(nPCAvatarPresenter.CharacterUnitId, fixtureNpcActionLocateData.index, isUsing: false);
					}
				}
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask MoveCharactersToStartLocAsync(global::System.Threading.CancellationToken ct)
		{
			global::System.Collections.Generic.List<global::Cysharp.Threading.Tasks.UniTask> list = new global::System.Collections.Generic.List<global::Cysharp.Threading.Tasks.UniTask>();
			foreach (global::Sekai.Mysekai.NPCAvatarPresenter actionCharacter in _actionCharacters)
			{
				if (!TryGetWalkSpeed(actionCharacter, out var walkSpeed) || !TryGetActionPoint(actionCharacter.CharacterUnitId, out var actionPoint) || actionPoint.StartLoc == null)
				{
					continue;
				}
				global::UnityEngine.Transform viewTransform = actionCharacter.GetViewTransform();
				if (viewTransform == null)
				{
					continue;
				}
				global::UnityEngine.Vector3 position = viewTransform.position;
				global::UnityEngine.Vector3 position2 = actionPoint.StartLoc.transform.position;
				if ((float)global::System.Math.Sqrt((position.z - position2.z) * (position.z - position2.z) + ((position.y - position.y) * (position.y - position.y) + (position.x - position2.x) * (position.x - position2.x))) < 0.01f)
				{
					continue;
				}
				float wALK_MOVE_MAX_DISTANCE = WALK_MOVE_MAX_DISTANCE;
				if (!((float)global::System.Math.Sqrt((position.z - position2.z) * (position.z - position2.z) + ((position.y - position.y) * (position.y - position.y) + (position.x - position2.x) * (position.x - position2.x))) > wALK_MOVE_MAX_DISTANCE))
				{
					if ((float)global::System.Math.Sqrt((position.z - position2.z) * (position.z - position2.z) + ((position.y - position.y) * (position.y - position.y) + (position.x - position2.x) * (position.x - position2.x))) < 0.15f)
					{
						list.Add(SlideToPositionAsync(actionCharacter, new global::UnityEngine.Vector3
						{
							x = position2.x,
							y = position.y,
							z = position2.z
						}, walkSpeed, ct));
						continue;
					}
					global::UnityEngine.Vector3 vector = actionPoint.StartLoc.transform.rotation.eulerAngles;
					global::UnityEngine.Vector3 vector2 = vector;
					list.Add(global::Sekai.Mysekai.NPCAvatarMoveExecutor.NoUseNavmeshMoveAsync(targetRotation: global::UnityEngine.Quaternion.Euler(0f, vector2.y, 0f), ct: ct, npc: actionCharacter, targetPosition: new global::UnityEngine.Vector3
					{
						x = position2.x,
						y = position.y,
						z = position2.z
					}, speed: walkSpeed, alignRotationInstantly: true));
				}
			}
			if (list.Count >= 1)
			{
				await global::Cysharp.Threading.Tasks.UniTask.WhenAll(list);
			}
		}

		private static bool TryGetWalkSpeed(global::Sekai.Mysekai.NPCAvatarPresenter npc, out float walkSpeed)
		{
			walkSpeed = 0f;
			global::Sekai.ApiData.MasterMysekaiCharacterTalkMotion masterMysekaiCharacterTalkMotion = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiCharacterTalkMotion(npc.CharacterUnitId);
			if (masterMysekaiCharacterTalkMotion != null)
			{
				walkSpeed = masterMysekaiCharacterTalkMotion.NavMeshWalkSpeed;
			}
			else
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MasterMysekaiCharacterTalkMotionが存在しませんでした CharacterUnitId: {npc.CharacterUnitId}");
			}
			return masterMysekaiCharacterTalkMotion != null;
		}

		private static async global::Cysharp.Threading.Tasks.UniTask SlideToPositionAsync(global::Sekai.Mysekai.NPCAvatarPresenter npc, global::UnityEngine.Vector3 targetPosition, float speed, global::System.Threading.CancellationToken ct)
		{
			if (speed <= 0f)
			{
				return;
			}
			npc.SetupMoveNonNavMesh(global::Sekai.Mysekai.NPCAvatarMoveSpeedType.Walk);
			npc.ChangeAnimation(npc.GetCurrentMoveTypeMotionName(), hasExitTime: true, 0.1f, 1f, playEndAnimation: false).Forget();
			global::UnityEngine.Transform view = npc.GetViewTransform();
			float num;
			float num2;
			float num3;
			float y;
			float num4;
			float num5;
			if (view != null)
			{
				global::UnityEngine.Vector3 position = view.position;
				num = targetPosition.x;
				num2 = targetPosition.y;
				num3 = targetPosition.z;
				float z = position.z;
				float x = position.x;
				y = position.y;
				num4 = x;
				num5 = z;
			}
			else
			{
				num4 = targetPosition.x;
				y = targetPosition.y;
				num5 = targetPosition.z;
				num3 = num5;
				num = num4;
				num2 = y;
			}
			float timeoutSeconds = (float)global::System.Math.Sqrt((num5 - num3) * (num5 - num3) + ((num4 - num) * (num4 - num) + (y - num2) * (y - num2))) / speed + 1f;
			float elapsedSeconds = 0f;
			global::UnityEngine.Vector3 position3;
			while (true)
			{
				if (!(view != null) || !(elapsedSeconds < timeoutSeconds))
				{
					return;
				}
				global::UnityEngine.Vector3 position2 = view.position;
				float num6 = targetPosition.x;
				float num7 = targetPosition.y;
				float num8 = targetPosition.z;
				float deltaTime = global::UnityEngine.Time.deltaTime;
				if ((num8 - position2.z) * (num8 - position2.z) + ((num6 - position2.x) * (num6 - position2.x) + (num7 - position2.y) * (num7 - position2.y)) != 0f && (!(speed * deltaTime >= 0f) || !((num8 - position2.z) * (num8 - position2.z) + ((num6 - position2.x) * (num6 - position2.x) + (num7 - position2.y) * (num7 - position2.y)) <= speed * deltaTime * (speed * deltaTime))))
				{
					float num9 = position2.x + speed * deltaTime * ((num6 - position2.x) / (float)global::System.Math.Sqrt((num8 - position2.z) * (num8 - position2.z) + ((num6 - position2.x) * (num6 - position2.x) + (num7 - position2.y) * (num7 - position2.y))));
					float num10 = position2.y + speed * deltaTime * ((num7 - position2.y) / (float)global::System.Math.Sqrt((num8 - position2.z) * (num8 - position2.z) + ((num6 - position2.x) * (num6 - position2.x) + (num7 - position2.y) * (num7 - position2.y))));
					num8 = position2.z + speed * deltaTime * ((num8 - position2.z) / (float)global::System.Math.Sqrt((num8 - position2.z) * (num8 - position2.z) + ((num6 - position2.x) * (num6 - position2.x) + (num7 - position2.y) * (num7 - position2.y))));
					num7 = num10;
					num6 = num9;
				}
				view.position = new global::UnityEngine.Vector3
				{
					x = num6,
					y = num7,
					z = num8
				};
				float x2 = targetPosition.x;
				position3 = targetPosition;
				float y2 = targetPosition.y;
				float z2 = targetPosition.z;
				if ((num6 - x2) * (num6 - x2) + (num7 - y2) * (num7 - y2) + (num8 - z2) * (num8 - z2) < 0.0001f)
				{
					break;
				}
				await global::Cysharp.Threading.Tasks.UniTask.Yield(ct);
				elapsedSeconds += global::UnityEngine.Time.deltaTime;
			}
			view.position = position3;
		}

		private static async global::Cysharp.Threading.Tasks.UniTask SlideToPositionAndReturnToIdleAsync(global::Sekai.Mysekai.NPCAvatarPresenter npc, global::UnityEngine.Vector3 targetPosition, float speed, global::System.Threading.CancellationToken ct)
		{
			await SlideToPositionAsync(npc, targetPosition, speed, ct);
			npc.ChangeAnimation(npc.GetIdleMotionName(), hasExitTime: true, 0.5f, 1f, playEndAnimation: false).Forget();
		}

		private void CaptureBeforeActionPositions()
		{
			_beforeActionPositions.Clear();
			foreach (global::Sekai.Mysekai.NPCAvatarPresenter actionCharacter in _actionCharacters)
			{
				global::UnityEngine.Transform viewTransform = actionCharacter.GetViewTransform();
				if (!(viewTransform == null))
				{
					global::UnityEngine.Vector3 position = viewTransform.position;
					if (global::UnityEngine.AI.NavMesh.SamplePosition(position, out var hit, 2f, -1))
					{
						position = ((global::UnityEngine.AI.NavMeshHit)hit).position;
					}
					_beforeActionPositions[actionCharacter.CharacterUnitId] = position;
				}
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask MoveToBeforePositionAsync(global::System.Threading.CancellationToken ct)
		{
			global::System.Collections.Generic.List<global::Cysharp.Threading.Tasks.UniTask> list = new global::System.Collections.Generic.List<global::Cysharp.Threading.Tasks.UniTask>();
			foreach (global::Sekai.Mysekai.NPCAvatarPresenter actionCharacter in _actionCharacters)
			{
				if (!TryGetWalkSpeed(actionCharacter, out var walkSpeed))
				{
					continue;
				}
				global::UnityEngine.Vector3 vector;
				float num;
				float num2;
				float num3;
				if (_beforeActionPositions.TryGetValue(actionCharacter.CharacterUnitId, out var value))
				{
					float z = value.z;
					float x = value.x;
					float y = value.y;
					vector = value;
					num = y;
					num2 = x;
					num3 = z;
				}
				else
				{
					if (!TryGetActionPoint(actionCharacter.CharacterUnitId, out var actionPoint) || actionPoint.EndLoc == null)
					{
						continue;
					}
					vector = actionPoint.EndLoc.transform.position;
					if (!global::UnityEngine.AI.NavMesh.SamplePosition(vector, out var hit, 2f, -1))
					{
						float z2 = vector.z;
						float x2 = vector.x;
						num = vector.y;
						num2 = x2;
						num3 = z2;
					}
					else
					{
						vector = ((global::UnityEngine.AI.NavMeshHit)hit).position;
						float z3 = vector.z;
						float x3 = vector.x;
						num = vector.y;
						num2 = x3;
						num3 = z3;
					}
				}
				global::UnityEngine.Transform viewTransform = actionCharacter.GetViewTransform();
				if (viewTransform == null)
				{
					continue;
				}
				global::UnityEngine.Vector3 position = viewTransform.position;
				if (!((float)global::System.Math.Sqrt((position.z - num3) * (position.z - num3) + ((position.x - num2) * (position.x - num2) + (position.y - num) * (position.y - num))) < 0.01f))
				{
					if ((float)global::System.Math.Sqrt((position.z - num3) * (position.z - num3) + ((position.x - num2) * (position.x - num2) + (position.y - num) * (position.y - num))) < 0.15f)
					{
						list.Add(SlideToPositionAndReturnToIdleAsync(actionCharacter, vector, walkSpeed, ct));
						continue;
					}
					list.Add(global::Sekai.Mysekai.NPCAvatarMoveExecutor.NoUseNavmeshMoveAsync(targetRotation: (!((num2 - position.x) * (num2 - position.x) + 0f + (num3 - position.z) * (num3 - position.z) > 0.0001f)) ? viewTransform.rotation : global::UnityEngine.Quaternion.LookRotation(new global::UnityEngine.Vector3
					{
						x = num2 - position.x,
						z = num3 - position.z
					}), npc: actionCharacter, targetPosition: vector, speed: walkSpeed, ct: ct, alignRotationInstantly: true));
				}
			}
			if (list.Count >= 1)
			{
				await global::Cysharp.Threading.Tasks.UniTask.WhenAll(list);
			}
		}

		public void SkipTrackOffsetSanitize()
		{
			NPCFixtureTimelineView view = _view;
			_skipTrackOffsetSanitize = true;
			view?.SkipTrackOffsetSanitize();
		}

		public async global::Cysharp.Threading.Tasks.UniTask SetAndPlayTimelineAsync(float timeoutTime, global::System.Threading.CancellationToken ct)
		{
			try
			{
				SetActionSlot(_targetFixture, _actionCharacters, _fixtureNpcActionLocateDataList, flag: true);
				AlignCharactersToActionPointRotation();
				SetEnableNavMeshAgent(state: false, _actionCharacters);
				_avatarRoot = null;
				SetStartLocPosition(_targetFixture, _actionCharacters, _fixtureNpcActionLocateDataList);
				_actionCharacters.ForEach((global::Sekai.Mysekai.NPCAvatarPresenter npc) =>
				{
					npc.Show();
				});
				LogCharactersFacing(null);
				await PlayTimelineAsync(timeoutTime, ct);
				LogCharactersFacing(null);
				RepinActionCharactersIdleMotionAsync().Forget();
				ChangeStateNPCs(_actionCharacters, global::Sekai.Mysekai.NPCActionStateType.FixtureActionIdle);
				SetParentBefore(_actionCharacters, _avatarRoot);
				SetEnableNavMeshAgent(state: true, _actionCharacters);
				this.SetEndLocPosition(_targetFixture, _actionCharacters, _fixtureNpcActionLocateDataList);
				await global::Cysharp.Threading.Tasks.UniTask.Delay(global::System.TimeSpan.FromSeconds(1.0), ignoreTimeScale: false, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, ct);
			}
			catch (global::System.Exception ex)
			{
				if (ex is global::System.OperationCanceledException)
				{
					return;
				}
				throw ex;
			}
			finally
			{
				SetActionSlot(_targetFixture, _actionCharacters, _fixtureNpcActionLocateDataList, flag: false);
				ForceUpdateObjectiveCharacters(_actionCharacters);
				Dispose();
			}
		}

		public async global::Cysharp.Threading.Tasks.UniTask SetAndPlayTimelineWithoutNPCAsync(float timeoutTime, global::System.Threading.CancellationToken ct)
		{
			try
			{
				await PlayTimelineAsync(timeoutTime, ct);
			}
			catch (global::System.Exception ex)
			{
				if (ex is global::System.OperationCanceledException)
				{
					return;
				}
				throw ex;
			}
			finally
			{
				Dispose();
			}
		}

		private void SetEndLocPosition(global::Sekai.Mysekai.FixtureController targetFixture, global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> actionCharacters, global::System.Collections.Generic.List<global::Sekai.Mysekai.Multi.FixtureNpcActionLocateData> fixtureNpcActionLocateDataList)
		{
			foreach (global::Sekai.Mysekai.NPCAvatarPresenter actionCharacter in actionCharacters)
			{
				global::Sekai.Mysekai.NPCAvatarPresenter character = actionCharacter;
				global::Sekai.Mysekai.Multi.FixtureNpcActionLocateData fixtureNpcActionLocateData = fixtureNpcActionLocateDataList.Find((global::Sekai.Mysekai.Multi.FixtureNpcActionLocateData fixtureNpcActionLocateData2) => character.CharacterUnitId == fixtureNpcActionLocateData2.gameCharacterUnitId);
				global::Sekai.Mysekai.FixtureAttachPoint fixtureAttachPoint = targetFixture.ActionPoints[fixtureNpcActionLocateData.index];
				global::UnityEngine.GameObject endLoc = fixtureAttachPoint.EndLoc;
				character.ForceSetPosition(endLoc.transform.position);
				DetectTeleportWarningLog(null, character, fixtureAttachPoint);
				character.KillRotationTween();
				if (character.TryConsumeFixtureActionEndFacing(out var facingY) && HasExitLocatorRotationChange(fixtureAttachPoint))
				{
					character.SetLocalRotation(global::UnityEngine.Quaternion.Euler(0f, facingY, 0f));
				}
				else
				{
					global::UnityEngine.GameObject endLoc2 = fixtureAttachPoint.EndLoc;
					character.SetLocalRotation(endLoc2.transform.rotation);
				}
				character.ResetMagicaBoneCloth();
			}
		}

		private static void DetectTeleportWarningLog(global::Sekai.Mysekai.FixtureController targetFixture, global::Sekai.Mysekai.NPCAvatarPresenter character, global::Sekai.Mysekai.FixtureAttachPoint targetPoint)
		{
			global::UnityEngine.Vector3 position = character.HipTransform.position;
			global::UnityEngine.Vector3 position2 = targetPoint.EndLoc.transform.position;
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::System.Math).TypeHandle);
		}

		public void StopTimeline()
		{
			if (!(_view == null))
			{
				_view.Stop();
			}
		}

		private bool IsUsingActionSlot(global::Sekai.Mysekai.FixtureController fixtureController, global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> actionCharacters, global::System.Collections.Generic.List<global::Sekai.Mysekai.Multi.FixtureNpcActionLocateData> fixtureNpcActionLocateDataList)
		{
			using (global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter>.Enumerator enumerator = _actionCharacters.GetEnumerator())
			{
				while (true)
				{
					if (!enumerator.MoveNext())
					{
						return false;
					}
					global::Sekai.Mysekai.NPCAvatarPresenter current = enumerator.Current;
					global::Sekai.Mysekai.NPCAvatarPresenter character = current;
					global::Sekai.Mysekai.NPCAvatarPresenter nPCAvatarPresenter = character;
					if (nPCAvatarPresenter == null || nPCAvatarPresenter.TalkData == null)
					{
						continue;
					}
					global::Sekai.Mysekai.FixtureAttachPoint fixtureAttachPoint = fixtureController.ActionPoints.FirstOrDefault((global::Sekai.Mysekai.FixtureAttachPoint point) =>
					{
						if (point.StartLoc != null)
						{
							global::UnityEngine.Vector3 position = point.StartLoc.transform.position;
							global::UnityEngine.Vector3 position2 = point.StartLoc.transform.position;
							global::Sekai.Mysekai.NPCAvatarAITalkData talkData = character.TalkData;
							global::Sekai.Mysekai.NPCAvatarPresenter nPCAvatarPresenter3 = character;
							float x = talkData.TargetPosition.x;
							float z = nPCAvatarPresenter3.TalkData.TargetPosition.z;
							return (position.x - x) * (position.x - x) + 0f + (position2.z - z) * (position2.z - z) < 9.9999994E-11f;
						}
						return false;
					});
					if (fixtureAttachPoint != null)
					{
						global::Sekai.Mysekai.NPCAvatarPresenter nPCAvatarPresenter2 = character;
						if (nPCAvatarPresenter2 == null)
						{
							throw new global::System.NullReferenceException();
						}
						int characterId = fixtureAttachPoint.CharacterId;
						if (characterId != 0 && characterId != nPCAvatarPresenter2.CharacterUnitId)
						{
							break;
						}
					}
				}
			}
			global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter>.Enumerator enumerator2 = actionCharacters.GetEnumerator();
			bool flag;
			int num;
			while (true)
			{
				bool flag2;
				try
				{
					flag = enumerator2.MoveNext();
					if (flag)
					{
						global::Sekai.Mysekai.NPCAvatarPresenter character2 = enumerator2.Current;
						flag2 = fixtureController.IsUsingActionSlotFromLocateIndex(fixtureNpcActionLocateDataList.Find((global::Sekai.Mysekai.Multi.FixtureNpcActionLocateData data) => character2.CharacterUnitId == data.gameCharacterUnitId).index);
						goto IL_0274;
					}
				}
				catch (global::System.Exception ex)
				{
					global::System.Exception ex2 = ex;
					enumerator2.Dispose();
					if (ex2 != null)
					{
						throw ex2;
					}
					flag = false;
					num = 0;
					break;
				}
				num = 9;
				IL_02aa:
				enumerator2.Dispose();
				break;
				IL_0274:
				if (!flag2)
				{
					continue;
				}
				num = 8;
				goto IL_02aa;
			}
			return flag && num == 8;
		}

		private void SetActionSlot(global::Sekai.Mysekai.FixtureController fixtureController, global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> actionCharacters, global::System.Collections.Generic.List<global::Sekai.Mysekai.Multi.FixtureNpcActionLocateData> fixtureNpcActionLocateDataList, bool flag)
		{
			foreach (global::Sekai.Mysekai.NPCAvatarPresenter actionCharacter in actionCharacters)
			{
				global::Sekai.Mysekai.NPCAvatarPresenter character = actionCharacter;
				fixtureController.SetActionSlotFromLocateIndex(fixtureNpcActionLocateDataList.Find((global::Sekai.Mysekai.Multi.FixtureNpcActionLocateData data) => character.CharacterUnitId == data.gameCharacterUnitId).index, flag);
			}
		}

		private bool IsUsingActionSlot(global::Sekai.Mysekai.FixtureController fixtureController, int locateIndex)
		{
			return fixtureController.IsUsingActionSlotFromLocateIndex(locateIndex);
		}

		private void SetActionSlot(global::Sekai.Mysekai.FixtureController fixtureController, int locateIndex, bool flag)
		{
			fixtureController.SetActionSlotFromLocateIndex(locateIndex, flag);
		}

		private void SetStartLocPosition(global::Sekai.Mysekai.FixtureController fixtureController, global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> actionCharacters, global::System.Collections.Generic.List<global::Sekai.Mysekai.Multi.FixtureNpcActionLocateData> fixtureNpcActionLocateDataList)
		{
			global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> list = actionCharacters;
			int i = 0;
			int num = 0;
			while (num < list.Count)
			{
				global::Sekai.Mysekai.Multi.FixtureNpcActionLocateData fixtureNpcActionLocateData = fixtureNpcActionLocateDataList.Find((global::Sekai.Mysekai.Multi.FixtureNpcActionLocateData fixtureNpcActionLocateData2) => actionCharacters[i].CharacterUnitId == fixtureNpcActionLocateData2.gameCharacterUnitId);
				global::Sekai.Mysekai.FixtureAttachPoint fixtureAttachPoint = fixtureController.ActionPoints[fixtureNpcActionLocateData.index];
				global::UnityEngine.Vector3 position = fixtureAttachPoint.StartLoc.transform.position;
				global::UnityEngine.Vector3 position2 = fixtureAttachPoint.EndLoc.transform.position;
				global::UnityEngine.Transform transform = fixtureAttachPoint.StartLoc.transform;
				global::UnityEngine.Vector3 position3 = actionCharacters[i].Position;
				transform.position = new global::UnityEngine.Vector3
				{
					x = position.x,
					y = position3.y,
					z = position.z
				};
				global::UnityEngine.Transform transform2 = fixtureAttachPoint.EndLoc.transform;
				global::UnityEngine.Vector3 position4 = actionCharacters[i].Position;
				transform2.position = new global::UnityEngine.Vector3
				{
					x = position2.x,
					y = position4.y,
					z = position2.z
				};
				global::UnityEngine.Quaternion rotation = actionCharacters[i].GetViewTransform().rotation;
				actionCharacters[i].SetParent(fixtureAttachPoint.StartLoc.transform, worldPositionStays: false, global::UnityEngine.Vector3.zero);
				actionCharacters[i].GetViewTransform().rotation = rotation;
				actionCharacters[i].ResetMagicaBoneCloth();
				int num2 = i;
				list = actionCharacters;
				i = num2 + 1;
				num = num2 + 1;
			}
		}

		public void ChangeLoopFlag(bool state)
		{
			_view.ChangeLoopFlag(state);
		}

		private void BindNPCList(global::Sekai.Mysekai.NPCAvatarPresenter[] characters, bool isCommonTimeline)
		{
			if (isCommonTimeline)
			{
				global::Sekai.Mysekai.NPCAvatarPresenter nPCAvatarPresenter = characters.First();
				_view.BindCharacterAnimator((global::Sekai.Mysekai.NPCAvatarView)nPCAvatarPresenter.CollisionObject);
				_view.BindCharacter((global::Sekai.Mysekai.NPCAvatarView)nPCAvatarPresenter.CollisionObject);
			}
			else
			{
				if (characters.Length < 1)
				{
					return;
				}
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					global::Sekai.Mysekai.NPCAvatarPresenter nPCAvatarPresenter2 = characters[(nint)num];
					_view.BindAnimatorByUnitID(characterUnitId: nPCAvatarPresenter2.CharacterUnitId, view: (global::Sekai.Mysekai.NPCAvatarView)nPCAvatarPresenter2.CollisionObject);
					_view.BindCharacterByCharacterUnitId<ChangeBlinkStateTrack>(characterUnitId: nPCAvatarPresenter2.CharacterUnitId, timelineNpcView: (global::Sekai.Mysekai.NPCAvatarView)nPCAvatarPresenter2.CollisionObject);
					_view.BindCharacterByCharacterUnitId<ChangeEyePresetTrack>(characterUnitId: nPCAvatarPresenter2.CharacterUnitId, timelineNpcView: (global::Sekai.Mysekai.NPCAvatarView)nPCAvatarPresenter2.CollisionObject);
					_view.BindCharacterByCharacterUnitId<ChangeLipSyncPresetTrack>(characterUnitId: nPCAvatarPresenter2.CharacterUnitId, timelineNpcView: (global::Sekai.Mysekai.NPCAvatarView)nPCAvatarPresenter2.CollisionObject);
					_view.BindCharacterByCharacterUnitId<ChangeLipSyncStateTrack>(characterUnitId: nPCAvatarPresenter2.CharacterUnitId, timelineNpcView: (global::Sekai.Mysekai.NPCAvatarView)nPCAvatarPresenter2.CollisionObject);
					_view.BindCharacterByCharacterUnitId<EmoticonTrack>(characterUnitId: nPCAvatarPresenter2.CharacterUnitId, timelineNpcView: (global::Sekai.Mysekai.NPCAvatarView)nPCAvatarPresenter2.CollisionObject);
					_view.BindCharacterByCharacterUnitId<VoiceTrack>(characterUnitId: nPCAvatarPresenter2.CharacterUnitId, timelineNpcView: (global::Sekai.Mysekai.NPCAvatarView)nPCAvatarPresenter2.CollisionObject);
					if (num2 + 1 >= characters.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
			}
		}

		public void Dispose()
		{
			DisposeTweet();
			_beforeActionPositions.Clear();
			SetCharacterEnableTalk(_actionCharacters, enable: true);
			SetParentBefore(_actionCharacters, _avatarRoot);
			SetEnableNavMeshAgent(state: true, _actionCharacters);
			DisposeSound();
			UnloadExistingAssetBundle();
			_onEndCallback?.Invoke();
			_onEndCallback = null;
			global::Sekai.Mysekai.FixtureController targetFixture = _targetFixture;
			if (targetFixture != null)
			{
				targetFixture.FixtureTimelineDispose -= Dispose;
			}
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Timeline.FixtureTimelineDataStore>.Instance.Remove(this);
			SetIsInFixtureTimeline(value: false);
			ChangeStateNPCs(_actionCharacters, global::Sekai.Mysekai.NPCActionStateType.Rest);
			if (_view != null)
			{
				_view.Dispose();
				_view = null;
			}
		}

		private void SetIsInFixtureTimeline(bool value)
		{
			global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> actionCharacters = _actionCharacters;
			if (actionCharacters == null)
			{
				return;
			}
			foreach (global::Sekai.Mysekai.NPCAvatarPresenter item in actionCharacters)
			{
				item.IsInFixtureTimeline = value;
			}
		}

		private void ForceUpdateObjectiveCharacters(global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> npcAvatarPresenters)
		{
			if (npcAvatarPresenters == null)
			{
				return;
			}
			foreach (global::Sekai.Mysekai.NPCAvatarPresenter npcAvatarPresenter in npcAvatarPresenters)
			{
				npcAvatarPresenter.ForceUpdateObjective();
			}
		}

		private void SetEnableNavMeshAgent(bool state, global::System.Collections.Generic.ICollection<global::Sekai.Mysekai.NPCAvatarPresenter> actionCharacters)
		{
			if (actionCharacters == null)
			{
				return;
			}
			foreach (global::Sekai.Mysekai.NPCAvatarPresenter actionCharacter in actionCharacters)
			{
				global::UnityEngine.AI.NavMeshAgent navMeshAgent = actionCharacter.NavMeshAgent;
				if (!(navMeshAgent == null))
				{
					navMeshAgent.enabled = state;
				}
			}
		}

		private void SetParentBefore(global::System.Collections.Generic.ICollection<global::Sekai.Mysekai.NPCAvatarPresenter> actionCharacters, global::UnityEngine.Transform beforeParent)
		{
			if (actionCharacters == null)
			{
				return;
			}
			foreach (global::Sekai.Mysekai.NPCAvatarPresenter actionCharacter in actionCharacters)
			{
				global::UnityEngine.Transform viewTransform = actionCharacter.GetViewTransform();
				actionCharacter.SetParent(beforeParent);
				if (viewTransform == null)
				{
					global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "キャラを切り離す処理を行うときにviewがnullです。CharaID : " + actionCharacter.CharacterUnitId);
				}
				else
				{
					actionCharacter.ForceSetPosition(viewTransform.position);
				}
			}
		}

		private void ChangeStateNPCs(global::System.Collections.Generic.ICollection<global::Sekai.Mysekai.NPCAvatarPresenter> actionCharacters, global::Sekai.Mysekai.NPCActionStateType type)
		{
			if (actionCharacters == null)
			{
				return;
			}
			foreach (global::Sekai.Mysekai.NPCAvatarPresenter actionCharacter in actionCharacters)
			{
				actionCharacter.ChangeState(type);
			}
		}

		private void SetCharacterEnableTalk(global::System.Collections.Generic.ICollection<global::Sekai.Mysekai.NPCAvatarPresenter> actionCharacters, bool enable)
		{
			if (actionCharacters == null)
			{
				return;
			}
			foreach (global::Sekai.Mysekai.NPCAvatarPresenter actionCharacter in actionCharacters)
			{
				actionCharacter.SetTalkEnabled(enable);
			}
		}
	}
}
