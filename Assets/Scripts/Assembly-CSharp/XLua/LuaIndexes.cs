using System.Runtime.CompilerServices;
using System.Threading;

namespace XLua
{
	internal sealed class LuaIndexes
	{
		public static int LUA_REGISTRYINDEX
		{
			get
			{
				int lUA_REGISTRYINDEX = InternalGlobals.LUA_REGISTRYINDEX;
				global::System.Threading.Thread.MemoryBarrier();
				return lUA_REGISTRYINDEX;
			}
			set
			{
				global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(InternalGlobals).TypeHandle);
				global::System.Threading.Thread.MemoryBarrier();
				InternalGlobals.LUA_REGISTRYINDEX = value;
			}
		}
	}
}
