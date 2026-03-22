using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;

namespace AFR.UI
{
	// Token: 0x020000C6 RID: 198
	[ComVisible(false)]
	public partial class IllustrationDeembedding : UserControl
	{
		// Token: 0x06000D14 RID: 3348 RVA: 0x00002674 File Offset: 0x00000874
		public IllustrationDeembedding()
		{
			this.InitializeComponent();
		}

		// Token: 0x1700041F RID: 1055
		// (get) Token: 0x06000D15 RID: 3349 RVA: 0x000D1AC0 File Offset: 0x000CFCC0
		// (set) Token: 0x06000D16 RID: 3350 RVA: 0x000D1B30 File Offset: 0x000CFD30
		public AutoFixtureRemoval theAFR
		{
			[CompilerGenerated]
			private get
			{
				short num = (short)1894400551;
				short num2 = num;
				num = (short)27345447;
				switch (num2 == num)
				{
				default:
					num = (short)455802880;
					num = (short)890634241;
					if (num == 0)
					{
					}
					num = (short)453378048;
					if (num == 0)
					{
					}
					return this.<theAFR>k__BackingField;
				}
			}
			[CompilerGenerated]
			set
			{
				short num = (short)284919714;
				short num2 = num;
				num = (short)1758234530;
				switch (num2 == num)
				{
				default:
					num = (short)1458962432;
					num = (short)63438849;
					if (num == 0)
					{
					}
					num = (short)409403392;
					if (num == 0)
					{
					}
					this.<theAFR>k__BackingField = value;
					return;
				}
			}
		}

		// Token: 0x17000420 RID: 1056
		// (get) Token: 0x06000D17 RID: 3351 RVA: 0x000D1BA0 File Offset: 0x000CFDA0
		public bool IsSingleEnded
		{
			get
			{
				short num = (short)43544162;
				short num2 = num;
				num = (short)430534242;
				switch (num2 == num)
				{
				default:
					num = (short)958726144;
					num = (short)877264896;
					if (num == 0)
					{
					}
					num = (short)1898315777;
					if (num == 0)
					{
					}
					return this.theAFR.IsSingleEnded;
				}
			}
		}

		// Token: 0x17000421 RID: 1057
		// (get) Token: 0x06000D18 RID: 3352 RVA: 0x000D1C14 File Offset: 0x000CFE14
		public bool IsDifferential
		{
			get
			{
				short num = (short)122714792;
				short num2 = num;
				num = (short)1313372840;
				switch (num2 == num)
				{
				default:
					num = (short)991559680;
					num = (short)828637184;
					if (num == 0)
					{
					}
					num = (short)131989505;
					if (num == 0)
					{
					}
					return this.theAFR.IsDifferential;
				}
			}
		}

		// Token: 0x17000422 RID: 1058
		// (get) Token: 0x06000D19 RID: 3353 RVA: 0x000D1C88 File Offset: 0x000CFE88
		// (set) Token: 0x06000D1A RID: 3354 RVA: 0x000D1CF8 File Offset: 0x000CFEF8
		public FixtureNames[] Fixtures
		{
			[CompilerGenerated]
			get
			{
				short num = (short)449423136;
				short num2 = num;
				num = (short)1890035488;
				switch (num2 == num)
				{
				default:
					num = (short)20905984;
					num = (short)1377239040;
					if (num == 0)
					{
					}
					num = (short)632815617;
					if (num == 0)
					{
					}
					return this.<Fixtures>k__BackingField;
				}
			}
			[CompilerGenerated]
			set
			{
				short num = (short)1762035071;
				short num2 = num;
				num = (short)520324479;
				switch (num2 == num)
				{
				default:
					num = (short)400818176;
					num = (short)1666777088;
					if (num == 0)
					{
					}
					num = (short)2752513;
					if (num == 0)
					{
					}
					this.<Fixtures>k__BackingField = value;
					return;
				}
			}
		}

