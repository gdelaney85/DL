using System;
using System.Collections.Generic;
using System.Linq;
using ProBuilder2.Common;
using ProBuilder2.MeshOperations;
using UnityEngine;

namespace ProBuilder2.Examples
{
	// Token: 0x020003C2 RID: 962
	[RequireComponent(typeof(AudioSource))]
	public class IcoBumpin : MonoBehaviour
	{
		// Token: 0x06001F7A RID: 8058 RVA: 0x00095948 File Offset: 0x00093B48
		private void Start()
		{
			this.audioSource = base.GetComponent<AudioSource>();
			if (this.audioSource.clip == null)
			{
				this.missingClipWarning.SetActive(true);
			}
			this.ico = pb_ShapeGenerator.IcosahedronGenerator(this.icoRadius, this.icoSubdivisions);
			pb_Face[] faces = this.ico.faces;
			foreach (pb_Face pb_Face in faces)
			{
				pb_Face.SetMaterial(this.material);
			}
			pb_Face[] array2;
			this.ico.Extrude(faces, this.startingExtrusion, false, out array2);
			this.ico.ToMesh();
			this.ico.Refresh();
			this.outsides = new IcoBumpin.FaceRef[faces.Length];
			Dictionary<int, int> lookup = this.ico.sharedIndices.ToDictionary();
			for (int j = 0; j < faces.Length; j++)
			{
				this.outsides[j] = new IcoBumpin.FaceRef(faces[j], pb_Math.Normal(this.ico, faces[j]), this.ico.sharedIndices.AllIndicesWithValues(lookup, faces[j].distinctIndices).ToArray<int>());
			}
			this.original_vertices = new Vector3[this.ico.vertices.Length];
			Array.Copy(this.ico.vertices, this.original_vertices, this.ico.vertices.Length);
			this.displaced_vertices = this.ico.vertices;
			this.icoMesh = this.ico.msh;
			this.icoTransform = this.ico.transform;
			this.faces_length = (float)this.outsides.Length;
			this.icoPosition = this.icoTransform.position;
			this.waveform.SetVertexCount(1024);
			if (this.bounceWaveform)
			{
				this.waveform.transform.parent = this.icoTransform;
			}
			this.audioSource.Play();
		}

		// Token: 0x06001F7B RID: 8059 RVA: 0x00095B44 File Offset: 0x00093D44
		private void Update()
		{
			this.audioSource.GetSpectrumData(this.fft, 0, FFTWindow.BlackmanHarris);
			this.audioSource.GetOutputData(this.data, 0);
			this.rms = this.RMS(this.data);
			for (int i = 0; i < this.outsides.Length; i++)
			{
				float num = (float)i / this.faces_length;
				int num2 = (int)(num * (float)this.fftBounds);
				Vector3 b = this.outsides[i].nrm * ((this.fft[num2] + this.fft_history[num2]) * 0.5f * (this.frequencyCurve.Evaluate(num) * 0.5f + 0.5f)) * this.extrusion;
				foreach (int num3 in this.outsides[i].indices)
				{
					this.displaced_vertices[num3] = this.original_vertices[num3] + b;
				}
			}
			Vector3 zero = Vector3.zero;
			for (int k = 0; k < 1024; k++)
			{
				int num4 = (k >= 1023) ? 0 : k;
				zero.x = Mathf.Cos((float)num4 / 1024f * 6.283185f) * (this.waveformRadius + (this.data[num4] + this.data_history[num4]) * 0.5f * this.waveformHeight);
				zero.z = Mathf.Sin((float)num4 / 1024f * 6.283185f) * (this.waveformRadius + (this.data[num4] + this.data_history[num4]) * 0.5f * this.waveformHeight);
				zero.y = 0f;
				this.waveform.SetPosition(k, zero);
			}
			if (this.rotateWaveformRing)
			{
				Vector3 eulerAngles = this.waveform.transform.localRotation.eulerAngles;
				eulerAngles.x = Mathf.PerlinNoise(Time.time * this.waveformSpeed, 0f) * 360f;
				eulerAngles.y = Mathf.PerlinNoise(0f, Time.time * this.waveformSpeed) * 360f;
				this.waveform.transform.localRotation = Quaternion.Euler(eulerAngles);
			}
			this.icoPosition.y = -this.verticalBounce + (this.rms + this.rms_history) * this.verticalBounce;
			this.icoTransform.position = this.icoPosition;
			Array.Copy(this.fft, this.fft_history, 4096);
			Array.Copy(this.data, this.data_history, 1024);
			this.rms_history = this.rms;
			this.icoMesh.vertices = this.displaced_vertices;
		}

