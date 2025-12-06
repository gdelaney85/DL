using System;
using System.Collections;
using System.Collections.Generic;
using DarkTonic.MasterAudio;
using UnityEngine;

// Token: 0x02000CAC RID: 3244
public class TreasureReward : MonoBehaviour
{
	// Token: 0x06006023 RID: 24611 RVA: 0x001BDFBC File Offset: 0x001BC1BC
	private void Start()
	{
		base.transform.Rotate(180f * Vector3.up);
		this.tapa = base.transform.FindChild("prp_chest_lid_01");
		this.ClosedRotation = this.tapa.transform.rotation.eulerAngles;
		this.ClosedRotation.x = -90f;
		this.OpenRotation = this.ClosedRotation;
		this.OpenRotation.x = 90f;
		this._throwingTreasures = false;
		this._objectsThrown = 0;
		this._timeBetweenCoinsCount = 0f;
		this._objectsQ = this._objectToThrow;
		this._objectToThrow = Mathf.Min(this._objectToThrow, 20);
	}

	// Token: 0x06006024 RID: 24612 RVA: 0x001BE07C File Offset: 0x001BC27C
	private void Update()
	{
		if (Input.GetKeyUp(KeyCode.L))
		{
			GameController.instance.PlayerControllerProxyRef.GetDragon().transform.position = base.transform.position + Vector3.up * 10f;
		}
		if (this._openning && this._timeCount < this._timeOpen)
		{
			this._timeCount += Time.deltaTime;
			Vector3 euler = Vector3.Lerp(this.ClosedRotation, this.OpenRotation, this._timeCount / this._timeOpen);
			this.tapa.rotation = Quaternion.Euler(euler);
			if (this._timeCount >= this._timeOpen)
			{
				this._throwingTreasures = true;
			}
		}
		if (this._throwingTreasures && this._objectsThrown < this._objectToThrow)
		{
			this._timeBetweenCoinsCount += Time.deltaTime;
			if (this._timeBetweenCoinsCount >= this.TimeBetweenCoins)
			{
				this._timeBetweenCoinsCount -= this.TimeBetweenCoins;
				GameObject gameObject = this.InstantiateTreasure();
				ChestItemThrowPhysics chestItemThrowPhysics = gameObject.AddComponent<ChestItemThrowPhysics>();
				chestItemThrowPhysics.RewardRadius = this._rewardRadius;
				chestItemThrowPhysics.GetComponent<Collider>().enabled = false;
				UnityEngine.Object.Destroy(gameObject, 2f);
				this._objectsThrown++;
			}
		}
	}

	// Token: 0x06006025 RID: 24613 RVA: 0x001BE1D4 File Offset: 0x001BC3D4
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

	// Token: 0x06006026 RID: 24614 RVA: 0x001BE274 File Offset: 0x001BC474
	private IEnumerator StopEmittingParticles()
	{
		yield return new WaitForSeconds(2f);
		this._openChestEmitter.GetComponent<ParticleEmitter>().emit = false;
		yield break;
	}

	// Token: 0x06006027 RID: 24615 RVA: 0x001BE290 File Offset: 0x001BC490
	private void OnTriggerEnter(Collider other)
	{
		if (other.tag == "Player" && !this._openning)
		{
			GameObject gameObject = other.gameObject;
			gameObject.GetComponent<DragonCharacterController>().DragonCollisionController.IsInmune = true;
			gameObject.GetComponent<DragonCharacterController>().GetInputController().IgnoreInput = true;
			ProxyPlayer proxyPlayer = IGameController.IGCInstance.GetProxyPlayer(gameObject.GetComponent<DragonCharacterController>());
			this.OpenChest();
			EventController.instance.LevelComplete(proxyPlayer);
			this.SumTreasure();
			base.StartCoroutine(this.RotateCamera(other));
		}
	}

	// Token: 0x06006028 RID: 24616 RVA: 0x001BE31C File Offset: 0x001BC51C
	private IEnumerator RotateCamera(Collider other)
	{
		yield return new WaitForSeconds(3f);
		GameController.instance.GameMode.GameWins(3f);
		UnityEngine.Object.Destroy(base.gameObject);
		yield break;
	}

	// Token: 0x06006029 RID: 24617 RVA: 0x001BE338 File Offset: 0x001BC538
	private GameObject InstantiateTreasure()
	{
		GameObject gameObject = null;
		switch (this._reward)
		{
		case Treasure.UseToBuy.COINS:
			gameObject = this.InstantiateCoin();
			break;
		case Treasure.UseToBuy.GEMS:
			gameObject = this.InstantiateGem();
			break;
		case Treasure.UseToBuy.LIVES:
			gameObject = this.InstantiateHeart();
			break;
		}
		if (gameObject)
		{
			UnityEngine.Object.Destroy(gameObject, 2f);
		}
		return gameObject;
	}

