using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Threading;

namespace AFR.UI
{
	// Token: 0x0200010B RID: 267
	[ComVisible(false)]
	public partial class WndWaitWorkDone : Window
	{
		// Token: 0x060011E4 RID: 4580 RVA: 0x001389EC File Offset: 0x00136BEC
		public WndWaitWorkDone(Window pwnd, Func<string> getTitle, Func<string> getDesc, Action<object> action, object state)
		{
			this.InitializeComponent();
			base.Owner = pwnd;
			base.Left = pwnd.Left + 12.0;
			base.Top = pwnd.Top + 32.0;
			this.GetJobTitle = getTitle;
			this.GetJobDescription = getDesc;
			this.JobAction = action;
			this.JobState = state;
		}

		// Token: 0x1700051A RID: 1306
		// (get) Token: 0x060011E5 RID: 4581 RVA: 0x00138A58 File Offset: 0x00136C58
		// (set) Token: 0x060011E6 RID: 4582 RVA: 0x00138AC8 File Offset: 0x00136CC8
		private Func<string> GetJobTitle
		{
			[CompilerGenerated]
			get
			{
				short num = (short)352464028;
				short num2 = num;
				num = (short)989736092;
				switch (num2 == num)
				{
				default:
					num = (short)385286144;
					if (num == 0)
					{
					}
					num = (short)1346830337;
					if (num == 0)
					{
					}
					num = (short)1918435328;
					return this.<GetJobTitle>k__BackingField;
				}
			}
			[CompilerGenerated]
			set
			{
				short num = (short)1808618970;
				short num2 = num;
				num = (short)367482330;
				switch (num2 == num)
				{
				default:
					num = (short)864288769;
					if (num == 0)
					{
					}
					num = (short)931921920;
					if (num == 0)
					{
					}
					num = (short)1607204864;
					this.<GetJobTitle>k__BackingField = value;
					return;
				}
			}
		}

		// Token: 0x1700051B RID: 1307
		// (get) Token: 0x060011E7 RID: 4583 RVA: 0x00138B38 File Offset: 0x00136D38
		// (set) Token: 0x060011E8 RID: 4584 RVA: 0x00138BA8 File Offset: 0x00136DA8
		private Func<string> GetJobDescription
		{
			[CompilerGenerated]
			get
			{
				short num = (short)1949892609;
				if (num == 0)
				{
				}
				num = (short)555813991;
				short num2 = num;
				num = (short)1554254951;
				switch (num2 == num)
				{
				default:
					num = (short)1682636800;
					if (num == 0)
					{
					}
					num = (short)1679294464;
					return this.<GetJobDescription>k__BackingField;
				}
			}
			[CompilerGenerated]
			set
			{
				short num = (short)867350265;
				short num2 = num;
				num = (short)1577826041;
				switch (num2 == num)
				{
				default:
					num = (short)1454178305;
					if (num == 0)
					{
					}
					num = (short)1861287936;
					if (num == 0)
					{
					}
					num = (short)1566703616;
					this.<GetJobDescription>k__BackingField = value;
					return;
				}
			}
		}

		// Token: 0x1700051C RID: 1308
		// (get) Token: 0x060011E9 RID: 4585 RVA: 0x00138C18 File Offset: 0x00136E18
		// (set) Token: 0x060011EA RID: 4586 RVA: 0x00138C88 File Offset: 0x00136E88
		private Action<object> JobAction
		{
			[CompilerGenerated]
			get
			{
				short num = (short)1347317215;
				short num2 = num;
				num = (short)511471071;
				switch (num2 == num)
				{
				default:
					num = (short)470417409;
					if (num == 0)
					{
					}
					num = (short)1967390720;
					if (num == 0)
					{
					}
					num = (short)1932853248;
					return this.<JobAction>k__BackingField;
				}
			}
			[CompilerGenerated]
			set
			{
				short num = (short)1775957825;
				short num2 = num;
				num = (short)445314881;
				switch (num2 == num)
				{
				default:
					num = (short)904855553;
					if (num == 0)
					{
					}
					num = (short)1314717696;
					if (num == 0)
					{
					}
					num = (short)30081024;
					this.<JobAction>k__BackingField = value;
					return;
				}
			}
		}

