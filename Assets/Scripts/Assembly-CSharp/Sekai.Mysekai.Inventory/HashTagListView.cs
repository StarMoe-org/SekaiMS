using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai.Inventory
{
	public class HashTagListView : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.FlowLayoutGroup _hashTagLayoutGroup;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UIPartsHashTag _hashTagPrefab;

		private global::System.Collections.Generic.List<global::Sekai.UI.UIPartsHashTag> _hashTagList = new global::System.Collections.Generic.List<global::Sekai.UI.UIPartsHashTag>();

		private global::System.Threading.CancellationTokenSource cts;

		private global::Sekai.UI.SeType _seType = global::Sekai.UI.SeType.MysekaiSelect;

		public async global::Cysharp.Threading.Tasks.UniTask Setup(global::Sekai.UI.UIPartsHashTagViewModel[] viewModels)
		{
			cts = new global::System.Threading.CancellationTokenSource();
			global::Sekai.UI.UIPartsHashTagViewModel[] array = viewModels;
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				int num3 = array.Length;
				if (num >= num3)
				{
					break;
				}
				if ((uint)num >= (uint)num3)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				int count = _hashTagList.Count;
				global::Sekai.UI.UIPartsHashTagViewModel viewModel = array[(nint)num];
				if (num >= count)
				{
					global::Sekai.UI.UIPartsHashTag item = UnityEngine.Object.Instantiate(_hashTagPrefab, _hashTagLayoutGroup.transform);
					_hashTagList.Add(item);
				}
				global::Sekai.UI.UIPartsHashTag uIPartsHashTag = _hashTagList[num2];
				uIPartsHashTag.Setup(viewModel);
				uIPartsHashTag.Hide();
				array = viewModels;
				num++;
				num2++;
			}
			await global::Cysharp.Threading.Tasks.UniTask.DelayFrame(1, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, cts.Token);
			if (_hashTagList.Any())
			{
				foreach (global::Sekai.UI.UIPartsHashTag hashTag in _hashTagList)
				{
					cts?.Token.ThrowIfCancellationRequested();
					hashTag.Show();
					hashTag.SetSE(_seType);
				}
			}
			cts?.Token.ThrowIfCancellationRequested();
			_hashTagLayoutGroup.ForceUpdateLayoutImmediately();
		}

		public void SetSEType(global::Sekai.UI.SeType seType)
		{
			_seType = seType;
		}

		private void OnDestroy()
		{
			global::System.Threading.CancellationTokenSource cancellationTokenSource = cts;
			if (cancellationTokenSource != null && !cancellationTokenSource.IsCancellationRequested)
			{
				cts.Cancel();
			}
		}
	}
}
