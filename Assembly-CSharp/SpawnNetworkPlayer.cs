using System;
using UnityEngine;

// Token: 0x02000C1E RID: 3102
public class SpawnNetworkPlayer : SpawnBotInfo
{
	// Token: 0x06005CDF RID: 23775 RVA: 0x001A863C File Offset: 0x001A683C
	private void Start()
	{
		if (MultiplayerGameController.instance != null && MultiplayerGameController.instance.IsNetWorkedGame())
		{
			int num = (int)PhotonNetwork.player.customProperties["DL_ID"];
			if (num == this.PlayerIndex)
			{
				int num2 = this.PlayerIndex - 1;
				GameObject gameObject = PhotonNetwork.Instantiate(GameData.Instance.GetDragonById(UserState.Instance.CurrentDragonID).PrefabMultiplayerName, base.transform.position, base.transform.rotation, 0, new object[]
				{
					num2,
					PhotonNetwork.player.name
				});
				DragonCharacterController component = gameObject.GetComponent<DragonCharacterController>();
				component.GetComponent<DragonInputsController>().IgnoreInput = true;
				NetworkGameController.instance.SetLocalPlayer(component);
			}
			if (PhotonNetwork.isMasterClient && NetworkGameInfo.Instance.IsBot(this.PlayerIndex))
			{
				int num3 = this.PlayerIndex - 1;
				GameObject gameObject2 = PhotonNetwork.InstantiateSceneObject(GameData.Instance.GetDragonById(NetworkGameInfo.Instance.Dragons[num3]).PrefabMultiplayerName, base.transform.position, base.transform.rotation, 0, new object[]
				{
					num3,
					NetworkGameInfo.Instance.NameByID[num3]
				});
				gameObject2.GetComponent<DragonCharacterController>().IsBot = true;
				gameObject2.GetComponent<DragonInputsController>().IgnoreInput = true;
				gameObject2.tag = "PlayerBot";
			}
		}
	}

	// Token: 0x04004DAF RID: 19887
	public int PlayerIndex = 1;
}
