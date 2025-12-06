using System;
using UnityEngine;

// Token: 0x02000BF9 RID: 3065
public class ScrollingUVFixedUpdate : MonoBehaviour
{
	// Token: 0x06005BFD RID: 23549 RVA: 0x001A2498 File Offset: 0x001A0698
	private void Update()
	{
		this.uvOffset += this.uvAnimationRate * this.multiplier * Time.deltaTime;
		if (this.uvOffset.y >= 1f)
		{
			this.uvOffset.y = this.uvOffset.y - 1f;
		}
		if (base.GetComponent<Renderer>().enabled)
		{
			base.GetComponent<Renderer>().materials[this.materialIndex].SetTextureOffset(this.textureName, this.uvOffset);
		}
	}

	// Token: 0x04004C92 RID: 19602
	public int materialIndex;

	// Token: 0x04004C93 RID: 19603
	private Vector2 uvAnimationRate = new Vector2(0f, 0.368f);

	// Token: 0x04004C94 RID: 19604
	public string textureName = "_MainTex";

	// Token: 0x04004C95 RID: 19605
	[HideInInspector]
	public float multiplier = 1f;

	// Token: 0x04004C96 RID: 19606
	private Vector2 uvOffset = Vector2.zero;
}
