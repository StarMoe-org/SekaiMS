using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace FUnit
{
	public class CameraShotChangeTracker
	{
		public interface IListener
		{
			void OnCameraShotChange(double newTime, double oldTime);
		}

		internal struct ClipRange
		{
			public double start;

			public double end;

			public ClipRange(double start, double end)
			{
				this.start = start;
				this.end = end;
			}

			public override string ToString()
			{
				return $"{start} - {end}";
			}
		}

		[StructLayout((LayoutKind)3)]
		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private struct _003C_003Ec__DisplayClass6_0
		{
			public double currentTime;

			public CameraShotChangeTracker _003C_003E4__this;
		}

		private readonly global::System.Collections.Generic.List<global::FUnit.CameraShotChangeTracker.IListener> listeners = new global::System.Collections.Generic.List<global::FUnit.CameraShotChangeTracker.IListener>();

		private double lastTime;

		private int clipIndex = -1;

		private ClipRange[] clipRanges = global::System.Array.Empty<ClipRange>();

		public void RegisterCameraShots(global::UnityEngine.Timeline.TimelineAsset timeline)
		{
			RegisterClips(new global::System.Collections.Generic.List<global::UnityEngine.Timeline.TimelineClip>(timeline.GetRootTrackByName("Camera").GetClips()));
		}

		public void RegisterClips(global::System.Collections.Generic.IList<global::UnityEngine.Timeline.TimelineClip> clips)
		{
			int count = clips.Count;
			clipRanges = new ClipRange[count];
			ClipRange[] array = clipRanges;
			if (count >= 1)
			{
				int num = 0;
				long num2 = 0L;
				while (true)
				{
					double start = clips[num].start;
					double end = clips[num].end;
					array[(nint)num2] = new ClipRange
					{
						start = start,
						end = end
					};
					array = clipRanges;
					if (num2 + 1L == (uint)count)
					{
						break;
					}
					num++;
					num2++;
				}
			}
			global::System.Array.Sort(array, (ClipRange a, ClipRange b) => ((double)a.start).CompareTo(b.start));
			clipIndex = -1;
			lastTime = 0.0;
		}

		public void ResetTracking()
		{
			clipIndex = -1;
			lastTime = 0.0;
		}

		public void AddListener(IListener listener)
		{
			if (listeners.Contains(listener))
			{
				global::UnityEngine.Debug.LogWarning($"Listener already exists: <b>{listener}</b>");
			}
			else
			{
				listeners.Add(listener);
			}
		}

		public void RemoveListener(IListener listener)
		{
			listeners.Remove(listener);
		}

		public void PerformTracking(global::UnityEngine.Playables.PlayableDirector director)
		{
			double num = director.time;
			int num2 = clipIndex;
			if ((uint)num2 >> 31 << 31 == 0)
			{
				ClipRange[] array = clipRanges;
				if (array[num2].start <= num && num < array[num2].end)
				{
					goto IL_01f6;
				}
			}
			_003C_003Ec__DisplayClass6_0 obj = new _003C_003Ec__DisplayClass6_0
			{
				currentTime = num,
				_003C_003E4__this = this
			};
			if ((clipIndex = _003CPerformTracking_003Eg__FindNewClipIndex_007C6_0(ref obj)) == -1)
			{
				num = obj.currentTime;
			}
			else
			{
				global::System.Collections.Generic.List<global::FUnit.CameraShotChangeTracker.IListener>.Enumerator enumerator = listeners.GetEnumerator();
				while (true)
				{
					try
					{
						if (enumerator.MoveNext())
						{
							double oldTime = lastTime;
							enumerator.Current.OnCameraShotChange(obj.currentTime, oldTime);
							continue;
						}
					}
					catch (global::System.Exception ex)
					{
						enumerator.Dispose();
						if (ex == null)
						{
							num = obj.currentTime;
							break;
						}
						throw;
					}
					enumerator.Dispose();
					num = obj.currentTime;
					break;
				}
			}
			IL_01f6:
			lastTime = num;
		}

		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private int _003CPerformTracking_003Eg__FindNewClipIndex_007C6_0(ref _003C_003Ec__DisplayClass6_0 P_0)
		{
			double num = P_0.currentTime;
			double num2 = lastTime;
			int num3 = clipIndex;
			int num8;
			if (num > num2)
			{
				int num4 = num3 + 1;
				num4 &= ~((int)((uint)num4 >> 31 << 31) >> 31);
				ClipRange[] array = clipRanges;
				int num5 = array.Length;
				if (num5 > (uint)num4)
				{
					long num6 = (uint)num4;
					long num7 = 0L;
					num8 = num4;
					while (true)
					{
						int num9 = num3 + 1;
						long num10 = (uint)(num9 & ~((int)((uint)num9 >> 31 << 31) >> 31)) + num7;
						if ((uint)num6 >= (uint)num5)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						if (array[(nint)num10].start <= num && num < array[(nint)num10].end)
						{
							break;
						}
						if (num6 + 1L < num5)
						{
							num6++;
							num7++;
							num8++;
							continue;
						}
						num8 = -1;
						break;
					}
				}
				else
				{
					num8 = -1;
				}
			}
			else
			{
				if ((uint)num3 >> 31 << 31 != 0)
				{
					num3 = clipRanges.Length;
				}
				if (num3 + -1 < 0)
				{
					num8 = -1;
				}
				else
				{
					ClipRange[] array2 = clipRanges;
					long num11 = (uint)(num3 + -1);
					num8 = num3 + -1;
					while (!(array2[(nint)num11].start <= num) || !(num < array2[(nint)num11].end))
					{
						if (num8 + -1 >= 0)
						{
							num11 = (uint)(num8 + -1);
							num8 += -1;
							continue;
						}
						num8 = -1;
						break;
					}
				}
			}
			return num8;
		}
	}
}
