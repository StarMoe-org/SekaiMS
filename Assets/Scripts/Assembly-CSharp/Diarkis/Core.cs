using System;
using System.Net;
using System.Net.Sockets;

namespace Diarkis
{
	public class Core : global::System.IDisposable
	{
		private static string Version_ = "v0.8.2-p5";

		public const int CONN_TIMEOUT = -1;

		public const int CONN_ERR = -2;

		public const int CONN_SUCCESS = 0;

		protected bool IsDualMode;

		internal global::System.Net.Sockets.UdpClient _udpClient;

		private global::System.Net.Sockets.TcpClient _tcpClient;

		private global::System.Net.IPEndPoint _remoteIP;

		private bool _disposed;

		public static string GetVersion()
		{
			return Version_;
		}

		protected void NewTCP(string addr, int port)
		{
			_tcpClient = new global::System.Net.Sockets.TcpClient(GetIPAddress_(addr, port).AddressFamily);
		}

		protected void NewTCPDualMode(string addr, int port)
		{
			global::System.Net.IPAddress iPAddress_ = GetIPAddress_(addr, port);
			object[] array;
			string str;
			if (iPAddress_.AddressFamily == global::System.Net.Sockets.AddressFamily.InterNetworkV6)
			{
				_tcpClient = new global::System.Net.Sockets.TcpClient(global::System.Net.Sockets.AddressFamily.InterNetworkV6);
				_tcpClient.Client.DualMode = true;
				global::System.Net.Sockets.TcpClient tcpClient = _tcpClient;
				IsDualMode = true;
				tcpClient.Connect(_remoteIP);
				array = new object[2];
				if (addr != null && !(addr is object))
				{
					throw new global::System.ArrayTypeMismatchException();
				}
				array[0] = addr;
				object obj = port;
				if (obj != null)
				{
					if (!(obj is object))
					{
						throw new global::System.ArrayTypeMismatchException();
					}
					array[1] = obj;
					str = "TCP client dual mode connect - IPv6 mode {0} {1}";
				}
				else
				{
					array[1] = obj;
					str = "TCP client dual mode connect - IPv6 mode {0} {1}";
				}
			}
			else
			{
				_tcpClient = new global::System.Net.Sockets.TcpClient(iPAddress_.AddressFamily);
				array = new object[2];
				if (addr != null && !(addr is object))
				{
					throw new global::System.ArrayTypeMismatchException();
				}
				array[0] = addr;
				object obj3 = port;
				if (obj3 != null)
				{
					if (!(obj3 is object))
					{
						throw new global::System.ArrayTypeMismatchException();
					}
					array[1] = obj3;
					str = "TCP client dual mode connect - IPv4 mode {0} {1}";
				}
				else
				{
					array[1] = obj3;
					str = "TCP client dual mode connect - IPv4 mode {0} {1}";
				}
			}
			Logger.Verbose(str, array);
		}

		protected void ConnectTCP(string addr, int port)
		{
			global::System.Net.Sockets.TcpClient tcpClient = _tcpClient;
			if (tcpClient != null)
			{
				tcpClient.Connect(addr, port);
				object[] array = new object[2] { addr, null };
				object obj = port;
				if (obj != null)
				{
					array[1] = obj;
					Logger.Verbose("TCP client connect {0} {1}", array);
				}
				else
				{
					array[1] = obj;
					Logger.Verbose("TCP client connect {0} {1}", array);
				}
			}
		}

		protected void CloseTCP()
		{
			global::System.Net.Sockets.TcpClient tcpClient = _tcpClient;
			if (tcpClient != null)
			{
				tcpClient.Close();
				_tcpClient = null;
				Logger.Verbose("TCP client connection close");
			}
		}

		protected global::System.Net.Sockets.NetworkStream GetTCPStream()
		{
			return _tcpClient?.GetStream();
		}

		protected void SetTCPNoDelay(bool noDelay)
		{
			global::System.Net.Sockets.TcpClient tcpClient = _tcpClient;
			if (tcpClient != null)
			{
				tcpClient.NoDelay = noDelay;
				object[] array = new object[1];
				object obj = noDelay;
				if (obj != null)
				{
					array[0] = obj;
					Logger.Verbose("TCP client no delay {0}", array);
				}
				else
				{
					array[0] = obj;
					Logger.Verbose("TCP client no delay {0}", array);
				}
			}
		}

