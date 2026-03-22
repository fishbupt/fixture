using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using AFR.Data;
using AgilentPNA835x;
using Microsoft.CSharp.RuntimeBinder;

namespace AFR
{
	// Token: 0x02000092 RID: 146
	[ComVisible(false)]
	public class PnaCom : PnaSession
	{
		// Token: 0x1700034F RID: 847
		// (get) Token: 0x06000A64 RID: 2660 RVA: 0x0009E090 File Offset: 0x0009C290
		public override string[] InstalledOptions
		{
			get
			{
				short num = (short)1928285538;
				short num2 = num;
				num = (short)453004642;
				switch (num2 == num)
				{
				default:
					num = (short)388104192;
					num = (short)1039335425;
					if (num == 0)
					{
					}
					num = (short)1913126912;
					if (num == 0)
					{
					}
					return this.thePna.Options.Split(new char[]
					{
						','
					}, StringSplitOptions.RemoveEmptyEntries);
				}
			}
		}

		// Token: 0x17000350 RID: 848
		// (get) Token: 0x06000A65 RID: 2661 RVA: 0x0009E118 File Offset: 0x0009C318
		public override string IDN
		{
			get
			{
				short num = (short)959834487;
				short num2 = num;
				num = (short)584968567;
				switch (num2 == num)
				{
				default:
					num = (short)1644298240;
					num = (short)164823041;
					if (num == 0)
					{
					}
					num = (short)246939648;
					if (num == 0)
					{
					}
					return this.thePna.IDString;
				}
			}
		}

