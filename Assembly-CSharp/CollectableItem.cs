using System;
using System.Collections.Generic;
using DarkTonic.MasterAudio;
using UnityEngine;

// Token: 0x02000C57 RID: 3159
public class CollectableItem : MonoBehaviour
{
	// Token: 0x06005EA4 RID: 24228 RVA: 0x001B3CC8 File Offset: 0x001B1EC8
	private void Start()
	{
		ParticleManager.Instance.CreatePoolParticles(ParticleGroup.ITEMS);
	}

	// Token: 0x06005EA5 RID: 24229 RVA: 0x001B3CD8 File Offset: 0x001B1ED8
	public void Initialize(int itemId, int spawnPoint)
	{
		this.isFake = false;
		this._collectableItemId = itemId;
		this._spawnPoint = spawnPoint;
		this._renderer = base.GetComponentsInChildren<Renderer>();
		this._sphereCollider = base.GetComponentsInChildren<SphereCollider>();
		this._meshCollider = base.GetComponentsInChildren<MeshCollider>();
		this._particleSystems = base.GetComponentsInChildren<ParticleSystem>();
		this._lvlUserState = UserState.Instance.GetLevelUserStateById(UserState.Instance.CurrentLevel);
		this._collectedItemIsCatched = this._lvlUserState.ItemIsCollected(this._collectableItemId, this._spawnPoint);
		if (this._collectedItemIsCatched)
		{
			this.disableColliders();
			this.ChangeMaterial(this._collectedItemIsCatched, false);
		}
	}

	// Token: 0x06005EA6 RID: 24230 RVA: 0x001B3D80 File Offset: 0x001B1F80
	public void Initialize(int spawnPoint)
	{
		this.isFake = true;
		this._spawnPoint = spawnPoint;
		this._renderer = base.GetComponentsInChildren<Renderer>();
		this._sphereCollider = base.GetComponentsInChildren<SphereCollider>();
		this._meshCollider = base.GetComponentsInChildren<MeshCollider>();
		this._particleSystems = base.GetComponentsInChildren<ParticleSystem>();
	}

	// Token: 0x06005EA7 RID: 24231 RVA: 0x001B3DCC File Offset: 0x001B1FCC
	public void InitializeUI(bool picked)
	{
		UnityEngine.Object.Destroy(base.gameObject.GetComponentInChildren<RotateCollectable>());
		this._renderer = base.GetComponentsInChildren<Renderer>();
		this._sphereCollider = base.GetComponentsInChildren<SphereCollider>();
		this._meshCollider = base.GetComponentsInChildren<MeshCollider>();
		this._particleSystems = base.GetComponentsInChildren<ParticleSystem>();
		this.disableColliders();
		this.ChangeMaterial(picked, true);
	}

	// Token: 0x06005EA8 RID: 24232 RVA: 0x001B3E28 File Offset: 0x001B2028
	private void disableColliders()
	{
		for (int i = 0; i < this._sphereCollider.Length; i++)
		{
			this._sphereCollider[i].enabled = false;
		}
		for (int j = 0; j < this._meshCollider.Length; j++)
		{
			this._meshCollider[j].enabled = false;
		}
		for (int k = 0; k < this._particleSystems.Length; k++)
		{
			this._particleSystems[k].Stop();
			this._particleSystems[k].Clear();
		}
	}

	// Token: 0x06005EA9 RID: 24233 RVA: 0x001B3EB8 File Offset: 0x001B20B8
	private void ChangeMaterial(bool catched, bool isUI)
	{
		if (catched)
		{
			for (int i = 0; i < this._renderer.Length; i++)
			{
				this._renderer[i].material = this.catchedMaterial;
			}
		}
	}

