using System;
using System.Collections;
using System.Collections.Generic;
using SocialPoint.ObjectPool;
using SocialPoint.Utils;
using UnityEngine;

// Token: 0x02000CB3 RID: 3251
public class ParticleManager : MonoBehaviour
{
	// Token: 0x17000B2E RID: 2862
	// (get) Token: 0x0600603C RID: 24636 RVA: 0x001BE77C File Offset: 0x001BC97C
	public Dictionary<ParticleManager.ParticleType, string> ParticleDict
	{
		get
		{
			return this._particleDict;
		}
	}

	// Token: 0x17000B2F RID: 2863
	// (get) Token: 0x0600603D RID: 24637 RVA: 0x001BE784 File Offset: 0x001BC984
	public Dictionary<ParticleGroup, List<ParticlePool>> ParticlesGroup
	{
		get
		{
			return this._particlesGroup;
		}
	}

	// Token: 0x17000B30 RID: 2864
	// (get) Token: 0x0600603E RID: 24638 RVA: 0x001BE78C File Offset: 0x001BC98C
	public static ParticleManager Instance
	{
		get
		{
			if (ParticleManager._instance == null)
			{
				GameObject gameObject = new GameObject("_ParticleManager");
				ParticleManager._instance = gameObject.AddComponent<ParticleManager>();
			}
			return ParticleManager._instance;
		}
	}

	// Token: 0x0600603F RID: 24639 RVA: 0x001BE7C4 File Offset: 0x001BC9C4
	private void Awake()
	{
		this.CreateDefaultParticles();
		this.SetupParticleGroups();
		base.StartCoroutine(this.RecycleIfNotAlive());
	}

