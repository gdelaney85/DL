using System;
using UnityEngine;

// Token: 0x020009F9 RID: 2553
public class GUILifeDragon : MonoBehaviour
{
	// Token: 0x06004B8C RID: 19340 RVA: 0x001529DC File Offset: 0x00150BDC
	private void Awake()
	{
		this._defaultWidth = this.HealthBarSprite.width;
	}

	// Token: 0x06004B8D RID: 19341 RVA: 0x001529F0 File Offset: 0x00150BF0
	public void Reset()
	{
		GUILifeDragon.LifeParticlesPlayer = true;
		this._lifePercent = 0f;
		this._currentLifePercent = 0f;
		this._previousLifePercent = 0f;
		this._currentLives = 1;
		this._maxLives = 1;
		this._scale = Vector3.zero;
		this._scaleFactor = 1.35f;
		this._scaleTime = 0.25f;
		this._time = 0f;
		this._startWidth = 0;
		this._warning_health_percent = -1f;
		this._recommendBoosterHealth = 0.3f;
		this.HealthBarSprite.width = this._defaultWidth;
		this.HealthLostSprite.width = this._defaultWidth;
		this.Init();
		this.SetupLifeData();
	}

	// Token: 0x06004B8E RID: 19342 RVA: 0x00152AAC File Offset: 0x00150CAC
	private void Init()
	{
		this._startWidth = this.HealthBarSprite.width;
		this._scale = base.transform.localScale;
		this._warning_health_percent = GameData.Instance.GetGlobalByKey("warning_health_percent", "0").AsFloat;
		this._recommendBoosterHealth = GameData.Instance.GetGlobalByKey("booster_recommend_health", "0").AsFloat;
	}

	// Token: 0x06004B8F RID: 19343 RVA: 0x00152B1C File Offset: 0x00150D1C
	private void SetupLifeData()
	{
		if (IGameController.IGCInstance != null)
		{
			this._lifePlayer = IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().GetComponent<LifePlayer>();
			this._previousLifePercent = this._lifePlayer.GetLifePercent();
			this._currentLifePercent = this._lifePlayer.GetLifePercent();
			this._currentLives = this._lifePlayer.GetHP();
			this.HealthBarLabel.SetKey("tid_powerup_remaining_uses", false, new string[]
			{
				this._currentLives.ToString(),
				this._lifePlayer.Life.ToString()
			});
		}
		else
		{
			Debug.LogException(new Exception("IGameController.IGCInstance is null"), this);
		}
	}

	// Token: 0x06004B90 RID: 19344 RVA: 0x00152BD4 File Offset: 0x00150DD4
	private void Update()
	{
		if (this._lifePlayer == null)
		{
			return;
		}
		this._time += Time.deltaTime;
		this._lifePercent = this._lifePlayer.GetLifePercent();
		if (this._currentLives != this._lifePlayer.GetHP())
		{
			if (GUILifeDragon.LifeParticlesPlayer)
			{
				int num = this._lifePlayer.GetHP() - this._currentLives;
				GameObject gameObject = UnityEngine.Object.Instantiate(Resources.Load("DamageLabelPanelUI"), this.HealthBarLabel.transform.position, base.transform.rotation) as GameObject;
				gameObject.transform.parent = this.HealthBarLabel.transform;
				gameObject.transform.localPosition = Vector3.zero;
				GUILifeChange component = gameObject.GetComponent<GUILifeChange>();
				component.Init(num, -50f, num > 0, true);
				component.LookAtCamera = false;
			}
			this._previousLifePercent = (float)this._currentLives / (float)this._lifePlayer.Life;
			this._time = 0f;
			this._currentLives = this._lifePlayer.GetHP();
			this.ApplyHealth();
			this.TakeDamageEffect();
		}
		if (this._maxLives != this._lifePlayer.Life)
		{
			this._maxLives = this._lifePlayer.Life;
			this._previousLifePercent = (float)this._currentLives / (float)this._lifePlayer.Life;
			this.HealthBarLabel.SetKey("tid_powerup_remaining_uses", false, new string[]
			{
				this._currentLives.ToString(),
				this._lifePlayer.Life.ToString()
			});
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
			this.CheckRecommended();
			this.HealthLostSprite.width = (int)Mathf.Lerp((float)this.HealthLostSprite.minWidth, (float)this._startWidth, this._currentLifePercent);
		}
		if (this._lifePercent <= this._warning_health_percent)
		{
			if (!this.LowHealthEffect.enabled)
			{
				this.LowHealthEffect.enabled = true;
			}
		}
		else if (this.LowHealthEffect.enabled)
		{
			this.LowHealthEffect.enabled = false;
		}
	}

