using System;
using System.Collections.Generic;
using AnimationOrTween;
using UnityEngine;

// Token: 0x020002C8 RID: 712
[ExecuteInEditMode]
[AddComponentMenu("NGUI/Interaction/Play Animation")]
public class UIPlayAnimation : MonoBehaviour
{
	// Token: 0x1700029C RID: 668
	// (get) Token: 0x0600165B RID: 5723 RVA: 0x00054A8C File Offset: 0x00052C8C
	private bool dualState
	{
		get
		{
			return this.trigger == Trigger.OnPress || this.trigger == Trigger.OnHover;
		}
	}

	// Token: 0x0600165C RID: 5724 RVA: 0x00054AA8 File Offset: 0x00052CA8
	private void Awake()
	{
		UIButton component = base.GetComponent<UIButton>();
		if (component != null)
		{
			this.dragHighlight = component.dragHighlight;
		}
		if (this.eventReceiver != null && EventDelegate.IsValid(this.onFinished))
		{
			this.eventReceiver = null;
			this.callWhenFinished = null;
		}
	}

	// Token: 0x0600165D RID: 5725 RVA: 0x00054B04 File Offset: 0x00052D04
	private void Start()
	{
		this.mStarted = true;
		if (this.target == null && this.animator == null)
		{
			this.animator = base.GetComponentInChildren<Animator>();
		}
		if (this.animator != null)
		{
			if (this.animator.enabled)
			{
				this.animator.enabled = false;
			}
			return;
		}
		if (this.target == null)
		{
			this.target = base.GetComponentInChildren<Animation>();
		}
		if (this.target != null && this.target.enabled)
		{
			this.target.enabled = false;
		}
	}

	// Token: 0x0600165E RID: 5726 RVA: 0x00054BC0 File Offset: 0x00052DC0
	private void OnEnable()
	{
		if (this.mStarted)
		{
			this.OnHover(UICamera.IsHighlighted(base.gameObject));
		}
		if (UICamera.currentTouch != null)
		{
			if (this.trigger == Trigger.OnPress || this.trigger == Trigger.OnPressTrue)
			{
				this.mActivated = (UICamera.currentTouch.pressed == base.gameObject);
			}
			if (this.trigger == Trigger.OnHover || this.trigger == Trigger.OnHoverTrue)
			{
				this.mActivated = (UICamera.currentTouch.current == base.gameObject);
			}
		}
		UIToggle component = base.GetComponent<UIToggle>();
		if (component != null)
		{
			EventDelegate.Add(component.onChange, new EventDelegate.Callback(this.OnToggle));
		}
	}

	// Token: 0x0600165F RID: 5727 RVA: 0x00054C84 File Offset: 0x00052E84
	private void OnDisable()
	{
		UIToggle component = base.GetComponent<UIToggle>();
		if (component != null)
		{
			EventDelegate.Remove(component.onChange, new EventDelegate.Callback(this.OnToggle));
		}
	}

	// Token: 0x06001660 RID: 5728 RVA: 0x00054CBC File Offset: 0x00052EBC
	private void OnHover(bool isOver)
	{
		if (!base.enabled)
		{
			return;
		}
		if (this.trigger == Trigger.OnHover || (this.trigger == Trigger.OnHoverTrue && isOver) || (this.trigger == Trigger.OnHoverFalse && !isOver))
		{
			this.Play(isOver, this.dualState);
		}
	}

	// Token: 0x06001661 RID: 5729 RVA: 0x00054D14 File Offset: 0x00052F14
	private void OnPress(bool isPressed)
	{
		if (!base.enabled)
		{
			return;
		}
		if (UICamera.currentTouchID == -2 || UICamera.currentTouchID == -3)
		{
			return;
		}
		if (this.trigger == Trigger.OnPress || (this.trigger == Trigger.OnPressTrue && isPressed) || (this.trigger == Trigger.OnPressFalse && !isPressed))
		{
			this.Play(isPressed, this.dualState);
		}
	}

	// Token: 0x06001662 RID: 5730 RVA: 0x00054D84 File Offset: 0x00052F84
	private void OnClick()
	{
		if (UICamera.currentTouchID == -2 || UICamera.currentTouchID == -3)
		{
			return;
		}
		if (base.enabled && this.trigger == Trigger.OnClick)
		{
			this.Play(true, false);
		}
	}

	// Token: 0x06001663 RID: 5731 RVA: 0x00054DC0 File Offset: 0x00052FC0
	private void OnDoubleClick()
	{
		if (UICamera.currentTouchID == -2 || UICamera.currentTouchID == -3)
		{
			return;
		}
		if (base.enabled && this.trigger == Trigger.OnDoubleClick)
		{
			this.Play(true, false);
		}
	}

	// Token: 0x06001664 RID: 5732 RVA: 0x00054DFC File Offset: 0x00052FFC
	private void OnSelect(bool isSelected)
	{
		if (!base.enabled)
		{
			return;
		}
		if (this.trigger == Trigger.OnSelect || (this.trigger == Trigger.OnSelectTrue && isSelected) || (this.trigger == Trigger.OnSelectFalse && !isSelected))
		{
			this.Play(isSelected, this.dualState);
		}
	}