		protected bool IsTCPConnected()
		{
			return _tcpClient?.Connected ?? false;
		}

		protected int GetTCPAvailable()
		{
			return _tcpClient?.Available ?? 0;
		}

		protected void ConnectUDP(string addr, int port)
		{
			_udpClient = new global::System.Net.Sockets.UdpClient(GetIPAddress_(addr, port).AddressFamily);
			object[] array = new object[2] { addr, null };
			object obj = port;
			if (obj != null)
			{
				array[1] = obj;
				Logger.Verbose("UDP client connect {0} {1}", array);
			}
			else
			{
				array[1] = obj;
				Logger.Verbose("UDP client connect {0} {1}", array);
			}
		}

		protected void ConnectUDPDualMode(string addr, int port)
		{
			global::System.Net.IPAddress iPAddress_ = GetIPAddress_(addr, port);
			object[] array;
			string str;
			if (iPAddress_.AddressFamily == global::System.Net.Sockets.AddressFamily.InterNetworkV6)
			{
				_udpClient = new global::System.Net.Sockets.UdpClient(global::System.Net.Sockets.AddressFamily.InterNetworkV6);
				_udpClient.Client.DualMode = true;
				global::System.Net.Sockets.UdpClient udpClient = _udpClient;
				IsDualMode = true;
				udpClient.Connect(_remoteIP);
				array = new object[2];
				if (addr != null && !(addr is object))
				{
					throw new global::System.ArrayTypeMismatchException();
				}
				array[0] = addr;
				object obj = port;
				if (obj != null)
				{
					if (!(obj is object))
					{
						throw new global::System.ArrayTypeMismatchException();
					}
					array[1] = obj;
					str = "UDP client dual mode connect - IPv6 {0} {1}";
				}
				else
				{
					array[1] = obj;
					str = "UDP client dual mode connect - IPv6 {0} {1}";
				}
			}
			else
			{
				_udpClient = new global::System.Net.Sockets.UdpClient(iPAddress_.AddressFamily);
				array = new object[2];
				if (addr != null && !(addr is object))
				{
					throw new global::System.ArrayTypeMismatchException();
				}
				array[0] = addr;
				object obj3 = port;
				if (obj3 != null)
				{
					if (!(obj3 is object))
					{
						throw new global::System.ArrayTypeMismatchException();
					}
					array[1] = obj3;
					str = "UDP client dual mode connect - IPv4 {0} {1}";
				}
				else
				{
					array[1] = obj3;
					str = "UDP client dual mode connect - IPv4 {0} {1}";
				}
			}
			Logger.Verbose(str, array);
		}

		protected void CloseUDP()
		{
			global::System.Net.Sockets.UdpClient udpClient = _udpClient;
			if (udpClient != null)
			{
				udpClient.Close();
				_udpClient = null;
				Logger.Verbose("UDP client socket closed");
			}
		}

		protected bool IsUDPConnected()
		{
			return _udpClient != null;
		}

		protected bool UDPPolling(int pollingTime)
		{
			return _udpClient?.Client.Poll(pollingTime, global::System.Net.Sockets.SelectMode.SelectRead) ?? false;
		}

		protected int GetUDPAvailable()
		{
			return _udpClient?.Available ?? 0;
		}

		protected string FindLocalAddress(global::System.Net.IPAddress ip)
		{
			if (ip.AddressFamily == global::System.Net.Sockets.AddressFamily.InterNetwork)
			{
				return $"{ip.ToString()}:{((global::System.Net.IPEndPoint)_udpClient.Client.LocalEndPoint).Port.ToString()}";
			}
			return "";
		}

		protected int UDPRcvFrom(byte[] buff, ref global::System.Net.EndPoint ep)
		{
			return _udpClient?.Client.ReceiveFrom(buff, ref ep) ?? 0;
		}

