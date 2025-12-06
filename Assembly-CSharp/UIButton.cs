using System;
using System.Collections;
using System.Collections.Generic;
using SocialPoint.Utils;
using UnityEngine;

// Token: 0x020002A7 RID: 679
[AddComponentMenu("NGUI/Interaction/Button")]
public class UIButton : UIButtonColor
{
	// Token: 0x1700028E RID: 654
	// (get) Token: 0x0600156F RID: 5487 RVA: 0x0004F03C File Offset: 0x0004D23C
	// (set) Token: 0x06001570 RID: 5488 RVA: 0x0004F098 File Offset: 0x0004D298
	public override bool isEnabled
	{
		get
		{
			if (!base.enabled)
			{
				return false;
			}
			Collider component = base.gameObject.GetComponent<Collider>();
			if (component && component.enabled)
			{
				return true;
			}
			Collider2D component2 = base.GetComponent<Collider2D>();
			return component2 && component2.enabled;
		}
		set
		{
			if (this.isEnabled != value)
			{
				Collider component = base.gameObject.GetComponent<Collider>();
				if (component != null)
				{
					component.enabled = value;
					UIButton[] components = base.GetComponents<UIButton>();
					foreach (UIButton uibutton in components)
					{
						uibutton.SetState((!value) ? UIButtonColor.State.Disabled : UIButtonColor.State.Normal, false);
					}
				}
				else
				{
					Collider2D component2 = base.GetComponent<Collider2D>();
					if (component2 != null)
					{
						component2.enabled = value;
						UIButton[] components2 = base.GetComponents<UIButton>();
						foreach (UIButton uibutton2 in components2)
						{
							uibutton2.SetState((!value) ? UIButtonColor.State.Disabled : UIButtonColor.State.Normal, false);
						}
					}
					else
					{
						base.enabled = value;
					}
				}
			}
		}
	}

	// Token: 0x06001571 RID: 5489 RVA: 0x0004F17C File Offset: 0x0004D37C
	protected override void OnDisable()
	{
		UIButton.current = null;
		base.OnDisable();
	}

	// Token: 0x1700028F RID: 655
	// (get) Token: 0x06001572 RID: 5490 RVA: 0x0004F18C File Offset: 0x0004D38C
	// (set) Token: 0x06001573 RID: 5491 RVA: 0x0004F1A8 File Offset: 0x0004D3A8
	public string normalSprite
	{
		get
		{
			if (!this.mInitDone)
			{
				this.OnInit();
			}
			return this.mNormalSprite;
		}
		set
		{
			if (!this.mInitDone)
			{
				this.OnInit();
			}
			if (this.mSprite != null && !string.IsNullOrEmpty(this.mNormalSprite) && this.mNormalSprite == this.mSprite.spriteName)
			{
				this.mNormalSprite = value;
				this.SetSprite(value);
				NGUITools.SetDirty(this.mSprite);
			}
			else
			{
				this.mNormalSprite = value;
				if (this.mState == UIButtonColor.State.Normal)
				{
					this.SetSprite(value);
				}
			}
		}
	}

	// Token: 0x17000290 RID: 656
	// (get) Token: 0x06001574 RID: 5492 RVA: 0x0004F23C File Offset: 0x0004D43C
	// (set) Token: 0x06001575 RID: 5493 RVA: 0x0004F258 File Offset: 0x0004D458
	public Sprite normalSprite2D
	{
		get
		{
			if (!this.mInitDone)
			{
				this.OnInit();
			}
			return this.mNormalSprite2D;
		}
		set
		{
			if (!this.mInitDone)
			{
				this.OnInit();
			}
			if (this.mSprite2D != null && this.mNormalSprite2D == this.mSprite2D.sprite2D)
			{
				this.mNormalSprite2D = value;
				this.SetSprite(value);
				NGUITools.SetDirty(this.mSprite);
			}
			else
			{
				this.mNormalSprite2D = value;
				if (this.mState == UIButtonColor.State.Normal)
				{
					this.SetSprite(value);
				}
			}
		}
	}

	// Token: 0x06001576 RID: 5494 RVA: 0x0004F2DC File Offset: 0x0004D4DC
	protected override void OnInit()
	{
		base.OnInit();
		this.mSprite = (this.mWidget as UISprite);
		this.mSprite2D = (this.mWidget as UI2DSprite);
		if (this.mSprite != null)
		{
			this.mNormalSprite = this.mSprite.spriteName;
		}
		if (this.mSprite2D != null)
		{
			this.mNormalSprite2D = this.mSprite2D.sprite2D;
		}
	}

