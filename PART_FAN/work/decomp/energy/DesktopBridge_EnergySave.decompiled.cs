using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Resources;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using System.Text;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using System.Windows.Forms.Integration;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Resources;
using System.Windows.Shapes;
using System.Windows.Threading;
using Clevo;
using Microsoft.Expression.Shapes;
using Microsoft.Win32;

[assembly: CompilationRelaxations(8)]
[assembly: RuntimeCompatibility(WrapNonExceptionThrows = true)]
[assembly: Debuggable(DebuggableAttribute.DebuggingModes.Default | DebuggableAttribute.DebuggingModes.DisableOptimizations | DebuggableAttribute.DebuggingModes.IgnoreSymbolStoreSequencePoints | DebuggableAttribute.DebuggingModes.EnableEditAndContinue)]
[assembly: AssemblyTitle("DesktopBridge_EnergySave")]
[assembly: AssemblyDescription("")]
[assembly: AssemblyConfiguration("")]
[assembly: AssemblyCompany("")]
[assembly: AssemblyProduct("DesktopBridge_EnergySave")]
[assembly: AssemblyCopyright("Copyright ©  2019")]
[assembly: AssemblyTrademark("")]
[assembly: ComVisible(false)]
[assembly: ThemeInfo(/*Could not decode attribute arguments.*/)]
[assembly: AssemblyFileVersion("1.0.0.0")]
[assembly: AssemblyAssociatedContentFile("assets/btn_zoom_in.png")]
[assembly: AssemblyAssociatedContentFile("assets/btn_zoom_out.png")]
[assembly: AssemblyAssociatedContentFile("getproductdll.dll")]
[assembly: AssemblyAssociatedContentFile("mtlanguage.ini")]
[assembly: AssemblyAssociatedContentFile("assets/battery.png")]
[assembly: AssemblyAssociatedContentFile("assets/battery_50.png")]
[assembly: AssemblyAssociatedContentFile("assets/battery_frame.png")]
[assembly: AssemblyAssociatedContentFile("assets/bg_cpu_layer1.png")]
[assembly: AssemblyAssociatedContentFile("assets/btn_add_hover.png")]
[assembly: AssemblyAssociatedContentFile("assets/btn_add_normal.png")]
[assembly: AssemblyAssociatedContentFile("assets/btn_add_pressed.png")]
[assembly: AssemblyAssociatedContentFile("assets/btn_battery_handle_normal.png")]
[assembly: AssemblyAssociatedContentFile("assets/btn_battery_handle_pressed.png")]
[assembly: AssemblyAssociatedContentFile("assets/btn_delete_hover.png")]
[assembly: AssemblyAssociatedContentFile("assets/btn_delete_normal.png")]
[assembly: AssemblyAssociatedContentFile("assets/btn_delete_pressed.png")]
[assembly: AssemblyAssociatedContentFile("assets/btn_lock_hover.png")]
[assembly: AssemblyAssociatedContentFile("assets/btn_lock_normal.png")]
[assembly: AssemblyAssociatedContentFile("assets/btn_lock_pressed.png")]
[assembly: AssemblyAssociatedContentFile("assets/btn_rename_hover.png")]
[assembly: AssemblyAssociatedContentFile("assets/btn_rename_normal.png")]
[assembly: AssemblyAssociatedContentFile("assets/btn_rename_pressed.png")]
[assembly: AssemblyAssociatedContentFile("assets/btn_save_hover.png")]
[assembly: AssemblyAssociatedContentFile("assets/btn_save_normal.png")]
[assembly: AssemblyAssociatedContentFile("assets/btn_save_pressed.png")]
[assembly: AssemblyAssociatedContentFile("assets/btn_unlock_hover.png")]
[assembly: AssemblyAssociatedContentFile("assets/btn_unlock_normal.png")]
[assembly: AssemblyAssociatedContentFile("assets/btn_unlock_pressed.png")]
[assembly: AssemblyAssociatedContentFile("assets/btn_week_hover.png")]
[assembly: AssemblyAssociatedContentFile("assets/btn_week_selected.png")]
[assembly: AssemblyAssociatedContentFile("assets/circle_bg.png")]
[assembly: AssemblyAssociatedContentFile("assets/circle_bg2.png")]
[assembly: AssemblyAssociatedContentFile("assets/dotted_line_energy_save.png")]
[assembly: AssemblyAssociatedContentFile("assets/dotted_line_mode.png")]
[assembly: AssemblyAssociatedContentFile("assets/ic_battery_power_dark.png")]
[assembly: AssemblyAssociatedContentFile("assets/ic_battery_power_light.png")]
[assembly: AssemblyAssociatedContentFile("assets/mode_hover.png")]
[assembly: AssemblyAssociatedContentFile("assets/mode_selected.png")]
[assembly: AssemblyAssociatedContentFile("insydedchu.dll")]
[assembly: AssemblyAssociatedContentFile("assets/bg_power_plan.png")]
[assembly: AssemblyAssociatedContentFile("assets/bg_energy_save_utility_title.png")]
[assembly: AssemblyAssociatedContentFile("assets/title_energy_save_utility.png")]
[assembly: AssemblyAssociatedContentFile("assets/ic_close.png")]
[assembly: AssemblyAssociatedContentFile("assets/ic_fullscreen.png")]
[assembly: AssemblyAssociatedContentFile("assets/ic_minimize.png")]
[assembly: AssemblyAssociatedContentFile("assets/ic_window.png")]
[assembly: AssemblyAssociatedContentFile("assets/btn_panel_hover.png")]
[assembly: AssemblyAssociatedContentFile("assets/btn_panel_normal.png")]
[assembly: AssemblyAssociatedContentFile("assets/btn_panel_selected.png")]
[assembly: AssemblyAssociatedContentFile("assets/utility_off_hover.png")]
[assembly: AssemblyAssociatedContentFile("assets/utility_off_normal.png")]
[assembly: AssemblyAssociatedContentFile("assets/utility_on_hover.png")]
[assembly: AssemblyAssociatedContentFile("assets/utility_on_normal.png")]
[assembly: AssemblyAssociatedContentFile("assets/ic_energy_save_utility_24x24.png")]
[assembly: AssemblyAssociatedContentFile("assets/ic_energy_save_utility_300x300.png")]
[assembly: AssemblyAssociatedContentFile("assets/ic_energy_save_utility_50x50.png")]
[assembly: AssemblyAssociatedContentFile("assets/ic_energy_save_utility_620x300.png")]
[assembly: AssemblyAssociatedContentFile("assets/ic_energy_save_utility_88x88.png")]
[assembly: AssemblyAssociatedContentFile("assets/ic_energy_save_utility_300x300.ico")]
[assembly: AssemblyAssociatedContentFile("assets/ic_energy_save_utility_50x50.ico")]
[assembly: AssemblyAssociatedContentFile("assets/ic_energy_save_utility_88x88.ico")]
[assembly: AssemblyAssociatedContentFile("assets/ic_energy_save_utility_24x24.ico")]
[assembly: AssemblyAssociatedContentFile("assets/ic_power_plan_normal.png")]
[assembly: AssemblyAssociatedContentFile("assets/ic_power_plan_selected.png")]
[assembly: AssemblyAssociatedContentFile("assets/ic_energy_save_normal.png")]
[assembly: AssemblyAssociatedContentFile("assets/ic_energy_save_selected.png")]
[assembly: AssemblyAssociatedContentFile("assets/dotted_line_panel.png")]
[assembly: AssemblyAssociatedContentFile("assets/btn_checkbox_disable.png")]
[assembly: AssemblyAssociatedContentFile("assets/btn_checkbox_enable.png")]
[assembly: AssemblyAssociatedContentFile("assets/btn_checkbox_hover.png")]
[assembly: AssemblyAssociatedContentFile("assets/chart_bg.png")]
[assembly: AssemblyAssociatedContentFile("assets/ic_ac.png")]
[assembly: AssemblyAssociatedContentFile("assets/ic_dc.png")]
[assembly: AssemblyAssociatedContentFile("assets/ic_power_usage_arrow.png")]
[assembly: AssemblyAssociatedContentFile("assets/bg_energy_save.png")]
[assembly: TargetFramework(".NETFramework,Version=v4.6.2", FrameworkDisplayName = ".NET Framework 4.6.2")]
[assembly: AssemblyVersion("1.0.0.0")]
namespace Clevo
{
	internal class CleDef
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

		public enum ModeType
		{
			quiet,
			pwrsaving,
			performance,
			entertainment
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
			PowerMode = 257,
			UI_language = 258,
			ShowOSD = 259,
			CameraStatus = 262,
			CC30AppLaunch = 263,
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

		public enum System
		{
			WM_POWERBROADCAST = 536,
			PBT_APMSUSPEND = 4,
			PBT_APMRESUMESUSPEND = 7,
			PBT_APMRESUMEAUTOMATIC = 18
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
	}
}
namespace DesktopBridge_EnergySave
{
	public class App : Application
	{
		[DebuggerNonUserCode]
		[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
		public void InitializeComponent()
		{
			((Application)this).StartupUri = new Uri("MainWindow.xaml", UriKind.Relative);
		}

		[STAThread]
		[DebuggerNonUserCode]
		[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
		public static void Main()
		{
			App app = new App();
			app.InitializeComponent();
			((Application)app).Run();
		}
	}
	internal class DCHU
	{
		[DllImport("InsydeDCHU.dll")]
		private static extern int GetDCHU_Data_Integer(int command, ref int data);

		[DllImport("InsydeDCHU.dll")]
		private static extern int SetDCHU_Data(int command, byte[] buffer, int length);

		[DllImport("InsydeDCHU.dll")]
		private static extern int GetDCHU_Data_Buffer(int command, ref byte buffer);

		[DllImport("InsydeDCHU.dll")]
		public static extern int ReadAppSettings(int page, int offset, int length, ref byte buffer);

		[DllImport("InsydeDCHU.dll")]
		public static extern int WriteAppSettings(int page, int offset, int length, ref byte buffer);

		public static int GetDCHU_Data(int command, ref int data)
		{
			return GetDCHU_Data_Integer(Convert.ToInt32(command), ref data);
		}

		public static int SetDCHU_Data(string strData)
		{
			int command = Convert.ToInt32(strData);
			byte[] array = new byte[256];
			array[0] = Convert.ToByte(strData);
			return SetDCHU_Data(command, array, strData.Length);
		}

		public static int GetDCHU_Data(int command, ref byte buffer)
		{
			return GetDCHU_Data_Buffer(command, ref buffer);
		}

		public static int WriteAppSettings(int page, int offset, int length, byte[] buffer)
		{
			int result;
			try
			{
				result = WriteAppSettings(page, offset, length, ref buffer[0]);
			}
			catch
			{
				return 0;
			}
			return result;
		}

		public static byte[] ReadAppSettings(int page, int offset, int length)
		{
			byte[] array = new byte[length];
			try
			{
				int num = ReadAppSettings(page, offset, length, ref array[0]);
			}
			catch
			{
			}
			return array;
		}

		public static byte[] GetWMIPackage(int command)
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

		public static int SetWMIPackage(int command, byte[] buffer)
		{
			int num = 0;
			try
			{
				num = SetDCHU_Data(command, buffer, buffer.Length);
				DebugLog.WriteDbgLog2Outlog("SetWMI Package CMD=" + command);
			}
			catch
			{
				return 0;
			}
			return num;
		}

		public static int GetWMI(int command)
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

		public static int SetWMIForTotalCurrent(int command, uint data)
		{
			byte[] array = new byte[256];
			int num = 99;
			try
			{
				array = BitConverter.GetBytes(data);
				num = SetDCHU_Data(command, array, array.Length);
				DebugLog.WriteDbgLog2Outlog("Set WMI=" + command + " Data=" + data);
			}
			catch
			{
				return 0;
			}
			return num;
		}

		public static int SetWMI(int command, uint data)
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

		public static int SetWMI(int command, int SubCommand, uint data)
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
	}
	internal class DebugLog
	{
		public static bool IsOutLogSourceExist()
		{
			return EventLog.Exists("OutLog");
		}

		public static bool IsPowerBiosServerLogSourceExist()
		{
			return EventLog.Exists("PowerBiosServerLog");
		}

		public static bool WriteDbgLog2Outlog(string log)
		{
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Expected Obj, but got Unknown
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Expected Obj, but got Unknown
			if (!EventLog.Exists("OutLog") || !EventLog.Exists("PowerBiosServerLog"))
			{
				return false;
			}
			EventLog val = new EventLog();
			val.Source = "PowerBIOSServer_Out";
			val.Log = "OutLog";
			val.WriteEntry(log);
			EventLog val2 = new EventLog();
			return true;
		}

		public static bool WriteLog2InLog(string log)
		{
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Expected Obj, but got Unknown
			if (!EventLog.Exists("OutLog") || !EventLog.Exists("PowerBiosServerLog"))
			{
				return false;
			}
			EventLog val = new EventLog();
			val.Source = "PowerBiosServerSource";
			val.Log = "PowerBiosServerLog";
			val.WriteEntry(log);
			return true;
		}
	}
	internal class EnergySaveInfo
	{
		public string Name = "";

		public bool isSchedule1_Enable = true;

		public int Schedule1_Start = 0;

		public int Schedule1_End = 0;

		public bool isSchedule2_Enable = true;

		public int Schedule2_Start = 0;

		public int Schedule2_End = 0;

		public bool isEveryday = true;

		public bool isSunday = false;

		public bool isMonday = false;

		public bool isTuesday = false;

		public bool isWednesday = false;

		public bool isThursday = false;

		public bool isFriday = false;

		public bool isSaturday = false;

		public bool isBatterySettingAuto = true;

		public int ChargeLimit = 10;

		public int DischargeLimit = 90;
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
			DirectoryInfo directoryInfo = new DirectoryInfo(IniPath);
			if (!directoryInfo.Exists)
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
			string path = IniPath + "\\" + FileName;
			if (File.Exists(path))
			{
				return true;
			}
			return false;
		}
	}
	public class language
	{
		public static readonly Lazy<language> LazyInstance = new Lazy<language>(() => new language());

		public static language Instance => LazyInstance.Value;

		[DllImport("kernel32", CharSet = CharSet.Unicode)]
		public static extern int GetPrivateProfileString(string section, string key, string def, StringBuilder retStr, int bufferSize, string filePath);

		[DllImport("kernel32")]
		private static extern long WritePrivateProfileString(string section, string key, string val, string filePath);

		private language()
		{
		}

		public byte GetUILanguage()
		{
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			int page = 1;
			int offset = 2;
			int length = 1;
			try
			{
				byte[] array = DCHU.ReadAppSettings(page, offset, length);
				if (array[0] == 6)
				{
					return 18;
				}
				return array[0];
			}
			catch
			{
				MessageBox.Show("Error");
			}
			return 0;
		}

		public byte GetCustomId()
		{
			byte[] wMIPackage = DCHU.GetWMIPackage(17);
			return wMIPackage[2];
		}

		public string TranslationLanguage(string Text)
		{
			StringBuilder stringBuilder = new StringBuilder(255);
			string def = "null";
			int bufferSize = 255;
			string filePath = (filePath = Path.GetDirectoryName(Process.GetCurrentProcess().MainModule.FileName) + "\\mtlanguage.ini");
			GetPrivateProfileString((CleDef.UI_Language)GetUILanguage() switch
			{
				CleDef.UI_Language.system => "en-us", 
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
			if (stringBuilder.ToString().Equals("null"))
			{
				GetPrivateProfileString("en-us", Text, def, stringBuilder, bufferSize, filePath);
			}
			return stringBuilder.ToString();
		}
	}
	public class MainWindow : Window, IComponentConnector, IStyleConnector
	{
		private bool isWindowsFullscreen = false;

		private double maxW = 1920.0;

		private double maxH = 1080.0;

		private float rateW;

		private float rateH;

		private static int nPowerPlanPage = 0;

		private static int nEnergySavePage = 1;

		private bool isUtilityStart = false;

		private int nPageSelect = 0;

		private IniFile ini;

		private DispatcherTimer dispatcherTimer;

		private DataTable dt = new DataTable();

		private language lang = language.Instance;

		private Series seCPU = new Series("SeriesCPU");

		private Series seCPU2 = new Series("SeriesCPU2");

		private bool isAC = true;

		private int WattLimit = 100;

		private double iAdapterV = 19.2;

		private int iPowerR = 10;

		private bool isSecond = true;

		private bool isLock = true;

		private bool isEveryday = false;

		private bool isSundayCheck = false;

		private bool isMondayCheck = false;

		private bool isTuesdayCheck = false;

		private bool isWednesdayCheck = false;

		private bool isThursdayCheck = false;

		private bool isFridayCheck = false;

		private bool isSaturdayCheck = false;

		private int EnableDayCount = 0;

		private bool isAuto = false;

		private bool isChargePressed = false;

		private bool isDischargePressed = false;

		private int nChargeLimit = 100;

		private int nDischargeLimit = 40;

		private ArrayList itemsList = new ArrayList();

		private List<EnergySaveInfo> SaveModeList = new List<EnergySaveInfo>();

		private int SelectItem = 0;

		private int RenameItem = 0;

		private int SaveModeCount = 0;

		private List<int> cmd = new List<int>();

		private Timer BatteryTimer = new Timer();

		private EventLog inlog;

		private EventLog outlog;

		private EventHandler updateLanguage;

		private int nStopChargeLimitFromWMI_17 = 0;

		private int nStopDischargeLimitFromWMI_17 = 0;

		public int ClevoID = 0;

		public int L140CU = 5121;

		private decimal[] intArr = new decimal[5];

		private int intArrCount = 0;

		private Point point;

		private bool _isPressed = false;

		private Canvas _templateCanvas = null;

		private bool _isPressed_2 = false;

		private Canvas _templateCanvas_2 = null;

		private double StartValue = 0.0;

		private double EndValue = 0.0;

		private bool _isPressed_3 = false;

		private Canvas _templateCanvas_3 = null;

		private bool _isPressed_4 = false;

		private Canvas _templateCanvas_4 = null;

		private double StartValue_2 = 0.0;

		private double EndValue_2 = 0.0;

		internal MainWindow mainWindow;

		internal Viewbox mainViewbox;

		internal Grid mainGrid;

		internal Canvas Apps_main;

		internal Button btnClose;

		internal Button btnWindow;

		internal Button btnMinimize;

		internal Image Image_PowerPlan;

		internal Image Image_EnergySave;

		internal Image Image_StartUtility;

		internal Image Image_PowerPlan_icon;

		internal Image Image_EnergySave_icon;

		internal Image Image_PowerPlan_dotted_line;

		internal Image Image_EnergySave_dotted_line;

		internal Label Label_PowerPlan_Title;

		internal Label Label_EnergySave_Title;

		internal Label Label_PowerPlan_Summary;

		internal Label Label_EnergySave_Summary_left;

		internal Label Label_EnergySave_Summary_center;

		internal Label Label_EnergySave_Summary_right;

		internal Canvas Canvas_PowerPlan;

		internal Label Label_Legend;

		internal Image Image_Minute;

		internal Image Image_Second;

		internal Label Label_Minute;

		internal Label Label_Second;

		internal Label Label_Chart;

		internal Image Image_AC;

		internal Label Label_AC;

		internal Image Image_DC;

		internal Label Label_DC;

		internal Image Image_ConsumptionCurrentValue;

		internal Label Label_ConsumptionCurrentValue;

		internal WindowsFormsHost mainFGrid;

		internal Chart mainChart;

		internal Image ZoomIn;

		internal Image ZoomOut;

		internal Canvas Canvas_EnergySave;

		internal Image Image_bg_EnergySave;

		internal TextBlock Label_EnergySave_Description;

		internal Image Image_EnergySave_lock;

		internal Label Label_EnergySave_lock;

		internal Label Label_EnergySave_Discharge;

		internal Image Image_EnergySave_Everyday_Check;

		internal Image Image_EnergySave_Week_Check;

		internal Label Label_EnergySave_Everyday;

		internal Label Label_EnergySave_Week;

		internal Label Label_EnergySave_Sunday;

		internal Label Label_EnergySave_Monday;

		internal Label Label_EnergySave_Tuesday;

		internal Label Label_EnergySave_Wednesday;

		internal Label Label_EnergySave_Thursday;

		internal Label Label_EnergySave_Friday;

		internal Label Label_EnergySave_Saturday;

		internal Image Image_EnergySave_save;

		internal Label Label_EnergySave_save;

		internal Label Label_EnergySave_save_mode;

		internal Image Image_EnergySave_line_mode;

		internal Image Image_EnergySave_rename;

		internal Image Image_EnergySave_add;

		internal Image Image_EnergySave_delete;

		internal Label Label_EnergySave_Warning;

		internal ListBox ListBox_Save_Mode;

		internal Image Image_EnergySave_battery_frame;

		internal Image Image_EnergySave_battery_cabacity;

		internal Label Label_EnergySave_battery_setting;

		internal Image Image_EnergySave_auto;

		internal Label Label_EnergySave_auto;

		internal Image Image_EnergySave_manually;

		internal Label Label_EnergySave_manually;

		internal Image Image_EnergySave_battery_power;

		internal Label Label_EnergySave_battery_power;

		internal Image Image_EnergySave_charge;

		internal Image Image_EnergySave_discharge;

		internal Label Label_EnergySave_charge;

		internal Label Label_EnergySave_discharge;

		internal Slider knob;

		internal Slider knob2;

		internal Label Label_EnergySave_schedule_1_0;

		internal Label Label_EnergySave_schedule_1_6;

		internal Label Label_EnergySave_schedule_1_12;

		internal Label Label_EnergySave_schedule_1_18;

		internal Label Label_EnergySave_1;

		internal Label Label_EnergySave_schedule1;

		internal Label Label_EnergySave_schedule1_time;

		internal Ellipse Ellipse_schedule1;

		internal Slider knob3;

		internal Slider knob4;

		internal Label Label_EnergySave_schedule_2_0;

		internal Label Label_EnergySave_schedule_2_6;

		internal Label Label_EnergySave_schedule_2_12;

		internal Label Label_EnergySave_schedule_2_18;

		internal Label Label_EnergySave_2;

		internal Label Label_EnergySave_schedule2;

		internal Label Label_EnergySave_schedule2_time;

		internal Ellipse Ellipse_schedule2;

		internal Grid grid_Disable_background;

		internal Button Btn_Rename;

		internal Button Btn_Cancel;

		internal TextBox TextBox_Rename;

		internal Grid grid_Disable_background_schedule2;

		private bool _contentLoaded;

		[DllImport("PowrProf.dll")]
		public static extern uint PowerEnumerate(IntPtr RootPowerKey, IntPtr SchemeGuid, IntPtr SubGroupOfPowerSettingGuid, uint AcessFlags, uint Index, ref Guid Buffer, ref uint BufferSize);

		[DllImport("PowrProf.dll")]
		public static extern uint PowerReadFriendlyName(IntPtr RootPowerKey, ref Guid SchemeGuid, IntPtr SubGroupOfPowerSettingGuid, IntPtr PowerSettingGuid, IntPtr Buffer, ref uint BufferSize);

		[DllImport("GetProductdll.dll")]
		public static extern int GetProductID_PCI();

		public MainWindow()
		{
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Expected Obj, but got Unknown
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Expected Obj, but got Unknown
			//IL_0138: Unknown result type (might be due to invalid IL or missing references)
			//IL_0142: Expected Obj, but got Unknown
			//IL_022f: Unknown result type (might be due to invalid IL or missing references)
			CheckAppExistOrNot();
			InitializeComponent();
			WindowFitSize();
			DCHU.GetWMI(70);
			if ((DCHU.GetWMI(16) & 0x100) != 256)
			{
				MessageBox.Show("This UWP app is not suitable for this model.");
				Environment.Exit(Environment.ExitCode);
				return;
			}
			ClevoID = GetProductIDFromInsydeBuffer();
			WattLimit = GetWattLimit();
			GetChargeLimitFromWMI_17();
			Init_INIFile();
			InitialEventLog();
			updateLanguage = (EventHandler)Delegate.Combine(updateLanguage, new EventHandler(multiLanguageEvent));
		}

		private void GetChargeLimitFromWMI_17()
		{
			byte[] wMIPackage = DCHU.GetWMIPackage(17);
			nStopChargeLimitFromWMI_17 = wMIPackage[208];
			nStopDischargeLimitFromWMI_17 = wMIPackage[209];
			DebugLog.WriteDbgLog2Outlog("EnergySave GetChargeLimitFromWMI_17(), StopChargeLimit(0xD0)=" + nStopChargeLimitFromWMI_17 + ", StopDischargeLimit(0xD1)=" + nStopDischargeLimitFromWMI_17);
		}

		private void InitialEventLog()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Expected Obj, but got Unknown
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Expected Obj, but got Unknown
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Expected Obj, but got Unknown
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
			outlog.EntryWritten += outlog_EntryWritten;
			outlog.EnableRaisingEvents = true;
		}

		private void outlog_EntryWritten(object sender, EntryWrittenEventArgs e)
		{
			Thread thread = new Thread(DoWork);
			thread.Start(e.Entry.Message);
		}

		private void DoWork(object param)
		{
			if (((string)param).Contains("clevofnkey^102"))
			{
				updateLanguage?.Invoke(null, null);
			}
		}

		private void multiLanguageEvent(object sender, EventArgs e)
		{
			((DispatcherObject)this).Dispatcher.BeginInvoke((Delegate)(Action)(() =>
			{
				UpdateEnergySaveUI();
			}), Array.Empty<object>());
		}

		private void CheckAppExistOrNot()
		{
			string processName = Process.GetCurrentProcess().ProcessName;
			if (Process.GetProcessesByName(processName).GetUpperBound(0) > 0)
			{
				Environment.Exit(Environment.ExitCode);
			}
		}

		private void Window_Loaded(object sender, RoutedEventArgs e)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Expected Obj, but got Unknown
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Expected Obj, but got Unknown
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Invalid comparison between Unknown and I4
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Invalid comparison between Unknown and I4
			dispatcherTimer = new DispatcherTimer();
			dispatcherTimer.Tick += dispatcherTimer_Tick;
			dispatcherTimer.Interval = new TimeSpan(0, 0, 1);
			dispatcherTimer.Start();
			SetDataTable();
			SetChart();
			mainChart.DataSource = dt;
			mainChart.DataBind();
			GetSaveModeCountFromIni();
			if (SaveModeCount > 0)
			{
				GetSaveModeListFromIni();
				GetEnergySaveStatus();
			}
			else
			{
				AddNew2SaveModeList("Default");
				SelectItem = 0;
				isUtilityStart = false;
			}
			GetSelectProfile();
			SetSaveModeListBox();
			UpdateEnergySaveUI();
			setSaveModeSelect(SelectItem);
			SystemEvents.PowerModeChanged += SystemEvents_PowerModeChanged;
			if ((int)SystemInformation.PowerStatus.PowerLineStatus == 1)
			{
				isAC = true;
			}
			else if ((int)SystemInformation.PowerStatus.PowerLineStatus == 0)
			{
				isAC = false;
			}
			int num = (int)(SystemInformation.PowerStatus.BatteryLifePercent * 100f);
			((ContentControl)Label_EnergySave_battery_power).Content = num + "%";
			if (num < 10)
			{
				((FrameworkElement)Image_EnergySave_battery_cabacity).Height = 25.0;
				((DependencyObject)Image_EnergySave_battery_cabacity).SetValue(Canvas.TopProperty, (object)370.0);
			}
			else if (num == 100)
			{
				((FrameworkElement)Image_EnergySave_battery_cabacity).Height = 304.0;
				((DependencyObject)Image_EnergySave_battery_cabacity).SetValue(Canvas.TopProperty, (object)100.0);
			}
			else
			{
				((FrameworkElement)Image_EnergySave_battery_cabacity).Height = 25 + 31 * (num / 10 - 1);
				((DependencyObject)Image_EnergySave_battery_cabacity).SetValue(Canvas.TopProperty, (object)(double)(370 - 30 * (num / 10 - 1)));
			}
			BatteryTimer.Interval = 1000;
			BatteryTimer.Tick += Battery_Tick;
			BatteryTimer.Start();
		}

