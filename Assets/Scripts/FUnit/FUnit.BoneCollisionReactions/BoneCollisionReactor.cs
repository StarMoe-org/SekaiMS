using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using FUnit.GameObjectExtensions;
using FUnit.ListUtilExtensions;
using UnityEngine;

namespace FUnit.BoneCollisionReactions
{
	[global::System.SerializableAttribute]
	public class BoneCollisionReactor
	{
		[StructLayout((LayoutKind)3)]
		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private struct _003C_003Ec__DisplayClass14_0
		{
			public BoneCollisionReactor _003C_003E4__this;

			public float deltaTime;
		}

		[global::UnityEngine.TooltipAttribute("相手の当たり判定情報")]
		[global::UnityEngine.SerializeField]
		private NamedCylinderCollider otherCollider = NamedCylinderCollider.CreateDefault();

		[global::UnityEngine.TooltipAttribute("当たり判定用の自分のボーン")]
		[global::UnityEngine.SerializeField]
		private ColliderBone[] colliderBones = global::System.Array.Empty<ColliderBone>();

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.TooltipAttribute("当たった時の避けるボーン情報")]
		private ReactorBone[] reactorBones = global::System.Array.Empty<ReactorBone>();

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.HeaderAttribute("避ける時間")]
		[global::UnityEngine.TooltipAttribute("避ける位置に移動するまでの補完時間（秒）")]
		private float hideDuration = 0.2f;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.TooltipAttribute("本来の位置に戻るまでの補完時間（秒）")]
		private float unhideDuration = 0.6f;

		[global::UnityEngine.TooltipAttribute("コリジョンが当たらなくなった時、本来の位置に戻るまでのディレイ（秒）")]
		[global::UnityEngine.SerializeField]
		private float unhideDelay = 1.5f;

		private global::UnityEngine.Quaternion[] startRotations;

		private global::UnityEngine.Transform[] otherBones;

		private float interpolateTimeRemaining;

		private float interpolationNormalizer;

		private float unhideDelayRemaining;

		private bool isHiding;

		public bool IsForcingHidden { get; set; }

		public bool IsForcingUnhidden { get; set; }

		public BoneCollisionReactor()
		{
		}

		public BoneCollisionReactor(global::System.Collections.Generic.IList<global::FUnit.BoneCollisionReactions.ColliderBone> colliderBones, global::System.Collections.Generic.IList<global::FUnit.BoneCollisionReactions.ReactorBone> reactorBones)
		{
			this.colliderBones = colliderBones.CopyToArray();
			this.reactorBones = reactorBones.CopyToArray();
		}

		public BoneCollisionReactor(NamedCylinderCollider otherCollider, global::System.Collections.Generic.IList<global::FUnit.BoneCollisionReactions.ColliderBone> colliderBones, global::System.Collections.Generic.IList<global::FUnit.BoneCollisionReactions.ReactorBone> reactorBones, float hideDuration, float unhideDuration, float unhideDelay)
		{
			this.otherCollider = otherCollider;
			this.colliderBones = colliderBones.CopyToArray();
			this.reactorBones = reactorBones.CopyToArray();
			this.hideDuration = hideDuration;
			this.unhideDuration = unhideDuration;
			this.unhideDelay = unhideDelay;
		}

		public void SkipInterpolation()
		{
			interpolateTimeRemaining = 0f;
		}

		public void SkipUnhideDelay()
		{
			unhideDelayRemaining = 0f;
		}

		public void Initialize(global::UnityEngine.GameObject owner, global::System.Collections.Generic.IList<global::UnityEngine.GameObject> characterRoots)
		{
			otherBones = FindOtherBones(owner, characterRoots, otherCollider);
			if (colliderBones == null)
			{
				colliderBones = global::System.Array.Empty<ColliderBone>();
			}
			ReactorBone[] array = reactorBones;
			if (array == null)
			{
				reactorBones = global::System.Array.Empty<ReactorBone>();
				array = reactorBones;
			}
			int num = array.Length;
			startRotations = new global::UnityEngine.Quaternion[num];
			if (num >= 1)
			{
				long num2 = 0L;
				int num3 = 0;
				while (true)
				{
					global::UnityEngine.Transform transform = reactorBones[(nint)num2].transform;
					startRotations[(nint)num2] = transform.localRotation;
					if (num == num3 + 1)
					{
						break;
					}
					num2 = (uint)(num3 + 1);
					num3++;
				}
				interpolateTimeRemaining = 0f;
				isHiding = false;
			}
			else
			{
				interpolateTimeRemaining = 0f;
				isHiding = false;
			}
			static global::UnityEngine.Transform[] FindOtherBones(UnityEngine.Object obj, global::System.Collections.Generic.IList<global::UnityEngine.GameObject> list2, NamedCylinderCollider otherCollider)
			{
				global::System.Collections.Generic.List<global::UnityEngine.Transform> list = new global::System.Collections.Generic.List<global::UnityEngine.Transform>();
				int count = list2.Count;
				if (count >= 1)
				{
					int num4 = 0;
					while (true)
					{
						global::UnityEngine.GameObject gameObject = list2[num4];
						if (!(gameObject == obj))
						{
							global::UnityEngine.Transform transform2 = gameObject.FindChildByName(otherCollider.boneName);
							if (transform2 != null)
							{
								list.Add(transform2);
							}
						}
						if (num4 + 1 == count)
						{
							break;
						}
						num4++;
					}
					return list.ToArray();
				}
				return list.ToArray();
			}
		}

		public void Apply(float deltaTime)
		{
			_003C_003Ec__DisplayClass14_0 obj = new _003C_003Ec__DisplayClass14_0
			{
				_003C_003E4__this = this,
				deltaTime = deltaTime
			};
			_003CApply_003Eg__CheckForCollision_007C14_0(ref obj);
			_003CApply_003Eg__UpdateReaction_007C14_1(ref obj);
		}

		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private void _003CApply_003Eg__CheckForCollision_007C14_0(ref _003C_003Ec__DisplayClass14_0 P_0)
		{
			int num;
			if (IsForcingUnhidden)
			{
				num = (isHiding ? 1 : 0);
			}
			else
			{
				int num2;
				if (IsForcingHidden)
				{
					num2 = (isHiding ? 1 : 0);
				}
				else
				{
					bool flag = _003CApply_003Eg__IsColliding_007C14_2(ref P_0);
					bool flag2 = isHiding;
					if (!flag)
					{
						num = (flag2 ? 1 : 0);
						goto IL_0111;
					}
					num2 = (flag2 ? 1 : 0);
				}
				if (num2 == 0)
				{
					_003CApply_003Eg__StartHiding_007C14_3(ref P_0);
				}
				unhideDelayRemaining = unhideDelay;
				return;
			}
			IL_0111:
			if (num != 0)
			{
				float num3 = unhideDelayRemaining;
				float num4 = P_0.deltaTime;
				unhideDelayRemaining = num3 - num4;
				if (num3 - num4 < 0.0001f)
				{
					float num5 = unhideDuration;
					unhideDelayRemaining = 0f;
					isHiding = false;
					interpolateTimeRemaining = num5;
					interpolationNormalizer = ((!(num5 > 0.0001f)) ? 1f : (1f / num5));
				}
			}
		}

		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private void _003CApply_003Eg__UpdateReaction_007C14_1(ref _003C_003Ec__DisplayClass14_0 P_0)
		{
			if (interpolateTimeRemaining > 0.0001f)
			{
				_003CApply_003Eg__InterpolateBones_007C14_6(ref P_0);
			}
			else if (isHiding)
			{
				_003CApply_003Eg__ApplyHideRotations_007C14_7(reactorBones);
			}
		}

		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private bool _003CApply_003Eg__IsColliding_007C14_2(ref _003C_003Ec__DisplayClass14_0 P_0)
		{
			global::UnityEngine.Transform[] array = otherBones;
			int num = array.Length;
			if (num < 1)
			{
				return num > 0;
			}
			bool result = num > 0;
			int num2 = 0;
			long num3 = 0L;
			int num8;
			while (true)
			{
				global::UnityEngine.Transform transform = array[(nint)num3].transform;
				global::UnityEngine.Vector3 worldSpaceOrigin = otherCollider.GetWorldSpaceOrigin(transform);
				ColliderBone[] array2 = colliderBones;
				int num4 = array2.Length;
				if (num4 >= 1)
				{
					long num5 = 0L;
					uint num6 = (uint)num4;
					while (true)
					{
						if ((uint)num5 >= num6)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						ColliderBone colliderBone = array2[(nint)num5];
						global::UnityEngine.Vector3 worldSpaceOrigin2 = colliderBone.GetWorldSpaceOrigin();
						if (otherCollider.CheckForCollision(transform, worldSpaceOrigin, worldSpaceOrigin2, colliderBone.radius))
						{
							return result;
						}
						int num7 = array2.Length;
						if (num5 + 1L >= num7)
						{
							break;
						}
						num5++;
						num6 = (uint)num7;
					}
				}
				num8 = array.Length;
				if (num2 + 1 >= num8)
				{
					break;
				}
				ulong num9 = (uint)(num2 + 1);
				int num10 = num2 + 1;
				result = num2 + 1 < num8;
				num2 = num10;
				num3 = (long)num9;
			}
			return num2 + 1 < num8;
		}

		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private void _003CApply_003Eg__StartHiding_007C14_3(ref _003C_003Ec__DisplayClass14_0 P_0)
		{
			float num = hideDuration;
			ReactorBone[] array = reactorBones;
			isHiding = true;
			interpolateTimeRemaining = num;
			interpolationNormalizer = ((!(num > 0.0001f)) ? 1f : (1f / num));
			int num2 = array.Length;
			if (num2 < 1)
			{
				return;
			}
			long num3 = 0L;
			int num4 = 0;
			while (true)
			{
				global::UnityEngine.Transform transform = array[(nint)num3].transform;
				startRotations[(nint)num3] = transform.localRotation;
				if (num2 == num4 + 1)
				{
					return;
				}
				array = reactorBones;
				if (array == null)
				{
					break;
				}
				num3 = (uint)(num4 + 1);
				num4++;
			}
			throw new global::System.NullReferenceException();
		}

		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private void _003CApply_003Eg__InterpolateBones_007C14_6(ref _003C_003Ec__DisplayClass14_0 P_0)
		{
			float num = P_0.deltaTime;
			float num2 = interpolateTimeRemaining;
			float num3 = interpolationNormalizer;
			bool flag = isHiding;
			interpolateTimeRemaining = num2 - num;
			ReactorBone[] array = reactorBones;
			if (flag)
			{
				int num4 = array.Length;
				if (num4 < 1)
				{
					return;
				}
				long num5 = 0L;
				while (true)
				{
					global::UnityEngine.Quaternion[] array2 = startRotations;
					if ((uint)num5 >= (uint)array2.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if ((uint)num5 >= (uint)array.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					global::UnityEngine.Quaternion startRotation = array2[(nint)num5];
					ref ReactorBone reference = ref array[(nint)num5];
					float num6 = 1f - (num2 - num) * num3;
					float num7 = 0f;
					float num8 = num6;
					uint num9 = (uint)global::System.BitConverter.SingleToInt32Bits(num8);
					uint num10 = (uint)global::System.BitConverter.SingleToInt32Bits(num7);
					float num11 = ((num8 == num7) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 & num10)) : (((num9 & 0x7FFFFFFF) > 2139095040 && (num9 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040 && (num10 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num9 & 0x7FFFFFFF) > 2139095040) ? (((num10 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num10)) : (((num10 & 0x7FFFFFFF) > 2139095040) ? (((num9 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num9)) : ((!(num8 > num7)) ? num7 : num8))))));
					float num12 = 1f;
					float num13 = num11;
					uint num14 = (uint)global::System.BitConverter.SingleToInt32Bits(num13);
					uint num15 = (uint)global::System.BitConverter.SingleToInt32Bits(num12);
					float num16 = ((num13 == num12) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | num15)) : (((num14 & 0x7FFFFFFF) > 2139095040 && (num14 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | 0x400000)) : (((num15 & 0x7FFFFFFF) > 2139095040 && (num15 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | 0x400000)) : (((num14 & 0x7FFFFFFF) > 2139095040) ? (((num15 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num15)) : (((num15 & 0x7FFFFFFF) > 2139095040) ? (((num14 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num14)) : ((!(num13 < num12)) ? num12 : num13))))));
					float num17 = 0f;
					float num18 = num16;
					uint num19 = (uint)global::System.BitConverter.SingleToInt32Bits(num18);
					uint num20 = (uint)global::System.BitConverter.SingleToInt32Bits(num17);
					float num21 = ((num18 == num17) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 & num20)) : (((num19 & 0x7FFFFFFF) > 2139095040 && (num19 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | 0x400000)) : (((num20 & 0x7FFFFFFF) > 2139095040 && (num20 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num20 | 0x400000)) : (((num19 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | 0x400000)) : (((num20 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num20 | 0x400000)) : ((!(num18 > num17)) ? num17 : num18))))));
					float num22 = 1f - (num2 - num) * num3;
					float num23 = 0f;
					float num24 = num22;
					uint num25 = (uint)global::System.BitConverter.SingleToInt32Bits(num24);
					uint num26 = (uint)global::System.BitConverter.SingleToInt32Bits(num23);
					float num27 = ((num24 == num23) ? global::System.BitConverter.Int32BitsToSingle((int)(num25 & num26)) : (((num25 & 0x7FFFFFFF) > 2139095040 && (num25 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num25 | 0x400000)) : (((num26 & 0x7FFFFFFF) > 2139095040 && (num26 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num26 | 0x400000)) : (((num25 & 0x7FFFFFFF) > 2139095040) ? (((num26 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num25 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num26)) : (((num26 & 0x7FFFFFFF) > 2139095040) ? (((num25 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num26 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num25)) : ((!(num24 > num23)) ? num23 : num24))))));
					float num28 = 1f;
					float num29 = num27;
					uint num30 = (uint)global::System.BitConverter.SingleToInt32Bits(num29);
					uint num31 = (uint)global::System.BitConverter.SingleToInt32Bits(num28);
					float num32 = ((num29 == num28) ? global::System.BitConverter.Int32BitsToSingle((int)(num30 | num31)) : (((num30 & 0x7FFFFFFF) > 2139095040 && (num30 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num30 | 0x400000)) : (((num31 & 0x7FFFFFFF) > 2139095040 && (num31 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num31 | 0x400000)) : (((num30 & 0x7FFFFFFF) > 2139095040) ? (((num31 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num30 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num31)) : (((num31 & 0x7FFFFFFF) > 2139095040) ? (((num30 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num31 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num30)) : ((!(num29 < num28)) ? num28 : num29))))));
					float num33 = 0f;
					float num34 = num32;
					uint num35 = (uint)global::System.BitConverter.SingleToInt32Bits(num34);
					uint num36 = (uint)global::System.BitConverter.SingleToInt32Bits(num33);
					float num37 = num21 * (((num34 == num33) ? global::System.BitConverter.Int32BitsToSingle((int)(num35 & num36)) : (((num35 & 0x7FFFFFFF) > 2139095040 && (num35 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num35 | 0x400000)) : (((num36 & 0x7FFFFFFF) > 2139095040 && (num36 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num36 | 0x400000)) : (((num35 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num35 | 0x400000)) : (((num36 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num36 | 0x400000)) : ((!(num34 > num33)) ? num33 : num34)))))) * 3f);
					float num38 = 1f - (num2 - num) * num3;
					float num39 = 0f;
					float num40 = num38;
					uint num41 = (uint)global::System.BitConverter.SingleToInt32Bits(num40);
					uint num42 = (uint)global::System.BitConverter.SingleToInt32Bits(num39);
					float num43 = ((num40 == num39) ? global::System.BitConverter.Int32BitsToSingle((int)(num41 & num42)) : (((num41 & 0x7FFFFFFF) > 2139095040 && (num41 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num41 | 0x400000)) : (((num42 & 0x7FFFFFFF) > 2139095040 && (num42 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num42 | 0x400000)) : (((num41 & 0x7FFFFFFF) > 2139095040) ? (((num42 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num41 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num42)) : (((num42 & 0x7FFFFFFF) > 2139095040) ? (((num41 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num42 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num41)) : ((!(num40 > num39)) ? num39 : num40))))));
					float num44 = 1f;
					float num45 = num43;
					uint num46 = (uint)global::System.BitConverter.SingleToInt32Bits(num45);
					uint num47 = (uint)global::System.BitConverter.SingleToInt32Bits(num44);
					float num48 = ((num45 == num44) ? global::System.BitConverter.Int32BitsToSingle((int)(num46 | num47)) : (((num46 & 0x7FFFFFFF) > 2139095040 && (num46 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num46 | 0x400000)) : (((num47 & 0x7FFFFFFF) > 2139095040 && (num47 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num47 | 0x400000)) : (((num46 & 0x7FFFFFFF) > 2139095040) ? (((num47 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num46 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num47)) : (((num47 & 0x7FFFFFFF) > 2139095040) ? (((num46 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num47 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num46)) : ((!(num45 < num44)) ? num44 : num45))))));
					float num49 = 0f;
					float num50 = num48;
					uint num51 = (uint)global::System.BitConverter.SingleToInt32Bits(num50);
					uint num52 = (uint)global::System.BitConverter.SingleToInt32Bits(num49);
					float num53 = ((num50 == num49) ? global::System.BitConverter.Int32BitsToSingle((int)(num51 & num52)) : (((num51 & 0x7FFFFFFF) > 2139095040 && (num51 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num51 | 0x400000)) : (((num52 & 0x7FFFFFFF) > 2139095040 && (num52 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num52 | 0x400000)) : (((num51 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num51 | 0x400000)) : (((num52 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num52 | 0x400000)) : ((!(num50 > num49)) ? num49 : num50))))));
					float num54 = 1f - (num2 - num) * num3;
					float num55 = 0f;
					float num56 = num54;
					uint num57 = (uint)global::System.BitConverter.SingleToInt32Bits(num56);
					uint num58 = (uint)global::System.BitConverter.SingleToInt32Bits(num55);
					float num59 = ((num56 == num55) ? global::System.BitConverter.Int32BitsToSingle((int)(num57 & num58)) : (((num57 & 0x7FFFFFFF) > 2139095040 && (num57 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num57 | 0x400000)) : (((num58 & 0x7FFFFFFF) > 2139095040 && (num58 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num58 | 0x400000)) : (((num57 & 0x7FFFFFFF) > 2139095040) ? (((num58 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num57 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num58)) : (((num58 & 0x7FFFFFFF) > 2139095040) ? (((num57 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num58 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num57)) : ((!(num56 > num55)) ? num55 : num56))))));
					float num60 = 1f;
					float num61 = num59;
					uint num62 = (uint)global::System.BitConverter.SingleToInt32Bits(num61);
					uint num63 = (uint)global::System.BitConverter.SingleToInt32Bits(num60);
					float num64 = ((num61 == num60) ? global::System.BitConverter.Int32BitsToSingle((int)(num62 | num63)) : (((num62 & 0x7FFFFFFF) > 2139095040 && (num62 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num62 | 0x400000)) : (((num63 & 0x7FFFFFFF) > 2139095040 && (num63 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num63 | 0x400000)) : (((num62 & 0x7FFFFFFF) > 2139095040) ? (((num63 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num62 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num63)) : (((num63 & 0x7FFFFFFF) > 2139095040) ? (((num62 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num63 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num62)) : ((!(num61 < num60)) ? num60 : num61))))));
					float num65 = 0f;
					float num66 = num64;
					uint num67 = (uint)global::System.BitConverter.SingleToInt32Bits(num66);
					uint num68 = (uint)global::System.BitConverter.SingleToInt32Bits(num65);
					float num69 = ((num66 == num65) ? global::System.BitConverter.Int32BitsToSingle((int)(num67 & num68)) : (((num67 & 0x7FFFFFFF) > 2139095040 && (num67 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num67 | 0x400000)) : (((num68 & 0x7FFFFFFF) > 2139095040 && (num68 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num68 | 0x400000)) : (((num67 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num67 | 0x400000)) : (((num68 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num68 | 0x400000)) : ((!(num66 > num65)) ? num65 : num66))))));
					float num70 = 1f - (num2 - num) * num3;
					float num71 = 0f;
					float num72 = num70;
					uint num73 = (uint)global::System.BitConverter.SingleToInt32Bits(num72);
					uint num74 = (uint)global::System.BitConverter.SingleToInt32Bits(num71);
					float num75 = ((num72 == num71) ? global::System.BitConverter.Int32BitsToSingle((int)(num73 & num74)) : (((num73 & 0x7FFFFFFF) > 2139095040 && (num73 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num73 | 0x400000)) : (((num74 & 0x7FFFFFFF) > 2139095040 && (num74 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num74 | 0x400000)) : (((num73 & 0x7FFFFFFF) > 2139095040) ? (((num74 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num73 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num74)) : (((num74 & 0x7FFFFFFF) > 2139095040) ? (((num73 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num74 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num73)) : ((!(num72 > num71)) ? num71 : num72))))));
					float num76 = 1f;
					float num77 = num75;
					uint num78 = (uint)global::System.BitConverter.SingleToInt32Bits(num77);
					uint num79 = (uint)global::System.BitConverter.SingleToInt32Bits(num76);
					float num80 = ((num77 == num76) ? global::System.BitConverter.Int32BitsToSingle((int)(num78 | num79)) : (((num78 & 0x7FFFFFFF) > 2139095040 && (num78 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num78 | 0x400000)) : (((num79 & 0x7FFFFFFF) > 2139095040 && (num79 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num79 | 0x400000)) : (((num78 & 0x7FFFFFFF) > 2139095040) ? (((num79 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num78 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num79)) : (((num79 & 0x7FFFFFFF) > 2139095040) ? (((num78 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num79 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num78)) : ((!(num77 < num76)) ? num76 : num77))))));
					float num81 = 0f;
					float num82 = num80;
					uint num83 = (uint)global::System.BitConverter.SingleToInt32Bits(num82);
					uint num84 = (uint)global::System.BitConverter.SingleToInt32Bits(num81);
					float num85 = ((num82 == num81) ? global::System.BitConverter.Int32BitsToSingle((int)(num83 & num84)) : (((num83 & 0x7FFFFFFF) > 2139095040 && (num83 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num83 | 0x400000)) : (((num84 & 0x7FFFFFFF) > 2139095040 && (num84 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num84 | 0x400000)) : (((num83 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num83 | 0x400000)) : (((num84 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num84 | 0x400000)) : ((!(num82 > num81)) ? num81 : num82))))));
					float num86 = 1f - (num2 - num) * num3;
					float num87 = 0f;
					float num88 = num86;
					uint num89 = (uint)global::System.BitConverter.SingleToInt32Bits(num88);
					uint num90 = (uint)global::System.BitConverter.SingleToInt32Bits(num87);
					float num91 = ((num88 == num87) ? global::System.BitConverter.Int32BitsToSingle((int)(num89 & num90)) : (((num89 & 0x7FFFFFFF) > 2139095040 && (num89 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num89 | 0x400000)) : (((num90 & 0x7FFFFFFF) > 2139095040 && (num90 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num90 | 0x400000)) : (((num89 & 0x7FFFFFFF) > 2139095040) ? (((num90 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num89 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num90)) : (((num90 & 0x7FFFFFFF) > 2139095040) ? (((num89 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num90 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num89)) : ((!(num88 > num87)) ? num87 : num88))))));
					float num92 = 1f;
					float num93 = num91;
					uint num94 = (uint)global::System.BitConverter.SingleToInt32Bits(num93);
					uint num95 = (uint)global::System.BitConverter.SingleToInt32Bits(num92);
					float num96 = ((num93 == num92) ? global::System.BitConverter.Int32BitsToSingle((int)(num94 | num95)) : (((num94 & 0x7FFFFFFF) > 2139095040 && (num94 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num94 | 0x400000)) : (((num95 & 0x7FFFFFFF) > 2139095040 && (num95 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num95 | 0x400000)) : (((num94 & 0x7FFFFFFF) > 2139095040) ? (((num95 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num94 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num95)) : (((num95 & 0x7FFFFFFF) > 2139095040) ? (((num94 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num95 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num94)) : ((!(num93 < num92)) ? num92 : num93))))));
					float num97 = 0f;
					float num98 = num96;
					uint num99 = (uint)global::System.BitConverter.SingleToInt32Bits(num98);
					uint num100 = (uint)global::System.BitConverter.SingleToInt32Bits(num97);
					float num101 = num37 - num53 * (num69 * (num85 + ((num98 == num97) ? global::System.BitConverter.Int32BitsToSingle((int)(num99 & num100)) : (((num99 & 0x7FFFFFFF) > 2139095040 && (num99 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num99 | 0x400000)) : (((num100 & 0x7FFFFFFF) > 2139095040 && (num100 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num100 | 0x400000)) : (((num99 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num99 | 0x400000)) : (((num100 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num100 | 0x400000)) : ((!(num98 > num97)) ? num97 : num98))))))));
					float num102 = 1f - (num2 - num) * num3;
					float num103 = 0f;
					float num104 = num102;
					uint num105 = (uint)global::System.BitConverter.SingleToInt32Bits(num104);
					uint num106 = (uint)global::System.BitConverter.SingleToInt32Bits(num103);
					float num107 = ((num104 == num103) ? global::System.BitConverter.Int32BitsToSingle((int)(num105 & num106)) : (((num105 & 0x7FFFFFFF) > 2139095040 && (num105 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num105 | 0x400000)) : (((num106 & 0x7FFFFFFF) > 2139095040 && (num106 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num106 | 0x400000)) : (((num105 & 0x7FFFFFFF) > 2139095040) ? (((num106 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num105 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num106)) : (((num106 & 0x7FFFFFFF) > 2139095040) ? (((num105 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num106 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num105)) : ((!(num104 > num103)) ? num103 : num104))))));
					float num108 = 1f;
					float num109 = num107;
					uint num110 = (uint)global::System.BitConverter.SingleToInt32Bits(num109);
					uint num111 = (uint)global::System.BitConverter.SingleToInt32Bits(num108);
					float num112 = ((num109 == num108) ? global::System.BitConverter.Int32BitsToSingle((int)(num110 | num111)) : (((num110 & 0x7FFFFFFF) > 2139095040 && (num110 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num110 | 0x400000)) : (((num111 & 0x7FFFFFFF) > 2139095040 && (num111 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num111 | 0x400000)) : (((num110 & 0x7FFFFFFF) > 2139095040) ? (((num111 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num110 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num111)) : (((num111 & 0x7FFFFFFF) > 2139095040) ? (((num110 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num111 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num110)) : ((!(num109 < num108)) ? num108 : num109))))));
					float num113 = 0f;
					float num114 = num112;
					uint num115 = (uint)global::System.BitConverter.SingleToInt32Bits(num114);
					uint num116 = (uint)global::System.BitConverter.SingleToInt32Bits(num113);
					float num117 = ((num114 == num113) ? global::System.BitConverter.Int32BitsToSingle((int)(num115 & num116)) : (((num115 & 0x7FFFFFFF) > 2139095040 && (num115 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num115 | 0x400000)) : (((num116 & 0x7FFFFFFF) > 2139095040 && (num116 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num116 | 0x400000)) : (((num115 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num115 | 0x400000)) : (((num116 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num116 | 0x400000)) : ((!(num114 > num113)) ? num113 : num114))))));
					float num118 = 1f - (num2 - num) * num3;
					float num119 = 0f;
					float num120 = num118;
					uint num121 = (uint)global::System.BitConverter.SingleToInt32Bits(num120);
					uint num122 = (uint)global::System.BitConverter.SingleToInt32Bits(num119);
					float num123 = ((num120 == num119) ? global::System.BitConverter.Int32BitsToSingle((int)(num121 & num122)) : (((num121 & 0x7FFFFFFF) > 2139095040 && (num121 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num121 | 0x400000)) : (((num122 & 0x7FFFFFFF) > 2139095040 && (num122 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num122 | 0x400000)) : (((num121 & 0x7FFFFFFF) > 2139095040) ? (((num122 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num121 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num122)) : (((num122 & 0x7FFFFFFF) > 2139095040) ? (((num121 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num122 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num121)) : ((!(num120 > num119)) ? num119 : num120))))));
					float num124 = 1f;
					float num125 = num123;
					uint num126 = (uint)global::System.BitConverter.SingleToInt32Bits(num125);
					uint num127 = (uint)global::System.BitConverter.SingleToInt32Bits(num124);
					float num128 = ((num125 == num124) ? global::System.BitConverter.Int32BitsToSingle((int)(num126 | num127)) : (((num126 & 0x7FFFFFFF) > 2139095040 && (num126 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num126 | 0x400000)) : (((num127 & 0x7FFFFFFF) > 2139095040 && (num127 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num127 | 0x400000)) : (((num126 & 0x7FFFFFFF) > 2139095040) ? (((num127 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num126 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num127)) : (((num127 & 0x7FFFFFFF) > 2139095040) ? (((num126 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num127 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num126)) : ((!(num125 < num124)) ? num124 : num125))))));
					float num129 = 0f;
					float num130 = num128;
					uint num131 = (uint)global::System.BitConverter.SingleToInt32Bits(num130);
					uint num132 = (uint)global::System.BitConverter.SingleToInt32Bits(num129);
					float num133 = num117 * (((num130 == num129) ? global::System.BitConverter.Int32BitsToSingle((int)(num131 & num132)) : (((num131 & 0x7FFFFFFF) > 2139095040 && (num131 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num131 | 0x400000)) : (((num132 & 0x7FFFFFFF) > 2139095040 && (num132 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num132 | 0x400000)) : (((num131 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num131 | 0x400000)) : (((num132 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num132 | 0x400000)) : ((!(num130 > num129)) ? num129 : num130)))))) * 3f);
					float num134 = 1f - (num2 - num) * num3;
					float num135 = 0f;
					float num136 = num134;
					uint num137 = (uint)global::System.BitConverter.SingleToInt32Bits(num136);
					uint num138 = (uint)global::System.BitConverter.SingleToInt32Bits(num135);
					float num139 = ((num136 == num135) ? global::System.BitConverter.Int32BitsToSingle((int)(num137 & num138)) : (((num137 & 0x7FFFFFFF) > 2139095040 && (num137 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num137 | 0x400000)) : (((num138 & 0x7FFFFFFF) > 2139095040 && (num138 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num138 | 0x400000)) : (((num137 & 0x7FFFFFFF) > 2139095040) ? (((num138 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num137 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num138)) : (((num138 & 0x7FFFFFFF) > 2139095040) ? (((num137 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num138 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num137)) : ((!(num136 > num135)) ? num135 : num136))))));
					float num140 = 1f;
					float num141 = num139;
					uint num142 = (uint)global::System.BitConverter.SingleToInt32Bits(num141);
					uint num143 = (uint)global::System.BitConverter.SingleToInt32Bits(num140);
					float num144 = ((num141 == num140) ? global::System.BitConverter.Int32BitsToSingle((int)(num142 | num143)) : (((num142 & 0x7FFFFFFF) > 2139095040 && (num142 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num142 | 0x400000)) : (((num143 & 0x7FFFFFFF) > 2139095040 && (num143 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num143 | 0x400000)) : (((num142 & 0x7FFFFFFF) > 2139095040) ? (((num143 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num142 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num143)) : (((num143 & 0x7FFFFFFF) > 2139095040) ? (((num142 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num143 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num142)) : ((!(num141 < num140)) ? num140 : num141))))));
					float num145 = 0f;
					float num146 = num144;
					uint num147 = (uint)global::System.BitConverter.SingleToInt32Bits(num146);
					uint num148 = (uint)global::System.BitConverter.SingleToInt32Bits(num145);
					float num149 = ((num146 == num145) ? global::System.BitConverter.Int32BitsToSingle((int)(num147 & num148)) : (((num147 & 0x7FFFFFFF) > 2139095040 && (num147 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num147 | 0x400000)) : (((num148 & 0x7FFFFFFF) > 2139095040 && (num148 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num148 | 0x400000)) : (((num147 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num147 | 0x400000)) : (((num148 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num148 | 0x400000)) : ((!(num146 > num145)) ? num145 : num146))))));
					float num150 = 1f - (num2 - num) * num3;
					float num151 = 0f;
					float num152 = num150;
					uint num153 = (uint)global::System.BitConverter.SingleToInt32Bits(num152);
					uint num154 = (uint)global::System.BitConverter.SingleToInt32Bits(num151);
					float num155 = ((num152 == num151) ? global::System.BitConverter.Int32BitsToSingle((int)(num153 & num154)) : (((num153 & 0x7FFFFFFF) > 2139095040 && (num153 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num153 | 0x400000)) : (((num154 & 0x7FFFFFFF) > 2139095040 && (num154 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num154 | 0x400000)) : (((num153 & 0x7FFFFFFF) > 2139095040) ? (((num154 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num153 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num154)) : (((num154 & 0x7FFFFFFF) > 2139095040) ? (((num153 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num154 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num153)) : ((!(num152 > num151)) ? num151 : num152))))));
					float num156 = 1f;
					float num157 = num155;
					uint num158 = (uint)global::System.BitConverter.SingleToInt32Bits(num157);
					uint num159 = (uint)global::System.BitConverter.SingleToInt32Bits(num156);
					float num160 = ((num157 == num156) ? global::System.BitConverter.Int32BitsToSingle((int)(num158 | num159)) : (((num158 & 0x7FFFFFFF) > 2139095040 && (num158 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num158 | 0x400000)) : (((num159 & 0x7FFFFFFF) > 2139095040 && (num159 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num159 | 0x400000)) : (((num158 & 0x7FFFFFFF) > 2139095040) ? (((num159 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num158 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num159)) : (((num159 & 0x7FFFFFFF) > 2139095040) ? (((num158 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num159 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num158)) : ((!(num157 < num156)) ? num156 : num157))))));
					float num161 = 0f;
					float num162 = num160;
					uint num163 = (uint)global::System.BitConverter.SingleToInt32Bits(num162);
					uint num164 = (uint)global::System.BitConverter.SingleToInt32Bits(num161);
					float num165 = ((num162 == num161) ? global::System.BitConverter.Int32BitsToSingle((int)(num163 & num164)) : (((num163 & 0x7FFFFFFF) > 2139095040 && (num163 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num163 | 0x400000)) : (((num164 & 0x7FFFFFFF) > 2139095040 && (num164 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num164 | 0x400000)) : (((num163 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num163 | 0x400000)) : (((num164 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num164 | 0x400000)) : ((!(num162 > num161)) ? num161 : num162))))));
					float num166 = 1f - (num2 - num) * num3;
					float num167 = 0f;
					float num168 = num166;
					uint num169 = (uint)global::System.BitConverter.SingleToInt32Bits(num168);
					uint num170 = (uint)global::System.BitConverter.SingleToInt32Bits(num167);
					float num171 = ((num168 == num167) ? global::System.BitConverter.Int32BitsToSingle((int)(num169 & num170)) : (((num169 & 0x7FFFFFFF) > 2139095040 && (num169 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num169 | 0x400000)) : (((num170 & 0x7FFFFFFF) > 2139095040 && (num170 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num170 | 0x400000)) : (((num169 & 0x7FFFFFFF) > 2139095040) ? (((num170 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num169 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num170)) : (((num170 & 0x7FFFFFFF) > 2139095040) ? (((num169 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num170 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num169)) : ((!(num168 > num167)) ? num167 : num168))))));
					float num172 = 1f;
					float num173 = num171;
					uint num174 = (uint)global::System.BitConverter.SingleToInt32Bits(num173);
					uint num175 = (uint)global::System.BitConverter.SingleToInt32Bits(num172);
					float num176 = ((num173 == num172) ? global::System.BitConverter.Int32BitsToSingle((int)(num174 | num175)) : (((num174 & 0x7FFFFFFF) > 2139095040 && (num174 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num174 | 0x400000)) : (((num175 & 0x7FFFFFFF) > 2139095040 && (num175 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num175 | 0x400000)) : (((num174 & 0x7FFFFFFF) > 2139095040) ? (((num175 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num174 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num175)) : (((num175 & 0x7FFFFFFF) > 2139095040) ? (((num174 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num175 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num174)) : ((!(num173 < num172)) ? num172 : num173))))));
					float num177 = 0f;
					float num178 = num176;
					uint num179 = (uint)global::System.BitConverter.SingleToInt32Bits(num178);
					uint num180 = (uint)global::System.BitConverter.SingleToInt32Bits(num177);
					float num181 = ((num178 == num177) ? global::System.BitConverter.Int32BitsToSingle((int)(num179 & num180)) : (((num179 & 0x7FFFFFFF) > 2139095040 && (num179 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num179 | 0x400000)) : (((num180 & 0x7FFFFFFF) > 2139095040 && (num180 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num180 | 0x400000)) : (((num179 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num179 | 0x400000)) : (((num180 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num180 | 0x400000)) : ((!(num178 > num177)) ? num177 : num178))))));
					float num182 = 1f - (num2 - num) * num3;
					float num183 = 0f;
					float num184 = num182;
					uint num185 = (uint)global::System.BitConverter.SingleToInt32Bits(num184);
					uint num186 = (uint)global::System.BitConverter.SingleToInt32Bits(num183);
					float num187 = ((num184 == num183) ? global::System.BitConverter.Int32BitsToSingle((int)(num185 & num186)) : (((num185 & 0x7FFFFFFF) > 2139095040 && (num185 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num185 | 0x400000)) : (((num186 & 0x7FFFFFFF) > 2139095040 && (num186 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num186 | 0x400000)) : (((num185 & 0x7FFFFFFF) > 2139095040) ? (((num186 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num185 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num186)) : (((num186 & 0x7FFFFFFF) > 2139095040) ? (((num185 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num186 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num185)) : ((!(num184 > num183)) ? num183 : num184))))));
					float num188 = 1f;
					float num189 = num187;
					uint num190 = (uint)global::System.BitConverter.SingleToInt32Bits(num189);
					uint num191 = (uint)global::System.BitConverter.SingleToInt32Bits(num188);
					float num192 = ((num189 == num188) ? global::System.BitConverter.Int32BitsToSingle((int)(num190 | num191)) : (((num190 & 0x7FFFFFFF) > 2139095040 && (num190 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num190 | 0x400000)) : (((num191 & 0x7FFFFFFF) > 2139095040 && (num191 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num191 | 0x400000)) : (((num190 & 0x7FFFFFFF) > 2139095040) ? (((num191 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num190 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num191)) : (((num191 & 0x7FFFFFFF) > 2139095040) ? (((num190 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num191 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num190)) : ((!(num189 < num188)) ? num188 : num189))))));
					float num193 = 0f;
					float num194 = num192;
					uint num195 = (uint)global::System.BitConverter.SingleToInt32Bits(num194);
					uint num196 = (uint)global::System.BitConverter.SingleToInt32Bits(num193);
					reference.InterpolateToHideRotation(startRotation, num101 + (1f - (num133 - num149 * (num165 * (num181 + ((num194 == num193) ? global::System.BitConverter.Int32BitsToSingle((int)(num195 & num196)) : (((num195 & 0x7FFFFFFF) > 2139095040 && (num195 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num195 | 0x400000)) : (((num196 & 0x7FFFFFFF) > 2139095040 && (num196 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num196 | 0x400000)) : (((num195 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num195 | 0x400000)) : (((num196 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num196 | 0x400000)) : ((!(num194 > num193)) ? num193 : num194)))))))))) * 0f);
					if ((uint)num4 == num5 + 1L)
					{
						return;
					}
					array = reactorBones;
					if (array == null)
					{
						break;
					}
					num5++;
				}
				throw new global::System.NullReferenceException();
			}
			int num197 = array.Length;
			if (num197 < 1)
			{
				return;
			}
			long num198 = 0L;
			uint num199 = (uint)num197;
			while (true)
			{
				if ((uint)num198 >= num199)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				ReactorBone reactorBone = array[(nint)num198];
				float num200 = 1f - (num2 - num) * num3;
				float num201 = 0f;
				float num202 = num200;
				uint num203 = (uint)global::System.BitConverter.SingleToInt32Bits(num202);
				uint num204 = (uint)global::System.BitConverter.SingleToInt32Bits(num201);
				float num205 = ((num202 == num201) ? global::System.BitConverter.Int32BitsToSingle((int)(num203 & num204)) : (((num203 & 0x7FFFFFFF) > 2139095040 && (num203 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num203 | 0x400000)) : (((num204 & 0x7FFFFFFF) > 2139095040 && (num204 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num204 | 0x400000)) : (((num203 & 0x7FFFFFFF) > 2139095040) ? (((num204 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num203 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num204)) : (((num204 & 0x7FFFFFFF) > 2139095040) ? (((num203 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num204 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num203)) : ((!(num202 > num201)) ? num201 : num202))))));
				float num206 = 1f;
				float num207 = num205;
				uint num208 = (uint)global::System.BitConverter.SingleToInt32Bits(num207);
				uint num209 = (uint)global::System.BitConverter.SingleToInt32Bits(num206);
				float num210 = ((num207 == num206) ? global::System.BitConverter.Int32BitsToSingle((int)(num208 | num209)) : (((num208 & 0x7FFFFFFF) > 2139095040 && (num208 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num208 | 0x400000)) : (((num209 & 0x7FFFFFFF) > 2139095040 && (num209 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num209 | 0x400000)) : (((num208 & 0x7FFFFFFF) > 2139095040) ? (((num209 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num208 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num209)) : (((num209 & 0x7FFFFFFF) > 2139095040) ? (((num208 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num209 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num208)) : ((!(num207 < num206)) ? num206 : num207))))));
				float num211 = 0f;
				float num212 = num210;
				uint num213 = (uint)global::System.BitConverter.SingleToInt32Bits(num212);
				uint num214 = (uint)global::System.BitConverter.SingleToInt32Bits(num211);
				float num215 = ((num212 == num211) ? global::System.BitConverter.Int32BitsToSingle((int)(num213 & num214)) : (((num213 & 0x7FFFFFFF) > 2139095040 && (num213 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num213 | 0x400000)) : (((num214 & 0x7FFFFFFF) > 2139095040 && (num214 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num214 | 0x400000)) : (((num213 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num213 | 0x400000)) : (((num214 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num214 | 0x400000)) : ((!(num212 > num211)) ? num211 : num212))))));
				float num216 = 1f - (num2 - num) * num3;
				float num217 = 0f;
				float num218 = num216;
				uint num219 = (uint)global::System.BitConverter.SingleToInt32Bits(num218);
				uint num220 = (uint)global::System.BitConverter.SingleToInt32Bits(num217);
				float num221 = ((num218 == num217) ? global::System.BitConverter.Int32BitsToSingle((int)(num219 & num220)) : (((num219 & 0x7FFFFFFF) > 2139095040 && (num219 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num219 | 0x400000)) : (((num220 & 0x7FFFFFFF) > 2139095040 && (num220 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num220 | 0x400000)) : (((num219 & 0x7FFFFFFF) > 2139095040) ? (((num220 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num219 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num220)) : (((num220 & 0x7FFFFFFF) > 2139095040) ? (((num219 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num220 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num219)) : ((!(num218 > num217)) ? num217 : num218))))));
				float num222 = 1f;
				float num223 = num221;
				uint num224 = (uint)global::System.BitConverter.SingleToInt32Bits(num223);
				uint num225 = (uint)global::System.BitConverter.SingleToInt32Bits(num222);
				float num226 = ((num223 == num222) ? global::System.BitConverter.Int32BitsToSingle((int)(num224 | num225)) : (((num224 & 0x7FFFFFFF) > 2139095040 && (num224 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num224 | 0x400000)) : (((num225 & 0x7FFFFFFF) > 2139095040 && (num225 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num225 | 0x400000)) : (((num224 & 0x7FFFFFFF) > 2139095040) ? (((num225 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num224 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num225)) : (((num225 & 0x7FFFFFFF) > 2139095040) ? (((num224 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num225 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num224)) : ((!(num223 < num222)) ? num222 : num223))))));
				float num227 = 0f;
				float num228 = num226;
				uint num229 = (uint)global::System.BitConverter.SingleToInt32Bits(num228);
				uint num230 = (uint)global::System.BitConverter.SingleToInt32Bits(num227);
				float num231 = num215 * (((num228 == num227) ? global::System.BitConverter.Int32BitsToSingle((int)(num229 & num230)) : (((num229 & 0x7FFFFFFF) > 2139095040 && (num229 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num229 | 0x400000)) : (((num230 & 0x7FFFFFFF) > 2139095040 && (num230 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num230 | 0x400000)) : (((num229 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num229 | 0x400000)) : (((num230 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num230 | 0x400000)) : ((!(num228 > num227)) ? num227 : num228)))))) * 3f);
				float num232 = 1f - (num2 - num) * num3;
				float num233 = 0f;
				float num234 = num232;
				uint num235 = (uint)global::System.BitConverter.SingleToInt32Bits(num234);
				uint num236 = (uint)global::System.BitConverter.SingleToInt32Bits(num233);
				float num237 = ((num234 == num233) ? global::System.BitConverter.Int32BitsToSingle((int)(num235 & num236)) : (((num235 & 0x7FFFFFFF) > 2139095040 && (num235 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num235 | 0x400000)) : (((num236 & 0x7FFFFFFF) > 2139095040 && (num236 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num236 | 0x400000)) : (((num235 & 0x7FFFFFFF) > 2139095040) ? (((num236 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num235 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num236)) : (((num236 & 0x7FFFFFFF) > 2139095040) ? (((num235 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num236 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num235)) : ((!(num234 > num233)) ? num233 : num234))))));
				float num238 = 1f;
				float num239 = num237;
				uint num240 = (uint)global::System.BitConverter.SingleToInt32Bits(num239);
				uint num241 = (uint)global::System.BitConverter.SingleToInt32Bits(num238);
				float num242 = ((num239 == num238) ? global::System.BitConverter.Int32BitsToSingle((int)(num240 | num241)) : (((num240 & 0x7FFFFFFF) > 2139095040 && (num240 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num240 | 0x400000)) : (((num241 & 0x7FFFFFFF) > 2139095040 && (num241 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num241 | 0x400000)) : (((num240 & 0x7FFFFFFF) > 2139095040) ? (((num241 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num240 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num241)) : (((num241 & 0x7FFFFFFF) > 2139095040) ? (((num240 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num241 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num240)) : ((!(num239 < num238)) ? num238 : num239))))));
				float num243 = 0f;
				float num244 = num242;
				uint num245 = (uint)global::System.BitConverter.SingleToInt32Bits(num244);
				uint num246 = (uint)global::System.BitConverter.SingleToInt32Bits(num243);
				float num247 = ((num244 == num243) ? global::System.BitConverter.Int32BitsToSingle((int)(num245 & num246)) : (((num245 & 0x7FFFFFFF) > 2139095040 && (num245 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num245 | 0x400000)) : (((num246 & 0x7FFFFFFF) > 2139095040 && (num246 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num246 | 0x400000)) : (((num245 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num245 | 0x400000)) : (((num246 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num246 | 0x400000)) : ((!(num244 > num243)) ? num243 : num244))))));
				float num248 = 1f - (num2 - num) * num3;
				float num249 = 0f;
				float num250 = num248;
				uint num251 = (uint)global::System.BitConverter.SingleToInt32Bits(num250);
				uint num252 = (uint)global::System.BitConverter.SingleToInt32Bits(num249);
				float num253 = ((num250 == num249) ? global::System.BitConverter.Int32BitsToSingle((int)(num251 & num252)) : (((num251 & 0x7FFFFFFF) > 2139095040 && (num251 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num251 | 0x400000)) : (((num252 & 0x7FFFFFFF) > 2139095040 && (num252 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num252 | 0x400000)) : (((num251 & 0x7FFFFFFF) > 2139095040) ? (((num252 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num251 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num252)) : (((num252 & 0x7FFFFFFF) > 2139095040) ? (((num251 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num252 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num251)) : ((!(num250 > num249)) ? num249 : num250))))));
				float num254 = 1f;
				float num255 = num253;
				uint num256 = (uint)global::System.BitConverter.SingleToInt32Bits(num255);
				uint num257 = (uint)global::System.BitConverter.SingleToInt32Bits(num254);
				float num258 = ((num255 == num254) ? global::System.BitConverter.Int32BitsToSingle((int)(num256 | num257)) : (((num256 & 0x7FFFFFFF) > 2139095040 && (num256 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num256 | 0x400000)) : (((num257 & 0x7FFFFFFF) > 2139095040 && (num257 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num257 | 0x400000)) : (((num256 & 0x7FFFFFFF) > 2139095040) ? (((num257 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num256 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num257)) : (((num257 & 0x7FFFFFFF) > 2139095040) ? (((num256 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num257 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num256)) : ((!(num255 < num254)) ? num254 : num255))))));
				float num259 = 0f;
				float num260 = num258;
				uint num261 = (uint)global::System.BitConverter.SingleToInt32Bits(num260);
				uint num262 = (uint)global::System.BitConverter.SingleToInt32Bits(num259);
				float num263 = ((num260 == num259) ? global::System.BitConverter.Int32BitsToSingle((int)(num261 & num262)) : (((num261 & 0x7FFFFFFF) > 2139095040 && (num261 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num261 | 0x400000)) : (((num262 & 0x7FFFFFFF) > 2139095040 && (num262 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num262 | 0x400000)) : (((num261 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num261 | 0x400000)) : (((num262 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num262 | 0x400000)) : ((!(num260 > num259)) ? num259 : num260))))));
				float num264 = 1f - (num2 - num) * num3;
				float num265 = 0f;
				float num266 = num264;
				uint num267 = (uint)global::System.BitConverter.SingleToInt32Bits(num266);
				uint num268 = (uint)global::System.BitConverter.SingleToInt32Bits(num265);
				float num269 = ((num266 == num265) ? global::System.BitConverter.Int32BitsToSingle((int)(num267 & num268)) : (((num267 & 0x7FFFFFFF) > 2139095040 && (num267 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num267 | 0x400000)) : (((num268 & 0x7FFFFFFF) > 2139095040 && (num268 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num268 | 0x400000)) : (((num267 & 0x7FFFFFFF) > 2139095040) ? (((num268 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num267 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num268)) : (((num268 & 0x7FFFFFFF) > 2139095040) ? (((num267 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num268 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num267)) : ((!(num266 > num265)) ? num265 : num266))))));
				float num270 = 1f;
				float num271 = num269;
				uint num272 = (uint)global::System.BitConverter.SingleToInt32Bits(num271);
				uint num273 = (uint)global::System.BitConverter.SingleToInt32Bits(num270);
				float num274 = ((num271 == num270) ? global::System.BitConverter.Int32BitsToSingle((int)(num272 | num273)) : (((num272 & 0x7FFFFFFF) > 2139095040 && (num272 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num272 | 0x400000)) : (((num273 & 0x7FFFFFFF) > 2139095040 && (num273 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num273 | 0x400000)) : (((num272 & 0x7FFFFFFF) > 2139095040) ? (((num273 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num272 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num273)) : (((num273 & 0x7FFFFFFF) > 2139095040) ? (((num272 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num273 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num272)) : ((!(num271 < num270)) ? num270 : num271))))));
				float num275 = 0f;
				float num276 = num274;
				uint num277 = (uint)global::System.BitConverter.SingleToInt32Bits(num276);
				uint num278 = (uint)global::System.BitConverter.SingleToInt32Bits(num275);
				float num279 = ((num276 == num275) ? global::System.BitConverter.Int32BitsToSingle((int)(num277 & num278)) : (((num277 & 0x7FFFFFFF) > 2139095040 && (num277 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num277 | 0x400000)) : (((num278 & 0x7FFFFFFF) > 2139095040 && (num278 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num278 | 0x400000)) : (((num277 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num277 | 0x400000)) : (((num278 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num278 | 0x400000)) : ((!(num276 > num275)) ? num275 : num276))))));
				float num280 = 1f - (num2 - num) * num3;
				float num281 = 0f;
				float num282 = num280;
				uint num283 = (uint)global::System.BitConverter.SingleToInt32Bits(num282);
				uint num284 = (uint)global::System.BitConverter.SingleToInt32Bits(num281);
				float num285 = ((num282 == num281) ? global::System.BitConverter.Int32BitsToSingle((int)(num283 & num284)) : (((num283 & 0x7FFFFFFF) > 2139095040 && (num283 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num283 | 0x400000)) : (((num284 & 0x7FFFFFFF) > 2139095040 && (num284 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num284 | 0x400000)) : (((num283 & 0x7FFFFFFF) > 2139095040) ? (((num284 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num283 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num284)) : (((num284 & 0x7FFFFFFF) > 2139095040) ? (((num283 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num284 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num283)) : ((!(num282 > num281)) ? num281 : num282))))));
				float num286 = 1f;
				float num287 = num285;
				uint num288 = (uint)global::System.BitConverter.SingleToInt32Bits(num287);
				uint num289 = (uint)global::System.BitConverter.SingleToInt32Bits(num286);
				float num290 = ((num287 == num286) ? global::System.BitConverter.Int32BitsToSingle((int)(num288 | num289)) : (((num288 & 0x7FFFFFFF) > 2139095040 && (num288 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num288 | 0x400000)) : (((num289 & 0x7FFFFFFF) > 2139095040 && (num289 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num289 | 0x400000)) : (((num288 & 0x7FFFFFFF) > 2139095040) ? (((num289 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num288 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num289)) : (((num289 & 0x7FFFFFFF) > 2139095040) ? (((num288 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num289 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num288)) : ((!(num287 < num286)) ? num286 : num287))))));
				float num291 = 0f;
				float num292 = num290;
				uint num293 = (uint)global::System.BitConverter.SingleToInt32Bits(num292);
				uint num294 = (uint)global::System.BitConverter.SingleToInt32Bits(num291);
				float num295 = num231 - num247 * (num263 * (num279 + ((num292 == num291) ? global::System.BitConverter.Int32BitsToSingle((int)(num293 & num294)) : (((num293 & 0x7FFFFFFF) > 2139095040 && (num293 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num293 | 0x400000)) : (((num294 & 0x7FFFFFFF) > 2139095040 && (num294 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num294 | 0x400000)) : (((num293 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num293 | 0x400000)) : (((num294 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num294 | 0x400000)) : ((!(num292 > num291)) ? num291 : num292))))))));
				float num296 = 1f - (num2 - num) * num3;
				float num297 = 0f;
				float num298 = num296;
				uint num299 = (uint)global::System.BitConverter.SingleToInt32Bits(num298);
				uint num300 = (uint)global::System.BitConverter.SingleToInt32Bits(num297);
				float num301 = ((num298 == num297) ? global::System.BitConverter.Int32BitsToSingle((int)(num299 & num300)) : (((num299 & 0x7FFFFFFF) > 2139095040 && (num299 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num299 | 0x400000)) : (((num300 & 0x7FFFFFFF) > 2139095040 && (num300 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num300 | 0x400000)) : (((num299 & 0x7FFFFFFF) > 2139095040) ? (((num300 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num299 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num300)) : (((num300 & 0x7FFFFFFF) > 2139095040) ? (((num299 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num300 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num299)) : ((!(num298 > num297)) ? num297 : num298))))));
				float num302 = 1f;
				float num303 = num301;
				uint num304 = (uint)global::System.BitConverter.SingleToInt32Bits(num303);
				uint num305 = (uint)global::System.BitConverter.SingleToInt32Bits(num302);
				float num306 = ((num303 == num302) ? global::System.BitConverter.Int32BitsToSingle((int)(num304 | num305)) : (((num304 & 0x7FFFFFFF) > 2139095040 && (num304 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num304 | 0x400000)) : (((num305 & 0x7FFFFFFF) > 2139095040 && (num305 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num305 | 0x400000)) : (((num304 & 0x7FFFFFFF) > 2139095040) ? (((num305 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num304 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num305)) : (((num305 & 0x7FFFFFFF) > 2139095040) ? (((num304 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num305 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num304)) : ((!(num303 < num302)) ? num302 : num303))))));
				float num307 = 0f;
				float num308 = num306;
				uint num309 = (uint)global::System.BitConverter.SingleToInt32Bits(num308);
				uint num310 = (uint)global::System.BitConverter.SingleToInt32Bits(num307);
				float num311 = ((num308 == num307) ? global::System.BitConverter.Int32BitsToSingle((int)(num309 & num310)) : (((num309 & 0x7FFFFFFF) > 2139095040 && (num309 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num309 | 0x400000)) : (((num310 & 0x7FFFFFFF) > 2139095040 && (num310 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num310 | 0x400000)) : (((num309 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num309 | 0x400000)) : (((num310 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num310 | 0x400000)) : ((!(num308 > num307)) ? num307 : num308))))));
				float num312 = 1f - (num2 - num) * num3;
				float num313 = 0f;
				float num314 = num312;
				uint num315 = (uint)global::System.BitConverter.SingleToInt32Bits(num314);
				uint num316 = (uint)global::System.BitConverter.SingleToInt32Bits(num313);
				float num317 = ((num314 == num313) ? global::System.BitConverter.Int32BitsToSingle((int)(num315 & num316)) : (((num315 & 0x7FFFFFFF) > 2139095040 && (num315 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num315 | 0x400000)) : (((num316 & 0x7FFFFFFF) > 2139095040 && (num316 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num316 | 0x400000)) : (((num315 & 0x7FFFFFFF) > 2139095040) ? (((num316 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num315 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num316)) : (((num316 & 0x7FFFFFFF) > 2139095040) ? (((num315 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num316 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num315)) : ((!(num314 > num313)) ? num313 : num314))))));
				float num318 = 1f;
				float num319 = num317;
				uint num320 = (uint)global::System.BitConverter.SingleToInt32Bits(num319);
				uint num321 = (uint)global::System.BitConverter.SingleToInt32Bits(num318);
				float num322 = ((num319 == num318) ? global::System.BitConverter.Int32BitsToSingle((int)(num320 | num321)) : (((num320 & 0x7FFFFFFF) > 2139095040 && (num320 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num320 | 0x400000)) : (((num321 & 0x7FFFFFFF) > 2139095040 && (num321 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num321 | 0x400000)) : (((num320 & 0x7FFFFFFF) > 2139095040) ? (((num321 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num320 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num321)) : (((num321 & 0x7FFFFFFF) > 2139095040) ? (((num320 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num321 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num320)) : ((!(num319 < num318)) ? num318 : num319))))));
				float num323 = 0f;
				float num324 = num322;
				uint num325 = (uint)global::System.BitConverter.SingleToInt32Bits(num324);
				uint num326 = (uint)global::System.BitConverter.SingleToInt32Bits(num323);
				float num327 = num311 * (((num324 == num323) ? global::System.BitConverter.Int32BitsToSingle((int)(num325 & num326)) : (((num325 & 0x7FFFFFFF) > 2139095040 && (num325 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num325 | 0x400000)) : (((num326 & 0x7FFFFFFF) > 2139095040 && (num326 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num326 | 0x400000)) : (((num325 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num325 | 0x400000)) : (((num326 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num326 | 0x400000)) : ((!(num324 > num323)) ? num323 : num324)))))) * 3f);
				float num328 = 1f - (num2 - num) * num3;
				float num329 = 0f;
				float num330 = num328;
				uint num331 = (uint)global::System.BitConverter.SingleToInt32Bits(num330);
				uint num332 = (uint)global::System.BitConverter.SingleToInt32Bits(num329);
				float num333 = ((num330 == num329) ? global::System.BitConverter.Int32BitsToSingle((int)(num331 & num332)) : (((num331 & 0x7FFFFFFF) > 2139095040 && (num331 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num331 | 0x400000)) : (((num332 & 0x7FFFFFFF) > 2139095040 && (num332 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num332 | 0x400000)) : (((num331 & 0x7FFFFFFF) > 2139095040) ? (((num332 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num331 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num332)) : (((num332 & 0x7FFFFFFF) > 2139095040) ? (((num331 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num332 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num331)) : ((!(num330 > num329)) ? num329 : num330))))));
				float num334 = 1f;
				float num335 = num333;
				uint num336 = (uint)global::System.BitConverter.SingleToInt32Bits(num335);
				uint num337 = (uint)global::System.BitConverter.SingleToInt32Bits(num334);
				float num338 = ((num335 == num334) ? global::System.BitConverter.Int32BitsToSingle((int)(num336 | num337)) : (((num336 & 0x7FFFFFFF) > 2139095040 && (num336 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num336 | 0x400000)) : (((num337 & 0x7FFFFFFF) > 2139095040 && (num337 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num337 | 0x400000)) : (((num336 & 0x7FFFFFFF) > 2139095040) ? (((num337 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num336 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num337)) : (((num337 & 0x7FFFFFFF) > 2139095040) ? (((num336 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num337 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num336)) : ((!(num335 < num334)) ? num334 : num335))))));
				float num339 = 0f;
				float num340 = num338;
				uint num341 = (uint)global::System.BitConverter.SingleToInt32Bits(num340);
				uint num342 = (uint)global::System.BitConverter.SingleToInt32Bits(num339);
				float num343 = ((num340 == num339) ? global::System.BitConverter.Int32BitsToSingle((int)(num341 & num342)) : (((num341 & 0x7FFFFFFF) > 2139095040 && (num341 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num341 | 0x400000)) : (((num342 & 0x7FFFFFFF) > 2139095040 && (num342 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num342 | 0x400000)) : (((num341 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num341 | 0x400000)) : (((num342 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num342 | 0x400000)) : ((!(num340 > num339)) ? num339 : num340))))));
				float num344 = 1f - (num2 - num) * num3;
				float num345 = 0f;
				float num346 = num344;
				uint num347 = (uint)global::System.BitConverter.SingleToInt32Bits(num346);
				uint num348 = (uint)global::System.BitConverter.SingleToInt32Bits(num345);
				float num349 = ((num346 == num345) ? global::System.BitConverter.Int32BitsToSingle((int)(num347 & num348)) : (((num347 & 0x7FFFFFFF) > 2139095040 && (num347 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num347 | 0x400000)) : (((num348 & 0x7FFFFFFF) > 2139095040 && (num348 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num348 | 0x400000)) : (((num347 & 0x7FFFFFFF) > 2139095040) ? (((num348 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num347 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num348)) : (((num348 & 0x7FFFFFFF) > 2139095040) ? (((num347 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num348 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num347)) : ((!(num346 > num345)) ? num345 : num346))))));
				float num350 = 1f;
				float num351 = num349;
				uint num352 = (uint)global::System.BitConverter.SingleToInt32Bits(num351);
				uint num353 = (uint)global::System.BitConverter.SingleToInt32Bits(num350);
				float num354 = ((num351 == num350) ? global::System.BitConverter.Int32BitsToSingle((int)(num352 | num353)) : (((num352 & 0x7FFFFFFF) > 2139095040 && (num352 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num352 | 0x400000)) : (((num353 & 0x7FFFFFFF) > 2139095040 && (num353 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num353 | 0x400000)) : (((num352 & 0x7FFFFFFF) > 2139095040) ? (((num353 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num352 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num353)) : (((num353 & 0x7FFFFFFF) > 2139095040) ? (((num352 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num353 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num352)) : ((!(num351 < num350)) ? num350 : num351))))));
				float num355 = 0f;
				float num356 = num354;
				uint num357 = (uint)global::System.BitConverter.SingleToInt32Bits(num356);
				uint num358 = (uint)global::System.BitConverter.SingleToInt32Bits(num355);
				float num359 = ((num356 == num355) ? global::System.BitConverter.Int32BitsToSingle((int)(num357 & num358)) : (((num357 & 0x7FFFFFFF) > 2139095040 && (num357 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num357 | 0x400000)) : (((num358 & 0x7FFFFFFF) > 2139095040 && (num358 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num358 | 0x400000)) : (((num357 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num357 | 0x400000)) : (((num358 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num358 | 0x400000)) : ((!(num356 > num355)) ? num355 : num356))))));
				float num360 = 1f - (num2 - num) * num3;
				float num361 = 0f;
				float num362 = num360;
				uint num363 = (uint)global::System.BitConverter.SingleToInt32Bits(num362);
				uint num364 = (uint)global::System.BitConverter.SingleToInt32Bits(num361);
				float num365 = ((num362 == num361) ? global::System.BitConverter.Int32BitsToSingle((int)(num363 & num364)) : (((num363 & 0x7FFFFFFF) > 2139095040 && (num363 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num363 | 0x400000)) : (((num364 & 0x7FFFFFFF) > 2139095040 && (num364 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num364 | 0x400000)) : (((num363 & 0x7FFFFFFF) > 2139095040) ? (((num364 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num363 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num364)) : (((num364 & 0x7FFFFFFF) > 2139095040) ? (((num363 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num364 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num363)) : ((!(num362 > num361)) ? num361 : num362))))));
				float num366 = 1f;
				float num367 = num365;
				uint num368 = (uint)global::System.BitConverter.SingleToInt32Bits(num367);
				uint num369 = (uint)global::System.BitConverter.SingleToInt32Bits(num366);
				float num370 = ((num367 == num366) ? global::System.BitConverter.Int32BitsToSingle((int)(num368 | num369)) : (((num368 & 0x7FFFFFFF) > 2139095040 && (num368 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num368 | 0x400000)) : (((num369 & 0x7FFFFFFF) > 2139095040 && (num369 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num369 | 0x400000)) : (((num368 & 0x7FFFFFFF) > 2139095040) ? (((num369 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num368 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num369)) : (((num369 & 0x7FFFFFFF) > 2139095040) ? (((num368 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num369 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num368)) : ((!(num367 < num366)) ? num366 : num367))))));
				float num371 = 0f;
				float num372 = num370;
				uint num373 = (uint)global::System.BitConverter.SingleToInt32Bits(num372);
				uint num374 = (uint)global::System.BitConverter.SingleToInt32Bits(num371);
				float num375 = ((num372 == num371) ? global::System.BitConverter.Int32BitsToSingle((int)(num373 & num374)) : (((num373 & 0x7FFFFFFF) > 2139095040 && (num373 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num373 | 0x400000)) : (((num374 & 0x7FFFFFFF) > 2139095040 && (num374 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num374 | 0x400000)) : (((num373 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num373 | 0x400000)) : (((num374 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num374 | 0x400000)) : ((!(num372 > num371)) ? num371 : num372))))));
				float num376 = 1f - (num2 - num) * num3;
				float num377 = 0f;
				float num378 = num376;
				uint num379 = (uint)global::System.BitConverter.SingleToInt32Bits(num378);
				uint num380 = (uint)global::System.BitConverter.SingleToInt32Bits(num377);
				float num381 = ((num378 == num377) ? global::System.BitConverter.Int32BitsToSingle((int)(num379 & num380)) : (((num379 & 0x7FFFFFFF) > 2139095040 && (num379 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num379 | 0x400000)) : (((num380 & 0x7FFFFFFF) > 2139095040 && (num380 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num380 | 0x400000)) : (((num379 & 0x7FFFFFFF) > 2139095040) ? (((num380 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num379 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num380)) : (((num380 & 0x7FFFFFFF) > 2139095040) ? (((num379 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num380 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num379)) : ((!(num378 > num377)) ? num377 : num378))))));
				float num382 = 1f;
				float num383 = num381;
				uint num384 = (uint)global::System.BitConverter.SingleToInt32Bits(num383);
				uint num385 = (uint)global::System.BitConverter.SingleToInt32Bits(num382);
				float num386 = ((num383 == num382) ? global::System.BitConverter.Int32BitsToSingle((int)(num384 | num385)) : (((num384 & 0x7FFFFFFF) > 2139095040 && (num384 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num384 | 0x400000)) : (((num385 & 0x7FFFFFFF) > 2139095040 && (num385 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num385 | 0x400000)) : (((num384 & 0x7FFFFFFF) > 2139095040) ? (((num385 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num384 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num385)) : (((num385 & 0x7FFFFFFF) > 2139095040) ? (((num384 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num385 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num384)) : ((!(num383 < num382)) ? num382 : num383))))));
				float num387 = 0f;
				float num388 = num386;
				uint num389 = (uint)global::System.BitConverter.SingleToInt32Bits(num388);
				uint num390 = (uint)global::System.BitConverter.SingleToInt32Bits(num387);
				reactorBone.InterpolateFromHideRotation(num295 + (1f - (num327 - num343 * (num359 * (num375 + ((num388 == num387) ? global::System.BitConverter.Int32BitsToSingle((int)(num389 & num390)) : (((num389 & 0x7FFFFFFF) > 2139095040 && (num389 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num389 | 0x400000)) : (((num390 & 0x7FFFFFFF) > 2139095040 && (num390 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num390 | 0x400000)) : (((num389 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num389 | 0x400000)) : (((num390 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num390 | 0x400000)) : ((!(num388 > num387)) ? num387 : num388)))))))))) * 0f);
				int num391 = array.Length;
				if (num198 + 1L >= num391)
				{
					break;
				}
				num198++;
				num199 = (uint)num391;
			}
		}

		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		internal static void _003CApply_003Eg__ApplyHideRotations_007C14_7(ReactorBone[] reactorBones)
		{
			int num = reactorBones.Length;
			if (num < 1)
			{
				return;
			}
			long num2 = 0L;
			uint num3 = (uint)num;
			while (true)
			{
				if ((uint)num2 >= num3)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				((ReactorBone)reactorBones[(nint)num2]).ApplyHideRotation();
				int num4 = reactorBones.Length;
				if (num2 + 1L >= num4)
				{
					break;
				}
				num2++;
				num3 = (uint)num4;
			}
		}
	}
}
