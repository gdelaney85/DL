using System;
using UnityEngine;

// Token: 0x02000C1D RID: 3101
public class PodiumCreator : MonoBehaviour
{
	// Token: 0x06005CDD RID: 23773 RVA: 0x001A8618 File Offset: 0x001A6818
	private void Start()
	{
		UnityEngine.Object.Instantiate(Resources.Load("MultiplayerEndUI"));
	}

	// Token: 0x04004DAA RID: 19882
	public GameObject SilverMedalLocator;

	// Token: 0x04004DAB RID: 19883
	public GameObject BronzeMedalLocator;

	// Token: 0x04004DAC RID: 19884
	public GameObject GoldMedalLocator;

	// Token: 0x04004DAD RID: 19885
	public GameObject WoodMedalLocator;

	// Token: 0x04004DAE RID: 19886
	public GameObject Box;
}
