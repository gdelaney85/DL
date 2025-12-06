using System;
using UnityEngine;

// Token: 0x02000305 RID: 773
[AddComponentMenu("NGUI/Internal/Event Listener")]
public class UIEventListener : MonoBehaviour
{
	// Token: 0x17000306 RID: 774
	// (get) Token: 0x060018ED RID: 6381 RVA: 0x0006D0F0 File Offset: 0x0006B2F0
	private bool isColliderEnabled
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

	// Token: 0x060018EE RID: 6382 RVA: 0x0006D134 File Offset: 0x0006B334
	private void OnSubmit()
	{
		if (this.isColliderEnabled && this.onSubmit != null)
		{
			this.onSubmit(base.gameObject);
		}
	}

	// Token: 0x060018EF RID: 6383 RVA: 0x0006D160 File Offset: 0x0006B360
	private void OnClick()
	{
		if (this.isColliderEnabled && this.onClick != null)
		{
			this.onClick(base.gameObject);
		}
	}

	// Token: 0x060018F0 RID: 6384 RVA: 0x0006D18C File Offset: 0x0006B38C
	private void OnDoubleClick()
	{
		if (this.isColliderEnabled && this.onDoubleClick != null)
		{
			this.onDoubleClick(base.gameObject);
		}
	}

	// Token: 0x060018F1 RID: 6385 RVA: 0x0006D1B8 File Offset: 0x0006B3B8
	private void OnHover(bool isOver)
	{
		if (this.isColliderEnabled && this.onHover != null)
		{
			this.onHover(base.gameObject, isOver);
		}
	}

	// Token: 0x060018F2 RID: 6386 RVA: 0x0006D1F0 File Offset: 0x0006B3F0
	private void OnPress(bool isPressed)
	{
		if (this.isColliderEnabled && this.onPress != null)
		{
			this.onPress(base.gameObject, isPressed);
		}
	}

	// Token: 0x060018F3 RID: 6387 RVA: 0x0006D228 File Offset: 0x0006B428
	private void OnSelect(bool selected)
	{
		if (this.isColliderEnabled && this.onSelect != null)
		{
			this.onSelect(base.gameObject, selected);
		}
	}

	// Token: 0x060018F4 RID: 6388 RVA: 0x0006D260 File Offset: 0x0006B460
	private void OnScroll(float delta)
	{
		if (this.isColliderEnabled && this.onScroll != null)
		{
			this.onScroll(base.gameObject, delta);
		}
	}

	// Token: 0x060018F5 RID: 6389 RVA: 0x0006D298 File Offset: 0x0006B498
	private void OnDragStart()
	{
		if (this.onDragStart != null)
		{
			this.onDragStart(base.gameObject);
		}
	}

	// Token: 0x060018F6 RID: 6390 RVA: 0x0006D2B8 File Offset: 0x0006B4B8
	private void OnDrag(Vector2 delta)
	{
		if (this.onDrag != null)
		{
			this.onDrag(base.gameObject, delta);
		}
	}

	// Token: 0x060018F7 RID: 6391 RVA: 0x0006D2D8 File Offset: 0x0006B4D8
	private void OnDragOver()
	{
		if (this.isColliderEnabled && this.onDragOver != null)
		{
			this.onDragOver(base.gameObject);
		}
	}

	// Token: 0x060018F8 RID: 6392 RVA: 0x0006D304 File Offset: 0x0006B504
	private void OnDragOut()
	{
		if (this.isColliderEnabled && this.onDragOut != null)
		{
			this.onDragOut(base.gameObject);
		}
	}

	// Token: 0x060018F9 RID: 6393 RVA: 0x0006D330 File Offset: 0x0006B530
	private void OnDragEnd()
	{
		if (this.onDragEnd != null)
		{
			this.onDragEnd(base.gameObject);
		}
	}

