using System;
using DarkTonic.MasterAudio;
using UnityEngine;

// Token: 0x02000A42 RID: 2626
[RequireComponent(typeof(PlatformDynamic))]
public class WagonSound : MonoBehaviour
{
	// Token: 0x06004D8E RID: 19854 RVA: 0x0015C784 File Offset: 0x0015A984
	private void Start()
	{
		this._platform = base.GetComponent<PlatformDynamic>();
	}

	// Token: 0x06004D8F RID: 19855 RVA: 0x0015C794 File Offset: 0x0015A994
	private void Update()
	{
		if (!this._started && this._platform.GetCurrentIndexPath() > 0)
		{
			MasterAudio.PlaySoundAndForget("GPWagonStart", 1f, null, 0f, null);
			this._psr = MasterAudio.PlaySound("GPWagonLoop", 1f, null, 0f, null, false, false);
			this._started = true;
		}
		else if (this._started && this._platform.GetCurrentIndexPath() >= 2)
		{
			if (this._psr != null)
			{
				this._psr.ActingVariation.Stop(false);
				this._psr = null;
			}
			UnityEngine.Object.Destroy(this);
		}
	}

	// Token: 0x04003CD9 RID: 15577
	private PlatformDynamic _platform;

	// Token: 0x04003CDA RID: 15578
	private PlaySoundResult _psr;

	// Token: 0x04003CDB RID: 15579
	private bool _started;
}
