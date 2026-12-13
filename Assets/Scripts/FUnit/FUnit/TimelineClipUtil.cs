using System;
using System.Reflection;
using UnityEngine.Timeline;

namespace FUnit
{
	public static class TimelineClipUtil
	{
		private const string PostExtrapolationModeInternalField = "m_PostExtrapolationMode";

		private const string PreExtrapolationModeInternalField = "m_PreExtrapolationMode";

		public static void SetPreExtrapolationMode(this global::UnityEngine.Timeline.TimelineClip clip, global::UnityEngine.Timeline.TimelineClip.ClipExtrapolation extrapolationMode)
		{
			clip.SetPrivateFieldValue("m_PreExtrapolationMode", extrapolationMode);
		}

		public static void SetPostExtrapolationMode(this global::UnityEngine.Timeline.TimelineClip clip, global::UnityEngine.Timeline.TimelineClip.ClipExtrapolation extrapolationMode)
		{
			clip.SetPrivateFieldValue("m_PostExtrapolationMode", extrapolationMode);
		}

		private static void SetPrivateFieldValue<T>(this object obj, string propertyName, T value)
		{
			global::System.ArgumentException ex;
			if (obj != null)
			{
				global::System.Type type = obj.GetType();
				global::System.Reflection.FieldInfo fieldInfo;
				if (!((global::System.Reflection.FieldInfo)null == (global::System.Reflection.FieldInfo)null))
				{
					fieldInfo = null;
				}
				else
				{
					fieldInfo = null;
					while (type != null)
					{
						fieldInfo = type.GetField(propertyName, global::System.Reflection.BindingFlags.Instance | global::System.Reflection.BindingFlags.Public | global::System.Reflection.BindingFlags.NonPublic);
						type = type.BaseType;
						if (!(fieldInfo == null))
						{
							break;
						}
					}
				}
				if (!(fieldInfo == null))
				{
					fieldInfo.SetValue(obj, value);
					return;
				}
				ex = new global::System.ArgumentOutOfRangeException("propertyName", "Field " + propertyName + " was not found in Type " + obj.GetType().FullName);
			}
			else
			{
				ex = new global::System.ArgumentNullException("obj");
			}
			throw ex;
		}
	}
}
