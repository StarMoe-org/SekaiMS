using System;
using CP;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;

namespace Sekai.Mysekai
{
	public sealed class FixtureAttentionHeadUpDisplay : HeadUpDisplayBase
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.CanvasGroup _canvasGroup;

		private global::UnityEngine.GameObject _followTarget;

		private global::Sekai.MysekaiSiteType _locatedSiteType;

		private bool IsEnableDisplay
		{
			get
			{
				if (global::CP.GameObjectUtility.IsNull(_followTarget))
				{
					return false;
				}
				return _followTarget.activeInHierarchy;
			}
		}

		public void Setup(MysekaiUniqueID uid)
		{
			Setup();
			FixtureController fixture = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetFixture(uid);
			if (fixture != null)
			{
				UId = uid;
				_followTarget = fixture.ViewObject;
				float height = fixture.Height;
				_offset.y = height;
				_locatedSiteType = fixture._model.LocatedSiteType;
				Show();
				return;
			}
			Hide();
			throw new global::System.ArgumentNullException($"対象の家具が存在しません. uid:{uid}");
		}

		public void SetupView(global::Sekai.MysekaiSiteType siteType)
		{
			if (_locatedSiteType == siteType)
			{
				Show();
			}
			else
			{
				Hide();
			}
		}

		public void Refresh()
		{
			if (IsEnableDisplay)
			{
				UpdatePosition(_followTarget.transform.position);
			}
		}

		public override void UpdatePosition(global::UnityEngine.Vector3 followTargetPosition)
		{
			if (global::CP.GameObjectUtility.IsNull(fieldCamera) || global::CP.GameObjectUtility.IsNull(uiCamera))
			{
				return;
			}
			base.transform.localPosition = GetTargetPosition(followTargetPosition);
			int height = global::UnityEngine.Screen.height;
			global::UnityEngine.Vector3 vector = fieldCamera.WorldToScreenPoint(followTargetPosition);
			global::UnityEngine.Transform transform;
			float x;
			float y;
			float z;
			if (!(vector.y >= (float)height * 0.5f))
			{
				transform = base.transform;
				x = global::UnityEngine.Vector3.one.x;
				y = global::UnityEngine.Vector3.one.y;
				z = global::UnityEngine.Vector3.one.z;
			}
			else
			{
				transform = base.transform;
				float y2 = global::UnityEngine.Vector3.one.y;
				float z2 = global::UnityEngine.Vector3.one.z;
				float x2 = global::UnityEngine.Vector3.one.x;
				float num6;
				if (!(((float)height - vector.y) / ((float)height * 0.5f) < 0f))
				{
					float num = ((float)height - vector.y) / ((float)height * 0.5f);
					float num2 = 1f;
					float num3 = num;
					uint num4 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
					uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num2);
					num6 = ((num3 == num2) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | num5)) : (((num4 & 0x7FFFFFFF) > 2139095040 && (num4 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : ((!(num3 < num2)) ? num2 : num3)))))) * 0.5f + 0.5f;
				}
				else
				{
					num6 = 0.5f;
				}
				float num7 = num6 * x2;
				float num13;
				if (!(((float)height - vector.y) / ((float)height * 0.5f) < 0f))
				{
					float num8 = ((float)height - vector.y) / ((float)height * 0.5f);
					float num9 = 1f;
					float num10 = num8;
					uint num11 = (uint)global::System.BitConverter.SingleToInt32Bits(num10);
					uint num12 = (uint)global::System.BitConverter.SingleToInt32Bits(num9);
					num13 = ((num10 == num9) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | num12)) : (((num11 & 0x7FFFFFFF) > 2139095040 && (num11 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num12 & 0x7FFFFFFF) > 2139095040 && (num12 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num12 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : ((!(num10 < num9)) ? num9 : num10)))))) * 0.5f + 0.5f;
				}
				else
				{
					num13 = 0.5f;
				}
				float num14 = num13 * y2;
				float num20;
				if (!(((float)height - vector.y) / ((float)height * 0.5f) < 0f))
				{
					float num15 = ((float)height - vector.y) / ((float)height * 0.5f);
					float num16 = 1f;
					float num17 = num15;
					uint num18 = (uint)global::System.BitConverter.SingleToInt32Bits(num17);
					uint num19 = (uint)global::System.BitConverter.SingleToInt32Bits(num16);
					num20 = ((num17 == num16) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | num19)) : (((num18 & 0x7FFFFFFF) > 2139095040 && (num18 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : (((num19 & 0x7FFFFFFF) > 2139095040 && (num19 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | 0x400000)) : (((num18 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : (((num19 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | 0x400000)) : ((!(num17 < num16)) ? num16 : num17)))))) * 0.5f + 0.5f;
				}
				else
				{
					num20 = 0.5f;
				}
				z = num20 * z2;
				y = num14;
				x = num7;
			}
			transform.localScale = new global::UnityEngine.Vector3
			{
				x = x,
				y = y,
				z = z
			};
		}

		private global::UnityEngine.Vector3 GetTargetPosition(global::UnityEngine.Vector3 followTargetPosition)
		{
			global::UnityEngine.Transform parent = GetComponent<global::UnityEngine.RectTransform>().parent;
			global::UnityEngine.Camera camera = fieldCamera;
			float y = _offset.y;
			global::UnityEngine.Vector3 vector = camera.WorldToScreenPoint(new global::UnityEngine.Vector3
			{
				x = followTargetPosition.x,
				y = followTargetPosition.y + y,
				z = followTargetPosition.z
			});
			global::UnityEngine.Camera cam = uiCamera;
			if (parent is not null && !(parent is global::UnityEngine.RectTransform))
			{
				throw new global::System.InvalidCastException();
			}
			bool flag = global::UnityEngine.RectTransformUtility.ScreenPointToLocalPointInRectangle(parent as global::UnityEngine.RectTransform, new global::UnityEngine.Vector2
			{
				x = vector.x,
				y = vector.y
			}, cam, out var localPoint);
			return new global::UnityEngine.Vector3
			{
				x = localPoint.x,
				y = localPoint.y
			};
		}

		public async global::Cysharp.Threading.Tasks.UniTask ShowAsync()
		{
			await _canvasGroup.DOFade(1f, 0.2f).ToAwaiter();
		}

		public async global::Cysharp.Threading.Tasks.UniTask HideAsync()
		{
			await _canvasGroup.DOFade(0f, 0.2f).ToAwaiter();
		}
	}
}