	// Token: 0x06006040 RID: 24640 RVA: 0x001BE7EC File Offset: 0x001BC9EC
	private void SetupParticleGroups()
	{
		this._particlesGroup.Add(ParticleGroup.COINS, new List<ParticlePool>
		{
			new ParticlePool(ParticleManager.ParticleType.COIN, ParticleManager.MediumPoolSize),
			new ParticlePool(ParticleManager.ParticleType.SPAWN_COIN, ParticleManager.MediumPoolSize)
		});
		this._particlesGroup.Add(ParticleGroup.ENEMIES, new List<ParticlePool>
		{
			new ParticlePool(ParticleManager.ParticleType.ENEMY_DIE, ParticleManager.MediumPoolSize),
			new ParticlePool(ParticleManager.ParticleType.ENEMY_STARS1, ParticleManager.MediumPoolSize),
			new ParticlePool(ParticleManager.ParticleType.SPAWN_ENEMY, ParticleManager.MediumPoolSize),
			new ParticlePool(ParticleManager.ParticleType.EXPLOSION_BOMB, ParticleManager.MediumPoolSize),
			new ParticlePool(ParticleManager.ParticleType.PARTICLE_SMASH, ParticleManager.MediumPoolSize)
		});
		this._particlesGroup.Add(ParticleGroup.FRUITS_CLOCKS, new List<ParticlePool>
		{
			new ParticlePool(ParticleManager.ParticleType.ITEM, ParticleManager.MediumPoolSize),
			new ParticlePool(ParticleManager.ParticleType.FRUIT_GUI, ParticleManager.MediumPoolSize)
		});
		this._particlesGroup.Add(ParticleGroup.EGGS, new List<ParticlePool>
		{
			new ParticlePool(ParticleManager.ParticleType.EGG, ParticleManager.LowPoolSize)
		});
		this._particlesGroup.Add(ParticleGroup.ITEMS, new List<ParticlePool>
		{
			new ParticlePool(ParticleManager.ParticleType.ITEM, ParticleManager.MediumPoolSize),
			new ParticlePool(ParticleManager.ParticleType.GET_OBJECT_COIN, ParticleManager.MediumPoolSize)
		});
		this._particlesGroup.Add(ParticleGroup.WALL_CANNONS, new List<ParticlePool>
		{
			new ParticlePool(ParticleManager.ParticleType.CANNON_WALL_SHOT, ParticleManager.MediumPoolSize),
			new ParticlePool(ParticleManager.ParticleType.CANNON_WALL_BALL, ParticleManager.MediumPoolSize),
			new ParticlePool(ParticleManager.ParticleType.CANNON_WALL_BALL_EXPLOSION, ParticleManager.MediumPoolSize),
			new ParticlePool(ParticleManager.ParticleType.CANNON_WALL_BALL_EXPLOSION_AIR, ParticleManager.MediumPoolSize),
			new ParticlePool(ParticleManager.ParticleType.SPAWN, ParticleManager.MediumPoolSize)
		});
		this._particlesGroup.Add(ParticleGroup.TENTACLES, new List<ParticlePool>
		{
			new ParticlePool(ParticleManager.ParticleType.TENTACLE_HIT, ParticleManager.LowPoolSize),
			new ParticlePool(ParticleManager.ParticleType.TENTACLE_EMERGE, ParticleManager.MediumPoolSize)
		});
		this._particlesGroup.Add(ParticleGroup.CHEST, new List<ParticlePool>
		{
			new ParticlePool(ParticleManager.ParticleType.SPAWN, ParticleManager.LowPoolSize)
		});
		this._particlesGroup.Add(ParticleGroup.COMBO, new List<ParticlePool>
		{
			new ParticlePool(ParticleManager.ParticleType.COMBO, ParticleManager.LowPoolSize)
		});
		this._particlesGroup.Add(ParticleGroup.CANNON, new List<ParticlePool>
		{
			new ParticlePool(ParticleManager.ParticleType.EXPLOSION_CANNON, ParticleManager.LowPoolSize)
		});
		this._particlesGroup.Add(ParticleGroup.WATER_SPLASH, new List<ParticlePool>
		{
			new ParticlePool(ParticleManager.ParticleType.WATER_SPLASH_IN_OUT, ParticleManager.LowPoolSize),
			new ParticlePool(ParticleManager.ParticleType.WATER_SPLASH_STAY, ParticleManager.MediumPoolSize)
		});
		this._particlesGroup.Add(ParticleGroup.PUFFS, new List<ParticlePool>
		{
			new ParticlePool(ParticleManager.ParticleType.SPAWN, ParticleManager.LowPoolSize),
			new ParticlePool(ParticleManager.ParticleType.SPAWN_ENEMY, ParticleManager.LowPoolSize),
			new ParticlePool(ParticleManager.ParticleType.SPAWN_COIN, ParticleManager.LowPoolSize),
			new ParticlePool(ParticleManager.ParticleType.SPAWN_SHORT, ParticleManager.LowPoolSize)
		});
		this._particlesGroup.Add(ParticleGroup.NETWORK, new List<ParticlePool>
		{
			new ParticlePool(ParticleManager.ParticleType.NETWORK_STORM, ParticleManager.MediumPoolSize),
			new ParticlePool(ParticleManager.ParticleType.NETWORK_MISSILE_EXPLOSION, ParticleManager.LowPoolSize),
			new ParticlePool(ParticleManager.ParticleType.NETWORK_BOMB_EXPLOSION, ParticleManager.LowPoolSize),
			new ParticlePool(ParticleManager.ParticleType.NETWORK_BOMB_EXPLOSION_BIG, ParticleManager.LowPoolSize),
			new ParticlePool(ParticleManager.ParticleType.NETWORK_TELEPORT_START, ParticleManager.LowPoolSize),
			new ParticlePool(ParticleManager.ParticleType.NETWORK_TELEPORT_END, ParticleManager.LowPoolSize)
		});
		this._particlesGroup.Add(ParticleGroup.UI, new List<ParticlePool>
		{
			new ParticlePool(ParticleManager.ParticleType.BUY_SMALL, ParticleManager.LowPoolSize),
			new ParticlePool(ParticleManager.ParticleType.DRAGON_LEVEL_COOLDOWN, ParticleManager.LowPoolSize),
			new ParticlePool(ParticleManager.ParticleType.DRAGON_LEVEL_UP, ParticleManager.LowPoolSize),
			new ParticlePool(ParticleManager.ParticleType.DRAGON_LEVEL_UPGRADE, ParticleManager.LowPoolSize),
			new ParticlePool(ParticleManager.ParticleType.DRAGON_LEVEL_UPGRADE_COINS, ParticleManager.LowPoolSize)
		});
	}

