using System;
using UnityEngine;

// Token: 0x02000202 RID: 514
public class MA_Bootstrapper : MonoBehaviour
{
	// Token: 0x060010AE RID: 4270 RVA: 0x00034498 File Offset: 0x00032698
	private void Awake()
	{
	}

	// Token: 0x060010AF RID: 4271 RVA: 0x0003449C File Offset: 0x0003269C
	private void OnGUI()
	{
		GUI.Label(new Rect(20f, 40f, 640f, 190f), "This is the Bootstrapper Scene. Set it up in BuildSettings as the first Scene. Then add 'Game Scene' as the second Scene. Hit play. Master Audio is configured in 'persist between Scenes' mode. Finally, click 'Load Game Scene' button and notice how the music doesn't get interruped even though we're changing Scenes. Normally a Bootstrapper Scene would not be seen. We are illustrating how to set up though. Notice that no Sound Groups are set up in Master Audio. Sample music provided by Alchemy Studios. This music 'The Epic Trailer' (longer version) is available on the Asset Store!");
		if (GUI.Button(new Rect(100f, 150f, 150f, 100f), "Load Game Scene"))
		{
			Application.LoadLevel(1);
		}
	}
}
