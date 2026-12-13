using System;
using System.Collections.Generic;
using UnityEngine;

namespace FUnit
{
	public class CharacterStencilSorter
	{
		private const string StencilProperty = "_StencilValue";

		private static int stencilPropertyId;

		private readonly IndexWithDistanceSorter distanceSorter = new IndexWithDistanceSorter();

		private readonly global::System.Collections.Generic.List<global::FUnit.IndexWithDistance> lastSortedItems = new global::System.Collections.Generic.List<global::FUnit.IndexWithDistance>();

		private CharacterStencilCollection characterStencilCollection = new CharacterStencilCollection();

		public CharacterStencilCollection StencilCollection
		{
			get
			{
				return characterStencilCollection;
			}
			set
			{
				characterStencilCollection = ((value != null) ? value : new CharacterStencilCollection());
			}
		}

		public CharacterStencilSorter()
		{
			stencilPropertyId = global::UnityEngine.Shader.PropertyToID("_StencilValue");
		}

		public void AssignStencilValuesByDistance(global::UnityEngine.Transform cameraTransform)
		{
			int entryCount = characterStencilCollection.EntryCount;
			if (entryCount == 0 || characterStencilCollection.PruneDeadItems())
			{
				return;
			}
			ResizeLists(entryCount);
			IndexWithDistanceSorter indexWithDistanceSorter = distanceSorter;
			if (entryCount >= 1)
			{
				global::System.Collections.Generic.List<global::FUnit.IndexWithDistance> unsortedItems = indexWithDistanceSorter.UnsortedItems;
				int num = 0;
				uint num2 = 0u;
				long num3 = 0L;
				while (true)
				{
					global::UnityEngine.Vector3 vector = cameraTransform.InverseTransformPoint(characterStencilCollection.GetHipBone(num).position);
					unsortedItems[num] = new IndexWithDistance
					{
						index = num,
						distance = global::System.BitConverter.Int32BitsToSingle((int)num2 | global::System.BitConverter.SingleToInt32Bits(vector.z))
					};
					if ((uint)entryCount == num3 + 1L)
					{
						break;
					}
					num++;
					num2 = (uint)((ulong)(num3 + 1L) >> 32);
					num3++;
				}
				indexWithDistanceSorter = distanceSorter;
			}
			indexWithDistanceSorter.SortItems();
			IndexWithDistanceSorter indexWithDistanceSorter2 = distanceSorter;
			if (indexWithDistanceSorter2 == null)
			{
				throw new global::System.NullReferenceException();
			}
			if (entryCount < 1)
			{
				return;
			}
			global::System.Collections.Generic.List<global::FUnit.IndexWithDistance> sortedItems = indexWithDistanceSorter2.SortedItems;
			bool flag = false;
			int num4 = 0;
			while (true)
			{
				num4++;
				while (true)
				{
					IndexWithDistance indexWithDistance = sortedItems[num4 + -1];
					IndexWithDistance indexWithDistance2 = lastSortedItems[num4 + -1];
					global::System.Collections.Generic.List<global::FUnit.IndexWithDistance>.Enumerator enumerator;
					int num5;
					if (indexWithDistance.index == indexWithDistance2.index)
					{
						if (0 - entryCount + (num4 + 1) != 1)
						{
							num4++;
							continue;
						}
						if (!flag)
						{
							return;
						}
						enumerator = sortedItems.GetEnumerator();
						num5 = 1;
					}
					else
					{
						lastSortedItems[num4 + -1] = sortedItems[num4 + -1];
						if (0 - entryCount + num4 != 0)
						{
							break;
						}
						enumerator = sortedItems.GetEnumerator();
						num5 = 1;
					}
					try
					{
						while (enumerator.MoveNext())
						{
							IndexWithDistance current = enumerator.Current;
							foreach (global::System.Collections.Generic.List<global::FUnit.RendererWithMaterialIndex> rendererList in characterStencilCollection.GetRendererLists(current.index))
							{
								global::System.Collections.Generic.List<global::FUnit.RendererWithMaterialIndex>.Enumerator enumerator3 = rendererList.GetEnumerator();
								global::System.Exception ex2;
								while (true)
								{
									try
									{
										if (enumerator3.MoveNext())
										{
											global::UnityEngine.Renderer renderer = enumerator3.Current.renderer;
											int materialIndex = enumerator3.Current.materialIndex;
											global::UnityEngine.Material material = renderer.materials[materialIndex];
											if (material.GetInt(stencilPropertyId) != num5)
											{
												material.SetInt(stencilPropertyId, num5);
											}
											continue;
										}
									}
									catch (global::System.Exception ex)
									{
										ex2 = ex;
										break;
									}
									ex2 = null;
									break;
								}
								enumerator3.Dispose();
								if (ex2 != null)
								{
									throw ex2;
								}
								num5++;
							}
						}
						return;
					}
					finally
					{
						enumerator.Dispose();
					}
				}
				flag = true;
			}
		}

		private void ResizeLists(int count)
		{
			distanceSorter.ResizeLists(count);
			global::System.Collections.Generic.List<global::FUnit.IndexWithDistance> list = lastSortedItems;
			if (list.Count == count)
			{
				return;
			}
			list.Clear();
			list.Capacity = count;
			if (count < 1)
			{
				return;
			}
			int num = count;
			while (true)
			{
				lastSortedItems.Add(new IndexWithDistance
				{
					index = -1
				});
				if (num == 1)
				{
					break;
				}
				num += -1;
			}
		}
	}
}
