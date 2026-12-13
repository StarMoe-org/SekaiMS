using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.ApiData;
using UnityEngine;
using XLua;

namespace Sekai.Mysekai.SomeCharacterCommunication
{
	[global::XLua.LuaCallCSharpAttribute(global::XLua.GenFlag.No)]
	public class NPCAvatarSomeCharacterCommunicationLuaController : global::System.IDisposable
	{
		private static global::XLua.LuaEnv _luaEnv;

		private global::Sekai.Mysekai.XLuaGlobalDelegate.FuncIEnumerator xLuaMainFuncIEnumerator;

		private global::System.Threading.CancellationTokenSource _cancellationTokenSource;

		private global::System.Action _onCompleted;

		private static global::System.Collections.Generic.IList<global::Sekai.Mysekai.NPCAvatarPresenter> _characterList = new global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter>();

		private static global::System.Collections.Generic.HashSet<int> _executeCharacters;

		private static global::System.Collections.Generic.HashSet<int> _chachedMasterIds;

		private int _characterUnitId;

		[global::XLua.LuaCallCSharpAttribute(global::XLua.GenFlag.No)]
		public static bool IsDisposed { get; set; }

		public static int ExecuteCount { get; set; } = 0;

		[global::XLua.DoNotGenAttribute]
		public static void InitializeEnv()
		{
			_luaEnv = new global::XLua.LuaEnv();
			_executeCharacters = new global::System.Collections.Generic.HashSet<int>();
			_chachedMasterIds = new global::System.Collections.Generic.HashSet<int>();
		}

		public static void DisposeEnv()
		{
			if (_luaEnv != null)
			{
				try
				{
					_luaEnv.Dispose();
				}
				catch (global::System.Exception ex)
				{
					if (!(ex is global::System.InvalidOperationException))
					{
						throw ex;
					}
				}
				_luaEnv = null;
			}
			_executeCharacters = null;
			_chachedMasterIds = null;
			_characterList = new global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter>();
		}

		[global::XLua.DoNotGenAttribute]
		public async global::Cysharp.Threading.Tasks.UniTask SetUpAndPlayAsync(int characterUnitId, global::System.Action onCompleted = null)
		{
			_characterUnitId = characterUnitId;
			IsDisposed = false;
			global::Sekai.ApiData.MasterMysekaiCharacterTalkTogetherCommunication masterMysekaiCharacterTalkTogetherCommunication = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiCharacterTalkTogetherCommunication(characterUnitId);
			if (masterMysekaiCharacterTalkTogetherCommunication == null)
			{
				return;
			}
			_cancellationTokenSource = new global::System.Threading.CancellationTokenSource();
			_onCompleted = onCompleted;
			_characterList = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.NPCList;
			string content = GetContent(masterMysekaiCharacterTalkTogetherCommunication);
			if (string.IsNullOrEmpty(content))
			{
				global::CP.LogUtility.LogError($"TalkId:{masterMysekaiCharacterTalkTogetherCommunication.id}のファイルは存在しませんでした");
				_onCompleted?.Invoke();
				return;
			}
			if (!_executeCharacters.Contains(characterUnitId))
			{
				_executeCharacters.Add(characterUnitId);
			}
			if (!_chachedMasterIds.Contains(masterMysekaiCharacterTalkTogetherCommunication.id))
			{
				SetupLuaEnv(masterMysekaiCharacterTalkTogetherCommunication.id, content);
				_chachedMasterIds.Add(masterMysekaiCharacterTalkTogetherCommunication.id);
			}
			await Play(masterMysekaiCharacterTalkTogetherCommunication.id);
			_onCompleted?.Invoke();
		}

