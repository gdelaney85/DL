using System;
using UnityEngine;

// Token: 0x020002A4 RID: 676
[AddComponentMenu("NGUI/Interaction/Language Selection")]
[RequireComponent(typeof(UIPopupList))]
public class LanguageSelection : MonoBehaviour
{
	// Token: 0x06001563 RID: 5475 RVA: 0x0004E88C File Offset: 0x0004CA8C
	private void Awake()
	{
		this.mList = base.GetComponent<UIPopupList>();
		this.Refresh();
	}

	// Token: 0x06001564 RID: 5476 RVA: 0x0004E8A0 File Offset: 0x0004CAA0
	private void Start()
	{
		EventDelegate.Add(this.mList.onChange, delegate()
		{
			Localization.language = UIPopupList.current.value;
		});
	}

	// Token: 0x06001565 RID: 5477 RVA: 0x0004E8DC File Offset: 0x0004CADC
	public void Refresh()
	{
		if (this.mList != null && Localization.knownLanguages != null)
		{
			this.mList.Clear();
			int i = 0;
			int num = Localization.knownLanguages.Length;
			while (i < num)
			{
				this.mList.items.Add(Localization.knownLanguages[i]);
				i++;
			}
			this.mList.value = Localization.language;
		}
	}

	// Token: 0x04000F2E RID: 3886
	private UIPopupList mList;
}
