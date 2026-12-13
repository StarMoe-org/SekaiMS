using System;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai
{
	public sealed class MysekaiGateUnitDetailLevelUpView : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _currentLevelText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _nextLevelText;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _defaultLevelInfoContent;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _maxLevelInfoContent;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _levelUpButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsBalloon _maxLevelBalloon;

		public void Setup(MysekaiGateModel mysekaiGateModel, global::System.Action onLevelUp)
		{
			int currentGateLevel = mysekaiGateModel.CurrentGateLevel;
			_currentLevelText.SetText(currentGateLevel.ToString());
			_defaultLevelInfoContent.SetActive(!mysekaiGateModel.IsMaxLevel);
			_maxLevelInfoContent.SetActive(mysekaiGateModel.IsMaxLevel);
			_levelUpButton.SetActive(!mysekaiGateModel.IsMaxLevel);
			_maxLevelBalloon.Enable = mysekaiGateModel.IsMaxLevel;
			if (!mysekaiGateModel.IsMaxLevel)
			{
				int nextGateLevel = mysekaiGateModel.NextGateLevel;
				_nextLevelText.SetText(nextGateLevel.ToString());
				SetupLevelUpButton(mysekaiGateModel, onLevelUp);
			}
		}

		private void SetupLevelUpButton(MysekaiGateModel mysekaiGateModel, global::System.Action onLevelUp)
		{
			global::Sekai.UI.CustomButton levelUpButton = _levelUpButton;
			if (mysekaiGateModel.IsAbleToLevelUp)
			{
				levelUpButton.enabled = true;
				_levelUpButton.RemoveAllAndAddListener(onLevelUp);
			}
			else
			{
				levelUpButton.enabled = false;
			}
		}
	}
}
