using System;
using UnityEngine;

// Token: 0x02000CA9 RID: 3241
public class ThowMultipleCoins : MonoBehaviour
{
	// Token: 0x06006012 RID: 24594 RVA: 0x001BD790 File Offset: 0x001BB990
	private void Start()
	{
	}

	// Token: 0x06006013 RID: 24595 RVA: 0x001BD794 File Offset: 0x001BB994
	private void Update()
	{
		if (this._end)
		{
			return;
		}
		this._time += Time.deltaTime;
		if (this._time >= ThowMultipleCoins.kTimeToSpawn)
		{
			this._time = 0f;
			this._spawned++;
			Vector3 position = this.Target.GetDragon().transform.position + Vector3.up * ThowMultipleCoins.kHeight;
			float num = UnityEngine.Random.Range(0f, 359f);
			num = 0.017453292f * num;
			float num2 = Mathf.Cos(num);
			float num3 = Mathf.Sin(num);
			position.x += ThowMultipleCoins.kRadius * num2;
			position.z += ThowMultipleCoins.kRadius * num3;
			GameObject gameObject = UnityEngine.Object.Instantiate(Resources.Load(ResourcesFolderPathHelper.GetFullPath("CoinSpawnMultipleCoin", ResourcesFolderPathHelper.COINS)), position, Quaternion.identity) as GameObject;
			gameObject.transform.localScale *= ThowMultipleCoins.kScaleFactor;
			CoinEffectMultipleSpawn component = gameObject.GetComponent<CoinEffectMultipleSpawn>();
			if (component)
			{
				component.Target = this.Target;
			}
			if (this.MaxCoinsToThrow == this._spawned)
			{
				this._end = true;
				UnityEngine.Object.Destroy(base.gameObject);
			}
		}
	}

	// Token: 0x04005136 RID: 20790
	private static readonly float kTimeToSpawn = 0.05f;

	// Token: 0x04005137 RID: 20791
	private static readonly float kRadius = 1.5f;

	// Token: 0x04005138 RID: 20792
	private static readonly float kHeight = 1f;

	// Token: 0x04005139 RID: 20793
	private static readonly float kScaleFactor = 0.75f;

	// Token: 0x0400513A RID: 20794
	public int MaxCoinsToThrow = 10;

	// Token: 0x0400513B RID: 20795
	public ProxyPlayer Target;

	// Token: 0x0400513C RID: 20796
	private float _time;

	// Token: 0x0400513D RID: 20797
	private int _spawned;

	// Token: 0x0400513E RID: 20798
	private bool _end;
}
