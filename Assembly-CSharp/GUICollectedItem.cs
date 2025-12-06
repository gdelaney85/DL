using System;
using UnityEngine;

// Token: 0x02000A74 RID: 2676
public class GUICollectedItem : MonoBehaviour
{
	// Token: 0x06004E90 RID: 20112 RVA: 0x00162AFC File Offset: 0x00160CFC
	private void Update()
	{
		base.transform.localPosition += Vector3.up * Time.deltaTime * 150f;
	}

	// Token: 0x06004E91 RID: 20113 RVA: 0x00162B38 File Offset: 0x00160D38
	public void onDestroyLabel()
	{
		UnityEngine.Object.Destroy(base.gameObject);
	}
}
