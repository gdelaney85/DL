using System;
using UnityEngine;

// Token: 0x02000D39 RID: 3385
public class ToolTipPlayButton : MonoBehaviour
{
	// Token: 0x06006479 RID: 25721 RVA: 0x001D895C File Offset: 0x001D6B5C
	private void Start()
	{
	}

	// Token: 0x0600647A RID: 25722 RVA: 0x001D8960 File Offset: 0x001D6B60
	public void setText(string text)
	{
		this.label.text = text;
	}

	// Token: 0x0600647B RID: 25723 RVA: 0x001D8970 File Offset: 0x001D6B70
	public void show()
	{
		base.gameObject.SetActive(true);
	}

	// Token: 0x0600647C RID: 25724 RVA: 0x001D8980 File Offset: 0x001D6B80
	public void hide()
	{
		base.gameObject.SetActive(false);
	}

	// Token: 0x04005639 RID: 22073
	public UISprite background;

	// Token: 0x0400563A RID: 22074
	public UILabel label;
}
