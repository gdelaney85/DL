using System;
using SocialPoint.Attributes;
using SocialPoint.Base;
using UnityEngine;

// Token: 0x02000D05 RID: 3333
public class PopUpChangeName : ViewController
{
	// Token: 0x140000A5 RID: 165
	// (add) Token: 0x06006296 RID: 25238 RVA: 0x001CCB10 File Offset: 0x001CAD10
	// (remove) Token: 0x06006297 RID: 25239 RVA: 0x001CCB2C File Offset: 0x001CAD2C
	public event PopUpChangeName.ChangeName ChangeNameEvent;

	// Token: 0x06006298 RID: 25240 RVA: 0x001CCB48 File Offset: 0x001CAD48
	public static PopUpChangeName Create()
	{
		GameObject original = Resources.Load("Popups/PopUpChangeName") as GameObject;
		GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(original);
		PopUpChangeName component = gameObject.GetComponent<PopUpChangeName>();
		component.Init();
		return component;
	}

	// Token: 0x06006299 RID: 25241 RVA: 0x001CCB7C File Offset: 0x001CAD7C
	public override void Init()
	{
		base.Init();
		this.spinner.SetActive(false);
		this.SetDefaultName();
	}

	// Token: 0x0600629A RID: 25242 RVA: 0x001CCB98 File Offset: 0x001CAD98
	public void SetDefaultName()
	{
		this.input.defaultText = UserState.Instance.UserName;
		this.input.value = UserState.Instance.UserName;
	}

	// Token: 0x0600629B RID: 25243 RVA: 0x001CCBD0 File Offset: 0x001CADD0
	private void OnSetUserNameResponse(Error err, AttrDic dic)
	{
		if (this == null)
		{
			return;
		}
		dic = dic["response"].AsDic;
		if (dic.ContainsKey("success"))
		{
			bool available = dic["success"].AsValue.ToBool();
			this.HandleResponse(available);
		}
	}

	// Token: 0x0600629C RID: 25244 RVA: 0x001CCC2C File Offset: 0x001CAE2C
	private void HandleResponse(bool available)
	{
		if (available)
		{
			UserState.Instance.UserName = UserState.Instance.temporalUserName;
			if (this.ChangeNameEvent != null)
			{
				this.ChangeNameEvent();
			}
			this.spinner.SetActive(false);
			this.input.defaultText = this.input.value;
			this.input.value = null;
			this.input.RemoveFocus();
			this.OnClose();
		}
	}

	// Token: 0x0600629D RID: 25245 RVA: 0x001CCCA8 File Offset: 0x001CAEA8
	public void OnSubmitName()
	{
		if (this.input.value == string.Empty)
		{
			this.input.value = null;
			this.input.RemoveFocus();
			return;
		}
		UserState.Instance.temporalUserName = this.input.value;
		this.spinner.SetActive(true);
		CommandHelper.SendSetUserNameCommand(UserState.Instance.temporalUserName, new Action<Error, AttrDic>(this.OnSetUserNameResponse), false);
	}

	// Token: 0x0600629E RID: 25246 RVA: 0x001CCD24 File Offset: 0x001CAF24
	public void DoSubmitName(string name)
	{
		this.input.value = name;
		this.OnSubmitName();
	}

	// Token: 0x0400541B RID: 21531
	private const string KeyResponse = "response";

	// Token: 0x0400541C RID: 21532
	private const string KeySuccess = "success";

	// Token: 0x0400541D RID: 21533
	public UISprite back;

	// Token: 0x0400541E RID: 21534
	public UILabel dragonNameLabel;

	// Token: 0x0400541F RID: 21535
	public UIInput input;

	// Token: 0x04005420 RID: 21536
	public UISprite closeButton;

	// Token: 0x04005421 RID: 21537
	public GameObject spinner;

	// Token: 0x02000EA0 RID: 3744
	// (Invoke) Token: 0x0600703E RID: 28734
	public delegate void ChangeName();
}
