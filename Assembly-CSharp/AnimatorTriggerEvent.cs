using System;
using UnityEngine;

// Token: 0x02000A1D RID: 2589
public class AnimatorTriggerEvent : MonoBehaviour
{
	// Token: 0x06004CD2 RID: 19666 RVA: 0x001590E4 File Offset: 0x001572E4
	private void Update()
	{
		Animator componentInChildren = base.GetComponentInChildren<Animator>();
		if (componentInChildren)
		{
			componentInChildren.SetTrigger(this.TriggerName);
			UnityEngine.Object.Destroy(this);
		}
	}

	// Token: 0x04003C29 RID: 15401
	public string TriggerName;
}
