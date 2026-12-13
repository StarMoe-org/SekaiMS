using System.Collections.Generic;
using UnityEngine;

namespace ResoDynamix.Runtime.Scripts
{
	public class ResoDynamix : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::System.Collections.Generic.List<global::ResoDynamix.Runtime.Scripts.ResoDynamixController> _controllers;

		public static ResoDynamix Instance { get; private set; }

		public global::UnityEngine.Vector4 ScreenParams
		{
			get
			{
				global::System.Collections.Generic.List<global::ResoDynamix.Runtime.Scripts.ResoDynamixController> controllers = _controllers;
				float num;
				float num2;
				if (controllers.Count != 0)
				{
					ResoDynamixController resoDynamixController = controllers[0];
					int width = global::UnityEngine.Screen.width;
					float resultRenderScale = resoDynamixController.ResultRenderScale;
					int height = global::UnityEngine.Screen.height;
					float resultRenderScale2 = resoDynamixController.ResultRenderScale;
					num = resultRenderScale * (float)width;
					num2 = resultRenderScale2 * (float)height;
				}
				else
				{
					int width2 = global::UnityEngine.Screen.width;
					int height2 = global::UnityEngine.Screen.height;
					num = width2;
					num2 = height2;
				}
				return new global::UnityEngine.Vector4
				{
					x = num,
					y = num2,
					z = 1f / num + 1f,
					w = 1f / num2 + 1f
				};
			}
		}

		public void AddController(ResoDynamixController resoDynamixController)
		{
			if (!_controllers.Contains(resoDynamixController))
			{
				_controllers.Add(resoDynamixController);
			}
		}

		public void RemoveController(ResoDynamixController resoDynamixController)
		{
			if (_controllers.Contains(resoDynamixController))
			{
				_controllers.Remove(resoDynamixController);
			}
		}

		private void Awake()
		{
			Instance = this;
		}

		private void OnDestroy()
		{
			Instance = null;
		}

		public int GetControllerCount()
		{
			return _controllers.Count;
		}

		public ResoDynamixController GetController(int no)
		{
			return _controllers[no];
		}

		public static ResoDynamixController FindController(global::UnityEngine.Camera camera)
		{
			if (Instance == null)
			{
				return null;
			}
			if (Instance._controllers != null)
			{
				int num = 0;
				while (true)
				{
					ResoDynamix resoDynamix = Instance;
					if (num >= resoDynamix._controllers.Count)
					{
						return null;
					}
					bool flag = resoDynamix._controllers[num].BaseCamera == camera;
					ResoDynamixController resoDynamixController = Instance._controllers[num];
					if (flag)
					{
						return resoDynamixController;
					}
					bool flag2 = resoDynamixController.IsOverlayCamera(camera);
					resoDynamixController = Instance._controllers[num];
					if (flag2)
					{
						return resoDynamixController;
					}
					if (resoDynamixController.FinalBlitCamera == camera)
					{
						break;
					}
					num++;
				}
				return Instance._controllers[num];
			}
			return null;
		}
	}
}
