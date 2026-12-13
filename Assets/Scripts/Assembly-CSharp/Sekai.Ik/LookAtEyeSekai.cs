using System;
using CP;
using ReSekai.Decompiler;

using UnityEngine;
using UnityEngine.UIElements.Experimental;

namespace Sekai.Ik
{
	public class LookAtEyeSekai : LookAtEyeBase
	{
		private enum LOOK_STATE
		{
			IDLE,
			LOOK,
			LOOK_END
		}

		public enum LOOK_TARGET_TYPE
		{
			GAME_OBJECT
		}

		private enum LOOK_GAME_OBJECT_STATE
		{
			FIRST_UPDATE,
			LOOK,
			LOOK_OVER
		}

		private enum LOOK_CONTROL_MODE
		{
			GLOBAL,
			PARENT_RELATIVE
		}

		public struct SetupDescription
		{
			public global::UnityEngine.GameObject HeadObject;

			
		}

		private bool isEnableEyeMove;

		private global::UnityEngine.Quaternion eyeMoveRotation;

		private global::UnityEngine.Quaternion endStartEyeMoveRotation;

		private const float LOOK_OFFSET = 2f;

		private const float LOOK_GAME_OBJECT_BUFFER = 0.3f;

		private const float LOOK_GAME_OBJECT_KEEP_LENGTH = 0.2f;

		private const float LOOK_GAME_OBJECT_SPEED_RESET_TIME_BY_KEEP = 5f;

		private const float LOOK_GAME_OBJECT_UPDATE_DELAY = 0.1f;

		private const float LOOK_BREAK_START_DIFF_DEG = 30f;

		private const float LOOK_BREAK_MAX_LATE = 0.1f;

		private const float EYE_MOVE_ANGLE_SPEED = 150f;

		private const float EYE_MAX_VALUE_ANGLE = 45f;

		private LOOK_STATE lookState;

		private LOOK_GAME_OBJECT_STATE lookGameObjectState;

		private LOOK_CONTROL_MODE lookControlMode;

		private LOOK_TARGET_TYPE lookTargetType;

		private global::UnityEngine.Vector3 lookTargetPos;

		private global::UnityEngine.Vector2 lookTargetAngle;

		private global::System.WeakReference<global::UnityEngine.GameObject> lookTargetGameObject;

		private global::UnityEngine.Vector3 targetPositionOffset;

		private float reqAddTime;

		private global::UnityEngine.GameObject headObject;

		

		[global::UnityEngine.SerializeField]
		private float maxLookAngularVelocityPerSec = 180f;

		[global::UnityEngine.SerializeField]
		private float initialLookAngularVelocityPerSec = 10f;

		[global::UnityEngine.SerializeField]
		private float lookAngularVelocityAccelerationMaxTimeSec = 0.5f;

		private float lookAngularVelocityAccelerationNowTimeSec;

		private float lookGameObjectKeepTimeSec;

		[global::UnityEngine.SerializeField]
		private float lookEndBaseTimeSec = 0.6f;

		private float lookEndStartWeight = 1f;

		[global::UnityEngine.SerializeField]
		private float lookEndTimeSec = 0.65f;

		private float lookSpeedRate = 1f;

		private global::UnityEngine.Vector2 eyeAngleRate;

		private global::UnityEngine.Vector2 eyeAngleLimit;

		private global::UnityEngine.Vector3 prevLookVec;

		private bool isFirstLookUpdated;

		private float lookEndNowTime;

		public override bool EyeMoveEnabled
		{
			get
			{
				return isEnableEyeMove;
			}
			set
			{
				
			}
		}

		public override bool IsLookStart { get; set; }

		public override float LookSpeedRate
		{
			get
			{
				return lookSpeedRate;
			}
			set
			{
				lookSpeedRate = value;
			}
		}

		public override global::UnityEngine.Vector2 EyeAngleRate
		{
			get
			{
				return eyeAngleRate;
			}
			set
			{
				eyeAngleRate = value;
			}
		}

		public override global::UnityEngine.Vector2 EyeAngleLimit
		{
			get
			{
				return eyeAngleLimit;
			}
			set
			{
				eyeAngleLimit = value;
			}
		}

