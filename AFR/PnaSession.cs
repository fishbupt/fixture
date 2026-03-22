using System;
using System.Runtime.InteropServices;

namespace AFR
{
	// Token: 0x02000091 RID: 145
	[ComVisible(false)]
	public abstract class PnaSession
	{
		// Token: 0x17000348 RID: 840
		// (get) Token: 0x06000A36 RID: 2614
		public abstract string[] InstalledOptions { get; }

		// Token: 0x17000349 RID: 841
		// (get) Token: 0x06000A37 RID: 2615
		public abstract string IDN { get; }

		// Token: 0x1700034A RID: 842
		// (get) Token: 0x06000A38 RID: 2616
		public abstract string FirmwareRevision { get; }

		// Token: 0x06000A39 RID: 2617
		public abstract string GetSystDirectory(int typeNum);

		// Token: 0x06000A3A RID: 2618 RVA: 0x0009DE48 File Offset: 0x0009C048
		public bool IsPXI()
		{
			short num = (short)1810104320;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_1AC;
				case 1:
					return true;
				case 2:
					return true;
				case 3:
					return true;
				case 4:
				{
					string text;
					if (text.Contains("M9371A"))
					{
						num = (short)890109955;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)708509696;
					num = (short)1957036037;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 5:
				{
					string text;
					if (text.Contains("M9372A"))
					{
						num = (short)608174087;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)368640006;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 6:
				{
					num = (short)767872283;
					short num3 = num;
					num = (short)752012571;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
					{
						num = (short)2100559872;
						if (num == 0)
						{
						}
						string text;
						if (text.Contains("M9373A"))
						{
							num = (short)338755597;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1044905996;
						num2 = (int)((IntPtr)num);
						continue;
					}
					}
					break;
				}
				case 7:
					return true;
				case 8:
					return false;
				case 9:
				{
					string text;
					if (text.Contains("M9370A"))
					{
						num = (short)964100098;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				}
				case 10:
					return true;
				case 11:
				{
					string text;
					if (text.Contains("M9375A"))
					{
						num = (short)674496513;
						num2 = (int)((IntPtr)num);
						continue;
					}
					return false;
				}
				case 12:
				{
					num = (short)32768001;
					if (num == 0)
					{
					}
					string text;
					if (text.Contains("M9374A"))
					{
						num = (short)1934557194;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)1804337163;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 13:
					return true;
				default:
					goto IL_1AC;
				}
				num = (short)457703428;
				num2 = (int)((IntPtr)num);
				continue;
				IL_1AC:
				if (string.IsNullOrWhiteSpace(this.IDN))
				{
					num = (short)310378504;
					num2 = (int)((IntPtr)num);
				}
				else
				{
					string text = this.IDN.ToUpper();
					num = (short)689569801;
					num2 = (int)((IntPtr)num);
				}
			}
			return true;
		}

		// Token: 0x1700034B RID: 843
		// (get) Token: 0x06000A3B RID: 2619
		// (set) Token: 0x06000A3C RID: 2620
		public abstract bool DisplayAutomationErrors { get; set; }

		// Token: 0x1700034C RID: 844
		// (get) Token: 0x06000A3D RID: 2621
		// (set) Token: 0x06000A3E RID: 2622
		public abstract double SystemZ0 { get; set; }

		// Token: 0x1700034D RID: 845
		// (get) Token: 0x06000A3F RID: 2623
		public abstract int NumberOfPort { get; }

		// Token: 0x06000A40 RID: 2624
		public abstract int[] GetCalibratedPortsOfChannel(int chanNum);

		// Token: 0x06000A41 RID: 2625
		public abstract Tuple<int, int> GetDeviceInputOutputPortsOfAppChannel(int chanNum);

		// Token: 0x06000A42 RID: 2626
		public abstract double GetStartFrequency(int chanNum);

		// Token: 0x06000A43 RID: 2627
		public abstract double GetStopFrequency(int chanNum);

		// Token: 0x06000A44 RID: 2628
		public abstract int GetNumOfSweepPoints(int chanNum);

		// Token: 0x1700034E RID: 846
		// (get) Token: 0x06000A45 RID: 2629
		public abstract int ActiveChannel { get; }

		// Token: 0x06000A46 RID: 2630
		public abstract PnaChannel[] GetChannelsInformation();

		// Token: 0x06000A47 RID: 2631
		public abstract string GetChannelMeasurementClass(int chanNum);

		// Token: 0x06000A48 RID: 2632
		public abstract bool IsFrequencyOffsetModeON(int chanNum);

		// Token: 0x06000A49 RID: 2633
		public abstract bool IsStandardChannel(int chanNum);

		// Token: 0x06000A4A RID: 2634
		public abstract bool IsGainCompressionAppChannel(int chanNum);

		// Token: 0x06000A4B RID: 2635
		public abstract bool IsIMSpectrumAppChannel(int chanNum);

		// Token: 0x06000A4C RID: 2636
		public abstract bool IsSweptIMDAppChannel(int chanNum);

		// Token: 0x06000A4D RID: 2637
		public abstract bool IsNoiseFigureColdSourceAppChannel(int chanNum);

		// Token: 0x06000A4E RID: 2638
		public abstract bool IsMixerOrConverterAppChannel(int chanNum);

		// Token: 0x06000A4F RID: 2639
		public abstract void HoldAllChannels();

		// Token: 0x06000A50 RID: 2640
		public abstract void ResumeAllChannels();

		// Token: 0x06000A51 RID: 2641
		public abstract bool IsFixturingON(int chanNum);

		// Token: 0x06000A52 RID: 2642
		public abstract void SetFixturingON(int chanNum);

		// Token: 0x06000A53 RID: 2643
		public abstract void SetFixturingOFF(int chanNum);

		// Token: 0x06000A54 RID: 2644
		public abstract bool IsCalibrationON(int chanNum);

		// Token: 0x06000A55 RID: 2645
		public abstract PnaCalSet[] GetCalSets();

		// Token: 0x06000A56 RID: 2646
		public abstract PnaCalSet[] GetAppliedCalSets();

		// Token: 0x06000A57 RID: 2647
		public abstract PnaCalSet[] GetNotAppliedCalSets();

		// Token: 0x06000A58 RID: 2648
		public abstract void ApplyCalSet(int chanNum, string csName);

		// Token: 0x06000A59 RID: 2649
		public abstract Tuple<double[], c6> MeasureSingleEndedSParameter(int chanNum, int int_0);

		// Token: 0x06000A5A RID: 2650
		public abstract Tuple<double[], c6[]> MeasureSingleEndedSParameter(int chanNum, int int_0, int int_1);

		// Token: 0x06000A5B RID: 2651
		public abstract Tuple<double[], c6[]> MeasureBalancedSParameter(int chanNum, int p1positive, int p1negative);

		// Token: 0x06000A5C RID: 2652
		public abstract Tuple<double[], c6[]> MeasureBalancedSParameter(int chanNum, int p1positive, int p2positive, int p1negative, int p2negative);

		// Token: 0x06000A5D RID: 2653
		public abstract void DeembedChannelS2P(DeembedArgs args);

		// Token: 0x06000A5E RID: 2654
		public abstract void DeembedChannelS4P(DeembedArgs args);

		// Token: 0x06000A5F RID: 2655
		public abstract void UndoDeembedChannelS2P(DeembedArgs args);

		// Token: 0x06000A60 RID: 2656
		public abstract void UndoDeembedChannelS4P(DeembedArgs args);

		// Token: 0x06000A61 RID: 2657
		public abstract void DeembedCalSetS2P(DeembedArgs args);

		// Token: 0x06000A62 RID: 2658
		public abstract void RecallFile(string filePath);
	}
}
