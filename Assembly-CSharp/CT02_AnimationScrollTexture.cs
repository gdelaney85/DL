using System;
using UnityEngine;

// Token: 0x02000027 RID: 39
public class CT02_AnimationScrollTexture : MonoBehaviour
{
	// Token: 0x060002A5 RID: 677 RVA: 0x0000F25C File Offset: 0x0000D45C
	private void FixedUpdate()
	{
		float x = Time.time * -this.Speed_X;
		float y = Time.time * -this.Speed_Y;
		base.GetComponent<Renderer>().material.mainTextureOffset = new Vector2(x, y);
	}

	// Token: 0x0400035D RID: 861
	public float Speed_X;

	// Token: 0x0400035E RID: 862
	public float Speed_Y;
}