		public LOOK_TARGET_TYPE LookTargetType => lookTargetType;

		public global::System.WeakReference<global::UnityEngine.GameObject> LookTargetGameObject => lookTargetGameObject;

		public void Setup(in SetupDescription desc)
		{
			headObject = desc.HeadObject;
			
			
		}

		public override void StartLookAt(global::System.WeakReference<global::UnityEngine.GameObject> gameObject, global::UnityEngine.Vector3 targetPositionOffset, float speedLate = 1f, bool isContinue = false, float addTime = 0f)
		{
			if (((isContinue ? 1 : 0) & ((lookState == LOOK_STATE.LOOK) ? (((lookTargetType == LOOK_TARGET_TYPE.GAME_OBJECT) ? 1 : 0) & 1) : 0)) == 0)
			{
				lookGameObjectState = LOOK_GAME_OBJECT_STATE.FIRST_UPDATE;
			}
			lookTargetGameObject = gameObject;
			this.targetPositionOffset = targetPositionOffset;
			LookSpeedRate = speedLate;
			lookState = LOOK_STATE.LOOK;
			lookTargetType = LOOK_TARGET_TYPE.GAME_OBJECT;
			if (!isContinue)
			{
				lookAngularVelocityAccelerationNowTimeSec = 0f;
			}
			reqAddTime = addTime;
			IsLookStart = true;
		}

		public override void EndLookAt(float speedLate = 1f, float addTime = 0f)
		{
			switch (lookState)
			{
			case LOOK_STATE.LOOK:
			{
				LookSpeedRate = speedLate;
				lookEndNowTime = 0f;
				float num4 = lookEndBaseTimeSec;
				float num5 = LookSpeedRate;
				float num3 = lookEndStartWeight;
				lookAngularVelocityAccelerationNowTimeSec = 0f;
				lookState = LOOK_STATE.LOOK_END;
				lookEndTimeSec = num4 / num5 * num3;
				isFirstLookUpdated = false;
				break;
			}
			case LOOK_STATE.LOOK_END:
				if (lookSpeedRate != speedLate)
				{
					lookSpeedRate = speedLate;
					lookEndNowTime = 0f;
					float num = lookEndBaseTimeSec;
					float num2 = LookSpeedRate;
					float num3 = lookEndStartWeight;
					lookEndTimeSec = num / num2 * num3;
					isFirstLookUpdated = false;
				}
				break;
			}
			reqAddTime = addTime;
			IsLookStart = false;
		}

		public bool IsLooking()
		{
			return lookState == LOOK_STATE.LOOK;
		}

		public bool IsIdle()
		{
			return lookState == LOOK_STATE.IDLE;
		}

		public void ResetLookSpeed()
		{
			lookAngularVelocityAccelerationNowTimeSec = 0f;
		}

		public void LateUpdate()
		{
			switch (lookState)
			{
			case LOOK_STATE.IDLE:
				
				break;
			case LOOK_STATE.LOOK:
				if (lookTargetType == LOOK_TARGET_TYPE.GAME_OBJECT)
				{
					if (!UpdateGameObjectMode())
					{
						EndLookAt();
						break;
					}
					LookUpdateImpl(GetLookTargetPosition());
				}
				else
				{
					LookUpdateImpl(GetLookTargetPosition());
				}
				
				break;
			case LOOK_STATE.LOOK_END:
			{
				
				bool eyeMoveEnabled;
				if (!LookEndImpl())
				{
					
					eyeMoveEnabled = true;
				}
				else
				{
					lookState = LOOK_STATE.IDLE;
					
					eyeMoveEnabled = true;
				}
				
				break;
			}
			}
			reqAddTime = 0f;
		}

