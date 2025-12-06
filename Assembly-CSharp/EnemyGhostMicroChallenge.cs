using System;
using UnityEngine;

// Token: 0x020009E3 RID: 2531
public class EnemyGhostMicroChallenge : MonoBehaviour
{
	// Token: 0x06004AB5 RID: 19125 RVA: 0x0014D56C File Offset: 0x0014B76C
	private void Start()
	{
		UnityEngine.Object.Destroy(UnityEngine.Object.Instantiate(Resources.Load("PFX_CartoonSpawn_dark"), base.transform.position, Quaternion.LookRotation(Vector3.up)), 5f);
		this._myRigidbody = base.GetComponent<Rigidbody>();
		if (UserState.Instance.IsMicroSerieActive())
		{
			float asFloat = GameData.Instance.GetGlobalMicroSeriesByKey("ghost_start_speed").AsFloat;
			float asFloat2 = GameData.Instance.GetGlobalMicroSeriesByKey("ghost_speed_per_level").AsFloat;
			float asFloat3 = GameData.Instance.GetGlobalMicroSeriesByKey("ghost_max_speed").AsFloat;
			this._speed = asFloat + asFloat2 * (float)UserState.Instance.GetCurrentMicroSerie().LevelsCompleted;
			this._speed = Mathf.Min(this._speed, asFloat3);
		}
	}

	// Token: 0x06004AB6 RID: 19126 RVA: 0x0014D630 File Offset: 0x0014B830
	private void FixedUpdate()
	{
		if (IGameController.IGCInstance != null && IGameController.IGCInstance.PlayerControllerProxyRef != null)
		{
			DragonCharacterController dragon = IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon();
			if (dragon != null)
			{
				if (IGameController.IGCInstance.LevelStarted)
				{
					Vector3 forward = dragon.transform.position + Vector3.up - base.transform.position;
					Vector3 position = base.transform.position + forward.normalized * this._speed * Time.deltaTime;
					this._myRigidbody.MovePosition(position);
					this._myRigidbody.MoveRotation(Quaternion.LookRotation(forward));
				}
				if (!IGameController.IGCInstance || IGameController.IGCInstance.LevelEnded || dragon.GetLifePlayer().GetHP() <= 0)
				{
					UnityEngine.Object.Destroy(UnityEngine.Object.Instantiate(Resources.Load("PFX_CartoonSpawn_dark"), base.transform.position, Quaternion.LookRotation(Vector3.up)), 5f);
					UnityEngine.Object.Destroy(base.gameObject);
				}
			}
		}
	}

	// Token: 0x06004AB7 RID: 19127 RVA: 0x0014D760 File Offset: 0x0014B960
	private void OnTriggerEnter(Collider other)
	{
		DragonCharacterController component = other.GetComponent<DragonCharacterController>();
		if (component != null)
		{
			Vector3 hitFrom = component.transform.position - base.transform.position;
			component.DragonCollisionController.HitByTrap(hitFrom, 1000, "FastTrackGhost", false, null);
			component.Dead();
			GUIManager.instance.ShowInfoMessage(true, "tid_hit_by_ghost", Color.red);
			if (CameraController.Instance && CameraController.Instance.IsCameraScroll())
			{
				CameraController.Instance.StopCameraScroll();
			}
		}
	}

	// Token: 0x04003A67 RID: 14951
	private const int kAttackPower = 1000;

	// Token: 0x04003A68 RID: 14952
	private const string FastTrackGhostSource = "FastTrackGhost";

	// Token: 0x04003A69 RID: 14953
	private float _speed = 2.5f;

	// Token: 0x04003A6A RID: 14954
	private Rigidbody _myRigidbody;
}
