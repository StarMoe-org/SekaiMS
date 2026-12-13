using System;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class MysekaiTalkOutGameCharacterList : global::UnityEngine.MonoBehaviour
	{
		private const string CHARACTER_SD_FILE_NAME_FORMAT = "chr_sp_{0}";

		private const string SUB_CHARACTER_SD_FILE_NAME_FORMAT = "chr_sp_sub_{0}";

		private const string MYSEKAI_TALK_BG = "mysekai_talk_bg";

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UITextureLoader _backgroundImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UITextureLoader[] _characterImageList;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject[] _characterObjList;

		private global::System.Threading.CancellationTokenSource _cancelTokenSource;

		public async global::Cysharp.Threading.Tasks.UniTask SetAsync(global::Sekai.Character2DModel[] character2DModelList, global::System.Threading.CancellationToken token = default(global::System.Threading.CancellationToken))
		{
			token = SetupCancellationToken(token);
			transform.localScale = global::UnityEngine.Vector3.zero;
			await SetBackground(token);
			await SetCharacterList(character2DModelList, token);
			transform.localScale = global::UnityEngine.Vector3.one;
			await global::Cysharp.Threading.Tasks.UniTask.Yield();
			DisposeCancelTokenSource();
		}

		public void SetAsFirstSibling()
		{
			transform.SetAsFirstSibling();
		}

		private global::System.Threading.CancellationToken SetupCancellationToken(global::System.Threading.CancellationToken token)
		{
			DisposeCancelTokenSource();
			if (token == global::System.Threading.CancellationToken.None)
			{
				_cancelTokenSource = new global::System.Threading.CancellationTokenSource();
				return _cancelTokenSource.Token;
			}
			return token;
		}

		private async global::Cysharp.Threading.Tasks.UniTask SetBackground(global::System.Threading.CancellationToken token)
		{
			try
			{
				if (!(await _backgroundImage.LoadAsync(global::Sekai.AssetBundleNames.GetCharacterArchiveMysekaiTalkBgName("mysekai_talk_bg"), "mysekai_talk_bg", null, token)).Item1)
				{
					_backgroundImage.gameObject.SetActive(value: false);
					return;
				}
				_backgroundImage.RawImage.SetNativeSize();
				_backgroundImage.gameObject.SetActive(value: true);
			}
			catch (global::System.Exception ex)
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "背景のセットアップに失敗しました/n" + ex.StackTrace);
				_backgroundImage.gameObject.SetActive(value: false);
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask SetCharacterList(global::Sekai.Character2DModel[] character2DModelList, global::System.Threading.CancellationToken token)
		{
			int i = 0;
			int num = 0;
			long num2 = 0L;
			while (true)
			{
				global::Sekai.UI.UITextureLoader[] characterImageList = _characterImageList;
				int num3 = characterImageList.Length;
				if (num >= num3)
				{
					return;
				}
				int num4 = character2DModelList.Length;
				if (num < num4)
				{
					if ((uint)num >= (uint)num4)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if ((uint)num >= (uint)num3)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					global::UnityEngine.GameObject[] characterObjList = _characterObjList;
					if ((uint)num >= (uint)characterObjList.Length)
					{
						break;
					}
					await this.SetCharacterAsync(character2DModelList[(nint)num2], characterImageList[(nint)num2], characterObjList[(nint)num2], token);
				}
				else
				{
					_characterObjList[(nint)num2].SetActive(value: false);
				}
				int num5 = i;
				i = num5 + 1;
				num = num5 + 1;
				num2 = (uint)(num5 + 1);
			}
			throw new global::System.IndexOutOfRangeException();
		}

		private async global::Cysharp.Threading.Tasks.UniTask SetCharacterAsync(global::Sekai.Character2DModel character2DModel, global::Sekai.UI.UITextureLoader characterImage, global::UnityEngine.GameObject characterObj, global::System.Threading.CancellationToken token)
		{
			try
			{
				if (!(await characterImage.LoadAsync("character_sd_l", character2DModel.CharacterType switch
				{
					global::Sekai.Character2DModel.Character2DType.sub_game_character => $"chr_sp_sub_{character2DModel.CharacterId}", 
					global::Sekai.Character2DModel.Character2DType.game_character => $"chr_sp_{(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterGameCharacterUnit(character2DModel.CharacterId, character2DModel.Unit).id)}", 
					_ => string.Empty, 
				}, null, token)).Item1)
				{
					characterObj.SetActive(value: false);
					return;
				}
				characterImage.RawImage.SetNativeSize();
				characterObj.SetActive(value: true);
			}
			catch (global::System.Exception ex)
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "キャラクターのセットアップに失敗しました/n" + ex.StackTrace);
				characterObj.SetActive(value: false);
			}
		}

		private void DisposeCancelTokenSource()
		{
			global::System.Threading.CancellationTokenSource cancelTokenSource = _cancelTokenSource;
			if (cancelTokenSource != null)
			{
				cancelTokenSource.Cancel();
				_cancelTokenSource.Dispose();
				_cancelTokenSource = null;
			}
		}

		private void OnDestroy()
		{
			Dispose();
		}

		private void Dispose()
		{
			DisposeCancelTokenSource();
			_backgroundImage.Unload();
			global::Sekai.UI.UITextureLoader[] characterImageList = _characterImageList;
			if (characterImageList.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				characterImageList[(nint)num].Unload();
				if (num2 + 1 >= characterImageList.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}
	}
}
