using System;
using UnityEngine;

// Token: 0x02000A45 RID: 2629
public class ResetPlayer : MonoBehaviour
{
	// Token: 0x06004D96 RID: 19862 RVA: 0x0015C93C File Offset: 0x0015AB3C
	private void Update()
	{
		if (this._lookAt && this._player != null)
		{
			this._deltaTimeToLookAt += Time.deltaTime;
			if (this._deltaTimeToLookAt > 1f)
			{
				this._lookAt = false;
				this._player = null;
				this._deltaTimeToLookAt = 0f;
			}
			else if (this._player == IGameController.IGCInstance.PlayerControllerProxyRef)
			{
				Vector3 forward = this._collisionPoint + Vector3.up * 2f - Camera.main.transform.position;
				Quaternion b = Quaternion.LookRotation(forward);
				Camera.main.transform.rotation = Quaternion.Lerp(Camera.main.transform.rotation, b, 0.1f);
			}
		}
	}

	// Token: 0x06004D97 RID: 19863 RVA: 0x0015CA14 File Offset: 0x0015AC14
	public void ForceTriggerEnter()
	{
		this.OnTriggerEnter(IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().GetComponent<Collider>());
	}

	// Token: 0x06004D98 RID: 19864 RVA: 0x0015CA3C File Offset: 0x0015AC3C
	private void OnTriggerEnter(Collider other)
	{
		bool flag = (other.CompareTag("Player") && other.gameObject == IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().gameObject) || other.CompareTag("PlayerBot");
		if (flag && IGameController.IGCInstance.LevelStarted)
		{
			DragonCharacterController component = other.GetComponent<DragonCharacterController>();
			component.DistanceAcumGlideNoDying = 0f;
			component.GlideAcumNoDying = 0;
			ProxyPlayer proxyPlayer = IGameController.IGCInstance.GetProxyPlayer(component);
			this._collisionPoint = component.transform.position;
			this._player = proxyPlayer;
			this._lookAt = true;
			component.DragonMovementController.ResetSpecialAbilities();
			if (IGameController.IGCInstance.RestartController != null)
			{
				if (IGameController.IGCInstance.IsMicroLevel())
				{
					component.DragonCollisionController.InfiniteInmune(false);
				}
				UIController.Instance.ShowBlockScreen(false);
				IGameController.IGCInstance.RestartController.RestartPlayer(this._player, true, 0);
			}
			component.Dead();
		}
		else if (other.CompareTag("Enemy") && other.GetComponent<IEnemy>() && other.GetComponent<IEnemy>().CanAffectWater)
		{
			other.GetComponent<IEnemy>().InstantDeath();
		}
	}

	// Token: 0x06004D99 RID: 19865 RVA: 0x0015CB88 File Offset: 0x0015AD88
	private void OnDrawGizmos()
	{
		if (this._lookAt && this._player != null && this._deltaTimeToLookAt < 1f && this._player == IGameController.IGCInstance.PlayerControllerProxyRef)
		{
			Gizmos.color = Color.black;
			Gizmos.DrawSphere(this._collisionPoint + Vector3.up * 2f, 1f);
		}
	}

	// Token: 0x04003CDF RID: 15583
	private const float kMaxTimeLookAt = 1f;

	// Token: 0x04003CE0 RID: 15584
	private bool _lookAt;

	// Token: 0x04003CE1 RID: 15585
	private ProxyPlayer _player;

	// Token: 0x04003CE2 RID: 15586
	private float _deltaTimeToLookAt;

	// Token: 0x04003CE3 RID: 15587
	private Vector3 _collisionPoint;
}
