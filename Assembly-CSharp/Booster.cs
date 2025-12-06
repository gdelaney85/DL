using System;
using DarkTonic.MasterAudio;
using UnityEngine;

// Token: 0x02000C43 RID: 3139
public class Booster : ISpawnableResource
{
	// Token: 0x06005E30 RID: 24112 RVA: 0x001AFFD0 File Offset: 0x001AE1D0
	public void SetInLevel(bool inLevel)
	{
		this._inLevel = inLevel;
	}

	// Token: 0x06005E31 RID: 24113 RVA: 0x001AFFDC File Offset: 0x001AE1DC
	public override StackableElementType GetStackElement()
	{
		return StackableElementType.BOOSTER;
	}

	// Token: 0x06005E32 RID: 24114 RVA: 0x001AFFE0 File Offset: 0x001AE1E0
	public override bool IsBooster()
	{
		return true;
	}

	// Token: 0x17000B27 RID: 2855
	// (get) Token: 0x06005E33 RID: 24115 RVA: 0x001AFFE4 File Offset: 0x001AE1E4
	// (set) Token: 0x06005E34 RID: 24116 RVA: 0x001AFFEC File Offset: 0x001AE1EC
	private bool IsWaitingForRespawn { get; set; }

	// Token: 0x06005E35 RID: 24117 RVA: 0x001AFFF8 File Offset: 0x001AE1F8
	public void PlayerCreatedPowerupWithId(PowerUpItem item)
	{
		this.IsAffectedByGravity = true;
		this.GravityForceMultiplier = 0.3f;
		this._goToDragon = true;
		this._goToDragonTimer = 0f;
		this._powerUpItem = item;
		this._startPosition = IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().transform.position + Vector3.up * 3f;
		if (item.Id == GameData.Instance.GetItemByType(PowerUpType.HEALTH).Id)
		{
			IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().DragonCollisionController.SetInmuneUsingPotion(true);
		}
	}

	// Token: 0x06005E36 RID: 24118 RVA: 0x001B009C File Offset: 0x001AE29C
	private void OnEnable()
	{
		this._powerUpItem = GameData.Instance.ItemManager.FindPowerUpByTypeAndCategory(this.PowerUpType, PowerUpCategory.PREMIUM);
		this._initialize = base.GetComponentInParent<InitializeBooster>();
	}

	// Token: 0x06005E37 RID: 24119 RVA: 0x001B00D4 File Offset: 0x001AE2D4
	private void Update()
	{
		if (this._initialize.gameObject != null)
		{
			this._initialize.RendererObject.transform.Rotate(Vector3.forward * 360f * Time.deltaTime * -0.25f);
		}
		this.ComputeRespawn(Time.deltaTime);
	}

	// Token: 0x06005E38 RID: 24120 RVA: 0x001B013C File Offset: 0x001AE33C
	private void ComputeRespawn(float deltaTime)
	{
		if (!this.IsWaitingForRespawn)
		{
			return;
		}
		this._elapsedTimeSincePickUp += deltaTime;
		if (this._elapsedTimeSincePickUp >= this._powerUpRespawnTime)
		{
			this.EnablePowerUp();
		}
	}

