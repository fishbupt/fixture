using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.ConstrainedExecution;
using System.Security;
using System.Threading;

// Token: 0x020000BE RID: 190
internal class cd : Stack
{
	// Token: 0x06000444 RID: 1092 RVA: 0x0001B138 File Offset: 0x0001A538
	[SecuritySafeCritical]
	internal void a(EventHandler eventHandler_0)
	{
		bool flag = false;
		RuntimeHelpers.PrepareConstrainedRegions();
		try
		{
			RuntimeHelpers.PrepareConstrainedRegions();
			Monitor.Enter(cd.a, ref flag);
			RuntimeHelpers.PrepareDelegate(eventHandler_0);
			this.Push(eventHandler_0);
		}
		finally
		{
			if (flag)
			{
				Monitor.Exit(cd.a);
			}
		}
	}

	// Token: 0x06000446 RID: 1094 RVA: 0x0001B74C File Offset: 0x0001AB4C
	[SecuritySafeCritical]
	private cd()
	{
		EventHandler value = new EventHandler(this.a);
		AppDomain.CurrentDomain.DomainUnload += value;
		AppDomain.CurrentDomain.ProcessExit += value;
	}

	// Token: 0x06000447 RID: 1095 RVA: 0x0001B198 File Offset: 0x0001A598
	[SecurityCritical]
	[PrePrepareMethod]
	private void a(object sender, EventArgs e)
	{
		bool flag = false;
		RuntimeHelpers.PrepareConstrainedRegions();
		try
		{
			RuntimeHelpers.PrepareConstrainedRegions();
			Monitor.Enter(cd.a, ref flag);
			using (IEnumerator enumerator = this.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					((EventHandler)enumerator.Current)(sender, e);
				}
			}
		}
		finally
		{
			if (flag)
			{
				Monitor.Exit(cd.a);
			}
		}
	}

	// Token: 0x0400024A RID: 586
	private static object a = new object();

	// Token: 0x0400024B RID: 587
	internal static cd b = new cd();
}