		// Token: 0x06000D1B RID: 3355 RVA: 0x000D1D68 File Offset: 0x000CFF68
		private int[] GetPnaPorts()
		{
			short num = (short)989986816;
			switch (num)
			{
			}
			List<int> list;
			for (;;)
			{
				int num2 = this.Fixtures.Length;
				num = (short)1500381185;
				int num3 = (int)((IntPtr)num);
				for (;;)
				{
					int num5;
					switch (num3)
					{
					case 0:
						num2 = this.Fixtures.Length * 2;
						num = (short)296747009;
						if (num == 0)
						{
						}
						num = (short)296091650;
						num3 = (int)((IntPtr)num);
						continue;
					case 1:
						if (this.IsDifferential)
						{
							num = (short)185073664;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_15C;
					case 2:
						goto IL_15C;
					case 3:
					{
						int numberOfPort = this.theAFR.thePna.NumberOfPort;
						num = (short)1306001419;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 4:
					{
						num = (short)32899072;
						int numberOfPort;
						num2 = numberOfPort;
						num = (short)1450180616;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 5:
					case 10:
						num = (short)1948123142;
						num3 = (int)((IntPtr)num);
						continue;
					case 6:
					{
						num = (short)695238807;
						short num4 = num;
						num = (short)1582465175;
						switch ((num4 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_25;
						default:
							num = (short)1535574016;
							if (num == 0)
							{
							}
							if (num5 > num2)
							{
								num = (short)1999372295;
								num3 = (int)((IntPtr)num);
								continue;
							}
							list.Add(num5);
							num5++;
							num = (short)120389637;
							num3 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 7:
						goto IL_20E;
					case 8:
						goto IL_3C;
					case 9:
						if (this.theAFR.thePna != null)
						{
							num = (short)1579155459;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_3C;
					case 11:
					{
						int numberOfPort;
						if (numberOfPort > num2)
						{
							goto IL_25;
						}
						goto IL_3C;
					}
					}
					break;
					IL_25:
					num = (short)1321730052;
					num3 = (int)((IntPtr)num);
					continue;
					IL_3C:
					list = new List<int>();
					num5 = 1;
					num = (short)2053046282;
					num3 = (int)((IntPtr)num);
					continue;
					IL_15C:
					num = (short)1157103625;
					num3 = (int)((IntPtr)num);
				}
			}
			IL_20E:
			return list.ToArray();
		}

		// Token: 0x17000423 RID: 1059
		// (get) Token: 0x06000D1C RID: 3356 RVA: 0x000D1F8C File Offset: 0x000D018C
		// (set) Token: 0x06000D1D RID: 3357 RVA: 0x000D1FFC File Offset: 0x000D01FC
		public List<DeembedPorts> PreviousDeembeddingPortsMapping
		{
			[CompilerGenerated]
			get
			{
				short num = (short)1143628416;
				short num2 = num;
				num = (short)347366016;
				switch (num2 == num)
				{
				default:
					num = (short)379977728;
					num = (short)1938948097;
					if (num == 0)
					{
					}
					num = (short)693239808;
					if (num == 0)
					{
					}
					return this.<PreviousDeembeddingPortsMapping>k__BackingField;
				}
			}
			[CompilerGenerated]
			set
			{
				short num = (short)1467497390;
				short num2 = num;
				num = (short)1341275054;
				switch (num2 == num)
				{
				default:
					num = (short)360120320;
					num = (short)1213792256;
					if (num == 0)
					{
					}
					num = (short)735576065;
					if (num == 0)
					{
					}
					this.<PreviousDeembeddingPortsMapping>k__BackingField = value;
					return;
				}
			}
		}

		// Token: 0x06000D1E RID: 3358 RVA: 0x000D206C File Offset: 0x000D026C
		public void Update()
		{
			short num = (short)600698773;
			short num2 = num;
			num = (short)1242230677;
			int num3;
			bool ignoringUIEvents;
			switch ((num2 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_9D:
				if (!base.IsInitialized)
				{
					num = (short)1675755520;
					num3 = (int)((IntPtr)num);
				}
				else
				{
					ignoringUIEvents = this._ignoringUIEvents;
					num = (short)452001794;
					num3 = (int)((IntPtr)num);
				}
				break;
			default:
				num = (short)2128150528;
				num = (short)1896808448;
				if (num == 0)
				{
				}
				num = (short)1108606977;
				num3 = (int)((IntPtr)num);
				break;
			}
			switch (num3)
			{
			case 0:
				num = (short)1525481473;
				if (num == 0)
				{
				}
				return;
			case 1:
				goto IL_9D;
			case 2:
				try
				{
					this._ignoringUIEvents = true;
					this.Update_Create_UCtrls();
					this.Update_ComboBoxes();
					this.Update_CheckBoxes_CheckAll();
				}
				finally
				{
					this._ignoringUIEvents = ignoringUIEvents;
				}
				return;
			default:
				goto IL_9D;
			}
		}

		// Token: 0x06000D1F RID: 3359 RVA: 0x000D2168 File Offset: 0x000D0368
		private void Update_Create_UCtrls()
		{
			short num = (short)47644672;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_A4;
				case 1:
				{
					if (this.theAFR.IsOnlyOneFixture)
					{
						num = (short)348585986;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)254672896;
					num = (short)777058779;
					short num3 = num;
					num = (short)81131995;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_16;
					}
					goto Block_2;
				}
				case 2:
					goto IL_125;
				case 3:
				case 5:
					break;
				case 4:
					this.Update_CreateCfgs_SingleEnded();
					num = (short)1023016965;
					num2 = (int)((IntPtr)num);
					continue;
				default:
					goto IL_A4;
				}
				IL_16:
				num = (short)88145921;
				num2 = (int)((IntPtr)num);
				continue;
				IL_A4:
				if (this.IsSingleEnded)
				{
					num = (short)2024013828;
					num2 = (int)((IntPtr)num);
				}
				else
				{
					this.Update_CreateCfgs_Differential();
					num = (short)2020540419;
					num2 = (int)((IntPtr)num);
				}
			}
			Block_2:
			num = (short)1649737729;
			if (num == 0)
			{
			}
			num = (short)491126784;
			if (num == 0)
			{
			}
			this.gridRightHeaderTextblocks.Visibility = Visibility.Visible;
			return;
			IL_125:
			this.gridRightHeaderTextblocks.Visibility = Visibility.Collapsed;
		}

		// Token: 0x06000D20 RID: 3360 RVA: 0x000D22A8 File Offset: 0x000D04A8
		private void Update_CreateCfgs_SingleEnded()
		{
			short num = (short)817496064;
			switch (num)
			{
			default:
			{
				num = (short)1295712267;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					IEnumerator enumerator;
					bool flag;
					UCtrlCfgPna2PortsDeembedding uctrlCfgPna2PortsDeembedding;
					int num4;
					int num5;
					switch (num2)
					{
					case 0:
						goto IL_4D0;
					case 1:
					{
						int numOfVisibleLanes;
						if (numOfVisibleLanes != this.stackpanelCfgs.Children.Count)
						{
							num = (short)723189772;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_4D0;
					}
					case 2:
						goto IL_47C;
					case 3:
					{
						try
						{
							num = (short)715390976;
							num2 = (int)((IntPtr)num);
							for (;;)
							{
								switch (num2)
								{
								case 1:
									if (!(enumerator.Current is UCtrlCfgPna2PortsDeembedding))
									{
										num = (short)1202978818;
										num2 = (int)((IntPtr)num);
										continue;
									}
									break;
								case 2:
									flag = true;
									num = (short)1037238275;
									num2 = (int)((IntPtr)num);
									continue;
								case 3:
									goto IL_40E;
								case 4:
									num = (short)1383792646;
									num2 = (int)((IntPtr)num);
									continue;
								case 5:
									if (!enumerator.MoveNext())
									{
										num = (short)526319620;
										num2 = (int)((IntPtr)num);
										continue;
									}
									num = (short)1334312961;
									num2 = (int)((IntPtr)num);
									continue;
								case 6:
									goto IL_413;
								}
								num = (short)1520369669;
								num2 = (int)((IntPtr)num);
							}
							IL_40E:
							IL_413:
							goto IL_4E7;
						}
						finally
						{
							for (;;)
							{
								IDisposable disposable = enumerator as IDisposable;
								num = (short)983433217;
								num2 = (int)((IntPtr)num);
								for (;;)
								{
									switch (num2)
									{
									case 0:
										disposable.Dispose();
										num = (short)1584988162;
										num2 = (int)((IntPtr)num);
										continue;
									case 1:
										if (disposable != null)
										{
											num = (short)849936384;
											num2 = (int)((IntPtr)num);
											continue;
										}
										goto IL_47B;
									case 2:
										goto IL_47B;
									}
									break;
								}
							}
							IL_47B:;
						}
						goto IL_47C;
						IL_4E7:
						int numOfVisibleLanes = this.GetNumOfVisibleLanes();
						num = (short)1615396865;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 4:
					case 10:
						num = (short)1225719817;
						num2 = (int)((IntPtr)num);
						continue;
					case 5:
						return;
					case 6:
						if (flag)
						{
							num = (short)2045050901;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					case 7:
						num = (short)370081793;
						if (num != 0)
						{
							goto IL_D8;
						}
						goto IL_D8;
					case 8:
						goto IL_155;
					case 9:
					{
						int numOfVisibleLanes;
						int num3;
						if (num3 >= numOfVisibleLanes)
						{
							num = (short)2016346132;
							num2 = (int)((IntPtr)num);
							continue;
						}
						UCtrlCfgPna2PortsDeembedding element = new UCtrlCfgPna2PortsDeembedding();
						this.stackpanelCfgs.Children.Add(element);
						num3++;
						num = (short)1902903306;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 11:
						goto IL_258;
					case 12:
						num = (short)869531648;
						flag = true;
						num = (short)1976762368;
						num2 = (int)((IntPtr)num);
						continue;
					case 13:
						uctrlCfgPna2PortsDeembedding.FixtureBName = this.Fixtures[num4];
						num4++;
						num = (short)869859346;
						num2 = (int)((IntPtr)num);
						continue;
					case 14:
						goto IL_177;
					case 15:
						if (num4 < this.Fixtures.Length)
						{
							num = (short)1805254669;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_EF;
					case 16:
					{
						int numOfVisibleLanes;
						if (num5 >= numOfVisibleLanes)
						{
							num = (short)1762131985;
							num2 = (int)((IntPtr)num);
							continue;
						}
						uctrlCfgPna2PortsDeembedding = (this.stackpanelCfgs.Children[num5] as UCtrlCfgPna2PortsDeembedding);
						uctrlCfgPna2PortsDeembedding.theAFR = this.theAFR;
						num = (short)747569160;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 17:
						return;
					case 18:
						goto IL_EF;
					case 19:
						goto IL_D8;
					case 20:
						break;
					case 21:
					{
						this.stackpanelCfgs.Children.Clear();
						int num3 = 0;
						num = (short)2076377092;
						num2 = (int)((IntPtr)num);
						continue;
					}
					default:
						goto IL_258;
					}
					num4 = 0;
					num5 = 0;
					num = (short)315686919;
					num2 = (int)((IntPtr)num);
					continue;
					IL_D8:
					num = (short)7798800;
					num2 = (int)((IntPtr)num);
					continue;
					IL_EF:
					uctrlCfgPna2PortsDeembedding.Update();
					num5++;
					num = (short)245192601;
					short num6 = num;
					num = (short)543250329;
					switch ((num6 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						IL_155:
						if (num4 < this.Fixtures.Length)
						{
							num = (short)792985602;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					default:
						num = (short)715456512;
						if (num == 0)
						{
						}
						num = (short)134938643;
						num2 = (int)((IntPtr)num);
						continue;
					}
					IL_177:
					num = (short)1271529487;
					num2 = (int)((IntPtr)num);
					continue;
					IL_258:
					if (!this.IsSingleEnded)
					{
						num = (short)383254533;
						num2 = (int)((IntPtr)num);
						continue;
					}
					flag = false;
					enumerator = this.stackpanelCfgs.Children.GetEnumerator();
					num = (short)904527875;
					num2 = (int)((IntPtr)num);
					continue;
					IL_47C:
					uctrlCfgPna2PortsDeembedding.FixtureAName = this.Fixtures[num4];
					num4++;
					num = (short)1863843854;
					num2 = (int)((IntPtr)num);
					continue;
					IL_4D0:
					num = (short)1535901702;
					num2 = (int)((IntPtr)num);
				}
				return;
			}
			}
		}

		// Token: 0x06000D21 RID: 3361 RVA: 0x000D27CC File Offset: 0x000D09CC
		private void Update_CreateCfgs_Differential()
		{
			short num = (short)1615331328;
			switch (num)
			{
			default:
			{
				num = (short)1604321294;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					bool flag;
					int num5;
					UCtrlCfgPna4PortsDeembedding uctrlCfgPna4PortsDeembedding;
					int num6;
					IEnumerator enumerator;
					switch (num2)
					{
					case 0:
					case 17:
						num = (short)857473030;
						num2 = (int)((IntPtr)num);
						continue;
					case 1:
						goto IL_457;
					case 2:
						return;
					case 3:
						flag = true;
						num = (short)823590932;
						num2 = (int)((IntPtr)num);
						continue;
					case 4:
						goto IL_49D;
					case 5:
					{
						this.stackpanelCfgs.Children.Clear();
						int num3 = 0;
						num = (short)1543897105;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 6:
					{
						int num3;
						int num4;
						if (num3 >= num4)
						{
							num = (short)840302616;
							num2 = (int)((IntPtr)num);
							continue;
						}
						UCtrlCfgPna4PortsDeembedding element = new UCtrlCfgPna4PortsDeembedding();
						this.stackpanelCfgs.Children.Add(element);
						num3++;
						num = (short)962723840;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 7:
						if (num5 < this.Fixtures.Length)
						{
							num = (short)1026818059;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_49D;
					case 8:
						return;
					case 9:
					case 21:
						num = (short)294715404;
						num2 = (int)((IntPtr)num);
						continue;
					case 10:
						num = (short)1054801920;
						if (num5 < this.Fixtures.Length)
						{
							num = (short)1198915607;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_457;
					case 11:
						uctrlCfgPna4PortsDeembedding.FixtureAName = this.Fixtures[num5];
						num5++;
						num = (short)573571076;
						num2 = (int)((IntPtr)num);
						continue;
					case 12:
					{
						int num4;
						if (num6 >= num4)
						{
							num = (short)1982201858;
							num2 = (int)((IntPtr)num);
							continue;
						}
						uctrlCfgPna4PortsDeembedding = (this.stackpanelCfgs.Children[num6] as UCtrlCfgPna4PortsDeembedding);
						uctrlCfgPna4PortsDeembedding.theAFR = this.theAFR;
						num = (short)423297031;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 13:
					{
						num = (short)1025727981;
						short num7 = num;
						num = (short)264265197;
						switch ((num7 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_2D9;
						default:
							num = (short)271712257;
							if (num == 0)
							{
							}
							num = (short)1835925504;
							if (num == 0)
							{
							}
							if (flag)
							{
								num = (short)1993342981;
								num2 = (int)((IntPtr)num);
								continue;
							}
							break;
						}
						break;
					}
					case 14:
						goto IL_2F0;
					case 15:
					{
						try
						{
							num = (short)1574043648;
							num2 = (int)((IntPtr)num);
							for (;;)
							{
								switch (num2)
								{
								case 1:
									num = (short)2142961670;
									num2 = (int)((IntPtr)num);
									continue;
								case 2:
									if (!(enumerator.Current is UCtrlCfgPna4PortsDeembedding))
									{
										num = (short)95289347;
										num2 = (int)((IntPtr)num);
										continue;
									}
									break;
								case 3:
									flag = true;
									num = (short)1109262341;
									num2 = (int)((IntPtr)num);
									continue;
								case 4:
									if (!enumerator.MoveNext())
									{
										num = (short)1719795713;
										num2 = (int)((IntPtr)num);
										continue;
									}
									num = (short)212533250;
									num2 = (int)((IntPtr)num);
									continue;
								case 5:
									goto IL_26B;
								case 6:
									goto IL_270;
								}
								num = (short)524292;
								num2 = (int)((IntPtr)num);
							}
							IL_26B:
							IL_270:
							goto IL_54A;
						}
						finally
						{
							for (;;)
							{
								IDisposable disposable = enumerator as IDisposable;
								num = (short)829751297;
								num2 = (int)((IntPtr)num);
								for (;;)
								{
									switch (num2)
									{
									case 0:
										disposable.Dispose();
										num = (short)817430530;
										num2 = (int)((IntPtr)num);
										continue;
									case 1:
										if (disposable != null)
										{
											num = (short)1901658112;
											num2 = (int)((IntPtr)num);
											continue;
										}
										goto IL_2D8;
									case 2:
										goto IL_2D8;
									}
									break;
								}
							}
							IL_2D8:;
						}
						goto IL_2D9;
						IL_54A:
						int num4 = this.Fixtures.Length / 2;
						goto IL_2D9;
					}
					case 16:
					{
						int num4;
						if (num4 < 1)
						{
							num = (short)1559691286;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_12B;
					}
					case 18:
					{
						int num4;
						if (num4 != this.stackpanelCfgs.Children.Count)
						{
							num = (short)197328899;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_114;
					}
					case 19:
						goto IL_12B;
					case 20:
						goto IL_114;
					case 22:
					{
						int num4 = 1;
						num = (short)1199505427;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 23:
						uctrlCfgPna4PortsDeembedding.FixtureBName = this.Fixtures[num5];
						num5++;
						num = (short)2143551489;
						num2 = (int)((IntPtr)num);
						continue;
					case 24:
						break;
					default:
						goto IL_2F0;
					}
					num5 = 0;
					num6 = 0;
					num = (short)1606615061;
					num2 = (int)((IntPtr)num);
					continue;
					IL_114:
					num = (short)500105229;
					num2 = (int)((IntPtr)num);
					continue;
					IL_12B:
					num = (short)2040856594;
					num2 = (int)((IntPtr)num);
					continue;
					IL_2D9:
					num = (short)1646788624;
					num2 = (int)((IntPtr)num);
					continue;
					IL_2F0:
					if (!this.IsDifferential)
					{
						num = (short)188153864;
						num2 = (int)((IntPtr)num);
						continue;
					}
					flag = false;
					enumerator = this.stackpanelCfgs.Children.GetEnumerator();
					num = (short)1259667471;
					num2 = (int)((IntPtr)num);
					continue;
					IL_457:
					uctrlCfgPna4PortsDeembedding.Update();
					num6++;
					num = (short)1699676169;
					num2 = (int)((IntPtr)num);
					continue;
					IL_49D:
					num = (short)2055340042;
					num2 = (int)((IntPtr)num);
				}
				return;
			}
			}
		}

		// Token: 0x06000D22 RID: 3362 RVA: 0x000D2D44 File Offset: 0x000D0F44
		private void Update_ComboBoxes()
		{
			short num = (short)1297154048;
			switch (num)
			{
			default:
			{
				List<ComboBox> allComboBoxes;
				List<DeembedPorts>.Enumerator enumerator2;
				int num5;
				for (;;)
				{
					int[] pnaPorts = this.GetPnaPorts();
					allComboBoxes = this.GetAllComboBoxes();
					List<ComboBox>.Enumerator enumerator = allComboBoxes.GetEnumerator();
					for (;;)
					{
						IL_31:
						num = (short)839712773;
						int num2 = (int)((IntPtr)num);
						for (;;)
						{
							int numOfVisibleLanes;
							switch (num2)
							{
							case 0:
							{
								bool flag = true;
								num = (short)1333592079;
								num2 = (int)((IntPtr)num);
								continue;
							}
							case 1:
								enumerator2 = this.PreviousDeembeddingPortsMapping.GetEnumerator();
								num = (short)1892352012;
								num2 = (int)((IntPtr)num);
								continue;
							case 2:
							{
								bool flag;
								if (flag)
								{
									num = (short)1132003337;
									num2 = (int)((IntPtr)num);
									continue;
								}
								return;
							}
							case 3:
							case 11:
								goto IL_532;
							case 4:
								goto IL_7AD;
							case 5:
							{
								try
								{
									num = (short)1588068352;
									num2 = (int)((IntPtr)num);
									for (;;)
									{
										switch (num2)
										{
										case 2:
											goto IL_710;
										case 3:
											if (!enumerator.MoveNext())
											{
												num = (short)1306722308;
												num2 = (int)((IntPtr)num);
												continue;
											}
											enumerator.Current.ItemsSource = pnaPorts;
											num = (short)992411649;
											num2 = (int)((IntPtr)num);
											continue;
										case 4:
											num = (short)1966604290;
											num2 = (int)((IntPtr)num);
											continue;
										}
										num = (short)423493635;
										num2 = (int)((IntPtr)num);
									}
									IL_710:;
								}
								finally
								{
									((IDisposable)enumerator).Dispose();
								}
								int num3 = 0;
								num = (short)1537998859;
								num2 = (int)((IntPtr)num);
								continue;
							}
							case 6:
								num = (short)42598401;
								if (num == 0)
								{
								}
								num = (short)664731658;
								num2 = (int)((IntPtr)num);
								continue;
							case 7:
							{
								int num3;
								if (num3 >= allComboBoxes.Count)
								{
									num = (short)1748631565;
									num2 = (int)((IntPtr)num);
									continue;
								}
								num = (short)2106851328;
								allComboBoxes[num3].SelectedIndex = num3;
								num3++;
								num = (short)394461187;
								num2 = (int)((IntPtr)num);
								continue;
							}
							case 8:
								if (this.PreviousDeembeddingPortsMapping != null)
								{
									num = (short)1482424326;
									num2 = (int)((IntPtr)num);
									continue;
								}
								return;
							case 9:
							{
								num = (short)603381570;
								short num4 = num;
								num = (short)293986114;
								switch ((num4 == num) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_31;
								default:
									num = (short)1751056384;
									if (num == 0)
									{
									}
									num5 = 0;
									enumerator2 = this.PreviousDeembeddingPortsMapping.GetEnumerator();
									num = (short)896270340;
									num2 = (int)((IntPtr)num);
									continue;
								}
								break;
							}
							case 10:
								if (this.PreviousDeembeddingPortsMapping.Count == numOfVisibleLanes)
								{
									num = (short)1108148224;
									num2 = (int)((IntPtr)num);
									continue;
								}
								return;
							case 12:
								try
								{
									num = (short)1652686855;
									num2 = (int)((IntPtr)num);
									for (;;)
									{
										switch (num2)
										{
										case 0:
										{
											DeembedPorts deembedPorts;
											if (!deembedPorts.IsSingleEndedTwoPort)
											{
												num = (short)1336016908;
												num2 = (int)((IntPtr)num);
												continue;
											}
											num = (short)1985675265;
											num2 = (int)((IntPtr)num);
											continue;
										}
										case 1:
										{
											DeembedPorts deembedPorts;
											if (!pnaPorts.Contains((int)deembedPorts.Pna1stPort))
											{
												num = (short)1945108489;
												num2 = (int)((IntPtr)num);
												continue;
											}
											num = (short)1964048394;
											num2 = (int)((IntPtr)num);
											continue;
										}
										case 2:
											goto IL_510;
										case 3:
											goto IL_515;
										case 4:
											goto IL_51A;
										case 5:
										{
											bool flag = false;
											num = (short)1802305542;
											num2 = (int)((IntPtr)num);
											continue;
										}
										case 6:
											goto IL_51F;
										case 8:
										{
											if (!enumerator2.MoveNext())
											{
												num = (short)906690571;
												num2 = (int)((IntPtr)num);
												continue;
											}
											DeembedPorts deembedPorts = enumerator2.Current;
											num = (short)1046872064;
											num2 = (int)((IntPtr)num);
											continue;
										}
										case 9:
										{
											bool flag = false;
											num = (short)1986461699;
											num2 = (int)((IntPtr)num);
											continue;
										}
										case 10:
										{
											DeembedPorts deembedPorts;
											if (!pnaPorts.Contains((int)deembedPorts.Pna2ndPort))
											{
												num = (short)1404108805;
												num2 = (int)((IntPtr)num);
												continue;
											}
											break;
										}
										case 11:
											num = (short)434241538;
											num2 = (int)((IntPtr)num);
											continue;
										case 12:
										{
											bool flag = false;
											num = (short)1975713796;
											num2 = (int)((IntPtr)num);
											continue;
										}
										}
										num = (short)210763784;
										num2 = (int)((IntPtr)num);
									}
									IL_510:
									IL_515:
									IL_51A:
									IL_51F:
									goto IL_796;
								}
								finally
								{
									((IDisposable)enumerator2).Dispose();
								}
								goto IL_532;
							case 13:
								goto IL_358;
							case 14:
								try
								{
									num = (short)806223885;
									num2 = (int)((IntPtr)num);
									for (;;)
									{
										switch (num2)
										{
										case 0:
											goto IL_32C;
										case 1:
										{
											bool flag = false;
											num = (short)466812931;
											num2 = (int)((IntPtr)num);
											continue;
										}
										case 2:
											goto IL_331;
										case 3:
											goto IL_336;
										case 4:
										{
											DeembedPorts deembedPorts2;
											if (!deembedPorts2.IsSingleEndedFourPorts)
											{
												num = (short)903020562;
												num2 = (int)((IntPtr)num);
												continue;
											}
											num = (short)434176010;
											num2 = (int)((IntPtr)num);
											continue;
										}
										case 5:
											num = (short)109838347;
											num2 = (int)((IntPtr)num);
											continue;
										case 6:
										{
											if (!enumerator2.MoveNext())
											{
												num = (short)1270284293;
												num2 = (int)((IntPtr)num);
												continue;
											}
											DeembedPorts deembedPorts2 = enumerator2.Current;
											num = (short)1645477892;
											num2 = (int)((IntPtr)num);
											continue;
										}
										case 7:
										{
											DeembedPorts deembedPorts2;
											if (!pnaPorts.Contains((int)deembedPorts2.Pna2ndPort))
											{
												num = (short)831127553;
												num2 = (int)((IntPtr)num);
												continue;
											}
											num = (short)783024142;
											num2 = (int)((IntPtr)num);
											continue;
										}
										case 8:
										{
											bool flag = false;
											num = (short)28049423;
											num2 = (int)((IntPtr)num);
											continue;
										}
										case 9:
											goto IL_33B;
										case 10:
										{
											DeembedPorts deembedPorts2;
											if (!pnaPorts.Contains((int)deembedPorts2.Pna1stPort))
											{
												num = (short)1515257868;
												num2 = (int)((IntPtr)num);
												continue;
											}
											num = (short)1380974599;
											num2 = (int)((IntPtr)num);
											continue;
										}
										case 11:
											goto IL_340;
										case 12:
										{
											bool flag = false;
											num = (short)572391424;
											num2 = (int)((IntPtr)num);
											continue;
										}
										case 14:
										{
											DeembedPorts deembedPorts2;
											if (!pnaPorts.Contains((int)deembedPorts2.Pna3rdPort))
											{
												num = (short)891944977;
												num2 = (int)((IntPtr)num);
												continue;
											}
											num = (short)1836449808;
											num2 = (int)((IntPtr)num);
											continue;
										}
										case 15:
											goto IL_345;
										case 16:
										{
											DeembedPorts deembedPorts2;
											if (!pnaPorts.Contains((int)deembedPorts2.Pna4thPort))
											{
												num = (short)1394343944;
												num2 = (int)((IntPtr)num);
												continue;
											}
											break;
										}
										case 17:
										{
											bool flag = false;
											num = (short)1557594121;
											num2 = (int)((IntPtr)num);
											continue;
										}
										case 18:
										{
											bool flag = false;
											num = (short)1520566274;
											num2 = (int)((IntPtr)num);
											continue;
										}
										}
										num = (short)2138701830;
										num2 = (int)((IntPtr)num);
									}
									IL_32C:
									IL_331:
									IL_336:
									IL_33B:
									IL_340:
									IL_345:
									goto IL_796;
								}
								finally
								{
									((IDisposable)enumerator2).Dispose();
								}
								goto IL_358;
							case 15:
								if (this.IsSingleEnded)
								{
									num = (short)735772673;
									num2 = (int)((IntPtr)num);
									continue;
								}
								enumerator2 = this.PreviousDeembeddingPortsMapping.GetEnumerator();
								num = (short)1094451214;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto Block_1;
							IL_358:
							numOfVisibleLanes = this.GetNumOfVisibleLanes();
							num = (short)1138884616;
							num2 = (int)((IntPtr)num);
							continue;
							IL_532:
							num = (short)2086141959;
							num2 = (int)((IntPtr)num);
							continue;
							IL_796:
							num = (short)1482555394;
							num2 = (int)((IntPtr)num);
						}
					}
					Block_1:;
				}
				IL_7AD:
				try
				{
					num = (short)90898434;
					int num2 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num2)
						{
						case 0:
						{
							if (this.IsSingleEnded)
							{
								num = (short)1422983174;
								num2 = (int)((IntPtr)num);
								continue;
							}
							DeembedPorts deembedPorts3;
							int pna1stPort = (int)deembedPorts3.Pna1stPort;
							int pna2ndPort = (int)deembedPorts3.Pna2ndPort;
							int pna3rdPort = (int)deembedPorts3.Pna3rdPort;
							int pna4thPort = (int)deembedPorts3.Pna4thPort;
							allComboBoxes[num5].SelectedValue = pna1stPort;
							num5++;
							allComboBoxes[num5].SelectedValue = pna2ndPort;
							num5++;
							allComboBoxes[num5].SelectedValue = pna3rdPort;
							num5++;
							allComboBoxes[num5].SelectedValue = pna4thPort;
							num5++;
							num = (short)1402601475;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 1:
						{
							if (!enumerator2.MoveNext())
							{
								num = (short)1299513348;
								num2 = (int)((IntPtr)num);
								continue;
							}
							DeembedPorts deembedPorts3 = enumerator2.Current;
							num = (short)1411186688;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 4:
							num = (short)1035796485;
							num2 = (int)((IntPtr)num);
							continue;
						case 5:
							goto IL_979;
						case 6:
						{
							DeembedPorts deembedPorts3;
							int pna1stPort2 = (int)deembedPorts3.Pna1stPort;
							int pna2ndPort2 = (int)deembedPorts3.Pna2ndPort;
							allComboBoxes[num5].SelectedValue = pna1stPort2;
							num5++;
							allComboBoxes[num5].SelectedValue = pna2ndPort2;
							num5++;
							num = (short)1945108487;
							num2 = (int)((IntPtr)num);
							continue;
						}
						}
						num = (short)2137587713;
						num2 = (int)((IntPtr)num);
					}
					IL_979:;
				}
				finally
				{
					((IDisposable)enumerator2).Dispose();
				}
				return;
			}
			}
		}

		// Token: 0x06000D23 RID: 3363 RVA: 0x000D3740 File Offset: 0x000D1940
		private void Update_CheckBoxes_CheckAll()
		{
			short num = (short)233963520;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					num = (short)319356928;
					break;
				case 1:
				{
					num = (short)1888579172;
					short num3 = num;
					num = (short)617639524;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_46;
					}
					goto Block_1;
				}
				case 2:
					goto IL_C2;
				}
				IL_46:
				if (!base.IsInitialized)
				{
					num = (short)1599930369;
					num2 = (int)((IntPtr)num);
				}
				else
				{
					List<CheckBox>.Enumerator enumerator = this.GetAllCheckBoxes().GetEnumerator();
					num = (short)759103490;
					num2 = (int)((IntPtr)num);
				}
			}
			Block_1:
			num = (short)1248002048;
			if (num == 0)
			{
			}
			num = (short)812187649;
			if (num == 0)
			{
			}
			return;
			IL_C2:
			try
			{
				num = (short)492765185;
				num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						bool? isChecked;
						if (isChecked == null)
						{
							num = (short)720896003;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 2:
						goto IL_1A3;
					case 3:
					{
						CheckBox checkBox;
						checkBox.IsChecked = new bool?(true);
						num = (short)658964486;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 4:
						num = (short)982319106;
						num2 = (int)((IntPtr)num);
						continue;
					case 5:
					{
						List<CheckBox>.Enumerator enumerator;
						if (!enumerator.MoveNext())
						{
							num = (short)1370357764;
							num2 = (int)((IntPtr)num);
							continue;
						}
						CheckBox checkBox = enumerator.Current;
						bool? isChecked = checkBox.IsChecked;
						num = (short)1942880256;
						num2 = (int)((IntPtr)num);
						continue;
					}
					}
					num = (short)393084933;
					num2 = (int)((IntPtr)num);
				}
				IL_1A3:;
			}
			finally
			{
				List<CheckBox>.Enumerator enumerator;
				((IDisposable)enumerator).Dispose();
			}
		}

		// Token: 0x06000D24 RID: 3364 RVA: 0x000D3910 File Offset: 0x000D1B10
		private int GetNumOfVisibleLanes()
		{
			short num = (short)1711865856;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 1:
					return 0;
				case 2:
				{
					num = (short)1638400000;
					int num3 = 1;
					num = (short)1997012995;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 3:
				{
					int num3;
					return num3;
				}
				case 4:
				{
					int num3;
					if (num3 < 1)
					{
						num = (short)1153892354;
						num2 = (int)((IntPtr)num);
						continue;
					}
					return num3;
				}
				}
				if (this.Fixtures.Length == 0)
				{
					num = (short)568721409;
					if (num == 0)
					{
					}
					num = (short)2008118180;
					short num4 = num;
					num = (short)125399972;
					switch ((num4 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						num = (short)31129600;
						if (num == 0)
						{
						}
						num = (short)1711276033;
						num2 = (int)((IntPtr)num);
						break;
					}
				}
				else
				{
					int num3 = this.Fixtures.Length / 2;
					num = (short)1618083844;
					num2 = (int)((IntPtr)num);
				}
			}
			return 0;
		}

		// Token: 0x06000D25 RID: 3365 RVA: 0x000D3A20 File Offset: 0x000D1C20
		private List<ComboBox> GetAllComboBoxes()
		{
			short num = (short)1692336128;
			switch (num)
			{
			default:
			{
				num = (short)998768641;
				if (num == 0)
				{
				}
				num = (short)1622912076;
				short num2 = num;
				num = (short)425569356;
				List<ComboBox> list;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					return list;
				case 1:
					break;
				default:
					num = (short)1538981888;
					break;
				}
				num = (short)36110336;
				if (num != 0)
				{
				}
				IEnumerator enumerator;
				for (;;)
				{
					list = new List<ComboBox>();
					num = (short)365690880;
					int num3 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num3)
						{
						case 0:
							if (this.IsSingleEnded)
							{
								num = (short)576061442;
								num3 = (int)((IntPtr)num);
								continue;
							}
							enumerator = this.stackpanelCfgs.Children.GetEnumerator();
							num = (short)746455041;
							num3 = (int)((IntPtr)num);
							continue;
						case 1:
							goto IL_10F;
						case 2:
							enumerator = this.stackpanelCfgs.Children.GetEnumerator();
							num = (short)1770520579;
							num3 = (int)((IntPtr)num);
							continue;
						case 3:
							goto IL_38E;
						}
						break;
					}
				}
				IL_10F:
				try
				{
					num = (short)1631715338;
					int num3 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num3)
						{
						case 0:
						{
							UCtrlCfgPna4PortsDeembedding uctrlCfgPna4PortsDeembedding;
							list.Add(uctrlCfgPna4PortsDeembedding.ComboBox3);
							num = (short)202964994;
							num3 = (int)((IntPtr)num);
							continue;
						}
						case 1:
							num = (short)715456517;
							num3 = (int)((IntPtr)num);
							continue;
						case 2:
							goto IL_234;
						case 3:
						case 10:
							goto IL_1B5;
						case 4:
						{
							if (!enumerator.MoveNext())
							{
								num = (short)1135345665;
								num3 = (int)((IntPtr)num);
								continue;
							}
							UCtrlCfgPna4PortsDeembedding uctrlCfgPna4PortsDeembedding = enumerator.Current as UCtrlCfgPna4PortsDeembedding;
							num = (short)602472463;
							num3 = (int)((IntPtr)num);
							continue;
						}
						case 5:
							goto IL_328;
						case 6:
						{
							UCtrlCfgPna4PortsDeembedding uctrlCfgPna4PortsDeembedding;
							list.Add(uctrlCfgPna4PortsDeembedding.ComboBox1);
							num = (short)177471497;
							num3 = (int)((IntPtr)num);
							continue;
						}
						case 7:
						{
							UCtrlCfgPna4PortsDeembedding uctrlCfgPna4PortsDeembedding;
							if (uctrlCfgPna4PortsDeembedding.ComboBox3 != null)
							{
								num = (short)546570240;
								num3 = (int)((IntPtr)num);
								continue;
							}
							goto IL_234;
						}
						case 8:
						{
							UCtrlCfgPna4PortsDeembedding uctrlCfgPna4PortsDeembedding;
							list.Add(uctrlCfgPna4PortsDeembedding.ComboBox2);
							num = (short)1396047885;
							num3 = (int)((IntPtr)num);
							continue;
						}
						case 9:
							break;
						case 11:
						{
							UCtrlCfgPna4PortsDeembedding uctrlCfgPna4PortsDeembedding;
							list.Add(uctrlCfgPna4PortsDeembedding.ComboBox4);
							num = (short)83034115;
							num3 = (int)((IntPtr)num);
							continue;
						}
						case 12:
						{
							UCtrlCfgPna4PortsDeembedding uctrlCfgPna4PortsDeembedding;
							if (uctrlCfgPna4PortsDeembedding.ComboBox4 != null)
							{
								num = (short)643170315;
								num3 = (int)((IntPtr)num);
								continue;
							}
							goto IL_1B5;
						}
						case 13:
							goto IL_17E;
						case 14:
						{
							UCtrlCfgPna4PortsDeembedding uctrlCfgPna4PortsDeembedding;
							if (uctrlCfgPna4PortsDeembedding.ComboBox2 != null)
							{
								num = (short)1535967240;
								num3 = (int)((IntPtr)num);
								continue;
							}
							goto IL_17E;
						}
						case 15:
						{
							UCtrlCfgPna4PortsDeembedding uctrlCfgPna4PortsDeembedding;
							if (uctrlCfgPna4PortsDeembedding.ComboBox1 != null)
							{
								num = (short)36569094;
								num3 = (int)((IntPtr)num);
								continue;
							}
							break;
						}
						default:
							goto IL_1B5;
						}
						num = (short)1372848142;
						num3 = (int)((IntPtr)num);
						continue;
						IL_17E:
						num = (short)636354567;
						num3 = (int)((IntPtr)num);
						continue;
						IL_1B5:
						num = (short)1080098820;
						num3 = (int)((IntPtr)num);
						continue;
						IL_234:
						num = (short)606863372;
						num3 = (int)((IntPtr)num);
					}
					IL_328:
					return list;
				}
				finally
				{
					for (;;)
					{
						IDisposable disposable = enumerator as IDisposable;
						num = (short)328400896;
						int num3 = (int)((IntPtr)num);
						for (;;)
						{
							switch (num3)
							{
							case 0:
								if (disposable != null)
								{
									num = (short)862650369;
									num3 = (int)((IntPtr)num);
									continue;
								}
								goto IL_38D;
							case 1:
								disposable.Dispose();
								num = (short)2107179010;
								num3 = (int)((IntPtr)num);
								continue;
							case 2:
								goto IL_38D;
							}
							break;
						}
					}
					IL_38D:;
				}
				IL_38E:
				try
				{
					num = (short)1955069956;
					int num3 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num3)
						{
						case 0:
							goto IL_3FB;
						case 1:
						{
							UCtrlCfgPna2PortsDeembedding uctrlCfgPna2PortsDeembedding;
							list.Add(uctrlCfgPna2PortsDeembedding.ComboBox1);
							num = (short)2097217536;
							num3 = (int)((IntPtr)num);
							continue;
						}
						case 2:
						{
							UCtrlCfgPna2PortsDeembedding uctrlCfgPna2PortsDeembedding;
							list.Add(uctrlCfgPna2PortsDeembedding.ComboBox2);
							num = (short)112328709;
							num3 = (int)((IntPtr)num);
							continue;
						}
						case 3:
						{
							if (!enumerator.MoveNext())
							{
								num = (short)698286086;
								num3 = (int)((IntPtr)num);
								continue;
							}
							UCtrlCfgPna2PortsDeembedding uctrlCfgPna2PortsDeembedding = enumerator.Current as UCtrlCfgPna2PortsDeembedding;
							num = (short)1611005960;
							num3 = (int)((IntPtr)num);
							continue;
						}
						case 6:
							num = (short)1162739719;
							num3 = (int)((IntPtr)num);
							continue;
						case 7:
							goto IL_4D4;
						case 8:
						{
							UCtrlCfgPna2PortsDeembedding uctrlCfgPna2PortsDeembedding;
							if (uctrlCfgPna2PortsDeembedding.ComboBox1 != null)
							{
								num = (short)815464449;
								num3 = (int)((IntPtr)num);
								continue;
							}
							goto IL_3FB;
						}
						case 9:
						{
							UCtrlCfgPna2PortsDeembedding uctrlCfgPna2PortsDeembedding;
							if (uctrlCfgPna2PortsDeembedding.ComboBox2 != null)
							{
								num = (short)2069757954;
								num3 = (int)((IntPtr)num);
								continue;
							}
							break;
						}
						}
						num = (short)1434058755;
						num3 = (int)((IntPtr)num);
						continue;
						IL_3FB:
						num = (short)504692745;
						num3 = (int)((IntPtr)num);
					}
					IL_4D4:;
				}
				finally
				{
					for (;;)
					{
						IDisposable disposable = enumerator as IDisposable;
						num = (short)939917312;
						int num3 = (int)((IntPtr)num);
						for (;;)
						{
							switch (num3)
							{
							case 0:
								if (disposable != null)
								{
									num = (short)841285633;
									num3 = (int)((IntPtr)num);
									continue;
								}
								goto IL_536;
							case 1:
								disposable.Dispose();
								num = (short)285999106;
								num3 = (int)((IntPtr)num);
								continue;
							case 2:
								goto IL_536;
							}
							break;
						}
					}
					IL_536:;
				}
				return list;
			}
			}
		}

		// Token: 0x06000D26 RID: 3366 RVA: 0x000D3F9C File Offset: 0x000D219C
		private List<CheckBox> GetAllCheckBoxes()
		{
			short num = (short)23592960;
			switch (num)
			{
			default:
			{
				num = (short)764411905;
				if (num == 0)
				{
				}
				num = (short)1031899347;
				short num2 = num;
				num = (short)1217628371;
				List<CheckBox> list;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					return list;
				case 1:
					break;
				default:
					num = (short)1848639488;
					break;
				}
				num = (short)1901985792;
				if (num != 0)
				{
				}
				IEnumerator enumerator;
				for (;;)
				{
					list = new List<CheckBox>();
					num = (short)1158610944;
					int num3 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num3)
						{
						case 0:
							if (this.IsSingleEnded)
							{
								num = (short)1075773442;
								num3 = (int)((IntPtr)num);
								continue;
							}
							enumerator = this.stackpanelCfgs.Children.GetEnumerator();
							num = (short)1835597825;
							num3 = (int)((IntPtr)num);
							continue;
						case 1:
							goto IL_10F;
						case 2:
							enumerator = this.stackpanelCfgs.Children.GetEnumerator();
							num = (short)966131715;
							num3 = (int)((IntPtr)num);
							continue;
						case 3:
							goto IL_2C0;
						}
						break;
					}
				}
				IL_10F:
				try
				{
					num = (short)118358020;
					int num3 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num3)
						{
						case 0:
						{
							if (!enumerator.MoveNext())
							{
								num = (short)1465057283;
								num3 = (int)((IntPtr)num);
								continue;
							}
							UCtrlCfgPna4PortsDeembedding uctrlCfgPna4PortsDeembedding = enumerator.Current as UCtrlCfgPna4PortsDeembedding;
							num = (short)1696006152;
							num3 = (int)((IntPtr)num);
							continue;
						}
						case 1:
						{
							UCtrlCfgPna4PortsDeembedding uctrlCfgPna4PortsDeembedding;
							list.Add(uctrlCfgPna4PortsDeembedding.CheckBox1);
							num = (short)1064108034;
							num3 = (int)((IntPtr)num);
							continue;
						}
						case 2:
							goto IL_15E;
						case 3:
							num = (short)2048458759;
							num3 = (int)((IntPtr)num);
							continue;
						case 5:
						{
							UCtrlCfgPna4PortsDeembedding uctrlCfgPna4PortsDeembedding;
							list.Add(uctrlCfgPna4PortsDeembedding.CheckBox2);
							num = (short)1346240521;
							num3 = (int)((IntPtr)num);
							continue;
						}
						case 6:
						{
							UCtrlCfgPna4PortsDeembedding uctrlCfgPna4PortsDeembedding;
							if (uctrlCfgPna4PortsDeembedding.CheckBox2 != null)
							{
								num = (short)697368581;
								num3 = (int)((IntPtr)num);
								continue;
							}
							break;
						}
						case 7:
							goto IL_25A;
						case 8:
						{
							UCtrlCfgPna4PortsDeembedding uctrlCfgPna4PortsDeembedding;
							if (uctrlCfgPna4PortsDeembedding.CheckBox1 != null)
							{
								num = (short)1471938561;
								num3 = (int)((IntPtr)num);
								continue;
							}
							goto IL_15E;
						}
						}
						num = (short)488243200;
						num3 = (int)((IntPtr)num);
						continue;
						IL_15E:
						num = (short)411697158;
						num3 = (int)((IntPtr)num);
					}
					IL_25A:
					return list;
				}
				finally
				{
					for (;;)
					{
						IDisposable disposable = enumerator as IDisposable;
						num = (short)592445440;
						int num3 = (int)((IntPtr)num);
						for (;;)
						{
							switch (num3)
							{
							case 0:
								if (disposable != null)
								{
									num = (short)209649665;
									num3 = (int)((IntPtr)num);
									continue;
								}
								goto IL_2BF;
							case 1:
								disposable.Dispose();
								num = (short)2078932994;
								num3 = (int)((IntPtr)num);
								continue;
							case 2:
								goto IL_2BF;
							}
							break;
						}
					}
					IL_2BF:;
				}
				IL_2C0:
				try
				{
					num = (short)477102084;
					int num3 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num3)
						{
						case 0:
						{
							UCtrlCfgPna2PortsDeembedding uctrlCfgPna2PortsDeembedding;
							if (uctrlCfgPna2PortsDeembedding.CheckBox2 != null)
							{
								num = (short)1673199619;
								num3 = (int)((IntPtr)num);
								continue;
							}
							goto IL_370;
						}
						case 1:
						case 4:
							goto IL_370;
						case 2:
							num = (short)1938161671;
							num3 = (int)((IntPtr)num);
							continue;
						case 3:
						{
							UCtrlCfgPna2PortsDeembedding uctrlCfgPna2PortsDeembedding;
							list.Add(uctrlCfgPna2PortsDeembedding.CheckBox2);
							num = (short)1818820609;
							num3 = (int)((IntPtr)num);
							continue;
						}
						case 5:
						{
							UCtrlCfgPna2PortsDeembedding uctrlCfgPna2PortsDeembedding;
							list.Add(uctrlCfgPna2PortsDeembedding.CheckBox1);
							num = (short)1304428552;
							num3 = (int)((IntPtr)num);
							continue;
						}
						case 6:
						{
							UCtrlCfgPna2PortsDeembedding uctrlCfgPna2PortsDeembedding;
							if (uctrlCfgPna2PortsDeembedding.CheckBox1 != null)
							{
								num = (short)907608069;
								num3 = (int)((IntPtr)num);
								continue;
							}
							break;
						}
						case 7:
							goto IL_406;
						case 8:
							break;
						case 9:
						{
							if (!enumerator.MoveNext())
							{
								num = (short)1601568770;
								num3 = (int)((IntPtr)num);
								continue;
							}
							UCtrlCfgPna2PortsDeembedding uctrlCfgPna2PortsDeembedding = enumerator.Current as UCtrlCfgPna2PortsDeembedding;
							num = (short)1633288198;
							num3 = (int)((IntPtr)num);
							continue;
						}
						default:
							goto IL_370;
						}
						num = (short)830013440;
						num3 = (int)((IntPtr)num);
						continue;
						IL_370:
						num = (short)14155785;
						num3 = (int)((IntPtr)num);
					}
					IL_406:;
				}
				finally
				{
					for (;;)
					{
						IDisposable disposable = enumerator as IDisposable;
						num = (short)827457536;
						int num3 = (int)((IntPtr)num);
						for (;;)
						{
							switch (num3)
							{
							case 0:
								if (disposable != null)
								{
									num = (short)847773697;
									num3 = (int)((IntPtr)num);
									continue;
								}
								goto IL_468;
							case 1:
								disposable.Dispose();
								num = (short)752615426;
								num3 = (int)((IntPtr)num);
								continue;
							case 2:
								goto IL_468;
							}
							break;
						}
					}
					IL_468:;
				}
				return list;
			}
			}
		}

		// Token: 0x06000D27 RID: 3367 RVA: 0x000D4448 File Offset: 0x000D2648
		public List<DeembedPorts> GetDeembedPortsConfig()
		{
			short num = (short)1600258048;
			switch (num)
			{
			default:
			{
				num = (short)1363804160;
				int num2 = (int)((IntPtr)num);
				List<DeembedPorts> list;
				IEnumerator enumerator;
				List<DeembedPorts> list2;
				for (;;)
				{
					switch (num2)
					{
					case 1:
						goto IL_10F;
					case 2:
						list = new List<DeembedPorts>();
						enumerator = this.stackpanelCfgs.Children.GetEnumerator();
						num = (short)1404698625;
						num2 = (int)((IntPtr)num);
						continue;
					case 3:
						goto IL_2B1;
					}
					for (;;)
					{
						num = (short)1794674862;
						short num3 = num;
						num = (short)2000064686;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							goto IL_93;
						}
					}
					IL_93:
					num = (short)58130432;
					if (num == 0)
					{
					}
					if (this.IsSingleEnded)
					{
						num = (short)1224736770;
						num2 = (int)((IntPtr)num);
					}
					else
					{
						num = (short)1954349056;
						list2 = new List<DeembedPorts>();
						enumerator = this.stackpanelCfgs.Children.GetEnumerator();
						num = (short)989659139;
						num2 = (int)((IntPtr)num);
					}
				}
				IL_10F:
				try
				{
					num = (short)139853828;
					num2 = (int)((IntPtr)num);
					List<DeembedPorts> result;
					for (;;)
					{
						switch (num2)
						{
						case 0:
						{
							UCtrlCfgPna2PortsDeembedding uctrlCfgPna2PortsDeembedding;
							if (uctrlCfgPna2PortsDeembedding == null)
							{
								num = (short)1555300355;
								num2 = (int)((IntPtr)num);
								continue;
							}
							DeembedPorts deembedding_PortsCfg = uctrlCfgPna2PortsDeembedding.Get_Deembedding_PortsCfg();
							num = (short)72679429;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 1:
						{
							if (!enumerator.MoveNext())
							{
								num = (short)1826029577;
								num2 = (int)((IntPtr)num);
								continue;
							}
							UCtrlCfgPna2PortsDeembedding uctrlCfgPna2PortsDeembedding = enumerator.Current as UCtrlCfgPna2PortsDeembedding;
							num = (short)1827274752;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 3:
							result = null;
							num = (short)373293062;
							num2 = (int)((IntPtr)num);
							continue;
						case 5:
						{
							DeembedPorts deembedding_PortsCfg;
							if (deembedding_PortsCfg != null)
							{
								num = (short)492568584;
								num2 = (int)((IntPtr)num);
								continue;
							}
							break;
						}
						case 6:
							goto IL_244;
						case 7:
							goto IL_249;
						case 8:
						{
							DeembedPorts deembedding_PortsCfg;
							list.Add(deembedding_PortsCfg);
							num = (short)628162562;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 9:
							num = (short)1989935111;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1545601025;
						num2 = (int)((IntPtr)num);
					}
					IL_244:
					return result;
					IL_249:;
				}
				finally
				{
					for (;;)
					{
						IDisposable disposable = enumerator as IDisposable;
						num = (short)1578631168;
						num2 = (int)((IntPtr)num);
						for (;;)
						{
							switch (num2)
							{
							case 0:
								if (disposable != null)
								{
									num = (short)1977876481;
									num2 = (int)((IntPtr)num);
									continue;
								}
								goto IL_2AE;
							case 1:
								disposable.Dispose();
								num = (short)616300546;
								num2 = (int)((IntPtr)num);
								continue;
							case 2:
								goto IL_2AE;
							}
							break;
						}
					}
					IL_2AE:;
				}
				return list;
				IL_2B1:
				num = (short)1724186625;
				if (num == 0)
				{
				}
				try
				{
					num = (short)1187905540;
					num2 = (int)((IntPtr)num);
					List<DeembedPorts> result;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_3FE;
						case 1:
							result = null;
							num = (short)979763200;
							num2 = (int)((IntPtr)num);
							continue;
						case 2:
						{
							DeembedPorts deembedding_PortsCfg2;
							list2.Add(deembedding_PortsCfg2);
							num = (short)2050162693;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 3:
						{
							if (!enumerator.MoveNext())
							{
								num = (short)1747255302;
								num2 = (int)((IntPtr)num);
								continue;
							}
							UCtrlCfgPna4PortsDeembedding uctrlCfgPna4PortsDeembedding = enumerator.Current as UCtrlCfgPna4PortsDeembedding;
							num = (short)899940360;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 6:
							num = (short)429522951;
							num2 = (int)((IntPtr)num);
							continue;
						case 7:
							goto IL_400;
						case 8:
						{
							UCtrlCfgPna4PortsDeembedding uctrlCfgPna4PortsDeembedding;
							if (uctrlCfgPna4PortsDeembedding == null)
							{
								num = (short)950272001;
								num2 = (int)((IntPtr)num);
								continue;
							}
							DeembedPorts deembedding_PortsCfg2 = uctrlCfgPna4PortsDeembedding.Get_Deembedding_PortsCfg();
							num = (short)386924553;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 9:
						{
							DeembedPorts deembedding_PortsCfg2;
							if (deembedding_PortsCfg2 != null)
							{
								num = (short)1548025858;
								num2 = (int)((IntPtr)num);
								continue;
							}
							break;
						}
						}
						num = (short)102105091;
						num2 = (int)((IntPtr)num);
					}
					IL_3FE:
					return result;
					IL_400:;
				}
				finally
				{
					for (;;)
					{
						IDisposable disposable = enumerator as IDisposable;
						num = (short)1388183552;
						num2 = (int)((IntPtr)num);
						for (;;)
						{
							switch (num2)
							{
							case 0:
								if (disposable != null)
								{
									num = (short)1324548097;
									num2 = (int)((IntPtr)num);
									continue;
								}
								goto IL_465;
							case 1:
								disposable.Dispose();
								num = (short)632750082;
								num2 = (int)((IntPtr)num);
								continue;
							case 2:
								goto IL_465;
							}
							break;
						}
					}
					IL_465:;
				}
				return list2;
			}
			}
		}

		// Token: 0x06000D28 RID: 3368 RVA: 0x000D48F4 File Offset: 0x000D2AF4
		private void ComboBox_PNA_PortSelectionChanged(object sender, RoutedEventArgs e)
		{
			short num = (short)1481637888;
			switch (num)
			{
			default:
			{
				num = (short)40501249;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						return;
					case 1:
						num = (short)742064129;
						if (num == 0)
						{
						}
						break;
					case 2:
						return;
					case 3:
						goto IL_FE;
					case 4:
						goto IL_5C6;
					case 5:
					{
						if (this._ignoringUIEvents)
						{
							num = (short)401735684;
							num2 = (int)((IntPtr)num);
							continue;
						}
						SelectionChangedEventArgs selectionChangedEventArgs = e as SelectionChangedEventArgs;
						num = (short)1442185222;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 6:
					{
						SelectionChangedEventArgs selectionChangedEventArgs;
						if (selectionChangedEventArgs == null)
						{
							num = (short)2023424002;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1667235843;
						num2 = (int)((IntPtr)num);
						continue;
					}
					}
					if (!base.IsInitialized)
					{
						num = (short)1324220416;
						num2 = (int)((IntPtr)num);
					}
					else
					{
						num = (short)1245249541;
						num2 = (int)((IntPtr)num);
					}
				}
				return;
				IL_FE:
				try
				{
					for (;;)
					{
						this._ignoringUIEvents = true;
						num = (short)1732182019;
						num2 = (int)((IntPtr)num);
						for (;;)
						{
							switch (num2)
							{
							case 0:
							{
								ComboBox comboBox;
								if (comboBox == null)
								{
									num = (short)2004877317;
									num2 = (int)((IntPtr)num);
									continue;
								}
								List<ComboBox>.Enumerator enumerator = this.GetAllComboBoxes().GetEnumerator();
								num = (short)942604292;
								num2 = (int)((IntPtr)num);
								continue;
							}
							case 1:
								goto IL_24E;
							case 2:
								num = (short)1816395783;
								num2 = (int)((IntPtr)num);
								continue;
							case 3:
							{
								SelectionChangedEventArgs selectionChangedEventArgs;
								if (selectionChangedEventArgs.RemovedItems.Count > 0)
								{
									num = (short)68943874;
									num2 = (int)((IntPtr)num);
									continue;
								}
								goto IL_171;
							}
							case 4:
								goto IL_253;
							case 5:
								num = (short)1454178305;
								num2 = (int)((IntPtr)num);
								continue;
							case 6:
								goto IL_5BB;
							case 7:
							{
								SelectionChangedEventArgs selectionChangedEventArgs;
								if (selectionChangedEventArgs.AddedItems.Count > 0)
								{
									num = (short)1215823880;
									num2 = (int)((IntPtr)num);
									continue;
								}
								goto IL_171;
							}
							case 8:
							{
								SelectionChangedEventArgs selectionChangedEventArgs;
								int num3 = (int)selectionChangedEventArgs.RemovedItems[0];
								int num4 = (int)selectionChangedEventArgs.AddedItems[0];
								ComboBox comboBox = e.OriginalSource as ComboBox;
								num = (short)773390336;
								num2 = (int)((IntPtr)num);
								continue;
							}
							}
							break;
							IL_171:
							num = (short)986644486;
							num2 = (int)((IntPtr)num);
						}
					}
					IL_24E:
					return;
					IL_253:
					try
					{
						num = (short)95813638;
						num2 = (int)((IntPtr)num);
						for (;;)
						{
							switch (num2)
							{
							case 0:
								num = (short)1652752395;
								num2 = (int)((IntPtr)num);
								continue;
							case 2:
							{
								bool flag;
								if (flag)
								{
									num = (short)1888485384;
									num2 = (int)((IntPtr)num);
									continue;
								}
								break;
							}
							case 3:
							{
								int num4;
								ComboBox comboBox2;
								if ((int)comboBox2.SelectedValue == num4)
								{
									goto IL_49F;
								}
								break;
							}
							case 4:
								num = (short)295436301;
								num2 = (int)((IntPtr)num);
								continue;
							case 5:
								num = (short)1020985347;
								num2 = (int)((IntPtr)num);
								continue;
							case 7:
							{
								List<ComboBox>.Enumerator enumerator;
								if (!enumerator.MoveNext())
								{
									num = (short)1892417536;
									num2 = (int)((IntPtr)num);
									continue;
								}
								ComboBox comboBox2 = enumerator.Current;
								num = (short)1259667466;
								num2 = (int)((IntPtr)num);
								continue;
							}
							case 8:
							{
								int num3;
								ComboBox comboBox2;
								comboBox2.SelectedValue = num3;
								num = (short)1798373377;
								num2 = (int)((IntPtr)num);
								continue;
							}
							case 9:
							{
								num = (short)1627002944;
								short num5 = num;
								num = (short)1257904192;
								switch ((num5 == num) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_49F;
								default:
									num = (short)1928921088;
									if (num == 0)
									{
									}
									try
									{
										num = (short)1232535558;
										num2 = (int)((IntPtr)num);
										for (;;)
										{
											switch (num2)
											{
											case 0:
											{
												bool flag = true;
												num = (short)1758593026;
												num2 = (int)((IntPtr)num);
												continue;
											}
											case 1:
											{
												IEnumerator enumerator2;
												if (!enumerator2.MoveNext())
												{
													num = (short)436469765;
													num2 = (int)((IntPtr)num);
													continue;
												}
												num = (short)638386179;
												num2 = (int)((IntPtr)num);
												continue;
											}
											case 2:
												goto IL_430;
											case 3:
											{
												int num3;
												IEnumerator enumerator2;
												if ((int)enumerator2.Current == num3)
												{
													num = (short)1686306816;
													num2 = (int)((IntPtr)num);
													continue;
												}
												break;
											}
											case 4:
												goto IL_435;
											case 5:
												num = (short)190447620;
												num2 = (int)((IntPtr)num);
												continue;
											}
											num = (short)327680001;
											num2 = (int)((IntPtr)num);
										}
										IL_430:
										IL_435:
										goto IL_594;
									}
									finally
									{
										for (;;)
										{
											IEnumerator enumerator2;
											IDisposable disposable = enumerator2 as IDisposable;
											num = (short)312803330;
											num2 = (int)((IntPtr)num);
											for (;;)
											{
												switch (num2)
												{
												case 0:
													disposable.Dispose();
													num = (short)610402305;
													num2 = (int)((IntPtr)num);
													continue;
												case 1:
													goto IL_49E;
												case 2:
													if (disposable != null)
													{
														num = (short)1860763648;
														num2 = (int)((IntPtr)num);
														continue;
													}
													goto IL_49E;
												}
												break;
											}
										}
										IL_49E:;
									}
									goto IL_49F;
									IL_594:
									num = (short)816840706;
									num2 = (int)((IntPtr)num);
									continue;
								}
								break;
							}
							case 10:
							{
								ComboBox comboBox;
								ComboBox comboBox2;
								if (comboBox2 != comboBox)
								{
									num = (short)203096068;
									num2 = (int)((IntPtr)num);
									continue;
								}
								break;
							}
							case 11:
								goto IL_5AB;
							case 12:
							{
								bool flag = false;
								ComboBox comboBox2;
								IEnumerator enumerator2 = comboBox2.ItemsSource.GetEnumerator();
								num = (short)683016201;
								num2 = (int)((IntPtr)num);
								continue;
							}
							case 13:
							{
								ComboBox comboBox2;
								if (comboBox2.SelectedIndex >= 0)
								{
									num = (short)1171587077;
									num2 = (int)((IntPtr)num);
									continue;
								}
								break;
							}
							}
							num = (short)2047541255;
							num2 = (int)((IntPtr)num);
							continue;
							IL_49F:
							num = (short)2071461900;
							num2 = (int)((IntPtr)num);
						}
						IL_5AB:;
					}
					finally
					{
						List<ComboBox>.Enumerator enumerator;
						((IDisposable)enumerator).Dispose();
					}
					IL_5BB:;
				}
				finally
				{
					this._ignoringUIEvents = false;
				}
				return;
				IL_5C6:
				num = (short)881524736;
				return;
			}
			}
		}

		// Token: 0x040004B9 RID: 1209
		private bool _ignoringUIEvents;
	}
}