		// Token: 0x17000351 RID: 849
		// (get) Token: 0x06000A66 RID: 2662 RVA: 0x0009E18C File Offset: 0x0009C38C
		public override string FirmwareRevision
		{
			get
			{
				short num = (short)508362752;
				num = (short)388300801;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					num = (short)1058865153;
					if (num != 0)
					{
					}
					switch (num2)
					{
					case 0:
					{
						num = (short)1512540968;
						short num3 = num;
						num = (short)405769000;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
						{
							num = (short)630390784;
							if (num == 0)
							{
							}
							string[] array = this.thePna.IDString.Split(new char[]
							{
								','
							}, StringSplitOptions.RemoveEmptyEntries);
							this.string_0 = array[3].Trim();
							num = (short)1905590274;
							num2 = (int)((IntPtr)num);
							continue;
						}
						}
						break;
					}
					case 1:
						goto IL_B6;
					case 2:
						goto IL_ED;
					default:
						goto IL_B6;
					}
					IL_C3:
					num = (short)478347264;
					num2 = (int)((IntPtr)num);
					continue;
					IL_B6:
					if (string.IsNullOrWhiteSpace(this.string_0))
					{
						goto IL_C3;
					}
					break;
				}
				IL_ED:
				return this.string_0;
			}
		}

		// Token: 0x06000A67 RID: 2663 RVA: 0x0009E28C File Offset: 0x0009C48C
		private bool method_0(string string_2)
		{
			short num = (short)899350528;
			switch (num)
			{
			}
			for (;;)
			{
				string[] array = this.FirmwareRevision.Trim().TrimStart(new char[]
				{
					'A',
					'a',
					'Z',
					'z',
					'.'
				}).Split(new char[]
				{
					'.'
				}, StringSplitOptions.RemoveEmptyEntries);
				string[] array2 = string_2.Trim().TrimStart(new char[]
				{
					'A',
					'a',
					'Z',
					'z',
					'.'
				}).Split(new char[]
				{
					'.'
				}, StringSplitOptions.RemoveEmptyEntries);
				int num2 = 0;
				num = (short)1580728324;
				int num3 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num3)
					{
					case 0:
						return true;
					case 1:
						return true;
					case 2:
						if (num2 + 1 < array2.Length)
						{
							num = (short)486146056;
							num3 = (int)((IntPtr)num);
							continue;
						}
						return true;
					case 3:
					{
						int num4;
						int num5;
						if (num4 > num5)
						{
							num = (short)495190016;
							num3 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1052049415;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 4:
					case 6:
						num = (short)1763901445;
						num3 = (int)((IntPtr)num);
						continue;
					case 5:
					{
						if (num2 >= array.Length)
						{
							num = (short)918224897;
							if (num == 0)
							{
							}
							num = (short)1097007105;
							num3 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1745330572;
						short num6 = num;
						num = (short)44212620;
						switch ((num6 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							return false;
						default:
						{
							num = (short)2087649280;
							if (num == 0)
							{
							}
							int num4 = Convert.ToInt32(array[num2]);
							int num5 = Convert.ToInt32(array2[num2]);
							num = (short)1913126915;
							num3 = (int)((IntPtr)num);
							continue;
						}
						}
						break;
					}
					case 7:
					{
						num = (short)1242038272;
						int num4;
						int num5;
						if (num4 < num5)
						{
							num = (short)28901385;
							num3 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1593704450;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 8:
						num2++;
						num = (short)838074374;
						num3 = (int)((IntPtr)num);
						continue;
					case 9:
						return false;
					}
					break;
				}
			}
			return true;
		}

		// Token: 0x06000A68 RID: 2664 RVA: 0x0009E4B8 File Offset: 0x0009C6B8
		public override string GetSystDirectory(int typeNum)
		{
			short num = (short)1999044612;
			int num2 = (int)((IntPtr)num);
			string scpi_Command;
			for (;;)
			{
				num = (short)861077504;
				switch (num2)
				{
				case 0:
				case 3:
				case 8:
					break;
				case 1:
					goto IL_199;
				case 2:
					num = (short)845611013;
					num2 = (int)((IntPtr)num);
					continue;
				case 4:
					goto IL_7A;
				case 5:
					goto IL_1EE;
				case 6:
					if (this.thePna == null)
					{
						num = (short)568000519;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)2003959809;
					num2 = (int)((IntPtr)num);
					continue;
				case 7:
					goto IL_1F4;
				case 9:
				{
					num = (short)1041484764;
					short num3 = num;
					num = (short)286247900;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_7A;
					default:
						num = (short)64487424;
						if (num == 0)
						{
						}
						break;
					}
					break;
				}
				default:
					goto IL_7A;
				}
				string str;
				scpi_Command = "SYST:CONF:DIR? " + str;
				num = (short)581894150;
				num2 = (int)((IntPtr)num);
				continue;
				IL_7A:
				switch (typeNum)
				{
				case 0:
					num = (short)1999831041;
					if (num == 0)
					{
					}
					str = "STAT";
					num = (short)250937352;
					num2 = (int)((IntPtr)num);
					break;
				case 1:
					str = "APPL";
					num = (short)336265216;
					num2 = (int)((IntPtr)num);
					break;
				case 2:
					str = "SUPP";
					num = (short)1108410377;
					num2 = (int)((IntPtr)num);
					break;
				case 3:
					str = "GSUP";
					num = (short)1773338627;
					num2 = (int)((IntPtr)num);
					break;
				default:
					num = (short)730005506;
					num2 = (int)((IntPtr)num);
					break;
				}
			}
			IL_199:
			string result;
			try
			{
				result = this.thePna.ScpiStringParser.Parse(scpi_Command).Trim().TrimStart(new char[]
				{
					'"'
				}).TrimEnd(new char[]
				{
					'\n'
				}).TrimEnd(new char[]
				{
					'"'
				});
			}
			catch
			{
				result = string.Empty;
			}
			return result;
			IL_1EE:
			return string.Empty;
			IL_1F4:
			return string.Empty;
		}

		// Token: 0x17000352 RID: 850
		// (get) Token: 0x06000A69 RID: 2665 RVA: 0x0009E6D0 File Offset: 0x0009C8D0
		// (set) Token: 0x06000A6A RID: 2666 RVA: 0x0009E744 File Offset: 0x0009C944
		public override bool DisplayAutomationErrors
		{
			get
			{
				short num = (short)2037593028;
				short num2 = num;
				num = (short)588067780;
				switch (num2 == num)
				{
				default:
					num = (short)549060608;
					num = (short)517144577;
					if (num == 0)
					{
					}
					num = (short)1373175808;
					if (num == 0)
					{
					}
					return this.thePna.DisplayAutomationErrors;
				}
			}
			set
			{
				short num = (short)971934054;
				short num2 = num;
				num = (short)8489318;
				switch (num2 == num)
				{
				default:
					num = (short)947060736;
					num = (short)103022592;
					if (num == 0)
					{
					}
					num = (short)173932545;
					if (num == 0)
					{
					}
					this.thePna.DisplayAutomationErrors = value;
					return;
				}
			}
		}

		// Token: 0x17000353 RID: 851
		// (get) Token: 0x06000A6B RID: 2667 RVA: 0x0009E7BC File Offset: 0x0009C9BC
		// (set) Token: 0x06000A6C RID: 2668 RVA: 0x0009E830 File Offset: 0x0009CA30
		public override double SystemZ0
		{
			get
			{
				short num = (short)704252391;
				short num2 = num;
				num = (short)933824999;
				switch (num2 == num)
				{
				default:
					num = (short)1811349504;
					num = (short)1495990273;
					if (num == 0)
					{
					}
					num = (short)1408696320;
					if (num == 0)
					{
					}
					return this.thePna.SystemImpedanceZ0;
				}
			}
			set
			{
				short num = (short)1077346305;
				if (num == 0)
				{
				}
				num = (short)573460677;
				short num2 = num;
				num = (short)1342197957;
				switch (num2 == num)
				{
				default:
					num = (short)1997471744;
					break;
				case true:
					break;
				}
				num = (short)1888813056;
				if (num == 0)
				{
				}
				this.thePna.SystemImpedanceZ0 = value;
			}
		}

		// Token: 0x17000354 RID: 852
		// (get) Token: 0x06000A6D RID: 2669 RVA: 0x0009E8A8 File Offset: 0x0009CAA8
		public override int NumberOfPort
		{
			get
			{
				short num = (short)910398472;
				short num2 = num;
				num = (short)1040290824;
				switch (num2 == num)
				{
				default:
					num = (short)536084480;
					num = (short)1092812801;
					if (num == 0)
					{
					}
					num = (short)655032320;
					if (num == 0)
					{
					}
					return this.thePna.NumberOfPorts;
				}
			}
		}

		// Token: 0x06000A6E RID: 2670 RVA: 0x0009E91C File Offset: 0x0009CB1C
		public override int[] GetCalibratedPortsOfChannel(int chanNum)
		{
			short num = (short)1070017291;
			short num2 = num;
			num = (short)974269195;
			int num3;
			switch ((num2 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_A9:
				num = (short)2016018432;
				num3 = (int)((IntPtr)num);
				break;
			default:
				num = (short)977469440;
				if (num != 0)
				{
					goto IL_8E;
				}
				goto IL_8E;
			}
			IChannel16 channel;
			for (;;)
			{
				IL_44:
				switch (num3)
				{
				case 0:
					goto IL_BC;
				case 1:
					if (!this.IsCalibrationON(chanNum))
					{
						num = (short)966459395;
						num3 = (int)((IntPtr)num);
						continue;
					}
					goto IL_EC;
				case 2:
					if (channel != null)
					{
						num = (short)1160970241;
						num3 = (int)((IntPtr)num);
						continue;
					}
					goto IL_A9;
				case 3:
					goto IL_FB;
				}
				break;
			}
			goto IL_8E;
			IL_BC:
			num = (short)436928513;
			if (num == 0)
			{
			}
			num = (short)1000472576;
			throw new Exception(string.Format("Channel {0} does not exist.", chanNum));
			IL_EC:
			ICalSet calSet = channel.CalSet;
			return this.method_2(calSet);
			IL_FB:
			return new int[0];
			IL_8E:
			channel = this.method_1(chanNum);
			num = (short)1235746818;
			num3 = (int)((IntPtr)num);
			goto IL_44;
		}

		// Token: 0x06000A6F RID: 2671 RVA: 0x0009EA2C File Offset: 0x0009CC2C
		public override Tuple<int, int> GetDeviceInputOutputPortsOfAppChannel(int chanNum)
		{
			short num;
			int num3;
			int num4;
			for (;;)
			{
				IChannel16 channel = this.method_1(chanNum);
				num = (short)1219297284;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (channel.CustomChannelConfiguration is INoiseFigure6)
						{
							num = (short)2015756305;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)2142896138;
						num2 = (int)((IntPtr)num);
						continue;
					case 1:
						goto IL_2C1;
					case 2:
					case 12:
					case 14:
					case 16:
						goto IL_34;
					case 3:
						if (channel.CustomChannelConfiguration is IGainCompression)
						{
							num = (short)451608589;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1127677952;
						num2 = (int)((IntPtr)num);
						continue;
					case 4:
						if (channel == null)
						{
							num = (short)1148780545;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num3 = -1;
						num4 = -1;
						num = (short)365297667;
						num2 = (int)((IntPtr)num);
						continue;
					case 5:
					{
						IIMSpectrum iimspectrum = channel.CustomChannelConfiguration as IIMSpectrum;
						num3 = iimspectrum.DeviceInputPort;
						num4 = iimspectrum.DeviceOutputPort;
						num = (short)403898380;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 6:
					{
						ISweptIMD sweptIMD = channel.CustomChannelConfiguration as ISweptIMD;
						num3 = sweptIMD.DeviceInputPort;
						num4 = sweptIMD.DeviceOutputPort;
						num = (short)1986986000;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 7:
						num = (short)135725071;
						num2 = (int)((IntPtr)num);
						continue;
					case 8:
					{
						num = (short)1945270354;
						short num5 = num;
						num = (short)1120827474;
						switch ((num5 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_D6;
						case 1:
							goto IL_2E0;
						}
						goto Block_4;
					}
					case 9:
						if (num3 >= 0)
						{
							num = (short)710279175;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_2F1;
					case 10:
						if (channel.CustomChannelConfiguration is ISweptIMD)
						{
							goto IL_D6;
						}
						num = (short)716177419;
						num2 = (int)((IntPtr)num);
						continue;
					case 11:
						if (channel.CustomChannelConfiguration is IIMSpectrum)
						{
							num = (short)1907097605;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_34;
					case 13:
					{
						num = (short)154664961;
						if (num == 0)
						{
						}
						IGainCompression gainCompression = channel.CustomChannelConfiguration as IGainCompression;
						num3 = gainCompression.DeviceInputPort;
						num4 = gainCompression.DeviceOutputPort;
						num = (short)1819279374;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 15:
						if (num4 < 0)
						{
							num = (short)1597636616;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_307;
					case 17:
					{
						INoiseFigure6 noiseFigure = channel.CustomChannelConfiguration as INoiseFigure6;
						num3 = noiseFigure.DeviceInputPort;
						num4 = noiseFigure.DeviceOutputPort;
						num = (short)529465346;
						num2 = (int)((IntPtr)num);
						continue;
					}
					}
					break;
					IL_34:
					num = (short)1712783369;
					num2 = (int)((IntPtr)num);
					continue;
					IL_D6:
					num = (short)1554907142;
					num2 = (int)((IntPtr)num);
				}
			}
			Block_4:
			num = (short)1808334848;
			goto IL_2E0;
			IL_2C1:
			throw new Exception(string.Format("Channel {0} does not exist.", chanNum));
			IL_2E0:
			num = (short)565051392;
			if (num == 0)
			{
			}
			IL_2F1:
			throw new Exception(string.Format("Can NOT get device input/output ports of application channel {0}", chanNum));
			IL_307:
			return new Tuple<int, int>(num3, num4);
		}

		// Token: 0x06000A70 RID: 2672 RVA: 0x0009ED48 File Offset: 0x0009CF48
		public override double GetStartFrequency(int chanNum)
		{
			short num = (short)1607144716;
			short num2 = num;
			num = (short)815928588;
			switch (num2 == num)
			{
			default:
			{
				num = (short)1667432448;
				num = (short)1379467264;
				if (num == 0)
				{
				}
				num = (short)82771969;
				if (num == 0)
				{
				}
				IChannel16 channel = this.method_1(chanNum);
				if (channel == null)
				{
					throw new Exception("Channel {0} does NOT exist.");
				}
				return channel.StartFrequency;
			}
			}
		}

		// Token: 0x06000A71 RID: 2673 RVA: 0x0009EDCC File Offset: 0x0009CFCC
		public override double GetStopFrequency(int chanNum)
		{
			short num = (short)206503937;
			if (num == 0)
			{
			}
			num = (short)1890221300;
			short num2 = num;
			num = (short)786922740;
			switch (num2 == num)
			{
			default:
				num = (short)1422393344;
				break;
			case true:
				break;
			}
			num = (short)1524891648;
			if (num == 0)
			{
			}
			IChannel16 channel = this.method_1(chanNum);
			if (channel == null)
			{
				throw new Exception("Channel {0} does NOT exist.");
			}
			return channel.StopFrequency;
		}

		// Token: 0x06000A72 RID: 2674 RVA: 0x0009EE50 File Offset: 0x0009D050
		public override int GetNumOfSweepPoints(int chanNum)
		{
			short num = (short)1638006785;
			if (num == 0)
			{
			}
			num = (short)387974440;
			short num2 = num;
			num = (short)1667171624;
			switch (num2 == num)
			{
			default:
				num = (short)858914816;
				break;
			case true:
				break;
			}
			num = (short)872677376;
			if (num == 0)
			{
			}
			IChannel16 channel = this.method_1(chanNum);
			if (channel == null)
			{
				throw new Exception("Channel {0} does NOT exist.");
			}
			return channel.NumberOfPoints;
		}

		// Token: 0x17000355 RID: 853
		// (get) Token: 0x06000A73 RID: 2675 RVA: 0x0009EED4 File Offset: 0x0009D0D4
		public override int ActiveChannel
		{
			get
			{
				short num = (short)1471979562;
				short num2 = num;
				num = (short)760782890;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
				{
					num = (short)88473600;
					if (num == 0)
					{
					}
					num = (short)1149108226;
					int num3 = (int)((IntPtr)num);
					IChannel activeChannel;
					for (;;)
					{
						switch (num3)
						{
						case 0:
							goto IL_DF;
						case 1:
							if (activeChannel == null)
							{
								num = (short)187105283;
								num3 = (int)((IntPtr)num);
								continue;
							}
							goto IL_C5;
						case 3:
							goto IL_CC;
						}
						if (this.thePna.Channels.Count == 0)
						{
							num = (short)432340992;
							num3 = (int)((IntPtr)num);
						}
						else
						{
							activeChannel = this.thePna.ActiveChannel;
							num = (short)85590017;
							num3 = (int)((IntPtr)num);
						}
					}
					IL_C5:
					return activeChannel.channelNumber;
					IL_CC:
					num = (short)1863647233;
					if (num == 0)
					{
					}
					return -1;
				}
				}
				IL_DF:
				num = (short)1753350144;
				return -1;
			}
		}

		// Token: 0x06000A74 RID: 2676 RVA: 0x0009EFCC File Offset: 0x0009D1CC
		private IChannel16 method_1(int int_1)
		{
			short num = (short)1992294400;
			switch (num)
			{
			}
			IChannel channel;
			for (;;)
			{
				IChannels channels = this.thePna.Channels;
				int count = channels.Count;
				int num2 = 1;
				num = (short)834928642;
				int num3 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num3)
					{
					case 0:
						if (channel.channelNumber == int_1)
						{
							num = (short)1902968833;
							num3 = (int)((IntPtr)num);
							continue;
						}
						num2++;
						num = (short)1333788676;
						num3 = (int)((IntPtr)num);
						continue;
					case 1:
						goto IL_148;
					case 2:
						goto IL_63;
					case 3:
						num = (short)9371648;
						if (num2 > count)
						{
							num = (short)1908604929;
							if (num == 0)
							{
							}
							num = (short)1910439941;
							num3 = (int)((IntPtr)num);
							continue;
						}
						channel = channels.Item(num2);
						num = (short)363593728;
						num3 = (int)((IntPtr)num);
						continue;
					case 4:
					{
						num = (short)638125660;
						short num4 = num;
						num = (short)869664348;
						switch ((num4 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_63;
						default:
							num = (short)47775744;
							if (num == 0)
							{
								goto IL_63;
							}
							goto IL_63;
						}
						break;
					}
					case 5:
						goto IL_14F;
					}
					break;
					IL_63:
					num = (short)520355843;
					num3 = (int)((IntPtr)num);
				}
			}
			IL_148:
			return PnaCom.PnaIChannel16(channel);
			IL_14F:
			return null;
		}

		// Token: 0x06000A75 RID: 2677 RVA: 0x0009F12C File Offset: 0x0009D32C
		public override PnaChannel[] GetChannelsInformation()
		{
			short num = (short)379839312;
			short num2 = num;
			num = (short)1514005328;
			int num3;
			switch ((num2 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_121:
				num = (short)401408000;
				num3 = (int)((IntPtr)num);
				break;
			default:
				num = (short)378863616;
				if (num == 0)
				{
				}
				num = (short)1711800320;
				switch (num)
				{
				case 0:
					goto IL_EE;
				default:
					goto IL_EE;
				}
				break;
			}
			int num4;
			int count;
			IChannels channels;
			List<PnaChannel> list;
			for (;;)
			{
				IL_63:
				switch (num3)
				{
				case 0:
				{
					if (num4 > count)
					{
						num = (short)88604673;
						num3 = (int)((IntPtr)num);
						continue;
					}
					IChannel16 channel = PnaCom.PnaIChannel16(channels.Item(num4));
					list.Add(new PnaChannel
					{
						ChanNum = channel.channelNumber,
						MeasurementClass = channel.MeasurementClass
					});
					num4++;
					num = (short)1961099267;
					num3 = (int)((IntPtr)num);
					continue;
				}
				case 1:
					goto IL_138;
				case 2:
				case 3:
					goto IL_121;
				}
				break;
			}
			goto IL_EE;
			IL_138:
			num = (short)593231872;
			num = (short)72548353;
			if (num == 0)
			{
			}
			return list.ToArray();
			IL_EE:
			channels = this.thePna.Channels;
			count = channels.Count;
			list = new List<PnaChannel>(count);
			num4 = 1;
			num = (short)1315307522;
			num3 = (int)((IntPtr)num);
			goto IL_63;
		}

		// Token: 0x06000A76 RID: 2678 RVA: 0x0009F294 File Offset: 0x0009D494
		public override string GetChannelMeasurementClass(int chanNum)
		{
			IChannel16 channel = this.method_1(chanNum);
			if (channel == null)
			{
				short num = (short)1649107498;
				short num2 = num;
				num = (short)130638378;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					num = (short)425852928;
					num = (short)1508114432;
					if (num == 0)
					{
					}
					break;
				}
				num = (short)1190068225;
				if (num == 0)
				{
				}
				return string.Empty;
			}
			return channel.MeasurementClass;
		}

		// Token: 0x06000A77 RID: 2679 RVA: 0x0009F314 File Offset: 0x0009D514
		public override bool IsFrequencyOffsetModeON(int chanNum)
		{
			short num = (short)173032774;
			short num2 = num;
			num = (short)136070470;
			switch ((num2 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
			{
				num = (short)1306722304;
				if (num == 0)
				{
				}
				IChannel16 channel = this.method_1(chanNum);
				if (channel != null)
				{
					num = (short)450232321;
					if (num == 0)
					{
					}
					num = (short)530186240;
					return channel.FOM.State;
				}
				break;
			}
			}
			return false;
		}

		// Token: 0x06000A78 RID: 2680 RVA: 0x0009F398 File Offset: 0x0009D598
		public override bool IsStandardChannel(int chanNum)
		{
			short num = (short)523042817;
			if (num == 0)
			{
			}
			num = (short)1866623085;
			short num2 = num;
			num = (short)404777069;
			switch ((num2 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				num = (short)1624637440;
				if (num == 0)
				{
				}
				if (!this.GetChannelMeasurementClass(chanNum).ToLower().Contains("standard"))
				{
					num = (short)1721565184;
					return false;
				}
				break;
			}
			return true;
		}

		// Token: 0x06000A79 RID: 2681 RVA: 0x0009F41C File Offset: 0x0009D61C
		public override bool IsGainCompressionAppChannel(int chanNum)
		{
			for (;;)
			{
				string text = this.GetChannelMeasurementClass(chanNum).ToLower();
				short num = (short)1435041792;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					num = (short)1756025056;
					short num3 = num;
					num = (short)1093193952;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					case 1:
						goto IL_1C;
					default:
						goto IL_1C;
					}
					IL_06:
					num = (short)690487297;
					num2 = (int)((IntPtr)num);
					continue;
					IL_1C:
					num = (short)1348206592;
					if (num == 0)
					{
					}
					num = (short)447741953;
					if (num == 0)
					{
					}
					switch (num2)
					{
					case 0:
						if (text.Contains("gain"))
						{
							num = (short)2025979906;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return false;
					case 1:
						num = (short)1912012800;
						if (text.Contains("compression"))
						{
							num = (short)435814403;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return false;
					case 2:
						goto IL_06;
					case 3:
						return true;
					}
					break;
				}
			}
			return false;
		}

		// Token: 0x06000A7A RID: 2682 RVA: 0x0009F528 File Offset: 0x0009D728
		public override bool IsIMSpectrumAppChannel(int chanNum)
		{
			for (;;)
			{
				string text = this.GetChannelMeasurementClass(chanNum).ToLower();
				short num = (short)1365639168;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					num = (short)361486346;
					short num3 = num;
					num = (short)1197987850;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					case 1:
						goto IL_1C;
					default:
						goto IL_1C;
					}
					IL_06:
					num = (short)1926561793;
					num2 = (int)((IntPtr)num);
					continue;
					IL_1C:
					num = (short)486866945;
					if (num == 0)
					{
					}
					num = (short)1937768448;
					if (num == 0)
					{
					}
					switch (num2)
					{
					case 0:
						if (text.Contains("im"))
						{
							num = (short)227999746;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return false;
					case 1:
						num = (short)791412736;
						if (text.Contains("spectrum"))
						{
							num = (short)1272053763;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return false;
					case 2:
						goto IL_06;
					case 3:
						return true;
					}
					break;
				}
			}
			return false;
		}

		// Token: 0x06000A7B RID: 2683 RVA: 0x0009F634 File Offset: 0x0009D834
		public override bool IsSweptIMDAppChannel(int chanNum)
		{
			short num = (short)1125386318;
			short num2 = num;
			num = (short)1882392654;
			string text;
			switch ((num2 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				num = (short)1863057409;
				if (num == 0)
				{
				}
				num = (short)1156841472;
				if (num == 0)
				{
				}
				text = this.GetChannelMeasurementClass(chanNum).ToLower();
				if (!text.Contains("swept"))
				{
					num = (short)109510656;
					return true;
				}
				break;
			}
			text.Contains("imd");
			return true;
		}

		// Token: 0x06000A7C RID: 2684 RVA: 0x0009F6C8 File Offset: 0x0009D8C8
		public override bool IsNoiseFigureColdSourceAppChannel(int chanNum)
		{
			short num = (short)1164115969;
			if (num != 0)
			{
			}
			string text;
			for (;;)
			{
				text = this.GetChannelMeasurementClass(chanNum).ToLower();
				num = (short)1810956289;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (text.Contains("cold"))
						{
							num = (short)436404224;
							num = (short)1871708164;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return true;
					case 1:
						if (text.Contains("noise"))
						{
							num = (short)215613442;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return true;
					case 2:
						num = (short)37355525;
						num2 = (int)((IntPtr)num);
						continue;
					case 3:
						num = (short)108986368;
						num2 = (int)((IntPtr)num);
						continue;
					case 4:
						goto IL_12C;
					case 5:
					{
						num = (short)1691446110;
						short num3 = num;
						num = (short)1918790494;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							return true;
						default:
							num = (short)2059141120;
							if (num == 0)
							{
							}
							if (text.Contains("figure"))
							{
								num = (short)50003971;
								num2 = (int)((IntPtr)num);
								continue;
							}
							return true;
						}
						break;
					}
					}
					break;
				}
			}
			IL_12C:
			text.Contains("source");
			return true;
		}

		// Token: 0x06000A7D RID: 2685 RVA: 0x0009F810 File Offset: 0x0009DA10
		public override bool IsMixerOrConverterAppChannel(int chanNum)
		{
			short num = (short)1588199425;
			if (num == 0)
			{
			}
			num = (short)1347212686;
			short num2 = num;
			num = (short)1655952782;
			switch ((num2 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				num = (short)988348416;
				if (num == 0)
				{
				}
				if (!this.GetChannelMeasurementClass(chanNum).ToLower().Contains("converter"))
				{
					num = (short)558366720;
					return false;
				}
				break;
			}
			return true;
		}

		// Token: 0x06000A7E RID: 2686 RVA: 0x0009F894 File Offset: 0x0009DA94
		public override void HoldAllChannels()
		{
			short num = (short)6931003;
			short num2 = num;
			num = (short)1507050043;
			switch ((num2 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				num = (short)1350172673;
				if (num == 0)
				{
				}
				num = (short)985137152;
				if (num == 0)
				{
				}
				this.ichannels2_0 = PnaCom.PnaIChannels2(this.thePna.Channels);
				if (this.ichannels2_0 != null)
				{
					num = (short)1987313664;
					this.ichannels2_0.Hold();
					return;
				}
				break;
			}
		}

		// Token: 0x06000A7F RID: 2687 RVA: 0x0009F928 File Offset: 0x0009DB28
		public override void ResumeAllChannels()
		{
			short num;
			for (;;)
			{
				IL_00:
				num = (short)1984757760;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					num = (short)377421825;
					if (num != 0)
					{
					}
					switch (num2)
					{
					default:
					{
						if (this.ichannels2_0 == null)
						{
							return;
						}
						num = (short)2015455942;
						short num3 = num;
						num = (short)1137666758;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00;
						default:
							num = (short)742457344;
							if (num == 0)
							{
							}
							num = (short)2036727809;
							num2 = (int)((IntPtr)num);
							break;
						}
						break;
					}
					case 1:
						this.ichannels2_0.Resume();
						this.ichannels2_0 = null;
						num = (short)1303511042;
						num2 = (int)((IntPtr)num);
						break;
					case 2:
						goto IL_C4;
					}
				}
			}
			IL_C4:
			num = (short)838205440;
		}

		// Token: 0x06000A80 RID: 2688 RVA: 0x0009FA04 File Offset: 0x0009DC04
		public override bool IsFixturingON(int chanNum)
		{
			short num = (short)545706525;
			short num2 = num;
			num = (short)1061081629;
			switch ((num2 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
			{
				num = (short)639565825;
				if (num == 0)
				{
				}
				num = (short)47710208;
				if (num == 0)
				{
				}
				IChannel16 channel = this.method_1(chanNum);
				if (channel != null)
				{
					num = (short)2125332480;
					return PnaCom.PnaIFixturing6(channel.Fixturing).FixturingState;
				}
				break;
			}
			}
			return false;
		}

		// Token: 0x06000A81 RID: 2689 RVA: 0x0009FA8C File Offset: 0x0009DC8C
		public override void SetFixturingON(int chanNum)
		{
			short num = (short)538138585;
			short num2 = num;
			num = (short)645355481;
			switch ((num2 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
			{
				num = (short)467992577;
				if (num == 0)
				{
				}
				num = (short)198639616;
				if (num == 0)
				{
				}
				IChannel16 channel = this.method_1(chanNum);
				if (channel != null)
				{
					num = (short)300220416;
					PnaCom.PnaIFixturing6(channel.Fixturing).FixturingState = true;
					return;
				}
				break;
			}
			}
		}

		// Token: 0x06000A82 RID: 2690 RVA: 0x0009FB14 File Offset: 0x0009DD14
		public override void SetFixturingOFF(int chanNum)
		{
			short num = (short)1262176313;
			short num2 = num;
			num = (short)1403406393;
			switch ((num2 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
			{
				num = (short)978190336;
				if (num == 0)
				{
				}
				IChannel16 channel = this.method_1(chanNum);
				if (channel != null)
				{
					num = (short)367525888;
					PnaCom.PnaIFixturing6(channel.Fixturing).FixturingState = false;
					return;
				}
				break;
			}
			}
			num = (short)1291780097;
			if (num == 0)
			{
			}
		}

		// Token: 0x06000A83 RID: 2691 RVA: 0x0009FB9C File Offset: 0x0009DD9C
		public override void ApplyCalSet(int chanNum, string csName)
		{
			short num = (short)243126467;
			short num2 = num;
			num = (short)24891587;
			switch ((num2 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
			{
				num = (short)1309278208;
				if (num == 0)
				{
				}
				IChannel16 channel = this.method_1(chanNum);
				if (channel != null)
				{
					num = (short)537198592;
					channel.SelectCalSet(csName, true);
					return;
				}
				num = (short)522846209;
				if (num != 0)
				{
				}
				break;
			}
			}
		}

		// Token: 0x06000A84 RID: 2692 RVA: 0x0009FC1C File Offset: 0x0009DE1C
		public override PnaCalSet[] GetCalSets()
		{
			short num = (short)1240334336;
			switch (num)
			{
			}
			List<PnaCalSet> list;
			for (;;)
			{
				list = new List<PnaCalSet>();
				ICalSets calSets = this.thePna.GetCalManager().CalSets;
				int num2 = 1;
				num = (short)725549056;
				int num3 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num3)
					{
					case 0:
						goto IL_FC;
					case 1:
						goto IL_1E5;
					case 2:
					{
						num = (short)1472724992;
						string name;
						if (!PnaCom.IsChannelCalRegiter(name))
						{
							num = (short)176947203;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_41;
					}
					case 3:
					{
						num = (short)2143628638;
						short num4 = num;
						num = (short)456404318;
						switch ((num4 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_45;
						default:
							num = (short)747634688;
							if (num == 0)
							{
							}
							num = (short)360579080;
							num3 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 4:
						num = (short)47448065;
						if (num == 0)
						{
							goto IL_FC;
						}
						goto IL_FC;
					case 5:
						goto IL_41;
					case 6:
					{
						string name;
						ICalSet4 calSet;
						list.Add(new PnaCalSet
						{
							Name = name,
							Ports = this.method_2(calSet)
						});
						num = (short)2113798149;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 7:
					{
						if (num2 > calSets.Count)
						{
							num = (short)446234625;
							num3 = (int)((IntPtr)num);
							continue;
						}
						ICalSet4 calSet = PnaCom.PnaICalSet4(calSets.Item(num2));
						string name = calSet.Name;
						num = (short)1693515778;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 8:
					{
						string name;
						if (!PnaCom.IsGlobalDeltaMatchCalSet(name))
						{
							num = (short)1308688390;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_41;
					}
					}
					break;
					IL_45:
					num = (short)1899036676;
					num3 = (int)((IntPtr)num);
					continue;
					IL_41:
					num2++;
					goto IL_45;
					IL_FC:
					num = (short)1805582343;
					num3 = (int)((IntPtr)num);
				}
			}
			IL_1E5:
			return list.ToArray();
		}

		// Token: 0x06000A85 RID: 2693 RVA: 0x0009FE14 File Offset: 0x0009E014
		public override PnaCalSet[] GetAppliedCalSets()
		{
			short num = (short)786169857;
			if (num == 0)
			{
			}
			num = (short)1396441088;
			switch (num)
			{
			}
			List<PnaCalSet> list;
			for (;;)
			{
				IChannels channels = this.thePna.Channels;
				int count = channels.Count;
				list = new List<PnaCalSet>(count);
				int num2 = 1;
				num = (short)1017708546;
				int num3 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num3)
					{
					case 0:
						goto IL_C0;
					case 1:
					{
						if (num2 > count)
						{
							num = (short)1712717830;
							num3 = (int)((IntPtr)num);
							continue;
						}
						IChannel16 channel = PnaCom.PnaIChannel16(channels.Item(num2));
						num = (short)1148977157;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 2:
						goto IL_C9;
					case 3:
						goto IL_203;
					case 4:
					{
						IChannel16 channel;
						try
						{
							num = (short)388759552;
							num3 = (int)((IntPtr)num);
							for (;;)
							{
								switch (num3)
								{
								case 1:
									goto IL_151;
								case 2:
									num = (short)543031297;
									num3 = (int)((IntPtr)num);
									continue;
								case 3:
									goto IL_156;
								}
								if (channel.CalSet == null)
								{
									num = (short)475725826;
									num3 = (int)((IntPtr)num);
								}
								else
								{
									num = (short)944898051;
									num3 = (int)((IntPtr)num);
								}
							}
							IL_151:
							goto IL_203;
							IL_156:;
						}
						catch
						{
							goto IL_203;
						}
						ICalSet4 calSet = PnaCom.PnaICalSet4(channel.CalSet);
						list.Add(new PnaCalSet
						{
							Name = calSet.Name,
							Ports = this.method_2(calSet),
							AppliedOnChannel = channel.channelNumber
						});
						num = (short)2065563651;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 5:
					{
						IChannel16 channel;
						if (this.IsCalibrationON(channel.channelNumber))
						{
							num = (short)1163526151;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_203;
					}
					case 6:
						goto IL_270;
					case 7:
						num = (short)1977483268;
						num3 = (int)((IntPtr)num);
						continue;
					}
					break;
					IL_203:
					num2++;
					num = (short)418230606;
					short num4 = num;
					num = (short)1052225870;
					switch ((num4 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						IL_C0:
						num = (short)387121152;
						goto IL_C9;
					}
					num = (short)1215299584;
					if (num == 0)
					{
					}
					num = (short)1823735808;
					num3 = (int)((IntPtr)num);
					continue;
					IL_C9:
					num = (short)493551617;
					num3 = (int)((IntPtr)num);
				}
			}
			IL_270:
			return list.ToArray();
		}

		// Token: 0x06000A86 RID: 2694 RVA: 0x000A00A8 File Offset: 0x0009E2A8
		public override PnaCalSet[] GetNotAppliedCalSets()
		{
			short num = (short)1502806016;
			switch (num)
			{
			}
			List<PnaCalSet> list;
			for (;;)
			{
				PnaCalSet[] calSets = this.GetCalSets();
				PnaCalSet[] appliedCalSets = this.GetAppliedCalSets();
				list = new List<PnaCalSet>();
				PnaCalSet[] array = calSets;
				int num2 = 0;
				num = (short)1196556293;
				int num3 = (int)((IntPtr)num);
				for (;;)
				{
					PnaCalSet pnaCalSet;
					int num5;
					PnaCalSet[] array2;
					switch (num3)
					{
					case 0:
					case 1:
						num = (short)1614020608;
						num = (short)9633800;
						num3 = (int)((IntPtr)num);
						continue;
					case 2:
						goto IL_3C;
					case 3:
					{
						PnaCalSet item;
						list.Add(item);
						num = (short)423559170;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 4:
					case 9:
						num = (short)538837004;
						num3 = (int)((IntPtr)num);
						continue;
					case 5:
						goto IL_1AB;
					case 6:
					{
						num = (short)78681458;
						short num4 = num;
						num = (short)2141754738;
						switch ((num4 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_DF;
						default:
							num = (short)2010513408;
							if (num == 0)
							{
								goto IL_1AB;
							}
							goto IL_1AB;
						}
						break;
					}
					case 7:
					{
						PnaCalSet item;
						if (pnaCalSet.Name == item.Name)
						{
							num = (short)1830354954;
							num3 = (int)((IntPtr)num);
							continue;
						}
						num5++;
						num = (short)2113667072;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 8:
						goto IL_DF;
					case 10:
					{
						bool flag = true;
						num = (short)1345191940;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 11:
					{
						if (num2 >= array.Length)
						{
							num = (short)921567245;
							num3 = (int)((IntPtr)num);
							continue;
						}
						PnaCalSet item = array[num2];
						bool flag = false;
						array2 = appliedCalSets;
						num5 = 0;
						num = (short)151126017;
						if (num == 0)
						{
						}
						num = (short)254017537;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 12:
					{
						bool flag;
						if (!flag)
						{
							num = (short)1161953283;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_3C;
					}
					case 13:
						goto IL_25F;
					}
					break;
					IL_3C:
					num2++;
					num = (short)546832390;
					num3 = (int)((IntPtr)num);
					continue;
					IL_DF:
					if (num5 >= array2.Length)
					{
						num = (short)564723721;
						num3 = (int)((IntPtr)num);
						continue;
					}
					pnaCalSet = array2[num5];
					num = (short)1363542023;
					num3 = (int)((IntPtr)num);
					continue;
					IL_1AB:
					num = (short)1696202763;
					num3 = (int)((IntPtr)num);
				}
			}
			IL_25F:
			return list.ToArray();
		}

		// Token: 0x06000A87 RID: 2695 RVA: 0x000A031C File Offset: 0x0009E51C
		public override bool IsCalibrationON(int chanNum)
		{
			short num = (short)1409351680;
			switch (num)
			{
			}
			bool result;
			for (;;)
			{
				result = false;
				int count = this.thePna.Measurements.Count;
				int num2 = 1;
				num = (short)1767047168;
				int num3 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num3)
					{
					case 0:
					case 4:
						num = (short)1882128391;
						num3 = (int)((IntPtr)num);
						continue;
					case 1:
					case 5:
						return result;
					case 2:
					{
						num = (short)278986753;
						if (num == 0)
						{
						}
						num = (short)2024603648;
						IMeasurement measurement;
						if (measurement.channelNumber == chanNum)
						{
							num = (short)71499779;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_40;
					}
					case 3:
					{
						num = (short)441637502;
						short num4 = num;
						num = (short)372038270;
						switch ((num4 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_44;
						default:
							num = (short)1007747072;
							if (num == 0)
							{
							}
							num = (short)351404040;
							num3 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 6:
						result = true;
						num = (short)1161035781;
						num3 = (int)((IntPtr)num);
						continue;
					case 7:
					{
						if (num2 > count)
						{
							num = (short)1552416769;
							num3 = (int)((IntPtr)num);
							continue;
						}
						IMeasurement measurement = this.thePna.Measurements.Item(num2);
						num = (short)1680736258;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 8:
					{
						IMeasurement measurement;
						if (measurement.ErrorCorrection)
						{
							num = (short)18219014;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_40;
					}
					}
					break;
					IL_44:
					num = (short)1846607876;
					num3 = (int)((IntPtr)num);
					continue;
					IL_40:
					num2++;
					goto IL_44;
				}
			}
			return result;
		}

		// Token: 0x06000A88 RID: 2696 RVA: 0x000A04E0 File Offset: 0x0009E6E0
		private int[] method_2(ICalSet icalSet_0)
		{
			short num = (short)1436483584;
			int num2 = (int)((IntPtr)num);
			List<int> list;
			for (;;)
			{
				int num3;
				switch (num2)
				{
				case 0:
					goto IL_10F;
				case 1:
					goto IL_171;
				case 2:
					if (icalSet_0.HasCalType(NACalType.naCalType_OnePort, num3, 0, 0) > 0)
					{
						num = (short)474873859;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				case 3:
				{
					list.Add(num3);
					num = (short)790436162;
					short num4 = num;
					num = (short)117578050;
					switch ((num4 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_6D;
					default:
						num = (short)332005376;
						if (num == 0)
						{
						}
						num = (short)681771014;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				}
				case 4:
					goto IL_178;
				case 5:
				case 8:
					num = (short)260571137;
					if (num == 0)
					{
					}
					num = (short)640942087;
					num2 = (int)((IntPtr)num);
					continue;
				case 6:
					goto IL_6D;
				case 7:
				{
					int numberOfPort;
					if (num3 > numberOfPort)
					{
						num = (short)587202561;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)1014890498;
					num2 = (int)((IntPtr)num);
					continue;
				}
				default:
					goto IL_10F;
				}
				IL_76:
				num3++;
				num = (short)1130496005;
				num2 = (int)((IntPtr)num);
				continue;
				IL_6D:
				num = (short)1982398464;
				goto IL_76;
				IL_10F:
				if (icalSet_0 == null)
				{
					num = (short)599719940;
					num2 = (int)((IntPtr)num);
				}
				else
				{
					list = new List<int>();
					int numberOfPort = this.NumberOfPort;
					num3 = 1;
					num = (short)1288175624;
					num2 = (int)((IntPtr)num);
				}
			}
			IL_171:
			return list.ToArray();
			IL_178:
			return new int[0];
		}

		// Token: 0x06000A89 RID: 2697 RVA: 0x000A066C File Offset: 0x0009E86C
		private ICalSet4 method_3(string string_2)
		{
			short num;
			ICalSet4 result;
			try
			{
				num = (short)749010945;
				if (num == 0)
				{
				}
				num = (short)405440754;
				short num2 = num;
				num = (short)308840690;
				switch (num2 == num)
				{
				default:
					num = (short)1027538944;
					if (num == 0)
					{
					}
					result = PnaCom.PnaICalSet4(this.thePna.GetCalManager().CalSets.Item(string_2));
					break;
				}
			}
			catch
			{
				result = null;
			}
			num = (short)1815805952;
			return result;
		}

		// Token: 0x06000A8A RID: 2698 RVA: 0x000A070C File Offset: 0x0009E90C
		public static bool IsChannelCalRegiter(string calsetName)
		{
			short num = (short)1276798288;
			short num2 = num;
			num = (short)805725520;
			switch ((num2 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				num = (short)480509952;
				if (num == 0)
				{
				}
				if (!string.IsNullOrWhiteSpace(calsetName))
				{
					num = (short)969670656;
					string input = calsetName.Trim();
					return new Regex("^CH\\d+_CALREG$", RegexOptions.IgnoreCase).Match(input).Success;
				}
				break;
			}
			num = (short)1454178305;
			if (num == 0)
			{
			}
			return false;
		}

		// Token: 0x06000A8B RID: 2699 RVA: 0x000A079C File Offset: 0x0009E99C
		public static bool IsGlobalDeltaMatchCalSet(string calsetName)
		{
			short num = (short)185335809;
			if (num == 0)
			{
			}
			num = (short)1908972111;
			short num2 = num;
			num = (short)1980865103;
			switch ((num2 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				num = (short)267124736;
				if (num == 0)
				{
				}
				if (string.Compare(calsetName, "Global Delta Match CalSet", true) != 0)
				{
					num = (short)1959002112;
					return false;
				}
				break;
			}
			return true;
		}

		// Token: 0x06000A8C RID: 2700 RVA: 0x000A0818 File Offset: 0x0009EA18
		public override Tuple<double[], c6> MeasureSingleEndedSParameter(int chanNum, int int_1)
		{
			short num = (short)261423104;
			switch (num)
			{
			}
			IMeasurement2 measurement;
			for (;;)
			{
				measurement = this.method_4(chanNum, string.Format("S{0}_{1}", int_1, int_1));
				IChannel16 channel = this.method_1(chanNum);
				num = (short)34406402;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						num = (short)940703745;
						if (num == 0)
						{
						}
						num = (short)825098240;
						num = (short)698153488;
						short num3 = num;
						num = (short)15923728;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_76;
						default:
							num = (short)831979520;
							if (num == 0)
							{
							}
							num = (short)1986461700;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 1:
					{
						int num4;
						if (num4 <= 0)
						{
							num = (short)1556807680;
							num2 = (int)((IntPtr)num);
							continue;
						}
						channel.Single(true);
						num4--;
						num = (short)678559750;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 2:
						if (channel.Averaging)
						{
							num = (short)457768965;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_58;
					case 3:
					{
						int num4 = channel.AveragingFactor;
						num = (short)136183815;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 4:
					case 9:
						num = (short)1150222346;
						num2 = (int)((IntPtr)num);
						continue;
					case 5:
						num = (short)1814036488;
						num2 = (int)((IntPtr)num);
						continue;
					case 6:
					case 7:
						goto IL_76;
					case 8:
						if (channel.AverageMode == NAAverageMode.naAverageModeSweep)
						{
							num = (short)389545987;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_58;
					case 10:
						goto IL_1F6;
					}
					break;
					IL_58:
					channel.Single(true);
					num = (short)89522185;
					num2 = (int)((IntPtr)num);
					continue;
					IL_76:
					num = (short)1301348353;
					num2 = (int)((IntPtr)num);
				}
			}
			IL_1F6:
			double[] item = this.method_9(measurement).Select(new Func<double, double>(PnaCom.<>c.<>9.method_0)).ToArray<double>();
			c6 item2 = new c6("S11", this.method_10(measurement).ToArray());
			measurement.Delete();
			return new Tuple<double[], c6>(item, item2);
		}

		// Token: 0x06000A8D RID: 2701 RVA: 0x000A0A70 File Offset: 0x0009EC70
		public override Tuple<double[], c6[]> MeasureSingleEndedSParameter(int chanNum, int int_1, int int_2)
		{
			short num = (short)1122500608;
			switch (num)
			{
			}
			IMeasurement2 measurement;
			IMeasurement2 measurement2;
			IMeasurement2 measurement3;
			IMeasurement2 measurement4;
			for (;;)
			{
				measurement = this.method_4(chanNum, string.Format("S{0}_{1}", int_1, int_1));
				measurement2 = this.method_4(chanNum, string.Format("S{0}_{1}", int_1, int_2));
				measurement3 = this.method_4(chanNum, string.Format("S{0}_{1}", int_2, int_1));
				measurement4 = this.method_4(chanNum, string.Format("S{0}_{1}", int_2, int_2));
				IChannel16 channel = this.method_1(chanNum);
				num = (short)1505558530;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						num = (short)992540295;
						short num3 = num;
						num = (short)1414723207;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_78;
						case 1:
							break;
						default:
							num = (short)770637824;
							break;
						}
						num = (short)208928768;
						if (num == 0)
						{
						}
						num = (short)754384897;
						if (num == 0)
						{
						}
						num = (short)1573257220;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 1:
					{
						int num4;
						if (num4 <= 0)
						{
							num = (short)704577536;
							num2 = (int)((IntPtr)num);
							continue;
						}
						channel.Single(true);
						num4--;
						num = (short)60817414;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 2:
						if (channel.Averaging)
						{
							num = (short)1170472965;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_59;
					case 3:
					{
						int num4 = channel.AveragingFactor;
						num = (short)1542717447;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 4:
					case 9:
						num = (short)1691222026;
						num2 = (int)((IntPtr)num);
						continue;
					case 5:
						num = (short)530841608;
						num2 = (int)((IntPtr)num);
						continue;
					case 6:
					case 7:
						goto IL_78;
					case 8:
						if (channel.AverageMode == NAAverageMode.naAverageModeSweep)
						{
							num = (short)1267924995;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_59;
					case 10:
						goto IL_25D;
					}
					break;
					IL_59:
					channel.Single(true);
					num = (short)1251016713;
					num2 = (int)((IntPtr)num);
					continue;
					IL_78:
					num = (short)1512439809;
					num2 = (int)((IntPtr)num);
				}
			}
			IL_25D:
			double[] item = this.method_9(measurement).Select(new Func<double, double>(PnaCom.<>c.<>9.method_1)).ToArray<double>();
			c6 c = new c6("S11", this.method_10(measurement).ToArray());
			c6 c2 = new c6("S12", this.method_10(measurement2).ToArray());
			c6 c3 = new c6("S21", this.method_10(measurement3).ToArray());
			c6 c4 = new c6("S22", this.method_10(measurement4).ToArray());
			measurement4.Delete();
			measurement3.Delete();
			measurement2.Delete();
			measurement.Delete();
			return new Tuple<double[], c6[]>(item, new c6[]
			{
				c,
				c2,
				c3,
				c4
			});
		}

		// Token: 0x06000A8E RID: 2702 RVA: 0x000A0DA4 File Offset: 0x0009EFA4
		private IMeasurement2 method_4(int int_1, string string_2)
		{
			short num = (short)962134017;
			if (num == 0)
			{
			}
			num = (short)933625856;
			num = (short)134375142;
			short num2 = num;
			num = (short)138897126;
			switch (num2 == num)
			{
			default:
			{
				num = (short)1674706944;
				if (num == 0)
				{
				}
				int count = this.thePna.Measurements.Count;
				this.thePna.CreateMeasurement(int_1, string_2, 1, 0);
				int num3 = count + 1;
				return PnaCom.PnaIMeasurement2(this.thePna.Measurements.Item(num3));
			}
			}
		}

		// Token: 0x06000A8F RID: 2703 RVA: 0x000A0E4C File Offset: 0x0009F04C
		public override Tuple<double[], c6[]> MeasureBalancedSParameter(int chanNum, int p1positive, int p1negative)
		{
			short num = (short)1733230592;
			switch (num)
			{
			default:
			{
				num = (short)1335230471;
				int num2 = (int)((IntPtr)num);
				PnaDUTTopology? pnaDUTTopology;
				IMeasurement2 measurement;
				IMeasurement2 measurement2;
				IMeasurement2 measurement3;
				IMeasurement2 measurement4;
				for (;;)
				{
					IChannel16 channel;
					switch (num2)
					{
					case 0:
					case 5:
						num = (short)733478928;
						num2 = (int)((IntPtr)num);
						continue;
					case 1:
					case 4:
						num = (short)1561985043;
						num2 = (int)((IntPtr)num);
						continue;
					case 2:
					case 17:
						num = (short)1169621006;
						num2 = (int)((IntPtr)num);
						continue;
					case 3:
					{
						List<int> list;
						list.Remove(p1positive);
						list.Remove(p1negative);
						int bb_BalPort2Positive = list[0];
						int bb_BalPort2Negative = list[1];
						this.method_6(chanNum, new PnaDUTTopology
						{
							Topology = NADUTTopology.naBalBal,
							BB_BalPort1Positive = p1positive,
							BB_BalPort1Negative = p1negative,
							BB_BalPort2Positive = bb_BalPort2Positive,
							BB_BalPort2Negative = bb_BalPort2Negative
						});
						num = (short)437977097;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 6:
						num = (short)52428800;
						num = (short)83165184;
						num2 = (int)((IntPtr)num);
						continue;
					case 7:
						goto IL_27B;
					case 8:
					{
						pnaDUTTopology = this.method_5(chanNum);
						List<int> list = new List<int>();
						int num3 = 1;
						num = (short)1817444354;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 9:
						goto IL_196;
					case 10:
						goto IL_174;
					case 11:
						pnaDUTTopology = null;
						num = (short)1395195914;
						num2 = (int)((IntPtr)num);
						continue;
					case 12:
						num = (short)1552351247;
						num2 = (int)((IntPtr)num);
						continue;
					case 13:
					{
						int num4 = channel.AveragingFactor;
						num = (short)1684471809;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 14:
					{
						int num3;
						if (num3 > this.NumberOfPort)
						{
							num = (short)1530855427;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)111749646;
						short num5 = num;
						num = (short)1239362062;
						switch ((num5 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_174;
						default:
						{
							num = (short)105906176;
							if (num == 0)
							{
							}
							List<int> list;
							list.Add(num3);
							num3++;
							num = (short)1317142545;
							num2 = (int)((IntPtr)num);
							continue;
						}
						}
						break;
					}
					case 15:
						if (channel.AverageMode == NAAverageMode.naAverageModeSweep)
						{
							num = (short)144441357;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					case 16:
						goto IL_44A;
					case 18:
						if (channel.Averaging)
						{
							num = (short)1000275980;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					case 19:
					{
						int num4;
						if (num4 <= 0)
						{
							num = (short)98631686;
							num2 = (int)((IntPtr)num);
							continue;
						}
						channel.Single(true);
						num4--;
						num = (short)1319501828;
						num2 = (int)((IntPtr)num);
						continue;
					}
					default:
						goto IL_27B;
					}
					channel.Single(true);
					num = (short)1302200325;
					num2 = (int)((IntPtr)num);
					continue;
					IL_174:
					if (!this.method_7(chanNum, p1positive, p1negative))
					{
						num = (short)713621512;
						num2 = (int)((IntPtr)num);
						continue;
					}
					IL_196:
					num = (short)734527489;
					if (num == 0)
					{
					}
					measurement = this.method_4(chanNum, "bbal:Sdd11");
					measurement2 = this.method_4(chanNum, "bbal:Sdc11");
					measurement3 = this.method_4(chanNum, "bbal:Scd11");
					measurement4 = this.method_4(chanNum, "bbal:Scc11");
					channel = this.method_1(chanNum);
					num = (short)1407844370;
					num2 = (int)((IntPtr)num);
					continue;
					IL_27B:
					if (this.NumberOfPort < 4)
					{
						break;
					}
					num = (short)280100875;
					num2 = (int)((IntPtr)num);
				}
				Tuple<double[], c6[]> tuple = this.MeasureSingleEndedSParameter(chanNum, p1positive, p1negative);
				SParameterDataSet sparameterDataSet = new SParameterDataSet();
				double[] item = tuple.Item1;
				sparameterDataSet.a(item, "MHz", tuple.Item2);
				DutPortsMapping dutPortsMapping = new DutPortsMapping(2);
				dutPortsMapping.b(p1positive, 1);
				dutPortsMapping.b(p1negative, 2);
				dutPortsMapping.a(p1positive, p1negative, 1);
				sparameterDataSet.c(dutPortsMapping);
				sparameterDataSet.a();
				c6 c = sparameterDataSet.a("Sdd11", true);
				c6 c2 = sparameterDataSet.a("Scc11", true);
				return new Tuple<double[], c6[]>(item, new c6[]
				{
					c,
					c2
				});
				IL_44A:
				double[] item2 = this.method_9(measurement).Select(new Func<double, double>(PnaCom.<>c.<>9.method_2)).ToArray<double>();
				c6 c3 = new c6("Sdd11", this.method_10(measurement).ToArray());
				c6 c4 = new c6("Sdc11", this.method_10(measurement2).ToArray());
				c6 c5 = new c6("Scd11", this.method_10(measurement3).ToArray());
				c6 c6 = new c6("Scc11", this.method_10(measurement4).ToArray());
				measurement.Delete();
				measurement2.Delete();
				measurement3.Delete();
				measurement4.Delete();
				if (pnaDUTTopology != null)
				{
					this.method_6(chanNum, pnaDUTTopology.Value);
				}
				return new Tuple<double[], c6[]>(item2, new c6[]
				{
					c3,
					c4,
					c5,
					c6
				});
			}
			}
		}

		// Token: 0x06000A90 RID: 2704 RVA: 0x000A1384 File Offset: 0x0009F584
		public override Tuple<double[], c6[]> MeasureBalancedSParameter(int chanNum, int p1positive, int p2positive, int p1negative, int p2negative)
		{
			short num = (short)340787200;
			switch (num)
			{
			}
			double[] item;
			c6 c;
			c6 c2;
			c6 c3;
			c6 c4;
			c6 c5;
			c6 c6;
			c6 c7;
			c6 c8;
			for (;;)
			{
				PnaDUTTopology? pnaDUTTopology = null;
				num = (short)214695950;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					IChannel16 channel;
					IMeasurement2 measurement;
					IMeasurement2 measurement2;
					IMeasurement2 measurement3;
					IMeasurement2 measurement4;
					switch (num2)
					{
					case 0:
						if (channel.AverageMode == NAAverageMode.naAverageModeSweep)
						{
							num = (short)2074869768;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_35D;
					case 1:
					{
						item = this.method_9(measurement).Select(new Func<double, double>(PnaCom.<>c.<>9.method_3)).ToArray<double>();
						c = new c6("Sdd11", this.method_10(measurement).ToArray());
						c2 = new c6("Sdd12", this.method_10(measurement2).ToArray());
						c3 = new c6("Sdd21", this.method_10(measurement3).ToArray());
						c4 = new c6("Sdd22", this.method_10(measurement4).ToArray());
						measurement.Delete();
						measurement2.Delete();
						measurement3.Delete();
						measurement4.Delete();
						IMeasurement2 measurement5 = this.method_4(chanNum, "bbal:Scc11");
						IMeasurement2 measurement6 = this.method_4(chanNum, "bbal:Scc12");
						IMeasurement2 measurement7 = this.method_4(chanNum, "bbal:Scc21");
						IMeasurement2 measurement8 = this.method_4(chanNum, "bbal:Scc22");
						num = (short)493748244;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 2:
						num = (short)1923153920;
						num2 = (int)((IntPtr)num);
						continue;
					case 3:
						if (pnaDUTTopology != null)
						{
							num = (short)1280704525;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_5E2;
					case 4:
						if (channel.AverageMode == NAAverageMode.naAverageModeSweep)
						{
							num = (short)1545404440;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_167;
					case 5:
						num = (short)1942421523;
						num2 = (int)((IntPtr)num);
						continue;
					case 6:
						goto IL_5E2;
					case 7:
					case 21:
						num = (short)1774256144;
						num2 = (int)((IntPtr)num);
						continue;
					case 8:
					{
						int num3 = channel.AveragingFactor;
						num = (short)2080768007;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 9:
						num = (short)1170604054;
						num2 = (int)((IntPtr)num);
						continue;
					case 10:
					case 12:
						num = (short)175702042;
						num2 = (int)((IntPtr)num);
						continue;
					case 11:
						if (channel.Averaging)
						{
							num = (short)1569980418;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_35D;
					case 13:
						this.method_6(chanNum, pnaDUTTopology.Value);
						num = (short)241303558;
						num2 = (int)((IntPtr)num);
						continue;
					case 14:
						if (!this.method_8(chanNum, p1positive, p2positive, p1negative, p2negative))
						{
							num = (short)1141112850;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_1F7;
					case 15:
					case 19:
						num = (short)1028063233;
						num2 = (int)((IntPtr)num);
						continue;
					case 16:
					{
						num = (short)5898240;
						int num3;
						if (num3 <= 0)
						{
							num = (short)1101594629;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)492372531;
						short num4 = num;
						num = (short)625803827;
						switch ((num4 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_119;
						default:
							num = (short)793903104;
							if (num == 0)
							{
							}
							channel.Single(true);
							num3--;
							num = (short)791543829;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 17:
						goto IL_1F7;
					case 18:
						pnaDUTTopology = this.method_5(chanNum);
						this.method_6(chanNum, new PnaDUTTopology
						{
							Topology = NADUTTopology.naBalBal,
							BB_BalPort1Positive = p1positive,
							BB_BalPort1Negative = p1negative,
							BB_BalPort2Positive = p2positive,
							BB_BalPort2Negative = p2negative
						});
						num = (short)1132396561;
						num2 = (int)((IntPtr)num);
						continue;
					case 20:
						if (channel.Averaging)
						{
							num = (short)63307799;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_167;
					case 22:
					case 25:
					{
						IMeasurement2 measurement5;
						c5 = new c6("Scc11", this.method_10(measurement5).ToArray());
						IMeasurement2 measurement6;
						c6 = new c6("Scc12", this.method_10(measurement6).ToArray());
						IMeasurement2 measurement7;
						c7 = new c6("Scc21", this.method_10(measurement7).ToArray());
						IMeasurement2 measurement8;
						c8 = new c6("Scc22", this.method_10(measurement8).ToArray());
						measurement5.Delete();
						measurement6.Delete();
						measurement7.Delete();
						measurement8.Delete();
						num = (short)611975171;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 23:
						goto IL_119;
					case 24:
					{
						int num5 = channel.AveragingFactor;
						num = (short)674824202;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 26:
					{
						int num5;
						if (num5 <= 0)
						{
							num = (short)522321929;
							num2 = (int)((IntPtr)num);
							continue;
						}
						channel.Single(true);
						num5--;
						num = (short)1696923660;
						num2 = (int)((IntPtr)num);
						continue;
					}
					}
					break;
					IL_119:
					num = (short)1229848580;
					num2 = (int)((IntPtr)num);
					continue;
					IL_167:
					channel.Single(true);
					num = (short)784203801;
					num2 = (int)((IntPtr)num);
					continue;
					IL_1F7:
					measurement = this.method_4(chanNum, "bbal:Sdd11");
					measurement2 = this.method_4(chanNum, "bbal:Sdd12");
					measurement3 = this.method_4(chanNum, "bbal:Sdd21");
					measurement4 = this.method_4(chanNum, "bbal:Sdd22");
					channel = this.method_1(chanNum);
					num = (short)1908998155;
					num2 = (int)((IntPtr)num);
					continue;
					IL_35D:
					num = (short)1930625025;
					if (num == 0)
					{
					}
					channel.Single(true);
					num = (short)579272719;
					num2 = (int)((IntPtr)num);
				}
			}
			IL_5E2:
			return new Tuple<double[], c6[]>(item, new c6[]
			{
				c,
				c2,
				c5,
				c6,
				c3,
				c4,
				c7,
				c8
			});
		}

		// Token: 0x06000A91 RID: 2705 RVA: 0x000A19A8 File Offset: 0x0009FBA8
		private PnaDUTTopology? method_5(int int_1)
		{
			short num = (short)1092288512;
			switch (num)
			{
			}
			PnaDUTTopology value;
			for (;;)
			{
				IChannel16 channel = this.method_1(int_1);
				num = (short)766181377;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						IBalancedTopology balancedTopology;
						if (balancedTopology == null)
						{
							num = (short)198377480;
							num2 = (int)((IntPtr)num);
							continue;
						}
						value.Topology = balancedTopology.DUTTopology;
						NADUTTopology duttopology = balancedTopology.DUTTopology;
						num = (short)1706950665;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 1:
					{
						if (channel == null)
						{
							num = (short)372113412;
							num2 = (int)((IntPtr)num);
							continue;
						}
						value = default(PnaDUTTopology);
						IBalancedTopology balancedTopology = channel.BalancedTopology;
						num = (short)1365377024;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 2:
					case 7:
						goto IL_268;
					case 3:
						num = (short)906887174;
						num2 = (int)((IntPtr)num);
						continue;
					case 4:
						goto IL_249;
					case 5:
						goto IL_253;
					case 6:
						goto IL_25E;
					case 8:
						goto IL_26F;
					case 9:
					{
						num = (short)213665502;
						short num3 = num;
						num = (short)741230302;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
						{
							num = (short)1429667840;
							if (num == 0)
							{
							}
							NADUTTopology duttopology;
							switch (duttopology)
							{
							case NADUTTopology.naSEBal:
							{
								IBalancedTopology balancedTopology;
								value.SB_SEPort = balancedTopology.SB_SEPort;
								value.SB_BalPortPositive = balancedTopology.SB_BalPortPositive;
								value.SB_BalPortNegative = balancedTopology.SB_BalPortNegative;
								num = (short)2109276165;
								num2 = (int)((IntPtr)num);
								continue;
							}
							case NADUTTopology.naSESEBal:
							{
								IBalancedTopology balancedTopology;
								value.SSB_SEPort1 = balancedTopology.SSB_SEPort1;
								value.SSB_SEPort2 = balancedTopology.SSB_SEPort2;
								value.SSB_BalPortPositive = balancedTopology.SSB_BalPortPositive;
								value.SSB_BalPortNegative = balancedTopology.SSB_BalPortNegative;
								num = (short)1237254151;
								num2 = (int)((IntPtr)num);
								continue;
							}
							case NADUTTopology.naBalBal:
							{
								IBalancedTopology balancedTopology;
								value.BB_BalPort1Positive = balancedTopology.BB_BalPort1Positive;
								value.BB_BalPort1Negative = balancedTopology.BB_BalPort1Negative;
								value.BB_BalPort2Positive = balancedTopology.BB_BalPort2Positive;
								value.BB_BalPort2Negative = balancedTopology.BB_BalPort2Negative;
								num = (short)1390477313;
								if (num == 0)
								{
								}
								num = (short)57409538;
								num2 = (int)((IntPtr)num);
								continue;
							}
							default:
								num = (short)1081671683;
								num2 = (int)((IntPtr)num);
								continue;
							}
							break;
						}
						}
						break;
					}
					}
					break;
				}
			}
			IL_249:
			return null;
			IL_253:
			num = (short)355532800;
			goto IL_268;
			IL_25E:
			return null;
			IL_268:
			return new PnaDUTTopology?(value);
			IL_26F:
			return null;
		}

		// Token: 0x06000A92 RID: 2706 RVA: 0x000A1C30 File Offset: 0x0009FE30
		private void method_6(int int_1, PnaDUTTopology pnaDUTTopology_0)
		{
			IBalancedTopology balancedTopology;
			for (;;)
			{
				IChannel16 channel = this.method_1(int_1);
				short num = (short)1454976797;
				short num2 = num;
				num = (short)2084646685;
				int num3;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_B8:
					num = (short)1833828355;
					num3 = (int)((IntPtr)num);
					break;
				case 1:
					goto IL_CB;
				default:
					goto IL_CB;
				}
				for (;;)
				{
					IL_98:
					switch (num3)
					{
					case 0:
					{
						NADUTTopology topology;
						switch (topology)
						{
						case NADUTTopology.naSEBal:
							goto IL_133;
						case NADUTTopology.naSESEBal:
							goto IL_14F;
						case NADUTTopology.naBalBal:
							goto IL_172;
						default:
							num = (short)412876804;
							num3 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 1:
						if (channel == null)
						{
							num = (short)753991682;
							num3 = (int)((IntPtr)num);
							continue;
						}
						balancedTopology = channel.BalancedTopology;
						num = (short)441909253;
						num3 = (int)((IntPtr)num);
						continue;
					case 2:
						return;
					case 3:
						return;
					case 4:
						return;
					case 5:
						num = (short)1400045569;
						if (num == 0)
						{
						}
						if (balancedTopology != null)
						{
							balancedTopology.DUTTopology = pnaDUTTopology_0.Topology;
							NADUTTopology topology = pnaDUTTopology_0.Topology;
							num = (short)407044096;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_B8;
					}
					break;
				}
				continue;
				IL_CB:
				num = (short)590872576;
				num = (short)1576009728;
				if (num == 0)
				{
				}
				num = (short)85458945;
				num3 = (int)((IntPtr)num);
				goto IL_98;
			}
			IL_133:
			balancedTopology.SetSBPorts(pnaDUTTopology_0.SB_SEPort, pnaDUTTopology_0.SB_BalPortPositive, pnaDUTTopology_0.SB_BalPortNegative);
			return;
			IL_14F:
			balancedTopology.SetSSBPorts(pnaDUTTopology_0.SSB_SEPort1, pnaDUTTopology_0.SSB_SEPort2, pnaDUTTopology_0.SSB_BalPortPositive, pnaDUTTopology_0.SSB_BalPortNegative);
			return;
			IL_172:
			balancedTopology.SetBBPorts(pnaDUTTopology_0.BB_BalPort1Positive, pnaDUTTopology_0.BB_BalPort1Negative, pnaDUTTopology_0.BB_BalPort2Positive, pnaDUTTopology_0.BB_BalPort2Negative);
		}

		// Token: 0x06000A93 RID: 2707 RVA: 0x000A1DD4 File Offset: 0x0009FFD4
		private bool method_7(int int_1, int int_2, int int_3)
		{
			for (;;)
			{
				IChannel16 channel = this.method_1(int_1);
				short num = (short)1681457157;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					IBalancedTopology balancedTopology;
					switch (num2)
					{
					case 0:
						return true;
					case 1:
						num = (short)1656881156;
						num2 = (int)((IntPtr)num);
						continue;
					case 2:
						num = (short)1397293062;
						num2 = (int)((IntPtr)num);
						continue;
					case 3:
						if (balancedTopology.DUTTopology == NADUTTopology.naBalBal)
						{
							num = (short)264372225;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return false;
					case 4:
						goto IL_6A;
					case 5:
						if (channel == null)
						{
							num = (short)1760296960;
							num = (short)1044447233;
							if (num == 0)
							{
							}
							num = (short)1746468871;
							num2 = (int)((IntPtr)num);
							continue;
						}
						balancedTopology = channel.BalancedTopology;
						num = (short)1853751299;
						num2 = (int)((IntPtr)num);
						continue;
					case 6:
					{
						if (balancedTopology.BB_BalPort1Negative != int_3)
						{
							return false;
						}
						num = (short)1814658458;
						short num3 = num;
						num = (short)617119130;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_6A;
						default:
							num = (short)1439301632;
							if (num == 0)
							{
							}
							num = (short)1224212480;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 7:
						return false;
					}
					break;
					IL_6A:
					if (balancedTopology.BB_BalPort1Positive != int_2)
					{
						return false;
					}
					num = (short)2050818050;
					num2 = (int)((IntPtr)num);
				}
			}
			return true;
		}

		// Token: 0x06000A94 RID: 2708 RVA: 0x000A1F40 File Offset: 0x000A0140
		private bool method_8(int int_1, int int_2, int int_3, int int_4, int int_5)
		{
			short num;
			for (;;)
			{
				IChannel16 channel = this.method_1(int_1);
				for (;;)
				{
					IL_1AB:
					num = (short)2081882121;
					int num2 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num2)
						{
						case 0:
							return false;
						case 1:
						{
							IBalancedTopology balancedTopology;
							if (balancedTopology.DUTTopology != NADUTTopology.naBalBal)
							{
								num = (short)1788149765;
								num2 = (int)((IntPtr)num);
								continue;
							}
							num = (short)1538785282;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 2:
						{
							IBalancedTopology balancedTopology;
							if (balancedTopology.BB_BalPort1Positive != int_2)
							{
								num = (short)1869545472;
								num2 = (int)((IntPtr)num);
								continue;
							}
							num = (short)568590343;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 3:
							return false;
						case 4:
							return false;
						case 5:
							return false;
						case 6:
							return false;
						case 7:
						{
							IBalancedTopology balancedTopology;
							if (balancedTopology.BB_BalPort1Negative == int_4)
							{
								num = (short)503971851;
								num2 = (int)((IntPtr)num);
								continue;
							}
							num = (short)239861761;
							if (num == 0)
							{
							}
							num = (short)757223145;
							short num3 = num;
							num = (short)702041833;
							switch ((num3 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_1AB;
							default:
								num = (short)1259732992;
								if (num == 0)
								{
								}
								num = (short)1656225796;
								num2 = (int)((IntPtr)num);
								continue;
							}
							break;
						}
						case 8:
						{
							IBalancedTopology balancedTopology;
							if (balancedTopology.BB_BalPort2Negative != int_5)
							{
								num = (short)751239171;
								num2 = (int)((IntPtr)num);
								continue;
							}
							return true;
						}
						case 9:
						{
							if (channel == null)
							{
								num = (short)1872429062;
								num2 = (int)((IntPtr)num);
								continue;
							}
							IBalancedTopology balancedTopology = channel.BalancedTopology;
							num = (short)338296833;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 10:
							goto IL_1D4;
						case 11:
						{
							IBalancedTopology balancedTopology;
							if (balancedTopology.BB_BalPort2Positive != int_3)
							{
								num = (short)1444610058;
								num2 = (int)((IntPtr)num);
								continue;
							}
							num = (short)1004273672;
							num2 = (int)((IntPtr)num);
							continue;
						}
						}
						goto Block_7;
					}
				}
				Block_7:;
			}
			return false;
			IL_1D4:
			num = (short)247005184;
			return false;
		}

		// Token: 0x06000A95 RID: 2709 RVA: 0x000A212C File Offset: 0x000A032C
		private List<double> method_9(IMeasurement2 imeasurement2_0)
		{
			short num = (short)682754048;
			switch (num)
			{
			default:
			{
				num = (short)1137963456;
				short num2 = num;
				num = (short)783675840;
				int num3;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_10D:
					num = (short)814219264;
					num3 = (int)((IntPtr)num);
					break;
				case 1:
					goto IL_56;
				default:
					num = (short)674562048;
					goto IL_56;
				}
				int num4;
				int length;
				Array array;
				List<double> list;
				for (;;)
				{
					IL_69:
					switch (num3)
					{
					case 0:
					{
						if (num4 >= length)
						{
							num = (short)1687879681;
							num3 = (int)((IntPtr)num);
							continue;
						}
						double item = (double)array.GetValue(num4);
						list.Add(item);
						num4++;
						num = (short)1081016321;
						if (num == 0)
						{
						}
						num = (short)1760624642;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 1:
						return list;
					case 2:
					case 3:
						goto IL_10D;
					}
					break;
				}
				goto IL_D9;
				IL_56:
				num = (short)370409472;
				if (num != 0)
				{
				}
				IL_D9:
				array = (imeasurement2_0.GetXAxisValues() as Array);
				length = array.GetLength(0);
				list = new List<double>(length);
				num4 = 0;
				num = (short)910491651;
				num3 = (int)((IntPtr)num);
				goto IL_69;
			}
			}
		}

		// Token: 0x06000A96 RID: 2710 RVA: 0x000A2260 File Offset: 0x000A0460
		private List<Complex> method_10(IMeasurement2 imeasurement2_0)
		{
			short num = (short)504561665;
			if (num == 0)
			{
			}
			num = (short)1557135360;
			switch (num)
			{
			default:
			{
				num = (short)1232011264;
				num = (short)1696864601;
				short num2 = num;
				num = (short)1451628889;
				int num3;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_14F:
					num = (short)74711040;
					num3 = (int)((IntPtr)num);
					break;
				default:
					num = (short)1400176640;
					if (num != 0)
					{
						goto IL_100;
					}
					goto IL_100;
				}
				int num4;
				int length;
				Array array;
				Array array2;
				List<Complex> list;
				for (;;)
				{
					IL_80:
					switch (num3)
					{
					case 0:
					{
						if (num4 >= length)
						{
							num = (short)1533935617;
							num3 = (int)((IntPtr)num);
							continue;
						}
						double real = (double)((float)array.GetValue(num4));
						double imaginary = (double)((float)array2.GetValue(num4));
						Complex item = new Complex(real, imaginary);
						list.Add(item);
						num4++;
						num = (short)1749155842;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 1:
						return list;
					case 2:
					case 3:
						goto IL_14F;
					}
					break;
				}
				IL_100:
				string name = imeasurement2_0.Name;
				object data = imeasurement2_0.getData(NADataStore.naMeasResult, NADataFormat.naDataFormat_Real);
				object data2 = imeasurement2_0.getData(NADataStore.naMeasResult, NADataFormat.naDataFormat_Imaginary);
				array = (data as Array);
				array2 = (data2 as Array);
				length = array.GetLength(0);
				list = new List<Complex>(length);
				num4 = 0;
				num = (short)1740898307;
				num3 = (int)((IntPtr)num);
				goto IL_80;
			}
			}
		}

		// Token: 0x06000A97 RID: 2711 RVA: 0x000A23D8 File Offset: 0x000A05D8
		private string method_11(string string_2)
		{
			short num = (short)1253900289;
			if (num == 0)
			{
			}
			num = (short)1677262850;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
				{
					num = (short)625123742;
					short num3 = num;
					num = (short)318087582;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_2C;
					}
					goto Block_1;
				}
				case 1:
					goto IL_BE;
				case 2:
					goto IL_24;
				default:
					goto IL_24;
				}
				IL_2C:
				num = (short)14024704;
				num2 = (int)((IntPtr)num);
				continue;
				IL_24:
				if (this.thePna == null)
				{
					goto IL_2C;
				}
				num = (short)1054867456;
				num = (short)340721665;
				num2 = (int)((IntPtr)num);
			}
			Block_1:
			num = (short)1266548736;
			if (num == 0)
			{
			}
			throw new Exception("PNA COM object is null.");
			IL_BE:
			string result = this.thePna.ScpiStringParser.Parse(string_2).Trim().TrimStart(new char[]
			{
				'"'
			}).TrimStart(new char[]
			{
				'+'
			}).TrimEnd(new char[]
			{
				'\n'
			}).TrimEnd(new char[]
			{
				'"'
			});
			string text = this.thePna.ScpiStringParser.Parse("SYST:ERR?");
			if (!text.Contains("No error"))
			{
				throw new Exception(text);
			}
			return result;
		}

		// Token: 0x06000A98 RID: 2712 RVA: 0x000A2524 File Offset: 0x000A0724
		private bool method_12()
		{
			bool result;
			short num;
			for (;;)
			{
				result = false;
				num = (short)1483603970;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						return result;
					case 1:
						goto IL_56;
					case 2:
						if (this.thePna == null)
						{
							num = (short)784269312;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)683016193;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				}
			}
			IL_56:
			try
			{
				string string_ = "CALC:FSIM:LEGacy?";
				result = !Convert.ToBoolean(Convert.ToInt16(this.method_11(string_)));
			}
			catch
			{
			}
			num = (short)162038207;
			short num3 = num;
			num = (short)706773439;
			switch ((num3 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				return result;
			default:
				num = (short)1615462400;
				if (num == 0)
				{
				}
				num = (short)510787585;
				if (num == 0)
				{
				}
				num = (short)475136000;
				return result;
			}
		}

		// Token: 0x06000A99 RID: 2713 RVA: 0x000A2618 File Offset: 0x000A0818
		public override void DeembedChannelS2P(DeembedArgs args)
		{
			short num = (short)641925120;
			switch (num)
			{
			default:
			{
				num = (short)802816027;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					int num4;
					DeembedPorts[] portsConfig;
					switch (num2)
					{
					case 0:
					{
						IFixturing6 fixturing;
						DeembedPorts deembedPorts;
						fixturing.set_StrPort2Pdeembed_S2PFile(deembedPorts.Pna2ndPort, deembedPorts.Network2FilePath);
						fixturing.set_Port2PdeembedCktModel(deembedPorts.Pna2ndPort, NAFixturing2PdeembedCkt.naFix2PD_USER);
						fixturing.set_Reverse2PortAdapter(deembedPorts.Pna2ndPort, true);
						num = (short)2013462539;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 1:
						goto IL_109;
					case 2:
					{
						num = (short)714827207;
						short num3 = num;
						num = (short)1854629319;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_37C;
						default:
							num = (short)840892416;
							if (num != 0)
							{
								goto IL_373;
							}
							goto IL_373;
						}
						break;
					}
					case 3:
					{
						cs afrfinalGatingArg = args.AFRFinalGatingArg;
						this.method_14(afrfinalGatingArg);
						num = (short)1728905234;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 4:
						if (args.EnableExtrapolation)
						{
							num = (short)1983119372;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_373;
					case 5:
						if (args.PortsConfig != null)
						{
							num = (short)107937814;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return;
					case 6:
					{
						DeembedPorts deembedPorts;
						if (deembedPorts.Enable1)
						{
							num = (short)39845905;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 7:
					{
						if (args.PortsConfig.Length == 0)
						{
							num = (short)1595670541;
							num2 = (int)((IntPtr)num);
							continue;
						}
						IFixturing6 fixturing = PnaCom.PnaIFixturing6(this.method_1(args.ChanNum).Fixturing);
						num = (short)1414135812;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 8:
						if (args.ApplyFinalGating)
						{
							num = (short)570753027;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return;
					case 9:
					{
						DeembedPorts deembedPorts;
						if (deembedPorts.Enable1)
						{
							num = (short)186777626;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_1A7;
					}
					case 10:
					{
						DeembedPorts deembedPorts;
						if (deembedPorts.Enable2)
						{
							num = (short)696647709;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_1F4;
					}
					case 11:
						goto IL_18C;
					case 12:
					{
						IFixturing6 fixturing;
						fixturing.EnableSnPDataExtrapolation = true;
						num = (short)1706754050;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 13:
						return;
					case 14:
						if (args.CompensatePower)
						{
							num = (short)664469519;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_1F4;
					case 15:
						num = (short)2007629833;
						num2 = (int)((IntPtr)num);
						continue;
					case 16:
						goto IL_1F4;
					case 17:
					{
						IFixturing6 fixturing;
						DeembedPorts deembedPorts;
						fixturing.set_StrPort2Pdeembed_S2PFile(deembedPorts.Pna1stPort, deembedPorts.Network1FilePath);
						fixturing.set_Port2PdeembedCktModel(deembedPorts.Pna1stPort, NAFixturing2PdeembedCkt.naFix2PD_USER);
						num = (short)1673068572;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 18:
						return;
					case 19:
						goto IL_1A7;
					case 20:
					{
						DeembedPorts deembedPorts;
						if (deembedPorts.Enable2)
						{
							num = (short)2146369537;
							if (num == 0)
							{
							}
							num = (short)77398016;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_18C;
					}
					case 21:
						goto IL_4C8;
					case 22:
						num = (short)1384316935;
						num2 = (int)((IntPtr)num);
						continue;
					case 23:
					{
						IFixturing6 fixturing;
						fixturing.Port2PdeembedState = true;
						fixturing.FixturingState = true;
						num = (short)1990787080;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 24:
						num = (short)1917714432;
						goto IL_109;
					case 25:
					{
						if (num4 >= portsConfig.Length)
						{
							num = (short)226557975;
							num2 = (int)((IntPtr)num);
							continue;
						}
						DeembedPorts deembedPorts = portsConfig[num4];
						num = (short)1927217166;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 26:
					{
						IFixturing6 fixturing;
						DeembedPorts deembedPorts;
						fixturing.set_EnablePowerCompensation(deembedPorts.Pna1stPort, true);
						num = (short)923271187;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 27:
						goto IL_6E;
					case 28:
						break;
					case 29:
					{
						IFixturing6 fixturing;
						DeembedPorts deembedPorts;
						fixturing.set_EnablePowerCompensation(deembedPorts.Pna2ndPort, true);
						num = (short)188088336;
						num2 = (int)((IntPtr)num);
						continue;
					}
					default:
						goto IL_6E;
					}
					num = (short)175636500;
					num2 = (int)((IntPtr)num);
					continue;
					IL_6E:
					if (this.method_12())
					{
						num = (short)1628307477;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)631046149;
					num2 = (int)((IntPtr)num);
					continue;
					IL_109:
					num = (short)2026307609;
					num2 = (int)((IntPtr)num);
					continue;
					IL_18C:
					num4++;
					num = (short)350945304;
					num2 = (int)((IntPtr)num);
					continue;
					IL_1A7:
					num = (short)70844426;
					num2 = (int)((IntPtr)num);
					continue;
					IL_1F4:
					num = (short)468320262;
					num2 = (int)((IntPtr)num);
					continue;
					IL_37C:
					num = (short)1934884865;
					num2 = (int)((IntPtr)num);
					continue;
					IL_373:
					portsConfig = args.PortsConfig;
					num4 = 0;
					goto IL_37C;
				}
				return;
				IL_4C8:
				this.method_13(args);
				return;
			}
			}
		}

		// Token: 0x06000A9A RID: 2714 RVA: 0x000A2AF4 File Offset: 0x000A0CF4
		private void method_13(DeembedArgs deembedArgs_0)
		{
			short num = (short)1878196224;
			switch (num)
			{
			default:
			{
				num = (short)964165656;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					string str;
					string string_;
					string str3;
					DeembedPorts deembedPorts;
					int num4;
					switch (num2)
					{
					case 0:
						string_ = str + ":FILE:EXTRapolate ON";
						this.method_11(string_);
						num = (short)1412956173;
						num2 = (int)((IntPtr)num);
						continue;
					case 1:
						return;
					case 2:
					{
						string str2;
						string_ = str2 + ":FSIM:DRAFt:CIRCuit:NEXT?";
						string text = this.method_11(string_);
						this.hashSet_0.Add(text);
						str = str2 + ":FSIM:DRAFt:CIRCuit" + text;
						string_ = str + ":ADD FILe,2";
						this.method_11(string_);
						num = (short)1678573594;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 3:
					{
						string str2;
						string_ = str2 + ":FSIM:DRAFt:CIRCuit:NEXT?";
						string text2 = this.method_11(string_);
						this.hashSet_0.Add(text2);
						str3 = str2 + ":FSIM:DRAFt:CIRCuit" + text2;
						string_ = str3 + ":ADD FILe,2";
						this.method_11(string_);
						num = (short)2000093204;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 4:
						goto IL_135;
					case 5:
						if (deembedArgs_0.CompensatePower)
						{
							num = (short)549847047;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_27C;
					case 6:
						if (deembedArgs_0.CompensatePower)
						{
							num = (short)383909898;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_14C;
					case 7:
					{
						num = (short)1815110830;
						short num3 = num;
						num = (short)1595892910;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							return;
						default:
						{
							num = (short)80412672;
							if (num == 0)
							{
							}
							string str2;
							string_ = str2 + ":FSIM:POWer:PORT" + Convert.ToString(deembedPorts.Pna2ndPort) + ":COMPensate:STATe ON";
							this.method_11(string_);
							num = (short)271450128;
							num2 = (int)((IntPtr)num);
							continue;
						}
						}
						break;
					}
					case 8:
					{
						cs afrfinalGatingArg = deembedArgs_0.AFRFinalGatingArg;
						this.method_14(afrfinalGatingArg);
						num = (short)1388380161;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 9:
						if (deembedArgs_0.ApplyFinalGating)
						{
							num = (short)831913992;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return;
					case 10:
					{
						string str2;
						string_ = str2 + ":FSIM:POWer:PORT" + Convert.ToString(deembedPorts.Pna1stPort) + ":COMPensate:STATe ON";
						this.method_11(string_);
						num = (short)1443364886;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 11:
						string_ = str3 + ":FILE:EXTRapolate ON";
						this.method_11(string_);
						num = (short)1452474385;
						num2 = (int)((IntPtr)num);
						continue;
					case 12:
					{
						string str2;
						string_ = str2 + ":FSIM:APPLy";
						this.method_11(string_);
						string_ = str2 + ":FSIM:STATe ON";
						this.method_11(string_);
						num = (short)1846280201;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 13:
						break;
					case 14:
						if (deembedPorts.Enable2)
						{
							num = (short)205127682;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_27C;
					case 15:
						return;
					case 16:
						goto IL_27C;
					case 17:
						goto IL_1A2;
					case 18:
						num = (short)1826357267;
						num2 = (int)((IntPtr)num);
						continue;
					case 19:
					{
						if (deembedArgs_0.PortsConfig.Length == 0)
						{
							num = (short)670105615;
							num2 = (int)((IntPtr)num);
							continue;
						}
						string str2 = "CALC" + Convert.ToString(deembedArgs_0.ChanNum);
						string_ = str2 + ":FSIM:DRAFt:DISCard";
						this.method_11(string_);
						DeembedPorts[] portsConfig = deembedArgs_0.PortsConfig;
						num4 = 0;
						num = (short)1209466903;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 20:
						if (deembedArgs_0.EnableExtrapolation)
						{
							num = (short)1818296331;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_1A2;
					case 21:
						if (deembedPorts.Enable1)
						{
							num = (short)1520304131;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_14C;
					case 22:
						goto IL_14C;
					case 23:
						num = (short)480968704;
						goto IL_135;
					case 24:
						goto IL_10A;
					case 25:
					{
						DeembedPorts[] portsConfig;
						if (num4 >= portsConfig.Length)
						{
							num = (short)1651769356;
							num2 = (int)((IntPtr)num);
							continue;
						}
						deembedPorts = portsConfig[num4];
						num = (short)1062338561;
						if (num == 0)
						{
						}
						num = (short)1148125205;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 26:
						if (deembedArgs_0.EnableExtrapolation)
						{
							num = (short)1826553856;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					default:
						goto IL_10A;
					}
					string_ = str + ":FILE '" + deembedPorts.Network2FilePath + "'";
					this.method_11(string_);
					string_ = str + ":VNA:PORTs " + Convert.ToString(deembedPorts.Pna2ndPort);
					this.method_11(string_);
					string_ = str + ":DEVice:PORTs 2,1";
					this.method_11(string_);
					num = (short)591790085;
					num2 = (int)((IntPtr)num);
					continue;
					IL_10A:
					if (deembedArgs_0.PortsConfig != null)
					{
						num = (short)2078081042;
						num2 = (int)((IntPtr)num);
						continue;
					}
					return;
					IL_135:
					num = (short)632815641;
					num2 = (int)((IntPtr)num);
					continue;
					IL_14C:
					num = (short)1243217934;
					num2 = (int)((IntPtr)num);
					continue;
					IL_1A2:
					string_ = str3 + ":FILE '" + deembedPorts.Network1FilePath + "'";
					this.method_11(string_);
					string_ = str3 + ":VNA:PORTs " + Convert.ToString(deembedPorts.Pna1stPort);
					this.method_11(string_);
					num = (short)1396506630;
					num2 = (int)((IntPtr)num);
					continue;
					IL_27C:
					num4++;
					num = (short)180158468;
					num2 = (int)((IntPtr)num);
				}
				return;
			}
			}
		}

		// Token: 0x06000A9B RID: 2715 RVA: 0x000A30C4 File Offset: 0x000A12C4
		private void method_14(cs cs_0)
		{
			short num = (short)1820327936;
			switch (num)
			{
			default:
			{
				num = (short)309133312;
				num = (short)1628045314;
				int num2 = (int)((IntPtr)num);
				int activeChannel;
				int num4;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						return;
					case 1:
						goto IL_FA;
					}
					if (this.method_15(cs_0))
					{
						num = (short)1541962882;
						short num3 = num;
						num = (short)1746828418;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_FA;
						default:
							num = (short)166658048;
							if (num == 0)
							{
							}
							num = (short)1738670080;
							num2 = (int)((IntPtr)num);
							break;
						}
					}
					else
					{
						activeChannel = this.ActiveChannel;
						string strParameter = string.Format("S{0}_{1}", 2, 1);
						int count = this.thePna.Measurements.Count;
						int windowNumber = this.thePna.NAWindows.Count;
						this.thePna.CreateMeasurement(activeChannel, strParameter, 1, windowNumber);
						num4 = count + 1;
						num = (short)1653080065;
						if (num == 0)
						{
						}
						num = (short)1891434497;
						num2 = (int)((IntPtr)num);
					}
				}
				return;
				IL_FA:
				IMeasurement measurement = this.thePna.Measurements.Item(num4);
				IMeasurement2 imeasurement2_ = PnaCom.PnaIMeasurement2(measurement);
				IChannel16 channel = this.method_1(activeChannel);
				channel.Single(true);
				double[] array = this.method_9(imeasurement2_).Select(new Func<double, double>(PnaCom.<>c.<>9.method_4)).ToArray<double>();
				double num5 = array[1] - array[0];
				int num6 = array.Length;
				double num7 = array[num6 - 1];
				double num8 = 7.2E-07 / num7;
				double stop = 5E-07 / num5;
				ITransform2 transform = this.thePna.get_Measurement(num4).Transform as ITransform2;
				transform.Mode = NATransformMode.naTransformLowpassImpulse;
				if (cs_0.k())
				{
					transform.Mode = NATransformMode.naTransformBandpassImpulse;
				}
				transform.Start = 0.0;
				transform.Stop = stop;
				transform.State = true;
				ITrace trace = this.thePna.get_Measurement(num4).Trace;
				this.thePna.get_Measurement(num4).Format = NADataFormat.naDataFormat_Real;
				trace.AutoScale();
				IMarker marker = this.thePna.get_Measurement(num4).get_marker(1);
				marker.Format = NAMarkerFormat.naMarkerFormat_Real;
				marker.SearchMax();
				object obj = marker.get_Value(NAMarkerFormat.naMarkerFormat_Real);
				double stimulus = marker.Stimulus;
				double start;
				if (num5 >= 25.0)
				{
					start = -6.0 * num8;
					stop = 4.0 * stimulus + stimulus / 2.0;
				}
				else
				{
					start = -6.0 * num8;
					stop = 4.0 * stimulus;
				}
				transform.Start = start;
				transform.Stop = stop;
				transform.State = true;
				marker.SearchMax();
				if (cs_0.t())
				{
					string strParameter2 = string.Format("S{0}_{1}", 1, 1);
					int count2 = this.thePna.Measurements.Count;
					int windowNumber = this.thePna.NAWindows.Count + 1;
					this.thePna.CreateMeasurement(activeChannel, strParameter2, 1, windowNumber);
					this.int_0 = windowNumber;
					num4 = count2 + 1;
					Gating gating = this.thePna.get_Measurement(num4).Gating as Gating;
					gating.CoupledParameters = 13;
					gating.Start = start;
					double num9 = (double)cs_0.s();
					gating.Stop = num9 * stimulus;
					gating.State = true;
					ITransform2 transform2 = this.thePna.get_Measurement(num4).Transform as ITransform2;
					transform2.CoupledParameters = 13;
					transform2.Mode = NATransformMode.naTransformLowpassImpulse;
					if (cs_0.k())
					{
						transform.Mode = NATransformMode.naTransformBandpassImpulse;
					}
					transform2.Start = start;
					transform2.Stop = stop;
					transform2.State = true;
					channel.Single(true);
					ITrace trace2 = this.thePna.get_Measurement(num4).Trace;
					this.thePna.get_Measurement(num4).Format = NADataFormat.naDataFormat_Real;
					trace2.AutoScale();
					string strParameter3 = string.Format("S{0}_{1}", 2, 2);
					int count3 = this.thePna.Measurements.Count;
					this.thePna.CreateMeasurement(activeChannel, strParameter3, 1, windowNumber);
					num4 = count3 + 1;
					Gating gating2 = this.thePna.get_Measurement(num4).Gating as Gating;
					gating2.CoupledParameters = 13;
					gating2.Start = start;
					num9 = (double)cs_0.s();
					gating2.Stop = num9 * stimulus;
					gating2.State = true;
					ITransform2 transform3 = this.thePna.get_Measurement(num4).Transform as ITransform2;
					transform3.CoupledParameters = 13;
					transform3.Mode = NATransformMode.naTransformLowpassImpulse;
					if (cs_0.k())
					{
						transform.Mode = NATransformMode.naTransformBandpassImpulse;
					}
					transform3.Start = 0.0;
					transform3.Stop = stop;
					transform3.State = true;
					channel.Single(true);
					ITrace trace3 = this.thePna.get_Measurement(num4).Trace;
					this.thePna.get_Measurement(num4).Format = NADataFormat.naDataFormat_Real;
					trace3.AutoScale();
				}
				else
				{
					Gating gating3 = this.thePna.get_Measurement(num4).Gating as Gating;
					gating3.CoupledParameters = 15;
					gating3.Start = start;
					double num10 = (double)cs_0.s();
					gating3.Stop = num10 * stimulus;
					gating3.State = true;
				}
				this.bool_0 = true;
				measurement.Delete();
				return;
			}
			}
		}

		// Token: 0x06000A9C RID: 2716 RVA: 0x000A3604 File Offset: 0x000A1804
		private bool method_15(cs cs_0)
		{
			short num;
			bool result;
			double stop;
			double start;
			int num4;
			int windowNumber;
			IMeasurement measurement2;
			for (;;)
			{
				num = (short)402718720;
				switch (num)
				{
				}
				for (;;)
				{
					result = false;
					num = (short)475070465;
					if (num != 0)
					{
					}
					num = (short)668860442;
					int num2 = (int)((IntPtr)num);
					for (;;)
					{
						object arg2;
						ITransform2 transform;
						IMarker marker;
						double stimulus;
						int activeChannel;
						int num5;
						switch (num2)
						{
						case 0:
							PnaCom.Class15.callSite_0 = CallSite<Func<CallSite, object, double>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(double), typeof(PnaCom)));
							num = (short)1948188687;
							num2 = (int)((IntPtr)num);
							continue;
						case 1:
							num = (short)1157693444;
							num2 = (int)((IntPtr)num);
							continue;
						case 2:
						{
							object arg;
							double num3 = Math.Abs(PnaCom.Class15.callSite_0.Target(PnaCom.Class15.callSite_0, arg));
							if (PnaCom.Class15.callSite_1 == null)
							{
								PnaCom.Class15.callSite_1 = CallSite<Func<CallSite, object, double>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(double), typeof(PnaCom)));
							}
							if (num3 > PnaCom.Class15.callSite_1.Target(PnaCom.Class15.callSite_1, arg2))
							{
								num = (short)528351251;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_9D;
						}
						case 3:
						{
							NACalType nacalType;
							if (nacalType == NACalType.naCalType_OnePort)
							{
								num = (short)1783103508;
								num2 = (int)((IntPtr)num);
								continue;
							}
							num = (short)102826002;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 4:
						{
							IMeasurement2 measurement;
							this.method_9(measurement).Select(new Func<double, double>(PnaCom.<>c.<>9.method_5)).ToArray<double>();
							stop = 5E-09;
							start = -2E-10;
							transform = (this.thePna.get_Measurement(num4).Transform as ITransform2);
							transform.Mode = NATransformMode.naTransformLowpassImpulse;
							num = (short)678035484;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 5:
							goto IL_4D2;
						case 6:
							goto IL_757;
						case 7:
						{
							NACalType nacalType;
							if (nacalType != NACalType.naCalType_Response_Open)
							{
								num = (short)1480785936;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_4D2;
						}
						case 8:
						case 23:
							goto IL_9D;
						case 9:
						{
							NACalType nacalType;
							if (nacalType != NACalType.naCalType_OnePort)
							{
								num = (short)674037785;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_4D2;
						}
						case 10:
							num = (short)468779038;
							num2 = (int)((IntPtr)num);
							continue;
						case 11:
						{
							NACalType nacalType;
							if (nacalType != NACalType.naCalType_Response_Short)
							{
								num = (short)474284042;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_4D2;
						}
						case 12:
							PnaCom.Class15.callSite_2 = CallSite<Func<CallSite, object, double>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(double), typeof(PnaCom)));
							num = (short)1236336675;
							num2 = (int)((IntPtr)num);
							continue;
						case 13:
							goto IL_243;
						case 14:
							if (cs_0.p() == 3)
							{
								num = (short)428277789;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_17C;
						case 15:
							goto IL_1A5;
						case 16:
							num = (short)978649099;
							num2 = (int)((IntPtr)num);
							continue;
						case 17:
							transform.Mode = NATransformMode.naTransformBandpassImpulse;
							num = (short)268959757;
							num2 = (int)((IntPtr)num);
							continue;
						case 18:
						{
							NACalType nacalType;
							if (nacalType == NACalType.naCalType_Response_Short)
							{
								num = (short)1052770341;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_9D;
						}
						case 19:
							stimulus = marker.Stimulus;
							num = (short)1549533192;
							num2 = (int)((IntPtr)num);
							continue;
						case 20:
						{
							marker.SearchMin();
							object arg = marker.get_Value(NAMarkerFormat.naMarkerFormat_Real);
							num = (short)1080295457;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 21:
							if (cs_0.p() == 2)
							{
								num = (short)620429336;
								num2 = (int)((IntPtr)num);
								continue;
							}
							num = (short)97976334;
							num2 = (int)((IntPtr)num);
							continue;
						case 22:
							stimulus = marker.Stimulus;
							num = (short)151453719;
							num2 = (int)((IntPtr)num);
							continue;
						case 24:
						{
							NACalType nacalType = NACalType.naCalType_Response_Open;
							num = (short)605683746;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 25:
							num = (short)666632199;
							num2 = (int)((IntPtr)num);
							continue;
						case 26:
						{
							if (cs_0.p() == 1)
							{
								num = (short)1042874404;
								num2 = (int)((IntPtr)num);
								continue;
							}
							activeChannel = this.ActiveChannel;
							string strParameter = string.Format("S{0}_{1}", 1, 1);
							int count = this.thePna.Measurements.Count;
							num5 = this.thePna.NAWindows.Count + 1;
							this.thePna.CreateMeasurement(activeChannel, strParameter, 1, num5);
							windowNumber = num5;
							num4 = count + 1;
							measurement2 = this.thePna.Measurements.Item(num4);
							IMeasurement2 measurement = PnaCom.PnaIMeasurement2(measurement2);
							IChannel16 channel = this.method_1(activeChannel);
							NACalType nacalType = measurement.CalibrationType;
							num = (short)1524039701;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 27:
							goto IL_72B;
						case 28:
							if (cs_0.k())
							{
								num = (short)1540816913;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_243;
						case 29:
						{
							NACalType nacalType = NACalType.naCalType_Response_Short;
							num = (short)341114911;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 30:
						{
							IChannel16 channel;
							if (channel.BalancedTopology.DUTTopology == NADUTTopology.naBal)
							{
								num = (short)436535301;
								num2 = (int)((IntPtr)num);
								continue;
							}
							int windowNumber2 = num5 + 1;
							this.thePna.NAWindows.Remove(windowNumber2);
							num = (short)443547675;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 31:
						case 34:
							goto IL_17C;
						case 32:
							if (PnaCom.Class15.callSite_2 == null)
							{
								num = (short)382599180;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_16B;
						case 33:
							if (PnaCom.Class15.callSite_0 == null)
							{
								num = (short)852295680;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_1A5;
						case 35:
							goto IL_16B;
						case 36:
							return result;
						case 37:
						{
							marker.SearchMin();
							object arg3 = marker.get_Value(NAMarkerFormat.naMarkerFormat_Real);
							num = (short)1650786336;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 38:
						{
							object arg3;
							double num6 = Math.Abs(PnaCom.Class15.callSite_2.Target(PnaCom.Class15.callSite_2, arg3));
							if (PnaCom.Class15.callSite_3 == null)
							{
								PnaCom.Class15.callSite_3 = CallSite<Func<CallSite, object, double>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(double), typeof(PnaCom)));
							}
							if (num6 > PnaCom.Class15.callSite_3.Target(PnaCom.Class15.callSite_3, arg2))
							{
								num = (short)1344012310;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_9D;
						}
						}
						break;
						IL_9D:
						string strParameter2 = string.Format("S{0}_{1}", 1, 1);
						int count2 = this.thePna.Measurements.Count;
						num5 = this.thePna.NAWindows.Count + 1;
						this.thePna.CreateMeasurement(activeChannel, strParameter2, 1, num5);
						this.int_0 = num5;
						num4 = count2 + 1;
						Gating gating = this.thePna.get_Measurement(num4).Gating as Gating;
						gating.CoupledParameters = 13;
						gating.Start = start;
						double num7 = (double)cs_0.s();
						gating.Stop = num7 * stimulus;
						gating.State = true;
						num = (short)800784390;
						num2 = (int)((IntPtr)num);
						continue;
						IL_16B:
						num = (short)1167458342;
						num2 = (int)((IntPtr)num);
						continue;
						IL_17C:
						num = (short)1946681353;
						num2 = (int)((IntPtr)num);
						continue;
						IL_1A5:
						num = (short)1500577794;
						num2 = (int)((IntPtr)num);
						continue;
						IL_243:
						num = (short)1348796416;
						transform.State = true;
						ITrace trace = this.thePna.get_Measurement(num4).Trace;
						this.thePna.get_Measurement(num4).Format = NADataFormat.naDataFormat_Real;
						trace.AutoScale();
						marker = this.thePna.get_Measurement(num4).get_marker(1);
						marker.Format = NAMarkerFormat.naMarkerFormat_Real;
						marker.SearchMax();
						arg2 = marker.get_Value(NAMarkerFormat.naMarkerFormat_Real);
						stimulus = marker.Stimulus;
						num = (short)1152253955;
						num2 = (int)((IntPtr)num);
						continue;
						IL_4D2:
						result = true;
						num = (short)192610305;
						num2 = (int)((IntPtr)num);
					}
				}
				IL_72B:
				num = (short)668995948;
				short num8 = num;
				num = (short)1995051372;
				switch ((num8 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					continue;
				}
				break;
			}
			goto IL_7F1;
			IL_757:
			ITransform2 transform2 = this.thePna.get_Measurement(num4).Transform as ITransform2;
			transform2.CoupledParameters = 13;
			transform2.Mode = NATransformMode.naTransformLowpassStep;
			if (cs_0.k())
			{
				ITransform2 transform;
				transform.Mode = NATransformMode.naTransformBandpassImpulse;
			}
			transform2.Start = start;
			transform2.Stop = stop;
			transform2.State = true;
			ITrace trace2 = this.thePna.get_Measurement(num4).Trace;
			this.thePna.get_Measurement(num4).Format = NADataFormat.naDataFormat_Real;
			trace2.AutoScale();
			this.bool_0 = true;
			measurement2.Delete();
			this.thePna.NAWindows.Remove(windowNumber);
			return true;
			IL_7F1:
			num = (short)1552547840;
			if (num == 0)
			{
			}
			return result;
		}

		// Token: 0x06000A9D RID: 2717 RVA: 0x000A3E14 File Offset: 0x000A2014
		public override void DeembedChannelS4P(DeembedArgs args)
		{
			short num = (short)694026240;
			switch (num)
			{
			default:
			{
				num = (short)330694666;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					bool flag2;
					short num4;
					short num5;
					short num6;
					short num7;
					int num8;
					DeembedPorts[] portsConfig;
					switch (num2)
					{
					case 0:
					{
						DeembedPorts deembedPorts;
						if (deembedPorts.Pna1stPort > 0)
						{
							num = (short)1196556330;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_520;
					}
					case 1:
					{
						DeembedPorts deembedPorts;
						IFixturing6 fixturing;
						fixturing.set_EnablePowerCompensation(deembedPorts.Pna1stPort, true);
						fixturing.set_EnablePowerCompensation(deembedPorts.Pna3rdPort, true);
						num = (short)344981510;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 2:
					{
						bool flag = true;
						num = (short)1481703439;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 3:
					{
						DeembedPorts deembedPorts;
						if (deembedPorts.Enable1)
						{
							num = (short)1065615364;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 4:
					{
						IFixturing6 fixturing;
						fixturing.NetworkPortMap(1, 1, 3, 2, 4);
						DeembedPorts deembedPorts;
						fixturing.set_Embed4PortNetworkFilename(1, deembedPorts.Network1FilePath);
						fixturing.set_Embed4PortNetworkMode(1, NA4PortEmbedNetworkMode.naDEEMBED_NETWORK);
						num = (short)702349360;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 5:
					{
						IFixturing6 fixturing;
						fixturing.NetworkPortMap(2, 2, 4, 1, 3);
						DeembedPorts deembedPorts;
						fixturing.set_Embed4PortNetworkFilename(2, deembedPorts.Network2FilePath);
						fixturing.set_Embed4PortNetworkMode(2, NA4PortEmbedNetworkMode.naDEEMBED_NETWORK);
						num = (short)633667608;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 6:
						goto IL_5ED;
					case 7:
						goto IL_3C6;
					case 8:
						num = (short)1043202093;
						num2 = (int)((IntPtr)num);
						continue;
					case 9:
					{
						DeembedPorts deembedPorts;
						if (deembedPorts.Enable1)
						{
							num = (short)1762328577;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_5ED;
					}
					case 10:
						goto IL_597;
					case 11:
						if (flag2)
						{
							num = (short)1646788645;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_7E5;
					case 12:
					{
						DeembedPorts deembedPorts;
						if (deembedPorts.Pna2ndPort > 0)
						{
							num = (short)886439959;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_520;
					}
					case 13:
						return;
					case 14:
					{
						DeembedPorts deembedPorts;
						if (deembedPorts.Pna4thPort > 0)
						{
							num = (short)1191247874;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_520;
					}
					case 15:
					case 20:
						goto IL_82;
					case 16:
						return;
					case 17:
					{
						DeembedPorts deembedPorts;
						if (deembedPorts.Pna3rdPort > 0)
						{
							num = (short)1353842722;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_520;
					}
					case 18:
					{
						if (args.PortsConfig.Length == 0)
						{
							num = (short)1608581133;
							num2 = (int)((IntPtr)num);
							continue;
						}
						IFixturing6 fixturing = PnaCom.PnaIFixturing6(this.method_1(args.ChanNum).Fixturing);
						num = (short)1917911066;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 19:
					{
						num = (short)2117436121;
						short num3 = num;
						num = (short)1354924761;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							return;
						default:
						{
							num = (short)538640384;
							if (num == 0)
							{
							}
							DeembedPorts deembedPorts;
							if (deembedPorts.Enable2)
							{
								num = (short)984416292;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_131;
						}
						}
						break;
					}
					case 21:
						goto IL_169;
					case 22:
						if (args.ApplyFinalGating)
						{
							num = (short)1295319078;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return;
					case 23:
						num = (short)2046165006;
						num2 = (int)((IntPtr)num);
						continue;
					case 24:
						goto IL_336;
					case 25:
						if (args.CompensatePower)
						{
							num = (short)813498401;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_131;
					case 26:
						if (args.EnableExtrapolation)
						{
							num = (short)1277034527;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_3C6;
					case 27:
					{
						bool flag;
						if (flag)
						{
							num = (short)584515625;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)988807179;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 28:
					case 44:
					{
						IFixturing6 fixturing;
						fixturing.set_Embed4PortList(num4, num5, num6, num7);
						num = (short)1085014041;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 29:
						if (args.PortsConfig != null)
						{
							num = (short)1274806315;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return;
					case 30:
					{
						DeembedPorts deembedPorts;
						if (deembedPorts.Enable2)
						{
							num = (short)961937413;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_336;
					}
					case 31:
					{
						IFixturing6 fixturing;
						fixturing.EnableSnPDataExtrapolation = true;
						num = (short)1360527361;
						if (num == 0)
						{
						}
						num = (short)430505991;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 32:
					{
						IFixturing6 fixturing;
						fixturing.Embed4PortState = true;
						fixturing.FixturingState = true;
						num = (short)2020605974;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 33:
						num = (short)1659568137;
						num2 = (int)((IntPtr)num);
						continue;
					case 34:
						num = (short)451870732;
						num2 = (int)((IntPtr)num);
						continue;
					case 35:
					{
						if (num8 >= portsConfig.Length)
						{
							num = (short)1961164832;
							num2 = (int)((IntPtr)num);
							continue;
						}
						DeembedPorts deembedPorts = portsConfig[num8];
						bool flag = false;
						flag2 = false;
						num = (short)1205075968;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 36:
					{
						DeembedPorts deembedPorts;
						IFixturing6 fixturing;
						fixturing.set_EnablePowerCompensation(deembedPorts.Pna2ndPort, true);
						fixturing.set_EnablePowerCompensation(deembedPorts.Pna4thPort, true);
						num = (short)1118175272;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 37:
					{
						IFixturing6 fixturing;
						fixturing.Embed4PortTopology = NA4PortEmbedTopology.naTOPOLOGY_A;
						DeembedPorts deembedPorts;
						num4 = deembedPorts.Pna1stPort;
						num5 = deembedPorts.Pna3rdPort;
						List<short> list = new List<short>();
						list.Add(1);
						list.Add(2);
						list.Add(3);
						list.Add(4);
						list.Remove(num4);
						list.Remove(num5);
						num6 = list[0];
						num7 = list[1];
						num = (short)1309671452;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 38:
					{
						cs afrfinalGatingArg = args.AFRFinalGatingArg;
						this.method_16(afrfinalGatingArg, (int)num4, (int)num5, (int)num6, (int)num7);
						num = (short)290848784;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 39:
					{
						DeembedPorts deembedPorts;
						if (deembedPorts.Pna2ndPort >= 1)
						{
							num = (short)1099431944;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_169;
					}
					case 40:
						goto IL_131;
					case 41:
					{
						num = (short)2087714816;
						IFixturing6 fixturing;
						fixturing.Embed4PortTopology = NA4PortEmbedTopology.naTOPOLOGY_C;
						DeembedPorts deembedPorts;
						num4 = deembedPorts.Pna1stPort;
						num5 = deembedPorts.Pna3rdPort;
						num6 = deembedPorts.Pna2ndPort;
						num7 = deembedPorts.Pna4thPort;
						num = (short)1374421036;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 42:
						num = (short)680722449;
						num2 = (int)((IntPtr)num);
						continue;
					case 43:
						num = (short)1711407122;
						num2 = (int)((IntPtr)num);
						continue;
					case 45:
					{
						DeembedPorts deembedPorts;
						if (deembedPorts.Pna4thPort < 1)
						{
							num = (short)1654456341;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_82;
					}
					case 46:
					case 47:
						num = (short)1657733155;
						num2 = (int)((IntPtr)num);
						continue;
					case 48:
						break;
					case 49:
						goto IL_7F2;
					default:
						goto IL_597;
					}
					num = (short)1369636894;
					num2 = (int)((IntPtr)num);
					continue;
					IL_82:
					num = (short)900005915;
					num2 = (int)((IntPtr)num);
					continue;
					IL_131:
					num = (short)1450704899;
					num2 = (int)((IntPtr)num);
					continue;
					IL_169:
					flag2 = true;
					num = (short)301400084;
					num2 = (int)((IntPtr)num);
					continue;
					IL_336:
					num8++;
					num = (short)180420655;
					num2 = (int)((IntPtr)num);
					continue;
					IL_3C6:
					num4 = 1;
					num5 = 2;
					num6 = 3;
					num7 = 4;
					portsConfig = args.PortsConfig;
					num8 = 0;
					num = (short)948961326;
					num2 = (int)((IntPtr)num);
					continue;
					IL_520:
					num = (short)41287719;
					num2 = (int)((IntPtr)num);
					continue;
					IL_597:
					if (this.method_12())
					{
						num = (short)334495793;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)1712193565;
					num2 = (int)((IntPtr)num);
					continue;
					IL_5ED:
					num = (short)712835091;
					num2 = (int)((IntPtr)num);
				}
				IL_7E5:
				throw new Exception("Can NOT figure out 4-port de-embedding topology.");
				IL_7F2:
				this.method_18(args);
				return;
			}
			}
		}

		// Token: 0x06000A9E RID: 2718 RVA: 0x000A461C File Offset: 0x000A281C
		private void method_16(cs cs_0, int int_1, int int_2, int int_3, int int_4)
		{
			short num = (short)708706304;
			switch (num)
			{
			default:
			{
				num = (short)375717893;
				int num2 = (int)((IntPtr)num);
				int activeChannel;
				int num4;
				for (;;)
				{
					num = (short)262682157;
					short num3 = num;
					num = (short)537736749;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						return;
					case 1:
						break;
					default:
						num = (short)2130051072;
						break;
					}
					num = (short)1616642049;
					if (num == 0)
					{
					}
					num = (short)1059520512;
					if (num == 0)
					{
					}
					switch (num2)
					{
					case 0:
						return;
					case 1:
						break;
					case 2:
						goto IL_1B0;
					case 3:
						if (!this.method_8(activeChannel, int_1, int_3, int_2, int_4))
						{
							num = (short)236257284;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					case 4:
						this.method_5(activeChannel);
						this.method_6(activeChannel, new PnaDUTTopology
						{
							Topology = NADUTTopology.naBalBal,
							BB_BalPort1Positive = int_1,
							BB_BalPort1Negative = int_2,
							BB_BalPort2Positive = int_3,
							BB_BalPort2Negative = int_4
						});
						num = (short)1998520321;
						num2 = (int)((IntPtr)num);
						continue;
					case 5:
						goto IL_135;
					default:
						goto IL_135;
					}
					int count = this.thePna.Measurements.Count;
					string strParameter = "bbal:Sdd21";
					this.thePna.CreateMeasurement(activeChannel, strParameter, 1, 0);
					num4 = count + 1;
					num = (short)1966800898;
					num2 = (int)((IntPtr)num);
					continue;
					IL_135:
					if (this.method_17(cs_0, int_1, int_2))
					{
						num = (short)1520893952;
						num2 = (int)((IntPtr)num);
					}
					else
					{
						activeChannel = this.ActiveChannel;
						num = (short)1736245251;
						num2 = (int)((IntPtr)num);
					}
				}
				IL_1B0:
				IMeasurement measurement = this.thePna.Measurements.Item(num4);
				IMeasurement2 imeasurement2_ = PnaCom.PnaIMeasurement2(measurement);
				IChannel16 channel = this.method_1(activeChannel);
				channel.Single(true);
				double[] array = this.method_9(imeasurement2_).Select(new Func<double, double>(PnaCom.<>c.<>9.method_6)).ToArray<double>();
				double num5 = array[1] - array[0];
				int num6 = array.Length;
				double num7 = array[num6 - 1];
				double num8 = 7.2E-07 / num7;
				double stop = 5E-07 / num5;
				ITransform2 transform = this.thePna.get_Measurement(num4).Transform as ITransform2;
				transform.Mode = NATransformMode.naTransformLowpassImpulse;
				if (cs_0.k())
				{
					transform.Mode = NATransformMode.naTransformBandpassImpulse;
				}
				transform.Start = 0.0;
				transform.Stop = stop;
				transform.State = true;
				ITrace trace = this.thePna.get_Measurement(num4).Trace;
				this.thePna.get_Measurement(num4).Format = NADataFormat.naDataFormat_Real;
				trace.AutoScale();
				IMarker marker = this.thePna.get_Measurement(num4).get_marker(1);
				marker.Format = NAMarkerFormat.naMarkerFormat_Real;
				marker.SearchMax();
				object obj = marker.get_Value(NAMarkerFormat.naMarkerFormat_Real);
				double stimulus = marker.Stimulus;
				double start;
				if (num5 >= 25.0)
				{
					start = -6.0 * num8;
					stop = 4.0 * stimulus + stimulus / 2.0;
				}
				else
				{
					start = -6.0 * num8;
					stop = 4.0 * stimulus;
				}
				if (cs_0.t())
				{
					string strParameter2 = "bbal:Sdd11";
					int count2 = this.thePna.Measurements.Count;
					int windowNumber = this.thePna.NAWindows.Count + 1;
					this.thePna.CreateMeasurement(activeChannel, strParameter2, 1, windowNumber);
					this.int_0 = windowNumber;
					num4 = count2 + 1;
					Gating gating = this.thePna.get_Measurement(num4).Gating as Gating;
					gating.CoupledParameters = 13;
					gating.Start = start;
					double num9 = (double)cs_0.s();
					gating.Stop = num9 * stimulus;
					gating.State = true;
					ITransform2 transform2 = this.thePna.get_Measurement(num4).Transform as ITransform2;
					transform2.CoupledParameters = 13;
					transform2.Mode = NATransformMode.naTransformLowpassImpulse;
					if (cs_0.k())
					{
						transform2.Mode = NATransformMode.naTransformBandpassImpulse;
					}
					transform2.Start = start;
					transform2.Stop = stop;
					transform2.State = true;
					channel.Single(true);
					ITrace trace2 = this.thePna.get_Measurement(num4).Trace;
					this.thePna.get_Measurement(num4).Format = NADataFormat.naDataFormat_Real;
					trace2.AutoScale();
					string strParameter3 = "bbal:Sdd22";
					int count3 = this.thePna.Measurements.Count;
					this.thePna.CreateMeasurement(activeChannel, strParameter3, 1, windowNumber);
					num4 = count3 + 1;
					Gating gating2 = this.thePna.get_Measurement(num4).Gating as Gating;
					gating2.CoupledParameters = 13;
					gating2.Start = start;
					num9 = (double)cs_0.s();
					gating2.Stop = num9 * stimulus;
					gating2.State = true;
					ITransform2 transform3 = this.thePna.get_Measurement(num4).Transform as ITransform2;
					transform3.CoupledParameters = 13;
					transform3.Mode = NATransformMode.naTransformLowpassImpulse;
					if (cs_0.k())
					{
						transform3.Mode = NATransformMode.naTransformBandpassImpulse;
					}
					transform3.Start = start;
					transform3.Stop = stop;
					transform3.State = true;
					channel.Single(true);
					ITrace trace3 = this.thePna.get_Measurement(num4).Trace;
					this.thePna.get_Measurement(num4).Format = NADataFormat.naDataFormat_Real;
					trace3.AutoScale();
				}
				else
				{
					Gating gating3 = this.thePna.get_Measurement(num4).Gating as Gating;
					gating3.CoupledParameters = 15;
					gating3.Start = start;
					double num10 = (double)cs_0.s();
					gating3.Stop = num10 * stimulus;
					gating3.State = true;
				}
				this.bool_0 = true;
				measurement.Delete();
				return;
			}
			}
		}

		// Token: 0x06000A9F RID: 2719 RVA: 0x000A4BC8 File Offset: 0x000A2DC8
		private bool method_17(cs cs_0, int int_1, int int_2)
		{
			short num = (short)1965752320;
			switch (num)
			{
			}
			bool result;
			double stop;
			double start;
			int num4;
			ITransform2 transform;
			int num5;
			int windowNumber;
			IMeasurement measurement2;
			for (;;)
			{
				result = false;
				num = (short)1361838120;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					object arg;
					object arg2;
					IMarker marker;
					int activeChannel;
					double num6;
					double stimulus;
					switch (num2)
					{
					case 0:
					{
						double num3 = Math.Abs(PnaCom.Class16.callSite_0.Target(PnaCom.Class16.callSite_0, arg));
						if (PnaCom.Class16.callSite_1 == null)
						{
							PnaCom.Class16.callSite_1 = CallSite<Func<CallSite, object, double>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(double), typeof(PnaCom)));
						}
						if (num3 > PnaCom.Class16.callSite_1.Target(PnaCom.Class16.callSite_1, arg2))
						{
							num = (short)2107637799;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_215;
					}
					case 1:
						goto IL_86A;
					case 2:
					{
						marker.SearchMin();
						object arg3 = marker.get_Value(NAMarkerFormat.naMarkerFormat_Real);
						num = (short)1998979084;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 3:
						if (cs_0.k())
						{
							num = (short)1948712989;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_EE;
					case 4:
					{
						IMeasurement2 measurement;
						this.method_9(measurement).Select(new Func<double, double>(PnaCom.<>c.<>9.method_7)).ToArray<double>();
						stop = 5E-09;
						start = -2E-10;
						transform = (this.thePna.get_Measurement(num4).Transform as ITransform2);
						transform.Mode = NATransformMode.naTransformLowpassImpulse;
						num = (short)298713091;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 5:
						if (cs_0.p() == 3)
						{
							num = (short)391708698;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_168;
					case 6:
						goto IL_371;
					case 7:
					{
						NACalType nacalType;
						if (nacalType == NACalType.naCalType_TwoPort_TRL)
						{
							num = (short)1579679759;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1469448222;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 8:
						PnaCom.Class16.callSite_0 = CallSite<Func<CallSite, object, double>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(double), typeof(PnaCom)));
						num = (short)869662731;
						num2 = (int)((IntPtr)num);
						continue;
					case 9:
						goto IL_5FD;
					case 10:
						return result;
					case 11:
						goto IL_3AD;
					case 12:
						if (PnaCom.Class16.callSite_2 == null)
						{
							num = (short)809435150;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_5FD;
					case 13:
					{
						ITransform2 transform2 = this.thePna.get_Measurement(num4).Transform as ITransform2;
						transform2.CoupledParameters = 13;
						transform2.Mode = NATransformMode.naTransformLowpassStep;
						if (cs_0.k())
						{
							transform.Mode = NATransformMode.naTransformBandpassImpulse;
						}
						transform2.Start = start;
						transform2.Stop = stop;
						transform2.State = true;
						ITrace trace = this.thePna.get_Measurement(num4).Trace;
						this.thePna.get_Measurement(num4).Format = NADataFormat.naDataFormat_Real;
						trace.AutoScale();
						string strParameter = string.Format("S{0}_{1}", int_2, int_2);
						int count = this.thePna.Measurements.Count;
						this.thePna.CreateMeasurement(activeChannel, strParameter, 1, num5);
						num4 = count + 1;
						Gating gating = this.thePna.get_Measurement(num4).Gating as Gating;
						gating.CoupledParameters = 13;
						gating.Start = start;
						num6 = (double)cs_0.s();
						gating.Stop = num6 * stimulus;
						gating.State = true;
						num = (short)656474113;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 14:
						PnaCom.Class16.callSite_2 = CallSite<Func<CallSite, object, double>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(double), typeof(PnaCom)));
						num = (short)1935015945;
						num2 = (int)((IntPtr)num);
						continue;
					case 15:
						num = (short)1937440768;
						goto IL_46F;
					case 16:
						num = (short)748486676;
						num2 = (int)((IntPtr)num);
						continue;
					case 17:
					{
						NACalType nacalType;
						if (nacalType != NACalType.naCalType_TwoPort_SOLT)
						{
							num = (short)177405976;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_46F;
					}
					case 18:
					{
						NACalType nacalType;
						if (nacalType == NACalType.naCalType_TwoPort_SOLT)
						{
							goto IL_371;
						}
						num = (short)89323086;
						short num7 = num;
						num = (short)1043920462;
						switch ((num7 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_168;
						default:
							num = (short)1068367872;
							if (num == 0)
							{
							}
							num = (short)954007580;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 19:
					{
						NACalType nacalType = NACalType.naCalType_Response_Open;
						num = (short)1614479397;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 20:
					{
						num = (short)1895432193;
						if (num == 0)
						{
						}
						NACalType nacalType;
						if (nacalType != NACalType.naCalType_Response_Open)
						{
							num = (short)1629028387;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_371;
					}
					case 21:
						stimulus = marker.Stimulus;
						num = (short)1836515359;
						num2 = (int)((IntPtr)num);
						continue;
					case 22:
						if (PnaCom.Class16.callSite_0 == null)
						{
							num = (short)1097924616;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_3AD;
					case 23:
					case 37:
						goto IL_168;
					case 24:
						num = (short)1935998983;
						num2 = (int)((IntPtr)num);
						continue;
					case 25:
					{
						NACalType nacalType;
						if (nacalType != NACalType.naCalType_TwoPort_TRL)
						{
							num = (short)1011023888;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_371;
					}
					case 26:
					{
						NACalType nacalType = NACalType.naCalType_Response_Short;
						num = (short)1072365591;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 27:
						if (cs_0.p() == 2)
						{
							num = (short)31391763;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)858128389;
						num2 = (int)((IntPtr)num);
						continue;
					case 28:
						num = (short)1070071833;
						num2 = (int)((IntPtr)num);
						continue;
					case 29:
						transform.Mode = NATransformMode.naTransformBandpassImpulse;
						num = (short)548143142;
						num2 = (int)((IntPtr)num);
						continue;
					case 30:
					{
						NACalType nacalType;
						if (nacalType == NACalType.naCalType_Response_Short)
						{
							num = (short)842334210;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_215;
					}
					case 31:
					case 32:
						goto IL_215;
					case 33:
						this.method_1(activeChannel);
						num = (short)1966800900;
						num2 = (int)((IntPtr)num);
						continue;
					case 34:
					{
						object arg3;
						double num8 = Math.Abs(PnaCom.Class16.callSite_2.Target(PnaCom.Class16.callSite_2, arg3));
						if (PnaCom.Class16.callSite_3 == null)
						{
							PnaCom.Class16.callSite_3 = CallSite<Func<CallSite, object, double>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(double), typeof(PnaCom)));
						}
						if (num8 > PnaCom.Class16.callSite_3.Target(PnaCom.Class16.callSite_3, arg2))
						{
							num = (short)293077013;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_215;
					}
					case 35:
						num = (short)1947467812;
						num2 = (int)((IntPtr)num);
						continue;
					case 36:
					{
						NACalType nacalType;
						if (nacalType == NACalType.naCalType_Response_Short)
						{
							num = (short)1501298694;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_906;
					}
					case 38:
						goto IL_EE;
					case 39:
						stimulus = marker.Stimulus;
						num = (short)1536163872;
						num2 = (int)((IntPtr)num);
						continue;
					case 40:
					{
						if (cs_0.p() == 1)
						{
							num = (short)1847787530;
							num2 = (int)((IntPtr)num);
							continue;
						}
						activeChannel = this.ActiveChannel;
						string strParameter2 = string.Format("S{0}_{1}", int_1, int_1);
						int count2 = this.thePna.Measurements.Count;
						num5 = this.thePna.NAWindows.Count + 1;
						this.thePna.CreateMeasurement(activeChannel, strParameter2, 1, num5);
						windowNumber = num5;
						num4 = count2 + 1;
						measurement2 = this.thePna.Measurements.Item(num4);
						IMeasurement2 measurement = PnaCom.PnaIMeasurement2(measurement2);
						NACalType nacalType = measurement.CalibrationType;
						num = (short)393084955;
						num2 = (int)((IntPtr)num);
						continue;
					}
					}
					break;
					IL_EE:
					transform.State = true;
					ITrace trace2 = this.thePna.get_Measurement(num4).Trace;
					this.thePna.get_Measurement(num4).Format = NADataFormat.naDataFormat_Real;
					trace2.AutoScale();
					marker = this.thePna.get_Measurement(num4).get_marker(1);
					marker.Format = NAMarkerFormat.naMarkerFormat_Real;
					marker.SearchMax();
					arg2 = marker.get_Value(NAMarkerFormat.naMarkerFormat_Real);
					stimulus = marker.Stimulus;
					num = (short)1144717329;
					num2 = (int)((IntPtr)num);
					continue;
					IL_168:
					num = (short)1848180754;
					num2 = (int)((IntPtr)num);
					continue;
					IL_215:
					string strParameter3 = string.Format("S{0}_{1}", int_1, int_1);
					int count3 = this.thePna.Measurements.Count;
					num5 = this.thePna.NAWindows.Count + 1;
					this.thePna.CreateMeasurement(activeChannel, strParameter3, 1, num5);
					this.int_0 = num5;
					num4 = count3 + 1;
					Gating gating2 = this.thePna.get_Measurement(num4).Gating as Gating;
					gating2.CoupledParameters = 13;
					gating2.Start = start;
					num6 = (double)cs_0.s();
					gating2.Stop = num6 * stimulus;
					gating2.State = true;
					num = (short)1788411917;
					num2 = (int)((IntPtr)num);
					continue;
					IL_371:
					result = true;
					num = (short)508231713;
					num2 = (int)((IntPtr)num);
					continue;
					IL_3AD:
					num = (short)437649408;
					num2 = (int)((IntPtr)num);
					continue;
					IL_46F:
					marker.SearchMin();
					arg = marker.get_Value(NAMarkerFormat.naMarkerFormat_Real);
					num = (short)66125846;
					num2 = (int)((IntPtr)num);
					continue;
					IL_5FD:
					num = (short)136511522;
					num2 = (int)((IntPtr)num);
				}
			}
			IL_86A:
			ITransform2 transform3 = this.thePna.get_Measurement(num4).Transform as ITransform2;
			transform3.CoupledParameters = 13;
			transform3.Mode = NATransformMode.naTransformLowpassStep;
			if (cs_0.k())
			{
				transform.Mode = NATransformMode.naTransformBandpassImpulse;
			}
			transform3.Start = start;
			transform3.Stop = stop;
			transform3.State = true;
			ITrace trace3 = this.thePna.get_Measurement(num4).Trace;
			this.thePna.get_Measurement(num4).Format = NADataFormat.naDataFormat_Real;
			trace3.AutoScale();
			this.bool_0 = true;
			measurement2.Delete();
			this.thePna.NAWindows.Remove(windowNumber);
			return true;
			IL_906:
			int windowNumber2 = num5 + 1;
			this.thePna.NAWindows.Remove(windowNumber2);
			return result;
		}

		// Token: 0x06000AA0 RID: 2720 RVA: 0x000A54F4 File Offset: 0x000A36F4
		private void method_18(DeembedArgs deembedArgs_0)
		{
			short num = (short)1334706176;
			switch (num)
			{
			default:
			{
				num = (short)2061828142;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					DeembedPorts deembedPorts;
					short num3;
					short num4;
					short num5;
					short num6;
					bool flag2;
					string string_;
					int num7;
					string text;
					string text3;
					switch (num2)
					{
					case 0:
						if (deembedPorts.Pna4thPort > 0)
						{
							num = (short)386990081;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_27E;
					case 1:
					{
						bool flag = true;
						num = (short)1377632282;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 2:
					case 26:
						goto IL_4ED;
					case 3:
						if (deembedPorts.Pna2ndPort > 0)
						{
							num = (short)1872691244;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_27E;
					case 4:
					{
						bool flag;
						if (flag)
						{
							num = (short)1319501863;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)653000712;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 5:
						if (deembedArgs_0.EnableExtrapolation)
						{
							num = (short)572063767;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_70F;
					case 6:
						goto IL_36B;
					case 7:
					{
						cs afrfinalGatingArg = deembedArgs_0.AFRFinalGatingArg;
						this.method_16(afrfinalGatingArg, (int)num3, (int)num4, (int)num5, (int)num6);
						num = (short)699465737;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 8:
						if (flag2)
						{
							num = (short)1815347245;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_951;
					case 9:
						goto IL_95C;
					case 10:
						goto IL_70F;
					case 11:
					{
						string str;
						string_ = str + ":FSIM:APPLy";
						this.method_11(string_);
						string_ = str + ":FSIM:STATe ON";
						this.method_11(string_);
						num = (short)483000337;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 12:
						if (deembedPorts.Enable2)
						{
							num = (short)784203809;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_36B;
					case 13:
						return;
					case 14:
						goto IL_465;
					case 15:
						if (deembedPorts.Pna2ndPort >= 1)
						{
							num = (short)90832934;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_3CB;
					case 16:
						num = (short)1599209492;
						num2 = (int)((IntPtr)num);
						continue;
					case 17:
						if (deembedArgs_0.ApplyFinalGating)
						{
							num = (short)1792802823;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_95C;
					case 18:
					case 21:
						num = (short)1157169177;
						num2 = (int)((IntPtr)num);
						continue;
					case 19:
						num = (short)1503526913;
						if (num == 0)
						{
						}
						num = (short)1713307651;
						num2 = (int)((IntPtr)num);
						continue;
					case 20:
					{
						if (deembedArgs_0.PortsConfig.Length == 0)
						{
							num = (short)2111307789;
							num2 = (int)((IntPtr)num);
							continue;
						}
						string str = "CALC" + Convert.ToString(deembedArgs_0.ChanNum);
						string_ = str + ":FSIM:DRAFt:DISCard";
						this.method_11(string_);
						num3 = 1;
						num4 = 2;
						num5 = 3;
						num6 = 4;
						DeembedPorts[] portsConfig = deembedArgs_0.PortsConfig;
						num7 = 0;
						num = (short)1344077859;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 22:
						if (deembedPorts.Pna4thPort < 1)
						{
							num = (short)349896734;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_4ED;
					case 23:
						string_ = text + ":FILE:EXTRapolate ON";
						this.method_11(string_);
						num = (short)1425473546;
						num2 = (int)((IntPtr)num);
						continue;
					case 24:
						if (deembedPorts.Pna1stPort > 0)
						{
							num = (short)1963524130;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_27E;
					case 25:
						if (deembedPorts.Enable1)
						{
							num = (short)876478507;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_1CA;
					case 27:
						if (deembedArgs_0.EnableExtrapolation)
						{
							num = (short)191954981;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_465;
					case 28:
						goto IL_1CA;
					case 29:
					{
						string str;
						string_ = str + ":FSIM:POWer:PORT" + Convert.ToString(deembedPorts.Pna2ndPort) + ":COMPensate:STATe ON";
						this.method_11(string_);
						string_ = str + ":FSIM:POWer:PORT" + Convert.ToString(deembedPorts.Pna4thPort) + ":COMPensate:STATe ON";
						this.method_11(string_);
						num = (short)702742534;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 30:
						goto IL_3CB;
					case 31:
					{
						DeembedPorts[] portsConfig;
						if (num7 >= portsConfig.Length)
						{
							num = (short)1141964811;
							num2 = (int)((IntPtr)num);
							continue;
						}
						deembedPorts = portsConfig[num7];
						bool flag = false;
						flag2 = false;
						num = (short)299171864;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 32:
						if (deembedArgs_0.CompensatePower)
						{
							num = (short)1667235869;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_36B;
					case 33:
					{
						string str;
						string_ = str + ":FSIM:DRAFt:CIRCuit:NEXT?";
						string text2 = this.method_11(string_);
						this.hashSet_1.Add(text2);
						text = str + ":FSIM:DRAFt:CIRCuit" + text2;
						string_ = text + ":ADD FILe,4";
						this.method_11(string_);
						num = (short)1278345221;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 34:
					{
						num = (short)201421193;
						short num8 = num;
						num = (short)898724233;
						switch ((num8 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_21A;
						default:
							num = (short)1296695296;
							if (num == 0)
							{
							}
							num = (short)1540161572;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 35:
					case 42:
						num = (short)730333215;
						num2 = (int)((IntPtr)num);
						continue;
					case 36:
						if (deembedPorts.Pna3rdPort > 0)
						{
							num = (short)615055379;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_27E;
					case 37:
						string_ = text3 + ":FILE:EXTRapolate ON";
						this.method_11(string_);
						num = (short)622133262;
						num2 = (int)((IntPtr)num);
						continue;
					case 38:
						goto IL_21A;
					case 39:
						num3 = deembedPorts.Pna1stPort;
						num4 = deembedPorts.Pna3rdPort;
						num5 = deembedPorts.Pna2ndPort;
						num6 = deembedPorts.Pna4thPort;
						num = (short)1249837077;
						num2 = (int)((IntPtr)num);
						continue;
					case 40:
						if (deembedArgs_0.CompensatePower)
						{
							num = (short)916717609;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_1CA;
					case 41:
					{
						string str;
						string_ = str + ":FSIM:POWer:PORT" + Convert.ToString(deembedPorts.Pna1stPort) + ":COMPensate:STATe ON";
						this.method_11(string_);
						string_ = str + ":FSIM:POWer:PORT" + Convert.ToString(deembedPorts.Pna3rdPort) + ":COMPensate:STATe ON";
						this.method_11(string_);
						num = (short)744226844;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 43:
					{
						string str;
						string_ = str + ":FSIM:DRAFt:CIRCuit:NEXT?";
						string text4 = this.method_11(string_);
						this.hashSet_1.Add(text4);
						text3 = str + ":FSIM:DRAFt:CIRCuit" + text4;
						string_ = text3 + ":ADD FILe,4";
						this.method_11(string_);
						num = (short)1903427611;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 44:
						num = (short)911081472;
						num2 = (int)((IntPtr)num);
						continue;
					case 45:
					{
						num3 = deembedPorts.Pna1stPort;
						num4 = deembedPorts.Pna3rdPort;
						List<short> list = new List<short>();
						list.Add(1);
						list.Add(2);
						list.Add(3);
						list.Add(4);
						list.Remove(num3);
						list.Remove(num4);
						num5 = list[0];
						num6 = list[1];
						num = (short)1463681042;
						num2 = (int)((IntPtr)num);
						continue;
					}
					}
					if (deembedArgs_0.PortsConfig != null)
					{
						num = (short)913965072;
						num2 = (int)((IntPtr)num);
						continue;
					}
					return;
					IL_1CA:
					num = (short)84803596;
					num2 = (int)((IntPtr)num);
					continue;
					IL_21A:
					num = (short)1732182038;
					num2 = (int)((IntPtr)num);
					continue;
					IL_27E:
					num = (short)1773142031;
					num2 = (int)((IntPtr)num);
					continue;
					IL_36B:
					num7++;
					num = (short)344195114;
					num2 = (int)((IntPtr)num);
					continue;
					IL_3CB:
					flag2 = true;
					num = (short)559218690;
					num2 = (int)((IntPtr)num);
					continue;
					IL_465:
					string_ = text3 + ":FILE '" + deembedPorts.Network1FilePath + "'";
					this.method_11(string_);
					string_ = string.Concat(new string[]
					{
						text3,
						":VNA:PORTs ",
						Convert.ToString(num3),
						",",
						Convert.ToString(num4)
					});
					this.method_11(string_);
					string_ = text3 + ":DEVice:PORTs 1,3,2,4";
					this.method_11(string_);
					num = (short)1019281448;
					num2 = (int)((IntPtr)num);
					continue;
					IL_4ED:
					num = (short)950009860;
					num2 = (int)((IntPtr)num);
					continue;
					IL_70F:
					string_ = text + ":FILE '" + deembedPorts.Network2FilePath + "'";
					this.method_11(string_);
					string_ = string.Concat(new string[]
					{
						text,
						":VNA:PORTs ",
						Convert.ToString(num5),
						",",
						Convert.ToString(num6)
					});
					this.method_11(string_);
					string_ = text + ":DEVice:PORTs 2,4,1,3";
					this.method_11(string_);
					num = (short)918683680;
					num2 = (int)((IntPtr)num);
				}
				IL_951:
				throw new Exception("Can NOT figure out 4-port de-embedding topology.");
				IL_95C:
				num = (short)872611840;
				return;
			}
			}
		}

		// Token: 0x06000AA1 RID: 2721 RVA: 0x000A5E68 File Offset: 0x000A4068
		public override void UndoDeembedChannelS2P(DeembedArgs args)
		{
			short num = (short)1633091584;
			switch (num)
			{
			default:
			{
				num = (short)79298576;
				int num2 = (int)((IntPtr)num);
				IFixturing6 fixturing;
				for (;;)
				{
					num = (short)778240001;
					if (num != 0)
					{
					}
					int num3;
					DeembedPorts[] portsConfig;
					switch (num2)
					{
					case 0:
						if (args.EnableExtrapolation)
						{
							num = (short)1766391822;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					case 1:
					{
						DeembedPorts deembedPorts;
						if (deembedPorts.Enable2)
						{
							num = (short)354615301;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_1B1;
					}
					case 2:
						break;
					case 3:
					case 8:
						num = (short)306446345;
						num2 = (int)((IntPtr)num);
						continue;
					case 4:
						num = (short)1253900300;
						num2 = (int)((IntPtr)num);
						continue;
					case 5:
					{
						DeembedPorts deembedPorts;
						fixturing.set_EnablePowerCompensation(deembedPorts.Pna2ndPort, false);
						num = (short)1465843718;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 6:
						goto IL_1B1;
					case 7:
					{
						DeembedPorts deembedPorts;
						fixturing.set_EnablePowerCompensation(deembedPorts.Pna1stPort, false);
						num = (short)246611978;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 9:
					{
						if (num3 >= portsConfig.Length)
						{
							num = (short)1229324303;
							num2 = (int)((IntPtr)num);
							continue;
						}
						DeembedPorts deembedPorts = portsConfig[num3];
						num = (short)177668107;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 10:
						goto IL_22A;
					case 11:
						if (args.CompensatePower)
						{
							num = (short)1943273476;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_1B1;
					case 12:
					{
						DeembedPorts deembedPorts;
						if (deembedPorts.Enable1)
						{
							num = (short)497614855;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_22A;
					}
					case 13:
						goto IL_2C0;
					case 14:
						num = (short)910163968;
						fixturing.EnableSnPDataExtrapolation = false;
						num = (short)1515716610;
						num2 = (int)((IntPtr)num);
						continue;
					case 15:
						goto IL_2C8;
					case 16:
						goto IL_262;
					default:
						goto IL_262;
					}
					portsConfig = args.PortsConfig;
					num3 = 0;
					num = (short)370802691;
					num2 = (int)((IntPtr)num);
					continue;
					IL_1B1:
					num3++;
					num = (short)970530464;
					short num4 = num;
					num = (short)2093620896;
					switch ((num4 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_2C0;
					default:
						num = (short)1364787200;
						if (num == 0)
						{
						}
						num = (short)466354184;
						num2 = (int)((IntPtr)num);
						continue;
					}
					IL_22A:
					num = (short)2096824321;
					num2 = (int)((IntPtr)num);
					continue;
					IL_262:
					if (this.method_12())
					{
						num = (short)2085945357;
						num2 = (int)((IntPtr)num);
					}
					else
					{
						fixturing = PnaCom.PnaIFixturing6(this.method_1(args.ChanNum).Fixturing);
						num = (short)199032832;
						num2 = (int)((IntPtr)num);
					}
				}
				IL_2C0:
				this.method_19(args);
				return;
				IL_2C8:
				fixturing.Port2PdeembedState = false;
				this.method_21();
				return;
			}
			}
		}

		// Token: 0x06000AA2 RID: 2722 RVA: 0x000A614C File Offset: 0x000A434C
		private void method_19(DeembedArgs deembedArgs_0)
		{
			short num = (short)1320288256;
			switch (num)
			{
			default:
			{
				string str = "CALC" + Convert.ToString(deembedArgs_0.ChanNum);
				string string_ = str + ":FSIM:DRAFt:DISCard";
				this.method_11(string_);
				using (HashSet<string>.Enumerator enumerator = this.hashSet_0.GetEnumerator())
				{
					num = (short)1256652804;
					int num2 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num2)
						{
						case 0:
							num = (short)1839595521;
							num2 = (int)((IntPtr)num);
							continue;
						case 1:
						{
							num = (short)852506569;
							short num3 = num;
							num = (short)2028812233;
							switch ((num3 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_89;
							}
							goto Block_3;
						}
						case 3:
						{
							if (!enumerator.MoveNext())
							{
								goto IL_89;
							}
							string str2 = enumerator.Current;
							string_ = str + ":FSIM:DRAFt:CIRCuit" + str2 + ":DELete";
							this.method_11(string_);
							num = (short)1173553154;
							num2 = (int)((IntPtr)num);
							continue;
						}
						}
						num = (short)1410138115;
						num2 = (int)((IntPtr)num);
						continue;
						IL_89:
						num = (short)1478230016;
						num2 = (int)((IntPtr)num);
					}
					Block_3:
					num = (short)1014431744;
					if (num == 0)
					{
					}
				}
				num = (short)54525953;
				if (num == 0)
				{
				}
				num = (short)1110900736;
				string_ = str + ":FSIM:APPLy";
				this.method_11(string_);
				this.hashSet_0.Clear();
				this.method_21();
				return;
			}
			}
		}

		// Token: 0x06000AA3 RID: 2723 RVA: 0x000A6304 File Offset: 0x000A4504
		public override void UndoDeembedChannelS4P(DeembedArgs args)
		{
			short num = (short)805830656;
			switch (num)
			{
			default:
			{
				num = (short)828899344;
				int num2 = (int)((IntPtr)num);
				IFixturing6 fixturing;
				for (;;)
				{
					int num3;
					DeembedPorts[] portsConfig;
					switch (num2)
					{
					case 0:
						if (args.EnableExtrapolation)
						{
							num = (short)586022926;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_22C;
					case 1:
					{
						DeembedPorts deembedPorts;
						if (deembedPorts.Enable2)
						{
							num = (short)419102725;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_F3;
					}
					case 2:
						goto IL_22C;
					case 3:
					case 8:
						num = (short)59310089;
						num2 = (int)((IntPtr)num);
						continue;
					case 4:
						num = (short)349110272;
						num = (short)1890910220;
						num2 = (int)((IntPtr)num);
						continue;
					case 5:
					{
						DeembedPorts deembedPorts;
						fixturing.set_EnablePowerCompensation(deembedPorts.Pna2ndPort, false);
						fixturing.set_EnablePowerCompensation(deembedPorts.Pna4thPort, false);
						num = (short)1981808646;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 6:
						goto IL_F3;
					case 7:
					{
						DeembedPorts deembedPorts;
						fixturing.set_EnablePowerCompensation(deembedPorts.Pna1stPort, false);
						fixturing.set_EnablePowerCompensation(deembedPorts.Pna3rdPort, false);
						num = (short)1220542474;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 9:
					{
						num = (short)136380417;
						if (num == 0)
						{
						}
						if (num3 >= portsConfig.Length)
						{
							num = (short)1442185231;
							num2 = (int)((IntPtr)num);
							continue;
						}
						DeembedPorts deembedPorts = portsConfig[num3];
						num = (short)1578631179;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 10:
						goto IL_BD;
					case 11:
						if (args.CompensatePower)
						{
							num = (short)579338244;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_F3;
					case 12:
					{
						DeembedPorts deembedPorts;
						if (deembedPorts.Enable1)
						{
							num = (short)1396768775;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_BD;
					}
					case 13:
						goto IL_2D2;
					case 14:
						fixturing.EnableSnPDataExtrapolation = false;
						num = (short)1807941634;
						num2 = (int)((IntPtr)num);
						continue;
					case 15:
						goto IL_2DA;
					}
					if (this.method_12())
					{
						num = (short)1997537293;
						num2 = (int)((IntPtr)num);
						continue;
					}
					fixturing = PnaCom.PnaIFixturing6(this.method_1(args.ChanNum).Fixturing);
					num = (short)1149698048;
					num2 = (int)((IntPtr)num);
					continue;
					IL_BD:
					num = (short)943849473;
					num2 = (int)((IntPtr)num);
					continue;
					IL_F3:
					num3++;
					num = (short)1428224235;
					short num4 = num;
					num = (short)209189099;
					switch ((num4 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_2D2;
					default:
						num = (short)1081933824;
						if (num == 0)
						{
						}
						num = (short)1906835464;
						num2 = (int)((IntPtr)num);
						continue;
					}
					IL_22C:
					portsConfig = args.PortsConfig;
					num3 = 0;
					num = (short)70385667;
					num2 = (int)((IntPtr)num);
				}
				IL_2D2:
				this.method_20(args);
				return;
				IL_2DA:
				fixturing.Embed4PortState = false;
				this.method_21();
				return;
			}
			}
		}

		// Token: 0x06000AA4 RID: 2724 RVA: 0x000A65F8 File Offset: 0x000A47F8
		private void method_20(DeembedArgs deembedArgs_0)
		{
			short num = (short)1988689920;
			num = (short)1341259776;
			switch (num)
			{
			default:
			{
				string str = "CALC" + Convert.ToString(deembedArgs_0.ChanNum);
				string string_ = str + ":FSIM:DRAFt:DISCard";
				this.method_11(string_);
				using (HashSet<string>.Enumerator enumerator = this.hashSet_1.GetEnumerator())
				{
					for (;;)
					{
						IL_5B:
						num = (short)1124073472;
						int num2 = (int)((IntPtr)num);
						for (;;)
						{
							switch (num2)
							{
							case 1:
								num = (short)735444995;
								num2 = (int)((IntPtr)num);
								continue;
							case 2:
							{
								num = (short)1093749710;
								short num3 = num;
								num = (short)14306254;
								switch ((num3 == num) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_5B;
								default:
								{
									num = (short)476381184;
									if (num == 0)
									{
									}
									if (!enumerator.MoveNext())
									{
										num = (short)497876993;
										num2 = (int)((IntPtr)num);
										continue;
									}
									string str2 = enumerator.Current;
									string_ = str + ":FSIM:DRAFt:CIRCuit" + str2 + ":DELete";
									this.method_11(string_);
									num = (short)1560477700;
									num2 = (int)((IntPtr)num);
									continue;
								}
								}
								break;
							}
							case 3:
								goto IL_150;
							}
							num = (short)1810890754;
							num2 = (int)((IntPtr)num);
						}
					}
					IL_150:;
				}
				num = (short)915406849;
				if (num == 0)
				{
				}
				string_ = str + ":FSIM:APPLy";
				this.method_11(string_);
				this.hashSet_1.Clear();
				this.method_21();
				return;
			}
			}
		}

		// Token: 0x06000AA5 RID: 2725 RVA: 0x000A67AC File Offset: 0x000A49AC
		private void method_21()
		{
			short num = (short)2073493504;
			num = (short)669384704;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_10C;
				case 1:
					goto IL_BC;
				case 2:
				{
					int count = this.thePna.Measurements.Count;
					(this.thePna.get_Measurement(count).Gating as Gating).State = false;
					break;
				}
				case 3:
				{
					if (this.int_0 < 0)
					{
						goto IL_BC;
					}
					num = (short)789994055;
					short num3 = num;
					num = (short)1869830727;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						num = (short)1377370112;
						if (num == 0)
						{
						}
						num = (short)1784086532;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				}
				case 4:
					this.thePna.NAWindows.Remove(this.int_0);
					num = (short)1481179137;
					num2 = (int)((IntPtr)num);
					continue;
				case 5:
					goto IL_145;
				default:
					goto IL_10C;
				}
				num = (short)1875640323;
				num2 = (int)((IntPtr)num);
				continue;
				IL_BC:
				this.bool_0 = false;
				this.int_0 = -1;
				num = (short)1798176773;
				num2 = (int)((IntPtr)num);
				continue;
				IL_10C:
				if (!this.bool_0)
				{
					break;
				}
				num = (short)1846935554;
				num2 = (int)((IntPtr)num);
			}
			IL_145:
			num = (short)1045626881;
			if (num == 0)
			{
			}
		}

		// Token: 0x06000AA6 RID: 2726 RVA: 0x000A6910 File Offset: 0x000A4B10
		public override void DeembedCalSetS2P(DeembedArgs args)
		{
			short num = (short)1911947264;
			switch (num)
			{
			}
			ICalManager8 calManager;
			List<string>.Enumerator enumerator;
			for (;;)
			{
				calManager = PnaCom.PnaICalManager8(this.thePna.GetCalManager());
				bool compensatePower = args.CompensatePower;
				bool enableExtrapolation = args.EnableExtrapolation;
				List<string> list = new List<string>();
				int num2 = args.PortsConfig.Length;
				int num3 = 0;
				num = (short)1324875786;
				int num4 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num4)
					{
					case 0:
					{
						bool enable;
						bool enable2;
						if (!enable && enable2)
						{
							num = (short)763101199;
							num4 = (int)((IntPtr)num);
							continue;
						}
						num = (short)756350979;
						num4 = (int)((IntPtr)num);
						continue;
					}
					case 1:
					{
						if (num3 == 0)
						{
							num = (short)2114650136;
							num4 = (int)((IntPtr)num);
							continue;
						}
						string baseCsetName = string.Format("{0}_{1}", args.NewCalSetName, num3 - 1);
						num = (short)900792337;
						num4 = (int)((IntPtr)num);
						continue;
					}
					case 2:
					{
						string calSetName;
						string network1FilePath;
						short pna1stPort;
						calManager.Deembed(calSetName, calSetName, network1FilePath, (int)pna1stPort, compensatePower, enableExtrapolation);
						num = (short)619577365;
						num4 = (int)((IntPtr)num);
						continue;
					}
					case 3:
					{
						bool enable;
						if (enable)
						{
							num = (short)1725497375;
							num4 = (int)((IntPtr)num);
							continue;
						}
						goto IL_84;
					}
					case 4:
					{
						bool enable;
						if (enable)
						{
							num = (short)694747138;
							num4 = (int)((IntPtr)num);
							continue;
						}
						goto IL_169;
					}
					case 5:
					{
						string baseCsetName;
						string network1FilePath;
						short pna1stPort;
						string text;
						calManager.Deembed(baseCsetName, text, network1FilePath, (int)pna1stPort, compensatePower, enableExtrapolation);
						num = (short)883621895;
						num4 = (int)((IntPtr)num);
						continue;
					}
					case 6:
					case 7:
					case 22:
					case 28:
						goto IL_84;
					case 8:
					{
						if (num3 >= num2)
						{
							num = (short)1893400594;
							num4 = (int)((IntPtr)num);
							continue;
						}
						DeembedPorts deembedPorts = args.PortsConfig[num3];
						bool enable = deembedPorts.Enable1;
						short pna1stPort = deembedPorts.Pna1stPort;
						string network1FilePath = deembedPorts.Network1FilePath;
						bool enable2 = deembedPorts.Enable2;
						short pna2ndPort = deembedPorts.Pna2ndPort;
						string network2FilePath = deembedPorts.Network2FilePath;
						num = (short)1993670683;
						num4 = (int)((IntPtr)num);
						continue;
					}
					case 9:
					{
						bool enable2;
						if (enable2)
						{
							num = (short)1752760340;
							num4 = (int)((IntPtr)num);
							continue;
						}
						goto IL_84;
					}
					case 10:
					case 13:
						num = (short)617086984;
						num4 = (int)((IntPtr)num);
						continue;
					case 11:
					{
						num = (short)355401729;
						if (num == 0)
						{
						}
						string baseCsetName = string.Empty;
						num = (short)1757151233;
						num4 = (int)((IntPtr)num);
						continue;
					}
					case 12:
					{
						if (num3 == num2 - 1)
						{
							num = (short)1905655827;
							num4 = (int)((IntPtr)num);
							continue;
						}
						string text = string.Format("{0}_{1}", args.NewCalSetName, num3);
						list.Add(text);
						num = (short)627572752;
						num4 = (int)((IntPtr)num);
						continue;
					}
					case 14:
					{
						bool enable2;
						if (!enable2)
						{
							num = (short)285278213;
							num4 = (int)((IntPtr)num);
							continue;
						}
						goto IL_84;
					}
					case 15:
					{
						string baseCsetName;
						string text;
						short pna2ndPort;
						string network2FilePath;
						calManager.Deembed(baseCsetName, text, network2FilePath, (int)pna2ndPort, compensatePower, enableExtrapolation);
						num = (short)972226566;
						num4 = (int)((IntPtr)num);
						continue;
					}
					case 16:
					case 30:
						num = (short)1706491933;
						num4 = (int)((IntPtr)num);
						continue;
					case 17:
					case 26:
					{
						string text = string.Empty;
						num = (short)314703884;
						num4 = (int)((IntPtr)num);
						continue;
					}
					case 18:
						enumerator = list.GetEnumerator();
						num = (short)1674706944;
						num = (short)95617049;
						num4 = (int)((IntPtr)num);
						continue;
					case 19:
					{
						string text = args.NewCalSetName;
						num = (short)376373278;
						num4 = (int)((IntPtr)num);
						continue;
					}
					case 20:
					{
						string calSetName;
						short pna2ndPort;
						string network2FilePath;
						calManager.Deembed(calSetName, calSetName, network2FilePath, (int)pna2ndPort, compensatePower, enableExtrapolation);
						num = (short)1222574102;
						num4 = (int)((IntPtr)num);
						continue;
					}
					case 21:
						goto IL_169;
					case 23:
					{
						string text;
						string text2 = text + "_temp";
						string baseCsetName;
						short pna2ndPort;
						string network2FilePath;
						calManager.Deembed(baseCsetName, text2, network2FilePath, (int)pna2ndPort, compensatePower, enableExtrapolation);
						string network1FilePath;
						short pna1stPort;
						calManager.Deembed(text2, text, network1FilePath, (int)pna1stPort, compensatePower, enableExtrapolation);
						calManager.DeleteCalSet(text2);
						num = (short)1231814684;
						num4 = (int)((IntPtr)num);
						continue;
					}
					case 24:
					{
						string baseCsetName = args.CalSetName;
						num = (short)271646746;
						num4 = (int)((IntPtr)num);
						continue;
					}
					case 25:
						goto IL_528;
					case 27:
					{
						if (args.SaveAsANewCalSet)
						{
							num = (short)2097938443;
							num4 = (int)((IntPtr)num);
							continue;
						}
						string calSetName = args.CalSetName;
						num = (short)382271492;
						num4 = (int)((IntPtr)num);
						continue;
					}
					case 29:
					{
						bool enable;
						bool enable2;
						if (enable && enable2)
						{
							num = (short)866058263;
							num4 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1533083648;
						num4 = (int)((IntPtr)num);
						continue;
					}
					case 31:
						num = (short)1093206030;
						num4 = (int)((IntPtr)num);
						continue;
					}
					break;
					IL_84:
					num3++;
					num = (short)2114387981;
					num4 = (int)((IntPtr)num);
					continue;
					IL_169:
					num = (short)1264189449;
					num4 = (int)((IntPtr)num);
				}
			}
			IL_528:
			try
			{
				for (;;)
				{
					IL_529:
					num = (short)828506112;
					int num4 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num4)
						{
						case 2:
							num = (short)1096876035;
							num4 = (int)((IntPtr)num);
							continue;
						case 3:
							goto IL_60A;
						case 4:
						{
							if (!enumerator.MoveNext())
							{
								num = (short)1103953922;
								num4 = (int)((IntPtr)num);
								continue;
							}
							num = (short)1576618739;
							short num5 = num;
							num = (short)1929923315;
							switch ((num5 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_529;
							default:
							{
								num = (short)1064435712;
								if (num == 0)
								{
								}
								string calsetGUID = enumerator.Current;
								calManager.DeleteCalSet(calsetGUID);
								num = (short)528744449;
								num4 = (int)((IntPtr)num);
								continue;
							}
							}
							break;
						}
						}
						num = (short)60096516;
						num4 = (int)((IntPtr)num);
					}
				}
				IL_60A:;
			}
			finally
			{
				((IDisposable)enumerator).Dispose();
			}
		}

		// Token: 0x17000356 RID: 854
		// (get) Token: 0x06000AA7 RID: 2727 RVA: 0x000A6F48 File Offset: 0x000A5148
		// (set) Token: 0x06000AA8 RID: 2728 RVA: 0x000A6FB8 File Offset: 0x000A51B8
		private Application thePna
		{
			[CompilerGenerated]
			get
			{
				short num = (short)921894912;
				num = (short)1314350014;
				short num2 = num;
				num = (short)1682531262;
				switch (num2 == num)
				{
				default:
					num = (short)1475477505;
					if (num == 0)
					{
					}
					num = (short)1561395200;
					if (num == 0)
					{
					}
					return this.application_0;
				}
			}
			[CompilerGenerated]
			set
			{
				short num = (short)504627200;
				num = (short)2042619777;
				short num2 = num;
				num = (short)560064385;
				switch (num2 == num)
				{
				default:
					num = (short)1790377985;
					if (num == 0)
					{
					}
					num = (short)1118109696;
					if (num == 0)
					{
					}
					this.application_0 = value;
					return;
				}
			}
		}

		// Token: 0x17000357 RID: 855
		// (get) Token: 0x06000AA9 RID: 2729 RVA: 0x000A7028 File Offset: 0x000A5228
		// (set) Token: 0x06000AAA RID: 2730 RVA: 0x000A7098 File Offset: 0x000A5298
		public string HostName
		{
			[CompilerGenerated]
			get
			{
				short num = (short)1848573952;
				num = (short)1189871617;
				if (num == 0)
				{
				}
				num = (short)1932864169;
				short num2 = num;
				num = (short)712059561;
				switch (num2 == num)
				{
				default:
					num = (short)2071396352;
					if (num == 0)
					{
					}
					return this.string_1;
				}
			}
			[CompilerGenerated]
			set
			{
				short num = (short)666566656;
				num = (short)669353704;
				short num2 = num;
				num = (short)142837480;
				switch (num2 == num)
				{
				default:
					num = (short)1191837696;
					if (num == 0)
					{
					}
					num = (short)395182081;
					if (num == 0)
					{
					}
					this.string_1 = value;
					return;
				}
			}
		}

		// Token: 0x06000AAB RID: 2731 RVA: 0x000A7108 File Offset: 0x000A5308
		public void ConnectLocal(string name)
		{
			short num = (short)1116733440;
			num = (short)1147895146;
			short num2 = num;
			num = (short)2007006570;
			switch ((num2 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				num = (short)2017067008;
				if (num == 0)
				{
				}
				this.HostName = Dns.GetHostName();
				if (!string.IsNullOrWhiteSpace(name))
				{
					this.method_22(name);
					return;
				}
				break;
			}
			num = (short)2044461057;
			if (num == 0)
			{
			}
			this.Connect(this.HostName);
		}

		// Token: 0x06000AAC RID: 2732 RVA: 0x000A7198 File Offset: 0x000A5398
		public void Connect(string hostname)
		{
			short num = (short)1699479552;
			num = (short)1911651839;
			short num2 = num;
			num = (short)1000308223;
			switch (num2 == num)
			{
			default:
			{
				num = (short)1971453952;
				if (num == 0)
				{
				}
				num = (short)1802895361;
				if (num == 0)
				{
				}
				Type typeFromProgID = Type.GetTypeFromProgID("AgilentPNA835x.Application", hostname, true);
				this.thePna = (Application)Activator.CreateInstance(typeFromProgID);
				return;
			}
			}
		}

		// Token: 0x06000AAD RID: 2733 RVA: 0x000A7220 File Offset: 0x000A5420
		private void method_22(string string_2)
		{
			short num = (short)1638596608;
			num = (short)62441434;
			short num2 = num;
			num = (short)924633050;
			switch (num2 == num)
			{
			default:
				num = (short)1476919296;
				if (num == 0)
				{
				}
				num = (short)2004549633;
				if (num == 0)
				{
				}
				this.thePna = (Application)Marshal.BindToMoniker(string_2);
				return;
			}
		}

		// Token: 0x06000AAE RID: 2734 RVA: 0x000A729C File Offset: 0x000A549C
		public string GetHelpFilePath()
		{
			short num = (short)1894271798;
			short num2 = num;
			num = (short)704465718;
			int num3;
			switch ((num2 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_96:
				if (this.thePna == null)
				{
					num = (short)1316618242;
					num3 = (int)((IntPtr)num);
					goto IL_6F;
				}
				num = (short)1103233024;
				num3 = (int)((IntPtr)num);
				goto IL_6F;
			case 1:
				break;
			default:
				num = (short)471072768;
				break;
			}
			num = (short)161349632;
			if (num == 0)
			{
			}
			num = (short)1790509057;
			num3 = (int)((IntPtr)num);
			IL_6F:
			switch (num3)
			{
			case 0:
			{
				string result;
				try
				{
					result = this.thePna.ScpiStringParser.Parse("DIAG:HELP:FILE?").Trim().TrimStart(new char[]
					{
						'"'
					}).TrimEnd(new char[]
					{
						'\n'
					}).TrimEnd(new char[]
					{
						'"'
					});
				}
				catch
				{
					result = string.Empty;
				}
				return result;
			}
			case 1:
				goto IL_96;
			case 2:
				num = (short)1958608897;
				if (num == 0)
				{
				}
				return string.Empty;
			default:
				goto IL_96;
			}
		}

		// Token: 0x06000AAF RID: 2735 RVA: 0x000A73C8 File Offset: 0x000A55C8
		public static ICalManager8 PnaICalManager8(ICalManager calMgr)
		{
			short num = (short)1131901413;
			short num2 = num;
			num = (short)2113827301;
			int num3;
			switch ((num2 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				num = (short)925302784;
				if (num == 0)
				{
				}
				num = (short)400752641;
				num3 = (int)((IntPtr)num);
				break;
			}
			for (;;)
			{
				switch (num3)
				{
				case 0:
					goto IL_AA;
				case 1:
					num = (short)1848049665;
					if (num == 0)
					{
					}
					break;
				case 2:
					goto IL_BF;
				}
				if (calMgr == null)
				{
					num = (short)412221440;
					num = (short)10682370;
					num3 = (int)((IntPtr)num);
				}
				else
				{
					num = (short)1763508224;
					num3 = (int)((IntPtr)num);
				}
			}
			IL_AA:
			ICalManager8 calManager = calMgr as ICalManager8;
			if (calManager == null)
			{
				throw new Exception("Cannot get ICalManager8 interface, this may due to VNA FW Rev is too low, please intall the latest FW Rev and try again.");
			}
			return calManager;
			IL_BF:
			return null;
		}

		// Token: 0x06000AB0 RID: 2736 RVA: 0x000A7498 File Offset: 0x000A5698
		public static ICalSet4 PnaICalSet4(ICalSet calset)
		{
			short num = (short)1740204538;
			short num2 = num;
			num = (short)306932218;
			int num3;
			switch ((num2 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				num = (short)139329537;
				if (num == 0)
				{
				}
				num = (short)1779236864;
				if (num == 0)
				{
				}
				num = (short)14876673;
				num3 = (int)((IntPtr)num);
				break;
			}
			for (;;)
			{
				switch (num3)
				{
				case 0:
					goto IL_AA;
				case 2:
					goto IL_BF;
				}
				if (calset == null)
				{
					num = (short)557252608;
					num = (short)1789657090;
					num3 = (int)((IntPtr)num);
				}
				else
				{
					num = (short)826605568;
					num3 = (int)((IntPtr)num);
				}
			}
			IL_AA:
			ICalSet4 calSet = calset as ICalSet4;
			if (calSet == null)
			{
				throw new Exception("Cannot get ICalSet4 interface, this may due to VNA FW Rev is too low, please intall the latest FW Rev and try again.");
			}
			return calSet;
			IL_BF:
			return null;
		}

		// Token: 0x06000AB1 RID: 2737 RVA: 0x000A7568 File Offset: 0x000A5768
		public static IChannel16 PnaIChannel16(IChannel channel)
		{
			short num = (short)262712828;
			short num2 = num;
			num = (short)101297660;
			int num3;
			switch ((num2 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				num = (short)783351808;
				if (num == 0)
				{
				}
				num = (short)643694593;
				num3 = (int)((IntPtr)num);
				break;
			}
			for (;;)
			{
				switch (num3)
				{
				case 0:
					goto IL_90;
				case 2:
					goto IL_A5;
				}
				if (channel == null)
				{
					num = (short)1601437698;
					num3 = (int)((IntPtr)num);
				}
				else
				{
					num = (short)718471168;
					num3 = (int)((IntPtr)num);
				}
			}
			IL_90:
			IChannel16 channel2 = channel as IChannel16;
			if (channel2 == null)
			{
				throw new Exception("Cannot get IChannel16 interface, this may due to VNA FW Rev is too low, please intall the latest FW Rev and try again.");
			}
			return channel2;
			IL_A5:
			num = (short)90243072;
			num = (short)1809842177;
			if (num == 0)
			{
			}
			return null;
		}

		// Token: 0x06000AB2 RID: 2738 RVA: 0x000A7638 File Offset: 0x000A5838
		public static IChannels2 PnaIChannels2(IChannels chans)
		{
			short num = (short)938346011;
			short num2 = num;
			num = (short)1005585947;
			int num3;
			switch ((num2 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				num = (short)1600061441;
				if (num == 0)
				{
				}
				num = (short)664600576;
				if (num == 0)
				{
				}
				num = (short)1383989249;
				num3 = (int)((IntPtr)num);
				break;
			}
			for (;;)
			{
				switch (num3)
				{
				case 0:
					goto IL_AA;
				case 2:
					goto IL_BF;
				}
				if (chans == null)
				{
					num = (short)1991049216;
					num = (short)1746206722;
					num3 = (int)((IntPtr)num);
				}
				else
				{
					num = (short)1798897664;
					num3 = (int)((IntPtr)num);
				}
			}
			IL_AA:
			IChannels2 channels = chans as IChannels2;
			if (channels == null)
			{
				throw new Exception("Cannot get IChannels2 interface, this may due to VNA FW Rev is too low, please intall the latest FW Rev and try again.");
			}
			return channels;
			IL_BF:
			return null;
		}

		// Token: 0x06000AB3 RID: 2739 RVA: 0x000A7708 File Offset: 0x000A5908
		public static IFixturing6 PnaIFixturing6(IFixturing ifixturing_0)
		{
			short num = (short)1997743231;
			short num2 = num;
			num = (short)431367295;
			int num3;
			switch ((num2 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				num = (short)1833566208;
				if (num == 0)
				{
				}
				num = (short)2019753985;
				num3 = (int)((IntPtr)num);
				break;
			}
			for (;;)
			{
				switch (num3)
				{
				case 0:
					goto IL_AA;
				case 2:
					goto IL_BF;
				}
				num = (short)1894580225;
				if (num == 0)
				{
				}
				if (ifixturing_0 == null)
				{
					num = (short)1931804672;
					num = (short)1594818562;
					num3 = (int)((IntPtr)num);
				}
				else
				{
					num = (short)1141506048;
					num3 = (int)((IntPtr)num);
				}
			}
			IL_AA:
			IFixturing6 fixturing = ifixturing_0 as IFixturing6;
			if (fixturing == null)
			{
				throw new Exception("Cannot get IFixturing6 interface, this may due to VNA FW Rev is too low, please intall the latest FW Rev and try again.");
			}
			return fixturing;
			IL_BF:
			return null;
		}

		// Token: 0x06000AB4 RID: 2740 RVA: 0x000A77D8 File Offset: 0x000A59D8
		public static IMeasurement2 PnaIMeasurement2(IMeasurement meas)
		{
			short num = (short)2009441904;
			short num2 = num;
			num = (short)1796384368;
			int num3;
			switch ((num2 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				num = (short)1517355008;
				if (num == 0)
				{
				}
				num = (short)419954689;
				num3 = (int)((IntPtr)num);
				break;
			}
			for (;;)
			{
				switch (num3)
				{
				case 0:
					goto IL_90;
				case 2:
					goto IL_A5;
				}
				if (meas == null)
				{
					num = (short)2045771778;
					num3 = (int)((IntPtr)num);
				}
				else
				{
					num = (short)2074935296;
					num3 = (int)((IntPtr)num);
				}
			}
			IL_90:
			IMeasurement2 measurement = meas as IMeasurement2;
			if (measurement == null)
			{
				throw new Exception("Cannot get IMeasurement2 interface, this may due to VNA FW Rev is too low, please intall the latest FW Rev and try again.");
			}
			return measurement;
			IL_A5:
			num = (short)483917824;
			num = (short)1384513537;
			if (num == 0)
			{
			}
			return null;
		}

		// Token: 0x06000AB5 RID: 2741 RVA: 0x000A78A8 File Offset: 0x000A5AA8
		public override void RecallFile(string filePath)
		{
			short num = (short)1717370880;
			num = (short)924796064;
			short num2 = num;
			num = (short)324617376;
			switch (num2 == num)
			{
			default:
				num = (short)974323712;
				if (num == 0)
				{
				}
				num = (short)1551368193;
				if (num == 0)
				{
				}
				this.thePna.Recall(filePath);
				return;
			}
		}

		// Token: 0x040003BC RID: 956
		private string string_0 = string.Empty;

		// Token: 0x040003BD RID: 957
		private HashSet<string> hashSet_0 = new HashSet<string>();

		// Token: 0x040003BE RID: 958
		private HashSet<string> hashSet_1 = new HashSet<string>();

		// Token: 0x040003BF RID: 959
		private IChannels2 ichannels2_0;

		// Token: 0x040003C0 RID: 960
		private bool bool_0;

		// Token: 0x040003C1 RID: 961
		private int int_0 = -1;

		// Token: 0x040003C2 RID: 962
		[CompilerGenerated]
		private Application application_0;

		// Token: 0x040003C3 RID: 963
		[CompilerGenerated]
		private string string_1;

		// Token: 0x02000094 RID: 148
		[CompilerGenerated]
		private static class Class15
		{
			// Token: 0x040003CD RID: 973
			public static CallSite<Func<CallSite, object, double>> callSite_0;

			// Token: 0x040003CE RID: 974
			public static CallSite<Func<CallSite, object, double>> callSite_1;

			// Token: 0x040003CF RID: 975
			public static CallSite<Func<CallSite, object, double>> callSite_2;

			// Token: 0x040003D0 RID: 976
			public static CallSite<Func<CallSite, object, double>> callSite_3;
		}

		// Token: 0x02000095 RID: 149
		[CompilerGenerated]
		private static class Class16
		{
			// Token: 0x040003D1 RID: 977
			public static CallSite<Func<CallSite, object, double>> callSite_0;

			// Token: 0x040003D2 RID: 978
			public static CallSite<Func<CallSite, object, double>> callSite_1;

			// Token: 0x040003D3 RID: 979
			public static CallSite<Func<CallSite, object, double>> callSite_2;

			// Token: 0x040003D4 RID: 980
			public static CallSite<Func<CallSite, object, double>> callSite_3;
		}
	}
}
