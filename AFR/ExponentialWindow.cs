using System;
using System.Runtime.InteropServices;

namespace AFR
{
	// Token: 0x020000A5 RID: 165
	[ComVisible(false)]
	public class ExponentialWindow : TDWindow
	{
		// Token: 0x06000BC2 RID: 3010 RVA: 0x000BE8FC File Offset: 0x000BCAFC
		public ExponentialWindow(double bandWidth, bool riseTime20_80)
		{
			this._riseTime20_80 = riseTime20_80;
			this._bandWidth = bandWidth;
			this._filterValues = new double[13];
			this._norminalStepRiseTimes = new double[13];
			this._norminalLowPassImpulseWidths = new double[13];
			this._norminalBandPassImpulseWidths = new double[13];
			this.InitializeFilterValues();
		}

		// Token: 0x06000BC3 RID: 3011 RVA: 0x000BE958 File Offset: 0x000BCB58
		protected void InitializeFilterValues()
		{
			short num = (short)2038628352;
			for (;;)
			{
				this._filterValues[0] = 0.2;
				this._filterValues[1] = 0.25;
				this._filterValues[2] = 0.3;
				this._filterValues[3] = 0.35;
				this._filterValues[4] = 0.4;
				this._filterValues[5] = 0.45;
				this._filterValues[6] = 0.5;
				this._filterValues[7] = 0.55;
				this._filterValues[8] = 0.6;
				this._filterValues[9] = 0.65;
				this._filterValues[10] = 0.7;
				this._filterValues[11] = 0.75;
				this._filterValues[12] = 0.8;
				num = (short)2100822019;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
					case 2:
						goto IL_334;
					case 1:
						this._norminalStepRiseTimes[0] = 0.356;
						this._norminalStepRiseTimes[1] = 0.37;
						this._norminalStepRiseTimes[2] = 0.388;
						this._norminalStepRiseTimes[3] = 0.41;
						this._norminalStepRiseTimes[4] = 0.434;
						this._norminalStepRiseTimes[5] = 0.458;
						this._norminalStepRiseTimes[6] = 0.48;
						this._norminalStepRiseTimes[7] = 0.5;
						this._norminalStepRiseTimes[8] = 0.518;
						this._norminalStepRiseTimes[9] = 0.538;
						this._norminalStepRiseTimes[10] = 0.556;
						this._norminalStepRiseTimes[11] = 0.578;
						this._norminalStepRiseTimes[12] = 0.602;
						num = (short)1403191296;
						num2 = (int)((IntPtr)num);
						continue;
					case 3:
						if (this._riseTime20_80)
						{
							num = (short)1766850561;
							num2 = (int)((IntPtr)num);
							continue;
						}
						this._norminalStepRiseTimes[0] = 0.504;
						this._norminalStepRiseTimes[1] = 0.528;
						this._norminalStepRiseTimes[2] = 0.556;
						this._norminalStepRiseTimes[3] = 0.59;
						this._norminalStepRiseTimes[4] = 0.628;
						this._norminalStepRiseTimes[5] = 0.666;
						this._norminalStepRiseTimes[6] = 0.702;
						this._norminalStepRiseTimes[7] = 0.736;
						this._norminalStepRiseTimes[8] = 0.766;
						this._norminalStepRiseTimes[9] = 0.796;
						this._norminalStepRiseTimes[10] = 0.828;
						this._norminalStepRiseTimes[11] = 0.862;
						this._norminalStepRiseTimes[12] = 0.904;
						num = (short)432668673;
						if (num == 0)
						{
						}
						num = (short)1010434050;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				}
			}
			for (;;)
			{
				IL_334:
				num = (short)128270618;
				short num3 = num;
				num = (short)1238778138;
				switch ((num3 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_365;
				}
			}
			IL_365:
			num = (short)1303183360;
			if (num == 0)
			{
			}
			this._norminalLowPassImpulseWidths[0] = 0.636;
			this._norminalLowPassImpulseWidths[1] = 0.648;
			this._norminalLowPassImpulseWidths[2] = 0.664;
			this._norminalLowPassImpulseWidths[3] = 0.682;
			this._norminalLowPassImpulseWidths[4] = 0.704;
			this._norminalLowPassImpulseWidths[5] = 0.726;
			this._norminalLowPassImpulseWidths[6] = 0.748;
			this._norminalLowPassImpulseWidths[7] = 0.77;
			this._norminalLowPassImpulseWidths[8] = 0.786;
			this._norminalLowPassImpulseWidths[9] = 0.806;
			this._norminalLowPassImpulseWidths[10] = 0.826;
			this._norminalLowPassImpulseWidths[11] = 0.848;
			this._norminalLowPassImpulseWidths[12] = 0.878;
			this._norminalBandPassImpulseWidths[0] = 1.272;
			this._norminalBandPassImpulseWidths[1] = 1.298;
			this._norminalBandPassImpulseWidths[2] = 1.328;
			this._norminalBandPassImpulseWidths[3] = 1.366;
			this._norminalBandPassImpulseWidths[4] = 1.408;
			this._norminalBandPassImpulseWidths[5] = 1.452;
			this._norminalBandPassImpulseWidths[6] = 1.496;
			this._norminalBandPassImpulseWidths[7] = 1.536;
			this._norminalBandPassImpulseWidths[8] = 1.574;
			this._norminalBandPassImpulseWidths[9] = 1.612;
			this._norminalBandPassImpulseWidths[10] = 1.652;
			this._norminalBandPassImpulseWidths[11] = 1.698;
			this._norminalBandPassImpulseWidths[12] = 1.756;
		}

		// Token: 0x0400045A RID: 1114
		private const int int_0 = 13;
	}
}
