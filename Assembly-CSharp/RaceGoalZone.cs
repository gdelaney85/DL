using System;
using UnityEngine;

// Token: 0x02000C83 RID: 3203
public class RaceGoalZone : MonoBehaviour
{
	// Token: 0x06005F84 RID: 24452 RVA: 0x001B9A58 File Offset: 0x001B7C58
	private void OnTriggerEnter(Collider other)
	{
		if (other.tag == "Player" && this._firstEnter)
		{
			EventController.instance.LevelComplete(IGameController.IGCInstance.PlayerControllerProxyRef);
			GameController.instance.GameMode.GameWins(1f);
			this._firstEnter = false;
		}
		else if (other.tag == "PlayerBot" && this._firstEnter)
		{
			GameController.instance.GameMode.GameLose(false);
			this._firstEnter = false;
		}
	}

	// Token: 0x04005072 RID: 20594
	private bool _firstEnter = true;
}
