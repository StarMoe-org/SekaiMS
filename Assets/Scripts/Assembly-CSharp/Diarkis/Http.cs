using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;

namespace Diarkis
{
	public class Http
	{
		public delegate void ResponseHandler(string resData);

		public delegate void ErrorHandler(string msg);

		private const string POST = "POST";

		private const string GET = "GET";

		private global::System.Net.HttpWebRequest _req;

		private string _contentType = "application/x-www-form-urlencoded";

		private global::System.Collections.Generic.List<string> _sdata;

		private byte[] _dataBytes;

		private string _method;

		public event ResponseHandler OnResponse;

		public event ErrorHandler OnError;

		public Http()
		{
			_method = "GET";
			_sdata = new global::System.Collections.Generic.List<string>();
			Reset();
		}

		public void Reset()
		{
			global::System.Collections.Generic.List<string> sdata = _sdata;
			int count = sdata.Count;
			sdata.Clear();
			this.OnResponse = null;
			this.OnError = null;
		}

		public void Post()
		{
			_method = "POST";
		}

		public void Get()
		{
			_method = "GET";
		}

		public void Url(string url)
		{
			global::System.Net.WebRequest webRequest = global::System.Net.WebRequest.Create(url);
			if (webRequest != null)
			{
				if (!(webRequest is global::System.Net.HttpWebRequest))
				{
					throw new global::System.InvalidCastException();
				}
				_req = webRequest as global::System.Net.HttpWebRequest;
			}
			else
			{
				_req = null;
			}
			global::System.Net.HttpWebRequest httpWebRequest = webRequest as global::System.Net.HttpWebRequest;
		}

		public void Header(string name, string value)
		{
			global::System.Net.HttpWebRequest req = _req;
			if (req != null)
			{
				req.Headers[name] = value;
			}
		}

		public void Add(string name, string value)
		{
			_sdata.Add(global::System.Uri.EscapeDataString(name) + "=" + global::System.Uri.EscapeDataString(value));
		}

		public void Send()
		{
			if (_req != null)
			{
				_dataBytes = ConvertData_();
				_req.Method = _method;
				_req.ContentType = _contentType;
				byte[] dataBytes = _dataBytes;
				_req.ContentLength = dataBytes.Length;
				bool flag = _method == "POST";
				global::System.Net.HttpWebRequest req = _req;
				if (flag)
				{
					req.BeginGetRequestStream(HandleRequest_, _req);
				}
				else
				{
					req.BeginGetResponse(HandleResponse_, _req);
				}
			}
		}

		private byte[] ConvertData_()
		{
			string s = string.Join("&", _sdata.ToArray());
			return global::System.Text.Encoding.UTF8.GetBytes(s);
		}

		private void HandleRequest_(global::System.IAsyncResult asyncRes)
		{
			global::System.Net.HttpWebRequest httpWebRequest = (global::System.Net.HttpWebRequest)asyncRes.AsyncState;
			global::System.IO.Stream stream = httpWebRequest.EndGetRequestStream(asyncRes);
			byte[] dataBytes = _dataBytes;
			stream.Write(dataBytes, 0, dataBytes.Length);
			stream.Close();
			httpWebRequest.BeginGetResponse(HandlePostResponse_, httpWebRequest);
		}

		private void HandleResponse_(global::System.IAsyncResult asyncRes)
		{
			try
			{
				global::System.IO.Stream responseStream = ((global::System.Net.HttpWebResponse)_req.GetResponse()).GetResponseStream();
				global::System.IO.StreamReader streamReader = new global::System.IO.StreamReader(responseStream);
				string resData = streamReader.ReadToEnd();
				responseStream.Close();
				streamReader.Close();
				this.OnResponse?.Invoke(resData);
			}
			catch (global::System.Exception ex)
			{
				if (this.OnError != null)
				{
					global::System.Console.WriteLine(">> {0}", ex);
					this.OnError(ex.Message);
				}
			}
			Reset();
		}

		private void HandlePostResponse_(global::System.IAsyncResult asyncRes)
		{
			object asyncState = asyncRes.AsyncState;
			try
			{
				global::System.IO.Stream responseStream = ((global::System.Net.HttpWebResponse)((global::System.Net.HttpWebRequest)asyncState).EndGetResponse(asyncRes)).GetResponseStream();
				global::System.IO.StreamReader streamReader = new global::System.IO.StreamReader(responseStream);
				string resData = streamReader.ReadToEnd();
				responseStream.Close();
				streamReader.Close();
				this.OnResponse?.Invoke(resData);
			}
			catch (global::System.Exception ex)
			{
				if (this.OnError != null)
				{
					global::System.Console.WriteLine(">> {0}", ex);
					this.OnError(ex.Message);
				}
			}
			Reset();
		}
	}
}
