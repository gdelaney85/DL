using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000B77 RID: 2935
public class BreakableWall : MonoBehaviour
{
	// Token: 0x060058AD RID: 22701 RVA: 0x00192918 File Offset: 0x00190B18
	private void Start()
	{
		this._blocks = new List<BreakableBlock>();
		for (int i = 0; i < base.transform.childCount; i++)
		{
			BreakableBlock component = base.transform.GetChild(i).GetComponent<BreakableBlock>();
			if (component != null)
			{
				this._blocks.Add(component);
			}
		}
	}

	// Token: 0x060058AE RID: 22702 RVA: 0x00192978 File Offset: 0x00190B78
	public void BlockBreaks(BreakableBlock bb)
	{
		if (this._blocks.Contains(bb))
		{
			for (int i = 0; i < this._blocks.Count; i++)
			{
				if (this._blocks[i] != null)
				{
					this._blocks[i].Break();
				}
			}
		}
	}

	// Token: 0x040049ED RID: 18925
	private List<BreakableBlock> _blocks;
}
