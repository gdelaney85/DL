using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020002B5 RID: 693
[AddComponentMenu("NGUI/Interaction/Drag and Drop Item")]
public class UIDragDropItem : MonoBehaviour
{
	// Token: 0x060015D3 RID: 5587 RVA: 0x000515AC File Offset: 0x0004F7AC
	protected virtual void Awake()
	{
		this.mTrans = base.transform;
		this.mCollider = base.gameObject.GetComponent<Collider>();
		this.mCollider2D = base.gameObject.GetComponent<Collider2D>();
	}

	// Token: 0x060015D4 RID: 5588 RVA: 0x000515E8 File Offset: 0x0004F7E8
	protected virtual void OnEnable()
	{
	}

	// Token: 0x060015D5 RID: 5589 RVA: 0x000515EC File Offset: 0x0004F7EC
	protected virtual void OnDisable()
	{
		if (this.mDragging)
		{
			this.StopDragging(UICamera.hoveredObject);
		}
	}

	// Token: 0x060015D6 RID: 5590 RVA: 0x00051604 File Offset: 0x0004F804
	protected virtual void Start()
	{
		this.mButton = base.GetComponent<UIButton>();
		this.mDragScrollView = base.GetComponent<UIDragScrollView>();
	}

	// Token: 0x060015D7 RID: 5591 RVA: 0x00051620 File Offset: 0x0004F820
	protected virtual void OnPress(bool isPressed)
	{
		if (!this.interactable || UICamera.currentTouchID == -2 || UICamera.currentTouchID == -3)
		{
			return;
		}
		if (isPressed)
		{
			if (!this.mPressed)
			{
				this.mTouch = UICamera.currentTouch;
				this.mDragStartTime = RealTime.time + this.pressAndHoldDelay;
				this.mPressed = true;
			}
		}
		else if (this.mPressed && this.mTouch == UICamera.currentTouch)
		{
			this.mPressed = false;
			this.mTouch = null;
		}
	}

	// Token: 0x060015D8 RID: 5592 RVA: 0x000516B4 File Offset: 0x0004F8B4
	protected virtual void Update()
	{
		if (this.restriction == UIDragDropItem.Restriction.PressAndHold && this.mPressed && !this.mDragging && this.mDragStartTime < RealTime.time)
		{
			this.StartDragging();
		}
	}

	// Token: 0x060015D9 RID: 5593 RVA: 0x000516FC File Offset: 0x0004F8FC
	protected virtual void OnDragStart()
	{
		if (!this.interactable)
		{
			return;
		}
		if (!base.enabled || this.mTouch != UICamera.currentTouch)
		{
			return;
		}
		if (this.restriction != UIDragDropItem.Restriction.None)
		{
			if (this.restriction == UIDragDropItem.Restriction.Horizontal)
			{
				Vector2 totalDelta = this.mTouch.totalDelta;
				if (Mathf.Abs(totalDelta.x) < Mathf.Abs(totalDelta.y))
				{
					return;
				}
			}
			else if (this.restriction == UIDragDropItem.Restriction.Vertical)
			{
				Vector2 totalDelta2 = this.mTouch.totalDelta;
				if (Mathf.Abs(totalDelta2.x) > Mathf.Abs(totalDelta2.y))
				{
					return;
				}
			}
			else if (this.restriction == UIDragDropItem.Restriction.PressAndHold)
			{
				return;
			}
		}
		this.StartDragging();
	}

	// Token: 0x060015DA RID: 5594 RVA: 0x000517C8 File Offset: 0x0004F9C8
	public virtual void StartDragging()
	{
		if (!this.interactable)
		{
			return;
		}
		if (!this.mDragging)
		{
			if (this.cloneOnDrag)
			{
				this.mPressed = false;
				GameObject gameObject = NGUITools.AddChild(base.transform.parent.gameObject, base.gameObject);
				gameObject.transform.localPosition = base.transform.localPosition;
				gameObject.transform.localRotation = base.transform.localRotation;
				gameObject.transform.localScale = base.transform.localScale;
				UIButtonColor component = gameObject.GetComponent<UIButtonColor>();
				if (component != null)
				{
					component.defaultColor = base.GetComponent<UIButtonColor>().defaultColor;
				}
				if (this.mTouch != null && this.mTouch.pressed == base.gameObject)
				{
					this.mTouch.current = gameObject;
					this.mTouch.pressed = gameObject;
					this.mTouch.dragged = gameObject;
					this.mTouch.last = gameObject;
				}
				UIDragDropItem component2 = gameObject.GetComponent<UIDragDropItem>();
				component2.mTouch = this.mTouch;
				component2.mPressed = true;
				component2.mDragging = true;
				component2.Start();
				component2.OnClone(base.gameObject);
				component2.OnDragDropStart();
				if (UICamera.currentTouch == null)
				{
					UICamera.currentTouch = this.mTouch;
				}
				this.mTouch = null;
				UICamera.Notify(base.gameObject, "OnPress", false);
				UICamera.Notify(base.gameObject, "OnHover", false);
			}
			else
			{
				this.mDragging = true;
				this.OnDragDropStart();
			}
		}
	}

