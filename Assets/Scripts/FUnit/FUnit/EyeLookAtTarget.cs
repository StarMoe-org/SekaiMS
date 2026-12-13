using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnityEngine;

namespace FUnit
{
	public class EyeLookAtTarget : EyeLookNew.IEyeLookProvider
	{
		[StructLayout((LayoutKind)3)]
		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private struct _003C_003Ec__DisplayClass1_0
		{
			public global::UnityEngine.Vector4[] eyeOffsets;

			public EyeLookAtTarget _003C_003E4__this;

			public EyeLookData eyeLookData;
		}

		[StructLayout((LayoutKind)3)]
		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private struct _003C_003Ec__DisplayClass5_0
		{
			public EyeLookAtTarget _003C_003E4__this;

			public global::UnityEngine.Vector3 selfToTarget;

			public global::UnityEngine.Transform pivot;
		}

		private readonly EyeLookNew owner;

		private global::UnityEngine.Vector2[] actualEyeUVs;

		public EyeLookAtTarget(EyeLookNew eyeLookNew)
		{
			owner = eyeLookNew;
		}

		public void ComputeUVs(EyeLookData eyeLookData, global::UnityEngine.Vector4[] eyeOffsets, global::UnityEngine.Vector4[] eyeHighlightRotations, global::UnityEngine.Vector4[] eyeHighlightOffsets)
		{
			global::UnityEngine.Vector2 targetUVs = ComputeTargetUVs(eyeLookData);
			_003C_003Ec__DisplayClass1_0 obj = new _003C_003Ec__DisplayClass1_0
			{
				eyeOffsets = eyeOffsets,
				_003C_003E4__this = this,
				eyeLookData = eyeLookData
			};
			_003CComputeUVs_003Eg__LimitUVMotion_007C1_0(targetUVs, ref obj);
			EyeLookNew.BuildLookAtTargetUVs(actualEyeUVs, obj.eyeOffsets, eyeHighlightRotations, eyeHighlightOffsets);
		}

