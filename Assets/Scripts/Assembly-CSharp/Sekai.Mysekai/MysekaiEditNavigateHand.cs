using UnityEngine;

namespace Sekai.Mysekai
{
	[global::UnityEngine.ExecuteInEditMode]
	public class MysekaiEditNavigateHand : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform _target;

		private void Update()
		{
			if (!(_target == null))
			{
				transform.position = _target.position;
			}
		}
	}
}