	// Token: 0x06005E39 RID: 24121 RVA: 0x001B0170 File Offset: 0x001AE370
	private void OnTriggerEnter(Collider other)
	{
		if (IGameController.IGCInstance && IGameController.IGCInstance.LevelStarted && (other.CompareTag("Player") || other.CompareTag("PlayerBot")))
		{
			DragonCharacterController component = other.GetComponent<DragonCharacterController>();
			if (component == null)
			{
				return;
			}
			if (GameController.instance)
			{
				if (base.IsStackEnemy())
				{
					this.StackableEnemy.DestroyElement(base.transform.parent.gameObject);
				}
				GameController.instance._itemPickedCounter++;
				if (this.PowerUpType == PowerUpType.HEALTH)
				{
					GameController.instance._itemPickedPotionHpCounter++;
				}
				ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.BOOSTERTAKEN, base.transform.position, -1);
			}
			if (this.IsWaitingForRespawn)
			{
				return;
			}
			if (this.CanCatchItemToUI())
			{
				this.CatchItemToUI();
				component.PowerUpDragonController.ProcessPickedUpPowerUp(this._powerUpItem, this._inLevel);
				return;
			}
			MasterAudio.PlaySoundAndForget("GPPowerUpPicked", 1f, null, 0f, null);
			SkillEffect component2 = other.GetComponent<SkillEffect>();
			if (component2)
			{
				bool reload = component.PowerUpDragonController.PowerUpControllerRef.CurrentActivePowerup == null || (component.PowerUpDragonController.PowerUpControllerRef.CurrentActivePowerup != null && component.PowerUpDragonController.PowerUpControllerRef.CurrentActivePowerup.ItemType != this._powerUpItem.ItemType);
				component2.CheckSkillsDragon(this._powerUpItem, reload);
			}
			component.PowerUpDragonController.PickedUpPowerUpWithId(this._powerUpItem, this._inLevel);
			this._initialize.gameObject.DestroyAfterThisSeconds(0.2f);
			if (component == IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon())
			{
				GameController.instance.AddExperience(GAMEPLAY_ITEM.BOOSTER_COLLECT);
				GameObject gameObject = UnityEngine.Object.Instantiate(Resources.Load("PanelBooster")) as GameObject;
				gameObject.transform.parent = GameController.instance.GuiManager.containerAppearCollectedGem.transform;
				gameObject.transform.localPosition = Vector3.zero;
				gameObject.transform.localScale = Vector3.one;
				gameObject.transform.localRotation = Quaternion.identity;
				UILabel component3 = gameObject.GetComponent<UILabel>();
				if (component3 != null)
				{
					component3.SetKey("tid_booster_message", false, new string[]
					{
						this._powerUpItem.Name,
						"activated"
					});
				}
				if (this._powerUpItem.ItemType == PowerUpType.ATTACK && TutorialManager.Instance.CheckIsLoadTutorials(false, TutorialManager.Tutorials.BOOSTER_ATTACK, new TutorialManager.CallBackEndTutorial(this.EnableDragon)))
				{
					component.GetInputController().IgnoreInput = true;
				}
			}
		}
	}

	// Token: 0x06005E3A RID: 24122 RVA: 0x001B0444 File Offset: 0x001AE644
	private void CatchItemToUI()
	{
		this._initialize.transform.ChangeLayerAndChildrens(LayerMask.NameToLayer("InGameUIEffects"));
		GameController.instance.GameMode.SetElementToGUI(base.gameObject);
		ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.ITEM, base.transform.position, -1);
		if (this.PowerUpType == PowerUpType.HEALTH)
		{
			MasterAudio.PlaySoundAndForget("GPHealthItem", 1f, null, 0f, null);
		}
		else
		{
			MasterAudio.PlaySoundAndForget("GPExtraItem", 1f, null, 0f, null);
		}
		CollectableItemEffect collectableItemEffect = this._initialize.gameObject.AddComponent<CollectableItemEffect>();
		collectableItemEffect.ForwardCam = this._forwardCam;
		collectableItemEffect.TimeToPlaceUI = 1.5f;
		collectableItemEffect.RotationSpeed = this._speed;
		collectableItemEffect.SetFinishAction(new OnFinishAction(this.PlaceItem));
		collectableItemEffect.SetPositionAction(new CollectableItemEffect.OnCalculateDestPosition(this.PositionWidget));
	}

	// Token: 0x06005E3B RID: 24123 RVA: 0x001B0540 File Offset: 0x001AE740
	private void PlaceItem()
	{
		float asFloat = GameData.Instance.GetGlobalByKey("life_to_gain_by_potion", "0").AsFloat;
		int num = 0;
		int dragonId = (!OverrideDragonHelper.NeedOverrideDragon(UserState.Instance.CurrentLevel, ref num)) ? IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().DragonID : UserState.Instance.CurrentDragonID;
		float num2 = UserState.Instance.GetDragonOwnedById(dragonId).MaxHealth();
		int lives = (int)(num2 * asFloat);
		IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().GetLifePlayer().AddHeart(lives);
		if (this._powerUpItem.Id == GameData.Instance.GetItemByType(PowerUpType.HEALTH).Id)
		{
			IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().DragonCollisionController.SetInmuneUsingPotion(false);
		}
		GameController.instance.GameMode.RemoveElementToGUI(base.gameObject);
		UnityEngine.Object.Destroy(this._initialize.gameObject);
	}

	// Token: 0x06005E3C RID: 24124 RVA: 0x001B0638 File Offset: 0x001AE838
	private Vector3 PositionWidget()
	{
		GameObject widget = null;
		if (this.PowerUpType == PowerUpType.HEALTH)
		{
			widget = GameController.instance.GuiMain.LifeDragon.gameObject;
		}
		return GameController.instance.GuiMain.ItemsGenericVisualContainer.GetViewportPositionForSpawnItem(widget);
	}

	// Token: 0x06005E3D RID: 24125 RVA: 0x001B0680 File Offset: 0x001AE880
	private bool CanCatchItemToUI()
	{
		return this.PowerUpType == PowerUpType.HEALTH;
	}

	// Token: 0x06005E3E RID: 24126 RVA: 0x001B068C File Offset: 0x001AE88C
	private void EnableDragon()
	{
		TutorialManager.Instance.EnableDragon(UserState.Instance.CurrentDragonID == 1);
	}

	// Token: 0x06005E3F RID: 24127 RVA: 0x001B06A8 File Offset: 0x001AE8A8
	private void ActivateTutorial()
	{
		GameObject gameObject = GameObject.Find("TutorialAttackController");
		if (gameObject)
		{
			gameObject.GetComponent<TutorialAttackController>().StartTutorial();
		}
	}

	// Token: 0x06005E40 RID: 24128 RVA: 0x001B06D8 File Offset: 0x001AE8D8
	private void ApplyGravityForce()
	{
		if (!this.IsAffectedByGravity)
		{
			return;
		}
		bool flag = PhysicsHelper.CanApplyGravityForce(this._initialize.transform);
		if (flag)
		{
			this.IsAffectedByGravity = false;
		}
		else
		{
			this._initialize.transform.position = new Vector3(this._initialize.transform.position.x, this._initialize.transform.position.y + -4f * Time.fixedDeltaTime * this.GravityForceMultiplier, this._initialize.transform.position.z);
		}
	}

	// Token: 0x06005E41 RID: 24129 RVA: 0x001B0784 File Offset: 0x001AE984
	private void DisablePowerUpForThisSeconds(float time)
	{
		this.IsWaitingForRespawn = true;
		this.SetEnabled(false);
		this._elapsedTimeSincePickUp = 0f;
		this._powerUpRespawnTime = Mathf.Max(0f, time);
	}

	// Token: 0x06005E42 RID: 24130 RVA: 0x001B07BC File Offset: 0x001AE9BC
	private void DisablePowerUpForEver()
	{
		this.IsWaitingForRespawn = false;
		this.SetEnabled(false);
	}

	// Token: 0x06005E43 RID: 24131 RVA: 0x001B07CC File Offset: 0x001AE9CC
	private void EnablePowerUp()
	{
		this.IsWaitingForRespawn = false;
		this.SetEnabled(true);
	}

	// Token: 0x06005E44 RID: 24132 RVA: 0x001B07DC File Offset: 0x001AE9DC
	private void ApplyGoToDragon()
	{
		if (!this._goToDragon)
		{
			return;
		}
		this._goToDragonTimer += Time.deltaTime;
		Vector3 b = IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().transform.position + Vector3.up;
		this._initialize.transform.position = Vector3.Lerp(this._startPosition, b, this._goToDragonTimer);
		if (this._goToDragonTimer > 1f)
		{
			this._goToDragon = false;
		}
	}

	// Token: 0x06005E45 RID: 24133 RVA: 0x001B0864 File Offset: 0x001AEA64
	private void FixedUpdate()
	{
		this.ApplyGravityForce();
		if (this.IsAffectedByGravity)
		{
			this.ApplyGoToDragon();
		}
	}

	// Token: 0x06005E46 RID: 24134 RVA: 0x001B0880 File Offset: 0x001AEA80
	private void SetEnabled(bool isEnabled)
	{
		base.transform.GetComponent<SphereCollider>().enabled = isEnabled;
		this._initialize.RendererObject.SetRecursiveActive(isEnabled);
		this._initialize.Particles.SetRecursiveActive(isEnabled);
	}

	// Token: 0x04004E9C RID: 20124
	private const int kIdPotionHealth = 8;

	// Token: 0x04004E9D RID: 20125
	private const float _timeToPlaceUI = 1.5f;

	// Token: 0x04004E9E RID: 20126
	public PowerUpType PowerUpType;

	// Token: 0x04004E9F RID: 20127
	public PowerUpCategory PowerUpCategory;

	// Token: 0x04004EA0 RID: 20128
	private PowerUpItem _powerUpItem;

	// Token: 0x04004EA1 RID: 20129
	private GameController _gameController;

	// Token: 0x04004EA2 RID: 20130
	private InitializeBooster _initialize;

	// Token: 0x04004EA3 RID: 20131
	public bool IsAffectedByGravity;

	// Token: 0x04004EA4 RID: 20132
	private float GravityForceMultiplier = 1f;

	// Token: 0x04004EA5 RID: 20133
	private bool _goToDragon;

	// Token: 0x04004EA6 RID: 20134
	private float _goToDragonTimer;

	// Token: 0x04004EA7 RID: 20135
	private Vector3 _startPosition = Vector3.zero;

	// Token: 0x04004EA8 RID: 20136
	private float _speed = 60f;

	// Token: 0x04004EA9 RID: 20137
	private float _forwardCam = 19f;

	// Token: 0x04004EAA RID: 20138
	private GameObject _widget;

	// Token: 0x04004EAB RID: 20139
	private float _elapsedTimeSincePickUp;

	// Token: 0x04004EAC RID: 20140
	private float _powerUpRespawnTime;

	// Token: 0x04004EAD RID: 20141
	private bool _inLevel = true;
}
