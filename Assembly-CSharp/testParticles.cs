using System;
using System.Collections.Generic;
using SocialPoint.ObjectPool;
using UnityEngine;

// Token: 0x0200005B RID: 91
public class testParticles : MonoBehaviour
{
	// Token: 0x0600043B RID: 1083 RVA: 0x0001A14C File Offset: 0x0001834C
	private void Start()
	{
		ParticleManager.Instance.GetParticleSystemByParticleType(ParticleManager.ParticleType.COIN).CreatePool(1);
		ParticleManager.Instance.GetParticleSystemByParticleType(ParticleManager.ParticleType.GET_OBJECT_COIN).CreatePool(1);
		ParticleManager.Instance.GetParticleSystemByParticleType(ParticleManager.ParticleType.EGG).CreatePool(1);
		ParticleManager.Instance.GetParticleSystemByParticleType(ParticleManager.ParticleType.ITEM).CreatePool(1);
		ParticleManager.Instance.GetParticleSystemByParticleType(ParticleManager.ParticleType.COMBO).CreatePool(1);
		ParticleManager.Instance.GetParticleSystemByParticleType(ParticleManager.ParticleType.BURNING_ENEMIES).CreatePool(1);
		ParticleManager.Instance.GetParticleSystemByParticleType(ParticleManager.ParticleType.ENEMY_DIE).CreatePool(1);
		ParticleManager.Instance.GetParticleSystemByParticleType(ParticleManager.ParticleType.ENEMY_STARS1).CreatePool(1);
		ParticleManager.Instance.GetParticleSystemByParticleType(ParticleManager.ParticleType.FIREBALL_SHOT).CreatePool(1);
		ParticleManager.Instance.GetParticleSystemByParticleType(ParticleManager.ParticleType.FIREBALL).CreatePool(1);
		ParticleManager.Instance.GetParticleSystemByParticleType(ParticleManager.ParticleType.FIREBALL_EXPLOSION).CreatePool(1);
		ParticleManager.Instance.GetParticleSystemByParticleType(ParticleManager.ParticleType.FRUIT_GUI).CreatePool(1);
		ParticleManager.Instance.GetParticleSystemByParticleType(ParticleManager.ParticleType.CANNON_WALL_SHOT).CreatePool(1);
		ParticleManager.Instance.GetParticleSystemByParticleType(ParticleManager.ParticleType.CANNON_WALL_BALL).CreatePool(1);
		ParticleManager.Instance.GetParticleSystemByParticleType(ParticleManager.ParticleType.CANNON_WALL_BALL_EXPLOSION).CreatePool(1);
		ParticleManager.Instance.GetParticleSystemByParticleType(ParticleManager.ParticleType.CANNON_WALL_BALL_EXPLOSION_AIR).CreatePool(1);
		ParticleManager.Instance.GetParticleSystemByParticleType(ParticleManager.ParticleType.SPAWN).CreatePool(1);
		ParticleManager.Instance.GetParticleSystemByParticleType(ParticleManager.ParticleType.BOOSTERTAKEN).CreatePool(1);
		ParticleManager.Instance.GetParticleSystemByParticleType(ParticleManager.ParticleType.FLAME).CreatePool(1);
		ParticleManager.Instance.GetParticleSystemByParticleType(ParticleManager.ParticleType.FLAME_BIG).CreatePool(1);
		ParticleManager.Instance.GetParticleSystemByParticleType(ParticleManager.ParticleType.EARTH_SPECIALATTACK).CreatePool(1);
		ParticleManager.Instance.GetParticleSystemByParticleType(ParticleManager.ParticleType.METAL_SPECIALATTACK).CreatePool(1);
		ParticleManager.Instance.GetParticleSystemByParticleType(ParticleManager.ParticleType.PLANT_SPECIALATTACK1).CreatePool(1);
		ParticleManager.Instance.GetParticleSystemByParticleType(ParticleManager.ParticleType.PLANT_SPECIALATTACK2).CreatePool(1);
		ParticleManager.Instance.GetParticleSystemByParticleType(ParticleManager.ParticleType.PIRATE).CreatePool(1);
		ParticleManager.Instance.GetParticleSystemByParticleType(ParticleManager.ParticleType.PHARAOH_SPECIALATTACK).CreatePool(1);
		ParticleManager.Instance.GetParticleSystemByParticleType(ParticleManager.ParticleType.LIGHT).CreatePool(1);
		ParticleManager.Instance.GetParticleSystemByParticleType(ParticleManager.ParticleType.BLIZZARD_SPECIALATTACK).CreatePool(1);
		ParticleManager.Instance.GetParticleSystemByParticleType(ParticleManager.ParticleType.ICE).CreatePool(1);
		ParticleManager.Instance.GetParticleSystemByParticleType(ParticleManager.ParticleType.BOUNCING_FIREBALL).CreatePool(1);
		ParticleManager.Instance.GetParticleSystemByParticleType(ParticleManager.ParticleType.BOUNCING_FIREBALL_EXPLOSION).CreatePool(1);
		this._particles.Add(ParticleManager.ParticleType.COIN);
		this._particles.Add(ParticleManager.ParticleType.GET_OBJECT_COIN);
		this._particles.Add(ParticleManager.ParticleType.EGG);
		this._particles.Add(ParticleManager.ParticleType.ITEM);
		this._particles.Add(ParticleManager.ParticleType.COMBO);
		this._particles.Add(ParticleManager.ParticleType.BURNING_ENEMIES);
		this._particles.Add(ParticleManager.ParticleType.ENEMY_DIE);
		this._particles.Add(ParticleManager.ParticleType.ENEMY_STARS1);
		this._particles.Add(ParticleManager.ParticleType.FIREBALL_SHOT);
		this._particles.Add(ParticleManager.ParticleType.FIREBALL);
		this._particles.Add(ParticleManager.ParticleType.FIREBALL_EXPLOSION);
		this._particles.Add(ParticleManager.ParticleType.FRUIT_GUI);
		this._particles.Add(ParticleManager.ParticleType.CANNON_WALL_SHOT);
		this._particles.Add(ParticleManager.ParticleType.CANNON_WALL_BALL);
		this._particles.Add(ParticleManager.ParticleType.CANNON_WALL_BALL_EXPLOSION);
		this._particles.Add(ParticleManager.ParticleType.CANNON_WALL_BALL_EXPLOSION_AIR);
		this._particles.Add(ParticleManager.ParticleType.SPAWN);
		this._particles.Add(ParticleManager.ParticleType.BOOSTERTAKEN);
		this._particles.Add(ParticleManager.ParticleType.FLAME);
		this._particles.Add(ParticleManager.ParticleType.FLAME_BIG);
		this._particles.Add(ParticleManager.ParticleType.EARTH_SPECIALATTACK);
		this._particles.Add(ParticleManager.ParticleType.METAL_SPECIALATTACK);
		this._particles.Add(ParticleManager.ParticleType.PLANT_SPECIALATTACK1);
		this._particles.Add(ParticleManager.ParticleType.PLANT_SPECIALATTACK2);
		this._particles.Add(ParticleManager.ParticleType.PIRATE);
		this._particles.Add(ParticleManager.ParticleType.PHARAOH_SPECIALATTACK);
		this._particles.Add(ParticleManager.ParticleType.LIGHT);
		this._particles.Add(ParticleManager.ParticleType.BLIZZARD_SPECIALATTACK);
		this._particles.Add(ParticleManager.ParticleType.ICE);
		this._particles.Add(ParticleManager.ParticleType.BOUNCING_FIREBALL);
		this._particles.Add(ParticleManager.ParticleType.BOUNCING_FIREBALL_EXPLOSION);
	}

