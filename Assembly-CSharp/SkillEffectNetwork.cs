using System;
using DarkTonic.MasterAudio;
using UnityEngine;

// Token: 0x02000A0A RID: 2570
public class SkillEffectNetwork : MonoBehaviour
{
	// Token: 0x06004C7A RID: 19578 RVA: 0x001571DC File Offset: 0x001553DC
	private void Start()
	{
		DragonCharacterController component = base.GetComponent<DragonCharacterController>();
		if (base.GetComponent<PhotonView>().isMine)
		{
			DragonData dragonById = GameData.Instance.GetDragonById(component.DragonID);
			if (dragonById.HasNetworkBooster())
			{
				NetworkBoosterType networkBooster = dragonById.GetNetworkBooster();
				NetworkPowerUp networkPowerUp = new NetworkPowerUp(networkBooster);
				component.NetworkPowerUpPicked(networkPowerUp);
				if (component == IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon())
				{
					MasterAudio.PlaySound3DAtVector3AndForget("GPPowerUpPicked", component.transform.position, 1f, null, 0f, null);
				}
			}
			if (!component.IsBot)
			{
				DragonUserState dragonOwnedById = UserState.Instance.GetDragonOwnedById(UserState.Instance.CurrentDragonID);
				this._goldBonus = dragonOwnedById.StatGold();
			}
		}
	}

	// Token: 0x06004C7B RID: 19579 RVA: 0x001572A4 File Offset: 0x001554A4
	public float GetGoldMultiplierPercent()
	{
		return this._goldBonus;
	}

	// Token: 0x04003BEB RID: 15339
	private float _goldBonus;
}