		private global::UnityEngine.Vector3 GetYawPitch(global::UnityEngine.Vector3 vec)
		{
			float num3;
			float num4;
			float num5;
			if ((float)global::System.Math.Sqrt(vec.z * vec.z + (vec.x * vec.x + 0f)) > 1E-05f)
			{
				float num = vec.z / (float)global::System.Math.Sqrt(vec.z * vec.z + (vec.x * vec.x + 0f));
				float num2 = vec.x / (float)global::System.Math.Sqrt(vec.z * vec.z + (vec.x * vec.x + 0f));
				num3 = 0f / (float)global::System.Math.Sqrt(vec.z * vec.z + (vec.x * vec.x + 0f));
				num4 = num2;
				num5 = num;
			}
			else
			{
				num4 = global::UnityEngine.Vector3.zero.x;
				num3 = global::UnityEngine.Vector3.zero.y;
				num5 = global::UnityEngine.Vector3.zero.z;
			}
			float x = global::UnityEngine.Vector3.zero.x;
			float y = global::UnityEngine.Vector3.zero.y;
			float z = global::UnityEngine.Vector3.zero.z;
			float num6 = ((!((num5 - z) * (num5 - z) + ((num4 - x) * (num4 - x) + (num3 - y) * (num3 - y)) < 9.9999994E-11f)) ? (global::ReSekai.Decompiler.NativeImports.atan2f(num4, num5) * 57.29578f) : 0f);
			global::UnityEngine.Vector3 vector = global::UnityEngine.Quaternion.Euler(new global::UnityEngine.Vector3
			{
				y = num6 * (-(float)3.141592653589793 / 180f)
			} * 57.29578f) * vec;
			float num9;
			float num10;
			float num11;
			if ((float)global::System.Math.Sqrt(vector.z * vector.z + (vector.y * vector.y + 0f)) > 1E-05f)
			{
				float num7 = vector.z / (float)global::System.Math.Sqrt(vector.z * vector.z + (vector.y * vector.y + 0f));
				float num8 = 0f / (float)global::System.Math.Sqrt(vector.z * vector.z + (vector.y * vector.y + 0f));
				num9 = vector.y / (float)global::System.Math.Sqrt(vector.z * vector.z + (vector.y * vector.y + 0f));
				num10 = num8;
				num11 = num7;
			}
			else
			{
				num10 = global::UnityEngine.Vector3.zero.x;
				num9 = global::UnityEngine.Vector3.zero.y;
				num11 = global::UnityEngine.Vector3.zero.z;
			}
			float x2 = global::UnityEngine.Vector3.zero.x;
			float y2 = global::UnityEngine.Vector3.zero.y;
			float z2 = global::UnityEngine.Vector3.zero.z;
			float x3 = ((!((num11 - z2) * (num11 - z2) + ((num10 - x2) * (num10 - x2) + (num9 - y2) * (num9 - y2)) < 9.9999994E-11f)) ? (global::ReSekai.Decompiler.NativeImports.atan2f(num9, num11) * -57.29578f) : 0f);
			return new global::UnityEngine.Vector3
			{
				x = x3,
				y = num6
			};
		}

		private global::UnityEngine.Vector3 GetYawPitch(global::UnityEngine.Quaternion q)
		{
			return GetYawPitch(q * global::UnityEngine.Vector3.forward);
		}

