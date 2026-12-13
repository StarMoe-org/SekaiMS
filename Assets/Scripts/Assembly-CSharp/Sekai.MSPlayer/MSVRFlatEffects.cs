using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using Sekai.Rendering.Mysekai;

namespace Sekai.MSPlayer
{
	/// <summary>
	/// Switches off, for the VR eyes, what only works on a flat picture (as SekaiVL's ReSekaiFlatEffectsOff does for the
	/// live): a global volume above MySEKAI's own turns the depth of field (made for the diorama view from above) and the
	/// screen and sun flares off while VR is on; particles that face the picture plane face the camera position instead
	/// during the eye renders, so the two eyes agree.
	/// </summary>
	public sealed class MSVRFlatEffects : IDisposable
	{
		private const float ScanInterval = 0.5f;

		private readonly List<ParticleSystemRenderer> particles = new List<ParticleSystemRenderer>();
		private readonly List<ParticleSystemRenderer> turned = new List<ParticleSystemRenderer>();
		private float nextScan;
		private GameObject overrideObject;
		private VolumeProfile overrideProfile;

		public MSVRFlatEffects(Camera camera)
		{
			overrideProfile = ScriptableObject.CreateInstance<VolumeProfile>();
			overrideProfile.hideFlags = HideFlags.HideAndDontSave;
			overrideProfile.Add<FastDofVolume>().intensity.Override(0f);
			MysekaiFlareParaVolume flare = overrideProfile.Add<MysekaiFlareParaVolume>();
			flare.isScreenFlareActive.Override(false);
			flare.isSunFlareActive.Override(false);
			overrideObject = new GameObject("MSVRFlatEffectsOff") { hideFlags = HideFlags.HideAndDontSave, layer = VolumeLayer(camera) };
			var volume = overrideObject.AddComponent<Volume>();
			volume.isGlobal = true;
			volume.priority = 1000000f;
			volume.weight = 1f;
			volume.sharedProfile = overrideProfile;
		}

		/// <summary>A layer the camera's volumes are taken from, so it sees the override.</summary>
		private static int VolumeLayer(Camera camera)
		{
			int mask = camera.GetUniversalAdditionalCameraData().volumeLayerMask;
			for (int layer = 0; layer < 32; layer++)
			{
				if ((mask & (1 << layer)) != 0) return layer;
			}
			return camera.gameObject.layer;
		}

		/// <summary>Right before the eyes render.</summary>
		public void Begin()
		{
			if (Time.unscaledTime >= nextScan)
			{
				nextScan = Time.unscaledTime + ScanInterval;
				particles.Clear();
				particles.AddRange(UnityEngine.Object.FindObjectsOfType<ParticleSystemRenderer>());
			}
			turned.Clear();
			foreach (ParticleSystemRenderer renderer in particles)
			{
				if (renderer == null || renderer.alignment != ParticleSystemRenderSpace.View || renderer.renderMode == ParticleSystemRenderMode.Stretch) continue;
				renderer.alignment = ParticleSystemRenderSpace.Facing;
				turned.Add(renderer);
			}
		}

		/// <summary>Right after the eyes rendered.</summary>
		public void End()
		{
			foreach (ParticleSystemRenderer renderer in turned)
			{
				if (renderer != null) renderer.alignment = ParticleSystemRenderSpace.View;
			}
			turned.Clear();
		}

		public void Dispose()
		{
			End();
			particles.Clear();
			if (overrideObject != null) UnityEngine.Object.Destroy(overrideObject);
			overrideObject = null;
			if (overrideProfile != null)
			{
				foreach (VolumeComponent component in overrideProfile.components)
				{
					if (component != null) UnityEngine.Object.Destroy(component);
				}
				UnityEngine.Object.Destroy(overrideProfile);
			}
			overrideProfile = null;
		}
	}
}
