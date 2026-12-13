using System;
using System.Collections;
using CP;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class RankExpTrackingBullet : ManagedEffect
	{
		[global::UnityEngine.SerializeField]
		private float _maxSpeed = 10f;

		[global::UnityEngine.SerializeField]
		private float _timeLength = 1.5f;

		[global::UnityEngine.SerializeField]
		private float _rotateSpeedMax = 350f;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.AnimationCurve _curve;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.AnimationCurve _curveRot;

		private float _activeTime;

		private float _speed = 4f;

		public override void Emit(EffectModel model)
		{
			transform.position = model.Position;
			global::UnityEngine.Vector3 position = transform.position;
			float num = UnityEngine.Random.Range(0f, 0.25f);
			global::UnityEngine.Vector3 position2 = model.Transform.position;
			float x = model.Offset.x;
			float y = model.Offset.y;
			float z = model.Offset.z;
			float z2;
			float y2;
			float x2;
			if ((float)global::System.Math.Sqrt((position.z + 0f - (position2.z + z)) * (position.z + 0f - (position2.z + z)) + ((position.x + 0f - (position2.x + x)) * (position.x + 0f - (position2.x + x)) + (position.y + (num + 0.15f) - (position2.y + y)) * (position.y + (num + 0.15f) - (position2.y + y)))) > 1E-05f)
			{
				float num2 = (position.x + 0f - (position2.x + x)) / (float)global::System.Math.Sqrt((position.z + 0f - (position2.z + z)) * (position.z + 0f - (position2.z + z)) + ((position.x + 0f - (position2.x + x)) * (position.x + 0f - (position2.x + x)) + (position.y + (num + 0.15f) - (position2.y + y)) * (position.y + (num + 0.15f) - (position2.y + y))));
				float num3 = (position.y + (num + 0.15f) - (position2.y + y)) / (float)global::System.Math.Sqrt((position.z + 0f - (position2.z + z)) * (position.z + 0f - (position2.z + z)) + ((position.x + 0f - (position2.x + x)) * (position.x + 0f - (position2.x + x)) + (position.y + (num + 0.15f) - (position2.y + y)) * (position.y + (num + 0.15f) - (position2.y + y))));
				z2 = (position.z + 0f - (position2.z + z)) / (float)global::System.Math.Sqrt((position.z + 0f - (position2.z + z)) * (position.z + 0f - (position2.z + z)) + ((position.x + 0f - (position2.x + x)) * (position.x + 0f - (position2.x + x)) + (position.y + (num + 0.15f) - (position2.y + y)) * (position.y + (num + 0.15f) - (position2.y + y))));
				y2 = num3;
				x2 = num2;
			}
			else
			{
				x2 = global::UnityEngine.Vector3.zero.x;
				y2 = global::UnityEngine.Vector3.zero.y;
				z2 = global::UnityEngine.Vector3.zero.z;
			}
			global::UnityEngine.Vector3 vector = global::UnityEngine.Quaternion.LookRotation(new global::UnityEngine.Vector3
			{
				x = x2,
				y = y2,
				z = z2
			}).eulerAngles;
			global::UnityEngine.Vector3 vector2 = vector;
			float num4 = UnityEngine.Random.Range(15f, 75f);
			int val = model.Val;
			transform.rotation = global::UnityEngine.Quaternion.Euler(vector2.x, ((val & 1) != 0) ? (-(vector2.y + num4)) : (vector2.y + num4), vector2.z);
			_activeTime = 0f;
			Play(model);
		}

		private void Update()
		{
			if (!IsActive)
			{
				return;
			}
			if (Model.Transform != null)
			{
				global::UnityEngine.AnimationCurve curveRot = _curveRot;
				float activeTime = _activeTime;
				float timeLength = _timeLength;
				float num = activeTime / timeLength;
				float num2 = 1f;
				float num3 = num;
				uint num4 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
				uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num2);
				float num6 = curveRot.Evaluate((num3 == num2) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | num5)) : (((num4 & 0x7FFFFFFF) > 2139095040 && (num4 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : ((!(num3 < num2)) ? num2 : num3))))));
				global::UnityEngine.Transform transform = Model.Transform;
				float rotateSpeedMax = _rotateSpeedMax;
				global::UnityEngine.Vector3 position = transform.position;
				EffectModel model = Model;
				float x = model.Offset.x;
				float y = model.Offset.y;
				float z = model.Offset.z;
				global::UnityEngine.Vector3 position2 = base.transform.position;
				float z2;
				float y2;
				float x2;
				if ((float)global::System.Math.Sqrt((position.z + z - position2.z) * (position.z + z - position2.z) + ((position.x + x - position2.x) * (position.x + x - position2.x) + (position.y + y - position2.y) * (position.y + y - position2.y))) > 1E-05f)
				{
					float num7 = (position.x + x - position2.x) / (float)global::System.Math.Sqrt((position.z + z - position2.z) * (position.z + z - position2.z) + ((position.x + x - position2.x) * (position.x + x - position2.x) + (position.y + y - position2.y) * (position.y + y - position2.y)));
					float num8 = (position.y + y - position2.y) / (float)global::System.Math.Sqrt((position.z + z - position2.z) * (position.z + z - position2.z) + ((position.x + x - position2.x) * (position.x + x - position2.x) + (position.y + y - position2.y) * (position.y + y - position2.y)));
					z2 = (position.z + z - position2.z) / (float)global::System.Math.Sqrt((position.z + z - position2.z) * (position.z + z - position2.z) + ((position.x + x - position2.x) * (position.x + x - position2.x) + (position.y + y - position2.y) * (position.y + y - position2.y)));
					y2 = num8;
					x2 = num7;
				}
				else
				{
					x2 = global::UnityEngine.Vector3.zero.x;
					y2 = global::UnityEngine.Vector3.zero.y;
					z2 = global::UnityEngine.Vector3.zero.z;
				}
				global::UnityEngine.Vector3 forward = global::UnityEngine.Vector3.RotateTowards(base.transform.forward, new global::UnityEngine.Vector3
				{
					x = x2,
					y = y2,
					z = z2
				}, num6 * rotateSpeedMax * ((float)3.141592653589793 / 180f) * global::UnityEngine.Time.deltaTime, 0f);
				base.transform.rotation = global::UnityEngine.Quaternion.LookRotation(forward);
				global::UnityEngine.AnimationCurve curve = _curve;
				float num9 = activeTime / timeLength;
				float num10 = 1f;
				float num11 = num9;
				uint num12 = (uint)global::System.BitConverter.SingleToInt32Bits(num11);
				uint num13 = (uint)global::System.BitConverter.SingleToInt32Bits(num10);
				_speed = curve.Evaluate((num11 == num10) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | num13)) : (((num12 & 0x7FFFFFFF) > 2139095040 && (num12 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : (((num13 & 0x7FFFFFFF) > 2139095040 && (num13 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : (((num12 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : (((num13 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : ((!(num11 < num10)) ? num10 : num11)))))) * _maxSpeed;
				global::UnityEngine.Transform transform2 = base.transform;
				float speed = _speed;
				float x3 = global::UnityEngine.Vector3.forward.x;
				float y3 = global::UnityEngine.Vector3.forward.y;
				float z3 = global::UnityEngine.Vector3.forward.z;
				float deltaTime = global::UnityEngine.Time.deltaTime;
				transform2.Translate(new global::UnityEngine.Vector3
				{
					x = x3 * speed * deltaTime,
					y = y3 * speed * deltaTime,
					z = z3 * speed * deltaTime
				});
				if (!(_activeTime >= 0.5f))
				{
					_activeTime += global::UnityEngine.Time.deltaTime;
					return;
				}
				global::UnityEngine.Vector3 position3 = Model.Transform.position;
				EffectModel model2 = Model;
				float x4 = model2.Offset.x;
				float y4 = model2.Offset.y;
				float z4 = model2.Offset.z;
				global::UnityEngine.Vector3 position4 = base.transform.position;
				if (!((position3.z + z4 - position4.z) * (position3.z + z4 - position4.z) + ((position3.x + x4 - position4.x) * (position3.x + x4 - position4.x) + (position3.y + y4 - position4.y) * (position3.y + y4 - position4.y)) <= 0.5f) && !(_activeTime >= 1.5f))
				{
					_activeTime += global::UnityEngine.Time.deltaTime;
					return;
				}
				Stop();
				global::System.Collections.IEnumerator enumerator = global::CP.SystemUtility.DelayCall(this, () =>
				{
					Finish();
				}, 0.25f);
				_activeTime += global::UnityEngine.Time.deltaTime;
			}
			else
			{
				_activeTime += global::UnityEngine.Time.deltaTime;
			}
		}
	}
}
