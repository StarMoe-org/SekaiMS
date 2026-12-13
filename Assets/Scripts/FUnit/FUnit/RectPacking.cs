using System;
using System.Collections.Generic;
using System.Linq;

namespace FUnit
{
	public static class RectPacking
	{
		public class PackResult<T>
		{
			public IntVector2 bounds;

			public readonly global::System.Collections.Generic.List<global::FUnit.RectPacking.IdentifiedRect<T>> packedRects;

			public PackResult(IntVector2 newBounds, global::System.Collections.Generic.IList<global::FUnit.RectPacking.IdentifiedRect<T>> rects)
			{
				bounds = newBounds;
				packedRects = rects.ToList();
			}

			public PackResult(int boundWidth, int boundHeight, global::System.Collections.Generic.IList<global::FUnit.RectPacking.IdentifiedRect<T>> rects)
			{
				IntVector2 intVector = default;
				bounds = new IntVector2(boundWidth, boundHeight);
				packedRects = rects.ToList();
			}
		}

		public struct IntVector2
		{
			public int x;

			public int y;

			public IntVector2(int newX, int newY)
			{
				this.x = newX;
				this.y = newY;
			}

			public static IntVector2 operator +(IntVector2 a, IntVector2 b)
			{
				return new IntVector2
				{
					x = b.x + a.x,
					y = b.y + a.y
				};
			}

			public static IntVector2 operator -(IntVector2 a, IntVector2 b)
			{
				return new IntVector2
				{
					x = a.x - b.x,
					y = a.y - b.y
				};
			}
		}

		public class IntRect
		{
			public IntVector2 position;

			private IntVector2 dimensions;

			public int Width
			{
				get
				{
					return dimensions.x;
				}
				set
				{
					dimensions.x = value;
				}
			}

			public int Height
			{
				get
				{
					return dimensions.y;
				}
				set
				{
					dimensions.y = value;
				}
			}

			public IntRect(int x, int y, int width, int height)
			{
				position = new IntVector2
				{
					x = x,
					y = y
				};
				dimensions = new IntVector2
				{
					x = width,
					y = height
				};
			}
		}

		public class IdentifiedRect<T>
		{
			public readonly T identifier;

			public IntRect rect;

			public int Width => rect.Width;

			public int Height => rect.Height;

			public IntVector2 Position
			{
				get
				{
					return rect.position;
				}
				set
				{
					rect.position = value;
				}
			}

			public IdentifiedRect(T newIdentifier, int width, int height)
			{
				identifier = newIdentifier;
				rect = new IntRect(0, 0, width, height);
			}
		}

		private class Bin<T>
		{
			public readonly IntRect bounds;

			public readonly global::System.Collections.Generic.List<global::FUnit.RectPacking.IdentifiedRect<T>> items;

			public int Width => bounds.Width;

			public int Height => bounds.Height;

			public Bin(int width, int height)
			{
				bounds = new IntRect(0, 0, width, height);
				items = new global::System.Collections.Generic.List<global::FUnit.RectPacking.IdentifiedRect<T>>();
			}
		}

		private class DecreasingHeightComparer<T> : global::System.Collections.Generic.Comparer<global::FUnit.RectPacking.IdentifiedRect<T>>
		{
			public override int Compare(IdentifiedRect<T> x, IdentifiedRect<T> y)
			{
				if (x == null)
				{
					return 0;
				}
				if (y == null)
				{
					return 0;
				}
				int height = y.rect.Height;
				int height2 = x.rect.Height;
				IntRect rect = y.rect;
				int num;
				int num2;
				if (height == height2)
				{
					num = rect.Width;
					num2 = x.rect.Width;
				}
				else
				{
					num = rect.Height;
					num2 = x.rect.Height;
				}
				return num - num2;
			}
		}

