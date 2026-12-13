using System;
using System.Collections.Generic;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai
{
	public sealed class MysekaiFixtureSearchSelectedTag : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomScrollRect _scrollRect;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _selectedTagParent;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UIPartsHashTag _selectedTagPrefab;

		private global::System.Collections.Generic.List<global::Sekai.UI.UIPartsHashTag> _selectedTags = new global::System.Collections.Generic.List<global::Sekai.UI.UIPartsHashTag>();

		public void Init()
		{
			_scrollRect.SetLayoutVertical();
		}

		public void UpdateTags(global::Sekai.UI.UIPartsHashTagViewModel[] viewModels)
		{
			if (viewModels.Length >= 1)
			{
				long num = 0L;
				while (true)
				{
					if ((uint)num >= (uint)viewModels.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					global::Sekai.UI.UIPartsHashTagViewModel viewModel = viewModels[(nint)num];
					if (!_selectedTags.Any((global::Sekai.UI.UIPartsHashTag x) =>
					{
						global::Sekai.UI.UIPartsHashTagViewModel viewModel2 = x.ViewModel;
						global::Sekai.UI.UIPartsHashTagViewModel uIPartsHashTagViewModel = viewModel;
						return viewModel2.TagId == uIPartsHashTagViewModel.TagId;
					}))
					{
						global::Sekai.UI.UIPartsHashTag uIPartsHashTag = UnityEngine.Object.Instantiate(_selectedTagPrefab, _selectedTagParent.transform);
						uIPartsHashTag.Setup(viewModel);
						_selectedTags.Add(uIPartsHashTag);
					}
					if (num + 1L >= viewModels.Length)
					{
						break;
					}
					num++;
				}
			}
			int count = _selectedTags.Count;
			if (count + -1 < 0)
			{
				return;
			}
			int num2 = count + -1;
			while (true)
			{
				global::Sekai.UI.UIPartsHashTag tag = _selectedTags[num2];
				if (!viewModels.Any((global::Sekai.UI.UIPartsHashTagViewModel x) =>
				{
					global::Sekai.UI.UIPartsHashTagViewModel viewModel2 = tag.ViewModel;
					return x.TagId == viewModel2.TagId;
				}))
				{
					UnityEngine.Object.Destroy(tag.gameObject);
					bool flag = _selectedTags.Remove(tag);
				}
				if (num2 + -1 < 0)
				{
					break;
				}
				num2 += -1;
			}
		}

		public void Clear()
		{
			foreach (global::Sekai.UI.UIPartsHashTag selectedTag in _selectedTags)
			{
				UnityEngine.Object.Destroy(selectedTag.gameObject);
			}
			global::System.Collections.Generic.List<global::Sekai.UI.UIPartsHashTag> selectedTags = _selectedTags;
			int count = selectedTags.Count;
			selectedTags.Clear();
		}
	}
}
