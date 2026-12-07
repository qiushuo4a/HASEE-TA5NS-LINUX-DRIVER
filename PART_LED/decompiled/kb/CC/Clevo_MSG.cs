using System;
using System.Runtime.InteropServices;

namespace CC;

public class Clevo_MSG
{
	public struct COPYDATASTRUCT
	{
		public int dwData;

		public int cbData;

		public uint lpData;
	}

	private const int HWND_BROADCAST = 65535;

	private int msgName;

	private int msgName1;

	[DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
	private static extern int RegisterWindowMessage(string lpString);

	[DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
	private static extern bool SendNotifyMessage(int hWnd, int Msg, int wParam, int lParam);

	[DllImport("User32.dll")]
	private static extern int SendMessage(int hWnd, int Msg, uint wParam, uint lParam);

	[DllImport("User32.dll", EntryPoint = "SendMessage")]
	private static extern int SendMessageData(int hWnd, int Msg, int wParam, ref COPYDATASTRUCT lParam);

	[DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
	private static extern IntPtr FindWindow(string lpClassName, string lpWindowName);

	[DllImport("DataAddress.dll")]
	private static extern uint DataAddress(IntPtr data1);

	public Clevo_MSG()
	{
		Init();
	}

	private void Init()
	{
		msgName = RegisterWindowMessage("ClevoMsg_ControlCenter");
		msgName1 = RegisterWindowMessage("ClevoMsg_ControlCenter_WMI");
	}

	public void SendMsg(int CMD, int DATA)
	{
		SendNotifyMessage(65535, msgName, CMD, DATA);
	}

	public void SendMsg_WMI(int CMD, int DATA)
	{
		Console.WriteLine("SendMsg_WMI CMD" + CMD + " Data=" + DATA);
		COPYDATASTRUCT lParam = default;
		int hWnd = (int)FindWindow(null, "HkeyTray");
		byte[] array = new byte[5]
		{
			Convert.ToByte(CMD),
			Convert.ToByte(DATA & 0xFF),
			(byte)((DATA >> 8) & 0xFF),
			(byte)((DATA >> 16) & 0xFF),
			(byte)((DATA >> 24) & 0xFF)
		};
		lParam.cbData = array.GetUpperBound(0) + 1;
		lParam.lpData = DataAddress(Marshal.UnsafeAddrOfPinnedArrayElement(array, 0));
		SendMessageData(hWnd, 74, 2, ref lParam);
	}

	public void GetMsg_WMI(int CMD)
	{
		COPYDATASTRUCT lParam = default;
		int hWnd = (int)FindWindow(null, "HkeyTray");
		byte[] array = new byte[1] { Convert.ToByte(CMD) };
		lParam.cbData = array.GetUpperBound(0) + 1;
		lParam.lpData = DataAddress(Marshal.UnsafeAddrOfPinnedArrayElement(array, 0));
		SendMessageData(hWnd, 74, 2, ref lParam);
	}

	public void SendArrayToHkeyTray()
	{
	}

	public void SendToHKTray(int cmd)
	{
	}

	public void SendToHKTray(int cmd, byte arr1)
	{
	}

	public void SendToHKTray(int cmd, byte arr1, byte arr2)
	{
	}

	public void SendToHKTray(int cmd, byte arr1, byte arr2, byte arr3)
	{
	}

	public void SendToHKTray(int cmd, byte arr1, byte arr2, byte arr3, byte arr4)
	{
		byte dwData = (byte)((cmd >> 8) & 0xFF);
		COPYDATASTRUCT lParam = default;
		int hWnd = (int)FindWindow(null, "HkeyTray");
		byte[] array = new byte[5]
		{
			(byte)(cmd & 0xFF),
			arr1,
			arr2,
			arr3,
			arr4
		};
		lParam.dwData = dwData;
		lParam.cbData = array.GetUpperBound(0) + 1;
		lParam.lpData = DataAddress(Marshal.UnsafeAddrOfPinnedArrayElement(array, 0));
		SendMessageData(hWnd, 74, 2, ref lParam);
	}
}
