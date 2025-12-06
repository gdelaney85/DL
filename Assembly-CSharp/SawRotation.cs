using System;
using System.Collections;
using UnityEngine;

// Token: 0x02000C8D RID: 3213
public class SawRotation : MonoBehaviour
{
	// Token: 0x06005FA2 RID: 24482 RVA: 0x001BA5AC File Offset: 0x001B87AC
	private void Start()
	{
		this._endPoint = this.EndPoint.position;
		this._deltaHeight = this._endPoint.y - base.transform.position.y;
		base.StartCoroutine(this.startMovement());
	}

	// Token: 0x06005FA3 RID: 24483 RVA: 0x001BA5FC File Offset: 0x001B87FC
	private IEnumerator startMovement()
	{
		yield return new WaitForSeconds(this.MaxTimeWaiting);
		this._phaseMovement = SawRotation.PhaseMovement.Appear;
		this.sign = 1;
		yield break;
	}

	// Token: 0x06005FA4 RID: 24484 RVA: 0x001BA618 File Offset: 0x001B8818
	private void AppearMovement()
	{
		this._delta += Time.deltaTime;
		base.transform.position += Vector3.up * Time.deltaTime * this._deltaHeight * (float)this.sign / this.MaxTimeAppearing;
		if (this._delta >= this.MaxTimeWaiting)
		{
			this._delta = 0f;
			this._startPoint = base.transform.position;
			this._phaseMovement = (this._phaseMovement + 1) % (SawRotation.PhaseMovement)4;
			if (this._phaseMovement == SawRotation.PhaseMovement.Waiting)
			{
				base.StartCoroutine(this.startMovement());
			}
		}
	}

	// Token: 0x06005FA5 RID: 24485 RVA: 0x001BA6D4 File Offset: 0x001B88D4
	private void Move()
	{
		this._delta += Time.deltaTime;
		if (this._delta >= this.MaxTimeArriveEnd / 2f)
		{
			if (this.sign == -1)
			{
				this._phaseMovement = SawRotation.PhaseMovement.Desappear;
				this._delta = 0f;
				base.transform.position = this._startPoint;
			}
			else
			{
				this.sign = -1;
				this._delta = 0f;
				base.transform.position = this._endPoint;
			}
		}
		else if (this.sign > 0)
		{
			base.transform.position = Vector3.Lerp(this._startPoint, this._endPoint, this._delta / (this.MaxTimeArriveEnd * 0.5f));
		}
		else
		{
			base.transform.position = Vector3.Lerp(this._endPoint, this._startPoint, this._delta / (this.MaxTimeArriveEnd * 0.5f));
		}
	}

	// Token: 0x06005FA6 RID: 24486 RVA: 0x001BA7D8 File Offset: 0x001B89D8
	private void Update()
	{
		base.transform.Rotate(Vector3.forward * 360f * Time.deltaTime * (float)this.sign * this.VelocityRotation);
		switch (this._phaseMovement)
		{
		case SawRotation.PhaseMovement.Appear:
		case SawRotation.PhaseMovement.Desappear:
			this.AppearMovement();
			break;
		case SawRotation.PhaseMovement.Movement:
			this.Move();
			break;
		}
	}

	// Token: 0x06005FA7 RID: 24487 RVA: 0x001BA858 File Offset: 0x001B8A58
	private void OnTriggerEnter(Collider other)
	{
		if (other.tag == "Player")
		{
			Vector3 vector = base.transform.InverseTransformPoint(other.transform.position);
			Debug.LogWarning(vector);
			other.GetComponent<DragonCharacterController>().GetCollisionController().HitByTrap(Mathf.Sign(vector.z) * base.transform.forward, this.damage, "SawRotation", false, null);
		}
		else if (other.tag == "Enemy" && other.GetComponent<IEnemy>())
		{
			other.GetComponent<IEnemy>().InstantDeath();
		}
	}

	// Token: 0x0400509B RID: 20635
	public float MaxTimeArriveEnd = 2f;

	// Token: 0x0400509C RID: 20636
	public float MaxTimeWaiting = 1f;

	// Token: 0x0400509D RID: 20637
	public float MaxTimeAppearing = 1f;

	// Token: 0x0400509E RID: 20638
	public float VelocityRotation = 1f;

	// Token: 0x0400509F RID: 20639
	public Transform EndPoint;

	// Token: 0x040050A0 RID: 20640
	private Vector3 _startPoint;

	// Token: 0x040050A1 RID: 20641
	private Vector3 _endPoint;

	// Token: 0x040050A2 RID: 20642
	private float _delta;

	// Token: 0x040050A3 RID: 20643
	private float _deltaHeight;

	// Token: 0x040050A4 RID: 20644
	public int damage = 10;

	// Token: 0x040050A5 RID: 20645
	private SawRotation.PhaseMovement _phaseMovement;

	// Token: 0x040050A6 RID: 20646
	private int sign = 1;

	// Token: 0x02000C8E RID: 3214
	private enum PhaseMovement
	{
		// Token: 0x040050A8 RID: 20648
		Waiting,
		// Token: 0x040050A9 RID: 20649
		Appear,
		// Token: 0x040050AA RID: 20650
		Movement,
		// Token: 0x040050AB RID: 20651
		Desappear
	}
}