		protected void SendUDP(byte[] msg, int length)
		{
			global::System.Net.Sockets.UdpClient udpClient = _udpClient;
			if (udpClient == null)
			{
				return;
			}
			object[] array;
			string str;
			if (IsDualMode)
			{
				int num = udpClient.Send(msg, length);
				array = new object[2];
				global::System.Net.IPEndPoint remoteIP = _remoteIP;
				if (remoteIP != null && !(remoteIP is object))
				{
					throw new global::System.ArrayTypeMismatchException();
				}
				array[0] = remoteIP;
				object obj = length;
				if (obj != null)
				{
					if (!(obj is object))
					{
						throw new global::System.ArrayTypeMismatchException();
					}
					array[1] = obj;
					str = "Send a UDP message in dual mode {0} - payload length {1}";
				}
				else
				{
					array[1] = obj;
					str = "Send a UDP message in dual mode {0} - payload length {1}";
				}
			}
			else
			{
				int num2 = udpClient.Send(msg, length, _remoteIP);
				array = new object[2];
				global::System.Net.IPEndPoint remoteIP2 = _remoteIP;
				if (remoteIP2 != null && !(remoteIP2 is object))
				{
					throw new global::System.ArrayTypeMismatchException();
				}
				array[0] = remoteIP2;
				object obj3 = length;
				if (obj3 != null)
				{
					if (!(obj3 is object))
					{
						throw new global::System.ArrayTypeMismatchException();
					}
					array[1] = obj3;
					str = "Send a UDP message {0} - payload length {1}";
				}
				else
				{
					array[1] = obj3;
					str = "Send a UDP message {0} - payload length {1}";
				}
			}
			Logger.Verbose(str, array);
		}

		protected void SendUDPTo(byte[] msg, int length, global::System.Net.IPEndPoint ip)
		{
			global::System.Net.Sockets.UdpClient udpClient = _udpClient;
			if (udpClient == null)
			{
				return;
			}
			if (IsDualMode)
			{
				int num = udpClient.Send(msg, length);
				object[] array = new object[2] { _remoteIP, null };
				object obj = length;
				if (obj != null)
				{
					array[1] = obj;
					Logger.Warn("Send a UDP message in dual mode {0} - payload length {1}", array);
				}
				else
				{
					array[1] = obj;
					Logger.Warn("Send a UDP message in dual mode {0} - payload length {1}", array);
				}
			}
			else
			{
				int num2 = udpClient.Send(msg, length, ip);
				object[] array2 = new object[2] { ip, null };
				object obj2 = length;
				if (obj2 != null)
				{
					array2[1] = obj2;
					Logger.Verbose("Send a UDP message {0} - payload length {1}", array2);
				}
				else
				{
					array2[1] = obj2;
					Logger.Verbose("Send a UDP message {0} - payload length {1}", array2);
				}
			}
		}

		protected global::System.Net.IPEndPoint GetRemoteIP()
		{
			return _remoteIP;
		}

		protected global::System.Net.EndPoint GetConnetedUDPEndPoint()
		{
			if (_udpClient != null)
			{
				if (IsDualMode)
				{
					return _remoteIP;
				}
				return new global::System.Net.IPEndPoint(global::System.Net.IPAddress.Any, 0);
			}
			return null;
		}

		protected global::System.Net.IPAddress GetIPAddress_(string addr, int port)
		{
			global::System.Net.IPAddress iPAddress;
			global::System.Net.IPAddress result;
			if (global::System.Net.IPAddress.TryParse(addr, out var address))
			{
				iPAddress = address;
				result = address;
			}
			else
			{
				iPAddress = global::System.Net.Dns.GetHostEntry(addr).AddressList[0];
				result = iPAddress;
			}
			_remoteIP = new global::System.Net.IPEndPoint(iPAddress, port);
			return result;
		}

		public void Dispose()
		{
			if (!_disposed)
			{
				Dispose(disposing: true);
				_disposed = true;
			}
		}

		protected virtual void Dispose(bool disposing)
		{
			if (disposing)
			{
				_udpClient?.Dispose();
				_udpClient = null;
				_tcpClient?.Dispose();
				_tcpClient = null;
			}
		}
	}
}
