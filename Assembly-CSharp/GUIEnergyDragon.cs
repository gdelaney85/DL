using System;
using UnityEngine;

// Token: 0x020009F7 RID: 2551
public class GUIEnergyDragon : MonoBehaviour
{
	// Token: 0x06004B79 RID: 19321 RVA: 0x00151E64 File Offset: 0x00150064
	private void Start()
	{
		this._currentEnergyPercent = 0f;
		this._currentEnergy = 0;
		this._maxEnergy = 0;
		if (IGameController.IGCInstance != null && IGameController.IGCInstance.PlayerControllerProxyRef != null)
		{
			DragonMovementController dragonMovementController = IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().DragonMovementController;
			if (dragonMovementController != null)
			{
				this._currentEnergyPercent = dragonMovementController.GetEnergyPercent();
				this._currentEnergy = dragonMovementController.Energy;
				this._maxEnergy = dragonMovementController.MaxEnergy;
			}
		}
		this._startWidth = this.EnergyBarSprite.width;
		this._scale = base.transform.localScale;
	}

	// Token: 0x06004B7A RID: 19322 RVA: 0x00151F10 File Offset: 0x00150110
	private void Update()
	{
		this._time += Time.deltaTime;
		if (IGameController.IGCInstance != null && IGameController.IGCInstance.PlayerControllerProxyRef != null)
		{
			DragonMovementController dragonMovementController = IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().DragonMovementController;
			if (dragonMovementController != null)
			{
				this.CalcCurrentEnergy(dragonMovementController);
				this.CalcMaxEnergy(dragonMovementController);
				this.CalcEnergyPercent(dragonMovementController);
				this.ShowBarEffect(dragonMovementController);
			}
		}
	}

	// Token: 0x06004B7B RID: 19323 RVA: 0x00151F8C File Offset: 0x0015018C
	private void CalcCurrentEnergy(DragonMovementController dragonMovement)
	{
		this._energyPercent = dragonMovement.GetEnergyPercent();
		if (this._currentEnergy != dragonMovement.Energy)
		{
			if (dragonMovement.Energy < this._currentEnergy)
			{
				this._time = 0f;
			}
			this._currentEnergy = dragonMovement.Energy;
		}
	}

	// Token: 0x06004B7C RID: 19324 RVA: 0x00151FE0 File Offset: 0x001501E0
	private void CalcMaxEnergy(DragonMovementController dragonMovement)
	{
		if (this._maxEnergy != dragonMovement.MaxEnergy)
		{
			this._maxEnergy = dragonMovement.MaxEnergy;
		}
	}

	// Token: 0x06004B7D RID: 19325 RVA: 0x00152000 File Offset: 0x00150200
	private void CalcEnergyPercent(DragonMovementController dragonMovement)
	{
		if (this._currentEnergyPercent != this._energyPercent)
		{
			if (Mathf.Abs(this._energyPercent - this._currentEnergyPercent) < 0.01f)
			{
				this._currentEnergyPercent = this._energyPercent;
			}
			else if (this._energyPercent < this._currentEnergyPercent)
			{
				if (this._time > 0.3f)
				{
					this._currentEnergyPercent = Mathf.MoveTowards(this._currentEnergyPercent, this._energyPercent, 0.5f * Time.deltaTime);
				}
			}
			else
			{
				this._currentEnergyPercent = this._energyPercent;
			}
			this.EnergyLostSprite.width = (int)Mathf.Lerp((float)this.EnergyLostSprite.minWidth, (float)this._startWidth, this._currentEnergyPercent);
			this.EnergyBarSprite.width = (int)Mathf.Lerp((float)this.EnergyBarSprite.minWidth, (float)this._startWidth, this._energyPercent);
		}
	}

	// Token: 0x06004B7E RID: 19326 RVA: 0x001520F4 File Offset: 0x001502F4
	private void ShowBarEffect(DragonMovementController dragonMovement)
	{
		if (dragonMovement.AbilityCost <= (float)dragonMovement.Energy)
		{
			if (this.EnergyBarSprite.spriteName != "gr-bar-blue")
			{
				this.EnergyBarSprite.spriteName = "gr-bar-blue";
			}
			if (IGameController.IGCInstance != null && IGameController.IGCInstance.JoystickControllerRef != null && IGameController.IGCInstance.JoystickControllerRef.FlyButton != null)
			{
				IGameController.IGCInstance.JoystickControllerRef.FlyButton.SetBaseColor(Color.white);
			}
		}
		else
		{
			if (this.EnergyBarSprite.spriteName != "gr-bar-red")
			{
				this.EnergyBarSprite.spriteName = "gr-bar-red";
			}
			if (IGameController.IGCInstance != null && IGameController.IGCInstance.JoystickControllerRef != null && IGameController.IGCInstance.JoystickControllerRef.FlyButton != null)
			{
				IGameController.IGCInstance.JoystickControllerRef.FlyButton.SetBaseColor(Color.red);
			}
		}
	}

	// Token: 0x06004B7F RID: 19327 RVA: 0x0015221C File Offset: 0x0015041C
	public void Reload()
	{
		DragonCharacterController dragon = IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon();
		this._currentEnergyPercent = dragon.DragonMovementController.GetEnergyPercent();
		this.EnergyBarSprite.width = (int)Mathf.Lerp((float)this.EnergyBarSprite.minWidth, (float)this._startWidth, this._energyPercent);
		this.EnergyLostSprite.width = (int)Mathf.Lerp((float)this.EnergyLostSprite.minWidth, (float)this._startWidth, this._currentEnergyPercent);
		this._currentEnergy = dragon.DragonMovementController.Energy;
		this._maxEnergy = dragon.DragonMovementController.MaxEnergy;
	}

	// Token: 0x06004B80 RID: 19328 RVA: 0x001522C0 File Offset: 0x001504C0
	public void ScaleEffect()
	{
		if (!this._scaling)
		{
			this._scaling = true;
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
	}

	// Token: 0x06004B81 RID: 19329 RVA: 0x00152374 File Offset: 0x00150574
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
			true,
			"oncomplete",
			"ScaleFinished",
			"oncompletetarget",
			base.gameObject
		}));
	}

	// Token: 0x06004B82 RID: 19330 RVA: 0x0015240C File Offset: 0x0015060C
	private void ScaleFinished()
	{
		this._scaling = false;
	}

	// Token: 0x04003AFA RID: 15098
	private const float EffectTime = 0.6f;

	// Token: 0x04003AFB RID: 15099
	private const float StayTime = 0.3f;

	// Token: 0x04003AFC RID: 15100
	public UISprite EnergyBarSprite;

	// Token: 0x04003AFD RID: 15101
	public UISprite EnergyLostSprite;

	// Token: 0x04003AFE RID: 15102
	private float _energyPercent;

	// Token: 0x04003AFF RID: 15103
	private float _currentEnergyPercent;

	// Token: 0x04003B00 RID: 15104
	private int _currentEnergy;

	// Token: 0x04003B01 RID: 15105
	private int _maxEnergy;

	// Token: 0x04003B02 RID: 15106
	private Vector3 _scale = Vector3.zero;

	// Token: 0x04003B03 RID: 15107
	private float _scaleFactor = 1.3f;

	// Token: 0x04003B04 RID: 15108
	private float _scaleTime = 0.15f;

	// Token: 0x04003B05 RID: 15109
	private bool _scaling;

	// Token: 0x04003B06 RID: 15110
	private float _time;

	// Token: 0x04003B07 RID: 15111
	private int _startWidth;
}
