using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200063F RID: 1599
	[ActionCategory(ActionCategory.StateMachine)]
	[Tooltip("Sends an Event to all FSMs in the scene or to all FSMs on a Game Object.\nNOTE: This action won't work on the very first frame of the game...")]
	[Obsolete("This action is obsolete; use Send Event with Event Target instead.")]
	public class BroadcastEvent : FsmStateAction
	{
		// Token: 0x060034B7 RID: 13495 RVA: 0x000E6140 File Offset: 0x000E4340
		public override void Reset()
		{
			this.broadcastEvent = null;
			this.gameObject = null;
			this.sendToChildren = false;
			this.excludeSelf = false;
		}

		// Token: 0x060034B8 RID: 13496 RVA: 0x000E6174 File Offset: 0x000E4374
		public override void OnEnter()
		{
			if (!string.IsNullOrEmpty(this.broadcastEvent.Value))
			{
				if (this.gameObject.Value != null)
				{
					base.Fsm.BroadcastEventToGameObject(this.gameObject.Value, this.broadcastEvent.Value, this.sendToChildren.Value, this.excludeSelf.Value);
				}
				else
				{
					base.Fsm.BroadcastEvent(this.broadcastEvent.Value, this.excludeSelf.Value);
				}
			}
			base.Finish();
		}

		// Token: 0x040025B9 RID: 9657
		[RequiredField]
		public FsmString broadcastEvent;

		// Token: 0x040025BA RID: 9658
		[Tooltip("Optionally specify a game object to broadcast the event to all FSMs on that game object.")]
		public FsmGameObject gameObject;

		// Token: 0x040025BB RID: 9659
		[Tooltip("Broadcast to all FSMs on the game object's children.")]
		public FsmBool sendToChildren;

		// Token: 0x040025BC RID: 9660
		public FsmBool excludeSelf;
	}
}
