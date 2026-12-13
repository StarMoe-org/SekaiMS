using UnityEngine;

namespace FUnit
{
	public class ForceProvider : global::UnityEngine.MonoBehaviour
	{
		public virtual bool IsActiveThisFrame()
		{
			return false;
		}

		public virtual global::UnityEngine.Vector3 GetForceOnBone(SpringBone springBone)
		{
			return global::UnityEngine.Vector3.zero;
		}

		protected virtual void Start()
		{
			ForceProviderManager.GetInstance().RegisterProvider(this);
		}

		protected virtual void OnDestroy()
		{
			ForceProviderManager.GetInstance().UnregisterProvider(this);
		}
	}
}
