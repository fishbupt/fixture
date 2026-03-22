using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Windows.Input;

namespace AFR.UI
{
	// Token: 0x020000C4 RID: 196
	[ComVisible(false)]
	public class DelegateCommand : ICommand
	{
		// Token: 0x06000CFD RID: 3325 RVA: 0x000D0FF4 File Offset: 0x000CF1F4
		[DebuggerStepThrough]
		public bool CanExecute(object parameter)
		{
			short num = (short)99090432;
			if (this._canExecute != null)
			{
				num = (short)2020722457;
				short num2 = num;
				num = (short)465291033;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					num = (short)689504257;
					if (num == 0)
					{
					}
					num = (short)58195968;
					if (num == 0)
					{
					}
					break;
				}
				return this._canExecute(parameter);
			}
			return true;
		}

		// Token: 0x14000014 RID: 20
		// (add) Token: 0x06000CFE RID: 3326 RVA: 0x000D1074 File Offset: 0x000CF274
		// (remove) Token: 0x06000CFF RID: 3327 RVA: 0x000D10E4 File Offset: 0x000CF2E4
		public event EventHandler CanExecuteChanged
		{
			add
			{
				short num = (short)1894477028;
				short num2 = num;
				num = (short)1043557604;
				switch (num2 == num)
				{
				default:
					num = (short)2066939904;
					num = (short)805699585;
					if (num == 0)
					{
					}
					num = (short)485752832;
					if (num == 0)
					{
					}
					CommandManager.RequerySuggested += value;
					return;
				}
			}
			remove
			{
				short num = (short)29622273;
				if (num == 0)
				{
				}
				num = (short)2142066637;
				short num2 = num;
				num = (short)2044155853;
				switch (num2 == num)
				{
				default:
					num = (short)451084288;
					break;
				case true:
					break;
				}
				num = (short)1113718784;
				if (num == 0)
				{
				}
				CommandManager.RequerySuggested -= value;
			}
		}

		// Token: 0x06000D00 RID: 3328 RVA: 0x000D1154 File Offset: 0x000CF354
		public void Execute(object parameter)
		{
			short num = (short)810691059;
			short num2 = num;
			num = (short)1013852659;
			switch (num2 == num)
			{
			default:
				num = (short)1916731392;
				num = (short)615579649;
				if (num == 0)
				{
				}
				num = (short)1765408768;
				if (num == 0)
				{
				}
				this._execute(parameter);
				return;
			}
		}

		// Token: 0x06000D01 RID: 3329 RVA: 0x00002631 File Offset: 0x00000831
		public DelegateCommand(Action<object> execute) : this(execute, null)
		{
		}

		// Token: 0x06000D02 RID: 3330 RVA: 0x0000263B File Offset: 0x0000083B
		public DelegateCommand(Action<object> execute, Predicate<object> canExecute)
		{
			if (execute == null)
			{
				throw new ArgumentNullException("DelegateCommand argument can not be null!");
			}
			this._execute = execute;
			this._canExecute = canExecute;
		}

		// Token: 0x040004AB RID: 1195
		private readonly Action<object> _execute;

		// Token: 0x040004AC RID: 1196
		private readonly Predicate<object> _canExecute;
	}
}
