using System;
using UnityEngine;

// Token: 0x02000006 RID: 6
[AddComponentMenu("ControlFreak-Demos-CS/DemoMapCS")]
public class DemoMapCS : MonoBehaviour
{
	// Token: 0x0600002F RID: 47 RVA: 0x00003850 File Offset: 0x00001A50
	private void SnapDisplayTransform()
	{
		this.displayOfs = this.mapOfs;
		this.displayAngle = this.mapAngle;
		this.displayScale = this.mapScale;
	}

	// Token: 0x06000030 RID: 48 RVA: 0x00003884 File Offset: 0x00001A84
	private void Start()
	{
		if (this.touchCtrl == null)
		{
			Debug.LogError("Touch Controller not assigned!!");
			return;
		}
		if (this.mapTexture == null)
		{
			Debug.LogError("Map texture not assigned!");
			return;
		}
		this.mapScale = 1f;
		this.mapAngle = 0f;
		this.mapOfs = new Vector2((float)Screen.width / 2f - this.mapWidth / 2f, (float)Screen.height / 2f - this.mapHeight / 2f);
		this.SnapDisplayTransform();
		this.touchCtrl.InitController();
	}

	// Token: 0x06000031 RID: 49 RVA: 0x00003930 File Offset: 0x00001B30
	private void Update()
	{
		if (Input.GetKeyUp(KeyCode.Escape))
		{
			DemoSwipeMenuCS.LoadMenuScene();
			return;
		}
		if (this.popupBox != null)
		{
			if (!this.popupBox.IsVisible())
			{
				if (Input.GetKeyDown(KeyCode.Space))
				{
					this.popupBox.Show("Inctructions", "<color='#FF0000'>* Map Pan.\n</color>Drag to pan the map.\n\n<color='#FF0000'>* Map Zoom.\n</color>Place two fingers on the screen and spread them away to zoom out or pinch to zoom in.\n\n<color='#FF0000'>* Map Rotation.\n</color>Place two fingers on the screen and twist them to rotate the map.\n\n<color='#FF0000'>* Point Zoom-in.\n</color>Double tap with one finger on the map to zoom to that point.\n\n<color='#FF0000'>* Point Zoom-out.\n</color>Double tap with TWO fingers to zoom out.", string.Empty);
				}
			}
			else if (Input.GetKeyDown(KeyCode.Space))
			{
				this.popupBox.Hide();
			}
		}
		TouchZone zone = this.touchCtrl.GetZone(0);
		if (zone.MultiPressed(false, true))
		{
			Vector2 multiPos = zone.GetMultiPos(TouchCoordSys.SCREEN_PX);
			if (zone.Pinched())
			{
				this.ScaleMap(zone.GetPinchRelativeScale(false), multiPos);
			}
			if (zone.Twisted())
			{
				this.RotateMap(zone.GetTwistDelta(false), multiPos);
			}
		}
		else
		{
			if (zone.UniPressed(false, true) && zone.UniDragged())
			{
				Vector2 uniDragDelta = zone.GetUniDragDelta(TouchCoordSys.SCREEN_PX, false);
				this.SetMapOffset(this.mapOfs + uniDragDelta);
			}
			if (zone.JustMultiDoubleTapped())
			{
				this.ScaleMap(0.5f, zone.GetMultiTapPos(TouchCoordSys.SCREEN_PX));
			}
			else if (zone.JustDoubleTapped())
			{
				this.ScaleMap(2f, zone.GetTapPos(TouchCoordSys.SCREEN_PX));
			}
		}
		if (this.keepMapInside)
		{
			this.marginFactor = Mathf.Clamp(this.marginFactor, 0f, 0.5f);
			Rect rect = new Rect((float)Screen.width * this.marginFactor, (float)Screen.height * this.marginFactor, (float)Screen.width * (1f - 2f * this.marginFactor), (float)Screen.height * (1f - 2f * this.marginFactor));
			Rect mapBoundingBox = this.GetMapBoundingBox();
			if (mapBoundingBox.xMax < rect.xMin)
			{
				this.mapOfs.x = this.mapOfs.x - (mapBoundingBox.xMax - rect.xMin);
			}
			else if (mapBoundingBox.xMin > rect.xMax)
			{
				this.mapOfs.x = this.mapOfs.x - (mapBoundingBox.xMin - rect.xMax);
			}
			if (mapBoundingBox.yMax < rect.yMin)
			{
				this.mapOfs.y = this.mapOfs.y - (mapBoundingBox.yMax - rect.yMin);
			}
			else if (mapBoundingBox.yMin > rect.yMax)
			{
				this.mapOfs.y = this.mapOfs.y - (mapBoundingBox.yMin - rect.yMax);
			}
		}
		if (Time.deltaTime >= this.smoothingTime)
		{
			this.SnapDisplayTransform();
		}
		else
		{
			float t = Time.deltaTime / this.smoothingTime;
			this.displayOfs = Vector2.Lerp(this.displayOfs, this.mapOfs, t);
			this.displayScale = Mathf.Lerp(this.displayScale, this.mapScale, t);
			this.displayAngle = Mathf.Lerp(this.displayAngle, this.mapAngle, t);
		}
	}