	// Token: 0x06001577 RID: 5495 RVA: 0x0004F358 File Offset: 0x0004D558
	protected override void OnEnable()
	{
		if (this.isEnabled)
		{
			if (this.mInitDone)
			{
				this.OnHover(UICamera.hoveredObject == base.gameObject);
			}
		}
		else
		{
			this.SetState(UIButtonColor.State.Disabled, true);
		}
	}

	// Token: 0x06001578 RID: 5496 RVA: 0x0004F3A0 File Offset: 0x0004D5A0
	protected override void OnDragOver()
	{
		if (this.isEnabled && (this.dragHighlight || UICamera.currentTouch.pressed == base.gameObject))
		{
			base.OnDragOver();
		}
	}

	// Token: 0x06001579 RID: 5497 RVA: 0x0004F3E4 File Offset: 0x0004D5E4
	protected override void OnDragOut()
	{
		if (this.isEnabled && (this.dragHighlight || UICamera.currentTouch.pressed == base.gameObject))
		{
			base.OnDragOut();
		}
	}

	// Token: 0x0600157A RID: 5498 RVA: 0x0004F428 File Offset: 0x0004D628
	protected virtual void OnClick()
	{
		if (UIButton.current == null && this.isEnabled)
		{
			UIButton.current = this;
			if (this.OnClickLockBackbutton)
			{
				NGUIButtonController.LockAndroidBackButton(true);
			}
			EventDelegate.Execute(this.onClick);
			if (this.onWaitClick.Count > 0)
			{
				base.StartCoroutine(this.WaitAndExecuteClick());
			}
			else
			{
				UIButton.current = null;
			}
		}
	}

	// Token: 0x0600157B RID: 5499 RVA: 0x0004F49C File Offset: 0x0004D69C
	private IEnumerator WaitAndExecuteClick()
	{
		yield return base.StartCoroutine(CoroutineUtils.WaitForRealSeconds(this.waitTime));
		EventDelegate.Execute(this.onWaitClick);
		UIButton.current = null;
		yield break;
	}

	// Token: 0x0600157C RID: 5500 RVA: 0x0004F4B8 File Offset: 0x0004D6B8
	protected override void OnPress(bool pressed)
	{
		base.OnPress(pressed);
		if (this.onPress.Count == 0)
		{
			return;
		}
		if (UIButton.current == null && this.isEnabled && !this.isPressed && pressed)
		{
			this.isPressed = true;
			UIButton.current = this;
			if (this.OnPressLockBackbutton)
			{
				NGUIButtonController.LockAndroidBackButton(true);
			}
			EventDelegate.Execute(this.onPress);
			base.StartCoroutine(this.WaitAndExecute());
		}
		else if (this.isPressed && !pressed)
		{
			this.isPressed = false;
		}
	}

	// Token: 0x0600157D RID: 5501 RVA: 0x0004F55C File Offset: 0x0004D75C
	private IEnumerator WaitAndExecute()
	{
		yield return base.StartCoroutine(CoroutineUtils.WaitForRealSeconds(this.waitTime));
		EventDelegate.Execute(this.onWaitPress);
		UIButton.current = null;
		yield break;
	}

	// Token: 0x0600157E RID: 5502 RVA: 0x0004F578 File Offset: 0x0004D778
	public void OnClickGamePad()
	{
		this.OnClick();
	}

	// Token: 0x0600157F RID: 5503 RVA: 0x0004F580 File Offset: 0x0004D780
	public void OnPressGamePad()
	{
		this.OnPressGamePad(true);
	}

	// Token: 0x06001580 RID: 5504 RVA: 0x0004F58C File Offset: 0x0004D78C
	private void OnPressGamePad(bool pressed)
	{
		base.OnPress(pressed);
		if (this.onPress.Count == 0)
		{
			return;
		}
		if (UIButton.current == null && pressed)
		{
			this.isPressed = true;
			UIButton.current = this;
			EventDelegate.Execute(this.onPress);
			base.StartCoroutine(this.WaitAndExecute());
		}
		else if (this.isPressed && !pressed)
		{
			this.isPressed = false;
		}
	}

