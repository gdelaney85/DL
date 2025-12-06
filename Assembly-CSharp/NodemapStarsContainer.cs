using System;
using UnityEngine;

// Token: 0x02000C36 RID: 3126
public class NodemapStarsContainer : MonoBehaviour
{
	// Token: 0x06005DF1 RID: 24049 RVA: 0x001AEC00 File Offset: 0x001ACE00
	private void Start()
	{
		for (int i = 0; i < base.transform.childCount; i++)
		{
			UISprite component = base.transform.GetChild(i).GetComponent<UISprite>();
			if (i < this.StarsGainedInLevel)
			{
				component.spriteName = "gr-star-big";
			}
			else
			{
				component.spriteName = "gr-star-big-empty";
			}
		}
	}

	// Token: 0x04004E75 RID: 20085
	public int StarsGainedInLevel;
}
