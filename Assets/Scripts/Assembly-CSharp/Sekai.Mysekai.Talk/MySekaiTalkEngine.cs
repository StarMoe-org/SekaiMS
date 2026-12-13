using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using System.Threading;
using CP;
using CriWare;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using Sekai.ApiData;
using Sekai.Extensions;
using Sekai.Mysekai.Timeline;
using UnityEngine;
using XLua;

namespace Sekai.Mysekai.Talk
{
	[global::XLua.LuaCallCSharpAttribute(global::XLua.GenFlag.No)]
	public class MySekaiTalkEngine : global::System.IDisposable
	{
		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private sealed class _003CNPCLookAtBodyWait_003Ed__91 : global::System.Collections.Generic.IEnumerator<object>, global::System.Collections.IEnumerator, global::System.IDisposable
		{
			internal int _003C_003E1__state;

			internal object _003C_003E2__current;

			public long characterUnitId;

			public float time;

			public global::UnityEngine.Vector3 targetPosition;

			object global::System.Collections.Generic.IEnumerator<object>.Current
			{
				[global::System.Diagnostics.DebuggerHiddenAttribute]
				get
				{
					return _003C_003E2__current;
				}
			}

			object global::System.Collections.IEnumerator.Current
			{
				[global::System.Diagnostics.DebuggerHiddenAttribute]
				get
				{
					return _003C_003E2__current;
				}
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			public _003CNPCLookAtBodyWait_003Ed__91(int _003C_003E1__state)
			{
				this._003C_003E1__state = _003C_003E1__state;
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			void global::System.IDisposable.Dispose()
			{
			}

			public bool MoveNext()
			{
				switch (_003C_003E1__state)
				{
				case 0:
				{
					_003C_003E1__state = -1;
					global::Sekai.Mysekai.NPCAvatarPresenter nPCAvatarPresenter = FindNPCCharacter(characterUnitId);
					if (nPCAvatarPresenter != null)
					{
						if (ShouldSkipBodyRotation(nPCAvatarPresenter))
						{
							nPCAvatarPresenter.SetIKEnabled(isOn: true);
							float num = time;
							float epsilon = global::UnityEngine.Mathf.Epsilon;
							float num2 = global::System.Math.Abs(0f - num);
							float num3 = global::System.Math.Abs(num);
							float num4 = 0f;
							float num5 = num3;
							uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num5);
							uint num7 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
							float num13;
							if (((num5 == num4) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 & num7)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num7 & 0x7FFFFFFF) > 2139095040 && (num7 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? (((num7 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num7)) : (((num7 & 0x7FFFFFFF) > 2139095040) ? (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num6)) : ((!(num5 > num4)) ? num4 : num5)))))) * 1E-06f > epsilon * 8f)
							{
								float num8 = global::System.Math.Abs(num);
								float num9 = 0f;
								float num10 = num8;
								uint num11 = (uint)global::System.BitConverter.SingleToInt32Bits(num10);
								uint num12 = (uint)global::System.BitConverter.SingleToInt32Bits(num9);
								num13 = ((num10 == num9) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 & num12)) : (((num11 & 0x7FFFFFFF) > 2139095040 && (num11 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num12 & 0x7FFFFFFF) > 2139095040 && (num12 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040) ? (((num12 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num12)) : (((num12 & 0x7FFFFFFF) > 2139095040) ? (((num11 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num11)) : ((!(num10 > num9)) ? num9 : num10)))))) * 1E-06f;
							}
							else
							{
								num13 = epsilon * 8f;
							}
							if (!(num2 < num13))
							{
								_003C_003E2__current = new global::UnityEngine.WaitForSeconds(time);
								_003C_003E1__state = 1;
								break;
							}
						}
						else
						{
							float num14 = time;
							global::UnityEngine.Vector3 towards = targetPosition;
							float epsilon2 = global::UnityEngine.Mathf.Epsilon;
							float num15 = global::System.Math.Abs(0f - num14);
							float num16 = global::System.Math.Abs(num14);
							float num17 = 0f;
							float num18 = num16;
							uint num19 = (uint)global::System.BitConverter.SingleToInt32Bits(num18);
							uint num20 = (uint)global::System.BitConverter.SingleToInt32Bits(num17);
							float num26;
							if (((num18 == num17) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 & num20)) : (((num19 & 0x7FFFFFFF) > 2139095040 && (num19 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | 0x400000)) : (((num20 & 0x7FFFFFFF) > 2139095040 && (num20 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num20 | 0x400000)) : (((num19 & 0x7FFFFFFF) > 2139095040) ? (((num20 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num20)) : (((num20 & 0x7FFFFFFF) > 2139095040) ? (((num19 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num20 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num19)) : ((!(num18 > num17)) ? num17 : num18)))))) * 1E-06f > epsilon2 * 8f)
							{
								float num21 = global::System.Math.Abs(num14);
								float num22 = 0f;
								float num23 = num21;
								uint num24 = (uint)global::System.BitConverter.SingleToInt32Bits(num23);
								uint num25 = (uint)global::System.BitConverter.SingleToInt32Bits(num22);
								num26 = ((num23 == num22) ? global::System.BitConverter.Int32BitsToSingle((int)(num24 & num25)) : (((num24 & 0x7FFFFFFF) > 2139095040 && (num24 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num24 | 0x400000)) : (((num25 & 0x7FFFFFFF) > 2139095040 && (num25 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num25 | 0x400000)) : (((num24 & 0x7FFFFFFF) > 2139095040) ? (((num25 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num24 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num25)) : (((num25 & 0x7FFFFFFF) > 2139095040) ? (((num24 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num25 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num24)) : ((!(num23 > num22)) ? num22 : num23)))))) * 1E-06f;
							}
							else
							{
								num26 = epsilon2 * 8f;
							}
							if (!(num15 < num26))
							{
								_003C_003E2__current = nPCAvatarPresenter.DoLookAtNoMotionAsync(towards, time);
								_003C_003E1__state = 2;
								break;
							}
							nPCAvatarPresenter.LookAt(towards);
						}
					}
					goto default;
				}
				case 1:
				case 2:
					_003C_003E1__state = -1;
					goto default;
				default:
					return false;
				}
				return true;
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			void global::System.Collections.IEnumerator.Reset()
			{
				throw new global::System.NotSupportedException();
			}
		}

		private static global::System.Collections.Generic.IList<global::Sekai.Mysekai.NPCAvatarPresenter> _characterList = new global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter>();

		private static int[] _characterUnitIds = null;

		private static global::Sekai.Mysekai.IMySekaiTalkUIView _view;

		private static global::XLua.LuaEnv _luaEnv;

		private const long _playerIdentifier = 0L;

		private static global::CriWare.CriAtomExOutputAnalyzer _analyzer;

		private static global::Sekai.ApiData.MasterMysekaiCharacterTalk _masterMysekaiCharacterTalk;

		private global::System.Collections.Generic.Dictionary<string, uint> playSEDict;

		private static global::System.Threading.CancellationTokenSource _cancellationTokenSource;

		private global::Sekai.Mysekai.XLuaGlobalDelegate.FuncIEnumerator xLuaMainFuncIEnumerator;

		private static global::System.Collections.Generic.List<int> _playingVoiceCharacterUnitIds = new global::System.Collections.Generic.List<int>();

		private static global::Sekai.Mysekai.FixtureController _targetFixture;

		private static global::System.Collections.Generic.List<(float startTime, global::System.Action func)> _delayCommandsList = new global::System.Collections.Generic.List<(float, global::System.Action)>();

		private static float _elapsTime = 0f;

		private bool _isClicked;

		private static bool _isPlayVoice;

		private string _loadedScenarioAssetBundle;

		public global::System.Collections.Generic.IReadOnlyList<global::Sekai.Mysekai.NPCAvatarPresenter> CharacterList => _characterList.ToList();

		public static void InitializeEnv()
		{
			_luaEnv = new global::XLua.LuaEnv();
		}

		public static void DisposeEnv()
		{
			_luaEnv?.Dispose();
			_luaEnv = null;
		}

