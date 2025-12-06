using System;
using UnityEngine;

// Token: 0x02000205 RID: 517
public class MA_EnemySpawner : MonoBehaviour
{
	// Token: 0x060010B8 RID: 4280 RVA: 0x00034654 File Offset: 0x00032854
	private void Awake()
	{
		base.useGUILayout = false;
		this.trans = base.transform;
		this.nextSpawnTime = Time.time + UnityEngine.Random.Range(0.3f, 0.7f);
	}

	// Token: 0x060010B9 RID: 4281 RVA: 0x00034690 File Offset: 0x00032890
	private void Update()
	{
		if (!this.spawnerEnabled)
		{
			return;
		}
		if (Time.time >= this.nextSpawnTime)
		{
			Vector3 position = this.trans.position;
			int num = UnityEngine.Random.Range(1, 3);
			for (int i = 0; i < num; i++)
			{
				position.x = UnityEngine.Random.Range(position.x - 6f, position.x + 6f);
				UnityEngine.Object.Instantiate(this.Enemy, position, this.Enemy.transform.rotation);
			}
			this.nextSpawnTime = Time.time + UnityEngine.Random.Range(0.3f, 0.7f);
		}
	}

	// Token: 0x040009BD RID: 2493
	public GameObject Enemy;

	// Token: 0x040009BE RID: 2494
	public bool spawnerEnabled;

	// Token: 0x040009BF RID: 2495
	private Transform trans;

	// Token: 0x040009C0 RID: 2496
	private float nextSpawnTime;
}
