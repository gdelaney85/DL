using System;
using UnityEngine;

// Token: 0x02000D21 RID: 3361
public class PopUpPhotonDisconnected : MonoBehaviour
{
	// Token: 0x060063C8 RID: 25544 RVA: 0x001D3D80 File Offset: 0x001D1F80
	public void ClosePopup()
	{
		IGameController.IGCInstance.LevelEnd(false);
		UserState.Instance.LevelCompleteMultiplayer(false, false, true, -1, NetworkGameInfo.Instance.BotCount(), 0);
		NetworkGameInfo.Instance.ClearGameObjects();
		ServiceLocator.Instance.LoadInitScreen(false);
	}
}
