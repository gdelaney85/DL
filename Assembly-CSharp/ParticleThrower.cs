using System;
using UnityEngine;

// Token: 0x02000AEA RID: 2794
public class ParticleThrower : MonoBehaviour
{
	// Token: 0x060052A9 RID: 21161 RVA: 0x0017D500 File Offset: 0x0017B700
	public void Stop()
	{
		this.initialized = false;
	}

	// Token: 0x060052AA RID: 21162 RVA: 0x0017D50C File Offset: 0x0017B70C
	public void Init()
	{
		this.timePassed = 0f;
		this.amountCreated = 0;
		this.initialized = true;
	}

	// Token: 0x060052AB RID: 21163 RVA: 0x0017D528 File Offset: 0x0017B728
	private void Update()
	{
		if (!this.initialized)
		{
			return;
		}
		this.timePassed += Time.deltaTime;
		if (this.amountCreated < this.amountParticles && this.timePassed > this.timeCreation)
		{
			this.amountCreated++;
			this.timePassed = 0f;
			GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(this.particle.gameObject);
			gameObject.transform.parent = this.destinyPosition.transform.parent;
			gameObject.transform.localScale = Vector3.one;
			gameObject.transform.position = this.basePosition.transform.position;
			gameObject.GetComponent<ParticleLifeController>().Init(this.CalculatePosAroundBase(), this.destinyPosition.transform.localPosition, this.timeCreation, this.timePreparation, this.timeMove);
		}
	}

	// Token: 0x060052AC RID: 21164 RVA: 0x0017D618 File Offset: 0x0017B818
	private Vector3 CalculatePosAroundBase()
	{
		Vector3 zero = Vector3.zero;
		zero.x = UnityEngine.Random.Range(-this.radius, this.radius);
		zero.y = UnityEngine.Random.Range(-this.radius, this.radius);
		return zero;
	}

	// Token: 0x060052AD RID: 21165 RVA: 0x0017D660 File Offset: 0x0017B860
	public void InitDragonStadium(int amount, bool rotating)
	{
		this.amountParticles = amount;
		for (int i = 0; i < amount; i++)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(this.particle.gameObject);
			gameObject.transform.parent = this.destinyPosition.transform.parent;
			gameObject.transform.localScale = Vector3.one;
			gameObject.transform.position = this.basePosition.transform.position;
			gameObject.GetComponent<ParticleLifeController>().InitDragonStadiumType(Vector3.zero, this.destinyPosition.transform.position, this.timeCreation, this.timePreparation, this.timeMove, rotating);
		}
	}

	// Token: 0x0400434B RID: 17227
	public UIWidget basePosition;

	// Token: 0x0400434C RID: 17228
	public UIWidget destinyPosition;

	// Token: 0x0400434D RID: 17229
	public ParticleLifeController particle;

	// Token: 0x0400434E RID: 17230
	public int amountParticles = 5;

	// Token: 0x0400434F RID: 17231
	private float timePassed;

	// Token: 0x04004350 RID: 17232
	private int amountCreated;

	// Token: 0x04004351 RID: 17233
	public float timeCreation = 0.2f;

	// Token: 0x04004352 RID: 17234
	public float timePreparation = 0.3f;

	// Token: 0x04004353 RID: 17235
	public float radius = 0.3f;

	// Token: 0x04004354 RID: 17236
	public float timeMove = 0.3f;

	// Token: 0x04004355 RID: 17237
	private bool initialized;
}
