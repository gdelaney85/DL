using System;
using UnityEngine;

// Token: 0x02000C49 RID: 3145
public class CheckPointId : MonoBehaviour
{
	// Token: 0x06005E66 RID: 24166 RVA: 0x001B240C File Offset: 0x001B060C
	private void OnTriggerEnter(Collider other)
	{
		if (other.tag == "Player")
		{
			if (MultiplayerGameController.instance != null)
			{
				MultiplayerGameController.instance.SetPlayerCheckpoint(other.GetComponent<DragonCharacterController>().playerID, this.idCheckPoint);
			}
			else
			{
				((GameModeRace)GameController.instance.GameMode).checkPointPlayer = this.idCheckPoint;
			}
		}
		else if (other.tag == "PlayerBot")
		{
			if (MultiplayerGameController.instance != null)
			{
				MultiplayerGameController.instance.SetPlayerCheckpoint(other.GetComponent<DragonCharacterController>().playerID, this.idCheckPoint);
			}
			else
			{
				((GameModeRace)GameController.instance.GameMode).checkPointBot = this.idCheckPoint;
			}
		}
	}

	// Token: 0x04004F09 RID: 20233
	public int idCheckPoint = 1;
}
