using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Markup;
using AFR.Data;

namespace AFR.UI
{
	// Token: 0x020000EC RID: 236
	[ComVisible(false)]
	public partial class WizardTab3 : UserControl
	{
		// Token: 0x170004C6 RID: 1222
		// (get) Token: 0x06000FB9 RID: 4025 RVA: 0x00102D5C File Offset: 0x00100F5C
		private WizardWindow theWindow
		{
			[DebuggerStepThrough]
			get
			{
				short num = (short)1529806850;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_C3;
					case 1:
						this._window = (Window.GetWindow(this) as WizardWindow);
						num = (short)560857088;
						num2 = (int)((IntPtr)num);
						continue;
					case 2:
					{
						num = (short)7135663;
						short num3 = num;
						num = (short)683270575;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_C3;
						default:
							num = (short)198049792;
							if (num == 0)
							{
							}
							break;
						}
						break;
					}
					}
					num = (short)439681025;
					if (num == 0)
					{
					}
					num = (short)757530624;
					if (this._window != null)
					{
						break;
					}
					num = (short)420413441;
					num2 = (int)((IntPtr)num);
				}
				IL_C3:
				return this._window;
			}
		}

		// Token: 0x170004C7 RID: 1223
		// (get) Token: 0x06000FBA RID: 4026 RVA: 0x00102E34 File Offset: 0x00101034
		private AutoFixtureRemoval theAFR
		{
			[DebuggerStepThrough]
			get
			{
				short num = (short)1031170815;
				short num2 = num;
				num = (short)42822399;
				switch (num2 == num)
				{
				default:
					num = (short)104988673;
					if (num == 0)
					{
					}
					num = (short)544145408;
					if (num == 0)
					{
					}
					num = (short)876478464;
					return this.theWindow.theAFR;
				}
			}
		}

		// Token: 0x06000FBB RID: 4027 RVA: 0x000028D8 File Offset: 0x00000AD8
		public WizardTab3()
		{
			this.InitializeComponent();
		}

		// Token: 0x06000FBC RID: 4028 RVA: 0x00102EA8 File Offset: 0x001010A8
		public void Selected()
		{
			short num = (short)652476418;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_C1;
				case 1:
					this.LoadPreviousSettings();
					num = (short)450625536;
					num2 = (int)((IntPtr)num);
					continue;
				case 2:
				{
					num = (short)843524893;
					short num3 = num;
					num = (short)1738025757;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_C1;
					default:
						num = (short)774111232;
						if (num == 0)
						{
						}
						break;
					}
					break;
				}
				}
				if (UserSettings.Instance.Tweaks.EnableUserPreset)
				{
					break;
				}
				num = (short)560726016;
				num = (short)780926977;
				if (num == 0)
				{
				}
				num = (short)1117192193;
				num2 = (int)((IntPtr)num);
			}
			IL_C1:
			this.UpdateCmdUI();
		}

		// Token: 0x06000FBD RID: 4029 RVA: 0x00102F7C File Offset: 0x0010117C
		public void Deselected()
		{
			short num = (short)596403016;
			short num2 = num;
			num = (short)1866556232;
			switch (num2 == num)
			{
			default:
				num = (short)1008533504;
				if (num == 0)
				{
				}
				num = (short)1813053441;
				if (num == 0)
				{
				}
				num = (short)184549376;
				return;
			}
		}

		// Token: 0x06000FBE RID: 4030 RVA: 0x00102FE8 File Offset: 0x001011E8
		public void GoingForward()
		{
			short num;
			try
			{
				for (;;)
				{
					Window.GetWindow(this).Cursor = Cursors.Wait;
					num = (short)1856045068;
					int num2 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_88;
						case 1:
							num = (short)365297675;
							num2 = (int)((IntPtr)num);
							continue;
						case 2:
							if (this.theAFR.Worker != null)
							{
								num = (short)1690107910;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_2E;
						case 3:
							num = (short)147062784;
							num2 = (int)((IntPtr)num);
							continue;
						case 4:
							if (this.theAFR.CalRefZ0Option != CalibrationReferenceZ0Option.MeasuredFixtureZ0)
							{
								num = (short)1835728906;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_F8;
						case 5:
						{
							ImpedanceIteratorHelper impedanceIteratorHelper = new ImpedanceIteratorHelper(true, this.theAFR);
							WndMeasureImpedance.IterateAll(this.theAFR, impedanceIteratorHelper.FixtureCharacterList.ToArray(), new Action(impedanceIteratorHelper.SetImpedanceBack));
							num = (short)1534656526;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 6:
							num = (short)1235550224;
							num2 = (int)((IntPtr)num);
							continue;
						case 7:
							num = (short)1390477316;
							num2 = (int)((IntPtr)num);
							continue;
						case 8:
							if (this.theAFR.Worker.HaveAllStdsLoadedOrMeasured())
							{
								num = (short)2100625409;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_2E;
						case 9:
							num = (short)2076311560;
							num2 = (int)((IntPtr)num);
							continue;
						case 10:
							num = (short)895025154;
							num2 = (int)((IntPtr)num);
							continue;
						case 11:
							if (UserSettings.Instance.Tweaks.AutoIterateIfRefZ0Set)
							{
								num = (short)1528430599;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_F8;
						case 12:
							if (this.theAFR.Worker != null)
							{
								num = (short)406847497;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_2E;
						case 13:
							goto IL_2BB;
						case 14:
						{
							num = (short)1734292952;
							short num3 = num;
							num = (short)1410676184;
							switch ((num3 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_88;
							default:
								num = (short)935264256;
								if (num != 0)
								{
									goto IL_2E;
								}
								goto IL_2E;
							}
							break;
						}
						case 15:
							goto IL_2E;
						case 16:
							if (this.theAFR.Worker.HaveAllStdsLoadedOrMeasured())
							{
								num = (short)1960837123;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_2E;
						}
						break;
						IL_2E:
						num = (short)117768205;
						num2 = (int)((IntPtr)num);
						continue;
						IL_F8:
						this.theAFR.Worker.Characterize();
						num = (short)430637071;
						num2 = (int)((IntPtr)num);
						continue;
						IL_88:
						if (!this.theAFR.NeedReCharacterize)
						{
							goto IL_2E;
						}
						num = (short)1455489029;
						num2 = (int)((IntPtr)num);
					}
				}
				IL_2BB:;
			}
			catch (Exception ex)
			{
				MessageBoxEx.Show(Window.GetWindow(this), ex.Message, "", MessageBoxButton.OK, MessageBoxImage.Asterisk, -1.0, -1.0);
			}
			finally
			{
				num = (short)2086141953;
				if (num == 0)
				{
				}
				Window.GetWindow(this).Cursor = Cursors.Arrow;
			}
			num = (short)881983488;
		}

		// Token: 0x06000FBF RID: 4031 RVA: 0x00103340 File Offset: 0x00101540
		public void Closing()
		{
			short num = (short)1127088129;
			if (num == 0)
			{
			}
			num = (short)1562668166;
			short num2 = num;
			num = (short)1642753158;
			switch (num2 == num)
			{
			default:
				num = (short)1296760832;
				if (num == 0)
				{
				}
				num = (short)867237888;
				this.SaveSettings();
				return;
			}
		}

		// Token: 0x06000FC0 RID: 4032 RVA: 0x001033B0 File Offset: 0x001015B0
		private void LoadPreviousSettings()
		{
			short num = (short)1679425538;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_5C;
				case 1:
					return;
				}
				if (this.previousSettingsLoaded)
				{
					num = (short)886833153;
					num2 = (int)((IntPtr)num);
				}
				else
				{
					num = (short)1315307520;
					num = (short)395837440;
					num2 = (int)((IntPtr)num);
				}
			}
			IL_5C:
			try
			{
				num = (short)1919746049;
				num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_155;
					case 1:
						goto IL_10A;
					case 2:
					case 3:
						num = (short)741277696;
						num2 = (int)((IntPtr)num);
						continue;
					case 4:
					{
						UserSettingsMeasureStandards measureStandards = UserSettings.Instance.MeasureStandards;
						this.expanderAdvancedSettings.IsExpanded = measureStandards.AdvancedSettingsExpanded;
						num = (short)1543303280;
						short num3 = num;
						num = (short)203223152;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							num = (short)1192689664;
							if (num == 0)
							{
							}
							num = (short)962723843;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					default:
						goto IL_10A;
					}
					IL_E4:
					num = (short)229244930;
					num2 = (int)((IntPtr)num);
					continue;
					IL_10A:
					if (this.theAFR.RunningMode != RunningModeOption.OnPNA)
					{
						this.expanderAdvancedSettings.IsExpanded = false;
						goto IL_E4;
					}
					num = (short)1492254724;
					num2 = (int)((IntPtr)num);
				}
				IL_155:;
			}
			catch
			{
			}
			finally
			{
				num = (short)932708353;
				if (num == 0)
				{
				}
				this.previousSettingsLoaded = true;
			}
		}

		// Token: 0x06000FC1 RID: 4033 RVA: 0x00103550 File Offset: 0x00101750
		private void SaveSettings()
		{
			short num;
			try
			{
				num = (short)1297219588;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						UserSettings instance = UserSettings.Instance;
						UserSettingsMeasureStandards measureStandards = instance.MeasureStandards;
						bool flag = false;
						num = (short)1080557574;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 1:
						break;
					case 2:
					{
						UserSettings instance;
						instance.Flush();
						num = (short)1324810241;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 3:
					{
						UserSettingsMeasureStandards measureStandards;
						measureStandards.AdvancedSettingsExpanded = this.expanderAdvancedSettings.IsExpanded;
						bool flag = true;
						num = (short)1641086983;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 4:
						goto IL_84;
					case 5:
						goto IL_175;
					case 6:
					{
						UserSettingsMeasureStandards measureStandards;
						if (this.expanderAdvancedSettings.IsExpanded != measureStandards.AdvancedSettingsExpanded)
						{
							num = (short)2101673987;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_45;
					}
					case 7:
						goto IL_45;
					case 8:
					{
						bool flag;
						if (flag)
						{
							num = (short)677642242;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					default:
						goto IL_84;
					}
					IL_2F:
					num = (short)1877934085;
					num2 = (int)((IntPtr)num);
					continue;
					IL_84:
					if (this.theAFR.RunningMode != RunningModeOption.OnPNA)
					{
						goto IL_2F;
					}
					num = (short)206399329;
					short num3 = num;
					num = (short)633366369;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_2F;
					default:
						num = (short)447807488;
						if (num == 0)
						{
						}
						num = (short)1999568896;
						num2 = (int)((IntPtr)num);
						continue;
					}
					IL_45:
					num = (short)1137508360;
					num2 = (int)((IntPtr)num);
				}
				IL_175:;
			}
			catch
			{
			}
			num = (short)1862795265;
			if (num == 0)
			{
			}
			num = (short)1912864768;
		}

		// Token: 0x06000FC2 RID: 4034 RVA: 0x00103710 File Offset: 0x00101910
		private void UpdateCmdUI()
		{
			short num = (short)1026752515;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (this.theAFR.Worker == null)
					{
						num = (short)172163072;
						num = (short)2090729473;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				case 1:
					this.theAFR.WorkerChanged();
					num = (short)693829637;
					num2 = (int)((IntPtr)num);
					continue;
				case 2:
					goto IL_16F;
				case 3:
					goto IL_7A;
				case 4:
					return;
				case 5:
					break;
				case 6:
					this._needResetAdvFixCharsCfgs = true;
					this.theAFR.CreateWorker();
					num = (short)159252482;
					num2 = (int)((IntPtr)num);
					continue;
				case 7:
					if (this.theAFR.NeedNewWorker)
					{
						num = (short)194445318;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_16F;
				default:
					goto IL_7A;
				}
				num = (short)751697927;
				num2 = (int)((IntPtr)num);
				continue;
				IL_7A:
				if (!base.IsInitialized)
				{
					num = (short)1865028376;
					short num3 = num;
					num = (short)526914328;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						return;
					default:
						num = (short)1353449473;
						if (num == 0)
						{
						}
						num = (short)1458110464;
						if (num == 0)
						{
						}
						num = (short)178520068;
						num2 = (int)((IntPtr)num);
						break;
					}
				}
				else
				{
					num = (short)1668284416;
					num2 = (int)((IntPtr)num);
				}
			}
			return;
			IL_16F:
			this.UpdateCmdUI_FixtureAB();
			this.UpdateCmdUI_FixtureA1B16();
			this.UpdateCmdUI_FixtureNPorts();
			this.UpdateUI_TDSettings();
		}

		// Token: 0x06000FC3 RID: 4035 RVA: 0x001038A4 File Offset: 0x00101AA4
		private void UpdateCmdUI_CalculatedCharacteristics()
		{
			short num = (short)1212574775;
			short num2 = num;
			num = (short)1392995383;
			switch ((num2 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				num = (short)654966784;
				if (num == 0)
				{
				}
				if (base.IsInitialized)
				{
					this.UpdateCmdUI_FixtureAB_CalculatedCharacteristics();
					this.UpdateCmdUI_FixtureA1B16_CalculatedCharacteristics();
					return;
				}
				num = (short)27328513;
				if (num != 0)
				{
				}
				break;
			}
			num = (short)89522176;
		}

		// Token: 0x06000FC4 RID: 4036 RVA: 0x00103924 File Offset: 0x00101B24
		private void UpdateCmdUI_SaveAllMeasurementsButton()
		{
			short num = (short)710934531;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
				{
					AFRWorker worker;
					if (worker != null)
					{
						num = (short)668205057;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_161;
				}
				case 1:
					num = (short)2062876672;
					num = (short)1127088129;
					if (num == 0)
					{
					}
					num = (short)544473093;
					num2 = (int)((IntPtr)num);
					continue;
				case 2:
					goto IL_B5;
				case 4:
					return;
				case 5:
				{
					AFRWorker worker;
					if (worker.HaveAllStdsLoadedOrMeasured())
					{
						num = (short)1727725570;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_161;
				}
				case 6:
					goto IL_154;
				case 7:
				{
					AFRWorker worker;
					if (worker.Has_Any_Std_Been_Measured())
					{
						num = (short)1874329606;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_161;
				}
				}
				if (base.IsInitialized)
				{
					AFRWorker worker = this.theAFR.Worker;
					num = (short)533463040;
					num2 = (int)((IntPtr)num);
					continue;
				}
				num = (short)2121065513;
				short num3 = num;
				num = (short)1215161385;
				switch ((num3 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					num = (short)331612160;
					if (num == 0)
					{
					}
					num = (short)1252130820;
					num2 = (int)((IntPtr)num);
					continue;
				}
				IL_B5:
				num = (short)1281032199;
				num2 = (int)((IntPtr)num);
			}
			return;
			IL_154:
			this.buttonSaveAllMeasurements.Visibility = Visibility.Visible;
			return;
			IL_161:
			this.buttonSaveAllMeasurements.Visibility = Visibility.Collapsed;
		}

		// Token: 0x06000FC5 RID: 4037 RVA: 0x00103AA0 File Offset: 0x00101CA0
		private void UpdateCmdUI_Button_Next()
		{
			short num = (short)285736961;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				num = (short)2021354966;
				short num3 = num;
				num = (short)1627024854;
				switch ((num3 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				case 1:
					goto IL_2C;
				default:
					num = (short)770637824;
					goto IL_2C;
				}
				IL_16:
				num = (short)1294532611;
				num2 = (int)((IntPtr)num);
				continue;
				IL_2C:
				num = (short)1718222849;
				if (num == 0)
				{
				}
				num = (short)406913024;
				if (num == 0)
				{
				}
				switch (num2)
				{
				case 0:
					goto IL_123;
				default:
					if (base.IsInitialized)
					{
						goto IL_16;
					}
					num = (short)1674641413;
					num2 = (int)((IntPtr)num);
					break;
				case 2:
					num = (short)349437956;
					num2 = (int)((IntPtr)num);
					break;
				case 3:
					if (this.theAFR.Worker == null)
					{
						goto IL_130;
					}
					num = (short)2067136514;
					num2 = (int)((IntPtr)num);
					break;
				case 4:
					if (!this.theAFR.Worker.HaveAllStdsLoadedOrMeasured())
					{
						goto IL_130;
					}
					num = (short)1104281600;
					num2 = (int)((IntPtr)num);
					break;
				case 5:
					return;
				}
			}
			IL_123:
			this.buttonNext.IsEnabled = true;
			return;
			IL_130:
			this.buttonNext.IsEnabled = false;
		}

		// Token: 0x170004C8 RID: 1224
		// (get) Token: 0x06000FC6 RID: 4038 RVA: 0x00103BEC File Offset: 0x00101DEC
		// (set) Token: 0x06000FC7 RID: 4039 RVA: 0x00103C5C File Offset: 0x00101E5C
		private FixtureNames? LoadingFixtureName
		{
			[CompilerGenerated]
			get
			{
				short num = (short)1666389645;
				short num2 = num;
				num = (short)2020021901;
				switch (num2 == num)
				{
				default:
					num = (short)633733121;
					if (num == 0)
					{
					}
					num = (short)2036006912;
					if (num == 0)
					{
					}
					num = (short)1180303360;
					return this.<LoadingFixtureName>k__BackingField;
				}
			}
			[CompilerGenerated]
			set
			{
				short num = (short)1523674338;
				short num2 = num;
				num = (short)1226927330;
				switch (num2 == num)
				{
				default:
					num = (short)2058944512;
					if (num == 0)
					{
					}
					num = (short)1126760449;
					if (num == 0)
					{
					}
					num = (short)2019426304;
					this.<LoadingFixtureName>k__BackingField = value;
					return;
				}
			}
		}

		// Token: 0x170004C9 RID: 1225
		// (get) Token: 0x06000FC8 RID: 4040 RVA: 0x00103CCC File Offset: 0x00101ECC
		// (set) Token: 0x06000FC9 RID: 4041 RVA: 0x00103D3C File Offset: 0x00101F3C
		private StandardTypes? LoadingFixtureStandardType
		{
			[CompilerGenerated]
			get
			{
				short num = (short)1333427967;
				short num2 = num;
				num = (short)1089896191;
				switch (num2 == num)
				{
				default:
					num = (short)1012400129;
					if (num == 0)
					{
					}
					num = (short)1198260224;
					if (num == 0)
					{
					}
					num = (short)1361969152;
					return this.<LoadingFixtureStandardType>k__BackingField;
				}
			}
			[CompilerGenerated]
			set
			{
				short num = (short)1008172698;
				short num2 = num;
				num = (short)1987804826;
				switch (num2 == num)
				{
				default:
					num = (short)1050869761;
					if (num == 0)
					{
					}
					num = (short)1192558592;
					if (num == 0)
					{
					}
					num = (short)1435762688;
					this.<LoadingFixtureStandardType>k__BackingField = value;
					return;
				}
			}
		}

		// Token: 0x170004CA RID: 1226
		// (get) Token: 0x06000FCA RID: 4042 RVA: 0x00103DAC File Offset: 0x00101FAC
		// (set) Token: 0x06000FCB RID: 4043 RVA: 0x00103E1C File Offset: 0x0010201C
		private UserControl LoadingFixtureIllustration
		{
			[CompilerGenerated]
			get
			{
				short num = (short)1654293864;
				short num2 = num;
				num = (short)163087720;
				switch (num2 == num)
				{
				default:
					num = (short)119275521;
					if (num == 0)
					{
					}
					num = (short)1839988736;
					if (num == 0)
					{
					}
					num = (short)1155399680;
					return this.<LoadingFixtureIllustration>k__BackingField;
				}
			}
			[CompilerGenerated]
			set
			{
				short num = (short)103623851;
				short num2 = num;
				num = (short)1893805227;
				switch (num2 == num)
				{
				default:
					num = (short)546963457;
					if (num == 0)
					{
					}
					num = (short)1988952064;
					if (num == 0)
					{
					}
					num = (short)974651392;
					this.<LoadingFixtureIllustration>k__BackingField = value;
					return;
				}
			}
		}

		// Token: 0x06000FCC RID: 4044 RVA: 0x00103E8C File Offset: 0x0010208C
		private void Remap_Ports_Of(RemapPortsArgs args)
		{
			short num = (short)856817664;
			switch (num)
			{
			}
			Cursor cursor;
			WndRemapPorts wndRemapPorts;
			for (;;)
			{
				SParameterDataSet originalDataset = args.OriginalDataset;
				FixtureNames? loadingFixtureName = this.LoadingFixtureName;
				num = (short)909312011;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					bool flag;
					switch (num2)
					{
					case 0:
					case 10:
						goto IL_33D;
					case 1:
						goto IL_273;
					case 2:
						num = (short)48562179;
						num2 = (int)((IntPtr)num);
						continue;
					case 3:
						if (cursor == Cursors.Wait)
						{
							num = (short)603783183;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_273;
					case 4:
						goto IL_232;
					case 5:
						if (wndRemapPorts.NeedShowWindow)
						{
							num = (short)1218641922;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_232;
					case 6:
					{
						StandardTypes? loadingFixtureStandardType;
						if (loadingFixtureStandardType == null)
						{
							num = (short)274399246;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1691353097;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 7:
						goto IL_31C;
					case 8:
						args.MapSingleEndedData = wndRemapPorts.MapSingleEndedPorts;
						args.MapMixedModeData = wndRemapPorts.MapMixedModePorts;
						args.FromPortsMap = wndRemapPorts.FromPortsMap;
						args.ToPortsMap = wndRemapPorts.ToPortsMap;
						args.IsAborted = false;
						num = (short)1555234826;
						num2 = (int)((IntPtr)num);
						continue;
					case 9:
					{
						if (this.LoadingFixtureIllustration != null)
						{
							AutoFixtureRemoval theAFR = this.theAFR;
							loadingFixtureName = this.LoadingFixtureName;
							FixtureNames value = loadingFixtureName.Value;
							StandardTypes? loadingFixtureStandardType = this.LoadingFixtureStandardType;
							wndRemapPorts = new WndRemapPorts(theAFR, value, loadingFixtureStandardType.Value, originalDataset, this.LoadingFixtureIllustration, args.TargetDataset);
							wndRemapPorts.Owner = Window.GetWindow(this);
							wndRemapPorts.SetupRemap();
							flag = true;
							cursor = Window.GetWindow(wndRemapPorts).Cursor;
							num = (short)521469957;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)772357189;
						short num3 = num;
						num = (short)911293509;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_21;
						default:
							num = (short)1025966080;
							if (num == 0)
							{
							}
							num = (short)12582924;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 11:
					{
						if (loadingFixtureName == null)
						{
							num = (short)39780359;
							num2 = (int)((IntPtr)num);
							continue;
						}
						StandardTypes? loadingFixtureStandardType = this.LoadingFixtureStandardType;
						num = (short)1813053446;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 12:
						goto IL_327;
					case 13:
						if (flag)
						{
							num = (short)451936264;
							num2 = (int)((IntPtr)num);
							continue;
						}
						args.IsAborted = true;
						num = (short)79822848;
						num2 = (int)((IntPtr)num);
						continue;
					case 14:
						goto IL_332;
					case 15:
						goto IL_21;
					}
					break;
					IL_21:
					Window.GetWindow(wndRemapPorts).Cursor = Cursors.Arrow;
					num = (short)1857880065;
					num2 = (int)((IntPtr)num);
					continue;
					IL_232:
					num = (short)1280835585;
					if (num == 0)
					{
					}
					num = (short)1106182157;
					num2 = (int)((IntPtr)num);
					continue;
					IL_273:
					flag = wndRemapPorts.ShowDialog().GetValueOrDefault();
					num = (short)1173422080;
					num = (short)903151620;
					num2 = (int)((IntPtr)num);
				}
			}
			IL_31C:
			throw new Exception("Can NOT remap ports because unknown fixture name.");
			IL_327:
			throw new Exception("Can NOT remap ports because unknown fixture topology.");
			IL_332:
			throw new Exception("Can NOT remap ports because unknown fixture standard type.");
			IL_33D:
			Window.GetWindow(wndRemapPorts).Cursor = cursor;
		}

		// Token: 0x06000FCD RID: 4045 RVA: 0x001041E4 File Offset: 0x001023E4
		private void Std_Loaded_or_Measured(UserControl uctrl = null)
		{
			short num;
			for (;;)
			{
				num = (short)1626210304;
				this.WarnedTimeResolutionAndLoss = false;
				this.WarnedStandardsHaveDifferentZ0 = false;
				this.WarnedStandardsHaveDifferentNumberOfPoints = false;
				this.WarnedModeConversionDisalbed = false;
				this._needResetAdvFixCharsCfgs = true;
				this.UpdateCmdUI_FixtureAB_AfterLoadOrMeasure();
				this.UpdateCmdUI_FixtureA1B16_AfterLoadOrMeasure(uctrl);
				this.UpdateCmdUI_FixtureA1B16_FixtureDut();
				this.theAFR.CharSettingsChanged();
				num = (short)875954187;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (this.theAFR.CalRefZ0Option != CalibrationReferenceZ0Option.MeasuredFixtureZ0)
						{
							num = (short)1354235917;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_B0;
					case 1:
						goto IL_B0;
					case 2:
						num = (short)909377551;
						num2 = (int)((IntPtr)num);
						continue;
					case 3:
						goto IL_24;
					case 4:
						if (this._advFixCharsCfgs.Count == 0)
						{
							num = (short)1293877251;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_14B;
					case 5:
						if (!this._needResetAdvFixCharsCfgs)
						{
							num = (short)1062666242;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_24;
					case 6:
						if (this.theAFR.Worker != null)
						{
							num = (short)859635726;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_B0;
					case 7:
						num = (short)1510735872;
						num2 = (int)((IntPtr)num);
						continue;
					case 8:
						goto IL_14B;
					case 9:
						if (this.theAFR.Worker.HaveAllStdsLoadedOrMeasured())
						{
							num = (short)240975873;
							if (num == 0)
							{
							}
							num = (short)248512524;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_B0;
					case 10:
						num = (short)1683685380;
						num2 = (int)((IntPtr)num);
						continue;
					case 11:
						if (UserSettings.Instance.Tweaks.AutoIterateIfRefZ0Set)
						{
							num = (short)7733255;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_B0;
					case 12:
						num = (short)148701189;
						num2 = (int)((IntPtr)num);
						continue;
					case 13:
						num = (short)780206086;
						num2 = (int)((IntPtr)num);
						continue;
					case 14:
						num = (short)869859337;
						num2 = (int)((IntPtr)num);
						continue;
					case 15:
						if (this._advFixCharsCfgs != null)
						{
							num = (short)1317339146;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_24;
					}
					break;
					IL_24:
					this.ResetAdvFixCharsCfgs();
					this._needResetAdvFixCharsCfgs = false;
					num = (short)1701773320;
					num2 = (int)((IntPtr)num);
					continue;
					IL_E6:
					num = (short)868220929;
					num2 = (int)((IntPtr)num);
					continue;
					IL_14B:
					new WndMeasureImpedance(this.theAFR, this._showOneWay, this._advFixCharsCfgs.ToArray());
					this.AutoIterateImpedance();
					goto IL_E6;
					IL_B0:
					num = (short)2120331573;
					short num3 = num;
					num = (short)588755253;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_E6;
					}
					goto Block_3;
				}
			}
			Block_3:
			num = (short)1304166400;
			if (num == 0)
			{
			}
		}

		// Token: 0x06000FCE RID: 4046 RVA: 0x001044CC File Offset: 0x001026CC
		private void AutoIterateImpedance()
		{
			short num = (short)387158569;
			short num2 = num;
			num = (short)1612681769;
			switch (num2 == num)
			{
			default:
			{
				num = (short)382992384;
				if (num == 0)
				{
				}
				num = (short)189071361;
				if (num == 0)
				{
				}
				num = (short)80609280;
				WizardTab3.<AutoIterateImpedance>d__31 <AutoIterateImpedance>d__;
				<AutoIterateImpedance>d__.<>t__builder = AsyncVoidMethodBuilder.Create();
				<AutoIterateImpedance>d__.<>4__this = this;
				<AutoIterateImpedance>d__.<>1__state = -1;
				<AutoIterateImpedance>d__.<>t__builder.Start<WizardTab3.<AutoIterateImpedance>d__31>(ref <AutoIterateImpedance>d__);
				return;
			}
			}
		}

		// Token: 0x06000FCF RID: 4047 RVA: 0x00104560 File Offset: 0x00102760
		public void IterateAll(AutoFixtureRemoval theSameAFR, Action setBackAction)
		{
			short num;
			try
			{
				num = (short)1593507840;
				switch (num)
				{
				}
				for (;;)
				{
					theSameAFR.Worker.ImpedanceIterationIsOngoing = true;
					theSameAFR.Worker.ImpedanceIterationProcessFarEnd = false;
					num = (short)1151139854;
					int num2 = (int)((IntPtr)num);
					for (;;)
					{
						int num3;
						List<AdvancedFixtureCharacterizationConfig>.Enumerator enumerator;
						double num16;
						switch (num2)
						{
						case 0:
							num3 = 10;
							num = (short)1871642640;
							num2 = (int)((IntPtr)num);
							continue;
						case 1:
							theSameAFR.Worker.ImpedanceIterationProcessFarEnd = true;
							num = (short)392101897;
							num2 = (int)((IntPtr)num);
							continue;
						case 2:
						{
							CharacterizationMethod characterizationMethod;
							if (characterizationMethod >= CharacterizationMethod.FixAB_OneThruEquIL)
							{
								num = (short)1180762130;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_F6;
						}
						case 3:
						{
							CharacterizationMethod characterizationMethod2;
							if (characterizationMethod2 <= CharacterizationMethod.FixAB_TwoThruPrpIL)
							{
								num = (short)490209302;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_16F;
						}
						case 4:
						{
							CharacterizationMethod characterizationMethod3;
							if (characterizationMethod3 == CharacterizationMethod.FixN_RxN)
							{
								num = (short)886702085;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_16F;
						}
						case 5:
							num = (short)1095303176;
							num2 = (int)((IntPtr)num);
							continue;
						case 6:
							goto IL_F45;
						case 7:
							try
							{
								num = (short)409862196;
								num2 = (int)((IntPtr)num);
								for (;;)
								{
									AdvancedFixtureCharacterizationConfig advancedFixtureCharacterizationConfig;
									bool flag;
									double num6;
									int num7;
									int num8;
									double num9;
									List<double> list;
									double num10;
									List<double> list2;
									int num12;
									double num13;
									double value;
									double num15;
									switch (num2)
									{
									case 0:
										num = (short)683671613;
										num2 = (int)((IntPtr)num);
										continue;
									case 1:
									case 17:
										goto IL_4E9;
									case 2:
										if (advancedFixtureCharacterizationConfig.IsTDD)
										{
											num = (short)1858797589;
											num2 = (int)((IntPtr)num);
											continue;
										}
										num = (short)2020737037;
										num2 = (int)((IntPtr)num);
										continue;
									case 3:
										if (!flag)
										{
											num = (short)89587720;
											num2 = (int)((IntPtr)num);
											continue;
										}
										goto IL_2F4;
									case 4:
									case 23:
									case 30:
									case 35:
									case 41:
									case 45:
									case 46:
										num = (short)2014642204;
										num2 = (int)((IntPtr)num);
										continue;
									case 5:
									{
										int num4 = 1;
										num = (short)2016870468;
										num2 = (int)((IntPtr)num);
										continue;
									}
									case 6:
										num = (short)77332520;
										num2 = (int)((IntPtr)num);
										continue;
									case 7:
										if (theSameAFR.CalRefZ0Option == CalibrationReferenceZ0Option.SystemZ0)
										{
											num = (short)52822082;
											num2 = (int)((IntPtr)num);
											continue;
										}
										num = (short)1293484106;
										num2 = (int)((IntPtr)num);
										continue;
									case 8:
									{
										double[] array = null;
										ImpedanceProfile[] impedanceProfileOfExtractedFixture = advancedFixtureCharacterizationConfig.CalculatedParentFixtureChars.GetImpedanceProfileOfExtractedFixture(theSameAFR.Worker.ImpedanceIterationProcessFarEnd);
										int num5 = 0;
										num = (short)1601699898;
										num2 = (int)((IntPtr)num);
										continue;
									}
									case 9:
									{
										ImpedanceProfile[] impedanceProfileOfExtractedFixture;
										int num5;
										if (num5 >= impedanceProfileOfExtractedFixture.Length)
										{
											num = (short)703660097;
											num2 = (int)((IntPtr)num);
											continue;
										}
										ImpedanceProfile impedanceProfile = impedanceProfileOfExtractedFixture[num5];
										num = (short)986382391;
										num2 = (int)((IntPtr)num);
										continue;
									}
									case 10:
										num = (short)2086141959;
										num2 = (int)((IntPtr)num);
										continue;
									case 11:
										num6 = theSameAFR.SpecifiedZ0;
										num = (short)783220780;
										num2 = (int)((IntPtr)num);
										continue;
									case 12:
									{
										int num4;
										if (num4 < 1)
										{
											num = (short)1731461125;
											num2 = (int)((IntPtr)num);
											continue;
										}
										goto IL_35A;
									}
									case 13:
										if (advancedFixtureCharacterizationConfig.IsTCC)
										{
											num = (short)1126826021;
											num2 = (int)((IntPtr)num);
											continue;
										}
										goto IL_6AE;
									case 14:
									{
										int num4;
										if (num7 < num8 - num4)
										{
											num = (short)154665020;
											num2 = (int)((IntPtr)num);
											continue;
										}
										double[] array;
										num9 += array[num7];
										num7--;
										num = (short)1588723760;
										num2 = (int)((IntPtr)num);
										continue;
									}
									case 15:
										goto IL_74F;
									case 16:
									{
										list.Add(num10);
										double num11;
										list2.Add(num11);
										num12 = 0;
										num13 = num10;
										value = num11;
										num = (short)117964864;
										num2 = (int)((IntPtr)num);
										continue;
									}
									case 18:
									case 73:
										theSameAFR.Worker.ImpedanceIterationCount++;
										num = (short)212992049;
										num2 = (int)((IntPtr)num);
										continue;
									case 19:
										switch (num12)
										{
										case 0:
											num12++;
											num = (short)1960575011;
											num2 = (int)((IntPtr)num);
											continue;
										case 1:
											num10 *= 0.5;
											num12++;
											num = (short)847511598;
											num2 = (int)((IntPtr)num);
											continue;
										case 2:
											num10 *= 2.0;
											num12++;
											num = (short)1037697047;
											num2 = (int)((IntPtr)num);
											continue;
										case 3:
											num10 *= -1.0;
											num12++;
											num = (short)1866137630;
											num2 = (int)((IntPtr)num);
											continue;
										case 4:
											num10 *= -0.5;
											num12++;
											num = (short)1078722564;
											num2 = (int)((IntPtr)num);
											continue;
										case 5:
											num10 *= -2.0;
											num12++;
											num = (short)1658585133;
											num2 = (int)((IntPtr)num);
											continue;
										default:
											num = (short)1902641222;
											num2 = (int)((IntPtr)num);
											continue;
										}
										break;
									case 20:
										num = (short)1321336857;
										num2 = (int)((IntPtr)num);
										continue;
									case 21:
										goto IL_4A8;
									case 22:
									{
										theSameAFR.Worker.ImpedanceIterationResetData = (theSameAFR.Worker.ImpedanceIterationCount == 0 && (theSameAFR.Worker.ImpedanceIterationFixtureName == FixtureNames.FixtureA || theSameAFR.Worker.ImpedanceIterationFixtureName == FixtureNames.FixtureA1) && (advancedFixtureCharacterizationConfig.IsSingleEnded || advancedFixtureCharacterizationConfig.IsTDD));
										double measuredFixtureZ = advancedFixtureCharacterizationConfig.MeasuredFixtureZ0;
										num = (short)1868496968;
										num2 = (int)((IntPtr)num);
										continue;
									}
									case 24:
										theSameAFR.CharSettingsChanged();
										theSameAFR.Worker.Characterize();
										num = (short)1211826179;
										num2 = (int)((IntPtr)num);
										continue;
									case 25:
										goto IL_DDD;
									case 26:
									{
										double num11;
										if (Math.Abs(num11) < Math.Abs(num13))
										{
											num = (short)1918238771;
											num2 = (int)((IntPtr)num);
											continue;
										}
										num10 = num13;
										num = (short)308412445;
										num2 = (int)((IntPtr)num);
										continue;
									}
									case 27:
										num13 = list[list.Count - 1];
										value = list2[list2.Count - 1];
										num = (short)2005991462;
										num2 = (int)((IntPtr)num);
										continue;
									case 28:
										if (theSameAFR.Worker.ImpedanceIterationProcessFarEnd)
										{
											num = (short)910491690;
											num2 = (int)((IntPtr)num);
											continue;
										}
										advancedFixtureCharacterizationConfig.MeasuredFixtureZ0 += num10;
										num = (short)781058121;
										num2 = (int)((IntPtr)num);
										continue;
									case 29:
									case 36:
										num = (short)500432915;
										num2 = (int)((IntPtr)num);
										continue;
									case 31:
									case 65:
										num = (short)707133487;
										num2 = (int)((IntPtr)num);
										continue;
									case 32:
									{
										ImpedanceProfile impedanceProfile;
										double[] array = impedanceProfile.YData;
										num = (short)1210253343;
										num2 = (int)((IntPtr)num);
										continue;
									}
									case 33:
									case 43:
										goto IL_6AE;
									case 34:
										goto IL_DED;
									case 37:
										num6 /= 2.0;
										num = (short)828178475;
										num2 = (int)((IntPtr)num);
										continue;
									case 38:
										goto IL_343;
									case 39:
										num = (short)1001521186;
										num2 = (int)((IntPtr)num);
										continue;
									case 40:
										if (theSameAFR.Worker.ImpedanceIterationCount == 0)
										{
											num = (short)1929707587;
											num2 = (int)((IntPtr)num);
											continue;
										}
										goto IL_74F;
									case 42:
										advancedFixtureCharacterizationConfig.MeasuredFixtureZ0 -= num10;
										num = (short)966983698;
										num2 = (int)((IntPtr)num);
										continue;
									case 44:
									case 59:
										break;
									case 47:
									{
										double[] array;
										if (array == null)
										{
											num = (short)638648340;
											num2 = (int)((IntPtr)num);
											continue;
										}
										num8 = array.Length;
										int num4 = (int)((double)num8 * 0.01);
										num = (short)22937612;
										num2 = (int)((IntPtr)num);
										continue;
									}
									case 48:
									case 56:
										num = (short)1189216270;
										num2 = (int)((IntPtr)num);
										continue;
									case 49:
										if (theSameAFR.Worker.ImpedanceIterationCount <= num3)
										{
											num = (short)1361707008;
											num2 = (int)((IntPtr)num);
											continue;
										}
										goto IL_53D;
									case 50:
									case 58:
										num = (short)1033109513;
										num2 = (int)((IntPtr)num);
										continue;
									case 51:
									{
										double num11;
										num10 = num11;
										num = (short)1201864740;
										num2 = (int)((IntPtr)num);
										continue;
									}
									case 52:
										goto IL_2F4;
									case 53:
										if (!theSameAFR.Worker.ImpedanceIterationProcessFarEnd)
										{
											num = (short)1370685450;
											num2 = (int)((IntPtr)num);
											continue;
										}
										break;
									case 54:
									{
										double num11;
										if (Math.Abs(num11) < Math.Abs(value))
										{
											num = (short)1731788816;
											num2 = (int)((IntPtr)num);
											continue;
										}
										goto IL_3D3;
									}
									case 55:
									{
										ImpedanceProfile impedanceProfile;
										if (impedanceProfile.SignalMode == advancedFixtureCharacterizationConfig.SignalMode)
										{
											num = (short)1968046112;
											num2 = (int)((IntPtr)num);
											continue;
										}
										int num5;
										num5++;
										num = (short)854917170;
										num2 = (int)((IntPtr)num);
										continue;
									}
									case 57:
										goto IL_53D;
									case 60:
									{
										int num4;
										num9 /= (double)num4;
										double num11 = num9 - num6;
										num = (short)242024519;
										num2 = (int)((IntPtr)num);
										continue;
									}
									case 61:
										if (num12 > 5)
										{
											num = (short)227737657;
											num2 = (int)((IntPtr)num);
											continue;
										}
										goto IL_4E9;
									case 62:
									{
										num = (short)903972786;
										short num14 = num;
										num = (short)468420530;
										switch ((num14 == num) ? 1 : 0)
										{
										case 0:
										case 2:
											goto IL_4A8;
										default:
											num = (short)387710976;
											if (num == 0)
											{
											}
											setBackAction();
											num = (short)1572405272;
											num2 = (int)((IntPtr)num);
											continue;
										}
										break;
									}
									case 63:
										if (!enumerator.MoveNext())
										{
											num = (short)1970077735;
											num2 = (int)((IntPtr)num);
											continue;
										}
										advancedFixtureCharacterizationConfig = enumerator.Current;
										theSameAFR.Worker.ImpedanceIterationFixtureName = advancedFixtureCharacterizationConfig.CalculatedParentFixtureChars.FixtureName;
										num6 = theSameAFR.SystemZ0;
										num = (short)977076277;
										num2 = (int)((IntPtr)num);
										continue;
									case 64:
										goto IL_3D3;
									case 66:
										num6 = theSameAFR.SystemZ0;
										num = (short)1474428987;
										num2 = (int)((IntPtr)num);
										continue;
									case 67:
									{
										double num11;
										num15 = num11;
										num = (short)1396310031;
										num2 = (int)((IntPtr)num);
										continue;
									}
									case 68:
										goto IL_35A;
									case 69:
										if (list.Count > 0)
										{
											num = (short)306249755;
											num2 = (int)((IntPtr)num);
											continue;
										}
										goto IL_343;
									case 70:
										num = (short)1264255017;
										num2 = (int)((IntPtr)num);
										continue;
									case 71:
									{
										double num11;
										if (Math.Abs(num11) >= num16)
										{
											num = (short)1419313158;
											num2 = (int)((IntPtr)num);
											continue;
										}
										goto IL_2F4;
									}
									case 72:
										if (setBackAction != null)
										{
											num = (short)340000830;
											num2 = (int)((IntPtr)num);
											continue;
										}
										goto IL_DE2;
									case 74:
										if (theSameAFR.CalRefZ0Option == CalibrationReferenceZ0Option.SpecifiedZ0)
										{
											num = (short)1061879819;
											num2 = (int)((IntPtr)num);
											continue;
										}
										break;
									default:
										goto IL_2F4;
									}
									num = (short)887226370;
									num2 = (int)((IntPtr)num);
									continue;
									IL_2F4:
									num = (short)563347519;
									num2 = (int)((IntPtr)num);
									continue;
									IL_343:
									num = (short)251068470;
									num2 = (int)((IntPtr)num);
									continue;
									IL_35A:
									num9 = 0.0;
									num7 = num8 - 1;
									num = (short)75431992;
									num2 = (int)((IntPtr)num);
									continue;
									IL_3D3:
									num = (short)283115546;
									num2 = (int)((IntPtr)num);
									continue;
									IL_4A8:
									num6 *= 2.0;
									num = (short)835977249;
									num2 = (int)((IntPtr)num);
									continue;
									IL_4E9:
									num = (short)1073872918;
									num2 = (int)((IntPtr)num);
									continue;
									IL_53D:
									double measuredFixtureZ2;
									advancedFixtureCharacterizationConfig.MeasuredFixtureZ0 = measuredFixtureZ2;
									flag = true;
									num = (short)421134353;
									num2 = (int)((IntPtr)num);
									continue;
									IL_6AE:
									list = new List<double>();
									list2 = new List<double>();
									theSameAFR.Worker.ImpedanceIterationCount = 0;
									num12 = 0;
									measuredFixtureZ2 = advancedFixtureCharacterizationConfig.MeasuredFixtureZ0;
									num15 = 0.0;
									num10 = 0.0;
									flag = false;
									num = (short)1421475841;
									num2 = (int)((IntPtr)num);
									continue;
									IL_74F:
									num13 = num15 / num6 * measuredFixtureZ2;
									value = num15;
									num = (short)61407301;
									num2 = (int)((IntPtr)num);
								}
								IL_DDD:
								goto IL_10D0;
								IL_DE2:
								throw new Exception("Impedance Iterator can't set back results!");
								IL_DED:;
							}
							finally
							{
								((IDisposable)enumerator).Dispose();
							}
							num = (short)497811462;
							num2 = (int)((IntPtr)num);
							continue;
						case 8:
							if (theSameAFR.Worker is Class8)
							{
								num = (short)632487949;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_F6;
						case 9:
							goto IL_F6;
						case 10:
							goto IL_16F;
						case 11:
						{
							CharacterizationMethod characterizationMethod2;
							if (characterizationMethod2 >= CharacterizationMethod.FixAB_OneThruEquIL)
							{
								num = (short)1459355668;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_16F;
						}
						case 12:
							if (theSameAFR.Worker is Class7)
							{
								num = (short)1906966547;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_16F;
						case 13:
						{
							CharacterizationMethod characterizationMethod = ((Class8)theSameAFR.Worker).method_31();
							num = (short)349700098;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 14:
						{
							bool isEnhancedImpedanceIterationEnabled = UserSettings.Instance.Tweaks.IsEnhancedImpedanceIterationEnabled;
							CharacterizationMethod characterizationMethod3 = theSameAFR.Worker.GetCharacterizationMethod();
							if (isEnhancedImpedanceIterationEnabled && characterizationMethod3 >= CharacterizationMethod.FixAB_OneThruEquIL && characterizationMethod3 <= CharacterizationMethod.FixAB_TwoThruPrpIL)
							{
								theSameAFR.Worker.ImpedanceIterationProcessFarEnd = true;
							}
							if (isEnhancedImpedanceIterationEnabled)
							{
								num = (short)521863183;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_16F;
						}
						case 15:
							num = (short)1232863236;
							num2 = (int)((IntPtr)num);
							continue;
						case 16:
							goto IL_60;
						case 17:
						{
							CharacterizationMethod characterizationMethod;
							if (characterizationMethod <= CharacterizationMethod.FixAB_TwoThruPrpIL)
							{
								num = (short)1169752065;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_F6;
						}
						case 18:
							num = (short)1974665233;
							num2 = (int)((IntPtr)num);
							continue;
						case 19:
						{
							CharacterizationMethod characterizationMethod2 = ((Class7)theSameAFR.Worker).method_36();
							num = (short)1564540939;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 20:
							num = (short)1745813507;
							num2 = (int)((IntPtr)num);
							continue;
						case 21:
							if (num3 < 10)
							{
								num = (short)1468989440;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_60;
						case 22:
							theSameAFR.Worker.ImpedanceIterationProcessFarEnd = true;
							num = (short)1344798730;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
						IL_60:
						enumerator = this._advFixCharsCfgs.GetEnumerator();
						num = (short)466550791;
						num2 = (int)((IntPtr)num);
						continue;
						IL_F6:
						num = (short)1345257484;
						num2 = (int)((IntPtr)num);
						continue;
						IL_16F:
						num16 = Math.Abs(UserSettings.Instance.Tweaks.MeasuredFixtureZ0IterationTolerance);
						num3 = UserSettings.Instance.Tweaks.MeasuredFixtureZ0IterationNumber;
						num = (short)504037397;
						num2 = (int)((IntPtr)num);
					}
				}
				IL_F45:;
			}
			catch
			{
				theSameAFR.Worker.ImpedanceIterationCount = -1;
				throw new Exception("Iteration fails.");
			}
			finally
			{
				for (;;)
				{
					theSameAFR.Worker.ImpedanceIterationIsOngoing = false;
					num = (short)412352520;
					int num2 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num2)
						{
						case 0:
						case 4:
							theSameAFR.Worker.ImpedanceIterationCount = 0;
							num = (short)388235266;
							num2 = (int)((IntPtr)num);
							continue;
						case 1:
							theSameAFR.Worker.FineTune();
							num = (short)2122383361;
							if (num == 0)
							{
							}
							num = (short)1935147011;
							num2 = (int)((IntPtr)num);
							continue;
						case 2:
							if (theSameAFR.GatingOnDutMeasurement)
							{
								num = (short)1451884551;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_10CF;
						case 3:
							goto IL_10CF;
						case 5:
							if (UserSettings.Instance.Tweaks.IsFineTuningEnabled)
							{
								num = (short)1488322561;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_10CF;
						case 6:
							theSameAFR.CharSettingsChanged();
							theSameAFR.Worker.Characterize();
							num = (short)1795162116;
							num2 = (int)((IntPtr)num);
							continue;
						case 7:
							num = (short)2021326853;
							num2 = (int)((IntPtr)num);
							continue;
						case 8:
							if (theSameAFR.Worker.ImpedanceIterationCount < 0)
							{
								num = (short)1618739206;
								num2 = (int)((IntPtr)num);
								continue;
							}
							theSameAFR.Worker.SaveFixturesToTempFiles(null);
							num = (short)855375872;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
				}
				IL_10CF:;
			}
			IL_10D0:
			num = (short)1327824896;
		}

		// Token: 0x06000FD0 RID: 4048 RVA: 0x00105694 File Offset: 0x00103894
		private void SetGateAndRotationBack2AFR()
		{
			short num = (short)1041104896;
			switch (num)
			{
			default:
				using (List<AdvancedFixtureCharacterizationConfig>.Enumerator enumerator = this._advFixCharsCfgs.GetEnumerator())
				{
					num = (short)849674255;
					int num2 = (int)((IntPtr)num);
					for (;;)
					{
						CalculatedFixtureCharacteristics calculatedParentFixtureChars;
						double num3;
						double num4;
						AdvancedFixtureCharacterizationConfig advancedFixtureCharacterizationConfig;
						switch (num2)
						{
						case 0:
							if (Math.Abs(calculatedParentFixtureChars.GateStopA11 - num3) > 5E-324)
							{
								num = (short)1388445703;
								num2 = (int)((IntPtr)num);
								continue;
							}
							break;
						case 1:
						{
							double markerPositionSettingDesiredFixtureLength;
							num4 = markerPositionSettingDesiredFixtureLength * 2.0;
							num = (short)1337196557;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 2:
							if (this.theAFR.IsOnePortCharacterization)
							{
								num = (short)1287716870;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_D6;
						case 3:
							goto IL_195;
						case 4:
						{
							double markerPositionSettingDesiredFixtureLength;
							if (Math.Abs(advancedFixtureCharacterizationConfig.CalculatedParentFixtureChars.EditedFixtureLength - markerPositionSettingDesiredFixtureLength) > 5E-324)
							{
								num = (short)812056579;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_D6;
						}
						case 5:
							goto IL_142;
						case 6:
						{
							double markerPositionSettingDesiredFixtureLength = advancedFixtureCharacterizationConfig.MarkerPositionSettingDesiredFixtureLength;
							num4 = markerPositionSettingDesiredFixtureLength;
							num = (short)1397042244;
							short num5 = num;
							num = (short)1353854020;
							switch ((num5 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_6D;
							default:
								num = (short)635633664;
								if (num == 0)
								{
								}
								num = (short)2030436366;
								num2 = (int)((IntPtr)num);
								continue;
							}
							break;
						}
						case 7:
							calculatedParentFixtureChars.GateStopA11 = num3;
							calculatedParentFixtureChars.GatingChanged = true;
							this.theAFR.CharSettingsChanged();
							num = (short)1455947794;
							num2 = (int)((IntPtr)num);
							continue;
						case 8:
							num = (short)1785135108;
							num2 = (int)((IntPtr)num);
							continue;
						case 9:
						{
							double markerPositionSettingDesiredFixtureLength;
							if (Math.Abs(advancedFixtureCharacterizationConfig.CalculatedParentFixtureChars.CalculatedFixturelength - markerPositionSettingDesiredFixtureLength) <= 5E-324)
							{
								num = (short)1774977032;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_195;
						}
						case 10:
						case 15:
							goto IL_D6;
						case 11:
							if (this._showOneWay)
							{
								num = (short)1348534288;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_142;
						case 12:
							goto IL_38D;
						case 13:
							goto IL_10C;
						case 14:
							if (this._showOneWay)
							{
								num = (short)358875137;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_10C;
						case 16:
							num3 *= 2.0;
							num = (short)888930309;
							num2 = (int)((IntPtr)num);
							continue;
						case 17:
							goto IL_6D;
						case 18:
							break;
						case 19:
							num = (short)1198915596;
							num2 = (int)((IntPtr)num);
							continue;
						default:
							goto IL_D6;
						}
						num = (short)354353154;
						num2 = (int)((IntPtr)num);
						continue;
						IL_6D:
						if (!enumerator.MoveNext())
						{
							num = (short)49479699;
							num2 = (int)((IntPtr)num);
							continue;
						}
						advancedFixtureCharacterizationConfig = enumerator.Current;
						num3 = advancedFixtureCharacterizationConfig.MarkerPositionGatingS11FixtureOn1PortStandard;
						num = (short)1864957963;
						num2 = (int)((IntPtr)num);
						continue;
						IL_D6:
						num = (short)1779302417;
						num2 = (int)((IntPtr)num);
						continue;
						IL_10C:
						num = (short)949944329;
						num2 = (int)((IntPtr)num);
						continue;
						IL_142:
						calculatedParentFixtureChars = advancedFixtureCharacterizationConfig.CalculatedParentFixtureChars;
						num = (short)983367680;
						num2 = (int)((IntPtr)num);
						continue;
						IL_195:
						calculatedParentFixtureChars.RotatedFixtureRoundtripLength = num4;
						calculatedParentFixtureChars.FixtureLengthChanged = true;
						advancedFixtureCharacterizationConfig.CalculatedParentFixtureChars.EditedFixtureLength = num4 / 2.0;
						this.theAFR.CharSettingsChanged();
						num = (short)1308557322;
						num2 = (int)((IntPtr)num);
					}
					IL_38D:;
				}
				num = (short)732495872;
				num = (short)314310657;
				if (num == 0)
				{
				}
				return;
			}
		}

		// Token: 0x06000FD1 RID: 4049 RVA: 0x00105A74 File Offset: 0x00103C74
		private bool SetImpedanceBack2AFR_Improved()
		{
			short num = (short)1187643392;
			switch (num)
			{
			default:
			{
				num = (short)1707212800;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 1:
					{
						if (!UserSettings.Instance.Tweaks.ImprovedMeasuredFixtureZ0)
						{
							num = (short)1933049859;
							num2 = (int)((IntPtr)num);
							continue;
						}
						CalibrationReferenceZ0Option calRefZ0Option = this.theAFR.CalRefZ0Option;
						num = (short)352583681;
						if (num == 0)
						{
						}
						num = (short)675282948;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 2:
						return false;
					case 3:
						return false;
					case 4:
						goto IL_E7;
					}
					if (this.theAFR.CalRefZ0Option == CalibrationReferenceZ0Option.MeasuredFixtureZ0)
					{
						num = (short)1288110082;
						num2 = (int)((IntPtr)num);
					}
					else
					{
						num = (short)1758003200;
						num = (short)96075777;
						num2 = (int)((IntPtr)num);
					}
				}
				return false;
				IL_E7:
				try
				{
					this.theAFR.CalRefZ0Option = CalibrationReferenceZ0Option.MeasuredFixtureZ0;
					this.SetGateAndRotationBack2AFR();
					this.theAFR.Worker.Characterize();
					using (List<AdvancedFixtureCharacterizationConfig>.Enumerator enumerator = this._advFixCharsCfgs.GetEnumerator())
					{
						num = (short)1172701220;
						num2 = (int)((IntPtr)num);
						bool result;
						for (;;)
						{
							ImpedanceProfile impedanceProfile;
							double item2WhereItem1Equals;
							double markerPositionMeasuringFixtureZ;
							int num5;
							switch (num2)
							{
							case 0:
								impedanceProfile.IsOneWayData = true;
								num = (short)1044185101;
								num2 = (int)((IntPtr)num);
								continue;
							case 1:
								num = (short)1504182275;
								num2 = (int)((IntPtr)num);
								continue;
							case 2:
								goto IL_753;
							case 3:
								goto IL_755;
							case 4:
							{
								AdvancedFixtureCharacterizationConfig advancedFixtureCharacterizationConfig;
								ImpedanceProfile[] impedanceProfileOfExtractedFixture = advancedFixtureCharacterizationConfig.CalculatedParentFixtureChars.GetImpedanceProfileOfExtractedFixture(false);
								num = (short)154075162;
								num2 = (int)((IntPtr)num);
								continue;
							}
							case 5:
							{
								AdvancedFixtureCharacterizationConfig advancedFixtureCharacterizationConfig;
								advancedFixtureCharacterizationConfig.CalculatedParentFixtureChars.ZSe = item2WhereItem1Equals;
								this.theAFR.CharSettingsChanged();
								num = (short)714276898;
								num2 = (int)((IntPtr)num);
								continue;
							}
							case 6:
								goto IL_217;
							case 7:
								num = (short)1102315560;
								num2 = (int)((IntPtr)num);
								continue;
							case 8:
							case 14:
								num = (short)1767047206;
								num2 = (int)((IntPtr)num);
								continue;
							case 9:
							{
								if (!enumerator.MoveNext())
								{
									num = (short)2124873729;
									num2 = (int)((IntPtr)num);
									continue;
								}
								AdvancedFixtureCharacterizationConfig advancedFixtureCharacterizationConfig = enumerator.Current;
								markerPositionMeasuringFixtureZ = advancedFixtureCharacterizationConfig.MarkerPositionMeasuringFixtureZ0;
								num = (short)952041500;
								num2 = (int)((IntPtr)num);
								continue;
							}
							case 10:
							{
								AdvancedFixtureCharacterizationConfig advancedFixtureCharacterizationConfig;
								double num3;
								if (Math.Abs(advancedFixtureCharacterizationConfig.CalculatedParentFixtureChars.Zcomn - num3) > 5E-324)
								{
									num = (short)1069285393;
									num2 = (int)((IntPtr)num);
									continue;
								}
								break;
							}
							case 11:
							{
								AdvancedFixtureCharacterizationConfig advancedFixtureCharacterizationConfig;
								if (Math.Abs(advancedFixtureCharacterizationConfig.CalculatedParentFixtureChars.ZSe - item2WhereItem1Equals) > 5E-324)
								{
									num = (short)1549205509;
									num2 = (int)((IntPtr)num);
									continue;
								}
								goto IL_1E0;
							}
							case 12:
							{
								ImpedanceProfile impedanceProfile2;
								impedanceProfile2.IsOneWayData = true;
								num = (short)1603862553;
								num2 = (int)((IntPtr)num);
								continue;
							}
							case 13:
								goto IL_4DE;
							case 15:
							{
								ImpedanceProfile impedanceProfile2;
								if (impedanceProfile2.IsTCC)
								{
									num = (short)438763544;
									num2 = (int)((IntPtr)num);
									continue;
								}
								goto IL_42A;
							}
							case 16:
								if (this._showOneWay)
								{
									num = (short)1927348224;
									num2 = (int)((IntPtr)num);
									continue;
								}
								goto IL_4DE;
							case 17:
							{
								AdvancedFixtureCharacterizationConfig advancedFixtureCharacterizationConfig;
								double num3;
								advancedFixtureCharacterizationConfig.CalculatedParentFixtureChars.Zcomn = num3;
								this.theAFR.CharSettingsChanged();
								num = (short)1712717856;
								num2 = (int)((IntPtr)num);
								continue;
							}
							case 18:
								goto IL_757;
							case 19:
								num = (short)75169802;
								num2 = (int)((IntPtr)num);
								continue;
							case 20:
							{
								AdvancedFixtureCharacterizationConfig advancedFixtureCharacterizationConfig;
								double num4;
								if (Math.Abs(advancedFixtureCharacterizationConfig.CalculatedParentFixtureChars.ZDiff - num4) > 5E-324)
								{
									num = (short)1446576151;
									num2 = (int)((IntPtr)num);
									continue;
								}
								goto IL_1E0;
							}
							case 21:
								goto IL_42A;
							case 22:
							case 32:
							case 34:
							case 36:
								goto IL_1E0;
							case 23:
							{
								AdvancedFixtureCharacterizationConfig advancedFixtureCharacterizationConfig;
								double num4;
								advancedFixtureCharacterizationConfig.CalculatedParentFixtureChars.ZDiff = num4;
								this.theAFR.CharSettingsChanged();
								num = (short)145948694;
								num2 = (int)((IntPtr)num);
								continue;
							}
							case 24:
							{
								ImpedanceProfile impedanceProfile2;
								double num3 = impedanceProfile2.GetXYData().GetItem2WhereItem1Equals(markerPositionMeasuringFixtureZ);
								num = (short)1680474133;
								num2 = (int)((IntPtr)num);
								continue;
							}
							case 25:
								goto IL_28E;
							case 26:
							{
								ImpedanceProfile[] impedanceProfileOfExtractedFixture;
								if (impedanceProfileOfExtractedFixture.Length != 2)
								{
									num = (short)1352663069;
									num2 = (int)((IntPtr)num);
									continue;
								}
								double num3 = 25.0;
								double num4 = 100.0;
								ImpedanceProfile[] array = impedanceProfileOfExtractedFixture;
								num5 = 0;
								num = (short)2146697224;
								num2 = (int)((IntPtr)num);
								continue;
							}
							case 27:
							{
								AdvancedFixtureCharacterizationConfig advancedFixtureCharacterizationConfig;
								if (advancedFixtureCharacterizationConfig.IsTDD)
								{
									num = (short)1816657950;
									num2 = (int)((IntPtr)num);
									continue;
								}
								goto IL_1E0;
							}
							case 28:
							{
								if (!this.theAFR.IsDifferential)
								{
									AdvancedFixtureCharacterizationConfig advancedFixtureCharacterizationConfig;
									ImpedanceProfile[] impedanceProfileOfExtractedFixture2 = advancedFixtureCharacterizationConfig.CalculatedParentFixtureChars.GetImpedanceProfileOfExtractedFixture(false);
									num = (short)595394593;
									num2 = (int)((IntPtr)num);
									continue;
								}
								num = (short)1797584872;
								short num6 = num;
								num = (short)558102504;
								switch ((num6 == num) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_1E0;
								default:
									num = (short)2007171072;
									if (num == 0)
									{
									}
									num = (short)1916862468;
									num2 = (int)((IntPtr)num);
									continue;
								}
								break;
							}
							case 29:
								result = false;
								num = (short)168034322;
								num2 = (int)((IntPtr)num);
								continue;
							case 30:
								num = (short)38600724;
								num2 = (int)((IntPtr)num);
								continue;
							case 31:
								if (this._showOneWay)
								{
									num = (short)388562956;
									num2 = (int)((IntPtr)num);
									continue;
								}
								goto IL_28E;
							case 33:
							{
								ImpedanceProfile[] impedanceProfileOfExtractedFixture2;
								if (impedanceProfileOfExtractedFixture2.Length != 1)
								{
									num = (short)1996095525;
									num2 = (int)((IntPtr)num);
									continue;
								}
								impedanceProfile = impedanceProfileOfExtractedFixture2[0];
								num = (short)1249181712;
								num2 = (int)((IntPtr)num);
								continue;
							}
							case 35:
							{
								ImpedanceProfile impedanceProfile2;
								if (impedanceProfile2.IsTDD)
								{
									num = (short)757202983;
									num2 = (int)((IntPtr)num);
									continue;
								}
								goto IL_217;
							}
							case 37:
								result = false;
								num = (short)1312161794;
								num2 = (int)((IntPtr)num);
								continue;
							case 38:
							{
								ImpedanceProfile[] array;
								if (num5 >= array.Length)
								{
									num = (short)117243911;
									num2 = (int)((IntPtr)num);
									continue;
								}
								ImpedanceProfile impedanceProfile2 = array[num5];
								num = (short)741015583;
								num2 = (int)((IntPtr)num);
								continue;
							}
							case 39:
							{
								ImpedanceProfile impedanceProfile2;
								double num4 = impedanceProfile2.GetXYData().GetItem2WhereItem1Equals(markerPositionMeasuringFixtureZ);
								num = (short)1307181062;
								num2 = (int)((IntPtr)num);
								continue;
							}
							case 40:
							{
								AdvancedFixtureCharacterizationConfig advancedFixtureCharacterizationConfig;
								if (advancedFixtureCharacterizationConfig.IsTCC)
								{
									num = (short)1032978451;
									num2 = (int)((IntPtr)num);
									continue;
								}
								break;
							}
							default:
								goto IL_1E0;
							}
							num = (short)589692955;
							num2 = (int)((IntPtr)num);
							continue;
							IL_1E0:
							num = (short)1131479049;
							num2 = (int)((IntPtr)num);
							continue;
							IL_217:
							num5++;
							num = (short)455802894;
							num2 = (int)((IntPtr)num);
							continue;
							IL_28E:
							num = (short)1289224207;
							num2 = (int)((IntPtr)num);
							continue;
							IL_42A:
							num = (short)179044387;
							num2 = (int)((IntPtr)num);
							continue;
							IL_4DE:
							item2WhereItem1Equals = impedanceProfile.GetXYData().GetItem2WhereItem1Equals(markerPositionMeasuringFixtureZ);
							num = (short)840761355;
							num2 = (int)((IntPtr)num);
						}
						IL_753:
						return result;
						IL_755:
						return true;
						IL_757:
						return result;
					}
				}
				finally
				{
					CalibrationReferenceZ0Option calRefZ0Option;
					this.theAFR.CalRefZ0Option = calRefZ0Option;
				}
				return true;
			}
			}
		}

		// Token: 0x06000FD2 RID: 4050 RVA: 0x00106230 File Offset: 0x00104430
		private void SetImpedanceBack2AFR()
		{
			short num = (short)1471938560;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					num = (short)1003028481;
					if (num == 0)
					{
					}
					break;
				case 1:
					return;
				case 2:
					return;
				case 3:
					goto IL_BA;
				case 4:
				{
					if (this.SetImpedanceBack2AFR_Improved())
					{
						num = (short)2016149505;
						num2 = (int)((IntPtr)num);
						continue;
					}
					List<AdvancedFixtureCharacterizationConfig>.Enumerator enumerator = this._advFixCharsCfgs.GetEnumerator();
					num = (short)1964965891;
					num2 = (int)((IntPtr)num);
					continue;
				}
				}
				if (this.theAFR.CalRefZ0Option == CalibrationReferenceZ0Option.MeasuredFixtureZ0)
				{
					num = (short)1456734208;
					num = (short)1623851010;
					num2 = (int)((IntPtr)num);
				}
				else
				{
					num = (short)124583940;
					num2 = (int)((IntPtr)num);
				}
			}
			return;
			IL_BA:
			try
			{
				num = (short)1456013326;
				num2 = (int)((IntPtr)num);
				for (;;)
				{
					AdvancedFixtureCharacterizationConfig advancedFixtureCharacterizationConfig;
					switch (num2)
					{
					case 0:
						if (this.theAFR.IsDifferential)
						{
							num = (short)2074017796;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1493041170;
						num2 = (int)((IntPtr)num);
						continue;
					case 1:
					{
						List<AdvancedFixtureCharacterizationConfig>.Enumerator enumerator;
						if (!enumerator.MoveNext())
						{
							num = (short)2093613062;
							num2 = (int)((IntPtr)num);
							continue;
						}
						advancedFixtureCharacterizationConfig = enumerator.Current;
						num = (short)1517617152;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 2:
						advancedFixtureCharacterizationConfig.CalculatedParentFixtureChars.ZSe = advancedFixtureCharacterizationConfig.MeasuredFixtureZ0;
						this.theAFR.CharSettingsChanged();
						num = (short)1151336464;
						num2 = (int)((IntPtr)num);
						continue;
					case 3:
						if (advancedFixtureCharacterizationConfig.IsTCC)
						{
							num = (short)919601159;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_175;
					case 4:
						num = (short)1136263171;
						num2 = (int)((IntPtr)num);
						continue;
					case 6:
						num = (short)1370947597;
						num2 = (int)((IntPtr)num);
						continue;
					case 7:
						num = (short)66715660;
						num2 = (int)((IntPtr)num);
						continue;
					case 8:
					{
						advancedFixtureCharacterizationConfig.CalculatedParentFixtureChars.ZDiff = advancedFixtureCharacterizationConfig.MeasuredFixtureZ0;
						this.theAFR.CharSettingsChanged();
						num = (short)1280726746;
						short num3 = num;
						num = (short)1458198234;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_1A1;
						default:
							num = (short)933953536;
							if (num == 0)
							{
							}
							num = (short)347668485;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 9:
						if (Math.Abs(advancedFixtureCharacterizationConfig.CalculatedParentFixtureChars.ZDiff - advancedFixtureCharacterizationConfig.MeasuredFixtureZ0) > 5E-324)
						{
							num = (short)1700331528;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					case 10:
						goto IL_1A1;
					case 11:
						num = (short)504299529;
						num2 = (int)((IntPtr)num);
						continue;
					case 12:
						if (Math.Abs(advancedFixtureCharacterizationConfig.CalculatedParentFixtureChars.Zcomn - advancedFixtureCharacterizationConfig.MeasuredFixtureZ0) > 5E-324)
						{
							num = (short)942211082;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_175;
					case 13:
						goto IL_3D3;
					case 15:
						if (advancedFixtureCharacterizationConfig.IsTDD)
						{
							num = (short)1274740747;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					case 18:
						if (Math.Abs(advancedFixtureCharacterizationConfig.CalculatedParentFixtureChars.ZSe - advancedFixtureCharacterizationConfig.MeasuredFixtureZ0) > 5E-324)
						{
							num = (short)1129054210;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					num = (short)210960385;
					num2 = (int)((IntPtr)num);
					continue;
					IL_175:
					num = (short)10158095;
					num2 = (int)((IntPtr)num);
					continue;
					IL_1A1:
					advancedFixtureCharacterizationConfig.CalculatedParentFixtureChars.Zcomn = advancedFixtureCharacterizationConfig.MeasuredFixtureZ0;
					this.theAFR.CharSettingsChanged();
					num = (short)1837105169;
					num2 = (int)((IntPtr)num);
				}
				IL_3D3:;
			}
			finally
			{
				List<AdvancedFixtureCharacterizationConfig>.Enumerator enumerator;
				((IDisposable)enumerator).Dispose();
			}
		}

		// Token: 0x06000FD3 RID: 4051 RVA: 0x0010663C File Offset: 0x0010483C
		public void SettingsBack2AFR()
		{
			short num = (short)1071054848;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 1:
					goto IL_70;
				case 2:
					num = (short)1005846529;
					if (num == 0)
					{
					}
					this.SetImpedanceBack2AFR();
					num = (short)1511784449;
					num2 = (int)((IntPtr)num);
					continue;
				}
				if (this.theAFR.IsBandLimitedDevice)
				{
					break;
				}
				num = (short)1875443714;
				num2 = (int)((IntPtr)num);
			}
			for (;;)
			{
				IL_70:
				num = (short)940102971;
				short num3 = num;
				num = (short)335074619;
				switch ((num3 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_A1;
				}
			}
			IL_A1:
			num = (short)144048128;
			if (num == 0)
			{
			}
			num = (short)404291584;
			this.SetGateAndRotationBack2AFR();
		}

		// Token: 0x06000FD4 RID: 4052 RVA: 0x0010670C File Offset: 0x0010490C
		private void UpdateCmdUI_FixtureAB()
		{
			short num;
			while (this.theAFR.IsMultiFixturesCharacterization)
			{
				num = (short)1195967394;
				short num2 = num;
				num = (short)294454178;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					num = (short)89325569;
					if (num == 0)
					{
					}
					num = (short)512425984;
					if (num == 0)
					{
					}
					this.stackpanelFixtureAB.Visibility = Visibility.Collapsed;
					return;
				}
			}
			num = (short)310509568;
			this.stackpanelFixtureAB.Visibility = Visibility.Visible;
			this.UpdateCmdUI_FixtureAB_Standards();
			this.UpdateCmdUI_FixtureAB_AfterLoadOrMeasure();
		}

		// Token: 0x06000FD5 RID: 4053 RVA: 0x001067A8 File Offset: 0x001049A8
		private void UpdateCmdUI_FixtureAB_AfterLoadOrMeasure()
		{
			short num = (short)667025409;
			if (num == 0)
			{
			}
			num = (short)2043019264;
			num = (short)1242169344;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 1:
					if (this.theAFR.AllStandardsMeasured)
					{
						num = (short)521207811;
						num2 = (int)((IntPtr)num);
						continue;
					}
					return;
				case 2:
					return;
				case 3:
					this.expanderAdvancedSettings.IsExpanded = true;
					this.WarningOfStandards();
					this.UpdateUI_TDSettings();
					this.UpdateData_TDSettings();
					num = (short)1075707908;
					num2 = (int)((IntPtr)num);
					continue;
				case 4:
					return;
				}
				if (!this.theAFR.IsMultiFixturesCharacterization)
				{
					num = (short)1001096054;
					short num3 = num;
					num = (short)1087144822;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						num = (short)536805376;
						if (num == 0)
						{
						}
						this.UpdateCmdUI_FixtureAB_Standards_State();
						this.UpdateCmdUI_FixtureAB_CalculatedCharacteristics();
						this.UpdateCmdUI_SaveAllMeasurementsButton();
						this.UpdateCmdUI_Button_Next();
						num = (short)1861550081;
						num2 = (int)((IntPtr)num);
						continue;
					}
				}
				num = (short)1424556034;
				num2 = (int)((IntPtr)num);
			}
		}

		// Token: 0x06000FD6 RID: 4054 RVA: 0x001068EC File Offset: 0x00104AEC
		private void UpdateData_TDSettings()
		{
			short num = (short)400228352;
			switch (num)
			{
			default:
			{
				num = (short)1210908697;
				int num2 = (int)((IntPtr)num);
				double num6;
				for (;;)
				{
					bool flag2;
					double num3;
					switch (num2)
					{
					case 0:
					{
						bool flag;
						if (flag)
						{
							num = (short)92602378;
							num2 = (int)((IntPtr)num);
							continue;
						}
						flag2 = false;
						num = (short)560594966;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 1:
					{
						this.winTDGating = new ExponentialWindow(num3, false);
						float? num4 = new float?(0.5f);
						num = (short)1366294530;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 2:
					{
						bool manualWindowCoefOn;
						if (manualWindowCoefOn)
						{
							num = (short)583139339;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_22F;
					}
					case 3:
					{
						if (flag2)
						{
							num = (short)1366294529;
							num2 = (int)((IntPtr)num);
							continue;
						}
						this.winTDGating = new KaiserWindow(num3, false);
						float? num4 = new float?(5f);
						num = (short)812974100;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 4:
					{
						int manualWindowCoefIndex;
						float? num4 = new float?(TimeDomain.KaiserGateBeta[manualWindowCoefIndex]);
						num = (short)2030895122;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 5:
						if (this.theAFR.IsUseStdNPortsFixture)
						{
							num = (short)590282781;
							num2 = (int)((IntPtr)num);
							continue;
						}
						flag2 = false;
						num = (short)443547654;
						num2 = (int)((IntPtr)num);
						continue;
					case 6:
					case 8:
					case 21:
					case 22:
					case 23:
					{
						float? num4 = null;
						num = (short)1628700698;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 7:
						if (this.theAFR.FixturesNumber == FixturesNumberOption.FixtureA)
						{
							num = (short)365494287;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)855572508;
						num2 = (int)((IntPtr)num);
						continue;
					case 9:
					case 16:
					case 18:
						goto IL_22F;
					case 10:
						flag2 = true;
						num = (short)352190487;
						num2 = (int)((IntPtr)num);
						continue;
					case 11:
					{
						int manualWindowCoefIndex;
						float? num4 = new float?(TimeDomain.GateBeta[manualWindowCoefIndex]);
						num = (short)499253264;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 12:
					{
						num = (short)418447360;
						num = (short)1881604097;
						if (num == 0)
						{
						}
						float? num4 = TimeDomain.TDWinBeta;
						num = (short)925433865;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 13:
					{
						bool flag = false;
						num = (short)141426705;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 14:
						return;
					case 15:
						goto IL_345;
					case 17:
						try
						{
							num = (short)1167261697;
							num2 = (int)((IntPtr)num);
							for (;;)
							{
								switch (num2)
								{
								case 0:
									IL_30F:
									num = (short)1180631042;
									num2 = (int)((IntPtr)num);
									continue;
								case 1:
								{
									num = (short)1087008552;
									short num5 = num;
									num = (short)824471336;
									switch ((num5 == num) ? 1 : 0)
									{
									case 0:
									case 2:
										goto IL_33A;
									default:
										num = (short)1239482368;
										if (num == 0)
										{
										}
										break;
									}
									break;
								}
								case 2:
									goto IL_33A;
								case 3:
								{
									bool flag = true;
									num = (short)639500288;
									num2 = (int)((IntPtr)num);
									continue;
								}
								}
								if (UserSettings.Instance.Tweaks.TwoPortsCharacterization.GateAlgorithm != GatingAlgorithm.plts)
								{
									goto IL_30F;
								}
								num = (short)1585446915;
								num2 = (int)((IntPtr)num);
							}
							IL_33A:
							goto IL_559;
						}
						catch
						{
							goto IL_559;
						}
						goto IL_345;
						IL_559:
						num = (short)2068119552;
						num2 = (int)((IntPtr)num);
						continue;
					case 19:
					{
						float? num4;
						if (num4 != null)
						{
							num = (short)846331931;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_571;
					}
					case 20:
					{
						bool manualWindowCoefOn;
						if (manualWindowCoefOn)
						{
							num = (short)932052996;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_22F;
					}
					case 24:
						goto IL_571;
					case 26:
					{
						if (TimeDomain.TDWinBeta != null)
						{
							num = (short)557449228;
							num2 = (int)((IntPtr)num);
							continue;
						}
						bool manualWindowCoefOn = UserSettings.Instance.Tweaks.ManualWindowCoefOn;
						int manualWindowCoefIndex = UserSettings.Instance.Tweaks.ManualWindowCoefIndex;
						num = (short)1105133571;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 27:
					{
						float? num4;
						num6 = this.winTDGating.CalculateStepRiseTimeFromCoefficient((double)num4.Value);
						num = (short)1267007512;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 28:
						if (this.theAFR.FixturesNumber == FixturesNumberOption.FixtureAB)
						{
							num = (short)493617165;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1412890629;
						num2 = (int)((IntPtr)num);
						continue;
					case 29:
						flag2 = true;
						num = (short)11993109;
						num2 = (int)((IntPtr)num);
						continue;
					}
					if (this.theAFR.IsBandLimitedDevice)
					{
						num = (short)143065102;
						num2 = (int)((IntPtr)num);
						continue;
					}
					double[] freqs = this.theAFR.Worker.Freqs;
					int num7 = freqs.Length;
					double num8 = freqs[0];
					num3 = (freqs[num7 - 1] - num8) * 0.001;
					flag2 = true;
					num = (short)286588935;
					num2 = (int)((IntPtr)num);
					continue;
					IL_22F:
					num6 = 0.0;
					num = (short)1564999699;
					num2 = (int)((IntPtr)num);
					continue;
					IL_345:
					flag2 = false;
					num = (short)877592584;
					num2 = (int)((IntPtr)num);
				}
				return;
				IL_571:
				this._ignoreValueChangedEvent = true;
				this.tBoxSRTime.Text = string.Format("{0:0.0000}", num6);
				return;
			}
			}
		}

		// Token: 0x06000FD7 RID: 4055 RVA: 0x00106EA0 File Offset: 0x001050A0
		private void UpdateCmdUI_FixtureAB_Standards()
		{
			short num = (short)2055929882;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				AFRWorker worker;
				switch (num2)
				{
				case 0:
					this.illus2XThru.IsAAPrime = true;
					num = (short)840368152;
					num2 = (int)((IntPtr)num);
					continue;
				case 1:
					goto IL_D8;
				case 2:
				{
					FixtureStandard std2XThru = worker.Std2XThru;
					this.stackPanel2XThru.Visibility = Visibility.Visible;
					this.illus2XThru.IsSingleEnded = this.theAFR.IsSingleEnded;
					this.illus2XThru.CorrectMatch = this.theAFR.CorrectMatch;
					this.illus2XThru.CorrectLength = this.theAFR.CorrectLength;
					this.illus2XThru.IsZeroThru = this.theAFR.IsUserSetZeroThruBetweenLeftRightFixtures;
					num = (short)1197342739;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 3:
					if (worker.IsStdSecond2XThruUsed)
					{
						num = (short)1968504843;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_377;
				case 4:
					if (worker.IsStd2XThruUsed)
					{
						num = (short)122617858;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				case 5:
					if (worker.IsStdBOpenUsed)
					{
						num = (short)1145307145;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_361;
				case 6:
				{
					FixtureStandard stdAOpen = worker.StdAOpen;
					this.stackPanelFixtureAOpen.Visibility = Visibility.Visible;
					this.illusFixtureAOpen.IsSingleEnded = this.theAFR.IsSingleEnded;
					this.illusFixtureAOpen.IsShort = false;
					this.illusFixtureAOpen.IsOpen = true;
					this.illusFixtureAOpen.Update();
					num = (short)486801421;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 7:
					num = (short)1990066176;
					if (worker.IsStdAShortUsed)
					{
						num = (short)396296210;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_278;
				case 8:
					this.illusFixturedDut.IsOnePort = (this.theAFR.IsOnlyOneFixture && this.theAFR.GatingOnDutMeasurement);
					num = (short)50921499;
					num2 = (int)((IntPtr)num);
					continue;
				case 9:
				{
					FixtureStandard stdBOpen = worker.StdBOpen;
					this.stackPanelFixtureBOpen.Visibility = Visibility.Visible;
					this.illusFixtureBOpen.IsSingleEnded = this.theAFR.IsSingleEnded;
					this.illusFixtureBOpen.CorrectMatch = this.theAFR.CorrectMatch;
					this.illusFixtureBOpen.CorrectLength = this.theAFR.CorrectLength;
					this.illusFixtureBOpen.IsShort = false;
					this.illusFixtureBOpen.IsOpen = true;
					this.illusFixtureBOpen.Update();
					num = (short)1979842576;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 10:
					goto IL_111;
				case 11:
				{
					FixtureStandard stdSecond2XThru = worker.StdSecond2XThru;
					this.stackPanel2nd2XThru.Visibility = Visibility.Visible;
					this.illus2nd2XThru.IsSingleEnded = this.theAFR.IsSingleEnded;
					this.illus2nd2XThru.CorrectMatch = this.theAFR.CorrectMatch;
					this.illus2nd2XThru.CorrectLength = this.theAFR.CorrectLength;
					this.illus2nd2XThru.IsZeroThru = this.theAFR.IsUserSetZeroThruBetweenLeftRightFixtures;
					this.illus2nd2XThru.Update();
					num = (short)1325924367;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 12:
					if (worker.IsStdAOpenUsed)
					{
						num = (short)1598226438;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_3A6;
				case 13:
					goto IL_3A6;
				case 14:
					num = (short)97845249;
					if (num != 0)
					{
						goto IL_236;
					}
					goto IL_236;
				case 15:
					goto IL_377;
				case 16:
					goto IL_361;
				case 17:
					goto IL_33F;
				case 18:
				{
					FixtureStandard stdAShort = worker.StdAShort;
					this.stackPanelFixtureAShort.Visibility = Visibility.Visible;
					this.illusFixtureAShort.IsSingleEnded = this.theAFR.IsSingleEnded;
					this.illusFixtureAShort.IsShort = true;
					this.illusFixtureAShort.IsOpen = false;
					this.illusFixtureAShort.Update();
					num = (short)2095317013;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 19:
					if (this.theAFR.IsOnlyOneFixture)
					{
						num = (short)733937664;
						num2 = (int)((IntPtr)num);
						continue;
					}
					this.illus2XThru.IsAAPrime = this.theAFR.UseStdSecond2XThru;
					num = (short)1286930446;
					num2 = (int)((IntPtr)num);
					continue;
				case 20:
					goto IL_784;
				case 21:
					goto IL_278;
				case 22:
					return;
				case 23:
					if (worker.IsStdFixturedDutUsed)
					{
						num = (short)529989657;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_784;
				case 24:
					goto IL_236;
				case 25:
				{
					FixtureStandard stdFixturedDut = worker.StdFixturedDut;
					this.stackPanelFixturedDut.Visibility = Visibility.Visible;
					this.illusFixturedDut.IsSingleEnded = this.theAFR.IsSingleEnded;
					this.illusFixturedDut.CorrectMatch = this.theAFR.CorrectMatch;
					this.illusFixturedDut.CorrectLength = this.theAFR.CorrectLength;
					num = (short)1688469512;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 26:
					goto IL_132;
				case 27:
					if (this.theAFR.IsOnlyOneFixture)
					{
						num = (short)1711669265;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_111;
				case 28:
					if (worker.IsStdBShortUsed)
					{
						num = (short)203227166;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_D8;
				case 29:
					break;
				case 30:
				{
					FixtureStandard stdBShort = worker.StdBShort;
					this.stackPanelFixtureBShort.Visibility = Visibility.Visible;
					this.illusFixtureBShort.IsSingleEnded = this.theAFR.IsSingleEnded;
					this.illusFixtureBShort.CorrectMatch = this.theAFR.CorrectMatch;
					this.illusFixtureBShort.CorrectLength = this.theAFR.CorrectLength;
					this.illusFixtureBShort.IsShort = true;
					this.illusFixtureBOpen.IsOpen = false;
					this.illusFixtureBShort.Update();
					num = (short)90046465;
					num2 = (int)((IntPtr)num);
					continue;
				}
				default:
					goto IL_132;
				}
				num = (short)736493571;
				num2 = (int)((IntPtr)num);
				continue;
				IL_D8:
				num = (short)2115108887;
				num2 = (int)((IntPtr)num);
				continue;
				IL_111:
				this.illusFixturedDut.Update();
				num = (short)1612578836;
				num2 = (int)((IntPtr)num);
				continue;
				IL_132:
				if (this.theAFR.IsMultiFixturesCharacterization)
				{
					num = (short)60882966;
					num2 = (int)((IntPtr)num);
					continue;
				}
				this.stackPanel2XThru.Visibility = Visibility.Collapsed;
				this.stackPanel2nd2XThru.Visibility = Visibility.Collapsed;
				this.stackPanelFixtureAOpen.Visibility = Visibility.Collapsed;
				this.stackPanelFixtureAShort.Visibility = Visibility.Collapsed;
				this.stackPanelFixtureBOpen.Visibility = Visibility.Collapsed;
				this.stackPanelFixtureBShort.Visibility = Visibility.Collapsed;
				this.stackPanelFixturedDut.Visibility = Visibility.Collapsed;
				worker = this.theAFR.Worker;
				num = (short)340525060;
				num2 = (int)((IntPtr)num);
				continue;
				IL_236:
				this.illus2XThru.Update();
				num = (short)624033821;
				num2 = (int)((IntPtr)num);
				continue;
				IL_278:
				num = (short)1109327877;
				num2 = (int)((IntPtr)num);
				continue;
				IL_33F:
				this.illusFixturedDut.IsAAPrime = true;
				num = (short)922681354;
				num2 = (int)((IntPtr)num);
				continue;
				IL_3A6:
				num = (short)764607343;
				short num3 = num;
				num = (short)1044249455;
				switch ((num3 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_33F;
				default:
					num = (short)985399296;
					if (num == 0)
					{
					}
					num = (short)474546183;
					num2 = (int)((IntPtr)num);
					continue;
				}
				IL_361:
				num = (short)1303773212;
				num2 = (int)((IntPtr)num);
				continue;
				IL_377:
				num = (short)1831665676;
				num2 = (int)((IntPtr)num);
			}
			return;
			IL_784:
			this.UpdateCmdUI_FixtureAB_Standards_State();
		}

		// Token: 0x06000FD8 RID: 4056 RVA: 0x00107638 File Offset: 0x00105838
		private void UpdateCmdUI_FixtureAB_Standards_State()
		{
			short num = (short)14483456;
			switch (num)
			{
			default:
			{
				num = (short)139067446;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					AFRWorker worker;
					switch (num2)
					{
					case 0:
					case 11:
						goto IL_73B;
					case 1:
						num = (short)402849807;
						num2 = (int)((IntPtr)num);
						continue;
					case 2:
					{
						FixtureStandard stdAShort;
						if (stdAShort.DataState == FixtureStandardDataOption.NotSpecified)
						{
							num = (short)601751586;
							num2 = (int)((IntPtr)num);
							continue;
						}
						this.imgCheckFixtureAShort.Visibility = Visibility.Visible;
						num = (short)333316132;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 3:
						num = (short)825950261;
						num2 = (int)((IntPtr)num);
						continue;
					case 4:
					case 28:
					case 29:
					case 32:
						num = (short)1454637103;
						num2 = (int)((IntPtr)num);
						continue;
					case 5:
						if (worker.IsStdAShortUsed)
						{
							num = (short)1161887783;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_689;
					case 6:
					{
						FixtureStandardDataOption dataState;
						switch (dataState)
						{
						case FixtureStandardDataOption.NotSpecified:
							this.textBoxFixtureAOpen.Text = string.Empty;
							num = (short)3080230;
							num2 = (int)((IntPtr)num);
							continue;
						case FixtureStandardDataOption.Loaded:
						{
							FixtureStandard stdAOpen;
							this.textBoxFixtureAOpen.Text = stdAOpen.LoadedFilePath;
							num = (short)2003566652;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case FixtureStandardDataOption.Measured:
							this.textBoxFixtureAOpen.Text = "Measured";
							num = (short)1646788625;
							num2 = (int)((IntPtr)num);
							continue;
						default:
							num = (short)1585643521;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 7:
					case 16:
					case 48:
					case 75:
						num = (short)1895825433;
						num2 = (int)((IntPtr)num);
						continue;
					case 8:
					case 36:
						goto IL_689;
					case 9:
					{
						FixtureStandardDataOption dataState;
						switch (dataState)
						{
						case FixtureStandardDataOption.NotSpecified:
							this.textBoxFixturedDut.Text = string.Empty;
							num = (short)1955004477;
							num2 = (int)((IntPtr)num);
							continue;
						case FixtureStandardDataOption.Loaded:
						{
							FixtureStandard stdFixturedDut;
							this.textBoxFixturedDut.Text = stdFixturedDut.LoadedFilePath;
							num = (short)1625817129;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case FixtureStandardDataOption.Measured:
							num = (short)156237824;
							this.textBoxFixturedDut.Text = "Measured";
							num = (short)172687402;
							num2 = (int)((IntPtr)num);
							continue;
						default:
							num = (short)1880621108;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 10:
					{
						FixtureStandardDataOption dataState;
						switch (dataState)
						{
						case FixtureStandardDataOption.NotSpecified:
							this.textBoxFixtureBOpen.Text = string.Empty;
							num = (short)238813213;
							num2 = (int)((IntPtr)num);
							continue;
						case FixtureStandardDataOption.Loaded:
						{
							FixtureStandard stdBOpen;
							this.textBoxFixtureBOpen.Text = stdBOpen.LoadedFilePath;
							num = (short)407306272;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case FixtureStandardDataOption.Measured:
							this.textBoxFixtureBOpen.Text = "Measured";
							num = (short)1336934428;
							num2 = (int)((IntPtr)num);
							continue;
						default:
							num = (short)476119124;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 12:
					case 23:
					case 26:
					case 78:
						num = (short)1061093378;
						num2 = (int)((IntPtr)num);
						continue;
					case 13:
					{
						FixtureStandard std2XThru;
						if (std2XThru.DataState == FixtureStandardDataOption.NotSpecified)
						{
							num = (short)1937178648;
							num2 = (int)((IntPtr)num);
							continue;
						}
						this.imgCheck2XThru.Visibility = Visibility.Visible;
						num = (short)402456641;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 14:
						if (worker.IsStdFixturedDutUsed)
						{
							num = (short)1935867962;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return;
					case 15:
					case 17:
					case 38:
					case 60:
						num = (short)1153368147;
						num2 = (int)((IntPtr)num);
						continue;
					case 18:
					case 44:
						break;
					case 19:
						if (worker.IsStdBOpenUsed)
						{
							num = (short)2006777883;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_1DF;
					case 20:
						return;
					case 21:
						num = (short)1826226239;
						num2 = (int)((IntPtr)num);
						continue;
					case 22:
					{
						FixtureStandardDataOption dataState;
						switch (dataState)
						{
						case FixtureStandardDataOption.NotSpecified:
							this.textBoxFixtureBShort.Text = string.Empty;
							num = (short)972423214;
							num2 = (int)((IntPtr)num);
							continue;
						case FixtureStandardDataOption.Loaded:
						{
							FixtureStandard stdBShort;
							this.textBoxFixtureBShort.Text = stdBShort.LoadedFilePath;
							num = (short)109707341;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case FixtureStandardDataOption.Measured:
							this.textBoxFixtureBShort.Text = "Measured";
							num = (short)85196881;
							num2 = (int)((IntPtr)num);
							continue;
						default:
							num = (short)804192259;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 24:
						this.imgCheck2XThru.Visibility = Visibility.Hidden;
						num = (short)1592000576;
						num2 = (int)((IntPtr)num);
						continue;
					case 25:
					{
						FixtureStandard stdSecond2XThru;
						if (stdSecond2XThru.DataState == FixtureStandardDataOption.NotSpecified)
						{
							num = (short)1577123912;
							num2 = (int)((IntPtr)num);
							continue;
						}
						this.imgCheck2nd2XThru.Visibility = Visibility.Visible;
						num = (short)679739410;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 27:
					{
						FixtureStandard stdBOpen = worker.StdBOpen;
						FixtureStandardDataOption dataState = stdBOpen.DataState;
						num = (short)1699676170;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 30:
					case 35:
					case 63:
					case 67:
						num = (short)2134376461;
						num2 = (int)((IntPtr)num);
						continue;
					case 31:
					{
						if (!worker.IsStdAOpenUsed)
						{
							goto IL_73B;
						}
						num = (short)481495619;
						short num3 = num;
						num = (short)167643715;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_689;
						default:
							num = (short)968163328;
							if (num == 0)
							{
							}
							num = (short)319619138;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 33:
					case 41:
					case 42:
					case 61:
						num = (short)1508311080;
						num2 = (int)((IntPtr)num);
						continue;
					case 34:
						this.imgCheckFixtureAShort.Visibility = Visibility.Hidden;
						num = (short)1410924552;
						num2 = (int)((IntPtr)num);
						continue;
					case 37:
						this.imgCheckFixtureBShort.Visibility = Visibility.Hidden;
						num = (short)1651966011;
						num2 = (int)((IntPtr)num);
						continue;
					case 39:
					{
						FixtureStandard stdAShort = worker.StdAShort;
						FixtureStandardDataOption dataState = stdAShort.DataState;
						num = (short)2119368753;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 40:
					{
						FixtureStandard stdFixturedDut;
						if (stdFixturedDut.DataState == FixtureStandardDataOption.NotSpecified)
						{
							num = (short)2120941642;
							num2 = (int)((IntPtr)num);
							continue;
						}
						this.imgCheckFixturedDut.Visibility = Visibility.Visible;
						num = (short)1819803668;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 43:
					{
						FixtureStandardDataOption dataState;
						switch (dataState)
						{
						case FixtureStandardDataOption.NotSpecified:
							this.textBox2nd2XThru.Text = string.Empty;
							num = (short)873005104;
							num2 = (int)((IntPtr)num);
							continue;
						case FixtureStandardDataOption.Loaded:
						{
							FixtureStandard stdSecond2XThru;
							this.textBox2nd2XThru.Text = stdSecond2XThru.LoadedFilePath;
							num = (short)1435762704;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case FixtureStandardDataOption.Measured:
							this.textBox2nd2XThru.Text = "Measured";
							num = (short)1569718279;
							num2 = (int)((IntPtr)num);
							continue;
						default:
							num = (short)79822916;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 45:
					{
						FixtureStandardDataOption dataState;
						switch (dataState)
						{
						case FixtureStandardDataOption.NotSpecified:
							this.textBox2XThru.Text = string.Empty;
							num = (short)996016195;
							num2 = (int)((IntPtr)num);
							continue;
						case FixtureStandardDataOption.Loaded:
						{
							FixtureStandard std2XThru;
							this.textBox2XThru.Text = std2XThru.LoadedFilePath;
							num = (short)786890782;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case FixtureStandardDataOption.Measured:
							this.textBox2XThru.Text = "Measured";
							num = (short)1801977891;
							num2 = (int)((IntPtr)num);
							continue;
						default:
							num = (short)638713877;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 46:
					case 53:
					case 77:
					case 81:
						num = (short)1655570501;
						num2 = (int)((IntPtr)num);
						continue;
					case 47:
					{
						FixtureStandard stdBOpen;
						if (stdBOpen.DataState == FixtureStandardDataOption.NotSpecified)
						{
							num = (short)1397030967;
							num2 = (int)((IntPtr)num);
							continue;
						}
						this.imgCheckFixtureBOpen.Visibility = Visibility.Visible;
						num = (short)1249247283;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 49:
					{
						FixtureStandardDataOption dataState;
						switch (dataState)
						{
						case FixtureStandardDataOption.NotSpecified:
							this.textBoxFixtureAShort.Text = string.Empty;
							num = (short)1513226266;
							num2 = (int)((IntPtr)num);
							continue;
						case FixtureStandardDataOption.Loaded:
						{
							FixtureStandard stdAShort;
							this.textBoxFixtureAShort.Text = stdAShort.LoadedFilePath;
							num = (short)2146107415;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case FixtureStandardDataOption.Measured:
							this.textBoxFixtureAShort.Text = "Measured";
							num = (short)1485766668;
							num2 = (int)((IntPtr)num);
							continue;
						default:
							num = (short)1511981112;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 50:
						if (worker.IsStdBShortUsed)
						{
							num = (short)142737470;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_2E3;
					case 51:
					case 70:
						goto IL_1DF;
					case 52:
						num = (short)2132607009;
						num2 = (int)((IntPtr)num);
						continue;
					case 54:
						goto IL_35B;
					case 55:
						this.imgCheckFixtureBOpen.Visibility = Visibility.Hidden;
						num = (short)1492516934;
						num2 = (int)((IntPtr)num);
						continue;
					case 56:
						num = (short)177143886;
						num2 = (int)((IntPtr)num);
						continue;
					case 57:
					case 59:
						goto IL_2E3;
					case 58:
					{
						FixtureStandard stdFixturedDut = worker.StdFixturedDut;
						FixtureStandardDataOption dataState = stdFixturedDut.DataState;
						num = (short)812449801;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 62:
					{
						FixtureStandard stdBShort = worker.StdBShort;
						FixtureStandardDataOption dataState = stdBShort.DataState;
						num = (short)2098790422;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 64:
					case 65:
						goto IL_12F;
					case 66:
					{
						FixtureStandard stdAOpen = worker.StdAOpen;
						FixtureStandardDataOption dataState = stdAOpen.DataState;
						num = (short)1255473158;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 68:
						num = (short)640090187;
						num2 = (int)((IntPtr)num);
						continue;
					case 69:
					{
						FixtureStandard stdBShort;
						if (stdBShort.DataState == FixtureStandardDataOption.NotSpecified)
						{
							num = (short)519962661;
							num2 = (int)((IntPtr)num);
							continue;
						}
						this.imgCheckFixtureBShort.Visibility = Visibility.Visible;
						num = (short)502464569;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 71:
						this.imgCheckFixtureAOpen.Visibility = Visibility.Hidden;
						num = (short)1719402507;
						num2 = (int)((IntPtr)num);
						continue;
					case 72:
						this.imgCheck2nd2XThru.Visibility = Visibility.Hidden;
						num = (short)1488584748;
						num2 = (int)((IntPtr)num);
						continue;
					case 73:
					{
						FixtureStandard stdSecond2XThru = worker.StdSecond2XThru;
						FixtureStandardDataOption dataState = stdSecond2XThru.DataState;
						num = (short)1037893675;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 74:
						goto IL_CE7;
					case 76:
						return;
					case 79:
						if (worker.IsStd2XThruUsed)
						{
							num = (short)732823634;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_12F;
					case 80:
						if (worker.IsStdSecond2XThruUsed)
						{
							num = (short)324730953;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					case 82:
					{
						FixtureStandard std2XThru = worker.Std2XThru;
						FixtureStandardDataOption dataState = std2XThru.DataState;
						num = (short)100532225;
						if (num == 0)
						{
						}
						num = (short)640090157;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 83:
					{
						FixtureStandard stdAOpen;
						if (stdAOpen.DataState == FixtureStandardDataOption.NotSpecified)
						{
							num = (short)1645084743;
							num2 = (int)((IntPtr)num);
							continue;
						}
						this.imgCheckFixtureAOpen.Visibility = Visibility.Visible;
						num = (short)2015690752;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 84:
						num = (short)2001403908;
						num2 = (int)((IntPtr)num);
						continue;
					default:
						goto IL_35B;
					}
					num = (short)268566559;
					num2 = (int)((IntPtr)num);
					continue;
					IL_12F:
					num = (short)151650384;
					num2 = (int)((IntPtr)num);
					continue;
					IL_1DF:
					num = (short)1607794738;
					num2 = (int)((IntPtr)num);
					continue;
					IL_2E3:
					num = (short)1496645646;
					num2 = (int)((IntPtr)num);
					continue;
					IL_35B:
					if (this.theAFR.IsMultiFixturesCharacterization)
					{
						num = (short)1112277068;
						num2 = (int)((IntPtr)num);
						continue;
					}
					worker = this.theAFR.Worker;
					num = (short)753205327;
					num2 = (int)((IntPtr)num);
					continue;
					IL_689:
					num = (short)1076494355;
					num2 = (int)((IntPtr)num);
					continue;
					IL_73B:
					num = (short)764542981;
					num2 = (int)((IntPtr)num);
				}
				return;
				IL_CE7:
				this.imgCheckFixturedDut.Visibility = Visibility.Hidden;
				return;
			}
			}
		}

		// Token: 0x06000FD9 RID: 4057 RVA: 0x0010833C File Offset: 0x0010653C
		private void UpdateCmdUI_FixtureAB_CalculatedCharacteristics()
		{
			short num = (short)2070675459;
			int num2 = (int)((IntPtr)num);
			CalculatedFixtureCharacteristics fixtureBChars;
			CalculatedFixtureCharacteristics fixtureAChars;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					fixtureBChars = this.theAFR.CalculatedFixtureChars[FixtureNames.FixtureB];
					num = (short)79364107;
					num2 = (int)((IntPtr)num);
					continue;
				case 1:
				{
					num = (short)504023057;
					short num3 = num;
					num = (short)306956305;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						num = (short)1134690304;
						if (num == 0)
						{
						}
						if (this.theAFR.Worker.HaveAllStdsLoadedOrMeasured())
						{
							num = (short)47382538;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_224;
					}
					break;
				}
				case 2:
					num = (short)1325989889;
					num2 = (int)((IntPtr)num);
					continue;
				case 3:
					goto IL_10A;
				case 4:
					this.scrollbarCalcdFixChars.Visibility = Visibility.Collapsed;
					fixtureAChars = this.theAFR.CalculatedFixtureChars[FixtureNames.FixtureA];
					fixtureBChars = null;
					num = (short)43515913;
					num2 = (int)((IntPtr)num);
					continue;
				case 5:
					return;
				case 6:
					if (!this.theAFR.IsMultiFixturesCharacterization)
					{
						num = (short)1474494472;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				case 7:
					goto IL_21A;
				case 8:
					if (this.theAFR.Worker != null)
					{
						num = (short)181993474;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_224;
				case 9:
					if (this.theAFR.CalculatedFixtureChars.Contains(FixtureNames.FixtureB))
					{
						num = (short)1593180160;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_231;
				case 10:
					num = (short)742391809;
					if (num == 0)
					{
					}
					this.gridCalculatedFixtureChars.Visibility = Visibility.Visible;
					num = (short)780140548;
					num2 = (int)((IntPtr)num);
					continue;
				case 11:
					goto IL_231;
				default:
					goto IL_10A;
				}
				num = (short)655556613;
				num2 = (int)((IntPtr)num);
				continue;
				IL_10A:
				if (!base.IsInitialized)
				{
					num = (short)1492582407;
					num2 = (int)((IntPtr)num);
				}
				else
				{
					num = (short)162529286;
					num2 = (int)((IntPtr)num);
				}
			}
			return;
			IL_21A:
			num = (short)644808704;
			return;
			IL_224:
			this.gridCalculatedFixtureChars.Visibility = Visibility.Hidden;
			return;
			IL_231:
			UCtrlCalculatedFixtureChar uctrlCalculatedFixtureChar = this.uctrlCalculatedFixtureChars;
			uctrlCalculatedFixtureChar.FixtureAChars = fixtureAChars;
			uctrlCalculatedFixtureChar.FixtureBChars = fixtureBChars;
			uctrlCalculatedFixtureChar.theAFR = this.theAFR;
			uctrlCalculatedFixtureChar.Update();
		}

		// Token: 0x06000FDA RID: 4058 RVA: 0x001085A0 File Offset: 0x001067A0
		private bool CheckDCPoint(AFRWorker worker, string fileName)
		{
			short num = (short)630915073;
			if (num == 0)
			{
			}
			num = (short)449563626;
			short num2 = num;
			num = (short)1031719914;
			switch (num2 == num)
			{
			default:
				num = (short)350420992;
				break;
			case true:
				break;
			}
			num = (short)1423310848;
			if (num == 0)
			{
			}
			bool flag = worker.ContainDCPoint(fileName);
			if (flag)
			{
				MessageBox.Show("Data file contains DC point, please remove manually!", "DC Point Warning:", MessageBoxButton.OK, MessageBoxImage.Exclamation);
			}
			return flag;
		}

		// Token: 0x06000FDB RID: 4059 RVA: 0x00108628 File Offset: 0x00106828
		private void Button_Load_2XThru_Click(object sender, RoutedEventArgs e)
		{
			short num = (short)2114519040;
			switch (num)
			{
			default:
			{
				num = (short)2114191361;
				if (num != 0)
				{
				}
				string text;
				for (;;)
				{
					text = string.Empty;
					num = (short)1656291328;
					num = (short)731906049;
					int num2 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_11F;
						case 1:
							if (this.theAFR.RunningMode == RunningModeOption.OnPLTS)
							{
								num = (short)992739331;
								num2 = (int)((IntPtr)num);
								continue;
							}
							text = "Load Thru Standard Data";
							num = (short)1812987908;
							num2 = (int)((IntPtr)num);
							continue;
						case 2:
						case 4:
							goto IL_35;
						case 3:
						{
							num = (short)399829958;
							short num3 = num;
							num = (short)1689512902;
							switch ((num3 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_35;
							default:
								num = (short)842268672;
								if (num == 0)
								{
								}
								text = "Load 2X Thru Standard Data";
								num = (short)1114767362;
								num2 = (int)((IntPtr)num);
								continue;
							}
							break;
						}
						}
						break;
						IL_35:
						num = (short)1378484224;
						num2 = (int)((IntPtr)num);
					}
				}
				IL_11F:
				try
				{
					for (;;)
					{
						AFRWorker worker = this.theAFR.Worker;
						num = (short)1422458881;
						int num2 = (int)((IntPtr)num);
						for (;;)
						{
							string text2;
							switch (num2)
							{
							case 0:
							{
								if (string.IsNullOrWhiteSpace(text2))
								{
									num = (short)742653954;
									num2 = (int)((IntPtr)num);
									continue;
								}
								string extension = Path.GetExtension(text2);
								worker.ThruStdFileExtension = extension;
								num = (short)2084175880;
								num2 = (int)((IntPtr)num);
								continue;
							}
							case 1:
								if (worker is AFRDifferentialWorker)
								{
									num = (short)1278541829;
									num2 = (int)((IntPtr)num);
									continue;
								}
								goto IL_1A2;
							case 2:
								num = (short)337510409;
								num2 = (int)((IntPtr)num);
								continue;
							case 3:
								goto IL_1A2;
							case 4:
							{
								string extension;
								AFRDifferentialWorker.PrevThruStdFileExtension = extension;
								num = (short)822935559;
								num2 = (int)((IntPtr)num);
								continue;
							}
							case 5:
								worker.ThruStdFileExtension = AFRDifferentialWorker.PrevThruStdFileExtension;
								num = (short)932773891;
								num2 = (int)((IntPtr)num);
								continue;
							case 6:
								goto IL_28A;
							case 7:
								goto IL_145;
							case 8:
								if (worker is AFRDifferentialWorker)
								{
									num = (short)1187184644;
									num2 = (int)((IntPtr)num);
									continue;
								}
								goto IL_145;
							case 9:
								goto IL_28C;
							}
							break;
							IL_145:
							this.Load2XThru(text2);
							num = (short)1407123462;
							num2 = (int)((IntPtr)num);
							continue;
							IL_1A2:
							text2 = this.theWindow.OpenFile(text, worker.ThruStdFileExtension, worker.ThruStdFileFilter);
							num = (short)1942028288;
							num2 = (int)((IntPtr)num);
						}
					}
					IL_28A:
					IL_28C:;
				}
				catch (Exception ex)
				{
					string message = text + " Failed: " + ex.Message;
					MessageBoxEx.Show(Window.GetWindow(this), message, "", MessageBoxButton.OK, MessageBoxImage.Asterisk, -1.0, -1.0);
				}
				return;
			}
			}
		}

		// Token: 0x06000FDC RID: 4060 RVA: 0x00108920 File Offset: 0x00106B20
		private void Load2XThru(string fileName)
		{
			AFRWorker worker = this.theAFR.Worker;
			string extension = Path.GetExtension(fileName);
			worker.ThruStdFileExtension = extension;
			this.LoadingFixtureName = new FixtureNames?(FixtureNames.Thru);
			this.LoadingFixtureStandardType = new StandardTypes?(StandardTypes.Std2xThru);
			this.LoadingFixtureIllustration = this.illus2XThru.Clone();
			if (this.CheckDCPoint(worker, fileName))
			{
				short num;
				for (;;)
				{
					num = (short)1651834881;
					if (num != 0)
					{
					}
					num = (short)1915416922;
					short num2 = num;
					num = (short)1790046554;
					switch ((num2 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					}
					break;
				}
				num = (short)716046336;
				num = (short)770375680;
				if (num == 0)
				{
				}
				return;
			}
			worker.LoadStd2XThru(fileName, new Action<RemapPortsArgs>(this.Remap_Ports_Of));
			this.Std_Loaded_or_Measured(null);
		}

		// Token: 0x06000FDD RID: 4061 RVA: 0x001089F8 File Offset: 0x00106BF8
		private void Button_Meas_2XThru_Click(object sender, RoutedEventArgs e)
		{
			short num;
			try
			{
				num = (short)740098048;
				switch (num)
				{
				default:
				{
					num = (short)2123180194;
					short num2 = num;
					num = (short)2076911778;
					int num3;
					switch ((num2 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						IL_EB:
						this.Std_Loaded_or_Measured(null);
						num = (short)207814656;
						num3 = (int)((IntPtr)num);
						break;
					default:
						num = (short)1330905088;
						if (num != 0)
						{
							goto IL_AA;
						}
						goto IL_AA;
					}
					bool? flag;
					for (;;)
					{
						IL_60:
						switch (num3)
						{
						case 0:
							goto IL_96;
						case 1:
							goto IL_EB;
						case 2:
							if (flag.GetValueOrDefault())
							{
								num = (short)290455553;
								num3 = (int)((IntPtr)num);
								continue;
							}
							goto IL_96;
						case 3:
							goto IL_109;
						}
						break;
						IL_96:
						num = (short)72941571;
						num3 = (int)((IntPtr)num);
					}
					goto IL_AA;
					IL_109:
					break;
					IL_AA:
					flag = new WndMeasure(this.theAFR, FixtureNames.Thru, StandardTypes.Std2xThru, this.illus2XThru.Clone())
					{
						Owner = Window.GetWindow(this)
					}.ShowDialog();
					num = (short)1124073474;
					num3 = (int)((IntPtr)num);
					goto IL_60;
				}
				}
			}
			catch (Exception ex)
			{
				string str = string.Empty;
				if (this.theAFR.RunningMode == RunningModeOption.OnPLTS)
				{
					num = (short)1132789761;
					if (num == 0)
					{
					}
					str = "Measure 2X Thru Standard";
				}
				else
				{
					str = "Measure Thru Standard";
				}
				string message = str + " Failed: " + ex.Message;
				MessageBoxEx.Show(Window.GetWindow(this), message, "", MessageBoxButton.OK, MessageBoxImage.Asterisk, -1.0, -1.0);
			}
			num = (short)1083768832;
		}

		// Token: 0x06000FDE RID: 4062 RVA: 0x00108BA4 File Offset: 0x00106DA4
		private void Button_Load_2nd2XThru_Click(object sender, RoutedEventArgs e)
		{
			short num = (short)1399980033;
			if (num == 0)
			{
			}
			num = (short)509083648;
			switch (num)
			{
			}
			string text;
			for (;;)
			{
				text = string.Empty;
				num = (short)617152512;
				num = (short)880082945;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_11C;
					case 1:
						if (this.theAFR.RunningMode == RunningModeOption.OnPLTS)
						{
							num = (short)1878327299;
							num2 = (int)((IntPtr)num);
							continue;
						}
						text = "Load Second Thru Standard Data";
						num = (short)92995588;
						num2 = (int)((IntPtr)num);
						continue;
					case 2:
					case 4:
						goto IL_32;
					case 3:
					{
						num = (short)286385907;
						short num3 = num;
						num = (short)483976947;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_32;
						default:
							num = (short)467533824;
							if (num == 0)
							{
							}
							text = "Load Second 2X Thru Standard Data";
							num = (short)971898882;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					}
					break;
					IL_32:
					num = (short)1125908480;
					num2 = (int)((IntPtr)num);
				}
			}
			IL_11C:
			try
			{
				for (;;)
				{
					AFRWorker worker = this.theAFR.Worker;
					num = (short)618921985;
					int num2 = (int)((IntPtr)num);
					for (;;)
					{
						string text2;
						switch (num2)
						{
						case 0:
						{
							if (string.IsNullOrWhiteSpace(text2))
							{
								num = (short)1148518402;
								num2 = (int)((IntPtr)num);
								continue;
							}
							string extension = Path.GetExtension(text2);
							worker.ThruStdFileExtension = extension;
							num = (short)1507131400;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 1:
							if (worker is AFRDifferentialWorker)
							{
								num = (short)354680837;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_19F;
						case 2:
							num = (short)729481225;
							num2 = (int)((IntPtr)num);
							continue;
						case 3:
							goto IL_19F;
						case 4:
						{
							string extension;
							AFRDifferentialWorker.PrevThruStdFileExtension = extension;
							num = (short)1099956231;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 5:
							worker.ThruStdFileExtension = AFRDifferentialWorker.PrevThruStdFileExtension;
							num = (short)1094778883;
							num2 = (int)((IntPtr)num);
							continue;
						case 6:
							goto IL_287;
						case 7:
							goto IL_142;
						case 8:
							if (worker is AFRDifferentialWorker)
							{
								num = (short)2070937604;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_142;
						case 9:
							goto IL_289;
						}
						break;
						IL_142:
						this.Load2nd2XThru(text2);
						num = (short)2080571398;
						num2 = (int)((IntPtr)num);
						continue;
						IL_19F:
						text2 = this.theWindow.OpenFile(text, worker.ThruStdFileExtension, worker.ThruStdFileFilter);
						num = (short)1242890240;
						num2 = (int)((IntPtr)num);
					}
				}
				IL_287:
				IL_289:;
			}
			catch (Exception ex)
			{
				string message = text + " Failed: " + ex.Message;
				MessageBoxEx.Show(Window.GetWindow(this), message, "", MessageBoxButton.OK, MessageBoxImage.Asterisk, -1.0, -1.0);
			}
		}

		// Token: 0x06000FDF RID: 4063 RVA: 0x00108E98 File Offset: 0x00107098
		private void Load2nd2XThru(string fileName)
		{
			AFRWorker worker = this.theAFR.Worker;
			string extension = Path.GetExtension(fileName);
			worker.ThruStdFileExtension = extension;
			this.LoadingFixtureName = new FixtureNames?(FixtureNames.Thru);
			this.LoadingFixtureStandardType = new StandardTypes?(StandardTypes.Std2nd2xThru);
			this.LoadingFixtureIllustration = this.illus2nd2XThru.Clone();
			if (this.CheckDCPoint(worker, fileName))
			{
				short num;
				for (;;)
				{
					num = (short)1062488229;
					short num2 = num;
					num = (short)544426149;
					switch ((num2 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_7E;
					}
				}
				IL_7E:
				num = (short)1355284481;
				if (num == 0)
				{
				}
				num = (short)201064448;
				num = (short)1217658880;
				if (num == 0)
				{
				}
				return;
			}
			worker.LoadStdSecond2XThru(fileName, new Action<RemapPortsArgs>(this.Remap_Ports_Of));
			this.Std_Loaded_or_Measured(null);
		}

		// Token: 0x06000FE0 RID: 4064 RVA: 0x00108F6C File Offset: 0x0010716C
		private void Button_Meas_2nd2XThru_Click(object sender, RoutedEventArgs e)
		{
			short num;
			try
			{
				num = (short)1919025152;
				switch (num)
				{
				}
				for (;;)
				{
					bool? flag = new WndMeasure(this.theAFR, FixtureNames.Thru, StandardTypes.Std2nd2xThru, this.illus2nd2XThru.Clone())
					{
						Owner = Window.GetWindow(this)
					}.ShowDialog();
					num = (short)624951297;
					int num2 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num2)
						{
						case 0:
							this.Std_Loaded_or_Measured(null);
							num = (short)1416036355;
							num2 = (int)((IntPtr)num);
							continue;
						case 1:
							if (flag.GetValueOrDefault())
							{
								num = (short)1962475520;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_63;
						case 2:
							goto IL_113;
						case 3:
						{
							num = (short)1016555766;
							short num3 = num;
							num = (short)1702127862;
							switch ((num3 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								continue;
							default:
								num = (short)2072313856;
								if (num == 0)
								{
									goto IL_63;
								}
								goto IL_63;
							}
							break;
						}
						}
						break;
						IL_63:
						num = (short)674496513;
						if (num == 0)
						{
						}
						num = (short)1323237378;
						num2 = (int)((IntPtr)num);
					}
				}
				IL_113:;
			}
			catch (Exception ex)
			{
				string str = string.Empty;
				if (this.theAFR.RunningMode == RunningModeOption.OnPLTS)
				{
					str = "Measure Second 2X Thru Standard";
				}
				else
				{
					str = "Measure Second Thru Standard";
				}
				string message = str + " Failed: " + ex.Message;
				MessageBoxEx.Show(Window.GetWindow(this), message, "", MessageBoxButton.OK, MessageBoxImage.Asterisk, -1.0, -1.0);
			}
			num = (short)712835072;
		}

		// Token: 0x06000FE1 RID: 4065 RVA: 0x00109110 File Offset: 0x00107310
		private void Button_Load_AOpen_Click(object sender, RoutedEventArgs e)
		{
			short num;
			try
			{
				for (;;)
				{
					AFRWorker worker = this.theAFR.Worker;
					string text = this.theWindow.OpenFile("Load Fixture A Open Standard Data", worker.ReflectStdFileExtension, worker.ReflectStdFileFilter);
					num = (short)1067450369;
					int num2 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num2)
						{
						case 0:
							num = (short)398917635;
							num2 = (int)((IntPtr)num);
							continue;
						case 1:
						{
							num = (short)1422577748;
							short num3 = num;
							num = (short)495505492;
							switch ((num3 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								break;
							default:
								num = (short)1891827712;
								if (num == 0)
								{
								}
								if (string.IsNullOrWhiteSpace(text))
								{
									num = (short)1091043328;
									num2 = (int)((IntPtr)num);
									continue;
								}
								break;
							}
							this.LoadAOpen(text);
							num = (short)264437762;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 2:
							goto IL_E0;
						case 3:
							goto IL_F3;
						}
						break;
					}
				}
				IL_E0:
				num = (short)1043202049;
				if (num == 0)
				{
				}
				IL_F3:;
			}
			catch (Exception ex)
			{
				MessageBoxEx.Show(Window.GetWindow(this), "Load Fixture A Open Standard Data Failed: " + ex.Message, "", MessageBoxButton.OK, MessageBoxImage.Asterisk, -1.0, -1.0);
			}
			num = (short)1815871488;
		}

		// Token: 0x06000FE2 RID: 4066 RVA: 0x00109264 File Offset: 0x00107464
		private void LoadAOpen(string fileName)
		{
			AFRWorker worker;
			short num;
			for (;;)
			{
				worker = this.theAFR.Worker;
				string extension = Path.GetExtension(fileName);
				worker.ReflectStdFileExtension = extension;
				this.LoadingFixtureName = new FixtureNames?(FixtureNames.FixtureA);
				this.LoadingFixtureStandardType = new StandardTypes?(StandardTypes.StdOpen);
				this.LoadingFixtureIllustration = this.illusFixtureAOpen.Clone();
				if (!this.CheckDCPoint(worker, fileName))
				{
					goto IL_A1;
				}
				num = (short)912523265;
				if (num == 0)
				{
				}
				num = (short)1396740849;
				short num2 = num;
				num = (short)654414577;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_8F;
				}
			}
			IL_8F:
			num = (short)1503068160;
			if (num == 0)
			{
			}
			return;
			IL_A1:
			num = (short)1647050752;
			worker.LoadStd(FixtureNames.FixtureA, StandardTypes.StdOpen, fileName, new Action<RemapPortsArgs>(this.Remap_Ports_Of));
			this.Std_Loaded_or_Measured(null);
		}

		// Token: 0x06000FE3 RID: 4067 RVA: 0x00109338 File Offset: 0x00107538
		private void Button_Meas_AOpen_Click(object sender, RoutedEventArgs e)
		{
			short num;
			try
			{
				for (;;)
				{
					bool? flag = new WndMeasure(this.theAFR, FixtureNames.FixtureA, StandardTypes.StdOpen, this.illusFixtureAOpen.Clone())
					{
						Owner = Window.GetWindow(this)
					}.ShowDialog();
					num = (short)1922236417;
					int num2 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num2)
						{
						case 0:
							this.Std_Loaded_or_Measured(null);
							num = (short)445579267;
							num2 = (int)((IntPtr)num);
							continue;
						case 1:
						{
							num = (short)665875571;
							short num3 = num;
							num = (short)1031631987;
							switch ((num3 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_06;
							default:
								num = (short)82575360;
								if (num == 0)
								{
								}
								if (flag.GetValueOrDefault())
								{
									num = (short)1752563712;
									num2 = (int)((IntPtr)num);
									continue;
								}
								goto IL_06;
							}
							break;
						}
						case 2:
							goto IL_E2;
						case 3:
							goto IL_06;
						}
						break;
						IL_06:
						num = (short)1294532610;
						num2 = (int)((IntPtr)num);
					}
				}
				IL_E2:;
			}
			catch (Exception ex)
			{
				MessageBoxEx.Show(Window.GetWindow(this), "Measure Fixture A Open Standard Data Failed: " + ex.Message, "", MessageBoxButton.OK, MessageBoxImage.Asterisk, -1.0, -1.0);
			}
			num = (short)1719926784;
			num = (short)1745879041;
			if (num == 0)
			{
			}
		}

		// Token: 0x06000FE4 RID: 4068 RVA: 0x0010948C File Offset: 0x0010768C
		private void Button_Load_AShort_Click(object sender, RoutedEventArgs e)
		{
			short num;
			try
			{
				for (;;)
				{
					AFRWorker worker = this.theAFR.Worker;
					string text = this.theWindow.OpenFile("Load Fixture A Short Standard Data", worker.ReflectStdFileExtension, worker.ReflectStdFileFilter);
					num = (short)1148780545;
					int num2 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num2)
						{
						case 0:
							num = (short)990117891;
							num2 = (int)((IntPtr)num);
							continue;
						case 1:
						{
							num = (short)1951278443;
							short num3 = num;
							num = (short)1286284651;
							switch ((num3 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								break;
							default:
								num = (short)1606746112;
								if (num == 0)
								{
								}
								if (string.IsNullOrWhiteSpace(text))
								{
									num = (short)1568473088;
									num2 = (int)((IntPtr)num);
									continue;
								}
								break;
							}
							this.LoadAShort(text);
							num = (short)1560477698;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 2:
							goto IL_E0;
						case 3:
							goto IL_F3;
						}
						break;
					}
				}
				IL_E0:
				num = (short)703135745;
				if (num == 0)
				{
				}
				IL_F3:;
			}
			catch (Exception ex)
			{
				MessageBoxEx.Show(Window.GetWindow(this), "Load Fixture A Short Standard Data Failed: " + ex.Message, "", MessageBoxButton.OK, MessageBoxImage.Asterisk, -1.0, -1.0);
			}
			num = (short)1774059520;
		}

		// Token: 0x06000FE5 RID: 4069 RVA: 0x001095E0 File Offset: 0x001077E0
		private void LoadAShort(string fileName)
		{
			AFRWorker worker;
			short num;
			for (;;)
			{
				worker = this.theAFR.Worker;
				string extension = Path.GetExtension(fileName);
				worker.ReflectStdFileExtension = extension;
				this.LoadingFixtureName = new FixtureNames?(FixtureNames.FixtureA);
				this.LoadingFixtureStandardType = new StandardTypes?(StandardTypes.StdShort);
				this.LoadingFixtureIllustration = this.illusFixtureAShort.Clone();
				if (!this.CheckDCPoint(worker, fileName))
				{
					goto IL_A1;
				}
				num = (short)2097021555;
				short num2 = num;
				num = (short)882639475;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_7E;
				}
			}
			IL_7E:
			num = (short)38338561;
			if (num == 0)
			{
			}
			num = (short)820903936;
			if (num == 0)
			{
			}
			return;
			IL_A1:
			num = (short)895483904;
			worker.LoadStd(FixtureNames.FixtureA, StandardTypes.StdShort, fileName, new Action<RemapPortsArgs>(this.Remap_Ports_Of));
			this.Std_Loaded_or_Measured(null);
		}

		// Token: 0x06000FE6 RID: 4070 RVA: 0x001096B4 File Offset: 0x001078B4
		private void Button_Meas_AShort_Click(object sender, RoutedEventArgs e)
		{
			short num;
			try
			{
				for (;;)
				{
					bool? flag = new WndMeasure(this.theAFR, FixtureNames.FixtureA, StandardTypes.StdShort, this.illusFixtureAShort.Clone())
					{
						Owner = Window.GetWindow(this)
					}.ShowDialog();
					num = (short)1675034625;
					int num2 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num2)
						{
						case 0:
							this.Std_Loaded_or_Measured(null);
							num = (short)867106819;
							num2 = (int)((IntPtr)num);
							continue;
						case 1:
						{
							num = (short)1483653025;
							short num3 = num;
							num = (short)1323286433;
							switch ((num3 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_06;
							default:
								num = (short)1958608896;
								if (num == 0)
								{
								}
								if (flag.GetValueOrDefault())
								{
									num = (short)1421410304;
									num2 = (int)((IntPtr)num);
									continue;
								}
								goto IL_06;
							}
							break;
						}
						case 2:
							goto IL_E2;
						case 3:
							goto IL_06;
						}
						break;
						IL_06:
						num = (short)969277442;
						num2 = (int)((IntPtr)num);
					}
				}
				IL_E2:;
			}
			catch (Exception ex)
			{
				MessageBoxEx.Show(Window.GetWindow(this), "Measure Fixture A Short Standard Data Failed: " + ex.Message, "", MessageBoxButton.OK, MessageBoxImage.Asterisk, -1.0, -1.0);
			}
			num = (short)2085093376;
			num = (short)1387266049;
			if (num == 0)
			{
			}
		}

		// Token: 0x06000FE7 RID: 4071 RVA: 0x00109808 File Offset: 0x00107A08
		private void Button_Load_BOpen_Click(object sender, RoutedEventArgs e)
		{
			short num;
			try
			{
				for (;;)
				{
					AFRWorker worker = this.theAFR.Worker;
					string text = this.theWindow.OpenFile("Load Fixture B Open Standard Data", worker.ReflectStdFileExtension, worker.ReflectStdFileFilter);
					num = (short)1158086657;
					int num2 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num2)
						{
						case 0:
							num = (short)1182597123;
							num2 = (int)((IntPtr)num);
							continue;
						case 1:
						{
							num = (short)626529453;
							short num3 = num;
							num = (short)1097536685;
							switch ((num3 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								break;
							default:
								num = (short)1879244800;
								if (num == 0)
								{
								}
								if (string.IsNullOrWhiteSpace(text))
								{
									num = (short)1446903808;
									num2 = (int)((IntPtr)num);
									continue;
								}
								break;
							}
							this.LoadBOpen(text);
							num = (short)1627258882;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 2:
							goto IL_E0;
						case 3:
							goto IL_E2;
						}
						break;
					}
				}
				IL_E0:
				IL_E2:;
			}
			catch (Exception ex)
			{
				MessageBoxEx.Show(Window.GetWindow(this), "Load Fixture B Open Standard Data Failed: " + ex.Message, "", MessageBoxButton.OK, MessageBoxImage.Asterisk, -1.0, -1.0);
			}
			num = (short)1684996096;
			num = (short)1415315457;
			if (num == 0)
			{
			}
		}

		// Token: 0x06000FE8 RID: 4072 RVA: 0x0010995C File Offset: 0x00107B5C
		private void LoadBOpen(string fileName)
		{
			AFRWorker worker;
			short num;
			for (;;)
			{
				worker = this.theAFR.Worker;
				string extension = Path.GetExtension(fileName);
				worker.ReflectStdFileExtension = extension;
				this.LoadingFixtureName = new FixtureNames?(FixtureNames.FixtureB);
				this.LoadingFixtureStandardType = new StandardTypes?(StandardTypes.StdOpen);
				this.LoadingFixtureIllustration = this.illusFixtureBOpen.Clone();
				if (!this.CheckDCPoint(worker, fileName))
				{
					goto IL_A1;
				}
				num = (short)823163829;
				short num2 = num;
				num = (short)1357282229;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_7E;
				}
			}
			IL_7E:
			num = (short)348913664;
			if (num == 0)
			{
			}
			num = (short)1134362625;
			if (num == 0)
			{
			}
			return;
			IL_A1:
			num = (short)1133248512;
			worker.LoadStd(FixtureNames.FixtureB, StandardTypes.StdOpen, fileName, new Action<RemapPortsArgs>(this.Remap_Ports_Of));
			this.Std_Loaded_or_Measured(null);
		}

		// Token: 0x06000FE9 RID: 4073 RVA: 0x00109A30 File Offset: 0x00107C30
		private void Button_Meas_BOpen_Click(object sender, RoutedEventArgs e)
		{
			short num;
			try
			{
				for (;;)
				{
					bool? flag = new WndMeasure(this.theAFR, FixtureNames.FixtureB, StandardTypes.StdOpen, this.illusFixtureBOpen.Clone())
					{
						Owner = Window.GetWindow(this)
					}.ShowDialog();
					num = (short)1242300417;
					int num2 = (int)((IntPtr)num);
					for (;;)
					{
						num = (short)365297665;
						if (num != 0)
						{
						}
						switch (num2)
						{
						case 0:
							this.Std_Loaded_or_Measured(null);
							num = (short)262406147;
							num2 = (int)((IntPtr)num);
							continue;
						case 1:
						{
							num = (short)1021852875;
							short num3 = num;
							num = (short)1541225675;
							switch ((num3 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_99;
							default:
								num = (short)2138177536;
								if (num == 0)
								{
								}
								if (flag.GetValueOrDefault())
								{
									num = (short)1152647168;
									num2 = (int)((IntPtr)num);
									continue;
								}
								goto IL_99;
							}
							break;
						}
						case 2:
							goto IL_100;
						case 3:
							goto IL_99;
						}
						break;
						IL_99:
						num = (short)835321858;
						num2 = (int)((IntPtr)num);
					}
				}
				IL_100:;
			}
			catch (Exception ex)
			{
				MessageBoxEx.Show(Window.GetWindow(this), "Measure Fixture B Open Standard Data Failed: " + ex.Message, "", MessageBoxButton.OK, MessageBoxImage.Asterisk, -1.0, -1.0);
			}
			num = (short)1748697088;
		}

		// Token: 0x06000FEA RID: 4074 RVA: 0x00109BA0 File Offset: 0x00107DA0
		private void Button_Load_BShort_Click(object sender, RoutedEventArgs e)
		{
			short num;
			try
			{
				for (;;)
				{
					AFRWorker worker = this.theAFR.Worker;
					string text = this.theWindow.OpenFile("Load Fixture B Short Standard Data", worker.ReflectStdFileExtension, worker.ReflectStdFileFilter);
					num = (short)2024472577;
					int num2 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num2)
						{
						case 0:
							num = (short)2000879619;
							num2 = (int)((IntPtr)num);
							continue;
						case 1:
						{
							num = (short)571807248;
							short num3 = num;
							num = (short)2044204560;
							switch ((num3 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								break;
							default:
								num = (short)870383616;
								if (num == 0)
								{
								}
								if (string.IsNullOrWhiteSpace(text))
								{
									num = (short)1614086144;
									num2 = (int)((IntPtr)num);
									continue;
								}
								break;
							}
							this.LoadBShort(text);
							num = (short)2059141122;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 2:
							goto IL_E0;
						case 3:
							goto IL_E2;
						}
						break;
					}
				}
				IL_E0:
				IL_E2:;
			}
			catch (Exception ex)
			{
				MessageBoxEx.Show(Window.GetWindow(this), "Load Fixture B Short Standard Data Failed: " + ex.Message, "", MessageBoxButton.OK, MessageBoxImage.Asterisk, -1.0, -1.0);
			}
			num = (short)2058485760;
			num = (short)710148097;
			if (num == 0)
			{
			}
		}

		// Token: 0x06000FEB RID: 4075 RVA: 0x00109CF4 File Offset: 0x00107EF4
		private void LoadBShort(string fileName)
		{
			AFRWorker worker;
			short num;
			for (;;)
			{
				worker = this.theAFR.Worker;
				string extension = Path.GetExtension(fileName);
				worker.ReflectStdFileExtension = extension;
				this.LoadingFixtureName = new FixtureNames?(FixtureNames.FixtureB);
				this.LoadingFixtureStandardType = new StandardTypes?(StandardTypes.StdShort);
				this.LoadingFixtureIllustration = this.illusFixtureBShort.Clone();
				if (!this.CheckDCPoint(worker, fileName))
				{
					goto IL_A1;
				}
				num = (short)1573015157;
				short num2 = num;
				num = (short)1531858549;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_7E;
				}
			}
			IL_7E:
			num = (short)1316159489;
			if (num == 0)
			{
			}
			num = (short)1222508544;
			if (num == 0)
			{
			}
			return;
			IL_A1:
			num = (short)1703018496;
			worker.LoadStd(FixtureNames.FixtureB, StandardTypes.StdShort, fileName, new Action<RemapPortsArgs>(this.Remap_Ports_Of));
			this.Std_Loaded_or_Measured(null);
		}

		// Token: 0x06000FEC RID: 4076 RVA: 0x00109DC8 File Offset: 0x00107FC8
		private void Button_Meas_BShort_Click(object sender, RoutedEventArgs e)
		{
			short num;
			try
			{
				for (;;)
				{
					bool? flag = new WndMeasure(this.theAFR, FixtureNames.FixtureB, StandardTypes.StdShort, this.illusFixtureBShort.Clone())
					{
						Owner = Window.GetWindow(this)
					}.ShowDialog();
					num = (short)1636171777;
					int num2 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num2)
						{
						case 0:
							this.Std_Loaded_or_Measured(null);
							num = (short)60293123;
							num2 = (int)((IntPtr)num);
							continue;
						case 1:
						{
							num = (short)1669772460;
							short num3 = num;
							num = (short)2011018412;
							switch ((num3 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_06;
							default:
								num = (short)1717239808;
								if (num == 0)
								{
								}
								if (flag.GetValueOrDefault())
								{
									num = (short)976224256;
									num2 = (int)((IntPtr)num);
									continue;
								}
								goto IL_06;
							}
							break;
						}
						case 2:
							goto IL_E2;
						case 3:
							goto IL_06;
						}
						break;
						IL_06:
						num = (short)826933250;
						num2 = (int)((IntPtr)num);
					}
				}
				IL_E2:;
			}
			catch (Exception ex)
			{
				MessageBoxEx.Show(Window.GetWindow(this), "Measure Fixture B Short Standard Data Failed: " + ex.Message, "", MessageBoxButton.OK, MessageBoxImage.Asterisk, -1.0, -1.0);
			}
			num = (short)2066677760;
			num = (short)2145189889;
			if (num == 0)
			{
			}
		}

		// Token: 0x06000FED RID: 4077 RVA: 0x00109F1C File Offset: 0x0010811C
		private void Button_Load_AttachedDUT_Click(object sender, RoutedEventArgs e)
		{
			short num;
			try
			{
				num = (short)2101149696;
				switch (num)
				{
				}
				for (;;)
				{
					AFRWorker worker = this.theAFR.Worker;
					string filter = string.Empty;
					string defaultExt = string.Empty;
					num = (short)1603600386;
					int num2 = (int)((IntPtr)num);
					for (;;)
					{
						string text;
						switch (num2)
						{
						case 0:
							if (this.theAFR.GatingOnDutMeasurement)
							{
								num = (short)823918596;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_9D;
						case 1:
							if (this.theAFR.GatingOnDutMeasurement)
							{
								num = (short)480837633;
								if (num == 0)
								{
								}
								num = (short)2031419398;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_1C5;
						case 2:
							if (this.theAFR.IsOnlyOneFixture)
							{
								num = (short)672006157;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_1C5;
						case 3:
						{
							if (string.IsNullOrWhiteSpace(text))
							{
								num = (short)2018508812;
								num2 = (int)((IntPtr)num);
								continue;
							}
							this.LoadAttachedDUT(text);
							num = (short)618061269;
							short num3 = num;
							num = (short)1373822421;
							switch ((num3 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_21;
							default:
								num = (short)182321152;
								if (num == 0)
								{
								}
								num = (short)946601998;
								num2 = (int)((IntPtr)num);
								continue;
							}
							break;
						}
						case 4:
							defaultExt = worker.ReflectStdFileExtension;
							num = (short)261423119;
							num2 = (int)((IntPtr)num);
							continue;
						case 5:
						case 15:
							goto IL_21;
						case 6:
							filter = worker.ReflectStdFileFilter;
							num = (short)1891434505;
							num2 = (int)((IntPtr)num);
							continue;
						case 7:
						case 9:
							num = (short)187629578;
							num2 = (int)((IntPtr)num);
							continue;
						case 8:
							num = (short)607322112;
							num2 = (int)((IntPtr)num);
							continue;
						case 10:
							if (this.theAFR.IsOnlyOneFixture)
							{
								num = (short)1805975560;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_9D;
						case 11:
							goto IL_2A7;
						case 12:
							num = (short)1327038475;
							num2 = (int)((IntPtr)num);
							continue;
						case 13:
							num = (short)563085313;
							num2 = (int)((IntPtr)num);
							continue;
						case 14:
							goto IL_2A9;
						}
						break;
						IL_21:
						text = this.theWindow.OpenFile("Load Attached DUT Standard Data", defaultExt, filter);
						num = (short)575275011;
						num2 = (int)((IntPtr)num);
						continue;
						IL_9D:
						defaultExt = worker.ThruStdFileExtension;
						num = (short)578158597;
						num2 = (int)((IntPtr)num);
						continue;
						IL_1C5:
						filter = worker.ThruStdFileFilter;
						num = (short)1485570055;
						num2 = (int)((IntPtr)num);
					}
				}
				IL_2A7:
				IL_2A9:;
			}
			catch (Exception ex)
			{
				MessageBoxEx.Show(Window.GetWindow(this), "Load Attached DUT Standard Data Failed: " + ex.Message, "", MessageBoxButton.OK, MessageBoxImage.Asterisk, -1.0, -1.0);
			}
			num = (short)512753664;
		}

		// Token: 0x06000FEE RID: 4078 RVA: 0x0010A234 File Offset: 0x00108434
		private void LoadAttachedDUT(string fileName)
		{
			AFRWorker worker;
			for (;;)
			{
				worker = this.theAFR.Worker;
				string extension = Path.GetExtension(fileName);
				worker.ThruStdFileExtension = extension;
				short num = (short)269942789;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						num = (short)1333002241;
						if (num != 0)
						{
							goto IL_57;
						}
						goto IL_57;
					case 1:
						num = (short)1187315719;
						num2 = (int)((IntPtr)num);
						continue;
					case 2:
						this.LoadingFixtureName = new FixtureNames?(FixtureNames.FixtureA);
						this.LoadingFixtureStandardType = new StandardTypes?(StandardTypes.StdFixturedDut);
						num = (short)2106261504;
						num2 = (int)((IntPtr)num);
						continue;
					case 3:
						return;
					case 4:
						if (this.CheckDCPoint(worker, fileName))
						{
							num = (short)367525891;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_1B7;
					case 5:
					{
						num = (short)1081414088;
						short num3 = num;
						num = (short)697438664;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							num = (short)1518469120;
							if (num == 0)
							{
							}
							if (this.theAFR.IsOnlyOneFixture)
							{
								num = (short)185729025;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_29;
						}
						break;
					}
					case 6:
						goto IL_57;
					case 7:
						if (this.theAFR.GatingOnDutMeasurement)
						{
							num = (short)248250370;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_29;
					}
					break;
					IL_29:
					this.LoadingFixtureName = new FixtureNames?(FixtureNames.Thru);
					this.LoadingFixtureStandardType = new StandardTypes?(StandardTypes.StdFixturedDut);
					num = (short)7864326;
					num2 = (int)((IntPtr)num);
					continue;
					IL_57:
					num = (short)468582400;
					this.LoadingFixtureIllustration = this.illusFixturedDut.Clone();
					num = (short)709296132;
					num2 = (int)((IntPtr)num);
				}
			}
			return;
			IL_1B7:
			worker.LoadStdFixturedDut(fileName, new Action<RemapPortsArgs>(this.Remap_Ports_Of));
			this.Std_Loaded_or_Measured(null);
		}

		// Token: 0x06000FEF RID: 4079 RVA: 0x0010A414 File Offset: 0x00108614
		private void Button_Meas_AttachedDUT_Click(object sender, RoutedEventArgs e)
		{
			short num;
			try
			{
				for (;;)
				{
					bool? flag = new WndMeasure(this.theAFR, FixtureNames.Thru, StandardTypes.StdFixturedDut, this.illusFixturedDut.Clone())
					{
						Owner = Window.GetWindow(this)
					}.ShowDialog();
					num = (short)1821442049;
					int num2 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num2)
						{
						case 0:
							this.Std_Loaded_or_Measured(null);
							num = (short)158728195;
							num2 = (int)((IntPtr)num);
							continue;
						case 1:
						{
							num = (short)2128899768;
							short num3 = num;
							num = (short)787574456;
							switch ((num3 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_06;
							default:
								num = (short)1115947008;
								if (num == 0)
								{
								}
								if (flag.GetValueOrDefault())
								{
									num = (short)1440940032;
									num2 = (int)((IntPtr)num);
									continue;
								}
								goto IL_06;
							}
							break;
						}
						case 2:
							goto IL_E2;
						case 3:
							goto IL_06;
						}
						break;
						IL_06:
						num = (short)2001731586;
						num2 = (int)((IntPtr)num);
					}
				}
				IL_E2:;
			}
			catch (Exception ex)
			{
				MessageBoxEx.Show(Window.GetWindow(this), "Measure Attached DUT Standard Data Failed: " + ex.Message, "", MessageBoxButton.OK, MessageBoxImage.Asterisk, -1.0, -1.0);
			}
			num = (short)1533476864;
			num = (short)298319873;
			if (num == 0)
			{
			}
		}

		// Token: 0x06000FF0 RID: 4080 RVA: 0x0010A568 File Offset: 0x00108768
		private void UpdateCmdUI_FixtureNPorts()
		{
			short num = (short)243859459;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_D8;
				case 1:
				{
					num = (short)421017433;
					short num3 = num;
					num = (short)1292777305;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_D8;
					}
					goto Block_3;
				}
				case 2:
					this.stackpanelFixtureMultiPort.Visibility = Visibility.Visible;
					num = (short)821624836;
					num2 = (int)((IntPtr)num);
					continue;
				case 3:
					num = (short)1492844545;
					if (num == 0)
					{
					}
					break;
				case 4:
					num = (short)1020395525;
					num2 = (int)((IntPtr)num);
					continue;
				case 5:
					if (this.theAFR.IsUseStdNPortsFixture)
					{
						num = (short)603389952;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_146;
				}
				if (this.theAFR.IsMultiFixturesCharacterization)
				{
					num = (short)1933574146;
					num2 = (int)((IntPtr)num);
					continue;
				}
				goto IL_139;
				IL_D8:
				num = (short)920649728;
				this.stackpanelFixtureNPorts.Visibility = Visibility.Visible;
				num = (short)410648577;
				num2 = (int)((IntPtr)num);
			}
			Block_3:
			num = (short)1678966784;
			if (num == 0)
			{
			}
			this.UpdateCmdUI_FixtureNPorts_Standards();
			return;
			IL_139:
			this.stackpanelFixtureMultiPort.Visibility = Visibility.Collapsed;
			return;
			IL_146:
			this.stackpanelFixtureNPorts.Visibility = Visibility.Collapsed;
		}

		// Token: 0x06000FF1 RID: 4081 RVA: 0x0010A6C8 File Offset: 0x001088C8
		private void UpdateCmdUI_FixtureNPorts_Standards()
		{
			short num = (short)2138963969;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					num = (short)969015299;
					num2 = (int)((IntPtr)num);
					continue;
				case 1:
					goto IL_3C;
				case 2:
					return;
				case 3:
					if (this.theAFR.IsUseStdNPortsFixture)
					{
						goto IL_E8;
					}
					break;
				default:
					goto IL_3C;
				}
				IL_26:
				num = (short)250806274;
				num2 = (int)((IntPtr)num);
				continue;
				IL_3C:
				num = (short)233308160;
				if (!this.theAFR.IsMultiFixturesCharacterization)
				{
					break;
				}
				num = (short)1276467709;
				short num3 = num;
				num = (short)2076924413;
				switch ((num3 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_26;
				default:
					num = (short)1409155072;
					if (num == 0)
					{
					}
					num = (short)1140588545;
					if (num == 0)
					{
					}
					num = (short)402784256;
					num2 = (int)((IntPtr)num);
					break;
				}
			}
			return;
			IL_E8:
			this.UpdateCmdUI_FixtureNPorts_Standards_Create();
			this.UpdateCmdUI_FixtureA1B16_AfterLoadOrMeasure(null);
			this.UpdateCmdUI_FixtureA1B16_FixtureDut();
		}

		// Token: 0x06000FF2 RID: 4082 RVA: 0x0010A7D0 File Offset: 0x001089D0
		private void UpdateCmdUI_FixtureNPorts_Standards_Create()
		{
			short num = (short)453246976;
			switch (num)
			{
			default:
			{
				num = (short)374800394;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					int num4;
					switch (num2)
					{
					case 0:
						goto IL_21A;
					case 1:
						num = (short)357171200;
						goto IL_193;
					case 2:
					{
						if (!this.theAFR.IsUseStdNPortsFixture)
						{
							num = (short)1355087884;
							num2 = (int)((IntPtr)num);
							continue;
						}
						UseFixtureNPortsStdCollection useStdNPortsFixtureCollection = this.theAFR.UseStdNPortsFixtureCollection;
						int num3 = useStdNPortsFixtureCollection.Count / 2;
						UIElementCollection children = this.stackpanelFixtureNPorts.Children;
						children.Clear();
						num4 = 0;
						num = (short)207552513;
						if (num == 0)
						{
						}
						num = (short)1310785547;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 3:
					{
						num = (short)1795309243;
						short num5 = num;
						num = (short)801259195;
						switch ((num5 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_21A;
						}
						goto Block_4;
					}
					case 4:
					{
						UCtrlNPortsLoadMeasure uctrlNPortsLoadMeasure;
						uctrlNPortsLoadMeasure.Visibility = Visibility.Collapsed;
						num = (short)531759105;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 5:
						num = (short)584777730;
						num2 = (int)((IntPtr)num);
						continue;
					case 6:
						if (num4 > 0)
						{
							num = (short)1440940036;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_193;
					case 7:
					case 11:
						num = (short)1057292297;
						num2 = (int)((IntPtr)num);
						continue;
					case 8:
						num = (short)387710982;
						num2 = (int)((IntPtr)num);
						continue;
					case 9:
					{
						int num3;
						if (num4 >= num3)
						{
							num = (short)1665400835;
							num2 = (int)((IntPtr)num);
							continue;
						}
						UseFixtureNPortsStdCollection useStdNPortsFixtureCollection;
						FixtureNames fixtureName = useStdNPortsFixtureCollection[2 * num4].FixtureName;
						UCtrlNPortsLoadMeasure uctrlNPortsLoadMeasure = new UCtrlNPortsLoadMeasure(this.theAFR, fixtureName, num4 + 1);
						AutomationProperties.SetAutomationId(uctrlNPortsLoadMeasure.button_1, string.Format("btnLoad{0}2xThru", fixtureName.ToString()));
						AutomationProperties.SetAutomationId(uctrlNPortsLoadMeasure.button_0, string.Format("btnMeasure{0}2xThru", fixtureName.ToString()));
						AutomationProperties.SetAutomationId(uctrlNPortsLoadMeasure.button_3, string.Format("btnLoad{0}Second2xThru", fixtureName.ToString()));
						AutomationProperties.SetAutomationId(uctrlNPortsLoadMeasure.button_2, string.Format("btnMeasure{0}Second2xThru", fixtureName.ToString()));
						uctrlNPortsLoadMeasure.Update();
						UIElementCollection children;
						children.Add(uctrlNPortsLoadMeasure);
						num = (short)173867008;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 12:
						return;
					}
					if (this.theAFR.IsMultiFixturesCharacterization)
					{
						num = (short)923598853;
						num2 = (int)((IntPtr)num);
						continue;
					}
					return;
					IL_193:
					num4++;
					num = (short)750190599;
					num2 = (int)((IntPtr)num);
					continue;
					IL_21A:
					if (!this.theAFR.UseOneGroupTHRUs)
					{
						goto IL_193;
					}
					num = (short)808386568;
					num2 = (int)((IntPtr)num);
				}
				Block_4:
				num = (short)1233846272;
				if (num == 0)
				{
				}
				this.Reset_Calculated_FixtureNPorts_Chars_ScrollRange();
				this.scrollbarCalcdFixChars.Value = 0.0;
				this.FixA1B16CharsLastScrollValue = -1;
				return;
			}
			}
		}

		// Token: 0x06000FF3 RID: 4083 RVA: 0x0010AB0C File Offset: 0x00108D0C
		private void Reset_Calculated_FixtureNPorts_Chars_ScrollRange()
		{
			short num = (short)161087488;
			switch (num)
			{
			}
			for (;;)
			{
				UseFixtureNPortsStdCollection useStdNPortsFixtureCollection = this.theAFR.UseStdNPortsFixtureCollection;
				int count = useStdNPortsFixtureCollection.Count;
				this.FixA1B16CharsScrollRange.Clear();
				int num2 = 0;
				int num3 = 0;
				num = (short)390266884;
				int num4 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num4)
					{
					case 0:
						if (num2 < count)
						{
							num = (short)1808990213;
							num4 = (int)((IntPtr)num);
							continue;
						}
						goto IL_1A2;
					case 1:
						goto IL_83;
					case 2:
						if (num2 < count)
						{
							num = (short)1429995526;
							num4 = (int)((IntPtr)num);
							continue;
						}
						goto IL_1A2;
					case 3:
						goto IL_1A2;
					case 4:
					case 6:
					{
						num = (short)1729049396;
						short num5 = num;
						num = (short)1128280884;
						switch ((num5 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_83;
						default:
							num = (short)344719360;
							num = (short)102432768;
							if (num == 0)
							{
							}
							num = (short)910950401;
							num4 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 5:
					{
						FixtureNames fixtureName = useStdNPortsFixtureCollection[num2].FixtureName;
						FixtureNames fixtureName2;
						ScrollFixtureA1B16Chars item = new ScrollFixtureA1B16Chars(num3, fixtureName2, fixtureName);
						this.FixA1B16CharsScrollRange.Add(item);
						num3++;
						num2++;
						num = (short)1064435714;
						num4 = (int)((IntPtr)num);
						continue;
					}
					}
					break;
					IL_83:
					if (num2 >= count)
					{
						num = (short)1648754689;
						if (num == 0)
						{
						}
						num = (short)60620803;
						num4 = (int)((IntPtr)num);
					}
					else
					{
						FixtureNames fixtureName2 = useStdNPortsFixtureCollection[num2].FixtureName;
						num2++;
						num = (short)621084672;
						num4 = (int)((IntPtr)num);
					}
				}
			}
			IL_1A2:
			this.scrollbarCalcdFixChars.Minimum = 0.0;
			this.scrollbarCalcdFixChars.Maximum = (double)(this.FixA1B16CharsScrollRange.Count - 1);
		}

		// Token: 0x06000FF4 RID: 4084 RVA: 0x0010ACE8 File Offset: 0x00108EE8
		private void UpdateCmdUI_FixtureA1B16()
		{
			short num = (short)1964638210;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					num = (short)374800387;
					num2 = (int)((IntPtr)num);
					continue;
				case 1:
					this.stackpanelFixtureMultiPort.Visibility = Visibility.Visible;
					num = (short)1236598785;
					if (num == 0)
					{
					}
					num = (short)1051131904;
					num2 = (int)((IntPtr)num);
					continue;
				case 2:
					goto IL_3C;
				case 3:
					if (!this.theAFR.IsUseStdNPortsFixture)
					{
						goto IL_10B;
					}
					break;
				case 4:
					goto IL_12B;
				default:
					goto IL_3C;
				}
				IL_26:
				num = (short)150863876;
				num2 = (int)((IntPtr)num);
				continue;
				IL_3C:
				num = (short)187436142;
				short num3 = num;
				num = (short)400690286;
				switch ((num3 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_26;
				default:
					num = (short)1425473536;
					if (num == 0)
					{
					}
					if (!this.theAFR.IsMultiFixturesCharacterization)
					{
						goto IL_FE;
					}
					num = (short)1378615297;
					num2 = (int)((IntPtr)num);
					break;
				}
			}
			IL_FE:
			this.stackpanelFixtureMultiPort.Visibility = Visibility.Collapsed;
			return;
			IL_10B:
			this.stackpanelFixtureA1B16.Visibility = Visibility.Visible;
			this.UpdateCmdUI_FixtureA1B16_Standards();
			this.UpdateCmdUI_FixtureA1B16_AfterLoadOrMeasure(null);
			this.UpdateCmdUI_FixtureA1B16_FixtureDut();
			return;
			IL_12B:
			num = (short)432275456;
			this.stackpanelFixtureA1B16.Visibility = Visibility.Collapsed;
		}

		// Token: 0x06000FF5 RID: 4085 RVA: 0x0010AE38 File Offset: 0x00109038
		private void UpdateCmdUI_FixtureA1B16_AfterLoadOrMeasure(UserControl uctrlInput)
		{
			short num = (short)889323530;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				UCtrlNPortsLoadMeasure uctrlNPortsLoadMeasure;
				switch (num2)
				{
				case 0:
					num = (short)1504247808;
					goto IL_88;
				case 1:
					goto IL_88;
				case 2:
					goto IL_39;
				case 3:
					num = (short)743768065;
					if (num == 0)
					{
					}
					uctrlNPortsLoadMeasure = (uctrlInput as UCtrlNPortsLoadMeasure);
					num = (short)1319763976;
					num2 = (int)((IntPtr)num);
					continue;
				case 4:
				{
					UCtrlMeasureStd uctrlMeasureStd;
					uctrlMeasureStd.UpdateDataState();
					num = (short)1979908097;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 5:
					return;
				case 6:
				{
					UCtrlMeasureStd uctrlMeasureStd;
					if (uctrlMeasureStd != null)
					{
						num = (short)737017860;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_88;
				}
				case 7:
					this.expanderAdvancedSettings.IsExpanded = true;
					this.WarningOfStandards();
					num = (short)866844674;
					num2 = (int)((IntPtr)num);
					continue;
				case 8:
					break;
				case 9:
				{
					if (this.theAFR.IsUseStdNPortsFixture)
					{
						num = (short)1782251523;
						num2 = (int)((IntPtr)num);
						continue;
					}
					UCtrlMeasureStd uctrlMeasureStd = uctrlInput as UCtrlMeasureStd;
					num = (short)1576075270;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 10:
					goto IL_CC;
				case 11:
					uctrlNPortsLoadMeasure.UpdateDataState();
					num = (short)1827340288;
					num2 = (int)((IntPtr)num);
					continue;
				case 12:
					if (this.theAFR.AllStandardsMeasured)
					{
						num = (short)1863385095;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_39;
				default:
					goto IL_CC;
				}
				IL_6F:
				if (uctrlNPortsLoadMeasure != null)
				{
					num = (short)91553803;
					num2 = (int)((IntPtr)num);
					continue;
				}
				goto IL_88;
				IL_39:
				num = (short)2036621469;
				short num3 = num;
				num = (short)1282564253;
				switch ((num3 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_6F;
				}
				break;
				IL_88:
				this.UpdateCmdUI_FixtureA1B16_CalculatedCharacteristics();
				this.UpdateCmdUI_SaveAllMeasurementsButton();
				this.UpdateCmdUI_Button_Next();
				num = (short)1572405260;
				num2 = (int)((IntPtr)num);
				continue;
				IL_CC:
				if (!this.theAFR.IsMultiFixturesCharacterization)
				{
					num = (short)139132933;
					num2 = (int)((IntPtr)num);
				}
				else
				{
					num = (short)2083389449;
					num2 = (int)((IntPtr)num);
				}
			}
			num = (short)746913792;
			if (num == 0)
			{
			}
		}

		// Token: 0x06000FF6 RID: 4086 RVA: 0x0010B06C File Offset: 0x0010926C
		private void UpdateCmdUI_FixtureA1B16_Standards()
		{
			short num;
			while (!this.theAFR.IsMultiFixturesCharacterization)
			{
				num = (short)338323683;
				short num2 = num;
				num = (short)1534028003;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					num = (short)535298048;
					if (num == 0)
					{
					}
					return;
				}
			}
			num = (short)918814721;
			if (num == 0)
			{
			}
			num = (short)781254656;
			this.UpdateCmdUI_FixtureA1B16_Standards_Create();
			this.UpdateCmdUI_FixtureA1B16_Standards_State();
		}

		// Token: 0x06000FF7 RID: 4087 RVA: 0x0010B0F0 File Offset: 0x001092F0
		private void UpdateCmdUI_FixtureA1B16_Standards_Create()
		{
			short num = (short)416153600;
			switch (num)
			{
			default:
			{
				num = (short)770244616;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					int num3;
					UIElementCollection children;
					int num4;
					int num6;
					switch (num2)
					{
					case 0:
						goto IL_48E;
					case 1:
					{
						UseFixtureOpenShortStdCollection useStdOpenShortFixtureA1B;
						UseFixtureOpenShortStd useFixtureOpenShortStd = useStdOpenShortFixtureA1B[num3];
						FixtureNames fixtureName = useFixtureOpenShortStd.FixtureName;
						if (useFixtureOpenShortStd.UseOpenStd)
						{
							UCtrlMeasureStd uctrlMeasureStd = new UCtrlMeasureStd(this.theAFR, fixtureName, StandardTypes.StdOpen);
							AutomationProperties.SetAutomationId(uctrlMeasureStd.btnLoadStd, string.Format("btnLoad{0}Open", fixtureName.ToString()));
							AutomationProperties.SetAutomationId(uctrlMeasureStd.btnMeasureStd, string.Format("btnMeasure{0}Open", fixtureName.ToString()));
							uctrlMeasureStd.IsSingleEnded = this.theAFR.IsSingleEnded;
							uctrlMeasureStd.Update();
							children.Add(uctrlMeasureStd);
						}
						if (useFixtureOpenShortStd.UseShortStd)
						{
							num = (short)1729691653;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_D8;
					}
					case 2:
						num = (short)380764172;
						num2 = (int)((IntPtr)num);
						continue;
					case 3:
					{
						UCtrlMeasureStd uctrlMeasureStd2 = children[num4] as UCtrlMeasureStd;
						num = (short)1766653972;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 4:
					{
						UseFixtureOpenShortStdCollection useStdOpenShortFixtureA1B;
						if (num3 >= useStdOpenShortFixtureA1B.Count)
						{
							num = (short)835125273;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)455344129;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 5:
					{
						FixtureNames fixtureName;
						UCtrlMeasureStd uctrlMeasureStd3 = new UCtrlMeasureStd(this.theAFR, fixtureName, StandardTypes.StdShort);
						AutomationProperties.SetAutomationId(uctrlMeasureStd3.btnLoadStd, string.Format("btnLoad{0}Short", fixtureName.ToString()));
						AutomationProperties.SetAutomationId(uctrlMeasureStd3.btnMeasureStd, string.Format("btnMeasure{0}Short", fixtureName.ToString()));
						uctrlMeasureStd3.IsSingleEnded = this.theAFR.IsSingleEnded;
						uctrlMeasureStd3.Update();
						children.Add(uctrlMeasureStd3);
						num = (short)178782244;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 6:
					{
						num = (short)1889430778;
						short num5 = num;
						num = (short)346582266;
						switch ((num5 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_48E;
						default:
						{
							num = (short)946208768;
							if (num == 0)
							{
							}
							bool flag;
							if (!flag)
							{
								num = (short)3997711;
								num2 = (int)((IntPtr)num);
								continue;
							}
							children.Clear();
							num3 = 0;
							num = (short)762970122;
							num2 = (int)((IntPtr)num);
							continue;
						}
						}
						break;
					}
					case 7:
						num = (short)742916134;
						num2 = (int)((IntPtr)num);
						continue;
					case 8:
						goto IL_3A6;
					case 9:
						if (num4 < children.Count)
						{
							num = (short)681246723;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					case 10:
					case 18:
						num = (short)1989541892;
						num2 = (int)((IntPtr)num);
						continue;
					case 11:
						goto IL_253;
					case 12:
					{
						UseFixtureOpenShortStd useFixtureOpenShortStd2;
						if (useFixtureOpenShortStd2.UseShortStd)
						{
							num = (short)1588592659;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_8A;
					}
					case 13:
					{
						UCtrlMeasureStd uctrlMeasureStd2;
						if (uctrlMeasureStd2.IsShort)
						{
							num = (short)1623851042;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 14:
					case 29:
						num = (short)692584489;
						num2 = (int)((IntPtr)num);
						continue;
					case 15:
						return;
					case 16:
						return;
					case 17:
						goto IL_21B;
					case 19:
					{
						num4++;
						UCtrlMeasureStd uctrlMeasureStd2 = children[num4] as UCtrlMeasureStd;
						num = (short)340590616;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 20:
					{
						UCtrlMeasureStd uctrlMeasureStd2;
						if (uctrlMeasureStd2 != null)
						{
							num = (short)1862533157;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 21:
					{
						UseFixtureOpenShortStdCollection useStdOpenShortFixtureA1B;
						if (num6 == useStdOpenShortFixtureA1B.Count)
						{
							num = (short)1495662624;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_253;
					}
					case 22:
						num6 = 0;
						num4 = 0;
						num = (short)1850081294;
						num2 = (int)((IntPtr)num);
						continue;
					case 23:
						num = (short)1627521051;
						num2 = (int)((IntPtr)num);
						continue;
					case 24:
					{
						UCtrlMeasureStd uctrlMeasureStd2;
						if (uctrlMeasureStd2 != null)
						{
							num = (short)236322855;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 25:
						goto IL_717;
					case 26:
						if (num4 == children.Count)
						{
							num = (short)887816223;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_253;
					case 27:
					{
						UseFixtureOpenShortStd useFixtureOpenShortStd2;
						if (useFixtureOpenShortStd2.UseOpenStd)
						{
							num = (short)1359151111;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_21B;
					}
					case 28:
					{
						UseFixtureOpenShortStd useFixtureOpenShortStd2;
						if (useFixtureOpenShortStd2.UseOpenStd)
						{
							num = (short)585433090;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_8A;
					}
					case 30:
						num = (short)41746445;
						num2 = (int)((IntPtr)num);
						continue;
					case 31:
					{
						bool flag = false;
						num = (short)1018363904;
						num = (short)425459723;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 32:
						num = (short)1543176218;
						num2 = (int)((IntPtr)num);
						continue;
					case 33:
					{
						UseFixtureOpenShortStd useFixtureOpenShortStd2;
						if (useFixtureOpenShortStd2.UseShortStd)
						{
							num = (short)695992350;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_130;
					}
					case 34:
						goto IL_130;
					case 35:
					{
						num = (short)206635009;
						if (num == 0)
						{
						}
						UCtrlMeasureStd uctrlMeasureStd2;
						UseFixtureOpenShortStd useFixtureOpenShortStd2;
						if (useFixtureOpenShortStd2.FixtureName == uctrlMeasureStd2.FixtureName)
						{
							num = (short)698744855;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 36:
						goto IL_D8;
					case 37:
						num = (short)1038549027;
						num2 = (int)((IntPtr)num);
						continue;
					case 38:
					{
						UCtrlMeasureStd uctrlMeasureStd2;
						if (uctrlMeasureStd2.IsOpen)
						{
							num = (short)933691409;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 39:
						goto IL_8A;
					case 40:
						break;
					case 41:
					{
						UseFixtureOpenShortStdCollection useStdOpenShortFixtureA1B;
						if (num6 >= useStdOpenShortFixtureA1B.Count)
						{
							num = (short)1818689576;
							num2 = (int)((IntPtr)num);
							continue;
						}
						UseFixtureOpenShortStd useFixtureOpenShortStd2 = useStdOpenShortFixtureA1B[num6];
						num = (short)255066121;
						num2 = (int)((IntPtr)num);
						continue;
					}
					default:
						goto IL_3A6;
					}
					num = (short)118947861;
					num2 = (int)((IntPtr)num);
					continue;
					IL_8A:
					num = (short)1089208353;
					num2 = (int)((IntPtr)num);
					continue;
					IL_D8:
					num3++;
					num = (short)389480466;
					num2 = (int)((IntPtr)num);
					continue;
					IL_130:
					num6++;
					num4++;
					num = (short)1135935517;
					num2 = (int)((IntPtr)num);
					continue;
					IL_21B:
					num = (short)1275658268;
					num2 = (int)((IntPtr)num);
					continue;
					IL_253:
					num = (short)50528262;
					num2 = (int)((IntPtr)num);
					continue;
					IL_48E:
					if (children.Count > 0)
					{
						num = (short)162594838;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_253;
					IL_3A6:
					if (!this.theAFR.IsMultiFixturesCharacterization)
					{
						num = (short)1939406864;
						num2 = (int)((IntPtr)num);
					}
					else
					{
						bool flag = true;
						UseFixtureOpenShortStdCollection useStdOpenShortFixtureA1B = this.theAFR.UseStdOpenShortFixtureA1B16;
						children = this.stackpanelFixtureA1B16.Children;
						num = (short)781844480;
						num2 = (int)((IntPtr)num);
					}
				}
				return;
				IL_717:
				this.Reset_Calculated_FixtureA1B16_Chars_ScrollRange();
				this.scrollbarCalcdFixChars.Value = 0.0;
				this.FixA1B16CharsLastScrollValue = -1;
				return;
			}
			}
		}

		// Token: 0x06000FF8 RID: 4088 RVA: 0x0010B838 File Offset: 0x00109A38
		private void UpdateCmdUI_FixtureA1B16_Standards_State()
		{
			short num = (short)89653248;
			switch (num)
			{
			default:
			{
				num = (short)889651203;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					UIElementCollection children;
					Visibility visibility;
					Visibility visibility2;
					switch (num2)
					{
					case 0:
					{
						IEnumerator enumerator = children.GetEnumerator();
						num = (short)1608450057;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 1:
						num = (short)1484390411;
						num2 = (int)((IntPtr)num);
						continue;
					case 2:
						if (children.Count > 0)
						{
							num = (short)819920896;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return;
					case 3:
						goto IL_374;
					case 4:
						if (!this.theAFR.CorrectLength)
						{
							num = (short)338558977;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)984875016;
						num2 = (int)((IntPtr)num);
						continue;
					case 5:
						if (!this.theAFR.IsMultiFixturesCharacterization)
						{
							num = (short)1191903242;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_2DB;
					case 6:
						if (children.Count > 1)
						{
							num = (short)349175824;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return;
					case 7:
					{
						num = (short)733214777;
						short num3 = num;
						num = (short)1991178297;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_2DB;
						}
						goto Block_5;
					}
					case 8:
						visibility = Visibility.Visible;
						break;
					case 9:
						try
						{
							num = (short)221642757;
							num2 = (int)((IntPtr)num);
							for (;;)
							{
								switch (num2)
								{
								case 0:
									goto IL_211;
								case 1:
									goto IL_216;
								case 2:
									num = (short)1650917376;
									num2 = (int)((IntPtr)num);
									continue;
								case 3:
								{
									UCtrlMeasureStd uctrlMeasureStd;
									if (uctrlMeasureStd == null)
									{
										num = (short)478674950;
										num2 = (int)((IntPtr)num);
										continue;
									}
									uctrlMeasureStd.UpdateDataState();
									uctrlMeasureStd.Visibility = visibility2;
									num = (short)1851523076;
									num2 = (int)((IntPtr)num);
									continue;
								}
								case 6:
									num = (short)1456537601;
									num2 = (int)((IntPtr)num);
									continue;
								case 7:
								{
									IEnumerator enumerator;
									if (!enumerator.MoveNext())
									{
										num = (short)1241186306;
										num2 = (int)((IntPtr)num);
										continue;
									}
									UCtrlMeasureStd uctrlMeasureStd = enumerator.Current as UCtrlMeasureStd;
									num = (short)284884995;
									num2 = (int)((IntPtr)num);
									continue;
								}
								}
								num = (short)381353991;
								num2 = (int)((IntPtr)num);
							}
							IL_211:
							IL_216:
							goto IL_402;
						}
						finally
						{
							for (;;)
							{
								IEnumerator enumerator;
								IDisposable disposable = enumerator as IDisposable;
								num = (short)230359040;
								num2 = (int)((IntPtr)num);
								for (;;)
								{
									switch (num2)
									{
									case 0:
										if (disposable != null)
										{
											num = (short)1257373698;
											num2 = (int)((IntPtr)num);
											continue;
										}
										goto IL_27E;
									case 1:
										goto IL_27E;
									case 2:
										disposable.Dispose();
										num = (short)142934017;
										num2 = (int)((IntPtr)num);
										continue;
									}
									break;
								}
							}
							IL_27E:;
						}
						IL_27F:
						num = (short)1456734208;
						num = (short)1575878662;
						num2 = (int)((IntPtr)num);
						continue;
						IL_402:
						children[0].Visibility = Visibility.Visible;
						num = (short)1405812737;
						if (num != 0)
						{
						}
						goto IL_27F;
					case 10:
						return;
					case 11:
						visibility = Visibility.Collapsed;
						break;
					case 12:
						num = (short)536281090;
						num2 = (int)((IntPtr)num);
						continue;
					case 13:
						children[1].Visibility = (this.theAFR.CorrectMatch ? Visibility.Visible : Visibility.Collapsed);
						num = (short)479199239;
						num2 = (int)((IntPtr)num);
						continue;
					case 14:
						return;
					case 15:
						if (children != null)
						{
							num = (short)914554892;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return;
					case 16:
						num = (short)2129592333;
						num2 = (int)((IntPtr)num);
						continue;
					default:
						goto IL_374;
					}
					visibility2 = visibility;
					children = this.stackpanelFixtureA1B16.Children;
					num = (short)1867841551;
					num2 = (int)((IntPtr)num);
					continue;
					IL_2DB:
					num = (short)292552708;
					num2 = (int)((IntPtr)num);
					continue;
					IL_374:
					if (!base.IsInitialized)
					{
						num = (short)417857550;
						num2 = (int)((IntPtr)num);
					}
					else
					{
						num = (short)402653189;
						num2 = (int)((IntPtr)num);
					}
				}
				Block_5:
				num = (short)2064973824;
				if (num != 0)
				{
					return;
				}
				return;
			}
			}
		}

		// Token: 0x06000FF9 RID: 4089 RVA: 0x0010BC94 File Offset: 0x00109E94
		private void UpdateCmdUI_FixtureA1B16_CalculatedCharacteristics()
		{
			short num = (short)1147142150;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (this.theAFR.Worker != null)
					{
						num = (short)229900290;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_148;
				case 1:
					this.gridCalculatedFixtureChars.Visibility = Visibility.Visible;
					num = (short)770899973;
					num2 = (int)((IntPtr)num);
					continue;
				case 2:
				{
					num = (short)475136001;
					if (num == 0)
					{
					}
					num = (short)1065287680;
					num = (short)1314658217;
					short num3 = num;
					num = (short)862197673;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						return;
					default:
						num = (short)744751104;
						if (num == 0)
						{
						}
						num = (short)1531576323;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				}
				case 3:
					if (this.theAFR.Worker.HaveAllStdsLoadedOrMeasured())
					{
						num = (short)1754202113;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_148;
				case 4:
					return;
				case 5:
					goto IL_156;
				}
				if (!base.IsInitialized)
				{
					num = (short)90505220;
					num2 = (int)((IntPtr)num);
				}
				else
				{
					num = (short)258670592;
					num2 = (int)((IntPtr)num);
				}
			}
			IL_148:
			this.gridCalculatedFixtureChars.Visibility = Visibility.Hidden;
			return;
			IL_156:
			this.scrollbarCalcdFixChars.Visibility = Visibility.Visible;
			this.expanderAdvancedSettings.IsExpanded = true;
			this.UpdateCmdUI_FixtureA1B16_CalculatedCharacteristics_Scroll();
		}

		// Token: 0x06000FFA RID: 4090 RVA: 0x0010BE18 File Offset: 0x0010A018
		private void UpdateCmdUI_FixtureA1B16_CalculatedCharacteristics_Scroll()
		{
			if (!this.theAFR.IsMultiFixturesCharacterization)
			{
				short num = (short)107766260;
				short num2 = num;
				num = (short)1505059316;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_6A;
				case 1:
					break;
				default:
					num = (short)1318977536;
					break;
				}
				num = (short)393216;
				if (num == 0)
				{
				}
				num = (short)1752563713;
				if (num == 0)
				{
				}
				return;
			}
			IL_6A:
			int num3 = (int)this.scrollbarCalcdFixChars.Value;
			this.FixA1B16CharsLastScrollValue = num3;
			this.UpdateCmdUI_FixtureA1B16_CalculatedCharacteristics_Scroll(num3);
		}

		// Token: 0x06000FFB RID: 4091 RVA: 0x0010BEAC File Offset: 0x0010A0AC
		private void UpdateCmdUI_FixtureA1B16_CalculatedCharacteristics_Scroll(int scrollVal)
		{
			short num = (short)1441398789;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					return;
				case 1:
					num = (short)250937346;
					num2 = (int)((IntPtr)num);
					continue;
				case 2:
					if (scrollVal >= this.FixA1B16CharsScrollRange.Count)
					{
						num = (short)239665152;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_116;
				case 3:
					num = (short)1235812352;
					if (scrollVal >= 0)
					{
						num = (short)1441726465;
						num2 = (int)((IntPtr)num);
						continue;
					}
					return;
				case 4:
					goto IL_D3;
				case 5:
					num = (short)358285313;
					if (num == 0)
					{
					}
					break;
				}
				if (!this.theAFR.IsMultiFixturesCharacterization)
				{
					num = (short)195035140;
					num2 = (int)((IntPtr)num);
				}
				else
				{
					num = (short)1121779715;
					num2 = (int)((IntPtr)num);
				}
			}
			return;
			IL_D3:
			num = (short)2095586328;
			short num3 = num;
			num = (short)1461787672;
			switch ((num3 == num) ? 1 : 0)
			{
			case 0:
			case 2:
			{
				IL_116:
				ScrollFixtureA1B16Chars scrollFixtureA1B16Chars = this.FixA1B16CharsScrollRange[scrollVal];
				CalculatedFixtureCharacteristics fixtureAChars = this.theAFR.CalculatedFixtureChars[scrollFixtureA1B16Chars.AName];
				CalculatedFixtureCharacteristics fixtureBChars = this.theAFR.CalculatedFixtureChars[scrollFixtureA1B16Chars.BName];
				UCtrlCalculatedFixtureChar uctrlCalculatedFixtureChar = this.uctrlCalculatedFixtureChars;
				uctrlCalculatedFixtureChar.FixtureAChars = fixtureAChars;
				uctrlCalculatedFixtureChar.FixtureBChars = fixtureBChars;
				uctrlCalculatedFixtureChar.theAFR = this.theAFR;
				uctrlCalculatedFixtureChar.Update();
				return;
			}
			default:
				num = (short)196411392;
				if (num == 0)
				{
				}
				return;
			}
		}

		// Token: 0x06000FFC RID: 4092 RVA: 0x0010C030 File Offset: 0x0010A230
		private void UpdateCmdUI_FixtureA1B16_FixtureDut()
		{
			short num = (short)511901700;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (!this.theAFR.UseStdFixturedDut)
					{
						num = (short)1849819137;
						num2 = (int)((IntPtr)num);
						continue;
					}
					this.stackPanelMutiPortFixturedDut.Visibility = Visibility.Visible;
					num = (short)1909063680;
					num = (short)138674178;
					num2 = (int)((IntPtr)num);
					continue;
				case 1:
					goto IL_BF;
				case 2:
					goto IL_CC;
				case 3:
					return;
				}
				if (!this.theAFR.IsMultiFixturesCharacterization)
				{
					num = (short)985661443;
					num2 = (int)((IntPtr)num);
				}
				else
				{
					num = (short)1460666369;
					if (num == 0)
					{
					}
					num = (short)1600913408;
					num2 = (int)((IntPtr)num);
				}
			}
			IL_BF:
			this.stackPanelMutiPortFixturedDut.Visibility = Visibility.Hidden;
			return;
			IL_CC:
			try
			{
				for (;;)
				{
					IllustrationFixturedMeasurement illustrationFixturedMeasurement = this.illusMultiportFixturedDut;
					illustrationFixturedMeasurement.IsSingleEnded = this.theAFR.IsSingleEnded;
					illustrationFixturedMeasurement.IsOnePort = this.theAFR.IsOnlyOneFixture;
					illustrationFixturedMeasurement.NumOfPorts = this.theAFR.NumOfMeasurementPorts;
					illustrationFixturedMeasurement.CorrectMatch = this.theAFR.CorrectMatch;
					illustrationFixturedMeasurement.CorrectLength = this.theAFR.CorrectLength;
					illustrationFixturedMeasurement.fixNames = this.theAFR.GetAllMeasuringFixturesNames();
					illustrationFixturedMeasurement.Update();
					num = (short)1886453775;
					num2 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_3E4;
						case 1:
						{
							num = (short)741057004;
							short num3 = num;
							num = (short)159228396;
							switch ((num3 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								break;
							default:
								num = (short)1086259200;
								if (num != 0)
								{
									goto IL_13E;
								}
								goto IL_13E;
							}
							break;
						}
						case 2:
						case 4:
						case 13:
							goto IL_13E;
						case 3:
						{
							if (this.theAFR.Worker.StdFixturedDut == null)
							{
								num = (short)702218249;
								num2 = (int)((IntPtr)num);
								continue;
							}
							FixtureStandard stdFixturedDut = this.theAFR.Worker.StdFixturedDut;
							FixtureStandardDataOption dataState = stdFixturedDut.DataState;
							num = (short)1022165000;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 5:
							num = (short)82706435;
							num2 = (int)((IntPtr)num);
							continue;
						case 6:
							goto IL_3E6;
						case 7:
						{
							FixtureStandard stdFixturedDut;
							if (stdFixturedDut.DataState == FixtureStandardDataOption.NotSpecified)
							{
								num = (short)1820327946;
								num2 = (int)((IntPtr)num);
								continue;
							}
							this.imgCheckMultiportFixturedDut.Visibility = Visibility.Visible;
							num = (short)35651595;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 8:
						{
							FixtureStandardDataOption dataState;
							switch (dataState)
							{
							case FixtureStandardDataOption.NotSpecified:
								this.textBoxMultiportFixturedDut.Text = string.Empty;
								num = (short)40173569;
								num2 = (int)((IntPtr)num);
								continue;
							case FixtureStandardDataOption.Loaded:
							{
								FixtureStandard stdFixturedDut;
								this.textBoxMultiportFixturedDut.Text = stdFixturedDut.LoadedFilePath;
								num = (short)35979277;
								num2 = (int)((IntPtr)num);
								continue;
							}
							case FixtureStandardDataOption.Measured:
								this.textBoxMultiportFixturedDut.Text = "Measured";
								num = (short)2012282882;
								num2 = (int)((IntPtr)num);
								continue;
							default:
								num = (short)154009612;
								num2 = (int)((IntPtr)num);
								continue;
							}
							break;
						}
						case 9:
							goto IL_F6;
						case 10:
							this.imgCheckMultiportFixturedDut.Visibility = Visibility.Hidden;
							num = (short)584187918;
							num2 = (int)((IntPtr)num);
							continue;
						case 11:
						case 14:
							num = (short)1520566272;
							num2 = (int)((IntPtr)num);
							continue;
						case 12:
							num = (short)1015545860;
							num2 = (int)((IntPtr)num);
							continue;
						case 15:
							if (this.theAFR.Worker != null)
							{
								num = (short)119603205;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_F6;
						}
						break;
						IL_F6:
						this.textBoxMultiportFixturedDut.Text = string.Empty;
						this.imgCheckMultiportFixturedDut.Visibility = Visibility.Hidden;
						num = (short)1115291654;
						num2 = (int)((IntPtr)num);
						continue;
						IL_13E:
						num = (short)1480851463;
						num2 = (int)((IntPtr)num);
					}
				}
				IL_3E4:
				IL_3E6:;
			}
			catch
			{
				throw new Exception("Mutiport fxitureDut's configuration is not right.");
			}
		}

		// Token: 0x06000FFD RID: 4093 RVA: 0x0010C450 File Offset: 0x0010A650
		private void Button_Load_Std123_Click(object sender, RoutedEventArgs e)
		{
			short num = (short)1347551232;
			switch (num)
			{
			}
			for (;;)
			{
				UCtrlMeasureStd uctrlMeasureStd = sender as UCtrlMeasureStd;
				num = (short)1857945600;
				num = (short)502333442;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						return;
					case 1:
						goto IL_90;
					case 2:
						num = (short)1976172545;
						if (num == 0)
						{
						}
						if (uctrlMeasureStd == null)
						{
							num = (short)708378624;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1292369921;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				}
			}
			return;
			IL_90:
			try
			{
				for (;;)
				{
					AFRWorker worker = this.theAFR.Worker;
					UCtrlMeasureStd uctrlMeasureStd;
					string title = string.Format("Load {0} Standard Data", uctrlMeasureStd.HeaderText);
					string text = worker.ReflectStdFileExtension;
					string reflectStdFileFilter = worker.ReflectStdFileFilter;
					string text2 = this.theWindow.OpenFile(title, text, reflectStdFileFilter);
					num = (short)1349976067;
					int num2 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_1F2;
						case 1:
							goto IL_1F4;
						case 2:
							num = (short)432472064;
							num2 = (int)((IntPtr)num);
							continue;
						case 3:
						{
							if (string.IsNullOrWhiteSpace(text2))
							{
								num = (short)999096322;
								num2 = (int)((IntPtr)num);
								continue;
							}
							num = (short)731261638;
							short num3 = num;
							num = (short)1420110534;
							switch ((num3 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_1F4;
							default:
							{
								num = (short)1384906752;
								if (num == 0)
								{
								}
								text = Path.GetExtension(text2);
								worker.ReflectStdFileExtension = text;
								this.LoadingFixtureName = new FixtureNames?(uctrlMeasureStd.FixtureName);
								this.LoadingFixtureStandardType = new StandardTypes?(uctrlMeasureStd.StandardType);
								this.LoadingFixtureIllustration = uctrlMeasureStd.CloneIllustration();
								worker.LoadStd(uctrlMeasureStd.FixtureName, uctrlMeasureStd.StandardType, text2, new Action<RemapPortsArgs>(this.Remap_Ports_Of));
								this.Std_Loaded_or_Measured(uctrlMeasureStd);
								FixtureNames fixtureName = uctrlMeasureStd.FixtureName;
								num = (short)1334771713;
								num2 = (int)((IntPtr)num);
								continue;
							}
							}
							break;
						}
						}
						break;
					}
				}
				IL_1F2:
				IL_1F4:;
			}
			catch (Exception ex)
			{
				MessageBoxEx.Show(Window.GetWindow(this), "Load Fixture A Open Standard Data Failed: " + ex.Message, "", MessageBoxButton.OK, MessageBoxImage.Asterisk, -1.0, -1.0);
			}
		}

		// Token: 0x06000FFE RID: 4094 RVA: 0x0010C6AC File Offset: 0x0010A8AC
		private void Button_Meas_Std123_Click(object sender, RoutedEventArgs e)
		{
			short num;
			for (;;)
			{
				UCtrlMeasureStd uctrlMeasureStd = sender as UCtrlMeasureStd;
				num = (short)1585446914;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_67;
					case 1:
						goto IL_71;
					case 2:
						if (uctrlMeasureStd == null)
						{
							num = (short)118554624;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)640221185;
						if (num == 0)
						{
						}
						num = (short)1580728321;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				}
			}
			IL_67:
			num = (short)1808531456;
			return;
			IL_71:
			try
			{
				for (;;)
				{
					UCtrlMeasureStd uctrlMeasureStd;
					bool? flag = new WndMeasure(this.theAFR, uctrlMeasureStd.FixtureName, uctrlMeasureStd.StandardType, uctrlMeasureStd.CloneIllustration())
					{
						Owner = Window.GetWindow(this)
					}.ShowDialog();
					num = (short)1153695747;
					int num2 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num2)
						{
						case 0:
						{
							num = (short)783776648;
							short num3 = num;
							num = (short)1256094600;
							switch ((num3 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_15D;
							default:
								num = (short)2055471104;
								if (num != 0)
								{
									goto IL_94;
								}
								goto IL_94;
							}
							break;
						}
						case 1:
							goto IL_15D;
						case 2:
							this.Std_Loaded_or_Measured(uctrlMeasureStd);
							num = (short)2020343808;
							num2 = (int)((IntPtr)num);
							continue;
						case 3:
							if (flag.GetValueOrDefault())
							{
								num = (short)782630914;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_94;
						}
						break;
						IL_94:
						num = (short)369819649;
						num2 = (int)((IntPtr)num);
					}
				}
				IL_15D:;
			}
			catch (Exception ex)
			{
				MessageBoxEx.Show(Window.GetWindow(this), "Measure Fixture A Open Standard Data Failed: " + ex.Message, "", MessageBoxButton.OK, MessageBoxImage.Asterisk, -1.0, -1.0);
			}
		}

		// Token: 0x06000FFF RID: 4095 RVA: 0x0010C864 File Offset: 0x0010AA64
		private void Button_Load_AttachedMultiportDUT_Click(object sender, RoutedEventArgs e)
		{
			short num;
			try
			{
				num = (short)99287040;
				switch (num)
				{
				}
				for (;;)
				{
					AFRWorker worker = this.theAFR.Worker;
					string filter = string.Empty;
					string defaultExt = string.Empty;
					int numOfMeasurementPorts = this.theAFR.NumOfMeasurementPorts;
					filter = string.Format("S{0}P Files (*.s{0}p)|*.s{0}p|Citifile Files (*.cti;*.cit)|*.cti;*.cit|TS Files(*.ts)|*.ts|SNP Files (*.s*p)|*.s*p", numOfMeasurementPorts);
					defaultExt = string.Format("*.s{0}p", numOfMeasurementPorts);
					string text = this.theWindow.OpenFile("Load Attached DUT Standard Data", defaultExt, filter);
					num = (short)749469699;
					int num2 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_18B;
						case 1:
							goto IL_18D;
						case 2:
							num = (short)871759872;
							num2 = (int)((IntPtr)num);
							continue;
						case 3:
						{
							num = (short)1260847105;
							if (num == 0)
							{
							}
							if (!string.IsNullOrWhiteSpace(text))
							{
								Path.GetExtension(text);
								this.LoadingFixtureName = new FixtureNames?(FixtureNames.Thru);
								this.LoadingFixtureStandardType = new StandardTypes?(StandardTypes.StdFixturedDut);
								this.LoadingFixtureIllustration = this.illusMultiportFixturedDut.Clone();
								worker.LoadStdFixturedDut(text, new Action<RemapPortsArgs>(this.Remap_Ports_Of));
								this.Std_Loaded_or_Measured(null);
								num = (short)993460225;
								num2 = (int)((IntPtr)num);
								continue;
							}
							num = (short)1694848605;
							short num3 = num;
							num = (short)1892046429;
							switch ((num3 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								break;
							default:
								num = (short)251527168;
								if (num == 0)
								{
								}
								num = (short)1852506114;
								num2 = (int)((IntPtr)num);
								continue;
							}
							break;
						}
						}
						break;
					}
				}
				IL_18B:
				IL_18D:;
			}
			catch (Exception ex)
			{
				MessageBoxEx.Show(Window.GetWindow(this), "Load Attached DUT Standard Data Failed: " + ex.Message, "", MessageBoxButton.OK, MessageBoxImage.Asterisk, -1.0, -1.0);
			}
			num = (short)1151664128;
		}

		// Token: 0x06001000 RID: 4096 RVA: 0x0010CA60 File Offset: 0x0010AC60
		private void Button_Meas_AttachedMultiportDUT_Click(object sender, RoutedEventArgs e)
		{
			short num;
			try
			{
				for (;;)
				{
					bool? flag = new WndMeasure(this.theAFR, FixtureNames.Thru, StandardTypes.StdFixturedDut, null)
					{
						Owner = Window.GetWindow(this)
					}.ShowDialog();
					num = (short)1198391299;
					int num2 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num2)
						{
						case 0:
						{
							num = (short)1335203751;
							short num3 = num;
							num = (short)117217191;
							switch ((num3 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_F3;
							default:
								num = (short)1106247681;
								if (num == 0)
								{
								}
								num = (short)1912799232;
								if (num != 0)
								{
									goto IL_25;
								}
								goto IL_25;
							}
							break;
						}
						case 1:
							goto IL_F3;
						case 2:
							this.Std_Loaded_or_Measured(null);
							num = (short)1000800256;
							num2 = (int)((IntPtr)num);
							continue;
						case 3:
							if (flag.GetValueOrDefault())
							{
								num = (short)463339522;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_25;
						}
						break;
						IL_25:
						num = (short)1045102593;
						num2 = (int)((IntPtr)num);
					}
				}
				IL_F3:;
			}
			catch (Exception ex)
			{
				MessageBoxEx.Show(Window.GetWindow(this), "Measure Attached DUT Standard Data Failed: " + ex.Message, "", MessageBoxButton.OK, MessageBoxImage.Asterisk, -1.0, -1.0);
			}
			num = (short)743702528;
		}

		// Token: 0x06001001 RID: 4097 RVA: 0x0010CBB4 File Offset: 0x0010ADB4
		private void Button_Load_StdNPorts2xThru_Click(object sender, RoutedEventArgs e)
		{
			short num = (short)1981480960;
			switch (num)
			{
			}
			for (;;)
			{
				UCtrlNPortsLoadMeasure uctrlNPortsLoadMeasure = sender as UCtrlNPortsLoadMeasure;
				num = (short)439025664;
				num = (short)1108475906;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						return;
					case 1:
						goto IL_90;
					case 2:
						if (uctrlNPortsLoadMeasure == null)
						{
							num = (short)1409679360;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)385220609;
						if (num == 0)
						{
						}
						num = (short)1002110977;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				}
			}
			return;
			IL_90:
			try
			{
				for (;;)
				{
					AFRWorker worker = this.theAFR.Worker;
					UCtrlNPortsLoadMeasure uctrlNPortsLoadMeasure;
					string title = string.Format("Load Group{0} 2X Thru Standard Data", uctrlNPortsLoadMeasure.GroupNumber);
					num = (short)817299465;
					int num2 = (int)((IntPtr)num);
					for (;;)
					{
						string text2;
						switch (num2)
						{
						case 0:
						{
							string text;
							AFRDifferentialWorker.PrevThruStdFileExtension = text;
							num = (short)680853505;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 1:
							goto IL_165;
						case 2:
							goto IL_2A8;
						case 3:
						{
							if (string.IsNullOrWhiteSpace(text2))
							{
								num = (short)776142852;
								num2 = (int)((IntPtr)num);
								continue;
							}
							string text = Path.GetExtension(text2);
							worker.ThruStdFileExtension = text;
							num = (short)1748631560;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 4:
							goto IL_12F;
						case 5:
							worker.ThruStdFileExtension = AFRDifferentialWorker.PrevThruStdFileExtension;
							num = (short)1072693255;
							num2 = (int)((IntPtr)num);
							continue;
						case 6:
							goto IL_2AA;
						case 7:
							goto IL_B6;
						case 8:
							if (worker is AFRDifferentialWorker)
							{
								num = (short)2030567424;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_165;
						case 9:
							if (worker is AFRDifferentialWorker)
							{
								num = (short)154861573;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_B6;
						}
						break;
						IL_B6:
						num = (short)918830275;
						short num3 = num;
						num = (short)1668168899;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							IL_12F:
							num = (short)358154246;
							num2 = (int)((IntPtr)num);
							continue;
						default:
						{
							num = (short)965672960;
							if (num == 0)
							{
							}
							string text = worker.ThruStdFileExtension;
							string thruStdFileFilter = worker.ThruStdFileFilter;
							text2 = this.theWindow.OpenFile(title, text, thruStdFileFilter);
							num = (short)180813827;
							num2 = (int)((IntPtr)num);
							continue;
						}
						}
						IL_165:
						this.LoadingFixtureName = new FixtureNames?(uctrlNPortsLoadMeasure.FixtureName);
						this.LoadingFixtureStandardType = new StandardTypes?(StandardTypes.Std2xThru);
						this.LoadingFixtureIllustration = uctrlNPortsLoadMeasure.CloneIllustration(StandardTypes.Std2xThru);
						worker.LoadStd(uctrlNPortsLoadMeasure.FixtureName, StandardTypes.Std2xThru, text2, new Action<RemapPortsArgs>(this.Remap_Ports_Of));
						this.Std_Loaded_or_Measured(uctrlNPortsLoadMeasure);
						FixtureNames fixtureName = uctrlNPortsLoadMeasure.FixtureName;
						num = (short)1214906370;
						num2 = (int)((IntPtr)num);
					}
				}
				IL_2A8:
				IL_2AA:;
			}
			catch (Exception ex)
			{
				MessageBoxEx.Show(Window.GetWindow(this), "Load Fixture A Open Standard Data Failed: " + ex.Message, "", MessageBoxButton.OK, MessageBoxImage.Asterisk, -1.0, -1.0);
			}
		}

		// Token: 0x06001002 RID: 4098 RVA: 0x0010CEC4 File Offset: 0x0010B0C4
		private void Button_Load_StdNPortsSecond2xThru_Click(object sender, RoutedEventArgs e)
		{
			short num = (short)822738944;
			switch (num)
			{
			}
			for (;;)
			{
				UCtrlNPortsLoadMeasure uctrlNPortsLoadMeasure = sender as UCtrlNPortsLoadMeasure;
				num = (short)1497825280;
				num = (short)970653698;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						return;
					case 1:
						goto IL_7F;
					case 2:
						if (uctrlNPortsLoadMeasure == null)
						{
							num = (short)1494024192;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1259274241;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				}
			}
			return;
			IL_7F:
			num = (short)1267466241;
			if (num == 0)
			{
			}
			try
			{
				for (;;)
				{
					AFRWorker worker = this.theAFR.Worker;
					UCtrlNPortsLoadMeasure uctrlNPortsLoadMeasure;
					string title = string.Format("Load Group{0} 2X Thru Standard Data", uctrlNPortsLoadMeasure.GroupNumber);
					num = (short)200343561;
					int num2 = (int)((IntPtr)num);
					for (;;)
					{
						string text2;
						switch (num2)
						{
						case 0:
						{
							string text;
							AFRDifferentialWorker.PrevThruStdFileExtension = text;
							num = (short)2074542081;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 1:
							goto IL_165;
						case 2:
							goto IL_2AA;
						case 3:
						{
							if (string.IsNullOrWhiteSpace(text2))
							{
								num = (short)203620356;
								num2 = (int)((IntPtr)num);
								continue;
							}
							string text = Path.GetExtension(text2);
							worker.ThruStdFileExtension = text;
							num = (short)1415512072;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 4:
							goto IL_12F;
						case 5:
							worker.ThruStdFileExtension = AFRDifferentialWorker.PrevThruStdFileExtension;
							num = (short)2028797959;
							num2 = (int)((IntPtr)num);
							continue;
						case 6:
							goto IL_2AC;
						case 7:
							goto IL_B6;
						case 8:
							if (worker is AFRDifferentialWorker)
							{
								num = (short)894304256;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_165;
						case 9:
							if (worker is AFRDifferentialWorker)
							{
								num = (short)1412759557;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_B6;
						}
						break;
						IL_B6:
						num = (short)1248838580;
						short num3 = num;
						num = (short)1187234740;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							IL_12F:
							num = (short)1187643398;
							num2 = (int)((IntPtr)num);
							continue;
						default:
						{
							num = (short)1993867264;
							if (num == 0)
							{
							}
							string text = worker.ThruStdFileExtension;
							string thruStdFileFilter = worker.ThruStdFileFilter;
							text2 = this.theWindow.OpenFile(title, text, thruStdFileFilter);
							num = (short)182321155;
							num2 = (int)((IntPtr)num);
							continue;
						}
						}
						IL_165:
						FixtureNames fixtureName = uctrlNPortsLoadMeasure.FixtureName;
						FixtureNames fixtureNames = uctrlNPortsLoadMeasure.FixtureName + 1;
						this.LoadingFixtureName = new FixtureNames?(fixtureNames);
						this.LoadingFixtureStandardType = new StandardTypes?(StandardTypes.Std2xThru);
						this.LoadingFixtureIllustration = uctrlNPortsLoadMeasure.CloneIllustration(StandardTypes.Std2nd2xThru);
						worker.LoadStd(fixtureNames, StandardTypes.Std2nd2xThru, text2, new Action<RemapPortsArgs>(this.Remap_Ports_Of));
						this.Std_Loaded_or_Measured(uctrlNPortsLoadMeasure);
						num = (short)526581762;
						num2 = (int)((IntPtr)num);
					}
				}
				IL_2AA:
				IL_2AC:;
			}
			catch (Exception ex)
			{
				MessageBoxEx.Show(Window.GetWindow(this), "Load Fixture A Open Standard Data Failed: " + ex.Message, "", MessageBoxButton.OK, MessageBoxImage.Asterisk, -1.0, -1.0);
			}
		}

		// Token: 0x06001003 RID: 4099 RVA: 0x0010D1D8 File Offset: 0x0010B3D8
		private void Button_Meas_StdNPorts2xThru_Click(object sender, RoutedEventArgs e)
		{
			short num = (short)2014511104;
			switch (num)
			{
			}
			for (;;)
			{
				UCtrlNPortsLoadMeasure uctrlNPortsLoadMeasure = sender as UCtrlNPortsLoadMeasure;
				num = (short)565706752;
				num = (short)1925840898;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_7E;
					case 1:
						goto IL_90;
					case 2:
						if (uctrlNPortsLoadMeasure == null)
						{
							num = (short)1471610880;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)181469185;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				}
			}
			IL_7E:
			num = (short)1486749697;
			if (num == 0)
			{
			}
			return;
			IL_90:
			try
			{
				for (;;)
				{
					UCtrlNPortsLoadMeasure uctrlNPortsLoadMeasure;
					UserControl illus = uctrlNPortsLoadMeasure.CloneIllustration(StandardTypes.Std2xThru);
					bool? flag = new WndMeasure(this.theAFR, uctrlNPortsLoadMeasure.FixtureName, StandardTypes.Std2xThru, illus)
					{
						Owner = Window.GetWindow(this)
					}.ShowDialog();
					num = (short)1147994115;
					int num2 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num2)
						{
						case 0:
						{
							num = (short)686975985;
							short num3 = num;
							num = (short)70675441;
							switch ((num3 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_17F;
							default:
								num = (short)42336256;
								if (num != 0)
								{
									goto IL_B4;
								}
								goto IL_B4;
							}
							break;
						}
						case 1:
							goto IL_17F;
						case 2:
							this.Std_Loaded_or_Measured(uctrlNPortsLoadMeasure);
							num = (short)634257408;
							num2 = (int)((IntPtr)num);
							continue;
						case 3:
							if (flag.GetValueOrDefault())
							{
								num = (short)1341521922;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_B4;
						}
						break;
						IL_B4:
						num = (short)1532493825;
						num2 = (int)((IntPtr)num);
					}
				}
				IL_17F:;
			}
			catch (Exception ex)
			{
				MessageBoxEx.Show(Window.GetWindow(this), "Measure Fixture A Open Standard Data Failed: " + ex.Message, "", MessageBoxButton.OK, MessageBoxImage.Asterisk, -1.0, -1.0);
			}
		}

		// Token: 0x06001004 RID: 4100 RVA: 0x0010D3B0 File Offset: 0x0010B5B0
		private void Button_Meas_StdNPortsSecond2xThru_Click(object sender, RoutedEventArgs e)
		{
			short num = (short)2135949312;
			switch (num)
			{
			}
			for (;;)
			{
				UCtrlNPortsLoadMeasure uctrlNPortsLoadMeasure = sender as UCtrlNPortsLoadMeasure;
				num = (short)1168637952;
				num = (short)1762328578;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_7E;
					case 1:
						goto IL_90;
					case 2:
						if (uctrlNPortsLoadMeasure == null)
						{
							num = (short)1020264448;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1522663425;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				}
			}
			IL_7E:
			num = (short)1247084545;
			if (num == 0)
			{
			}
			return;
			IL_90:
			try
			{
				for (;;)
				{
					UCtrlNPortsLoadMeasure uctrlNPortsLoadMeasure;
					UserControl illus = uctrlNPortsLoadMeasure.CloneIllustration(StandardTypes.Std2nd2xThru);
					bool? flag = new WndMeasure(this.theAFR, uctrlNPortsLoadMeasure.FixtureName, StandardTypes.Std2nd2xThru, illus)
					{
						Owner = Window.GetWindow(this)
					}.ShowDialog();
					num = (short)2001010691;
					int num2 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num2)
						{
						case 0:
						{
							num = (short)536223300;
							short num3 = num;
							num = (short)239345220;
							switch ((num3 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_17F;
							default:
								num = (short)1752825856;
								if (num != 0)
								{
									goto IL_B4;
								}
								goto IL_B4;
							}
							break;
						}
						case 1:
							goto IL_17F;
						case 2:
							this.Std_Loaded_or_Measured(uctrlNPortsLoadMeasure);
							num = (short)1765081088;
							num2 = (int)((IntPtr)num);
							continue;
						case 3:
							if (flag.GetValueOrDefault())
							{
								num = (short)53411842;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_B4;
						}
						break;
						IL_B4:
						num = (short)426770433;
						num2 = (int)((IntPtr)num);
					}
				}
				IL_17F:;
			}
			catch (Exception ex)
			{
				MessageBoxEx.Show(Window.GetWindow(this), "Measure Fixture A Open Standard Data Failed: " + ex.Message, "", MessageBoxButton.OK, MessageBoxImage.Asterisk, -1.0, -1.0);
			}
		}

		// Token: 0x170004CB RID: 1227
		// (get) Token: 0x06001005 RID: 4101 RVA: 0x0010D588 File Offset: 0x0010B788
		// (set) Token: 0x06001006 RID: 4102 RVA: 0x0010D5F8 File Offset: 0x0010B7F8
		private int FixA1B16CharsLastScrollValue
		{
			[CompilerGenerated]
			get
			{
				short num = (short)1635589557;
				short num2 = num;
				num = (short)23862709;
				switch (num2 == num)
				{
				default:
					num = (short)1404108800;
					num = (short)1123942401;
					if (num == 0)
					{
					}
					num = (short)358809600;
					if (num == 0)
					{
					}
					return this.<FixA1B16CharsLastScrollValue>k__BackingField;
				}
			}
			[CompilerGenerated]
			set
			{
				short num = (short)1080582726;
				short num2 = num;
				num = (short)1436246598;
				switch (num2 == num)
				{
				default:
					num = (short)726532096;
					num = (short)61865985;
					if (num == 0)
					{
					}
					num = (short)1093926912;
					if (num == 0)
					{
					}
					this.<FixA1B16CharsLastScrollValue>k__BackingField = value;
					return;
				}
			}
		}

		// Token: 0x170004CC RID: 1228
		// (get) Token: 0x06001007 RID: 4103 RVA: 0x0010D668 File Offset: 0x0010B868
		private List<ScrollFixtureA1B16Chars> FixA1B16CharsScrollRange
		{
			get
			{
				short num = (short)1398472705;
				if (num == 0)
				{
				}
				num = (short)823994832;
				short num2 = num;
				num = (short)921184720;
				switch (num2 == num)
				{
				default:
					num = (short)123207680;
					break;
				case true:
					break;
				}
				num = (short)250216448;
				if (num == 0)
				{
				}
				return this._fixA1B16CharsScrollRange;
			}
		}

		// Token: 0x06001008 RID: 4104 RVA: 0x0010D6D8 File Offset: 0x0010B8D8
		private void Reset_Calculated_FixtureA1B16_Chars_ScrollRange()
		{
			short num = (short)1069744128;
			switch (num)
			{
			}
			for (;;)
			{
				UseFixtureOpenShortStdCollection useStdOpenShortFixtureA1B = this.theAFR.UseStdOpenShortFixtureA1B16;
				int count = useStdOpenShortFixtureA1B.Count;
				this.FixA1B16CharsScrollRange.Clear();
				int num2 = 0;
				int num3 = 0;
				num = (short)691994630;
				int num4 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num4)
					{
					case 0:
						if (num2 < count)
						{
							num = (short)1852309506;
							num4 = (int)((IntPtr)num);
							continue;
						}
						goto IL_1A5;
					case 1:
					case 6:
						goto IL_21;
					case 2:
					{
						FixtureNames fixtureName = useStdOpenShortFixtureA1B[num2].FixtureName;
						FixtureNames fixtureName2;
						ScrollFixtureA1B16Chars item = new ScrollFixtureA1B16Chars(num3, fixtureName2, fixtureName);
						this.FixA1B16CharsScrollRange.Add(item);
						num3++;
						num2++;
						num = (short)580714499;
						num4 = (int)((IntPtr)num);
						continue;
					}
					case 3:
					{
						num = (short)445528135;
						short num5 = num;
						num = (short)949893191;
						switch ((num5 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_21;
						default:
							num = (short)799080448;
							if (num == 0)
							{
							}
							if (num2 < count)
							{
								num = (short)870842369;
								num4 = (int)((IntPtr)num);
								continue;
							}
							goto IL_1A5;
						}
						break;
					}
					case 4:
					{
						if (num2 >= count)
						{
							num = (short)32047109;
							num4 = (int)((IntPtr)num);
							continue;
						}
						num = (short)270467072;
						num = (short)1355284481;
						if (num == 0)
						{
						}
						FixtureNames fixtureName2 = useStdOpenShortFixtureA1B[num2].FixtureName;
						num2++;
						num = (short)348979200;
						num4 = (int)((IntPtr)num);
						continue;
					}
					case 5:
						goto IL_1A5;
					}
					break;
					IL_21:
					num = (short)411303940;
					num4 = (int)((IntPtr)num);
				}
			}
			IL_1A5:
			this.scrollbarCalcdFixChars.Minimum = 0.0;
			this.scrollbarCalcdFixChars.Maximum = (double)(this.FixA1B16CharsScrollRange.Count - 1);
		}

		// Token: 0x06001009 RID: 4105 RVA: 0x0010D8B8 File Offset: 0x0010BAB8
		private void ScrollBar_CalculateddFixtureChars_Scroll(object sender, ScrollEventArgs e)
		{
			short num;
			if (!base.IsInitialized)
			{
				num = (short)818037293;
				short num2 = num;
				num = (short)584532525;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_54;
				case 1:
					break;
				default:
					num = (short)449839104;
					break;
				}
				num = (short)1456078848;
				if (num == 0)
				{
				}
				return;
			}
			IL_54:
			num = (short)1387986945;
			if (num == 0)
			{
			}
			int num3 = (int)(this.scrollbarCalcdFixChars.Track.Value + 0.5);
			this.scrollbarCalcdFixChars.Track.Value = (double)num3;
			this.UpdateCmdUI_FixtureA1B16_CalculatedCharacteristics_Scroll();
		}

		// Token: 0x0600100A RID: 4106 RVA: 0x0010D960 File Offset: 0x0010BB60
		private void WarningOfStandards()
		{
			short num = (short)1330708480;
			switch (num)
			{
			default:
			{
				num = (short)497287177;
				int num2 = (int)((IntPtr)num);
				int num4;
				int num6;
				StringBuilder stringBuilder;
				for (;;)
				{
					int num5;
					switch (num2)
					{
					case 0:
					{
						num = (short)149969285;
						short num3 = num;
						num = (short)1763989893;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_E5;
						default:
							num = (short)719257600;
							if (num == 0)
							{
							}
							num4 += (num5 - 2) * 18;
							num = (short)643366919;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 1:
						if (num5 < 1)
						{
							num = (short)19070982;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num6 = 740;
						num4 = 188;
						num = (short)1780350984;
						num2 = (int)((IntPtr)num);
						continue;
					case 2:
						num4 = 640;
						num = (short)971767811;
						num2 = (int)((IntPtr)num);
						continue;
					case 3:
						goto IL_20D;
					case 4:
						if (num4 > 640)
						{
							num = (short)1632829442;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_20D;
					case 5:
						return;
					case 6:
						goto IL_22F;
					case 7:
						goto IL_E5;
					case 8:
						if (num5 > 2)
						{
							num = (short)507379712;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_E5;
					}
					if (!base.IsInitialized)
					{
						num = (short)1484193797;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)495517696;
					stringBuilder = new StringBuilder();
					stringBuilder.AppendLine("AFR may not yield most accurate results because of:");
					stringBuilder.AppendLine(" ");
					num5 = 0;
					int num7 = this.WarningTimeResolutionAndLoss(stringBuilder, 0);
					num5 = 0 + num7;
					int num8 = this.WarningStandardsHaveDifferentZ0(stringBuilder, num5);
					num5 += num8;
					int num9 = this.WarningStandardsHaveDifferentNumberOfPoints(stringBuilder, num5);
					num5 += num9;
					int num10 = this.WarningModeConversionDisabled(stringBuilder, num5);
					num5 += num10;
					num = (short)1453064193;
					num2 = (int)((IntPtr)num);
					continue;
					IL_E5:
					num = (short)1873412100;
					num2 = (int)((IntPtr)num);
				}
				IL_20D:
				MessageBoxEx.Show(Window.GetWindow(this), stringBuilder.ToString(), "AFR Load & Measure Standards Warning", MessageBoxButton.OK, MessageBoxImage.Asterisk, (double)num6, (double)num4);
				return;
				IL_22F:
				num = (short)145489921;
				if (num == 0)
				{
				}
				return;
			}
			}
		}

		// Token: 0x170004CD RID: 1229
		// (get) Token: 0x0600100B RID: 4107 RVA: 0x0010DBB0 File Offset: 0x0010BDB0
		// (set) Token: 0x0600100C RID: 4108 RVA: 0x0010DC20 File Offset: 0x0010BE20
		private bool WarnedTimeResolutionAndLoss
		{
			[CompilerGenerated]
			get
			{
				short num = (short)1880752129;
				if (num == 0)
				{
				}
				num = (short)649840343;
				short num2 = num;
				num = (short)1009960663;
				switch (num2 == num)
				{
				default:
					num = (short)1878589440;
					break;
				case true:
					break;
				}
				num = (short)1577975808;
				if (num == 0)
				{
				}
				return this.<WarnedTimeResolutionAndLoss>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				short num = (short)803630437;
				short num2 = num;
				num = (short)2045078885;
				switch (num2 == num)
				{
				default:
					num = (short)2021785600;
					num = (short)1806630913;
					if (num == 0)
					{
					}
					num = (short)317128704;
					if (num == 0)
					{
					}
					this.<WarnedTimeResolutionAndLoss>k__BackingField = value;
					return;
				}
			}
		}

		// Token: 0x0600100D RID: 4109 RVA: 0x0010DC90 File Offset: 0x0010BE90
		private int WarningTimeResolutionAndLoss(StringBuilder stringBuilder_0, int int_0)
		{
			short num = (short)384630784;
			switch (num)
			{
			default:
			{
				num = (short)1476853771;
				int num2 = (int)((IntPtr)num);
				int num3;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						return num3;
					case 1:
						num = (short)553254915;
						num2 = (int)((IntPtr)num);
						continue;
					case 2:
					{
						if (this.WarnedTimeResolutionAndLoss)
						{
							num = (short)541458437;
							num2 = (int)((IntPtr)num);
							continue;
						}
						string[] warnings_Of_Stds = this.theAFR.Worker.Get_Warnings_Of_Stds();
						num = (short)1385627654;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 3:
					{
						string[] warnings_Of_Stds;
						if (warnings_Of_Stds.Length == 0)
						{
							num = (short)1313734666;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num3 = 0;
						string[] array = warnings_Of_Stds;
						int num4 = 0;
						num = (short)691863561;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 4:
					case 9:
						goto IL_69;
					case 5:
						goto IL_208;
					case 6:
					{
						string[] warnings_Of_Stds;
						if (warnings_Of_Stds != null)
						{
							num = (short)2018312193;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return 0;
					}
					case 7:
						return 0;
					case 8:
					{
						string[] array;
						int num4;
						if (num4 >= array.Length)
						{
							num = (short)824967168;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1848058034;
						short num5 = num;
						num = (short)1821647026;
						switch ((num5 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_69;
						default:
						{
							num = (short)1802960896;
							if (num == 0)
							{
							}
							string arg = array[num4];
							int_0++;
							stringBuilder_0.AppendLine(string.Format("{0}. {1}", int_0, arg));
							num3++;
							this.WarnedTimeResolutionAndLoss = true;
							num4++;
							num = (short)1267269636;
							num2 = (int)((IntPtr)num);
							continue;
						}
						}
						break;
					}
					case 10:
						return 0;
					}
					if (!base.IsInitialized)
					{
						num = (short)524025863;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)699269122;
					num2 = (int)((IntPtr)num);
					continue;
					IL_69:
					num = (short)670695432;
					num2 = (int)((IntPtr)num);
				}
				return num3;
				IL_208:
				num = (short)1038876673;
				if (num == 0)
				{
				}
				num = (short)1108738048;
				return 0;
			}
			}
		}

		// Token: 0x170004CE RID: 1230
		// (get) Token: 0x0600100E RID: 4110 RVA: 0x0010DEC4 File Offset: 0x0010C0C4
		// (set) Token: 0x0600100F RID: 4111 RVA: 0x0010DF34 File Offset: 0x0010C134
		private bool WarnedStandardsHaveDifferentZ0
		{
			[CompilerGenerated]
			get
			{
				short num = (short)867976898;
				short num2 = num;
				num = (short)1397114562;
				switch (num2 == num)
				{
				default:
					num = (short)1220214784;
					num = (short)391577600;
					if (num == 0)
					{
					}
					num = (short)1729691649;
					if (num == 0)
					{
					}
					return this.<WarnedStandardsHaveDifferentZ0>k__BackingField;
				}
			}
			[CompilerGenerated]
			set
			{
				short num = (short)1579614209;
				if (num == 0)
				{
				}
				num = (short)714091629;
				short num2 = num;
				num = (short)200158317;
				switch (num2 == num)
				{
				default:
					num = (short)1058996224;
					break;
				case true:
					break;
				}
				num = (short)909049856;
				if (num == 0)
				{
				}
				this.<WarnedStandardsHaveDifferentZ0>k__BackingField = value;
			}
		}

		// Token: 0x06001010 RID: 4112 RVA: 0x0010DFA4 File Offset: 0x0010C1A4
		private int WarningStandardsHaveDifferentZ0(StringBuilder stringBuilder_0, int int_0)
		{
			short num = (short)1480065037;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					return 0;
				case 1:
					return 0;
				case 2:
				{
					int num3;
					FixtureStandard[] stds;
					if (num3 >= stds.Length)
					{
						num = (short)1729232897;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)1409220616;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 3:
				{
					num = (short)1659352648;
					short num4 = num;
					num = (short)1828107848;
					switch ((num4 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						return 0;
					default:
					{
						num = (short)325320705;
						if (num == 0)
						{
						}
						num = (short)895221760;
						num = (short)1637744640;
						if (num == 0)
						{
						}
						FixtureStandard[] stds;
						double loadedSystemZ = stds[0].GetLoadedSystemZ0();
						int num3 = 1;
						num = (short)188678153;
						num2 = (int)((IntPtr)num);
						continue;
					}
					}
					break;
				}
				case 4:
					num = (short)441253895;
					num2 = (int)((IntPtr)num);
					continue;
				case 5:
					goto IL_219;
				case 6:
					return 0;
				case 7:
				{
					FixtureStandard[] stds;
					if (stds.Length != 0)
					{
						num = (short)65536003;
						num2 = (int)((IntPtr)num);
						continue;
					}
					return 0;
				}
				case 8:
				{
					int num3;
					FixtureStandard[] stds;
					double loadedSystemZ;
					if (loadedSystemZ != stds[num3].GetLoadedSystemZ0())
					{
						num = (short)504889349;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num3++;
					num = (short)1713569804;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 9:
				case 12:
					num = (short)209584130;
					num2 = (int)((IntPtr)num);
					continue;
				case 10:
				{
					FixtureStandard[] stds;
					if (stds != null)
					{
						num = (short)1155334148;
						num2 = (int)((IntPtr)num);
						continue;
					}
					return 0;
				}
				case 11:
				{
					if (this.WarnedStandardsHaveDifferentZ0)
					{
						num = (short)998899712;
						num2 = (int)((IntPtr)num);
						continue;
					}
					FixtureStandard[] stds = this.theAFR.Worker.GetStds(FixtureStandardDataOption.Loaded);
					num = (short)1884291082;
					num2 = (int)((IntPtr)num);
					continue;
				}
				}
				if (!base.IsInitialized)
				{
					num = (short)1139146758;
					num2 = (int)((IntPtr)num);
				}
				else
				{
					num = (short)1407123467;
					num2 = (int)((IntPtr)num);
				}
			}
			return 0;
			IL_219:
			int_0++;
			stringBuilder_0.AppendLine(string.Format("{0}. Loaded standards have different R values.", int_0));
			this.WarnedStandardsHaveDifferentZ0 = true;
			return 1;
		}

		// Token: 0x170004CF RID: 1231
		// (get) Token: 0x06001011 RID: 4113 RVA: 0x0010E1F4 File Offset: 0x0010C3F4
		// (set) Token: 0x06001012 RID: 4114 RVA: 0x0010E264 File Offset: 0x0010C464
		private bool WarnedStandardsHaveDifferentNumberOfPoints
		{
			[CompilerGenerated]
			get
			{
				short num = (short)668491057;
				short num2 = num;
				num = (short)439573809;
				switch (num2 == num)
				{
				default:
					num = (short)1785724928;
					num = (short)592379905;
					if (num == 0)
					{
					}
					num = (short)2079326208;
					if (num == 0)
					{
					}
					return this.<WarnedStandardsHaveDifferentNumberOfPoints>k__BackingField;
				}
			}
			[CompilerGenerated]
			set
			{
				short num = (short)1601352813;
				short num2 = num;
				num = (short)1849734253;
				switch (num2 == num)
				{
				default:
					num = (short)1114177536;
					num = (short)595525633;
					if (num == 0)
					{
					}
					num = (short)740294656;
					if (num == 0)
					{
					}
					this.<WarnedStandardsHaveDifferentNumberOfPoints>k__BackingField = value;
					return;
				}
			}
		}

		// Token: 0x06001013 RID: 4115 RVA: 0x0010E2D4 File Offset: 0x0010C4D4
		private int WarningStandardsHaveDifferentNumberOfPoints(StringBuilder stringBuilder_0, int int_0)
		{
			short num = (short)1854603264;
			switch (num)
			{
			default:
			{
				num = (short)507838489;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						FixtureStandard[] stds;
						int num3 = stds[0].Freq.Length;
						int num4 = 1;
						num = (short)2029191182;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 1:
					{
						FixtureStandard[] stds;
						if (stds != null)
						{
							num = (short)750583819;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_202;
					}
					case 2:
					{
						FixtureStandard[] stds;
						int num5;
						if (num5 >= stds.Length)
						{
							num = (short)1398079496;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_11B;
					}
					case 3:
						num = (short)937426959;
						num2 = (int)((IntPtr)num);
						continue;
					case 4:
					{
						num = (short)1179910145;
						if (num == 0)
						{
						}
						num = (short)339673088;
						if (this.WarnedStandardsHaveDifferentNumberOfPoints)
						{
							num = (short)414318605;
							num2 = (int)((IntPtr)num);
							continue;
						}
						FixtureStandard[] stds = this.theAFR.Worker.GetStds(FixtureStandardDataOption.LoadedOrMeasured);
						num = (short)533463046;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 5:
						return 0;
					case 6:
						if (this.theAFR.UseStdFixturedDut)
						{
							num = (short)1619132439;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_202;
					case 7:
						return 0;
					case 8:
						goto IL_202;
					case 9:
					{
						FixtureStandard[] stds;
						int num4;
						if (num4 >= stds.Length)
						{
							num = (short)1806827527;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1879113748;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 10:
					case 21:
						num = (short)1854603266;
						num2 = (int)((IntPtr)num);
						continue;
					case 11:
						num = (short)1145765900;
						num2 = (int)((IntPtr)num);
						continue;
					case 12:
					{
						FixtureStandard[] stds;
						if (stds.Length != 0)
						{
							num = (short)2033123347;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_202;
					}
					case 13:
						return 0;
					case 14:
					case 16:
						num = (short)1655570441;
						num2 = (int)((IntPtr)num);
						continue;
					case 15:
					{
						FixtureStandard[] stds;
						if (stds.Length != 0)
						{
							num = (short)1449525248;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return 0;
					}
					case 17:
						goto IL_3CB;
					case 18:
					{
						FixtureStandard[] stds;
						int num5;
						int num6;
						if (stds[num5].Freq.Length != num6)
						{
							num = (short)902955030;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num5++;
						num = (short)717750293;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 19:
					{
						FixtureStandard[] stds;
						int num6 = stds[0].Freq.Length;
						int num5 = 1;
						num = (short)1756823562;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 20:
					{
						FixtureStandard[] stds;
						int num3;
						int num4;
						if (stds[num4].Freq.Length == num3)
						{
							num4++;
							num = (short)919339024;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)724473693;
						short num7 = num;
						num = (short)1696569181;
						switch ((num7 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_11B;
						default:
							num = (short)954662912;
							if (num == 0)
							{
							}
							num = (short)1374814225;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 22:
						goto IL_3F0;
					case 23:
						num = (short)2049114113;
						num2 = (int)((IntPtr)num);
						continue;
					case 24:
					{
						FixtureStandard[] stds;
						if (stds != null)
						{
							num = (short)61997059;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return 0;
					}
					}
					if (!base.IsInitialized)
					{
						num = (short)476577797;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)951910404;
					num2 = (int)((IntPtr)num);
					continue;
					IL_11B:
					num = (short)1942355986;
					num2 = (int)((IntPtr)num);
					continue;
					IL_202:
					num = (short)1628504088;
					num2 = (int)((IntPtr)num);
				}
				return 0;
				IL_3CB:
				int_0++;
				stringBuilder_0.AppendLine(string.Format("{0}. Standards have different number of frequency points. All standards MUST have same number of points.", int_0));
				this.WarnedStandardsHaveDifferentNumberOfPoints = true;
				return 1;
				IL_3F0:
				int_0++;
				stringBuilder_0.AppendLine(string.Format("{0}. Please check the frequency range of Fixture and Fixtured DUT. All standards MUST have same frequency range.", int_0));
				this.WarnedStandardsHaveDifferentNumberOfPoints = true;
				return 1;
			}
			}
		}

		// Token: 0x170004D0 RID: 1232
		// (get) Token: 0x06001014 RID: 4116 RVA: 0x0010E6F8 File Offset: 0x0010C8F8
		// (set) Token: 0x06001015 RID: 4117 RVA: 0x0010E768 File Offset: 0x0010C968
		public bool WarnedModeConversionDisalbed
		{
			[CompilerGenerated]
			get
			{
				short num = (short)1827531239;
				short num2 = num;
				num = (short)1088612839;
				switch (num2 == num)
				{
				default:
					num = (short)188088320;
					break;
				case true:
					break;
				}
				num = (short)1619066881;
				if (num == 0)
				{
				}
				num = (short)1329790976;
				if (num == 0)
				{
				}
				return this.<WarnedModeConversionDisalbed>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				short num = (short)759215038;
				short num2 = num;
				num = (short)614642622;
				switch (num2 == num)
				{
				default:
					num = (short)1262419968;
					break;
				case true:
					break;
				}
				num = (short)199819265;
				if (num == 0)
				{
				}
				num = (short)718209024;
				if (num == 0)
				{
				}
				this.<WarnedModeConversionDisalbed>k__BackingField = value;
			}
		}

		// Token: 0x06001016 RID: 4118 RVA: 0x0010E7D8 File Offset: 0x0010C9D8
		private int WarningModeConversionDisabled(StringBuilder stringBuilder_0, int int_0)
		{
			short num = (short)295108611;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
				case 19:
					num = (short)151912457;
					num2 = (int)((IntPtr)num);
					continue;
				case 1:
				{
					int num3 = 0;
					num = (short)1475608576;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 2:
					return 0;
				case 3:
					goto IL_23C;
				case 4:
				{
					FixtureStandard[] stds;
					if (stds.Length != 0)
					{
						num = (short)953024513;
						num2 = (int)((IntPtr)num);
						continue;
					}
					return 0;
				}
				case 5:
					return 0;
				case 6:
				{
					if (!UserSettings.Instance.Tweaks.ModeConversionOn)
					{
						num = (short)10354690;
						num2 = (int)((IntPtr)num);
						continue;
					}
					FixtureStandard[] stds = this.theAFR.Worker.GetStds(FixtureStandardDataOption.LoadedOrMeasured);
					num = (short)1183973390;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 7:
					return 0;
				case 8:
					return 0;
				case 9:
				{
					int num3;
					FixtureStandard[] stds;
					if (num3 >= stds.Length)
					{
						num = (short)1142554629;
						num2 = (int)((IntPtr)num);
						continue;
					}
					bool? flag = stds[num3].IsSingleEndedParamersAvailable();
					num = (short)1671561226;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 10:
				{
					bool? flag;
					if (flag != null)
					{
						num = (short)1947140112;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_2DC;
				}
				case 11:
				{
					bool? flag;
					if (!flag.Value)
					{
						num = (short)1659437068;
						num2 = (int)((IntPtr)num);
						continue;
					}
					int num3;
					num3++;
					num = (short)2087583763;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 12:
					goto IL_2DC;
				case 13:
					break;
				case 14:
				{
					num = (short)526138422;
					short num4 = num;
					num = (short)1211579446;
					switch ((num4 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
					{
						num = (short)1538064384;
						if (num == 0)
						{
						}
						FixtureStandard[] stds;
						if (stds != null)
						{
							num = (short)108199953;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return 0;
					}
					}
					break;
				}
				case 15:
					num = (short)1429012486;
					num2 = (int)((IntPtr)num);
					continue;
				case 16:
					num = (short)1933443083;
					num2 = (int)((IntPtr)num);
					continue;
				case 17:
					num = (short)815661060;
					num2 = (int)((IntPtr)num);
					continue;
				case 18:
					if (!this.theAFR.IsSingleEnded)
					{
						num = (short)17629199;
						num2 = (int)((IntPtr)num);
						continue;
					}
					return 0;
				default:
					goto IL_23C;
				}
				if (this.WarnedModeConversionDisalbed)
				{
					num = (short)1519452161;
					if (num == 0)
					{
					}
					num = (short)19726336;
					num = (short)552009735;
					num2 = (int)((IntPtr)num);
					continue;
				}
				num = (short)281673746;
				num2 = (int)((IntPtr)num);
				continue;
				IL_23C:
				if (!base.IsInitialized)
				{
					num = (short)1497497608;
					num2 = (int)((IntPtr)num);
				}
				else
				{
					num = (short)1328480269;
					num2 = (int)((IntPtr)num);
				}
			}
			return 0;
			IL_2DC:
			int_0++;
			stringBuilder_0.AppendLine(string.Format("{0}. AFR Mode Conversion cannot be computed with just mixed mode data.", int_0));
			this.WarnedModeConversionDisalbed = true;
			return 1;
		}

		// Token: 0x06001017 RID: 4119 RVA: 0x0010EAEC File Offset: 0x0010CCEC
		private void Button_EditImpedance_Click(object sender, RoutedEventArgs e)
		{
			short num;
			try
			{
				num = (short)546242564;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_137;
					case 1:
						goto IL_173;
					case 2:
						goto IL_AE;
					case 3:
						if (this._advFixCharsCfgs.Count == 0)
						{
							num = (short)393412613;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_AE;
					case 4:
						goto IL_6D;
					case 5:
						break;
					case 6:
						if (this._advFixCharsCfgs != null)
						{
							num = (short)260243463;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					case 7:
						num = (short)134742019;
						num2 = (int)((IntPtr)num);
						continue;
					default:
						goto IL_6D;
					}
					IL_4A:
					this.ResetAdvFixCharsCfgs();
					this._needResetAdvFixCharsCfgs = false;
					num = (short)406585346;
					num2 = (int)((IntPtr)num);
					continue;
					IL_6D:
					if (!this._needResetAdvFixCharsCfgs)
					{
						num = (short)724303872;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_4A;
					IL_AE:
					num = (short)441780313;
					short num3 = num;
					num = (short)175179865;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						IL_137:
						num = (short)32768006;
						num2 = (int)((IntPtr)num);
						break;
					default:
						num = (short)122617856;
						if (num == 0)
						{
						}
						new WndMeasureImpedance(this.theAFR, this._showOneWay, this._advFixCharsCfgs.ToArray())
						{
							Owner = Window.GetWindow(this)
						}.ShowDialog();
						this.UpdateCmdUI_CalculatedCharacteristics();
						num = (short)969211905;
						num2 = (int)((IntPtr)num);
						break;
					}
				}
				IL_173:;
			}
			catch (Exception ex)
			{
				this._needResetAdvFixCharsCfgs = true;
				MessageBoxEx.Show(Window.GetWindow(this), ex.Message, "Measure Fixture Impedance", MessageBoxButton.OK, MessageBoxImage.Asterisk, -1.0, -1.0);
			}
			num = (short)1298726912;
			num = (short)575733761;
			if (num == 0)
			{
			}
		}

		// Token: 0x06001018 RID: 4120 RVA: 0x0010ECDC File Offset: 0x0010CEDC
		private void ResetAdvFixCharsCfgs()
		{
			short num = (short)772669440;
			switch (num)
			{
			}
			for (;;)
			{
				FixtureNames[] allMeasuringFixturesNames = this.theAFR.GetAllMeasuringFixturesNames();
				this._advFixCharsCfgs = new List<AdvancedFixtureCharacterizationConfig>(allMeasuringFixturesNames.Length);
				FixtureNames[] array = allMeasuringFixturesNames;
				int num2 = 0;
				num = (short)340721714;
				int num3 = (int)((IntPtr)num);
				for (;;)
				{
					ImpedanceProfile impedanceProfile;
					ImpedanceProfile impedanceProfile2;
					int num4;
					ImpedanceProfile[] array2;
					AdvancedFixtureCharacterizationConfig advancedFixtureCharacterizationConfig;
					string text;
					double num5;
					double num6;
					double num7;
					bool flag;
					bool flag2;
					ImpedanceProfile zprofileDut;
					ImpedanceProfile[] impedanceProfileOfMeasuredStd;
					FixtureNames fixName;
					CalculatedFixtureCharacteristics calculatedFixtureCharacteristics;
					int num9;
					switch (num3)
					{
					case 0:
					{
						ImpedanceProfile[] impedanceProfileOfMeasuredFixtureDut;
						if (impedanceProfileOfMeasuredFixtureDut != null)
						{
							num = (short)1586757694;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_47A;
					}
					case 1:
					{
						FixtureNames nameOfFixture;
						if (nameOfFixture.ToString().Contains("FixtureB"))
						{
							num = (short)2134245395;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_260;
					}
					case 2:
						if (!string.IsNullOrWhiteSpace(impedanceProfile.NameOfStd))
						{
							num = (short)1852244029;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_8AC;
					case 3:
					{
						FixtureNames nameOfFixture = impedanceProfile2.NameOfFixture;
						num = (short)1609629753;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 4:
					case 51:
						num = (short)749273161;
						num3 = (int)((IntPtr)num);
						continue;
					case 5:
						if (impedanceProfile.NameOfStd.ToLower().Contains("thru"))
						{
							num = (short)2147024956;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_8AC;
					case 6:
						if (num4 >= array2.Length)
						{
							num = (short)990773260;
							num3 = (int)((IntPtr)num);
							continue;
						}
						array2[num4].IsOneWayData = true;
						num4++;
						num = (short)903675945;
						num3 = (int)((IntPtr)num);
						continue;
					case 7:
						return;
					case 8:
						if (this._showOneWay)
						{
							num = (short)1371209763;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_13E;
					case 9:
						if (this.theAFR.IsDifferential)
						{
							num = (short)510525450;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_766;
					case 10:
						num = (short)893845522;
						num3 = (int)((IntPtr)num);
						continue;
					case 11:
						num = (short)409337856;
						num = (short)2000093201;
						num3 = (int)((IntPtr)num);
						continue;
					case 12:
						num = (short)2067267623;
						num3 = (int)((IntPtr)num);
						continue;
					case 13:
						if (impedanceProfile.IsTCC)
						{
							num = (short)1475412005;
							num3 = (int)((IntPtr)num);
							continue;
						}
						advancedFixtureCharacterizationConfig.Name = text;
						num = (short)1478230091;
						num3 = (int)((IntPtr)num);
						continue;
					case 14:
					case 33:
						advancedFixtureCharacterizationConfig.DefaultMarkerPositionMeasuringFixtureZ0 = num5;
						advancedFixtureCharacterizationConfig.MarkerPositionMeasuringFixtureZ0 = num5;
						advancedFixtureCharacterizationConfig.MeasuredFixtureZ0 = impedanceProfile.GetXYData().GetItem2WhereItem1Equals(num5);
						advancedFixtureCharacterizationConfig.MarkerPositionGatingS11FixtureOn1PortStandard = num6;
						advancedFixtureCharacterizationConfig.DefaultMarkerPositionGatingS11FixtureOn1PortStandard = num6;
						advancedFixtureCharacterizationConfig.CalculatedParentFixtureChars.GateStopA11 = num6 * 2.0;
						advancedFixtureCharacterizationConfig.MarkerPositionSettingDesiredFixtureLength = num7;
						advancedFixtureCharacterizationConfig.DefaultMarkerPositionSettingDesiredFixtureLength = num7;
						this._advFixCharsCfgs.Add(advancedFixtureCharacterizationConfig);
						num4++;
						num = (short)227737636;
						num3 = (int)((IntPtr)num);
						continue;
					case 15:
						num = (short)1100742682;
						num3 = (int)((IntPtr)num);
						continue;
					case 16:
					case 23:
					case 24:
					case 42:
						goto IL_47A;
					case 17:
						flag = (impedanceProfile2.NameOfParameter == "TDD22");
						goto IL_6F9;
					case 18:
						if (this.theAFR.IsMultiFixturesCharacterization)
						{
							num = (short)21692485;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_766;
					case 19:
						num = (short)737083448;
						num3 = (int)((IntPtr)num);
						continue;
					case 20:
						flag = false;
						goto IL_6F9;
					case 21:
						if (this.theAFR.IsMultiFixturesCharacterization)
						{
							num = (short)1252458526;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_503;
					case 22:
						flag2 = false;
						goto IL_41F;
					case 25:
						num = (short)1866924053;
						num3 = (int)((IntPtr)num);
						continue;
					case 26:
						if (!impedanceProfile.NameOfStd.Contains("Open"))
						{
							num = (short)74252333;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_579;
					case 27:
						num = (short)2015232000;
						num3 = (int)((IntPtr)num);
						continue;
					case 28:
						if (string.Compare(impedanceProfile.NameOfParameter, impedanceProfile2.NameOfParameter, true) == 0)
						{
							num = (short)1742929951;
							num3 = (int)((IntPtr)num);
							continue;
						}
						num = (short)2007957513;
						num3 = (int)((IntPtr)num);
						continue;
					case 29:
					case 41:
						num = (short)707919878;
						num3 = (int)((IntPtr)num);
						continue;
					case 30:
						zprofileDut = impedanceProfile2;
						num = (short)67108887;
						num3 = (int)((IntPtr)num);
						continue;
					case 31:
						zprofileDut = impedanceProfile2;
						num = (short)377552912;
						num3 = (int)((IntPtr)num);
						continue;
					case 32:
						zprofileDut = impedanceProfile2;
						num = (short)880934956;
						num3 = (int)((IntPtr)num);
						continue;
					case 34:
						goto IL_579;
					case 35:
						array2 = impedanceProfileOfMeasuredStd;
						num4 = 0;
						num = (short)213057565;
						num3 = (int)((IntPtr)num);
						continue;
					case 36:
					case 72:
						num = (short)1213595719;
						num3 = (int)((IntPtr)num);
						continue;
					case 37:
						advancedFixtureCharacterizationConfig.Name = "Comm. " + text;
						num = (short)1889665082;
						num3 = (int)((IntPtr)num);
						continue;
					case 38:
						num = (short)2053373999;
						num3 = (int)((IntPtr)num);
						continue;
					case 39:
					{
						ImpedanceProfile[] impedanceProfileOfMeasuredFixtureDut;
						if (impedanceProfileOfMeasuredFixtureDut != null)
						{
							num = (short)1523449910;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_2AC;
					}
					case 40:
						if (this.theAFR.IsSingleEnded)
						{
							num = (short)243138585;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_503;
					case 43:
						if (this.theAFR.GatingOnDutMeasurement)
						{
							num = (short)1684471835;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_47A;
					case 44:
						num = (short)543490049;
						if (num == 0)
						{
							goto IL_47A;
						}
						goto IL_47A;
					case 45:
						num = (short)1717698608;
						num3 = (int)((IntPtr)num);
						continue;
					case 46:
					case 59:
						num = (short)1749483584;
						num3 = (int)((IntPtr)num);
						continue;
					case 47:
						flag2 = (impedanceProfile2.NameOfParameter == "TDD22");
						goto IL_41F;
					case 48:
						if (impedanceProfile.NameOfStd.Contains("Short"))
						{
							num = (short)1310130210;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_260;
					case 49:
						if (this.theAFR.IsDifferential)
						{
							num = (short)1976041475;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_260;
					case 50:
					{
						num = (short)339896176;
						short num8 = num;
						num = (short)1263298416;
						switch ((num8 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_16D;
						default:
							num = (short)1325334528;
							if (num != 0)
							{
								goto IL_36F;
							}
							goto IL_36F;
						}
						break;
					}
					case 52:
						goto IL_36F;
					case 53:
					{
						if (num2 >= array.Length)
						{
							num = (short)187039751;
							num3 = (int)((IntPtr)num);
							continue;
						}
						fixName = array[num2];
						calculatedFixtureCharacteristics = this.theAFR.CalculatedFixtureChars[fixName];
						impedanceProfileOfMeasuredStd = calculatedFixtureCharacteristics.GetImpedanceProfileOfMeasuredStd();
						ImpedanceProfile[] impedanceProfileOfMeasuredFixtureDut = calculatedFixtureCharacteristics.GetImpedanceProfileOfMeasuredFixtureDut();
						num5 = calculatedFixtureCharacteristics.Get_Default_MarkerPosition_FixtureZ0();
						num6 = calculatedFixtureCharacteristics.Get_Default_MarkerPosition_Gate();
						num7 = calculatedFixtureCharacteristics.Get_Default_MarkerPosition_FixtureLength();
						num = (short)829489160;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 54:
					{
						ImpedanceProfile[] impedanceProfileOfMeasuredFixtureDut;
						array2 = impedanceProfileOfMeasuredFixtureDut;
						num4 = 0;
						num = (short)1348599867;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 55:
						goto IL_2AC;
					case 56:
						if (impedanceProfile.NameOfParameter == "TDD11")
						{
							num = (short)566165515;
							num3 = (int)((IntPtr)num);
							continue;
						}
						num = (short)58327060;
						num3 = (int)((IntPtr)num);
						continue;
					case 57:
					{
						FixtureNames nameOfFixture;
						if (nameOfFixture.ToString().Contains("FixtureB"))
						{
							num = (short)1731330063;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_260;
					}
					case 58:
					case 74:
					case 75:
						advancedFixtureCharacterizationConfig.PlotTitle = impedanceProfile.NameOfParameter;
						num = (short)1310130178;
						num3 = (int)((IntPtr)num);
						continue;
					case 60:
						advancedFixtureCharacterizationConfig.TraceName = string.Format("{0} of {1}", impedanceProfile.NameOfParameter, impedanceProfile.NameOfStd);
						num = (short)1423179809;
						num3 = (int)((IntPtr)num);
						continue;
					case 61:
						num = (short)971309061;
						num3 = (int)((IntPtr)num);
						continue;
					case 62:
					{
						ImpedanceProfile[] impedanceProfileOfMeasuredFixtureDut;
						ImpedanceProfile[] array3 = impedanceProfileOfMeasuredFixtureDut;
						num9 = 0;
						num = (short)911409156;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 63:
						advancedFixtureCharacterizationConfig.Name = "Diff. " + text;
						num = (short)683606090;
						num3 = (int)((IntPtr)num);
						continue;
					case 64:
						goto IL_16D;
					case 65:
						num2++;
						num = (short)1616773172;
						num3 = (int)((IntPtr)num);
						continue;
					case 66:
						goto IL_13E;
					case 67:
						if (impedanceProfile.NameOfParameter == "TDD11")
						{
							num = (short)1779892262;
							num3 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1664548886;
						num3 = (int)((IntPtr)num);
						continue;
					case 68:
						zprofileDut = impedanceProfile2;
						num = (short)962330648;
						num3 = (int)((IntPtr)num);
						continue;
					case 69:
					{
						FixtureNames nameOfFixture = impedanceProfile2.NameOfFixture;
						num = (short)659423233;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 70:
						if (impedanceProfile.IsTDD)
						{
							num = (short)1308819519;
							num3 = (int)((IntPtr)num);
							continue;
						}
						num = (short)802619405;
						num3 = (int)((IntPtr)num);
						continue;
					case 71:
						if (num4 >= array2.Length)
						{
							num = (short)1595736129;
							num3 = (int)((IntPtr)num);
							continue;
						}
						impedanceProfile = array2[num4];
						zprofileDut = null;
						num = (short)2105278507;
						num3 = (int)((IntPtr)num);
						continue;
					case 73:
					{
						ImpedanceProfile[] array3;
						if (num9 >= array3.Length)
						{
							num = (short)2073100330;
							num3 = (int)((IntPtr)num);
							continue;
						}
						impedanceProfile2 = array3[num9];
						num = (short)1896939560;
						num3 = (int)((IntPtr)num);
						continue;
					}
					}
					break;
					IL_13E:
					array2 = impedanceProfileOfMeasuredStd;
					num4 = 0;
					num = (short)956563528;
					num3 = (int)((IntPtr)num);
					continue;
					IL_16D:
					if (num4 >= array2.Length)
					{
						num = (short)13697079;
						num3 = (int)((IntPtr)num);
						continue;
					}
					array2[num4].IsOneWayData = true;
					num4++;
					num = (short)1567555630;
					num3 = (int)((IntPtr)num);
					continue;
					IL_260:
					num9++;
					num = (short)1753219123;
					num3 = (int)((IntPtr)num);
					continue;
					IL_6F9:
					if (flag | (impedanceProfile.NameOfParameter == "TCC11" && impedanceProfile2.NameOfParameter == "TCC22"))
					{
						num = (short)609288224;
						num3 = (int)((IntPtr)num);
						continue;
					}
					goto IL_260;
					IL_41F:
					if (flag2 | (impedanceProfile.NameOfParameter == "TCC11" && impedanceProfile2.NameOfParameter == "TCC22"))
					{
						num = (short)738525252;
						num3 = (int)((IntPtr)num);
						continue;
					}
					goto IL_260;
					IL_2AC:
					num5 /= 2.0;
					num6 /= 2.0;
					num7 /= 2.0;
					num = (short)677183554;
					num3 = (int)((IntPtr)num);
					continue;
					IL_36F:
					num = (short)2050621493;
					num3 = (int)((IntPtr)num);
					continue;
					IL_47A:
					advancedFixtureCharacterizationConfig = new AdvancedFixtureCharacterizationConfig(calculatedFixtureCharacteristics, impedanceProfile, zprofileDut);
					text = fixName.ToString().Replace("Fixture", "Z");
					num = (short)113442886;
					num3 = (int)((IntPtr)num);
					continue;
					IL_503:
					num = (short)303562780;
					num3 = (int)((IntPtr)num);
					continue;
					IL_579:
					num = (short)496697411;
					num3 = (int)((IntPtr)num);
					continue;
					IL_766:
					num = (short)332005425;
					num3 = (int)((IntPtr)num);
					continue;
					IL_8AC:
					advancedFixtureCharacterizationConfig.TraceName = string.Format("{0} of {1} {2}", impedanceProfile.NameOfParameter, impedanceProfile.NameOfFixture, impedanceProfile.NameOfStd);
					num = (short)1232207886;
					num3 = (int)((IntPtr)num);
				}
			}
		}

		// Token: 0x06001019 RID: 4121 RVA: 0x0010F7A4 File Offset: 0x0010D9A4
		private void tBoxSRTime_TextChanged(object sender, EventArgs e)
		{
			short num;
			for (;;)
			{
				num = (short)1567686656;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 1:
						goto IL_1D2;
					case 2:
						goto IL_5C;
					}
					if (this._ignoreValueChangedEvent)
					{
						num = (short)598540289;
						num2 = (int)((IntPtr)num);
					}
					else
					{
						num = (short)127336448;
						num = (short)662110210;
						num2 = (int)((IntPtr)num);
					}
				}
				IL_5C:
				try
				{
					for (;;)
					{
						double num3 = 0.0;
						double.TryParse(this.tBoxSRTime.Text, out num3);
						num = (short)383385603;
						num2 = (int)((IntPtr)num);
						for (;;)
						{
							switch (num2)
							{
							case 0:
								goto IL_186;
							case 1:
								num = (short)1010434050;
								num2 = (int)((IntPtr)num);
								continue;
							case 2:
								goto IL_188;
							case 3:
								if (this.winTDGating == null)
								{
									num = (short)1745420289;
									num2 = (int)((IntPtr)num);
									continue;
								}
								this.theAFR.NeedReCharacterize = true;
								num = (short)786235397;
								num2 = (int)((IntPtr)num);
								continue;
							case 4:
								goto IL_B6;
							case 5:
								if (!this.winTDGating.VerifyAndUpdateStepRiseTime(ref num3))
								{
									num = (short)1603469318;
									num2 = (int)((IntPtr)num);
									continue;
								}
								goto IL_B6;
							case 6:
								this.tBoxSRTime.Text = string.Format("{0:0.0000}", num3);
								num = (short)1729888260;
								num2 = (int)((IntPtr)num);
								continue;
							}
							break;
							IL_B6:
							double num4 = this.winTDGating.CalculateCoefficientFromStepRiseTime(num3);
							TimeDomain.TDWinBeta = new float?((float)num4);
							this._needResetAdvFixCharsCfgs = true;
							num = (short)1695088640;
							num2 = (int)((IntPtr)num);
						}
					}
					IL_186:
					IL_188:;
				}
				catch (Exception ex)
				{
					MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Exclamation);
				}
				num = (short)1619273206;
				short num5 = num;
				num = (short)1321870838;
				switch ((num5 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					continue;
				}
				break;
			}
			goto IL_1DA;
			IL_1D2:
			this._ignoreValueChangedEvent = false;
			return;
			IL_1DA:
			num = (short)1203372032;
			if (num == 0)
			{
			}
			num = (short)1283522561;
			if (num == 0)
			{
			}
		}

		// Token: 0x0600101A RID: 4122 RVA: 0x0010F9CC File Offset: 0x0010DBCC
		private void UpdateUI_TDSettings()
		{
			short num = (short)821428224;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_98;
				case 1:
					num = (short)2143813632;
					num = (short)1192427522;
					num2 = (int)((IntPtr)num);
					continue;
				case 2:
					if (!this.theAFR.IsBandLimitedDevice)
					{
						num = (short)1942159363;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_36;
				case 3:
					goto IL_EE;
				default:
					goto IL_98;
				}
				IL_69:
				num = (short)189530113;
				num2 = (int)((IntPtr)num);
				continue;
				IL_98:
				if (this.theAFR.AllStandardsMeasured)
				{
					goto IL_69;
				}
				IL_36:
				num = (short)768965690;
				short num3 = num;
				num = (short)1076067386;
				switch ((num3 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_69;
				}
				break;
			}
			num = (short)1175257089;
			if (num == 0)
			{
			}
			num = (short)1321795584;
			if (num == 0)
			{
			}
			this.expanderTDSettings.Visibility = Visibility.Collapsed;
			return;
			IL_EE:
			this.expanderTDSettings.Visibility = Visibility.Visible;
		}

		// Token: 0x0600101B RID: 4123 RVA: 0x0010FAD4 File Offset: 0x0010DCD4
		private void Button_SaveMeasurements_Click(object sender, RoutedEventArgs e)
		{
			short num;
			try
			{
				num = (short)1568276480;
				switch (num)
				{
				}
				for (;;)
				{
					bool? flag = new WndBrowseFolderAndFileBaseName(this.theAFR)
					{
						Owner = Window.GetWindow(this)
					}.ShowDialog();
					num = (short)1938489349;
					int num2 = (int)((IntPtr)num);
					for (;;)
					{
						string message;
						double msgBoxWidth;
						double num4;
						string[] array2;
						switch (num2)
						{
						case 0:
						{
							string[] array;
							int num3;
							if (File.Exists(array[num3]))
							{
								num = (short)580255764;
								num2 = (int)((IntPtr)num);
								continue;
							}
							num3++;
							num = (short)984481818;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 1:
						{
							string[] array;
							int num3;
							if (num3 >= array.Length)
							{
								num = (short)1735852057;
								num2 = (int)((IntPtr)num);
								continue;
							}
							num = (short)204603392;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 2:
						{
							StringBuilder stringBuilder;
							message = stringBuilder.ToString();
							msgBoxWidth = 740.0;
							num4 = 188.0;
							num = (short)908394511;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 3:
							num4 = 640.0;
							num = (short)1247936533;
							num2 = (int)((IntPtr)num);
							continue;
						case 4:
							goto IL_4AC;
						case 5:
							if (flag.GetValueOrDefault())
							{
								num = (short)93913098;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_270;
						case 6:
						{
							string[] array;
							int num3;
							if (num3 >= array.Length)
							{
								num = (short)96206850;
								num2 = (int)((IntPtr)num);
								continue;
							}
							string value = array[num3];
							StringBuilder stringBuilder;
							stringBuilder.AppendLine(value);
							num3++;
							num = (short)151126027;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 7:
						{
							StringBuilder stringBuilder = new StringBuilder();
							stringBuilder.AppendLine("Measured standards have been saved to:");
							stringBuilder.AppendLine(" ");
							string[] array = array2;
							int num3 = 0;
							num = (short)753926167;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 8:
							if (num4 > 640.0)
							{
								goto IL_1A2;
							}
							goto IL_A4;
						case 9:
							goto IL_270;
						case 10:
						{
							string[] array = this.theAFR.SaveMeasuredStandards_PeekFileNames();
							int num3 = 0;
							num = (short)474349584;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 11:
						case 23:
							num = (short)1865482246;
							num2 = (int)((IntPtr)num);
							continue;
						case 12:
							num = (short)1395130372;
							num2 = (int)((IntPtr)num);
							continue;
						case 13:
							if (array2 != null)
							{
								num = (short)1330642958;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_A4;
						case 14:
							num = (short)1349124114;
							num2 = (int)((IntPtr)num);
							continue;
						case 15:
							if (array2.Length > 2)
							{
								num = (short)65863697;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_76;
						case 16:
						case 26:
							num = (short)386007041;
							num2 = (int)((IntPtr)num);
							continue;
						case 17:
							num4 += (double)((array2.Length - 2) * 18);
							num = (short)1773142040;
							num2 = (int)((IntPtr)num);
							continue;
						case 18:
						{
							num = (short)178388993;
							if (num == 0)
							{
							}
							num = (short)783224258;
							short num5 = num;
							num = (short)1537936834;
							switch ((num5 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_1A2;
							default:
								num = (short)815005696;
								if (num == 0)
								{
								}
								if (array2.Length != 0)
								{
									num = (short)664076295;
									num2 = (int)((IntPtr)num);
									continue;
								}
								goto IL_A4;
							}
							break;
						}
						case 19:
							if (MessageBoxEx.Show(this.theWindow, "Measured standard file already exists. Do you want to replace it?", "Save All Measurements", MessageBoxButton.YesNo, MessageBoxImage.Question, -1.0, -1.0) != MessageBoxResult.Yes)
							{
								num = (short)1451163660;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_38;
						case 20:
							num = (short)788135955;
							num2 = (int)((IntPtr)num);
							continue;
						case 21:
							goto IL_A4;
						case 22:
							goto IL_4AE;
						case 24:
							goto IL_76;
						case 25:
							goto IL_38;
						}
						break;
						IL_38:
						array2 = this.theAFR.SaveMeasuredStandards();
						message = "None measured standard saved.";
						msgBoxWidth = -1.0;
						num4 = -1.0;
						num = (short)933298189;
						num2 = (int)((IntPtr)num);
						continue;
						IL_76:
						num = (short)1618345992;
						num2 = (int)((IntPtr)num);
						continue;
						IL_A4:
						MessageBoxEx.Show(this.theWindow, message, "Save ALL Measurements", MessageBoxButton.OK, MessageBoxImage.Asterisk, msgBoxWidth, num4);
						num = (short)639959049;
						num2 = (int)((IntPtr)num);
						continue;
						IL_1A2:
						num = (short)450428931;
						num2 = (int)((IntPtr)num);
						continue;
						IL_270:
						num = (short)2129592342;
						num2 = (int)((IntPtr)num);
					}
				}
				IL_4AC:
				IL_4AE:;
			}
			catch (Exception ex)
			{
				MessageBoxEx.Show(Window.GetWindow(this), ex.Message, "Save All Measurements", MessageBoxButton.OK, MessageBoxImage.Asterisk, -1.0, -1.0);
			}
			num = (short)900202496;
		}

		// Token: 0x0600101C RID: 4124 RVA: 0x0010FFE8 File Offset: 0x0010E1E8
		private void ButtonBack_Click(object sender, RoutedEventArgs e)
		{
			short num = (short)1182728193;
			if (num == 0)
			{
			}
			num = (short)2023292928;
			num = (short)1436065919;
			short num2 = num;
			num = (short)187998335;
			switch (num2 == num)
			{
			default:
				num = (short)1752301568;
				if (num == 0)
				{
				}
				this.theWindow.ButtonBack_Click(sender, e);
				return;
			}
		}

		// Token: 0x0600101D RID: 4125 RVA: 0x00110060 File Offset: 0x0010E260
		private void ButtonNext_Click(object sender, RoutedEventArgs e)
		{
			short num = (short)1439736712;
			short num2 = num;
			num = (short)618177416;
			switch (num2 == num)
			{
			default:
				num = (short)1861681152;
				break;
			case true:
				break;
			}
			num = (short)1731461120;
			if (num == 0)
			{
			}
			num = (short)177995777;
			if (num == 0)
			{
			}
			this.theWindow.ButtonNext_Click(sender, e);
		}

		// Token: 0x0600101E RID: 4126 RVA: 0x001100D8 File Offset: 0x0010E2D8
		private void ButtonExit_Click(object sender, RoutedEventArgs e)
		{
			short num = (short)1018720960;
			short num2 = num;
			num = (short)1861317312;
			switch (num2 == num)
			{
			default:
				num = (short)1256259584;
				break;
			case true:
				break;
			}
			num = (short)282853377;
			if (num == 0)
			{
			}
			num = (short)1793785856;
			if (num == 0)
			{
			}
			this.theWindow.ButtonExit_Click(sender, e);
		}

		// Token: 0x0600101F RID: 4127 RVA: 0x00110150 File Offset: 0x0010E350
		private void Button_Help_Click(object sender, RoutedEventArgs e)
		{
			short num = (short)212992001;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_103;
				case 2:
					return;
				case 3:
					if (this.theAFR.RunningMode == RunningModeOption.OnPLTS)
					{
						num = (short)1853227012;
						num2 = (int)((IntPtr)num);
						continue;
					}
					return;
				case 4:
				{
					this.theWindow.Button_Help_Click(503);
					num = (short)2004832494;
					short num3 = num;
					num = (short)1514229998;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						num = (short)308215808;
						if (num == 0)
						{
						}
						num = (short)514129921;
						if (num == 0)
						{
						}
						num = (short)1014235138;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				}
				}
				if (this.theAFR.RunningMode == RunningModeOption.OnPNA)
				{
					num = (short)290258944;
					num = (short)819331072;
					num2 = (int)((IntPtr)num);
				}
				else
				{
					num = (short)1349648387;
					num2 = (int)((IntPtr)num);
				}
			}
			IL_103:
			this.theWindow.Button_Help_Click(427);
		}

		// Token: 0x06001020 RID: 4128 RVA: 0x00110274 File Offset: 0x0010E474
		private void CkManualStepRiseTime_Unchecked(object sender, RoutedEventArgs e)
		{
			short num = (short)214483266;
			short num2 = num;
			num = (short)874299714;
			switch (num2 == num)
			{
			default:
				num = (short)313458688;
				break;
			case true:
				break;
			}
			num = (short)1711669248;
			if (num == 0)
			{
			}
			num = (short)174063617;
			if (num == 0)
			{
			}
			TimeDomain.TDWinBeta = null;
			this._needResetAdvFixCharsCfgs = true;
			this.UpdateData_TDSettings();
		}

		// Token: 0x0400074D RID: 1869
		private WizardWindow _window;

		// Token: 0x0400074E RID: 1870
		private bool previousSettingsLoaded;

		// Token: 0x04000753 RID: 1875
		private List<ScrollFixtureA1B16Chars> _fixA1B16CharsScrollRange = new List<ScrollFixtureA1B16Chars>();

		// Token: 0x04000758 RID: 1880
		private bool _needResetAdvFixCharsCfgs = true;

		// Token: 0x04000759 RID: 1881
		private bool _showOneWay = true;

		// Token: 0x0400075A RID: 1882
		private List<AdvancedFixtureCharacterizationConfig> _advFixCharsCfgs;

		// Token: 0x0400075B RID: 1883
		private TDWindow winTDGating;

		// Token: 0x0400075C RID: 1884
		private bool _ignoreValueChangedEvent;
	}
}
