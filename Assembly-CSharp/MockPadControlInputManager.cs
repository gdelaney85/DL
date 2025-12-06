using System;

// Token: 0x020004BD RID: 1213
public class MockPadControlInputManager : IPadControlInputManager
{
	// Token: 0x060027CB RID: 10187 RVA: 0x000BC2F4 File Offset: 0x000BA4F4
	private void Awake()
	{
		base.InitDictionaries();
		base.CreateButtonControlInput(IPadControlInputManager.kBackButtonAndroid, "Escape", string.Empty);
	}

	// Token: 0x060027CC RID: 10188 RVA: 0x000BC314 File Offset: 0x000BA514
	private void Update()
	{
		if (this.ButtonJustPressed(IPadControlInputManager.kBackButtonAndroid, false) && this._callbackBackButton != null && !this._lockPressed)
		{
			this._callbackBackButton();
		}
	}

	// Token: 0x060027CD RID: 10189 RVA: 0x000BC354 File Offset: 0x000BA554
	public override void RegisterSpecialEvent(IPadControlInputManager.TypeSpecialEventPad type, Action callback)
	{
		if (type == IPadControlInputManager.TypeSpecialEventPad.BACK)
		{
			this._callbackBackButton = (Action)Delegate.Combine(this._callbackBackButton, callback);
		}
	}

	// Token: 0x060027CE RID: 10190 RVA: 0x000BC38C File Offset: 0x000BA58C
	public override void RegisterEventPadConnected(Action callback)
	{
	}

	// Token: 0x060027CF RID: 10191 RVA: 0x000BC390 File Offset: 0x000BA590
	public override bool ButtonJustPressed(string button, bool checkPad = true)
	{
		ButtonControlInput button2 = base.GetButton(button, checkPad);
		return button2 != null && button2.JustPressed;
	}

	// Token: 0x060027D0 RID: 10192 RVA: 0x000BC3B4 File Offset: 0x000BA5B4
	public override void UnregisterSpecialEvent(IPadControlInputManager.TypeSpecialEventPad type, Action callback = null)
	{
		if (type == IPadControlInputManager.TypeSpecialEventPad.BACK)
		{
			this._callbackBackButton = null;
		}
	}

	// Token: 0x04001C8C RID: 7308
	private Action _callbackBackButton;
}
