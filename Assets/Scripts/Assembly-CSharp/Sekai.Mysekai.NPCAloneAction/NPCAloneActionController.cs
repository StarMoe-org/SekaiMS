using System;
using System.Buffers;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading;
using CP;
using Cysharp.Text;
using Cysharp.Threading.Tasks;
using Sekai.ApiData;
using UnityEngine;
using XLua;

namespace Sekai.Mysekai.NPCAloneAction
{
	[global::XLua.LuaCallCSharpAttribute(global::XLua.GenFlag.No)]
	public class NPCAloneActionController
	{
		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private sealed class _003CNPCLookAtBodyWait_003Ed__22 : global::System.Collections.Generic.IEnumerator<object>, global::System.Collections.IEnumerator, global::System.IDisposable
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
			public _003CNPCLookAtBodyWait_003Ed__22(int _003C_003E1__state)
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
					if (!IsEnableExecute())
					{
						break;
					}
					global::Sekai.Mysekai.NPCAvatarPresenter nPCAvatarPresenter = FindNPCCharacter(characterUnitId);
					if (nPCAvatarPresenter != null && nPCAvatarPresenter.CurrentStateType == global::Sekai.Mysekai.NPCActionStateType.Rest)
					{
						float num = time;
						global::UnityEngine.Vector3 towards = targetPosition;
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
							_003C_003E2__current = nPCAvatarPresenter.DoLookAtAsync(towards, time);
							_003C_003E1__state = 1;
							return true;
						}
						nPCAvatarPresenter.LookAt(towards);
					}
					break;
				}
				case 1:
					_003C_003E1__state = -1;
					break;
				}
				return false;
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			void global::System.Collections.IEnumerator.Reset()
			{
				throw new global::System.NotSupportedException();
			}
		}

		private global::Sekai.Mysekai.XLuaGlobalDelegate.FuncIEnumerator xLuaMainFuncIEnumerator;

		private static global::XLua.LuaEnv _luaEnv;

		private static global::System.Collections.Generic.Dictionary<int, bool> _isEndLuaDictionary = new global::System.Collections.Generic.Dictionary<int, bool>();

		public static void InitializeEnv()
		{
			_luaEnv = new global::XLua.LuaEnv();
			_luaEnv.AddLoader(AssetBundleLoader);
			object[] array = _luaEnv.DoString("require 'defines.lua.txt'");
			object[] array2 = _luaEnv.DoString("require 'lib.lua.txt'");
			object[] array3 = _luaEnv.DoString("require 'lib_for_scripter.lua.txt'");
			_luaEnv.DoString("require 'xluautil.lua.txt'");
		}

		[global::XLua.DoNotGenAttribute]
		public async global::Cysharp.Threading.Tasks.UniTask Execute(int characterUnitId, global::System.Threading.CancellationToken ct = default(global::System.Threading.CancellationToken))
		{
			if (_isEndLuaDictionary.TryGetValue(characterUnitId, out var _))
			{
				_isEndLuaDictionary[characterUnitId] = false;
			}
			else
			{
				_isEndLuaDictionary.Add(characterUnitId, value: false);
			}
			string text = await GetTextContent(characterUnitId, ct);
			if (string.IsNullOrEmpty(text))
			{
				global::CP.LogUtility.LogError($"一人行動用アセット character: {characterUnitId}のファイルは存在しませんでした");
				return;
			}
			_luaEnv = CreateStartLuaMethod(text);
			await PlayAsync(characterUnitId, ct);
		}

		private async global::Cysharp.Threading.Tasks.UniTask PlayAsync(int characterUnitId, global::System.Threading.CancellationToken ct)
		{
			if (_isEndLuaDictionary[characterUnitId])
			{
				return;
			}
			xLuaMainFuncIEnumerator = _luaEnv.Global.Get<global::Sekai.Mysekai.XLuaGlobalDelegate.FuncIEnumerator>("start");
			try
			{
				global::Cysharp.Threading.Tasks.UniTask uniTask = xLuaMainFuncIEnumerator().ToUniTask(global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, ct);
				global::Cysharp.Threading.Tasks.UniTask uniTask2 = global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => xLuaMainFuncIEnumerator == null, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, ct);
				await global::Cysharp.Threading.Tasks.UniTask.WhenAny(uniTask, uniTask2).AttachExternalCancellation(ct);
			}
			catch (global::System.Exception arg)
			{
				global::UnityEngine.Debug.LogError($"エラー発生 一人行動 character ID:.id{characterUnitId},  {arg}");
			}
		}

		private global::XLua.LuaEnv CreateStartLuaMethod(string scenario)
		{
			global::Cysharp.Text.Utf8ValueStringBuilder utf8ValueStringBuilder = global::Cysharp.Text.ZString.CreateUtf8StringBuilder();
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::Cysharp.Text.Utf8ValueStringBuilder).TypeHandle);
			try
			{
				utf8ValueStringBuilder.Clear();
				utf8ValueStringBuilder.AppendFormat("function start() return xLuaUtils.cs_generator(function() {0} end) end", scenario);
				byte[] array = global::System.Buffers.ArrayPool<byte>.Shared.Rent(utf8ValueStringBuilder.Length);
				if (utf8ValueStringBuilder.TryCopyTo(array, out var _))
				{
					global::XLua.LuaEnv luaEnv = _luaEnv;
					global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::Cysharp.Text.Utf8ValueStringBuilder).TypeHandle);
					object[] array2 = luaEnv.DoString(array, utf8ValueStringBuilder.Length);
				}
				else
				{
					global::CP.LogUtility.LogError("LuaEnvが実行できませんでした");
				}
				global::System.Buffers.ArrayPool<byte>.Shared.Return(array);
			}
			finally
			{
				global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::Cysharp.Text.Utf8ValueStringBuilder).TypeHandle);
				utf8ValueStringBuilder.Dispose();
			}
			return _luaEnv;
		}

		private static byte[] AssetBundleLoader(ref string filePath)
		{
			global::UnityEngine.TextAsset textAsset = global::Sekai.AssetBundleUtility.LoadAsset<global::UnityEngine.TextAsset>("mysekai/character_alone_action", filePath);
			if (textAsset != null)
			{
				return textAsset.bytes;
			}
			return null;
		}

		[global::XLua.DoNotGenAttribute]
		public void Dispose(int characterUnitId)
		{
			_isEndLuaDictionary[characterUnitId] = true;
			xLuaMainFuncIEnumerator = null;
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.FindNPC(characterUnitId)?.HideEmoticonAsync().Forget();
		}

		private async global::Cysharp.Threading.Tasks.UniTask<string> GetTextContent(int characterUnitId, global::System.Threading.CancellationToken ct)
		{
			global::Sekai.ApiData.MasterMysekaiCharacterTalkSoloAction masterMysekaiNPCAloneAction = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiNPCAloneAction(characterUnitId);
			string result;
			if (masterMysekaiNPCAloneAction != null)
			{
				global::UnityEngine.TextAsset textAsset = await global::Sekai.AssetBundleUtility.LoadOrDownloadAsset_Old<global::UnityEngine.TextAsset>("mysekai/character_alone_action", masterMysekaiNPCAloneAction.lua + ".lua.txt", disposeAssetBundle: false, ct);
				result = ((textAsset == null) ? null : textAsset.text);
			}
			else
			{
				global::CP.LogUtility.LogError("指定されたキャラクターの一人行動マスタは存在しませんでした");
				result = null;
			}
			return result;
		}

		[global::XLua.LuaCallCSharpAttribute(global::XLua.GenFlag.No)]
		public static void ChangeAnimation(int characterUnitId, string animName, float animationSpeed, bool playEndMotion, float animationBlendTime)
		{
			if (!_isEndLuaDictionary[characterUnitId] && IsEnableExecute())
			{
				global::Sekai.Mysekai.NPCAvatarPresenter nPCAvatarPresenter = FindNPCCharacter(characterUnitId);
				if (nPCAvatarPresenter != null && nPCAvatarPresenter.CurrentStateType == global::Sekai.Mysekai.NPCActionStateType.Rest)
				{
					nPCAvatarPresenter.ChangeAnimation(animName, hasExitTime: false, animationBlendTime, (animationSpeed != 0f) ? animationSpeed : 1f, playEndMotion).Forget();
				}
			}
		}

		private static global::Sekai.Mysekai.NPCAvatarPresenter FindNPCCharacter(long characterUnitId)
		{
			return global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.NPCList.FirstOrDefault((global::Sekai.Mysekai.NPCAvatarPresenter character) =>
			{
				int characterUnitId2 = character.CharacterUnitId;
				return characterUnitId == characterUnitId2;
			});
		}

		[global::XLua.LuaCallCSharpAttribute(global::XLua.GenFlag.No)]
		public static void ShowEmoticon(int characterUnitId, string name, bool notPlaySe)
		{
			if (!_isEndLuaDictionary[characterUnitId] && IsEnableExecute())
			{
				global::Sekai.Mysekai.NPCAvatarPresenter nPCAvatarPresenter = FindNPCCharacter(characterUnitId);
				if (nPCAvatarPresenter != null && nPCAvatarPresenter.CurrentStateType == global::Sekai.Mysekai.NPCActionStateType.Rest)
				{
					nPCAvatarPresenter.ShowEmoticonAsync(name, null, !notPlaySe).Forget();
				}
			}
		}

		[global::XLua.LuaCallCSharpAttribute(global::XLua.GenFlag.No)]
		public static void HideEmoticon(int characterUnitId)
		{
			if (!_isEndLuaDictionary[characterUnitId] && IsEnableExecute())
			{
				global::Sekai.Mysekai.NPCAvatarPresenter nPCAvatarPresenter = FindNPCCharacter(characterUnitId);
				if (nPCAvatarPresenter != null && nPCAvatarPresenter.CurrentStateType == global::Sekai.Mysekai.NPCActionStateType.Rest)
				{
					nPCAvatarPresenter.HideEmoticonAsync().Forget();
				}
			}
		}

		[global::XLua.LuaCallCSharpAttribute(global::XLua.GenFlag.No)]
		public static void ShowTweet(int characterUnitId, string text)
		{
			if (!_isEndLuaDictionary[characterUnitId] && IsEnableExecute())
			{
				global::Sekai.Mysekai.NPCAvatarPresenter nPCAvatarPresenter = FindNPCCharacter(characterUnitId);
				if (nPCAvatarPresenter.CurrentStateType == global::Sekai.Mysekai.NPCActionStateType.Rest)
				{
					global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(global::Sekai.Mysekai.MysekaiEventType.TweetUI, new global::Sekai.Mysekai.TweetHUDEvent(global::Sekai.Mysekai.MysekaiEventType.TweetUI, characterUnitId, text, state: true, nPCAvatarPresenter.GetViewTransform(), nPCAvatarPresenter.CurrentSiteType));
				}
			}
		}

		[global::XLua.LuaCallCSharpAttribute(global::XLua.GenFlag.No)]
		public static void HideTweet(int characterUnitId)
		{
			if (!_isEndLuaDictionary[characterUnitId] && IsEnableExecute())
			{
				global::Sekai.Mysekai.NPCAvatarPresenter nPCAvatarPresenter = FindNPCCharacter(characterUnitId);
				if (nPCAvatarPresenter.CurrentStateType == global::Sekai.Mysekai.NPCActionStateType.Rest)
				{
					global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(global::Sekai.Mysekai.MysekaiEventType.TweetUI, new global::Sekai.Mysekai.TweetHUDEvent(global::Sekai.Mysekai.MysekaiEventType.TweetUI, characterUnitId, string.Empty, state: false, nPCAvatarPresenter.GetViewTransform(), nPCAvatarPresenter.CurrentSiteType));
				}
			}
		}

		[global::XLua.LuaCallCSharpAttribute(global::XLua.GenFlag.No)]
		public static global::System.Collections.IEnumerator WaitTime(int characterUnitId, float time, bool enableClickSkip)
		{
			if (!_isEndLuaDictionary[characterUnitId])
			{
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
				yield return global::Cysharp.Threading.Tasks.UniTask.Delay(millisecondsDelay).ToCoroutine();
			}
		}

		[global::XLua.LuaCallCSharpAttribute(global::XLua.GenFlag.No)]
		public static int GetPhenomenaId()
		{
			return global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.SiteEnvironmentManager>.Instance.CurrentPhenomenaId;
		}

		[global::XLua.LuaCallCSharpAttribute(global::XLua.GenFlag.No)]
		public static int GetCurrentSiteType(int characterUnitId)
		{
			return (int)FindNPCCharacter(characterUnitId).CurrentSiteType;
		}

		[global::XLua.LuaCallCSharpAttribute(global::XLua.GenFlag.No)]
		public static global::System.Collections.IEnumerator WaitLookAtBody(int characterUnitId, int targetCharacterUnitId, int time)
		{
			if (!_isEndLuaDictionary[characterUnitId] && IsEnableExecute())
			{
				(bool, global::UnityEngine.Vector3) targetPosition = GetTargetPosition(targetCharacterUnitId);
				if (!targetPosition.Item1)
				{
					global::CP.LogUtility.LogError($"ターゲットが見つかりませんでした。{targetCharacterUnitId}");
				}
				else
				{
					yield return NPCLookAtBodyWait(characterUnitId, targetPosition.Item2, time);
				}
			}
		}

		[global::XLua.LuaCallCSharpAttribute(global::XLua.GenFlag.No)]
		public static void LookAtBody(int characterUnitId, int targetCharacterUnitId, int time)
		{
			if (!_isEndLuaDictionary[characterUnitId] && IsEnableExecute())
			{
				(bool, global::UnityEngine.Vector3) targetPosition = GetTargetPosition(targetCharacterUnitId);
				if (!targetPosition.Item1)
				{
					global::CP.LogUtility.LogError($"ターゲットが見つかりませんでした。{targetCharacterUnitId}");
				}
				else
				{
					NPCLookAtBodyWait(characterUnitId, targetPosition.Item2, time).ToUniTask().Forget();
				}
			}
		}

		private static (bool isFound, global::UnityEngine.Vector3 position) GetTargetPosition(long targetCharacterUnitId)
		{
			global::Sekai.Mysekai.NPCAvatarPresenter nPCAvatarPresenter = FindNPCCharacter(targetCharacterUnitId);
			float z;
			float y2;
			float x2;
			if (nPCAvatarPresenter != null)
			{
				global::UnityEngine.Vector3 position = nPCAvatarPresenter.Position;
				float x = position.x;
				float y = position.y;
				z = position.z;
				y2 = y;
				x2 = x;
			}
			else
			{
				x2 = global::UnityEngine.Vector3.zero.x;
				y2 = global::UnityEngine.Vector3.zero.y;
				z = global::UnityEngine.Vector3.zero.z;
			}
			(bool, global::UnityEngine.Vector3) result = default;
			result = (nPCAvatarPresenter != null, new global::UnityEngine.Vector3
			{
				x = x2,
				y = y2,
				z = z
			});
			return result;
		}

		[global::System.Runtime.CompilerServices.IteratorStateMachineAttribute(typeof(_003CNPCLookAtBodyWait_003Ed__22))]
		private static global::System.Collections.IEnumerator NPCLookAtBodyWait(long characterUnitId, global::UnityEngine.Vector3 targetPosition, float time)
		{
			_003CNPCLookAtBodyWait_003Ed__22 obj = new _003CNPCLookAtBodyWait_003Ed__22(0);
			obj.characterUnitId = characterUnitId;
			obj.targetPosition.y = targetPosition.y;
			obj.targetPosition.z = targetPosition.z;
			obj.time = time;
			obj.targetPosition.x = targetPosition.x;
			return obj;
		}

		[global::XLua.LuaCallCSharpAttribute(global::XLua.GenFlag.No)]
		public static global::System.Collections.IEnumerator LookAtPlayer(int characterUnitId, int time)
		{
			if (!_isEndLuaDictionary[characterUnitId] && IsEnableExecute())
			{
				yield return NPCLookAtBodyWait(characterUnitId, GetPlayer().Position, time);
			}
		}

		private static global::Sekai.Mysekai.PlayerAvatarPresenter GetPlayer()
		{
			return global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player;
		}

		[global::XLua.LuaCallCSharpAttribute(global::XLua.GenFlag.No)]
		public static void ChangeNPCEye(int characterUnitId, string name)
		{
			if (!_isEndLuaDictionary[characterUnitId] && IsEnableExecute())
			{
				global::Sekai.Mysekai.NPCAvatarPresenter nPCAvatarPresenter = FindNPCCharacter(characterUnitId);
				if (nPCAvatarPresenter != null && nPCAvatarPresenter.CurrentStateType == global::Sekai.Mysekai.NPCActionStateType.Rest)
				{
					nPCAvatarPresenter.ChangeEyePattern(name);
				}
			}
		}

		[global::XLua.LuaCallCSharpAttribute(global::XLua.GenFlag.No)]
		public static void ChangeNPCMouth(int characterUnitId, string name)
		{
			if (!_isEndLuaDictionary[characterUnitId] && IsEnableExecute())
			{
				global::Sekai.Mysekai.NPCAvatarPresenter nPCAvatarPresenter = FindNPCCharacter(characterUnitId);
				if (nPCAvatarPresenter != null && nPCAvatarPresenter.CurrentStateType == global::Sekai.Mysekai.NPCActionStateType.Rest)
				{
					nPCAvatarPresenter.ChangeLipSyncPattern(name);
				}
			}
		}

		[global::XLua.LuaCallCSharpAttribute(global::XLua.GenFlag.No)]
		public static bool IsEnd(int characterUnitId)
		{
			return _isEndLuaDictionary[characterUnitId];
		}

		[global::XLua.LuaCallCSharpAttribute(global::XLua.GenFlag.No)]
		public static void ChangeAnimationWithSuffixAsync(int characterUnitId, string animName, float animationSpeed, bool playEndMotion, float animationBlendTime, int motionSuffixType)
		{
			if (!_isEndLuaDictionary[characterUnitId] && IsEnableExecute())
			{
				FindNPCCharacter(characterUnitId)?.ChangeAnimationWithSuffixAsync(animName, hasExitTime: false, (global::Sekai.Mysekai.NPCAvatarMotioSuffixType)motionSuffixType, animationBlendTime, (animationSpeed != 0f) ? animationSpeed : 1f, playEndMotion).Forget();
			}
		}

		private static bool IsEnableExecute()
		{
			return global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.GameStateManager>.Instance.CurrentType != global::Sekai.Mysekai.GameStateType.CutScene;
		}
	}
}
