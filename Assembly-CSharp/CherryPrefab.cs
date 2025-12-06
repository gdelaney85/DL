using System;
using SocialPoint.ObjectPool;
using UnityEngine;

// Token: 0x02000C4A RID: 3146
public class CherryPrefab : StackableElement
{
	// Token: 0x17000B28 RID: 2856
	// (set) Token: 0x06005E68 RID: 24168 RVA: 0x001B2544 File Offset: 0x001B0744
	public bool FollowTarget
	{
		set
		{
			if (value)
			{
				this._firstEnter = false;
				this._followTime = 0f;
				this._counterToDisappear = true;
			}
			this._FollowingTarget = value;
		}
	}

	// Token: 0x06005E69 RID: 24169 RVA: 0x001B2578 File Offset: 0x001B0778
	private void Start()
	{
		ParticleManager.Instance.CreatePoolParticles(ParticleGroup.COINS);
	}

	// Token: 0x06005E6A RID: 24170 RVA: 0x001B2588 File Offset: 0x001B0788
	private void OnEnable()
	{
		this._counterToDisappear = false;
		this._firstEnter = true;
		this._deltaParticle = -1f;
		this._maxDeltaParticle = 1f;
		this._FollowingTarget = false;
		base.transform.rotation = Quaternion.LookRotation(Vector3.forward);
		base.transform.Rotate(Vector3.up * base.transform.position.magnitude * 15f);
		if (this.typeItem == CherryPrefab.TypeItem.Gem && UserState.Instance.GetLevelUserStateById(UserState.Instance.CurrentLevel).ExistGem(this.idGem))
		{
			UnityEngine.Object.Destroy(base.gameObject);
		}
		if (base.GetComponent<Collider>())
		{
			UnityEngine.Object.Destroy(base.GetComponent<Collider>());
		}
		if (this.shouldRaise)
		{
			this.destY = base.transform.position.y + 2f;
		}
		else
		{
			this.destY = base.transform.position.y;
		}
		if (this.hasShadow && !ScreenResolution.Instance.IsLowResolution)
		{
			this.AddShadow();
		}
	}

	// Token: 0x06005E6B RID: 24171 RVA: 0x001B26C8 File Offset: 0x001B08C8
	private void Update()
	{
		if (this.Owner != null)
		{
			if (base.IsStackEnemy())
			{
				this.StackableEnemy.DestroyElement(base.gameObject);
			}
			this.Follow();
		}
		else if (this._owner != null)
		{
			if (base.IsStackEnemy())
			{
				this.StackableEnemy.DestroyElement(base.gameObject);
			}
			this.Follow();
		}
		else if (IGameController.IGCInstance && IGameController.IGCInstance.LevelStarted && !IGameController.IGCInstance.LevelEnded && this.CanPickUp)
		{
			for (int i = 0; i < IGameController.IGCInstance.ProxyPlayers.Count; i++)
			{
				ProxyPlayer proxyPlayer = IGameController.IGCInstance.ProxyPlayers[i];
				if (Vector3.SqrMagnitude(base.transform.position - proxyPlayer.GetDragon().gameObject.transform.position) <= this.FollowDistanceSqrt)
				{
					this.PlayerEntersPickZones(proxyPlayer);
				}
			}
		}
		if (this.isRotateAround && this.objectToRotate)
		{
			float angle = 36f * Time.deltaTime;
			base.transform.RotateAround(this.objectToRotate.transform.position, this.objectToRotate.transform.up, angle);
		}
		if (this._deltaParticle >= 0f)
		{
			this._deltaParticle += Time.deltaTime;
			if (this._deltaParticle >= this._maxDeltaParticle)
			{
				this._deltaParticle = -1f;
				if (base.gameObject.name.Contains("Coin_pool"))
				{
					this.RecicleCoin();
				}
				else
				{
					UnityEngine.Object.Destroy(base.gameObject, 1f);
				}
			}
		}
		float num = Time.deltaTime * 100f;
		if (this._FollowingTarget)
		{
			num *= 7f;
		}
		if (this.rotateY)
		{
			base.transform.Rotate(new Vector3(0f, num, 0f));
		}
		else
		{
			base.transform.Rotate(new Vector3(0f, 0f, num));
		}
		if (this.shouldRaise && base.transform.position.y < this.destY)
		{
			base.transform.position = base.transform.position + Vector3.forward * Time.deltaTime;
		}
	}

