using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using XLua.LuaDLL;

namespace XLua.TemplateEngine
{
	public class LuaTemplate
	{
		private static global::XLua.LuaDLL.lua_CSFunction templateCompileFunction = Compile;

		private static global::XLua.LuaDLL.lua_CSFunction templateExecuteFunction = Execute;

		public static string ComposeCode(global::System.Collections.Generic.List<global::XLua.TemplateEngine.Chunk> chunks)
		{
			global::System.Text.StringBuilder stringBuilder = new global::System.Text.StringBuilder();
			global::System.Text.StringBuilder stringBuilder2 = stringBuilder.Append("local __text_gen = {}\r\n");
			foreach (Chunk chunk in chunks)
			{
				switch (chunk.Type)
				{
				case TokenType.Text:
				{
					global::System.Text.StringBuilder stringBuilder5 = stringBuilder.Append("table.insert(__text_gen, \"" + chunk.Text + "\")\r\n");
					break;
				}
				case TokenType.Eval:
				{
					global::System.Text.StringBuilder stringBuilder4 = stringBuilder.Append("table.insert(__text_gen, tostring(" + chunk.Text + "))\r\n");
					break;
				}
				case TokenType.Code:
				{
					global::System.Text.StringBuilder stringBuilder3 = stringBuilder.Append(chunk.Text + "\r\n");
					break;
				}
				}
			}
			global::System.Text.StringBuilder stringBuilder6 = stringBuilder.Append("return table.concat(__text_gen)\r\n");
			return stringBuilder.ToString();
		}

		public static global::XLua.LuaFunction Compile(global::XLua.LuaEnv luaenv, string snippet)
		{
			return luaenv.LoadString(ComposeCode(Parser.Parse(snippet)), "luatemplate");
		}

		public static string Execute(global::XLua.LuaFunction compiledTemplate, global::XLua.LuaTable parameters)
		{
			compiledTemplate.SetEnv(parameters);
			return compiledTemplate.Call()[0].ToString();
		}

		public static string Execute(global::XLua.LuaFunction compiledTemplate)
		{
			return compiledTemplate.Call()[0].ToString();
		}

		[global::XLua.MonoPInvokeCallbackAttribute(typeof(global::XLua.LuaDLL.lua_CSFunction))]
		public static int Compile(global::System.IntPtr L)
		{
			string snippet = global::XLua.LuaDLL.Lua.lua_tostring(L, 1);
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(Parser).TypeHandle);
			string buff;
			try
			{
				buff = ComposeCode(Parser.Parse(snippet));
			}
			catch (global::System.Exception ex)
			{
				int num = global::XLua.LuaDLL.Lua.xlua_csharp_str_error(L, $"template compile error:{ex.Message}\r\n");
				return 0;
			}
			if (global::XLua.LuaDLL.Lua.luaL_loadbuffer(L, buff, "luatemplate") != 0)
			{
				int num2 = global::XLua.LuaDLL.Lua.xlua_csharp_error(L);
				return 0;
			}
			return 1;
		}

		[global::XLua.MonoPInvokeCallbackAttribute(typeof(global::XLua.LuaDLL.lua_CSFunction))]
		public static int Execute(global::System.IntPtr L)
		{
			if (global::XLua.LuaDLL.Lua.lua_type(L, 1) == global::XLua.LuaTypes.LUA_TFUNCTION)
			{
				if (global::XLua.LuaDLL.Lua.lua_type(L, 2) == global::XLua.LuaTypes.LUA_TTABLE)
				{
					int num = global::XLua.LuaDLL.Lua.lua_setfenv(L, 1);
				}
				int num2 = global::XLua.LuaDLL.Lua.lua_pcall(L, 0, 1, 0);
				return 1;
			}
			int num3 = global::XLua.LuaDLL.Lua.xlua_csharp_str_error(L, "invalid compiled template, function needed!\r\n");
			return 0;
		}

		public static void OpenLib(global::System.IntPtr L)
		{
			global::XLua.LuaDLL.Lua.lua_createtable(L, 0, 0);
			global::XLua.LuaDLL.Lua.xlua_pushasciistring(L, "compile");
			global::XLua.LuaDLL.Lua.lua_pushstdcallcfunction(L, templateCompileFunction);
			global::XLua.LuaDLL.Lua.lua_rawset(L, -3);
			global::XLua.LuaDLL.Lua.xlua_pushasciistring(L, "execute");
			global::XLua.LuaDLL.Lua.lua_pushstdcallcfunction(L, templateExecuteFunction);
			global::XLua.LuaDLL.Lua.lua_rawset(L, -3);
			if (global::XLua.LuaDLL.Lua.xlua_setglobal(L, "template") == 0)
			{
				return;
			}
			throw new global::System.Exception("call xlua_setglobal fail!");
		}
	}
}
