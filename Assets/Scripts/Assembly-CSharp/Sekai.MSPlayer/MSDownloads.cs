using System;
using System.Collections.Generic;
using System.Linq;
using Cysharp.Threading.Tasks;
using ReSekai;
using D = ReSekai.ReSekaiDownloads;

namespace Sekai.MSPlayer
{
	/// <summary>What SekaiMS downloads ahead (<see cref="ReSekaiDownloads"/>): everything MySEKAI needs, one item.</summary>
	public static class MSDownloads
	{
		public const string All = "all";

		public static D.Item Item() => new D.Item { kind = All, key = "mysekai", title = "MYSEKAI 全部资源", note = "家具、场景、角色和界面" };

		/// <summary>Without the files the servers refused for this manifest (MSCdn.LoadRefused).</summary>
		public static UniTask<List<string>> List(IEnumerable<string> names) => UniTask.FromResult(names.Where(n => !ReSekaiSync.Refused.Contains(n)).ToList());

		public static D.Item Make(string kind, string key) => kind == All ? Item() : null;
	}
}
