using System;
using System.Collections;
using UnityEngine;

// Token: 0x02000C38 RID: 3128
public class PathSpriteReference : MonoBehaviour
{
	// Token: 0x06005DF5 RID: 24053 RVA: 0x001AEC84 File Offset: 0x001ACE84
	public void DrawPath()
	{
		for (int i = 0; i < this.sprites.Length; i++)
		{
			UISprite component = this.sprites[i].GetComponent<UISprite>();
			if (component != null)
			{
				component.fillAmount = 1f;
			}
		}
		for (int j = 0; j < this.sprites.Length; j++)
		{
			PathSpriteReference component2 = this.sprites[j].GetComponent<PathSpriteReference>();
			if (component2 != null)
			{
				component2.DrawPath();
			}
		}
	}

	// Token: 0x06005DF6 RID: 24054 RVA: 0x001AED08 File Offset: 0x001ACF08
	public void AnimatePath()
	{
		if (this.sprites == null || this.sprites.Length == 0)
		{
			return;
		}
		Hashtable args = iTween.Hash(new object[]
		{
			"from",
			0f,
			"to",
			1f,
			"time",
			1f,
			"onupdate",
			"OnUpdateFillAmount",
			"easeType",
			"linear",
			"ignoretimescale",
			true,
			"oncomplete",
			"OnAnimatePathReferences",
			"oncompletetarget",
			base.gameObject
		});
		iTween.ValueTo(base.gameObject, args);
	}

	// Token: 0x06005DF7 RID: 24055 RVA: 0x001AEDE0 File Offset: 0x001ACFE0
	private void OnUpdateFillAmount(float fillAmount)
	{
		for (int i = 0; i < this.sprites.Length; i++)
		{
			UISprite component = this.sprites[i].GetComponent<UISprite>();
			if (component != null)
			{
				component.fillAmount = fillAmount;
			}
		}
	}

	// Token: 0x06005DF8 RID: 24056 RVA: 0x001AEE28 File Offset: 0x001AD028
	private void OnAnimatePathReferences()
	{
		for (int i = 0; i < this.sprites.Length; i++)
		{
			PathSpriteReference component = this.sprites[i].GetComponent<PathSpriteReference>();
			if (component != null)
			{
				component.AnimatePath();
			}
		}
	}

	// Token: 0x04004E76 RID: 20086
	public GameObject[] sprites;
}