		private global::UnityEngine.Quaternion CalcEyeRotation(global::UnityEngine.Vector3 vec)
		{
			global::UnityEngine.Vector3 yawPitch = GetYawPitch(vec);
			global::UnityEngine.Vector2 vector = EyeAngleRate;
			global::UnityEngine.Vector2 vector2 = EyeAngleLimit;
			global::UnityEngine.Vector2 vector3 = EyeAngleLimit;
			global::UnityEngine.Vector2 vector4 = EyeAngleRate;
			global::UnityEngine.Vector2 vector5 = EyeAngleLimit;
			global::UnityEngine.Vector2 vector6 = EyeAngleLimit;
			return global::UnityEngine.Quaternion.Euler((((((!(yawPitch.x > 180f)) ? yawPitch.x : (yawPitch.x + -360f)) < -180f) ? (((!(yawPitch.x > 180f)) ? yawPitch.x : (yawPitch.x + -360f)) + 360f) : ((!(yawPitch.x > 180f)) ? yawPitch.x : (yawPitch.x + -360f))) * vector.x < -vector2.x) ? (-vector2.x) : ((!(((((!(yawPitch.x > 180f)) ? yawPitch.x : (yawPitch.x + -360f)) < -180f) ? (((!(yawPitch.x > 180f)) ? yawPitch.x : (yawPitch.x + -360f)) + 360f) : ((!(yawPitch.x > 180f)) ? yawPitch.x : (yawPitch.x + -360f))) * vector.x > vector3.x)) ? (((((!(yawPitch.x > 180f)) ? yawPitch.x : (yawPitch.x + -360f)) < -180f) ? (((!(yawPitch.x > 180f)) ? yawPitch.x : (yawPitch.x + -360f)) + 360f) : ((!(yawPitch.x > 180f)) ? yawPitch.x : (yawPitch.x + -360f))) * vector.x) : vector3.x), (((((!(yawPitch.y > 180f)) ? yawPitch.y : (yawPitch.y + -360f)) < -180f) ? (((!(yawPitch.y > 180f)) ? yawPitch.y : (yawPitch.y + -360f)) + 360f) : ((!(yawPitch.y > 180f)) ? yawPitch.y : (yawPitch.y + -360f))) * vector4.y < -vector5.y) ? (-vector5.y) : ((!(((((!(yawPitch.y > 180f)) ? yawPitch.y : (yawPitch.y + -360f)) < -180f) ? (((!(yawPitch.y > 180f)) ? yawPitch.y : (yawPitch.y + -360f)) + 360f) : ((!(yawPitch.y > 180f)) ? yawPitch.y : (yawPitch.y + -360f))) * vector4.y > vector6.y)) ? (((((!(yawPitch.y > 180f)) ? yawPitch.y : (yawPitch.y + -360f)) < -180f) ? (((!(yawPitch.y > 180f)) ? yawPitch.y : (yawPitch.y + -360f)) + 360f) : ((!(yawPitch.y > 180f)) ? yawPitch.y : (yawPitch.y + -360f))) * vector4.y) : vector6.y), 0f);
		}