		public void OverrideLookUVs(global::UnityEngine.Vector4[] eyeOffsets)
		{
			if (eyeOffsets == null)
			{
				return;
			}
			int num = eyeOffsets.Length;
			global::UnityEngine.Vector2[] array = actualEyeUVs;
			if (array != null)
			{
				if (array.Length != num)
				{
					actualEyeUVs = new global::UnityEngine.Vector2[num];
				}
			}
			else
			{
				actualEyeUVs = new global::UnityEngine.Vector2[num];
			}
			if (num < 1)
			{
				return;
			}
			global::UnityEngine.Vector2[] array2 = actualEyeUVs;
			if (array2 == null)
			{
				throw new global::System.NullReferenceException();
			}
			int num2 = eyeOffsets.Length;
			long num3 = 0L;
			while (true)
			{
				if ((uint)num3 >= (uint)num2)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				if ((uint)num3 >= (uint)array2.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				float x = eyeOffsets[(nint)num3].x;
				float y = eyeOffsets[(nint)num3].y;
				array2[(nint)num3] = new global::UnityEngine.Vector2
				{
					x = x,
					y = y
				};
				if ((uint)num == num3 + 1L)
				{
					break;
				}
				num3++;
			}
		}

		private global::UnityEngine.Vector2 ComputeTargetUVs(EyeLookData eyeLookData)
		{
			global::UnityEngine.Transform selfEyePivot = owner.selfEyePivot;
			EyeLookNew eyeLookNew = owner;
			if (selfEyePivot is null)
			{
				throw new global::System.NullReferenceException();
			}
			float z = eyeLookNew.lookAtTargetPosition.z;
			float x = eyeLookNew.lookAtTargetPosition.x;
			float y = eyeLookNew.lookAtTargetPosition.y;
			global::UnityEngine.Vector3 position = selfEyePivot.position;
			_003C_003Ec__DisplayClass5_0 obj = new _003C_003Ec__DisplayClass5_0
			{
				_003C_003E4__this = this,
				selfToTarget = 
				{
					x = x - position.x,
					y = y - position.y,
					z = z - position.z
				},
				pivot = selfEyePivot
			};
			float x2;
			float y2;
			if (!_003CComputeTargetUVs_003Eg__ShouldLookAtTarget_007C5_0(ref obj))
			{
				x2 = 0f;
				y2 = 0f;
			}
			else
			{
				float num3;
				float num4;
				float num5;
				if ((float)global::System.Math.Sqrt(obj.selfToTarget.z * obj.selfToTarget.z + (obj.selfToTarget.x * obj.selfToTarget.x + obj.selfToTarget.y * obj.selfToTarget.y)) > 1E-05f)
				{
					float num = obj.selfToTarget.z / (float)global::System.Math.Sqrt(obj.selfToTarget.z * obj.selfToTarget.z + (obj.selfToTarget.x * obj.selfToTarget.x + obj.selfToTarget.y * obj.selfToTarget.y));
					float num2 = obj.selfToTarget.x / (float)global::System.Math.Sqrt(obj.selfToTarget.z * obj.selfToTarget.z + (obj.selfToTarget.x * obj.selfToTarget.x + obj.selfToTarget.y * obj.selfToTarget.y));
					num3 = obj.selfToTarget.y / (float)global::System.Math.Sqrt(obj.selfToTarget.z * obj.selfToTarget.z + (obj.selfToTarget.x * obj.selfToTarget.x + obj.selfToTarget.y * obj.selfToTarget.y));
					num4 = num2;
					num5 = num;
				}
				else
				{
					num4 = global::UnityEngine.Vector3.zero.x;
					num3 = global::UnityEngine.Vector3.zero.y;
					num5 = global::UnityEngine.Vector3.zero.z;
				}
				float sidePivotScale = eyeLookData.sidePivotScale;
				global::UnityEngine.Vector3 right = obj.pivot.right;
				float num8;
				float num9;
				float num10;
				if ((float)global::System.Math.Sqrt(right.z * right.z + (right.x * right.x + right.y * right.y)) > 1E-05f)
				{
					float num6 = right.z / (float)global::System.Math.Sqrt(right.z * right.z + (right.x * right.x + right.y * right.y));
					float num7 = right.x / (float)global::System.Math.Sqrt(right.z * right.z + (right.x * right.x + right.y * right.y));
					num8 = right.y / (float)global::System.Math.Sqrt(right.z * right.z + (right.x * right.x + right.y * right.y));
					num9 = num7;
					num10 = num6;
				}
				else
				{
					num9 = global::UnityEngine.Vector3.zero.x;
					num8 = global::UnityEngine.Vector3.zero.y;
					num10 = global::UnityEngine.Vector3.zero.z;
				}
				float upPivotScale = eyeLookData.upPivotScale;
				global::UnityEngine.Vector3 up = obj.pivot.up;
				float num13;
				float num14;
				float num15;
				if ((float)global::System.Math.Sqrt(up.z * up.z + (up.x * up.x + up.y * up.y)) > 1E-05f)
				{
					float num11 = up.z / (float)global::System.Math.Sqrt(up.z * up.z + (up.x * up.x + up.y * up.y));
					float num12 = up.x / (float)global::System.Math.Sqrt(up.z * up.z + (up.x * up.x + up.y * up.y));
					num13 = up.y / (float)global::System.Math.Sqrt(up.z * up.z + (up.x * up.x + up.y * up.y));
					num14 = num12;
					num15 = num11;
				}
				else
				{
					num14 = global::UnityEngine.Vector3.zero.x;
					num13 = global::UnityEngine.Vector3.zero.y;
					num15 = global::UnityEngine.Vector3.zero.z;
				}
				x2 = sidePivotScale * (num5 * num10 + (num9 * num4 + num8 * num3));
				y2 = upPivotScale * (num5 * num15 + (num4 * num14 + num3 * num13));
			}
			return new global::UnityEngine.Vector2
			{
				x = x2,
				y = y2
			};
		}

		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private void _003CComputeUVs_003Eg__LimitUVMotion_007C1_0(global::UnityEngine.Vector2 targetUVs, ref _003C_003Ec__DisplayClass1_0 P_1)
		{
			int num = P_1.eyeOffsets.Length;
			global::UnityEngine.Vector2[] array = actualEyeUVs;
			if (array != null)
			{
				if (array.Length != num)
				{
					actualEyeUVs = new global::UnityEngine.Vector2[num];
				}
			}
			else
			{
				actualEyeUVs = new global::UnityEngine.Vector2[num];
			}
			EyeLookData eyeLookData = P_1.eyeLookData;
			float uMin = eyeLookData.uMin;
			float uMax = eyeLookData.uMax;
			if (num < 1)
			{
				return;
			}
			int num2 = 0;
			long num3 = 0L;
			while (true)
			{
				EyeLookNew.EyeSide side = ((global::System.Collections.Generic.IList<global::FUnit.EyeLookNew.EyeMaterial>)(EyeLookNew.EyeMaterial[])owner.EyeMaterials)[num2].side;
				EyeLookData eyeLookData2 = P_1.eyeLookData;
				float vMin = eyeLookData2.vMin;
				float vMax = eyeLookData2.vMax;
				actualEyeUVs[(nint)num3] = new global::UnityEngine.Vector2
				{
					x = ((!(((!(targetUVs.x < ((side != EyeLookNew.EyeSide.Left) ? (-uMax) : uMin))) ? ((!(targetUVs.x > ((side != EyeLookNew.EyeSide.Left) ? (-uMin) : uMax))) ? targetUVs.x : ((side != EyeLookNew.EyeSide.Left) ? (-uMin) : uMax)) : ((side != EyeLookNew.EyeSide.Left) ? (-uMax) : uMin)) < ((side != EyeLookNew.EyeSide.Left) ? (-uMax) : uMin))) ? ((((!(targetUVs.x < ((side != EyeLookNew.EyeSide.Left) ? (-uMax) : uMin))) ? ((!(targetUVs.x > ((side != EyeLookNew.EyeSide.Left) ? (-uMin) : uMax))) ? targetUVs.x : ((side != EyeLookNew.EyeSide.Left) ? (-uMin) : uMax)) : ((side != EyeLookNew.EyeSide.Left) ? (-uMax) : uMin)) > ((side != EyeLookNew.EyeSide.Left) ? (-uMin) : uMax)) ? ((side != EyeLookNew.EyeSide.Left) ? (-uMin) : uMax) : ((!(targetUVs.x < ((side != EyeLookNew.EyeSide.Left) ? (-uMax) : uMin))) ? ((!(targetUVs.x > ((side != EyeLookNew.EyeSide.Left) ? (-uMin) : uMax))) ? targetUVs.x : ((side != EyeLookNew.EyeSide.Left) ? (-uMin) : uMax)) : ((side != EyeLookNew.EyeSide.Left) ? (-uMax) : uMin))) : ((side != EyeLookNew.EyeSide.Left) ? (-uMax) : uMin)),
					y = ((((targetUVs.y < vMin) ? vMin : ((!(targetUVs.y > vMax)) ? targetUVs.y : vMax)) < vMin) ? vMin : ((((targetUVs.y < vMin) ? vMin : ((!(targetUVs.y > vMax)) ? targetUVs.y : vMax)) > vMax) ? vMax : ((targetUVs.y < vMin) ? vMin : ((!(targetUVs.y > vMax)) ? targetUVs.y : vMax))))
				};
				if (num3 + 1L == (uint)num)
				{
					break;
				}
				num2++;
				num3++;
			}
		}

		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private bool _003CComputeTargetUVs_003Eg__ShouldLookAtTarget_007C5_0(ref _003C_003Ec__DisplayClass5_0 P_0)
		{
			EyeLookNew eyeLookNew = owner;
			float x = P_0.selfToTarget.x;
			float y = P_0.selfToTarget.y;
			float z = P_0.selfToTarget.z;
			float lookAtTargetRange = eyeLookNew.lookAtTargetRange;
			if (!(x * x + y * y + z * z > lookAtTargetRange * lookAtTargetRange))
			{
				float num3;
				float num4;
				float num5;
				if ((float)global::System.Math.Sqrt(x * x + y * y + z * z) > 1E-05f)
				{
					float num = z / (float)global::System.Math.Sqrt(x * x + y * y + z * z);
					float num2 = x / (float)global::System.Math.Sqrt(x * x + y * y + z * z);
					num3 = y / (float)global::System.Math.Sqrt(x * x + y * y + z * z);
					num4 = num2;
					num5 = num;
				}
				else
				{
					num4 = global::UnityEngine.Vector3.zero.x;
					num3 = global::UnityEngine.Vector3.zero.y;
					num5 = global::UnityEngine.Vector3.zero.z;
				}
				global::UnityEngine.Vector3 forward = P_0.pivot.forward;
				float lookAtTargetAngleDot = owner.lookAtTargetAngleDot;
				return num5 * forward.z + (num4 * forward.x + num3 * forward.y) >= lookAtTargetAngleDot;
			}
			return false;
		}
	}
}
