using System;
using ReSekai.Decompiler;
using UnityEngine;
using UnityEngine.Playables;

namespace FUnit
{
	public class WindVolume : ForceProvider
	{
		public enum TimeSource
		{
			[global::UnityEngine.TooltipAttribute("毎フレームdeltaTimeを使って更新")]
			DeltaTime,
			[global::UnityEngine.TooltipAttribute("PlayableDirectorに合わせて更新。directorを設定する必要があります。")]
			Director
		}

		[global::UnityEngine.TooltipAttribute("LateUpdateで自動的に実行。falseの場合はコードからPerformPerFrameUpdateを呼び出す必要があります")]
		[global::UnityEngine.HeaderAttribute("シミュレーション")]
		public bool updateAutomatically = true;

		[global::UnityEngine.TooltipAttribute("シミュレーション時間の基準")]
		public TimeSource timeSource;

		[global::UnityEngine.TooltipAttribute("timeSourceがDirectorの場合に使われるPlayableDirector")]
		public global::UnityEngine.Playables.PlayableDirector director;

		[global::UnityEngine.TooltipAttribute("timeSourceがDirectorの場合、directorの再生時間に足されるオフセット値")]
		public double directorTimeOffset;

		[global::UnityEngine.RangeAttribute(0f, 1f)]
		[global::UnityEngine.TooltipAttribute("シミュレーション全体のウェイト値")]
		public float weight;

		[global::UnityEngine.HeaderAttribute("風の強さ")]
		[global::UnityEngine.TooltipAttribute("風の強さの下限")]
		public float minStrength;

		[global::UnityEngine.TooltipAttribute("風の強さの上限")]
		public float maxStrength = 10f;

		[global::UnityEngine.RangeAttribute(0f, 89f)]
		[global::UnityEngine.TooltipAttribute("上下の角度範囲（度）")]
		[global::UnityEngine.HeaderAttribute("角度範囲（度）")]
		public float maxAngle = 20f;

		[global::UnityEngine.TooltipAttribute("強さの変化する速度（回転／数）")]
		[global::UnityEngine.HeaderAttribute("速度（回転／秒）")]
		public float strengthSpeed = 1f;

		[global::UnityEngine.TooltipAttribute("上下の変化する速度（回転／数）")]
		public float spreadSpeed = 1f;

		[global::UnityEngine.TooltipAttribute("回転の変化する速度（回転／数）")]
		public float spinSpeed = 0.5f;

		[global::UnityEngine.HeaderAttribute("ボーン座標による変化")]
		[global::UnityEngine.TooltipAttribute("ボーン座標による変化の波の幅")]
		public float peakDistance = 1f;

		[global::UnityEngine.TooltipAttribute("バウンディングボックスの有効。無効の場合は全ボーンに影響を与える")]
		[global::UnityEngine.HeaderAttribute("有効範囲")]
		public bool enableBounds;

		[global::UnityEngine.TooltipAttribute("バウンディングボックスの大きさ")]
		public global::UnityEngine.Vector3 boundSize;

		private const float PI2 = (float)3.141592653589793 * 2f;

		private const float SpeedThreshold = 0.0001f;

		private global::UnityEngine.Transform cachedTransform;

		private float positionalMultiplier;

		private float spinTimeComponent;

		private float strengthTimeComponent;

		private float spreadTimeComponent;

		private float maxRadians;

		private global::UnityEngine.Vector3 offsetVector;

		private global::UnityEngine.Vector3 forwardVector;

		private global::UnityEngine.Vector3 boundMin;

		private global::UnityEngine.Vector3 boundMax;

		public override bool IsActiveThisFrame()
		{
			if (isActiveAndEnabled)
			{
				return weight > 0.0001f;
			}
			return false;
		}

		public override global::UnityEngine.Vector3 GetForceOnBone(SpringBone springBone)
		{
			float windInfluence = springBone.windInfluence;
			float z;
			float y;
			float x;
			if (!(windInfluence <= 0.0001f) && !(weight <= 0.0001f))
			{
				global::UnityEngine.Vector3 position = springBone.transform.position;
				if (!enableBounds)
				{
					global::UnityEngine.Vector3 forceAtPosition = GetForceAtPosition(position);
					float num = windInfluence * forceAtPosition.x;
					float num2 = windInfluence * forceAtPosition.y;
					z = windInfluence * forceAtPosition.z;
					y = num2;
					x = num;
					return new global::UnityEngine.Vector3
					{
						x = x,
						y = y,
						z = z
					};
				}
				float x2 = boundMin.x;
				if (!(position.x < x2))
				{
					float y2 = boundMin.y;
					if (!(position.y < y2))
					{
						float z2 = boundMin.z;
						if (!(position.z < z2))
						{
							float x3 = boundMax.x;
							if (!(position.x > x3))
							{
								float y3 = boundMax.y;
								if (!(position.y > y3))
								{
									float z3 = boundMax.z;
									if (position.z > z3)
									{
										x = 0f;
										y = 0f;
										z = 0f;
									}
									else
									{
										global::UnityEngine.Vector3 forceAtPosition = GetForceAtPosition(position);
										float num3 = windInfluence * forceAtPosition.x;
										float num4 = windInfluence * forceAtPosition.y;
										z = windInfluence * forceAtPosition.z;
										y = num4;
										x = num3;
									}
									return new global::UnityEngine.Vector3
									{
										x = x,
										y = y,
										z = z
									};
								}
							}
						}
					}
				}
			}
			x = 0f;
			y = 0f;
			z = 0f;
			return new global::UnityEngine.Vector3
			{
				x = x,
				y = y,
				z = z
			};
		}

