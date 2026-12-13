using System;
using ReSekai.Decompiler;
using UnityEngine;

namespace CP.Realtime
{
	public class TransformReceiver
	{
		private global::UnityEngine.Transform _target;

		private SyncTransformData _data;

		private bool _isSyncPosition = true;

		private bool _isSyncRotation = true;

		private bool _isSyncScale;

		private global::UnityEngine.Vector3 _lastSyncPosition;

		private global::UnityEngine.Quaternion _lastSyncRotation;

		private global::UnityEngine.Vector3 _lastSyncScale;

		private global::UnityEngine.Vector3 _lastSyncSpeed;

		private float _lastSyncTurnSpeed;

		private float _lastSyncTime = -1f;

		private float _deltaTime;

		private float _syncInterval;

		public int ViewId
		{
			get
			{
				return _data.viewId;
			}
			set
			{
				_data.viewId = value;
			}
		}

		public float CurrentTime => global::UnityEngine.Time.time;

		public bool SimpleInterpolation { get; set; } = true;

		public bool IsConsiderTeleport { get; set; }

		public float TeleportIfDistanceGreaterThan { get; set; } = 3f;

		public float TeleportIfDeltaTimeGreaterThan { get; set; } = 1f;

		public float RotationInterpolationSpeed { get; set; } = 10f;

		private global::UnityEngine.Vector3 Position
		{
			get
			{
				return _target.position;
			}
			set
			{
				_target.position = value;
			}
		}

		private global::UnityEngine.Vector3 Rotation
		{
			get
			{
				return _target.eulerAngles;
			}
			set
			{
				_target.eulerAngles = value;
			}
		}

		public static TransformReceiver Create(global::UnityEngine.Transform target, int viewId, bool isSyncPosition, bool isSyncRotation, bool isSyncScale, float syncInterval)
		{
			TransformReceiver transformReceiver = new TransformReceiver();
			transformReceiver._target = target;
			transformReceiver._isSyncPosition = isSyncPosition;
			transformReceiver._isSyncRotation = isSyncRotation;
			transformReceiver._isSyncScale = isSyncScale;
			transformReceiver._data.viewId = viewId;
			transformReceiver._data.flags = (isSyncScale ? ((uint)((((!isSyncRotation) ? (isSyncPosition ? 1 : 0) : ((byte)((isSyncPosition ? 1 : 0) & 1) | 2)) & 3) | 4) | ((uint)((!isSyncRotation) ? (isSyncPosition ? 1 : 0) : ((byte)((isSyncPosition ? 1 : 0) & 1) | 2)) >> 3 << 3)) : ((!isSyncRotation) ? (isSyncPosition ? 1u : 0u) : ((uint)((byte)((isSyncPosition ? 1 : 0) & 1) | 2))));
			transformReceiver._lastSyncPosition = target.position;
			transformReceiver._lastSyncRotation = target.rotation;
			transformReceiver._lastSyncScale = target.lossyScale;
			transformReceiver._syncInterval = syncInterval;
			return transformReceiver;
		}

		public void SetSyncInterval(float interval)
		{
			_syncInterval = interval;
		}

		public bool SetSyncData(SyncTransformData data)
		{
			if (_data.viewId == data.viewId)
			{
				_data.flags = data.flags;
				_data.position = data.position;
				_data.rotate = data.rotate;
				_data.scale = data.scale;
				_data.speed.z = data.speed.z;
				_data.turnSpeed = data.turnSpeed;
				_data.speed.x = data.speed.x;
				_data.speed.y = data.speed.y;
				_data.behavior = data.behavior;
				float time = global::UnityEngine.Time.time;
				byte behavior = _data.behavior;
				_lastSyncTime = time;
				float x = _data.position.x;
				float y = _data.position.y;
				float z = _data.position.z;
				float x2 = _data.rotate.x;
				float y2 = _data.rotate.y;
				float z2 = _data.rotate.z;
				float w = _data.rotate.w;
				float x3 = _data.scale.x;
				float y3 = _data.scale.y;
				float z3 = _data.scale.z;
				float x4 = _data.speed.x;
				float y4 = _data.speed.y;
				float z4 = _data.speed.z;
				float turnSpeed = _data.turnSpeed;
				_lastSyncPosition.x = x;
				_lastSyncPosition.y = y;
				_lastSyncPosition.z = z;
				_lastSyncRotation.x = x2;
				_lastSyncRotation.y = y2;
				_lastSyncRotation.z = z2;
				_lastSyncRotation.w = w;
				_lastSyncScale.x = x3;
				_lastSyncScale.y = y3;
				_lastSyncScale.z = z3;
				_lastSyncSpeed.x = x4;
				_lastSyncSpeed.y = y4;
				_lastSyncSpeed.z = z4;
				_lastSyncTurnSpeed = turnSpeed;
				if (behavior == 1)
				{
					global::UnityEngine.Vector3 position = _target.position;
					global::UnityEngine.Transform target = _target;
					target.position = target.position;
					global::UnityEngine.Quaternion rotation = _target.rotation;
					global::UnityEngine.Vector3 position2 = _target.position;
					global::UnityEngine.Transform target2 = _target;
					_lastSyncPosition = position2;
					_lastSyncRotation = target2.rotation;
				}
				return true;
			}
			return false;
		}

