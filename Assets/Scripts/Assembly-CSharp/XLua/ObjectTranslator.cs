using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using UnityEngine;
using XLua.CSObjectWrap;
using XLua.LuaDLL;

namespace XLua
{
	public class ObjectTranslator
	{
		private class IniterAdderUnityEngineVector2
		{
			static IniterAdderUnityEngineVector2()
			{
				LuaEnv.AddIniter(Init);
			}

			private static void Init(LuaEnv luaenv, ObjectTranslator translator)
			{
				translator.RegisterPushAndGetAndUpdate<global::UnityEngine.Vector2>(translator.PushUnityEngineVector2, translator.Get, translator.UpdateUnityEngineVector2);
				translator.RegisterPushAndGetAndUpdate<global::UnityEngine.Vector3>(translator.PushUnityEngineVector3, translator.Get, translator.UpdateUnityEngineVector3);
				translator.RegisterPushAndGetAndUpdate<global::UnityEngine.Vector4>(translator.PushUnityEngineVector4, translator.Get, translator.UpdateUnityEngineVector4);
				translator.RegisterPushAndGetAndUpdate<global::UnityEngine.Color>(translator.PushUnityEngineColor, translator.Get, translator.UpdateUnityEngineColor);
				translator.RegisterPushAndGetAndUpdate<global::UnityEngine.Quaternion>(translator.PushUnityEngineQuaternion, translator.Get, translator.UpdateUnityEngineQuaternion);
				translator.RegisterPushAndGetAndUpdate<global::UnityEngine.Ray>(translator.PushUnityEngineRay, translator.Get, translator.UpdateUnityEngineRay);
				translator.RegisterPushAndGetAndUpdate<global::UnityEngine.Bounds>(translator.PushUnityEngineBounds, translator.Get, translator.UpdateUnityEngineBounds);
				translator.RegisterPushAndGetAndUpdate<global::UnityEngine.Ray2D>(translator.PushUnityEngineRay2D, translator.Get, translator.UpdateUnityEngineRay2D);
			}
		}

		internal enum LOGLEVEL
		{
			NO,
			INFO,
			WARN,
			ERROR
		}

		public delegate void PushCSObject(global::System.IntPtr L, object obj);

		public delegate object GetCSObject(global::System.IntPtr L, int idx);

		public delegate void UpdateCSObject(global::System.IntPtr L, int idx, object obj);

		public delegate void GetFunc<T>(global::System.IntPtr L, int idx, out T val);

		[global::System.SerializableAttribute]
		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private sealed class _003C_003Ec
		{
			public static readonly _003C_003Ec _003C_003E9 = new _003C_003Ec();

			public static global::System.Func<global::System.Reflection.MethodInfo, bool> _003C_003E9__66_1;

			public static global::System.Func<global::System.Reflection.MethodInfo, int> _003C_003E9__66_2;

			public static global::System.Func<global::System.Reflection.MethodInfo, bool> _003C_003E9__66_3;

			public static global::System.Func<global::System.Reflection.MethodInfo, int> _003C_003E9__66_4;

			public static global::System.Func<global::XLua.DelegateBridgeBase, global::System.Delegate> _003C_003E9__66_0;

			public static global::System.Func<global::XLua.DelegateBridgeBase, global::System.Delegate> _003C_003E9__66_5;

			public static global::System.Func<global::System.Reflection.ParameterInfo, global::System.Type> _003C_003E9__66_6;

			public static global::System.Func<global::System.Reflection.MethodInfo, bool> _003C_003E9__67_0;

			internal bool _003CgetCreatorUsingGeneric_003Eb__66_1(global::System.Reflection.MethodInfo m)
			{
				return m.Name == "Action";
			}

			internal int _003CgetCreatorUsingGeneric_003Eb__66_2(global::System.Reflection.MethodInfo m)
			{
				return m.GetParameters().Length;
			}

			internal bool _003CgetCreatorUsingGeneric_003Eb__66_3(global::System.Reflection.MethodInfo m)
			{
				return m.Name == "Func";
			}

			internal int _003CgetCreatorUsingGeneric_003Eb__66_4(global::System.Reflection.MethodInfo m)
			{
				return m.GetParameters().Length;
			}

			internal global::System.Delegate _003CgetCreatorUsingGeneric_003Eb__66_0(DelegateBridgeBase x)
			{
				return null;
			}

			internal global::System.Delegate _003CgetCreatorUsingGeneric_003Eb__66_5(DelegateBridgeBase x)
			{
				return null;
			}

			internal global::System.Type _003CgetCreatorUsingGeneric_003Eb__66_6(global::System.Reflection.ParameterInfo pinfo)
			{
				return pinfo.ParameterType;
			}

			internal bool _003CgetDelegate_003Eb__67_0(global::System.Reflection.MethodInfo m)
			{
				if (m.IsGenericMethodDefinition)
				{
					return false;
				}
				if (m.Name.StartsWith("__Gen_Delegate_Imp"))
				{
					return true;
				}
				return m.Name == "Action";
			}
		}

		private static IniterAdderUnityEngineVector2 s_IniterAdderUnityEngineVector2_dumb_obj = new IniterAdderUnityEngineVector2();

		private int UnityEngineVector2_TypeID = -1;

		private int UnityEngineVector3_TypeID = -1;

		private int UnityEngineVector4_TypeID = -1;

		private int UnityEngineColor_TypeID = -1;

		private int UnityEngineQuaternion_TypeID = -1;

		private int UnityEngineRay_TypeID = -1;

		private int UnityEngineBounds_TypeID = -1;

		private int UnityEngineRay2D_TypeID = -1;

		private static global::XLua.CSObjectWrap.XLua_Gen_Initer_Register__ s_gen_reg_dumb_obj = new global::XLua.CSObjectWrap.XLua_Gen_Initer_Register__();

		internal MethodWrapsCache methodWrapsCache;

		internal ObjectCheckers objectCheckers;

		internal ObjectCasters objectCasters;

		internal readonly ObjectPool objects = new ObjectPool();

		internal readonly global::System.Collections.Generic.Dictionary<object, int> reverseMap = new global::System.Collections.Generic.Dictionary<object, int>(new ReferenceEqualsComparer());

		internal LuaEnv luaEnv;

		internal StaticLuaCallbacks metaFunctions;

		internal global::System.Collections.Generic.List<global::System.Reflection.Assembly> assemblies;

		private global::XLua.LuaDLL.lua_CSFunction importTypeFunction;

		private global::XLua.LuaDLL.lua_CSFunction loadAssemblyFunction;

		private global::XLua.LuaDLL.lua_CSFunction castFunction;

		private readonly global::System.Collections.Generic.Dictionary<global::System.Type, global::System.Action<global::System.IntPtr>> delayWrap = new global::System.Collections.Generic.Dictionary<global::System.Type, global::System.Action<global::System.IntPtr>>();

		private readonly global::System.Collections.Generic.Dictionary<global::System.Type, global::System.Func<int, global::XLua.LuaEnv, global::XLua.LuaBase>> interfaceBridgeCreators = new global::System.Collections.Generic.Dictionary<global::System.Type, global::System.Func<int, global::XLua.LuaEnv, global::XLua.LuaBase>>();

		private readonly global::System.Collections.Generic.Dictionary<global::System.Type, global::System.Type> aliasCfg = new global::System.Collections.Generic.Dictionary<global::System.Type, global::System.Type>();

		private global::System.Collections.Generic.Dictionary<global::System.Type, bool> loaded_types = new global::System.Collections.Generic.Dictionary<global::System.Type, bool>();

		public int cacheRef;

		private global::System.Reflection.MethodInfo[] genericAction;

		private global::System.Reflection.MethodInfo[] genericFunc;

		private global::System.Collections.Generic.Dictionary<global::System.Type, global::System.Func<global::XLua.DelegateBridgeBase, global::System.Delegate>> delegateCreatorCache = new global::System.Collections.Generic.Dictionary<global::System.Type, global::System.Func<global::XLua.DelegateBridgeBase, global::System.Delegate>>();

		private global::System.Collections.Generic.Dictionary<int, global::System.WeakReference> delegate_bridges = new global::System.Collections.Generic.Dictionary<int, global::System.WeakReference>();

		private int common_array_meta = -1;

		private int common_delegate_meta = -1;

		private int enumerable_pairs_func = -1;

		private global::System.Collections.Generic.Dictionary<global::System.Type, int> typeIdMap = new global::System.Collections.Generic.Dictionary<global::System.Type, int>();

		private global::System.Collections.Generic.Dictionary<int, global::System.Type> typeMap = new global::System.Collections.Generic.Dictionary<int, global::System.Type>();

		private global::System.Collections.Generic.HashSet<global::System.Type> privateAccessibleFlags = new global::System.Collections.Generic.HashSet<global::System.Type>();

		private global::System.Collections.Generic.Dictionary<object, int> enumMap = new global::System.Collections.Generic.Dictionary<object, int>();

		private global::System.Collections.Generic.List<global::XLua.LuaDLL.lua_CSFunction> fix_cs_functions = new global::System.Collections.Generic.List<global::XLua.LuaDLL.lua_CSFunction>();

		private global::System.Collections.Generic.Dictionary<global::System.Type, global::XLua.ObjectTranslator.PushCSObject> custom_push_funcs = new global::System.Collections.Generic.Dictionary<global::System.Type, global::XLua.ObjectTranslator.PushCSObject>();

		private global::System.Collections.Generic.Dictionary<global::System.Type, global::XLua.ObjectTranslator.GetCSObject> custom_get_funcs = new global::System.Collections.Generic.Dictionary<global::System.Type, global::XLua.ObjectTranslator.GetCSObject>();

		private global::System.Collections.Generic.Dictionary<global::System.Type, global::XLua.ObjectTranslator.UpdateCSObject> custom_update_funcs = new global::System.Collections.Generic.Dictionary<global::System.Type, global::XLua.ObjectTranslator.UpdateCSObject>();

		private global::System.Collections.Generic.Dictionary<global::System.Type, global::System.Delegate> push_func_with_type;

		private global::System.Collections.Generic.Dictionary<global::System.Type, global::System.Delegate> get_func_with_type;

		private int decimal_type_id = -1;

		private static IniterAdderUnityEngineVector2 IniterAdderUnityEngineVector2_dumb_obj => s_IniterAdderUnityEngineVector2_dumb_obj;

		private static global::XLua.CSObjectWrap.XLua_Gen_Initer_Register__ gen_reg_dumb_obj => s_gen_reg_dumb_obj;

		public void PushUnityEngineVector2(global::System.IntPtr L, global::UnityEngine.Vector2 val)
		{
			int num = UnityEngineVector2_TypeID;
			if (num == -1)
			{
				num = (UnityEngineVector2_TypeID = getTypeId(L, typeof(global::UnityEngine.Vector2), out var _, LOGLEVEL.NO));
			}
			if (global::XLua.LuaDLL.Lua.xlua_pack_float2(global::XLua.LuaDLL.Lua.xlua_pushstruct(L, 8u, num), 0, val.x, val.y))
			{
				return;
			}
			throw new global::System.Exception("pack fail fail for UnityEngine.Vector2 ,value=" + ((global::UnityEngine.Vector2)val).ToString());
		}

