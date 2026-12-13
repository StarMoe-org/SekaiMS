using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class MysekaiDeliveryEventScheduleBox : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _harvestCloseTimeText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _deliveryCloseTimeText;

		public void Setup(string harvestLimit, string deliveryLimit)
		{
			_harvestCloseTimeText.text = harvestLimit;
			_deliveryCloseTimeText.text = deliveryLimit;
		}

		private void SetHarvestLimit(string limitDate)
		{
			_harvestCloseTimeText.text = limitDate;
		}

		private void SetDeliveryLimit(string limitDate)
		{
			_deliveryCloseTimeText.text = limitDate;
		}

		public void SetActive(bool isActive)
		{
			gameObject.SetActive(isActive);
		}
	}
}
