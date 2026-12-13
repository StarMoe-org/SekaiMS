using System;
using System.Collections.Generic;
using System.Reflection;
using System.Threading;
using XLua.LuaDLL;

namespace XLua
{
	internal class InternalGlobals
	{
		internal delegate bool TryArrayGet(global::System.Type type, global::System.IntPtr L, ObjectTranslator translator, object obj, int index);

		internal delegate bool TryArraySet(global::System.Type type, global::System.IntPtr L, ObjectTranslator translator, object obj, int array_idx, int obj_idx);

		internal static byte[] strBuff;

		internal static TryArrayGet genTryArrayGetPtr;

		internal static TryArraySet genTryArraySetPtr;

		internal static ObjectTranslatorPool objectTranslatorPool;

		internal static int LUA_REGISTRYINDEX;

		internal static global::System.Collections.Generic.Dictionary<string, string> supportOp;

		internal static global::System.Collections.Generic.Dictionary<global::System.Type, global::System.Collections.Generic.IEnumerable<global::System.Reflection.MethodInfo>> extensionMethodMap;

		internal static global::XLua.LuaDLL.lua_CSFunction LazyReflectionWrap;

		static InternalGlobals()
		{
			strBuff = new byte[256];
			global::System.Threading.Thread.MemoryBarrier();
			genTryArrayGetPtr = null;
			global::System.Threading.Thread.MemoryBarrier();
			genTryArraySetPtr = null;
			ObjectTranslatorPool objectTranslatorPool = new ObjectTranslatorPool();
			global::System.Threading.Thread.MemoryBarrier();
			InternalGlobals.objectTranslatorPool = objectTranslatorPool;
			global::System.Threading.Thread.MemoryBarrier();
			LUA_REGISTRYINDEX = -10000;
			global::System.Collections.Generic.Dictionary<string, string> dictionary = new global::System.Collections.Generic.Dictionary<string, string>
			{
				{ "op_Addition", "__add" },
				{ "op_Subtraction", "__sub" },
				{ "op_Multiply", "__mul" },
				{ "op_Division", "__div" },
				{ "op_Equality", "__eq" },
				{ "op_UnaryNegation", "__unm" },
				{ "op_LessThan", "__lt" },
				{ "op_LessThanOrEqual", "__le" },
				{ "op_Modulus", "__mod" },
				{ "op_BitwiseAnd", "__band" },
				{ "op_BitwiseOr", "__bor" },
				{ "op_ExclusiveOr", "__bxor" },
				{ "op_OnesComplement", "__bnot" },
				{ "op_LeftShift", "__shl" },
				{ "op_RightShift", "__shr" }
			};
			global::System.Threading.Thread.MemoryBarrier();
			supportOp = dictionary;
			global::System.Threading.Thread.MemoryBarrier();
			extensionMethodMap = null;
			global::XLua.LuaDLL.lua_CSFunction lazyReflectionWrap = Utils.LazyReflectionCall;
			global::System.Threading.Thread.MemoryBarrier();
			LazyReflectionWrap = lazyReflectionWrap;
			global::System.Collections.Generic.Dictionary<global::System.Type, global::System.Collections.Generic.IEnumerable<global::System.Reflection.MethodInfo>> dictionary2 = new global::System.Collections.Generic.Dictionary<global::System.Type, global::System.Collections.Generic.IEnumerable<global::System.Reflection.MethodInfo>>();
			global::System.Threading.Thread.MemoryBarrier();
			extensionMethodMap = dictionary2;
			TryArrayGet tryArrayGet = StaticLuaCallbacks.__tryArrayGet;
			global::System.Threading.Thread.MemoryBarrier();
			genTryArrayGetPtr = tryArrayGet;
			TryArraySet tryArraySet = StaticLuaCallbacks.__tryArraySet;
			global::System.Threading.Thread.MemoryBarrier();
			genTryArraySetPtr = tryArraySet;
		}
	}
}
