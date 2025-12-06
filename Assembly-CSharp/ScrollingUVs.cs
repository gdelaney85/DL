using System;
using UnityEngine;

// Token: 0x02000BFA RID: 3066
public class ScrollingUVs : MonoBehaviour
{
	// Token: 0x06005BFF RID: 23551 RVA: 0x001A2564 File Offset: 0x001A0764
	private void LateUpdate()
	{
		this.uvOffset += this.uvAnimationRate * Time.deltaTime;
		if (base.GetComponent<Renderer>().enabled)
		{
			base.GetComponent<Renderer>().materials[this.materialIndex].SetTextureOffset(this.textureName, this.uvOffset);
		}
	}

	// Token: 0x04004C97 RID: 19607
	public int materialIndex;

	// Token: 0x04004C98 RID: 19608
	public Vector2 uvAnimationRate = new Vector2(1f, 0f);

	// Token: 0x04004C99 RID: 19609
	public string textureName = "_MainTex";

	// Token: 0x04004C9A RID: 19610
	private Vector2 uvOffset = Vector2.zero;
}
