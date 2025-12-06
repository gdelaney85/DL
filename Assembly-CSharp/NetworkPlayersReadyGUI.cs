using System;
using UnityEngine;

// Token: 0x02000C15 RID: 3093
public class NetworkPlayersReadyGUI : MonoBehaviour
{
	// Token: 0x06005CAB RID: 23723 RVA: 0x001A69E4 File Offset: 0x001A4BE4
	public void SetPlayerReady(int player)
	{
		switch (player)
		{
		case 1:
			this.RP1.gameObject.SetActive(true);
			break;
		case 2:
			this.RP2.gameObject.SetActive(true);
			break;
		case 3:
			this.RP3.gameObject.SetActive(true);
			break;
		case 4:
			this.RP4.gameObject.SetActive(true);
			break;
		}
	}

	// Token: 0x04004D5B RID: 19803
	public UISprite RP1;

	// Token: 0x04004D5C RID: 19804
	public UISprite RP2;

	// Token: 0x04004D5D RID: 19805
	public UISprite RP3;

	// Token: 0x04004D5E RID: 19806
	public UISprite RP4;
}
