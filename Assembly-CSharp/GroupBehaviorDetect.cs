using System;

// Token: 0x020009F3 RID: 2547
public class GroupBehaviorDetect : GroupBehavior
{
	// Token: 0x06004B6C RID: 19308 RVA: 0x00151B44 File Offset: 0x0014FD44
	public override void Start()
	{
		base.Start();
	}

	// Token: 0x06004B6D RID: 19309 RVA: 0x00151B4C File Offset: 0x0014FD4C
	public override void Update()
	{
		if (!this._triggered)
		{
			for (int i = 0; i < this._group.Length; i++)
			{
				if (this._group[i]._behaviorController.GetBehaviorState() == BehaviorController.BehaviorState.Active)
				{
					base.PropagateStateAngry();
					return;
				}
			}
		}
	}
}