		public static PackResult<T> PackRects<T>(global::System.Collections.Generic.IList<global::FUnit.RectPacking.IdentifiedRect<T>> originalRects)
		{
			if (originalRects != null)
			{
				global::System.Collections.Generic.List<global::FUnit.RectPacking.IdentifiedRect<T>> list = originalRects.ToList();
				int num = list.Count;
				if (num > 1)
				{
					list.Sort(new DecreasingHeightComparer<T>());
					int binWidth = list.Select((IdentifiedRect<T> rect) =>
					{
						if (rect == null)
						{
							throw new global::System.NullReferenceException();
						}
						return rect.Width;
					}).Max();
					global::System.Collections.Generic.List<global::FUnit.RectPacking.Bin<T>> binList = PackRectsIntoBins(list, binWidth);
					return new PackResult<T>(ComputePackedBinPositions(binWidth, binList), ComputeFinalRectPositions(num, binList));
				}
				int boundHeight;
				if (num != 0)
				{
					num = list[0].Width;
					boundHeight = list[0].Height;
				}
				else
				{
					boundHeight = 0;
				}
				return new PackResult<T>(num, boundHeight, list);
			}
			return new PackResult<T>(0, 0, new global::System.Collections.Generic.List<global::FUnit.RectPacking.IdentifiedRect<T>>());
		}

		private static global::System.Collections.Generic.List<global::FUnit.RectPacking.IdentifiedRect<T>> PackItemsInStrip<T>(int stripWidth, int stripHeight, global::System.Collections.Generic.List<global::FUnit.RectPacking.IdentifiedRect<T>> rectList)
		{
			int remainingWidth = stripWidth;
			global::System.Collections.Generic.List<global::FUnit.RectPacking.IdentifiedRect<T>> stripRects = new global::System.Collections.Generic.List<global::FUnit.RectPacking.IdentifiedRect<T>>();
			foreach (IdentifiedRect<T> item in rectList.Where((IdentifiedRect<T> rect) =>
			{
				if (rect == null)
				{
					throw new global::System.NullReferenceException();
				}
				return rect.Height <= stripHeight && rect.Width <= remainingWidth;
			}))
			{
				int num = remainingWidth;
				IntVector2 intVector = default;
				item.Position = new IntVector2(stripWidth - num, 0);
				stripRects.Add(item);
				remainingWidth -= item.Width;
			}
			int num2 = rectList.RemoveAll((IdentifiedRect<T> rect) =>
			{
				global::System.Collections.Generic.List<global::FUnit.RectPacking.IdentifiedRect<T>> list = stripRects;
				if (list == null)
				{
					throw new global::System.NullReferenceException();
				}
				return list.Contains(rect);
			});
			return stripRects;
		}

		private static void InsertStripIntoBin<T>(Bin<T> bin, global::System.Collections.Generic.IList<global::FUnit.RectPacking.IdentifiedRect<T>> stripItems, IntVector2 stripPosition)
		{
			foreach (IdentifiedRect<T> stripItem in stripItems)
			{
				stripItem.Position += stripPosition;
				bin.items.Add(stripItem);
			}
		}

		private static global::System.Collections.Generic.List<global::FUnit.RectPacking.IdentifiedRect<T>> ComputeFinalRectPositions<T>(int rectCount, global::System.Collections.Generic.List<global::FUnit.RectPacking.Bin<T>> binList)
		{
			global::System.Collections.Generic.List<global::FUnit.RectPacking.Bin<T>>.Enumerator enumerator = default;
			global::System.Collections.Generic.List<global::FUnit.RectPacking.IdentifiedRect<T>>.Enumerator enumerator2 = default;
			global::System.Collections.Generic.List<global::FUnit.RectPacking.IdentifiedRect<T>> list = new global::System.Collections.Generic.List<global::FUnit.RectPacking.IdentifiedRect<T>>(rectCount);
			foreach (Bin<T> bin in binList)
			{
				foreach (IdentifiedRect<T> item in bin.items)
				{
					item.Position += bin.bounds.position;
					list.Add(item);
				}
			}
			return list;
		}

