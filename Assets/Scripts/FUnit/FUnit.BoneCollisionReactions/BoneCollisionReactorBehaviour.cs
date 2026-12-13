using System;
using System.Collections.Generic;
using UnityEngine;

namespace FUnit.BoneCollisionReactions
{
	public class BoneCollisionReactorBehaviour : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.TooltipAttribute("LateUpdateにて自動更新")]
		public bool updateAutomatically = true;

		[global::UnityEngine.SerializeField]
		private BoneCollisionReactor[] reactors = global::System.Array.Empty<BoneCollisionReactor>();

		private bool isFirstApply;

		public bool IsForcingHidden
		{
			get
			{
				BoneCollisionReactor[] array = reactors;
				if (array != null)
				{
					if (array.Length < 1)
					{
						return false;
					}
					return array[0].IsForcingHidden;
				}
				return false;
			}
			set
			{
				BoneCollisionReactor[] array = reactors;
				if (array == null)
				{
					return;
				}
				int num = array.Length;
				if (num < 1)
				{
					return;
				}
				long num2 = 0L;
				int num3 = 0;
				while (true)
				{
					array[(nint)num2].IsForcingHidden = value;
					if (num3 + 1 >= num)
					{
						break;
					}
					num2++;
					num3++;
				}
			}
		}

		public bool IsForcingUnhidden
		{
			get
			{
				BoneCollisionReactor[] array = reactors;
				if (array != null)
				{
					if (array.Length < 1)
					{
						return false;
					}
					return array[0].IsForcingUnhidden;
				}
				return false;
			}
			set
			{
				BoneCollisionReactor[] array = reactors;
				if (array == null)
				{
					return;
				}
				int num = array.Length;
				if (num < 1)
				{
					return;
				}
				long num2 = 0L;
				int num3 = 0;
				while (true)
				{
					array[(nint)num2].IsForcingUnhidden = value;
					if (num3 + 1 >= num)
					{
						break;
					}
					num2++;
					num3++;
				}
			}
		}

		public void SkipInterpolation()
		{
			BoneCollisionReactor[] array = reactors;
			if (array == null)
			{
				return;
			}
			int num = array.Length;
			if (num < 1)
			{
				return;
			}
			long num2 = 0L;
			int num3 = 0;
			while (true)
			{
				array[(nint)num2].SkipInterpolation();
				if (num3 + 1 >= num)
				{
					break;
				}
				num2++;
				num3++;
			}
		}

		public void SkipUnhideDelay()
		{
			BoneCollisionReactor[] array = reactors;
			if (array == null)
			{
				return;
			}
			int num = array.Length;
			if (num < 1)
			{
				return;
			}
			long num2 = 0L;
			int num3 = 0;
			while (true)
			{
				array[(nint)num2].SkipUnhideDelay();
				if (num3 + 1 >= num)
				{
					break;
				}
				num2++;
				num3++;
			}
		}

		public void Initialize(global::System.Collections.Generic.IList<global::UnityEngine.GameObject> characterRoots)
		{
			BoneCollisionReactor[] array = reactors;
			if (array == null)
			{
				reactors = global::System.Array.Empty<BoneCollisionReactor>();
				array = reactors;
			}
			if (array.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				array[(nint)num].Initialize(gameObject, characterRoots);
				if (num2 + 1 >= array.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		public void Apply(float deltaTime)
		{
			if (isFirstApply)
			{
				isFirstApply = false;
				Initialize(FindCharacterRootsInScene());
			}
			BoneCollisionReactor[] array = reactors;
			if (array.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				array[(nint)num].Apply(deltaTime);
				if (num2 + 1 >= array.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
			static global::System.Collections.Generic.IList<global::UnityEngine.GameObject> FindCharacterRootsInScene()
			{
				global::FUnit.CharaAnimator[] array2 = UnityEngine.Object.FindObjectsOfType<global::FUnit.CharaAnimator>();
				int num3 = array2.Length;
				global::UnityEngine.GameObject[] array3 = new global::UnityEngine.GameObject[num3];
				if (num3 >= 1)
				{
					long num4 = 0L;
					int num5 = 0;
					while (true)
					{
						array3[(nint)num4] = array2[(nint)num4].gameObject;
						if (num3 == num5 + 1)
						{
							break;
						}
						num4 = (uint)(num5 + 1);
						num5++;
					}
					return array3;
				}
				return array3;
			}
		}

		private void Start()
		{
			BoneCollisionReactor[] array = reactors;
			isFirstApply = true;
			if (array == null)
			{
				reactors = global::System.Array.Empty<BoneCollisionReactor>();
			}
		}

		private void LateUpdate()
		{
			if (updateAutomatically)
			{
				Apply(global::UnityEngine.Time.deltaTime);
			}
		}
	}
}
