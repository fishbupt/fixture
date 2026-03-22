using System;
using System.Runtime.Serialization;
using System.Security;

namespace <CrtImplementationDetails>
{
	// Token: 0x020000BD RID: 189
	[Serializable]
	internal class ModuleLoadExceptionHandlerException : ModuleLoadException
	{
		// Token: 0x0600043E RID: 1086 RVA: 0x0001B0CC File Offset: 0x0001A4CC
		protected ModuleLoadExceptionHandlerException(SerializationInfo serializationInfo_0, StreamingContext streamingContext_0) : base(serializationInfo_0, streamingContext_0)
		{
			Type typeFromHandle = typeof(Exception);
			string name = "NestedException";
			this.NestedException = (Exception)serializationInfo_0.GetValue(name, typeFromHandle);
			GC.KeepAlive(this);
		}

		// Token: 0x0600043F RID: 1087 RVA: 0x0001B714 File Offset: 0x0001AB14
		public ModuleLoadExceptionHandlerException(string string_0, Exception exception_0, Exception exception_1) : base(string_0, exception_0)
		{
			this.NestedException = exception_1;
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000440 RID: 1088 RVA: 0x0001AFB8 File Offset: 0x0001A3B8
		// (set) Token: 0x06000441 RID: 1089 RVA: 0x0001AFCC File Offset: 0x0001A3CC
		public Exception NestedException
		{
			get
			{
				return this.<backing_store>NestedException;
			}
			set
			{
				this.<backing_store>NestedException = value;
			}
		}

		// Token: 0x06000442 RID: 1090 RVA: 0x0001AFE0 File Offset: 0x0001A3E0
		public override string ToString()
		{
			string text;
			if (this.InnerException != null)
			{
				text = this.InnerException.ToString();
			}
			else
			{
				text = string.Empty;
			}
			string text2;
			if (this.NestedException != null)
			{
				text2 = this.NestedException.ToString();
			}
			else
			{
				text2 = string.Empty;
			}
			object[] array = new object[4];
			Type type = this.GetType();
			array[0] = type;
			string text3;
			if (this.Message != null)
			{
				text3 = this.Message;
			}
			else
			{
				text3 = string.Empty;
			}
			array[1] = text3;
			string text4;
			if (text != null)
			{
				text4 = text;
			}
			else
			{
				text4 = string.Empty;
			}
			array[2] = text4;
			string text5;
			if (text2 != null)
			{
				text5 = text2;
			}
			else
			{
				text5 = string.Empty;
			}
			array[3] = text5;
			string result = string.Format("\n{0}: {1}\n--- Start of primary exception ---\n{2}\n--- End of primary exception ---\n\n--- Start of nested exception ---\n{3}\n--- End of nested exception ---\n", array);
			GC.KeepAlive(this);
			return result;
		}

		// Token: 0x06000443 RID: 1091 RVA: 0x0001B090 File Offset: 0x0001A490
		[SecurityCritical]
		public override void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			base.GetObjectData(info, context);
			Type typeFromHandle = typeof(Exception);
			Exception nestedException = this.NestedException;
			info.AddValue("NestedException", nestedException, typeFromHandle);
			GC.KeepAlive(this);
		}

		// Token: 0x04000248 RID: 584
		private const string formatString = "\n{0}: {1}\n--- Start of primary exception ---\n{2}\n--- End of primary exception ---\n\n--- Start of nested exception ---\n{3}\n--- End of nested exception ---\n";

		// Token: 0x04000249 RID: 585
		private Exception <backing_store>NestedException;
	}
}
