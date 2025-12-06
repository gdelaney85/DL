using System;
using UnityEngine;

// Token: 0x020004B9 RID: 1209
public class IPadNavigationUI : MonoBehaviour
{
	// Token: 0x060027B1 RID: 10161 RVA: 0x000BC0C0 File Offset: 0x000BA2C0
	public virtual void LockPress()
	{
	}

	// Token: 0x060027B2 RID: 10162 RVA: 0x000BC0C4 File Offset: 0x000BA2C4
	public virtual void UnlockPress()
	{
	}

	// Token: 0x060027B3 RID: 10163 RVA: 0x000BC0C8 File Offset: 0x000BA2C8
	public virtual void LockMovement()
	{
	}

	// Token: 0x060027B4 RID: 10164 RVA: 0x000BC0CC File Offset: 0x000BA2CC
	public virtual void UnlockMovement()
	{
	}

	// Token: 0x060027B5 RID: 10165 RVA: 0x000BC0D0 File Offset: 0x000BA2D0
	public virtual void FocusForTutorial(GameObject butGO)
	{
	}

	// Token: 0x060027B6 RID: 10166 RVA: 0x000BC0D4 File Offset: 0x000BA2D4
	public virtual void SetDragonFocus(GameObject focus)
	{
	}

	// Token: 0x060027B7 RID: 10167 RVA: 0x000BC0D8 File Offset: 0x000BA2D8
	public virtual void AddCustomNavigationButton(string nameButton)
	{
	}

	// Token: 0x060027B8 RID: 10168 RVA: 0x000BC0DC File Offset: 0x000BA2DC
	public virtual void LoadDefaultConfig()
	{
	}

	// Token: 0x060027B9 RID: 10169 RVA: 0x000BC0E0 File Offset: 0x000BA2E0
	public virtual void LoadElementInScrollView(UIButton button, string next, string previous, bool isVertical, bool focusable)
	{
	}

	// Token: 0x060027BA RID: 10170 RVA: 0x000BC0E4 File Offset: 0x000BA2E4
	public virtual void ForceFocusButton(string button)
	{
	}

	// Token: 0x060027BB RID: 10171 RVA: 0x000BC0E8 File Offset: 0x000BA2E8
	public virtual void ReloadNavigationScreen(string nameScreen)
	{
	}

	// Token: 0x060027BC RID: 10172 RVA: 0x000BC0EC File Offset: 0x000BA2EC
	public virtual void ReloadFocus()
	{
	}

	// Token: 0x060027BD RID: 10173 RVA: 0x000BC0F0 File Offset: 0x000BA2F0
	public virtual void LoadPopUp(string namePopUp, bool savePreviousState = true)
	{
	}

	// Token: 0x060027BE RID: 10174 RVA: 0x000BC0F4 File Offset: 0x000BA2F4
	public virtual void UnLoadPopUp()
	{
	}

	// Token: 0x060027BF RID: 10175 RVA: 0x000BC0F8 File Offset: 0x000BA2F8
	public virtual void ResetFocus()
	{
	}

	// Token: 0x060027C0 RID: 10176 RVA: 0x000BC0FC File Offset: 0x000BA2FC
	public virtual void DisableFocus()
	{
	}

	// Token: 0x060027C1 RID: 10177 RVA: 0x000BC100 File Offset: 0x000BA300
	public virtual void LooseFocus()
	{
	}

	// Token: 0x060027C2 RID: 10178 RVA: 0x000BC104 File Offset: 0x000BA304
	public virtual void Focus(UIButton button)
	{
	}

	// Token: 0x04001C70 RID: 7280
	public CursorUI cursor;

	// Token: 0x04001C71 RID: 7281
	public HighlightButtonController highlightController;

	// Token: 0x04001C72 RID: 7282
	[HideInInspector]
	public GameObject focusObject;

	// Token: 0x020004BA RID: 1210
	protected enum PressTypeButton
	{
		// Token: 0x04001C74 RID: 7284
		UP,
		// Token: 0x04001C75 RID: 7285
		DOWN,
		// Token: 0x04001C76 RID: 7286
		RIGHT,
		// Token: 0x04001C77 RID: 7287
		LEFT
	}
}
