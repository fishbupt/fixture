using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using AFR;

namespace AFRCfg
{
	// Token: 0x02000019 RID: 25
	public partial class TabGeneral : UserControl, INotifyPropertyChanged
	{
		// Token: 0x14000001 RID: 1
		// (add) Token: 0x06000154 RID: 340 RVA: 0x00028084 File Offset: 0x00026284
		// (remove) Token: 0x06000155 RID: 341 RVA: 0x00028168 File Offset: 0x00026368
		public event PropertyChangedEventHandler PropertyChanged
		{
			[CompilerGenerated]
			add
			{
				short num;
				for (;;)
				{
					PropertyChangedEventHandler propertyChangedEventHandler = this.propertyChangedEventHandler_0;
					num = (short)626458625;
					int num2 = (int)((IntPtr)num);
					for (;;)
					{
						PropertyChangedEventHandler propertyChangedEventHandler2;
						switch (num2)
						{
						case 0:
						{
							num = (short)269103330;
							short num3 = num;
							num = (short)1290154210;
							switch ((num3 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_13;
							}
							goto Block_1;
						}
						case 1:
							goto IL_26;
						case 2:
							num = (short)1558839296;
							if (propertyChangedEventHandler == propertyChangedEventHandler2)
							{
								goto IL_13;
							}
							goto IL_26;
						}
						break;
						IL_13:
						num = (short)1848311808;
						num2 = (int)((IntPtr)num);
						continue;
						IL_26:
						propertyChangedEventHandler2 = propertyChangedEventHandler;
						PropertyChangedEventHandler value2 = (PropertyChangedEventHandler)Delegate.Combine(propertyChangedEventHandler2, value);
						propertyChangedEventHandler = Interlocked.CompareExchange<PropertyChangedEventHandler>(ref this.propertyChangedEventHandler_0, value2, propertyChangedEventHandler2);
						num = (short)633995265;
						if (num == 0)
						{
						}
						num = (short)2045378562;
						num2 = (int)((IntPtr)num);
					}
				}
				Block_1:
				num = (short)1673330688;
				if (num == 0)
				{
				}
			}
			[CompilerGenerated]
			remove
			{
				short num;
				for (;;)
				{
					PropertyChangedEventHandler propertyChangedEventHandler = this.propertyChangedEventHandler_0;
					num = (short)741277697;
					int num2 = (int)((IntPtr)num);
					for (;;)
					{
						PropertyChangedEventHandler propertyChangedEventHandler2;
						switch (num2)
						{
						case 0:
						{
							num = (short)1887910147;
							short num3 = num;
							num = (short)150681859;
							switch ((num3 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0A;
							}
							goto Block_1;
						}
						case 1:
							goto IL_26;
						case 2:
							if (propertyChangedEventHandler == propertyChangedEventHandler2)
							{
								goto IL_0A;
							}
							goto IL_26;
						}
						break;
						IL_0A:
						num = (short)1262813184;
						num = (short)147062784;
						num2 = (int)((IntPtr)num);
						continue;
						IL_26:
						propertyChangedEventHandler2 = propertyChangedEventHandler;
						PropertyChangedEventHandler value2 = (PropertyChangedEventHandler)Delegate.Remove(propertyChangedEventHandler2, value);
						propertyChangedEventHandler = Interlocked.CompareExchange<PropertyChangedEventHandler>(ref this.propertyChangedEventHandler_0, value2, propertyChangedEventHandler2);
						num = (short)1576009730;
						num2 = (int)((IntPtr)num);
					}
				}
				Block_1:
				num = (short)1547436033;
				if (num == 0)
				{
				}
				num = (short)1477115904;
				if (num == 0)
				{
				}
			}
		}

		// Token: 0x06000156 RID: 342 RVA: 0x0002824C File Offset: 0x0002644C
		protected void NotifyPropertyChanged(string info)
		{
			short num = (short)1531904001;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_B3;
				case 2:
					this.propertyChangedEventHandler_0(this, new PropertyChangedEventArgs(info));
					num = (short)801767424;
					num2 = (int)((IntPtr)num);
					continue;
				}
				num = (short)148934895;
				short num3 = num;
				num = (short)1602785519;
				switch ((num3 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					num = (short)1928790016;
					if (num == 0)
					{
					}
					if (this.propertyChangedEventHandler_0 == null)
					{
						return;
					}
					num = (short)899022848;
					num = (short)1034616834;
					num2 = (int)((IntPtr)num);
					break;
				}
			}
			IL_B3:
			num = (short)2143092737;
			if (num == 0)
			{
			}
		}

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x06000157 RID: 343 RVA: 0x00028320 File Offset: 0x00026520
		// (set) Token: 0x06000158 RID: 344 RVA: 0x00028390 File Offset: 0x00026590
		public double HighFreqFitStart
		{
			get
			{
				short num = (short)1417367080;
				short num2 = num;
				num = (short)68636200;
				switch (num2 == num)
				{
				default:
					num = (short)1781727232;
					break;
				case true:
					break;
				}
				num = (short)737738753;
				if (num == 0)
				{
				}
				num = (short)1106903040;
				if (num == 0)
				{
				}
				return this.double_0;
			}
			set
			{
				short num = (short)490814042;
				short num2 = num;
				num = (short)918829658;
				switch (num2 == num)
				{
				default:
					num = (short)1620180992;
					break;
				case true:
					break;
				}
				num = (short)1556021249;
				if (num == 0)
				{
				}
				num = (short)1506017280;
				if (num == 0)
				{
				}
				this.double_0 = value;
				this.NotifyPropertyChanged("HighFreqFitStart");
			}
		}

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x06000159 RID: 345 RVA: 0x0002840C File Offset: 0x0002660C
		// (set) Token: 0x0600015A RID: 346 RVA: 0x0002847C File Offset: 0x0002667C
		public double HighFreqFitStop
		{
			get
			{
				short num = (short)1932646701;
				short num2 = num;
				num = (short)738253101;
				switch (num2 == num)
				{
				default:
					num = (short)1372585984;
					break;
				case true:
					break;
				}
				num = (short)225705984;
				if (num == 0)
				{
				}
				num = (short)427491329;
				if (num == 0)
				{
				}
				return this.double_1;
			}
			set
			{
				short num = (short)1570530195;
				short num2 = num;
				num = (short)981164947;
				switch (num2 == num)
				{
				default:
					num = (short)1473314816;
					break;
				case true:
					break;
				}
				num = (short)289538049;
				if (num == 0)
				{
				}
				num = (short)1059782656;
				if (num == 0)
				{
				}
				this.double_1 = value;
				this.NotifyPropertyChanged("HighFreqFitStop");
			}
		}

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x0600015B RID: 347 RVA: 0x000284F8 File Offset: 0x000266F8
		// (set) Token: 0x0600015C RID: 348 RVA: 0x00028568 File Offset: 0x00026768
		public double HighFreqMergePt
		{
			get
			{
				short num = (short)1877705564;
				short num2 = num;
				num = (short)1359381340;
				switch (num2 == num)
				{
				default:
					num = (short)645332992;
					break;
				case true:
					break;
				}
				num = (short)1242693633;
				if (num == 0)
				{
				}
				num = (short)1623654400;
				if (num == 0)
				{
				}
				return this.double_2;
			}
			set
			{
				short num = (short)955289398;
				short num2 = num;
				num = (short)890670902;
				switch (num2 == num)
				{
				default:
					num = (short)1630535680;
					break;
				case true:
					break;
				}
				num = (short)1017446401;
				if (num == 0)
				{
				}
				num = (short)2059468800;
				if (num == 0)
				{
				}
				this.double_2 = value;
				this.NotifyPropertyChanged("HighFreqMergePt");
			}
		}

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x0600015D RID: 349 RVA: 0x000285E4 File Offset: 0x000267E4
		// (set) Token: 0x0600015E RID: 350 RVA: 0x00028654 File Offset: 0x00026854
		public double HighFreqMergeSpan
		{
			get
			{
				short num = (short)815923201;
				if (num == 0)
				{
				}
				num = (short)2116485120;
				num = (short)2042769332;
				short num2 = num;
				num = (short)1166421940;
				switch (num2 == num)
				{
				default:
					num = (short)1775304704;
					if (num == 0)
					{
					}
					return this.double_3;
				}
			}
			set
			{
				short num = (short)1126905953;
				short num2 = num;
				num = (short)1350383713;
				switch (num2 == num)
				{
				default:
					num = (short)1300758528;
					break;
				case true:
					break;
				}
				num = (short)1043529728;
				if (num == 0)
				{
				}
				num = (short)1007484929;
				if (num == 0)
				{
				}
				this.double_3 = value;
				this.NotifyPropertyChanged("HighFreqMergeSpan");
			}
		}

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x0600015F RID: 351 RVA: 0x000286D0 File Offset: 0x000268D0
		// (set) Token: 0x06000160 RID: 352 RVA: 0x00028740 File Offset: 0x00026940
		public bool FittingDUTEnable
		{
			get
			{
				short num = (short)878308886;
				short num2 = num;
				num = (short)2142563862;
				switch (num2 == num)
				{
				default:
					num = (short)1248919552;
					break;
				case true:
					break;
				}
				num = (short)1065091072;
				if (num == 0)
				{
				}
				num = (short)934019073;
				if (num == 0)
				{
				}
				return this.bool_0;
			}
			set
			{
				short num = (short)1343881217;
				if (num == 0)
				{
				}
				num = (short)276758528;
				num = (short)1130651782;
				short num2 = num;
				num = (short)1086808198;
				switch (num2 == num)
				{
				default:
					num = (short)40632320;
					if (num == 0)
					{
					}
					this.bool_0 = value;
					this.NotifyPropertyChanged("FittingDUTEnable");
					return;
				}
			}
		}

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x06000161 RID: 353 RVA: 0x000287BC File Offset: 0x000269BC
		// (set) Token: 0x06000162 RID: 354 RVA: 0x0002882C File Offset: 0x00026A2C
		public bool IsDutFittingChecked
		{
			get
			{
				short num = (short)1352569625;
				short num2 = num;
				num = (short)1553896217;
				switch (num2 == num)
				{
				default:
					num = (short)237436928;
					break;
				case true:
					break;
				}
				num = (short)439681025;
				if (num == 0)
				{
				}
				num = (short)465698816;
				if (num == 0)
				{
				}
				return this.bool_1;
			}
			set
			{
				short num = (short)485960173;
				short num2 = num;
				num = (short)1238837741;
				switch (num2 == num)
				{
				default:
					num = (short)1160511488;
					break;
				case true:
					break;
				}
				num = (short)133103616;
				if (num == 0)
				{
				}
				num = (short)1306984449;
				if (num == 0)
				{
				}
				this.bool_1 = value;
				this.NotifyPropertyChanged("IsDutFittingChecked");
			}
		}

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x06000163 RID: 355 RVA: 0x000288A8 File Offset: 0x00026AA8
		// (set) Token: 0x06000164 RID: 356 RVA: 0x00028918 File Offset: 0x00026B18
		public bool DUTGatingRLOnly
		{
			get
			{
				short num = (short)1636237313;
				if (num == 0)
				{
				}
				num = (short)142082048;
				num = (short)1625618427;
				short num2 = num;
				num = (short)243595259;
				switch (num2 == num)
				{
				default:
					num = (short)1798504448;
					if (num == 0)
					{
					}
					return this.bool_2;
				}
			}
			set
			{
				this.bool_2 = value;
				this.NotifyPropertyChanged("DUTGatingRLOnly");
				if (this.bool_2)
				{
					short num = (short)975306752;
					num = (short)1357356904;
					short num2 = num;
					num = (short)2128912232;
					switch ((num2 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						num = (short)1671626752;
						if (num == 0)
						{
						}
						num = (short)763166721;
						if (num == 0)
						{
						}
						this.FittingDUTEnable = false;
						return;
					}
				}
				this.FittingDUTEnable = true;
			}
		}

		// Token: 0x06000165 RID: 357 RVA: 0x000289AC File Offset: 0x00026BAC
		public TabGeneral()
		{
			this.InitializeComponent();
			this.method_0();
		}

		// Token: 0x06000166 RID: 358 RVA: 0x00028A10 File Offset: 0x00026C10
		private void method_0()
		{
			short num = (short)2037448704;
			switch (num)
			{
			default:
			{
				num = (short)1204289537;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_D5;
					case 2:
						return;
					}
					if (this.bool_3)
					{
						num = (short)959709184;
						num = (short)1473673359;
						short num3 = num;
						num = (short)148404367;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_D5;
						default:
							num = (short)231735297;
							if (num == 0)
							{
							}
							num = (short)1278017536;
							if (num == 0)
							{
							}
							num = (short)827392002;
							num2 = (int)((IntPtr)num);
							break;
						}
					}
					else
					{
						num = (short)517668864;
						num2 = (int)((IntPtr)num);
					}
				}
				IL_D5:
				try
				{
					this.bool_3 = true;
					UserSettings instance = UserSettings.Instance;
					UserSettingsTweaks tweaks = instance.Tweaks;
					this.checkBox_1.IsChecked = new bool?(tweaks.ManualStartStopTimeOn);
					this.textBox_0.Text = tweaks.ManualStartTimeNs.ToString("F2");
					this.textBox_1.Text = tweaks.ManualStopTimeNs.ToString("F2");
					this.checkBox_0.IsChecked = new bool?(tweaks.TDFirstAlias);
					this.checkBox_2.IsChecked = new bool?(tweaks.ManualWindowCoefOn);
					this.comboBox_0.SelectedIndex = tweaks.ManualWindowCoefIndex;
					this.checkBox_3.IsChecked = new bool?(tweaks.DUTFinalGate.FinalDutGating);
					this.checkBox_4.IsChecked = new bool?(tweaks.DUTFinalGate.FinalDutGatingOnlyRL);
					this.comboBox_1.SelectedIndex = tweaks.DUTFinalGate.FinalDutGatingDomainIndex;
					this.textBox_2.Text = tweaks.DUTFinalGate.FinalDutGatingCoef.ToString("F2");
					this.DUTGatingRLOnly = tweaks.DUTFinalGate.FinalDutGatingOnlyRL;
					this.IsDutFittingChecked = tweaks.DUTFinalGate.FinalDutILFitting;
					this.HighFreqFitStart = tweaks.DUTFinalGate.ILFitting.HighFreqs.Begin;
					this.HighFreqFitStop = tweaks.DUTFinalGate.ILFitting.HighFreqs.End;
					this.HighFreqMergePt = tweaks.DUTFinalGate.ILFitting.HighFreqs.MergePoint;
					this.HighFreqMergeSpan = tweaks.DUTFinalGate.ILFitting.HighFreqs.MergeSpan;
					this.comboBox_2.SelectedIndex = tweaks.DUTFinalGate.DutStandardIndex;
					this.textBox_3.Text = tweaks.MeasuredFixtureZ0IterationTolerance.ToString();
					this.textBox_4.Text = tweaks.MeasuredFixtureZ0IterationNumber.ToString();
					this.checkBox_6.IsChecked = new bool?(tweaks.MeasuredFixtureZ0IsAutoIteration);
					this.checkBox_7.IsChecked = new bool?(tweaks.AutoIterateIfRefZ0Set);
					this.checkBox_9.IsChecked = new bool?(tweaks.MeasuredDUTFixtureIMC);
					this.checkBox_8.IsChecked = new bool?(tweaks.IsFineTuningEnabled);
					this.checkBox_10.IsChecked = new bool?(tweaks.IsEnhancedImpedanceIterationEnabled);
					this.checkBox_11.IsChecked = new bool?(tweaks.ModeConversionOn);
					UserSettingsMisc misc = instance.Misc;
					this.checkBox_12.IsChecked = new bool?(misc.ShowAFRCfgMenu);
					this.groupBox_0.DataContext = this;
				}
				finally
				{
					this.bool_3 = false;
				}
				return;
			}
			}
		}

