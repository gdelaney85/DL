using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000A47 RID: 2631
public class SafePositionDragon : MonoBehaviour
{
	// Token: 0x170008ED RID: 2285
	// (get) Token: 0x06004D9D RID: 19869 RVA: 0x0015CC54 File Offset: 0x0015AE54
	// (set) Token: 0x06004D9C RID: 19868 RVA: 0x0015CC48 File Offset: 0x0015AE48
	public bool IsInWater { get; set; }

	// Token: 0x06004D9E RID: 19870 RVA: 0x0015CC5C File Offset: 0x0015AE5C
	private void Start()
	{
		this._dcc = base.GetComponent<DragonCharacterController>();
		if (this._dcc == null)
		{
			UnityEngine.Object.Destroy(this);
			return;
		}
		GameObject gameObject = GameObject.Find("SpawnPlayer");
		if (gameObject)
		{
			this._safePosition = gameObject.transform.position;
			this._safeRotation = GameObject.Find("SpawnPlayer").transform.rotation;
		}
		if (IGameController.IGCInstance && IGameController.IGCInstance.RestartController.LastSafePosition != Vector3.zero)
		{
			this._safePosition = IGameController.IGCInstance.RestartController.LastSafePosition;
			this._safeRotation = IGameController.IGCInstance.RestartController.LastSafeRotation;
		}
	}

	// Token: 0x06004D9F RID: 19871 RVA: 0x0015CD28 File Offset: 0x0015AF28
	public void ClearUnsafeZones()
	{
		this._unsafeZones.Clear();
	}

	// Token: 0x06004DA0 RID: 19872 RVA: 0x0015CD38 File Offset: 0x0015AF38
	public void AddUnsafeZone(UnSafeZone zone)
	{
		if (!this._unsafeZones.Contains(zone))
		{
			this._unsafeZones.Add(zone);
		}
	}

	// Token: 0x06004DA1 RID: 19873 RVA: 0x0015CD58 File Offset: 0x0015AF58
	public void AddSafeZone(SafeZoneOverride zone)
	{
		if (!this._safeZone.Contains(zone))
		{
			this._safeZone.Add(zone);
		}
	}

	// Token: 0x06004DA2 RID: 19874 RVA: 0x0015CD78 File Offset: 0x0015AF78
	public bool DragonIsInsideSafeZone(bool checkBoundingBox)
	{
		for (int i = 0; i < this._unsafeZones.Count; i++)
		{
			if (this._unsafeZones[i].DragonIsInside || (checkBoundingBox && this._unsafeZones[i].GetComponent<Collider>().bounds.Contains(base.transform.position)))
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x06004DA3 RID: 19875 RVA: 0x0015CDF0 File Offset: 0x0015AFF0
	private void Update()
	{
		if (this._dcc != null && PhysicsHelper.IsCollisionTerrain(this._dcc.transform, 0f) && !PhysicsHelper.IsCollisionWater(this._dcc.transform, 1f))
		{
			this._deltaTimeRespawnPlayer += Time.deltaTime;
			if (this._deltaTimeRespawnPlayer >= 1f && this.DragonIsInsideSafeZone(false) && !IGameController.IGCInstance.RestartController.ForceZoneUnsafeBySecretRoom)
			{
				this._safeRotation = this._dcc.transform.rotation;
				this._safePosition = this._dcc.transform.position;
				this._deltaTimeRespawnPlayer = 0f;
			}
		}
	}

	// Token: 0x06004DA4 RID: 19876 RVA: 0x0015CEBC File Offset: 0x0015B0BC
	public void RestorePositionDead(Vector3 positionRestored, Quaternion rotationRestored)
	{
		this._safeRotation = rotationRestored;
		this._safePosition = positionRestored;
	}

	// Token: 0x06004DA5 RID: 19877 RVA: 0x0015CECC File Offset: 0x0015B0CC
	public bool GetMinDistanceSafepositions(ref Vector3 position)
	{
		float num = 1E+10f;
		bool result = false;
		for (int i = 0; i < this._safeZone.Count; i++)
		{
			float num2 = Vector3.Distance(base.transform.position, this._safeZone[i].transform.position);
			if (num2 < num)
			{
				num = num2;
				result = true;
				position = this._safeZone[i].transform.position;
			}
		}
		return result;
	}

	// Token: 0x06004DA6 RID: 19878 RVA: 0x0015CF4C File Offset: 0x0015B14C
	public Vector3 GetSafePosition()
	{
		return this._safePosition;
	}

	// Token: 0x06004DA7 RID: 19879 RVA: 0x0015CF54 File Offset: 0x0015B154
	public Quaternion GetSafeRotation()
	{
		return this._safeRotation;
	}

	// Token: 0x04003CE4 RID: 15588
	private const float kMaxTimeRespawnPlayer = 1f;

	// Token: 0x04003CE5 RID: 15589
	private DragonCharacterController _dcc;

	// Token: 0x04003CE6 RID: 15590
	private Vector3 _safePosition = Vector3.zero;

	// Token: 0x04003CE7 RID: 15591
	private Quaternion _safeRotation = Quaternion.identity;

	// Token: 0x04003CE8 RID: 15592
	private List<UnSafeZone> _unsafeZones = new List<UnSafeZone>();

	// Token: 0x04003CE9 RID: 15593
	private List<SafeZoneOverride> _safeZone = new List<SafeZoneOverride>();

	// Token: 0x04003CEA RID: 15594
	private float _deltaTimeRespawnPlayer;
}