		private void LookUpdateImpl(in global::UnityEngine.Vector3 targetPosition)
		{
			global::UnityEngine.Vector3 vector = headObject.transform.InverseTransformPoint(targetPosition);
			global::UnityEngine.Quaternion b = CalcEyeRotation(global::UnityEngine.Quaternion.Euler(0f, 0f, -90f) * vector);
			float deltaTime = global::UnityEngine.Time.deltaTime;
			float num = LookSpeedRate;
			float num2 = eyeMoveRotation.x;
			global::UnityEngine.Quaternion a = eyeMoveRotation;
			float num3 = eyeMoveRotation.y;
			float num4 = eyeMoveRotation.z;
			float w = eyeMoveRotation.w;
			float num5 = global::System.Math.Abs(b.w * w + (b.z * num4 + (b.x * num2 + b.y * num3)));
			float num6 = 1f;
			float num7 = num5;
			uint num8 = (uint)global::System.BitConverter.SingleToInt32Bits(num7);
			uint num9 = (uint)global::System.BitConverter.SingleToInt32Bits(num6);
			if (!(((num7 == num6) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | num9)) : (((num8 & 0x7FFFFFFF) > 2139095040 && (num8 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : (((num9 & 0x7FFFFFFF) > 2139095040 && (num9 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : (((num8 & 0x7FFFFFFF) > 2139095040) ? (((num9 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num9)) : (((num9 & 0x7FFFFFFF) > 2139095040) ? (((num8 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num8)) : ((!(num7 < num6)) ? num6 : num7)))))) > 0.999999f))
			{
				float num10 = global::System.Math.Abs(b.w * w + (b.z * num4 + (b.x * num2 + b.y * num3)));
				float num11 = 1f;
				float num12 = num10;
				uint num13 = (uint)global::System.BitConverter.SingleToInt32Bits(num12);
				uint num14 = (uint)global::System.BitConverter.SingleToInt32Bits(num11);
				float num15 = global::ReSekai.Decompiler.NativeImports.acosf((num12 == num11) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | num14)) : (((num13 & 0x7FFFFFFF) > 2139095040 && (num13 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : (((num14 & 0x7FFFFFFF) > 2139095040 && (num14 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | 0x400000)) : (((num13 & 0x7FFFFFFF) > 2139095040) ? (((num14 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num14)) : (((num14 & 0x7FFFFFFF) > 2139095040) ? (((num13 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num13)) : ((!(num12 < num11)) ? num11 : num12))))));
				if ((num15 + num15) * 57.29578f == 0f)
				{
					endStartEyeMoveRotation = eyeMoveRotation;
					SetEyeMove(new global::UnityEngine.Quaternion
					{
						x = num2,
						y = num3,
						z = num4,
						w = w
					});
					return;
				}
				if ((num15 + num15) * 57.29578f < deltaTime * 150f * num)
				{
					eyeMoveRotation = b;
					float x = b.x;
					float y = b.y;
					float z = b.z;
					w = b.w;
					num4 = z;
					num3 = y;
					num2 = x;
				}
				else
				{
					global::UnityEngine.Quaternion quaternion = (eyeMoveRotation = global::UnityEngine.Quaternion.Slerp(a, b, global::System.Math.Abs(deltaTime * 150f * num / ((num15 + num15) * 57.29578f))));
					float x2 = quaternion.x;
					float y2 = quaternion.y;
					float z2 = quaternion.z;
					w = quaternion.w;
					num4 = z2;
					num3 = y2;
					num2 = x2;
				}
			}
			endStartEyeMoveRotation = eyeMoveRotation;
			SetEyeMove(new global::UnityEngine.Quaternion
			{
				x = num2,
				y = num3,
				z = num4,
				w = w
			});
		}

		private bool LookEndImpl()
		{
			float num = lookEndNowTime;
			float deltaTime = global::UnityEngine.Time.deltaTime;
			float num2 = reqAddTime;
			float num3 = lookEndTimeSec;
			lookEndNowTime = num + (deltaTime + num2);
			if (!(num + (deltaTime + num2) >= num3))
			{
				SetEyeMove(eyeMoveRotation = global::UnityEngine.Quaternion.Slerp(endStartEyeMoveRotation, global::UnityEngine.Quaternion.identity, global::UnityEngine.UIElements.Experimental.Easing.InOutSine(lookEndNowTime / lookEndTimeSec)));
			}
			else
			{
				eyeMoveRotation = global::UnityEngine.Quaternion.identity;
				
			}
			return num + (deltaTime + num2) >= num3;
		}

		private global::UnityEngine.Vector3 GetLookTargetPosition()
		{
			float x;
			float y;
			float z;
			if (lookTargetType != LOOK_TARGET_TYPE.GAME_OBJECT)
			{
				global::CP.LogUtility.LogError("lookTargetTypeが不正です");
				x = global::UnityEngine.Vector3.zero.x;
				y = global::UnityEngine.Vector3.zero.y;
				z = global::UnityEngine.Vector3.zero.z;
			}
			else
			{
				float x2 = lookTargetPos.x;
				float y2 = lookTargetPos.y;
				float z2 = lookTargetPos.z;
				float x3 = targetPositionOffset.x;
				float y3 = targetPositionOffset.y;
				float z3 = targetPositionOffset.z;
				x = x2 + x3;
				y = y2 + y3;
				z = z2 + z3;
			}
			return new global::UnityEngine.Vector3
			{
				x = x,
				y = y,
				z = z
			};
		}

		private bool UpdateGameObjectMode()
		{
			if (lookTargetType == LOOK_TARGET_TYPE.GAME_OBJECT)
			{
				if (!lookTargetGameObject.TryGetTarget(out var target))
				{
					return false;
				}
				if (!target)
				{
					return false;
				}
				switch (lookGameObjectState)
				{
				default:
					return true;
				case LOOK_GAME_OBJECT_STATE.FIRST_UPDATE:
					lookTargetPos = target.transform.position;
					lookGameObjectState = LOOK_GAME_OBJECT_STATE.LOOK;
					lookGameObjectKeepTimeSec = 0f;
					return true;
				case LOOK_GAME_OBJECT_STATE.LOOK:
				{
					global::UnityEngine.Vector3 position = target.transform.position;
					float x = lookTargetPos.x;
					float y = lookTargetPos.y;
					float z = lookTargetPos.z;
					if ((position.x - x) * (position.x - x) + (position.y - y) * (position.y - y) + (position.z - z) * (position.z - z) <= 0.040000003f)
					{
						float num = lookGameObjectKeepTimeSec;
						float deltaTime = global::UnityEngine.Time.deltaTime;
						lookGameObjectKeepTimeSec = num + deltaTime;
						if (num + deltaTime >= 5f)
						{
							lookAngularVelocityAccelerationNowTimeSec = 0f;
							lookGameObjectKeepTimeSec = 0f;
						}
					}
					else
					{
						lookGameObjectKeepTimeSec = 0f;
					}
					float z3;
					if (!((position.x - x) * (position.x - x) + (position.y - y) * (position.y - y) + (position.z - z) * (position.z - z) >= 0.09f))
					{
						float x2 = lookTargetPos.x;
						float y2 = lookTargetPos.y;
						float z2 = lookTargetPos.z;
						lookTargetPos.x = (position.x - x) * 0.1f + x2;
						lookTargetPos.y = (position.y - y) * 0.1f + y2;
						z3 = (position.z - z) * 0.1f + z2;
					}
					else
					{
						float num4;
						float num5;
						float num6;
						if ((float)global::System.Math.Sqrt((position.x - x) * (position.x - x) + (position.y - y) * (position.y - y) + (position.z - z) * (position.z - z)) > 1E-05f)
						{
							float num2 = (position.x - x) / (float)global::System.Math.Sqrt((position.x - x) * (position.x - x) + (position.y - y) * (position.y - y) + (position.z - z) * (position.z - z));
							float num3 = (position.y - y) / (float)global::System.Math.Sqrt((position.x - x) * (position.x - x) + (position.y - y) * (position.y - y) + (position.z - z) * (position.z - z));
							num4 = (position.z - z) / (float)global::System.Math.Sqrt((position.x - x) * (position.x - x) + (position.y - y) * (position.y - y) + (position.z - z) * (position.z - z));
							num5 = num3;
							num6 = num2;
						}
						else
						{
							num6 = global::UnityEngine.Vector3.zero.x;
							num5 = global::UnityEngine.Vector3.zero.y;
							num4 = global::UnityEngine.Vector3.zero.z;
						}
						global::UnityEngine.Vector3 position2 = target.transform.position;
						lookTargetPos.x = position2.x + num6 * -0.3f;
						lookTargetPos.y = position2.y + num5 * -0.3f;
						z3 = position2.z + num4 * -0.3f;
					}
					lookTargetPos.z = z3;
					return true;
				}
				}
			}
			return false;
		}

		private float CalcStepLookSpeed()
		{
			float num = maxLookAngularVelocityPerSec;
			float num2 = LookSpeedRate;
			float num3 = initialLookAngularVelocityPerSec;
			float num4 = LookSpeedRate;
			float num5 = lookAngularVelocityAccelerationMaxTimeSec;
			float num6 = LookSpeedRate;
			float num7 = lookAngularVelocityAccelerationNowTimeSec;
			float deltaTime = global::UnityEngine.Time.deltaTime;
			float num8 = reqAddTime;
			if (!(num7 >= num5 / num6))
			{
				lookAngularVelocityAccelerationNowTimeSec = num7 + (deltaTime + num8);
				return num * num2 * ((!(num7 + (deltaTime + num8) > num5 / num6)) ? 0f : (num7 + (deltaTime + num8) - num5 / num6)) + (num3 * num4 * (num7 + (deltaTime + num8) - ((!(num7 + (deltaTime + num8) > num5 / num6)) ? 0f : (num7 + (deltaTime + num8) - num5 / num6))) + (num7 + (deltaTime + num8) - ((!(num7 + (deltaTime + num8) > num5 / num6)) ? 0f : (num7 + (deltaTime + num8) - num5 / num6))) * ((num * num2 - num3 * num4) / (num5 / num6) * 0.5f * (num7 + (deltaTime + num8) - ((!(num7 + (deltaTime + num8) > num5 / num6)) ? 0f : (num7 + (deltaTime + num8) - num5 / num6))))) - (num3 * num4 * num7 + num7 * (num7 * ((num * num2 - num3 * num4) / (num5 / num6) * 0.5f)));
			}
			return num * num2 * (deltaTime + num8);
		}

		private void SetEyeMove(global::UnityEngine.Quaternion rotation)
		{
			global::UnityEngine.Vector3 yawPitch = GetYawPitch(rotation);
			float y;
			float x;
			if (!((float)global::System.Math.Sqrt(((((!(yawPitch.y > 180f)) ? yawPitch.y : (yawPitch.y + -360f)) < -180f) ? (((!(yawPitch.y > 180f)) ? yawPitch.y : (yawPitch.y + -360f)) + 360f) : ((!(yawPitch.y > 180f)) ? yawPitch.y : (yawPitch.y + -360f))) / 45f * (((((!(yawPitch.y > 180f)) ? yawPitch.y : (yawPitch.y + -360f)) < -180f) ? (((!(yawPitch.y > 180f)) ? yawPitch.y : (yawPitch.y + -360f)) + 360f) : ((!(yawPitch.y > 180f)) ? yawPitch.y : (yawPitch.y + -360f))) / 45f) + ((((!(yawPitch.x < -180f)) ? (-yawPitch.x) : (-360f - yawPitch.x)) < -180f) ? (((!(yawPitch.x < -180f)) ? (-yawPitch.x) : (-360f - yawPitch.x)) + 360f) : ((!(yawPitch.x < -180f)) ? (-yawPitch.x) : (-360f - yawPitch.x))) / 45f * (((((!(yawPitch.x < -180f)) ? (-yawPitch.x) : (-360f - yawPitch.x)) < -180f) ? (((!(yawPitch.x < -180f)) ? (-yawPitch.x) : (-360f - yawPitch.x)) + 360f) : ((!(yawPitch.x < -180f)) ? (-yawPitch.x) : (-360f - yawPitch.x))) / 45f)) > 1f))
			{
				float num = ((((!(yawPitch.y > 180f)) ? yawPitch.y : (yawPitch.y + -360f)) < -180f) ? (((!(yawPitch.y > 180f)) ? yawPitch.y : (yawPitch.y + -360f)) + 360f) : ((!(yawPitch.y > 180f)) ? yawPitch.y : (yawPitch.y + -360f))) / 45f;
				y = ((((!(yawPitch.x < -180f)) ? (-yawPitch.x) : (-360f - yawPitch.x)) < -180f) ? (((!(yawPitch.x < -180f)) ? (-yawPitch.x) : (-360f - yawPitch.x)) + 360f) : ((!(yawPitch.x < -180f)) ? (-yawPitch.x) : (-360f - yawPitch.x))) / 45f;
				x = num;
			}
			else if ((float)global::System.Math.Sqrt(((((!(yawPitch.y > 180f)) ? yawPitch.y : (yawPitch.y + -360f)) < -180f) ? (((!(yawPitch.y > 180f)) ? yawPitch.y : (yawPitch.y + -360f)) + 360f) : ((!(yawPitch.y > 180f)) ? yawPitch.y : (yawPitch.y + -360f))) / 45f * (((((!(yawPitch.y > 180f)) ? yawPitch.y : (yawPitch.y + -360f)) < -180f) ? (((!(yawPitch.y > 180f)) ? yawPitch.y : (yawPitch.y + -360f)) + 360f) : ((!(yawPitch.y > 180f)) ? yawPitch.y : (yawPitch.y + -360f))) / 45f) + ((((!(yawPitch.x < -180f)) ? (-yawPitch.x) : (-360f - yawPitch.x)) < -180f) ? (((!(yawPitch.x < -180f)) ? (-yawPitch.x) : (-360f - yawPitch.x)) + 360f) : ((!(yawPitch.x < -180f)) ? (-yawPitch.x) : (-360f - yawPitch.x))) / 45f * (((((!(yawPitch.x < -180f)) ? (-yawPitch.x) : (-360f - yawPitch.x)) < -180f) ? (((!(yawPitch.x < -180f)) ? (-yawPitch.x) : (-360f - yawPitch.x)) + 360f) : ((!(yawPitch.x < -180f)) ? (-yawPitch.x) : (-360f - yawPitch.x))) / 45f)) > 1E-05f)
			{
				float num2 = ((((!(yawPitch.y > 180f)) ? yawPitch.y : (yawPitch.y + -360f)) < -180f) ? (((!(yawPitch.y > 180f)) ? yawPitch.y : (yawPitch.y + -360f)) + 360f) : ((!(yawPitch.y > 180f)) ? yawPitch.y : (yawPitch.y + -360f))) / 45f / (float)global::System.Math.Sqrt(((((!(yawPitch.y > 180f)) ? yawPitch.y : (yawPitch.y + -360f)) < -180f) ? (((!(yawPitch.y > 180f)) ? yawPitch.y : (yawPitch.y + -360f)) + 360f) : ((!(yawPitch.y > 180f)) ? yawPitch.y : (yawPitch.y + -360f))) / 45f * (((((!(yawPitch.y > 180f)) ? yawPitch.y : (yawPitch.y + -360f)) < -180f) ? (((!(yawPitch.y > 180f)) ? yawPitch.y : (yawPitch.y + -360f)) + 360f) : ((!(yawPitch.y > 180f)) ? yawPitch.y : (yawPitch.y + -360f))) / 45f) + ((((!(yawPitch.x < -180f)) ? (-yawPitch.x) : (-360f - yawPitch.x)) < -180f) ? (((!(yawPitch.x < -180f)) ? (-yawPitch.x) : (-360f - yawPitch.x)) + 360f) : ((!(yawPitch.x < -180f)) ? (-yawPitch.x) : (-360f - yawPitch.x))) / 45f * (((((!(yawPitch.x < -180f)) ? (-yawPitch.x) : (-360f - yawPitch.x)) < -180f) ? (((!(yawPitch.x < -180f)) ? (-yawPitch.x) : (-360f - yawPitch.x)) + 360f) : ((!(yawPitch.x < -180f)) ? (-yawPitch.x) : (-360f - yawPitch.x))) / 45f));
				y = ((((!(yawPitch.x < -180f)) ? (-yawPitch.x) : (-360f - yawPitch.x)) < -180f) ? (((!(yawPitch.x < -180f)) ? (-yawPitch.x) : (-360f - yawPitch.x)) + 360f) : ((!(yawPitch.x < -180f)) ? (-yawPitch.x) : (-360f - yawPitch.x))) / 45f / (float)global::System.Math.Sqrt(((((!(yawPitch.y > 180f)) ? yawPitch.y : (yawPitch.y + -360f)) < -180f) ? (((!(yawPitch.y > 180f)) ? yawPitch.y : (yawPitch.y + -360f)) + 360f) : ((!(yawPitch.y > 180f)) ? yawPitch.y : (yawPitch.y + -360f))) / 45f * (((((!(yawPitch.y > 180f)) ? yawPitch.y : (yawPitch.y + -360f)) < -180f) ? (((!(yawPitch.y > 180f)) ? yawPitch.y : (yawPitch.y + -360f)) + 360f) : ((!(yawPitch.y > 180f)) ? yawPitch.y : (yawPitch.y + -360f))) / 45f) + ((((!(yawPitch.x < -180f)) ? (-yawPitch.x) : (-360f - yawPitch.x)) < -180f) ? (((!(yawPitch.x < -180f)) ? (-yawPitch.x) : (-360f - yawPitch.x)) + 360f) : ((!(yawPitch.x < -180f)) ? (-yawPitch.x) : (-360f - yawPitch.x))) / 45f * (((((!(yawPitch.x < -180f)) ? (-yawPitch.x) : (-360f - yawPitch.x)) < -180f) ? (((!(yawPitch.x < -180f)) ? (-yawPitch.x) : (-360f - yawPitch.x)) + 360f) : ((!(yawPitch.x < -180f)) ? (-yawPitch.x) : (-360f - yawPitch.x))) / 45f));
				x = num2;
			}
			else
			{
				x = global::UnityEngine.Vector2.zero.x;
				y = global::UnityEngine.Vector2.zero.y;
			}
			
		}

		public LookAtEyeSekai()
		{
			global::UnityEngine.Vector2 one = global::UnityEngine.Vector2.one;
			eyeAngleLimit = new global::UnityEngine.Vector2
			{
				x = 45f,
				y = 45f
			};
			eyeAngleRate = one;
		}
	}
}
