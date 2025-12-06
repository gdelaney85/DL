using System;
using System.Collections;
using DarkTonic.MasterAudio;
using UnityEngine;

// Token: 0x02000C5E RID: 3166
public class ComboCoinsReward : MonoBehaviour
{
	// Token: 0x06005ECA RID: 24266 RVA: 0x001B474C File Offset: 0x001B294C
	private IEnumerator CreateCoinsUpdate(float time)
	{
		yield return new WaitForSeconds(time);
		this.CreateCoin();
		yield break;
	}

	// Token: 0x06005ECB RID: 24267 RVA: 0x001B4778 File Offset: 0x001B2978
	public void ThrowCoins(ProxyPlayer owner = null)
	{
		this._owner = owner;
		for (int i = 0; i < this.Coins; i++)
		{
			float num = (float)i * 0.05f;
			base.StartCoroutine(this.CreateCoinsUpdate(UnityEngine.Random.Range(0.02f + num, 0.2f + num)));
		}
		if (!ScreenResolution.Instance.IsLowResolution)
		{
			ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.COMBO, base.transform.position, -1);
		}
	}

	// Token: 0x06005ECC RID: 24268 RVA: 0x001B47F4 File Offset: 0x001B29F4
	private void CreateCoin()
	{
		if (!PhotonNetwork.connected)
		{
			ProxyPlayer targetProxy = (this._owner == null) ? IGameController.IGCInstance.PlayerControllerProxyRef : this._owner;
			CherryPrefab.Spawn(base.transform.position + new Vector3(UnityEngine.Random.Range(-1f, 1f), UnityEngine.Random.Range(1.5f, 2f), UnityEngine.Random.Range(-1f, 1f)), true, null, targetProxy);
		}
		MasterAudio.PlaySoundAndForget("GPCoinSpawn", 1f, null, 0f, null);
	}

	// Token: 0x04004F7F RID: 20351
	private const float kMinCoinDelay = 0.02f;

	// Token: 0x04004F80 RID: 20352
	private const float kMaxCoinDelay = 0.2f;

	// Token: 0x04004F81 RID: 20353
	public int Coins = 1;

	// Token: 0x04004F82 RID: 20354
	private ProxyPlayer _owner;
}
