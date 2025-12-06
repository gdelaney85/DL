using System;
using System.Collections.Generic;
using DarkTonic.MasterAudio;
using UnityEngine;

// Token: 0x02000C90 RID: 3216
public class SpawnableResource : ISpawnableResource
{
	// Token: 0x06005FAB RID: 24491 RVA: 0x001BA9C0 File Offset: 0x001B8BC0
	protected virtual bool HaveIdToSpawn()
	{
		return this.ItemId != -1;
	}

	// Token: 0x06005FAC RID: 24492 RVA: 0x001BA9D0 File Offset: 0x001B8BD0
	public void Awake()
	{
		this._initialScale = base.transform.localScale;
	}

	// Token: 0x06005FAD RID: 24493 RVA: 0x001BA9E4 File Offset: 0x001B8BE4
	public void SetCallbackPicked(SpawnObjects.CallbackSpawnObject callback)
	{
		this._callbackPicked = (SpawnObjects.CallbackSpawnObject)Delegate.Combine(this._callbackPicked, callback);
	}

	// Token: 0x06005FAE RID: 24494 RVA: 0x001BAA00 File Offset: 0x001B8C00
	public void Start()
	{
		this.Init();
	}

	// Token: 0x06005FAF RID: 24495 RVA: 0x001BAA08 File Offset: 0x001B8C08
	protected virtual void Init()
	{
		if (this.useElementWithoutSpawn)
		{
			if (this.HaveIdToSpawn())
			{
				SpawnResourceData spawnResourceDataForCurrentLevel = GameData.Instance.GetSpawnResourceDataForCurrentLevel(this.ItemId);
				this.Initialize(spawnResourceDataForCurrentLevel.ResourceToSpawn, this.ItemId, null);
			}
			else
			{
				ResourceData resourceData = new ResourceData(this.GetResourcetype(), 1, 0, 0);
				this.Initialize(resourceData, this.ItemId, null);
			}
		}
	}

	// Token: 0x06005FB0 RID: 24496 RVA: 0x001BAA74 File Offset: 0x001B8C74
	public void Initialize(ResourceData resourceData, int itemId, GameObject parentGO)
	{
		this._resourceData = resourceData;
		this._parentGO = parentGO;
		this.ItemId = itemId;
		ParticleManager.Instance.CreatePoolParticles(ParticleGroup.ITEMS);
		this._initialScale *= GameResourcesManager.InGameGetLocalScale(this._resourceData.TypeResource);
		base.transform.localScale = this._initialScale;
	}

	// Token: 0x06005FB1 RID: 24497 RVA: 0x001BAAD4 File Offset: 0x001B8CD4
	protected virtual GameResourcesManager.ResourceType GetResourcetype()
	{
		return GameResourcesManager.ResourceType.GOLD;
	}

	// Token: 0x06005FB2 RID: 24498 RVA: 0x001BAAD8 File Offset: 0x001B8CD8
	protected virtual void OnTriggerEnter(Collider other)
	{
		if (this._firstEnter && other.gameObject.tag == "Player")
		{
			this._firstEnter = false;
			this.IsPicked = true;
			if (this._callbackPicked != null)
			{
				if (base.transform.parent != null)
				{
					this._callbackPicked(base.transform.parent.gameObject);
				}
				else
				{
					this._callbackPicked(base.gameObject);
				}
			}
			if (this._resourceData != null)
			{
				this.CatchCollectableItem(GameResourcesManager.UseLabelToNotificate(this._resourceData.TypeResource), true);
			}
		}
	}

	// Token: 0x06005FB3 RID: 24499 RVA: 0x001BAB8C File Offset: 0x001B8D8C
	protected virtual void StoreInGameController()
	{
		List<ItemCollected> list = null;
		if (GameController.instance.collectedItemsGenericCatched.TryGetValue(this._resourceData.TypeResource, out list))
		{
			list.Add(new ItemCollected(this.ItemId, this._resourceData));
		}
		else
		{
			GameController.instance.collectedItemsGenericCatched[this._resourceData.TypeResource] = new List<ItemCollected>
			{
				new ItemCollected(this.ItemId, this._resourceData)
			};
		}
	}

	// Token: 0x06005FB4 RID: 24500 RVA: 0x001BAC10 File Offset: 0x001B8E10
	protected virtual void AddResource()
	{
	}

