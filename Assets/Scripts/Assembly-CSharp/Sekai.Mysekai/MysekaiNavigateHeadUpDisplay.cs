using System;
using CP;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class MysekaiNavigateHeadUpDisplay : HeadUpDisplayBase, global::System.IDisposable
	{
		public enum ContentViewType
		{
			Character,
			Other
		}

		private const float ICON_SCALE_MIN_DISTANCE = 45f;

		private const float ICON_SCALE_DISTANCE_RANGE = 200f;

		private const float ICON_MIN_SCALE = 0.6f;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.CanvasGroup _canvasGroup;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject insideContent;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage insideIconImage;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform scaleTransform;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject outsideContent;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage outsideIconImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage outsideTriangleImage;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.AnimationCurve boundAnimationCurve;

		private global::UnityEngine.Vector2 _clippingArea;

		private global::UnityEngine.Vector3 _prevPosition = global::UnityEngine.Vector3.zero;

		private float _animationTimer;

		public global::UnityEngine.Transform TargetTransform { get; private set; }

		public ContentViewType ViewType { get; private set; }

		public global::Sekai.MysekaiSiteType SiteType { get; private set; }

		public void Initialize(global::UnityEngine.Transform targetTransform, float offsetY, global::UnityEngine.Vector2 clippingArea, ContentViewType viewType, global::Sekai.MysekaiSiteType siteType)
		{
			ViewType = viewType;
			SiteType = siteType;
			SetUp(targetTransform, clippingArea);
			_offset.y = offsetY;
		}

		public void Initialize(global::UnityEngine.Transform targetTransform, global::UnityEngine.Vector3 offset, global::UnityEngine.Vector2 clippingArea, ContentViewType viewType, global::Sekai.MysekaiSiteType siteType)
		{
			ViewType = viewType;
			SiteType = siteType;
			SetUp(targetTransform, clippingArea);
			_offset = offset;
		}

		public void SetSiteType(global::Sekai.MysekaiSiteType siteType)
		{
			SiteType = siteType;
		}

		public void SetVisible(bool visible)
		{
			if (!(_canvasGroup == null))
			{
				_canvasGroup.alpha = ((!visible) ? 0f : 1f);
			}
		}

		private void SetUp(global::UnityEngine.Transform targetTransform, global::UnityEngine.Vector2 clippingArea)
		{
			_clippingArea = clippingArea;
			TargetTransform = targetTransform.transform;
			if (scaleTransform != null)
			{
				switch (ViewType)
				{
				case ContentViewType.Character:
				{
					global::UnityEngine.Transform transform = scaleTransform;
					float x = 0.6f;
					float y = 0.6f;
					float z = 1f;
					transform.localScale = new global::UnityEngine.Vector3
					{
						x = x,
						y = y,
						z = z
					};
					break;
				}
				case ContentViewType.Other:
				{
					global::UnityEngine.Transform transform = scaleTransform;
					float y = global::UnityEngine.Vector3.one.y;
					float z = global::UnityEngine.Vector3.one.z;
					float x = global::UnityEngine.Vector3.one.x;
					transform.localScale = new global::UnityEngine.Vector3
					{
						x = x,
						y = y,
						z = z
					};
					break;
				}
				}
			}
			SetVisible(visible: true);
			Setup();
			_transform = insideContent.transform;
		}

		public void SetupUid(MysekaiUniqueID uid)
		{
			UId = uid;
		}

		private bool IsClipped()
		{
			global::UnityEngine.Vector2 sizeDelta = insideIconImage.rectTransform.sizeDelta;
			global::UnityEngine.Transform transform = _transform;
			float x = _clippingArea.x;
			float y = _clippingArea.y;
			float z = _screenPoint.z;
			global::UnityEngine.Vector3 localPosition = transform.localPosition;
			if (z < 0f)
			{
				_transform.localPosition = new global::UnityEngine.Vector3
				{
					x = ((localPosition.x >= 0f) ? (x * 0.5f) : (-(x * 0.5f))),
					y = ((localPosition.y >= 0f) ? (x * 0.5f) : (-(x * 0.5f))),
					z = localPosition.z
				};
				return true;
			}
			if (localPosition.x < -(x * 0.5f) - sizeDelta.x * 0.5f)
			{
				return true;
			}
			if (_transform.localPosition.x > x * 0.5f + sizeDelta.x * 0.5f)
			{
				return true;
			}
			if (_transform.localPosition.y > y * 0.5f)
			{
				return true;
			}
			return _transform.localPosition.y < -(y * 0.5f) - sizeDelta.y;
		}

		private void AdjustOutsideContent()
		{
			global::UnityEngine.Transform transform = _transform.transform;
			global::UnityEngine.RectTransform rectTransform;
			if (transform is not null)
			{
				rectTransform = transform as global::UnityEngine.RectTransform;
			}
			else
			{
				if (true)
				{
					throw new global::System.NullReferenceException();
				}
				rectTransform = null;
			}
			float x = _clippingArea.x;
			float y = _clippingArea.y;
			global::UnityEngine.Vector2 anchoredPosition = rectTransform.anchoredPosition;
			global::UnityEngine.Vector2 anchoredPosition2 = rectTransform.anchoredPosition;
			global::UnityEngine.Vector2 sizeDelta = insideIconImage.rectTransform.sizeDelta;
			float x2;
			float x3;
			if (!(((anchoredPosition.x < -(x * 0.5f)) ? (-(x * 0.5f)) : ((!(anchoredPosition.x > x * 0.5f)) ? anchoredPosition.x : (x * 0.5f))) <= -(x * 0.5f)))
			{
				if (!(((anchoredPosition.x < -(x * 0.5f)) ? (-(x * 0.5f)) : ((!(anchoredPosition.x > x * 0.5f)) ? anchoredPosition.x : (x * 0.5f))) >= x * 0.5f))
				{
					float num = ((anchoredPosition.x < -(x * 0.5f)) ? (-(x * 0.5f)) : ((!(anchoredPosition.x > x * 0.5f)) ? anchoredPosition.x : (x * 0.5f)));
					x2 = ((anchoredPosition.x < -(x * 0.5f)) ? (-(x * 0.5f)) : ((!(anchoredPosition.x > x * 0.5f)) ? anchoredPosition.x : (x * 0.5f)));
					x3 = num;
				}
				else
				{
					global::UnityEngine.Vector2 sizeDelta2 = outsideIconImage.rectTransform.sizeDelta;
					global::UnityEngine.RectTransform rectTransform2 = outsideTriangleImage.rectTransform;
					float num2 = ((anchoredPosition.x < -(x * 0.5f)) ? (-(x * 0.5f)) : ((!(anchoredPosition.x > x * 0.5f)) ? anchoredPosition.x : (x * 0.5f))) + -16f;
					x2 = ((anchoredPosition.x < -(x * 0.5f)) ? (-(x * 0.5f)) : ((!(anchoredPosition.x > x * 0.5f)) ? anchoredPosition.x : (x * 0.5f))) + -16f - (sizeDelta2.x * 0.5f + 16f);
					x3 = num2;
					float z = 90f;
					rectTransform2.eulerAngles = new global::UnityEngine.Vector3
					{
						z = z
					};
				}
			}
			else
			{
				global::UnityEngine.Vector2 sizeDelta3 = outsideIconImage.rectTransform.sizeDelta;
				global::UnityEngine.RectTransform rectTransform2 = outsideTriangleImage.rectTransform;
				float num3 = ((anchoredPosition.x < -(x * 0.5f)) ? (-(x * 0.5f)) : ((!(anchoredPosition.x > x * 0.5f)) ? anchoredPosition.x : (x * 0.5f))) + 16f;
				x2 = ((anchoredPosition.x < -(x * 0.5f)) ? (-(x * 0.5f)) : ((!(anchoredPosition.x > x * 0.5f)) ? anchoredPosition.x : (x * 0.5f))) + 16f + (sizeDelta3.x * 0.5f + 16f);
				x3 = num3;
				float z = 270f;
				rectTransform2.eulerAngles = new global::UnityEngine.Vector3
				{
					z = z
				};
			}
			float y2;
			float y3;
			if (!(((anchoredPosition2.y + sizeDelta.y * 0.5f < -(y * 0.5f)) ? (-(y * 0.5f)) : ((!(anchoredPosition2.y + sizeDelta.y * 0.5f > y * 0.5f)) ? (anchoredPosition2.y + sizeDelta.y * 0.5f) : (y * 0.5f))) <= -(y * 0.5f)))
			{
				if (!(((anchoredPosition2.y + sizeDelta.y * 0.5f < -(y * 0.5f)) ? (-(y * 0.5f)) : ((!(anchoredPosition2.y + sizeDelta.y * 0.5f > y * 0.5f)) ? (anchoredPosition2.y + sizeDelta.y * 0.5f) : (y * 0.5f))) >= y * 0.5f))
				{
					float num4 = ((anchoredPosition2.y + sizeDelta.y * 0.5f < -(y * 0.5f)) ? (-(y * 0.5f)) : ((!(anchoredPosition2.y + sizeDelta.y * 0.5f > y * 0.5f)) ? (anchoredPosition2.y + sizeDelta.y * 0.5f) : (y * 0.5f)));
					y2 = ((anchoredPosition2.y + sizeDelta.y * 0.5f < -(y * 0.5f)) ? (-(y * 0.5f)) : ((!(anchoredPosition2.y + sizeDelta.y * 0.5f > y * 0.5f)) ? (anchoredPosition2.y + sizeDelta.y * 0.5f) : (y * 0.5f)));
					y3 = num4;
				}
				else
				{
					global::UnityEngine.Vector2 sizeDelta4 = outsideIconImage.rectTransform.sizeDelta;
					global::Sekai.UI.CustomImage customImage = outsideTriangleImage;
					if (!(((anchoredPosition.x < -(x * 0.5f)) ? (-(x * 0.5f)) : ((!(anchoredPosition.x > x * 0.5f)) ? anchoredPosition.x : (x * 0.5f))) <= -(x * 0.5f)))
					{
						global::UnityEngine.RectTransform rectTransform3 = customImage.rectTransform;
						if (!(((anchoredPosition.x < -(x * 0.5f)) ? (-(x * 0.5f)) : ((!(anchoredPosition.x > x * 0.5f)) ? anchoredPosition.x : (x * 0.5f))) >= x * 0.5f))
						{
							float num5 = ((anchoredPosition2.y + sizeDelta.y * 0.5f < -(y * 0.5f)) ? (-(y * 0.5f)) : ((!(anchoredPosition2.y + sizeDelta.y * 0.5f > y * 0.5f)) ? (anchoredPosition2.y + sizeDelta.y * 0.5f) : (y * 0.5f))) + -16f;
							y2 = ((anchoredPosition2.y + sizeDelta.y * 0.5f < -(y * 0.5f)) ? (-(y * 0.5f)) : ((!(anchoredPosition2.y + sizeDelta.y * 0.5f > y * 0.5f)) ? (anchoredPosition2.y + sizeDelta.y * 0.5f) : (y * 0.5f))) + -16f + sizeDelta4.y * -0.5f;
							y3 = num5;
							float z2 = 180f;
							rectTransform3.eulerAngles = new global::UnityEngine.Vector3
							{
								z = z2
							};
						}
						else
						{
							float num6 = ((anchoredPosition2.y + sizeDelta.y * 0.5f < -(y * 0.5f)) ? (-(y * 0.5f)) : ((!(anchoredPosition2.y + sizeDelta.y * 0.5f > y * 0.5f)) ? (anchoredPosition2.y + sizeDelta.y * 0.5f) : (y * 0.5f))) + -16f;
							y2 = ((anchoredPosition2.y + sizeDelta.y * 0.5f < -(y * 0.5f)) ? (-(y * 0.5f)) : ((!(anchoredPosition2.y + sizeDelta.y * 0.5f > y * 0.5f)) ? (anchoredPosition2.y + sizeDelta.y * 0.5f) : (y * 0.5f))) + -16f + sizeDelta4.y * -0.5f;
							y3 = num6;
							float z2 = 135f;
							rectTransform3.eulerAngles = new global::UnityEngine.Vector3
							{
								z = z2
							};
						}
					}
					else
					{
						global::UnityEngine.RectTransform rectTransform3 = customImage.rectTransform;
						float num7 = ((anchoredPosition2.y + sizeDelta.y * 0.5f < -(y * 0.5f)) ? (-(y * 0.5f)) : ((!(anchoredPosition2.y + sizeDelta.y * 0.5f > y * 0.5f)) ? (anchoredPosition2.y + sizeDelta.y * 0.5f) : (y * 0.5f))) + -16f;
						y2 = ((anchoredPosition2.y + sizeDelta.y * 0.5f < -(y * 0.5f)) ? (-(y * 0.5f)) : ((!(anchoredPosition2.y + sizeDelta.y * 0.5f > y * 0.5f)) ? (anchoredPosition2.y + sizeDelta.y * 0.5f) : (y * 0.5f))) + -16f + sizeDelta4.y * -0.5f;
						y3 = num7;
						float z2 = 225f;
						rectTransform3.eulerAngles = new global::UnityEngine.Vector3
						{
							z = z2
						};
					}
				}
			}
			else
			{
				global::UnityEngine.Vector2 sizeDelta5 = outsideIconImage.rectTransform.sizeDelta;
				global::Sekai.UI.CustomImage customImage2 = outsideTriangleImage;
				if (!(((anchoredPosition.x < -(x * 0.5f)) ? (-(x * 0.5f)) : ((!(anchoredPosition.x > x * 0.5f)) ? anchoredPosition.x : (x * 0.5f))) <= -(x * 0.5f)))
				{
					global::UnityEngine.RectTransform rectTransform3 = customImage2.rectTransform;
					if (!(((anchoredPosition.x < -(x * 0.5f)) ? (-(x * 0.5f)) : ((!(anchoredPosition.x > x * 0.5f)) ? anchoredPosition.x : (x * 0.5f))) >= x * 0.5f))
					{
						float num8 = ((anchoredPosition2.y + sizeDelta.y * 0.5f < -(y * 0.5f)) ? (-(y * 0.5f)) : ((!(anchoredPosition2.y + sizeDelta.y * 0.5f > y * 0.5f)) ? (anchoredPosition2.y + sizeDelta.y * 0.5f) : (y * 0.5f))) + 16f;
						y2 = ((anchoredPosition2.y + sizeDelta.y * 0.5f < -(y * 0.5f)) ? (-(y * 0.5f)) : ((!(anchoredPosition2.y + sizeDelta.y * 0.5f > y * 0.5f)) ? (anchoredPosition2.y + sizeDelta.y * 0.5f) : (y * 0.5f))) + 16f + (sizeDelta5.y * 0.5f + 16f);
						y3 = num8;
						float z2 = 0f;
						rectTransform3.eulerAngles = new global::UnityEngine.Vector3
						{
							z = z2
						};
					}
					else
					{
						float num9 = ((anchoredPosition2.y + sizeDelta.y * 0.5f < -(y * 0.5f)) ? (-(y * 0.5f)) : ((!(anchoredPosition2.y + sizeDelta.y * 0.5f > y * 0.5f)) ? (anchoredPosition2.y + sizeDelta.y * 0.5f) : (y * 0.5f))) + 16f;
						y2 = ((anchoredPosition2.y + sizeDelta.y * 0.5f < -(y * 0.5f)) ? (-(y * 0.5f)) : ((!(anchoredPosition2.y + sizeDelta.y * 0.5f > y * 0.5f)) ? (anchoredPosition2.y + sizeDelta.y * 0.5f) : (y * 0.5f))) + 16f + (sizeDelta5.y * 0.5f + 16f);
						y3 = num9;
						float z2 = 45f;
						rectTransform3.eulerAngles = new global::UnityEngine.Vector3
						{
							z = z2
						};
					}
				}
				else
				{
					global::UnityEngine.RectTransform rectTransform3 = customImage2.rectTransform;
					float num10 = ((anchoredPosition2.y + sizeDelta.y * 0.5f < -(y * 0.5f)) ? (-(y * 0.5f)) : ((!(anchoredPosition2.y + sizeDelta.y * 0.5f > y * 0.5f)) ? (anchoredPosition2.y + sizeDelta.y * 0.5f) : (y * 0.5f))) + 16f;
					y2 = ((anchoredPosition2.y + sizeDelta.y * 0.5f < -(y * 0.5f)) ? (-(y * 0.5f)) : ((!(anchoredPosition2.y + sizeDelta.y * 0.5f > y * 0.5f)) ? (anchoredPosition2.y + sizeDelta.y * 0.5f) : (y * 0.5f))) + 16f + (sizeDelta5.y * 0.5f + 16f);
					y3 = num10;
					float z2 = 315f;
					rectTransform3.eulerAngles = new global::UnityEngine.Vector3
					{
						z = z2
					};
				}
			}
			outsideTriangleImage.rectTransform.anchoredPosition = new global::UnityEngine.Vector2
			{
				x = x3,
				y = y3
			};
			outsideIconImage.rectTransform.anchoredPosition = new global::UnityEngine.Vector2
			{
				x = x2,
				y = y2
			};
		}

		private void AdjustInsideContent()
		{
			if (!global::CP.GameObjectUtility.IsNull(fieldCamera))
			{
				global::UnityEngine.Vector3 position = TargetTransform.position;
				global::UnityEngine.Vector3 position2 = fieldCamera.transform.position;
				global::UnityEngine.Transform transform = insideContent.transform;
				global::UnityEngine.Vector3 localScale = default;
				float num6;
				if (!((position.z - position2.z) * (position.z - position2.z) + ((position.x - position2.x) * (position.x - position2.x) + (position.y - position2.y) * (position.y - position2.y)) < 45f))
				{
					float num = (position.z - position2.z) * (position.z - position2.z) + ((position.x - position2.x) * (position.x - position2.x) + (position.y - position2.y) * (position.y - position2.y));
					float num2 = 245f;
					float num3 = num;
					uint num4 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
					uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num2);
					num6 = (((num3 == num2) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | num5)) : (((num4 & 0x7FFFFFFF) > 2139095040 && (num4 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : ((!(num3 < num2)) ? num2 : num3)))))) + -45f) / -200f + 1f;
				}
				else
				{
					num6 = 1f;
				}
				float num7 = 0.6f;
				float num8 = num6;
				uint num9 = (uint)global::System.BitConverter.SingleToInt32Bits(num8);
				uint num10 = (uint)global::System.BitConverter.SingleToInt32Bits(num7);
				localScale.x = ((num8 == num7) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 & num10)) : (((num9 & 0x7FFFFFFF) > 2139095040 && (num9 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040 && (num10 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num9 & 0x7FFFFFFF) > 2139095040) ? (((num10 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num10)) : (((num10 & 0x7FFFFFFF) > 2139095040) ? (((num9 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num9)) : ((!(num8 > num7)) ? num7 : num8))))));
				float num16;
				if (!((position.z - position2.z) * (position.z - position2.z) + ((position.x - position2.x) * (position.x - position2.x) + (position.y - position2.y) * (position.y - position2.y)) < 45f))
				{
					float num11 = (position.z - position2.z) * (position.z - position2.z) + ((position.x - position2.x) * (position.x - position2.x) + (position.y - position2.y) * (position.y - position2.y));
					float num12 = 245f;
					float num13 = num11;
					uint num14 = (uint)global::System.BitConverter.SingleToInt32Bits(num13);
					uint num15 = (uint)global::System.BitConverter.SingleToInt32Bits(num12);
					num16 = (((num13 == num12) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | num15)) : (((num14 & 0x7FFFFFFF) > 2139095040 && (num14 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | 0x400000)) : (((num15 & 0x7FFFFFFF) > 2139095040 && (num15 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | 0x400000)) : (((num14 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | 0x400000)) : (((num15 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | 0x400000)) : ((!(num13 < num12)) ? num12 : num13)))))) + -45f) / -200f + 1f;
				}
				else
				{
					num16 = 1f;
				}
				float num17 = 0.6f;
				float num18 = num16;
				uint num19 = (uint)global::System.BitConverter.SingleToInt32Bits(num18);
				uint num20 = (uint)global::System.BitConverter.SingleToInt32Bits(num17);
				localScale.y = ((num18 == num17) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 & num20)) : (((num19 & 0x7FFFFFFF) > 2139095040 && (num19 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | 0x400000)) : (((num20 & 0x7FFFFFFF) > 2139095040 && (num20 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num20 | 0x400000)) : (((num19 & 0x7FFFFFFF) > 2139095040) ? (((num20 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num20)) : (((num20 & 0x7FFFFFFF) > 2139095040) ? (((num19 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num20 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num19)) : ((!(num18 > num17)) ? num17 : num18))))));
				localScale.z = 1f;
				transform.localScale = localScale;
			}
		}

		private void InsideContentAnimation()
		{
			float animationTimer = _animationTimer;
			float deltaTime = global::UnityEngine.Time.deltaTime;
			_animationTimer = animationTimer + deltaTime;
			if (animationTimer + deltaTime >= 2f)
			{
				float val = 0f;
				global::DG.Tweening.Core.TweenerCore<float, float, global::DG.Tweening.Plugins.Options.FloatOptions> tweenerCore = global::DG.Tweening.DOTween.To(() => val, (float x) =>
				{
					MysekaiNavigateHeadUpDisplay mysekaiNavigateHeadUpDisplay = this;
					val = x;
					float y = mysekaiNavigateHeadUpDisplay.boundAnimationCurve.Evaluate(x);
					insideIconImage.rectTransform.localScale = new global::UnityEngine.Vector3
					{
						x = 1f,
						y = y,
						z = 1f
					};
				}, 1f, 0.5f);
				_animationTimer = 0f;
			}
		}

		private void Update()
		{
			if (!global::CP.GameObjectUtility.IsNull(TargetTransform))
			{
				UpdatePosition(TargetTransform.position);
				bool flag = IsClipped();
				global::UnityEngine.GameObject gameObject = insideContent;
				if (flag)
				{
					gameObject.SetActive(value: false);
					outsideContent.SetActive(value: true);
					AdjustOutsideContent();
				}
				else
				{
					gameObject.SetActive(value: true);
					outsideContent.SetActive(value: false);
					AdjustInsideContent();
					InsideContentAnimation();
				}
			}
		}

		public void Dispose()
		{
			UnityEngine.Object.Destroy(gameObject);
		}

		public void SetFollowTarget(global::UnityEngine.Transform target)
		{
			TargetTransform = target;
		}
	}
}