	// Token: 0x06001581 RID: 5505 RVA: 0x0004F60C File Offset: 0x0004D80C
	public override void SetState(UIButtonColor.State state, bool immediate)
	{
		base.SetState(state, immediate);
		if (this.mSprite != null)
		{
			switch (state)
			{
			case UIButtonColor.State.Normal:
				this.SetSprite(this.mNormalSprite);
				break;
			case UIButtonColor.State.Hover:
				this.SetSprite((!string.IsNullOrEmpty(this.hoverSprite)) ? this.hoverSprite : this.mNormalSprite);
				break;
			case UIButtonColor.State.Pressed:
				this.SetSprite(this.pressedSprite);
				break;
			case UIButtonColor.State.Disabled:
				this.SetSprite(this.disabledSprite);
				break;
			}
		}
		else if (this.mSprite2D != null)
		{
			switch (state)
			{
			case UIButtonColor.State.Normal:
				this.SetSprite(this.mNormalSprite2D);
				break;
			case UIButtonColor.State.Hover:
				this.SetSprite((!(this.hoverSprite2D == null)) ? this.hoverSprite2D : this.mNormalSprite2D);
				break;
			case UIButtonColor.State.Pressed:
				this.SetSprite(this.pressedSprite2D);
				break;
			case UIButtonColor.State.Disabled:
				this.SetSprite(this.disabledSprite2D);
				break;
			}
		}
	}

	// Token: 0x06001582 RID: 5506 RVA: 0x0004F744 File Offset: 0x0004D944
	protected void SetSprite(string sp)
	{
		if (this.mSprite != null && !string.IsNullOrEmpty(sp) && this.mSprite.spriteName != sp)
		{
			this.mSprite.spriteName = sp;
			if (this.pixelSnap)
			{
				this.mSprite.MakePixelPerfect();
			}
		}
	}

	// Token: 0x06001583 RID: 5507 RVA: 0x0004F7A8 File Offset: 0x0004D9A8
	protected void SetSprite(Sprite sp)
	{
		if (sp != null && this.mSprite2D != null && this.mSprite2D.sprite2D != sp)
		{
			this.mSprite2D.sprite2D = sp;
			if (this.pixelSnap)
			{
				this.mSprite2D.MakePixelPerfect();
			}
		}
	}

	// Token: 0x04000F42 RID: 3906
	public static UIButton current;

	// Token: 0x04000F43 RID: 3907
	public bool dragHighlight;

	// Token: 0x04000F44 RID: 3908
	public string hoverSprite;

	// Token: 0x04000F45 RID: 3909
	public string pressedSprite;

	// Token: 0x04000F46 RID: 3910
	public string disabledSprite;

	// Token: 0x04000F47 RID: 3911
	public Sprite hoverSprite2D;

	// Token: 0x04000F48 RID: 3912
	public Sprite pressedSprite2D;

	// Token: 0x04000F49 RID: 3913
	public Sprite disabledSprite2D;

	// Token: 0x04000F4A RID: 3914
	public bool pixelSnap;

	// Token: 0x04000F4B RID: 3915
	public List<EventDelegate> onClick = new List<EventDelegate>();

	// Token: 0x04000F4C RID: 3916
	public List<EventDelegate> onWaitClick = new List<EventDelegate>();

	// Token: 0x04000F4D RID: 3917
	protected float waitTime = 0.2f;

	// Token: 0x04000F4E RID: 3918
	public List<EventDelegate> onPress = new List<EventDelegate>();

	// Token: 0x04000F4F RID: 3919
	public List<EventDelegate> onWaitPress = new List<EventDelegate>();

	// Token: 0x04000F50 RID: 3920
	public bool OnClickLockBackbutton;

	// Token: 0x04000F51 RID: 3921
	public bool OnPressLockBackbutton = true;

	// Token: 0x04000F52 RID: 3922
	[NonSerialized]
	private UISprite mSprite;

	// Token: 0x04000F53 RID: 3923
	[NonSerialized]
	private UI2DSprite mSprite2D;

	// Token: 0x04000F54 RID: 3924
	[NonSerialized]
	private string mNormalSprite;

	// Token: 0x04000F55 RID: 3925
	[NonSerialized]
	private Sprite mNormalSprite2D;

	// Token: 0x04000F56 RID: 3926
	private bool isPressed;
}
