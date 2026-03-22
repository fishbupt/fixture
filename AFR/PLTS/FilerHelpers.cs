using System;
using System.IO;

namespace PLTS
{
	// Token: 0x02000014 RID: 20
	public class FilerHelpers
	{
		// Token: 0x06000148 RID: 328 RVA: 0x00027034 File Offset: 0x00025234
		public static void SetNonReadonlyFileAttribute(string fpath)
		{
			short num;
			try
			{
				num = (short)810549250;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_12B;
					case 1:
						goto IL_12D;
					case 3:
						goto IL_12F;
					case 4:
						num = (short)184156160;
						num2 = (int)((IntPtr)num);
						continue;
					case 5:
						num = (short)2036072449;
						num2 = (int)((IntPtr)num);
						continue;
					case 6:
					{
						FileAttributes attributes;
						if ((attributes & FileAttributes.ReadOnly) != FileAttributes.ReadOnly)
						{
							num = (short)1438253061;
							num2 = (int)((IntPtr)num);
							continue;
						}
						File.SetAttributes(fpath, attributes & ~FileAttributes.ReadOnly);
						num = (short)1225654275;
						num2 = (int)((IntPtr)num);
						continue;
					}
					}
					if (!File.Exists(fpath))
					{
						num = (short)1730674692;
						num2 = (int)((IntPtr)num);
					}
					else
					{
						FileAttributes attributes = File.GetAttributes(fpath);
						num = (short)109751521;
						short num3 = num;
						num = (short)1869524193;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							num = (short)2055602177;
							if (num == 0)
							{
							}
							num = (short)1529741312;
							if (num == 0)
							{
							}
							num = (short)1393426438;
							num2 = (int)((IntPtr)num);
							break;
						}
					}
				}
				IL_12B:
				IL_12D:
				IL_12F:;
			}
			catch (Exception ex)
			{
				throw new Exception(string.Format("Failed to set non-readonly attribute to file {0}: {1}", fpath, ex.Message));
			}
			num = (short)1460731904;
		}
	}
}