		private static IntVector2 ComputePackedBinPositions<T>(int binWidth, global::System.Collections.Generic.IReadOnlyCollection<global::FUnit.RectPacking.Bin<T>> binList)
		{
			int count = binList.Count;
			global::System.Collections.Generic.IEnumerator<global::FUnit.RectPacking.Bin<T>> enumerator = binList.GetEnumerator();
			int num = 0;
			int num4;
			int num5;
			int num6;
			try
			{
				while (true)
				{
					int num2 = 0;
					int num3 = 0;
					while (true)
					{
						num4 = 0;
						num5 = 0;
						num6 = 0;
						num4 = num2;
						num5 = num3;
						num6 = num;
						if (!enumerator.MoveNext())
						{
							num4 = num2;
							num5 = num3;
							num6 = num;
							goto end_IL_0029;
						}
						num4 = num2;
						num5 = num3;
						num6 = num;
						Bin<T> current = enumerator.Current;
						num4 = num2;
						num5 = num3;
						num6 = num;
						IntRect bounds = current.bounds;
						IntVector2 intVector = default;
						num4 = num2;
						num5 = num3;
						num6 = num;
						intVector = new IntVector2(num2 * binWidth, num);
						num4 = num2;
						num5 = num3;
						num6 = num;
						bounds.position = intVector;
						IntRect bounds2 = current.bounds;
						num4 = num2;
						num5 = num3;
						num6 = num;
						num4 = num2;
						num5 = num3;
						num6 = num;
						int height = bounds2.Height;
						int num7 = num2 + 1;
						int num8;
						if ((float)global::System.Math.Ceiling((float)global::System.Math.Sqrt((float)count)) == float.PositiveInfinity)
						{
							num8 = int.MinValue;
						}
						else
						{
							float num9 = (float)global::System.Math.Ceiling((float)global::System.Math.Sqrt((float)count));
							num8 = ((num9 == num9) ? ((!(num9 < 2.1474836E+09f)) ? int.MaxValue : ((num9 > -2.1474836E+09f) ? ((int)num9) : int.MinValue)) : 0);
						}
						if (num7 != num8)
						{
							int num10 = num2 + 1;
							num3 = ((num3 <= height) ? height : num3);
							num2 = num10;
							continue;
						}
						num = ((num3 <= height) ? height : num3) + num;
						break;
					}
					continue;
					end_IL_0029:
					break;
				}
			}
			finally
			{
				enumerator?.Dispose();
			}
			IntVector2 result = default;
			int num11;
			if ((float)global::System.Math.Ceiling((float)global::System.Math.Sqrt((float)count)) == float.PositiveInfinity)
			{
				num11 = int.MinValue;
			}
			else
			{
				float num12 = (float)global::System.Math.Ceiling((float)global::System.Math.Sqrt((float)count));
				num11 = ((num12 == num12) ? ((!(num12 < 2.1474836E+09f)) ? int.MaxValue : ((num12 > -2.1474836E+09f) ? ((int)num12) : int.MinValue)) : 0);
			}
			result = new IntVector2(num11 * binWidth, ((num4 != 0) ? num5 : 0) + num6);
			return result;
		}

		private static global::System.Collections.Generic.List<global::FUnit.RectPacking.Bin<T>> PackRectsIntoBins<T>(global::System.Collections.Generic.List<global::FUnit.RectPacking.IdentifiedRect<T>> rectList, int binWidth)
		{
			global::System.Collections.Generic.List<global::FUnit.RectPacking.Bin<T>> list = new global::System.Collections.Generic.List<global::FUnit.RectPacking.Bin<T>>();
			if (rectList.Count >= 1)
			{
				IntVector2 intVector = default;
				do
				{
					Bin<T> bin = new Bin<T>(binWidth, rectList[0].Height);
					int num = bin.Height;
					intVector = new IntVector2(0, 0);
					int width = bin.Width;
					if (rectList.Count >= 1)
					{
						while (rectList[0].Height <= num)
						{
							int height = rectList[0].Height;
							InsertStripIntoBin(bin, PackItemsInStrip(width, height, rectList), intVector);
							if (rectList.Count >= 1)
							{
								int num2 = num - height;
								intVector = new IntVector2
								{
									x = intVector.x,
									y = intVector.y + height
								};
								num = num2;
								continue;
							}
							intVector = new IntVector2
							{
								x = intVector.x,
								y = intVector.y + height
							};
							break;
						}
					}
					list.Add(bin);
				}
				while (rectList.Count > 0);
				return list;
			}
			return list;
		}
	}
}
