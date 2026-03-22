using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Threading;
using PLTS.CmnPlot;

namespace AFR.UI
{
	// Token: 0x020000FE RID: 254
	[ComVisible(false)]
	public partial class WndMeasureImpedance : Window
	{
		// Token: 0x06001131 RID: 4401 RVA: 0x00127D90 File Offset: 0x00125F90
		public WndMeasureImpedance(AutoFixtureRemoval autoFixtureRemoval_0, bool shwOneWay, AdvancedFixtureCharacterizationConfig[] cfgs)
		{
			this.InitializeComponent();
			WndMeasureImpedance.wndThis = this;
			this.theAFR = autoFixtureRemoval_0;
			this._showOneWay = shwOneWay;
			this.xyLineChart.MarkerReadoutDigits = this._markerDigits;
			this.xyLineChart.MarkerMoved += this.xyLineChart_MarkerMoved;
			foreach (AdvancedFixtureCharacterizationConfig item in cfgs)
			{
				this._fixCharCfgs.Add(item);
			}
			this.listboxFixtureImpedance.ItemsSource = this._fixCharCfgs;
			if (this._fixCharCfgs.Count > 0)
			{
				bool ignoringMarkerMovedOfImpedance = this.IgnoringMarkerMovedOfImpedance;
				bool ignoringMarkerMovedOfGate = this.IgnoringMarkerMovedOfGate;
				bool ignoringMarkerMovedOfFixtureLength = this.IgnoringMarkerMovedOfFixtureLength;
				this.IgnoringMarkerMovedOfImpedance = true;
				this.IgnoringMarkerMovedOfGate = true;
				this.IgnoringMarkerMovedOfFixtureLength = true;
				this.listboxFixtureImpedance.SelectedIndex = 0;
				this.IgnoringMarkerMovedOfImpedance = ignoringMarkerMovedOfImpedance;
				this.IgnoringMarkerMovedOfGate = ignoringMarkerMovedOfGate;
				this.IgnoringMarkerMovedOfFixtureLength = ignoringMarkerMovedOfFixtureLength;
			}
			this.UpdateChartForBandLimited();
			this.Update_EditingMode();
		}

		// Token: 0x06001132 RID: 4402 RVA: 0x00127E98 File Offset: 0x00126098
		private void SettingsBack2AFR()
		{
			short num = (short)1822818305;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				num = (short)422445056;
				switch (num2)
				{
				case 0:
				{
					num = (short)849394010;
					short num3 = num;
					num = (short)191740250;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						num = (short)185008128;
						if (num == 0)
						{
						}
						this.SetImpedanceBack2AFR();
						num = (short)1079902210;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				}
				case 2:
					goto IL_AF;
				}
				if (this.theAFR.IsBandLimitedDevice)
				{
					goto IL_C0;
				}
				num = (short)1034551296;
				num2 = (int)((IntPtr)num);
			}
			IL_AF:
			num = (short)1825177601;
			if (num == 0)
			{
			}
			IL_C0:
			this.SetGateAndRotationBack2AFR();
		}

