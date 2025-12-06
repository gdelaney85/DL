using System;
using UnityEngine;

// Token: 0x02000A09 RID: 2569
public class SkillEffect : MonoBehaviour
{
	// Token: 0x06004C76 RID: 19574 RVA: 0x00157004 File Offset: 0x00155204
	private void Init()
	{
		DragonUserState dragonOwnedById = UserState.Instance.GetDragonOwnedById(UserState.Instance.CurrentDragonID);
		this._numHits = (int)dragonOwnedById.StatAttackNumber();
		this._percTimeBooster = dragonOwnedById.StatBoosterDuration();
	}

	// Token: 0x06004C77 RID: 19575 RVA: 0x00157040 File Offset: 0x00155240
	private void Start()
	{
		this.Init();
		if (this._haveStartShield)
		{
			ItemData itemById = GameData.Instance.GetItemById(2);
			PowerUpItem powerup = GameData.Instance.ItemManager.FindPowerUpByTypeAndCategory(itemById.ItemType, itemById.ItemCategory);
			base.GetComponent<DragonCharacterController>().PowerUpDragonController.PickedUpPowerUpWithId(powerup, true);
		}
		if (this._haveStartAttack && base.GetComponent<DragonInputsController>().GetJoystickController().FireButton)
		{
			ItemData itemById2 = GameData.Instance.GetItemById(0);
			PowerUpItem powerUpItem = GameData.Instance.ItemManager.FindPowerUpByTypeAndCategory(itemById2.ItemType, itemById2.ItemCategory);
			this.CheckSkillsDragon(powerUpItem, true);
			base.GetComponent<DragonCharacterController>().PowerUpDragonController.PickedUpPowerUpWithId(powerUpItem, true);
		}
		if (this._haveStartAcrobat && this._percStartAcrobat > 0f)
		{
			base.GetComponent<DragonCharacterController>().DragonMovementController.kJumpSpeedMax += this._percStartAcrobat * base.GetComponent<DragonCharacterController>().DragonMovementController.kJumpSpeedMax;
		}
	}

	// Token: 0x06004C78 RID: 19576 RVA: 0x00157148 File Offset: 0x00155348
	public void CheckSkillsDragon(PowerUpItem powerUp, bool reload)
	{
		if (powerUp != null)
		{
			switch (powerUp.ItemType)
			{
			case PowerUpType.ATTACK:
			case PowerUpType.SPECIAL_ATTACK:
			{
				int num = (int)((ActivePowerUpItem)powerUp).RemainingUses;
				((ActivePowerUpItem)powerUp).SetHits((!reload) ? (this._numHits + num) : this._numHits);
				break;
			}
			case PowerUpType.TURBO:
			case PowerUpType.INVULNERABLE:
				((PassivePowerUpItem)powerUp).AddExtraTime(this._percTimeBooster * powerUp.Duration);
				break;
			}
		}
	}

	// Token: 0x04003BE5 RID: 15333
	private bool _haveStartShield;

	// Token: 0x04003BE6 RID: 15334
	private bool _haveStartAcrobat;

	// Token: 0x04003BE7 RID: 15335
	private bool _haveStartAttack;

	// Token: 0x04003BE8 RID: 15336
	private float _percTimeBooster;

	// Token: 0x04003BE9 RID: 15337
	private int _numHits;

	// Token: 0x04003BEA RID: 15338
	private float _percStartAcrobat;
}
