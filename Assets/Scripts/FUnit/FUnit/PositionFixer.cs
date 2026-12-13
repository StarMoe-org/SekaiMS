using System;
using UnityEngine;

namespace FUnit
{
	[global::UnityEngine.DefaultExecutionOrder(20)]
	public class PositionFixer : global::UnityEngine.MonoBehaviour
	{
		public enum PositionMode
		{
			[global::UnityEngine.TooltipAttribute("WorldPositionをワールド座標として適用する")]
			World,
			[global::UnityEngine.TooltipAttribute("WorldPositionをローカル座標として適用する")]
			Local,
			[global::UnityEngine.TooltipAttribute("WorldPositionをpositionTransformで変換して適用する")]
			Transform,
			[global::UnityEngine.TooltipAttribute("WorldPositionをpositionTransformで逆変換して適用する")]
			InverseTransform
		}

		[global::UnityEngine.TooltipAttribute("対象のトランスフォーム")]
		public global::UnityEngine.Transform target;

		[global::UnityEngine.TooltipAttribute("座標を適用するか否か")]
		public bool applyPosition;

		[global::UnityEngine.TooltipAttribute("targetに適用する座標")]
		public global::UnityEngine.Vector3 worldPosition;

		[global::UnityEngine.TooltipAttribute("座標が適用される方法")]
		public PositionMode mode;

		[global::UnityEngine.TooltipAttribute("worldPositionに加算されるオフセット値。ModeがTransform又はInverseTransformの場合は変換前に適用されます")]
		public global::UnityEngine.Vector3 offset;

		[global::UnityEngine.TooltipAttribute("ModeがTransform又はInverseTransformの場合、worldPositionはこのTransformによって変換されます")]
		public global::UnityEngine.Transform positionTransform;

		private void LateUpdate()
		{
			if (!applyPosition || target == null)
			{
				return;
			}
			PositionMode positionMode = mode;
			if ((uint)positionMode <= 3u)
			{
				global::UnityEngine.Transform transform;
				float z3;
				float y3;
				float x3;
				switch (positionMode)
				{
				case PositionMode.InverseTransform:
				{
					global::UnityEngine.Transform transform3 = positionTransform;
					if (transform3 is null)
					{
						throw new global::System.NullReferenceException();
					}
					float z6 = worldPosition.z;
					float z7 = offset.z;
					float x7 = worldPosition.x;
					float y7 = worldPosition.y;
					float x8 = offset.x;
					float y8 = offset.y;
					transform = target;
					global::UnityEngine.Vector3 vector2 = transform3.InverseTransformPoint(new global::UnityEngine.Vector3
					{
						x = x7 + x8,
						y = y7 + y8,
						z = z6 + z7
					});
					float x9 = vector2.x;
					float y9 = vector2.y;
					z3 = vector2.z;
					y3 = y9;
					x3 = x9;
					break;
				}
				case PositionMode.Transform:
				{
					global::UnityEngine.Transform transform2 = positionTransform;
					if (transform2 is null)
					{
						throw new global::System.NullReferenceException();
					}
					float z4 = worldPosition.z;
					float z5 = offset.z;
					float x4 = worldPosition.x;
					float y4 = worldPosition.y;
					float x5 = offset.x;
					float y5 = offset.y;
					transform = target;
					global::UnityEngine.Vector3 vector = transform2.TransformPoint(new global::UnityEngine.Vector3
					{
						x = x4 + x5,
						y = y4 + y5,
						z = z4 + z5
					});
					float x6 = vector.x;
					float y6 = vector.y;
					z3 = vector.z;
					y3 = y6;
					x3 = x6;
					break;
				}
				case PositionMode.Local:
				{
					global::UnityEngine.Transform transform4 = target;
					if (transform4 is null)
					{
						throw new global::System.NullReferenceException();
					}
					float z8 = worldPosition.z;
					float z9 = offset.z;
					float x10 = worldPosition.x;
					float y10 = worldPosition.y;
					float x11 = offset.x;
					float y11 = offset.y;
					transform4.localPosition = new global::UnityEngine.Vector3
					{
						x = x10 + x11,
						y = y10 + y11,
						z = z8 + z9
					};
					return;
				}
				default:
				{
					transform = target;
					if (transform is null)
					{
						throw new global::System.NullReferenceException();
					}
					float z = worldPosition.z;
					float z2 = offset.z;
					float x = worldPosition.x;
					float y = worldPosition.y;
					float x2 = offset.x;
					float y2 = offset.y;
					x3 = x + x2;
					y3 = y + y2;
					z3 = z + z2;
					break;
				}
				}
				transform.position = new global::UnityEngine.Vector3
				{
					x = x3,
					y = y3,
					z = z3
				};
			}
			else
			{
				global::UnityEngine.Debug.LogWarning(string.Format("<b>{0}</b> : Invalid {1} : <b>{2}</b>", this, "mode", positionMode), gameObject);
			}
		}
	}
}