		public void UpdateTransform()
		{
			if (_lastSyncTime < 0f)
			{
				return;
			}
			float time = global::UnityEngine.Time.time;
			float lastSyncTime = _lastSyncTime;
			float syncInterval = _syncInterval;
			_deltaTime = time - lastSyncTime;
			if (time - lastSyncTime > syncInterval + 1f)
			{
				float x = _lastSyncSpeed.x;
				float y = _lastSyncSpeed.y;
				float z = _lastSyncSpeed.z;
				float lastSyncTurnSpeed = _lastSyncTurnSpeed;
				_lastSyncSpeed.x = x * 0.9f;
				_lastSyncSpeed.y = y * 0.9f;
				_lastSyncSpeed.z = z * 0.9f;
				_lastSyncTurnSpeed = lastSyncTurnSpeed * 0.9f;
				float x2 = _lastSyncSpeed.x;
				float y2 = _lastSyncSpeed.y;
				float z2 = _lastSyncSpeed.z;
				if ((float)global::System.Math.Sqrt(x2 * x2 + y2 * y2 + z2 * z2) <= 0.01f)
				{
					_lastSyncSpeed = global::UnityEngine.Vector3.zero;
				}
				if (!(_lastSyncTurnSpeed <= 0.01f))
				{
					UpdatePosition();
					UpdateRotation();
					UpdateScale();
					return;
				}
				_lastSyncTurnSpeed = 0f;
			}
			UpdatePosition();
			UpdateRotation();
			UpdateScale();
		}