		// Token: 0x1700051D RID: 1309
		// (get) Token: 0x060011EB RID: 4587 RVA: 0x00138CF8 File Offset: 0x00136EF8
		// (set) Token: 0x060011EC RID: 4588 RVA: 0x00138D68 File Offset: 0x00136F68
		private object JobState
		{
			[CompilerGenerated]
			get
			{
				short num = (short)318445136;
				short num2 = num;
				num = (short)452662864;
				switch (num2 == num)
				{
				default:
					num = (short)24707073;
					if (num == 0)
					{
					}
					num = (short)564068352;
					if (num == 0)
					{
					}
					num = (short)148963328;
					return this.<JobState>k__BackingField;
				}
			}
			[CompilerGenerated]
			set
			{
				short num = (short)613680587;
				short num2 = num;
				num = (short)1612776907;
				switch (num2 == num)
				{
				default:
					num = (short)410255361;
					if (num == 0)
					{
					}
					num = (short)797310976;
					if (num == 0)
					{
					}
					num = (short)1558446080;
					this.<JobState>k__BackingField = value;
					return;
				}
			}
		}

		// Token: 0x060011ED RID: 4589 RVA: 0x00138DD8 File Offset: 0x00136FD8
		private void Window_Loaded(object sender, RoutedEventArgs e)
		{
			short num = (short)1927571125;
			short num2 = num;
			num = (short)646014645;
			switch (num2 == num)
			{
			default:
				num = (short)1042939904;
				if (num == 0)
				{
				}
				num = (short)1772421121;
				if (num == 0)
				{
				}
				num = (short)2070544384;
				base.Title = this.GetJobTitle();
				this.textblockJobDescription.Text = this.GetJobDescription();
				base.Dispatcher.BeginInvoke(DispatcherPriority.Normal, new Action(this.worker_thread_start));
				return;
			}
		}