		private void Battery_Tick(object sender, EventArgs e)
		{
			int num = (int)(SystemInformation.PowerStatus.BatteryLifePercent * 100f);
			((ContentControl)Label_EnergySave_battery_power).Content = num + "%";
			if (num < 10)
			{
				((FrameworkElement)Image_EnergySave_battery_cabacity).Height = 25.0;
				((DependencyObject)Image_EnergySave_battery_cabacity).SetValue(Canvas.TopProperty, (object)370.0);
			}
			else if (num == 100)
			{
				((FrameworkElement)Image_EnergySave_battery_cabacity).Height = 304.0;
				((DependencyObject)Image_EnergySave_battery_cabacity).SetValue(Canvas.TopProperty, (object)100.0);
			}
			else
			{
				((FrameworkElement)Image_EnergySave_battery_cabacity).Height = 25 + 31 * (num / 10 - 1);
				((DependencyObject)Image_EnergySave_battery_cabacity).SetValue(Canvas.TopProperty, (object)(double)(370 - 30 * (num / 10 - 1)));
			}
			Console.WriteLine("BatteryPercent= " + num + ", isAC=" + isAC);
		}

		private void UpdateEnergySaveUI()
		{
			((ContentControl)Label_PowerPlan_Title).Content = lang.TranslationLanguage("_PowerPlanConsumption");
			((ContentControl)Label_EnergySave_Title).Content = lang.TranslationLanguage("_EnergySaveTitle");
			if (isSecond)
			{
				((ContentControl)Label_Legend).Content = lang.TranslationLanguage("_PowerUsageSec");
			}
			else
			{
				((ContentControl)Label_Legend).Content = lang.TranslationLanguage("_PowerUsageMin");
			}
			((ContentControl)Label_Minute).Content = lang.TranslationLanguage("_Minute");
			((ContentControl)Label_Second).Content = lang.TranslationLanguage("_Second");
			((ContentControl)Label_Chart).Content = lang.TranslationLanguage("_PowerConsumptionMonitor");
			((ContentControl)Label_AC).Content = lang.TranslationLanguage("_AC");
			((ContentControl)Label_DC).Content = lang.TranslationLanguage("_DC");
			Label_EnergySave_Description.Text = lang.TranslationLanguage("_Description");
			if (isLock)
			{
				((ContentControl)Label_EnergySave_lock).Content = lang.TranslationLanguage("_UnlockToModify");
			}
			else
			{
				((ContentControl)Label_EnergySave_lock).Content = lang.TranslationLanguage("_LockToPreventChanges");
			}
			((ContentControl)Label_EnergySave_Discharge).Content = lang.TranslationLanguage("_Schedule") + ": ";
			((ContentControl)Label_EnergySave_Everyday).Content = lang.TranslationLanguage("_Everyday");
			((ContentControl)Label_EnergySave_Week).Content = lang.TranslationLanguage("_WeekSpecified");
			((ContentControl)Label_EnergySave_Sunday).Content = lang.TranslationLanguage("_Sun");
			((ContentControl)Label_EnergySave_Monday).Content = lang.TranslationLanguage("_Mon");
			((ContentControl)Label_EnergySave_Tuesday).Content = lang.TranslationLanguage("_Tue");
			((ContentControl)Label_EnergySave_Wednesday).Content = lang.TranslationLanguage("_Wed");
			((ContentControl)Label_EnergySave_Thursday).Content = lang.TranslationLanguage("_Thu");
			((ContentControl)Label_EnergySave_Friday).Content = lang.TranslationLanguage("_Fri");
			((ContentControl)Label_EnergySave_Saturday).Content = lang.TranslationLanguage("_Sat");
			((ContentControl)Label_EnergySave_save).Content = lang.TranslationLanguage("_Save");
			((ContentControl)Label_EnergySave_save_mode).Content = lang.TranslationLanguage("_ChooseAnEnergySaveProfile");
			((ContentControl)Label_EnergySave_Warning).Content = lang.TranslationLanguage("_EnergySaveWarning");
			((ContentControl)Label_EnergySave_battery_setting).Content = lang.TranslationLanguage("_BatterySetting");
			((ContentControl)Label_EnergySave_auto).Content = lang.TranslationLanguage("_Auto");
			((ContentControl)Label_EnergySave_manually).Content = lang.TranslationLanguage("_Manually");
			((ContentControl)Btn_Rename).Content = lang.TranslationLanguage("_Rename");
			((ContentControl)Btn_Cancel).Content = lang.TranslationLanguage("_Cancel");
			LoadPowerPlanScheme();
			SetSchedule1FromList(SaveModeList[SelectItem].Schedule1_Start, SaveModeList[SelectItem].Schedule1_End);
			SetSchedule2FromList(SaveModeList[SelectItem].Schedule2_Start, SaveModeList[SelectItem].Schedule2_End);
			SetScheduleOpacity();
			SetDischargeRoutine();
			SetBatterySetting();
			SetUtilityStart();
			SetEnergySaveSummary();
		}

		private void SetEnergySaveSummary()
		{
			string text = "";
			string text2 = "";
			string text3 = "";
			text = text + lang.TranslationLanguage("_ModeName") + ": " + SaveModeList[SelectItem].Name;
			if (SaveModeList[SelectItem].isSchedule1_Enable)
			{
				text += "\r\n";
				int schedule1_Start = SaveModeList[SelectItem].Schedule1_Start;
				int schedule1_End = SaveModeList[SelectItem].Schedule1_End;
				text = text + lang.TranslationLanguage("_Schedule1") + Hour24ConvertToHour12(schedule1_Start).ToString() + " - " + Hour24ConvertToHour12(schedule1_End).ToString();
			}
			if (SaveModeList[SelectItem].isSchedule2_Enable)
			{
				text += "\r\n";
				int schedule2_Start = SaveModeList[SelectItem].Schedule2_Start;
				int schedule2_End = SaveModeList[SelectItem].Schedule2_End;
				text = text + lang.TranslationLanguage("_Schedule2") + Hour24ConvertToHour12(schedule2_Start).ToString() + " - " + Hour24ConvertToHour12(schedule2_End).ToString();
			}
			Console.WriteLine(text);
			((ContentControl)Label_EnergySave_Summary_left).Content = text;
			int num = 0;
			bool flag = false;
			bool flag2 = false;
			if (SaveModeList[SelectItem].isEveryday)
			{
				text2 = text2 + lang.TranslationLanguage("_EnableDays") + lang.TranslationLanguage("_Everyday");
			}
			else
			{
				text2 += lang.TranslationLanguage("_EnableDays");
				if (SaveModeList[SelectItem].isSunday)
				{
					num++;
					text2 += lang.TranslationLanguage("_Sun");
					flag2 = true;
				}
				if (SaveModeList[SelectItem].isMonday)
				{
					num++;
					if (flag2)
					{
						text2 += ", ";
					}
					else
					{
						flag2 = true;
					}
					text2 += lang.TranslationLanguage("_Mon");
				}
				if (SaveModeList[SelectItem].isTuesday)
				{
					num++;
					if (flag2)
					{
						text2 += ", ";
					}
					else
					{
						flag2 = true;
					}
					text2 += lang.TranslationLanguage("_Tue");
				}
				if (SaveModeList[SelectItem].isWednesday)
				{
					if (num > 2 && !flag)
					{
						num = 0;
						text2 += "\r\n";
						flag = true;
					}
					if (flag2)
					{
						text2 += ", ";
					}
					else
					{
						flag2 = true;
					}
					text2 += lang.TranslationLanguage("_Wed");
					num++;
				}
				if (SaveModeList[SelectItem].isThursday)
				{
					if (num > 2 && !flag)
					{
						num = 0;
						text2 += "\r\n";
						flag = true;
					}
					if (flag2)
					{
						text2 += ", ";
					}
					else
					{
						flag2 = true;
					}
					text2 += lang.TranslationLanguage("_Thu");
					num++;
				}
				if (SaveModeList[SelectItem].isFriday)
				{
					if (num > 2 && !flag)
					{
						num = 0;
						text2 += "\r\n";
						flag = true;
					}
					if (flag2)
					{
						text2 += ", ";
					}
					else
					{
						flag2 = true;
					}
					text2 += lang.TranslationLanguage("_Fri");
					num++;
				}
				if (SaveModeList[SelectItem].isSaturday)
				{
					if (num > 2 && !flag)
					{
						num = 0;
						text2 += "\r\n";
						flag = true;
					}
					if (flag2)
					{
						text2 += ", ";
					}
					else
					{
						flag2 = true;
					}
					text2 += lang.TranslationLanguage("_Sat");
					num++;
				}
			}
			if (SaveModeList[SelectItem].isBatterySettingAuto)
			{
				text2 = ((nStopChargeLimitFromWMI_17 == 0 || nStopDischargeLimitFromWMI_17 == 0) ? (text2 + "\r\n" + lang.TranslationLanguage("_DischargeLimit") + "：95%") : (text2 + "\r\n" + lang.TranslationLanguage("_DischargeLimit") + "：" + nStopDischargeLimitFromWMI_17 + "%"));
			}
			else
			{
				text2 = text2 + "\r\n" + lang.TranslationLanguage("_DischargeLimit") + "：" + SaveModeList[SelectItem].DischargeLimit + "%";
			}
			((ContentControl)Label_EnergySave_Summary_center).Content = text2;
			text3 = ((!SaveModeList[SelectItem].isBatterySettingAuto) ? (text3 + lang.TranslationLanguage("_BatterySetting") + lang.TranslationLanguage("_Manually")) : (text3 + lang.TranslationLanguage("_BatterySetting") + lang.TranslationLanguage("_Auto")));
			if (SaveModeList[SelectItem].isBatterySettingAuto)
			{
				text3 = ((nStopChargeLimitFromWMI_17 == 0 || nStopDischargeLimitFromWMI_17 == 0) ? (text3 + "\r\n" + lang.TranslationLanguage("_ChargeLimit") + "：100%") : (text3 + "\r\n" + lang.TranslationLanguage("_ChargeLimit") + "：" + nStopChargeLimitFromWMI_17 + "%"));
			}
			else
			{
				text3 = text3 + "\r\n" + lang.TranslationLanguage("_ChargeLimit") + "：" + SaveModeList[SelectItem].ChargeLimit + "%";
			}
			((ContentControl)Label_EnergySave_Summary_right).Content = text3;
		}

		private string Hour24ConvertToHour12(int hour_24)
		{
			if (hour_24 == 0)
			{
				return "12 am";
			}
			if (hour_24 == 12)
			{
				return "12 pm";
			}
			if (hour_24 > 12)
			{
				return hour_24 - 12 + " pm";
			}
			if (hour_24 < 12 && hour_24 != 0)
			{
				return hour_24 + " am";
			}
			return "";
		}

		private void SetUtilityStart()
		{
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Expected Obj, but got Unknown
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Expected Obj, but got Unknown
			BitmapImage val = null;
			if (isUtilityStart)
			{
				val = new BitmapImage(new Uri("pack://application:,,,/Assets/utility_on_normal.png", UriKind.RelativeOrAbsolute));
				Image_StartUtility.Source = (ImageSource)(object)val;
			}
			else
			{
				val = new BitmapImage(new Uri("pack://application:,,,/Assets/utility_off_normal.png", UriKind.RelativeOrAbsolute));
				Image_StartUtility.Source = (ImageSource)(object)val;
			}
		}

		private void SetScheduleOpacity()
		{
			if (SaveModeList[SelectItem].isSchedule1_Enable)
			{
				SetScheduleOpacity(1, 1.0);
			}
			else
			{
				SetScheduleOpacity(1, 0.3);
			}
			if (SaveModeList[SelectItem].isSchedule2_Enable)
			{
				SetScheduleOpacity(2, 1.0);
			}
			else
			{
				SetScheduleOpacity(2, 0.3);
			}
		}

		private void SetBatterySetting()
		{
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Expected Obj, but got Unknown
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Expected Obj, but got Unknown
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Expected Obj, but got Unknown
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Expected Obj, but got Unknown
			if (SaveModeList[SelectItem].isBatterySettingAuto)
			{
				BitmapImage val = null;
				val = new BitmapImage(new Uri("pack://application:,,,/Assets/btn_checkbox_enable.png", UriKind.RelativeOrAbsolute));
				Image_EnergySave_auto.Source = (ImageSource)(object)val;
				val = new BitmapImage(new Uri("pack://application:,,,/Assets/btn_checkbox_disable.png", UriKind.RelativeOrAbsolute));
				Image_EnergySave_manually.Source = (ImageSource)(object)val;
				if (nStopChargeLimitFromWMI_17 != 0 && nStopDischargeLimitFromWMI_17 != 0)
				{
					SetBatteryLimit(nStopChargeLimitFromWMI_17, nStopDischargeLimitFromWMI_17);
				}
				else
				{
					SetBatteryLimit(100, 95);
				}
				isAuto = true;
			}
			else
			{
				BitmapImage val2 = null;
				val2 = new BitmapImage(new Uri("pack://application:,,,/Assets/btn_checkbox_disable.png", UriKind.RelativeOrAbsolute));
				Image_EnergySave_auto.Source = (ImageSource)(object)val2;
				val2 = new BitmapImage(new Uri("pack://application:,,,/Assets/btn_checkbox_enable.png", UriKind.RelativeOrAbsolute));
				Image_EnergySave_manually.Source = (ImageSource)(object)val2;
				SetBatteryLimit(SaveModeList[SelectItem].ChargeLimit, SaveModeList[SelectItem].DischargeLimit);
				isAuto = false;
			}
		}

		private void SetBatteryLimit(int charge, int discharge)
		{
			switch (charge)
			{
			case 10:
				((DependencyObject)Image_EnergySave_charge).SetValue(Canvas.TopProperty, (object)353.0);
				((DependencyObject)Label_EnergySave_charge).SetValue(Canvas.TopProperty, (object)350.0);
				break;
			case 20:
				((DependencyObject)Image_EnergySave_charge).SetValue(Canvas.TopProperty, (object)325.0);
				((DependencyObject)Label_EnergySave_charge).SetValue(Canvas.TopProperty, (object)320.0);
				break;
			case 30:
				((DependencyObject)Image_EnergySave_charge).SetValue(Canvas.TopProperty, (object)295.0);
				((DependencyObject)Label_EnergySave_charge).SetValue(Canvas.TopProperty, (object)290.0);
				break;
			case 40:
				((DependencyObject)Image_EnergySave_charge).SetValue(Canvas.TopProperty, (object)265.0);
				((DependencyObject)Label_EnergySave_charge).SetValue(Canvas.TopProperty, (object)260.0);
				break;
			case 50:
				((DependencyObject)Image_EnergySave_charge).SetValue(Canvas.TopProperty, (object)236.0);
				((DependencyObject)Label_EnergySave_charge).SetValue(Canvas.TopProperty, (object)230.0);
				break;
			case 60:
				((DependencyObject)Image_EnergySave_charge).SetValue(Canvas.TopProperty, (object)206.0);
				((DependencyObject)Label_EnergySave_charge).SetValue(Canvas.TopProperty, (object)200.0);
				break;
			case 70:
				((DependencyObject)Image_EnergySave_charge).SetValue(Canvas.TopProperty, (object)176.0);
				((DependencyObject)Label_EnergySave_charge).SetValue(Canvas.TopProperty, (object)170.0);
				break;
			case 80:
				((DependencyObject)Image_EnergySave_charge).SetValue(Canvas.TopProperty, (object)146.0);
				((DependencyObject)Label_EnergySave_charge).SetValue(Canvas.TopProperty, (object)140.0);
				break;
			case 90:
				((DependencyObject)Image_EnergySave_charge).SetValue(Canvas.TopProperty, (object)117.0);
				((DependencyObject)Label_EnergySave_charge).SetValue(Canvas.TopProperty, (object)110.0);
				break;
			case 100:
				((DependencyObject)Image_EnergySave_charge).SetValue(Canvas.TopProperty, (object)85.0);
				((DependencyObject)Label_EnergySave_charge).SetValue(Canvas.TopProperty, (object)80.0);
				break;
			default:
				((DependencyObject)Image_EnergySave_charge).SetValue(Canvas.TopProperty, (object)85.0);
				((DependencyObject)Label_EnergySave_charge).SetValue(Canvas.TopProperty, (object)80.0);
				break;
			}
			switch (discharge)
			{
			case 10:
				((DependencyObject)Image_EnergySave_discharge).SetValue(Canvas.TopProperty, (object)353.0);
				((DependencyObject)Label_EnergySave_discharge).SetValue(Canvas.TopProperty, (object)350.0);
				break;
			case 20:
				((DependencyObject)Image_EnergySave_discharge).SetValue(Canvas.TopProperty, (object)325.0);
				((DependencyObject)Label_EnergySave_discharge).SetValue(Canvas.TopProperty, (object)320.0);
				break;
			case 30:
				((DependencyObject)Image_EnergySave_discharge).SetValue(Canvas.TopProperty, (object)295.0);
				((DependencyObject)Label_EnergySave_discharge).SetValue(Canvas.TopProperty, (object)290.0);
				break;
			case 40:
				((DependencyObject)Image_EnergySave_discharge).SetValue(Canvas.TopProperty, (object)265.0);
				((DependencyObject)Label_EnergySave_discharge).SetValue(Canvas.TopProperty, (object)260.0);
				break;
			case 50:
				((DependencyObject)Image_EnergySave_discharge).SetValue(Canvas.TopProperty, (object)236.0);
				((DependencyObject)Label_EnergySave_discharge).SetValue(Canvas.TopProperty, (object)230.0);
				break;
			case 60:
				((DependencyObject)Image_EnergySave_discharge).SetValue(Canvas.TopProperty, (object)206.0);
				((DependencyObject)Label_EnergySave_discharge).SetValue(Canvas.TopProperty, (object)200.0);
				break;
			case 70:
				((DependencyObject)Image_EnergySave_discharge).SetValue(Canvas.TopProperty, (object)176.0);
				((DependencyObject)Label_EnergySave_discharge).SetValue(Canvas.TopProperty, (object)170.0);
				break;
			case 80:
				((DependencyObject)Image_EnergySave_discharge).SetValue(Canvas.TopProperty, (object)146.0);
				((DependencyObject)Label_EnergySave_discharge).SetValue(Canvas.TopProperty, (object)140.0);
				break;
			case 90:
				((DependencyObject)Image_EnergySave_discharge).SetValue(Canvas.TopProperty, (object)117.0);
				((DependencyObject)Label_EnergySave_discharge).SetValue(Canvas.TopProperty, (object)110.0);
				break;
			case 95:
				((DependencyObject)Image_EnergySave_discharge).SetValue(Canvas.TopProperty, (object)101.0);
				((DependencyObject)Label_EnergySave_discharge).SetValue(Canvas.TopProperty, (object)95.0);
				break;
			default:
				((DependencyObject)Image_EnergySave_discharge).SetValue(Canvas.TopProperty, (object)85.0);
				((DependencyObject)Label_EnergySave_discharge).SetValue(Canvas.TopProperty, (object)80.0);
				break;
			}
			((ContentControl)Label_EnergySave_charge).Content = charge + "% " + lang.TranslationLanguage("_ChargeLimit");
			((ContentControl)Label_EnergySave_discharge).Content = discharge + "% " + lang.TranslationLanguage("_DischargeLimit");
		}

		private void SetSaveModeListBox()
		{
			((ItemsControl)ListBox_Save_Mode).Items.Clear();
			for (int i = 0; i < SaveModeList.Count; i++)
			{
				AddSaveModeItem(SaveModeList[i].Name);
			}
		}

