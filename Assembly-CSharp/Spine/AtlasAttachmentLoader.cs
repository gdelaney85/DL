using System;

namespace Spine
{
	// Token: 0x020003EB RID: 1003
	public class AtlasAttachmentLoader : AttachmentLoader
	{
		// Token: 0x0600206D RID: 8301 RVA: 0x00099CB4 File Offset: 0x00097EB4
		public AtlasAttachmentLoader(params Atlas[] atlasArray)
		{
			if (atlasArray == null)
			{
				throw new ArgumentNullException("atlas array cannot be null.");
			}
			this.atlasArray = atlasArray;
		}

		// Token: 0x0600206E RID: 8302 RVA: 0x00099CD4 File Offset: 0x00097ED4
		public RegionAttachment NewRegionAttachment(Skin skin, string name, string path)
		{
			AtlasRegion atlasRegion = this.FindRegion(path);
			if (atlasRegion == null)
			{
				throw new Exception(string.Concat(new string[]
				{
					"Region not found in atlas: ",
					path,
					" (region attachment: ",
					name,
					")"
				}));
			}
			RegionAttachment regionAttachment = new RegionAttachment(name);
			regionAttachment.RendererObject = atlasRegion;
			regionAttachment.SetUVs(atlasRegion.u, atlasRegion.v, atlasRegion.u2, atlasRegion.v2, atlasRegion.rotate);
			regionAttachment.regionOffsetX = atlasRegion.offsetX;
			regionAttachment.regionOffsetY = atlasRegion.offsetY;
			regionAttachment.regionWidth = (float)atlasRegion.width;
			regionAttachment.regionHeight = (float)atlasRegion.height;
			regionAttachment.regionOriginalWidth = (float)atlasRegion.originalWidth;
			regionAttachment.regionOriginalHeight = (float)atlasRegion.originalHeight;
			return regionAttachment;
		}

		// Token: 0x0600206F RID: 8303 RVA: 0x00099DA0 File Offset: 0x00097FA0
		public MeshAttachment NewMeshAttachment(Skin skin, string name, string path)
		{
			AtlasRegion atlasRegion = this.FindRegion(path);
			if (atlasRegion == null)
			{
				throw new Exception(string.Concat(new string[]
				{
					"Region not found in atlas: ",
					path,
					" (mesh attachment: ",
					name,
					")"
				}));
			}
			return new MeshAttachment(name)
			{
				RendererObject = atlasRegion,
				RegionU = atlasRegion.u,
				RegionV = atlasRegion.v,
				RegionU2 = atlasRegion.u2,
				RegionV2 = atlasRegion.v2,
				RegionRotate = atlasRegion.rotate,
				regionOffsetX = atlasRegion.offsetX,
				regionOffsetY = atlasRegion.offsetY,
				regionWidth = (float)atlasRegion.width,
				regionHeight = (float)atlasRegion.height,
				regionOriginalWidth = (float)atlasRegion.originalWidth,
				regionOriginalHeight = (float)atlasRegion.originalHeight
			};
		}

		// Token: 0x06002070 RID: 8304 RVA: 0x00099E84 File Offset: 0x00098084
		public SkinnedMeshAttachment NewSkinnedMeshAttachment(Skin skin, string name, string path)
		{
			AtlasRegion atlasRegion = this.FindRegion(path);
			if (atlasRegion == null)
			{
				throw new Exception(string.Concat(new string[]
				{
					"Region not found in atlas: ",
					path,
					" (skinned mesh attachment: ",
					name,
					")"
				}));
			}
			return new SkinnedMeshAttachment(name)
			{
				RendererObject = atlasRegion,
				RegionU = atlasRegion.u,
				RegionV = atlasRegion.v,
				RegionU2 = atlasRegion.u2,
				RegionV2 = atlasRegion.v2,
				RegionRotate = atlasRegion.rotate,
				regionOffsetX = atlasRegion.offsetX,
				regionOffsetY = atlasRegion.offsetY,
				regionWidth = (float)atlasRegion.width,
				regionHeight = (float)atlasRegion.height,
				regionOriginalWidth = (float)atlasRegion.originalWidth,
				regionOriginalHeight = (float)atlasRegion.originalHeight
			};
		}

		// Token: 0x06002071 RID: 8305 RVA: 0x00099F68 File Offset: 0x00098168
		public BoundingBoxAttachment NewBoundingBoxAttachment(Skin skin, string name)
		{
			return new BoundingBoxAttachment(name);
		}

		// Token: 0x06002072 RID: 8306 RVA: 0x00099F70 File Offset: 0x00098170
		public AtlasRegion FindRegion(string name)
		{
			for (int i = 0; i < this.atlasArray.Length; i++)
			{
				AtlasRegion atlasRegion = this.atlasArray[i].FindRegion(name);
				if (atlasRegion != null)
				{
					return atlasRegion;
				}
			}
			return null;
		}

		// Token: 0x040018CD RID: 6349
		private Atlas[] atlasArray;
	}
}
