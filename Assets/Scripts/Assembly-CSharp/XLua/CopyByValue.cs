using System;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua
{
	public static class CopyByValue
	{
		public static void UnPack(ObjectTranslator translator, global::System.IntPtr L, int idx, out global::UnityEngine.Vector2 val)
		{
			val = default;
			int num = global::XLua.LuaDLL.Lua.lua_gettop(L);
			if (Utils.LoadField(L, idx, "x"))
			{
				translator.Get(L, num + 1, out val.x);
			}
			global::XLua.LuaDLL.Lua.lua_pop(L, 1);
			if (Utils.LoadField(L, idx, "y"))
			{
				translator.Get(L, num + 1, out val.y);
			}
			global::XLua.LuaDLL.Lua.lua_pop(L, 1);
		}

		public static bool Pack(global::System.IntPtr buff, int offset, global::UnityEngine.Vector2 field)
		{
			return global::XLua.LuaDLL.Lua.xlua_pack_float2(buff, offset, field.x, field.y);
		}

		public static bool UnPack(global::System.IntPtr buff, int offset, out global::UnityEngine.Vector2 field)
		{
			field = default;
			bool flag = global::XLua.LuaDLL.Lua.xlua_unpack_float2(buff, offset, out var f, out var f2);
			if (flag)
			{
				field = new global::UnityEngine.Vector2
				{
					x = f,
					y = f2
				};
			}
			return flag;
		}

		public static void UnPack(ObjectTranslator translator, global::System.IntPtr L, int idx, out global::UnityEngine.Vector3 val)
		{
			val = default;
			int num = global::XLua.LuaDLL.Lua.lua_gettop(L);
			if (Utils.LoadField(L, idx, "x"))
			{
				translator.Get(L, num + 1, out val.x);
			}
			global::XLua.LuaDLL.Lua.lua_pop(L, 1);
			if (Utils.LoadField(L, idx, "y"))
			{
				translator.Get(L, num + 1, out val.y);
			}
			global::XLua.LuaDLL.Lua.lua_pop(L, 1);
			if (Utils.LoadField(L, idx, "z"))
			{
				translator.Get(L, num + 1, out val.z);
			}
			global::XLua.LuaDLL.Lua.lua_pop(L, 1);
		}

		public static bool Pack(global::System.IntPtr buff, int offset, global::UnityEngine.Vector3 field)
		{
			return global::XLua.LuaDLL.Lua.xlua_pack_float3(buff, offset, field.x, field.y, field.z);
		}

		public static bool UnPack(global::System.IntPtr buff, int offset, out global::UnityEngine.Vector3 field)
		{
			field = default;
			bool flag = global::XLua.LuaDLL.Lua.xlua_unpack_float3(buff, offset, out var f, out var f2, out var f3);
			if (flag)
			{
				field = new global::UnityEngine.Vector3
				{
					x = f,
					y = f2,
					z = f3
				};
			}
			return flag;
		}

		public static void UnPack(ObjectTranslator translator, global::System.IntPtr L, int idx, out global::UnityEngine.Vector4 val)
		{
			val = default;
			int num = global::XLua.LuaDLL.Lua.lua_gettop(L);
			if (Utils.LoadField(L, idx, "x"))
			{
				translator.Get(L, num + 1, out val.x);
			}
			global::XLua.LuaDLL.Lua.lua_pop(L, 1);
			if (Utils.LoadField(L, idx, "y"))
			{
				translator.Get(L, num + 1, out val.y);
			}
			global::XLua.LuaDLL.Lua.lua_pop(L, 1);
			if (Utils.LoadField(L, idx, "z"))
			{
				translator.Get(L, num + 1, out val.z);
			}
			global::XLua.LuaDLL.Lua.lua_pop(L, 1);
			if (Utils.LoadField(L, idx, "w"))
			{
				translator.Get(L, num + 1, out val.w);
			}
			global::XLua.LuaDLL.Lua.lua_pop(L, 1);
		}

		public static bool Pack(global::System.IntPtr buff, int offset, global::UnityEngine.Vector4 field)
		{
			return global::XLua.LuaDLL.Lua.xlua_pack_float4(buff, offset, field.x, field.y, field.z, field.w);
		}

		public static bool UnPack(global::System.IntPtr buff, int offset, out global::UnityEngine.Vector4 field)
		{
			field = default;
			bool flag = global::XLua.LuaDLL.Lua.xlua_unpack_float4(buff, offset, out var f, out var f2, out var f3, out var f4);
			if (flag)
			{
				field = new global::UnityEngine.Vector4
				{
					x = f,
					y = f2,
					z = f3,
					w = f4
				};
			}
			return flag;
		}

		public static void UnPack(ObjectTranslator translator, global::System.IntPtr L, int idx, out global::UnityEngine.Color val)
		{
			val = default;
			int num = global::XLua.LuaDLL.Lua.lua_gettop(L);
			if (Utils.LoadField(L, idx, "r"))
			{
				translator.Get(L, num + 1, out val.r);
			}
			global::XLua.LuaDLL.Lua.lua_pop(L, 1);
			if (Utils.LoadField(L, idx, "g"))
			{
				translator.Get(L, num + 1, out val.g);
			}
			global::XLua.LuaDLL.Lua.lua_pop(L, 1);
			if (Utils.LoadField(L, idx, "b"))
			{
				translator.Get(L, num + 1, out val.b);
			}
			global::XLua.LuaDLL.Lua.lua_pop(L, 1);
			if (Utils.LoadField(L, idx, "a"))
			{
				translator.Get(L, num + 1, out val.a);
			}
			global::XLua.LuaDLL.Lua.lua_pop(L, 1);
		}

		public static bool Pack(global::System.IntPtr buff, int offset, global::UnityEngine.Color field)
		{
			return global::XLua.LuaDLL.Lua.xlua_pack_float4(buff, offset, field.r, field.g, field.b, field.a);
		}

		public static bool UnPack(global::System.IntPtr buff, int offset, out global::UnityEngine.Color field)
		{
			field = default;
			bool flag = global::XLua.LuaDLL.Lua.xlua_unpack_float4(buff, offset, out var f, out var f2, out var f3, out var f4);
			if (flag)
			{
				field = new global::UnityEngine.Color
				{
					r = f,
					g = f2,
					b = f3,
					a = f4
				};
			}
			return flag;
		}

		public static void UnPack(ObjectTranslator translator, global::System.IntPtr L, int idx, out global::UnityEngine.Quaternion val)
		{
			val = default;
			int num = global::XLua.LuaDLL.Lua.lua_gettop(L);
			if (Utils.LoadField(L, idx, "x"))
			{
				translator.Get(L, num + 1, out val.x);
			}
			global::XLua.LuaDLL.Lua.lua_pop(L, 1);
			if (Utils.LoadField(L, idx, "y"))
			{
				translator.Get(L, num + 1, out val.y);
			}
			global::XLua.LuaDLL.Lua.lua_pop(L, 1);
			if (Utils.LoadField(L, idx, "z"))
			{
				translator.Get(L, num + 1, out val.z);
			}
			global::XLua.LuaDLL.Lua.lua_pop(L, 1);
			if (Utils.LoadField(L, idx, "w"))
			{
				translator.Get(L, num + 1, out val.w);
			}
			global::XLua.LuaDLL.Lua.lua_pop(L, 1);
		}

		public static bool Pack(global::System.IntPtr buff, int offset, global::UnityEngine.Quaternion field)
		{
			return global::XLua.LuaDLL.Lua.xlua_pack_float4(buff, offset, field.x, field.y, field.z, field.w);
		}

		public static bool UnPack(global::System.IntPtr buff, int offset, out global::UnityEngine.Quaternion field)
		{
			field = default;
			bool flag = global::XLua.LuaDLL.Lua.xlua_unpack_float4(buff, offset, out var f, out var f2, out var f3, out var f4);
			if (flag)
			{
				field = new global::UnityEngine.Quaternion
				{
					x = f,
					y = f2,
					z = f3,
					w = f4
				};
			}
			return flag;
		}

		public static void UnPack(ObjectTranslator translator, global::System.IntPtr L, int idx, out global::UnityEngine.Ray val)
		{
			val = default;
			int num = global::XLua.LuaDLL.Lua.lua_gettop(L);
			if (Utils.LoadField(L, idx, "origin"))
			{
				translator.Get(L, num + 1, out global::UnityEngine.Vector3 val2);
				val.origin = val2;
			}
			global::XLua.LuaDLL.Lua.lua_pop(L, 1);
			if (Utils.LoadField(L, idx, "direction"))
			{
				translator.Get(L, num + 1, out global::UnityEngine.Vector3 val3);
				val.direction = val3;
			}
			global::XLua.LuaDLL.Lua.lua_pop(L, 1);
		}

		public static bool Pack(global::System.IntPtr buff, int offset, global::UnityEngine.Ray field)
		{
			if (global::XLua.LuaDLL.Lua.xlua_pack_float3(buff, offset, field.origin.x, field.origin.y, field.origin.z))
			{
				return global::XLua.LuaDLL.Lua.xlua_pack_float3(buff, offset + 12, field.direction.x, field.direction.y, field.direction.z);
			}
			return false;
		}

		public static bool UnPack(global::System.IntPtr buff, int offset, out global::UnityEngine.Ray field)
		{
			field = default;
			if (!UnPack(buff, offset, out global::UnityEngine.Vector3 field2))
			{
				return false;
			}
			field.origin = field2;
			if (UnPack(buff, offset + 12, out global::UnityEngine.Vector3 field3))
			{
				field.direction = field3;
				return true;
			}
			return false;
		}

		public static void UnPack(ObjectTranslator translator, global::System.IntPtr L, int idx, out global::UnityEngine.Bounds val)
		{
			val = default;
			int num = global::XLua.LuaDLL.Lua.lua_gettop(L);
			if (Utils.LoadField(L, idx, "center"))
			{
				translator.Get(L, num + 1, out global::UnityEngine.Vector3 val2);
				val.center = val2;
			}
			global::XLua.LuaDLL.Lua.lua_pop(L, 1);
			if (Utils.LoadField(L, idx, "extents"))
			{
				translator.Get(L, num + 1, out global::UnityEngine.Vector3 val3);
				val.extents = val3;
			}
			global::XLua.LuaDLL.Lua.lua_pop(L, 1);
		}

		public static bool Pack(global::System.IntPtr buff, int offset, global::UnityEngine.Bounds field)
		{
			if (global::XLua.LuaDLL.Lua.xlua_pack_float3(buff, offset, field.center.x, field.center.y, field.center.z))
			{
				return global::XLua.LuaDLL.Lua.xlua_pack_float3(buff, offset + 12, field.extents.x, field.extents.y, field.extents.z);
			}
			return false;
		}

		public static bool UnPack(global::System.IntPtr buff, int offset, out global::UnityEngine.Bounds field)
		{
			field = default;
			if (!UnPack(buff, offset, out global::UnityEngine.Vector3 field2))
			{
				return false;
			}
			field.center = field2;
			if (UnPack(buff, offset + 12, out global::UnityEngine.Vector3 field3))
			{
				field.extents = field3;
				return true;
			}
			return false;
		}

		public static void UnPack(ObjectTranslator translator, global::System.IntPtr L, int idx, out global::UnityEngine.Ray2D val)
		{
			val = default;
			int num = global::XLua.LuaDLL.Lua.lua_gettop(L);
			if (Utils.LoadField(L, idx, "origin"))
			{
				translator.Get(L, num + 1, out global::UnityEngine.Vector2 val2);
				val.origin = val2;
			}
			global::XLua.LuaDLL.Lua.lua_pop(L, 1);
			if (Utils.LoadField(L, idx, "direction"))
			{
				translator.Get(L, num + 1, out global::UnityEngine.Vector2 val3);
				val.direction = val3;
			}
			global::XLua.LuaDLL.Lua.lua_pop(L, 1);
		}

		public static bool Pack(global::System.IntPtr buff, int offset, global::UnityEngine.Ray2D field)
		{
			if (global::XLua.LuaDLL.Lua.xlua_pack_float2(buff, offset, field.origin.x, field.origin.y))
			{
				return global::XLua.LuaDLL.Lua.xlua_pack_float2(buff, offset + 8, field.direction.x, field.direction.y);
			}
			return false;
		}

		public static bool UnPack(global::System.IntPtr buff, int offset, out global::UnityEngine.Ray2D field)
		{
			field = default;
			if (global::XLua.LuaDLL.Lua.xlua_unpack_float2(buff, offset, out var f, out var f2))
			{
				field.origin = new global::UnityEngine.Vector2
				{
					x = f,
					y = f2
				};
				if (!global::XLua.LuaDLL.Lua.xlua_unpack_float2(buff, offset + 8, out var f3, out var f4))
				{
					return false;
				}
				field.direction = new global::UnityEngine.Vector2
				{
					x = f3,
					y = f4
				};
				return true;
			}
			return false;
		}

		public static bool Pack(global::System.IntPtr buff, int offset, byte field)
		{
			return global::XLua.LuaDLL.Lua.xlua_pack_int8_t(buff, offset, field);
		}

		public static bool UnPack(global::System.IntPtr buff, int offset, out byte field)
		{
			return global::XLua.LuaDLL.Lua.xlua_unpack_int8_t(buff, offset, out field);
		}

		public static bool Pack(global::System.IntPtr buff, int offset, sbyte field)
		{
			return global::XLua.LuaDLL.Lua.xlua_pack_int8_t(buff, offset, (byte)field);
		}

		public static bool UnPack(global::System.IntPtr buff, int offset, out sbyte field)
		{
			bool result = global::XLua.LuaDLL.Lua.xlua_unpack_int8_t(buff, offset, out var field2);
			field = (sbyte)field2;
			return result;
		}

		public static bool Pack(global::System.IntPtr buff, int offset, short field)
		{
			return global::XLua.LuaDLL.Lua.xlua_pack_int16_t(buff, offset, field);
		}

		public static bool UnPack(global::System.IntPtr buff, int offset, out short field)
		{
			return global::XLua.LuaDLL.Lua.xlua_unpack_int16_t(buff, offset, out field);
		}

		public static bool Pack(global::System.IntPtr buff, int offset, ushort field)
		{
			return global::XLua.LuaDLL.Lua.xlua_pack_int16_t(buff, offset, (short)field);
		}

		public static bool UnPack(global::System.IntPtr buff, int offset, out ushort field)
		{
			bool result = global::XLua.LuaDLL.Lua.xlua_unpack_int16_t(buff, offset, out var field2);
			field = (ushort)field2;
			return result;
		}

		public static bool Pack(global::System.IntPtr buff, int offset, int field)
		{
			return global::XLua.LuaDLL.Lua.xlua_pack_int32_t(buff, offset, field);
		}

		public static bool UnPack(global::System.IntPtr buff, int offset, out int field)
		{
			return global::XLua.LuaDLL.Lua.xlua_unpack_int32_t(buff, offset, out field);
		}

		public static bool Pack(global::System.IntPtr buff, int offset, uint field)
		{
			return global::XLua.LuaDLL.Lua.xlua_pack_int32_t(buff, offset, (int)field);
		}

		public static bool UnPack(global::System.IntPtr buff, int offset, out uint field)
		{
			bool result = global::XLua.LuaDLL.Lua.xlua_unpack_int32_t(buff, offset, out var field2);
			field = (uint)field2;
			return result;
		}

		public static bool Pack(global::System.IntPtr buff, int offset, long field)
		{
			return global::XLua.LuaDLL.Lua.xlua_pack_int64_t(buff, offset, field);
		}

		public static bool UnPack(global::System.IntPtr buff, int offset, out long field)
		{
			return global::XLua.LuaDLL.Lua.xlua_unpack_int64_t(buff, offset, out field);
		}

		public static bool Pack(global::System.IntPtr buff, int offset, ulong field)
		{
			return global::XLua.LuaDLL.Lua.xlua_pack_int64_t(buff, offset, (long)field);
		}

		public static bool UnPack(global::System.IntPtr buff, int offset, out ulong field)
		{
			bool result = global::XLua.LuaDLL.Lua.xlua_unpack_int64_t(buff, offset, out var field2);
			field = (ulong)field2;
			return result;
		}

		public static bool Pack(global::System.IntPtr buff, int offset, float field)
		{
			return global::XLua.LuaDLL.Lua.xlua_pack_float(buff, offset, field);
		}

		public static bool UnPack(global::System.IntPtr buff, int offset, out float field)
		{
			return global::XLua.LuaDLL.Lua.xlua_unpack_float(buff, offset, out field);
		}

		public static bool Pack(global::System.IntPtr buff, int offset, double field)
		{
			return global::XLua.LuaDLL.Lua.xlua_pack_double(buff, offset, field);
		}

		public static bool UnPack(global::System.IntPtr buff, int offset, out double field)
		{
			return global::XLua.LuaDLL.Lua.xlua_unpack_double(buff, offset, out field);
		}

		public static bool Pack(global::System.IntPtr buff, int offset, decimal field)
		{
			decimal dec = field;
			return global::XLua.LuaDLL.Lua.xlua_pack_decimal(buff, offset, ref dec);
		}

		public static bool UnPack(global::System.IntPtr buff, int offset, out decimal field)
		{
			bool flag = global::XLua.LuaDLL.Lua.xlua_unpack_decimal(buff, offset, out var scale, out var sign, out var hi, out var lo);
			if (flag)
			{
				decimal num = 0m;
				field = new decimal((int)(lo & 0xFFFFFFFFL), (int)(lo >> 32), hi, (byte)((uint)sign >> (7 & 7)) != (byte)0, scale);
			}
			else
			{
				field = 0m;
			}
			return flag;
		}

		public static bool IsStruct(global::System.Type type)
		{
			if (type.IsValueType())
			{
				if (type.IsEnum())
				{
					return false;
				}
				return !type.IsPrimitive();
			}
			return false;
		}
	}
}
