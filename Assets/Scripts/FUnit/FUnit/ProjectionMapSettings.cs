using System;
using UnityEngine;

namespace FUnit
{
	public class ProjectionMapSettings : global::UnityEngine.MonoBehaviour
	{
		public bool enableProjectionMap;

		public bool enableProjectionMapMovement;

		public global::UnityEngine.Texture projectionMap1;

		public global::UnityEngine.Texture projectionMap2;

		public global::UnityEngine.Vector2 projectionMapOffset1;

		public global::UnityEngine.Vector2 projectionMapOffset2;

		public float projectionMapAspectRatio1;

		public float projectionMapAspectRatio2;

		public float projectionMapScale1;

		public float projectionMapScale2;

		public global::UnityEngine.Vector3 projectionMapAcceleration1;

		public global::UnityEngine.Vector3 projectionMapAcceleration2;

		public float projectionMapRotation1;

		public float projectionMapRotation2;

		public float projectionMapRotationSpeed1;

		public float projectionMapRotationSpeed2;

		private static readonly int EnableProjectionMapProperty = global::UnityEngine.Shader.PropertyToID("EnableProjectionMap");

		private static readonly int ProjectionMap1Property = global::UnityEngine.Shader.PropertyToID("ProjectionMap1");

		private static readonly int ProjectionMap2Property = global::UnityEngine.Shader.PropertyToID("ProjectionMap2");

		private static readonly int ProjectionParameters1Property = global::UnityEngine.Shader.PropertyToID("ProjectionParameters1");

		private static readonly int ProjectionParameters2Property = global::UnityEngine.Shader.PropertyToID("ProjectionParameters2");

		private static readonly int AspectRatio1Property = global::UnityEngine.Shader.PropertyToID("AspectRatio1");

		private static readonly int AspectRatio2Property = global::UnityEngine.Shader.PropertyToID("AspectRatio2");

		private float projMapUpdateDir1;

		private float projMapUpdateDir2;

		private static float UpdateProjectionMapMovement(global::UnityEngine.Vector3 inMovementParameter, float inOldRotation, ref float ioUpdateDir, ref float ioRotationSpeed)
		{
			float num = ioRotationSpeed;
			float num2 = ioUpdateDir;
			float deltaTime = global::UnityEngine.Time.deltaTime;
			ioRotationSpeed = num + inMovementParameter.x * 0.5f * num2 * deltaTime;
			float deltaTime2 = global::UnityEngine.Time.deltaTime;
			float num3;
			if (!((num + inMovementParameter.x * 0.5f * num2 * deltaTime) * deltaTime2 + inOldRotation > 360f))
			{
				num3 = (num + inMovementParameter.x * 0.5f * num2 * deltaTime) * deltaTime2 + inOldRotation;
			}
			else
			{
				float num4 = (num + inMovementParameter.x * 0.5f * num2 * deltaTime) * deltaTime2 + inOldRotation;
				while (num4 + -360f > 360f)
				{
					num4 += -360f;
				}
				num3 = num4 + -360f;
			}
			if (num3 < -360f)
			{
				while (num3 + 360f < -360f)
				{
					num3 += 360f;
				}
				num3 += 360f;
			}
			if (global::System.Math.Abs(inMovementParameter.x) > 0.001f)
			{
				if (num3 >= inMovementParameter.z || num3 <= inMovementParameter.y)
				{
					ioUpdateDir = -ioUpdateDir;
					ioRotationSpeed = 0f;
				}
				num3 = ((!(num3 < inMovementParameter.y)) ? ((!(num3 > inMovementParameter.z)) ? num3 : inMovementParameter.z) : inMovementParameter.y);
			}
			return num3;
		}

		private void LateUpdate()
		{
			global::UnityEngine.Shader.SetGlobalInt(EnableProjectionMapProperty, enableProjectionMap ? 1 : 0);
			global::UnityEngine.Shader.SetGlobalTexture(ProjectionMap1Property, projectionMap1);
			global::UnityEngine.Shader.SetGlobalTexture(ProjectionMap2Property, projectionMap2);
			float w;
			if (enableProjectionMapMovement)
			{
				float num = UpdateProjectionMapMovement(projectionMapAcceleration1, projectionMapRotation1, ref projMapUpdateDir1, ref projectionMapRotationSpeed1);
				global::UnityEngine.Vector3 inMovementParameter = projectionMapAcceleration2;
				float inOldRotation = projectionMapRotation2;
				projectionMapRotation1 = num;
				w = (projectionMapRotation2 = UpdateProjectionMapMovement(inMovementParameter, inOldRotation, ref projMapUpdateDir2, ref projectionMapRotationSpeed2));
			}
			else
			{
				w = projectionMapRotation2;
			}
			float x = projectionMapOffset1.x;
			float y = projectionMapOffset1.y;
			float w2 = projectionMapRotation1;
			float x2 = projectionMapOffset2.x;
			float y2 = projectionMapOffset2.y;
			float z = projectionMapScale1;
			float z2 = projectionMapScale2;
			global::UnityEngine.Shader.SetGlobalVector(ProjectionParameters1Property, new global::UnityEngine.Vector4
			{
				x = x,
				y = y,
				z = z,
				w = w2
			});
			global::UnityEngine.Shader.SetGlobalVector(ProjectionParameters2Property, new global::UnityEngine.Vector4
			{
				x = x2,
				y = y2,
				z = z2,
				w = w
			});
			int aspectRatio1Property = AspectRatio1Property;
			int width = global::UnityEngine.Screen.width;
			int height = global::UnityEngine.Screen.height;
			float num2 = projectionMapAspectRatio1;
			global::UnityEngine.Shader.SetGlobalFloat(aspectRatio1Property, (float)width / (float)height / num2);
			int aspectRatio2Property = AspectRatio2Property;
			int width2 = global::UnityEngine.Screen.width;
			int height2 = global::UnityEngine.Screen.height;
			float num3 = projectionMapAspectRatio2;
			global::UnityEngine.Shader.SetGlobalFloat(aspectRatio2Property, (float)width2 / (float)height2 / num3);
		}

		public ProjectionMapSettings()
		{
			projectionMapOffset1.x = 0.5f;
			projectionMapOffset1.y = 0.5f;
			projectionMapOffset2.x = 0.5f;
			projectionMapOffset2.y = 0.5f;
			projectionMapAspectRatio1 = 1f;
			projectionMapAspectRatio2 = 1f;
			projectionMapScale1 = 1f;
			projectionMapScale2 = 1f;
			projectionMapAcceleration1.x = 0.5f;
			projectionMapAcceleration1.y = -0.1f;
			projectionMapAcceleration1.z = 0.1f;
			projectionMapAcceleration2.x = 0.5f;
			projectionMapAcceleration2.y = -0.1f;
			projectionMapAcceleration2.z = 0.1f;
			projMapUpdateDir1 = 1f;
			projMapUpdateDir2 = 1f;
		}
	}
}
