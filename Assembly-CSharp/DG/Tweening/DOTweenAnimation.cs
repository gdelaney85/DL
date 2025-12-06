using System;
using System.Collections.Generic;
using DG.Tweening.Core;
using UnityEngine;
using UnityEngine.UI;

namespace DG.Tweening
{
	// Token: 0x02000266 RID: 614
	[AddComponentMenu("DOTween/DOTween Animation")]
	public class DOTweenAnimation : ABSAnimationComponent
	{
		// Token: 0x06001346 RID: 4934 RVA: 0x00044D78 File Offset: 0x00042F78
		private void Awake()
		{
			if (!this.isActive || !this.isValid)
			{
				return;
			}
			this.CreateTween();
		}

		// Token: 0x06001347 RID: 4935 RVA: 0x00044D98 File Offset: 0x00042F98
		private void OnDestroy()
		{
			if (this.tween != null && this.tween.IsActive())
			{
				this.tween.Kill(false);
			}
			this.tween = null;
		}

		// Token: 0x06001348 RID: 4936 RVA: 0x00044DD4 File Offset: 0x00042FD4
		public void CreateTween()
		{
			if (this.target == null)
			{
				Debug.LogWarning(string.Format("{0} :: This tween's target is NULL, because the animation was created with a DOTween Pro version older than 0.9.255. To fix this, exit Play mode then simply select this object, and it will update automatically", base.gameObject.name), base.gameObject);
				return;
			}
			Type type = this.target.GetType();
			switch (this.animationType)
			{
			case DOTweenAnimationType.Move:
				if (type.IsSameOrSubclassOf(typeof(RectTransform)))
				{
					this.tween = ((RectTransform)this.target).DOAnchorPos3D(this.endValueV3, this.duration, this.optionalBool0);
				}
				else if (type.IsSameOrSubclassOf(typeof(Transform)))
				{
					this.tween = ((Transform)this.target).DOMove(this.endValueV3, this.duration, this.optionalBool0);
				}
				else if (type.IsSameOrSubclassOf(typeof(Rigidbody2D)))
				{
					this.tween = ((Rigidbody2D)this.target).DOMove(this.endValueV3, this.duration, this.optionalBool0);
				}
				else if (type.IsSameOrSubclassOf(typeof(Rigidbody)))
				{
					this.tween = ((Rigidbody)this.target).DOMove(this.endValueV3, this.duration, this.optionalBool0);
				}
				break;
			case DOTweenAnimationType.LocalMove:
				this.tween = base.transform.DOLocalMove(this.endValueV3, this.duration, this.optionalBool0);
				break;
			case DOTweenAnimationType.Rotate:
				if (type.IsSameOrSubclassOf(typeof(Transform)))
				{
					this.tween = ((Transform)this.target).DORotate(this.endValueV3, this.duration, this.optionalRotationMode);
				}
				else if (type.IsSameOrSubclassOf(typeof(Rigidbody2D)))
				{
					this.tween = ((Rigidbody2D)this.target).DORotate(this.endValueFloat, this.duration);
				}
				else if (type.IsSameOrSubclassOf(typeof(Rigidbody)))
				{
					this.tween = ((Rigidbody)this.target).DORotate(this.endValueV3, this.duration, this.optionalRotationMode);
				}
				break;
			case DOTweenAnimationType.LocalRotate:
				this.tween = base.transform.DOLocalRotate(this.endValueV3, this.duration, this.optionalRotationMode);
				break;
			case DOTweenAnimationType.Scale:
				this.tween = base.transform.DOScale((!this.optionalBool0) ? this.endValueV3 : new Vector3(this.endValueFloat, this.endValueFloat, this.endValueFloat), this.duration);
				break;
			case DOTweenAnimationType.Color:
				this.isRelative = false;
				if (type.IsSameOrSubclassOf(typeof(SpriteRenderer)))
				{
					this.tween = ((SpriteRenderer)this.target).DOColor(this.endValueColor, this.duration);
				}
				else if (type.IsSameOrSubclassOf(typeof(Renderer)))
				{
					this.tween = ((Renderer)this.target).material.DOColor(this.endValueColor, this.duration);
				}
				else if (type.IsSameOrSubclassOf(typeof(Image)))
				{
					this.tween = ((Image)this.target).DOColor(this.endValueColor, this.duration);
				}
				else if (type.IsSameOrSubclassOf(typeof(Text)))
				{
					this.tween = ((Text)this.target).DOColor(this.endValueColor, this.duration);
				}
				break;
			case DOTweenAnimationType.Fade:
				this.isRelative = false;
				if (type.IsSameOrSubclassOf(typeof(SpriteRenderer)))
				{
					this.tween = ((SpriteRenderer)this.target).DOFade(this.endValueFloat, this.duration);
				}
				else if (type.IsSameOrSubclassOf(typeof(Renderer)))
				{
					this.tween = ((Renderer)this.target).material.DOFade(this.endValueFloat, this.duration);
				}
				else if (type.IsSameOrSubclassOf(typeof(Image)))
				{
					this.tween = ((Image)this.target).DOFade(this.endValueFloat, this.duration);
				}
				else if (type.IsSameOrSubclassOf(typeof(Text)))
				{
					this.tween = ((Text)this.target).DOFade(this.endValueFloat, this.duration);
				}
				break;
			case DOTweenAnimationType.Text:
				if (type.IsSameOrSubclassOf(typeof(Text)))
				{
					this.tween = ((Text)this.target).DOText(this.endValueString, this.duration, this.optionalBool0, this.optionalScrambleMode, this.optionalString);
				}
				break;
			case DOTweenAnimationType.PunchPosition:
				if (type.IsSameOrSubclassOf(typeof(RectTransform)))
				{
					this.tween = ((RectTransform)this.target).DOPunchAnchorPos(this.endValueV3, this.duration, this.optionalInt0, this.optionalFloat0, this.optionalBool0);
				}
				else if (type.IsSameOrSubclassOf(typeof(Transform)))
				{
					this.tween = ((Transform)this.target).DOPunchPosition(this.endValueV3, this.duration, this.optionalInt0, this.optionalFloat0, this.optionalBool0);
				}
				break;
			case DOTweenAnimationType.PunchRotation:
				this.tween = base.transform.DOPunchRotation(this.endValueV3, this.duration, this.optionalInt0, this.optionalFloat0);
				break;
			case DOTweenAnimationType.PunchScale:
				this.tween = base.transform.DOPunchScale(this.endValueV3, this.duration, this.optionalInt0, this.optionalFloat0);
				break;
			case DOTweenAnimationType.ShakePosition:
				if (type.IsSameOrSubclassOf(typeof(RectTransform)))
				{
					this.tween = ((RectTransform)this.target).DOShakeAnchorPos(this.duration, this.endValueV3, this.optionalInt0, this.optionalFloat0, this.optionalBool0);
				}
				if (type.IsSameOrSubclassOf(typeof(Transform)))
				{
					this.tween = ((Transform)this.target).DOShakePosition(this.duration, this.endValueV3, this.optionalInt0, this.optionalFloat0, this.optionalBool0);
				}
				break;
			case DOTweenAnimationType.ShakeRotation:
				this.tween = base.transform.DOShakeRotation(this.duration, this.endValueV3, this.optionalInt0, this.optionalFloat0);
				break;
			case DOTweenAnimationType.ShakeScale:
				this.tween = base.transform.DOShakeScale(this.duration, this.endValueV3, this.optionalInt0, this.optionalFloat0);
				break;
			case DOTweenAnimationType.CameraAspect:
				this.tween = ((Camera)this.target).DOAspect(this.endValueFloat, this.duration);
				break;
			case DOTweenAnimationType.CameraBackgroundColor:
				this.tween = ((Camera)this.target).DOColor(this.endValueColor, this.duration);
				break;
			case DOTweenAnimationType.CameraFieldOfView:
				this.tween = ((Camera)this.target).DOFieldOfView(this.endValueFloat, this.duration);
				break;
			case DOTweenAnimationType.CameraOrthoSize:
				this.tween = ((Camera)this.target).DOOrthoSize(this.endValueFloat, this.duration);
				break;
			case DOTweenAnimationType.CameraPixelRect:
				this.tween = ((Camera)this.target).DOPixelRect(this.endValueRect, this.duration);
				break;
			case DOTweenAnimationType.CameraRect:
				this.tween = ((Camera)this.target).DORect(this.endValueRect, this.duration);
				break;
			}
			if (this.tween == null)
			{
				return;
			}
			if (this.isFrom)
			{
				((Tweener)this.tween).From(this.isRelative);
			}
			else
			{
				this.tween.SetRelative(this.isRelative);
			}
			this.tween.SetTarget(base.gameObject).SetDelay(this.delay).SetLoops(this.loops, this.loopType).SetAutoKill(this.autoKill).OnKill(delegate
			{
				this.tween = null;
			});
			if (this.easeType == Ease.INTERNAL_Custom)
			{
				this.tween.SetEase(this.easeCurve);
			}
			else
			{
				this.tween.SetEase(this.easeType);
			}
			if (!string.IsNullOrEmpty(this.id))
			{
				this.tween.SetId(this.id);
			}
			this.tween.SetUpdate(this.isIndependentUpdate);
			if (this.hasOnStart)
			{
				if (this.onStart != null)
				{
					this.tween.OnStart(new TweenCallback(this.onStart.Invoke));
				}
			}
			else
			{
				this.onStart = null;
			}
			if (this.hasOnPlay)
			{
				if (this.onPlay != null)
				{
					this.tween.OnPlay(new TweenCallback(this.onPlay.Invoke));
				}
			}
			else
			{
				this.onPlay = null;
			}
			if (this.hasOnUpdate)
			{
				if (this.onUpdate != null)
				{
					this.tween.OnUpdate(new TweenCallback(this.onUpdate.Invoke));
				}
			}
			else
			{
				this.onUpdate = null;
			}
			if (this.hasOnStepComplete)
			{
				if (this.onStepComplete != null)
				{
					this.tween.OnStepComplete(new TweenCallback(this.onStepComplete.Invoke));
				}
			}
			else
			{
				this.onStepComplete = null;
			}
			if (this.hasOnComplete)
			{
				if (this.onComplete != null)
				{
					this.tween.OnComplete(new TweenCallback(this.onComplete.Invoke));
				}
			}
			else
			{
				this.onComplete = null;
			}
			if (this.autoPlay)
			{
				this.tween.Play<Tween>();
			}
			else
			{
				this.tween.Pause<Tween>();
			}
		}

