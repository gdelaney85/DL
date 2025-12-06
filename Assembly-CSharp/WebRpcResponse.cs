using System;
using System.Collections.Generic;
using ExitGames.Client.Photon;

// Token: 0x0200037B RID: 891
public class WebRpcResponse
{
	// Token: 0x06001D8E RID: 7566 RVA: 0x0008CEAC File Offset: 0x0008B0AC
	public WebRpcResponse(OperationResponse response)
	{
		object obj;
		response.Parameters.TryGetValue(209, out obj);
		this.Name = (obj as string);
		response.Parameters.TryGetValue(207, out obj);
		this.ReturnCode = ((obj == null) ? -1 : ((int)((byte)obj)));
		response.Parameters.TryGetValue(208, out obj);
		this.Parameters = (obj as Dictionary<string, object>);
		response.Parameters.TryGetValue(206, out obj);
		this.DebugMessage = (obj as string);
	}

	// Token: 0x1700042E RID: 1070
	// (get) Token: 0x06001D8F RID: 7567 RVA: 0x0008CF48 File Offset: 0x0008B148
	// (set) Token: 0x06001D90 RID: 7568 RVA: 0x0008CF50 File Offset: 0x0008B150
	public string Name { get; private set; }

	// Token: 0x1700042F RID: 1071
	// (get) Token: 0x06001D91 RID: 7569 RVA: 0x0008CF5C File Offset: 0x0008B15C
	// (set) Token: 0x06001D92 RID: 7570 RVA: 0x0008CF64 File Offset: 0x0008B164
	public int ReturnCode { get; private set; }

	// Token: 0x17000430 RID: 1072
	// (get) Token: 0x06001D93 RID: 7571 RVA: 0x0008CF70 File Offset: 0x0008B170
	// (set) Token: 0x06001D94 RID: 7572 RVA: 0x0008CF78 File Offset: 0x0008B178
	public string DebugMessage { get; private set; }

	// Token: 0x17000431 RID: 1073
	// (get) Token: 0x06001D95 RID: 7573 RVA: 0x0008CF84 File Offset: 0x0008B184
	// (set) Token: 0x06001D96 RID: 7574 RVA: 0x0008CF8C File Offset: 0x0008B18C
	public Dictionary<string, object> Parameters { get; private set; }

	// Token: 0x06001D97 RID: 7575 RVA: 0x0008CF98 File Offset: 0x0008B198
	public string ToStringFull()
	{
		return string.Format("{0}={2}: {1} \"{3}\"", new object[]
		{
			this.Name,
			SupportClass.DictionaryToString(this.Parameters),
			this.ReturnCode,
			this.DebugMessage
		});
	}
}
