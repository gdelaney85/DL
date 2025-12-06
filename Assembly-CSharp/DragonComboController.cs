using System;
using System.Collections;
using DarkTonic.MasterAudio;
using UnityEngine;

// Token: 0x020009B9 RID: 2489
public class DragonComboController : MonoBehaviour
{
	// Token: 0x170008B4 RID: 2228
	// (get) Token: 0x0600492A RID: 18730 RVA: 0x00143E60 File Offset: 0x00142060
	public bool HaveACombo
	{
		get
		{
			return this._comboEnemiesKilled > 1;
		}
	}

	// Token: 0x0600492B RID: 18731 RVA: 0x00143E6C File Offset: 0x0014206C
	private void Awake()
	{
		this._dragonCharacterController = base.GetComponent<DragonCharacterController>();
	}

	// Token: 0x0600492C RID: 18732 RVA: 0x00143E7C File Offset: 0x0014207C
	private void Start()
	{
		this._comboEnemiesKilled = 0;
	}

	// Token: 0x0600492D RID: 18733 RVA: 0x00143E88 File Offset: 0x00142088
	public void CheckBonusCombo()
	{
		if (IGameController.IGCInstance != null && !IGameController.IGCInstance.IsMicroLevel() && !this._killEnemy && this._comboEnemiesKilled > 0)
		{
			AchievementController.Instance.MakeCombo(this._comboEnemiesKilled);
			this.GetBonusCombo();
		}
	}

	// Token: 0x0600492E RID: 18734 RVA: 0x00143EE4 File Offset: 0x001420E4
	private void GetBonusCombo()
	{
		if (this.HaveACombo)
		{
			this.GetComboReward(this._comboEnemiesKilled);
			this.MaxComboDone = Mathf.Max(this._comboEnemiesKilled, this.MaxComboDone);
		}
		this._comboEnemiesKilled = 0;
	}

	// Token: 0x0600492F RID: 18735 RVA: 0x00143F1C File Offset: 0x0014211C
	public void GetComboReward(int comboPoints)
	{
		GUIManager.instance.ShowCombo(comboPoints);
		IGameController.IGCInstance.ComboRewards.transform.position = this._dragonCharacterController.transform.position + Vector3.up * 2.5f;
		IGameController.IGCInstance.ComboRewards.Coins = comboPoints * 2 - 1;
		ProxyPlayer proxyPlayer = IGameController.IGCInstance.GetProxyPlayer(this._dragonCharacterController);
		IGameController.IGCInstance.ComboRewards.ThrowCoins(proxyPlayer);
		MasterAudio.PlaySoundAndForget("GPCombo", 1f, null, 0f, null);
	}

	// Token: 0x06004930 RID: 18736 RVA: 0x00143FC0 File Offset: 0x001421C0
	public void EggDestroyed()
	{
		this.IncreaseCombo();
	}

	// Token: 0x06004931 RID: 18737 RVA: 0x00143FC8 File Offset: 0x001421C8
	public void IncreaseCombo()
	{
		if (this._killEnemy)
		{
			base.StopCoroutine(this.OnKillEnemy());
		}
		this._comboEnemiesKilled++;
		base.StartCoroutine(this.OnKillEnemy());
	}

	// Token: 0x06004932 RID: 18738 RVA: 0x00144008 File Offset: 0x00142208
	private IEnumerator OnKillEnemy()
	{
		this._killEnemy = true;
		yield return new WaitForSeconds(0.5f);
		this._killEnemy = false;
		yield break;
	}

	// Token: 0x0400394F RID: 14671
	private int _comboEnemiesKilled;

	// Token: 0x04003950 RID: 14672
	private DragonCharacterController _dragonCharacterController;

	// Token: 0x04003951 RID: 14673
	private bool _killEnemy;

	// Token: 0x04003952 RID: 14674
	[HideInInspector]
	public int MaxComboDone;
}