	// Token: 0x06004B91 RID: 19345 RVA: 0x00152E80 File Offset: 0x00151080
	private void ApplyHealth()
	{
		this.HealthBarLabel.SetKey("tid_powerup_remaining_uses", false, new string[]
		{
			this._currentLives.ToString(),
			this._lifePlayer.Life.ToString()
		});
		this.HealthBarSprite.width = (int)Mathf.Lerp((float)this.HealthBarSprite.minWidth, (float)this._startWidth, this._lifePercent);
	}

	// Token: 0x06004B92 RID: 19346 RVA: 0x00152EF0 File Offset: 0x001510F0
	private void CheckRecommended()
	{
		if (!this._lifePlayer.Dead && this._currentLifePercent <= this._recommendBoosterHealth && GameController.instance.CanPlayerUseItems() && !NodeMapHelper.IsBossNode(GAMEMODE.EPISODE, UserState.Instance.CurrentLevel))
		{
			ItemData itemById = GameData.Instance.GetItemById(8);
			GUIMain.Instance.RecommendBooster(itemById);
		}
		else
		{
			ItemData itemById2 = GameData.Instance.GetItemById(8);
			GUIMain.Instance.RemoveRecommendBooster(itemById2);
		}
	}

	// Token: 0x06004B93 RID: 19347 RVA: 0x00152F78 File Offset: 0x00151178
	public void Reload()
	{
		this.SetupLifeData();
		this.HealthBarSprite.width = (int)Mathf.Lerp((float)this.HealthBarSprite.minWidth, (float)this._startWidth, this._lifePercent);
		this.HealthLostSprite.width = (int)Mathf.Lerp((float)this.HealthLostSprite.minWidth, (float)this._startWidth, this._currentLifePercent);
	}

	// Token: 0x06004B94 RID: 19348 RVA: 0x00152FE0 File Offset: 0x001511E0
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

	// Token: 0x06004B95 RID: 19349 RVA: 0x00153080 File Offset: 0x00151280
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

	// Token: 0x04003B1A RID: 15130
	private const string TIdPowerUpRemainingUses = "tid_powerup_remaining_uses";

	// Token: 0x04003B1B RID: 15131
	private const float EffectTime = 0.6f;

	// Token: 0x04003B1C RID: 15132
	private const float StayTime = 0.3f;

	// Token: 0x04003B1D RID: 15133
	public static bool LifeParticlesPlayer = true;

	// Token: 0x04003B1E RID: 15134
	public UISprite HealthBarSprite;

	// Token: 0x04003B1F RID: 15135
	public UISprite HealthLostSprite;

	// Token: 0x04003B20 RID: 15136
	public UILabel HealthBarLabel;

	// Token: 0x04003B21 RID: 15137
	public UISprite DragonBackgroundSprite;

	// Token: 0x04003B22 RID: 15138
	public GUILifeDragonLowHealthEffect LowHealthEffect;

	// Token: 0x04003B23 RID: 15139
	private LifePlayer _lifePlayer;

	// Token: 0x04003B24 RID: 15140
	private float _lifePercent;

	// Token: 0x04003B25 RID: 15141
	private float _currentLifePercent;

	// Token: 0x04003B26 RID: 15142
	private float _previousLifePercent;

	// Token: 0x04003B27 RID: 15143
	private int _currentLives;

	// Token: 0x04003B28 RID: 15144
	private int _maxLives;

	// Token: 0x04003B29 RID: 15145
	private Vector3 _scale = Vector3.zero;

	// Token: 0x04003B2A RID: 15146
	private float _scaleFactor = 1.35f;

	// Token: 0x04003B2B RID: 15147
	private float _scaleTime = 0.25f;

	// Token: 0x04003B2C RID: 15148
	private float _time;

	// Token: 0x04003B2D RID: 15149
	private int _startWidth;

	// Token: 0x04003B2E RID: 15150
	private int _defaultWidth;

	// Token: 0x04003B2F RID: 15151
	private float _warning_health_percent = -1f;

	// Token: 0x04003B30 RID: 15152
	private float _recommendBoosterHealth = 0.3f;
}