		public static void DisposeFixture()
		{
			_targetFixture = null;
		}

		[global::XLua.DoNotGenAttribute]
		public async global::Cysharp.Threading.Tasks.UniTask InitializeInMysekaiAsync(global::Sekai.Mysekai.IMySekaiTalkUIView view, global::System.Collections.Generic.IList<global::Sekai.Mysekai.NPCAvatarPresenter> characters, global::Sekai.ApiData.MasterMysekaiCharacterTalk masterMysekaiTalk, global::Sekai.Mysekai.FixtureController targetFixture)
		{
			_characterList = characters;
			_characterUnitIds = characters.Select((global::Sekai.Mysekai.NPCAvatarPresenter character) => character.CharacterUnitId).ToArray();
			_targetFixture = targetFixture;
			await InitializeAsync(view, masterMysekaiTalk, isOutGame: false);
		}

		[global::XLua.DoNotGenAttribute]
		public async global::Cysharp.Threading.Tasks.UniTask InitializeInOutGameAsync(global::Sekai.Mysekai.IMySekaiTalkUIView view, global::Sekai.ApiData.MasterMysekaiCharacterTalk masterMysekaiTalk, global::System.Collections.Generic.IEnumerable<int> characterUnitIds)
		{
			InitializeEnv();
			_characterList = null;
			_characterUnitIds = characterUnitIds.ToArray();
			await InitializeAsync(view, masterMysekaiTalk, isOutGame: true);
		}

		[global::XLua.DoNotGenAttribute]
		private async global::Cysharp.Threading.Tasks.UniTask InitializeAsync(global::Sekai.Mysekai.IMySekaiTalkUIView view, global::Sekai.ApiData.MasterMysekaiCharacterTalk masterMysekaiTalk, bool isOutGame)
		{
			if (masterMysekaiTalk != null)
			{
				_view = view;
				_view.SkipEvent = Skip;
				_masterMysekaiCharacterTalk = masterMysekaiTalk;
				_cancellationTokenSource = new global::System.Threading.CancellationTokenSource();
				_isPlayVoice = global::Sekai.Mysekai.MysekaiUtility.IsPlayVoice();
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Register(global::Sekai.Mysekai.MysekaiEventType.Gesture, OnGesture);
				string scenarioContent = GetScenarioContent(_masterMysekaiCharacterTalk, isOutGame);
				if (string.IsNullOrEmpty(scenarioContent))
				{
					global::CP.LogUtility.LogError($"TalkId:{_masterMysekaiCharacterTalk.id}のファイルは存在しませんでした");
					OnComplete();
					return;
				}
				_luaEnv = CreateAndSetupLuaEnv(scenarioContent);
				LoopUpdate(_cancellationTokenSource.Token).Forget();
				if (_isPlayVoice)
				{
					LoadVoiceIfYetNotLoaded(_masterMysekaiCharacterTalk.lua);
					LoadSubCharacterVoiceIfYetNotLoaded(_masterMysekaiCharacterTalk);
				}
				await PlayTalk();
				OnComplete();
			}
			else
			{
				global::UnityEngine.Debug.LogError("マスターデータがnullです");
			}
		}

		private void LoadVoiceIfYetNotLoaded(string lua)
		{
			global::Sekai.Mysekai.NPCAvatarVoiceUtility.LoadTalkVoiceAssetBundle(global::Sekai.Mysekai.MysekaiTutorialManager.IsTutorial ? global::Sekai.AssetBundleNames.GetMysekaiTutorialVoiceBundleName(lua) : ((!global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.GameStateManager>.Instance.HasContext(global::Sekai.Mysekai.MysekaiContextType.Birthday)) ? global::Sekai.AssetBundleNames.GetMysekaiTalkVoiceAssetBundleName(lua) : global::Sekai.AssetBundleNames.GetMysekaiBirthdayTalkVoiceBundleName(lua)));
			if (_characterUnitIds == null)
			{
				return;
			}
			int[] characterUnitIds = _characterUnitIds;
			if (characterUnitIds.Length < 1)
			{
				return;
			}
			long num = 0L;
			while (true)
			{
				LoadTalkVoiceAssetBundle(global::Sekai.CharacterUtility.ConvertGameCharacterUnitToCharacter2D(characterUnitIds[(nint)num]));
				if (num + 1L >= characterUnitIds.Length)
				{
					break;
				}
				num++;
			}
		}

		private static void LoadTalkVoiceAssetBundle(global::Sekai.MasterCharacter2D mc2)
		{
			if (mc2 != null)
			{
				global::Sekai.MasterGameCharacter masterGameCharacter = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterGameCharacter(mc2.characterId);
				if (masterGameCharacter != null && masterGameCharacter.UnitType == global::Sekai.UnitType.piapro)
				{
					global::Sekai.Mysekai.NPCAvatarVoiceUtility.LoadTalkVoiceAssetBundle(global::Sekai.AssetBundleNames.GetScenarioStartAppPartVoiceBundleName(global::Sekai.AssetBundleNames.GetPartVoiceAssetName(mc2.assetName, mc2.unit)));
					global::Sekai.Mysekai.NPCAvatarVoiceUtility.LoadTalkVoiceAssetBundle(global::Sekai.AssetBundleNames.GetMysekaiPartVoiceBundleName(global::Sekai.AssetBundleNames.GetMysekaiPartVoiceAssetName(mc2.assetName, mc2.unit)));
				}
			}
		}

		private static void LoadSubCharacterVoiceIfYetNotLoaded(global::Sekai.ApiData.MasterMysekaiCharacterTalk masterMysekaiTalk)
		{
			int fixtureIdByMasterMysekaiCharacterTalk = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetFixtureIdByMasterMysekaiCharacterTalk(masterMysekaiTalk);
			if (fixtureIdByMasterMysekaiCharacterTalk >= 1)
			{
				LoadSubCharacterVoiceIfYetNotLoaded(fixtureIdByMasterMysekaiCharacterTalk);
			}
		}

		private static void LoadSubCharacterVoiceIfYetNotLoaded(int fixtureId)
		{
			global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiFixtureCharacter2d> masterMysekaiFixtureCharacter2ds = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiFixtureCharacter2ds(fixtureId);
			if (masterMysekaiFixtureCharacter2ds.IsNullOrEmpty())
			{
				return;
			}
			foreach (global::Sekai.ApiData.MasterMysekaiFixtureCharacter2d item in masterMysekaiFixtureCharacter2ds)
			{
				global::Sekai.MasterCharacter2D masterCharacter2D = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCharacter2D(item.character2dId);
				if (masterCharacter2D != null)
				{
					LoadFixtureTalkVoiceAssetBundle(masterCharacter2D);
				}
			}
		}

		private static void LoadFixtureTalkVoiceAssetBundle(global::Sekai.MasterCharacter2D mc2)
		{
			if (mc2 != null)
			{
				global::Sekai.Mysekai.NPCAvatarVoiceUtility.LoadTalkVoiceAssetBundle(global::Sekai.AssetBundleNames.GetMysekaiPartVoiceBundleName(global::Sekai.AssetBundleNames.GetMysekaiSubCharacterPartVoiceAssetName(mc2.assetName)));
			}
		}

