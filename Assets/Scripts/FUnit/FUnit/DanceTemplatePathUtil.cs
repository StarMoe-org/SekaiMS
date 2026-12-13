using System;
using System.IO;
using FUnit.PathUtilExtensions;

namespace FUnit
{
	public static class DanceTemplatePathUtil
	{
		public static string GetTemplatePathFromTimelinePath(this string timelinePath)
		{
			return global::System.IO.Path.GetDirectoryName(timelinePath).AppendPath(global::System.IO.Path.GetFileNameWithoutExtension(timelinePath) + "Template.asset");
		}

		public static string GetTimelinePathFromTemplatePath(this string templatePath)
		{
			string directoryName = global::System.IO.Path.GetDirectoryName(templatePath);
			string text = global::System.IO.Path.GetFileNameWithoutExtension(templatePath);
			if (text.EndsWith("Template", global::System.StringComparison.OrdinalIgnoreCase))
			{
				text = text.Substring(0, text.Length - "Template".Length);
			}
			return directoryName.AppendPath(text) + ".playable";
		}

		public static string GetBackgroundTimelinePathFromTimelinePath(this string timelinePath)
		{
			if (string.IsNullOrWhiteSpace(timelinePath))
			{
				return "";
			}
			return "Assets/FU/Viewer/DanceViewer/Data/Timelines/BG/Dance".AppendPath(global::System.IO.Path.GetFileName(timelinePath));
		}

		public static string GetEffectTimelinePathFromTimelinePath(this string timelinePath)
		{
			if (string.IsNullOrWhiteSpace(timelinePath))
			{
				return "";
			}
			return "Assets/FU/Viewer/DanceViewer/Data/Timelines/Effect/Dance".AppendPath(global::System.IO.Path.GetFileName(timelinePath));
		}
	}
}
