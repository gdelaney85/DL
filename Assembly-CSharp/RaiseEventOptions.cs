using System;
using ExitGames.Client.Photon;

// Token: 0x0200036A RID: 874
public class RaiseEventOptions
{
	// Token: 0x04001632 RID: 5682
	public static readonly RaiseEventOptions Default = new RaiseEventOptions();

	// Token: 0x04001633 RID: 5683
	public EventCaching CachingOption;

	// Token: 0x04001634 RID: 5684
	public byte InterestGroup;

	// Token: 0x04001635 RID: 5685
	public int[] TargetActors;

	// Token: 0x04001636 RID: 5686
	public ReceiverGroup Receivers;

	// Token: 0x04001637 RID: 5687
	public byte SequenceChannel;

	// Token: 0x04001638 RID: 5688
	public bool ForwardToWebhook;

	// Token: 0x04001639 RID: 5689
	public bool Encrypt;
}
