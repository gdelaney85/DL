using System;
using System.Collections;
using System.Collections.Generic;
using DarkTonic.MasterAudio;
using UnityEngine;

// Token: 0x02000A63 RID: 2659
public class EndLevelCoreographer : MonoBehaviour
{
	// Token: 0x06004E38 RID: 20024 RVA: 0x00160C50 File Offset: 0x0015EE50
	private void Reset()
	{
		this.rightCard.GetComponent<TweenRelativePosition>().SetInfo();
		this.leftCard.GetComponent<TweenRelativePosition>().SetInfo();
		this.confettiBoom1.Stop();
		this.confettiBoom2.Stop();
		this.wellDoneLabel.GetComponent<TweenPosition>().ResetToBeginning();
		this.wellDoneLabel.GetComponent<TweenScale>().ResetToBeginning();
		this.particleExplosion.GetComponent<ParticleSystem>().Stop();
		this.particleWellDone.GetComponent<ParticleSystem>().Stop();
		this.leftCard.GetComponent<TweenPosition>().ResetToBeginning();
		this.rightCard.GetComponent<TweenPosition>().ResetToBeginning();
		this.infoButtonSprite.isEnabled = false;
		this.infoButtonSprite.tweenTarget.GetComponent<TweenAlpha>().ResetToBeginning();
		for (int i = 0; i < this.rewards.Count; i++)
		{
			if (this.rewards[i] != null)
			{
				this.rewards[i].GetComponent<TweenScale>().ResetToBeginning();
			}
		}
		this.goldLabel.GetComponent<ParticleThrower>().Stop();
		this.gemsLabel.GetComponent<ParticleThrower>().Stop();
		this.gold.GetComponent<TweenScale>().ResetToBeginning();
		this.xpParticle.Stop();
		this.gemBounce.Stop();
		this.gemExplosion.Stop();
		this.goldBounce.Stop();
		this.goldExplosion.Stop();
		base.StartCoroutine(this.WaitAndStart());
	}

	// Token: 0x06004E39 RID: 20025 RVA: 0x00160DD4 File Offset: 0x0015EFD4
	private void Awake()
	{
		UIController.Instance.LockBackButton();
		this.Reset();
	}

	// Token: 0x06004E3A RID: 20026 RVA: 0x00160DE8 File Offset: 0x0015EFE8
	private IEnumerator WaitAndStart()
	{
		this.confettiBoom1.gameObject.SetActive(true);
		this.confettiBoom1.Play();
		this.confettiBoom2.gameObject.SetActive(true);
		this.confettiBoom2.Play();
		yield return new WaitForSeconds(0.4f);
		this.OnWellDoneDownAppearFinish();
		yield break;
	}

	// Token: 0x06004E3B RID: 20027 RVA: 0x00160E04 File Offset: 0x0015F004
	public void OnWellDoneDownAppearFinish()
	{
		this.particleWellDone.SetActive(true);
		this.wellDoneLabel.GetComponent<TweenScale>().PlayForward();
		this.particleWellDone.GetComponent<ParticleSystem>().Play();
		this.OnWellDoneFinish();
	}

	// Token: 0x06004E3C RID: 20028 RVA: 0x00160E44 File Offset: 0x0015F044
	public void OnWellDoneFinish()
	{
		this.leftCard.GetComponent<TweenRelativePosition>().SetInfo();
		this.leftCard.GetComponent<TweenPosition>().PlayForward();
		this.rightCard.GetComponent<TweenRelativePosition>().SetInfo();
		this.rightCard.GetComponent<TweenPosition>().PlayForward();
		base.StartCoroutine(this.WaitAndExplode());
	}

	// Token: 0x06004E3D RID: 20029 RVA: 0x00160EA0 File Offset: 0x0015F0A0
	private IEnumerator WaitAndExplode()
	{
		yield return new WaitForSeconds(0.3f);
		this.particleExplosion.gameObject.SetActive(true);
		this.particleExplosion.GetComponent<ParticleSystem>().Play();
		yield break;
	}

	// Token: 0x06004E3E RID: 20030 RVA: 0x00160EBC File Offset: 0x0015F0BC
	public void OnSidesFinish()
	{
		base.StartCoroutine(this.WaitAndPopReward());
	}

	// Token: 0x06004E3F RID: 20031 RVA: 0x00160ECC File Offset: 0x0015F0CC
	private IEnumerator WaitAndPopReward()
	{
		yield return new WaitForSeconds(0.3f);
		for (int i = 0; i < this.rewards.Count; i++)
		{
			if (this.rewards[i] != null)
			{
				this.rewards[i].GetComponent<TweenScale>().PlayForward();
				yield return new WaitForSeconds(this.rewards[i].GetComponent<TweenScale>().duration / 2f);
			}
		}
		if (UIController.Instance != null)
		{
			UIController.Instance.RegisterBackButtonToSpecialUse(new Action(this.levelWinController.Next), true);
		}
		base.StartCoroutine(this.WaitAndCountGems());
		yield break;
	}

