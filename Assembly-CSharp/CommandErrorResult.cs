using System;

// Token: 0x02000D62 RID: 3426
public class CommandErrorResult : EventArgs
{
	// Token: 0x0600662D RID: 26157 RVA: 0x001E02F0 File Offset: 0x001DE4F0
	public CommandErrorResult(bool result)
	{
		this.Result = result;
	}

	// Token: 0x17000B6E RID: 2926
	// (get) Token: 0x0600662E RID: 26158 RVA: 0x001E0300 File Offset: 0x001DE500
	// (set) Token: 0x0600662F RID: 26159 RVA: 0x001E0308 File Offset: 0x001DE508
	public bool Result { get; private set; }
}
