using System;
using UnityEngine;

// Token: 0x02000D36 RID: 3382
public class SuggestedNameController : MonoBehaviour
{
	// Token: 0x0600646D RID: 25709 RVA: 0x001D8510 File Offset: 0x001D6710
	public void Init(string name, PopUpChangeName pcn)
	{
		this._pcn = pcn;
		this.label.SetText(name, false);
	}

	// Token: 0x0600646E RID: 25710 RVA: 0x001D8528 File Offset: 0x001D6728
	public void Submit()
	{
		this._pcn.DoSubmitName(this.label.text);
	}

	// Token: 0x04005627 RID: 22055
	public UILabel label;

	// Token: 0x04005628 RID: 22056
	private PopUpChangeName _pcn;
}