	// Token: 0x06000032 RID: 50 RVA: 0x00003C4C File Offset: 0x00001E4C
	private void OnGUI()
	{
		GUI.skin = this.guiSkin;
		Matrix4x4 matrix = GUI.matrix;
		GUI.matrix = this.GetMapDisplayMatrix();
		GUI.DrawTexture(new Rect(0f, 0f, this.mapWidth, this.mapHeight), this.mapTexture);
		GUI.matrix = this.GetMarkerMatrix();
		GUI.Button(this.GetMarkerRect(new Vector2(900f, 400f), new Vector2(50f, 50f)), "HEY!!");
		GUI.matrix = matrix;
		if (this.popupBox != null && this.popupBox.IsVisible())
		{
			this.popupBox.DrawGUI();
		}
		else
		{
			GUI.color = Color.white;
			GUI.Label(new Rect(10f, 10f, (float)(Screen.width - 100), 100f), "Map Demo - Press [Space] for help, [Esc] to quit.");
		}
	}

	// Token: 0x06000033 RID: 51 RVA: 0x00003D40 File Offset: 0x00001F40
	private void RotateMap(float angleDelta, Vector2 pivotPos)
	{
		Vector3 vector = Quaternion.Euler(0f, 0f, -angleDelta) * (this.mapOfs - pivotPos);
		this.mapOfs.x = pivotPos.x + vector.x;
		this.mapOfs.y = pivotPos.y + vector.y;
		this.SetMapOffset(this.mapOfs);
		this.mapAngle -= angleDelta;
	}

	// Token: 0x06000034 RID: 52 RVA: 0x00003DC4 File Offset: 0x00001FC4
	private void ScaleMap(float relativeScale, Vector2 pivotPos)
	{
		float num = this.mapScale;
		this.SetScale(this.mapScale * relativeScale);
		this.SetMapOffset(pivotPos + (this.mapOfs - pivotPos) * (this.mapScale / num));
	}

	// Token: 0x06000035 RID: 53 RVA: 0x00003E0C File Offset: 0x0000200C
	private void SetScale(float scale)
	{
		this.mapScale = Mathf.Clamp(scale, this.mapMinScale, this.mapMaxScale);
	}

	// Token: 0x06000036 RID: 54 RVA: 0x00003E28 File Offset: 0x00002028
	private void SetMapOffset(Vector2 ofs)
	{
		this.mapOfs.x = ofs.x;
		this.mapOfs.y = ofs.y;
	}

	// Token: 0x06000037 RID: 55 RVA: 0x00003E5C File Offset: 0x0000205C
	private Matrix4x4 GetMapTargetMatrix()
	{
		return Matrix4x4.TRS(this.mapOfs, Quaternion.Euler(0f, 0f, this.mapAngle), new Vector3(this.mapScale, this.mapScale, this.mapScale));
	}

	// Token: 0x06000038 RID: 56 RVA: 0x00003EA8 File Offset: 0x000020A8
	private Matrix4x4 GetMapDisplayMatrix()
	{
		return Matrix4x4.TRS(this.displayOfs, Quaternion.Euler(0f, 0f, this.displayAngle), new Vector3(this.displayScale, this.displayScale, this.displayScale));
	}

	// Token: 0x06000039 RID: 57 RVA: 0x00003EF4 File Offset: 0x000020F4
	private Matrix4x4 GetMarkerMatrix()
	{
		return Matrix4x4.TRS(this.displayOfs, Quaternion.Euler(0f, 0f, this.displayAngle), Vector3.one);
	}