	// Token: 0x06006041 RID: 24641 RVA: 0x001BEBC0 File Offset: 0x001BCDC0
	private void CreateDefaultParticles()
	{
		this._particleDict.Add(ParticleManager.ParticleType.COIN, "sparkCoin");
		this._particleDict.Add(ParticleManager.ParticleType.ITEM, "Particle Item_take");
		this._particleDict.Add(ParticleManager.ParticleType.FRUIT, "sparkFruit");
		this._particleDict.Add(ParticleManager.ParticleType.GET_OBJECT_COIN, "Particle Item Disappear");
		this._particleDict.Add(ParticleManager.ParticleType.FRUIT_GUI, "Particle Item Disappear_little");
		this._particleDict.Add(ParticleManager.ParticleType.EGG, "broken_egg");
		this._particleDict.Add(ParticleManager.ParticleType.COMBO, "SparkComboCoins");
		this._particleDict.Add(ParticleManager.ParticleType.FLAME, "flame");
		this._particleDict.Add(ParticleManager.ParticleType.FIREBALL_SHOT, "flareFireball");
		this._particleDict.Add(ParticleManager.ParticleType.BOUNCING_FIREBALL, "BouncingFireball");
		this._particleDict.Add(ParticleManager.ParticleType.BOUNCING_FIREBALL_EXPLOSION, "explosionBallBouncing");
		this._particleDict.Add(ParticleManager.ParticleType.FIREBALL, "fireballSmoke");
		this._particleDict.Add(ParticleManager.ParticleType.FIREBALL_EXPLOSION, "explosionBall");
		this._particleDict.Add(ParticleManager.ParticleType.BURNING_ENEMIES, ResourcesFolderPathHelper.GetFullPath("burning", ResourcesFolderPathHelper.ENEMY_PARTICLES));
		this._particleDict.Add(ParticleManager.ParticleType.FLAME_BIG, "FlameBig");
		this._particleDict.Add(ParticleManager.ParticleType.METAL_SPECIALATTACK, "MetalBall");
		this._particleDict.Add(ParticleManager.ParticleType.EARTH_SPECIALATTACK, "Particle_Max_Velocity");
		this._particleDict.Add(ParticleManager.ParticleType.ENEMY_STARS1, ResourcesFolderPathHelper.GetFullPath("PFX_StarsDamage_A_01", ResourcesFolderPathHelper.ENEMY_PARTICLES));
		this._particleDict.Add(ParticleManager.ParticleType.PLANT_SPECIALATTACK1, "Particle Whirlwind_plant");
		this._particleDict.Add(ParticleManager.ParticleType.PLANT_SPECIALATTACK2, "Particle Area Damage");
		this._particleDict.Add(ParticleManager.ParticleType.CANNON_WALL_SHOT, "Particle_Cannon_Wall");
		this._particleDict.Add(ParticleManager.ParticleType.CANNON_WALL_BALL_EXPLOSION, "PFX_CartoonBombExplosion");
		this._particleDict.Add(ParticleManager.ParticleType.CANNON_WALL_BALL_EXPLOSION_AIR, "PFX_CartoonBombExplosionRing");
		this._particleDict.Add(ParticleManager.ParticleType.SPAWN, "PFX_CartoonSpawn");
		this._particleDict.Add(ParticleManager.ParticleType.SPAWN_SHORT, "PFX_CartoonSpawn_short");
		this._particleDict.Add(ParticleManager.ParticleType.SPAWN_COIN, "PFX_CoinSpawn");
		this._particleDict.Add(ParticleManager.ParticleType.SPAWN_ENEMY, "PFX_CartoonSpawn_dark");
		this._particleDict.Add(ParticleManager.ParticleType.BOOSTERTAKEN, "PFX_BoosterTaken");
		this._particleDict.Add(ParticleManager.ParticleType.BUY_SMALL, "GUI/Particle_Buy_Dragon_Small");
		this._particleDict.Add(ParticleManager.ParticleType.BLIZZARD_SPECIALATTACK, "PFX_BlizzardAttack_A_01");
		this._particleDict.Add(ParticleManager.ParticleType.ICECUBE_SPECIALATTACK, "PFX_IceCube_A_01");
		this._particleDict.Add(ParticleManager.ParticleType.PHARAOH_SPECIALATTACK, "PFX_LightingPharaohAttack_A_01");
		this._particleDict.Add(ParticleManager.ParticleType.DARK_SPECIALATTACK, "PFX_DarkAttack_A_01");
		this._particleDict.Add(ParticleManager.ParticleType.ICE, "PFX_BlizzardAttack_Enemy");
		this._particleDict.Add(ParticleManager.ParticleType.DARK, "PFX_DarkAttack_Enemy");
		this._particleDict.Add(ParticleManager.ParticleType.LIGHT, "PFX_LightingPharaohAttack_Enemy");
		this._particleDict.Add(ParticleManager.ParticleType.PIRATE, "PFX_PirateAttackSword_A_02");
		this._particleDict.Add(ParticleManager.ParticleType.ENEMY_DIE, "Particle_Enemy_Die");
		this._particleDict.Add(ParticleManager.ParticleType.DRAGON_LEVEL_COOLDOWN, "GUI/PFX_StatusBar2");
		this._particleDict.Add(ParticleManager.ParticleType.DRAGON_LEVEL_UP, "GUI/PFX_DragonLevelUp");
		this._particleDict.Add(ParticleManager.ParticleType.DRAGON_LEVEL_UPGRADE, "GUI/PFX_UpgradeBottom");
		this._particleDict.Add(ParticleManager.ParticleType.DRAGON_LEVEL_UPGRADE_COINS, "PanelFeedDragon");
		this._particleDict.Add(ParticleManager.ParticleType.NETWORK_STORM, "fxLightning");
		this._particleDict.Add(ParticleManager.ParticleType.NETWORK_MISSILE_EXPLOSION, "PFX_CartoonBombExplosion");
		this._particleDict.Add(ParticleManager.ParticleType.NETWORK_BOMB_EXPLOSION, "PFX_MPBombExplosion");
		this._particleDict.Add(ParticleManager.ParticleType.NETWORK_BOMB_EXPLOSION_BIG, "PFX_MPBombExplosionBIG");
		this._particleDict.Add(ParticleManager.ParticleType.NETWORK_TELEPORT_START, "Particle teleport START");
		this._particleDict.Add(ParticleManager.ParticleType.NETWORK_TELEPORT_END, "Particle teleport END");
		this._particleDict.Add(ParticleManager.ParticleType.GIFT_CONTROLLER_CONSTANT, "PFX_GiftControllerConstant");
		this._particleDict.Add(ParticleManager.ParticleType.GIFT_CONTROLLER, "PFX_GiftController");
		this._particleDict.Add(ParticleManager.ParticleType.WATER_SPLASH_IN_OUT, "PFX_SplashInOut_A_01");
		this._particleDict.Add(ParticleManager.ParticleType.WATER_SPLASH_STAY, "PFX_SplashConstant_A_01");
		this._particleDict.Add(ParticleManager.ParticleType.EXPLOSION_CANNON, "ExplosionCannon");
		this._particleDict.Add(ParticleManager.ParticleType.EXPLOSION_BOMB, "PFX_WalkerBombExplosion");
		this._particleDict.Add(ParticleManager.ParticleType.TENTACLE_EMERGE, "PFX_TentacleEmerge_A_01");
		this._particleDict.Add(ParticleManager.ParticleType.TENTACLE_HIT, "PFX_TentacleHit_A_01");
		this._particleDict.Add(ParticleManager.ParticleType.PARTICLE_SMASH, "Particle log smash");
	}

