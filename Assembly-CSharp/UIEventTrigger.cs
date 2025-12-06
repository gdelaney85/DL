using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020002BD RID: 701
[AddComponentMenu("NGUI/Interaction/Event Trigger")]
public class UIEventTrigger : MonoBehaviour
{
	// Token: 0x17000297 RID: 663
	// (get) Token: 0x0600160C RID: 5644 RVA: 0x00053218 File Offset: 0x00051418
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

	// Token: 0x0600160D RID: 5645 RVA: 0x0005325C File Offset: 0x0005145C
	private void OnHover(bool isOver)
	{
		if (UIEventTrigger.current != null || !this.isColliderEnabled)
		{
			return;
		}
		UIEventTrigger.current = this;
		if (isOver)
		{
			EventDelegate.Execute(this.onHoverOver);
		}
		else
		{
			EventDelegate.Execute(this.onHoverOut);
		}
		UIEventTrigger.current = null;
	}

	// Token: 0x0600160E RID: 5646 RVA: 0x000532B4 File Offset: 0x000514B4
	private void OnPress(bool pressed)
	{
		if (UIEventTrigger.current != null || !this.isColliderEnabled)
		{
			return;
		}
		UIEventTrigger.current = this;
		if (pressed)
		{
			EventDelegate.Execute(this.onPress);
		}
		else
		{
			EventDelegate.Execute(this.onRelease);
		}
		UIEventTrigger.current = null;
	}

	// Token: 0x0600160F RID: 5647 RVA: 0x0005330C File Offset: 0x0005150C
	private void OnSelect(bool selected)
	{
		if (UIEventTrigger.current != null || !this.isColliderEnabled)
		{
			return;
		}
		UIEventTrigger.current = this;
		if (selected)
		{
			EventDelegate.Execute(this.onSelect);
		}
		else
		{
			EventDelegate.Execute(this.onDeselect);
		}
		UIEventTrigger.current = null;
	}

	// Token: 0x06001610 RID: 5648 RVA: 0x00053364 File Offset: 0x00051564
	private void OnClick()
	{
		if (UIEventTrigger.current != null || !this.isColliderEnabled)
		{
			return;
		}
		UIEventTrigger.current = this;
		EventDelegate.Execute(this.onClick);
		UIEventTrigger.current = null;
	}

	// Token: 0x06001611 RID: 5649 RVA: 0x0005339C File Offset: 0x0005159C
	private void OnDoubleClick()
	{
		if (UIEventTrigger.current != null || !this.isColliderEnabled)
		{
			return;
		}
		UIEventTrigger.current = this;
		EventDelegate.Execute(this.onDoubleClick);
		UIEventTrigger.current = null;
	}

	// Token: 0x06001612 RID: 5650 RVA: 0x000533D4 File Offset: 0x000515D4
	private void OnDragStart()
	{
		if (UIEventTrigger.current != null)
		{
			return;
		}
		UIEventTrigger.current = this;
		EventDelegate.Execute(this.onDragStart);
		UIEventTrigger.current = null;
	}

	// Token: 0x06001613 RID: 5651 RVA: 0x0005340C File Offset: 0x0005160C
	private void OnDragEnd()
	{
		if (UIEventTrigger.current != null)
		{
			return;
		}
		UIEventTrigger.current = this;
		EventDelegate.Execute(this.onDragEnd);
		UIEventTrigger.current = null;
	}

	// Token: 0x06001614 RID: 5652 RVA: 0x00053444 File Offset: 0x00051644
	private void OnDragOver(GameObject go)
	{
		if (UIEventTrigger.current != null || !this.isColliderEnabled)
		{
			return;
		}
		UIEventTrigger.current = this;
		EventDelegate.Execute(this.onDragOver);
		UIEventTrigger.current = null;
	}

	// Token: 0x06001615 RID: 5653 RVA: 0x0005347C File Offset: 0x0005167C
	private void OnDragOut(GameObject go)
	{
		if (UIEventTrigger.current != null || !this.isColliderEnabled)
		{
			return;
		}
		UIEventTrigger.current = this;
		EventDelegate.Execute(this.onDragOut);
		UIEventTrigger.current = null;
	}

	// Token: 0x06001616 RID: 5654 RVA: 0x000534B4 File Offset: 0x000516B4
	private void OnDrag(Vector2 delta)
	{
		if (UIEventTrigger.current != null)
		{
			return;
		}
		UIEventTrigger.current = this;
		EventDelegate.Execute(this.onDrag);
		UIEventTrigger.current = null;
	}

	// Token: 0x04000FE5 RID: 4069
	public static UIEventTrigger current;

	// Token: 0x04000FE6 RID: 4070
	public List<EventDelegate> onHoverOver = new List<EventDelegate>();

	// Token: 0x04000FE7 RID: 4071
	public List<EventDelegate> onHoverOut = new List<EventDelegate>();

	// Token: 0x04000FE8 RID: 4072
	public List<EventDelegate> onPress = new List<EventDelegate>();

	// Token: 0x04000FE9 RID: 4073
	public List<EventDelegate> onRelease = new List<EventDelegate>();

	// Token: 0x04000FEA RID: 4074
	public List<EventDelegate> onSelect = new List<EventDelegate>();

	// Token: 0x04000FEB RID: 4075
	public List<EventDelegate> onDeselect = new List<EventDelegate>();

	// Token: 0x04000FEC RID: 4076
	public List<EventDelegate> onClick = new List<EventDelegate>();

	// Token: 0x04000FED RID: 4077
	public List<EventDelegate> onDoubleClick = new List<EventDelegate>();

	// Token: 0x04000FEE RID: 4078
	public List<EventDelegate> onDragStart = new List<EventDelegate>();

	// Token: 0x04000FEF RID: 4079
	public List<EventDelegate> onDragEnd = new List<EventDelegate>();

	// Token: 0x04000FF0 RID: 4080
	public List<EventDelegate> onDragOver = new List<EventDelegate>();

	// Token: 0x04000FF1 RID: 4081
	public List<EventDelegate> onDragOut = new List<EventDelegate>();

	// Token: 0x04000FF2 RID: 4082
	public List<EventDelegate> onDrag = new List<EventDelegate>();
}
