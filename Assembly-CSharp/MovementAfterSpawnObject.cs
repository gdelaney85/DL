using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020008C3 RID: 2243
public class MovementAfterSpawnObject : MonoBehaviour
{
	// Token: 0x06003F78 RID: 16248 RVA: 0x0010FF44 File Offset: 0x0010E144
	public void SetCallbackFinish(Action callback)
	{
		this._callbackFinish = callback;
	}

	// Token: 0x06003F79 RID: 16249 RVA: 0x0010FF50 File Offset: 0x0010E150
	private void Start()
	{
		this._startPosition = base.transform.position;
		this._startRotation = base.transform.rotation;
		this._parentParticles = base.transform.Find("wow_waterfalling_fx");
		if (this._parentParticles)
		{
			this._parentParticles.gameObject.SetActive(true);
		}
		if (this.delaySpawn == 0f)
		{
			this._phase = MovementAfterSpawnObject.PhaseMovement.MOVEMENT;
			if (this.points.Count < 2)
			{
				UnityEngine.Object.Destroy(this);
			}
			this._startPosition = this.points[this._idPoint].position;
			this._idPoint = 1;
		}
	}

	// Token: 0x06003F7A RID: 16250 RVA: 0x00110008 File Offset: 0x0010E208
	private void Update()
	{
		this._deltaTime += Time.deltaTime;
		MovementAfterSpawnObject.PhaseMovement phase = this._phase;
		if (phase != MovementAfterSpawnObject.PhaseMovement.DELAY)
		{
			if (phase == MovementAfterSpawnObject.PhaseMovement.MOVEMENT)
			{
				this.CheckMovement();
			}
		}
		else
		{
			this.CheckDelay();
		}
	}

	// Token: 0x06003F7B RID: 16251 RVA: 0x00110058 File Offset: 0x0010E258
	private void FixedUpdate()
	{
		if (this._phase == MovementAfterSpawnObject.PhaseMovement.MOVEMENT)
		{
			this.CheckMovementRigidBody();
		}
	}

	// Token: 0x06003F7C RID: 16252 RVA: 0x0011006C File Offset: 0x0010E26C
	private void CheckDelay()
	{
		if (this._deltaTime >= this.delaySpawn)
		{
			this._deltaTime = 0f;
			this._phase = MovementAfterSpawnObject.PhaseMovement.MOVEMENT;
			if (this.points.Count < 2)
			{
				UnityEngine.Object.Destroy(this);
			}
			this._startPosition = this.points[this._idPoint].position;
			this._idPoint = 1;
		}
	}

	// Token: 0x06003F7D RID: 16253 RVA: 0x001100D8 File Offset: 0x0010E2D8
	private void CheckMovementRigidBody()
	{
		if (this._idPoint < this.points.Count && base.transform.GetComponent<Rigidbody>())
		{
			base.transform.GetComponent<Rigidbody>().MovePosition(Vector3.Lerp(this._startPosition, this.points[this._idPoint].position, this._deltaTime / this.timeMovement));
			if (this.ApplyRotation && base.transform.GetComponent<Rigidbody>())
			{
				base.transform.GetComponent<Rigidbody>().MoveRotation(Quaternion.Lerp(this._startRotation, this.points[this._idPoint].rotation, this._deltaTime / this.timeMovement));
			}
		}
	}

	// Token: 0x06003F7E RID: 16254 RVA: 0x001101AC File Offset: 0x0010E3AC
	private void CheckMovement()
	{
		if (this._deltaTime >= this.timeMovement && !this._finish)
		{
			base.transform.position = this.points[this._idPoint].position;
			this._idPoint++;
			if (this._idPoint >= this.points.Count)
			{
				UnityEngine.Object.DestroyImmediate(this._particleBase);
				UnityEngine.Object.DestroyImmediate(this._particleSea);
				for (int i = 0; i < base.transform.childCount; i++)
				{
					Transform child = base.transform.GetChild(i);
					IEnemy component = child.GetComponent<IEnemy>();
					if (component)
					{
						component.CanAffectWater = true;
					}
				}
				if (this._callbackFinish != null)
				{
					this._callbackFinish();
				}
				if (this._parentParticles)
				{
					for (int j = 0; j < this._parentParticles.childCount; j++)
					{
						ParticleSystem component2 = this._parentParticles.GetChild(j).GetComponent<ParticleSystem>();
						if (component2 != null)
						{
							component2.Stop();
						}
					}
					UnityEngine.Object.Destroy(this._parentParticles.gameObject, 4f);
				}
				this._finish = true;
				UnityEngine.Object.Destroy(this, 4f);
			}
		}
		float num = this._deltaTime / this.timeMovement;
		num = Mathf.Sin(num * 3.1415927f * 0.5f);
		if (this._idPoint < this.points.Count && !base.transform.GetComponent<Rigidbody>())
		{
			base.transform.position = Vector3.Lerp(this._startPosition, this.points[this._idPoint].position, num);
		}
		if (this._idPoint < this.points.Count && this.ApplyRotation && !base.transform.GetComponent<Rigidbody>())
		{
			base.transform.rotation = Quaternion.Lerp(this._startRotation, this.points[this._idPoint].rotation, num);
		}
	}

	// Token: 0x040031E0 RID: 12768
	public float delaySpawn = 2f;

	// Token: 0x040031E1 RID: 12769
	public float timeMovement = 2f;

	// Token: 0x040031E2 RID: 12770
	public bool ApplyRotation;

	// Token: 0x040031E3 RID: 12771
	public List<Transform> points = new List<Transform>();

	// Token: 0x040031E4 RID: 12772
	private int _idPoint;

	// Token: 0x040031E5 RID: 12773
	private Vector3 _startPosition = Vector3.zero;

	// Token: 0x040031E6 RID: 12774
	private Quaternion _startRotation = Quaternion.identity;

	// Token: 0x040031E7 RID: 12775
	private MovementAfterSpawnObject.PhaseMovement _phase;

	// Token: 0x040031E8 RID: 12776
	private GameObject _particleSea;

	// Token: 0x040031E9 RID: 12777
	private GameObject _particleBase;

	// Token: 0x040031EA RID: 12778
	private Transform _parentParticles;

	// Token: 0x040031EB RID: 12779
	private Action _callbackFinish;

	// Token: 0x040031EC RID: 12780
	private bool _finish;

	// Token: 0x040031ED RID: 12781
	private float _deltaTime;

	// Token: 0x020008C4 RID: 2244
	private enum PhaseMovement
	{
		// Token: 0x040031EF RID: 12783
		DELAY,
		// Token: 0x040031F0 RID: 12784
		MOVEMENT
	}
}
