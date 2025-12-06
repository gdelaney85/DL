using System;
using System.Collections.Generic;
using DarkTonic.MasterAudio;
using UnityEngine;

// Token: 0x02000C19 RID: 3097
public class NetworkThunder : NetworkAttackObject
{
	// Token: 0x06005CBD RID: 23741 RVA: 0x001A7374 File Offset: 0x001A5574
	private void Update()
	{
		if (this._totalTime > 0f)
		{
			this._currentTime += Time.deltaTime;
			float num = this._currentTime / this._totalTime;
			Vector3 vector = Vector3.Lerp(this._startPosition, this._endPosition, num);
			base.transform.LookAt(vector, Vector3.up);
			base.transform.rotation = base.transform.rotation * Quaternion.Euler(90f, 0f, 0f);
			base.transform.position = vector;
			if (num > 1f)
			{
				for (int i = 0; i < this._targets.Count; i++)
				{
					ProxyPlayer proxyPlayer = this._targets[i];
					if (proxyPlayer != null && proxyPlayer.IsValidDragon())
					{
						ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.NETWORK_STORM, proxyPlayer.GetDragon().transform.position, Quaternion.identity, -1);
						if (proxyPlayer.GetDragon().PowerUpDragonController.IsShielded)
						{
							proxyPlayer.GetDragon().PowerUpDragonController.DisableShieldPowerUp();
						}
						else
						{
							MultiplayerGameController.instance.SlowPlayer(proxyPlayer, this._timeToStop);
						}
						if (proxyPlayer == IGameController.IGCInstance.PlayerControllerProxyRef)
						{
							GUIMultiplayerMessages.instance.ShowBadNotification(this._tid_key);
							MultiplayerGameController.instance.Hit("Storm");
						}
					}
				}
				if (this._targets.Contains(IGameController.IGCInstance.PlayerControllerProxyRef))
				{
					GUIMultiplayerMessages.instance.HideAttackWarning(this);
				}
				MasterAudio.PlaySoundAndForget("MPBoosterStorm", 1f, null, 0f, null);
				UnityEngine.Object.Destroy(base.gameObject);
			}
		}
	}

	// Token: 0x06005CBE RID: 23742 RVA: 0x001A7534 File Offset: 0x001A5734
	public void Configure(Vector3 position, List<ProxyPlayer> targetsdest, double serverTime)
	{
		this._targets = targetsdest;
		Transform transform = base.transform;
		this._startPosition = position;
		transform.position = position;
		this._endPosition = this._startPosition + Vector3.up * 20f;
		this._currentTime = 0f;
		this._totalTime = ((!MultiplayerGameController.instance.IsNetWorkedGame()) ? ((float)serverTime) : ((float)(serverTime - PhotonNetwork.time)));
		base.transform.LookAt(this._endPosition, Vector3.up);
		base.transform.rotation = base.transform.rotation * Quaternion.Euler(90f, 0f, 0f);
		if (this._targets.Contains(IGameController.IGCInstance.PlayerControllerProxyRef))
		{
			GUIMultiplayerMessages.instance.ShowAttackWarning(this);
		}
	}

	// Token: 0x06005CBF RID: 23743 RVA: 0x001A7618 File Offset: 0x001A5818
	public override string GetIconName()
	{
		return "ic-nb-storm";
	}

	// Token: 0x04004D70 RID: 19824
	private Vector3 _startPosition;

	// Token: 0x04004D71 RID: 19825
	private Vector3 _endPosition;

	// Token: 0x04004D72 RID: 19826
	private float _currentTime;

	// Token: 0x04004D73 RID: 19827
	private float _totalTime;

	// Token: 0x04004D74 RID: 19828
	private List<ProxyPlayer> _targets;

	// Token: 0x04004D75 RID: 19829
	private string _tid_key = "tid_struck_by_lightning";

	// Token: 0x04004D76 RID: 19830
	private float _timeToStop = 1.5f;
}
