using System;
using System.Linq;
using System.Runtime.InteropServices;

namespace AFR
{
	// Token: 0x020000A4 RID: 164
	[ComVisible(false)]
	public class TDWindow
	{
		// Token: 0x06000BBE RID: 3006 RVA: 0x000BE2BC File Offset: 0x000BC4BC
		public double CalculateStepRiseTimeFromCoefficient(double coeff)
		{
			short num = (short)1892810752;
			switch (num)
			{
			default:
			{
				num = (short)1681033636;
				short num2 = num;
				num = (short)1849461156;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
				{
					num = (short)1468268544;
					if (num == 0)
					{
					}
					num = (short)185925635;
					int num3 = (int)((IntPtr)num);
					double num5;
					for (;;)
					{
						num = (short)659161088;
						switch (num3)
						{
						case 0:
							goto IL_26E;
						case 1:
						{
							int num4;
							if (num4 != -1)
							{
								num = (short)1067974660;
								num3 = (int)((IntPtr)num);
								continue;
							}
							num = (short)1934491658;
							num3 = (int)((IntPtr)num);
							continue;
						}
						case 2:
						case 6:
						case 7:
						case 8:
							goto IL_25B;
						case 4:
						{
							int num4;
							num5 = this._norminalStepRiseTimes[num4];
							num = (short)591134728;
							num3 = (int)((IntPtr)num);
							continue;
						}
						case 5:
							num5 = this._norminalStepRiseTimes.Min();
							num = (short)854851591;
							num3 = (int)((IntPtr)num);
							continue;
						case 9:
							num5 = this._norminalStepRiseTimes.Max();
							num = (short)2090401798;
							num3 = (int)((IntPtr)num);
							continue;
						case 10:
							if (coeff > this._filterValues.Max())
							{
								num = (short)44761097;
								num3 = (int)((IntPtr)num);
								continue;
							}
							num = (short)1448345611;
							num3 = (int)((IntPtr)num);
							continue;
						case 11:
						{
							num = (short)1994719233;
							if (num == 0)
							{
							}
							if (coeff < this._filterValues.Min())
							{
								num = (short)1722023941;
								num3 = (int)((IntPtr)num);
								continue;
							}
							int num6 = UtilityGroup.FindLastIndexLessThan(this._filterValues, coeff);
							int num7 = UtilityGroup.FindFirstIndexGreaterThan(this._filterValues, coeff);
							num5 = UtilityGroup.InterpolateBetweenTwoPts(this._filterValues[num6], this._norminalStepRiseTimes[num6], this._filterValues[num7], this._norminalStepRiseTimes[num7], coeff);
							num = (short)946601986;
							num3 = (int)((IntPtr)num);
							continue;
						}
						}
						if (this._norminalStepRiseTimes.Length == 1)
						{
							num = (short)2106654720;
							num3 = (int)((IntPtr)num);
						}
						else
						{
							num5 = 0.0;
							int num4 = UtilityGroup.FindExactIndex(this._filterValues, coeff);
							num = (short)1689452545;
							num3 = (int)((IntPtr)num);
						}
					}
					IL_25B:
					return num5 * (1000.0 / this._bandWidth);
				}
				}
				IL_26E:
				return this._norminalStepRiseTimes[0] * (1000.0 / this._bandWidth);
			}
			}
		}

