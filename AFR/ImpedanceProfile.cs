using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace AFR
{
	// Token: 0x02000031 RID: 49
	[ComVisible(false)]
	public class ImpedanceProfile
	{
		// Token: 0x170000E7 RID: 231
		// (get) Token: 0x06000411 RID: 1041 RVA: 0x0004A5A0 File Offset: 0x000487A0
		// (set) Token: 0x06000412 RID: 1042 RVA: 0x0004A610 File Offset: 0x00048810
		public string NameOfParameter
		{
			[CompilerGenerated]
			get
			{
				short num = (short)1976041473;
				if (num == 0)
				{
				}
				num = (short)1871380480;
				num = (short)1138806434;
				short num2 = num;
				num = (short)175754914;
				switch (num2 == num)
				{
				default:
					num = (short)1142554624;
					if (num == 0)
					{
					}
					return this.string_0;
				}
			}
			[CompilerGenerated]
			set
			{
				short num = (short)148045825;
				if (num == 0)
				{
				}
				num = (short)858914816;
				num = (short)1131161893;
				short num2 = num;
				num = (short)1503144229;
				switch (num2 == num)
				{
				default:
					num = (short)1004077056;
					if (num == 0)
					{
					}
					this.string_0 = value;
					return;
				}
			}
		}

		// Token: 0x170000E8 RID: 232
		// (get) Token: 0x06000413 RID: 1043 RVA: 0x0004A680 File Offset: 0x00048880
		public PortsOutputInputSignalModes SignalMode
		{
			get
			{
				short num = (short)1444675588;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (this.NameOfParameter.ToUpper().Contains("CC"))
						{
							num = (short)1990721538;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return PortsOutputInputSignalModes.SS;
					case 1:
						return PortsOutputInputSignalModes.DD;
					case 2:
						return PortsOutputInputSignalModes.CC;
					case 3:
					{
						if (this.NameOfParameter.ToUpper().Contains("DD"))
						{
							num = (short)426115073;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1845737470;
						short num3 = num;
						num = (short)962377726;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							return PortsOutputInputSignalModes.DD;
						case 1:
							break;
						default:
							num = (short)1151074304;
							break;
						}
						num = (short)1133641729;
						if (num == 0)
						{
						}
						num = (short)1750401024;
						if (num == 0)
						{
						}
						num = (short)1070727168;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 5:
						return PortsOutputInputSignalModes.SS;
					}
					if (string.IsNullOrWhiteSpace(this.NameOfParameter))
					{
						num = (short)1188495365;
						num2 = (int)((IntPtr)num);
					}
					else
					{
						num = (short)1323827203;
						num2 = (int)((IntPtr)num);
					}
				}
				return PortsOutputInputSignalModes.SS;
			}
		}

		// Token: 0x170000E9 RID: 233
		// (get) Token: 0x06000414 RID: 1044 RVA: 0x0004A7CC File Offset: 0x000489CC
		public bool IsSingleEnded
		{
			get
			{
				if (this.SignalMode == PortsOutputInputSignalModes.SS)
				{
					short num = (short)1851688692;
					short num2 = num;
					num = (short)700090100;
					switch ((num2 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						num = (short)2016477185;
						if (num == 0)
						{
						}
						num = (short)54788096;
						if (num == 0)
						{
						}
						num = (short)439287808;
						break;
					}
					return true;
				}
				return false;
			}
		}

		// Token: 0x170000EA RID: 234
		// (get) Token: 0x06000415 RID: 1045 RVA: 0x0004A840 File Offset: 0x00048A40
		public bool IsTDD
		{
			get
			{
				short num = (short)714670081;
				if (num == 0)
				{
				}
				if (this.SignalMode == PortsOutputInputSignalModes.DD)
				{
					num = (short)799510527;
					short num2 = num;
					num = (short)792956927;
					switch ((num2 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						num = (short)2011103232;
						if (num == 0)
						{
						}
						num = (short)1792344064;
						break;
					}
					return true;
				}
				return false;
			}
		}

		// Token: 0x170000EB RID: 235
		// (get) Token: 0x06000416 RID: 1046 RVA: 0x0004A8B8 File Offset: 0x00048AB8
		public bool IsTCC
		{
			get
			{
				if (this.SignalMode == PortsOutputInputSignalModes.CC)
				{
					short num = (short)351207425;
					if (num == 0)
					{
					}
					num = (short)879232738;
					short num2 = num;
					num = (short)99616482;
					switch ((num2 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						num = (short)914751488;
						if (num == 0)
						{
						}
						num = (short)855310336;
						break;
					}
					return true;
				}
				return false;
			}
		}

		// Token: 0x170000EC RID: 236
		// (get) Token: 0x06000417 RID: 1047 RVA: 0x0004A930 File Offset: 0x00048B30
		// (set) Token: 0x06000418 RID: 1048 RVA: 0x0004A9A0 File Offset: 0x00048BA0
		public string NameOfStd
		{
			[CompilerGenerated]
			get
			{
				short num = (short)1348906407;
				short num2 = num;
				num = (short)1215409575;
				switch (num2 == num)
				{
				default:
					num = (short)432537600;
					break;
				case true:
					break;
				}
				num = (short)1796866049;
				if (num == 0)
				{
				}
				num = (short)1258029056;
				if (num == 0)
				{
				}
				return this.string_1;
			}
			[CompilerGenerated]
			set
			{
				short num = (short)530621343;
				short num2 = num;
				num = (short)205104031;
				switch (num2 == num)
				{
				default:
					num = (short)291504128;
					break;
				case true:
					break;
				}
				num = (short)341180417;
				if (num == 0)
				{
				}
				num = (short)404488192;
				if (num == 0)
				{
				}
				this.string_1 = value;
			}
		}

		// Token: 0x170000ED RID: 237
		// (get) Token: 0x06000419 RID: 1049 RVA: 0x0004AA10 File Offset: 0x00048C10
		// (set) Token: 0x0600041A RID: 1050 RVA: 0x0004AA80 File Offset: 0x00048C80
		public FixtureNames NameOfFixture
		{
			[CompilerGenerated]
			get
			{
				short num = (short)770490598;
				short num2 = num;
				num = (short)603504870;
				switch (num2 == num)
				{
				default:
					num = (short)1248395264;
					break;
				case true:
					break;
				}
				num = (short)1703346176;
				if (num == 0)
				{
				}
				num = (short)1236336641;
				if (num == 0)
				{
				}
				return this.fixtureNames_0;
			}
			[CompilerGenerated]
			set
			{
				short num = (short)93310402;
				short num2 = num;
				num = (short)851430850;
				switch (num2 == num)
				{
				default:
					num = (short)51576832;
					break;
				case true:
					break;
				}
				num = (short)1967194112;
				if (num == 0)
				{
				}
				num = (short)1929248769;
				if (num == 0)
				{
				}
				this.fixtureNames_0 = value;
			}
		}

		// Token: 0x170000EE RID: 238
		// (get) Token: 0x0600041B RID: 1051 RVA: 0x0004AAF0 File Offset: 0x00048CF0
		// (set) Token: 0x0600041C RID: 1052 RVA: 0x0004AB60 File Offset: 0x00048D60
		public double[] XData
		{
			[CompilerGenerated]
			get
			{
				short num = (short)836354424;
				short num2 = num;
				num = (short)1680654712;
				switch (num2 == num)
				{
				default:
					num = (short)796262400;
					break;
				case true:
					break;
				}
				num = (short)1432354817;
				if (num == 0)
				{
				}
				num = (short)1057816576;
				if (num == 0)
				{
				}
				return this.double_0;
			}
			[CompilerGenerated]
			set
			{
				short num = (short)558507667;
				short num2 = num;
				num = (short)1124607635;
				switch (num2 == num)
				{
				default:
					num = (short)1610350592;
					break;
				case true:
					break;
				}
				num = (short)318504961;
				if (num == 0)
				{
				}
				num = (short)1278935040;
				if (num == 0)
				{
				}
				this.double_0 = value;
			}
		}

		// Token: 0x170000EF RID: 239
		// (get) Token: 0x0600041D RID: 1053 RVA: 0x0004ABD0 File Offset: 0x00048DD0
		// (set) Token: 0x0600041E RID: 1054 RVA: 0x0004AC40 File Offset: 0x00048E40
		public double[] YData
		{
			[CompilerGenerated]
			get
			{
				short num = (short)2053197920;
				short num2 = num;
				num = (short)490754144;
				switch (num2 == num)
				{
				default:
					num = (short)1387200512;
					break;
				case true:
					break;
				}
				num = (short)1592459265;
				if (num == 0)
				{
				}
				num = (short)1268711424;
				if (num == 0)
				{
				}
				return this.double_1;
			}
			[CompilerGenerated]
			set
			{
				short num = (short)587898806;
				short num2 = num;
				num = (short)165453750;
				switch (num2 == num)
				{
				default:
					num = (short)934150144;
					break;
				case true:
					break;
				}
				num = (short)1740439553;
				if (num == 0)
				{
				}
				num = (short)126484480;
				if (num == 0)
				{
				}
				this.double_1 = value;
			}
		}

		// Token: 0x170000F0 RID: 240
		// (get) Token: 0x0600041F RID: 1055 RVA: 0x0004ACB0 File Offset: 0x00048EB0
		public double MinTime
		{
			get
			{
				short num = (short)1137901138;
				short num2 = num;
				num = (short)574946898;
				switch (num2 == num)
				{
				default:
					num = (short)407961600;
					break;
				case true:
					break;
				}
				num = (short)12451841;
				if (num == 0)
				{
				}
				num = (short)40108032;
				if (num == 0)
				{
				}
				return this.XData[0];
			}
		}

		// Token: 0x170000F1 RID: 241
		// (get) Token: 0x06000420 RID: 1056 RVA: 0x0004AD24 File Offset: 0x00048F24
		public double MaxTime
		{
			get
			{
				short num = (short)1251033772;
				short num2 = num;
				num = (short)700203692;
				switch (num2 == num)
				{
				default:
					num = (short)13303808;
					break;
				case true:
					break;
				}
				num = (short)914882561;
				if (num == 0)
				{
				}
				num = (short)1004863488;
				if (num == 0)
				{
				}
				return this.XData[this.XData.Length - 1];
			}
		}

		// Token: 0x06000421 RID: 1057 RVA: 0x0004ADA0 File Offset: 0x00048FA0
		public Tuple<double, double>[] GetXYData()
		{
			short num = (short)719912960;
			switch (num)
			{
			default:
			{
				num = (short)1978138629;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					int num3;
					int num4;
					Tuple<double, double>[] array;
					switch (num2)
					{
					case 0:
						goto IL_199;
					case 1:
						if (this.YData == null)
						{
							num = (short)1157365760;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_119;
					case 2:
					case 3:
						num = (short)886505476;
						num2 = (int)((IntPtr)num);
						continue;
					case 4:
					{
						if (num3 >= num4)
						{
							num = (short)1224540166;
							num2 = (int)((IntPtr)num);
							continue;
						}
						double item = this.XData[num3];
						double item2 = this.YData[num3];
						array[num3] = new Tuple<double, double>(item, item2);
						num3++;
						num = (short)1015013529;
						short num5 = num;
						num = (short)1024319641;
						switch ((num5 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_119;
						default:
							num = (short)1960247296;
							num = (short)1404567552;
							if (num == 0)
							{
							}
							num = (short)49676289;
							if (num == 0)
							{
							}
							num = (short)1486815234;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 6:
						return array;
					case 7:
						num = (short)1028980737;
						num2 = (int)((IntPtr)num);
						continue;
					}
					if (this.XData != null)
					{
						num = (short)1522663431;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
					IL_119:
					num4 = this.XData.Length;
					array = new Tuple<double, double>[num4];
					num3 = 0;
					num = (short)1627586563;
					num2 = (int)((IntPtr)num);
				}
				IL_199:
				return null;
			}
			}
		}

		// Token: 0x170000F2 RID: 242
		// (get) Token: 0x06000422 RID: 1058 RVA: 0x0004AF4C File Offset: 0x0004914C
		// (set) Token: 0x06000423 RID: 1059 RVA: 0x0004AFBC File Offset: 0x000491BC
		public bool IsOneWayData
		{
			get
			{
				short num = (short)2110373311;
				short num2 = num;
				num = (short)835698111;
				switch (num2 == num)
				{
				default:
					num = (short)195624960;
					break;
				case true:
					break;
				}
				num = (short)378470401;
				if (num == 0)
				{
				}
				num = (short)2135425024;
				if (num == 0)
				{
				}
				return this.bool_0;
			}
			set
			{
				short num = (short)786956294;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						return;
					case 1:
					case 10:
						num = (short)800391182;
						num2 = (int)((IntPtr)num);
						continue;
					case 2:
					case 9:
						num = (short)1433141251;
						num2 = (int)((IntPtr)num);
						continue;
					case 3:
					{
						int num3;
						if (num3 >= this.XData.Length)
						{
							num = (short)1784021005;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)54893352;
						short num4 = num;
						num = (short)1857657640;
						switch ((num4 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							num = (short)863371264;
							if (num == 0)
							{
							}
							this.XData[num3] = this.XData[num3] / 2.0;
							num3++;
							num = (short)1561985033;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 4:
						num = (short)656539648;
						if (!this.bool_0)
						{
							num = (short)1469317136;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_1DF;
					case 5:
						return;
					case 6:
						goto IL_1B5;
					case 7:
					{
						if (this.XData == null)
						{
							num = (short)748486661;
							num2 = (int)((IntPtr)num);
							continue;
						}
						int num5 = 0;
						num = (short)115867658;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 8:
						return;
					case 11:
						num = (short)479068164;
						num2 = (int)((IntPtr)num);
						continue;
					case 12:
						if (this.XData != null)
						{
							int num3 = 0;
							num = (short)173801474;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					case 13:
						goto IL_30C;
					case 14:
					{
						int num5;
						if (num5 >= this.XData.Length)
						{
							num = (short)1679097871;
							num2 = (int)((IntPtr)num);
							continue;
						}
						this.XData[num5] = this.XData[num5] * 2.0;
						num5++;
						num = (short)1608318977;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 15:
						this.bool_0 = false;
						num = (short)1105920008;
						num2 = (int)((IntPtr)num);
						continue;
					case 16:
						num = (short)814546956;
						num2 = (int)((IntPtr)num);
						continue;
					case 17:
						if (!value)
						{
							num = (short)1037369363;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return;
					case 18:
						if (this.bool_0)
						{
							num = (short)1606549524;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return;
					case 19:
						num = (short)1505230866;
						num2 = (int)((IntPtr)num);
						continue;
					case 20:
						num = (short)1578565639;
						num2 = (int)((IntPtr)num);
						continue;
					default:
						goto IL_1B5;
					}
					num = (short)2093678592;
					num2 = (int)((IntPtr)num);
					continue;
					IL_1B5:
					if (value)
					{
						num = (short)456982529;
						if (num == 0)
						{
						}
						num = (short)912982027;
						num2 = (int)((IntPtr)num);
						continue;
					}
					IL_1DF:
					num = (short)318046225;
					num2 = (int)((IntPtr)num);
				}
				return;
				IL_30C:
				this.bool_0 = true;
			}
		}

		// Token: 0x0400011D RID: 285
		[CompilerGenerated]
		private string string_0;

		// Token: 0x0400011E RID: 286
		[CompilerGenerated]
		private string string_1;

		// Token: 0x0400011F RID: 287
		[CompilerGenerated]
		private FixtureNames fixtureNames_0;

		// Token: 0x04000120 RID: 288
		[CompilerGenerated]
		private double[] double_0;

		// Token: 0x04000121 RID: 289
		[CompilerGenerated]
		private double[] double_1;

		// Token: 0x04000122 RID: 290
		private bool bool_0;
	}
}
