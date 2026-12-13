using UnityEngine;

namespace CP.Realtime
{
	public class ServerTimestamp
	{
		public enum Status
		{
			None,
			Request,
			Success,
			Error
		}

		private float requestTime;

		private float responseTime;

		private float downloadTime;

		protected byte[] emptyPayload = new byte[1] { 1 };

		private TimestampPayload payload;

		private Status status;

		public float ResponseTime => responseTime;

		public float DownloadTime => responseTime;

		public TimestampPayload Payload => payload;

		public bool IsValid
		{
			get
			{
				TimestampPayload timestampPayload = payload;
				if (timestampPayload.timestamp >= 1L)
				{
					return status == Status.Success;
				}
				return false;
			}
		}

		public Status CurrentStatus => status;

		public long CurrentTime
		{
			get
			{
				float realtimeSinceStartup = global::UnityEngine.Time.realtimeSinceStartup;
				float num = responseTime;
				float num2 = downloadTime;
				TimestampPayload timestampPayload = payload;
				long num3;
				if ((realtimeSinceStartup - num) * 1000f == float.PositiveInfinity)
				{
					num3 = long.MinValue;
				}
				else
				{
					float num4 = (realtimeSinceStartup - num) * 1000f;
					num3 = ((num4 != num4) ? 0L : ((!(num4 < 9.223372E+18f)) ? long.MaxValue : ((num4 > -9.223372E+18f) ? ((long)num4) : long.MinValue)));
				}
				long num5 = num3 + timestampPayload.timestamp;
				long num6;
				if (num2 * 1000f == float.PositiveInfinity)
				{
					num6 = long.MinValue;
				}
				else
				{
					float num7 = num2 * 1000f;
					num6 = ((num7 != num7) ? 0L : ((!(num7 < 9.223372E+18f)) ? long.MaxValue : ((num7 > -9.223372E+18f) ? ((long)num7) : long.MinValue)));
				}
				return num5 + num6;
			}
		}

		public ServerTimestamp()
		{
			payload = default;
			status = Status.None;
		}

		public void Copy(ServerTimestamp source)
		{
			TimestampPayload timestampPayload = (payload = source.payload);
			responseTime = source.responseTime;
			float num = source.responseTime;
			status = (Status)((((timestampPayload.timestamp > 0L) ? 1 : 0) & 1) << 1);
			downloadTime = num;
		}

		public void Request(uint ver, Room room)
		{
			Status status;
			if (Room.IsValid(room))
			{
				requestTime = global::UnityEngine.Time.realtimeSinceStartup;
				room.Protocol.RSend(ver, 10000u, emptyPayload);
				status = Status.Request;
			}
			else
			{
				status = Status.Error;
			}
			this.status = status;
		}

		public void Response(uint cmd, uint result, byte[] payloadBytes)
		{
			if (cmd != 10000)
			{
				return;
			}
			if (result == 1)
			{
				float realtimeSinceStartup = global::UnityEngine.Time.realtimeSinceStartup;
				float num = requestTime;
				responseTime = realtimeSinceStartup;
				downloadTime = (realtimeSinceStartup - num) * 0.5f;
				payload = global::CP.BinarySerializer.Deserialize<TimestampPayload>(payloadBytes);
				status = Status.Success;
				return;
			}
			status = Status.Error;
			object[] array = new object[1];
			object obj = status;
			if (obj != null)
			{
				array[0] = obj;
				global::CP.LogUtility.LogError("TimeStamp更新 エラー:{0}", array);
			}
			else
			{
				array[0] = obj;
				global::CP.LogUtility.LogError("TimeStamp更新 エラー:{0}", array);
			}
		}
	}
}
