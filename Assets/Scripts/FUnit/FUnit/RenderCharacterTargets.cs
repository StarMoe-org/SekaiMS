using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnityEngine;

namespace FUnit
{
	[global::UnityEngine.RequireComponent(typeof(global::UnityEngine.Camera))]
	public class RenderCharacterTargets : global::UnityEngine.MonoBehaviour
	{
		[global::System.SerializableAttribute]
		public class CharacterWithRootTransform
		{
			public global::UnityEngine.GameObject character;

			public global::UnityEngine.Transform positionTransform;
		}

		internal class CharaWithDepth
		{
			public RenderCharacterTargetInfo character;

			public float depth;

			public CharaWithDepth(RenderCharacterTargetInfo character, float depth = 0f)
			{
				this.character = character;
				this.depth = depth;
			}

			public static int CompareFartherFirst(CharaWithDepth a, CharaWithDepth b)
			{
				float num = a.depth;
				float num2 = b.depth;
				if (num > num2)
				{
					return -1;
				}
				if (num < num2)
				{
					return 1;
				}
				return 0;
			}
		}

		[StructLayout((LayoutKind)3)]
		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private struct _003C_003Ec__DisplayClass17_0
		{
			public RenderCharacterTargets _003C_003E4__this;

			public int charaCount;
		}

		public global::UnityEngine.Shader effectShader;

		public int renderLayer = 28;

		public int hiddenLayer = 29;

		public bool depthSortCharacters = true;

		public AutoRenderTarget autoRenderTarget = new AutoRenderTarget(new global::UnityEngine.RenderTextureFormat[1]);

		[global::UnityEngine.HeaderAttribute("初期キャラ")]
		[global::UnityEngine.TooltipAttribute("再生時に描画されるキャラクター")]
		public CharacterWithRootTransform[] initialRenderedCharacters;

		private global::UnityEngine.Material effectMaterial;

		private int blendTextureProperty;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Camera mainCamera;

		private global::UnityEngine.Camera charaTargetCamera;

		private global::System.Collections.Generic.List<global::FUnit.RenderCharacterTargetInfo> renderedCharacters;

		private CharaWithDepth[] orderedCharacters;

		public void Initialize()
		{
			if (mainCamera == null)
			{
				mainCamera = GetComponent<global::UnityEngine.Camera>();
			}
			InitializeCharaTargetCamera();
			CharacterWithRootTransform[] array = initialRenderedCharacters;
			if (array != null)
			{
				int num = array.Length;
				if (num >= 1)
				{
					long num2 = 0L;
					int num3 = 0;
					while (true)
					{
						CharacterWithRootTransform characterWithRootTransform = array[(nint)num2];
						RegisterCharacter(characterWithRootTransform.character, characterWithRootTransform.positionTransform);
						if (num == num3 + 1)
						{
							break;
						}
						array = initialRenderedCharacters;
						num2 = (uint)(num3 + 1);
						num3++;
					}
				}
			}
			int num4 = global::UnityEngine.Shader.PropertyToID("_BlendTex");
			AutoRenderTarget autoRenderTarget = this.autoRenderTarget;
			blendTextureProperty = num4;
			if (autoRenderTarget != null)
			{
				autoRenderTarget.LogContext = gameObject;
			}
			orderedCharacters = null;
			void InitializeCharaTargetCamera()
			{
				if (!(charaTargetCamera != null))
				{
					charaTargetCamera = new global::UnityEngine.GameObject(name + "RenderCharacterTargetsCamera").AddComponent<global::UnityEngine.Camera>();
					charaTargetCamera.enabled = false;
					charaTargetCamera.clearFlags = global::UnityEngine.CameraClearFlags.Color;
					charaTargetCamera.cullingMask = 1 << renderLayer;
					charaTargetCamera.backgroundColor = default;
				}
			}
		}

