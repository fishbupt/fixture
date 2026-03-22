using System;
using System.Runtime.CompilerServices;

namespace AFR
{
	// Token: 0x0200002B RID: 43
	public class UseFixtureNPortsStd
	{
		// Token: 0x060003BD RID: 957 RVA: 0x00002367 File Offset: 0x00000567
		public UseFixtureNPortsStd(AutoFixtureRemoval autoFixtureRemoval_1, FixtureNames fixName)
		{
			this.autoFixtureRemoval_0 = autoFixtureRemoval_1;
			this.fixName = fixName;
		}

		// Token: 0x170000C7 RID: 199
		// (get) Token: 0x060003BE RID: 958 RVA: 0x000472B4 File Offset: 0x000454B4
		public FixtureNames FixtureName
		{
			get
			{
				short num = (short)1763637705;
				short num2 = num;
				num = (short)1255668169;
				switch (num2 == num)
				{
				default:
					num = (short)63307776;
					break;
				case true:
					break;
				}
				num = (short)1057423361;
				if (num == 0)
				{
				}
				num = (short)1613758464;
				if (num == 0)
				{
				}
				return this.fixName;
			}
		}

		// Token: 0x170000C8 RID: 200
		// (get) Token: 0x060003BF RID: 959 RVA: 0x00047324 File Offset: 0x00045524
		public bool Use2xThru
		{
			get
			{
				short num = (short)333301064;
				short num2 = num;
				num = (short)379176264;
				switch (num2 == num)
				{
				default:
					num = (short)668401664;
					break;
				case true:
					break;
				}
				num = (short)505085952;
				if (num == 0)
				{
				}
				num = (short)946339841;
				if (num == 0)
				{
				}
				return this.bool_0;
			}
		}

		// Token: 0x170000C9 RID: 201
		// (get) Token: 0x060003C0 RID: 960 RVA: 0x00047394 File Offset: 0x00045594
		public bool UseSecond2xThru
		{
			get
			{
				short num = (short)1849259240;
				short num2 = num;
				num = (short)1034319080;
				switch (num2 == num)
				{
				default:
					num = (short)608567296;
					break;
				case true:
					break;
				}
				num = (short)1775239169;
				if (num == 0)
				{
				}
				num = (short)419102720;
				if (num == 0)
				{
				}
				return this.autoFixtureRemoval_0.UseStdSecond2XThru;
			}
		}

		// Token: 0x170000CA RID: 202
		// (get) Token: 0x060003C1 RID: 961 RVA: 0x00047408 File Offset: 0x00045608
		public StandardTypes stdType
		{
			get
			{
				short num = (short)374538240;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 1:
						goto IL_7F;
					case 2:
						if (this.fixName.IsOnRightSide())
						{
							num = (short)751108097;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_C3;
					case 3:
						num = (short)1047396354;
						num2 = (int)((IntPtr)num);
						continue;
					}
					if (!this.autoFixtureRemoval_0.UseStdSecond2XThru)
					{
						goto IL_C3;
					}
					num = (short)751566851;
					num2 = (int)((IntPtr)num);
				}
				for (;;)
				{
					IL_7F:
					num = (short)1782220540;
					short num3 = num;
					num = (short)37848828;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_B0;
					}
				}
				IL_B0:
				num = (short)1394671616;
				if (num == 0)
				{
				}
				return StandardTypes.Std2nd2xThru;
				IL_C3:
				num = (short)1054408704;
				num = (short)1012269057;
				if (num == 0)
				{
				}
				return StandardTypes.Std2xThru;
			}
		}

		// Token: 0x170000CB RID: 203
		// (get) Token: 0x060003C2 RID: 962 RVA: 0x000474F4 File Offset: 0x000456F4
		// (set) Token: 0x060003C3 RID: 963 RVA: 0x00047564 File Offset: 0x00045764
		public string FilePath
		{
			[CompilerGenerated]
			get
			{
				short num = (short)1308440836;
				short num2 = num;
				num = (short)2008234244;
				switch (num2 == num)
				{
				default:
					num = (short)797442048;
					break;
				case true:
					break;
				}
				num = (short)994770944;
				if (num == 0)
				{
				}
				num = (short)1288110081;
				if (num == 0)
				{
				}
				return this.string_0;
			}
			[CompilerGenerated]
			set
			{
				short num = (short)339568654;
				short num2 = num;
				num = (short)169437198;
				switch (num2 == num)
				{
				default:
					num = (short)948568064;
					break;
				case true:
					break;
				}
				num = (short)205717505;
				if (num == 0)
				{
				}
				num = (short)1315241984;
				if (num == 0)
				{
				}
				this.string_0 = value;
			}
		}

		// Token: 0x040000EC RID: 236
		private readonly AutoFixtureRemoval autoFixtureRemoval_0;

		// Token: 0x040000ED RID: 237
		private readonly FixtureNames fixName;

		// Token: 0x040000EE RID: 238
		private bool bool_0 = true;

		// Token: 0x040000EF RID: 239
		[CompilerGenerated]
		private string string_0;
	}
}
