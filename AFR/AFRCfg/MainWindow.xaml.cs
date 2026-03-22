using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using AFR;

namespace AFRCfg
{
	// Token: 0x02000016 RID: 22
	public partial class MainWindow : Window
	{
		// Token: 0x0600014D RID: 333 RVA: 0x00027BC8 File Offset: 0x00025DC8
		public MainWindow(bool runningOnPNA = false)
		{
			this.InitializeComponent();
			try
			{
				string arg = runningOnPNA ? Assembly.GetExecutingAssembly().GetName().Version.ToString() : UserSettings.AFRVersion;
				base.Title = string.Format("AFR Configuration (AFR {0})", arg);
			}
			catch
			{
			}
		}
	}
}
