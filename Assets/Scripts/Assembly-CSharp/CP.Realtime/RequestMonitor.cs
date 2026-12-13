using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace CP.Realtime
{
	public class RequestMonitor
	{
		public class Element
		{
			internal float requestTime;

			public uint Ver { get; private set; }

			public uint Cmd { get; private set; }

			public byte[] RequestPayload { get; private set; }

			public float TimeoutSec { get; private set; }

			public bool IsTimeout
			{
				get
				{
					float realtimeSinceStartup = global::UnityEngine.Time.realtimeSinceStartup;
					float num = TimeoutSec;
					return realtimeSinceStartup - requestTime >= num;
				}
			}

			public Element()
			{
				RequestPayload = null;
				Ver = 0u;
				Cmd = 0u;
				TimeoutSec = 0f;
			}

			public void Setup(uint ver, uint cmd, byte[] payload, float timeout = 20f)
			{
				RequestPayload = payload;
				Ver = ver;
				Cmd = cmd;
				TimeoutSec = timeout;
				requestTime = global::UnityEngine.Time.realtimeSinceStartup;
			}

			public void Update()
			{
			}

			public void Reset()
			{
				RequestPayload = null;
				Ver = 0u;
				Cmd = 0u;
				TimeoutSec = 0f;
			}
		}

		public const float DEFAULT_TIMEOUT = 20f;

		private const int BUFFER_MAX = 8;

		private global::System.Collections.Generic.Dictionary<uint, global::CP.Realtime.RequestMonitor.Element> executeElements;

		private global::System.Collections.Generic.List<global::CP.Realtime.RequestMonitor.Element> buffer;

		private global::System.Collections.Generic.List<global::CP.Realtime.RequestMonitor.Element> removeBuffer;

		private global::UnityEngine.MonoBehaviour coroutineExecutor;

		private global::System.Collections.IEnumerator monitorCotourine;

		private int bufIndex;

		public IProtocol Protocol { get; private set; }

		public global::System.Action<global::CP.Realtime.RequestMonitor.Element> OnTimeoutRequest { get; set; }

		public bool IsActive => executeElements.Count > 0;

		public RequestMonitor()
		{
			executeElements = new global::System.Collections.Generic.Dictionary<uint, global::CP.Realtime.RequestMonitor.Element>(8);
			buffer = new global::System.Collections.Generic.List<global::CP.Realtime.RequestMonitor.Element>(8);
			removeBuffer = new global::System.Collections.Generic.List<global::CP.Realtime.RequestMonitor.Element>(8);
			int num = 8;
			while (true)
			{
				buffer.Add(new Element());
				removeBuffer.Add(new Element());
				if (num == 1)
				{
					break;
				}
				num += -1;
			}
			monitorCotourine = null;
			bufIndex = 0;
		}

		public void Setup(IProtocol protocol, global::UnityEngine.MonoBehaviour coroutineExecutor)
		{
			this.coroutineExecutor = coroutineExecutor;
			Protocol = protocol;
		}

		public void SetupListeners(global::System.Action<global::CP.Realtime.RequestMonitor.Element> onTimeoutRequest)
		{
			IProtocol protocol = Protocol;
			if (protocol != null)
			{
				switch (protocol.ProtocolType)
				{
				case ProtocolType.Tcp:
					(Protocol as Tcp).OnResponse += OnResponse;
					break;
				case ProtocolType.Udp:
					(Protocol as Udp).OnResponse += OnResponse;
					break;
				}
				OnTimeoutRequest = onTimeoutRequest;
			}
		}

		public void RemoveListener()
		{
			IProtocol protocol = Protocol;
			if (protocol != null)
			{
				switch (protocol.ProtocolType)
				{
				case ProtocolType.Tcp:
					(Protocol as Tcp).OnResponse -= OnResponse;
					break;
				case ProtocolType.Udp:
					(Protocol as Udp).OnResponse -= OnResponse;
					break;
				}
				OnTimeoutRequest = null;
			}
		}

		public bool Add(uint ver, uint cmd, byte[] payload, float timeout = 20f)
		{
			bool flag = executeElements.ContainsKey(cmd);
			if (flag)
			{
				global::CP.LogUtility.LogError("2重監視はNG。前のリクエストを処理しないと危険です。");
			}
			else
			{
				Element element = GetElement();
				element.Setup(ver, cmd, payload, timeout);
				executeElements.Add(cmd, element);
				Start();
			}
			return !flag;
		}

		public void Start()
		{
			if (monitorCotourine == null && executeElements.Count >= 1)
			{
				monitorCotourine = Monitor();
				coroutineExecutor.StartCoroutine(monitorCotourine);
			}
		}

		public void StopForce()
		{
			global::CP.SystemUtility.StopCoroutine(coroutineExecutor, monitorCotourine);
			executeElements.Clear();
			foreach (Element item in buffer)
			{
				item.Reset();
			}
		}

		private global::System.Collections.IEnumerator Monitor()
		{
			while (executeElements.Count > 0)
			{
				global::System.Collections.Generic.List<global::CP.Realtime.RequestMonitor.Element> list = removeBuffer;
				_ = list.Count;
				list.Clear();
				foreach (Element value in executeElements.Values)
				{
					if (value == null)
					{
						throw new global::System.NullReferenceException();
					}
					float realtimeSinceStartup = global::UnityEngine.Time.realtimeSinceStartup;
					float timeoutSec = value.TimeoutSec;
					if (realtimeSinceStartup - value.requestTime >= timeoutSec)
					{
						removeBuffer.Add(value);
					}
				}
				foreach (Element item in removeBuffer)
				{
					if (executeElements.ContainsKey(item.Cmd))
					{
						executeElements.Remove(item.Cmd);
					}
					float realtimeSinceStartup2 = global::UnityEngine.Time.realtimeSinceStartup;
					float timeoutSec2 = item.TimeoutSec;
					if (realtimeSinceStartup2 - item.requestTime >= timeoutSec2)
					{
						OnTimeoutRequest?.Invoke(item);
					}
					item.Reset();
				}
				yield return null;
			}
			monitorCotourine = null;
		}

		private Element GetElement()
		{
			Element element = buffer[bufIndex];
			global::System.Collections.Generic.List<global::CP.Realtime.RequestMonitor.Element> list = buffer;
			int num = bufIndex;
			int count = list.Count;
			int num2 = num + 1;
			int num3 = num + 1;
			int num4 = count;
			int num5 = num3;
			bufIndex = num2 - num4 switch
			{
				0 => 0, 
				-1 => -num5, 
				_ => num5 / num4, 
			} * count;
			if (element.Cmd != 0)
			{
				if (count < 1)
				{
					return element;
				}
				int num6 = num + 1;
				int num7 = num + 1;
				int num8 = count;
				int num9 = num7;
				int num10 = num6 - num8 switch
				{
					0 => 0, 
					-1 => -num9, 
					_ => num9 / num8, 
				} * count;
				int num11 = 0;
				int index = num10;
				while (true)
				{
					element = list[index];
					list = buffer;
					int num12 = bufIndex;
					int count2 = list.Count;
					int num13 = num12 + 1;
					int num14 = num12 + 1;
					int num15 = count2;
					int num16 = num14;
					bufIndex = num13 - num15 switch
					{
						0 => 0, 
						-1 => -num16, 
						_ => num16 / num15, 
					} * count2;
					if (element.Cmd == 0)
					{
						return element;
					}
					if (num11 + 1 >= count2)
					{
						break;
					}
					int num17 = num12 + 1;
					int num18 = num12 + 1;
					int num19 = count2;
					int num20 = num18;
					int num21 = num17 - num19 switch
					{
						0 => 0, 
						-1 => -num20, 
						_ => num20 / num19, 
					} * count2;
					num11++;
					index = num21;
				}
				return element;
			}
			return element;
		}

		private void OnResponse(uint ver, uint cmd, uint status, byte[] payload, bool reliable)
		{
			if (ver < 2)
			{
				return;
			}
			try
			{
				if (executeElements.ContainsKey(cmd))
				{
					executeElements[cmd].Reset();
					bool flag = executeElements.Remove(cmd);
				}
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
		}
	}
}
