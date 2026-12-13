using System;
using System.Runtime.CompilerServices;
using Cysharp.Text;
using Sekai.Extensions;

namespace Sekai.Mysekai
{
	public sealed class MysekaiConvertStartConfirmViewModel
	{
		public readonly IMysekaiConvertItemModel convertItemModel;

		public readonly string convertTimeString;

		public MysekaiConvertStartConfirmViewModel(IMysekaiConvertItemModel convertItemModel)
		{
			this.convertItemModel = convertItemModel;
			convertTimeString = global::System.TimeSpan.FromMinutes(convertItemModel.ConvertMinutes).ToTimeString();
		}

		public bool IsShowsShortenByJoinedPassBalloon()
		{
			return MysekaiUtility.HasMysekaiColorfulPass();
		}

		public string GetShortenByJoinedPassMessage()
		{
			float convertTimeDecreaseRate = MysekaiConvertUtility.GetConvertTimeDecreaseRate();
			global::Cysharp.Text.Utf8ValueStringBuilder utf8ValueStringBuilder = global::Cysharp.Text.ZString.CreateUtf8StringBuilder();
			try
			{
				string format = global::Sekai.WordingManager.Get("FORMAT_CONVERT_SHORTEN_TIME_HAVE_JOINED_PASS");
				global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::Cysharp.Text.Utf8ValueStringBuilder).TypeHandle);
				utf8ValueStringBuilder.AppendFormat(format, convertTimeDecreaseRate * 100f);
				return utf8ValueStringBuilder.ToString();
			}
			finally
			{
				global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::Cysharp.Text.Utf8ValueStringBuilder).TypeHandle);
				utf8ValueStringBuilder.Dispose();
			}
		}

		public bool IsShowsPassExpirationWarning()
		{
			if (MysekaiUtility.HasMysekaiColorfulPass())
			{
				int convertStartConfirmRemainingDaysUntilPassExpirationWarning = global::Sekai.ClientConfig.Mysekai.ConvertStartConfirmRemainingDaysUntilPassExpirationWarning;
				return MysekaiUtility.GetRemainingTimeValidMysekaiColorfulPass().TotalDays <= (double)convertStartConfirmRemainingDaysUntilPassExpirationWarning;
			}
			return false;
		}
	}
}