		// Token: 0x06001349 RID: 4937 RVA: 0x00045874 File Offset: 0x00043A74
		public override void DOPlay()
		{
			DOTween.Play(base.gameObject);
		}

		// Token: 0x0600134A RID: 4938 RVA: 0x00045884 File Offset: 0x00043A84
		public override void DOPlayBackwards()
		{
			DOTween.PlayBackwards(base.gameObject);
		}

		// Token: 0x0600134B RID: 4939 RVA: 0x00045894 File Offset: 0x00043A94
		public override void DOPlayForward()
		{
			DOTween.PlayForward(base.gameObject);
		}

		// Token: 0x0600134C RID: 4940 RVA: 0x000458A4 File Offset: 0x00043AA4
		public override void DOPause()
		{
			DOTween.Pause(base.gameObject);
		}

		// Token: 0x0600134D RID: 4941 RVA: 0x000458B4 File Offset: 0x00043AB4
		public override void DOTogglePause()
		{
			DOTween.TogglePause(base.gameObject);
		}

		// Token: 0x0600134E RID: 4942 RVA: 0x000458C4 File Offset: 0x00043AC4
		public override void DORewind()
		{
			this._playCount = -1;
			DOTweenAnimation[] components = base.gameObject.GetComponents<DOTweenAnimation>();
			for (int i = components.Length - 1; i > -1; i--)
			{
				Tween tween = components[i].tween;
				if (tween != null && tween.IsInitialized())
				{
					components[i].tween.Rewind(true);
				}
			}
		}

