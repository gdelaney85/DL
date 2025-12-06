using System;
using System.Collections;
using UnityEngine;

// Token: 0x02000B7E RID: 2942
public class ExplosiveBox : Box
{
	// Token: 0x060058E1 RID: 22753 RVA: 0x00193BB4 File Offset: 0x00191DB4
	protected override void OnHit()
	{
		base.Init();
		if (!this._hit)
		{
			this._hit = true;
			this._timeCounter = 0f;
			this.SetTNTBoxState(ExplosiveBox.TNTState.ActiveCold);
			iTween.ShakePosition(this.Box.gameObject, iTween.Hash(new object[]
			{
				"amount",
				this.vectorOffsetRebount,
				"time",
				this.timeExplosion
			}));
		}
	}

	// Token: 0x060058E2 RID: 22754 RVA: 0x00193C34 File Offset: 0x00191E34
	private void Start()
	{
		this._hit = false;
		this.IdBox = global::Box.TypeBox.Explosive;
		this._currentState = ExplosiveBox.TNTState.Stable;
	}

	// Token: 0x060058E3 RID: 22755 RVA: 0x00193C4C File Offset: 0x00191E4C
	private void Update()
	{
		if (this._hit)
		{
			this._timeCounter += Time.deltaTime;
			if (this._currentState == ExplosiveBox.TNTState.ActiveCold && this._timeCounter >= this.timeExplosion * 0.33f)
			{
				this.SetTNTBoxState(ExplosiveBox.TNTState.ActiveWarm);
			}
			else if (this._currentState == ExplosiveBox.TNTState.ActiveWarm && this._timeCounter >= this.timeExplosion * 0.66f)
			{
				this.SetTNTBoxState(ExplosiveBox.TNTState.ActiveHot);
			}
			else if (!this._exploded && this._currentState == ExplosiveBox.TNTState.ActiveHot && this._timeCounter >= this.timeExplosion)
			{
				this.OnExplosion();
			}
		}
	}

	// Token: 0x060058E4 RID: 22756 RVA: 0x00193D04 File Offset: 0x00191F04
	public void SetTNTBoxState(ExplosiveBox.TNTState state)
	{
		if (this._currentState < state)
		{
			if (state != ExplosiveBox.TNTState.Stable)
			{
				this._hit = true;
			}
			if (state == ExplosiveBox.TNTState.ActiveCold)
			{
				this._timeCounter = 0f;
			}
			if (state == ExplosiveBox.TNTState.ActiveWarm)
			{
				this._timeCounter = this.timeExplosion * 0.33f;
			}
			if (state == ExplosiveBox.TNTState.ActiveHot)
			{
				this._timeCounter = this.timeExplosion * 0.66f;
			}
			this._currentState = state;
			this.Box.material = this.GetTNTMaterialForState(state);
		}
	}

	// Token: 0x060058E5 RID: 22757 RVA: 0x00193D88 File Offset: 0x00191F88
	private Material GetTNTMaterialForState(ExplosiveBox.TNTState state)
	{
		if (state == ExplosiveBox.TNTState.Stable)
		{
			return this.TNTMaterial;
		}
		if (state == ExplosiveBox.TNTState.ActiveCold)
		{
			return this.TNTMaterial3;
		}
		if (state == ExplosiveBox.TNTState.ActiveWarm)
		{
			return this.TNTMaterial2;
		}
		if (state == ExplosiveBox.TNTState.ActiveHot)
		{
			return this.TNTMaterial1;
		}
		return null;
	}

	// Token: 0x060058E6 RID: 22758 RVA: 0x00193DD0 File Offset: 0x00191FD0
	protected override void OnFinishActionMovementBox()
	{
	}

	// Token: 0x060058E7 RID: 22759 RVA: 0x00193DD4 File Offset: 0x00191FD4
	public void OnExplosion()
	{
		this._exploded = true;
		float t = this.ActivateExplotionsBoxes();
		this.Box.enabled = false;
		UnityEngine.Object.Destroy(base.transform.parent.gameObject, t);
	}