		private void SetDischargeRoutine()
		{
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Expected Obj, but got Unknown
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Expected Obj, but got Unknown
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Expected Obj, but got Unknown
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Expected Obj, but got Unknown
			//IL_0148: Unknown result type (might be due to invalid IL or missing references)
			//IL_014d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0154: Expected Obj, but got Unknown
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Expected Obj, but got Unknown
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Expected Obj, but got Unknown
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0100: Expected Obj, but got Unknown
			//IL_021e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0223: Unknown result type (might be due to invalid IL or missing references)
			//IL_022a: Expected Obj, but got Unknown
			//IL_018e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0195: Expected Obj, but got Unknown
			//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ac: Expected Obj, but got Unknown
			//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d6: Expected Obj, but got Unknown
			//IL_02f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0300: Expected Obj, but got Unknown
			//IL_0264: Unknown result type (might be due to invalid IL or missing references)
			//IL_026b: Expected Obj, but got Unknown
			//IL_0278: Unknown result type (might be due to invalid IL or missing references)
			//IL_0282: Expected Obj, but got Unknown
			//IL_02a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ac: Expected Obj, but got Unknown
			//IL_03ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_03cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_03d6: Expected Obj, but got Unknown
			//IL_033a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0341: Expected Obj, but got Unknown
			//IL_034e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0358: Expected Obj, but got Unknown
			//IL_0376: Unknown result type (might be due to invalid IL or missing references)
			//IL_037b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0382: Expected Obj, but got Unknown
			//IL_04a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_04a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_04ac: Expected Obj, but got Unknown
			//IL_0410: Unknown result type (might be due to invalid IL or missing references)
			//IL_0417: Expected Obj, but got Unknown
			//IL_0424: Unknown result type (might be due to invalid IL or missing references)
			//IL_042e: Expected Obj, but got Unknown
			//IL_044c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0451: Unknown result type (might be due to invalid IL or missing references)
			//IL_0458: Expected Obj, but got Unknown
			//IL_0576: Unknown result type (might be due to invalid IL or missing references)
			//IL_057b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0582: Expected Obj, but got Unknown
			//IL_04e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_04ed: Expected Obj, but got Unknown
			//IL_04fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_0504: Expected Obj, but got Unknown
			//IL_0522: Unknown result type (might be due to invalid IL or missing references)
			//IL_0527: Unknown result type (might be due to invalid IL or missing references)
			//IL_052e: Expected Obj, but got Unknown
			//IL_064c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0651: Unknown result type (might be due to invalid IL or missing references)
			//IL_0658: Expected Obj, but got Unknown
			//IL_05bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_05c3: Expected Obj, but got Unknown
			//IL_05d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_05da: Expected Obj, but got Unknown
			//IL_05f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_05fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0604: Expected Obj, but got Unknown
			if (SaveModeList[SelectItem].isEveryday)
			{
				BitmapImage val = null;
				val = new BitmapImage(new Uri("pack://application:,,,/Assets/btn_checkbox_enable.png", UriKind.RelativeOrAbsolute));
				Image_EnergySave_Everyday_Check.Source = (ImageSource)(object)val;
				val = new BitmapImage(new Uri("pack://application:,,,/Assets/btn_checkbox_disable.png", UriKind.RelativeOrAbsolute));
				Image_EnergySave_Week_Check.Source = (ImageSource)(object)val;
			}
			else
			{
				BitmapImage val2 = null;
				val2 = new BitmapImage(new Uri("pack://application:,,,/Assets/btn_checkbox_disable.png", UriKind.RelativeOrAbsolute));
				Image_EnergySave_Everyday_Check.Source = (ImageSource)(object)val2;
				val2 = new BitmapImage(new Uri("pack://application:,,,/Assets/btn_checkbox_enable.png", UriKind.RelativeOrAbsolute));
				Image_EnergySave_Week_Check.Source = (ImageSource)(object)val2;
			}
			if (SaveModeList[SelectItem].isSunday)
			{
				ImageBrush val3 = new ImageBrush();
				val3.ImageSource = (ImageSource)new BitmapImage(new Uri("pack://application:,,,/Assets/btn_week_selected.png", UriKind.RelativeOrAbsolute));
				isSundayCheck = true;
				((Control)Label_EnergySave_Sunday).Background = (Brush)(object)val3;
				SolidColorBrush foreground = new SolidColorBrush(Color.FromArgb(byte.MaxValue, (byte)0, (byte)0, (byte)0));
				((Control)Label_EnergySave_Sunday).Foreground = (Brush)(object)foreground;
				EnableDayCount++;
			}
			else
			{
				isSundayCheck = false;
				((Control)Label_EnergySave_Sunday).Background = null;
				SolidColorBrush foreground2 = new SolidColorBrush(Color.FromArgb(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue));
				((Control)Label_EnergySave_Sunday).Foreground = (Brush)(object)foreground2;
				EnableDayCount--;
			}
			if (SaveModeList[SelectItem].isMonday)
			{
				ImageBrush val4 = new ImageBrush();
				val4.ImageSource = (ImageSource)new BitmapImage(new Uri("pack://application:,,,/Assets/btn_week_selected.png", UriKind.RelativeOrAbsolute));
				isMondayCheck = true;
				((Control)Label_EnergySave_Monday).Background = (Brush)(object)val4;
				SolidColorBrush foreground3 = new SolidColorBrush(Color.FromArgb(byte.MaxValue, (byte)0, (byte)0, (byte)0));
				((Control)Label_EnergySave_Monday).Foreground = (Brush)(object)foreground3;
				EnableDayCount++;
			}
			else
			{
				isMondayCheck = false;
				((Control)Label_EnergySave_Monday).Background = null;
				SolidColorBrush foreground4 = new SolidColorBrush(Color.FromArgb(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue));
				((Control)Label_EnergySave_Monday).Foreground = (Brush)(object)foreground4;
				EnableDayCount--;
			}
			if (SaveModeList[SelectItem].isTuesday)
			{
				ImageBrush val5 = new ImageBrush();
				val5.ImageSource = (ImageSource)new BitmapImage(new Uri("pack://application:,,,/Assets/btn_week_selected.png", UriKind.RelativeOrAbsolute));
				isTuesdayCheck = true;
				((Control)Label_EnergySave_Tuesday).Background = (Brush)(object)val5;
				SolidColorBrush foreground5 = new SolidColorBrush(Color.FromArgb(byte.MaxValue, (byte)0, (byte)0, (byte)0));
				((Control)Label_EnergySave_Tuesday).Foreground = (Brush)(object)foreground5;
				EnableDayCount++;
			}
			else
			{
				isTuesdayCheck = false;
				((Control)Label_EnergySave_Tuesday).Background = null;
				SolidColorBrush foreground6 = new SolidColorBrush(Color.FromArgb(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue));
				((Control)Label_EnergySave_Tuesday).Foreground = (Brush)(object)foreground6;
				EnableDayCount--;
			}
			if (SaveModeList[SelectItem].isWednesday)
			{
				ImageBrush val6 = new ImageBrush();
				val6.ImageSource = (ImageSource)new BitmapImage(new Uri("pack://application:,,,/Assets/btn_week_selected.png", UriKind.RelativeOrAbsolute));
				isWednesdayCheck = true;
				((Control)Label_EnergySave_Wednesday).Background = (Brush)(object)val6;
				SolidColorBrush foreground7 = new SolidColorBrush(Color.FromArgb(byte.MaxValue, (byte)0, (byte)0, (byte)0));
				((Control)Label_EnergySave_Wednesday).Foreground = (Brush)(object)foreground7;
				EnableDayCount++;
			}
			else
			{
				isWednesdayCheck = false;
				((Control)Label_EnergySave_Wednesday).Background = null;
				SolidColorBrush foreground8 = new SolidColorBrush(Color.FromArgb(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue));
				((Control)Label_EnergySave_Wednesday).Foreground = (Brush)(object)foreground8;
				EnableDayCount--;
			}
			if (SaveModeList[SelectItem].isThursday)
			{
				ImageBrush val7 = new ImageBrush();
				val7.ImageSource = (ImageSource)new BitmapImage(new Uri("pack://application:,,,/Assets/btn_week_selected.png", UriKind.RelativeOrAbsolute));
				isThursdayCheck = true;
				((Control)Label_EnergySave_Thursday).Background = (Brush)(object)val7;
				SolidColorBrush foreground9 = new SolidColorBrush(Color.FromArgb(byte.MaxValue, (byte)0, (byte)0, (byte)0));
				((Control)Label_EnergySave_Thursday).Foreground = (Brush)(object)foreground9;
				EnableDayCount++;
			}
			else
			{
				isThursdayCheck = false;
				((Control)Label_EnergySave_Thursday).Background = null;
				SolidColorBrush foreground10 = new SolidColorBrush(Color.FromArgb(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue));
				((Control)Label_EnergySave_Thursday).Foreground = (Brush)(object)foreground10;
				EnableDayCount--;
			}
			if (SaveModeList[SelectItem].isFriday)
			{
				ImageBrush val8 = new ImageBrush();
				val8.ImageSource = (ImageSource)new BitmapImage(new Uri("pack://application:,,,/Assets/btn_week_selected.png", UriKind.RelativeOrAbsolute));
				isFridayCheck = true;
				((Control)Label_EnergySave_Friday).Background = (Brush)(object)val8;
				SolidColorBrush foreground11 = new SolidColorBrush(Color.FromArgb(byte.MaxValue, (byte)0, (byte)0, (byte)0));
				((Control)Label_EnergySave_Friday).Foreground = (Brush)(object)foreground11;
				EnableDayCount++;
			}
			else
			{
				isFridayCheck = false;
				((Control)Label_EnergySave_Friday).Background = null;
				SolidColorBrush foreground12 = new SolidColorBrush(Color.FromArgb(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue));
				((Control)Label_EnergySave_Friday).Foreground = (Brush)(object)foreground12;
				EnableDayCount--;
			}
			if (SaveModeList[SelectItem].isSaturday)
			{
				ImageBrush val9 = new ImageBrush();
				val9.ImageSource = (ImageSource)new BitmapImage(new Uri("pack://application:,,,/Assets/btn_week_selected.png", UriKind.RelativeOrAbsolute));
				isSaturdayCheck = true;
				((Control)Label_EnergySave_Saturday).Background = (Brush)(object)val9;
				SolidColorBrush foreground13 = new SolidColorBrush(Color.FromArgb(byte.MaxValue, (byte)0, (byte)0, (byte)0));
				((Control)Label_EnergySave_Saturday).Foreground = (Brush)(object)foreground13;
				EnableDayCount++;
			}
			else
			{
				isSaturdayCheck = false;
				((Control)Label_EnergySave_Saturday).Background = null;
				SolidColorBrush foreground14 = new SolidColorBrush(Color.FromArgb(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue));
				((Control)Label_EnergySave_Saturday).Foreground = (Brush)(object)foreground14;
				EnableDayCount--;
			}
		}

		private void SystemEvents_PowerModeChanged(object sender, PowerModeChangedEventArgs e)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Invalid comparison between Unknown and I4
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0112: Invalid comparison between Unknown and I4
			//IL_012a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0130: Invalid comparison between Unknown and I4
			if ((int)e.Mode == 2)
			{
				int num = (int)(SystemInformation.PowerStatus.BatteryLifePercent * 100f);
				((ContentControl)Label_EnergySave_battery_power).Content = num + "%";
				if (num < 10)
				{
					((FrameworkElement)Image_EnergySave_battery_cabacity).Height = 25.0;
					((DependencyObject)Image_EnergySave_battery_cabacity).SetValue(Canvas.TopProperty, (object)370.0);
				}
				else if (num == 100)
				{
					((FrameworkElement)Image_EnergySave_battery_cabacity).Height = 304.0;
					((DependencyObject)Image_EnergySave_battery_cabacity).SetValue(Canvas.TopProperty, (object)100.0);
				}
				else
				{
					((FrameworkElement)Image_EnergySave_battery_cabacity).Height = 25 + 31 * (num / 10 - 1);
					((DependencyObject)Image_EnergySave_battery_cabacity).SetValue(Canvas.TopProperty, (object)(double)(370 - 30 * (num / 10 - 1)));
				}
				if ((int)SystemInformation.PowerStatus.PowerLineStatus == 1)
				{
					isAC = true;
				}
				else if ((int)SystemInformation.PowerStatus.PowerLineStatus == 0)
				{
					isAC = false;
				}
				Console.WriteLine("BatteryPercent=" + num + ", isAC=" + isAC);
			}
		}

		private void SetDataTable()
		{
			dt.Columns.Add("AC");
			dt.Columns.Add("DC");
			for (int i = 0; i < 60; i++)
			{
				DataRow dataRow = dt.NewRow();
				dataRow["AC"] = 0;
				dt.Rows.Add(dataRow);
			}
		}

		private int GetProductIDFromInsydeBuffer()
		{
			int page = 0;
			int offset = 0;
			int length = 2;
			int result = 0;
			try
			{
				byte[] array = DCHU.ReadAppSettings(page, offset, length);
				byte b = array[0];
				array[0] = array[1];
				array[1] = b;
				result = BitConverter.ToInt16(array, 0);
				if (ClevoID == 0)
				{
					ClevoID = GetProductID_PCI();
				}
			}
			catch
			{
				DebugLog.WriteDbgLog2Outlog("EnergySave GetProductIDFromInsydeBuffer() Error, ProductID=" + result);
			}
			return result;
		}

		private void SetChart()
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Expected Obj, but got Unknown
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Expected Obj, but got Unknown
			ChartArea val = new ChartArea("ChartArea_ACDC");
			val.Area3DStyle.Enable3D = false;
			((Collection<ChartArea>)(object)mainChart.ChartAreas).Add(val);
			Legend val2 = new Legend("Legend_ACDC");
			val2.IsTextAutoFit = true;
			val2.Docking = (Docking)2;
			((Collection<Legend>)(object)mainChart.Legends).Add(val2);
			seCPU.ChartArea = "ChartArea_ACDC";
			seCPU.ChartType = (SeriesChartType)14;
			((DataPointCustomProperties)seCPU).IsVisibleInLegend = false;
			seCPU.Legend = "Legend_ACDC";
			((DataPointCustomProperties)seCPU).LegendText = "AC";
			seCPU.YValueMembers = "AC";
			((DataPointCustomProperties)seCPU).Color = Color.FromArgb(240, 0, 255, 222);
			((Collection<Series>)(object)mainChart.Series).Add(seCPU);
			seCPU2.ChartArea = "ChartArea_ACDC";
			seCPU2.ChartType = (SeriesChartType)14;
			((DataPointCustomProperties)seCPU2).IsVisibleInLegend = false;
			seCPU2.Legend = "Legend_ACDC";
			((DataPointCustomProperties)seCPU2).LegendText = "DC";
			seCPU2.YValueMembers = "DC";
			((DataPointCustomProperties)seCPU2).Color = Color.FromArgb(240, 255, 180, 0);
			((Collection<Series>)(object)mainChart.Series).Add(seCPU2);
			((ChartNamedElementCollection<ChartArea>)(object)mainChart.ChartAreas)["ChartArea_ACDC"].AxisX.MajorGrid.LineColor = Color.FromArgb(240, 0, 255, 222);
			((ChartNamedElementCollection<ChartArea>)(object)mainChart.ChartAreas)["ChartArea_ACDC"].AxisY.MajorGrid.LineColor = Color.FromArgb(240, 0, 255, 222);
			((ChartNamedElementCollection<ChartArea>)(object)mainChart.ChartAreas)["ChartArea_ACDC"].AxisX.LineColor = Color.Transparent;
			((ChartNamedElementCollection<ChartArea>)(object)mainChart.ChartAreas)["ChartArea_ACDC"].AxisY.LineColor = Color.Transparent;
			((ChartNamedElementCollection<ChartArea>)(object)mainChart.ChartAreas)["ChartArea_ACDC"].AxisX.LabelStyle.ForeColor = Color.White;
			((ChartNamedElementCollection<ChartArea>)(object)mainChart.ChartAreas)["ChartArea_ACDC"].AxisY.LabelStyle.ForeColor = Color.White;
			((ChartNamedElementCollection<ChartArea>)(object)mainChart.ChartAreas)["ChartArea_ACDC"].BackColor = Color.FromArgb(255, 28, 28, 28);
			((Control)mainChart).BackColor = Color.FromArgb(255, 28, 28, 28);
			((ChartNamedElementCollection<ChartArea>)(object)mainChart.ChartAreas)["ChartArea_ACDC"].AxisY.Minimum = 0.0;
			((ChartNamedElementCollection<ChartArea>)(object)mainChart.ChartAreas)["ChartArea_ACDC"].AxisY.Maximum = WattLimit;
			((ChartNamedElementCollection<ChartArea>)(object)mainChart.ChartAreas)["ChartArea_ACDC"].AxisX.MajorGrid.LineDashStyle = (ChartDashStyle)4;
			((ChartNamedElementCollection<ChartArea>)(object)mainChart.ChartAreas)["ChartArea_ACDC"].AxisY.MajorGrid.LineDashStyle = (ChartDashStyle)4;
		}

		private void dispatcherTimer_Tick(object sender, EventArgs e)
		{
			if (dt.Rows.Count > 60)
			{
				dt.Rows.RemoveAt(0);
			}
			DataRow dataRow = dt.NewRow();
			int data = 0;
			double num = 0.0;
			if (isAC)
			{
				intArrCount %= 5;
				short num2 = 5;
				short num3 = 139;
				short num4 = 1;
				short num5 = 177;
				int data2 = (num2 << 24) + (num3 << 16) + (num4 << 8) + num5;
				uint num6 = (uint)DCHU.SetWMIForTotalCurrent(65, (uint)data2);
				num6 &= 0xFFFF;
				DebugLog.WriteDbgLog2Outlog("tmp1=" + num6);
				uint num7 = (num6 & 0xFF) << 8;
				uint num8 = (num6 & 0xFF00) >> 8;
				num6 = num7 + num8;
				data2 = 93126656 + (num4 << 8) + num5;
				uint num9 = (uint)DCHU.SetWMIForTotalCurrent(65, (uint)data2);
				decimal num10 = (num9 & 0xFF) switch
				{
					10u => Convert.ToDecimal("0.1"), 
					20u => Convert.ToDecimal("0.2"), 
					5u => Convert.ToDecimal("0.05"), 
					_ => Convert.ToDecimal("0.2"), 
				};
				decimal num11 = Math.Round((decimal)num6 * 3m / 1023m, 2);
				decimal num12 = Convert.ToDecimal(19.2);
				decimal num13 = 0m;
				num13 = num11 / num10;
				decimal num14 = num13 * num12;
				intArr[intArrCount] = num14;
				num14 = Average();
				intArrCount++;
				num = Convert.ToDouble(num14);
			}
			else
			{
				int dCHU_Data = DCHU.GetDCHU_Data(81, ref data);
				byte[] bytes = BitConverter.GetBytes(data);
				short num15 = BitConverter.ToInt16(bytes, 0);
				short num16 = BitConverter.ToInt16(bytes, 2);
				double num17 = (double)num15 / 1000.0;
				double num18 = (double)num16 / 1000.0;
				num = (double)num15 / 1000.0 * (double)num16 / 1000.0;
				if (num < 0.0)
				{
					num *= -1.0;
				}
			}
			double num19 = 485.0 - num * 330.0 / (double)WattLimit;
			((DependencyObject)Image_ConsumptionCurrentValue).SetValue(Canvas.TopProperty, (object)num19);
			((ContentControl)Label_ConsumptionCurrentValue).Content = $"{num:#,0.#}" + " W";
			((DependencyObject)Label_ConsumptionCurrentValue).SetValue(Canvas.TopProperty, (object)(num19 - 8.0));
			if (isAC)
			{
				dataRow["AC"] = num;
				dataRow["DC"] = 0;
			}
			else
			{
				dataRow["AC"] = 0;
				dataRow["DC"] = num;
			}
			dt.Rows.Add(dataRow);
			mainChart.DataBind();
			CommandManager.InvalidateRequerySuggested();
		}

		private decimal Average()
		{
			decimal result = 0m;
			decimal num = 0m;
			decimal[] array = intArr;
			for (int i = 0; i < array.Length; i++)
			{
				int num2 = (int)array[i];
				num += (decimal)num2;
				result = num / 5m;
			}
			return result;
		}

		private void mainWindow_SizeChanged(object sender, SizeChangedEventArgs e)
		{
			((FrameworkElement)mainWindow).Width = ((FrameworkElement)this).Width;
			((FrameworkElement)mainWindow).Height = ((FrameworkElement)this).Height;
		}

		private void Apps_main_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
		{
			//IL_0004: Unknown result type (might be due to invalid IL or missing references)
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			point = ((MouseEventArgs)e).GetPosition((IInputElement)(object)this);
			if (!isWindowsFullscreen)
			{
				double num = 0.0;
				double num2 = 0.0;
				num = ((FrameworkElement)mainWindow).Width / 1920.0;
				num2 = ((FrameworkElement)mainWindow).Height / 1080.0;
				if (point.Y < 81.0 * num2 && point.X > 506.0 * num && point.X < 1414.0 * num)
				{
					((Window)this).DragMove();
				}
			}
		}

		private void Apps_main_MouseMove(object sender, MouseEventArgs e)
		{
			//IL_0004: Unknown result type (might be due to invalid IL or missing references)
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
			point = e.GetPosition((IInputElement)(object)this);
			double num = 0.0;
			double num2 = 0.0;
			num = ((FrameworkElement)mainWindow).Width / 1920.0;
			num2 = ((FrameworkElement)mainWindow).Height / 1080.0;
			Console.WriteLine("Width_rate = " + num + ", Height_rate = " + num2);
			if (!isWindowsFullscreen)
			{
				if (point.Y < 81.0 * num2 && point.X > 506.0 * num && point.X < 1414.0 * num)
				{
					Mouse.OverrideCursor = Cursors.SizeAll;
				}
				else
				{
					Mouse.OverrideCursor = null;
				}
			}
			int num3 = 0;
			Point position = e.GetPosition((IInputElement)(object)Canvas_EnergySave);
			Console.WriteLine("newPos.Y = " + position.Y);
			if (isAuto)
			{
				((FrameworkElement)Image_EnergySave_charge).Cursor = Cursors.Arrow;
				((FrameworkElement)Image_EnergySave_discharge).Cursor = Cursors.Arrow;
				return;
			}
			((FrameworkElement)Image_EnergySave_charge).Cursor = Cursors.Hand;
			((FrameworkElement)Image_EnergySave_discharge).Cursor = Cursors.Hand;
			if (isChargePressed)
			{
				if (position.Y < 94.0)
				{
					num3 = nChargeLimit;
					nChargeLimit = 100;
					((DependencyObject)Image_EnergySave_charge).SetValue(Canvas.TopProperty, (object)85.0);
					((DependencyObject)Label_EnergySave_charge).SetValue(Canvas.TopProperty, (object)75.0);
				}
				else if (position.Y < 126.0 && position.Y >= 94.0)
				{
					num3 = nChargeLimit;
					nChargeLimit = 90;
					if (nChargeLimit <= nDischargeLimit)
					{
						nChargeLimit = num3;
						return;
					}
					((DependencyObject)Image_EnergySave_charge).SetValue(Canvas.TopProperty, (object)117.0);
					((DependencyObject)Label_EnergySave_charge).SetValue(Canvas.TopProperty, (object)105.0);
				}
				else if (position.Y < 155.0 && position.Y >= 126.0)
				{
					num3 = nChargeLimit;
					nChargeLimit = 80;
					if (nChargeLimit <= nDischargeLimit)
					{
						nChargeLimit = num3;
						return;
					}
					((DependencyObject)Image_EnergySave_charge).SetValue(Canvas.TopProperty, (object)146.0);
					((DependencyObject)Label_EnergySave_charge).SetValue(Canvas.TopProperty, (object)135.0);
				}
				else if (position.Y < 185.0 && position.Y >= 155.0)
				{
					num3 = nChargeLimit;
					nChargeLimit = 70;
					if (nChargeLimit <= nDischargeLimit)
					{
						nChargeLimit = num3;
						return;
					}
					((DependencyObject)Image_EnergySave_charge).SetValue(Canvas.TopProperty, (object)176.0);
					((DependencyObject)Label_EnergySave_charge).SetValue(Canvas.TopProperty, (object)165.0);
				}
				else if (position.Y >= 215.0)
				{
					num3 = nChargeLimit;
					nChargeLimit = 60;
					if (nChargeLimit <= nDischargeLimit)
					{
						nChargeLimit = num3;
						return;
					}
					((DependencyObject)Image_EnergySave_charge).SetValue(Canvas.TopProperty, (object)206.0);
					((DependencyObject)Label_EnergySave_charge).SetValue(Canvas.TopProperty, (object)195.0);
				}
				((ContentControl)Label_EnergySave_charge).Content = nChargeLimit + "% Charge Limit";
				Console.WriteLine("newPos.Y = " + position.Y + ", nChargeLimit=" + nChargeLimit + ", nDischargeLimit=" + nDischargeLimit + ", isChargePressed == true");
				SaveModeList[SelectItem].ChargeLimit = nChargeLimit;
			}
			if (isDischargePressed)
			{
				if (position.Y < 126.0 && position.Y >= 94.0)
				{
					num3 = nDischargeLimit;
					nDischargeLimit = 90;
					if (nDischargeLimit >= nChargeLimit)
					{
						nDischargeLimit = num3;
						return;
					}
					((DependencyObject)Image_EnergySave_discharge).SetValue(Canvas.TopProperty, (object)117.0);
					((DependencyObject)Label_EnergySave_discharge).SetValue(Canvas.TopProperty, (object)105.0);
				}
				else if (position.Y < 155.0 && position.Y >= 126.0)
				{
					num3 = nDischargeLimit;
					nDischargeLimit = 80;
					if (nDischargeLimit >= nChargeLimit)
					{
						nDischargeLimit = num3;
						return;
					}
					((DependencyObject)Image_EnergySave_discharge).SetValue(Canvas.TopProperty, (object)146.0);
					((DependencyObject)Label_EnergySave_discharge).SetValue(Canvas.TopProperty, (object)135.0);
				}
				else if (position.Y < 185.0 && position.Y >= 155.0)
				{
					num3 = nDischargeLimit;
					nDischargeLimit = 70;
					if (nDischargeLimit >= nChargeLimit)
					{
						nDischargeLimit = num3;
						return;
					}
					((DependencyObject)Image_EnergySave_discharge).SetValue(Canvas.TopProperty, (object)176.0);
					((DependencyObject)Label_EnergySave_discharge).SetValue(Canvas.TopProperty, (object)165.5);
				}
				else if (position.Y < 215.0 && position.Y >= 185.0)
				{
					num3 = nDischargeLimit;
					nDischargeLimit = 60;
					if (nDischargeLimit >= nChargeLimit)
					{
						nDischargeLimit = num3;
						return;
					}
					((DependencyObject)Image_EnergySave_discharge).SetValue(Canvas.TopProperty, (object)206.0);
					((DependencyObject)Label_EnergySave_discharge).SetValue(Canvas.TopProperty, (object)195.0);
				}
				else if (position.Y < 245.0 && position.Y >= 215.0)
				{
					num3 = nDischargeLimit;
					nDischargeLimit = 50;
					if (nDischargeLimit >= nChargeLimit)
					{
						nDischargeLimit = num3;
						return;
					}
					((DependencyObject)Image_EnergySave_discharge).SetValue(Canvas.TopProperty, (object)236.0);
					((DependencyObject)Label_EnergySave_discharge).SetValue(Canvas.TopProperty, (object)225.0);
				}
				else if (position.Y >= 245.0)
				{
					num3 = nDischargeLimit;
					nDischargeLimit = 40;
					if (nDischargeLimit >= nChargeLimit)
					{
						nDischargeLimit = num3;
						return;
					}
					((DependencyObject)Image_EnergySave_discharge).SetValue(Canvas.TopProperty, (object)265.0);
					((DependencyObject)Label_EnergySave_discharge).SetValue(Canvas.TopProperty, (object)255.0);
				}
				((ContentControl)Label_EnergySave_discharge).Content = nDischargeLimit + "% Discharge Limit";
				Console.WriteLine("newPos.Y = " + position.Y + ", nChargeLimit=" + nChargeLimit + ", nDischargeLimit=" + nDischargeLimit + ", isDischargePressed == true");
				SaveModeList[SelectItem].DischargeLimit = nDischargeLimit;
			}
			UpdateEnergySaveUI();
		}

