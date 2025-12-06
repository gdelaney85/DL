using System;
using System.Collections;
using SocialPoint.Utils;
using UnityEngine;

// Token: 0x02000D75 RID: 3445
public class TutorialScreenPositionMentor : MonoBehaviour
{
	// Token: 0x060067E5 RID: 26597 RVA: 0x001E73C8 File Offset: 0x001E55C8
	public void ReloadPositions(TutorialStepData step)
	{
		switch (step.TypePositionMentor)
		{
		case TutorialStepData.ETypePositionMentor.RIGHT:
			this.PicoRight.gameObject.SetActive(true);
			this.PicoLeft.gameObject.SetActive(false);
			this.SetPositionContainer(this.positionRightMentor, this.positionTextMentorLeft);
			break;
		case TutorialStepData.ETypePositionMentor.CENTER:
			this.PicoRight.gameObject.SetActive(false);
			this.PicoRight.gameObject.SetActive(true);
			this.SetPositionContainer(this.positionCenterMentor, this.positionTextMentorLeft);
			break;
		case TutorialStepData.ETypePositionMentor.LEFT:
			this.PicoRight.gameObject.SetActive(false);
			this.PicoLeft.gameObject.SetActive(true);
			this.SetPositionContainer(this.positionLeftMentor, this.positionTextMentorRight);
			break;
		}
		UIRoot root = this.GetRoot(base.transform);
		Vector3 b = step.OffsetPositionMentor.x * (float)root.manualWidth * Vector3.right + step.OffsetPositionMentor.y * (float)root.manualHeight * Vector3.up;
		this.containerDragon.transform.localPosition += b;
		iTween.PunchScale(this.containerDragon.gameObject, iTween.Hash(new object[]
		{
			"amount",
			new Vector3(-0.1f, -0.1f, 0f),
			"time",
			1f,
			"ignoretimescale",
			true
		}));
		this.containerTextDragon.gameObject.SetActive(false);
		base.StartCoroutine(this.ScaleText());
	}

	// Token: 0x060067E6 RID: 26598 RVA: 0x001E7594 File Offset: 0x001E5794
	public UIRoot GetRoot(Transform t)
	{
		UIRoot component = t.GetComponent<UIRoot>();
		if (component)
		{
			return component;
		}
		return this.GetRoot(t.parent);
	}

	// Token: 0x060067E7 RID: 26599 RVA: 0x001E75C4 File Offset: 0x001E57C4
	private IEnumerator ScaleText()
	{
		yield return base.StartCoroutine(CoroutineUtils.WaitForRealSeconds(0.2f));
		this.containerTextDragon.gameObject.SetActive(true);
		iTween.PunchScale(this.containerTextDragon.gameObject, iTween.Hash(new object[]
		{
			"amount",
			new Vector3(-0.1f, -0.1f, 0f),
			"time",
			0.8f,
			"ignoretimescale",
			true
		}));
		yield break;
	}

	// Token: 0x060067E8 RID: 26600 RVA: 0x001E75E0 File Offset: 0x001E57E0
	private void SetPositionContainer(UIWidget positionContainerDragon, UIWidget positionContainerTextDragon)
	{
		this.containerDragon.transform.position = positionContainerDragon.transform.position;
		this.containerTextDragon.transform.position = positionContainerTextDragon.transform.position;
	}

	// Token: 0x0400595F RID: 22879
	private const float kPunchScale = -0.1f;

	// Token: 0x04005960 RID: 22880
	public UIWidget positionLeftMentor;

	// Token: 0x04005961 RID: 22881
	public UIWidget positionRightMentor;

	// Token: 0x04005962 RID: 22882
	public UIWidget positionCenterMentor;

	// Token: 0x04005963 RID: 22883
	public UIWidget positionTextMentorLeft;

	// Token: 0x04005964 RID: 22884
	public UIWidget positionTextMentorRight;

	// Token: 0x04005965 RID: 22885
	public UISprite PicoLeft;

	// Token: 0x04005966 RID: 22886
	public UISprite PicoRight;

	// Token: 0x04005967 RID: 22887
	public UIWidget containerDragon;

	// Token: 0x04005968 RID: 22888
	public UIWidget containerTextDragon;
}
