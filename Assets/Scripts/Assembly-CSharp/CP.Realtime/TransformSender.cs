using System;
using ReSekai.Decompiler;
using Sekai;
using UnityEngine;

namespace CP.Realtime
{
	public class TransformSender
	{
		public const float POSITION_THRESHOLD_DEFAULT = 9.9E-05f;

		public const float ROTAITION_THRESHOLD_DEFAULT = 1f;

		public const int SKIP_DURATION_THRESHOLD_DEFAULT = 2000;

		private global::UnityEngine.Transform _target;

		private SyncTransformData _data;

		private bool _isSyncScale;

		private global::UnityEngine.Vector3 _lastSyncPosition;

		private global::UnityEngine.Quaternion _lastSyncRotation;

		private global::UnityEngine.Vector3 _lastSyncScale;

		private bool _lastChanged;

		public float PositionThreshold { get; set; } = 9.9E-05f;

		public float RotationThreshold { get; set; } = 1f;

		public int SkipDurationThreshold { get; set; } = 2000;

		private bool _isSyncPosition = true;

		private bool _isSyncRotation = true;

		private float _lastSyncTime = -1f;

		private long _lastChangedTimestamp = -1L;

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

		public byte[] Buffer { get; } = new byte[1300];

		public static TransformSender Create(global::UnityEngine.Transform target, int viewId, bool isSyncPosition, bool isSyncRotation, bool isSyncScale)
		{
			TransformSender transformSender = new TransformSender();
			transformSender._target = target;
			transformSender._isSyncPosition = isSyncPosition;
			transformSender._isSyncRotation = isSyncRotation;
			transformSender._isSyncScale = isSyncScale;
			transformSender._data.viewId = viewId;
			transformSender._data.flags = (isSyncScale ? ((uint)((((!isSyncRotation) ? (isSyncPosition ? 1 : 0) : ((byte)((isSyncPosition ? 1 : 0) & 1) | 2)) & 3) | 4) | ((uint)((!isSyncRotation) ? (isSyncPosition ? 1 : 0) : ((byte)((isSyncPosition ? 1 : 0) & 1) | 2)) >> 3 << 3)) : ((!isSyncRotation) ? (isSyncPosition ? 1u : 0u) : ((uint)((byte)((isSyncPosition ? 1 : 0) & 1) | 2))));
			transformSender._lastSyncPosition = target.position;
			transformSender._lastSyncRotation = target.rotation;
			return transformSender;
		}

		public int GetSyncData()
		{
			if (UpdateSyncData())
			{
				return global::CP.MessagePackSerializerEx.Serialize(buffer: Buffer, obj: _data);
			}
			return 0;
		}

		public void SetBehavihor(byte type)
		{
			_data.behavior = type;
		}

