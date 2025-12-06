using System;
using UnityEngine;

// Token: 0x02000A37 RID: 2615
public class ScaleToZeroEaseOut : MonoBehaviour
{
	// Token: 0x06004D51 RID: 19793 RVA: 0x0015B84C File Offset: 0x00159A4C
	private void Start()
	{
		this.DefaultScale = base.transform.localScale;
	}

	// Token: 0x06004D52 RID: 19794 RVA: 0x0015B860 File Offset: 0x00159A60
	private void Update()
	{
		this._timeCounter += Time.deltaTime;
		float f = this._timeCounter / this.Duration;
		base.transform.localScale = Vector3.Lerp(this.DefaultScale, Vector3.zero, Mathf.Sqrt(f));
		if (this.destroyParent && this._timeCounter >= this.Duration)
		{
			UnityEngine.Object.Destroy(base.gameObject);
		}
	}

	// Token: 0x04003C99 RID: 15513
	[HideInInspector]
	public bool destroyParent;

	// Token: 0x04003C9A RID: 15514
	public float Duration = 2f;

	// Token: 0x04003C9B RID: 15515
	private float _timeCounter;

	// Token: 0x04003C9C RID: 15516
	private Vector3 DefaultScale;
}
