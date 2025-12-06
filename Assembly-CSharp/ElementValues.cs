using System;
using UnityEngine;

// Token: 0x020009A5 RID: 2469
[Serializable]
public class ElementValues
{
	// Token: 0x06004841 RID: 18497 RVA: 0x0013E634 File Offset: 0x0013C834
	public ElementValues()
	{
		this._element = null;
		this._gameObject = null;
		this._position = null;
	}

	// Token: 0x06004842 RID: 18498 RVA: 0x0013E654 File Offset: 0x0013C854
	public ElementValues(IElementPosition element, GameObject gameObject, VirtualPosition position)
	{
		this._element = element;
		this._gameObject = gameObject;
		this._position = position;
	}

	// Token: 0x04003863 RID: 14435
	[SerializeField]
	public IElementPosition _element;

	// Token: 0x04003864 RID: 14436
	[SerializeField]
	public GameObject _gameObject;

	// Token: 0x04003865 RID: 14437
	[SerializeField]
	public VirtualPosition _position;
}