		// Token: 0x060011EE RID: 4590 RVA: 0x00138E84 File Offset: 0x00137084
		private void timer_update_gui(object object_0)
		{
			short num = (short)510722055;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					this._timerUpdateGUI.Change(5000, -1);
					num = (short)1519255553;
					if (num == 0)
					{
					}
					num = (short)1408303108;
					num2 = (int)((IntPtr)num);
					continue;
				case 1:
					goto IL_68;
				case 2:
				{
					num = (short)1791106362;
					short num3 = num;
					num = (short)968039738;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_1E;
					}
					goto Block_3;
				}
				case 3:
					base.Dispatcher.BeginInvoke(DispatcherPriority.Normal, new Action(delegate()
					{
						short num4 = (short)1446864491;
						short num5 = num4;
						num4 = (short)62219883;
						switch (num5 == num4)
						{
						default:
						{
							num4 = (short)758054912;
							if (num4 == 0)
							{
							}
							num4 = (short)1569849345;
							if (num4 == 0)
							{
							}
							num4 = (short)862322688;
							TimeSpan timeSpan = DateTime.Now - this._timeStart;
							this.textblockTimeElapsed.Text = timeSpan.ToString("hh\\:mm\\:ss");
							return;
						}
						}
					}));
					num = (short)175570945;
					num2 = (int)((IntPtr)num);
					continue;
				case 4:
					return;
				case 5:
					if (this._timerUpdateGUI != null)
					{
						num = (short)717881344;
						num2 = (int)((IntPtr)num);
						continue;
					}
					return;
				case 6:
					if (base.IsInitialized)
					{
						num = (short)1791950851;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_68;
				case 7:
					goto IL_16;
				default:
					goto IL_16;
				}
				IL_1E:
				num = (short)2073559042;
				num2 = (int)((IntPtr)num);
				continue;
				IL_16:
				if (this._threadDone)
				{
					goto IL_1E;
				}
				num = (short)1251278854;
				num2 = (int)((IntPtr)num);
				continue;
				IL_68:
				num = (short)1119813637;
				num2 = (int)((IntPtr)num);
			}
			Block_3:
			num = (short)262471680;
			if (num == 0)
			{
			}
			num = (short)202113024;
		}

		// Token: 0x060011EF RID: 4591 RVA: 0x0013900C File Offset: 0x0013720C
		private void worker_thread_start()
		{
			short num;
			try
			{
				num = (short)1487329356;
				short num2 = num;
				num = (short)236050508;
				switch (num2 == num)
				{
				default:
					num = (short)481886208;
					if (num == 0)
					{
					}
					this._threadDone = false;
					new Thread(delegate(object object_0)
					{
						short num3;
						try
						{
							num3 = (short)1204060543;
							short num4 = num3;
							num3 = (short)1053327743;
							switch (num4 == num3)
							{
							default:
								num3 = (short)766443520;
								if (num3 == 0)
								{
								}
								this.JobAction(object_0);
								base.Dispatcher.BeginInvoke(DispatcherPriority.Normal, new Action(this.worker_thread_done));
								break;
							}
						}
						catch (Exception arg)
						{
							base.Dispatcher.BeginInvoke(DispatcherPriority.Normal, new Action<Exception>(this.worker_thread_abort), arg);
						}
						num3 = (short)937492481;
						if (num3 == 0)
						{
						}
						num3 = (short)1584791552;
					})
					{
						Priority = ThreadPriority.BelowNormal
					}.Start(this.JobState);
					this._timeStart = DateTime.Now;
					this._timerUpdateGUI = new Timer(new TimerCallback(this.timer_update_gui), null, 5000, -1);
					break;
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
				this._threadDone = true;
			}
			num = (short)475398145;
			if (num == 0)
			{
			}
			num = (short)1401356288;
		}

		// Token: 0x060011F0 RID: 4592 RVA: 0x001390F0 File Offset: 0x001372F0
		private void worker_thread_abort(Exception exception_0)
		{
			short num = (short)944308225;
			if (num != 0)
			{
			}
			for (;;)
			{
				this._threadDone = true;
				num = (short)2086273029;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_13C;
					case 1:
						goto IL_40;
					case 2:
						if (base.IsInitialized)
						{
							num = (short)751370244;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_13C;
					case 3:
						this._timerUpdateGUI.Dispose();
						this._timerUpdateGUI = null;
						num = (short)141885441;
						num2 = (int)((IntPtr)num);
						continue;
					case 4:
					{
						num = (short)1258495825;
						short num3 = num;
						num = (short)1582767953;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							num = (short)502726656;
							if (num == 0)
							{
							}
							MessageBox.Show(this, exception_0.Message, this.GetJobTitle(), MessageBoxButton.OK, MessageBoxImage.Asterisk);
							num = (short)760872960;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 5:
						num = (short)245039104;
						if (this._timerUpdateGUI != null)
						{
							num = (short)1116864515;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_40;
					}
					break;
					IL_40:
					num = (short)1352400898;
					num2 = (int)((IntPtr)num);
				}
			}
			IL_13C:
			base.DialogResult = new bool?(false);
			base.Close();
		}

		// Token: 0x060011F1 RID: 4593 RVA: 0x0013924C File Offset: 0x0013744C
		private void worker_thread_done()
		{
			for (;;)
			{
				short num = (short)1035206656;
				num = (short)1990328321;
				if (num != 0)
				{
				}
				this._threadDone = true;
				num = (short)1141899266;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_DA;
					case 1:
					{
						num = (short)1187955630;
						short num3 = num;
						num = (short)1510196142;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							num = (short)1263796224;
							if (num == 0)
							{
							}
							break;
						}
						this._timerUpdateGUI.Dispose();
						this._timerUpdateGUI = null;
						num = (short)459472896;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 2:
						if (this._timerUpdateGUI != null)
						{
							num = (short)25559041;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_DA;
					}
					break;
				}
			}
			IL_DA:
			base.DialogResult = new bool?(true);
			base.Close();
		}

		// Token: 0x060011F2 RID: 4594 RVA: 0x00139348 File Offset: 0x00137548
		protected override void OnClosing(CancelEventArgs cancelEventArgs_0)
		{
			short num = (short)2081161218;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					return;
				case 1:
					for (;;)
					{
						num = (short)1850989691;
						short num3 = num;
						num = (short)1538186363;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							goto IL_6E;
						}
					}
					IL_6E:
					num = (short)1631846401;
					if (num == 0)
					{
					}
					num = (short)1938227200;
					if (num == 0)
					{
					}
					cancelEventArgs_0.Cancel = true;
					num = (short)1452474368;
					num2 = (int)((IntPtr)num);
					continue;
				case 2:
					num = (short)1578500096;
					break;
				}
				if (this._threadDone)
				{
					break;
				}
				num = (short)785645569;
				num2 = (int)((IntPtr)num);
			}
		}

		// Token: 0x040008BE RID: 2238
		private DateTime _timeStart;

		// Token: 0x040008BF RID: 2239
		private Timer _timerUpdateGUI;

		// Token: 0x040008C0 RID: 2240
		private bool _threadDone;
	}
}
