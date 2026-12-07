using System.Diagnostics;

namespace CC.other_Class;

internal class ClevoLog
{
	private static EventLog outlog;

	public static void Write(string str)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected Obj, but got Unknown
		if (outlog == null)
		{
			outlog = new EventLog();
			outlog.Source = "PowerBIOSServer_Out";
			outlog.Log = "OutLog";
		}
		outlog.WriteEntry(str);
	}
}