	// Token: 0x06006042 RID: 24642 RVA: 0x001BEFDC File Offset: 0x001BD1DC
	public void CreatePoolParticles(ParticleGroup group)
	{
		List<ParticlePool> list;
		if (ParticleManager.Instance.ParticlesGroup.TryGetValue(group, out list))
		{
			for (int i = 0; i < list.Count; i++)
			{
				ParticleManager.Instance.GetParticleSystemByParticleType(list[i].particleType).CreatePool(list[i].number);
			}
			ParticleManager.Instance.ParticlesGroup.Remove(group);
		}
	}

	// Token: 0x06006043 RID: 24643 RVA: 0x001BF050 File Offset: 0x001BD250
	public void AddParticle(ParticleManager.ParticleType type, string name)
	{
		if (!this._particleDict.ContainsKey(type))
		{
			this._particleDict.Add(type, name);
		}
	}

	// Token: 0x06006044 RID: 24644 RVA: 0x001BF070 File Offset: 0x001BD270
	private IEnumerator RecycleIfNotAlive()
	{
		for (;;)
		{
			if (this._spawnedParticles.Count == 0)
			{
				yield return null;
			}
			foreach (SpawnedParticles spawned in this._spawnedParticles)
			{
				if (!(spawned.gameObject == null))
				{
					if (spawned.particleSystems.Length != 0)
					{
						if (!spawned.particleSystems[0].IsAlive(true))
						{
							spawned.gameObject.Recycle();
							this._recycledObjects.Add(spawned);
						}
					}
				}
			}
			foreach (SpawnedParticles recicled in this._recycledObjects)
			{
				this._spawnedParticles.Remove(recicled);
			}
			this._recycledObjects.Clear();
			yield return base.StartCoroutine(CoroutineUtils.WaitForRealSeconds(0.25f));
		}
		yield break;
	}

