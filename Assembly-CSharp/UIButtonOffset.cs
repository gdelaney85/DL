using System;
using UnityEngine;

// Token: 0x020002AE RID: 686
[AddComponentMenu("NGUI/Interaction/Button Offset")]
public class UIButtonOffset : MonoBehaviour
{
	// Token: 0x060015A6 RID: 5542 RVA: 0x000502A0 File Offset: 0x0004E4A0
	private void Start()
	{
		if (!this.mStarted)
		{
			this.mStarted = true;
			if (this.tweenTarget == null)
			{
				this.tweenTarget = base.transform;
			}
			this.mPos = this.tweenTarget.localPosition;
		}
	}

	// Token: 0x060015A7 RID: 5543 RVA: 0x000502F0 File Offset: 0x0004E4F0
	private void OnEnable()
	{
		if (this.mStarted)
		{
			this.OnHover(UICamera.IsHighlighted(base.gameObject));
		}
	}

	// Token: 0x060015A8 RID: 5544 RVA: 0x00050310 File Offset: 0x0004E510
	private void OnDisable()
	{
		if (this.mStarted && this.tweenTarget != null)
		{
			TweenPosition component = this.tweenTarget.GetComponent<TweenPosition>();
			if (component != null)
			{
				component.value = this.mPos;
				component.enabled = false;
			}
		}
	}

	// Token: 0x060015A9 RID: 5545 RVA: 0x00050364 File Offset: 0x0004E564
	private void OnPress(bool isPressed)
	{
		this.mPressed = isPressed;
		if (base.enabled)
		{
			if (!this.mStarted)
			{
				this.Start();
			}
			TweenPosition.Begin(this.tweenTarget.gameObject, this.duration, (!isPressed) ? ((!UICamera.IsHighlighted(base.gameObject)) ? this.mPos : (this.mPos + this.hover)) : (this.mPos + this.pressed)).method = UITweener.Method.EaseInOut;
		}
	}

	// Token: 0x060015AA RID: 5546 RVA: 0x000503F8 File Offset: 0x0004E5F8
	private void OnHover(bool isOver)
	{
		if (base.enabled)
		{
			if (!this.mStarted)
			{
				this.Start();
			}
			TweenPosition.Begin(this.tweenTarget.gameObject, this.duration, (!isOver) ? this.mPos : (this.mPos + this.hover)).method = UITweener.Method.EaseInOut;
		}
	}

	// Token: 0x060015AB RID: 5547 RVA: 0x00050460 File Offset: 0x0004E660
	private void OnDragOver()
	{
		if (this.mPressed)
		{
			TweenPosition.Begin(this.tweenTarget.gameObject, this.duration, this.mPos + this.hover).method = UITweener.Method.EaseInOut;
		}
	}

	// Token: 0x060015AC RID: 5548 RVA: 0x000504A8 File Offset: 0x0004E6A8
	private void OnDragOut()
	{
		if (this.mPressed)
		{
			TweenPosition.Begin(this.tweenTarget.gameObject, this.duration, this.mPos).method = UITweener.Method.EaseInOut;
		}
	}

	// Token: 0x060015AD RID: 5549 RVA: 0x000504D8 File Offset: 0x0004E6D8
	private void OnSelect(bool isSelected)
	{
		if (base.enabled && (!isSelected || UICamera.currentScheme == UICamera.ControlScheme.Controller))
		{
			this.OnHover(isSelected);
		}
	}

	// Token: 0x04000F7A RID: 3962
	public Transform tweenTarget;

	// Token: 0x04000F7B RID: 3963
	public Vector3 hover = Vector3.zero;

	// Token: 0x04000F7C RID: 3964
	public Vector3 pressed = new Vector3(2f, -2f);

	// Token: 0x04000F7D RID: 3965
	public float duration = 0.2f;

	// Token: 0x04000F7E RID: 3966
	[NonSerialized]
	private Vector3 mPos;

	// Token: 0x04000F7F RID: 3967
	[NonSerialized]
	private bool mStarted;

	// Token: 0x04000F80 RID: 3968
	[NonSerialized]
	private bool mPressed;
}
