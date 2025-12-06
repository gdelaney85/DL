using System;
using UnityEngine;

// Token: 0x020003D1 RID: 977
public class RotateSample : MonoBehaviour
{
	// Token: 0x06001FC0 RID: 8128 RVA: 0x00097520 File Offset: 0x00095720
	private void Start()
	{
		iTween.RotateBy(base.gameObject, iTween.Hash(new object[]
		{
			"x",
			0.25,
			"easeType",
			"easeInOutBack",
			"loopType",
			"pingPong",
			"delay",
			0.4
		}));
	}
}
