using System;
using UnityEngine;

// Token: 0x02000A1B RID: 2587
public class SpriteSheetAnimation : MonoBehaviour
{
	// Token: 0x06004CCC RID: 19660 RVA: 0x00158EB0 File Offset: 0x001570B0
	private void Start()
	{
		this.Size = new Vector2(1f / (float)this.UVAnimationTileX, 1f / (float)this.UVAnimationTileY);
		this.r = base.GetComponent<Renderer>();
		if (!this.r)
		{
			UnityEngine.Object.Destroy(this);
		}
	}

	// Token: 0x06004CCD RID: 19661 RVA: 0x00158F04 File Offset: 0x00157104
	private void Update()
	{
		int num = (int)(Time.time * this.FramesPerSecond);
		num %= this.UVAnimationTileX * this.UVAnimationTileY;
		int num2 = num % this.UVAnimationTileX;
		int num3 = num / this.UVAnimationTileX;
		Vector2 offset = new Vector2((float)num2 * this.Size.x, 1f - this.Size.y - (float)num3 * this.Size.y);
		base.GetComponent<Renderer>().material.SetTextureOffset("_MainTex", offset);
		base.GetComponent<Renderer>().material.SetTextureScale("_MainTex", Vector2.one);
	}

	// Token: 0x04003C1E RID: 15390
	private Renderer r;

	// Token: 0x04003C1F RID: 15391
	public int UVAnimationTileX = 4;

	// Token: 0x04003C20 RID: 15392
	public int UVAnimationTileY = 4;

	// Token: 0x04003C21 RID: 15393
	public float FramesPerSecond = 12f;

	// Token: 0x04003C22 RID: 15394
	public Vector2 Size;
}
