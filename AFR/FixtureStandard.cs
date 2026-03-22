using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace AFR
{
	// Token: 0x02000084 RID: 132
	[ComVisible(false)]
	public class FixtureStandard
	{
		// Token: 0x06000939 RID: 2361 RVA: 0x000024BE File Offset: 0x000006BE
		public FixtureStandard(FixtureNames fixName, StandardTypes stdType)
		{
			this.fixName = fixName;
			this.stdType = stdType;
		}

		// Token: 0x170002CD RID: 717
		// (get) Token: 0x0600093A RID: 2362 RVA: 0x00092A8C File Offset: 0x00090C8C
		public FixtureNames FixtureName
		{
			get
			{
				short num = (short)164418783;
				short num2 = num;
				num = (short)742905055;
				switch (num2 == num)
				{
				default:
					num = (short)1088815104;
					break;
				case true:
					break;
				}
				num = (short)1413611520;
				if (num == 0)
				{
				}
				num = (short)708182017;
				if (num == 0)
				{
				}
				return this.fixName;
			}
		}

		// Token: 0x170002CE RID: 718
		// (get) Token: 0x0600093B RID: 2363 RVA: 0x00092AFC File Offset: 0x00090CFC
		public StandardTypes StandardType
		{
			get
			{
				short num = (short)1687224321;
				if (num == 0)
				{
				}
				num = (short)1146814464;
				num = (short)1003243907;
				short num2 = num;
				num = (short)1724664195;
				switch (num2 == num)
				{
				default:
					num = (short)590544896;
					if (num == 0)
					{
					}
					return this.stdType;
				}
			}
		}

		// Token: 0x0600093C RID: 2364 RVA: 0x00092B6C File Offset: 0x00090D6C
		public void SetUse(bool bool_1)
		{
			short num = (short)86772844;
			short num2 = num;
			num = (short)452856940;
			switch (num2 == num)
			{
			default:
				num = (short)238616576;
				break;
			case true:
				break;
			}
			num = (short)2120024065;
			if (num == 0)
			{
			}
			num = (short)29097984;
			if (num == 0)
			{
			}
			this.bool_0 = bool_1;
		}

		// Token: 0x0600093D RID: 2365 RVA: 0x00092BDC File Offset: 0x00090DDC
		public bool IsUse()
		{
			short num = (short)1225662526;
			short num2 = num;
			num = (short)962076734;
			switch (num2 == num)
			{
			default:
				num = (short)1972895744;
				break;
			case true:
				break;
			}
			num = (short)689963008;
			if (num == 0)
			{
			}
			num = (short)1233190913;
			if (num == 0)
			{
			}
			return this.bool_0;
		}

		// Token: 0x170002CF RID: 719
		// (get) Token: 0x0600093E RID: 2366 RVA: 0x00092C4C File Offset: 0x00090E4C
		// (set) Token: 0x0600093F RID: 2367 RVA: 0x00092CBC File Offset: 0x00090EBC
		public FixtureStandardDataOption DataState
		{
			get
			{
				short num = (short)920420406;
				short num2 = num;
				num = (short)984580150;
				switch (num2 == num)
				{
				default:
					num = (short)1806237696;
					break;
				case true:
					break;
				}
				num = (short)374210561;
				if (num == 0)
				{
				}
				num = (short)899547136;
				if (num == 0)
				{
				}
				return this.fixtureStandardDataOption_0;
			}
			set
			{
				short num = (short)695570992;
				short num2 = num;
				num = (short)963940912;
				switch (num2 == num)
				{
				default:
					num = (short)967770112;
					break;
				case true:
					break;
				}
				num = (short)1922433024;
				if (num == 0)
				{
				}
				num = (short)1244135425;
				if (num == 0)
				{
				}
				this.fixtureStandardDataOption_0 = value;
			}
		}

		// Token: 0x170002D0 RID: 720
		// (get) Token: 0x06000940 RID: 2368 RVA: 0x00092D2C File Offset: 0x00090F2C
		public bool IsMeasured
		{
			get
			{
				short num = (short)876904675;
				short num2 = num;
				num = (short)1803387107;
				switch (num2 == num)
				{
				default:
					num = (short)1564803072;
					break;
				case true:
					break;
				}
				num = (short)928972800;
				if (num == 0)
				{
				}
				num = (short)1825767425;
				if (num == 0)
				{
				}
				return this.DataState == FixtureStandardDataOption.Measured;
			}
		}

		// Token: 0x170002D1 RID: 721
		// (get) Token: 0x06000941 RID: 2369 RVA: 0x00092DA0 File Offset: 0x00090FA0
		public bool IsLoaded
		{
			get
			{
				short num = (short)56319736;
				short num2 = num;
				num = (short)1997758200;
				switch (num2 == num)
				{
				default:
					num = (short)1748828160;
					break;
				case true:
					break;
				}
				num = (short)898039809;
				if (num == 0)
				{
				}
				num = (short)1343619072;
				if (num == 0)
				{
				}
				return this.DataState == FixtureStandardDataOption.Loaded;
			}
		}

		// Token: 0x170002D2 RID: 722
		// (get) Token: 0x06000942 RID: 2370 RVA: 0x00092E14 File Offset: 0x00091014
		public bool IsLoadedOrMeasured
		{
			get
			{
				short num = (short)802881538;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						return true;
					case 1:
						return true;
					case 3:
						if (this.IsLoaded)
						{
							num = (short)78381056;
							num = (short)1289486337;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return false;
					}
					num = (short)1367996142;
					short num3 = num;
					num = (short)422442734;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						return true;
					default:
						num = (short)1654521857;
						if (num == 0)
						{
						}
						num = (short)1786904576;
						if (num == 0)
						{
						}
						if (this.IsMeasured)
						{
							num = (short)159514624;
							num2 = (int)((IntPtr)num);
						}
						else
						{
							num = (short)143982595;
							num2 = (int)((IntPtr)num);
						}
						break;
					}
				}
				return true;
			}
		}

		// Token: 0x06000943 RID: 2371 RVA: 0x00092F00 File Offset: 0x00091100
		public void SetLoadedSystemZ0(double double_3)
		{
			if (double_3 > 0.0)
			{
				short num = (short)1946943488;
				num = (short)207918682;
				short num2 = num;
				num = (short)274634330;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					num = (short)900792321;
					if (num == 0)
					{
					}
					num = (short)1611988992;
					if (num == 0)
					{
					}
					this.double_0 = double_3;
					return;
				}
			}
			this.double_0 = 50.0;
		}

		// Token: 0x06000944 RID: 2372 RVA: 0x00092F8C File Offset: 0x0009118C
		public double GetLoadedSystemZ0()
		{
			short num = (short)557578589;
			short num2 = num;
			num = (short)382073181;
			switch (num2 == num)
			{
			default:
				num = (short)1661665280;
				break;
			case true:
				break;
			}
			num = (short)1549271041;
			if (num == 0)
			{
			}
			num = (short)1907752960;
			if (num == 0)
			{
			}
			return this.double_0;
		}

		// Token: 0x170002D3 RID: 723
		// (get) Token: 0x06000945 RID: 2373 RVA: 0x00092FFC File Offset: 0x000911FC
		// (set) Token: 0x06000946 RID: 2374 RVA: 0x0009306C File Offset: 0x0009126C
		public string LoadedFilePath
		{
			get
			{
				short num = (short)106637899;
				short num2 = num;
				num = (short)1693919819;
				switch (num2 == num)
				{
				default:
					num = (short)2046754817;
					if (num == 0)
					{
					}
					num = (short)1390215168;
					num = (short)383516672;
					if (num == 0)
					{
					}
					return this.string_0;
				}
			}
			set
			{
				short num = (short)1854508668;
				short num2 = num;
				num = (short)807112316;
				switch (num2 == num)
				{
				default:
					num = (short)910229505;
					if (num == 0)
					{
					}
					num = (short)192151552;
					num = (short)978714624;
					if (num == 0)
					{
					}
					this.string_0 = value;
					return;
				}
			}
		}

		// Token: 0x170002D4 RID: 724
		// (get) Token: 0x06000947 RID: 2375 RVA: 0x000930DC File Offset: 0x000912DC
		// (set) Token: 0x06000948 RID: 2376 RVA: 0x0009314C File Offset: 0x0009134C
		public double[] Freq
		{
			[CompilerGenerated]
			get
			{
				short num = (short)231069194;
				short num2 = num;
				num = (short)652531210;
				switch (num2 == num)
				{
				default:
					num = (short)607911936;
					if (num == 0)
					{
					}
					num = (short)1092419584;
					num = (short)55574529;
					if (num == 0)
					{
					}
					return this.double_1;
				}
			}
			[CompilerGenerated]
			set
			{
				short num = (short)1518084724;
				short num2 = num;
				num = (short)1886593652;
				switch (num2 == num)
				{
				default:
					num = (short)833617921;
					if (num == 0)
					{
					}
					num = (short)2061369344;
					num = (short)606863360;
					if (num == 0)
					{
					}
					this.double_1 = value;
					return;
				}
			}
		}

		// Token: 0x170002D5 RID: 725
		// (get) Token: 0x06000949 RID: 2377 RVA: 0x000931BC File Offset: 0x000913BC
		public string FreqUnit
		{
			get
			{
				short num = (short)1403220206;
				short num2 = num;
				num = (short)173830382;
				switch (num2 == num)
				{
				default:
					num = (short)1951793153;
					if (num == 0)
					{
					}
					num = (short)84869120;
					num = (short)615383040;
					if (num == 0)
					{
					}
					return "MHz";
				}
			}
		}

		// Token: 0x170002D6 RID: 726
		// (get) Token: 0x0600094A RID: 2378 RVA: 0x0009322C File Offset: 0x0009142C
		// (set) Token: 0x0600094B RID: 2379 RVA: 0x0009329C File Offset: 0x0009149C
		public double Length
		{
			[CompilerGenerated]
			get
			{
				short num = (short)1695280942;
				short num2 = num;
				num = (short)853536558;
				switch (num2 == num)
				{
				default:
					num = (short)1117061121;
					if (num == 0)
					{
					}
					num = (short)256507904;
					num = (short)696975360;
					if (num == 0)
					{
					}
					return this.double_2;
				}
			}
			[CompilerGenerated]
			set
			{
				short num = (short)1127244063;
				short num2 = num;
				num = (short)2029084959;
				switch (num2 == num)
				{
				default:
					num = (short)1824718849;
					if (num == 0)
					{
					}
					num = (short)945618944;
					num = (short)1579089920;
					if (num == 0)
					{
					}
					this.double_2 = value;
					return;
				}
			}
		}

		// Token: 0x0600094C RID: 2380 RVA: 0x0009330C File Offset: 0x0009150C
		public virtual bool? IsSingleEndedParamersAvailable()
		{
			short num = (short)1888223233;
			if (num == 0)
			{
			}
			num = (short)237076084;
			short num2 = num;
			num = (short)79003252;
			switch (num2 == num)
			{
			default:
				num = (short)1963393024;
				num = (short)1262092288;
				if (num == 0)
				{
				}
				return null;
			}
		}

		// Token: 0x04000350 RID: 848
		private readonly FixtureNames fixName;

		// Token: 0x04000351 RID: 849
		private readonly StandardTypes stdType;

		// Token: 0x04000352 RID: 850
		private bool bool_0;

		// Token: 0x04000353 RID: 851
		private FixtureStandardDataOption fixtureStandardDataOption_0;

		// Token: 0x04000354 RID: 852
		private double double_0 = 50.0;

		// Token: 0x04000355 RID: 853
		private string string_0 = string.Empty;

		// Token: 0x04000356 RID: 854
		[CompilerGenerated]
		private double[] double_1;

		// Token: 0x04000357 RID: 855
		[CompilerGenerated]
		private double double_2;
	}
}
