using System;
using UnityEngine;

// Token: 0x02000204 RID: 516
public class MA_EnemyOne : MonoBehaviour
{
	// Token: 0x060010B4 RID: 4276 RVA: 0x00034544 File Offset: 0x00032744
	private void Awake()
	{
		base.useGUILayout = false;
		this.trans = base.transform;
		this.speed = (float)UnityEngine.Random.Range(-3, -8) * Time.deltaTime;
		this.horizSpeed = (float)UnityEngine.Random.Range(-3, 3) * Time.deltaTime;
	}

	// Token: 0x060010B5 RID: 4277 RVA: 0x00034590 File Offset: 0x00032790
	private void OnCollisionEnter(Collision collision)
	{
		UnityEngine.Object.Instantiate(this.ExplosionParticlePrefab, this.trans.position, Quaternion.identity);
	}

	// Token: 0x060010B6 RID: 4278 RVA: 0x000345B0 File Offset: 0x000327B0
	private void Update()
	{
		Vector3 position = this.trans.position;
		position.x += this.horizSpeed;
		position.y += this.speed;
		this.trans.position = position;
		this.trans.Rotate(Vector3.down * 300f * Time.deltaTime);
		if (this.trans.position.y < -5f)
		{
			UnityEngine.Object.Destroy(base.gameObject);
		}
	}

	// Token: 0x040009B9 RID: 2489
	public GameObject ExplosionParticlePrefab;

	// Token: 0x040009BA RID: 2490
	private Transform trans;

	// Token: 0x040009BB RID: 2491
	private float speed;

	// Token: 0x040009BC RID: 2492
	private float horizSpeed;
}
