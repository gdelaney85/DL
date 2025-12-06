using System;
using DarkTonic.MasterAudio;
using UnityEngine;

// Token: 0x02000979 RID: 2425
public class AnimationEventsBoss : MonoBehaviour
{
	// Token: 0x060046F6 RID: 18166 RVA: 0x00137B88 File Offset: 0x00135D88
	private void Start()
	{
		this._bossActive = base.GetComponentInParent<MoonBossActive>();
	}

	// Token: 0x060046F7 RID: 18167 RVA: 0x00137B98 File Offset: 0x00135D98
	public void AttachHand()
	{
		if (this._bossActive != null)
		{
			this._bossActive.PutWeaponInHand();
		}
	}

	// Token: 0x060046F8 RID: 18168 RVA: 0x00137BB8 File Offset: 0x00135DB8
	public void AttachHead()
	{
		if (this._bossActive != null)
		{
			this._bossActive.PutWeaponInHead();
		}
	}

	// Token: 0x060046F9 RID: 18169 RVA: 0x00137BD8 File Offset: 0x00135DD8
	public void SoundShield()
	{
		MasterAudio.PlaySoundAndForget("BossEp10Shield", 1f, null, 0f, null);
	}

	// Token: 0x060046FA RID: 18170 RVA: 0x00137C04 File Offset: 0x00135E04
	public void BossSoundHit()
	{
		MasterAudio.PlaySoundAndForget("BossEp10StickHit", 1f, null, 0f, null);
	}

	// Token: 0x060046FB RID: 18171 RVA: 0x00137C30 File Offset: 0x00135E30
	public void BossSoundRoll()
	{
		MasterAudio.PlaySoundAndForget("BossEP10StickRoll", 1f, null, 0f, null);
	}

	// Token: 0x060046FC RID: 18172 RVA: 0x00137C5C File Offset: 0x00135E5C
	public void SetFastSpeed()
	{
		this._bossActive.SetSpeed();
	}

	// Token: 0x060046FD RID: 18173 RVA: 0x00137C6C File Offset: 0x00135E6C
	public void SetInitSpeed()
	{
		this._bossActive.SetInitSpeed();
	}

	// Token: 0x060046FE RID: 18174 RVA: 0x00137C7C File Offset: 0x00135E7C
	public void CheckFinishState()
	{
		if (this._bossActive.CanFinishAnimation())
		{
			this._bossActive.FinishAnimation();
		}
	}

	// Token: 0x060046FF RID: 18175 RVA: 0x00137C9C File Offset: 0x00135E9C
	public void IncrementDash()
	{
		this._bossActive.IncrementDash();
	}

	// Token: 0x06004700 RID: 18176 RVA: 0x00137CAC File Offset: 0x00135EAC
	public void DisableCollider()
	{
		this._bossActive.DisableCollider();
	}

	// Token: 0x06004701 RID: 18177 RVA: 0x00137CBC File Offset: 0x00135EBC
	public void EnableCollider()
	{
		this._bossActive.EnableCollider();
	}

	// Token: 0x0400370F RID: 14095
	private MoonBossActive _bossActive;
}
