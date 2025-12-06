using System;
using UnityEngine;

// Token: 0x02000BC0 RID: 3008
public class AttackButton : CircleButtonExtended
{
	// Token: 0x06005A61 RID: 23137 RVA: 0x0019BAC4 File Offset: 0x00199CC4
	public override void ButtonTouchDown()
	{
		DragonCharacterController player = UnityEngine.Object.FindObjectOfType<JoystickController>().GetPlayer();
		if (player)
		{
			TutorialManager.Instance.ThrowEvent(TutorialStep.TypeButton.ATTACK);
			player.GetComponent<PowerUpsDragonController>().Attack();
		}
	}

	// Token: 0x06005A62 RID: 23138 RVA: 0x0019BB00 File Offset: 0x00199D00
	public void UpdateUses(int uses)
	{
		this.numUses.SetText("x" + uses.ToString(), false);
		if (uses <= 0)
		{
			this.numUses.gameObject.SetActive(false);
		}
	}

	// Token: 0x04004B46 RID: 19270
	public UILabel numUses;
}
