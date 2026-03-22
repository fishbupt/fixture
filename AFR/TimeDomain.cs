using System;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace AFR
{
	// Token: 0x0200009E RID: 158
	[ComVisible(false)]
	public class TimeDomain
	{
		// Token: 0x1700039A RID: 922
		// (get) Token: 0x06000B81 RID: 2945 RVA: 0x000B5BF4 File Offset: 0x000B3DF4
		// (set) Token: 0x06000B82 RID: 2946 RVA: 0x000B5C64 File Offset: 0x000B3E64
		public TimeDomainTransformMode TransformMode
		{
			[CompilerGenerated]
			get
			{
				short num = (short)896278058;
				short num2 = num;
				num = (short)1261968938;
				switch (num2 == num)
				{
				default:
					num = (short)1457520640;
					break;
				case true:
					break;
				}
				num = (short)2083913728;
				if (num == 0)
				{
				}
				num = (short)874315777;
				if (num == 0)
				{
				}
				return this.timeDomainTransformMode_0;
			}
			[CompilerGenerated]
			set
			{
				short num = (short)1544204214;
				short num2 = num;
				num = (short)1487515574;
				switch (num2 == num)
				{
				default:
					num = (short)912130048;
					break;
				case true:
					break;
				}
				num = (short)1766457344;
				if (num == 0)
				{
				}
				num = (short)582156289;
				if (num == 0)
				{
				}
				this.timeDomainTransformMode_0 = value;
			}
		}

		// Token: 0x1700039B RID: 923
		// (get) Token: 0x06000B83 RID: 2947 RVA: 0x000B5CD4 File Offset: 0x000B3ED4
		// (set) Token: 0x06000B84 RID: 2948 RVA: 0x000B5D44 File Offset: 0x000B3F44
		public double StartFreq
		{
			[CompilerGenerated]
			get
			{
				short num = (short)656500717;
				short num2 = num;
				num = (short)963143661;
				switch (num2 == num)
				{
				default:
					num = (short)361562112;
					break;
				case true:
					break;
				}
				num = (short)1121583105;
				if (num == 0)
				{
				}
				num = (short)2110521344;
				if (num == 0)
				{
				}
				return this.double_0;
			}
			[CompilerGenerated]
			set
			{
				short num = (short)2026147601;
				short num2 = num;
				num = (short)1026199313;
				switch (num2 == num)
				{
				default:
					num = (short)1050476544;
					break;
				case true:
					break;
				}
				num = (short)1898381312;
				if (num == 0)
				{
				}
				num = (short)1894252545;
				if (num == 0)
				{
				}
				this.double_0 = value;
			}
		}

		// Token: 0x1700039C RID: 924
		// (get) Token: 0x06000B85 RID: 2949 RVA: 0x000B5DB4 File Offset: 0x000B3FB4
		// (set) Token: 0x06000B86 RID: 2950 RVA: 0x000B5E24 File Offset: 0x000B4024
		public double StopFreq
		{
			[CompilerGenerated]
			get
			{
				short num = (short)1216348161;
				if (num == 0)
				{
				}
				num = (short)1954938880;
				num = (short)85933320;
				short num2 = num;
				num = (short)986266888;
				switch (num2 == num)
				{
				default:
					num = (short)877789184;
					if (num == 0)
					{
					}
					return this.double_1;
				}
			}
			[CompilerGenerated]
			set
			{
				short num = (short)2041342535;
				short num2 = num;
				num = (short)1188194887;
				switch (num2 == num)
				{
				default:
					num = (short)344260608;
					break;
				case true:
					break;
				}
				num = (short)890634241;
				if (num == 0)
				{
				}
				num = (short)1238827008;
				if (num == 0)
				{
				}
				this.double_1 = value;
			}
		}

		// Token: 0x1700039D RID: 925
		// (get) Token: 0x06000B87 RID: 2951 RVA: 0x000B5E94 File Offset: 0x000B4094
		// (set) Token: 0x06000B88 RID: 2952 RVA: 0x000B5F04 File Offset: 0x000B4104
		public int NumOfFreqPoints
		{
			[CompilerGenerated]
			get
			{
				short num = (short)869859329;
				if (num == 0)
				{
				}
				num = (short)398327808;
				num = (short)801175844;
				short num2 = num;
				num = (short)1425864996;
				switch (num2 == num)
				{
				default:
					num = (short)1275592704;
					if (num == 0)
					{
					}
					return this.int_0;
				}
			}
			[CompilerGenerated]
			set
			{
				short num = (short)34668545;
				if (num == 0)
				{
				}
				num = (short)1124073472;
				num = (short)611050895;
				short num2 = num;
				num = (short)13362575;
				switch (num2 == num)
				{
				default:
					num = (short)242024448;
					if (num == 0)
					{
					}
					this.int_0 = value;
					return;
				}
			}
		}

		// Token: 0x06000B89 RID: 2953 RVA: 0x000B5F74 File Offset: 0x000B4174
		public void SetFrequencies(double startMHz, double stopMHz, int int_1)
		{
			short num = (short)1025735845;
			short num2 = num;
			num = (short)437025957;
			switch (num2 == num)
			{
			default:
				num = (short)396230656;
				break;
			case true:
				break;
			}
			num = (short)1466957825;
			if (num == 0)
			{
			}
			num = (short)363659264;
			if (num == 0)
			{
			}
			this.StartFreq = startMHz;
			this.StopFreq = stopMHz;
			this.NumOfFreqPoints = int_1;
		}

		// Token: 0x06000B8A RID: 2954 RVA: 0x000B5FF4 File Offset: 0x000B41F4
		public void SetFrequencies(double[] freqsMHz)
		{
			short num = (short)82640897;
			if (num == 0)
			{
			}
			num = (short)589037568;
			num = (short)1420080772;
			short num2 = num;
			num = (short)527480452;
			switch (num2 == num)
			{
			default:
				num = (short)359137280;
				if (num == 0)
				{
				}
				this.SetFrequencies(freqsMHz[0], freqsMHz[freqsMHz.Length - 1], freqsMHz.Length);
				return;
			}
		}

		// Token: 0x1700039E RID: 926
		// (get) Token: 0x06000B8B RID: 2955 RVA: 0x000B6070 File Offset: 0x000B4270
		// (set) Token: 0x06000B8C RID: 2956 RVA: 0x000B60E0 File Offset: 0x000B42E0
		public double DCValue
		{
			get
			{
				short num = (short)202200351;
				short num2 = num;
				num = (short)1352226079;
				switch (num2 == num)
				{
				default:
					num = (short)530317312;
					break;
				case true:
					break;
				}
				num = (short)650969089;
				if (num == 0)
				{
				}
				num = (short)1210974208;
				if (num == 0)
				{
				}
				return this.double_2;
			}
			set
			{
				short num = (short)783695265;
				short num2 = num;
				num = (short)2080652705;
				switch (num2 == num)
				{
				default:
					num = (short)1856962560;
					break;
				case true:
					break;
				}
				num = (short)2088239105;
				if (num == 0)
				{
				}
				num = (short)522846208;
				if (num == 0)
				{
				}
				this.double_2 = value;
			}
		}

		// Token: 0x06000B8D RID: 2957 RVA: 0x000B6150 File Offset: 0x000B4350
		public void ExtrapolateDC(DCExtrapolateMethod method, bool isReflectionTerm, double[] freqsMHz, Complex[] sparameter)
		{
			DCExtrapolationMethod dcMethod;
			for (;;)
			{
				dcMethod = DCExtrapolationMethod.AutoWithPNAMethod;
				short num = (short)1505230849;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					IL_8F:
					switch (num2)
					{
					case 0:
						dcMethod = DCExtrapolationMethod.Auto;
						num = (short)1248788482;
						num2 = (int)((IntPtr)num);
						continue;
					case 1:
						while (method == DCExtrapolateMethod.PLTS)
						{
							num = (short)1361343143;
							short num3 = num;
							num = (short)983986855;
							switch ((num3 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								continue;
							}
							num = (short)1532362752;
							num = (short)2055798784;
							if (num == 0)
							{
							}
							num = (short)1517289473;
							if (num == 0)
							{
							}
							num = (short)1788149760;
							num2 = (int)((IntPtr)num);
							goto IL_8F;
						}
						goto IL_B6;
					case 2:
						goto IL_B6;
					}
					break;
				}
			}
			IL_B6:
			ComplexDataArray sData = sparameter.ToComplexDataArray();
			this.DCValue = TDMath.ExtrapolateDCValue(dcMethod, isReflectionTerm, freqsMHz, sData);
		}

		// Token: 0x1700039F RID: 927
		// (get) Token: 0x06000B8E RID: 2958 RVA: 0x000B622C File Offset: 0x000B442C
		// (set) Token: 0x06000B8F RID: 2959 RVA: 0x000B629C File Offset: 0x000B449C
		public double StartTime
		{
			[CompilerGenerated]
			get
			{
				short num = (short)1218963754;
				short num2 = num;
				num = (short)2067392810;
				switch (num2 == num)
				{
				default:
					num = (short)1316028416;
					break;
				case true:
					break;
				}
				num = (short)405667841;
				if (num == 0)
				{
				}
				num = (short)361103360;
				if (num == 0)
				{
				}
				return this.double_3;
			}
			[CompilerGenerated]
			set
			{
				short num = (short)1956528023;
				short num2 = num;
				num = (short)2109226903;
				switch (num2 == num)
				{
				default:
					num = (short)370016256;
					break;
				case true:
					break;
				}
				num = (short)1148780545;
				if (num == 0)
				{
				}
				num = (short)1180565504;
				if (num == 0)
				{
				}
				this.double_3 = value;
			}
		}

		// Token: 0x170003A0 RID: 928
		// (get) Token: 0x06000B90 RID: 2960 RVA: 0x000B630C File Offset: 0x000B450C
		// (set) Token: 0x06000B91 RID: 2961 RVA: 0x000B637C File Offset: 0x000B457C
		public double StopTime
		{
			[CompilerGenerated]
			get
			{
				short num = (short)1939329603;
				short num2 = num;
				num = (short)151376451;
				switch (num2 == num)
				{
				default:
					num = (short)1952710656;
					break;
				case true:
					break;
				}
				num = (short)1934622721;
				if (num == 0)
				{
				}
				num = (short)1011548160;
				if (num == 0)
				{
				}
				return this.double_4;
			}
			[CompilerGenerated]
			set
			{
				short num = (short)542844854;
				short num2 = num;
				num = (short)1622288310;
				switch (num2 == num)
				{
				default:
					num = (short)1634271232;
					break;
				case true:
					break;
				}
				num = (short)540803072;
				if (num == 0)
				{
				}
				num = (short)1880096769;
				if (num == 0)
				{
				}
				this.double_4 = value;
			}
		}

		// Token: 0x06000B92 RID: 2962 RVA: 0x000B63EC File Offset: 0x000B45EC
		public void AutoSetupTimeSpan(double[] freqsMHz, Complex[] spar, int delayMultiplier = 5)
		{
			short num = (short)1133576192;
			switch (num)
			{
			}
			for (;;)
			{
				int num2 = freqsMHz.Length;
				double num3 = this.method_2(freqsMHz);
				this.StartTime = 0.0;
				this.StopTime = num3;
				double[] array = new double[num2];
				double[] array2 = new double[num2];
				int num4 = 0;
				num = (short)357433351;
				int num5 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num5)
					{
					case 0:
					{
						double num6;
						if (num6 > 0.0)
						{
							num = (short)1519058945;
							num5 = (int)((IntPtr)num);
							continue;
						}
						return;
					}
					case 1:
						num = (short)1804140549;
						num5 = (int)((IntPtr)num);
						continue;
					case 2:
					case 7:
						goto IL_21;
					case 3:
					{
						num = (short)567934977;
						if (num == 0)
						{
						}
						double num6;
						this.StopTime = num6;
						num = (short)1175781384;
						num5 = (int)((IntPtr)num);
						continue;
					}
					case 4:
					{
						double[] array3 = c1.b(array);
						double num7 = 0.0;
						double num6 = c1.a(array3, array2, ref num7) * (double)delayMultiplier * 1000000000.0;
						num = (short)1385168896;
						num5 = (int)((IntPtr)num);
						continue;
					}
					case 5:
					{
						num = (short)1061418910;
						short num8 = num;
						num = (short)1042937758;
						switch ((num8 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_21;
						default:
						{
							num = (short)1217724416;
							if (num == 0)
							{
							}
							num = (short)243335168;
							double num6;
							if (num6 < num3)
							{
								num = (short)1979580419;
								num5 = (int)((IntPtr)num);
								continue;
							}
							return;
						}
						}
						break;
					}
					case 6:
						if (num4 >= num2)
						{
							num = (short)2008416260;
							num5 = (int)((IntPtr)num);
							continue;
						}
						array[num4] = spar[num4].Phase;
						array2[num4] = freqsMHz[num4] * 1000000.0;
						num4++;
						num = (short)704512002;
						num5 = (int)((IntPtr)num);
						continue;
					case 8:
						return;
					}
					break;
					IL_21:
					num = (short)1293615110;
					num5 = (int)((IntPtr)num);
				}
			}
		}

		// Token: 0x06000B93 RID: 2963 RVA: 0x000B6608 File Offset: 0x000B4808
		public void AutoSetupTimeSpanUsingThru(double[] freqsMHz, Complex[] thruResponse, int delayMultiplier1 = 5, int delayMultiplier2 = 4)
		{
			short num = (short)232980480;
			switch (num)
			{
			default:
			{
				num = (short)702152705;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					IL_BF:
					switch (num2)
					{
					case 0:
						return;
					case 2:
						goto IL_D5;
					}
					while (!this.method_1(freqsMHz))
					{
						num = (short)433324032;
						num = (short)451353823;
						short num3 = num;
						num = (short)434314463;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							continue;
						}
						num = (short)414121984;
						if (num == 0)
						{
						}
						this.AutoSetupTimeSpan(freqsMHz, thruResponse, delayMultiplier1);
						double stopTime = this.StopTime;
						num = (short)2044198914;
						num2 = (int)((IntPtr)num);
						goto IL_BF;
					}
					num = (short)966524928;
					num2 = (int)((IntPtr)num);
				}
				return;
				IL_D5:
				try
				{
					for (;;)
					{
						ComplexDataArray complexDataArray = this.method_5(freqsMHz, thruResponse, TimeDomainWindowType.Exponential);
						double[] real = complexDataArray.Real;
						int num4 = complexDataArray.Imag.IndexOfTheMaxValue();
						double num5 = real[num4];
						num = (short)438501386;
						num2 = (int)((IntPtr)num);
						for (;;)
						{
							switch (num2)
							{
							case 0:
								goto IL_2E3;
							case 1:
							{
								double stopTime;
								if (2.0 * num5 < stopTime)
								{
									num = (short)1464991751;
									num2 = (int)((IntPtr)num);
									continue;
								}
								goto IL_188;
							}
							case 2:
							{
								double stopTime;
								if (4.0 * num5 < stopTime)
								{
									num = (short)681246726;
									num2 = (int)((IntPtr)num);
									continue;
								}
								num = (short)527958017;
								num2 = (int)((IntPtr)num);
								continue;
							}
							case 3:
								this.StopTime = (double)delayMultiplier2 * num5;
								num = (short)1375928325;
								num2 = (int)((IntPtr)num);
								continue;
							case 4:
							case 5:
							case 8:
								goto IL_188;
							case 6:
								num = (short)513212417;
								if (num == 0)
								{
								}
								this.StopTime = 4.0 * num5;
								num = (short)327483400;
								num2 = (int)((IntPtr)num);
								continue;
							case 7:
								this.StopTime = 2.0 * num5;
								num = (short)96468996;
								num2 = (int)((IntPtr)num);
								continue;
							case 9:
								goto IL_2E5;
							case 10:
							{
								if (num5 < 0.01)
								{
									num = (short)1136394251;
									num2 = (int)((IntPtr)num);
									continue;
								}
								double num6 = 720.0 / freqsMHz[freqsMHz.Length - 1];
								this.StartTime = -6.0 * num6;
								num = (short)71696396;
								num2 = (int)((IntPtr)num);
								continue;
							}
							case 11:
								num = (short)1853816841;
								num2 = (int)((IntPtr)num);
								continue;
							case 12:
							{
								double stopTime;
								if ((double)delayMultiplier2 * num5 < stopTime)
								{
									num = (short)1430388739;
									num2 = (int)((IntPtr)num);
									continue;
								}
								num = (short)125632514;
								num2 = (int)((IntPtr)num);
								continue;
							}
							}
							break;
							IL_188:
							num = (short)455016448;
							num2 = (int)((IntPtr)num);
						}
					}
					IL_2E3:
					IL_2E5:;
				}
				catch
				{
					throw new Exception("Can NOT auto setup time span using a SHORT response");
				}
				return;
			}
			}
		}

		// Token: 0x06000B94 RID: 2964 RVA: 0x000B6924 File Offset: 0x000B4B24
		public void AutoSetupTimeSpanUsingOpenOrShort(double[] freqsMHz, Complex[] openOrShortResponse, int delayMultiplier1 = 5, int delayMultiplier2 = 4)
		{
			short num = (short)750387200;
			switch (num)
			{
			default:
			{
				num = (short)153092097;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					IL_BF:
					switch (num2)
					{
					case 0:
						return;
					case 2:
						goto IL_D5;
					}
					while (!this.method_1(freqsMHz))
					{
						num = (short)1091698688;
						num = (short)61108313;
						short num3 = num;
						num = (short)1514041433;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							continue;
						}
						num = (short)1342504960;
						if (num == 0)
						{
						}
						this.AutoSetupTimeSpan(freqsMHz, openOrShortResponse, 5);
						double stopTime = this.StopTime;
						num = (short)1136656386;
						num2 = (int)((IntPtr)num);
						goto IL_BF;
					}
					num = (short)1077149696;
					num2 = (int)((IntPtr)num);
				}
				return;
				IL_D5:
				try
				{
					for (;;)
					{
						ComplexDataArray complexDataArray = this.method_5(freqsMHz, openOrShortResponse, TimeDomainWindowType.Exponential);
						double[] real = complexDataArray.Real;
						double[] imag = complexDataArray.Imag;
						int num4 = this.method_0(imag);
						double num5 = real[num4];
						double num6 = 720.0 / freqsMHz[freqsMHz.Length - 1];
						this.StartTime = -6.0 * num6;
						num = (short)2120941573;
						num2 = (int)((IntPtr)num);
						for (;;)
						{
							switch (num2)
							{
							case 0:
							case 2:
								goto IL_102;
							case 1:
								num = (short)700710913;
								if (num == 0)
								{
								}
								this.StopTime = (double)delayMultiplier2 * num5 / 2.0;
								num = (short)863895552;
								num2 = (int)((IntPtr)num);
								continue;
							case 3:
								goto IL_232;
							case 4:
								this.StopTime = 2.0 * num5;
								num = (short)1475608578;
								num2 = (int)((IntPtr)num);
								continue;
							case 5:
							{
								double stopTime;
								if ((double)delayMultiplier2 * num5 / 2.0 < stopTime)
								{
									num = (short)531759105;
									num2 = (int)((IntPtr)num);
									continue;
								}
								num = (short)924188678;
								num2 = (int)((IntPtr)num);
								continue;
							}
							case 6:
							{
								double stopTime;
								if (2.0 * num5 < stopTime)
								{
									num = (short)2114387972;
									num2 = (int)((IntPtr)num);
									continue;
								}
								goto IL_102;
							}
							}
							break;
							IL_102:
							num = (short)435224579;
							num2 = (int)((IntPtr)num);
						}
					}
					IL_232:;
				}
				catch
				{
					throw new Exception("Can NOT auto setup time span using a SHORT response");
				}
				return;
			}
			}
		}

		// Token: 0x06000B95 RID: 2965 RVA: 0x000B6B90 File Offset: 0x000B4D90
		private int method_0(double[] double_6)
		{
			short num = (short)2104885248;
			switch (num)
			{
			}
			int num3;
			for (;;)
			{
				int num2 = double_6.Length;
				num3 = double_6.IndexOfTheMaxMagnitude();
				double spikeTolerantParameter = UserSettings.Instance.Tweaks.OnePortCharacterization.SpikeTolerantParameter;
				num = (short)740884481;
				int num4 = (int)((IntPtr)num);
				for (;;)
				{
					int num5;
					int num6;
					double num7;
					int num9;
					int num11;
					int num12;
					int num13;
					int num14;
					int num16;
					double[] array;
					double num17;
					double num18;
					double num19;
					switch (num4)
					{
					case 0:
					case 42:
						num = (short)1478230028;
						num4 = (int)((IntPtr)num);
						continue;
					case 1:
					{
						if (spikeTolerantParameter <= 1.0)
						{
							num = (short)1596719149;
							num4 = (int)((IntPtr)num);
							continue;
						}
						bool flag = true;
						num = (short)1212350484;
						num4 = (int)((IntPtr)num);
						continue;
					}
					case 2:
						goto IL_3BE;
					case 3:
					case 19:
					case 22:
						return num3;
					case 4:
						if (num5 > num6)
						{
							num = (short)1654587439;
							num4 = (int)((IntPtr)num);
							continue;
						}
						goto IL_345;
					case 5:
					case 48:
						num = (short)441122834;
						num4 = (int)((IntPtr)num);
						continue;
					case 6:
					case 16:
						num = (short)986972174;
						num4 = (int)((IntPtr)num);
						continue;
					case 7:
					{
						double num8;
						num7 = num8;
						int num10;
						num9 = num10;
						num10++;
						num = (short)2115895302;
						num4 = (int)((IntPtr)num);
						continue;
					}
					case 8:
						if (num11 >= num2)
						{
							num = (short)1289814044;
							num4 = (int)((IntPtr)num);
							continue;
						}
						num = (short)328597536;
						num4 = (int)((IntPtr)num);
						continue;
					case 9:
					case 33:
						num12++;
						num = (short)1673330727;
						num4 = (int)((IntPtr)num);
						continue;
					case 10:
					{
						if (num13 <= num14)
						{
							num3 = num14;
							num = (short)1033961475;
							num4 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1959149493;
						short num15 = num;
						num = (short)1788624821;
						switch ((num15 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_4F;
						default:
							num = (short)188612608;
							if (num == 0)
							{
							}
							num = (short)130088985;
							num4 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 11:
					{
						double num8;
						num7 = num8;
						num6 = num16;
						num16--;
						num = (short)1485635589;
						num4 = (int)((IntPtr)num);
						continue;
					}
					case 12:
						if (num5 >= num2)
						{
							num = (short)1112408091;
							num4 = (int)((IntPtr)num);
							continue;
						}
						num = (short)2001403908;
						num4 = (int)((IntPtr)num);
						continue;
					case 13:
					{
						bool flag = false;
						num = (short)584253442;
						num4 = (int)((IntPtr)num);
						continue;
					}
					case 14:
					{
						int num10;
						if (num10 >= num2)
						{
							num = (short)1668087845;
							num4 = (int)((IntPtr)num);
							continue;
						}
						double num8 = array[num10];
						num = (short)930021405;
						num4 = (int)((IntPtr)num);
						continue;
					}
					case 15:
						goto IL_1CD;
					case 17:
						num3 = num13;
						num = (short)981336086;
						num4 = (int)((IntPtr)num);
						continue;
					case 18:
					{
						if (num16 < 0)
						{
							num = (short)1741750302;
							num4 = (int)((IntPtr)num);
							continue;
						}
						double num8 = array[num16];
						num = (short)1821835290;
						num4 = (int)((IntPtr)num);
						continue;
					}
					case 20:
						if (double_6[num3] < 0.0)
						{
							num = (short)174129165;
							num4 = (int)((IntPtr)num);
							continue;
						}
						goto IL_3BE;
					case 21:
						if (num17 > spikeTolerantParameter * num18)
						{
							num = (short)1051852817;
							num4 = (int)((IntPtr)num);
							continue;
						}
						num = (short)664600586;
						num4 = (int)((IntPtr)num);
						continue;
					case 23:
						goto IL_221;
					case 24:
						goto IL_345;
					case 25:
						num3 = num13;
						num = (short)2132017171;
						num4 = (int)((IntPtr)num);
						continue;
					case 26:
					{
						double num8;
						if (num8 < num7)
						{
							num = (short)1779630091;
							num4 = (int)((IntPtr)num);
							continue;
						}
						goto IL_282;
					}
					case 27:
						num = (short)1437728789;
						num4 = (int)((IntPtr)num);
						continue;
					case 28:
					{
						num9 = num13;
						num7 = num17;
						double num8 = num17;
						int num10 = num13 + 1;
						num = (short)1740374032;
						num4 = (int)((IntPtr)num);
						continue;
					}
					case 29:
					{
						double num8;
						if (num8 < num7)
						{
							num = (short)287309831;
							num4 = (int)((IntPtr)num);
							continue;
						}
						goto IL_174;
					}
					case 30:
						goto IL_282;
					case 31:
					{
						bool flag;
						if (flag)
						{
							num = (short)1214382126;
							num4 = (int)((IntPtr)num);
							continue;
						}
						array[num12] = -1.0 * double_6[num12];
						num = (short)609615905;
						num4 = (int)((IntPtr)num);
						continue;
					}
					case 32:
						if (array[num11] > num17)
						{
							num = (short)1942093867;
							num4 = (int)((IntPtr)num);
							continue;
						}
						goto IL_221;
					case 34:
						num = (short)533004289;
						if (num == 0)
						{
							goto IL_1CD;
						}
						goto IL_1CD;
					case 35:
						goto IL_A3;
					case 36:
						num17 = array[0];
						num13 = 0;
						num11 = 1;
						num = (short)1204551714;
						num4 = (int)((IntPtr)num);
						continue;
					case 37:
						goto IL_174;
					case 38:
						num = (short)252706816;
						num18 = num19;
						num14 = num5;
						num = (short)1186529315;
						num4 = (int)((IntPtr)num);
						continue;
					case 39:
					case 49:
						num = (short)574619689;
						num4 = (int)((IntPtr)num);
						continue;
					case 40:
						if (num5 >= num9)
						{
							num = (short)76349464;
							num4 = (int)((IntPtr)num);
							continue;
						}
						goto IL_A3;
					case 41:
						if (num12 >= num2)
						{
							num = (short)562298916;
							num4 = (int)((IntPtr)num);
							continue;
						}
						num = (short)546570271;
						num4 = (int)((IntPtr)num);
						continue;
					case 43:
						num17 = array[num11];
						num13 = num11;
						num = (short)1896284183;
						num4 = (int)((IntPtr)num);
						continue;
					case 44:
						if (num19 > num18)
						{
							num = (short)190644262;
							num4 = (int)((IntPtr)num);
							continue;
						}
						goto IL_A3;
					case 45:
						return num3;
					case 46:
						array[num12] = double_6[num12];
						num = (short)780599305;
						num4 = (int)((IntPtr)num);
						continue;
					case 47:
						goto IL_4F;
					}
					break;
					IL_4F:
					num = (short)1323892776;
					num4 = (int)((IntPtr)num);
					continue;
					IL_A3:
					num5++;
					num = (short)825098240;
					num4 = (int)((IntPtr)num);
					continue;
					IL_174:
					num6 = num13;
					num7 = num17;
					num16 = num13 - 1;
					num = (short)319029296;
					num4 = (int)((IntPtr)num);
					continue;
					IL_1CD:
					num = (short)2138898440;
					num4 = (int)((IntPtr)num);
					continue;
					IL_221:
					num11++;
					num = (short)1147994127;
					num4 = (int)((IntPtr)num);
					continue;
					IL_282:
					num18 = double.NegativeInfinity;
					num14 = num9;
					num5 = 0;
					num = (short)309461034;
					num4 = (int)((IntPtr)num);
					continue;
					IL_345:
					num19 = array[num5];
					num = (short)1262026796;
					num4 = (int)((IntPtr)num);
					continue;
					IL_3BE:
					array = new double[num2];
					num12 = 0;
					num = (short)144113713;
					num4 = (int)((IntPtr)num);
				}
			}
			return num3;
		}

		// Token: 0x06000B96 RID: 2966 RVA: 0x000B72B8 File Offset: 0x000B54B8
		private bool method_1(double[] double_6)
		{
			short num = (short)1949761536;
			switch (num)
			{
			}
			double num3;
			double num6;
			for (;;)
			{
				num = (short)986578945;
				if (num != 0)
				{
				}
				UserSettingsTweaks tweaks = UserSettings.Instance.Tweaks;
				num = (short)1232207878;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						double num4;
						num3 = num4;
						num = (short)2028797959;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 1:
					{
						double num4;
						if (num3 > num4)
						{
							num = (short)1989607424;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_19D;
					}
					case 2:
						goto IL_AA;
					case 3:
						goto IL_F7;
					case 4:
					{
						num = (short)1104075754;
						short num5 = num;
						num = (short)1834408938;
						switch ((num5 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_F7;
						}
						goto Block_4;
					}
					case 5:
					{
						double num4;
						if (num6 > num4)
						{
							num = (short)495452163;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_AA;
					}
					case 6:
					{
						if (!tweaks.ManualStartStopTimeOn)
						{
							num = (short)1741422596;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num6 = tweaks.ManualStartTimeNs;
						num3 = tweaks.ManualStopTimeNs;
						double num4 = this.method_2(double_6);
						num = (short)885063685;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 7:
						goto IL_19D;
					}
					break;
					IL_AA:
					num = (short)2124349441;
					num2 = (int)((IntPtr)num);
					continue;
					IL_F7:
					num = (short)153092096;
					num6 = -0.2;
					num = (short)437321730;
					num2 = (int)((IntPtr)num);
				}
			}
			Block_4:
			num = (short)1024917504;
			if (num == 0)
			{
			}
			return false;
			IL_19D:
			this.StartTime = num6;
			this.StopTime = num3;
			return true;
		}

		// Token: 0x06000B97 RID: 2967 RVA: 0x000B7474 File Offset: 0x000B5674
		private double method_2(double[] double_6)
		{
			short num = (short)1478934678;
			short num2 = num;
			num = (short)258982038;
			switch (num2 == num)
			{
			default:
				num = (short)1818492928;
				break;
			case true:
				break;
			}
			num = (short)1692336128;
			if (num == 0)
			{
			}
			num = (short)998506497;
			if (num == 0)
			{
			}
			double num3 = double_6[1] - double_6[0];
			return 1000.0 / num3;
		}

		// Token: 0x06000B98 RID: 2968 RVA: 0x000B74DC File Offset: 0x000B56DC
		private TimeSetup method_3()
		{
			TimeSetup timeSetup;
			for (;;)
			{
				timeSetup = new TimeSetup("");
				timeSetup.Start = this.StartTime;
				timeSetup.Stop = this.StopTime;
				timeSetup.ImpulseDc = this.DCValue;
				timeSetup.StartFreq = this.StartFreq;
				timeSetup.StopFreq = this.StopFreq;
				timeSetup.NbrPts = this.NumOfFreqPoints;
				short num = (short)1261043724;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						timeSetup.Filter = this.method_4((double)TimeDomain.TDWinBeta.Value);
						num = (short)182243740;
						short num3 = num;
						num = (short)2118308252;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_2DD;
						default:
							num = (short)240451584;
							if (num == 0)
							{
							}
							num = (short)258736134;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 1:
						goto IL_1A4;
					case 2:
					case 11:
						num = (short)1778843648;
						num = (short)1804009476;
						num2 = (int)((IntPtr)num);
						continue;
					case 3:
						timeSetup.WindowType = TimeDomainWindowType.Kaiser;
						num = (short)677969922;
						num2 = (int)((IntPtr)num);
						continue;
					case 4:
						if (TimeDomain.TDWinBeta != null)
						{
							num = (short)1722941454;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return timeSetup;
					case 5:
						goto IL_1E2;
					case 6:
						return timeSetup;
					case 7:
						try
						{
							timeSetup.Filter = (double)TimeDomain.GateBeta[UserSettings.Instance.Tweaks.ManualWindowCoefIndex];
							goto IL_2DD;
						}
						catch
						{
							goto IL_2DD;
						}
						goto IL_1E2;
					case 8:
						num = (short)840040449;
						if (num == 0)
						{
							goto IL_1A4;
						}
						goto IL_1A4;
					case 9:
						if (timeSetup.WindowType == TimeDomainWindowType.Exponential)
						{
							num = (short)259784704;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return timeSetup;
					case 10:
						if (UserSettings.Instance.Tweaks.ManualWindowCoefOn)
						{
							num = (short)133693447;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_2DD;
					case 12:
						if (this.TransformMode == TimeDomainTransformMode.BandPass)
						{
							num = (short)1363869709;
							num2 = (int)((IntPtr)num);
							continue;
						}
						timeSetup.WindowMode = TimeDomainWindowMode.LowPass;
						num = (short)81002504;
						num2 = (int)((IntPtr)num);
						continue;
					case 13:
						timeSetup.WindowMode = TimeDomainWindowMode.BandPass;
						num = (short)1885470721;
						num2 = (int)((IntPtr)num);
						continue;
					case 14:
						timeSetup.Filter = (double)TimeDomain.TDWinBeta.Value;
						num = (short)204537865;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
					IL_1A4:
					num = (short)175702026;
					num2 = (int)((IntPtr)num);
					continue;
					IL_1E2:
					if (UserSettings.Instance.Tweaks.TwoPortsCharacterization.GateAlgorithm == GatingAlgorithm.const_1)
					{
						num = (short)1790377987;
						num2 = (int)((IntPtr)num);
						continue;
					}
					timeSetup.WindowType = TimeDomainWindowType.Exponential;
					num = (short)1875116043;
					num2 = (int)((IntPtr)num);
					continue;
					IL_2DD:
					num = (short)1527054341;
					num2 = (int)((IntPtr)num);
				}
			}
			return timeSetup;
		}

		// Token: 0x06000B99 RID: 2969 RVA: 0x000B77F0 File Offset: 0x000B59F0
		private double method_4(double double_6)
		{
			short num = (short)1754333184;
			switch (num)
			{
			}
			double num2;
			for (;;)
			{
				double[] array = new double[]
				{
					2.000000000000572,
					-7.139583333329698,
					12.60208333330604,
					-10.104166666621872,
					2.916666666645954
				};
				num2 = 0.0;
				int num3 = 0;
				num = (short)672727044;
				int num4 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num4)
					{
					case 0:
					{
						if (Math.Abs(num2) < 1E-10)
						{
							num = (short)833093633;
							num4 = (int)((IntPtr)num);
							continue;
						}
						num = (short)893816795;
						short num5 = num;
						num = (short)142118875;
						switch ((num5 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_9D;
						}
						goto Block_4;
					}
					case 1:
						goto IL_16D;
					case 2:
					{
						if (num3 >= array.Length)
						{
							num = (short)863305733;
							num4 = (int)((IntPtr)num);
							continue;
						}
						double num6 = array[num3] * Math.Pow(double_6, (double)num3);
						num2 += num6;
						num3++;
						goto IL_9D;
					}
					case 3:
						num = (short)2025062400;
						goto IL_49;
					case 4:
						goto IL_49;
					case 5:
						num = (short)1411383297;
						if (num == 0)
						{
						}
						num = (short)1803812864;
						num4 = (int)((IntPtr)num);
						continue;
					}
					break;
					IL_49:
					num = (short)948502530;
					num4 = (int)((IntPtr)num);
					continue;
					IL_9D:
					num = (short)1975451651;
					num4 = (int)((IntPtr)num);
				}
			}
			Block_4:
			num = (short)1093861376;
			if (num == 0)
			{
			}
			return num2;
			IL_16D:
			return 0.001;
		}

		// Token: 0x06000B9A RID: 2970 RVA: 0x000B7974 File Offset: 0x000B5B74
		private ComplexDataArray method_5(double[] double_6, Complex[] complex_0, TimeDomainWindowType timeDomainWindowType_0 = TimeDomainWindowType.Exponential)
		{
			TimeSetup timeSetup;
			for (;;)
			{
				timeSetup = this.method_3();
				timeSetup.WindowType = timeDomainWindowType_0;
				short num = (short)895942657;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					IL_A0:
					switch (num2)
					{
					case 0:
						num = (short)1914306561;
						if (num == 0)
						{
						}
						timeSetup.Filter = 6.0;
						num = (short)1205207042;
						num2 = (int)((IntPtr)num);
						continue;
					case 1:
						while (timeDomainWindowType_0 == TimeDomainWindowType.Kaiser)
						{
							num = (short)2038477667;
							short num3 = num;
							num = (short)471315299;
							switch ((num3 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								continue;
							}
							num = (short)1284308992;
							num = (short)1051590656;
							if (num == 0)
							{
							}
							num = (short)757071872;
							num2 = (int)((IntPtr)num);
							goto IL_A0;
						}
						goto IL_D3;
					case 2:
						goto IL_D3;
					}
					break;
				}
			}
			IL_D3:
			ComplexDataArray result = null;
			TDMath.CalculateImpulseTime(timeSetup, double_6, complex_0.ToComplexDataArray(), out result, true);
			return result;
		}

		// Token: 0x06000B9B RID: 2971 RVA: 0x000B7A68 File Offset: 0x000B5C68
		public Tuple<double, double>[] FD2TD(double[] freqsMHz, Complex[] data, TimeDomainWindowType windowType = TimeDomainWindowType.Exponential)
		{
			short num = (short)819724301;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_1A1;
				case 1:
					if (this.TransformMode == TimeDomainTransformMode.LowPass_Step)
					{
						num = (short)1205075975;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_299;
				case 2:
					num = (short)895549441;
					if (num == 0)
					{
					}
					num = (short)524293;
					num2 = (int)((IntPtr)num);
					continue;
				case 3:
					if (this.StartFreq != 0.0)
					{
						num = (short)333512706;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_1A1;
				case 4:
					goto IL_91;
				case 5:
				{
					num = (short)592669261;
					short num3 = num;
					num = (short)608922189;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_28E;
					default:
						num = (short)269025280;
						if (num == 0)
						{
						}
						if (this.StopFreq != 0.0)
						{
							num = (short)1271463942;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_1A1;
					}
					break;
				}
				case 6:
					num = (short)1262682127;
					num2 = (int)((IntPtr)num);
					continue;
				case 7:
					goto IL_283;
				case 8:
					if (this.DCValue == 0.0)
					{
						num = (short)596181003;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_E5;
				case 9:
					if (this.TransformMode == TimeDomainTransformMode.LowPass_Step)
					{
						num = (short)396689418;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_E5;
				case 10:
					num = (short)1073414144;
					num = (short)102301704;
					num2 = (int)((IntPtr)num);
					continue;
				case 11:
					goto IL_28E;
				case 12:
					break;
				case 13:
					goto IL_6A;
				case 14:
					this.AutoSetupTimeSpanUsingThru(freqsMHz, data, 5, 4);
					num = (short)1777074180;
					num2 = (int)((IntPtr)num);
					continue;
				case 15:
					if (this.NumOfFreqPoints == 0)
					{
						num = (short)1312423936;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				default:
					goto IL_6A;
				}
				num = (short)1549336577;
				num2 = (int)((IntPtr)num);
				continue;
				IL_6A:
				if (this.StopTime == 0.0)
				{
					num = (short)1939996686;
					num2 = (int)((IntPtr)num);
					continue;
				}
				IL_91:
				num = (short)1516175369;
				num2 = (int)((IntPtr)num);
				continue;
				IL_E5:
				num = (short)863961091;
				num2 = (int)((IntPtr)num);
				continue;
				IL_1A1:
				this.NumOfFreqPoints = freqsMHz.Length;
				this.StartFreq = freqsMHz[0];
				this.StopFreq = freqsMHz[this.NumOfFreqPoints - 1];
				num = (short)1779957772;
				num2 = (int)((IntPtr)num);
			}
			IL_283:
			throw new Exception("FD2TD step response not implemented yet.");
			IL_28E:
			throw new Exception("DC value has NOT been calculated yet.");
			IL_299:
			return this.method_5(freqsMHz, data, windowType).ToTupleArray();
		}

		// Token: 0x06000B9C RID: 2972 RVA: 0x000B7D1C File Offset: 0x000B5F1C
		public Complex[] TD2FD(double[] time, double[] tData, double[] freqsMHz)
		{
			short num = (short)2014969856;
			switch (num)
			{
			}
			TimeSetup setup;
			ComplexDataArray complexDataArray;
			for (;;)
			{
				setup = this.method_3();
				complexDataArray = new ComplexDataArray(time.Length);
				int num2 = 0;
				for (;;)
				{
					IL_FB:
					num = (short)774766595;
					int num3 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num3)
						{
						case 0:
						{
							if (num2 >= time.Length)
							{
								num = (short)1223819266;
								num3 = (int)((IntPtr)num);
								continue;
							}
							num = (short)696057856;
							complexDataArray[num2].Re = time[num2];
							complexDataArray[num2].Im = tData[num2];
							num2++;
							num = (short)1717285073;
							short num4 = num;
							num = (short)1981919441;
							switch ((num4 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_FB;
							default:
								num = (short)514457600;
								if (num == 0)
								{
								}
								num = (short)514785281;
								num3 = (int)((IntPtr)num);
								continue;
							}
							break;
						}
						case 1:
						case 3:
							num = (short)1440022529;
							if (num == 0)
							{
							}
							num = (short)168951808;
							num3 = (int)((IntPtr)num);
							continue;
						case 2:
							goto IL_123;
						}
						goto Block_3;
					}
				}
				Block_3:;
			}
			IL_123:
			ComplexDataArray data = null;
			TDMath.CalculateFrequency(setup, freqsMHz, complexDataArray, out data, false);
			return data.ToComplexArray();
		}

		// Token: 0x170003A1 RID: 929
		// (get) Token: 0x06000B9D RID: 2973 RVA: 0x000B7E60 File Offset: 0x000B6060
		// (set) Token: 0x06000B9E RID: 2974 RVA: 0x000B7ED0 File Offset: 0x000B60D0
		public double RefImpedance
		{
			get
			{
				short num = (short)1664525428;
				short num2 = num;
				num = (short)1166320756;
				switch (num2 == num)
				{
				default:
					num = (short)496959488;
					num = (short)496107521;
					if (num == 0)
					{
					}
					num = (short)1867186176;
					if (num == 0)
					{
					}
					return this.double_5;
				}
			}
			set
			{
				short num = (short)1431369992;
				short num2 = num;
				num = (short)146077960;
				switch (num2 == num)
				{
				default:
					num = (short)1331888128;
					num = (short)1026293761;
					if (num == 0)
					{
					}
					num = (short)567214080;
					if (num == 0)
					{
					}
					this.double_5 = value;
					return;
				}
			}
		}

		// Token: 0x06000B9F RID: 2975 RVA: 0x000B7F40 File Offset: 0x000B6140
		public Tuple<double, double>[] FD2TD_Impedance(double[] freqsMHz, Complex[] reflectSpars)
		{
			short num = (short)494796800;
			switch (num)
			{
			default:
			{
				num = (short)462290945;
				if (num != 0)
				{
				}
				Tuple<double, double>[] array;
				for (;;)
				{
					TimeSetup setup = this.method_3();
					ComplexDataArray complexDataArray = reflectSpars.ToComplexDataArray();
					ComplexDataArray impulseData = null;
					TDMath.CalculateLowPassImpulseTime(setup, freqsMHz, complexDataArray, out impulseData, true);
					ComplexDataArray stepRealTimeData = null;
					num = (short)919601159;
					int num2 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num2)
						{
						case 0:
						case 2:
						{
							ComplexDataArray complexDataArray2 = null;
							UtilityGroup.FormatTimeDataToImpedance(this.RefImpedance, stepRealTimeData, out complexDataArray2);
							int length = complexDataArray2.Length;
							array = new Tuple<double, double>[length];
							int num3 = 0;
							num = (short)1166671876;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 1:
						{
							num = (short)2026766444;
							short num4 = num;
							num = (short)279117932;
							switch ((num4 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_F6;
							default:
								num = (short)105054208;
								if (num != 0)
								{
									goto IL_10D;
								}
								goto IL_10D;
							}
							break;
						}
						case 3:
							return array;
						case 4:
							goto IL_10D;
						case 5:
							TDMath.CalculateStepIntegrateAnalytically(setup, freqsMHz, impulseData, complexDataArray, out stepRealTimeData, false);
							goto IL_F6;
						case 6:
						{
							int length;
							int num3;
							if (num3 >= length)
							{
								num = (short)704708611;
								num2 = (int)((IntPtr)num);
								continue;
							}
							ComplexDataArray complexDataArray2;
							array[num3] = new Tuple<double, double>(complexDataArray2[num3].Re, complexDataArray2[num3].Im);
							num3++;
							num = (short)311164929;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 7:
							if (UserSettings.Instance.Tweaks.TDFirstAlias)
							{
								num = (short)503382021;
								num2 = (int)((IntPtr)num);
								continue;
							}
							num = (short)151715840;
							TDMath.CalculateStepFromImpulse(setup, freqsMHz, impulseData, out stepRealTimeData, false);
							num = (short)1554644992;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
						IL_F6:
						num = (short)117243906;
						num2 = (int)((IntPtr)num);
						continue;
						IL_10D:
						num = (short)1819148294;
						num2 = (int)((IntPtr)num);
					}
				}
				return array;
			}
			}
		}

		// Token: 0x06000BA1 RID: 2977 RVA: 0x000B8150 File Offset: 0x000B6350
		// Note: this type is marked as 'beforefieldinit'.
		static TimeDomain()
		{
			short num = (short)1391613888;
			short num2 = num;
			num = (short)758798272;
			switch (num2 == num)
			{
			default:
				num = (short)1706754048;
				num = (short)222822401;
				if (num == 0)
				{
				}
				num = (short)390922240;
				if (num == 0)
				{
				}
				TimeDomain.GateBeta = new float[]
				{
					0.8f,
					0.5f,
					0.5f,
					0.2f
				};
				TimeDomain.KaiserGateBeta = new float[]
				{
					8f,
					5f,
					5f,
					2f
				};
				TimeDomain.TDWinBeta = null;
				return;
			}
		}

		// Token: 0x04000432 RID: 1074
		public static readonly float[] GateBeta;

		// Token: 0x04000433 RID: 1075
		public static readonly float[] KaiserGateBeta;

		// Token: 0x04000434 RID: 1076
		[CompilerGenerated]
		private TimeDomainTransformMode timeDomainTransformMode_0;

		// Token: 0x04000435 RID: 1077
		public static float? TDWinBeta;

		// Token: 0x04000436 RID: 1078
		[CompilerGenerated]
		private double double_0;

		// Token: 0x04000437 RID: 1079
		[CompilerGenerated]
		private double double_1;

		// Token: 0x04000438 RID: 1080
		[CompilerGenerated]
		private int int_0;

		// Token: 0x04000439 RID: 1081
		private double double_2;

		// Token: 0x0400043A RID: 1082
		[CompilerGenerated]
		private double double_3;

		// Token: 0x0400043B RID: 1083
		[CompilerGenerated]
		private double double_4;

		// Token: 0x0400043C RID: 1084
		private double double_5 = 50.0;
	}
}