	// Token: 0x06006045 RID: 24645 RVA: 0x001BF08C File Offset: 0x001BD28C
	public GameObject GetParticleSystemByParticleType(ParticleManager.ParticleType particleType)
	{
		string pathToResource;
		if (this._particleDict.TryGetValue(particleType, out pathToResource))
		{
			return ResourcesEx.Load(pathToResource) as GameObject;
		}
		return null;
	}

	// Token: 0x06006046 RID: 24646 RVA: 0x001BF0BC File Offset: 0x001BD2BC
	public void ShowRenderers(bool show, MeshRenderer[] m_rendererers)
	{
		for (int i = 0; i < m_rendererers.Length; i++)
		{
			m_rendererers[i].enabled = show;
		}
	}

	// Token: 0x06006047 RID: 24647 RVA: 0x001BF0E8 File Offset: 0x001BD2E8
	public void StopParticles(ParticleSystem[] m_particleSystems, bool useClear = true)
	{
		for (int i = 0; i < m_particleSystems.Length; i++)
		{
			m_particleSystems[i].Stop();
			if (useClear)
			{
				m_particleSystems[i].Clear();
			}
			m_particleSystems[i].enableEmission = false;
		}
	}

	// Token: 0x06006048 RID: 24648 RVA: 0x001BF128 File Offset: 0x001BD328
	public GameObject SpawnCoin(Vector3 position)
	{
		if (this.ObjectCoin == null)
		{
			string fullPath = ResourcesFolderPathHelper.GetFullPath("Coin_pool", ResourcesFolderPathHelper.COINS);
			this.ObjectCoin = Resources.Load<GameObject>(fullPath);
			this.ObjectCoin.CreatePool(1);
		}
		return this.ObjectCoin.Spawn(position);
	}

	// Token: 0x06006049 RID: 24649 RVA: 0x001BF17C File Offset: 0x001BD37C
	public GameObject SpawnParticle(ParticleManager.ParticleType particleType, Vector3 position, int layer = -1)
	{
		return this.SpawnParticle(particleType, position, Quaternion.identity, null, layer);
	}

