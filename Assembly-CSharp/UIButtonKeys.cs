using System;
using UnityEngine;

// Token: 0x020002AB RID: 683
[ExecuteInEditMode]
[AddComponentMenu("NGUI/Interaction/Button Keys (Legacy)")]
public class UIButtonKeys : UIKeyNavigation
{
	// Token: 0x0600159A RID: 5530 RVA: 0x0004FF5C File Offset: 0x0004E15C
	protected override void OnEnable()
	{
		this.Upgrade();
		base.OnEnable();
	}

	// Token: 0x0600159B RID: 5531 RVA: 0x0004FF6C File Offset: 0x0004E16C
	public void Upgrade()
	{
		if (this.onClick == null && this.selectOnClick != null)
		{
			this.onClick = this.selectOnClick.gameObject;
			this.selectOnClick = null;
			NGUITools.SetDirty(this);
		}
		if (this.onLeft == null && this.selectOnLeft != null)
		{
			this.onLeft = this.selectOnLeft.gameObject;
			this.selectOnLeft = null;
			NGUITools.SetDirty(this);
		}
		if (this.onRight == null && this.selectOnRight != null)
		{
			this.onRight = this.selectOnRight.gameObject;
			this.selectOnRight = null;
			NGUITools.SetDirty(this);
		}
		if (this.onUp == null && this.selectOnUp != null)
		{
			this.onUp = this.selectOnUp.gameObject;
			this.selectOnUp = null;
			NGUITools.SetDirty(this);
		}
		if (this.onDown == null && this.selectOnDown != null)
		{
			this.onDown = this.selectOnDown.gameObject;
			this.selectOnDown = null;
			NGUITools.SetDirty(this);
		}
	}

	// Token: 0x04000F69 RID: 3945
	public UIButtonKeys selectOnClick;

	// Token: 0x04000F6A RID: 3946
	public UIButtonKeys selectOnUp;

	// Token: 0x04000F6B RID: 3947
	public UIButtonKeys selectOnDown;

	// Token: 0x04000F6C RID: 3948
	public UIButtonKeys selectOnLeft;

	// Token: 0x04000F6D RID: 3949
	public UIButtonKeys selectOnRight;
}