	// Token: 0x060015DB RID: 5595 RVA: 0x0005196C File Offset: 0x0004FB6C
	protected virtual void OnClone(GameObject original)
	{
	}

	// Token: 0x060015DC RID: 5596 RVA: 0x00051970 File Offset: 0x0004FB70
	protected virtual void OnDrag(Vector2 delta)
	{
		if (!this.interactable)
		{
			return;
		}
		if (!this.mDragging || !base.enabled || this.mTouch != UICamera.currentTouch)
		{
			return;
		}
		this.OnDragDropMove(delta * this.mRoot.pixelSizeAdjustment);
	}

	// Token: 0x060015DD RID: 5597 RVA: 0x000519C8 File Offset: 0x0004FBC8
	protected virtual void OnDragEnd()
	{
		if (!this.interactable)
		{
			return;
		}
		if (!base.enabled || this.mTouch != UICamera.currentTouch)
		{
			return;
		}
		this.StopDragging(UICamera.hoveredObject);
	}

	// Token: 0x060015DE RID: 5598 RVA: 0x00051A00 File Offset: 0x0004FC00
	public void StopDragging(GameObject go)
	{
		if (this.mDragging)
		{
			this.mDragging = false;
			this.OnDragDropRelease(go);
		}
	}

	// Token: 0x060015DF RID: 5599 RVA: 0x00051A1C File Offset: 0x0004FC1C
	protected virtual void OnDragDropStart()
	{
		if (!UIDragDropItem.draggedItems.Contains(this))
		{
			UIDragDropItem.draggedItems.Add(this);
		}
		if (this.mDragScrollView != null)
		{
			this.mDragScrollView.enabled = false;
		}
		if (this.mButton != null)
		{
			this.mButton.isEnabled = false;
		}
		else if (this.mCollider != null)
		{
			this.mCollider.enabled = false;
		}
		else if (this.mCollider2D != null)
		{
			this.mCollider2D.enabled = false;
		}
		this.mParent = this.mTrans.parent;
		this.mRoot = NGUITools.FindInParents<UIRoot>(this.mParent);
		this.mGrid = NGUITools.FindInParents<UIGrid>(this.mParent);
		this.mTable = NGUITools.FindInParents<UITable>(this.mParent);
		if (UIDragDropRoot.root != null)
		{
			this.mTrans.parent = UIDragDropRoot.root;
		}
		Vector3 localPosition = this.mTrans.localPosition;
		localPosition.z = 0f;
		this.mTrans.localPosition = localPosition;
		TweenPosition component = base.GetComponent<TweenPosition>();
		if (component != null)
		{
			component.enabled = false;
		}
		SpringPosition component2 = base.GetComponent<SpringPosition>();
		if (component2 != null)
		{
			component2.enabled = false;
		}
		NGUITools.MarkParentAsChanged(base.gameObject);
		if (this.mTable != null)
		{
			this.mTable.repositionNow = true;
		}
		if (this.mGrid != null)
		{
			this.mGrid.repositionNow = true;
		}
	}

	// Token: 0x060015E0 RID: 5600 RVA: 0x00051BC4 File Offset: 0x0004FDC4
	protected virtual void OnDragDropMove(Vector2 delta)
	{
		this.mTrans.localPosition += delta;
	}

