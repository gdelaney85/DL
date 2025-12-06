using System;
using UnityEngine;

// Token: 0x0200030E RID: 782
[ExecuteInEditMode]
public class AnimatedAlpha : MonoBehaviour
{
	// Token: 0x06001982 RID: 6530 RVA: 0x0007077C File Offset: 0x0006E97C
	private void OnEnable()
	{
		this.mWidget = base.GetComponent<UIWidget>();
		this.mPanel = base.GetComponent<UIPanel>();
		this.LateUpdate();
	}

	// Token: 0x06001983 RID: 6531 RVA: 0x0007079C File Offset: 0x0006E99C
	private void LateUpdate()
	{
		if (this.mWidget != null)
		{
			this.mWidget.alpha = this.alpha;
		}
		if (this.mPanel != null)
		{
			this.mPanel.alpha = this.alpha;
		}
	}

	// Token: 0x040012A9 RID: 4777
	[Range(0f, 1f)]
	public float alpha = 1f;

	// Token: 0x040012AA RID: 4778
	private UIWidget mWidget;

	// Token: 0x040012AB RID: 4779
	private UIPanel mPanel;
}
