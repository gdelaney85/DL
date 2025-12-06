using System;
using UnityEngine;

// Token: 0x0200020A RID: 522
public class MA_PlayerSpawnerControl : MonoBehaviour
{
	// Token: 0x060010CA RID: 4298 RVA: 0x000349D8 File Offset: 0x00032BD8
	private void Awake()
	{
		base.useGUILayout = false;
		this.nextSpawnTime = -1f;
	}

	// Token: 0x170001AA RID: 426
	// (get) Token: 0x060010CB RID: 4299 RVA: 0x000349EC File Offset: 0x00032BEC
	private bool PlayerActive
	{
		get
		{
			return this.Player.activeInHierarchy;
		}
	}

	// Token: 0x060010CC RID: 4300 RVA: 0x000349FC File Offset: 0x00032BFC
	private void Update()
	{
		if (!this.PlayerActive)
		{
			if (this.nextSpawnTime < 0f)
			{
				this.nextSpawnTime = Time.time + 1f;
			}
			if (Time.time >= this.nextSpawnTime)
			{
				this.Player.SetActive(true);
				this.nextSpawnTime = -1f;
			}
		}
	}

	// Token: 0x040009C7 RID: 2503
	public GameObject Player;

	// Token: 0x040009C8 RID: 2504
	private float nextSpawnTime;
}
