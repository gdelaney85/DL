using System;
using System.Collections.Generic;

// Token: 0x020004AF RID: 1199
public class ContainerGamePadData
{
	// Token: 0x06002742 RID: 10050 RVA: 0x000BA138 File Offset: 0x000B8338
	public ContainerGamePadData(Dictionary<string, Dictionary<string, ContainerGamePadData.ButtonData>> gamePads)
	{
		this.GamePads = gamePads;
	}

	// Token: 0x06002743 RID: 10051 RVA: 0x000BA154 File Offset: 0x000B8354
	public string GetConvertedJoystickStandarName(string name)
	{
		foreach (KeyValuePair<string, Dictionary<string, ContainerGamePadData.ButtonData>> keyValuePair in this.GamePads)
		{
			if (name.Contains(keyValuePair.Key))
			{
				return keyValuePair.Key;
			}
		}
		return name;
	}

	// Token: 0x04001C37 RID: 7223
	public Dictionary<string, Dictionary<string, ContainerGamePadData.ButtonData>> GamePads = new Dictionary<string, Dictionary<string, ContainerGamePadData.ButtonData>>();

	// Token: 0x020004B0 RID: 1200
	public class ButtonData
	{
		// Token: 0x06002744 RID: 10052 RVA: 0x000BA1D8 File Offset: 0x000B83D8
		public ButtonData(string idButton, string keyButton, string secondaryKeyButton, bool isJoystick)
		{
			this.IdButton = idButton;
			this.KeyButton = keyButton;
			this.SecondaryKeyButton = secondaryKeyButton;
			this.IsJoystick = isJoystick;
		}

		// Token: 0x170005CA RID: 1482
		// (get) Token: 0x06002745 RID: 10053 RVA: 0x000BA208 File Offset: 0x000B8408
		// (set) Token: 0x06002746 RID: 10054 RVA: 0x000BA210 File Offset: 0x000B8410
		public string IdButton { get; private set; }

		// Token: 0x170005CB RID: 1483
		// (get) Token: 0x06002747 RID: 10055 RVA: 0x000BA21C File Offset: 0x000B841C
		// (set) Token: 0x06002748 RID: 10056 RVA: 0x000BA224 File Offset: 0x000B8424
		public string KeyButton { get; private set; }

		// Token: 0x170005CC RID: 1484
		// (get) Token: 0x06002749 RID: 10057 RVA: 0x000BA230 File Offset: 0x000B8430
		// (set) Token: 0x0600274A RID: 10058 RVA: 0x000BA238 File Offset: 0x000B8438
		public string SecondaryKeyButton { get; private set; }

		// Token: 0x170005CD RID: 1485
		// (get) Token: 0x0600274B RID: 10059 RVA: 0x000BA244 File Offset: 0x000B8444
		// (set) Token: 0x0600274C RID: 10060 RVA: 0x000BA24C File Offset: 0x000B844C
		public bool IsJoystick { get; private set; }
	}
}
