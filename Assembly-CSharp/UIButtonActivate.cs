using System;
using UnityEngine;

// Token: 0x020002A8 RID: 680
[AddComponentMenu("NGUI/Interaction/Button Activate")]
public class UIButtonActivate : MonoBehaviour
{
	// Token: 0x06001585 RID: 5509 RVA: 0x0004F81C File Offset: 0x0004DA1C
	private void OnClick()
	{
		if (this.target != null)
		{
			NGUITools.SetActive(this.target, this.state);
		}
	}

	// Token: 0x04000F57 RID: 3927
	public GameObject target;

	// Token: 0x04000F58 RID: 3928
	public bool state = true;
}
