using System;
using System.Collections.Generic;
using FUnit.ListUtilExtensions;

namespace FUnit
{
	public class CameraShotSpringManagerUpdater : CameraShotChangeTracker.IListener
	{
		public bool IsEnabled { get; set; } = true;

		public int ResetIterationCount { get; set; } = 5;

		public float ResetDeltaTime { get; set; } = 1f / 60f;

		private SpringManager[] springManagers = global::System.Array.Empty<SpringManager>();

		public void SetSpringManagers(global::System.Collections.Generic.IList<global::FUnit.SpringManager> newManagers)
		{
			springManagers = newManagers.CopyToArray();
		}

		public void ClearSpringManagers()
		{
			springManagers = global::System.Array.Empty<SpringManager>();
		}

		public void OnCameraShotChange(double newTime, double oldTime)
		{
			if (!IsEnabled)
			{
				return;
			}
			SpringManager[] array = springManagers;
			if (array.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				array[(nint)num].ResetToAnimationThisFrame(deltaTime: ResetDeltaTime, iterationCount: ResetIterationCount);
				if (num2 + 1 >= array.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}
	}
}