	// Token: 0x06004E40 RID: 20032 RVA: 0x00160EE8 File Offset: 0x0015F0E8
	private IEnumerator WaitAndCountGems()
	{
		yield return new WaitForSeconds(0.3f);
		if (this != null && base.gameObject != null)
		{
			this.StartCountGems();
		}
		yield break;
	}

	// Token: 0x06004E41 RID: 20033 RVA: 0x00160F04 File Offset: 0x0015F104
	private void StartCountGems()
	{
		if (this.levelWinController == null)
		{
			return;
		}
		int gemsAmount = (!this.levelWinController.fake) ? this.levelWinController._rewardsData.GemsCollected : 5;
		if (gemsAmount > 0)
		{
			MasterAudio.PlaySoundAndForget("EarnGems", 1f, null, 0f, null);
			this.gemsLabel.Init(gemsAmount, delegate()
			{
				this.gemsLabel.GetComponent<ParticleThrower>().InitDragonStadium(gemsAmount, false);
				this.gems.GetComponent<TweenScale>().PlayForward();
				this.StartCoroutine(this.WaitAndcountMoney());
			});
		}
		else
		{
			this.StartCountMoney();
		}
	}

	// Token: 0x06004E42 RID: 20034 RVA: 0x00160FB0 File Offset: 0x0015F1B0
	private void StartCountMoney()
	{
		if (this.levelWinController == null)
		{
			return;
		}
		MasterAudio.PlaySoundAndForget("EarnCoins", 1f, null, 0f, null);
		int coinAmount = (!this.levelWinController.fake) ? EndLevelInfo.Instance.Coins : 130;
		this.goldLabel.Init(coinAmount, delegate()
		{
			this.goldLabel.GetComponent<ParticleThrower>().InitDragonStadium(coinAmount / 10, true);
			this.gold.GetComponent<TweenScale>().PlayForward();
			this.StartCoroutine(this.WaitAndcountExp());
		});
		this.levelWinController.ButtonContainer.updateAnchors = UIRect.AnchorUpdate.OnEnable;
	}

	// Token: 0x06004E43 RID: 20035 RVA: 0x00161054 File Offset: 0x0015F254
	private IEnumerator WaitAndcountMoney()
	{
		yield return new WaitForSeconds(this.kWaitAndBounceTime);
		this.gemBounce.gameObject.SetActive(true);
		this.gemBounce.Play();
		this.levelWinController.GetGemsCollected(this.levelWinController._rewardsData, 0f, this.kAnimCollectTime);
		yield return new WaitForSeconds(this.kWaitAndStopBounce);
		this.gemBounce.Stop();
		yield return new WaitForSeconds(this.kWaitAndExplosion);
		this.gemBounce.gameObject.SetActive(true);
		this.gemExplosion.Play();
		yield return new WaitForSeconds(this.kWaitAndContinue);
		this.StartCountMoney();
		yield break;
	}

	// Token: 0x06004E44 RID: 20036 RVA: 0x00161070 File Offset: 0x0015F270
	private IEnumerator WaitAndcountExp()
	{
		yield return new WaitForSeconds(this.kWaitAndBounceTime);
		this.goldBounce.gameObject.SetActive(true);
		this.goldBounce.Play();
		this.levelWinController.GetCoinsCollected(this.levelWinController._rewardsData.PlayerCoins, this.levelWinController._rewardsData.PlayerCoins + this.levelWinController._rewardsData.TotalCoinsEarned, 0f, this.kAnimCollectTime);
		yield return new WaitForSeconds(this.kWaitAndStopBounce);
		this.goldBounce.Stop();
		yield return new WaitForSeconds(this.kWaitAndExplosion);
		this.goldExplosion.gameObject.SetActive(true);
		this.goldExplosion.Play();
		yield return new WaitForSeconds(this.kWaitAndContinue);
		this.StartCountExp();
		yield break;
	}

	// Token: 0x06004E45 RID: 20037 RVA: 0x0016108C File Offset: 0x0015F28C
	private void StartCountExp()
	{
		if (this.levelWinController == null)
		{
			return;
		}
		if (!UserState.Instance.GetDragonOwnedById(UserState.Instance.CurrentDragonID).MaxLevel)
		{
			int toValue = (!this.levelWinController.fake) ? EndLevelInfo.Instance.GamePlayeExperienceController.GetAllExp() : 230;
			MasterAudio.PlaySoundAndForget("EarnXP", 1f, null, 0f, null);
			this.expLabel.Init(toValue, delegate()
			{
				base.StartCoroutine(this.WaitAndStopXPParticles());
				this.infoButtonSprite.tweenTarget.GetComponent<TweenAlpha>().PlayForward();
				this.EndAlfaButtonInfo();
			});
		}
		else
		{
			this.levelWinController.XpAnimation();
			this.infoButtonSprite.tweenTarget.GetComponent<TweenAlpha>().PlayForward();
			this.EndAlfaButtonInfo();
		}
	}

