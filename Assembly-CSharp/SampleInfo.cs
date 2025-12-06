using System;
using UnityEngine;

// Token: 0x020003D2 RID: 978
public class SampleInfo : MonoBehaviour
{
	// Token: 0x06001FC2 RID: 8130 RVA: 0x000975A0 File Offset: 0x000957A0
	private void OnGUI()
	{
		GUILayout.Label("iTween can spin, shake, punch, move, handle audio, fade color and transparency \nand much more with each task needing only one line of code.", new GUILayoutOption[0]);
		GUILayout.BeginHorizontal(new GUILayoutOption[0]);
		GUILayout.Label("iTween works with C#, JavaScript and Boo. For full documentation and examples visit:", new GUILayoutOption[0]);
		if (GUILayout.Button("http://itween.pixelplacement.com", new GUILayoutOption[0]))
		{
			Application.OpenURL("http://itween.pixelplacement.com");
		}
		GUILayout.EndHorizontal();
	}
}
