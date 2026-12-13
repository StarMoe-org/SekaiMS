using System.Collections.Generic;
using UnityEngine;

namespace FUnit
{
	public class SpringBoneSceneColliders : global::UnityEngine.MonoBehaviour
	{
		public interface IListener
		{
			void OnRegisterCollider();

			void OnUnregisterCollider();
		}

		private static SpringBoneSceneColliders instance;

		private static bool hasInstance;

		private global::System.Collections.Generic.List<global::FUnit.SpringBoneSceneColliders.IListener> listeners;

		public global::System.Collections.Generic.List<global::FUnit.SpringCollider> Colliders { get; private set; }

		public static bool TryGetInstance(out SpringBoneSceneColliders outInstance)
		{
			outInstance = instance;
			return hasInstance;
		}

		public void RegisterCollider(SpringCollider newCollider)
		{
			CreateSpringColliderList();
			if (Colliders.Contains(newCollider))
			{
				return;
			}
			Colliders.Add(newCollider);
			global::System.Collections.Generic.List<global::FUnit.SpringBoneSceneColliders.IListener> list = listeners;
			if (list == null)
			{
				return;
			}
			foreach (IListener item in list)
			{
				item.OnRegisterCollider();
			}
		}

		public void UnregisterCollider(SpringCollider colliderToRemove)
		{
			global::System.Collections.Generic.List<global::FUnit.SpringCollider> list = Colliders;
			if (list == null || !list.Contains(colliderToRemove))
			{
				return;
			}
			bool flag = Colliders.Remove(colliderToRemove);
			global::System.Collections.Generic.List<global::FUnit.SpringBoneSceneColliders.IListener> list2 = listeners;
			if (list2 == null)
			{
				return;
			}
			foreach (IListener item in list2)
			{
				item.OnUnregisterCollider();
			}
		}

		public void RegisterListener(IListener newListener)
		{
			CreateListenerList();
			if (!listeners.Contains(newListener))
			{
				listeners.Add(newListener);
			}
		}

		public void UnregisterListener(IListener listenerToRemove)
		{
			global::System.Collections.Generic.List<global::FUnit.SpringBoneSceneColliders.IListener> list = listeners;
			if (list != null && list.Contains(listenerToRemove))
			{
				listeners.Remove(listenerToRemove);
			}
		}

		private void CreateSpringColliderList()
		{
			if (Colliders == null)
			{
				Colliders = new global::System.Collections.Generic.List<global::FUnit.SpringCollider>();
			}
		}

		private void CreateListenerList()
		{
			if (listeners == null)
			{
				listeners = new global::System.Collections.Generic.List<global::FUnit.SpringBoneSceneColliders.IListener>();
			}
		}

		private void Awake()
		{
			CreateSpringColliderList();
			CreateListenerList();
			instance = this;
			hasInstance = true;
		}

		private void Start()
		{
			CreateSpringColliderList();
			CreateListenerList();
			instance = this;
			hasInstance = true;
		}

		private void OnDestroy()
		{
			hasInstance = false;
			instance = null;
		}
	}
}
