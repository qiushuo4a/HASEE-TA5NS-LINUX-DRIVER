using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Text;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Management;
using System.Management.Automation;
using System.Media;
using System.Reflection;
using System.Resources;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using System.ServiceProcess;
using System.Text;
using System.Threading;
using System.Windows;
using System.Windows.Forms;
using System.Windows.Forms.Layout;
using System.Windows.Input;
using System.Windows.Media;
using System.Xml;
using CC.FlexiKey;
using Clevo;
using FnKey;
using FnKey.Device;
using FnKey.Hook;
using FnKey.Properties;
using FnKey.other_Class;
using Microsoft.Win32;
using PlatformInvoke;
using Test1;
using Windows.System;
using WindowsHookSample;

[assembly: CompilationRelaxations(8)]
[assembly: RuntimeCompatibility(WrapNonExceptionThrows = true)]
[assembly: Debuggable(DebuggableAttribute.DebuggingModes.IgnoreSymbolStoreSequencePoints)]
[assembly: AssemblyTitle("FnKey")]
[assembly: AssemblyDescription("")]
[assembly: AssemblyConfiguration("")]
[assembly: AssemblyCompany("")]
[assembly: AssemblyProduct("FnKey")]
[assembly: AssemblyCopyright("Copyright ©  2018")]
[assembly: AssemblyTrademark("")]
[assembly: ComVisible(false)]
[assembly: Guid("82c6366b-4a3b-47ce-9236-0c1b6351489e")]
[assembly: AssemblyFileVersion("3.54.7")]
[assembly: TargetFramework(".NETFramework,Version=v4.6.1", FrameworkDisplayName = ".NET Framework 4.6.1")]
[assembly: AssemblyVersion("3.54.7.0")]
namespace WindowsHookSample
{
	public static class KeyboardHook
	{
		public class KeyEventArgs : EventArgs
		{
			public bool Handled { get; set; }

			public Keys Keys => (Keys)VirtualKeyCode;

			public Key Key
			{
				get
				{
					//IL_0006: Unknown result type (might be due to invalid IL or missing references)
					return KeyInterop.KeyFromVirtualKey(VirtualKeyCode);
				}
			}

			public bool Alt
			{
				get
				{
					if (!KeyIsDown(164))
					{
						return KeyIsDown(165);
					}
					return true;
				}
			}

			public bool Control
			{
				get
				{
					if (!KeyIsDown(162))
					{
						return KeyIsDown(163);
					}
					return true;
				}
			}

			public bool Shift
			{
				get
				{
					if (!KeyIsDown(160))
					{
						return KeyIsDown(161);
					}
					return true;
				}
			}

			public int VirtualKeyCode { get; private set; }

			internal KeyEventArgs(int virtualKey)
			{
				Handled = false;
				VirtualKeyCode = virtualKey;
			}

			private static bool KeyIsDown(int KeyCode)
			{
				if ((NativeMethods.GetKeyState(KeyCode) & 0x80) == 128)
				{
					return true;
				}
				return false;
			}
		}

		private static bool m_Enabled;

		private static int m_HookHandle;

		private static NativeStructs.HookProc m_HookProc;

		public static bool Monopolize { get; set; }

		public static bool Enabled
		{
			get
			{
				return m_Enabled;
			}
			set
			{
				if (m_Enabled != value)
				{
					m_Enabled = value;
					if (value)
					{
						Install();
					}
					else
					{
						Uninstall();
					}
				}
			}
		}

		public static event EventHandler<KeyEventArgs> GlobalKeyDown;

		public static event EventHandler<KeyEventArgs> GlobalKeyUp;

		private static void Install()
		{
			if (m_HookHandle == 0)
			{
				Process currentProcess = Process.GetCurrentProcess();
				ProcessModule mainModule = currentProcess.MainModule;
				m_HookProc = HookProc;
				m_HookHandle = NativeMethods.SetWindowsHookEx(13, m_HookProc, NativeMethods.GetModuleHandle(mainModule.ModuleName), 0);
				mainModule.Dispose();
				currentProcess.Dispose();
				if (m_HookHandle == 0)
				{
					throw new Exception("Install Hook Faild.");
				}
			}
		}

		private static void Uninstall()
		{
			if (m_HookHandle != 0)
			{
				if (!NativeMethods.UnhookWindowsHookEx(m_HookHandle))
				{
					throw new Exception("Uninstall Hook Faild.");
				}
				m_HookHandle = 0;
			}
		}

		private static int HookProc(int nCode, IntPtr wParam, IntPtr lParam)
		{
			KeyEventArgs e = null;
			int num = wParam.ToInt32();
			if (nCode >= 0)
			{
				NativeStructs.KEYBOARDLLHookStruct kEYBOARDLLHookStruct = (NativeStructs.KEYBOARDLLHookStruct)Marshal.PtrToStructure(lParam, typeof(NativeStructs.KEYBOARDLLHookStruct));
				if (GlobalKeyDown != null && (num == 256 || num == 260))
				{
					e = new KeyEventArgs(kEYBOARDLLHookStruct.VirtualKeyCode);
					GlobalKeyDown(null, e);
				}
				else if (GlobalKeyUp != null && (num == 257 || num == 261))
				{
					e = new KeyEventArgs(kEYBOARDLLHookStruct.VirtualKeyCode);
					GlobalKeyUp(null, e);
				}
			}
			if (Monopolize || (e != null && e.Handled))
			{
				return -1;
			}
			return NativeMethods.CallNextHookEx(m_HookHandle, nCode, wParam, lParam);
		}
	}
	public static class MouseHook
	{
		public class MouseEventArgs : EventArgs
		{
			private bool m_Handled;

			public Buttons Button { get; private set; }

			public int Delta { get; private set; }

			public int X { get; private set; }

			public int Y { get; private set; }

			public bool Handled
			{
				get
				{
					return m_Handled;
				}
				set
				{
					m_Handled = value;
				}
			}

			internal MouseEventArgs(int wParam, int x, int y, int delta)
			{
				Button = Buttons.None;
				switch (wParam)
				{
				case 513:
				case 514:
					Button = Buttons.Left;
					break;
				case 516:
				case 517:
					Button = Buttons.Right;
					break;
				case 519:
				case 520:
					Button = Buttons.Middle;
					break;
				}
				X = x;
				Y = y;
				Delta = delta;
			}
		}

		private static bool m_Enabled;

		private static int m_HookHandle;

		private static NativeStructs.HookProc m_HookProc;

		private static int m_OldX;

		private static int m_OldY;

		private static int m_LastBTDownX;

		private static int m_LastBTDownY;

		private static Buttons m_LastClickedButton;

		private static Timer m_DoubleClickTimer;

		public static bool Monopolize { get; set; }

		public static bool Enabled
		{
			get
			{
				return m_Enabled;
			}
			set
			{
				if (m_Enabled != value)
				{
					m_Enabled = value;
					if (value)
					{
						Install();
					}
					else
					{
						Uninstall();
					}
				}
			}
		}

		public static event EventHandler<MouseEventArgs> GlobalMouseDown;

		public static event EventHandler<MouseEventArgs> GlobalMouseUp;

		public static event EventHandler<MouseEventArgs> GlobalMouseClick;

		public static event EventHandler<MouseEventArgs> GlobalMouseDoubleClick;

		public static event EventHandler<MouseEventArgs> GlobalMouseWheel;

		public static event EventHandler<MouseEventArgs> GlobalMouseMove;

		private static void Install()
		{
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Expected Obj, but got Unknown
			if (m_HookHandle == 0)
			{
				Process currentProcess = Process.GetCurrentProcess();
				ProcessModule mainModule = currentProcess.MainModule;
				m_HookProc = HookProc;
				m_HookHandle = NativeMethods.SetWindowsHookEx(14, m_HookProc, NativeMethods.GetModuleHandle(mainModule.ModuleName), 0);
				mainModule.Dispose();
				currentProcess.Dispose();
				m_DoubleClickTimer = new Timer
				{
					Interval = NativeMethods.GetDoubleClickTime(),
					Enabled = false
				};
				m_DoubleClickTimer.Tick += DoubleClickTimeElapsed;
				GlobalMouseDown += OnMouseDown;
				if (m_HookHandle == 0)
				{
					throw new Exception("Install Hook Faild.");
				}
			}
		}

		private static void Uninstall()
		{
			if (m_HookHandle != 0)
			{
				if (!NativeMethods.UnhookWindowsHookEx(m_HookHandle))
				{
					throw new Exception("Uninstall Hook Faild.");
				}
				m_HookHandle = 0;
			}
		}

		private static int HookProc(int nCode, IntPtr wParam, IntPtr lParam)
		{
			MouseEventArgs e = null;
			if (nCode >= 0)
			{
				int num = wParam.ToInt32();
				NativeStructs.MOUSELLHookStruct mOUSELLHookStruct = (NativeStructs.MOUSELLHookStruct)Marshal.PtrToStructure(lParam, typeof(NativeStructs.MOUSELLHookStruct));
				short delta = 0;
				if (GlobalMouseWheel != null && num == 522)
				{
					delta = (short)((mOUSELLHookStruct.MouseData >> 16) & 0xFFFF);
				}
				e = new MouseEventArgs(num, mOUSELLHookStruct.Point.X, mOUSELLHookStruct.Point.Y, delta);
				if (GlobalMouseWheel != null && num == 522)
				{
					GlobalMouseWheel(null, e);
				}
				else if (GlobalMouseUp != null && (num == 514 || num == 517 || num == 520))
				{
					GlobalMouseUp(null, e);
					if (GlobalMouseClick != null && mOUSELLHookStruct.Point.X == m_LastBTDownX && mOUSELLHookStruct.Point.Y == m_LastBTDownY)
					{
						GlobalMouseClick(null, e);
					}
				}
				else if (GlobalMouseDown != null && (num == 513 || num == 516 || num == 519))
				{
					m_LastBTDownX = mOUSELLHookStruct.Point.X;
					m_LastBTDownY = mOUSELLHookStruct.Point.Y;
					GlobalMouseDown(null, e);
				}
				else if (GlobalMouseMove != null && (m_OldX != mOUSELLHookStruct.Point.X || m_OldY != mOUSELLHookStruct.Point.Y))
				{
					m_OldX = mOUSELLHookStruct.Point.X;
					m_OldY = mOUSELLHookStruct.Point.Y;
					if (GlobalMouseMove != null)
					{
						GlobalMouseMove(null, e);
					}
				}
			}
			if (Monopolize || (e != null && e.Handled))
			{
				return -1;
			}
			return NativeMethods.CallNextHookEx(m_HookHandle, nCode, wParam, lParam);
		}

		private static void OnMouseDown(object sender, MouseEventArgs e)
		{
			if (e.Button.Equals(m_LastClickedButton))
			{
				if (GlobalMouseDoubleClick != null)
				{
					GlobalMouseDoubleClick(null, e);
				}
			}
			else
			{
				m_DoubleClickTimer.Enabled = true;
				m_LastClickedButton = e.Button;
			}
		}

		private static void DoubleClickTimeElapsed(object sender, EventArgs e)
		{
			m_DoubleClickTimer.Enabled = false;
			m_LastClickedButton = Buttons.None;
		}
	}
	public enum Buttons
	{
		None,
		Left,
		Right,
		Middle
	}
	internal class NativeContansts
	{
		public const int WH_MOUSE_LL = 14;

		public const int WH_KEYBOARD_LL = 13;

		public const int WH_MOUSE = 7;

		public const int WH_KEYBOARD = 2;

		public const int WM_MOUSEMOVE = 512;

		public const int WM_LBUTTONDOWN = 513;

		public const int WM_RBUTTONDOWN = 516;

		public const int WM_MBUTTONDOWN = 519;

		public const int WM_LBUTTONUP = 514;

		public const int WM_RBUTTONUP = 517;

		public const int WM_MBUTTONUP = 520;

		public const int WM_LBUTTONDBLCLK = 515;

		public const int WM_RBUTTONDBLCLK = 518;

		public const int WM_MBUTTONDBLCLK = 521;

		public const int WM_MOUSEWHEEL = 522;

		public const int WM_KEYDOWN = 256;

		public const int WM_KEYUP = 257;

		public const int WM_SYSKEYDOWN = 260;

		public const int WM_SYSKEYUP = 261;

		public const int MEF_LEFTDOWN = 2;

		public const int MEF_LEFTUP = 4;

		public const int MEF_MIDDLEDOWN = 32;

		public const int MEF_MIDDLEUP = 64;

		public const int MEF_RIGHTDOWN = 8;

		public const int MEF_RIGHTUP = 16;

		public const int KEF_EXTENDEDKEY = 1;

		public const int KEF_KEYUP = 2;

		public const byte VK_SHIFT = 16;

		public const byte VK_CAPITAL = 20;

		public const byte VK_NUMLOCK = 144;
	}
	internal static class NativeMethods
	{
		[DllImport("user32.dll", CharSet = CharSet.Auto, ExactSpelling = true)]
		public static extern short GetKeyState(int keyCode);

		[DllImport("user32.dll", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Auto)]
		public static extern int SetWindowsHookEx(int idHook, NativeStructs.HookProc lpfn, IntPtr hInstance, int threadId);

		[DllImport("user32.dll", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Auto)]
		public static extern bool UnhookWindowsHookEx(int idHook);

		[DllImport("user32.dll", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Auto)]
		public static extern int CallNextHookEx(int idHook, int nCode, IntPtr wParam, IntPtr lParam);

		[DllImport("user32")]
		public static extern int GetDoubleClickTime();

		[DllImport("user32")]
		public static extern int ToAscii(int uVirtKey, int uScanCode, byte[] lpbKeyState, byte[] lpwTransKey, int fuState);

		[DllImport("user32")]
		public static extern int GetKeyboardState(byte[] pbKeyState);

		[DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
		public static extern IntPtr GetModuleHandle(string lpModuleName);

		[DllImport("user32.dll")]
		public static extern IntPtr SendMessageW(IntPtr hWnd, int Msg, IntPtr wParam, IntPtr lParam);
	}
	internal static class NativeStructs
	{
		public delegate int HookProc(int nCode, IntPtr wParam, IntPtr lParam);

		public struct Point
		{
			public int X;

			public int Y;
		}

		public struct MOUSELLHookStruct
		{
			public Point Point;

			public int MouseData;

			public int Flags;

			public int Time;

			public int ExtraInfo;
		}

		public struct KEYBOARDLLHookStruct
		{
			public int VirtualKeyCode;

			public int ScanCode;

			public int Flags;

			public int Time;

			public int ExtraInfo;
		}
	}
}
namespace CC.FlexiKey
{
	public class KeyGlobal
	{
		public enum KbColorPart
		{
			kball,
			left,
			mid,
			right,
			touchpad,
			lightbar,
			allpart,
			a_cover
		}

		public enum KeyActionType
		{
			none,
			keypress,
			launch,
			text,
			disable
		}

		public enum DeviceType
		{
			none,
			keyboard,
			mouse
		}

		public enum MakeBreak
		{
			KeyMake,
			KeyBreak
		}

		public enum StaLevel
		{
			Sta1 = 1,
			Sta2 = 2,
			Sta3 = 3,
			Sta4 = 4,
			Sta5 = 5,
			StaDisable = 9
		}

		public static int MacroKeyMax = 24;
	}
	public class KbStaClass
	{
		public int KeyCode { get; set; }

		public int KeyCount { get; set; }

		public int StaLevel { get; set; }

		public bool IsDisable { get; set; }
	}
	public class MacrokeyContent
	{
		public int KeyCode { get; set; }

		public int KeysGroup { get; set; }

		public string KeyDisplay { get; set; }

		public KeyGlobal.MakeBreak KeyMakeBreak { get; set; }

		public int KeyDelay { get; set; }
	}
	public class TextMacroList
	{
		public List<MacrokeyContent> StartMacroKey = new List<MacrokeyContent>();

		public List<MacrokeyContent> SendMacroKey = new List<MacrokeyContent>();

		public string TextContent { get; set; }
	}
	public class KeyInfo
	{
		public List<MacrokeyContent> MacroKey = new List<MacrokeyContent>();

		public List<MacrokeyContent> StartKey = new List<MacrokeyContent>();

		public List<MacrokeyContent> SendKey = new List<MacrokeyContent>();

		public KeyGlobal.DeviceType Device { get; set; }

		public int KeyCode { get; set; }

		public string KeyName { get; set; }

		public string CheckBoxName { get; set; }

		public string KeyDisplay { get; set; }

		public string Tip { get; set; }

		public KeyGlobal.KeyActionType ActionType { get; set; }

		public bool IsSelected { get; set; }

		public bool IsKeypressDelay { get; set; }

		public int MacroKeyGruopFlag { get; set; }

		public string AppPath { get; set; }

		public int AppEventId { get; set; }

		public string TextContent { get; set; }
	}
	public class ProfileInfo
	{
		public List<KeyInfo> profileData = new List<KeyInfo>();

		public int ProfileIndex { get; set; }

		public string ProfileName { get; set; }

		public string ProfileIconPath { get; set; }

		public int CurrentDevice { get; set; }

		public bool IsKbEnable { get; set; }

		public bool IsMouseEnable { get; set; }

		public bool IsSelected { get; set; }
	}
	public class Set2Driver
	{
		private delegate int EnableFilter();

		private delegate int DisableFilter();

		private delegate int ClearFilterMacro();

		private delegate int CreateMacroKey(ClevoKB[] Hotkey, ClevoKB[] Macrokey);

		private delegate int CreateStringKey(ClevoKB[] Hotkey, ClevoKB[] Startkey, byte[] mystring, ClevoKB[] Endkey);

		private delegate int CreateFilterSysEvent(ClevoKB[] Hotkey, int EventID);

		private delegate int RemoveMacroKey(ClevoKB[] Hotkey);

		private delegate int SimulateKey(int key, int status);

		private delegate int CreateMacroKey_Mouse(int MyBtn, ClevoKB[] Macrokey);

		private delegate int CreateStringKey_Mouse(int MyBtn, ClevoKB[] Startkey, byte[] mystring, ClevoKB[] Endkey);

		private delegate int RemoveMacroKey_Mouse(int MyBtn);

		private delegate int CreateFilterSysEvent_Mouse(int MyBtn, int EventID);

		private delegate int EnableFilter_Mouse();

		private delegate int DisableFilter_Mouse();

		private delegate int ClearFilterMacro_Mouse();

		private delegate int SimulateMouse(int Button, int status);

		private delegate int CreateMacroKeyEx(ClevoKB[] Hotkey, ClevoKeyEx[] Macrokey);

		private delegate int CreateMacroKey_MouseEx(int MyBtn, ClevoKeyEx[] Macrokey);

		private delegate int ImmediateMacroKey(ClevoKeyEx[] Macrokey);

		private delegate int StartFilterLog();

		private delegate int StopFilterLog();

		private delegate int CountFilterLog();

		private delegate int GetFilterLog(int count, ref KeyboardFilterLog MyLog);

		public struct ClevoKB
		{
			public int VK_Key;

			public int DownDelay;

			public int UpDelay;
		}

		public struct ClevoKeyEx
		{
			public int key;

			public int status;

			public int DelayTime;
		}

		public struct KeyboardFilterLog
		{
			public short KeyCode;

			public short Reserved;

			public short MakeCount;

			public short BreakCount;
		}

		public enum ClevoMouse
		{
			HKFLTRBTN_LEFT = 1,
			HKFLTRBTN_RIGHT = 4,
			HKFLTRBTN_MIDDLE = 0x10,
			HKFLTRBTN_BACKWARD = 0x40,
			HKFLTRBTN_FORWARD = 0x100
		}

		[StructLayout(LayoutKind.Sequential)]
		public class OSVersionInfo
		{
			public int dwOSVersionInfoSize;

			public int dwMajorVersion;

			public int dwMinorVersion;

			public int dwBuildNumber;

			public int dwPlatformId;

			[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)]
			public string szCSDVersion;
		}

		private const int _iExkeyLimitCount = 16;

		private bool bIsHidMouseExist = true;

		public bool IsHidMouseExist
		{
			set
			{
				bIsHidMouseExist = value;
			}
		}

		[DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
		private static extern IntPtr LoadLibrary(string name);

		[DllImport("kernel32.dll", CharSet = CharSet.Ansi, SetLastError = true)]
		private static extern IntPtr GetProcAddress(IntPtr hModule, string name);

		[DllImport("kernel32", CharSet = CharSet.Auto, SetLastError = true)]
		private static extern bool FreeLibrary(IntPtr hModule);

		public bool SetMacroKey(KeyInfo info)
		{
			bool result = false;
			if (info.Device == KeyGlobal.DeviceType.keyboard)
			{
				result = SetKbMacroKeyEx(info);
			}
			else if (info.Device == KeyGlobal.DeviceType.mouse)
			{
				result = SetMouseMacroKeyEx(info);
			}
			return result;
		}

		public bool SetLaunchApp(KeyInfo info)
		{
			bool result = false;
			if (info.Device == KeyGlobal.DeviceType.keyboard)
			{
				result = SetKbLaunchApp(info);
			}
			else if (info.Device == KeyGlobal.DeviceType.mouse)
			{
				result = SetMouseLaunchApp(info);
			}
			return result;
		}

		public bool SetTextMacro(KeyInfo info)
		{
			bool result = false;
			if (info.Device == KeyGlobal.DeviceType.keyboard)
			{
				result = SetKbTextMacro(info);
			}
			else if (info.Device == KeyGlobal.DeviceType.mouse)
			{
				result = SetMouseTextMacro(info);
			}
			return result;
		}

		public bool SetKeyDisable(KeyInfo info)
		{
			bool result = false;
			if (info.Device == KeyGlobal.DeviceType.keyboard)
			{
				result = SetKbKeyDisable(info);
			}
			else if (info.Device == KeyGlobal.DeviceType.mouse)
			{
				result = SetMouseKeyDisable(info);
			}
			return result;
		}

		public bool SetKbEnableFilter()
		{
			try
			{
				IntPtr zero = IntPtr.Zero;
				zero = LoadLibrary("kb.dll");
				if (zero == IntPtr.Zero)
				{
					return false;
				}
				IntPtr procAddress = GetProcAddress(zero, "EnableFilter");
				if (procAddress == IntPtr.Zero)
				{
					return false;
				}
				((EnableFilter)Marshal.GetDelegateForFunctionPointer(procAddress, typeof(EnableFilter)))();
				FreeLibrary(zero);
			}
			catch
			{
				return false;
			}
			return true;
		}

		public bool SetKbDisableFilter()
		{
			try
			{
				IntPtr zero = IntPtr.Zero;
				zero = LoadLibrary("kb.dll");
				if (zero == IntPtr.Zero)
				{
					return false;
				}
				IntPtr procAddress = GetProcAddress(zero, "DisableFilter");
				if (procAddress == IntPtr.Zero)
				{
					return false;
				}
				((DisableFilter)Marshal.GetDelegateForFunctionPointer(procAddress, typeof(DisableFilter)))();
				FreeLibrary(zero);
			}
			catch
			{
				return false;
			}
			return true;
		}

		public bool SetKbCleanFilter()
		{
			try
			{
				IntPtr zero = IntPtr.Zero;
				zero = LoadLibrary("kb.dll");
				if (zero == IntPtr.Zero)
				{
					return false;
				}
				IntPtr procAddress = GetProcAddress(zero, "ClearFilterMacro");
				if (procAddress == IntPtr.Zero)
				{
					return false;
				}
				((ClearFilterMacro)Marshal.GetDelegateForFunctionPointer(procAddress, typeof(ClearFilterMacro)))();
				FreeLibrary(zero);
			}
			catch
			{
				return false;
			}
			return true;
		}

		private bool SetKbMacroKeyEx(KeyInfo keyInfo)
		{
			try
			{
				ClevoKB[] array = new ClevoKB[2];
				ClevoKeyEx[] array2 = new ClevoKeyEx[16];
				bool flag = false;
				array[0].VK_Key = keyInfo.KeyCode;
				flag = keyInfo.IsKeypressDelay;
				array2 = SetupMacroKeyEx(keyInfo.MacroKey, flag);
				string text = "";
				for (int i = 0; i < 16; i++)
				{
					text = text + "macrokey[" + i + "].key=" + array2[i].key + ", status=" + array2[i].status + ", delaytime=" + array2[i].DelayTime + "\r\n";
				}
				DebugLog.WriteDbgLog2Outlog(text);
				IntPtr zero = IntPtr.Zero;
				zero = LoadLibrary("kb.dll");
				if (zero == IntPtr.Zero)
				{
					return false;
				}
				IntPtr procAddress = GetProcAddress(zero, "CreateMacroKey");
				if (procAddress == IntPtr.Zero)
				{
					return false;
				}
				CreateMacroKeyEx createMacroKeyEx = (CreateMacroKeyEx)Marshal.GetDelegateForFunctionPointer(procAddress, typeof(CreateMacroKeyEx));
				createMacroKeyEx(array, array2);
				array[0].VK_Key = 57463;
				array[1].VK_Key = keyInfo.KeyCode;
				createMacroKeyEx(array, array2);
				array[0].VK_Key = 57464;
				array[1].VK_Key = keyInfo.KeyCode;
				createMacroKeyEx(array, array2);
				FreeLibrary(zero);
			}
			catch
			{
				return false;
			}
			return true;
		}

		private bool SetKbMacroKey(KeyInfo keyInfo)
		{
			try
			{
				ClevoKB[] array = new ClevoKB[2];
				ClevoKB[] array2 = new ClevoKB[16];
				bool flag = false;
				array[0].VK_Key = keyInfo.KeyCode;
				flag = keyInfo.IsKeypressDelay;
				array2 = SetupMacroKey(keyInfo.MacroKey, 16, flag);
				IntPtr zero = IntPtr.Zero;
				zero = LoadLibrary("kb.dll");
				if (zero == IntPtr.Zero)
				{
					return false;
				}
				IntPtr procAddress = GetProcAddress(zero, "CreateMacroKey");
				if (procAddress == IntPtr.Zero)
				{
					return false;
				}
				((CreateMacroKey)Marshal.GetDelegateForFunctionPointer(procAddress, typeof(CreateMacroKey)))(array, array2);
				FreeLibrary(zero);
			}
			catch
			{
				return false;
			}
			return true;
		}

		private bool SetKbTextMacro(KeyInfo keyInfo)
		{
			IntPtr zero = IntPtr.Zero;
			zero = LoadLibrary("kb.dll");
			if (zero == IntPtr.Zero)
			{
				return false;
			}
			IntPtr procAddress = GetProcAddress(zero, "CreateStringKey");
			if (procAddress == IntPtr.Zero)
			{
				return false;
			}
			CreateStringKey createStringKey = (CreateStringKey)Marshal.GetDelegateForFunctionPointer(procAddress, typeof(CreateStringKey));
			ClevoKB[] array = new ClevoKB[2];
			ClevoKB[] array2 = new ClevoKB[6];
			ClevoKB[] array3 = new ClevoKB[6];
			array[0].VK_Key = keyInfo.KeyCode;
			array2 = SetupMacroKey(keyInfo.StartKey, 6, bTimeRecord: false);
			array3 = SetupMacroKey(keyInfo.SendKey, 6, bTimeRecord: false);
			string textContent = keyInfo.TextContent;
			byte[] bytes = Encoding.Unicode.GetBytes(textContent);
			createStringKey(array, array2, bytes, array3);
			array[0].VK_Key = 57463;
			array[1].VK_Key = keyInfo.KeyCode;
			createStringKey(array, array2, bytes, array3);
			array[0].VK_Key = 57464;
			array[1].VK_Key = keyInfo.KeyCode;
			createStringKey(array, array2, bytes, array3);
			FreeLibrary(zero);
			return true;
		}

		private bool SetKbLaunchApp(KeyInfo keyInfo)
		{
			try
			{
				ClevoKB[] array = new ClevoKB[2];
				int num = 0;
				array[0].VK_Key = keyInfo.KeyCode;
				num = keyInfo.AppEventId;
				IntPtr zero = IntPtr.Zero;
				zero = LoadLibrary("kb.dll");
				if (zero == IntPtr.Zero)
				{
					return false;
				}
				IntPtr procAddress = GetProcAddress(zero, "CreateFilterSysEvent");
				if (procAddress == IntPtr.Zero)
				{
					return false;
				}
				CreateFilterSysEvent createFilterSysEvent = (CreateFilterSysEvent)Marshal.GetDelegateForFunctionPointer(procAddress, typeof(CreateFilterSysEvent));
				createFilterSysEvent(array, num);
				array[0].VK_Key = 57463;
				array[1].VK_Key = keyInfo.KeyCode;
				createFilterSysEvent(array, num);
				array[0].VK_Key = 57464;
				array[1].VK_Key = keyInfo.KeyCode;
				createFilterSysEvent(array, num);
				FreeLibrary(zero);
			}
			catch
			{
				return false;
			}
			return true;
		}

		private bool SetKbKeyDisable(KeyInfo keyInfo)
		{
			try
			{
				ClevoKB[] array = new ClevoKB[2];
				ClevoKB[] array2 = new ClevoKB[16];
				array[0].VK_Key = keyInfo.KeyCode;
				array2[0].VK_Key = 0;
				array2[0].UpDelay = 0;
				array2[0].DownDelay = 0;
				IntPtr zero = IntPtr.Zero;
				zero = LoadLibrary("kb.dll");
				if (zero == IntPtr.Zero)
				{
					return false;
				}
				IntPtr procAddress = GetProcAddress(zero, "CreateMacroKey");
				if (procAddress == IntPtr.Zero)
				{
					return false;
				}
				CreateMacroKey createMacroKey = (CreateMacroKey)Marshal.GetDelegateForFunctionPointer(procAddress, typeof(CreateMacroKey));
				createMacroKey(array, array2);
				array[0].VK_Key = 57463;
				array[1].VK_Key = keyInfo.KeyCode;
				createMacroKey(array, array2);
				array[0].VK_Key = 57464;
				array[1].VK_Key = keyInfo.KeyCode;
				createMacroKey(array, array2);
				FreeLibrary(zero);
			}
			catch
			{
				return false;
			}
			return true;
		}

		public static bool StartKbSta()
		{
			try
			{
				IntPtr zero = IntPtr.Zero;
				zero = LoadLibrary("kb.dll");
				if (zero == IntPtr.Zero)
				{
					return false;
				}
				IntPtr procAddress = GetProcAddress(zero, "StartFilterLog");
				if (procAddress == IntPtr.Zero)
				{
					return false;
				}
				((StartFilterLog)Marshal.GetDelegateForFunctionPointer(procAddress, typeof(StartFilterLog)))();
				FreeLibrary(zero);
			}
			catch
			{
				return false;
			}
			return true;
		}

		public static bool StopKbSta()
		{
			try
			{
				IntPtr zero = IntPtr.Zero;
				zero = LoadLibrary("kb.dll");
				if (zero == IntPtr.Zero)
				{
					return false;
				}
				IntPtr procAddress = GetProcAddress(zero, "StopFilterLog");
				if (procAddress == IntPtr.Zero)
				{
					return false;
				}
				((StopFilterLog)Marshal.GetDelegateForFunctionPointer(procAddress, typeof(StopFilterLog)))();
				FreeLibrary(zero);
			}
			catch
			{
				return false;
			}
			return true;
		}

		public static List<KbStaClass> GetKbStaLog()
		{
			List<KbStaClass> list = new List<KbStaClass>();
			try
			{
				IntPtr zero = IntPtr.Zero;
				zero = LoadLibrary("kb.dll");
				if (zero == IntPtr.Zero)
				{
					return list;
				}
				IntPtr procAddress = GetProcAddress(zero, "CountFilterLog");
				if (procAddress == IntPtr.Zero)
				{
					return list;
				}
				int num = ((CountFilterLog)Marshal.GetDelegateForFunctionPointer(procAddress, typeof(CountFilterLog)))();
				procAddress = GetProcAddress(zero, "GetFilterLog");
				if (procAddress == IntPtr.Zero)
				{
					return list;
				}
				GetFilterLog getFilterLog = (GetFilterLog)Marshal.GetDelegateForFunctionPointer(procAddress, typeof(GetFilterLog));
				KeyboardFilterLog MyLog = default;
				for (int i = 0; i < num; i++)
				{
					getFilterLog(i, ref MyLog);
					KbStaClass kbStaClass = new KbStaClass();
					kbStaClass.KeyCode = MyLog.KeyCode & 0xFFFF;
					kbStaClass.KeyCount = MyLog.BreakCount;
					if (kbStaClass.KeyCount <= 4)
					{
						kbStaClass.StaLevel = 1;
					}
					else if (kbStaClass.KeyCount > 4 && kbStaClass.KeyCount <= 8)
					{
						kbStaClass.StaLevel = 2;
					}
					else if (kbStaClass.KeyCount > 8 && kbStaClass.KeyCount <= 12)
					{
						kbStaClass.StaLevel = 3;
					}
					else if (kbStaClass.KeyCount > 12 && kbStaClass.KeyCount <= 16)
					{
						kbStaClass.StaLevel = 4;
					}
					else if (kbStaClass.KeyCount > 16)
					{
						kbStaClass.StaLevel = 5;
					}
					kbStaClass.IsDisable = false;
					list.Add(kbStaClass);
				}
				FreeLibrary(zero);
			}
			catch
			{
			}
			return list;
		}

		public bool SetMouseEnableFilter()
		{
			try
			{
				IntPtr zero = IntPtr.Zero;
				zero = LoadLibrary("kb.dll");
				if (zero == IntPtr.Zero)
				{
					return false;
				}
				IntPtr procAddress = GetProcAddress(zero, "EnableFilter_Mouse");
				if (procAddress == IntPtr.Zero)
				{
					return false;
				}
				((EnableFilter_Mouse)Marshal.GetDelegateForFunctionPointer(procAddress, typeof(EnableFilter_Mouse)))();
				FreeLibrary(zero);
			}
			catch
			{
				return false;
			}
			return true;
		}

		public bool SetMouseDisableFilter()
		{
			try
			{
				IntPtr zero = IntPtr.Zero;
				zero = LoadLibrary("kb.dll");
				if (zero == IntPtr.Zero)
				{
					return false;
				}
				IntPtr procAddress = GetProcAddress(zero, "DisableFilter_Mouse");
				if (procAddress == IntPtr.Zero)
				{
					return false;
				}
				((DisableFilter_Mouse)Marshal.GetDelegateForFunctionPointer(procAddress, typeof(DisableFilter_Mouse)))();
				FreeLibrary(zero);
			}
			catch
			{
				return false;
			}
			return true;
		}

		public bool SetMouseCleanFilter()
		{
			try
			{
				IntPtr zero = IntPtr.Zero;
				zero = LoadLibrary("kb.dll");
				if (zero == IntPtr.Zero)
				{
					return false;
				}
				IntPtr procAddress = GetProcAddress(zero, "ClearFilterMacro_Mouse");
				if (procAddress == IntPtr.Zero)
				{
					return false;
				}
				((ClearFilterMacro_Mouse)Marshal.GetDelegateForFunctionPointer(procAddress, typeof(ClearFilterMacro_Mouse)))();
				FreeLibrary(zero);
			}
			catch
			{
				return false;
			}
			return true;
		}

		private bool SetMouseMacroKeyEx(KeyInfo keyInfo)
		{
			try
			{
				int keyCode = keyInfo.KeyCode;
				ClevoKeyEx[] array = new ClevoKeyEx[255];
				bool flag = false;
				flag = keyInfo.IsKeypressDelay;
				array = SetupMacroKeyEx(keyInfo.MacroKey, flag);
				IntPtr zero = IntPtr.Zero;
				zero = LoadLibrary("kb.dll");
				if (zero == IntPtr.Zero)
				{
					return false;
				}
				IntPtr procAddress = GetProcAddress(zero, "CreateMacroKey_MouseEx");
				if (procAddress == IntPtr.Zero)
				{
					return false;
				}
				((CreateMacroKey_MouseEx)Marshal.GetDelegateForFunctionPointer(procAddress, typeof(CreateMacroKey_MouseEx)))(keyCode, array);
				FreeLibrary(zero);
			}
			catch
			{
				return false;
			}
			return true;
		}

		private bool SetMouseMacroKey(KeyInfo keyInfo)
		{
			try
			{
				ClevoKB[] array = new ClevoKB[16];
				bool flag = false;
				int keyCode = keyInfo.KeyCode;
				flag = keyInfo.IsKeypressDelay;
				array = SetupMacroKey(keyInfo.MacroKey, 16, flag);
				IntPtr zero = IntPtr.Zero;
				zero = LoadLibrary("kb.dll");
				if (zero == IntPtr.Zero)
				{
					return false;
				}
				IntPtr procAddress = GetProcAddress(zero, "CreateMacroKey_Mouse");
				if (procAddress == IntPtr.Zero)
				{
					return false;
				}
				((CreateMacroKey_Mouse)Marshal.GetDelegateForFunctionPointer(procAddress, typeof(CreateMacroKey_Mouse)))(keyCode, array);
				FreeLibrary(zero);
			}
			catch
			{
				return false;
			}
			return true;
		}

		private bool SetMouseTextMacro(KeyInfo keyInfo)
		{
			IntPtr zero = IntPtr.Zero;
			zero = LoadLibrary("kb.dll");
			if (zero == IntPtr.Zero)
			{
				return false;
			}
			IntPtr procAddress = GetProcAddress(zero, "CreateStringKey_Mouse");
			if (procAddress == IntPtr.Zero)
			{
				return false;
			}
			CreateStringKey_Mouse createStringKey_Mouse = (CreateStringKey_Mouse)Marshal.GetDelegateForFunctionPointer(procAddress, typeof(CreateStringKey_Mouse));
			ClevoKB[] array = new ClevoKB[6];
			ClevoKB[] array2 = new ClevoKB[6];
			int keyCode = keyInfo.KeyCode;
			array = SetupMacroKey(keyInfo.StartKey, 6, bTimeRecord: false);
			array2 = SetupMacroKey(keyInfo.SendKey, 6, bTimeRecord: false);
			string textContent = keyInfo.TextContent;
			byte[] bytes = Encoding.Unicode.GetBytes(textContent);
			createStringKey_Mouse(keyCode, array, bytes, array2);
			FreeLibrary(zero);
			return true;
		}

		private bool SetMouseLaunchApp(KeyInfo keyInfo)
		{
			try
			{
				int num = 0;
				int keyCode = keyInfo.KeyCode;
				num = keyInfo.AppEventId;
				IntPtr zero = IntPtr.Zero;
				zero = LoadLibrary("kb.dll");
				if (zero == IntPtr.Zero)
				{
					return false;
				}
				IntPtr procAddress = GetProcAddress(zero, "CreateFilterSysEvent_Mouse");
				if (procAddress == IntPtr.Zero)
				{
					return false;
				}
				((CreateFilterSysEvent_Mouse)Marshal.GetDelegateForFunctionPointer(procAddress, typeof(CreateFilterSysEvent_Mouse)))(keyCode, num);
				FreeLibrary(zero);
			}
			catch
			{
				return false;
			}
			return true;
		}

		private bool SetMouseKeyDisable(KeyInfo keyInfo)
		{
			try
			{
				ClevoKB[] array = new ClevoKB[16];
				int keyCode = keyInfo.KeyCode;
				array[0].VK_Key = 0;
				array[0].UpDelay = 0;
				array[0].DownDelay = 0;
				IntPtr zero = IntPtr.Zero;
				zero = LoadLibrary("kb.dll");
				if (zero == IntPtr.Zero)
				{
					return false;
				}
				IntPtr procAddress = GetProcAddress(zero, "CreateMacroKey_Mouse");
				if (procAddress == IntPtr.Zero)
				{
					return false;
				}
				((CreateMacroKey_Mouse)Marshal.GetDelegateForFunctionPointer(procAddress, typeof(CreateMacroKey_Mouse)))(keyCode, array);
				FreeLibrary(zero);
			}
			catch
			{
				return false;
			}
			return true;
		}

		private ClevoKeyEx[] SetupMacroKeyEx(List<MacrokeyContent> macroKeys, bool bTimeRecord)
		{
			int num = 0;
			num = ((macroKeys.Count <= 32) ? macroKeys.Count : 32);
			ClevoKeyEx[] array = new ClevoKeyEx[16];
			array[0].key = macroKeys[0].KeyCode;
			array[0].status = 1;
			array[0].DelayTime = macroKeys[1].KeyDelay;
			int num2 = 0;
			for (int i = 0; i < num - 1; i++)
			{
				if (macroKeys[i].KeyMakeBreak == KeyGlobal.MakeBreak.KeyBreak)
				{
					continue;
				}
				array[num2].key = macroKeys[i].KeyCode;
				if (macroKeys[i].KeyMakeBreak == KeyGlobal.MakeBreak.KeyMake)
				{
					array[num2].status = 1;
				}
				else
				{
					array[num2].status = 0;
				}
				if (bTimeRecord)
				{
					if (num2 + 1 >= num)
					{
						array[num2].DelayTime = 0;
					}
					else
					{
						array[num2].DelayTime = macroKeys[i + 1].KeyDelay;
					}
				}
				else
				{
					array[num2].DelayTime = 0;
				}
				num2++;
			}
			return array;
		}

		private ClevoKB[] SetupMacroKey(List<MacrokeyContent> macroKeys, int length, bool bTimeRecord)
		{
			List<ClevoKB> list = new List<ClevoKB>();
			ClevoKB[] array = new ClevoKB[length];
			int num = 0;
			num = ((macroKeys.Count <= length * 2) ? macroKeys.Count : (length * 2));
			if (macroKeys[0].KeyCode == 0)
			{
				ClevoKB clevoKB = new ClevoKB
				{
					DownDelay = 0,
					UpDelay = 0,
					VK_Key = 0
				};
			}
			else
			{
				for (int i = 0; i < num; i++)
				{
					if (macroKeys[i].KeyMakeBreak != KeyGlobal.MakeBreak.KeyBreak)
					{
						ClevoKB item = new ClevoKB
						{
							VK_Key = macroKeys[i].KeyCode,
							DownDelay = macroKeys[i + 1].KeyDelay
						};
						if (i + 2 >= num)
						{
							item.UpDelay = 0;
						}
						else
						{
							item.UpDelay = macroKeys[i + 2].KeyDelay;
						}
						list.Add(item);
					}
				}
			}
			for (int j = 0; j < list.Count; j++)
			{
				array[j].VK_Key = list[j].VK_Key;
				if (bTimeRecord)
				{
					array[j].DownDelay = list[j].DownDelay;
					array[j].UpDelay = list[j].UpDelay;
				}
				else
				{
					array[j].DownDelay = 0;
					array[j].UpDelay = 0;
				}
			}
			return array;
		}
	}
	public class XmlRW
	{
		public static void Save2Xml(List<ProfileInfo> _profileInfo, string filename)
		{
			XmlDocument xmlDocument = new XmlDocument();
			XmlDeclaration newChild = xmlDocument.CreateXmlDeclaration("1.0", "UTF-8", "yes");
			xmlDocument.AppendChild(newChild);
			XmlElement xmlElement = xmlDocument.CreateElement("root");
			xmlDocument.AppendChild(xmlElement);
			_ = Path.GetDirectoryName(Process.GetCurrentProcess().MainModule.FileName) + "\\oem.ini";
			foreach (ProfileInfo item in _profileInfo)
			{
				Console.WriteLine("Save2Xml Profile_" + item.ProfileIndex);
				XmlElement xmlElement2 = xmlDocument.CreateElement("Profile_" + item.ProfileIndex);
				xmlElement2.SetAttribute("Name", item.ProfileName);
				xmlElement2.SetAttribute("IsSelected", Convert.ToInt32(item.IsSelected).ToString());
				if (item.IsSelected)
				{
					xmlElement.SetAttribute("Active", item.ProfileIndex.ToString());
				}
				xmlElement2.SetAttribute("CurrentDevice", item.CurrentDevice.ToString());
				xmlElement2.SetAttribute("IsKbEnable", Convert.ToInt32(item.IsKbEnable).ToString());
				xmlElement2.SetAttribute("IsMouseEnable", Convert.ToInt32(item.IsMouseEnable).ToString());
				xmlElement2.SetAttribute("Icon", item.ProfileIconPath);
				xmlElement.AppendChild(xmlElement2);
				int num = 0;
				int num2 = 0;
				foreach (KeyInfo profileDatum in item.profileData)
				{
					num++;
					if (profileDatum.ActionType == KeyGlobal.KeyActionType.none)
					{
						continue;
					}
					XmlElement xmlElement3 = xmlDocument.CreateElement("Set_" + num);
					xmlElement3.SetAttribute("Device", Convert.ToString((int)profileDatum.Device));
					xmlElement3.SetAttribute("KeyCode", profileDatum.KeyCode.ToString());
					xmlElement3.SetAttribute("UiName", profileDatum.KeyName);
					xmlElement3.SetAttribute("KeyDisplay", profileDatum.KeyDisplay);
					xmlElement3.SetAttribute("Action", Convert.ToString((int)profileDatum.ActionType));
					xmlElement3.SetAttribute("IsKeypressDelay", Convert.ToInt32(profileDatum.IsKeypressDelay).ToString());
					xmlElement3.SetAttribute("Tip", profileDatum.Tip);
					xmlElement3.SetAttribute("CheckBoxName", profileDatum.CheckBoxName);
					xmlElement2.AppendChild(xmlElement3);
					switch (profileDatum.ActionType)
					{
					case KeyGlobal.KeyActionType.keypress:
						num2 = 0;
						foreach (MacrokeyContent item2 in profileDatum.MacroKey)
						{
							XmlElement xmlElement7 = xmlDocument.CreateElement("Index_" + num2);
							xmlElement7.SetAttribute("KeyCode", item2.KeyCode.ToString());
							xmlElement7.SetAttribute("KeysGroup", item2.KeysGroup.ToString());
							xmlElement7.SetAttribute("KeyMakeBreak", item2.KeyMakeBreak.ToString());
							xmlElement7.SetAttribute("KeyDelay", item2.KeyDelay.ToString());
							xmlElement7.SetAttribute("KeyDisplay", item2.KeyDisplay);
							num2++;
							xmlElement3.AppendChild(xmlElement7);
						}
						break;
					case KeyGlobal.KeyActionType.launch:
					{
						XmlElement xmlElement8 = xmlDocument.CreateElement("Index_" + 0);
						xmlElement8.SetAttribute("AppPath", profileDatum.AppPath);
						xmlElement8.SetAttribute("AppEventId", profileDatum.AppEventId.ToString());
						xmlElement3.AppendChild(xmlElement8);
						break;
					}
					case KeyGlobal.KeyActionType.text:
					{
						num2 = 0;
						if (profileDatum.StartKey.Count == 0)
						{
							MacrokeyContent macrokeyContent = new MacrokeyContent();
							macrokeyContent.KeyCode = 0;
							macrokeyContent.KeyDelay = 0;
							macrokeyContent.KeyDisplay = "";
							macrokeyContent.KeyMakeBreak = KeyGlobal.MakeBreak.KeyMake;
							macrokeyContent.KeysGroup = 0;
							profileDatum.StartKey.Add(macrokeyContent);
							MacrokeyContent macrokeyContent2 = new MacrokeyContent();
							macrokeyContent2.KeyCode = 0;
							macrokeyContent2.KeyDelay = 0;
							macrokeyContent2.KeyDisplay = "";
							macrokeyContent2.KeyMakeBreak = KeyGlobal.MakeBreak.KeyBreak;
							macrokeyContent2.KeysGroup = 0;
							profileDatum.StartKey.Add(macrokeyContent2);
						}
						foreach (MacrokeyContent item3 in profileDatum.StartKey)
						{
							XmlElement xmlElement4 = xmlDocument.CreateElement("StartKey");
							xmlElement4.SetAttribute("KeyCode", item3.KeyCode.ToString());
							xmlElement4.SetAttribute("KeyMakeBreak", item3.KeyMakeBreak.ToString());
							xmlElement4.SetAttribute("KeyDelay", item3.KeyDelay.ToString());
							xmlElement4.SetAttribute("KeyDisplay", item3.KeyDisplay);
							xmlElement3.AppendChild(xmlElement4);
							num2++;
						}
						XmlElement xmlElement5 = xmlDocument.CreateElement("Text");
						xmlElement5.SetAttribute("TextContent", profileDatum.TextContent);
						xmlElement3.AppendChild(xmlElement5);
						num2 = 0;
						if (profileDatum.SendKey.Count == 0)
						{
							MacrokeyContent macrokeyContent3 = new MacrokeyContent();
							macrokeyContent3.KeyCode = 0;
							macrokeyContent3.KeyDelay = 0;
							macrokeyContent3.KeyDisplay = "";
							macrokeyContent3.KeyMakeBreak = KeyGlobal.MakeBreak.KeyMake;
							macrokeyContent3.KeysGroup = 0;
							profileDatum.SendKey.Add(macrokeyContent3);
							MacrokeyContent macrokeyContent4 = new MacrokeyContent();
							macrokeyContent4.KeyCode = 0;
							macrokeyContent4.KeyDelay = 0;
							macrokeyContent4.KeyDisplay = "";
							macrokeyContent4.KeyMakeBreak = KeyGlobal.MakeBreak.KeyBreak;
							macrokeyContent4.KeysGroup = 0;
							profileDatum.SendKey.Add(macrokeyContent4);
						}
						foreach (MacrokeyContent item4 in profileDatum.SendKey)
						{
							XmlElement xmlElement6 = xmlDocument.CreateElement("SendKey");
							xmlElement6.SetAttribute("KeyCode", item4.KeyCode.ToString());
							xmlElement6.SetAttribute("KeyMakeBreak", item4.KeyMakeBreak.ToString());
							xmlElement6.SetAttribute("KeyDelay", item4.KeyDelay.ToString());
							xmlElement6.SetAttribute("KeyDisplay", item4.KeyDisplay);
							xmlElement3.AppendChild(xmlElement6);
							num2++;
						}
						break;
					}
					}
				}
			}
			xmlDocument.Save(filename);
		}

		public static bool LoadXml(string filename, out List<ProfileInfo> _profileInfo)
		{
			_profileInfo = new List<ProfileInfo>();
			try
			{
				XmlDocument xmlDocument = new XmlDocument();
				xmlDocument.Load(filename);
				XmlNodeList xmlNodeList = xmlDocument.SelectNodes("root");
				_ = Path.GetDirectoryName(Process.GetCurrentProcess().MainModule.FileName) + "\\oem.ini";
				int count = xmlNodeList.Count;
				for (int i = 0; i < count; i++)
				{
					int num = 0;
					foreach (XmlNode childNode in xmlNodeList.Item(i).ChildNodes)
					{
						ProfileInfo profileInfo = new ProfileInfo();
						profileInfo.ProfileName = childNode.Attributes["Name"].Value;
						profileInfo.IsSelected = Convert.ToBoolean(Convert.ToInt32(childNode.Attributes["IsSelected"].Value));
						profileInfo.CurrentDevice = Convert.ToInt32(childNode.Attributes["CurrentDevice"].Value);
						profileInfo.IsKbEnable = Convert.ToBoolean(Convert.ToInt32(childNode.Attributes["IsKbEnable"].Value));
						profileInfo.IsMouseEnable = Convert.ToBoolean(Convert.ToInt32(childNode.Attributes["IsMouseEnable"].Value));
						profileInfo.ProfileIconPath = childNode.Attributes["Icon"].Value;
						profileInfo.ProfileIndex = num;
						num++;
						Console.WriteLine("LoadXml prfile index=" + profileInfo.ProfileIndex);
						foreach (XmlNode childNode2 in childNode.ChildNodes)
						{
							if (!childNode2.Name.Contains("Set_"))
							{
								continue;
							}
							try
							{
								KeyInfo keyInfo = new KeyInfo();
								keyInfo.Device = (KeyGlobal.DeviceType)Convert.ToInt32(childNode2.Attributes["Device"].Value);
								keyInfo.ActionType = (KeyGlobal.KeyActionType)Convert.ToInt32(childNode2.Attributes["Action"].Value);
								keyInfo.KeyCode = Convert.ToInt32(childNode2.Attributes["KeyCode"].Value);
								keyInfo.KeyDisplay = childNode2.Attributes["KeyDisplay"].Value;
								keyInfo.KeyName = childNode2.Attributes["UiName"].Value;
								keyInfo.Tip = childNode2.Attributes["Tip"].Value;
								keyInfo.IsKeypressDelay = Convert.ToBoolean(Convert.ToInt32(childNode2.Attributes["IsKeypressDelay"].Value));
								keyInfo.CheckBoxName = childNode2.Attributes["CheckBoxName"].Value;
								foreach (XmlNode childNode3 in childNode2.ChildNodes)
								{
									switch (keyInfo.ActionType)
									{
									case KeyGlobal.KeyActionType.keypress:
										keyInfo.MacroKey = AddMacroKeyData(childNode3, keyInfo.MacroKey, KeyGlobal.KeyActionType.keypress);
										break;
									case KeyGlobal.KeyActionType.launch:
										keyInfo.AppPath = childNode3.Attributes["AppPath"].Value;
										keyInfo.AppEventId = Convert.ToInt32(childNode3.Attributes["AppEventId"].Value);
										break;
									case KeyGlobal.KeyActionType.text:
										if (childNode3.Name.Contains("StartKey"))
										{
											keyInfo.StartKey = AddMacroKeyData(childNode3, keyInfo.StartKey, KeyGlobal.KeyActionType.text);
										}
										if (childNode3.Name.Contains("Text"))
										{
											keyInfo.TextContent = childNode3.Attributes["TextContent"].Value;
										}
										if (childNode3.Name.Contains("SendKey"))
										{
											keyInfo.SendKey = AddMacroKeyData(childNode3, keyInfo.SendKey, KeyGlobal.KeyActionType.text);
										}
										break;
									}
								}
								profileInfo.profileData.Add(keyInfo);
							}
							catch
							{
							}
						}
						_profileInfo.Add(profileInfo);
					}
				}
			}
			catch
			{
				return false;
			}
			return true;
		}

		private static Color MyColorTranslator(string strColor)
		{
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			Color color = ColorTranslator.FromHtml(strColor);
			return Color.FromRgb(color.R, color.G, color.B);
		}

		public static ProfileInfo LoadActiveProfile(string filename)
		{
			ProfileInfo profileInfo = new ProfileInfo();
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.Load(filename);
			XmlNodeList xmlNodeList = xmlDocument.SelectNodes("root");
			int count = xmlNodeList.Count;
			for (int i = 0; i < count; i++)
			{
				foreach (XmlNode childNode in xmlNodeList.Item(i).ChildNodes)
				{
					bool flag = Convert.ToBoolean(Convert.ToInt32(childNode.Attributes["IsSelected"].Value));
					if (!flag)
					{
						continue;
					}
					profileInfo.ProfileName = childNode.Attributes["Name"].Value;
					profileInfo.IsSelected = flag;
					profileInfo.ProfileIconPath = childNode.Attributes["Icon"].Value;
					profileInfo.ProfileIndex = i;
					Console.WriteLine("LoadActiveProfile prfile index=" + profileInfo.ProfileIndex);
					profileInfo.CurrentDevice = Convert.ToInt32(childNode.Attributes["CurrentDevice"].Value);
					profileInfo.IsKbEnable = Convert.ToBoolean(Convert.ToInt32(childNode.Attributes["IsKbEnable"].Value));
					profileInfo.IsMouseEnable = Convert.ToBoolean(Convert.ToInt32(childNode.Attributes["IsMouseEnable"].Value));
					foreach (XmlNode childNode2 in childNode.ChildNodes)
					{
						KeyInfo keyInfo = new KeyInfo();
						keyInfo.ActionType = (KeyGlobal.KeyActionType)Convert.ToInt32(childNode2.Attributes["Action"].Value);
						keyInfo.IsKeypressDelay = Convert.ToBoolean(Convert.ToInt32(childNode2.Attributes["IsKeypressDelay"].Value));
						keyInfo.KeyCode = Convert.ToInt32(childNode2.Attributes["KeyCode"].Value);
						keyInfo.KeyDisplay = childNode2.Attributes["KeyDisplay"].Value;
						keyInfo.Tip = childNode2.Attributes["Tip"].Value;
						foreach (XmlNode childNode3 in childNode2.ChildNodes)
						{
							switch (keyInfo.ActionType)
							{
							case KeyGlobal.KeyActionType.keypress:
								keyInfo.MacroKey = AddMacroKeyData(childNode3, keyInfo.MacroKey, KeyGlobal.KeyActionType.keypress);
								break;
							case KeyGlobal.KeyActionType.launch:
								keyInfo.AppPath = childNode3.Attributes["AppPath"].Value;
								keyInfo.AppEventId = Convert.ToInt32(childNode3.Attributes["AppEventId"].Value);
								break;
							case KeyGlobal.KeyActionType.text:
							{
								List<MacrokeyContent> list = new List<MacrokeyContent>();
								if (childNode3.Name.Contains("Start"))
								{
									list.Clear();
									list = (keyInfo.StartKey = AddMacroKeyData(childNode3, list, KeyGlobal.KeyActionType.text));
								}
								if (childNode3.Name.Contains("Text"))
								{
									keyInfo.TextContent = childNode3.Attributes["TextContent"].Value;
								}
								if (childNode3.Name.Contains("SendKey"))
								{
									list.Clear();
									list = AddMacroKeyData(childNode3, list, KeyGlobal.KeyActionType.text);
									keyInfo.SendKey = list;
								}
								break;
							}
							}
						}
						profileInfo.profileData.Add(keyInfo);
					}
					return profileInfo;
				}
			}
			return profileInfo;
		}

		private static List<MacrokeyContent> AddMacroKeyData(XmlNode data, List<MacrokeyContent> MacroKey, KeyGlobal.KeyActionType action)
		{
			MacrokeyContent macrokeyContent = new MacrokeyContent();
			macrokeyContent.KeyCode = Convert.ToInt32(data.Attributes["KeyCode"].Value);
			if (data.Attributes["KeyMakeBreak"].Value == "KeyMake")
			{
				macrokeyContent.KeyMakeBreak = KeyGlobal.MakeBreak.KeyMake;
			}
			else if (data.Attributes["KeyMakeBreak"].Value == "KeyBreak")
			{
				macrokeyContent.KeyMakeBreak = KeyGlobal.MakeBreak.KeyBreak;
			}
			macrokeyContent.KeyDelay = Convert.ToInt32(data.Attributes["KeyDelay"].Value);
			macrokeyContent.KeyDisplay = data.Attributes["KeyDisplay"].Value;
			if (action == KeyGlobal.KeyActionType.keypress)
			{
				macrokeyContent.KeysGroup = Convert.ToInt32(data.Attributes["KeysGroup"].Value);
			}
			MacroKey.Add(macrokeyContent);
			return MacroKey;
		}

		public static string ReadLanguage(string filename, string strKey)
		{
			string result = "";
			try
			{
				XmlDocument xmlDocument = new XmlDocument();
				xmlDocument.Load(filename);
				foreach (XmlNode childNode in xmlDocument.SelectNodes("root").Item(0).ChildNodes)
				{
					result = childNode.Attributes[strKey].Value;
				}
				return result;
			}
			catch (NullReferenceException)
			{
				return "Read Error.";
			}
		}
	}
}
namespace PlatformInvoke
{
	internal class wifi
	{
		public enum WLAN_INTERFACE_STATE
		{
			wlan_interface_state_not_ready,
			wlan_interface_state_connected,
			wlan_interface_state_ad_hoc_network_formed,
			wlan_interface_state_disconnecting,
			wlan_interface_state_disconnected,
			wlan_interface_state_associating,
			wlan_interface_state_discovering,
			wlan_interface_state_authenticating
		}

		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
		public struct WLAN_INTERFACE_INFO
		{
			public Guid InterfaceGuid;

			[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 256)]
			public string strInterfaceDescription;

			public WLAN_INTERFACE_STATE isState;
		}

		public struct WLAN_INTERFACE_INFO_LIST
		{
			public int dwNumberofItems;

			public int dwIndex;

			public WLAN_INTERFACE_INFO[] InterfaceInfo;

			public WLAN_INTERFACE_INFO_LIST(IntPtr pList)
			{
				dwNumberofItems = Marshal.ReadInt32(pList, 0);
				dwIndex = Marshal.ReadInt32(pList, 4);
				InterfaceInfo = new WLAN_INTERFACE_INFO[dwNumberofItems];
				for (int i = 0; i < dwNumberofItems; i++)
				{
					IntPtr ptr = new IntPtr(pList.ToInt64() + i * 532 + 8);
					WLAN_INTERFACE_INFO wLAN_INTERFACE_INFO = default;
					wLAN_INTERFACE_INFO = (WLAN_INTERFACE_INFO)Marshal.PtrToStructure(ptr, typeof(WLAN_INTERFACE_INFO));
					InterfaceInfo[i] = wLAN_INTERFACE_INFO;
				}
			}
		}

		private const int WLAN_API_VERSION_2_0 = 2;

		private const int ERROR_SUCCESS = 0;

		[DllImport("wlanapi.dll", SetLastError = true)]
		private static extern uint WlanOpenHandle(uint dwClientVersion, IntPtr pReserved, out uint pdwNegotiatedVersion, out IntPtr phClientHandle);

		[DllImport("wlanapi.dll", SetLastError = true)]
		private static extern uint WlanCloseHandle(IntPtr hClientHandle, IntPtr pReserved);

		[DllImport("wlanapi.dll", SetLastError = true)]
		private static extern uint WlanEnumInterfaces(IntPtr hClientHandle, IntPtr pReserved, out IntPtr ppInterfaceList);

		[DllImport("wlanapi.dll", SetLastError = true)]
		private static extern void WlanFreeMemory(IntPtr pmemory);

		private string getStateDescription(WLAN_INTERFACE_STATE state)
		{
			string result = string.Empty;
			switch (state)
			{
			case WLAN_INTERFACE_STATE.wlan_interface_state_not_ready:
				result = "not ready to operate";
				break;
			case WLAN_INTERFACE_STATE.wlan_interface_state_connected:
				result = "connected";
				break;
			case WLAN_INTERFACE_STATE.wlan_interface_state_ad_hoc_network_formed:
				result = "first node in an adhoc network";
				break;
			case WLAN_INTERFACE_STATE.wlan_interface_state_disconnecting:
				result = "disconnecting";
				break;
			case WLAN_INTERFACE_STATE.wlan_interface_state_disconnected:
				result = "disconnected";
				break;
			case WLAN_INTERFACE_STATE.wlan_interface_state_associating:
				result = "associating";
				break;
			case WLAN_INTERFACE_STATE.wlan_interface_state_discovering:
				result = "discovering";
				break;
			case WLAN_INTERFACE_STATE.wlan_interface_state_authenticating:
				result = "authenticating";
				break;
			}
			return result;
		}

		public void EnumerateNICs()
		{
			uint pdwNegotiatedVersion = 0u;
			IntPtr phClientHandle = IntPtr.Zero;
			if (WlanOpenHandle(2u, IntPtr.Zero, out pdwNegotiatedVersion, out phClientHandle) != 0)
			{
				return;
			}
			IntPtr ppInterfaceList = IntPtr.Zero;
			if (WlanEnumInterfaces(phClientHandle, IntPtr.Zero, out ppInterfaceList) == 0)
			{
				WLAN_INTERFACE_INFO_LIST wLAN_INTERFACE_INFO_LIST = new WLAN_INTERFACE_INFO_LIST(ppInterfaceList);
				Console.WriteLine("Enumerating Wireless Network Adapters...");
				for (int i = 0; i < wLAN_INTERFACE_INFO_LIST.dwNumberofItems; i++)
				{
					Console.WriteLine("{0}-->{1}", wLAN_INTERFACE_INFO_LIST.InterfaceInfo[i].strInterfaceDescription, getStateDescription(wLAN_INTERFACE_INFO_LIST.InterfaceInfo[i].isState));
				}
				if (ppInterfaceList != IntPtr.Zero)
				{
					WlanFreeMemory(ppInterfaceList);
				}
			}
			WlanCloseHandle(phClientHandle, IntPtr.Zero);
		}

		public int GetWLANCounter()
		{
			int result = 0;
			uint pdwNegotiatedVersion = 0u;
			IntPtr phClientHandle = IntPtr.Zero;
			if (WlanOpenHandle(2u, IntPtr.Zero, out pdwNegotiatedVersion, out phClientHandle) == 0)
			{
				IntPtr ppInterfaceList = IntPtr.Zero;
				if (WlanEnumInterfaces(phClientHandle, IntPtr.Zero, out ppInterfaceList) == 0)
				{
					result = new WLAN_INTERFACE_INFO_LIST(ppInterfaceList).dwNumberofItems;
					if (ppInterfaceList != IntPtr.Zero)
					{
						WlanFreeMemory(ppInterfaceList);
					}
				}
				WlanCloseHandle(phClientHandle, IntPtr.Zero);
			}
			return result;
		}
	}
}
namespace Clevo
{
	internal class CleDef
	{
		public enum AppSetting
		{
			ClevoID = 0,
			PowerMode = 257,
			UI_language = 258,
			ShowOSD = 259,
			UILanguageAutoDetect = 260,
			CameraStatus = 262,
			CC30AppLaunch = 263,
			Flexikey_KB = 264,
			Flexikey_Mouse = 265,
			TouchPadStatus = 266,
			Arg001SendStatus = 268,
			Event_BA_KeepBrightness = 269,
			Event_BA_KeepBattery = 270,
			ACPowerMode = 272,
			DTTStatus = 288,
			Major = 512,
			Minor = 513,
			Rev = 514,
			KBType = 516,
			KBLanguage = 517,
			SupportOverrideBootEffect = 518,
			OverrideBootEffect = 519,
			LedKBAppLaunch = 520,
			DefEffect = 528,
			DefKBSpeed = 529,
			DefKBBrightness = 530,
			DefSleepTimerTrigger = 531,
			DefSleepTimerHour = 532,
			DefSleepTimerMinute = 533,
			DefSleepTimerSecond = 534,
			DefColorRed = 535,
			DefColorGreen = 536,
			DefColorBlue = 537,
			Effect = 544,
			StaticStatus = 545,
			KBSleep = 546,
			KBBrightness = 547,
			KBSleepTimerTrigger = 548,
			KBSleepTimerHour = 549,
			KBSleepTimerMinute = 550,
			KBSleepTimerSecond = 551,
			FnRed = 557,
			FnGreen = 558,
			FnBlue = 559,
			RippleStatus = 560,
			RippleRed = 561,
			RippleGreen = 562,
			RippleBlue = 563,
			BreathStatus = 564,
			BreathRed = 565,
			BreathGreen = 566,
			BreathBlue = 567,
			BlinkStatus = 568,
			BlinkRed = 569,
			BlinkGreen = 570,
			BlinkBlue = 571,
			SnakeStatus = 572,
			SnakeRed = 573,
			SnakeGreen = 574,
			SnakeBlue = 575,
			WaveStatus = 576,
			WaveFreeze = 577,
			WaveRed = 578,
			WaveGreen = 579,
			WaveBlue = 580,
			ScanStatus = 581,
			ScanRed1 = 582,
			ScanGreen1 = 583,
			ScanBlue1 = 584,
			ScanRed2 = 585,
			ScanGreen2 = 586,
			ScanBlue2 = 587,
			RandomStatus = 588,
			RandomRed = 589,
			RandomGreen = 590,
			RandomBlue = 591,
			Status = 592,
			AllRed = 593,
			AllGreen = 594,
			AllBlue = 595,
			LeftStatus = 596,
			LeftRed = 597,
			LeftGreen = 598,
			LeftBlue = 599,
			MidStatus = 600,
			MidRed = 601,
			MidGreen = 602,
			MidBlue = 603,
			RightStatus = 604,
			RightRed = 605,
			RightGreen = 606,
			RightBlue = 607,
			TPStatus = 608,
			TPRed = 609,
			TPGreen = 610,
			TPBlue = 611,
			LogoStatus = 612,
			LogoRed = 613,
			LogoGreen = 614,
			LogoBlue = 615,
			LightBarStatus = 616,
			LightBarRed = 617,
			LightBarGreen = 618,
			LightBarBlue = 619,
			RGB15Color_index = 639,
			R0C0Red = 640,
			CPU_OC_IS_SAVED = 1568,
			CPUOC_Init = 1791,
			XTU_BUSY = 1787
		}

		public enum MessageType
		{
			System,
			Function,
			HotkeyEvent,
			WMI_Execture
		}

		public enum KbPart
		{
			all,
			left,
			mid,
			right,
			touchpad,
			none,
			volume,
			logo,
			lightbar
		}

		public enum KB_Mode
		{
			random,
			custom,
			breath,
			cycle,
			wave,
			dance,
			tempo,
			flash,
			all
		}

		public enum Kb_Cmd_Index
		{
			L_R = 1,
			L_G = 2,
			L_B = 3,
			M_R = 4,
			M_G = 5,
			M_B = 6,
			R_R = 7,
			R_G = 8,
			R_B = 9,
			TP_R = 10,
			TP_G = 11,
			TP_B = 12,
			Logo_R = 13,
			Logo_G = 14,
			Logo_B = 15,
			LightBar_R = 16,
			LightBar_G = 17,
			LightBar_B = 18,
			Left = 19,
			Mid = 20,
			Right = 21,
			Tp = 22,
			Logo = 23,
			AutoLightBar = 24,
			Status = 25,
			Brightness = 26,
			Mode = 27,
			SleepLEDTimer = 28,
			All_R = 30,
			All_G = 31,
			All_B = 32
		}

		public enum Kb_Sleep
		{
			OFF = 0,
			sec_15 = 1,
			sec_30 = 2,
			min_1 = 3,
			min_5 = 4,
			custom = 255
		}

		public enum Kb_Type
		{
			NoLed = 0,
			White = 1,
			RGB = 2,
			Perkey = 3,
			RGB15Color = 6,
			RGB15ColorCustom = 22
		}

		public enum Brightness
		{
			Off,
			Lv1,
			Lv2,
			Lv3,
			Lv4,
			Lv5
		}

		public enum HkeyTrayEvent
		{
			HKTrayOnInit = 256,
			HKTrayReady = 257,
			SituationMode = 258,
			TouchPad = 259,
			CCD = 260,
			Airplane = 261,
			FlexiKey = 262,
			CapsLk = 263,
			ScrLk = 264,
			NumLk = 265,
			Fan = 266,
			Changed = 267,
			BatteryFull = 268,
			Docking = 269,
			ACOut = 270,
			FN_3 = 271,
			KeyboardOnInit = 512,
			KeyboardReady = 513,
			KeyboardStatus = 514,
			KbBrightness = 515,
			WhiteKbBrightness = 516,
			KbStatus = 517,
			PerKbBrightness = 518,
			BatteryUtilityState = 519,
			FA_Close = 576,
			FA_Start = 577,
			FA_Connect = 578,
			FA_Disconnect = 579,
			FA_UpdateData = 580
		}

		public enum ModeType
		{
			quiet,
			pwrsaving,
			performance,
			entertainment
		}

		public enum Customer
		{
			Standard,
			Tronic5,
			MCJ,
			Seager,
			Gigabyte,
			EPSON,
			Santech,
			POSITIVO,
			NEXCO,
			HANSUNG
		}

		public enum CCToHKTray
		{
			CameraStatus = 257,
			TouchPadStatus = 258,
			MSHybridStatus = 259,
			LcdOff = 260,
			FanMode = 261,
			WinKey = 262,
			Situation = 263,
			AirplaneMode = 264,
			CapsLck = 265,
			ScrLck = 266,
			NumLck = 267,
			UpdateLiveInfoOn = 268,
			UpdateLiveInfoOff = 269,
			HeadPhone = 270,
			CcReady = 271,
			CcClose = 272,
			MemoryVoltage = 273,
			BatteryRefresh = 285,
			HeadPhonePollingOn = 288,
			HeadPhonePollingOff = 289,
			KbBrightness = 526,
			KbSpeed = 527,
			SleepLEDTimer = 528,
			KbPerkeyClearAll = 529,
			KbPerkeyBrightness = 530,
			KbPerkeyStatic = 531,
			KbPerkeyBreath = 532,
			KbPerkeyBreathRandom = 533,
			KbPerkeyBlink = 534,
			KbPerkeyBlinkRandom = 535,
			KbPerkeyWave = 536,
			KbPerkeyRandom = 537,
			KbPerkeyScan = 538,
			KbPerkeySnake = 539,
			KbPerkeyRipple = 540,
			KbPerkeyRippleRandom = 541,
			KbSendDataArray = 542,
			KbRgbMode = 543,
			KbRgbLoadDefault = 544,
			KbPerkeyReactive = 545,
			KbPerkeyReactiveRandom = 546,
			KbSelectBootEffect = 547,
			FAClose = 576,
			FAStart = 577,
			FAConnect = 578,
			FADisconnect = 579,
			FAUpdateData = 580
		}

		public enum System
		{
			WM_POWERBROADCAST = 536,
			PBT_APMSUSPEND = 4,
			PBT_APMRESUMESUSPEND = 7,
			PBT_APMRESUMEAUTOMATIC = 18,
			PBT_POWERSETTINGCHANGE = 32787,
			WM_INPUTLANGCHANGE = 81
		}

		public enum UI_Language : byte
		{
			system,
			en_us,
			en_gb,
			es,
			de,
			it,
			ja,
			ko,
			zh_cn,
			zh_tw,
			fr_fr,
			fr_ca,
			pt_br,
			pt_pt,
			tr_tr,
			th_th,
			vi_vn,
			ru,
			ja_ep
		}

		public enum LightBarEffect
		{
			staticLED = 176,
			Breath = 178,
			Blink = 179,
			ColorCycle = 180,
			Meteor = 181,
			Wave = 182,
			Ripple = 183,
			Random = 184
		}

		public enum AMDMode
		{
			Auto,
			Manual
		}

		public enum ClevoID
		{
			NH5xAx = 20720,
			NL40CU1 = 16577,
			NH5xDx = 34101,
			NH7xDx = 34102,
			NH5xDx_G = 35381,
			NH7xDx_G = 35382,
			NP5xDx = 34408,
			NV40ME_MB = 16408,
			NLxxRU = 42240,
			NLxxRU_2 = 42241,
			NLxxNU = 42496,
			NR40BU = 33320,
			L140CU = 5121,
			NS50MU = 20897,
			NS50MU_2 = 20898,
			NL40LU2 = 16593,
			PC50DS_DP_DR = 26085,
			PC50DS_DP_DR_G = 26087,
			PC70DS_DP_DR = 26597,
			PC70DS_DP_DR_G = 26599,
			X170KM_G = 30485,
			NH5xVPS_VR = 20724,
			NHxxHPQE = 20705
		}
	}
	internal class CleDef1
	{
		public enum MessageType
		{
			System,
			Function,
			HotkeyEvent,
			WMI_Execture
		}

		public enum KbPart
		{
			all,
			left,
			mid,
			right,
			touchpad,
			none,
			volume,
			logo,
			lightbar
		}

		public enum KB_Mode
		{
			random,
			custom,
			breath,
			cycle,
			wave,
			dance,
			tempo,
			flash,
			all
		}

		public enum Kb_Cmd_Index
		{
			L_R = 1,
			L_G = 2,
			L_B = 3,
			M_R = 4,
			M_G = 5,
			M_B = 6,
			R_R = 7,
			R_G = 8,
			R_B = 9,
			TP_R = 10,
			TP_G = 11,
			TP_B = 12,
			Logo_R = 13,
			Logo_G = 14,
			Logo_B = 15,
			LightBar_R = 16,
			LightBar_G = 17,
			LightBar_B = 18,
			Left = 19,
			Mid = 20,
			Right = 21,
			Tp = 22,
			Logo = 23,
			AutoLightBar = 24,
			Status = 25,
			Brightness = 26,
			Mode = 27,
			SleepLEDTimer = 28,
			All_R = 30,
			All_G = 31,
			All_B = 32
		}

		public enum Kb_Sleep
		{
			OFF = 0,
			sec_15 = 1,
			sec_30 = 2,
			min_1 = 3,
			min_5 = 4,
			custom = 255
		}

		public enum Kb_Type
		{
			NoLed = 0,
			White = 1,
			RGB = 2,
			Perkey = 3,
			RGB15Color = 6,
			RGB15ColorCustom = 22
		}

		public enum Brightness
		{
			Off,
			Lv1,
			Lv2,
			Lv3,
			Lv4,
			Lv5
		}

		public enum HkeyTrayEvent
		{
			HKTrayOnInit = 256,
			HKTrayReady = 257,
			SituationMode = 258,
			TouchPad = 259,
			CCD = 260,
			Airplane = 261,
			FlexiKey = 262,
			CapsLk = 263,
			ScrLk = 264,
			NumLk = 265,
			Fan = 266,
			Changed = 267,
			BatteryFull = 268,
			Docking = 269,
			ACOut = 270,
			FN_3 = 271,
			KeyboardOnInit = 512,
			KeyboardReady = 513,
			KeyboardStatus = 514,
			KbBrightness = 515,
			WhiteKbBrightness = 516,
			KbStatus = 517,
			PerKbBrightness = 518,
			FA_Close = 576,
			FA_Start = 577,
			FA_Connect = 578,
			FA_Disconnect = 579,
			FA_UpdateData = 580
		}

		public enum CCToHKTray
		{
			CameraStatus = 257,
			TouchPadStatus = 258,
			MSHybridStatus = 259,
			LcdOff = 260,
			FanMode = 261,
			WinKey = 262,
			Situation = 263,
			AirplaneMode = 264,
			CapsLck = 265,
			ScrLck = 266,
			NumLck = 267,
			UpdateLiveInfoOn = 268,
			UpdateLiveInfoOff = 269,
			HeadPhone = 270,
			CcReady = 271,
			CcClose = 272,
			MemoryVoltage = 273,
			BatteryRefresh = 285,
			HeadPhonePollingOn = 288,
			HeadPhonePollingOff = 289,
			KbBrightness = 526,
			KbSpeed = 527,
			SleepLEDTimer = 528,
			KbPerkeyClearAll = 529,
			KbPerkeyBrightness = 530,
			KbPerkeyStatic = 531,
			KbPerkeyBreath = 532,
			KbPerkeyBreathRandom = 533,
			KbPerkeyBlink = 534,
			KbPerkeyBlinkRandom = 535,
			KbPerkeyWave = 536,
			KbPerkeyRandom = 537,
			KbPerkeyScan = 538,
			KbPerkeySnake = 539,
			KbPerkeyRipple = 540,
			KbPerkeyRippleRandom = 541,
			KbSendDataArray = 542,
			KbRgbMode = 543,
			KbRgbLoadDefault = 544,
			KbPerkeyReactive = 545,
			KbPerkeyReactiveRandom = 546,
			KbSelectBootEffect = 547,
			FAClose = 576,
			FAStart = 577,
			FAConnect = 578,
			FADisconnect = 579,
			FAUpdateData = 580
		}

		public enum AppSetting
		{
			Major = 512,
			Minor = 513,
			Rev = 514,
			KBType = 516,
			KBLanguage = 517,
			SupportOverrideBootEffect = 518,
			OverrideBootEffect = 519,
			AppLaunch = 520,
			DefEffect = 528,
			DefKBSpeed = 529,
			DefKBBrightness = 530,
			DefSleepTimerTrigger = 531,
			DefSleepTimerHour = 532,
			DefSleepTimerMinute = 533,
			DefSleepTimerSecond = 534,
			DefColorRed = 535,
			DefColorGreen = 536,
			DefColorBlue = 537,
			Effect = 544,
			StaticStatus = 545,
			KBSleep = 546,
			KBBrightness = 547,
			KBSleepTimerTrigger = 548,
			KBSleepTimerHour = 549,
			KBSleepTimerMinute = 550,
			KBSleepTimerSecond = 551,
			RippleStatus = 560,
			RippleRed = 561,
			RippleGreen = 562,
			RippleBlue = 563,
			BreathStatus = 564,
			BreathRed = 565,
			BreathGreen = 566,
			BreathBlue = 567,
			BlinkStatus = 568,
			BlinkRed = 569,
			BlinkGreen = 570,
			BlinkBlue = 571,
			Status = 592,
			AllRed = 593,
			AllGreen = 594,
			AllBlue = 595,
			LeftStatus = 596,
			LeftRed = 597,
			LeftGreen = 598,
			LeftBlue = 599,
			MidStatus = 600,
			MidRed = 601,
			MidGreen = 602,
			MidBlue = 603,
			RightStatus = 604,
			RightRed = 605,
			RightGreen = 606,
			RightBlue = 607,
			TPStatus = 608,
			TPRed = 609,
			TPGreen = 610,
			TPBlue = 611,
			LogoStatus = 612,
			LogoRed = 613,
			LogoGreen = 614,
			LogoBlue = 615,
			LightBarStatus = 616,
			LightBarRed = 617,
			LightBarGreen = 618,
			LightBarBlue = 619,
			R0C0Red = 640
		}
	}
}
namespace FnKey
{
	internal class Arg001Event
	{
		private struct ACPI_HSA_INPUT
		{
			public Guid MethodGuid;

			public ulong MethodRevision;

			public ulong MethodNameAsUlong;

			public ulong FunctionIndex;

			public ulong FunctionParameter;
		}

		[StructLayout(LayoutKind.Explicit)]
		public struct ACPI_METHOD_ARGUMENT_V1
		{
			[FieldOffset(0)]
			public ushort Type;

			[FieldOffset(4)]
			public ushort DataLength;

			[FieldOffset(8)]
			public long length;

			[FieldOffset(16)]
			public byte[] data;
		}

		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto, Pack = 1)]
		private struct DEVICE_DATA
		{
			public bool HandlesOpen;

			public int DeviceHandle;

			public char DevicePath;

			public IntPtr HsaEvent;

			public bool Waiting;

			public int NotifyValue;
		}

		private struct ACPI_HSA_WAIT_EVENT
		{
			public IntPtr HsaEvent;
		}

		public readonly BackgroundWorker backgroundWorker1 = new BackgroundWorker();

		private EventLog outlog;

		private const uint CTLCODE = 3673498752u;

		private const uint IOCTL_ACPIBIOS_READ_METHOD = 3286016u;

		private const uint IOCTL_ACPIBIOS_WAIT_EVENT = 3286020u;

		private const uint IOCTL_ACPIBIOS_GET_NOTIFY_VALUE = 3286024u;

		private static Guid DEVINTERFACE_ACPI_BRIDGE = new Guid("86994c74-ad43-4812-b7e7-0c420b5c5fd7");

		private static Guid ACPIBIOS_READ = new Guid("93F224E4-FBDC-4BBF-ADD6-DB71BDC0AFAD");

		private static Guid ACPIBIOS_WRITE = new Guid("0B6D7934-1EB5-453E-5825-D945072A45AA");

		private static Guid ACPIBIOS_EVENT = new Guid("6076EF27-160E-4686-35E5-924A50B4DEAA");

		private const uint INFINITE = uint.MaxValue;

		private const uint WAIT_ABANDONED = 128u;

		private const uint WAIT_OBJECT_0 = 0u;

		private const uint WAIT_TIMEOUT = 258u;

		private DEVICE_DATA deviceData;

		private ACPI_HSA_WAIT_EVENT HsaWaitEvent;

		private IntPtr hdl;

		[DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
		private static extern IntPtr CreateFile(string filename, FileAccess access, FileShare sharing, IntPtr SecurityAttributes, FileMode mode, FileOptions options, IntPtr template);

		[DllImport("kernel32.dll", EntryPoint = "DeviceIoControl", SetLastError = true)]
		private static extern int DeviceIoControl1(IntPtr hDevice, uint dwIoControlCode, ref ACPI_HSA_WAIT_EVENT _HSA_WAIT_EVENT, int nInBufferSize, byte[] lpOutbuffer, uint nOutBufferSize, ref uint lpByteReturned, IntPtr lpOverlapped);

		[DllImport("kernel32.dll", EntryPoint = "DeviceIoControl", SetLastError = true)]
		private static extern int DeviceIoControl2(IntPtr hDevice, uint dwIoControlCode, int tmp, int nInBufferSize, ref long lpOutbuffer, uint nOutBufferSize, ref uint lpByteReturned, IntPtr lpOverlapped);

		[DllImport("kernel32.dll", SetLastError = true)]
		private static extern uint WaitForSingleObject(IntPtr hHandle, uint dwMilliseconds);

		[DllImport("kernel32.dll")]
		public static extern bool ResetEvent(IntPtr hEvent);

		[DllImport("kernel32.dll")]
		private static extern void CloseHandle(IntPtr hdl);

		[DllImport("kernel32.dll")]
		private static extern bool GetHandleInformation(IntPtr hdl, ref int lpdwFlags);

		[DllImport("kernel32.dll")]
		private static extern IntPtr CreateEvent(IntPtr lpEventAttributes, bool bManualReset, bool bInitialState, string lpName);

		public Arg001Event()
		{
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Expected Obj, but got Unknown
			outlog = new EventLog();
			try
			{
				outlog.Source = "PowerBIOSServer_Out";
				outlog.Log = "OutLog";
			}
			catch (Exception ex)
			{
				outlog.WriteEntry(ex.Message);
			}
			backgroundWorker1.RunWorkerAsync();
			backgroundWorker1.DoWork += backgroundWorker1_DoWork;
		}

		private void backgroundWorker1_DoWork(object sender, DoWorkEventArgs e)
		{
			if (backgroundWorker1.CancellationPending)
			{
				e.Cancel = true;
			}
			BackgroundWorker worker = (BackgroundWorker)sender;
			DoEventWork(worker, e);
		}

		private void DoEventWork(BackgroundWorker worker, DoWorkEventArgs e)
		{
			uint nOutBufferSize = 256u;
			uint lpByteReturned = 0u;
			hdl = CreateFile("\\\\?\\ACPI#CLV0001#1#{86994c74-ad43-4812-b7e7-0c420b5c5fd7}", FileAccess.ReadWrite, FileShare.None, IntPtr.Zero, FileMode.Open, FileOptions.None, IntPtr.Zero);
			if (hdl == (IntPtr)(-1))
			{
				throw new Win32Exception();
			}
			try
			{
				deviceData = default;
				deviceData.Waiting = false;
				deviceData.HsaEvent = IntPtr.Zero;
				deviceData.NotifyValue = 0;
				HsaWaitEvent.HsaEvent = CreateEvent(IntPtr.Zero, bManualReset: true, bInitialState: false, null);
				DeviceIoControl1(hdl, 3286020u, ref HsaWaitEvent, Marshal.SizeOf(typeof(ACPI_HSA_WAIT_EVENT)), null, nOutBufferSize, ref lpByteReturned, IntPtr.Zero);
				while (true)
				{
					Console.WriteLine("wait=" + WaitForSingleObject(HsaWaitEvent.HsaEvent, uint.MaxValue));
					ResetEvent(HsaWaitEvent.HsaEvent);
					long lpOutbuffer = 0L;
					DeviceIoControl2(hdl, 3286024u, 0, 0, ref lpOutbuffer, 8u, ref lpByteReturned, IntPtr.Zero);
					Console.WriteLine(lpOutbuffer);
					outlog.WriteEntry("Arg001^" + lpOutbuffer);
				}
			}
			finally
			{
				CloseHandle(hdl);
			}
		}
	}
	internal class CallingVariations
	{
		private enum PowerDataAccessor : uint
		{
			ACCESS_AC_POWER_SETTING_INDEX = 0u,
			ACCESS_DC_POWER_SETTING_INDEX = 1u,
			ACCESS_SCHEME = 16u,
			ACCESS_SUBGROUP = 17u,
			ACCESS_INDIVIDUAL_SETTING = 18u,
			ACCESS_ACTIVE_SCHEME = 19u,
			ACCESS_CREATE_SCHEME = 20u
		}

		public struct NtPowerInformation
		{
			public int AcOnLine;

			public int BatteryPresent;

			public int Charging;

			public int Discharging;

			public int MaxCapacity;

			public int RemainingCapacity;
		}

		public const int MOUSEEVENTF_LEFTDOWN = 2;

		public const int MOUSEEVENTF_LEFTUP = 4;

		public const int MOUSEEVENTF_MIDDLEDOWN = 32;

		public const int MOUSEEVENTF_MIDDLEUP = 64;

		public const int MOUSEEVENTF_MOVE = 1;

		public const int MOUSEEVENTF_ABSOLUTE = 32768;

		public const int MOUSEEVENTF_RIGHTDOWN = 8;

		public const int MOUSEEVENTF_RIGHTUP = 16;

		[DllImport("GetProductdll.dll")]
		public static extern int GetProductID_PCI();

		[DllImport("GetProductdll.dll")]
		public static extern int GetDocking();

		[DllImport("GetProductdll.dll")]
		public static extern int GetCCD();

		[DllImport("wlandll.dll")]
		public static extern int setwlan(int data);

		[DllImport("wlandll.dll")]
		public static extern int getwlan();

		[DllImport("AudioControlDLL.dll")]
		public static extern void CloseAdu();

		[DllImport("AudioControlDLL.dll")]
		public static extern int OpenAdu();

		[DllImport("AudioControlDLL.dll")]
		public static extern int GetMute();

		[DllImport("AudioControlDLL.dll")]
		public static extern int SetMute(int State);

		[DllImport("AudioControlDLL.dll")]
		public static extern int GetVolume();

		[DllImport("AudioControlDLL.dll")]
		public static extern int SetVolume(int volume);

		[DllImport("kernel32.dll")]
		public static extern void Sleep(long dwMilliseconds);

		[DllImport("kernel32", EntryPoint = "GetModuleHandleA")]
		public static extern int GetModuleHandle(string lpModuleName);

		[DllImport("User32")]
		public static extern long GetDesktopWindow();

		[DllImport("user32")]
		public static extern long SetForegroundWindow(long hWnd);

		[DllImport("user32")]
		public static extern long GetForegroundWindow();

		[DllImport("user32.dll")]
		public static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

		[DllImport("brightness.dll")]
		public static extern bool SetBrightness(int Brightness);

		[DllImport("brightness.dll")]
		public static extern int GetBrightness();

		[DllImport("brightnessGPU.dll")]
		public static extern bool SetBrightnessGPU(int Brightness);

		[DllImport("brightnessGPU.dll")]
		public static extern int GetBrightnessGPU();

		[DllImport("powerlife.dll")]
		public static extern int UMAModeExist();

		[DllImport("powerlife.dll")]
		public static extern int x72Special();

		[DllImport("powerlife.dll")]
		public static extern int GetVideoTimeoutAC(int p1);

		[DllImport("powerlife.dll")]
		public static extern int CreatePowerPlan();

		[DllImport("powerlife.dll")]
		public static extern void DeletePowerPlan();

		[DllImport("powerlife.dll")]
		public static extern int SetVideoTimeoutAC(int p1, int p2);

		[DllImport("powerlife.dll")]
		public static extern int SetHDDTimeoutAC(int p1, int p2);

		[DllImport("powerlife.dll", EntryPoint = "#21")]
		public static extern byte GetActivePowerPlan();

		[DllImport("powerlife.dll", EntryPoint = "#22")]
		public static extern void SetActivePowerPlan(int p1);

		[DllImport("powerlife.dll", EntryPoint = "#43")]
		public static extern Guid GetActivePowerPlanGUID();

		[DllImport("powerlife.dll", EntryPoint = "#44")]
		public static extern int SetActivePowerPlanGUID(Guid p1);

		[DllImport("powerlife.dll", EntryPoint = "#25")]
		public static extern NtPowerInformation GetNtPowerInformation();

		[DllImport("powerlife.dll", EntryPoint = "#29")]
		public static extern byte GetLIDACTIONAC(byte p1);

		[DllImport("powerlife.dll", EntryPoint = "#30")]
		public static extern byte GetLIDACTIONDC(byte p1);

		[DllImport("powerlife.dll", EntryPoint = "#32")]
		public static extern byte GetPBUTTONACTIONAC(byte p1);

		[DllImport("powerlife.dll", EntryPoint = "#33")]
		public static extern byte GetPBUTTONACTIONDC(byte p1);

		[DllImport("powerlife.dll", EntryPoint = "#34")]
		public static extern byte GetSBUTTONACTIONAC(byte p1);

		[DllImport("powerlife.dll", EntryPoint = "#35")]
		public static extern byte GetSBUTTONACTIONDC(byte p1);

		[DllImport("powerlife.dll", EntryPoint = "#31")]
		public static extern void MySystemShutDown(int p1);

		[DllImport("powerlife.dll", EntryPoint = "#36")]
		public static extern byte SetACBrightness(int p1);

		[DllImport("powerlife.dll", EntryPoint = "#37")]
		public static extern byte GetACBrightness(int p1);

		[DllImport("powerlife.dll", EntryPoint = "#39")]
		public static extern byte SetDCBrightness(int p1);

		[DllImport("powerlife.dll", EntryPoint = "#40")]
		public static extern byte GetDCBrightness(int p1);

		[DllImport("powerlife.dll", EntryPoint = "#38")]
		public static extern byte ReloadActivePowerPlan();

		[DllImport("powerlife.dll", EntryPoint = "#41")]
		public static extern byte SetUSB(int a);

		[DllImport("powerlife.dll")]
		public static extern int SetVideoDimAC(int p1, int p2);

		[DllImport("powerlife.dll")]
		public static extern int SetVideoDimDC(int p1, int p2);

		[DllImport("powerlife.dll")]
		public static extern int P270_ASPM_Fix();

		[DllImport("powerlife.dll")]
		public static extern int Set_ASPM(int status);

		[DllImport("powerlife.dll")]
		public static extern int Set_ASPMEx(int status, int PowerMode);

		[DllImport("powerlife.dll")]
		public static extern int SetLowBatteryLevel(int value);

		[DllImport("powerlife.dll")]
		public static extern int SetCriticalBatteryLevel(int value);

		[DllImport("powerlife.dll")]
		public static extern int SetReservelBatteryLevel(int value);

		[DllImport("powerlife.dll")]
		public static extern int SetACCriticalBatteryDoNothing();

		[DllImport("powerlife.dll")]
		public static extern void SetCriticalBatteryAction(int value);

		[DllImport("powerlife.dll")]
		public static extern void SetCriticalBatteryActionWithGuid(int action, Guid guid);

		[DllImport("powerlife.dll")]
		public static extern void SetSleepTimeoutAC(int Number, short value);

		[DllImport("powerlife.dll")]
		public static extern void SetSleepTimeoutDC(int Number, short value);

		[DllImport("powerlife.dll")]
		public static extern void SetModernStandbyConnectivityInStandby(int status);

		[DllImport("powerlife.dll")]
		public static extern void SetVideoTimeoutAC(int Number, short value);

		[DllImport("powerlife.dll")]
		public static extern void SetVideoTimeoutDC(int Number, short value);

		[DllImport("audio10ec.dll")]
		public static extern bool pc_beep_Mute(bool p1);

		[DllImport("user32", CharSet = CharSet.Ansi, ExactSpelling = true, SetLastError = true)]
		public static extern void mouse_event(long dwFlags, long dx, long dy, long cButtons, long dwExtraInfo);

		[DllImport("ecview.dll", EntryPoint = "#16")]
		public static extern void SetP18Mute(int a);

		[DllImport("ecview.dll", EntryPoint = "#17")]
		public static extern void SetP18Volume(int a);

		[DllImport("THXDll.dll")]
		public static extern int GetTHXMaster();

		[DllImport("THXDll.dll")]
		public static extern int SetTHXMaster(int data);

		[DllImport("Monitor.dll")]
		public static extern bool Mode();

		[DllImport("DeviceInfo.dll")]
		public static extern int GetBT();

		[DllImport("DeviceInfo.dll")]
		public static extern int Get3G();

		[DllImport("powrprof.dll", SetLastError = true)]
		private static extern uint PowerEnumerate(IntPtr RootPowerKey, IntPtr SchemeGuid, IntPtr SubGroupOfPowerSettingsGuid, PowerDataAccessor AccessFlags, uint Index, IntPtr Buffer, ref uint BufferSize);

		public static void Reboot()
		{
		}

		public static string GetOSArchitecture()
		{
			return null;
		}

		public static string GetCustomerProductName()
		{
			return null;
		}

		public static int GetClevoProductID()
		{
			return GetProductID_PCI();
		}

		public static List<Guid> ListAllPowerScheme()
		{
			List<Guid> list = new List<Guid>();
			uint BufferSize = 16u;
			uint num = 0u;
			for (uint num2 = 0u; num2 == 0; num++)
			{
				IntPtr intPtr = Marshal.AllocHGlobal((int)BufferSize);
				try
				{
					num2 = PowerEnumerate(IntPtr.Zero, IntPtr.Zero, IntPtr.Zero, PowerDataAccessor.ACCESS_SCHEME, num, intPtr, ref BufferSize);
					switch (num2)
					{
					case 259u:
						break;
					default:
						throw new COMException("Error occurred while enumerating power schemes. Win32 error code: " + num2);
					case 0u:
					{
						Guid item = (Guid)Marshal.PtrToStructure(intPtr, typeof(Guid));
						list.Add(item);
						continue;
					}
					}
				}
				finally
				{
					Marshal.FreeHGlobal(intPtr);
				}
				break;
			}
			return list;
		}
	}
	internal class clevo_AMD_dll
	{
		[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
		private delegate int GetBaseFamily(ref uint data);

		[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
		private delegate int GetFusedEDCLimit(ref uint data);

		[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
		private delegate int GetFusedTDCLimit(ref uint data);

		[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
		private delegate int GetFusedPPTLimit(ref uint data);

		[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
		private delegate int SetPPTLimit(uint data);

		[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
		private delegate int SetTDCLimit(uint data);

		[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
		private delegate int SetEDCLimit(uint data);

		[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
		private delegate int SetPowerConsumption(uint PPT, uint TDC, uint EDC);

		[DllImport("kernel32.dll")]
		public static extern IntPtr LoadLibrary(string dllToLoad);

		[DllImport("kernel32.dll")]
		public static extern IntPtr GetProcAddress(IntPtr hModule, string procedureName);

		[DllImport("kernel32.dll")]
		public static extern bool FreeLibrary(IntPtr hModule);

		public int clevo_SetPowerConsumption(uint PPT, uint TDC, uint EDC)
		{
			IntPtr hModule = LoadLibrary("ryzen.dll");
			int result = ((SetPowerConsumption)Marshal.GetDelegateForFunctionPointer(GetProcAddress(hModule, "SetPowerConsumption"), typeof(SetPowerConsumption)))(PPT, TDC, EDC);
			FreeLibrary(hModule);
			return result;
		}

		public int clevo_SetPPTLimit(uint data)
		{
			IntPtr hModule = LoadLibrary("ryzen.dll");
			int result = ((SetPPTLimit)Marshal.GetDelegateForFunctionPointer(GetProcAddress(hModule, "SetPPTLimit"), typeof(SetPPTLimit)))(data);
			FreeLibrary(hModule);
			return result;
		}

		public int clevo_SetTDCLimit(uint data)
		{
			IntPtr hModule = LoadLibrary("ryzen.dll");
			int result = ((SetTDCLimit)Marshal.GetDelegateForFunctionPointer(GetProcAddress(hModule, "SetTDCLimit"), typeof(SetTDCLimit)))(data);
			FreeLibrary(hModule);
			return result;
		}

		public int clevo_SetEDCLimit(uint data)
		{
			IntPtr hModule = LoadLibrary("ryzen.dll");
			int result = ((SetEDCLimit)Marshal.GetDelegateForFunctionPointer(GetProcAddress(hModule, "SetEDCLimit"), typeof(SetEDCLimit)))(data);
			FreeLibrary(hModule);
			return result;
		}

		public int clevo_GetBaseFamily(ref uint data)
		{
			IntPtr hModule = LoadLibrary("ryzen.dll");
			int result = ((GetBaseFamily)Marshal.GetDelegateForFunctionPointer(GetProcAddress(hModule, "GetBaseFamily"), typeof(GetBaseFamily)))(ref data);
			FreeLibrary(hModule);
			return result;
		}

		public int clevo_GetFusedPPTLimit(ref uint data)
		{
			IntPtr hModule = LoadLibrary("ryzen.dll");
			int result = ((GetFusedPPTLimit)Marshal.GetDelegateForFunctionPointer(GetProcAddress(hModule, "GetFusedPPTLimit"), typeof(GetFusedPPTLimit)))(ref data);
			FreeLibrary(hModule);
			return result;
		}

		public int clevo_GetFusedTDCLimit(ref uint data)
		{
			IntPtr hModule = LoadLibrary("ryzen.dll");
			int result = ((GetFusedTDCLimit)Marshal.GetDelegateForFunctionPointer(GetProcAddress(hModule, "GetFusedTDCLimit"), typeof(GetFusedTDCLimit)))(ref data);
			FreeLibrary(hModule);
			return result;
		}

		public int clevo_GetFusedEDCLimit(ref uint data)
		{
			IntPtr hModule = LoadLibrary("ryzen.dll");
			int result = ((GetFusedEDCLimit)Marshal.GetDelegateForFunctionPointer(GetProcAddress(hModule, "GetFusedEDCLimit"), typeof(GetFusedEDCLimit)))(ref data);
			FreeLibrary(hModule);
			return result;
		}
	}
	public class DCHU
	{
		public readonly BackgroundWorker backgroundWorker1 = new BackgroundWorker();

		private EventLog inlog;

		private EventLog outlog;

		[DllImport("InsydeDCHU.dll")]
		public static extern int GetDCHU_Data_Integer(int command, ref int data);

		[DllImport("InsydeDCHU.dll")]
		public static extern int SetDCHU_Data(int command, byte[] buffer, int length);

		[DllImport("InsydeDCHU.dll")]
		public static extern int SetDCHU_DataEx(int command, byte[] buffer, int length, ref byte OutputBuffer);

		[DllImport("InsydeDCHU.dll")]
		public static extern int GetDCHU_Data_Buffer(int command, ref byte buffer);

		[DllImport("InsydeDCHU.dll")]
		public static extern int ReadAppSettings(int page, int offset, int length, ref byte buffer);

		[DllImport("InsydeDCHU.dll")]
		public static extern int WriteAppSettings(int page, int offset, int length, ref byte buffer);

		public DCHU()
		{
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Expected Obj, but got Unknown
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Expected Obj, but got Unknown
			inlog = new EventLog();
			outlog = new EventLog();
			try
			{
				outlog.Source = "PowerBIOSServer_Out";
				outlog.Log = "OutLog";
				inlog.Source = "PowerBiosServerSource";
				inlog.Log = "PowerBiosServerLog";
			}
			catch (Exception ex)
			{
				outlog.WriteEntry(ex.Message);
			}
		}

		public int GetWMI(int command)
		{
			int data = 0;
			try
			{
				GetDCHU_Data_Integer(command, ref data);
				DebugLog.WriteDbgLog2Outlog("Get WMI=" + command + "  Data=" + data);
			}
			catch
			{
			}
			return data;
		}

		public byte[] ReadAppSettings(int page, int offset, int length)
		{
			byte[] array = new byte[length];
			try
			{
				ReadAppSettings(page, offset, length, ref array[0]);
			}
			catch
			{
			}
			return array;
		}

		public int WriteAppSettings(int page, int offset, int length, byte[] buffer)
		{
			try
			{
				return WriteAppSettings(page, offset, length, ref buffer[0]);
			}
			catch
			{
				return 0;
			}
		}

		public int SetWMI(int command, uint data)
		{
			byte[] array = new byte[256];
			try
			{
				array = BitConverter.GetBytes(data);
				SetDCHU_Data(command, array, array.Length);
				DebugLog.WriteDbgLog2Outlog("Set WMI=" + command + "  Data=" + data);
			}
			catch
			{
				return 0;
			}
			return 1;
		}

		public int SetWMI(int command, int SubCommand, uint data)
		{
			byte[] array = new byte[256];
			try
			{
				array = BitConverter.GetBytes(data);
				array[3] = Convert.ToByte(SubCommand);
				SetDCHU_Data(command, array, array.Length);
				DebugLog.WriteDbgLog2Outlog("Set WMI=" + command + "  SubCMD=" + SubCommand + "  Data=" + data);
			}
			catch
			{
				return 0;
			}
			return 1;
		}

		public byte[] GetWMIPackage(int command)
		{
			byte[] array = new byte[256];
			try
			{
				int dCHU_Data_Buffer = GetDCHU_Data_Buffer(command, ref array[0]);
				DebugLog.WriteDbgLog2Outlog("GetWMI Package CMD=" + command + "  result=" + dCHU_Data_Buffer);
			}
			catch
			{
			}
			return array;
		}

		public int SetWMIPackage(int command, byte[] buffer)
		{
			int num = 0;
			try
			{
				num = SetDCHU_Data(command, buffer, buffer.Length);
				DebugLog.WriteDbgLog2Outlog("SetWMI Package CMD=" + command);
				return num;
			}
			catch
			{
				return 0;
			}
		}

		public void SetH2RAM(uint Index, uint Data, uint Mask)
		{
			uint num = 0u;
			SetWMI(107, Index);
			num = GetWMIPackage(115)[0];
			uint num2 = 0u;
			if (Data == 0)
			{
				num2 = num & ~Mask;
			}
			else
			{
				uint num3 = 0u;
				Mask = ~Mask;
				num3 = num & Mask;
				num2 = Data | num3;
			}
			SetWMI(117, num2);
		}

		public uint GetH2RAM(uint Index)
		{
			SetWMI(107, Index);
			return GetWMIPackage(115)[0];
		}

		public byte[] Read_ECRAM(uint index, byte length)
		{
			byte[] array = new byte[256];
			byte[] o_buffer = new byte[256];
			byte[] array2 = new byte[length];
			array[0] = 1;
			array[1] = (byte)((index >> 8) & 0xFF);
			array[2] = (byte)(index & 0xFF);
			array[3] = length;
			array[4] = 0;
			array[5] = 0;
			array[6] = 177;
			SetWMIPackageEx(4, array, ref o_buffer);
			for (int i = 0; i < length; i++)
			{
				array2[i] = o_buffer[1 + i];
			}
			return array2;
		}

		public void Write_ECRAM(uint index, uint Data, uint Mask)
		{
			byte[] array = Read_ECRAM(index, 2);
			uint num = (uint)((array[0] + (array[1] << 8)) | Data);
			uint num2 = ~Mask | Data;
			num &= num2;
			byte[] array2 = new byte[256];
			byte[] o_buffer = new byte[256];
			array2[0] = 1;
			array2[1] = (byte)((index >> 8) & 0xFF);
			array2[2] = (byte)(index & 0xFF);
			array2[3] = 1;
			array2[4] = (byte)(num & 0xFF);
			array2[5] = (byte)(num >> 8);
			array2[6] = 178;
			SetWMIPackageEx(4, array2, ref o_buffer);
		}

		public int SetWMIPackageEx(int command, byte[] buffer, ref byte[] o_buffer)
		{
			int num = 0;
			try
			{
				_ = new byte[256];
				return SetDCHU_DataEx(command, buffer, 256, ref o_buffer[0]);
			}
			catch
			{
				return 0;
			}
		}

		public string GetECVersion()
		{
			byte[] array = new byte[256];
			byte[] o_buffer = new byte[256];
			byte[] array2 = new byte[24];
			array[0] = 1;
			array[1] = 0;
			array[2] = 0;
			array[3] = 0;
			array[4] = 0;
			array[5] = 0;
			array[6] = 222;
			SetWMIPackageEx(4, array, ref o_buffer);
			array[0] = 1;
			array[1] = 1;
			array[2] = 0;
			array[3] = 0;
			array[4] = 0;
			array[5] = 0;
			array[6] = 222;
			SetWMIPackageEx(4, array, ref o_buffer);
			array2[0] = o_buffer[1];
			array2[1] = o_buffer[2];
			array2[2] = o_buffer[3];
			array2[3] = o_buffer[4];
			array2[4] = o_buffer[5];
			array[0] = 1;
			array[1] = 2;
			array[2] = 0;
			array[3] = 0;
			array[4] = 0;
			array[5] = 0;
			array[6] = 222;
			SetWMIPackageEx(4, array, ref o_buffer);
			array2[5] = o_buffer[1];
			array2[6] = o_buffer[2];
			array2[7] = o_buffer[3];
			array2[8] = o_buffer[4];
			array2[9] = o_buffer[5];
			array[0] = 1;
			array[1] = 3;
			array[2] = 0;
			array[3] = 0;
			array[4] = 0;
			array[5] = 0;
			array[6] = 222;
			SetWMIPackageEx(4, array, ref o_buffer);
			array2[10] = o_buffer[1];
			array2[11] = o_buffer[2];
			array2[12] = o_buffer[3];
			array2[13] = o_buffer[4];
			array2[14] = o_buffer[5];
			return ("1." + Encoding.ASCII.GetString(array2)).Split(new char[1] { '$' })[0].Trim(new char[1]);
		}

		public void GetECoff()
		{
			byte[] array = new byte[3];
			array = Read_ECRAM(1585u, 3);
			DebugLog.WriteDbgLog2Outlog("EC GetOff\n0x631 Data=0x" + Convert.ToString(array[0], 16) + "\n0x632 Data= 0x" + Convert.ToString(array[1], 16) + "\n0x633 Data=0x" + Convert.ToString(array[2], 16));
		}
	}
	internal class DebugLog
	{
		public static void WriteDbgLog2Outlog(string log)
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			if (EventLog.Exists("OutLog"))
			{
				new EventLog
				{
					Source = "PowerBIOSServer_Out",
					Log = "OutLog"
				}.WriteEntry(log);
			}
		}

		public static void WriteDbgLog2Inlog(string log)
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			if (EventLog.Exists("PowerBiosServerLog"))
			{
				new EventLog
				{
					Source = "PowerBiosServerSource",
					Log = "PowerBiosServerLog"
				}.WriteEntry(log);
			}
		}
	}
	public class AirplaneMode
	{
		private bool Disable_Airplane;

		private RegistryMonitor registryMonitor;

		public AirplaneMode()
		{
			InitAirPlaneLed();
			string name = "HKEY_LOCAL_MACHINE\\SYSTEM\\CurrentControlSet\\Control\\RadioManagement\\SystemRadioState";
			registryMonitor = new RegistryMonitor(name);
			registryMonitor.RegChanged += OnRegChanged;
			registryMonitor.Error += OnError;
			registryMonitor.Start();
		}

		public void InitAirPlaneLed()
		{
			if (!CheckWirelessDevice())
			{
				Global.features.SetAirplaneHotkey(0);
				DebugLog.WriteDbgLog2Outlog("DisabletAirplaneMode");
				Global.dchu.SetWMI(121, 26, 0u);
				return;
			}
			Global.features.SetAirplaneHotkey(1);
			DebugLog.WriteDbgLog2Outlog("SetAirplaneMode");
			byte[] array = new byte[4];
			if ((int)Registry.GetValue("HKEY_LOCAL_MACHINE\\SYSTEM\\CurrentControlSet\\Control\\RadioManagement\\SystemRadioState", "", 0) == 1)
			{
				Global.dchu.SetWMI(121, 26, 1u);
				array[1] = 1;
			}
			else
			{
				Global.dchu.SetWMI(121, 26, 0u);
				array[1] = 0;
			}
		}

		private void StopRegistryMonitor()
		{
			if (registryMonitor != null)
			{
				registryMonitor.Stop();
				registryMonitor.RegChanged -= OnRegChanged;
				registryMonitor.Error -= OnError;
				registryMonitor = null;
			}
		}

		private void OnRegChanged(object sender, EventArgs e)
		{
			InitAirPlaneLed();
		}

		private void OnError(object sender, ErrorEventArgs e)
		{
			StopRegistryMonitor();
		}

		public bool CheckWirelessDevice()
		{
			try
			{
				if (new wifi().GetWLANCounter() == 0)
				{
					Disable_Airplane = true;
					return false;
				}
				Disable_Airplane = false;
				return true;
			}
			catch
			{
				Disable_Airplane = true;
				return false;
			}
		}
	}
	public abstract class BaseKB
	{
		private const int PAGE_SIZE = 256;

		private byte[] _wmi13;

		private int _overridebooteffect;

		private int _sleepTimer;

		private int _sleepTimerTirgger;

		public int OverrideBootEffect
		{
			get
			{
				return _overridebooteffect;
			}
			set
			{
				if (!_overridebooteffect.Equals(value))
				{
					InsydeAcpiProt.WriteAcpiOverrideBootEffect(value);
					WriteLog(_overridebooteffect, value, "OverrideBootEffect");
					_overridebooteffect = value;
				}
			}
		}

		public int SleepTimer
		{
			get
			{
				return _sleepTimer;
			}
			set
			{
				if (!_sleepTimer.Equals(value))
				{
					InsydeAcpiProt.WriteAcpiSleepTimer(value);
					WriteLog(_sleepTimer, value, "SleepTimer");
					_sleepTimer = value;
				}
			}
		}

		public int SleepTimerTrigger
		{
			get
			{
				return _sleepTimerTirgger;
			}
			set
			{
				if (!_sleepTimerTirgger.Equals(value))
				{
					InsydeAcpiProt.WriteAcpiSleepTimerTrigger(value);
					WriteLog(_sleepTimerTirgger, value, "SleepTimerTrigger");
					_sleepTimerTirgger = value;
				}
			}
		}

		private void GetWmi13()
		{
			int data = 90;
			InsydeAcpiProt.GetDCHU_Data_Integer(70, ref data);
			_wmi13 = new byte[256];
			InsydeAcpiProt.GetDCHU_Data_Buffer(13, ref _wmi13[0]);
		}

		public void CopyWmi13(ref byte[] _copy)
		{
			if (_wmi13 == null)
			{
				GetWmi13();
			}
			Array.Copy(_wmi13, _copy, 256);
		}

		public int GetKBType()
		{
			if (_wmi13 == null)
			{
				GetWmi13();
			}
			if (_wmi13[15] == 3 || _wmi13[15] == 19 || _wmi13[15] == 35 || _wmi13[15] == 51 || _wmi13[15] == 243)
			{
				return 3;
			}
			return _wmi13[15];
		}

		public void WriteKBTypeToReg()
		{
			if (_wmi13 != null)
			{
				int offset = 4;
				int length = 1;
				InsydeAcpiProt.WriteAppSettings(2, offset, length, ref (new byte[1] { (byte)GetKBType() })[0]);
			}
		}

		public int ReadKBTypeFromReg()
		{
			int offset = 4;
			int num = 1;
			byte[] array = new byte[num];
			InsydeAcpiProt.ReadAppSettings(2, offset, num, ref array[0]);
			return array[0];
		}

		public bool SupportOverrideBootEffect()
		{
			if (_wmi13 == null)
			{
				GetWmi13();
			}
			return (_wmi13[43] & 1) == 1;
		}

		public void UpdateCurrentOverrideBootEffect()
		{
			OverrideBootEffect = InsydeAcpiProt.ReadAcpiOverrideBootEffect();
		}

		public void SetSleepTimerTrigger(int value)
		{
			byte[] bytes = BitConverter.GetBytes((402653184 + (value << 8)) | 0xFF);
			InsydeAcpiProt.SetDCHU_Data(121, bytes, bytes.Length);
		}

		public void SetSleepTimerTriggerOff()
		{
			byte[] bytes = BitConverter.GetBytes(402653184);
			InsydeAcpiProt.SetDCHU_Data(121, bytes, bytes.Length);
		}

		public void ResetWmi13ToDefault()
		{
			byte[] bytes = BitConverter.GetBytes(570425345);
			InsydeAcpiProt.SetDCHU_Data(121, bytes, bytes.Length);
			_wmi13 = null;
		}

		private void WriteLog(int before, int after, string attribute)
		{
			StringBuilder stringBuilder = new StringBuilder("Clevo^");
			stringBuilder.Append(attribute + "^" + after);
			stringBuilder.Append("\n\n");
			stringBuilder.Append("KB Type: " + GetKBType() + "\n");
			stringBuilder.Append("Set " + attribute + ": " + before + " -> " + after);
			ClevoLog.Write(stringBuilder.ToString());
		}
	}
	public class Flexikey
	{
		private delegate int EnableFilter();

		private delegate int DisableFilter();

		private delegate int ClearFilterMacro();

		private delegate int CreateMacroKey(ClevoKB[] Hotkey, ClevoKB[] Macrokey);

		private delegate int CreateStringKey(ClevoKB[] Hotkey, ClevoKB[] Startkey, byte[] mystring, ClevoKB[] Endkey);

		private delegate int CreateFilterSysEvent(ClevoKB[] Hotkey, int EventID);

		private delegate int RemoveMacroKey(ClevoKB[] Hotkey);

		private delegate int CreateMacroKey_Mouse(int MyBtn, ClevoKB[] Macrokey);

		private delegate int CreateStringKey_Mouse(int MyBtn, ClevoKB[] Startkey, byte[] mystring, ClevoKB[] Endkey);

		private delegate int RemoveMacroKey_Mouse(int MyBtn);

		private delegate int CreateFilterSysEvent_Mouse(int MyBtn, int EventID);

		private delegate int EnableFilter_Mouse();

		private delegate int DisableFilter_Mouse();

		private delegate int ClearFilterMacro_Mouse();

		private delegate int CreateMacroKeyEx(ClevoKB[] Hotkey, ClevoKeyEx[] Macrokey);

		private delegate int CreateMacroKey_MouseEx(int MyBtn, ClevoKeyEx[] Macrokey);

		public struct ClevoKB
		{
			public int VK_Key;

			public int DownDelay;

			public int UpDelay;
		}

		public enum ClevoMouse
		{
			HKFLTRBTN_LEFT = 1,
			HKFLTRBTN_RIGHT = 4,
			HKFLTRBTN_MIDDLE = 0x10,
			HKFLTRBTN_BACKWARD = 0x40,
			HKFLTRBTN_FORWARD = 0x100
		}

		public struct ClevoKeyEx
		{
			public int key;

			public int status;

			public int DelayTime;
		}

		private DateTime start;

		private DateTime stop;

		private bool Ctrl;

		private bool Alt;

		private bool Shift;

		private bool press;

		private int[] MySavekey = new int[10];

		private bool FirstKey = true;

		private DateTime EventTime;

		private int counter;

		private int status = 2;

		[DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
		private static extern IntPtr LoadLibrary(string name);

		[DllImport("kernel32.dll", CharSet = CharSet.Ansi, SetLastError = true)]
		private static extern IntPtr GetProcAddress(IntPtr hModule, string name);

		[DllImport("kernel32", CharSet = CharSet.Auto, SetLastError = true)]
		private static extern bool FreeLibrary(IntPtr hModule);

		public void OnStart()
		{
			Set_Flexikey_kb_status(Get_Flexikey_kb_status());
			Set_Flexikey_mouse_status(Get_Flexikey_mouse_status());
		}

		public int Get_Flexikey_kb_status()
		{
			int page = 1;
			int offset = 8;
			int length = 1;
			try
			{
				return Global.dchu.ReadAppSettings(page, offset, length)[0];
			}
			catch
			{
				return 0;
			}
		}

		public int Get_Flexikey_mouse_status()
		{
			int page = 1;
			int offset = 9;
			int length = 1;
			try
			{
				return Global.dchu.ReadAppSettings(page, offset, length)[0];
			}
			catch
			{
				return 0;
			}
		}

		public int Set_Flexikey_kb_status(int value)
		{
			int page = 1;
			int offset = 8;
			byte[] bytes = BitConverter.GetBytes(value);
			int length = 1;
			Global.dchu.WriteAppSettings(page, offset, length, bytes);
			return 1;
		}

		public int Set_Flexikey_mouse_status(int value)
		{
			int page = 1;
			int offset = 9;
			byte[] bytes = BitConverter.GetBytes(value);
			int length = 1;
			Global.dchu.WriteAppSettings(page, offset, length, bytes);
			return 1;
		}

		private int Insyde_EnableFilter()
		{
			_ = new ClevoKeyEx[255];
			IntPtr zero = IntPtr.Zero;
			zero = LoadLibrary("kb.dll");
			if (zero == IntPtr.Zero)
			{
				return 0;
			}
			IntPtr procAddress = GetProcAddress(zero, "EnableFilter");
			if (procAddress == IntPtr.Zero)
			{
				return 0;
			}
			int result = ((EnableFilter)Marshal.GetDelegateForFunctionPointer(procAddress, typeof(EnableFilter)))();
			FreeLibrary(zero);
			return result;
		}

		private int Insyde_DisableFilter()
		{
			_ = new ClevoKeyEx[255];
			IntPtr zero = IntPtr.Zero;
			zero = LoadLibrary("kb.dll");
			if (zero == IntPtr.Zero)
			{
				return 0;
			}
			IntPtr procAddress = GetProcAddress(zero, "DisableFilter");
			if (procAddress == IntPtr.Zero)
			{
				return 0;
			}
			int result = ((DisableFilter)Marshal.GetDelegateForFunctionPointer(procAddress, typeof(DisableFilter)))();
			FreeLibrary(zero);
			return result;
		}

		private int Insyde_EnableFilter_Mouse()
		{
			_ = new ClevoKeyEx[255];
			IntPtr zero = IntPtr.Zero;
			zero = LoadLibrary("kb.dll");
			if (zero == IntPtr.Zero)
			{
				return 0;
			}
			IntPtr procAddress = GetProcAddress(zero, "EnableFilter_Mouse");
			if (procAddress == IntPtr.Zero)
			{
				return 0;
			}
			int result = ((EnableFilter_Mouse)Marshal.GetDelegateForFunctionPointer(procAddress, typeof(EnableFilter_Mouse)))();
			FreeLibrary(zero);
			return result;
		}

		private int Insyde_DisableFilter_Mouse()
		{
			_ = new ClevoKeyEx[255];
			IntPtr zero = IntPtr.Zero;
			zero = LoadLibrary("kb.dll");
			if (zero == IntPtr.Zero)
			{
				return 0;
			}
			IntPtr procAddress = GetProcAddress(zero, "DisableFilter_Mouse");
			if (procAddress == IntPtr.Zero)
			{
				return 0;
			}
			int result = ((DisableFilter_Mouse)Marshal.GetDelegateForFunctionPointer(procAddress, typeof(DisableFilter_Mouse)))();
			FreeLibrary(zero);
			return result;
		}
	}
	public sealed class KBModule : BaseKB
	{
		private WhiteKB whiteKB;

		private RGBKB rgbKB;

		private PerkeyKB perkeyKB;

		private LightBar_X170 x170_LB;

		public int typeRule;

		public int Status
		{
			get
			{
				int result = 0;
				switch (typeRule)
				{
				case 2:
					result = rgbKB.Status;
					break;
				case 6:
					result = rgbKB.Status;
					break;
				case 22:
					result = rgbKB.Status;
					break;
				case 3:
					result = perkeyKB.Status;
					break;
				}
				return result;
			}
			set
			{
				switch (typeRule)
				{
				case 2:
					rgbKB.Status = value;
					break;
				case 6:
					rgbKB.Status = value;
					break;
				case 22:
					rgbKB.Status = value;
					break;
				case 3:
					perkeyKB.Status = value;
					break;
				}
			}
		}

		public int Mode
		{
			get
			{
				int result = 0;
				switch (typeRule)
				{
				case 2:
					result = rgbKB.Mode;
					break;
				case 6:
					result = rgbKB.Mode;
					break;
				case 22:
					result = rgbKB.Mode;
					break;
				case 3:
					result = perkeyKB.Mode;
					break;
				}
				return result;
			}
			set
			{
				switch (typeRule)
				{
				case 2:
					rgbKB.Mode = value;
					break;
				case 6:
					rgbKB.Mode = value;
					break;
				case 22:
					rgbKB.Mode = value;
					break;
				case 3:
					perkeyKB.Mode = value;
					break;
				}
			}
		}

		public int Speed
		{
			get
			{
				int result = 0;
				if (typeRule == 3)
				{
					result = perkeyKB.Speed;
				}
				return result;
			}
			set
			{
				if (typeRule == 3)
				{
					perkeyKB.Speed = value;
				}
			}
		}

		public int StaticStatus
		{
			get
			{
				int result = 0;
				if (typeRule == 3)
				{
					result = perkeyKB.Static;
				}
				return result;
			}
			set
			{
				if (typeRule == 3)
				{
					perkeyKB.Static = value;
				}
			}
		}

		public int LeftStatus
		{
			get
			{
				int result = 0;
				if (typeRule == 2)
				{
					result = rgbKB.iLeft;
				}
				return result;
			}
			set
			{
				if (typeRule == 2)
				{
					rgbKB.iLeft = value;
				}
			}
		}

		public int MidStatus
		{
			get
			{
				int result = 0;
				if (typeRule == 2)
				{
					result = rgbKB.iMid;
				}
				return result;
			}
			set
			{
				if (typeRule == 2)
				{
					rgbKB.iMid = value;
				}
			}
		}

		public int RightStatus
		{
			get
			{
				int result = 0;
				if (typeRule == 2)
				{
					result = rgbKB.iRight;
				}
				return result;
			}
			set
			{
				if (typeRule == 2)
				{
					rgbKB.iRight = value;
				}
			}
		}

		public KBModule()
		{
			whiteKB = new WhiteKB();
			rgbKB = new RGBKB();
			perkeyKB = new PerkeyKB();
			x170_LB = new LightBar_X170();
			typeRule = GetKBType();
		}

		public void StartHook(bool status)
		{
			if (status)
			{
				perkeyKB.myKB_Hook.Enable = true;
			}
			else
			{
				perkeyKB.myKB_Hook.Enable = false;
			}
		}

		public void FirstRun()
		{
			switch (typeRule)
			{
			case 1:
				whiteKB.FirstRun();
				break;
			case 2:
				rgbKB.FirstRun();
				break;
			case 6:
				rgbKB.FirstRun();
				break;
			case 22:
				rgbKB.FirstRun();
				break;
			case 3:
			{
				perkeyKB.FirstRun();
				if (!SupportPerkeyCustomStatic())
				{
					break;
				}
				InsydeAcpiProt.WriteAcpiStaticStatus(1);
				Color color = PerkeyCustomDefaultStaticColor();
				for (int i = 0; i < 6; i++)
				{
					for (int j = 0; j < 20; j++)
					{
						int num = (i << 3) | j;
						SetPerkeyStaticColorOnlyReg((byte)num, color);
					}
				}
				break;
			}
			case 0:
			{
				using (PowerShell powerShell = PowerShell.Create())
				{
					powerShell.AddScript("get-appxpackage CLEVOCO.LedKeyboardSetting | Remove-AppxPackage");
					foreach (string item in powerShell.Invoke<string>())
					{
						DebugLog.WriteDbgLog2Outlog("Remove kb uwp=" + item);
					}
				}
				break;
			}
			}
			SleepTimer = 30;
			SleepTimerTrigger = 1;
			SetSleepTimerTrigger(30);
			if (SupportOverrideBootEffect())
			{
				InsydeAcpiProt.WriteAcpiOverrideBootEffect(0);
			}
			WriteKBTypeToReg();
		}

		public void Init()
		{
			WriteLog("Start Led Keyboard Setting and Initial", "Led_Keyboard_Setting");
			if (typeRule != ReadKBTypeFromReg())
			{
				FirstRun();
			}
			switch (typeRule)
			{
			case 1:
				whiteKB.Init();
				break;
			case 2:
				rgbKB.Init();
				break;
			case 6:
				rgbKB.Init();
				rgbKB.Init_RGB15Color_Table();
				break;
			case 22:
				rgbKB.Init();
				rgbKB.Init_RGB15Color_Table();
				break;
			case 3:
				perkeyKB.Init();
				break;
			case 0:
			{
				using (PowerShell powerShell = PowerShell.Create())
				{
					powerShell.AddScript("get-appxpackage CLEVOCO.LedKeyboardSetting | Remove-AppxPackage");
					foreach (string item in powerShell.Invoke<string>())
					{
						DebugLog.WriteDbgLog2Outlog("Remove kb uwp=" + item);
					}
				}
				break;
			}
			}
			SleepTimer = InsydeAcpiProt.ReadAcpiSleepTimer();
			SleepTimerTrigger = InsydeAcpiProt.ReadAcpiSleepTimerTrigger();
			if (SleepTimerTrigger.Equals(1))
			{
				SetSleepTimerTrigger(SleepTimer);
			}
			else
			{
				SetSleepTimerTriggerOff();
			}
			if (SupportOverrideBootEffect())
			{
				OverrideBootEffect = InsydeAcpiProt.ReadAcpiOverrideBootEffect();
			}
			if (Global.features.SupportLightBar_X170)
			{
				x170_LB.Init();
			}
		}

		public void SetOverrideBootEffect(int value)
		{
			if (SupportOverrideBootEffect())
			{
				OverrideBootEffect = value;
				switch (GetKBType())
				{
				case 1:
					whiteKB.SetOverrideBootEffect(value);
					break;
				case 2:
					rgbKB.SetOverrideBootEffect(value);
					break;
				case 6:
					rgbKB.SetOverrideBootEffect(value);
					break;
				case 22:
					rgbKB.SetOverrideBootEffect(value);
					break;
				case 3:
					perkeyKB.SetOverrideBootEffect(value);
					break;
				}
			}
		}

		public void SetStatus()
		{
			switch (typeRule)
			{
			case 2:
				rgbKB.SetStatus();
				break;
			case 6:
				rgbKB.SetStatus();
				break;
			case 22:
				rgbKB.SetStatus();
				break;
			case 3:
				perkeyKB.SetStatus();
				break;
			}
		}

		public void SetBrightnessLevel(int value)
		{
			switch (typeRule)
			{
			case 1:
				whiteKB.SetBrightnessLevel(value);
				break;
			case 2:
				if (value == 0)
				{
					Status = 0;
				}
				else
				{
					Status = 1;
					rgbKB.SetBrightnessLevel(value);
				}
				rgbKB.SetLedOnOff();
				break;
			case 6:
				if (value == 0)
				{
					Status = 0;
				}
				else
				{
					Status = 1;
					rgbKB.SetBrightnessLevel(value);
				}
				rgbKB.SetLedOnOff();
				break;
			case 22:
				if (value == 0)
				{
					Status = 0;
				}
				else
				{
					Status = 1;
					rgbKB.SetBrightnessLevel(value);
				}
				rgbKB.SetLedOnOff();
				break;
			case 3:
				if (value.Equals(0))
				{
					Status = 0;
				}
				else
				{
					Status = 1;
					perkeyKB.Brightness = value;
				}
				perkeyKB.SetBrightnessLevel();
				break;
			}
		}

		public int GetBrightness()
		{
			int result = 0;
			switch (typeRule)
			{
			case 1:
				result = whiteKB.Brightness;
				break;
			case 2:
				result = rgbKB.Brightness;
				break;
			case 6:
				result = rgbKB.Brightness;
				break;
			case 22:
				result = rgbKB.Brightness;
				break;
			case 3:
				result = perkeyKB.Brightness;
				break;
			}
			return result;
		}

		public void SetBrightnessUp()
		{
			switch (typeRule)
			{
			case 2:
				rgbKB.SetBrightnessUp();
				break;
			case 6:
				rgbKB.SetBrightnessUp();
				break;
			case 22:
				rgbKB.SetBrightnessUp();
				break;
			case 3:
				perkeyKB.SetBrightnessUp();
				break;
			}
		}

		public void SetBrightnessDown()
		{
			switch (typeRule)
			{
			case 2:
				rgbKB.SetBrightnessDown();
				break;
			case 6:
				rgbKB.SetBrightnessDown();
				break;
			case 22:
				rgbKB.SetBrightnessDown();
				break;
			case 3:
				perkeyKB.SetBrightnessDown();
				break;
			}
		}

		public int UpdateCurrentBrightness()
		{
			int result = 0;
			switch (typeRule)
			{
			case 1:
				whiteKB.UpdateBrightness();
				result = whiteKB.Brightness;
				break;
			case 2:
				rgbKB.UpdateBrightness();
				result = rgbKB.Brightness;
				break;
			case 6:
				rgbKB.UpdateBrightness();
				result = rgbKB.Brightness;
				break;
			case 22:
				rgbKB.UpdateBrightness();
				result = rgbKB.Brightness;
				break;
			case 3:
				perkeyKB.UpdateBrightness();
				result = perkeyKB.Brightness;
				break;
			}
			return result;
		}

		public int UpdateCurrentStatus()
		{
			int result = 0;
			switch (typeRule)
			{
			case 2:
				rgbKB.UpdateStatus();
				result = rgbKB.Status;
				break;
			case 6:
				rgbKB.UpdateStatus();
				result = rgbKB.Status;
				break;
			case 22:
				rgbKB.UpdateStatus();
				result = rgbKB.Status;
				break;
			case 3:
				perkeyKB.UpdateStatus();
				result = perkeyKB.Status;
				break;
			}
			return result;
		}

		public void SetMode()
		{
			switch (typeRule)
			{
			case 2:
				rgbKB.SetMode();
				rgbKB.SetLedOnOff();
				break;
			case 6:
				rgbKB.SetMode();
				rgbKB.SetLedOnOff();
				break;
			case 22:
				rgbKB.SetMode();
				rgbKB.SetLedOnOff();
				break;
			case 3:
				perkeyKB.SetMode();
				break;
			}
		}

		public void GetWhiteBrightnessNow()
		{
			if (GetKBType() == 1)
			{
				whiteKB.GetBrightnessNow();
			}
		}

		public Color GetRGBAllColor()
		{
			return rgbKB.All;
		}

		public Color GetRGBLeftColor()
		{
			return rgbKB.Left;
		}

		public Color GetRGBMidColor()
		{
			return rgbKB.Mid;
		}

		public Color GetRGBRightColor()
		{
			return rgbKB.Right;
		}

		public Color GetRGBLogoColor()
		{
			return rgbKB.Logo;
		}

		public Color GetRGBLightBarColor()
		{
			return rgbKB.LightBar;
		}

		public void SetRGBAllColor(Color color)
		{
			rgbKB.All = color;
		}

		public void SetRGBLeftColor(Color color)
		{
			rgbKB.Left = color;
		}

		public void SetRGBMidColor(Color color)
		{
			rgbKB.Mid = color;
		}

		public void SetRGBRightColor(Color color)
		{
			rgbKB.Right = color;
		}

		public void SetRGBLogoColor(Color color)
		{
			rgbKB.iLogo = 1;
			rgbKB.Logo = color;
		}

		public void SetRGBLightBarColor(Color color)
		{
			rgbKB.LightBar = color;
		}

		public void SetRGB3ParStatusOn()
		{
			rgbKB.iLeft = 1;
			rgbKB.iMid = 1;
			rgbKB.iRight = 1;
		}

		public int GetRGBLeftStatus()
		{
			return rgbKB.iLeft;
		}

		public int GetRGBMidStatus()
		{
			return rgbKB.iMid;
		}

		public int GetRGBRightStatus()
		{
			return rgbKB.iRight;
		}

		public void PerkeyClearColor()
		{
			perkeyKB.ClearColor();
		}

		public void PerkeyStaticDefault()
		{
			perkeyKB.ClearColor();
			InsydeAcpiProt.PerkeyClearReg();
		}

		public void SetPerkeyBrightnessSpeed()
		{
			perkeyKB.SetBrightnessLevel();
		}

		public void SetPerkeyStatus()
		{
			perkeyKB.SetStatus();
		}

		public int GetPerkeyWaveStatus()
		{
			return perkeyKB.iWave;
		}

		public int GetPerkeyBreathStatus()
		{
			return perkeyKB.iBreath;
		}

		public int GetPerkeyScanStatus()
		{
			return perkeyKB.iScan;
		}

		public int GetPerkeyBlinkStatus()
		{
			return perkeyKB.iBlink;
		}

		public int GetPerkeyRandomStatus()
		{
			return perkeyKB.iRandom;
		}

		public int GetPerkeyRippleStatus()
		{
			return perkeyKB.iRipple;
		}

		public int GetPerkeySnakeStatus()
		{
			return perkeyKB.iSnake;
		}

		public Color GetPerkeyWaveColor()
		{
			return perkeyKB.Wave;
		}

		public Color GetPerkeyBreathColor()
		{
			return perkeyKB.Breath;
		}

		public Color GetPerkeyScanColor1()
		{
			return perkeyKB.Scan1;
		}

		public Color GetPerkeyScanColor2()
		{
			return perkeyKB.Scan2;
		}

		public Color GetPerkeyBlinkColor()
		{
			return perkeyKB.Blink;
		}

		public Color GetPerkeyRandomColor()
		{
			return perkeyKB.Random;
		}

		public Color GetPerkeyRippleColor()
		{
			return perkeyKB.Ripple;
		}

		public Color GetPerkeySnakeColor()
		{
			return perkeyKB.Snake;
		}

		public void UpdatePerkeyRippleStatus()
		{
			perkeyKB.UpdateRippleStatus();
		}

		public void UpdatePerkeyRippleColor()
		{
			perkeyKB.UpdateRippleColor();
		}

		public void UpdatePerkeyFnColor()
		{
			perkeyKB.UpdateFnColor();
		}

		public void SetPerkeyBreathRandomMode()
		{
			perkeyKB.SetBreathRandomMode();
		}

		public void SetPerkeyBreathColorMode()
		{
			perkeyKB.SetBreathColorMode(perkeyKB.Breath);
		}

		public void SetPerkeyBreathColorMode(Color color)
		{
			perkeyKB.SetBreathColorMode(color);
		}

		public void SetPerkeyWaveMode()
		{
			perkeyKB.SetWaveMode();
		}

		public void SetPerkeyWaveDefaultMode(int wave_mode)
		{
			perkeyKB.SetWaveMode(wave_mode);
		}

		public void SetPerkeyWaveColorMode(int wave_mode)
		{
			perkeyKB.SetWaveMode(wave_mode, perkeyKB.Wave);
		}

		public void SetPerkeyWaveColorMode(int wave_mode, Color color)
		{
			perkeyKB.SetWaveMode(wave_mode, color);
		}

		public void SetPerkeySnakeRandomMode(int snakeMode)
		{
			perkeyKB.SetSnakeMode(snakeMode);
		}

		public void SetPerkeySnakeColorMode(int snakeMode)
		{
			perkeyKB.SetSnakeMode(snakeMode, perkeyKB.Snake);
		}

		public void SetPerkeySnakeColorMode(int snakeMode, Color color)
		{
			perkeyKB.SetSnakeMode(snakeMode, color);
		}

		public void SetPerkeyBlinkRandomMode()
		{
			perkeyKB.SetBlinkRandomMode();
		}

		public void SetPerkeyBlinkColorMode()
		{
			perkeyKB.SetBlinkColorMode(perkeyKB.Blink);
		}

		public void SetPerkeyBlinkColorMode(Color color)
		{
			perkeyKB.SetBlinkColorMode(color);
		}

		public void SetPerkeyRandomMode()
		{
			perkeyKB.SetRandomMode();
		}

		public void SetPerkeyRandomRandomMode()
		{
			perkeyKB.SetRandomRandomMode();
		}

		public void SetPerkeyRandomColorMode()
		{
			perkeyKB.SetRandomColorMode(perkeyKB.Random);
		}

		public void SetPerkeyRandomColorMode(Color color)
		{
			perkeyKB.SetRandomColorMode(color);
		}

		public void SetPerkeyScanMode()
		{
			perkeyKB.SetScanMode();
		}

		public void SetPerkeyScanRandomMode()
		{
			perkeyKB.SetScanRandomMode();
		}

		public void SetPerkeyScanColorMode()
		{
			perkeyKB.SetScanColorMode(perkeyKB.Scan1, perkeyKB.Scan2);
		}

		public void SetPerkeyScanColorMode(Color color1, Color color2)
		{
			perkeyKB.SetScanColorMode(color1, color2);
		}

		public void SetPerkeySnakeMode()
		{
			perkeyKB.SetSnakeMode();
		}

		public void SetPerkeyRippleRandomMode()
		{
			perkeyKB.SetRippleRandomMode();
		}

		public void SetPerkeyRippleColorMode(Color color)
		{
			perkeyKB.SetRippleColorMode(color);
		}

		public void SetPerkeyFIAORandomMode()
		{
			perkeyKB.SetFIAORandomMode();
		}

		public void SetPerkeyFIAOColorMode(Color color)
		{
			perkeyKB.SetFIAOColorMode(color);
		}

		public Color GetPerkeyStaticColor(int row, int col)
		{
			return InsydeAcpiProt.GetStaticKeyColor(row, col);
		}

		public void SetPerkeyStaticColor(byte key, Color color)
		{
			perkeyKB.SetStaticColor(key, color);
		}

		public void SetPerkeyStaticColorWithReg(byte key, Color color)
		{
			perkeyKB.SetStaticColor(key, color);
			int row = (key >> 5) & 7;
			int col = key & 0x1F;
			InsydeAcpiProt.SetStaticKeyColor(row, col, color);
		}

		public bool SupportPerkeyCustomStatic()
		{
			return perkeyKB.SupportCustomStaticColor;
		}

		public Color PerkeyCustomDefaultStaticColor()
		{
			return perkeyKB.CustomDefaultStaticColor;
		}

		public void SetPerkeyStaticColorOnlyReg(byte key, Color color)
		{
			int row = (key >> 5) & 7;
			int col = key & 0x1F;
			InsydeAcpiProt.SetStaticKeyColor(row, col, color);
		}

		public bool SupportPerkeyMcuVersion()
		{
			return perkeyKB.SupportGetMcuVersion;
		}

		public bool SupportPerkeyNewEffect()
		{
			return perkeyKB.SupportMcuNewEffect;
		}

		public void ReadPerkeyAllStaticColor(ref byte buffer)
		{
			InsydeAcpiProt.ReadPerkeyAllStaticColor(ref buffer);
		}

		public void WritePerkeyAllStaticColor(ref byte buffer)
		{
			InsydeAcpiProt.WritePerkeyAllStaticColor(ref buffer);
		}

		public void WriteLog(string str, string attribute)
		{
			StringBuilder stringBuilder = new StringBuilder("Clevo^");
			stringBuilder.Append(attribute);
			stringBuilder.Append("\n\n");
			stringBuilder.Append("KB Type: " + GetKBType() + "\n");
			stringBuilder.Append(str);
			ClevoLog.Write(stringBuilder.ToString());
		}

		public void Change_ToggleRGBColor()
		{
			rgbKB.Set_ToggleRGBColor();
		}
	}
	public class LCDBrightness
	{
		public class Brightness
		{
			public byte AC;

			public byte DC;
		}

		private struct DISPLAY_BRIGHTNESS
		{
			public byte ucDisplayPolicy;

			public byte ucACBrightness;

			public byte ucDCBrightness;
		}

		private const uint GENERIC_READ = 2147483648u;

		private const int SHARE_ALL = 7;

		private const int OPEN_EXISTING = 3;

		private const int DISPLAYPOLICY_AC = 1;

		private const int DISPLAYPOLICY_DC = 2;

		private const int DISPLAYPOLICY_BOTH = 3;

		private const int FILE_DEVICE_VIDEO = 35;

		private const int FILE_ANY_ACCESS = 0;

		private const int FILE_SPECIAL_ACCESS = 0;

		private const int METHOD_BUFFERED = 0;

		private const int METHOD_NEITHER = 3;

		private const int ERROR_INSUFFICIENT_BUFFER = 122;

		private static int IOCTL_VIDEO_QUERY_SUPPORTED_BRIGHTNESS = CTL_CODE(35, 293, 0, 0);

		private static int IOCTL_VIDEO_QUERY_DISPLAY_BRIGHTNESS = CTL_CODE(35, 294, 0, 0);

		private static int IOCTL_VIDEO_SET_DISPLAY_BRIGHTNESS = CTL_CODE(35, 295, 0, 0);

		private byte[] mBrightness;

		public byte[] SupportedBrightness
		{
			get
			{
				if (mBrightness == null)
				{
					int lpBytesReturned = 0;
					IntPtr intPtr = OpenLCD();
					if (intPtr != new IntPtr(-1))
					{
						byte[] array = new byte[256];
						if (DeviceIoControl(intPtr, IOCTL_VIDEO_QUERY_SUPPORTED_BRIGHTNESS, IntPtr.Zero, 0, array, 256, ref lpBytesReturned, IntPtr.Zero))
						{
							mBrightness = new byte[lpBytesReturned];
							for (int i = 0; i < lpBytesReturned; i++)
							{
								mBrightness[i] = array[i];
							}
						}
						CloseHandle(intPtr);
					}
				}
				return mBrightness;
			}
		}

		[DllImport("kernel32")]
		private static extern IntPtr CreateFile(string lpFileName, uint dwDesiredAccess, int dwShareMode, IntPtr lpSecurityAttributes, int dwCreationDisposition, int dwFlagsAndAttributes, IntPtr hTemplateFile);

		[DllImport("kernel32")]
		private static extern bool DeviceIoControl(IntPtr hDevice, int dwIoControlCode, ref DISPLAY_BRIGHTNESS lpInBuffer, int nInBufferSize, IntPtr lpOutBuffer, int nOutBufferSize, ref int lpBytesReturned, IntPtr lpOverlapped);

		[DllImport("kernel32")]
		private static extern bool DeviceIoControl(IntPtr hDevice, int dwIoControlCode, IntPtr lpInBuffer, int nInBufferSize, ref DISPLAY_BRIGHTNESS lpOutBuffer, int nOutBufferSize, ref int lpBytesReturned, IntPtr lpOverlapped);

		[DllImport("kernel32")]
		private static extern bool DeviceIoControl(IntPtr hDevice, int dwIoControlCode, IntPtr lpInBuffer, int nInBufferSize, [MarshalAs(UnmanagedType.LPArray)] byte[] lpOutBuffer, int nOutBufferSize, ref int lpBytesReturned, IntPtr lpOverlapped);

		[DllImport("kernel32")]
		private static extern int CloseHandle(IntPtr hObject);

		private static int CTL_CODE(int dwDeviceType, int dwFunction, int dwMethod, int dwAccess)
		{
			return (dwDeviceType << 16) | (dwAccess << 14) | (dwFunction << 2) | dwMethod;
		}

		private IntPtr OpenLCD()
		{
			return CreateFile("\\\\.\\LCD", 2147483648u, 7, IntPtr.Zero, 3, 0, IntPtr.Zero);
		}

		public Brightness GetBrightness()
		{
			int lpBytesReturned = 0;
			Brightness brightness = null;
			IntPtr intPtr = OpenLCD();
			if (intPtr == new IntPtr(-1))
			{
				return null;
			}
			DISPLAY_BRIGHTNESS lpOutBuffer = default;
			if (DeviceIoControl(intPtr, IOCTL_VIDEO_QUERY_DISPLAY_BRIGHTNESS, IntPtr.Zero, 0, ref lpOutBuffer, Marshal.SizeOf(typeof(DISPLAY_BRIGHTNESS)), ref lpBytesReturned, IntPtr.Zero))
			{
				brightness = new Brightness();
				brightness.AC = lpOutBuffer.ucACBrightness;
				brightness.DC = lpOutBuffer.ucDCBrightness;
			}
			CloseHandle(intPtr);
			return brightness;
		}

		public bool SetBrightness(int brightness)
		{
			return SetBrightness(brightness, brightness);
		}

		public bool SetBrightness(int acBrightness, int dcBrightness)
		{
			int lpBytesReturned = 0;
			IntPtr intPtr = OpenLCD();
			if (intPtr == new IntPtr(-1))
			{
				return false;
			}
			DISPLAY_BRIGHTNESS lpInBuffer = new DISPLAY_BRIGHTNESS
			{
				ucACBrightness = (byte)(acBrightness & 0xFF),
				ucDCBrightness = (byte)(dcBrightness & 0xFF),
				ucDisplayPolicy = 3
			};
			bool result = DeviceIoControl(intPtr, IOCTL_VIDEO_SET_DISPLAY_BRIGHTNESS, ref lpInBuffer, Marshal.SizeOf(lpInBuffer), IntPtr.Zero, 0, ref lpBytesReturned, IntPtr.Zero);
			CloseHandle(intPtr);
			return result;
		}
	}
	public class LightBar_X170
	{
		public delegate bool InitLineLEDIo();

		public delegate int SetLightBarData62(byte cmd, byte[] data);

		public byte Speed = 1;

		public byte Brightness = 4;

		public byte LED_ON = 1;

		public byte Mode;

		public byte BreathMode;

		public byte BlinkMode;

		public byte MeteorMode;

		public byte Static_R = byte.MaxValue;

		public byte Static_G;

		public byte Static_B;

		public byte Breath_R = byte.MaxValue;

		public byte Breath_G;

		public byte Breath_B;

		public byte Blink_R = byte.MaxValue;

		public byte Blink_G;

		public byte Blink_B;

		public byte Meteor_R = byte.MaxValue;

		public byte Meteor_G;

		public byte Meteor_B;

		[DllImport("InsydeDCHU.dll")]
		public static extern int ReadAppSettings(int page, int offset, int length, ref byte buffer);

		[DllImport("InsydeDCHU.dll")]
		public static extern int WriteAppSettings(int page, int offset, int length, ref byte buffer);

		[DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
		private static extern IntPtr LoadLibrary(string name);

		[DllImport("kernel32.dll", CharSet = CharSet.Ansi, SetLastError = true)]
		private static extern IntPtr GetProcAddress(IntPtr hModule, string name);

		[DllImport("kernel32", CharSet = CharSet.Auto, SetLastError = true)]
		private static extern bool FreeLibrary(IntPtr hModule);

		public void FirstRun()
		{
		}

		public bool Init()
		{
			IntPtr intPtr = IntPtr.Zero;
			try
			{
				intPtr = LoadLibrary("LineLEDAPI.dll");
				if (intPtr == IntPtr.Zero)
				{
					return false;
				}
				IntPtr procAddress = GetProcAddress(intPtr, "InitLineLEDIo");
				if (procAddress == IntPtr.Zero)
				{
					return false;
				}
				if (((InitLineLEDIo)Marshal.GetDelegateForFunctionPointer(procAddress, typeof(InitLineLEDIo)))())
				{
					DebugLog.WriteDbgLog2Outlog("Init X170 Light Bar");
					ReadX170LightBarData();
					SetSpeed(intPtr, Speed);
					if (LED_ON == 0)
					{
						SetLED_OFF(intPtr);
					}
					else
					{
						SetBrightness(intPtr, Brightness);
					}
					FreeLibrary(intPtr);
					return true;
				}
				FreeLibrary(intPtr);
				return false;
			}
			catch
			{
				DebugLog.WriteDbgLog2Outlog("InitLineIo error");
				FreeLibrary(intPtr);
				return false;
			}
		}

		public void ReadX170LightBarData()
		{
			byte[] array = new byte[19];
			ReadAppSettings(2, 108, 19, ref array[0]);
			Mode = array[0];
			if (Mode == 0)
			{
				Mode = 181;
				array[0] = Mode;
				array[1] = Speed;
				array[2] = Brightness;
				array[3] = LED_ON;
				array[4] = Static_R;
				array[5] = Static_G;
				array[6] = Static_B;
				array[7] = BreathMode;
				array[8] = Breath_R;
				array[9] = Breath_G;
				array[10] = Breath_B;
				array[11] = BlinkMode;
				array[12] = Blink_R;
				array[13] = Blink_G;
				array[14] = Blink_B;
				array[15] = MeteorMode;
				array[16] = Meteor_R;
				array[17] = Meteor_G;
				array[18] = Meteor_B;
				WriteAppSettings(2, 108, 19, ref array[0]);
			}
			else
			{
				Speed = array[1];
				Brightness = array[2];
				LED_ON = array[3];
				Static_R = array[4];
				Static_G = array[5];
				Static_B = array[6];
				BreathMode = array[7];
				Breath_R = array[8];
				Breath_G = array[9];
				Breath_B = array[10];
				BlinkMode = array[11];
				Blink_R = array[12];
				Blink_G = array[13];
				Blink_B = array[14];
				MeteorMode = array[15];
				Meteor_R = array[16];
				Meteor_G = array[17];
				Meteor_B = array[18];
			}
		}

		public void SetLED_OFF(IntPtr dllHandle)
		{
			LED_ON = 0;
			byte[] data = new byte[62];
			IntPtr procAddress = GetProcAddress(dllHandle, "SetLightBarData62");
			if (procAddress != IntPtr.Zero)
			{
				((SetLightBarData62)Marshal.GetDelegateForFunctionPointer(procAddress, typeof(SetLightBarData62)))(191, data);
				DebugLog.WriteDbgLog2Outlog("X170 Light Bar LED OFF");
			}
			WriteAppSettings(2, 111, 1, ref (new byte[1] { LED_ON })[0]);
		}

		public void SetBrightness(IntPtr dllHandle, byte level)
		{
			Brightness = level;
			byte[] array = new byte[62];
			array[0] = level;
			IntPtr procAddress = GetProcAddress(dllHandle, "SetLightBarData62");
			if (procAddress != IntPtr.Zero)
			{
				((SetLightBarData62)Marshal.GetDelegateForFunctionPointer(procAddress, typeof(SetLightBarData62)))(191, array);
				DebugLog.WriteDbgLog2Outlog("X170 Light Bar Brightness=" + level);
			}
			byte[] array2 = new byte[1] { Brightness };
			WriteAppSettings(2, 110, 1, ref array2[0]);
			LED_ON = 1;
			array2[0] = LED_ON;
			WriteAppSettings(2, 111, 1, ref array2[0]);
		}

		public void SetSpeed(IntPtr dllHandle, byte NewSpeed)
		{
			Speed = NewSpeed;
			byte[] array = new byte[62];
			if (Mode == 176)
			{
				array[0] = 0;
				array[1] = Speed;
				array[2] = Static_R;
				array[3] = Static_G;
				array[4] = Static_B;
			}
			else if (Mode == 178)
			{
				array[0] = BreathMode;
				array[1] = Speed;
				array[2] = Breath_R;
				array[3] = Breath_G;
				array[4] = Breath_B;
			}
			else if (Mode == 179)
			{
				array[0] = BlinkMode;
				array[1] = Speed;
				array[2] = Blink_R;
				array[3] = Blink_G;
				array[4] = Blink_B;
			}
			else if (Mode == 181)
			{
				array[0] = MeteorMode;
				array[1] = Speed;
				array[2] = Meteor_R;
				array[3] = Meteor_G;
				array[4] = Meteor_B;
			}
			else
			{
				array[0] = 0;
				array[1] = Speed;
				array[2] = 0;
				array[3] = 0;
				array[4] = 0;
			}
			IntPtr procAddress = GetProcAddress(dllHandle, "SetLightBarData62");
			if (procAddress != IntPtr.Zero)
			{
				((SetLightBarData62)Marshal.GetDelegateForFunctionPointer(procAddress, typeof(SetLightBarData62)))(Mode, array);
				DebugLog.WriteDbgLog2Outlog("X170 Light Bar\nSpeed=" + Speed + "\nMode=" + Mode + "\nR=" + array[2] + " G=" + array[3] + " B=" + array[4]);
			}
			WriteAppSettings(2, 109, 1, ref (new byte[1] { Speed })[0]);
		}
	}
	public class OLEDPanelCheck
	{
		private struct SP_DEVINFO_DATA
		{
			public uint cbSize;

			public Guid classGuid;

			public uint devInst;

			public IntPtr reserved;
		}

		private struct SP_CLASSINSTALL_HEADER
		{
			public uint cbSize;

			public uint InstallFunction;
		}

		private struct SP_PROPCHANGE_PARAMS
		{
			public SP_CLASSINSTALL_HEADER ClassInstallHeader;

			public uint StateChange;

			public uint Scope;

			public uint HwProfile;
		}

		internal enum StateChangeAction
		{
			Enable = 1,
			Disable,
			PropChange,
			Start,
			Stop
		}

		internal enum Scopes
		{
			Global = 1,
			ConfigSpecific = 2,
			ConfigGeneral = 4
		}

		public enum SPDRP
		{
			SPDRP_DEVICEDESC,
			SPDRP_HARDWAREID,
			SPDRP_COMPATIBLEIDS,
			SPDRP_UNUSED0,
			SPDRP_SERVICE,
			SPDRP_UNUSED1,
			SPDRP_UNUSED2,
			SPDRP_CLASS,
			SPDRP_CLASSGUID,
			SPDRP_DRIVER,
			SPDRP_CONFIGFLAGS,
			SPDRP_MFG,
			SPDRP_FRIENDLYNAME,
			SPDRP_LOCATION_INFORMATION,
			SPDRP_PHYSICAL_DEVICE_OBJECT_NAME,
			SPDRP_CAPABILITIES,
			SPDRP_UI_NUMBER,
			SPDRP_UPPERFILTERS,
			SPDRP_LOWERFILTERS,
			SPDRP_BUSTYPEGUID,
			SPDRP_LEGACYBUSTYPE,
			SPDRP_BUSNUMBER,
			SPDRP_ENUMERATOR_NAME,
			SPDRP_SECURITY,
			SPDRP_SECURITY_SDS,
			SPDRP_DEVTYPE,
			SPDRP_EXCLUSIVE,
			SPDRP_CHARACTERISTICS,
			SPDRP_ADDRESS,
			SPDRP_UI_NUMBER_DESC_FORMAT,
			SPDRP_DEVICE_POWER_DATA,
			SPDRP_REMOVAL_POLICY,
			SPDRP_REMOVAL_POLICY_HW_DEFAULT,
			SPDRP_REMOVAL_POLICY_OVERRIDE,
			SPDRP_INSTALL_STATE,
			SPDRP_LOCATION_PATHS
		}

		public struct COPYDATASTRUCT
		{
			public int dwData;

			public int cbData;

			public uint lpData;
		}

		private const uint DIGCF_DEFAULT = 1u;

		private const uint DIGCF_PRESENT = 2u;

		private const uint DIGCF_ALLCLASSES = 4u;

		private const uint DIGCF_PROFILE = 8u;

		private const uint DIGCF_DEVICEINTERFACE = 16u;

		private const uint ERROR_INVALID_DATA = 13u;

		private const uint ERROR_NO_MORE_ITEMS = 259u;

		private const uint ERROR_ELEMENT_NOT_FOUND = 1168u;

		private const uint DIF_PROPERTYCHANGE = 18u;

		private const int CR_SUCCESS = 0;

		private const int DeviceFailed = 0;

		private const int DeviceDisabled = 1;

		private const int DeviceStopping = 2;

		private const int DeviceRunning = 3;

		private const int DeviceProblem = 4;

		private const int DN_HAS_PROBLEM = 1024;

		private const int CM_PROB_DISABLED = 22;

		private const int DN_PRIVATE_PROBLEM = 32768;

		private const int DN_STARTED = 8;

		private const int CM_LOCATE_DEVNODE_NORMAL = 0;

		private static Guid ComPort = new Guid("4d36e978-e325-11ce-bfc1-08002be10318");

		private static Guid USB = new Guid("36fc9e60-c465-11cf-8056-444553540000");

		private static Guid Sensor = new Guid("5175d334-c371-4806-b3ba-71fd53c9258d");

		private static Guid Net = new Guid("4D36E972-E325-11CE-BFC1-08002BE10318");

		private static Guid CDROM = new Guid("4D36E965-E325-11CE-BFC1-08002BE10318");

		private static Guid DiskDrive = new Guid("4D36E967-E325-11CE-BFC1-08002BE10318");

		private static Guid Display = new Guid("4D36E968-E325-11CE-BFC1-08002BE10318");

		private static Guid FDC = new Guid("4D36E969-E325-11CE-BFC1-08002BE10318");

		private static Guid FloppyDisk = new Guid("4D36E980-E325-11CE-BFC1-08002BE10318");

		private static Guid HDC = new Guid("4D36E96A-E325-11CE-BFC1-08002BE10318");

		private static Guid HIDClass = new Guid("745A17A0-74D3-11D0-B6FE-00A0C90F57DA");

		private static Guid IEEE1394 = new Guid("6BDD1FC1-810F-11D0-BEC7-08002BE2092F");

		private static Guid Image = new Guid("6BDD1FC6-810F-11D0-BEC7-08002BE2092F");

		private static Guid Keyboard = new Guid("4D36E96B-E325-11CE-BFC1-08002BE10318");

		private static Guid Modem = new Guid("4D36E96D-E325-11CE-BFC1-08002BE10318");

		private static Guid Mouse = new Guid("4D36E96F-E325-11CE-BFC1-08002BE10318");

		private static Guid Media = new Guid("4D36E96C-E325-11CE-BFC1-08002BE10318");

		private static Guid Ports = new Guid("4D36E978-E325-11CE-BFC1-08002BE10318");

		private static Guid SCSIAdapter = new Guid("4D36E97B-E325-11CE-BFC1-08002BE10318");

		private static Guid SystemGuid = new Guid("4D36E97D-E325-11CE-BFC1-08002BE10318");

		private static Guid Monitor = new Guid("4d36e96e-e325-11ce-bfc1-08002be10318");

		[DllImport("setupapi.dll", SetLastError = true)]
		private static extern bool SetupDiEnumDeviceInfo(IntPtr deviceInfoSet, uint memberIndex, out SP_DEVINFO_DATA deviceInfoData);

		[DllImport("setupapi.dll", SetLastError = true)]
		private static extern bool SetupDiDestroyDeviceInfoList(IntPtr handle);

		[DllImport("setupapi.dll", SetLastError = true)]
		private static extern bool SetupDiSetClassInstallParams(IntPtr deviceInfoSet, [In] ref SP_DEVINFO_DATA deviceInfoData, [In] ref SP_PROPCHANGE_PARAMS classInstallParams, uint ClassInstallParamsSize);

		[DllImport("setupapi.dll", SetLastError = true)]
		private static extern IntPtr SetupDiGetClassDevsW([In] ref Guid ClassGuid, [MarshalAs(UnmanagedType.LPWStr)] string Enumerator, IntPtr parent, uint flags);

		[DllImport("setupapi.dll", SetLastError = true)]
		private static extern bool SetupDiChangeState(IntPtr deviceInfoSet, [In] ref SP_DEVINFO_DATA deviceInfoData);

		[DllImport("setupapi.dll", SetLastError = true)]
		private static extern bool SetupDiRemoveDevice(IntPtr deviceInfoSet, [In] ref SP_DEVINFO_DATA deviceInfoData);

		[DllImport("setupapi.dll", SetLastError = true)]
		private static extern bool SetupDiGetDeviceRegistryPropertyW(IntPtr DeviceInfoSet, [In] ref SP_DEVINFO_DATA DeviceInfoData, uint Property, out uint PropertyRegDataType, IntPtr PropertyBuffer, uint PropertyBufferSize, [In][Out] ref uint RequiredSize);

		[DllImport("setupapi.dll", SetLastError = true)]
		private static extern int CM_Get_DevNode_Status(ref int pulStatus, ref int pulProblemNumber, uint dnDevInst, int ulFlags);

		[DllImport("User32.dll")]
		private static extern int SendMessage(int hWnd, int Msg, int wParam, ref COPYDATASTRUCT lParam);

		[DllImport("user32.dll")]
		private static extern int FindWindow(string lpClassName, string lpWindowName);

		[DllImport("kernel32", CharSet = CharSet.Unicode)]
		public static extern int GetPrivateProfileString(string section, string key, string def, StringBuilder retStr, int bufferSize, string filePath);

		[DllImport("DataAddress.dll")]
		private static extern uint DataAddress(IntPtr data1);

		[DllImport("cfgmgr32.dll")]
		public static extern uint CM_Locate_DevNode(ref uint DevInst, string pDeviceID, uint Flags);

		[DllImport("cfgmgr32.dll", SetLastError = true)]
		public static extern uint CM_Reenumerate_DevNode(uint DevInst, uint Flags);

		public bool FoundDisplay()
		{
			Guid ClassGuid = Guid.Empty;
			IntPtr zero = IntPtr.Zero;
			try
			{
				zero = SetupDiGetClassDevsW(ref ClassGuid, null, IntPtr.Zero, 4u);
				CheckError("SetupDiGetClassDevs");
				SP_DEVINFO_DATA deviceInfoData = default;
				deviceInfoData.cbSize = (uint)Marshal.SizeOf(deviceInfoData);
				uint num = 0u;
				while (true)
				{
					SetupDiEnumDeviceInfo(zero, num, out deviceInfoData);
					if ((long)Marshal.GetLastWin32Error() == 259)
					{
						return false;
					}
					CheckError("SetupDiEnumDeviceInfo");
					if (deviceInfoData.classGuid == Monitor)
					{
						string text = null;
						try
						{
							text = GetStringPropertyForDevice(zero, deviceInfoData, 1u);
						}
						catch
						{
						}
						if (text != null)
						{
							int pulStatus = 0;
							int pulProblemNumber = 0;
							if (CM_Get_DevNode_Status(ref pulStatus, ref pulProblemNumber, deviceInfoData.devInst, 0) == 0 && IsOLEDEdid(text))
							{
								break;
							}
						}
					}
					num++;
				}
				return true;
			}
			catch
			{
			}
			return false;
		}

		private bool IsOLEDEdid(string HWid)
		{
			List<string> list = new List<string>();
			bool result = false;
			list.Add("4C8329A0");
			list.Add("4C834341");
			RegistryKey registryKey = null;
			RegistryKey registryKey2 = null;
			RegistryKey registryKey3 = Registry.LocalMachine.OpenSubKey("System\\CurrentControlSet\\Enum\\DISPLAY");
			string[] subKeyNames = registryKey3.GetSubKeyNames();
			foreach (string name in subKeyNames)
			{
				try
				{
					registryKey = registryKey3.OpenSubKey(name);
					string[] subKeyNames2 = registryKey.GetSubKeyNames();
					string[] array = subKeyNames2;
					foreach (string name2 in array)
					{
						string[] array2 = subKeyNames2;
						for (int k = 0; k < array2.Length; k++)
						{
							_ = array2[k];
							registryKey2 = registryKey.OpenSubKey(name2);
							try
							{
								string[] array3 = (string[])registryKey2.GetValue("HardwareID");
								if (!HWid.Contains(array3[0]))
								{
									continue;
								}
								try
								{
									byte[] array4 = (byte[])registryKey2.OpenSubKey("Device Parameters").GetValue("EDID");
									string item = $"{array4[8]:X2}" + $"{array4[9]:X2}" + $"{array4[10]:X2}" + $"{array4[11]:X2}";
									if (list.Contains(item))
									{
										result = true;
										return result;
									}
								}
								catch
								{
								}
							}
							catch
							{
							}
						}
					}
				}
				catch
				{
				}
			}
			return result;
		}

		private static void CheckError(string message, int lasterror = -1)
		{
			int num = ((lasterror == -1) ? Marshal.GetLastWin32Error() : lasterror);
			if (num != 0)
			{
				throw new ApplicationException($"Error disabling hardware device (Code {num}): {message}");
			}
		}

		private static string GetStringPropertyForDevice(IntPtr info, SP_DEVINFO_DATA devdata, uint propId)
		{
			IntPtr intPtr = IntPtr.Zero;
			try
			{
				uint num = 512u;
				intPtr = Marshal.AllocHGlobal((int)num);
				uint RequiredSize = 0u;
				SetupDiGetDeviceRegistryPropertyW(info, ref devdata, propId, out var _, intPtr, num, ref RequiredSize);
				byte[] array = new byte[RequiredSize];
				Marshal.Copy(intPtr, array, 0, (int)RequiredSize);
				int lastWin32Error = Marshal.GetLastWin32Error();
				if ((long)lastWin32Error == 13)
				{
					return null;
				}
				CheckError("SetupDiGetDeviceProperty", lastWin32Error);
				return Encoding.Unicode.GetString(array);
			}
			finally
			{
				if (intPtr != IntPtr.Zero)
				{
					Marshal.FreeHGlobal(intPtr);
				}
			}
		}

		private int ScanForHardwareChanges()
		{
			uint DevInst = 0u;
			if (CM_Locate_DevNode(ref DevInst, null, 0u) != 0)
			{
				return -1;
			}
			if (CM_Reenumerate_DevNode(DevInst, 0u) != 0)
			{
				return -2;
			}
			return 0;
		}

		private void SetDevice(string HW_ID, uint action)
		{
			Guid ClassGuid = Guid.Empty;
			IntPtr intPtr = IntPtr.Zero;
			try
			{
				intPtr = SetupDiGetClassDevsW(ref ClassGuid, null, IntPtr.Zero, 4u);
				CheckError("SetupDiGetClassDevs");
				SP_DEVINFO_DATA deviceInfoData = default;
				deviceInfoData.cbSize = (uint)Marshal.SizeOf(deviceInfoData);
				uint num = 0u;
				while (true)
				{
					SetupDiEnumDeviceInfo(intPtr, num, out deviceInfoData);
					if ((long)Marshal.GetLastWin32Error() != 259)
					{
						string text = "";
						deviceInfoData.devInst.ToString();
						text = GetStringPropertyForDevice(intPtr, deviceInfoData, 1u);
						if (text != null && text.Contains(HW_ID))
						{
							SP_CLASSINSTALL_HEADER sP_CLASSINSTALL_HEADER = default;
							sP_CLASSINSTALL_HEADER.cbSize = (uint)Marshal.SizeOf(sP_CLASSINSTALL_HEADER);
							sP_CLASSINSTALL_HEADER.InstallFunction = 18u;
							SP_PROPCHANGE_PARAMS classInstallParams = new SP_PROPCHANGE_PARAMS
							{
								ClassInstallHeader = sP_CLASSINSTALL_HEADER,
								StateChange = action,
								Scope = 2u,
								HwProfile = 0u
							};
							SetupDiSetClassInstallParams(intPtr, ref deviceInfoData, ref classInstallParams, (uint)Marshal.SizeOf(classInstallParams));
							CheckError("SetupDiSetClassInstallParams");
							SetupDiChangeState(intPtr, ref deviceInfoData);
							Marshal.GetLastWin32Error();
							CheckError("SetupDiChangeState");
							break;
						}
						num++;
						continue;
					}
					break;
				}
			}
			catch
			{
			}
			finally
			{
				if (intPtr != IntPtr.Zero)
				{
					SetupDiDestroyDeviceInfoList(intPtr);
				}
			}
		}
	}
	public class NvsrPanelCheck
	{
		private struct SP_DEVINFO_DATA
		{
			public uint cbSize;

			public Guid classGuid;

			public uint devInst;

			public IntPtr reserved;
		}

		private struct SP_CLASSINSTALL_HEADER
		{
			public uint cbSize;

			public uint InstallFunction;
		}

		private struct SP_PROPCHANGE_PARAMS
		{
			public SP_CLASSINSTALL_HEADER ClassInstallHeader;

			public uint StateChange;

			public uint Scope;

			public uint HwProfile;
		}

		internal enum StateChangeAction
		{
			Enable = 1,
			Disable,
			PropChange,
			Start,
			Stop
		}

		internal enum Scopes
		{
			Global = 1,
			ConfigSpecific = 2,
			ConfigGeneral = 4
		}

		public enum SPDRP
		{
			SPDRP_DEVICEDESC,
			SPDRP_HARDWAREID,
			SPDRP_COMPATIBLEIDS,
			SPDRP_UNUSED0,
			SPDRP_SERVICE,
			SPDRP_UNUSED1,
			SPDRP_UNUSED2,
			SPDRP_CLASS,
			SPDRP_CLASSGUID,
			SPDRP_DRIVER,
			SPDRP_CONFIGFLAGS,
			SPDRP_MFG,
			SPDRP_FRIENDLYNAME,
			SPDRP_LOCATION_INFORMATION,
			SPDRP_PHYSICAL_DEVICE_OBJECT_NAME,
			SPDRP_CAPABILITIES,
			SPDRP_UI_NUMBER,
			SPDRP_UPPERFILTERS,
			SPDRP_LOWERFILTERS,
			SPDRP_BUSTYPEGUID,
			SPDRP_LEGACYBUSTYPE,
			SPDRP_BUSNUMBER,
			SPDRP_ENUMERATOR_NAME,
			SPDRP_SECURITY,
			SPDRP_SECURITY_SDS,
			SPDRP_DEVTYPE,
			SPDRP_EXCLUSIVE,
			SPDRP_CHARACTERISTICS,
			SPDRP_ADDRESS,
			SPDRP_UI_NUMBER_DESC_FORMAT,
			SPDRP_DEVICE_POWER_DATA,
			SPDRP_REMOVAL_POLICY,
			SPDRP_REMOVAL_POLICY_HW_DEFAULT,
			SPDRP_REMOVAL_POLICY_OVERRIDE,
			SPDRP_INSTALL_STATE,
			SPDRP_LOCATION_PATHS
		}

		public struct COPYDATASTRUCT
		{
			public int dwData;

			public int cbData;

			public uint lpData;
		}

		private const uint DIGCF_DEFAULT = 1u;

		private const uint DIGCF_PRESENT = 2u;

		private const uint DIGCF_ALLCLASSES = 4u;

		private const uint DIGCF_PROFILE = 8u;

		private const uint DIGCF_DEVICEINTERFACE = 16u;

		private const uint ERROR_INVALID_DATA = 13u;

		private const uint ERROR_NO_MORE_ITEMS = 259u;

		private const uint ERROR_ELEMENT_NOT_FOUND = 1168u;

		private const uint DIF_PROPERTYCHANGE = 18u;

		private const int CR_SUCCESS = 0;

		private const int DeviceFailed = 0;

		private const int DeviceDisabled = 1;

		private const int DeviceStopping = 2;

		private const int DeviceRunning = 3;

		private const int DeviceProblem = 4;

		private const int DN_HAS_PROBLEM = 1024;

		private const int CM_PROB_DISABLED = 22;

		private const int DN_PRIVATE_PROBLEM = 32768;

		private const int DN_STARTED = 8;

		private const int CM_LOCATE_DEVNODE_NORMAL = 0;

		private static Guid ComPort = new Guid("4d36e978-e325-11ce-bfc1-08002be10318");

		private static Guid USB = new Guid("36fc9e60-c465-11cf-8056-444553540000");

		private static Guid Sensor = new Guid("5175d334-c371-4806-b3ba-71fd53c9258d");

		private static Guid Net = new Guid("4D36E972-E325-11CE-BFC1-08002BE10318");

		private static Guid CDROM = new Guid("4D36E965-E325-11CE-BFC1-08002BE10318");

		private static Guid DiskDrive = new Guid("4D36E967-E325-11CE-BFC1-08002BE10318");

		private static Guid Display = new Guid("4D36E968-E325-11CE-BFC1-08002BE10318");

		private static Guid FDC = new Guid("4D36E969-E325-11CE-BFC1-08002BE10318");

		private static Guid FloppyDisk = new Guid("4D36E980-E325-11CE-BFC1-08002BE10318");

		private static Guid HDC = new Guid("4D36E96A-E325-11CE-BFC1-08002BE10318");

		private static Guid HIDClass = new Guid("745A17A0-74D3-11D0-B6FE-00A0C90F57DA");

		private static Guid IEEE1394 = new Guid("6BDD1FC1-810F-11D0-BEC7-08002BE2092F");

		private static Guid Image = new Guid("6BDD1FC6-810F-11D0-BEC7-08002BE2092F");

		private static Guid Keyboard = new Guid("4D36E96B-E325-11CE-BFC1-08002BE10318");

		private static Guid Modem = new Guid("4D36E96D-E325-11CE-BFC1-08002BE10318");

		private static Guid Mouse = new Guid("4D36E96F-E325-11CE-BFC1-08002BE10318");

		private static Guid Media = new Guid("4D36E96C-E325-11CE-BFC1-08002BE10318");

		private static Guid Ports = new Guid("4D36E978-E325-11CE-BFC1-08002BE10318");

		private static Guid SCSIAdapter = new Guid("4D36E97B-E325-11CE-BFC1-08002BE10318");

		private static Guid SystemGuid = new Guid("4D36E97D-E325-11CE-BFC1-08002BE10318");

		private static Guid Monitor = new Guid("4d36e96e-e325-11ce-bfc1-08002be10318");

		[DllImport("setupapi.dll", SetLastError = true)]
		private static extern bool SetupDiEnumDeviceInfo(IntPtr deviceInfoSet, uint memberIndex, out SP_DEVINFO_DATA deviceInfoData);

		[DllImport("setupapi.dll", SetLastError = true)]
		private static extern bool SetupDiDestroyDeviceInfoList(IntPtr handle);

		[DllImport("setupapi.dll", SetLastError = true)]
		private static extern bool SetupDiSetClassInstallParams(IntPtr deviceInfoSet, [In] ref SP_DEVINFO_DATA deviceInfoData, [In] ref SP_PROPCHANGE_PARAMS classInstallParams, uint ClassInstallParamsSize);

		[DllImport("setupapi.dll", SetLastError = true)]
		private static extern IntPtr SetupDiGetClassDevsW([In] ref Guid ClassGuid, [MarshalAs(UnmanagedType.LPWStr)] string Enumerator, IntPtr parent, uint flags);

		[DllImport("setupapi.dll", SetLastError = true)]
		private static extern bool SetupDiChangeState(IntPtr deviceInfoSet, [In] ref SP_DEVINFO_DATA deviceInfoData);

		[DllImport("setupapi.dll", SetLastError = true)]
		private static extern bool SetupDiRemoveDevice(IntPtr deviceInfoSet, [In] ref SP_DEVINFO_DATA deviceInfoData);

		[DllImport("setupapi.dll", SetLastError = true)]
		private static extern bool SetupDiGetDeviceRegistryPropertyW(IntPtr DeviceInfoSet, [In] ref SP_DEVINFO_DATA DeviceInfoData, uint Property, out uint PropertyRegDataType, IntPtr PropertyBuffer, uint PropertyBufferSize, [In][Out] ref uint RequiredSize);

		[DllImport("setupapi.dll", SetLastError = true)]
		private static extern int CM_Get_DevNode_Status(ref int pulStatus, ref int pulProblemNumber, uint dnDevInst, int ulFlags);

		[DllImport("User32.dll")]
		private static extern int SendMessage(int hWnd, int Msg, int wParam, ref COPYDATASTRUCT lParam);

		[DllImport("user32.dll")]
		private static extern int FindWindow(string lpClassName, string lpWindowName);

		[DllImport("kernel32", CharSet = CharSet.Unicode)]
		public static extern int GetPrivateProfileString(string section, string key, string def, StringBuilder retStr, int bufferSize, string filePath);

		[DllImport("DataAddress.dll")]
		private static extern uint DataAddress(IntPtr data1);

		[DllImport("cfgmgr32.dll")]
		public static extern uint CM_Locate_DevNode(ref uint DevInst, string pDeviceID, uint Flags);

		[DllImport("cfgmgr32.dll", SetLastError = true)]
		public static extern uint CM_Reenumerate_DevNode(uint DevInst, uint Flags);

		public bool FoundDisplay()
		{
			Guid ClassGuid = Guid.Empty;
			IntPtr zero = IntPtr.Zero;
			try
			{
				zero = SetupDiGetClassDevsW(ref ClassGuid, null, IntPtr.Zero, 4u);
				CheckError("SetupDiGetClassDevs");
				SP_DEVINFO_DATA deviceInfoData = default;
				deviceInfoData.cbSize = (uint)Marshal.SizeOf(deviceInfoData);
				uint num = 0u;
				while (true)
				{
					SetupDiEnumDeviceInfo(zero, num, out deviceInfoData);
					if ((long)Marshal.GetLastWin32Error() == 259)
					{
						return false;
					}
					CheckError("SetupDiEnumDeviceInfo");
					if (deviceInfoData.classGuid == Monitor)
					{
						string text = null;
						try
						{
							text = GetStringPropertyForDevice(zero, deviceInfoData, 1u);
						}
						catch
						{
						}
						if (text != null)
						{
							int pulStatus = 0;
							int pulProblemNumber = 0;
							if (CM_Get_DevNode_Status(ref pulStatus, ref pulProblemNumber, deviceInfoData.devInst, 0) == 0 && IsNvsrEdid(text))
							{
								break;
							}
						}
					}
					num++;
				}
				return true;
			}
			catch
			{
			}
			return false;
		}

		private bool IsNvsrEdid(string HWid)
		{
			List<string> list = new List<string>();
			bool result = false;
			list.Add("FC433530");
			list.Add("5826BC26");
			list.Add("E426E270");
			list.Add("7D0DCB39");
			list.Add("E426E270");
			list.Add("E42670E2");
			list.Add("546414E3");
			list.Add("F5FA55E7");
			list.Add("B66E8159");
			list.Add("3F5955F9");
			list.Add("AAA7EA22");
			list.Add("0278B3AB");
			RegistryKey registryKey = null;
			RegistryKey registryKey2 = null;
			RegistryKey registryKey3 = Registry.LocalMachine.OpenSubKey("System\\CurrentControlSet\\Enum\\DISPLAY");
			string[] subKeyNames = registryKey3.GetSubKeyNames();
			foreach (string name in subKeyNames)
			{
				try
				{
					registryKey = registryKey3.OpenSubKey(name);
					string[] subKeyNames2 = registryKey.GetSubKeyNames();
					string[] array = subKeyNames2;
					foreach (string name2 in array)
					{
						string[] array2 = subKeyNames2;
						for (int k = 0; k < array2.Length; k++)
						{
							_ = array2[k];
							registryKey2 = registryKey.OpenSubKey(name2);
							try
							{
								string[] array3 = (string[])registryKey2.GetValue("HardwareID");
								if (!HWid.Contains(array3[0]))
								{
									continue;
								}
								try
								{
									byte[] array4 = (byte[])registryKey2.OpenSubKey("Device Parameters").GetValue("EDID");
									string item = $"{array4[12]:X2}" + $"{array4[13]:X2}" + $"{array4[14]:X2}" + $"{array4[15]:X2}";
									if (list.Contains(item))
									{
										result = true;
										return result;
									}
								}
								catch
								{
								}
							}
							catch
							{
							}
						}
					}
				}
				catch
				{
				}
			}
			return result;
		}

		private static void CheckError(string message, int lasterror = -1)
		{
			int num = ((lasterror == -1) ? Marshal.GetLastWin32Error() : lasterror);
			if (num != 0)
			{
				throw new ApplicationException($"Error disabling hardware device (Code {num}): {message}");
			}
		}

		private static string GetStringPropertyForDevice(IntPtr info, SP_DEVINFO_DATA devdata, uint propId)
		{
			IntPtr intPtr = IntPtr.Zero;
			try
			{
				uint num = 512u;
				intPtr = Marshal.AllocHGlobal((int)num);
				uint RequiredSize = 0u;
				SetupDiGetDeviceRegistryPropertyW(info, ref devdata, propId, out var _, intPtr, num, ref RequiredSize);
				byte[] array = new byte[RequiredSize];
				Marshal.Copy(intPtr, array, 0, (int)RequiredSize);
				int lastWin32Error = Marshal.GetLastWin32Error();
				if ((long)lastWin32Error == 13)
				{
					return null;
				}
				CheckError("SetupDiGetDeviceProperty", lastWin32Error);
				return Encoding.Unicode.GetString(array);
			}
			finally
			{
				if (intPtr != IntPtr.Zero)
				{
					Marshal.FreeHGlobal(intPtr);
				}
			}
		}

		private int ScanForHardwareChanges()
		{
			uint DevInst = 0u;
			if (CM_Locate_DevNode(ref DevInst, null, 0u) != 0)
			{
				return -1;
			}
			if (CM_Reenumerate_DevNode(DevInst, 0u) != 0)
			{
				return -2;
			}
			return 0;
		}

		private void SetDevice(string HW_ID, uint action)
		{
			Guid ClassGuid = Guid.Empty;
			IntPtr intPtr = IntPtr.Zero;
			try
			{
				intPtr = SetupDiGetClassDevsW(ref ClassGuid, null, IntPtr.Zero, 4u);
				CheckError("SetupDiGetClassDevs");
				SP_DEVINFO_DATA deviceInfoData = default;
				deviceInfoData.cbSize = (uint)Marshal.SizeOf(deviceInfoData);
				uint num = 0u;
				while (true)
				{
					SetupDiEnumDeviceInfo(intPtr, num, out deviceInfoData);
					if ((long)Marshal.GetLastWin32Error() != 259)
					{
						string text = "";
						deviceInfoData.devInst.ToString();
						text = GetStringPropertyForDevice(intPtr, deviceInfoData, 1u);
						if (text != null && text.Contains(HW_ID))
						{
							SP_CLASSINSTALL_HEADER sP_CLASSINSTALL_HEADER = default;
							sP_CLASSINSTALL_HEADER.cbSize = (uint)Marshal.SizeOf(sP_CLASSINSTALL_HEADER);
							sP_CLASSINSTALL_HEADER.InstallFunction = 18u;
							SP_PROPCHANGE_PARAMS classInstallParams = new SP_PROPCHANGE_PARAMS
							{
								ClassInstallHeader = sP_CLASSINSTALL_HEADER,
								StateChange = action,
								Scope = 2u,
								HwProfile = 0u
							};
							SetupDiSetClassInstallParams(intPtr, ref deviceInfoData, ref classInstallParams, (uint)Marshal.SizeOf(classInstallParams));
							CheckError("SetupDiSetClassInstallParams");
							SetupDiChangeState(intPtr, ref deviceInfoData);
							Marshal.GetLastWin32Error();
							CheckError("SetupDiChangeState");
							break;
						}
						num++;
						continue;
					}
					break;
				}
			}
			catch
			{
			}
			finally
			{
				if (intPtr != IntPtr.Zero)
				{
					SetupDiDestroyDeviceInfoList(intPtr);
				}
			}
		}
	}
	internal class PerkeyKB : BaseKB
	{
		private bool _initRead;

		private bool _initPerkeyIO;

		private bool _initHookEvent;

		public bool SupportCustomStaticColor;

		public Color CustomDefaultStaticColor;

		public bool SupportGetMcuVersion;

		public bool SupportMcuNewEffect;

		public string Minor;

		public string Revision;

		private int _perkey_language;

		private int _perkey_type;

		public Class1 myKB_Hook;

		private int _iStatus;

		private int _brightness;

		private int _speed;

		private int _iMode;

		private Color _wave = Color.FromArgb(0, 0, 255);

		private int _iwave;

		private int _iwavefreeze;

		private Color _breath = Color.FromArgb(0, 0, 255);

		private int _ibreath;

		private Color _scan1 = Color.FromArgb(0, 0, 255);

		private Color _scan2 = Color.FromArgb(0, 0, 255);

		private int _iscan;

		private Color _blink = Color.FromArgb(0, 0, 255);

		private int _iblink;

		private Color _random = Color.FromArgb(0, 0, 255);

		private int _irandom;

		private Color _ripple = Color.FromArgb(0, 0, 255);

		private int _iripple;

		private Color _snake = Color.FromArgb(0, 0, 255);

		private int _isnake;

		private Color _fn = Color.FromArgb(0, 0, 255);

		public int _istatic;

		public int Status
		{
			get
			{
				return _iStatus;
			}
			set
			{
				if (_initRead)
				{
					_iStatus = value;
					return;
				}
				InsydeAcpiProt.WriteAcpiStatus(value);
				WriteLog(_iStatus, value, "Status");
				_iStatus = value;
			}
		}

		public int Brightness
		{
			get
			{
				return _brightness;
			}
			set
			{
				if (!_brightness.Equals(value))
				{
					if (_initRead)
					{
						_brightness = value;
						return;
					}
					InsydeAcpiProt.WriteAcpiBrightness(value);
					WriteLog(_brightness, value, "Brightness");
					_brightness = value;
				}
			}
		}

		public int Speed
		{
			get
			{
				return _speed;
			}
			set
			{
				if (!_speed.Equals(value))
				{
					if (_initRead)
					{
						_speed = value;
						return;
					}
					InsydeAcpiProt.WriteAcpiSpeed(value);
					WriteLog(_speed, value, "Speed");
					_speed = value;
				}
			}
		}

		public int Mode
		{
			get
			{
				return _iMode;
			}
			set
			{
				if (!_iMode.Equals(value))
				{
					if (_initRead)
					{
						_iMode = value;
						return;
					}
					InsydeAcpiProt.WriteAcpiMode(value);
					WriteLog(_iMode, value, "Mode");
					_iMode = value;
				}
			}
		}

		public Color Wave
		{
			get
			{
				return _wave;
			}
			set
			{
				if (!_wave.Equals((object?)value))
				{
					if (_initRead)
					{
						_wave = value;
						return;
					}
					InsydeAcpiProt.WriteAcpiWaveColor(value);
					WriteLog(_wave, value, "WaveColor");
					_wave = value;
				}
			}
		}

		public int iWave
		{
			get
			{
				return _iwave;
			}
			set
			{
				if (!_iwave.Equals(value))
				{
					if (_initRead)
					{
						_iwave = value;
						return;
					}
					InsydeAcpiProt.WriteAcpiWaveStatus(value);
					WriteLog(_iwave, value, "WaveStatus");
					_iwave = value;
				}
			}
		}

		public int iWaveFreeze
		{
			get
			{
				return _iwavefreeze;
			}
			set
			{
				if (!_iwavefreeze.Equals(value))
				{
					if (_initRead)
					{
						_iwavefreeze = value;
						return;
					}
					InsydeAcpiProt.WriteAcpiWaveFreeze(value);
					WriteLog(_iwavefreeze, value, "WaveFreeze");
					_iwavefreeze = value;
				}
			}
		}

		public Color Breath
		{
			get
			{
				return _breath;
			}
			set
			{
				if (!_breath.Equals((object?)value))
				{
					if (_initRead)
					{
						_breath = value;
						return;
					}
					InsydeAcpiProt.WriteAcpiBreathColor(value);
					WriteLog(_breath, value, "BreathColor");
					_breath = value;
				}
			}
		}

		public int iBreath
		{
			get
			{
				return _ibreath;
			}
			set
			{
				if (!_ibreath.Equals(value))
				{
					if (_initRead)
					{
						_ibreath = value;
						return;
					}
					InsydeAcpiProt.WriteAcpiBreathStatus(value);
					WriteLog(_ibreath, value, "BreathStatus");
					_ibreath = value;
				}
			}
		}

		public Color Scan1
		{
			get
			{
				return _scan1;
			}
			set
			{
				if (!_scan1.Equals((object?)value))
				{
					if (_initRead)
					{
						_scan1 = value;
						return;
					}
					InsydeAcpiProt.WriteAcpiScanColor1(value);
					WriteLog(_scan1, value, "ScanColor1");
					_scan1 = value;
				}
			}
		}

		public Color Scan2
		{
			get
			{
				return _scan2;
			}
			set
			{
				if (!_scan2.Equals((object?)value))
				{
					if (_initRead)
					{
						_scan2 = value;
						return;
					}
					InsydeAcpiProt.WriteAcpiScanColor2(value);
					WriteLog(_scan2, value, "ScanColor2");
					_scan2 = value;
				}
			}
		}

		public int iScan
		{
			get
			{
				return _iscan;
			}
			set
			{
				if (!_iscan.Equals(value))
				{
					if (_initRead)
					{
						_iscan = value;
						return;
					}
					InsydeAcpiProt.WriteAcpiScanStatus(value);
					WriteLog(_iscan, value, "ScanStatus");
					_iscan = value;
				}
			}
		}

		public Color Blink
		{
			get
			{
				return _blink;
			}
			set
			{
				if (!_blink.Equals((object?)value))
				{
					if (_initRead)
					{
						_blink = value;
						return;
					}
					InsydeAcpiProt.WriteAcpiBlinkColor(value);
					WriteLog(_blink, value, "BlinkColor");
					_blink = value;
				}
			}
		}

		public int iBlink
		{
			get
			{
				return _iblink;
			}
			set
			{
				if (!_iblink.Equals(value))
				{
					if (_initRead)
					{
						_iblink = value;
						return;
					}
					InsydeAcpiProt.WriteAcpiBlinkStatus(value);
					WriteLog(_iblink, value, "BlinkStatus");
					_iblink = value;
				}
			}
		}

		public Color Random
		{
			get
			{
				return _random;
			}
			set
			{
				if (!_random.Equals((object?)value))
				{
					if (_initRead)
					{
						_random = value;
						return;
					}
					InsydeAcpiProt.WriteAcpiRandomColor(value);
					WriteLog(_random, value, "RandomColor");
					_random = value;
				}
			}
		}

		public int iRandom
		{
			get
			{
				return _irandom;
			}
			set
			{
				if (!_irandom.Equals(value))
				{
					if (_initRead)
					{
						_irandom = value;
						return;
					}
					InsydeAcpiProt.WriteAcpiRandomStatus(value);
					WriteLog(_irandom, value, "RandomStatus");
					_irandom = value;
				}
			}
		}

		public Color Ripple
		{
			get
			{
				return _ripple;
			}
			set
			{
				if (!_ripple.Equals((object?)value))
				{
					if (_initRead)
					{
						_ripple = value;
						return;
					}
					InsydeAcpiProt.WriteAcpiRippleColor(value);
					WriteLog(_ripple, value, "RippleColor");
					_ripple = value;
				}
			}
		}

		public int iRipple
		{
			get
			{
				return _iripple;
			}
			set
			{
				if (!_iripple.Equals(value))
				{
					if (_initRead)
					{
						_iripple = value;
						return;
					}
					InsydeAcpiProt.WriteAcpiRippleStatus(value);
					WriteLog(_iripple, value, "RippleStatus");
					_iripple = value;
				}
			}
		}

		public Color Snake
		{
			get
			{
				return _snake;
			}
			set
			{
				if (!_snake.Equals((object?)value))
				{
					if (_initRead)
					{
						_snake = value;
						return;
					}
					InsydeAcpiProt.WriteAcpiSnakeColor(value);
					WriteLog(_snake, value, "SnakeColor");
					_snake = value;
				}
			}
		}

		public int iSnake
		{
			get
			{
				return _isnake;
			}
			set
			{
				if (!_isnake.Equals(value))
				{
					if (_initRead)
					{
						_isnake = value;
						return;
					}
					InsydeAcpiProt.WriteAcpiSnakeStatus(value);
					WriteLog(_isnake, value, "SnakeStatus");
					_isnake = value;
				}
			}
		}

		public Color Fn
		{
			get
			{
				return _fn;
			}
			set
			{
				if (!_fn.Equals((object?)value))
				{
					if (_initRead)
					{
						_fn = value;
						return;
					}
					InsydeAcpiProt.WriteAcpiFnColor(value);
					WriteLog(_fn, value, "FnColor");
					_fn = value;
				}
			}
		}

		public int Static
		{
			get
			{
				return _istatic;
			}
			set
			{
				if (!_istatic.Equals(value))
				{
					if (_initRead)
					{
						_istatic = value;
						return;
					}
					InsydeAcpiProt.WriteAcpiStaticStatus(value);
					WriteLog(_istatic, value, "StaticStatus");
					_istatic = value;
				}
			}
		}

		[DllImport("perkey_api.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr InitPerkeyIo();

		[DllImport("perkey_api.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern void SetLEDStatus(byte cmd, byte data0, byte data1, byte data2, byte data3);

		[DllImport("perkey_api.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern int GetLedData(byte cmd, byte type, byte[] arr, byte size);

		public void FirstRun()
		{
			if (!_initPerkeyIO)
			{
				InitPerkeyIo();
				GetMcuVersion();
				_initPerkeyIO = true;
			}
			InsydeAcpiProt.WriteAcpiStatus(1);
			InsydeAcpiProt.WriteAcpiBrightness(4);
			InsydeAcpiProt.WriteAcpiSpeed(2);
			InsydeAcpiProt.WriteAcpiStaticStatus(0);
			InsydeAcpiProt.PerkeyClearReg();
			if (SupportMcuNewEffect)
			{
				InsydeAcpiProt.WriteAcpiMode(7);
				InsydeAcpiProt.WriteAcpiWaveStatus(3);
			}
			else
			{
				InsydeAcpiProt.WriteAcpiMode(0);
				InsydeAcpiProt.WriteAcpiWaveStatus(0);
			}
			InsydeAcpiProt.WriteAcpiWaveColor(Color.FromArgb(0, 0, 255));
			InsydeAcpiProt.WriteAcpiWaveFreeze(0);
			InsydeAcpiProt.WriteAcpiBreathStatus(0);
			InsydeAcpiProt.WriteAcpiBreathColor(Color.FromArgb(0, 0, 255));
			InsydeAcpiProt.WriteAcpiScanColor1(Color.FromArgb(0, 0, 255));
			InsydeAcpiProt.WriteAcpiScanColor2(Color.FromArgb(0, 0, 255));
			InsydeAcpiProt.WriteAcpiScanStatus(0);
			InsydeAcpiProt.WriteAcpiBlinkStatus(0);
			InsydeAcpiProt.WriteAcpiBlinkColor(Color.FromArgb(0, 0, 255));
			InsydeAcpiProt.WriteAcpiRandomStatus(0);
			InsydeAcpiProt.WriteAcpiRandomColor(Color.FromArgb(0, 0, 255));
			InsydeAcpiProt.WriteAcpiRippleStatus(0);
			InsydeAcpiProt.WriteAcpiRippleColor(Color.FromArgb(0, 0, 255));
			InsydeAcpiProt.WriteAcpiSnakeStatus(0);
			InsydeAcpiProt.WriteAcpiSnakeColor(Color.FromArgb(0, 0, 255));
			InsydeAcpiProt.WriteAcpiFnColor(Color.FromArgb(255, 0, 0));
			if (Global.features.SupportPerkeyDefaultStaticColor)
			{
				ResetWmi13ToDefault();
				SupportCustomStaticColor = true;
				CustomDefaultStaticColor = GetDefaultLeftColor();
			}
			else
			{
				SupportCustomStaticColor = false;
			}
		}

		private Color GetDefaultLeftColor()
		{
			byte[] _copy = new byte[256];
			CopyWmi13(ref _copy);
			return Color.FromArgb(_copy[2], _copy[3], _copy[4]);
		}

		private void GetPerkeyLayoutInfo()
		{
			byte[] array = new byte[1];
			GetLedData(17, 1, array, Convert.ToByte(array.Length));
			_perkey_language = array[0] & 0xF;
			_perkey_type = (array[0] >> 4) & 0xF;
			WriteLog("MCU_0x01", array[0].ToString("X2"));
		}

		private int GetPerkeyLanguage()
		{
			int num = 0;
			byte[] _copy = new byte[256];
			CopyWmi13(ref _copy);
			if (_copy[15] == 243)
			{
				return _perkey_language;
			}
			return (_copy[15] >> 4) & 0xF;
		}

		public void Init()
		{
			if (_initHookEvent.Equals(obj: false))
			{
				myKB_Hook = new Class1();
				myKB_Hook.KeyPress += MyKB_Hook_KeyPress;
				_initHookEvent = true;
			}
			_initRead = true;
			Status = InsydeAcpiProt.ReadAcpiStatus();
			Brightness = InsydeAcpiProt.ReadAcpiBrightness();
			Speed = InsydeAcpiProt.ReadAcpiSpeed();
			Static = InsydeAcpiProt.ReadAcpiStaticStatus();
			Mode = InsydeAcpiProt.ReadAcpiMode();
			Wave = InsydeAcpiProt.ReadAcpiWaveColor();
			iWave = InsydeAcpiProt.ReadAcpiWaveStatus();
			iWaveFreeze = InsydeAcpiProt.ReadAcpiWaveFreeze();
			Breath = InsydeAcpiProt.ReadAcpiBreathColor();
			iBreath = InsydeAcpiProt.ReadAcpiBreathStatus();
			Scan1 = InsydeAcpiProt.ReadAcpiScanColor1();
			Scan2 = InsydeAcpiProt.ReadAcpiScanColor2();
			iScan = InsydeAcpiProt.ReadAcpiScanStatus();
			Blink = InsydeAcpiProt.ReadAcpiBlinkColor();
			iBlink = InsydeAcpiProt.ReadAcpiBlinkStatus();
			Random = InsydeAcpiProt.ReadAcpiRandomColor();
			iRandom = InsydeAcpiProt.ReadAcpiRandomStatus();
			Ripple = InsydeAcpiProt.ReadAcpiRippleColor();
			iRipple = InsydeAcpiProt.ReadAcpiRippleStatus();
			Snake = InsydeAcpiProt.ReadAcpiSnakeColor();
			iSnake = InsydeAcpiProt.ReadAcpiSnakeStatus();
			Static = InsydeAcpiProt.ReadAcpiStaticStatus();
			Fn = InsydeAcpiProt.ReadAcpiFnColor();
			_initRead = false;
			if (!_initPerkeyIO)
			{
				InitPerkeyIo();
				GetMcuVersion();
				GetPerkeyLayoutInfo();
				_initPerkeyIO = true;
			}
			if (Status.Equals(0))
			{
				SetLEDStatus(9, 0, 0, 0, 0);
			}
			if (Static == 1)
			{
				ClearColor();
				LoadStaticColor();
			}
			else
			{
				ClearColor();
				SetMode();
			}
			SetStatus();
		}

		private void GetMcuVersion()
		{
			byte[] array = new byte[2];
			GetLedData(17, 4, array, Convert.ToByte(array.Length));
			byte[] array2 = new byte[9];
			byte[] array3 = new byte[3];
			GetLedData(17, 5, array3, Convert.ToByte(array3.Length));
			Array.Copy(array3, 0, array2, 0, 3);
			GetLedData(17, 6, array3, Convert.ToByte(array3.Length));
			Array.Copy(array3, 0, array2, 3, 3);
			GetLedData(17, 7, array3, Convert.ToByte(array3.Length));
			Array.Copy(array3, 0, array2, 6, 3);
			int num = Array.IndexOf(array2, Convert.ToByte(36));
			if (num > 0)
			{
				for (int i = num; i < array2.Length; i++)
				{
					array2[i] = 0;
				}
			}
			ClearColor();
			GetLedData(17, 16, array3, Convert.ToByte(array3.Length));
			if ((array3[0] & 1) == 1)
			{
				SupportMcuNewEffect = true;
			}
			if (array[0] >= 48 && array[0] <= 57 && array[1] >= 48 && array[1] <= 57)
			{
				SupportGetMcuVersion = true;
				Minor = Encoding.ASCII.GetString(array);
				Revision = Encoding.ASCII.GetString(array2);
			}
			else
			{
				SupportGetMcuVersion = false;
			}
		}

		public void LoadStaticColor()
		{
			byte[] array = new byte[384];
			InsydeAcpiProt.ReadPerkeyAllStaticColor(ref array[0]);
			byte b = 0;
			for (int i = 0; i < 6; i++)
			{
				for (int j = 0; j < 20; j++)
				{
					byte red = array[64 * i + j * 3 + j / 5];
					byte green = array[64 * i + j * 3 + j / 5 + 1];
					byte blue = array[64 * i + j * 3 + j / 5 + 2];
					if (!red.Equals(0) || !green.Equals(0) || !blue.Equals(0))
					{
						Color color = Color.FromArgb(red, green, blue);
						b = Convert.ToByte((i << 5) | j);
						SetStaticColor(b, color);
					}
				}
			}
			SetStatus();
		}

		private void MyKB_Hook_KeyPress(object sender, EventArgs e)
		{
			KeyboardEventArgs e2 = e as KeyboardEventArgs;
			if (Mode.Equals(5))
			{
				if (e2.Status != 0)
				{
					return;
				}
				uint num = (uint)e2.KeyValue;
				if (num == 57398)
				{
					num = 54u;
				}
				if (num >> 8 == 224)
				{
					num |= 0x80;
				}
				if (num != 0)
				{
					int perkeyRippleStatus = Global.KB.GetPerkeyRippleStatus();
					Color perkeyRippleColor = Global.KB.GetPerkeyRippleColor();
					switch (perkeyRippleStatus)
					{
					case 0:
						SetLEDStatus(7, byte.MaxValue, (byte)num, 0, 0);
						break;
					case 1:
						SetLEDStatus(7, (byte)num, perkeyRippleColor.R, perkeyRippleColor.G, perkeyRippleColor.B);
						break;
					case 2:
						SetLEDStatus(8, byte.MaxValue, (byte)num, 0, 0);
						break;
					case 3:
						SetLEDStatus(8, (byte)num, perkeyRippleColor.R, perkeyRippleColor.G, perkeyRippleColor.B);
						break;
					}
				}
			}
			else if (Mode.Equals(11) && ((uint)e2.KeyValue).Equals(111u))
			{
				if (e2.Status.Equals(0))
				{
					TriggerFnEffect();
				}
				else
				{
					SetLEDStatus(0, 12, 0, 0, 0);
				}
			}
		}

		public void UpdateStatus()
		{
			Status = InsydeAcpiProt.ReadAcpiStatus();
		}

		public void SetBrightnessLevel()
		{
			int num = 0;
			SetBrightnessValue(Brightness switch
			{
				1 => 2, 
				2 => 4, 
				3 => 6, 
				4 => 10, 
				_ => 0, 
			});
		}

		private void SetBrightnessValue(int value)
		{
			if (Status.Equals(0))
			{
				SetLEDStatus(9, 0, 0, 0, 0);
			}
			else
			{
				SetLEDStatus(9, (byte)value, (byte)Speed, 0, 0);
			}
		}

		public void UpdateBrightness()
		{
			Brightness = InsydeAcpiProt.ReadAcpiBrightness();
		}

		public void SetBrightnessDown()
		{
			Brightness = InsydeAcpiProt.ReadAcpiBrightness();
			Status = 1;
			if (Brightness != 1)
			{
				Brightness--;
			}
			SetBrightnessLevel();
		}

		public void SetBrightnessUp()
		{
			Brightness = InsydeAcpiProt.ReadAcpiBrightness();
			Status = 1;
			if (Brightness != 4)
			{
				Brightness++;
			}
			SetBrightnessLevel();
		}

		public void SetOverrideBootEffect(int value)
		{
			byte[] bytes = BitConverter.GetBytes(503316480 + value);
			InsydeAcpiProt.SetDCHU_Data(121, bytes, bytes.Length);
			SetLEDStatus(32, (byte)value, 0, 0, 0);
		}

		public void SetMode()
		{
			switch (Mode)
			{
			case 0:
				SetWaveMode();
				break;
			case 1:
				if (iBreath.Equals(0))
				{
					SetBreathRandomMode();
				}
				else
				{
					SetBreathColorMode(Breath);
				}
				break;
			case 2:
				if (iBlink.Equals(0))
				{
					SetBlinkRandomMode();
				}
				else
				{
					SetBlinkColorMode(Blink);
				}
				break;
			case 3:
				SetRandomMode();
				break;
			case 4:
				SetScanMode();
				break;
			case 5:
				switch (iRipple)
				{
				case 0:
					SetRippleRandomMode();
					break;
				case 1:
					SetRippleColorMode(Ripple);
					break;
				case 2:
					SetFIAORandomMode();
					break;
				case 3:
					SetFIAOColorMode(Ripple);
					break;
				}
				myKB_Hook.Enable = true;
				break;
			case 6:
				SetSnakeMode();
				break;
			case 7:
				if (iWave < 8)
				{
					SetWaveMode(iWave);
				}
				else
				{
					SetWaveMode(iWave, Wave);
				}
				break;
			case 8:
				if (iScan.Equals(0))
				{
					SetScanRandomMode();
				}
				else
				{
					SetScanColorMode(Scan1, Scan2);
				}
				break;
			case 9:
				if (iRandom.Equals(0))
				{
					SetRandomRandomMode();
				}
				else
				{
					SetRandomColorMode(Random);
				}
				break;
			case 10:
				if (iSnake < 4)
				{
					SetSnakeMode(iSnake);
				}
				else
				{
					SetSnakeMode(iSnake, Snake);
				}
				break;
			case 11:
				SetFnColorMode(Fn);
				myKB_Hook.Enable = true;
				break;
			}
			SetStatus();
		}

		public void ClearColor()
		{
			SetLEDStatus(0, 12, 0, 0, 0);
			Thread.Sleep(100);
		}

		public void SetStatus()
		{
			if (Status.Equals(1))
			{
				SetBrightnessLevel();
			}
			else
			{
				SetLEDStatus(9, 0, 0, 0, 0);
			}
		}

		public void SetStaticColor(byte key, Color color)
		{
			SetLEDStatus(1, key, color.R, color.G, color.B);
		}

		public void SetWaveMode()
		{
			Mode = 0;
			SetLEDStatus(0, 4, 0, 0, 0);
			SetStatus();
		}

		public void SetWaveMode(int wave_mode)
		{
			iWave = wave_mode;
			Mode = 7;
			switch (wave_mode)
			{
			case 0:
				SetLEDStatus(21, 113, 0, 0, 0);
				break;
			case 1:
				SetLEDStatus(21, 114, 0, 0, 0);
				break;
			case 2:
				SetLEDStatus(21, 115, 0, 0, 0);
				break;
			case 3:
				SetLEDStatus(21, 116, 0, 0, 0);
				break;
			case 4:
				SetLEDStatus(21, 117, 0, 0, 0);
				break;
			case 5:
				SetLEDStatus(21, 118, 0, 0, 0);
				break;
			case 6:
				SetLEDStatus(21, 119, 0, 0, 0);
				break;
			case 7:
				SetLEDStatus(21, 120, 0, 0, 0);
				break;
			}
			SetStatus();
		}

		public void SetWaveMode(int wave_mode, Color color)
		{
			if (color.Equals((object?)Color.FromArgb(0, 0, 0)))
			{
				color = Color.FromArgb(255, 0, 0);
			}
			iWave = wave_mode;
			Wave = color;
			Mode = 7;
			switch (wave_mode)
			{
			case 8:
				SetLEDStatus(21, 161, color.R, color.G, color.B);
				break;
			case 9:
				SetLEDStatus(21, 162, color.R, color.G, color.B);
				break;
			case 10:
				SetLEDStatus(21, 163, color.R, color.G, color.B);
				break;
			case 11:
				SetLEDStatus(21, 164, color.R, color.G, color.B);
				break;
			case 12:
				SetLEDStatus(21, 165, color.R, color.G, color.B);
				break;
			case 13:
				SetLEDStatus(21, 166, color.R, color.G, color.B);
				break;
			case 14:
				SetLEDStatus(21, 167, color.R, color.G, color.B);
				break;
			case 15:
				SetLEDStatus(21, 168, color.R, color.G, color.B);
				break;
			}
			SetStatus();
		}

		public void SetBreathRandomMode()
		{
			iBreath = 0;
			Mode = 1;
			SetLEDStatus(10, 0, 0, 0, 0);
			SetStatus();
		}

		public void SetBreathColorMode(Color color)
		{
			if (color.Equals((object?)Color.FromArgb(0, 0, 0)))
			{
				color = Color.FromArgb(255, 0, 0);
			}
			iBreath = 1;
			Breath = color;
			Mode = 1;
			SetLEDStatus(10, 170, color.R, color.G, color.B);
			SetStatus();
		}

		public void SetScanMode()
		{
			Mode = 4;
			SetLEDStatus(0, 10, 0, 0, 0);
			SetStatus();
		}

		public void SetScanRandomMode()
		{
			iScan = 0;
			Mode = 8;
			SetLEDStatus(0, 10, 0, 0, 0);
			SetStatus();
		}

		public void SetScanColorMode(Color color1, Color color2)
		{
			if (color1.Equals((object?)Color.FromArgb(0, 0, 0)) && color2.Equals((object?)Color.FromArgb(0, 0, 0)))
			{
				color1 = Color.FromArgb(255, 0, 0);
				color2 = Color.FromArgb(255, 0, 0);
			}
			iScan = 1;
			Scan1 = color1;
			Scan2 = color2;
			Mode = 8;
			SetLEDStatus(23, 161, color1.R, color1.G, color1.B);
			SetLEDStatus(23, 162, color2.R, color2.G, color2.B);
			SetStatus();
		}

		public void SetBlinkRandomMode()
		{
			iBlink = 0;
			Mode = 2;
			SetLEDStatus(11, 0, 0, 0, 0);
			SetStatus();
		}

		public void SetBlinkColorMode(Color color)
		{
			if (color.Equals((object?)Color.FromArgb(0, 0, 0)))
			{
				color = Color.FromArgb(255, 0, 0);
			}
			iBlink = 1;
			Blink = color;
			Mode = 2;
			SetLEDStatus(11, 170, color.R, color.G, color.B);
			SetStatus();
		}

		public void SetRandomMode()
		{
			Mode = 3;
			SetLEDStatus(0, 9, 0, 0, 0);
			SetStatus();
		}

		public void SetRandomRandomMode()
		{
			iRandom = 0;
			Mode = 9;
			SetLEDStatus(0, 9, 0, 0, 0);
			SetStatus();
		}

		public void SetRandomColorMode(Color color)
		{
			if (color.Equals((object?)Color.FromArgb(0, 0, 0)))
			{
				color = Color.FromArgb(255, 0, 0);
			}
			iRandom = 1;
			Random = color;
			Mode = 9;
			SetLEDStatus(24, 161, color.R, color.G, color.B);
			SetStatus();
		}

		public void SetRippleRandomMode()
		{
			iRipple = 0;
			Mode = 5;
			SetLEDStatus(7, 0, 0, 0, 0);
			SetStatus();
		}

		public void SetRippleColorMode(Color color)
		{
			if (color.Equals((object?)Color.FromArgb(0, 0, 0)))
			{
				color = Color.FromArgb(255, 0, 0);
			}
			iRipple = 1;
			Ripple = color;
			Mode = 5;
			SetLEDStatus(7, 0, 0, 0, 0);
			SetStatus();
		}

		public void SetFIAORandomMode()
		{
			iRipple = 2;
			Mode = 5;
			SetLEDStatus(7, 0, 0, 0, 0);
			SetStatus();
		}

		public void SetFIAOColorMode(Color color)
		{
			if (color.Equals((object?)Color.FromArgb(0, 0, 0)))
			{
				color = Color.FromArgb(255, 0, 0);
			}
			iRipple = 3;
			Ripple = color;
			Mode = 5;
			SetLEDStatus(7, 0, 0, 0, 0);
			SetStatus();
		}

		public void UpdateRippleColor()
		{
			Ripple = InsydeAcpiProt.ReadAcpiRippleColor();
		}

		public void UpdateRippleStatus()
		{
			iRipple = InsydeAcpiProt.ReadAcpiRippleStatus();
		}

		public void SetSnakeMode()
		{
			Mode = 6;
			SetLEDStatus(0, 11, 0, 0, 0);
			SetStatus();
		}

		public void SetSnakeMode(int snakeMode)
		{
			iSnake = snakeMode;
			Mode = 10;
			switch (snakeMode)
			{
			case 0:
				SetLEDStatus(22, 113, 0, 0, 0);
				break;
			case 1:
				SetLEDStatus(22, 114, 0, 0, 0);
				break;
			case 2:
				SetLEDStatus(22, 115, 0, 0, 0);
				break;
			case 3:
				SetLEDStatus(22, 116, 0, 0, 0);
				break;
			}
			SetStatus();
		}

		public void SetSnakeMode(int snakeMode, Color color)
		{
			if (color.Equals((object?)Color.FromArgb(0, 0, 0)))
			{
				color = Color.FromArgb(255, 0, 0);
			}
			iSnake = snakeMode;
			Snake = color;
			Mode = 10;
			switch (snakeMode)
			{
			case 4:
				SetLEDStatus(22, 161, color.R, color.G, color.B);
				break;
			case 5:
				SetLEDStatus(22, 162, color.R, color.G, color.B);
				break;
			case 6:
				SetLEDStatus(22, 163, color.R, color.G, color.B);
				break;
			case 7:
				SetLEDStatus(22, 164, color.R, color.G, color.B);
				break;
			}
			SetStatus();
		}

		public void SetFnColorMode(Color color)
		{
			if (color.Equals((object?)Color.FromArgb(0, 0, 0)))
			{
				color = Color.FromArgb(255, 0, 0);
			}
			Fn = color;
			Mode = 11;
			SetLEDStatus(0, 12, 0, 0, 0);
		}

		public void UpdateFnColor()
		{
			Fn = InsydeAcpiProt.ReadAcpiFnColor();
		}

		public void TriggerFnEffect()
		{
			SetLEDStatus(1, 0, Fn.R, Fn.G, Fn.B);
			SetLEDStatus(1, 1, Fn.R, Fn.G, Fn.B);
			SetLEDStatus(1, 2, Fn.R, Fn.G, Fn.B);
			SetLEDStatus(1, 3, Fn.R, Fn.G, Fn.B);
			SetLEDStatus(1, 5, Fn.R, Fn.G, Fn.B);
			SetLEDStatus(1, 6, Fn.R, Fn.G, Fn.B);
			SetLEDStatus(1, 7, Fn.R, Fn.G, Fn.B);
			SetLEDStatus(1, 8, Fn.R, Fn.G, Fn.B);
			SetLEDStatus(1, 9, Fn.R, Fn.G, Fn.B);
			SetLEDStatus(1, 10, Fn.R, Fn.G, Fn.B);
			SetLEDStatus(1, 11, Fn.R, Fn.G, Fn.B);
			SetLEDStatus(1, 12, Fn.R, Fn.G, Fn.B);
			SetLEDStatus(1, 33, Fn.R, Fn.G, Fn.B);
			SetLEDStatus(1, 35, Fn.R, Fn.G, Fn.B);
			SetLEDStatus(1, 49, Fn.R, Fn.G, Fn.B);
			SetLEDStatus(1, 50, Fn.R, Fn.G, Fn.B);
			SetLEDStatus(1, 51, Fn.R, Fn.G, Fn.B);
			SetLEDStatus(1, 83, Fn.R, Fn.G, Fn.B);
			if (GetPerkeyLanguage() != 3)
			{
				SetLEDStatus(1, 115, Fn.R, Fn.G, Fn.B);
			}
			SetLEDStatus(1, 47, Fn.R, Fn.G, Fn.B);
			if (GetPerkeyLanguage() != 2)
			{
				SetLEDStatus(1, 46, Fn.R, Fn.G, Fn.B);
			}
			SetLEDStatus(1, 162, Fn.R, Fn.G, Fn.B);
		}

		private string ColorToString(Color color)
		{
			return color.R + "_" + color.G + "_" + color.B;
		}

		private void WriteLog(int before, int after, string attribute)
		{
			StringBuilder stringBuilder = new StringBuilder("Clevo^");
			stringBuilder.Append(attribute + "^" + after);
			stringBuilder.Append("\n\n");
			stringBuilder.Append("KB Type: " + GetKBType() + "\n");
			stringBuilder.Append("Set " + attribute + ": " + before + " -> " + after);
			ClevoLog.Write(stringBuilder.ToString());
		}

		private void WriteLog(Color before, Color after, string attribute)
		{
			StringBuilder stringBuilder = new StringBuilder("Clevo^");
			stringBuilder.Append(attribute + "^" + ColorToString(after));
			stringBuilder.Append("\n\n");
			stringBuilder.Append("KB Type: " + GetKBType() + "\n");
			stringBuilder.Append("Set " + attribute + ": " + ColorToString(before) + " -> " + ColorToString(after));
			ClevoLog.Write(stringBuilder.ToString());
		}

		private void WriteLog(string attribute, string message)
		{
			StringBuilder stringBuilder = new StringBuilder("Clevo_");
			stringBuilder.Append(attribute + "_" + message);
			stringBuilder.Append("\n\n");
			stringBuilder.Append("KB Type: " + GetKBType() + "\n");
			ClevoLog.Write(stringBuilder.ToString());
			Thread.Sleep(30);
		}
	}
	public class RegistryMonitor : IDisposable
	{
		private const int KEY_QUERY_VALUE = 1;

		private const int KEY_NOTIFY = 16;

		private const int STANDARD_RIGHTS_READ = 131072;

		private static readonly IntPtr HKEY_CLASSES_ROOT = new IntPtr(int.MinValue);

		private static readonly IntPtr HKEY_CURRENT_USER = new IntPtr(-2147483647);

		private static readonly IntPtr HKEY_LOCAL_MACHINE = new IntPtr(-2147483646);

		private static readonly IntPtr HKEY_USERS = new IntPtr(-2147483645);

		private static readonly IntPtr HKEY_PERFORMANCE_DATA = new IntPtr(-2147483644);

		private static readonly IntPtr HKEY_CURRENT_CONFIG = new IntPtr(-2147483643);

		private static readonly IntPtr HKEY_DYN_DATA = new IntPtr(-2147483642);

		private IntPtr _registryHive;

		private string _registrySubName;

		private object _threadLock = new object();

		private Thread _thread;

		private bool _disposed;

		private ManualResetEvent _eventTerminate = new ManualResetEvent(initialState: false);

		private RegChangeNotifyFilter _regFilter = RegChangeNotifyFilter.Key | RegChangeNotifyFilter.Attribute | RegChangeNotifyFilter.Value | RegChangeNotifyFilter.Security;

		public RegChangeNotifyFilter RegChangeNotifyFilter
		{
			get
			{
				return _regFilter;
			}
			set
			{
				lock (_threadLock)
				{
					if (IsMonitoring)
					{
						throw new InvalidOperationException("Monitoring thread is already running");
					}
					_regFilter = value;
				}
			}
		}

		public bool IsMonitoring => _thread != null;

		public event EventHandler RegChanged;

		public event ErrorEventHandler Error;

		[DllImport("advapi32.dll", SetLastError = true)]
		private static extern int RegOpenKeyEx(IntPtr hKey, string subKey, uint options, int samDesired, out IntPtr phkResult);

		[DllImport("advapi32.dll", SetLastError = true)]
		private static extern int RegNotifyChangeKeyValue(IntPtr hKey, bool bWatchSubtree, RegChangeNotifyFilter dwNotifyFilter, IntPtr hEvent, bool fAsynchronous);

		[DllImport("advapi32.dll", SetLastError = true)]
		private static extern int RegCloseKey(IntPtr hKey);

		protected virtual void OnRegChanged()
		{
			RegChanged?.Invoke(this, null);
		}

		protected virtual void OnError(Exception e)
		{
			Error?.Invoke(this, new ErrorEventArgs(e));
		}

		public RegistryMonitor(RegistryKey registryKey)
		{
			InitRegistryKey(registryKey.Name);
		}

		public RegistryMonitor(string name)
		{
			if (name == null || name.Length == 0)
			{
				throw new ArgumentNullException("name");
			}
			InitRegistryKey(name);
		}

		public RegistryMonitor(RegistryHive registryHive, string subKey)
		{
			InitRegistryKey(registryHive, subKey);
		}

		public void Dispose()
		{
			Stop();
			_disposed = true;
			GC.SuppressFinalize(this);
		}

		private void InitRegistryKey(RegistryHive hive, string name)
		{
			switch (hive)
			{
			case RegistryHive.ClassesRoot:
				_registryHive = HKEY_CLASSES_ROOT;
				break;
			case RegistryHive.CurrentConfig:
				_registryHive = HKEY_CURRENT_CONFIG;
				break;
			case RegistryHive.CurrentUser:
				_registryHive = HKEY_CURRENT_USER;
				break;
			case (RegistryHive)(-2147483642):
				_registryHive = HKEY_DYN_DATA;
				break;
			case RegistryHive.LocalMachine:
				_registryHive = HKEY_LOCAL_MACHINE;
				break;
			case RegistryHive.PerformanceData:
				_registryHive = HKEY_PERFORMANCE_DATA;
				break;
			case RegistryHive.Users:
				_registryHive = HKEY_USERS;
				break;
			default:
				throw new InvalidEnumArgumentException("hive", (int)hive, typeof(RegistryHive));
			}
			_registrySubName = name;
		}

		private void InitRegistryKey(string name)
		{
			string[] array = name.Split(new char[1] { '\\' });
			switch (array[0])
			{
			case "HKEY_CLASSES_ROOT":
			case "HKCR":
				_registryHive = HKEY_CLASSES_ROOT;
				break;
			case "HKEY_CURRENT_USER":
			case "HKCU":
				_registryHive = HKEY_CURRENT_USER;
				break;
			case "HKEY_LOCAL_MACHINE":
			case "HKLM":
				_registryHive = HKEY_LOCAL_MACHINE;
				break;
			case "HKEY_USERS":
				_registryHive = HKEY_USERS;
				break;
			case "HKEY_CURRENT_CONFIG":
				_registryHive = HKEY_CURRENT_CONFIG;
				break;
			default:
				_registryHive = IntPtr.Zero;
				throw new ArgumentException("The registry hive '" + array[0] + "' is not supported", "value");
			}
			_registrySubName = string.Join("\\", array, 1, array.Length - 1);
		}

		public void Start()
		{
			if (_disposed)
			{
				throw new ObjectDisposedException(null, "This instance is already disposed");
			}
			lock (_threadLock)
			{
				if (!IsMonitoring)
				{
					_eventTerminate.Reset();
					_thread = new Thread(MonitorThread);
					_thread.IsBackground = true;
					_thread.Start();
				}
			}
		}

		public void Stop()
		{
			if (_disposed)
			{
				throw new ObjectDisposedException(null, "This instance is already disposed");
			}
			lock (_threadLock)
			{
				Thread thread = _thread;
				if (thread != null)
				{
					_eventTerminate.Set();
					thread.Join();
				}
			}
		}

		private void MonitorThread()
		{
			try
			{
				ThreadLoop();
			}
			catch (Exception e)
			{
				OnError(e);
			}
			_thread = null;
		}

		private void ThreadLoop()
		{
			int num = RegOpenKeyEx(_registryHive, _registrySubName, 0u, 131089, out var phkResult);
			if (num != 0)
			{
				throw new Win32Exception(num);
			}
			try
			{
				AutoResetEvent autoResetEvent = new AutoResetEvent(initialState: false);
				WaitHandle[] waitHandles = new WaitHandle[2] { autoResetEvent, _eventTerminate };
				while (!_eventTerminate.WaitOne(0, exitContext: true))
				{
					num = RegNotifyChangeKeyValue(phkResult, bWatchSubtree: true, _regFilter, autoResetEvent.Handle, fAsynchronous: true);
					if (num != 0)
					{
						throw new Win32Exception(num);
					}
					if (WaitHandle.WaitAny(waitHandles) == 0)
					{
						OnRegChanged();
					}
				}
			}
			finally
			{
				if (phkResult != IntPtr.Zero)
				{
					RegCloseKey(phkResult);
				}
			}
		}
	}
	[Flags]
	public enum RegChangeNotifyFilter
	{
		Key = 1,
		Attribute = 2,
		Value = 4,
		Security = 8
	}
	internal class RGBKB : BaseKB
	{
		private int _iStatus;

		private Color _all = Color.FromArgb(0, 0, 255);

		private Color _left = Color.FromArgb(255, 0, 0);

		private int _iLeft;

		private Color _mid = Color.FromArgb(0, 255, 0);

		private int _iMid;

		private Color _right = Color.FromArgb(0, 0, 255);

		private int _iRight;

		private Color _tp = Color.FromArgb(0, 0, 255);

		private int _itp;

		private Color _logo = Color.FromArgb(0, 255, 0);

		private int _ilogo;

		private Color _lightBar = Color.FromArgb(0, 0, 255);

		private int _ilightbar;

		private int _brightness;

		private int _iMode;

		private const int PAGE_SIZE = 256;

		private bool _initRead;

		private int _kbType = 2;

		private byte[] _wmi13;

		private List<Color> color_list;

		private byte ToggleRGBColor_index;

		private int color_type;

		public int Status
		{
			get
			{
				return _iStatus;
			}
			set
			{
				if (_initRead)
				{
					_iStatus = value;
					return;
				}
				InsydeAcpiProt.WriteAcpiStatus(value);
				WriteLog(_iStatus, value, "Status");
				_iStatus = value;
			}
		}

		public Color All
		{
			get
			{
				return _all;
			}
			set
			{
				if (!_all.Equals((object?)value))
				{
					if (_initRead)
					{
						_all = value;
						return;
					}
					InsydeAcpiProt.WriteAcpiAllColor(value);
					WriteLog(_all, value, "AllColor");
					_all = value;
				}
			}
		}

		public Color Left
		{
			get
			{
				return _left;
			}
			set
			{
				if (!_left.Equals((object?)value))
				{
					if (_initRead)
					{
						_left = value;
						return;
					}
					InsydeAcpiProt.WriteAcpiLeftColor(value);
					WriteLog(_left, value, "LeftColor");
					_left = value;
				}
			}
		}

		public int iLeft
		{
			get
			{
				return _iLeft;
			}
			set
			{
				if (!_iLeft.Equals(value))
				{
					if (_initRead)
					{
						_iLeft = value;
						return;
					}
					InsydeAcpiProt.WriteAcpiLeftStatus(value);
					WriteLog(_iLeft, value, "LeftStatus");
					_iLeft = value;
				}
			}
		}

		public Color Mid
		{
			get
			{
				return _mid;
			}
			set
			{
				if (!_mid.Equals((object?)value))
				{
					if (_initRead)
					{
						_mid = value;
						return;
					}
					InsydeAcpiProt.WriteAcpiMidColor(value);
					WriteLog(_mid, value, "MidColor");
					_mid = value;
				}
			}
		}

		public int iMid
		{
			get
			{
				return _iMid;
			}
			set
			{
				if (!_iMid.Equals(value))
				{
					if (_initRead)
					{
						_iMid = value;
						return;
					}
					InsydeAcpiProt.WriteAcpiMidStatus(value);
					WriteLog(_iMid, value, "MidStatus");
					_iMid = value;
				}
			}
		}

		public Color Right
		{
			get
			{
				return _right;
			}
			set
			{
				if (!_right.Equals((object?)value))
				{
					if (_initRead)
					{
						_right = value;
						return;
					}
					InsydeAcpiProt.WriteAcpiRightColor(value);
					WriteLog(_right, value, "RightColor");
					_right = value;
				}
			}
		}

		public int iRight
		{
			get
			{
				return _iRight;
			}
			set
			{
				if (!_iRight.Equals(value))
				{
					if (_initRead)
					{
						_iRight = value;
						return;
					}
					InsydeAcpiProt.WriteAcpiRightStatus(value);
					WriteLog(_iRight, value, "RightStatus");
					_iRight = value;
				}
			}
		}

		public Color TP
		{
			get
			{
				return _tp;
			}
			set
			{
				if (!_tp.Equals((object?)value))
				{
					if (_initRead)
					{
						_tp = value;
						return;
					}
					InsydeAcpiProt.WriteAcpiTPColor(value);
					WriteLog(_tp, value, "TPColor");
					_tp = value;
				}
			}
		}

		public int iTp
		{
			get
			{
				return _itp;
			}
			set
			{
				if (!_itp.Equals(value))
				{
					if (_initRead)
					{
						_itp = value;
						return;
					}
					InsydeAcpiProt.WriteAcpiTPStatus(value);
					WriteLog(_itp, value, "TPStatus");
					_itp = value;
				}
			}
		}

		public Color Logo
		{
			get
			{
				return _logo;
			}
			set
			{
				if (!_logo.Equals((object?)value))
				{
					if (_initRead)
					{
						_logo = value;
						return;
					}
					InsydeAcpiProt.WriteAcpiLogoColor(value);
					WriteLog(_logo, value, "LogoColor");
					_logo = value;
				}
			}
		}

		public int iLogo
		{
			get
			{
				return _ilogo;
			}
			set
			{
				if (!_ilogo.Equals(value))
				{
					if (_initRead)
					{
						_ilogo = value;
						return;
					}
					InsydeAcpiProt.WriteAcpiLogoStatus(value);
					WriteLog(_ilogo, value, "LogoStatus");
					_ilogo = value;
				}
			}
		}

		public Color LightBar
		{
			get
			{
				return _lightBar;
			}
			set
			{
				if (!_lightBar.Equals((object?)value))
				{
					if (_initRead)
					{
						_lightBar = value;
						return;
					}
					InsydeAcpiProt.WriteAcpiLightBarColor(value);
					WriteLog(_lightBar, value, "LightBarColor");
					_logo = value;
				}
			}
		}

		public int iLightBar
		{
			get
			{
				return _ilightbar;
			}
			set
			{
				if (!_ilightbar.Equals(value))
				{
					if (_initRead)
					{
						_ilightbar = value;
						return;
					}
					InsydeAcpiProt.WriteAcpiLightBarStatus(value);
					WriteLog(_ilightbar, value, "LightBarStatus");
					_ilightbar = value;
				}
			}
		}

		public int Brightness
		{
			get
			{
				return _brightness;
			}
			set
			{
				if (!_brightness.Equals(value))
				{
					if (_initRead)
					{
						_brightness = value;
						return;
					}
					InsydeAcpiProt.WriteAcpiBrightness(value);
					WriteLog(_brightness, value, "Brightness");
					_brightness = value;
				}
			}
		}

		public int Mode
		{
			get
			{
				return _iMode;
			}
			set
			{
				if (!_iMode.Equals(value))
				{
					if (_initRead)
					{
						_iMode = value;
						return;
					}
					InsydeAcpiProt.WriteAcpiMode(value);
					WriteLog(_iMode, value, "Mode");
					_iMode = value;
				}
			}
		}

		public void FirstRun()
		{
			ResetWmi13ToDefault();
			Left = Color.FromArgb(255, 0, 0);
			Mid = Color.FromArgb(0, 255, 0);
			Right = Color.FromArgb(0, 0, 255);
			All = Color.FromArgb(0, 0, 255);
			TP = Color.FromArgb(0, 0, 255);
			Logo = Color.FromArgb(0, 255, 0);
			LightBar = Color.FromArgb(0, 0, 255);
			iLeft = 1;
			iMid = 1;
			iRight = 1;
			iTp = 1;
			iLogo = 1;
			iLightBar = 1;
			Status = 1;
			Brightness = 4;
			Mode = 1;
			Left = GetDefaultLeftColor();
			Mid = GetDefaultMidColor();
			Right = GetDefaultRightColor();
			if (Left.Equals((object?)Mid) && Left.Equals((object?)Right))
			{
				All = Left;
			}
			WriteAllReg();
		}

		private Color GetDefaultLeftColor()
		{
			if (_wmi13 == null)
			{
				_wmi13 = new byte[256];
				CopyWmi13(ref _wmi13);
			}
			return Color.FromArgb(_wmi13[2], _wmi13[3], _wmi13[4]);
		}

		private Color GetDefaultMidColor()
		{
			if (_wmi13 == null)
			{
				_wmi13 = new byte[256];
				CopyWmi13(ref _wmi13);
			}
			return Color.FromArgb(_wmi13[5], _wmi13[6], _wmi13[7]);
		}

		private Color GetDefaultRightColor()
		{
			if (_wmi13 == null)
			{
				_wmi13 = new byte[256];
				CopyWmi13(ref _wmi13);
			}
			return Color.FromArgb(_wmi13[8], _wmi13[9], _wmi13[10]);
		}

		public void Init()
		{
			_initRead = true;
			_kbType = GetKBType();
			ReadAllReg();
			_initRead = false;
			SetMode();
			SetLedOnOff();
		}

		public int SetStatus()
		{
			SetLedOnOff();
			if (Global.KB.Status == 1)
			{
				SetBrightnessLevel();
			}
			return Status;
		}

		public void UpdateStatus()
		{
			Status = InsydeAcpiProt.ReadAcpiStatus();
			iLeft = InsydeAcpiProt.ReadAcpiLeftStatus();
			iMid = InsydeAcpiProt.ReadAcpiMidStatus();
			iRight = InsydeAcpiProt.ReadAcpiRightStatus();
		}

		public void SetBrightnessLevel()
		{
			int num = 0;
			SetBrightnessValue(Brightness switch
			{
				1 => 47, 
				2 => 95, 
				3 => 143, 
				4 => 191, 
				_ => 0, 
			});
		}

		public void SetBrightnessLevel(int value)
		{
			if (value != 0)
			{
				Brightness = value;
			}
			int num = 0;
			SetBrightnessValue(value switch
			{
				1 => 47, 
				2 => 95, 
				3 => 143, 
				4 => 191, 
				_ => 47, 
			});
		}

		private void SetBrightnessValue(int value)
		{
			byte[] bytes = BitConverter.GetBytes(-201326592 + value);
			InsydeAcpiProt.SetDCHU_Data(103, bytes, bytes.Length);
		}

		public void UpdateBrightness()
		{
			Brightness = InsydeAcpiProt.ReadAcpiBrightness();
		}

		public void SetBrightnessDown()
		{
			Brightness = InsydeAcpiProt.ReadAcpiBrightness();
			if (Brightness != 1)
			{
				Brightness--;
			}
			else if (Global.KB.Status == 1)
			{
				return;
			}
			Status = 1;
			SetLedOnOff();
			SetBrightnessLevel();
		}

		public void SetBrightnessUp()
		{
			Brightness = InsydeAcpiProt.ReadAcpiBrightness();
			if (Brightness != 4)
			{
				Brightness++;
			}
			else if (Global.KB.Status == 1)
			{
				return;
			}
			Status = 1;
			SetLedOnOff();
			SetBrightnessLevel();
		}

		public void SetOverrideBootEffect(int value)
		{
			byte[] bytes = BitConverter.GetBytes(503316480 + value);
			InsydeAcpiProt.SetDCHU_Data(121, bytes, bytes.Length);
		}

		public void SetMode()
		{
			if (Status.Equals(1))
			{
				SetBrightnessLevel(Brightness);
			}
			switch (Mode)
			{
			case 1:
				SetCustomColor();
				break;
			case 2:
				SetBreathMode();
				break;
			case 0:
				SetRandomMode();
				break;
			case 7:
				SetFlashMode();
				break;
			case 6:
				SetTempoMode();
				break;
			case 5:
				SetDanceMode();
				break;
			case 4:
				SetWaveMode();
				break;
			case 3:
				SetCycleMode();
				break;
			case 8:
				SetAllColor();
				break;
			}
		}

		public void SetCustomColor()
		{
			SetColor(1, Left);
			SetColor(2, Mid);
			SetColor(3, Right);
			if (Global.features.SupportLogoColor)
			{
				SetColor(7, Logo);
			}
			if (Global.features.SupportLightbar)
			{
				SetColor(8, LightBar);
			}
		}

		public void SetBreathMode()
		{
			SetColor(1, Left);
			SetColor(2, Mid);
			SetColor(3, Right);
			if (Global.features.SupportLogoColor)
			{
				SetColor(7, Logo);
			}
			if (Global.features.SupportLightbar)
			{
				SetColor(8, LightBar);
			}
			uint num = 2u;
			num <<= 16;
			num |= 0x10000000;
			byte[] bytes = BitConverter.GetBytes(0xA000 | num);
			InsydeAcpiProt.SetDCHU_Data(103, bytes, bytes.Length);
		}

		public void SetRandomMode()
		{
			byte[] bytes = BitConverter.GetBytes(1879048192u);
			InsydeAcpiProt.SetDCHU_Data(103, bytes, bytes.Length);
		}

		public void SetFlashMode()
		{
			byte[] bytes = BitConverter.GetBytes(2684354560u);
			InsydeAcpiProt.SetDCHU_Data(103, bytes, bytes.Length);
		}

		public void SetTempoMode()
		{
			byte[] bytes = BitConverter.GetBytes(2415919104u);
			InsydeAcpiProt.SetDCHU_Data(103, bytes, bytes.Length);
		}

		public void SetDanceMode()
		{
			byte[] bytes = BitConverter.GetBytes(2147483648u);
			InsydeAcpiProt.SetDCHU_Data(103, bytes, bytes.Length);
		}

		public void SetWaveMode()
		{
			byte[] bytes = BitConverter.GetBytes(2952790016u);
			InsydeAcpiProt.SetDCHU_Data(103, bytes, bytes.Length);
		}

		public void SetCycleMode()
		{
			byte[] bytes = BitConverter.GetBytes(855703552u);
			InsydeAcpiProt.SetDCHU_Data(103, bytes, bytes.Length);
		}

		public void SetAllColor()
		{
			SetColor(1, All);
			SetColor(2, All);
			SetColor(3, All);
			if (Global.features.SupportLogoColor)
			{
				SetColor(7, Logo);
			}
			if (Global.features.SupportLightbar)
			{
				SetColor(8, LightBar);
			}
		}

		public void SetColor(int KbPart, Color _color)
		{
			uint num = 0u;
			int num2 = 0;
			switch (KbPart)
			{
			case 1:
				num2 = 240;
				break;
			case 2:
				num2 = 241;
				break;
			case 3:
				num2 = 242;
				break;
			case 8:
				num2 = 243;
				break;
			case 7:
				num2 = 246;
				break;
			}
			num = (uint)((_kbType != 6 && _kbType != 22) ? (((byte)Math.Round(200.0 / 255.0 * (double)(int)_color.B, 0) << 16) | (_color.R << 8) | _color.G) : ((_color.B << 16) | (_color.R << 8) | _color.G));
			byte[] bytes = BitConverter.GetBytes((num2 << 24) + num);
			InsydeAcpiProt.SetDCHU_Data(103, bytes, bytes.Length);
		}

		public void SetLedOnOff()
		{
			uint num = 0u;
			uint num2 = 7u;
			uint num3 = 0u;
			uint num4 = 0u;
			uint num5 = 0u;
			uint num6 = 0u;
			uint num7 = 0u;
			if (Status.Equals(1))
			{
				num6 = 1u;
				num2 = ((!(TP == Color.FromArgb(0, 0, 0)) && !iTp.Equals(0)) ? 1u : 7u);
				num = (uint)((!Global.features.SupportLightbar) ? ((int)((num | num4 | num5 | num2 | num3) + (num6 << 12)) + (iLogo << 13) + (iTp << 15) + (iLeft << 16) + (iMid << 17) + (iRight << 18)) : ((int)((num | num4 | num5 | num2 | num3) + (num6 << 12)) + (iLogo << 13) + (iLightBar << 15) + (iLeft << 16) + (iMid << 17) + (iRight << 18)));
			}
			else
			{
				num = (num4 | num5 | num2 | num3) + (num6 << 12) + (num7 << 13);
			}
			byte[] bytes = BitConverter.GetBytes((224 << 24) + num);
			InsydeAcpiProt.SetDCHU_Data(103, bytes, bytes.Length);
		}

		private Color StringToColor(string color)
		{
			string[] array = color.Split(new char[1] { '_' });
			return Color.FromArgb(255, Convert.ToByte(array[0]), Convert.ToByte(array[1]), Convert.ToByte(array[2]));
		}

		private string ColorToString(Color color)
		{
			return color.R + "_" + color.G + "_" + color.B;
		}

		public void WriteAllReg()
		{
			InsydeAcpiProt.WriteAcpiLeftColor(Left);
			InsydeAcpiProt.WriteAcpiMidColor(Mid);
			InsydeAcpiProt.WriteAcpiRightColor(Right);
			InsydeAcpiProt.WriteAcpiAllColor(All);
			InsydeAcpiProt.WriteAcpiTPColor(TP);
			InsydeAcpiProt.WriteAcpiLogoColor(Logo);
			InsydeAcpiProt.WriteAcpiLightBarColor(LightBar);
			InsydeAcpiProt.WriteAcpiLeftStatus(iLeft);
			InsydeAcpiProt.WriteAcpiMidStatus(iMid);
			InsydeAcpiProt.WriteAcpiRightStatus(iRight);
			InsydeAcpiProt.WriteAcpiTPStatus(iTp);
			InsydeAcpiProt.WriteAcpiLogoStatus(iLogo);
			InsydeAcpiProt.WriteAcpiLightBarStatus(iLightBar);
			InsydeAcpiProt.WriteAcpiStatus(Status);
			InsydeAcpiProt.WriteAcpiMode(Mode);
		}

		public void ReadAllReg()
		{
			Status = InsydeAcpiProt.ReadAcpiStatus();
			Mode = InsydeAcpiProt.ReadAcpiMode();
			iLeft = InsydeAcpiProt.ReadAcpiLeftStatus();
			iMid = InsydeAcpiProt.ReadAcpiMidStatus();
			iRight = InsydeAcpiProt.ReadAcpiRightStatus();
			iTp = InsydeAcpiProt.ReadAcpiTPStatus();
			iLogo = InsydeAcpiProt.ReadAcpiLogoStatus();
			iLightBar = InsydeAcpiProt.ReadAcpiLightBarStatus();
			Left = InsydeAcpiProt.ReadAcpiLeftColor();
			Mid = InsydeAcpiProt.ReadAcpiMidColor();
			Right = InsydeAcpiProt.ReadAcpiRightColor();
			All = InsydeAcpiProt.ReadAcpiAllColor();
			TP = InsydeAcpiProt.ReadAcpiTPColor();
			Logo = InsydeAcpiProt.ReadAcpiLogoColor();
			LightBar = InsydeAcpiProt.ReadAcpiLightBarColor();
			Brightness = InsydeAcpiProt.ReadAcpiBrightness();
		}

		private void WriteLog(int before, int after, string attribute)
		{
			StringBuilder stringBuilder = new StringBuilder("Clevo^");
			stringBuilder.Append(attribute + "^" + after);
			stringBuilder.Append("\n\n");
			stringBuilder.Append("KB Type: " + GetKBType() + "\n");
			stringBuilder.Append("Set " + attribute + ": " + before + " -> " + after);
			ClevoLog.Write(stringBuilder.ToString());
		}

		private void WriteLog(Color before, Color after, string attribute)
		{
			StringBuilder stringBuilder = new StringBuilder("Clevo^");
			stringBuilder.Append(attribute + "^" + ColorToString(after));
			stringBuilder.Append("\n\n");
			stringBuilder.Append("KB Type: " + GetKBType() + "\n");
			stringBuilder.Append("Set " + attribute + ": " + ColorToString(before) + " -> " + ColorToString(after));
			ClevoLog.Write(stringBuilder.ToString());
		}

		public void Init_RGB15Color_Table()
		{
			color_list = new List<Color>();
			color_list.Clear();
			color_list.Add(Color.FromArgb(0, 0, 255));
			color_list.Add(Color.FromArgb(0, 0, 200));
			color_list.Add(Color.FromArgb(0, 255, 0));
			color_list.Add(Color.FromArgb(255, 0, 0));
			color_list.Add(Color.FromArgb(0, 255, 200));
			color_list.Add(Color.FromArgb(0, 127, 200));
			color_list.Add(Color.FromArgb(0, 255, 127));
			color_list.Add(Color.FromArgb(255, 0, 200));
			color_list.Add(Color.FromArgb(127, 0, 200));
			color_list.Add(Color.FromArgb(255, 0, 127));
			color_list.Add(Color.FromArgb(255, 255, 0));
			color_list.Add(Color.FromArgb(127, 255, 200));
			color_list.Add(Color.FromArgb(255, 127, 0));
			color_list.Add(Color.FromArgb(63, 255, 0));
			color_list.Add(Color.FromArgb(255, 127, 63));
			color_list.Add(Color.FromArgb(63, 127, 127));
			color_list.Add(Color.FromArgb(223, 240, 124));
			int page = 2;
			int offset = 127;
			int length = 1;
			byte[] array = Global.dchu.ReadAppSettings(page, offset, length);
			ToggleRGBColor_index = array[0];
			Check_RGBColor_type();
		}

		public void Set_ToggleRGBColor()
		{
			if (color_type == 0)
			{
				if (ToggleRGBColor_index == 15)
				{
					ToggleRGBColor_index = 1;
				}
				else
				{
					ToggleRGBColor_index++;
				}
			}
			else if (ToggleRGBColor_index == 16)
			{
				ToggleRGBColor_index = 1;
			}
			else
			{
				ToggleRGBColor_index++;
			}
			All = color_list[ToggleRGBColor_index];
			DebugLog.WriteDbgLog2Outlog("RGBToggleIndex=" + ToggleRGBColor_index + " R=" + All.R + " G=" + All.G + " B=" + All.B);
			SetAllColor();
			int page = 2;
			int offset = 127;
			int length = 1;
			byte[] buffer = new byte[1] { ToggleRGBColor_index };
			Global.dchu.WriteAppSettings(page, offset, length, buffer);
		}

		private void Check_RGBColor_type()
		{
			color_type = 0;
			if (Global.features.CustomerID == 0 && Global.features.System_ManufacturerName.Contains("MONSTER"))
			{
				color_type = 16;
			}
		}
	}
	internal class SMBIOS
	{
		public class Structure
		{
			private readonly byte type;

			private readonly ushort handle;

			private readonly byte[] data;

			private readonly string[] strings;

			public byte Type => type;

			public ushort Handle => handle;

			protected int GetByte(int offset)
			{
				if (offset < data.Length && offset >= 0)
				{
					return data[offset];
				}
				return 0;
			}

			protected int GetWord(int offset)
			{
				if (offset + 1 < data.Length && offset >= 0)
				{
					return (data[offset + 1] << 8) | data[offset];
				}
				return 0;
			}

			protected string GetString(int offset)
			{
				if (offset < data.Length && data[offset] > 0 && data[offset] <= strings.Length)
				{
					return strings[data[offset] - 1];
				}
				return "";
			}

			public Structure(byte type, ushort handle, byte[] data, string[] strings)
			{
				this.type = type;
				this.handle = handle;
				this.data = data;
				this.strings = strings;
			}
		}

		public class BIOSInformation : Structure
		{
			private readonly string vendor;

			private readonly string version;

			public string Vendor => vendor;

			public string Version => version;

			public BIOSInformation(string vendor, string version)
				: base(0, 0, null, null)
			{
				this.vendor = vendor;
				this.version = version;
			}

			public BIOSInformation(byte type, ushort handle, byte[] data, string[] strings)
				: base(type, handle, data, strings)
			{
				vendor = GetString(4);
				version = GetString(5);
			}
		}

		public class OEMInformation : Structure
		{
			private readonly string manufacture;

			public string Manufacture => manufacture;

			public OEMInformation(string vendor, string version)
				: base(0, 0, null, null)
			{
				manufacture = vendor;
			}

			public OEMInformation(byte type, ushort handle, byte[] data, string[] strings)
				: base(type, handle, data, strings)
			{
				manufacture = GetString(4);
			}
		}

		public class SystemInformation : Structure
		{
			private readonly string manufacturerName;

			private readonly string productName;

			private readonly string version;

			private readonly string serialNumber;

			private readonly string family;

			public string ManufacturerName => manufacturerName;

			public string ProductName => productName;

			public string Version => version;

			public string SerialNumber => serialNumber;

			public string Family => family;

			public SystemInformation(string manufacturerName, string productName, string version, string serialNumber, string family)
				: base(1, 0, null, null)
			{
				this.manufacturerName = manufacturerName;
				this.productName = productName;
				this.version = version;
				this.serialNumber = serialNumber;
				this.family = family;
			}

			public SystemInformation(byte type, ushort handle, byte[] data, string[] strings)
				: base(type, handle, data, strings)
			{
				manufacturerName = GetString(4);
				productName = GetString(5);
				version = GetString(6);
				serialNumber = GetString(7);
				family = GetString(26);
			}
		}

		public class BaseBoardInformation : Structure
		{
			private readonly string manufacturerName;

			private readonly string productName;

			private readonly string version;

			private readonly string serialNumber;

			public string ManufacturerName => manufacturerName;

			public string ProductName => productName;

			public string Version => version;

			public string SerialNumber => serialNumber;

			public BaseBoardInformation(string manufacturerName, string productName, string version, string serialNumber)
				: base(2, 0, null, null)
			{
				this.manufacturerName = manufacturerName;
				this.productName = productName;
				this.version = version;
				this.serialNumber = serialNumber;
			}

			public BaseBoardInformation(byte type, ushort handle, byte[] data, string[] strings)
				: base(type, handle, data, strings)
			{
				manufacturerName = GetString(4).Trim();
				productName = GetString(5).Trim();
				version = GetString(6).Trim();
				serialNumber = GetString(7).Trim();
			}
		}

		public class ProcessorInformation : Structure
		{
			public string ManufacturerName { get; private set; }

			public string Version { get; private set; }

			public int CoreCount { get; private set; }

			public int CoreEnabled { get; private set; }

			public int ThreadCount { get; private set; }

			public int ExternalClock { get; private set; }

			public ProcessorInformation(byte type, ushort handle, byte[] data, string[] strings)
				: base(type, handle, data, strings)
			{
				ManufacturerName = GetString(7).Trim();
				Version = GetString(16).Trim();
				CoreCount = GetByte(35);
				CoreEnabled = GetByte(36);
				ThreadCount = GetByte(37);
				ExternalClock = GetWord(18);
			}
		}

		public class MemoryDevice : Structure
		{
			private readonly string deviceLocator;

			private readonly string bankLocator;

			private readonly string manufacturerName;

			private readonly string serialNumber;

			private readonly string partNumber;

			private readonly int speed;

			public string DeviceLocator => deviceLocator;

			public string BankLocator => bankLocator;

			public string ManufacturerName => manufacturerName;

			public string SerialNumber => serialNumber;

			public string PartNumber => partNumber;

			public int Speed => speed;

			public MemoryDevice(byte type, ushort handle, byte[] data, string[] strings)
				: base(type, handle, data, strings)
			{
				deviceLocator = GetString(16).Trim();
				bankLocator = GetString(17).Trim();
				manufacturerName = GetString(23).Trim();
				serialNumber = GetString(24).Trim();
				partNumber = GetString(26).Trim();
				speed = GetWord(21);
			}
		}

		private readonly byte[] raw;

		private readonly Structure[] table;

		private readonly Version version;

		private readonly BIOSInformation biosInformation;

		private readonly SystemInformation systemInformation;

		private readonly BaseBoardInformation baseBoardInformation;

		private readonly ProcessorInformation processorInformation;

		private readonly MemoryDevice[] memoryDevices;

		private readonly OEMInformation oemInformation;

		public BIOSInformation BIOS => biosInformation;

		public SystemInformation System => systemInformation;

		public BaseBoardInformation Board => baseBoardInformation;

		public ProcessorInformation Processor => processorInformation;

		public MemoryDevice[] MemoryDevices => memoryDevices;

		private static string ReadSysFS(string path)
		{
			try
			{
				if (File.Exists(path))
				{
					using (StreamReader streamReader = new StreamReader(path))
					{
						return streamReader.ReadLine();
					}
				}
				return null;
			}
			catch
			{
				return null;
			}
		}

		public SMBIOS()
		{
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f5: Expected Obj, but got Unknown
			//IL_011e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0125: Expected Obj, but got Unknown
			int platform = (int)Environment.OSVersion.Platform;
			if (platform == 4 || platform == 128)
			{
				raw = null;
				table = null;
				string manufacturerName = ReadSysFS("/sys/class/dmi/id/board_vendor");
				string productName = ReadSysFS("/sys/class/dmi/id/board_name");
				string text = ReadSysFS("/sys/class/dmi/id/board_version");
				baseBoardInformation = new BaseBoardInformation(manufacturerName, productName, text, null);
				string manufacturerName2 = ReadSysFS("/sys/class/dmi/id/sys_vendor");
				string productName2 = ReadSysFS("/sys/class/dmi/id/product_name");
				string text2 = ReadSysFS("/sys/class/dmi/id/product_version");
				systemInformation = new SystemInformation(manufacturerName2, productName2, text2, null, null);
				string vendor = ReadSysFS("/sys/class/dmi/id/bios_vendor");
				string text3 = ReadSysFS("/sys/class/dmi/id/bios_version");
				biosInformation = new BIOSInformation(vendor, text3);
				memoryDevices = new MemoryDevice[0];
				return;
			}
			List<Structure> list = new List<Structure>();
			List<MemoryDevice> list2 = new List<MemoryDevice>();
			raw = null;
			byte b = 0;
			byte b2 = 0;
			try
			{
				ManagementObjectSearcher val = new ManagementObjectSearcher("root\\WMI", "SELECT * FROM MSSMBios_RawSMBiosTables");
				ManagementObjectCollection val2;
				try
				{
					val2 = val.Get();
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
				ManagementObjectEnumerator enumerator = val2.GetEnumerator();
				try
				{
					if (enumerator.MoveNext())
					{
						ManagementObject val3 = (ManagementObject)enumerator.Current;
						raw = (byte[])((ManagementBaseObject)val3)["SMBiosData"];
						b = (byte)((ManagementBaseObject)val3)["SmbiosMajorVersion"];
						b2 = (byte)((ManagementBaseObject)val3)["SmbiosMinorVersion"];
					}
				}
				finally
				{
					((IDisposable)enumerator)?.Dispose();
				}
			}
			catch
			{
			}
			if (b > 0 || b2 > 0)
			{
				version = new Version(b, b2);
			}
			if (raw == null || raw.Length == 0)
			{
				return;
			}
			int num = 0;
			byte b3 = raw[num];
			while (num + 4 < raw.Length && b3 != 127)
			{
				b3 = raw[num];
				int num2 = raw[num + 1];
				ushort handle = (ushort)((raw[num + 2] << 8) | raw[num + 3]);
				if (num + num2 > raw.Length)
				{
					break;
				}
				byte[] array = new byte[num2];
				Array.Copy(raw, num, array, 0, num2);
				num += num2;
				List<string> list3 = new List<string>();
				if (num < raw.Length && raw[num] == 0)
				{
					num++;
				}
				while (num < raw.Length && raw[num] != 0)
				{
					StringBuilder stringBuilder = new StringBuilder();
					for (; num < raw.Length && raw[num] != 0; num++)
					{
						stringBuilder.Append((char)raw[num]);
					}
					num++;
					list3.Add(stringBuilder.ToString());
				}
				num++;
				switch (b3)
				{
				case 0:
					biosInformation = new BIOSInformation(b3, handle, array, list3.ToArray());
					list.Add(biosInformation);
					break;
				case 1:
					systemInformation = new SystemInformation(b3, handle, array, list3.ToArray());
					list.Add(systemInformation);
					break;
				case 2:
					baseBoardInformation = new BaseBoardInformation(b3, handle, array, list3.ToArray());
					list.Add(baseBoardInformation);
					break;
				case 3:
					oemInformation = new OEMInformation(b3, handle, array, list3.ToArray());
					list.Add(baseBoardInformation);
					_ = oemInformation.Manufacture;
					break;
				case 4:
					processorInformation = new ProcessorInformation(b3, handle, array, list3.ToArray());
					list.Add(processorInformation);
					break;
				case 17:
				{
					MemoryDevice item = new MemoryDevice(b3, handle, array, list3.ToArray());
					list2.Add(item);
					list.Add(item);
					break;
				}
				default:
					list.Add(new Structure(b3, handle, array, list3.ToArray()));
					break;
				}
			}
		}

		public string GetReport()
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (version != null)
			{
				stringBuilder.Append("SMBIOS Version: ");
				stringBuilder.AppendLine(version.ToString(2));
				stringBuilder.AppendLine();
			}
			if (BIOS != null)
			{
				stringBuilder.Append("BIOS Vendor: ");
				stringBuilder.AppendLine(BIOS.Vendor);
				stringBuilder.Append("BIOS Version: ");
				stringBuilder.AppendLine(BIOS.Version);
				stringBuilder.AppendLine();
			}
			if (System != null)
			{
				stringBuilder.Append("System Manufacturer: ");
				stringBuilder.AppendLine(System.ManufacturerName);
				stringBuilder.Append("System Name: ");
				stringBuilder.AppendLine(System.ProductName);
				stringBuilder.Append("System Version: ");
				stringBuilder.AppendLine(System.Version);
				stringBuilder.AppendLine();
			}
			if (Board != null)
			{
				stringBuilder.Append("Mainboard Manufacturer: ");
				stringBuilder.AppendLine(Board.ManufacturerName);
				stringBuilder.Append("Mainboard Name: ");
				stringBuilder.AppendLine(Board.ProductName);
				stringBuilder.Append("Mainboard Version: ");
				stringBuilder.AppendLine(Board.Version);
				stringBuilder.AppendLine();
			}
			if (Processor != null)
			{
				stringBuilder.Append("Processor Manufacturer: ");
				stringBuilder.AppendLine(Processor.ManufacturerName);
				stringBuilder.Append("Processor Version: ");
				stringBuilder.AppendLine(Processor.Version);
				stringBuilder.Append("Processor Core Count: ");
				stringBuilder.AppendLine(Processor.CoreCount.ToString());
				stringBuilder.Append("Processor Core Enabled: ");
				stringBuilder.AppendLine(Processor.CoreEnabled.ToString());
				stringBuilder.Append("Processor Thread Count: ");
				stringBuilder.AppendLine(Processor.ThreadCount.ToString());
				stringBuilder.Append("Processor External Clock: ");
				stringBuilder.Append(Processor.ExternalClock);
				stringBuilder.AppendLine(" Mhz");
				stringBuilder.AppendLine();
			}
			for (int i = 0; i < MemoryDevices.Length; i++)
			{
				stringBuilder.Append("Memory Device [" + i + "] Manufacturer: ");
				stringBuilder.AppendLine(MemoryDevices[i].ManufacturerName);
				stringBuilder.Append("Memory Device [" + i + "] Part Number: ");
				stringBuilder.AppendLine(MemoryDevices[i].PartNumber);
				stringBuilder.Append("Memory Device [" + i + "] Device Locator: ");
				stringBuilder.AppendLine(MemoryDevices[i].DeviceLocator);
				stringBuilder.Append("Memory Device [" + i + "] Bank Locator: ");
				stringBuilder.AppendLine(MemoryDevices[i].BankLocator);
				stringBuilder.Append("Memory Device [" + i + "] Speed: ");
				stringBuilder.Append(MemoryDevices[i].Speed);
				stringBuilder.AppendLine(" MHz");
				stringBuilder.AppendLine();
			}
			if (raw != null)
			{
				string text = Convert.ToBase64String(raw);
				stringBuilder.AppendLine("SMBIOS Table");
				stringBuilder.AppendLine();
				for (int j = 0; (double)j < Math.Ceiling((double)text.Length / 64.0); j++)
				{
					stringBuilder.Append(" ");
					for (int k = 0; k < 64; k++)
					{
						int num = (j << 6) | k;
						if (num < text.Length)
						{
							stringBuilder.Append(text[num]);
						}
					}
					stringBuilder.AppendLine();
				}
				stringBuilder.AppendLine();
			}
			return stringBuilder.ToString();
		}
	}
	internal class WhiteKB : BaseKB
	{
		private readonly int DefaultBrightness = 5;

		private readonly int Default3LevelBrightness = 2;

		private int _brightness;

		public int Brightness
		{
			get
			{
				return _brightness;
			}
			set
			{
				if (!_brightness.Equals(value))
				{
					InsydeAcpiProt.WriteAcpiBrightness(value);
					WriteLog(_brightness, value, "Brightness");
					_brightness = value;
				}
			}
		}

		public void FirstRun()
		{
			if (Global.features.Support6WhKb)
			{
				InsydeAcpiProt.WriteAcpiBrightness(DefaultBrightness);
			}
			else
			{
				InsydeAcpiProt.WriteAcpiBrightness(Default3LevelBrightness);
			}
		}

		public void Init()
		{
			Brightness = InsydeAcpiProt.ReadAcpiBrightness();
			SetBrightnessLevel();
		}

		public void SetBrightnessLevel()
		{
			byte[] bytes = BitConverter.GetBytes((short)(byte)Brightness);
			InsydeAcpiProt.SetDCHU_Data(39, bytes, bytes.Length);
		}

		public void SetBrightnessLevel(int level)
		{
			Brightness = level;
			byte[] bytes = BitConverter.GetBytes((short)(byte)level);
			InsydeAcpiProt.SetDCHU_Data(39, bytes, bytes.Length);
		}

		public void UpdateBrightness()
		{
			Brightness = InsydeAcpiProt.ReadAcpiBrightness();
		}

		public void GetBrightnessNow()
		{
			int data = 90;
			InsydeAcpiProt.GetDCHU_Data_Integer(61, ref data);
			Brightness = data;
		}

		public void SetOverrideBootEffect(int value)
		{
			byte[] bytes = BitConverter.GetBytes(503316480 + value);
			InsydeAcpiProt.SetDCHU_Data(121, bytes, 4);
		}

		private void WriteLog(int before, int after, string attribute)
		{
			StringBuilder stringBuilder = new StringBuilder("Clevo^");
			stringBuilder.Append(attribute + "^" + after);
			stringBuilder.Append("\n\n");
			stringBuilder.Append("KB Type: " + GetKBType() + "\n");
			stringBuilder.Append("Set " + attribute + ": " + before + " -> " + after);
			ClevoLog.Write(stringBuilder.ToString());
		}
	}
	internal class EnergySaveInfo
	{
		public string Name = "";

		public bool isSchedule1_Enable = true;

		public int Schedule1_Start;

		public int Schedule1_End;

		public bool isSchedule2_Enable = true;

		public int Schedule2_Start;

		public int Schedule2_End;

		public bool isEveryday = true;

		public bool isSunday;

		public bool isMonday;

		public bool isTuesday;

		public bool isWednesday;

		public bool isThursday;

		public bool isFriday;

		public bool isSaturday;

		public bool isBatterySettingAuto = true;

		public int ChargeLimit = 10;

		public int DischargeLimit = 90;
	}
	public class Features
	{
		public struct DEVMODE
		{
			[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
			public string dmDeviceName;

			public short dmSpecVersion;

			public short dmDriverVersion;

			public short dmSize;

			public short dmDriverExtra;

			public int dmFields;

			public int dmPositionX;

			public int dmPositionY;

			public int dmDisplayOrientation;

			public int dmDisplayFixedOutput;

			public short dmColor;

			public short dmDuplex;

			public short dmYResolution;

			public short dmTTOption;

			public short dmCollate;

			[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
			public string dmFormName;

			public short dmLogPixels;

			public short dmBitsPerPel;

			public int dmPelsWidth;

			public int dmPelsHeight;

			public int dmDisplayFlags;

			public int dmDisplayFrequency;

			public int dmICMMethod;

			public int dmICMIntent;

			public int dmMediaType;

			public int dmDitherType;

			public int dmReserved1;

			public int dmReserved2;

			public int dmPanningWidth;

			public int dmPanningHeight;
		}

		public class AMD_CCX
		{
			public string ProcessorNameString { get; set; }

			public int TurboFrequency { get; set; }

			public int BaseFrequency { get; set; }
		}

		internal enum DISP_CHANGE
		{
			Successful = 0,
			Restart = 1,
			Failed = -1,
			BadMode = -2,
			NotUpdated = -3,
			BadFlags = -4,
			BadParam = -5,
			BadDualView = -6
		}

		[Flags]
		internal enum DisplaySettingsFlags
		{
			CDS_NONE = 0,
			CDS_UPDATEREGISTRY = 1,
			CDS_TEST = 2,
			CDS_FULLSCREEN = 4,
			CDS_GLOBAL = 8,
			CDS_SET_PRIMARY = 0x10,
			CDS_VIDEOPARAMETERS = 0x20,
			CDS_ENABLE_UNSAFE_MODES = 0x100,
			CDS_DISABLE_UNSAFE_MODES = 0x200,
			CDS_RESET = 0x40000000,
			CDS_RESET_EX = 0x20000000,
			CDS_NORESET = 0x10000000
		}

		[Flags]
		internal enum DisplayDeviceStateFlags
		{
			AttachedToDesktop = 1,
			MultiDriver = 2,
			PrimaryDevice = 4,
			MirroringDriver = 8,
			VGACompatible = 0x10,
			Removable = 0x20,
			ModesPruned = 0x8000000,
			Remote = 0x4000000,
			Disconnect = 0x2000000
		}

		internal struct DISPLAY_DEVICE
		{
			[MarshalAs(UnmanagedType.U4)]
			public int cb;

			[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
			public string DeviceName;

			[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)]
			public string DeviceString;

			[MarshalAs(UnmanagedType.U4)]
			public DisplayDeviceStateFlags StateFlags;

			[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)]
			public string DeviceID;

			[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)]
			public string DeviceKey;
		}

		public struct AMD_Ryzen
		{
			public uint PPT;

			public uint TDC;

			public uint EDC;
		}

		public struct AMD_Mode
		{
			public AMD_Ryzen Default;

			public AMD_Ryzen Thermal_1;

			public AMD_Ryzen Thermal_2;

			public AMD_Ryzen Thermal_3;

			public AMD_Ryzen Thermal_4;

			public AMD_Ryzen TotalPower_1;

			public AMD_Ryzen Entertainment_Thermal_1;

			public AMD_Ryzen Entertainment_Thermal_2;

			public AMD_Ryzen Entertainment;

			public AMD_Ryzen Performance;

			public AMD_Ryzen Pwrsaving;

			public AMD_Ryzen Quiet;

			public AMD_Ryzen DC;

			public AMD_Ryzen DC1;

			public AMD_Ryzen DC2;
		}

		private enum AMDConvert
		{
			VoltageToIndex,
			IndexToVoltage,
			FrequencyToIndex,
			IndexToFrequency
		}

		public bool LoadDefault;

		public int PCbeep;

		public bool OCLoadDefault;

		public int DefaultPowerConverationMode = 3;

		public int EnergyStar15C;

		public int BatteryChargeControl;

		public bool SupportFanLess;

		public bool SupportTpSmbios;

		public bool SupportLogoColor;

		public bool SupportWmi3dHp;

		public bool SupportMSHybrid_dGPUSwicth;

		public bool SupportEthernetLED;

		public bool SupportEss;

		public int WakeUpLanState;

		public bool SupportModernStandby;

		public bool OLED_Panel;

		public byte CustomerID;

		public bool AMD_CPU;

		public int NBC_Status = 99;

		public bool GPU_Turbo_Off;

		public bool AMD_TotalPower_Limit;

		public bool AMD_Thermal_Limit;

		public int ClevoID;

		public int DCMode_PowerMode;

		public bool Arg001ByDCHUServiceSend;

		public bool BatteryUtilityRefresh;

		public int SupportUWPAppsflags;

		public bool SupportPowerMode;

		public bool SupportFlexikey;

		public bool SupportFlexiAccess;

		public bool SupportGPUOC;

		public bool SupportCPUOC_WMI16Bit6;

		public bool SupportFanSpeedSetting;

		public bool SupportEnergySave;

		public bool SupportBatteryUtility;

		public bool CPUCore1WithDefaultValue;

		public int SupportBIOSFeatureList_Version;

		public bool SupportLimitGPUClock;

		public bool SupportGC6Setting;

		public bool SupportBatterySaverSetting;

		public bool SupportDisplayTimeNever;

		public bool DisableFnF2TouchPadHook;

		public bool SupportRescanCardReader;

		public bool DisableLAN_PowerSavingMode;

		public bool SupportRescanPS2Mouse;

		public bool SupportMEPowerGatingDisable;

		public bool SupportPCI5Enable;

		public bool SupportSetDeviceSavePower;

		public bool SupportASPMControl;

		public bool SupportTurboFan;

		public bool SupportAMDCC30PowerMode;

		public bool SupportBATLowControl;

		public bool SupportPowerModeBit;

		public bool SupportPowerModeBit_Quite;

		public bool SupportPowerModeBit_PowerSaving;

		public bool SupportPowerModeBit_Performance;

		public bool SupportPowerModeBit_Entertainment;

		public int SupportPowerModeUI_ID;

		public bool NoSupportHW_KB_Type;

		public bool CheckUnigine;

		public bool SupportNewMode;

		public bool SupportSandTPScanCode = true;

		public bool SupportAllModeGPUOC;

		public bool SupportAntiDust_Fan;

		public bool SupportPerkeyDefaultStaticColor;

		public bool SupportDisablePCIE_ASPM;

		public bool SupportFanOffset = true;

		public bool SupportLightBar_X170;

		public bool SupportDTT;

		public bool AMD_Manual_Mode;

		public bool FanSpeedSupport;

		public bool SupportGamingGroup;

		public bool Support3dHeadphone;

		public bool CustomFanSupport;

		public bool WakeUpLanSupport;

		public bool SupportCheckNotAirplaneOsd;

		public bool SupportUsbHubReset;

		public bool SupportBootChangeCPUVoltage;

		public bool SupportTpColor;

		public bool SupportLightbar;

		public bool Support6WhKb;

		public bool FanExists;

		public bool SupportCPUOC_WMI122Bit23;

		public bool SupportXMP;

		public int SupportGPUOC_WMI;

		public int SupportGPUcustom_WMI;

		public int SupportKBLEDsleep_WMI;

		public bool SupportHW_P_state;

		public string System_ManufacturerName = "Notebook";

		public bool SupportMonitorLowRefreshRate;

		public bool IsLowRefreshRateChecked;

		private const byte VK_RETURN = 13;

		private const uint KEYEVENTF_KEYUP = 2u;

		public bool SupportI2C_TP;

		public const int ENUM_CURRENT_SETTINGS = -1;

		public const int DMDO_DEFAULT = 0;

		public const int DMDO_90 = 1;

		public const int DMDO_180 = 2;

		public const int DMDO_270 = 3;

		public bool RunNVSRSolution;

		public Timer D3E_Sound_Timer = new Timer();

		public Timer Hook_Timer = new Timer();

		public Timer Send_D3E_State = new Timer();

		private HookForm hf;

		public MonitorControler MyMonitorControler = new MonitorControler();

		private string xmlFileName = "C:\\ComboKey\\profile.xml";

		private List<ProfileInfo> _profileInfo = new List<ProfileInfo>();

		private int iNowIndex = -1;

		private Set2Driver setkb = new Set2Driver();

		private SoundPlayer loopPlayer = new SoundPlayer();

		private bool loopPlayerFlag;

		public AMD_CCX ccx;

		private IniFile ini;

		private int SaveModeCount;

		private List<EnergySaveInfo> SaveModeList = new List<EnergySaveInfo>();

		private bool isUtilityStart;

		private int SelectItem;

		private List<int> cmd = new List<int>();

		private int nStopChargeLimitFromWMI_17;

		private int nStopDischargeLimitFromWMI_17;

		public AMD_Mode clevo_AMD_Mode;

		public uint AMD_PPT_Now = 999u;

		public uint AMD_TDC_Now = 999u;

		public uint AMD_EDC_Now = 999u;

		public uint AMD_PPT_InsydeBuffer;

		public uint AMD_TDC_InsydeBuffer;

		public uint AMD_EDC_InsydeBuffer;

		public int Mode_From_BIOS;

		public int Frequency_From_BIOS;

		public float Voltage_From_BIOS;

		public int ACMode_PowerMode
		{
			get
			{
				//IL_001f: Unknown result type (might be due to invalid IL or missing references)
				int page = 1;
				int offset = 16;
				int length = 1;
				try
				{
					return Global.dchu.ReadAppSettings(page, offset, length)[0];
				}
				catch
				{
					MessageBox.Show("Error");
				}
				return 0;
			}
			set
			{
				int page = 1;
				int offset = 16;
				byte[] bytes = BitConverter.GetBytes(value);
				int length = 1;
				Global.dchu.WriteAppSettings(page, offset, length, bytes);
			}
		}

		[DllImport("user32.dll")]
		private static extern void keybd_event(byte bVk, byte bScan, uint dwFlags, int dwExtraInfo);

		[DllImport("user32.dll")]
		public static extern int MapVirtualKey(uint Ucode, uint uMapType);

		public bool GetI2C_TP()
		{
			if (Convert.ToInt16(Registry.GetValue("HKEY_CURRENT_USER\\SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\PrecisionTouchPad\\Status", "Enabled", 0)) == 1)
			{
				return true;
			}
			return false;
		}

		public bool SetI2C_TP(bool status)
		{
			int num = Convert.ToInt16(Registry.GetValue("HKEY_CURRENT_USER\\SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\PrecisionTouchPad\\Status", "Enabled", "0"));
			if (!status && num == 1)
			{
				Send_Win_Ctrl_F24(0);
			}
			if (status && num == 0)
			{
				Send_Win_Ctrl_F24(1);
			}
			return true;
		}

		private void Send_Win_Ctrl_F24(int status)
		{
			keybd_event(17, 0, 0u, 0);
			keybd_event(91, 0, 0u, 0);
			keybd_event(135, 0, 0u, 0);
			keybd_event(17, 0, 2u, 0);
			keybd_event(91, 0, 2u, 0);
			keybd_event(135, 0, 2u, 0);
			if (status == 0)
			{
				DebugLog.WriteDbgLog2Inlog("clevofnkey^206^0");
			}
			else
			{
				DebugLog.WriteDbgLog2Inlog("clevofnkey^206^1");
			}
			int page = 1;
			int offset = 10;
			byte[] bytes = BitConverter.GetBytes(status);
			int length = 1;
			Global.dchu.WriteAppSettings(page, offset, length, bytes);
		}

		public void Send_Win_D()
		{
			keybd_event(91, 0, 0u, 0);
			keybd_event(68, 0, 0u, 0);
			keybd_event(68, 0, 2u, 0);
			keybd_event(91, 0, 2u, 0);
		}

		public bool CheckI2C_TP()
		{
			DeviceControl deviceControl = new DeviceControl();
			SupportI2C_TP = deviceControl.FoundI2CHID();
			if (SupportI2C_TP)
			{
				if (!SupportSandTPScanCode)
				{
					Global.dchu.SetH2RAM(219u, 4u, 4u);
					DebugLog.WriteDbgLog2Outlog("EC Control I2C T/P");
					return false;
				}
				DebugLog.WriteDbgLog2Outlog("CC30 Control I2C T/P");
				return SupportI2C_TP;
			}
			return false;
		}

		[DllImport("user32.dll", CharSet = CharSet.Ansi)]
		public static extern int EnumDisplaySettings(string lpszDeviceName, int iModeNum, ref DEVMODE lpDevMode);

		[DllImport("user32.dll")]
		public static extern int ChangeDisplaySettings(ref DEVMODE lpDevMode, int dwFlags);

		[DllImport("AuxSwitchCC30.dll")]
		public static extern int AuxSwitch();

		[DllImport("kernel32", CharSet = CharSet.Unicode)]
		public static extern int GetPrivateProfileString(string section, string key, string def, StringBuilder retStr, int bufferSize, string filePath);

		[DllImport("kernel32")]
		private static extern long WritePrivateProfileString(string section, string key, string val, string filePath);

		[DllImport("InsydeAirplanemodehid.dll")]
		public static extern bool SetAirplaneMode(int status);

		public Features()
		{
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Expected Obj, but got Unknown
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Expected Obj, but got Unknown
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Expected Obj, but got Unknown
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Expected Obj, but got Unknown
			Hook_Timer.Interval = 500;
			Hook_Timer.Tick += Hook_Timer_Tick;
			D3E_Sound_Timer.Interval = 2500;
			D3E_Sound_Timer.Tick += D3E_Sound_Timer_Tick;
			Send_D3E_State.Interval = 1000;
			Send_D3E_State.Tick += Send_D3E_State_Tick;
		}

		public void MonitorControl(bool status)
		{
			if (status)
			{
				MyMonitorControler.MonitorOn();
			}
			else
			{
				MyMonitorControler.MonitorOff();
			}
		}

		public bool SetPowerMode(uint mode)
		{
			int page = 1;
			int offset = 1;
			byte[] bytes = BitConverter.GetBytes(mode);
			int length = 1;
			Global.dchu.WriteAppSettings(page, offset, length, bytes);
			if (SupportDTT && mode == 2)
			{
				page = 1;
				offset = 32;
				bytes = Global.dchu.ReadAppSettings(1, 32, 1);
				if (bytes[0] == 1)
				{
					Global.dchu.SetWMI(121, 25, 130u);
				}
				else
				{
					Global.dchu.SetWMI(121, 25, 2u);
				}
			}
			else if (Global.features.SupportTurboFan && mode == 2)
			{
				_ = new byte[1];
				if (Global.dchu.ReadAppSettings(4, 8, 1)[0] == 1)
				{
					Global.dchu.SetWMI(121, 25, 4u);
				}
				else
				{
					Global.dchu.SetWMI(121, 25, 2u);
				}
			}
			else
			{
				Global.dchu.SetWMI(121, 25, mode);
			}
			return true;
		}

		public bool SetEnergyStarMode(uint mode)
		{
			Global.dchu.SetWMI(79, mode);
			DebugLog.WriteDbgLog2Outlog("SetEnergyStarMode: " + mode);
			return true;
		}

		public bool FlexikeyInit()
		{
			if (LoadXml(xmlFileName))
			{
				GetNowIndex();
			}
			else
			{
				iNowIndex = -1;
			}
			return true;
		}

		private bool LoadXml(string fileName)
		{
			if (!File.Exists(fileName))
			{
				return false;
			}
			_profileInfo.Clear();
			if (!XmlRW.LoadXml(fileName, out _profileInfo))
			{
				return false;
			}
			if (_profileInfo.Count == 0)
			{
				return false;
			}
			return true;
		}

		private void GetNowIndex()
		{
			foreach (ProfileInfo item in _profileInfo)
			{
				if (item.IsSelected)
				{
					iNowIndex = item.ProfileIndex;
				}
			}
		}

		public void SetKeybordMouseEnble(bool IsEnable)
		{
			setkb.SetKbCleanFilter();
			setkb.SetMouseCleanFilter();
			if (iNowIndex == -1)
			{
				if (IsEnable)
				{
					setkb.SetKbEnableFilter();
					setkb.SetMouseEnableFilter();
				}
				else
				{
					setkb.SetKbDisableFilter();
					setkb.SetMouseDisableFilter();
				}
				return;
			}
			if (IsEnable)
			{
				_profileInfo[iNowIndex].IsKbEnable = true;
				_profileInfo[iNowIndex].IsMouseEnable = true;
			}
			else
			{
				_profileInfo[iNowIndex].IsKbEnable = false;
				_profileInfo[iNowIndex].IsMouseEnable = false;
			}
			XmlRW.Save2Xml(_profileInfo, xmlFileName);
			Set_Filiter_Driver();
		}

		private void Set_Filiter_Driver()
		{
			setkb.SetKbCleanFilter();
			setkb.SetMouseCleanFilter();
			bool isKbEnable = _profileInfo[iNowIndex].IsKbEnable;
			bool isMouseEnable = _profileInfo[iNowIndex].IsMouseEnable;
			if (!isKbEnable && !isMouseEnable)
			{
				setkb.SetKbDisableFilter();
				setkb.SetMouseDisableFilter();
				return;
			}
			if (isKbEnable)
			{
				setkb.SetKbEnableFilter();
			}
			else
			{
				setkb.SetKbDisableFilter();
			}
			if (isMouseEnable)
			{
				setkb.SetMouseEnableFilter();
			}
			else
			{
				setkb.SetMouseDisableFilter();
			}
			Thread.Sleep(50);
			foreach (KeyInfo profileDatum in _profileInfo[iNowIndex].profileData)
			{
				switch (profileDatum.ActionType)
				{
				case KeyGlobal.KeyActionType.keypress:
					setkb.SetMacroKey(profileDatum);
					break;
				case KeyGlobal.KeyActionType.launch:
					setkb.SetLaunchApp(profileDatum);
					break;
				case KeyGlobal.KeyActionType.text:
					setkb.SetTextMacro(profileDatum);
					break;
				case KeyGlobal.KeyActionType.disable:
					setkb.SetKeyDisable(profileDatum);
					break;
				}
			}
		}

		public int GetPowerMode()
		{
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			int page = 1;
			int offset = 1;
			int length = 1;
			try
			{
				return Global.dchu.ReadAppSettings(page, offset, length)[0];
			}
			catch
			{
				MessageBox.Show("Error");
			}
			return 0;
		}

		public int GetCCD()
		{
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			int page = 1;
			int offset = 6;
			int length = 1;
			try
			{
				return Global.dchu.ReadAppSettings(page, offset, length)[0];
			}
			catch
			{
				MessageBox.Show("Error");
			}
			return 0;
		}

		public int SetCCD(int value)
		{
			DebugLog.WriteDbgLog2Outlog("SetCCD" + value);
			int page = 1;
			int offset = 6;
			byte[] bytes = BitConverter.GetBytes(value);
			int length = 1;
			Global.dchu.WriteAppSettings(page, offset, length, bytes);
			Global.dchu.SetWMI(34, (uint)value);
			return 1;
		}

		public void WriteCCDValue(int value)
		{
			DebugLog.WriteDbgLog2Outlog("WriteCCD" + value);
			int page = 1;
			int offset = 6;
			byte[] bytes = BitConverter.GetBytes(value);
			int length = 1;
			Global.dchu.WriteAppSettings(page, offset, length, bytes);
		}

		public int GetLedKB_APP_Launch()
		{
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			int page = 2;
			int offset = 8;
			int length = 1;
			try
			{
				return Global.dchu.ReadAppSettings(page, offset, length)[0];
			}
			catch
			{
				MessageBox.Show("Error");
			}
			return 0;
		}

		public int SetLedKB_APP_Launch(int value)
		{
			int page = 2;
			int offset = 8;
			byte[] bytes = BitConverter.GetBytes(value);
			int length = 1;
			Global.dchu.WriteAppSettings(page, offset, length, bytes);
			return 1;
		}

		public int GetCC30_APP_Launch()
		{
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			int page = 1;
			int offset = 7;
			int length = 1;
			try
			{
				return Global.dchu.ReadAppSettings(page, offset, length)[0];
			}
			catch
			{
				MessageBox.Show("Error");
			}
			return 0;
		}

		public int SetCC30_APP_Launch(int value)
		{
			int page = 1;
			int offset = 7;
			byte[] bytes = BitConverter.GetBytes(value);
			int length = 1;
			Global.dchu.WriteAppSettings(page, offset, length, bytes);
			return 1;
		}

		private void Hook_Timer_Tick(object sender, EventArgs e)
		{
			Hook_Timer.Stop();
			if (hf == null)
			{
				hf = new HookForm();
			}
			else
			{
				hf.SkipSetWmi = true;
				((Form)hf).Close();
				hf = null;
				hf = new HookForm();
			}
			((Control)hf).Show();
		}

		private void D3E_Sound_Timer_Tick(object sender, EventArgs e)
		{
			Beeper();
		}

		public void Beeper()
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			new SoundPlayer
			{
				Stream = Resources.nosound
			}.Play();
		}

		private void Send_D3E_State_Tick(object sender, EventArgs e)
		{
			Send_D3E_State.Stop();
			Global.dchu.SetWMI(121, 44, 1u);
		}

		public void LoopBeeperStart()
		{
			if (loopPlayerFlag.Equals(obj: false))
			{
				loopPlayerFlag = true;
				loopPlayer.Stream = Resources.nosound;
				loopPlayer.PlayLooping();
				Send_D3E_State.Start();
			}
		}

		public void LoopBeeperStop()
		{
			loopPlayerFlag = false;
			loopPlayer.Stop();
		}

		public void BatteryLowControl_Setting()
		{
			if (!SupportBATLowControl)
			{
				return;
			}
			Global.BAT_PowerStatus.UpdatePowerInfo();
			if (Global.BAT_PowerStatus.PowerLineStatus != PowerLineStatus.Online)
			{
				int page = 1;
				int offset = 13;
				byte[] array = Global.dchu.ReadAppSettings(page, offset, 2);
				byte b = array[0];
				byte b2 = (byte)Global.BAT_PowerStatus.BatteryLifePercent;
				byte b3 = (byte)Global.brightness.Read_Brightness();
				if (Global.brightness.Read_Brightness() > 0 && b != 0)
				{
					b = b3;
				}
				else if (b == 0)
				{
					b = b3;
					Global.brightness.Write_Brightness(0);
					DebugLog.WriteDbgLog2Outlog("battery low Set brightness=0");
				}
				array[0] = b;
				array[1] = b2;
				Global.dchu.WriteAppSettings(page, offset, 2, array);
			}
		}

		public void BatteryLowControl_Restore()
		{
			if (!SupportBATLowControl)
			{
				return;
			}
			int page = 1;
			int offset = 13;
			byte[] array = Global.dchu.ReadAppSettings(page, offset, 1);
			if (array[0] != 0)
			{
				byte b = (byte)Global.brightness.Read_Brightness();
				if (b == 0)
				{
					Global.brightness.Write_Brightness(array[0]);
					DebugLog.WriteDbgLog2Outlog("battery low Restore brightness=" + array[0]);
				}
				else
				{
					Global.brightness.Write_Brightness(b);
					DebugLog.WriteDbgLog2Outlog("battery low Restore brightness=" + b);
				}
				array[0] = 0;
				Global.dchu.WriteAppSettings(page, offset, 1, array);
			}
		}

		public void BatteryLowControl_Check()
		{
			if (!SupportBATLowControl)
			{
				return;
			}
			int page = 1;
			int offset = 13;
			byte[] array = Global.dchu.ReadAppSettings(page, offset, 2);
			byte b = array[0];
			byte b2 = array[1];
			if (b != 0)
			{
				Global.BAT_PowerStatus.UpdatePowerInfo();
				if (Global.BAT_PowerStatus.PowerLineStatus == PowerLineStatus.Online || Global.BAT_PowerStatus.BatteryLifePercent > (float)(int)b2)
				{
					BatteryLowControl_Restore();
				}
			}
		}

		public void Load_SituationalMode(int mode)
		{
			uint data = 0u;
			byte[] bytes = BitConverter.GetBytes(mode);
			Global.dchu.WriteAppSettings(1, 0, 1, bytes);
			switch (mode)
			{
			case 0:
				data = 3u;
				break;
			case 1:
				data = 1u;
				break;
			case 2:
				data = 0u;
				break;
			case 3:
				data = 2u;
				break;
			}
			Global.dchu.SetWMI(121, 25, data);
		}

		public void SetAirplaneHotkey(int data)
		{
			Global.dchu.SetWMI(19, (uint)data);
		}

		public void GPUSwitch(int value)
		{
			Global.dchu.SetWMI(121, 11, (uint)value);
		}

		public bool OLED_Panel_Check()
		{
			try
			{
				if (new OLEDPanelCheck().FoundDisplay())
				{
					OLED_Panel = true;
					DebugLog.WriteDbgLog2Outlog("Found OLED Panel");
					return true;
				}
			}
			catch
			{
			}
			return false;
		}

		public bool NvsrSolutionCheck()
		{
			try
			{
				if (Global.dchu.GetWMI(84) == 1)
				{
					return false;
				}
				if (new NvsrPanelCheck().FoundDisplay())
				{
					AuxSwitch();
					RunNVSRSolution = true;
					DebugLog.WriteDbgLog2Outlog("Run NVSR Panel solution");
					return true;
				}
			}
			catch
			{
			}
			return false;
		}

		public void RunNvsrWorkaround()
		{
			if (RunNVSRSolution)
			{
				AuxSwitch();
				DebugLog.WriteDbgLog2Outlog("Run NVSR Pnanel solution");
			}
		}

		private bool IsNvsrEdid()
		{
			List<string> list = new List<string>();
			bool result = false;
			list.Add("FC433530");
			list.Add("5826BC26");
			list.Add("E426E270");
			list.Add("7D0DCB39");
			list.Add("E426E270");
			list.Add("E42670E2");
			list.Add("546414E3");
			list.Add("F5FA55E7");
			list.Add("B66E8159");
			list.Add("3F5955F9");
			list.Add("AAA7EA22");
			RegistryKey registryKey = null;
			RegistryKey registryKey2 = null;
			RegistryKey registryKey3 = Registry.LocalMachine.OpenSubKey("System\\CurrentControlSet\\Enum\\DISPLAY");
			string[] subKeyNames = registryKey3.GetSubKeyNames();
			foreach (string name in subKeyNames)
			{
				try
				{
					registryKey = registryKey3.OpenSubKey(name);
					string[] subKeyNames2 = registryKey.GetSubKeyNames();
					foreach (string name2 in subKeyNames2)
					{
						registryKey2 = registryKey.OpenSubKey(name2);
						try
						{
							byte[] array = (byte[])registryKey2.OpenSubKey("Device Parameters").GetValue("EDID");
							string item = $"{array[12]:X2}" + $"{array[13]:X2}" + $"{array[14]:X2}" + $"{array[15]:X2}";
							if (list.Contains(item))
							{
								result = true;
								return result;
							}
						}
						catch
						{
						}
					}
				}
				catch
				{
				}
			}
			return result;
		}

		public void DoWMIFlag(int command, int WMI_Data)
		{
			switch (command)
			{
			case 18:
			case 19:
			case 20:
			case 21:
			case 22:
			case 23:
			case 24:
			case 25:
			case 26:
			case 27:
			case 28:
			case 29:
			case 30:
			case 31:
			case 32:
			case 33:
			case 34:
			case 35:
			case 36:
			case 37:
			case 38:
			case 39:
			case 40:
			case 41:
			case 42:
			case 43:
			case 44:
			case 45:
			case 46:
			case 47:
			case 48:
			case 49:
			case 50:
			case 51:
			case 52:
			case 53:
			case 54:
			case 55:
			case 56:
			case 57:
			case 58:
			case 59:
			case 61:
				_ = 61;
				break;
			case 70:
				if ((WMI_Data & 1) == 1)
				{
					CallingVariations.SetUSB(0);
					CallingVariations.ReloadActivePowerPlan();
				}
				if ((WMI_Data & 0x1000) == 4096)
				{
					Global.features.LoadDefault = true;
				}
				else
				{
					Global.features.LoadDefault = false;
				}
				if ((WMI_Data & 0x2000) == 8192)
				{
					try
					{
						Global.features.LoopBeeperStop();
						Global.features.PCbeep = 1;
						CallingVariations.pc_beep_Mute(p1: true);
					}
					catch
					{
					}
				}
				if ((WMI_Data & 0x20000) == 131072)
				{
					Global.features.OCLoadDefault = true;
				}
				break;
			case 82:
				Global.features.DefaultPowerConverationMode = WMI_Data >> 4;
				Global.features.DefaultPowerConverationMode = Global.features.DefaultPowerConverationMode & 3;
				if ((WMI_Data & 0x200000) == 2097152)
				{
					Global.features.EnergyStar15C = 1;
				}
				if ((WMI_Data & 0x8000000) == 134217728)
				{
					Global.features.BatteryChargeControl = 1;
				}
				break;
			case 122:
				if ((WMI_Data & 1) == 1)
				{
					Global.features.FanSpeedSupport = true;
				}
				else
				{
					Global.features.FanSpeedSupport = false;
				}
				if ((WMI_Data & 2) == 2)
				{
					Global.features.SupportGamingGroup = true;
				}
				else
				{
					Global.features.SupportGamingGroup = false;
				}
				if ((WMI_Data & 4) == 4)
				{
					Global.features.Support3dHeadphone = true;
				}
				else
				{
					Global.features.Support3dHeadphone = false;
				}
				if ((WMI_Data & 8) == 8)
				{
					Global.features.SupportTpColor = true;
				}
				else
				{
					Global.features.SupportTpColor = false;
				}
				if ((WMI_Data & 0x10) == 16)
				{
					Global.features.CustomFanSupport = true;
				}
				else
				{
					Global.features.CustomFanSupport = false;
				}
				if ((WMI_Data & 0x20) == 32)
				{
					Global.features.WakeUpLanSupport = true;
				}
				else
				{
					Global.features.WakeUpLanSupport = false;
				}
				if ((WMI_Data & 0x40) == 64)
				{
					Global.features.SupportCheckNotAirplaneOsd = true;
				}
				if ((WMI_Data & 0x100) == 256)
				{
					Global.features.SupportUsbHubReset = true;
				}
				else
				{
					Global.features.SupportUsbHubReset = false;
				}
				if ((WMI_Data & 0x200) == 512)
				{
					Global.features.SupportBootChangeCPUVoltage = true;
				}
				if ((WMI_Data & 0x800) == 2048)
				{
					Global.features.SupportTpColor = true;
				}
				else
				{
					Global.features.SupportTpColor = false;
				}
				if ((WMI_Data & 0x1000) == 4096)
				{
					Global.features.SupportLightbar = true;
				}
				else
				{
					Global.features.SupportLightbar = false;
				}
				if ((WMI_Data & 0x4000) == 16384)
				{
					Global.features.Support6WhKb = true;
				}
				else
				{
					Global.features.Support6WhKb = false;
				}
				if ((WMI_Data & 0x8000) == 32768)
				{
					Global.features.SupportFanLess = true;
				}
				else
				{
					Global.features.SupportFanLess = false;
				}
				if ((WMI_Data & 0x10000) == 65536)
				{
					Global.features.FanExists = false;
				}
				if ((WMI_Data & 0x20000) == 131072)
				{
					Global.features.SupportTpSmbios = true;
				}
				if ((WMI_Data & 0x40000) == 262144)
				{
					Global.features.SupportLogoColor = true;
				}
				if ((WMI_Data & 0x80000) == 524288)
				{
					Global.features.SupportWmi3dHp = true;
				}
				if ((WMI_Data & 0x100000) == 1048576)
				{
					Global.features.SupportMSHybrid_dGPUSwicth = true;
				}
				if ((WMI_Data & 0x200000) == 2097152)
				{
					Global.features.SupportEthernetLED = true;
				}
				if ((WMI_Data & 0x400000) == 4194304)
				{
					Global.features.SupportEss = true;
				}
				if ((WMI_Data & 0x800000) == 8388608)
				{
					Global.features.SupportCPUOC_WMI122Bit23 = true;
				}
				else
				{
					Global.features.SupportCPUOC_WMI122Bit23 = false;
				}
				if ((WMI_Data & 0x1000000) == 16777216)
				{
					Global.features.SupportXMP = true;
				}
				else
				{
					Global.features.SupportXMP = false;
				}
				if (((WMI_Data >> 26) & 1) == 1)
				{
					Global.features.SupportGPUOC_WMI = 1;
				}
				else
				{
					Global.features.SupportGPUOC_WMI = 0;
				}
				if (((WMI_Data >> 27) & 1) == 1)
				{
					Global.features.SupportGPUcustom_WMI = 1;
				}
				else
				{
					Global.features.SupportGPUcustom_WMI = 0;
				}
				if (((WMI_Data >> 28) & 1) == 1)
				{
					Global.features.SupportKBLEDsleep_WMI = 1;
				}
				else
				{
					Global.features.SupportKBLEDsleep_WMI = 0;
				}
				if ((WMI_Data & 0x40000000) == 1073741824)
				{
					Global.features.SupportHW_P_state = true;
				}
				else
				{
					Global.features.SupportHW_P_state = false;
				}
				break;
			case 96:
				if ((WMI_Data & 1) == 1)
				{
					Global.features.NoSupportHW_KB_Type = true;
				}
				else
				{
					Global.features.NoSupportHW_KB_Type = false;
				}
				if ((WMI_Data & 2) == 2)
				{
					Global.features.CheckUnigine = true;
				}
				else
				{
					Global.features.CheckUnigine = false;
				}
				if (((WMI_Data >> 2) & 1) == 1)
				{
					Global.features.SupportNewMode = true;
				}
				else
				{
					Global.features.SupportNewMode = false;
				}
				if (((WMI_Data >> 4) & 1) == 1)
				{
					Global.features.SupportSandTPScanCode = false;
				}
				else
				{
					Global.features.SupportSandTPScanCode = true;
				}
				if ((WMI_Data & 0x20) == 32)
				{
					Global.features.SupportAllModeGPUOC = true;
				}
				if (((WMI_Data >> 7) & 1) == 1)
				{
					Global.features.SupportAntiDust_Fan = true;
				}
				else
				{
					Global.features.SupportAntiDust_Fan = false;
				}
				if (((WMI_Data >> 8) & 1) == 1)
				{
					Global.features.SupportPerkeyDefaultStaticColor = true;
				}
				if (((WMI_Data >> 9) & 1) == 1)
				{
					Global.features.SupportDisablePCIE_ASPM = true;
				}
				else
				{
					Global.features.SupportDisablePCIE_ASPM = false;
				}
				if (((WMI_Data >> 10) & 1) == 1)
				{
					Global.features.SupportFanOffset = false;
				}
				else
				{
					Global.features.SupportFanOffset = true;
				}
				if (((WMI_Data >> 11) & 1) == 1)
				{
					Global.features.SupportLightBar_X170 = true;
				}
				else
				{
					Global.features.SupportLightBar_X170 = false;
				}
				if (((WMI_Data >> 12) & 1) == 1)
				{
					Global.features.SupportDTT = true;
				}
				else
				{
					Global.features.SupportDTT = false;
				}
				if (((WMI_Data >> 13) & 1) == 1)
				{
					Global.features.AMD_Manual_Mode = true;
				}
				else
				{
					Global.features.AMD_Manual_Mode = false;
				}
				break;
			case 60:
				if ((WMI_Data & 0x20) == 32)
				{
					Global.features.WakeUpLanState = 1;
				}
				else
				{
					Global.features.WakeUpLanState = 0;
				}
				Global.features.SetWakeUpOnLan();
				break;
			case 16:
			{
				SupportUWPAppsflags = WMI_Data;
				if ((WMI_Data & 1) == 1)
				{
					Global.features.SupportPowerMode = true;
				}
				else
				{
					Global.features.SupportPowerMode = false;
				}
				if ((WMI_Data & 2) == 2)
				{
					Global.features.SupportFlexikey = true;
				}
				else
				{
					Global.features.SupportFlexikey = false;
				}
				if ((WMI_Data & 4) == 4)
				{
					Global.features.SupportFlexiAccess = true;
				}
				else
				{
					Global.features.SupportFlexiAccess = false;
				}
				if ((WMI_Data & 0x20) == 32)
				{
					Global.features.SupportGPUOC = true;
				}
				else
				{
					Global.features.SupportGPUOC = false;
				}
				if ((WMI_Data & 0x40) == 64)
				{
					Global.features.SupportCPUOC_WMI16Bit6 = true;
				}
				else
				{
					Global.features.SupportCPUOC_WMI16Bit6 = false;
				}
				if ((WMI_Data & 0x80) == 128)
				{
					Global.features.SupportFanSpeedSetting = true;
				}
				else
				{
					Global.features.SupportFanSpeedSetting = false;
				}
				if ((WMI_Data & 0x100) == 256)
				{
					Global.features.SupportEnergySave = true;
				}
				else
				{
					Global.features.SupportEnergySave = false;
				}
				if ((WMI_Data & 0x200) == 512)
				{
					Global.features.SupportBatteryUtility = true;
				}
				else
				{
					Global.features.SupportBatteryUtility = false;
				}
				byte[] bytes = BitConverter.GetBytes(WMI_Data);
				Global.dchu.WriteAppSettings(0, 252, bytes.Count(), bytes);
				break;
			}
			}
		}

		public void Get_Features_list()
		{
			byte[] array = new byte[256];
			byte[] o_buffer = new byte[256];
			_ = new byte[24];
			array[0] = 8;
			Global.dchu.SetWMIPackageEx(4, array, ref o_buffer);
			SupportBIOSFeatureList_Version = (o_buffer[0] << 8) + o_buffer[1];
			DebugLog.WriteDbgLog2Outlog("SetWMI Package CMD=4 Sub-8 Version=" + o_buffer[0] + "." + o_buffer[1]);
			Global.dchu.WriteAppSettings(7, 0, 256, o_buffer);
			switch (SupportBIOSFeatureList_Version)
			{
			case 0:
				BIOSSpecialFeature_v0_0(o_buffer);
				break;
			case 256:
				BIOSSpecialFeature_v1_0(o_buffer);
				break;
			default:
				BIOSSpecialFeature_v0_0(o_buffer);
				break;
			}
		}

		private void BIOSSpecialFeature_v0_0(byte[] offset)
		{
			Global.features.DoWMIFlag(82, Global.dchu.GetWMI(82));
			Global.features.DoWMIFlag(122, Global.dchu.GetWMI(122));
			Global.features.DoWMIFlag(96, Global.dchu.GetWMI(96));
			Global.features.DoWMIFlag(60, Global.dchu.GetWMI(60));
			Global.features.DoWMIFlag(16, Global.dchu.GetWMI(16));
			if ((offset[13] & 1) == 1)
			{
				SupportLimitGPUClock = true;
			}
			if (((offset[13] >> 1) & 1) == 1)
			{
				SupportGC6Setting = true;
				DebugLog.WriteDbgLog2Inlog("SupportGC6Setting");
			}
		}

		private void BIOSSpecialFeature_v1_0(byte[] offset)
		{
			int num = (offset[5] << 24) + (offset[4] << 16) + (offset[3] << 8) + offset[2];
			int num2 = (offset[9] << 24) + (offset[8] << 16) + (offset[7] << 8) + offset[6];
			int num3 = (offset[11] << 8) + offset[10];
			int num4 = (offset[14] << 8) + offset[13];
			DebugLog.WriteDbgLog2Outlog("WMI=4 Sub-8 Data\noffset2~5,WMI82=" + num + "\noffset6~9,WMI122=" + num2 + "\noffset10~11,WMI96=" + num3 + "\noffset12,WMI60=" + offset[12] + "\noffset13~14,WMI16=" + num4 + "\noffset15=" + offset[15] + "\noffset16=" + offset[16] + "     All data save to AppSettings 0x700");
			if (num + num2 + num3 + num4 == 0)
			{
				DoWMIFlag(82, Global.dchu.GetWMI(82));
				DoWMIFlag(122, Global.dchu.GetWMI(122));
				DoWMIFlag(96, Global.dchu.GetWMI(96));
				DoWMIFlag(60, Global.dchu.GetWMI(60));
				DoWMIFlag(16, Global.dchu.GetWMI(16));
			}
			else
			{
				DoWMIFlag(82, num);
				DoWMIFlag(122, num2);
				DoWMIFlag(96, num3);
				DoWMIFlag(60, offset[12]);
				DoWMIFlag(16, num4);
			}
			if ((offset[15] & 1) == 1)
			{
				SupportLimitGPUClock = true;
			}
			if (((offset[15] >> 1) & 1) == 1)
			{
				SupportGC6Setting = true;
			}
			if (((offset[15] >> 2) & 1) == 1)
			{
				SupportBatterySaverSetting = true;
			}
			if (((offset[15] >> 3) & 1) == 1)
			{
				DisableFnF2TouchPadHook = true;
			}
			if (((offset[15] >> 4) & 1) == 1)
			{
				SupportRescanCardReader = true;
			}
			if (((offset[15] >> 5) & 1) == 1)
			{
				DisableLAN_PowerSavingMode = true;
			}
			if (((offset[15] >> 6) & 1) == 1)
			{
				SupportDisplayTimeNever = true;
			}
			if (((offset[15] >> 7) & 1) == 1)
			{
				SupportRescanPS2Mouse = true;
			}
			if ((offset[16] & 1) == 1)
			{
				SupportMEPowerGatingDisable = true;
			}
			if (((offset[16] >> 1) & 1) == 1)
			{
				SupportPCI5Enable = true;
			}
			if (((offset[16] >> 2) & 1) == 1)
			{
				SupportSetDeviceSavePower = true;
			}
			if (((offset[16] >> 3) & 1) == 1)
			{
				ReadASPMControlStatus();
				SupportASPMControl = true;
			}
			if (((offset[16] >> 4) & 1) == 1)
			{
				SupportTurboFan = true;
			}
			if (((offset[16] >> 5) & 1) == 1)
			{
				SupportAMDCC30PowerMode = true;
			}
			if (((offset[16] >> 6) & 1) == 1)
			{
				SupportBATLowControl = true;
			}
			if ((offset[17] & 0xF) != 0)
			{
				SupportPowerModeBit = true;
				if ((offset[17] & 1) == 1)
				{
					SupportPowerModeBit_Quite = true;
				}
				if (((offset[17] >> 1) & 1) == 1)
				{
					SupportPowerModeBit_PowerSaving = true;
				}
				if (((offset[17] >> 2) & 1) == 1)
				{
					SupportPowerModeBit_Performance = true;
				}
				if (((offset[17] >> 3) & 1) == 1)
				{
					SupportPowerModeBit_Entertainment = true;
				}
			}
			SupportPowerModeUI_ID = offset[17] >> 4;
		}

		public void ReadASPMControlStatus()
		{
			byte[] array = new byte[256];
			byte[] o_buffer = new byte[256];
			_ = new byte[24];
			array[0] = 15;
			Global.dchu.SetWMIPackageEx(4, array, ref o_buffer);
			Global.PerformanceMode.ASPM_AC = o_buffer[1];
			Global.PerformanceMode.ASPM_DC = o_buffer[2];
			Global.EntertainmentMode.ASPM_AC = o_buffer[3];
			Global.EntertainmentMode.ASPM_DC = o_buffer[4];
			Global.QuietMode.ASPM_AC = o_buffer[5];
			Global.QuietMode.ASPM_DC = o_buffer[6];
			Global.PwrsavingeMode.ASPM_AC = o_buffer[7];
			Global.PwrsavingeMode.ASPM_DC = o_buffer[8];
			DebugLog.WriteDbgLog2Outlog("SupportASPMControl\nEntertainmentMode ACPM AC=" + Global.EntertainmentMode.ASPM_AC + " DC=" + Global.EntertainmentMode.ASPM_DC + "\nPerformanceMode ACPM AC=" + Global.PerformanceMode.ASPM_AC + " DC=" + Global.PerformanceMode.ASPM_DC + "\nPwrsavingeMode ACPM AC=" + Global.PwrsavingeMode.ASPM_AC + " DC=" + Global.PwrsavingeMode.ASPM_DC + "\nQuietMode ACPM AC=" + Global.QuietMode.ASPM_AC + " DC=" + Global.QuietMode.ASPM_DC);
		}

		public byte GetBatterySaver_Status()
		{
			byte[] array = new byte[256];
			byte[] o_buffer = new byte[256];
			array[0] = 13;
			array[1] = 0;
			array[2] = 0;
			Global.dchu.SetWMIPackageEx(4, array, ref o_buffer);
			byte result = o_buffer[0];
			DebugLog.WriteDbgLog2Outlog("GetBatterySaverStatus=" + result);
			return result;
		}

		public void SetBatterySaver_Status(byte status)
		{
			byte[] array = new byte[256];
			byte[] o_buffer = new byte[256];
			array[0] = 13;
			array[1] = 1;
			array[2] = status;
			Global.dchu.SetWMIPackageEx(4, array, ref o_buffer);
			DebugLog.WriteDbgLog2Outlog("SetBatterySaverStatus=" + status);
		}

		public void SetWakeUpOnLan()
		{
			if (!WakeUpLanSupport)
			{
				return;
			}
			try
			{
				string text = null;
				string text2 = "1";
				string text3 = "2";
				text3 = WakeUpLanState.ToString();
				RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SYSTEM\\CurrentControlSet\\Control\\Class\\{4D36E972-E325-11CE-BFC1-08002BE10318}");
				string[] subKeyNames = registryKey.GetSubKeyNames();
				foreach (string name in subKeyNames)
				{
					RegistryKey? registryKey2 = registryKey.OpenSubKey(name);
					text2 = (string)registryKey2.GetValue("S5WakeOnLan");
					text = registryKey2.ToString();
					if (text2 != null)
					{
						Registry.SetValue(text, "PnPCapabilities", 256);
					}
					text2 = (string)registryKey2.GetValue("ShutdownWake");
					text = registryKey2.ToString();
					if (text2 != null)
					{
						Registry.SetValue(text, "PnPCapabilities", 256);
					}
					text2 = (string)registryKey2.GetValue("WakeOnSlot");
					text = registryKey2.ToString();
					if (text2 != null)
					{
						Registry.SetValue(text, "PnPCapabilities", 256);
						Registry.SetValue(text, "WakeOnLink", "2");
					}
				}
				_ = text3 == text2;
			}
			catch
			{
			}
		}

		public void SetUILanguage(byte value)
		{
			int page = 1;
			int offset = 2;
			byte[] bytes = BitConverter.GetBytes((short)value);
			int length = 1;
			Global.dchu.WriteAppSettings(page, offset, length, bytes);
		}

		public byte GetUILanguage()
		{
			int page = 1;
			int offset = 2;
			int length = 1;
			try
			{
				byte[] array = Global.dchu.ReadAppSettings(page, offset, length);
				if (array[0] == 0)
				{
					array[0] = 1;
					Global.features.SetUILanguage(array[0]);
				}
				return array[0];
			}
			catch
			{
				Global.features.SetUILanguage(1);
			}
			return 1;
		}

		public void SetShowOSD(byte value)
		{
			int page = 1;
			int offset = 3;
			byte[] bytes = BitConverter.GetBytes((short)value);
			int length = 1;
			Global.dchu.WriteAppSettings(page, offset, length, bytes);
		}

		public byte GetShowOSD()
		{
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			int page = 1;
			int offset = 3;
			int length = 1;
			try
			{
				return Global.dchu.ReadAppSettings(page, offset, length)[0];
			}
			catch
			{
				MessageBox.Show("Error");
			}
			return 0;
		}

		public void SetUILanguageAutoDetect(byte value)
		{
			int page = 1;
			int offset = 4;
			byte[] bytes = BitConverter.GetBytes((short)value);
			int length = 1;
			Global.dchu.WriteAppSettings(page, offset, length, bytes);
		}

		public byte GetUILanguageAutoDetect()
		{
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			int page = 1;
			int offset = 4;
			int length = 1;
			try
			{
				return Global.dchu.ReadAppSettings(page, offset, length)[0];
			}
			catch
			{
				MessageBox.Show("Error");
			}
			return 0;
		}

		public void GetCustomerID()
		{
			byte[] array = new byte[256];
			array = Global.dchu.GetWMIPackage(17);
			Global.features.CustomerID = array[2];
			DebugLog.WriteDbgLog2Outlog("GetCustomerID=" + array[2]);
		}

		public void GetWMI18Package()
		{
			byte[] array = new byte[256];
			array = Global.dchu.GetWMIPackage(18);
			if (array[208] != 0)
			{
				Global.features.CPUCore1WithDefaultValue = true;
			}
			else
			{
				Global.features.CPUCore1WithDefaultValue = false;
			}
			DebugLog.WriteDbgLog2Outlog("_Data_WMI18[0xD0]=" + array[208] + ", CPUCore1WithDefaultValue=" + Global.features.CPUCore1WithDefaultValue);
		}

		public byte GetDefaultPowerMode()
		{
			_ = new byte[256];
			return Global.dchu.GetWMIPackage(17)[13];
		}

		public void GetDCModePowerMode()
		{
			byte[] array = new byte[256];
			array = Global.dchu.GetWMIPackage(17);
			Global.features.DCMode_PowerMode = (array[13] >> 7) & 1;
			DebugLog.WriteDbgLog2Outlog("DCPowerMode=" + DCMode_PowerMode);
		}

		public string TranslationLanguage(string Text)
		{
			StringBuilder stringBuilder = new StringBuilder(255);
			string def = "null";
			int bufferSize = 255;
			string filePath = (filePath = Path.GetDirectoryName(Process.GetCurrentProcess().MainModule.FileName) + "\\mtlanguage.ini");
			GetPrivateProfileString((CleDef.UI_Language)Global.features.GetUILanguage() switch
			{
				CleDef.UI_Language.system => CultureInfo.CurrentCulture.Name.ToLower(), 
				CleDef.UI_Language.en_us => "en-us", 
				CleDef.UI_Language.en_gb => "en-us", 
				CleDef.UI_Language.es => "es", 
				CleDef.UI_Language.de => "de", 
				CleDef.UI_Language.it => "it", 
				CleDef.UI_Language.ja => "ja", 
				CleDef.UI_Language.ko => "ko", 
				CleDef.UI_Language.zh_cn => "zh-cn", 
				CleDef.UI_Language.zh_tw => "zh-tw", 
				CleDef.UI_Language.fr_fr => "fr-fr", 
				CleDef.UI_Language.fr_ca => "fr-ca", 
				CleDef.UI_Language.pt_br => "pt-br", 
				CleDef.UI_Language.pt_pt => "pt-pt", 
				CleDef.UI_Language.tr_tr => "tr-tr", 
				CleDef.UI_Language.th_th => "th-th", 
				CleDef.UI_Language.vi_vn => "vi-vn", 
				CleDef.UI_Language.ru => "ru", 
				CleDef.UI_Language.ja_ep => "ja-ep", 
				_ => "en-us", 
			}, Text, def, stringBuilder, bufferSize, filePath);
			return stringBuilder.ToString();
		}

		private string GetRegPath()
		{
			string value = "USB\\VID_0BDA&PID_8153";
			string text = "1";
			RegistryKey registryKey = null;
			RegistryKey registryKey2 = Registry.LocalMachine.OpenSubKey("SYSTEM\\CurrentControlSet\\Control\\Class\\{4D36E972-E325-11CE-BFC1-08002BE10318}");
			string[] subKeyNames = registryKey2.GetSubKeyNames();
			foreach (string name in subKeyNames)
			{
				registryKey = registryKey2.OpenSubKey(name);
				text = (string)registryKey.GetValue("DeviceInstanceID");
				if (text == null)
				{
					return null;
				}
				if (text.Contains(value))
				{
					return registryKey.ToString();
				}
			}
			return null;
		}

		private bool GetS5WakupOnLan()
		{
			string regPath = GetRegPath();
			if (regPath == null)
			{
				return false;
			}
			if (Registry.GetValue(regPath, "S5WakeOnLan", "1").ToString() == "1")
			{
				return true;
			}
			return false;
		}

		private bool GetAllowWakeup()
		{
			string regPath = GetRegPath();
			if (regPath == null)
			{
				return false;
			}
			uint num = Convert.ToUInt32(Registry.GetValue(regPath, "PnPCapabilities", 16));
			bool flag = false;
			return num switch
			{
				0u => true, 
				16u => false, 
				24u => false, 
				256u => true, 
				280u => false, 
				_ => true, 
			};
		}

		private bool GetFastStartup()
		{
			if (Registry.GetValue("HKEY_LOCAL_MACHINE\\SYSTEM\\CurrentControlSet\\Control\\Session Manager\\Power", "HiberbootEnabled", "1").ToString() == "1")
			{
				return true;
			}
			return false;
		}

		public void UpdateWolStatus(bool IsShutdown)
		{
			bool s5WakupOnLan = GetS5WakupOnLan();
			bool allowWakeup = GetAllowWakeup();
			bool fastStartup = GetFastStartup();
			uint num = 0u;
			if (allowWakeup)
			{
				num++;
			}
			if (s5WakupOnLan)
			{
				num += 2;
			}
			if (fastStartup)
			{
				num += 4;
			}
			if (IsShutdown)
			{
				num += 8;
			}
			Global.dchu.SetWMI(121, 22, num);
			DebugLog.WriteDbgLog2Outlog("UpdateWol");
		}

		public void CheckModernStandbySupport()
		{
			string fileName = "Powercfg.exe";
			string arguments = "/a";
			Process process = new Process();
			process.StartInfo = new ProcessStartInfo
			{
				FileName = fileName,
				Arguments = arguments,
				UseShellExecute = false,
				CreateNoWindow = true,
				RedirectStandardOutput = true
			};
			process.EnableRaisingEvents = true;
			process.Start();
			if (process.StandardOutput.ReadToEnd().Split(new char[1] { '\r' })[1].Contains("S0"))
			{
				Global.features.SupportModernStandby = true;
				DebugLog.WriteDbgLog2Outlog("SupportModernStandby");
			}
			else
			{
				Global.features.SupportModernStandby = false;
			}
		}

		public string GetOEM_ini_Data(string section, string name)
		{
			string result = null;
			StringBuilder stringBuilder = new StringBuilder(255);
			string def = "null";
			int bufferSize = 255;
			GetPrivateProfileString(section, name, def, stringBuilder, bufferSize, "C:\\Program Files (x86)\\ControlCenter\\oem.ini");
			if (stringBuilder.ToString() != "null")
			{
				result = stringBuilder.ToString();
			}
			return result;
		}

		public void Insyde_AirplaneMode_Control()
		{
			if ((int)Registry.GetValue("HKEY_LOCAL_MACHINE\\SYSTEM\\CurrentControlSet\\Control\\RadioManagement\\SystemRadioState", "", 0) == 0)
			{
				Global.dchu.SetWMI(121, 26, 1u);
				SetAirplaneMode(1);
			}
			else
			{
				Global.dchu.SetWMI(121, 26, 0u);
				SetAirplaneMode(0);
			}
		}

		public void AMD_CPU_Check()
		{
			string text = (string)Registry.GetValue("HKEY_LOCAL_MACHINE\\HARDWARE\\DESCRIPTION\\System\\CentralProcessor\\0", "ProcessorNameString", "None");
			if (text.Contains("AMD"))
			{
				text = text.ToLower();
				ccx = new AMD_CCX();
				ccx.ProcessorNameString = text;
				if (text.Contains("3100"))
				{
					ccx.TurboFrequency = 3900;
					ccx.BaseFrequency = 3600;
				}
				else if (text.Contains("3300"))
				{
					ccx.TurboFrequency = 4300;
					ccx.BaseFrequency = 3800;
				}
				else if (text.Contains("3600x"))
				{
					ccx.TurboFrequency = 4400;
					ccx.BaseFrequency = 3800;
				}
				else if (text.Contains("3600"))
				{
					ccx.TurboFrequency = 4200;
					ccx.BaseFrequency = 3600;
				}
				else if (text.Contains("3700x"))
				{
					ccx.TurboFrequency = 4400;
					ccx.BaseFrequency = 3600;
				}
				else if (text.Contains("3900"))
				{
					ccx.TurboFrequency = 4300;
					ccx.BaseFrequency = 3100;
				}
				else
				{
					ccx.TurboFrequency = 4300;
					ccx.BaseFrequency = 3100;
					DebugLog.WriteDbgLog2Outlog("AMD Unknow ProcessorNameString= " + text);
				}
				AMD_CPU = true;
				DebugLog.WriteDbgLog2Outlog("AMD ProcessorNameString= " + text + ", TurboFrequency=" + ccx.TurboFrequency + ", BaseFrequency=" + ccx.BaseFrequency);
			}
		}

		public bool IsSupportRyzenMaster()
		{
			int clevoID = ClevoID;
			if (clevoID == 20720 || clevoID == 20724)
			{
				return true;
			}
			return false;
		}

		public bool IsRyzenMasterInstalled()
		{
			Process process = new Process();
			process.StartInfo.FileName = "powershell";
			process.StartInfo.CreateNoWindow = true;
			process.StartInfo.UseShellExecute = false;
			process.StartInfo.RedirectStandardOutput = true;
			process.StartInfo.Arguments = "pnputil -e";
			process.Start();
			if (process.StandardOutput.ReadToEnd().Contains("03/31/2020 1.7.0.0"))
			{
				return true;
			}
			return false;
		}

		public void UninstallRyzenMasterSDK()
		{
			DebugLog.WriteDbgLog2Inlog("w_arg254^cmd /c start /min xcopy \"" + Application.StartupPath + "\\AMD\\UninstallRyzenMasterDriver.exe\" \"C:\\Program Files (x86)\\ControlCenter\\DCHU\\\" /S /Y");
			Thread.Sleep(1000);
			DebugLog.WriteDbgLog2Inlog("w_arg254^C:\\Program Files (x86)\\ControlCenter\\DCHU\\UninstallRyzenMasterDriver.exe");
		}

		public void EnergySaveInit()
		{
			Init_INIFile();
			GetSaveModeCountFromIni();
			GetChargeLimitFromWMI_17();
			if (SaveModeCount > 0)
			{
				GetSaveModeListFromIni();
				GetEnergySaveStatus();
				if (isUtilityStart)
				{
					GetSelectProfile();
					EnableEnergySave(bEnable: false);
					cmd = GetAllCommandForWMI_118();
					SetEnergySaveInfo2EC(cmd);
					EnableEnergySave(bEnable: true);
				}
			}
			else if (Global.features.CustomerID == 5 && (nStopChargeLimitFromWMI_17 != 0 || nStopDischargeLimitFromWMI_17 != 0))
			{
				EnableEnergySave(bEnable: false);
				cmd = GetAllCommandForDefaultStopCharge();
				SetEnergySaveInfo2EC(cmd);
				EnableEnergySave(bEnable: true);
				SetSaveModeList2Ini();
				DebugLog.WriteDbgLog2Outlog("EnergySaveInit Set StopChargeLimit=" + nStopChargeLimitFromWMI_17 + ", StopDischargeLimit=" + nStopDischargeLimitFromWMI_17);
			}
		}

		private void Init_INIFile()
		{
			ini = new IniFile("EnergySave.ini", "C:\\ComboKey");
		}

		private void AddDefault2SaveModeList()
		{
			EnergySaveInfo energySaveInfo = new EnergySaveInfo();
			energySaveInfo.Name = "Default";
			energySaveInfo.isSchedule1_Enable = false;
			energySaveInfo.isSchedule2_Enable = false;
			energySaveInfo.Schedule1_Start = 0;
			energySaveInfo.Schedule1_End = 1;
			energySaveInfo.Schedule2_Start = 0;
			energySaveInfo.Schedule2_End = 1;
			energySaveInfo.isSunday = false;
			energySaveInfo.isMonday = false;
			energySaveInfo.isTuesday = false;
			energySaveInfo.isWednesday = false;
			energySaveInfo.isThursday = false;
			energySaveInfo.isFriday = false;
			energySaveInfo.isSaturday = false;
			energySaveInfo.isBatterySettingAuto = true;
			energySaveInfo.ChargeLimit = nStopChargeLimitFromWMI_17;
			energySaveInfo.DischargeLimit = nStopDischargeLimitFromWMI_17;
			energySaveInfo.isEveryday = true;
			SaveModeList.Add(energySaveInfo);
		}

		private void SetSaveModeList2Ini()
		{
			AddDefault2SaveModeList();
			ini.Write("EnergySaveStart", "True", "MainSetting");
			ini.Write("Count", SaveModeList.Count.ToString(), "MainSetting");
			for (int i = 0; i < SaveModeList.Count; i++)
			{
				string text = "profile_" + i;
				ini.Write(text, SaveModeList[i].Name, "MainSetting");
				ini.Write("Schedule1_Enable", Convert.ToString(SaveModeList[i].isSchedule1_Enable), text);
				ini.Write("Schedule2_Enable", Convert.ToString(SaveModeList[i].isSchedule2_Enable), text);
				ini.Write("Schedule1_Start", Convert.ToString(SaveModeList[i].Schedule1_Start), text);
				ini.Write("Schedule1_End", Convert.ToString(SaveModeList[i].Schedule1_End), text);
				ini.Write("Schedule2_Start", Convert.ToString(SaveModeList[i].Schedule2_Start), text);
				ini.Write("Schedule2_End", Convert.ToString(SaveModeList[i].Schedule2_End), text);
				ini.Write("SUN", Convert.ToString(SaveModeList[i].isSunday), text);
				ini.Write("MON", Convert.ToString(SaveModeList[i].isMonday), text);
				ini.Write("TUE", Convert.ToString(SaveModeList[i].isTuesday), text);
				ini.Write("WED", Convert.ToString(SaveModeList[i].isWednesday), text);
				ini.Write("THU", Convert.ToString(SaveModeList[i].isThursday), text);
				ini.Write("FRI", Convert.ToString(SaveModeList[i].isFriday), text);
				ini.Write("SAT", Convert.ToString(SaveModeList[i].isSaturday), text);
				ini.Write("AUTO", Convert.ToString(SaveModeList[i].isBatterySettingAuto), text);
				ini.Write("ChargeLimit", Convert.ToString(SaveModeList[i].ChargeLimit), text);
				ini.Write("DischargeLimit", Convert.ToString(SaveModeList[i].DischargeLimit), text);
				ini.Write("Everyday", Convert.ToString(SaveModeList[i].isEveryday), text);
			}
		}

		private int GetSaveModeCountFromIni()
		{
			SaveModeCount = Convert.ToInt32(ini.Read("Count", "MainSetting"));
			return SaveModeCount;
		}

		private void EnableEnergySave(bool bEnable)
		{
			int num = 0;
			num = ((!bEnable) ? 83886080 : 83886081);
			Global.dchu.SetWMI(118, (uint)num);
		}

		private void GetSaveModeListFromIni()
		{
			SaveModeList.Clear();
			for (int i = 0; i < SaveModeCount; i++)
			{
				string text = "profile_" + i;
				EnergySaveInfo energySaveInfo = new EnergySaveInfo();
				energySaveInfo.Name = ini.Read(text, "MainSetting");
				energySaveInfo.isSchedule1_Enable = Convert.ToBoolean(ini.Read("Schedule1_Enable", text));
				energySaveInfo.isSchedule2_Enable = Convert.ToBoolean(ini.Read("Schedule2_Enable", text));
				energySaveInfo.Schedule1_Start = Convert.ToInt32(ini.Read("Schedule1_Start", text));
				energySaveInfo.Schedule1_End = Convert.ToInt32(ini.Read("Schedule1_End", text));
				energySaveInfo.Schedule2_Start = Convert.ToInt32(ini.Read("Schedule2_Start", text));
				energySaveInfo.Schedule2_End = Convert.ToInt32(ini.Read("Schedule2_End", text));
				energySaveInfo.isSunday = Convert.ToBoolean(ini.Read("SUN", text));
				energySaveInfo.isMonday = Convert.ToBoolean(ini.Read("MON", text));
				energySaveInfo.isTuesday = Convert.ToBoolean(ini.Read("TUE", text));
				energySaveInfo.isWednesday = Convert.ToBoolean(ini.Read("WED", text));
				energySaveInfo.isThursday = Convert.ToBoolean(ini.Read("THU", text));
				energySaveInfo.isFriday = Convert.ToBoolean(ini.Read("FRI", text));
				energySaveInfo.isSaturday = Convert.ToBoolean(ini.Read("SAT", text));
				energySaveInfo.isEveryday = Convert.ToBoolean(ini.Read("Everyday", text));
				energySaveInfo.isBatterySettingAuto = Convert.ToBoolean(ini.Read("AUTO", text));
				energySaveInfo.ChargeLimit = Convert.ToInt32(ini.Read("ChargeLimit", text));
				energySaveInfo.DischargeLimit = Convert.ToInt32(ini.Read("DischargeLimit", text));
				SaveModeList.Add(energySaveInfo);
			}
		}

		private void GetEnergySaveStatus()
		{
			isUtilityStart = Convert.ToBoolean(ini.Read("EnergySaveStart", "MainSetting"));
		}

		private int GetSelectProfile()
		{
			SelectItem = Convert.ToInt32(ini.Read("SelectProfile", "MainSetting"));
			if (SelectItem < 0)
			{
				SelectItem = 0;
			}
			return SelectItem;
		}

		private List<int> GetAllCommandForWMI_118()
		{
			List<int> list = new List<int>();
			int num = 0;
			DateTime now = DateTime.Now;
			int num2 = 0;
			switch (now.DayOfWeek.ToString())
			{
			case "Sunday":
				num2 = 0;
				break;
			case "Monday":
				num2 = 1;
				break;
			case "Tuesday":
				num2 = 2;
				break;
			case "Wednesday":
				num2 = 3;
				break;
			case "Thursday":
				num2 = 4;
				break;
			case "Friday":
				num2 = 5;
				break;
			case "Saturday":
				num2 = 6;
				break;
			}
			num2 <<= 17;
			num = 16777216;
			list.Add(num + now.Second + (now.Minute << 6) + (now.Hour << 12) + num2);
			num = 33554432;
			int num3 = 0;
			int num4 = 0;
			if (SaveModeList[SelectItem].isEveryday)
			{
				num3 = 255;
			}
			if (!SaveModeList[SelectItem].isEveryday && SaveModeList[SelectItem].isSunday)
			{
				num3++;
			}
			if (!SaveModeList[SelectItem].isEveryday && SaveModeList[SelectItem].isMonday)
			{
				num3 += 2;
			}
			if (!SaveModeList[SelectItem].isEveryday && SaveModeList[SelectItem].isTuesday)
			{
				num3 += 4;
			}
			if (!SaveModeList[SelectItem].isEveryday && SaveModeList[SelectItem].isWednesday)
			{
				num3 += 8;
			}
			if (!SaveModeList[SelectItem].isEveryday && SaveModeList[SelectItem].isThursday)
			{
				num3 += 16;
			}
			if (!SaveModeList[SelectItem].isEveryday && SaveModeList[SelectItem].isFriday)
			{
				num3 += 32;
			}
			if (!SaveModeList[SelectItem].isEveryday && SaveModeList[SelectItem].isSaturday)
			{
				num3 += 64;
			}
			if (SaveModeList[SelectItem].isBatterySettingAuto)
			{
				num4 = ((nStopChargeLimitFromWMI_17 == 0 || nStopDischargeLimitFromWMI_17 == 0) ? 95 : nStopDischargeLimitFromWMI_17);
			}
			else
			{
				num4 = SaveModeList[SelectItem].DischargeLimit;
			}
			list.Add(num + num3 + (num4 << 8));
			int num5 = 0;
			int num6 = 0;
			if (SaveModeList[SelectItem].isSchedule1_Enable)
			{
				num = 50331648;
				num5 = SaveModeList[SelectItem].Schedule1_Start;
				num6 = SaveModeList[SelectItem].Schedule1_End;
				list.Add(num + (num5 << 6) + (num6 << 17));
			}
			else
			{
				num = 50331648;
				list.Add(num);
			}
			int num7 = 0;
			int num8 = 0;
			if (SaveModeList[SelectItem].isSchedule2_Enable)
			{
				num = 67108864;
				num7 = SaveModeList[SelectItem].Schedule2_Start;
				num8 = SaveModeList[SelectItem].Schedule2_End;
				list.Add(num + (num7 << 6) + (num8 << 17));
			}
			else
			{
				num = 67108864;
				list.Add(num);
			}
			num = 100663296;
			int num9 = 0;
			int num10 = 0;
			if (SaveModeList[SelectItem].isBatterySettingAuto)
			{
				if (nStopChargeLimitFromWMI_17 != 0 && nStopDischargeLimitFromWMI_17 != 0)
				{
					num9 = nStopDischargeLimitFromWMI_17;
					num10 = nStopChargeLimitFromWMI_17;
				}
				else
				{
					num9 = 95;
					num10 = 100;
				}
			}
			else
			{
				num9 = SaveModeList[SelectItem].DischargeLimit;
				num10 = SaveModeList[SelectItem].ChargeLimit;
			}
			list.Add(num + num9 + (num10 << 8));
			return list;
		}

		private List<int> GetAllCommandForDefaultStopCharge()
		{
			List<int> list = new List<int>();
			int num = 0;
			DateTime now = DateTime.Now;
			int num2 = 0;
			switch (now.DayOfWeek.ToString())
			{
			case "Sunday":
				num2 = 0;
				break;
			case "Monday":
				num2 = 1;
				break;
			case "Tuesday":
				num2 = 2;
				break;
			case "Wednesday":
				num2 = 3;
				break;
			case "Thursday":
				num2 = 4;
				break;
			case "Friday":
				num2 = 5;
				break;
			case "Saturday":
				num2 = 6;
				break;
			}
			num2 <<= 17;
			num = 16777216;
			list.Add(num + now.Second + (now.Minute << 6) + (now.Hour << 12) + num2);
			num = 33554432;
			int num3 = 0;
			int num4 = nStopDischargeLimitFromWMI_17;
			num3 = 255;
			list.Add(num + num3 + (num4 << 8));
			num = 50331648;
			list.Add(num);
			num = 67108864;
			list.Add(num);
			num = 100663296;
			int num5 = nStopDischargeLimitFromWMI_17;
			int num6 = nStopChargeLimitFromWMI_17;
			list.Add(num + num5 + (num6 << 8));
			return list;
		}

		private void SetEnergySaveInfo2EC(List<int> cmd)
		{
			for (int i = 0; i < cmd.Count; i++)
			{
				Global.dchu.SetWMI(118, (uint)cmd[i]);
			}
		}

		private void GetChargeLimitFromWMI_17()
		{
			byte[] wMIPackage = Global.dchu.GetWMIPackage(17);
			nStopChargeLimitFromWMI_17 = wMIPackage[208];
			nStopDischargeLimitFromWMI_17 = wMIPackage[209];
			DebugLog.WriteDbgLog2Outlog("EnergySave GetChargeLimitFromWMI_17(), StopChargeLimit(0xD0)=" + nStopChargeLimitFromWMI_17 + ", StopDischargeLimit(0xD1)=" + nStopDischargeLimitFromWMI_17);
		}

		public void GetInfo()
		{
			string text = (string)Registry.GetValue("HKEY_LOCAL_MACHINE\\HARDWARE\\DESCRIPTION\\System\\BIOS", "BIOSVersion", "None");
			DebugLog.WriteDbgLog2Outlog("BIOSVersion: " + text);
			DebugLog.WriteDbgLog2Outlog("ECVersion:" + Global.dchu.GetECVersion());
			Global.dchu.GetECoff();
		}

		[DllImport("user32.dll")]
		internal static extern DISP_CHANGE ChangeDisplaySettingsEx(string lpszDeviceName, ref DEVMODE lpDevMode, IntPtr hwnd, DisplaySettingsFlags dwflags, IntPtr lParam);

		public void Rotation180()
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			_ = SystemInformation.ScreenOrientation;
			DEVMODE lpDevMode = default;
			lpDevMode.dmDeviceName = new string(new char[32]);
			lpDevMode.dmFormName = new string(new char[32]);
			lpDevMode.dmSize = (short)Marshal.SizeOf(lpDevMode);
			if (EnumDisplaySettings(null, -1, ref lpDevMode) != 0)
			{
				int dmPelsHeight = lpDevMode.dmPelsHeight;
				switch (lpDevMode.dmDisplayOrientation)
				{
				case 0:
					lpDevMode.dmDisplayOrientation = 2;
					break;
				case 3:
					lpDevMode.dmPelsHeight = lpDevMode.dmPelsWidth;
					lpDevMode.dmPelsWidth = dmPelsHeight;
					lpDevMode.dmDisplayOrientation = 2;
					break;
				case 2:
					lpDevMode.dmDisplayOrientation = 0;
					break;
				case 1:
					lpDevMode.dmPelsHeight = lpDevMode.dmPelsWidth;
					lpDevMode.dmPelsWidth = dmPelsHeight;
					lpDevMode.dmDisplayOrientation = 2;
					break;
				}
				ChangeDisplaySettingsEx(default(DISPLAY_DEVICE).DeviceName, ref lpDevMode, IntPtr.Zero, DisplaySettingsFlags.CDS_UPDATEREGISTRY, IntPtr.Zero);
			}
		}

		private void SetScreenOrientaionRegistry(int value)
		{
		}

		public bool IsPCCExist()
		{
			Process[] processes = Process.GetProcesses();
			for (int i = 0; i < processes.Length; i++)
			{
				if (processes[i].ProcessName.ToString().Equals("PowerConsumptionControl"))
				{
					return true;
				}
			}
			return false;
		}

		public void GetAMD_RyzenParameterFromInsydeBuffer()
		{
			byte[] array = new byte[1];
			array = Global.dchu.ReadAppSettings(6, 0, 1);
			AMD_PPT_InsydeBuffer = array[0];
			array = Global.dchu.ReadAppSettings(6, 1, 1);
			AMD_TDC_InsydeBuffer = array[0];
			array = Global.dchu.ReadAppSettings(6, 2, 1);
			AMD_EDC_InsydeBuffer = array[0];
			DebugLog.WriteDbgLog2Outlog("AMD_PPT_InsydeBuffer=" + AMD_PPT_InsydeBuffer + ", AMD_TDC_InsydeBuffer=" + AMD_TDC_InsydeBuffer + ", AMD_EDC_InsydeBuffer=" + AMD_EDC_InsydeBuffer);
		}

		public void SetAMD_PowerConsumption(AMD_Ryzen _AMD_Ryzen)
		{
			string command = "";
			if (_AMD_Ryzen.PPT == 0 || _AMD_Ryzen.TDC == 0 || _AMD_Ryzen.EDC == 0)
			{
				return;
			}
			switch (GetPowerMode())
			{
			case 2:
				if (clevo_AMD_Mode.Performance.PPT >= _AMD_Ryzen.PPT)
				{
					command = _AMD_Ryzen.PPT + " " + _AMD_Ryzen.TDC + " " + _AMD_Ryzen.EDC;
					AMD_PPT_Now = _AMD_Ryzen.PPT;
					AMD_TDC_Now = _AMD_Ryzen.TDC;
					AMD_EDC_Now = _AMD_Ryzen.EDC;
				}
				else
				{
					command = clevo_AMD_Mode.Performance.PPT + " " + clevo_AMD_Mode.Performance.TDC + " " + clevo_AMD_Mode.Performance.EDC;
					AMD_PPT_Now = clevo_AMD_Mode.Performance.PPT;
					AMD_TDC_Now = clevo_AMD_Mode.Performance.TDC;
					AMD_EDC_Now = clevo_AMD_Mode.Performance.EDC;
				}
				break;
			case 3:
				if (clevo_AMD_Mode.Entertainment.PPT >= _AMD_Ryzen.PPT)
				{
					command = _AMD_Ryzen.PPT + " " + _AMD_Ryzen.TDC + " " + _AMD_Ryzen.EDC;
					AMD_PPT_Now = _AMD_Ryzen.PPT;
					AMD_TDC_Now = _AMD_Ryzen.TDC;
					AMD_EDC_Now = _AMD_Ryzen.EDC;
				}
				else
				{
					command = clevo_AMD_Mode.Entertainment.PPT + " " + clevo_AMD_Mode.Entertainment.TDC + " " + clevo_AMD_Mode.Entertainment.EDC;
					AMD_PPT_Now = clevo_AMD_Mode.Entertainment.PPT;
					AMD_TDC_Now = clevo_AMD_Mode.Entertainment.TDC;
					AMD_EDC_Now = clevo_AMD_Mode.Entertainment.EDC;
				}
				break;
			case 0:
				if (clevo_AMD_Mode.Quiet.PPT >= _AMD_Ryzen.PPT)
				{
					command = _AMD_Ryzen.PPT + " " + _AMD_Ryzen.TDC + " " + _AMD_Ryzen.EDC;
					AMD_PPT_Now = _AMD_Ryzen.PPT;
					AMD_TDC_Now = _AMD_Ryzen.TDC;
					AMD_EDC_Now = _AMD_Ryzen.EDC;
				}
				else
				{
					command = clevo_AMD_Mode.Quiet.PPT + " " + clevo_AMD_Mode.Quiet.TDC + " " + clevo_AMD_Mode.Quiet.EDC;
					AMD_PPT_Now = clevo_AMD_Mode.Quiet.PPT;
					AMD_TDC_Now = clevo_AMD_Mode.Quiet.TDC;
					AMD_EDC_Now = clevo_AMD_Mode.Quiet.EDC;
				}
				break;
			case 1:
				if (clevo_AMD_Mode.Pwrsaving.PPT >= _AMD_Ryzen.PPT)
				{
					command = _AMD_Ryzen.PPT + " " + _AMD_Ryzen.TDC + " " + _AMD_Ryzen.EDC;
					AMD_PPT_Now = _AMD_Ryzen.PPT;
					AMD_TDC_Now = _AMD_Ryzen.TDC;
					AMD_EDC_Now = _AMD_Ryzen.EDC;
				}
				else
				{
					command = clevo_AMD_Mode.Pwrsaving.PPT + " " + clevo_AMD_Mode.Pwrsaving.TDC + " " + clevo_AMD_Mode.Pwrsaving.EDC;
					AMD_PPT_Now = clevo_AMD_Mode.Pwrsaving.PPT;
					AMD_TDC_Now = clevo_AMD_Mode.Pwrsaving.TDC;
					AMD_EDC_Now = clevo_AMD_Mode.Pwrsaving.EDC;
				}
				break;
			}
			if (Global.features.ClevoID == 20720 && Global.features.GetAMDManualMode() == 1)
			{
				Global.features.GetAMDManualModeCommand(ref command);
			}
			DebugLog.WriteDbgLog2Inlog("w_arg254^" + Application.StartupPath + "\\pcc.exe " + command);
		}

		public void RestoreAMD_PowerConsumption()
		{
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Invalid comparison between Unknown and I4
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			Global.features.ReleasePROC_HOT();
			int powerMode = GetPowerMode();
			Thread.Sleep(100);
			PowerStatus powerStatus = SystemInformation.PowerStatus;
			DebugLog.WriteDbgLog2Outlog("PowerLineStatus= " + ((object)powerStatus.PowerLineStatus/*cast due to constrained. prefix*/).ToString() + ", powermode=" + powerMode);
			if ((int)powerStatus.PowerLineStatus == 1)
			{
				switch (powerMode)
				{
				case 2:
					SetAMD_PowerConsumption(clevo_AMD_Mode.Performance);
					break;
				case 3:
					SetAMD_PowerConsumption(clevo_AMD_Mode.Entertainment);
					break;
				case 0:
					SetAMD_PowerConsumption(clevo_AMD_Mode.Quiet);
					break;
				case 1:
					SetAMD_PowerConsumption(clevo_AMD_Mode.Pwrsaving);
					break;
				}
			}
			else
			{
				if ((int)powerStatus.PowerLineStatus != 0)
				{
					return;
				}
				switch (powerMode)
				{
				case 2:
					if (clevo_AMD_Mode.Performance.PPT >= clevo_AMD_Mode.DC.PPT)
					{
						SetAMD_PowerConsumption(clevo_AMD_Mode.DC);
					}
					else
					{
						SetAMD_PowerConsumption(clevo_AMD_Mode.Performance);
					}
					break;
				case 3:
					if (clevo_AMD_Mode.Entertainment.PPT >= clevo_AMD_Mode.DC.PPT)
					{
						SetAMD_PowerConsumption(clevo_AMD_Mode.DC);
					}
					else
					{
						SetAMD_PowerConsumption(clevo_AMD_Mode.Entertainment);
					}
					break;
				case 0:
					if (clevo_AMD_Mode.Quiet.PPT >= clevo_AMD_Mode.DC.PPT)
					{
						SetAMD_PowerConsumption(clevo_AMD_Mode.DC);
					}
					else
					{
						SetAMD_PowerConsumption(clevo_AMD_Mode.Quiet);
					}
					break;
				case 1:
					if (clevo_AMD_Mode.Pwrsaving.PPT >= clevo_AMD_Mode.DC.PPT)
					{
						SetAMD_PowerConsumption(clevo_AMD_Mode.DC);
					}
					else
					{
						SetAMD_PowerConsumption(clevo_AMD_Mode.Pwrsaving);
					}
					break;
				}
			}
		}

		public void AMD_PowerConsumption_Thermal(AMD_Ryzen _AMD_Ryzen)
		{
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Invalid comparison between Unknown and I4
			//IL_0259: Unknown result type (might be due to invalid IL or missing references)
			int powerMode = GetPowerMode();
			PowerStatus powerStatus = SystemInformation.PowerStatus;
			if ((int)powerStatus.PowerLineStatus == 1)
			{
				switch (powerMode)
				{
				case 2:
					if (clevo_AMD_Mode.Performance.PPT < clevo_AMD_Mode.DC.PPT && clevo_AMD_Mode.Performance.TDC < clevo_AMD_Mode.DC.TDC && clevo_AMD_Mode.Performance.EDC < clevo_AMD_Mode.DC.EDC)
					{
						SetAMD_PowerConsumption(clevo_AMD_Mode.DC);
					}
					else
					{
						SetAMD_PowerConsumption(clevo_AMD_Mode.Performance);
					}
					break;
				case 3:
					if (clevo_AMD_Mode.Entertainment.PPT < clevo_AMD_Mode.DC.PPT && clevo_AMD_Mode.Entertainment.TDC < clevo_AMD_Mode.DC.TDC && clevo_AMD_Mode.Entertainment.EDC < clevo_AMD_Mode.DC.EDC)
					{
						SetAMD_PowerConsumption(clevo_AMD_Mode.DC);
					}
					else
					{
						SetAMD_PowerConsumption(clevo_AMD_Mode.Entertainment);
					}
					break;
				case 0:
					if (clevo_AMD_Mode.Quiet.PPT < clevo_AMD_Mode.DC.PPT && clevo_AMD_Mode.Quiet.TDC < clevo_AMD_Mode.DC.TDC && clevo_AMD_Mode.Quiet.EDC < clevo_AMD_Mode.DC.EDC)
					{
						SetAMD_PowerConsumption(clevo_AMD_Mode.DC);
					}
					else
					{
						SetAMD_PowerConsumption(clevo_AMD_Mode.Quiet);
					}
					break;
				case 1:
					if (clevo_AMD_Mode.Pwrsaving.PPT < clevo_AMD_Mode.DC.PPT && clevo_AMD_Mode.Pwrsaving.TDC < clevo_AMD_Mode.DC.TDC && clevo_AMD_Mode.Pwrsaving.EDC < clevo_AMD_Mode.DC.EDC)
					{
						SetAMD_PowerConsumption(clevo_AMD_Mode.DC);
					}
					else
					{
						SetAMD_PowerConsumption(clevo_AMD_Mode.Pwrsaving);
					}
					break;
				}
			}
			else
			{
				if ((int)powerStatus.PowerLineStatus != 0)
				{
					return;
				}
				switch (powerMode)
				{
				case 2:
					if (clevo_AMD_Mode.Performance.PPT < clevo_AMD_Mode.DC.PPT && clevo_AMD_Mode.Performance.TDC < clevo_AMD_Mode.DC.TDC && clevo_AMD_Mode.Performance.EDC < clevo_AMD_Mode.DC.EDC)
					{
						SetAMD_PowerConsumption(clevo_AMD_Mode.DC);
					}
					else
					{
						SetAMD_PowerConsumption(clevo_AMD_Mode.Performance);
					}
					break;
				case 3:
					if (clevo_AMD_Mode.Entertainment.PPT < clevo_AMD_Mode.DC.PPT && clevo_AMD_Mode.Entertainment.TDC < clevo_AMD_Mode.DC.TDC && clevo_AMD_Mode.Entertainment.EDC < clevo_AMD_Mode.DC.EDC)
					{
						SetAMD_PowerConsumption(clevo_AMD_Mode.DC);
					}
					else
					{
						SetAMD_PowerConsumption(clevo_AMD_Mode.Entertainment);
					}
					break;
				case 0:
					if (clevo_AMD_Mode.Quiet.PPT < clevo_AMD_Mode.DC.PPT && clevo_AMD_Mode.Quiet.TDC < clevo_AMD_Mode.DC.TDC && clevo_AMD_Mode.Quiet.EDC < clevo_AMD_Mode.DC.EDC)
					{
						SetAMD_PowerConsumption(clevo_AMD_Mode.DC);
					}
					else
					{
						SetAMD_PowerConsumption(clevo_AMD_Mode.Quiet);
					}
					break;
				case 1:
					if (clevo_AMD_Mode.Pwrsaving.PPT < clevo_AMD_Mode.DC.PPT && clevo_AMD_Mode.Pwrsaving.TDC < clevo_AMD_Mode.DC.TDC && clevo_AMD_Mode.Pwrsaving.EDC < clevo_AMD_Mode.DC.EDC)
					{
						SetAMD_PowerConsumption(clevo_AMD_Mode.DC);
					}
					else
					{
						SetAMD_PowerConsumption(clevo_AMD_Mode.Pwrsaving);
					}
					break;
				}
			}
		}

		public void ReleasePROC_HOT()
		{
			Global.dchu.SetWMI(121, 42, 1u);
			DebugLog.WriteDbgLog2Outlog("Talk EC Release PROC_HOT");
		}

		public void AMD_init()
		{
			byte[] array = new byte[256];
			array = Global.dchu.GetWMIPackage(17);
			for (int i = 0; i < 16; i++)
			{
				switch (i)
				{
				case 0:
					clevo_AMD_Mode.Default.PPT = array[208 + i];
					clevo_AMD_Mode.Default.TDC = array[224 + i];
					clevo_AMD_Mode.Default.EDC = array[240 + i];
					break;
				case 1:
					clevo_AMD_Mode.Thermal_1.PPT = array[208 + i];
					clevo_AMD_Mode.Thermal_1.TDC = array[224 + i];
					clevo_AMD_Mode.Thermal_1.EDC = array[240 + i];
					break;
				case 2:
					clevo_AMD_Mode.TotalPower_1.PPT = array[208 + i];
					clevo_AMD_Mode.TotalPower_1.TDC = array[224 + i];
					clevo_AMD_Mode.TotalPower_1.EDC = array[240 + i];
					break;
				case 3:
					clevo_AMD_Mode.Entertainment_Thermal_1.PPT = array[208 + i];
					clevo_AMD_Mode.Entertainment_Thermal_1.TDC = array[224 + i];
					clevo_AMD_Mode.Entertainment_Thermal_1.EDC = array[240 + i];
					break;
				case 4:
					clevo_AMD_Mode.Entertainment_Thermal_2.PPT = array[208 + i];
					clevo_AMD_Mode.Entertainment_Thermal_2.TDC = array[224 + i];
					clevo_AMD_Mode.Entertainment_Thermal_2.EDC = array[240 + i];
					break;
				case 5:
					clevo_AMD_Mode.DC1.PPT = array[208 + i];
					clevo_AMD_Mode.DC1.TDC = array[224 + i];
					clevo_AMD_Mode.DC1.EDC = array[240 + i];
					break;
				case 6:
					clevo_AMD_Mode.DC2.PPT = array[208 + i];
					clevo_AMD_Mode.DC2.TDC = array[224 + i];
					clevo_AMD_Mode.DC2.EDC = array[240 + i];
					break;
				case 11:
					clevo_AMD_Mode.Entertainment.PPT = array[208 + i];
					clevo_AMD_Mode.Entertainment.TDC = array[224 + i];
					clevo_AMD_Mode.Entertainment.EDC = array[240 + i];
					break;
				case 12:
					clevo_AMD_Mode.Performance.PPT = array[208 + i];
					clevo_AMD_Mode.Performance.TDC = array[224 + i];
					clevo_AMD_Mode.Performance.EDC = array[240 + i];
					break;
				case 13:
					clevo_AMD_Mode.Pwrsaving.PPT = array[208 + i];
					clevo_AMD_Mode.Pwrsaving.TDC = array[224 + i];
					clevo_AMD_Mode.Pwrsaving.EDC = array[240 + i];
					break;
				case 14:
					clevo_AMD_Mode.Quiet.PPT = array[208 + i];
					clevo_AMD_Mode.Quiet.TDC = array[224 + i];
					clevo_AMD_Mode.Quiet.EDC = array[240 + i];
					break;
				case 15:
					clevo_AMD_Mode.DC.PPT = array[208 + i];
					clevo_AMD_Mode.DC.TDC = array[224 + i];
					clevo_AMD_Mode.DC.EDC = array[240 + i];
					break;
				}
			}
		}

		public void AMD_init_2_0()
		{
			byte[] array = new byte[256];
			byte[] o_buffer = new byte[256];
			array[0] = 16;
			Global.dchu.SetWMIPackageEx(4, array, ref o_buffer);
			for (int i = 0; i < 16; i++)
			{
				switch (i)
				{
				case 0:
					clevo_AMD_Mode.Entertainment.PPT = o_buffer[i];
					clevo_AMD_Mode.Entertainment.TDC = o_buffer[16 + i];
					clevo_AMD_Mode.Entertainment.EDC = o_buffer[32 + i];
					break;
				case 1:
					clevo_AMD_Mode.Performance.PPT = o_buffer[i];
					clevo_AMD_Mode.Performance.TDC = o_buffer[16 + i];
					clevo_AMD_Mode.Performance.EDC = o_buffer[32 + i];
					break;
				case 2:
					clevo_AMD_Mode.Pwrsaving.PPT = o_buffer[i];
					clevo_AMD_Mode.Pwrsaving.TDC = o_buffer[16 + i];
					clevo_AMD_Mode.Pwrsaving.EDC = o_buffer[32 + i];
					break;
				case 3:
					clevo_AMD_Mode.Quiet.PPT = o_buffer[i];
					clevo_AMD_Mode.Quiet.TDC = o_buffer[16 + i];
					clevo_AMD_Mode.Quiet.EDC = o_buffer[32 + i];
					break;
				case 4:
					clevo_AMD_Mode.Thermal_1.PPT = o_buffer[i];
					clevo_AMD_Mode.Thermal_1.TDC = o_buffer[16 + i];
					clevo_AMD_Mode.Thermal_1.EDC = o_buffer[32 + i];
					break;
				case 5:
					clevo_AMD_Mode.TotalPower_1.PPT = o_buffer[i];
					clevo_AMD_Mode.TotalPower_1.TDC = o_buffer[16 + i];
					clevo_AMD_Mode.TotalPower_1.EDC = o_buffer[32 + i];
					break;
				case 6:
					clevo_AMD_Mode.DC.PPT = o_buffer[i];
					clevo_AMD_Mode.DC.TDC = o_buffer[16 + i];
					clevo_AMD_Mode.DC.EDC = o_buffer[32 + i];
					break;
				case 7:
					clevo_AMD_Mode.DC1.PPT = o_buffer[i];
					clevo_AMD_Mode.DC1.TDC = o_buffer[16 + i];
					clevo_AMD_Mode.DC1.EDC = o_buffer[32 + i];
					break;
				}
			}
		}

		public void GetAMDManualModeCommand(ref string command)
		{
			if (GetAMDManualMode() != 0)
			{
				if (Frequency_From_BIOS > ccx.TurboFrequency || Frequency_From_BIOS < 600)
				{
					command += " -f 3600";
				}
				else
				{
					command = command + " -f " + Frequency_From_BIOS;
				}
				if (Voltage_From_BIOS < 0.975f || Voltage_From_BIOS > 1.55f)
				{
					command += " -v 1.15";
				}
				else
				{
					command = command + " -v " + Voltage_From_BIOS;
				}
			}
		}

		public int GetAMDManualMode()
		{
			byte[] array = new byte[256];
			array[0] = 7;
			array[1] = 0;
			byte[] o_buffer = new byte[256];
			Global.dchu.SetWMIPackageEx(4, array, ref o_buffer);
			Mode_From_BIOS = o_buffer[2];
			Frequency_From_BIOS = AMDConverTable(AMDConvert.IndexToFrequency, o_buffer[3]);
			Voltage_From_BIOS = (float)AMDConverTable(AMDConvert.IndexToVoltage, o_buffer[4]) / 1000f;
			return Mode_From_BIOS;
		}

		public void AMDManualModeLoadDefault()
		{
			byte[] array = new byte[256];
			array[0] = 7;
			array[1] = 1;
			array[2] = Convert.ToByte(0);
			int value = AMDConverTable(AMDConvert.FrequencyToIndex, 3600);
			array[3] = Convert.ToByte(value);
			value = AMDConverTable(AMDConvert.VoltageToIndex, 1150);
			array[4] = Convert.ToByte(value);
			byte[] o_buffer = new byte[256];
			Global.dchu.SetWMIPackageEx(4, array, ref o_buffer);
		}

		private int AMDConverTable(AMDConvert action, int input)
		{
			int num = 0;
			switch (action)
			{
			case AMDConvert.FrequencyToIndex:
				num = ((input % 300 != 0) ? ((input - 600) / 300 + 2) : ((input - 600) / 300 + 1));
				break;
			case AMDConvert.IndexToFrequency:
				num = 300 * (input - 1) + 600;
				if (num > ccx.TurboFrequency)
				{
					num = ccx.TurboFrequency;
				}
				break;
			case AMDConvert.VoltageToIndex:
				num = (input - 975) / 25 + 1;
				break;
			case AMDConvert.IndexToVoltage:
				num = 25 * (input - 1) + 975;
				break;
			default:
				DebugLog.WriteDbgLog2Outlog("FnKey, AMDConverTable, error action=" + action);
				break;
			}
			return num;
		}

		public void XTUTimerTick2_0()
		{
			int powerMode = GetPowerMode();
			bool supportCPUOC_WMI122Bit = Global.features.SupportCPUOC_WMI122Bit23;
			DebugLog.WriteDbgLog2Outlog("FnKey, XTUTimerTick2_0(), powerMode=" + powerMode + ", OC_Enable=" + supportCPUOC_WMI122Bit);
			if (!supportCPUOC_WMI122Bit)
			{
				Global.features.KillApp("CPUOC2.0");
			}
			CheckCPUOCDefault();
			SetXTU2_0();
			SetCPU_OC_Initial_Flag(1);
		}

		public void XTUTimerTick1_0()
		{
			if (!Global.features.SupportCPUOC_WMI122Bit23)
			{
				KillApp("CPUOC2.0");
				GetWMI18Package();
				if (Global.features.CPUCore1WithDefaultValue)
				{
					CheckAndExecuteCPUOC_Background();
					DebugLog.WriteDbgLog2Inlog("cpuoc_bg_10a");
				}
			}
			else
			{
				CheckCPUOCDefault();
				SetXTU1_0();
				SetCPU_OC_Initial_Flag(1);
			}
		}

		public void CheckCPUOCDefault()
		{
			string text = Registry.LocalMachine.OpenSubKey("HARDWARE\\DESCRIPTION\\System\\CentralProcessor\\0\\").GetValue("ProcessorNameString").ToString();
			DebugLog.WriteDbgLog2Outlog("CheckCPUOCDefault, Current_CPU_NAME =" + text);
			byte[] array = new byte[256];
			array = Global.dchu.GetWMIPackage(17);
			int num = 0;
			for (int i = 0; i < 6; i++)
			{
				byte[] array2 = new byte[9];
				Array.Copy(array, 16 * (7 + i), array2, 0, 9);
				string value = array2.ToString();
				if (text.Contains(value))
				{
					num = array[16 * (7 + i) + 9];
				}
			}
			DebugLog.WriteDbgLog2Outlog("CheckCPUOCDefault, Ratio Offset =" + num);
			if (num != 0)
			{
				byte[] buffer = new byte[1] { (byte)num };
				Global.dchu.WriteAppSettings(6, 252, 1, buffer);
			}
		}

		public bool SetXTUService(int value)
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected Obj, but got Unknown
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Invalid comparison between Unknown and I4
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Invalid comparison between Unknown and I4
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Invalid comparison between Unknown and I4
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Invalid comparison between Unknown and I4
			int num = 0;
			if (ServiceController.GetServices().FirstOrDefault((ServiceController s) => s.ServiceName == "XTU3SERVICE") == null)
			{
				DebugLog.WriteDbgLog2Outlog("FnKey, SetXTUService(), XTU3SERVICE not found");
				return false;
			}
			ServiceController val = new ServiceController();
			val.ServiceName = "XTU3SERVICE";
			switch (value)
			{
			case 1:
			{
				bool flag2 = false;
				while (!flag2)
				{
					val.Refresh();
					if ((int)val.Status == 4)
					{
						flag2 = true;
						DebugLog.WriteDbgLog2Outlog("FnKey, XTU Service is RUNNING.");
						break;
					}
					if ((int)val.Status == 1)
					{
						if (num > 0)
						{
							DebugLog.WriteDbgLog2Outlog("FnKey, XTU Service Stopped.");
							return false;
						}
						try
						{
							DebugLog.WriteDbgLog2Outlog("XTU Service restart.");
							string text = Application.StartupPath + "\\xtu.bat";
							DebugLog.WriteDbgLog2Inlog("w_arg255^" + text);
							num++;
						}
						catch
						{
						}
					}
					Thread.Sleep(1000);
				}
				break;
			}
			case 0:
			{
				bool flag = false;
				while (!flag)
				{
					if ((int)val.Status == 1)
					{
						flag = true;
						DebugLog.WriteDbgLog2Outlog("FnKey, XTU Service is Stopped.");
						break;
					}
					if ((int)val.Status == 4)
					{
						val.Start();
					}
					Thread.Sleep(100);
				}
				break;
			}
			default:
				DebugLog.WriteDbgLog2Outlog("SetXTUService value Error, value=" + value);
				break;
			}
			return true;
		}

		public void SetCPU_OC_Initial_Flag(int value)
		{
			DebugLog.WriteDbgLog2Outlog("FnKey, SetCPU_OC_Initial_Flag = " + value);
			int page = 6;
			int offset = 255;
			byte[] bytes = BitConverter.GetBytes(value);
			int length = 1;
			Global.dchu.WriteAppSettings(page, offset, length, bytes);
		}

		public int SetXTU2_0()
		{
			int powerMode = GetPowerMode();
			bool supportCPUOC_WMI122Bit = Global.features.SupportCPUOC_WMI122Bit23;
			DebugLog.WriteDbgLog2Outlog("FnKey, SetXTU2_0(), powerMode=" + powerMode + ", OC_Enable=" + supportCPUOC_WMI122Bit);
			Global.BAT_PowerStatus.UpdatePowerInfo();
			if (Global.BAT_PowerStatus.PowerLineStatus == PowerLineStatus.Offline)
			{
				if (powerMode == 2)
				{
					DebugLog.WriteDbgLog2Inlog("cpuoc_bg_10a");
					DebugLog.WriteDbgLog2Outlog("Fnkey SetXTU2_0(), AC OUT, Load BIOS Default.");
				}
				else
				{
					DebugLog.WriteDbgLog2Inlog("cpuoc_bg_10c");
					DebugLog.WriteDbgLog2Outlog("Fnkey SetXTU2_0(), AC OUT, Set Default Ratio VR.");
				}
				return 0;
			}
			DebugLog.WriteDbgLog2Outlog("Fnkey SetXTU2_0(), AC IN");
			if (Global.features.LoadDefault && GetIsSavedFlag() == 0)
			{
				if (powerMode == 2)
				{
					DebugLog.WriteDbgLog2Inlog("cpuoc_bg_10a");
					DebugLog.WriteDbgLog2Outlog("Fnkey SetXTU2_0(), WMI 70, bit 12 == 1, Load BIOS Default.");
				}
				else
				{
					DebugLog.WriteDbgLog2Inlog("cpuoc_bg_10c");
					DebugLog.WriteDbgLog2Outlog("Fnkey SetXTU2_0(), WMI 70, bit 12 == 1, Set Default Ratio VR.");
				}
				return 0;
			}
			if (powerMode == 2)
			{
				if (supportCPUOC_WMI122Bit && GetIsSavedFlag() == 1)
				{
					DebugLog.WriteDbgLog2Inlog("cpuoc_bg_108");
					DebugLog.WriteDbgLog2Outlog("Fnkey SetXTU2_0(), Set Current OC Value.");
				}
				else
				{
					DebugLog.WriteDbgLog2Inlog("cpuoc_bg_10a");
					DebugLog.WriteDbgLog2Outlog("Fnkey SetXTU2_0(), Set default OC Value.");
				}
			}
			else
			{
				DebugLog.WriteDbgLog2Inlog("cpuoc_bg_10c");
				DebugLog.WriteDbgLog2Outlog("Fnkey SetXTU2_0(), Set Default Ratio VR.");
			}
			return 1;
		}

		public int SetXTU1_0()
		{
			Global.BAT_PowerStatus.UpdatePowerInfo();
			if (Global.BAT_PowerStatus.PowerLineStatus == PowerLineStatus.Offline)
			{
				DebugLog.WriteDbgLog2Inlog("cpuoc_bg_10a");
				DebugLog.WriteDbgLog2Outlog("Fnkey SetXTU, AC OUT, Load BIOS Default.");
				return 0;
			}
			DebugLog.WriteDbgLog2Outlog("Fnkey SetXTU, AC IN");
			if (Global.features.LoadDefault && GetIsSavedFlag() == 0)
			{
				DebugLog.WriteDbgLog2Inlog("cpuoc_bg_10a");
				DebugLog.WriteDbgLog2Outlog("Fnkey SetXTU, WMI 70, bit 12 == 1, Load BIOS Default.");
				return 0;
			}
			if (GetPowerMode() != 2)
			{
				DebugLog.WriteDbgLog2Outlog("Fnkey SetXTU, Power Mode = " + GetPowerMode());
				DebugLog.WriteDbgLog2Inlog("cpuoc_bg_107");
				return 0;
			}
			DebugLog.WriteDbgLog2Outlog("Fnkey SetXTU, Power Mode = Performance, Start SetXTU.");
			byte[] array = new byte[4];
			DCHU.ReadAppSettings(6, 32, 1, ref array[0]);
			int num = BitConverter.ToInt32(array, 0);
			DebugLog.WriteDbgLog2Outlog("Fnkey SetXTU, IsSaved_value=" + num);
			if (num == 1)
			{
				DebugLog.WriteDbgLog2Inlog("cpuoc_bg_108");
				DebugLog.WriteDbgLog2Outlog("Fnkey SetXTU, SetXTU From FnKey, isSaved == true.");
				return 1;
			}
			byte[] array2 = new byte[4];
			DCHU.ReadAppSettings(6, 252, 1, ref array2[0]);
			int num2 = BitConverter.ToInt32(array2, 0);
			DebugLog.WriteDbgLog2Outlog("Fnkey SetXTU, CPU_Ratio_Offset=" + num2);
			if (num2 != 0)
			{
				DebugLog.WriteDbgLog2Inlog("cpuoc_bg_10b");
				DebugLog.WriteDbgLog2Outlog("Fnkey SetXTU, SetXTU From FnKey with CPU Ratio Default Offset.");
			}
			else
			{
				DebugLog.WriteDbgLog2Inlog("cpuoc_bg_107");
				DebugLog.WriteDbgLog2Outlog("Fnkey SetXTU, SetXTU From FnKey, isSaved == false.");
			}
			return 0;
		}

		public int GetXTUBusy()
		{
			int page = 6;
			int offset = 251;
			int length = 1;
			try
			{
				return Global.dchu.ReadAppSettings(page, offset, length)[0];
			}
			catch
			{
				return 0;
			}
		}

		public void SetXTUBusy(int value)
		{
			int page = 6;
			int offset = 251;
			byte[] bytes = BitConverter.GetBytes(value);
			int length = 1;
			Global.dchu.WriteAppSettings(page, offset, length, bytes);
			DebugLog.WriteDbgLog2Outlog("Set XTU Busy, value=" + value);
		}

		public void CheckAndExecuteCPUOC_Background()
		{
			if (!IsCPUOC_BackgroundExistOrNot())
			{
				string text = Application.StartupPath + "\\CPUOC\\CC30_BG.exe";
				DebugLog.WriteDbgLog2Inlog("w_arg254^" + text);
				Thread.Sleep(2000);
			}
		}

		public bool IsCPUOC_BackgroundExistOrNot()
		{
			Process[] processes = Process.GetProcesses();
			for (int i = 0; i < processes.Length; i++)
			{
				if (processes[i].ProcessName.ToString().Equals("CC30_BG"))
				{
					return true;
				}
			}
			return false;
		}

		public static void SetIsSavedFlag(int v)
		{
			byte[] bytes = BitConverter.GetBytes(v);
			DCHU.WriteAppSettings(6, 32, 1, ref bytes[0]);
		}

		public static int GetIsSavedFlag()
		{
			byte[] array = new byte[4];
			DCHU.ReadAppSettings(6, 32, 1, ref array[0]);
			return BitConverter.ToInt32(array, 0);
		}

		public void KillAllApps()
		{
			string text = "";
			Process[] processes = Process.GetProcesses();
			foreach (Process process in processes)
			{
				if (process.ProcessName.ToString().Equals("ControlCenter30") || process.ProcessName.ToString().Equals("LedKeyboardSetting") || process.ProcessName.ToString().Equals("CPUOC2.0") || process.ProcessName.ToString().Equals("CC") || process.ProcessName.ToString().Equals("GPUOverclocking") || process.ProcessName.ToString().Equals("FanSpeedSetting") || process.ProcessName.ToString().Equals("FA30") || process.ProcessName.ToString().Equals("DesktopBridge_EnergySave") || process.ProcessName.ToString().Equals("BatteryPackUtility"))
				{
					text = "/PID " + process.Id;
					DebugLog.WriteDbgLog2Inlog("w_arg254^C:\\Windows\\System32\\taskkill.exe " + text);
				}
			}
		}

		public void KillApp(string name)
		{
			string text = "";
			Process[] processes = Process.GetProcesses();
			foreach (Process process in processes)
			{
				if (process.ProcessName.ToString().Equals(name))
				{
					text = "/PID " + process.Id;
					DebugLog.WriteDbgLog2Inlog("w_arg254^C:\\Windows\\System32\\taskkill.exe " + text);
				}
			}
		}

		public void InstallAMDDriver()
		{
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Invalid comparison between Unknown and I4
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			ServiceController[] devices = ServiceController.GetDevices();
			bool flag = false;
			ServiceController[] array = devices;
			foreach (ServiceController val in array)
			{
				if (val.ServiceName.ToLower().Contains("amdryzenmasterdriverv17") && (int)val.Status == 4)
				{
					flag = true;
					DebugLog.WriteDbgLog2Outlog("FnKey, AMD Service AMDRyzenMasterDriverV17 exist. status=" + ((object)val.Status/*cast due to constrained. prefix*/).ToString());
					break;
				}
			}
			if (!flag && AMD_CPU)
			{
				DebugLog.WriteDbgLog2Inlog("w_arg254^cmd /c start /min xcopy \"" + Application.StartupPath + "\\AMD\\*.*\" \"C:\\Windows\\System32\\AMD\\\" /S /Y");
				Thread.Sleep(300);
				DebugLog.WriteDbgLog2Inlog("w_arg254^cmd /c start /min sc stop AMDRyzenMasterDriverV14");
				Thread.Sleep(300);
				DebugLog.WriteDbgLog2Inlog("w_arg254^cmd /c start /min sc delete AMDRyzenMasterDriverV14");
				Thread.Sleep(300);
				DebugLog.WriteDbgLog2Inlog("w_arg254^cmd /c start /min sc stop AMDRyzenMasterDriverV16");
				Thread.Sleep(300);
				DebugLog.WriteDbgLog2Inlog("w_arg254^cmd /c start /min sc delete AMDRyzenMasterDriverV16");
				Thread.Sleep(300);
				DebugLog.WriteDbgLog2Inlog("w_arg254^cmd /c start /min sc stop AMDRyzenMasterDriverV17");
				Thread.Sleep(300);
				DebugLog.WriteDbgLog2Inlog("w_arg254^cmd /c start /min sc delete AMDRyzenMasterDriverV17");
				Thread.Sleep(300);
				DebugLog.WriteDbgLog2Outlog("FnKey, installing AMD Ryzen Master Driver 1.7.0.0 start");
				DebugLog.WriteDbgLog2Inlog("w_arg254^cmd /c start /min sc create AMDRyzenMasterDriverV17 binPath=C:\\Windows\\System32\\AMD\\bin\\AMDRyzenMasterDriver.sys type= kernel start= auto");
				Thread.Sleep(300);
				DebugLog.WriteDbgLog2Inlog("w_arg254^cmd /c start /min sc start AMDRyzenMasterDriverV17");
				DebugLog.WriteDbgLog2Outlog("FnKey, installing AMD Ryzen Master Driver 1.7.0.0 done");
				Thread.Sleep(300);
			}
		}

		public bool IsCLV0002_LatestVersion(string latestVersion)
		{
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Expected Obj, but got Unknown
			ManagementObjectCollection val = new ManagementObjectSearcher("Select * from Win32_PnPSignedDriver").Get();
			_ = new int[4];
			ManagementObjectEnumerator enumerator = val.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					ManagementObject val2 = (ManagementObject)enumerator.Current;
					if (((ManagementBaseObject)val2)["DeviceName"] == null || ((ManagementBaseObject)val2)["Manufacturer"] == null || ((ManagementBaseObject)val2)["DriverVersion"] == null)
					{
						continue;
					}
					string log = string.Format("FnKey, Device='{0}',Manufacturer='{1}',DriverVersion='{2}' ", ((ManagementBaseObject)val2)["DeviceName"], ((ManagementBaseObject)val2)["Manufacturer"], ((ManagementBaseObject)val2)["DriverVersion"]);
					if (((ManagementBaseObject)val2)["Manufacturer"].ToString().ToLower().Contains("clv") && ((ManagementBaseObject)val2)["DeviceName"].ToString().ToLower().Contains("acpi bridge1"))
					{
						DebugLog.WriteDbgLog2Outlog(log);
						string? version = ((ManagementBaseObject)val2)["DriverVersion"].ToString();
						Version version2 = new Version(latestVersion);
						if (new Version(version) < version2)
						{
							return false;
						}
						break;
					}
				}
			}
			finally
			{
				((IDisposable)enumerator)?.Dispose();
			}
			return true;
		}

		public void ExecuteUpdateCLV0002()
		{
			DebugLog.WriteDbgLog2Inlog("w_arg254^cmd /c start /min xcopy \"" + Application.StartupPath + "\\DCHU\\*.*\" \"C:\\Windows\\System32\\DCHU\\\" /S /Y");
			Thread.Sleep(1000);
			DebugLog.WriteDbgLog2Inlog("w_arg254^cmd /c start /min pnputil /add-driver \"C:\\Windows\\System32\\DCHU\\ACPI0002.inf\" /install");
		}

		public bool IsLaunchFnKeyNeedToUpdate()
		{
			if (!File.Exists("C:\\Program Files (x86)\\ControlCenter\\DCHU\\LaunchFnkey.exe"))
			{
				return false;
			}
			FileVersionInfo versionInfo = FileVersionInfo.GetVersionInfo(Application.StartupPath + "\\DCHU\\LaunchFnkey.exe");
			Version version = new Version(versionInfo.FileMajorPart, versionInfo.FileMinorPart, versionInfo.FileBuildPart, versionInfo.FilePrivatePart);
			FileVersionInfo versionInfo2 = FileVersionInfo.GetVersionInfo("C:\\Program Files (x86)\\ControlCenter\\DCHU\\LaunchFnkey.exe");
			Version version2 = new Version(versionInfo2.FileMajorPart, versionInfo2.FileMinorPart, versionInfo2.FileBuildPart, versionInfo2.FilePrivatePart);
			DebugLog.WriteDbgLog2Outlog("LaunchFnKey latest version: " + version.Major + "." + version.Minor + "." + version.Build + "." + version.Revision + ", installed version: " + version2.Major + "." + version2.Minor + "." + version2.Build + "." + version2.Revision);
			if (version2 < version)
			{
				return true;
			}
			return false;
		}

		public void CopyLaunchFnKey()
		{
			DebugLog.WriteDbgLog2Inlog("w_arg254^cmd /c start /min xcopy \"" + Application.StartupPath + "\\DCHU\\LaunchFnkey.exe\" \"C:\\Program Files (x86)\\ControlCenter\\DCHU\\\" /S /Y");
			Thread.Sleep(1000);
		}

		public bool IsProcessExist(string processName)
		{
			Process[] processes = Process.GetProcesses();
			for (int i = 0; i < processes.Length; i++)
			{
				if (processes[i].ProcessName.ToString().Equals(processName))
				{
					return true;
				}
			}
			return false;
		}

		public bool Check_Arg001_byDCHUServiceSend()
		{
			int page = 1;
			int offset = 12;
			if (Global.dchu.ReadAppSettings(page, offset, 1)[0] == 1)
			{
				Arg001ByDCHUServiceSend = true;
				DebugLog.WriteDbgLog2Outlog("Arg001Event by DCHUService Send");
			}
			else
			{
				new Arg001Event();
				Arg001ByDCHUServiceSend = false;
				DebugLog.WriteDbgLog2Outlog("Arg001Event by FnKey Send");
			}
			return Arg001ByDCHUServiceSend;
		}

		public void SetBrightnessFromWMI17(int Event)
		{
			LCDBrightness lCDBrightness = new LCDBrightness();
			int num = 0;
			byte[] array = new byte[256];
			array = Global.dchu.GetWMIPackage(17);
			switch (Event)
			{
			case 78:
				num = array[210];
				break;
			case 79:
				num = array[211];
				if (num == 0)
				{
					num = 10;
				}
				break;
			case 48:
				num = array[212];
				if (num == 0)
				{
					num = 20;
				}
				break;
			case 49:
				num = array[213];
				if (num == 0)
				{
					num = 30;
				}
				break;
			case 50:
				num = array[214];
				if (num == 0)
				{
					num = 40;
				}
				break;
			case 51:
				num = array[215];
				if (num == 0)
				{
					num = 50;
				}
				break;
			case 52:
				num = array[216];
				if (num == 0)
				{
					num = 60;
				}
				break;
			case 53:
				num = array[217];
				if (num == 0)
				{
					num = 70;
				}
				break;
			case 54:
				num = array[218];
				if (num == 0)
				{
					num = 80;
				}
				break;
			case 55:
				num = array[219];
				if (num == 0)
				{
					num = 90;
				}
				break;
			case 56:
				num = array[220];
				if (num == 0)
				{
					num = 100;
				}
				break;
			default:
				DebugLog.WriteDbgLog2Outlog("SetBrightnessFromWMI17, Unknown Event:" + Event);
				break;
			}
			lCDBrightness.SetBrightness(num);
			DebugLog.WriteDbgLog2Outlog("SetBrightnessFromWMI17, Event: " + Event + ", brightness: " + num);
		}

		public bool IsMonitorMultipleRefreshRate()
		{
			List<int> list = new List<int>();
			IEnumerator<DisplaySettings> modesEnumerator = DisplayManager.GetModesEnumerator();
			while (modesEnumerator.MoveNext())
			{
				int freq = modesEnumerator.Current.Frequency;
				if (!list.Exists((int t) => t == freq) || list.Count == 0)
				{
					list.Add(freq);
				}
			}
			if (list.Count > 1)
			{
				return true;
			}
			return false;
		}

		public void SetPanelRefreshRate()
		{
			int powerMode = GetPowerMode();
			if (!Global.features.SupportMonitorLowRefreshRate || !Global.features.IsLowRefreshRateChecked || Global.fnKeyStatus != Global.FnKeyStatus.Ready)
			{
				return;
			}
			switch (powerMode)
			{
			case 3:
				if (Global.BAT_PowerStatus.OLD_PowerLineStatus == PowerLineStatus.Offline)
				{
					Global.features.SetHighSavedRefreshRate();
				}
				else
				{
					Global.features.SetHighSavedRefreshRate();
				}
				break;
			case 2:
				if (Global.BAT_PowerStatus.OLD_PowerLineStatus == PowerLineStatus.Offline)
				{
					Global.features.SetHighSavedRefreshRate();
				}
				else
				{
					Global.features.SetHighSavedRefreshRate();
				}
				break;
			case 1:
				if (Global.BAT_PowerStatus.OLD_PowerLineStatus == PowerLineStatus.Offline)
				{
					Global.features.SetLowRefreshRate();
				}
				else if (Global.features.CustomerID == 5 && Global.features.ClevoID == 20705)
				{
					Global.features.SetLowRefreshRate();
				}
				else
				{
					Global.features.SetHighSavedRefreshRate();
				}
				break;
			case 0:
				if (Global.BAT_PowerStatus.OLD_PowerLineStatus == PowerLineStatus.Offline)
				{
					if (Global.features.CustomerID == 5 && Global.features.ClevoID == 20705)
					{
						Global.features.SetLowRefreshRate();
					}
					else
					{
						Global.features.SetHighSavedRefreshRate();
					}
				}
				else if (Global.features.CustomerID == 5 && Global.features.ClevoID == 20705)
				{
					Global.features.SetLowRefreshRate();
				}
				else
				{
					Global.features.SetHighSavedRefreshRate();
				}
				break;
			default:
				DebugLog.WriteDbgLog2Outlog("SetPanelRefreshRate Error, mode = " + powerMode + ", SupportMonitorLowRefreshRate =" + SupportMonitorLowRefreshRate + ", IsLowRefreshRateChecked = " + IsLowRefreshRateChecked + ", fnKeyStatus = " + Global.fnKeyStatus.ToString() + ", PowerStatus = " + Global.BAT_PowerStatus.OLD_PowerLineStatus);
				break;
			}
		}

		public void SetHighSavedRefreshRate()
		{
			DisplaySettings currentSettings = DisplayManager.GetCurrentSettings();
			IEnumerator<DisplaySettings> modesEnumerator = DisplayManager.GetModesEnumerator();
			int num = 0;
			num = 0;
			while (modesEnumerator.MoveNext())
			{
				int frequency = modesEnumerator.Current.Frequency;
				if (num < frequency)
				{
					num = frequency;
				}
			}
			if (currentSettings.Frequency != num)
			{
				currentSettings.Frequency = num;
				DisplayManager.SetDisplaySettings(currentSettings);
				DebugLog.WriteDbgLog2Outlog("Set HighSaved Refresh Rate");
			}
		}

		public void SetLowRefreshRate()
		{
			DisplaySettings currentSettings = DisplayManager.GetCurrentSettings();
			IEnumerator<DisplaySettings> modesEnumerator = DisplayManager.GetModesEnumerator();
			int num = 99999;
			while (modesEnumerator.MoveNext())
			{
				int frequency = modesEnumerator.Current.Frequency;
				if (num > frequency)
				{
					num = frequency;
				}
			}
			if (currentSettings.Frequency != num)
			{
				currentSettings.Frequency = num;
				DisplayManager.SetDisplaySettings(currentSettings);
				DebugLog.WriteDbgLog2Outlog("Set Low Refresh Rate");
			}
		}

		public void WriteSupportLowRefreshRateFlag(int value)
		{
			byte[] buffer = new byte[1] { (byte)value };
			Global.dchu.WriteAppSettings(1, 27, 1, buffer);
		}

		public bool ReadMonitorLowRefreshRateFlag()
		{
			_ = new byte[1];
			if (Global.dchu.ReadAppSettings(1, 27, 1)[0] == 1)
			{
				return true;
			}
			return false;
		}

		public void WriteLowRefreshRateCheckedFlag(int value)
		{
			byte[] buffer = new byte[1] { (byte)value };
			Global.dchu.WriteAppSettings(1, 28, 1, buffer);
		}

		public bool ReadLowRefreshRateCheckedFlag()
		{
			_ = new byte[1];
			if (Global.dchu.ReadAppSettings(1, 28, 1)[0] == 1)
			{
				return true;
			}
			return false;
		}
	}
	public class Form1 : Form
	{
		[StructLayout(LayoutKind.Sequential, Pack = 4)]
		internal struct POWERBROADCAST_SETTING
		{
			public Guid PowerSetting;

			public uint DataLength;

			public byte Data;
		}

		public class CustomEventArgs : EventArgs
		{
			private string message;

			public string Message
			{
				get
				{
					return message;
				}
				set
				{
					message = value;
				}
			}

			public CustomEventArgs(string s)
			{
				message = s;
			}
		}

		private IntPtr hMonitorOn;

		private const int DEVICE_NOTIFY_WINDOW_HANDLE = 0;

		private static Guid GUID_MONITOR_POWER_ON = new Guid(41095189, 17680, 17702, 153, 230, 229, 161, 126, 189, 26, 234);

		private bool firstRegisterForPowerNotifications = true;

		private OsdForm osd = new OsdForm();

		private AirplaneMode airplane;

		private EventLog inlog;

		private EventLog outlog;

		private int Mode;

		private int NextMode = 1;

		private bool IgnoreDCHUEvent;

		private bool After_RestartResume;

		private bool After_Resume;

		public Timer ResumeDelayTimer = new Timer();

		public Timer IgnoreEventTimer = new Timer();

		public Timer UpdateStatusTimer = new Timer();

		public Timer NHxxAC_AF_DelayTimer = new Timer();

		public static int nLastEvent = 0;

		public static bool bIsRyzenMasterStart = false;

		public static bool bIsGPUTurboOn = false;

		public static Guid guidBalance = new Guid("381b4222-f694-41f0-9685-ff5bb260df2e");

		public static Guid guidPowerSaver = new Guid("a1841308-3541-4fab-bc81-f71556f20b4a");

		public static Guid guidHighPerformance = new Guid("8c5e7fda-e8bf-4a96-9a85-a6e23a8c635c");

		public Icon LastIcon;

		private IContainer components;

		private ContextMenuStrip ComboKeysMenu;

		private ToolStripMenuItem oSDToolStripMenuItem1;

		private NotifyIcon notifyIcon1;

		private ToolStripSeparator toolStripSeparator1;

		private ToolStripMenuItem toolStripMenuItem_language;

		private ToolStripMenuItem en_us;

		private ToolStripMenuItem en_gb;

		private ToolStripMenuItem zh_tw;

		private ToolStripMenuItem zh_cn;

		private ToolStripMenuItem fr_fr;

		private ToolStripMenuItem fr_ca;

		private ToolStripMenuItem de;

		private ToolStripMenuItem it;

		private ToolStripMenuItem ja;

		private ToolStripMenuItem pt_pt;

		private ToolStripMenuItem pt_br;

		private ToolStripMenuItem es;

		private ToolStripMenuItem ko;

		private ToolStripMenuItem tr_tr;

		private ToolStripMenuItem th_th;

		private ToolStripMenuItem ru_ru;

		private ToolStripMenuItem vi_vn;

		private ToolStripMenuItem toolStripMenuItem_quiet;

		private ToolStripMenuItem toolStripMenuItem_pwrsaving;

		private ToolStripMenuItem toolStripMenuItem_performance;

		private ToolStripMenuItem toolStripMenuItem_entertainment;

		private ToolStripSeparator toolStripSeparator2;

		private ToolStripMenuItem toolStripMenuItem1;

		private ToolStripSeparator toolStripSeparator3;

		private Timer XTU_timer;

		private Timer DoResume;

		private ToolStripMenuItem toolStripMenuGPUSwitch;

		private ToolStripMenuItem mSHybridToolStripMenuItem;

		private ToolStripSeparator toolStripSeparator4;

		private ToolStripMenuItem discreteToolStripMenuItem;

		private ToolStripMenuItem ja_ep;

		private ToolStripMenuItem batterySaveToolStripMenuItem;

		private ToolStripMenuItem enableToolStripMenuItem;

		private ToolStripMenuItem disableToolStripMenuItem;

		public static event EventHandler<CustomEventArgs> RaiseCustomEvent;

		internal void RegisterForPowerNotifications(IntPtr hwnd)
		{
			hMonitorOn = RegisterPowerSettingNotification(hwnd, ref GUID_MONITOR_POWER_ON, 0);
		}

		[DllImport("User32", CallingConvention = CallingConvention.StdCall, SetLastError = true)]
		private static extern IntPtr RegisterPowerSettingNotification(IntPtr hRecipient, ref Guid PowerSettingGuid, int Flags);

		[DllImport("user32.dll", SetLastError = true)]
		private static extern IntPtr FindWindow(string lpClassName, string lpWindowName);

		[DllImport("user32.dll")]
		private static extern IntPtr GetOpenClipboardWindow();

		[DllImport("user32.dll")]
		private static extern int GetWindowText(int hwnd, StringBuilder text, int count);

		public virtual void OnRaiseCustomEvent(CustomEventArgs e)
		{
			RaiseCustomEvent?.Invoke(this, e);
		}

		public Form1()
		{
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Expected Obj, but got Unknown
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Expected Obj, but got Unknown
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Expected Obj, but got Unknown
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Expected Obj, but got Unknown
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Expected Obj, but got Unknown
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Expected Obj, but got Unknown
			InitializeComponent();
			outlog = new EventLog();
			try
			{
				outlog.Source = "PowerBIOSServer_Out";
				outlog.Log = "OutLog";
				outlog.EntryWritten += outlog_EntryWritten;
				outlog.EnableRaisingEvents = true;
			}
			catch (Exception ex)
			{
				outlog.WriteEntry(ex.Message);
			}
		}

		private void Form1_Load(object sender, EventArgs e)
		{
			//IL_02f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0303: Expected Obj, but got Unknown
			//IL_0310: Unknown result type (might be due to invalid IL or missing references)
			//IL_031a: Expected Obj, but got Unknown
			//IL_031f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0325: Invalid comparison between Unknown and I4
			//IL_0397: Unknown result type (might be due to invalid IL or missing references)
			IntPtr zero = IntPtr.Zero;
			do
			{
				Console.WriteLine("Desktop not ready");
				zero = FindWindow("Shell_TrayWnd", null);
				Thread.Sleep(100);
			}
			while (zero == IntPtr.Zero);
			string oEM_ini_Data = Global.features.GetOEM_ini_Data("info", "version");
			if (oEM_ini_Data != null)
			{
				notifyIcon1.Text = oEM_ini_Data;
			}
			byte[] array = new byte[4];
			Global.features.ClevoID = CallingVariations.GetProductID_PCI();
			DebugLog.WriteDbgLog2Outlog("ClevoID: " + Global.features.ClevoID.ToString("x"));
			byte[] bytes = BitConverter.GetBytes(Global.features.ClevoID);
			byte b = bytes[0];
			bytes[0] = bytes[1];
			bytes[1] = b;
			Global.dchu.WriteAppSettings(0, 0, 2, bytes);
			Global.features.AMD_CPU_Check();
			Version version = Assembly.GetExecutingAssembly().GetName().Version;
			array = Global.dchu.ReadAppSettings(0, 8, 4);
			Global.features.DoWMIFlag(70, Global.dchu.GetWMI(70));
			if (array[0] != version.Major || array[1] != version.Minor || array[2] != version.Build || array[3] != version.Revision || Global.features.LoadDefault)
			{
				CallingVariations.Set_ASPM(2);
				DebugLog.WriteDbgLog2Inlog("restore PCI-E ASPM Setting");
				if ((array[0] == 0 && array[1] == 0 && array[2] == 0 && array[3] == 0) || Global.RW_REG.IsFirstRun.Equals(0) || Global.features.LoadDefault)
				{
					OnFirstRun();
					Global.KB.FirstRun();
				}
				Global.RW_REG.IsFirstRun = 1;
				Global.gpu.FirstRun = true;
			}
			DebugLog.WriteDbgLog2Outlog("Fnkey Version: " + Assembly.GetExecutingAssembly().GetName().Version.ToString());
			array = new byte[4]
			{
				(byte)Assembly.GetExecutingAssembly().GetName().Version.Major,
				(byte)Assembly.GetExecutingAssembly().GetName().Version.Minor,
				(byte)Assembly.GetExecutingAssembly().GetName().Version.Build,
				(byte)Assembly.GetExecutingAssembly().GetName().Version.Revision
			};
			Global.dchu.WriteAppSettings(0, 8, 4, array);
			ResumeDelayTimer.Interval = 4000;
			ResumeDelayTimer.Tick += ResumeDelayTimer_Tick;
			IgnoreEventTimer.Interval = 2000;
			IgnoreEventTimer.Tick += IgnoreEventTimer_Tick;
			UpdateStatusTimer.Interval = 1000;
			UpdateStatusTimer.Tick += UpdateStatusTimer_Tick;
			NHxxAC_AF_DelayTimer.Interval = 5000;
			NHxxAC_AF_DelayTimer.Tick += NHxxAC_AF_DelayTimer_Tick;
			airplane = new AirplaneMode();
			((Control)this).Hide();
			OnStart();
			SystemEvents.SessionEnding += SystemEvents_SessionEnding;
			new battery();
			SystemEvents.PowerModeChanged += SystemEvents_PowerModeChanged;
			if ((int)SystemInformation.PowerStatus.PowerLineStatus == 1)
			{
				Global.BAT_PowerStatus.OLD_PowerLineStatus = PowerLineStatus.Online;
				if (Global.features.ClevoID == 20720 || Global.features.ClevoID == 20724)
				{
					Global.gpu.Load_GPU_forFn_3(3);
					bIsGPUTurboOn = true;
					DebugLog.WriteDbgLog2Outlog("GPU Turbo on");
					Thread.Sleep(1000);
					Global.features.RestoreAMD_PowerConsumption();
					DebugLog.WriteDbgLog2Outlog("RestoreAMD_PowerConsumption");
				}
			}
			else if ((int)SystemInformation.PowerStatus.PowerLineStatus == 0)
			{
				Global.BAT_PowerStatus.OLD_PowerLineStatus = PowerLineStatus.Offline;
				if (Global.features.ClevoID == 20720 || Global.features.ClevoID == 20724)
				{
					Global.gpu.GPU_Turbo_off();
					bIsGPUTurboOn = false;
					DebugLog.WriteDbgLog2Outlog("GPU Turbo off");
					Thread.Sleep(1000);
					Global.features.RestoreAMD_PowerConsumption();
					DebugLog.WriteDbgLog2Outlog("RestoreAMD_PowerConsumption");
				}
			}
			if (Global.features.ClevoID == 16577 && Global.features.CustomerID == 7)
			{
				DebugLog.WriteDbgLog2Outlog("FnKey, List All Power Scheme");
				List<Guid> list = CallingVariations.ListAllPowerScheme();
				list.Add(guidBalance);
				list.Add(guidPowerSaver);
				list.Add(guidHighPerformance);
				DebugLog.WriteDbgLog2Outlog("FnKey, AllPowerScheme Count=" + list.Count);
				foreach (Guid item in list)
				{
					CallingVariations.SetCriticalBatteryActionWithGuid(3, item);
					Guid guid = item;
					DebugLog.WriteDbgLog2Outlog("FnKey, Set Critical Battery Action With Guid=" + guid);
				}
			}
			if (Global.features.IsLaunchFnKeyNeedToUpdate())
			{
				Global.features.CopyLaunchFnKey();
				DebugLog.WriteDbgLog2Outlog("FnKey, Copy LaunchFnKey.exe Done");
			}
		}

		private void NHxxAC_AF_DelayTimer_Tick(object sender, EventArgs e)
		{
			NHxxAC_AF_DelayTimer.Stop();
			if (Global.features.IsPCCExist())
			{
				NHxxAC_AF_DelayTimer.Start();
				return;
			}
			switch (nLastEvent)
			{
			case 65:
				NHxxACAF_EC_PROC_HOT_65();
				break;
			case 66:
				NHxxACAF_TotalPower_Release_66();
				break;
			case 67:
				NHxxACAF_Thermal_Event_Release_Release_67();
				break;
			case 68:
				NHxxACAF_Thermal_Limit_68();
				break;
			default:
				DebugLog.WriteDbgLog2Outlog("NHxxAC_AF_DelayTimer Error, nLastEvent=" + nLastEvent);
				Global.features.RestoreAMD_PowerConsumption();
				break;
			}
		}

		private void SystemEvents_PowerModeChanged(object sender, PowerModeChangedEventArgs e)
		{
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Invalid comparison between Unknown and I4
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Expected Obj, but got Unknown
			if (Global.features.ClevoID == 20720 || Global.features.ClevoID == 20724 || (int)e.Mode != 2 || Global.fnKeyStatus != Global.FnKeyStatus.Ready)
			{
				return;
			}
			((Control)this).Invoke((Delegate)(MethodInvoker)(() =>
			{
				Global.BAT_PowerStatus.UpdatePowerInfo();
				if (Global.features.DCMode_PowerMode != 0)
				{
					if (Global.BAT_PowerStatus.PowerLineStatus == PowerLineStatus.Online && Global.BAT_PowerStatus.OLD_PowerLineStatus != PowerLineStatus.Online)
					{
						Global.BAT_PowerStatus.OLD_PowerLineStatus = PowerLineStatus.Online;
						DebugLog.WriteDbgLog2Outlog("Event AC In");
						ChangePowerMode((CleDef.ModeType)Global.features.ACMode_PowerMode);
					}
					else if (Global.BAT_PowerStatus.PowerLineStatus == PowerLineStatus.Offline && Global.BAT_PowerStatus.OLD_PowerLineStatus != PowerLineStatus.Offline)
					{
						Global.BAT_PowerStatus.OLD_PowerLineStatus = PowerLineStatus.Offline;
						DebugLog.WriteDbgLog2Outlog("Event ac out_support DC PowerMode");
						if (Global.features.ClevoID == 16577 && Global.features.CustomerID == 7)
						{
							ChangePowerMode(CleDef.ModeType.entertainment);
						}
						else
						{
							ChangePowerMode(CleDef.ModeType.pwrsaving);
						}
					}
				}
				else
				{
					if (Global.BAT_PowerStatus.PowerLineStatus == PowerLineStatus.Online && Global.BAT_PowerStatus.OLD_PowerLineStatus != PowerLineStatus.Online)
					{
						Global.BAT_PowerStatus.OLD_PowerLineStatus = PowerLineStatus.Online;
						DebugLog.WriteDbgLog2Outlog("event ac in");
						Global.features.BatteryLowControl_Check();
						if (Global.features.GetPowerMode() == 2)
						{
							Global.gpu.Load_GPU_forFn_3(2);
							if (Global.features.SupportCPUOC_WMI16Bit6 && Global.features.ClevoID == 30485)
							{
								Global.features.SetXTU2_0();
							}
							else if (Global.features.SupportCPUOC_WMI16Bit6 && Global.features.SupportCPUOC_WMI122Bit23)
							{
								Global.features.SetXTU1_0();
							}
						}
						else if (Global.features.SupportCPUOC_WMI16Bit6 && Global.features.ClevoID == 30485)
						{
							Global.features.SetXTU2_0();
						}
					}
					else if (Global.BAT_PowerStatus.PowerLineStatus == PowerLineStatus.Offline && Global.BAT_PowerStatus.OLD_PowerLineStatus != PowerLineStatus.Offline)
					{
						Global.BAT_PowerStatus.OLD_PowerLineStatus = PowerLineStatus.Offline;
						DebugLog.WriteDbgLog2Outlog("event ac out");
						if (Global.features.GetPowerMode() == 2)
						{
							Global.gpu.Load_OC_OFF();
							if (Global.features.SupportCPUOC_WMI16Bit6 && Global.features.ClevoID == 30485)
							{
								Global.features.SetXTU2_0();
							}
							else if (Global.features.SupportCPUOC_WMI16Bit6 && Global.features.SupportCPUOC_WMI122Bit23)
							{
								Global.features.SetXTU1_0();
							}
						}
						else if (Global.features.SupportCPUOC_WMI16Bit6 && Global.features.ClevoID == 30485)
						{
							Global.features.SetXTU2_0();
						}
					}
					Global.features.SetPanelRefreshRate();
				}
				DebugLog.WriteDbgLog2Outlog("DCMode_PowerMode=" + Global.features.DCMode_PowerMode + ", PowerLineStatus=" + Global.BAT_PowerStatus.PowerLineStatus.ToString() + ", OLD_PowerLineStatus=" + Global.BAT_PowerStatus.OLD_PowerLineStatus);
			}));
		}

		private void SystemEvents_SessionEnding(object sender, SessionEndingEventArgs e)
		{
			_ = Global.features.ClevoID;
			Global.features.UpdateWolStatus(IsShutdown: true);
			string text = Application.StartupPath + "\\gfe_stop.bat";
			DebugLog.WriteDbgLog2Inlog("w_arg255^" + text);
			Global.dchu.SetWMI(121, 39, 1u);
			DebugLog.WriteDbgLog2Inlog("Exit Windows");
		}

		private void OnFirstRun()
		{
			for (int i = 0; i < 16; i++)
			{
				byte[] array = new byte[256];
				Global.dchu.WriteAppSettings(i, 0, array.Length, array);
			}
			Global.dchu.SetWMI(121, 34, 1u);
			DebugLog.WriteDbgLog2Outlog("Fnkey Version: " + Assembly.GetExecutingAssembly().GetName().Version.ToString());
			_ = new byte[4]
			{
				(byte)Assembly.GetExecutingAssembly().GetName().Version.Major,
				(byte)Assembly.GetExecutingAssembly().GetName().Version.Minor,
				(byte)Assembly.GetExecutingAssembly().GetName().Version.Build,
				(byte)Assembly.GetExecutingAssembly().GetName().Version.Revision
			};
			Global.fnKeyStatus = Global.FnKeyStatus.FirstRun;
			DebugLog.WriteDbgLog2Outlog("OnFirstRun");
			Global.features.SetCCD(1);
			byte defaultPowerMode = Global.features.GetDefaultPowerMode();
			defaultPowerMode &= 0x7F;
			byte b = 0;
			b = defaultPowerMode switch
			{
				0 => (byte)3, 
				1 => (byte)2, 
				2 => (byte)1, 
				3 => (byte)0, 
				_ => (byte)3, 
			};
			Global.features.ACMode_PowerMode = b;
			Global.features.SetPowerMode(b);
			Global.features.SetUILanguageAutoDetect(1);
			string text = CultureInfo.CurrentCulture.Name.ToLower();
			if (text.Contains("es-"))
			{
				text = "es";
			}
			if (text.Contains("de-"))
			{
				text = "de";
			}
			if (text.Contains("it-"))
			{
				text = "it";
			}
			if (text.Contains("ja-"))
			{
				text = ((Global.features.CustomerID != 5) ? "ja" : "ja-ep");
			}
			if (text.Contains("ko-"))
			{
				text = "ko";
			}
			if (text.Contains("ru-"))
			{
				text = "ru";
			}
			int num = 0;
			Global.features.SetUILanguage((byte)(text switch
			{
				"en-us" => 1u, 
				"en-gb" => 2u, 
				"es" => 3u, 
				"de" => 4u, 
				"it" => 5u, 
				"ja" => 6u, 
				"ko" => 7u, 
				"zh-cn" => 8u, 
				"zh-tw" => 9u, 
				"fr-fr" => 10u, 
				"fr-ca" => 11u, 
				"pt-br" => 12u, 
				"pt-pt" => 13u, 
				"tr-tr" => 14u, 
				"th-th" => 15u, 
				"vi-vn" => 16u, 
				"ru" => 17u, 
				"ja-ep" => 18u, 
				_ => 1u, 
			}));
			Global.features.SetShowOSD(1);
			if (Global.features.IsMonitorMultipleRefreshRate())
			{
				DebugLog.WriteDbgLog2Outlog("OnFirstRun, defaultLowRefreshRateChecked = 1");
				Global.features.WriteLowRefreshRateCheckedFlag(1);
				Global.features.WriteSupportLowRefreshRateFlag(1);
			}
			else
			{
				DebugLog.WriteDbgLog2Outlog("OnFirstRun, defaultLowRefreshRateChecked = 0");
				Global.features.WriteLowRefreshRateCheckedFlag(0);
				Global.features.WriteSupportLowRefreshRateFlag(0);
			}
			Global.features.GetCustomerID();
			if (b == 0 && Global.features.CustomerID == 5 && Global.features.ClevoID == 20705)
			{
				Global.features.SetLowRefreshRate();
			}
		}

		private void OnStart()
		{
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Expected Obj, but got Unknown
			try
			{
				Global.fnKeyStatus = Global.FnKeyStatus.Init;
				DebugLog.WriteDbgLog2Outlog("OnStart");
				((Control)this).Invoke((Delegate)(MethodInvoker)(() =>
				{
					Global.features.GetInfo();
					Global.features.Get_Features_list();
					Global.features.GetCustomerID();
					if (Global.features.CustomerID == 5)
					{
						Global.features.SupportBATLowControl = true;
					}
					switch (Global.features.ClevoID)
					{
					case 20724:
						DebugLog.WriteDbgLog2Outlog("OnStart, InstallAMDDriver");
						Global.features.InstallAMDDriver();
						DebugLog.WriteDbgLog2Outlog("OnStart, AMD_init_2_0");
						Global.features.AMD_init_2_0();
						break;
					case 20720:
						DebugLog.WriteDbgLog2Outlog("OnStart, InstallAMDDriver");
						Global.features.InstallAMDDriver();
						DebugLog.WriteDbgLog2Outlog("OnStart, AMDManualModeLoadDefault");
						Global.features.AMDManualModeLoadDefault();
						DebugLog.WriteDbgLog2Outlog("OnStart, AMD_init");
						Global.features.AMD_init();
						break;
					case 20897:
					case 20898:
						DebugLog.WriteDbgLog2Inlog("w_arg254^" + Application.StartupPath + "\\cc30wk.exe -utp");
						if (Global.features.CustomerID == 5)
						{
							Global.DevEvent.Support_EPSON_Workaround_USB_Buffalo();
						}
						break;
					case 16593:
						DebugLog.WriteDbgLog2Inlog("w_arg255^" + Application.StartupPath + "\\ImeMode.exe");
						break;
					case 42240:
					case 42241:
						if (Global.features.SupportBIOSFeatureList_Version == 0)
						{
							DebugLog.WriteDbgLog2Inlog("w_arg254^" + Application.StartupPath + "\\cc30wk.exe -dlp");
						}
						break;
					case 5121:
						if (Global.features.CustomerID == 5)
						{
							CallingVariations.SetModernStandbyConnectivityInStandby(0);
							DebugLog.WriteDbgLog2Outlog("SetModernStandbyConnectivityInStandby =0");
						}
						break;
					case 26085:
					case 26087:
					case 26597:
					case 26599:
						if (Global.features.SupportBIOSFeatureList_Version == 0)
						{
							CallingVariations.SetVideoTimeoutAC(1, 0);
							CallingVariations.SetVideoTimeoutDC(1, 0);
							DebugLog.WriteDbgLog2Outlog("SetDisplayTimeOut = never");
						}
						break;
					}
					Global.features.BatteryLowControl_Check();
					if (Global.features.SupportDisplayTimeNever)
					{
						CallingVariations.SetVideoTimeoutAC(1, 0);
						CallingVariations.SetVideoTimeoutDC(1, 0);
						DebugLog.WriteDbgLog2Outlog("SetDisplayTimeOut = never");
					}
					if (Global.features.SupportMEPowerGatingDisable)
					{
						DebugLog.WriteDbgLog2Inlog("w_arg254^" + Application.StartupPath + "\\ME_PG_DISABLED.exe");
					}
					if (Global.features.DisableLAN_PowerSavingMode)
					{
						DebugLog.WriteDbgLog2Inlog("w_arg254^" + Application.StartupPath + "\\cc30wk.exe -dlp");
					}
					if (Global.features.SupportRescanPS2Mouse)
					{
						DebugLog.WriteDbgLog2Inlog("w_arg254^" + Application.StartupPath + "\\cc30wk.exe -fpm");
					}
					if (Global.features.SupportPCI5Enable)
					{
						DebugLog.WriteDbgLog2Inlog("w_arg254^" + Application.StartupPath + "\\PCI5X17_R.exe");
					}
					if (Global.features.SupportSetDeviceSavePower)
					{
						DebugLog.WriteDbgLog2Inlog("w_arg254^" + Application.StartupPath + "\\MSPower_Device.exe");
					}
					Global.features.GetDCModePowerMode();
					Global.features.CheckI2C_TP();
					Global.features.CheckModernStandbySupport();
					Global.fan.Load_FanMode_Info();
					Global.gpu.Init_GPU();
					Global.features.SetCCD(Global.features.GetCCD());
					Global.features.SetCC30_APP_Launch(0);
					Global.features.NvsrSolutionCheck();
					Global.features.OLED_Panel_Check();
					SMBIOS sMBIOS = new SMBIOS();
					Global.features.System_ManufacturerName = sMBIOS.System.ManufacturerName;
					DebugLog.WriteDbgLog2Outlog("OnStart, KB.Init");
					Global.KB.Init();
					if (Global.features.SupportFlexikey)
					{
						Global.flexikey.Set_Flexikey_kb_status(0);
						Global.flexikey.Set_Flexikey_mouse_status(0);
						Global.features.FlexikeyInit();
						Global.features.SetKeybordMouseEnble(IsEnable: false);
					}
					Global.features.Check_Arg001_byDCHUServiceSend();
					if (Global.features.SupportCPUOC_WMI16Bit6)
					{
						if (Global.features.LoadDefault)
						{
							Features.SetIsSavedFlag(0);
						}
						DebugLog.WriteDbgLog2Outlog("OnStart, XTU_timer.Start");
						XTU_timer.Start();
					}
					if (Global.features.SupportEnergySave)
					{
						DebugLog.WriteDbgLog2Outlog("OnStart, EnergySaveInit");
						Global.features.EnergySaveInit();
					}
					if (Global.features.SupportUWPAppsflags == 0)
					{
						DebugLog.WriteDbgLog2Outlog("OnStart, WMI(16) == 0, notifyIcon1.Visible = true");
						notifyIcon1.Visible = true;
					}
					else if (Global.features.CustomerID != 2)
					{
						DebugLog.WriteDbgLog2Outlog("OnStart, CustomerID != MCJ, notifyIcon1.Visible = true");
						notifyIcon1.Visible = true;
						if (Global.features.CustomerID == 5)
						{
							DebugLog.WriteDbgLog2Outlog("OnStart, CustomerID == EPSON, en_gb.Visible = false");
							((ToolStripItem)en_gb).Visible = false;
							((ToolStripItem)zh_tw).Visible = false;
							((ToolStripItem)zh_cn).Visible = false;
							((ToolStripItem)fr_ca).Visible = false;
							((ToolStripItem)fr_fr).Visible = false;
							((ToolStripItem)de).Visible = false;
							((ToolStripItem)it).Visible = false;
							((ToolStripItem)pt_br).Visible = false;
							((ToolStripItem)pt_pt).Visible = false;
							((ToolStripItem)es).Visible = false;
							((ToolStripItem)ko).Visible = false;
							((ToolStripItem)tr_tr).Visible = false;
							((ToolStripItem)th_th).Visible = false;
							((ToolStripItem)ru_ru).Visible = false;
							((ToolStripItem)vi_vn).Visible = false;
							((ToolStripItem)ja).Visible = false;
							((ToolStripItem)ja_ep).Visible = true;
						}
						DebugLog.WriteDbgLog2Outlog("OnStart, CustomerID != MCJ, SetupMenuItem");
						SetupMenuItem();
						DebugLog.WriteDbgLog2Outlog("OnStart, CustomerID != MCJ, UpdateLanguage");
						UpdateLanguage();
						DebugLog.WriteDbgLog2Outlog("OnStart, CustomerID != MCJ, ContextMenuStrip = ComboKeysMenu");
						notifyIcon1.ContextMenuStrip = ComboKeysMenu;
					}
					After_RestartResume = true;
					if (Global.features.SupportModernStandby)
					{
						DebugLog.WriteDbgLog2Outlog("OnStart, RegisterForPowerNotifications");
						RegisterForPowerNotifications(((Control)this).Handle);
					}
					if (!Global.features.SupportPowerMode)
					{
						DebugLog.WriteDbgLog2Outlog("OnStart, toolStripMenuItem_quiet.Visible = false");
						((ToolStripItem)toolStripMenuItem_quiet).Visible = false;
						((ToolStripItem)toolStripMenuItem_entertainment).Visible = false;
						((ToolStripItem)toolStripMenuItem_performance).Visible = false;
						((ToolStripItem)toolStripMenuItem_pwrsaving).Visible = false;
						((ToolStripItem)toolStripSeparator3).Visible = false;
					}
					else if (Global.features.SupportPowerModeBit)
					{
						if (!Global.features.SupportPowerModeBit_Quite)
						{
							((ToolStripItem)toolStripMenuItem_quiet).Visible = false;
						}
						if (!Global.features.SupportPowerModeBit_PowerSaving)
						{
							((ToolStripItem)toolStripMenuItem_pwrsaving).Visible = false;
						}
						if (!Global.features.SupportPowerModeBit_Performance)
						{
							((ToolStripItem)toolStripMenuItem_performance).Visible = false;
						}
						if (!Global.features.SupportPowerModeBit_Entertainment)
						{
							((ToolStripItem)toolStripMenuItem_entertainment).Visible = false;
						}
					}
					Global.features.SupportMonitorLowRefreshRate = Global.features.ReadMonitorLowRefreshRateFlag();
					Global.features.IsLowRefreshRateChecked = Global.features.ReadLowRefreshRateCheckedFlag();
					DebugLog.WriteDbgLog2Outlog("OnStart, SupportMonitorLowRefreshRate=" + Global.features.SupportMonitorLowRefreshRate + ", IsLowRefreshRateChecked = " + Global.features.IsLowRefreshRateChecked);
					DebugLog.WriteDbgLog2Outlog("OnStart, UpdatePowerInfo");
					Global.BAT_PowerStatus.UpdatePowerInfo();
					if (Global.features.DCMode_PowerMode != 0)
					{
						if (Global.BAT_PowerStatus.PowerLineStatus == PowerLineStatus.Offline)
						{
							DebugLog.WriteDbgLog2Outlog("OnStart, ChangePowerMode(pwrsaving)");
							ChangePowerMode(CleDef.ModeType.pwrsaving);
						}
						else
						{
							DebugLog.WriteDbgLog2Outlog("OnStart, ChangePowerMode(ACMode_PowerMode)");
							ChangePowerMode((CleDef.ModeType)Global.features.ACMode_PowerMode);
						}
					}
					else
					{
						DebugLog.WriteDbgLog2Outlog("OnStart, ChangePowerMode(GetPowerMode())");
						ChangePowerMode((CleDef.ModeType)Global.features.GetPowerMode());
					}
					if (Global.features.ClevoID == 20720 && Global.features.GetAMDManualMode() == 1)
					{
						DebugLog.WriteDbgLog2Outlog("OnStart, ClevoID = 50f0, toolStripMenuItem_quiet.Enabled = false");
						((ToolStripItem)toolStripMenuItem_quiet).Enabled = false;
						((ToolStripItem)toolStripMenuItem_entertainment).Enabled = false;
						((ToolStripItem)toolStripMenuItem_performance).Enabled = false;
						((ToolStripItem)toolStripMenuItem_pwrsaving).Enabled = false;
					}
				}));
				Global.fnKeyStatus = Global.FnKeyStatus.Ready;
				DebugLog.WriteDbgLog2Outlog("OnReady");
			}
			catch
			{
				DebugLog.WriteDbgLog2Outlog("OnStartError");
			}
			Global.fnKeyStatus = Global.FnKeyStatus.Ready;
			string text = Application.StartupPath + "\\gfe_start.bat";
			DebugLog.WriteDbgLog2Inlog("w_arg255^" + text);
		}

		private void OnSleep()
		{
			DoResume.Stop();
			ResumeDelayTimer.Stop();
			UpdateStatusTimer.Stop();
			try
			{
				int clevoID = Global.features.ClevoID;
				if ((uint)(clevoID - 34101) <= 1u)
				{
					CallingVariations.Set_ASPM(0);
				}
				Global.fnKeyStatus = Global.FnKeyStatus.Sleep;
				DebugLog.WriteDbgLog2Outlog("OnSleep");
				Global.dchu.GetWMI(72);
				Global.KB.UpdateCurrentOverrideBootEffect();
				Global.KB.SetOverrideBootEffect(Global.KB.OverrideBootEffect);
				if (Global.KB.GetKBType().Equals(3))
				{
					Global.KB.StartHook(status: false);
				}
				Global.features.UpdateWolStatus(IsShutdown: false);
				if (Global.features.SupportCPUOC_WMI16Bit6)
				{
					XTU_timer.Stop();
				}
				if (Global.features.SupportFlexikey)
				{
					Global.flexikey.Set_Flexikey_kb_status(0);
					Global.flexikey.Set_Flexikey_mouse_status(0);
					Global.features.FlexikeyInit();
					Global.features.SetKeybordMouseEnble(IsEnable: false);
					DebugLog.WriteDbgLog2Outlog("clevofnkey^205");
				}
			}
			catch
			{
				DebugLog.WriteDbgLog2Outlog("OnSleepError");
			}
		}

		private void OnResume()
		{
			DoResume.Stop();
			ResumeDelayTimer.Stop();
			UpdateStatusTimer.Stop();
			DoResume.Start();
		}

		private void DoResume_Tick(object sender, EventArgs e)
		{
			switch (Global.features.ClevoID)
			{
			case 20720:
				DebugLog.WriteDbgLog2Inlog("w_arg254^" + Application.StartupPath + "\\cc30wk.exe -fh");
				break;
			case 42240:
			case 42241:
			case 42496:
				if (Global.features.SupportBIOSFeatureList_Version == 0)
				{
					DebugLog.WriteDbgLog2Inlog("w_arg254^" + Application.StartupPath + "\\cc30wk.exe -rc");
				}
				break;
			}
			if (Global.features.SupportRescanCardReader)
			{
				DebugLog.WriteDbgLog2Inlog("w_arg254^" + Application.StartupPath + "\\cc30wk.exe -rc");
			}
			DoResume.Stop();
			ResumeDelayTimer.Stop();
			UpdateStatusTimer.Stop();
			try
			{
				Global.fnKeyStatus = Global.FnKeyStatus.Resume;
				DebugLog.WriteDbgLog2Outlog("OnResume");
				Global.features.SetCCD(Global.features.GetCCD());
				Global.features.DoWMIFlag(70, Global.dchu.GetWMI(70));
				Global.features.Get_Features_list();
				if (Global.features.LoadDefault)
				{
					DebugLog.WriteDbgLog2Outlog("OnFirstRun after OnResume");
					Global.features.KillAllApps();
					OnFirstRun();
					Global.KB.FirstRun();
					Global.RW_REG.IsFirstRun = 1;
					Global.gpu.FirstRun = true;
					Features.SetIsSavedFlag(0);
				}
				SetupMenuItem();
				if (Global.features.GetCC30_APP_Launch() == 1)
				{
					DebugLog.WriteDbgLog2Outlog("Fnkey, update cc30");
				}
				Global.features.BatteryLowControl_Check();
				Global.features.CheckI2C_TP();
				Global.fan.Load_FanMode_Info();
				airplane.InitAirPlaneLed();
				ResumeDelayTimer.Start();
				After_RestartResume = true;
				After_Resume = true;
				Global.BAT_PowerStatus.UpdatePowerInfo();
				if (Global.features.DCMode_PowerMode != 0)
				{
					if (Global.BAT_PowerStatus.PowerLineStatus == PowerLineStatus.Offline)
					{
						ChangePowerMode(CleDef.ModeType.pwrsaving);
					}
					else
					{
						ChangePowerMode((CleDef.ModeType)Global.features.ACMode_PowerMode);
					}
				}
				else
				{
					ChangePowerMode((CleDef.ModeType)Global.features.GetPowerMode());
				}
				UpdateStatusTimer.Start();
				DebugLog.WriteDbgLog2Outlog("OnResume, SupportCPUOC_WMI16Bit6=" + Global.features.SupportCPUOC_WMI16Bit6 + ", SupportCPUOC_WMI122Bit23=" + Global.features.SupportCPUOC_WMI122Bit23);
				if (Global.features.SupportCPUOC_WMI16Bit6 && Global.features.ClevoID == 30485)
				{
					Global.features.SetXTU2_0();
				}
				else if (Global.features.SupportCPUOC_WMI16Bit6 && Global.features.SupportCPUOC_WMI122Bit23)
				{
					Global.features.SetXTU1_0();
				}
				DebugLog.WriteDbgLog2Outlog("OnReady");
			}
			catch
			{
				DebugLog.WriteDbgLog2Outlog("OnResumeError");
				UpdateStatusTimer.Start();
			}
		}

		private void ResumeDelayTimer_Tick(object sender, EventArgs e)
		{
			ResumeDelayTimer.Stop();
			Global.KB.Init();
			Global.features.RunNvsrWorkaround();
			Thread.Sleep(1000);
			Global.features.RunNvsrWorkaround();
			Thread.Sleep(2000);
			Global.features.RunNvsrWorkaround();
		}

		private void UpdateStatusTimer_Tick(object sender, EventArgs e)
		{
			UpdateStatusTimer.Stop();
			Thread.Sleep(1000);
			Global.fnKeyStatus = Global.FnKeyStatus.Ready;
		}

		private void IgnoreEventTimer_Tick(object sender, EventArgs e)
		{
			IgnoreDCHUEvent = false;
			IgnoreEventTimer.Stop();
		}

		private void outlog_EntryWritten(object sender, EntryWrittenEventArgs e)
		{
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected Obj, but got Unknown
			((Control)this).Invoke((Delegate)(MethodInvoker)(() =>
			{
				if (e.Entry.Message.Equals("Set AMD OK"))
				{
					DebugLog.WriteDbgLog2Outlog("Received Set AMD OK, nLastEvent = 0");
					nLastEvent = 0;
				}
				string[] array = e.Entry.Message.Split(new char[1] { '^' });
				if (array.Length != 1)
				{
					if (array[0] == "clevokeyboard")
					{
						string text = array[1];
						if (!(text == "201") && text == "202")
						{
							if (array[2] == "5")
							{
								Global.KB.Mode = 5;
								Global.KB.UpdatePerkeyRippleColor();
								Global.KB.UpdatePerkeyRippleStatus();
								Global.KB.StartHook(status: true);
							}
							else if (array[2] == "11")
							{
								Global.KB.Mode = 11;
								Global.KB.UpdatePerkeyFnColor();
								Global.KB.StartHook(status: true);
							}
							else
							{
								Global.KB.StartHook(status: false);
							}
						}
					}
					else if (array[0] == "clevocc30")
					{
						switch (array[1])
						{
						case "101":
							try
							{
								byte b = Convert.ToByte(array[2]);
								Global.features.ACMode_PowerMode = b;
								ChangePowerMode((CleDef.ModeType)b);
								break;
							}
							catch
							{
								break;
							}
						case "107":
							IgnoreDCHUEvent = false;
							IgnoreEventTimer.Stop();
							break;
						case "10f":
						{
							byte amdMode = Convert.ToByte(array[2]);
							UpdatePowerModeUI(amdMode);
							break;
						}
						case "114":
							Global.features.IsLowRefreshRateChecked = Global.features.ReadLowRefreshRateCheckedFlag();
							Global.features.SetPanelRefreshRate();
							break;
						}
					}
					else if (array[0] == "clevobattery")
					{
						if (array[1] == "207")
						{
							if (array[2] == "1")
							{
								DebugLog.WriteDbgLog2Outlog("BatteryUtilityRefresh=  ture");
								Global.features.BatteryUtilityRefresh = true;
							}
							else
							{
								DebugLog.WriteDbgLog2Outlog("BatteryUtilityRefresh=  false");
								Global.features.BatteryUtilityRefresh = false;
							}
						}
					}
					else if (array[0] == "clevoenergy")
					{
						if (array[1] == "208" && Global.features.SupportEnergySave)
						{
							Global.features.EnergySaveInit();
						}
					}
					else if (array[0] == "dchu")
					{
						switch (array[1])
						{
						case "10e":
							try
							{
								DebugLog.WriteDbgLog2Outlog("DCHU Service notify FnKey Close");
								notifyIcon1.Icon = null;
								((Form)this).Close();
								break;
							}
							catch (Exception ex)
							{
								DebugLog.WriteDbgLog2Outlog("DCHU Service notify FnKey Close, exception:" + ex.Message);
								break;
							}
						case "110":
							Global.features.Check_Arg001_byDCHUServiceSend();
							break;
						case "111":
							Global.features.Check_Arg001_byDCHUServiceSend();
							break;
						}
					}
					else if (array[0] == "Arg001")
					{
						int num = Convert.ToInt32(array[1]) & 0xFF;
						int e_Data = Convert.ToInt32(array[1]) >> 8;
						Arg001_GetEvent(num, e_Data);
					}
				}
			}));
		}

		private void Arg001_GetEvent(int Event, int E_Data)
		{
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Expected Obj, but got Unknown
			try
			{
				((Control)this).Invoke((Delegate)(MethodInvoker)(() =>
				{
					//IL_0e74: Unknown result type (might be due to invalid IL or missing references)
					//IL_0e7e: Expected Obj, but got Unknown
					switch (Event)
					{
					case 65:
						DebugLog.WriteDbgLog2Outlog("Get EC PROC_HOT");
						if (nLastEvent == 0)
						{
							nLastEvent = 65;
							NHxxAC_AF_DelayTimer.Interval = 10;
							NHxxAC_AF_DelayTimer.Start();
							DebugLog.WriteDbgLog2Outlog("NHxxAC_AF_DelayTimer.Interval= 10ms");
						}
						else if (nLastEvent == 65)
						{
							DebugLog.WriteDbgLog2Outlog("Same QEvent");
						}
						else
						{
							nLastEvent = 65;
							NHxxAC_AF_DelayTimer.Stop();
							NHxxAC_AF_DelayTimer.Interval = 5000;
							NHxxAC_AF_DelayTimer.Start();
							DebugLog.WriteDbgLog2Outlog("NHxxAC_AF_DelayTimer.Interval= 5s");
						}
						DebugLog.WriteDbgLog2Outlog("nLastEvent=" + nLastEvent + ", NHxxAC_AF_DelayTimer.Enabled=" + NHxxAC_AF_DelayTimer.Enabled);
						if (Global.features.ClevoID == 20720 || (Global.features.ClevoID == 20724 && bIsGPUTurboOn))
						{
							Global.gpu.GPU_Turbo_off();
							bIsGPUTurboOn = false;
							DebugLog.WriteDbgLog2Outlog("GPU Turbo off");
						}
						break;
					case 66:
						Global.features.AMD_TotalPower_Limit = false;
						if (nLastEvent == 0)
						{
							nLastEvent = 66;
							NHxxAC_AF_DelayTimer.Interval = 10;
							NHxxAC_AF_DelayTimer.Start();
							DebugLog.WriteDbgLog2Outlog("NHxxAC_AF_DelayTimer.Interval= 10ms");
						}
						else if (nLastEvent == 66)
						{
							DebugLog.WriteDbgLog2Outlog("Same QEvent");
						}
						else
						{
							nLastEvent = 66;
							NHxxAC_AF_DelayTimer.Stop();
							NHxxAC_AF_DelayTimer.Interval = 5000;
							NHxxAC_AF_DelayTimer.Start();
							DebugLog.WriteDbgLog2Outlog("NHxxAC_AF_DelayTimer.Interval= 5s");
						}
						DebugLog.WriteDbgLog2Outlog("nLastEvent=" + nLastEvent + ", NHxxAC_AF_DelayTimer.Enabled=" + NHxxAC_AF_DelayTimer.Enabled);
						if (Global.features.ClevoID == 20720 || (Global.features.ClevoID == 20724 && !bIsGPUTurboOn))
						{
							Global.gpu.Load_GPU_forFn_3(3);
							bIsGPUTurboOn = true;
							DebugLog.WriteDbgLog2Outlog("GPU Turbo on");
						}
						break;
					case 67:
						Global.features.AMD_Thermal_Limit = false;
						if (nLastEvent == 0)
						{
							nLastEvent = 67;
							NHxxAC_AF_DelayTimer.Interval = 10;
							NHxxAC_AF_DelayTimer.Start();
							DebugLog.WriteDbgLog2Outlog("NHxxAC_AF_DelayTimer.Interval= 10ms");
						}
						else if (nLastEvent == 67)
						{
							DebugLog.WriteDbgLog2Outlog("Same QEvent");
						}
						else
						{
							nLastEvent = 67;
							NHxxAC_AF_DelayTimer.Stop();
							NHxxAC_AF_DelayTimer.Interval = 5000;
							NHxxAC_AF_DelayTimer.Start();
							DebugLog.WriteDbgLog2Outlog("NHxxAC_AF_DelayTimer.Interval= 5s");
						}
						DebugLog.WriteDbgLog2Outlog("nLastEvent=" + nLastEvent + ", NHxxAC_AF_DelayTimer.Enabled=" + NHxxAC_AF_DelayTimer.Enabled);
						break;
					case 68:
						nLastEvent = 68;
						NHxxAC_AF_DelayTimer.Stop();
						NHxxAC_AF_DelayTimer.Interval = 10;
						NHxxAC_AF_DelayTimer.Start();
						DebugLog.WriteDbgLog2Outlog("NHxxAC_AF_DelayTimer.Interval= 10ms, nLastEvent = " + nLastEvent + ", NHxxAC_AF_DelayTimer.Enabled=" + NHxxAC_AF_DelayTimer.Enabled);
						break;
					case 69:
						Global.features.SetAMD_PowerConsumption(Global.features.clevo_AMD_Mode.TotalPower_1);
						Global.features.AMD_TotalPower_Limit = true;
						DebugLog.WriteDbgLog2Outlog("Get TotoalPowerLimit");
						break;
					case 70:
						if (Global.features.GetPowerMode() == 3)
						{
							Global.features.SetAMD_PowerConsumption(Global.features.clevo_AMD_Mode.Entertainment_Thermal_1);
						}
						break;
					case 71:
						if (Global.features.GetPowerMode() == 3)
						{
							Global.features.SetAMD_PowerConsumption(Global.features.clevo_AMD_Mode.Entertainment_Thermal_2);
						}
						break;
					case 89:
						if (!IgnoreDCHUEvent && Global.fnKeyStatus == Global.FnKeyStatus.Ready && Global.features.SupportPowerMode && (Global.features.ClevoID != 20720 || Global.features.GetAMDManualMode() != 1))
						{
							Mode = NextMode;
							Global.features.ACMode_PowerMode = Mode;
							switch (Mode)
							{
							case 0:
								osd.ShowOsd(OsdForm.OsdImage.osd_quiet2);
								ChangePowerMode(CleDef.ModeType.quiet);
								break;
							case 1:
								osd.ShowOsd(OsdForm.OsdImage.osd_powerSaving2);
								ChangePowerMode(CleDef.ModeType.pwrsaving);
								break;
							case 2:
								osd.ShowOsd(OsdForm.OsdImage.osd_peformance2);
								ChangePowerMode(CleDef.ModeType.performance);
								break;
							case 3:
								if (Global.features.SupportPowerModeBit && Global.features.SupportPowerModeUI_ID == 1)
								{
									osd.ShowOsd(OsdForm.OsdImage.osd_balanced);
								}
								else
								{
									osd.ShowOsd(OsdForm.OsdImage.osd_entetainment2);
								}
								ChangePowerMode(CleDef.ModeType.entertainment);
								break;
							}
							IgnoreDCHUEvent = true;
							IgnoreEventTimer.Interval = 1000;
							IgnoreEventTimer.Start();
							if (Global.features.SupportCPUOC_WMI16Bit6 && Global.features.ClevoID == 30485)
							{
								Global.features.SetXTU2_0();
							}
							else if (Global.features.SupportCPUOC_WMI16Bit6 && Global.features.SupportCPUOC_WMI122Bit23)
							{
								Global.features.SetXTU1_0();
							}
						}
						break;
					case 246:
						osd.ShowOsd(OsdForm.OsdImage.osd_camera_off);
						Global.features.WriteCCDValue(0);
						break;
					case 247:
						osd.ShowOsd(OsdForm.OsdImage.osd_camera_on);
						Global.features.WriteCCDValue(1);
						break;
					case 252:
						if (!Global.features.SupportI2C_TP)
						{
							osd.ShowOsd(OsdForm.OsdImage.osd_touchpad_off);
						}
						else if (Global.features.GetI2C_TP())
						{
							Global.features.SetI2C_TP(status: false);
							osd.ShowOsd(OsdForm.OsdImage.osd_touchpad_off);
						}
						else
						{
							Global.features.SetI2C_TP(status: true);
							osd.ShowOsd(OsdForm.OsdImage.osd_touchpad_on);
						}
						break;
					case 253:
						if (!Global.features.SupportI2C_TP)
						{
							osd.ShowOsd(OsdForm.OsdImage.osd_touchpad_on);
						}
						else if (Global.features.GetI2C_TP())
						{
							Global.features.SetI2C_TP(status: false);
							osd.ShowOsd(OsdForm.OsdImage.osd_touchpad_off);
						}
						else
						{
							Global.features.SetI2C_TP(status: true);
							osd.ShowOsd(OsdForm.OsdImage.osd_touchpad_on);
						}
						break;
					case 93:
						Thread.Sleep(100);
						if (Global.features.GetI2C_TP())
						{
							osd.ShowOsd(OsdForm.OsdImage.osd_touchpad_on);
						}
						else
						{
							osd.ShowOsd(OsdForm.OsdImage.osd_touchpad_off);
						}
						break;
					case 149:
						if (Global.features.SupportUWPAppsflags != 0 && !IgnoreDCHUEvent)
						{
							if (Global.features.GetCC30_APP_Launch() == 0)
							{
								LaunchApp("clevocc30");
								IgnoreDCHUEvent = true;
								IgnoreEventTimer.Interval = 1000;
								IgnoreEventTimer.Start();
							}
							else
							{
								DebugLog.WriteDbgLog2Outlog("clevofnkey^204");
								IgnoreEventTimer.Interval = 500;
								IgnoreDCHUEvent = true;
								IgnoreEventTimer.Start();
							}
						}
						break;
					case 192:
					{
						CallingVariations.NtPowerInformation ntPowerInformation = CallingVariations.GetNtPowerInformation();
						byte activePowerPlan = CallingVariations.GetActivePowerPlan();
						int lIDACTIONAC = CallingVariations.GetLIDACTIONAC(activePowerPlan);
						int lIDACTIONDC = CallingVariations.GetLIDACTIONDC(activePowerPlan);
						if (ntPowerInformation.AcOnLine == 1)
						{
							switch (lIDACTIONAC)
							{
							case 1:
								if (Global.features.SupportModernStandby)
								{
									DebugLog.WriteDbgLog2Outlog("do Lid Modern Standby, SYSData.AcOnLine=" + ntPowerInformation.AcOnLine + ", LIDACTIONAC = " + lIDACTIONAC + ", LIDACTIONDC=" + lIDACTIONDC);
									Global.features.MonitorControl(status: false);
								}
								else
								{
									DebugLog.WriteDbgLog2Outlog("do Lid S3, SYSData.AcOnLine=" + ntPowerInformation.AcOnLine + ", LIDACTIONAC = " + lIDACTIONAC + ", LIDACTIONDC=" + lIDACTIONDC);
									Application.SetSuspendState((PowerState)0, false, false);
								}
								break;
							case 2:
								DebugLog.WriteDbgLog2Outlog("do Lid S4, SYSData.AcOnLine=" + ntPowerInformation.AcOnLine + ", LIDACTIONAC = " + lIDACTIONAC + ", LIDACTIONDC=" + lIDACTIONDC);
								Application.SetSuspendState((PowerState)1, false, false);
								break;
							case 3:
								DebugLog.WriteDbgLog2Outlog("do Lid ShutDown, SYSData.AcOnLine=" + ntPowerInformation.AcOnLine + ", LIDACTIONAC = " + lIDACTIONAC + ", LIDACTIONDC=" + lIDACTIONDC);
								CallingVariations.MySystemShutDown(2);
								break;
							}
						}
						else
						{
							switch (lIDACTIONDC)
							{
							case 1:
								if (Global.features.SupportModernStandby)
								{
									DebugLog.WriteDbgLog2Outlog("do Lid Modern Standby, SYSData.AcOnLine=" + ntPowerInformation.AcOnLine + ", LIDACTIONAC = " + lIDACTIONAC + ", LIDACTIONDC=" + lIDACTIONDC);
									Global.features.MonitorControl(status: false);
								}
								else
								{
									DebugLog.WriteDbgLog2Outlog("do Lid S3, SYSData.AcOnLine=" + ntPowerInformation.AcOnLine + ", LIDACTIONAC = " + lIDACTIONAC + ", LIDACTIONDC=" + lIDACTIONDC);
									Application.SetSuspendState((PowerState)0, false, false);
								}
								break;
							case 2:
								DebugLog.WriteDbgLog2Outlog("do Lid S4, SYSData.AcOnLine=" + ntPowerInformation.AcOnLine + ", LIDACTIONAC = " + lIDACTIONAC + ", LIDACTIONDC=" + lIDACTIONDC);
								Application.SetSuspendState((PowerState)1, false, false);
								break;
							case 3:
								DebugLog.WriteDbgLog2Outlog("do Lid ShutDown, SYSData.AcOnLine=" + ntPowerInformation.AcOnLine + ", LIDACTIONAC = " + lIDACTIONAC + ", LIDACTIONDC=" + lIDACTIONDC);
								CallingVariations.MySystemShutDown(2);
								break;
							}
						}
						break;
					}
					case 84:
						Global.features.RunNvsrWorkaround();
						if (Global.features.OLED_Panel)
						{
							Global.dchu.SetWMI(94, 1u);
						}
						break;
					case 123:
						if (Global.features.SupportFlexikey)
						{
							((Control)this).Invoke((Delegate)(MethodInvoker)(() =>
							{
								if (Global.flexikey.Get_Flexikey_kb_status() == 1 || Global.flexikey.Get_Flexikey_mouse_status() == 1)
								{
									osd.ShowOsd(OsdForm.OsdImage.osd_combo_off);
									Global.flexikey.Set_Flexikey_kb_status(0);
									Global.flexikey.Set_Flexikey_mouse_status(0);
									Global.features.FlexikeyInit();
									Global.features.SetKeybordMouseEnble(IsEnable: false);
								}
								else
								{
									osd.ShowOsd(OsdForm.OsdImage.osd_combo_on);
									Global.flexikey.Set_Flexikey_kb_status(1);
									Global.flexikey.Set_Flexikey_mouse_status(1);
									Global.features.FlexikeyInit();
									Global.features.SetKeybordMouseEnble(IsEnable: true);
								}
							}));
							DebugLog.WriteDbgLog2Outlog("clevofnkey^205");
						}
						break;
					case 124:
						Global.features.Rotation180();
						break;
					case 131:
						if (!IgnoreDCHUEvent)
						{
							if (Global.features.GetLedKB_APP_Launch() == 0)
							{
								DefaultLaunch("clevokeyboard:");
								IgnoreDCHUEvent = true;
								IgnoreEventTimer.Interval = 1000;
								Global.features.SetLedKB_APP_Launch(1);
								IgnoreEventTimer.Start();
							}
							else
							{
								DebugLog.WriteDbgLog2Outlog("clevofnkey^203");
								IgnoreDCHUEvent = true;
								Global.features.SetLedKB_APP_Launch(0);
								IgnoreEventTimer.Interval = 500;
								IgnoreEventTimer.Start();
							}
						}
						break;
					case 132:
					{
						Process process = new Process();
						process.StartInfo.FileName = "control.exe";
						process.StartInfo.Arguments = "/name Microsoft.Recovery";
						process.Start();
						process.Close();
						break;
					}
					case 138:
						if (Global.KB.typeRule == 22)
						{
							int num2 = Global.KB.UpdateCurrentStatus();
							int num3 = Global.KB.UpdateCurrentBrightness();
							if (num2 == 0)
							{
								Global.KB.SetBrightnessLevel(1);
								osd.ShowWhiteKbfor5(1);
							}
							else
							{
								switch (num3)
								{
								case 1:
									Global.KB.SetBrightnessLevel(2);
									osd.ShowWhiteKbfor5(2);
									break;
								case 2:
									Global.KB.SetBrightnessLevel(3);
									osd.ShowWhiteKbfor5(3);
									break;
								case 3:
									Global.KB.SetBrightnessLevel(4);
									osd.ShowWhiteKbfor5(4);
									break;
								case 4:
									Global.KB.SetBrightnessLevel(0);
									osd.ShowWhiteKbfor5(0);
									break;
								}
							}
							DebugLog.WriteDbgLog2Outlog("clevofnkey^201");
						}
						else if (Global.KB.typeRule == 1)
						{
							Global.KB.GetWhiteBrightnessNow();
							if (Global.features.Support6WhKb)
							{
								osd.ShowWhiteKbfor6(Global.KB.GetBrightness());
							}
							else
							{
								switch (Global.KB.GetBrightness())
								{
								case 0:
									osd.ShowOsd(OsdForm.OsdImage.osd_backlight_off);
									break;
								case 1:
									osd.ShowOsd(OsdForm.OsdImage.osd_backlight_low);
									break;
								case 2:
									osd.ShowOsd(OsdForm.OsdImage.osd_backlight_high);
									break;
								}
							}
							DebugLog.WriteDbgLog2Outlog("clevofnkey^201");
						}
						break;
					case 139:
						Global.KB.UpdateCurrentStatus();
						if (Global.KB.LeftStatus == 0)
						{
							Global.KB.LeftStatus = 1;
						}
						else
						{
							Global.KB.LeftStatus = 0;
						}
						Global.KB.SetStatus();
						break;
					case 140:
						Global.KB.UpdateCurrentStatus();
						if (Global.KB.MidStatus == 0)
						{
							Global.KB.MidStatus = 1;
						}
						else
						{
							Global.KB.MidStatus = 0;
						}
						Global.KB.SetStatus();
						break;
					case 141:
						Global.KB.UpdateCurrentStatus();
						if (Global.KB.RightStatus == 0)
						{
							Global.KB.RightStatus = 1;
						}
						else
						{
							Global.KB.RightStatus = 0;
						}
						Global.KB.SetStatus();
						break;
					case 129:
						if (Global.KB.typeRule == 3 || Global.KB.typeRule == 2 || Global.KB.typeRule == 6 || Global.KB.typeRule == 22)
						{
							Global.KB.SetBrightnessDown();
							osd.ShowOsd(OsdForm.OsdImage.osd_backlight_low);
							DebugLog.WriteDbgLog2Outlog("clevofnkey^201");
						}
						break;
					case 130:
						if (Global.KB.typeRule == 3 || Global.KB.typeRule == 2 || Global.KB.typeRule == 6 || Global.KB.typeRule == 22)
						{
							Global.KB.SetBrightnessUp();
							osd.ShowOsd(OsdForm.OsdImage.osd_backlight_high);
							DebugLog.WriteDbgLog2Outlog("clevofnkey^201");
						}
						break;
					case 133:
						Global.features.Insyde_AirplaneMode_Control();
						break;
					case 158:
					case 159:
						if (Global.KB.typeRule == 3 || Global.KB.typeRule == 2 || Global.KB.typeRule == 6 || Global.KB.typeRule == 22)
						{
							Global.KB.UpdateCurrentStatus();
							if (Global.KB.Status == 0)
							{
								Global.KB.Status = 1;
								osd.ShowOsd(OsdForm.OsdImage.osd_backlight_on);
							}
							else
							{
								Global.KB.Status = 0;
								osd.ShowOsd(OsdForm.OsdImage.osd_backlight_off);
							}
							Global.KB.SetStatus();
							DebugLog.WriteDbgLog2Outlog("clevofnkey^201");
						}
						break;
					case 166:
						osd.ShowOsd(OsdForm.OsdImage.osd_docking_on);
						break;
					case 167:
						osd.ShowOsd(OsdForm.OsdImage.osd_docking_off);
						break;
					case 184:
						osd.ShowOsd(OsdForm.OsdImage.osd_gps_off);
						break;
					case 185:
						osd.ShowOsd(OsdForm.OsdImage.osd_gps_on);
						break;
					case 199:
						osd.ShowOsd(OsdForm.OsdImage.osd_num_off);
						break;
					case 200:
						osd.ShowOsd(OsdForm.OsdImage.osd_num_on);
						break;
					case 201:
						osd.ShowOsd(OsdForm.OsdImage.osd_caps_off);
						break;
					case 202:
						osd.ShowOsd(OsdForm.OsdImage.osd_caps_on);
						break;
					case 203:
						osd.ShowOsd(OsdForm.OsdImage.osd_scr_off);
						break;
					case 204:
						osd.ShowOsd(OsdForm.OsdImage.osd_scr_on);
						break;
					case 222:
						osd.ShowOsd(OsdForm.OsdImage.osd_silent_on);
						break;
					case 223:
						osd.ShowOsd(OsdForm.OsdImage.osd_silent_off);
						break;
					case 234:
						osd.ShowOsd(OsdForm.OsdImage.osd_3g_off);
						break;
					case 235:
						osd.ShowOsd(OsdForm.OsdImage.osd_3g_on);
						break;
					case 301:
						osd.ShowOsd(OsdForm.OsdImage.osd_flexiaccess_on);
						break;
					case 302:
						osd.ShowOsd(OsdForm.OsdImage.osd_flexiaccess_off);
						break;
					case 303:
						osd.ShowOsd(OsdForm.OsdImage.osd_gc_on);
						break;
					case 304:
						osd.ShowOsd(OsdForm.OsdImage.osd_gc_off);
						break;
					case 64:
						osd.ShowOsd(OsdForm.OsdImage.osd_fan_speed_AntiDustRuning);
						break;
					case 107:
						osd.ShowOsd(OsdForm.OsdImage.osd_fan_speed_Custom);
						Global.fan.Fn1_ChangeFanMode(6);
						break;
					case 106:
						osd.ShowOsd(OsdForm.OsdImage.osd_fan_speed_MaxQ);
						Global.fan.Fn1_ChangeFanMode(5);
						break;
					case 112:
						if (Global.features.GetPowerMode() == 0)
						{
							osd.ShowOsd(OsdForm.OsdImage.osd_fan_speed_silent);
						}
						else
						{
							osd.ShowOsd(OsdForm.OsdImage.osd_fan_speed_auto);
						}
						Global.fan.Fn1_ChangeFanMode(0);
						break;
					case 143:
						osd.ShowOsd(OsdForm.OsdImage.osd_fan_speed_max);
						Global.fan.Fn1_ChangeFanMode(1);
						break;
					case 186:
					{
						int num = E_Data;
						if (((num >> 7) & 1) == 1)
						{
							num &= 0x7F;
							Global.brightness.Write_Brightness(num);
						}
						Global.features.LoopBeeperStart();
						try
						{
							if (Global.features.PCbeep == 1)
							{
								CallingVariations.pc_beep_Mute(p1: false);
							}
							if (Global.features.SupportBATLowControl)
							{
								byte[] array = Global.dchu.Read_ECRAM(1361u, 1);
								bool flag = Convert.ToBoolean((array[0] >> 5) & 1);
								bool flag2 = Convert.ToBoolean((array[0] >> 4) & 1);
								if (flag | flag2)
								{
									Global.features.BatteryLowControl_Setting();
								}
							}
							break;
						}
						catch
						{
							break;
						}
					}
					case 187:
						Global.features.LoopBeeperStop();
						try
						{
							if (Global.features.PCbeep == 1)
							{
								CallingVariations.pc_beep_Mute(p1: true);
							}
							break;
						}
						catch
						{
							break;
						}
					case 59:
						Global.BAT_PowerStatus.UpdatePowerInfo();
						if (Global.BAT_PowerStatus.PowerLineStatus != PowerLineStatus.Online && !Global.features.BatteryUtilityRefresh)
						{
							Global.features.BatteryLowControl_Setting();
							Global.dchu.SetWMI(121, 44, 2u);
						}
						break;
					case 60:
						if (!Global.features.BatteryUtilityRefresh)
						{
							Global.features.BatteryLowControl_Restore();
							Global.dchu.SetWMI(121, 44, 3u);
						}
						break;
					case 215:
						if (Global.features.OLED_Panel)
						{
							Global.features.MonitorControl(status: false);
						}
						else if (!Global.features.DisableFnF2TouchPadHook)
						{
							DebugLog.WriteDbgLog2Inlog("clevofnkey^1ff");
						}
						break;
					case 96:
						Global.gpu.GPU_Turbo_off();
						DebugLog.WriteDbgLog2Outlog("GPU Turbo off");
						break;
					case 97:
						Global.gpu.Load_GPU_forFn_3(3);
						DebugLog.WriteDbgLog2Outlog("GPU Turbo on");
						break;
					case 72:
						osd.ShowOsd(OsdForm.OsdImage.osd_Fn_lock_disable);
						break;
					case 73:
						osd.ShowOsd(OsdForm.OsdImage.osd_Fn_lock_enable);
						break;
					case 78:
						Global.features.SetBrightnessFromWMI17(78);
						break;
					case 79:
						Global.features.SetBrightnessFromWMI17(79);
						break;
					case 48:
						Global.features.SetBrightnessFromWMI17(48);
						break;
					case 49:
						Global.features.SetBrightnessFromWMI17(49);
						break;
					case 50:
						Global.features.SetBrightnessFromWMI17(50);
						break;
					case 51:
						Global.features.SetBrightnessFromWMI17(51);
						break;
					case 52:
						Global.features.SetBrightnessFromWMI17(52);
						break;
					case 53:
						Global.features.SetBrightnessFromWMI17(53);
						break;
					case 54:
						Global.features.SetBrightnessFromWMI17(54);
						break;
					case 55:
						Global.features.SetBrightnessFromWMI17(55);
						break;
					case 56:
						Global.features.SetBrightnessFromWMI17(56);
						break;
					case 57:
						Global.KB.Change_ToggleRGBColor();
						DebugLog.WriteDbgLog2Outlog("clevofnkey^209");
						break;
					case 58:
						osd.ShowOsd(OsdForm.OsdImage.osd_fan_speed_Turbo);
						break;
					}
				}));
			}
			catch
			{
			}
		}

		private async void DefaultLaunch(string uriToLaunch)
		{
			Uri uri = new Uri(uriToLaunch);
			LauncherOptions val = new LauncherOptions();
			val.put_IgnoreAppUriHandlers(true);
			TaskAwaiter<bool> taskAwaiter = WindowsRuntimeSystemExtensions.GetAwaiter<bool>(Launcher.LaunchUriAsync(uri, val));
			if (!taskAwaiter.IsCompleted)
			{
				await taskAwaiter;
				TaskAwaiter<bool> taskAwaiter2 = default;
				taskAwaiter = taskAwaiter2;
			}
			taskAwaiter.GetResult();
		}

		private void LaunchApp(string appName)
		{
			string log = "";
			string text = "";
			if (appName.ToLower().Contains("cc30"))
			{
				log = "w_arg253^launchapp^CLEVOCO.ControlCenter3.0_6h6z29zh29qx0^yes^ControlCenter30";
				text = "ControlCenter30";
			}
			DebugLog.WriteDbgLog2Inlog(log);
			Thread.Sleep(1000);
			if (!Global.features.IsProcessExist(text) && text.Equals("ControlCenter30"))
			{
				DefaultLaunch("clevocc30:");
			}
		}

		protected override void WndProc(ref Message m)
		{
			try
			{
				if (m.Msg == 536)
				{
					if (m.WParam.ToInt32() == 4)
					{
						OnSleep();
					}
					if (m.WParam.ToInt32() == 18)
					{
						OnResume();
					}
				}
				if (m.WParam.ToInt32() == 32787 && Global.features.SupportModernStandby)
				{
					if (firstRegisterForPowerNotifications)
					{
						firstRegisterForPowerNotifications = false;
						return;
					}
					Type type = default(POWERBROADCAST_SETTING).GetType();
					POWERBROADCAST_SETTING pOWERBROADCAST_SETTING = (POWERBROADCAST_SETTING)m.GetLParam(type);
					if (pOWERBROADCAST_SETTING.PowerSetting == GUID_MONITOR_POWER_ON)
					{
						if (pOWERBROADCAST_SETTING.Data == 1)
						{
							OnResume();
						}
						else if (pOWERBROADCAST_SETTING.Data == 0)
						{
							OnSleep();
						}
					}
				}
				((Form)this).WndProc(ref m);
			}
			catch
			{
			}
		}

		private void Form1_FormClosing(object sender, FormClosingEventArgs e)
		{
			DebugLog.WriteDbgLog2Outlog("OnClosing");
			Global.KB.UpdateCurrentOverrideBootEffect();
			Global.KB.SetOverrideBootEffect(Global.KB.OverrideBootEffect);
			Process[] processesByName = Process.GetProcessesByName("pcc");
			for (int i = 0; i < processesByName.Length; i++)
			{
				Process processById = Process.GetProcessById(processesByName[i].Id);
				try
				{
					processById.Kill();
				}
				catch
				{
					processById.Kill();
				}
			}
			if (Global.features.SupportFlexikey)
			{
				Global.flexikey.Set_Flexikey_kb_status(0);
				Global.flexikey.Set_Flexikey_mouse_status(0);
				Global.features.FlexikeyInit();
				Global.features.SetKeybordMouseEnble(IsEnable: false);
			}
			DebugLog.WriteDbgLog2Outlog("OnClosing done");
		}

		private void SetupMenuItem()
		{
			//IL_03b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_03bf: Expected Obj, but got Unknown
			if (Global.features.GetUILanguageAutoDetect() == 1)
			{
				string text = CultureInfo.CurrentCulture.Name.ToLower();
				if (text.Contains("es-"))
				{
					text = "es";
				}
				if (text.Contains("de-"))
				{
					text = "de";
				}
				if (text.Contains("it-"))
				{
					text = "it";
				}
				if (text.Contains("ja-"))
				{
					text = ((Global.features.CustomerID != 5) ? "ja" : "ja-ep");
				}
				if (text.Contains("ko-"))
				{
					text = "ko";
				}
				if (text.Contains("ru-"))
				{
					text = "ru";
				}
				int num = 0;
				Global.features.SetUILanguage((byte)(text switch
				{
					"en-us" => 1u, 
					"en-gb" => 2u, 
					"es" => 3u, 
					"de" => 4u, 
					"it" => 5u, 
					"ja" => 6u, 
					"ko" => 7u, 
					"zh-cn" => 8u, 
					"zh-tw" => 9u, 
					"fr-fr" => 10u, 
					"fr-ca" => 11u, 
					"pt-br" => 12u, 
					"pt-pt" => 13u, 
					"tr-tr" => 14u, 
					"th-th" => 15u, 
					"vi-vn" => 16u, 
					"ru" => 17u, 
					"ja-ep" => 18u, 
					_ => 1u, 
				}));
			}
			CleDef.UI_Language uILanguage = (CleDef.UI_Language)Global.features.GetUILanguage();
			foreach (ToolStripMenuItem item in (ArrangedElementCollection)((ToolStripDropDownItem)toolStripMenuItem_language).DropDownItems)
			{
				ToolStripMenuItem val = item;
				if (uILanguage.ToString() == ((ToolStripItem)val).Tag.ToString())
				{
					((ToolStripItem)val).Image = (Image)(object)Resources.ic_check;
				}
				else
				{
					((ToolStripItem)val).Image = null;
				}
			}
			if (Global.features.GetShowOSD() == 1)
			{
				((ToolStripItem)oSDToolStripMenuItem1).Image = (Image)(object)Resources.ic_check;
				osd.IsSupportOSD = true;
			}
			else
			{
				((ToolStripItem)oSDToolStripMenuItem1).Image = null;
				osd.IsSupportOSD = false;
			}
			if (Global.features.SupportMSHybrid_dGPUSwicth)
			{
				byte[] array = Global.dchu.ReadAppSettings(0, 0, 4);
				if (array[0] == 133 && array[1] == 80)
				{
					((ToolStripItem)toolStripSeparator4).Visible = false;
					((ToolStripItem)mSHybridToolStripMenuItem).Visible = false;
					((ToolStripItem)discreteToolStripMenuItem).Visible = false;
					((ToolStripItem)toolStripMenuGPUSwitch).Visible = false;
					return;
				}
				if (Global.dchu.GetWMI(84) == 1)
				{
					((ToolStripItem)discreteToolStripMenuItem).Image = (Image)(object)Resources.ic_check;
					((ToolStripItem)mSHybridToolStripMenuItem).Image = null;
				}
				else
				{
					((ToolStripItem)discreteToolStripMenuItem).Image = null;
					((ToolStripItem)mSHybridToolStripMenuItem).Image = (Image)(object)Resources.ic_check;
				}
			}
			else
			{
				((ToolStripItem)toolStripSeparator4).Visible = false;
				((ToolStripItem)mSHybridToolStripMenuItem).Visible = false;
				((ToolStripItem)discreteToolStripMenuItem).Visible = false;
				((ToolStripItem)toolStripMenuGPUSwitch).Visible = false;
			}
			if (Global.features.SupportBatterySaverSetting)
			{
				((ToolStripItem)batterySaveToolStripMenuItem).Visible = true;
				if (Global.features.GetBatterySaver_Status() == 1)
				{
					((ToolStripItem)enableToolStripMenuItem).Image = (Image)(object)Resources.ic_check;
					((ToolStripItem)disableToolStripMenuItem).Image = null;
				}
				else
				{
					((ToolStripItem)enableToolStripMenuItem).Image = null;
					((ToolStripItem)disableToolStripMenuItem).Image = (Image)(object)Resources.ic_check;
				}
			}
		}

		private void lang_click(object sender, EventArgs e)
		{
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Expected Obj, but got Unknown
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			Global.features.SetUILanguageAutoDetect(0);
			CleDef.UI_Language uILanguage = CleDef.UI_Language.system;
			ToolStripMenuItem val = (ToolStripMenuItem)sender;
			foreach (CleDef.UI_Language value in Enum.GetValues(typeof(CleDef.UI_Language)))
			{
				if (value.ToString() == ((ToolStripItem)val).Tag.ToString())
				{
					uILanguage = value;
					break;
				}
			}
			foreach (ToolStripMenuItem item in (ArrangedElementCollection)((ToolStripDropDownItem)toolStripMenuItem_language).DropDownItems)
			{
				item.Checked = false;
				((ToolStripItem)item).Image = null;
			}
			((ToolStripItem)val).Image = (Image)(object)Resources.ic_check;
			Global.features.SetUILanguage((byte)uILanguage);
			SetupMenuItem();
			UpdateLanguage();
			DebugLog.WriteDbgLog2Outlog("clevofnkey^102");
		}

		private void Mode_click(object sender, EventArgs e)
		{
			//IL_0003: Unknown result type (might be due to invalid IL or missing references)
			//IL_0009: Expected Obj, but got Unknown
			CleDef.ModeType modeType = CleDef.ModeType.quiet;
			ToolStripMenuItem val = (ToolStripMenuItem)sender;
			if (((ToolStripItem)val).Name == "toolStripMenuItem_quiet")
			{
				modeType = CleDef.ModeType.quiet;
			}
			else if (((ToolStripItem)val).Name == "toolStripMenuItem_pwrsaving")
			{
				modeType = CleDef.ModeType.pwrsaving;
			}
			if (((ToolStripItem)val).Name == "toolStripMenuItem_performance")
			{
				modeType = CleDef.ModeType.performance;
			}
			else if (((ToolStripItem)val).Name == "toolStripMenuItem_entertainment")
			{
				modeType = CleDef.ModeType.entertainment;
			}
			Global.features.ACMode_PowerMode = (byte)modeType;
			ChangePowerMode(modeType);
		}

		private void ChangePowerMode(CleDef.ModeType type)
		{
			new Thread(OnChangePowerMode).Start(type);
		}

		private void OnChangePowerMode(object a)
		{
			CleDef.ModeType modeType = (CleDef.ModeType)a;
			Global.features.SetPowerMode((byte)modeType);
			if (After_Resume)
			{
				After_Resume = false;
			}
			else
			{
				Global.gpu.Load_GPU_forFn_3((byte)modeType);
			}
			DebugLog.WriteDbgLog2Outlog("Set PowerMode: " + modeType);
			if (!Global.features.SupportHW_P_state)
			{
				if (modeType == CleDef.ModeType.entertainment || modeType == CleDef.ModeType.quiet)
				{
					Global.features.SetEnergyStarMode(2u);
				}
				if (modeType == CleDef.ModeType.performance)
				{
					Global.features.SetEnergyStarMode(0u);
				}
				if (modeType == CleDef.ModeType.pwrsaving)
				{
					Global.features.SetEnergyStarMode(1u);
				}
			}
			((ToolStripItem)toolStripMenuItem_entertainment).Image = null;
			((ToolStripItem)toolStripMenuItem_performance).Image = null;
			((ToolStripItem)toolStripMenuItem_pwrsaving).Image = null;
			((ToolStripItem)toolStripMenuItem_quiet).Image = null;
			switch (modeType)
			{
			case CleDef.ModeType.quiet:
				((ToolStripItem)toolStripMenuItem_quiet).Image = (Image)(object)Resources.ic_check;
				notifyIcon1.Icon = Resources.logo_quiet;
				if (Global.features.SupportPowerModeBit)
				{
					if (Global.features.SupportPowerModeBit_Performance)
					{
						NextMode = 2;
					}
					else if (Global.features.SupportPowerModeBit_Entertainment)
					{
						NextMode = 3;
					}
					else if (Global.features.SupportPowerModeBit_PowerSaving)
					{
						NextMode = 1;
					}
				}
				else
				{
					NextMode = 2;
				}
				if (Global.features.SupportASPMControl)
				{
					CallingVariations.Set_ASPMEx(Global.QuietMode.ASPM_AC, 1);
					CallingVariations.Set_ASPMEx(Global.QuietMode.ASPM_DC, 0);
					DebugLog.WriteDbgLog2Outlog("ASPM AC=" + Global.QuietMode.ASPM_AC + " DC=" + Global.QuietMode.ASPM_DC);
				}
				else if (Global.features.SupportDisablePCIE_ASPM)
				{
					CallingVariations.Set_ASPM(2);
				}
				if (Global.features.ClevoID == 20720 || Global.features.ClevoID == 20724)
				{
					CallingVariations.SetActivePowerPlanGUID(guidBalance);
					CallingVariations.SetACCriticalBatteryDoNothing();
					CallingVariations.Set_ASPMEx(2, 1);
					CallingVariations.Set_ASPMEx(2, 0);
				}
				CallingVariations.ReloadActivePowerPlan();
				break;
			case CleDef.ModeType.pwrsaving:
				((ToolStripItem)toolStripMenuItem_pwrsaving).Image = (Image)(object)Resources.ic_check;
				notifyIcon1.Icon = Resources.logo_powersaving;
				if (Global.features.SupportPowerModeBit)
				{
					if (Global.features.SupportPowerModeBit_Quite)
					{
						NextMode = 0;
					}
					else if (Global.features.SupportPowerModeBit_Performance)
					{
						NextMode = 2;
					}
					else if (Global.features.SupportPowerModeBit_Entertainment)
					{
						NextMode = 3;
					}
				}
				else
				{
					NextMode = 0;
				}
				if (Global.features.SupportASPMControl)
				{
					CallingVariations.Set_ASPMEx(Global.PwrsavingeMode.ASPM_AC, 1);
					CallingVariations.Set_ASPMEx(Global.PwrsavingeMode.ASPM_DC, 0);
					DebugLog.WriteDbgLog2Outlog("ASPM AC=" + Global.PwrsavingeMode.ASPM_AC + " DC=" + Global.PwrsavingeMode.ASPM_DC);
				}
				else if (Global.features.SupportDisablePCIE_ASPM)
				{
					CallingVariations.Set_ASPM(2);
				}
				if (Global.features.ClevoID == 20720 || Global.features.ClevoID == 20724)
				{
					CallingVariations.SetActivePowerPlanGUID(guidPowerSaver);
					CallingVariations.SetACCriticalBatteryDoNothing();
					CallingVariations.Set_ASPMEx(2, 1);
					CallingVariations.Set_ASPMEx(2, 0);
				}
				CallingVariations.ReloadActivePowerPlan();
				break;
			case CleDef.ModeType.performance:
				((ToolStripItem)toolStripMenuItem_performance).Image = (Image)(object)Resources.ic_check;
				notifyIcon1.Icon = Resources.logo_performance;
				if (Global.features.SupportPowerModeBit)
				{
					if (Global.features.SupportPowerModeBit_Entertainment)
					{
						NextMode = 3;
					}
					else if (Global.features.SupportPowerModeBit_PowerSaving)
					{
						NextMode = 1;
					}
					else if (Global.features.SupportPowerModeBit_Quite)
					{
						NextMode = 0;
					}
				}
				else
				{
					NextMode = 3;
				}
				if (Global.features.SupportASPMControl)
				{
					CallingVariations.Set_ASPMEx(Global.PerformanceMode.ASPM_AC, 1);
					CallingVariations.Set_ASPMEx(Global.PerformanceMode.ASPM_DC, 0);
					DebugLog.WriteDbgLog2Outlog("ASPM AC=" + Global.PerformanceMode.ASPM_AC + " DC=" + Global.PerformanceMode.ASPM_DC);
				}
				else if (Global.features.SupportDisablePCIE_ASPM)
				{
					CallingVariations.Set_ASPM(0);
				}
				if (Global.features.ClevoID == 20720)
				{
					CallingVariations.SetActivePowerPlanGUID(guidBalance);
					CallingVariations.SetACCriticalBatteryDoNothing();
					if (Global.features.SupportDisablePCIE_ASPM)
					{
						CallingVariations.Set_ASPMEx(0, 1);
					}
					else
					{
						CallingVariations.Set_ASPMEx(2, 1);
					}
					CallingVariations.Set_ASPMEx(2, 0);
				}
				else if (Global.features.ClevoID == 20724)
				{
					CallingVariations.SetActivePowerPlanGUID(guidBalance);
					CallingVariations.SetACCriticalBatteryDoNothing();
					CallingVariations.Set_ASPM(0);
				}
				CallingVariations.ReloadActivePowerPlan();
				break;
			case CleDef.ModeType.entertainment:
				((ToolStripItem)toolStripMenuItem_entertainment).Image = (Image)(object)Resources.ic_check;
				notifyIcon1.Icon = Resources.logo_entertainment;
				if (Global.features.SupportPowerModeBit)
				{
					if (Global.features.SupportPowerModeBit_PowerSaving)
					{
						NextMode = 1;
					}
					else if (Global.features.SupportPowerModeBit_Quite)
					{
						NextMode = 0;
					}
					else if (Global.features.SupportPowerModeBit_Performance)
					{
						NextMode = 2;
					}
				}
				else
				{
					NextMode = 1;
				}
				if (Global.features.SupportASPMControl)
				{
					CallingVariations.Set_ASPMEx(Global.EntertainmentMode.ASPM_AC, 1);
					CallingVariations.Set_ASPMEx(Global.EntertainmentMode.ASPM_DC, 0);
					DebugLog.WriteDbgLog2Outlog("ASPM AC=" + Global.EntertainmentMode.ASPM_AC + " DC=" + Global.EntertainmentMode.ASPM_DC);
				}
				else if (Global.features.SupportDisablePCIE_ASPM)
				{
					CallingVariations.Set_ASPM(2);
				}
				if (Global.features.ClevoID == 20720)
				{
					CallingVariations.SetActivePowerPlanGUID(guidBalance);
					CallingVariations.SetACCriticalBatteryDoNothing();
					CallingVariations.Set_ASPMEx(2, 0);
					CallingVariations.Set_ASPMEx(2, 1);
				}
				else if (Global.features.ClevoID == 20724)
				{
					CallingVariations.SetActivePowerPlanGUID(guidBalance);
					CallingVariations.SetACCriticalBatteryDoNothing();
					CallingVariations.Set_ASPM(0);
				}
				CallingVariations.ReloadActivePowerPlan();
				break;
			}
			if (Global.features.ClevoID == 20720 || Global.features.ClevoID == 20724)
			{
				Global.features.AMD_PPT_Now = 999u;
				Global.features.AMD_TDC_Now = 999u;
				Global.features.AMD_EDC_Now = 999u;
				Global.features.RestoreAMD_PowerConsumption();
				CallingVariations.SetLowBatteryLevel(15);
				CallingVariations.SetCriticalBatteryLevel(10);
				CallingVariations.SetReservelBatteryLevel(12);
				CallingVariations.ReloadActivePowerPlan();
			}
			Global.fan.Load_FanMode_forFn_3((byte)modeType);
			if (After_RestartResume)
			{
				Global.fan.KeepFanMode((byte)modeType);
				After_RestartResume = false;
			}
			DebugLog.WriteDbgLog2Outlog("clevofnkey^202");
			if (Global.fnKeyStatus != Global.FnKeyStatus.Init)
			{
				if (Global.features.SupportCPUOC_WMI16Bit6 && Global.features.ClevoID == 30485)
				{
					Global.features.SetXTU2_0();
				}
				else if (Global.features.SupportCPUOC_WMI16Bit6 && Global.features.SupportCPUOC_WMI122Bit23)
				{
					Global.features.SetXTU1_0();
				}
				Global.features.SetPanelRefreshRate();
			}
		}

		private void oSDToolStripMenuItem1_Click(object sender, EventArgs e)
		{
			if (Global.features.GetShowOSD() == 0)
			{
				((ToolStripItem)oSDToolStripMenuItem1).Image = (Image)(object)Resources.ic_check;
				Global.features.SetShowOSD(1);
				osd.IsSupportOSD = true;
			}
			else
			{
				((ToolStripItem)oSDToolStripMenuItem1).Image = null;
				Global.features.SetShowOSD(0);
				osd.IsSupportOSD = false;
			}
		}

		private void notifyIcon1_MouseClick(object sender, MouseEventArgs e)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Invalid comparison between Unknown and I4
			if ((int)e.Button != 2097152 && Global.features.SupportUWPAppsflags != 0)
			{
				LaunchApp("clevocc30");
			}
		}

		private void UpdateLanguage()
		{
			if (Global.features.SupportPowerModeBit && Global.features.SupportPowerModeUI_ID == 1)
			{
				((ToolStripItem)toolStripMenuItem_entertainment).Text = Global.features.TranslationLanguage("_Balanced");
			}
			else
			{
				((ToolStripItem)toolStripMenuItem_entertainment).Text = Global.features.TranslationLanguage("_Entertainment");
			}
			((ToolStripItem)toolStripMenuItem_pwrsaving).Text = Global.features.TranslationLanguage("_PowerSaving");
			((ToolStripItem)toolStripMenuItem_quiet).Text = Global.features.TranslationLanguage("_Quiet");
			((ToolStripItem)toolStripMenuItem_performance).Text = Global.features.TranslationLanguage("_Performance");
			((ToolStripItem)toolStripMenuItem_language).Text = Global.features.TranslationLanguage("_language");
			((ToolStripItem)toolStripMenuItem1).Text = Global.features.TranslationLanguage("_OpenCC30");
		}

		private void toolStripMenuItem1_Click(object sender, EventArgs e)
		{
			LaunchApp("clevocc30");
		}

		private void XTU_timer_Tick(object sender, EventArgs e)
		{
			XTU_timer.Stop();
			try
			{
				if (!Global.features.SetXTUService(1))
				{
					DebugLog.WriteDbgLog2Outlog("FnKey, Set XTU Error");
					return;
				}
				Global.features.CheckAndExecuteCPUOC_Background();
				if (Global.features.ClevoID == 30485)
				{
					Global.features.XTUTimerTick2_0();
				}
				else
				{
					Global.features.XTUTimerTick1_0();
				}
			}
			catch
			{
				DebugLog.WriteDbgLog2Outlog("FnKey, Set XTU Error");
			}
		}

		private string getOpenClipboardWindowText()
		{
			IntPtr openClipboardWindow = GetOpenClipboardWindow();
			StringBuilder stringBuilder = new StringBuilder(501);
			GetWindowText(openClipboardWindow.ToInt32(), stringBuilder, 500);
			return stringBuilder.ToString();
		}

		private void mSHybridToolStripMenuItem_Click(object sender, EventArgs e)
		{
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Invalid comparison between Unknown and I4
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			discreteToolStripMenuItem.Checked = false;
			mSHybridToolStripMenuItem.Checked = false;
			string text = ((ToolStripItem)(ToolStripMenuItem)sender).Text;
			if (!(text == "MSHybrid"))
			{
				if (text == "Discrete")
				{
					((ToolStripItem)discreteToolStripMenuItem).Image = (Image)(object)Resources.ic_check;
					((ToolStripItem)mSHybridToolStripMenuItem).Image = null;
					Global.features.GPUSwitch(1);
				}
			}
			else
			{
				((ToolStripItem)discreteToolStripMenuItem).Image = null;
				((ToolStripItem)mSHybridToolStripMenuItem).Image = (Image)(object)Resources.ic_check;
				Global.features.GPUSwitch(0);
			}
			((ToolStripItem)discreteToolStripMenuItem).Image = (Image)(object)Resources.ic_check;
			((ToolStripItem)mSHybridToolStripMenuItem).Image = null;
			UserDiag userDiag = new UserDiag();
			try
			{
				DialogResult val = ((Form)userDiag).ShowDialog();
				if ((int)val == 1)
				{
					Process.Start("shutdown.exe", "-f -r -t 0");
				}
				else
				{
					_ = 2;
				}
			}
			finally
			{
				((IDisposable)userDiag)?.Dispose();
			}
		}

		private void UpdatePowerModeUI(byte amdMode)
		{
			new Thread(OnUpdatePowerModeUI).Start(amdMode);
		}

		private void OnUpdatePowerModeUI(object a)
		{
			if ((byte)a == 1)
			{
				((ToolStripItem)toolStripMenuItem_entertainment).Enabled = false;
				((ToolStripItem)toolStripMenuItem_performance).Enabled = false;
				((ToolStripItem)toolStripMenuItem_pwrsaving).Enabled = false;
				((ToolStripItem)toolStripMenuItem_quiet).Enabled = false;
				Global.features.SupportPowerMode = false;
			}
			else
			{
				((ToolStripItem)toolStripMenuItem_entertainment).Enabled = true;
				((ToolStripItem)toolStripMenuItem_performance).Enabled = true;
				((ToolStripItem)toolStripMenuItem_pwrsaving).Enabled = true;
				((ToolStripItem)toolStripMenuItem_quiet).Enabled = true;
				Global.features.SupportPowerMode = true;
			}
		}

		private static void NHxxACAF_EC_PROC_HOT_65()
		{
			Global.features.AMD_PPT_Now = 0u;
			Global.features.AMD_TDC_Now = 0u;
			Global.features.AMD_EDC_Now = 0u;
			if (SystemInformation.PowerStatus.BatteryLifePercent * 100f > 51f)
			{
				Global.features.SetAMD_PowerConsumption(Global.features.clevo_AMD_Mode.DC);
			}
			else
			{
				Global.features.SetAMD_PowerConsumption(Global.features.clevo_AMD_Mode.DC1);
			}
		}

		private static void NHxxACAF_TotalPower_Release_66()
		{
			if (!Global.features.AMD_TotalPower_Limit && !Global.features.AMD_Thermal_Limit)
			{
				Global.features.RestoreAMD_PowerConsumption();
				DebugLog.WriteDbgLog2Outlog("Release TotoalPowerLimit");
			}
			else if (!Global.features.AMD_TotalPower_Limit && Global.features.AMD_Thermal_Limit)
			{
				Global.features.SetAMD_PowerConsumption(Global.features.clevo_AMD_Mode.Thermal_1);
			}
			else if (Global.features.AMD_TotalPower_Limit && !Global.features.AMD_Thermal_Limit)
			{
				Global.features.SetAMD_PowerConsumption(Global.features.clevo_AMD_Mode.TotalPower_1);
			}
		}

		private static void NHxxACAF_Thermal_Event_Release_Release_67()
		{
			if (!Global.features.AMD_TotalPower_Limit && !Global.features.AMD_Thermal_Limit)
			{
				Global.features.RestoreAMD_PowerConsumption();
				DebugLog.WriteDbgLog2Outlog("Release ThermalLimit");
			}
		}

		private static void NHxxACAF_Thermal_Limit_68()
		{
			Global.features.SetAMD_PowerConsumption(Global.features.clevo_AMD_Mode.Thermal_1);
			Global.features.AMD_Thermal_Limit = true;
			DebugLog.WriteDbgLog2Outlog("Get ThermalLimit");
		}

		private void batterySave_enableToolStripMenuItem_Click(object sender, EventArgs e)
		{
			Global.features.SetBatterySaver_Status(1);
			((ToolStripItem)enableToolStripMenuItem).Image = (Image)(object)Resources.ic_check;
			((ToolStripItem)disableToolStripMenuItem).Image = null;
		}

		private void batterySave_disableToolStripMenuItem_Click(object sender, EventArgs e)
		{
			Global.features.SetBatterySaver_Status(0);
			((ToolStripItem)enableToolStripMenuItem).Image = null;
			((ToolStripItem)disableToolStripMenuItem).Image = (Image)(object)Resources.ic_check;
		}

		protected override void Dispose(bool disposing)
		{
			if (disposing && components != null)
			{
				components.Dispose();
			}
			((Form)this).Dispose(disposing);
		}

		private void InitializeComponent()
		{
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Expected Obj, but got Unknown
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Expected Obj, but got Unknown
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Expected Obj, but got Unknown
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Expected Obj, but got Unknown
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Expected Obj, but got Unknown
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Expected Obj, but got Unknown
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Expected Obj, but got Unknown
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Expected Obj, but got Unknown
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Expected Obj, but got Unknown
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Expected Obj, but got Unknown
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Expected Obj, but got Unknown
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Expected Obj, but got Unknown
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Expected Obj, but got Unknown
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Expected Obj, but got Unknown
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Expected Obj, but got Unknown
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Expected Obj, but got Unknown
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Expected Obj, but got Unknown
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Expected Obj, but got Unknown
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Expected Obj, but got Unknown
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fd: Expected Obj, but got Unknown
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Expected Obj, but got Unknown
			//IL_0109: Unknown result type (might be due to invalid IL or missing references)
			//IL_0113: Expected Obj, but got Unknown
			//IL_0114: Unknown result type (might be due to invalid IL or missing references)
			//IL_011e: Expected Obj, but got Unknown
			//IL_011f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0129: Expected Obj, but got Unknown
			//IL_012a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0134: Expected Obj, but got Unknown
			//IL_0135: Unknown result type (might be due to invalid IL or missing references)
			//IL_013f: Expected Obj, but got Unknown
			//IL_0140: Unknown result type (might be due to invalid IL or missing references)
			//IL_014a: Expected Obj, but got Unknown
			//IL_014b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0155: Expected Obj, but got Unknown
			//IL_0156: Unknown result type (might be due to invalid IL or missing references)
			//IL_0160: Expected Obj, but got Unknown
			//IL_0161: Unknown result type (might be due to invalid IL or missing references)
			//IL_016b: Expected Obj, but got Unknown
			//IL_016c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0176: Expected Obj, but got Unknown
			//IL_0177: Unknown result type (might be due to invalid IL or missing references)
			//IL_0181: Expected Obj, but got Unknown
			//IL_0182: Unknown result type (might be due to invalid IL or missing references)
			//IL_018c: Expected Obj, but got Unknown
			//IL_018d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0197: Expected Obj, but got Unknown
			//IL_0198: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a2: Expected Obj, but got Unknown
			//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ad: Expected Obj, but got Unknown
			//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01be: Expected Obj, but got Unknown
			//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cf: Expected Obj, but got Unknown
			//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e0: Expected Obj, but got Unknown
			//IL_0201: Unknown result type (might be due to invalid IL or missing references)
			//IL_020b: Expected Obj, but got Unknown
			//IL_1065: Unknown result type (might be due to invalid IL or missing references)
			//IL_106f: Expected Obj, but got Unknown
			//IL_108c: Unknown result type (might be due to invalid IL or missing references)
			//IL_1096: Expected Obj, but got Unknown
			//IL_10ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_113c: Unknown result type (might be due to invalid IL or missing references)
			//IL_1146: Expected Obj, but got Unknown
			components = new Container();
			ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof(Form1));
			ComboKeysMenu = new ContextMenuStrip(components);
			batterySaveToolStripMenuItem = new ToolStripMenuItem();
			enableToolStripMenuItem = new ToolStripMenuItem();
			disableToolStripMenuItem = new ToolStripMenuItem();
			toolStripMenuGPUSwitch = new ToolStripMenuItem();
			mSHybridToolStripMenuItem = new ToolStripMenuItem();
			discreteToolStripMenuItem = new ToolStripMenuItem();
			toolStripSeparator4 = new ToolStripSeparator();
			toolStripMenuItem1 = new ToolStripMenuItem();
			toolStripSeparator3 = new ToolStripSeparator();
			toolStripMenuItem_quiet = new ToolStripMenuItem();
			toolStripMenuItem_pwrsaving = new ToolStripMenuItem();
			toolStripMenuItem_performance = new ToolStripMenuItem();
			toolStripMenuItem_entertainment = new ToolStripMenuItem();
			toolStripSeparator2 = new ToolStripSeparator();
			oSDToolStripMenuItem1 = new ToolStripMenuItem();
			toolStripSeparator1 = new ToolStripSeparator();
			toolStripMenuItem_language = new ToolStripMenuItem();
			en_us = new ToolStripMenuItem();
			en_gb = new ToolStripMenuItem();
			zh_tw = new ToolStripMenuItem();
			zh_cn = new ToolStripMenuItem();
			fr_fr = new ToolStripMenuItem();
			fr_ca = new ToolStripMenuItem();
			de = new ToolStripMenuItem();
			it = new ToolStripMenuItem();
			ja = new ToolStripMenuItem();
			pt_pt = new ToolStripMenuItem();
			pt_br = new ToolStripMenuItem();
			es = new ToolStripMenuItem();
			ko = new ToolStripMenuItem();
			tr_tr = new ToolStripMenuItem();
			th_th = new ToolStripMenuItem();
			ru_ru = new ToolStripMenuItem();
			vi_vn = new ToolStripMenuItem();
			ja_ep = new ToolStripMenuItem();
			notifyIcon1 = new NotifyIcon(components);
			XTU_timer = new Timer(components);
			DoResume = new Timer(components);
			((Control)ComboKeysMenu).SuspendLayout();
			((Control)this).SuspendLayout();
			((Control)ComboKeysMenu).Font = new Font("Segoe UI", 9f);
			((ToolStrip)ComboKeysMenu).ImageScalingSize = new Size(40, 40);
			((ToolStrip)ComboKeysMenu).Items.AddRange(new ToolStripItem[13]
			{
				(ToolStripItem)batterySaveToolStripMenuItem,
				(ToolStripItem)toolStripMenuGPUSwitch,
				(ToolStripItem)toolStripSeparator4,
				(ToolStripItem)toolStripMenuItem1,
				(ToolStripItem)toolStripSeparator3,
				(ToolStripItem)toolStripMenuItem_quiet,
				(ToolStripItem)toolStripMenuItem_pwrsaving,
				(ToolStripItem)toolStripMenuItem_performance,
				(ToolStripItem)toolStripMenuItem_entertainment,
				(ToolStripItem)toolStripSeparator2,
				(ToolStripItem)oSDToolStripMenuItem1,
				(ToolStripItem)toolStripSeparator1,
				(ToolStripItem)toolStripMenuItem_language
			});
			((ToolStripDropDownMenu)ComboKeysMenu).LayoutStyle = (ToolStripLayoutStyle)2;
			((Control)ComboKeysMenu).Name = "langMenu";
			((Control)ComboKeysMenu).Size = new Size(413, 515);
			((Control)ComboKeysMenu).Text = "Language";
			((ToolStripDropDownItem)batterySaveToolStripMenuItem).DropDownItems.AddRange(new ToolStripItem[2]
			{
				(ToolStripItem)enableToolStripMenuItem,
				(ToolStripItem)disableToolStripMenuItem
			});
			((ToolStripItem)batterySaveToolStripMenuItem).Name = "batterySaveToolStripMenuItem";
			((ToolStripItem)batterySaveToolStripMenuItem).Size = new Size(412, 48);
			((ToolStripItem)batterySaveToolStripMenuItem).Text = "Battery Save";
			((ToolStripItem)batterySaveToolStripMenuItem).Visible = false;
			((ToolStripItem)enableToolStripMenuItem).Name = "enableToolStripMenuItem";
			((ToolStripItem)enableToolStripMenuItem).Size = new Size(448, 54);
			((ToolStripItem)enableToolStripMenuItem).Text = "Enable";
			((ToolStripItem)enableToolStripMenuItem).Click += batterySave_enableToolStripMenuItem_Click;
			((ToolStripItem)disableToolStripMenuItem).Name = "disableToolStripMenuItem";
			((ToolStripItem)disableToolStripMenuItem).Size = new Size(448, 54);
			((ToolStripItem)disableToolStripMenuItem).Text = "Disable";
			((ToolStripItem)disableToolStripMenuItem).Click += batterySave_disableToolStripMenuItem_Click;
			((ToolStripDropDownItem)toolStripMenuGPUSwitch).DropDownItems.AddRange(new ToolStripItem[2]
			{
				(ToolStripItem)mSHybridToolStripMenuItem,
				(ToolStripItem)discreteToolStripMenuItem
			});
			((ToolStripItem)toolStripMenuGPUSwitch).Name = "toolStripMenuGPUSwitch";
			((ToolStripItem)toolStripMenuGPUSwitch).Size = new Size(412, 48);
			((ToolStripItem)toolStripMenuGPUSwitch).Text = "GPU Switch";
			mSHybridToolStripMenuItem.CheckOnClick = true;
			((ToolStripItem)mSHybridToolStripMenuItem).ImageScaling = (ToolStripItemImageScaling)0;
			((ToolStripItem)mSHybridToolStripMenuItem).Name = "mSHybridToolStripMenuItem";
			((ToolStripItem)mSHybridToolStripMenuItem).Size = new Size(448, 54);
			((ToolStripItem)mSHybridToolStripMenuItem).Text = "MSHybrid";
			((ToolStripItem)mSHybridToolStripMenuItem).Click += mSHybridToolStripMenuItem_Click;
			((ToolStripItem)discreteToolStripMenuItem).ImageScaling = (ToolStripItemImageScaling)0;
			((ToolStripItem)discreteToolStripMenuItem).Name = "discreteToolStripMenuItem";
			((ToolStripItem)discreteToolStripMenuItem).Size = new Size(448, 54);
			((ToolStripItem)discreteToolStripMenuItem).Text = "Discrete";
			((ToolStripItem)discreteToolStripMenuItem).Click += mSHybridToolStripMenuItem_Click;
			((ToolStripItem)toolStripSeparator4).Name = "toolStripSeparator4";
			((ToolStripItem)toolStripSeparator4).Size = new Size(409, 6);
			((ToolStripItem)toolStripMenuItem1).Name = "toolStripMenuItem1";
			((ToolStripItem)toolStripMenuItem1).Size = new Size(412, 48);
			((ToolStripItem)toolStripMenuItem1).Text = "Open ControlCenter 3.0";
			((ToolStripItem)toolStripMenuItem1).Click += toolStripMenuItem1_Click;
			((ToolStripItem)toolStripSeparator3).Name = "toolStripSeparator3";
			((ToolStripItem)toolStripSeparator3).Size = new Size(409, 6);
			((ToolStripItem)toolStripMenuItem_quiet).ImageScaling = (ToolStripItemImageScaling)0;
			((ToolStripItem)toolStripMenuItem_quiet).Name = "toolStripMenuItem_quiet";
			((ToolStripItem)toolStripMenuItem_quiet).Size = new Size(412, 48);
			((ToolStripItem)toolStripMenuItem_quiet).Text = "Quiet";
			((ToolStripItem)toolStripMenuItem_quiet).Click += Mode_click;
			((ToolStripItem)toolStripMenuItem_pwrsaving).ImageScaling = (ToolStripItemImageScaling)0;
			((ToolStripItem)toolStripMenuItem_pwrsaving).Name = "toolStripMenuItem_pwrsaving";
			((ToolStripItem)toolStripMenuItem_pwrsaving).Size = new Size(412, 48);
			((ToolStripItem)toolStripMenuItem_pwrsaving).Text = "Power Saving";
			((ToolStripItem)toolStripMenuItem_pwrsaving).Click += Mode_click;
			((ToolStripItem)toolStripMenuItem_performance).ImageScaling = (ToolStripItemImageScaling)0;
			((ToolStripItem)toolStripMenuItem_performance).Name = "toolStripMenuItem_performance";
			((ToolStripItem)toolStripMenuItem_performance).Size = new Size(412, 48);
			((ToolStripItem)toolStripMenuItem_performance).Text = "Performance";
			((ToolStripItem)toolStripMenuItem_performance).Click += Mode_click;
			((ToolStripItem)toolStripMenuItem_entertainment).ImageScaling = (ToolStripItemImageScaling)0;
			((ToolStripItem)toolStripMenuItem_entertainment).Name = "toolStripMenuItem_entertainment";
			((ToolStripItem)toolStripMenuItem_entertainment).Size = new Size(412, 48);
			((ToolStripItem)toolStripMenuItem_entertainment).Text = "Entertainment";
			((ToolStripItem)toolStripMenuItem_entertainment).Click += Mode_click;
			((ToolStripItem)toolStripSeparator2).Name = "toolStripSeparator2";
			((ToolStripItem)toolStripSeparator2).Size = new Size(409, 6);
			((ToolStripItem)oSDToolStripMenuItem1).ImageScaling = (ToolStripItemImageScaling)0;
			((ToolStripItem)oSDToolStripMenuItem1).Name = "oSDToolStripMenuItem1";
			((ToolStripItem)oSDToolStripMenuItem1).Size = new Size(412, 48);
			((ToolStripItem)oSDToolStripMenuItem1).Text = "OSD";
			((ToolStripItem)oSDToolStripMenuItem1).Click += oSDToolStripMenuItem1_Click;
			((ToolStripItem)toolStripSeparator1).Name = "toolStripSeparator1";
			((ToolStripItem)toolStripSeparator1).Size = new Size(409, 6);
			((ToolStripDropDownItem)toolStripMenuItem_language).DropDownItems.AddRange(new ToolStripItem[18]
			{
				(ToolStripItem)en_us,
				(ToolStripItem)en_gb,
				(ToolStripItem)zh_tw,
				(ToolStripItem)zh_cn,
				(ToolStripItem)fr_fr,
				(ToolStripItem)fr_ca,
				(ToolStripItem)de,
				(ToolStripItem)it,
				(ToolStripItem)ja,
				(ToolStripItem)pt_pt,
				(ToolStripItem)pt_br,
				(ToolStripItem)es,
				(ToolStripItem)ko,
				(ToolStripItem)tr_tr,
				(ToolStripItem)th_th,
				(ToolStripItem)ru_ru,
				(ToolStripItem)vi_vn,
				(ToolStripItem)ja_ep
			});
			((ToolStripItem)toolStripMenuItem_language).Name = "toolStripMenuItem_language";
			((ToolStripItem)toolStripMenuItem_language).Size = new Size(412, 48);
			((ToolStripItem)toolStripMenuItem_language).Text = "Language";
			en_us.CheckOnClick = true;
			((ToolStripItem)en_us).ImageScaling = (ToolStripItemImageScaling)0;
			((ToolStripItem)en_us).Name = "en_us";
			((ToolStripItem)en_us).Size = new Size(592, 54);
			((ToolStripItem)en_us).Tag = "en_us";
			((ToolStripItem)en_us).Text = "English (United States)";
			((ToolStripItem)en_us).TextDirection = (ToolStripTextDirection)1;
			((ToolStripItem)en_us).Click += lang_click;
			((ToolStripItem)en_gb).ImageScaling = (ToolStripItemImageScaling)0;
			((ToolStripItem)en_gb).Name = "en_gb";
			((ToolStripItem)en_gb).Size = new Size(592, 54);
			((ToolStripItem)en_gb).Tag = "en_gb";
			((ToolStripItem)en_gb).Text = "English (United Kingdom)";
			((ToolStripItem)en_gb).Click += lang_click;
			((ToolStripItem)zh_tw).ImageScaling = (ToolStripItemImageScaling)0;
			((ToolStripItem)zh_tw).Name = "zh_tw";
			((ToolStripItem)zh_tw).Size = new Size(592, 54);
			((ToolStripItem)zh_tw).Tag = "zh_tw";
			((ToolStripItem)zh_tw).Text = "中文-繁體 (Chinese Traditional)";
			((ToolStripItem)zh_tw).Click += lang_click;
			((ToolStripItem)zh_cn).ImageScaling = (ToolStripItemImageScaling)0;
			((ToolStripItem)zh_cn).Name = "zh_cn";
			((ToolStripItem)zh_cn).Size = new Size(592, 54);
			((ToolStripItem)zh_cn).Tag = "zh_cn";
			((ToolStripItem)zh_cn).Text = "中文-简体 (Chinese Simplified)";
			((ToolStripItem)zh_cn).Click += lang_click;
			((ToolStripItem)fr_fr).ImageScaling = (ToolStripItemImageScaling)0;
			((ToolStripItem)fr_fr).Name = "fr_fr";
			((ToolStripItem)fr_fr).Size = new Size(592, 54);
			((ToolStripItem)fr_fr).Tag = "fr_fr";
			((ToolStripItem)fr_fr).Text = "français (France)";
			((ToolStripItem)fr_fr).Click += lang_click;
			((ToolStripItem)fr_ca).ImageScaling = (ToolStripItemImageScaling)0;
			((ToolStripItem)fr_ca).Name = "fr_ca";
			((ToolStripItem)fr_ca).Size = new Size(592, 54);
			((ToolStripItem)fr_ca).Tag = "fr_ca";
			((ToolStripItem)fr_ca).Text = "français (Canada)";
			((ToolStripItem)fr_ca).Click += lang_click;
			((ToolStripItem)de).ImageScaling = (ToolStripItemImageScaling)0;
			((ToolStripItem)de).Name = "de";
			((ToolStripItem)de).Size = new Size(592, 54);
			((ToolStripItem)de).Tag = "de";
			((ToolStripItem)de).Text = "Deutsch (German)";
			((ToolStripItem)de).Click += lang_click;
			((ToolStripItem)it).ImageScaling = (ToolStripItemImageScaling)0;
			((ToolStripItem)it).Name = "it";
			((ToolStripItem)it).Size = new Size(592, 54);
			((ToolStripItem)it).Tag = "it";
			((ToolStripItem)it).Text = "italiano (Italian)";
			((ToolStripItem)it).Click += lang_click;
			((ToolStripItem)ja).ImageScaling = (ToolStripItemImageScaling)0;
			((ToolStripItem)ja).Name = "ja";
			((ToolStripItem)ja).Size = new Size(592, 54);
			((ToolStripItem)ja).Tag = "ja";
			((ToolStripItem)ja).Text = "日本語 (Japanese)";
			((ToolStripItem)ja).Click += lang_click;
			((ToolStripItem)pt_pt).ImageScaling = (ToolStripItemImageScaling)0;
			((ToolStripItem)pt_pt).Name = "pt_pt";
			((ToolStripItem)pt_pt).Size = new Size(592, 54);
			((ToolStripItem)pt_pt).Tag = "pt_pt";
			((ToolStripItem)pt_pt).Text = "português (Portugal)";
			((ToolStripItem)pt_pt).Click += lang_click;
			((ToolStripItem)pt_br).ImageScaling = (ToolStripItemImageScaling)0;
			((ToolStripItem)pt_br).Name = "pt_br";
			((ToolStripItem)pt_br).Size = new Size(592, 54);
			((ToolStripItem)pt_br).Tag = "pt_br";
			((ToolStripItem)pt_br).Text = "Português (Brazil)";
			((ToolStripItem)pt_br).Click += lang_click;
			((ToolStripItem)es).ImageScaling = (ToolStripItemImageScaling)0;
			((ToolStripItem)es).Name = "es";
			((ToolStripItem)es).Size = new Size(592, 54);
			((ToolStripItem)es).Tag = "es";
			((ToolStripItem)es).Text = "Español (Spanish)";
			((ToolStripItem)es).Click += lang_click;
			((ToolStripItem)ko).ImageScaling = (ToolStripItemImageScaling)0;
			((ToolStripItem)ko).Name = "ko";
			((ToolStripItem)ko).Size = new Size(592, 54);
			((ToolStripItem)ko).Tag = "ko";
			((ToolStripItem)ko).Text = "한국어 (Korean)";
			((ToolStripItem)ko).Click += lang_click;
			((ToolStripItem)tr_tr).ImageScaling = (ToolStripItemImageScaling)0;
			((ToolStripItem)tr_tr).Name = "tr_tr";
			((ToolStripItem)tr_tr).Size = new Size(592, 54);
			((ToolStripItem)tr_tr).Tag = "tr_tr";
			((ToolStripItem)tr_tr).Text = "Türkçe (Turkish)";
			((ToolStripItem)tr_tr).Click += lang_click;
			((ToolStripItem)th_th).ImageScaling = (ToolStripItemImageScaling)0;
			((ToolStripItem)th_th).Name = "th_th";
			((ToolStripItem)th_th).Size = new Size(592, 54);
			((ToolStripItem)th_th).Tag = "th_th";
			((ToolStripItem)th_th).Text = "ไทย (Thai)";
			((ToolStripItem)th_th).Click += lang_click;
			((ToolStripItem)ru_ru).ImageScaling = (ToolStripItemImageScaling)0;
			((ToolStripItem)ru_ru).Name = "ru_ru";
			((ToolStripItem)ru_ru).Size = new Size(592, 54);
			((ToolStripItem)ru_ru).Tag = "ru";
			((ToolStripItem)ru_ru).Text = "русский (Russian)";
			((ToolStripItem)ru_ru).Click += lang_click;
			((ToolStripItem)vi_vn).ImageScaling = (ToolStripItemImageScaling)0;
			((ToolStripItem)vi_vn).Name = "vi_vn";
			((ToolStripItem)vi_vn).Size = new Size(592, 54);
			((ToolStripItem)vi_vn).Tag = "vi_vn";
			((ToolStripItem)vi_vn).Text = "Tiếng Việt (Vietnamese)";
			((ToolStripItem)vi_vn).Click += lang_click;
			((ToolStripItem)ja_ep).ImageScaling = (ToolStripItemImageScaling)0;
			((ToolStripItem)ja_ep).Name = "ja_ep";
			((ToolStripItem)ja_ep).Size = new Size(592, 54);
			((ToolStripItem)ja_ep).Tag = "ja_ep";
			((ToolStripItem)ja_ep).Text = "日本語 (Japanese)";
			((ToolStripItem)ja_ep).Visible = false;
			((ToolStripItem)ja_ep).Click += lang_click;
			notifyIcon1.Icon = (Icon)componentResourceManager.GetObject("notifyIcon1.Icon");
			notifyIcon1.Text = "Control Center 3.0";
			notifyIcon1.MouseClick += notifyIcon1_MouseClick;
			XTU_timer.Interval = 500;
			XTU_timer.Tick += XTU_timer_Tick;
			DoResume.Interval = 2000;
			DoResume.Tick += DoResume_Tick;
			((ContainerControl)this).AutoScaleMode = (AutoScaleMode)0;
			((Form)this).ClientSize = new Size(300, 50);
			((Form)this).Margin = new Padding(8);
			((Control)this).Name = "Form1";
			((Form)this).ShowIcon = false;
			((Form)this).ShowInTaskbar = false;
			((Control)this).Text = "FnKey";
			((Form)this).WindowState = (FormWindowState)1;
			((Form)this).FormClosing += Form1_FormClosing;
			((Form)this).Load += Form1_Load;
			((Control)ComboKeysMenu).ResumeLayout(false);
			((Control)this).ResumeLayout(false);
		}
	}
	public class General
	{
		private EventLog inlog;

		private EventLog outlog;

		private Class1 myKB_Hook;

		public General()
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Expected Obj, but got Unknown
			inlog = new EventLog();
			outlog = new EventLog();
			try
			{
				outlog.Source = "PowerBIOSServer_Out";
				outlog.Log = "OutLog";
				inlog.Source = "PowerBiosServerSource";
				inlog.Log = "PowerBiosServerLog";
			}
			catch (Exception ex)
			{
				outlog.WriteEntry(ex.Message);
			}
			myKB_Hook = new Class1();
			myKB_Hook.KeyPress += MyKB_Hook_KeyPress;
			myKB_Hook.Enable = true;
		}

		private void OnFirstRun()
		{
		}

		private void OnStart()
		{
		}

		private void OnSleep()
		{
		}

		private void OnResume()
		{
		}

		private void MyKB_Hook_KeyPress(object sender, EventArgs e)
		{
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			KeyboardEventArgs e2 = e as KeyboardEventArgs;
			if (e2.Status == 0)
			{
				uint num = (uint)e2.KeyValue;
				if (num >> 8 == 224)
				{
					num |= 0x80;
				}
				if (num != 0)
				{
					MessageBox.Show(num.ToString());
				}
			}
		}
	}
	internal class IniFile
	{
		private string Path;

		private string EXE = Assembly.GetExecutingAssembly().GetName().Name;

		[DllImport("kernel32", CharSet = CharSet.Unicode)]
		private static extern long WritePrivateProfileString(string Section, string Key, string Value, string FilePath);

		[DllImport("kernel32", CharSet = CharSet.Unicode)]
		private static extern int GetPrivateProfileString(string Section, string Key, string Default, StringBuilder RetVal, int Size, string FilePath);

		public IniFile(string FileName, string IniPath = null)
		{
			string text = IniPath + "\\" + FileName;
			if (File.Exists(text))
			{
				Path = new FileInfo(text ?? (EXE + ".ini")).FullName.ToString();
				return;
			}
			if (!new DirectoryInfo(IniPath).Exists)
			{
				Directory.CreateDirectory(IniPath);
			}
			File.Create(text);
			Path = new FileInfo(text ?? (EXE + ".ini")).FullName.ToString();
		}

		public string Read(string Key, string Section = null)
		{
			StringBuilder stringBuilder = new StringBuilder(255);
			GetPrivateProfileString(Section ?? EXE, Key, "", stringBuilder, 255, Path);
			if (stringBuilder.Length == 0)
			{
				return "-1";
			}
			return stringBuilder.ToString();
		}

		public void Write(string Key, string Value, string Section = null)
		{
			WritePrivateProfileString(Section ?? EXE, Key, Value, Path);
		}

		public void DeleteKey(string Key, string Section = null)
		{
			Write(Key, null, Section ?? EXE);
		}

		public void DeleteSection(string Section = null)
		{
			Write(null, null, Section ?? EXE);
		}

		public bool KeyExists(string Key, string Section = null)
		{
			return Read(Key, Section).Length > 0;
		}

		public bool FileExists(string FileName, string IniPath = null)
		{
			if (File.Exists(IniPath + "\\" + FileName))
			{
				return true;
			}
			return false;
		}
	}
	public class ModeBox
	{
		public byte ASPM_AC = 2;

		public byte ASPM_DC = 2;
	}
	public class OsdForm : Form
	{
		public enum OsdImage
		{
			osd_3g_off,
			osd_3g_on,
			osd_airplane_off,
			osd_airplane_on,
			osd_backlight_high,
			osd_backlight_low,
			osd_backlight_off,
			osd_backlight_on,
			osd_bluetooth_off,
			osd_bluetooth_on,
			osd_camera_off,
			osd_camera_on,
			osd_caps_off,
			osd_caps_on,
			osd_docking_off,
			osd_docking_on,
			osd_gps_off,
			osd_gps_on,
			osd_num_off,
			osd_num_on,
			osd_scr_off,
			osd_scr_on,
			osd_silent_off,
			osd_silent_on,
			osd_touchpad_off,
			osd_touchpad_on,
			osd_wireless_off,
			osd_wireless_on,
			osd_fan_speed_auto,
			osd_fan_speed_max,
			osd_mute,
			osd_battery_off,
			osd_battery_on,
			osd_combo_on,
			osd_combo_off,
			osd_volume,
			osd_volume_mute,
			osd_volume_max,
			osd_volume_min,
			osd_brightness,
			osd_brightness_max,
			osd_brightness_min,
			osd_backlight_0,
			osd_backlight_1,
			osd_backlight_2,
			osd_backlight_3,
			osd_backlight_4,
			osd_backlight_5,
			osd_tp_led_off,
			osd_tp_led_on,
			osd_flexiaccess_on,
			osd_flexiaccess_off,
			osd_gc_on,
			osd_gc_off,
			osd_fan_speed_MaxQ,
			osd_fan_speed_Custom,
			osd_fan_speed_silent,
			osd_fan_speed_AntiDustRuning,
			osd_entetainment2,
			osd_peformance2,
			osd_quiet2,
			osd_powerSaving2,
			osd_Fn_lock_disable,
			osd_Fn_lock_enable,
			osd_fan_speed_Turbo,
			osd_balanced
		}

		private int rawWidth;

		private int rawHeight;

		private bool bShowOsd = true;

		private bool bSupportLockOsd = true;

		private Timer InitTimer = new Timer();

		private bool bInit;

		private PrivateFontCollection fonts = new PrivateFontCollection();

		private IContainer components;

		private Timer timer1;

		private Timer timer2;

		private PictureBox pic;

		private Label T_value;

		private PictureBox pic_bar;

		protected override bool ShowWithoutActivation => true;

		public bool IsSupportOSD
		{
			set
			{
				bShowOsd = value;
			}
		}

		public bool IsSupportLockOsd
		{
			set
			{
				bSupportLockOsd = value;
			}
		}

		[DllImport("gdi32.dll")]
		private static extern IntPtr AddFontMemResourceEx(IntPtr pbFont, uint cbFont, IntPtr pdv, [In] ref uint pcFonts);

		public OsdForm()
		{
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Expected Obj, but got Unknown
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Expected Obj, but got Unknown
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Expected Obj, but got Unknown
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Expected Obj, but got Unknown
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_0110: Expected Obj, but got Unknown
			InitializeComponent();
			bInit = true;
			((Control)this).BackgroundImage = (Image)Resources.ResourceManager.GetObject("bg_long");
			pic.Image = ((Control)this).BackgroundImage;
			rawWidth = ((Control)this).Width;
			rawHeight = ((Control)this).Height;
			byte[] bank_Gothic_Md_BT = Resources.Bank_Gothic_Md_BT;
			IntPtr intPtr = Marshal.AllocCoTaskMem(bank_Gothic_Md_BT.Length);
			Marshal.Copy(bank_Gothic_Md_BT, 0, intPtr, bank_Gothic_Md_BT.Length);
			uint pcFonts = 0u;
			fonts.AddMemoryFont(intPtr, Resources.Bank_Gothic_Md_BT.Length);
			AddFontMemResourceEx(intPtr, (uint)Resources.Bank_Gothic_Md_BT.Length, IntPtr.Zero, ref pcFonts);
			Marshal.FreeCoTaskMem(intPtr);
			Font val = new Font(((FontCollection)fonts).Families[0], 16f);
			float num = 357.28f / val.GetHeight((float)GetDPI());
			((Control)T_value).Font = new Font(((FontCollection)fonts).Families[0], num);
			((Form)this).Opacity = 0.0;
			InitOsd();
		}

		public int GetDPI()
		{
			RegistryKey registryKey = Registry.CurrentUser.CreateSubKey("Control Panel\\Desktop\\WindowMetrics");
			int result = (int)registryKey.GetValue("AppliedDPI");
			registryKey.Dispose();
			return result;
		}

		private void InitTimer_Tick(object sender, EventArgs e)
		{
			InitTimer.Stop();
			InitOsd();
		}

		private void timer1_Tick(object sender, EventArgs e)
		{
			if (bInit)
			{
				((Form)this).TopMost = true;
			}
			timer2.Start();
		}

		private void timer2_Tick(object sender, EventArgs e)
		{
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Expected Obj, but got Unknown
			((Form)this).Opacity = ((Form)this).Opacity - 0.2;
			if (((Form)this).Opacity <= 0.3 && ((Form)this).Opacity != 0.0)
			{
				pic.Image = (Image)Resources.ResourceManager.GetObject("bg_long");
				((Control)pic).Visible = false;
				((Control)pic_bar).Visible = false;
				((Control)T_value).Visible = false;
				((Form)this).Opacity = 0.0;
				((Control)this).Invalidate();
				CallingVariations.ShowWindow(((Control)this).Handle, 4);
			}
			else if (((Form)this).Opacity == 0.0)
			{
				timer1.Stop();
				timer2.Stop();
				bInit = false;
				((Control)this).Visible = false;
				((Form)this).TopLevel = false;
				CallingVariations.ShowWindow(((Control)this).Handle, 0);
			}
		}

		private void InitOsd()
		{
			if (((Control)pic).Visible)
			{
				((Control)pic).Visible = false;
			}
			((Control)T_value).Visible = false;
			((Control)pic_bar).Visible = false;
			timer1.Stop();
			timer2.Stop();
			((Form)this).Opacity = 0.0;
			((Form)this).Location = new Point(50, 60);
			((Form)this).TopMost = true;
			((Control)this).Width = 429;
			((Control)this).Height = 90;
			((Control)this).Invalidate();
			timer2.Start();
		}

		public void ShowOsd(OsdImage osdimage)
		{
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Expected Obj, but got Unknown
			if (bShowOsd && Global.fnKeyStatus == Global.FnKeyStatus.Ready && (bSupportLockOsd || (osdimage != OsdImage.osd_caps_off && osdimage != OsdImage.osd_caps_on && osdimage != OsdImage.osd_scr_off && osdimage != OsdImage.osd_scr_on && osdimage != OsdImage.osd_num_off && osdimage != OsdImage.osd_num_on && osdimage != OsdImage.osd_Fn_lock_disable && osdimage != OsdImage.osd_Fn_lock_enable)))
			{
				if (!((Control)pic).Visible)
				{
					((Control)pic).Visible = true;
				}
				((Control)T_value).Visible = false;
				((Control)pic_bar).Visible = false;
				timer1.Stop();
				timer2.Stop();
				((Form)this).Location = new Point(50, 60);
				pic.Image = (Image)Resources.ResourceManager.GetObject(osdimage.ToString());
				((Control)pic).Width = pic.Image.Width;
				((Control)pic).Height = pic.Image.Height;
				((Control)this).Width = pic.Image.Width;
				((Control)this).Height = pic.Image.Height;
				((Control)this).Invalidate();
				((Form)this).TopLevel = true;
				((Form)this).TopMost = true;
				((Form)this).Opacity = 1.0;
				((Control)this).Show();
				((Form)this).Opacity = 0.8;
				CallingVariations.ShowWindow(((Control)this).Handle, 4);
				timer1.Enabled = true;
			}
		}

		private void ShowWpfOsd()
		{
			if (bShowOsd)
			{
				timer1.Stop();
				timer2.Stop();
				((Form)this).Opacity = 0.9;
				((Form)this).Location = new Point(50, 60);
				_ = SystemParameters.PrimaryScreenWidth;
				_ = SystemParameters.PrimaryScreenHeight;
				((Control)this).Width = 429;
				((Control)this).Height = 90;
				if (((Control)pic).Visible)
				{
					((Control)pic).Visible = false;
				}
				((Control)this).Invalidate();
				CallingVariations.ShowWindow(((Control)this).Handle, 4);
				timer1.Enabled = true;
			}
		}

		public void ShowVolume(int value)
		{
			switch (value)
			{
			case 100:
				ShowBarOSD(OsdImage.osd_volume_max, 100, value, showBar: false);
				break;
			case 0:
				ShowBarOSD(OsdImage.osd_volume_min, 100, value, showBar: false);
				break;
			default:
				ShowBarOSD(OsdImage.osd_volume, 100, value, showBar: true);
				break;
			}
		}

		public void ShowVolumeMute()
		{
			ShowBarOSD(OsdImage.osd_volume_mute, 100, 0, showBar: false);
		}

		private void ShowBarOSD(OsdImage osdimage, int value_max, int value, bool showBar)
		{
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Expected Obj, but got Unknown
			if (!bShowOsd)
			{
				return;
			}
			timer1.Stop();
			timer2.Stop();
			((Form)this).Location = new Point(50, 60);
			pic.Image = (Image)Resources.ResourceManager.GetObject(osdimage.ToString());
			((Control)pic).Width = pic.Image.Width;
			((Control)pic).Height = pic.Image.Height;
			((Control)pic_bar).Height = pic.Image.Height;
			((Control)T_value).Height = pic.Image.Height;
			((Control)T_value).Width = 69;
			((Control)this).Width = pic.Image.Width;
			((Control)this).Height = pic.Image.Height;
			((Control)pic).Visible = true;
			if (showBar)
			{
				double num = 240.0 / (double)value_max * (double)value;
				if (num < 10.0)
				{
					num = 8.0;
				}
				else if (num > 230.0)
				{
					num = 240.0;
				}
				((Control)pic_bar).Width = (int)Math.Round(num, 0);
				((Control)pic_bar).Visible = true;
				((Control)T_value).Text = value.ToString();
				((Control)T_value).Visible = true;
			}
			else
			{
				((Control)T_value).Visible = false;
				((Control)pic_bar).Visible = false;
			}
			((Control)pic_bar).Location = new Point(107, 0);
			((Control)T_value).Location = new Point(360, 0);
			((Control)this).Invalidate();
			((Form)this).Opacity = 0.9;
			CallingVariations.ShowWindow(((Control)this).Handle, 4);
			timer1.Enabled = true;
		}

		public void ShowWhiteKbfor6(int value)
		{
			ShowBarOSD(value switch
			{
				0 => OsdImage.osd_backlight_0, 
				1 => OsdImage.osd_backlight_1, 
				2 => OsdImage.osd_backlight_2, 
				3 => OsdImage.osd_backlight_3, 
				4 => OsdImage.osd_backlight_4, 
				_ => OsdImage.osd_backlight_5, 
			}, 5, value, showBar: true);
		}

		public void ShowWhiteKbfor5(int value)
		{
			ShowBarOSD(value switch
			{
				0 => OsdImage.osd_backlight_0, 
				1 => OsdImage.osd_backlight_1, 
				2 => OsdImage.osd_backlight_2, 
				3 => OsdImage.osd_backlight_3, 
				_ => OsdImage.osd_backlight_4, 
			}, 4, value, showBar: true);
		}

		public void ShowBrightness(int value)
		{
			switch (value)
			{
			case 100:
				ShowBarOSD(OsdImage.osd_brightness_max, 100, value, showBar: false);
				break;
			case 0:
				ShowBarOSD(OsdImage.osd_brightness_min, 100, value, showBar: false);
				break;
			default:
				ShowBarOSD(OsdImage.osd_brightness, 100, value, showBar: true);
				break;
			}
		}

		protected override void Dispose(bool disposing)
		{
			if (disposing && components != null)
			{
				components.Dispose();
			}
			((Form)this).Dispose(disposing);
		}

		private void InitializeComponent()
		{
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Expected Obj, but got Unknown
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Expected Obj, but got Unknown
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Expected Obj, but got Unknown
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected Obj, but got Unknown
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Expected Obj, but got Unknown
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_0166: Unknown result type (might be due to invalid IL or missing references)
			//IL_0170: Expected Obj, but got Unknown
			//IL_021d: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ea: Unknown result type (might be due to invalid IL or missing references)
			components = new Container();
			timer1 = new Timer(components);
			timer2 = new Timer(components);
			pic = new PictureBox();
			T_value = new Label();
			pic_bar = new PictureBox();
			((ISupportInitialize)pic).BeginInit();
			((ISupportInitialize)pic_bar).BeginInit();
			((Control)this).SuspendLayout();
			timer1.Interval = 1500;
			timer1.Tick += timer1_Tick;
			timer2.Interval = 50;
			timer2.Tick += timer2_Tick;
			((Control)pic).BackColor = Color.Transparent;
			pic.Image = (Image)(object)Resources.osd_volume;
			((Control)pic).Location = new Point(0, 0);
			((Control)pic).Margin = new Padding(2);
			((Control)pic).Name = "pic";
			((Control)pic).Size = new Size(429, 90);
			pic.TabIndex = 0;
			pic.TabStop = false;
			T_value.AutoEllipsis = true;
			((Control)T_value).BackColor = Color.Transparent;
			((Control)T_value).Font = new Font("Arial", 15.75f, (FontStyle)0, (GraphicsUnit)2, (byte)0);
			((Control)T_value).ForeColor = Color.White;
			((Control)T_value).Location = new Point(347, 0);
			((Control)T_value).Name = "T_value";
			((Control)T_value).Size = new Size(83, 90);
			((Control)T_value).TabIndex = 2;
			((Control)T_value).Text = "100";
			T_value.TextAlign = (ContentAlignment)32;
			((Control)pic_bar).BackColor = Color.Transparent;
			pic_bar.Image = (Image)(object)Resources.osd_bar_full;
			((Control)pic_bar).Location = new Point(107, 0);
			((Control)pic_bar).Margin = new Padding(2);
			((Control)pic_bar).Name = "pic_bar";
			((Control)pic_bar).Size = new Size(240, 90);
			pic_bar.TabIndex = 3;
			pic_bar.TabStop = false;
			((ContainerControl)this).AutoScaleMode = (AutoScaleMode)0;
			((Form)this).AutoSizeMode = (AutoSizeMode)0;
			((Control)this).BackColor = Color.Black;
			((Form)this).ClientSize = new Size(429, 90);
			((Form)this).ControlBox = false;
			((Control)this).Controls.Add((Control)(object)T_value);
			((Control)this).Controls.Add((Control)(object)pic_bar);
			((Control)this).Controls.Add((Control)(object)pic);
			((Control)this).DoubleBuffered = true;
			((Form)this).FormBorderStyle = (FormBorderStyle)0;
			((Form)this).Location = new Point(50, 60);
			((Form)this).Margin = new Padding(2);
			((Form)this).MaximizeBox = false;
			((Form)this).MinimizeBox = false;
			((Control)this).Name = "OsdForm";
			((Form)this).Opacity = 0.9;
			((Form)this).ShowIcon = false;
			((Form)this).ShowInTaskbar = false;
			((Form)this).SizeGripStyle = (SizeGripStyle)1;
			((Form)this).StartPosition = (FormStartPosition)0;
			((Control)this).Text = "OsdForm";
			((ISupportInitialize)pic).EndInit();
			((ISupportInitialize)pic_bar).EndInit();
			((Control)this).ResumeLayout(false);
		}
	}
	public class Global
	{
		public class FanArgs
		{
			public byte T1;

			public byte T2;

			public byte T3;

			public byte T4;

			public byte T2_Default;

			public byte T3_Default;

			public byte D1;

			public byte D2;

			public byte D3;

			public byte D4;

			public byte D2_Default;

			public byte D3_Default;

			public int R12;

			public int R23;

			public int R34;

			public int rpm;

			public int local;

			public int remote;

			public byte duty;
		}

		public enum FnKeyStatus
		{
			FirstRun = 0,
			Init = 1,
			Sleep = 2,
			Resume = 3,
			Ready = 4,
			Unknow = 99
		}

		public static DCHU dchu = new DCHU();

		public static ModeBox PerformanceMode = new ModeBox();

		public static ModeBox EntertainmentMode = new ModeBox();

		public static ModeBox PwrsavingeMode = new ModeBox();

		public static ModeBox QuietMode = new ModeBox();

		public static Features features = new Features();

		public static General general;

		public static KBModule KB = new KBModule();

		public static FAN fan = new FAN();

		public static GPU gpu = new GPU();

		public static RWReg RW_REG = new RWReg();

		public static Flexikey flexikey = new Flexikey();

		public static battery BAT_PowerStatus = new battery();

		public static Brightness brightness = new Brightness();

		public static DeviceControl DevControl = new DeviceControl();

		public static DeviceChangeEvent DevEvent = new DeviceChangeEvent();

		public static FnKeyStatus fnKeyStatus;
	}
	internal static class Program
	{
		[STAThread]
		private static void Main()
		{
			Application.EnableVisualStyles();
			Application.SetCompatibleTextRenderingDefault(false);
			CheckAppExistOrNot();
			Application.Run((Form)(object)new Form1());
		}

		[DllImport("kernel32.dll")]
		private static extern uint WTSGetActiveConsoleSessionId();

		private static void CheckAppExistOrNot()
		{
			if (Process.GetProcessesByName(Process.GetCurrentProcess().ProcessName).GetUpperBound(0) > 0 || WTSGetActiveConsoleSessionId() != Process.GetCurrentProcess().SessionId)
			{
				DebugLog.WriteDbgLog2Outlog("Have FnKey runing");
				Environment.Exit(Environment.ExitCode);
			}
			Process[] processes = Process.GetProcesses();
			for (int i = 0; i < processes.Length; i++)
			{
				if (processes[i].ProcessName.ToString().Equals("ECWinFlash"))
				{
					DebugLog.WriteDbgLog2Outlog("ECWinFlash runing");
					Environment.Exit(Environment.ExitCode);
				}
			}
		}
	}
	public class RWReg
	{
		public int IsFirstRun
		{
			get
			{
				return Convert.ToInt16(Registry.GetValue("HKEY_CURRENT_USER\\Software\\ControlCenter3.0\\FnKey", "FirstRun", "0"));
			}
			set
			{
				Registry.SetValue("HKEY_CURRENT_USER\\Software\\ControlCenter3.0\\FnKey", "FirstRun", value, RegistryValueKind.DWord);
			}
		}
	}
	public class UserDiag : Form
	{
		private IContainer components;

		private Button button1;

		private PictureBox pictureBox1;

		private Label label1;

		private Button button2;

		public UserDiag()
		{
			InitializeComponent();
		}

		private void button1_Click(object sender, EventArgs e)
		{
			((Form)this).DialogResult = (DialogResult)1;
		}

		private void button2_Click(object sender, EventArgs e)
		{
			((Form)this).DialogResult = (DialogResult)2;
		}

		private void UserDiag_Load(object sender, EventArgs e)
		{
			((Control)label1).Text = Global.features.TranslationLanguage("_MsgRestart");
		}

		protected override void Dispose(bool disposing)
		{
			if (disposing && components != null)
			{
				components.Dispose();
			}
			((Form)this).Dispose(disposing);
		}

		private void InitializeComponent()
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Expected Obj, but got Unknown
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Expected Obj, but got Unknown
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Expected Obj, but got Unknown
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Expected Obj, but got Unknown
			//IL_018e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0198: Expected Obj, but got Unknown
			//IL_0225: Unknown result type (might be due to invalid IL or missing references)
			//IL_022f: Expected Obj, but got Unknown
			button1 = new Button();
			pictureBox1 = new PictureBox();
			label1 = new Label();
			button2 = new Button();
			((ISupportInitialize)pictureBox1).BeginInit();
			((Control)this).SuspendLayout();
			((Control)button1).BackColor = Color.Black;
			button1.DialogResult = (DialogResult)4;
			((Control)button1).Font = new Font("Microsoft Sans Serif", 15.75f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
			((Control)button1).ForeColor = Color.White;
			((Control)button1).Location = new Point(12, 144);
			((Control)button1).Name = "button1";
			((Control)button1).Size = new Size(310, 52);
			((Control)button1).TabIndex = 0;
			((Control)button1).TabStop = false;
			((Control)button1).Text = "OK";
			((ButtonBase)button1).UseVisualStyleBackColor = false;
			((Control)button1).Click += button1_Click;
			((Control)pictureBox1).BackgroundImage = (Image)(object)Resources.ic_dialog_restart;
			((Control)pictureBox1).BackgroundImageLayout = (ImageLayout)4;
			((Control)pictureBox1).Location = new Point(12, 21);
			((Control)pictureBox1).Name = "pictureBox1";
			((Control)pictureBox1).Size = new Size(100, 100);
			pictureBox1.TabIndex = 1;
			pictureBox1.TabStop = false;
			((Control)label1).Font = new Font("Microsoft Sans Serif", 15.75f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
			((Control)label1).ForeColor = Color.White;
			((Control)label1).Location = new Point(132, 21);
			((Control)label1).Name = "label1";
			((Control)label1).Size = new Size(508, 100);
			((Control)label1).TabIndex = 2;
			((Control)label1).Text = "You must restart your computer to apply the system changes. Do you want to restart the computer right now?";
			((Control)button2).BackColor = Color.Black;
			((Control)button2).Font = new Font("Microsoft Sans Serif", 15.75f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
			((Control)button2).ForeColor = Color.White;
			((Control)button2).Location = new Point(324, 144);
			((Control)button2).Name = "button2";
			((Control)button2).Size = new Size(310, 52);
			((Control)button2).TabIndex = 3;
			((Control)button2).TabStop = false;
			((Control)button2).Text = "Cancel";
			((ButtonBase)button2).UseVisualStyleBackColor = false;
			((Control)button2).Click += button2_Click;
			((ContainerControl)this).AutoScaleDimensions = new SizeF(6f, 13f);
			((ContainerControl)this).AutoScaleMode = (AutoScaleMode)1;
			((Control)this).BackColor = Color.Black;
			((Form)this).ClientSize = new Size(646, 216);
			((Form)this).ControlBox = false;
			((Control)this).Controls.Add((Control)(object)button2);
			((Control)this).Controls.Add((Control)(object)label1);
			((Control)this).Controls.Add((Control)(object)pictureBox1);
			((Control)this).Controls.Add((Control)(object)button1);
			((Control)this).ForeColor = Color.Black;
			((Form)this).FormBorderStyle = (FormBorderStyle)0;
			((Control)this).Name = "UserDiag";
			((Form)this).StartPosition = (FormStartPosition)1;
			((Control)this).Text = "UserDiag";
			((Form)this).Load += UserDiag_Load;
			((ISupportInitialize)pictureBox1).EndInit();
			((Control)this).ResumeLayout(false);
		}
	}
}
namespace FnKey.Properties
{
	[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "16.0.0.0")]
	[DebuggerNonUserCode]
	[CompilerGenerated]
	internal class Resources
	{
		private static ResourceManager resourceMan;

		private static CultureInfo resourceCulture;

		[EditorBrowsable(EditorBrowsableState.Advanced)]
		internal static ResourceManager ResourceManager
		{
			get
			{
				if (resourceMan == null)
				{
					resourceMan = new ResourceManager("FnKey.Properties.Resources", typeof(Resources).Assembly);
				}
				return resourceMan;
			}
		}

		[EditorBrowsable(EditorBrowsableState.Advanced)]
		internal static CultureInfo Culture
		{
			get
			{
				return resourceCulture;
			}
			set
			{
				resourceCulture = value;
			}
		}

		internal static byte[] Bank_Gothic_Md_BT => (byte[])ResourceManager.GetObject("Bank_Gothic_Md_BT", resourceCulture);

		internal static UnmanagedMemoryStream beep => ResourceManager.GetStream("beep", resourceCulture);

		internal static Bitmap bg_long
		{
			get
			{
				//IL_0014: Unknown result type (might be due to invalid IL or missing references)
				//IL_001a: Expected Obj, but got Unknown
				return (Bitmap)ResourceManager.GetObject("bg_long", resourceCulture);
			}
		}

		internal static Icon blue
		{
			get
			{
				//IL_0014: Unknown result type (might be due to invalid IL or missing references)
				//IL_001a: Expected Obj, but got Unknown
				return (Icon)ResourceManager.GetObject("blue", resourceCulture);
			}
		}

		internal static Bitmap ic_check
		{
			get
			{
				//IL_0014: Unknown result type (might be due to invalid IL or missing references)
				//IL_001a: Expected Obj, but got Unknown
				return (Bitmap)ResourceManager.GetObject("ic_check", resourceCulture);
			}
		}

		internal static Bitmap ic_dialog_restart
		{
			get
			{
				//IL_0014: Unknown result type (might be due to invalid IL or missing references)
				//IL_001a: Expected Obj, but got Unknown
				return (Bitmap)ResourceManager.GetObject("ic_dialog_restart", resourceCulture);
			}
		}

		internal static Bitmap ic_dialog_warning
		{
			get
			{
				//IL_0014: Unknown result type (might be due to invalid IL or missing references)
				//IL_001a: Expected Obj, but got Unknown
				return (Bitmap)ResourceManager.GetObject("ic_dialog_warning", resourceCulture);
			}
		}

		internal static Bitmap ic_uncheck
		{
			get
			{
				//IL_0014: Unknown result type (might be due to invalid IL or missing references)
				//IL_001a: Expected Obj, but got Unknown
				return (Bitmap)ResourceManager.GetObject("ic_uncheck", resourceCulture);
			}
		}

		internal static Bitmap icon_fa_off
		{
			get
			{
				//IL_0014: Unknown result type (might be due to invalid IL or missing references)
				//IL_001a: Expected Obj, but got Unknown
				return (Bitmap)ResourceManager.GetObject("icon_fa_off", resourceCulture);
			}
		}

		internal static Bitmap icon_fa_on
		{
			get
			{
				//IL_0014: Unknown result type (might be due to invalid IL or missing references)
				//IL_001a: Expected Obj, but got Unknown
				return (Bitmap)ResourceManager.GetObject("icon_fa_on", resourceCulture);
			}
		}

		internal static string InvalidOperation_Disp_Change_BadDualView => ResourceManager.GetString("InvalidOperation_Disp_Change_BadDualView", resourceCulture);

		internal static string InvalidOperation_Disp_Change_BadFlags => ResourceManager.GetString("InvalidOperation_Disp_Change_BadFlags", resourceCulture);

		internal static string InvalidOperation_Disp_Change_BadMode => ResourceManager.GetString("InvalidOperation_Disp_Change_BadMode", resourceCulture);

		internal static string InvalidOperation_Disp_Change_BadParam => ResourceManager.GetString("InvalidOperation_Disp_Change_BadParam", resourceCulture);

		internal static string InvalidOperation_Disp_Change_Failed => ResourceManager.GetString("InvalidOperation_Disp_Change_Failed", resourceCulture);

		internal static string InvalidOperation_Disp_Change_NotUpdated => ResourceManager.GetString("InvalidOperation_Disp_Change_NotUpdated", resourceCulture);

		internal static string InvalidOperation_Disp_Change_Restart => ResourceManager.GetString("InvalidOperation_Disp_Change_Restart", resourceCulture);

		internal static string InvalidOperation_FatalError => ResourceManager.GetString("InvalidOperation_FatalError", resourceCulture);

		internal static Icon logo_entertainment
		{
			get
			{
				//IL_0014: Unknown result type (might be due to invalid IL or missing references)
				//IL_001a: Expected Obj, but got Unknown
				return (Icon)ResourceManager.GetObject("logo_entertainment", resourceCulture);
			}
		}

		internal static Icon logo_performance
		{
			get
			{
				//IL_0014: Unknown result type (might be due to invalid IL or missing references)
				//IL_001a: Expected Obj, but got Unknown
				return (Icon)ResourceManager.GetObject("logo_performance", resourceCulture);
			}
		}

		internal static Icon logo_powersaving
		{
			get
			{
				//IL_0014: Unknown result type (might be due to invalid IL or missing references)
				//IL_001a: Expected Obj, but got Unknown
				return (Icon)ResourceManager.GetObject("logo_powersaving", resourceCulture);
			}
		}

		internal static Icon logo_quiet
		{
			get
			{
				//IL_0014: Unknown result type (might be due to invalid IL or missing references)
				//IL_001a: Expected Obj, but got Unknown
				return (Icon)ResourceManager.GetObject("logo_quiet", resourceCulture);
			}
		}

		internal static UnmanagedMemoryStream nosound => ResourceManager.GetStream("nosound", resourceCulture);

		internal static Bitmap osd_3g_off
		{
			get
			{
				//IL_0014: Unknown result type (might be due to invalid IL or missing references)
				//IL_001a: Expected Obj, but got Unknown
				return (Bitmap)ResourceManager.GetObject("osd_3g_off", resourceCulture);
			}
		}

		internal static Bitmap osd_3g_on
		{
			get
			{
				//IL_0014: Unknown result type (might be due to invalid IL or missing references)
				//IL_001a: Expected Obj, but got Unknown
				return (Bitmap)ResourceManager.GetObject("osd_3g_on", resourceCulture);
			}
		}

		internal static Bitmap osd_airplane_off
		{
			get
			{
				//IL_0014: Unknown result type (might be due to invalid IL or missing references)
				//IL_001a: Expected Obj, but got Unknown
				return (Bitmap)ResourceManager.GetObject("osd_airplane_off", resourceCulture);
			}
		}

		internal static Bitmap osd_airplane_on
		{
			get
			{
				//IL_0014: Unknown result type (might be due to invalid IL or missing references)
				//IL_001a: Expected Obj, but got Unknown
				return (Bitmap)ResourceManager.GetObject("osd_airplane_on", resourceCulture);
			}
		}

		internal static Bitmap osd_backlight_0
		{
			get
			{
				//IL_0014: Unknown result type (might be due to invalid IL or missing references)
				//IL_001a: Expected Obj, but got Unknown
				return (Bitmap)ResourceManager.GetObject("osd_backlight_0", resourceCulture);
			}
		}

		internal static Bitmap osd_backlight_1
		{
			get
			{
				//IL_0014: Unknown result type (might be due to invalid IL or missing references)
				//IL_001a: Expected Obj, but got Unknown
				return (Bitmap)ResourceManager.GetObject("osd_backlight_1", resourceCulture);
			}
		}

		internal static Bitmap osd_backlight_2
		{
			get
			{
				//IL_0014: Unknown result type (might be due to invalid IL or missing references)
				//IL_001a: Expected Obj, but got Unknown
				return (Bitmap)ResourceManager.GetObject("osd_backlight_2", resourceCulture);
			}
		}

		internal static Bitmap osd_backlight_3
		{
			get
			{
				//IL_0014: Unknown result type (might be due to invalid IL or missing references)
				//IL_001a: Expected Obj, but got Unknown
				return (Bitmap)ResourceManager.GetObject("osd_backlight_3", resourceCulture);
			}
		}

		internal static Bitmap osd_backlight_4
		{
			get
			{
				//IL_0014: Unknown result type (might be due to invalid IL or missing references)
				//IL_001a: Expected Obj, but got Unknown
				return (Bitmap)ResourceManager.GetObject("osd_backlight_4", resourceCulture);
			}
		}

		internal static Bitmap osd_backlight_5
		{
			get
			{
				//IL_0014: Unknown result type (might be due to invalid IL or missing references)
				//IL_001a: Expected Obj, but got Unknown
				return (Bitmap)ResourceManager.GetObject("osd_backlight_5", resourceCulture);
			}
		}

		internal static Bitmap osd_backlight_high
		{
			get
			{
				//IL_0014: Unknown result type (might be due to invalid IL or missing references)
				//IL_001a: Expected Obj, but got Unknown
				return (Bitmap)ResourceManager.GetObject("osd_backlight_high", resourceCulture);
			}
		}

		internal static Bitmap osd_backlight_low
		{
			get
			{
				//IL_0014: Unknown result type (might be due to invalid IL or missing references)
				//IL_001a: Expected Obj, but got Unknown
				return (Bitmap)ResourceManager.GetObject("osd_backlight_low", resourceCulture);
			}
		}

		internal static Bitmap osd_backlight_off
		{
			get
			{
				//IL_0014: Unknown result type (might be due to invalid IL or missing references)
				//IL_001a: Expected Obj, but got Unknown
				return (Bitmap)ResourceManager.GetObject("osd_backlight_off", resourceCulture);
			}
		}

		internal static Bitmap osd_backlight_on
		{
			get
			{
				//IL_0014: Unknown result type (might be due to invalid IL or missing references)
				//IL_001a: Expected Obj, but got Unknown
				return (Bitmap)ResourceManager.GetObject("osd_backlight_on", resourceCulture);
			}
		}

		internal static Bitmap osd_balanced
		{
			get
			{
				//IL_0014: Unknown result type (might be due to invalid IL or missing references)
				//IL_001a: Expected Obj, but got Unknown
				return (Bitmap)ResourceManager.GetObject("osd_balanced", resourceCulture);
			}
		}

		internal static Bitmap osd_bar_full
		{
			get
			{
				//IL_0014: Unknown result type (might be due to invalid IL or missing references)
				//IL_001a: Expected Obj, but got Unknown
				return (Bitmap)ResourceManager.GetObject("osd_bar_full", resourceCulture);
			}
		}

		internal static Bitmap osd_battery_off
		{
			get
			{
				//IL_0014: Unknown result type (might be due to invalid IL or missing references)
				//IL_001a: Expected Obj, but got Unknown
				return (Bitmap)ResourceManager.GetObject("osd_battery_off", resourceCulture);
			}
		}

		internal static Bitmap osd_battery_on
		{
			get
			{
				//IL_0014: Unknown result type (might be due to invalid IL or missing references)
				//IL_001a: Expected Obj, but got Unknown
				return (Bitmap)ResourceManager.GetObject("osd_battery_on", resourceCulture);
			}
		}

		internal static Bitmap osd_bluetooth_off
		{
			get
			{
				//IL_0014: Unknown result type (might be due to invalid IL or missing references)
				//IL_001a: Expected Obj, but got Unknown
				return (Bitmap)ResourceManager.GetObject("osd_bluetooth_off", resourceCulture);
			}
		}

		internal static Bitmap osd_bluetooth_on
		{
			get
			{
				//IL_0014: Unknown result type (might be due to invalid IL or missing references)
				//IL_001a: Expected Obj, but got Unknown
				return (Bitmap)ResourceManager.GetObject("osd_bluetooth_on", resourceCulture);
			}
		}

		internal static Bitmap osd_brightness
		{
			get
			{
				//IL_0014: Unknown result type (might be due to invalid IL or missing references)
				//IL_001a: Expected Obj, but got Unknown
				return (Bitmap)ResourceManager.GetObject("osd_brightness", resourceCulture);
			}
		}

		internal static Bitmap osd_brightness_max
		{
			get
			{
				//IL_0014: Unknown result type (might be due to invalid IL or missing references)
				//IL_001a: Expected Obj, but got Unknown
				return (Bitmap)ResourceManager.GetObject("osd_brightness_max", resourceCulture);
			}
		}

		internal static Bitmap osd_brightness_min
		{
			get
			{
				//IL_0014: Unknown result type (might be due to invalid IL or missing references)
				//IL_001a: Expected Obj, but got Unknown
				return (Bitmap)ResourceManager.GetObject("osd_brightness_min", resourceCulture);
			}
		}

		internal static Bitmap osd_camera_off
		{
			get
			{
				//IL_0014: Unknown result type (might be due to invalid IL or missing references)
				//IL_001a: Expected Obj, but got Unknown
				return (Bitmap)ResourceManager.GetObject("osd_camera_off", resourceCulture);
			}
		}

		internal static Bitmap osd_camera_on
		{
			get
			{
				//IL_0014: Unknown result type (might be due to invalid IL or missing references)
				//IL_001a: Expected Obj, but got Unknown
				return (Bitmap)ResourceManager.GetObject("osd_camera_on", resourceCulture);
			}
		}

		internal static Bitmap osd_caps_off
		{
			get
			{
				//IL_0014: Unknown result type (might be due to invalid IL or missing references)
				//IL_001a: Expected Obj, but got Unknown
				return (Bitmap)ResourceManager.GetObject("osd_caps_off", resourceCulture);
			}
		}

		internal static Bitmap osd_caps_on
		{
			get
			{
				//IL_0014: Unknown result type (might be due to invalid IL or missing references)
				//IL_001a: Expected Obj, but got Unknown
				return (Bitmap)ResourceManager.GetObject("osd_caps_on", resourceCulture);
			}
		}

		internal static Bitmap osd_combo_off
		{
			get
			{
				//IL_0014: Unknown result type (might be due to invalid IL or missing references)
				//IL_001a: Expected Obj, but got Unknown
				return (Bitmap)ResourceManager.GetObject("osd_combo_off", resourceCulture);
			}
		}

		internal static Bitmap osd_combo_on
		{
			get
			{
				//IL_0014: Unknown result type (might be due to invalid IL or missing references)
				//IL_001a: Expected Obj, but got Unknown
				return (Bitmap)ResourceManager.GetObject("osd_combo_on", resourceCulture);
			}
		}

		internal static Bitmap osd_docking_off
		{
			get
			{
				//IL_0014: Unknown result type (might be due to invalid IL or missing references)
				//IL_001a: Expected Obj, but got Unknown
				return (Bitmap)ResourceManager.GetObject("osd_docking_off", resourceCulture);
			}
		}

		internal static Bitmap osd_docking_on
		{
			get
			{
				//IL_0014: Unknown result type (might be due to invalid IL or missing references)
				//IL_001a: Expected Obj, but got Unknown
				return (Bitmap)ResourceManager.GetObject("osd_docking_on", resourceCulture);
			}
		}

		internal static Bitmap osd_entetainment2
		{
			get
			{
				//IL_0014: Unknown result type (might be due to invalid IL or missing references)
				//IL_001a: Expected Obj, but got Unknown
				return (Bitmap)ResourceManager.GetObject("osd_entetainment2", resourceCulture);
			}
		}

		internal static Bitmap osd_fan_speed_AntiDustRuning
		{
			get
			{
				//IL_0014: Unknown result type (might be due to invalid IL or missing references)
				//IL_001a: Expected Obj, but got Unknown
				return (Bitmap)ResourceManager.GetObject("osd_fan_speed_AntiDustRuning", resourceCulture);
			}
		}

		internal static Bitmap osd_fan_speed_auto
		{
			get
			{
				//IL_0014: Unknown result type (might be due to invalid IL or missing references)
				//IL_001a: Expected Obj, but got Unknown
				return (Bitmap)ResourceManager.GetObject("osd_fan_speed_auto", resourceCulture);
			}
		}

		internal static Bitmap osd_fan_speed_auto_SoundPerformance
		{
			get
			{
				//IL_0014: Unknown result type (might be due to invalid IL or missing references)
				//IL_001a: Expected Obj, but got Unknown
				return (Bitmap)ResourceManager.GetObject("osd_fan_speed_auto_SoundPerformance", resourceCulture);
			}
		}

		internal static Bitmap osd_fan_speed_auto_SoundSaver
		{
			get
			{
				//IL_0014: Unknown result type (might be due to invalid IL or missing references)
				//IL_001a: Expected Obj, but got Unknown
				return (Bitmap)ResourceManager.GetObject("osd_fan_speed_auto_SoundSaver", resourceCulture);
			}
		}

		internal static Bitmap osd_fan_speed_Custom
		{
			get
			{
				//IL_0014: Unknown result type (might be due to invalid IL or missing references)
				//IL_001a: Expected Obj, but got Unknown
				return (Bitmap)ResourceManager.GetObject("osd_fan_speed_Custom", resourceCulture);
			}
		}

		internal static Bitmap osd_fan_speed_max
		{
			get
			{
				//IL_0014: Unknown result type (might be due to invalid IL or missing references)
				//IL_001a: Expected Obj, but got Unknown
				return (Bitmap)ResourceManager.GetObject("osd_fan_speed_max", resourceCulture);
			}
		}

		internal static Bitmap osd_fan_speed_MaxQ
		{
			get
			{
				//IL_0014: Unknown result type (might be due to invalid IL or missing references)
				//IL_001a: Expected Obj, but got Unknown
				return (Bitmap)ResourceManager.GetObject("osd_fan_speed_MaxQ", resourceCulture);
			}
		}

		internal static Bitmap osd_fan_speed_MaxQ_1
		{
			get
			{
				//IL_0014: Unknown result type (might be due to invalid IL or missing references)
				//IL_001a: Expected Obj, but got Unknown
				return (Bitmap)ResourceManager.GetObject("osd_fan_speed_MaxQ_1", resourceCulture);
			}
		}

		internal static Bitmap osd_fan_speed_silent
		{
			get
			{
				//IL_0014: Unknown result type (might be due to invalid IL or missing references)
				//IL_001a: Expected Obj, but got Unknown
				return (Bitmap)ResourceManager.GetObject("osd_fan_speed_silent", resourceCulture);
			}
		}

		internal static Bitmap osd_fan_speed_Turbo
		{
			get
			{
				//IL_0014: Unknown result type (might be due to invalid IL or missing references)
				//IL_001a: Expected Obj, but got Unknown
				return (Bitmap)ResourceManager.GetObject("osd_fan_speed_Turbo", resourceCulture);
			}
		}

		internal static Bitmap osd_flexiaccess_off
		{
			get
			{
				//IL_0014: Unknown result type (might be due to invalid IL or missing references)
				//IL_001a: Expected Obj, but got Unknown
				return (Bitmap)ResourceManager.GetObject("osd_flexiaccess_off", resourceCulture);
			}
		}

		internal static Bitmap osd_flexiaccess_on
		{
			get
			{
				//IL_0014: Unknown result type (might be due to invalid IL or missing references)
				//IL_001a: Expected Obj, but got Unknown
				return (Bitmap)ResourceManager.GetObject("osd_flexiaccess_on", resourceCulture);
			}
		}

		internal static Bitmap osd_Fn_lock_disable
		{
			get
			{
				//IL_0014: Unknown result type (might be due to invalid IL or missing references)
				//IL_001a: Expected Obj, but got Unknown
				return (Bitmap)ResourceManager.GetObject("osd_Fn_lock_disable", resourceCulture);
			}
		}

		internal static Bitmap osd_Fn_lock_enable
		{
			get
			{
				//IL_0014: Unknown result type (might be due to invalid IL or missing references)
				//IL_001a: Expected Obj, but got Unknown
				return (Bitmap)ResourceManager.GetObject("osd_Fn_lock_enable", resourceCulture);
			}
		}

		internal static Bitmap osd_gc_off
		{
			get
			{
				//IL_0014: Unknown result type (might be due to invalid IL or missing references)
				//IL_001a: Expected Obj, but got Unknown
				return (Bitmap)ResourceManager.GetObject("osd_gc_off", resourceCulture);
			}
		}

		internal static Bitmap osd_gc_on
		{
			get
			{
				//IL_0014: Unknown result type (might be due to invalid IL or missing references)
				//IL_001a: Expected Obj, but got Unknown
				return (Bitmap)ResourceManager.GetObject("osd_gc_on", resourceCulture);
			}
		}

		internal static Bitmap osd_gps_off
		{
			get
			{
				//IL_0014: Unknown result type (might be due to invalid IL or missing references)
				//IL_001a: Expected Obj, but got Unknown
				return (Bitmap)ResourceManager.GetObject("osd_gps_off", resourceCulture);
			}
		}

		internal static Bitmap osd_gps_on
		{
			get
			{
				//IL_0014: Unknown result type (might be due to invalid IL or missing references)
				//IL_001a: Expected Obj, but got Unknown
				return (Bitmap)ResourceManager.GetObject("osd_gps_on", resourceCulture);
			}
		}

		internal static Bitmap osd_mute
		{
			get
			{
				//IL_0014: Unknown result type (might be due to invalid IL or missing references)
				//IL_001a: Expected Obj, but got Unknown
				return (Bitmap)ResourceManager.GetObject("osd_mute", resourceCulture);
			}
		}

		internal static Bitmap osd_num_off
		{
			get
			{
				//IL_0014: Unknown result type (might be due to invalid IL or missing references)
				//IL_001a: Expected Obj, but got Unknown
				return (Bitmap)ResourceManager.GetObject("osd_num_off", resourceCulture);
			}
		}

		internal static Bitmap osd_num_on
		{
			get
			{
				//IL_0014: Unknown result type (might be due to invalid IL or missing references)
				//IL_001a: Expected Obj, but got Unknown
				return (Bitmap)ResourceManager.GetObject("osd_num_on", resourceCulture);
			}
		}

		internal static Bitmap osd_peformance2
		{
			get
			{
				//IL_0014: Unknown result type (might be due to invalid IL or missing references)
				//IL_001a: Expected Obj, but got Unknown
				return (Bitmap)ResourceManager.GetObject("osd_peformance2", resourceCulture);
			}
		}

		internal static Bitmap osd_powerSaving2
		{
			get
			{
				//IL_0014: Unknown result type (might be due to invalid IL or missing references)
				//IL_001a: Expected Obj, but got Unknown
				return (Bitmap)ResourceManager.GetObject("osd_powerSaving2", resourceCulture);
			}
		}

		internal static Bitmap osd_quiet2
		{
			get
			{
				//IL_0014: Unknown result type (might be due to invalid IL or missing references)
				//IL_001a: Expected Obj, but got Unknown
				return (Bitmap)ResourceManager.GetObject("osd_quiet2", resourceCulture);
			}
		}

		internal static Bitmap osd_scr_off
		{
			get
			{
				//IL_0014: Unknown result type (might be due to invalid IL or missing references)
				//IL_001a: Expected Obj, but got Unknown
				return (Bitmap)ResourceManager.GetObject("osd_scr_off", resourceCulture);
			}
		}

		internal static Bitmap osd_scr_on
		{
			get
			{
				//IL_0014: Unknown result type (might be due to invalid IL or missing references)
				//IL_001a: Expected Obj, but got Unknown
				return (Bitmap)ResourceManager.GetObject("osd_scr_on", resourceCulture);
			}
		}

		internal static Bitmap osd_silent_off
		{
			get
			{
				//IL_0014: Unknown result type (might be due to invalid IL or missing references)
				//IL_001a: Expected Obj, but got Unknown
				return (Bitmap)ResourceManager.GetObject("osd_silent_off", resourceCulture);
			}
		}

		internal static Bitmap osd_silent_on
		{
			get
			{
				//IL_0014: Unknown result type (might be due to invalid IL or missing references)
				//IL_001a: Expected Obj, but got Unknown
				return (Bitmap)ResourceManager.GetObject("osd_silent_on", resourceCulture);
			}
		}

		internal static Bitmap osd_touchpad_off
		{
			get
			{
				//IL_0014: Unknown result type (might be due to invalid IL or missing references)
				//IL_001a: Expected Obj, but got Unknown
				return (Bitmap)ResourceManager.GetObject("osd_touchpad_off", resourceCulture);
			}
		}

		internal static Bitmap osd_touchpad_on
		{
			get
			{
				//IL_0014: Unknown result type (might be due to invalid IL or missing references)
				//IL_001a: Expected Obj, but got Unknown
				return (Bitmap)ResourceManager.GetObject("osd_touchpad_on", resourceCulture);
			}
		}

		internal static Bitmap osd_tp_led_off
		{
			get
			{
				//IL_0014: Unknown result type (might be due to invalid IL or missing references)
				//IL_001a: Expected Obj, but got Unknown
				return (Bitmap)ResourceManager.GetObject("osd_tp_led_off", resourceCulture);
			}
		}

		internal static Bitmap osd_tp_led_on
		{
			get
			{
				//IL_0014: Unknown result type (might be due to invalid IL or missing references)
				//IL_001a: Expected Obj, but got Unknown
				return (Bitmap)ResourceManager.GetObject("osd_tp_led_on", resourceCulture);
			}
		}

		internal static Bitmap osd_volume
		{
			get
			{
				//IL_0014: Unknown result type (might be due to invalid IL or missing references)
				//IL_001a: Expected Obj, but got Unknown
				return (Bitmap)ResourceManager.GetObject("osd_volume", resourceCulture);
			}
		}

		internal static Bitmap osd_volume_max
		{
			get
			{
				//IL_0014: Unknown result type (might be due to invalid IL or missing references)
				//IL_001a: Expected Obj, but got Unknown
				return (Bitmap)ResourceManager.GetObject("osd_volume_max", resourceCulture);
			}
		}

		internal static Bitmap osd_volume_min
		{
			get
			{
				//IL_0014: Unknown result type (might be due to invalid IL or missing references)
				//IL_001a: Expected Obj, but got Unknown
				return (Bitmap)ResourceManager.GetObject("osd_volume_min", resourceCulture);
			}
		}

		internal static Bitmap osd_volume_mute
		{
			get
			{
				//IL_0014: Unknown result type (might be due to invalid IL or missing references)
				//IL_001a: Expected Obj, but got Unknown
				return (Bitmap)ResourceManager.GetObject("osd_volume_mute", resourceCulture);
			}
		}

		internal static Bitmap osd_wireless_off
		{
			get
			{
				//IL_0014: Unknown result type (might be due to invalid IL or missing references)
				//IL_001a: Expected Obj, but got Unknown
				return (Bitmap)ResourceManager.GetObject("osd_wireless_off", resourceCulture);
			}
		}

		internal static Bitmap osd_wireless_on
		{
			get
			{
				//IL_0014: Unknown result type (might be due to invalid IL or missing references)
				//IL_001a: Expected Obj, but got Unknown
				return (Bitmap)ResourceManager.GetObject("osd_wireless_on", resourceCulture);
			}
		}

		internal static Icon yellow
		{
			get
			{
				//IL_0014: Unknown result type (might be due to invalid IL or missing references)
				//IL_001a: Expected Obj, but got Unknown
				return (Icon)ResourceManager.GetObject("yellow", resourceCulture);
			}
		}

		internal Resources()
		{
		}
	}
	[CompilerGenerated]
	[GeneratedCode("Microsoft.VisualStudio.Editors.SettingsDesigner.SettingsSingleFileGenerator", "11.0.0.0")]
	internal sealed class Settings : ApplicationSettingsBase
	{
		private static Settings defaultInstance = (Settings)(object)SettingsBase.Synchronized((SettingsBase)(object)new Settings());

		public static Settings Default => defaultInstance;
	}
}
namespace FnKey.other_Class
{
	internal class ClevoLog
	{
		private static EventLog inlog;

		public static void Write(string str)
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			if (inlog == null)
			{
				inlog = new EventLog();
				inlog.Source = "PowerBiosServerSource";
				inlog.Log = "PowerBiosServerLog";
			}
			inlog.WriteEntry(str);
		}
	}
	internal class InsydeAcpiProt
	{
		[DllImport("InsydeDCHU.dll")]
		public static extern int GetDCHU_Data_Integer(int command, ref int data);

		[DllImport("InsydeDCHU.dll")]
		public static extern int SetDCHU_Data(int command, byte[] buffer, int length);

		[DllImport("InsydeDCHU.dll")]
		public static extern int GetDCHU_Data_Buffer(int command, ref byte buffer);

		[DllImport("InsydeDCHU.dll")]
		public static extern int ReadAppSettings(int page, int offset, int length, ref byte buffer);

		[DllImport("InsydeDCHU.dll")]
		public static extern int WriteAppSettings(int page, int offset, int length, ref byte buffer);

		public static int ReadAcpiBrightness()
		{
			int offset = 35;
			int num = 1;
			byte[] array = new byte[num];
			ReadAppSettings(2, offset, num, ref array[0]);
			return array[0];
		}

		public static void WriteAcpiBrightness(int value)
		{
			int offset = 35;
			int length = 1;
			byte[] bytes = BitConverter.GetBytes(value);
			WriteAppSettings(2, offset, length, ref bytes[0]);
		}

		public static int ReadAcpiOverrideBootEffect()
		{
			int offset = 7;
			int num = 1;
			byte[] array = new byte[num];
			ReadAppSettings(2, offset, num, ref array[0]);
			return array[0];
		}

		public static void WriteAcpiOverrideBootEffect(int value)
		{
			int offset = 7;
			int length = 1;
			byte[] bytes = BitConverter.GetBytes(value);
			WriteAppSettings(2, offset, length, ref bytes[0]);
		}

		public static int ReadAcpiSleepTimerTrigger()
		{
			int offset = 36;
			int num = 1;
			byte[] array = new byte[num];
			ReadAppSettings(2, offset, num, ref array[0]);
			return array[0];
		}

		public static void WriteAcpiSleepTimerTrigger(int value)
		{
			int offset = 36;
			int length = 1;
			byte[] bytes = BitConverter.GetBytes(value);
			WriteAppSettings(2, offset, length, ref bytes[0]);
		}

		public static int ReadAcpiSleepTimer()
		{
			int offset = 37;
			int num = 3;
			byte[] array = new byte[num];
			ReadAppSettings(2, offset, num, ref array[0]);
			return (array[0] * 60 + array[1]) * 60 + array[2];
		}

		public static void WriteAcpiSleepTimer(int value)
		{
			int offset = 37;
			int length = 3;
			WriteAppSettings(2, offset, length, ref (new byte[3]
			{
				(byte)(value / 3600),
				(byte)(value / 60 % 60),
				(byte)(value % 60)
			})[0]);
		}

		public static int ReadAcpiStatus()
		{
			int offset = 80;
			int num = 1;
			byte[] array = new byte[num];
			ReadAppSettings(2, offset, num, ref array[0]);
			return array[0];
		}

		public static void WriteAcpiStatus(int value)
		{
			int offset = 80;
			int length = 1;
			byte[] bytes = BitConverter.GetBytes(value);
			WriteAppSettings(2, offset, length, ref bytes[0]);
		}

		public static Color ReadAcpiAllColor()
		{
			int offset = 81;
			int num = 3;
			byte[] array = new byte[num];
			ReadAppSettings(2, offset, num, ref array[0]);
			return Color.FromArgb(array[0], array[1], array[2]);
		}

		public static void WriteAcpiAllColor(Color color)
		{
			int offset = 81;
			int num = 3;
			byte[] array = new byte[num];
			array[0] = color.R;
			array[1] = color.G;
			array[2] = color.B;
			WriteAppSettings(2, offset, num, ref array[0]);
		}

		public static Color ReadAcpiLeftColor()
		{
			int offset = 85;
			int num = 3;
			byte[] array = new byte[num];
			ReadAppSettings(2, offset, num, ref array[0]);
			return Color.FromArgb(array[0], array[1], array[2]);
		}

		public static void WriteAcpiLeftColor(Color color)
		{
			int offset = 85;
			int num = 3;
			byte[] array = new byte[num];
			array[0] = color.R;
			array[1] = color.G;
			array[2] = color.B;
			WriteAppSettings(2, offset, num, ref array[0]);
		}

		public static int ReadAcpiLeftStatus()
		{
			int offset = 84;
			int num = 1;
			byte[] array = new byte[num];
			ReadAppSettings(2, offset, num, ref array[0]);
			return array[0];
		}

		public static void WriteAcpiLeftStatus(int value)
		{
			int offset = 84;
			int length = 1;
			byte[] bytes = BitConverter.GetBytes(value);
			WriteAppSettings(2, offset, length, ref bytes[0]);
		}

		public static Color ReadAcpiMidColor()
		{
			int offset = 89;
			int num = 3;
			byte[] array = new byte[num];
			ReadAppSettings(2, offset, num, ref array[0]);
			return Color.FromArgb(array[0], array[1], array[2]);
		}

		public static void WriteAcpiMidColor(Color color)
		{
			int offset = 89;
			int num = 3;
			byte[] array = new byte[num];
			array[0] = color.R;
			array[1] = color.G;
			array[2] = color.B;
			WriteAppSettings(2, offset, num, ref array[0]);
		}

		public static int ReadAcpiMidStatus()
		{
			int offset = 88;
			int num = 1;
			byte[] array = new byte[num];
			ReadAppSettings(2, offset, num, ref array[0]);
			return array[0];
		}

		public static void WriteAcpiMidStatus(int value)
		{
			int offset = 88;
			int length = 1;
			byte[] bytes = BitConverter.GetBytes(value);
			WriteAppSettings(2, offset, length, ref bytes[0]);
		}

		public static Color ReadAcpiRightColor()
		{
			int offset = 93;
			int num = 3;
			byte[] array = new byte[num];
			ReadAppSettings(2, offset, num, ref array[0]);
			return Color.FromArgb(array[0], array[1], array[2]);
		}

		public static void WriteAcpiRightColor(Color color)
		{
			int offset = 93;
			int num = 3;
			byte[] array = new byte[num];
			array[0] = color.R;
			array[1] = color.G;
			array[2] = color.B;
			WriteAppSettings(2, offset, num, ref array[0]);
		}

		public static int ReadAcpiRightStatus()
		{
			int offset = 92;
			int num = 1;
			byte[] array = new byte[num];
			ReadAppSettings(2, offset, num, ref array[0]);
			return array[0];
		}

		public static void WriteAcpiRightStatus(int value)
		{
			int offset = 92;
			int length = 1;
			byte[] bytes = BitConverter.GetBytes(value);
			WriteAppSettings(2, offset, length, ref bytes[0]);
		}

		public static Color ReadAcpiTPColor()
		{
			int offset = 97;
			int num = 3;
			byte[] array = new byte[num];
			ReadAppSettings(2, offset, num, ref array[0]);
			return Color.FromArgb(array[0], array[1], array[2]);
		}

		public static void WriteAcpiTPColor(Color color)
		{
			int offset = 97;
			int num = 3;
			byte[] array = new byte[num];
			array[0] = color.R;
			array[1] = color.G;
			array[2] = color.B;
			WriteAppSettings(2, offset, num, ref array[0]);
		}

		public static int ReadAcpiTPStatus()
		{
			int offset = 96;
			int num = 1;
			byte[] array = new byte[num];
			ReadAppSettings(2, offset, num, ref array[0]);
			return array[0];
		}

		public static void WriteAcpiTPStatus(int value)
		{
			int offset = 96;
			int length = 1;
			byte[] bytes = BitConverter.GetBytes(value);
			WriteAppSettings(2, offset, length, ref bytes[0]);
		}

		public static Color ReadAcpiLogoColor()
		{
			int offset = 101;
			int num = 3;
			byte[] array = new byte[num];
			ReadAppSettings(2, offset, num, ref array[0]);
			return Color.FromArgb(array[0], array[1], array[2]);
		}

		public static void WriteAcpiLogoColor(Color color)
		{
			int offset = 101;
			int num = 3;
			byte[] array = new byte[num];
			array[0] = color.R;
			array[1] = color.G;
			array[2] = color.B;
			WriteAppSettings(2, offset, num, ref array[0]);
		}

		public static int ReadAcpiLogoStatus()
		{
			int offset = 100;
			int num = 1;
			byte[] array = new byte[num];
			ReadAppSettings(2, offset, num, ref array[0]);
			return array[0];
		}

		public static void WriteAcpiLogoStatus(int value)
		{
			int offset = 100;
			int length = 1;
			byte[] bytes = BitConverter.GetBytes(value);
			WriteAppSettings(2, offset, length, ref bytes[0]);
		}

		public static Color ReadAcpiLightBarColor()
		{
			int offset = 105;
			int num = 3;
			byte[] array = new byte[num];
			ReadAppSettings(2, offset, num, ref array[0]);
			return Color.FromArgb(array[0], array[1], array[2]);
		}

		public static void WriteAcpiLightBarColor(Color color)
		{
			int offset = 105;
			int num = 3;
			byte[] array = new byte[num];
			array[0] = color.R;
			array[1] = color.G;
			array[2] = color.B;
			WriteAppSettings(2, offset, num, ref array[0]);
		}

		public static int ReadAcpiLightBarStatus()
		{
			int offset = 104;
			int num = 1;
			byte[] array = new byte[num];
			ReadAppSettings(2, offset, num, ref array[0]);
			return array[0];
		}

		public static void WriteAcpiLightBarStatus(int value)
		{
			int offset = 104;
			int length = 1;
			byte[] bytes = BitConverter.GetBytes(value);
			WriteAppSettings(2, offset, length, ref bytes[0]);
		}

		public static int ReadAcpiMode()
		{
			int offset = 32;
			int num = 1;
			byte[] array = new byte[num];
			ReadAppSettings(2, offset, num, ref array[0]);
			return array[0];
		}

		public static void WriteAcpiMode(int value)
		{
			int offset = 32;
			int length = 1;
			byte[] bytes = BitConverter.GetBytes(value);
			WriteAppSettings(2, offset, length, ref bytes[0]);
		}

		public static int ReadAcpiSpeed()
		{
			int offset = 34;
			int num = 1;
			byte[] array = new byte[num];
			ReadAppSettings(2, offset, num, ref array[0]);
			return array[0];
		}

		public static void WriteAcpiSpeed(int value)
		{
			int offset = 34;
			int length = 1;
			byte[] bytes = BitConverter.GetBytes(value);
			WriteAppSettings(2, offset, length, ref bytes[0]);
		}

		public static Color ReadAcpiWaveColor()
		{
			int offset = 66;
			int num = 3;
			byte[] array = new byte[num];
			ReadAppSettings(2, offset, num, ref array[0]);
			return Color.FromArgb(array[0], array[1], array[2]);
		}

		public static void WriteAcpiWaveColor(Color color)
		{
			int offset = 66;
			int num = 3;
			byte[] array = new byte[num];
			array[0] = color.R;
			array[1] = color.G;
			array[2] = color.B;
			WriteAppSettings(2, offset, num, ref array[0]);
		}

		public static int ReadAcpiWaveStatus()
		{
			int offset = 64;
			int num = 1;
			byte[] array = new byte[num];
			ReadAppSettings(2, offset, num, ref array[0]);
			return array[0];
		}

		public static void WriteAcpiWaveStatus(int value)
		{
			int offset = 64;
			int length = 1;
			byte[] bytes = BitConverter.GetBytes(value);
			WriteAppSettings(2, offset, length, ref bytes[0]);
		}

		public static int ReadAcpiWaveFreeze()
		{
			int offset = 65;
			int num = 1;
			byte[] array = new byte[num];
			ReadAppSettings(2, offset, num, ref array[0]);
			return array[0];
		}

		public static void WriteAcpiWaveFreeze(int value)
		{
			int offset = 65;
			int length = 1;
			byte[] bytes = BitConverter.GetBytes(value);
			WriteAppSettings(2, offset, length, ref bytes[0]);
		}

		public static Color ReadAcpiBreathColor()
		{
			int offset = 53;
			int num = 3;
			byte[] array = new byte[num];
			ReadAppSettings(2, offset, num, ref array[0]);
			return Color.FromArgb(array[0], array[1], array[2]);
		}

		public static void WriteAcpiBreathColor(Color color)
		{
			int offset = 53;
			int num = 3;
			byte[] array = new byte[num];
			array[0] = color.R;
			array[1] = color.G;
			array[2] = color.B;
			WriteAppSettings(2, offset, num, ref array[0]);
		}

		public static int ReadAcpiBreathStatus()
		{
			int offset = 52;
			int num = 1;
			byte[] array = new byte[num];
			ReadAppSettings(2, offset, num, ref array[0]);
			return array[0];
		}

		public static void WriteAcpiBreathStatus(int value)
		{
			int offset = 52;
			int length = 1;
			byte[] bytes = BitConverter.GetBytes(value);
			WriteAppSettings(2, offset, length, ref bytes[0]);
		}

		public static Color ReadAcpiScanColor1()
		{
			int offset = 70;
			int num = 3;
			byte[] array = new byte[num];
			ReadAppSettings(2, offset, num, ref array[0]);
			return Color.FromArgb(array[0], array[1], array[2]);
		}

		public static void WriteAcpiScanColor1(Color color)
		{
			int offset = 70;
			int num = 3;
			byte[] array = new byte[num];
			array[0] = color.R;
			array[1] = color.G;
			array[2] = color.B;
			WriteAppSettings(2, offset, num, ref array[0]);
		}

		public static Color ReadAcpiScanColor2()
		{
			int offset = 73;
			int num = 3;
			byte[] array = new byte[num];
			ReadAppSettings(2, offset, num, ref array[0]);
			return Color.FromArgb(array[0], array[1], array[2]);
		}

		public static void WriteAcpiScanColor2(Color color)
		{
			int offset = 73;
			int num = 3;
			byte[] array = new byte[num];
			array[0] = color.R;
			array[1] = color.G;
			array[2] = color.B;
			WriteAppSettings(2, offset, num, ref array[0]);
		}

		public static int ReadAcpiScanStatus()
		{
			int offset = 69;
			int num = 1;
			byte[] array = new byte[num];
			ReadAppSettings(2, offset, num, ref array[0]);
			return array[0];
		}

		public static void WriteAcpiScanStatus(int value)
		{
			int offset = 69;
			int length = 1;
			byte[] bytes = BitConverter.GetBytes(value);
			WriteAppSettings(2, offset, length, ref bytes[0]);
		}

		public static Color ReadAcpiBlinkColor()
		{
			int offset = 57;
			int num = 3;
			byte[] array = new byte[num];
			ReadAppSettings(2, offset, num, ref array[0]);
			return Color.FromArgb(array[0], array[1], array[2]);
		}

		public static void WriteAcpiBlinkColor(Color color)
		{
			int offset = 57;
			int num = 3;
			byte[] array = new byte[num];
			array[0] = color.R;
			array[1] = color.G;
			array[2] = color.B;
			WriteAppSettings(2, offset, num, ref array[0]);
		}

		public static int ReadAcpiBlinkStatus()
		{
			int offset = 56;
			int num = 1;
			byte[] array = new byte[num];
			ReadAppSettings(2, offset, num, ref array[0]);
			return array[0];
		}

		public static void WriteAcpiBlinkStatus(int value)
		{
			int offset = 56;
			int length = 1;
			byte[] bytes = BitConverter.GetBytes(value);
			WriteAppSettings(2, offset, length, ref bytes[0]);
		}

		public static Color ReadAcpiRandomColor()
		{
			int offset = 77;
			int num = 3;
			byte[] array = new byte[num];
			ReadAppSettings(2, offset, num, ref array[0]);
			return Color.FromArgb(array[0], array[1], array[2]);
		}

		public static void WriteAcpiRandomColor(Color color)
		{
			int offset = 77;
			int num = 3;
			byte[] array = new byte[num];
			array[0] = color.R;
			array[1] = color.G;
			array[2] = color.B;
			WriteAppSettings(2, offset, num, ref array[0]);
		}

		public static int ReadAcpiRandomStatus()
		{
			int offset = 76;
			int num = 1;
			byte[] array = new byte[num];
			ReadAppSettings(2, offset, num, ref array[0]);
			return array[0];
		}

		public static void WriteAcpiRandomStatus(int value)
		{
			int offset = 76;
			int length = 1;
			byte[] bytes = BitConverter.GetBytes(value);
			WriteAppSettings(2, offset, length, ref bytes[0]);
		}

		public static Color ReadAcpiRippleColor()
		{
			int offset = 49;
			int num = 3;
			byte[] array = new byte[num];
			ReadAppSettings(2, offset, num, ref array[0]);
			return Color.FromArgb(array[0], array[1], array[2]);
		}

		public static void WriteAcpiRippleColor(Color color)
		{
			int offset = 49;
			int num = 3;
			byte[] array = new byte[num];
			array[0] = color.R;
			array[1] = color.G;
			array[2] = color.B;
			WriteAppSettings(2, offset, num, ref array[0]);
		}

		public static int ReadAcpiRippleStatus()
		{
			int offset = 48;
			int num = 1;
			byte[] array = new byte[num];
			ReadAppSettings(2, offset, num, ref array[0]);
			return array[0];
		}

		public static void WriteAcpiRippleStatus(int value)
		{
			int offset = 48;
			int length = 1;
			byte[] bytes = BitConverter.GetBytes(value);
			WriteAppSettings(2, offset, length, ref bytes[0]);
		}

		public static Color ReadAcpiSnakeColor()
		{
			int offset = 61;
			int num = 3;
			byte[] array = new byte[num];
			ReadAppSettings(2, offset, num, ref array[0]);
			return Color.FromArgb(array[0], array[1], array[2]);
		}

		public static void WriteAcpiSnakeColor(Color color)
		{
			int offset = 61;
			int num = 3;
			byte[] array = new byte[num];
			array[0] = color.R;
			array[1] = color.G;
			array[2] = color.B;
			WriteAppSettings(2, offset, num, ref array[0]);
		}

		public static int ReadAcpiSnakeStatus()
		{
			int offset = 60;
			int num = 1;
			byte[] array = new byte[num];
			ReadAppSettings(2, offset, num, ref array[0]);
			return array[0];
		}

		public static void WriteAcpiSnakeStatus(int value)
		{
			int offset = 60;
			int length = 1;
			byte[] bytes = BitConverter.GetBytes(value);
			WriteAppSettings(2, offset, length, ref bytes[0]);
		}

		public static Color ReadAcpiFnColor()
		{
			int offset = 45;
			int num = 3;
			byte[] array = new byte[num];
			ReadAppSettings(2, offset, num, ref array[0]);
			return Color.FromArgb(array[0], array[1], array[2]);
		}

		public static void WriteAcpiFnColor(Color color)
		{
			int offset = 45;
			int num = 3;
			byte[] array = new byte[num];
			array[0] = color.R;
			array[1] = color.G;
			array[2] = color.B;
			WriteAppSettings(2, offset, num, ref array[0]);
		}

		public static int ReadAcpiStaticStatus()
		{
			int offset = 33;
			int num = 1;
			byte[] array = new byte[num];
			ReadAppSettings(2, offset, num, ref array[0]);
			return array[0];
		}

		public static void WriteAcpiStaticStatus(int value)
		{
			int offset = 33;
			int length = 1;
			byte[] bytes = BitConverter.GetBytes(value);
			WriteAppSettings(2, offset, length, ref bytes[0]);
		}

		public static void PerkeyClearReg()
		{
			int offset = 128;
			int num = 384;
			byte[] array = new byte[num];
			WriteAppSettings(2, offset, num, ref array[0]);
		}

		public static Color GetStaticKeyColor(int row, int col)
		{
			int page = (640 + row * 64 + col * 3 + col / 5) / 256;
			int offset = (640 + row * 64 + col * 3 + col / 5) % 256;
			int num = 3;
			byte[] array = new byte[num];
			ReadAppSettings(page, offset, num, ref array[0]);
			return Color.FromArgb(array[0], array[1], array[2]);
		}

		public static void SetStaticKeyColor(int row, int col, Color color)
		{
			int page = (640 + row * 64 + col * 3 + col / 5) / 256;
			int offset = (640 + row * 64 + col * 3 + col / 5) % 256;
			int num = 3;
			byte[] array = new byte[num];
			array[0] = color.R;
			array[1] = color.G;
			array[2] = color.B;
			WriteAppSettings(page, offset, num, ref array[0]);
		}

		public static void ReadPerkeyAllStaticColor(ref byte buffer)
		{
			int offset = 128;
			int length = 384;
			ReadAppSettings(2, offset, length, ref buffer);
		}

		public static void WritePerkeyAllStaticColor(ref byte buffer)
		{
			int offset = 128;
			int length = 384;
			WriteAppSettings(2, offset, length, ref buffer);
		}
	}
}
namespace FnKey.Hook
{
	public class HookForm : Form
	{
		public bool SkipSetWmi;

		private int scacode;

		private const uint MAPVK_VK_TO_VSC = 0u;

		private uint scanCode;

		private IContainer components;

		private VScrollBar vScrollBar;

		[DllImport("user32.dll", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode, SetLastError = true, ThrowOnUnmappableChar = false)]
		private static extern uint MapVirtualKey(uint uCode, uint uMapType);

		public HookForm()
		{
			InitializeComponent();
			((Form)this).Load += HookForm_Load;
		}

		private void HookForm_Load(object sender, EventArgs e)
		{
			((Form)this).Opacity = 0.01;
			StartHook();
		}

		public void StartHook()
		{
			MouseHook.GlobalMouseMove += MouseHook_GlobalMouseEvent;
			MouseHook.GlobalMouseDown += MouseHook_GlobalMouseEvent;
			MouseHook.GlobalMouseWheel += MouseHook_GlobalMouseWheel;
			KeyboardHook.GlobalKeyDown += KeyboardHook_GlobalKeyDown;
			KeyboardHook.GlobalKeyUp += KeyboardHook_GlobalKeyDown;
			MouseHook.Enabled = true;
			KeyboardHook.Enabled = true;
		}

		private void MouseHook_GlobalMouseWheel(object sender, MouseHook.MouseEventArgs e)
		{
			KeyboardHook.Enabled = false;
			MouseHook.Enabled = false;
			KeyboardHook.GlobalKeyDown -= KeyboardHook_GlobalKeyDown;
			MouseHook.GlobalMouseMove -= MouseHook_GlobalMouseEvent;
			MouseHook.GlobalMouseDown -= MouseHook_GlobalMouseEvent;
			KeyboardHook.GlobalKeyUp -= KeyboardHook_GlobalKeyDown;
			MouseHook.GlobalMouseWheel -= MouseHook_GlobalMouseWheel;
			new Thread(ExecWMIWrite).Start();
			((Form)this).Close();
		}

		private void KeyboardHook_GlobalKeyDown(object sender, KeyboardHook.KeyEventArgs e)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected I4, but got Unknown
			uint uCode = (uint)(int)e.Key;
			scanCode = MapVirtualKey(uCode, 0u);
			KeyboardHook.Enabled = false;
			MouseHook.Enabled = false;
			KeyboardHook.GlobalKeyDown -= KeyboardHook_GlobalKeyDown;
			MouseHook.GlobalMouseMove -= MouseHook_GlobalMouseEvent;
			MouseHook.GlobalMouseDown -= MouseHook_GlobalMouseEvent;
			KeyboardHook.GlobalKeyUp -= KeyboardHook_GlobalKeyDown;
			MouseHook.GlobalMouseWheel -= MouseHook_GlobalMouseWheel;
			new Thread(ExecWMIWrite).Start();
			((Form)this).Close();
		}

		private void MouseHook_GlobalMouseEvent(object sender, MouseHook.MouseEventArgs e)
		{
			KeyboardHook.Enabled = false;
			MouseHook.Enabled = false;
			KeyboardHook.GlobalKeyDown -= KeyboardHook_GlobalKeyDown;
			MouseHook.GlobalMouseMove -= MouseHook_GlobalMouseEvent;
			MouseHook.GlobalMouseDown -= MouseHook_GlobalMouseEvent;
			KeyboardHook.GlobalKeyUp -= KeyboardHook_GlobalKeyDown;
			MouseHook.GlobalMouseWheel -= MouseHook_GlobalMouseWheel;
			new Thread(ExecWMIWrite).Start();
			((Form)this).Close();
		}

		public void ExecWMIWrite()
		{
			Global.dchu.SetWMI(94, 1u);
		}

		public void StopHook()
		{
			KeyboardHook.Enabled = false;
			MouseHook.Enabled = false;
			KeyboardHook.GlobalKeyDown -= KeyboardHook_GlobalKeyDown;
			MouseHook.GlobalMouseMove -= MouseHook_GlobalMouseEvent;
			MouseHook.GlobalMouseDown -= MouseHook_GlobalMouseEvent;
			KeyboardHook.GlobalKeyUp -= KeyboardHook_GlobalKeyDown;
			MouseHook.GlobalMouseWheel -= MouseHook_GlobalMouseWheel;
			((Form)this).Close();
		}

		private void vScrollBar1_Scroll(object sender, ScrollEventArgs e)
		{
			KeyboardHook.Enabled = false;
			MouseHook.Enabled = false;
			KeyboardHook.GlobalKeyDown -= KeyboardHook_GlobalKeyDown;
			MouseHook.GlobalMouseMove -= MouseHook_GlobalMouseEvent;
			MouseHook.GlobalMouseDown -= MouseHook_GlobalMouseEvent;
			KeyboardHook.GlobalKeyUp -= KeyboardHook_GlobalKeyDown;
			MouseHook.GlobalMouseWheel -= MouseHook_GlobalMouseWheel;
			new Thread(ExecWMIWrite).Start();
			((Form)this).Close();
		}

		protected override void Dispose(bool disposing)
		{
			if (disposing && components != null)
			{
				components.Dispose();
			}
			((Form)this).Dispose(disposing);
		}

		private void InitializeComponent()
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Expected Obj, but got Unknown
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Expected Obj, but got Unknown
			vScrollBar = new VScrollBar();
			((Control)this).SuspendLayout();
			((Control)vScrollBar).Anchor = (AnchorStyles)15;
			((Control)vScrollBar).Location = new Point(0, 0);
			((Control)vScrollBar).Name = "vScrollBar";
			((Control)vScrollBar).Size = new Size(284, 241);
			((Control)vScrollBar).TabIndex = 0;
			((ScrollBar)vScrollBar).Scroll += vScrollBar1_Scroll;
			((ContainerControl)this).AutoScaleDimensions = new SizeF(6f, 12f);
			((ContainerControl)this).AutoScaleMode = (AutoScaleMode)1;
			((Form)this).ClientSize = new Size(284, 241);
			((Control)this).Controls.Add((Control)(object)vScrollBar);
			((Form)this).FormBorderStyle = (FormBorderStyle)0;
			((Control)this).Name = "HookForm";
			((Form)this).ShowIcon = false;
			((Form)this).ShowInTaskbar = false;
			((Form)this).StartPosition = (FormStartPosition)1;
			((Control)this).Text = "HookForm";
			((Form)this).WindowState = (FormWindowState)2;
			((Control)this).ResumeLayout(false);
		}
	}
}
namespace FnKey.Device
{
	[Flags]
	public enum BatteryChargeStatus : byte
	{
		High = 1,
		Low = 2,
		Critical = 4,
		Charging = 8,
		NoSystemBattery = 0x80,
		Unknown = byte.MaxValue
	}
	public enum PowerLineStatus : byte
	{
		Offline = 0,
		Online = 1,
		Unknown = byte.MaxValue
	}
	public class battery
	{
		private struct SystemPowerStatus
		{
			public PowerLineStatus PowerLineStatus;

			public BatteryChargeStatus BatteryChargeStatus;

			public byte BatteryLifePercent;

			public byte Reserved;

			public int BatteryLifeRemaining;

			public int BatteryFullLifeTime;
		}

		private SystemPowerStatus _powerStatus;

		public PowerLineStatus _OLD_PowerLineStatus;

		public PowerLineStatus PowerLineStatus => _powerStatus.PowerLineStatus;

		public PowerLineStatus OLD_PowerLineStatus
		{
			get
			{
				return _OLD_PowerLineStatus;
			}
			set
			{
				_OLD_PowerLineStatus = value;
			}
		}

		public BatteryChargeStatus BatteryChargeStatus => _powerStatus.BatteryChargeStatus;

		public float BatteryLifePercent => (int)_powerStatus.BatteryLifePercent;

		public int BatteryLifeRemaining => _powerStatus.BatteryLifeRemaining;

		public int BatteryFullLifeTime => _powerStatus.BatteryFullLifeTime;

		[DllImport("kernel32")]
		private static extern void GetSystemPowerStatus(ref SystemPowerStatus powerStatus);

		public battery()
		{
			UpdatePowerInfo();
		}

		public void UpdatePowerInfo()
		{
			GetSystemPowerStatus(ref _powerStatus);
		}
	}
	public class Brightness
	{
		private static Guid GUID_VIDEO_SUBGROUP = new Guid("7516b95f-f776-4464-8c53-06167f40cc99");

		private static Guid GUID_VIDEO_ADAPTIVE_DISPLAY_BRIGHTNESS = new Guid(4225346150u, 38227, 16535, 186, 68, 237, 110, 157, 101, 234, 184);

		private static Guid GUID_DEVICE_POWER_POLICY_VIDEO_BRIGHTNESS = new Guid(2918014594u, 47369, 17945, 153, 73, 245, 215, 29, 172, 11, 203);

		private const uint ERROR_SUCCESS = 0u;

		private static Stopwatch _sw = new Stopwatch();

		private battery BAT_PowerStatus = new battery();

		[DllImport("powrprof.dll")]
		private static extern uint PowerGetActiveScheme(IntPtr UserRootPowerKey, ref IntPtr ActivePolicyGuid);

		[DllImport("powrprof.dll")]
		private static extern uint PowerReadACValue(IntPtr RootPowerKey, ref Guid SchemeGuid, ref Guid SubGroupOfPowerSettingGuid, ref Guid PowerSettingGuid, ref int Type, ref IntPtr Buffer, ref uint BufferSize);

		[DllImport("powrprof.dll")]
		private static extern uint PowerReadDCValue(IntPtr RootPowerKey, ref Guid SchemeGuid, ref Guid SubGroupOfPowerSettingGuid, ref Guid PowerSettingGuid, ref int Type, ref IntPtr Buffer, ref uint BufferSize);

		[DllImport("powrprof.dll")]
		private static extern uint PowerWriteACValueIndex(IntPtr RootPowerKey, ref Guid SchemeGuid, ref Guid SubGroupOfPowerSettingGuid, ref Guid PowerSettingGuid, uint AcValueIndex);

		[DllImport("powrprof.dll")]
		private static extern uint PowerWriteDCValueIndex(IntPtr RootPowerKey, ref Guid SchemeGuid, ref Guid SubGroupOfPowerSettingGuid, ref Guid PowerSettingGuid, uint DcValueIndex);

		[DllImport("powrprof.dll")]
		private static extern uint PowerSetActiveScheme(IntPtr UserRootPowerKey, ref Guid SchemeGuid);

		[DllImport("kernel32.dll")]
		private static extern IntPtr LocalFree(IntPtr hMem);

		[Conditional("DEBUG")]
		private static void StartLog()
		{
			_sw.Reset();
			_sw = Stopwatch.StartNew();
		}

		[Conditional("DEBUG")]
		private static void StopLog()
		{
			_sw.Stop();
		}

		private void ReadCurrentACBrightness(ref uint value)
		{
			IntPtr ActivePolicyGuid = IntPtr.Zero;
			try
			{
				if (PowerGetActiveScheme(IntPtr.Zero, ref ActivePolicyGuid) != 0)
				{
					throw new Win32Exception();
				}
				Guid SchemeGuid = (Guid)Marshal.PtrToStructure(ActivePolicyGuid, typeof(Guid));
				int Type = 0;
				IntPtr Buffer = IntPtr.Zero;
				uint BufferSize = 4u;
				PowerReadACValue(IntPtr.Zero, ref SchemeGuid, ref GUID_VIDEO_SUBGROUP, ref GUID_DEVICE_POWER_POLICY_VIDEO_BRIGHTNESS, ref Type, ref Buffer, ref BufferSize);
				value = Convert.ToUInt32(Buffer.ToInt32());
			}
			finally
			{
				if (ActivePolicyGuid != IntPtr.Zero && LocalFree(ActivePolicyGuid) != IntPtr.Zero)
				{
					throw new Win32Exception();
				}
			}
		}

		private void ReadCurrentDCBrightness(ref uint value)
		{
			IntPtr ActivePolicyGuid = IntPtr.Zero;
			try
			{
				if (PowerGetActiveScheme(IntPtr.Zero, ref ActivePolicyGuid) != 0)
				{
					throw new Win32Exception();
				}
				Guid SchemeGuid = (Guid)Marshal.PtrToStructure(ActivePolicyGuid, typeof(Guid));
				int Type = 0;
				IntPtr Buffer = IntPtr.Zero;
				uint BufferSize = 4u;
				PowerReadDCValue(IntPtr.Zero, ref SchemeGuid, ref GUID_VIDEO_SUBGROUP, ref GUID_DEVICE_POWER_POLICY_VIDEO_BRIGHTNESS, ref Type, ref Buffer, ref BufferSize);
				value = Convert.ToUInt32(Buffer.ToInt32());
			}
			finally
			{
				if (ActivePolicyGuid != IntPtr.Zero && LocalFree(ActivePolicyGuid) != IntPtr.Zero)
				{
					throw new Win32Exception();
				}
			}
		}

		private void WriteCurrentACBrightness(uint value)
		{
			IntPtr ActivePolicyGuid = IntPtr.Zero;
			try
			{
				if (PowerGetActiveScheme(IntPtr.Zero, ref ActivePolicyGuid) != 0)
				{
					throw new Win32Exception();
				}
				Guid SchemeGuid = (Guid)Marshal.PtrToStructure(ActivePolicyGuid, typeof(Guid));
				PowerWriteACValueIndex(IntPtr.Zero, ref SchemeGuid, ref GUID_VIDEO_SUBGROUP, ref GUID_DEVICE_POWER_POLICY_VIDEO_BRIGHTNESS, value);
				PowerSetActiveScheme(IntPtr.Zero, ref SchemeGuid);
			}
			finally
			{
				if (ActivePolicyGuid != IntPtr.Zero && LocalFree(ActivePolicyGuid) != IntPtr.Zero)
				{
					throw new Win32Exception();
				}
			}
		}

		public void WriteCurrentDCBrightness(uint value)
		{
			IntPtr ActivePolicyGuid = IntPtr.Zero;
			try
			{
				if (PowerGetActiveScheme(IntPtr.Zero, ref ActivePolicyGuid) != 0)
				{
					throw new Win32Exception();
				}
				Guid SchemeGuid = (Guid)Marshal.PtrToStructure(ActivePolicyGuid, typeof(Guid));
				PowerWriteDCValueIndex(IntPtr.Zero, ref SchemeGuid, ref GUID_VIDEO_SUBGROUP, ref GUID_DEVICE_POWER_POLICY_VIDEO_BRIGHTNESS, value);
				PowerSetActiveScheme(IntPtr.Zero, ref SchemeGuid);
			}
			finally
			{
				if (ActivePolicyGuid != IntPtr.Zero && LocalFree(ActivePolicyGuid) != IntPtr.Zero)
				{
					throw new Win32Exception();
				}
			}
		}

		private void ReadCurrentAutoACBrightness(ref uint value)
		{
			IntPtr ActivePolicyGuid = IntPtr.Zero;
			try
			{
				if (PowerGetActiveScheme(IntPtr.Zero, ref ActivePolicyGuid) != 0)
				{
					throw new Win32Exception();
				}
				Guid SchemeGuid = (Guid)Marshal.PtrToStructure(ActivePolicyGuid, typeof(Guid));
				int Type = 0;
				IntPtr Buffer = IntPtr.Zero;
				uint BufferSize = 4u;
				PowerReadACValue(IntPtr.Zero, ref SchemeGuid, ref GUID_VIDEO_SUBGROUP, ref GUID_VIDEO_ADAPTIVE_DISPLAY_BRIGHTNESS, ref Type, ref Buffer, ref BufferSize);
				value = Convert.ToUInt32(Buffer.ToInt32());
			}
			finally
			{
				if (ActivePolicyGuid != IntPtr.Zero && LocalFree(ActivePolicyGuid) != IntPtr.Zero)
				{
					throw new Win32Exception();
				}
			}
		}

		private void ReadCurrentAutoDCBrightness(ref uint value)
		{
			IntPtr ActivePolicyGuid = IntPtr.Zero;
			try
			{
				if (PowerGetActiveScheme(IntPtr.Zero, ref ActivePolicyGuid) != 0)
				{
					throw new Win32Exception();
				}
				Guid SchemeGuid = (Guid)Marshal.PtrToStructure(ActivePolicyGuid, typeof(Guid));
				int Type = 0;
				IntPtr Buffer = IntPtr.Zero;
				uint BufferSize = 4u;
				PowerReadDCValue(IntPtr.Zero, ref SchemeGuid, ref GUID_VIDEO_SUBGROUP, ref GUID_VIDEO_ADAPTIVE_DISPLAY_BRIGHTNESS, ref Type, ref Buffer, ref BufferSize);
				value = Convert.ToUInt32(Buffer.ToInt32());
			}
			finally
			{
				if (ActivePolicyGuid != IntPtr.Zero && LocalFree(ActivePolicyGuid) != IntPtr.Zero)
				{
					throw new Win32Exception();
				}
			}
		}

		private void WriteCurrentAutoACBrightness(uint value)
		{
			IntPtr ActivePolicyGuid = IntPtr.Zero;
			try
			{
				if (PowerGetActiveScheme(IntPtr.Zero, ref ActivePolicyGuid) != 0)
				{
					throw new Win32Exception();
				}
				Guid SchemeGuid = (Guid)Marshal.PtrToStructure(ActivePolicyGuid, typeof(Guid));
				PowerWriteACValueIndex(IntPtr.Zero, ref SchemeGuid, ref GUID_VIDEO_SUBGROUP, ref GUID_VIDEO_ADAPTIVE_DISPLAY_BRIGHTNESS, value);
				PowerSetActiveScheme(IntPtr.Zero, ref SchemeGuid);
			}
			finally
			{
				if (ActivePolicyGuid != IntPtr.Zero && LocalFree(ActivePolicyGuid) != IntPtr.Zero)
				{
					throw new Win32Exception();
				}
			}
		}

		private void WriteCurrentAutoDCBrightness(uint value)
		{
			IntPtr ActivePolicyGuid = IntPtr.Zero;
			try
			{
				if (PowerGetActiveScheme(IntPtr.Zero, ref ActivePolicyGuid) != 0)
				{
					throw new Win32Exception();
				}
				Guid SchemeGuid = (Guid)Marshal.PtrToStructure(ActivePolicyGuid, typeof(Guid));
				PowerWriteDCValueIndex(IntPtr.Zero, ref SchemeGuid, ref GUID_VIDEO_SUBGROUP, ref GUID_VIDEO_ADAPTIVE_DISPLAY_BRIGHTNESS, value);
				PowerSetActiveScheme(IntPtr.Zero, ref SchemeGuid);
			}
			finally
			{
				if (ActivePolicyGuid != IntPtr.Zero && LocalFree(ActivePolicyGuid) != IntPtr.Zero)
				{
					throw new Win32Exception();
				}
			}
		}

		public int Read_Brightness()
		{
			uint value = 0u;
			ReadCurrentACBrightness(ref value);
			return (int)value;
		}

		public void Write_Brightness(int value)
		{
			WriteCurrentACBrightness((uint)value);
			WriteCurrentDCBrightness((uint)value);
		}
	}
	public class DeviceChangeEvent
	{
		public readonly BackgroundWorker bgwDriveDetector = new BackgroundWorker();

		public void Support_EPSON_Workaround_USB_Buffalo()
		{
			Check_Yellow_Mark();
			bgwDriveDetector.DoWork += bgwDriveDetector_DoWork;
			bgwDriveDetector.RunWorkerAsync();
		}

		private void bgwDriveDetector_DoWork(object sender, DoWorkEventArgs e)
		{
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Expected Obj, but got Unknown
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Expected Obj, but got Unknown
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected Obj, but got Unknown
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Expected Obj, but got Unknown
			try
			{
				ManagementEventWatcher val = new ManagementEventWatcher((EventQuery)new WqlEventQuery("SELECT * FROM __InstanceCreationEvent WITHIN 3 WHERE TargetInstance ISA 'Win32_USBControllerDevice'"));
				val.EventArrived += USBinsertWatcher_EventArrived;
				val.Start();
				ManagementEventWatcher val2 = new ManagementEventWatcher((EventQuery)new WqlEventQuery("SELECT * FROM __InstanceDeletionEvent WITHIN 3 WHERE TargetInstance ISA 'Win32_USBControllerDevice'"));
				val2.EventArrived += USBremoveWatcher_EventArrived;
				val2.Start();
			}
			catch
			{
			}
		}

		private void USBremoveWatcher_EventArrived(object sender, EventArrivedEventArgs e)
		{
		}

		private void USBinsertWatcher_EventArrived(object sender, EventArrivedEventArgs e)
		{
			Check_Yellow_Mark();
		}

		private void Check_Yellow_Mark()
		{
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Expected Obj, but got Unknown
			try
			{
				ManagementObjectEnumerator enumerator = new ManagementObjectSearcher("root\\CIMV2", "SELECT * FROM Win32_PnPEntity").Get().GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						ManagementObject val = (ManagementObject)enumerator.Current;
						string text = ((ManagementBaseObject)val)["PNPDeviceID"].ToString();
						if (text.Contains("5&2698D51A"))
						{
							((ManagementBaseObject)val)["Status"].ToString();
							if (((ManagementBaseObject)val)["ConfigManagerErrorCode"].ToString() == "43")
							{
								DebugLog.WriteDbgLog2Outlog("error device=" + text);
								Global.DevControl.Device_Control("disable", "@" + text);
							}
						}
					}
				}
				finally
				{
					((IDisposable)enumerator)?.Dispose();
				}
			}
			catch
			{
			}
		}
	}
	public class DeviceControl
	{
		private struct SP_DEVINFO_DATA
		{
			public uint cbSize;

			public Guid classGuid;

			public uint devInst;

			public IntPtr reserved;
		}

		private struct SP_CLASSINSTALL_HEADER
		{
			public uint cbSize;

			public uint InstallFunction;
		}

		private struct SP_PROPCHANGE_PARAMS
		{
			public SP_CLASSINSTALL_HEADER ClassInstallHeader;

			public uint StateChange;

			public uint Scope;

			public uint HwProfile;
		}

		public enum StateChangeAction
		{
			Enable = 1,
			Disable,
			PropChange,
			Start,
			Stop
		}

		internal enum Scopes
		{
			Global = 1,
			ConfigSpecific = 2,
			ConfigGeneral = 4
		}

		public enum SPDRP
		{
			SPDRP_DEVICEDESC,
			SPDRP_HARDWAREID,
			SPDRP_COMPATIBLEIDS,
			SPDRP_UNUSED0,
			SPDRP_SERVICE,
			SPDRP_UNUSED1,
			SPDRP_UNUSED2,
			SPDRP_CLASS,
			SPDRP_CLASSGUID,
			SPDRP_DRIVER,
			SPDRP_CONFIGFLAGS,
			SPDRP_MFG,
			SPDRP_FRIENDLYNAME,
			SPDRP_LOCATION_INFORMATION,
			SPDRP_PHYSICAL_DEVICE_OBJECT_NAME,
			SPDRP_CAPABILITIES,
			SPDRP_UI_NUMBER,
			SPDRP_UPPERFILTERS,
			SPDRP_LOWERFILTERS,
			SPDRP_BUSTYPEGUID,
			SPDRP_LEGACYBUSTYPE,
			SPDRP_BUSNUMBER,
			SPDRP_ENUMERATOR_NAME,
			SPDRP_SECURITY,
			SPDRP_SECURITY_SDS,
			SPDRP_DEVTYPE,
			SPDRP_EXCLUSIVE,
			SPDRP_CHARACTERISTICS,
			SPDRP_ADDRESS,
			SPDRP_UI_NUMBER_DESC_FORMAT,
			SPDRP_DEVICE_POWER_DATA,
			SPDRP_REMOVAL_POLICY,
			SPDRP_REMOVAL_POLICY_HW_DEFAULT,
			SPDRP_REMOVAL_POLICY_OVERRIDE,
			SPDRP_INSTALL_STATE,
			SPDRP_LOCATION_PATHS
		}

		public struct COPYDATASTRUCT
		{
			public int dwData;

			public int cbData;

			public uint lpData;
		}

		private const uint DIGCF_DEFAULT = 1u;

		private const uint DIGCF_PRESENT = 2u;

		private const uint DIGCF_ALLCLASSES = 4u;

		private const uint DIGCF_PROFILE = 8u;

		private const uint DIGCF_DEVICEINTERFACE = 16u;

		private const uint ERROR_INVALID_DATA = 13u;

		private const uint ERROR_NO_MORE_ITEMS = 259u;

		private const uint ERROR_ELEMENT_NOT_FOUND = 1168u;

		private const uint DIF_PROPERTYCHANGE = 18u;

		private const int CR_SUCCESS = 0;

		private const int DeviceFailed = 0;

		private const int DeviceDisabled = 1;

		private const int DeviceStopping = 2;

		private const int DeviceRunning = 3;

		private const int DeviceProblem = 4;

		private const int DN_HAS_PROBLEM = 1024;

		private const int CM_PROB_DISABLED = 22;

		private const int DN_PRIVATE_PROBLEM = 32768;

		private const int DN_STARTED = 8;

		private const int CM_LOCATE_DEVNODE_NORMAL = 0;

		private static Guid ComPort = new Guid("4d36e978-e325-11ce-bfc1-08002be10318");

		private static Guid USB = new Guid("36fc9e60-c465-11cf-8056-444553540000");

		private static Guid Sensor = new Guid("5175d334-c371-4806-b3ba-71fd53c9258d");

		private static Guid Net = new Guid("4D36E972-E325-11CE-BFC1-08002BE10318");

		private static Guid CDROM = new Guid("4D36E965-E325-11CE-BFC1-08002BE10318");

		private static Guid DiskDrive = new Guid("4D36E967-E325-11CE-BFC1-08002BE10318");

		private static Guid Display = new Guid("4D36E968-E325-11CE-BFC1-08002BE10318");

		private static Guid FDC = new Guid("4D36E969-E325-11CE-BFC1-08002BE10318");

		private static Guid FloppyDisk = new Guid("4D36E980-E325-11CE-BFC1-08002BE10318");

		private static Guid HDC = new Guid("4D36E96A-E325-11CE-BFC1-08002BE10318");

		private static Guid HIDClass = new Guid("745A17A0-74D3-11D0-B6FE-00A0C90F57DA");

		private static Guid IEEE1394 = new Guid("6BDD1FC1-810F-11D0-BEC7-08002BE2092F");

		private static Guid Image = new Guid("6BDD1FC6-810F-11D0-BEC7-08002BE2092F");

		private static Guid Keyboard = new Guid("4D36E96B-E325-11CE-BFC1-08002BE10318");

		private static Guid Modem = new Guid("4D36E96D-E325-11CE-BFC1-08002BE10318");

		private static Guid Mouse = new Guid("4D36E96F-E325-11CE-BFC1-08002BE10318");

		private static Guid Media = new Guid("4D36E96C-E325-11CE-BFC1-08002BE10318");

		private static Guid Ports = new Guid("4D36E978-E325-11CE-BFC1-08002BE10318");

		private static Guid SCSIAdapter = new Guid("4D36E97B-E325-11CE-BFC1-08002BE10318");

		private static Guid SystemGuid = new Guid("4D36E97D-E325-11CE-BFC1-08002BE10318");

		[DllImport("setupapi.dll", SetLastError = true)]
		private static extern bool SetupDiEnumDeviceInfo(IntPtr deviceInfoSet, uint memberIndex, out SP_DEVINFO_DATA deviceInfoData);

		[DllImport("setupapi.dll", SetLastError = true)]
		private static extern bool SetupDiDestroyDeviceInfoList(IntPtr handle);

		[DllImport("setupapi.dll", SetLastError = true)]
		private static extern bool SetupDiSetClassInstallParams(IntPtr deviceInfoSet, [In] ref SP_DEVINFO_DATA deviceInfoData, [In] ref SP_PROPCHANGE_PARAMS classInstallParams, uint ClassInstallParamsSize);

		[DllImport("setupapi.dll", SetLastError = true)]
		private static extern IntPtr SetupDiGetClassDevsW([In] ref Guid ClassGuid, [MarshalAs(UnmanagedType.LPWStr)] string Enumerator, IntPtr parent, uint flags);

		[DllImport("setupapi.dll", SetLastError = true)]
		private static extern bool SetupDiChangeState(IntPtr deviceInfoSet, [In] ref SP_DEVINFO_DATA deviceInfoData);

		[DllImport("setupapi.dll", SetLastError = true)]
		private static extern bool SetupDiRemoveDevice(IntPtr deviceInfoSet, [In] ref SP_DEVINFO_DATA deviceInfoData);

		[DllImport("setupapi.dll", SetLastError = true)]
		private static extern bool SetupDiGetDeviceRegistryPropertyW(IntPtr DeviceInfoSet, [In] ref SP_DEVINFO_DATA DeviceInfoData, uint Property, out uint PropertyRegDataType, IntPtr PropertyBuffer, uint PropertyBufferSize, [In][Out] ref uint RequiredSize);

		[DllImport("setupapi.dll", SetLastError = true)]
		private static extern int CM_Get_DevNode_Status(ref int pulStatus, ref int pulProblemNumber, uint dnDevInst, int ulFlags);

		[DllImport("User32.dll")]
		private static extern int SendMessage(int hWnd, int Msg, int wParam, ref COPYDATASTRUCT lParam);

		[DllImport("user32.dll")]
		private static extern int FindWindow(string lpClassName, string lpWindowName);

		[DllImport("kernel32", CharSet = CharSet.Unicode)]
		public static extern int GetPrivateProfileString(string section, string key, string def, StringBuilder retStr, int bufferSize, string filePath);

		[DllImport("DataAddress.dll")]
		private static extern uint DataAddress(IntPtr data1);

		[DllImport("cfgmgr32.dll")]
		public static extern uint CM_Locate_DevNode(ref uint DevInst, string pDeviceID, uint Flags);

		[DllImport("cfgmgr32.dll", SetLastError = true)]
		public static extern uint CM_Reenumerate_DevNode(uint DevInst, uint Flags);

		public bool FoundI2CHID()
		{
			Guid ClassGuid = Guid.Empty;
			IntPtr zero = IntPtr.Zero;
			try
			{
				zero = SetupDiGetClassDevsW(ref ClassGuid, null, IntPtr.Zero, 4u);
				CheckError("SetupDiGetClassDevs");
				SP_DEVINFO_DATA deviceInfoData = default;
				deviceInfoData.cbSize = (uint)Marshal.SizeOf(deviceInfoData);
				uint num = 0u;
				while (true)
				{
					SetupDiEnumDeviceInfo(zero, num, out deviceInfoData);
					if ((long)Marshal.GetLastWin32Error() == 259)
					{
						return false;
					}
					CheckError("SetupDiEnumDeviceInfo");
					if (deviceInfoData.classGuid == HIDClass)
					{
						string text = null;
						try
						{
							text = GetStringPropertyForDevice(zero, deviceInfoData, 0u);
						}
						catch
						{
						}
						int pulStatus = 0;
						int pulProblemNumber = 0;
						if (CM_Get_DevNode_Status(ref pulStatus, ref pulProblemNumber, deviceInfoData.devInst, 0) == 0 && text != null && text.Contains("I2C"))
						{
							break;
						}
					}
					num++;
				}
				return true;
			}
			catch
			{
			}
			return false;
		}

		public bool FoundHauwei4G()
		{
			Guid ClassGuid = Guid.Empty;
			IntPtr intPtr = IntPtr.Zero;
			try
			{
				intPtr = SetupDiGetClassDevsW(ref ClassGuid, null, IntPtr.Zero, 4u);
				CheckError("SetupDiGetClassDevs");
				SP_DEVINFO_DATA deviceInfoData = default;
				deviceInfoData.cbSize = (uint)Marshal.SizeOf(deviceInfoData);
				uint num = 0u;
				while (true)
				{
					SetupDiEnumDeviceInfo(intPtr, num, out deviceInfoData);
					if ((long)Marshal.GetLastWin32Error() == 259)
					{
						return false;
					}
					CheckError("SetupDiEnumDeviceInfo");
					if (deviceInfoData.classGuid == Net)
					{
						string text = null;
						try
						{
							text = GetStringPropertyForDevice(intPtr, deviceInfoData, 1u);
						}
						catch
						{
						}
						if (text != null && (text.Contains("VID_12D1") || text.Contains("Vid_12D1")))
						{
							int pulStatus = 0;
							int pulProblemNumber = 0;
							if (CM_Get_DevNode_Status(ref pulStatus, ref pulProblemNumber, deviceInfoData.devInst, 0) == 0)
							{
								break;
							}
						}
					}
					num++;
				}
				return true;
			}
			finally
			{
				if (intPtr != IntPtr.Zero)
				{
					SetupDiDestroyDeviceInfoList(intPtr);
				}
			}
		}

		private int GetDevice()
		{
			Guid ClassGuid = Guid.Empty;
			IntPtr intPtr = IntPtr.Zero;
			try
			{
				intPtr = SetupDiGetClassDevsW(ref ClassGuid, null, IntPtr.Zero, 4u);
				CheckError("SetupDiGetClassDevs");
				SP_DEVINFO_DATA deviceInfoData = default;
				deviceInfoData.cbSize = (uint)Marshal.SizeOf(deviceInfoData);
				uint num = 0u;
				while (true)
				{
					SetupDiEnumDeviceInfo(intPtr, num, out deviceInfoData);
					if ((long)Marshal.GetLastWin32Error() == 259)
					{
						return 99;
					}
					CheckError("SetupDiEnumDeviceInfo");
					if (deviceInfoData.classGuid == Net)
					{
						string text = null;
						try
						{
							text = GetStringPropertyForDevice(intPtr, deviceInfoData, 1u);
						}
						catch
						{
						}
						if (text != null && (text.Contains("PCI\\VEN_8086&DEV_15B7") || text.Contains("PCI\\VEN_8086&DEV_15B8")))
						{
							int pulStatus = 0;
							int pulProblemNumber = 0;
							if (CM_Get_DevNode_Status(ref pulStatus, ref pulProblemNumber, deviceInfoData.devInst, 0) == 0)
							{
								break;
							}
						}
					}
					num++;
				}
				SetupDiRemoveDevice(intPtr, ref deviceInfoData);
				return 999;
			}
			finally
			{
				if (intPtr != IntPtr.Zero)
				{
					SetupDiDestroyDeviceInfoList(intPtr);
				}
			}
		}

		private static void CheckError(string message, int lasterror = -1)
		{
			int num = ((lasterror == -1) ? Marshal.GetLastWin32Error() : lasterror);
			if (num != 0)
			{
				throw new ApplicationException($"Error disabling hardware device (Code {num}): {message}");
			}
		}

		private static string GetStringPropertyForDevice(IntPtr info, SP_DEVINFO_DATA devdata, uint propId)
		{
			IntPtr intPtr = IntPtr.Zero;
			try
			{
				uint num = 512u;
				intPtr = Marshal.AllocHGlobal((int)num);
				uint RequiredSize = 0u;
				SetupDiGetDeviceRegistryPropertyW(info, ref devdata, propId, out var _, intPtr, num, ref RequiredSize);
				byte[] array = new byte[RequiredSize];
				Marshal.Copy(intPtr, array, 0, (int)RequiredSize);
				int lastWin32Error = Marshal.GetLastWin32Error();
				if ((long)lastWin32Error == 13)
				{
					return null;
				}
				CheckError("SetupDiGetDeviceProperty", lastWin32Error);
				return Encoding.Unicode.GetString(array);
			}
			finally
			{
				if (intPtr != IntPtr.Zero)
				{
					Marshal.FreeHGlobal(intPtr);
				}
			}
		}

		private int ScanForHardwareChanges()
		{
			uint DevInst = 0u;
			if (CM_Locate_DevNode(ref DevInst, null, 0u) != 0)
			{
				return -1;
			}
			if (CM_Reenumerate_DevNode(DevInst, 0u) != 0)
			{
				return -2;
			}
			return 0;
		}

		private void SetDevice(string HW_ID, uint action)
		{
			Guid ClassGuid = Guid.Empty;
			IntPtr intPtr = IntPtr.Zero;
			try
			{
				intPtr = SetupDiGetClassDevsW(ref ClassGuid, null, IntPtr.Zero, 4u);
				CheckError("SetupDiGetClassDevs");
				SP_DEVINFO_DATA deviceInfoData = default;
				deviceInfoData.cbSize = (uint)Marshal.SizeOf(deviceInfoData);
				uint num = 0u;
				while (true)
				{
					SetupDiEnumDeviceInfo(intPtr, num, out deviceInfoData);
					if ((long)Marshal.GetLastWin32Error() != 259)
					{
						string text = "";
						deviceInfoData.devInst.ToString();
						text = GetStringPropertyForDevice(intPtr, deviceInfoData, 1u);
						if (text != null && text.Contains(HW_ID))
						{
							SP_CLASSINSTALL_HEADER sP_CLASSINSTALL_HEADER = default;
							sP_CLASSINSTALL_HEADER.cbSize = (uint)Marshal.SizeOf(sP_CLASSINSTALL_HEADER);
							sP_CLASSINSTALL_HEADER.InstallFunction = 18u;
							SP_PROPCHANGE_PARAMS classInstallParams = new SP_PROPCHANGE_PARAMS
							{
								ClassInstallHeader = sP_CLASSINSTALL_HEADER,
								StateChange = action,
								Scope = 2u,
								HwProfile = 0u
							};
							SetupDiSetClassInstallParams(intPtr, ref deviceInfoData, ref classInstallParams, (uint)Marshal.SizeOf(classInstallParams));
							CheckError("SetupDiSetClassInstallParams");
							SetupDiChangeState(intPtr, ref deviceInfoData);
							Marshal.GetLastWin32Error();
							CheckError("SetupDiChangeState");
							break;
						}
						num++;
						continue;
					}
					break;
				}
			}
			catch
			{
			}
			finally
			{
				if (intPtr != IntPtr.Zero)
				{
					SetupDiDestroyDeviceInfoList(intPtr);
				}
			}
		}

		public string CardReaderID()
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Expected Obj, but got Unknown
			string result = "";
			try
			{
				ManagementObjectEnumerator enumerator = new ManagementObjectSearcher("root\\CIMV2", "SELECT * FROM Win32_PnPSignedDriver").Get().GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						ManagementObject val = (ManagementObject)enumerator.Current;
						if (((ManagementBaseObject)val)["ClassGuid"] != null && ((ManagementBaseObject)val)["ClassGuid"].ToString().Contains("4d36e970-e325-11ce-bfc1-08002be10318") && ((ManagementBaseObject)val)["Description"].ToString().Contains("CardReader"))
						{
							result = ((ManagementBaseObject)val)["HardWareID"].ToString();
						}
					}
				}
				finally
				{
					((IDisposable)enumerator)?.Dispose();
				}
			}
			catch
			{
			}
			return result;
		}

		public bool Check_SDHC_Card()
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			bool result = false;
			try
			{
				ManagementObjectEnumerator enumerator = new ManagementObjectSearcher("root\\CIMV2", "SELECT * FROM Win32_DiskDrive").Get().GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						if (((ManagementBaseObject)(ManagementObject)enumerator.Current)["Caption"].ToString().ToUpper().Contains("SDHC CARD"))
						{
							return true;
						}
					}
				}
				finally
				{
					((IDisposable)enumerator)?.Dispose();
				}
			}
			catch
			{
			}
			return result;
		}

		public void Device_Control(string cmd, string HWID)
		{
			DebugLog.WriteDbgLog2Inlog("w_arg254^" + Application.StartupPath + "\\devcon.exe " + cmd + " \"" + HWID + "\"");
		}
	}
	public static class DisplayManager
	{
		public static uint CDS_GLOBAL = 8u;

		public static uint CDS_UPDATEREGISTRY = 1u;

		public static uint CDS_RESET = 1073741824u;

		public static DisplaySettings GetCurrentSettings()
		{
			return CreateDisplaySettingsObject(-1, GetDeviceMode());
		}

		public static void SetDisplaySettings(DisplaySettings set)
		{
			SafeNativeMethods.DEVMODE lpDevMode = GetDeviceMode();
			lpDevMode.dmPelsWidth = (uint)set.Width;
			lpDevMode.dmPelsHeight = (uint)set.Height;
			lpDevMode.dmDisplayOrientation = (uint)set.Orientation;
			lpDevMode.dmBitsPerPel = (uint)set.BitCount;
			lpDevMode.dmDisplayFrequency = (uint)set.Frequency;
			uint dwflags = CDS_GLOBAL | CDS_UPDATEREGISTRY | CDS_RESET;
			DisplayChangeResult displayChangeResult = (DisplayChangeResult)SafeNativeMethods.ChangeDisplaySettings(ref lpDevMode, dwflags);
			string text = null;
			switch (displayChangeResult)
			{
			case DisplayChangeResult.BadDualView:
				text = Resources.InvalidOperation_Disp_Change_BadDualView;
				break;
			case DisplayChangeResult.BadParam:
				text = Resources.InvalidOperation_Disp_Change_BadParam;
				break;
			case DisplayChangeResult.BadFlags:
				text = Resources.InvalidOperation_Disp_Change_BadFlags;
				break;
			case DisplayChangeResult.NotUpdated:
				text = Resources.InvalidOperation_Disp_Change_NotUpdated;
				break;
			case DisplayChangeResult.BadMode:
				text = Resources.InvalidOperation_Disp_Change_BadMode;
				break;
			case DisplayChangeResult.Failed:
				text = Resources.InvalidOperation_Disp_Change_Failed;
				break;
			case DisplayChangeResult.Restart:
				text = Resources.InvalidOperation_Disp_Change_Restart;
				break;
			}
			if (text != null)
			{
				DebugLog.WriteDbgLog2Outlog("DisplayManager Error, " + text + ", DisplayFrequency=" + lpDevMode.dmDisplayFrequency);
			}
		}

		public static IEnumerator<DisplaySettings> GetModesEnumerator()
		{
			SafeNativeMethods.DEVMODE mode = default;
			mode.Initialize();
			int idx = 0;
			while (SafeNativeMethods.EnumDisplaySettings(null, idx, ref mode))
			{
				yield return CreateDisplaySettingsObject(idx++, mode);
			}
		}

		public static void RotateScreen(bool clockwise)
		{
			DisplaySettings currentSettings = GetCurrentSettings();
			int height = currentSettings.Height;
			currentSettings.Height = currentSettings.Width;
			currentSettings.Width = height;
			if (clockwise)
			{
				currentSettings.Orientation++;
			}
			else
			{
				currentSettings.Orientation--;
			}
			if (currentSettings.Orientation < Orientation.Default)
			{
				currentSettings.Orientation = Orientation.Clockwise270;
			}
			else if (currentSettings.Orientation > Orientation.Clockwise270)
			{
				currentSettings.Orientation = Orientation.Default;
			}
			SetDisplaySettings(currentSettings);
		}

		private static DisplaySettings CreateDisplaySettingsObject(int idx, SafeNativeMethods.DEVMODE mode)
		{
			return new DisplaySettings
			{
				Index = idx,
				Width = (int)mode.dmPelsWidth,
				Height = (int)mode.dmPelsHeight,
				Orientation = (Orientation)mode.dmDisplayOrientation,
				BitCount = (int)mode.dmBitsPerPel,
				Frequency = (int)mode.dmDisplayFrequency
			};
		}

		private static SafeNativeMethods.DEVMODE GetDeviceMode()
		{
			SafeNativeMethods.DEVMODE lpDevMode = default;
			lpDevMode.Initialize();
			if (SafeNativeMethods.EnumDisplaySettings(null, -1, ref lpDevMode))
			{
				return lpDevMode;
			}
			throw new InvalidOperationException(GetLastError());
		}

		private static string GetLastError()
		{
			int lastWin32Error = Marshal.GetLastWin32Error();
			if (SafeNativeMethods.FormatMessage(4864u, 2048u, (uint)lastWin32Error, 0u, out var lpBuffer, 0u, 0u) == 0)
			{
				return Resources.InvalidOperation_FatalError;
			}
			return lpBuffer;
		}
	}
	public enum Orientation
	{
		Default,
		Clockwise90,
		Clockwise180,
		Clockwise270
	}
	public struct DisplaySettings
	{
		public int Index { get; set; }

		public int Width { get; set; }

		public int Height { get; set; }

		public Orientation Orientation { get; set; }

		public int BitCount { get; set; }

		public int Frequency { get; set; }

		public override string ToString()
		{
			return string.Format(CultureInfo.CurrentCulture, "{0} by {1}, {2}, {3} Bit, {4} Hertz", new object[5]
			{
				Width,
				Height,
				(int)Orientation,
				BitCount,
				Frequency
			});
		}
	}
	internal enum DisplayChangeResult
	{
		BadDualView = -6,
		BadParam,
		BadFlags,
		NotUpdated,
		BadMode,
		Failed,
		Successful,
		Restart
	}
	public class FAN
	{
		public Global.FanArgs Fan_CPU = new Global.FanArgs();

		public Global.FanArgs Fan_GPU1 = new Global.FanArgs();

		public Global.FanArgs Fan_GPU2 = new Global.FanArgs();

		public int FanCount;

		public int InitFanMode;

		public int FanMode;

		public int FanOffset;

		public int TurboFanStatus;

		public int FanAPPVersion_Major;

		public int FanAPPVersion_Minor;

		public int FanAPPVersion_Revision;

		public int FanAPPVersion_Build;

		public int AntiDust_RunStatus;

		public int AntiDust_Scheduler_status;

		public int AntiDust_S_Day = 255;

		public int AntiDust_S_Resume = 1;

		public int AntiDust_S_Hour;

		public bool Support_MaxQ;

		public bool FanRusume;

		public bool SupportCustomFan = true;

		public void Read_WMI13()
		{
			byte[] array = new byte[256];
			array = Global.dchu.GetWMIPackage(13);
			FanCount = array[12];
			InitFanMode = array[14];
			if (InitFanMode == 5)
			{
				Support_MaxQ = true;
			}
			byte b = array[43];
			if (FanCount <= 1 || ((b >> 1) & 1) == 1)
			{
				SupportCustomFan = false;
			}
			if (!SupportCustomFan)
			{
				return;
			}
			Fan_CPU.T1 = array[16];
			Fan_CPU.D1 = (byte)Math.Round((double)(int)array[17] / 255.0 * 100.0, 0);
			Fan_CPU.T2 = (Fan_CPU.T2_Default = array[18]);
			Fan_CPU.D2 = (Fan_CPU.D2_Default = (byte)Math.Round((double)(int)array[19] / 255.0 * 100.0, 0));
			Fan_CPU.T3 = (Fan_CPU.T3_Default = array[20]);
			Fan_CPU.D3 = (Fan_CPU.D3_Default = (byte)Math.Round((double)(int)array[21] / 255.0 * 100.0, 0));
			Fan_CPU.T4 = 100;
			Fan_CPU.D4 = 100;
			if (Fan_CPU.D1 >= Fan_CPU.D2)
			{
				Fan_CPU.D2 = (byte)(Fan_CPU.D1 + 1);
				if (Fan_CPU.D2 >= Fan_CPU.D3)
				{
					Fan_CPU.D3 = (byte)(Fan_CPU.D2 + 1);
				}
				if (Fan_CPU.D3 >= Fan_CPU.D4)
				{
					Fan_CPU.D3 = (byte)(Fan_CPU.D4 - 1);
				}
			}
			if (Fan_CPU.D2 >= Fan_CPU.D3)
			{
				Fan_CPU.D3 = (byte)(Fan_CPU.D2 + 1);
				if (Fan_CPU.D3 >= Fan_CPU.D4)
				{
					Fan_CPU.D3 = (byte)(Fan_CPU.D4 - 1);
				}
				if (Fan_CPU.D2 >= Fan_CPU.D3)
				{
					Fan_CPU.D2 = (byte)(Fan_CPU.D3 - 1);
				}
			}
			if (Fan_CPU.D3 >= Fan_CPU.D4)
			{
				Fan_CPU.D3--;
				if (Fan_CPU.D2 >= Fan_CPU.D3)
				{
					Fan_CPU.D2 = (byte)(Fan_CPU.D3 - 1);
				}
			}
			Fan_CPU.D2_Default = Fan_CPU.D2;
			Fan_CPU.D3_Default = Fan_CPU.D3;
			Fan_GPU1.T1 = array[24];
			Fan_GPU1.D1 = (byte)Math.Round((double)(int)array[25] / 255.0 * 100.0, 0);
			Fan_GPU1.T2 = (Fan_GPU1.T2_Default = array[26]);
			Fan_GPU1.D2 = (Fan_GPU1.D2_Default = (byte)Math.Round((double)(int)array[27] / 255.0 * 100.0, 0));
			Fan_GPU1.T3 = (Fan_GPU1.T3_Default = array[28]);
			Fan_GPU1.D3 = (Fan_GPU1.D3_Default = (byte)Math.Round((double)(int)array[29] / 255.0 * 100.0, 0));
			Fan_GPU1.T4 = 100;
			Fan_GPU1.D4 = 100;
			if (Fan_GPU1.D1 >= Fan_GPU1.D2)
			{
				Fan_GPU1.D2 = (byte)(Fan_GPU1.D1 + 1);
				if (Fan_GPU1.D2 >= Fan_GPU1.D3)
				{
					Fan_GPU1.D3 = (byte)(Fan_GPU1.D2 + 1);
				}
				if (Fan_GPU1.D3 >= Fan_GPU1.D4)
				{
					Fan_GPU1.D3 = (byte)(Fan_GPU1.D4 - 1);
				}
			}
			if (Fan_GPU1.D2 >= Fan_GPU1.D3)
			{
				Fan_GPU1.D3 = (byte)(Fan_GPU1.D2 + 1);
				if (Fan_GPU1.D3 >= Fan_GPU1.D4)
				{
					Fan_GPU1.D3 = (byte)(Fan_GPU1.D4 - 1);
				}
				if (Fan_GPU1.D2 >= Fan_GPU1.D3)
				{
					Fan_GPU1.D2 = (byte)(Fan_GPU1.D3 - 1);
				}
			}
			if (Fan_GPU1.D3 >= Fan_GPU1.D4)
			{
				Fan_GPU1.D3--;
				if (Fan_GPU1.D2 >= Fan_GPU1.D3)
				{
					Fan_GPU1.D2 = (byte)(Fan_GPU1.D3 - 1);
				}
			}
			Fan_GPU1.D2_Default = Fan_GPU1.D2;
			Fan_GPU1.D3_Default = Fan_GPU1.D3;
			Fan_GPU2.T1 = array[32];
			Fan_GPU2.D1 = (byte)Math.Round((double)(int)array[33] / 255.0 * 100.0, 0);
			Fan_GPU2.T2 = (Fan_GPU2.T2_Default = array[34]);
			Fan_GPU2.D2 = (Fan_GPU2.D2_Default = (byte)Math.Round((double)(int)array[35] / 255.0 * 100.0, 0));
			Fan_GPU2.T3 = (Fan_GPU2.T3_Default = array[36]);
			Fan_GPU2.D3 = (Fan_GPU2.D3_Default = (byte)Math.Round((double)(int)array[37] / 255.0 * 100.0, 0));
			Fan_GPU2.T4 = 100;
			Fan_GPU2.D4 = 100;
			if (Fan_GPU2.D1 >= Fan_GPU2.D2)
			{
				Fan_GPU2.D2 = (byte)(Fan_GPU2.D1 + 1);
				if (Fan_GPU2.D2 >= Fan_GPU2.D3)
				{
					Fan_GPU2.D3 = (byte)(Fan_GPU2.D2 + 1);
				}
				if (Fan_GPU2.D3 >= Fan_GPU2.D4)
				{
					Fan_GPU2.D3 = (byte)(Fan_GPU2.D4 - 1);
				}
			}
			if (Fan_GPU2.D2 >= Fan_GPU2.D3)
			{
				Fan_GPU2.D3 = (byte)(Fan_GPU2.D2 + 1);
				if (Fan_GPU2.D3 >= Fan_GPU2.D4)
				{
					Fan_GPU2.D3 = (byte)(Fan_GPU2.D4 - 1);
				}
				if (Fan_GPU2.D2 >= Fan_GPU2.D3)
				{
					Fan_GPU2.D2 = (byte)(Fan_GPU2.D3 - 1);
				}
			}
			if (Fan_GPU2.D3 >= Fan_GPU2.D4)
			{
				Fan_GPU2.D3--;
				if (Fan_GPU2.D2 >= Fan_GPU2.D3)
				{
					Fan_GPU2.D2 = (byte)(Fan_GPU2.D3 - 1);
				}
			}
			Fan_GPU2.D2_Default = Fan_GPU2.D2;
			Fan_GPU2.D3_Default = Fan_GPU2.D3;
			string text = "";
			if (FanCount == 1)
			{
				text = "Get WMI 13 \nFan_CPU.T1=" + Fan_CPU.T1 + "\nFan_CPU.T2=" + Fan_CPU.T2 + "\nFan_CPU.T3=" + Fan_CPU.T3 + "\nFan_CPU.T4=" + Fan_CPU.T4 + "\nFan_CPU.T2_Default=" + Fan_CPU.T2_Default + "\nFan_CPU.T3_Default=" + Fan_CPU.T3_Default + "\nFan_CPU.D1=" + Fan_CPU.D1 + "\nFan_CPU.D2=" + Fan_CPU.D2 + "\nFan_CPU.D3=" + Fan_CPU.D3 + "\nFan_CPU.D4=" + Fan_CPU.D4 + "\nFan_CPU.D2_Default=" + Fan_CPU.D2_Default + "\nFan_CPU.D3_Default=" + Fan_CPU.D3_Default;
			}
			if (FanCount == 2)
			{
				text = text + "\n-------------------------------------------------\nFan_GPU1.T1=" + Fan_GPU1.T1 + "\nFan_GPU1.T2=" + Fan_GPU1.T2 + "\nFan_GPU1.T3=" + Fan_GPU1.T3 + "\nFan_GPU1.T4=" + Fan_GPU1.T4 + "\nFan_GPU1.T2_Default=" + Fan_GPU1.T2_Default + "\nFan_GPU1.T3_Default=" + Fan_GPU1.T3_Default + "\nFan_GPU1.D1=" + Fan_GPU1.D1 + "\nFan_GPU1.D2=" + Fan_GPU1.D2 + "\nFan_GPU1.D3=" + Fan_GPU1.D3 + "\nFan_GPU1.D4=" + Fan_GPU1.D4 + "\nFan_GPU1.D2_Default=" + Fan_GPU1.D2_Default + "\n Fan_GPU1.D3_Default=" + Fan_GPU1.D3_Default;
			}
			if (FanCount == 3)
			{
				text = text + "\n-------------------------------------------------\nFan_GPU2.T1=" + Fan_GPU2.T1 + "\nFan_GPU2.T2=" + Fan_GPU2.T2 + "\nFan_GPU2.T3=" + Fan_GPU2.T3 + "\nFan_GPU2.T4=" + Fan_GPU2.T4 + "\nFan_GPU2.T2_Default=" + Fan_GPU2.T2_Default + "\nFan_GPU2.T3_Default=" + Fan_GPU2.T3_Default + "\nFan_GPU2.D1=" + Fan_GPU2.D1 + "\nFan_GPU2.D2=" + Fan_GPU2.D2 + "\nFan_GPU2.D3=" + Fan_GPU2.D3 + "\nFan_GPU2.D4=" + Fan_GPU2.D4 + "\nFan_GPU2.D2_Default=" + Fan_GPU2.D2_Default + "\n Fan_GPU2.D3_Default=" + Fan_GPU2.D3_Default;
			}
			if (FanCount != 0)
			{
				DebugLog.WriteDbgLog2Outlog(text);
			}
		}

		public void SetCustomFanTable()
		{
			Load_Rxx();
			byte[] array = new byte[256];
			array[2] = Fan_CPU.T2;
			array[3] = (byte)Math.Round((double)(int)Fan_CPU.D2 / 100.0 * 255.0, 0);
			array[4] = Fan_CPU.T3;
			array[5] = (byte)Math.Round((double)(int)Fan_CPU.D3 / 100.0 * 255.0, 0);
			array[6] = Fan_GPU1.T2;
			array[7] = (byte)Math.Round((double)(int)Fan_GPU1.D2 / 100.0 * 255.0, 0);
			array[8] = Fan_GPU1.T3;
			array[9] = (byte)Math.Round((double)(int)Fan_GPU1.D3 / 100.0 * 255.0, 0);
			array[10] = Fan_GPU2.T2;
			array[11] = (byte)Math.Round((double)(int)Fan_GPU2.D2 / 100.0 * 255.0, 0);
			array[12] = Fan_GPU2.T3;
			array[13] = (byte)Math.Round((double)(int)Fan_GPU2.D3 / 100.0 * 255.0, 0);
			array[14] = (byte)(Fan_CPU.R12 >> 8);
			array[15] = (byte)(Fan_CPU.R12 & 0xFF);
			array[16] = (byte)(Fan_CPU.R23 >> 8);
			array[17] = (byte)(Fan_CPU.R23 & 0xFF);
			array[18] = (byte)(Fan_CPU.R34 >> 8);
			array[19] = (byte)(Fan_CPU.R34 & 0xFF);
			array[20] = (byte)(Fan_GPU1.R12 >> 8);
			array[21] = (byte)(Fan_GPU1.R12 & 0xFF);
			array[22] = (byte)(Fan_GPU1.R23 >> 8);
			array[23] = (byte)(Fan_GPU1.R23 & 0xFF);
			array[24] = (byte)(Fan_GPU1.R34 >> 8);
			array[25] = (byte)(Fan_GPU1.R34 & 0xFF);
			array[26] = (byte)(Fan_GPU2.R12 >> 8);
			array[27] = (byte)(Fan_GPU2.R12 & 0xFF);
			array[28] = (byte)(Fan_GPU2.R23 >> 8);
			array[29] = (byte)(Fan_GPU2.R23 & 0xFF);
			array[30] = (byte)(Fan_GPU2.R34 >> 8);
			array[31] = (byte)(Fan_GPU2.R34 & 0xFF);
			Global.dchu.SetWMIPackage(14, array);
		}

		public void Read_FanInfo()
		{
			byte[] array = new byte[256];
			array = Global.dchu.ReadAppSettings(4, 0, 256);
			InitFanMode = array[4];
			if (InitFanMode == 5)
			{
				Support_MaxQ = true;
			}
			FanMode = array[5];
			FanCount = array[6];
			if (!Global.features.SupportFanOffset)
			{
				FanOffset = 0;
			}
			else
			{
				FanOffset = array[7];
			}
			TurboFanStatus = array[8];
			Fan_CPU.D1 = array[16];
			Fan_CPU.D2 = array[17];
			Fan_CPU.D3 = array[18];
			Fan_CPU.D4 = 100;
			Fan_CPU.D2_Default = array[20];
			Fan_CPU.D3_Default = array[21];
			Fan_CPU.T1 = array[22];
			Fan_CPU.T2 = array[23];
			Fan_CPU.T3 = array[24];
			Fan_CPU.T4 = 100;
			Fan_CPU.T2_Default = array[26];
			Fan_CPU.T3_Default = array[27];
			Fan_CPU.R12 = (array[29] << 8) + array[28];
			Fan_CPU.R23 = (array[31] << 8) + array[30];
			Fan_CPU.R34 = (array[33] << 8) + array[32];
			Fan_GPU1.D1 = array[34];
			Fan_GPU1.D2 = array[35];
			Fan_GPU1.D3 = array[36];
			Fan_GPU1.D4 = 100;
			Fan_GPU1.D2_Default = array[38];
			Fan_GPU1.D3_Default = array[39];
			Fan_GPU1.T1 = array[40];
			Fan_GPU1.T2 = array[41];
			Fan_GPU1.T3 = array[42];
			Fan_GPU1.T4 = 100;
			Fan_GPU1.T2_Default = array[44];
			Fan_GPU1.T3_Default = array[45];
			Fan_GPU1.R12 = (array[47] << 8) + array[46];
			Fan_GPU1.R23 = (array[49] << 8) + array[48];
			Fan_GPU1.R34 = (array[51] << 8) + array[50];
			Fan_GPU2.D1 = array[52];
			Fan_GPU2.D2 = array[53];
			Fan_GPU2.D3 = array[54];
			Fan_GPU2.D4 = 100;
			Fan_GPU2.D2_Default = array[56];
			Fan_GPU2.D3_Default = array[57];
			Fan_GPU2.T1 = array[58];
			Fan_GPU2.T2 = array[59];
			Fan_GPU2.T3 = array[60];
			Fan_GPU2.T4 = 100;
			Fan_GPU2.T2_Default = array[62];
			Fan_GPU2.T3_Default = array[63];
			Fan_GPU2.R12 = (array[65] << 8) + array[64];
			Fan_GPU2.R23 = (array[67] << 8) + array[66];
			Fan_GPU2.R34 = (array[69] << 8) + array[68];
			string text = "";
			if (FanCount == 1)
			{
				text = "Get Reg APP Data \nFan_CPU.T1=" + Fan_CPU.T1 + "\nFan_CPU.T2=" + Fan_CPU.T2 + "\nFan_CPU.T3=" + Fan_CPU.T3 + "\nFan_CPU.T4=" + Fan_CPU.T4 + "\nFan_CPU.T2_Default=" + Fan_CPU.T2_Default + "\nFan_CPU.T3_Default=" + Fan_CPU.T3_Default + "\nFan_CPU.D1=" + Fan_CPU.D1 + "\nFan_CPU.D2=" + Fan_CPU.D2 + "\nFan_CPU.D3=" + Fan_CPU.D3 + "\nFan_CPU.D4=" + Fan_CPU.D4 + "\nFan_CPU.D2_Default=" + Fan_CPU.D2_Default + "\nFan_CPU.D3_Default=" + Fan_CPU.D3_Default;
			}
			if (FanCount == 2)
			{
				text = text + "\n-------------------------------------------------\nFan_GPU1.T1=" + Fan_GPU1.T1 + "\nFan_GPU1.T2=" + Fan_GPU1.T2 + "\nFan_GPU1.T3=" + Fan_GPU1.T3 + "\nFan_GPU1.T4=" + Fan_GPU1.T4 + "\nFan_GPU1.T2_Default=" + Fan_GPU1.T2_Default + "\nFan_GPU1.T3_Default=" + Fan_GPU1.T3_Default + "\nFan_GPU1.D1=" + Fan_GPU1.D1 + "\nFan_GPU1.D2=" + Fan_GPU1.D2 + "\nFan_GPU1.D3=" + Fan_GPU1.D3 + "\nFan_GPU1.D4=" + Fan_GPU1.D4 + "\nFan_GPU1.D2_Default=" + Fan_GPU1.D2_Default + "\n Fan_GPU1.D3_Default=" + Fan_GPU1.D3_Default;
			}
			if (FanCount == 3)
			{
				text = text + "\n-------------------------------------------------\nFan_GPU2.T1=" + Fan_GPU2.T1 + "\nFan_GPU2.T2=" + Fan_GPU2.T2 + "\nFan_GPU2.T3=" + Fan_GPU2.T3 + "\nFan_GPU2.T4=" + Fan_GPU2.T4 + "\nFan_GPU2.T2_Default=" + Fan_GPU2.T2_Default + "\nFan_GPU2.T3_Default=" + Fan_GPU2.T3_Default + "\nFan_GPU2.D1=" + Fan_GPU2.D1 + "\nFan_GPU2.D2=" + Fan_GPU2.D2 + "\nFan_GPU2.D3=" + Fan_GPU2.D3 + "\nFan_GPU2.D4=" + Fan_GPU2.D4 + "\nFan_GPU2.D2_Default=" + Fan_GPU2.D2_Default + "\n Fan_GPU2.D3_Default=" + Fan_GPU2.D3_Default;
			}
			if (FanCount != 0)
			{
				DebugLog.WriteDbgLog2Outlog(text);
			}
			if (Global.features.SupportAntiDust_Fan)
			{
				UpdateSystemTime();
				AntiDust_RunStatus = array[80];
				AntiDust_Scheduler_status = array[81];
				if (AntiDust_Scheduler_status == 0)
				{
					SetAntiDust_Scheduler(1, 127, 0);
					return;
				}
				AntiDust_S_Day = array[82] & 0x7F;
				AntiDust_S_Resume = array[82] >> 7;
				AntiDust_S_Hour = array[83];
			}
		}

		public void Load_Rxx()
		{
			Fan_CPU.R12 = (int)Math.Round((double)(Fan_CPU.D2 - Fan_CPU.D1) / (double)(Fan_CPU.T2 - Fan_CPU.T1) * 2.55 * 16.0, 0);
			Fan_CPU.R23 = (int)Math.Round((double)(Fan_CPU.D3 - Fan_CPU.D2) / (double)(Fan_CPU.T3 - Fan_CPU.T2) * 2.55 * 16.0, 0);
			Fan_CPU.R34 = (int)Math.Round((double)(Fan_CPU.D4 - Fan_CPU.D3) / (double)(Fan_CPU.T4 - Fan_CPU.T3) * 2.55 * 16.0, 0);
			Fan_GPU1.R12 = (int)Math.Round((double)(Fan_GPU1.D2 - Fan_GPU1.D1) / (double)(Fan_GPU1.T2 - Fan_GPU1.T1) * 2.55 * 16.0, 0);
			Fan_GPU1.R23 = (int)Math.Round((double)(Fan_GPU1.D3 - Fan_GPU1.D2) / (double)(Fan_GPU1.T3 - Fan_GPU1.T2) * 2.55 * 16.0, 0);
			Fan_GPU1.R34 = (int)Math.Round((double)(Fan_GPU1.D4 - Fan_GPU1.D3) / (double)(Fan_GPU1.T4 - Fan_GPU1.T3) * 2.55 * 16.0, 0);
			Fan_GPU2.R12 = (int)Math.Round((double)(Fan_GPU2.D2 - Fan_GPU2.D1) / (double)(Fan_GPU2.T2 - Fan_GPU2.T1) * 2.55 * 16.0, 0);
			Fan_GPU2.R23 = (int)Math.Round((double)(Fan_GPU2.D3 - Fan_GPU2.D2) / (double)(Fan_GPU2.T3 - Fan_GPU2.T2) * 2.55 * 16.0, 0);
			Fan_GPU2.R34 = (int)Math.Round((double)(Fan_GPU2.D4 - Fan_GPU2.D3) / (double)(Fan_GPU2.T4 - Fan_GPU2.T3) * 2.55 * 16.0, 0);
		}

		public void SetFanInfo()
		{
			byte[] array = new byte[256];
			array[0] = (byte)Global.fan.FanAPPVersion_Major;
			array[1] = (byte)Global.fan.FanAPPVersion_Minor;
			array[2] = (byte)Global.fan.FanAPPVersion_Build;
			array[3] = (byte)Global.fan.FanAPPVersion_Revision;
			array[4] = (byte)InitFanMode;
			array[5] = (byte)FanMode;
			array[6] = (byte)FanCount;
			array[7] = (byte)FanOffset;
			array[8] = (byte)TurboFanStatus;
			if (SupportCustomFan)
			{
				array[16] = Fan_CPU.D1;
				array[17] = Fan_CPU.D2;
				array[18] = Fan_CPU.D3;
				array[19] = 100;
				array[20] = Fan_CPU.D2_Default;
				array[21] = Fan_CPU.D3_Default;
				array[22] = Fan_CPU.T1;
				array[23] = Fan_CPU.T2;
				array[24] = Fan_CPU.T3;
				array[25] = 100;
				array[26] = Fan_CPU.T2_Default;
				array[27] = Fan_CPU.T3_Default;
				array[28] = (byte)(Fan_CPU.R12 & 0xFF);
				array[29] = (byte)(Fan_CPU.R12 >> 8);
				array[30] = (byte)(Fan_CPU.R23 & 0xFF);
				array[31] = (byte)(Fan_CPU.R23 >> 8);
				array[32] = (byte)(Fan_CPU.R34 & 0xFF);
				array[33] = (byte)(Fan_CPU.R34 >> 8);
				array[34] = Fan_GPU1.D1;
				array[35] = Fan_GPU1.D2;
				array[36] = Fan_GPU1.D3;
				array[37] = 100;
				array[38] = Fan_GPU1.D2_Default;
				array[39] = Fan_GPU1.D3_Default;
				array[40] = Fan_GPU1.T1;
				array[41] = Fan_GPU1.T2;
				array[42] = Fan_GPU1.T3;
				array[43] = 100;
				array[44] = Fan_GPU1.T2_Default;
				array[45] = Fan_GPU1.T3_Default;
				array[46] = (byte)(Fan_GPU1.R12 & 0xFF);
				array[47] = (byte)(Fan_GPU1.R12 >> 8);
				array[48] = (byte)(Fan_GPU1.R23 & 0xFF);
				array[49] = (byte)(Fan_GPU1.R23 >> 8);
				array[50] = (byte)(Fan_GPU1.R34 & 0xFF);
				array[51] = (byte)(Fan_GPU1.R34 >> 8);
				array[52] = Fan_GPU2.D1;
				array[53] = Fan_GPU2.D2;
				array[54] = Fan_GPU2.D3;
				array[55] = 100;
				array[56] = Fan_GPU2.D2_Default;
				array[57] = Fan_GPU2.D3_Default;
				array[58] = Fan_GPU2.T1;
				array[59] = Fan_GPU2.T2;
				array[60] = Fan_GPU2.T3;
				array[61] = 100;
				array[62] = Fan_GPU2.T2_Default;
				array[63] = Fan_GPU2.T3_Default;
				array[64] = (byte)(Fan_GPU2.R12 & 0xFF);
				array[65] = (byte)(Fan_GPU2.R12 >> 8);
				array[66] = (byte)(Fan_GPU2.R23 & 0xFF);
				array[67] = (byte)(Fan_GPU2.R23 >> 8);
				array[68] = (byte)(Fan_GPU2.R34 & 0xFF);
				array[69] = (byte)(Fan_GPU2.R34 >> 8);
				DebugLog.WriteDbgLog2Outlog("Set APP Data \nFan_CPU.T1=" + Fan_CPU.T1 + "\nFan_CPU.T2=" + Fan_CPU.T2 + "\nFan_CPU.T3=" + Fan_CPU.T3 + "\nFan_CPU.T4=" + Fan_CPU.T4 + "\nFan_CPU.T2_Default=" + Fan_CPU.T2_Default + "\nFan_CPU.T3_Default=" + Fan_CPU.T3_Default + "\nFan_CPU.D1=" + Fan_CPU.D1 + "\nFan_CPU.D2=" + Fan_CPU.D2 + "\nFan_CPU.D3=" + Fan_CPU.D3 + "\nFan_CPU.D4=" + Fan_CPU.D4 + "\nFan_CPU.D2_Default=" + Fan_CPU.D2_Default + "\nFan_CPU.D3_Default=" + Fan_CPU.D3_Default + "\n-------------------------------------------------\nFan_GPU1.T1=" + Fan_GPU1.T1 + "\nFan_GPU1.T2=" + Fan_GPU1.T2 + "\nFan_GPU1.T3=" + Fan_GPU1.T3 + "\nFan_GPU1.T4=" + Fan_GPU1.T4 + "\nFan_GPU1.T2_Default=" + Fan_GPU1.T2_Default + "\nFan_GPU1.T3_Default=" + Fan_GPU1.T3_Default + "\nFan_GPU1.D1=" + Fan_GPU1.D1 + "\nFan_GPU1.D2=" + Fan_GPU1.D2 + "\nFan_GPU1.D3=" + Fan_GPU1.D3 + "\nFan_GPU1.D4=" + Fan_GPU1.D4 + "\nFan_GPU1.D2_Default=" + Fan_GPU1.D2_Default + "\n Fan_GPU1.D3_Default=" + Fan_GPU1.D3_Default + "\n-------------------------------------------------\nFan_GPU2.T1=" + Fan_GPU2.T1 + "\nFan_GPU2.T2=" + Fan_GPU2.T2 + "\nFan_GPU2.T3=" + Fan_GPU2.T3 + "\nFan_GPU2.T4=" + Fan_GPU2.T4 + "\nFan_GPU2.T2_Default=" + Fan_GPU2.T2_Default + "\nFan_GPU2.T3_Default=" + Fan_GPU2.T3_Default + "\nFan_GPU2.D1=" + Fan_GPU2.D1 + "\nFan_GPU2.D2=" + Fan_GPU2.D2 + "\nFan_GPU2.D3=" + Fan_GPU2.D3 + "\nFan_GPU2.D4=" + Fan_GPU2.D4 + "\nFan_GPU2.D2_Default=" + Fan_GPU2.D2_Default + "\n Fan_GPU2.D3_Default=" + Fan_GPU2.D3_Default);
			}
			Global.dchu.WriteAppSettings(4, 0, 256, array);
		}

		public void SetFanOffset(byte offset)
		{
			int data = (int)Math.Round(255.0 * ((double)(int)offset / 100.0), 0);
			Global.dchu.SetWMI(121, 14, (uint)data);
			byte[] buffer = new byte[1] { offset };
			Global.dchu.WriteAppSettings(4, 7, 1, buffer);
		}

		public void Load_FanMode_Info()
		{
			Read_FanInfo();
			if (Fan_CPU.D1 == 0 && Fan_CPU.T1 == 0)
			{
				Global.dchu.SetWMI(121, 34, 1u);
				Read_WMI13();
				SetFanInfo();
			}
			SetFanOffset((byte)FanOffset);
			if (SupportCustomFan)
			{
				SetCustomFanTable();
			}
		}

		public void Load_FanMode_forFn_3(int SituationalMode)
		{
			byte[] array = new byte[1];
			switch (SituationalMode)
			{
			case 0:
				array[0] = 0;
				break;
			case 1:
				array[0] = 0;
				break;
			case 2:
				array[0] = 0;
				break;
			case 3:
				if (Support_MaxQ)
				{
					array[0] = 5;
				}
				else
				{
					array[0] = 0;
				}
				break;
			}
			Global.dchu.WriteAppSettings(4, 5, 1, array);
		}

		public void KeepFanMode(int SituationalMode)
		{
			if (FanMode == 6)
			{
				Global.dchu.SetWMI(121, 1, (uint)FanMode);
				byte[] buffer = new byte[1] { (byte)FanMode };
				Global.dchu.WriteAppSettings(4, 5, 1, buffer);
				DebugLog.WriteDbgLog2Outlog("SetFanMode: 6(Custom)");
			}
		}

		public void Fn1_ChangeFanMode(byte mode)
		{
			byte[] buffer = new byte[1] { mode };
			Global.dchu.WriteAppSettings(4, 5, 1, buffer);
		}

		public void RunAntiDustMode()
		{
			Global.dchu.SetWMI(121, 41, 1u);
			AntiDust_Now();
		}

		public void AntiDust_Now()
		{
			AntiDust_RunStatus = 1;
			byte[] buffer = new byte[1] { 1 };
			Global.dchu.WriteAppSettings(4, 80, 1, buffer);
		}

		public void AntiDust_Done()
		{
			AntiDust_RunStatus = 0;
			byte[] buffer = new byte[1] { 0 };
			Global.dchu.WriteAppSettings(4, 80, 1, buffer);
		}

		public void SetAntiDust_Scheduler(int Resume, int Day, int Hour)
		{
			int data = Day + (Resume << 7) + (Hour << 8);
			Global.dchu.SetWMI(121, 40, (uint)data);
			AntiDust_S_Day = Day;
			AntiDust_S_Resume = Resume;
			AntiDust_S_Hour = Hour;
			byte[] buffer = new byte[5]
			{
				1,
				(byte)(Day + (Resume << 7)),
				(byte)Hour,
				0,
				0
			};
			Global.dchu.WriteAppSettings(4, 81, 5, buffer);
		}

		public void UpdateSystemTime()
		{
			int dayOfWeek = (int)DateTime.Now.DayOfWeek;
			int data = DateTime.Now.Second + (DateTime.Now.Minute << 6) + (DateTime.Now.Hour << 12) + (dayOfWeek << 17);
			Global.dchu.SetWMI(118, 1, (uint)data);
		}
	}
	public class GPU
	{
		private delegate int InitGPU_API();

		private delegate int Get_GPU_TotalNumber();

		private delegate IntPtr Get_GPU_name();

		private delegate int Get_GPU_Overclock_Max();

		private delegate int Get_GPU_Overclock_rangeMax();

		private delegate int Get_GPU_Overclock_rangeMin();

		private delegate int Set_GPU_Number(int number);

		private delegate int Get_Memory_range_max();

		private delegate int Get_Memory_range_min();

		private delegate int Get_NVDeviceID(int number);

		private delegate void Lock_Frequency(int GPUindex, int freqkHz);

		private delegate int Get_GPU_Base_Clock();

		private delegate int Set_CoreOC(int index, int offset);

		private delegate int Set_MEMOC(int index, int offset);

		public string GPUName = "";

		public string GPUName2 = "";

		public string GetNV_Driver_version = "";

		public int GPUOCMax;

		public int GPUOCMin;

		public int MEMOCMax;

		public int MEMOCMin;

		public int GPUOCRange;

		public int MemoryOCRange;

		public int NVdeviceID;

		public int GPUOCMax2;

		public int GPUOCMin2;

		public int MEMOCMax2;

		public int MEMOCMin2;

		public int GPUOCRange2;

		public int MemoryOCRange2;

		public int NVdeviceID2;

		public int GPU_TotalNumber;

		public int SupportGPUOC_WMI;

		public int SupportGPUcustom_WMI;

		public int NVBaseClock = 1400;

		public int NVIDAI_Lock_Frequency;

		public int NVIDAI_Lock_Frequency2;

		private Timer CheckNVIDIA_Ready;

		public int Check_NVReady_Count = 10;

		public int Default_CoreOC;

		public int Default_VRAMOC;

		public bool NVReady;

		public bool FirstRun;

		public int limitClock_entertainment;

		public int limitClock_performance;

		public int limitClock_powerSaving;

		public int limitClock_quiet;

		public int NV_Driver_Version;

		[DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
		private static extern IntPtr LoadLibrary(string name);

		[DllImport("kernel32.dll", CharSet = CharSet.Ansi, SetLastError = true)]
		private static extern IntPtr GetProcAddress(IntPtr hModule, string name);

		[DllImport("kernel32", CharSet = CharSet.Auto, SetLastError = true)]
		private static extern bool FreeLibrary(IntPtr hModule);

		public void Init_GPU()
		{
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Expected Obj, but got Unknown
			byte[] buffer = new byte[1];
			Global.dchu.WriteAppSettings(5, 9, 1, buffer);
			if (Global.features.SupportGPUcustom_WMI == 1 || Global.features.SupportGPUOC || Global.fan.FanCount > 1)
			{
				CheckNVIDIA_Ready = new Timer();
				CheckNVIDIA_Ready.Tick += CheckNVIDIA_Ready_Tick;
				CheckNVIDIA_Ready.Interval = 100;
				string text = Application.StartupPath + "\\ControlGPU.exe";
				DebugLog.WriteDbgLog2Inlog("w_arg255^" + text + "^info");
				CheckNVIDIA_Ready.Start();
			}
			else
			{
				DebugLog.WriteDbgLog2Outlog("NotSupportGPUOC");
			}
		}

		private void CheckNVIDIA_Ready_Tick(object sender, EventArgs e)
		{
			CheckNVIDIA_Ready.Interval = 5000;
			CheckNVIDIA_Ready.Stop();
			Check_NVReady_Count--;
			if (Check_NVReady_Count >= 0 && GetGPU_Info() != 0)
			{
				CheckNVIDIA_Ready.Start();
			}
		}

		public int GetGPU_Info()
		{
			try
			{
				byte[] array = new byte[2];
				array = Global.dchu.ReadAppSettings(5, 0, 2);
				NVdeviceID = (array[1] << 8) + array[0];
				byte[] array2 = new byte[4];
				array2 = Global.dchu.ReadAppSettings(5, 6, 7);
				GPU_TotalNumber = array2[0];
				NVBaseClock = (array2[2] << 8) + array2[1];
				NVReady = Convert.ToBoolean(array2[3]);
				NV_Driver_Version = (array2[6] << 16) + (array2[5] << 8) + array2[4];
				workaround_GC6();
				if (!NVReady)
				{
					string text = Application.StartupPath + "\\ControlGPU.exe";
					DebugLog.WriteDbgLog2Inlog("w_arg255^" + text + "^info");
					return 9999;
				}
				LimitNVGPU_Clock();
				if (Global.features.SupportGPUcustom_WMI == 1)
				{
					Read_Custom_offset();
				}
				else
				{
					byte[] buffer = new byte[256];
					Global.dchu.WriteAppSettings(5, 0, 6, buffer);
				}
				if (Global.features.OCLoadDefault || FirstRun || Global.features.LoadDefault || (Global.features.SupportGPUcustom_WMI == 1 && !Global.features.SupportGPUOC))
				{
					byte[] array3 = new byte[8];
					byte[] array4 = new byte[4];
					array4 = Global.dchu.ReadAppSettings(5, 2, 4);
					array3[0] = array4[0];
					array3[1] = array4[1];
					array3[2] = array4[2];
					array3[3] = array4[3];
					array3[4] = array4[0];
					array3[5] = array4[1];
					array3[6] = array4[2];
					array3[7] = array4[3];
					Global.dchu.WriteAppSettings(5, 16, 8, array3);
					DebugLog.WriteDbgLog2Outlog("GPU Load Default");
					FirstRun = false;
				}
				byte[] array5 = Global.dchu.ReadAppSettings(1, 1, 1);
				NVReady = true;
				Load_GPU_forFn_3(array5[0]);
				return 0;
			}
			catch
			{
				DebugLog.WriteDbgLog2Outlog("GPU Init error");
				return 8888;
			}
		}

		public void Load_GPU_forFn_3(int SituationalMode)
		{
			if (!NVReady)
			{
				return;
			}
			switch (SituationalMode)
			{
			case 0:
				if (Global.features.SupportLimitGPUClock)
				{
					Set_NVIDIA_Lock_Frequency(limitClock_quiet);
				}
				else
				{
					Set_NVIDIA_Lock_Frequency(0);
				}
				if (Global.features.SupportAllModeGPUOC)
				{
					Load_OC();
				}
				else
				{
					Load_OC_OFF();
				}
				break;
			case 1:
				if (Global.features.SupportLimitGPUClock && limitClock_powerSaving != 0)
				{
					Set_NVIDIA_Lock_Frequency(limitClock_powerSaving);
				}
				else
				{
					Set_NVIDIA_Lock_Frequency(NVBaseClock);
				}
				if (Global.features.SupportAllModeGPUOC)
				{
					Load_OC();
				}
				else
				{
					Load_OC_OFF();
				}
				break;
			case 2:
				Global.BAT_PowerStatus.UpdatePowerInfo();
				if (Global.BAT_PowerStatus.PowerLineStatus == PowerLineStatus.Online)
				{
					if (Global.features.SupportLimitGPUClock)
					{
						Set_NVIDIA_Lock_Frequency(limitClock_performance);
					}
					else
					{
						Set_NVIDIA_Lock_Frequency(0);
					}
					Load_OC();
				}
				else
				{
					Load_OC_OFF();
				}
				break;
			case 3:
				if (Global.features.SupportLimitGPUClock)
				{
					Set_NVIDIA_Lock_Frequency(limitClock_entertainment);
				}
				else
				{
					Set_NVIDIA_Lock_Frequency(0);
				}
				if (Global.features.SupportAllModeGPUOC)
				{
					Load_OC();
				}
				else
				{
					Load_OC_OFF();
				}
				break;
			}
		}

		public void GPU_Turbo_off()
		{
			Set_NVIDIA_Lock_Frequency(NVBaseClock);
		}

		public void Load_OC()
		{
			int num = 0;
			int num2 = 0;
			byte[] array = Global.dchu.ReadAppSettings(5, 16, 8);
			num = (((array[1] & 0x80) != 128) ? (array[0] + (array[1] << 8)) : (array[0] + (array[1] << 8) - 65535));
			num2 = (((array[3] & 0x80) != 128) ? (array[2] + (array[3] << 8)) : (array[2] + (array[3] << 8) - 65535));
			Set_Increment(0, num, num2);
			if (GPU_TotalNumber >= 2)
			{
				int num3 = 0;
				int num4 = 0;
				num3 = (((array[5] & 0x80) != 128) ? (array[4] + (array[5] << 8)) : (array[4] + (array[5] << 8) - 65535));
				num4 = (((array[7] & 0x80) != 128) ? (array[6] + (array[7] << 8)) : (array[6] + (array[7] << 8) - 65535));
				Set_Increment(1, num3, num4);
			}
		}

		public void Load_OC_OFF()
		{
			if (NVReady)
			{
				Set_Increment(0, 0, 0);
				if (GPU_TotalNumber >= 2)
				{
					Set_Increment(1, 0, 0);
				}
			}
		}

		private void Load_OC_Default()
		{
			Set_Increment(0, Default_CoreOC, Default_VRAMOC);
			if (GPU_TotalNumber >= 2)
			{
				Set_Increment(1, Default_CoreOC, Default_VRAMOC);
			}
		}

		public void Set_NVIDIA_Lock_Frequency(int Freq)
		{
			string text = Application.StartupPath + "\\ControlGPU.exe";
			DebugLog.WriteDbgLog2Inlog("w_arg255^" + text + "^set_lock_frequency:" + Freq);
		}

		public void Set_Increment(int index, int CORE_Freq, int MEM_Freq)
		{
			string text = Application.StartupPath + "\\ControlGPU.exe";
			DebugLog.WriteDbgLog2Inlog("w_arg255^" + text + "^set_increment:" + index + ":" + CORE_Freq + ":" + MEM_Freq);
		}

		public void Read_Custom_offset()
		{
			byte[] array = new byte[256];
			array = Global.dchu.GetWMIPackage(17);
			int num = array[48] + (array[49] << 8);
			int num2 = array[50] + (array[51] << 8);
			int num3 = array[64] + (array[65] << 8);
			int num4 = array[66] + (array[67] << 8);
			int num5 = array[80] + (array[81] << 8);
			int num6 = array[82] + (array[83] << 8);
			int num7 = array[96] + (array[97] << 8);
			int num8 = array[98] + (array[99] << 8);
			if (NVdeviceID == num || NVdeviceID == num2)
			{
				if ((array[35] & 0x80) == 128)
				{
					Default_CoreOC = array[52] + (array[53] << 8) - 65535;
				}
				else
				{
					Default_CoreOC = array[52] + (array[53] << 8);
				}
				if ((array[37] & 0x80) == 128)
				{
					Default_VRAMOC = array[54] + (array[55] << 8) - 65535;
				}
				else
				{
					Default_VRAMOC = array[54] + (array[55] << 8);
				}
			}
			else if (NVdeviceID == num3 || NVdeviceID == num4)
			{
				if ((array[45] & 0x80) == 128)
				{
					Default_CoreOC = array[68] + (array[69] << 8) - 65535;
				}
				else
				{
					Default_CoreOC = array[68] + (array[69] << 8);
				}
				if ((array[47] & 0x80) == 128)
				{
					Default_VRAMOC = array[70] + (array[71] << 8) - 65535;
				}
				else
				{
					Default_VRAMOC = array[70] + (array[71] << 8);
				}
			}
			else if (NVdeviceID == num5 || NVdeviceID == num6)
			{
				if ((array[55] & 0x80) == 128)
				{
					Default_CoreOC = array[84] + (array[85] << 8) - 65535;
				}
				else
				{
					Default_CoreOC = array[84] + (array[85] << 8);
				}
				if ((array[57] & 0x80) == 128)
				{
					Default_VRAMOC = array[86] + (array[87] << 8) - 65535;
				}
				else
				{
					Default_VRAMOC = array[86] + (array[87] << 8);
				}
			}
			else if (NVdeviceID == num7 || NVdeviceID == num8)
			{
				if ((array[65] & 0x80) == 128)
				{
					Default_CoreOC = array[100] + (array[101] << 8) - 65535;
				}
				else
				{
					Default_CoreOC = array[100] + (array[101] << 8);
				}
				if ((array[67] & 0x80) == 128)
				{
					Default_VRAMOC = array[102] + (array[103] << 8) - 65535;
				}
				else
				{
					Default_VRAMOC = array[102] + (array[103] << 8);
				}
			}
			else
			{
				Default_CoreOC = 0;
				Default_VRAMOC = 0;
			}
			byte[] array2 = new byte[6]
			{
				(byte)(NVdeviceID & 0xFF),
				(byte)((NVdeviceID >> 8) & 0xFF),
				0,
				0,
				0,
				0
			};
			if (Default_CoreOC < 0)
			{
				array2[2] = (byte)((Default_CoreOC - 1) & 0xFF);
				array2[3] = (byte)(Default_CoreOC - 1 >> 8);
			}
			else
			{
				array2[2] = (byte)(Default_CoreOC & 0xFF);
				array2[3] = (byte)(Default_CoreOC >> 8);
			}
			if (Default_VRAMOC < 0)
			{
				array2[4] = (byte)((Default_VRAMOC - 1) & 0xFF);
				array2[5] = (byte)(Default_VRAMOC - 1 >> 8);
			}
			else
			{
				array2[4] = (byte)(Default_VRAMOC & 0xFF);
				array2[5] = (byte)(Default_VRAMOC >> 8);
			}
			Global.dchu.WriteAppSettings(5, 0, 6, array2);
			DebugLog.WriteDbgLog2Outlog("Support GPU DefaultOC\nNVID = 0x" + NVdeviceID.ToString("X") + "\nDefault_CoreOC = " + Default_CoreOC + "\nDefault_VRAMOC = " + Default_VRAMOC + "\nRead WMI17 GPU Offset--------------------------------------------\nNVIDPrimary1 =" + array[49].ToString("X") + array[48].ToString("X") + "\nNVIDSecond1 =" + array[51].ToString("X") + array[50].ToString("X") + "\nCoreOC =" + array[53].ToString("X") + array[52].ToString("X") + "\nVRAMOC =" + array[55].ToString("X") + array[54].ToString("X") + "\n\nNVIDPrimary2 =" + array[65].ToString("X") + array[64].ToString("X") + "\nNVIDSecond2 =" + array[67].ToString("X") + array[66].ToString("X") + "\nCoreOC =" + array[69].ToString("X") + array[68].ToString("X") + "\nVRAMOC =" + array[71].ToString("X") + array[70].ToString("X") + "\n\nNVIDPrimary3 =" + array[81].ToString("X") + array[80].ToString("X") + "\nNVIDSecond3 =" + array[83].ToString("X") + array[82].ToString("X") + "\nCoreOC =" + array[85].ToString("X") + array[84].ToString("X") + "\nVRAMOC =" + array[87].ToString("X") + array[86].ToString("X") + "\n\nNVIDPrimary4 =" + array[97].ToString("X") + array[96].ToString("X") + "\nNVIDSecond4 =" + array[99].ToString("X") + array[98].ToString("X") + "\nCoreOC =" + array[101].ToString("X") + array[100].ToString("X") + "\nVRAMOC =" + array[103].ToString("X") + array[102].ToString("X"));
		}

		private void LimitNVGPU_Clock()
		{
			if (Global.features.SupportLimitGPUClock)
			{
				byte[] array = new byte[256];
				byte[] o_buffer = new byte[256];
				array[0] = 9;
				Global.dchu.SetWMIPackageEx(4, array, ref o_buffer);
				limitClock_entertainment = o_buffer[2] + (o_buffer[3] << 8);
				limitClock_performance = o_buffer[4] + (o_buffer[5] << 8);
				limitClock_powerSaving = o_buffer[6] + (o_buffer[7] << 8);
				limitClock_quiet = o_buffer[8] + (o_buffer[9] << 8);
				DebugLog.WriteDbgLog2Outlog("Support limit NV GPU clock\nlimitClock_entertainment = " + limitClock_entertainment + "\nlimitClock_performance = " + limitClock_performance + "\nlimitClock_powerSaving = " + limitClock_powerSaving + "\nlimitClock_quiet =" + limitClock_quiet);
			}
		}

		private void workaround_GC6()
		{
			if (Global.features.SupportGC6Setting)
			{
				byte[] array = new byte[256];
				byte[] o_buffer = new byte[256];
				_ = new byte[24];
				array[0] = 10;
				Global.dchu.SetWMIPackageEx(4, array, ref o_buffer);
				string text = Application.StartupPath + "\\ControlGPU.exe";
				DebugLog.WriteDbgLog2Inlog("w_arg255^" + text + "^GC6:" + o_buffer[1]);
			}
		}
	}
	public class MonitorControler
	{
		public enum MonitorMode
		{
			MONITOR_ON = -1,
			MONITOR_STANBY = 1,
			MONITOR_OFF = 2
		}

		private const int SC_MONITORPOWER = 61808;

		private const int WM_SYSCOMMAND = 274;

		[DllImport("user32.dll")]
		private static extern int SendMessage(int hWnd, int Msg, int wParam, int lParam);

		[DllImport("user32.dll")]
		private static extern int PostMessage(int hWnd, int Msg, int wParam, int lParam);

		public void ChangeMonitorState(MonitorMode mode)
		{
			Thread.Sleep(200);
			PostMessage(-1, 274, 61808, (int)mode);
		}

		public void MonitorOff()
		{
			ChangeMonitorState(MonitorMode.MONITOR_OFF);
		}

		public void MonitorOn()
		{
			ChangeMonitorState(MonitorMode.MONITOR_ON);
		}

		public void MonitorStandBy()
		{
			ChangeMonitorState(MonitorMode.MONITOR_STANBY);
		}
	}
	internal static class SafeNativeMethods
	{
		public struct DEVMODE
		{
			[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
			public string dmDeviceName;

			[MarshalAs(UnmanagedType.U2)]
			public ushort dmSpecVersion;

			[MarshalAs(UnmanagedType.U2)]
			public ushort dmDriverVersion;

			[MarshalAs(UnmanagedType.U2)]
			public ushort dmSize;

			[MarshalAs(UnmanagedType.U2)]
			public ushort dmDriverExtra;

			[MarshalAs(UnmanagedType.U4)]
			public uint dmFields;

			public POINTL dmPosition;

			[MarshalAs(UnmanagedType.U4)]
			public uint dmDisplayOrientation;

			[MarshalAs(UnmanagedType.U4)]
			public uint dmDisplayFixedOutput;

			[MarshalAs(UnmanagedType.I2)]
			public short dmColor;

			[MarshalAs(UnmanagedType.I2)]
			public short dmDuplex;

			[MarshalAs(UnmanagedType.I2)]
			public short dmYResolution;

			[MarshalAs(UnmanagedType.I2)]
			public short dmTTOption;

			[MarshalAs(UnmanagedType.I2)]
			public short dmCollate;

			[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
			public string dmFormName;

			[MarshalAs(UnmanagedType.U2)]
			public ushort dmLogPixels;

			[MarshalAs(UnmanagedType.U4)]
			public uint dmBitsPerPel;

			[MarshalAs(UnmanagedType.U4)]
			public uint dmPelsWidth;

			[MarshalAs(UnmanagedType.U4)]
			public uint dmPelsHeight;

			[MarshalAs(UnmanagedType.U4)]
			public uint dmDisplayFlags;

			[MarshalAs(UnmanagedType.U4)]
			public uint dmDisplayFrequency;

			[MarshalAs(UnmanagedType.U4)]
			public uint dmICMMethod;

			[MarshalAs(UnmanagedType.U4)]
			public uint dmICMIntent;

			[MarshalAs(UnmanagedType.U4)]
			public uint dmMediaType;

			[MarshalAs(UnmanagedType.U4)]
			public uint dmDitherType;

			[MarshalAs(UnmanagedType.U4)]
			public uint dmReserved1;

			[MarshalAs(UnmanagedType.U4)]
			public uint dmReserved2;

			[MarshalAs(UnmanagedType.U4)]
			public uint dmPanningWidth;

			[MarshalAs(UnmanagedType.U4)]
			public uint dmPanningHeight;

			public void Initialize()
			{
				dmDeviceName = new string(new char[32]);
				dmFormName = new string(new char[32]);
				dmSize = (ushort)Marshal.SizeOf(this);
			}
		}

		public struct POINTL
		{
			public int x;

			public int y;
		}

		public const int ENUM_CURRENT_SETTINGS = -1;

		public const int DMDO_DEFAULT = 0;

		public const int DMDO_90 = 1;

		public const int DMDO_180 = 2;

		public const int DMDO_270 = 3;

		public const uint FORMAT_MESSAGE_FROM_HMODULE = 2048u;

		public const uint FORMAT_MESSAGE_ALLOCATE_BUFFER = 256u;

		public const uint FORMAT_MESSAGE_IGNORE_INSERTS = 512u;

		public const uint FORMAT_MESSAGE_FROM_SYSTEM = 4096u;

		public const uint FORMAT_MESSAGE_FLAGS = 4864u;

		[DllImport("User32.dll", BestFitMapping = false, SetLastError = true, ThrowOnUnmappableChar = true)]
		[return: MarshalAs(UnmanagedType.Bool)]
		public static extern bool EnumDisplaySettings([MarshalAs(UnmanagedType.LPTStr)] string lpszDeviceName, [MarshalAs(UnmanagedType.U4)] int iModeNum, [In][Out] ref DEVMODE lpDevMode);

		[DllImport("User32.dll", BestFitMapping = false, SetLastError = true, ThrowOnUnmappableChar = true)]
		[return: MarshalAs(UnmanagedType.I4)]
		public static extern int ChangeDisplaySettings([In][Out] ref DEVMODE lpDevMode, [MarshalAs(UnmanagedType.U4)] uint dwflags);

		[DllImport("kernel32.dll", BestFitMapping = false, SetLastError = true, ThrowOnUnmappableChar = true)]
		[return: MarshalAs(UnmanagedType.Bool)]
		public static extern uint FormatMessage([MarshalAs(UnmanagedType.U4)] uint dwFlags, [MarshalAs(UnmanagedType.U4)] uint lpSource, [MarshalAs(UnmanagedType.U4)] uint dwMessageId, [MarshalAs(UnmanagedType.U4)] uint dwLanguageId, [MarshalAs(UnmanagedType.LPTStr)] out string lpBuffer, [MarshalAs(UnmanagedType.U4)] uint nSize, [MarshalAs(UnmanagedType.U4)] uint Arguments);
	}
}