		public void RegisterCharacter(global::UnityEngine.GameObject rootObject, global::UnityEngine.Transform positionTransform)
		{
			if (rootObject == null)
			{
				return;
			}
			global::System.Collections.Generic.List<global::FUnit.RenderCharacterTargetInfo> list = renderedCharacters;
			if (list != null)
			{
				if (list.Exists((RenderCharacterTargetInfo renderCharacterTargetInfo) => renderCharacterTargetInfo.RootObject == rootObject))
				{
					return;
				}
			}
			else
			{
				renderedCharacters = new global::System.Collections.Generic.List<global::FUnit.RenderCharacterTargetInfo>();
			}
			RenderCharacterTargetInfo item = new RenderCharacterTargetInfo(rootObject, positionTransform);
			renderedCharacters.Add(item);
			orderedCharacters = null;
		}

		public void UnregisterCharacter(global::UnityEngine.GameObject rootObject)
		{
			RenderCharacterTargetInfo renderCharacterTargetInfo = FindMatchingCharacterInfo(renderedCharacters, rootObject);
			if (renderCharacterTargetInfo != null)
			{
				renderCharacterTargetInfo.ResetGameObjectLayers();
				bool flag = renderedCharacters.Remove(renderCharacterTargetInfo);
				orderedCharacters = null;
			}
			else
			{
				global::UnityEngine.Debug.LogWarning($"UnregisterCharacter: キャラクターが登録されていません\n{rootObject}", gameObject);
			}
			static RenderCharacterTargetInfo FindMatchingCharacterInfo(global::System.Collections.Generic.List<global::FUnit.RenderCharacterTargetInfo> renderedCharacters, UnityEngine.Object obj)
			{
				if (renderedCharacters == null)
				{
					return null;
				}
				global::System.Collections.Generic.List<global::FUnit.RenderCharacterTargetInfo>.Enumerator enumerator = renderedCharacters.GetEnumerator();
				while (true)
				{
					bool flag2;
					try
					{
						if (enumerator.MoveNext())
						{
							flag2 = enumerator.Current.RootObject == obj;
							goto IL_00b1;
						}
					}
					catch (global::System.Exception ex)
					{
						enumerator.Dispose();
						if (ex != null)
						{
							throw;
						}
						return null;
					}
					break;
					IL_00b1:
					if (flag2)
					{
						((global::System.Collections.Generic.List<global::FUnit.RenderCharacterTargetInfo>.Enumerator)enumerator).Dispose();
						return enumerator.Current;
					}
				}
				enumerator.Dispose();
				return null;
			}
		}

		private void OnDisable()
		{
			global::System.Collections.Generic.List<global::FUnit.RenderCharacterTargetInfo> list = renderedCharacters;
			if (list == null)
			{
				return;
			}
			foreach (RenderCharacterTargetInfo item in list)
			{
				item.ResetGameObjectLayers();
			}
		}

		private void OnPreCull()
		{
			_003C_003Ec__DisplayClass17_0 obj = default;
			if (!_003COnPreCull_003Eg__AcquireRenderTarget_007C17_0(ref obj))
			{
				return;
			}
			global::System.Collections.Generic.List<global::FUnit.RenderCharacterTargetInfo> list = renderedCharacters;
			if (list == null || list.Count == 0)
			{
				return;
			}
			MatchCameraToParent.MatchCameras(mainCamera, charaTargetCamera);
			_003C_003Ec__DisplayClass17_0 obj2 = default;
			_003COnPreCull_003Eg__RemoveNullCharacters_007C17_1(ref obj2);
			CharaWithDepth[] array = orderedCharacters;
			global::System.Collections.Generic.List<global::FUnit.RenderCharacterTargetInfo> list2 = renderedCharacters;
			while (true)
			{
				if (array != null)
				{
					if (list2.Count != array.Length)
					{
						array = null;
						continue;
					}
					break;
				}
				orderedCharacters = _003COnPreCull_003Eg__RebuildOrderedCharacters_007C17_2(list2);
				array = orderedCharacters;
				break;
			}
			int num = array.Length;
			_003C_003Ec__DisplayClass17_0 obj3;
			uint num2;
			if (!depthSortCharacters)
			{
				obj3 = new _003C_003Ec__DisplayClass17_0
				{
					_003C_003E4__this = this,
					charaCount = num
				};
				num2 = (uint)num;
			}
			else
			{
				obj3 = new _003C_003Ec__DisplayClass17_0
				{
					_003C_003E4__this = this,
					charaCount = num
				};
				_003COnPreCull_003Eg__DepthSortCharacters_007C17_3(ref obj3);
				num2 = (uint)obj3.charaCount;
			}
			charaTargetCamera.clearFlags = global::UnityEngine.CameraClearFlags.Color;
			if ((int)num2 < 1)
			{
				return;
			}
			int num3 = 0;
			while (true)
			{
				_003COnPreCull_003Eg__SetVisibleCharacter_007C17_4(num3, ref obj3);
				charaTargetCamera.Render();
				charaTargetCamera.clearFlags = global::UnityEngine.CameraClearFlags.Depth;
				if (num3 + 1 >= obj3.charaCount)
				{
					break;
				}
				num3++;
			}
		}

