using System;
using System.Collections.Generic;
using JetBrains.Annotations;

namespace Sekai.Mysekai.Notification
{
	public sealed class NotificationStore : global::System.IDisposable
	{
		private readonly global::System.Collections.Generic.Dictionary<global::Sekai.Mysekai.Notification.NotificationType, global::Sekai.Mysekai.Notification.INotificationData> _notifications;

		private static NotificationStore _instance;

		public static NotificationStore Instance
		{
			get
			{
				NotificationStore instance = _instance;
				if (instance == null)
				{
					_instance = new NotificationStore();
					instance = _instance;
				}
				return instance;
			}
		}

		private NotificationStore()
		{
			_notifications = new global::System.Collections.Generic.Dictionary<global::Sekai.Mysekai.Notification.NotificationType, global::Sekai.Mysekai.Notification.INotificationData>();
		}

		public void Push<T>([global::JetBrains.Annotations.NotNullAttribute] T data) where T : INotificationData
		{
			_notifications[data.Type] = data;
		}

		public T PopOrDefault<T>(NotificationType type) where T : INotificationData
		{
			if (TryGetNotificationDataOrDefault<T>(type, out var result))
			{
				bool flag = _notifications.Remove(type);
			}
			return result;
		}

		public T PeekOrDefault<T>(NotificationType type) where T : INotificationData
		{
			T result;
			return (!TryGetNotificationDataOrDefault<T>(type, out result)) ? default(T) : result;
		}

		private bool TryGetNotificationDataOrDefault<T>(NotificationType type, out T result) where T : INotificationData
		{
			if (_notifications.TryGetValue(type, out var value))
			{
				if ((T)((value is T) ? value : null) == null)
				{
					result = default;
					return false;
				}
				T val;
				if (value != null)
				{
					val = (T)((value is T) ? value : null);
					if (val == null)
					{
						throw new global::System.InvalidCastException();
					}
				}
				else
				{
					val = default;
				}
				result = val;
				return true;
			}
			result = default;
			return false;
		}

		public void Clear()
		{
			_notifications.Clear();
		}

		public static void ResetInstanceIfNeeded()
		{
			NotificationStore instance = _instance;
			if (instance != null)
			{
				instance.Clear();
				_instance = null;
			}
		}

		public void Dispose()
		{
			Clear();
		}
	}
}
