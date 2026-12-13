using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Sekai.UI;
using UnityEngine;
using UnityEngine.Serialization;

namespace Sekai.Mysekai
{
	public class Object3DPreview : global::UnityEngine.MonoBehaviour
	{
		[StructLayout((LayoutKind)3)]
		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private struct _003CCreateTextureAsync_003Ed__32 : global::System.Runtime.CompilerServices.IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public global::Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder<global::UnityEngine.Texture2D> _003C_003Et__builder;

			public Object3DPreview _003C_003E4__this;

			public global::System.Threading.CancellationToken ct;

			internal global::System.Collections.Generic.List<global::UnityEngine.Texture2D> _003CstreamingTextures_003E5__2;

			internal global::Cysharp.Threading.Tasks.UniTask<bool>.Awaiter _003C_003Eu__1;

			internal global::Cysharp.Threading.Tasks.UniTask<global::UnityEngine.Texture2D>.Awaiter _003C_003Eu__2;

			public void MoveNext()
			{
				global::UnityEngine.Texture2D result;
				int num2;
				try
				{
					int num = _003C_003E1__state;
					Object3DPreview object3DPreview = _003C_003E4__this;
					if ((uint)num >= 2u)
					{
						_003CstreamingTextures_003E5__2 = object3DPreview.RequestFullMipmapTextures();
					}
					bool flag = default;
					global::System.Exception ex2;
					try
					{
						global::Cysharp.Threading.Tasks.UniTask<bool>.Awaiter awaiter;
						global::Cysharp.Threading.Tasks.UniTask<global::UnityEngine.Texture2D>.Awaiter awaiter2;
						if (num == 0)
						{
							awaiter = _003C_003Eu__1;
							_003C_003Eu__1 = default;
							_003C_003E1__state = -1;
							flag = true;
						}
						else
						{
							if (num == 1)
							{
								awaiter2 = _003C_003Eu__2;
								_003C_003Eu__2 = default;
								_003C_003E1__state = -1;
								flag = true;
								result = awaiter2.GetResult();
								ex2 = null;
								num2 = 8;
								goto IL_04b7;
							}
							global::System.Threading.CancellationToken cancellationToken = ct;
							global::System.Collections.Generic.List<global::UnityEngine.Texture2D> textures = _003CstreamingTextures_003E5__2;
							flag = (uint)num >> 31 != 0;
							global::Cysharp.Threading.Tasks.UniTask<bool> task = WaitFullMipmapLoadedAsync(textures, cancellationToken);
							flag = (uint)num >> 31 != 0;
							if (task.Status != global::Cysharp.Threading.Tasks.UniTaskStatus.Pending)
							{
								global::Cysharp.Threading.Tasks.UniTask<bool>.Awaiter awaiter3 = new global::Cysharp.Threading.Tasks.UniTask<bool>.Awaiter(in task);
								flag = (uint)num >> 31 != 0;
								awaiter = awaiter3;
								goto IL_024e;
							}
							_003C_003E1__state = 0;
							_003C_003Eu__1 = new global::Cysharp.Threading.Tasks.UniTask<bool>.Awaiter(in task);
							flag = false;
							global::Cysharp.Threading.Tasks.UniTask<bool>.Awaiter awaiter4 = new global::Cysharp.Threading.Tasks.UniTask<bool>.Awaiter(in task);
							flag = false;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter4, ref this);
							goto end_IL_0067;
						}
						IL_024e:
						if (awaiter.GetResult() || global::CP.GameObjectUtility.IsNull(object3DPreview) || global::CP.GameObjectUtility.IsNull(object3DPreview._previewContent) || global::CP.GameObjectUtility.IsNull(object3DPreview._previewContent.RenderTexture))
						{
							result = null;
							ex2 = null;
							num2 = 8;
							goto IL_04b7;
						}
						global::Cysharp.Threading.Tasks.UniTask<global::UnityEngine.Texture2D> task2 = global::Sekai.ScreenShotUtility.ConvertToTexture2DFromRenderTexture(object3DPreview._previewContent.RenderTexture);
						if (task2.Status != global::Cysharp.Threading.Tasks.UniTaskStatus.Pending)
						{
							awaiter2 = new global::Cysharp.Threading.Tasks.UniTask<global::UnityEngine.Texture2D>.Awaiter(in task2);
							result = awaiter2.GetResult();
							ex2 = null;
							num2 = 8;
							goto IL_04b7;
						}
						_003C_003E1__state = 1;
						_003C_003Eu__2 = new global::Cysharp.Threading.Tasks.UniTask<global::UnityEngine.Texture2D>.Awaiter(in task2);
						flag = false;
						global::Cysharp.Threading.Tasks.UniTask<global::UnityEngine.Texture2D>.Awaiter awaiter5 = new global::Cysharp.Threading.Tasks.UniTask<global::UnityEngine.Texture2D>.Awaiter(in task2);
						flag = false;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter5, ref this);
						end_IL_0067:;
					}
					catch (global::System.Exception ex)
					{
						ex2 = ex;
						num2 = 0;
						result = null;
						goto IL_04b7;
					}
					flag = false;
					ex2 = null;
					num2 = 6;
					result = null;
					IL_04b7:
					if (flag)
					{
						global::System.Collections.Generic.List<global::UnityEngine.Texture2D>.Enumerator enumerator = _003CstreamingTextures_003E5__2.GetEnumerator();
						try
						{
							while (enumerator.MoveNext())
							{
								global::UnityEngine.Texture2D current = enumerator.Current;
								if (!global::CP.GameObjectUtility.IsNull(current))
								{
									current.ClearRequestedMipmapLevel();
								}
							}
						}
						finally
						{
							if (flag)
							{
								enumerator.Dispose();
							}
						}
					}
					if (ex2 != null)
					{
						throw ex2;
					}
				}
				catch (global::System.Exception exception)
				{
					_003C_003E1__state = -2;
					_003CstreamingTextures_003E5__2 = null;
					_003C_003Et__builder.SetException(exception);
					return;
				}
				if (num2 == 8)
				{
					_003C_003E1__state = -2;
					_003CstreamingTextures_003E5__2 = null;
					_003C_003Et__builder.SetResult(result);
				}
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			public void SetStateMachine(global::System.Runtime.CompilerServices.IAsyncStateMachine stateMachine)
			{
				_003C_003Et__builder.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private struct _003CWaitFullMipmapLoadedAsync_003Ed__34 : global::System.Runtime.CompilerServices.IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public global::Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

			public global::System.Collections.Generic.List<global::UnityEngine.Texture2D> textures;

			public global::System.Threading.CancellationToken ct;

			internal bool _003CallLoaded_003E5__2;

			internal int _003Cframe_003E5__3;

			internal global::Cysharp.Threading.Tasks.UniTask<bool>.Awaiter _003C_003Eu__1;

			public void MoveNext()
			{
				bool result;
				try
				{
					int num = _003C_003E1__state;
					global::Cysharp.Threading.Tasks.UniTask<bool>.Awaiter awaiter;
					bool flag;
					if (num == 0)
					{
						awaiter = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						_003C_003E1__state = -1;
						flag = true;
						goto IL_0122;
					}
					global::Cysharp.Threading.Tasks.UniTask<bool>.Awaiter awaiter2;
					if (num == 1)
					{
						awaiter2 = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						_003C_003E1__state = -1;
						result = awaiter2.GetResult();
						goto IL_05c3;
					}
					int num2;
					if (textures.Count != 0)
					{
						_003CallLoaded_003E5__2 = false;
						_003Cframe_003E5__3 = 0;
						flag = (uint)num >> 31 != 0;
						num2 = 0;
					}
					else
					{
						goto end_IL_0006;
					}
					IL_017b:
					if (num2 < 90)
					{
						global::System.Collections.Generic.List<global::UnityEngine.Texture2D> list = textures;
						_003CallLoaded_003E5__2 = true;
						global::System.Collections.Generic.List<global::UnityEngine.Texture2D>.Enumerator enumerator = list.GetEnumerator();
						global::System.Exception ex2;
						while (true)
						{
							bool flag2;
							try
							{
								if (enumerator.MoveNext())
								{
									if (global::CP.GameObjectUtility.IsNull(enumerator.Current))
									{
										continue;
									}
									flag2 = enumerator.Current.IsRequestedMipmapLevelLoaded();
									goto IL_029d;
								}
							}
							catch (global::System.Exception ex)
							{
								ex2 = ex;
								if (flag)
								{
									goto IL_030d;
								}
								break;
							}
							goto IL_02c9;
							IL_029d:
							if (flag2)
							{
								continue;
							}
							_003CallLoaded_003E5__2 = false;
							goto IL_02c9;
							IL_030d:
							enumerator.Dispose();
							break;
							IL_02c9:
							if (!flag)
							{
								ex2 = null;
								break;
							}
							ex2 = null;
							goto IL_030d;
						}
						if (ex2 != null)
						{
							throw ex2;
						}
						if (!_003CallLoaded_003E5__2)
						{
							global::Cysharp.Threading.Tasks.UniTask<bool> task = global::Cysharp.Threading.Tasks.UniTask.NextFrame(ct).SuppressCancellationThrow();
							if (task.Status != global::Cysharp.Threading.Tasks.UniTaskStatus.Pending)
							{
								awaiter = new global::Cysharp.Threading.Tasks.UniTask<bool>.Awaiter(in task);
								goto IL_0122;
							}
							_003C_003E1__state = 0;
							_003C_003Eu__1 = new global::Cysharp.Threading.Tasks.UniTask<bool>.Awaiter(in task);
							global::Cysharp.Threading.Tasks.UniTask<bool>.Awaiter awaiter3 = new global::Cysharp.Threading.Tasks.UniTask<bool>.Awaiter(in task);
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter3, ref this);
							return;
						}
					}
					global::Cysharp.Threading.Tasks.UniTask<bool> task2 = global::Cysharp.Threading.Tasks.UniTask.NextFrame(ct).SuppressCancellationThrow();
					if (task2.Status != global::Cysharp.Threading.Tasks.UniTaskStatus.Pending)
					{
						awaiter2 = new global::Cysharp.Threading.Tasks.UniTask<bool>.Awaiter(in task2);
						result = awaiter2.GetResult();
						goto IL_05c3;
					}
					_003C_003E1__state = 1;
					_003C_003Eu__1 = new global::Cysharp.Threading.Tasks.UniTask<bool>.Awaiter(in task2);
					global::Cysharp.Threading.Tasks.UniTask<bool>.Awaiter awaiter4 = new global::Cysharp.Threading.Tasks.UniTask<bool>.Awaiter(in task2);
					_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter4, ref this);
					return;
					IL_0122:
					if (awaiter.GetResult())
					{
						result = true;
						goto IL_05c3;
					}
					int num3 = _003Cframe_003E5__3;
					_003Cframe_003E5__3 = num3 + 1;
					num2 = num3 + 1;
					goto IL_017b;
					end_IL_0006:;
				}
				catch (global::System.Exception exception)
				{
					_003C_003E1__state = -2;
					_003C_003Et__builder.SetException(exception);
					return;
				}
				result = false;
				IL_05c3:
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetResult(result);
				return;
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			public void SetStateMachine(global::System.Runtime.CompilerServices.IAsyncStateMachine stateMachine)
			{
				_003C_003Et__builder.SetStateMachine(stateMachine);
			}
		}

		[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("targetImage")]
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage _targetImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsLoadingCircle _loadingCircleObject;

		[global::UnityEngine.SerializeField]
		private Object3DPreviewContent _previewContentPrefab;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Quaternion __previewRotation = global::UnityEngine.Quaternion.Euler(-20f, 45f, -20f);

		[global::UnityEngine.SerializeField]
		private global::Sekai.EventSystemGestureListener _eventSystemGestureListener;

		[global::UnityEngine.SerializeField]
		private bool _enablePinchInOut;

		private Object3DPreviewContent _previewContent;

		private float _currentZoomValue = 100f;

		private const int MIN_ZOOM_VALUE = 100;

		private const int MAX_ZOOM_VALUE = 200;

		public float PreviewSize => _targetImage.rectTransform.rect.width;

		public global::UnityEngine.Vector3 CameraForward => _previewContent.CameraForward;

		public global::UnityEngine.Vector3 CameraPosition => _previewContent.transform.position;

		public void Setup(global::UnityEngine.GameObject obj, bool isNeedRotator, float scale = 1f, float minLength = 0f, global::System.IDisposable disposeTarget = null, global::UnityEngine.Vector3? settingPosition = null)
		{
			if (!SetupPreProcess(obj))
			{
				return;
			}
			_previewContent = UnityEngine.Object.Instantiate(_previewContentPrefab);
			MysekaiMaterialUtility.SetupFor3DPreview(obj);
			global::Sekai.UI.CustomRawImage targetImage = _targetImage;
			_previewContent.Setup(targetImage.rectTransform.rect, obj, __previewRotation, scale, minLength, disposeTarget, settingPosition);
			if (_enablePinchInOut)
			{
				if (!(_eventSystemGestureListener != null))
				{
					SetupPostProcess(obj, isNeedRotator);
					return;
				}
				_eventSystemGestureListener.OnPinchScale.RemoveAllListeners();
				_eventSystemGestureListener.OnPinchScale.AddListener(OnPinchScale);
			}
			SetupPostProcess(obj, isNeedRotator);
		}

		public void SetExDisposeCallback(global::System.Action onDispose)
		{
			_previewContent.OnExDispose = onDispose;
		}

		private void OnPinchScale(global::Sekai.PointerGestureData data)
		{
			if (_enablePinchInOut && !(_previewContent == null))
			{
				float deltaScale = data.DeltaScale;
				if (!(global::System.Math.Abs(deltaScale) <= 0.1f))
				{
					UpdatePinch(-deltaScale);
				}
			}
		}

		private void UpdatePinch(float zoomValue)
		{
			float currentZoomValue = _currentZoomValue;
			Object3DPreviewContent previewContent = _previewContent;
			float currentZoomValue2;
			if (!(currentZoomValue + zoomValue < 100f))
			{
				float num = currentZoomValue + zoomValue;
				float num2 = 200f;
				float num3 = num;
				uint num4 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
				uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num2);
				currentZoomValue2 = ((num3 == num2) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | num5)) : (((num4 & 0x7FFFFFFF) > 2139095040 && (num4 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : ((!(num3 < num2)) ? num2 : num3))))));
			}
			else
			{
				currentZoomValue2 = 100f;
			}
			_currentZoomValue = currentZoomValue2;
			float value;
			if (!(currentZoomValue + zoomValue < 100f))
			{
				float num6 = currentZoomValue + zoomValue;
				float num7 = 200f;
				float num8 = num6;
				uint num9 = (uint)global::System.BitConverter.SingleToInt32Bits(num8);
				uint num10 = (uint)global::System.BitConverter.SingleToInt32Bits(num7);
				value = ((num8 == num7) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | num10)) : (((num9 & 0x7FFFFFFF) > 2139095040 && (num9 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040 && (num10 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num9 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : ((!(num8 < num7)) ? num7 : num8))))));
			}
			else
			{
				value = 100f;
			}
			previewContent.UpdateCameraZoom(value);
		}

		private bool SetupPreProcess(global::UnityEngine.GameObject obj)
		{
			Release();
			HidePreviewImage();
			ShowLoadingCircle();
			bool flag = obj == null;
			if (flag)
			{
				global::UnityEngine.Debug.LogWarning("The object to setup in Object3DPreview is null.");
				HideLoadingCircle();
				ShowPreviewImage();
			}
			return !flag;
		}

		private void SetupPostProcess(global::UnityEngine.GameObject obj, bool isNeedRotator)
		{
			obj.SetActive(value: true);
			Object3DPreviewContent previewContent = _previewContent;
			_targetImage.texture = previewContent.RenderTexture;
			_targetImage.gameObject.SetActive(value: true);
			HideLoadingCircle();
			ShowPreviewImage();
			if (isNeedRotator)
			{
				SetupTargetRotator();
			}
		}

		private void SetupTargetRotator()
		{
			if (!(_previewContent == null))
			{
				global::Sekai.UI.CustomRawImage targetImage = _targetImage;
				_previewContent.SetupTargetRotator(targetImage.rectTransform);
			}
		}

		public void SetIsRotatorActive(bool isActive)
		{
			if (!(_previewContent == null))
			{
				Object3DPreviewContent previewContent = _previewContent;
				if (isActive)
				{
					previewContent.SetupTargetRotator(_targetImage.rectTransform);
				}
				else
				{
					previewContent.RemoveTargetRotator();
				}
			}
		}

		public void SetTargetParentRotation(global::UnityEngine.Vector3 v3)
		{
			if (_previewContent != null)
			{
				_previewContent.SetTargetParentRotation(v3);
			}
		}

		public void ShowPreviewImage()
		{
			if (!global::CP.GameObjectUtility.IsNull(_targetImage))
			{
				_targetImage.gameObject.SetActive(value: true);
			}
		}

		public void HidePreviewImage()
		{
			if (!global::CP.GameObjectUtility.IsNull(_targetImage))
			{
				_targetImage.gameObject.SetActive(value: false);
			}
		}

		public void ShowLoadingCircle()
		{
			if (!global::CP.GameObjectUtility.IsNull(_loadingCircleObject))
			{
				_loadingCircleObject.Enable = true;
			}
		}

		public void HideLoadingCircle()
		{
			if (!global::CP.GameObjectUtility.IsNull(_loadingCircleObject))
			{
				_loadingCircleObject.Enable = false;
			}
		}

		public void Release()
		{
			_targetImage.gameObject.SetActive(value: false);
			_targetImage.texture = null;
			if (!(_previewContent == null))
			{
				UnityEngine.Object.Destroy(_previewContent.gameObject);
			}
		}

		private void OnDestroy()
		{
			Release();
		}

		public global::UnityEngine.Texture GetTexture()
		{
			return _targetImage.texture;
		}

		[global::System.Runtime.CompilerServices.AsyncStateMachineAttribute(typeof(_003CCreateTextureAsync_003Ed__32))]
		public global::Cysharp.Threading.Tasks.UniTask<global::UnityEngine.Texture2D> CreateTextureAsync(global::System.Threading.CancellationToken ct = default(global::System.Threading.CancellationToken))
		{
			_003CCreateTextureAsync_003Ed__32 obj = new _003CCreateTextureAsync_003Ed__32
			{
				_003C_003E1__state = -1,
				_003C_003E4__this = this,
				ct = ct
			};
			obj.MoveNext();
			return ((global::Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder<global::UnityEngine.Texture2D>)obj._003C_003Et__builder).Task;
		}

		private global::System.Collections.Generic.List<global::UnityEngine.Texture2D> RequestFullMipmapTextures()
		{
			global::System.Collections.Generic.List<global::UnityEngine.Texture2D> list = new global::System.Collections.Generic.List<global::UnityEngine.Texture2D>();
			if (!(_previewContent == null))
			{
				global::UnityEngine.Renderer[] componentsInChildren = _previewContent.GetComponentsInChildren<global::UnityEngine.Renderer>(includeInactive: true);
				if (componentsInChildren.Length < 1)
				{
					return list;
				}
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					global::UnityEngine.Material[] sharedMaterials = componentsInChildren[(nint)num].sharedMaterials;
					if (sharedMaterials.Length >= 1)
					{
						long num3 = 0L;
						while (true)
						{
							global::UnityEngine.Material material = sharedMaterials[(nint)num3];
							if (!(material == null))
							{
								int[] texturePropertyNameIDs = material.GetTexturePropertyNameIDs();
								if (texturePropertyNameIDs.Length >= 1)
								{
									long num4 = 0L;
									while (true)
									{
										global::UnityEngine.Texture texture = material.GetTexture(texturePropertyNameIDs[(nint)num4]);
										if (texture is not null && texture is global::UnityEngine.Texture2D)
										{
											global::UnityEngine.Texture2D texture2D = texture as global::UnityEngine.Texture2D;
											if (texture2D.streamingMipmaps && !list.Contains(texture2D))
											{
												texture2D.requestedMipmapLevel = 0;
												list.Add(texture2D);
											}
										}
										if (num4 + 1L >= texturePropertyNameIDs.Length)
										{
											break;
										}
										num4++;
									}
								}
							}
							if (num3 + 1L >= sharedMaterials.Length)
							{
								break;
							}
							num3++;
						}
					}
					if (num2 + 1 >= componentsInChildren.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
				return list;
			}
			return list;
		}

		[global::System.Runtime.CompilerServices.AsyncStateMachineAttribute(typeof(_003CWaitFullMipmapLoadedAsync_003Ed__34))]
		private static global::Cysharp.Threading.Tasks.UniTask<bool> WaitFullMipmapLoadedAsync(global::System.Collections.Generic.List<global::UnityEngine.Texture2D> textures, global::System.Threading.CancellationToken ct)
		{
			_003CWaitFullMipmapLoadedAsync_003Ed__34 obj = new _003CWaitFullMipmapLoadedAsync_003Ed__34
			{
				_003C_003E1__state = -1,
				textures = textures,
				ct = ct
			};
			obj.MoveNext();
			return ((global::Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder<bool>)obj._003C_003Et__builder).Task;
		}

		public void ResetRotation()
		{
			if (!(_previewContent == null))
			{
				_previewContent.ResetRotation();
			}
		}

		public void SetCameraForCustomFixture(global::UnityEngine.Vector2 v2)
		{
			_previewContent.SetCameraForCustomFixture(v2);
		}

		public void SetCameraPositionOffset(global::UnityEngine.Vector3 offset)
		{
			_previewContent.SetCameraPositionOffset(new global::UnityEngine.Vector2
			{
				x = offset.x,
				y = offset.y
			});
		}

		public void SetCameraDistance(float distance)
		{
			_previewContent.SetCameraDistance(distance);
		}
	}
}
