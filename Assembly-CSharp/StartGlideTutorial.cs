using System;
using UnityEngine;

// Token: 0x02000BBA RID: 3002
public class StartGlideTutorial : MonoBehaviour
{
	// Token: 0x06005A43 RID: 23107 RVA: 0x0019B01C File Offset: 0x0019921C
	private void OnTriggerEnter(Collider other)
	{
		if (other.tag == "Player" && this.tutorial)
		{
			this.tutorial.StartTutorial();
		}
	}

	// Token: 0x04004B30 RID: 19248
	public TutorialController tutorial;
}
