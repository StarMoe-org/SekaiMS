using System;

namespace Sekai.Mysekai
{
	public class ObjectShaderModuleSettingsData
	{
		public readonly ObjectShaderModule[] ActiveModules;

		public ObjectShaderModuleSettingsData(ObjectShaderModule[] activeModules)
		{
			ActiveModules = activeModules;
			if (ActiveModules == null)
			{
				ActiveModules = global::System.Array.Empty<ObjectShaderModule>();
			}
		}
	}
}
