using System;

// Token: 0x02000D6C RID: 3436
public class TrackingSessionData
{
	// Token: 0x0600676F RID: 26479 RVA: 0x001E4CEC File Offset: 0x001E2EEC
	public TrackingSessionData()
	{
		this.Init();
	}

	// Token: 0x06006770 RID: 26480 RVA: 0x001E4D04 File Offset: 0x001E2F04
	private void Init()
	{
		this._currentEventNumber = 1;
		this.SessionId = string.Empty;
	}

	// Token: 0x17000BA4 RID: 2980
	// (get) Token: 0x06006771 RID: 26481 RVA: 0x001E4D18 File Offset: 0x001E2F18
	// (set) Token: 0x06006772 RID: 26482 RVA: 0x001E4D20 File Offset: 0x001E2F20
	public string SessionId { get; private set; }

	// Token: 0x17000BA5 RID: 2981
	// (get) Token: 0x06006773 RID: 26483 RVA: 0x001E4D2C File Offset: 0x001E2F2C
	// (set) Token: 0x06006774 RID: 26484 RVA: 0x001E4D34 File Offset: 0x001E2F34
	public int SessionStartServerTimestamp { get; private set; }

	// Token: 0x17000BA6 RID: 2982
	// (get) Token: 0x06006775 RID: 26485 RVA: 0x001E4D40 File Offset: 0x001E2F40
	// (set) Token: 0x06006776 RID: 26486 RVA: 0x001E4D48 File Offset: 0x001E2F48
	public int SessionStartTimestamp { get; private set; }

	// Token: 0x17000BA7 RID: 2983
	// (get) Token: 0x06006777 RID: 26487 RVA: 0x001E4D54 File Offset: 0x001E2F54
	// (set) Token: 0x06006778 RID: 26488 RVA: 0x001E4D5C File Offset: 0x001E2F5C
	public int SessionLength { get; private set; }

	// Token: 0x17000BA8 RID: 2984
	// (get) Token: 0x06006779 RID: 26489 RVA: 0x001E4D68 File Offset: 0x001E2F68
	// (set) Token: 0x0600677A RID: 26490 RVA: 0x001E4D70 File Offset: 0x001E2F70
	public int LastEventSentTS { get; private set; }

	// Token: 0x17000BA9 RID: 2985
	// (get) Token: 0x0600677B RID: 26491 RVA: 0x001E4D7C File Offset: 0x001E2F7C
	public int DeltaServerTimestamp
	{
		get
		{
			return this.SessionStartServerTimestamp - this.SessionStartTimestamp;
		}
	}

	// Token: 0x17000BAA RID: 2986
	// (get) Token: 0x0600677C RID: 26492 RVA: 0x001E4D8C File Offset: 0x001E2F8C
	public bool IsValidSession
	{
		get
		{
			return !string.IsNullOrEmpty(this.SessionId) && TimeEx.GetTimeStamp() - this.LastEventSentTS < this.SessionLength;
		}
	}

	// Token: 0x0600677D RID: 26493 RVA: 0x001E4DC0 File Offset: 0x001E2FC0
	public void Expire()
	{
		this.SessionStartTimestamp = 0;
		this.Init();
	}

	// Token: 0x0600677E RID: 26494 RVA: 0x001E4DD0 File Offset: 0x001E2FD0
	public int GetCurrentEventNumber()
	{
		return this._currentEventNumber;
	}

	// Token: 0x0600677F RID: 26495 RVA: 0x001E4DD8 File Offset: 0x001E2FD8
	public void IncreaseEventNumber()
	{
		this._currentEventNumber++;
	}

	// Token: 0x06006780 RID: 26496 RVA: 0x001E4DE8 File Offset: 0x001E2FE8
	public void RefreshSessionTS()
	{
		this.LastEventSentTS = TimeEx.GetTimeStamp();
	}

	// Token: 0x06006781 RID: 26497 RVA: 0x001E4DF8 File Offset: 0x001E2FF8
	public void StartSession(string sessionId, int serverTimeStamp, int sessionLength)
	{
		this.SessionId = sessionId;
		this.SessionStartServerTimestamp = serverTimeStamp;
		this.SessionStartTimestamp = TimeEx.GetTimeStamp();
		this.SessionLength = sessionLength;
		this.LastEventSentTS = TimeEx.GetTimeStamp();
		this._currentEventNumber = 1;
	}

	// Token: 0x04005911 RID: 22801
	private int _currentEventNumber = 1;
}