		private void UpdatePosition()
		{
			if (!_isSyncPosition || _target == null)
			{
				return;
			}
			global::UnityEngine.Vector3 position = _target.position;
			float z = _lastSyncPosition.z;
			float x = _lastSyncPosition.x;
			float y = _lastSyncPosition.y;
			global::UnityEngine.Vector3 extrapolatedPositionOffset = GetExtrapolatedPositionOffset();
			float x2 = _lastSyncSpeed.x;
			float y2 = _lastSyncSpeed.y;
			float z2 = _lastSyncSpeed.z;
			float num4;
			float num3;
			float num5;
			if ((float)global::System.Math.Sqrt(x2 * x2 + y2 * y2 + z2 * z2) == 0f)
			{
				float num = z + extrapolatedPositionOffset.z;
				float num2 = x + extrapolatedPositionOffset.x;
				num3 = y + extrapolatedPositionOffset.y;
				num4 = num2;
				num5 = num;
			}
			else
			{
				float deltaTime = global::UnityEngine.Time.deltaTime;
				float x3 = _lastSyncSpeed.x;
				float y3 = _lastSyncSpeed.y;
				float z3 = _lastSyncSpeed.z;
				if ((z + extrapolatedPositionOffset.z - position.z) * (z + extrapolatedPositionOffset.z - position.z) + ((x + extrapolatedPositionOffset.x - position.x) * (x + extrapolatedPositionOffset.x - position.x) + (y + extrapolatedPositionOffset.y - position.y) * (y + extrapolatedPositionOffset.y - position.y)) == 0f)
				{
					float num6 = z + extrapolatedPositionOffset.z;
					float num7 = x + extrapolatedPositionOffset.x;
					num3 = y + extrapolatedPositionOffset.y;
					num4 = num7;
					num5 = num6;
				}
				else if (deltaTime * (float)global::System.Math.Sqrt(x3 * x3 + y3 * y3 + z3 * z3) >= 0f && (z + extrapolatedPositionOffset.z - position.z) * (z + extrapolatedPositionOffset.z - position.z) + ((x + extrapolatedPositionOffset.x - position.x) * (x + extrapolatedPositionOffset.x - position.x) + (y + extrapolatedPositionOffset.y - position.y) * (y + extrapolatedPositionOffset.y - position.y)) <= deltaTime * (float)global::System.Math.Sqrt(x3 * x3 + y3 * y3 + z3 * z3) * (deltaTime * (float)global::System.Math.Sqrt(x3 * x3 + y3 * y3 + z3 * z3)))
				{
					float num8 = z + extrapolatedPositionOffset.z;
					float num9 = x + extrapolatedPositionOffset.x;
					num3 = y + extrapolatedPositionOffset.y;
					num4 = num9;
					num5 = num8;
				}
				else
				{
					float num10 = position.z + (z + extrapolatedPositionOffset.z - position.z) / (float)global::System.Math.Sqrt((z + extrapolatedPositionOffset.z - position.z) * (z + extrapolatedPositionOffset.z - position.z) + ((x + extrapolatedPositionOffset.x - position.x) * (x + extrapolatedPositionOffset.x - position.x) + (y + extrapolatedPositionOffset.y - position.y) * (y + extrapolatedPositionOffset.y - position.y))) * (deltaTime * (float)global::System.Math.Sqrt(x3 * x3 + y3 * y3 + z3 * z3));
					float num11 = position.x + (x + extrapolatedPositionOffset.x - position.x) / (float)global::System.Math.Sqrt((z + extrapolatedPositionOffset.z - position.z) * (z + extrapolatedPositionOffset.z - position.z) + ((x + extrapolatedPositionOffset.x - position.x) * (x + extrapolatedPositionOffset.x - position.x) + (y + extrapolatedPositionOffset.y - position.y) * (y + extrapolatedPositionOffset.y - position.y))) * (deltaTime * (float)global::System.Math.Sqrt(x3 * x3 + y3 * y3 + z3 * z3));
					num3 = position.y + (y + extrapolatedPositionOffset.y - position.y) / (float)global::System.Math.Sqrt((z + extrapolatedPositionOffset.z - position.z) * (z + extrapolatedPositionOffset.z - position.z) + ((x + extrapolatedPositionOffset.x - position.x) * (x + extrapolatedPositionOffset.x - position.x) + (y + extrapolatedPositionOffset.y - position.y) * (y + extrapolatedPositionOffset.y - position.y))) * (deltaTime * (float)global::System.Math.Sqrt(x3 * x3 + y3 * y3 + z3 * z3));
					num4 = num11;
					num5 = num10;
				}
			}
			if (IsConsiderTeleport)
			{
				float num12 = TeleportIfDistanceGreaterThan;
				float x4 = _lastSyncSpeed.x;
				float y4 = _lastSyncSpeed.y;
				float z4 = _lastSyncSpeed.z;
				float num13 = TeleportIfDeltaTimeGreaterThan;
				float x5 = _lastSyncPosition.x;
				float y5 = _lastSyncPosition.y;
				float z5 = _lastSyncPosition.z;
				if (!((float)global::System.Math.Sqrt((z5 - num5) * (z5 - num5) + ((x5 - num4) * (x5 - num4) + (y5 - num3) * (y5 - num3))) > ((!(num12 > (float)global::System.Math.Sqrt(x4 * x4 + y4 * y4 + z4 * z4) * num13)) ? ((float)global::System.Math.Sqrt(x4 * x4 + y4 * y4 + z4 * z4) * num13) : num12)))
				{
					_target.position = new global::UnityEngine.Vector3
					{
						x = num4,
						y = num3,
						z = num5
					};
					return;
				}
				global::UnityEngine.Debug.LogWarningFormat("テレポート判定による補正処理({0}): {1} --> {2}", _target.name, new global::UnityEngine.Vector3
				{
					x = num4,
					y = num3,
					z = num5
				}, _lastSyncPosition);
				num4 = _lastSyncPosition.x;
				num3 = _lastSyncPosition.y;
				num5 = _lastSyncPosition.z;
				_lastSyncSpeed = default;
				_target.position = new global::UnityEngine.Vector3
				{
					x = num4,
					y = num3,
					z = num5
				};
			}
			else
			{
				_target.position = new global::UnityEngine.Vector3
				{
					x = num4,
					y = num3,
					z = num5
				};
			}
		}