	// Token: 0x060058E8 RID: 22760 RVA: 0x00193E14 File Offset: 0x00192014
	private IEnumerator OnHitInBox(Box box)
	{
		yield return new WaitForSeconds(0.05f);
		if (box.IdBox == global::Box.TypeBox.Explosive)
		{
			box.GetComponent<ExplosiveBox>().SetTNTBoxState(ExplosiveBox.TNTState.ActiveHot);
		}
		else
		{
			box.OnHitPlayer(true);
		}
		if (box.IdBox == global::Box.TypeBox.Dynamic)
		{
			UnityEngine.Object.Instantiate(Resources.Load("Particle box explosion"), box.transform.parent.position, Quaternion.identity);
		}
		yield break;
	}

	// Token: 0x060058E9 RID: 22761 RVA: 0x00193E38 File Offset: 0x00192038
	private float ActivateExplotionsBoxes()
	{
		float num = 0f;
		Box[] array = UnityEngine.Object.FindObjectsOfType<Box>();
		UnityEngine.Object.Instantiate(Resources.Load("Particle box explosion"), base.transform.parent.position, Quaternion.identity);
		for (int i = 0; i < array.Length; i++)
		{
			float num2 = Vector3.SqrMagnitude(array[i].transform.position - base.transform.parent.position);
			if (num2 < this.DistanceExplosion * this.DistanceExplosion && array[i].IdBox != global::Box.TypeBox.Blocked)
			{
				base.StartCoroutine(this.OnHitInBox(array[i]));
				num += 0.05f;
			}
		}
		GameObject gameObject = IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().gameObject;
		float num3 = Vector3.SqrMagnitude(gameObject.transform.position - base.transform.parent.position);
		if (num3 < this.DistanceExplosion * this.DistanceExplosion)
		{
			gameObject.GetComponent<DragonCollisionController>().HitByTrap(Vector3.zero, 5, "ExplosiveBox", false, null);
			num += 0.05f;
		}
		GameObject[] array2 = GameObject.FindGameObjectsWithTag("Enemy");
		for (int j = 0; j < array2.Length; j++)
		{
			float num4 = Vector3.SqrMagnitude(array2[j].transform.position - base.transform.parent.position);
			if (!array2[j].GetComponent<Rigidbody>() || num4 < this.DistanceExplosion * this.DistanceExplosion)
			{
			}
		}
		return num;
	}

	// Token: 0x060058EA RID: 22762 RVA: 0x00193FD8 File Offset: 0x001921D8
	public override void OnHitPlayer(bool isPhysicAttack = true)
	{
		this.OnHit();
	}

	// Token: 0x060058EB RID: 22763 RVA: 0x00193FE0 File Offset: 0x001921E0
	private void OnTriggerEnter(Collider other)
	{
		if (other.CompareTag("Player") && !this._hit)
		{
			this.OnHit();
		}
	}

	// Token: 0x060058EC RID: 22764 RVA: 0x00194004 File Offset: 0x00192204
	private void OnDrawGizmos()
	{
		Gizmos.DrawWireSphere(base.transform.position, this.DistanceExplosion);
	}

	// Token: 0x04004A07 RID: 18951
	public MeshRenderer Box;

	// Token: 0x04004A08 RID: 18952
	public Material TNTMaterial;

	// Token: 0x04004A09 RID: 18953
	public Material TNTMaterial3;

	// Token: 0x04004A0A RID: 18954
	public Material TNTMaterial2;

	// Token: 0x04004A0B RID: 18955
	public Material TNTMaterial1;

	// Token: 0x04004A0C RID: 18956
	public float timeExplosion = 5f;

	// Token: 0x04004A0D RID: 18957
	public float DistanceExplosion = 4f;

	// Token: 0x04004A0E RID: 18958
	public Vector3 vectorOffsetRebount;

	// Token: 0x04004A0F RID: 18959
	private bool _exploded;

	// Token: 0x04004A10 RID: 18960
	private ExplosiveBox.TNTState _currentState;

	// Token: 0x04004A11 RID: 18961
	private float _timeCounter;

	// Token: 0x02000B7F RID: 2943
	public enum TNTState
	{
		// Token: 0x04004A13 RID: 18963
		Stable,
		// Token: 0x04004A14 RID: 18964
		ActiveCold,
		// Token: 0x04004A15 RID: 18965
		ActiveWarm,
		// Token: 0x04004A16 RID: 18966
		ActiveHot
	}
}
