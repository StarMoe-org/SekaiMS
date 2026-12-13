using System.Collections.Generic;
using FUnit.GameObjectExtensions;
using UnityEngine;

namespace FUnit.Kisekae
{
	public class TransformApplier
	{
		private readonly global::UnityEngine.Transform transform;

		private readonly global::UnityEngine.Vector3 localPosition;

		private readonly global::UnityEngine.Quaternion localRotation;

		private readonly global::UnityEngine.Vector3 localScale;

		private readonly TransformRecord.TransformFlags flags;

		public global::UnityEngine.Transform Transform => transform;

		public global::UnityEngine.Vector3 LocalPosition => localPosition;

		public global::UnityEngine.Quaternion LocalRotation => localRotation;

		public global::UnityEngine.Vector3 LocalScale => localScale;

		public TransformRecord.TransformFlags Flags => flags;

		public TransformApplier(global::UnityEngine.Transform transform, global::UnityEngine.Vector3 localPosition, global::UnityEngine.Quaternion localRotation, global::UnityEngine.Vector3 localScale, TransformRecord.TransformFlags flags = TransformRecord.TransformFlags.PositionRotationScale)
		{
			this.transform = transform;
			this.localPosition = localPosition;
			this.localRotation = localRotation;
			this.localScale = localScale;
			this.flags = flags;
		}

		public TransformApplier(global::UnityEngine.Transform transform, TransformRecord transformRecord)
		{
			this.transform = transform;
			localPosition = transformRecord.position;
			localRotation = transformRecord.rotation;
			localScale = transformRecord.scale;
			flags = transformRecord.flags;
		}

		public void Apply()
		{
			TransformRecord.TransformFlags transformFlags = flags;
			if ((~(transformFlags & TransformRecord.TransformFlags.PositionRotation) & TransformRecord.TransformFlags.PositionRotation) == 0)
			{
				transform.SetLocalPositionAndRotation(localPosition, localRotation);
			}
			else
			{
				bool flag;
				if ((transformFlags & TransformRecord.TransformFlags.Position) == 0)
				{
					flag = (((uint)transformFlags >> 1) & 1) != 0;
				}
				else
				{
					transform.localPosition = localPosition;
					flag = (((uint)flags >> 1) & 1) != 0;
				}
				if (flag)
				{
					transform.localRotation = localRotation;
				}
			}
			if ((byte)(sbyte)((byte)(sbyte)((uint)(byte)flags >> (2 & 7)) & (byte)1) << 2 != 0)
			{
				transform.localScale = localScale;
			}
		}

		public static global::System.Collections.Generic.IList<global::FUnit.Kisekae.TransformApplier> BuildFromRecords(global::UnityEngine.Transform root, global::System.Collections.Generic.IList<global::FUnit.Kisekae.TransformRecord> sourceRecords)
		{
			global::System.Collections.Generic.List<global::FUnit.Kisekae.TransformApplier> list;
			if (sourceRecords != null)
			{
				if (sourceRecords.Count == 0)
				{
					list = new global::System.Collections.Generic.List<global::FUnit.Kisekae.TransformApplier>();
				}
				else if (root == null)
				{
					list = new global::System.Collections.Generic.List<global::FUnit.Kisekae.TransformApplier>();
				}
				else
				{
					int count = sourceRecords.Count;
					list = new global::System.Collections.Generic.List<global::FUnit.Kisekae.TransformApplier>(count);
					if (count >= 1)
					{
						int num = 0;
						global::System.Collections.Generic.IDictionary<string, global::UnityEngine.Transform> nameToChildMap = null;
						while (true)
						{
							TransformRecord transformRecord = sourceRecords[num];
							string name = transformRecord.name;
							if (root.LazyTryFindChild(name, name, ref nameToChildMap, out var child))
							{
								list.Add(new TransformApplier(child, transformRecord));
							}
							else
							{
								global::UnityEngine.Debug.LogWarning(string.Format("{0} : <b>{1}</b> に子供が見つかりません: <b>{2}</b>", "TransformRecord", root, name), root.gameObject);
							}
							if (num + 1 == count)
							{
								break;
							}
							num++;
						}
					}
				}
			}
			else
			{
				list = new global::System.Collections.Generic.List<global::FUnit.Kisekae.TransformApplier>();
			}
			return list;
		}

		public static void ApplyMany(TransformApplier[] appliers)
		{
			if (appliers == null || appliers.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				TransformApplier transformApplier = appliers[(nint)num];
				TransformRecord.TransformFlags transformFlags = transformApplier.flags;
				global::UnityEngine.Transform transform = transformApplier.transform;
				if ((~(transformFlags & TransformRecord.TransformFlags.PositionRotation) & TransformRecord.TransformFlags.PositionRotation) == 0)
				{
					transform.SetLocalPositionAndRotation(transformApplier.localPosition, transformApplier.localRotation);
				}
				else
				{
					if ((transformFlags & TransformRecord.TransformFlags.Position) != 0)
					{
						transform.localPosition = transformApplier.localPosition;
					}
					if ((((uint)transformFlags >> 1) & 1) << 1 != 0)
					{
						transform.localRotation = transformApplier.localRotation;
					}
				}
				if ((((uint)transformFlags >> 2) & 1) << 2 != 0)
				{
					transform.localScale = transformApplier.localScale;
				}
				if (num2 + 1 >= appliers.Length)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		public override string ToString()
		{
			return $"{transform}";
		}
	}
}
