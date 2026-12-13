using System;
using System.Linq;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Honor
{
	public sealed class UIPartsLiveMasterHonorLevel : global::UnityEngine.MonoBehaviour
	{
		private const int MAX_STAR_COUNT = 10;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage _scrollImage;

		

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage[] _enableStarImages = global::System.Array.Empty<global::Sekai.UI.CustomImage>();

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage[] _disableStarImages = global::System.Array.Empty<global::Sekai.UI.CustomImage>();

		public void SetActive(bool value)
		{
			gameObject.SetActive(value);
		}

		public void Initialize()
		{
			gameObject.SetActive(value: false);
			_scrollImage.gameObject.SetActive(value: false);
			
			_enableStarImages.ForEach((global::Sekai.UI.CustomImage x, int _) =>
			{
				x.gameObject.SetActive(value: false);
			});
			_disableStarImages.ForEach((global::Sekai.UI.CustomImage x, int _) =>
			{
				x.gameObject.SetActive(value: false);
			});
			
		}

		public void Setup(uint honorLevel, int clearCount, global::Sekai.HonorSlot slotType, bool emitLusterEffect = true)
		{
			SetClearCount(honorLevel, clearCount, slotType);
			_scrollImage.gameObject.SetActive(value: true);
			gameObject.SetActive(value: true);
		}

		public void SetScrollTexture(global::UnityEngine.Texture texture)
		{
			_scrollImage.texture = texture;
		}

		public void SetColor(global::UnityEngine.Color color)
		{
			global::UnityEngine.Color color2 = color;
			_scrollImage.color = color;
			
			_enableStarImages.ForEach((global::Sekai.UI.CustomImage x, int _) =>
			{
				x.color = color2;
			});
			_disableStarImages.ForEach((global::Sekai.UI.CustomImage x, int _) =>
			{
				x.color = color2;
			});
		}

		private void SetClearCount(uint honorLevel, int clearCount, global::Sekai.HonorSlot slotType)
		{
			
			global::UnityEngine.Vector2[] array = new global::UnityEngine.Vector2[10];
			int num = array.Length;
			array[0] = new global::UnityEngine.Vector2
			{
				x = 16f,
				y = 22f
			};
			if (num == 1)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[1] = new global::UnityEngine.Vector2
			{
				x = 13f,
				y = 22f
			};
			array[2] = new global::UnityEngine.Vector2
			{
				x = 16f,
				y = 22f
			};
			if (num == 3)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[3] = new global::UnityEngine.Vector2
			{
				x = 16f,
				y = 22f
			};
			array[4] = new global::UnityEngine.Vector2
			{
				x = 16f,
				y = 22f
			};
			if (num == 5)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[5] = new global::UnityEngine.Vector2
			{
				x = 16f,
				y = 22f
			};
			array[6] = new global::UnityEngine.Vector2
			{
				x = 16f,
				y = 22f
			};
			if (num == 7)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[7] = new global::UnityEngine.Vector2
			{
				x = 16f,
				y = 22f
			};
			array[8] = new global::UnityEngine.Vector2
			{
				x = 16f,
				y = 22f
			};
			if (num == 9)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[9] = new global::UnityEngine.Vector2
			{
				x = 16f,
				y = 22f
			};
			
			UpdateStarImages(honorLevel, slotType);
		}

		private void UpdateStarImages(uint honorLevel, global::Sekai.HonorSlot slotType)
		{
			global::Sekai.UI.CustomImage[] disableStarImages = _disableStarImages;
			if (slotType == global::Sekai.HonorSlot.main)
			{
				disableStarImages.ForEach((global::Sekai.UI.CustomImage x, int _) =>
				{
					x.gameObject.SetActive(value: true);
				});
				global::Sekai.UI.CustomImage[] enableStarImages;
				int starCount;
				if ((((uint)((int)honorLevel * -858993459) >> 1) | ((honorLevel & 1) << 31)) > 429496729)
				{
					enableStarImages = _enableStarImages;
					int num;
					if ((float)honorLevel - (float)global::System.Math.Floor((float)honorLevel / 10f) * 10f == float.PositiveInfinity)
					{
						num = int.MinValue;
					}
					else
					{
						float num2 = (float)honorLevel - (float)global::System.Math.Floor((float)honorLevel / 10f) * 10f;
						num = ((num2 == num2) ? ((!(num2 < 2.1474836E+09f)) ? int.MaxValue : ((num2 > -2.1474836E+09f) ? ((int)num2) : int.MinValue)) : 0);
					}
					starCount = num;
				}
				else
				{
					enableStarImages = _enableStarImages;
					starCount = 10;
				}
				UpdateStarImagesInternal(enableStarImages, starCount);
			}
			else
			{
				disableStarImages.ForEach((global::Sekai.UI.CustomImage x, int _) =>
				{
					x.gameObject.SetActive(value: false);
				});
				_enableStarImages.ForEach((global::Sekai.UI.CustomImage x, int _) =>
				{
					x.gameObject.SetActive(value: false);
				});
			}
			static void UpdateStarImagesInternal(global::Sekai.UI.CustomImage[] source, int num3)
			{
				foreach (var item in source.Select((global::Sekai.UI.CustomImage x, int i) =>
				{
					(global::Sekai.UI.CustomImage, int) tuple = default;
					return (value: x, index: i);
				}))
				{
					item.value.gameObject.SetActive(item.index + 1 <= num3);
				}
			}
		}
	}
}
