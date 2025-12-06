using System;
using UnityEngine;

// Token: 0x02000B76 RID: 2934
public class BreakableGround : MonoBehaviour
{
	// Token: 0x060058AB RID: 22699 RVA: 0x00192900 File Offset: 0x00190B00
	public void DestroyGround()
	{
		base.gameObject.SetActive(false);
	}
}
