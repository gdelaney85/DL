using System;
using System.Collections;
using System.Collections.Generic;
using DarkTonic.MasterAudio;
using UnityEngine;

// Token: 0x020008C6 RID: 2246
public class SpawnObjects : MonoBehaviour
{
	// Token: 0x06003F84 RID: 16260 RVA: 0x001104B0 File Offset: 0x0010E6B0
	private void Start()
	{
		this.InstantInit();
		WaitForSecondsUpdate waitForSecondsUpdate = base.gameObject.AddComponent<WaitForSecondsUpdate>();
		waitForSecondsUpdate.MaxTime = 0.1f;
		waitForSecondsUpdate.Callback = delegate()
		{
			this.OnInit();
		};
	}

	// Token: 0x06003F85 RID: 16261 RVA: 0x001104EC File Offset: 0x0010E6EC
	private void OnInit()
	{
		this.Init();
		this._canStart = true;
	}

	// Token: 0x06003F86 RID: 16262 RVA: 0x001104FC File Offset: 0x0010E6FC
	private void InstantInit()
	{
		int num = 0;
		while (!this.Hide && num < this.objectsToSpawn.Count)
		{
			GameObject spawner = this.objectsToSpawn[num].spawner;
			if (spawner)
			{
				if (!spawner.activeSelf)
				{
					UnityEngine.Object.Destroy(spawner);
				}
				else
				{
					spawner.SetActive(false);
				}
			}
			num++;
		}
		int num2 = 0;
		while (!this.Hide && this.objectToSpawnInParent != null && this.objectToSpawnInParent.spawnerParent != null && num2 < this.objectToSpawnInParent.spawnerParent.childCount)
		{
			if (!this.objectToSpawnInParent.spawnerParent.gameObject.activeSelf)
			{
				UnityEngine.Object.Destroy(this.objectToSpawnInParent.spawnerParent.gameObject);
				break;
			}
			GameObject gameObject = this.objectToSpawnInParent.spawnerParent.GetChild(num2).gameObject;
			if (gameObject)
			{
				gameObject.SetActive(false);
			}
			num2++;
		}
	}

	// Token: 0x06003F87 RID: 16263 RVA: 0x00110614 File Offset: 0x0010E814
	private void Init()
	{
		ParticleManager.Instance.CreatePoolParticles(ParticleGroup.PUFFS);
		if (this.ObjectsToDestroy != null && (this.ObjectsToDestroy.objectsToDestroy.Count > 0 || this.ObjectsToDestroy.objectsToDestroyInParent != null))
		{
			this._typeTriggerSpawn = SpawnObjects.TypeTriggerSpawn.DESTRUCTION;
		}
		for (int i = 0; i < this.ObjectsToDestroy.objectsToDestroy.Count; i++)
		{
			if (this.ObjectsToDestroy.objectsToDestroy[i] != null)
			{
				IEnemy component = this.ObjectsToDestroy.objectsToDestroy[i].GetComponent<IEnemy>();
				if (component != null)
				{
					if (component.Tier != IEnemy.EnemyTier.TBOSS && !component.GetComponent<EnemyPuffAuras>())
					{
						component.gameObject.AddComponent<EnemyPuffAuras>();
					}
					component.SetCallbackDeath(new SpawnObjects.CallbackSpawnObject(this.RemoveFromList));
				}
				else
				{
					if (this.ObjectsToDestroy.objectsToDestroy[i].transform.childCount > 0)
					{
						for (int j = 0; j < this.ObjectsToDestroy.objectsToDestroy[i].transform.childCount; j++)
						{
							Transform child = this.ObjectsToDestroy.objectsToDestroy[i].transform.GetChild(j);
							SpawnableResource component2 = child.GetComponent<SpawnableResource>();
							if (component2 != null)
							{
								component2.SetCallbackPicked(new SpawnObjects.CallbackSpawnObject(this.RemoveFromList));
							}
							else
							{
								Box component3 = child.GetComponent<Box>();
								if (component3 != null)
								{
									component3.SetCallbackHit(new SpawnObjects.CallbackSpawnObject(this.RemoveFromList));
								}
							}
						}
					}
					CherryPrefab component4 = this.ObjectsToDestroy.objectsToDestroy[i].GetComponent<CherryPrefab>();
					if (component4 != null)
					{
						component4.ChangeMaterialToPuff();
					}
				}
			}
		}
		if (this.ObjectsToDestroy.objectsToDestroyInParent != null && this.ObjectsToDestroy.objectsToDestroyInParent.transform.childCount > 0)
		{
			for (int k = 0; k < this.ObjectsToDestroy.objectsToDestroyInParent.childCount; k++)
			{
				CherryPrefab component5 = this.ObjectsToDestroy.objectsToDestroyInParent.GetChild(k).GetComponent<CherryPrefab>();
				if (component5 != null)
				{
					component5.ChangeMaterialToPuff();
				}
				IEnemy component6 = this.ObjectsToDestroy.objectsToDestroyInParent.GetChild(k).GetComponent<IEnemy>();
				if (component6 != null)
				{
					if (component6.Tier != IEnemy.EnemyTier.TBOSS && !component6.GetComponent<EnemyPuffAuras>())
					{
						component6.gameObject.AddComponent<EnemyPuffAuras>();
					}
					component6.SetCallbackDeath(new SpawnObjects.CallbackSpawnObject(this.RemoveFromList));
				}
			}
		}
	}

