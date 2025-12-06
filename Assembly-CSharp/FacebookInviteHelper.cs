using System;
using UnityEngine;

// Token: 0x02000B9E RID: 2974
internal class FacebookInviteHelper
{
	// Token: 0x17000AE4 RID: 2788
	// (get) Token: 0x0600596E RID: 22894 RVA: 0x00196E48 File Offset: 0x00195048
	public static FacebookInviteHelper Instance
	{
		get
		{
			if (FacebookInviteHelper._instance == null)
			{
				FacebookInviteHelper._instance = new FacebookInviteHelper();
			}
			return FacebookInviteHelper._instance;
		}
	}

	// Token: 0x0600596F RID: 22895 RVA: 0x00196E64 File Offset: 0x00195064
	public void Invite(string source, FacebookInviteHelper.ResultDelegate resultDelegate, Vector3 particlePosition)
	{
		this._source = source;
		this._resultDelegate = resultDelegate;
		this._particlePosition = particlePosition;
		bool flag = HttpConnectionManager.Instance.FacebookInvite(new Action(this.OnSuccess), new Action(this.OnFail));
		if (flag)
		{
			UIController.Instance.ShowTopBlockScreen();
		}
		else
		{
			resultDelegate(false, 0);
		}
	}

	// Token: 0x06005970 RID: 22896 RVA: 0x00196EC8 File Offset: 0x001950C8
	private void OnSuccess()
	{
		int amountInvitesDone = GameData.Instance.AmountInvitesDone;
		if (amountInvitesDone > 0)
		{
			EventTrackerHelper.FacebookInvite(amountInvitesDone, this._source);
		}
		UserState instance = UserState.Instance;
		if (instance.ViralGachaAvailableTimeLeft <= 0f)
		{
			int asInt = GameData.Instance.GetViralityGlobalByKey("number_of_friend_to_invite_to_gift", "1").AsInt;
			instance.ViralGachaAvailable = (amountInvitesDone >= asInt);
			instance.SaveState(true);
		}
		this.Dismiss("tid_facebook_popup_send_invitation");
		this._resultDelegate(true, amountInvitesDone);
	}

	// Token: 0x06005971 RID: 22897 RVA: 0x00196F50 File Offset: 0x00195150
	private void OnFail()
	{
		this.Dismiss("tid_facebook_popup_cancel_invitation");
		this._resultDelegate(false, 0);
	}

	// Token: 0x06005972 RID: 22898 RVA: 0x00196F6C File Offset: 0x0019516C
	private void Dismiss(string text)
	{
		GameObject gameObject = (GameObject)UnityEngine.Object.Instantiate(Resources.Load("PanelParticleText"), this._particlePosition, Quaternion.identity);
		gameObject.transform.GetChild(0).GetComponentInChildren<UILabel>().SetKey(text, false);
		UIController.Instance.HideTopBlockScreen();
	}

	// Token: 0x04004ADC RID: 19164
	private static FacebookInviteHelper _instance;

	// Token: 0x04004ADD RID: 19165
	private string _source;

	// Token: 0x04004ADE RID: 19166
	private FacebookInviteHelper.ResultDelegate _resultDelegate;

	// Token: 0x04004ADF RID: 19167
	private Vector3 _particlePosition;

	// Token: 0x02000E95 RID: 3733
	// (Invoke) Token: 0x06007012 RID: 28690
	public delegate void ResultDelegate(bool success, int amount = 0);
}
