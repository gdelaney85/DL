using System;
using System.Collections.Generic;
using DarkTonic.MasterAudio;
using UnityEngine;

// Token: 0x02000BFE RID: 3070
public class NetworkBoosterBox : MonoBehaviour
{
	// Token: 0x06005C0A RID: 23562 RVA: 0x001A2A88 File Offset: 0x001A0C88
	private void Start()
	{
		this._pickedBy = new List<ProxyPlayer>();
	}

	// Token: 0x06005C0B RID: 23563 RVA: 0x001A2A98 File Offset: 0x001A0C98
	private void Update()
	{
		base.transform.Rotate(Vector3.up * 360f * Time.deltaTime * -0.25f);
	}

	// Token: 0x06005C0C RID: 23564 RVA: 0x001A2AD4 File Offset: 0x001A0CD4
	private void OnTriggerStay(Collider other)
	{
		if (other.CompareTag("Player") || other.CompareTag("PlayerBot"))
		{
			DragonCharacterController component = other.GetComponent<DragonCharacterController>();
			ProxyPlayer proxyPlayer = IGameController.IGCInstance.GetProxyPlayer(component);
			if (!component.PowerUpDragonController.PowerUpControllerRef.HasNetworkPowerUp() && !this._pickedBy.Contains(proxyPlayer))
			{
				NetworkBoosterType type = GameData.Instance.GetMultiplayerBoosterForPosition(MultiplayerGameController.instance.GetCurrentRankPosition(proxyPlayer));
				if (NetworkGameInfo.Instance != null && NetworkGameInfo.Instance.debugBoosterType != NetworkBoosterType.NONE)
				{
					type = NetworkGameInfo.Instance.debugBoosterType;
				}
				NetworkPowerUp networkPowerUp = new NetworkPowerUp(type);
				component.NetworkPowerUpPicked(networkPowerUp);
				this._pickedBy.Add(proxyPlayer);
				if (!component.IsBot && (!component.GetComponent<PhotonView>() || component.GetComponent<PhotonView>().isMine))
				{
					this.MeshBoxON.SetActive(false);
					this.MeshBoxOFF.SetActive(true);
					this.BoosterParticles.enableEmission = false;
				}
				MasterAudio.PlaySound3DAtVector3AndForget("GPPowerUpPicked", other.transform.position, 1f, null, 0f, null);
			}
		}
	}

	// Token: 0x04004CA9 RID: 19625
	public GameObject MeshBoxON;

	// Token: 0x04004CAA RID: 19626
	public GameObject MeshBoxOFF;

	// Token: 0x04004CAB RID: 19627
	public ParticleSystem BoosterParticles;

	// Token: 0x04004CAC RID: 19628
	private List<ProxyPlayer> _pickedBy;
}
