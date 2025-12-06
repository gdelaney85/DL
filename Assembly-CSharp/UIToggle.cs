using System;
using System.Collections.Generic;
using AnimationOrTween;
using UnityEngine;

// Token: 0x020002DF RID: 735
[AddComponentMenu("NGUI/Interaction/Toggle")]
[ExecuteInEditMode]
public class UIToggle : UIWidgetContainer
{
	// Token: 0x170002C1 RID: 705
	// (get) Token: 0x06001722 RID: 5922 RVA: 0x0005AFA8 File Offset: 0x000591A8
	// (set) Token: 0x06001723 RID: 5923 RVA: 0x0005AFC8 File Offset: 0x000591C8
	public bool value
	{
		get
		{
			return (!this.mStarted) ? this.startsActive : this.mIsActive;
		}
		set
		{
			if (!this.mStarted)
			{
				this.startsActive = value;
			}
			else if (this.group == 0 || value || this.optionCanBeNone || !this.mStarted)
			{
				this.Set(value);
			}
		}
	}

	// Token: 0x170002C2 RID: 706
	// (get) Token: 0x06001724 RID: 5924 RVA: 0x0005B01C File Offset: 0x0005921C
	public bool isColliderEnabled
	{
		get
		{
			Collider component = base.GetComponent<Collider>();
			if (component != null)
			{
				return component.enabled;
			}
			Collider2D component2 = base.GetComponent<Collider2D>();
			return component2 != null && component2.enabled;
		}
	}

	// Token: 0x170002C3 RID: 707
	// (get) Token: 0x06001725 RID: 5925 RVA: 0x0005B060 File Offset: 0x00059260
	// (set) Token: 0x06001726 RID: 5926 RVA: 0x0005B068 File Offset: 0x00059268
	[Obsolete("Use 'value' instead")]
	public bool isChecked
	{
		get
		{
			return this.value;
		}
		set
		{
			this.value = value;
		}
	}

	// Token: 0x06001727 RID: 5927 RVA: 0x0005B074 File Offset: 0x00059274
	public static UIToggle GetActiveToggle(int group)
	{
		for (int i = 0; i < UIToggle.list.size; i++)
		{
			UIToggle uitoggle = UIToggle.list[i];
			if (uitoggle != null && uitoggle.group == group && uitoggle.mIsActive)
			{
				return uitoggle;
			}
		}
		return null;
	}

	// Token: 0x06001728 RID: 5928 RVA: 0x0005B0D0 File Offset: 0x000592D0
	private void OnEnable()
	{
		UIToggle.list.Add(this);
	}

	// Token: 0x06001729 RID: 5929 RVA: 0x0005B0E0 File Offset: 0x000592E0
	private void OnDisable()
	{
		UIToggle.list.Remove(this);
	}

	// Token: 0x0600172A RID: 5930 RVA: 0x0005B0F0 File Offset: 0x000592F0
	private void Start()
	{
		if (this.startsChecked)
		{
			this.startsChecked = false;
			this.startsActive = true;
		}
		if (!Application.isPlaying)
		{
			if (this.checkSprite != null && this.activeSprite == null)
			{
				this.activeSprite = this.checkSprite;
				this.checkSprite = null;
			}
			if (this.checkAnimation != null && this.activeAnimation == null)
			{
				this.activeAnimation = this.checkAnimation;
				this.checkAnimation = null;
			}
			if (Application.isPlaying && this.activeSprite != null)
			{
				this.activeSprite.alpha = ((!this.startsActive) ? 0f : 1f);
			}
			if (EventDelegate.IsValid(this.onChange))
			{
				this.eventReceiver = null;
				this.functionName = null;
			}
		}
		else
		{
			this.mIsActive = !this.startsActive;
			this.mStarted = true;
			bool flag = this.instantTween;
			this.instantTween = true;
			this.Set(this.startsActive);
			this.instantTween = flag;
		}
	}

	// Token: 0x0600172B RID: 5931 RVA: 0x0005B224 File Offset: 0x00059424
	private void OnClick()
	{
		if (base.enabled && this.isColliderEnabled && UICamera.currentTouchID != -2)
		{
			this.value = !this.value;
		}
	}

