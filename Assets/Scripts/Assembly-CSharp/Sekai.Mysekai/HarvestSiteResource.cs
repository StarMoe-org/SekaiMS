using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Sekai.ApiData;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class HarvestSiteResource
	{
		[StructLayout((LayoutKind)3)]
		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private struct _003CPreloadPrefab_003Ed__8 : global::System.Runtime.CompilerServices.IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public global::Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public global::System.Threading.CancellationToken ct;

			public string siteAssetBundleName;

			public string resourceName;

			public HarvestSiteResource _003C_003E4__this;

			public int siteId;

			internal global::System.Threading.CancellationTokenSource _003CcancellationTokenSource_003E5__2;

			internal global::Cysharp.Threading.Tasks.UniTask<global::UnityEngine.GameObject>.Awaiter _003C_003Eu__1;

			public void MoveNext()
			{
				int num3;
				try
				{
					int num = _003C_003E1__state;
					HarvestSiteResource harvestSiteResource = _003C_003E4__this;
					int num2;
					if (num != 0)
					{
						_003CcancellationTokenSource_003E5__2 = global::System.Threading.CancellationTokenSource.CreateLinkedTokenSource(ct, new global::Cysharp.Threading.Tasks.TimeoutController().Timeout(global::System.TimeSpan.FromSeconds(10.0)));
						num2 = num;
					}
					else
					{
						num2 = 0;
					}
					bool flag = default;
					global::System.Exception ex2;
					try
					{
						global::Cysharp.Threading.Tasks.UniTask<global::UnityEngine.GameObject>.Awaiter awaiter;
						if (num2 == 0)
						{
							awaiter = _003C_003Eu__1;
							_003C_003Eu__1 = default;
							_003C_003E1__state = -1;
							flag = true;
						}
						else
						{
							global::System.Threading.CancellationTokenSource cancellationTokenSource = _003CcancellationTokenSource_003E5__2;
							flag = (uint)num >> 31 != 0;
							string bundleName = siteAssetBundleName;
							string text = resourceName;
							flag = (uint)num >> 31 != 0;
							global::System.Threading.CancellationToken token = cancellationTokenSource.Token;
							flag = (uint)num >> 31 != 0;
							global::Cysharp.Threading.Tasks.UniTask<global::UnityEngine.GameObject> task = global::Sekai.AssetBundleUtility.LoadOrDownloadAsset_Old<global::UnityEngine.GameObject>(bundleName, text, disposeAssetBundle: false, token);
							flag = (uint)num >> 31 != 0;
							if (task.Status != global::Cysharp.Threading.Tasks.UniTaskStatus.Pending)
							{
								global::Cysharp.Threading.Tasks.UniTask<global::UnityEngine.GameObject>.Awaiter awaiter2 = new global::Cysharp.Threading.Tasks.UniTask<global::UnityEngine.GameObject>.Awaiter(in task);
								flag = (uint)num >> 31 != 0;
								awaiter = awaiter2;
								goto IL_0304;
							}
							_003C_003E1__state = 0;
							_003C_003Eu__1 = new global::Cysharp.Threading.Tasks.UniTask<global::UnityEngine.GameObject>.Awaiter(in task);
							flag = false;
							global::Cysharp.Threading.Tasks.UniTask<global::UnityEngine.GameObject>.Awaiter awaiter3 = new global::Cysharp.Threading.Tasks.UniTask<global::UnityEngine.GameObject>.Awaiter(in task);
							flag = false;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter3, ref this);
							goto end_IL_00f0;
						}
						IL_0304:
						harvestSiteResource.SitePrefab = awaiter.GetResult();
						ex2 = null;
						num3 = 8;
						goto IL_049c;
						end_IL_00f0:;
					}
					catch (global::System.Exception exception)
					{
						try
						{
							global::CP.LogUtility.LogError($"Prefabの事前ロードでタイムアウトしました。 siteId={siteId}, assetBundleName={siteAssetBundleName}, resourceName={resourceName}");
							global::CP.LogUtility.LogException(exception);
						}
						catch (global::System.Exception ex)
						{
							ex2 = ex;
							num3 = 0;
							goto IL_049c;
						}
						ex2 = null;
						num3 = 8;
						goto IL_049c;
					}
					flag = false;
					ex2 = null;
					num3 = 5;
					IL_049c:
					try
					{
						if (flag && harvestSiteResource.SitePrefab == null)
						{
							global::CP.LogUtility.LogError($"HarvestSiteの土台オブジェクトがロードできませんでした siteId={siteId}, assetBundleName={siteAssetBundleName}, resourceName={resourceName}");
						}
						if (ex2 != null)
						{
							throw ex2;
						}
						if ((num3 | 8) == 8)
						{
							num3 = 9;
							goto IL_06e5;
						}
					}
					finally
					{
						if (flag)
						{
							((global::System.IDisposable)_003CcancellationTokenSource_003E5__2)?.Dispose();
						}
					}
				}
				catch (global::System.Exception exception2)
				{
					_003C_003E1__state = -2;
					_003CcancellationTokenSource_003E5__2 = null;
					_003C_003Et__builder.SetException(exception2);
					return;
				}
				if (num3 != 9)
				{
					return;
				}
				IL_06e5:
				_003C_003E1__state = -2;
				_003CcancellationTokenSource_003E5__2 = null;
				_003C_003Et__builder.SetResult();
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			public void SetStateMachine(global::System.Runtime.CompilerServices.IAsyncStateMachine stateMachine)
			{
				_003C_003Et__builder.SetStateMachine(stateMachine);
			}
		}

		private const float TIMEOUT_TIME = 10f;

		public readonly int SiteId;

		public global::UnityEngine.GameObject SitePrefab { get; private set; }

		public HarvestSiteResource(int siteId)
		{
			SiteId = siteId;
		}

		public async global::Cysharp.Threading.Tasks.UniTask Load(global::System.Threading.CancellationToken ct)
		{
			global::Sekai.ApiData.MasterMysekaiSite masterMysekaiSite = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiSite(SiteId);
			if (masterMysekaiSite != null)
			{
				string assetbundleName = masterMysekaiSite.assetbundleName;
				await PreloadPrefab(SiteId, "mysekai/site/field/" + assetbundleName, assetbundleName, ct);
			}
		}

		[global::System.Runtime.CompilerServices.AsyncStateMachineAttribute(typeof(_003CPreloadPrefab_003Ed__8))]
		private global::Cysharp.Threading.Tasks.UniTask PreloadPrefab(int siteId, string siteAssetBundleName, string resourceName, global::System.Threading.CancellationToken ct)
		{
			_003CPreloadPrefab_003Ed__8 obj = new _003CPreloadPrefab_003Ed__8
			{
				_003C_003E1__state = -1,
				ct = ct,
				siteAssetBundleName = siteAssetBundleName,
				resourceName = resourceName,
				_003C_003E4__this = this,
				siteId = siteId
			};
			obj.MoveNext();
			return ((global::Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder)obj._003C_003Et__builder).Task;
		}
	}
}
