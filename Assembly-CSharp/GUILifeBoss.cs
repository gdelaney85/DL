using System;
using UnityEngine;

// Token: 0x020009F8 RID: 2552
public class GUILifeBoss : MonoBehaviour
{
	// Token: 0x06004B84 RID: 19332 RVA: 0x00152444 File Offset: 0x00150644
	public void SetBossEnemy(IEnemy boss)
	{
		this._enemyBoss = boss;
	}

	// Token: 0x06004B85 RID: 19333 RVA: 0x00152450 File Offset: 0x00150650
	private void Start()
	{
		this.BossTexture.mainTexture = (Resources.Load(this.BossPortraitName) as Texture);
		this._lifePercent = this._enemyBoss.GetLifePercent();
		this._currentLifePercent = this._lifePercent;
		this._previousLifePercent = this._currentLifePercent;
		this._currentLives = this._enemyBoss.HP;
		this.HealthBarLabel.SetText(this._currentLives + " / " + this._enemyBoss.MaxHP, false);
		this._scale = base.transform.localScale;
	}

	// Token: 0x06004B86 RID: 19334 RVA: 0x001524F4 File Offset: 0x001506F4
	private void Update()
	{
		if (this._enemyBoss == null)
		{
			base.gameObject.SetActive(false);
			return;
		}
		this._time += Time.deltaTime;
		this._lifePercent = this._enemyBoss.GetLifePercent();
		if (this._currentLives != this._enemyBoss.HP)
		{
			int num = this._enemyBoss.HP - this._currentLives;
			GameObject gameObject = UnityEngine.Object.Instantiate(Resources.Load("DamageLabelPanelUI"), this.HealthBarLabel.transform.position, base.transform.rotation) as GameObject;
			gameObject.transform.parent = this.HealthBarLabel.transform;
			gameObject.transform.localPosition = Vector3.zero;
			GUILifeChange component = gameObject.GetComponent<GUILifeChange>();
			component.Init(num, -60f, num > 0, false);
			component.LookAtCamera = false;
			this._previousLifePercent = (float)this._currentLives / (float)this._enemyBoss.MaxHP;
			this._time = 0f;
			this._currentLives = this._enemyBoss.HP;
			this.HealthBarLabel.SetText(this._currentLives + " / " + this._enemyBoss.MaxHP, false);
			this.HealthBarSprite.width = (int)Mathf.Lerp((float)this.HealthBarSprite.minWidth, (float)this.StartWidth, this._lifePercent);
			this.TakeDamageEffect();
		}
		if (this._maxLives != this._enemyBoss.MaxHP)
		{
			this._maxLives = this._enemyBoss.MaxHP;
			this._previousLifePercent = (float)this._currentLives / (float)this._enemyBoss.MaxHP;
			this.HealthBarLabel.SetText(this._currentLives + " / " + this._enemyBoss.MaxHP, false);
		}
		if (this._currentLifePercent != this._lifePercent)
		{
			if (Mathf.Abs(this._lifePercent - this._currentLifePercent) < 0.01f)
			{
				this._currentLifePercent = this._lifePercent;
			}
			else if (this._lifePercent < this._currentLifePercent)
			{
				this._currentLifePercent = Mathf.Lerp(this._previousLifePercent, this._lifePercent, (this._time - 0.3f) / 0.6f);
			}
			else
			{
				this._currentLifePercent = this._lifePercent;
			}
			this.HealthLostSprite.width = (int)Mathf.Lerp((float)this.HealthLostSprite.minWidth, (float)this.StartWidth, this._currentLifePercent);
		}
	}

	// Token: 0x06004B87 RID: 19335 RVA: 0x0015279C File Offset: 0x0015099C
	public void Reload()
	{
		this.BossTexture.mainTexture = (Resources.Load(this.BossPortraitName) as Texture);
		this._lifePercent = this._enemyBoss.GetLifePercent();
		this._currentLifePercent = this._lifePercent;
		this._previousLifePercent = this._currentLifePercent;
		this.HealthBarSprite.width = (int)Mathf.Lerp((float)this.HealthBarSprite.minWidth, (float)this.StartWidth, this._lifePercent);
		this.HealthLostSprite.width = (int)Mathf.Lerp((float)this.HealthLostSprite.minWidth, (float)this.StartWidth, this._currentLifePercent);
		this._currentLives = this._enemyBoss.HP;
		this.HealthBarLabel.SetText(this._currentLives + " / " + this._enemyBoss.MaxHP, false);
	}

	// Token: 0x06004B88 RID: 19336 RVA: 0x00152884 File Offset: 0x00150A84
	private void TakeDamageEffect()
	{
		iTween.ScaleTo(base.gameObject, iTween.Hash(new object[]
		{
			"scale",
			this._scale * this._scaleFactor,
			"time",
			this._scaleTime,
			"oncomplete",
			"RestoreScale",
			"oncompletetarget",
			base.gameObject,
			"easetype",
			"linear",
			"ignoretimescale",
			true
		}));
	}

	// Token: 0x06004B89 RID: 19337 RVA: 0x00152924 File Offset: 0x00150B24
	private void RestoreScale()
	{
		iTween.ScaleTo(base.gameObject, iTween.Hash(new object[]
		{
			"scale",
			this._scale,
			"time",
			this._scaleTime,
			"easetype",
			"linear",
			"ignoretimescale",
			true
		}));
	}

	// Token: 0x04003B08 RID: 15112
	private const float EffectTime = 0.6f;

	// Token: 0x04003B09 RID: 15113
	private const float StayTime = 0.3f;

	// Token: 0x04003B0A RID: 15114
	public UITexture BossTexture;

	// Token: 0x04003B0B RID: 15115
	public UISprite HealthBarSprite;

	// Token: 0x04003B0C RID: 15116
	public UISprite HealthLostSprite;

	// Token: 0x04003B0D RID: 15117
	public UILabel HealthBarLabel;

	// Token: 0x04003B0E RID: 15118
	[HideInInspector]
	public string BossPortraitName;

	// Token: 0x04003B0F RID: 15119
	private IEnemy _enemyBoss;

	// Token: 0x04003B10 RID: 15120
	private float _lifePercent;

	// Token: 0x04003B11 RID: 15121
	private float _currentLifePercent;

	// Token: 0x04003B12 RID: 15122
	private float _previousLifePercent;

	// Token: 0x04003B13 RID: 15123
	private int _currentLives;

	// Token: 0x04003B14 RID: 15124
	private int _maxLives;

	// Token: 0x04003B15 RID: 15125
	private Vector3 _scale = Vector3.zero;

	// Token: 0x04003B16 RID: 15126
	private float _scaleFactor = 1.3f;

	// Token: 0x04003B17 RID: 15127
	private float _scaleTime = 0.25f;

	// Token: 0x04003B18 RID: 15128
	private float _time;

	// Token: 0x04003B19 RID: 15129
	public int StartWidth;
}