		private async global::Cysharp.Threading.Tasks.UniTask Play(int id)
		{
			int num = ExecuteCount;
			global::XLua.LuaEnv luaEnv = _luaEnv;
			ExecuteCount = num + 1;
			xLuaMainFuncIEnumerator = luaEnv.Global.Get<global::Sekai.Mysekai.XLuaGlobalDelegate.FuncIEnumerator>($"start{id}");
			using global::System.Threading.CancellationTokenSource linkedCts = global::System.Threading.CancellationTokenSource.CreateLinkedTokenSource(_cancellationTokenSource.Token);
			try
			{
				global::Cysharp.Threading.Tasks.UniTask<bool> mainTask = xLuaMainFuncIEnumerator().ToUniTask(global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, linkedCts.Token).SuppressCancellationThrow().Preserve();
				global::Cysharp.Threading.Tasks.UniTask<bool> nullTask = global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => xLuaMainFuncIEnumerator == null, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, linkedCts.Token).SuppressCancellationThrow().Preserve();
				try
				{
					await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => mainTask.Status != global::Cysharp.Threading.Tasks.UniTaskStatus.Pending || nullTask.Status != global::Cysharp.Threading.Tasks.UniTaskStatus.Pending, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, linkedCts.Token).SuppressCancellationThrow();
				}
				finally
				{
					linkedCts.Cancel();
				}
				await global::Cysharp.Threading.Tasks.UniTask.WhenAll(mainTask, nullTask);
			}
			catch (global::System.Exception)
			{
			}
		}

		private void SetupLuaEnv(int id, string scenario)
		{
			_luaEnv.AddLoader(AssetBundleLoader);
			object[] array = _luaEnv.DoString("require 'defines.lua.txt'");
			object[] array2 = _luaEnv.DoString("require 'lib.lua.txt'");
			object[] array3 = _luaEnv.DoString("require 'lib_for_scripter.lua.txt'");
			object[] array4 = _luaEnv.DoString("require 'xluautil.lua.txt'");
			object[] array5 = _luaEnv.DoString($"function start{id}() return xLuaUtils.cs_generator(function() {scenario} end) end");
		}

		private byte[] AssetBundleLoader(ref string filePath)
		{
			global::UnityEngine.TextAsset textAsset = global::Sekai.AssetBundleUtility.LoadAsset<global::UnityEngine.TextAsset>("mysekai/some_character_communication", filePath);
			if (textAsset != null)
			{
				return textAsset.bytes;
			}
			return null;
		}

		private string GetContent(global::Sekai.ApiData.MasterMysekaiCharacterTalkTogetherCommunication masterCommunication)
		{
			global::UnityEngine.TextAsset textAsset = global::Sekai.AssetBundleUtility.LoadAsset<global::UnityEngine.TextAsset>("mysekai/some_character_communication", masterCommunication.lua + ".lua.txt");
			if (textAsset == null)
			{
				return null;
			}
			return textAsset.text;
		}

		private void OnComplete()
		{
			_onCompleted?.Invoke();
		}

		[global::XLua.DoNotGenAttribute]
		public void Dispose()
		{
			int num = ExecuteCount;
			global::System.Collections.Generic.HashSet<int> executeCharacters = _executeCharacters;
			ExecuteCount = num + -1;
			if (executeCharacters.Contains(_characterUnitId))
			{
				bool flag = _executeCharacters.Remove(_characterUnitId);
			}
			HideCharacterEmoticons();
			if (ExecuteCount <= 0)
			{
				IsDisposed = true;
			}
			global::System.Threading.CancellationTokenSource cancellationTokenSource = _cancellationTokenSource;
			if (cancellationTokenSource != null && !cancellationTokenSource.IsCancellationRequested)
			{
				_cancellationTokenSource.Cancel();
				_cancellationTokenSource.Dispose();
			}
			xLuaMainFuncIEnumerator = null;
			WaitForEndLua(OnEndSomeCharacterCommunication).Forget();
		}

		private void OnEndSomeCharacterCommunication()
		{
			HideCharacterEmoticons();
		}

		private void HideCharacterEmoticons()
		{
			foreach (global::Sekai.Mysekai.NPCAvatarPresenter character in _characterList)
			{
				character.HideEmoticonAsync().Forget();
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask WaitForEndLua(global::System.Action onEnd)
		{
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => _luaEnv == null || _luaEnv.translator.AllDelegateBridgeReleased());
			onEnd?.Invoke();
		}

		[global::XLua.LuaCallCSharpAttribute(global::XLua.GenFlag.No)]
		public static global::System.Collections.IEnumerator WaitTime(float time)
		{
			float elapseTime = 0f;
			float num = 0f;
			while (num < time && !IsDisposed)
			{
				yield return null;
				float num2 = elapseTime;
				float deltaTime = global::UnityEngine.Time.deltaTime;
				elapseTime = num2 + deltaTime;
				num = num2 + deltaTime;
			}
		}

		[global::XLua.LuaCallCSharpAttribute(global::XLua.GenFlag.No)]
		public static void ChangeAnimation(long characterUnitId, string animName, float animationSpeed, bool playEndMotion, float animationBlendTime)
		{
			if (!IsDisposed && _executeCharacters.Contains((int)(characterUnitId & 0xFFFFFFFFL)))
			{
				FindNPCCharacter(characterUnitId)?.ChangeAnimation(animName, hasExitTime: false, animationBlendTime, (animationSpeed != 0f) ? animationSpeed : 1f, playEndMotion).Forget();
			}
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

		[global::XLua.LuaCallCSharpAttribute(global::XLua.GenFlag.No)]
		public static void ChangeNPCEye(long characterUnitId, string name)
		{
			if (!IsDisposed && _executeCharacters.Contains((int)(characterUnitId & 0xFFFFFFFFL)))
			{
				global::Sekai.Mysekai.NPCAvatarPresenter nPCAvatarPresenter = FindNPCCharacter(characterUnitId);
				if (nPCAvatarPresenter != null && !nPCAvatarPresenter.IsTweetExpressionLocked)
				{
					nPCAvatarPresenter.ChangeEyePattern(name);
				}
			}
		}

		[global::XLua.LuaCallCSharpAttribute(global::XLua.GenFlag.No)]
		public static void ChangeNPCMouth(long characterUnitId, string name)
		{
			if (!IsDisposed && _executeCharacters.Contains((int)(characterUnitId & 0xFFFFFFFFL)))
			{
				global::Sekai.Mysekai.NPCAvatarPresenter nPCAvatarPresenter = FindNPCCharacter(characterUnitId);
				if (nPCAvatarPresenter != null && !nPCAvatarPresenter.IsTweetExpressionLocked)
				{
					nPCAvatarPresenter.ChangeLipSyncPattern(name);
				}
			}
		}

		[global::XLua.LuaCallCSharpAttribute(global::XLua.GenFlag.No)]
		public static void ShowEmoticon(long characterUnitId, string name)
		{
			if (!IsDisposed && _executeCharacters.Contains((int)(characterUnitId & 0xFFFFFFFFL)))
			{
				FindNPCCharacter(characterUnitId)?.ShowEmoticonAsync(name).Forget();
			}
		}

		[global::XLua.LuaCallCSharpAttribute(global::XLua.GenFlag.No)]
		public static void HideEmoticon(long characterUnitId)
		{
			if (!IsDisposed && _executeCharacters.Contains((int)(characterUnitId & 0xFFFFFFFFL)))
			{
				FindNPCCharacter(characterUnitId)?.HideEmoticonAsync().Forget();
			}
		}

		[global::XLua.LuaCallCSharpAttribute(global::XLua.GenFlag.No)]
		public static global::XLua.LuaTable GetCharacterUnitIds()
		{
			if (!IsDisposed)
			{
				int[] array = _characterList.Select((global::Sekai.Mysekai.NPCAvatarPresenter character) => character.CharacterUnitId).ToArray();
				global::XLua.LuaTable luaTable = _luaEnv.NewTable();
				int num = array.Length;
				if (num >= 1)
				{
					long num2 = 0L;
					uint num3 = (uint)num;
					int num4 = 0;
					while (true)
					{
						if ((uint)num2 >= num3)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						if (luaTable == null)
						{
							throw new global::System.NullReferenceException();
						}
						luaTable.Set(num4 + 1, array[(nint)num2]);
						int num5 = array.Length;
						if (num2 + 1L >= num5)
						{
							break;
						}
						num2++;
						num3 = (uint)num5;
						num4++;
					}
					return luaTable;
				}
				return luaTable;
			}
			return _luaEnv.NewTable();
		}

		[global::XLua.LuaCallCSharpAttribute(global::XLua.GenFlag.No)]
		public static void ChangeAnimationWithSuffixAsync(int characterUnitId, string animName, float animationSpeed, bool playEndMotion, float animationBlendTime, int motionSuffixType)
		{
			FindNPCCharacter(characterUnitId)?.ChangeAnimationWithSuffixAsync(animName, hasExitTime: false, (global::Sekai.Mysekai.NPCAvatarMotioSuffixType)motionSuffixType, animationBlendTime, (animationSpeed != 0f) ? animationSpeed : 1f, playEndMotion).Forget();
		}
	}
}
