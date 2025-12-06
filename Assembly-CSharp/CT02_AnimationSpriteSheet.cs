using System;
using UnityEngine;

// Token: 0x02000028 RID: 40
public class CT02_AnimationSpriteSheet : MonoBehaviour
{
	// Token: 0x060002A7 RID: 679 RVA: 0x0000F2C0 File Offset: 0x0000D4C0
	private void Update()
	{
		int num = (int)(Time.time * this.fps);
		num %= this.uvX * this.uvY;
		Vector2 scale = new Vector2(1f / (float)this.uvX, 1f / (float)this.uvY);
		int num2 = num % this.uvX;
		int num3 = num / this.uvX;
		Vector2 offset = new Vector2((float)num2 * scale.x, 1f - scale.y - (float)num3 * scale.y);
		base.GetComponent<Renderer>().material.SetTextureOffset("_MainTex", offset);
		base.GetComponent<Renderer>().material.SetTextureScale("_MainTex", scale);
	}

	// Token: 0x0400035F RID: 863
	public int uvX = 4;

	// Token: 0x04000360 RID: 864
	public int uvY = 2;

	// Token: 0x04000361 RID: 865
	public float fps = 24f;
}
