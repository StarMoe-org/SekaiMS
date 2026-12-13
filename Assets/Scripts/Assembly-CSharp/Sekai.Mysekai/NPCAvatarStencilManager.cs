using System;
using System.Collections.Generic;
using Sekai.Mysekai.Data;
using UnityEngine;
using UnityEngine.Rendering;

namespace Sekai.Mysekai
{
	public sealed class NPCAvatarStencilManager : MysekaiSingletonMonoBehaviour<NPCAvatarStencilManager>
	{
		private readonly global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarView> _npcList = new global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarView>();

		public override void OnInitialize()
		{
			base.OnInitialize();
			global::UnityEngine.Rendering.RenderPipelineManager.beginFrameRendering += OnBeginFrameRendering;
		}

		protected override void OnDestroy()
		{
			base.OnDestroy();
			global::UnityEngine.Rendering.RenderPipelineManager.beginFrameRendering -= OnBeginFrameRendering;
		}

		public void Register(NPCAvatarView npc)
		{
			if (!_npcList.Contains(npc))
			{
				_npcList.Add(npc);
			}
		}

		public void Remove(NPCAvatarView npc)
		{
			if (_npcList.Contains(npc))
			{
				_npcList.Remove(npc);
			}
		}

		private void OnBeginFrameRendering(global::UnityEngine.Rendering.ScriptableRenderContext context, global::UnityEngine.Camera[] cameras)
		{
			global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarView>.Enumerator enumerator = _npcList.GetEnumerator();
			int num = 0;
			try
			{
				while (enumerator.MoveNext())
				{
					NPCAvatarView current = enumerator.Current;
					if (!(current == null))
					{
						current.UpdateMaterialStencil(global::Sekai.Mysekai.Data.StencilDefineData.GetCharacterStencilId(num));
						num++;
					}
				}
			}
			finally
			{
				enumerator.Dispose();
			}
		}
	}
}
