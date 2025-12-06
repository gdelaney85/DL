using System;
using UnityEngine;

// Token: 0x02000ADE RID: 2782
public class UIParentController : MonoBehaviour
{
	// Token: 0x06005256 RID: 21078 RVA: 0x0017B758 File Offset: 0x00179958
	private void Awake()
	{
		UIController instance = UIController.Instance;
		if (this.type == TYPE_UI_PARENT.POPUP)
		{
			instance.popupParent = base.gameObject;
			instance.popupTouchBackground = this.backgroundPopup;
		}
		else
		{
			instance.sceneParent = base.gameObject;
		}
	}

	// Token: 0x040042D8 RID: 17112
	public TYPE_UI_PARENT type;

	// Token: 0x040042D9 RID: 17113
	public GameObject backgroundPopup;
}