	// Token: 0x06003F88 RID: 16264 RVA: 0x001108E8 File Offset: 0x0010EAE8
	private void CheckSpawnObject()
	{
		if (this.objectToSpawnInParent == null || this.objectToSpawnInParent.spawnerParent == null || this.Hide || this._activateAllChildren)
		{
			this._spawnObjects = false;
			this._deltaTimeSpawnObjects = 0f;
			this._activateAllChildren = false;
			return;
		}
		if (this._deltaTimeSpawnObjects >= this.objectToSpawnInParent.timeToSpawn)
		{
			this._deltaTimeSpawnObjects = 0f;
			bool flag = false;
			for (int i = 0; i < this.objectToSpawnInParent.spawnerParent.childCount; i++)
			{
				Transform child = this.objectToSpawnInParent.spawnerParent.GetChild(i);
				if (child)
				{
					GameObject gameObject = child.gameObject;
					if (gameObject && !gameObject.activeSelf && !gameObject.name.Contains("Roam Position"))
					{
						this.AppearGameObject(gameObject, true);
						flag = true;
						break;
					}
				}
			}
			if (!flag)
			{
				this._activateAllChildren = true;
			}
		}
	}

	// Token: 0x06003F89 RID: 16265 RVA: 0x001109F8 File Offset: 0x0010EBF8
	private void RemoveFromList(GameObject obj)
	{
		if (this.ObjectsToDestroy == null)
		{
			return;
		}
		if (this.ObjectsToDestroy.objectsToDestroy != null && this.ObjectsToDestroy.objectsToDestroy.Contains(obj))
		{
			this._numObjectsDestroyed++;
			this.ObjectsToDestroy.objectsToDestroy.Remove(obj);
		}
		Transform objectsToDestroyInParent = this.ObjectsToDestroy.objectsToDestroyInParent;
		if (objectsToDestroyInParent != null)
		{
			int childCount = objectsToDestroyInParent.childCount;
			for (int i = 0; i < childCount; i++)
			{
				Transform child = objectsToDestroyInParent.GetChild(i);
				if (child.gameObject == obj)
				{
					child.SetParent(null);
					break;
				}
			}
		}
	}

