using System;
using UnityEngine;

namespace FUnit.TearSweat
{
	public class TearSweatSimpleAnimator : global::UnityEngine.MonoBehaviour
	{
		public enum ApplyTiming
		{
			Update,
			LateUpdate,
			Manual
		}

		[global::System.SerializableAttribute]
		public class TearSweatCurves
		{
			[global::UnityEngine.HeaderAttribute("グローバル")]
			public global::FUnit.CurveAnimator globalWeightAnimator = new global::FUnit.CurveAnimator
			{
				curveType = global::FUnit.CurveAnimator.CurveType.Fixed,
				fixedValue = 1f
			};

			[global::UnityEngine.HeaderAttribute("涙")]
			public global::FUnit.CurveAnimator tearyWeightAnimator = new global::FUnit.CurveAnimator
			{
				curveType = global::FUnit.CurveAnimator.CurveType.Fixed,
				fixedValue = 0f
			};

			[global::UnityEngine.HeaderAttribute("流れる汗・涙")]
			public global::FUnit.CurveAnimator tearAnimator1 = new global::FUnit.CurveAnimator();

			public global::FUnit.CurveAnimator tearAnimator2 = new global::FUnit.CurveAnimator();

			public global::FUnit.CurveAnimator tearAnimator3 = new global::FUnit.CurveAnimator();
		}

		[global::UnityEngine.SerializeField]
		private TearSweatController controller;

		public ApplyTiming timing;

		public global::FUnit.TearSweatCurvePresets curvePresets;

		public int activePresetIndex = -1;

		private bool hasController;

		public TearSweatController Controller
		{
			get
			{
				return controller;
			}
			set
			{
				controller = value;
			}
		}

		public void Apply()
		{
			Apply(global::UnityEngine.Time.timeSinceLevelLoadAsDouble);
		}

		public void Apply(double sceneTime)
		{
			if (!hasController || (uint)activePresetIndex >> 31 << 31 != 0 || curvePresets == null)
			{
				return;
			}
			global::FUnit.TearSweatCurvePresets.TearSweatCurvePreset[] presets = curvePresets.Presets;
			if (presets == null)
			{
				return;
			}
			int num = activePresetIndex;
			if (num < presets.Length)
			{
				TearSweatCurves curves = presets[num].curves;
				if (curves != null)
				{
					global::FUnit.CurveAnimator globalWeightAnimator = curves.globalWeightAnimator;
					controller._Tear_GlobalWeight = globalWeightAnimator.Evaluate(sceneTime);
					global::FUnit.CurveAnimator tearyWeightAnimator = curves.tearyWeightAnimator;
					controller._Teary_Weight = tearyWeightAnimator.Evaluate(sceneTime);
					global::FUnit.CurveAnimator tearAnimator = curves.tearAnimator1;
					controller._Tear1_Between = tearAnimator.Evaluate(sceneTime);
					global::FUnit.CurveAnimator tearAnimator2 = curves.tearAnimator2;
					controller._Tear2_Between = tearAnimator2.Evaluate(sceneTime);
					global::FUnit.CurveAnimator tearAnimator3 = curves.tearAnimator3;
					controller._Tear3_Between = tearAnimator3.Evaluate(sceneTime);
				}
			}
		}

		private void OnValidate()
		{
			hasController = controller != null;
		}

		private void Start()
		{
			if (controller == null)
			{
				hasController = TryGetComponent<TearSweatController>(out controller);
			}
		}

		private void Update()
		{
			if (timing == ApplyTiming.Update)
			{
				Apply(global::UnityEngine.Time.timeSinceLevelLoadAsDouble);
			}
		}

		private void LateUpdate()
		{
			if (timing == ApplyTiming.LateUpdate)
			{
				Apply(global::UnityEngine.Time.timeSinceLevelLoadAsDouble);
			}
		}
	}
}
