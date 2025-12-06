using System;
using UnityEngine;

// Token: 0x020003A5 RID: 933
public class InputToEvent : MonoBehaviour
{
	// Token: 0x17000488 RID: 1160
	// (get) Token: 0x06001F0C RID: 7948 RVA: 0x000938C4 File Offset: 0x00091AC4
	// (set) Token: 0x06001F0D RID: 7949 RVA: 0x000938CC File Offset: 0x00091ACC
	public static GameObject goPointedAt { get; private set; }

	// Token: 0x17000489 RID: 1161
	// (get) Token: 0x06001F0E RID: 7950 RVA: 0x000938D4 File Offset: 0x00091AD4
	public Vector2 DragVector
	{
		get
		{
			return (!this.Dragging) ? Vector2.zero : (this.currentPos - this.pressedPosition);
		}
	}

	// Token: 0x06001F0F RID: 7951 RVA: 0x00093908 File Offset: 0x00091B08
	private void Start()
	{
		this.m_Camera = base.GetComponent<Camera>();
	}

	// Token: 0x06001F10 RID: 7952 RVA: 0x00093918 File Offset: 0x00091B18
	private void Update()
	{
		if (this.DetectPointedAtGameObject)
		{
			InputToEvent.goPointedAt = this.RaycastObject(Input.mousePosition);
		}
		if (Input.touchCount > 0)
		{
			Touch touch = Input.GetTouch(0);
			this.currentPos = touch.position;
			if (touch.phase == TouchPhase.Began)
			{
				this.Press(touch.position);
			}
			else if (touch.phase == TouchPhase.Ended)
			{
				this.Release(touch.position);
			}
			return;
		}
		this.currentPos = Input.mousePosition;
		if (Input.GetMouseButtonDown(0))
		{
			this.Press(Input.mousePosition);
		}
		if (Input.GetMouseButtonUp(0))
		{
			this.Release(Input.mousePosition);
		}
		if (Input.GetMouseButtonDown(1))
		{
			this.pressedPosition = Input.mousePosition;
			this.lastGo = this.RaycastObject(this.pressedPosition);
			if (this.lastGo != null)
			{
				this.lastGo.SendMessage("OnPressRight", SendMessageOptions.DontRequireReceiver);
			}
		}
	}

	// Token: 0x06001F11 RID: 7953 RVA: 0x00093A34 File Offset: 0x00091C34
	private void Press(Vector2 screenPos)
	{
		this.pressedPosition = screenPos;
		this.Dragging = true;
		this.lastGo = this.RaycastObject(screenPos);
		if (this.lastGo != null)
		{
			this.lastGo.SendMessage("OnPress", SendMessageOptions.DontRequireReceiver);
		}
	}

	// Token: 0x06001F12 RID: 7954 RVA: 0x00093A74 File Offset: 0x00091C74
	private void Release(Vector2 screenPos)
	{
		if (this.lastGo != null)
		{
			GameObject x = this.RaycastObject(screenPos);
			if (x == this.lastGo)
			{
				this.lastGo.SendMessage("OnClick", SendMessageOptions.DontRequireReceiver);
			}
			this.lastGo.SendMessage("OnRelease", SendMessageOptions.DontRequireReceiver);
			this.lastGo = null;
		}
		this.pressedPosition = Vector2.zero;
		this.Dragging = false;
	}

	// Token: 0x06001F13 RID: 7955 RVA: 0x00093AE8 File Offset: 0x00091CE8
	private GameObject RaycastObject(Vector2 screenPos)
	{
		RaycastHit raycastHit;
		if (Physics.Raycast(this.m_Camera.ScreenPointToRay(screenPos), out raycastHit, 200f))
		{
			InputToEvent.inputHitPos = raycastHit.point;
			return raycastHit.collider.gameObject;
		}
		return null;
	}

	// Token: 0x040017AD RID: 6061
	private GameObject lastGo;

	// Token: 0x040017AE RID: 6062
	public static Vector3 inputHitPos;

	// Token: 0x040017AF RID: 6063
	public bool DetectPointedAtGameObject;

	// Token: 0x040017B0 RID: 6064
	private Vector2 pressedPosition = Vector2.zero;

	// Token: 0x040017B1 RID: 6065
	private Vector2 currentPos = Vector2.zero;

	// Token: 0x040017B2 RID: 6066
	public bool Dragging;

	// Token: 0x040017B3 RID: 6067
	private Camera m_Camera;
}
