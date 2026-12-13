using System;
using Sekai.Constants;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public sealed class HonorGroupFilterDialog : Common2ButtonDialog, global::System.IDisposable
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomIndexToggleGroup _honorGroupFilterGroup;

		private global::System.Action<global::Sekai.Constants.HonorGroupFilterType> _onFiltered;

		public void Setup(global::Sekai.Constants.HonorGroupFilterType honorGroupFilter, global::System.Action<global::Sekai.Constants.HonorGroupFilterType> onFiltered)
		{
			_honorGroupFilterGroup.SetSelectedIndexWithoutNotify((int)honorGroupFilter);
			_onFiltered = onFiltered;
		}

		private global::Sekai.Constants.HonorGroupFilterType GetCurrentSelectedHonorGroupType()
		{
			return (global::Sekai.Constants.HonorGroupFilterType)_honorGroupFilterGroup.SelectedIndex;
		}

		protected override void OnClickOK()
		{
			_onFiltered?.Invoke((global::Sekai.Constants.HonorGroupFilterType)_honorGroupFilterGroup.SelectedIndex);
			base.OnClickOK();
		}

		public override void Close()
		{
			_onFiltered = null;
			base.Close();
		}

		public void Dispose()
		{
			_onFiltered = null;
		}
	}
}