		[global::XLua.DoNotGenAttribute]
		public async global::Cysharp.Threading.Tasks.UniTask InitializeAsync(global::Sekai.Mysekai.IMySekaiTalkUIView view, global::System.Collections.Generic.IList<global::Sekai.Mysekai.NPCAvatarPresenter> characters, string assetBundleName, string lua, global::Sekai.Mysekai.FixtureController fixtureController)
		{
			_view = view;
			_view.SkipEvent = Skip;
			_characterList = characters;
			_characterUnitIds = characters.Select((global::Sekai.Mysekai.NPCAvatarPresenter character) => character.CharacterUnitId).ToArray();
			_masterMysekaiCharacterTalk = null;
			_targetFixture = fixtureController;
			_cancellationTokenSource = new global::System.Threading.CancellationTokenSource();
			_isPlayVoice = global::Sekai.Mysekai.MysekaiUtility.IsPlayVoice();
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Register(global::Sekai.Mysekai.MysekaiEventType.Gesture, OnGesture);
			string scenarioContent = GetScenarioContent(assetBundleName, lua);
			if (string.IsNullOrEmpty(scenarioContent))
			{
				global::CP.LogUtility.LogError("Lua指定再生, asset bundle name: " + assetBundleName + ", lua: " + lua + "のファイルは存在しませんでした");
				OnComplete();
			}
			else
			{
				_luaEnv = CreateAndSetupLuaEnv(scenarioContent);
				LoopUpdate(_cancellationTokenSource.Token).Forget();
				if (_isPlayVoice)
				{
					LoadVoiceIfYetNotLoaded(lua);
				}
				await PlayTalk();
				OnComplete();
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask LoopUpdate(global::System.Threading.CancellationToken ct)
		{
			_elapsTime = 0f;
			while (!ct.IsCancellationRequested)
			{
				await global::Cysharp.Threading.Tasks.UniTask.Yield(global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, ct);
				_elapsTime += global::UnityEngine.Time.deltaTime;
				ExecuteElapsedCommands();
			}
		}

		private static void ExecuteElapsedCommands()
		{
			(float, global::System.Action)[] array = _delayCommandsList.Where(((float startTime, global::System.Action func) pair) => _elapsTime >= pair.startTime).ToArray();
			if (array.Length == 0)
			{
				return;
			}
			foreach (var item in array.OrderBy(((float startTime, global::System.Action func) command) => command.startTime))
			{
				item.Item2();
				bool flag = _delayCommandsList.Remove(item);
			}
		}

		private static void ExecuteAllDelayCommands()
		{
			foreach (var item in _delayCommandsList.OrderBy(((float startTime, global::System.Action func) command) => command.startTime))
			{
				item.func();
			}
			global::System.Collections.Generic.List<(float, global::System.Action)> delayCommandsList = _delayCommandsList;
			int count = delayCommandsList.Count;
			delayCommandsList.Clear();
		}

		private void OnGesture(global::Sekai.Mysekai.MysekaiEventDataBase eventData)
		{
			if (eventData != null && eventData is global::Sekai.Mysekai.GestureEventData)
			{
				global::Sekai.Mysekai.GestureEventData gestureEventData = eventData as global::Sekai.Mysekai.GestureEventData;
				sbyte b = (sbyte)(byte)gestureEventData.Gesture;
				if (((byte)(sbyte)((byte)b & (byte)1) | ((byte)(sbyte)((byte)(sbyte)((uint)(byte)b >> (2 & 7)) & (byte)1) << 2) | ((byte)(sbyte)((uint)(byte)b >> (7 & 7)) << 7)) != 0 && gestureEventData.State == global::Sekai.Mysekai.InputState.END)
				{
					OnClick();
				}
			}
		}

		public void OnClick()
		{
			_view.OnClick();
		}

		[global::XLua.DoNotGenAttribute]
		public async global::Cysharp.Threading.Tasks.UniTask DebugInitializeAsync(global::Sekai.Mysekai.IMySekaiTalkUIView view, global::System.Collections.Generic.IList<global::Sekai.Mysekai.NPCAvatarPresenter> characters, string groupId, string luaName, global::Sekai.Mysekai.FixtureController targetFixture)
		{
			_view = view;
			_characterList = characters;
			_characterUnitIds = characters.Select((global::Sekai.Mysekai.NPCAvatarPresenter character) => character.CharacterUnitId).ToArray();
			_targetFixture = targetFixture;
			_cancellationTokenSource = new global::System.Threading.CancellationTokenSource();
			_isPlayVoice = true;
			_loadedScenarioAssetBundle = luaName;
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Register(global::Sekai.Mysekai.MysekaiEventType.Gesture, OnGesture);
			string scenario = DebugGetScenarioContent(groupId, luaName);
			InitializeEnv();
			_luaEnv = CreateAndSetupLuaEnv(scenario);
			LoopUpdate(_cancellationTokenSource.Token).Forget();
			LoadVoiceIfYetNotLoaded(luaName);
			if (!global::CP.GameObjectUtility.IsNull(targetFixture))
			{
				LoadSubCharacterVoiceIfYetNotLoaded(targetFixture.FixtureId);
			}
			await PlayTalk();
			OnComplete();
		}

		private global::XLua.LuaEnv CreateAndSetupLuaEnv(string scenario)
		{
			_luaEnv.ResetLoader();
			_luaEnv.AddLoader(AssetBundleLoader);
			object[] array = _luaEnv.DoString("require 'defines.lua.txt'");
			object[] array2 = _luaEnv.DoString("require 'lib.lua.txt'");
			object[] array3 = _luaEnv.DoString("require 'lib_for_scripter.lua.txt'");
			object[] array4 = _luaEnv.DoString("require 'xluautil.lua.txt'");
			object[] array5 = _luaEnv.DoString("function start() return xLuaUtils.cs_generator(function() " + scenario + " end) end");
			return _luaEnv;
		}

		private async global::Cysharp.Threading.Tasks.UniTask PlayTalk()
		{
			xLuaMainFuncIEnumerator = _luaEnv.Global.Get<global::Sekai.Mysekai.XLuaGlobalDelegate.FuncIEnumerator>("start");
			try
			{
				global::Cysharp.Threading.Tasks.UniTask uniTask = xLuaMainFuncIEnumerator().ToUniTask(global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, _cancellationTokenSource.Token);
				global::Cysharp.Threading.Tasks.UniTask uniTask2 = global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => xLuaMainFuncIEnumerator == null);
				await global::Cysharp.Threading.Tasks.UniTask.WhenAny(uniTask, uniTask2);
			}
			catch (global::System.Exception ex)
			{
				if (((!(ex is global::System.OperationCanceledException)) ? 8 : 7) != 7)
				{
					global::CP.LogUtility.LogError($"エラー発生 会話ID:{_masterMysekaiCharacterTalk.id},  {ex}");
				}
			}
		}

		private byte[] AssetBundleLoader(ref string filePath)
		{
			global::UnityEngine.TextAsset textAsset = global::Sekai.AssetBundleUtility.LoadAsset<global::UnityEngine.TextAsset>("mysekai/talk/scenario/lib", filePath);
			if (textAsset != null)
			{
				return textAsset.bytes;
			}
			return null;
		}

		private void DisposeScenarioAssetBundle()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.Dispose("mysekai/talk/scenario/lib");
			global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.Dispose(_loadedScenarioAssetBundle);
		}

		private void OnComplete()
		{
			ExecuteElapsedCommands();
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Remove(global::Sekai.Mysekai.MysekaiEventType.Gesture, OnGesture);
			global::Sekai.Mysekai.NPCAvatarVoiceUtility.UnLoadVoices();
		}

		[global::XLua.DoNotGenAttribute]
		public void Reset()
		{
			xLuaMainFuncIEnumerator = null;
			_luaEnv?.Dispose();
			_luaEnv = null;
		}

		private string GetScenarioContent(global::Sekai.ApiData.MasterMysekaiCharacterTalk masterMysekaiCharacterTalk, bool isOutGame)
		{
			global::UnityEngine.TextAsset textAsset = global::Sekai.AssetBundleUtility.LoadAsset<global::UnityEngine.TextAsset>(masterMysekaiCharacterTalk.assetbundleName, masterMysekaiCharacterTalk.lua + ".lua.txt");
			if (textAsset == null)
			{
				return null;
			}
			_loadedScenarioAssetBundle = masterMysekaiCharacterTalk.assetbundleName;
			string text = textAsset.text;
			if (!isOutGame)
			{
				return text;
			}
			return ExtractOutGameAssetInfo(text);
		}

		private static string ExtractOutGameAssetInfo(string input)
		{
			return string.Join("\n", from match in new global::System.Text.RegularExpressions.Regex("^\\s*(label|text|voice|fixture_voice|wait_click|log|se|bgm)\\(.*$", global::System.Text.RegularExpressions.RegexOptions.Multiline).Matches(input)
				select match.Value);
		}