	// Token: 0x0600043C RID: 1084 RVA: 0x0001A510 File Offset: 0x00018710
	private void Update()
	{
		if (this._counter < this._particles.Count - 1)
		{
			this._timer += Time.deltaTime;
			if (this._timer >= this.TimetoShow)
			{
				this.InstantiateParticles();
				this._counter++;
				this._timer = 0f;
			}
		}
		else
		{
			this.label.text = string.Empty;
		}
	}

	// Token: 0x0600043D RID: 1085 RVA: 0x0001A58C File Offset: 0x0001878C
	private void InstantiateParticles()
	{
		if (ParticleManager.Instance.ParticleDict.ContainsKey(this._particles[this._counter]))
		{
			this.label.text = ParticleManager.Instance.ParticleDict[this._particles[this._counter]].ToString();
			GameObject gameObject = ParticleManager.Instance.SpawnParticle(this._particles[this._counter], Vector3.zero, Quaternion.identity, -1);
			Renderer[] componentsInChildren = gameObject.GetComponentsInChildren<Renderer>();
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				if (componentsInChildren[i].gameObject.activeSelf)
				{
					Material[] materials = componentsInChildren[i].materials;
					for (int j = 0; j < materials.Length; j++)
					{
						if (materials[j].mainTexture == null)
						{
							Debug.LogWarning(string.Concat(new string[]
							{
								this.label.text,
								" - (rend) ",
								componentsInChildren[i].name,
								" - (mat) ",
								materials[j].name,
								" - has no texture"
							}));
						}
					}
				}
			}
		}
	}

	// Token: 0x0400053F RID: 1343
	public UILabel label;

	// Token: 0x04000540 RID: 1344
	public float TimetoShow = 0.5f;

	// Token: 0x04000541 RID: 1345
	private int _counter;

	// Token: 0x04000542 RID: 1346
	private float _timer;

	// Token: 0x04000543 RID: 1347
	private List<ParticleManager.ParticleType> _particles = new List<ParticleManager.ParticleType>();
}
