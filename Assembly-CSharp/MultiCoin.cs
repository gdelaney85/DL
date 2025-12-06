using System;
using UnityEngine;

// Token: 0x02000C81 RID: 3201
public class MultiCoin : MonoBehaviour
{
	// Token: 0x06005F7D RID: 24445 RVA: 0x001B9854 File Offset: 0x001B7A54
	private void Start()
	{
	}

	// Token: 0x06005F7E RID: 24446 RVA: 0x001B9858 File Offset: 0x001B7A58
	private void Update()
	{
		if (!this._startSpawn || this._end)
		{
			return;
		}
		this._time += Time.deltaTime;
		if (this._time >= MultiCoin.kTimeToSpawn)
		{
			this._time = 0f;
			this._spawned++;
			UnityEngine.Object.Instantiate(Resources.Load(ResourcesFolderPathHelper.GetFullPath("CoinSpawnBox", ResourcesFolderPathHelper.COINS)), this._startSpawned.transform.position + Vector3.up * 0.5f, Quaternion.identity);
			if (this._spawn == this._spawned)
			{
				this._end = true;
				UnityEngine.Object.Destroy(base.gameObject);
			}
		}
	}

	// Token: 0x06005F7F RID: 24447 RVA: 0x001B9920 File Offset: 0x001B7B20
	private void OnTriggerEnter(Collider other)
	{
		if (other.tag == "Player")
		{
			this.insideCoin.SetActive(false);
			this.outsideCoin.SetActive(false);
			this._startSpawned = other.gameObject;
		}
	}

	// Token: 0x04005066 RID: 20582
	public GameObject insideCoin;

	// Token: 0x04005067 RID: 20583
	public GameObject outsideCoin;

	// Token: 0x04005068 RID: 20584
	private int _spawn = 10;

	// Token: 0x04005069 RID: 20585
	private int _spawned;

	// Token: 0x0400506A RID: 20586
	private static readonly float kTimeToSpawn = 0.2f;

	// Token: 0x0400506B RID: 20587
	private float _time;

	// Token: 0x0400506C RID: 20588
	private bool _startSpawn;

	// Token: 0x0400506D RID: 20589
	private GameObject _startSpawned;

	// Token: 0x0400506E RID: 20590
	private bool _end;
}
