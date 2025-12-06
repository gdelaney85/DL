using System;
using UnityEngine;

// Token: 0x0200030F RID: 783
[RequireComponent(typeof(UIWidget))]
[ExecuteInEditMode]
public class AnimatedColor : MonoBehaviour
{
	// Token: 0x06001985 RID: 6533 RVA: 0x00070804 File Offset: 0x0006EA04
	private void OnEnable()
	{
		this.mWidget = base.GetComponent<UIWidget>();
		this.LateUpdate();
	}

	// Token: 0x06001986 RID: 6534 RVA: 0x00070818 File Offset: 0x0006EA18
	private void LateUpdate()
	{
		this.mWidget.color = this.color;
	}

	// Token: 0x040012AC RID: 4780
	public Color color = Color.white;

	// Token: 0x040012AD RID: 4781
	private UIWidget mWidget;
}