	// Token: 0x06003F8A RID: 16266 RVA: 0x00110AB0 File Offset: 0x0010ECB0
	private void CheckSpawnObjectWithoutParent()
	{
		if (this.objectsToSpawn == null || this.objectsToSpawn.Count == 0)
		{
			this._spawnObjectWithoutParent = false;
			this._deltaTimeSpawnObjectWithoutParent = 0f;
			return;
		}
		if (this._deltaTimeSpawnObjectWithoutParent >= this.objectsToSpawn[0].timeToSpawn)
		{
			GameObject spawner = this.objectsToSpawn[0].spawner;
			if (spawner && !spawner.activeSelf)
			{
				this.objectsToSpawn.RemoveAt(0);
				this.AppearGameObject(spawner, true);
			}
		}
	}

	// Token: 0x06003F8B RID: 16267 RVA: 0x00110B44 File Offset: 0x0010ED44
	public void PlaySoundCoinSpawn(string sfxSoundCoinSpawn, string sfxPitchCoinSpawn, Vector3 targetPosition)
	{
		MasterAudio.PlaySoundAndForget(sfxSoundCoinSpawn, 1f, null, 0f, null);
		this._coinCount++;
		MasterAudio.ChangeVariationPitch(sfxSoundCoinSpawn, false, sfxPitchCoinSpawn, Mathf.Min(1f + (float)this._coinCount * 0.04f, 1.56f));
		int coinCount = this._coinCount;
		base.StartCoroutine(this.ResetPitchSpawn(coinCount, sfxSoundCoinSpawn, sfxPitchCoinSpawn));
	}

	// Token: 0x06003F8C RID: 16268 RVA: 0x00110BB8 File Offset: 0x0010EDB8
	private IEnumerator ResetPitchSpawn(int currentCoinCount, string sfxSound, string sfxPitchCoinSpawn)
	{
		yield return new WaitForSeconds(0.3f);
		if (this._coinCount == currentCoinCount)
		{
			this._coinCount = 1;
			MasterAudio.ChangeVariationPitch(sfxSound, false, sfxPitchCoinSpawn, 1f);
		}
		yield break;
	}

	// Token: 0x06003F8D RID: 16269 RVA: 0x00110C00 File Offset: 0x0010EE00
	private void AppearGameObject(GameObject g, bool enabled)
	{
		ParticleManager.ParticleType particleType = ParticleManager.ParticleType.SPAWN;
		if (this.FX != null)
		{
			if (g.GetComponent<IEnemy>())
			{
				particleType = ParticleManager.ParticleType.SPAWN_ENEMY;
				MasterAudio.PlaySound3DAtVector3AndForget("GPSpawnEnemy", g.transform.position, 1f, null, 0f, null);
			}
			else if (g.GetComponent<CherryPrefab>())
			{
				particleType = ParticleManager.ParticleType.SPAWN_COIN;
				if (this.PlayEffects)
				{
					MasterAudio.PlaySound3DAtVector3AndForget("GPSpawnCoinParticle", g.transform.position, 1f, null, 0f, null);
				}
				else
				{
					this.PlaySoundCoinSpawn("GPSpawnCoin", "dp_142_spawn_coin_jump", g.transform.position);
				}
			}
		}
		if (this.PlayEffects)
		{
			if (!ScreenResolution.Instance.IsLowResolution)
			{
				ParticleManager.Instance.SpawnParticle(particleType, g.transform.position, -1);
			}
			if (!g.GetComponent<CherryPrefab>())
			{
				MasterAudio.PlaySoundAndForget("EFSmoke", 1f, null, 0f, null);
			}
		}
		this.OnEnableObject(g, enabled);
	}

