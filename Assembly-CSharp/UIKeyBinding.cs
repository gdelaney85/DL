using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020002C3 RID: 707
[AddComponentMenu("NGUI/Interaction/Key Binding")]
public class UIKeyBinding : MonoBehaviour
{
	// Token: 0x0600163F RID: 5695 RVA: 0x00054018 File Offset: 0x00052218
	public static bool IsBound(KeyCode key)
	{
		int i = 0;
		int count = UIKeyBinding.mList.Count;
		while (i < count)
		{
			UIKeyBinding uikeyBinding = UIKeyBinding.mList[i];
			if (uikeyBinding != null && uikeyBinding.keyCode == key)
			{
				return true;
			}
			i++;
		}
		return false;
	}

	// Token: 0x06001640 RID: 5696 RVA: 0x0005406C File Offset: 0x0005226C
	protected virtual void OnEnable()
	{
		UIKeyBinding.mList.Add(this);
	}

	// Token: 0x06001641 RID: 5697 RVA: 0x0005407C File Offset: 0x0005227C
	protected virtual void OnDisable()
	{
		UIKeyBinding.mList.Remove(this);
	}

	// Token: 0x06001642 RID: 5698 RVA: 0x0005408C File Offset: 0x0005228C
	protected virtual void Start()
	{
		UIInput component = base.GetComponent<UIInput>();
		this.mIsInput = (component != null);
		if (component != null)
		{
			EventDelegate.Add(component.onSubmit, new EventDelegate.Callback(this.OnSubmit));
		}
	}

	// Token: 0x06001643 RID: 5699 RVA: 0x000540D4 File Offset: 0x000522D4
	protected virtual void OnSubmit()
	{
		if (UICamera.currentKey == this.keyCode && this.IsModifierActive())
		{
			this.mIgnoreUp = true;
		}
	}

	// Token: 0x06001644 RID: 5700 RVA: 0x00054104 File Offset: 0x00052304
	protected virtual bool IsModifierActive()
	{
		if (this.modifier == UIKeyBinding.Modifier.Any)
		{
			return true;
		}
		if (this.modifier == UIKeyBinding.Modifier.Alt)
		{
			if (UICamera.GetKey(KeyCode.LeftAlt) || UICamera.GetKey(KeyCode.RightAlt))
			{
				return true;
			}
		}
		else if (this.modifier == UIKeyBinding.Modifier.Control)
		{
			if (UICamera.GetKey(KeyCode.LeftControl) || UICamera.GetKey(KeyCode.RightControl))
			{
				return true;
			}
		}
		else if (this.modifier == UIKeyBinding.Modifier.Shift)
		{
			if (UICamera.GetKey(KeyCode.LeftShift) || UICamera.GetKey(KeyCode.RightShift))
			{
				return true;
			}
		}
		else if (this.modifier == UIKeyBinding.Modifier.None)
		{
			return !UICamera.GetKey(KeyCode.LeftAlt) && !UICamera.GetKey(KeyCode.RightAlt) && !UICamera.GetKey(KeyCode.LeftControl) && !UICamera.GetKey(KeyCode.RightControl) && !UICamera.GetKey(KeyCode.LeftShift) && !UICamera.GetKey(KeyCode.RightShift);
		}
		return false;
	}

	// Token: 0x06001645 RID: 5701 RVA: 0x00054258 File Offset: 0x00052458
	protected virtual void Update()
	{
		if (UICamera.inputHasFocus)
		{
			return;
		}
		if (this.keyCode == KeyCode.None || !this.IsModifierActive())
		{
			return;
		}
		bool flag = UICamera.GetKeyDown(this.keyCode);
		bool flag2 = UICamera.GetKeyUp(this.keyCode);
		if (flag)
		{
			this.mPress = true;
		}
		if (this.action == UIKeyBinding.Action.PressAndClick || this.action == UIKeyBinding.Action.All)
		{
			if (flag)
			{
				UICamera.currentKey = this.keyCode;
				this.OnBindingPress(true);
			}
			if (this.mPress && flag2)
			{
				UICamera.currentKey = this.keyCode;
				this.OnBindingPress(false);
				this.OnBindingClick();
			}
		}
		if ((this.action == UIKeyBinding.Action.Select || this.action == UIKeyBinding.Action.All) && flag2)
		{
			if (this.mIsInput)
			{
				if (!this.mIgnoreUp && !UICamera.inputHasFocus && this.mPress)
				{
					UICamera.selectedObject = base.gameObject;
				}
				this.mIgnoreUp = false;
			}
			else if (this.mPress)
			{
				UICamera.hoveredObject = base.gameObject;
			}
		}
		if (flag2)
		{
			this.mPress = false;
		}
	}

	// Token: 0x06001646 RID: 5702 RVA: 0x00054394 File Offset: 0x00052594
	protected virtual void OnBindingPress(bool pressed)
	{
		UICamera.Notify(base.gameObject, "OnPress", pressed);
	}

	// Token: 0x06001647 RID: 5703 RVA: 0x000543AC File Offset: 0x000525AC
	protected virtual void OnBindingClick()
	{
		UICamera.Notify(base.gameObject, "OnClick", null);
	}

	// Token: 0x0400101C RID: 4124
	private static List<UIKeyBinding> mList = new List<UIKeyBinding>();

	// Token: 0x0400101D RID: 4125
	public KeyCode keyCode;

	// Token: 0x0400101E RID: 4126
	public UIKeyBinding.Modifier modifier;

	// Token: 0x0400101F RID: 4127
	public UIKeyBinding.Action action;

	// Token: 0x04001020 RID: 4128
	[NonSerialized]
	private bool mIgnoreUp;

	// Token: 0x04001021 RID: 4129
	[NonSerialized]
	private bool mIsInput;

	// Token: 0x04001022 RID: 4130
	[NonSerialized]
	private bool mPress;

	// Token: 0x020002C4 RID: 708
	public enum Action
	{
		// Token: 0x04001024 RID: 4132
		PressAndClick,
		// Token: 0x04001025 RID: 4133
		Select,
		// Token: 0x04001026 RID: 4134
		All
	}

	// Token: 0x020002C5 RID: 709
	public enum Modifier
	{
		// Token: 0x04001028 RID: 4136
		Any,
		// Token: 0x04001029 RID: 4137
		Shift,
		// Token: 0x0400102A RID: 4138
		Control,
		// Token: 0x0400102B RID: 4139
		Alt,
		// Token: 0x0400102C RID: 4140
		None
	}
}
