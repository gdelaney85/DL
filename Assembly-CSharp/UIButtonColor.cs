using System;
using UnityEngine;

// Token: 0x020002A9 RID: 681
[AddComponentMenu("NGUI/Interaction/Button Color")]
[ExecuteInEditMode]
public class UIButtonColor : UIWidgetContainer
{
	// Token: 0x17000291 RID: 657
	// (get) Token: 0x06001587 RID: 5511 RVA: 0x0004F8B4 File Offset: 0x0004DAB4
	// (set) Token: 0x06001588 RID: 5512 RVA: 0x0004F8BC File Offset: 0x0004DABC
	public UIButtonColor.State state
	{
		get
		{
			return this.mState;
		}
		set
		{
			this.SetState(value, false);
		}
	}

	// Token: 0x17000292 RID: 658
	// (get) Token: 0x06001589 RID: 5513 RVA: 0x0004F8C8 File Offset: 0x0004DAC8
	// (set) Token: 0x0600158A RID: 5514 RVA: 0x0004F8E4 File Offset: 0x0004DAE4
	public Color defaultColor
	{
		get
		{
			if (!this.mInitDone)
			{
				this.OnInit();
			}
			return this.mDefaultColor;
		}
		set
		{
			if (!this.mInitDone)
			{
				this.OnInit();
			}
			this.mDefaultColor = value;
			UIButtonColor.State state = this.mState;
			this.mState = UIButtonColor.State.Disabled;
			this.SetState(state, false);
		}
	}

	// Token: 0x17000293 RID: 659
	// (get) Token: 0x0600158B RID: 5515 RVA: 0x0004F920 File Offset: 0x0004DB20
	// (set) Token: 0x0600158C RID: 5516 RVA: 0x0004F928 File Offset: 0x0004DB28
	public virtual bool isEnabled
	{
		get
		{
			return base.enabled;
		}
		set
		{
			base.enabled = value;
		}
	}

	// Token: 0x0600158D RID: 5517 RVA: 0x0004F934 File Offset: 0x0004DB34
	public void ResetDefaultColor()
	{
		this.defaultColor = this.mStartingColor;
	}

	// Token: 0x0600158E RID: 5518 RVA: 0x0004F944 File Offset: 0x0004DB44
	public void CacheDefaultColor()
	{
		if (!this.mInitDone)
		{
			this.OnInit();
		}
	}

	// Token: 0x0600158F RID: 5519 RVA: 0x0004F958 File Offset: 0x0004DB58
	private void Start()
	{
		if (!this.mInitDone)
		{
			this.OnInit();
		}
		if (!this.isEnabled)
		{
			this.SetState(UIButtonColor.State.Disabled, true);
		}
	}

	// Token: 0x06001590 RID: 5520 RVA: 0x0004F98C File Offset: 0x0004DB8C
	protected virtual void OnInit()
	{
		this.mInitDone = true;
		if (this.tweenTarget == null)
		{
			this.tweenTarget = base.gameObject;
		}
		if (this.tweenTarget != null)
		{
			this.mWidget = this.tweenTarget.GetComponent<UIWidget>();
		}
		if (this.mWidget != null)
		{
			this.mDefaultColor = this.mWidget.color;
			this.mStartingColor = this.mDefaultColor;
		}
		else if (this.tweenTarget != null)
		{
			Renderer component = this.tweenTarget.GetComponent<Renderer>();
			if (component != null)
			{
				this.mDefaultColor = ((!Application.isPlaying) ? component.sharedMaterial.color : component.material.color);
				this.mStartingColor = this.mDefaultColor;
			}
			else
			{
				Light component2 = this.tweenTarget.GetComponent<Light>();
				if (component2 != null)
				{
					this.mDefaultColor = component2.color;
					this.mStartingColor = this.mDefaultColor;
				}
				else
				{
					this.tweenTarget = null;
					this.mInitDone = false;
				}
			}
		}
	}

	// Token: 0x06001591 RID: 5521 RVA: 0x0004FABC File Offset: 0x0004DCBC
	protected virtual void OnEnable()
	{
		if (this.mInitDone)
		{
			this.OnHover(UICamera.IsHighlighted(base.gameObject));
		}
		if (UICamera.currentTouch != null)
		{
			if (UICamera.currentTouch.pressed == base.gameObject)
			{
				this.OnPress(true);
			}
			else if (UICamera.currentTouch.current == base.gameObject)
			{
				this.OnHover(true);
			}
		}
	}

	// Token: 0x06001592 RID: 5522 RVA: 0x0004FB38 File Offset: 0x0004DD38
	protected virtual void OnDisable()
	{
		if (this.mInitDone && this.tweenTarget != null)
		{
			this.SetState(UIButtonColor.State.Normal, true);
			TweenColor component = this.tweenTarget.GetComponent<TweenColor>();
			if (component != null)
			{
				component.value = this.mDefaultColor;
				component.enabled = false;
			}
		}
	}

	// Token: 0x06001593 RID: 5523 RVA: 0x0004FB94 File Offset: 0x0004DD94
	protected virtual void OnHover(bool isOver)
	{
		if (this.isEnabled)
		{
			if (!this.mInitDone)
			{
				this.OnInit();
			}
			if (this.tweenTarget != null)
			{
				this.SetState((!isOver) ? UIButtonColor.State.Normal : UIButtonColor.State.Hover, false);
			}
		}
	}

