using System;
using UnityEngine;

// Token: 0x02000BC6 RID: 3014
public class FlyButton : CircleButtonExtended
{
	// Token: 0x06005A8B RID: 23179 RVA: 0x0019C4F8 File Offset: 0x0019A6F8
	public override void ButtonTouchDown()
	{
		DragonCharacterController player = UnityEngine.Object.FindObjectOfType<JoystickController>().GetPlayer();
		if (player)
		{
			player.DragonMovementController.TriggerSpecialAbility();
		}
	}
}
