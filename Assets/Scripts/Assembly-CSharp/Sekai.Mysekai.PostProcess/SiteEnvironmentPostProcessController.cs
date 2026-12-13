using System;
using CP;
using UnityEngine;

namespace Sekai.Mysekai.PostProcess
{
	public class SiteEnvironmentPostProcessController
	{
		private bool _isSetup;

		private global::Sekai.Mysekai.DepthOfFieldController _depthOfFieldController;

		public void Setup(global::Sekai.Mysekai.EnvironmentPostProcessingView view)
		{
			if (!_isSetup)
			{
				_isSetup = true;
				_depthOfFieldController = new global::Sekai.Mysekai.DepthOfFieldController();
				_depthOfFieldController.Setup(view);
			}
		}

		public void OnUpdate(float deltaTime, global::Sekai.Mysekai.FieldCamera fieldCamera)
		{
			_depthOfFieldController.OnUpdate(deltaTime, fieldCamera);
		}

		public void SetFocus(global::UnityEngine.Transform target)
		{
			object[] args;
			string formatMessage;
			if (_isSetup)
			{
				global::Sekai.Mysekai.DepthOfFieldController depthOfFieldController = _depthOfFieldController;
				if (depthOfFieldController != null)
				{
					depthOfFieldController.SetFocus(target);
					return;
				}
				args = global::System.Array.Empty<object>();
				formatMessage = "DepthOfFieldController が null です";
			}
			else
			{
				args = global::System.Array.Empty<object>();
				formatMessage = "セットアップが行われていません";
			}
			global::CP.LogUtility.LogError(formatMessage, args);
		}

		public void SetFocus(global::UnityEngine.Transform[] targets)
		{
			object[] args;
			string formatMessage;
			if (_isSetup)
			{
				global::Sekai.Mysekai.DepthOfFieldController depthOfFieldController = _depthOfFieldController;
				if (depthOfFieldController != null)
				{
					depthOfFieldController.SetFocus(targets);
					return;
				}
				args = global::System.Array.Empty<object>();
				formatMessage = "DepthOfFieldController が null です";
			}
			else
			{
				args = global::System.Array.Empty<object>();
				formatMessage = "セットアップが行われていません";
			}
			global::CP.LogUtility.LogError(formatMessage, args);
		}
	}
}
