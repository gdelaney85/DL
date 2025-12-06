using System;
using UnityEngine;

// Token: 0x02000B95 RID: 2965
public class BehindCamera : MonoBehaviour
{
	// Token: 0x06005951 RID: 22865 RVA: 0x00196430 File Offset: 0x00194630
	private void Start()
	{
		base.transform.position = this.Pivot.transform.position + (this.Pivot.transform.position - this.TheCamera.transform.position).normalized * this.BehindUnits;
	}

	// Token: 0x06005952 RID: 22866 RVA: 0x00196498 File Offset: 0x00194698
	private void Update()
	{
		base.transform.position = this.Pivot.transform.position + (this.Pivot.transform.position - this.TheCamera.transform.position).normalized * this.BehindUnits;
	}

	// Token: 0x04004AC0 RID: 19136
	public Camera TheCamera;

	// Token: 0x04004AC1 RID: 19137
	public GameObject Pivot;

	// Token: 0x04004AC2 RID: 19138
	public float BehindUnits = 1f;
}
