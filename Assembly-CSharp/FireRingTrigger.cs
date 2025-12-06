using System;
using UnityEngine;

// Token: 0x02000B82 RID: 2946
public class FireRingTrigger : MonoBehaviour
{
	// Token: 0x060058F7 RID: 22775 RVA: 0x0019444C File Offset: 0x0019264C
	private void Start()
	{
		this._fR = base.GetComponentInParent<FireRing>();
		this._damageZone = this._fR.DamageZone;
		this._dummyOutside = this._fR.transform.FindChild("DummyFireRing").FindChild("CubeOutside").gameObject;
	}

	// Token: 0x060058F8 RID: 22776 RVA: 0x001944A0 File Offset: 0x001926A0
	private bool IsInsideZoneInHeight()
	{
		float num = IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().transform.position.y - this._dummyOutside.transform.position.y;
		bool result;
		if (num > 0f)
		{
			result = (Mathf.Abs(num) < 0.2f);
		}
		else
		{
			result = (Mathf.Abs(num) < 1f);
		}
		return result;
	}

	// Token: 0x060058F9 RID: 22777 RVA: 0x00194518 File Offset: 0x00192718
	private bool IsInsideZoneInPlaneXZ()
	{
		float num = Vector3.Distance(this._fR.transform.position, this._dummyOutside.transform.position - this._dummyOutside.transform.forward * this._damageZone);
		float num2 = Vector3.Distance(this._fR.transform.position, this._dummyOutside.transform.position);
		float num3 = Vector3.Distance(this._fR.transform.position, IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().transform.position);
		return num3 >= num && num3 <= num2;
	}

	// Token: 0x060058FA RID: 22778 RVA: 0x001945D4 File Offset: 0x001927D4
	private void Update()
	{
		if (this._isInsideDamage && this.IsInsideZoneInHeight() && this.IsInsideZoneInPlaneXZ())
		{
			DragonCharacterController dragon = IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon();
			if (!dragon.GetLifePlayer().Dead && !IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().GetCollisionController().IsInmune)
			{
				Vector3 position = base.transform.position;
				position.y = dragon.transform.position.y;
				(dragon.transform.position - position).x = 0f;
				dragon.GetCollisionController().HitByTrap(dragon.transform.position - this._fR.transform.position, this.Damage, "FireRingTrigger", false, null);
			}
		}
	}

	// Token: 0x060058FB RID: 22779 RVA: 0x001946C0 File Offset: 0x001928C0
	private void OnTriggerEnter(Collider other)
	{
		if (other.gameObject == IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().gameObject && this._fR.Phase == FireRing.PhaseRing.THROWING)
		{
			this._isInsideDamage = true;
		}
	}

	// Token: 0x060058FC RID: 22780 RVA: 0x0019470C File Offset: 0x0019290C
	private void OnTriggerExit(Collider other)
	{
		if (other.gameObject == IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().gameObject)
		{
			this._isInsideDamage = false;
		}
	}

	// Token: 0x04004A2C RID: 18988
	private const float kThresholdUp = 0.2f;

	// Token: 0x04004A2D RID: 18989
	private const float kThresholdDown = 1f;

	// Token: 0x04004A2E RID: 18990
	public int Damage = 20;

	// Token: 0x04004A2F RID: 18991
	private bool _isInsideDamage;

	// Token: 0x04004A30 RID: 18992
	private FireRing _fR;

	// Token: 0x04004A31 RID: 18993
	private float _damageZone = 1f;

	// Token: 0x04004A32 RID: 18994
	private GameObject _dummyOutside;
}
