using System;
using UnityEngine;

// Token: 0x020002DB RID: 731
[RequireComponent(typeof(UISlider))]
[AddComponentMenu("NGUI/Interaction/Sound Volume")]
public class UISoundVolume : MonoBehaviour
{
	// Token: 0x06001714 RID: 5908 RVA: 0x0005A79C File Offset: 0x0005899C
	private void Awake()
	{
		UISlider component = base.GetComponent<UISlider>();
		component.value = NGUITools.soundVolume;
		EventDelegate.Add(component.onChange, new EventDelegate.Callback(this.OnChange));
	}

	// Token: 0x06001715 RID: 5909 RVA: 0x0005A7D4 File Offset: 0x000589D4
	private void OnChange()
	{
		NGUITools.soundVolume = UIProgressBar.current.value;
	}
}
