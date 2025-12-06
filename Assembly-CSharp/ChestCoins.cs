using System;
using System.Collections;
using DarkTonic.MasterAudio;
using UnityEngine;

// Token: 0x02000C4C RID: 3148
public class ChestCoins : MonoBehaviour
{
	// Token: 0x06005E78 RID: 24184 RVA: 0x001B3154 File Offset: 0x001B1354
	private void Start()
	{
		this.tapa = base.transform.FindChild("prp_chest_lid_01");
		this.ClosedRotation = this.tapa.transform.rotation.eulerAngles;
		this.ClosedRotation.x = -90f;
		this.OpenRotation = this.ClosedRotation;
		this.OpenRotation.x = 0f;
		this._throwingCoins = false;
		this._coinsThrown = 0;
		this._timeBetweenCoinsCount = 0f;
	}

	// Token: 0x06005E79 RID: 24185 RVA: 0x001B31DC File Offset: 0x001B13DC
	private void Update()
	{
		if (this._openning && this._timeCount < this.TimeToOpen)
		{
			this._timeCount += Time.deltaTime;
			Vector3 euler = Vector3.Lerp(this.ClosedRotation, this.OpenRotation, this._timeCount / this.TimeToOpen);
			this.tapa.rotation = Quaternion.Euler(euler);
			if (this._timeCount >= this.TimeToOpen)
			{
				this._throwingCoins = true;
			}
		}
		if (this._throwingCoins && this._coinsThrown < this.NumberOfCoins)
		{
			this._timeBetweenCoinsCount += Time.deltaTime;
			if (this._timeBetweenCoinsCount >= this.TimeBetweenCoins)
			{
				this._timeBetweenCoinsCount -= this.TimeBetweenCoins;
				GameObject gameObject = CherryPrefab.Spawn(base.transform.position + Vector3.up * 1f, false, null, null);
				if (this.FollowPlayer)
				{
					gameObject.GetComponent<CherryPrefab>().FollowTarget = true;
				}
				else
				{
					ChestItemThrowPhysics chestItemThrowPhysics = gameObject.gameObject.AddComponent<ChestItemThrowPhysics>();
					chestItemThrowPhysics.RewardRadius = this.RewardRadius;
				}
				this._coinsThrown++;
			}
		}
	}

	// Token: 0x06005E7A RID: 24186 RVA: 0x001B331C File Offset: 0x001B151C
	private void OpenChest()
	{
		this._timeCount = 0f;
		this._openning = true;
		this._openChestEmitter = (UnityEngine.Object.Instantiate(ResourcesEx.Load("chestSpark")) as GameObject);
		this._openChestEmitter.gameObject.transform.parent = base.transform;
		this._openChestEmitter.transform.localPosition = Vector3.up / 2f;
		MasterAudio.PlaySoundAndForget("LVLOpenChest", 1f, null, 0f, null);
		base.StartCoroutine(this.StopEmittingParticles());
	}

	// Token: 0x06005E7B RID: 24187 RVA: 0x001B33BC File Offset: 0x001B15BC
	private IEnumerator StopEmittingParticles()
	{
		yield return new WaitForSeconds(2f);
		this._openChestEmitter.GetComponent<ParticleEmitter>().emit = false;
		yield break;
	}

	// Token: 0x06005E7C RID: 24188 RVA: 0x001B33D8 File Offset: 0x001B15D8
	private void OnTriggerEnter(Collider other)
	{
		if (other.CompareTag("Player") && !this._openning)
		{
			other.GetComponent<DragonCharacterController>().GetCollisionController().HitEnemy(null);
			this.OpenChest();
		}
	}

	// Token: 0x04004F2A RID: 20266
	public int NumberOfCoins = 10;

	// Token: 0x04004F2B RID: 20267
	public bool FollowPlayer;

	// Token: 0x04004F2C RID: 20268
	public float RewardRadius = 4f;

	// Token: 0x04004F2D RID: 20269
	private float TimeToOpen = 1f;

	// Token: 0x04004F2E RID: 20270
	private bool _openning;

	// Token: 0x04004F2F RID: 20271
	private float _timeCount;

	// Token: 0x04004F30 RID: 20272
	private bool _throwingCoins;

	// Token: 0x04004F31 RID: 20273
	private Transform tapa;

	// Token: 0x04004F32 RID: 20274
	private Vector3 ClosedRotation;

	// Token: 0x04004F33 RID: 20275
	private Vector3 OpenRotation;

	// Token: 0x04004F34 RID: 20276
	private int _coinsThrown;

	// Token: 0x04004F35 RID: 20277
	private float TimeBetweenCoins = 0.25f;

	// Token: 0x04004F36 RID: 20278
	private float _timeBetweenCoinsCount;

	// Token: 0x04004F37 RID: 20279
	private GameObject _openChestEmitter;
}
