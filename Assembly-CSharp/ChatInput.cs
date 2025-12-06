using System;
using UnityEngine;

// Token: 0x02000291 RID: 657
[AddComponentMenu("NGUI/Examples/Chat Input")]
[RequireComponent(typeof(UIInput))]
public class ChatInput : MonoBehaviour
{
	// Token: 0x06001526 RID: 5414 RVA: 0x0004D6AC File Offset: 0x0004B8AC
	private void Start()
	{
		this.mInput = base.GetComponent<UIInput>();
		this.mInput.label.maxLineCount = 1;
		if (this.fillWithDummyData && this.textList != null)
		{
			for (int i = 0; i < 30; i++)
			{
				this.textList.Add(string.Concat(new object[]
				{
					(i % 2 != 0) ? "[AAAAAA]" : "[FFFFFF]",
					"This is an example paragraph for the text list, testing line ",
					i,
					"[-]"
				}));
			}
		}
	}

	// Token: 0x06001527 RID: 5415 RVA: 0x0004D750 File Offset: 0x0004B950
	public void OnSubmit()
	{
		if (this.textList != null)
		{
			string text = NGUIText.StripSymbols(this.mInput.value);
			if (!string.IsNullOrEmpty(text))
			{
				this.textList.Add(text);
				this.mInput.value = string.Empty;
				this.mInput.isSelected = false;
			}
		}
	}

	// Token: 0x04000EF0 RID: 3824
	public UITextList textList;

	// Token: 0x04000EF1 RID: 3825
	public bool fillWithDummyData;

	// Token: 0x04000EF2 RID: 3826
	private UIInput mInput;
}
