using System;
using CP;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class UIPartsTutorialCursor : global::UnityEngine.MonoBehaviour
	{
		public enum CursorType
		{
			Arrow,
			Balloon,
			None
		}

		public enum BalloonType
		{
			Text,
			Image
		}

		public enum ArrowDirection
		{
			Top,
			Bottom
		}

		public enum BalloonDirection
		{
			TopLeft,
			TopCenter,
			TopRight,
			BottomLeft,
			BottomCenter,
			BottomRight
		}

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform arrowOffset;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform balloonOffset;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage balloonTri;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage balloonBody;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomText balloonText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UITextureLoader balloonLoader;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage arrowBody;

		[global::UnityEngine.SerializeField]
		private CursorType type;

		[global::UnityEngine.SerializeField]
		private BalloonType balloonType;

		[global::UnityEngine.SerializeField]
		private ArrowDirection arrowDirection;

		[global::UnityEngine.SerializeField]
		private BalloonDirection balloonDirection;

		[global::UnityEngine.SerializeField]
		private string balloonTextBody;

		[global::UnityEngine.SerializeField]
		private TutorialManager.NavigatinType balloonNavigation;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.AnimationCurve topTweenCurve;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.AnimationCurve bottomTweenCurve;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.AnimationCurve leftTweenCurve;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.ParticleSystem circleParticle;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform contentsRoot;

		private TweenPosition arrowTween;

		private TweenPosition balloonTween;

		public bool EnableParticle
		{
			get
			{
				return circleParticle.gameObject.activeSelf;
			}
			set
			{
				circleParticle.gameObject.SetActive(value);
			}
		}

		private void UpdateView()
		{
			try
			{
				global::UnityEngine.ParticleSystem.MainModule main = circleParticle.main;
				switch (type)
				{
				case CursorType.None:
					arrowOffset.gameObject.SetActive(value: false);
					balloonOffset.gameObject.SetActive(value: false);
					break;
				case CursorType.Balloon:
					balloonTween = balloonOffset.Find("point").GetComponent<TweenPosition>();
					arrowOffset.gameObject.SetActive(value: false);
					balloonOffset.gameObject.SetActive(value: true);
					switch (balloonType)
					{
					case BalloonType.Image:
					{
						balloonBody.gameObject.SetActive(value: false);
						balloonTri.gameObject.SetActive(value: false);
						balloonLoader.gameObject.SetActive(value: true);
						TutorialManager.NavigatinType navigatinType = balloonNavigation;
						if ((uint)navigatinType < 6u && ((55u >> (int)navigatinType) & 1) != 0)
						{
							balloonLoader.Load("tutorial/balloon", (balloonNavigation == TutorialManager.NavigatinType.live) ? "balloon_tutorial_home_live" : ((balloonNavigation == TutorialManager.NavigatinType.mission) ? "balloon_tutorial_home_mission" : ((balloonNavigation == TutorialManager.NavigatinType.story) ? "balloon_tutorial_home_story" : ((balloonNavigation == TutorialManager.NavigatinType.end) ? "balloon_tutorial_home_live" : ((balloonNavigation != TutorialManager.NavigatinType.liveBonus) ? "balloon_tutorial_virtualLiveTop" : "balloon_tutorial_liveBonus")))), (AssetManager.BundleElement element) =>
							{
								balloonLoader.RawImage.SetNativeSize();
							});
							balloonTween.Duration = 0.8f;
							main.duration = 1.6f;
							main.startDelay = 0f;
							TutorialManager.NavigatinType navigatinType2 = balloonNavigation;
							if ((uint)navigatinType2 <= 5u)
							{
								switch (navigatinType2)
								{
								case TutorialManager.NavigatinType.virtual_live_top:
								{
									balloonTween.Curve = topTweenCurve;
									TweenPosition tweenPosition = balloonTween;
									float x2 = 0f;
									float y2 = 24f;
									tweenPosition.To = new global::UnityEngine.Vector3
									{
										x = x2,
										y = y2
									};
									break;
								}
								case TutorialManager.NavigatinType.liveBonus:
								{
									balloonTween.Curve = topTweenCurve;
									TweenPosition tweenPosition = balloonTween;
									float x2 = 0f;
									float y2 = 24f;
									tweenPosition.To = new global::UnityEngine.Vector3
									{
										x = x2,
										y = y2
									};
									break;
								}
								case TutorialManager.NavigatinType.story:
								{
									balloonTween.Curve = topTweenCurve;
									TweenPosition tweenPosition = balloonTween;
									float x2 = 0f;
									float y2 = 24f;
									tweenPosition.To = new global::UnityEngine.Vector3
									{
										x = x2,
										y = y2
									};
									break;
								}
								case TutorialManager.NavigatinType.mission:
								{
									balloonTween.Curve = leftTweenCurve;
									TweenPosition tweenPosition = balloonTween;
									float x2 = 24f;
									float y2 = 0f;
									tweenPosition.To = new global::UnityEngine.Vector3
									{
										x = x2,
										y = y2
									};
									break;
								}
								default:
								{
									balloonTween.Curve = topTweenCurve;
									TweenPosition tweenPosition = balloonTween;
									float x2 = 0f;
									float y2 = 24f;
									tweenPosition.To = new global::UnityEngine.Vector3
									{
										x = x2,
										y = y2
									};
									break;
								}
								case TutorialManager.NavigatinType.end:
									break;
								}
							}
							balloonTween.Refresh();
						}
						else
						{
							global::CP.LogUtility.LogError("この吹き出し画像には対応していません. balloonNavigation.{0}", balloonNavigation);
						}
						break;
					}
					case BalloonType.Text:
					{
						balloonBody.gameObject.SetActive(value: true);
						balloonTri.gameObject.SetActive(value: true);
						balloonLoader.gameObject.SetActive(value: false);
						balloonText.text = balloonTextBody;
						float preferredWidth = balloonText.preferredWidth;
						global::UnityEngine.RectTransform rectTransform = balloonBody.rectTransform;
						global::UnityEngine.Vector2 sizeDelta = balloonBody.rectTransform.sizeDelta;
						rectTransform.sizeDelta = new global::UnityEngine.Vector2
						{
							x = preferredWidth + 80f,
							y = sizeDelta.y
						};
						BalloonDirection balloonDirection = this.balloonDirection;
						float x = global::UnityEngine.Vector2.zero.x;
						float y;
						if ((uint)balloonDirection > 2u)
						{
							if ((uint)(balloonDirection + -3) <= 2u)
							{
								balloonTri.rectTransform.localScale = new global::UnityEngine.Vector3
								{
									x = 1f,
									y = -1f,
									z = 1f
								};
								balloonTween.Curve = bottomTweenCurve;
								balloonTween.To = new global::UnityEngine.Vector3
								{
									y = 24f
								};
								balloonTween.Duration = 1f;
								main.duration = 2f;
								main.startDelay = 1f;
								y = -82f;
								balloonDirection = this.balloonDirection;
							}
							else
							{
								y = global::UnityEngine.Vector2.zero.y;
							}
						}
						else
						{
							balloonTri.rectTransform.localScale = new global::UnityEngine.Vector3
							{
								x = 1f,
								y = 1f,
								z = 1f
							};
							balloonTween.Curve = topTweenCurve;
							balloonTween.To = new global::UnityEngine.Vector3
							{
								y = 24f
							};
							balloonTween.Duration = 1f;
							main.duration = 2f;
							main.startDelay = 0f;
							y = 83f;
							balloonDirection = this.balloonDirection;
						}
						if ((uint)balloonDirection <= 5u)
						{
							switch (balloonDirection)
							{
							case BalloonDirection.TopRight:
							case BalloonDirection.BottomRight:
								x = (preferredWidth + 80f) * -0.5f + 96f;
								break;
							default:
								x = (preferredWidth + 80f) * 0.5f + -96f;
								break;
							case BalloonDirection.TopCenter:
							case BalloonDirection.BottomCenter:
								break;
							}
						}
						balloonTween.Refresh();
						balloonBody.rectTransform.anchoredPosition = new global::UnityEngine.Vector2
						{
							x = x,
							y = y
						};
						break;
					}
					}
					break;
				case CursorType.Arrow:
					arrowOffset.gameObject.SetActive(value: true);
					balloonOffset.gameObject.SetActive(value: false);
					arrowTween = arrowBody.GetComponent<TweenPosition>();
					switch (arrowDirection)
					{
					case ArrowDirection.Bottom:
						arrowBody.rectTransform.localScale = new global::UnityEngine.Vector3
						{
							x = 1f,
							y = -1f,
							z = 1f
						};
						arrowTween.Curve = bottomTweenCurve;
						main.duration = 2f;
						main.startDelay = 0f;
						break;
					case ArrowDirection.Top:
						arrowBody.rectTransform.localScale = new global::UnityEngine.Vector3
						{
							x = 1f,
							y = 1f,
							z = 1f
						};
						arrowTween.Curve = topTweenCurve;
						main.duration = 2f;
						main.startDelay = 1f;
						break;
					}
					arrowTween.Refresh();
					break;
				}
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
		}

		public void SetupArrow(ArrowDirection direction, global::UnityEngine.Vector2 offset)
		{
			global::UnityEngine.RectTransform rectTransform = arrowOffset;
			type = CursorType.Arrow;
			arrowDirection = direction;
			rectTransform.anchoredPosition = offset;
			UpdateView();
		}

		public void SetArrowParent(global::UnityEngine.Transform parent)
		{
			arrowOffset.transform.SetParent(parent, worldPositionStays: true);
		}

		public void SetCircleOffset(global::UnityEngine.Vector2 offset)
		{
			(circleParticle.transform as global::UnityEngine.RectTransform).anchoredPosition = offset;
		}

		public void SetupBalloon(BalloonDirection direction, string balloonText, global::UnityEngine.Vector2 offset)
		{
			balloonTextBody = balloonText;
			balloonDirection = direction;
			type = CursorType.Balloon;
			balloonType = BalloonType.Text;
			balloonOffset.anchoredPosition = offset;
			UpdateView();
		}

		public void SetupBalloon(TutorialManager.NavigatinType navigatin, global::UnityEngine.Vector2 offset)
		{
			global::UnityEngine.RectTransform rectTransform = balloonOffset;
			type = CursorType.Balloon;
			balloonType = BalloonType.Image;
			balloonNavigation = navigatin;
			rectTransform.anchoredPosition = offset;
			UpdateView();
		}

		public void SetupCusrorOnly()
		{
			type = CursorType.None;
			balloonType = BalloonType.Image;
			UpdateView();
		}

		public void ChangePosition(float x, float y)
		{
			global::UnityEngine.Vector2 anchoredPosition = contentsRoot.anchoredPosition;
			contentsRoot.anchoredPosition = new global::UnityEngine.Vector2
			{
				x = x,
				y = y
			};
		}
	}
}