	// Token: 0x0600604A RID: 24650 RVA: 0x001BF190 File Offset: 0x001BD390
	public GameObject SpawnParticle(ParticleManager.ParticleType particleType, Vector3 position, Transform parent, int layer = -1)
	{
		if (parent == null)
		{
			Debug.LogWarning("SpawnParticle : Parent transform is null. Please, check your code.");
		}
		return this.SpawnParticle(particleType, position, Quaternion.identity, parent, layer);
	}

	// Token: 0x0600604B RID: 24651 RVA: 0x001BF1C4 File Offset: 0x001BD3C4
	public GameObject SpawnParticle(ParticleManager.ParticleType particleType, Vector3 position, Quaternion rotation, int layer = -1)
	{
		return this.SpawnParticle(particleType, position, rotation, null, layer);
	}

	// Token: 0x0600604C RID: 24652 RVA: 0x001BF1D4 File Offset: 0x001BD3D4
	public GameObject SpawnParticle(ParticleManager.ParticleType particleType, Vector3 position, Quaternion rotation, Transform parent, int layer = -1)
	{
		GameObject particleSystemByParticleType = this.GetParticleSystemByParticleType(particleType);
		if (particleSystemByParticleType == null)
		{
			return null;
		}
		GameObject gameObject = particleSystemByParticleType.Spawn(parent, position, rotation);
		if (gameObject != null)
		{
			if (layer == -1)
			{
				layer = LayerMask.NameToLayer("TransparentFX");
			}
			gameObject.transform.ChangeLayerAndChildrens(layer);
			this._spawnedParticles.Add(new SpawnedParticles(gameObject));
		}
		return gameObject;
	}

	// Token: 0x04005183 RID: 20867
	public static int LowPoolSize = 2;

	// Token: 0x04005184 RID: 20868
	public static int MediumPoolSize = 5;

	// Token: 0x04005185 RID: 20869
	public static int HighPoolSize = 10;

	// Token: 0x04005186 RID: 20870
	[HideInInspector]
	public GameObject ObjectCoin;

	// Token: 0x04005187 RID: 20871
	private Dictionary<ParticleManager.ParticleType, string> _particleDict = new Dictionary<ParticleManager.ParticleType, string>();

	// Token: 0x04005188 RID: 20872
	private Dictionary<ParticleGroup, List<ParticlePool>> _particlesGroup = new Dictionary<ParticleGroup, List<ParticlePool>>();

	// Token: 0x04005189 RID: 20873
	private List<SpawnedParticles> _spawnedParticles = new List<SpawnedParticles>();

	// Token: 0x0400518A RID: 20874
	private List<SpawnedParticles> _recycledObjects = new List<SpawnedParticles>();

	// Token: 0x0400518B RID: 20875
	private static ParticleManager _instance;

