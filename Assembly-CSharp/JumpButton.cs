using System;

// Token: 0x02000BC7 RID: 3015
public class JumpButton : CircleButtonExtended
{
	// Token: 0x06005A8D RID: 23181 RVA: 0x0019C530 File Offset: 0x0019A730
	public override void ButtonTouchDown()
	{
		if (IGameController.IGCInstance != null)
		{
			JoystickController joystickControllerRef = IGameController.IGCInstance.JoystickControllerRef;
			if (joystickControllerRef)
			{
				DragonCharacterController player = joystickControllerRef.GetPlayer();
				if (player)
				{
					player.DragonMovementController.Jump();
				}
			}
		}
	}
}