	// Token: 0x06001594 RID: 5524 RVA: 0x0004FBE4 File Offset: 0x0004DDE4
	protected virtual void OnPress(bool isPressed)
	{
		if (this.isEnabled && UICamera.currentTouch != null)
		{
			if (!this.mInitDone)
			{
				this.OnInit();
			}
			if (this.tweenTarget != null)
			{
				if (isPressed)
				{
					this.SetState(UIButtonColor.State.Pressed, false);
				}
				else if (UICamera.currentTouch.current == base.gameObject)
				{
					if (UICamera.currentScheme == UICamera.ControlScheme.Controller)
					{
						this.SetState(UIButtonColor.State.Hover, false);
					}
					else if (UICamera.currentScheme == UICamera.ControlScheme.Mouse && UICamera.hoveredObject == base.gameObject)
					{
						this.SetState(UIButtonColor.State.Hover, false);
					}
					else
					{
						this.SetState(UIButtonColor.State.Normal, false);
					}
				}
				else
				{
					this.SetState(UIButtonColor.State.Normal, false);
				}
			}
		}
	}

	// Token: 0x06001595 RID: 5525 RVA: 0x0004FCB0 File Offset: 0x0004DEB0
	protected virtual void OnDragOver()
	{
		if (this.isEnabled)
		{
			if (!this.mInitDone)
			{
				this.OnInit();
			}
			if (this.tweenTarget != null)
			{
				this.SetState(UIButtonColor.State.Pressed, false);
			}
		}
	}

	// Token: 0x06001596 RID: 5526 RVA: 0x0004FCF4 File Offset: 0x0004DEF4
	protected virtual void OnDragOut()
	{
		if (this.isEnabled)
		{
			if (!this.mInitDone)
			{
				this.OnInit();
			}
			if (this.tweenTarget != null)
			{
				this.SetState(UIButtonColor.State.Normal, false);
			}
		}
	}

	// Token: 0x06001597 RID: 5527 RVA: 0x0004FD38 File Offset: 0x0004DF38
	public virtual void SetState(UIButtonColor.State state, bool instant)
	{
		if (!this.mInitDone)
		{
			this.mInitDone = true;
			this.OnInit();
		}
		if (this.mState != state)
		{
			this.mState = state;
			this.UpdateColor(instant);
		}
	}

	// Token: 0x06001598 RID: 5528 RVA: 0x0004FD78 File Offset: 0x0004DF78
	public void UpdateColor(bool instant)
	{
		if (this.tweenTarget != null)
		{
			TweenColor tweenColor;
			switch (this.mState)
			{
			case UIButtonColor.State.Hover:
				tweenColor = TweenColor.Begin(this.tweenTarget, this.duration, this.hover);
				break;
			case UIButtonColor.State.Pressed:
				tweenColor = TweenColor.Begin(this.tweenTarget, this.duration, this.pressed);
				break;
			case UIButtonColor.State.Disabled:
				tweenColor = TweenColor.Begin(this.tweenTarget, this.duration, this.disabledColor);
				break;
			default:
				tweenColor = TweenColor.Begin(this.tweenTarget, this.duration, this.mDefaultColor);
				break;
			}
			if (this.ApplyAllChildren)
			{
				foreach (object obj in this.tweenTarget.transform)
				{
					Transform transform = (Transform)obj;
					switch (this.mState)
					{
					case UIButtonColor.State.Hover:
						tweenColor = TweenColor.Begin(transform.gameObject, this.duration, this.hover);
						break;
					case UIButtonColor.State.Pressed:
						tweenColor = TweenColor.Begin(transform.gameObject, this.duration, this.pressed);
						break;
					case UIButtonColor.State.Disabled:
						tweenColor = TweenColor.Begin(transform.gameObject, this.duration, this.disabledColor);
						break;
					default:
						tweenColor = TweenColor.Begin(transform.gameObject, this.duration, this.mDefaultColor);
						break;
					}
				}
			}
			if (instant && tweenColor != null)
			{
				tweenColor.value = tweenColor.to;
				tweenColor.enabled = false;
			}
		}
	}

	// Token: 0x04000F59 RID: 3929
	public GameObject tweenTarget;

	// Token: 0x04000F5A RID: 3930
	public Color hover = new Color(0.88235295f, 0.78431374f, 0.5882353f, 1f);

	// Token: 0x04000F5B RID: 3931
	public Color pressed = new Color(0.7176471f, 0.6392157f, 0.48235294f, 1f);

	// Token: 0x04000F5C RID: 3932
	public Color disabledColor = Color.grey;

	// Token: 0x04000F5D RID: 3933
	public float duration = 0.2f;

	// Token: 0x04000F5E RID: 3934
	[NonSerialized]
	protected Color mStartingColor;

	// Token: 0x04000F5F RID: 3935
	[NonSerialized]
	protected Color mDefaultColor;

	// Token: 0x04000F60 RID: 3936
	[NonSerialized]
	protected bool mInitDone;

	// Token: 0x04000F61 RID: 3937
	[NonSerialized]
	protected UIWidget mWidget;

	// Token: 0x04000F62 RID: 3938
	[NonSerialized]
	protected UIButtonColor.State mState;

	// Token: 0x04000F63 RID: 3939
	public bool ApplyAllChildren;

	// Token: 0x020002AA RID: 682
	public enum State
	{
		// Token: 0x04000F65 RID: 3941
		Normal,
		// Token: 0x04000F66 RID: 3942
		Hover,
		// Token: 0x04000F67 RID: 3943
		Pressed,
		// Token: 0x04000F68 RID: 3944
		Disabled
	}
}