	// Token: 0x02000CB4 RID: 3252
	public enum ParticleType
	{
		// Token: 0x0400518D RID: 20877
		NONE = -1,
		// Token: 0x0400518E RID: 20878
		COIN,
		// Token: 0x0400518F RID: 20879
		FRUIT,
		// Token: 0x04005190 RID: 20880
		ITEM,
		// Token: 0x04005191 RID: 20881
		EGG,
		// Token: 0x04005192 RID: 20882
		COIN_GUI,
		// Token: 0x04005193 RID: 20883
		FRUIT_GUI,
		// Token: 0x04005194 RID: 20884
		ITEM_GUI,
		// Token: 0x04005195 RID: 20885
		COMBO,
		// Token: 0x04005196 RID: 20886
		FLAME,
		// Token: 0x04005197 RID: 20887
		FLAME_BIG,
		// Token: 0x04005198 RID: 20888
		FIREBALL_SHOT,
		// Token: 0x04005199 RID: 20889
		BOUNCING_FIREBALL,
		// Token: 0x0400519A RID: 20890
		FIREBALL,
		// Token: 0x0400519B RID: 20891
		FIREBALL_EXPLOSION,
		// Token: 0x0400519C RID: 20892
		BOUNCING_FIREBALL_EXPLOSION,
		// Token: 0x0400519D RID: 20893
		BURNING_ENEMIES,
		// Token: 0x0400519E RID: 20894
		FINAL_COIN,
		// Token: 0x0400519F RID: 20895
		METAL_SPECIALATTACK,
		// Token: 0x040051A0 RID: 20896
		EARTH_SPECIALATTACK,
		// Token: 0x040051A1 RID: 20897
		ENEMY_STARS1,
		// Token: 0x040051A2 RID: 20898
		PLANT_SPECIALATTACK1,
		// Token: 0x040051A3 RID: 20899
		PLANT_SPECIALATTACK2,
		// Token: 0x040051A4 RID: 20900
		CANNON_WALL_SHOT,
		// Token: 0x040051A5 RID: 20901
		CANNON_WALL_BALL,
		// Token: 0x040051A6 RID: 20902
		CANNON_WALL_BALL_EXPLOSION,
		// Token: 0x040051A7 RID: 20903
		CANNON_WALL_BALL_EXPLOSION_AIR,
		// Token: 0x040051A8 RID: 20904
		GET_OBJECT_COIN,
		// Token: 0x040051A9 RID: 20905
		SPAWN,
		// Token: 0x040051AA RID: 20906
		SPAWN_SHORT,
		// Token: 0x040051AB RID: 20907
		SPAWN_ENEMY,
		// Token: 0x040051AC RID: 20908
		SPAWN_COIN,
		// Token: 0x040051AD RID: 20909
		BOOSTERTAKEN,
		// Token: 0x040051AE RID: 20910
		BUY_SMALL,
		// Token: 0x040051AF RID: 20911
		BLIZZARD_SPECIALATTACK,
		// Token: 0x040051B0 RID: 20912
		ICECUBE_SPECIALATTACK,
		// Token: 0x040051B1 RID: 20913
		PHARAOH_SPECIALATTACK,
		// Token: 0x040051B2 RID: 20914
		DARK_SPECIALATTACK,
		// Token: 0x040051B3 RID: 20915
		ICE,
		// Token: 0x040051B4 RID: 20916
		LIGHT,
		// Token: 0x040051B5 RID: 20917
		DARK,
		// Token: 0x040051B6 RID: 20918
		PIRATE,
		// Token: 0x040051B7 RID: 20919
		ENEMY_DIE,
		// Token: 0x040051B8 RID: 20920
		DRAGON_LEVEL_COOLDOWN,
		// Token: 0x040051B9 RID: 20921
		DRAGON_LEVEL_UPGRADE,
		// Token: 0x040051BA RID: 20922
		DRAGON_LEVEL_UP,
		// Token: 0x040051BB RID: 20923
		DRAGON_LEVEL_UPGRADE_COINS,
		// Token: 0x040051BC RID: 20924
		NETWORK_STORM,
		// Token: 0x040051BD RID: 20925
		NETWORK_MISSILE_EXPLOSION,
		// Token: 0x040051BE RID: 20926
		NETWORK_BOMB_EXPLOSION,
		// Token: 0x040051BF RID: 20927
		NETWORK_BOMB_EXPLOSION_BIG,
		// Token: 0x040051C0 RID: 20928
		NETWORK_TELEPORT_START,
		// Token: 0x040051C1 RID: 20929
		NETWORK_TELEPORT_END,
		// Token: 0x040051C2 RID: 20930
		GIFT_CONTROLLER_CONSTANT,
		// Token: 0x040051C3 RID: 20931
		GIFT_CONTROLLER,
		// Token: 0x040051C4 RID: 20932
		WATER_SPLASH_IN_OUT,
		// Token: 0x040051C5 RID: 20933
		WATER_SPLASH_STAY,
		// Token: 0x040051C6 RID: 20934
		EXPLOSION_CANNON,
		// Token: 0x040051C7 RID: 20935
		EXPLOSION_BOMB,
		// Token: 0x040051C8 RID: 20936
		TENTACLE_HIT,
		// Token: 0x040051C9 RID: 20937
		TENTACLE_EMERGE,
		// Token: 0x040051CA RID: 20938
		PARTICLE_SMASH
	}
}
