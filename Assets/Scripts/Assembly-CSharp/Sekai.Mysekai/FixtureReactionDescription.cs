using System;
using System.Collections.Generic;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.UI;
using UnityEngine;
using UnityEngine.UI;

namespace Sekai.Mysekai
{
	public class FixtureReactionDescription : FixtureDescriptionPage
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.UI.ContentSizeFitter _contentSizeFitter;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.UI.LayoutGroup _layoutGroup;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomScrollRect _scrollRect;

		[global::UnityEngine.SerializeField]
		private CharacterBand _characterBandPrefab;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform dotLinePrefab;

		[global::UnityEngine.SerializeField]
		private UnitCharacterList _unitPrefab;

		[global::UnityEngine.SerializeField]
		private TitleUnitList _titleUnitPrefab;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform _parent;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _emptyView;

		public async global::Cysharp.Threading.Tasks.UniTask Setup(int fixtureId, global::System.Threading.CancellationToken token = default(global::System.Threading.CancellationToken))
		{
			global::UnityEngine.GameObject emptyView = _emptyView;
			_isReady = false;
			emptyView.SetActive(value: false);
			FixtureReactionData fixtureReactionData = await MysekaiFixtureUtility.GetFixtureReactionDataAsync(fixtureId, token);
			if (fixtureReactionData == null)
			{
				_emptyView.SetActive(value: true);
			}
			else if (!(await SetupReactionListAsync(fixtureReactionData, token)))
			{
				_emptyView.SetActive(value: true);
			}
			_isReady = true;
		}

		private async global::Cysharp.Threading.Tasks.UniTask<bool> SetupReactionListAsync(FixtureReactionData fixtureReactionData, global::System.Threading.CancellationToken token)
		{
			bool result;
			try
			{
				_scrollRect.enabled = false;
				SetLayoutEnabled(enable: false);
				FixtureReactionData fixtureReactionData2 = fixtureReactionData;
				int num = 0;
				int num2 = 0;
				global::Sekai.UnitType unitType = global::Sekai.UnitType.none;
				TitleUnitList titleUnitList = null;
				UnitCharacterList unitCharacterList = null;
				while (true)
				{
					global::System.Collections.Generic.List<global::Sekai.Mysekai.ReactionCharacter> reactionCharacter = fixtureReactionData2.ReactionCharacter;
					if (num >= reactionCharacter.Count)
					{
						break;
					}
					ReactionCharacter reactionCharacter2 = reactionCharacter[num];
					int num3 = reactionCharacter2.CharacterUnitIds.Length;
					if (num2 != num3)
					{
						titleUnitList = UnityEngine.Object.Instantiate(_titleUnitPrefab, _parent);
						titleUnitList.Setup(global::Sekai.WordingManager.GetFormat("WORD_PERSON_CONVERSATION", num3));
						unitType = global::Sekai.UnitType.none;
						num2 = num3;
					}
					global::Sekai.MasterGameCharacterUnit masterGameCharacterUnit = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterGameCharacterUnit(reactionCharacter2.CharacterUnitIds[0]);
					if (masterGameCharacterUnit.UnitType != unitType)
					{
						unitCharacterList = UnityEngine.Object.Instantiate(_unitPrefab, titleUnitList.transform);
						unitCharacterList.Setup(masterGameCharacterUnit.UnitType, num2);
						TryAddLine(num, fixtureReactionData, reactionCharacter2, masterGameCharacterUnit, titleUnitList);
						unitType = masterGameCharacterUnit.UnitType;
					}
					UnityEngine.Object.Instantiate(_characterBandPrefab, unitCharacterList.transform).Setup(reactionCharacter2.CharacterUnitIds);
					fixtureReactionData2 = fixtureReactionData;
					num++;
				}
				await global::Cysharp.Threading.Tasks.UniTask.Yield(token);
				SetLayoutEnabled(enable: true);
				await global::Cysharp.Threading.Tasks.UniTask.Yield(token);
				_scrollRect.enabled = true;
				_scrollRect.verticalNormalizedPosition = 1f;
			}
			catch (global::System.Exception ex)
			{
				bool flag = ex is global::System.OperationCanceledException;
				if (!flag)
				{
				}
				if (!flag)
				{
					global::CP.LogUtility.LogException(ex);
				}
				result = false;
				return result;
			}
			result = true;
			return result;
		}

		private void SetLayoutEnabled(bool enable)
		{
			_layoutGroup.enabled = enable;
			_contentSizeFitter.enabled = enable;
			if (enable)
			{
				_layoutGroup.CalculateLayoutInputHorizontal();
				_layoutGroup.CalculateLayoutInputVertical();
				_layoutGroup.SetLayoutHorizontal();
				_layoutGroup.SetLayoutVertical();
				_contentSizeFitter.SetLayoutHorizontal();
				_contentSizeFitter.SetLayoutVertical();
			}
		}

		private void TryAddLine(int index, FixtureReactionData fixtureReactionData, ReactionCharacter reactionCharacter, global::Sekai.MasterGameCharacterUnit unit, TitleUnitList titleUnitList)
		{
			global::System.Collections.Generic.List<global::Sekai.Mysekai.ReactionCharacter> reactionCharacter2 = fixtureReactionData.ReactionCharacter;
			int num = index;
			while (true)
			{
				if (num >= reactionCharacter2.Count)
				{
					return;
				}
				int[] characterUnitIds = reactionCharacter.CharacterUnitIds;
				if (characterUnitIds == null)
				{
					throw new global::System.NullReferenceException();
				}
				int[] characterUnitIds2 = reactionCharacter2[num].CharacterUnitIds;
				if (characterUnitIds.Length == characterUnitIds2.Length && global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterGameCharacterUnit(fixtureReactionData.ReactionCharacter[num].CharacterUnitIds[0]).UnitType != unit.UnitType)
				{
					break;
				}
				reactionCharacter2 = fixtureReactionData.ReactionCharacter;
				num++;
			}
			UnityEngine.Object.Instantiate(dotLinePrefab, titleUnitList.transform);
		}

		private void OnDestroy()
		{
		}
	}
}
