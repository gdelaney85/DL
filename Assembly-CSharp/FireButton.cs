using System;
using UnityEngine;

// Token: 0x02000BC5 RID: 3013
public class FireButton : CircleButtonExtended
{
	// Token: 0x06005A89 RID: 23177 RVA: 0x0019C4C0 File Offset: 0x0019A6C0
	public override void ButtonTouchDown()
	{
		DragonCharacterController player = UnityEngine.Object.FindObjectOfType<JoystickController>().GetPlayer();
		if (player)
		{
			player.GetComponent<PowerUpsDragonController>().Attack();
		}
	}
}