		private string GetScenarioContent(string assetBundleName, string lua)
		{
			global::UnityEngine.TextAsset textAsset = global::Sekai.AssetBundleUtility.LoadAsset<global::UnityEngine.TextAsset>(assetBundleName, lua + ".lua.txt");
			if (textAsset == null)
			{
				return null;
			}
			_loadedScenarioAssetBundle = assetBundleName;
			return textAsset.text;
		}

		private string DebugGetScenarioContent(string groupId, string luaName)
		{
			return global::UnityEngine.Resources.Load<global::UnityEngine.TextAsset>("OnDemand/mysekai/talk/scenario/" + groupId + "/" + luaName + ".lua").text;
		}

		private static global::Sekai.Mysekai.NPCAvatarPresenter FindNPCCharacter(long characterUnitId)
		{
			global::Sekai.Mysekai.NPCAvatarPresenter nPCAvatarPresenter = _characterList.FirstOrDefault((global::Sekai.Mysekai.NPCAvatarPresenter character) =>
			{
				int characterUnitId2 = character.CharacterUnitId;
				return characterUnitId == characterUnitId2;
			});
			if (nPCAvatarPresenter == null)
			{
				global::UnityEngine.Debug.LogError($"指定されたラベルのキャラクターが見つかりませんでした。{characterUnitId}");
			}
			return nPCAvatarPresenter;
		}

		private static global::Sekai.Mysekai.PlayerAvatarPresenter GetPlayer()
		{
			return global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player;
		}

		[global::XLua.LuaCallCSharpAttribute(global::XLua.GenFlag.No)]
		public static void Text(string text)
		{
			ShowTextAndPlayEndMotionAsync(text).Forget();
		}

		private static async global::Cysharp.Threading.Tasks.UniTask ShowTextAndPlayEndMotionAsync(string text)
		{
			await _view.ShowTextAsync(text);
		}

		[global::XLua.LuaCallCSharpAttribute(global::XLua.GenFlag.No)]
		public static global::System.Collections.IEnumerator WaitClick()
		{
			yield return _view.WaitClicked().ToCoroutine();
			ExecuteAllDelayCommands();
		}

		[global::XLua.LuaCallCSharpAttribute(global::XLua.GenFlag.No)]
		public static void ChangeAnimation(long characterUnitId, string animName, float delay, float animationSpeed, bool playEndMotion, float animationBlendTime)
		{
			float animationSpeed2 = ((animationSpeed != 0f) ? animationSpeed : 1f);
			float elapsTime = _elapsTime;
			global::System.Collections.Generic.List<(float, global::System.Action)> delayCommandsList = _delayCommandsList;
			global::System.Action item = async () =>
			{
				long num = characterUnitId;
				if (num != 0L)
				{
					global::Sekai.Mysekai.NPCAvatarPresenter nPCAvatarPresenter = FindNPCCharacter(num);
					if (nPCAvatarPresenter != null)
					{
						nPCAvatarPresenter.ChangeAnimation(animName, false, animationBlendTime, animationSpeed2, playEndMotion).Forget();
					}
				}
				else
				{
					global::Sekai.Mysekai.PlayerAvatarPresenter player = GetPlayer();
					animName = animName.ToLower();
					player.PlayAnimation(animName, animationSpeed2).Forget();
				}
			};
			(float, global::System.Action) tuple = default;
			delayCommandsList.Add((elapsTime + delay, item));
		}

		[global::XLua.LuaCallCSharpAttribute(global::XLua.GenFlag.No)]
		public static void ChangeAnimationWithSuffixAsync(long characterUnitId, string animName, float delay, float animationSpeed, bool playEndMotion, float animationBlendTime, int motionSuffixType)
		{
			global::Sekai.Mysekai.NPCAvatarMotioSuffixType motionSuffix = (global::Sekai.Mysekai.NPCAvatarMotioSuffixType)motionSuffixType;
			float animationSpeed2 = ((animationSpeed != 0f) ? animationSpeed : 1f);
			float elapsTime = _elapsTime;
			global::System.Collections.Generic.List<(float, global::System.Action)> delayCommandsList = _delayCommandsList;
			global::System.Action item = async () =>
			{
				global::Sekai.Mysekai.NPCAvatarPresenter nPCAvatarPresenter = FindNPCCharacter(characterUnitId);
				if (nPCAvatarPresenter != null)
				{
					nPCAvatarPresenter.ChangeAnimationWithSuffixAsync(animName, false, motionSuffix, animationBlendTime, animationSpeed2, playEndMotion).Forget();
				}
			};
			(float, global::System.Action) tuple = default;
			delayCommandsList.Add((elapsTime + delay, item));
		}

		[global::XLua.LuaCallCSharpAttribute(global::XLua.GenFlag.No)]
		public static void Label(string label)
		{
			_view.Label(label);
		}

		[global::XLua.LuaCallCSharpAttribute(global::XLua.GenFlag.No)]
		public static global::System.Collections.IEnumerator WaitLookAtBody(long characterUnitId, long targetCharacterUnitId, float time)
		{
			(bool, global::UnityEngine.Vector3) targetPosition = GetTargetPosition(targetCharacterUnitId);
			if (!targetPosition.Item1)
			{
				global::CP.LogUtility.LogError($"ターゲットが見つかりませんでした。{targetCharacterUnitId}");
			}
			else if (characterUnitId != 0L)
			{
				yield return NPCLookAtBodyWait(characterUnitId, targetPosition.Item2, time);
			}
			else
			{
				yield return PlayerLookAtBodyWait(time, targetPosition.Item2);
			}
		}

		[global::XLua.LuaCallCSharpAttribute(global::XLua.GenFlag.No)]
		public static global::System.Collections.IEnumerator WaitLookAtCenter(long characterUnitId, float time)
		{
			global::UnityEngine.Vector3 centerPosition = GetCenterPosition();
			if (characterUnitId != 0L)
			{
				yield return NPCLookAtBodyWait(characterUnitId, centerPosition, time);
			}
			else
			{
				yield return PlayerLookAtBodyWait(time, centerPosition);
			}
		}

		private static global::UnityEngine.Vector3 GetCenterPosition()
		{
			global::UnityEngine.Vector3[] array = _characterList.Select((global::Sekai.Mysekai.NPCAvatarPresenter character) => character.Position).ToArray();
			int num = array.Length;
			float num2 = global::UnityEngine.Vector3.zero.z;
			float num3 = global::UnityEngine.Vector3.zero.x;
			float num4 = global::UnityEngine.Vector3.zero.y;
			if ((long)((ulong)(uint)num << 32) >= 1L)
			{
				long num5 = (uint)num;
				long num6 = 0L;
				long num7 = num;
				float x;
				float y;
				float z;
				while (true)
				{
					if (num5 == 0L)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					x = array[(nint)num6].x;
					y = array[(nint)num6].y;
					z = array[(nint)num6].z;
					if (num7 + -1L == 0L)
					{
						break;
					}
					num5 += -1L;
					num6++;
					num7 += -1L;
					num3 += x;
					num4 += y;
					num2 += z;
				}
				num3 += x;
				num4 += y;
				num2 += z;
				return new global::UnityEngine.Vector3
				{
					x = num3 / (float)num,
					y = num4 / (float)num,
					z = num2 / (float)num
				};
			}
			return new global::UnityEngine.Vector3
			{
				x = num3 / (float)num,
				y = num4 / (float)num,
				z = num2 / (float)num
			};
		}

		[global::XLua.LuaCallCSharpAttribute(global::XLua.GenFlag.No)]
		public static void LookAtCenter(long characterUnitId, float time)
		{
			global::UnityEngine.Vector3 centerPosition = GetCenterPosition();
			((characterUnitId != 0L) ? NPCLookAtBodyWait(characterUnitId, centerPosition, time) : PlayerLookAtBodyWait(time, centerPosition)).ToUniTask().Forget();
		}