		[global::UnityEngine.ImageEffectOpaque]
		private void OnRenderImage(global::UnityEngine.RenderTexture source, global::UnityEngine.RenderTexture destination)
		{
			if (effectMaterial == null)
			{
				effectMaterial = new global::UnityEngine.Material(effectShader);
			}
			global::UnityEngine.Camera camera = charaTargetCamera;
			effectMaterial.SetTexture(blendTextureProperty, camera.targetTexture);
			global::UnityEngine.Graphics.Blit(source, destination, effectMaterial);
		}

		private void Start()
		{
			Initialize();
		}

		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private bool _003COnPreCull_003Eg__AcquireRenderTarget_007C17_0(ref _003C_003Ec__DisplayClass17_0 P_0)
		{
			AutoRenderTarget autoRenderTarget = this.autoRenderTarget;
			if (autoRenderTarget == null)
			{
				this.autoRenderTarget = new AutoRenderTarget(new global::UnityEngine.RenderTextureFormat[1]);
				autoRenderTarget = this.autoRenderTarget;
			}
			global::UnityEngine.RenderTexture renderTexture = autoRenderTarget.AcquireRenderTexture(mainCamera);
			charaTargetCamera.targetTexture = renderTexture;
			if (renderTexture != null)
			{
				return renderTexture.IsCreated();
			}
			return false;
		}

		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private void _003COnPreCull_003Eg__RemoveNullCharacters_007C17_1(ref _003C_003Ec__DisplayClass17_0 P_0)
		{
			global::System.Collections.Generic.List<global::FUnit.RenderCharacterTargetInfo> list = renderedCharacters;
			int count = list.Count;
			if (count + -1 < 0)
			{
				return;
			}
			int num = count + -1;
			while (true)
			{
				if (list[num].RootObject == null)
				{
					renderedCharacters.RemoveAt(num);
				}
				if (num + -1 < 0)
				{
					break;
				}
				list = renderedCharacters;
				num += -1;
			}
		}

		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		internal static CharaWithDepth[] _003COnPreCull_003Eg__RebuildOrderedCharacters_007C17_2(global::System.Collections.Generic.List<global::FUnit.RenderCharacterTargetInfo> renderedCharacters)
		{
			CharaWithDepth[] array;
			if (renderedCharacters != null)
			{
				int count = renderedCharacters.Count;
				if (count == 0)
				{
					array = global::System.Array.Empty<CharaWithDepth>();
				}
				else
				{
					array = new CharaWithDepth[count];
					if (count >= 1)
					{
						int num = 0;
						long num2 = 0L;
						while (true)
						{
							CharaWithDepth charaWithDepth = new CharaWithDepth(renderedCharacters[num]);
							if (array == null)
							{
								throw new global::System.NullReferenceException();
							}
							if (charaWithDepth is CharaWithDepth)
							{
								array[(nint)num2] = charaWithDepth;
								if ((uint)count == num2 + 1L)
								{
									break;
								}
								num++;
								num2++;
								continue;
							}
							throw new global::System.ArrayTypeMismatchException();
						}
					}
				}
			}
			else
			{
				array = global::System.Array.Empty<CharaWithDepth>();
			}
			return array;
		}

		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private void _003COnPreCull_003Eg__DepthSortCharacters_007C17_3(ref _003C_003Ec__DisplayClass17_0 P_0)
		{
			if (P_0.charaCount < 2)
			{
				return;
			}
			global::UnityEngine.Vector3 position = transform.position;
			int num = P_0.charaCount;
			if (num == 2)
			{
				global::UnityEngine.Vector3 position2 = orderedCharacters[0].character.PositionTransform.position;
				global::UnityEngine.Vector3 position3 = orderedCharacters[1].character.PositionTransform.position;
				if ((position3.z - position.z) * (position3.z - position.z) + ((position3.x - position.x) * (position3.x - position.x) + (position3.y - position.y) * (position3.y - position.y)) > (position2.z - position.z) * (position2.z - position.z) + ((position2.x - position.x) * (position2.x - position.x) + (position2.y - position.y) * (position2.y - position.y)))
				{
					CharaWithDepth[] array = orderedCharacters;
					CharaWithDepth charaWithDepth = array[0];
					RenderCharacterTargetInfo character = charaWithDepth.character;
					charaWithDepth.character = array[1].character;
					orderedCharacters[1].character = character;
				}
			}
			else
			{
				if (num < 1)
				{
					return;
				}
				CharaWithDepth[] array2 = orderedCharacters;
				long num2 = 0L;
				int num3 = 0;
				int num4;
				while (true)
				{
					global::UnityEngine.Vector3 position4 = array2[(nint)num2].character.PositionTransform.position;
					array2 = orderedCharacters;
					array2[(nint)num2].depth = (position4.z - position.z) * (position4.z - position.z) + ((position4.x - position.x) * (position4.x - position.x) + (position4.y - position.y) * (position4.y - position.y));
					num4 = P_0.charaCount;
					if (num3 + 1 >= num4)
					{
						break;
					}
					num2 = (uint)(num3 + 1);
					num3++;
				}
				if (num4 > 18)
				{
					global::System.Array.Sort(orderedCharacters, CharaWithDepth.CompareFartherFirst);
				}
				else
				{
					if (num4 < 2)
					{
						return;
					}
					int num5 = 1;
					long num6 = 0L;
					int num7 = 0;
					while (true)
					{
						long num8 = num6;
						int num9 = num7;
						while (true)
						{
							CharaWithDepth[] array3 = orderedCharacters;
							CharaWithDepth charaWithDepth2 = array3[(nint)num8];
							if (charaWithDepth2 == null)
							{
								throw new global::System.NullReferenceException();
							}
							CharaWithDepth charaWithDepth3 = array3[num9 + 1];
							if (!(charaWithDepth2.depth < charaWithDepth3.depth))
							{
								break;
							}
							object obj = charaWithDepth3;
							if (((!array3.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) != null)
							{
								array3[(nint)num8] = charaWithDepth3;
								CharaWithDepth[] array4 = orderedCharacters;
								object obj2 = charaWithDepth2;
								if (((!array4.GetType().GetElementType().IsInstanceOfType(obj2)) ? null : obj2) == null)
								{
									throw new global::System.ArrayTypeMismatchException();
								}
								array4[num9 + 1] = charaWithDepth2;
								if (num8 + 1L < 2L)
								{
									break;
								}
								num8 += -1L;
								num9 += -1;
								continue;
							}
							throw new global::System.ArrayTypeMismatchException();
						}
						if (num5 + 1 >= P_0.charaCount)
						{
							break;
						}
						num5++;
						num6++;
						num7++;
					}
				}
			}
		}

		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private void _003COnPreCull_003Eg__SetVisibleCharacter_007C17_4(int index, ref _003C_003Ec__DisplayClass17_0 P_1)
		{
			if (P_1.charaCount < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				orderedCharacters[(nint)num].character.SetGameObjectLayers((index != num2) ? hiddenLayer : renderLayer);
				if (num2 + 1 >= P_1.charaCount)
				{
					break;
				}
				num++;
				num2++;
			}
		}
	}
}
