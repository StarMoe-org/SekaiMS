using System;
using Sekai.ApiData;

namespace Sekai.Mysekai
{
	public sealed class MysekaiConvertRandomBlueprintSelectCellData : global::System.IDisposable
	{
		private global::System.Action<int> _onSelected;

		public int ChoiceId { get; }

		public string FixtureGroupName { get; }

		public int FixtureCountInGroup { get; }

		public bool IsSelected { get; private set; }

		public MysekaiConvertRandomBlueprintSelectCellData(global::Sekai.ApiData.MasterMysekaiConvertItemObtainMysekaiBlueprintChoice masterMysekaiConvertItemObtainMysekaiBlueprintChoice, global::System.Action<int> onSelected)
		{
			ChoiceId = masterMysekaiConvertItemObtainMysekaiBlueprintChoice.id;
			FixtureGroupName = masterMysekaiConvertItemObtainMysekaiBlueprintChoice.name;
			_onSelected = onSelected;
			FixtureCountInGroup = 0;
		}

		public void SetSelected(bool isSelected)
		{
			IsSelected = isSelected;
		}

		public void InvokeOnSelected()
		{
			_onSelected?.Invoke(ChoiceId);
		}

		public void Dispose()
		{
			_onSelected = null;
		}
	}
}