	// Token: 0x060018FA RID: 6394 RVA: 0x0006D350 File Offset: 0x0006B550
	private void OnDrop(GameObject go)
	{
		if (this.isColliderEnabled && this.onDrop != null)
		{
			this.onDrop(base.gameObject, go);
		}
	}

	// Token: 0x060018FB RID: 6395 RVA: 0x0006D388 File Offset: 0x0006B588
	private void OnKey(KeyCode key)
	{
		if (this.isColliderEnabled && this.onKey != null)
		{
			this.onKey(base.gameObject, key);
		}
	}

	// Token: 0x060018FC RID: 6396 RVA: 0x0006D3C0 File Offset: 0x0006B5C0
	private void OnTooltip(bool show)
	{
		if (this.isColliderEnabled && this.onTooltip != null)
		{
			this.onTooltip(base.gameObject, show);
		}
	}

	// Token: 0x060018FD RID: 6397 RVA: 0x0006D3F8 File Offset: 0x0006B5F8
	public static UIEventListener Get(GameObject go)
	{
		UIEventListener uieventListener = go.GetComponent<UIEventListener>();
		if (uieventListener == null)
		{
			uieventListener = go.AddComponent<UIEventListener>();
		}
		return uieventListener;
	}

	// Token: 0x04001244 RID: 4676
	public object parameter;

	// Token: 0x04001245 RID: 4677
	public UIEventListener.VoidDelegate onSubmit;

	// Token: 0x04001246 RID: 4678
	public UIEventListener.VoidDelegate onClick;

	// Token: 0x04001247 RID: 4679
	public UIEventListener.VoidDelegate onDoubleClick;

	// Token: 0x04001248 RID: 4680
	public UIEventListener.BoolDelegate onHover;

	// Token: 0x04001249 RID: 4681
	public UIEventListener.BoolDelegate onPress;

	// Token: 0x0400124A RID: 4682
	public UIEventListener.BoolDelegate onSelect;

	// Token: 0x0400124B RID: 4683
	public UIEventListener.FloatDelegate onScroll;

	// Token: 0x0400124C RID: 4684
	public UIEventListener.VoidDelegate onDragStart;

	// Token: 0x0400124D RID: 4685
	public UIEventListener.VectorDelegate onDrag;

	// Token: 0x0400124E RID: 4686
	public UIEventListener.VoidDelegate onDragOver;

	// Token: 0x0400124F RID: 4687
	public UIEventListener.VoidDelegate onDragOut;

	// Token: 0x04001250 RID: 4688
	public UIEventListener.VoidDelegate onDragEnd;

	// Token: 0x04001251 RID: 4689
	public UIEventListener.ObjectDelegate onDrop;

	// Token: 0x04001252 RID: 4690
	public UIEventListener.KeyCodeDelegate onKey;

	// Token: 0x04001253 RID: 4691
	public UIEventListener.BoolDelegate onTooltip;

	// Token: 0x02000E37 RID: 3639
	// (Invoke) Token: 0x06006E9A RID: 28314
	public delegate void VoidDelegate(GameObject go);

	// Token: 0x02000E38 RID: 3640
	// (Invoke) Token: 0x06006E9E RID: 28318
	public delegate void BoolDelegate(GameObject go, bool state);

	// Token: 0x02000E39 RID: 3641
	// (Invoke) Token: 0x06006EA2 RID: 28322
	public delegate void FloatDelegate(GameObject go, float delta);

	// Token: 0x02000E3A RID: 3642
	// (Invoke) Token: 0x06006EA6 RID: 28326
	public delegate void VectorDelegate(GameObject go, Vector2 delta);

	// Token: 0x02000E3B RID: 3643
	// (Invoke) Token: 0x06006EAA RID: 28330
	public delegate void ObjectDelegate(GameObject go, GameObject obj);

	// Token: 0x02000E3C RID: 3644
	// (Invoke) Token: 0x06006EAE RID: 28334
	public delegate void KeyCodeDelegate(GameObject go, KeyCode key);
}
