using System;
using System.Collections.Generic;
using CP;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class EventDispatcher : MysekaiSingletonMonoBehaviour<EventDispatcher>
	{
		private global::System.Collections.Generic.Dictionary<global::Sekai.Mysekai.MysekaiEventType, global::System.Collections.Generic.List<global::System.Action<global::Sekai.Mysekai.MysekaiEventDataBase>>> actionList = new global::System.Collections.Generic.Dictionary<global::Sekai.Mysekai.MysekaiEventType, global::System.Collections.Generic.List<global::System.Action<global::Sekai.Mysekai.MysekaiEventDataBase>>>();

		public void Register(MysekaiEventType type, global::System.Action<global::Sekai.Mysekai.MysekaiEventDataBase> action)
		{
			if (!actionList.ContainsKey(type))
			{
				actionList.Add(type, new global::System.Collections.Generic.List<global::System.Action<global::Sekai.Mysekai.MysekaiEventDataBase>>());
			}
			actionList[type].Add(action);
		}

		public void Register(MysekaiEventAction action)
		{
			Register(action.EventType, action.Function);
		}

		public void Register(global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiEventAction> actionList)
		{
			foreach (MysekaiEventAction action in actionList)
			{
				Register(action.EventType, action.Function);
			}
		}

		public void Remove(MysekaiEventType type, global::System.Action<global::Sekai.Mysekai.MysekaiEventDataBase> action)
		{
			if (actionList.ContainsKey(type))
			{
				actionList[type].Remove(action);
			}
		}

		public void Remove(MysekaiEventAction action)
		{
			Remove(action.EventType, action.Function);
		}

		public void Remove(global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiEventAction> actionList)
		{
			foreach (MysekaiEventAction action in actionList)
			{
				Remove(action.EventType, action.Function);
			}
		}

		public void Publish(MysekaiEventType eventType, MysekaiEventDataBase eventData)
		{
			if (eventData.EventType == eventType)
			{
				if (actionList.ContainsKey(eventType))
				{
					Notify(new global::System.Collections.Generic.List<global::System.Action<global::Sekai.Mysekai.MysekaiEventDataBase>>(actionList[eventType]), eventData);
				}
			}
			else
			{
				global::UnityEngine.Debug.Log("EventTypeが一致していません");
			}
		}

		private void Notify(global::System.Collections.Generic.List<global::System.Action<global::Sekai.Mysekai.MysekaiEventDataBase>> targets, MysekaiEventDataBase eventData)
		{
			foreach (global::System.Action<global::Sekai.Mysekai.MysekaiEventDataBase> target in targets)
			{
				if (!global::CP.GameObjectUtility.IsNull(target.Target))
				{
					target(eventData);
				}
			}
		}

		public void DestroyAll()
		{
			foreach (global::System.Collections.Generic.KeyValuePair<global::Sekai.Mysekai.MysekaiEventType, global::System.Collections.Generic.List<global::System.Action<global::Sekai.Mysekai.MysekaiEventDataBase>>> action in actionList)
			{
				int count = action.Value.Count;
				action.Value.Clear();
			}
			actionList.Clear();
		}
	}
}
