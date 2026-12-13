using CP;
using Cysharp.Threading.Tasks;
using Sekai.ApiData;
using Sekai.Extensions;
using Sekai.UI;
using Sekai.Utility;
using UnityEngine;

namespace Sekai.Mysekai
{
	public sealed class MysekaiGetBlueprintView : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private MysekaiBlueprint3DPreview _blueprint3DPreview;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsBlueprintIcon _blueprintIcon;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UIPartsCommonBalloon _nameBalloon;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _showsBalloonButton;

		public async global::Cysharp.Threading.Tasks.UniTask Setup(global::Sekai.UserResource resource)
		{
			_nameBalloon.Initialize();
			_showsBalloonButton.RemoveAllAndAddListener(() =>
			{
				ShowsBalloon(resource);
			});
			global::Sekai.SceneManager.Scene currentScene = global::CP.SingletonMonoBehaviour<global::Sekai.SceneManager>.Instance.CurrentScene;
			_showsBalloonButton.SE = ((currentScene != global::Sekai.SceneManager.Scene.Mysekai) ? global::Sekai.UI.SeType.Decide : global::Sekai.UI.SeType.MysekaiDecide);
			_blueprintIcon.Setup();
			global::Sekai.ApiData.MasterMysekaiBlueprint mysekaiBlueprint = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiBlueprint(resource.resourceId);
			await _blueprint3DPreview.SetupAsync(mysekaiBlueprint, 1);
			_blueprint3DPreview.gameObject.SetActive(value: true);
		}

		private void ShowsBalloon(global::Sekai.UserResource userResource)
		{
			string resourceName = global::Sekai.Utility.ResourceBoxUtility.GetResourceName(userResource);
			_nameBalloon.Setup(resourceName);
		}
	}
}
