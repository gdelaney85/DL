using System;
using System.Collections;
using UnityEngine;

// Token: 0x02000918 RID: 2328
[AddComponentMenu("Utilities/HUDFPS")]
public class HUDFPS : MonoBehaviour
{
	// Token: 0x06004213 RID: 16915 RVA: 0x001207E8 File Offset: 0x0011E9E8
	private void Start()
	{
		IGameController.LevelStartEvent += this.Reset;
		IGameController.LevelEndEvent += this.ComputeFPSStats;
		this.Reset();
		base.StartCoroutine(this.FPS());
	}

	// Token: 0x06004214 RID: 16916 RVA: 0x0012082C File Offset: 0x0011EA2C
	private void Update()
	{
		this.accum += Time.timeScale / Time.deltaTime;
		this.frames++;
	}

	// Token: 0x06004215 RID: 16917 RVA: 0x00120860 File Offset: 0x0011EA60
	private IEnumerator FPS()
	{
		for (;;)
		{
			float fps = this.accum / (float)this.frames;
			if (fps > 0f)
			{
				this.sFPS = fps.ToString("f" + Mathf.Clamp(this.nbDecimal, 0, 10));
				this.UpdateDrawValues(fps, 0U);
				this.min = Mathf.Min(this.min, (int)fps);
				this.max = Mathf.Max(this.max, (int)fps);
				this.total += (int)fps;
				this.count++;
			}
			this.accum = 0f;
			this.frames = 0;
			yield return new WaitForSeconds(this.frequency);
		}
		yield break;
	}

	// Token: 0x06004216 RID: 16918 RVA: 0x0012087C File Offset: 0x0011EA7C
	private void UpdateDrawValues(float fps, uint drawCalls)
	{
		HUDFPS.WarningLevel warningDrawCalls = (drawCalls > 100U) ? ((drawCalls >= 120U) ? HUDFPS.WarningLevel.High : HUDFPS.WarningLevel.Medium) : HUDFPS.WarningLevel.Low;
		HUDFPS.WarningLevel warningFPS = (fps <= 27f) ? ((fps <= 23f) ? HUDFPS.WarningLevel.High : HUDFPS.WarningLevel.Medium) : HUDFPS.WarningLevel.Low;
		HUDFPS.WarningLevel warningResult = HUDFPS.GetWarningResult(warningDrawCalls, warningFPS);
		this.color = HUDFPS.GetWarningColor(warningResult);
		this.currentRect = this.GetWarningRect(warningResult);
	}

	// Token: 0x06004217 RID: 16919 RVA: 0x001208EC File Offset: 0x0011EAEC
	private static HUDFPS.WarningLevel GetWarningResult(HUDFPS.WarningLevel warningDrawCalls, HUDFPS.WarningLevel warningFPS)
	{
		HUDFPS.WarningLevel warningLevel = warningDrawCalls | warningFPS;
		if ((HUDFPS.WarningLevel.High & warningLevel) == HUDFPS.WarningLevel.High)
		{
			return HUDFPS.WarningLevel.High;
		}
		if ((HUDFPS.WarningLevel.Medium & warningLevel) == HUDFPS.WarningLevel.Medium)
		{
			return HUDFPS.WarningLevel.Medium;
		}
		return HUDFPS.WarningLevel.Low;
	}

	// Token: 0x06004218 RID: 16920 RVA: 0x00120914 File Offset: 0x0011EB14
	private static Color GetWarningColor(HUDFPS.WarningLevel warningLevel)
	{
		switch (warningLevel)
		{
		case HUDFPS.WarningLevel.Low:
			return Color.green;
		case HUDFPS.WarningLevel.Medium:
			return Color.yellow;
		case HUDFPS.WarningLevel.High:
			return Color.red;
		}
		return Color.green;
	}

	// Token: 0x06004219 RID: 16921 RVA: 0x00120958 File Offset: 0x0011EB58
	private Rect GetWarningRect(HUDFPS.WarningLevel warningLevel)
	{
		switch (warningLevel)
		{
		case HUDFPS.WarningLevel.Low:
			return this.standardRect;
		case HUDFPS.WarningLevel.Medium:
			return this.warningRect;
		case HUDFPS.WarningLevel.High:
			return this.errorRect;
		}
		return this.standardRect;
	}