	// Token: 0x06003F8E RID: 16270 RVA: 0x00110D2C File Offset: 0x0010EF2C
	private void Update()
	{
		if (!this._canStart)
		{
			return;
		}
		if (this._typeTriggerSpawn == SpawnObjects.TypeTriggerSpawn.DESTRUCTION && !this._firstEnter)
		{
			List<int> list = new List<int>();
			for (int i = 0; i < this.ObjectsToDestroy.objectsToDestroy.Count; i++)
			{
				if (!this.ObjectsToDestroy.objectsToDestroy[i])
				{
					list.Add(i);
					this._numObjectsDestroyed++;
				}
			}
			for (int j = list.Count - 1; j >= 0; j--)
			{
				if (list[j] < this.ObjectsToDestroy.objectsToDestroy.Count)
				{
					this.ObjectsToDestroy.objectsToDestroy.RemoveAt(list[j]);
				}
			}
			if (this.IsDestroyed())
			{
				this._firstEnter = true;
				this.Spawn();
			}
		}
		if (this._spawnObjects)
		{
			this._deltaTimeSpawnObjects += Time.deltaTime;
			this.CheckSpawnObject();
		}
		if (this._spawnObjectWithoutParent)
		{
			this._deltaTimeSpawnObjectWithoutParent += Time.deltaTime;
			this.CheckSpawnObjectWithoutParent();
		}
	}

	// Token: 0x06003F8F RID: 16271 RVA: 0x00110E60 File Offset: 0x0010F060
	private bool IsDestroyed()
	{
		bool flag = this.ObjectsToDestroy.objectsToDestroy.Count == 0 && this.ObjectsToDestroy.objectsToDestroyInParent == null;
		bool flag2 = this.ObjectsToDestroy.objectsToDestroyInParent != null && this.ObjectsToDestroy.objectsToDestroyInParent.childCount == 0;
		return (this.ObjectsToDestroy.allObjectsToDestroy && (flag || flag2)) || (!this.ObjectsToDestroy.allObjectsToDestroy && this.ObjectsToDestroy.numObjToDestroy <= this._numObjectsDestroyed);
	}

	// Token: 0x06003F90 RID: 16272 RVA: 0x00110F0C File Offset: 0x0010F10C
	private void OnTriggerEnter(Collider other)
	{
		if ((other.tag.Contains("Player") || (other.CompareTag("Enemy") && this.EnemyCanActivateTrigger)) && !this._firstEnter && this._typeTriggerSpawn == SpawnObjects.TypeTriggerSpawn.ACTIVATION)
		{
			this._firstEnter = true;
			this.Spawn();
		}
	}

	// Token: 0x06003F91 RID: 16273 RVA: 0x00110F6C File Offset: 0x0010F16C
	private IEnumerator Disappearance()
	{
		yield return new WaitForSeconds(this.delayToSpawn);
		for (int i = 0; i < this.objectsToSpawn.Count; i++)
		{
			GameObject g = this.objectsToSpawn[i].spawner;
			if (g && g.activeSelf)
			{
				this.AppearGameObject(g, false);
			}
		}
		int j = 0;
		while (this.Hide && this.objectToSpawnInParent != null && this.objectToSpawnInParent.spawnerParent != null && j < this.objectToSpawnInParent.spawnerParent.childCount)
		{
			GameObject g2 = this.objectToSpawnInParent.spawnerParent.GetChild(j).gameObject;
			if (g2 && g2.activeSelf)
			{
				this.AppearGameObject(g2, false);
			}
			j++;
		}
		yield break;
	}

	// Token: 0x06003F92 RID: 16274 RVA: 0x00110F88 File Offset: 0x0010F188
	private void Spawn()
	{
		if (this.Hide)
		{
			base.StartCoroutine(this.Disappearance());
		}
		else if (this.instantSpawn)
		{
			base.StartCoroutine(this.SpawnObjectInstant());
		}
		else
		{
			base.StartCoroutine(this.SpawnObject());
		}
	}

	// Token: 0x06003F93 RID: 16275 RVA: 0x00110FDC File Offset: 0x0010F1DC
	private IEnumerator SpawnObject()
	{
		yield return new WaitForSeconds(this.delayToSpawn);
		this._spawnObjects = true;
		this._spawnObjectWithoutParent = true;
		if (!this._canStart)
		{
			this._canStart = true;
		}
		yield break;
	}