	// Token: 0x060015E1 RID: 5601 RVA: 0x00051BE4 File Offset: 0x0004FDE4
	protected virtual void OnDragDropRelease(GameObject surface)
	{
		if (!this.cloneOnDrag)
		{
			if (this.mButton != null)
			{
				this.mButton.isEnabled = true;
			}
			else if (this.mCollider != null)
			{
				this.mCollider.enabled = true;
			}
			else if (this.mCollider2D != null)
			{
				this.mCollider2D.enabled = true;
			}
			UIDragDropContainer uidragDropContainer = (!surface) ? null : NGUITools.FindInParents<UIDragDropContainer>(surface);
			if (uidragDropContainer != null)
			{
				this.mTrans.parent = ((!(uidragDropContainer.reparentTarget != null)) ? uidragDropContainer.transform : uidragDropContainer.reparentTarget);
				Vector3 localPosition = this.mTrans.localPosition;
				localPosition.z = 0f;
				this.mTrans.localPosition = localPosition;
			}
			else
			{
				this.mTrans.parent = this.mParent;
			}
			this.mParent = this.mTrans.parent;
			this.mGrid = NGUITools.FindInParents<UIGrid>(this.mParent);
			this.mTable = NGUITools.FindInParents<UITable>(this.mParent);
			if (this.mDragScrollView != null)
			{
				base.StartCoroutine(this.EnableDragScrollView());
			}
			NGUITools.MarkParentAsChanged(base.gameObject);
			if (this.mTable != null)
			{
				this.mTable.repositionNow = true;
			}
			if (this.mGrid != null)
			{
				this.mGrid.repositionNow = true;
			}
		}
		else
		{
			NGUITools.Destroy(base.gameObject);
		}
		this.OnDragDropEnd();
	}

	// Token: 0x060015E2 RID: 5602 RVA: 0x00051D94 File Offset: 0x0004FF94
	protected virtual void OnDragDropEnd()
	{
		UIDragDropItem.draggedItems.Remove(this);
	}

	// Token: 0x060015E3 RID: 5603 RVA: 0x00051DA4 File Offset: 0x0004FFA4
	protected IEnumerator EnableDragScrollView()
	{
		yield return new WaitForEndOfFrame();
		if (this.mDragScrollView != null)
		{
			this.mDragScrollView.enabled = true;
		}
		yield break;
	}

	// Token: 0x04000F96 RID: 3990
	public UIDragDropItem.Restriction restriction;

	// Token: 0x04000F97 RID: 3991
	public bool cloneOnDrag;

	// Token: 0x04000F98 RID: 3992
	[HideInInspector]
	public float pressAndHoldDelay = 1f;

	// Token: 0x04000F99 RID: 3993
	public bool interactable = true;

	// Token: 0x04000F9A RID: 3994
	[NonSerialized]
	protected Transform mTrans;

	// Token: 0x04000F9B RID: 3995
	[NonSerialized]
	protected Transform mParent;

	// Token: 0x04000F9C RID: 3996
	[NonSerialized]
	protected Collider mCollider;

	// Token: 0x04000F9D RID: 3997
	[NonSerialized]
	protected Collider2D mCollider2D;

	// Token: 0x04000F9E RID: 3998
	[NonSerialized]
	protected UIButton mButton;

	// Token: 0x04000F9F RID: 3999
	[NonSerialized]
	protected UIRoot mRoot;

	// Token: 0x04000FA0 RID: 4000
	[NonSerialized]
	protected UIGrid mGrid;

	// Token: 0x04000FA1 RID: 4001
	[NonSerialized]
	protected UITable mTable;

	// Token: 0x04000FA2 RID: 4002
	[NonSerialized]
	protected float mDragStartTime;

	// Token: 0x04000FA3 RID: 4003
	[NonSerialized]
	protected UIDragScrollView mDragScrollView;

	// Token: 0x04000FA4 RID: 4004
	[NonSerialized]
	protected bool mPressed;

	// Token: 0x04000FA5 RID: 4005
	[NonSerialized]
	protected bool mDragging;

	// Token: 0x04000FA6 RID: 4006
	[NonSerialized]
	protected UICamera.MouseOrTouch mTouch;

	// Token: 0x04000FA7 RID: 4007
	public static List<UIDragDropItem> draggedItems = new List<UIDragDropItem>();

	// Token: 0x020002B6 RID: 694
	public enum Restriction
	{
		// Token: 0x04000FA9 RID: 4009
		None,
		// Token: 0x04000FAA RID: 4010
		Horizontal,
		// Token: 0x04000FAB RID: 4011
		Vertical,
		// Token: 0x04000FAC RID: 4012
		PressAndHold
	}
}