	// Token: 0x06005FB5 RID: 24501 RVA: 0x001BAC14 File Offset: 0x001B8E14
	protected virtual void CatchCollectableItem(bool applyLabel = true, bool gotoWidget = true)
	{
		this.DestroyShadow();
		EventDelegate.Execute(this.OnResourcePicked);
		if (base.IsStackEnemy())
		{
			this.StackableEnemy.DestroyElement(base.gameObject);
		}
		GameController.instance.GameMode.SetElementToGUI(base.gameObject);
		ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.ITEM, base.transform.position, -1);
		this.PlayCatchSound();
		this.StoreInGameController();
		this.AddResource();
		if (gotoWidget)
		{
			this.GetFinalPositionWidget();
		}
		CollectableItemEffect collectableItemEffect = base.gameObject.AddComponent<CollectableItemEffect>();
		collectableItemEffect.ForwardCam = this._forwardCam;
		collectableItemEffect.TimeToPlaceUI = 1.5f;
		collectableItemEffect.RotationSpeed = this._speed;
		collectableItemEffect.SetFinishAction(new OnFinishAction(this.PlaceItem));
		collectableItemEffect.SetPositionAction(new CollectableItemEffect.OnCalculateDestPosition(this.PositionWidget));
		if (gotoWidget)
		{
			GameController.instance.GuiMain.ItemsGenericVisualContainer.KTimeShown = 1.25f;
			GameController.instance.GuiMain.ItemsGenericVisualContainer.ShowAndHide();
		}
		if (applyLabel)
		{
			this.ShowLabelInfoIfNeeded();
		}
		base.transform.ChangeLayerAndChildrens(LayerMask.NameToLayer("InGameUIEffects"));
	}

	// Token: 0x06005FB6 RID: 24502 RVA: 0x001BAD44 File Offset: 0x001B8F44
	private void DestroyShadow()
	{
		Shadow component = base.GetComponent<Shadow>();
		if (component)
		{
			UnityEngine.Object.Destroy(component);
		}
	}

	// Token: 0x06005FB7 RID: 24503 RVA: 0x001BAD6C File Offset: 0x001B8F6C
	protected virtual void PlayCatchSound()
	{
		MasterAudio.PlaySoundAndForget("GPExtraItem", 1f, null, 0f, null);
	}

	// Token: 0x06005FB8 RID: 24504 RVA: 0x001BAD98 File Offset: 0x001B8F98
	protected virtual void ShowLabelInfoIfNeeded()
	{
		GameObject gameObject = UnityEngine.Object.Instantiate(Resources.Load("LabelCollectedResource")) as GameObject;
		gameObject.transform.parent = GameController.instance.GuiManager.containerAppearCollectedGem.transform;
		gameObject.transform.localPosition = Vector3.zero;
		gameObject.transform.localScale = Vector3.one;
		gameObject.transform.localRotation = Quaternion.identity;
		UILabel component = gameObject.GetComponent<UILabel>();
		if (component != null)
		{
			component.SetText(string.Concat(new object[]
			{
				"+",
				this._resourceData.Value,
				" ",
				GameResourcesManager.GetResourceLocalized(this._resourceData)
			}), false);
		}
	}

	// Token: 0x06005FB9 RID: 24505 RVA: 0x001BAE60 File Offset: 0x001B9060
	protected virtual void PlaceItem()
	{
		if (GameController.instance && GameController.instance.GuiMain)
		{
			string uiprefab = GameResourcesManager.GetUIPrefab(this._resourceData.TypeResource, 0);
			if (!string.IsNullOrEmpty(uiprefab))
			{
				GameObject gameObject = UnityEngine.Object.Instantiate(Resources.Load(uiprefab)) as GameObject;
				gameObject.transform.localScale = base.transform.localScale;
				GameController.instance.GuiMain.ItemsGenericVisualContainer.ShowCollectableItemInWidget(gameObject, this._widget);
				GameController.instance.GameMode.RemoveElementToGUI(base.gameObject);
				this.AddExperience();
			}
		}
		UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x06005FBA RID: 24506 RVA: 0x001BAF18 File Offset: 0x001B9118
	private void OnDestroy()
	{
		if (this._parentGO != null)
		{
			UnityEngine.Object.Destroy(this._parentGO);
		}
	}

	// Token: 0x06005FBB RID: 24507 RVA: 0x001BAF38 File Offset: 0x001B9138
	protected virtual void AddExperience()
	{
	}

	// Token: 0x06005FBC RID: 24508 RVA: 0x001BAF3C File Offset: 0x001B913C
	private void GetFinalPositionWidget()
	{
		this._widget = GameController.instance.GuiMain.ItemsGenericVisualContainer.GetGameObjectCurrentNewWidget();
	}

	// Token: 0x06005FBD RID: 24509 RVA: 0x001BAF58 File Offset: 0x001B9158
	protected virtual Vector3 PositionWidget()
	{
		if (GameController.instance && GameController.instance.GuiMain && GameController.instance.GuiMain.ItemsGenericVisualContainer)
		{
			return GameController.instance.GuiMain.ItemsGenericVisualContainer.GetViewportPositionForSpawnItem(this._widget);
		}
		return Vector3.zero;
	}

	// Token: 0x040050AF RID: 20655
	private const float _timeToPlaceUI = 1.5f;

	// Token: 0x040050B0 RID: 20656
	[HideInInspector]
	public bool IsPicked;

	// Token: 0x040050B1 RID: 20657
	[HideInInspector]
	public ResourceData _resourceData;

	// Token: 0x040050B2 RID: 20658
	public bool useElementWithoutSpawn;

	// Token: 0x040050B3 RID: 20659
	public int ItemId = -1;

	// Token: 0x040050B4 RID: 20660
	public List<EventDelegate> OnResourcePicked;

	// Token: 0x040050B5 RID: 20661
	protected GameObject _parentGO;

	// Token: 0x040050B6 RID: 20662
	private float _speed = 60f;

	// Token: 0x040050B7 RID: 20663
	private float _forwardCam = 19f;

	// Token: 0x040050B8 RID: 20664
	private bool _firstEnter = true;

	// Token: 0x040050B9 RID: 20665
	private GameObject _widget;

	// Token: 0x040050BA RID: 20666
	private Vector3 _initialScale;

	// Token: 0x040050BB RID: 20667
	private SpawnObjects.CallbackSpawnObject _callbackPicked;
}
