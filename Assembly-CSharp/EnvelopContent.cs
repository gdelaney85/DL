using System;
using UnityEngine;

// Token: 0x02000293 RID: 659
[RequireComponent(typeof(UIWidget))]
[AddComponentMenu("NGUI/Examples/Envelop Content")]
public class EnvelopContent : MonoBehaviour
{
	// Token: 0x0600152C RID: 5420 RVA: 0x0004D814 File Offset: 0x0004BA14
	private void Start()
	{
		this.mStarted = true;
		this.Execute();
	}

	// Token: 0x0600152D RID: 5421 RVA: 0x0004D824 File Offset: 0x0004BA24
	private void OnEnable()
	{
		if (this.mStarted)
		{
			this.Execute();
		}
	}

	// Token: 0x0600152E RID: 5422 RVA: 0x0004D838 File Offset: 0x0004BA38
	[ContextMenu("Execute")]
	public void Execute()
	{
		if (this.targetRoot == base.transform)
		{
			Debug.LogError("Target Root object cannot be the same object that has Envelop Content. Make it a sibling instead.", this);
		}
		else if (NGUITools.IsChild(this.targetRoot, base.transform))
		{
			Debug.LogError("Target Root object should not be a parent of Envelop Content. Make it a sibling instead.", this);
		}
		else
		{
			Bounds bounds = NGUIMath.CalculateRelativeWidgetBounds(base.transform.parent, this.targetRoot, false, true);
			float num = bounds.min.x + (float)this.padLeft;
			float num2 = bounds.min.y + (float)this.padBottom;
			float num3 = bounds.max.x + (float)this.padRight;
			float num4 = bounds.max.y + (float)this.padTop;
			UIWidget component = base.GetComponent<UIWidget>();
			component.SetRect(num, num2, num3 - num, num4 - num2);
			base.BroadcastMessage("UpdateAnchors", SendMessageOptions.DontRequireReceiver);
		}
	}

	// Token: 0x04000EF6 RID: 3830
	public Transform targetRoot;

	// Token: 0x04000EF7 RID: 3831
	public int padLeft;

	// Token: 0x04000EF8 RID: 3832
	public int padRight;

	// Token: 0x04000EF9 RID: 3833
	public int padBottom;

	// Token: 0x04000EFA RID: 3834
	public int padTop;

	// Token: 0x04000EFB RID: 3835
	private bool mStarted;
}
