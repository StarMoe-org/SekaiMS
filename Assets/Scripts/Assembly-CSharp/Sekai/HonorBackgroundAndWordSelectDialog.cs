using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using Sekai.ApiData;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class HonorBackgroundAndWordSelectDialog : Common2ButtonDialog
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform honorFrameRoot;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform honorBackgroundsRoot;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform honorWordsRoot;

		[global::UnityEngine.SerializeField]
		private UIPartsHonorSettingHonorFrame uiPartsHonorSettingHonorFramePrefab;

		[global::UnityEngine.SerializeField]
		private UIPartsHonorSettingBackground uiPartsHonorSettingBackgroundPrefab;

		[global::UnityEngine.SerializeField]
		private UIPartsHonorSettingHonorWord uiPartsHonorSettingHonorWordPrefab;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomToggle fullSizeToggle;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomToggle miniSizeToggle;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject toggleRoot;

		private global::System.Collections.Generic.List<global::Sekai.UIPartsHonorSettingHonorFrame> frameList;

		private global::System.Collections.Generic.List<global::Sekai.UIPartsHonorSettingBackground> backgroundList;

		private global::System.Collections.Generic.List<global::Sekai.UIPartsHonorSettingHonorWord> wordList;

		private bool isSetupCompleted;

		public global::System.Action<global::Sekai.HonorUtility.HonorCustomizeSelect> OnSelected { get; set; }

		public HonorSlot SelectSlotType => fullSizeToggle.isOn ? HonorSlot.main : HonorSlot.sub1;

		private void InitializeSizeToggles(HonorSlot initialSlot)
		{
			fullSizeToggle.onValueChanged.RemoveAllListeners();
			miniSizeToggle.onValueChanged.RemoveAllListeners();
			fullSizeToggle.isOn = initialSlot == HonorSlot.main;
			miniSizeToggle.isOn = initialSlot != HonorSlot.main;
			fullSizeToggle.enabled = initialSlot != HonorSlot.main;
			miniSizeToggle.enabled = initialSlot == HonorSlot.main;
			fullSizeToggle.onValueChanged.AddListener((bool _val) =>
			{
				OnToggleValueChanged(fullSizeToggle, _val);
				if (_val)
				{
					ChangeToggle();
				}
			});
			miniSizeToggle.onValueChanged.AddListener((bool _val) =>
			{
				OnToggleValueChanged(miniSizeToggle, _val);
				if (_val)
				{
					ChangeToggle();
				}
			});
		}

		private void OnDestroy()
		{
			backgroundList?.ForEach((UIPartsHonorSettingBackground background) =>
			{
				background.KillIfLoading();
			});
			wordList?.ForEach((UIPartsHonorSettingHonorWord word) =>
			{
				word.KillIfLoading();
			});
		}

		private void ChangeToggle()
		{
			global::System.Collections.Generic.List<global::Sekai.UIPartsHonorSettingHonorFrame> list = frameList;
			if (list == null)
			{
				return;
			}
			foreach (UIPartsHonorSettingHonorFrame item in list)
			{
				bool isSelected = item.IsSelected;
				
				item.IsSelected = isSelected;
			}
			foreach (UIPartsHonorSettingBackground background in backgroundList)
			{
				bool isSelected2 = background.IsSelected;
				
				background.IsSelected = isSelected2;
			}
			honorWordsRoot.gameObject.SetActive(wordList.Count >= 1 && fullSizeToggle.isOn);
		}

		private void OnToggleValueChanged(global::Sekai.UI.CustomToggle toggle, bool value)
		{
			toggle.enabled = !value;
			global::Sekai.UI.CustomToggle customToggle;
			if (toggle == fullSizeToggle)
			{
				miniSizeToggle.isOn = !value;
				customToggle = miniSizeToggle;
			}
			else
			{
				if (!(toggle == miniSizeToggle))
				{
					return;
				}
				fullSizeToggle.isOn = !value;
				customToggle = fullSizeToggle;
			}
			customToggle.enabled = value;
		}

		private void ClearCells()
		{
			frameList?.ForEach((UIPartsHonorSettingHonorFrame frame) =>
			{
				frame.Release();
			});
			backgroundList?.ForEach((UIPartsHonorSettingBackground background) =>
			{
				background.Release();
			});
			wordList?.ForEach((UIPartsHonorSettingHonorWord word) =>
			{
				word.Release();
			});
			frameList = new global::System.Collections.Generic.List<global::Sekai.UIPartsHonorSettingHonorFrame>();
			backgroundList = new global::System.Collections.Generic.List<global::Sekai.UIPartsHonorSettingBackground>();
			wordList = new global::System.Collections.Generic.List<global::Sekai.UIPartsHonorSettingHonorWord>();
		}

		public void Setup(HonorUtility.HonorGroupData groupData, bool useSizeSelector, HonorSlot initialSlot = HonorSlot.main, MasterHonor selectedHonor = null, global::Sekai.ApiData.MasterHonorBackground selectedBackground = null, global::Sekai.ApiData.MasterHonorWord selectedWord = null)
		{
			isSetupCompleted = false;
			try
			{
				ClearCells();
				InitializeSizeToggles(initialSlot);
				toggleRoot.SetActive(useSizeSelector);
				global::System.Collections.Generic.List<global::Sekai.HonorUtility.ViewData> list = groupData.Honors.Where((HonorUtility.ViewData viewData2) => !viewData2.IsNothing && viewData2.MasterData != null).ToList();
				if (list.Count <= 0)
				{
					global::CP.LogUtility.LogError("称号グループに称号がありません.");
					toggleRoot.SetActive(value: false);
					return;
				}
				int groupId = list[0].MasterData.groupId;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterHonor> masterHonorMap = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterHonorMap();
				if (masterHonorMap != null)
				{
					foreach (MasterHonor value in masterHonorMap.Values)
					{
						MasterHonor masterHonor = value;
						if (masterHonor.groupId == groupId && !list.Any((HonorUtility.ViewData viewData2) =>
						{
							MasterHonor masterData = viewData2.MasterData;
							MasterHonor masterHonor3 = masterHonor;
							return masterData.id == masterHonor3.id;
						}))
						{
							list.Add(new HonorUtility.ViewData(masterHonor));
						}
					}
					list = list.OrderBy((HonorUtility.ViewData viewData2) => (int)viewData2.GetHonorRarity()).ToList();
				}
				global::Sekai.ApiData.MasterHonorBackground[] array = HonorUtility.FindMasterHonorBackgrounds(groupId);
				global::Sekai.ApiData.MasterHonorWord[] array2 = HonorUtility.FindMasterHonorWords(groupId);
				MasterHonor masterHonor2;
				if (selectedHonor != null)
				{
					masterHonor2 = selectedHonor;
				}
				else
				{
					HonorUtility.ViewData viewData = list.LastOrDefault((HonorUtility.ViewData viewData2) => viewData2.UserData != null);
					if (viewData == null)
					{
						viewData = list[0];
					}
					masterHonor2 = viewData.MasterData;
				}
				foreach (HonorUtility.ViewData item in list)
				{
					UserHonor userData = item.UserData;
					UIPartsHonorSettingHonorFrame uIPartsHonorSettingHonorFrame = UnityEngine.Object.Instantiate(uiPartsHonorSettingHonorFramePrefab, honorFrameRoot);
					
					uIPartsHonorSettingHonorFrame.OnClick = OnClickHonorFrame;
					if (uIPartsHonorSettingHonorFrame.honor == masterHonor2)
					{
						uIPartsHonorSettingHonorFrame.IsSelected = true;
					}
					frameList.Add(uIPartsHonorSettingHonorFrame);
				}
				
				honorBackgroundsRoot.gameObject.SetActive(array.Length != 0);
				int num = array.Length;
				if (num != 0)
				{
					global::Sekai.ApiData.MasterHonorBackground masterHonorBackground;
					if (selectedBackground != null)
					{
						masterHonorBackground = selectedBackground;
					}
					else
					{
						masterHonorBackground = array.First();
						num = array.Length;
					}
					if (num >= 1)
					{
						long num2 = 0L;
						int num3 = 0;
						while (true)
						{
							global::Sekai.ApiData.MasterHonorBackground masterHonorBackground2 = array[(nint)num2];
							bool flag = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.HasHonorBackground(masterHonorBackground2.id);
							UIPartsHonorSettingBackground uIPartsHonorSettingBackground = UnityEngine.Object.Instantiate(uiPartsHonorSettingBackgroundPrefab, honorBackgroundsRoot);
							global::Sekai.UI.CustomToggle customToggle = fullSizeToggle;
							if (uIPartsHonorSettingBackground is null)
							{
								throw new global::System.NullReferenceException();
							}
							
							uIPartsHonorSettingBackground.OnClick = OnClickBackground;
							if (uIPartsHonorSettingBackground.honorBackground == masterHonorBackground)
							{
								uIPartsHonorSettingBackground.IsSelected = true;
							}
							backgroundList.Add(uIPartsHonorSettingBackground);
							if (num3 + 1 >= array.Length)
							{
								break;
							}
							num2++;
							num3++;
						}
					}
				}
				honorWordsRoot.gameObject.SetActive(array2.Length != 0 && fullSizeToggle.isOn);
				int num4 = array2.Length;
				if (num4 != 0)
				{
					global::Sekai.ApiData.MasterHonorWord masterHonorWord;
					if (selectedWord != null)
					{
						masterHonorWord = selectedWord;
					}
					else
					{
						masterHonorWord = array2.First();
						num4 = array2.Length;
					}
					if (num4 >= 1)
					{
						long num5 = 0L;
						int num6 = 0;
						while (true)
						{
							global::Sekai.ApiData.MasterHonorWord masterHonorWord2 = array2[(nint)num5];
							bool flag2 = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.HasHonorWord(masterHonorWord2.id);
							UIPartsHonorSettingHonorWord uIPartsHonorSettingHonorWord = UnityEngine.Object.Instantiate(uiPartsHonorSettingHonorWordPrefab, honorWordsRoot);
							
							uIPartsHonorSettingHonorWord.OnClick = OnClickWord;
							if (uIPartsHonorSettingHonorWord.honorWord == masterHonorWord)
							{
								uIPartsHonorSettingHonorWord.IsSelected = true;
							}
							wordList.Add(uIPartsHonorSettingHonorWord);
							if (num6 + 1 >= array2.Length)
							{
								break;
							}
							num5++;
							num6++;
						}
					}
				}
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
				toggleRoot.SetActive(value: false);
				return;
			}
			isSetupCompleted = true;
		}

		private void OnClickHonorFrame(UIPartsHonorSettingHonorFrame obj)
		{
			frameList.ForEach((UIPartsHonorSettingHonorFrame x) =>
			{
				x.IsSelected = false;
			});
			obj.IsSelected = true;
			
			foreach (UIPartsHonorSettingHonorWord word in wordList)
			{
				
			}
		}

		private void OnClickBackground(UIPartsHonorSettingBackground obj)
		{
			backgroundList.ForEach((UIPartsHonorSettingBackground x) =>
			{
				x.IsSelected = false;
			});
			obj.IsSelected = true;
		}

		private void OnClickWord(UIPartsHonorSettingHonorWord obj)
		{
			wordList.ForEach((UIPartsHonorSettingHonorWord x) =>
			{
				x.IsSelected = false;
			});
			obj.IsSelected = true;
		}

		public void ChangeDecideButtonSE(string seName)
		{
			positiveButton.ChangeOtherSE(seName);
		}

		protected override void OnClickOK()
		{
			UIPartsHonorSettingHonorFrame uIPartsHonorSettingHonorFrame = frameList?.FirstOrDefault((UIPartsHonorSettingHonorFrame v) => v.IsSelected);
			if (isSetupCompleted)
			{
				if (uIPartsHonorSettingHonorFrame == null)
				{
					global::CP.LogUtility.LogError("称号設定ダイアログのセットアップが未完了のため決定処理を中断します.");
					return;
				}
				base.OnClickOK();
				UIPartsHonorSettingBackground uIPartsHonorSettingBackground = backgroundList.FirstOrDefault((UIPartsHonorSettingBackground v) => v.IsSelected);
				UIPartsHonorSettingHonorWord uIPartsHonorSettingHonorWord = wordList.FirstOrDefault((UIPartsHonorSettingHonorWord v) => v.IsSelected);
				global::Sekai.UI.CustomToggle customToggle = fullSizeToggle;
				int id = uIPartsHonorSettingHonorFrame.honor.id;
				bool isOn = customToggle.isOn;
				int level = uIPartsHonorSettingHonorFrame.userHonor?.level ?? 1;
				int honorBackgroundId = uIPartsHonorSettingBackground?.honorBackground.id ?? 0;
				int honorWordId = (isOn ? (uIPartsHonorSettingHonorWord?.honorWord.id ?? 0) : 0);
				OnSelected?.Invoke(new HonorUtility.HonorCustomizeSelect
				{
					honorId = id,
					level = level,
					honorBackgroundId = honorBackgroundId,
					honorWordId = honorWordId,
					isFullSize = isOn
				});
			}
			else
			{
				global::CP.LogUtility.LogError("称号設定ダイアログのセットアップが未完了のため決定処理を中断します.");
			}
		}
	}
}