		// Token: 0x06001F7C RID: 8060 RVA: 0x00095E44 File Offset: 0x00094044
		private float RMS(float[] arr)
		{
			float num = 0f;
			float num2 = (float)arr.Length;
			int num3 = 0;
			while ((float)num3 < num2)
			{
				num += Mathf.Abs(arr[num3]);
				num3++;
			}
			return Mathf.Sqrt(num / num2);
		}

		// Token: 0x040017F6 RID: 6134
		private const float TWOPI = 6.283185f;

		// Token: 0x040017F7 RID: 6135
		private const int WAVEFORM_SAMPLES = 1024;

		// Token: 0x040017F8 RID: 6136
		private const int FFT_SAMPLES = 4096;

		// Token: 0x040017F9 RID: 6137
		private pb_Object ico;

		// Token: 0x040017FA RID: 6138
		private Mesh icoMesh;

		// Token: 0x040017FB RID: 6139
		private Transform icoTransform;

		// Token: 0x040017FC RID: 6140
		private AudioSource audioSource;

		// Token: 0x040017FD RID: 6141
		private IcoBumpin.FaceRef[] outsides;

		// Token: 0x040017FE RID: 6142
		private Vector3[] original_vertices;

		// Token: 0x040017FF RID: 6143
		private Vector3[] displaced_vertices;

		// Token: 0x04001800 RID: 6144
		[Range(1f, 10f)]
		public float icoRadius = 2f;

		// Token: 0x04001801 RID: 6145
		[Range(0f, 3f)]
		public int icoSubdivisions = 2;

		// Token: 0x04001802 RID: 6146
		[Range(0f, 1f)]
		public float startingExtrusion = 0.1f;

		// Token: 0x04001803 RID: 6147
		public Material material;

		// Token: 0x04001804 RID: 6148
		[Range(1f, 50f)]
		public float extrusion = 30f;

		// Token: 0x04001805 RID: 6149
		[Range(8f, 128f)]
		public int fftBounds = 32;

		// Token: 0x04001806 RID: 6150
		[Range(0f, 10f)]
		public float verticalBounce = 4f;

		// Token: 0x04001807 RID: 6151
		public AnimationCurve frequencyCurve;

		// Token: 0x04001808 RID: 6152
		public LineRenderer waveform;

		// Token: 0x04001809 RID: 6153
		public float waveformHeight = 2f;

		// Token: 0x0400180A RID: 6154
		public float waveformRadius = 20f;

		// Token: 0x0400180B RID: 6155
		public float waveformSpeed = 0.1f;

		// Token: 0x0400180C RID: 6156
		public bool rotateWaveformRing;

		// Token: 0x0400180D RID: 6157
		public bool bounceWaveform;

		// Token: 0x0400180E RID: 6158
		public GameObject missingClipWarning;

		// Token: 0x0400180F RID: 6159
		private Vector3 icoPosition = Vector3.zero;

		// Token: 0x04001810 RID: 6160
		private float faces_length;

		// Token: 0x04001811 RID: 6161
		private float[] fft = new float[4096];

		// Token: 0x04001812 RID: 6162
		private float[] fft_history = new float[4096];

		// Token: 0x04001813 RID: 6163
		private float[] data = new float[1024];

		// Token: 0x04001814 RID: 6164
		private float[] data_history = new float[1024];

		// Token: 0x04001815 RID: 6165
		private float rms;

		// Token: 0x04001816 RID: 6166
		private float rms_history;

		// Token: 0x020003C3 RID: 963
		private struct FaceRef
		{
			// Token: 0x06001F7D RID: 8061 RVA: 0x00095E84 File Offset: 0x00094084
			public FaceRef(pb_Face f, Vector3 n, int[] i)
			{
				this.face = f;
				this.nrm = n;
				this.indices = i;
			}

			// Token: 0x04001817 RID: 6167
			public pb_Face face;

			// Token: 0x04001818 RID: 6168
			public Vector3 nrm;

			// Token: 0x04001819 RID: 6169
			public int[] indices;
		}
	}
}
