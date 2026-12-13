using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using ReSekai.Decompiler;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.Mysekai.Timeline.Site
{
	public class SiteEnvironmentValueMixer : global::UnityEngine.Playables.PlayableBehaviour
	{
		private SiteEnvironmentValueTrack _track;

		private global::UnityEngine.Timeline.TimelineClip[] _clips;

		private global::UnityEngine.Timeline.TimelineClip[] _childClips;

		private global::UnityEngine.Playables.PlayableDirector _director;

		private ValueNoiseTrack _valueNoiseTrack;

		public void Initialize(SiteEnvironmentValueTrack track, global::UnityEngine.Timeline.TimelineClip[] clips, global::UnityEngine.Playables.PlayableDirector director)
		{
			_track = track;
			_clips = clips;
			_director = director;
			_valueNoiseTrack = GetSubTrack<ValueNoiseTrack>(track);
		}

		public override void PrepareFrame(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info)
		{
			base.PrepareFrame(playable, info);
			Execute();
		}

		public override void OnPlayableDestroy(global::UnityEngine.Playables.Playable playable)
		{
			base.OnPlayableDestroy(playable);
			ResetValues();
		}

		public void Execute()
		{
			if (_track == null)
			{
				return;
			}
			ResetValues();
			global::UnityEngine.Timeline.TimelineClip clip = GetClip(_director.time);
			SiteEnvironmentValueClip siteEnvironmentValueClip;
			if (clip != null)
			{
				UnityEngine.Object asset = clip.asset;
				siteEnvironmentValueClip = ((asset is not null) ? (asset as SiteEnvironmentValueClip) : null);
			}
			else
			{
				siteEnvironmentValueClip = null;
			}
			if (!(siteEnvironmentValueClip == null))
			{
				double time = _director.time;
				global::UnityEngine.AnimationCurve curve = siteEnvironmentValueClip.Curve;
				double start = clip.start;
				double duration = clip.duration;
				float time2;
				if (!((float)((time - start) / duration) < 0f))
				{
					float num = (float)((time - start) / duration);
					float num2 = 1f;
					float num3 = num;
					uint num4 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
					uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num2);
					time2 = ((num3 == num2) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | num5)) : (((num4 & 0x7FFFFFFF) > 2139095040 && (num4 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : ((!(num3 < num2)) ? num2 : num3))))));
				}
				else
				{
					time2 = 0f;
				}
				float num6 = curve.Evaluate(time2);
				SiteEnvironmentValueTrack track = _track;
				float value = num6 * siteEnvironmentValueClip.Scale * track.Scale;
				BlendNoise(ref value);
				switch (_track.ControlTarget)
				{
				case ValueControlTarget.None:
					break;
				case ValueControlTarget.SkyAdditiveIntensity:
					global::Sekai.Mysekai.EnvironmentSkyView.Settings.AdditiveIntensity = value;
					break;
				default:
					throw new global::System.ArgumentOutOfRangeException();
				case ValueControlTarget.LightAdditiveIntensity:
					global::Sekai.Mysekai.EnvironmentShaderView.Settings.LightAdditiveIntensity = value;
					break;
				}
			}
		}

		private void BlendNoise(ref float value)
		{
			if (_valueNoiseTrack == null)
			{
				return;
			}
			global::UnityEngine.Timeline.TimelineClip timelineClip = GetClip(_valueNoiseTrack, _director.time);
			ValueNoiseClip valueNoiseClip;
			if (timelineClip != null)
			{
				UnityEngine.Object asset = timelineClip.asset;
				valueNoiseClip = ((asset is not null) ? (asset as ValueNoiseClip) : null);
			}
			else
			{
				valueNoiseClip = null;
			}
			if (!(valueNoiseClip == null))
			{
				double time = _director.time;
				global::UnityEngine.AnimationCurve noiseIntensityCurve = valueNoiseClip.NoiseIntensityCurve;
				if (noiseIntensityCurve == null)
				{
					throw new global::System.NullReferenceException();
				}
				double start = timelineClip.start;
				double duration = timelineClip.duration;
				float noiseIntensity = valueNoiseClip.NoiseIntensity;
				float noiseFrequency = valueNoiseClip.NoiseFrequency;
				float num = global::ReSekai.Decompiler.NativeImports.sinf(noiseFrequency * (float)(time - start) * (float)3.141592653589793 + noiseFrequency * (float)(time - start) * (float)3.141592653589793);
				float num2 = noiseIntensityCurve.Evaluate((float)((time - start) / duration));
				float num3 = value;
				float num9;
				if (!(noiseIntensity * num2 < 0f))
				{
					float num4 = noiseIntensity * num2;
					float num5 = 1f;
					float num6 = num4;
					uint num7 = (uint)global::System.BitConverter.SingleToInt32Bits(num6);
					uint num8 = (uint)global::System.BitConverter.SingleToInt32Bits(num5);
					num9 = ((num6 == num5) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | num8)) : (((num7 & 0x7FFFFFFF) > 2139095040 && (num7 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : (((num8 & 0x7FFFFFFF) > 2139095040 && (num8 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : (((num7 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : (((num8 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : ((!(num6 < num5)) ? num5 : num6))))));
				}
				else
				{
					num9 = 0f;
				}
				float num10 = 0f;
				float num11 = num9;
				uint num12 = (uint)global::System.BitConverter.SingleToInt32Bits(num11);
				uint num13 = (uint)global::System.BitConverter.SingleToInt32Bits(num10);
				value = num3 + ((num11 == num10) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 & num13)) : (((num12 & 0x7FFFFFFF) > 2139095040 && (num12 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : (((num13 & 0x7FFFFFFF) > 2139095040 && (num13 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : (((num12 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : (((num13 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : ((!(num11 > num10)) ? num10 : num11)))))) * (num3 * (num * 0.5f + 0.5f) - num3);
			}
		}

		private static T GetSubTrack<T>(SiteEnvironmentValueTrack parent) where T : global::UnityEngine.Timeline.TrackAsset
		{
			if (parent == null)
			{
				return null;
			}
			global::System.Collections.Generic.IEnumerator<global::UnityEngine.Timeline.TrackAsset> enumerator = parent.GetChildTracks().GetEnumerator();
			T val2;
			global::System.Exception ex2;
			try
			{
				while (enumerator.MoveNext())
				{
					global::UnityEngine.Timeline.TrackAsset current = enumerator.Current;
					if (current == null || !(current is T val))
					{
						continue;
					}
					val2 = val;
					if (val2 is null)
					{
						throw new global::System.InvalidCastException();
					}
					goto IL_00f3;
				}
			}
			catch (global::System.Exception ex)
			{
				ex2 = ex;
				goto IL_0129;
			}
			ex2 = null;
			goto IL_0129;
			IL_015a:
			if (ex2 == null)
			{
				return val2;
			}
			throw ex2;
			IL_0129:
			if (enumerator != null)
			{
				val2 = null;
				enumerator.Dispose();
				goto IL_015a;
			}
			val2 = null;
			goto IL_015a;
			IL_00f3:
			if (enumerator != null)
			{
				ex2 = null;
				enumerator.Dispose();
				goto IL_015a;
			}
			ex2 = null;
			goto IL_015a;
		}

		private void ResetValues()
		{
			switch (_track.ControlTarget)
			{
			case ValueControlTarget.None:
				break;
			case ValueControlTarget.SkyAdditiveIntensity:
				global::Sekai.Mysekai.EnvironmentSkyView.Settings.AdditiveIntensity = 0f;
				break;
			default:
				throw new global::System.ArgumentOutOfRangeException();
			case ValueControlTarget.LightAdditiveIntensity:
				global::Sekai.Mysekai.EnvironmentShaderView.Settings.LightAdditiveIntensity = 0f;
				break;
			}
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		private global::UnityEngine.Timeline.TimelineClip GetClip(double time)
		{
			global::UnityEngine.Timeline.TimelineClip[] clips = _clips;
			global::UnityEngine.Timeline.TimelineClip timelineClip;
			if (clips.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					timelineClip = clips[(nint)num];
					if (!(timelineClip.start > time) && !(timelineClip.end < time))
					{
						break;
					}
					if (num2 + 1 < clips.Length)
					{
						num = (uint)(num2 + 1);
						num2++;
						continue;
					}
					timelineClip = null;
					break;
				}
			}
			else
			{
				timelineClip = null;
			}
			return timelineClip;
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		private global::UnityEngine.Timeline.TimelineClip GetClip(global::UnityEngine.Timeline.TrackAsset track, double time)
		{
			global::UnityEngine.Timeline.TimelineClip[] childClips = _childClips;
			if (childClips == null)
			{
				_childClips = track.GetClips().ToArray();
				childClips = _childClips;
			}
			global::UnityEngine.Timeline.TimelineClip timelineClip;
			if (childClips.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					timelineClip = childClips[(nint)num];
					if (!(timelineClip.start > time) && !(timelineClip.end < time))
					{
						break;
					}
					if (num2 + 1 < childClips.Length)
					{
						num = (uint)(num2 + 1);
						num2++;
						continue;
					}
					timelineClip = null;
					break;
				}
			}
			else
			{
				timelineClip = null;
			}
			return timelineClip;
		}
	}
}
