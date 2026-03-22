using System;
using System.Numerics;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;

namespace AFR
{
	// Token: 0x0200005B RID: 91
	public class FineTuner : IDisposable
	{
		// Token: 0x0600041B RID: 1051 RVA: 0x000143C0 File Offset: 0x000137C0
		public unsafe FineTuner()
		{
			bk* ptr = <Module>.a(1368UL);
			bk* ptr2;
			try
			{
				ptr2 = ((ptr == null) ? null : <Module>.b(ptr));
			}
			catch
			{
				<Module>.a((void*)ptr, 1368UL);
				throw;
			}
			this.a = ptr2;
			GC.KeepAlive(this);
		}

		// Token: 0x0600041C RID: 1052 RVA: 0x00015FB4 File Offset: 0x000153B4
		private void b()
		{
			this.a();
		}

		// Token: 0x0600041D RID: 1053 RVA: 0x00014468 File Offset: 0x00013868
		private unsafe void a()
		{
			bk* ptr = this.a;
			if (ptr != null)
			{
				<Module>.a(ptr, 1U);
			}
			GC.KeepAlive(this);
		}

		// Token: 0x0600041E RID: 1054 RVA: 0x00012858 File Offset: 0x00011C58
		public void a(int int_0, int int_1)
		{
			<Module>.a(this.a, int_0, int_1);
			GC.KeepAlive(this);
		}

		// Token: 0x0600041F RID: 1055 RVA: 0x00016694 File Offset: 0x00015A94
		public void a(Complex[][] complex_0, Complex[][] complex_1, double[] double_0, [MarshalAs(UnmanagedType.U1)] bool bool_0, [MarshalAs(UnmanagedType.U1)] bool bool_1, [MarshalAs(UnmanagedType.U1)] bool bool_2, [MarshalAs(UnmanagedType.U1)] bool bool_3, [MarshalAs(UnmanagedType.U1)] bool bool_4)
		{
			<Module>.a(this.a, complex_0, complex_1, double_0, bool_0, bool_1, bool_2, bool_3, bool_4);
			GC.KeepAlive(this);
		}

		// Token: 0x06000420 RID: 1056 RVA: 0x00015FC8 File Offset: 0x000153C8
		[HandleProcessCorruptedStateExceptions]
		protected virtual void a([MarshalAs(UnmanagedType.U1)] bool bool_0)
		{
			if (bool_0)
			{
				this.b();
			}
			else
			{
				try
				{
					this.a();
				}
				finally
				{
					base.Finalize();
				}
			}
		}

		// Token: 0x06000421 RID: 1057 RVA: 0x000166C0 File Offset: 0x00015AC0
		public sealed void Dispose()
		{
			this.a(true);
			GC.SuppressFinalize(this);
			GC.KeepAlive(this);
		}

		// Token: 0x06000422 RID: 1058 RVA: 0x0001600C File Offset: 0x0001540C
		protected override void Finalize()
		{
			this.a(false);
		}

		// Token: 0x040001F0 RID: 496
		private unsafe bk* a;
	}
}