		private void Button_Click_Close(object sender, RoutedEventArgs e)
		{
			((Window)this).Close();
		}

		private void Button_Click_Minimize(object sender, RoutedEventArgs e)
		{
			((Window)this).WindowState = (WindowState)1;
		}

		private void Button_Click_Window(object sender, RoutedEventArgs e)
		{
			if (isWindowsFullscreen)
			{
				isWindowsFullscreen = false;
				WindowFitSize();
			}
			else
			{
				isWindowsFullscreen = true;
				WindowFullSrceen();
			}
		}

		private void CenterWindowOnScreen()
		{
			double primaryScreenWidth = SystemParameters.PrimaryScreenWidth;
			double primaryScreenHeight = SystemParameters.PrimaryScreenHeight;
			double width = ((FrameworkElement)this).Width;
			double height = ((FrameworkElement)this).Height;
			((Window)this).Left = primaryScreenWidth / 2.0 - width / 2.0;
			((Window)this).Top = primaryScreenHeight / 2.0 - height / 2.0;
			((Window)this).Topmost = false;
		}

		private void WindowFitSize()
		{
			//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d4: Expected Obj, but got Unknown
			//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ea: Expected Obj, but got Unknown
			double primaryScreenWidth = SystemParameters.PrimaryScreenWidth;
			double primaryScreenHeight = SystemParameters.PrimaryScreenHeight;
			rateW = 2560f / (float)primaryScreenWidth;
			rateH = 1440f / (float)primaryScreenHeight;
			maxW = Math.Round(1920.0 / (double)rateW, 0);
			maxH = Math.Round(1080.0 / (double)rateH, 0);
			((Window)this).WindowState = (WindowState)0;
			((FrameworkElement)this).MaxWidth = maxW + 20.0;
			((FrameworkElement)this).MaxHeight = maxH + 18.0;
			((FrameworkElement)this).MinWidth = maxW / 2.0;
			((FrameworkElement)this).MinHeight = maxH / 2.0;
			((FrameworkElement)mainViewbox).Width = maxW;
			((FrameworkElement)mainViewbox).Height = maxH;
			((Window)mainWindow).Left = primaryScreenWidth / 2.0 - maxW / 2.0;
			((Window)mainWindow).Top = primaryScreenHeight / 2.0 - maxH / 2.0;
			Console.WriteLine("mainWindow.Left=" + ((Window)mainWindow).Left + ", mainWindow.Top=" + ((Window)mainWindow).Top);
			if (((Window)mainWindow).Left < 0.0)
			{
				((Window)this).Left = 0.0;
			}
			if (((Window)mainWindow).Top < 0.0)
			{
				((Window)this).Top = 0.0;
			}
			ImageBrush val = new ImageBrush();
			val.ImageSource = (ImageSource)new BitmapImage(new Uri("pack://application:,,,/Assets/ic_window.png", UriKind.RelativeOrAbsolute));
			((Control)btnWindow).Background = (Brush)(object)val;
			((Window)this).Topmost = false;
		}

		private void WindowFullSrceen()
		{
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Expected Obj, but got Unknown
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Expected Obj, but got Unknown
			((UIElement)this).Visibility = (Visibility)1;
			((Window)this).WindowState = (WindowState)0;
			((FrameworkElement)this).MaxWidth = double.PositiveInfinity;
			((FrameworkElement)this).MaxHeight = double.PositiveInfinity;
			((Window)this).WindowState = (WindowState)2;
			((UIElement)this).Visibility = (Visibility)0;
			((FrameworkElement)mainWindow).Width = ((FrameworkElement)this).Width;
			((FrameworkElement)mainWindow).Height = ((FrameworkElement)this).Height;
			((FrameworkElement)mainViewbox).Width = ((FrameworkElement)this).Width;
			((FrameworkElement)mainViewbox).Height = ((FrameworkElement)this).Height;
			ImageBrush val = new ImageBrush();
			val.ImageSource = (ImageSource)new BitmapImage(new Uri("pack://application:,,,/Assets/ic_fullscreen.png", UriKind.RelativeOrAbsolute));
			((Control)btnWindow).Background = (Brush)(object)val;
		}

		private void Image_EnergySave_MouseEnter(object sender, MouseEventArgs e)
		{
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected Obj, but got Unknown
			BitmapImage val = null;
			if (nPageSelect == nPowerPlanPage)
			{
				val = new BitmapImage(new Uri("pack://application:,,,/Assets/btn_panel_hover.png", UriKind.RelativeOrAbsolute));
				Image_EnergySave.Source = (ImageSource)(object)val;
			}
			else if (nPageSelect != nEnergySavePage)
			{
			}
		}

		private void Image_EnergySave_MouseLeave(object sender, MouseEventArgs e)
		{
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected Obj, but got Unknown
			BitmapImage val = null;
			if (nPageSelect == nPowerPlanPage)
			{
				val = new BitmapImage(new Uri("pack://application:,,,/Assets/btn_panel_normal.png", UriKind.RelativeOrAbsolute));
				Image_EnergySave.Source = (ImageSource)(object)val;
			}
			else if (nPageSelect != nEnergySavePage)
			{
			}
		}

		private void Image_EnergySave_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
		{
			nPageSelect = nEnergySavePage;
		}

		private void Image_EnergySave_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Expected Obj, but got Unknown
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Expected Obj, but got Unknown
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Expected Obj, but got Unknown
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Expected Obj, but got Unknown
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Expected Obj, but got Unknown
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Expected Obj, but got Unknown
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Expected Obj, but got Unknown
			BitmapImage val = null;
			val = new BitmapImage(new Uri("pack://application:,,,/Assets/btn_panel_selected.png", UriKind.RelativeOrAbsolute));
			Image_EnergySave.Source = (ImageSource)(object)val;
			val = new BitmapImage(new Uri("pack://application:,,,/Assets/btn_panel_normal.png", UriKind.RelativeOrAbsolute));
			Image_PowerPlan.Source = (ImageSource)(object)val;
			val = new BitmapImage(new Uri("pack://application:,,,/Assets/ic_energy_save_selected.png", UriKind.RelativeOrAbsolute));
			Image_EnergySave_icon.Source = (ImageSource)(object)val;
			val = new BitmapImage(new Uri("pack://application:,,,/Assets/ic_power_plan_normal.png", UriKind.RelativeOrAbsolute));
			Image_PowerPlan_icon.Source = (ImageSource)(object)val;
			ImageBrush val2 = new ImageBrush();
			val2.ImageSource = (ImageSource)new BitmapImage(new Uri("pack://application:,,,/Assets/bg_energy_save.png", UriKind.RelativeOrAbsolute));
			((Panel)Apps_main).Background = (Brush)(object)val2;
			((UIElement)Canvas_PowerPlan).Visibility = (Visibility)1;
			((UIElement)Canvas_EnergySave).Visibility = (Visibility)0;
			((UIElement)grid_Disable_background).Visibility = (Visibility)0;
			isLock = true;
			val = new BitmapImage(new Uri("pack://application:,,,/Assets/btn_lock_normal.png", UriKind.RelativeOrAbsolute));
			Image_EnergySave_lock.Source = (ImageSource)(object)val;
			((ContentControl)Label_EnergySave_lock).Content = lang.TranslationLanguage("_UnlockToModify");
			((UIElement)grid_Disable_background).Visibility = (Visibility)0;
			((UIElement)Image_EnergySave_save).Visibility = (Visibility)1;
			((UIElement)Label_EnergySave_save).Visibility = (Visibility)1;
			int num = (int)(SystemInformation.PowerStatus.BatteryLifePercent * 100f);
			((ContentControl)Label_EnergySave_battery_power).Content = num + "%";
			if (num < 10)
			{
				((FrameworkElement)Image_EnergySave_battery_cabacity).Height = 25.0;
				((DependencyObject)Image_EnergySave_battery_cabacity).SetValue(Canvas.TopProperty, (object)370.0);
			}
			else if (num == 100)
			{
				((FrameworkElement)Image_EnergySave_battery_cabacity).Height = 304.0;
				((DependencyObject)Image_EnergySave_battery_cabacity).SetValue(Canvas.TopProperty, (object)100.0);
			}
			else
			{
				((FrameworkElement)Image_EnergySave_battery_cabacity).Height = 25 + 31 * (num / 10 - 1);
				((DependencyObject)Image_EnergySave_battery_cabacity).SetValue(Canvas.TopProperty, (object)(double)(370 - 30 * (num / 10 - 1)));
			}
		}

		private void Image_StartUtility_MouseEnter(object sender, MouseEventArgs e)
		{
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Expected Obj, but got Unknown
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Expected Obj, but got Unknown
			BitmapImage val = null;
			if (isUtilityStart)
			{
				val = new BitmapImage(new Uri("pack://application:,,,/Assets/utility_on_hover.png", UriKind.RelativeOrAbsolute));
				Image_StartUtility.Source = (ImageSource)(object)val;
			}
			else
			{
				val = new BitmapImage(new Uri("pack://application:,,,/Assets/utility_off_hover.png", UriKind.RelativeOrAbsolute));
				Image_StartUtility.Source = (ImageSource)(object)val;
			}
		}

		private void Image_StartUtility_MouseLeave(object sender, MouseEventArgs e)
		{
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Expected Obj, but got Unknown
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Expected Obj, but got Unknown
			BitmapImage val = null;
			if (isUtilityStart)
			{
				val = new BitmapImage(new Uri("pack://application:,,,/Assets/utility_on_normal.png", UriKind.RelativeOrAbsolute));
				Image_StartUtility.Source = (ImageSource)(object)val;
			}
			else
			{
				val = new BitmapImage(new Uri("pack://application:,,,/Assets/utility_off_normal.png", UriKind.RelativeOrAbsolute));
				Image_StartUtility.Source = (ImageSource)(object)val;
			}
		}

		private void Image_StartUtility_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
		{
			if (isUtilityStart)
			{
				isUtilityStart = false;
			}
			else
			{
				isUtilityStart = true;
			}
		}