	// Token: 0x06005EAA RID: 24234 RVA: 0x001B3EF8 File Offset: 0x001B20F8
	private void PlaceItemUI()
	{
		GameController.instance.GuiMain.ItemsVisualContainer.PlaceItem(this._collectableItemId, this._spawnPoint);
		GameController.instance.GameMode.RemoveElementToGUI(base.gameObject);
		UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x06005EAB RID: 24235 RVA: 0x001B3F48 File Offset: 0x001B2148
	private Vector3 GetSpawnPoint()
	{
		return GameController.instance.GuiMain.ItemsVisualContainer.GetViewportPositionForSpawnItem(this._spawnPoint);
	}

	// Token: 0x06005EAC RID: 24236 RVA: 0x001B3F64 File Offset: 0x001B2164
	private void AddElementToCatched()
	{
		if (!this.isFake)
		{
			List<int> list = new List<int>
			{
				this._spawnPoint
			};
			if (GameController.instance.collectedItemsCatched.Count > 0)
			{
				if (!GameController.instance.collectedItemsCatched.ContainsKey(this._collectableItemId))
				{
					GameController.instance.collectedItemsCatched.Add(this._collectableItemId, list);
				}
				else if (!GameController.instance.collectedItemsCatched[this._collectableItemId].Contains(this._spawnPoint))
				{
					GameController.instance.collectedItemsCatched[this._collectableItemId].AddRange(list);
				}
			}
			else
			{
				GameController.instance.collectedItemsCatched.Add(this._collectableItemId, list);
			}
		}
	}

	// Token: 0x06005EAD RID: 24237 RVA: 0x001B4038 File Offset: 0x001B2238
	private void CatchColletableItem(bool catched)
	{
		GameController.instance.GameMode.SetElementToGUI(base.gameObject);
		ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.ITEM, base.transform.position, -1);
		MasterAudio.PlaySoundAndForget("GPExtraItem", 1f, null, 0f, null);
		this._collectedItemIsCatched = catched;
		this.disableColliders();
		base.transform.ChangeLayerAndChildrens(LayerMask.NameToLayer("InGameUIEffects"));
		CollectableItemEffect collectableItemEffect = base.gameObject.AddComponent<CollectableItemEffect>();
		collectableItemEffect.ForwardCam = this.ForwardCam;
		collectableItemEffect.TimeToPlaceUI = 1.5f;
		collectableItemEffect.RotationSpeed = this.speed;
		collectableItemEffect.SetFinishAction(new OnFinishAction(this.PlaceItemUI));
		collectableItemEffect.SetPositionAction(new CollectableItemEffect.OnCalculateDestPosition(this.GetSpawnPoint));
		UnityEngine.Object.Destroy(base.gameObject.GetComponentInChildren<RotateCollectable>());
		this.AddElementToCatched();
		GameController.instance.GuiMain.ItemsVisualContainer.RemoveObjectAtSpawnPoint(this._spawnPoint);
		GameController.instance.GuiMain.ItemsVisualContainer.ShowAndHide();
	}

	// Token: 0x06005EAE RID: 24238 RVA: 0x001B414C File Offset: 0x001B234C
	private void OnTriggerEnter(Collider other)
	{
		if (!this._collectedItemIsCatched && other.gameObject.tag == "Player")
		{
			Shadow component = base.GetComponent<Shadow>();
			if (component)
			{
				UnityEngine.Object.Destroy(component);
			}
			this.CatchColletableItem(true);
		}
	}

	// Token: 0x04004F5E RID: 20318
	private const float TimeToPlaceUI = 1.5f;

	// Token: 0x04004F5F RID: 20319
	public Material catchedMaterial;

	// Token: 0x04004F60 RID: 20320
	private bool _collectedItemIsCatched;

	// Token: 0x04004F61 RID: 20321
	private LevelUserState _lvlUserState;

	// Token: 0x04004F62 RID: 20322
	private Renderer[] _renderer;

	// Token: 0x04004F63 RID: 20323
	private int _collectableItemId;

	// Token: 0x04004F64 RID: 20324
	private int _spawnPoint;

	// Token: 0x04004F65 RID: 20325
	private SphereCollider[] _sphereCollider;

	// Token: 0x04004F66 RID: 20326
	private MeshCollider[] _meshCollider;

	// Token: 0x04004F67 RID: 20327
	private ParticleSystem[] _particleSystems;

	// Token: 0x04004F68 RID: 20328
	private float speed = 60f;

	// Token: 0x04004F69 RID: 20329
	private float ForwardCam = 19f;

	// Token: 0x04004F6A RID: 20330
	private bool isFake;
}
