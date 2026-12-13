using System.Collections.Generic;
using System.Text;

namespace FUnit.CharaErrorCheck
{
	public class CheckReport
	{
		private readonly global::System.Collections.Generic.List<global::FUnit.CharaErrorCheck.ReportItem> errors = new global::System.Collections.Generic.List<global::FUnit.CharaErrorCheck.ReportItem>();

		private readonly global::System.Collections.Generic.List<global::FUnit.CharaErrorCheck.ReportItem> warnings = new global::System.Collections.Generic.List<global::FUnit.CharaErrorCheck.ReportItem>();

		public global::System.Collections.Generic.IList<global::FUnit.CharaErrorCheck.ReportItem> Errors => errors;

		public global::System.Collections.Generic.IList<global::FUnit.CharaErrorCheck.ReportItem> Warnings => warnings;

		public bool HasErrors => errors.Count > 0;

		public bool HasWarnings => warnings.Count > 0;

		public void AddError(ReportItem error)
		{
			errors.Add(error);
		}

		public void AddEmptyError()
		{
			errors.Add(new ReportItem(""));
		}

		public void AddWarning(ReportItem warning)
		{
			warnings.Add(warning);
		}

		public void AddEmptyWarning()
		{
			warnings.Add(new ReportItem(""));
		}

		public void AddErrors(global::System.Collections.Generic.IEnumerable<global::FUnit.CharaErrorCheck.ReportItem> newErrors)
		{
			errors.AddRange(newErrors);
		}

		public void AddErrors(string title, global::System.Collections.Generic.IList<global::FUnit.CharaErrorCheck.ReportItem> newErrors)
		{
			AddItemsWithTitle(errors, title, newErrors);
		}

		public void AddWarnings(global::System.Collections.Generic.IEnumerable<global::FUnit.CharaErrorCheck.ReportItem> newWarnings)
		{
			warnings.AddRange(newWarnings);
		}

		public void AddWarnings(string title, global::System.Collections.Generic.IList<global::FUnit.CharaErrorCheck.ReportItem> newWarnings)
		{
			AddItemsWithTitle(warnings, title, newWarnings);
		}

		public void AppendReport(string title, CheckReport newReport)
		{
			AddItemsWithTitle(errors, title, newReport.errors);
			AddItemsWithTitle(warnings, title, newReport.warnings);
		}

		public string BuildErrorString()
		{
			return JoinMessages(errors);
		}

		public string BuildWarningString()
		{
			return JoinMessages(warnings);
		}

		private static string JoinMessages(global::System.Collections.Generic.IList<global::FUnit.CharaErrorCheck.ReportItem> items)
		{
			global::System.Text.StringBuilder stringBuilder = new global::System.Text.StringBuilder("");
			foreach (ReportItem item in items)
			{
				global::System.Text.StringBuilder stringBuilder2 = stringBuilder.AppendLine(item.Message);
			}
			return stringBuilder.ToString();
		}

		private static void AddItemsWithTitle(global::System.Collections.Generic.List<global::FUnit.CharaErrorCheck.ReportItem> output, string title, global::System.Collections.Generic.IList<global::FUnit.CharaErrorCheck.ReportItem> newItems)
		{
			if (newItems.Count >= 1)
			{
				output.Add(new ReportItem(title));
				output.AddRange(newItems);
				output.Add(new ReportItem(""));
			}
		}
	}
}
