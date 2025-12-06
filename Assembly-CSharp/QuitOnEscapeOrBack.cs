using System;
using UnityEngine;

// Token: 0x020003B8 RID: 952
public class QuitOnEscapeOrBack : MonoBehaviour
{
	// Token: 0x06001F51 RID: 8017 RVA: 0x00094DE8 File Offset: 0x00092FE8
	private void Update()
	{
		if (Input.GetKeyDown(KeyCode.Escape))
		{
			Application.Quit();
		}
	}
}
