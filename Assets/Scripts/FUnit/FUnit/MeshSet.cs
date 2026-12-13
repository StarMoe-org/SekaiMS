using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnityEngine;

namespace FUnit
{
	[global::System.SerializableAttribute]
	public class MeshSet
	{
		[global::System.SerializableAttribute]
		public class MeshEntry
		{
			[global::UnityEngine.SerializeField]
			[global::UnityEngine.TooltipAttribute("対象のレンダラー名。キャラルートからのパス（前スラッシュ入り）も可能。前スラッシュが入ってない場合は全子供オブジェクトから検索します。")]
			private string rendererName;

			[global::UnityEngine.SerializeField]
			[global::UnityEngine.TooltipAttribute("レンダラーに設定するメッシュ")]
			private global::UnityEngine.Mesh mesh;

			public string RendererName => rendererName;

			public global::UnityEngine.Mesh Mesh => mesh;

			public MeshEntry(string rendererName, global::UnityEngine.Mesh mesh)
			{
				this.rendererName = ((rendererName != null) ? rendererName : "");
				this.mesh = mesh;
			}

			public override string ToString()
			{
				return $"{rendererName} : {mesh}";
			}
		}

		[StructLayout((LayoutKind)3)]
		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private struct _003C_003Ec__DisplayClass7_0
		{
			public global::UnityEngine.GameObject rootObject;

			public MeshSet _003C_003E4__this;
		}

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.TooltipAttribute("各レンダラーとメッシュの指定")]
		private MeshEntry[] meshEntries;

		public MeshEntry[] MeshEntries => meshEntries;

		public MeshSet(global::System.Collections.Generic.List<global::FUnit.MeshSet.MeshEntry> meshEntries)
		{
			MeshEntry[] array = meshEntries?.ToArray();
			if (array == null)
			{
				array = global::System.Array.Empty<MeshEntry>();
			}
			this.meshEntries = array;
		}

		public MeshSet(MeshEntry[] meshEntries)
		{
			this.meshEntries = ((meshEntries == null) ? global::System.Array.Empty<MeshEntry>() : meshEntries);
		}

		public void ApplyTo(global::UnityEngine.GameObject rootObject)
		{
			foreach (MeshApplier meshApplier in GetMeshAppliers(rootObject))
			{
				meshApplier.ApplyMesh();
			}
		}

		public override string ToString()
		{
			return string.Format("{0} : {1} entries", "MeshSet", meshEntries?.Length ?? 0);
		}

		public global::System.Collections.Generic.IList<global::FUnit.MeshApplier> GetMeshAppliers(global::UnityEngine.GameObject rootObject)
		{
			_003C_003Ec__DisplayClass7_0 obj = new _003C_003Ec__DisplayClass7_0
			{
				rootObject = rootObject,
				_003C_003E4__this = this
			};
			if (_003CGetMeshAppliers_003Eg__CanApply_007C7_0(ref obj))
			{
				global::UnityEngine.Transform transform = obj.rootObject.transform;
				global::System.Collections.Generic.List<global::FUnit.MeshApplier> list = new global::System.Collections.Generic.List<global::FUnit.MeshApplier>(meshEntries.Length);
				MeshEntry[] array = meshEntries;
				if (array.Length < 1)
				{
					return list;
				}
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					MeshEntry meshEntry = array[(nint)num];
					MeshApplier meshApplier = _003CGetMeshAppliers_003Eg__CreateByPath_007C7_1(transform, meshEntry.RendererName, meshEntry.Mesh);
					if (meshApplier == null)
					{
						meshApplier = _003CGetMeshAppliers_003Eg__CreateByName_007C7_2(transform, meshEntry.RendererName, meshEntry.Mesh);
						if (meshApplier == null)
						{
							global::UnityEngine.Debug.LogError($"<b>{meshEntry}</b> メッシュ適用失敗: 対象のレンダラーが見つかりません", transform.gameObject);
							goto IL_01d1;
						}
					}
					list.Add(meshApplier);
					IL_01d1:
					if (num2 + 1 >= array.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
				return list;
			}
			return global::System.Array.Empty<MeshApplier>();
		}

		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private bool _003CGetMeshAppliers_003Eg__CanApply_007C7_0(ref _003C_003Ec__DisplayClass7_0 P_0)
		{
			if (P_0.rootObject != null)
			{
				MeshEntry[] array = meshEntries;
				if (array == null)
				{
					return false;
				}
				return array.Length != 0;
			}
			return false;
		}

		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		internal static MeshApplier _003CGetMeshAppliers_003Eg__CreateByPath_007C7_1(global::UnityEngine.Transform root, string name, global::UnityEngine.Mesh mesh)
		{
			global::UnityEngine.Transform transform = root.Find((!name.Contains("/")) ? ("MODEL/" + name) : name);
			if (transform == null)
			{
				return null;
			}
			return MeshApplier.Create(transform.gameObject, mesh);
		}

		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		internal static MeshApplier _003CGetMeshAppliers_003Eg__CreateByName_007C7_2(global::UnityEngine.Transform root, string name, global::UnityEngine.Mesh mesh)
		{
			string text = _003CGetMeshAppliers_003Eg__GetNameLeaf_007C7_3(name);
			global::UnityEngine.SkinnedMeshRenderer[] componentsInChildren = root.GetComponentsInChildren<global::UnityEngine.SkinnedMeshRenderer>(includeInactive: true);
			if (componentsInChildren.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					global::UnityEngine.SkinnedMeshRenderer skinnedMeshRenderer = componentsInChildren[(nint)num];
					if (!(skinnedMeshRenderer.name == text))
					{
						if (num2 + 1 >= componentsInChildren.Length)
						{
							break;
						}
						num = (uint)(num2 + 1);
						num2++;
						continue;
					}
					return new MeshApplier(skinnedMeshRenderer, mesh);
				}
			}
			global::UnityEngine.MeshFilter[] componentsInChildren2 = root.GetComponentsInChildren<global::UnityEngine.MeshFilter>(includeInactive: true);
			if (componentsInChildren2.Length >= 1)
			{
				long num3 = 0L;
				int num4 = 0;
				global::UnityEngine.MeshFilter meshFilter;
				while (true)
				{
					meshFilter = componentsInChildren2[(nint)num3];
					if (meshFilter.name == text)
					{
						break;
					}
					if (num4 + 1 < componentsInChildren2.Length)
					{
						num3 = (uint)(num4 + 1);
						num4++;
						continue;
					}
					return null;
				}
				return new MeshApplier(meshFilter, mesh);
			}
			return null;
		}

		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		internal static string _003CGetMeshAppliers_003Eg__GetNameLeaf_007C7_3(string name)
		{
			int num = name.LastIndexOf('/');
			if ((uint)num >> 31 << 31 == 0)
			{
				return name.Substring(num + 1, name.Length - (num + 1));
			}
			return name;
		}
	}
}