	// Token: 0x0600003A RID: 58 RVA: 0x00003F2C File Offset: 0x0000212C
	private Rect GetMarkerRect(Vector2 pos, Vector2 size, Vector2 markerRelAnchor)
	{
		return new Rect(pos.x * this.displayScale - size.x * markerRelAnchor.x, pos.y * this.displayScale - size.y * markerRelAnchor.y, size.x, size.y);
	}

	// Token: 0x0600003B RID: 59 RVA: 0x00003F88 File Offset: 0x00002188
	private Rect GetMarkerRect(Vector2 pos, Vector2 size)
	{
		return this.GetMarkerRect(pos, size, new Vector2(0.5f, 0.5f));
	}

	// Token: 0x0600003C RID: 60 RVA: 0x00003FA4 File Offset: 0x000021A4
	private Rect GetMapBoundingBox()
	{
		Matrix4x4 mapTargetMatrix = this.GetMapTargetMatrix();
		Bounds bounds = new Bounds(mapTargetMatrix.MultiplyPoint3x4(new Vector3(0f, 0f, 0f)), Vector3.zero);
		bounds.Encapsulate(mapTargetMatrix.MultiplyPoint3x4(new Vector3(this.mapWidth, 0f, 0f)));
		bounds.Encapsulate(mapTargetMatrix.MultiplyPoint3x4(new Vector3(0f, this.mapHeight, 0f)));
		bounds.Encapsulate(mapTargetMatrix.MultiplyPoint3x4(new Vector3(this.mapWidth, this.mapHeight, 0f)));
		return new Rect(bounds.min.x, bounds.min.y, bounds.size.x, bounds.size.y);
	}

	// Token: 0x0400006C RID: 108
	private const string CAPTION_COLOR_BEGIN = "<color='#FF0000'>";

	// Token: 0x0400006D RID: 109
	private const string CAPTION_COLOR_END = "</color>";

	// Token: 0x0400006E RID: 110
	private const string INSTRUCTIONS_TITLE = "Inctructions";

	// Token: 0x0400006F RID: 111
	private const string INSTRUCTIONS_BUTTON_TEXT = "";

	// Token: 0x04000070 RID: 112
	private const string INSTRUCTIONS_TEXT = "<color='#FF0000'>* Map Pan.\n</color>Drag to pan the map.\n\n<color='#FF0000'>* Map Zoom.\n</color>Place two fingers on the screen and spread them away to zoom out or pinch to zoom in.\n\n<color='#FF0000'>* Map Rotation.\n</color>Place two fingers on the screen and twist them to rotate the map.\n\n<color='#FF0000'>* Point Zoom-in.\n</color>Double tap with one finger on the map to zoom to that point.\n\n<color='#FF0000'>* Point Zoom-out.\n</color>Double tap with TWO fingers to zoom out.";

	// Token: 0x04000071 RID: 113
	public TouchController touchCtrl;

	// Token: 0x04000072 RID: 114
	public Texture2D mapTexture;

	// Token: 0x04000073 RID: 115
	public float mapWidth = 1800f;

	// Token: 0x04000074 RID: 116
	public float mapHeight = 1050f;

	// Token: 0x04000075 RID: 117
	public float mapMinScale = 0.1f;

	// Token: 0x04000076 RID: 118
	public float mapMaxScale = 20f;

	// Token: 0x04000077 RID: 119
	public float smoothingTime = 0.15f;

	// Token: 0x04000078 RID: 120
	public bool keepMapInside = true;

	// Token: 0x04000079 RID: 121
	public float marginFactor = 0.4f;

	// Token: 0x0400007A RID: 122
	public GUISkin guiSkin;

	// Token: 0x0400007B RID: 123
	public PopupBoxCS popupBox;

	// Token: 0x0400007C RID: 124
	private Vector2 mapOfs;

	// Token: 0x0400007D RID: 125
	private float mapScale;

	// Token: 0x0400007E RID: 126
	private float mapAngle;

	// Token: 0x0400007F RID: 127
	private Vector2 displayOfs;

	// Token: 0x04000080 RID: 128
	private float displayScale;

	// Token: 0x04000081 RID: 129
	private float displayAngle;

	// Token: 0x04000082 RID: 130
	private Matrix4x4 guiMatrix;

	// Token: 0x04000083 RID: 131
	public Rect debugBox;

	// Token: 0x04000084 RID: 132
	public Rect debugSafeRect;
}