	// Token: 0x0600421A RID: 16922 RVA: 0x001209A0 File Offset: 0x0011EBA0
	private void OnGUI()
	{
		if (this.style == null)
		{
			this.style = new GUIStyle(GUI.skin.label);
			this.style.normal.textColor = Color.white;
			this.style.alignment = TextAnchor.MiddleCenter;
		}
		GUI.color = ((!this.updateColor) ? Color.white : this.color);
		GUI.Window(0, this.currentRect, new GUI.WindowFunction(this.DoMyWindow), string.Empty);
	}

	// Token: 0x0600421B RID: 16923 RVA: 0x00120A2C File Offset: 0x0011EC2C
	private void DoMyWindow(int windowID)
	{
		string text = string.Format("FPS:{0} DrawCalls:{1}\nAvg:{2} Min:{3} Max:{4}", new object[]
		{
			this.sFPS,
			this.sDrawCalls,
			this.sFPSAvg,
			this.sFPSMin,
			this.sFPSMax
		});
		GUI.Label(new Rect(0f, 0f, this.currentRect.width, this.currentRect.height), text, this.style);
		if (this.allowDrag)
		{
			GUI.DragWindow(new Rect(0f, 0f, (float)Screen.width, (float)Screen.height));
		}
	}

	// Token: 0x0600421C RID: 16924 RVA: 0x00120AD4 File Offset: 0x0011ECD4
	private void Reset()
	{
		this.avg = 0;
		this.min = 120;
		this.max = 0;
		this.total = 0;
		this.count = 0;
		this.UpdateFPSStats();
	}

	// Token: 0x0600421D RID: 16925 RVA: 0x00120B0C File Offset: 0x0011ED0C
	private void ComputeFPSStats()
	{
		this.avg = ((this.count <= 0 || this.total <= 0) ? 30 : (this.total / this.count));
		this.UpdateFPSStats();
	}

	// Token: 0x0600421E RID: 16926 RVA: 0x00120B54 File Offset: 0x0011ED54
	private void UpdateFPSStats()
	{
		this.sFPSAvg = this.avg.ToString();
		this.sFPSMin = this.min.ToString();
		this.sFPSMax = this.max.ToString();
	}

	// Token: 0x04003473 RID: 13427
	public bool updateColor = true;

	// Token: 0x04003474 RID: 13428
	public bool allowDrag;

	// Token: 0x04003475 RID: 13429
	public float frequency = 1f;

	// Token: 0x04003476 RID: 13430
	public int nbDecimal = 1;

	// Token: 0x04003477 RID: 13431
	private float accum;

	// Token: 0x04003478 RID: 13432
	private int frames;

	// Token: 0x04003479 RID: 13433
	private int avg;

	// Token: 0x0400347A RID: 13434
	private int min;

	// Token: 0x0400347B RID: 13435
	private int max;

	// Token: 0x0400347C RID: 13436
	private int total;

	// Token: 0x0400347D RID: 13437
	private int count;

	// Token: 0x0400347E RID: 13438
	private Color color = Color.white;

	// Token: 0x0400347F RID: 13439
	private string sFPS = string.Empty;

	// Token: 0x04003480 RID: 13440
	private string sFPSAvg = string.Empty;

	// Token: 0x04003481 RID: 13441
	private string sFPSMin = string.Empty;

	// Token: 0x04003482 RID: 13442
	private string sFPSMax = string.Empty;

	// Token: 0x04003483 RID: 13443
	private string sDrawCalls = string.Empty;

	// Token: 0x04003484 RID: 13444
	private GUIStyle style;

	// Token: 0x04003485 RID: 13445
	private Rect currentRect = new Rect(25f, (float)Screen.height * 0.15f, 150f, 100f);

	// Token: 0x04003486 RID: 13446
	private Rect standardRect = new Rect(25f, (float)Screen.height * 0.15f, 150f, 100f);

	// Token: 0x04003487 RID: 13447
	private Rect warningRect = new Rect(25f, (float)Screen.height * 0.15f, 200f, 150f);

	// Token: 0x04003488 RID: 13448
	private Rect errorRect = new Rect(25f, (float)Screen.height * 0.15f, 250f, 250f);

	// Token: 0x02000919 RID: 2329
	[Flags]
	private enum WarningLevel
	{
		// Token: 0x0400348A RID: 13450
		None = 0,
		// Token: 0x0400348B RID: 13451
		Low = 1,
		// Token: 0x0400348C RID: 13452
		Medium = 2,
		// Token: 0x0400348D RID: 13453
		High = 4
	}
}