		[global::XLua.LuaCallCSharpAttribute(global::XLua.GenFlag.No)]
		public static void LookAtBody(long characterUnitId, long targetCharacterUnitId, float time)
		{
			(bool, global::UnityEngine.Vector3) targetPosition = GetTargetPosition(targetCharacterUnitId);
			if (!targetPosition.Item1)
			{
				global::CP.LogUtility.LogError($"ターゲットが見つかりませんでした。{targetCharacterUnitId}");
			}
			else
			{
				((characterUnitId != 0L) ? NPCLookAtBodyWait(characterUnitId, targetPosition.Item2, time) : PlayerLookAtBodyWait(time, targetPosition.Item2)).ToUniTask().Forget();
			}
		}

		[global::XLua.LuaCallCSharpAttribute(global::XLua.GenFlag.No)]
		public static global::System.Collections.IEnumerator Effect(long characterUnitId, string effectLabel)
		{
			FindNPCCharacter(characterUnitId);
			yield break;
		}

		[global::XLua.LuaCallCSharpAttribute(global::XLua.GenFlag.No)]
		public static global::System.Collections.IEnumerator WaitRotate(long characterUnitId, int amount, float time)
		{
			if (characterUnitId != 0L)
			{
				yield return NPCLocalRotateBodyWait(characterUnitId, amount, time).ToUniTask().ToCoroutine();
			}
			else
			{
				yield return PlayerWaitLocalRotateBody(amount, time).ToUniTask().ToCoroutine();
			}
		}

		[global::XLua.LuaCallCSharpAttribute(global::XLua.GenFlag.No)]
		public static global::System.Collections.IEnumerator WaitTime(float time, bool enableClickSkip)
		{
			bool flag = enableClickSkip;
			int millisecondsDelay;
			if (time * 1000f == float.PositiveInfinity)
			{
				millisecondsDelay = int.MinValue;
			}
			else
			{
				float num = time * 1000f;
				millisecondsDelay = ((num == num) ? ((!(num < 2.1474836E+09f)) ? int.MaxValue : ((num > -2.1474836E+09f) ? ((int)num) : int.MinValue)) : 0);
			}
			global::Cysharp.Threading.Tasks.UniTask uniTask = global::Cysharp.Threading.Tasks.UniTask.Delay(millisecondsDelay);
			if (flag)
			{
				global::Cysharp.Threading.Tasks.UniTask uniTask2 = _view.WaitClicked();
				yield return global::Cysharp.Threading.Tasks.UniTask.WhenAny(uniTask, uniTask2).ToCoroutine();
			}
			else
			{
				yield return uniTask.ToCoroutine();
			}
		}

		[global::XLua.LuaCallCSharpAttribute(global::XLua.GenFlag.No)]
		public static global::System.Collections.IEnumerator WaitTimeOnAutoMode(float time)
		{
			bool isAutoMode = _view.IsAutoMode;
			int millisecondsDelay;
			if (time * 1000f == float.PositiveInfinity)
			{
				millisecondsDelay = int.MinValue;
			}
			else
			{
				float num = time * 1000f;
				millisecondsDelay = ((num == num) ? ((!(num < 2.1474836E+09f)) ? int.MaxValue : ((num > -2.1474836E+09f) ? ((int)num) : int.MinValue)) : 0);
			}
			global::Cysharp.Threading.Tasks.UniTask uniTask = global::Cysharp.Threading.Tasks.UniTask.Delay(millisecondsDelay);
			if (isAutoMode)
			{
				yield return uniTask.ToCoroutine();
				yield break;
			}
			global::Cysharp.Threading.Tasks.UniTask uniTask2 = _view.WaitClicked();
			yield return global::Cysharp.Threading.Tasks.UniTask.WhenAny(uniTask, uniTask2).ToCoroutine();
		}

		[global::XLua.LuaCallCSharpAttribute(global::XLua.GenFlag.No)]
		public static void Rotate(long characterUnitId, int amount, float time)
		{
			((characterUnitId == 0L) ? PlayerWaitLocalRotateBody(amount, time) : NPCLocalRotateBodyWait(characterUnitId, amount, time)).ToUniTask().Forget();
		}

		public static void LookAtFixture(int characterUnitId, float time)
		{
			WaitLookAtoFixture(characterUnitId, time).ToUniTask().Forget();
		}

		public static global::System.Collections.IEnumerator WaitLookAtoFixture(int characterUnitId, float time)
		{
			if (_targetFixture != null)
			{
				global::UnityEngine.Vector3 globalPosition = _targetFixture.GlobalPosition;
				if (characterUnitId != 0)
				{
					yield return NPCLookAtBodyWait(characterUnitId, globalPosition, time);
				}
				else
				{
					yield return PlayerLookAtBodyWait(time, globalPosition);
				}
			}
		}