		// Token: 0x0600134F RID: 4943 RVA: 0x00045924 File Offset: 0x00043B24
		public override void DORestart(bool fromHere = false)
		{
			this._playCount = -1;
			if (this.tween == null)
			{
				if (Debugger.logPriority > 1)
				{
					Debugger.LogNullTween(this.tween);
				}
				return;
			}
			if (fromHere && this.isRelative)
			{
				this.ReEvaluateRelativeTween();
			}
			DOTween.Restart(base.gameObject, true);
		}

		// Token: 0x06001350 RID: 4944 RVA: 0x00045980 File Offset: 0x00043B80
		public override void DOComplete()
		{
			DOTween.Complete(base.gameObject);
		}

		// Token: 0x06001351 RID: 4945 RVA: 0x00045990 File Offset: 0x00043B90
		public override void DOKill()
		{
			DOTween.Kill(base.gameObject, false);
			this.tween = null;
		}

		// Token: 0x06001352 RID: 4946 RVA: 0x000459A8 File Offset: 0x00043BA8
		public void DOPlayById(string id)
		{
			DOTween.Play(base.gameObject, id);
		}

		// Token: 0x06001353 RID: 4947 RVA: 0x000459B8 File Offset: 0x00043BB8
		public void DOPlayAllById(string id)
		{
			DOTween.Play(id);
		}

