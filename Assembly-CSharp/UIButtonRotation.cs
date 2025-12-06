using System;
using UnityEngine;

// Token: 0x020002AF RID: 687
[AddComponentMenu("NGUI/Interaction/Button Rotation")]
public class UIButtonRotation : MonoBehaviour
{
	// Token: 0x060015AF RID: 5551 RVA: 0x0005052C File Offset: 0x0004E72C
	private void Start()
	{
		if (!this.mStarted)
		{
			this.mStarted = true;
			if (this.tweenTarget == null)
			{
				this.tweenTarget = base.transform;
			}
			this.mRot = this.tweenTarget.localRotation;
		}
	}

	// Token: 0x060015B0 RID: 5552 RVA: 0x0005057C File Offset: 0x0004E77C
	private void OnEnable()
	{
		if (this.mStarted)
		{
			this.OnHover(UICamera.IsHighlighted(base.gameObject));
		}
	}

	// Token: 0x060015B1 RID: 5553 RVA: 0x0005059C File Offset: 0x0004E79C
	private void OnDisable()
	{
		if (this.mStarted && this.tweenTarget != null)
		{
			TweenRotation component = this.tweenTarget.GetComponent<TweenRotation>();
			if (component != null)
			{
				component.value = this.mRot;
				component.enabled = false;
			}
		}
	}

	// Token: 0x060015B2 RID: 5554 RVA: 0x000505F0 File Offset: 0x0004E7F0
	private void OnPress(bool isPressed)
	{
		if (base.enabled)
		{
			if (!this.mStarted)
			{
				this.Start();
			}
			TweenRotation.Begin(this.tweenTarget.gameObject, this.duration, (!isPressed) ? ((!UICamera.IsHighlighted(base.gameObject)) ? this.mRot : (this.mRot * Quaternion.Euler(this.hover))) : (this.mRot * Quaternion.Euler(this.pressed))).method = UITweener.Method.EaseInOut;
		}
	}

	// Token: 0x060015B3 RID: 5555 RVA: 0x00050688 File Offset: 0x0004E888
	private void OnHover(bool isOver)
	{
		if (base.enabled)
		{
			if (!this.mStarted)
			{
				this.Start();
			}
			TweenRotation.Begin(this.tweenTarget.gameObject, this.duration, (!isOver) ? this.mRot : (this.mRot * Quaternion.Euler(this.hover))).method = UITweener.Method.EaseInOut;
		}
	}

	// Token: 0x060015B4 RID: 5556 RVA: 0x000506F4 File Offset: 0x0004E8F4
	private void OnSelect(bool isSelected)
	{
		if (base.enabled && (!isSelected || UICamera.currentScheme == UICamera.ControlScheme.Controller))
		{
			this.OnHover(isSelected);
		}
	}

	// Token: 0x04000F81 RID: 3969
	public Transform tweenTarget;

	// Token: 0x04000F82 RID: 3970
	public Vector3 hover = Vector3.zero;

	// Token: 0x04000F83 RID: 3971
	public Vector3 pressed = Vector3.zero;

	// Token: 0x04000F84 RID: 3972
	public float duration = 0.2f;

	// Token: 0x04000F85 RID: 3973
	private Quaternion mRot;

	// Token: 0x04000F86 RID: 3974
	private bool mStarted;
}
