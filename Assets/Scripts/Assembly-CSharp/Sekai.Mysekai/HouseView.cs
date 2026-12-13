using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Beebyte.Obfuscator;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.Extensions;
using Sekai.Mysekai.Data;
using Sekai.Mysekai.Site;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class HouseView : global::UnityEngine.MonoBehaviour
	{
		private static global::Sekai.Mysekai.Data.MysekaiGraphicsConfig _config;

		public static readonly global::UnityEngine.Vector2 BOXCOLLIDER_SIZE = new global::UnityEngine.Vector2
		{
			x = 0.4f,
			y = 0.4f
		};

		public static readonly global::UnityEngine.Vector3 BOXCOLLIDER_CENTER = new global::UnityEngine.Vector3
		{
			x = 0.5f,
			z = -1.5f
		};

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform insideDoorActionPoint;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform outsideDoorActionPoint;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Animator _animator;

		private global::UnityEngine.Material[] _materials;

		private global::UnityEngine.SkinnedMeshRenderer _skinnedMeshRenderer;

		private global::System.Collections.Generic.HashSet<string> _ignoreSeMap = new global::System.Collections.Generic.HashSet<string>();

		public global::UnityEngine.Transform InsideDoorActionPoint
		{
			get
			{
				return insideDoorActionPoint;
			}
			set
			{
				insideDoorActionPoint = value;
			}
		}

		public global::UnityEngine.Transform OutsideDoorActionPoint
		{
			get
			{
				return outsideDoorActionPoint;
			}
			set
			{
				outsideDoorActionPoint = value;
			}
		}

		public global::UnityEngine.Material[] Materials
		{
			get
			{
				global::UnityEngine.Material[] materials = _materials;
				if (materials == null)
				{
					_materials = (from material in GetComponentsInChildren<global::UnityEngine.Renderer>().SelectMany((global::UnityEngine.Renderer renderer) => renderer.sharedMaterials)
						where material != null
						select material).ToArray();
					materials = _materials;
				}
				return materials;
			}
		}

		public void AttachComponents(global::UnityEngine.Transform insideDoorTransform, global::UnityEngine.Transform outsideDoorTransform, global::UnityEngine.Animator animator)
		{
			insideDoorActionPoint = insideDoorTransform;
			outsideDoorActionPoint = outsideDoorTransform;
			_animator = animator;
		}

		public void SetAnimationTrigger(string trigger)
		{
			_animator.SetTrigger(trigger);
		}

		public async global::Cysharp.Threading.Tasks.UniTask PlayAnimationAsync(string stateName, global::System.Threading.CancellationToken ct)
		{
			_animator.Play(stateName);
			await global::Cysharp.Threading.Tasks.UniTask.Yield();
			global::UnityEngine.AnimatorStateInfo currentAnimatorStateInfo = _animator.GetCurrentAnimatorStateInfo(0);
			if (currentAnimatorStateInfo.length != 0f)
			{
				float num = currentAnimatorStateInfo.length;
				float animationLength = num;
				float currentTime = 0f;
				float num2 = 0f;
				while (num2 < num && !ct.IsCancellationRequested)
				{
					currentTime += global::UnityEngine.Time.deltaTime;
					await global::Cysharp.Threading.Tasks.UniTask.Yield();
					num = animationLength;
					num2 = currentTime;
				}
				await ResetAnimation();
			}
		}

		public async global::Cysharp.Threading.Tasks.UniTask ResetAnimation()
		{
			if (_animator != null)
			{
				_animator.Skip("None");
				_animator.Update(0f);
				await global::Cysharp.Threading.Tasks.UniTask.Yield();
			}
		}

		public global::UnityEngine.Vector3 GetBoxCollider2DCenter()
		{
			float x;
			float y;
			float z;
			if (outsideDoorActionPoint == null)
			{
				x = global::UnityEngine.Vector3.zero.x;
				y = global::UnityEngine.Vector3.zero.y;
				z = global::UnityEngine.Vector3.zero.z;
			}
			else
			{
				global::UnityEngine.Transform transform = outsideDoorActionPoint.transform;
				global::UnityEngine.Vector3 position = transform.position;
				global::UnityEngine.Vector3 position2 = transform.position;
				if (transform != null)
				{
					global::UnityEngine.Vector3 vector = base.transform.rotation * new global::UnityEngine.Vector3
					{
						z = 1.2f
					};
					global::UnityEngine.Vector3 position3 = transform.position;
					global::UnityEngine.Vector3 position4 = transform.position;
					float num = vector.x + position3.x;
					float num2 = vector.y + 0f;
					z = vector.z + position4.z;
					y = num2;
					x = num;
				}
				else
				{
					float num3 = position.x + 0.5f;
					z = position2.z + -1.5f;
					y = 0f;
					x = num3;
				}
			}
			return new global::UnityEngine.Vector3
			{
				x = x,
				y = y,
				z = z
			};
		}

		public global::UnityEngine.Vector2 GetBoxCollider2DSize()
		{
			return BOXCOLLIDER_SIZE;
		}

		public void ResetHouseDither()
		{
			global::UnityEngine.Material[] materials = Materials;
			if (materials.Length < 1)
			{
				return;
			}
			long num = 0L;
			while (true)
			{
				materials[(nint)num].SetDitherAlpha(1f);
				if (num + 1L >= materials.Length)
				{
					break;
				}
				num++;
			}
		}

		private void SetHouseDither(float fadeValue)
		{
			global::UnityEngine.Material[] materials = Materials;
			if (materials.Length < 1)
			{
				return;
			}
			long num = 0L;
			while (true)
			{
				materials[(nint)num].SetDitherAlpha(fadeValue);
				if (num + 1L >= materials.Length)
				{
					break;
				}
				num++;
			}
		}

		private static float Remap(float x, float a, float b, float c, float d)
		{
			return (x - a) / (b - a) * (d - c) + c;
		}

		public void UpdateDitherAlpha(global::UnityEngine.Camera cam)
		{
			if (_skinnedMeshRenderer == null)
			{
				_skinnedMeshRenderer = GetComponentInChildren<global::UnityEngine.SkinnedMeshRenderer>(includeInactive: true);
			}
			if (_config == null)
			{
				_config = MysekaiGraphicsConfigLoader.LoadFromResource();
			}
			global::UnityEngine.Bounds localBounds = _skinnedMeshRenderer.localBounds;
			global::UnityEngine.Vector3 position = cam.transform.position;
			global::UnityEngine.Vector3 position2 = transform.position;
			global::UnityEngine.Vector4 vector = _skinnedMeshRenderer.transform.worldToLocalMatrix * new global::UnityEngine.Vector4
			{
				x = position.x - position2.x,
				y = position.y - position2.y,
				z = position.z - position2.z
			};
			float num = CalculateDistance(new global::UnityEngine.Vector3
			{
				x = vector.x,
				y = vector.y,
				z = vector.z
			}, new global::UnityEngine.Vector3
			{
				x = localBounds.center.x - localBounds.extents.x,
				y = localBounds.center.y - localBounds.extents.y,
				z = localBounds.center.z - localBounds.extents.z
			}, new global::UnityEngine.Vector3
			{
				x = localBounds.center.x + localBounds.extents.x,
				y = localBounds.center.y + localBounds.extents.y,
				z = localBounds.center.z + localBounds.extents.z
			});
			global::Sekai.Mysekai.Data.MysekaiGraphicsConfig config = _config;
			float houseDitherEndDistance = config.HouseDitherEndDistance;
			float houseDitherStartDistance = config.HouseDitherStartDistance;
			float houseDither;
			if (!((num - houseDitherEndDistance) / (houseDitherStartDistance - houseDitherEndDistance) + 0f < 0f))
			{
				float num2 = (num - houseDitherEndDistance) / (houseDitherStartDistance - houseDitherEndDistance) + 0f;
				float num3 = 1f;
				float num4 = num2;
				uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
				uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
				houseDither = ((num4 == num3) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | num6)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : ((!(num4 < num3)) ? num3 : num4))))));
			}
			else
			{
				houseDither = 0f;
			}
			SetHouseDither(houseDither);
		}

		private bool CanPlayHouseDoorSe()
		{
			if (global::Sekai.Mysekai.Site.SiteManager.Instance.CurrentSiteType != global::Sekai.MysekaiSiteType.home_site)
			{
				PlayerAvatarPresenter player = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player;
				if (player != null)
				{
					if (player.CurrentState != PlayerActionState.ExitMoveHouse)
					{
						return false;
					}
					return true;
				}
				return false;
			}
			return true;
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void OnPlayHouseSE(string seName)
		{
			try
			{
				if (!CanPlayHouseDoorSe())
				{
					return;
				}
				global::System.Collections.Generic.HashSet<string> ignoreSeMap = _ignoreSeMap;
				if (ignoreSeMap != null)
				{
					if (!ignoreSeMap.Contains(seName))
					{
						global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot(seName);
					}
				}
				else
				{
					global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot(seName);
				}
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
		}

		private static float CalculateDistance(global::UnityEngine.Vector3 p, global::UnityEngine.Vector3 min, global::UnityEngine.Vector3 max)
		{
			if (p.z <= max.z && p.z >= min.z && p.y <= max.y && p.y >= min.y && p.x >= min.x && p.x <= max.x)
			{
				return 0f;
			}
			float num = global::System.Math.Max(min.x - p.x, global::System.Math.Max(0f, p.x - max.x));
			float num2 = global::System.Math.Max(min.y - p.y, global::System.Math.Max(0f, p.y - max.y));
			float num3 = global::System.Math.Max(min.z - p.z, global::System.Math.Max(0f, p.z - max.z));
			return (float)global::System.Math.Sqrt(num * num + num2 * num2 + num3 * num3);
		}

		public void AddIgnoreSe(string seName)
		{
			global::System.Collections.Generic.HashSet<string> ignoreSeMap = _ignoreSeMap;
			if (ignoreSeMap != null && !ignoreSeMap.Contains(seName))
			{
				_ignoreSeMap.Add(seName);
			}
		}

		public void RemoveIgnoreSe(string seName)
		{
			global::System.Collections.Generic.HashSet<string> ignoreSeMap = _ignoreSeMap;
			if (ignoreSeMap != null && ignoreSeMap.Contains(seName))
			{
				_ignoreSeMap.Remove(seName);
			}
		}

		public void ClearIgnoreSe()
		{
			_ignoreSeMap?.Clear();
		}
	}
}