		// Token: 0x06001133 RID: 4403 RVA: 0x00127F6C File Offset: 0x0012616C
		private bool SetImpedanceBack2AFR_Improved()
		{
			short num = (short)1706360832;
			switch (num)
			{
			default:
			{
				num = (short)1588789248;
				int num2 = (int)((IntPtr)num);
				CalibrationReferenceZ0Option calRefZ0Option;
				for (;;)
				{
					num = (short)1583677440;
					switch (num2)
					{
					case 1:
						return false;
					case 2:
						goto IL_E3;
					case 3:
						return false;
					case 4:
						if (!UserSettings.Instance.Tweaks.ImprovedMeasuredFixtureZ0)
						{
							num = (short)34603009;
							num2 = (int)((IntPtr)num);
							continue;
						}
						calRefZ0Option = this.theAFR.CalRefZ0Option;
						num = (short)566165505;
						if (num == 0)
						{
						}
						num = (short)546635778;
						num2 = (int)((IntPtr)num);
						continue;
					}
					if (this.theAFR.CalRefZ0Option == CalibrationReferenceZ0Option.MeasuredFixtureZ0)
					{
						num = (short)250740739;
						num2 = (int)((IntPtr)num);
					}
					else
					{
						num = (short)2026831876;
						num2 = (int)((IntPtr)num);
					}
				}
				IL_E3:
				try
				{
					this.theAFR.CalRefZ0Option = CalibrationReferenceZ0Option.MeasuredFixtureZ0;
					this.SetGateAndRotationBack2AFR();
					this.theAFR.Worker.Characterize();
					IEnumerator<AdvancedFixtureCharacterizationConfig> enumerator = this._fixCharCfgs.GetEnumerator();
					try
					{
						num = (short)2146762768;
						num2 = (int)((IntPtr)num);
						for (;;)
						{
							double item2WhereItem1Equals;
							double markerPositionMeasuringFixtureZ;
							ImpedanceProfile impedanceProfile2;
							int num5;
							switch (num2)
							{
							case 0:
							{
								AdvancedFixtureCharacterizationConfig advancedFixtureCharacterizationConfig;
								double num3;
								if (Math.Abs(advancedFixtureCharacterizationConfig.CalculatedParentFixtureChars.Zcomn - num3) > 5E-324)
								{
									num = (short)1928593421;
									num2 = (int)((IntPtr)num);
									continue;
								}
								goto IL_560;
							}
							case 1:
							case 19:
								num = (short)342163482;
								num2 = (int)((IntPtr)num);
								continue;
							case 2:
							{
								bool result = false;
								num = (short)1743847438;
								num2 = (int)((IntPtr)num);
								continue;
							}
							case 3:
								goto IL_165;
							case 4:
							{
								AdvancedFixtureCharacterizationConfig advancedFixtureCharacterizationConfig;
								if (Math.Abs(advancedFixtureCharacterizationConfig.CalculatedParentFixtureChars.ZSe - item2WhereItem1Equals) > 5E-324)
								{
									num = (short)371064867;
									num2 = (int)((IntPtr)num);
									continue;
								}
								goto IL_22A;
							}
							case 5:
								goto IL_596;
							case 6:
							{
								ImpedanceProfile impedanceProfile;
								double num4 = impedanceProfile.GetXYData().GetItem2WhereItem1Equals(markerPositionMeasuringFixtureZ);
								num = (short)399638568;
								num2 = (int)((IntPtr)num);
								continue;
							}
							case 7:
								if (this._showOneWay)
								{
									num = (short)1614544914;
									num2 = (int)((IntPtr)num);
									continue;
								}
								goto IL_596;
							case 8:
							{
								AdvancedFixtureCharacterizationConfig advancedFixtureCharacterizationConfig;
								if (advancedFixtureCharacterizationConfig.IsTCC)
								{
									num = (short)615710751;
									num2 = (int)((IntPtr)num);
									continue;
								}
								goto IL_560;
							}
							case 9:
							{
								AdvancedFixtureCharacterizationConfig advancedFixtureCharacterizationConfig;
								double num4;
								if (Math.Abs(advancedFixtureCharacterizationConfig.CalculatedParentFixtureChars.ZDiff - num4) > 5E-324)
								{
									num = (short)2039480347;
									num2 = (int)((IntPtr)num);
									continue;
								}
								goto IL_22A;
							}
							case 10:
							{
								AdvancedFixtureCharacterizationConfig advancedFixtureCharacterizationConfig;
								if (advancedFixtureCharacterizationConfig.IsTDD)
								{
									num = (short)1144651814;
									num2 = (int)((IntPtr)num);
									continue;
								}
								goto IL_22A;
							}
							case 11:
							{
								if (this.theAFR.IsDifferential)
								{
									num = (short)796721174;
									num2 = (int)((IntPtr)num);
									continue;
								}
								AdvancedFixtureCharacterizationConfig advancedFixtureCharacterizationConfig;
								ImpedanceProfile[] impedanceProfileOfExtractedFixture = advancedFixtureCharacterizationConfig.CalculatedParentFixtureChars.GetImpedanceProfileOfExtractedFixture(false);
								num = (short)825688092;
								num2 = (int)((IntPtr)num);
								continue;
							}
							case 12:
								num = (short)803340309;
								num2 = (int)((IntPtr)num);
								continue;
							case 13:
							{
								AdvancedFixtureCharacterizationConfig advancedFixtureCharacterizationConfig;
								double num3;
								advancedFixtureCharacterizationConfig.CalculatedParentFixtureChars.Zcomn = num3;
								this.theAFR.CharSettingsChanged();
								num = (short)80150561;
								num2 = (int)((IntPtr)num);
								continue;
							}
							case 14:
								goto IL_70E;
							case 15:
							case 16:
							case 32:
							case 33:
								goto IL_22A;
							case 17:
							{
								ImpedanceProfile impedanceProfile;
								double num3 = impedanceProfile.GetXYData().GetItem2WhereItem1Equals(markerPositionMeasuringFixtureZ);
								num = (short)469368861;
								num2 = (int)((IntPtr)num);
								continue;
							}
							case 18:
								impedanceProfile2.IsOneWayData = true;
								num = (short)1381105669;
								num2 = (int)((IntPtr)num);
								continue;
							case 20:
							{
								ImpedanceProfile[] impedanceProfileOfExtractedFixture2;
								if (impedanceProfileOfExtractedFixture2.Length != 2)
								{
									num = (short)1835270181;
									num2 = (int)((IntPtr)num);
									continue;
								}
								double num3 = 25.0;
								double num4 = 100.0;
								ImpedanceProfile[] array = impedanceProfileOfExtractedFixture2;
								num5 = 0;
								num = (short)1130692609;
								num2 = (int)((IntPtr)num);
								continue;
							}
							case 21:
								goto IL_710;
							case 22:
							{
								AdvancedFixtureCharacterizationConfig advancedFixtureCharacterizationConfig;
								ImpedanceProfile[] impedanceProfileOfExtractedFixture2 = advancedFixtureCharacterizationConfig.CalculatedParentFixtureChars.GetImpedanceProfileOfExtractedFixture(false);
								num = (short)1849884692;
								num2 = (int)((IntPtr)num);
								continue;
							}
							case 23:
							{
								ImpedanceProfile impedanceProfile;
								if (impedanceProfile.IsTDD)
								{
									num = (short)227868678;
									num2 = (int)((IntPtr)num);
									continue;
								}
								break;
							}
							case 24:
							{
								ImpedanceProfile impedanceProfile;
								impedanceProfile.IsOneWayData = true;
								num = (short)346423299;
								num2 = (int)((IntPtr)num);
								continue;
							}
							case 25:
							{
								if (!enumerator.MoveNext())
								{
									num = (short)796065804;
									num2 = (int)((IntPtr)num);
									continue;
								}
								AdvancedFixtureCharacterizationConfig advancedFixtureCharacterizationConfig = enumerator.Current;
								markerPositionMeasuringFixtureZ = advancedFixtureCharacterizationConfig.MarkerPositionMeasuringFixtureZ0;
								num = (short)1088094219;
								num2 = (int)((IntPtr)num);
								continue;
							}
							case 26:
							{
								ImpedanceProfile[] array;
								if (num5 >= array.Length)
								{
									num = (short)701628450;
									num2 = (int)((IntPtr)num);
									continue;
								}
								ImpedanceProfile impedanceProfile = array[num5];
								num = (short)618725415;
								num2 = (int)((IntPtr)num);
								continue;
							}
							case 27:
							{
								AdvancedFixtureCharacterizationConfig advancedFixtureCharacterizationConfig;
								double num4;
								advancedFixtureCharacterizationConfig.CalculatedParentFixtureChars.ZDiff = num4;
								this.theAFR.CharSettingsChanged();
								num = (short)172294176;
								num2 = (int)((IntPtr)num);
								continue;
							}
							case 28:
							{
								ImpedanceProfile[] impedanceProfileOfExtractedFixture;
								if (impedanceProfileOfExtractedFixture.Length != 1)
								{
									num = (short)1648164866;
									num2 = (int)((IntPtr)num);
									continue;
								}
								impedanceProfile2 = impedanceProfileOfExtractedFixture[0];
								num = (short)1421148167;
								num2 = (int)((IntPtr)num);
								continue;
							}
							case 29:
								goto IL_1CD;
							case 30:
								goto IL_712;
							case 31:
								num = (short)1461190656;
								num2 = (int)((IntPtr)num);
								continue;
							case 34:
								num = (short)518717448;
								num2 = (int)((IntPtr)num);
								continue;
							case 35:
							{
								AdvancedFixtureCharacterizationConfig advancedFixtureCharacterizationConfig;
								advancedFixtureCharacterizationConfig.CalculatedParentFixtureChars.ZSe = item2WhereItem1Equals;
								this.theAFR.CharSettingsChanged();
								num = (short)866451471;
								num2 = (int)((IntPtr)num);
								continue;
							}
							case 36:
							{
								ImpedanceProfile impedanceProfile;
								if (impedanceProfile.IsTCC)
								{
									num = (short)1936523281;
									num2 = (int)((IntPtr)num);
									continue;
								}
								goto IL_1CD;
							}
							case 37:
							{
								bool result = false;
								num = (short)1842348062;
								num2 = (int)((IntPtr)num);
								continue;
							}
							case 38:
								num = (short)1780613129;
								num2 = (int)((IntPtr)num);
								continue;
							case 39:
								if (this._showOneWay)
								{
									num = (short)129302552;
									num2 = (int)((IntPtr)num);
									continue;
								}
								goto IL_165;
							case 40:
								break;
							default:
								goto IL_22A;
							}
							num5++;
							num = (short)295239699;
							num2 = (int)((IntPtr)num);
							continue;
							IL_165:
							num = (short)116785188;
							num2 = (int)((IntPtr)num);
							continue;
							IL_1CD:
							num = (short)2139488279;
							num2 = (int)((IntPtr)num);
							continue;
							IL_22A:
							num = (short)571146265;
							num2 = (int)((IntPtr)num);
							continue;
							IL_560:
							num = (short)1307443210;
							num2 = (int)((IntPtr)num);
							continue;
							IL_596:
							item2WhereItem1Equals = impedanceProfile2.GetXYData().GetItem2WhereItem1Equals(markerPositionMeasuringFixtureZ);
							num = (short)1685651460;
							num2 = (int)((IntPtr)num);
						}
						IL_70E:
						goto IL_77C;
						IL_710:
						return true;
						IL_712:
						goto IL_77C;
					}
					finally
					{
						num = (short)323682305;
						num2 = (int)((IntPtr)num);
						for (;;)
						{
							switch (num2)
							{
							case 0:
								enumerator.Dispose();
								num = (short)768999426;
								num2 = (int)((IntPtr)num);
								continue;
							case 2:
								goto IL_76C;
							}
							if (enumerator == null)
							{
								break;
							}
							num = (short)1041104896;
							num2 = (int)((IntPtr)num);
						}
						IL_76C:;
					}
				}
				finally
				{
					this.theAFR.CalRefZ0Option = calRefZ0Option;
				}
				return true;
				IL_77C:
				num = (short)139777521;
				short num6 = num;
				num = (short)9098737;
				switch ((num6 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					return false;
				default:
				{
					num = (short)964558848;
					if (num == 0)
					{
					}
					bool result;
					return result;
				}
				}
				return false;
			}
			}
		}

		// Token: 0x06001134 RID: 4404 RVA: 0x00128774 File Offset: 0x00126974
		private void SetImpedanceBack2AFR()
		{
			short num = (short)476577792;
			int num2 = (int)((IntPtr)num);
			IEnumerator<AdvancedFixtureCharacterizationConfig> enumerator;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_86;
				case 1:
				{
					num = (short)330644768;
					short num3 = num;
					num = (short)1957313824;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_1E;
					}
					goto Block_1;
				}
				case 2:
					if (!this.SetImpedanceBack2AFR_Improved())
					{
						enumerator = this._fixCharCfgs.GetEnumerator();
						num = (short)338296833;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				case 3:
					return;
				case 4:
					return;
				default:
					goto IL_86;
				}
				IL_1E:
				num = (short)1124335620;
				num2 = (int)((IntPtr)num);
				continue;
				IL_86:
				if (this.theAFR.CalRefZ0Option == CalibrationReferenceZ0Option.MeasuredFixtureZ0)
				{
					num = (short)876085251;
					num2 = (int)((IntPtr)num);
				}
				else
				{
					num = (short)1607270402;
					num2 = (int)((IntPtr)num);
				}
			}
			Block_1:
			num = (short)285278208;
			num = (short)1247281152;
			if (num == 0)
			{
			}
			try
			{
				num = (short)506658827;
				num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						AdvancedFixtureCharacterizationConfig advancedFixtureCharacterizationConfig;
						if (advancedFixtureCharacterizationConfig.IsTCC)
						{
							num = (short)1171849228;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 1:
						num = (short)212860934;
						num2 = (int)((IntPtr)num);
						continue;
					case 2:
					{
						AdvancedFixtureCharacterizationConfig advancedFixtureCharacterizationConfig;
						if (advancedFixtureCharacterizationConfig.IsTDD)
						{
							num = (short)1868562448;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_250;
					}
					case 3:
						if (this.theAFR.IsDifferential)
						{
							num = (short)1510604809;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)770113544;
						num2 = (int)((IntPtr)num);
						continue;
					case 4:
					case 5:
					case 10:
					case 11:
						goto IL_250;
					case 6:
						goto IL_3C6;
					case 7:
					{
						AdvancedFixtureCharacterizationConfig advancedFixtureCharacterizationConfig;
						if (Math.Abs(advancedFixtureCharacterizationConfig.CalculatedParentFixtureChars.ZDiff - advancedFixtureCharacterizationConfig.MeasuredFixtureZ0) > 5E-324)
						{
							num = (short)823656465;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_250;
					}
					case 8:
					{
						AdvancedFixtureCharacterizationConfig advancedFixtureCharacterizationConfig;
						if (Math.Abs(advancedFixtureCharacterizationConfig.CalculatedParentFixtureChars.ZSe - advancedFixtureCharacterizationConfig.MeasuredFixtureZ0) > 5E-324)
						{
							num = (short)1367539726;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_250;
					}
					case 9:
						num = (short)744620032;
						num2 = (int)((IntPtr)num);
						continue;
					case 12:
						num = (short)442826770;
						num2 = (int)((IntPtr)num);
						continue;
					case 13:
					{
						if (!enumerator.MoveNext())
						{
							num = (short)1625358337;
							num2 = (int)((IntPtr)num);
							continue;
						}
						AdvancedFixtureCharacterizationConfig advancedFixtureCharacterizationConfig = enumerator.Current;
						num = (short)917766147;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 14:
					{
						AdvancedFixtureCharacterizationConfig advancedFixtureCharacterizationConfig;
						advancedFixtureCharacterizationConfig.CalculatedParentFixtureChars.ZSe = advancedFixtureCharacterizationConfig.MeasuredFixtureZ0;
						this.theAFR.CharSettingsChanged();
						num = (short)700252164;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 15:
					{
						AdvancedFixtureCharacterizationConfig advancedFixtureCharacterizationConfig;
						advancedFixtureCharacterizationConfig.CalculatedParentFixtureChars.Zcomn = advancedFixtureCharacterizationConfig.MeasuredFixtureZ0;
						this.theAFR.CharSettingsChanged();
						num = (short)546635786;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 16:
						num = (short)1194983431;
						num2 = (int)((IntPtr)num);
						continue;
					case 17:
					{
						AdvancedFixtureCharacterizationConfig advancedFixtureCharacterizationConfig;
						advancedFixtureCharacterizationConfig.CalculatedParentFixtureChars.ZDiff = advancedFixtureCharacterizationConfig.MeasuredFixtureZ0;
						this.theAFR.CharSettingsChanged();
						num = (short)18087941;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 18:
					{
						AdvancedFixtureCharacterizationConfig advancedFixtureCharacterizationConfig;
						if (Math.Abs(advancedFixtureCharacterizationConfig.CalculatedParentFixtureChars.Zcomn - advancedFixtureCharacterizationConfig.MeasuredFixtureZ0) > 5E-324)
						{
							num = (short)1726873615;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					default:
						goto IL_250;
					}
					num = (short)926089218;
					num2 = (int)((IntPtr)num);
					continue;
					IL_250:
					num = (short)372113421;
					num2 = (int)((IntPtr)num);
				}
				IL_3C6:;
			}
			finally
			{
				num = (short)16384001;
				num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						enumerator.Dispose();
						num = (short)1204224002;
						num2 = (int)((IntPtr)num);
						continue;
					case 2:
						goto IL_41C;
					}
					if (enumerator == null)
					{
						break;
					}
					num = (short)2040922112;
					num2 = (int)((IntPtr)num);
				}
				IL_41C:;
			}
			num = (short)331874305;
			if (num == 0)
			{
			}
		}

		// Token: 0x06001135 RID: 4405 RVA: 0x00128BD0 File Offset: 0x00126DD0
		private void SetGateAndRotationBack2AFR()
		{
			short num;
			for (;;)
			{
				num = (short)1494679552;
				switch (num)
				{
				default:
				{
					num = (short)180396335;
					short num2 = num;
					num = (short)620011823;
					switch ((num2 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					case 1:
						goto IL_56;
					}
					goto Block_0;
				}
				}
			}
			Block_0:
			num = (short)999620608;
			IL_56:
			num = (short)103677952;
			if (num == 0)
			{
			}
			num = (short)39124993;
			if (num == 0)
			{
			}
			IEnumerator<AdvancedFixtureCharacterizationConfig> enumerator = this._fixCharCfgs.GetEnumerator();
			try
			{
				num = (short)651624460;
				int num3 = (int)((IntPtr)num);
				for (;;)
				{
					AdvancedFixtureCharacterizationConfig advancedFixtureCharacterizationConfig;
					CalculatedFixtureCharacteristics calculatedParentFixtureChars;
					double num5;
					switch (num3)
					{
					case 0:
					{
						double num4;
						num4 *= 2.0;
						num = (short)1766260754;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 1:
					{
						double markerPositionSettingDesiredFixtureLength;
						if (Math.Abs(advancedFixtureCharacterizationConfig.CalculatedParentFixtureChars.EditedFixtureLength - markerPositionSettingDesiredFixtureLength) > 5E-324)
						{
							num = (short)23592979;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_125;
					}
					case 2:
					{
						double num4;
						calculatedParentFixtureChars.GateStopA11 = num4;
						calculatedParentFixtureChars.GatingChanged = true;
						this.theAFR.CharSettingsChanged();
						num = (short)1044971531;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 3:
						num = (short)1704656900;
						num3 = (int)((IntPtr)num);
						continue;
					case 4:
						goto IL_3A5;
					case 5:
					case 12:
						goto IL_125;
					case 6:
					{
						double markerPositionSettingDesiredFixtureLength;
						if (Math.Abs(advancedFixtureCharacterizationConfig.CalculatedParentFixtureChars.CalculatedFixturelength - markerPositionSettingDesiredFixtureLength) <= 5E-324)
						{
							num = (short)1791229962;
							num3 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 7:
						goto IL_240;
					case 8:
					{
						double markerPositionSettingDesiredFixtureLength = advancedFixtureCharacterizationConfig.MarkerPositionSettingDesiredFixtureLength;
						num5 = markerPositionSettingDesiredFixtureLength;
						num = (short)1443889161;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 9:
						if (this._showOneWay)
						{
							num = (short)580583439;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_240;
					case 10:
						num = (short)1790377985;
						num3 = (int)((IntPtr)num);
						continue;
					case 11:
						goto IL_1AF;
					case 13:
					{
						if (!enumerator.MoveNext())
						{
							num = (short)320405507;
							num3 = (int)((IntPtr)num);
							continue;
						}
						advancedFixtureCharacterizationConfig = enumerator.Current;
						double num4 = advancedFixtureCharacterizationConfig.MarkerPositionGatingS11FixtureOn1PortStandard;
						num = (short)1342898192;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 14:
					{
						double num4;
						if (Math.Abs(calculatedParentFixtureChars.GateStopA11 - num4) > 5E-324)
						{
							num = (short)459997186;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_1AF;
					}
					case 15:
					{
						double markerPositionSettingDesiredFixtureLength;
						num5 = markerPositionSettingDesiredFixtureLength * 2.0;
						num = (short)281542663;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 16:
						if (this._showOneWay)
						{
							num = (short)1565589504;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_E3;
					case 17:
						if (this.theAFR.IsOnePortCharacterization)
						{
							num = (short)2028339208;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_125;
					case 18:
						goto IL_E3;
					case 19:
						break;
					default:
						goto IL_125;
					}
					calculatedParentFixtureChars.RotatedFixtureRoundtripLength = num5;
					calculatedParentFixtureChars.FixtureLengthChanged = true;
					advancedFixtureCharacterizationConfig.CalculatedParentFixtureChars.EditedFixtureLength = num5 / 2.0;
					this.theAFR.CharSettingsChanged();
					num = (short)1075970053;
					num3 = (int)((IntPtr)num);
					continue;
					IL_E3:
					calculatedParentFixtureChars = advancedFixtureCharacterizationConfig.CalculatedParentFixtureChars;
					num = (short)2086404110;
					num3 = (int)((IntPtr)num);
					continue;
					IL_125:
					num = (short)1428422669;
					num3 = (int)((IntPtr)num);
					continue;
					IL_1AF:
					num = (short)1340145681;
					num3 = (int)((IntPtr)num);
					continue;
					IL_240:
					num = (short)1706295302;
					num3 = (int)((IntPtr)num);
				}
				IL_3A5:;
			}
			finally
			{
				num = (short)635174913;
				int num3 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num3)
					{
					case 0:
						enumerator.Dispose();
						num = (short)838336514;
						num3 = (int)((IntPtr)num);
						continue;
					case 2:
						goto IL_3FF;
					}
					if (enumerator == null)
					{
						break;
					}
					num = (short)1558577152;
					num3 = (int)((IntPtr)num);
				}
				IL_3FF:;
			}
		}

		// Token: 0x17000501 RID: 1281
		// (get) Token: 0x06001136 RID: 4406 RVA: 0x00128FFC File Offset: 0x001271FC
		// (set) Token: 0x06001137 RID: 4407 RVA: 0x0012906C File Offset: 0x0012726C
		private AdvancedFixtureCharacterizationConfig SelectedFixCharCfg
		{
			[CompilerGenerated]
			get
			{
				short num = (short)757202944;
				num = (short)1885102125;
				short num2 = num;
				num = (short)685334573;
				switch (num2 == num)
				{
				default:
					num = (short)1710358528;
					if (num == 0)
					{
					}
					num = (short)1295319041;
					if (num == 0)
					{
					}
					return this.<SelectedFixCharCfg>k__BackingField;
				}
			}
			[CompilerGenerated]
			set
			{
				short num = (short)442499072;
				num = (short)724282723;
				short num2 = num;
				num = (short)331591011;
				switch (num2 == num)
				{
				default:
					num = (short)1670512641;
					if (num == 0)
					{
					}
					num = (short)1282080768;
					if (num == 0)
					{
					}
					this.<SelectedFixCharCfg>k__BackingField = value;
					return;
				}
			}
		}

		// Token: 0x06001138 RID: 4408 RVA: 0x001290DC File Offset: 0x001272DC
		private void ListBoxFixtureImpedance_SelectionChanged(object sender, SelectionChangedEventArgs e)
		{
			short num;
			try
			{
				num = (short)177537026;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					AdvancedFixtureCharacterizationConfig advancedFixtureCharacterizationConfig;
					switch (num2)
					{
					case 0:
						if (advancedFixtureCharacterizationConfig != null)
						{
							num = (short)804978692;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					case 1:
					{
						num = (short)1558474529;
						short num3 = num;
						num = (short)48525089;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_7D;
						default:
							num = (short)609550336;
							if (num == 0)
							{
							}
							advancedFixtureCharacterizationConfig = (e.RemovedItems[0] as AdvancedFixtureCharacterizationConfig);
							num = (short)850329600;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 2:
						goto IL_A6;
					case 3:
						break;
					case 4:
						goto IL_7D;
					case 5:
						goto IL_16A;
					case 6:
						num = (short)379322369;
						if (num == 0)
						{
						}
						num = (short)1706622983;
						num2 = (int)((IntPtr)num);
						continue;
					case 7:
						if (e.RemovedItems.Count > 0)
						{
							num = (short)105316353;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					default:
						goto IL_A6;
					}
					IL_3A:
					this.ListBoxFixtureImpedance_SelectionChanged();
					num = (short)1818689541;
					num2 = (int)((IntPtr)num);
					continue;
					IL_A6:
					if (e.RemovedItems != null)
					{
						num = (short)1903296518;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_3A;
					IL_7D:
					XYScale drawingScale = this.xyLineChart.GetDrawingScale();
					advancedFixtureCharacterizationConfig.PriorPlotScale = drawingScale;
					num = (short)58982403;
					num2 = (int)((IntPtr)num);
				}
				IL_16A:;
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
			num = (short)662634496;
		}

		// Token: 0x06001139 RID: 4409 RVA: 0x00129288 File Offset: 0x00127488
		private void ListBoxFixtureImpedance_SelectionChanged()
		{
			short num = (short)986972160;
			switch (num)
			{
			}
			for (;;)
			{
				this.SelectedFixCharCfg = (this.listboxFixtureImpedance.SelectedValue as AdvancedFixtureCharacterizationConfig);
				num = (short)51511302;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					int id;
					bool ignoringMarkerMovedOfGate;
					switch (num2)
					{
					case 0:
						if (this.theAFR.GatingOnDutMeasurement)
						{
							num = (short)811270151;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_2A;
					case 1:
					{
						ImpedanceProfile measuredFixDutImpedance;
						Trace trace = new Trace(string.Format("{0} of {1}", measuredFixDutImpedance.NameOfParameter, measuredFixDutImpedance.NameOfStd));
						trace.SetData(measuredFixDutImpedance.XData, measuredFixDutImpedance.YData);
						trace.Color = Colors.Green;
						this.xyLineChart.Add(trace);
						id = trace.Id;
						int id2 = trace.Id;
						num = (short)729808907;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 2:
						return;
					case 3:
					case 4:
						goto IL_45B;
					case 5:
						this.xyLineChart.SetDrawingScale(this.SelectedFixCharCfg.PriorPlotScale);
						num = (short)738459652;
						num2 = (int)((IntPtr)num);
						continue;
					case 6:
					{
						if (this.SelectedFixCharCfg == null)
						{
							num = (short)121896962;
							num2 = (int)((IntPtr)num);
							continue;
						}
						base.DataContext = this.SelectedFixCharCfg;
						this.ClearPlotting();
						this.xyLineChart.SetPlotTitle(this.SelectedFixCharCfg.PlotTitle);
						Trace trace2 = new Trace(this.SelectedFixCharCfg.TraceName);
						double[] xdata = this.SelectedFixCharCfg.MeasuredStdImpedance.XData;
						double[] ydata = this.SelectedFixCharCfg.MeasuredStdImpedance.YData;
						trace2.SetData(xdata, ydata);
						trace2.Color = Colors.Blue;
						this.xyLineChart.Add(trace2);
						id = trace2.Id;
						int id2 = trace2.Id;
						int id3 = trace2.Id;
						num = (short)285671424;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 7:
					{
						ImpedanceProfile measuredFixDutImpedance = this.SelectedFixCharCfg.MeasuredFixDutImpedance;
						num = (short)81002505;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 8:
					{
						try
						{
							this.IgnoringMarkerMovedOfImpedance = true;
							this.IgnoringMarkerMovedOfGate = true;
							Marker marker = new Marker();
							marker.Appearance = 1;
							marker.XAnchor = this.SelectedFixCharCfg.MarkerPositionGatingS11FixtureOn1PortStandard;
							int id2;
							marker.AttachedTraceId = id2;
							this.xyLineChart.Add(marker);
							this.xyLineChart.MovingMarker(marker, marker.XAnchor);
							Marker marker2 = new Marker();
							marker2.Appearance = 2;
							marker2.XAnchor = this.SelectedFixCharCfg.MarkerPositionSettingDesiredFixtureLength;
							int id3;
							marker2.AttachedTraceId = id3;
							this.xyLineChart.Add(marker2);
							this.xyLineChart.MovingMarker(marker2, marker2.XAnchor);
						}
						finally
						{
							this.IgnoringMarkerMovedOfImpedance = false;
							this.IgnoringMarkerMovedOfGate = ignoringMarkerMovedOfGate;
						}
						num = (short)1852963405;
						short num3 = num;
						num = (short)1910504013;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_BF;
						default:
							num = (short)310771712;
							if (num == 0)
							{
							}
							this.Preview();
							this.Update_EditingMode();
							num = (short)920715274;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 9:
					{
						ImpedanceProfile measuredFixDutImpedance;
						if (measuredFixDutImpedance != null)
						{
							num = (short)1110245377;
							if (num == 0)
							{
							}
							num = (short)2122317825;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_2A;
					}
					case 10:
						goto IL_BF;
					case 11:
						num = (short)375455744;
						goto IL_2A;
					}
					break;
					IL_2A:
					Marker marker3 = new Marker();
					marker3.Appearance = 0;
					marker3.XAnchor = 0.0;
					this.xyLineChart.Add(marker3);
					this.xyLineChart.MovingMarker(marker3, marker3.XAnchor);
					Marker marker4 = new Marker();
					marker4.Appearance = 3;
					marker4.XAnchor = this.SelectedFixCharCfg.MarkerPositionMeasuringFixtureZ0;
					marker4.AttachedTraceId = id;
					this.xyLineChart.Add(marker4);
					ignoringMarkerMovedOfGate = this.IgnoringMarkerMovedOfGate;
					num = (short)1994915848;
					num2 = (int)((IntPtr)num);
					continue;
					IL_BF:
					if (this.SelectedFixCharCfg.PriorPlotScale != null)
					{
						num = (short)110428165;
						num2 = (int)((IntPtr)num);
					}
					else
					{
						double[] xdata;
						double[] ydata;
						this.SetChartInitialScale(xdata, ydata);
						num = (short)1637285891;
						num2 = (int)((IntPtr)num);
					}
				}
			}
			return;
			IL_45B:
			this.xyLineChart.Redraw();
		}

		// Token: 0x0600113A RID: 4410 RVA: 0x0012970C File Offset: 0x0012790C
		private void ClearPlotting()
		{
			short num = (short)143327232;
			num = (short)966907921;
			short num2 = num;
			num = (short)76732433;
			switch (num2 == num)
			{
			default:
				num = (short)953548800;
				if (num == 0)
				{
				}
				num = (short)388562945;
				if (num == 0)
				{
				}
				this.xyLineChart.Clear();
				this.PreviewTraceID = 0;
				return;
			}
		}

		// Token: 0x17000502 RID: 1282
		// (get) Token: 0x0600113B RID: 4411 RVA: 0x00129788 File Offset: 0x00127988
		// (set) Token: 0x0600113C RID: 4412 RVA: 0x001297F8 File Offset: 0x001279F8
		private bool IgnoringMarkerMovedOfImpedance
		{
			[CompilerGenerated]
			get
			{
				short num = (short)1927938048;
				num = (short)654781508;
				short num2 = num;
				num = (short)54340676;
				switch (num2 == num)
				{
				default:
					num = (short)1674182657;
					if (num == 0)
					{
					}
					num = (short)211550208;
					if (num == 0)
					{
					}
					return this.<IgnoringMarkerMovedOfImpedance>k__BackingField;
				}
			}
			[CompilerGenerated]
			set
			{
				short num = (short)764674048;
				num = (short)480009353;
				short num2 = num;
				num = (short)1038113929;
				switch (num2 == num)
				{
				default:
					num = (short)1383071745;
					if (num == 0)
					{
					}
					num = (short)1870725120;
					if (num == 0)
					{
					}
					this.<IgnoringMarkerMovedOfImpedance>k__BackingField = value;
					return;
				}
			}
		}

		// Token: 0x17000503 RID: 1283
		// (get) Token: 0x0600113D RID: 4413 RVA: 0x00129868 File Offset: 0x00127A68
		// (set) Token: 0x0600113E RID: 4414 RVA: 0x001298D8 File Offset: 0x00127AD8
		private bool IgnoringMarkerMovedOfGate
		{
			[CompilerGenerated]
			get
			{
				short num = (short)618987520;
				num = (short)1466675567;
				short num2 = num;
				num = (short)470987119;
				switch (num2 == num)
				{
				default:
					num = (short)562036736;
					if (num == 0)
					{
					}
					num = (short)354484225;
					if (num == 0)
					{
					}
					return this.<IgnoringMarkerMovedOfGate>k__BackingField;
				}
			}
			[CompilerGenerated]
			set
			{
				short num = (short)1485570048;
				num = (short)975091181;
				short num2 = num;
				num = (short)133674477;
				switch (num2 == num)
				{
				default:
					num = (short)493223937;
					if (num == 0)
					{
					}
					num = (short)214237184;
					if (num == 0)
					{
					}
					this.<IgnoringMarkerMovedOfGate>k__BackingField = value;
					return;
				}
			}
		}

		// Token: 0x17000504 RID: 1284
		// (get) Token: 0x0600113F RID: 4415 RVA: 0x00129948 File Offset: 0x00127B48
		// (set) Token: 0x06001140 RID: 4416 RVA: 0x001299B8 File Offset: 0x00127BB8
		private bool IgnoringMarkerMovedOfFixtureLength
		{
			[CompilerGenerated]
			get
			{
				short num = (short)1078329344;
				num = (short)1462515705;
				short num2 = num;
				num = (short)1889023993;
				switch (num2 == num)
				{
				default:
					num = (short)175767552;
					if (num == 0)
					{
					}
					num = (short)1225261057;
					if (num == 0)
					{
					}
					return this.<IgnoringMarkerMovedOfFixtureLength>k__BackingField;
				}
			}
			[CompilerGenerated]
			set
			{
				short num = (short)244908032;
				num = (short)1717768199;
				short num2 = num;
				num = (short)121638919;
				switch (num2 == num)
				{
				default:
					num = (short)584187904;
					if (num == 0)
					{
					}
					num = (short)2069954561;
					if (num == 0)
					{
					}
					this.<IgnoringMarkerMovedOfFixtureLength>k__BackingField = value;
					return;
				}
			}
		}

		// Token: 0x17000505 RID: 1285
		// (get) Token: 0x06001141 RID: 4417 RVA: 0x00129A28 File Offset: 0x00127C28
		// (set) Token: 0x06001142 RID: 4418 RVA: 0x00129A98 File Offset: 0x00127C98
		private bool CouplingZMarkerWhenMovingGateMarker
		{
			[CompilerGenerated]
			get
			{
				short num = (short)493121048;
				short num2 = num;
				num = (short)1455058456;
				switch (num2 == num)
				{
				default:
					num = (short)274333696;
					break;
				case true:
					break;
				}
				num = (short)270270465;
				if (num == 0)
				{
				}
				num = (short)2050228224;
				if (num == 0)
				{
				}
				return this.<CouplingZMarkerWhenMovingGateMarker>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				short num = (short)107418711;
				short num2 = num;
				num = (short)1839993943;
				switch (num2 == num)
				{
				default:
					num = (short)1898840064;
					break;
				case true:
					break;
				}
				num = (short)945225728;
				if (num == 0)
				{
				}
				num = (short)1722679297;
				if (num == 0)
				{
				}
				this.<CouplingZMarkerWhenMovingGateMarker>k__BackingField = value;
			}
		}

		// Token: 0x06001143 RID: 4419 RVA: 0x00129B08 File Offset: 0x00127D08
		private void xyLineChart_MarkerMoved(Marker marker_0)
		{
			short num = (short)1238302720;
			switch (num)
			{
			default:
			{
				num = (short)368443398;
				int num2 = (int)((IntPtr)num);
				bool couplingZMarkerWhenMovingGateMarker;
				int num7;
				double xanchor;
				for (;;)
				{
					int num3;
					AdvancedFixtureCharacterizationConfig[] markerCoupledCfgs;
					switch (num2)
					{
					case 0:
						num = (short)1017380879;
						num2 = (int)((IntPtr)num);
						continue;
					case 1:
					{
						if (num3 >= markerCoupledCfgs.Length)
						{
							num = (short)2013265968;
							num2 = (int)((IntPtr)num);
							continue;
						}
						AdvancedFixtureCharacterizationConfig advancedFixtureCharacterizationConfig = markerCoupledCfgs[num3];
						num = (short)376963100;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 2:
						this.SelectedFixCharCfg.MarkerPositionMeasuringFixtureZ0 = marker_0.XAnchor;
						this.SelectedFixCharCfg.MeasuredFixtureZ0 = marker_0.YAnchor;
						num = (short)1049559053;
						num2 = (int)((IntPtr)num);
						continue;
					case 3:
					case 30:
						num = (short)1164312623;
						num2 = (int)((IntPtr)num);
						continue;
					case 4:
					{
						AdvancedFixtureCharacterizationConfig advancedFixtureCharacterizationConfig2;
						if (advancedFixtureCharacterizationConfig2.MarkerPositionMeasuringFixtureZ0 != marker_0.XAnchor)
						{
							num = (short)1614544931;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_35D;
					}
					case 5:
					{
						CalculatedFixtureCharacteristics calculatedParentFixtureChars;
						double num4;
						if (calculatedParentFixtureChars.EditedFixtureLength > num4)
						{
							num = (short)766509098;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_198;
					}
					case 6:
						goto IL_693;
					case 7:
					{
						if (num3 >= markerCoupledCfgs.Length)
						{
							num = (short)30343202;
							num2 = (int)((IntPtr)num);
							continue;
						}
						AdvancedFixtureCharacterizationConfig advancedFixtureCharacterizationConfig2 = markerCoupledCfgs[num3];
						num = (short)893648900;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 8:
					{
						bool ignoringMarkerMovedOfGate = this.IgnoringMarkerMovedOfGate;
						int num5 = 3;
						double markerPositionGatingS11FixtureOn1PortStandard = this.SelectedFixCharCfg.MarkerPositionGatingS11FixtureOn1PortStandard;
						num = (short)350289947;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 9:
					{
						num = (short)836108288;
						AdvancedFixtureCharacterizationConfig advancedFixtureCharacterizationConfig;
						advancedFixtureCharacterizationConfig.MarkerPositionSettingDesiredFixtureLength = marker_0.XAnchor;
						num = (short)391708688;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 10:
						goto IL_85A;
					case 11:
						num = (short)871759873;
						if (num != 0)
						{
							goto IL_3F5;
						}
						goto IL_3F5;
					case 12:
						num = (short)1071185953;
						num2 = (int)((IntPtr)num);
						continue;
					case 13:
						goto IL_596;
					case 14:
					case 44:
						num = (short)66519047;
						num2 = (int)((IntPtr)num);
						continue;
					case 15:
						goto IL_534;
					case 16:
						goto IL_3B5;
					case 17:
						try
						{
							this.IgnoringMarkerMovedOfFixtureLength = true;
							int num6;
							double markerPositionSettingDesiredFixtureLength;
							this.xyLineChart.MovingMarker(num6, markerPositionSettingDesiredFixtureLength);
							break;
						}
						finally
						{
							bool ignoringMarkerMovedOfFixtureLength;
							this.IgnoringMarkerMovedOfFixtureLength = ignoringMarkerMovedOfFixtureLength;
						}
						goto IL_534;
					case 18:
						couplingZMarkerWhenMovingGateMarker = this.CouplingZMarkerWhenMovingGateMarker;
						num7 = 2;
						xanchor = marker_0.XAnchor;
						num = (short)1218183178;
						num2 = (int)((IntPtr)num);
						continue;
					case 19:
						if (marker_0.Id == 4)
						{
							num = (short)2054684697;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_87C;
					case 20:
						num = (short)1456275478;
						num2 = (int)((IntPtr)num);
						continue;
					case 21:
						goto IL_1F4;
					case 22:
						if (this.MarkerReadImpedance())
						{
							num = (short)647823362;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return;
					case 23:
					{
						if (this.IgnoringMarkerMovedOfGate)
						{
							num = (short)1700003889;
							num2 = (int)((IntPtr)num);
							continue;
						}
						double num4 = this.SelectedFixCharCfg.MarkerPositionSettingDesiredFixtureLength;
						CalculatedFixtureCharacteristics calculatedParentFixtureChars = this.SelectedFixCharCfg.CalculatedParentFixtureChars;
						num = (short)2055274539;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 24:
						num = (short)1308950533;
						num2 = (int)((IntPtr)num);
						continue;
					case 25:
						num = (short)1774125108;
						num2 = (int)((IntPtr)num);
						continue;
					case 26:
						goto IL_3F5;
					case 27:
						try
						{
							this.IgnoringMarkerMovedOfGate = true;
							int num5;
							double markerPositionGatingS11FixtureOn1PortStandard;
							this.xyLineChart.MovingMarker(num5, markerPositionGatingS11FixtureOn1PortStandard);
							goto IL_26C;
						}
						finally
						{
							bool ignoringMarkerMovedOfGate;
							this.IgnoringMarkerMovedOfGate = ignoringMarkerMovedOfGate;
						}
						goto IL_3F5;
					case 28:
					{
						AdvancedFixtureCharacterizationConfig advancedFixtureCharacterizationConfig;
						if (advancedFixtureCharacterizationConfig.MarkerPositionSettingDesiredFixtureLength != marker_0.XAnchor)
						{
							num = (short)2030960649;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_3B5;
					}
					case 29:
						goto IL_198;
					case 31:
						goto IL_35D;
					case 32:
					{
						AdvancedFixtureCharacterizationConfig advancedFixtureCharacterizationConfig3;
						advancedFixtureCharacterizationConfig3.MarkerPositionGatingS11FixtureOn1PortStandard = marker_0.XAnchor;
						num = (short)2143289365;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 33:
						if (!this.IgnoringMarkerMovedOfImpedance)
						{
							num = (short)530907154;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return;
					case 34:
						return;
					case 35:
					{
						AdvancedFixtureCharacterizationConfig advancedFixtureCharacterizationConfig2;
						advancedFixtureCharacterizationConfig2.MarkerPositionMeasuringFixtureZ0 = marker_0.XAnchor;
						advancedFixtureCharacterizationConfig2.MeasuredFixtureZ0 = advancedFixtureCharacterizationConfig2.MeasuredStdImpedance.GetXYData().GetItem2WhereItem1Equals(marker_0.XAnchor);
						num = (short)936837151;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 36:
						num = (short)1078067223;
						num2 = (int)((IntPtr)num);
						continue;
					case 37:
					{
						bool ignoringMarkerMovedOfFixtureLength = this.IgnoringMarkerMovedOfFixtureLength;
						int num6 = 4;
						double markerPositionSettingDesiredFixtureLength = this.SelectedFixCharCfg.MarkerPositionSettingDesiredFixtureLength;
						num = (short)498270225;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 38:
						goto IL_26C;
					case 39:
						markerCoupledCfgs = this.GetMarkerCoupledCfgs(this.SelectedFixCharCfg);
						num3 = 0;
						num = (short)1947271212;
						num2 = (int)((IntPtr)num);
						continue;
					case 40:
						if (marker_0.Id == 3)
						{
							num = (short)1200685092;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)196476947;
						num2 = (int)((IntPtr)num);
						continue;
					case 41:
					{
						AdvancedFixtureCharacterizationConfig advancedFixtureCharacterizationConfig3;
						if (advancedFixtureCharacterizationConfig3.MarkerPositionGatingS11FixtureOn1PortStandard != marker_0.XAnchor)
						{
							num = (short)1610350624;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_1F4;
					}
					case 42:
					{
						CalculatedFixtureCharacteristics calculatedParentFixtureChars;
						double num4 = calculatedParentFixtureChars.EditedFixtureLength;
						num = (short)569770013;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 43:
					{
						CalculatedFixtureCharacteristics calculatedParentFixtureChars;
						if (calculatedParentFixtureChars != null)
						{
							num = (short)1502019608;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_198;
					}
					case 45:
						return;
					case 46:
					{
						double num4;
						if (marker_0.XAnchor > num4)
						{
							num = (short)936771592;
							num2 = (int)((IntPtr)num);
							continue;
						}
						this.SelectedFixCharCfg.MarkerPositionGatingS11FixtureOn1PortStandard = marker_0.XAnchor;
						num = (short)823328806;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 47:
					{
						if (num3 >= markerCoupledCfgs.Length)
						{
							num = (short)1709899788;
							num2 = (int)((IntPtr)num);
							continue;
						}
						AdvancedFixtureCharacterizationConfig advancedFixtureCharacterizationConfig3 = markerCoupledCfgs[num3];
						num = (short)1224540201;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 48:
						return;
					case 49:
						return;
					case 50:
						break;
					case 51:
					{
						double markerPositionGatingS11FixtureOn1PortStandard2;
						if (marker_0.XAnchor <= markerPositionGatingS11FixtureOn1PortStandard2)
						{
							num = (short)808910885;
							num2 = (int)((IntPtr)num);
							continue;
						}
						this.SelectedFixCharCfg.MarkerPositionSettingDesiredFixtureLength = marker_0.XAnchor;
						num = (short)1329004594;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 52:
					{
						if (this.IgnoringMarkerMovedOfFixtureLength)
						{
							num = (short)1259536429;
							num2 = (int)((IntPtr)num);
							continue;
						}
						double markerPositionGatingS11FixtureOn1PortStandard2 = this.SelectedFixCharCfg.MarkerPositionGatingS11FixtureOn1PortStandard;
						num = (short)2128740403;
						num2 = (int)((IntPtr)num);
						continue;
					}
					default:
						goto IL_693;
					}
					markerCoupledCfgs = this.GetMarkerCoupledCfgs(this.SelectedFixCharCfg);
					num3 = 0;
					num = (short)1381629963;
					num2 = (int)((IntPtr)num);
					continue;
					IL_198:
					num = (short)537657390;
					num2 = (int)((IntPtr)num);
					continue;
					IL_1F4:
					num3++;
					num = (short)808517662;
					num2 = (int)((IntPtr)num);
					continue;
					IL_26C:
					markerCoupledCfgs = this.GetMarkerCoupledCfgs(this.SelectedFixCharCfg);
					num3 = 0;
					num = (short)593231875;
					num2 = (int)((IntPtr)num);
					continue;
					IL_35D:
					num3++;
					num = (short)1165688846;
					num2 = (int)((IntPtr)num);
					continue;
					IL_3B5:
					num3++;
					num = (short)1256652826;
					num2 = (int)((IntPtr)num);
					continue;
					IL_3F5:
					num = (short)462815233;
					num2 = (int)((IntPtr)num);
					continue;
					IL_534:
					if (marker_0.Id != 2)
					{
						num = (short)741146664;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)411788396;
					short num8 = num;
					num = (short)1152214124;
					switch ((num8 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						num = (short)1327104000;
						if (num == 0)
						{
						}
						num = (short)1687879700;
						num2 = (int)((IntPtr)num);
						continue;
					}
					IL_596:
					if (this.CouplingZMarkerWhenMovingGateMarker)
					{
						num = (short)147259431;
						num2 = (int)((IntPtr)num);
						continue;
					}
					return;
					IL_693:
					if (marker_0.Id == 1)
					{
						return;
					}
					num = (short)726007808;
					num2 = (int)((IntPtr)num);
				}
				IL_85A:
				try
				{
					this.CouplingZMarkerWhenMovingGateMarker = true;
					this.xyLineChart.MovingMarker(num7, xanchor);
					return;
				}
				finally
				{
					this.CouplingZMarkerWhenMovingGateMarker = couplingZMarkerWhenMovingGateMarker;
				}
				IL_87C:
				throw new Exception("Cannot identify marker; marker 1 measures fixture z0; marker 2 (1-port characterization only) sets gating position; marker 3 (1-por characterization only) sets fixture length.");
			}
			}
		}

		// Token: 0x06001144 RID: 4420 RVA: 0x0012A3C8 File Offset: 0x001285C8
		private AdvancedFixtureCharacterizationConfig[] GetMarkerCoupledCfgs(AdvancedFixtureCharacterizationConfig advancedFixtureCharacterizationConfig_0)
		{
			List<AdvancedFixtureCharacterizationConfig> list;
			for (;;)
			{
				IL_00:
				short num = (short)445841408;
				num = (short)388235275;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						if (advancedFixtureCharacterizationConfig_0.IsTDD)
						{
							num = (short)389939207;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)866111303;
						short num3 = num;
						num = (short)2093993799;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00;
						default:
							num = (short)1114112;
							if (num == 0)
							{
							}
							num = (short)508428296;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 1:
					{
						num = (short)390987777;
						if (num == 0)
						{
						}
						AdvancedFixtureCharacterizationConfig tddCfgOfSameFixture;
						if (tddCfgOfSameFixture != null)
						{
							num = (short)1116602370;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_1FA;
					}
					case 2:
					{
						AdvancedFixtureCharacterizationConfig tddCfgOfSameFixture;
						list.Add(tddCfgOfSameFixture);
						num = (short)509607940;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 3:
					{
						AdvancedFixtureCharacterizationConfig tddCfgOfSameFixture = this.GetTddCfgOfSameFixture(advancedFixtureCharacterizationConfig_0);
						num = (short)1948844033;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 4:
					case 5:
						goto IL_1FA;
					case 6:
					{
						AdvancedFixtureCharacterizationConfig tccCfgOfSameFixture;
						list.Add(tccCfgOfSameFixture);
						num = (short)1652817925;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 7:
					{
						AdvancedFixtureCharacterizationConfig tccCfgOfSameFixture = this.GetTccCfgOfSameFixture(advancedFixtureCharacterizationConfig_0);
						num = (short)1578696714;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 8:
						if (advancedFixtureCharacterizationConfig_0.IsTCC)
						{
							num = (short)703528963;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_1FA;
					case 9:
						goto IL_1EE;
					case 10:
					{
						AdvancedFixtureCharacterizationConfig tccCfgOfSameFixture;
						if (tccCfgOfSameFixture != null)
						{
							num = (short)360316934;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_1FA;
					}
					}
					if (this.theAFR.Worker.GetCharacterizationMethod().IsEqualElectricalLength())
					{
						num = (short)407175177;
						num2 = (int)((IntPtr)num);
					}
					else
					{
						list = new List<AdvancedFixtureCharacterizationConfig>();
						num = (short)1844445184;
						num2 = (int)((IntPtr)num);
					}
				}
			}
			IL_1EE:
			return this._fixCharCfgs.ToArray<AdvancedFixtureCharacterizationConfig>();
			IL_1FA:
			return list.ToArray();
		}

		// Token: 0x06001145 RID: 4421 RVA: 0x0012A5D8 File Offset: 0x001287D8
		private AdvancedFixtureCharacterizationConfig GetTddCfgOfSameFixture(AdvancedFixtureCharacterizationConfig tccCfg)
		{
			short num = (short)52232194;
			int num2 = (int)((IntPtr)num);
			AdvancedFixtureCharacterizationConfig result;
			IEnumerator<AdvancedFixtureCharacterizationConfig> enumerator;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_7B;
				case 1:
					goto IL_221;
				}
				num = (short)2062942209;
				if (num == 0)
				{
				}
				if (!tccCfg.IsTCC)
				{
					num = (short)299302912;
					num = (short)151191553;
					num2 = (int)((IntPtr)num);
				}
				else
				{
					result = null;
					enumerator = this._fixCharCfgs.GetEnumerator();
					num = (short)798097408;
					num2 = (int)((IntPtr)num);
				}
			}
			IL_7B:
			try
			{
				num = (short)2006777864;
				num2 = (int)((IntPtr)num);
				for (;;)
				{
					num = (short)443959386;
					short num3 = num;
					num = (short)1387481178;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					case 1:
						goto IL_A8;
					default:
						goto IL_A8;
					}
					IL_92:
					num = (short)1733885956;
					num2 = (int)((IntPtr)num);
					continue;
					IL_A8:
					num = (short)1874460672;
					if (num == 0)
					{
					}
					switch (num2)
					{
					case 0:
						goto IL_1C6;
					case 1:
						if (enumerator.MoveNext())
						{
							AdvancedFixtureCharacterizationConfig advancedFixtureCharacterizationConfig = enumerator.Current;
							num = (short)1292697606;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_92;
					case 2:
						num = (short)1732509701;
						num2 = (int)((IntPtr)num);
						continue;
					case 3:
						goto IL_1C8;
					case 4:
						num = (short)2053767171;
						num2 = (int)((IntPtr)num);
						continue;
					case 5:
					{
						AdvancedFixtureCharacterizationConfig advancedFixtureCharacterizationConfig;
						if (advancedFixtureCharacterizationConfig.BelongToSameFixture(tccCfg))
						{
							num = (short)971767815;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 6:
					{
						AdvancedFixtureCharacterizationConfig advancedFixtureCharacterizationConfig;
						if (advancedFixtureCharacterizationConfig.IsTDD)
						{
							num = (short)812580866;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 7:
					{
						AdvancedFixtureCharacterizationConfig advancedFixtureCharacterizationConfig;
						result = advancedFixtureCharacterizationConfig;
						num = (short)145096704;
						num2 = (int)((IntPtr)num);
						continue;
					}
					}
					num = (short)1300889601;
					num2 = (int)((IntPtr)num);
				}
				IL_1C6:
				IL_1C8:;
			}
			finally
			{
				num = (short)857276418;
				num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_21E;
					case 1:
						enumerator.Dispose();
						num = (short)1115619328;
						num2 = (int)((IntPtr)num);
						continue;
					}
					if (enumerator == null)
					{
						break;
					}
					num = (short)1002504193;
					num2 = (int)((IntPtr)num);
				}
				IL_21E:;
			}
			return result;
			IL_221:
			return null;
		}

		// Token: 0x06001146 RID: 4422 RVA: 0x0012A824 File Offset: 0x00128A24
		private AdvancedFixtureCharacterizationConfig GetTccCfgOfSameFixture(AdvancedFixtureCharacterizationConfig tddCfg)
		{
			short num = (short)385548290;
			int num2 = (int)((IntPtr)num);
			AdvancedFixtureCharacterizationConfig result;
			IEnumerator<AdvancedFixtureCharacterizationConfig> enumerator;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_61;
				case 1:
					goto IL_207;
				}
				if (!tddCfg.IsTDD)
				{
					num = (short)1780219905;
					num2 = (int)((IntPtr)num);
				}
				else
				{
					result = null;
					enumerator = this._fixCharCfgs.GetEnumerator();
					num = (short)249954304;
					num2 = (int)((IntPtr)num);
				}
			}
			IL_61:
			try
			{
				num = (short)1350434824;
				num2 = (int)((IntPtr)num);
				for (;;)
				{
					num = (short)169430367;
					short num3 = num;
					num = (short)1205423455;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					case 1:
						goto IL_8E;
					default:
						goto IL_8E;
					}
					IL_78:
					num = (short)582746116;
					num2 = (int)((IntPtr)num);
					continue;
					IL_8E:
					num = (short)1051787264;
					if (num == 0)
					{
					}
					switch (num2)
					{
					case 0:
						goto IL_1AC;
					case 1:
						if (enumerator.MoveNext())
						{
							AdvancedFixtureCharacterizationConfig advancedFixtureCharacterizationConfig = enumerator.Current;
							num = (short)1375535110;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_78;
					case 2:
						num = (short)1129119749;
						num2 = (int)((IntPtr)num);
						continue;
					case 3:
						goto IL_1AE;
					case 4:
						num = (short)292880387;
						num2 = (int)((IntPtr)num);
						continue;
					case 5:
					{
						AdvancedFixtureCharacterizationConfig advancedFixtureCharacterizationConfig;
						if (advancedFixtureCharacterizationConfig.BelongToSameFixture(tddCfg))
						{
							num = (short)691470343;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 6:
					{
						AdvancedFixtureCharacterizationConfig advancedFixtureCharacterizationConfig;
						if (advancedFixtureCharacterizationConfig.IsTCC)
						{
							num = (short)1755447298;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 7:
					{
						AdvancedFixtureCharacterizationConfig advancedFixtureCharacterizationConfig;
						result = advancedFixtureCharacterizationConfig;
						num = (short)1374748672;
						num2 = (int)((IntPtr)num);
						continue;
					}
					}
					num = (short)1109000193;
					num2 = (int)((IntPtr)num);
				}
				IL_1AC:
				IL_1AE:;
			}
			finally
			{
				num = (short)1938358274;
				num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_204;
					case 1:
						enumerator.Dispose();
						num = (short)1669070848;
						num2 = (int)((IntPtr)num);
						continue;
					}
					if (enumerator == null)
					{
						break;
					}
					num = (short)229507073;
					num2 = (int)((IntPtr)num);
				}
				IL_204:;
			}
			return result;
			IL_207:
			num = (short)155648000;
			num = (short)1233387521;
			if (num == 0)
			{
			}
			return null;
		}

		// Token: 0x17000506 RID: 1286
		// (get) Token: 0x06001147 RID: 4423 RVA: 0x0012AA70 File Offset: 0x00128C70
		// (set) Token: 0x06001148 RID: 4424 RVA: 0x0012AAE0 File Offset: 0x00128CE0
		private WndMeasureImpedance.EditModes EditingMode
		{
			[CompilerGenerated]
			get
			{
				short num = (short)1896087553;
				if (num == 0)
				{
				}
				num = (short)33423360;
				num = (short)1969779668;
				short num2 = num;
				num = (short)532771796;
				switch (num2 == num)
				{
				default:
					num = (short)2074607616;
					if (num == 0)
					{
					}
					return this.<EditingMode>k__BackingField;
				}
			}
			[CompilerGenerated]
			set
			{
				short num = (short)1191837697;
				if (num == 0)
				{
				}
				num = (short)105119744;
				num = (short)2118408843;
				short num2 = num;
				num = (short)428104331;
				switch (num2 == num)
				{
				default:
					num = (short)247988224;
					if (num == 0)
					{
					}
					this.<EditingMode>k__BackingField = value;
					return;
				}
			}
		}

		// Token: 0x06001149 RID: 4425 RVA: 0x0012AB50 File Offset: 0x00128D50
		private void Update_EditingMode()
		{
			short num = (short)1265238017;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
				case 26:
					this.xyLineChart.LockMarker(3);
					this.xyLineChart.LockMarker(4);
					num = (short)1479147541;
					num2 = (int)((IntPtr)num);
					continue;
				case 1:
					goto IL_473;
				case 2:
					if (this.EditingMode == WndMeasureImpedance.EditModes.Gate)
					{
						num = (short)547946523;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)337182743;
					num2 = (int)((IntPtr)num);
					continue;
				case 3:
					this.groupboxSetMarkerPositionMeasuringFixtureZ0.Visibility = Visibility.Hidden;
					this.groupboxSetMarkerPositionGatingS11FixtureOn1PortStandard.Visibility = Visibility.Hidden;
					this.groupboxSetMarkerPositionSettingDesiredRoundtripFixtureLength.Visibility = Visibility.Visible;
					this.xyLineChart.LockMarker(2);
					this.xyLineChart.LockMarker(3);
					this.xyLineChart.UnlockMarker(4);
					num = (short)1617625103;
					num2 = (int)((IntPtr)num);
					continue;
				case 4:
					if (this.EditingMode == WndMeasureImpedance.EditModes.Impedance)
					{
						num = (short)1141899289;
						num2 = (int)((IntPtr)num);
						continue;
					}
					this.groupboxMeasuredFixtureZ0.Visibility = Visibility.Collapsed;
					num = (short)125435926;
					num2 = (int)((IntPtr)num);
					continue;
				case 5:
					if (this.EditingMode == WndMeasureImpedance.EditModes.FixtureLength)
					{
						num = (short)1814560774;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_24F;
				case 6:
					this.EditingMode = WndMeasureImpedance.EditModes.Impedance;
					num = (short)1313472526;
					num2 = (int)((IntPtr)num);
					continue;
				case 7:
					goto IL_51E;
				case 8:
					if (this.theAFR.CalRefZ0Option == CalibrationReferenceZ0Option.MeasuredFixtureZ0)
					{
						num = (short)826998800;
						num2 = (int)((IntPtr)num);
						continue;
					}
					this.xyLineChart.UnlockMarker(2);
					this.groupboxSetMarkerPositionMeasuringFixtureZ0.IsEnabled = true;
					num = (short)932118554;
					num2 = (int)((IntPtr)num);
					continue;
				case 9:
					goto IL_2BC;
				case 10:
				case 14:
					goto IL_24F;
				case 11:
					this.radiobuttonEditFixtureLength.Visibility = Visibility.Collapsed;
					this.radiobuttonEditImpedance.Visibility = Visibility.Collapsed;
					this.radiobuttonEditGate.IsChecked = new bool?(true);
					this.EditingMode = WndMeasureImpedance.EditModes.Gate;
					num = (short)1588789257;
					num2 = (int)((IntPtr)num);
					continue;
				case 12:
					if (this.theAFR.IsBandLimitedDevice)
					{
						num = (short)7274507;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_2BC;
				case 13:
					if (this.EditingMode == WndMeasureImpedance.EditModes.Impedance)
					{
						num = (short)259063825;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)1733885954;
					num2 = (int)((IntPtr)num);
					continue;
				case 15:
				case 19:
					break;
				case 16:
					this.xyLineChart.LockMarker(2);
					this.groupboxSetMarkerPositionMeasuringFixtureZ0.IsEnabled = false;
					num = (short)2028011520;
					num2 = (int)((IntPtr)num);
					continue;
				case 17:
					this.groupboxSetMarkerPositionMeasuringFixtureZ0.Visibility = Visibility.Visible;
					this.groupboxSetMarkerPositionGatingS11FixtureOn1PortStandard.Visibility = Visibility.Hidden;
					this.groupboxSetMarkerPositionSettingDesiredRoundtripFixtureLength.Visibility = Visibility.Hidden;
					num = (short)830603272;
					num2 = (int)((IntPtr)num);
					continue;
				case 18:
					if (this.theAFR.CalRefZ0Option == CalibrationReferenceZ0Option.MeasuredFixtureZ0)
					{
						goto IL_19C;
					}
					return;
				case 20:
				{
					if (!this.theAFR.IsOnePortCharacterization)
					{
						this.radiobuttonEditFixtureLength.Visibility = Visibility.Collapsed;
						num = (short)430374917;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)1331612764;
					short num3 = num;
					num = (short)1262210140;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_19C;
					default:
						num = (short)1997799424;
						if (num == 0)
						{
						}
						num = (short)598147096;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				}
				case 21:
					num = (short)273416192;
					break;
				case 22:
					return;
				case 23:
					if (this.EditingMode == WndMeasureImpedance.EditModes.FixtureLength)
					{
						num = (short)850657283;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				case 24:
					this.radiobuttonEditFixtureLength.Visibility = Visibility.Visible;
					num = (short)216334346;
					num2 = (int)((IntPtr)num);
					continue;
				case 25:
					this.groupboxMeasuredFixtureZ0.Visibility = Visibility.Visible;
					num = (short)490930194;
					num2 = (int)((IntPtr)num);
					continue;
				case 27:
					this.groupboxSetMarkerPositionMeasuringFixtureZ0.Visibility = Visibility.Hidden;
					this.groupboxSetMarkerPositionGatingS11FixtureOn1PortStandard.Visibility = Visibility.Visible;
					this.groupboxSetMarkerPositionSettingDesiredRoundtripFixtureLength.Visibility = Visibility.Hidden;
					this.xyLineChart.LockMarker(2);
					this.xyLineChart.UnlockMarker(3);
					this.xyLineChart.LockMarker(4);
					num = (short)1110966273;
					if (num == 0)
					{
					}
					num = (short)1668874259;
					num2 = (int)((IntPtr)num);
					continue;
				case 28:
					return;
				default:
					goto IL_473;
				}
				num = (short)1566113796;
				num2 = (int)((IntPtr)num);
				continue;
				IL_19C:
				num = (short)1938620423;
				num2 = (int)((IntPtr)num);
				continue;
				IL_24F:
				num = (short)965083148;
				num2 = (int)((IntPtr)num);
				continue;
				IL_2BC:
				num = (short)1624047629;
				num2 = (int)((IntPtr)num);
				continue;
				IL_473:
				if (!base.IsInitialized)
				{
					num = (short)1805778972;
					num2 = (int)((IntPtr)num);
				}
				else
				{
					num = (short)1860370452;
					num2 = (int)((IntPtr)num);
				}
			}
			IL_51E:
			this.textBoxValue.IsEnabled = false;
		}

		// Token: 0x0600114A RID: 4426 RVA: 0x0012B08C File Offset: 0x0012928C
		private void UpdateChartForBandLimited()
		{
			short num = (short)747569154;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					return;
				case 1:
					base.Title = "Fixture Impulse Response TDR Data";
					this.gBoxFixtureOptions.Header = "2. Select Fixture Impulse Response";
					goto IL_89;
				}
				num = (short)108265473;
				if (num == 0)
				{
				}
				num = (short)1261724708;
				short num3 = num;
				num = (short)1993630756;
				switch ((num3 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_89:
					num = (short)1828192256;
					num = (short)872349696;
					num2 = (int)((IntPtr)num);
					break;
				default:
					num = (short)529924096;
					if (num == 0)
					{
					}
					if (!this.theAFR.IsBandLimitedDevice)
					{
						return;
					}
					num = (short)11993089;
					num2 = (int)((IntPtr)num);
					break;
				}
			}
		}

		// Token: 0x0600114B RID: 4427 RVA: 0x0012B174 File Offset: 0x00129374
		private void RadioButton_ImpedanceMode_Checked(object sender, RoutedEventArgs e)
		{
			short num = (short)2117206017;
			if (num == 0)
			{
			}
			if (!base.IsInitialized)
			{
				num = (short)7471104;
				num = (short)1983605195;
				short num2 = num;
				num = (short)2070440395;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					num = (short)587005952;
					if (num == 0)
					{
					}
					return;
				}
			}
			this.EditingMode = WndMeasureImpedance.EditModes.Impedance;
			this.Update_EditingMode();
			this.xyLineChart.Redraw();
		}

		// Token: 0x0600114C RID: 4428 RVA: 0x0012B200 File Offset: 0x00129400
		private void RadioButton_GateMode_Checked(object sender, RoutedEventArgs e)
		{
			short num;
			if (!base.IsInitialized)
			{
				num = (short)1800016073;
				short num2 = num;
				num = (short)1985351881;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_54;
				case 1:
					break;
				default:
					num = (short)2093678592;
					break;
				}
				num = (short)1322123264;
				if (num == 0)
				{
				}
				return;
			}
			IL_54:
			num = (short)401211393;
			if (num == 0)
			{
			}
			this.EditingMode = WndMeasureImpedance.EditModes.Gate;
			this.Update_EditingMode();
			this.xyLineChart.Redraw();
		}

		// Token: 0x0600114D RID: 4429 RVA: 0x0012B28C File Offset: 0x0012948C
		private void RadioButton_FixtureLength_Checked(object sender, RoutedEventArgs e)
		{
			short num = (short)1391853571;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_83;
				case 1:
					goto IL_C6;
				case 2:
					num = (short)87162880;
					if (!this.theAFR.IsOnePortCharacterization)
					{
						num = (short)1668153345;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_E3;
				}
				if (!base.IsInitialized)
				{
					num = (short)188088320;
					num2 = (int)((IntPtr)num);
				}
				else
				{
					num = (short)2013790210;
					num2 = (int)((IntPtr)num);
				}
			}
			IL_83:
			num = (short)1197338598;
			short num3 = num;
			num = (short)383053798;
			switch ((num3 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_C6:
				num = (short)1449984001;
				if (num == 0)
				{
				}
				MessageBox.Show("Advanced Fixture Length Adjustment only supports 1-port characterization.");
				return;
			default:
				num = (short)1304035328;
				if (num == 0)
				{
				}
				return;
			}
			IL_E3:
			this.EditingMode = WndMeasureImpedance.EditModes.FixtureLength;
			this.Update_EditingMode();
			this.xyLineChart.Redraw();
		}

		// Token: 0x0600114E RID: 4430 RVA: 0x0012B394 File Offset: 0x00129594
		private bool AutoIterateImpedance()
		{
			if (!base.IsInitialized)
			{
				short num = (short)563305002;
				short num2 = num;
				num = (short)36723242;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_66;
				case 1:
					break;
				default:
					num = (short)357957632;
					break;
				}
				num = (short)1083179008;
				if (num == 0)
				{
				}
				num = (short)1513816065;
				if (num == 0)
				{
				}
				return false;
			}
			IL_66:
			return this.radiobuttonImpedanceMethodAuto.IsChecked.GetValueOrDefault();
		}

		// Token: 0x0600114F RID: 4431 RVA: 0x0012B41C File Offset: 0x0012961C
		private bool MarkerReadImpedance()
		{
			if (!base.IsInitialized)
			{
				short num = (short)1284375605;
				short num2 = num;
				num = (short)975176757;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_66;
				case 1:
					break;
				default:
					num = (short)2122907648;
					break;
				}
				num = (short)926875648;
				if (num == 0)
				{
				}
				num = (short)1774649345;
				if (num == 0)
				{
				}
				return true;
			}
			IL_66:
			return this.radiobuttonImpedanceMethodMarker.IsChecked.GetValueOrDefault();
		}

		// Token: 0x06001150 RID: 4432 RVA: 0x0012B4A4 File Offset: 0x001296A4
		private void TextBox_LostFocus_SetMarkerPositionMeasuringFixtureZ0(object sender, RoutedEventArgs e)
		{
			short num = (short)189136897;
			if (num == 0)
			{
			}
			num = (short)1395589120;
			num = (short)771677842;
			short num2 = num;
			num = (short)292150930;
			switch (num2 == num)
			{
			default:
				num = (short)1715142656;
				if (num == 0)
				{
				}
				this.Do_SetMarkerPositionMeasuringFixtureZ0();
				return;
			}
		}

		// Token: 0x06001151 RID: 4433 RVA: 0x0012B514 File Offset: 0x00129714
		private void TextBox_KeyDown_SetMarkerPositionMeasuringFixtureZ0(object sender, KeyEventArgs e)
		{
			if (e.Key != Key.Return)
			{
				short num = (short)358481921;
				if (num == 0)
				{
				}
				num = (short)643891200;
				num = (short)596701827;
				short num2 = num;
				num = (short)1524822659;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					num = (short)1429405696;
					if (num == 0)
					{
					}
					return;
				}
			}
			this.Do_SetMarkerPositionMeasuringFixtureZ0();
		}

		// Token: 0x06001152 RID: 4434 RVA: 0x0012B590 File Offset: 0x00129790
		private void Do_SetMarkerPositionMeasuringFixtureZ0()
		{
			for (;;)
			{
				int markerID = 2;
				TextBox textBox_ = this.textboxSetMarkerPositionMeasuringFixtureZ0;
				short num = (short)1060110338;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					num = (short)1150681088;
					switch (num2)
					{
					case 0:
						goto IL_C9;
					case 1:
						this.Update_TextBox_BindingTarget_MarkerPosition(textBox_);
						goto IL_76;
					case 2:
					{
						num = (short)1633419265;
						if (num == 0)
						{
						}
						num = (short)83223055;
						short num3 = num;
						num = (short)590602767;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_76;
						default:
							num = (short)148439040;
							if (num == 0)
							{
							}
							if (!this.Update_TextBox_BindingSource_MarkerPosition(markerID, textBox_))
							{
								num = (short)1047724033;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_C9;
						}
						break;
					}
					}
					break;
					IL_76:
					num = (short)980615168;
					num2 = (int)((IntPtr)num);
				}
			}
			IL_C9:
			this.Preview();
			this.xyLineChart.Redraw();
		}

		// Token: 0x06001153 RID: 4435 RVA: 0x0012B678 File Offset: 0x00129878
		private void ButtonClick_Reset_MarkerPositionMeasuringFixtureZ0(object sender, RoutedEventArgs e)
		{
			short num = (short)1057151117;
			short num2 = num;
			num = (short)249944205;
			switch (num2 == num)
			{
			default:
				num = (short)1561985024;
				break;
			case true:
				break;
			}
			num = (short)906559489;
			if (num == 0)
			{
			}
			num = (short)103612416;
			if (num == 0)
			{
			}
			this.Update_TextBox_BindingSource_MarkerPosition(2, this.SelectedFixCharCfg.DefaultMarkerPositionMeasuringFixtureZ0);
			this.Preview();
			this.xyLineChart.Redraw();
		}

		// Token: 0x06001154 RID: 4436 RVA: 0x0012B6F0 File Offset: 0x001298F0
		private void ButtonClick_IteratePortZTransform(object sender, RoutedEventArgs e)
		{
			short num;
			for (;;)
			{
				Cursor overrideCursor = Mouse.OverrideCursor;
				try
				{
					Mouse.OverrideCursor = Cursors.Wait;
					this.ExecuteIteraionZTransform();
					TextBox textBox_ = this.textboxSetMarkerPositionMeasuringFixtureZ0;
					this.Update_TextBox_BindingTarget_MarkerPosition(textBox_);
					this.Preview();
					this.xyLineChart.Redraw();
				}
				catch (Exception ex)
				{
					MessageBox.Show(ex.ToString());
				}
				finally
				{
					Mouse.OverrideCursor = overrideCursor;
				}
				num = (short)1214023143;
				short num2 = num;
				num = (short)404325863;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					continue;
				case 1:
					goto IL_85;
				}
				break;
			}
			num = (short)1392246784;
			IL_85:
			num = (short)1939996672;
			if (num == 0)
			{
			}
			num = (short)2019753985;
			if (num == 0)
			{
			}
		}

		// Token: 0x06001155 RID: 4437 RVA: 0x0012B7C0 File Offset: 0x001299C0
		private void ExecuteIteraionZTransform()
		{
			short num;
			for (;;)
			{
				base.IsEnabled = false;
				AdvancedFixtureCharacterizationConfig[] charCfgs = null;
				bool? isChecked = this.checkboxIterateAll.IsChecked;
				num = (short)627113984;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (isChecked.GetValueOrDefault())
						{
							num = (short)1596522498;
							num2 = (int)((IntPtr)num);
							continue;
						}
						charCfgs = new AdvancedFixtureCharacterizationConfig[]
						{
							this.SelectedFixCharCfg
						};
						num = (short)1907556355;
						num2 = (int)((IntPtr)num);
						continue;
					case 1:
					case 3:
						num = (short)679608324;
						num2 = (int)((IntPtr)num);
						continue;
					case 2:
						charCfgs = this._fixCharCfgs.ToArray<AdvancedFixtureCharacterizationConfig>();
						num = (short)1335230465;
						num2 = (int)((IntPtr)num);
						continue;
					case 4:
						goto IL_D3;
					}
					break;
				}
			}
			IL_D3:
			try
			{
				for (;;)
				{
					Task task = Task.Run(delegate()
					{
						short num4 = (short)1884198255;
						short num5 = num4;
						num4 = (short)1319671151;
						switch (num5 == num4)
						{
						default:
							num4 = (short)840237056;
							if (num4 == 0)
							{
							}
							num4 = (short)1273561088;
							num4 = (short)1043464193;
							if (num4 == 0)
							{
							}
							CS$<>8__locals1.<>4__this.UpdatedInfo("Start Fixture Impedance Iteration ...", false);
							WndMeasureImpedance.IterateAll(CS$<>8__locals1.<>4__this.theAFR, CS$<>8__locals1.charCfgs, new Action(CS$<>8__locals1.<>4__this.SettingsBack2AFR));
							CS$<>8__locals1.<>4__this.UpdatedInfo("Impedance Iteration Completed !", true);
							return;
						}
					});
					num = (short)1266548737;
					int num2 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num2)
						{
						case 0:
						{
							num = (short)1736000173;
							short num3 = num;
							num = (short)1091715757;
							switch ((num3 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_10E;
							default:
								num = (short)1072168960;
								if (num == 0)
								{
								}
								num = (short)835387394;
								num2 = (int)((IntPtr)num);
								continue;
							}
							break;
						}
						case 1:
						case 5:
							num = (short)407633924;
							num2 = (int)((IntPtr)num);
							continue;
						case 2:
							goto IL_200;
						case 3:
							Dispatcher.CurrentDispatcher.Invoke(DispatcherPriority.Background, new DispatcherOperationCallback(delegate(object unused)
							{
								short num4 = (short)1708391356;
								short num5 = num4;
								num4 = (short)648346556;
								switch (num5 == num4)
								{
								default:
									num4 = (short)1271529473;
									if (num4 == 0)
									{
									}
									num4 = (short)1696137216;
									num4 = (short)1864957952;
									if (num4 == 0)
									{
									}
									return null;
								}
							}), null);
							num = (short)1180631045;
							num2 = (int)((IntPtr)num);
							continue;
						case 4:
							if (task.IsCompleted)
							{
								num = (short)205258752;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_10E;
						}
						break;
						IL_10E:
						Thread.Sleep(100);
						num = (short)328859651;
						num2 = (int)((IntPtr)num);
					}
				}
				IL_200:;
			}
			catch (Exception ex)
			{
				throw ex;
			}
			finally
			{
				base.IsEnabled = true;
			}
			num = (short)737476609;
			if (num == 0)
			{
			}
			num = (short)794492928;
		}

		// Token: 0x06001156 RID: 4438 RVA: 0x0012BA28 File Offset: 0x00129C28
		private void UpdatedInfo(string string_0, bool blEnd = false)
		{
			short num = (short)1000341504;
			num = (short)407335516;
			short num2 = num;
			num = (short)2125034076;
			switch (num2 == num)
			{
			default:
				num = (short)728956929;
				if (num == 0)
				{
				}
				num = (short)1369899008;
				if (num == 0)
				{
				}
				base.Dispatcher.Invoke(delegate()
				{
					short num3;
					for (;;)
					{
						Mouse.OverrideCursor = Cursors.Wait;
						this.tBlock.Text = string_0;
						num3 = (short)136052738;
						int num4 = (int)((IntPtr)num3);
						for (;;)
						{
							switch (num4)
							{
							case 0:
								num3 = (short)1926889473;
								if (num3 == 0)
								{
								}
								Mouse.OverrideCursor = Cursors.Arrow;
								num3 = (short)1476460545;
								num4 = (int)((IntPtr)num3);
								continue;
							case 1:
							{
								num3 = (short)31436717;
								short num5 = num3;
								num3 = (short)1675472813;
								switch ((num5 == num3) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_1A;
								}
								goto Block_1;
							}
							case 2:
								num3 = (short)1359151104;
								if (blEnd)
								{
									goto IL_1A;
								}
								return;
							}
							break;
							IL_1A:
							num3 = (short)2073427968;
							num4 = (int)((IntPtr)num3);
						}
					}
					Block_1:
					num3 = (short)802553856;
					if (num3 == 0)
					{
					}
				});
				return;
			}
		}

		// Token: 0x06001157 RID: 4439 RVA: 0x0012BAC4 File Offset: 0x00129CC4
		private void RadiobuttonImpedanceMethodAuto_Checked(object sender, RoutedEventArgs e)
		{
			short num = (short)672333824;
			int num2 = (int)((IntPtr)num);
			Cursor overrideCursor;
			for (;;)
			{
				switch (num2)
				{
				case 0:
				{
					num = (short)177569511;
					short num3 = num;
					num = (short)1081769703;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_B0;
					default:
						num = (short)1906704384;
						num = (short)327221248;
						if (num == 0)
						{
						}
						break;
					}
					break;
				}
				case 1:
					goto IL_B0;
				case 2:
					goto IL_F7;
				}
				if (!UserSettings.Instance.Tweaks.MeasuredFixtureZ0IsAutoIteration)
				{
					num = (short)899022850;
					num2 = (int)((IntPtr)num);
				}
				else
				{
					overrideCursor = Mouse.OverrideCursor;
					num = (short)245301249;
					num2 = (int)((IntPtr)num);
				}
			}
			IL_B0:
			try
			{
				Mouse.OverrideCursor = Cursors.Wait;
				this.ExecuteIteraionZTransform();
				TextBox textBox_ = this.textboxSetMarkerPositionMeasuringFixtureZ0;
				this.Update_TextBox_BindingTarget_MarkerPosition(textBox_);
				this.Preview();
				this.xyLineChart.Redraw();
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.ToString());
			}
			finally
			{
				Mouse.OverrideCursor = overrideCursor;
			}
			return;
			IL_F7:
			num = (short)263389185;
			if (num == 0)
			{
			}
		}

		// Token: 0x06001158 RID: 4440 RVA: 0x0012BBF8 File Offset: 0x00129DF8
		public static void IterateAll(AutoFixtureRemoval theSameAFR, AdvancedFixtureCharacterizationConfig[] charCfgs, Action setBackAction)
		{
			short num;
			try
			{
				num = (short)2135293952;
				switch (num)
				{
				}
				for (;;)
				{
					theSameAFR.Worker.ImpedanceIterationIsOngoing = true;
					theSameAFR.Worker.ImpedanceIterationProcessFarEnd = false;
					num = (short)820445215;
					int num2 = (int)((IntPtr)num);
					for (;;)
					{
						int num3;
						AdvancedFixtureCharacterizationConfig advancedFixtureCharacterizationConfig;
						int num5;
						int num6;
						double num8;
						double num10;
						bool flag;
						List<double> list;
						double num12;
						List<double> list2;
						double value;
						double num13;
						double num14;
						int num15;
						int num16;
						double num17;
						switch (num2)
						{
						case 0:
							if (num3 >= charCfgs.Length)
							{
								num = (short)660930607;
								num2 = (int)((IntPtr)num);
								continue;
							}
							advancedFixtureCharacterizationConfig = charCfgs[num3];
							theSameAFR.Worker.ImpedanceIterationFixtureName = advancedFixtureCharacterizationConfig.CalculatedParentFixtureChars.FixtureName;
							num = (short)185073747;
							num2 = (int)((IntPtr)num);
							continue;
						case 1:
						case 99:
							goto IL_C7;
						case 2:
						{
							int num4;
							ImpedanceProfile[] impedanceProfileOfExtractedFixture;
							if (num4 >= impedanceProfileOfExtractedFixture.Length)
							{
								num = (short)835059749;
								num2 = (int)((IntPtr)num);
								continue;
							}
							ImpedanceProfile impedanceProfile = impedanceProfileOfExtractedFixture[num4];
							num = (short)439549969;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 3:
							if (num5 < 10)
							{
								num = (short)1338703888;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_6CB;
						case 4:
							goto IL_72D;
						case 5:
						{
							CharacterizationMethod characterizationMethod = ((Class8)theSameAFR.Worker).method_31();
							num = (short)1788280891;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 6:
						case 85:
							num = (short)1424818252;
							num2 = (int)((IntPtr)num);
							continue;
						case 7:
							goto IL_AAC;
						case 8:
						{
							double[] array;
							if (array == null)
							{
								num = (short)136708120;
								num2 = (int)((IntPtr)num);
								continue;
							}
							num6 = array.Length;
							int num7 = (int)((double)num6 * 0.01);
							num = (short)1551368217;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 9:
						{
							CharacterizationMethod characterizationMethod2;
							if (characterizationMethod2 >= CharacterizationMethod.FixAB_OneThruEquIL)
							{
								num = (short)1773273177;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_2B3;
						}
						case 10:
							num = (short)947978294;
							num2 = (int)((IntPtr)num);
							continue;
						case 11:
						case 30:
							num = (short)894697540;
							num2 = (int)((IntPtr)num);
							continue;
						case 12:
						{
							int num7;
							num8 /= (double)num7;
							double num9 = num8 - num10;
							num = (short)112722020;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 13:
							if (!flag)
							{
								num = (short)1559429211;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_AA;
						case 14:
						{
							num = (short)1144829118;
							short num11 = num;
							num = (short)1174189246;
							switch ((num11 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_72D;
							default:
							{
								num = (short)954073088;
								if (num == 0)
								{
								}
								int num7 = 1;
								num = (short)1000079418;
								num2 = (int)((IntPtr)num);
								continue;
							}
							}
							break;
						}
						case 15:
							num12 = list[list.Count - 1];
							value = list2[list2.Count - 1];
							num = (short)1032978476;
							num2 = (int)((IntPtr)num);
							continue;
						case 16:
							num5 = 10;
							num = (short)311885887;
							num2 = (int)((IntPtr)num);
							continue;
						case 17:
						{
							ImpedanceProfile impedanceProfile;
							if (impedanceProfile.SignalMode == advancedFixtureCharacterizationConfig.SignalMode)
							{
								num = (short)1232470098;
								num2 = (int)((IntPtr)num);
								continue;
							}
							int num4;
							num4++;
							num = (short)1177813071;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 18:
						case 19:
						case 33:
						case 56:
						case 66:
						case 72:
						case 80:
							num = (short)44695645;
							num2 = (int)((IntPtr)num);
							continue;
						case 20:
							if (WndMeasureImpedance.wndThis != null)
							{
								num = (short)1826095178;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_B4C;
						case 21:
							goto IL_105;
						case 22:
							goto IL_B4C;
						case 23:
						case 37:
							num = (short)915603464;
							num2 = (int)((IntPtr)num);
							continue;
						case 24:
							num = (short)1249574944;
							num2 = (int)((IntPtr)num);
							continue;
						case 25:
						{
							int num7;
							if (num7 < 1)
							{
								num = (short)162529294;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_744;
						}
						case 26:
							if (advancedFixtureCharacterizationConfig.IsTCC)
							{
								num = (short)1644560476;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_22A;
						case 27:
							if (list.Count > 0)
							{
								num = (short)1743585295;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_897;
						case 28:
						case 62:
							theSameAFR.Worker.ImpedanceIterationCount++;
							num = (short)1748238365;
							num2 = (int)((IntPtr)num);
							continue;
						case 29:
							if (theSameAFR.Worker.ImpedanceIterationCount <= num5)
							{
								num = (short)1574764590;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_AAC;
						case 31:
						{
							bool isEnhancedImpedanceIterationEnabled = UserSettings.Instance.Tweaks.IsEnhancedImpedanceIterationEnabled;
							CharacterizationMethod characterizationMethod3 = theSameAFR.Worker.GetCharacterizationMethod();
							if (isEnhancedImpedanceIterationEnabled && characterizationMethod3 >= CharacterizationMethod.FixAB_OneThruEquIL && characterizationMethod3 <= CharacterizationMethod.FixAB_TwoThruPrpIL)
							{
								theSameAFR.Worker.ImpedanceIterationProcessFarEnd = true;
							}
							if (isEnhancedImpedanceIterationEnabled)
							{
								num = (short)1940783139;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_2B3;
						}
						case 32:
							goto IL_FD8;
						case 34:
						{
							CharacterizationMethod characterizationMethod;
							if (characterizationMethod <= CharacterizationMethod.FixAB_TwoThruPrpIL)
							{
								num = (short)528220257;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_72D;
						}
						case 35:
							num = (short)2070741079;
							num2 = (int)((IntPtr)num);
							continue;
						case 36:
							num10 = theSameAFR.SpecifiedZ0;
							num = (short)717160547;
							num2 = (int)((IntPtr)num);
							continue;
						case 38:
						{
							double num9;
							if (Math.Abs(num9) < Math.Abs(num12))
							{
								num = (short)112721972;
								num2 = (int)((IntPtr)num);
								continue;
							}
							num13 = num12;
							num = (short)1364721670;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 39:
							if (theSameAFR.CalRefZ0Option == CalibrationReferenceZ0Option.SystemZ0)
							{
								num = (short)1443102775;
								num2 = (int)((IntPtr)num);
								continue;
							}
							num = (short)1587675185;
							num2 = (int)((IntPtr)num);
							continue;
						case 40:
						{
							double num9;
							num14 = num9;
							num = (short)1446510643;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 41:
							num10 *= 2.0;
							num = (short)1873150040;
							num2 = (int)((IntPtr)num);
							continue;
						case 42:
							setBackAction();
							num = (short)523567152;
							num2 = (int)((IntPtr)num);
							continue;
						case 43:
						{
							list.Add(num13);
							double num9;
							list2.Add(num9);
							num15 = 0;
							num12 = num13;
							value = num9;
							num = (short)1526857749;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 44:
							goto IL_897;
						case 45:
						case 79:
							num = (short)1796407298;
							num2 = (int)((IntPtr)num);
							continue;
						case 46:
							num = (short)171114569;
							num2 = (int)((IntPtr)num);
							continue;
						case 47:
							num = (short)972226621;
							num2 = (int)((IntPtr)num);
							continue;
						case 48:
							theSameAFR.CharSettingsChanged();
							theSameAFR.Worker.Characterize();
							num = (short)911933453;
							num2 = (int)((IntPtr)num);
							continue;
						case 49:
							if (theSameAFR.CalRefZ0Option == CalibrationReferenceZ0Option.SpecifiedZ0)
							{
								num = (short)1419051044;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_C7;
						case 50:
							theSameAFR.Worker.ImpedanceIterationProcessFarEnd = true;
							num = (short)1162674262;
							num2 = (int)((IntPtr)num);
							continue;
						case 51:
							goto IL_32A;
						case 52:
						{
							double num9;
							num13 = num9;
							num = (short)1705312341;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 53:
							num = (short)1286275111;
							num2 = (int)((IntPtr)num);
							continue;
						case 54:
							if (theSameAFR.Worker is Class8)
							{
								num = (short)854392837;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_72D;
						case 55:
							num10 = theSameAFR.SystemZ0;
							num = (short)726204417;
							num2 = (int)((IntPtr)num);
							continue;
						case 57:
							num = (short)1188036692;
							num2 = (int)((IntPtr)num);
							continue;
						case 58:
							goto IL_744;
						case 59:
						{
							CharacterizationMethod characterizationMethod;
							if (characterizationMethod >= CharacterizationMethod.FixAB_OneThruEquIL)
							{
								num = (short)293994592;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_72D;
						}
						case 60:
						case 94:
							goto IL_16D;
						case 61:
							goto IL_FE8;
						case 63:
							goto IL_6CB;
						case 64:
							if (advancedFixtureCharacterizationConfig.IsTDD)
							{
								num = (short)1051721769;
								num2 = (int)((IntPtr)num);
								continue;
							}
							num = (short)1737097242;
							num2 = (int)((IntPtr)num);
							continue;
						case 65:
							if (theSameAFR.Worker is Class7)
							{
								num = (short)2032664653;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_2B3;
						case 67:
							num = (short)1757806612;
							num2 = (int)((IntPtr)num);
							continue;
						case 68:
						{
							int num7;
							if (num16 < num6 - num7)
							{
								num = (short)889847820;
								num2 = (int)((IntPtr)num);
								continue;
							}
							double[] array;
							num8 += array[num16];
							num16--;
							num = (short)1881931806;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 69:
						case 71:
							num = (short)1553596416;
							num2 = (int)((IntPtr)num);
							continue;
						case 70:
							if (setBackAction != null)
							{
								num = (short)1122435114;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_FDD;
						case 73:
							if (num15 > 5)
							{
								num = (short)279773191;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_16D;
						case 74:
							WndMeasureImpedance.wndThis.UpdatedInfo(string.Format("Iterating Impedance for Fixture {0} ...", advancedFixtureCharacterizationConfig.Name), false);
							num = (short)394395670;
							num2 = (int)((IntPtr)num);
							continue;
						case 75:
						{
							CharacterizationMethod characterizationMethod2;
							if (characterizationMethod2 <= CharacterizationMethod.FixAB_TwoThruPrpIL)
							{
								num = (short)82968626;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_2B3;
						}
						case 76:
							switch (num15)
							{
							case 0:
								num15++;
								num = (short)1622736962;
								num2 = (int)((IntPtr)num);
								continue;
							case 1:
								num13 *= 0.5;
								num15++;
								num = (short)1492844600;
								num2 = (int)((IntPtr)num);
								continue;
							case 2:
								num13 *= 2.0;
								num15++;
								num = (short)684458002;
								num2 = (int)((IntPtr)num);
								continue;
							case 3:
								num13 *= -1.0;
								num15++;
								num = (short)915538000;
								num2 = (int)((IntPtr)num);
								continue;
							case 4:
								num13 *= -0.5;
								num15++;
								num = (short)1451491361;
								num2 = (int)((IntPtr)num);
								continue;
							case 5:
								num13 *= -2.0;
								num15++;
								num = (short)1845035080;
								num2 = (int)((IntPtr)num);
								continue;
							default:
								num = (short)227278943;
								num2 = (int)((IntPtr)num);
								continue;
							}
							break;
						case 77:
						{
							CharacterizationMethod characterizationMethod2 = ((Class7)theSameAFR.Worker).method_36();
							num = (short)539295753;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 78:
							advancedFixtureCharacterizationConfig.MeasuredFixtureZ0 -= num13;
							num = (short)1909850174;
							num2 = (int)((IntPtr)num);
							continue;
						case 81:
							if (!theSameAFR.Worker.ImpedanceIterationProcessFarEnd)
							{
								num = (short)1946746933;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_C7;
						case 82:
						{
							ImpedanceProfile impedanceProfile;
							double[] array = impedanceProfile.YData;
							num = (short)754450455;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 83:
							if (theSameAFR.IsDifferential == !advancedFixtureCharacterizationConfig.IsSingleEnded)
							{
								num = (short)1056702531;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_AA;
						case 84:
							if (theSameAFR.Worker.ImpedanceIterationCount == 0)
							{
								num = (short)2092564520;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_32A;
						case 86:
							goto IL_2B3;
						case 87:
						{
							CharacterizationMethod characterizationMethod3;
							if (characterizationMethod3 == CharacterizationMethod.FixN_RxN)
							{
								num = (short)26017802;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_2B3;
						}
						case 88:
						case 90:
							goto IL_22A;
						case 89:
							num = (short)1460142155;
							num2 = (int)((IntPtr)num);
							continue;
						case 91:
						{
							double[] array = null;
							ImpedanceProfile[] impedanceProfileOfExtractedFixture = advancedFixtureCharacterizationConfig.CalculatedParentFixtureChars.GetImpedanceProfileOfExtractedFixture(theSameAFR.Worker.ImpedanceIterationProcessFarEnd);
							int num4 = 0;
							num = (short)192610349;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 92:
							num10 /= 2.0;
							num = (short)1137639514;
							num2 = (int)((IntPtr)num);
							continue;
						case 93:
							if (theSameAFR.Worker.ImpedanceIterationProcessFarEnd)
							{
								num = (short)1863450702;
								num2 = (int)((IntPtr)num);
								continue;
							}
							advancedFixtureCharacterizationConfig.MeasuredFixtureZ0 += num13;
							num = (short)1561657372;
							num2 = (int)((IntPtr)num);
							continue;
						case 95:
							num = (short)1201864723;
							num2 = (int)((IntPtr)num);
							continue;
						case 96:
							num = (short)1633550370;
							num2 = (int)((IntPtr)num);
							continue;
						case 97:
							theSameAFR.Worker.ImpedanceIterationProcessFarEnd = true;
							num = (short)1648558084;
							num2 = (int)((IntPtr)num);
							continue;
						case 98:
						{
							double num9;
							if (Math.Abs(num9) < Math.Abs(value))
							{
								num = (short)11927595;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_105;
						}
						case 100:
						{
							double num9;
							if (Math.Abs(num9) >= num17)
							{
								num = (short)321257529;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_AA;
						}
						case 101:
						{
							theSameAFR.Worker.ImpedanceIterationResetData = (theSameAFR.Worker.ImpedanceIterationCount == 0 && (theSameAFR.Worker.ImpedanceIterationFixtureName == FixtureNames.FixtureA || theSameAFR.Worker.ImpedanceIterationFixtureName == FixtureNames.FixtureA1) && (advancedFixtureCharacterizationConfig.IsSingleEnded || advancedFixtureCharacterizationConfig.IsTDD));
							double measuredFixtureZ = advancedFixtureCharacterizationConfig.MeasuredFixtureZ0;
							num = (short)515440710;
							num2 = (int)((IntPtr)num);
							continue;
						}
						}
						break;
						IL_AA:
						num3++;
						num = (short)525664325;
						num2 = (int)((IntPtr)num);
						continue;
						IL_C7:
						num = (short)1715273792;
						num2 = (int)((IntPtr)num);
						continue;
						IL_105:
						num = (short)1018626086;
						num2 = (int)((IntPtr)num);
						continue;
						IL_16D:
						num = (short)999620709;
						num2 = (int)((IntPtr)num);
						continue;
						IL_22A:
						list = new List<double>();
						list2 = new List<double>();
						theSameAFR.Worker.ImpedanceIterationCount = 0;
						num15 = 0;
						double measuredFixtureZ2 = advancedFixtureCharacterizationConfig.MeasuredFixtureZ0;
						num14 = 0.0;
						num13 = 0.0;
						flag = false;
						num = (short)1287061564;
						num2 = (int)((IntPtr)num);
						continue;
						IL_2B3:
						num17 = Math.Abs(UserSettings.Instance.Tweaks.MeasuredFixtureZ0IterationTolerance);
						num5 = UserSettings.Instance.Tweaks.MeasuredFixtureZ0IterationNumber;
						num = (short)1940193283;
						num2 = (int)((IntPtr)num);
						continue;
						IL_32A:
						num12 = num14 / num10 * measuredFixtureZ2;
						value = num14;
						num = (short)882769947;
						num2 = (int)((IntPtr)num);
						continue;
						IL_6CB:
						num3 = 0;
						num = (short)615055431;
						num2 = (int)((IntPtr)num);
						continue;
						IL_72D:
						num = (short)357171265;
						num2 = (int)((IntPtr)num);
						continue;
						IL_744:
						num8 = 0.0;
						num16 = num6 - 1;
						num = (short)17432587;
						num2 = (int)((IntPtr)num);
						continue;
						IL_897:
						num = (short)332398690;
						num2 = (int)((IntPtr)num);
						continue;
						IL_AAC:
						advancedFixtureCharacterizationConfig.MeasuredFixtureZ0 = measuredFixtureZ2;
						flag = true;
						num = (short)814940254;
						num2 = (int)((IntPtr)num);
						continue;
						IL_B4C:
						num10 = theSameAFR.SystemZ0;
						num = (short)2109341777;
						num2 = (int)((IntPtr)num);
					}
				}
				IL_FD8:
				goto IL_11E0;
				IL_FDD:
				throw new Exception("Impedance Iterator can't set back results!");
				IL_FE8:;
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
					num = (short)2092761095;
					int num2 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num2)
						{
						case 0:
							WndMeasureImpedance.wndThis.UpdatedInfo("Impedance Iteration Completed !", true);
							num = (short)1823408136;
							num2 = (int)((IntPtr)num);
							continue;
						case 1:
						case 5:
							theSameAFR.Worker.ImpedanceIterationCount = 0;
							num = (short)838336521;
							num2 = (int)((IntPtr)num);
							continue;
						case 2:
							theSameAFR.CharSettingsChanged();
							theSameAFR.Worker.Characterize();
							num = (short)225181701;
							num2 = (int)((IntPtr)num);
							continue;
						case 3:
							num = (short)2126315521;
							if (num != 0)
							{
								goto IL_104A;
							}
							goto IL_104A;
						case 4:
							theSameAFR.Worker.FineTune();
							num = (short)1450049539;
							num2 = (int)((IntPtr)num);
							continue;
						case 6:
							if (WndMeasureImpedance.wndThis != null)
							{
								num = (short)1417674752;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_11DF;
						case 7:
							if (theSameAFR.Worker.ImpedanceIterationCount < 0)
							{
								num = (short)655032322;
								num2 = (int)((IntPtr)num);
								continue;
							}
							theSameAFR.Worker.SaveFixturesToTempFiles(null);
							num = (short)1418657793;
							num2 = (int)((IntPtr)num);
							continue;
						case 8:
							goto IL_11DF;
						case 9:
							if (theSameAFR.GatingOnDutMeasurement)
							{
								num = (short)503840779;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_104A;
						case 10:
							if (UserSettings.Instance.Tweaks.IsFineTuningEnabled)
							{
								num = (short)185008132;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_104A;
						case 11:
							num = (short)736755722;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
						IL_104A:
						num = (short)141754374;
						num2 = (int)((IntPtr)num);
					}
				}
				IL_11DF:;
			}
			IL_11E0:
			num = (short)1091895296;
		}

		// Token: 0x06001159 RID: 4441 RVA: 0x0012CE24 File Offset: 0x0012B024
		private bool Update_TextBox_BindingSource_MarkerPosition(int markerID, TextBox textBox_0)
		{
			short num;
			for (;;)
			{
				string text = textBox_0.Text;
				num = (short)328990722;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						num = (short)268205842;
						short num3 = num;
						num = (short)603750162;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_1E;
						}
						goto Block_2;
					}
					case 1:
						goto IL_E8;
					case 2:
						if (string.IsNullOrWhiteSpace(text))
						{
							num = (short)192348160;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_1E;
					}
					break;
					IL_1E:
					num = (short)1512308737;
					num2 = (int)((IntPtr)num);
				}
			}
			Block_2:
			num = (short)501088257;
			if (num == 0)
			{
			}
			num = (short)2131361792;
			num = (short)65863680;
			if (num == 0)
			{
			}
			MessageBoxEx.Show(Window.GetWindow(this), "Invalid Input: input can not be empty or white space.", "AFR", MessageBoxButton.OK, MessageBoxImage.Asterisk, -1.0, -1.0);
			return false;
			IL_E8:
			bool result;
			try
			{
				string text;
				double time = double.Parse(text);
				result = this.Update_TextBox_BindingSource_MarkerPosition(markerID, time);
			}
			catch
			{
				MessageBoxEx.Show(Window.GetWindow(this), "Invalid Input: please input a real value.", "AFR", MessageBoxButton.OK, MessageBoxImage.Asterisk, -1.0, -1.0);
				result = false;
			}
			return result;
		}

		// Token: 0x0600115A RID: 4442 RVA: 0x0012CF70 File Offset: 0x0012B170
		private bool Update_TextBox_BindingSource_MarkerPosition(int markerID, double time)
		{
			short num;
			try
			{
				bool result;
				for (;;)
				{
					IL_00:
					num = (short)1713176576;
					switch (num)
					{
					}
					for (;;)
					{
						double minTime = this.SelectedFixCharCfg.MeasuredStdImpedance.MinTime;
						double maxTime = this.SelectedFixCharCfg.MeasuredStdImpedance.MaxTime;
						num = (short)1738473480;
						int num2 = (int)((IntPtr)num);
						for (;;)
						{
							bool? isChecked;
							switch (num2)
							{
							case 0:
								goto IL_7E;
							case 1:
								if (time > maxTime)
								{
									num = (short)1132331008;
									num2 = (int)((IntPtr)num);
									continue;
								}
								this.xyLineChart.MovingMarker(markerID, time);
								isChecked = this.checkboxGatePosSetAll.IsChecked;
								num = (short)1727332358;
								num2 = (int)((IntPtr)num);
								continue;
							case 2:
								num = (short)1171390465;
								num2 = (int)((IntPtr)num);
								continue;
							case 3:
								goto IL_417;
							case 4:
							{
								AdvancedFixtureCharacterizationConfig selectedFixCharCfg = this.SelectedFixCharCfg;
								IEnumerator<AdvancedFixtureCharacterizationConfig> enumerator = this._fixCharCfgs.GetEnumerator();
								num = (short)1574436871;
								num2 = (int)((IntPtr)num);
								continue;
							}
							case 5:
								goto IL_2FC;
							case 6:
								goto IL_2DC;
							case 7:
							{
								AdvancedFixtureCharacterizationConfig selectedFixCharCfg;
								try
								{
									num = (short)1784676362;
									num2 = (int)((IntPtr)num);
									for (;;)
									{
										switch (num2)
										{
										case 0:
											goto IL_277;
										case 1:
										{
											double minTime2 = this.SelectedFixCharCfg.MeasuredStdImpedance.MinTime;
											double maxTime2 = this.SelectedFixCharCfg.MeasuredStdImpedance.MaxTime;
											num = (short)401145859;
											num2 = (int)((IntPtr)num);
											continue;
										}
										case 2:
											num = (short)902692869;
											num2 = (int)((IntPtr)num);
											continue;
										case 3:
										{
											double minTime2;
											if (time >= minTime2)
											{
												num = (short)75038724;
												num2 = (int)((IntPtr)num);
												continue;
											}
											goto IL_142;
										}
										case 4:
											num = (short)995098633;
											num2 = (int)((IntPtr)num);
											continue;
										case 5:
											goto IL_27C;
										case 6:
										{
											IEnumerator<AdvancedFixtureCharacterizationConfig> enumerator;
											if (!enumerator.MoveNext())
											{
												num = (short)1792344066;
												num2 = (int)((IntPtr)num);
												continue;
											}
											AdvancedFixtureCharacterizationConfig selectedFixCharCfg2 = enumerator.Current;
											this.SelectedFixCharCfg = selectedFixCharCfg2;
											num = (short)1163132935;
											num2 = (int)((IntPtr)num);
											continue;
										}
										case 7:
											if (this.SelectedFixCharCfg != selectedFixCharCfg)
											{
												num = (short)1044447233;
												num2 = (int)((IntPtr)num);
												continue;
											}
											break;
										case 8:
											goto IL_142;
										case 9:
										{
											double maxTime2;
											if (time > maxTime2)
											{
												num = (short)1420361736;
												num2 = (int)((IntPtr)num);
												continue;
											}
											this.xyLineChart.MovingMarker(markerID, time);
											num = (short)1030094859;
											num2 = (int)((IntPtr)num);
											continue;
										}
										}
										num = (short)1100939270;
										num2 = (int)((IntPtr)num);
										continue;
										IL_142:
										result = false;
										num = (short)653721600;
										num2 = (int)((IntPtr)num);
									}
									IL_277:
									return result;
									IL_27C:
									goto IL_3F8;
								}
								finally
								{
									num = (short)562102274;
									num2 = (int)((IntPtr)num);
									for (;;)
									{
										IEnumerator<AdvancedFixtureCharacterizationConfig> enumerator;
										switch (num2)
										{
										case 0:
											enumerator.Dispose();
											num = (short)1335427073;
											num2 = (int)((IntPtr)num);
											continue;
										case 1:
											goto IL_2DB;
										}
										if (enumerator == null)
										{
											break;
										}
										num = (short)1745682432;
										num2 = (int)((IntPtr)num);
									}
									IL_2DB:;
								}
								goto IL_2DC;
								IL_3F8:
								this.SelectedFixCharCfg = selectedFixCharCfg;
								num = (short)661716997;
								num2 = (int)((IntPtr)num);
								continue;
							}
							case 8:
							{
								num = (short)604078812;
								short num3 = num;
								num = (short)282690268;
								switch ((num3 == num) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_00;
								default:
									num = (short)1286668288;
									if (num == 0)
									{
									}
									if (time >= minTime)
									{
										num = (short)1837826050;
										num2 = (int)((IntPtr)num);
										continue;
									}
									goto IL_7E;
								}
								break;
							}
							case 9:
								goto IL_419;
							}
							break;
							IL_7E:
							MessageBoxEx.Show(Window.GetWindow(this), string.Format("Invalid Input: marker should be positioned between {0:F4}ns and {1:F4}ns.", minTime, maxTime), "AFR", MessageBoxButton.OK, MessageBoxImage.Asterisk, -1.0, -1.0);
							result = false;
							num = (short)1604190217;
							num2 = (int)((IntPtr)num);
							continue;
							IL_2DC:
							if (isChecked.Value)
							{
								num = (short)546177028;
								num2 = (int)((IntPtr)num);
								continue;
							}
							IL_2FC:
							num = (short)1136721923;
							num2 = (int)((IntPtr)num);
						}
					}
				}
				IL_417:
				goto IL_44B;
				IL_419:
				return result;
			}
			catch
			{
				MessageBoxEx.Show(Window.GetWindow(this), "Invalid Input: please input a real value.", "AFR", MessageBoxButton.OK, MessageBoxImage.Asterisk, -1.0, -1.0);
				return false;
			}
			IL_44B:
			num = (short)867172353;
			if (num == 0)
			{
			}
			num = (short)1102708736;
			return true;
		}

		// Token: 0x0600115B RID: 4443 RVA: 0x0012D41C File Offset: 0x0012B61C
		private void Update_TextBox_BindingTarget_MarkerPosition(TextBox textBox_0)
		{
			short num = (short)486576089;
			short num2 = num;
			num = (short)1749585881;
			switch (num2 == num)
			{
			default:
				num = (short)381747200;
				if (num == 0)
				{
				}
				num = (short)1001390080;
				num = (short)487915521;
				if (num == 0)
				{
				}
				textBox_0.GetBindingExpression(TextBox.TextProperty).UpdateTarget();
				return;
			}
		}

		// Token: 0x0600115C RID: 4444 RVA: 0x0012D498 File Offset: 0x0012B698
		private void TextBox_LostFocus_SetMarkerPositionGatingS11FixtureOn1PortStandard(object sender, RoutedEventArgs e)
		{
			short num = (short)1064901711;
			short num2 = num;
			num = (short)1501633615;
			switch (num2 == num)
			{
			default:
				num = (short)1054343169;
				if (num == 0)
				{
				}
				num = (short)1229062144;
				num = (short)2101805056;
				if (num == 0)
				{
				}
				this.Do_SetMarkerPositionGatingS11FixtureOn1PortStandard();
				return;
			}
		}

		// Token: 0x0600115D RID: 4445 RVA: 0x0012D508 File Offset: 0x0012B708
		private void TextBox_KeyDown_SetMarkerPositionGatingS11FixtureOn1PortStandard(object sender, KeyEventArgs e)
		{
			short num;
			if (e.Key != Key.Return)
			{
				num = (short)564814858;
				short num2 = num;
				num = (short)706503690;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					num = (short)1407844353;
					if (num == 0)
					{
					}
					num = (short)100794368;
					if (num == 0)
					{
					}
					return;
				}
			}
			num = (short)328400896;
			this.Do_SetMarkerPositionGatingS11FixtureOn1PortStandard();
		}

		// Token: 0x0600115E RID: 4446 RVA: 0x0012D584 File Offset: 0x0012B784
		private void Do_SetMarkerPositionGatingS11FixtureOn1PortStandard()
		{
			short num;
			for (;;)
			{
				int markerID = 3;
				TextBox textBox_ = this.textboxSetMarkerPositionGatingS11FixtureOn1PortStandard;
				num = (short)1225392130;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						this.Update_TextBox_BindingTarget_MarkerPosition(textBox_);
						num = (short)755040257;
						num2 = (int)((IntPtr)num);
						continue;
					case 1:
					{
						num = (short)1383006209;
						if (num == 0)
						{
						}
						num = (short)1821327239;
						short num3 = num;
						num = (short)1671905159;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_1C;
						}
						goto Block_1;
					}
					case 2:
						num = (short)1118044160;
						if (!this.Update_TextBox_BindingSource_MarkerPosition(markerID, textBox_))
						{
							goto IL_1C;
						}
						goto IL_CA;
					}
					break;
					IL_1C:
					num = (short)56295424;
					num2 = (int)((IntPtr)num);
				}
			}
			Block_1:
			num = (short)436666368;
			if (num == 0)
			{
			}
			IL_CA:
			this.Preview();
			this.xyLineChart.Redraw();
		}

		// Token: 0x0600115F RID: 4447 RVA: 0x0012D66C File Offset: 0x0012B86C
		private void ButtonClick_Reset_MarkerPositionGatingS11FixtureOn1PortStandard(object sender, RoutedEventArgs e)
		{
			short num = (short)1309358802;
			short num2 = num;
			num = (short)856505042;
			switch (num2 == num)
			{
			default:
				num = (short)1694564353;
				if (num == 0)
				{
				}
				num = (short)1620180992;
				num = (short)1211826176;
				if (num == 0)
				{
				}
				this.Update_TextBox_BindingSource_MarkerPosition(3, this.SelectedFixCharCfg.DefaultMarkerPositionGatingS11FixtureOn1PortStandard);
				this.Preview();
				this.xyLineChart.Redraw();
				return;
			}
		}

		// Token: 0x06001160 RID: 4448 RVA: 0x0012D6E4 File Offset: 0x0012B8E4
		private void TextBox_LostFocus_SetMarkerPositionSettingDesiredRoundtripFixtureLength(object sender, RoutedEventArgs e)
		{
			short num = (short)1082016340;
			short num2 = num;
			num = (short)1310343764;
			switch (num2 == num)
			{
			default:
				num = (short)45023232;
				if (num == 0)
				{
				}
				num = (short)760020992;
				num = (short)1541013505;
				if (num == 0)
				{
				}
				this.Do_SetMarkerPositionSettingDesiredRoundtripFixtureLength();
				return;
			}
		}

		// Token: 0x06001161 RID: 4449 RVA: 0x0012D754 File Offset: 0x0012B954
		private void TextBox_KeyDown_SetMarkerPositionSettingDesiredRoundtripFixtureLength(object sender, KeyEventArgs e)
		{
			short num;
			if (e.Key != Key.Return)
			{
				num = (short)1576030038;
				short num2 = num;
				num = (short)282808150;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					num = (short)496369665;
					if (num == 0)
					{
					}
					num = (short)1150746624;
					if (num == 0)
					{
					}
					return;
				}
			}
			num = (short)374669312;
			this.Do_SetMarkerPositionSettingDesiredRoundtripFixtureLength();
		}

		// Token: 0x06001162 RID: 4450 RVA: 0x0012D7D0 File Offset: 0x0012B9D0
		private void Do_SetMarkerPositionSettingDesiredRoundtripFixtureLength()
		{
			short num;
			for (;;)
			{
				int markerID = 4;
				TextBox textBox_ = this.textboxSetMarkerPositionSettingDesiredRoundtripFixtureLength;
				num = (short)1659830274;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						this.Update_TextBox_BindingTarget_MarkerPosition(textBox_);
						num = (short)1048969217;
						num2 = (int)((IntPtr)num);
						continue;
					case 1:
					{
						num = (short)655569902;
						short num3 = num;
						num = (short)1415853038;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_1C;
						}
						goto Block_1;
					}
					case 2:
						num = (short)1609170944;
						if (!this.Update_TextBox_BindingSource_MarkerPosition(markerID, textBox_))
						{
							goto IL_1C;
						}
						goto IL_CA;
					}
					break;
					IL_1C:
					num = (short)2080899072;
					num2 = (int)((IntPtr)num);
				}
			}
			Block_1:
			num = (short)745603072;
			if (num == 0)
			{
			}
			num = (short)470155265;
			if (num == 0)
			{
			}
			IL_CA:
			this.Preview();
			this.xyLineChart.Redraw();
		}

		// Token: 0x06001163 RID: 4451 RVA: 0x0012D8B8 File Offset: 0x0012BAB8
		private void ButtonClick_Reset_MarkerPositionSettingDesiredRoundtripFixtureLength(object sender, RoutedEventArgs e)
		{
			short num = (short)1405136143;
			short num2 = num;
			num = (short)1167502607;
			switch (num2 == num)
			{
			default:
				num = (short)254410753;
				if (num == 0)
				{
				}
				num = (short)1032716288;
				num = (short)1545666560;
				if (num == 0)
				{
				}
				this.Update_TextBox_BindingSource_MarkerPosition(4, this.SelectedFixCharCfg.DefaultMarkerPositionSettingDesiredFixtureLength);
				this.Preview();
				this.xyLineChart.Redraw();
				return;
			}
		}

		// Token: 0x06001164 RID: 4452 RVA: 0x0012D930 File Offset: 0x0012BB30
		private void TextBox_ImpedanceValue_LostFocus(object sender, RoutedEventArgs e)
		{
			short num = (short)1665925122;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				IL_A8:
				switch (num2)
				{
				case 0:
					num = (short)1950154753;
					if (num == 0)
					{
					}
					this.Update_TextBox_ImpedanceValue_BindingTarget();
					num = (short)55574528;
					num = (short)1514078209;
					num2 = (int)((IntPtr)num);
					continue;
				case 1:
					goto IL_BC;
				}
				while (!this.Update_TextBox_ImpedanceValue_BindingSource())
				{
					num = (short)709271578;
					short num3 = num;
					num = (short)1541644314;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					}
					num = (short)971964416;
					if (num == 0)
					{
					}
					num = (short)2049835008;
					num2 = (int)((IntPtr)num);
					goto IL_A8;
				}
				break;
			}
			IL_BC:
			this.Preview();
			this.xyLineChart.Redraw();
		}

		// Token: 0x06001165 RID: 4453 RVA: 0x0012DA0C File Offset: 0x0012BC0C
		private void TextBox_ImpedanceValue_KeyDown(object sender, KeyEventArgs e)
		{
			short num = (short)838336516;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (!this.Update_TextBox_ImpedanceValue_BindingSource())
					{
						num = (short)949026817;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_4E;
				case 1:
				{
					num = (short)1616535972;
					short num3 = num;
					num = (short)2146918820;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						return;
					default:
						num = (short)1835204608;
						if (num == 0)
						{
						}
						this.Update_TextBox_ImpedanceValue_BindingTarget();
						num = (short)1773142016;
						num = (short)269025281;
						if (num == 0)
						{
						}
						num = (short)1858273283;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				}
				case 2:
					return;
				case 3:
					goto IL_4E;
				case 5:
					num = (short)253100032;
					num2 = (int)((IntPtr)num);
					continue;
				}
				if (e.Key == Key.Return)
				{
					num = (short)1441857541;
					num2 = (int)((IntPtr)num);
					continue;
				}
				break;
				IL_4E:
				this.Preview();
				this.xyLineChart.Redraw();
				num = (short)358285314;
				num2 = (int)((IntPtr)num);
			}
		}

		// Token: 0x06001166 RID: 4454 RVA: 0x0012DB44 File Offset: 0x0012BD44
		private bool Update_TextBox_ImpedanceValue_BindingSource()
		{
			short num;
			for (;;)
			{
				string text = this.textBoxValue.Text;
				num = (short)915668994;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						num = (short)1869873153;
						if (num == 0)
						{
						}
						num = (short)26961400;
						short num3 = num;
						num = (short)1836738040;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_21;
						}
						goto Block_2;
					}
					case 1:
						goto IL_F0;
					case 2:
						if (string.IsNullOrWhiteSpace(text))
						{
							num = (short)691994624;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_21;
					}
					break;
					IL_21:
					num = (short)1773076481;
					num2 = (int)((IntPtr)num);
				}
			}
			Block_2:
			num = (short)1194786816;
			num = (short)62062592;
			if (num == 0)
			{
			}
			MessageBoxEx.Show(Window.GetWindow(this), "Invalid Impedance Value: input can not be empty or white space.", "AFR", MessageBoxButton.OK, MessageBoxImage.Asterisk, -1.0, -1.0);
			return false;
			IL_F0:
			bool result;
			try
			{
				string text;
				double impedance = double.Parse(text);
				result = this.Update_TextBox_ImpedanceValue_BindingSource(impedance);
			}
			catch
			{
				MessageBoxEx.Show(Window.GetWindow(this), "Invalid Impedance Value: please input a real value.", "AFR", MessageBoxButton.OK, MessageBoxImage.Asterisk, -1.0, -1.0);
				result = false;
			}
			return result;
		}

		// Token: 0x06001167 RID: 4455 RVA: 0x0012DC94 File Offset: 0x0012BE94
		private bool Update_TextBox_ImpedanceValue_BindingSource(double impedance)
		{
			bool result;
			try
			{
				this.textBoxValue.GetBindingExpression(TextBox.TextProperty).UpdateSource();
				return true;
			}
			catch
			{
				MessageBoxEx.Show(Window.GetWindow(this), "Invalid Impedance Value: please input a real value.", "AFR", MessageBoxButton.OK, MessageBoxImage.Asterisk, -1.0, -1.0);
				result = false;
			}
			short num = (short)352427304;
			short num2 = num;
			num = (short)940875048;
			switch ((num2 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				return true;
			default:
				num = (short)887881729;
				if (num == 0)
				{
				}
				num = (short)1937244160;
				num = (short)1036582912;
				if (num == 0)
				{
				}
				return result;
			}
		}

		// Token: 0x06001168 RID: 4456 RVA: 0x0012DD5C File Offset: 0x0012BF5C
		private void Update_TextBox_ImpedanceValue_BindingTarget()
		{
			short num = (short)1567717508;
			short num2 = num;
			num = (short)676886660;
			switch (num2 == num)
			{
			default:
				num = (short)68419584;
				if (num == 0)
				{
				}
				num = (short)1871970304;
				num = (short)1344798721;
				if (num == 0)
				{
				}
				this.textBoxValue.GetBindingExpression(TextBox.TextProperty).UpdateTarget();
				return;
			}
		}

		// Token: 0x06001169 RID: 4457 RVA: 0x0012DDDC File Offset: 0x0012BFDC
		private void Button_OK_Click(object sender, RoutedEventArgs e)
		{
			short num = (short)1799636358;
			short num2 = num;
			num = (short)14042502;
			switch (num2 == num)
			{
			default:
				num = (short)1899692033;
				if (num == 0)
				{
				}
				num = (short)986644480;
				num = (short)942866432;
				if (num == 0)
				{
				}
				this.SettingsBack2AFR();
				base.DialogResult = new bool?(true);
				base.Close();
				return;
			}
		}

		// Token: 0x0600116A RID: 4458 RVA: 0x0012DE60 File Offset: 0x0012C060
		private void Button_Help_Click(object sender, RoutedEventArgs e)
		{
			WizardWindow wizardWindow;
			short num;
			for (;;)
			{
				wizardWindow = (base.Owner as WizardWindow);
				num = (short)1828192261;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_134;
					case 1:
						if (this.theAFR.RunningMode == RunningModeOption.OnPNA)
						{
							num = (short)1133314048;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1440088066;
						num2 = (int)((IntPtr)num);
						continue;
					case 2:
						if (this.theAFR.RunningMode == RunningModeOption.OnPLTS)
						{
							num = (short)1929510912;
							num = (short)1918959619;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return;
					case 3:
					{
						num = (short)30636901;
						short num3 = num;
						num = (short)1980595045;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							return;
						default:
							num = (short)1445199872;
							if (num == 0)
							{
							}
							wizardWindow.Button_Help_Click(503);
							num = (short)932380676;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 4:
						goto IL_140;
					case 5:
						if (wizardWindow == null)
						{
							num = (short)1015152646;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1982726145;
						num2 = (int)((IntPtr)num);
						continue;
					case 6:
						return;
					}
					break;
				}
			}
			IL_134:
			wizardWindow.Button_Help_Click(427);
			return;
			IL_140:
			num = (short)127336449;
			if (num == 0)
			{
			}
		}

		// Token: 0x17000507 RID: 1287
		// (get) Token: 0x0600116B RID: 4459 RVA: 0x0012DFC0 File Offset: 0x0012C1C0
		// (set) Token: 0x0600116C RID: 4460 RVA: 0x0012E030 File Offset: 0x0012C230
		private int PreviewTraceID
		{
			[CompilerGenerated]
			get
			{
				short num = (short)475361476;
				short num2 = num;
				num = (short)1682337988;
				switch (num2 == num)
				{
				default:
					num = (short)20185089;
					if (num == 0)
					{
					}
					num = (short)8192000;
					num = (short)887750656;
					if (num == 0)
					{
					}
					return this.<PreviewTraceID>k__BackingField;
				}
			}
			[CompilerGenerated]
			set
			{
				short num = (short)788413706;
				short num2 = num;
				num = (short)1569930506;
				switch (num2 == num)
				{
				default:
					num = (short)361889793;
					if (num == 0)
					{
					}
					num = (short)625672192;
					num = (short)1915748352;
					if (num == 0)
					{
					}
					this.<PreviewTraceID>k__BackingField = value;
					return;
				}
			}
		}

		// Token: 0x0600116D RID: 4461 RVA: 0x0012E0A0 File Offset: 0x0012C2A0
		private void AddPreviewTrace(string trName, double[] xData, double[] yData)
		{
			short num = (short)1061680737;
			short num2 = num;
			num = (short)1277752929;
			switch (num2 == num)
			{
			default:
			{
				num = (short)1366556673;
				if (num == 0)
				{
				}
				num = (short)1674575872;
				num = (short)208666624;
				if (num == 0)
				{
				}
				Trace trace = new Trace(trName);
				trace.SetData(xData, yData);
				trace.Color = Colors.Red;
				this.xyLineChart.Add(trace);
				this.PreviewTraceID = trace.Id;
				return;
			}
			}
		}

		// Token: 0x0600116E RID: 4462 RVA: 0x0012E13C File Offset: 0x0012C33C
		private void RemovePreviewTrace()
		{
			short num = (short)1824587777;
			if (num == 0)
			{
			}
			if (this.PreviewTraceID <= 0)
			{
				num = (short)917281946;
				short num2 = num;
				num = (short)135175322;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					num = (short)684392448;
					if (num == 0)
					{
					}
					return;
				}
			}
			num = (short)1280770048;
			this.xyLineChart.RemoveTrace(this.PreviewTraceID);
			this.PreviewTraceID = 0;
		}

		// Token: 0x17000508 RID: 1288
		// (get) Token: 0x0600116F RID: 4463 RVA: 0x0012E1C8 File Offset: 0x0012C3C8
		// (set) Token: 0x06001170 RID: 4464 RVA: 0x0012E238 File Offset: 0x0012C438
		private bool PreviewON
		{
			[CompilerGenerated]
			get
			{
				short num = (short)1914863419;
				short num2 = num;
				num = (short)1938980667;
				switch (num2 == num)
				{
				default:
					num = (short)1734606849;
					if (num == 0)
					{
					}
					num = (short)1974796288;
					num = (short)578486272;
					if (num == 0)
					{
					}
					return this.<PreviewON>k__BackingField;
				}
			}
			[CompilerGenerated]
			set
			{
				short num = (short)2047123490;
				short num2 = num;
				num = (short)2115805218;
				switch (num2 == num)
				{
				default:
					num = (short)238551041;
					if (num == 0)
					{
					}
					num = (short)1518403584;
					num = (short)2040397824;
					if (num == 0)
					{
					}
					this.<PreviewON>k__BackingField = value;
					return;
				}
			}
		}

		// Token: 0x06001171 RID: 4465 RVA: 0x0012E2A8 File Offset: 0x0012C4A8
		private void ToggleButton_Preview_Checked(object sender, RoutedEventArgs e)
		{
			short num = (short)1027145729;
			if (num == 0)
			{
			}
			num = (short)3396571;
			short num2 = num;
			num = (short)59495387;
			switch (num2 == num)
			{
			default:
				num = (short)1909784576;
				num = (short)922484736;
				if (num == 0)
				{
				}
				this.PreviewON = true;
				this.Preview();
				this.xyLineChart.Redraw();
				return;
			}
		}

		// Token: 0x06001172 RID: 4466 RVA: 0x0012E32C File Offset: 0x0012C52C
		private void ToggleButton_Preview_Unchecked(object sender, RoutedEventArgs e)
		{
			short num = (short)620055985;
			short num2 = num;
			num = (short)1448103345;
			switch (num2 == num)
			{
			default:
				num = (short)1790509057;
				if (num == 0)
				{
				}
				num = (short)1152974848;
				num = (short)2088435712;
				if (num == 0)
				{
				}
				this.PreviewON = false;
				this.RemovePreviewTrace();
				this.xyLineChart.Redraw();
				return;
			}
		}

		// Token: 0x06001173 RID: 4467 RVA: 0x0012E3B0 File Offset: 0x0012C5B0
		private void Preview()
		{
			short num = (short)1085931520;
			switch (num)
			{
			}
			for (;;)
			{
				num = (short)1413611521;
				if (num != 0)
				{
				}
				this.RemovePreviewTrace();
				num = (short)1518010370;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						return;
					case 1:
						goto IL_6E;
					case 2:
						if (!this.PreviewON)
						{
							num = (short)106692608;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)341377025;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				}
			}
			return;
			IL_6E:
			num = (short)1992884224;
			try
			{
				for (;;)
				{
					base.Cursor = Cursors.Wait;
					this.SettingsBack2AFR();
					this.theAFR.Worker.Characterize();
					FixtureNames fixtureName = this.SelectedFixCharCfg.CalculatedParentFixtureChars.FixtureName;
					PortsOutputInputSignalModes signalMode = this.SelectedFixCharCfg.SignalMode;
					ImpedanceProfile[] impedanceProfileOfExtractedFixture = this.SelectedFixCharCfg.CalculatedParentFixtureChars.GetImpedanceProfileOfExtractedFixture(false);
					int num3 = 0;
					num = (short)1388118027;
					int num2 = (int)((IntPtr)num);
					for (;;)
					{
						ImpedanceProfile impedanceProfile;
						switch (num2)
						{
						case 0:
						{
							num = (short)977168902;
							short num4 = num;
							num = (short)1614244358;
							switch ((num4 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_173;
							default:
								num = (short)958332928;
								if (num == 0)
								{
								}
								num = (short)539033608;
								num2 = (int)((IntPtr)num);
								continue;
							}
							break;
						}
						case 1:
							impedanceProfile.IsOneWayData = true;
							num = (short)328007685;
							num2 = (int)((IntPtr)num);
							continue;
						case 2:
							goto IL_173;
						case 3:
						case 10:
							num = (short)886636550;
							num2 = (int)((IntPtr)num);
							continue;
						case 4:
							if (num3 >= impedanceProfileOfExtractedFixture.Length)
							{
								num = (short)351404035;
								num2 = (int)((IntPtr)num);
								continue;
							}
							impedanceProfile = impedanceProfileOfExtractedFixture[num3];
							num = (short)5177351;
							num2 = (int)((IntPtr)num);
							continue;
						case 5:
							goto IL_B5;
						case 6:
							goto IL_275;
						case 7:
							if (impedanceProfile.NameOfFixture == fixtureName)
							{
								num = (short)1016135680;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_116;
						case 8:
							if (impedanceProfile.SignalMode == signalMode)
							{
								num = (short)307494914;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_116;
						case 9:
							if (this._showOneWay)
							{
								num = (short)1500250113;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_B5;
						case 11:
						case 12:
							num = (short)1516240900;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
						IL_B5:
						string trName = string.Format("{0} of {1}", impedanceProfile.NameOfParameter, impedanceProfile.NameOfFixture);
						this.AddPreviewTrace(trName, impedanceProfile.XData, impedanceProfile.YData);
						num = (short)2075721738;
						num2 = (int)((IntPtr)num);
						continue;
						IL_116:
						num3++;
						num = (short)1993605132;
						num2 = (int)((IntPtr)num);
						continue;
						IL_173:
						num = (short)861143049;
						num2 = (int)((IntPtr)num);
					}
				}
				IL_275:;
			}
			catch (Exception ex)
			{
				MessageBoxEx.Show(Window.GetWindow(this), ex.Message, "", MessageBoxButton.OK, MessageBoxImage.Asterisk, -1.0, -1.0);
			}
			finally
			{
				base.Cursor = Cursors.Arrow;
			}
		}

		// Token: 0x06001174 RID: 4468 RVA: 0x0012E6A8 File Offset: 0x0012C8A8
		private void SetChartInitialScale(double[] xData, double[] yData)
		{
			XYScale xyscale;
			double ymin;
			double ymax;
			for (;;)
			{
				IL_00:
				short num = (short)2073624576;
				switch (num)
				{
				}
				for (;;)
				{
					xyscale = new XYScale();
					num = (short)1288962061;
					int num2 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num2)
						{
						case 0:
						case 4:
						case 7:
							goto IL_3B1;
						case 1:
						{
							double systemZ;
							double num3 = systemZ * 2.0;
							ymin = 0.0;
							ymax = Math.Abs(num3 * 2.0);
							num = (short)531693572;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 2:
							goto IL_390;
						case 3:
							if (this.SelectedFixCharCfg.IsTDD)
							{
								num = (short)790036481;
								num2 = (int)((IntPtr)num);
								continue;
							}
							num = (short)2134376453;
							num2 = (int)((IntPtr)num);
							continue;
						case 5:
						{
							if (this.SelectedFixCharCfg.IsTCC)
							{
								num = (short)1887698950;
								num2 = (int)((IntPtr)num);
								continue;
							}
							double num3;
							ymin = num3 * 0.5;
							ymax = num3 * 1.5;
							num = (short)636485639;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 6:
						{
							double systemZ;
							double num3 = systemZ / 2.0;
							ymin = 0.0;
							ymax = Math.Abs(num3 * 2.0);
							num = (short)172490752;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 8:
						case 14:
							this.xyLineChart.SetDefaultScale(xyscale);
							num = (short)537919499;
							num2 = (int)((IntPtr)num);
							continue;
						case 9:
							xyscale.XUnit = "ns";
							xyscale.YUnit = "U";
							xyscale.XMin = xData[0];
							xyscale.XMax = xData[xData.Length - 1];
							xyscale.YMin = -2.0;
							xyscale.YMax = 2.0;
							num = (short)1273692168;
							num2 = (int)((IntPtr)num);
							continue;
						case 10:
						{
							num = (short)2120089600;
							if (this.theAFR.UseStd2XThru)
							{
								num = (short)767623180;
								num2 = (int)((IntPtr)num);
								continue;
							}
							num = (short)1233833824;
							short num4 = num;
							num = (short)1972555616;
							switch ((num4 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_00;
							default:
							{
								num = (short)1733099520;
								if (num == 0)
								{
								}
								double systemZ = this.theAFR.SystemZ0;
								double num3 = systemZ;
								ymin = 25.0;
								ymax = 75.0;
								num = (short)255393795;
								num2 = (int)((IntPtr)num);
								continue;
							}
							}
							break;
						}
						case 11:
							if (this.theAFR.IsBandLimitedDevice)
							{
								num = (short)1079967746;
								num2 = (int)((IntPtr)num);
								continue;
							}
							this.xyLineChart.SetXYUnits("ns", "Ohm");
							num = (short)1910374410;
							num2 = (int)((IntPtr)num);
							continue;
						case 12:
							goto IL_3CD;
						case 13:
							num = (short)548143105;
							if (num == 0)
							{
							}
							if (this.theAFR.IsBandLimitedDevice)
							{
								num = (short)37814281;
								num2 = (int)((IntPtr)num);
								continue;
							}
							xyscale.XUnit = "ns";
							xyscale.YUnit = "Ohm";
							xyscale.XMin = xData[0];
							xyscale.XMax = xData[xData.Length - 1];
							xyscale.YMin = -500.0;
							xyscale.YMax = 500.0;
							num = (short)2116354062;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
				}
			}
			IL_390:
			this.xyLineChart.SetXYUnits("ns", "U");
			this.xyLineChart.AutoScale();
			return;
			IL_3B1:
			xyscale.YMin = ymin;
			xyscale.YMax = ymax;
			this.xyLineChart.SetDrawingScale(xyscale);
			return;
			IL_3CD:
			this.xyLineChart.AutoScale();
		}

		// Token: 0x04000853 RID: 2131
		private readonly bool _showOneWay = true;

		// Token: 0x04000854 RID: 2132
		private readonly int _markerDigits = 4;

		// Token: 0x04000855 RID: 2133
		private readonly AutoFixtureRemoval theAFR;

		// Token: 0x04000856 RID: 2134
		private static WndMeasureImpedance wndThis;

		// Token: 0x04000858 RID: 2136
		private readonly ObservableCollection<AdvancedFixtureCharacterizationConfig> _fixCharCfgs = new ObservableCollection<AdvancedFixtureCharacterizationConfig>();

		// Token: 0x0400085D RID: 2141
		private const int _markerIdOfPortZ = 2;

		// Token: 0x0400085E RID: 2142
		private const int _markerIdOfGate = 3;

		// Token: 0x0400085F RID: 2143
		private const int _markerIdOfFixtureLen = 4;

		// Token: 0x020000FF RID: 255
		private enum EditModes
		{
			// Token: 0x04000878 RID: 2168
			Impedance,
			// Token: 0x04000879 RID: 2169
			Gate,
			// Token: 0x0400087A RID: 2170
			FixtureLength
		}
	}
}
