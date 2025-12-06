using System;
using UnityEngine;

// Token: 0x020009FB RID: 2555
public class GUILifeEnemy : MonoBehaviour
{
	// Token: 0x06004B9D RID: 19357 RVA: 0x001533A0 File Offset: 0x001515A0
	private void Start()
	{
		this._hsbHGreen = HSBColor.FromColor(Color.green).h;
		this._hsbHRed = HSBColor.FromColor(Color.red).h;
		this._currentLives = this.Enemy.HP;
		this._currentLifePercent = 1f;
		this.progressBar.value = 1f;
		this.HealthBarSprite.color = this.GetColorForLifePercent(this._currentLifePercent);
		this.HealthBarLabel.SetKey("tid_powerup_remaining_uses", false, new string[]
		{
			this._currentLives.ToString(),
			this.Enemy.MaxHP.ToString()
		});
		this.FaceToScreen(Camera.main);
		int lastDamageTaken = this.Enemy.GetLastDamageTaken();
		if (lastDamageTaken > 0)
		{
			this.ThrowLifeCHangeParticle(-lastDamageTaken);
			this.Enemy.ResetLastDamageTaken();
		}
	}

	// Token: 0x06004B9E RID: 19358 RVA: 0x0015348C File Offset: 0x0015168C
	private void FaceToScreen(Camera cam)
	{
		if (cam != null)
		{
			base.transform.LookAt(base.transform.position + cam.transform.forward * 2f);
		}
	}

	// Token: 0x06004B9F RID: 19359 RVA: 0x001534D8 File Offset: 0x001516D8
	private void Update()
	{
		this.FaceToScreen(Camera.main);
		float lifePercent = this.Enemy.GetLifePercent();
		if (lifePercent != this._currentLifePercent)
		{
			if (Mathf.Abs(lifePercent - this._currentLifePercent) < 0.01f)
			{
				this._currentLifePercent = lifePercent;
			}
			else
			{
				this._currentLifePercent = Mathf.Lerp(this._currentLifePercent, lifePercent, 0.1f);
			}
			this.progressBar.value = Mathf.Clamp(this._currentLifePercent, 0f, 1f);
			this.HealthBarSprite.color = this.GetColorForLifePercent(this._currentLifePercent);
		}
		if (this._currentLives != this.Enemy.HP)
		{
			this._currentLives = this.Enemy.HP;
			this.HealthBarLabel.SetKey("tid_powerup_remaining_uses", false, new string[]
			{
				this._currentLives.ToString(),
				this.Enemy.MaxHP.ToString()
			});
		}
		int lastDamageTaken = this.Enemy.GetLastDamageTaken();
		if (lastDamageTaken > 0)
		{
			this.ThrowLifeCHangeParticle(-lastDamageTaken);
			this.Enemy.ResetLastDamageTaken();
		}
	}

	// Token: 0x06004BA0 RID: 19360 RVA: 0x00153600 File Offset: 0x00151800
	private void ThrowLifeCHangeParticle(int damage)
	{
		if (GUILifeEnemy.LifeParticlesEnemies)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate(Resources.Load("DamageLabelPanel"), base.transform.position, base.transform.rotation) as GameObject;
			gameObject.GetComponent<GUILifeChange>().Init(damage, 1.5f, false, false);
		}
	}

	// Token: 0x06004BA1 RID: 19361 RVA: 0x00153658 File Offset: 0x00151858
	private Color GetColorForLifePercent(float percent)
	{
		float h = Mathf.Lerp(this._hsbHRed, this._hsbHGreen, percent);
		HSBColor hsbcolor = new HSBColor(h, 1f, 1f);
		return hsbcolor.ToColor();
	}

	// Token: 0x04003B3A RID: 15162
	public static bool LifeParticlesEnemies = true;

	// Token: 0x04003B3B RID: 15163
	public IEnemy Enemy;

	// Token: 0x04003B3C RID: 15164
	public UISprite HealthBarSprite;

	// Token: 0x04003B3D RID: 15165
	public UILabel HealthBarLabel;

	// Token: 0x04003B3E RID: 15166
	public UIProgressBar progressBar;

	// Token: 0x04003B3F RID: 15167
	private float _currentLifePercent;

	// Token: 0x04003B40 RID: 15168
	private int _currentLives;

	// Token: 0x04003B41 RID: 15169
	private float _hsbHGreen;

	// Token: 0x04003B42 RID: 15170
	private float _hsbHRed;
}
