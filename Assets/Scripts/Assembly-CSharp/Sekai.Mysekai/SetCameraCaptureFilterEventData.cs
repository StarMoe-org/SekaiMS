using System;
using CP;
using Sekai.ApiData;
using Sekai.Rendering.Mysekai;

namespace Sekai.Mysekai
{
	public sealed class SetCameraCaptureFilterEventData : MysekaiEventDataBase
	{
		public readonly global::Sekai.Rendering.Mysekai.MysekaCameraCaptureFilterType FilterType;

		public SetCameraCaptureFilterEventData(int photoEffectId)
			: base(MysekaiEventType.SetCameraCaptureFilter)
		{
			global::Sekai.ApiData.MasterMysekaiPhotoEffect masterMysekaiPhotoEffect = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiPhotoEffect(photoEffectId);
			if (masterMysekaiPhotoEffect != null)
			{
				FilterType = GetCaptureFilterType(masterMysekaiPhotoEffect.PhotoEffectType);
				return;
			}
			throw new global::System.ArgumentNullException($"MasterMysekaiPhotoEffect is null. id: {photoEffectId}");
		}

		private global::Sekai.Rendering.Mysekai.MysekaCameraCaptureFilterType GetCaptureFilterType(global::Sekai.MysekaiPhotoEffectType photoEffectType)
		{
			if ((uint)(photoEffectType + 1) < 3u)
			{
				return (global::Sekai.Rendering.Mysekai.MysekaCameraCaptureFilterType)(photoEffectType + 1);
			}
			throw new global::System.ArgumentOutOfRangeException();
		}
	}
}
