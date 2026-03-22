using System;
using System.Runtime.InteropServices;

namespace AFR
{
	// Token: 0x020000A6 RID: 166
	[ComVisible(false)]
	public class KaiserWindow : TDWindow
	{
		// Token: 0x06000BC4 RID: 3012 RVA: 0x000BEEA0 File Offset: 0x000BD0A0
		public KaiserWindow(double freqStop, bool riseTime20_80)
		{
			this._riseTime20_80 = riseTime20_80;
			this._bandWidth = freqStop;
			this._filterValues = new double[31];
			this._norminalStepRiseTimes = new double[31];
			this._norminalLowPassImpulseWidths = new double[31];
			this._norminalBandPassImpulseWidths = new double[31];
			this.InitializeFilterValues();
		}

		// Token: 0x06000BC5 RID: 3013 RVA: 0x000BEEFC File Offset: 0x000BD0FC
		protected void InitializeFilterValues()
		{
			for (;;)
			{
				this._filterValues[0] = 0.0;
				this._filterValues[1] = 1.0;
				this._filterValues[2] = 2.0;
				this._filterValues[3] = 3.0;
				this._filterValues[4] = 4.0;
				this._filterValues[5] = 5.0;
				this._filterValues[6] = 6.0;
				this._filterValues[7] = 7.0;
				this._filterValues[8] = 8.0;
				this._filterValues[9] = 9.0;
				this._filterValues[10] = 10.0;
				this._filterValues[11] = 11.0;
				this._filterValues[12] = 12.0;
				this._filterValues[13] = 13.0;
				this._filterValues[14] = 14.0;
				this._filterValues[15] = 15.0;
				this._filterValues[16] = 16.0;
				this._filterValues[17] = 17.0;
				this._filterValues[18] = 18.0;
				this._filterValues[19] = 19.0;
				this._filterValues[20] = 20.0;
				this._filterValues[21] = 21.0;
				this._filterValues[22] = 22.0;
				this._filterValues[23] = 23.0;
				this._filterValues[24] = 24.0;
				this._filterValues[25] = 25.0;
				this._filterValues[26] = 26.0;
				this._filterValues[27] = 27.0;
				this._filterValues[28] = 28.0;
				this._filterValues[29] = 29.0;
				this._filterValues[30] = 30.0;
				short num = (short)2103050243;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
					case 2:
						goto IL_742;
					case 1:
					{
						num = (short)399147932;
						short num3 = num;
						num = (short)266306460;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							num = (short)989724672;
							if (num == 0)
							{
							}
							this._norminalStepRiseTimes[0] = 0.3162;
							this._norminalStepRiseTimes[1] = 0.3432;
							this._norminalStepRiseTimes[2] = 0.4048;
							this._norminalStepRiseTimes[3] = 0.4766;
							this._norminalStepRiseTimes[4] = 0.5434;
							this._norminalStepRiseTimes[5] = 0.6054;
							this._norminalStepRiseTimes[6] = 0.661;
							this._norminalStepRiseTimes[7] = 0.7134;
							this._norminalStepRiseTimes[8] = 0.761;
							this._norminalStepRiseTimes[9] = 0.8068;
							this._norminalStepRiseTimes[10] = 0.8502;
							this._norminalStepRiseTimes[11] = 0.8908;
							this._norminalStepRiseTimes[12] = 0.9302;
							this._norminalStepRiseTimes[13] = 0.968;
							this._norminalStepRiseTimes[14] = 1.0049;
							this._norminalStepRiseTimes[15] = 1.0398;
							this._norminalStepRiseTimes[16] = 1.0733;
							this._norminalStepRiseTimes[17] = 1.1056;
							this._norminalStepRiseTimes[18] = 1.1367;
							this._norminalStepRiseTimes[19] = 1.1666;
							this._norminalStepRiseTimes[20] = 1.1955;
							this._norminalStepRiseTimes[21] = 1.2234;
							this._norminalStepRiseTimes[22] = 1.2502;
							this._norminalStepRiseTimes[23] = 1.2761;
							this._norminalStepRiseTimes[24] = 1.301;
							this._norminalStepRiseTimes[25] = 1.3251;
							this._norminalStepRiseTimes[26] = 1.3483;
							this._norminalStepRiseTimes[27] = 1.3707;
							this._norminalStepRiseTimes[28] = 1.3923;
							this._norminalStepRiseTimes[29] = 1.4132;
							this._norminalStepRiseTimes[30] = 1.4333;
							break;
						}
						num = (short)146800640;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 3:
						num = (short)463732737;
						if (num == 0)
						{
						}
						num = (short)647757824;
						if (this._riseTime20_80)
						{
							num = (short)1980432385;
							num2 = (int)((IntPtr)num);
							continue;
						}
						this._norminalStepRiseTimes[0] = 0.4446;
						this._norminalStepRiseTimes[1] = 0.4862;
						this._norminalStepRiseTimes[2] = 0.5828;
						this._norminalStepRiseTimes[3] = 0.6948;
						this._norminalStepRiseTimes[4] = 0.8006;
						this._norminalStepRiseTimes[5] = 0.8976;
						this._norminalStepRiseTimes[6] = 0.9858;
						this._norminalStepRiseTimes[7] = 1.0668;
						this._norminalStepRiseTimes[8] = 1.1412;
						this._norminalStepRiseTimes[9] = 1.2122;
						this._norminalStepRiseTimes[10] = 1.278;
						this._norminalStepRiseTimes[11] = 1.3418;
						this._norminalStepRiseTimes[12] = 1.4014;
						this._norminalStepRiseTimes[13] = 1.46;
						this._norminalStepRiseTimes[14] = 1.517;
						this._norminalStepRiseTimes[15] = 1.5704;
						this._norminalStepRiseTimes[16] = 1.6217;
						this._norminalStepRiseTimes[17] = 1.6709;
						this._norminalStepRiseTimes[18] = 1.7182;
						this._norminalStepRiseTimes[19] = 1.7635;
						this._norminalStepRiseTimes[20] = 1.807;
						this._norminalStepRiseTimes[21] = 1.8487;
						this._norminalStepRiseTimes[22] = 1.8887;
						this._norminalStepRiseTimes[23] = 1.927;
						this._norminalStepRiseTimes[24] = 1.9638;
						this._norminalStepRiseTimes[25] = 1.999;
						this._norminalStepRiseTimes[26] = 2.0328;
						this._norminalStepRiseTimes[27] = 2.0652;
						this._norminalStepRiseTimes[28] = 2.0962;
						this._norminalStepRiseTimes[29] = 2.1259;
						this._norminalStepRiseTimes[30] = 2.1544;
						num = (short)838664194;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				}
			}
			IL_742:
			this._norminalLowPassImpulseWidths[0] = 0.60314;
			this._norminalLowPassImpulseWidths[1] = 0.6249;
			this._norminalLowPassImpulseWidths[2] = 0.68072;
			this._norminalLowPassImpulseWidths[3] = 0.75372;
			this._norminalLowPassImpulseWidths[4] = 0.8305;
			this._norminalLowPassImpulseWidths[5] = 0.90568;
			this._norminalLowPassImpulseWidths[6] = 0.977;
			this._norminalLowPassImpulseWidths[7] = 1.04456;
			this._norminalLowPassImpulseWidths[8] = 1.10852;
			this._norminalLowPassImpulseWidths[9] = 1.16922;
			this._norminalLowPassImpulseWidths[10] = 1.22712;
			this._norminalLowPassImpulseWidths[11] = 1.28256;
			this._norminalLowPassImpulseWidths[12] = 1.33566;
			this._norminalLowPassImpulseWidths[13] = 1.387;
			this._norminalLowPassImpulseWidths[14] = 1.43691;
			this._norminalLowPassImpulseWidths[15] = 1.48478;
			this._norminalLowPassImpulseWidths[16] = 1.53118;
			this._norminalLowPassImpulseWidths[17] = 1.57624;
			this._norminalLowPassImpulseWidths[18] = 1.62005;
			this._norminalLowPassImpulseWidths[19] = 1.66273;
			this._norminalLowPassImpulseWidths[20] = 1.70434;
			this._norminalLowPassImpulseWidths[21] = 1.74497;
			this._norminalLowPassImpulseWidths[22] = 1.78469;
			this._norminalLowPassImpulseWidths[23] = 1.82355;
			this._norminalLowPassImpulseWidths[24] = 1.86159;
			this._norminalLowPassImpulseWidths[25] = 1.89888;
			this._norminalLowPassImpulseWidths[26] = 1.93546;
			this._norminalLowPassImpulseWidths[27] = 1.97136;
			this._norminalLowPassImpulseWidths[28] = 2.00662;
			this._norminalLowPassImpulseWidths[29] = 2.04128;
			this._norminalLowPassImpulseWidths[30] = 2.07536;
			this._norminalBandPassImpulseWidths[0] = 1.20668;
			this._norminalBandPassImpulseWidths[1] = 1.25;
			this._norminalBandPassImpulseWidths[2] = 1.36208;
			this._norminalBandPassImpulseWidths[3] = 1.50794;
			this._norminalBandPassImpulseWidths[4] = 1.66196;
			this._norminalBandPassImpulseWidths[5] = 1.81242;
			this._norminalBandPassImpulseWidths[6] = 1.95558;
			this._norminalBandPassImpulseWidths[7] = 2.09092;
			this._norminalBandPassImpulseWidths[8] = 2.21906;
			this._norminalBandPassImpulseWidths[9] = 2.34076;
			this._norminalBandPassImpulseWidths[10] = 2.4568;
			this._norminalBandPassImpulseWidths[11] = 2.56782;
			this._norminalBandPassImpulseWidths[12] = 2.67438;
			this._norminalBandPassImpulseWidths[13] = 2.77696;
			this._norminalBandPassImpulseWidths[14] = 2.8744;
			this._norminalBandPassImpulseWidths[15] = 2.97016;
			this._norminalBandPassImpulseWidths[16] = 3.06298;
			this._norminalBandPassImpulseWidths[17] = 3.1531;
			this._norminalBandPassImpulseWidths[18] = 3.24075;
			this._norminalBandPassImpulseWidths[19] = 3.32612;
			this._norminalBandPassImpulseWidths[20] = 3.40937;
			this._norminalBandPassImpulseWidths[21] = 3.49065;
			this._norminalBandPassImpulseWidths[22] = 3.57009;
			this._norminalBandPassImpulseWidths[23] = 3.64781;
			this._norminalBandPassImpulseWidths[24] = 3.72393;
			this._norminalBandPassImpulseWidths[25] = 3.79853;
			this._norminalBandPassImpulseWidths[26] = 3.87169;
			this._norminalBandPassImpulseWidths[27] = 3.94351;
			this._norminalBandPassImpulseWidths[28] = 4.01405;
			this._norminalBandPassImpulseWidths[29] = 4.08337;
			this._norminalBandPassImpulseWidths[30] = 4.15154;
		}

		// Token: 0x0400045B RID: 1115
		private const int int_0 = 31;
	}
}