		public void PerformPerFrameUpdate()
		{
			PerformPerFrameUpdate(global::UnityEngine.Time.deltaTime);
		}

		public void PerformPerFrameUpdate(float deltaTime)
		{
			global::UnityEngine.Vector3 forward = cachedTransform.forward;
			float num = maxAngle;
			float num2 = weight;
			forwardVector = forward;
			maxRadians = num * ((float)3.141592653589793 / 180f);
			if (!(num2 <= 0.0001f))
			{
				if (enableBounds)
				{
					global::UnityEngine.Vector3 position = transform.position;
					float x = boundSize.x;
					float y = boundSize.y;
					float z = boundSize.z;
					boundMin = new global::UnityEngine.Vector3
					{
						x = position.x - x * 0.5f,
						y = position.y - y * 0.5f,
						z = position.z - z * 0.5f
					};
					boundMax = new global::UnityEngine.Vector3
					{
						x = position.x + x * 0.5f,
						y = position.y + y * 0.5f,
						z = position.z + z * 0.5f
					};
				}
				float num3 = peakDistance;
				TimeSource timeSource = this.timeSource;
				float num4 = 0.0001f;
				float num5 = num3;
				uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num5);
				uint num7 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
				peakDistance = ((num5 == num4) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 & num7)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num7 & 0x7FFFFFFF) > 2139095040 && (num7 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? (((num7 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num7)) : (((num7 & 0x7FFFFFFF) > 2139095040) ? (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num6)) : ((!(num5 > num4)) ? num4 : num5))))));
				float num8 = 0.0001f;
				float num9 = num3;
				uint num10 = (uint)global::System.BitConverter.SingleToInt32Bits(num9);
				uint num11 = (uint)global::System.BitConverter.SingleToInt32Bits(num8);
				positionalMultiplier = (float)3.141592653589793 * 2f / ((num9 == num8) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 & num11)) : (((num10 & 0x7FFFFFFF) > 2139095040 && (num10 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040 && (num11 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040) ? (((num11 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num11)) : (((num11 & 0x7FFFFFFF) > 2139095040) ? (((num10 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num10)) : ((!(num9 > num8)) ? num8 : num9))))));
				if (timeSource == TimeSource.Director)
				{
					ApplyDirectorTime();
				}
				else
				{
					ApplyDeltaTime(deltaTime);
				}
				global::UnityEngine.Vector3 up = cachedTransform.up;
				float value = spinSpeed;
				offsetVector = up;
				if (global::System.Math.Abs(value) > 0.0001f)
				{
					float num12 = global::ReSekai.Decompiler.NativeImports.cosf(spinTimeComponent);
					global::UnityEngine.Vector3 right = cachedTransform.right;
					float num13 = global::ReSekai.Decompiler.NativeImports.sinf(spinTimeComponent);
					float x2 = offsetVector.x;
					float y2 = offsetVector.y;
					float z2 = offsetVector.z;
					offsetVector = new global::UnityEngine.Vector3
					{
						x = right.x * num12 + x2 * num13,
						y = right.y * num12 + y2 * num13,
						z = num12 * right.z + num13 * z2
					};
				}
			}
			void ApplyDeltaTime(float num16)
			{
				float num14Local2 = strengthSpeed;
				if (num14Local2 > 0.0001f)
				{
					float num15 = strengthTimeComponent;
					if (num16 * ((float)3.141592653589793 * 2f) * num14Local2 + num15 >= (float)3.141592653589793 * 2f)
					{
						float num17 = num16 * ((float)3.141592653589793 * 2f) * num14Local2 + num15;
						while (num17 + (float)3.141592653589793 * -2f >= (float)3.141592653589793 * 2f)
						{
							num17 += (float)3.141592653589793 * -2f;
						}
						strengthTimeComponent = num17 + (float)3.141592653589793 * -2f;
					}
					else
					{
						strengthTimeComponent = num16 * ((float)3.141592653589793 * 2f) * num14Local2 + num15;
					}
				}
				float num18 = spreadSpeed;
				if (num18 > 0.0001f)
				{
					float num19 = spreadTimeComponent;
					if (num16 * ((float)3.141592653589793 * 2f) * num18 + num19 >= (float)3.141592653589793 * 2f)
					{
						float num20 = num16 * ((float)3.141592653589793 * 2f) * num18 + num19;
						while (num20 + (float)3.141592653589793 * -2f >= (float)3.141592653589793 * 2f)
						{
							num20 += (float)3.141592653589793 * -2f;
						}
						spreadTimeComponent = num20 + (float)3.141592653589793 * -2f;
					}
					else
					{
						spreadTimeComponent = num16 * ((float)3.141592653589793 * 2f) * num18 + num19;
					}
				}
				float num21 = spinSpeed;
				if (global::System.Math.Abs(num21) > 0.0001f)
				{
					float num22 = spinTimeComponent;
					if (!(num16 * ((float)3.141592653589793 * 2f) * num21 + num22 >= (float)3.141592653589793 * 2f))
					{
						spinTimeComponent = num16 * ((float)3.141592653589793 * 2f) * num21 + num22;
					}
					else
					{
						float num23 = num16 * ((float)3.141592653589793 * 2f) * num21 + num22;
						while (num23 + (float)3.141592653589793 * -2f >= (float)3.141592653589793 * 2f)
						{
							num23 += (float)3.141592653589793 * -2f;
						}
						spinTimeComponent = num23 + (float)3.141592653589793 * -2f;
					}
				}
			}
			void ApplyDirectorTime()
			{
				double time = director.time;
				double num14Local3 = directorTimeOffset;
				float num15Local2 = strengthSpeed;
				if (num15Local2 > 0.0001f)
				{
					strengthTimeComponent = ClampPeriodically((time + num14Local3) * 6.2831854820251465 * (double)num15Local2, 6.2831854820251465);
				}
				float num16 = spreadSpeed;
				if (num16 > 0.0001f)
				{
					spreadTimeComponent = ClampPeriodically((time + num14Local3) * 6.2831854820251465 * (double)num16, 6.2831854820251465);
				}
				float num17 = spinSpeed;
				if (global::System.Math.Abs(num17) > 0.0001f)
				{
					spinTimeComponent = ClampPeriodically((time + num14Local3) * 6.2831854820251465 * (double)num17, 6.2831854820251465);
				}
			}
			static float ClampPeriodically(double num14, double period)
			{
				if (global::System.Math.Abs(period) <= num14)
				{
					double num15Local3 = num14;
					while (num15Local3 - global::System.Math.Abs(period) >= global::System.Math.Abs(period))
					{
						num15Local3 -= global::System.Math.Abs(period);
					}
					return (float)(num15Local3 - global::System.Math.Abs(period));
				}
				return (float)num14;
			}
		}

		public global::UnityEngine.Vector3 GetForceAtPosition(global::UnityEngine.Vector3 position)
		{
			float x2;
			float y2;
			float z2;
			if (!(weight <= 0.0001f))
			{
				global::UnityEngine.Vector3 vector = cachedTransform.InverseTransformPoint(position);
				float num = positionalMultiplier;
				float num2 = global::ReSekai.Decompiler.NativeImports.sinf(num * vector.x);
				float num3 = global::ReSekai.Decompiler.NativeImports.sinf(num * vector.z);
				float num4 = spreadSpeed;
				float num5 = forwardVector.x;
				float num6 = forwardVector.y;
				float num7 = forwardVector.z;
				if (num4 > 0.0001f)
				{
					float num8 = global::ReSekai.Decompiler.NativeImports.sinf((num2 + num3) * ((float)3.141592653589793 / 2f) + spreadTimeComponent);
					float sine = default;
					float cosine = default;
					global::ReSekai.Decompiler.NativeImports.sincosf(maxRadians * num8, ref sine, ref cosine);
					float x = offsetVector.x;
					float y = offsetVector.y;
					float z = offsetVector.z;
					num5 = num5 * cosine + x * sine;
					num6 = num6 * cosine + y * sine;
					num7 = num7 * cosine + sine * z;
				}
				float num9 = strengthSpeed;
				float num10 = maxStrength;
				if (num9 > 0.0001f)
				{
					float num11 = global::ReSekai.Decompiler.NativeImports.sinf((num2 + num3) * ((float)3.141592653589793 / 2f) + strengthTimeComponent);
					num10 = num10 * (num11 * 0.5f + 0.5f) + minStrength * (1f - (num11 * 0.5f + 0.5f));
				}
				float num12 = weight;
				x2 = num5 * (num10 * num12);
				y2 = num6 * (num10 * num12);
				z2 = num7 * (num10 * num12);
			}
			else
			{
				x2 = 0f;
				y2 = 0f;
				z2 = 0f;
			}
			return new global::UnityEngine.Vector3
			{
				x = x2,
				y = y2,
				z = z2
			};
		}

		private void Awake()
		{
			cachedTransform = transform;
		}

		private void LateUpdate()
		{
			if (updateAutomatically)
			{
				PerformPerFrameUpdate(global::UnityEngine.Time.deltaTime);
			}
		}
	}
}