	// Token: 0x06003F94 RID: 16276 RVA: 0x00110FF8 File Offset: 0x0010F1F8
	private IEnumerator SpawnObjectInstant()
	{
		yield return new WaitForSeconds(this.delayToSpawn);
		for (int i = 0; i < this.objectsToSpawn.Count; i++)
		{
			GameObject g = this.objectsToSpawn[i].spawner;
			if (g && !g.activeSelf)
			{
				this.AppearGameObject(g, true);
			}
		}
		int j = 0;
		while (!this.Hide && this.objectToSpawnInParent != null && this.objectToSpawnInParent.spawnerParent != null && j < this.objectToSpawnInParent.spawnerParent.childCount)
		{
			GameObject g2 = this.objectToSpawnInParent.spawnerParent.GetChild(j).gameObject;
			if (g2 && !g2.activeSelf)
			{
				this.AppearGameObject(g2, true);
			}
			j++;
		}
		yield break;
	}

	// Token: 0x06003F95 RID: 16277 RVA: 0x00111014 File Offset: 0x0010F214
	private void RestorePosition(GameObject g)
	{
		iTween.MoveBy(g, iTween.Hash(new object[]
		{
			"amount",
			-Vector3.up * 0.5f,
			"time",
			0.5f
		}));
	}

	// Token: 0x06003F96 RID: 16278 RVA: 0x0011106C File Offset: 0x0010F26C
	private void OnEnableObject(GameObject obj, bool enabled)
	{
		if (this.PlayEffects)
		{
			if (obj != null)
			{
				obj.SetActive(enabled);
			}
		}
		else if (obj != null)
		{
			obj.SetActive(enabled);
			if (obj.GetComponent<CherryPrefab>())
			{
				Vector3 localScale = obj.transform.localScale;
				obj.transform.localScale = Vector3.zero;
				iTween.MoveBy(obj, iTween.Hash(new object[]
				{
					"amount",
					Vector3.up * 0.5f,
					"oncomplete",
					"RestorePosition",
					"oncompletetarget",
					base.gameObject,
					"time",
					0.5f,
					"oncompleteparams",
					obj
				}));
				iTween.ScaleTo(obj, localScale, 0.25f);
			}
		}
	}

	// Token: 0x06003F97 RID: 16279 RVA: 0x0011115C File Offset: 0x0010F35C
	private void OnDrawGizmosSelected()
	{
		int num = 0;
		while (this.objectsToSpawn != null && num < this.objectsToSpawn.Count)
		{
			if (this.objectsToSpawn[num].spawner)
			{
				this.OndrawElementVisibility(this.objectsToSpawn[num].spawner.transform);
			}
			num++;
		}
	}

	// Token: 0x06003F98 RID: 16280 RVA: 0x001111C8 File Offset: 0x0010F3C8
	private void OndrawElementVisibility(Transform t)
	{
		if (t && t.childCount == 0)
		{
			Gizmos.color = Color.red;
			Gizmos.DrawWireSphere(t.transform.position, 0.5f);
		}
		else
		{
			int num = 0;
			while (t && num < t.childCount)
			{
				this.OndrawElementVisibility(t.GetChild(num));
				num++;
			}
		}
	}

	// Token: 0x06003F99 RID: 16281 RVA: 0x00111240 File Offset: 0x0010F440
	public bool HasInvalidReferences()
	{
		for (int i = 0; i < this.ObjectsToDestroy.objectsToDestroy.Count; i++)
		{
			if (this.ObjectsToDestroy.objectsToDestroy[i] == null)
			{
				return true;
			}
		}
		if (this.ObjectsToDestroy.objectsToDestroy.Count == 0 && this.ObjectsToDestroy.objectsToDestroyInParent == null && base.GetComponent<Collider>() == null)
		{
			return true;
		}
		for (int j = 0; j < this.objectsToSpawn.Count; j++)
		{
			if (this.objectsToSpawn[j].spawner == null)
			{
				return true;
			}
		}
		return this.objectsToSpawn.Count == 0 && this.objectToSpawnInParent.spawnerParent == null;
	}

