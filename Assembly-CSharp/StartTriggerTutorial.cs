using System;
using UnityEngine;

// Token: 0x02000BBB RID: 3003
public class StartTriggerTutorial : MonoBehaviour
{
	// Token: 0x06005A45 RID: 23109 RVA: 0x0019B064 File Offset: 0x00199264
	private void OnTriggerEnter(Collider other)
	{
		if (other.tag == "Player" && this.tutorial)
		{
			this.tutorial.StartTutorial();
		}
	}

	// Token: 0x04004B31 RID: 19249
	public TutorialController tutorial;
}
