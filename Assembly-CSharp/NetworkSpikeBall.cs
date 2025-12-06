using System;
using DarkTonic.MasterAudio;
using UnityEngine;

// Token: 0x02000C18 RID: 3096
public class NetworkSpikeBall : MonoBehaviour
{
	// Token: 0x06005CB9 RID: 23737 RVA: 0x001A70FC File Offset: 0x001A52FC
	private void Start()
	{
		this._photonView = base.GetComponent<PhotonView>();
		MasterAudio.PlaySound3DAtVector3AndForget("MPBoosterSpikeBall", base.transform.position, 1f, null, 0f, null);
	}

	// Token: 0x06005CBA RID: 23738 RVA: 0x001A7140 File Offset: 0x001A5340
	[PunRPC]
	private void Explode()
	{
		if (!this._exploded)
		{
			this._exploded = true;
			MasterAudio.PlaySound3DAtVector3AndForget("EFExplosion", base.transform.position, 1f, null, 0f, null);
			ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.NETWORK_MISSILE_EXPLOSION, base.transform.position, Quaternion.LookRotation(Vector3.up), -1);
			if (base.gameObject != null)
			{
				if (MultiplayerGameController.instance.IsNetWorkedGame())
				{
					if (this._photonView != null && this._photonView.isMine)
					{
						PhotonNetwork.Destroy(base.gameObject);
					}
				}
				else
				{
					UnityEngine.Object.Destroy(base.gameObject);
				}
			}
		}
	}

	// Token: 0x06005CBB RID: 23739 RVA: 0x001A7208 File Offset: 0x001A5408
	private void OnTriggerEnter(Collider other)
	{
		if (other.tag.Contains("Player"))
		{
			this._dragon = other.GetComponent<DragonCharacterController>();
			this._pP = IGameController.IGCInstance.GetProxyPlayer(this._dragon);
			if (this._dragon != null && this._pP != null && MultiplayerGameController.instance != null)
			{
				if (MultiplayerGameController.instance.IsNetWorkedGame())
				{
					if (this._pP.GetDragon() == IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon())
					{
						if (GUIMultiplayerMessages.instance != null && !this._dragon.IsBot)
						{
							GUIMultiplayerMessages.instance.ShowBadNotification(this._tid_key);
						}
						MultiplayerGameController.instance.SlowPlayer(this._pP, this._timeToStop);
						this._photonView.RPC("Explode", PhotonTargets.All, null);
					}
				}
				else
				{
					if (GUIMultiplayerMessages.instance != null && !this._dragon.IsBot)
					{
						GUIMultiplayerMessages.instance.ShowBadNotification(this._tid_key);
					}
					MultiplayerGameController.instance.SlowPlayer(this._pP, this._timeToStop);
					this.Explode();
				}
			}
		}
	}

	// Token: 0x04004D6A RID: 19818
	private bool _exploded;

	// Token: 0x04004D6B RID: 19819
	private string _tid_key = "tid_struck_by_spikeball";

	// Token: 0x04004D6C RID: 19820
	private float _timeToStop = 1.5f;

	// Token: 0x04004D6D RID: 19821
	private ProxyPlayer _pP;

	// Token: 0x04004D6E RID: 19822
	private DragonCharacterController _dragon;

	// Token: 0x04004D6F RID: 19823
	private PhotonView _photonView;
}