		private bool UpdateSyncData()
		{
			long currentTimestamp = global::Sekai.TimeUtility.GetCurrentTimestamp();
			if (_lastChanged = IsChanged())
			{
				_lastChangedTimestamp = currentTimestamp;
			}
			else if (currentTimestamp - _lastChangedTimestamp >= SkipDurationThreshold)
			{
				return false;
			}
			if (_data.behavior != 1)
			{
				float time = global::UnityEngine.Time.time;
				float lastSyncTime = _lastSyncTime;
				if (lastSyncTime != -1f && _lastChanged)
				{
					if (time - lastSyncTime > 0f)
					{
						global::UnityEngine.Vector3 position = _target.position;
						float x = _lastSyncPosition.x;
						float y = _lastSyncPosition.y;
						float z = _lastSyncPosition.z;
						global::UnityEngine.Transform target = _target;
						_data.speed = new Vec3D
						{
							x = (position.x - x) / (time - lastSyncTime),
							y = (position.y - y) / (time - lastSyncTime),
							z = (position.z - z) / (time - lastSyncTime)
						};
						global::UnityEngine.Quaternion rotation = target.rotation;
						float x2 = _lastSyncRotation.x;
						float y2 = _lastSyncRotation.y;
						float z2 = _lastSyncRotation.z;
						float w = _lastSyncRotation.w;
						float num = global::System.Math.Abs(rotation.w * w + (rotation.z * z2 + (rotation.x * x2 + rotation.y * y2)));
						float num2 = 1f;
						float num3 = num;
						uint num4 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
						uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num2);
						float num6;
						if (((num3 == num2) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | num5)) : (((num4 & 0x7FFFFFFF) > 2139095040 && (num4 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040) ? (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num5)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? (((num4 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num4)) : ((!(num3 < num2)) ? num2 : num3)))))) > 0.999999f)
						{
							num6 = 0f;
						}
						else
						{
							float num7 = global::System.Math.Abs(rotation.w * w + (rotation.z * z2 + (rotation.x * x2 + rotation.y * y2)));
							float num8 = 1f;
							float num9 = num7;
							uint num10 = (uint)global::System.BitConverter.SingleToInt32Bits(num9);
							uint num11 = (uint)global::System.BitConverter.SingleToInt32Bits(num8);
							float num12 = global::ReSekai.Decompiler.NativeImports.acosf((num9 == num8) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | num11)) : (((num10 & 0x7FFFFFFF) > 2139095040 && (num10 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040 && (num11 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040) ? (((num11 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num11)) : (((num11 & 0x7FFFFFFF) > 2139095040) ? (((num10 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num10)) : ((!(num9 < num8)) ? num8 : num9))))));
							num6 = (num12 + num12) * 57.29578f;
						}
						_data.turnSpeed = num6 / (time - lastSyncTime);
					}
					goto IL_068b;
				}
			}
			_data.speed.x = 0f;
			_data.speed.y = 0f;
			_data.speed.z = 0f;
			_data.turnSpeed = 0f;
			IL_068b:
			float time2 = global::UnityEngine.Time.time;
			global::UnityEngine.Transform target2 = _target;
			_lastSyncTime = time2;
			global::UnityEngine.Vector3 position2 = target2.position;
			global::UnityEngine.Transform target3 = _target;
			_lastSyncPosition = position2;
			global::UnityEngine.Quaternion rotation2 = target3.rotation;
			global::UnityEngine.Transform target4 = _target;
			_lastSyncRotation = rotation2;
			global::UnityEngine.Vector3 lossyScale = target4.lossyScale;
			float x3 = _lastSyncPosition.x;
			float y3 = _lastSyncPosition.y;
			float z3 = _lastSyncPosition.z;
			float x4 = _lastSyncRotation.x;
			float y4 = _lastSyncRotation.y;
			float z4 = _lastSyncRotation.z;
			float w2 = _lastSyncRotation.w;
			_lastSyncScale = lossyScale;
			_data.scale.y = lossyScale.y;
			_data.scale.z = lossyScale.z;
			_data.position.x = x3;
			_data.position.y = y3;
			_data.position.z = z3;
			_data.rotate.x = x4;
			_data.rotate.y = y4;
			_data.rotate.z = z4;
			_data.rotate.w = w2;
			_data.scale.x = lossyScale.x;
			return true;
		}

		private static global::UnityEngine.Vector3 DeltaAngle(global::UnityEngine.Vector3 current, global::UnityEngine.Vector3 target)
		{
			global::UnityEngine.Vector3 result = default;
			float num6;
			if (!(target.x - current.x + (float)global::System.Math.Floor((target.x - current.x) / 360f) * -360f < 0f))
			{
				float num = target.x - current.x + (float)global::System.Math.Floor((target.x - current.x) / 360f) * -360f;
				float num2 = 360f;
				float num3 = num;
				uint num4 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
				uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num2);
				num6 = ((num3 == num2) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | num5)) : (((num4 & 0x7FFFFFFF) > 2139095040 && (num4 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : ((!(num3 < num2)) ? num2 : num3))))));
			}
			else
			{
				num6 = 0f;
			}
			float x;
			if (num6 > 180f)
			{
				float num12;
				if (!(target.x - current.x + (float)global::System.Math.Floor((target.x - current.x) / 360f) * -360f < 0f))
				{
					float num7 = target.x - current.x + (float)global::System.Math.Floor((target.x - current.x) / 360f) * -360f;
					float num8 = 360f;
					float num9 = num7;
					uint num10 = (uint)global::System.BitConverter.SingleToInt32Bits(num9);
					uint num11 = (uint)global::System.BitConverter.SingleToInt32Bits(num8);
					num12 = ((num9 == num8) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | num11)) : (((num10 & 0x7FFFFFFF) > 2139095040 && (num10 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040 && (num11 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : ((!(num9 < num8)) ? num8 : num9))))));
				}
				else
				{
					num12 = 0f;
				}
				x = num12 + -360f;
			}
			else if (!(target.x - current.x + (float)global::System.Math.Floor((target.x - current.x) / 360f) * -360f < 0f))
			{
				float num13 = target.x - current.x + (float)global::System.Math.Floor((target.x - current.x) / 360f) * -360f;
				float num14 = 360f;
				float num15 = num13;
				uint num16 = (uint)global::System.BitConverter.SingleToInt32Bits(num15);
				uint num17 = (uint)global::System.BitConverter.SingleToInt32Bits(num14);
				x = ((num15 == num14) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | num17)) : (((num16 & 0x7FFFFFFF) > 2139095040 && (num16 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | 0x400000)) : (((num17 & 0x7FFFFFFF) > 2139095040 && (num17 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 | 0x400000)) : (((num16 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | 0x400000)) : (((num17 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 | 0x400000)) : ((!(num15 < num14)) ? num14 : num15))))));
			}
			else
			{
				x = 0f;
			}
			result.x = x;
			float num23;
			if (!(target.y - current.y + (float)global::System.Math.Floor((target.y - current.y) / 360f) * -360f < 0f))
			{
				float num18 = target.y - current.y + (float)global::System.Math.Floor((target.y - current.y) / 360f) * -360f;
				float num19 = 360f;
				float num20 = num18;
				uint num21 = (uint)global::System.BitConverter.SingleToInt32Bits(num20);
				uint num22 = (uint)global::System.BitConverter.SingleToInt32Bits(num19);
				num23 = ((num20 == num19) ? global::System.BitConverter.Int32BitsToSingle((int)(num21 | num22)) : (((num21 & 0x7FFFFFFF) > 2139095040 && (num21 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num21 | 0x400000)) : (((num22 & 0x7FFFFFFF) > 2139095040 && (num22 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num22 | 0x400000)) : (((num21 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num21 | 0x400000)) : (((num22 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num22 | 0x400000)) : ((!(num20 < num19)) ? num19 : num20))))));
			}
			else
			{
				num23 = 0f;
			}
			float y;
			if (num23 > 180f)
			{
				float num29;
				if (!(target.y - current.y + (float)global::System.Math.Floor((target.y - current.y) / 360f) * -360f < 0f))
				{
					float num24 = target.y - current.y + (float)global::System.Math.Floor((target.y - current.y) / 360f) * -360f;
					float num25 = 360f;
					float num26 = num24;
					uint num27 = (uint)global::System.BitConverter.SingleToInt32Bits(num26);
					uint num28 = (uint)global::System.BitConverter.SingleToInt32Bits(num25);
					num29 = ((num26 == num25) ? global::System.BitConverter.Int32BitsToSingle((int)(num27 | num28)) : (((num27 & 0x7FFFFFFF) > 2139095040 && (num27 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num27 | 0x400000)) : (((num28 & 0x7FFFFFFF) > 2139095040 && (num28 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num28 | 0x400000)) : (((num27 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num27 | 0x400000)) : (((num28 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num28 | 0x400000)) : ((!(num26 < num25)) ? num25 : num26))))));
				}
				else
				{
					num29 = 0f;
				}
				y = num29 + -360f;
			}
			else if (!(target.y - current.y + (float)global::System.Math.Floor((target.y - current.y) / 360f) * -360f < 0f))
			{
				float num30 = target.y - current.y + (float)global::System.Math.Floor((target.y - current.y) / 360f) * -360f;
				float num31 = 360f;
				float num32 = num30;
				uint num33 = (uint)global::System.BitConverter.SingleToInt32Bits(num32);
				uint num34 = (uint)global::System.BitConverter.SingleToInt32Bits(num31);
				y = ((num32 == num31) ? global::System.BitConverter.Int32BitsToSingle((int)(num33 | num34)) : (((num33 & 0x7FFFFFFF) > 2139095040 && (num33 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num33 | 0x400000)) : (((num34 & 0x7FFFFFFF) > 2139095040 && (num34 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num34 | 0x400000)) : (((num33 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num33 | 0x400000)) : (((num34 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num34 | 0x400000)) : ((!(num32 < num31)) ? num31 : num32))))));
			}
			else
			{
				y = 0f;
			}
			result.y = y;
			float num40;
			if (!(target.z - current.z + (float)global::System.Math.Floor((target.z - current.z) / 360f) * -360f < 0f))
			{
				float num35 = target.z - current.z + (float)global::System.Math.Floor((target.z - current.z) / 360f) * -360f;
				float num36 = 360f;
				float num37 = num35;
				uint num38 = (uint)global::System.BitConverter.SingleToInt32Bits(num37);
				uint num39 = (uint)global::System.BitConverter.SingleToInt32Bits(num36);
				num40 = ((num37 == num36) ? global::System.BitConverter.Int32BitsToSingle((int)(num38 | num39)) : (((num38 & 0x7FFFFFFF) > 2139095040 && (num38 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num38 | 0x400000)) : (((num39 & 0x7FFFFFFF) > 2139095040 && (num39 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num39 | 0x400000)) : (((num38 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num38 | 0x400000)) : (((num39 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num39 | 0x400000)) : ((!(num37 < num36)) ? num36 : num37))))));
			}
			else
			{
				num40 = 0f;
			}
			float z;
			if (num40 > 180f)
			{
				float num46;
				if (!(target.z - current.z + (float)global::System.Math.Floor((target.z - current.z) / 360f) * -360f < 0f))
				{
					float num41 = target.z - current.z + (float)global::System.Math.Floor((target.z - current.z) / 360f) * -360f;
					float num42 = 360f;
					float num43 = num41;
					uint num44 = (uint)global::System.BitConverter.SingleToInt32Bits(num43);
					uint num45 = (uint)global::System.BitConverter.SingleToInt32Bits(num42);
					num46 = ((num43 == num42) ? global::System.BitConverter.Int32BitsToSingle((int)(num44 | num45)) : (((num44 & 0x7FFFFFFF) > 2139095040 && (num44 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num44 | 0x400000)) : (((num45 & 0x7FFFFFFF) > 2139095040 && (num45 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num45 | 0x400000)) : (((num44 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num44 | 0x400000)) : (((num45 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num45 | 0x400000)) : ((!(num43 < num42)) ? num42 : num43))))));
				}
				else
				{
					num46 = 0f;
				}
				z = num46 + -360f;
			}
			else if (!(target.z - current.z + (float)global::System.Math.Floor((target.z - current.z) / 360f) * -360f < 0f))
			{
				float num47 = target.z - current.z + (float)global::System.Math.Floor((target.z - current.z) / 360f) * -360f;
				float num48 = 360f;
				float num49 = num47;
				uint num50 = (uint)global::System.BitConverter.SingleToInt32Bits(num49);
				uint num51 = (uint)global::System.BitConverter.SingleToInt32Bits(num48);
				z = ((num49 == num48) ? global::System.BitConverter.Int32BitsToSingle((int)(num50 | num51)) : (((num50 & 0x7FFFFFFF) > 2139095040 && (num50 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num50 | 0x400000)) : (((num51 & 0x7FFFFFFF) > 2139095040 && (num51 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num51 | 0x400000)) : (((num50 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num50 | 0x400000)) : (((num51 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num51 | 0x400000)) : ((!(num49 < num48)) ? num48 : num49))))));
			}
			else
			{
				z = 0f;
			}
			result.z = z;
			return result;
		}

		private bool IsChanged()
		{
			if (!(_lastSyncTime < 0f) && !(PositionThreshold <= 0f) && !(RotationThreshold <= 0f))
			{
				global::UnityEngine.Transform target = _target;
				float y = _lastSyncPosition.y;
				float z = _lastSyncPosition.z;
				float x = _lastSyncPosition.x;
				global::UnityEngine.Vector3 position = target.position;
				float num = PositionThreshold;
				if (!((float)global::System.Math.Sqrt((z - position.z) * (z - position.z) + ((x - position.x) * (x - position.x) + (y - position.y) * (y - position.y))) >= num))
				{
					global::UnityEngine.Quaternion rotation = _target.rotation;
					float x2 = _lastSyncRotation.x;
					float num2 = RotationThreshold;
					if (!(global::System.Math.Abs(x2 - rotation.x) >= num2) && !(global::System.Math.Abs(_lastSyncRotation.y - rotation.y) >= num2) && !(global::System.Math.Abs(_lastSyncRotation.z - rotation.z) >= num2))
					{
						return global::System.Math.Abs(_lastSyncRotation.w - rotation.w) >= num2;
					}
				}
			}
			return true;
		}
	}
}
