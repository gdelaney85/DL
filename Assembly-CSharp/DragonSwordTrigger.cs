using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020009DC RID: 2524
public class DragonSwordTrigger : MonoBehaviour
{
	// Token: 0x06004A86 RID: 19078 RVA: 0x0014C21C File Offset: 0x0014A41C
	private void OnEnable()
	{
		this.m_particleSystems = base.gameObject.GetComponentsInChildren<ParticleSystem>();
		this._distance = 0f;
		this._time = 0f;
		this._sign = 1;
		this._deltaTime = 0f;
		this._maxDistance = 0f;
		this._startPosition = this.parentSword.transform.position;
		this._previousPosition = this._startPosition;
		this.ChooseEnemy();
		this._sign = (int)Mathf.Sign((float)UnityEngine.Random.Range(-10, 10));
		this.InitTrajectory();
		Vector3 localScale = this.mesh.transform.localScale;
		localScale.x = (float)this._sign;
		this.mesh.transform.localScale = localScale;
		this._previousOffset = Vector3.zero;
		this._isEnd = false;
	}

	// Token: 0x06004A87 RID: 19079 RVA: 0x0014C2F4 File Offset: 0x0014A4F4
	private void ChooseEnemy()
	{
		GameObject[] array = GameObject.FindGameObjectsWithTag("Enemy");
		List<GameObject> list = new List<GameObject>();
		for (int i = 0; i < array.Length; i++)
		{
			list.Add(array[i]);
		}
		this._targetEnemy = PrototypeHelper.ChooseEnemy(list, this.parentSword.transform, 75f, 4f, 50f);
		this.InitTrajectory();
	}

	// Token: 0x06004A88 RID: 19080 RVA: 0x0014C35C File Offset: 0x0014A55C
	private void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.tag == "Enemy" && PrototypeHelper.IsEnemy(other.gameObject) && !other.GetComponent<IEnemy>().IsDead() && !this._isEnd)
		{
			base.GetComponent<DragonPirateDeath>().OnFlameEnemy(other);
			this.ChooseEnemy();
		}
		else if (other.tag == "Boxes" && !this._isEnd)
		{
			base.GetComponent<DragonPirateDeath>().OnFlameBoxes(other);
			this._targetEnemy = null;
		}
		else if (other.gameObject.layer == LayerMask.NameToLayer("Ground") && !this._isEnd)
		{
			this._isEnd = true;
			ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.SPAWN, base.transform.position, Quaternion.LookRotation(Vector3.up), -1);
			UnityEngine.Object.Destroy(this.parentSword);
		}
		else
		{
			DestroyableObject component = other.GetComponent<DestroyableObject>();
			if (component)
			{
				base.GetComponent<DragonPirateDeath>().OnIceDestroyableElement(component);
			}
		}
	}

	// Token: 0x06004A89 RID: 19081 RVA: 0x0014C47C File Offset: 0x0014A67C
	private void InitTrajectory()
	{
		this._deltaTime = 0f;
		this._previousOffset = Vector3.zero;
		this._localRight = this.parentSword.transform.right;
		this._startPosition = this.parentSword.transform.position;
		if (this._targetEnemy)
		{
			this._endPosition = this._targetEnemy.transform.position;
			this._endPosition.y = this._startPosition.y;
			this._maxDistance = Vector3.Distance(this._startPosition, this._endPosition);
		}
		else
		{
			this._endPosition = this._startPosition + this.parentSword.transform.forward * 10f;
			this._endPosition.y = this._startPosition.y;
			this._maxDistance = Vector3.Distance(this._startPosition, this._endPosition);
		}
		this._time = this._maxDistance / 20f;
		this._time = Mathf.Max(0f, this._time);
		this._distanceCircular = Mathf.Tan(0.43633232f) * (this._maxDistance / 2f);
	}

	// Token: 0x06004A8A RID: 19082 RVA: 0x0014C5C0 File Offset: 0x0014A7C0
	private void UpdateTrajectory()
	{
		this._deltaTime += Time.deltaTime;
		Vector3 b = (!(this._targetEnemy != null)) ? this._endPosition : this._targetEnemy.transform.position;
		this._previousOffset = ((!this._targetEnemy && this._deltaTime >= this._time) ? this._previousOffset : (Mathf.Sin(3.1415927f * this._deltaTime / this._time) * this._localRight * (float)this._sign * this._distanceCircular));
		Vector3 position = Vector3.Lerp(this._startPosition, b, this._deltaTime / this._time) + this._previousOffset;
		if (this._deltaTime >= this._time)
		{
			position = Time.deltaTime * 20f * this.parentSword.transform.forward + this.parentSword.transform.position;
		}
		position.y = this._startPosition.y;
		this.parentSword.transform.position = position;
	}

	// Token: 0x06004A8B RID: 19083 RVA: 0x0014C708 File Offset: 0x0014A908
	private void Update()
	{
		if (!this._isEnd)
		{
			this.UpdateTrajectory();
			this._distance += Vector3.SqrMagnitude(this.parentSword.transform.position - this._previousPosition);
			Vector3 normalized = (this.parentSword.transform.position - this._previousPosition).normalized;
			this.parentSword.transform.forward = ((normalized.sqrMagnitude != 0f) ? normalized : this.parentSword.transform.forward);
			this._previousPosition = this.parentSword.transform.position;
			if (this._distance >= 15.707964f)
			{
				this._isEnd = true;
				ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.SPAWN, base.transform.position, Quaternion.LookRotation(Vector3.up), -1);
				ParticleManager.Instance.StopParticles(this.m_particleSystems, true);
				UnityEngine.Object.Destroy(this.parentSword);
			}
		}
	}

	// Token: 0x04003A34 RID: 14900
	private const float kMaxDistanceVisiblity = 50f;

	// Token: 0x04003A35 RID: 14901
	private const float kMaxHeight = 4f;

	// Token: 0x04003A36 RID: 14902
	private const float kMaxAngle = 75f;

	// Token: 0x04003A37 RID: 14903
	private const float KAngleCircular = 25f;

	// Token: 0x04003A38 RID: 14904
	private const float kSpeed = 20f;

	// Token: 0x04003A39 RID: 14905
	private const float kMaxDistance = 10f;

	// Token: 0x04003A3A RID: 14906
	private ParticleSystem[] m_particleSystems;

	// Token: 0x04003A3B RID: 14907
	private GameObject _targetEnemy;

	// Token: 0x04003A3C RID: 14908
	private float _distance;

	// Token: 0x04003A3D RID: 14909
	private float _time;

	// Token: 0x04003A3E RID: 14910
	private int _sign = 1;

	// Token: 0x04003A3F RID: 14911
	private float _deltaTime;

	// Token: 0x04003A40 RID: 14912
	private float _maxDistance;

	// Token: 0x04003A41 RID: 14913
	private float _distanceCircular;

	// Token: 0x04003A42 RID: 14914
	private Vector3 _previousPosition = Vector3.zero;

	// Token: 0x04003A43 RID: 14915
	private Vector3 _startPosition = Vector3.zero;

	// Token: 0x04003A44 RID: 14916
	private Vector3 _localRight = Vector3.right;

	// Token: 0x04003A45 RID: 14917
	private Vector3 _endPosition = Vector3.zero;

	// Token: 0x04003A46 RID: 14918
	private Vector3 _previousOffset = Vector3.zero;

	// Token: 0x04003A47 RID: 14919
	private bool _isEnd;

	// Token: 0x04003A48 RID: 14920
	public GameObject parentSword;

	// Token: 0x04003A49 RID: 14921
	public GameObject mesh;
}
