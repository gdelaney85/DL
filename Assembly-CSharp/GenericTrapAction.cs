using System;
using UnityEngine;

// Token: 0x02000C71 RID: 3185
public class GenericTrapAction : MonoBehaviour
{
	// Token: 0x06005F2B RID: 24363 RVA: 0x001B7350 File Offset: 0x001B5550
	public virtual void Execute(STATE_SWITCH stateSwitch)
	{
	}

	// Token: 0x06005F2C RID: 24364 RVA: 0x001B7354 File Offset: 0x001B5554
	public void SetCallbackStateSwitch(SwitchGenericButton.GetStateSwitchCallback _callback)
	{
		this._getSwitchState = _callback;
	}

	// Token: 0x04004FE5 RID: 20453
	protected SwitchGenericButton.GetStateSwitchCallback _getSwitchState;
}
