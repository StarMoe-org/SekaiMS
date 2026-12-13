using System;
using System.Collections.Generic;
using System.Threading;
using XLua.LuaDLL;

namespace XLua
{
	public class ObjectTranslatorPool
	{
		private global::System.Collections.Generic.Dictionary<global::System.IntPtr, global::System.WeakReference> translators = new global::System.Collections.Generic.Dictionary<global::System.IntPtr, global::System.WeakReference>();

		private global::System.IntPtr lastPtr;

		private ObjectTranslator lastTranslator;

		public static ObjectTranslatorPool Instance
		{
			get
			{
				ObjectTranslatorPool objectTranslatorPool = InternalGlobals.objectTranslatorPool;
				global::System.Threading.Thread.MemoryBarrier();
				return objectTranslatorPool;
			}
		}

		public void Add(global::System.IntPtr L, ObjectTranslator translator)
		{
			lastTranslator = translator;
			global::System.IntPtr key = (lastPtr = global::XLua.LuaDLL.Lua.xlua_gl(L));
			translators.Add(key, new global::System.WeakReference(translator));
		}

		public ObjectTranslator Find(global::System.IntPtr L)
		{
			global::System.IntPtr intPtr = global::XLua.LuaDLL.Lua.xlua_gl(L);
			if (!(lastPtr == intPtr))
			{
				if (translators.ContainsKey(intPtr))
				{
					global::System.Collections.Generic.Dictionary<global::System.IntPtr, global::System.WeakReference> dictionary = translators;
					lastPtr = intPtr;
					object target = dictionary[intPtr].Target;
					if (target != null)
					{
						lastTranslator = target as ObjectTranslator;
						if (target is ObjectTranslator)
						{
							ObjectTranslator objectTranslator = target as ObjectTranslator;
						}
					}
					else
					{
						lastTranslator = null;
					}
					return lastTranslator;
				}
				return null;
			}
			return lastTranslator;
		}

		public void Remove(global::System.IntPtr L)
		{
			global::System.IntPtr intPtr = global::XLua.LuaDLL.Lua.xlua_gl(L);
			if (translators.ContainsKey(intPtr))
			{
				if (lastPtr == intPtr)
				{
					lastPtr = (nint)0;
					lastTranslator = null;
				}
				translators.Remove(intPtr);
			}
		}
	}
}
