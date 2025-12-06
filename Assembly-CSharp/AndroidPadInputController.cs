using System;

// Token: 0x020004AD RID: 1197
public class AndroidPadInputController : IPadControlInputManager
{
	// Token: 0x0600272C RID: 10028 RVA: 0x000B9E28 File Offset: 0x000B8028
	private void Awake()
	{
		base.InitDictionaries();
		base.CreateButtonControlInput(IPadControlInputManager.kBackButtonAndroid, "Escape", string.Empty);
	}

	// Token: 0x0600272D RID: 10029 RVA: 0x000B9E48 File Offset: 0x000B8048
	private void Update()
	{
		if (this.ButtonJustPressed(IPadControlInputManager.kBackButtonAndroid, false) && this._callbackBackButton != null && !this._lockPressed)
		{
			this._callbackBackButton();
		}
	}

	// Token: 0x0600272E RID: 10030 RVA: 0x000B9E88 File Offset: 0x000B8088
	public override void RegisterSpecialEvent(IPadControlInputManager.TypeSpecialEventPad type, Action callback)
	{
		if (type == IPadControlInputManager.TypeSpecialEventPad.BACK)
		{
			this._callbackBackButton = (Action)Delegate.Combine(this._callbackBackButton, callback);
		}
	}

	// Token: 0x0600272F RID: 10031 RVA: 0x000B9EC0 File Offset: 0x000B80C0
	public override void RegisterEventPadConnected(Action callback)
	{
	}

	// Token: 0x06002730 RID: 10032 RVA: 0x000B9EC4 File Offset: 0x000B80C4
	public override bool ButtonJustPressed(string button, bool checkPad = true)
	{
		ButtonControlInput button2 = base.GetButton(button, checkPad);
		return button2 != null && button2.JustPressed;
	}

	// Token: 0x06002731 RID: 10033 RVA: 0x000B9EE8 File Offset: 0x000B80E8
	public override void UnregisterSpecialEvent(IPadControlInputManager.TypeSpecialEventPad type, Action callback = null)
	{
		if (type == IPadControlInputManager.TypeSpecialEventPad.BACK)
		{
			this._callbackBackButton = null;
		}
	}

	// Token: 0x04001C2D RID: 7213
	private Action _callbackBackButton;
}