	// Token: 0x0600172C RID: 5932 RVA: 0x0005B264 File Offset: 0x00059464
	public void Set(bool state)
	{
		if (this.validator != null && !this.validator(state))
		{
			return;
		}
		if (!this.mStarted)
		{
			this.mIsActive = state;
			this.startsActive = state;
			if (this.activeSprite != null)
			{
				this.activeSprite.alpha = ((!state) ? 0f : 1f);
			}
		}
		else if (this.mIsActive != state)
		{
			if (this.group != 0 && state)
			{
				int i = 0;
				int size = UIToggle.list.size;
				while (i < size)
				{
					UIToggle uitoggle = UIToggle.list[i];
					if (uitoggle != this && uitoggle.group == this.group)
					{
						uitoggle.Set(false);
					}
					if (UIToggle.list.size != size)
					{
						size = UIToggle.list.size;
						i = 0;
					}
					else
					{
						i++;
					}
				}
			}
			this.mIsActive = state;
			if (this.activeSprite != null)
			{
				if (this.instantTween || !NGUITools.GetActive(this))
				{
					this.activeSprite.alpha = ((!this.mIsActive) ? 0f : 1f);
				}
				else
				{
					TweenAlpha.Begin(this.activeSprite.gameObject, 0.15f, (!this.mIsActive) ? 0f : 1f);
				}
			}
			if (UIToggle.current == null)
			{
				UIToggle uitoggle2 = UIToggle.current;
				UIToggle.current = this;
				if (EventDelegate.IsValid(this.onChange))
				{
					EventDelegate.Execute(this.onChange);
				}
				else if (this.eventReceiver != null && !string.IsNullOrEmpty(this.functionName))
				{
					this.eventReceiver.SendMessage(this.functionName, this.mIsActive, SendMessageOptions.DontRequireReceiver);
				}
				UIToggle.current = uitoggle2;
			}
			if (this.animator != null)
			{
				ActiveAnimation activeAnimation = ActiveAnimation.Play(this.animator, null, (!state) ? Direction.Reverse : Direction.Forward, EnableCondition.IgnoreDisabledState, DisableCondition.DoNotDisable);
				if (activeAnimation != null && (this.instantTween || !NGUITools.GetActive(this)))
				{
					activeAnimation.Finish();
				}
			}
			else if (this.activeAnimation != null)
			{
				ActiveAnimation activeAnimation2 = ActiveAnimation.Play(this.activeAnimation, null, (!state) ? Direction.Reverse : Direction.Forward, EnableCondition.IgnoreDisabledState, DisableCondition.DoNotDisable);
				if (activeAnimation2 != null && (this.instantTween || !NGUITools.GetActive(this)))
				{
					activeAnimation2.Finish();
				}
			}
			else if (this.tween != null)
			{
				bool active = NGUITools.GetActive(this);
				if (this.tween.tweenGroup != 0)
				{
					UITweener[] componentsInChildren = this.tween.GetComponentsInChildren<UITweener>();
					int j = 0;
					int num = componentsInChildren.Length;
					while (j < num)
					{
						UITweener uitweener = componentsInChildren[j];
						if (uitweener.tweenGroup == this.tween.tweenGroup)
						{
							uitweener.Play(state);
							if (this.instantTween || !active)
							{
								uitweener.tweenFactor = ((!state) ? 0f : 1f);
							}
						}
						j++;
					}
				}
				else
				{
					this.tween.Play(state);
					if (this.instantTween || !active)
					{
						this.tween.tweenFactor = ((!state) ? 0f : 1f);
					}
				}
			}
		}
	}

	// Token: 0x04001111 RID: 4369
	public static BetterList<UIToggle> list = new BetterList<UIToggle>();

	// Token: 0x04001112 RID: 4370
	public static UIToggle current;

	// Token: 0x04001113 RID: 4371
	public int group;

	// Token: 0x04001114 RID: 4372
	public UIWidget activeSprite;

	// Token: 0x04001115 RID: 4373
	public Animation activeAnimation;

	// Token: 0x04001116 RID: 4374
	public Animator animator;

	// Token: 0x04001117 RID: 4375
	public UITweener tween;

	// Token: 0x04001118 RID: 4376
	public bool startsActive;

	// Token: 0x04001119 RID: 4377
	public bool instantTween;

	// Token: 0x0400111A RID: 4378
	public bool optionCanBeNone;

	// Token: 0x0400111B RID: 4379
	public List<EventDelegate> onChange = new List<EventDelegate>();

	// Token: 0x0400111C RID: 4380
	public UIToggle.Validate validator;

	// Token: 0x0400111D RID: 4381
	[SerializeField]
	[HideInInspector]
	private UISprite checkSprite;

	// Token: 0x0400111E RID: 4382
	[HideInInspector]
	[SerializeField]
	private Animation checkAnimation;

	// Token: 0x0400111F RID: 4383
	[SerializeField]
	[HideInInspector]
	private GameObject eventReceiver;

	// Token: 0x04001120 RID: 4384
	[HideInInspector]
	[SerializeField]
	private string functionName = "OnActivate";

	// Token: 0x04001121 RID: 4385
	[HideInInspector]
	[SerializeField]
	private bool startsChecked;

	// Token: 0x04001122 RID: 4386
	private bool mIsActive = true;

	// Token: 0x04001123 RID: 4387
	private bool mStarted;

	// Token: 0x02000E2C RID: 3628
	// (Invoke) Token: 0x06006E6E RID: 28270
	public delegate bool Validate(bool choice);
}