	// Token: 0x06001665 RID: 5733 RVA: 0x00054E58 File Offset: 0x00053058
	private void OnToggle()
	{
		if (!base.enabled || UIToggle.current == null)
		{
			return;
		}
		if (this.trigger == Trigger.OnActivate || (this.trigger == Trigger.OnActivateTrue && UIToggle.current.value) || (this.trigger == Trigger.OnActivateFalse && !UIToggle.current.value))
		{
			this.Play(UIToggle.current.value, this.dualState);
		}
	}

	// Token: 0x06001666 RID: 5734 RVA: 0x00054EDC File Offset: 0x000530DC
	private void OnDragOver()
	{
		if (base.enabled && this.dualState)
		{
			if (UICamera.currentTouch.dragged == base.gameObject)
			{
				this.Play(true, true);
			}
			else if (this.dragHighlight && this.trigger == Trigger.OnPress)
			{
				this.Play(true, true);
			}
		}
	}

	// Token: 0x06001667 RID: 5735 RVA: 0x00054F48 File Offset: 0x00053148
	private void OnDragOut()
	{
		if (base.enabled && this.dualState && UICamera.hoveredObject != base.gameObject)
		{
			this.Play(false, true);
		}
	}

	// Token: 0x06001668 RID: 5736 RVA: 0x00054F88 File Offset: 0x00053188
	private void OnDrop(GameObject go)
	{
		if (base.enabled && this.trigger == Trigger.OnPress && UICamera.currentTouch.dragged != base.gameObject)
		{
			this.Play(false, true);
		}
	}

	// Token: 0x06001669 RID: 5737 RVA: 0x00054FD0 File Offset: 0x000531D0
	public void Play(bool forward)
	{
		this.Play(forward, true);
	}

	// Token: 0x0600166A RID: 5738 RVA: 0x00054FDC File Offset: 0x000531DC
	public void Play(bool forward, bool onlyIfDifferent)
	{
		if (this.target || this.animator)
		{
			if (onlyIfDifferent)
			{
				if (this.mActivated == forward)
				{
					return;
				}
				this.mActivated = forward;
			}
			if (this.clearSelection && UICamera.selectedObject == base.gameObject)
			{
				UICamera.selectedObject = null;
			}
			int num = (int)(-(int)this.playDirection);
			Direction direction = (Direction)((!forward) ? num : ((int)this.playDirection));
			ActiveAnimation activeAnimation = (!this.target) ? ActiveAnimation.Play(this.animator, this.clipName, direction, this.ifDisabledOnPlay, this.disableWhenFinished) : ActiveAnimation.Play(this.target, this.clipName, direction, this.ifDisabledOnPlay, this.disableWhenFinished);
			if (activeAnimation != null)
			{
				if (this.resetOnPlay)
				{
					activeAnimation.Reset();
				}
				for (int i = 0; i < this.onFinished.Count; i++)
				{
					EventDelegate.Add(activeAnimation.onFinished, new EventDelegate.Callback(this.OnFinished), true);
				}
			}
		}
	}

	// Token: 0x0600166B RID: 5739 RVA: 0x00055108 File Offset: 0x00053308
	public void PlayForward()
	{
		this.Play(true);
	}

	// Token: 0x0600166C RID: 5740 RVA: 0x00055114 File Offset: 0x00053314
	public void PlayReverse()
	{
		this.Play(false);
	}

	// Token: 0x0600166D RID: 5741 RVA: 0x00055120 File Offset: 0x00053320
	private void OnFinished()
	{
		if (UIPlayAnimation.current == null)
		{
			UIPlayAnimation.current = this;
			EventDelegate.Execute(this.onFinished);
			if (this.eventReceiver != null && !string.IsNullOrEmpty(this.callWhenFinished))
			{
				this.eventReceiver.SendMessage(this.callWhenFinished, SendMessageOptions.DontRequireReceiver);
			}
			this.eventReceiver = null;
			UIPlayAnimation.current = null;
		}
	}

	// Token: 0x0400103D RID: 4157
	public static UIPlayAnimation current;

	// Token: 0x0400103E RID: 4158
	public Animation target;

	// Token: 0x0400103F RID: 4159
	public Animator animator;

	// Token: 0x04001040 RID: 4160
	public string clipName;

	// Token: 0x04001041 RID: 4161
	public Trigger trigger;

	// Token: 0x04001042 RID: 4162
	public Direction playDirection = Direction.Forward;

	// Token: 0x04001043 RID: 4163
	public bool resetOnPlay;

	// Token: 0x04001044 RID: 4164
	public bool clearSelection;

	// Token: 0x04001045 RID: 4165
	public EnableCondition ifDisabledOnPlay;

	// Token: 0x04001046 RID: 4166
	public DisableCondition disableWhenFinished;

	// Token: 0x04001047 RID: 4167
	public List<EventDelegate> onFinished = new List<EventDelegate>();

	// Token: 0x04001048 RID: 4168
	[HideInInspector]
	[SerializeField]
	private GameObject eventReceiver;

	// Token: 0x04001049 RID: 4169
	[SerializeField]
	[HideInInspector]
	private string callWhenFinished;

	// Token: 0x0400104A RID: 4170
	private bool mStarted;

	// Token: 0x0400104B RID: 4171
	private bool mActivated;

	// Token: 0x0400104C RID: 4172
	private bool dragHighlight;
}
