using System;
using UnityEngine;

// Token: 0x02000AF0 RID: 2800
public class WinRaceEffectSprite : MonoBehaviour
{
	// Token: 0x060052D2 RID: 21202 RVA: 0x0017E33C File Offset: 0x0017C53C
	private void Start()
	{
		Vector3 one = Vector3.one;
		one.x *= (float)this.rotate;
		iTween.ScaleTo(base.gameObject, one, 2f);
	}

	// Token: 0x060052D3 RID: 21203 RVA: 0x0017E378 File Offset: 0x0017C578
	private void Update()
	{
		base.transform.Rotate(Vector3.forward * (float)(-(float)this.rotate) * Time.deltaTime * this.velocity);
	}

	// Token: 0x0400437E RID: 17278
	public int rotate = 1;

	// Token: 0x0400437F RID: 17279
	public float velocity = 60f;
}