	// Token: 0x06004E46 RID: 20038 RVA: 0x00161154 File Offset: 0x0015F354
	private IEnumerator WaitAndStopXPParticles()
	{
		this.xpParticle.Play();
		yield return new WaitForSeconds(0.3f);
		this.xpParticle.Stop();
		this.levelWinController.XpAnimation();
		yield break;
	}

	// Token: 0x06004E47 RID: 20039 RVA: 0x00161170 File Offset: 0x0015F370
	private void EndAlfaButtonInfo()
	{
		this.infoButtonSprite.GetComponent<UIButton>().isEnabled = true;
	}

	// Token: 0x06004E48 RID: 20040 RVA: 0x00161184 File Offset: 0x0015F384
	public void CountMoreMoney(int fromCoin, int toCoin, int userInitCoins, int endUserCoins)
	{
		if (this.levelWinController == null)
		{
			return;
		}
		MasterAudio.PlaySoundAndForget("EarnCoins", 1f, null, 0f, null);
		this.goldLabel.Init(fromCoin, toCoin, delegate()
		{
			this.goldLabel.GetComponent<ParticleThrower>().InitDragonStadium((toCoin - fromCoin) / 10, true);
			this.gold.GetComponent<TweenScale>().PlayForward();
			this.StartCoroutine(this.IncreaseGold(userInitCoins, endUserCoins));
		});
		this.levelWinController.ButtonContainer.updateAnchors = UIRect.AnchorUpdate.OnEnable;
	}

	// Token: 0x06004E49 RID: 20041 RVA: 0x00161220 File Offset: 0x0015F420
	private IEnumerator IncreaseGold(int fromCoin, int toCoin)
	{
		yield return new WaitForSeconds(this.kWaitAndBounceTime);
		this.goldBounce.gameObject.SetActive(true);
		this.goldBounce.Play();
		this.levelWinController.GetCoinsCollected(fromCoin, toCoin, 0f, this.kAnimCollectTime);
		yield return new WaitForSeconds(this.kWaitAndStopBounce);
		this.goldBounce.Stop();
		yield return new WaitForSeconds(this.kWaitAndExplosion);
		this.goldExplosion.gameObject.SetActive(true);
		this.goldExplosion.Play();
		yield break;
	}

	// Token: 0x04003D94 RID: 15764
	public GameObject wellDoneParent;

	// Token: 0x04003D95 RID: 15765
	public GameObject wellDoneLabel;

	// Token: 0x04003D96 RID: 15766
	public GameObject leftCard;

	// Token: 0x04003D97 RID: 15767
	public GameObject rightCard;

	// Token: 0x04003D98 RID: 15768
	public GameObject particleWellDone;

	// Token: 0x04003D99 RID: 15769
	public GameObject particleExplosion;

	// Token: 0x04003D9A RID: 15770
	public List<GameObject> rewards;

	// Token: 0x04003D9B RID: 15771
	public CountController gemsLabel;

	// Token: 0x04003D9C RID: 15772
	public CountController goldLabel;

	// Token: 0x04003D9D RID: 15773
	public CountController expLabel;

	// Token: 0x04003D9E RID: 15774
	public GameObject gold;

	// Token: 0x04003D9F RID: 15775
	public GameObject gems;

	// Token: 0x04003DA0 RID: 15776
	public ParticleSystem confettiBoom1;

	// Token: 0x04003DA1 RID: 15777
	public ParticleSystem confettiBoom2;

	// Token: 0x04003DA2 RID: 15778
	public ParticleSystem gemBounce;

	// Token: 0x04003DA3 RID: 15779
	public ParticleSystem gemExplosion;

	// Token: 0x04003DA4 RID: 15780
	public ParticleSystem goldBounce;

	// Token: 0x04003DA5 RID: 15781
	public ParticleSystem goldExplosion;

	// Token: 0x04003DA6 RID: 15782
	public ParticleSystem xpParticle;

	// Token: 0x04003DA7 RID: 15783
	public GUILevelWinController levelWinController;

	// Token: 0x04003DA8 RID: 15784
	public UIButton infoButtonSprite;

	// Token: 0x04003DA9 RID: 15785
	private float kWaitAndBounceTime = 0.4f;

	// Token: 0x04003DAA RID: 15786
	private float kAnimCollectTime = 0.4f;

	// Token: 0x04003DAB RID: 15787
	private float kWaitAndStopBounce = 0.3f;

	// Token: 0x04003DAC RID: 15788
	private float kWaitAndExplosion = 0.1f;

	// Token: 0x04003DAD RID: 15789
	private float kWaitAndContinue = 0.2f;
}