		private void Image_StartUtility_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Expected Obj, but got Unknown
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Expected Obj, but got Unknown
			if (CheckScheduleOverlapOrNot())
			{
				MessageBox.Show("Two Schedules should not be overlapped. At least an hour gap between two schedules.");
				return;
			}
			BitmapImage val = null;
			if (isUtilityStart)
			{
				val = new BitmapImage(new Uri("pack://application:,,,/Assets/utility_on_normal.png", UriKind.RelativeOrAbsolute));
				Image_StartUtility.Source = (ImageSource)(object)val;
				EnableEnergySave(bEnable: false);
				cmd = GetAllCommandForWMI_118();
				SetEnergySaveInfo2EC(cmd);
				EnableEnergySave(bEnable: true);
				SetSaveModeList2Ini();
				SetSelectProfile();
			}
			else
			{
				val = new BitmapImage(new Uri("pack://application:,,,/Assets/utility_off_normal.png", UriKind.RelativeOrAbsolute));
				Image_StartUtility.Source = (ImageSource)(object)val;
				EnableEnergySave(bEnable: false);
				BatteryRefreshCommand(0, 1, 0);
				Thread.Sleep(500);
				BatteryRefreshCommand(1, 1, 0);
			}
			SetEnergySaveStatus();
		}

		private static void BatteryRefreshCommand(int ACOFF, int Refresh, int FlexiCharge)
		{
			SetACOFF(ACOFF);
			SetBatteryRefresh(Refresh);
			SetBatteryFlexiDischange(FlexiCharge);
		}

		private static void SetACOFF(int value)
		{
			DCHU.SetWMI(121, 28, (uint)value);
		}

		private static void SetBatteryFlexiDischange(int value)
		{
			DCHU.SetWMI(118, 7, (uint)value);
		}

		private static void SetBatteryRefresh(int value)
		{
			DCHU.SetWMI(121, 29, (uint)value);
		}

		private void SetEnergySaveInfo2EC(List<int> cmd)
		{
			for (int i = 0; i < cmd.Count; i++)
			{
				DCHU.SetWMI(118, (uint)cmd[i]);
			}
		}

		private void EnableEnergySave(bool bEnable)
		{
			int num = 0;
			num = ((!bEnable) ? 83886080 : 83886081);
			DCHU.SetWMI(118, (uint)num);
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
				num6++;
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
				num8++;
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

		private void Image_PowerPlan_MouseEnter(object sender, MouseEventArgs e)
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Expected Obj, but got Unknown
			BitmapImage val = null;
			if (nPageSelect != nPowerPlanPage && nPageSelect == nEnergySavePage)
			{
				val = new BitmapImage(new Uri("pack://application:,,,/Assets/btn_panel_hover.png", UriKind.RelativeOrAbsolute));
				Image_PowerPlan.Source = (ImageSource)(object)val;
			}
		}

		private void Image_PowerPlan_MouseLeave(object sender, MouseEventArgs e)
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Expected Obj, but got Unknown
			BitmapImage val = null;
			if (nPageSelect != nPowerPlanPage && nPageSelect == nEnergySavePage)
			{
				val = new BitmapImage(new Uri("pack://application:,,,/Assets/btn_panel_normal.png", UriKind.RelativeOrAbsolute));
				Image_PowerPlan.Source = (ImageSource)(object)val;
			}
		}

		private void Image_PowerPlan_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
		{
			nPageSelect = nPowerPlanPage;
		}

		private void Image_PowerPlan_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Expected Obj, but got Unknown
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Expected Obj, but got Unknown
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Expected Obj, but got Unknown
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Expected Obj, but got Unknown
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Expected Obj, but got Unknown
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Expected Obj, but got Unknown
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Expected Obj, but got Unknown
			BitmapImage val = null;
			val = new BitmapImage(new Uri("pack://application:,,,/Assets/btn_panel_normal.png", UriKind.RelativeOrAbsolute));
			Image_EnergySave.Source = (ImageSource)(object)val;
			val = new BitmapImage(new Uri("pack://application:,,,/Assets/btn_panel_selected.png", UriKind.RelativeOrAbsolute));
			Image_PowerPlan.Source = (ImageSource)(object)val;
			val = new BitmapImage(new Uri("pack://application:,,,/Assets/ic_energy_save_normal.png", UriKind.RelativeOrAbsolute));
			Image_EnergySave_icon.Source = (ImageSource)(object)val;
			val = new BitmapImage(new Uri("pack://application:,,,/Assets/ic_power_plan_selected.png", UriKind.RelativeOrAbsolute));
			Image_PowerPlan_icon.Source = (ImageSource)(object)val;
			ImageBrush val2 = new ImageBrush();
			val2.ImageSource = (ImageSource)new BitmapImage(new Uri("pack://application:,,,/Assets/bg_power_plan.png", UriKind.RelativeOrAbsolute));
			((Panel)Apps_main).Background = (Brush)(object)val2;
			((UIElement)Canvas_PowerPlan).Visibility = (Visibility)0;
			((UIElement)Canvas_EnergySave).Visibility = (Visibility)1;
			((UIElement)grid_Disable_background).Visibility = (Visibility)1;
			isLock = true;
			val = new BitmapImage(new Uri("pack://application:,,,/Assets/btn_lock_normal.png", UriKind.RelativeOrAbsolute));
			Image_EnergySave_lock.Source = (ImageSource)(object)val;
			((ContentControl)Label_EnergySave_lock).Content = lang.TranslationLanguage("_UnlockToModify");
			((UIElement)Image_EnergySave_save).Visibility = (Visibility)1;
			((UIElement)Label_EnergySave_save).Visibility = (Visibility)1;
			GetSaveModeCountFromIni();
			if (SaveModeCount > 0)
			{
				GetSaveModeListFromIni();
				GetEnergySaveStatus();
			}
			else
			{
				SaveModeList.Clear();
				AddNew2SaveModeList("Default");
				SelectItem = 0;
				isUtilityStart = false;
			}
			GetSelectProfile();
			SetSaveModeListBox();
			UpdateEnergySaveUI();
			setSaveModeSelect(SelectItem);
		}

		private void Image_Minute_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
		{
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Expected Obj, but got Unknown
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Expected Obj, but got Unknown
			//IL_0127: Unknown result type (might be due to invalid IL or missing references)
			//IL_0131: Expected Obj, but got Unknown
			BitmapImage val = null;
			val = new BitmapImage(new Uri("pack://application:,,,/Assets/btn_checkbox_enable.png", UriKind.RelativeOrAbsolute));
			Image_Minute.Source = (ImageSource)(object)val;
			val = new BitmapImage(new Uri("pack://application:,,,/Assets/btn_checkbox_disable.png", UriKind.RelativeOrAbsolute));
			Image_Second.Source = (ImageSource)(object)val;
			((ContentControl)Label_Legend).Content = lang.TranslationLanguage("_PowerUsageMin");
			dt.Clear();
			for (int i = 0; i < 60; i++)
			{
				DataRow dataRow = dt.NewRow();
				dataRow["AC"] = 0;
				dt.Rows.Add(dataRow);
			}
			mainChart.DataBind();
			((DependencyObject)Image_ConsumptionCurrentValue).SetValue(Canvas.TopProperty, (object)485.0);
			((ContentControl)Label_ConsumptionCurrentValue).Content = $"{0:#,0.#}" + " W";
			((DependencyObject)Label_ConsumptionCurrentValue).SetValue(Canvas.TopProperty, (object)477.0);
			dispatcherTimer.Stop();
			dispatcherTimer = new DispatcherTimer();
			dispatcherTimer.Tick += dispatcherTimer_Tick;
			dispatcherTimer.Interval = new TimeSpan(0, 1, 0);
			dispatcherTimer.Start();
			isSecond = false;
		}

		private void Image_Second_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
		{
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Expected Obj, but got Unknown
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Expected Obj, but got Unknown
			//IL_0127: Unknown result type (might be due to invalid IL or missing references)
			//IL_0131: Expected Obj, but got Unknown
			BitmapImage val = null;
			val = new BitmapImage(new Uri("pack://application:,,,/Assets/btn_checkbox_disable.png", UriKind.RelativeOrAbsolute));
			Image_Minute.Source = (ImageSource)(object)val;
			val = new BitmapImage(new Uri("pack://application:,,,/Assets/btn_checkbox_enable.png", UriKind.RelativeOrAbsolute));
			Image_Second.Source = (ImageSource)(object)val;
			((ContentControl)Label_Legend).Content = lang.TranslationLanguage("_PowerUsageSec");
			dt.Clear();
			for (int i = 0; i < 60; i++)
			{
				DataRow dataRow = dt.NewRow();
				dataRow["AC"] = 0;
				dt.Rows.Add(dataRow);
			}
			mainChart.DataBind();
			((DependencyObject)Image_ConsumptionCurrentValue).SetValue(Canvas.TopProperty, (object)485.0);
			((ContentControl)Label_ConsumptionCurrentValue).Content = $"{0:#,0.#}" + " W";
			((DependencyObject)Label_ConsumptionCurrentValue).SetValue(Canvas.TopProperty, (object)477.0);
			dispatcherTimer.Stop();
			dispatcherTimer = new DispatcherTimer();
			dispatcherTimer.Tick += dispatcherTimer_Tick;
			dispatcherTimer.Interval = new TimeSpan(0, 0, 1);
			dispatcherTimer.Start();
			isSecond = true;
		}

		private void LoadPowerPlanScheme()
		{
			Dictionary<Guid, PowerPlanInfo> allPowerSchemas = PowerSchemeHelper.GetAllPowerSchemas();
			int num = 0;
			string text = "";
			Guid powerActiveScheme = PowerSchemeHelper.GetPowerActiveScheme();
			foreach (KeyValuePair<Guid, PowerPlanInfo> item in allPowerSchemas)
			{
				if (item.Value.SchemeGuid == powerActiveScheme)
				{
					text = item.Value.FriendlyName;
				}
				num++;
			}
			((ContentControl)Label_PowerPlan_Summary).Content = lang.TranslationLanguage("_CurrentPowerPlan") + text;
		}

		private void Ellipse_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
		{
			_isPressed = true;
			_isPressed_2 = false;
		}

		private void Ellipse_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			_isPressed = false;
			_isPressed_2 = false;
		}

		private void Ellipse_MouseMove(object sender, MouseEventArgs e)
		{
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_04cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_04d6: Expected Obj, but got Unknown
			//IL_0505: Unknown result type (might be due to invalid IL or missing references)
			//IL_050a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0511: Expected Obj, but got Unknown
			//IL_0456: Unknown result type (might be due to invalid IL or missing references)
			//IL_045d: Expected Obj, but got Unknown
			//IL_048c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0491: Unknown result type (might be due to invalid IL or missing references)
			//IL_0498: Expected Obj, but got Unknown
			ControlTemplate template = ((Control)knob).Template;
			ProgressCircle progressCircle = (ProgressCircle)((FrameworkTemplate)template).FindName("circle", (FrameworkElement)(object)knob);
			ProgressCircle progressCircle2 = (ProgressCircle)((FrameworkTemplate)template).FindName("circle2", (FrameworkElement)(object)knob);
			if (!SaveModeList[SelectItem].isSchedule1_Enable)
			{
				return;
			}
			int num = 0;
			if (_isPressed)
			{
				if (_templateCanvas == null)
				{
					object source = ((RoutedEventArgs)e).Source;
					_templateCanvas = MyHelper.FindParent<Canvas>((FrameworkElement)((source is Ellipse) ? source : null));
					if (_templateCanvas == null)
					{
						return;
					}
				}
				Point position = e.GetPosition((IInputElement)(object)_templateCanvas);
				double angleR = MyHelper.GetAngleR(position, 150.0);
				double num2 = angleR / (Math.PI * 2.0);
				double num3 = (int)((((RangeBase)knob).Maximum - ((RangeBase)knob).Minimum) * angleR / (Math.PI * 2.0));
				num = 4 * (int)((RangeBase)knob).Value + (int)((RangeBase)knob).Value / 6;
				if (num3 < EndValue)
				{
					((RangeBase)knob).Value = num3;
					StartValue = ((RangeBase)knob).Value;
					progressCircle2.Value = 4 * (int)((RangeBase)knob).Value + (int)((RangeBase)knob).Value / 6;
				}
			}
			if (_isPressed_2)
			{
				if (_templateCanvas_2 == null)
				{
					object source2 = ((RoutedEventArgs)e).Source;
					_templateCanvas_2 = MyHelper.FindParent<Canvas>((FrameworkElement)((source2 is Ellipse) ? source2 : null));
					if (_templateCanvas_2 == null)
					{
						return;
					}
				}
				Point position2 = e.GetPosition((IInputElement)(object)_templateCanvas_2);
				double angleR2 = MyHelper.GetAngleR(position2, 150.0);
				double num4 = (int)((((RangeBase)knob2).Maximum - ((RangeBase)knob2).Minimum) * angleR2 / (Math.PI * 2.0));
				if (num4 > StartValue)
				{
					((RangeBase)knob2).Value = num4;
					EndValue = ((RangeBase)knob2).Value;
					progressCircle.Value = 4 * (int)((RangeBase)knob2).Value + (int)((RangeBase)knob2).Value / 6;
				}
				else if (num4 == 0.0 && progressCircle.Value == 95)
				{
					EndValue = ((RangeBase)knob2).Value + 0.1;
					((RangeBase)knob2).Value = 0.0;
					progressCircle.Value = 100;
				}
			}
			SaveModeList[SelectItem].Schedule1_Start = (int)StartValue;
			SaveModeList[SelectItem].Schedule1_End = (int)EndValue;
			string text = "";
			text = text + StartValue + " - ";
			text = ((!(EndValue > 23.0)) ? (text + EndValue) : (text + "0"));
			((ContentControl)Label_EnergySave_schedule1_time).Content = text;
			Console.WriteLine("_isPressed=" + _isPressed + ", _isPressed_2" + _isPressed_2 + ", knob.Value=" + ((RangeBase)knob).Value + ", knob2.Value=" + ((RangeBase)knob2).Value + ", circle.Value=" + progressCircle.Value + ", circle2.Value=" + progressCircle2.Value + ", nextProgressValue=" + num);
			UpdateEnergySaveUI();
			if (CheckScheduleOverlapOrNot())
			{
				((UIElement)Image_EnergySave_save).IsEnabled = false;
				BitmapImage source3 = new BitmapImage(new Uri("pack://application:,,,/Assets/btn_save_pressed.png", UriKind.RelativeOrAbsolute));
				Image_EnergySave_save.Source = (ImageSource)(object)source3;
				((UIElement)Label_EnergySave_save).IsEnabled = false;
				SolidColorBrush foreground = new SolidColorBrush(Color.FromArgb(byte.MaxValue, (byte)159, (byte)159, (byte)159));
				((Control)Label_EnergySave_save).Foreground = (Brush)(object)foreground;
				((UIElement)Label_EnergySave_Warning).Visibility = (Visibility)0;
			}
			else
			{
				((UIElement)Image_EnergySave_save).IsEnabled = true;
				BitmapImage source4 = new BitmapImage(new Uri("pack://application:,,,/Assets/btn_save_normal.png", UriKind.RelativeOrAbsolute));
				Image_EnergySave_save.Source = (ImageSource)(object)source4;
				((UIElement)Label_EnergySave_save).IsEnabled = true;
				SolidColorBrush foreground2 = new SolidColorBrush(Color.FromArgb(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue));
				((Control)Label_EnergySave_save).Foreground = (Brush)(object)foreground2;
				((UIElement)Label_EnergySave_Warning).Visibility = (Visibility)1;
			}
		}

		private void Ellipse_MouseLeftButtonDown_2(object sender, MouseButtonEventArgs e)
		{
			_isPressed = false;
			_isPressed_2 = true;
		}

		private void Ellipse_MouseLeftButtonUp_2(object sender, MouseButtonEventArgs e)
		{
			_isPressed = false;
			_isPressed_2 = false;
		}

		private void Ellipse_MouseMove_2(object sender, MouseEventArgs e)
		{
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			if (!_isPressed_2)
			{
				return;
			}
			if (_templateCanvas_2 == null)
			{
				object source = ((RoutedEventArgs)e).Source;
				_templateCanvas_2 = MyHelper.FindParent<Canvas>((FrameworkElement)((source is Ellipse) ? source : null));
				if (_templateCanvas_2 == null)
				{
					return;
				}
			}
			Point position = e.GetPosition((IInputElement)(object)_templateCanvas_2);
			double angleR = MyHelper.GetAngleR(position, 150.0);
			((RangeBase)knob2).Value = (((RangeBase)knob2).Maximum - ((RangeBase)knob2).Minimum) * angleR / (Math.PI * 2.0);
		}

		private void Grid_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			_isPressed = false;
			_isPressed_2 = false;
			_isPressed_3 = false;
			_isPressed_4 = false;
			isChargePressed = false;
			isDischargePressed = false;
		}

		private void Ellipse_schedule1_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
		{
			if (SaveModeList[SelectItem].isSchedule1_Enable)
			{
				SaveModeList[SelectItem].isSchedule1_Enable = false;
				SetScheduleOpacity(1, 0.3);
			}
			else
			{
				SaveModeList[SelectItem].isSchedule1_Enable = true;
				SetScheduleOpacity(1, 1.0);
			}
			UpdateEnergySaveUI();
		}

		private void SetScheduleOpacity(int schedule, double opacity)
		{
			switch (schedule)
			{
			case 1:
				((UIElement)knob).Opacity = opacity;
				((UIElement)knob2).Opacity = opacity;
				((UIElement)Label_EnergySave_schedule_1_0).Opacity = opacity;
				((UIElement)Label_EnergySave_schedule_1_6).Opacity = opacity;
				((UIElement)Label_EnergySave_schedule_1_12).Opacity = opacity;
				((UIElement)Label_EnergySave_schedule_1_18).Opacity = opacity;
				((UIElement)Label_EnergySave_1).Opacity = opacity;
				((UIElement)Label_EnergySave_schedule1).Opacity = opacity;
				((UIElement)Label_EnergySave_schedule1_time).Opacity = opacity;
				break;
			case 2:
				((UIElement)knob3).Opacity = opacity;
				((UIElement)knob4).Opacity = opacity;
				((UIElement)Label_EnergySave_schedule_2_0).Opacity = opacity;
				((UIElement)Label_EnergySave_schedule_2_6).Opacity = opacity;
				((UIElement)Label_EnergySave_schedule_2_12).Opacity = opacity;
				((UIElement)Label_EnergySave_schedule_2_18).Opacity = opacity;
				((UIElement)Label_EnergySave_2).Opacity = opacity;
				((UIElement)Label_EnergySave_schedule2).Opacity = opacity;
				((UIElement)Label_EnergySave_schedule2_time).Opacity = opacity;
				break;
			}
		}

		private void SetSchedule1FromList(int startTime, int endTime)
		{
			ControlTemplate template = ((Control)knob).Template;
			ProgressCircle progressCircle = (ProgressCircle)((FrameworkTemplate)template).FindName("circle", (FrameworkElement)(object)knob);
			ProgressCircle progressCircle2 = (ProgressCircle)((FrameworkTemplate)template).FindName("circle2", (FrameworkElement)(object)knob);
			((RangeBase)knob).Value = startTime;
			((RangeBase)knob2).Value = endTime;
			progressCircle.Value = 4 * (int)((RangeBase)knob2).Value + (int)((RangeBase)knob2).Value / 6;
			progressCircle2.Value = 4 * (int)((RangeBase)knob).Value + (int)((RangeBase)knob).Value / 6;
			StartValue = startTime;
			EndValue = endTime;
			((ContentControl)Label_EnergySave_schedule1_time).Content = startTime + " - " + endTime;
		}

		private void Ellipse_MouseLeftButtonDown_3(object sender, MouseButtonEventArgs e)
		{
			_isPressed_3 = true;
			_isPressed_4 = false;
		}

		private void Ellipse_MouseLeftButtonUp_3(object sender, MouseButtonEventArgs e)
		{
			_isPressed_3 = false;
			_isPressed_4 = false;
		}

		private void Ellipse_MouseMove_3(object sender, MouseEventArgs e)
		{
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_04cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_04d6: Expected Obj, but got Unknown
			//IL_0505: Unknown result type (might be due to invalid IL or missing references)
			//IL_050a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0511: Expected Obj, but got Unknown
			//IL_0456: Unknown result type (might be due to invalid IL or missing references)
			//IL_045d: Expected Obj, but got Unknown
			//IL_048c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0491: Unknown result type (might be due to invalid IL or missing references)
			//IL_0498: Expected Obj, but got Unknown
			ControlTemplate template = ((Control)knob3).Template;
			ProgressCircle progressCircle = (ProgressCircle)((FrameworkTemplate)template).FindName("circle3", (FrameworkElement)(object)knob3);
			ProgressCircle progressCircle2 = (ProgressCircle)((FrameworkTemplate)template).FindName("circle4", (FrameworkElement)(object)knob3);
			if (!SaveModeList[SelectItem].isSchedule2_Enable)
			{
				return;
			}
			int num = 0;
			if (_isPressed_3)
			{
				if (_templateCanvas_3 == null)
				{
					object source = ((RoutedEventArgs)e).Source;
					_templateCanvas_3 = MyHelper.FindParent<Canvas>((FrameworkElement)((source is Ellipse) ? source : null));
					if (_templateCanvas_3 == null)
					{
						return;
					}
				}
				Point position = e.GetPosition((IInputElement)(object)_templateCanvas_3);
				double angleR = MyHelper.GetAngleR(position, 150.0);
				double num2 = angleR / (Math.PI * 2.0);
				double num3 = (int)((((RangeBase)knob3).Maximum - ((RangeBase)knob3).Minimum) * angleR / (Math.PI * 2.0));
				num = 4 * (int)((RangeBase)knob3).Value + (int)((RangeBase)knob3).Value / 6;
				if (num3 < EndValue_2)
				{
					((RangeBase)knob3).Value = num3;
					StartValue_2 = ((RangeBase)knob3).Value;
					progressCircle2.Value = 4 * (int)((RangeBase)knob3).Value + (int)((RangeBase)knob3).Value / 6;
				}
			}
			if (_isPressed_4)
			{
				if (_templateCanvas_4 == null)
				{
					object source2 = ((RoutedEventArgs)e).Source;
					_templateCanvas_4 = MyHelper.FindParent<Canvas>((FrameworkElement)((source2 is Ellipse) ? source2 : null));
					if (_templateCanvas_4 == null)
					{
						return;
					}
				}
				Point position2 = e.GetPosition((IInputElement)(object)_templateCanvas_4);
				double angleR2 = MyHelper.GetAngleR(position2, 150.0);
				double num4 = (int)((((RangeBase)knob4).Maximum - ((RangeBase)knob4).Minimum) * angleR2 / (Math.PI * 2.0));
				if (num4 > StartValue_2)
				{
					((RangeBase)knob4).Value = num4;
					EndValue_2 = ((RangeBase)knob4).Value;
					progressCircle.Value = 4 * (int)((RangeBase)knob4).Value + (int)((RangeBase)knob4).Value / 6;
				}
				else if (num4 == 0.0 && progressCircle.Value == 95)
				{
					EndValue_2 = ((RangeBase)knob4).Value + 0.1;
					((RangeBase)knob4).Value = 0.0;
					progressCircle.Value = 100;
				}
			}
			SaveModeList[SelectItem].Schedule2_Start = (int)StartValue_2;
			SaveModeList[SelectItem].Schedule2_End = (int)EndValue_2;
			string text = "";
			text = text + StartValue_2 + " - ";
			text = ((!(EndValue_2 > 23.0)) ? (text + EndValue_2) : (text + "0"));
			((ContentControl)Label_EnergySave_schedule2_time).Content = text;
			Console.WriteLine("_isPressed_3=" + _isPressed_3 + ", _isPressed_4" + _isPressed_4 + ", knob3.Value=" + ((RangeBase)knob3).Value + ", knob4.Value=" + ((RangeBase)knob4).Value + ", circle3.Value=" + progressCircle.Value + ", circle4.Value=" + progressCircle2.Value + ", nextProgressValue=" + num);
			UpdateEnergySaveUI();
			if (CheckScheduleOverlapOrNot())
			{
				((UIElement)Image_EnergySave_save).IsEnabled = false;
				BitmapImage source3 = new BitmapImage(new Uri("pack://application:,,,/Assets/btn_save_pressed.png", UriKind.RelativeOrAbsolute));
				Image_EnergySave_save.Source = (ImageSource)(object)source3;
				((UIElement)Label_EnergySave_save).IsEnabled = false;
				SolidColorBrush foreground = new SolidColorBrush(Color.FromArgb(byte.MaxValue, (byte)159, (byte)159, (byte)159));
				((Control)Label_EnergySave_save).Foreground = (Brush)(object)foreground;
				((UIElement)Label_EnergySave_Warning).Visibility = (Visibility)0;
			}
			else
			{
				((UIElement)Image_EnergySave_save).IsEnabled = true;
				BitmapImage source4 = new BitmapImage(new Uri("pack://application:,,,/Assets/btn_save_normal.png", UriKind.RelativeOrAbsolute));
				Image_EnergySave_save.Source = (ImageSource)(object)source4;
				((UIElement)Label_EnergySave_save).IsEnabled = true;
				SolidColorBrush foreground2 = new SolidColorBrush(Color.FromArgb(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue));
				((Control)Label_EnergySave_save).Foreground = (Brush)(object)foreground2;
				((UIElement)Label_EnergySave_Warning).Visibility = (Visibility)1;
			}
		}

		private void Ellipse_MouseLeftButtonDown_4(object sender, MouseButtonEventArgs e)
		{
			_isPressed_3 = false;
			_isPressed_4 = true;
		}

		private void Ellipse_MouseLeftButtonUp_4(object sender, MouseButtonEventArgs e)
		{
			_isPressed_3 = false;
			_isPressed_4 = false;
		}

		private void Ellipse_MouseMove_4(object sender, MouseEventArgs e)
		{
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			if (!_isPressed_4)
			{
				return;
			}
			if (_templateCanvas_4 == null)
			{
				object source = ((RoutedEventArgs)e).Source;
				_templateCanvas_4 = MyHelper.FindParent<Canvas>((FrameworkElement)((source is Ellipse) ? source : null));
				if (_templateCanvas_4 == null)
				{
					return;
				}
			}
			Point position = e.GetPosition((IInputElement)(object)_templateCanvas_4);
			double angleR = MyHelper.GetAngleR(position, 150.0);
			((RangeBase)knob4).Value = (((RangeBase)knob4).Maximum - ((RangeBase)knob4).Minimum) * angleR / (Math.PI * 2.0);
		}

		private void Ellipse_schedule2_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
		{
			if (SaveModeList[SelectItem].isSchedule2_Enable)
			{
				SaveModeList[SelectItem].isSchedule2_Enable = false;
				SetScheduleOpacity(2, 0.3);
			}
			else
			{
				SaveModeList[SelectItem].isSchedule2_Enable = true;
				SetScheduleOpacity(2, 1.0);
			}
			UpdateEnergySaveUI();
		}

		private void SetSchedule2FromList(int startTime, int endTime)
		{
			ControlTemplate template = ((Control)knob3).Template;
			ProgressCircle progressCircle = (ProgressCircle)((FrameworkTemplate)template).FindName("circle3", (FrameworkElement)(object)knob3);
			ProgressCircle progressCircle2 = (ProgressCircle)((FrameworkTemplate)template).FindName("circle4", (FrameworkElement)(object)knob3);
			((RangeBase)knob3).Value = startTime;
			((RangeBase)knob4).Value = endTime;
			progressCircle.Value = 4 * (int)((RangeBase)knob4).Value + (int)((RangeBase)knob4).Value / 6;
			progressCircle2.Value = 4 * (int)((RangeBase)knob3).Value + (int)((RangeBase)knob3).Value / 6;
			StartValue_2 = startTime;
			EndValue_2 = endTime;
			((ContentControl)Label_EnergySave_schedule2_time).Content = startTime + " - " + endTime;
		}

		private void Image_EnergySave_lock_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
		{
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Expected Obj, but got Unknown
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected Obj, but got Unknown
			BitmapImage val = null;
			if (isLock)
			{
				isLock = false;
				val = new BitmapImage(new Uri("pack://application:,,,/Assets/btn_unlock_normal.png", UriKind.RelativeOrAbsolute));
				Image_EnergySave_lock.Source = (ImageSource)(object)val;
				((ContentControl)Label_EnergySave_lock).Content = lang.TranslationLanguage("_LockToPreventChanges");
				((UIElement)grid_Disable_background).Visibility = (Visibility)1;
				((UIElement)Image_EnergySave_save).Visibility = (Visibility)0;
				((UIElement)Label_EnergySave_save).Visibility = (Visibility)0;
				return;
			}
			isLock = true;
			val = new BitmapImage(new Uri("pack://application:,,,/Assets/btn_lock_normal.png", UriKind.RelativeOrAbsolute));
			Image_EnergySave_lock.Source = (ImageSource)(object)val;
			((ContentControl)Label_EnergySave_lock).Content = lang.TranslationLanguage("_UnlockToModify");
			((UIElement)grid_Disable_background).Visibility = (Visibility)0;
			((UIElement)Image_EnergySave_save).Visibility = (Visibility)1;
			((UIElement)Label_EnergySave_save).Visibility = (Visibility)1;
			GetSaveModeCountFromIni();
			if (SaveModeCount > 0)
			{
				GetSaveModeListFromIni();
				GetEnergySaveStatus();
			}
			else
			{
				SaveModeList.Clear();
				AddNew2SaveModeList("Default");
				SelectItem = 0;
				isUtilityStart = false;
			}
			GetSelectProfile();
			SetSaveModeListBox();
			UpdateEnergySaveUI();
			setSaveModeSelect(SelectItem);
		}

		private void Image_EnergySave_lock_MouseEnter(object sender, MouseEventArgs e)
		{
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Expected Obj, but got Unknown
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Expected Obj, but got Unknown
			BitmapImage val = null;
			if (isLock)
			{
				val = new BitmapImage(new Uri("pack://application:,,,/Assets/btn_lock_hover.png", UriKind.RelativeOrAbsolute));
				Image_EnergySave_lock.Source = (ImageSource)(object)val;
			}
			else
			{
				val = new BitmapImage(new Uri("pack://application:,,,/Assets/btn_unlock_hover.png", UriKind.RelativeOrAbsolute));
				Image_EnergySave_lock.Source = (ImageSource)(object)val;
			}
		}

		private void Image_EnergySave_lock_MouseLeave(object sender, MouseEventArgs e)
		{
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Expected Obj, but got Unknown
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Expected Obj, but got Unknown
			BitmapImage val = null;
			if (isLock)
			{
				val = new BitmapImage(new Uri("pack://application:,,,/Assets/btn_lock_normal.png", UriKind.RelativeOrAbsolute));
				Image_EnergySave_lock.Source = (ImageSource)(object)val;
			}
			else
			{
				val = new BitmapImage(new Uri("pack://application:,,,/Assets/btn_unlock_normal.png", UriKind.RelativeOrAbsolute));
				Image_EnergySave_lock.Source = (ImageSource)(object)val;
			}
		}

		private void Image_EnergySave_Everyday_Check_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Expected Obj, but got Unknown
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Expected Obj, but got Unknown
			isEveryday = true;
			BitmapImage val = null;
			val = new BitmapImage(new Uri("pack://application:,,,/Assets/btn_checkbox_enable.png", UriKind.RelativeOrAbsolute));
			Image_EnergySave_Everyday_Check.Source = (ImageSource)(object)val;
			val = new BitmapImage(new Uri("pack://application:,,,/Assets/btn_checkbox_disable.png", UriKind.RelativeOrAbsolute));
			Image_EnergySave_Week_Check.Source = (ImageSource)(object)val;
			SaveModeList[SelectItem].isEveryday = isEveryday;
			UpdateEnergySaveUI();
		}

		private void Image_EnergySave_Week_Check_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Expected Obj, but got Unknown
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Expected Obj, but got Unknown
			isEveryday = false;
			BitmapImage val = null;
			val = new BitmapImage(new Uri("pack://application:,,,/Assets/btn_checkbox_disable.png", UriKind.RelativeOrAbsolute));
			Image_EnergySave_Everyday_Check.Source = (ImageSource)(object)val;
			val = new BitmapImage(new Uri("pack://application:,,,/Assets/btn_checkbox_enable.png", UriKind.RelativeOrAbsolute));
			Image_EnergySave_Week_Check.Source = (ImageSource)(object)val;
			SaveModeList[SelectItem].isEveryday = isEveryday;
			UpdateEnergySaveUI();
		}

		private void Label_EnergySave_Sunday_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Expected Obj, but got Unknown
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Expected Obj, but got Unknown
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Expected Obj, but got Unknown
			ImageBrush val = new ImageBrush();
			val.ImageSource = (ImageSource)new BitmapImage(new Uri("pack://application:,,,/Assets/btn_week_selected.png", UriKind.RelativeOrAbsolute));
			if (isSundayCheck)
			{
				isSundayCheck = false;
				((Control)Label_EnergySave_Sunday).Background = null;
				SolidColorBrush foreground = new SolidColorBrush(Color.FromArgb(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue));
				((Control)Label_EnergySave_Sunday).Foreground = (Brush)(object)foreground;
			}
			else
			{
				isSundayCheck = true;
				((Control)Label_EnergySave_Sunday).Background = (Brush)(object)val;
				SolidColorBrush foreground2 = new SolidColorBrush(Color.FromArgb(byte.MaxValue, (byte)0, (byte)0, (byte)0));
				((Control)Label_EnergySave_Sunday).Foreground = (Brush)(object)foreground2;
			}
			SaveModeList[SelectItem].isSunday = isSundayCheck;
			UpdateEnergySaveUI();
		}

		private void Label_EnergySave_Monday_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Expected Obj, but got Unknown
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Expected Obj, but got Unknown
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Expected Obj, but got Unknown
			ImageBrush val = new ImageBrush();
			val.ImageSource = (ImageSource)new BitmapImage(new Uri("pack://application:,,,/Assets/btn_week_selected.png", UriKind.RelativeOrAbsolute));
			if (isMondayCheck)
			{
				isMondayCheck = false;
				((Control)Label_EnergySave_Monday).Background = null;
				SolidColorBrush foreground = new SolidColorBrush(Color.FromArgb(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue));
				((Control)Label_EnergySave_Monday).Foreground = (Brush)(object)foreground;
			}
			else
			{
				isMondayCheck = true;
				((Control)Label_EnergySave_Monday).Background = (Brush)(object)val;
				SolidColorBrush foreground2 = new SolidColorBrush(Color.FromArgb(byte.MaxValue, (byte)0, (byte)0, (byte)0));
				((Control)Label_EnergySave_Monday).Foreground = (Brush)(object)foreground2;
			}
			SaveModeList[SelectItem].isMonday = isMondayCheck;
			UpdateEnergySaveUI();
		}

		private void Label_EnergySave_Tuesday_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Expected Obj, but got Unknown
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Expected Obj, but got Unknown
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Expected Obj, but got Unknown
			ImageBrush val = new ImageBrush();
			val.ImageSource = (ImageSource)new BitmapImage(new Uri("pack://application:,,,/Assets/btn_week_selected.png", UriKind.RelativeOrAbsolute));
			if (isTuesdayCheck)
			{
				isTuesdayCheck = false;
				((Control)Label_EnergySave_Tuesday).Background = null;
				SolidColorBrush foreground = new SolidColorBrush(Color.FromArgb(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue));
				((Control)Label_EnergySave_Tuesday).Foreground = (Brush)(object)foreground;
			}
			else
			{
				isTuesdayCheck = true;
				((Control)Label_EnergySave_Tuesday).Background = (Brush)(object)val;
				SolidColorBrush foreground2 = new SolidColorBrush(Color.FromArgb(byte.MaxValue, (byte)0, (byte)0, (byte)0));
				((Control)Label_EnergySave_Tuesday).Foreground = (Brush)(object)foreground2;
			}
			SaveModeList[SelectItem].isTuesday = isTuesdayCheck;
			UpdateEnergySaveUI();
		}

		private void Label_EnergySave_Wednesday_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Expected Obj, but got Unknown
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Expected Obj, but got Unknown
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Expected Obj, but got Unknown
			ImageBrush val = new ImageBrush();
			val.ImageSource = (ImageSource)new BitmapImage(new Uri("pack://application:,,,/Assets/btn_week_selected.png", UriKind.RelativeOrAbsolute));
			if (isWednesdayCheck)
			{
				isWednesdayCheck = false;
				((Control)Label_EnergySave_Wednesday).Background = null;
				SolidColorBrush foreground = new SolidColorBrush(Color.FromArgb(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue));
				((Control)Label_EnergySave_Wednesday).Foreground = (Brush)(object)foreground;
			}
			else
			{
				isWednesdayCheck = true;
				((Control)Label_EnergySave_Wednesday).Background = (Brush)(object)val;
				SolidColorBrush foreground2 = new SolidColorBrush(Color.FromArgb(byte.MaxValue, (byte)0, (byte)0, (byte)0));
				((Control)Label_EnergySave_Wednesday).Foreground = (Brush)(object)foreground2;
			}
			SaveModeList[SelectItem].isWednesday = isWednesdayCheck;
			UpdateEnergySaveUI();
		}

		private void Label_EnergySave_Thursday_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Expected Obj, but got Unknown
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Expected Obj, but got Unknown
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Expected Obj, but got Unknown
			ImageBrush val = new ImageBrush();
			val.ImageSource = (ImageSource)new BitmapImage(new Uri("pack://application:,,,/Assets/btn_week_selected.png", UriKind.RelativeOrAbsolute));
			if (isThursdayCheck)
			{
				isThursdayCheck = false;
				((Control)Label_EnergySave_Thursday).Background = null;
				SolidColorBrush foreground = new SolidColorBrush(Color.FromArgb(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue));
				((Control)Label_EnergySave_Thursday).Foreground = (Brush)(object)foreground;
			}
			else
			{
				isThursdayCheck = true;
				((Control)Label_EnergySave_Thursday).Background = (Brush)(object)val;
				SolidColorBrush foreground2 = new SolidColorBrush(Color.FromArgb(byte.MaxValue, (byte)0, (byte)0, (byte)0));
				((Control)Label_EnergySave_Thursday).Foreground = (Brush)(object)foreground2;
			}
			SaveModeList[SelectItem].isThursday = isThursdayCheck;
			UpdateEnergySaveUI();
		}

		private void Label_EnergySave_Friday_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Expected Obj, but got Unknown
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Expected Obj, but got Unknown
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Expected Obj, but got Unknown
			ImageBrush val = new ImageBrush();
			val.ImageSource = (ImageSource)new BitmapImage(new Uri("pack://application:,,,/Assets/btn_week_selected.png", UriKind.RelativeOrAbsolute));
			if (isFridayCheck)
			{
				isFridayCheck = false;
				((Control)Label_EnergySave_Friday).Background = null;
				SolidColorBrush foreground = new SolidColorBrush(Color.FromArgb(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue));
				((Control)Label_EnergySave_Friday).Foreground = (Brush)(object)foreground;
			}
			else
			{
				isFridayCheck = true;
				((Control)Label_EnergySave_Friday).Background = (Brush)(object)val;
				SolidColorBrush foreground2 = new SolidColorBrush(Color.FromArgb(byte.MaxValue, (byte)0, (byte)0, (byte)0));
				((Control)Label_EnergySave_Friday).Foreground = (Brush)(object)foreground2;
			}
			SaveModeList[SelectItem].isFriday = isFridayCheck;
			UpdateEnergySaveUI();
		}

		private void Label_EnergySave_Saturday_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Expected Obj, but got Unknown
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Expected Obj, but got Unknown
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Expected Obj, but got Unknown
			ImageBrush val = new ImageBrush();
			val.ImageSource = (ImageSource)new BitmapImage(new Uri("pack://application:,,,/Assets/btn_week_selected.png", UriKind.RelativeOrAbsolute));
			if (isSaturdayCheck)
			{
				isSaturdayCheck = false;
				((Control)Label_EnergySave_Saturday).Background = null;
				SolidColorBrush foreground = new SolidColorBrush(Color.FromArgb(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue));
				((Control)Label_EnergySave_Saturday).Foreground = (Brush)(object)foreground;
			}
			else
			{
				isSaturdayCheck = true;
				((Control)Label_EnergySave_Saturday).Background = (Brush)(object)val;
				SolidColorBrush foreground2 = new SolidColorBrush(Color.FromArgb(byte.MaxValue, (byte)0, (byte)0, (byte)0));
				((Control)Label_EnergySave_Saturday).Foreground = (Brush)(object)foreground2;
			}
			SaveModeList[SelectItem].isSaturday = isSaturdayCheck;
			UpdateEnergySaveUI();
		}

		private void Image_EnergySave_auto_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Expected Obj, but got Unknown
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Expected Obj, but got Unknown
			isAuto = true;
			BitmapImage val = null;
			val = new BitmapImage(new Uri("pack://application:,,,/Assets/btn_checkbox_enable.png", UriKind.RelativeOrAbsolute));
			Image_EnergySave_auto.Source = (ImageSource)(object)val;
			val = new BitmapImage(new Uri("pack://application:,,,/Assets/btn_checkbox_disable.png", UriKind.RelativeOrAbsolute));
			Image_EnergySave_manually.Source = (ImageSource)(object)val;
			SaveModeList[SelectItem].isBatterySettingAuto = isAuto;
			UpdateEnergySaveUI();
		}

		private void Image_EnergySave_manually_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Expected Obj, but got Unknown
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Expected Obj, but got Unknown
			isAuto = false;
			BitmapImage val = null;
			val = new BitmapImage(new Uri("pack://application:,,,/Assets/btn_checkbox_disable.png", UriKind.RelativeOrAbsolute));
			Image_EnergySave_auto.Source = (ImageSource)(object)val;
			val = new BitmapImage(new Uri("pack://application:,,,/Assets/btn_checkbox_enable.png", UriKind.RelativeOrAbsolute));
			Image_EnergySave_manually.Source = (ImageSource)(object)val;
			SaveModeList[SelectItem].isBatterySettingAuto = isAuto;
			UpdateEnergySaveUI();
		}

		private void Image_EnergySave_save_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
		{
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Expected Obj, but got Unknown
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			if (CheckScheduleOverlapOrNot())
			{
				MessageBox.Show("Two Schedules should not be overlapped. At least an hour gap between two schedules.");
				return;
			}
			isUtilityStart = true;
			BitmapImage val = null;
			val = new BitmapImage(new Uri("pack://application:,,,/Assets/utility_on_normal.png", UriKind.RelativeOrAbsolute));
			Image_StartUtility.Source = (ImageSource)(object)val;
			EnableEnergySave(bEnable: false);
			cmd = GetAllCommandForWMI_118();
			SetEnergySaveInfo2EC(cmd);
			EnableEnergySave(bEnable: true);
			SetSaveModeList2Ini();
			SetSelectProfile();
			SetEnergySaveStatus();
			BatteryRefreshCommand(0, 1, 0);
			Thread.Sleep(500);
			BatteryRefreshCommand(1, 1, 0);
			MessageBox.Show("Save Completed");
		}

		private void Image_EnergySave_charge_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
		{
			isChargePressed = true;
		}

		private void Image_EnergySave_charge_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			isChargePressed = false;
		}

		private void Image_EnergySave_discharge_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
		{
			isDischargePressed = true;
		}

		private void Image_EnergySave_discharge_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			isDischargePressed = false;
		}

		private int GetSaveModeCount()
		{
			return ((CollectionView)((ItemsControl)ListBox_Save_Mode).Items).Count;
		}

		private ArrayList GetSaveModeList()
		{
			itemsList.Add("Home");
			itemsList.Add("Office A");
			itemsList.Add("Office B");
			itemsList.Add("Office C");
			return itemsList;
		}

		private void AddSaveModeItem(string content)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Expected Obj, but got Unknown
			ListBoxItem val = new ListBoxItem();
			((ContentControl)val).Content = content;
			((Control)val).FontSize = 20.0;
			SolidColorBrush foreground = new SolidColorBrush(Color.FromArgb(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue));
			((Control)val).Foreground = (Brush)(object)foreground;
			((FrameworkElement)val).Height = 68.0;
			((FrameworkElement)val).Width = 312.0;
			((FrameworkElement)val).HorizontalAlignment = (HorizontalAlignment)1;
			((Control)val).HorizontalContentAlignment = (HorizontalAlignment)1;
			((ItemsControl)ListBox_Save_Mode).Items.Add((object)val);
		}

		private void DeleteSaveModeItem()
		{
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			if (((CollectionView)((ItemsControl)ListBox_Save_Mode).Items).Count == 1)
			{
				MessageBox.Show("Last Save Mode");
				return;
			}
			SaveModeList.RemoveAt(SelectItem);
			((ItemsControl)ListBox_Save_Mode).Items.RemoveAt(((CollectionView)((ItemsControl)ListBox_Save_Mode).Items).IndexOf(((Selector)ListBox_Save_Mode).SelectedItem));
		}

		private void Image_EnergySave_delete_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
		{
			DeleteSaveModeItem();
		}

		private void ListBox_Save_Mode_SelectionChanged(object sender, SelectionChangedEventArgs e)
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Expected Obj, but got Unknown
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Expected Obj, but got Unknown
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Expected Obj, but got Unknown
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Expected Obj, but got Unknown
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Expected Obj, but got Unknown
			//IL_012e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0134: Expected Obj, but got Unknown
			int count = ((CollectionView)((ItemsControl)ListBox_Save_Mode).Items).Count;
			for (int i = 0; i < count; i++)
			{
				ListBoxItem val = (ListBoxItem)((ItemsControl)ListBox_Save_Mode).Items[i];
				if (val != null)
				{
					SolidColorBrush val2 = null;
					val2 = ((val != ((Selector)ListBox_Save_Mode).SelectedItem) ? new SolidColorBrush(Color.FromArgb(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue)) : new SolidColorBrush(Color.FromArgb(byte.MaxValue, (byte)0, byte.MaxValue, (byte)237)));
					((Control)val).Foreground = (Brush)(object)val2;
				}
			}
			ListBoxItem val3 = (ListBoxItem)((Selector)ListBox_Save_Mode).SelectedItem;
			if (val3 == null)
			{
				SelectItem = ((CollectionView)((ItemsControl)ListBox_Save_Mode).Items).Count - 1;
				setSaveModeSelect(SelectItem);
				val3 = (ListBoxItem)((Selector)ListBox_Save_Mode).SelectedItem;
				if (val3 == null)
				{
					SelectItem = 0;
					setSaveModeSelect(SelectItem);
					val3 = (ListBoxItem)((Selector)ListBox_Save_Mode).SelectedItem;
				}
			}
			else
			{
				SelectItem = ((CollectionView)((ItemsControl)ListBox_Save_Mode).Items).IndexOf(((Selector)ListBox_Save_Mode).SelectedItem);
			}
			UpdateEnergySaveUI();
		}

		private void setSaveModeSelect(int pos)
		{
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Expected Obj, but got Unknown
			int count = ((CollectionView)((ItemsControl)ListBox_Save_Mode).Items).Count;
			for (int i = 0; i < count; i++)
			{
				object obj = ((ItemsControl)ListBox_Save_Mode).Items[i];
				ListBoxItem val = (ListBoxItem)((obj is ListBoxItem) ? obj : null);
				if (val != null && i == pos)
				{
					val.IsSelected = true;
					SolidColorBrush foreground = new SolidColorBrush(Color.FromArgb(byte.MaxValue, (byte)0, byte.MaxValue, (byte)237));
					((Control)val).Foreground = (Brush)(object)foreground;
				}
			}
		}

		private void Image_EnergySave_add_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
		{
			string text = "Mode " + (((CollectionView)((ItemsControl)ListBox_Save_Mode).Items).Count + 1);
			AddNew2SaveModeList(text);
			AddSaveModeItem(text);
		}

		private void Image_EnergySave_rename_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
		{
			RenameItem = SelectItem;
			((UIElement)TextBox_Rename).Visibility = (Visibility)0;
			((UIElement)Btn_Rename).Visibility = (Visibility)0;
			((UIElement)Btn_Cancel).Visibility = (Visibility)0;
			((UIElement)grid_Disable_background).Visibility = (Visibility)0;
			((UIElement)Image_EnergySave_lock).IsEnabled = false;
			object obj = ((ItemsControl)ListBox_Save_Mode).Items[RenameItem];
			ListBoxItem val = (ListBoxItem)((obj is ListBoxItem) ? obj : null);
			TextBox_Rename.Text = ((ContentControl)val).Content.ToString();
		}

		private void Yes_Click(object sender, RoutedEventArgs e)
		{
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Expected Obj, but got Unknown
			((UIElement)TextBox_Rename).Visibility = (Visibility)1;
			((UIElement)Btn_Rename).Visibility = (Visibility)1;
			((UIElement)Btn_Cancel).Visibility = (Visibility)1;
			((UIElement)grid_Disable_background).Visibility = (Visibility)1;
			((UIElement)Image_EnergySave_lock).IsEnabled = true;
			string text = TextBox_Rename.Text;
			ListBoxItem val = (ListBoxItem)((Selector)ListBox_Save_Mode).SelectedItem;
			((ContentControl)val).Content = text;
			SaveModeList[SelectItem].Name = text;
		}

		private void No_Click(object sender, RoutedEventArgs e)
		{
			((UIElement)TextBox_Rename).Visibility = (Visibility)1;
			((UIElement)Btn_Rename).Visibility = (Visibility)1;
			((UIElement)Btn_Cancel).Visibility = (Visibility)1;
			((UIElement)grid_Disable_background).Visibility = (Visibility)1;
			((UIElement)Image_EnergySave_lock).IsEnabled = true;
		}

		private void LockEnergySave()
		{
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Expected Obj, but got Unknown
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Expected Obj, but got Unknown
			BitmapImage val = null;
			if (isLock)
			{
				val = new BitmapImage(new Uri("pack://application:,,,/Assets/btn_lock_normal.png", UriKind.RelativeOrAbsolute));
				Image_EnergySave_lock.Source = (ImageSource)(object)val;
				((UIElement)grid_Disable_background).Visibility = (Visibility)0;
			}
			else
			{
				val = new BitmapImage(new Uri("pack://application:,,,/Assets/btn_unlock_normal.png", UriKind.RelativeOrAbsolute));
				Image_EnergySave_lock.Source = (ImageSource)(object)val;
				((UIElement)grid_Disable_background).Visibility = (Visibility)1;
			}
		}

		private void Init_INIFile()
		{
			ini = new IniFile("EnergySave.ini", "C:\\ComboKey");
		}

		private int GetSaveModeCountFromIni()
		{
			SaveModeCount = Convert.ToInt32(ini.Read("Count", "MainSetting"));
			return SaveModeCount;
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

		private void SetSelectProfile()
		{
			ini.Write("SelectProfile", SelectItem.ToString(), "MainSetting");
		}

		private void GetEnergySaveStatus()
		{
			isUtilityStart = Convert.ToBoolean(ini.Read("EnergySaveStart", "MainSetting"));
		}

		private void SetEnergySaveStatus()
		{
			ini.Write("EnergySaveStart", Convert.ToString(isUtilityStart), "MainSetting");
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

		private void SetSaveModeList2Ini()
		{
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

		private void AddNew2SaveModeList(string name)
		{
			EnergySaveInfo energySaveInfo = new EnergySaveInfo();
			energySaveInfo.Name = name;
			energySaveInfo.isSchedule1_Enable = true;
			energySaveInfo.isSchedule2_Enable = true;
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
			energySaveInfo.ChargeLimit = 100;
			energySaveInfo.DischargeLimit = 40;
			SaveModeList.Add(energySaveInfo);
		}

		public void SetWattLimit(int wattLimit)
		{
			Registry.SetValue("HKEY_CURRENT_USER\\Software\\ControlCenter3.0\\EnergySave", "WattLimit", wattLimit, RegistryValueKind.DWord);
		}

		public int GetWattLimit()
		{
			int num = Convert.ToInt16(Registry.GetValue("HKEY_CURRENT_USER\\Software\\ControlCenter3.0\\EnergySave", "WattLimit", 250));
			if (ClevoID == L140CU)
			{
				if (num > 100 || num < 50)
				{
					num = 100;
				}
			}
			else if (num > 250 || num < 50)
			{
				num = 250;
			}
			return num;
		}

		private void ZoomOut_Click(object sender, MouseButtonEventArgs e)
		{
			WattLimit += 50;
			if (ClevoID == L140CU)
			{
				if (WattLimit > 100)
				{
					WattLimit = 100;
				}
			}
			else if (WattLimit > 250)
			{
				WattLimit = 250;
			}
			((ChartNamedElementCollection<ChartArea>)(object)mainChart.ChartAreas)["ChartArea_ACDC"].AxisY.Maximum = WattLimit;
			SetWattLimit(WattLimit);
		}

		private void ZoomIn_Click(object sender, MouseButtonEventArgs e)
		{
			WattLimit -= 50;
			if (WattLimit < 50)
			{
				WattLimit = 50;
			}
			((ChartNamedElementCollection<ChartArea>)(object)mainChart.ChartAreas)["ChartArea_ACDC"].AxisY.Maximum = WattLimit;
			SetWattLimit(WattLimit);
		}

		private bool CheckScheduleOverlapOrNot()
		{
			bool result = false;
			int schedule1_Start = SaveModeList[SelectItem].Schedule1_Start;
			int num = SaveModeList[SelectItem].Schedule1_End + 1;
			int schedule2_Start = SaveModeList[SelectItem].Schedule2_Start;
			int num2 = SaveModeList[SelectItem].Schedule2_End + 1;
			if (SaveModeList[SelectItem].isSchedule1_Enable && SaveModeList[SelectItem].isSchedule2_Enable)
			{
				result = (schedule1_Start - num2 <= 0 || num - schedule2_Start <= 0) && ((schedule1_Start - num2 >= 0 || num - schedule2_Start >= 0) ? true : false);
			}
			return result;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
		public void InitializeComponent()
		{
			if (!_contentLoaded)
			{
				_contentLoaded = true;
				Uri uri = new Uri("/DesktopBridge_EnergySave;component/mainwindow.xaml", UriKind.Relative);
				Application.LoadComponent((object)this, uri);
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
		[EditorBrowsable(EditorBrowsableState.Never)]
		void IComponentConnector.Connect(int connectionId, object target)
		{
			//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0201: Expected Obj, but got Unknown
			//IL_020f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0219: Expected Obj, but got Unknown
			//IL_0221: Unknown result type (might be due to invalid IL or missing references)
			//IL_022b: Expected Obj, but got Unknown
			//IL_0232: Unknown result type (might be due to invalid IL or missing references)
			//IL_023c: Expected Obj, but got Unknown
			//IL_0249: Unknown result type (might be due to invalid IL or missing references)
			//IL_0253: Expected Obj, but got Unknown
			//IL_025b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0265: Expected Obj, but got Unknown
			//IL_0272: Unknown result type (might be due to invalid IL or missing references)
			//IL_027c: Expected Obj, but got Unknown
			//IL_028a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0294: Expected Obj, but got Unknown
			//IL_029c: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a6: Expected Obj, but got Unknown
			//IL_02b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_02bd: Expected Obj, but got Unknown
			//IL_02c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_02cf: Expected Obj, but got Unknown
			//IL_02dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e6: Expected Obj, but got Unknown
			//IL_02ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f8: Expected Obj, but got Unknown
			//IL_0305: Unknown result type (might be due to invalid IL or missing references)
			//IL_030f: Expected Obj, but got Unknown
			//IL_0317: Unknown result type (might be due to invalid IL or missing references)
			//IL_0321: Expected Obj, but got Unknown
			//IL_032e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0338: Expected Obj, but got Unknown
			//IL_0346: Unknown result type (might be due to invalid IL or missing references)
			//IL_0350: Expected Obj, but got Unknown
			//IL_035e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0368: Expected Obj, but got Unknown
			//IL_0376: Unknown result type (might be due to invalid IL or missing references)
			//IL_0380: Expected Obj, but got Unknown
			//IL_0388: Unknown result type (might be due to invalid IL or missing references)
			//IL_0392: Expected Obj, but got Unknown
			//IL_039f: Unknown result type (might be due to invalid IL or missing references)
			//IL_03a9: Expected Obj, but got Unknown
			//IL_03b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_03c1: Expected Obj, but got Unknown
			//IL_03cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_03d9: Expected Obj, but got Unknown
			//IL_03e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_03f1: Expected Obj, but got Unknown
			//IL_03f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0403: Expected Obj, but got Unknown
			//IL_0410: Unknown result type (might be due to invalid IL or missing references)
			//IL_041a: Expected Obj, but got Unknown
			//IL_0428: Unknown result type (might be due to invalid IL or missing references)
			//IL_0432: Expected Obj, but got Unknown
			//IL_0440: Unknown result type (might be due to invalid IL or missing references)
			//IL_044a: Expected Obj, but got Unknown
			//IL_0458: Unknown result type (might be due to invalid IL or missing references)
			//IL_0462: Expected Obj, but got Unknown
			//IL_046a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0474: Expected Obj, but got Unknown
			//IL_0481: Unknown result type (might be due to invalid IL or missing references)
			//IL_048b: Expected Obj, but got Unknown
			//IL_0499: Unknown result type (might be due to invalid IL or missing references)
			//IL_04a3: Expected Obj, but got Unknown
			//IL_04b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_04bb: Expected Obj, but got Unknown
			//IL_04c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_04d3: Expected Obj, but got Unknown
			//IL_04db: Unknown result type (might be due to invalid IL or missing references)
			//IL_04e5: Expected Obj, but got Unknown
			//IL_04f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_04fc: Expected Obj, but got Unknown
			//IL_050a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0514: Expected Obj, but got Unknown
			//IL_0522: Unknown result type (might be due to invalid IL or missing references)
			//IL_052c: Expected Obj, but got Unknown
			//IL_053a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0544: Expected Obj, but got Unknown
			//IL_054c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0556: Expected Obj, but got Unknown
			//IL_0563: Unknown result type (might be due to invalid IL or missing references)
			//IL_056d: Expected Obj, but got Unknown
			//IL_057b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0585: Expected Obj, but got Unknown
			//IL_0593: Unknown result type (might be due to invalid IL or missing references)
			//IL_059d: Expected Obj, but got Unknown
			//IL_05ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_05b5: Expected Obj, but got Unknown
			//IL_05bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_05c7: Expected Obj, but got Unknown
			//IL_05d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_05de: Expected Obj, but got Unknown
			//IL_05ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_05f6: Expected Obj, but got Unknown
			//IL_0604: Unknown result type (might be due to invalid IL or missing references)
			//IL_060e: Expected Obj, but got Unknown
			//IL_061c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0626: Expected Obj, but got Unknown
			//IL_062e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0638: Expected Obj, but got Unknown
			//IL_0645: Unknown result type (might be due to invalid IL or missing references)
			//IL_064f: Expected Obj, but got Unknown
			//IL_065d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0667: Expected Obj, but got Unknown
			//IL_0675: Unknown result type (might be due to invalid IL or missing references)
			//IL_067f: Expected Obj, but got Unknown
			//IL_068d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0697: Expected Obj, but got Unknown
			//IL_069f: Unknown result type (might be due to invalid IL or missing references)
			//IL_06a9: Expected Obj, but got Unknown
			//IL_06b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_06c0: Expected Obj, but got Unknown
			//IL_06ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_06d8: Expected Obj, but got Unknown
			//IL_06e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_06f0: Expected Obj, but got Unknown
			//IL_06fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0708: Expected Obj, but got Unknown
			//IL_0710: Unknown result type (might be due to invalid IL or missing references)
			//IL_071a: Expected Obj, but got Unknown
			//IL_0727: Unknown result type (might be due to invalid IL or missing references)
			//IL_0731: Expected Obj, but got Unknown
			//IL_073f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0749: Expected Obj, but got Unknown
			//IL_0757: Unknown result type (might be due to invalid IL or missing references)
			//IL_0761: Expected Obj, but got Unknown
			//IL_076f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0779: Expected Obj, but got Unknown
			//IL_0781: Unknown result type (might be due to invalid IL or missing references)
			//IL_078b: Expected Obj, but got Unknown
			//IL_0798: Unknown result type (might be due to invalid IL or missing references)
			//IL_07a2: Expected Obj, but got Unknown
			//IL_07b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_07ba: Expected Obj, but got Unknown
			//IL_07c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_07d2: Expected Obj, but got Unknown
			//IL_07e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_07ea: Expected Obj, but got Unknown
			//IL_07f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_07fc: Expected Obj, but got Unknown
			//IL_0809: Unknown result type (might be due to invalid IL or missing references)
			//IL_0813: Expected Obj, but got Unknown
			//IL_0821: Unknown result type (might be due to invalid IL or missing references)
			//IL_082b: Expected Obj, but got Unknown
			//IL_0839: Unknown result type (might be due to invalid IL or missing references)
			//IL_0843: Expected Obj, but got Unknown
			//IL_0851: Unknown result type (might be due to invalid IL or missing references)
			//IL_085b: Expected Obj, but got Unknown
			//IL_0863: Unknown result type (might be due to invalid IL or missing references)
			//IL_086d: Expected Obj, but got Unknown
			//IL_087a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0884: Expected Obj, but got Unknown
			//IL_0892: Unknown result type (might be due to invalid IL or missing references)
			//IL_089c: Expected Obj, but got Unknown
			//IL_08aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_08b4: Expected Obj, but got Unknown
			//IL_08c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_08cc: Expected Obj, but got Unknown
			//IL_08d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_08de: Expected Obj, but got Unknown
			//IL_08e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_08ef: Expected Obj, but got Unknown
			//IL_08f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0900: Expected Obj, but got Unknown
			//IL_090d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0917: Expected Obj, but got Unknown
			//IL_091f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0929: Expected Obj, but got Unknown
			//IL_0936: Unknown result type (might be due to invalid IL or missing references)
			//IL_0940: Expected Obj, but got Unknown
			//IL_0948: Unknown result type (might be due to invalid IL or missing references)
			//IL_0952: Expected Obj, but got Unknown
			//IL_0959: Unknown result type (might be due to invalid IL or missing references)
			//IL_0963: Expected Obj, but got Unknown
			//IL_096a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0974: Expected Obj, but got Unknown
			//IL_097b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0985: Expected Obj, but got Unknown
			//IL_098c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0996: Expected Obj, but got Unknown
			//IL_099d: Unknown result type (might be due to invalid IL or missing references)
			//IL_09a7: Expected Obj, but got Unknown
			//IL_09ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_09b8: Expected Obj, but got Unknown
			//IL_09bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_09c9: Expected Obj, but got Unknown
			//IL_09d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_09da: Expected Obj, but got Unknown
			//IL_09e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_09eb: Expected Obj, but got Unknown
			//IL_09f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_09fc: Expected Obj, but got Unknown
			//IL_0a03: Unknown result type (might be due to invalid IL or missing references)
			//IL_0a0d: Expected Obj, but got Unknown
			//IL_0a1a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0a24: Expected Obj, but got Unknown
			//IL_0a2c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0a36: Expected Obj, but got Unknown
			//IL_0a43: Unknown result type (might be due to invalid IL or missing references)
			//IL_0a4d: Expected Obj, but got Unknown
			//IL_0a55: Unknown result type (might be due to invalid IL or missing references)
			//IL_0a5f: Expected Obj, but got Unknown
			//IL_0a66: Unknown result type (might be due to invalid IL or missing references)
			//IL_0a70: Expected Obj, but got Unknown
			//IL_0a77: Unknown result type (might be due to invalid IL or missing references)
			//IL_0a81: Expected Obj, but got Unknown
			//IL_0a88: Unknown result type (might be due to invalid IL or missing references)
			//IL_0a92: Expected Obj, but got Unknown
			//IL_0a9f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0aa9: Expected Obj, but got Unknown
			//IL_0ab7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0ac1: Expected Obj, but got Unknown
			//IL_0acf: Unknown result type (might be due to invalid IL or missing references)
			//IL_0ad9: Expected Obj, but got Unknown
			//IL_0ae1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0aeb: Expected Obj, but got Unknown
			//IL_0af2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0afc: Expected Obj, but got Unknown
			//IL_0b03: Unknown result type (might be due to invalid IL or missing references)
			//IL_0b0d: Expected Obj, but got Unknown
			//IL_0b1a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0b24: Expected Obj, but got Unknown
			//IL_0b2c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0b36: Expected Obj, but got Unknown
			//IL_0b43: Unknown result type (might be due to invalid IL or missing references)
			//IL_0b4d: Expected Obj, but got Unknown
			//IL_0b55: Unknown result type (might be due to invalid IL or missing references)
			//IL_0b5f: Expected Obj, but got Unknown
			//IL_0b66: Unknown result type (might be due to invalid IL or missing references)
			//IL_0b70: Expected Obj, but got Unknown
			//IL_0b77: Unknown result type (might be due to invalid IL or missing references)
			//IL_0b81: Expected Obj, but got Unknown
			//IL_0b8e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0b98: Expected Obj, but got Unknown
			//IL_0ba0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0baa: Expected Obj, but got Unknown
			//IL_0bb7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0bc1: Expected Obj, but got Unknown
			//IL_0bc9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0bd3: Expected Obj, but got Unknown
			//IL_0be0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0bea: Expected Obj, but got Unknown
			//IL_0bf2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0bfc: Expected Obj, but got Unknown
			//IL_0c09: Unknown result type (might be due to invalid IL or missing references)
			//IL_0c13: Expected Obj, but got Unknown
			//IL_0c1b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0c25: Expected Obj, but got Unknown
			//IL_0c32: Unknown result type (might be due to invalid IL or missing references)
			//IL_0c3c: Expected Obj, but got Unknown
			//IL_0c44: Unknown result type (might be due to invalid IL or missing references)
			//IL_0c4e: Expected Obj, but got Unknown
			//IL_0c5b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0c65: Expected Obj, but got Unknown
			//IL_0c6d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0c77: Expected Obj, but got Unknown
			//IL_0c84: Unknown result type (might be due to invalid IL or missing references)
			//IL_0c8e: Expected Obj, but got Unknown
			//IL_0c96: Unknown result type (might be due to invalid IL or missing references)
			//IL_0ca0: Expected Obj, but got Unknown
			//IL_0cad: Unknown result type (might be due to invalid IL or missing references)
			//IL_0cb7: Expected Obj, but got Unknown
			//IL_0cbf: Unknown result type (might be due to invalid IL or missing references)
			//IL_0cc9: Expected Obj, but got Unknown
			//IL_0cd0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0cda: Expected Obj, but got Unknown
			//IL_0ce1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0ceb: Expected Obj, but got Unknown
			//IL_0cf2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0cfc: Expected Obj, but got Unknown
			//IL_0d09: Unknown result type (might be due to invalid IL or missing references)
			//IL_0d13: Expected Obj, but got Unknown
			//IL_0d1b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0d25: Expected Obj, but got Unknown
			//IL_0d32: Unknown result type (might be due to invalid IL or missing references)
			//IL_0d3c: Expected Obj, but got Unknown
			//IL_0d44: Unknown result type (might be due to invalid IL or missing references)
			//IL_0d4e: Expected Obj, but got Unknown
			//IL_0d5b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0d65: Expected Obj, but got Unknown
			//IL_0d6d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0d77: Expected Obj, but got Unknown
			//IL_0d7e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0d88: Expected Obj, but got Unknown
			//IL_0d95: Unknown result type (might be due to invalid IL or missing references)
			//IL_0d9f: Expected Obj, but got Unknown
			//IL_0da7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0db1: Expected Obj, but got Unknown
			//IL_0db8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0dc2: Expected Obj, but got Unknown
			//IL_0dc9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0dd3: Expected Obj, but got Unknown
			//IL_0dda: Unknown result type (might be due to invalid IL or missing references)
			//IL_0de4: Expected Obj, but got Unknown
			//IL_0df1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0dfb: Expected Obj, but got Unknown
			//IL_0e03: Unknown result type (might be due to invalid IL or missing references)
			//IL_0e0d: Expected Obj, but got Unknown
			//IL_0e14: Unknown result type (might be due to invalid IL or missing references)
			//IL_0e1e: Expected Obj, but got Unknown
			//IL_0e2b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0e35: Expected Obj, but got Unknown
			//IL_0e3d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0e47: Expected Obj, but got Unknown
			//IL_0e4e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0e58: Expected Obj, but got Unknown
			//IL_0e5f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0e69: Expected Obj, but got Unknown
			//IL_0e70: Unknown result type (might be due to invalid IL or missing references)
			//IL_0e7a: Expected Obj, but got Unknown
			//IL_0e87: Unknown result type (might be due to invalid IL or missing references)
			//IL_0e91: Expected Obj, but got Unknown
			//IL_0e9f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0ea9: Expected Obj, but got Unknown
			//IL_0eb1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0ebb: Expected Obj, but got Unknown
			//IL_0ec8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0ed2: Expected Obj, but got Unknown
			//IL_0ee0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0eea: Expected Obj, but got Unknown
			//IL_0ef2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0efc: Expected Obj, but got Unknown
			//IL_0f03: Unknown result type (might be due to invalid IL or missing references)
			//IL_0f0d: Expected Obj, but got Unknown
			//IL_0f14: Unknown result type (might be due to invalid IL or missing references)
			//IL_0f1e: Expected Obj, but got Unknown
			//IL_0f25: Unknown result type (might be due to invalid IL or missing references)
			//IL_0f2f: Expected Obj, but got Unknown
			//IL_0f36: Unknown result type (might be due to invalid IL or missing references)
			//IL_0f40: Expected Obj, but got Unknown
			//IL_0f47: Unknown result type (might be due to invalid IL or missing references)
			//IL_0f51: Expected Obj, but got Unknown
			//IL_0f58: Unknown result type (might be due to invalid IL or missing references)
			//IL_0f62: Expected Obj, but got Unknown
			//IL_0f69: Unknown result type (might be due to invalid IL or missing references)
			//IL_0f73: Expected Obj, but got Unknown
			//IL_0f7a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0f84: Expected Obj, but got Unknown
			//IL_0f8b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0f95: Expected Obj, but got Unknown
			//IL_0f9c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0fa6: Expected Obj, but got Unknown
			//IL_0fad: Unknown result type (might be due to invalid IL or missing references)
			//IL_0fb7: Expected Obj, but got Unknown
			//IL_0fc4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0fce: Expected Obj, but got Unknown
			//IL_0fd6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0fe0: Expected Obj, but got Unknown
			//IL_0fe7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0ff1: Expected Obj, but got Unknown
			//IL_0ff8: Unknown result type (might be due to invalid IL or missing references)
			//IL_1002: Expected Obj, but got Unknown
			//IL_1009: Unknown result type (might be due to invalid IL or missing references)
			//IL_1013: Expected Obj, but got Unknown
			//IL_101a: Unknown result type (might be due to invalid IL or missing references)
			//IL_1024: Expected Obj, but got Unknown
			//IL_102b: Unknown result type (might be due to invalid IL or missing references)
			//IL_1035: Expected Obj, but got Unknown
			//IL_103c: Unknown result type (might be due to invalid IL or missing references)
			//IL_1046: Expected Obj, but got Unknown
			//IL_104d: Unknown result type (might be due to invalid IL or missing references)
			//IL_1057: Expected Obj, but got Unknown
			//IL_105e: Unknown result type (might be due to invalid IL or missing references)
			//IL_1068: Expected Obj, but got Unknown
			//IL_106f: Unknown result type (might be due to invalid IL or missing references)
			//IL_1079: Expected Obj, but got Unknown
			//IL_1086: Unknown result type (might be due to invalid IL or missing references)
			//IL_1090: Expected Obj, but got Unknown
			//IL_1095: Unknown result type (might be due to invalid IL or missing references)
			//IL_109f: Expected Obj, but got Unknown
			//IL_10a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_10ad: Expected Obj, but got Unknown
			//IL_10ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_10c4: Expected Obj, but got Unknown
			//IL_10c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_10d3: Expected Obj, but got Unknown
			//IL_10e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_10ea: Expected Obj, but got Unknown
			//IL_10ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_10f9: Expected Obj, but got Unknown
			//IL_10fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_1107: Expected Obj, but got Unknown
			switch (connectionId)
			{
			case 1:
				mainWindow = (MainWindow)target;
				((FrameworkElement)mainWindow).Loaded += Window_Loaded;
				((FrameworkElement)mainWindow).SizeChanged += mainWindow_SizeChanged;
				break;
			case 2:
				mainViewbox = (Viewbox)target;
				break;
			case 3:
				mainGrid = (Grid)target;
				((UIElement)mainGrid).MouseLeftButtonUp += Grid_MouseLeftButtonUp;
				break;
			case 4:
				Apps_main = (Canvas)target;
				((UIElement)Apps_main).MouseLeftButtonDown += Apps_main_MouseLeftButtonDown;
				((UIElement)Apps_main).MouseMove += Apps_main_MouseMove;
				break;
			case 5:
				btnClose = (Button)target;
				((ButtonBase)btnClose).Click += Button_Click_Close;
				break;
			case 6:
				btnWindow = (Button)target;
				((ButtonBase)btnWindow).Click += Button_Click_Window;
				break;
			case 7:
				btnMinimize = (Button)target;
				((ButtonBase)btnMinimize).Click += Button_Click_Minimize;
				break;
			case 8:
				Image_PowerPlan = (Image)target;
				((UIElement)Image_PowerPlan).MouseEnter += Image_PowerPlan_MouseEnter;
				((UIElement)Image_PowerPlan).MouseLeave += Image_PowerPlan_MouseLeave;
				((UIElement)Image_PowerPlan).MouseLeftButtonDown += Image_PowerPlan_MouseLeftButtonDown;
				((UIElement)Image_PowerPlan).MouseLeftButtonUp += Image_PowerPlan_MouseLeftButtonUp;
				break;
			case 9:
				Image_EnergySave = (Image)target;
				((UIElement)Image_EnergySave).MouseEnter += Image_EnergySave_MouseEnter;
				((UIElement)Image_EnergySave).MouseLeave += Image_EnergySave_MouseLeave;
				((UIElement)Image_EnergySave).MouseLeftButtonDown += Image_EnergySave_MouseLeftButtonDown;
				((UIElement)Image_EnergySave).MouseLeftButtonUp += Image_EnergySave_MouseLeftButtonUp;
				break;
			case 10:
				Image_StartUtility = (Image)target;
				((UIElement)Image_StartUtility).MouseEnter += Image_StartUtility_MouseEnter;
				((UIElement)Image_StartUtility).MouseLeave += Image_StartUtility_MouseLeave;
				((UIElement)Image_StartUtility).MouseLeftButtonDown += Image_StartUtility_MouseLeftButtonDown;
				((UIElement)Image_StartUtility).MouseLeftButtonUp += Image_StartUtility_MouseLeftButtonUp;
				break;
			case 11:
				Image_PowerPlan_icon = (Image)target;
				((UIElement)Image_PowerPlan_icon).MouseEnter += Image_PowerPlan_MouseEnter;
				((UIElement)Image_PowerPlan_icon).MouseLeave += Image_PowerPlan_MouseLeave;
				((UIElement)Image_PowerPlan_icon).MouseLeftButtonDown += Image_PowerPlan_MouseLeftButtonDown;
				((UIElement)Image_PowerPlan_icon).MouseLeftButtonUp += Image_PowerPlan_MouseLeftButtonUp;
				break;
			case 12:
				Image_EnergySave_icon = (Image)target;
				((UIElement)Image_EnergySave_icon).MouseEnter += Image_EnergySave_MouseEnter;
				((UIElement)Image_EnergySave_icon).MouseLeave += Image_EnergySave_MouseLeave;
				((UIElement)Image_EnergySave_icon).MouseLeftButtonDown += Image_EnergySave_MouseLeftButtonDown;
				((UIElement)Image_EnergySave_icon).MouseLeftButtonUp += Image_EnergySave_MouseLeftButtonUp;
				break;
			case 13:
				Image_PowerPlan_dotted_line = (Image)target;
				((UIElement)Image_PowerPlan_dotted_line).MouseEnter += Image_PowerPlan_MouseEnter;
				((UIElement)Image_PowerPlan_dotted_line).MouseLeave += Image_PowerPlan_MouseLeave;
				((UIElement)Image_PowerPlan_dotted_line).MouseLeftButtonDown += Image_PowerPlan_MouseLeftButtonDown;
				((UIElement)Image_PowerPlan_dotted_line).MouseLeftButtonUp += Image_PowerPlan_MouseLeftButtonUp;
				break;
			case 14:
				Image_EnergySave_dotted_line = (Image)target;
				((UIElement)Image_EnergySave_dotted_line).MouseEnter += Image_EnergySave_MouseEnter;
				((UIElement)Image_EnergySave_dotted_line).MouseLeave += Image_EnergySave_MouseLeave;
				((UIElement)Image_EnergySave_dotted_line).MouseLeftButtonDown += Image_EnergySave_MouseLeftButtonDown;
				((UIElement)Image_EnergySave_dotted_line).MouseLeftButtonUp += Image_EnergySave_MouseLeftButtonUp;
				break;
			case 15:
				Label_PowerPlan_Title = (Label)target;
				((UIElement)Label_PowerPlan_Title).MouseEnter += Image_PowerPlan_MouseEnter;
				((UIElement)Label_PowerPlan_Title).MouseLeave += Image_PowerPlan_MouseLeave;
				((UIElement)Label_PowerPlan_Title).MouseLeftButtonDown += Image_PowerPlan_MouseLeftButtonDown;
				((UIElement)Label_PowerPlan_Title).MouseLeftButtonUp += Image_PowerPlan_MouseLeftButtonUp;
				break;
			case 16:
				Label_EnergySave_Title = (Label)target;
				((UIElement)Label_EnergySave_Title).MouseEnter += Image_EnergySave_MouseEnter;
				((UIElement)Label_EnergySave_Title).MouseLeave += Image_EnergySave_MouseLeave;
				((UIElement)Label_EnergySave_Title).MouseLeftButtonDown += Image_EnergySave_MouseLeftButtonDown;
				((UIElement)Label_EnergySave_Title).MouseLeftButtonUp += Image_EnergySave_MouseLeftButtonUp;
				break;
			case 17:
				Label_PowerPlan_Summary = (Label)target;
				((UIElement)Label_PowerPlan_Summary).MouseEnter += Image_PowerPlan_MouseEnter;
				((UIElement)Label_PowerPlan_Summary).MouseLeave += Image_PowerPlan_MouseLeave;
				((UIElement)Label_PowerPlan_Summary).MouseLeftButtonDown += Image_PowerPlan_MouseLeftButtonDown;
				((UIElement)Label_PowerPlan_Summary).MouseLeftButtonUp += Image_PowerPlan_MouseLeftButtonUp;
				break;
			case 18:
				Label_EnergySave_Summary_left = (Label)target;
				((UIElement)Label_EnergySave_Summary_left).MouseEnter += Image_EnergySave_MouseEnter;
				((UIElement)Label_EnergySave_Summary_left).MouseLeave += Image_EnergySave_MouseLeave;
				((UIElement)Label_EnergySave_Summary_left).MouseLeftButtonDown += Image_EnergySave_MouseLeftButtonDown;
				((UIElement)Label_EnergySave_Summary_left).MouseLeftButtonUp += Image_EnergySave_MouseLeftButtonUp;
				break;
			case 19:
				Label_EnergySave_Summary_center = (Label)target;
				((UIElement)Label_EnergySave_Summary_center).MouseEnter += Image_EnergySave_MouseEnter;
				((UIElement)Label_EnergySave_Summary_center).MouseLeave += Image_EnergySave_MouseLeave;
				((UIElement)Label_EnergySave_Summary_center).MouseLeftButtonDown += Image_EnergySave_MouseLeftButtonDown;
				((UIElement)Label_EnergySave_Summary_center).MouseLeftButtonUp += Image_EnergySave_MouseLeftButtonUp;
				break;
			case 20:
				Label_EnergySave_Summary_right = (Label)target;
				((UIElement)Label_EnergySave_Summary_right).MouseEnter += Image_EnergySave_MouseEnter;
				((UIElement)Label_EnergySave_Summary_right).MouseLeave += Image_EnergySave_MouseLeave;
				((UIElement)Label_EnergySave_Summary_right).MouseLeftButtonDown += Image_EnergySave_MouseLeftButtonDown;
				((UIElement)Label_EnergySave_Summary_right).MouseLeftButtonUp += Image_EnergySave_MouseLeftButtonUp;
				break;
			case 21:
				Canvas_PowerPlan = (Canvas)target;
				break;
			case 22:
				Label_Legend = (Label)target;
				break;
			case 23:
				Image_Minute = (Image)target;
				((UIElement)Image_Minute).MouseLeftButtonDown += Image_Minute_MouseLeftButtonDown;
				break;
			case 24:
				Image_Second = (Image)target;
				((UIElement)Image_Second).MouseLeftButtonDown += Image_Second_MouseLeftButtonDown;
				break;
			case 25:
				Label_Minute = (Label)target;
				break;
			case 26:
				Label_Second = (Label)target;
				break;
			case 27:
				Label_Chart = (Label)target;
				break;
			case 28:
				Image_AC = (Image)target;
				break;
			case 29:
				Label_AC = (Label)target;
				break;
			case 30:
				Image_DC = (Image)target;
				break;
			case 31:
				Label_DC = (Label)target;
				break;
			case 32:
				Image_ConsumptionCurrentValue = (Image)target;
				break;
			case 33:
				Label_ConsumptionCurrentValue = (Label)target;
				break;
			case 34:
				mainFGrid = (WindowsFormsHost)target;
				break;
			case 35:
				mainChart = (Chart)target;
				break;
			case 36:
				ZoomIn = (Image)target;
				((UIElement)ZoomIn).MouseLeftButtonDown += ZoomIn_Click;
				break;
			case 37:
				ZoomOut = (Image)target;
				((UIElement)ZoomOut).MouseLeftButtonDown += ZoomOut_Click;
				break;
			case 38:
				Canvas_EnergySave = (Canvas)target;
				break;
			case 39:
				Image_bg_EnergySave = (Image)target;
				break;
			case 40:
				Label_EnergySave_Description = (TextBlock)target;
				break;
			case 41:
				Image_EnergySave_lock = (Image)target;
				((UIElement)Image_EnergySave_lock).MouseLeftButtonDown += Image_EnergySave_lock_MouseLeftButtonDown;
				((UIElement)Image_EnergySave_lock).MouseEnter += Image_EnergySave_lock_MouseEnter;
				((UIElement)Image_EnergySave_lock).MouseLeave += Image_EnergySave_lock_MouseLeave;
				break;
			case 42:
				Label_EnergySave_lock = (Label)target;
				break;
			case 43:
				Label_EnergySave_Discharge = (Label)target;
				break;
			case 44:
				Image_EnergySave_Everyday_Check = (Image)target;
				((UIElement)Image_EnergySave_Everyday_Check).MouseLeftButtonDown += Image_EnergySave_Everyday_Check_MouseLeftButtonDown;
				break;
			case 45:
				Image_EnergySave_Week_Check = (Image)target;
				((UIElement)Image_EnergySave_Week_Check).MouseLeftButtonDown += Image_EnergySave_Week_Check_MouseLeftButtonDown;
				break;
			case 46:
				Label_EnergySave_Everyday = (Label)target;
				break;
			case 47:
				Label_EnergySave_Week = (Label)target;
				break;
			case 48:
				Label_EnergySave_Sunday = (Label)target;
				((UIElement)Label_EnergySave_Sunday).MouseLeftButtonDown += Label_EnergySave_Sunday_MouseLeftButtonDown;
				break;
			case 49:
				Label_EnergySave_Monday = (Label)target;
				((UIElement)Label_EnergySave_Monday).MouseLeftButtonDown += Label_EnergySave_Monday_MouseLeftButtonDown;
				break;
			case 50:
				Label_EnergySave_Tuesday = (Label)target;
				((UIElement)Label_EnergySave_Tuesday).MouseLeftButtonDown += Label_EnergySave_Tuesday_MouseLeftButtonDown;
				break;
			case 51:
				Label_EnergySave_Wednesday = (Label)target;
				((UIElement)Label_EnergySave_Wednesday).MouseLeftButtonDown += Label_EnergySave_Wednesday_MouseLeftButtonDown;
				break;
			case 52:
				Label_EnergySave_Thursday = (Label)target;
				((UIElement)Label_EnergySave_Thursday).MouseLeftButtonDown += Label_EnergySave_Thursday_MouseLeftButtonDown;
				break;
			case 53:
				Label_EnergySave_Friday = (Label)target;
				((UIElement)Label_EnergySave_Friday).MouseLeftButtonDown += Label_EnergySave_Friday_MouseLeftButtonDown;
				break;
			case 54:
				Label_EnergySave_Saturday = (Label)target;
				((UIElement)Label_EnergySave_Saturday).MouseLeftButtonDown += Label_EnergySave_Saturday_MouseLeftButtonDown;
				break;
			case 55:
				Image_EnergySave_save = (Image)target;
				((UIElement)Image_EnergySave_save).MouseLeftButtonDown += Image_EnergySave_save_MouseLeftButtonDown;
				break;
			case 56:
				Label_EnergySave_save = (Label)target;
				break;
			case 57:
				Label_EnergySave_save_mode = (Label)target;
				break;
			case 58:
				Image_EnergySave_line_mode = (Image)target;
				break;
			case 59:
				Image_EnergySave_rename = (Image)target;
				((UIElement)Image_EnergySave_rename).MouseLeftButtonDown += Image_EnergySave_rename_MouseLeftButtonDown;
				break;
			case 60:
				Image_EnergySave_add = (Image)target;
				((UIElement)Image_EnergySave_add).MouseLeftButtonDown += Image_EnergySave_add_MouseLeftButtonDown;
				break;
			case 61:
				Image_EnergySave_delete = (Image)target;
				((UIElement)Image_EnergySave_delete).MouseLeftButtonDown += Image_EnergySave_delete_MouseLeftButtonDown;
				break;
			case 62:
				Label_EnergySave_Warning = (Label)target;
				break;
			case 63:
				ListBox_Save_Mode = (ListBox)target;
				((Selector)ListBox_Save_Mode).SelectionChanged += ListBox_Save_Mode_SelectionChanged;
				break;
			case 64:
				Image_EnergySave_battery_frame = (Image)target;
				break;
			case 65:
				Image_EnergySave_battery_cabacity = (Image)target;
				break;
			case 66:
				Label_EnergySave_battery_setting = (Label)target;
				break;
			case 67:
				Image_EnergySave_auto = (Image)target;
				((UIElement)Image_EnergySave_auto).MouseLeftButtonDown += Image_EnergySave_auto_MouseLeftButtonDown;
				break;
			case 68:
				Label_EnergySave_auto = (Label)target;
				break;
			case 69:
				Image_EnergySave_manually = (Image)target;
				((UIElement)Image_EnergySave_manually).MouseLeftButtonDown += Image_EnergySave_manually_MouseLeftButtonDown;
				break;
			case 70:
				Label_EnergySave_manually = (Label)target;
				break;
			case 71:
				Image_EnergySave_battery_power = (Image)target;
				break;
			case 72:
				Label_EnergySave_battery_power = (Label)target;
				break;
			case 73:
				Image_EnergySave_charge = (Image)target;
				((UIElement)Image_EnergySave_charge).MouseLeftButtonDown += Image_EnergySave_charge_MouseLeftButtonDown;
				((UIElement)Image_EnergySave_charge).MouseLeftButtonUp += Image_EnergySave_charge_MouseLeftButtonUp;
				break;
			case 74:
				Image_EnergySave_discharge = (Image)target;
				((UIElement)Image_EnergySave_discharge).MouseLeftButtonDown += Image_EnergySave_discharge_MouseLeftButtonDown;
				((UIElement)Image_EnergySave_discharge).MouseLeftButtonUp += Image_EnergySave_discharge_MouseLeftButtonUp;
				break;
			case 75:
				Label_EnergySave_charge = (Label)target;
				break;
			case 76:
				Label_EnergySave_discharge = (Label)target;
				break;
			case 77:
				knob = (Slider)target;
				break;
			case 82:
				knob2 = (Slider)target;
				break;
			case 86:
				Label_EnergySave_schedule_1_0 = (Label)target;
				break;
			case 87:
				Label_EnergySave_schedule_1_6 = (Label)target;
				break;
			case 88:
				Label_EnergySave_schedule_1_12 = (Label)target;
				break;
			case 89:
				Label_EnergySave_schedule_1_18 = (Label)target;
				break;
			case 90:
				Label_EnergySave_1 = (Label)target;
				break;
			case 91:
				Label_EnergySave_schedule1 = (Label)target;
				break;
			case 92:
				Label_EnergySave_schedule1_time = (Label)target;
				break;
			case 93:
				Ellipse_schedule1 = (Ellipse)target;
				((UIElement)Ellipse_schedule1).MouseLeftButtonDown += Ellipse_schedule1_MouseLeftButtonDown;
				break;
			case 94:
				knob3 = (Slider)target;
				break;
			case 99:
				knob4 = (Slider)target;
				break;
			case 103:
				Label_EnergySave_schedule_2_0 = (Label)target;
				break;
			case 104:
				Label_EnergySave_schedule_2_6 = (Label)target;
				break;
			case 105:
				Label_EnergySave_schedule_2_12 = (Label)target;
				break;
			case 106:
				Label_EnergySave_schedule_2_18 = (Label)target;
				break;
			case 107:
				Label_EnergySave_2 = (Label)target;
				break;
			case 108:
				Label_EnergySave_schedule2 = (Label)target;
				break;
			case 109:
				Label_EnergySave_schedule2_time = (Label)target;
				break;
			case 110:
				Ellipse_schedule2 = (Ellipse)target;
				((UIElement)Ellipse_schedule2).MouseLeftButtonDown += Ellipse_schedule2_MouseLeftButtonDown;
				break;
			case 111:
				grid_Disable_background = (Grid)target;
				break;
			case 112:
				Btn_Rename = (Button)target;
				((ButtonBase)Btn_Rename).Click += Yes_Click;
				break;
			case 113:
				Btn_Cancel = (Button)target;
				((ButtonBase)Btn_Cancel).Click += No_Click;
				break;
			case 114:
				TextBox_Rename = (TextBox)target;
				break;
			case 115:
				grid_Disable_background_schedule2 = (Grid)target;
				break;
			default:
				_contentLoaded = true;
				break;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
		[EditorBrowsable(EditorBrowsableState.Never)]
		void IStyleConnector.Connect(int connectionId, object target)
		{
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Expected Obj, but got Unknown
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Expected Obj, but got Unknown
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Expected Obj, but got Unknown
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Expected Obj, but got Unknown
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fd: Expected Obj, but got Unknown
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_010b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0115: Expected Obj, but got Unknown
			//IL_011c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0128: Unknown result type (might be due to invalid IL or missing references)
			//IL_0132: Expected Obj, but got Unknown
			//IL_0134: Unknown result type (might be due to invalid IL or missing references)
			//IL_0140: Unknown result type (might be due to invalid IL or missing references)
			//IL_014a: Expected Obj, but got Unknown
			//IL_0151: Unknown result type (might be due to invalid IL or missing references)
			//IL_015d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0167: Expected Obj, but got Unknown
			//IL_0169: Unknown result type (might be due to invalid IL or missing references)
			//IL_0175: Unknown result type (might be due to invalid IL or missing references)
			//IL_017f: Expected Obj, but got Unknown
			//IL_0186: Unknown result type (might be due to invalid IL or missing references)
			//IL_0192: Unknown result type (might be due to invalid IL or missing references)
			//IL_019c: Expected Obj, but got Unknown
			//IL_019e: Unknown result type (might be due to invalid IL or missing references)
			//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b4: Expected Obj, but got Unknown
			//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d1: Expected Obj, but got Unknown
			//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ee: Expected Obj, but got Unknown
			//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0201: Unknown result type (might be due to invalid IL or missing references)
			//IL_020b: Expected Obj, but got Unknown
			//IL_020d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0219: Unknown result type (might be due to invalid IL or missing references)
			//IL_0223: Expected Obj, but got Unknown
			//IL_022a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0236: Unknown result type (might be due to invalid IL or missing references)
			//IL_0240: Expected Obj, but got Unknown
			//IL_0242: Unknown result type (might be due to invalid IL or missing references)
			//IL_024e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0258: Expected Obj, but got Unknown
			//IL_025f: Unknown result type (might be due to invalid IL or missing references)
			//IL_026b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0275: Expected Obj, but got Unknown
			//IL_0277: Unknown result type (might be due to invalid IL or missing references)
			//IL_0283: Unknown result type (might be due to invalid IL or missing references)
			//IL_028d: Expected Obj, but got Unknown
			//IL_0291: Unknown result type (might be due to invalid IL or missing references)
			//IL_029d: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a7: Expected Obj, but got Unknown
			//IL_02a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_02bf: Expected Obj, but got Unknown
			//IL_02c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_02cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d9: Expected Obj, but got Unknown
			//IL_02db: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f1: Expected Obj, but got Unknown
			switch (connectionId)
			{
			case 78:
				((UIElement)(Canvas)target).MouseLeftButtonUp += Grid_MouseLeftButtonUp;
				break;
			case 79:
				((UIElement)(Ellipse)target).MouseMove += Ellipse_MouseMove;
				break;
			case 80:
				((UIElement)(Ellipse)target).MouseLeftButtonDown += Ellipse_MouseLeftButtonDown;
				((UIElement)(Ellipse)target).MouseLeftButtonUp += Ellipse_MouseLeftButtonUp;
				break;
			case 81:
				((UIElement)(TextBlock)target).MouseLeftButtonDown += Ellipse_MouseLeftButtonDown;
				((UIElement)(TextBlock)target).MouseLeftButtonUp += Ellipse_MouseLeftButtonUp;
				break;
			case 83:
				((UIElement)(Ellipse)target).MouseLeftButtonUp += Ellipse_MouseLeftButtonUp_2;
				((UIElement)(Ellipse)target).MouseMove += Ellipse_MouseMove_2;
				break;
			case 84:
				((UIElement)(Ellipse)target).MouseLeftButtonDown += Ellipse_MouseLeftButtonDown_2;
				((UIElement)(Ellipse)target).MouseLeftButtonUp += Ellipse_MouseLeftButtonUp_2;
				break;
			case 85:
				((UIElement)(TextBlock)target).MouseLeftButtonDown += Ellipse_MouseLeftButtonDown_2;
				((UIElement)(TextBlock)target).MouseLeftButtonUp += Ellipse_MouseLeftButtonUp_2;
				break;
			case 95:
				((UIElement)(Canvas)target).MouseLeftButtonUp += Grid_MouseLeftButtonUp;
				break;
			case 96:
				((UIElement)(Ellipse)target).MouseMove += Ellipse_MouseMove_3;
				break;
			case 97:
				((UIElement)(Ellipse)target).MouseLeftButtonDown += Ellipse_MouseLeftButtonDown_3;
				((UIElement)(Ellipse)target).MouseLeftButtonUp += Ellipse_MouseLeftButtonUp_3;
				break;
			case 98:
				((UIElement)(TextBlock)target).MouseLeftButtonDown += Ellipse_MouseLeftButtonDown_3;
				((UIElement)(TextBlock)target).MouseLeftButtonUp += Ellipse_MouseLeftButtonUp_3;
				break;
			case 100:
				((UIElement)(Ellipse)target).MouseLeftButtonUp += Ellipse_MouseLeftButtonUp_4;
				((UIElement)(Ellipse)target).MouseMove += Ellipse_MouseMove_4;
				break;
			case 101:
				((UIElement)(Ellipse)target).MouseLeftButtonDown += Ellipse_MouseLeftButtonDown_4;
				((UIElement)(Ellipse)target).MouseLeftButtonUp += Ellipse_MouseLeftButtonUp_4;
				break;
			case 102:
				((UIElement)(TextBlock)target).MouseLeftButtonDown += Ellipse_MouseLeftButtonDown_4;
				((UIElement)(TextBlock)target).MouseLeftButtonUp += Ellipse_MouseLeftButtonUp_4;
				break;
			case 82:
			case 86:
			case 87:
			case 88:
			case 89:
			case 90:
			case 91:
			case 92:
			case 93:
			case 94:
			case 99:
				break;
			}
		}
	}
	public class ValueAngleConverter : IMultiValueConverter
	{
		public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
		{
			double value = (double)values[0];
			double minimum = (double)values[1];
			double maximum = (double)values[2];
			return MyHelper.GetAngle(value, maximum, minimum);
		}

		public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
		{
			throw new NotImplementedException();
		}
	}
	public class ValueTextConverter : IValueConverter
	{
		public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
		{
			double num = (double)value;
			return ((int)num).ToString();
		}

		public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
		{
			throw new NotImplementedException();
		}
	}
	public static class MyHelper
	{
		public static T FindParent<T>(FrameworkElement current) where T : FrameworkElement
		{
			do
			{
				DependencyObject parent = VisualTreeHelper.GetParent((DependencyObject)(object)current);
				current = (FrameworkElement)(object)((parent is FrameworkElement) ? parent : null);
				if (current is T result)
				{
					return result;
				}
			}
			while (current != null);
			return default;
		}

		public static double GetAngle(double value, double maximum, double minimum)
		{
			double num = value / (maximum - minimum) * 360.0;
			if (num == 360.0)
			{
				num = 359.999;
			}
			return num;
		}

		public static double GetAngleR(Point pos, double radius)
		{
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			Point val = new Point(radius, radius);
			double num = val.X - pos.X;
			double num2 = val.Y - pos.Y;
			double num3 = Math.Sqrt(num * num + num2 * num2);
			double num4 = Math.Acos((val.Y - pos.Y) / num3);
			Console.WriteLine("r:{0},y:{1},angle:{2}.", num3, pos.Y, num4);
			if (pos.X < radius)
			{
				num4 = Math.PI * 2.0 - num4;
			}
			if (double.IsNaN(num4))
			{
				return 0.0;
			}
			return num4;
		}
	}
	public class StringToBoolConverter : IValueConverter
	{
		public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
		{
			bool flag = false;
			if (!string.IsNullOrEmpty(value.ToString()))
			{
				flag = value.ToString().ToUpper() == "TRUE";
			}
			return flag;
		}

		public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
		{
			throw new NotImplementedException();
		}
	}
	public class PowerPlanInfo
	{
		public string FriendlyName;

		public Guid SchemeGuid;

		public object Tag;

		public bool Set()
		{
			return PowerSchemeHelper.SetPowerScheme(SchemeGuid);
		}
	}
	internal class PowerSchemeHelper
	{
		private class PowrProfHelper
		{
			[Flags]
			private enum POWER_DATA_ACCESSOR
			{
				ACCESS_AC_POWER_SETTING_INDEX = 0,
				ACCESS_DC_POWER_SETTING_INDEX = 1,
				ACCESS_SCHEME = 0x10,
				ACCESS_ACTIVE_SCHEME = 0x13,
				ACCESS_CREATE_SCHEME = 0x14
			}

			private const uint ERROR_SUCCESS = 0u;

			private const uint ERROR_MORE_DATA = 234u;

			private const uint ERROR_NO_MORE_ITEMS = 259u;

			private const uint ERROR_FILE_NOT_FOUND = 2u;

			[DllImport("PowrProf.dll", CharSet = CharSet.Auto, SetLastError = true)]
			[return: MarshalAs(UnmanagedType.U4)]
			private static extern uint PowerEnumerate(IntPtr RootPowerKey, IntPtr SchemeGuid, IntPtr SubGroupOfPowerSettingsGuid, POWER_DATA_ACCESSOR AccessFlags, uint Index, IntPtr Buffer, ref uint BufferSize);

			[DllImport("PowrProf.dll", CharSet = CharSet.Auto, SetLastError = true)]
			[return: MarshalAs(UnmanagedType.U4)]
			private static extern uint PowerReadFriendlyName(IntPtr RootPowerKey, ref Guid SchemeGuid, IntPtr SubGroupOfPowerSettingsGuid, IntPtr PowerSettingGuid, IntPtr Buffer, ref uint BufferSize);

			[DllImport("PowrProf.dll", CharSet = CharSet.Auto, SetLastError = true)]
			[return: MarshalAs(UnmanagedType.U4)]
			private static extern uint PowerSetActiveScheme(IntPtr UserRootPowerKey, ref Guid SchemeGuid);

			[DllImport("PowrProf.dll", CharSet = CharSet.Auto, SetLastError = true)]
			[return: MarshalAs(UnmanagedType.U4)]
			private static extern uint PowerGetActiveScheme(IntPtr UserRootPowerKey, ref IntPtr ActivePolicyGuid);

			public static Guid GetPowerSchemeGuid(uint index)
			{
				uint BufferSize = 16u;
				uint num = 0u;
				Guid result = Guid.Empty;
				IntPtr intPtr = (intPtr = Marshal.AllocHGlobal((int)BufferSize));
				num = PowerEnumerate(IntPtr.Zero, IntPtr.Zero, IntPtr.Zero, POWER_DATA_ACCESSOR.ACCESS_SCHEME, index, intPtr, ref BufferSize);
				if (num == 234)
				{
					Marshal.FreeHGlobal(intPtr);
					intPtr = Marshal.AllocHGlobal((int)BufferSize);
					num = PowerEnumerate(IntPtr.Zero, IntPtr.Zero, IntPtr.Zero, POWER_DATA_ACCESSOR.ACCESS_SCHEME, index, intPtr, ref BufferSize);
				}
				switch (num)
				{
				case 0u:
					result = (Guid)Marshal.PtrToStructure(intPtr, typeof(Guid));
					break;
				default:
					throw new Win32Exception(Marshal.GetLastWin32Error());
				case 259u:
					break;
				}
				Marshal.FreeHGlobal(intPtr);
				return result;
			}

			public static string GetPowerSchemeFriendlyName(Guid schemeGuid)
			{
				uint BufferSize = 255u;
				uint num = 0u;
				string text = null;
				IntPtr intPtr = (intPtr = Marshal.AllocHGlobal((int)BufferSize));
				num = PowerReadFriendlyName(IntPtr.Zero, ref schemeGuid, IntPtr.Zero, IntPtr.Zero, intPtr, ref BufferSize);
				if (num == 234)
				{
					Marshal.FreeHGlobal(intPtr);
					intPtr = Marshal.AllocHGlobal((int)BufferSize);
					num = PowerReadFriendlyName(IntPtr.Zero, ref schemeGuid, IntPtr.Zero, IntPtr.Zero, intPtr, ref BufferSize);
				}
				text = num switch
				{
					0u => Marshal.PtrToStringUni(intPtr), 
					2u => null, 
					_ => throw new Win32Exception(Marshal.GetLastWin32Error()), 
				};
				Marshal.FreeHGlobal(intPtr);
				return text;
			}

			public static bool SetPowerScheme(Guid schemeGuid)
			{
				if (PowerSetActiveScheme(IntPtr.Zero, ref schemeGuid) == 0)
				{
					return true;
				}
				return false;
			}

			public static Guid GetPowerActiveScheme()
			{
				IntPtr ActivePolicyGuid = Marshal.AllocHGlobal(16);
				Guid result = Guid.Empty;
				if (PowerGetActiveScheme(IntPtr.Zero, ref ActivePolicyGuid) == 0)
				{
					result = (Guid)Marshal.PtrToStructure(ActivePolicyGuid, typeof(Guid));
				}
				Marshal.FreeHGlobal(ActivePolicyGuid);
				return result;
			}
		}

		public static bool SetPowerScheme(Guid schemeGuid)
		{
			Guid powerActiveScheme = PowrProfHelper.GetPowerActiveScheme();
			if (powerActiveScheme == schemeGuid)
			{
				return true;
			}
			PowrProfHelper.SetPowerScheme(schemeGuid);
			powerActiveScheme = PowrProfHelper.GetPowerActiveScheme();
			return powerActiveScheme == schemeGuid;
		}

		public static Dictionary<Guid, PowerPlanInfo> GetAllPowerSchemas()
		{
			uint num = 0u;
			Dictionary<Guid, PowerPlanInfo> dictionary = new Dictionary<Guid, PowerPlanInfo>(3);
			Guid powerSchemeGuid;
			do
			{
				powerSchemeGuid = PowrProfHelper.GetPowerSchemeGuid(num);
				if (powerSchemeGuid != Guid.Empty)
				{
					string powerSchemeFriendlyName = PowrProfHelper.GetPowerSchemeFriendlyName(powerSchemeGuid);
					dictionary.Add(powerSchemeGuid, new PowerPlanInfo
					{
						SchemeGuid = powerSchemeGuid,
						FriendlyName = powerSchemeFriendlyName
					});
				}
				num++;
			}
			while (powerSchemeGuid != Guid.Empty);
			return dictionary;
		}

		public static Guid GetPowerActiveScheme()
		{
			return PowrProfHelper.GetPowerActiveScheme();
		}
	}
	public class ProgressCircle : UserControl, IComponentConnector
	{
		public static readonly DependencyProperty IndicatorBrushProperty = DependencyProperty.Register("IndicatorBrush", typeof(Brush), typeof(ProgressCircle));

		public static readonly DependencyProperty BackgroundBrushProperty = DependencyProperty.Register("BackgroundBrush", typeof(Brush), typeof(ProgressCircle));

		public static readonly DependencyProperty ProgressBorderBrushProperty = DependencyProperty.Register("ProgressBorderBrush", typeof(Brush), typeof(ProgressCircle));

		public static readonly DependencyProperty ValueProperty = DependencyProperty.Register("Value", typeof(int), typeof(ProgressCircle));

		internal ProgressCircle _this;

		internal Ellipse Background;

		internal Arc Indicator;

		internal Path Border;

		private bool _contentLoaded;

		public Brush IndicatorBrush
		{
			get
			{
				//IL_000c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0012: Expected Obj, but got Unknown
				return (Brush)((DependencyObject)this).GetValue(IndicatorBrushProperty);
			}
			set
			{
				((DependencyObject)this).SetValue(IndicatorBrushProperty, (object)value);
			}
		}

		public Brush BackgroundBrush
		{
			get
			{
				//IL_000c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0012: Expected Obj, but got Unknown
				return (Brush)((DependencyObject)this).GetValue(BackgroundBrushProperty);
			}
			set
			{
				((DependencyObject)this).SetValue(BackgroundBrushProperty, (object)value);
			}
		}

		public Brush ProgressBorderBrush
		{
			get
			{
				//IL_000c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0012: Expected Obj, but got Unknown
				return (Brush)((DependencyObject)this).GetValue(ProgressBorderBrushProperty);
			}
			set
			{
				((DependencyObject)this).SetValue(ProgressBorderBrushProperty, (object)value);
			}
		}

		public int Value
		{
			get
			{
				return (int)((DependencyObject)this).GetValue(ValueProperty);
			}
			set
			{
				((DependencyObject)this).SetValue(ValueProperty, (object)value);
			}
		}

		public ProgressCircle()
		{
			InitializeComponent();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
		public void InitializeComponent()
		{
			if (!_contentLoaded)
			{
				_contentLoaded = true;
				Uri uri = new Uri("/DesktopBridge_EnergySave;component/progresscircle.xaml", UriKind.Relative);
				Application.LoadComponent((object)this, uri);
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
		[EditorBrowsable(EditorBrowsableState.Never)]
		void IComponentConnector.Connect(int connectionId, object target)
		{
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Expected Obj, but got Unknown
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Expected Obj, but got Unknown
			switch (connectionId)
			{
			case 1:
				_this = (ProgressCircle)target;
				break;
			case 2:
				Background = (Ellipse)target;
				break;
			case 3:
				Indicator = (Arc)target;
				break;
			case 4:
				Border = (Path)target;
				break;
			default:
				_contentLoaded = true;
				break;
			}
		}
	}
	[ValueConversion(typeof(int), typeof(double))]
	public class ValueToAngleConverter : IValueConverter
	{
		public object Convert(object value, Type t, object parameter, CultureInfo culture)
		{
			return (double)(int)value * 0.01 * 360.0;
		}

		public object ConvertBack(object value, Type t, object parameter, CultureInfo culture)
		{
			return (double)value / 360.0 * 100.0;
		}
	}
}
namespace DesktopBridge_EnergySave.Properties
{
	[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "4.0.0.0")]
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
					ResourceManager resourceManager = new ResourceManager("DesktopBridge_EnergySave.Properties.Resources", typeof(Resources).Assembly);
					resourceMan = resourceManager;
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
