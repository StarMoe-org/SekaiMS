using System;

namespace Sekai.SuperVirtualLive
{
	public class PlayerNotifyProperty<T>
	{
		private T value;

		public global::System.Action<T> OnValueChanged { get; set; }

		public T Value => value;

		public PlayerNotifyProperty(T value)
		{
			this.value = value;
		}

		public void Set(T value)
		{
			//IL_003f: Expected VT, but got Obj
			this.value = value;
			OnValueChanged?.Invoke(value);
		}

		public static PlayerNotifyProperty<T> Create(T value = default(T))
		{
			return new PlayerNotifyProperty<T>(value);
		}
	}
}
