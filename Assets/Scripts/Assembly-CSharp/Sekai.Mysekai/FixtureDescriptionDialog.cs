using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.ApiData;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class FixtureDescriptionDialog : global::Sekai.Common1ButtonDialog
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomIndexToggleGroup _tabGroup;

		[global::UnityEngine.SerializeField]
		private FixtureDescriptionPage[] _pages;

		[global::UnityEngine.SerializeField]
		private FixtureDescription _fixtureDescription;

		[global::UnityEngine.SerializeField]
		private FixtureReactionDescription fixtureReaction;

		public static void Show(global::Sekai.ApiData.MasterMysekaiFixture masterFixture, int cardId = 0, bool isSpecialTraining = false, int textureId = 1, global::Sekai.UI.SeType seType = global::Sekai.UI.SeType.MysekaiSelect)
		{
			int id = masterFixture.id;
			global::Sekai.ApiData.MasterMysekaiFixtureGameCharacterGroupPerformanceBonus mysekaiFixtureGameCharacterGroupPerformanceBonusByFixtureId = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiFixtureGameCharacterGroupPerformanceBonusByFixtureId(id);
			global::Sekai.MasterMysekaiFixtureGameCharacterGroupPerformanceBonusModel masterFixtureBonus = ((mysekaiFixtureGameCharacterGroupPerformanceBonusByFixtureId == null) ? null : new global::Sekai.MasterMysekaiFixtureGameCharacterGroupPerformanceBonusModel(mysekaiFixtureGameCharacterGroupPerformanceBonusByFixtureId));
			FixtureDescriptionDialog fixtureDescriptionDialog = global::Sekai.ScreenManager.Instance.Show1ButtonDialog<FixtureDescriptionDialog>(global::Sekai.DialogType.FixtureDescriptionDialog, null);
			global::Cysharp.Threading.Tasks.UniTask task;
			if (cardId != 0)
			{
				if (masterFixture.FixtureType == global::Sekai.MysekaiFixtureType.canvas)
				{
					global::Sekai.MasterCard masterCard = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCard(cardId);
					global::Sekai.MasterGameCharacter masterGameCharacter = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterGameCharacter(masterCard.characterId);
					global::Sekai.ApiData.MasterCardMysekaiCanvasBonus masterCardMysekaiCanvasBonus = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCardMysekaiCanvasBonus()?.FirstOrDefault((global::Sekai.ApiData.MasterCardMysekaiCanvasBonus bonus) =>
					{
						global::Sekai.CardRarityType rarityType = masterCard.RarityType;
						return bonus.cardRarityType == rarityType.ToString();
					});
					task = fixtureDescriptionDialog.SetupCanvas(masterFixture.id, 0, cardId, masterGameCharacter.FullName, isSpecialTraining, masterCardMysekaiCanvasBonus.TotalPowerBonus, masterCard.prefix);
				}
				else
				{
					task = fixtureDescriptionDialog.Setup(masterFixture.id, cardId, isSpecialTraining, masterFixtureBonus, default, seType);
				}
			}
			else
			{
				task = fixtureDescriptionDialog.Setup(masterFixture.id, textureId, masterFixtureBonus, isSelectCharacterTab: false, default, seType);
			}
			task.Forget();
			fixtureDescriptionDialog._fixtureDescription.SetHashTagSE(seType);
		}

		public async global::Cysharp.Threading.Tasks.UniTask Setup(int fixtureId, int textureId, global::Sekai.MasterMysekaiFixtureGameCharacterGroupPerformanceBonusModel masterFixtureBonus, bool isSelectCharacterTab = false, global::System.Threading.CancellationToken token = default(global::System.Threading.CancellationToken), global::Sekai.UI.SeType seType = global::Sekai.UI.SeType.MysekaiSelect)
		{
			_tabGroup.OnSelectedIndexChanged = OnSelectedTab;
			_tabGroup.InitializeSelectIndex(isSelectCharacterTab ? 1 : 0);
			_fixtureDescription.SetHashTagSE(seType);
			await global::Cysharp.Threading.Tasks.UniTask.WhenAll(_fixtureDescription.Setup(fixtureId, textureId, masterFixtureBonus, Close), fixtureReaction.Setup(fixtureId, token));
		}

		public async global::Cysharp.Threading.Tasks.UniTask Setup(int fixtureId, int cardId, bool isSpecialTraining, global::Sekai.MasterMysekaiFixtureGameCharacterGroupPerformanceBonusModel masterFixtureBonus, global::System.Threading.CancellationToken token = default(global::System.Threading.CancellationToken), global::Sekai.UI.SeType seType = global::Sekai.UI.SeType.MysekaiSelect)
		{
			_tabGroup.OnSelectedIndexChanged = OnSelectedTab;
			_tabGroup.InitializeSelectIndex(0);
			_fixtureDescription.SetHashTagSE(seType);
			await global::Cysharp.Threading.Tasks.UniTask.WhenAll(_fixtureDescription.Setup(fixtureId, cardId, isSpecialTraining, masterFixtureBonus, Close), fixtureReaction.Setup(fixtureId, token));
		}

		public async global::Cysharp.Threading.Tasks.UniTask SetupCanvas(int fixtureId, int textureId, int cardId, string characterName, bool isSpecialTraining, int canvasBonusValue, string cardName, global::System.Threading.CancellationToken token = default(global::System.Threading.CancellationToken), global::Sekai.UI.SeType seType = global::Sekai.UI.SeType.MysekaiSelect)
		{
			_tabGroup.OnSelectedIndexChanged = OnSelectedTab;
			_tabGroup.InitializeSelectIndex(0);
			_fixtureDescription.SetHashTagSE(seType);
			await global::Cysharp.Threading.Tasks.UniTask.WhenAll(_fixtureDescription.SetupCanvas(fixtureId, cardId, textureId, characterName, isSpecialTraining, canvasBonusValue, cardName, Close), fixtureReaction.Setup(fixtureId, token));
		}

		public void SetHashTagSE(global::Sekai.UI.SeType seType)
		{
			_fixtureDescription.SetHashTagSE(seType);
		}

		public void OnSelectedTab(int index)
		{
			FixtureDescriptionPage[] pages = _pages;
			int num = 0;
			long num2 = 0L;
			while (num < pages.Length)
			{
				FixtureDescriptionPage fixtureDescriptionPage = pages[(nint)num2];
				if (index == num)
				{
					fixtureDescriptionPage.Show().Forget();
				}
				else
				{
					fixtureDescriptionPage.Hide();
				}
				pages = _pages;
				num++;
				num2++;
			}
		}
	}
}
