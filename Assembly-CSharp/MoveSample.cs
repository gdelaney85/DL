using System;
using UnityEngine;

// Token: 0x020003D0 RID: 976
public class MoveSample : MonoBehaviour
{
	// Token: 0x06001FBE RID: 8126 RVA: 0x000974A8 File Offset: 0x000956A8
	private void Start()
	{
		iTween.MoveBy(base.gameObject, iTween.Hash(new object[]
		{
			"x",
			2,
			"easeType",
			"easeInOutExpo",
			"loopType",
			"pingPong",
			"delay",
			0.1
		}));
	}
}
