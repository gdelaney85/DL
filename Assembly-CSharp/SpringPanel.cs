using System;
using UnityEngine;

// Token: 0x020002FD RID: 765
[AddComponentMenu("NGUI/Internal/Spring Panel")]
[RequireComponent(typeof(UIPanel))]
public class SpringPanel : MonoBehaviour
{
	// Token: 0x060018A4 RID: 6308 RVA: 0x00068BC4 File Offset: 0x00066DC4
	private void Start()
	{
		this.mPanel = base.GetComponent<UIPanel>();
		this.mDrag = base.GetComponent<UIScrollView>();
		this.mTrans = base.transform;
	}

	// Token: 0x060018A5 RID: 6309 RVA: 0x00068BF8 File Offset: 0x00066DF8
	private void Update()
	{
		this.AdvanceTowardsPosition();
	}

	// Token: 0x060018A6 RID: 6310 RVA: 0x00068C00 File Offset: 0x00066E00
	protected virtual void AdvanceTowardsPosition()
	{
		float deltaTime = RealTime.deltaTime;
		bool flag = false;
		Vector3 localPosition = this.mTrans.localPosition;
		Vector3 vector = NGUIMath.SpringLerp(this.mTrans.localPosition, this.target, this.strength, deltaTime);
		if ((vector - this.target).sqrMagnitude < 0.01f)
		{
			vector = this.target;
			base.enabled = false;
			flag = true;
		}
		this.mTrans.localPosition = vector;
		Vector3 vector2 = vector - localPosition;
		Vector2 clipOffset = this.mPanel.clipOffset;
		clipOffset.x -= vector2.x;
		clipOffset.y -= vector2.y;
		this.mPanel.clipOffset = clipOffset;
		if (this.mDrag != null)
		{
			this.mDrag.UpdateScrollbars(false);
		}
		if (flag && this.onFinished != null)
		{
			SpringPanel.current = this;
			this.onFinished();
			SpringPanel.current = null;
		}
	}

	// Token: 0x060018A7 RID: 6311 RVA: 0x00068D0C File Offset: 0x00066F0C
	public static SpringPanel Begin(GameObject go, Vector3 pos, float strength)
	{
		SpringPanel springPanel = go.GetComponent<SpringPanel>();
		if (springPanel == null)
		{
			springPanel = go.AddComponent<SpringPanel>();
		}
		springPanel.target = pos;
		springPanel.strength = strength;
		springPanel.onFinished = null;
		springPanel.enabled = true;
		return springPanel;
	}

	// Token: 0x040011F0 RID: 4592
	public static SpringPanel current;

	// Token: 0x040011F1 RID: 4593
	public Vector3 target = Vector3.zero;

	// Token: 0x040011F2 RID: 4594
	public float strength = 10f;

	// Token: 0x040011F3 RID: 4595
	public SpringPanel.OnFinished onFinished;

	// Token: 0x040011F4 RID: 4596
	private UIPanel mPanel;

	// Token: 0x040011F5 RID: 4597
	private Transform mTrans;

	// Token: 0x040011F6 RID: 4598
	private UIScrollView mDrag;

	// Token: 0x02000E32 RID: 3634
	// (Invoke) Token: 0x06006E86 RID: 28294
	public delegate void OnFinished();
}
