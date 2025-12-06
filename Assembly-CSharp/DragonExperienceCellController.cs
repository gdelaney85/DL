using System;
using DarkTonic.MasterAudio;
using UnityEngine;

// Token: 0x02000BC4 RID: 3012
public class DragonExperienceCellController : MonoBehaviour
{
	// Token: 0x06005A7D RID: 23165 RVA: 0x0019C040 File Offset: 0x0019A240
	public void SetFakeInitInfo(int idDragon = 0)
	{
		if (this.DragonIcon != null)
		{
			this.DragonIcon.SetDragon(idDragon);
		}
		if (this.DragonLoader != null)
		{
			this.DragonLoader.ReloadDragon(idDragon, 0, "GUILevel8", 140f, 121f, true);
		}
		int num = 3;
		this._initValue = 0.36f;
		this.AmountExp.SetText("540/1.500 XP", false);
		int num2 = 5;
		this._endValue = 0.11764706f;
		this._amountTimes = num2 - num;
		this.ExperienceBar.SetStartSize(this._initValue, "GUILevel9");
	}

	// Token: 0x06005A7E RID: 23166 RVA: 0x0019C0E4 File Offset: 0x0019A2E4
	public void InitFakeAnimation()
	{
		this.AmountExp.SetText("200/1.700 XP", false);
		this.ExperienceBar.FinishFullBar = GameData.Instance.MaxTierDragonEvolution(this._dragonId);
		this.ExperienceBar.SetSize(this._initValue, this._endValue, this._amountTimes, delegate
		{
			this.OnEndUpdateExperience();
		}, delegate
		{
			this.OnLevelReachedAction();
		});
	}

	// Token: 0x06005A7F RID: 23167 RVA: 0x0019C154 File Offset: 0x0019A354
	public int GetDragonId()
	{
		return this._dragonId;
	}

	// Token: 0x06005A80 RID: 23168 RVA: 0x0019C15C File Offset: 0x0019A35C
	public void SetInitInfo(int dragonId)
	{
		if (this.DragonIcon != null)
		{
			this.DragonIcon.SetDragon(dragonId);
		}
		if (this.DragonLoader != null)
		{
			this.DragonLoader.ReloadDragon(dragonId, UserState.Instance.GetDragonOwnedById(dragonId).SelectedSkin, "GUILevel8", 140f, 121f, true);
		}
		this.LevelBadge.SetLevel(dragonId);
		this.dus = UserState.Instance.GetDragonOwnedById(dragonId);
		int level = this.dus.Level;
		this._initValue = (float)this.dus.GetCurrentLevelExperience() / (float)this.dus.GetNextLevelExperience();
		this._dragonId = dragonId;
		this.AmountExp.SetText(PrototypeHelper.FormatValueWithPoints(this.dus.GetCurrentLevelExperience()) + "/" + PrototypeHelper.FormatValueWithPoints(this.dus.GetNextLevelExperience()) + " XP", false);
		EndLevelInfo.Instance.ApplyXpToDragons(dragonId);
		int level2 = this.dus.Level;
		this._endValue = (float)this.dus.GetCurrentLevelExperience() / (float)this.dus.GetNextLevelExperience();
		this._amountTimes = level2 - level;
		if (this.dus.MaxLevel)
		{
			this.AmountExp.SetKey("MaxLives", false);
			this.ExperienceBar.SetStartSize(1f, "GUILevel9");
		}
		else
		{
			this.ExperienceBar.SetStartSize(this._initValue, "GUILevel9");
		}
	}

	// Token: 0x06005A81 RID: 23169 RVA: 0x0019C2E0 File Offset: 0x0019A4E0
	public void InitAnimation()
	{
		if (this.dus == null)
		{
			return;
		}
		if (this.dus.MaxLevel)
		{
			this.AmountExp.SetKey("MaxLives", false);
			this.OnEndUpdateExperience();
		}
		else
		{
			this.AmountExp.SetKey("tid_end_level_xp", false, new string[]
			{
				PrototypeHelper.FormatValueWithPoints(this.dus.GetCurrentLevelExperience()),
				PrototypeHelper.FormatValueWithPoints(this.dus.GetNextLevelExperience())
			});
			this.ExperienceBar.SetSize(this._initValue, this._endValue, this._amountTimes, delegate
			{
				this.OnEndUpdateExperience();
			}, delegate
			{
				this.OnLevelReachedAction();
			});
		}
	}

	// Token: 0x06005A82 RID: 23170 RVA: 0x0019C398 File Offset: 0x0019A598
	private void OnLevelReachedAction()
	{
		if (this._amountTimes > 0)
		{
			this._amountTimes--;
			this.LevelBadge.IncrementLevel();
			this.LevelBadge.Bounce();
		}
		MasterAudio.PlaySoundAndForget("ANDragonLevelUp", 1f, null, 0f, null);
		if (this.DragonLoader != null)
		{
			GameObject gameObject = this.DragonLoader.ContainerDragon.transform.GetChild(0).gameObject;
			GameObject gameObject2 = ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.DRAGON_LEVEL_UP, gameObject.transform.position + Vector3.up * 0.2f + Vector3.back, Quaternion.identity, -1);
			gameObject2.transform.ChangeLayerAndChildrens(LayerMask.NameToLayer("GUILevel5"));
			Animator componentInChildren = gameObject.GetComponentInChildren<Animator>();
			if (componentInChildren != null)
			{
				componentInChildren.SetTrigger("LevelUp");
			}
		}
	}

	// Token: 0x06005A83 RID: 23171 RVA: 0x0019C494 File Offset: 0x0019A694
	private void OnEndUpdateExperience()
	{
	}

	// Token: 0x04004B50 RID: 19280
	public DragonIconController DragonIcon;

	// Token: 0x04004B51 RID: 19281
	public LevelBadgeController LevelBadge;

	// Token: 0x04004B52 RID: 19282
	public FillBarController ExperienceBar;

	// Token: 0x04004B53 RID: 19283
	public UI3DDragonLoader DragonLoader;

	// Token: 0x04004B54 RID: 19284
	public UILabel AmountExp;

	// Token: 0x04004B55 RID: 19285
	private float _initValue;

	// Token: 0x04004B56 RID: 19286
	private float _endValue;

	// Token: 0x04004B57 RID: 19287
	private int _dragonId;

	// Token: 0x04004B58 RID: 19288
	private int _amountTimes;

	// Token: 0x04004B59 RID: 19289
	private DragonUserState dus;
}