	// Token: 0x0600602A RID: 24618 RVA: 0x001BE3A0 File Offset: 0x001BC5A0
	private void SumTreasure()
	{
		switch (this._reward)
		{
		case Treasure.UseToBuy.COINS:
			GameController.instance.CoinsPicked(this._objectsQ);
			break;
		case Treasure.UseToBuy.GEMS:
			this.AddResources(GameResourcesManager.ResourceType.GEMS, this._objectsQ);
			break;
		case Treasure.UseToBuy.LIVES:
			this.AddResources(GameResourcesManager.ResourceType.GEMS, this._objectToThrow);
			break;
		}
	}

	// Token: 0x0600602B RID: 24619 RVA: 0x001BE404 File Offset: 0x001BC604
	private void AddResources(GameResourcesManager.ResourceType resourceType, int numberToSpawn)
	{
		List<ItemCollected> list = new List<ItemCollected>();
		ResourceData resource = new ResourceData(resourceType, 1, 0, 0);
		for (int i = 0; i < numberToSpawn; i++)
		{
			bool flag = GameController.instance.collectedItemsGenericCatched.TryGetValue(resourceType, out list);
			if (flag)
			{
				GameController.instance.collectedItemsGenericCatched[resourceType].Add(new ItemCollected(i + 1000, resource));
			}
			else
			{
				GameController.instance.collectedItemsGenericCatched[resourceType] = new List<ItemCollected>
				{
					new ItemCollected(i + 1000, resource)
				};
			}
		}
	}

	// Token: 0x0600602C RID: 24620 RVA: 0x001BE4A0 File Offset: 0x001BC6A0
	private GameObject InstantiateGem()
	{
		GameObject gameObject = UnityEngine.Object.Instantiate(Resources.Load(ResourcesFolderPathHelper.GetFullPath("Collectable_Gem", ResourcesFolderPathHelper.COLLECTABLES)), base.transform.position + Vector3.up, Quaternion.identity) as GameObject;
		gameObject.GetComponent<Collider>().enabled = false;
		return gameObject;
	}

	// Token: 0x0600602D RID: 24621 RVA: 0x001BE4F4 File Offset: 0x001BC6F4
	private GameObject InstantiateCoin()
	{
		GameObject gameObject = UnityEngine.Object.Instantiate(Resources.Load(ResourcesFolderPathHelper.GetFullPath("Coin", ResourcesFolderPathHelper.COINS)), base.transform.position + Vector3.up, Quaternion.identity) as GameObject;
		UnityEngine.Object.Destroy(gameObject.GetComponent<CherryPrefab>());
		return gameObject;
	}

	// Token: 0x0600602E RID: 24622 RVA: 0x001BE548 File Offset: 0x001BC748
	private GameObject InstantiateHeart()
	{
		GameObject gameObject = UnityEngine.Object.Instantiate(Resources.Load(ResourcesFolderPathHelper.GetFullPath("Collectable_Heart", ResourcesFolderPathHelper.COLLECTABLES)), base.transform.position + Vector3.up, Quaternion.identity) as GameObject;
		gameObject.GetComponent<Collider>().enabled = false;
		return gameObject;
	}

	// Token: 0x0400515B RID: 20827
	private float _timeOpen = 1f;

	// Token: 0x0400515C RID: 20828
	private float _rewardRadius = 4f;

	// Token: 0x0400515D RID: 20829
	private bool _openning;

	// Token: 0x0400515E RID: 20830
	private float _timeCount;

	// Token: 0x0400515F RID: 20831
	private bool _throwingTreasures;

	// Token: 0x04005160 RID: 20832
	private Transform tapa;

	// Token: 0x04005161 RID: 20833
	private Vector3 ClosedRotation;

	// Token: 0x04005162 RID: 20834
	private Vector3 OpenRotation;

	// Token: 0x04005163 RID: 20835
	private int _objectsThrown;

	// Token: 0x04005164 RID: 20836
	private int _objectToThrow;

	// Token: 0x04005165 RID: 20837
	private int _objectsQ;

	// Token: 0x04005166 RID: 20838
	private float TimeBetweenCoins = 0.25f;

	// Token: 0x04005167 RID: 20839
	private float _timeBetweenCoinsCount;

	// Token: 0x04005168 RID: 20840
	private Treasure.UseToBuy _reward;

	// Token: 0x04005169 RID: 20841
	private GameObject _openChestEmitter;
}
