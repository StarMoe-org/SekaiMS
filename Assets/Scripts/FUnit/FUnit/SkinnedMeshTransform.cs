using System;
using UnityEngine;

namespace FUnit
{
	public class SkinnedMeshTransform
	{
		private global::UnityEngine.Matrix4x4 localToWorldMatrix;

		private global::UnityEngine.Matrix4x4 worldToLocalMatrix;

		public global::UnityEngine.Matrix4x4 LocalToWorldMatrix => localToWorldMatrix;

		public global::UnityEngine.Matrix4x4 WorldToLocalMatrix => worldToLocalMatrix;

		public static SkinnedMeshTransform TryCreate(global::UnityEngine.SkinnedMeshRenderer renderer, global::UnityEngine.Transform bone)
		{
			if (!(renderer == null))
			{
				if (bone == null)
				{
					return null;
				}
				if (renderer.sharedMesh == null)
				{
					return null;
				}
				if (renderer.bones == null)
				{
					return null;
				}
				int num = global::System.Array.IndexOf(renderer.bones, bone);
				if (num != -1)
				{
					return new SkinnedMeshTransform(renderer, num);
				}
				global::UnityEngine.Debug.LogError($"<b>{renderer}</b>にボーン<b>{bone}</b>が登録されていません", renderer.gameObject);
				return null;
			}
			return null;
		}

		public SkinnedMeshTransform(global::UnityEngine.SkinnedMeshRenderer renderer, global::UnityEngine.Transform bone)
		{
			int num = global::System.Array.IndexOf(renderer.bones, bone);
			bool flag = IsBindPoseIndexValid(renderer.sharedMesh, num);
			global::UnityEngine.Matrix4x4 matrix4x2;
			if (flag)
			{
				global::UnityEngine.Matrix4x4 matrix4x = bone.localToWorldMatrix;
				global::UnityEngine.Matrix4x4[] bindposes = renderer.sharedMesh.bindposes;
				int num2 = bindposes.Length;
				matrix4x2 = matrix4x * bindposes[num];
			}
			else
			{
				matrix4x2 = bone.localToWorldMatrix;
			}
			localToWorldMatrix = matrix4x2;
			worldToLocalMatrix = localToWorldMatrix.inverse;
			if (!flag)
			{
				global::UnityEngine.Debug.LogWarning($"<b>{renderer}</b>のボーン<b>{bone}</b>のbind poseが無効です", renderer.gameObject);
			}
		}

		public SkinnedMeshTransform(global::UnityEngine.SkinnedMeshRenderer renderer, int boneIndex)
		{
			global::UnityEngine.Transform transform = renderer.bones[boneIndex];
			bool flag = IsBindPoseIndexValid(renderer.sharedMesh, boneIndex);
			global::UnityEngine.Matrix4x4 matrix4x2;
			if (flag)
			{
				global::UnityEngine.Matrix4x4 matrix4x = transform.localToWorldMatrix;
				global::UnityEngine.Matrix4x4[] bindposes = renderer.sharedMesh.bindposes;
				int num = bindposes.Length;
				matrix4x2 = matrix4x * bindposes[boneIndex];
			}
			else
			{
				matrix4x2 = transform.localToWorldMatrix;
			}
			localToWorldMatrix = matrix4x2;
			worldToLocalMatrix = localToWorldMatrix.inverse;
			if (!flag)
			{
				global::UnityEngine.Debug.LogWarning($"<b>{renderer}</b>のボーン<b>{transform}</b>のbind poseが無効です", renderer.gameObject);
			}
		}

		public global::UnityEngine.Vector3 TransformPoint(global::UnityEngine.Vector3 point)
		{
			return localToWorldMatrix.MultiplyPoint(point);
		}

		public global::UnityEngine.Vector3 InverseTransformPoint(global::UnityEngine.Vector3 point)
		{
			return worldToLocalMatrix.MultiplyPoint(point);
		}

		private static bool IsBindPoseIndexValid(global::UnityEngine.Mesh mesh, int index)
		{
			if ((uint)index >> 31 << 31 == 0)
			{
				if (!(mesh != null))
				{
					return false;
				}
				if (mesh.bindposes == null)
				{
					return false;
				}
				return mesh.bindposes.Length > index;
			}
			return false;
		}
	}
}
