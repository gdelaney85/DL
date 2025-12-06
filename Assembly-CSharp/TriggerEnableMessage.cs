using System;
using UnityEngine;

// Token: 0x02000A3E RID: 2622
public class TriggerEnableMessage : MonoBehaviour
{
	// Token: 0x06004D7B RID: 19835 RVA: 0x0015C390 File Offset: 0x0015A590
	private void OnTriggerEnter(Collider other)
	{
		if (other.CompareTag("Player") && GUIManager.instance != null && this.TidTextTrigger != string.Empty)
		{
			this._enabled = true;
			GUIManager.instance.ShowInfoMessage(true, this.TidTextTrigger, Color.white);
		}
	}

	// Token: 0x06004D7C RID: 19836 RVA: 0x0015C3F0 File Offset: 0x0015A5F0
	private void OnTriggerExit(Collider other)
	{
		if (other.CompareTag("Player") && GUIManager.instance != null)
		{
			this._enabled = false;
			GUIManager.instance.ShowInfoMessage(false, this.TidTextTrigger, Color.white);
		}
	}

	// Token: 0x06004D7D RID: 19837 RVA: 0x0015C43C File Offset: 0x0015A63C
	private void OnDisable()
	{
		if (GUIManager.instance != null && this._enabled)
		{
			this._enabled = false;
			GUIManager.instance.ShowInfoMessage(false, this.TidTextTrigger, Color.white);
		}
	}

	// Token: 0x04003CC8 RID: 15560
	public string TidTextTrigger;

	// Token: 0x04003CC9 RID: 15561
	private bool _enabled;
}