		public void Get(global::System.IntPtr L, int index, out global::UnityEngine.Vector2 val)
		{
			switch (global::XLua.LuaDLL.Lua.lua_type(L, index))
			{
			case LuaTypes.LUA_TUSERDATA:
			{
				string message;
				if (global::XLua.LuaDLL.Lua.xlua_gettypeid(L, index) == UnityEngineVector2_TypeID)
				{
					if (CopyByValue.UnPack(global::XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out val))
					{
						break;
					}
					message = "unpack fail for UnityEngine.Vector2";
				}
				else
				{
					message = "invalid userdata for UnityEngine.Vector2";
				}
				throw new global::System.Exception(message);
			}
			default:
			{
				object obj = objectCasters.GetCaster(typeof(global::UnityEngine.Vector2))(L, index, null);
				if (obj == null)
				{
					throw new global::System.NullReferenceException();
				}
				val = (global::UnityEngine.Vector2)obj;
				break;
			}
			case LuaTypes.LUA_TTABLE:
				CopyByValue.UnPack(this, L, index, out val);
				break;
			}
		}

		public void UpdateUnityEngineVector2(global::System.IntPtr L, int index, global::UnityEngine.Vector2 val)
		{
			string text;
			string text2;
			if (global::XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
			{
				if (global::XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != UnityEngineVector2_TypeID)
				{
					throw new global::System.Exception("invalid userdata for UnityEngine.Vector2");
				}
				if (global::XLua.LuaDLL.Lua.xlua_pack_float2(global::XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, val.x, val.y))
				{
					return;
				}
				text = ((global::UnityEngine.Vector2)val).ToString();
				text2 = "pack fail for UnityEngine.Vector2 ,value=";
			}
			else
			{
				text = global::XLua.LuaDLL.Lua.lua_type(L, index).ToString();
				text2 = "try to update a data with lua type:";
			}
			throw new global::System.Exception(text2 + text);
		}

		public void PushUnityEngineVector3(global::System.IntPtr L, global::UnityEngine.Vector3 val)
		{
			int num = UnityEngineVector3_TypeID;
			if (num == -1)
			{
				num = (UnityEngineVector3_TypeID = getTypeId(L, typeof(global::UnityEngine.Vector3), out var _, LOGLEVEL.NO));
			}
			if (global::XLua.LuaDLL.Lua.xlua_pack_float3(global::XLua.LuaDLL.Lua.xlua_pushstruct(L, 12u, num), 0, val.x, val.y, val.z))
			{
				return;
			}
			throw new global::System.Exception("pack fail fail for UnityEngine.Vector3 ,value=" + ((global::UnityEngine.Vector3)val).ToString());
		}

		public void Get(global::System.IntPtr L, int index, out global::UnityEngine.Vector3 val)
		{
			switch (global::XLua.LuaDLL.Lua.lua_type(L, index))
			{
			case LuaTypes.LUA_TUSERDATA:
			{
				string message;
				if (global::XLua.LuaDLL.Lua.xlua_gettypeid(L, index) == UnityEngineVector3_TypeID)
				{
					if (CopyByValue.UnPack(global::XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out val))
					{
						break;
					}
					message = "unpack fail for UnityEngine.Vector3";
				}
				else
				{
					message = "invalid userdata for UnityEngine.Vector3";
				}
				throw new global::System.Exception(message);
			}
			default:
			{
				object obj = objectCasters.GetCaster(typeof(global::UnityEngine.Vector3))(L, index, null);
				if (obj == null)
				{
					throw new global::System.NullReferenceException();
				}
				val = (global::UnityEngine.Vector3)obj;
				break;
			}
			case LuaTypes.LUA_TTABLE:
				CopyByValue.UnPack(this, L, index, out val);
				break;
			}
		}

		public void UpdateUnityEngineVector3(global::System.IntPtr L, int index, global::UnityEngine.Vector3 val)
		{
			string text;
			string text2;
			if (global::XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
			{
				if (global::XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != UnityEngineVector3_TypeID)
				{
					throw new global::System.Exception("invalid userdata for UnityEngine.Vector3");
				}
				if (global::XLua.LuaDLL.Lua.xlua_pack_float3(global::XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, val.x, val.y, val.z))
				{
					return;
				}
				text = ((global::UnityEngine.Vector3)val).ToString();
				text2 = "pack fail for UnityEngine.Vector3 ,value=";
			}
			else
			{
				text = global::XLua.LuaDLL.Lua.lua_type(L, index).ToString();
				text2 = "try to update a data with lua type:";
			}
			throw new global::System.Exception(text2 + text);
		}

		public void PushUnityEngineVector4(global::System.IntPtr L, global::UnityEngine.Vector4 val)
		{
			int num = UnityEngineVector4_TypeID;
			if (num == -1)
			{
				num = (UnityEngineVector4_TypeID = getTypeId(L, typeof(global::UnityEngine.Vector4), out var _, LOGLEVEL.NO));
			}
			if (global::XLua.LuaDLL.Lua.xlua_pack_float4(global::XLua.LuaDLL.Lua.xlua_pushstruct(L, 16u, num), 0, val.x, val.y, val.z, val.w))
			{
				return;
			}
			throw new global::System.Exception("pack fail fail for UnityEngine.Vector4 ,value=" + ((global::UnityEngine.Vector4)val).ToString());
		}

		public void Get(global::System.IntPtr L, int index, out global::UnityEngine.Vector4 val)
		{
			switch (global::XLua.LuaDLL.Lua.lua_type(L, index))
			{
			case LuaTypes.LUA_TUSERDATA:
			{
				string message;
				if (global::XLua.LuaDLL.Lua.xlua_gettypeid(L, index) == UnityEngineVector4_TypeID)
				{
					if (CopyByValue.UnPack(global::XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out val))
					{
						break;
					}
					message = "unpack fail for UnityEngine.Vector4";
				}
				else
				{
					message = "invalid userdata for UnityEngine.Vector4";
				}
				throw new global::System.Exception(message);
			}
			default:
			{
				object obj = objectCasters.GetCaster(typeof(global::UnityEngine.Vector4))(L, index, null);
				if (obj == null)
				{
					throw new global::System.NullReferenceException();
				}
				val = (global::UnityEngine.Vector4)obj;
				break;
			}
			case LuaTypes.LUA_TTABLE:
				CopyByValue.UnPack(this, L, index, out val);
				break;
			}
		}

		public void UpdateUnityEngineVector4(global::System.IntPtr L, int index, global::UnityEngine.Vector4 val)
		{
			string text;
			string text2;
			if (global::XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
			{
				if (global::XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != UnityEngineVector4_TypeID)
				{
					throw new global::System.Exception("invalid userdata for UnityEngine.Vector4");
				}
				if (global::XLua.LuaDLL.Lua.xlua_pack_float4(global::XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, val.x, val.y, val.z, val.w))
				{
					return;
				}
				text = ((global::UnityEngine.Vector4)val).ToString();
				text2 = "pack fail for UnityEngine.Vector4 ,value=";
			}
			else
			{
				text = global::XLua.LuaDLL.Lua.lua_type(L, index).ToString();
				text2 = "try to update a data with lua type:";
			}
			throw new global::System.Exception(text2 + text);
		}

		public void PushUnityEngineColor(global::System.IntPtr L, global::UnityEngine.Color val)
		{
			int num = UnityEngineColor_TypeID;
			if (num == -1)
			{
				num = (UnityEngineColor_TypeID = getTypeId(L, typeof(global::UnityEngine.Color), out var _, LOGLEVEL.NO));
			}
			if (global::XLua.LuaDLL.Lua.xlua_pack_float4(global::XLua.LuaDLL.Lua.xlua_pushstruct(L, 16u, num), 0, val.r, val.g, val.b, val.a))
			{
				return;
			}
			throw new global::System.Exception("pack fail fail for UnityEngine.Color ,value=" + ((global::UnityEngine.Color)val).ToString());
		}

		public void Get(global::System.IntPtr L, int index, out global::UnityEngine.Color val)
		{
			switch (global::XLua.LuaDLL.Lua.lua_type(L, index))
			{
			case LuaTypes.LUA_TUSERDATA:
			{
				string message;
				if (global::XLua.LuaDLL.Lua.xlua_gettypeid(L, index) == UnityEngineColor_TypeID)
				{
					if (CopyByValue.UnPack(global::XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out val))
					{
						break;
					}
					message = "unpack fail for UnityEngine.Color";
				}
				else
				{
					message = "invalid userdata for UnityEngine.Color";
				}
				throw new global::System.Exception(message);
			}
			default:
			{
				object obj = objectCasters.GetCaster(typeof(global::UnityEngine.Color))(L, index, null);
				if (obj == null)
				{
					throw new global::System.NullReferenceException();
				}
				val = (global::UnityEngine.Color)obj;
				break;
			}
			case LuaTypes.LUA_TTABLE:
				CopyByValue.UnPack(this, L, index, out val);
				break;
			}
		}

		public void UpdateUnityEngineColor(global::System.IntPtr L, int index, global::UnityEngine.Color val)
		{
			string text;
			string text2;
			if (global::XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
			{
				if (global::XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != UnityEngineColor_TypeID)
				{
					throw new global::System.Exception("invalid userdata for UnityEngine.Color");
				}
				if (global::XLua.LuaDLL.Lua.xlua_pack_float4(global::XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, val.r, val.g, val.b, val.a))
				{
					return;
				}
				text = ((global::UnityEngine.Color)val).ToString();
				text2 = "pack fail for UnityEngine.Color ,value=";
			}
			else
			{
				text = global::XLua.LuaDLL.Lua.lua_type(L, index).ToString();
				text2 = "try to update a data with lua type:";
			}
			throw new global::System.Exception(text2 + text);
		}

		public void PushUnityEngineQuaternion(global::System.IntPtr L, global::UnityEngine.Quaternion val)
		{
			int num = UnityEngineQuaternion_TypeID;
			if (num == -1)
			{
				num = (UnityEngineQuaternion_TypeID = getTypeId(L, typeof(global::UnityEngine.Quaternion), out var _, LOGLEVEL.NO));
			}
			if (global::XLua.LuaDLL.Lua.xlua_pack_float4(global::XLua.LuaDLL.Lua.xlua_pushstruct(L, 16u, num), 0, val.x, val.y, val.z, val.w))
			{
				return;
			}
			throw new global::System.Exception("pack fail fail for UnityEngine.Quaternion ,value=" + ((global::UnityEngine.Quaternion)val).ToString());
		}

		public void Get(global::System.IntPtr L, int index, out global::UnityEngine.Quaternion val)
		{
			switch (global::XLua.LuaDLL.Lua.lua_type(L, index))
			{
			case LuaTypes.LUA_TUSERDATA:
			{
				string message;
				if (global::XLua.LuaDLL.Lua.xlua_gettypeid(L, index) == UnityEngineQuaternion_TypeID)
				{
					if (CopyByValue.UnPack(global::XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out val))
					{
						break;
					}
					message = "unpack fail for UnityEngine.Quaternion";
				}
				else
				{
					message = "invalid userdata for UnityEngine.Quaternion";
				}
				throw new global::System.Exception(message);
			}
			default:
			{
				object obj = objectCasters.GetCaster(typeof(global::UnityEngine.Quaternion))(L, index, null);
				if (obj == null)
				{
					throw new global::System.NullReferenceException();
				}
				val = (global::UnityEngine.Quaternion)obj;
				break;
			}
			case LuaTypes.LUA_TTABLE:
				CopyByValue.UnPack(this, L, index, out val);
				break;
			}
		}

		public void UpdateUnityEngineQuaternion(global::System.IntPtr L, int index, global::UnityEngine.Quaternion val)
		{
			string text;
			string text2;
			if (global::XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
			{
				if (global::XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != UnityEngineQuaternion_TypeID)
				{
					throw new global::System.Exception("invalid userdata for UnityEngine.Quaternion");
				}
				if (global::XLua.LuaDLL.Lua.xlua_pack_float4(global::XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, val.x, val.y, val.z, val.w))
				{
					return;
				}
				text = ((global::UnityEngine.Quaternion)val).ToString();
				text2 = "pack fail for UnityEngine.Quaternion ,value=";
			}
			else
			{
				text = global::XLua.LuaDLL.Lua.lua_type(L, index).ToString();
				text2 = "try to update a data with lua type:";
			}
			throw new global::System.Exception(text2 + text);
		}

		public void PushUnityEngineRay(global::System.IntPtr L, global::UnityEngine.Ray val)
		{
			int num = UnityEngineRay_TypeID;
			if (num == -1)
			{
				num = (UnityEngineRay_TypeID = getTypeId(L, typeof(global::UnityEngine.Ray), out var _, LOGLEVEL.NO));
			}
			if (CopyByValue.Pack(global::XLua.LuaDLL.Lua.xlua_pushstruct(L, 24u, num), 0, val))
			{
				return;
			}
			throw new global::System.Exception("pack fail fail for UnityEngine.Ray ,value=" + ((global::UnityEngine.Ray)val).ToString());
		}

		public void Get(global::System.IntPtr L, int index, out global::UnityEngine.Ray val)
		{
			switch (global::XLua.LuaDLL.Lua.lua_type(L, index))
			{
			case LuaTypes.LUA_TUSERDATA:
			{
				string message;
				if (global::XLua.LuaDLL.Lua.xlua_gettypeid(L, index) == UnityEngineRay_TypeID)
				{
					if (CopyByValue.UnPack(global::XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out val))
					{
						break;
					}
					message = "unpack fail for UnityEngine.Ray";
				}
				else
				{
					message = "invalid userdata for UnityEngine.Ray";
				}
				throw new global::System.Exception(message);
			}
			default:
			{
				object obj = objectCasters.GetCaster(typeof(global::UnityEngine.Ray))(L, index, null);
				if (obj == null)
				{
					throw new global::System.NullReferenceException();
				}
				val = (global::UnityEngine.Ray)obj;
				break;
			}
			case LuaTypes.LUA_TTABLE:
				CopyByValue.UnPack(this, L, index, out val);
				break;
			}
		}

		public void UpdateUnityEngineRay(global::System.IntPtr L, int index, global::UnityEngine.Ray val)
		{
			string text;
			string text2;
			if (global::XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
			{
				if (global::XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != UnityEngineRay_TypeID)
				{
					throw new global::System.Exception("invalid userdata for UnityEngine.Ray");
				}
				if (CopyByValue.Pack(global::XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, val))
				{
					return;
				}
				text = ((global::UnityEngine.Ray)val).ToString();
				text2 = "pack fail for UnityEngine.Ray ,value=";
			}
			else
			{
				text = global::XLua.LuaDLL.Lua.lua_type(L, index).ToString();
				text2 = "try to update a data with lua type:";
			}
			throw new global::System.Exception(text2 + text);
		}

		public void PushUnityEngineBounds(global::System.IntPtr L, global::UnityEngine.Bounds val)
		{
			int num = UnityEngineBounds_TypeID;
			if (num == -1)
			{
				num = (UnityEngineBounds_TypeID = getTypeId(L, typeof(global::UnityEngine.Bounds), out var _, LOGLEVEL.NO));
			}
			if (CopyByValue.Pack(global::XLua.LuaDLL.Lua.xlua_pushstruct(L, 24u, num), 0, val))
			{
				return;
			}
			throw new global::System.Exception("pack fail fail for UnityEngine.Bounds ,value=" + ((global::UnityEngine.Bounds)val).ToString());
		}

		public void Get(global::System.IntPtr L, int index, out global::UnityEngine.Bounds val)
		{
			switch (global::XLua.LuaDLL.Lua.lua_type(L, index))
			{
			case LuaTypes.LUA_TUSERDATA:
			{
				string message;
				if (global::XLua.LuaDLL.Lua.xlua_gettypeid(L, index) == UnityEngineBounds_TypeID)
				{
					if (CopyByValue.UnPack(global::XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out val))
					{
						break;
					}
					message = "unpack fail for UnityEngine.Bounds";
				}
				else
				{
					message = "invalid userdata for UnityEngine.Bounds";
				}
				throw new global::System.Exception(message);
			}
			default:
			{
				object obj = objectCasters.GetCaster(typeof(global::UnityEngine.Bounds))(L, index, null);
				if (obj == null)
				{
					throw new global::System.NullReferenceException();
				}
				val = (global::UnityEngine.Bounds)obj;
				break;
			}
			case LuaTypes.LUA_TTABLE:
				CopyByValue.UnPack(this, L, index, out val);
				break;
			}
		}

		public void UpdateUnityEngineBounds(global::System.IntPtr L, int index, global::UnityEngine.Bounds val)
		{
			string text;
			string text2;
			if (global::XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
			{
				if (global::XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != UnityEngineBounds_TypeID)
				{
					throw new global::System.Exception("invalid userdata for UnityEngine.Bounds");
				}
				if (CopyByValue.Pack(global::XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, val))
				{
					return;
				}
				text = ((global::UnityEngine.Bounds)val).ToString();
				text2 = "pack fail for UnityEngine.Bounds ,value=";
			}
			else
			{
				text = global::XLua.LuaDLL.Lua.lua_type(L, index).ToString();
				text2 = "try to update a data with lua type:";
			}
			throw new global::System.Exception(text2 + text);
		}

		public void PushUnityEngineRay2D(global::System.IntPtr L, global::UnityEngine.Ray2D val)
		{
			int num = UnityEngineRay2D_TypeID;
			if (num == -1)
			{
				num = (UnityEngineRay2D_TypeID = getTypeId(L, typeof(global::UnityEngine.Ray2D), out var _, LOGLEVEL.NO));
			}
			if (CopyByValue.Pack(global::XLua.LuaDLL.Lua.xlua_pushstruct(L, 16u, num), 0, val))
			{
				return;
			}
			throw new global::System.Exception("pack fail fail for UnityEngine.Ray2D ,value=" + ((global::UnityEngine.Ray2D)val).ToString());
		}

		public void Get(global::System.IntPtr L, int index, out global::UnityEngine.Ray2D val)
		{
			switch (global::XLua.LuaDLL.Lua.lua_type(L, index))
			{
			case LuaTypes.LUA_TUSERDATA:
			{
				string message;
				if (global::XLua.LuaDLL.Lua.xlua_gettypeid(L, index) == UnityEngineRay2D_TypeID)
				{
					if (CopyByValue.UnPack(global::XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out val))
					{
						break;
					}
					message = "unpack fail for UnityEngine.Ray2D";
				}
				else
				{
					message = "invalid userdata for UnityEngine.Ray2D";
				}
				throw new global::System.Exception(message);
			}
			default:
			{
				object obj = objectCasters.GetCaster(typeof(global::UnityEngine.Ray2D))(L, index, null);
				if (obj == null)
				{
					throw new global::System.NullReferenceException();
				}
				val = (global::UnityEngine.Ray2D)obj;
				break;
			}
			case LuaTypes.LUA_TTABLE:
				CopyByValue.UnPack(this, L, index, out val);
				break;
			}
		}

		public void UpdateUnityEngineRay2D(global::System.IntPtr L, int index, global::UnityEngine.Ray2D val)
		{
			string text;
			string text2;
			if (global::XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
			{
				if (global::XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != UnityEngineRay2D_TypeID)
				{
					throw new global::System.Exception("invalid userdata for UnityEngine.Ray2D");
				}
				if (CopyByValue.Pack(global::XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, val))
				{
					return;
				}
				text = ((global::UnityEngine.Ray2D)val).ToString();
				text2 = "pack fail for UnityEngine.Ray2D ,value=";
			}
			else
			{
				text = global::XLua.LuaDLL.Lua.lua_type(L, index).ToString();
				text2 = "try to update a data with lua type:";
			}
			throw new global::System.Exception(text2 + text);
		}

		public void DelayWrapLoader(global::System.Type type, global::System.Action<global::System.IntPtr> loader)
		{
			delayWrap[type] = loader;
		}

		public void AddInterfaceBridgeCreator(global::System.Type type, global::System.Func<int, global::XLua.LuaEnv, global::XLua.LuaBase> creator)
		{
			interfaceBridgeCreators.Add(type, creator);
		}

		public bool TryDelayWrapLoader(global::System.IntPtr L, global::System.Type type)
		{
			if (!loaded_types.ContainsKey(type))
			{
				loaded_types.Add(type, value: true);
				int num = global::XLua.LuaDLL.Lua.luaL_newmetatable(L, type.FullName);
				global::XLua.LuaDLL.Lua.lua_pop(L, 1);
				int num2 = global::XLua.LuaDLL.Lua.lua_gettop(L);
				if (delayWrap.TryGetValue(type, out var value))
				{
					bool flag = delayWrap.Remove(type);
					value(L);
				}
				else
				{
					Utils.ReflectionWrap(L, type, privateAccessibleFlags.Contains(type));
				}
				int num3 = global::XLua.LuaDLL.Lua.lua_gettop(L);
				if (num2 == num3)
				{
					global::System.Type[] nestedTypes = type.GetNestedTypes(global::System.Reflection.BindingFlags.Public);
					if (nestedTypes.Length < 1)
					{
						return true;
					}
					long num4 = 0L;
					int num5 = 0;
					while (true)
					{
						global::System.Type type2 = nestedTypes[(nint)num4];
						if (!type2.IsGenericTypeDefinition())
						{
							int typeId = getTypeId(L, type2, out var _, LOGLEVEL.NO);
						}
						if (num5 + 1 >= nestedTypes.Length)
						{
							break;
						}
						num4 = (uint)(num5 + 1);
						num5++;
					}
					return true;
				}
				throw new global::System.Exception("top change, before:" + num2 + ", after:" + global::XLua.LuaDLL.Lua.lua_gettop(L));
			}
			return true;
		}

		public void Alias(global::System.Type type, string alias)
		{
			global::System.Type type2 = FindType(alias);
			if (!(type2 == null))
			{
				aliasCfg[type2] = type;
				return;
			}
			throw new global::System.ArgumentException("Can not find " + alias);
		}

		private void addAssemblieByName(global::System.Collections.Generic.IEnumerable<global::System.Reflection.Assembly> assemblies_usorted, string name)
		{
			foreach (global::System.Reflection.Assembly item in assemblies_usorted)
			{
				if (!item.FullName.StartsWith(name) || assemblies.Contains(item))
				{
					continue;
				}
				assemblies.Add(item);
				break;
			}
		}

		public ObjectTranslator(LuaEnv luaenv, global::System.IntPtr L)
		{
			assemblies = new global::System.Collections.Generic.List<global::System.Reflection.Assembly>();
			assemblies.Add(global::System.Reflection.Assembly.GetExecutingAssembly());
			global::System.Reflection.Assembly[] array = global::System.AppDomain.CurrentDomain.GetAssemblies();
			addAssemblieByName(array, "mscorlib,");
			addAssemblieByName(array, "System,");
			addAssemblieByName(array, "System.Core,");
			int num = array.Length;
			if (num >= 1)
			{
				long num2 = 0L;
				uint num3 = (uint)num;
				while (true)
				{
					if ((uint)num2 >= num3)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					global::System.Collections.Generic.List<global::System.Reflection.Assembly> list = assemblies;
					if (list == null)
					{
						throw new global::System.NullReferenceException();
					}
					global::System.Reflection.Assembly item = array[(nint)num2];
					if (!list.Contains(item))
					{
						assemblies.Add(item);
					}
					int num4 = array.Length;
					if (num2 + 1L >= num4)
					{
						break;
					}
					num2++;
					num3 = (uint)num4;
				}
			}
			luaEnv = luaenv;
			objectCasters = new ObjectCasters(this);
			objectCheckers = new ObjectCheckers(this);
			methodWrapsCache = new MethodWrapsCache(this, objectCheckers, objectCasters);
			metaFunctions = new StaticLuaCallbacks();
			importTypeFunction = StaticLuaCallbacks.ImportType;
			loadAssemblyFunction = StaticLuaCallbacks.LoadAssembly;
			castFunction = StaticLuaCallbacks.Cast;
			global::XLua.LuaDLL.Lua.lua_newtable(L);
			global::XLua.LuaDLL.Lua.lua_newtable(L);
			global::XLua.LuaDLL.Lua.xlua_pushasciistring(L, "__mode");
			global::XLua.LuaDLL.Lua.xlua_pushasciistring(L, "v");
			global::XLua.LuaDLL.Lua.lua_rawset(L, -3);
			int num5 = global::XLua.LuaDLL.Lua.lua_setmetatable(L, -2);
			cacheRef = global::XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
		}

		private void initCSharpCallLua()
		{
		}

		private global::System.Func<global::XLua.DelegateBridgeBase, global::System.Delegate> getCreatorUsingGeneric(DelegateBridgeBase bridge, global::System.Type delegateType, global::System.Reflection.MethodInfo delegateMethod)
		{
			global::System.Reflection.MethodInfo[] array = genericAction;
			if (array == null)
			{
				global::System.Reflection.MethodInfo[] methods = typeof(DelegateBridge).GetMethods(global::System.Reflection.BindingFlags.DeclaredOnly | global::System.Reflection.BindingFlags.Instance | global::System.Reflection.BindingFlags.Public);
				genericAction = (from m in methods
					where m.Name == "Action"
					orderby m.GetParameters().Length
					select m).ToArray();
				genericFunc = (from m in methods
					where m.Name == "Func"
					orderby m.GetParameters().Length
					select m).ToArray();
				array = genericAction;
			}
			global::System.Func<global::XLua.DelegateBridgeBase, global::System.Delegate> func;
			global::System.Reflection.ParameterInfo[] parameters;
			if (array.Length == 5)
			{
				if (genericFunc.Length != 5)
				{
					func = null;
				}
				else
				{
					parameters = delegateMethod.GetParameters();
					if (!delegateMethod.ReturnType.IsValueType() || !(delegateMethod.ReturnType != typeof(void)))
					{
						int num = parameters.Length;
						if (num <= 4)
						{
							if (num < 1)
							{
								goto IL_04ae;
							}
							long num2 = 0L;
							int num3 = 0;
							while (true)
							{
								global::System.Reflection.ParameterInfo parameterInfo = parameters[(nint)num2];
								if (parameterInfo.ParameterType.IsValueType() || parameterInfo.IsOut || parameterInfo.ParameterType.IsByRef)
								{
									break;
								}
								if (num3 + 1 >= parameters.Length)
								{
									goto IL_04ae;
								}
								num2++;
								num3++;
							}
							func = (DelegateBridgeBase x) => (global::System.Delegate)null;
							if (func == null)
							{
								func = (DelegateBridgeBase x) => (global::System.Delegate)null;
								if (func == null)
								{
									goto IL_04ae;
								}
							}
							return func;
						}
					}
					func = (DelegateBridgeBase x) => (global::System.Delegate)null;
				}
			}
			else
			{
				func = null;
			}
			return func;
			IL_04ae:
			global::System.Collections.Generic.IEnumerable<global::System.Type> enumerable = parameters.Select((global::System.Reflection.ParameterInfo pinfo) => pinfo.ParameterType);
			global::System.Reflection.MethodInfo genericMethodInfo = null;
			if (delegateMethod.ReturnType == typeof(void))
			{
				genericMethodInfo = genericAction[parameters.Length];
			}
			else
			{
				genericMethodInfo = genericFunc[parameters.Length];
				global::System.Type[] array2 = new global::System.Type[1];
				global::System.Type returnType = delegateMethod.ReturnType;
				if (returnType is not null)
				{
					array2[0] = returnType;
					enumerable = enumerable.Concat(array2);
				}
				else
				{
					array2[0] = returnType;
					enumerable = enumerable.Concat(array2);
				}
			}
			if (genericMethodInfo.IsGenericMethodDefinition)
			{
				global::System.Reflection.MethodInfo methodInfo = genericMethodInfo.MakeGenericMethod(enumerable.ToArray());
				func = (DelegateBridgeBase o) => global::System.Delegate.CreateDelegate(delegateType, o, methodInfo);
			}
			else
			{
				func = (DelegateBridgeBase o) => global::System.Delegate.CreateDelegate(delegateType, o, genericMethodInfo);
			}
			return func;
		}

		private global::System.Delegate getDelegate(DelegateBridgeBase bridge, global::System.Type delegateType)
		{
			global::System.Delegate delegateByType = bridge.GetDelegateByType(delegateType);
			global::System.Func<global::XLua.DelegateBridgeBase, global::System.Delegate> value;
			global::System.Func<global::XLua.DelegateBridgeBase, global::System.Delegate> func;
			global::System.Reflection.MethodInfo method;
			global::System.Func<global::XLua.DelegateBridgeBase, global::System.Delegate> func2;
			if (delegateByType is null)
			{
				if (delegateType == typeof(global::System.Delegate))
				{
					return null;
				}
				if (delegateType == typeof(global::System.MulticastDelegate))
				{
					return null;
				}
				if (delegateCreatorCache.TryGetValue(delegateType, out value))
				{
					func = value;
					goto IL_0401;
				}
				method = delegateType.GetMethod("Invoke");
				global::System.Reflection.MethodInfo[] array = bridge.GetType().GetMethods(global::System.Reflection.BindingFlags.DeclaredOnly | global::System.Reflection.BindingFlags.Instance | global::System.Reflection.BindingFlags.Public).Where((global::System.Reflection.MethodInfo m) =>
				{
					if (m.IsGenericMethodDefinition)
					{
						return false;
					}
					return m.Name.StartsWith("__Gen_Delegate_Imp") || m.Name == "Action";
				})
					.ToArray();
				if (array.Length < 1)
				{
					goto IL_034c;
				}
				long num = 0L;
				int num2 = 0;
				while (array[(nint)num].IsConstructor || !Utils.IsParamsMatch(method, array[(nint)num]))
				{
					if (num2 + 1 >= array.Length)
					{
						goto IL_034c;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
				global::System.Reflection.MethodInfo foundMethod = array[(nint)num];
				func2 = (DelegateBridgeBase o) => global::System.Delegate.CreateDelegate(delegateType, o, foundMethod);
				if (func2 != null)
				{
					func = func2;
				}
				else
				{
					func2 = getCreatorUsingGeneric(null, delegateType, method);
					func = func2;
				}
				goto IL_03d3;
			}
			return delegateByType;
			IL_034c:
			if (value != null)
			{
				func2 = value;
				func = value;
			}
			else
			{
				func2 = getCreatorUsingGeneric(null, delegateType, method);
				func = func2;
			}
			goto IL_03d3;
			IL_0401:
			delegateByType = func(bridge);
			if (delegateByType is not null)
			{
				return delegateByType;
			}
			throw new global::System.InvalidCastException("This type must add to CSharpCallLua: " + delegateType.GetFriendlyName());
			IL_03d3:
			delegateCreatorCache.Add(delegateType, func2);
			goto IL_0401;
		}

		public object CreateDelegateBridge(global::System.IntPtr L, global::System.Type delegateType, int idx)
		{
			global::XLua.LuaDLL.Lua.lua_pushvalue(L, idx);
			int num = global::XLua.LuaDLL.Lua.lua_rawget(L, LuaIndexes.LUA_REGISTRYINDEX);
			object obj;
			if (global::XLua.LuaDLL.Lua.lua_isnil(L, -1))
			{
				global::XLua.LuaDLL.Lua.lua_pop(L, 1);
			}
			else
			{
				int key = global::XLua.LuaDLL.Lua.xlua_tointeger(L, -1);
				global::XLua.LuaDLL.Lua.lua_pop(L, 1);
				if (delegate_bridges[key].IsAlive)
				{
					bool flag = delegateType == null;
					obj = delegate_bridges[key].Target;
					if (!flag)
					{
						DelegateBridgeBase delegateBridgeBase = obj as DelegateBridgeBase;
						global::System.Delegate obj2;
						if (delegateBridgeBase.TryGetDelegate(delegateType, out var value))
						{
							obj2 = value;
						}
						else
						{
							obj2 = getDelegate(delegateBridgeBase, delegateType);
							delegateBridgeBase.AddDelegate(delegateType, obj2);
						}
						obj = obj2;
					}
					return obj;
				}
			}
			global::XLua.LuaDLL.Lua.lua_pushvalue(L, idx);
			int num2 = global::XLua.LuaDLL.Lua.luaL_ref(L);
			global::XLua.LuaDLL.Lua.lua_pushvalue(L, idx);
			global::XLua.LuaDLL.Lua.lua_pushnumber(L, num2);
			global::XLua.LuaDLL.Lua.lua_rawset(L, LuaIndexes.LUA_REGISTRYINDEX);
			LuaEnv luaenv = luaEnv;
			DelegateBridge delegateBridge;
			global::System.Exception ex2;
			try
			{
				delegateBridge = new DelegateBridge(num2, luaenv);
			}
			catch (global::System.Exception ex)
			{
				ex2 = ex;
				global::XLua.LuaDLL.Lua.lua_pushvalue(L, idx);
				global::XLua.LuaDLL.Lua.lua_pushnil(L);
				global::XLua.LuaDLL.Lua.lua_rawset(L, LuaIndexes.LUA_REGISTRYINDEX);
				global::XLua.LuaDLL.Lua.lua_pushnil(L);
				global::XLua.LuaDLL.Lua.xlua_rawseti(L, LuaIndexes.LUA_REGISTRYINDEX, num2);
				throw ex2;
			}
			if (delegateType == null)
			{
				delegate_bridges[num2] = new global::System.WeakReference(delegateBridge);
				obj = delegateBridge;
			}
			else
			{
				global::System.Delegate obj3;
				try
				{
					obj3 = getDelegate(delegateBridge, delegateType);
					delegateBridge.AddDelegate(delegateType, obj3);
					delegate_bridges[num2] = new global::System.WeakReference(delegateBridge);
				}
				catch (global::System.Exception ex3)
				{
					ex2 = ex3;
					delegateBridge.Dispose();
					throw ex2;
				}
				obj = obj3;
			}
			return obj;
		}

		public bool AllDelegateBridgeReleased()
		{
			int num;
			using (global::System.Collections.Generic.Dictionary<int, global::System.WeakReference>.Enumerator enumerator = delegate_bridges.GetEnumerator())
			{
				while (true)
				{
					if (!enumerator.MoveNext())
					{
						num = 5;
						break;
					}
					if (!enumerator.Current.Value.IsAlive)
					{
						continue;
					}
					num = 4;
					break;
				}
			}
			return num != 4;
		}

		public void ReleaseLuaBase(global::System.IntPtr L, int reference, bool is_delegate)
		{
			if (is_delegate)
			{
				global::XLua.LuaDLL.Lua.xlua_rawgeti(L, LuaIndexes.LUA_REGISTRYINDEX, reference);
				if (global::XLua.LuaDLL.Lua.lua_isnil(L, -1))
				{
					global::XLua.LuaDLL.Lua.lua_pop(L, 1);
				}
				else
				{
					global::XLua.LuaDLL.Lua.lua_pushvalue(L, -1);
					int num = global::XLua.LuaDLL.Lua.lua_rawget(L, LuaIndexes.LUA_REGISTRYINDEX);
					if (global::XLua.LuaDLL.Lua.lua_type(L, -1) == LuaTypes.LUA_TNUMBER)
					{
						if (global::XLua.LuaDLL.Lua.xlua_tointeger(L, -1) != reference)
						{
							global::XLua.LuaDLL.Lua.lua_pop(L, 2);
						}
						else
						{
							global::XLua.LuaDLL.Lua.lua_pop(L, 1);
							global::XLua.LuaDLL.Lua.lua_pushnil(L);
							global::XLua.LuaDLL.Lua.lua_rawset(L, LuaIndexes.LUA_REGISTRYINDEX);
						}
					}
					else
					{
						global::XLua.LuaDLL.Lua.lua_pop(L, 2);
					}
				}
				global::XLua.LuaDLL.Lua.lua_unref(L, reference);
				delegate_bridges.Remove(reference);
			}
			else
			{
				global::XLua.LuaDLL.Lua.lua_unref(L, reference);
			}
		}

		public object CreateInterfaceBridge(global::System.IntPtr L, global::System.Type interfaceType, int idx)
		{
			if (interfaceBridgeCreators.TryGetValue(interfaceType, out var value))
			{
				global::XLua.LuaDLL.Lua.lua_pushvalue(L, idx);
				int arg = global::XLua.LuaDLL.Lua.luaL_ref(L);
				LuaEnv arg2 = luaEnv;
				return value(arg, arg2);
			}
			throw new global::System.InvalidCastException("This type must add to CSharpCallLua: " + interfaceType);
		}

		public void CreateArrayMetatable(global::System.IntPtr L)
		{
			Utils.BeginObjectRegister(null, L, this, 0, 0, 1, 0, common_array_meta);
			Utils.RegisterFunc(L, -2, "Length", StaticLuaCallbacks.ArrayLength);
			Utils.EndObjectRegister(null, L, this, null, null, typeof(global::System.Array), StaticLuaCallbacks.ArrayIndexer, StaticLuaCallbacks.ArrayNewIndexer);
		}

		public void CreateDelegateMetatable(global::System.IntPtr L)
		{
			Utils.BeginObjectRegister(null, L, this, 0, 0, 0, 0, common_delegate_meta);
			Utils.RegisterFunc(L, -4, "__call", StaticLuaCallbacks.DelegateCall);
			Utils.RegisterFunc(L, -4, "__add", StaticLuaCallbacks.DelegateCombine);
			Utils.RegisterFunc(L, -4, "__sub", StaticLuaCallbacks.DelegateRemove);
			Utils.EndObjectRegister(null, L, this, null, null, typeof(global::System.MulticastDelegate), null, null);
		}

		internal void CreateEnumerablePairs(global::System.IntPtr L)
		{
			LuaFunction luaFunction = luaEnv.DoString("\n                return function(obj)\n                    local isKeyValuePair\n                    local function lua_iter(cs_iter, k)\n                        if cs_iter:MoveNext() then\n                            local current = cs_iter.Current\n                            if isKeyValuePair == nil then\n                                if type(current) == 'userdata' then\n                                    local t = current:GetType()\n                                    isKeyValuePair = t.Name == 'KeyValuePair`2' and t.Namespace == 'System.Collections.Generic'\n                                 else\n                                    isKeyValuePair = false\n                                 end\n                                 --print(current, isKeyValuePair)\n                            end\n                            if isKeyValuePair then\n                                return current.Key, current.Value\n                            else\n                                return k + 1, current\n                            end\n                        end\n                    end\n                    return lua_iter, obj:GetEnumerator(), -1\n                end\n            ")[0] as LuaFunction;
			luaFunction.push(L);
			enumerable_pairs_func = global::XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
			luaFunction.Dispose();
		}

		public void OpenLib(global::System.IntPtr L)
		{
			if (global::XLua.LuaDLL.Lua.xlua_getglobal(L, "xlua") == 0)
			{
				global::XLua.LuaDLL.Lua.xlua_pushasciistring(L, "import_type");
				global::XLua.LuaDLL.Lua.lua_pushstdcallcfunction(L, importTypeFunction);
				global::XLua.LuaDLL.Lua.lua_rawset(L, -3);
				global::XLua.LuaDLL.Lua.xlua_pushasciistring(L, "import_generic_type");
				global::XLua.LuaDLL.Lua.lua_pushstdcallcfunction(L, StaticLuaCallbacks.ImportGenericType);
				global::XLua.LuaDLL.Lua.lua_rawset(L, -3);
				global::XLua.LuaDLL.Lua.xlua_pushasciistring(L, "cast");
				global::XLua.LuaDLL.Lua.lua_pushstdcallcfunction(L, castFunction);
				global::XLua.LuaDLL.Lua.lua_rawset(L, -3);
				global::XLua.LuaDLL.Lua.xlua_pushasciistring(L, "load_assembly");
				global::XLua.LuaDLL.Lua.lua_pushstdcallcfunction(L, loadAssemblyFunction);
				global::XLua.LuaDLL.Lua.lua_rawset(L, -3);
				global::XLua.LuaDLL.Lua.xlua_pushasciistring(L, "access");
				global::XLua.LuaDLL.Lua.lua_pushstdcallcfunction(L, StaticLuaCallbacks.XLuaAccess);
				global::XLua.LuaDLL.Lua.lua_rawset(L, -3);
				global::XLua.LuaDLL.Lua.xlua_pushasciistring(L, "private_accessible");
				global::XLua.LuaDLL.Lua.lua_pushstdcallcfunction(L, StaticLuaCallbacks.XLuaPrivateAccessible);
				global::XLua.LuaDLL.Lua.lua_rawset(L, -3);
				global::XLua.LuaDLL.Lua.xlua_pushasciistring(L, "metatable_operation");
				global::XLua.LuaDLL.Lua.lua_pushstdcallcfunction(L, StaticLuaCallbacks.XLuaMetatableOperation);
				global::XLua.LuaDLL.Lua.lua_rawset(L, -3);
				global::XLua.LuaDLL.Lua.xlua_pushasciistring(L, "tofunction");
				global::XLua.LuaDLL.Lua.lua_pushstdcallcfunction(L, StaticLuaCallbacks.ToFunction);
				global::XLua.LuaDLL.Lua.lua_rawset(L, -3);
				global::XLua.LuaDLL.Lua.xlua_pushasciistring(L, "get_generic_method");
				global::XLua.LuaDLL.Lua.lua_pushstdcallcfunction(L, StaticLuaCallbacks.GetGenericMethod);
				global::XLua.LuaDLL.Lua.lua_rawset(L, -3);
				global::XLua.LuaDLL.Lua.xlua_pushasciistring(L, "release");
				global::XLua.LuaDLL.Lua.lua_pushstdcallcfunction(L, StaticLuaCallbacks.ReleaseCsObject);
				global::XLua.LuaDLL.Lua.lua_rawset(L, -3);
				global::XLua.LuaDLL.Lua.lua_pop(L, 1);
				global::XLua.LuaDLL.Lua.lua_createtable(L, 1, 4);
				common_array_meta = global::XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
				global::XLua.LuaDLL.Lua.lua_createtable(L, 1, 4);
				common_delegate_meta = global::XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
				return;
			}
			throw new global::System.Exception("call xlua_getglobal fail!" + global::XLua.LuaDLL.Lua.lua_tostring(L, -1));
		}

		internal void createFunctionMetatable(global::System.IntPtr L)
		{
			global::XLua.LuaDLL.Lua.lua_newtable(L);
			global::XLua.LuaDLL.Lua.xlua_pushasciistring(L, "__gc");
			global::XLua.LuaDLL.Lua.lua_pushstdcallcfunction(L, metaFunctions.GcMeta);
			global::XLua.LuaDLL.Lua.lua_rawset(L, -3);
			global::XLua.LuaDLL.Lua.lua_pushlightuserdata(L, global::XLua.LuaDLL.Lua.xlua_tag());
			global::XLua.LuaDLL.Lua.lua_pushnumber(L, 1.0);
			global::XLua.LuaDLL.Lua.lua_rawset(L, -3);
			global::XLua.LuaDLL.Lua.lua_pushvalue(L, -1);
			int num = global::XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
			global::XLua.LuaDLL.Lua.lua_pushnumber(L, num);
			global::XLua.LuaDLL.Lua.xlua_rawseti(L, -2, 1L);
			global::XLua.LuaDLL.Lua.lua_pop(L, 1);
			typeIdMap.Add(typeof(global::XLua.LuaDLL.lua_CSFunction), num);
		}

		internal global::System.Type FindType(string className, bool isQualifiedName = false)
		{
			global::System.Type type;
			foreach (global::System.Reflection.Assembly assembly in assemblies)
			{
				type = assembly.GetType(className);
				if (!(type != null))
				{
					continue;
				}
				return type;
			}
			int num = className.IndexOf('[');
			if (num < 1)
			{
				type = null;
			}
			else if (isQualifiedName)
			{
				type = null;
			}
			else
			{
				string text = className.Substring(0, num + 1);
				int length = text.Length;
				string[] array = className.Substring(num + 1, className.Length + ~length).Split(',');
				if (array.Length >= 1)
				{
					long num2 = 0L;
					int num3 = 0;
					while (true)
					{
						global::System.Type type2 = FindType(array[(nint)num2].Trim());
						if (!(type2 == null))
						{
							if (num3 != 0)
							{
								text += ", ";
							}
							text = text + "[" + type2.AssemblyQualifiedName + "]";
							if (num3 + 1 < array.Length)
							{
								num2 = (uint)(num3 + 1);
								num3++;
								continue;
							}
							type = FindType(text + "]", isQualifiedName: true);
							break;
						}
						type = null;
						break;
					}
				}
				else
				{
					type = FindType(text + "]", isQualifiedName: true);
				}
			}
			return type;
		}

		private bool hasMethod(global::System.Type type, string methodName)
		{
			global::System.Reflection.MethodInfo[] methods = type.GetMethods(global::System.Reflection.BindingFlags.Instance | global::System.Reflection.BindingFlags.Static | global::System.Reflection.BindingFlags.Public);
			int num = methods.Length;
			if (num < 1)
			{
				return num > 0;
			}
			bool result = num > 0;
			int num2 = 0;
			long num3 = 0L;
			int num4;
			while (true)
			{
				if (methods[(nint)num3].Name == methodName)
				{
					return result;
				}
				num4 = methods.Length;
				if (num2 + 1 >= num4)
				{
					break;
				}
				ulong num5 = (uint)(num2 + 1);
				int num6 = num2 + 1;
				result = num2 + 1 < num4;
				num2 = num6;
				num3 = (long)num5;
			}
			return num2 + 1 < num4;
		}

		internal void collectObject(int obj_index_to_collect)
		{
			if (!objects.TryGetValue(obj_index_to_collect, out var obj))
			{
				return;
			}
			object obj2 = objects.Remove(obj_index_to_collect);
			if (obj == null)
			{
				return;
			}
			int value2;
			if (obj.GetType().IsEnum())
			{
				if (enumMap.TryGetValue(obj, out var value) && value == obj_index_to_collect)
				{
					bool flag = enumMap.Remove(obj);
				}
			}
			else if (reverseMap.TryGetValue(obj, out value2) && value2 == obj_index_to_collect)
			{
				bool flag = reverseMap.Remove(obj);
			}
		}

		private int addObject(object obj, bool is_valuetype, bool is_enum)
		{
			int num = objects.Add(obj);
			if (is_enum)
			{
				enumMap[obj] = num;
			}
			else if (!is_valuetype)
			{
				reverseMap[obj] = num;
			}
			return num;
		}

		internal object GetObject(global::System.IntPtr L, int index)
		{
			return objectCasters.GetCaster(typeof(object))(L, index, null);
		}

		public global::System.Type GetTypeOf(global::System.IntPtr L, int idx)
		{
			int num = global::XLua.LuaDLL.Lua.xlua_gettypeid(L, idx);
			if (num != -1)
			{
				bool flag = typeMap.TryGetValue(num, out var value);
				return value;
			}
			return null;
		}

		public bool Assignable<T>(global::System.IntPtr L, int index)
		{
			return Assignable(L, index, typeof(T));
		}

		public bool Assignable(global::System.IntPtr L, int index, global::System.Type type)
		{
			if (global::XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
			{
				int num = global::XLua.LuaDLL.Lua.xlua_tocsobj_safe(L, index);
				if (num != -1 && objects.TryGetValue(num, out var obj))
				{
					object obj2;
					if (obj is RawObject rawObject)
					{
						obj2 = rawObject.Target;
						if (obj2 == null)
						{
							return !type.IsValueType();
						}
					}
					else
					{
						if (obj == null)
						{
							return !type.IsValueType();
						}
						obj2 = obj;
					}
					return type.IsAssignableFrom(obj2.GetType());
				}
				int num2 = global::XLua.LuaDLL.Lua.xlua_gettypeid(L, index);
				if (num2 == -1)
				{
					return objectCheckers.GetChecker(type)(L, index);
				}
				if (!typeMap.TryGetValue(num2, out var value))
				{
					return objectCheckers.GetChecker(type)(L, index);
				}
				return type.IsAssignableFrom(value);
			}
			return objectCheckers.GetChecker(type)(L, index);
		}

		public object GetObject(global::System.IntPtr L, int index, global::System.Type type)
		{
			int num = global::XLua.LuaDLL.Lua.xlua_tocsobj_safe(L, index);
			object obj;
			if (num != -1)
			{
				obj = objects.Get(num);
				if (obj is RawObject rawObject)
				{
					obj = rawObject.Target;
				}
			}
			else if (global::XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
			{
				int num2 = global::XLua.LuaDLL.Lua.xlua_gettypeid(L, index);
				if (num2 == -1)
				{
					obj = objectCasters.GetCaster(type)(L, index, null);
				}
				else if (num2 != decimal_type_id)
				{
					obj = (typeMap.TryGetValue(num2, out var value) ? (type.IsAssignableFrom(value) ? (custom_get_funcs.TryGetValue(type, out var value2) ? value2(L, index) : objectCasters.GetCaster(type)(L, index, null)) : objectCasters.GetCaster(type)(L, index, null)) : objectCasters.GetCaster(type)(L, index, null));
				}
				else
				{
					Get(L, index, out decimal val);
					obj = val;
				}
			}
			else
			{
				obj = objectCasters.GetCaster(type)(L, index, null);
			}
			return obj;
		}

		public void Get<T>(global::System.IntPtr L, int index, out T v)
		{
			if (tryGetGetFuncByType<global::System.Func<global::System.IntPtr, int, T>>(typeof(T), out var func))
			{
				v = func(L, index);
				return;
			}
			object obj = GetObject(L, index, typeof(T));
			T val;
			if (obj != null)
			{
				val = (T)((obj is T) ? obj : null);
				if (val == null)
				{
					throw new global::System.InvalidCastException();
				}
			}
			else
			{
				val = default;
			}
			v = val;
			if (obj == null || (T)((obj is T) ? obj : null) != null)
			{
				return;
			}
			throw new global::System.InvalidCastException();
		}

		public void PushByType<T>(global::System.IntPtr L, T v)
		{
			if (tryGetPushFuncByType<global::System.Action<global::System.IntPtr, T>>(typeof(T), out var func))
			{
				func(L, v);
			}
			else
			{
				PushAny(L, v);
			}
		}

		public T[] GetParams<T>(global::System.IntPtr L, int index)
		{
			T[] array = new T[global::System.Math.Max(global::XLua.LuaDLL.Lua.lua_gettop(L) - index + 1, 0)];
			int num = array.Length;
			if (num >= 1)
			{
				long num2 = 0L;
				uint num3 = (uint)num;
				int num4 = 0;
				while (true)
				{
					if ((uint)num2 >= num3)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					Get(L, index + num4, out array[(nint)num2]);
					int num5 = array.Length;
					if (num2 + 1L >= num5)
					{
						break;
					}
					num2++;
					num3 = (uint)num5;
					num4++;
				}
				return array;
			}
			return array;
		}

		public global::System.Array GetParams(global::System.IntPtr L, int index, global::System.Type type)
		{
			global::System.Array array = global::System.Array.CreateInstance(type, global::System.Math.Max(global::XLua.LuaDLL.Lua.lua_gettop(L) - index + 1, 0));
			if (array.Length >= 1)
			{
				int num = 0;
				while (true)
				{
					array.SetValue(GetObject(L, index + num, type), num);
					if (num + 1 >= array.Length)
					{
						break;
					}
					num++;
				}
				return array;
			}
			return array;
		}

		public T GetDelegate<T>(global::System.IntPtr L, int index) where T : class
		{
			object obj;
			T val;
			if (global::XLua.LuaDLL.Lua.lua_isfunction(L, index))
			{
				obj = CreateDelegateBridge(L, typeof(T), index) as T;
			}
			else
			{
				if (global::XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
				{
					val = null;
					return val;
				}
				obj = SafeGetCSObj(L, index);
			}
			if (obj != null)
			{
				val = obj as T;
				if (val == null)
				{
					throw new global::System.InvalidCastException();
				}
			}
			else
			{
				val = null;
			}
			return val;
		}

		public int GetTypeId(global::System.IntPtr L, global::System.Type type)
		{
			bool is_first;
			return getTypeId(L, type, out is_first, LOGLEVEL.NO);
		}

		public void PrivateAccessible(global::System.IntPtr L, global::System.Type type)
		{
			if (!privateAccessibleFlags.Contains(type))
			{
				bool flag = privateAccessibleFlags.Add(type);
				if (typeIdMap.ContainsKey(type))
				{
					Utils.MakePrivateAccessible(L, type);
				}
			}
		}

		internal int getTypeId(global::System.IntPtr L, global::System.Type type, out bool is_first, LOGLEVEL log_level = LOGLEVEL.WARN)
		{
			is_first = false;
			if (typeIdMap.TryGetValue(type, out var value))
			{
				return value;
			}
			string message;
			global::System.Type value2;
			int num;
			if (type.IsArray)
			{
				num = common_array_meta;
				if (num != -1)
				{
					return num;
				}
				message = "Fatal Exception! Array Metatable not inited!";
			}
			else
			{
				if (!typeof(global::System.MulticastDelegate).IsAssignableFrom(type))
				{
					is_first = true;
					bool flag = aliasCfg.TryGetValue(type, out value2);
					if (value2 == null)
					{
						global::XLua.LuaDLL.Lua.luaL_getmetatable(L, type.FullName);
						if (global::XLua.LuaDLL.Lua.lua_isnil(L, -1))
						{
							goto IL_022c;
						}
					}
					else
					{
						global::XLua.LuaDLL.Lua.luaL_getmetatable(L, value2.FullName);
						if (global::XLua.LuaDLL.Lua.lua_isnil(L, -1))
						{
							goto IL_022c;
						}
					}
					goto IL_02d4;
				}
				if (common_delegate_meta != -1)
				{
					bool flag2 = TryDelayWrapLoader(L, type);
					num = common_delegate_meta;
					return num;
				}
				message = "Fatal Exception! Delegate Metatable not inited!";
			}
			throw new global::System.Exception(message);
			IL_022c:
			global::XLua.LuaDLL.Lua.lua_pop(L, 1);
			bool flag3 = TryDelayWrapLoader(L, (!(value2 == null)) ? value2 : type);
			if (value2 == null)
			{
				global::XLua.LuaDLL.Lua.luaL_getmetatable(L, type.FullName);
			}
			else
			{
				global::XLua.LuaDLL.Lua.luaL_getmetatable(L, value2.FullName);
			}
			IL_02d4:
			if (typeIdMap.TryGetValue(type, out var value3))
			{
				global::XLua.LuaDLL.Lua.lua_pop(L, 1);
				num = value3;
			}
			else
			{
				if (type.IsEnum())
				{
					global::XLua.LuaDLL.Lua.xlua_pushasciistring(L, "__band");
					global::XLua.LuaDLL.Lua.lua_pushstdcallcfunction(L, metaFunctions.EnumAndMeta);
					global::XLua.LuaDLL.Lua.lua_rawset(L, -3);
					global::XLua.LuaDLL.Lua.xlua_pushasciistring(L, "__bor");
					global::XLua.LuaDLL.Lua.lua_pushstdcallcfunction(L, metaFunctions.EnumOrMeta);
					global::XLua.LuaDLL.Lua.lua_rawset(L, -3);
				}
				if (typeof(global::System.Collections.IEnumerable).IsAssignableFrom(type))
				{
					global::XLua.LuaDLL.Lua.xlua_pushasciistring(L, "__pairs");
					global::XLua.LuaDLL.Lua.lua_getref(L, enumerable_pairs_func);
					global::XLua.LuaDLL.Lua.lua_rawset(L, -3);
				}
				global::XLua.LuaDLL.Lua.lua_pushvalue(L, -1);
				num = global::XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
				global::XLua.LuaDLL.Lua.lua_pushnumber(L, num);
				global::XLua.LuaDLL.Lua.xlua_rawseti(L, -2, 1L);
				global::XLua.LuaDLL.Lua.lua_pop(L, 1);
				if (type.IsValueType())
				{
					typeMap.Add(num, type);
				}
				typeIdMap.Add(type, num);
			}
			return num;
		}

		private void pushPrimitive(global::System.IntPtr L, object o)
		{
			int value;
			if (!(o is sbyte) && !(o is byte) && !(o is short) && !(o is ushort) && !(o is int))
			{
				if (o is uint)
				{
					global::XLua.LuaDLL.Lua.xlua_pushuint(L, (uint)o);
					return;
				}
				if (o is float || o is double)
				{
					global::XLua.LuaDLL.Lua.lua_pushnumber(L, global::System.Convert.ToDouble(o));
					return;
				}
				if (o is global::System.IntPtr)
				{
					global::XLua.LuaDLL.Lua.lua_pushlightuserdata(L, (global::System.IntPtr)o);
					return;
				}
				if (!(o is char))
				{
					if (!(o is long))
					{
						if (!(o is ulong))
						{
							if (!(o is bool))
							{
								throw new global::System.Exception("No support type " + o.GetType());
							}
							global::XLua.LuaDLL.Lua.lua_pushboolean(L, (bool)o);
						}
						else
						{
							global::XLua.LuaDLL.Lua.lua_pushuint64(L, global::System.Convert.ToUInt64(o));
						}
					}
					else
					{
						global::XLua.LuaDLL.Lua.lua_pushint64(L, global::System.Convert.ToInt64(o));
					}
					return;
				}
				value = (char)o;
			}
			else
			{
				value = global::System.Convert.ToInt32(o);
			}
			global::XLua.LuaDLL.Lua.xlua_pushinteger(L, value);
		}

		public void PushAny(global::System.IntPtr L, object o)
		{
			if (o != null)
			{
				global::System.Type type = o.GetType();
				if (type.IsPrimitive())
				{
					pushPrimitive(L, o);
				}
				else if (!(o is string))
				{
					if (type == typeof(byte[]))
					{
						global::XLua.LuaDLL.Lua.lua_pushstring(L, o as byte[]);
					}
					else if (!(o is decimal))
					{
						if (o is LuaBase)
						{
							(o as LuaBase).push(L);
						}
						else if (!(o is global::XLua.LuaDLL.lua_CSFunction))
						{
							if (o is global::System.ValueType)
							{
								global::System.ValueType valueType = o as global::System.ValueType;
								if (!custom_push_funcs.TryGetValue(valueType.GetType(), out var value))
								{
									Push(L, o);
								}
								else
								{
									value(L, valueType);
								}
							}
							else
							{
								Push(L, o);
							}
						}
						else
						{
							Push(L, o as global::XLua.LuaDLL.lua_CSFunction);
						}
					}
					else
					{
						PushDecimal(L, (decimal)o);
					}
				}
				else
				{
					global::XLua.LuaDLL.Lua.lua_pushstring(L, o as string);
				}
			}
			else
			{
				global::XLua.LuaDLL.Lua.lua_pushnil(L);
			}
		}

		public int TranslateToEnumToTop(global::System.IntPtr L, global::System.Type type, int idx)
		{
			object o;
			switch (global::XLua.LuaDLL.Lua.lua_type(L, idx))
			{
			case LuaTypes.LUA_TNUMBER:
			{
				double num = global::XLua.LuaDLL.Lua.lua_tonumber(L, idx);
				int value;
				if (num == double.PositiveInfinity)
				{
					value = int.MinValue;
				}
				else
				{
					double num2 = num;
					value = ((num2 == num2) ? ((!(num2 < 2147483648.0)) ? int.MaxValue : ((num2 > -2147483648.0) ? ((int)num2) : int.MinValue)) : 0);
				}
				o = global::System.Enum.ToObject(type, value);
				break;
			}
			default:
				return global::XLua.LuaDLL.Lua.luaL_error(L, "#1 argument must be a integer or a string");
			case LuaTypes.LUA_TSTRING:
				o = global::System.Enum.Parse(type, global::XLua.LuaDLL.Lua.lua_tostring(L, idx));
				break;
			}
			PushAny(L, o);
			return 1;
		}

		public void Push(global::System.IntPtr L, global::XLua.LuaDLL.lua_CSFunction o)
		{
			global::XLua.LuaDLL.lua_CSFunction function;
			int n;
			if (Utils.IsStaticPInvokeCSFunction(o))
			{
				function = o;
				n = 0;
			}
			else
			{
				Push(L, (object)o);
				function = metaFunctions.StaticCSFunctionWraper;
				n = 1;
			}
			global::XLua.LuaDLL.Lua.lua_pushstdcallcfunction(L, function, n);
		}

		public void Push(global::System.IntPtr L, LuaBase o)
		{
			if (o != null)
			{
				o.push(L);
			}
			else
			{
				global::XLua.LuaDLL.Lua.lua_pushnil(L);
			}
		}

		public void Push(global::System.IntPtr L, object o)
		{
			if (o != null)
			{
				global::System.Type type = o.GetType();
				bool isEnum = type.IsEnum;
				bool isValueType = type.IsValueType;
				if ((!isEnum && isValueType) || !((!isEnum) ? reverseMap : enumMap).TryGetValue(o, out var value) || global::XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, value, cacheRef) != 1)
				{
					int typeId = getTypeId(L, type, out var is_first, LOGLEVEL.NO);
					int value2;
					if ((!isEnum && isValueType) || !is_first)
					{
						global::XLua.LuaDLL.Lua.xlua_pushcsobj(L, addObject(o, isValueType, isEnum), typeId, isEnum || !isValueType, cacheRef);
					}
					else if (!((!isEnum) ? reverseMap : enumMap).TryGetValue(o, out value2))
					{
						global::XLua.LuaDLL.Lua.xlua_pushcsobj(L, addObject(o, isValueType, isEnum), typeId, isEnum || !isValueType, cacheRef);
					}
					else if (global::XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, value2, cacheRef) != 1)
					{
						global::XLua.LuaDLL.Lua.xlua_pushcsobj(L, addObject(o, isValueType, isEnum), typeId, isEnum || !isValueType, cacheRef);
					}
				}
			}
			else
			{
				global::XLua.LuaDLL.Lua.lua_pushnil(L);
			}
		}

		public void PushObject(global::System.IntPtr L, object o, int type_id)
		{
			if (o != null)
			{
				if (reverseMap.TryGetValue(o, out var value))
				{
					if (global::XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, value, cacheRef) != 1)
					{
						global::XLua.LuaDLL.Lua.xlua_pushcsobj(L, addObject(o, is_valuetype: false, is_enum: false), type_id, need_cache: true, cacheRef);
					}
				}
				else
				{
					global::XLua.LuaDLL.Lua.xlua_pushcsobj(L, addObject(o, is_valuetype: false, is_enum: false), type_id, need_cache: true, cacheRef);
				}
			}
			else
			{
				global::XLua.LuaDLL.Lua.lua_pushnil(L);
			}
		}

		public void Update(global::System.IntPtr L, int index, object obj)
		{
			int num = global::XLua.LuaDLL.Lua.xlua_tocsobj_fast(L, index);
			if (num != -1)
			{
				object obj2 = objects.Replace(num, obj);
				return;
			}
			if (custom_update_funcs.TryGetValue(obj.GetType(), out var value))
			{
				value(L, index, obj);
				return;
			}
			throw new global::System.Exception("can not update [" + obj.ToString() + "]");
		}

		internal object getCsObj(global::System.IntPtr L, int index, int udata)
		{
			object obj;
			if (udata != -1)
			{
				return (!objects.TryGetValue(udata, out obj)) ? null : obj;
			}
			if (global::XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
			{
				return null;
			}
			global::System.Type typeOf = GetTypeOf(L, index);
			if (typeOf == typeof(decimal))
			{
				Get(L, index, out decimal val);
				return val;
			}
			if (!(typeOf != null))
			{
				return null;
			}
			if (custom_get_funcs.TryGetValue(typeOf, out var value))
			{
				return value(L, index);
			}
			return null;
		}

		internal object SafeGetCSObj(global::System.IntPtr L, int index)
		{
			return getCsObj(L, index, global::XLua.LuaDLL.Lua.xlua_tocsobj_safe(L, index));
		}

		internal object FastGetCSObj(global::System.IntPtr L, int index)
		{
			return getCsObj(L, index, global::XLua.LuaDLL.Lua.xlua_tocsobj_fast(L, index));
		}

		internal void ReleaseCSObj(global::System.IntPtr L, int index)
		{
			int num = global::XLua.LuaDLL.Lua.xlua_tocsobj_safe(L, index);
			if (num != -1)
			{
				object obj = objects.Replace(num, null);
				if (obj != null && reverseMap.ContainsKey(obj))
				{
					reverseMap.Remove(obj);
				}
			}
		}

		internal global::XLua.LuaDLL.lua_CSFunction GetFixCSFunction(int index)
		{
			return fix_cs_functions[index];
		}

		internal void PushFixCSFunction(global::System.IntPtr L, global::XLua.LuaDLL.lua_CSFunction func)
		{
			if (func != null)
			{
				global::XLua.LuaDLL.Lua.xlua_pushinteger(L, fix_cs_functions.Count);
				fix_cs_functions.Add(func);
				global::XLua.LuaDLL.Lua.lua_pushstdcallcfunction(L, metaFunctions.FixCSFunctionWraper, 1);
			}
			else
			{
				global::XLua.LuaDLL.Lua.lua_pushnil(L);
			}
		}

		internal object[] popValues(global::System.IntPtr L, int oldTop)
		{
			int num = global::XLua.LuaDLL.Lua.lua_gettop(L);
			if (num == oldTop)
			{
				return null;
			}
			global::System.Collections.ArrayList arrayList = new global::System.Collections.ArrayList();
			if (oldTop + 1 <= num)
			{
				int num2 = oldTop + 1;
				while (true)
				{
					int num3 = arrayList.Add(GetObject(L, num2));
					if (num2 + 1 > num)
					{
						break;
					}
					num2++;
				}
				global::XLua.LuaDLL.Lua.lua_settop(L, oldTop);
			}
			else
			{
				global::XLua.LuaDLL.Lua.lua_settop(L, oldTop);
			}
			return arrayList.ToArray();
		}

		internal object[] popValues(global::System.IntPtr L, int oldTop, global::System.Type[] popTypes)
		{
			int num = global::XLua.LuaDLL.Lua.lua_gettop(L);
			if (num == oldTop)
			{
				return null;
			}
			global::System.Collections.ArrayList arrayList = new global::System.Collections.ArrayList();
			bool flag = popTypes[0] == typeof(void);
			if (oldTop + 1 > num)
			{
				global::XLua.LuaDLL.Lua.lua_settop(L, oldTop);
			}
			else
			{
				int num2 = 0;
				while (true)
				{
					int num3 = arrayList.Add(GetObject(L, oldTop + num2 + 1, popTypes[(flag ? 1 : 0) + num2]));
					if (oldTop + (num2 + 1) + 1 > num)
					{
						break;
					}
					num2++;
				}
				global::XLua.LuaDLL.Lua.lua_settop(L, oldTop);
			}
			return arrayList.ToArray();
		}

		private void registerCustomOp(global::System.Type type, PushCSObject push, GetCSObject get, UpdateCSObject update)
		{
			if (push != null)
			{
				custom_push_funcs.Add(type, push);
			}
			if (get != null)
			{
				custom_get_funcs.Add(type, get);
			}
			if (update != null)
			{
				custom_update_funcs.Add(type, update);
			}
		}

		public bool HasCustomOp(global::System.Type type)
		{
			return custom_push_funcs.ContainsKey(type);
		}

		private bool tryGetPushFuncByType<T>(global::System.Type type, out T func) where T : class
		{
			global::System.Collections.Generic.Dictionary<global::System.Type, global::System.Delegate> dictionary = push_func_with_type;
			if (dictionary == null)
			{
				global::System.Collections.Generic.Dictionary<global::System.Type, global::System.Delegate> dictionary2 = new global::System.Collections.Generic.Dictionary<global::System.Type, global::System.Delegate>();
				dictionary2.Add(typeof(int), new global::System.Action<global::System.IntPtr, int>(global::XLua.LuaDLL.Lua.xlua_pushinteger));
				dictionary2.Add(typeof(double), new global::System.Action<global::System.IntPtr, double>(global::XLua.LuaDLL.Lua.lua_pushnumber));
				dictionary2.Add(typeof(string), new global::System.Action<global::System.IntPtr, string>(global::XLua.LuaDLL.Lua.lua_pushstring));
				dictionary2.Add(typeof(byte[]), new global::System.Action<global::System.IntPtr, byte[]>(global::XLua.LuaDLL.Lua.lua_pushstring));
				dictionary2.Add(typeof(bool), new global::System.Action<global::System.IntPtr, bool>(global::XLua.LuaDLL.Lua.lua_pushboolean));
				dictionary2.Add(typeof(long), new global::System.Action<global::System.IntPtr, long>(global::XLua.LuaDLL.Lua.lua_pushint64));
				dictionary2.Add(typeof(ulong), new global::System.Action<global::System.IntPtr, ulong>(global::XLua.LuaDLL.Lua.lua_pushuint64));
				dictionary2.Add(typeof(global::System.IntPtr), new global::System.Action<global::System.IntPtr, global::System.IntPtr>(global::XLua.LuaDLL.Lua.lua_pushlightuserdata));
				dictionary2.Add(typeof(decimal), new global::System.Action<global::System.IntPtr, decimal>(PushDecimal));
				dictionary2.Add(typeof(byte), (global::System.Action<global::System.IntPtr, byte>)((global::System.IntPtr L, byte v) =>
				{
					global::XLua.LuaDLL.Lua.xlua_pushinteger(L, v);
				}));
				dictionary2.Add(typeof(sbyte), (global::System.Action<global::System.IntPtr, sbyte>)((global::System.IntPtr L, sbyte v) =>
				{
					global::XLua.LuaDLL.Lua.xlua_pushinteger(L, v);
				}));
				dictionary2.Add(typeof(char), (global::System.Action<global::System.IntPtr, char>)((global::System.IntPtr L, char v) =>
				{
					global::XLua.LuaDLL.Lua.xlua_pushinteger(L, v);
				}));
				dictionary2.Add(typeof(short), (global::System.Action<global::System.IntPtr, short>)((global::System.IntPtr L, short v) =>
				{
					global::XLua.LuaDLL.Lua.xlua_pushinteger(L, v);
				}));
				dictionary2.Add(typeof(ushort), (global::System.Action<global::System.IntPtr, ushort>)((global::System.IntPtr L, ushort v) =>
				{
					global::XLua.LuaDLL.Lua.xlua_pushinteger(L, v);
				}));
				dictionary2.Add(typeof(uint), new global::System.Action<global::System.IntPtr, uint>(global::XLua.LuaDLL.Lua.xlua_pushuint));
				dictionary2.Add(typeof(float), (global::System.Action<global::System.IntPtr, float>)((global::System.IntPtr L, float v) =>
				{
					global::XLua.LuaDLL.Lua.lua_pushnumber(L, v);
				}));
				push_func_with_type = dictionary2;
				dictionary = push_func_with_type;
			}
			bool flag = dictionary.TryGetValue(type, out var value);
			if (flag)
			{
				T val2;
				if (value is T val)
				{
					val2 = val;
					if (val2 == null)
					{
						throw new global::System.InvalidCastException();
					}
				}
				else
				{
					val2 = null;
				}
				func = val2;
				if (value is T val3 && val3 == null)
				{
					throw new global::System.InvalidCastException();
				}
			}
			else
			{
				func = null;
			}
			return flag;
		}

		private bool tryGetGetFuncByType<T>(global::System.Type type, out T func) where T : class
		{
			func = default;
			global::System.Collections.Generic.Dictionary<global::System.Type, global::System.Delegate> dictionary = get_func_with_type;
			if (dictionary == null)
			{
				global::System.Collections.Generic.Dictionary<global::System.Type, global::System.Delegate> dictionary2 = new global::System.Collections.Generic.Dictionary<global::System.Type, global::System.Delegate>();
				dictionary2.Add(typeof(int), new global::System.Func<global::System.IntPtr, int, int>(global::XLua.LuaDLL.Lua.xlua_tointeger));
				dictionary2.Add(typeof(double), new global::System.Func<global::System.IntPtr, int, double>(global::XLua.LuaDLL.Lua.lua_tonumber));
				dictionary2.Add(typeof(string), new global::System.Func<global::System.IntPtr, int, string>(global::XLua.LuaDLL.Lua.lua_tostring));
				dictionary2.Add(typeof(byte[]), new global::System.Func<global::System.IntPtr, int, byte[]>(global::XLua.LuaDLL.Lua.lua_tobytes));
				dictionary2.Add(typeof(bool), new global::System.Func<global::System.IntPtr, int, bool>(global::XLua.LuaDLL.Lua.lua_toboolean));
				dictionary2.Add(typeof(long), new global::System.Func<global::System.IntPtr, int, long>(global::XLua.LuaDLL.Lua.lua_toint64));
				dictionary2.Add(typeof(ulong), new global::System.Func<global::System.IntPtr, int, ulong>(global::XLua.LuaDLL.Lua.lua_touint64));
				dictionary2.Add(typeof(global::System.IntPtr), new global::System.Func<global::System.IntPtr, int, global::System.IntPtr>(global::XLua.LuaDLL.Lua.lua_touserdata));
				dictionary2.Add(typeof(decimal), (global::System.Func<global::System.IntPtr, int, decimal>)((global::System.IntPtr L, int idx) =>
				{
					Get(L, idx, out decimal val4);
					return val4;
				}));
				dictionary2.Add(typeof(byte), (global::System.Func<global::System.IntPtr, int, byte>)((global::System.IntPtr L, int idx) => (byte)(global::XLua.LuaDLL.Lua.xlua_tointeger(L, idx) & 0xFF)));
				dictionary2.Add(typeof(sbyte), (global::System.Func<global::System.IntPtr, int, sbyte>)((global::System.IntPtr L, int idx) => (sbyte)(byte)(global::XLua.LuaDLL.Lua.xlua_tointeger(L, idx) & 0xFF)));
				dictionary2.Add(typeof(char), (global::System.Func<global::System.IntPtr, int, char>)((global::System.IntPtr L, int idx) => (char)(global::XLua.LuaDLL.Lua.xlua_tointeger(L, idx) & 0xFFFF)));
				dictionary2.Add(typeof(short), (global::System.Func<global::System.IntPtr, int, short>)((global::System.IntPtr L, int idx) => (short)(ushort)(global::XLua.LuaDLL.Lua.xlua_tointeger(L, idx) & 0xFFFF)));
				dictionary2.Add(typeof(ushort), (global::System.Func<global::System.IntPtr, int, ushort>)((global::System.IntPtr L, int idx) => (ushort)(global::XLua.LuaDLL.Lua.xlua_tointeger(L, idx) & 0xFFFF)));
				dictionary2.Add(typeof(uint), new global::System.Func<global::System.IntPtr, int, uint>(global::XLua.LuaDLL.Lua.xlua_touint));
				dictionary2.Add(typeof(float), (global::System.Func<global::System.IntPtr, int, float>)((global::System.IntPtr L, int idx) => (float)global::XLua.LuaDLL.Lua.lua_tonumber(L, idx)));
				get_func_with_type = dictionary2;
				dictionary = get_func_with_type;
			}
			bool flag = dictionary.TryGetValue(type, out var value);
			if (flag)
			{
				T val2;
				if (value is T val)
				{
					val2 = val;
					if (val2 == null)
					{
						throw new global::System.InvalidCastException();
					}
				}
				else
				{
					val2 = null;
				}
				func = val2;
				if (value is T val3 && val3 == null)
				{
					throw new global::System.InvalidCastException();
				}
			}
			else
			{
				func = null;
			}
			return flag;
		}

		public void RegisterPushAndGetAndUpdate<T>(global::System.Action<global::System.IntPtr, T> push, GetFunc<T> get, global::System.Action<global::System.IntPtr, int, T> update)
		{
			global::System.Type typeFromHandle = typeof(T);
			if (!tryGetPushFuncByType<global::System.Action<global::System.IntPtr, T>>(typeFromHandle, out var _) && !tryGetGetFuncByType<global::System.Func<global::System.IntPtr, int, T>>(typeFromHandle, out var _))
			{
				push_func_with_type.Add(typeFromHandle, push);
				get_func_with_type.Add(typeFromHandle, (global::System.Func<global::System.IntPtr, int, T>)((global::System.IntPtr L, int idx) =>
				{
					T val = default;
					GetFunc<T> getFunc = get;
					if (getFunc == null)
					{
						throw new global::System.NullReferenceException();
					}
					getFunc(L, idx, out val);
					return val;
				}));
				registerCustomOp(typeFromHandle, (global::System.IntPtr L, object obj) =>
				{
					global::System.Action<global::System.IntPtr, T> action = push;
					T arg = (T)obj;
					if (action == null)
					{
						throw new global::System.NullReferenceException();
					}
					action(L, arg);
				}, (global::System.IntPtr L, int idx) =>
				{
					T val = default;
					GetFunc<T> getFunc = get;
					if (getFunc == null)
					{
						throw new global::System.NullReferenceException();
					}
					getFunc(L, idx, out val);
					return val;
				}, (global::System.IntPtr L, int idx, object obj) =>
				{
					global::System.Action<global::System.IntPtr, int, T> actionLocal2 = update;
					T arg = (T)obj;
					if (actionLocal2 == null)
					{
						throw new global::System.NullReferenceException();
					}
					actionLocal2(L, idx, arg);
				});
				return;
			}
			throw new global::System.InvalidOperationException("push or get of " + typeFromHandle?.ToString() + " has register!");
		}

		public void RegisterCaster<T>(GetFunc<T> get)
		{
			objectCasters.AddCaster(typeof(T), (global::System.IntPtr L, int idx, object o) =>
			{
				T val = default;
				GetFunc<T> getFunc = get;
				if (getFunc == null)
				{
					throw new global::System.NullReferenceException();
				}
				getFunc(L, idx, out val);
				return val;
			});
		}

		public void PushDecimal(global::System.IntPtr L, decimal val)
		{
			int num = decimal_type_id;
			if (num == -1)
			{
				num = (decimal_type_id = getTypeId(L, typeof(decimal), out var _, LOGLEVEL.NO));
			}
			global::System.IntPtr buff = global::XLua.LuaDLL.Lua.xlua_pushstruct(L, 16u, num);
			decimal dec = val;
			if (global::XLua.LuaDLL.Lua.xlua_pack_decimal(buff, 0, ref dec))
			{
				return;
			}
			throw new global::System.Exception("pack fail for decimal ,value=" + (decimal)val);
		}

		public bool IsDecimal(global::System.IntPtr L, int index)
		{
			if (decimal_type_id != -1)
			{
				return global::XLua.LuaDLL.Lua.xlua_gettypeid(L, index) == decimal_type_id;
			}
			return false;
		}

		public decimal GetDecimal(global::System.IntPtr L, int index)
		{
			Get(L, index, out decimal val);
			return val;
		}

		public void Get(global::System.IntPtr L, int index, out decimal val)
		{
			LuaTypes luaTypes = global::XLua.LuaDLL.Lua.lua_type(L, index);
			switch (luaTypes)
			{
			case LuaTypes.LUA_TUSERDATA:
			{
				string message;
				if (global::XLua.LuaDLL.Lua.xlua_gettypeid(L, index) == decimal_type_id)
				{
					if (CopyByValue.UnPack(global::XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out val))
					{
						break;
					}
					message = "unpack decimal fail!";
				}
				else
				{
					message = "invalid userdata for decimal!";
				}
				throw new global::System.Exception(message);
			}
			default:
				throw new global::System.Exception("invalid lua value for decimal, LuaType=" + luaTypes);
			case LuaTypes.LUA_TNUMBER:
				val = ((!global::XLua.LuaDLL.Lua.lua_isint64(L, index)) ? ((decimal)global::XLua.LuaDLL.Lua.lua_tonumber(L, index)) : ((decimal)global::XLua.LuaDLL.Lua.lua_toint64(L, index)));
				break;
			}
		}
	}
}
