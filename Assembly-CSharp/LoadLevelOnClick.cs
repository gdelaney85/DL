using System;
using UnityEngine;
using UnityEngine.SceneManagement;

// Token: 0x02000298 RID: 664
[AddComponentMenu("NGUI/Examples/Load Level On Click")]
public class LoadLevelOnClick : MonoBehaviour
{
	// Token: 0x06001540 RID: 5440 RVA: 0x0004DCC8 File Offset: 0x0004BEC8
	private void OnClick()
	{
		if (!string.IsNullOrEmpty(this.levelName))
		{
			SceneManager.LoadScene(this.levelName);
		}
	}

	// Token: 0x04000F09 RID: 3849
	public string levelName;
}
