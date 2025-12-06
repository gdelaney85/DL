using System;

// Token: 0x0200036F RID: 879
public class AuthenticationValues
{
	// Token: 0x06001C9B RID: 7323 RVA: 0x000864B0 File Offset: 0x000846B0
	public AuthenticationValues()
	{
	}

	// Token: 0x06001C9C RID: 7324 RVA: 0x000864C4 File Offset: 0x000846C4
	public AuthenticationValues(string userId)
	{
		this.UserId = userId;
	}

	// Token: 0x17000408 RID: 1032
	// (get) Token: 0x06001C9D RID: 7325 RVA: 0x000864E0 File Offset: 0x000846E0
	// (set) Token: 0x06001C9E RID: 7326 RVA: 0x000864E8 File Offset: 0x000846E8
	public CustomAuthenticationType AuthType
	{
		get
		{
			return this.authType;
		}
		set
		{
			this.authType = value;
		}
	}

	// Token: 0x17000409 RID: 1033
	// (get) Token: 0x06001C9F RID: 7327 RVA: 0x000864F4 File Offset: 0x000846F4
	// (set) Token: 0x06001CA0 RID: 7328 RVA: 0x000864FC File Offset: 0x000846FC
	public string AuthGetParameters { get; set; }

	// Token: 0x1700040A RID: 1034
	// (get) Token: 0x06001CA1 RID: 7329 RVA: 0x00086508 File Offset: 0x00084708
	// (set) Token: 0x06001CA2 RID: 7330 RVA: 0x00086510 File Offset: 0x00084710
	public object AuthPostData { get; private set; }

	// Token: 0x1700040B RID: 1035
	// (get) Token: 0x06001CA3 RID: 7331 RVA: 0x0008651C File Offset: 0x0008471C
	// (set) Token: 0x06001CA4 RID: 7332 RVA: 0x00086524 File Offset: 0x00084724
	public string Token { get; set; }

	// Token: 0x1700040C RID: 1036
	// (get) Token: 0x06001CA5 RID: 7333 RVA: 0x00086530 File Offset: 0x00084730
	// (set) Token: 0x06001CA6 RID: 7334 RVA: 0x00086538 File Offset: 0x00084738
	public string UserId { get; set; }

	// Token: 0x06001CA7 RID: 7335 RVA: 0x00086544 File Offset: 0x00084744
	public virtual void SetAuthPostData(string stringData)
	{
		this.AuthPostData = ((!string.IsNullOrEmpty(stringData)) ? stringData : null);
	}

	// Token: 0x06001CA8 RID: 7336 RVA: 0x00086560 File Offset: 0x00084760
	public virtual void SetAuthPostData(byte[] byteData)
	{
		this.AuthPostData = byteData;
	}

	// Token: 0x06001CA9 RID: 7337 RVA: 0x0008656C File Offset: 0x0008476C
	public virtual void AddAuthParameter(string key, string value)
	{
		string text = (!string.IsNullOrEmpty(this.AuthGetParameters)) ? "&" : string.Empty;
		this.AuthGetParameters = string.Format("{0}{1}{2}={3}", new object[]
		{
			this.AuthGetParameters,
			text,
			Uri.EscapeDataString(key),
			Uri.EscapeDataString(value)
		});
	}

	// Token: 0x06001CAA RID: 7338 RVA: 0x000865D0 File Offset: 0x000847D0
	public override string ToString()
	{
		return string.Format("AuthenticationValues UserId: {0}, GetParameters: {1} Token available: {2}", this.UserId, this.AuthGetParameters, this.Token != null);
	}

	// Token: 0x04001648 RID: 5704
	private CustomAuthenticationType authType = CustomAuthenticationType.None;
}
