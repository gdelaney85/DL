using System;
using UnityEngine;

// Token: 0x02000A54 RID: 2644
public class ButtonInitController : MonoBehaviour
{
	// Token: 0x06004DE3 RID: 19939 RVA: 0x0015E1A8 File Offset: 0x0015C3A8
	public void Reload(bool enabled)
	{
		this.UpdateButton(enabled);
	}

	// Token: 0x06004DE4 RID: 19940 RVA: 0x0015E1B4 File Offset: 0x0015C3B4
	private void UpdateButton(bool enabled)
	{
		base.GetComponent<Collider>().enabled = enabled;
		if (!enabled)
		{
			this.buttonLocked.SetActive(true);
			this.buttonEnabled.SetActive(false);
		}
		else
		{
			this.buttonLocked.SetActive(false);
			this.buttonEnabled.SetActive(true);
		}
	}

	// Token: 0x04003D1D RID: 15645
	public GameObject buttonEnabled;

	// Token: 0x04003D1E RID: 15646
	public GameObject buttonLocked;
}
