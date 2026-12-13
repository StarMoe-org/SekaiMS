using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using Sekai.ApiData;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai
{
	public sealed class UIPartsMysekaiRankGauge : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _rankText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsGaugeExp _gaugeExp;

		public void Setup(MysekaiRankGaugeViewDataModel viewDataModel)
		{
			int mysekaiRank = viewDataModel.MysekaiRank;
			_rankText.SetText(mysekaiRank.ToString());
			_gaugeExp.Setup(expNeedNowLv: viewDataModel.TotalExpToCurrentRank, expNeedNextLv: viewDataModel.TotalExpToNextRank, lvMax: viewDataModel.MaxMysekaiRank, afterTotalExp: viewDataModel.TotalExp, lvNow: viewDataModel.MysekaiRank, restWordingKey: "MSG_REST_VALUE");
		}

		public async global::Cysharp.Threading.Tasks.UniTask SetupAsync(int startTotalExp, int afterTotalExp, global::System.Threading.CancellationToken token)
		{
			int mysekaiRank = MysekaiUtility.GetMysekaiRank(startTotalExp);
			int mysekaiRank2 = MysekaiUtility.GetMysekaiRank(afterTotalExp);
			global::Sekai.UIPartsGaugeExp.SetupData setupData = new global::Sekai.UIPartsGaugeExp.SetupData(mysekaiRank, startTotalExp, afterTotalExp, MysekaiUtility.GetMaxMysekaiRank());
			global::Sekai.UIPartsGaugeExp.EaseInfo easeInfo = new global::Sekai.UIPartsGaugeExp.EaseInfo(2f, global::DG.Tweening.Ease.OutQuart);
			await _gaugeExp.SetupAsync(setupData, easeInfo, mysekaiRank2, GetCurrentGaugeLevelData, GetNextGaugeLevelData, OnRankUp, token);
		}

		private global::Sekai.UIPartsGaugeExp.GaugeLevelData GetCurrentGaugeLevelData(int rank)
		{
			global::Sekai.ApiData.MasterMysekaiRank masterMysekaiRank = MysekaiUtility.GetMasterMysekaiRank(rank);
			global::Sekai.UIPartsGaugeExp.GaugeLevelData gaugeLevelData;
			if (masterMysekaiRank != null)
			{
				int mysekaiRank = masterMysekaiRank.mysekaiRank;
				int totalExp = masterMysekaiRank.totalExp;
				gaugeLevelData = default;
				gaugeLevelData = new global::Sekai.UIPartsGaugeExp.GaugeLevelData(mysekaiRank, totalExp);
			}
			else
			{
				global::CP.LogUtility.LogError($"MasterMysekaiRank is null. rank: {rank}");
				gaugeLevelData = default;
			}
			return gaugeLevelData;
		}

		private global::Sekai.UIPartsGaugeExp.GaugeLevelData GetNextGaugeLevelData(int rank)
		{
			global::Sekai.ApiData.MasterMysekaiRank masterMysekaiRank = MysekaiUtility.GetMasterMysekaiRank(rank + 1);
			global::Sekai.UIPartsGaugeExp.GaugeLevelData gaugeLevelData;
			if (masterMysekaiRank != null)
			{
				int mysekaiRank = masterMysekaiRank.mysekaiRank;
				int totalExp = masterMysekaiRank.totalExp;
				gaugeLevelData = default;
				gaugeLevelData = new global::Sekai.UIPartsGaugeExp.GaugeLevelData(mysekaiRank, totalExp);
			}
			else
			{
				global::CP.LogUtility.LogError($"MasterMysekaiRank is null. nextRank: {rank + 1}");
				gaugeLevelData = default;
			}
			return gaugeLevelData;
		}

		private void OnRankUp(int rank)
		{
			_rankText.SetText(((int)rank).ToString());
		}
	}
}