	// Token: 0x06005E6C RID: 24172 RVA: 0x001B2964 File Offset: 0x001B0B64
	private void RecicleCoin()
	{
		ChestItemThrowPhysics component = base.GetComponent<ChestItemThrowPhysics>();
		if (component)
		{
			UnityEngine.Object.Destroy(component);
		}
		this.hasShadow = false;
		this._owner = null;
		this.Owner = null;
		this.FollowTarget = false;
		this._followTime = 0f;
		base.gameObject.Recycle();
	}

	// Token: 0x06005E6D RID: 24173 RVA: 0x001B29BC File Offset: 0x001B0BBC
	private void Follow()
	{
		if (this._FollowingTarget)
		{
			ChestItemThrowPhysics component = base.GetComponent<ChestItemThrowPhysics>();
			if (component)
			{
				UnityEngine.Object.Destroy(component);
			}
			this._followTime += Time.deltaTime;
			Vector3 vector = Vector3.zero;
			if (this.Owner != null)
			{
				vector = this.Owner.GetDragon().transform.position + Vector3.up * 0.5f - base.transform.position;
			}
			else if (this._owner != null)
			{
				vector = this._owner.transform.position + Vector3.up * 0.5f - base.transform.position;
			}
			Vector3 vector2 = this.FollowAntiForce;
			vector2 += vector.normalized * this._followTime * this.kFollowForce;
			vector2 *= Time.deltaTime;
			if (vector2.sqrMagnitude > vector.sqrMagnitude)
			{
				vector2 = vector;
			}
			base.transform.position += vector2;
			if (vector.sqrMagnitude < 0.5f)
			{
				this.CherryPicked();
			}
			else if (this._followTime > 4f)
			{
				this.CherryPicked();
			}
		}
		else if (this._counterToDisappear)
		{
			this._followTime += Time.deltaTime;
			if (this._followTime > 4f)
			{
				this.CherryPicked();
			}
		}
	}

	// Token: 0x06005E6E RID: 24174 RVA: 0x001B2B64 File Offset: 0x001B0D64
	private void PlayerEntersPickZones(GameObject owner)
	{
		if (this._firstEnter)
		{
			this.FollowTarget = true;
			Vector3 a = base.transform.position - owner.transform.position;
			a.y = Mathf.Max(0f, a.y);
			this.FollowAntiForce = a + Vector3.up * UnityEngine.Random.Range(0.3f, 0.6f) + Vector3.right * UnityEngine.Random.Range(-0.5f, 0.5f) + Vector3.forward * UnityEngine.Random.Range(-0.5f, 0.5f);
			this.FollowAntiForce = this.FollowAntiForce.normalized * this.kAntiForce;
			this._owner = owner;
			this._followTime = 0f;
			ChestItemThrowPhysics component = base.GetComponent<ChestItemThrowPhysics>();
			if (component)
			{
				UnityEngine.Object.Destroy(component);
			}
			if (this.hasShadow && !ScreenResolution.Instance.IsLowResolution)
			{
				Shadow component2 = base.GetComponent<Shadow>();
				if (component2 != null)
				{
					component2.DestroyShadow();
				}
			}
		}
	}