		private void UpdateRotation()
		{
			if (!_isSyncRotation || _target == null)
			{
				return;
			}
			global::UnityEngine.Quaternion rotation = _target.rotation;
			float deltaTime = global::UnityEngine.Time.deltaTime;
			float lastSyncTurnSpeed = _lastSyncTurnSpeed;
			global::UnityEngine.Transform target;
			float w;
			float num2;
			float num3;
			float num4;
			if (deltaTime * lastSyncTurnSpeed == 0f)
			{
				float deltaTime2 = global::UnityEngine.Time.deltaTime;
				float num = RotationInterpolationSpeed;
				global::UnityEngine.Quaternion lastSyncRotation = _lastSyncRotation;
				target = _target;
				global::UnityEngine.Quaternion quaternion = global::UnityEngine.Quaternion.Lerp(rotation, lastSyncRotation, deltaTime2 * num);
				float x = quaternion.x;
				float y = quaternion.y;
				float z = quaternion.z;
				w = quaternion.w;
				num2 = z;
				num3 = y;
				num4 = x;
			}
			else
			{
				num4 = _lastSyncRotation.x;
				global::UnityEngine.Quaternion lastSyncRotation2 = _lastSyncRotation;
				num3 = _lastSyncRotation.y;
				num2 = _lastSyncRotation.z;
				w = _lastSyncRotation.w;
				target = _target;
				float num5 = global::System.Math.Abs(rotation.w * w + (rotation.z * num2 + (rotation.x * num4 + rotation.y * num3)));
				float num6 = 1f;
				float num7 = num5;
				uint num8 = (uint)global::System.BitConverter.SingleToInt32Bits(num7);
				uint num9 = (uint)global::System.BitConverter.SingleToInt32Bits(num6);
				if (!(((num7 == num6) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | num9)) : (((num8 & 0x7FFFFFFF) > 2139095040 && (num8 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : (((num9 & 0x7FFFFFFF) > 2139095040 && (num9 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : (((num8 & 0x7FFFFFFF) > 2139095040) ? (((num9 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num9)) : (((num9 & 0x7FFFFFFF) > 2139095040) ? (((num8 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num8)) : ((!(num7 < num6)) ? num6 : num7)))))) > 0.999999f))
				{
					float num10 = global::System.Math.Abs(rotation.w * w + (rotation.z * num2 + (rotation.x * num4 + rotation.y * num3)));
					float num11 = 1f;
					float num12 = num10;
					uint num13 = (uint)global::System.BitConverter.SingleToInt32Bits(num12);
					uint num14 = (uint)global::System.BitConverter.SingleToInt32Bits(num11);
					float num15 = global::ReSekai.Decompiler.NativeImports.acosf((num12 == num11) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | num14)) : (((num13 & 0x7FFFFFFF) > 2139095040 && (num13 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : (((num14 & 0x7FFFFFFF) > 2139095040 && (num14 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | 0x400000)) : (((num13 & 0x7FFFFFFF) > 2139095040) ? (((num14 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num14)) : (((num14 & 0x7FFFFFFF) > 2139095040) ? (((num13 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num13)) : ((!(num12 < num11)) ? num11 : num12))))));
					if ((num15 + num15) * 57.29578f != 0f)
					{
						global::UnityEngine.Quaternion a = rotation;
						float num16 = deltaTime * lastSyncTurnSpeed / ((num15 + num15) * 57.29578f);
						float num17 = 1f;
						float num18 = num16;
						uint num19 = (uint)global::System.BitConverter.SingleToInt32Bits(num18);
						uint num20 = (uint)global::System.BitConverter.SingleToInt32Bits(num17);
						global::UnityEngine.Quaternion quaternion2 = global::UnityEngine.Quaternion.SlerpUnclamped(a, lastSyncRotation2, (num18 == num17) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | num20)) : (((num19 & 0x7FFFFFFF) > 2139095040 && (num19 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | 0x400000)) : (((num20 & 0x7FFFFFFF) > 2139095040 && (num20 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num20 | 0x400000)) : (((num19 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | 0x400000)) : (((num20 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num20 | 0x400000)) : ((!(num18 < num17)) ? num17 : num18))))));
						float x2 = quaternion2.x;
						float y2 = quaternion2.y;
						float z2 = quaternion2.z;
						w = quaternion2.w;
						num2 = z2;
						num3 = y2;
						num4 = x2;
					}
				}
			}
			target.rotation = new global::UnityEngine.Quaternion
			{
				x = num4,
				y = num3,
				z = num2,
				w = w
			};
		}

		private void UpdateScale()
		{
			if (_isSyncScale)
			{
				_ = _target == null;
			}
		}

		private global::UnityEngine.Vector3 GetExtrapolatedPositionOffset()
		{
			float lastSyncTurnSpeed = _lastSyncTurnSpeed;
			float deltaTime = _deltaTime;
			global::UnityEngine.Quaternion quaternion = global::UnityEngine.Quaternion.Euler(0f, lastSyncTurnSpeed * deltaTime, 0f);
			float deltaTime2 = _deltaTime;
			float x = _lastSyncSpeed.x;
			float y = _lastSyncSpeed.y;
			float z = _lastSyncSpeed.z;
			return quaternion * new global::UnityEngine.Vector3
			{
				x = x * deltaTime2,
				y = y * deltaTime2,
				z = z * deltaTime2
			};
		}

		private static float Magnitude(global::UnityEngine.Vector3 v)
		{
			return (float)global::System.Math.Sqrt(v.z * v.z + (v.x * v.x + v.y * v.y));
		}

		private void UpdateFlags()
		{
			sbyte b = (sbyte)(byte)_data.flags;
			_isSyncPosition = (byte)(sbyte)((byte)b & (byte)1) != (byte)0;
			_isSyncRotation = (byte)(sbyte)((byte)(sbyte)((uint)(byte)b >> (1 & 7)) & (byte)1) != (byte)0;
			_isSyncScale = (byte)(sbyte)((byte)(sbyte)((uint)(byte)b >> (2 & 7)) & (byte)1) != (byte)0;
		}
	}
}
