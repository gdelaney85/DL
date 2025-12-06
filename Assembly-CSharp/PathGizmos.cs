using System;
using UnityEngine;

// Token: 0x02000BAF RID: 2991
public class PathGizmos : MonoBehaviour
{
	// Token: 0x060059AC RID: 22956 RVA: 0x00197F94 File Offset: 0x00196194
	private void Start()
	{
		this.parent = new GameObject();
		this.parent.name = "Dragon Path";
		this.parent.transform.position = Vector3.zero;
		this.PathColor = new Color(UnityEngine.Random.Range(0f, 1f), UnityEngine.Random.Range(0f, 1f), UnityEngine.Random.Range(0f, 1f));
	}

	// Token: 0x060059AD RID: 22957 RVA: 0x0019800C File Offset: 0x0019620C
	private void FixedUpdate()
	{
		if (Vector3.Distance(this._lastDrawPos, base.transform.position) > 2f)
		{
			GameObject gameObject = new GameObject();
			gameObject.transform.position = base.transform.position + Vector3.up * 1f;
			gameObject.AddComponent<PathGizmoObject>();
			gameObject.transform.parent = this.parent.transform;
			gameObject.name = "PathPoint_" + this._objectCounter;
			gameObject.GetComponent<PathGizmoObject>().PathColor = this.PathColor;
			this._objectCounter++;
			this.counter -= this.TimeToDraw;
			this._lastDrawPos = gameObject.transform.position;
		}
	}

	// Token: 0x04004AFD RID: 19197
	public float TimeToDraw = 0.2f;

	// Token: 0x04004AFE RID: 19198
	private float counter;

	// Token: 0x04004AFF RID: 19199
	private int _objectCounter;

	// Token: 0x04004B00 RID: 19200
	private Vector3 _lastDrawPos = Vector3.zero;

	// Token: 0x04004B01 RID: 19201
	private GameObject parent;

	// Token: 0x04004B02 RID: 19202
	private Color PathColor;
}
