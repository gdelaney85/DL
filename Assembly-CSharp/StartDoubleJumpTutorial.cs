using System;
using UnityEngine;

// Token: 0x02000927 RID: 2343
public class StartDoubleJumpTutorial : MonoBehaviour
{
	// Token: 0x06004342 RID: 17218 RVA: 0x00126588 File Offset: 0x00124788
	private void OnTriggerEnter(Collider other)
	{
		if (other.tag == "Player" && this.tutorial)
		{
			this.tutorial.StartTutorial();
		}
	}

	// Token: 0x04003528 RID: 13608
	public TutorialDoubleJumpController tutorial;
}