		// Token: 0x06000BBF RID: 3007 RVA: 0x000BE550 File Offset: 0x000BC750
		public double CalculateCoefficientFromStepRiseTime(double stepRiseTime)
		{
			short num = (short)2112618496;
			switch (num)
			{
			default:
			{
				num = (short)99745793;
				if (num == 0)
				{
				}
				num = (short)550109184;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					double result;
					int num3;
					double num4;
					switch (num2)
					{
					case 1:
						goto IL_197;
					case 2:
					case 8:
						return result;
					case 3:
						result = this._filterValues[num3];
						num = (short)2031288328;
						num2 = (int)((IntPtr)num);
						continue;
					case 4:
					{
						if (num4 <= this._norminalStepRiseTimes.Max())
						{
							goto IL_197;
						}
						num = (short)567083001;
						short num5 = num;
						num = (short)204341241;
						switch ((num5 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							num = (short)968556544;
							if (num == 0)
							{
							}
							num = (short)1576534022;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 5:
						goto IL_20C;
					case 6:
						num4 = this._norminalStepRiseTimes.Max();
						num = (short)2127429633;
						num2 = (int)((IntPtr)num);
						continue;
					case 7:
					{
						if (num3 != -1)
						{
							num = (short)1950679043;
							num2 = (int)((IntPtr)num);
							continue;
						}
						int num6 = UtilityGroup.FindLastIndexLessThan(this._norminalStepRiseTimes, num4);
						int num7 = UtilityGroup.FindFirstIndexGreaterThan(this._norminalStepRiseTimes, num4);
						result = UtilityGroup.InterpolateBetweenTwoPts(this._norminalStepRiseTimes[num6], this._filterValues[num6], this._norminalStepRiseTimes[num7], this._filterValues[num7], num4);
						num = (short)813891586;
						num2 = (int)((IntPtr)num);
						continue;
					}
					}
					if (this._norminalStepRiseTimes.Length == 1)
					{
						num = (short)2046099461;
						num2 = (int)((IntPtr)num);
						continue;
					}
					result = 0.0;
					num4 = stepRiseTime / (1000.0 / this._bandWidth);
					num = (short)135004164;
					num2 = (int)((IntPtr)num);
					continue;
					IL_197:
					num = (short)691273728;
					num3 = UtilityGroup.FindExactIndex(this._norminalStepRiseTimes, num4);
					num = (short)999161863;
					num2 = (int)((IntPtr)num);
				}
				IL_20C:
				return 0.0;
			}
			}
		}

		// Token: 0x06000BC0 RID: 3008 RVA: 0x000BE774 File Offset: 0x000BC974
		public bool VerifyAndUpdateStepRiseTime(ref double stepRiseTime)
		{
			short num = (short)1964263506;
			short num2 = num;
			num = (short)1525762130;
			double num3;
			bool result;
			int num4;
			switch ((num2 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_162:
				if (num3 <= this._norminalStepRiseTimes[this._norminalStepRiseTimes.Length - 1])
				{
					return result;
				}
				num = (short)1374158852;
				num4 = (int)((IntPtr)num);
				break;
			default:
				num = (short)624230400;
				if (num == 0)
				{
				}
				num = (short)970850304;
				goto IL_81;
			}
			for (;;)
			{
				IL_149:
				num = (short)1697251329;
				if (num != 0)
				{
				}
				switch (num4)
				{
				case 0:
				case 1:
					return result;
				case 2:
					if (num3 < this._norminalStepRiseTimes[0])
					{
						num = (short)507445253;
						num4 = (int)((IntPtr)num);
						continue;
					}
					num = (short)1391853571;
					num4 = (int)((IntPtr)num);
					continue;
				case 3:
					goto IL_162;
				case 4:
					num3 = this._norminalStepRiseTimes[this._norminalStepRiseTimes.Length - 1];
					stepRiseTime = num3 * (1000.0 / this._bandWidth);
					result = false;
					num = (short)2146893825;
					num4 = (int)((IntPtr)num);
					continue;
				case 5:
					num3 = this._norminalStepRiseTimes[0];
					stepRiseTime = num3 * (1000.0 / this._bandWidth);
					result = false;
					num = (short)1312555008;
					num4 = (int)((IntPtr)num);
					continue;
				}
				break;
			}
			IL_81:
			result = true;
			num3 = stepRiseTime / (1000.0 / this._bandWidth);
			num = (short)1742536706;
			num4 = (int)((IntPtr)num);
			goto IL_149;
		}

		// Token: 0x04000454 RID: 1108
		protected double[] _filterValues;

		// Token: 0x04000455 RID: 1109
		protected double[] _norminalStepRiseTimes;

		// Token: 0x04000456 RID: 1110
		protected double[] _norminalLowPassImpulseWidths;

		// Token: 0x04000457 RID: 1111
		protected double[] _norminalBandPassImpulseWidths;

		// Token: 0x04000458 RID: 1112
		protected double _bandWidth = 20.0;

		// Token: 0x04000459 RID: 1113
		protected bool _riseTime20_80;
	}
}
