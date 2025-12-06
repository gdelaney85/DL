using System;
using UnityEngine;

// Token: 0x020008D7 RID: 2263
public class MagnetBehavior : MonoBehaviour
{
	// Token: 0x06003FCD RID: 16333 RVA: 0x00112470 File Offset: 0x00110670
	private void OnTriggerEnter(Collider other)
	{
		if (other.CompareTag("Player") && IGameController.IGCInstance != null)
		{
			ProxyPlayer proxyPlayer = IGameController.IGCInstance.GetProxyPlayer(other.GetComponent<DragonCharacterController>());
			this._playerAffected = proxyPlayer;
			this._playerAffected.GetDragon().DragonMovementController.AddMagnet(this);
			this._isAffectingPlayer = true;
		}
	}

	// Token: 0x06003FCE RID: 16334 RVA: 0x001124D4 File Offset: 0x001106D4
	private void OnTriggerExit(Collider other)
	{
		if (other.CompareTag("Player") && IGameController.IGCInstance != null)
		{
			other.GetComponent<DragonCharacterController>().DragonMovementController.RemoveMagnet(this);
			this._isAffectingPlayer = false;
			this._playerAffected = null;
		}
	}

	// Token: 0x06003FCF RID: 16335 RVA: 0x00112520 File Offset: 0x00110720
	private void OnDisable()
	{
		if (this._isAffectingPlayer && this._playerAffected != null)
		{
			this._playerAffected.GetDragon().DragonMovementController.RemoveMagnet(this);
		}
	}

	// Token: 0x0400323D RID: 12861
	[HideInInspector]
	public float MagnetForce = 6f;

	// Token: 0x0400323E RID: 12862
	public float MagnetRadius;

	// Token: 0x0400323F RID: 12863
	public bool EffectGround;

	// Token: 0x04003240 RID: 12864
	public bool EffectAirDown;

	// Token: 0x04003241 RID: 12865
	public bool EffectAirUp;

	// Token: 0x04003242 RID: 12866
	public bool DisableJoystickAlways;

	// Token: 0x04003243 RID: 12867
	private bool _isAffectingPlayer;

	// Token: 0x04003244 RID: 12868
	private ProxyPlayer _playerAffected;
}
