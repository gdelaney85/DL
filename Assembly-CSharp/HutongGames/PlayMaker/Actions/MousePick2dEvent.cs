using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000782 RID: 1922
	[Tooltip("Sends Events based on mouse interactions with a 2d Game Object: MouseOver, MouseDown, MouseUp, MouseOff.")]
	[ActionCategory(ActionCategory.Input)]
	public class MousePick2dEvent : FsmStateAction
	{
		// Token: 0x060039EE RID: 14830 RVA: 0x000F88E4 File Offset: 0x000F6AE4
		public override void Reset()
		{
			this.GameObject = null;
			this.mouseOver = null;
			this.mouseDown = null;
			this.mouseUp = null;
			this.mouseOff = null;
			this.layerMask = new FsmInt[0];
			this.invertMask = false;
			this.everyFrame = true;
		}

		// Token: 0x060039EF RID: 14831 RVA: 0x000F8934 File Offset: 0x000F6B34
		public override void OnEnter()
		{
			this.DoMousePickEvent();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x060039F0 RID: 14832 RVA: 0x000F8950 File Offset: 0x000F6B50
		public override void OnUpdate()
		{
			this.DoMousePickEvent();
		}

		// Token: 0x060039F1 RID: 14833 RVA: 0x000F8958 File Offset: 0x000F6B58
		private void DoMousePickEvent()
		{
			bool flag = this.DoRaycast();
			if (flag)
			{
				if (this.mouseDown != null && Input.GetMouseButtonDown(0))
				{
					base.Fsm.Event(this.mouseDown);
				}
				if (this.mouseOver != null)
				{
					base.Fsm.Event(this.mouseOver);
				}
				if (this.mouseUp != null && Input.GetMouseButtonUp(0))
				{
					base.Fsm.Event(this.mouseUp);
				}
			}
			else if (this.mouseOff != null)
			{
				base.Fsm.Event(this.mouseOff);
			}
		}

		// Token: 0x060039F2 RID: 14834 RVA: 0x000F8A00 File Offset: 0x000F6C00
		private bool DoRaycast()
		{
			GameObject y = (this.GameObject.OwnerOption != OwnerDefaultOption.UseOwner) ? this.GameObject.GameObject.Value : base.Owner;
			RaycastHit2D rayIntersection = Physics2D.GetRayIntersection(Camera.main.ScreenPointToRay(Input.mousePosition), float.PositiveInfinity, ActionHelpers.LayerArrayToLayerMask(this.layerMask, this.invertMask.Value));
			Fsm.RecordLastRaycastHit2DInfo(base.Fsm, rayIntersection);
			return rayIntersection.transform != null && rayIntersection.transform.gameObject == y;
		}

		// Token: 0x04002B9A RID: 11162
		[Tooltip("The GameObject with a Collider2D attached.")]
		[CheckForComponent(typeof(Collider2D))]
		public FsmOwnerDefault GameObject;

		// Token: 0x04002B9B RID: 11163
		[Tooltip("Event to send when the mouse is over the GameObject.")]
		public FsmEvent mouseOver;

		// Token: 0x04002B9C RID: 11164
		[Tooltip("Event to send when the mouse is pressed while over the GameObject.")]
		public FsmEvent mouseDown;

		// Token: 0x04002B9D RID: 11165
		[Tooltip("Event to send when the mouse is released while over the GameObject.")]
		public FsmEvent mouseUp;

		// Token: 0x04002B9E RID: 11166
		[Tooltip("Event to send when the mouse moves off the GameObject.")]
		public FsmEvent mouseOff;

		// Token: 0x04002B9F RID: 11167
		[UIHint(UIHint.Layer)]
		[Tooltip("Pick only from these layers.")]
		public FsmInt[] layerMask;

		// Token: 0x04002BA0 RID: 11168
		[Tooltip("Invert the mask, so you pick from all layers except those defined above.")]
		public FsmBool invertMask;

		// Token: 0x04002BA1 RID: 11169
		[Tooltip("Repeat every frame.")]
		public bool everyFrame;
	}
}
