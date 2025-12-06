using System;
using UnityEngine;

// Token: 0x020002BE RID: 702
[AddComponentMenu("NGUI/Interaction/Forward Events (Legacy)")]
public class UIForwardEvents : MonoBehaviour
{
	// Token: 0x06001618 RID: 5656 RVA: 0x000534F4 File Offset: 0x000516F4
	private void OnHover(bool isOver)
	{
		if (this.onHover && this.target != null)
		{
			this.target.SendMessage("OnHover", isOver, SendMessageOptions.DontRequireReceiver);
		}
	}

	// Token: 0x06001619 RID: 5657 RVA: 0x0005352C File Offset: 0x0005172C
	private void OnPress(bool pressed)
	{
		if (this.onPress && this.target != null)
		{
			this.target.SendMessage("OnPress", pressed, SendMessageOptions.DontRequireReceiver);
		}
	}

	// Token: 0x0600161A RID: 5658 RVA: 0x00053564 File Offset: 0x00051764
	private void OnClick()
	{
		if (this.onClick && this.target != null)
		{
			this.target.SendMessage("OnClick", SendMessageOptions.DontRequireReceiver);
		}
	}

	// Token: 0x0600161B RID: 5659 RVA: 0x00053594 File Offset: 0x00051794
	private void OnDoubleClick()
	{
		if (this.onDoubleClick && this.target != null)
		{
			this.target.SendMessage("OnDoubleClick", SendMessageOptions.DontRequireReceiver);
		}
	}

	// Token: 0x0600161C RID: 5660 RVA: 0x000535C4 File Offset: 0x000517C4
	private void OnSelect(bool selected)
	{
		if (this.onSelect && this.target != null)
		{
			this.target.SendMessage("OnSelect", selected, SendMessageOptions.DontRequireReceiver);
		}
	}

	// Token: 0x0600161D RID: 5661 RVA: 0x000535FC File Offset: 0x000517FC
	private void OnDrag(Vector2 delta)
	{
		if (this.onDrag && this.target != null)
		{
			this.target.SendMessage("OnDrag", delta, SendMessageOptions.DontRequireReceiver);
		}
	}

	// Token: 0x0600161E RID: 5662 RVA: 0x00053634 File Offset: 0x00051834
	private void OnDrop(GameObject go)
	{
		if (this.onDrop && this.target != null)
		{
			this.target.SendMessage("OnDrop", go, SendMessageOptions.DontRequireReceiver);
		}
	}

	// Token: 0x0600161F RID: 5663 RVA: 0x00053670 File Offset: 0x00051870
	private void OnSubmit()
	{
		if (this.onSubmit && this.target != null)
		{
			this.target.SendMessage("OnSubmit", SendMessageOptions.DontRequireReceiver);
		}
	}

	// Token: 0x06001620 RID: 5664 RVA: 0x000536A0 File Offset: 0x000518A0
	private void OnScroll(float delta)
	{
		if (this.onScroll && this.target != null)
		{
			this.target.SendMessage("OnScroll", delta, SendMessageOptions.DontRequireReceiver);
		}
	}

	// Token: 0x04000FF3 RID: 4083
	public GameObject target;

	// Token: 0x04000FF4 RID: 4084
	public bool onHover;

	// Token: 0x04000FF5 RID: 4085
	public bool onPress;

	// Token: 0x04000FF6 RID: 4086
	public bool onClick;

	// Token: 0x04000FF7 RID: 4087
	public bool onDoubleClick;

	// Token: 0x04000FF8 RID: 4088
	public bool onSelect;

	// Token: 0x04000FF9 RID: 4089
	public bool onDrag;

	// Token: 0x04000FFA RID: 4090
	public bool onDrop;

	// Token: 0x04000FFB RID: 4091
	public bool onSubmit;

	// Token: 0x04000FFC RID: 4092
	public bool onScroll;
}
