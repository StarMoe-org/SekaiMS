using System;
using System.Collections.Generic;

namespace XLua
{
	public abstract class DelegateBridgeBase : LuaBase
	{
		private global::System.Type firstKey;

		private global::System.Delegate firstValue;

		private global::System.Collections.Generic.Dictionary<global::System.Type, global::System.Delegate> bindTo;

		protected int errorFuncRef;

		public DelegateBridgeBase(int reference, LuaEnv luaenv)
			: base(reference, luaenv)
		{
			errorFuncRef = luaenv.errorFuncRef;
		}

		public bool TryGetDelegate(global::System.Type key, out global::System.Delegate value)
		{
			if (key == firstKey)
			{
				value = firstValue;
				return true;
			}
			global::System.Collections.Generic.Dictionary<global::System.Type, global::System.Delegate> dictionary = bindTo;
			if (dictionary != null)
			{
				return dictionary.TryGetValue(key, out value);
			}
			value = null;
			return false;
		}

		public void AddDelegate(global::System.Type key, global::System.Delegate value)
		{
			if (!(key == firstKey))
			{
				if (firstKey == null && bindTo == null)
				{
					firstKey = key;
					firstValue = value;
					return;
				}
				bool flag = firstKey != null;
				global::System.Collections.Generic.Dictionary<global::System.Type, global::System.Delegate> dictionary = bindTo;
				if (flag && dictionary == null)
				{
					bindTo = new global::System.Collections.Generic.Dictionary<global::System.Type, global::System.Delegate>();
					bindTo.Add(firstKey, firstValue);
					firstKey = null;
					firstValue = null;
					dictionary = bindTo;
				}
				dictionary.Add(key, value);
				return;
			}
			throw new global::System.ArgumentException("An element with the same key already exists in the dictionary.");
		}

		public virtual global::System.Delegate GetDelegateByType(global::System.Type type)
		{
			return null;
		}
	}
}
