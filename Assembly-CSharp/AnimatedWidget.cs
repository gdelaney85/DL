using System;
using UnityEngine;

// Token: 0x02000310 RID: 784
[ExecuteInEditMode]
public class AnimatedWidget : MonoBehaviour
{
	// Token: 0x06001988 RID: 6536 RVA: 0x0007084C File Offset: 0x0006EA4C
	private void OnEnable()
	{
		this.mWidget = base.GetComponent<UIWidget>();
		this.LateUpdate();
	}

	// Token: 0x06001989 RID: 6537 RVA: 0x00070860 File Offset: 0x0006EA60
	private void LateUpdate()
	{
		if (this.mWidget != null)
		{
			this.mWidget.width = Mathf.RoundToInt(this.width);
			this.mWidget.height = Mathf.RoundToInt(this.height);
		}
	}

	// Token: 0x040012AE RID: 4782
	public float width = 1f;

	// Token: 0x040012AF RID: 4783
	public float height = 1f;

	// Token: 0x040012B0 RID: 4784
	private UIWidget mWidget;
}