		// Token: 0x06001354 RID: 4948 RVA: 0x000459C4 File Offset: 0x00043BC4
		public void DOPlayNext()
		{
			DOTweenAnimation[] components = base.GetComponents<DOTweenAnimation>();
			while (this._playCount < components.Length - 1)
			{
				this._playCount++;
				DOTweenAnimation dotweenAnimation = components[this._playCount];
				if (dotweenAnimation != null && dotweenAnimation.tween != null && !dotweenAnimation.tween.IsPlaying() && !dotweenAnimation.tween.IsComplete())
				{
					dotweenAnimation.tween.Play<Tween>();
					break;
				}
			}
		}

		// Token: 0x06001355 RID: 4949 RVA: 0x00045A4C File Offset: 0x00043C4C
		public void DORewindAndPlayNext()
		{
			this._playCount = -1;
			DOTween.Rewind(base.gameObject, true);
			this.DOPlayNext();
		}

		// Token: 0x06001356 RID: 4950 RVA: 0x00045A68 File Offset: 0x00043C68
		public void DORestartById(string id)
		{
			this._playCount = -1;
			DOTween.Restart(base.gameObject, id, true);
		}

		// Token: 0x06001357 RID: 4951 RVA: 0x00045A80 File Offset: 0x00043C80
		public void DORestartAllById(string id)
		{
			this._playCount = -1;
			DOTween.Restart(id, true);
		}

		// Token: 0x06001358 RID: 4952 RVA: 0x00045A94 File Offset: 0x00043C94
		public List<Tween> GetTweens()
		{
			return DOTween.TweensByTarget(base.gameObject, false);
		}

		// Token: 0x06001359 RID: 4953 RVA: 0x00045AA4 File Offset: 0x00043CA4
		private void ReEvaluateRelativeTween()
		{
			if (this.animationType == DOTweenAnimationType.Move)
			{
				((Tweener)this.tween).ChangeEndValue(base.transform.position + this.endValueV3, true);
			}
			else if (this.animationType == DOTweenAnimationType.LocalMove)
			{
				((Tweener)this.tween).ChangeEndValue(base.transform.localPosition + this.endValueV3, true);
			}
		}

		// Token: 0x04000DC2 RID: 3522
		public float delay;

		// Token: 0x04000DC3 RID: 3523
		public float duration = 1f;

		// Token: 0x04000DC4 RID: 3524
		public Ease easeType = Ease.OutQuad;

		// Token: 0x04000DC5 RID: 3525
		public AnimationCurve easeCurve = new AnimationCurve(new Keyframe[]
		{
			new Keyframe(0f, 0f),
			new Keyframe(1f, 1f)
		});

		// Token: 0x04000DC6 RID: 3526
		public LoopType loopType;

		// Token: 0x04000DC7 RID: 3527
		public int loops = 1;

		// Token: 0x04000DC8 RID: 3528
		public string id = string.Empty;

		// Token: 0x04000DC9 RID: 3529
		public bool isRelative;

		// Token: 0x04000DCA RID: 3530
		public bool isFrom;

		// Token: 0x04000DCB RID: 3531
		public bool isIndependentUpdate;

		// Token: 0x04000DCC RID: 3532
		public bool autoKill = true;

		// Token: 0x04000DCD RID: 3533
		public bool isActive = true;

		// Token: 0x04000DCE RID: 3534
		public bool isValid;

		// Token: 0x04000DCF RID: 3535
		public Component target;

		// Token: 0x04000DD0 RID: 3536
		public DOTweenAnimationType animationType;

		// Token: 0x04000DD1 RID: 3537
		public bool autoPlay = true;

		// Token: 0x04000DD2 RID: 3538
		public float endValueFloat;

		// Token: 0x04000DD3 RID: 3539
		public Vector3 endValueV3;

		// Token: 0x04000DD4 RID: 3540
		public Color endValueColor = new Color(1f, 1f, 1f, 1f);

		// Token: 0x04000DD5 RID: 3541
		public string endValueString = string.Empty;

		// Token: 0x04000DD6 RID: 3542
		public Rect endValueRect = new Rect(0f, 0f, 0f, 0f);

		// Token: 0x04000DD7 RID: 3543
		public bool optionalBool0;

		// Token: 0x04000DD8 RID: 3544
		public float optionalFloat0;

		// Token: 0x04000DD9 RID: 3545
		public int optionalInt0;

		// Token: 0x04000DDA RID: 3546
		public RotateMode optionalRotationMode;

		// Token: 0x04000DDB RID: 3547
		public ScrambleMode optionalScrambleMode;

		// Token: 0x04000DDC RID: 3548
		public string optionalString;

		// Token: 0x04000DDD RID: 3549
		private int _playCount = -1;
	}
}
