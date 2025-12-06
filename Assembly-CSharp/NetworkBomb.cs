using System;
using System.Collections.Generic;
using DarkTonic.MasterAudio;
using UnityEngine;

// Token: 0x02000BFD RID: 3069
public class NetworkBomb : MonoBehaviour
{
	// Token: 0x06005C07 RID: 23559 RVA: 0x001A26EC File Offset: 0x001A08EC
	private void Start()
	{
		this._photonView = base.GetComponent<PhotonView>();
		this._initialPosition = base.transform.position;
		this._targetsHit = new List<ProxyPlayer>();
		MasterAudio.PlaySound3DAtVector3("MPBoosterBomb", base.transform.position, 1f, null, 0f, null);
	}

	// Token: 0x06005C08 RID: 23560 RVA: 0x001A274C File Offset: 0x001A094C
	private void Update()
	{
		this._explodeCounter += Time.deltaTime;
		if (!this._exploded)
		{
			this.BombRender.material.SetFloat("_MMultiplier", Mathf.Lerp(0f, 5f, this._explodeCounter / 3f));
			float max = this._explodeCounter / 7f;
			base.transform.position = Vector3.Lerp(this._initialPosition, this._initialPosition + new Vector3(UnityEngine.Random.Range(0f, max), UnityEngine.Random.Range(0f, max), UnityEngine.Random.Range(0f, max)), this._explodeCounter / 3f);
		}
		if (this._explodeCounter > 3f && this._explodeCounter < 4f)
		{
			if (!this._exploded)
			{
				MasterAudio.PlaySound3DAtVector3("MPBoosterMissileExplosion", base.transform.position, 1f, null, 0f, null);
				this.BombGameObject.gameObject.SetActive(false);
				ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.NETWORK_BOMB_EXPLOSION_BIG, base.transform.position, base.transform.rotation, -1);
				this._exploded = true;
			}
			for (int i = 0; i < IGameController.IGCInstance.ProxyPlayers.Count; i++)
			{
				ProxyPlayer proxyPlayer = IGameController.IGCInstance.ProxyPlayers[i];
				if (MultiplayerGameController.instance.IsNetWorkedGame())
				{
					if (proxyPlayer != null && proxyPlayer.IsValidDragon() && !proxyPlayer.GetDragon().GetInputController().IsSlowed() && !this._targetsHit.Contains(proxyPlayer) && proxyPlayer.GetDragon().DragonPhotonView.isMine && Vector3.Distance(base.transform.position, proxyPlayer.GetDragon().transform.position) < this._explosionRadius)
					{
						if (!proxyPlayer.GetDragon().IsBot)
						{
							GUIMultiplayerMessages.instance.ShowBadNotification(this._tid_key);
						}
						MultiplayerGameController.instance.SlowPlayer(proxyPlayer, this._timeToStop);
						this._targetsHit.Add(proxyPlayer);
					}
				}
				else if (proxyPlayer != null && proxyPlayer.IsValidDragon() && !proxyPlayer.GetDragon().GetInputController().IsSlowed() && !this._targetsHit.Contains(proxyPlayer) && Vector3.Distance(base.transform.position, proxyPlayer.GetDragon().transform.position) < this._explosionRadius)
				{
					if (!proxyPlayer.GetDragon().IsBot)
					{
						GUIMultiplayerMessages.instance.ShowBadNotification(this._tid_key);
					}
					MultiplayerGameController.instance.SlowPlayer(proxyPlayer, this._timeToStop);
					this._targetsHit.Add(proxyPlayer);
				}
			}
		}
		else if (this._explodeCounter > 4f)
		{
			if (MultiplayerGameController.instance.IsNetWorkedGame())
			{
				if (this._photonView.isMine)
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

	// Token: 0x04004C9C RID: 19612
	private const float kExplodeTime = 3f;

	// Token: 0x04004C9D RID: 19613
	private const float kExplosionTime = 1f;

	// Token: 0x04004C9E RID: 19614
	private const float kShakeMult = 7f;

	// Token: 0x04004C9F RID: 19615
	public GameObject BombGameObject;

	// Token: 0x04004CA0 RID: 19616
	public MeshRenderer BombRender;

	// Token: 0x04004CA1 RID: 19617
	private float _explosionRadius = 12f;

	// Token: 0x04004CA2 RID: 19618
	private float _explodeCounter;

	// Token: 0x04004CA3 RID: 19619
	private Vector3 _initialPosition;

	// Token: 0x04004CA4 RID: 19620
	private bool _exploded;

	// Token: 0x04004CA5 RID: 19621
	private List<ProxyPlayer> _targetsHit;

	// Token: 0x04004CA6 RID: 19622
	private string _tid_key = "tid_struck_by_bomb";

	// Token: 0x04004CA7 RID: 19623
	private float _timeToStop = 2f;

	// Token: 0x04004CA8 RID: 19624
	private PhotonView _photonView;
}
