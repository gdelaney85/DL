using System;
using DarkTonic.MasterAudio;
using UnityEngine;

// Token: 0x02000C11 RID: 3089
public class NetworkMissile : NetworkAttackObject
{
	// Token: 0x06005C97 RID: 23703 RVA: 0x001A5F54 File Offset: 0x001A4154
	private void Start()
	{
		MasterAudio.PlaySound3DAtVector3AndForget("MPBoosterMissileLaunch", base.transform.position, 1f, null, 0f, null);
	}

	// Token: 0x06005C98 RID: 23704 RVA: 0x001A5F8C File Offset: 0x001A418C
	private void Update()
	{
		if (this.totalTime > 0f)
		{
			this.currentTime += Time.deltaTime;
			float num = this.currentTime / this.totalTime;
			if (this._target != null && this._target.IsValidDragon())
			{
				this.endPosition = this._target.GetDragon().transform.position;
			}
			Vector3 vector = Vector3.Lerp(this.startPosition, this.endPosition, num) + Mathf.Sin(3.1415927f * num) * Vector3.up * 10f;
			base.transform.LookAt(vector, Vector3.up);
			base.transform.rotation = base.transform.rotation * Quaternion.Euler(90f, 0f, 0f);
			base.transform.position = vector;
			if (num > 1f)
			{
				ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.NETWORK_MISSILE_EXPLOSION, base.transform.position, Quaternion.LookRotation(Vector3.up), -1);
				if (this._target != null && this._target.IsValidDragon())
				{
					if (this._target.GetDragon().PowerUpDragonController.IsShielded)
					{
						this._target.GetDragon().PowerUpDragonController.DisableShieldPowerUp();
					}
					else if (MultiplayerGameController.instance != null)
					{
						MultiplayerGameController.instance.SlowPlayer(this._target, this._timeToStop);
					}
					if (this._target == IGameController.IGCInstance.PlayerControllerProxyRef)
					{
						GUIMultiplayerMessages.instance.ShowBadNotification(this._tid_key);
						MultiplayerGameController.instance.Hit("Missile");
					}
					if (this._target == IGameController.IGCInstance.PlayerControllerProxyRef)
					{
						GUIMultiplayerMessages.instance.HideAttackWarning(this);
					}
				}
				MasterAudio.PlaySound3DAtVector3AndForget("MPBoosterMissileExplosion", base.transform.position, 1f, null, 0f, null);
				UnityEngine.Object.Destroy(base.gameObject);
			}
		}
	}

	// Token: 0x06005C99 RID: 23705 RVA: 0x001A61B0 File Offset: 0x001A43B0
	public void Configure(Vector3 position, ProxyPlayer target, double serverTime)
	{
		this._target = target;
		Vector3 position2 = this._target.GetDragon().transform.position;
		Transform transform = base.transform;
		this.startPosition = position;
		transform.position = position;
		this.endPosition = position2;
		this.currentTime = 0f;
		this.totalTime = ((!MultiplayerGameController.instance.IsNetWorkedGame()) ? ((float)serverTime) : ((float)(serverTime - PhotonNetwork.time)));
		base.transform.LookAt(position2, Vector3.up);
		base.transform.rotation = base.transform.rotation * Quaternion.Euler(90f, 0f, 0f);
		if (this._target == IGameController.IGCInstance.PlayerControllerProxyRef)
		{
			GUIMultiplayerMessages.instance.ShowAttackWarning(this);
		}
	}

	// Token: 0x06005C9A RID: 23706 RVA: 0x001A6288 File Offset: 0x001A4488
	public override string GetIconName()
	{
		return "ic-nb-misile";
	}

	// Token: 0x04004D3D RID: 19773
	private Vector3 startPosition;

	// Token: 0x04004D3E RID: 19774
	private Vector3 endPosition;

	// Token: 0x04004D3F RID: 19775
	private float currentTime;

	// Token: 0x04004D40 RID: 19776
	private float totalTime;

	// Token: 0x04004D41 RID: 19777
	private ProxyPlayer _target;

	// Token: 0x04004D42 RID: 19778
	private string _tid_key = "tid_struck_by_missile";

	// Token: 0x04004D43 RID: 19779
	private float _timeToStop = 1.5f;
}