	// Token: 0x040031F2 RID: 12786
	private const float kTimeAfterAppear = 0.2f;

	// Token: 0x040031F3 RID: 12787
	private bool _firstEnter;

	// Token: 0x040031F4 RID: 12788
	public SpawnObjects.FXSpawn FX;

	// Token: 0x040031F5 RID: 12789
	public bool Hide;

	// Token: 0x040031F6 RID: 12790
	public bool instantSpawn = true;

	// Token: 0x040031F7 RID: 12791
	public float delayToSpawn = 2f;

	// Token: 0x040031F8 RID: 12792
	public SpawnObjects.ObjectToDestroy ObjectsToDestroy;

	// Token: 0x040031F9 RID: 12793
	public List<SpawnObjects.SpawnObjectWithTime> objectsToSpawn = new List<SpawnObjects.SpawnObjectWithTime>();

	// Token: 0x040031FA RID: 12794
	public SpawnObjects.SpawnObjectsInParentWithTime objectToSpawnInParent;

	// Token: 0x040031FB RID: 12795
	public bool PlayEffects = true;

	// Token: 0x040031FC RID: 12796
	public bool EnemyCanActivateTrigger;

	// Token: 0x040031FD RID: 12797
	private SpawnObjects.TypeTriggerSpawn _typeTriggerSpawn;

	// Token: 0x040031FE RID: 12798
	private int _numObjectsDestroyed;

	// Token: 0x040031FF RID: 12799
	private bool _spawnObjects;

	// Token: 0x04003200 RID: 12800
	private bool _spawnObjectWithoutParent;

	// Token: 0x04003201 RID: 12801
	private bool _activateAllChildren;

	// Token: 0x04003202 RID: 12802
	private float _deltaTimeSpawnObjects;

	// Token: 0x04003203 RID: 12803
	private float _deltaTimeSpawnObjectWithoutParent;

	// Token: 0x04003204 RID: 12804
	private int _coinCount = 1;

	// Token: 0x04003205 RID: 12805
	private bool _canStart;

	// Token: 0x020008C7 RID: 2247
	[Serializable]
	public class SpawnObjectWithTime
	{
		// Token: 0x04003206 RID: 12806
		public GameObject spawner;

		// Token: 0x04003207 RID: 12807
		public float timeToSpawn = 2f;
	}

	// Token: 0x020008C8 RID: 2248
	[Serializable]
	public class SpawnObjectsInParentWithTime
	{
		// Token: 0x04003208 RID: 12808
		public Transform spawnerParent;

		// Token: 0x04003209 RID: 12809
		public float timeToSpawn = 0.1f;
	}

	// Token: 0x020008C9 RID: 2249
	[Serializable]
	public class FXSpawn
	{
		// Token: 0x0400320A RID: 12810
		public string FXEnemy = "PFX_CartoonSpawn";

		// Token: 0x0400320B RID: 12811
		public string FxCoin = "PFX_CartoonSpawn";
	}

	// Token: 0x020008CA RID: 2250
	[Serializable]
	public class ObjectToDestroy
	{
		// Token: 0x0400320C RID: 12812
		public bool allObjectsToDestroy = true;

		// Token: 0x0400320D RID: 12813
		public int numObjToDestroy = 1;

		// Token: 0x0400320E RID: 12814
		public List<GameObject> objectsToDestroy = new List<GameObject>();

		// Token: 0x0400320F RID: 12815
		public Transform objectsToDestroyInParent;
	}

	// Token: 0x020008CB RID: 2251
	public enum TypeTriggerSpawn
	{
		// Token: 0x04003211 RID: 12817
		ACTIVATION,
		// Token: 0x04003212 RID: 12818
		DESTRUCTION
	}

	// Token: 0x02000E72 RID: 3698
	// (Invoke) Token: 0x06006F86 RID: 28550
	public delegate void CallbackSpawnObject(GameObject obj);
}
