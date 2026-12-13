using CP.Extensions;
using Sekai.ApiData;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class HonorReleaseInfoSubWindowDialog : SubWindowDialog
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform imageRoot;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh nameText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh descriptionText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh bonusText;

		public void Setup(MasterHonor master, int level)
		{
			UIPartsHonorImage uIPartsHonorImage = HonorUtility.CreateHonorImage(master, level, HonorUtility.GetHonorMissionProgress(master), HonorSlot.main, imageRoot);
			string text = master.name.ChangeNonBreakingSpace();
			string honorLevelStr = HonorUtility.GetHonorLevelStr(master.id, level);
			nameText.SetText(text + " " + honorLevelStr);
			descriptionText.text = master.GetLevelDescription(level).ChangeNonBreakingSpace();
			string value = ((!master.ExistsBonus) ? WordingManager.Get("WORD_NONE") : $"＋{master.GetBonus(level)}");
			bonusText.SetText(value);
		}

		public void Setup(MasterBondsHonor master, int level)
		{
			bool configurableUnitVirtualSinger = master.configurableUnitVirtualSinger;
			IUIPartsHonor iUIPartsHonor = HonorUtility.Instantiate(master, configurableUnitVirtualSinger ? HonorViewType.normal_unit_virtual_singer : HonorViewType.normal, level, 0, HonorSlot.main, imageRoot, UIPartsHonorImage.Size.L, false);
			string text = master.name.ChangeNonBreakingSpace();
			string bondsHonorLevelStr = HonorUtility.GetBondsHonorLevelStr(master.id, level);
			nameText.SetText(text + " " + bondsHonorLevelStr);
			descriptionText.text = master.GetLevelDescription(level).ChangeNonBreakingSpace();
			bonusText.text = WordingManager.Get("WORD_NONE");
		}

		public void Setup(MasterBondsHonorWord master, int rarity)
		{
			UIPartsBondsHonorWordImage uIPartsBondsHonorWordImage = HonorUtility.Instantiate(master, rarity, HonorSlot.main, imageRoot, UIPartsHonorImage.Size.S, emitEffect: false);
			string value = master.name;
			nameText.SetText(value.ChangeNonBreakingSpace());
			string description = master.description;
			descriptionText.SetText(description.ChangeNonBreakingSpace());
			bonusText.SetWordingText("WORD_NONE");
		}

		public void Setup(global::Sekai.ApiData.MasterHonorWord master, int rarity)
		{
			UIPartsBondsHonorWordImage uIPartsBondsHonorWordImage = HonorUtility.Instantiate(master, rarity, HonorSlot.main, imageRoot);
			string value = master.name;
			nameText.SetText(value.ChangeNonBreakingSpace());
			string description = master.description;
			descriptionText.SetText(description.ChangeNonBreakingSpace());
			bonusText.SetWordingText("WORD_NONE");
		}

		public void Setup(global::Sekai.ApiData.MasterHonorBackground master)
		{
			UIPartsBondsHonorWordImage uIPartsBondsHonorWordImage = HonorUtility.Instantiate(master, HonorSlot.main, imageRoot);
			string value = master.name;
			nameText.SetText(value.ChangeNonBreakingSpace());
			string description = master.description;
			descriptionText.SetText(description.ChangeNonBreakingSpace());
			bonusText.SetWordingText("WORD_NONE");
		}
	}
}