		// Token: 0x06000167 RID: 359 RVA: 0x00028DB0 File Offset: 0x00026FB0
		private void Button_Reset_Click(object sender, RoutedEventArgs e)
		{
			short num = (short)812580865;
			if (num == 0)
			{
			}
			num = (short)1271201792;
			num = (short)1055924718;
			short num2 = num;
			num = (short)668279278;
			switch (num2 == num)
			{
			default:
			{
				num = (short)426573824;
				if (num == 0)
				{
				}
				UserSettings instance = UserSettings.Instance;
				instance.Tweaks.ResetImprovedMeasuredFixtureZ0();
				instance.Tweaks.ResetMeasuredFixtureZ0Iteration();
				instance.Tweaks.ResetTimeDomainSettings();
				instance.Tweaks.ResetModeConversion();
				instance.Tweaks.ResetDutGate();
				instance.Misc.Reset();
				instance.Flush();
				this.method_0();
				UserSettings.Instance.SyncAdvSettings();
				MessageBox.Show("Current tab(General) has been reseted!\n The changes will take effect once a reload or remeasurement is carried out..", "Information:");
				return;
			}
			}
		}

		// Token: 0x06000168 RID: 360 RVA: 0x00028E88 File Offset: 0x00027088
		private void Button_Apply_Click(object sender, RoutedEventArgs e)
		{
			short num;
			try
			{
				num = (short)1384906754;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_B5;
					case 1:
					{
						num = (short)1554027804;
						short num3 = num;
						num = (short)272536860;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_44;
						}
						goto Block_3;
					}
					case 3:
						num = (short)1307181056;
						num2 = (int)((IntPtr)num);
						continue;
					}
					if (!this.method_1())
					{
						num = (short)917241859;
						num2 = (int)((IntPtr)num);
						continue;
					}
					IL_44:
					MessageBox.Show("Current tab(General)'s changes have been saved!\n The changes will take effect once a reload or remeasurement is carried out..", "Information:");
					num = (short)389873665;
					num2 = (int)((IntPtr)num);
				}
				Block_3:
				goto IL_B7;
				IL_B5:
				goto IL_D7;
				IL_B7:
				num = (short)204144640;
				if (num == 0)
				{
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
			IL_D7:
			num = (short)153812993;
			if (num == 0)
			{
			}
			num = (short)1900478464;
		}

		// Token: 0x06000169 RID: 361 RVA: 0x00028F98 File Offset: 0x00027198
		private void Button_Exit_Click(object sender, RoutedEventArgs e)
		{
			short num;
			try
			{
				num = (short)763363330;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_B2;
					case 1:
						goto IL_B4;
					case 3:
						num = (short)269352960;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)191570018;
					short num3 = num;
					num = (short)1792942178;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						num = (short)1575944192;
						if (num == 0)
						{
						}
						if (!this.method_1())
						{
							num = (short)1908080643;
							num2 = (int)((IntPtr)num);
						}
						else
						{
							num = (short)1180762113;
							num2 = (int)((IntPtr)num);
						}
						break;
					}
				}
				IL_B2:
				goto IL_CE;
				IL_B4:;
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
				goto IL_CE;
			}
			Window.GetWindow(this).Close();
			IL_CE:
			num = (short)1539309569;
			if (num == 0)
			{
			}
			num = (short)1320878080;
		}

		// Token: 0x0600016A RID: 362 RVA: 0x000290A0 File Offset: 0x000272A0
		private bool method_1()
		{
			short num = (short)720437248;
			switch (num)
			{
			default:
			{
				num = (short)1861091345;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					bool isFineTuningEnabled;
					switch (num2)
					{
					case 0:
					{
						UserSettingsTweaks tweaks;
						try
						{
							bool result;
							for (;;)
							{
								double num3 = double.Parse(this.textBox_3.Text);
								num = (short)1224802306;
								num2 = (int)((IntPtr)num);
								for (;;)
								{
									switch (num2)
									{
									case 0:
										goto IL_7A9;
									case 1:
										goto IL_7AE;
									case 2:
										if (num3 <= 0.0)
										{
											num = (short)34209795;
											num2 = (int)((IntPtr)num);
											continue;
										}
										tweaks.MeasuredFixtureZ0IterationTolerance = num3;
										num = (short)1743781889;
										num2 = (int)((IntPtr)num);
										continue;
									case 3:
										MessageBox.Show(Window.GetWindow(this), "Tolerance should be a positive real value.", "AFR Configure");
										result = false;
										num = (short)1330249728;
										num2 = (int)((IntPtr)num);
										continue;
									}
									break;
								}
							}
							IL_7A9:
							return result;
							IL_7AE:;
						}
						catch
						{
							throw new Exception("Invalid Value: Tolerance");
						}
						tweaks.ModeConversionOn = this.checkBox_11.IsChecked.GetValueOrDefault();
						UserSettings instance;
						instance.Misc.ShowAFRCfgMenu = this.checkBox_12.IsChecked.GetValueOrDefault();
						instance.Flush();
						num = (short)1342701574;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 1:
						if (!isFineTuningEnabled)
						{
							num = (short)1473052674;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_890;
					case 2:
					{
						MainWindow mainWindow = Window.GetWindow(this) as MainWindow;
						num = (short)499580943;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 3:
					{
						UserSettingsTweaks tweaks;
						try
						{
							double manualStartTimeNs = double.Parse(this.textBox_0.Text);
							tweaks.ManualStartTimeNs = manualStartTimeNs;
						}
						catch (Exception ex)
						{
							bool valueOrDefault;
							if (valueOrDefault)
							{
								MessageBox.Show(Window.GetWindow(this), "Invalid Start Time: " + ex.Message);
								return false;
							}
						}
						tweaks.TDFirstAlias = this.checkBox_0.IsChecked.GetValueOrDefault();
						num = (short)1475280904;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 4:
						goto IL_F3;
					case 5:
						num = (short)1878392833;
						num2 = (int)((IntPtr)num);
						continue;
					case 6:
					{
						UserSettingsTweaks tweaks;
						if (tweaks.IsFineTuningEnabled)
						{
							num = (short)646971397;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_890;
					}
					case 7:
						goto IL_890;
					case 8:
					{
						UserSettingsTweaks tweaks;
						try
						{
							double manualStopTimeNs = double.Parse(this.textBox_1.Text);
							tweaks.ManualStopTimeNs = manualStopTimeNs;
						}
						catch (Exception ex2)
						{
							MessageBox.Show(Window.GetWindow(this), "Invalid Stop Time" + ex2.Message);
							return false;
						}
						tweaks.ManualWindowCoefOn = this.checkBox_2.IsChecked.GetValueOrDefault();
						num = (short)1414660116;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 9:
					{
						MainWindow mainWindow;
						TabTwoPortsCharacterization tabTwoPortsCharacterization = mainWindow.tabItem_0.Content as TabTwoPortsCharacterization;
						tabTwoPortsCharacterization.radioButton_1.IsChecked = new bool?(true);
						tabTwoPortsCharacterization.checkBox_0.IsChecked = new bool?(false);
						this.checkBox_3.IsChecked = new bool?(false);
						num = (short)1046544391;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 10:
						return false;
					case 11:
					{
						num = (short)1943863296;
						UserSettingsTweaks tweaks;
						tweaks.TwoPortsCharacterization.GateAlgorithm = GatingAlgorithm.const_1;
						tweaks.TwoPortsCharacterization.Apply2ndGatingS22 = false;
						tweaks.DUTFinalGate.FinalDutGating = false;
						num = (short)1093795844;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 12:
						num = (short)1964507155;
						num2 = (int)((IntPtr)num);
						continue;
					case 13:
					{
						UserSettingsTweaks tweaks;
						try
						{
							bool result;
							for (;;)
							{
								int num4 = (int)double.Parse(this.textBox_4.Text);
								num = (short)154402819;
								num2 = (int)((IntPtr)num);
								for (;;)
								{
									switch (num2)
									{
									case 0:
										MessageBox.Show(Window.GetWindow(this), "Number of Iterations should bigger than 1.", "AFR Configure");
										result = false;
										num = (short)1989869569;
										num2 = (int)((IntPtr)num);
										continue;
									case 1:
										goto IL_3E8;
									case 2:
										goto IL_3ED;
									case 3:
										if (num4 > 99)
										{
											num = (short)643563525;
											num2 = (int)((IntPtr)num);
											continue;
										}
										num = (short)971374596;
										num2 = (int)((IntPtr)num);
										continue;
									case 4:
										if (num4 < 1)
										{
											num = (short)1321992192;
											num2 = (int)((IntPtr)num);
											continue;
										}
										tweaks.MeasuredFixtureZ0IterationNumber = num4;
										num = (short)186384386;
										num2 = (int)((IntPtr)num);
										continue;
									case 5:
										MessageBox.Show(Window.GetWindow(this), "Number of Iterations should less than 99.", "AFR Configure");
										result = false;
										num = (short)408879110;
										num2 = (int)((IntPtr)num);
										continue;
									case 6:
										goto IL_431;
									}
									break;
								}
							}
							IL_3E8:
							return result;
							IL_3ED:
							num = (short)561943798;
							short num5 = num;
							num = (short)449549558;
							switch ((num5 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								IL_431:
								return result;
							default:
								num = (short)1726676992;
								if (num == 0)
								{
								}
								break;
							}
						}
						catch
						{
							throw new Exception("Invalid Value: Number of Iterations");
						}
						tweaks.MeasuredFixtureZ0IsAutoIteration = this.checkBox_6.IsChecked.GetValueOrDefault();
						tweaks.AutoIterateIfRefZ0Set = this.checkBox_7.IsChecked.GetValueOrDefault();
						tweaks.MeasuredDUTFixtureIMC = this.checkBox_9.IsChecked.GetValueOrDefault();
						isFineTuningEnabled = tweaks.IsFineTuningEnabled;
						tweaks.IsFineTuningEnabled = this.checkBox_8.IsChecked.GetValueOrDefault();
						tweaks.IsEnhancedImpedanceIterationEnabled = this.checkBox_10.IsChecked.GetValueOrDefault();
						num = (short)230948878;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 14:
					{
						UserSettingsTweaks tweaks;
						if (tweaks.IsFineTuningEnabled)
						{
							num = (short)1806499852;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_F3;
					}
					case 15:
					{
						num = (short)862519297;
						if (num == 0)
						{
						}
						MainWindow mainWindow;
						if (mainWindow != null)
						{
							num = (short)217710601;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_890;
					}
					case 16:
					{
						UserSettingsTweaks tweaks;
						try
						{
							tweaks.DUTFinalGate.FinalDutGatingCoef = float.Parse(this.textBox_2.Text);
						}
						catch (Exception ex3)
						{
							if (tweaks.DUTFinalGate.FinalDutGating)
							{
								MessageBox.Show(Window.GetWindow(this), "Invalid Final DUT Gating Coefficient" + ex3.Message);
								return false;
							}
						}
						OnePortCharacterizationInsertionLossFitting ilfitting = tweaks.DUTFinalGate.ILFitting;
						ilfitting.HighFreqs.Begin = this.HighFreqFitStart;
						ilfitting.HighFreqs.End = this.HighFreqFitStop;
						ilfitting.HighFreqs.MergePoint = this.HighFreqMergePt;
						ilfitting.HighFreqs.MergeSpan = this.HighFreqMergeSpan;
						num = (short)1466695693;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 17:
						goto IL_170;
					case 18:
						try
						{
							UserSettingsTweaks tweaks;
							tweaks.DUTFinalGate.FinalDutGatingDomainIndex = this.comboBox_1.SelectedIndex;
						}
						catch (Exception ex4)
						{
							UserSettingsTweaks tweaks;
							if (tweaks.DUTFinalGate.FinalDutGating)
							{
								MessageBox.Show(Window.GetWindow(this), "Invalid Final DUT Gating Domain " + ex4.Message);
								return false;
							}
						}
						num = (short)208142352;
						num2 = (int)((IntPtr)num);
						continue;
					case 19:
						break;
					case 20:
					{
						UserSettingsTweaks tweaks;
						try
						{
							tweaks.ManualWindowCoefIndex = this.comboBox_0.SelectedIndex;
							goto IL_812;
						}
						catch (Exception ex5)
						{
							if (tweaks.ManualWindowCoefOn)
							{
								MessageBox.Show(Window.GetWindow(this), "Invalid Window Coefficient: " + ex5.Message);
								return false;
							}
							goto IL_812;
						}
						break;
						IL_812:
						tweaks.DUTFinalGate.FinalDutGating = this.checkBox_3.IsChecked.GetValueOrDefault();
						tweaks.DUTFinalGate.FinalDutGatingOnlyRL = this.checkBox_4.IsChecked.GetValueOrDefault();
						tweaks.DUTFinalGate.FinalDutILFitting = this.IsDutFittingChecked;
						tweaks.DUTFinalGate.DutStandardIndex = this.comboBox_2.SelectedIndex;
						num = (short)1062141970;
						num2 = (int)((IntPtr)num);
						continue;
					}
					default:
						goto IL_170;
					}
					if (!isFineTuningEnabled)
					{
						num = (short)434438155;
						num2 = (int)((IntPtr)num);
						continue;
					}
					IL_F3:
					num = (short)1656946688;
					num2 = (int)((IntPtr)num);
					continue;
					IL_170:
					if (!base.IsInitialized)
					{
						num = (short)804519946;
						num2 = (int)((IntPtr)num);
					}
					else
					{
						UserSettings instance = UserSettings.Instance;
						UserSettingsTweaks tweaks = instance.Tweaks;
						bool valueOrDefault = this.checkBox_1.IsChecked.GetValueOrDefault();
						tweaks.ManualStartStopTimeOn = valueOrDefault;
						num = (short)1752367107;
						num2 = (int)((IntPtr)num);
					}
				}
				return false;
				IL_890:
				UserSettings.Instance.SyncAdvSettings();
				return true;
			}
			}
		}

		// Token: 0x0400003F RID: 63
		[CompilerGenerated]
		private PropertyChangedEventHandler propertyChangedEventHandler_0;

		// Token: 0x04000040 RID: 64
		private double double_0 = 0.7;

		// Token: 0x04000041 RID: 65
		private double double_1 = 0.9;

		// Token: 0x04000042 RID: 66
		private double double_2 = 0.85;

		// Token: 0x04000043 RID: 67
		private double double_3 = 0.1;

		// Token: 0x04000044 RID: 68
		private bool bool_0;

		// Token: 0x04000045 RID: 69
		private bool bool_1;

		// Token: 0x04000046 RID: 70
		private bool bool_2 = true;

		// Token: 0x04000047 RID: 71
		private bool bool_3;
	}
}
