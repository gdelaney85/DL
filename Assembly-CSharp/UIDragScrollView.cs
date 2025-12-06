using System;
using UnityEngine;

// Token: 0x020002BB RID: 699
[AddComponentMenu("NGUI/Interaction/Drag Scroll View")]
public class UIDragScrollView : MonoBehaviour
{
	// Token: 0x060015FA RID: 5626 RVA: 0x0005298C File Offset: 0x00050B8C
	private void OnEnable()
	{
		this.mTrans = base.transform;
		if (this.scrollView == null && this.draggablePanel != null)
		{
			this.scrollView = this.draggablePanel;
			this.draggablePanel = null;
		}
		if (this.mStarted && (this.mAutoFind || this.mScroll == null))
		{
			this.FindScrollView();
		}
	}

	// Token: 0x060015FB RID: 5627 RVA: 0x00052A08 File Offset: 0x00050C08
	private void Start()
	{
		this.mStarted = true;
		this.FindScrollView();
	}

	// Token: 0x060015FC RID: 5628 RVA: 0x00052A18 File Offset: 0x00050C18
	private void FindScrollView()
	{
		UIScrollView uiscrollView = NGUITools.FindInParents<UIScrollView>(this.mTrans);
		if (this.scrollView == null || (this.mAutoFind && uiscrollView != this.scrollView))
		{
			this.scrollView = uiscrollView;
			this.mAutoFind = true;
		}
		else if (this.scrollView == uiscrollView)
		{
			this.mAutoFind = true;
		}
		this.mScroll = this.scrollView;
	}

	// Token: 0x060015FD RID: 5629 RVA: 0x00052A98 File Offset: 0x00050C98
	private void OnPress(bool pressed)
	{
		if (this.mAutoFind && this.mScroll != this.scrollView)
		{
			this.mScroll = this.scrollView;
			this.mAutoFind = false;
		}
		if (this.scrollView && base.enabled && NGUITools.GetActive(base.gameObject))
		{
			this.scrollView.Press(pressed);
			if (!pressed && this.mAutoFind)
			{
				this.scrollView = NGUITools.FindInParents<UIScrollView>(this.mTrans);
				this.mScroll = this.scrollView;
			}
		}
	}

	// Token: 0x060015FE RID: 5630 RVA: 0x00052B40 File Offset: 0x00050D40
	private void OnDrag(Vector2 delta)
	{
		if (this.scrollView && NGUITools.GetActive(this))
		{
			this.scrollView.Drag();
		}
	}

	// Token: 0x060015FF RID: 5631 RVA: 0x00052B74 File Offset: 0x00050D74
	private void OnScroll(float delta)
	{
		if (this.scrollView && NGUITools.GetActive(this))
		{
			this.scrollView.Scroll(delta);
		}
	}

	// Token: 0x06001600 RID: 5632 RVA: 0x00052BA0 File Offset: 0x00050DA0
	public void OnPan(Vector2 delta)
	{
		if (this.scrollView && NGUITools.GetActive(this))
		{
			this.scrollView.OnPan(delta);
		}
	}

	// Token: 0x04000FD1 RID: 4049
	public UIScrollView scrollView;

	// Token: 0x04000FD2 RID: 4050
	[HideInInspector]
	[SerializeField]
	private UIScrollView draggablePanel;

	// Token: 0x04000FD3 RID: 4051
	private Transform mTrans;

	// Token: 0x04000FD4 RID: 4052
	private UIScrollView mScroll;

	// Token: 0x04000FD5 RID: 4053
	private bool mAutoFind;

	// Token: 0x04000FD6 RID: 4054
	private bool mStarted;
}