		[global::XLua.LuaCallCSharpAttribute(global::XLua.GenFlag.No)]
		public static async void PlayVoice(string assetName, string cueName, int characterUnitId)
		{
			if (_isPlayVoice)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.StopVoiceAll();
			}
			if (characterUnitId != 0)
			{
				if (_characterList != null)
				{
					await PlayVoiceInMysekai(cueName, characterUnitId);
				}
				else
				{
					await PlayVoiceInOutGame(cueName, characterUnitId);
				}
			}
		}

		private static async global::Cysharp.Threading.Tasks.UniTask PlayVoiceInOutGame(string cueName, int characterUnitId)
		{
			try
			{
				uint id = 0u;
				if (global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.ExistsCueName(cueName))
				{
					id = global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlayVoice(cueName, 1f, (global::CriWare.CriAtomExOutputAnalyzer analyzer) =>
					{
						_analyzer = analyzer;
					}, () =>
					{
						PlayVoiceOnFinish(null, characterUnitId);
					}, () =>
					{
						PlayVoiceOnFinish(null, characterUnitId);
					});
				}
				if (_isPlayVoice)
				{
					_view.SetIsPlayingVoice(flag: true);
				}
				await global::Cysharp.Threading.Tasks.UniTask.WaitWhile(() => _playingVoiceCharacterUnitIds.Any((int x) => characterUnitId == x), global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, _cancellationTokenSource.Token);
				if (id != 0)
				{
					_playingVoiceCharacterUnitIds.Add(characterUnitId);
					return;
				}
				_playingVoiceCharacterUnitIds.Add(characterUnitId);
				await global::Cysharp.Threading.Tasks.UniTask.WaitWhile(() => _view.IsPlayingTextAnimation, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, _cancellationTokenSource.Token);
				_playingVoiceCharacterUnitIds.Remove(characterUnitId);
			}
			catch (global::System.Exception ex)
			{
				if (ex is global::System.OperationCanceledException)
				{
					_playingVoiceCharacterUnitIds.Remove(characterUnitId);
					return;
				}
				throw ex;
			}
		}

		private static async global::Cysharp.Threading.Tasks.UniTask PlayVoiceInMysekai(string cueName, int characterUnitId)
		{
			int characterUnitId2;
			global::Sekai.Mysekai.NPCAvatarPresenter presenter = FindNPCCharacter(characterUnitId2 = characterUnitId);
			if (presenter == null)
			{
				return;
			}
			try
			{
				uint id = 0u;
				if (global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.ExistsCueName(cueName))
				{
					id = global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlayVoice(cueName, 1f, (global::CriWare.CriAtomExOutputAnalyzer analyzer) =>
					{
						_analyzer = analyzer;
					}, () =>
					{
						PlayVoiceOnFinish(presenter, characterUnitId2);
					}, () =>
					{
						PlayVoiceOnFinish(presenter, characterUnitId2);
					});
				}
				if (_isPlayVoice)
				{
					_view.SetIsPlayingVoice(flag: true);
				}
				await global::Cysharp.Threading.Tasks.UniTask.WaitWhile(() => _playingVoiceCharacterUnitIds.Any((int x) => characterUnitId2 == x), global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, _cancellationTokenSource.Token);
				if (id != 0)
				{
					_playingVoiceCharacterUnitIds.Add(characterUnitId2);
					presenter.ChangeMouthState(state: true, _analyzer);
					return;
				}
				_playingVoiceCharacterUnitIds.Add(characterUnitId2);
				presenter.ChangeMouthState(state: true, _analyzer);
				await global::Cysharp.Threading.Tasks.UniTask.WaitWhile(() => _view.IsPlayingTextAnimation, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, _cancellationTokenSource.Token);
				_playingVoiceCharacterUnitIds.Remove(characterUnitId2);
				presenter.ChangeMouthState(state: false);
			}
			catch (global::System.Exception ex)
			{
				if (ex is global::System.OperationCanceledException)
				{
					_playingVoiceCharacterUnitIds.Remove(characterUnitId2);
					presenter.ChangeMouthState(state: false);
					return;
				}
				throw ex;
			}
		}

		private static void PlayVoiceOnFinish(global::Sekai.Mysekai.NPCAvatarPresenter presenter, int characterUnitId)
		{
			bool flag = _playingVoiceCharacterUnitIds.Remove(characterUnitId);
			presenter?.ChangeMouthState(state: false);
			_view.SetIsPlayingVoice(flag: false);
		}

		[global::XLua.LuaCallCSharpAttribute(global::XLua.GenFlag.No)]
		public static void PlaySe(string label)
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySE(label);
		}

		[global::XLua.LuaCallCSharpAttribute(global::XLua.GenFlag.No)]
		public static void PlayBgm(string label)
		{
		}

		[global::XLua.LuaCallCSharpAttribute(global::XLua.GenFlag.No)]
		public static void ChangeNPCEye(long characterUnitId, string name, float time)
		{
			float elapsTime = _elapsTime;
			global::System.Collections.Generic.List<(float, global::System.Action)> delayCommandsList = _delayCommandsList;
			global::System.Action item = async () =>
			{
				FindNPCCharacter(characterUnitId)?.ChangeEyePattern(name);
			};
			(float, global::System.Action) tuple = default;
			delayCommandsList.Add((elapsTime + time, item));
		}

		[global::XLua.LuaCallCSharpAttribute(global::XLua.GenFlag.No)]
		public static void ChangeNPCMouth(long characterUnitId, string name, float time)
		{
			float elapsTime = _elapsTime;
			global::System.Collections.Generic.List<(float, global::System.Action)> delayCommandsList = _delayCommandsList;
			global::System.Action item = () =>
			{
				FindNPCCharacter(characterUnitId)?.ChangeLipSyncPattern(name);
			};
			(float, global::System.Action) tuple = default;
			delayCommandsList.Add((elapsTime + time, item));
		}

		[global::XLua.LuaCallCSharpAttribute(global::XLua.GenFlag.No)]
		public static void ShowEmoticon(long characterUnitId, string name, float time, bool notPlaySe)
		{
			float elapsTime = _elapsTime;
			global::System.Collections.Generic.List<(float, global::System.Action)> delayCommandsList = _delayCommandsList;
			global::System.Action item = () =>
			{
				long num = characterUnitId;
				global::Cysharp.Threading.Tasks.UniTask task;
				if (num != 0L)
				{
					global::Sekai.Mysekai.NPCAvatarPresenter nPCAvatarPresenter = FindNPCCharacter(num);
					if (nPCAvatarPresenter == null)
					{
						return;
					}
					task = nPCAvatarPresenter.ShowEmoticonAsync(name, null, !notPlaySe, default, false);
				}
				else
				{
					task = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.ShowEmoticonAsync(name, !notPlaySe);
				}
				task.Forget();
			};
			(float, global::System.Action) tuple = default;
			delayCommandsList.Add((elapsTime + time, item));
		}

		[global::XLua.LuaCallCSharpAttribute(global::XLua.GenFlag.No)]
		public static void HideEmoticon(long characterUnitId, float time)
		{
			float elapsTime = _elapsTime;
			global::System.Collections.Generic.List<(float, global::System.Action)> delayCommandsList = _delayCommandsList;
			global::System.Action item = () =>
			{
				long num = characterUnitId;
				global::Cysharp.Threading.Tasks.UniTask task;
				if (num != 0L)
				{
					global::Sekai.Mysekai.NPCAvatarPresenter nPCAvatarPresenter = FindNPCCharacter(num);
					if (nPCAvatarPresenter == null)
					{
						return;
					}
					task = nPCAvatarPresenter.HideEmoticonAsync(isSendMultiplay: false);
				}
				else
				{
					task = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.HideEmoticonAsync();
				}
				task.Forget();
			};
			(float, global::System.Action) tuple = default;
			delayCommandsList.Add((elapsTime + time, item));
		}

		[global::XLua.LuaCallCSharpAttribute(global::XLua.GenFlag.No)]
		public static void HideTalkWindow()
		{
			_view.HideTalkWindow();
		}

		[global::XLua.LuaCallCSharpAttribute(global::XLua.GenFlag.No)]
		public static void ShowTalkWindow()
		{
			_view.ShowTalkWindow();
		}

		[global::XLua.LuaCallCSharpAttribute(global::XLua.GenFlag.No)]
		public static void PlayAnimation(long characterUnitId, string animationName, float delay, float animationSpeed, float animationBlendTime)
		{
			float animationSpeed2 = ((animationSpeed != 0f) ? animationSpeed : 1f);
			float elapsTime = _elapsTime;
			global::System.Collections.Generic.List<(float, global::System.Action)> delayCommandsList = _delayCommandsList;
			global::System.Action item = async () =>
			{
				long num = characterUnitId;
				if (num != 0L)
				{
					FindNPCCharacter(num)?.PlayAnimation(animationName, animationSpeed2, animationBlendTime).Forget();
				}
				else
				{
					global::Sekai.Mysekai.PlayerAvatarPresenter player = GetPlayer();
					animationName = animationName.ToLower();
					player.PlayAnimation(animationName, animationSpeed2).Forget();
				}
			};
			(float, global::System.Action) tuple = default;
			delayCommandsList.Add((elapsTime + delay, item));
		}

		[global::XLua.LuaCallCSharpAttribute(global::XLua.GenFlag.No)]
		public static void ShowFixtureEffect(string effectName, float delay)
		{
			float elapsTime = _elapsTime;
			global::System.Collections.Generic.List<(float, global::System.Action)> delayCommandsList = _delayCommandsList;
			global::System.Action item = async () =>
			{
				_targetFixture.ShowEffect(effectName);
			};
			(float, global::System.Action) tuple = default;
			delayCommandsList.Add((elapsTime + delay, item));
		}

		[global::XLua.LuaCallCSharpAttribute(global::XLua.GenFlag.No)]
		public static void HideFixtureEffect(string effectName, float delay)
		{
			float elapsTime = _elapsTime;
			global::System.Collections.Generic.List<(float, global::System.Action)> delayCommandsList = _delayCommandsList;
			global::System.Action item = async () =>
			{
				global::System.Threading.CancellationTokenSource cancellationTokenSource = _cancellationTokenSource;
				_targetFixture.HideEffect(effectName, cancellationTokenSource.Token).Forget();
			};
			(float, global::System.Action) tuple = default;
			delayCommandsList.Add((elapsTime + delay, item));
		}

		public static void PlayFixtureGimmick(string gimmickName)
		{
			if (_targetFixture != null)
			{
				_targetFixture.SwitchGimmickFixtureState();
			}
		}

		public static void StopFixtureGimmick(string gimmickName, float delay)
		{
			if (_targetFixture != null)
			{
				float elapsTime = _elapsTime;
				global::System.Collections.Generic.List<(float, global::System.Action)> delayCommandsList = _delayCommandsList;
				global::System.Action item = async () =>
				{
					_targetFixture.SwitchGimmickFixtureState();
				};
				(float, global::System.Action) tuple = default;
				delayCommandsList.Add((elapsTime + delay, item));
			}
		}

		[global::XLua.LuaCallCSharpAttribute(global::XLua.GenFlag.No)]
		public static void ChangeFixtureTimeline(int fixtureId, string name, float time)
		{
			float elapsTime = _elapsTime;
			global::System.Collections.Generic.List<(float, global::System.Action)> delayCommandsList = _delayCommandsList;
			global::System.Action item = () =>
			{
				if (_targetFixture.FixtureId == fixtureId)
				{
					_targetFixture.ChangeFixtureCharacterTalkTimeline(name);
				}
			};
			(float, global::System.Action) tuple = default;
			delayCommandsList.Add((elapsTime + time, item));
		}

		[global::XLua.LuaCallCSharpAttribute(global::XLua.GenFlag.No)]
		public static void ChangeFixtureCharacterEye(int fixtureId, string name, float time)
		{
			float elapsTime = _elapsTime;
			global::System.Collections.Generic.List<(float, global::System.Action)> delayCommandsList = _delayCommandsList;
			global::System.Action item = () =>
			{
				if (_targetFixture.FixtureId == fixtureId)
				{
					_targetFixture.ChangeFixtureCharacterEyePattern(name);
				}
			};
			(float, global::System.Action) tuple = default;
			delayCommandsList.Add((elapsTime + time, item));
		}

		[global::XLua.LuaCallCSharpAttribute(global::XLua.GenFlag.No)]
		public static void ChangeFixtureCharacterMouth(int fixtureId, string name, float time)
		{
			float elapsTime = _elapsTime;
			global::System.Collections.Generic.List<(float, global::System.Action)> delayCommandsList = _delayCommandsList;
			global::System.Action item = () =>
			{
				if (_targetFixture.FixtureId == fixtureId)
				{
					_targetFixture.ChangeFixtureCharacterMouthPattern(name);
				}
			};
			(float, global::System.Action) tuple = default;
			delayCommandsList.Add((elapsTime + time, item));
		}

		[global::XLua.LuaCallCSharpAttribute(global::XLua.GenFlag.No)]
		public static void ShowFixtureEmoticon(int fixtureId, string name, float time, bool noPlaySe)
		{
			float elapsTime = _elapsTime;
			global::System.Collections.Generic.List<(float, global::System.Action)> delayCommandsList = _delayCommandsList;
			global::System.Action item = () =>
			{
				if (_targetFixture != null && _targetFixture.FixtureId == fixtureId)
				{
					_targetFixture.ShowEmoticon(name, !noPlaySe);
				}
			};
			(float, global::System.Action) tuple = default;
			delayCommandsList.Add((elapsTime + time, item));
		}

		[global::XLua.LuaCallCSharpAttribute(global::XLua.GenFlag.No)]
		public static void HideFixtureEmoticon(int fixtureId, float time)
		{
			float elapsTime = _elapsTime;
			global::System.Collections.Generic.List<(float, global::System.Action)> delayCommandsList = _delayCommandsList;
			global::System.Action item = () =>
			{
				if (_targetFixture != null && _targetFixture.FixtureId == fixtureId)
				{
					_targetFixture.HideEmoticon();
				}
			};
			(float, global::System.Action) tuple = default;
			delayCommandsList.Add((elapsTime + time, item));
		}

		private static global::System.Collections.IEnumerator PlayerLookAtBodyWait(float time, global::UnityEngine.Vector3 targetPosition)
		{
			global::UnityEngine.Transform viewTransform = GetPlayer().GetViewTransform();
			float epsilon = global::UnityEngine.Mathf.Epsilon;
			float num = global::System.Math.Abs(0f - time);
			float num2 = global::System.Math.Abs(time);
			float num3 = 0f;
			float num4 = num2;
			uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
			uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
			float num12;
			if (((num4 == num3) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 & num6)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num6)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num5)) : ((!(num4 > num3)) ? num3 : num4)))))) * 1E-06f > epsilon * 8f)
			{
				float num7 = global::System.Math.Abs(time);
				float num8 = 0f;
				float num9 = num7;
				uint num10 = (uint)global::System.BitConverter.SingleToInt32Bits(num9);
				uint num11 = (uint)global::System.BitConverter.SingleToInt32Bits(num8);
				num12 = ((num9 == num8) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 & num11)) : (((num10 & 0x7FFFFFFF) > 2139095040 && (num10 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040 && (num11 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040) ? (((num11 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num11)) : (((num11 & 0x7FFFFFFF) > 2139095040) ? (((num10 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num10)) : ((!(num9 > num8)) ? num8 : num9)))))) * 1E-06f;
			}
			else
			{
				num12 = epsilon * 8f;
			}
			if (num < num12)
			{
				viewTransform.LookAt(targetPosition);
			}
			else
			{
				yield return viewTransform.DOLookAt(targetPosition, time).ToAwaiter().ToUniTask()
					.ToCoroutine();
			}
		}

		private static bool ShouldSkipBodyRotation(global::Sekai.Mysekai.NPCAvatarPresenter npc)
		{
			global::Sekai.Mysekai.Timeline.FixtureTimelineData data;
			return global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Timeline.FixtureTimelineDataStore>.Instance.TryGetNPCFixtureTimelineData(npc.CharacterUnitId, out data);
		}

		[global::System.Runtime.CompilerServices.IteratorStateMachineAttribute(typeof(_003CNPCLookAtBodyWait_003Ed__91))]
		private static global::System.Collections.IEnumerator NPCLookAtBodyWait(long characterUnitId, global::UnityEngine.Vector3 targetPosition, float time)
		{
			_003CNPCLookAtBodyWait_003Ed__91 obj = new _003CNPCLookAtBodyWait_003Ed__91(0);
			obj.characterUnitId = characterUnitId;
			obj.targetPosition.y = targetPosition.y;
			obj.targetPosition.z = targetPosition.z;
			obj.time = time;
			obj.targetPosition.x = targetPosition.x;
			return obj;
		}

		private static global::System.Collections.IEnumerator PlayerWaitLocalRotateBody(float amount, float time)
		{
			global::UnityEngine.Transform viewTransform = GetPlayer().GetViewTransform();
			float epsilon = global::UnityEngine.Mathf.Epsilon;
			float num = global::System.Math.Abs(0f - time);
			float num2 = global::System.Math.Abs(time);
			float num3 = 0f;
			float num4 = num2;
			uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
			uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
			float num12;
			if (((num4 == num3) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 & num6)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num6)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num5)) : ((!(num4 > num3)) ? num3 : num4)))))) * 1E-06f > epsilon * 8f)
			{
				float num7 = global::System.Math.Abs(time);
				float num8 = 0f;
				float num9 = num7;
				uint num10 = (uint)global::System.BitConverter.SingleToInt32Bits(num9);
				uint num11 = (uint)global::System.BitConverter.SingleToInt32Bits(num8);
				num12 = ((num9 == num8) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 & num11)) : (((num10 & 0x7FFFFFFF) > 2139095040 && (num10 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040 && (num11 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040) ? (((num11 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num11)) : (((num11 & 0x7FFFFFFF) > 2139095040) ? (((num10 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num10)) : ((!(num9 > num8)) ? num8 : num9)))))) * 1E-06f;
			}
			else
			{
				num12 = epsilon * 8f;
			}
			if (num < num12)
			{
				viewTransform.localRotation = global::UnityEngine.Quaternion.Euler(0f, amount, 0f);
			}
			else
			{
				yield return global::DG.Tweening.ShortcutExtensions.DOLocalRotate(viewTransform, new global::UnityEngine.Vector3
				{
					y = amount
				}, time, global::DG.Tweening.RotateMode.LocalAxisAdd);
			}
		}

		private static global::System.Collections.IEnumerator NPCLocalRotateBodyWait(long characterUnitId, float amount, float time)
		{
			global::Sekai.Mysekai.NPCAvatarPresenter nPCAvatarPresenter = FindNPCCharacter(characterUnitId);
			if (nPCAvatarPresenter == null)
			{
				yield break;
			}
			bool flag = ShouldSkipBodyRotation(nPCAvatarPresenter);
			float epsilon = global::UnityEngine.Mathf.Epsilon;
			if (flag)
			{
				float num = global::System.Math.Abs(0f - time);
				float num2 = global::System.Math.Abs(time);
				float num3 = 0f;
				float num4 = num2;
				uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
				uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
				float num12;
				if (((num4 == num3) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 & num6)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num6)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num5)) : ((!(num4 > num3)) ? num3 : num4)))))) * 1E-06f > epsilon * 8f)
				{
					float num7 = global::System.Math.Abs(time);
					float num8 = 0f;
					float num9 = num7;
					uint num10 = (uint)global::System.BitConverter.SingleToInt32Bits(num9);
					uint num11 = (uint)global::System.BitConverter.SingleToInt32Bits(num8);
					num12 = ((num9 == num8) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 & num11)) : (((num10 & 0x7FFFFFFF) > 2139095040 && (num10 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040 && (num11 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040) ? (((num11 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num11)) : (((num11 & 0x7FFFFFFF) > 2139095040) ? (((num10 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num10)) : ((!(num9 > num8)) ? num8 : num9)))))) * 1E-06f;
				}
				else
				{
					num12 = epsilon * 8f;
				}
				if (!(num < num12))
				{
					yield return new global::UnityEngine.WaitForSeconds(time);
				}
				yield break;
			}
			float num13 = global::System.Math.Abs(0f - time);
			float num14 = global::System.Math.Abs(time);
			float num15 = 0f;
			float num16 = num14;
			uint num17 = (uint)global::System.BitConverter.SingleToInt32Bits(num16);
			uint num18 = (uint)global::System.BitConverter.SingleToInt32Bits(num15);
			float num24;
			if (((num16 == num15) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 & num18)) : (((num17 & 0x7FFFFFFF) > 2139095040 && (num17 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 | 0x400000)) : (((num18 & 0x7FFFFFFF) > 2139095040 && (num18 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : (((num17 & 0x7FFFFFFF) > 2139095040) ? (((num18 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num18)) : (((num18 & 0x7FFFFFFF) > 2139095040) ? (((num17 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num17)) : ((!(num16 > num15)) ? num15 : num16)))))) * 1E-06f > epsilon * 8f)
			{
				float num19 = global::System.Math.Abs(time);
				float num20 = 0f;
				float num21 = num19;
				uint num22 = (uint)global::System.BitConverter.SingleToInt32Bits(num21);
				uint num23 = (uint)global::System.BitConverter.SingleToInt32Bits(num20);
				num24 = ((num21 == num20) ? global::System.BitConverter.Int32BitsToSingle((int)(num22 & num23)) : (((num22 & 0x7FFFFFFF) > 2139095040 && (num22 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num22 | 0x400000)) : (((num23 & 0x7FFFFFFF) > 2139095040 && (num23 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num23 | 0x400000)) : (((num22 & 0x7FFFFFFF) > 2139095040) ? (((num23 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num22 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num23)) : (((num23 & 0x7FFFFFFF) > 2139095040) ? (((num22 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num23 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num22)) : ((!(num21 > num20)) ? num20 : num21)))))) * 1E-06f;
			}
			else
			{
				num24 = epsilon * 8f;
			}
			if (num13 < num24)
			{
				nPCAvatarPresenter.SetLocalRotation(global::UnityEngine.Quaternion.Euler(0f, amount, 0f));
			}
			else
			{
				yield return nPCAvatarPresenter.DoLookAtAsync(new global::UnityEngine.Vector3
				{
					y = amount
				}, time);
			}
		}

		private static (bool isFound, global::UnityEngine.Vector3 position) GetTargetPosition(long targetCharacterUnitId)
		{
			float z;
			float y2;
			float x2;
			bool item;
			if (targetCharacterUnitId != 0L)
			{
				global::Sekai.Mysekai.NPCAvatarPresenter nPCAvatarPresenter = FindNPCCharacter(targetCharacterUnitId);
				if (nPCAvatarPresenter == null)
				{
					goto IL_00fa;
				}
				global::UnityEngine.Vector3 position = nPCAvatarPresenter.Position;
				float x = position.x;
				float y = position.y;
				z = position.z;
				y2 = y;
				x2 = x;
				item = true;
			}
			else
			{
				global::Sekai.Mysekai.PlayerAvatarPresenter player = GetPlayer();
				if (player == null)
				{
					goto IL_00fa;
				}
				global::UnityEngine.Vector3 position2 = player.Position;
				float x3 = position2.x;
				float y3 = position2.y;
				z = position2.z;
				y2 = y3;
				x2 = x3;
				item = true;
			}
			goto IL_0133;
			IL_00fa:
			x2 = global::UnityEngine.Vector3.zero.x;
			y2 = global::UnityEngine.Vector3.zero.y;
			z = global::UnityEngine.Vector3.zero.z;
			item = false;
			IL_0133:
			(bool, global::UnityEngine.Vector3) result = default;
			result = (item, new global::UnityEngine.Vector3
			{
				x = x2,
				y = y2,
				z = z
			});
			return result;
		}

		public void Skip()
		{
			Dispose();
		}

		public void Dispose()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.StopVoiceAll();
			if (_cancellationTokenSource != null && !_cancellationTokenSource.IsCancellationRequested)
			{
				_cancellationTokenSource.Cancel();
				_cancellationTokenSource.Dispose();
			}
			if (global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance != null)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Remove(global::Sekai.Mysekai.MysekaiEventType.Gesture, OnGesture);
			}
			DisposeScenarioAssetBundle();
			xLuaMainFuncIEnumerator = null;
		}

		[global::XLua.LuaCallCSharpAttribute(global::XLua.GenFlag.No)]
		public static async global::Cysharp.Threading.Tasks.UniTask PlayFixtureVoice(string cueName, int fixtureId)
		{
			if (_isPlayVoice)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.StopVoiceAll();
			}
			if (_targetFixture != null)
			{
				if (fixtureId == _targetFixture.FixtureId)
				{
					await PlayFixtureVoiceInMysekai(cueName, fixtureId);
				}
			}
			else
			{
				PlayFixtureVoiceInOutGame(cueName);
			}
		}

		private static void PlayFixtureVoiceInOutGame(string cueName)
		{
			if (_isPlayVoice)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.StopVoiceAll();
			}
			if (global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.ExistsCueName(cueName))
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlayVoice(cueName, 1f, (global::CriWare.CriAtomExOutputAnalyzer analyzer) =>
				{
					_analyzer = analyzer;
				});
			}
		}

		private static async global::Cysharp.Threading.Tasks.UniTask PlayFixtureVoiceInMysekai(string cueName, int fixtureId)
		{
			if (_targetFixture == null || _targetFixture.FixtureId != fixtureId)
			{
				return;
			}
			uint id = 0u;
			if (global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.ExistsCueName(cueName))
			{
				id = global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlayVoice(cueName, 1f, (global::CriWare.CriAtomExOutputAnalyzer analyzer) =>
				{
					_analyzer = analyzer;
				}, () =>
				{
					_targetFixture.StopLipSync();
				}, () =>
				{
					_targetFixture.StopLipSync();
				});
			}
			try
			{
				await global::Cysharp.Threading.Tasks.UniTask.Yield();
				if (_isPlayVoice)
				{
					_view.SetIsPlayingVoice(flag: true);
				}
				if (id != 0)
				{
					_targetFixture.StartLipSync(_analyzer);
					return;
				}
				_targetFixture.StartLipSync(_analyzer);
				await global::Cysharp.Threading.Tasks.UniTask.WaitWhile(() => _view.IsPlayingTextAnimation, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, _cancellationTokenSource.Token);
				_targetFixture.StopLipSync();
			}
			finally
			{
				_view.SetIsPlayingVoice(flag: false);
			}
		}

		[global::XLua.LuaCallCSharpAttribute(global::XLua.GenFlag.No)]
		public static void LookAtToPlayer(int fixtureId, float time)
		{
			if (_targetFixture != null && _targetFixture.FixtureId == fixtureId)
			{
				_targetFixture.LookAtToPlayer(time);
			}
		}

		[global::XLua.LuaCallCSharpAttribute(global::XLua.GenFlag.No)]
		public static void LookAtToNpc(int fixtureId, int unitId, float time)
		{
			if (_targetFixture != null && _targetFixture.FixtureId == fixtureId)
			{
				_targetFixture.LookAtToNpc(unitId, time);
			}
		}

		[global::XLua.LuaCallCSharpAttribute(global::XLua.GenFlag.No)]
		public static void ResetDirection(int fixtureId, float time)
		{
			if (_targetFixture != null && _targetFixture.FixtureId == fixtureId)
			{
				_targetFixture.ResetDirection(time);
			}
		}
	}
}
