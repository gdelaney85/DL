using System;
using UnityEngine;

// Token: 0x02000D6E RID: 3438
public class TutorialClimbTriggerGhost : MonoBehaviour
{
	// Token: 0x06006787 RID: 26503 RVA: 0x001E5008 File Offset: 0x001E3208
	private void Start()
	{
		this.ghost = (UnityEngine.Object.Instantiate(Resources.Load("PlayerDragonGhostEarthSmall"), base.transform.GetChild(0).position, base.transform.GetChild(0).rotation) as GameObject);
		this._dGCC = this.ghost.GetComponent<DragonGhostCharacterController>();
		this.ghost.transform.localScale = Vector3.zero;
	}

	// Token: 0x06006788 RID: 26504 RVA: 0x001E5078 File Offset: 0x001E3278
	private void OnTriggerEnter(Collider other)
	{
		if (other.tag == "Player" && this._firstEnter)
		{
			this._firstEnter = false;
			this._dGCC.Init(base.transform, true);
		}
	}

	// Token: 0x0400591B RID: 22811
	private bool _firstEnter = true;

	// Token: 0x0400591C RID: 22812
	private GameObject ghost;

	// Token: 0x0400591D RID: 22813
	private DragonGhostCharacterController _dGCC;
}
