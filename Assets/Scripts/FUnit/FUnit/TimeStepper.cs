using System;
using UnityEngine;

namespace FUnit
{
	[global::System.SerializableAttribute]
	public class TimeStepper
	{
		public enum TimeStepMethod
		{
			[global::UnityEngine.TooltipAttribute("平均化された間隔を使う。averageTimeStepWeightが有効になります")]
			Average,
			[global::UnityEngine.TooltipAttribute("Time.deltaTimeを使う")]
			DeltaTime,
			[global::UnityEngine.TooltipAttribute("Time.fixedDeltaTimeを使う")]
			FixedDeltaTime,
			[global::UnityEngine.TooltipAttribute("Application.targetFrameRateを使う")]
			TargetFrameRate,
			[global::UnityEngine.TooltipAttribute("固定の間隔を使う")]
			FixedFrameRate
		}

		[global::UnityEngine.TooltipAttribute("ダイナミクスの間隔の計算方法を決めます")]
		public TimeStepMethod timeStepMethod;

		[global::UnityEngine.TooltipAttribute("Time Step MethodがAverageの場合、\n新しいdeltaTimeを優先するウェイト")]
		[global::UnityEngine.RangeAttribute(0f, 1f)]
		public float averageTimeStepWeight = 0.2f;

		[global::UnityEngine.TooltipAttribute("Time Step MethodがFixedFrameRate\nの場合使われるフレームレート")]
		public int fixedFrameRate = 60;

		[global::UnityEngine.TooltipAttribute("再生スピード。\ndeltaTimeに掛け算される値")]
		public float speed = 1f;

		private float lastAverageTimeStep = 1f / 60f;

		public void Initialize()
		{
			lastAverageTimeStep = 1f / 60f;
		}

		public float ComputeTimeStep()
		{
			TimeStepMethod timeStepMethod = this.timeStepMethod;
			float num = averageTimeStepWeight;
			int num2 = fixedFrameRate;
			return ComputeTimeStep(speed: speed, timeStepMethod: timeStepMethod, averageTimeStepWeight: num, lastAverageTimeStep: ref lastAverageTimeStep, fixedFrameRate: num2);
		}

		public static float ComputeTimeStep(TimeStepMethod timeStepMethod, float averageTimeStepWeight, ref float lastAverageTimeStep, float fixedFrameRate, float speed)
		{
			if ((uint)timeStepMethod > 4u)
			{
				return 1f / 60f;
			}
			switch (timeStepMethod)
			{
			case TimeStepMethod.FixedFrameRate:
				if (!(fixedFrameRate > 0f))
				{
					return 1f / 60f;
				}
				return speed / fixedFrameRate;
			case TimeStepMethod.TargetFrameRate:
				if (global::UnityEngine.Application.targetFrameRate < 1)
				{
					return 1f / 60f;
				}
				return speed / (float)global::UnityEngine.Application.targetFrameRate;
			case TimeStepMethod.FixedDeltaTime:
				return global::UnityEngine.Time.fixedDeltaTime * speed;
			case TimeStepMethod.DeltaTime:
				return global::UnityEngine.Time.deltaTime * speed;
			default:
			{
				float deltaTime = global::UnityEngine.Time.deltaTime;
				float num = lastAverageTimeStep;
				lastAverageTimeStep = deltaTime * averageTimeStepWeight * speed + (1f - averageTimeStepWeight) * num;
				return deltaTime * averageTimeStepWeight * speed + (1f - averageTimeStepWeight) * num;
			}
			}
		}
	}
}
