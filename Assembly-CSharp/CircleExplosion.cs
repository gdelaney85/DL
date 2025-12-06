using System;
using UnityEngine;

// Token: 0x02000A23 RID: 2595
public class CircleExplosion : MonoBehaviour
{
	// Token: 0x06004CF4 RID: 19700 RVA: 0x00159A54 File Offset: 0x00157C54
	private void Start()
	{
		UnityEngine.Object.Destroy(base.gameObject, this.timeExplosion);
		base.transform.localScale = Vector3.one;
		base.transform.localPosition = Vector3.zero + Vector3.up * 0.2f;
		this._defaultScale = base.transform.localScale;
		this._defaultScale.z = 0.1f;
	}

	// Token: 0x06004CF5 RID: 19701 RVA: 0x00159AC8 File Offset: 0x00157CC8
	private void Update()
	{
		this._deltaTime += Time.deltaTime;
		Vector3 localScale = Vector3.Lerp(this._defaultScale, this._defaultScale * this.ScaleF * 2f, this._deltaTime / this.timeExplosion);
		localScale.z = 0.1f;
		base.transform.localScale = localScale;
	}

	// Token: 0x04003C4A RID: 15434
	[HideInInspector]
	public float timeExplosion = 3f;

	// Token: 0x04003C4B RID: 15435
	[HideInInspector]
	public float ScaleF = 14f;

	// Token: 0x04003C4C RID: 15436
	private Vector3 _defaultScale;

	// Token: 0x04003C4D RID: 15437
	private float _deltaTime;
}
