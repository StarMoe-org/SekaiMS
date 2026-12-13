using UnityEngine;

namespace Sekai.Mysekai
{
	public sealed class MysekaiGateUnitDetailLevelUpMaterialView : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.FixedSizeReuseScroller _levelUpMaterialScroller;

		private MysekaiGateLevelUpMaterialCell.ViewData[] _viewDataArray;

		public void Setup(MysekaiGateLevelUpMaterialCell.ViewData[] viewDataArray)
		{
			_viewDataArray = viewDataArray;
			_levelUpMaterialScroller.onUpdateItem.AddListener((int dataIndex, int _, global::UnityEngine.GameObject obj) =>
			{
				SetupCell(dataIndex, obj);
			});
			MysekaiGateLevelUpMaterialCell.ViewData[] viewDataArray2 = _viewDataArray;
			_levelUpMaterialScroller.Refresh(viewDataArray2.Length);
		}

		private void SetupCell(int dataIndex, global::UnityEngine.GameObject obj)
		{
			MysekaiGateLevelUpMaterialCell component = obj.GetComponent<MysekaiGateLevelUpMaterialCell>();
			MysekaiGateLevelUpMaterialCell.ViewData[] viewDataArray = _viewDataArray;
			int num = viewDataArray.Length;
			component.Setup(viewDataArray[dataIndex]);
		}

		public void Show()
		{
			gameObject.SetActive(value: true);
		}

		public void Hide()
		{
			gameObject.SetActive(value: false);
		}
	}
}
