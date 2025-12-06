using System;
using UnityEngine;

// Token: 0x0200000F RID: 15
[AddComponentMenu("ControlFreak-Demos-CS/SimpleRotatorCS")]
public class SimpleRotatorCS : MonoBehaviour
{
	// Token: 0x06000074 RID: 116 RVA: 0x000056DC File Offset: 0x000038DC
	private void Start()
	{
		this.initialRot = base.transform.localRotation;
	}

	// Token: 0x06000075 RID: 117 RVA: 0x000056F0 File Offset: 0x000038F0
	private void Update()
	{
		this.curRot += this.rotSpeed * Time.deltaTime;
		base.transform.localRotation = Quaternion.Euler(this.curRot) * this.initialRot;
	}

	// Token: 0x04000105 RID: 261
	public Vector3 rotSpeed = new Vector3(0f, 90f, 0f);

	// Token: 0x04000106 RID: 262
	private Quaternion initialRot;

	// Token: 0x04000107 RID: 263
	private Vector3 curRot;
}
