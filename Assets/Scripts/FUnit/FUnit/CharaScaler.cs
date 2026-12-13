using System;
using System.Collections.Generic;
using FUnit.GameObjectExtensions;
using UnityEngine;

namespace FUnit
{
	public class CharaScaler : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.TooltipAttribute("床の高さ")]
		public float floorHeight;

		[global::UnityEngine.TooltipAttribute("キャラの足から床の高さを計算するかどうか")]
		public bool computeHeightFromFeet;

		public bool applyPosition = true;

		[global::UnityEngine.SerializeField]
		private CharaScalerData scalerData;

		private global::UnityEngine.Transform positionJoint;

		private global::UnityEngine.Transform positionParent;

		private global::UnityEngine.Transform[] scaledTransforms;

		private global::UnityEngine.Vector3[] scaleValues;

		private global::UnityEngine.Vector3[] originalScaleValues;

		private global::UnityEngine.Vector3 currentPosition;

		private bool hasPositionJoint;

		private global::UnityEngine.Transform[] footBones;

		private global::System.Action<global::UnityEngine.Vector3[]> performScaleFunc;

		public CharaScalerData ScalerData => scalerData;

		public void SetScalerData(CharaScalerData newScalerData)
		{
			global::System.Collections.Generic.IDictionary<string, global::UnityEngine.Transform> childMap = null;
			InternalSetScalerData(newScalerData, ref childMap);
		}

		[global::UnityEngine.ContextMenu("キャラに適用")]
		public void Apply()
		{
			if (scaledTransforms != null)
			{
				global::UnityEngine.Transform[] array = footBones;
				bool flag = computeHeightFromFeet;
				if (array != null && flag)
				{
					global::UnityEngine.Vector3 position = array[0].position;
					global::UnityEngine.Vector3 position2 = footBones[1].position;
					floorHeight = ((!(position.y < position2.y)) ? position2.y : position.y);
				}
				performScaleFunc?.Invoke(scaleValues);
				bool flag2 = applyPosition;
				if (hasPositionJoint & flag2)
				{
					global::UnityEngine.Vector3 localScale = positionParent.localScale;
					global::UnityEngine.Vector3 localPosition = positionJoint.localPosition;
					global::UnityEngine.Transform transform = positionParent;
					float num = floorHeight;
					transform.localPosition = new global::UnityEngine.Vector3
					{
						x = (1f - localScale.x) * localPosition.x,
						y = (1f - localScale.x) * num,
						z = (1f - localScale.z) * localPosition.z
					};
				}
			}
		}

		private void PerformScaleWithPositionJoint(global::UnityEngine.Vector3[] newScaleValues)
		{
			global::UnityEngine.Vector3 localPosition = positionJoint.localPosition;
			global::UnityEngine.Transform[] array = scaledTransforms;
			int num = array.Length;
			if (num >= 1)
			{
				int num2 = 0;
				long num3 = 0L;
				while (true)
				{
					if ((uint)num2 >= (uint)array.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if ((uint)num2 >= (uint)newScaleValues.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					global::UnityEngine.Transform transform = array[(nint)num3];
					if (transform is null)
					{
						throw new global::System.NullReferenceException();
					}
					transform.localScale = newScaleValues[(nint)num3];
					if (num == num2 + 1)
					{
						break;
					}
					array = scaledTransforms;
					num3 = (uint)(num2 + 1);
					num2++;
				}
			}
			global::UnityEngine.Vector3 localPosition2 = positionJoint.localPosition;
			global::UnityEngine.Transform transform2 = positionJoint;
			currentPosition = new global::UnityEngine.Vector3
			{
				x = localPosition.x,
				y = localPosition2.y,
				z = localPosition.z
			};
			transform2.localPosition = new global::UnityEngine.Vector3
			{
				x = localPosition.x,
				y = localPosition2.y,
				z = localPosition.z
			};
		}

		private void PerformScaleWithNoPositionJoint(global::UnityEngine.Vector3[] newScaleValues)
		{
			global::UnityEngine.Transform[] array = scaledTransforms;
			if (array == null)
			{
				return;
			}
			int num = array.Length;
			if (num < 1)
			{
				return;
			}
			int num2 = 0;
			long num3 = 0L;
			while (true)
			{
				if ((uint)num2 >= (uint)array.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				if ((uint)num2 >= (uint)newScaleValues.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				global::UnityEngine.Transform transform = array[(nint)num3];
				if (transform is null)
				{
					throw new global::System.NullReferenceException();
				}
				transform.localScale = newScaleValues[(nint)num3];
				if (num == num2 + 1)
				{
					break;
				}
				array = scaledTransforms;
				num3 = (uint)(num2 + 1);
				num2++;
			}
		}

		private void InternalSetScalerData(CharaScalerData newScalerData, ref global::System.Collections.Generic.IDictionary<string, global::UnityEngine.Transform> childMap)
		{
			scalerData = newScalerData;
			if (scalerData == null)
			{
				positionJoint = null;
				positionParent = null;
				scaledTransforms = global::System.Array.Empty<global::UnityEngine.Transform>();
				scaleValues = global::System.Array.Empty<global::UnityEngine.Vector3>();
				hasPositionJoint = false;
				performScaleFunc = PerformScaleWithNoPositionJoint;
				return;
			}
			global::UnityEngine.Transform root = base.transform;
			global::UnityEngine.Transform transform;
			if (!(hasPositionJoint = root.LazyTryFindChild("Reference/Hips", "Hips", ref childMap, out positionJoint)))
			{
				global::UnityEngine.Debug.LogError("<b>" + name + "</b> : キャラスケール用の移動値ジョイント <b>Hips</b> が見つかりません", scalerData);
				transform = ((!hasPositionJoint) ? null : positionJoint.parent);
			}
			else
			{
				transform = positionJoint.parent;
			}
			positionParent = transform;
			(global::UnityEngine.Transform[], global::UnityEngine.Vector3[]) tuple = AcquireTransformsAndScaleValues(root, scalerData.scaleEntries, ref childMap);
			scaledTransforms = tuple.Item1;
			scaleValues = tuple.Item2;
			int num = scaleValues.Length;
			originalScaleValues = new global::UnityEngine.Vector3[num];
			if (num >= 1)
			{
				long num2 = 0L;
				while (true)
				{
					global::UnityEngine.Vector3[] array = originalScaleValues;
					if ((uint)num2 >= (uint)array.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					array[(nint)num2] = new global::UnityEngine.Vector3
					{
						x = 1f,
						y = 1f,
						z = 1f
					};
					if ((uint)num == num2 + 1L)
					{
						break;
					}
					num2++;
				}
			}
			performScaleFunc = (hasPositionJoint ? new global::System.Action<global::UnityEngine.Vector3[]>(PerformScaleWithPositionJoint) : new global::System.Action<global::UnityEngine.Vector3[]>(PerformScaleWithNoPositionJoint));
			static (global::UnityEngine.Transform[], global::UnityEngine.Vector3[]) AcquireTransformsAndScaleValues(global::UnityEngine.Transform transform2, CharaScalerData.NamedScale[] scaleEntries, ref global::System.Collections.Generic.IDictionary<string, global::UnityEngine.Transform> reference)
			{
				int num3 = scaleEntries.Length;
				global::UnityEngine.Transform[] item;
				global::UnityEngine.Vector3[] item2;
				if (num3 != 0)
				{
					global::System.Collections.Generic.List<global::UnityEngine.Transform> list = new global::System.Collections.Generic.List<global::UnityEngine.Transform>(num3);
					global::System.Collections.Generic.List<global::UnityEngine.Vector3> list2 = new global::System.Collections.Generic.List<global::UnityEngine.Vector3>(num3);
					if (reference == null)
					{
						reference = transform2.GetComponentsInChildren<global::UnityEngine.Transform>(includeInactive: true).BuildNameToObjectMap();
					}
					int num4 = scaleEntries.Length;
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
							global::System.Collections.Generic.IDictionary<string, global::UnityEngine.Transform> dictionary = reference;
							if (dictionary == null)
							{
								throw new global::System.NullReferenceException();
							}
							string key = scaleEntries[(nint)num5].name;
							global::UnityEngine.Vector3 localScale = scaleEntries[(nint)num5].localScale;
							if (dictionary.TryGetValue(key, out var value))
							{
								list.Add(value);
								list2.Add(localScale);
							}
							int num7 = scaleEntries.Length;
							if (num5 + 1L >= num7)
							{
								break;
							}
							num5++;
							num6 = (uint)num7;
						}
						item = list.ToArray();
						item2 = list2.ToArray();
					}
					else
					{
						item = list.ToArray();
						item2 = list2.ToArray();
					}
				}
				else
				{
					item = global::System.Array.Empty<global::UnityEngine.Transform>();
					item2 = global::System.Array.Empty<global::UnityEngine.Vector3>();
				}
				(global::UnityEngine.Transform[], global::UnityEngine.Vector3[]) tuple2 = default;
				return (item, item2);
			}
		}

		private void Start()
		{
			CharaScalerData newScalerData = scalerData;
			global::System.Collections.Generic.IDictionary<string, global::UnityEngine.Transform> childMap = null;
			InternalSetScalerData(newScalerData, ref childMap);
			global::UnityEngine.Transform root = transform;
			bool flag = root.LazyTryFindChild("Reference/Hips/LeftUpLeg/LeftLeg/LeftFoot", "LeftFoot", ref childMap, out var child);
			bool flag2 = root.LazyTryFindChild("Reference/Hips/RightUpLeg/RightLeg/RightFoot", "RightFoot", ref childMap, out var child2);
			footBones = new global::UnityEngine.Transform[2] { child, child2 };
			if (positionJoint == null)
			{
				bool flag3 = root.LazyTryFindChild("Reference/Hips", "Hips", ref childMap, out positionJoint);
			}
			if (positionJoint == null)
			{
				global::UnityEngine.Debug.LogError("<b>" + name + "</b> : キャラスケール用の移動値ジョイント <b>Hips</b> が見つかりません", scalerData);
			}
			performScaleFunc = (((hasPositionJoint = positionJoint != null) && scaledTransforms != null) ? new global::System.Action<global::UnityEngine.Vector3[]>(PerformScaleWithPositionJoint) : new global::System.Action<global::UnityEngine.Vector3[]>(PerformScaleWithNoPositionJoint));
		}

		private void OnDisable()
		{
			performScaleFunc = (((hasPositionJoint = positionJoint != null) && scaledTransforms != null) ? new global::System.Action<global::UnityEngine.Vector3[]>(PerformScaleWithPositionJoint) : new global::System.Action<global::UnityEngine.Vector3[]>(PerformScaleWithNoPositionJoint));
			performScaleFunc(originalScaleValues);
			if (hasPositionJoint)
			{
				positionParent.localPosition = global::UnityEngine.Vector3.zero;
			}
		}

		private void Update()
		{
			if (applyPosition)
			{
				performScaleFunc?.Invoke(originalScaleValues);
				if (hasPositionJoint)
				{
					positionParent.localPosition = default;
				}
			}
		}

		private void LateUpdate()
		{
			Apply();
		}
	}
}
