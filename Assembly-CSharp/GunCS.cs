using System;
using UnityEngine;

// Token: 0x0200000D RID: 13
[AddComponentMenu("ControlFreak-Demos-CS/GunCS")]
public class GunCS : MonoBehaviour
{
	// Token: 0x06000066 RID: 102 RVA: 0x000052BC File Offset: 0x000034BC
	private void Start()
	{
		this.isFiring = false;
	}

	// Token: 0x06000067 RID: 103 RVA: 0x000052C8 File Offset: 0x000034C8
	public void SetTriggerState(bool fire)
	{
		if (fire != this.isFiring)
		{
			this.isFiring = fire;
			if (fire)
			{
				this.FireBullet();
			}
		}
	}

	// Token: 0x06000068 RID: 104 RVA: 0x000052FC File Offset: 0x000034FC
	private void FixedUpdate()
	{
		if (this.isFiring)
		{
			this.FireBullet();
		}
	}

	// Token: 0x06000069 RID: 105 RVA: 0x00005310 File Offset: 0x00003510
	public void Reload()
	{
		this.bulletCount = this.bulletCapacity;
		if (base.GetComponent<AudioSource>() != null && this.reloadSound != null)
		{
			base.GetComponent<AudioSource>().loop = false;
			base.GetComponent<AudioSource>().PlayOneShot(this.reloadSound);
		}
	}

	// Token: 0x0600006A RID: 106 RVA: 0x00005368 File Offset: 0x00003568
	private void FireBullet()
	{
		if (Time.time - this.lastShotTime >= this.shotInterval)
		{
			this.lastShotTime = Time.time;
			if (this.unlimitedAmmo || this.bulletCount > 0)
			{
				if (!this.unlimitedAmmo)
				{
					this.bulletCount--;
				}
				if (this.shotParticles != null)
				{
					this.shotParticles.Play();
				}
				if (this.projectileOrigin != null && this.bulletPrefab != null)
				{
					BulletCS bulletCS = UnityEngine.Object.Instantiate(this.bulletPrefab, this.projectileOrigin.position, this.projectileOrigin.rotation) as BulletCS;
					if (bulletCS != null)
					{
						bulletCS.Init(this);
					}
				}
				if (base.GetComponent<AudioSource>() != null && this.shotSound != null)
				{
					base.GetComponent<AudioSource>().loop = false;
					base.GetComponent<AudioSource>().PlayOneShot(this.shotSound);
				}
			}
			else if (base.GetComponent<AudioSource>() != null && this.emptySound != null)
			{
				base.GetComponent<AudioSource>().loop = false;
				base.GetComponent<AudioSource>().PlayOneShot(this.emptySound);
			}
		}
	}

	// Token: 0x040000EC RID: 236
	public ParticleSystem shotParticles;

	// Token: 0x040000ED RID: 237
	public AudioClip shotSound;

	// Token: 0x040000EE RID: 238
	public AudioClip emptySound;

	// Token: 0x040000EF RID: 239
	public AudioClip reloadSound;

	// Token: 0x040000F0 RID: 240
	private bool isFiring;

	// Token: 0x040000F1 RID: 241
	public float shotInterval = 0.175f;

	// Token: 0x040000F2 RID: 242
	private float lastShotTime;

	// Token: 0x040000F3 RID: 243
	public bool unlimitedAmmo;

	// Token: 0x040000F4 RID: 244
	public int bulletCapacity = 40;

	// Token: 0x040000F5 RID: 245
	public int bulletCount = 40;

	// Token: 0x040000F6 RID: 246
	public Transform projectileOrigin;

	// Token: 0x040000F7 RID: 247
	public BulletCS bulletPrefab;
}
