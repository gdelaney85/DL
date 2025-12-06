using System;
using UnityEngine;

// Token: 0x02000C3C RID: 3132
public class StarsLevel : MonoBehaviour
{
	// Token: 0x06005E0D RID: 24077 RVA: 0x001AF2A4 File Offset: 0x001AD4A4
	private void Start()
	{
		for (int i = 0; i < base.transform.childCount; i++)
		{
			UISprite component = base.transform.GetChild(i).GetComponent<UISprite>();
			if (i < this.Stars)
			{
				component.spriteName = "gr-star-big";
			}
			else
			{
				component.spriteName = "gr-star-big-empty";
			}
		}
	}

	// Token: 0x04004E7C RID: 20092
	public int Stars;
}
