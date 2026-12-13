using UnityEngine;

namespace FUnit
{
	public class CharacterStencilSorterBehaviour : global::UnityEngine.MonoBehaviour
	{
		private global::UnityEngine.Transform cachedTransform;

		private CharacterStencilSorter sorter;

		public CharacterStencilSorter Sorter
		{
			get
			{
				return sorter;
			}
			set
			{
				sorter = ((value != null) ? value : new CharacterStencilSorter());
			}
		}

		public void ClearEntries()
		{
			sorter?.StencilCollection?.ClearAllStencilCharacters();
		}

		private void Awake()
		{
			if (sorter == null)
			{
				sorter = new CharacterStencilSorter();
			}
			cachedTransform = transform;
		}

		private void OnPreCull()
		{
			sorter.AssignStencilValuesByDistance(cachedTransform);
		}
	}
}