	// Token: 0x06005E6F RID: 24175 RVA: 0x001B2C94 File Offset: 0x001B0E94
	private void PlayerEntersPickZones(ProxyPlayer owner)
	{
		if (this._firstEnter)
		{
			this.FollowTarget = true;
			Vector3 a = base.transform.position - owner.GetDragon().transform.position;
			a.y = Mathf.Max(0f, a.y);
			this.FollowAntiForce = a + Vector3.up * UnityEngine.Random.Range(0.3f, 0.6f) + Vector3.right * UnityEngine.Random.Range(-0.5f, 0.5f) + Vector3.forward * UnityEngine.Random.Range(-0.5f, 0.5f);
			this.FollowAntiForce = this.FollowAntiForce.normalized * this.kAntiForce;
			this.Owner = owner;
			this._followTime = 0f;
			ChestItemThrowPhysics component = base.GetComponent<ChestItemThrowPhysics>();
			if (component)
			{
				UnityEngine.Object.Destroy(component);
			}
			if (this.hasShadow && !ScreenResolution.Instance.IsLowResolution)
			{
				Shadow component2 = base.GetComponent<Shadow>();
				if (component2 != null)
				{
					component2.DestroyShadow();
				}
			}
		}
	}

	// Token: 0x06005E70 RID: 24176 RVA: 0x001B2DC8 File Offset: 0x001B0FC8
	public void CherryPicked()
	{
		this.FollowTarget = false;
		this._counterToDisappear = false;
		if (!ScreenResolution.Instance.IsLowResolution)
		{
			ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.COIN, base.transform.position, -1);
		}
		this._deltaParticle = 0f;
		if (this.typeItem == CherryPrefab.TypeItem.Coin)
		{
			if (GameController.instance)
			{
				if (this.Owner != null && this.Owner.GetDragon().CompareTag("Player"))
				{
					DragonCharacterController component = this.Owner.GetDragon().GetComponent<DragonCharacterController>();
					if (!component.GetLifePlayer().Dead)
					{
						GameController.instance.CoinPicked();
					}
				}
				else if (this._owner != null && this._owner.CompareTag("Player"))
				{
					DragonCharacterController component2 = this._owner.GetComponent<DragonCharacterController>();
					if (!component2.GetLifePlayer().Dead)
					{
						GameController.instance.CoinPicked();
					}
				}
			}
			IGameController.IGCInstance.PlaySoundCoin();
		}
		if (base.gameObject.name.Contains("Coin_pool"))
		{
			this.RecicleCoin();
		}
		else if (base.gameObject.name.Contains("Coin"))
		{
			UnityEngine.Object.Destroy(base.gameObject);
		}
		else
		{
			base.gameObject.SetActive(false);
		}
	}

	// Token: 0x06005E71 RID: 24177 RVA: 0x001B2F38 File Offset: 0x001B1138
	public void ChangeMaterialToPuff()
	{
		MeshRenderer[] componentsInChildren = base.transform.GetComponentsInChildren<MeshRenderer>(true);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			if (componentsInChildren[i] != null && !componentsInChildren[i].name.Contains("DL_CustomQuad"))
			{
				componentsInChildren[i].sharedMaterial = (Material)Resources.Load(ResourcesFolderPathHelper.GetFullPath("Coin_Special", ResourcesFolderPathHelper.COINS));
			}
		}
	}

	// Token: 0x06005E72 RID: 24178 RVA: 0x001B2FAC File Offset: 0x001B11AC
	public void AddShadow()
	{
		if (!base.GetComponent<Shadow>())
		{
			Shadow shadow = base.gameObject.AddComponent<Shadow>();
			shadow.Scale = 0.5f;
			shadow.shadowMaterial = (Resources.Load("shadowCoin", typeof(Material)) as Material);
			shadow.AttachToParent = true;
			shadow.OnReload();
			shadow.RotateShadow(90f);
		}
	}

	// Token: 0x06005E73 RID: 24179 RVA: 0x001B3018 File Offset: 0x001B1218
	public static GameObject Spawn(Vector3 position, bool followTarget, GameObject target, ProxyPlayer targetProxy = null)
	{
		GameObject gameObject = ParticleManager.Instance.SpawnCoin(position);
		if (gameObject != null)
		{
			CherryPrefab component = gameObject.GetComponent<CherryPrefab>();
			if (component != null)
			{
				component.hasShadow = false;
				component._owner = target;
				component.Owner = targetProxy;
				if (targetProxy != null)
				{
					component.PlayerEntersPickZones(targetProxy);
				}
				else if (target != null)
				{
					component.PlayerEntersPickZones(target);
				}
			}
		}
		return gameObject;
	}

	// Token: 0x06005E74 RID: 24180 RVA: 0x001B308C File Offset: 0x001B128C
	public static GameObject Spawn(Vector3 position)
	{
		GameObject gameObject = ParticleManager.Instance.SpawnCoin(position);
		if (gameObject != null)
		{
			CherryPrefab component = gameObject.GetComponent<CherryPrefab>();
			if (component != null)
			{
				component.hasShadow = false;
			}
		}
		return gameObject;
	}

	// Token: 0x06005E75 RID: 24181 RVA: 0x001B30CC File Offset: 0x001B12CC
	public void SetParent(Transform parent)
	{
		this._parent = parent;
	}

	// Token: 0x06005E76 RID: 24182 RVA: 0x001B30D8 File Offset: 0x001B12D8
	private void OnDestroy()
	{
		if (this._parent != null)
		{
			UnityEngine.Object.Destroy(this._parent.gameObject);
		}
		Shadow component = base.GetComponent<Shadow>();
		if (component)
		{
			UnityEngine.Object.Destroy(component);
		}
	}

	// Token: 0x04004F0A RID: 20234
	public const string CoinPoolName = "Coin_pool";

	// Token: 0x04004F0B RID: 20235
	private const float kMaxTimeToEffectPicked = 4f;

	// Token: 0x04004F0C RID: 20236
	private const float kPickDistanceSqrt = 0.5f;

	// Token: 0x04004F0D RID: 20237
	private float FollowDistanceSqrt = 5.0625f;

	// Token: 0x04004F0E RID: 20238
	public bool shouldRaise = true;

	// Token: 0x04004F0F RID: 20239
	public bool rotateY;

	// Token: 0x04004F10 RID: 20240
	public bool applyShadow = true;

	// Token: 0x04004F11 RID: 20241
	public bool shadowToParent;

	// Token: 0x04004F12 RID: 20242
	public bool isRotateAround;

	// Token: 0x04004F13 RID: 20243
	public float distanceToHeight = 10f;

	// Token: 0x04004F14 RID: 20244
	public GameObject objectToRotate;

	// Token: 0x04004F15 RID: 20245
	public bool hasShadow = true;

	// Token: 0x04004F16 RID: 20246
	public int idGem;

	// Token: 0x04004F17 RID: 20247
	public CherryPrefab.TypeItem typeItem;

	// Token: 0x04004F18 RID: 20248
	[HideInInspector]
	public bool CanPickUp = true;

	// Token: 0x04004F19 RID: 20249
	private float destY;

	// Token: 0x04004F1A RID: 20250
	private float _deltaParticle;

	// Token: 0x04004F1B RID: 20251
	private float _maxDeltaParticle;

	// Token: 0x04004F1C RID: 20252
	private bool _firstEnter;

	// Token: 0x04004F1D RID: 20253
	private bool _FollowingTarget;

	// Token: 0x04004F1E RID: 20254
	private Transform _parent;

	// Token: 0x04004F1F RID: 20255
	private float kAntiForce = 15f;

	// Token: 0x04004F20 RID: 20256
	private float kFollowForce = 100f;

	// Token: 0x04004F21 RID: 20257
	private Vector3 FollowAntiForce = Vector3.zero;

	// Token: 0x04004F22 RID: 20258
	private float _followTime;

	// Token: 0x04004F23 RID: 20259
	private bool _counterToDisappear;

	// Token: 0x04004F24 RID: 20260
	public GameObject _owner;

	// Token: 0x04004F25 RID: 20261
	[HideInInspector]
	public ProxyPlayer Owner;

	// Token: 0x02000C4B RID: 3147
	public enum TypeItem
	{
		// Token: 0x04004F27 RID: 20263
		Coin,
		// Token: 0x04004F28 RID: 20264
		Life,
		// Token: 0x04004F29 RID: 20265
		Gem
	}
}
