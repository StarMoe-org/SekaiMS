using System;
using System.Collections.Generic;
using CP;
using Sekai.ApiData;

namespace Sekai.Mysekai.Multi
{
	public class ChatLogManager : global::Sekai.Mysekai.MysekaiSingletonMonoBehaviour<global::Sekai.Mysekai.Multi.ChatLogManager>
	{
		private const int SEND_REPORT_LOGS_RANGE = 50;

		private readonly global::System.Collections.Generic.List<global::Sekai.ApiData.UserReportChat> _chatLogs = new global::System.Collections.Generic.List<global::Sekai.ApiData.UserReportChat>();

		public void AddChatMessage(string userId, string userName, string message)
		{
			global::Sekai.ApiData.UserReportChat userReportChat = new global::Sekai.ApiData.UserReportChat();
			userReportChat.postedUserId = global::CP.TextUtility.StringToLong(userId);
			userReportChat.postedUserName = userName;
			userReportChat.postedMessage = message;
			userReportChat.postedAt = global::Sekai.TimeUtility.GetCurrentTimestamp();
			_chatLogs.Add(userReportChat);
		}

		public global::Sekai.ApiData.UserReportChat GetLastChatMessage()
		{
			return _chatLogs.LastOrDefault();
		}

		public global::System.Collections.Generic.List<global::Sekai.ApiData.UserReportChat> GetAllChatMessages()
		{
			return _chatLogs;
		}

		public global::System.Collections.Generic.List<global::Sekai.ApiData.UserReportChat> GetLogsFromIndexToEnd(int startIndex)
		{
			global::System.Collections.Generic.List<global::Sekai.ApiData.UserReportChat> chatLogs = _chatLogs;
			int count = chatLogs.Count;
			if ((uint)count >= 1u && count + -1 > startIndex)
			{
				int num = global::System.Math.Max(startIndex, 0);
				int count2 = global::System.Math.Max(0, _chatLogs.Count - num);
				return _chatLogs.GetRange(num, count2);
			}
			return chatLogs;
		}

		public global::System.Collections.Generic.List<global::Sekai.ApiData.UserReportChat> GetReportContextLogs(int index)
		{
			global::System.Collections.Generic.List<global::Sekai.ApiData.UserReportChat> chatLogs = _chatLogs;
			global::System.Collections.Generic.List<global::Sekai.ApiData.UserReportChat> list = new global::System.Collections.Generic.List<global::Sekai.ApiData.UserReportChat>();
			int num = global::System.Math.Max(index + -50, 0);
			int num2 = global::System.Math.Min(chatLogs.Count + -1, index + 50);
			if (num < index)
			{
				while (true)
				{
					list.Add(chatLogs[num]);
					if (index == num + 1)
					{
						break;
					}
					num++;
				}
			}
			global::Sekai.ApiData.UserReportChat userReportChat = new global::Sekai.ApiData.UserReportChat();
			userReportChat.postedUserId = chatLogs[index].postedUserId;
			userReportChat.postedUserName = chatLogs[index].postedUserName;
			userReportChat.postedMessage = chatLogs[index].postedMessage;
			userReportChat.report = true;
			userReportChat.postedAt = chatLogs[index].postedAt;
			list.Add(userReportChat);
			if (num2 > index)
			{
				while (true)
				{
					list.Add(chatLogs[index]);
					if (index == num2 + -1)
					{
						break;
					}
					num2 += -1;
				}
				return list;
			}
			return list;
		}
	}
}
