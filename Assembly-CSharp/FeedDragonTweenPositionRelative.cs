using System;
using UnityEngine;

// Token: 0x02000A6D RID: 2669
public class FeedDragonTweenPositionRelative : MonoBehaviour
{
	// Token: 0x06004E70 RID: 20080 RVA: 0x001620B8 File Offset: 0x001602B8
	private void Start()
	{
		Vector3 to = base.transform.localPosition + Vector3.up * 50f;
		TweenPosition tweenPosition = base.gameObject.AddComponent<TweenPosition>();
		tweenPosition.from = base.transform.localPosition;
		tweenPosition.to = to;
		tweenPosition.duration = 0.5f;
		tweenPosition.worldSpace = false;
		tweenPosition.PlayForward();
	}
}
