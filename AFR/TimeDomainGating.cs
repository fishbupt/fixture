using System;
using System.Linq;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace AFR
{
	// Token: 0x020000AF RID: 175
	[ComVisible(false)]
	public class TimeDomainGating
	{
		// Token: 0x170003BC RID: 956
		// (get) Token: 0x06000C2B RID: 3115 RVA: 0x000C4F80 File Offset: 0x000C3180
		// (set) Token: 0x06000C2C RID: 3116 RVA: 0x000C4FF0 File Offset: 0x000C31F0
		public GateTransformModeOption TransformMode
		{
			[CompilerGenerated]
			get
			{
				short num = (short)277104443;
				short num2 = num;
				num = (short)1223837499;
				switch (num2 == num)
				{
				default:
					num = (short)1698693120;
					break;
				case true:
					break;
				}
				num = (short)441909249;
				if (num == 0)
				{
				}
				num = (short)2009268224;
				if (num == 0)
				{
				}
				return this.gateTransformModeOption_0;
			}
			[CompilerGenerated]
			set
			{
				short num = (short)1472785193;
				short num2 = num;
				num = (short)628615977;
				switch (num2 == num)
				{
				default:
					num = (short)2058485760;
					break;
				case true:
					break;
				}
				num = (short)497352705;
				if (num == 0)
				{
				}
				num = (short)1222115328;
				if (num == 0)
				{
				}
				this.gateTransformModeOption_0 = value;
			}
		}

		// Token: 0x170003BD RID: 957
		// (get) Token: 0x06000C2D RID: 3117 RVA: 0x000C5060 File Offset: 0x000C3260
		// (set) Token: 0x06000C2E RID: 3118 RVA: 0x000C50D0 File Offset: 0x000C32D0
		public DCExtrapolateMethod DCValueMethod
		{
			[CompilerGenerated]
			get
			{
				short num = (short)722068967;
				short num2 = num;
				num = (short)625141223;
				switch (num2 == num)
				{
				default:
					num = (short)1922629632;
					break;
				case true:
					break;
				}
				num = (short)115212289;
				if (num == 0)
				{
				}
				num = (short)1550254080;
				if (num == 0)
				{
				}
				return this.dcextrapolateMethod_0;
			}
			[CompilerGenerated]
			set
			{
				short num = (short)1516312858;
				short num2 = num;
				num = (short)1411914010;
				switch (num2 == num)
				{
				default:
					num = (short)286916608;
					break;
				case true:
					break;
				}
				num = (short)1850736641;
				if (num == 0)
				{
				}
				num = (short)1904476160;
				if (num == 0)
				{
				}
				this.dcextrapolateMethod_0 = value;
			}
		}

		// Token: 0x170003BE RID: 958
		// (get) Token: 0x06000C2F RID: 3119 RVA: 0x000C5140 File Offset: 0x000C3340
		// (set) Token: 0x06000C30 RID: 3120 RVA: 0x000C51B0 File Offset: 0x000C33B0
		public double TimeStart
		{
			[CompilerGenerated]
			get
			{
				short num = (short)971968685;
				short num2 = num;
				num = (short)1944326317;
				switch (num2 == num)
				{
				default:
					num = (short)1720516608;
					break;
				case true:
					break;
				}
				num = (short)1218052096;
				if (num == 0)
				{
				}
				num = (short)216727553;
				if (num == 0)
				{
				}
				return this.double_0;
			}
			[CompilerGenerated]
			set
			{
				short num = (short)466861367;
				short num2 = num;
				num = (short)1891089719;
				switch (num2 == num)
				{
				default:
					num = (short)1545666560;
					break;
				case true:
					break;
				}
				num = (short)749338625;
				if (num == 0)
				{
				}
				num = (short)184811520;
				if (num == 0)
				{
				}
				this.double_0 = value;
			}
		}

		// Token: 0x170003BF RID: 959
		// (get) Token: 0x06000C31 RID: 3121 RVA: 0x000C5220 File Offset: 0x000C3420
		// (set) Token: 0x06000C32 RID: 3122 RVA: 0x000C5290 File Offset: 0x000C3490
		public double TimeStop
		{
			[CompilerGenerated]
			get
			{
				short num = (short)1818289319;
				short num2 = num;
				num = (short)583328935;
				switch (num2 == num)
				{
				default:
					num = (short)389873664;
					break;
				case true:
					break;
				}
				num = (short)307691521;
				if (num == 0)
				{
				}
				num = (short)690683904;
				if (num == 0)
				{
				}
				return this.double_1;
			}
			[CompilerGenerated]
			set
			{
				short num = (short)750714881;
				if (num == 0)
				{
				}
				num = (short)33488896;
				num = (short)274173087;
				short num2 = num;
				num = (short)1740737695;
				switch (num2 == num)
				{
				default:
					num = (short)1683685376;
					if (num == 0)
					{
					}
					this.double_1 = value;
					return;
				}
			}
		}

		// Token: 0x06000C33 RID: 3123 RVA: 0x000C5300 File Offset: 0x000C3500
		public void AutoSetupTimeSpanUsingThru(double[] freqsMHz, Complex[] thruResponse)
		{
			TimeDomain timeDomain;
			short num;
			for (;;)
			{
				timeDomain = new TimeDomain();
				num = (short)681705472;
				num = (short)1280835584;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (this.TransformMode == GateTransformModeOption.Lowpass)
						{
							num = (short)950140929;
							num2 = (int)((IntPtr)num);
							continue;
						}
						timeDomain.TransformMode = TimeDomainTransformMode.BandPass;
						num = (short)145883138;
						num2 = (int)((IntPtr)num);
						continue;
					case 1:
						timeDomain.TransformMode = TimeDomainTransformMode.LowPass_Impulse;
						num = (short)880934915;
						num2 = (int)((IntPtr)num);
						continue;
					case 2:
						goto IL_DB;
					case 3:
						goto IL_88;
					}
					break;
				}
			}
			IL_88:
			num = (short)1391462780;
			short num3 = num;
			num = (short)1104218492;
			switch ((num3 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				num = (short)768802816;
				if (num == 0)
				{
				}
				num = (short)1395064833;
				if (num == 0)
				{
				}
				break;
			}
			IL_DB:
			timeDomain.SetFrequencies(freqsMHz[0], freqsMHz[freqsMHz.Length - 1], freqsMHz.Length);
			timeDomain.ExtrapolateDC(this.DCValueMethod, true, freqsMHz, thruResponse);
			timeDomain.AutoSetupTimeSpanUsingThru(freqsMHz, thruResponse, 5, 4);
			this.TimeStart = timeDomain.StartTime;
			this.TimeStop = timeDomain.StopTime;
		}

		// Token: 0x06000C34 RID: 3124 RVA: 0x000C542C File Offset: 0x000C362C
		public void AutoSetupTimeSpanUsingOpenOrShort(double[] freqsMHz, Complex[] OpenOrShortResponse)
		{
			TimeDomain timeDomain;
			short num;
			for (;;)
			{
				timeDomain = new TimeDomain();
				num = (short)926351360;
				num = (short)1981153280;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (this.TransformMode == GateTransformModeOption.Lowpass)
						{
							num = (short)936837121;
							num2 = (int)((IntPtr)num);
							continue;
						}
						timeDomain.TransformMode = TimeDomainTransformMode.BandPass;
						num = (short)2065891330;
						num2 = (int)((IntPtr)num);
						continue;
					case 1:
						timeDomain.TransformMode = TimeDomainTransformMode.LowPass_Impulse;
						num = (short)746258435;
						num2 = (int)((IntPtr)num);
						continue;
					case 2:
						goto IL_DB;
					case 3:
						goto IL_88;
					}
					break;
				}
			}
			IL_88:
			num = (short)1030278225;
			short num3 = num;
			num = (short)784059473;
			switch ((num3 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				num = (short)893517824;
				if (num == 0)
				{
				}
				num = (short)901906433;
				if (num == 0)
				{
				}
				break;
			}
			IL_DB:
			timeDomain.SetFrequencies(freqsMHz[0], freqsMHz[freqsMHz.Length - 1], freqsMHz.Length);
			timeDomain.ExtrapolateDC(this.DCValueMethod, true, freqsMHz, OpenOrShortResponse);
			timeDomain.AutoSetupTimeSpanUsingOpenOrShort(freqsMHz, OpenOrShortResponse, 5, 4);
			this.TimeStart = timeDomain.StartTime;
			this.TimeStop = timeDomain.StopTime;
		}

		// Token: 0x170003C0 RID: 960
		// (get) Token: 0x06000C35 RID: 3125 RVA: 0x000C5558 File Offset: 0x000C3758
		// (set) Token: 0x06000C36 RID: 3126 RVA: 0x000C55C8 File Offset: 0x000C37C8
		public double GateStart
		{
			[CompilerGenerated]
			get
			{
				short num = (short)985464833;
				if (num == 0)
				{
				}
				num = (short)1515913216;
				num = (short)1783176307;
				short num2 = num;
				num = (short)987634803;
				switch (num2 == num)
				{
				default:
					num = (short)223608832;
					if (num == 0)
					{
					}
					return this.double_2;
				}
			}
			[CompilerGenerated]
			set
			{
				short num = (short)2046570083;
				short num2 = num;
				num = (short)1076702819;
				switch (num2 == num)
				{
				default:
					num = (short)1224015872;
					break;
				case true:
					break;
				}
				num = (short)621150208;
				if (num == 0)
				{
				}
				num = (short)1280114689;
				if (num == 0)
				{
				}
				this.double_2 = value;
			}
		}

		// Token: 0x170003C1 RID: 961
		// (get) Token: 0x06000C37 RID: 3127 RVA: 0x000C5638 File Offset: 0x000C3838
		// (set) Token: 0x06000C38 RID: 3128 RVA: 0x000C56A8 File Offset: 0x000C38A8
		public double GateStop
		{
			[CompilerGenerated]
			get
			{
				short num = (short)507510785;
				if (num == 0)
				{
				}
				num = (short)68354048;
				num = (short)1301439154;
				short num2 = num;
				num = (short)1279746738;
				switch (num2 == num)
				{
				default:
					num = (short)1042022400;
					if (num == 0)
					{
					}
					return this.double_3;
				}
			}
			[CompilerGenerated]
			set
			{
				short num = (short)1303975009;
				short num2 = num;
				num = (short)776016993;
				switch (num2 == num)
				{
				default:
					num = (short)1350893568;
					break;
				case true:
					break;
				}
				num = (short)948109312;
				if (num == 0)
				{
				}
				num = (short)1195048961;
				if (num == 0)
				{
				}
				this.double_3 = value;
			}
		}

		// Token: 0x170003C2 RID: 962
		// (get) Token: 0x06000C39 RID: 3129 RVA: 0x000C5718 File Offset: 0x000C3918
		// (set) Token: 0x06000C3A RID: 3130 RVA: 0x000C5788 File Offset: 0x000C3988
		public GateTypeOption GateType
		{
			[CompilerGenerated]
			get
			{
				short num = (short)1810832590;
				short num2 = num;
				num = (short)83107022;
				switch (num2 == num)
				{
				default:
					num = (short)69664768;
					break;
				case true:
					break;
				}
				num = (short)1637744641;
				if (num == 0)
				{
				}
				num = (short)1020657664;
				if (num == 0)
				{
				}
				return this.gateTypeOption_0;
			}
			[CompilerGenerated]
			set
			{
				short num = (short)449546872;
				short num2 = num;
				num = (short)371231352;
				switch (num2 == num)
				{
				default:
					num = (short)1188102144;
					break;
				case true:
					break;
				}
				num = (short)1446248448;
				if (num == 0)
				{
				}
				num = (short)2073952257;
				if (num == 0)
				{
				}
				this.gateTypeOption_0 = value;
			}
		}

		// Token: 0x06000C3B RID: 3131 RVA: 0x000C57F8 File Offset: 0x000C39F8
		public Complex[] Gate(double[] freqsMHz, Complex[] sparsData)
		{
			short num = (short)1684799488;
			switch (num)
			{
			}
			TimeDomain timeDomain;
			double[] time;
			double[] array;
			for (;;)
			{
				timeDomain = new TimeDomain();
				num = (short)1269039125;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					int num4;
					int num8;
					switch (num2)
					{
					case 0:
					case 13:
						num = (short)353173514;
						num2 = (int)((IntPtr)num);
						continue;
					case 1:
						if (this.GateType == GateTypeOption.Notch)
						{
							num = (short)60686358;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)149946377;
						num2 = (int)((IntPtr)num);
						continue;
					case 2:
					case 16:
						num = (short)1674706964;
						num2 = (int)((IntPtr)num);
						continue;
					case 3:
						goto IL_E0;
					case 4:
					{
						Tuple<double, double>[] source = timeDomain.FD2TD(freqsMHz, sparsData, TimeDomainWindowType.Exponential);
						time = source.Select(new Func<Tuple<double, double>, double>(TimeDomainGating.<>c.<>9.method_0)).ToArray<double>();
						array = source.Select(new Func<Tuple<double, double>, double>(TimeDomainGating.<>c.<>9.method_1)).ToArray<double>();
						double num3 = (this.GateStart - this.TimeStart) / (this.TimeStop - this.TimeStart);
						num4 = freqsMHz.Length;
						int num5 = (int)(num3 * (double)(num4 - 1) + 0.5);
						num = (short)1712521231;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 5:
					case 8:
						goto IL_538;
					case 6:
					case 27:
						goto IL_7C;
					case 7:
						timeDomain.TransformMode = TimeDomainTransformMode.LowPass_Impulse;
						num = (short)182386707;
						num2 = (int)((IntPtr)num);
						continue;
					case 9:
						num = (short)836960256;
						if (this.GateType == GateTypeOption.Bandpass)
						{
							num = (short)961413132;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_538;
					case 10:
					{
						int num5;
						int num6;
						if (num6 > num5)
						{
							num = (short)91619345;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1637069543;
						short num7 = num;
						num = (short)1087484647;
						switch ((num7 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_7C;
						default:
							num = (short)1051197440;
							if (num == 0)
							{
							}
							array[num6] = 0.0;
							num6++;
							num = (short)2011561984;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 11:
						goto IL_2B0;
					case 12:
					{
						int num6 = 0;
						num = (short)1338638349;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 14:
						if (num8 >= num4)
						{
							num = (short)2088108035;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_2B0;
					case 15:
					{
						int num5;
						if (num5 < 0)
						{
							num = (short)1779302425;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_21;
					}
					case 17:
					{
						num = (short)1711210497;
						if (num == 0)
						{
						}
						int num9 = num8;
						num = (short)1416626182;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 18:
					case 19:
						timeDomain.SetFrequencies(freqsMHz[0], freqsMHz[freqsMHz.Length - 1], freqsMHz.Length);
						timeDomain.ExtrapolateDC(this.DCValueMethod, true, freqsMHz, sparsData);
						timeDomain.StartTime = this.TimeStart;
						timeDomain.StopTime = this.TimeStop;
						num = (short)1538457604;
						num2 = (int)((IntPtr)num);
						continue;
					case 20:
					{
						int num10;
						if (num10 > num8)
						{
							num = (short)1292828698;
							num2 = (int)((IntPtr)num);
							continue;
						}
						array[num10] = 0.0;
						num10++;
						num = (short)486670352;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 21:
						if (this.TransformMode == GateTransformModeOption.Lowpass)
						{
							num = (short)1098186759;
							num2 = (int)((IntPtr)num);
							continue;
						}
						timeDomain.TransformMode = TimeDomainTransformMode.BandPass;
						num = (short)73662482;
						num2 = (int)((IntPtr)num);
						continue;
					case 22:
					{
						int num5;
						int num10 = num5;
						num = (short)386203650;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 23:
					{
						int num9;
						if (num9 >= num4)
						{
							num = (short)440467464;
							num2 = (int)((IntPtr)num);
							continue;
						}
						array[num9] = 0.0;
						num9++;
						num = (short)1341784091;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 24:
						if (num8 > 0)
						{
							num = (short)239140892;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_E0;
					case 25:
					{
						int num5 = 0;
						num = (short)492961821;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 26:
						num = (short)1270218757;
						num2 = (int)((IntPtr)num);
						continue;
					case 28:
						num = (short)722468878;
						num2 = (int)((IntPtr)num);
						continue;
					case 29:
						goto IL_21;
					}
					break;
					IL_21:
					num8 = (int)((this.GateStop - this.TimeStart) / (this.TimeStop - this.TimeStart) * (double)(num4 - 1) + 0.5);
					num = (short)2137325592;
					num2 = (int)((IntPtr)num);
					continue;
					IL_7C:
					num = (short)1806958615;
					num2 = (int)((IntPtr)num);
					continue;
					IL_E0:
					num8 = num4 - 1;
					num = (short)1447624715;
					num2 = (int)((IntPtr)num);
					continue;
					IL_2B0:
					num = (short)1382809601;
					num2 = (int)((IntPtr)num);
				}
			}
			IL_538:
			return timeDomain.TD2FD(time, array, freqsMHz);
		}

		// Token: 0x04000484 RID: 1156
		[CompilerGenerated]
		private GateTransformModeOption gateTransformModeOption_0;

		// Token: 0x04000485 RID: 1157
		[CompilerGenerated]
		private DCExtrapolateMethod dcextrapolateMethod_0;

		// Token: 0x04000486 RID: 1158
		[CompilerGenerated]
		private double double_0;

		// Token: 0x04000487 RID: 1159
		[CompilerGenerated]
		private double double_1;

		// Token: 0x04000488 RID: 1160
		[CompilerGenerated]
		private double double_2;

		// Token: 0x04000489 RID: 1161
		[CompilerGenerated]
		private double double_3;

		// Token: 0x0400048A RID: 1162
		[CompilerGenerated]
		private GateTypeOption gateTypeOption_0;
	}
}
