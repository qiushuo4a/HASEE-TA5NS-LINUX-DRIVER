using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Configuration;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Management;
using System.Reflection;
using System.Resources;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using System.Security;
using System.Security.Permissions;
using System.Text;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Resources;
using System.Windows.Shapes;
using System.Windows.Threading;
using System.Xml;
using Clevo;
using Microsoft.Win32;
using Windows.System;

[assembly: CompilationRelaxations(8)]
[assembly: RuntimeCompatibility(WrapNonExceptionThrows = true)]
[assembly: Debuggable(DebuggableAttribute.DebuggingModes.Default | DebuggableAttribute.DebuggingModes.DisableOptimizations | DebuggableAttribute.DebuggingModes.IgnoreSymbolStoreSequencePoints | DebuggableAttribute.DebuggingModes.EnableEditAndContinue)]
[assembly: AssemblyTitle("ControlCenter30")]
[assembly: AssemblyDescription("")]
[assembly: AssemblyConfiguration("")]
[assembly: AssemblyCompany("")]
[assembly: AssemblyProduct("ControlCenter30")]
[assembly: AssemblyCopyright("Copyright ©  2018")]
[assembly: AssemblyTrademark("")]
[assembly: ComVisible(false)]
[assembly: ThemeInfo(/*Could not decode attribute arguments.*/)]
[assembly: AssemblyFileVersion("3.54.4.0")]
[assembly: AssemblyAssociatedContentFile("getproductdll.dll")]
[assembly: AssemblyAssociatedContentFile("mtlanguage.ini")]
[assembly: AssemblyAssociatedContentFile("insydedchu.dll")]
[assembly: AssemblyAssociatedContentFile("appdescription.xml")]
[assembly: TargetFramework(".NETFramework,Version=v4.6.1", FrameworkDisplayName = ".NET Framework 4.6.1")]
[assembly: SecurityPermission(SecurityAction.RequestMinimum, SkipVerification = true)]
[assembly: AssemblyVersion("3.54.4.0")]
[module: UnverifiableCode]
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

		public enum Customer
		{
			Standard,
			Tronic5,
			MCJ,
			Seager,
			Gigabyte,
			EPSON,
			Santech,
			POSITIVO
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
			NR40BU = 33320,
			L140CU = 5121,
			NS50MU = 20897,
			NS50MU_2 = 20898,
			NH5xDP = 20723,
			NH70Ex_Y = 28914,
			NH70Ex_Y_2 = 28916,
			NH50Ex_Y = 20722,
			NH50Ex_Y_2 = 20725
		}
	}
}
namespace ControlCenter30
{
	public class AppInfo
	{
		public int AppInfoIndex { get; set; }

		public string AppIconPath { get; set; }

		public string AppDescription { get; set; }

		public string AppLabel { get; set; }

		public string AppURI { get; set; }

		public string WindowName { get; set; }
	}
	internal class CustomSkinColor
	{
		private static byte custom_Red;

		private static byte custom_Green;

		private static byte custom_Blue;

		public static void SetCustomSkinColor(byte r, byte g, byte b)
		{
			custom_Red = r;
			custom_Green = g;
			custom_Blue = b;
		}

		public static WriteableBitmap SetImageName(string image_name)
		{
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Expected Obj, but got Unknown
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Expected Obj, but got Unknown
			string uriString = "pack://application:,,,/Image/" + image_name;
			Stream stream = Application.GetResourceStream(new Uri(uriString)).Stream;
			BitmapImage val = new BitmapImage();
			val.BeginInit();
			val.StreamSource = stream;
			val.EndInit();
			WriteableBitmap val2 = new WriteableBitmap((BitmapSource)(object)val);
			RemoveBlue(val2);
			return val2;
		}

		private unsafe static void RemoveBlue(WriteableBitmap writeableBitmap)
		{
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			writeableBitmap.Lock();
			int num = ((BitmapSource)writeableBitmap).PixelWidth * ((BitmapSource)writeableBitmap).PixelHeight;
			PixelFormat format = ((BitmapSource)writeableBitmap).Format;
			int num2 = num * format.BitsPerPixel / 8;
			byte* ptr = (byte*)(void*)writeableBitmap.BackBuffer;
			for (int i = 0; i + 4 < num2; i += 4)
			{
				byte b = ptr[i];
				byte b2 = ptr[i + 1];
				byte b3 = ptr[i + 2];
				byte b4 = ptr[i + 3];
				b3 = custom_Red;
				b2 = custom_Green;
				b = custom_Blue;
				ptr[i] = b;
				ptr[i + 1] = b2;
				ptr[i + 2] = b3;
				ptr[i + 3] = b4;
			}
			writeableBitmap.AddDirtyRect(new Int32Rect(0, 0, ((BitmapSource)writeableBitmap).PixelWidth, ((BitmapSource)writeableBitmap).PixelHeight));
			writeableBitmap.Unlock();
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
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			int page = 1;
			int offset = 2;
			int length = 1;
			try
			{
				byte[] array = DCHU.ReadAppSettings(page, offset, length);
				if (array[0] == 6 && GetCustomId() == 5)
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
			if (Text.Contains("INFO"))
			{
				bufferSize = 500;
			}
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
	public class Page_1App : Window, IComponentConnector
	{
		private ArrayList supportArray = new ArrayList();

		private List<AppInfo> _appInfo = new List<AppInfo>();

		private bool isFnKeyOn = false;

		private string powerModeIconPath = "Image/ic_Entertainment_disable.png";

		private int powerModeValue = 3;

		private EventLog inlog;

		private EventLog outlog;

		private DispatcherTimer LoadingTimer = new DispatcherTimer();

		private DispatcherTimer ClickTimer = new DispatcherTimer();

		public EventHandler CloseUI;

		public EventHandler ReadPowerFromInsydeBuffer;

		public EventHandler MultiLanguageUpdate;

		private language lang = language.Instance;

		private Point point;

		internal Canvas App_1;

		internal ImageBrush App_1_bg;

		internal Image Title_name;

		internal TextBox App1_label;

		internal Image App1;

		internal Image App1_frame_bg;

		internal TextBox App1_Description;

		internal Image App1_frame;

		internal TextBlock App1_Tooltip;

		internal Button BTN_close;

		internal Button BTN_min;

		internal Canvas Apps_FnKey;

		internal ImageBrush Apps_1_bg_powermode;

		internal Image bg_system_layer3;

		internal RadioButton RB_performance;

		internal RadioButton RB_Entertainment;

		internal RadioButton RB_powerSaving;

		internal RadioButton RB_Quite;

		internal Label labelBack;

		internal Button BTN_close_Copy;

		internal Button BTN_min_Copy;

		internal Button BTN_back;

		private bool _contentLoaded;

		[DllImport("kernel32", CharSet = CharSet.Unicode)]
		public static extern int GetPrivateProfileString(string section, string key, string def, StringBuilder retStr, int bufferSize, string filePath);

		public Page_1App(ArrayList _supportArray)
		{
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Expected Obj, but got Unknown
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Expected Obj, but got Unknown
			supportArray = _supportArray;
			GetAllAppInfo(supportArray);
			InitializeComponent();
			LoadMultiLang();
			InitAppInfo(_appInfo);
			CenterWindowOnScreen();
			LoadingTimer.Interval = TimeSpan.FromMilliseconds(500.0);
			LoadingTimer.Tick += Loading_Tick;
			ClickTimer.Interval = TimeSpan.FromMilliseconds(300.0);
			ClickTimer.Tick += Click_Tick;
			CloseUI = (EventHandler)Delegate.Combine(CloseUI, new EventHandler(ClosingUIEvent));
			ReadPowerFromInsydeBuffer = (EventHandler)Delegate.Combine(ReadPowerFromInsydeBuffer, new EventHandler(ReadPowerModeInsydeBuffer));
			MultiLanguageUpdate = (EventHandler)Delegate.Combine(MultiLanguageUpdate, new EventHandler(UpdateMultiLanguageEvent));
			SetSkinColor();
			DisableTooltipsForEPSON();
		}

		private void DisableTooltipsForEPSON()
		{
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Expected Obj, but got Unknown
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Expected Obj, but got Unknown
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Expected Obj, but got Unknown
			byte[] wMIPackage = DCHU.GetWMIPackage(17);
			byte b = wMIPackage[2];
			if (b != 5)
			{
				return;
			}
			Style val = new Style(typeof(ToolTip));
			((Collection<SetterBase>)(object)val.Setters).Add((SetterBase)new Setter(UIElement.VisibilityProperty, (object)(Visibility)1));
			val.Seal();
			foreach (FrameworkElement child in ((Panel)App_1).Children)
			{
				FrameworkElement val2 = child;
				val2.Resources.Add((object)typeof(ToolTip), (object)val);
			}
		}

		private void Loading_Tick(object sender, EventArgs e)
		{
			((UIElement)RB_Entertainment).IsEnabled = true;
			((UIElement)RB_performance).IsEnabled = true;
			((UIElement)RB_powerSaving).IsEnabled = true;
			((UIElement)RB_Quite).IsEnabled = true;
			Mouse.OverrideCursor = null;
			LoadingTimer.Stop();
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

		private void DoWork(object param)
		{
			if (((string)param).Contains("clevofnkey^202") || ((string)param).Contains("Set PowerMode:"))
			{
				DebugLog.WriteDbgLog2Outlog("CC3.0, Received 202");
				ReadPowerFromInsydeBuffer?.Invoke(null, null);
			}
			else if (((string)param).Contains("clevofnkey^204"))
			{
				CloseUI?.Invoke(null, null);
			}
			else if (((string)param).Contains("clevofnkey^102"))
			{
				MultiLanguageUpdate?.Invoke(null, null);
			}
		}

		private void UpdateMultiLanguageEvent(object sender, EventArgs e)
		{
			((DispatcherObject)this).Dispatcher.BeginInvoke((Delegate)(Action)(() =>
			{
				_appInfo.Clear();
				GetAllAppInfo(supportArray);
				InitAppInfo(_appInfo);
				LoadMultiLang();
			}), Array.Empty<object>());
		}

		private void outlog_EntryWritten(object sender, EntryWrittenEventArgs e)
		{
			Thread thread = new Thread(DoWork);
			thread.Start(e.Entry.Message);
		}

		private void CenterWindowOnScreen()
		{
			double primaryScreenWidth = SystemParameters.PrimaryScreenWidth;
			double primaryScreenHeight = SystemParameters.PrimaryScreenHeight;
			double width = ((FrameworkElement)this).Width;
			double height = ((FrameworkElement)this).Height;
			((Window)this).Left = primaryScreenWidth / 2.0 - width / 2.0;
			((Window)this).Top = primaryScreenHeight / 2.0 - height / 2.0;
		}

		private void LoadMultiLang()
		{
			((ContentControl)RB_performance).Content = lang.TranslationLanguage("_Performance");
			((ContentControl)RB_Entertainment).Content = lang.TranslationLanguage("_Entertainment");
			((ContentControl)RB_powerSaving).Content = lang.TranslationLanguage("_PowerSaving");
			((ContentControl)RB_Quite).Content = lang.TranslationLanguage("_Quiet");
			((ContentControl)labelBack).Content = lang.TranslationLanguage("_Back");
			((FrameworkElement)RB_performance).ToolTip = NewTextBlockForToolTip(lang.TranslationLanguage("_PerformanceSummary"), 300);
			((FrameworkElement)RB_Entertainment).ToolTip = NewTextBlockForToolTip(lang.TranslationLanguage("_EntertainmentSummary"), 300);
			((FrameworkElement)RB_powerSaving).ToolTip = NewTextBlockForToolTip(lang.TranslationLanguage("_PowerSavingSummary"), 0);
			((FrameworkElement)RB_Quite).ToolTip = NewTextBlockForToolTip(lang.TranslationLanguage("_QuiteSummary"), 300);
		}

		private TextBlock NewTextBlockForToolTip(string text, int width)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Expected Obj, but got Unknown
			TextBlock val = new TextBlock();
			val.Text = text;
			val.FontSize = 19.0;
			val.FontFamily = new FontFamily("Arial");
			val.TextWrapping = (TextWrapping)2;
			val.Foreground = (Brush)(object)Brushes.Black;
			((FrameworkElement)val).HorizontalAlignment = (HorizontalAlignment)0;
			if (width != 0)
			{
				((FrameworkElement)val).Width = width;
			}
			return val;
		}

		private void SetSkinColor()
		{
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Expected Obj, but got Unknown
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Expected Obj, but got Unknown
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e9: Expected Obj, but got Unknown
			byte[] wMIPackage = DCHU.GetWMIPackage(17);
			byte b = wMIPackage[3];
			byte b2 = wMIPackage[4];
			byte b3 = wMIPackage[5];
			if (b != 0 || b2 != 0 || b3 != 0)
			{
				CustomSkinColor.SetCustomSkinColor(b, b2, b3);
				App_1_bg.ImageSource = (ImageSource)(object)CustomSkinColor.SetImageName("bg_main_layer2.png");
				App1_frame_bg.Source = (ImageSource)(object)CustomSkinColor.SetImageName("btn_frame_big.png");
				App1_frame.Source = (ImageSource)(object)CustomSkinColor.SetImageName("btn_frame_big.png");
				Color val = Color.FromArgb(byte.MaxValue, b, b2, b3);
				Brush background = (Brush)new SolidColorBrush(val);
				((Control)BTN_close).Background = background;
				SMBIOS sMBIOS = new SMBIOS();
				string family = sMBIOS.System.Family;
				BitmapImage source = new BitmapImage(new Uri("Image/title.png", UriKind.Relative));
				if (family.Contains("AORUS"))
				{
					source = new BitmapImage(new Uri("Image/title_AORUS.png", UriKind.Relative));
				}
				Title_name.Source = (ImageSource)(object)source;
			}
		}

		private void Click_Tick(object sender, EventArgs e)
		{
			((UIElement)App1_frame).IsEnabled = true;
			ClickTimer.Stop();
		}

		private void Window_ContentRendered(object sender, EventArgs e)
		{
			((Window)this).Topmost = false;
		}

		private void GetAllAppInfo(ArrayList supportArray)
		{
			int num = 0;
			for (int i = 0; i < supportArray.Count; i++)
			{
				if (supportArray[i].Equals(1))
				{
					string[] strAppInfo = new string[5] { "", "", "", "", "" };
					AllApp(i, ref strAppInfo);
					num++;
					AppInfo appInfo = new AppInfo();
					appInfo.AppInfoIndex = num;
					appInfo.AppLabel = strAppInfo[0];
					appInfo.AppIconPath = strAppInfo[1];
					appInfo.AppDescription = strAppInfo[2];
					appInfo.AppURI = strAppInfo[3];
					appInfo.WindowName = strAppInfo[4];
					_appInfo.Add(appInfo);
				}
			}
		}

		public void ClosingUIEvent(object sender, EventArgs e)
		{
			((DispatcherObject)this).Dispatcher.BeginInvoke((Delegate)(Action)(() =>
			{
				SetReadXTUInfo(0);
				SetCC30_APP_Launch(0);
				Environment.Exit(Environment.ExitCode);
			}), Array.Empty<object>());
		}

		public void ReadPowerModeInsydeBuffer(object sender, EventArgs e)
		{
			((DispatcherObject)this).Dispatcher.BeginInvoke((Delegate)(Action)(() =>
			{
				ReadPowerModeInsydeBuffer();
				UpdatePowerModeIconPath();
				switch (powerModeValue)
				{
				case 0:
					((ToggleButton)RB_Quite).IsChecked = true;
					break;
				case 1:
					((ToggleButton)RB_powerSaving).IsChecked = true;
					break;
				case 2:
					((ToggleButton)RB_performance).IsChecked = true;
					break;
				case 3:
					((ToggleButton)RB_Entertainment).IsChecked = true;
					break;
				default:
					((ToggleButton)RB_Entertainment).IsChecked = true;
					break;
				}
			}), Array.Empty<object>());
		}

		private void AllApp(int appArrayPos, ref string[] strAppInfo)
		{
			switch (appArrayPos)
			{
			case 0:
				strAppInfo[0] = "Power Modes";
				strAppInfo[1] = powerModeIconPath;
				strAppInfo[2] = lang.TranslationLanguage("_PowerModesSummary");
				strAppInfo[3] = "clevofnkey:";
				strAppInfo[4] = "";
				break;
			case 1:
				strAppInfo[0] = "Flexikey";
				strAppInfo[1] = "Image/ic_flexikey.png";
				strAppInfo[2] = lang.TranslationLanguage("_FlexikeySummary");
				strAppInfo[3] = "clevoflexikey:";
				strAppInfo[4] = "ControlCenter";
				break;
			case 2:
				strAppInfo[0] = "Flexiaccess";
				strAppInfo[1] = "Image/ic_flexiaccess.png";
				strAppInfo[2] = lang.TranslationLanguage("_FA20Summary");
				strAppInfo[3] = "clevofa:";
				strAppInfo[4] = "FlexiAccess";
				break;
			case 3:
				strAppInfo[0] = "LED Keyboard";
				strAppInfo[1] = "Image/ic_led.png";
				strAppInfo[2] = lang.TranslationLanguage("_LEDKeyboardSummary");
				strAppInfo[3] = "clevoperkey:";
				strAppInfo[4] = "LED Keyboard Setting";
				break;
			case 4:
				strAppInfo[0] = "LED Keyboard";
				strAppInfo[1] = "Image/ic_led.png";
				strAppInfo[2] = lang.TranslationLanguage("_LEDKeyboardSummary");
				strAppInfo[3] = "clevokeyboard:";
				strAppInfo[4] = "LED Keyboard Setting";
				break;
			case 5:
				strAppInfo[0] = "GPU Overclocking";
				strAppInfo[1] = "Image/ic_gpu.png";
				strAppInfo[2] = lang.TranslationLanguage("_GPUSummary");
				strAppInfo[3] = "clevogpu:";
				strAppInfo[4] = "GPU Overclocking";
				break;
			case 6:
				strAppInfo[0] = "CPU Overclocking";
				strAppInfo[1] = "Image/ic_cpu.png";
				strAppInfo[2] = lang.TranslationLanguage("_CPUSummary");
				strAppInfo[3] = "clevocpu:";
				strAppInfo[4] = "CPU OverClocking";
				break;
			case 7:
				strAppInfo[0] = "FAN Speed Control";
				strAppInfo[1] = "Image/ic_fan.png";
				strAppInfo[2] = lang.TranslationLanguage("_FANSummary");
				strAppInfo[3] = "clevofan:";
				strAppInfo[4] = "Fan Speed Setting";
				break;
			case 8:
				strAppInfo[0] = "Energy Save";
				strAppInfo[1] = "Image/ic_energy_save_utility_300x300.png";
				strAppInfo[2] = lang.TranslationLanguage("_EnergySaveSummary");
				strAppInfo[3] = "clevoenergy:";
				strAppInfo[4] = "Energy Save";
				break;
			case 9:
				strAppInfo[0] = "Battery Utility";
				strAppInfo[1] = "Image/ic_battery_utility_300x300.png";
				strAppInfo[2] = lang.TranslationLanguage("_BatteryUtilitySummary");
				strAppInfo[3] = "clevobattery:";
				strAppInfo[4] = "Battery Utility";
				break;
			default:
				strAppInfo = null;
				break;
			}
		}

		private void InitAppInfo(List<AppInfo> _appInfo)
		{
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Expected Obj, but got Unknown
			for (int i = 0; i < _appInfo.Count; i++)
			{
				BitmapImage source = new BitmapImage(new Uri(_appInfo[i].AppIconPath, UriKind.Relative));
				int num = i + 1;
				int num2 = num;
				if (num2 == 1)
				{
					((UIElement)App1_frame).IsEnabled = true;
					App1.Source = (ImageSource)(object)source;
					App1_Description.Text = _appInfo[i].AppDescription;
					App1_label.Text = _appInfo[i].AppLabel;
					App1_Tooltip.Text = _appInfo[i].AppDescription;
				}
			}
		}

		private void Apps_1_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
		{
			//IL_0004: Unknown result type (might be due to invalid IL or missing references)
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			point = ((MouseEventArgs)e).GetPosition((IInputElement)(object)this);
			if (point.Y < 100.0 && point.X > 213.0 && point.X < 864.0)
			{
				((Window)this).DragMove();
			}
		}

		private void Apps_1_MouseMove(object sender, MouseEventArgs e)
		{
			//IL_0004: Unknown result type (might be due to invalid IL or missing references)
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			point = e.GetPosition((IInputElement)(object)this);
			if (point.Y < 100.0 && point.X > 213.0 && point.X < 864.0)
			{
				Mouse.OverrideCursor = Cursors.SizeAll;
			}
			else
			{
				Mouse.OverrideCursor = null;
			}
		}

		private void Button_Click_Close(object sender, RoutedEventArgs e)
		{
			SetReadXTUInfo(0);
			SetCC30_APP_Launch(0);
			((Window)this).Close();
		}

		public int SetCC30_APP_Launch(int value)
		{
			int page = 1;
			int offset = 7;
			byte[] bytes = BitConverter.GetBytes(value);
			int length = 1;
			DCHU.WriteAppSettings(page, offset, length, bytes);
			return 1;
		}

		private void SetReadXTUInfo(int v)
		{
			byte[] bytes = BitConverter.GetBytes(v);
			DCHU.WriteAppSettings(6, 253, 1, bytes);
		}

		private void Button_Click_Minimize(object sender, RoutedEventArgs e)
		{
			((Window)this).WindowState = (WindowState)1;
		}

		private void App1_frame_MouseEnter(object sender, MouseEventArgs e)
		{
		}

		private void App1_frame_MouseLeave(object sender, MouseEventArgs e)
		{
		}

		private void App1_frame_MouseDown(object sender, MouseButtonEventArgs e)
		{
			((UIElement)App1_frame).IsEnabled = false;
			ClickTimer.Start();
			frame_MouseDown(1);
		}

		private async void frame_MouseDown(int v)
		{
			int arrayPosition = v - 1;
			if (_appInfo[arrayPosition].AppURI.Contains("clevofnkey"))
			{
				UpdateUI();
			}
			else if (_appInfo[arrayPosition].AppURI.Contains("clevocpu"))
			{
				byte[] buffer = BitConverter.GetBytes(1);
				DCHU.WriteAppSettings(6, 253, 1, buffer);
				Uri uri = new Uri(_appInfo[arrayPosition].AppURI);
				await Launcher.LaunchUriAsync(uri);
				ChangeFocus(_appInfo[v - 1].WindowName);
			}
			else
			{
				Uri uri2 = new Uri(_appInfo[arrayPosition].AppURI);
				await Launcher.LaunchUriAsync(uri2);
				ChangeFocus(_appInfo[v - 1].WindowName);
			}
		}

		private void UpdateUI()
		{
			if (!isFnKeyOn)
			{
				((UIElement)App_1).Visibility = (Visibility)1;
				((UIElement)App_1).IsEnabled = false;
				((UIElement)Apps_FnKey).Visibility = (Visibility)0;
				((UIElement)Apps_FnKey).IsEnabled = true;
				ReadPowerModeInsydeBuffer();
				switch (powerModeValue)
				{
				case 0:
					((ToggleButton)RB_Quite).IsChecked = true;
					break;
				case 1:
					((ToggleButton)RB_powerSaving).IsChecked = true;
					break;
				case 2:
					((ToggleButton)RB_performance).IsChecked = true;
					break;
				case 3:
					((ToggleButton)RB_Entertainment).IsChecked = true;
					break;
				default:
					((ToggleButton)RB_Entertainment).IsChecked = true;
					break;
				}
				isFnKeyOn = true;
			}
			else
			{
				((UIElement)App_1).Visibility = (Visibility)0;
				((UIElement)App_1).IsEnabled = true;
				((UIElement)Apps_FnKey).Visibility = (Visibility)1;
				((UIElement)Apps_FnKey).IsEnabled = false;
				ReadPowerModeInsydeBuffer();
				UpdatePowerModeIconPath();
				isFnKeyOn = false;
			}
		}

		private void UpdatePowerModeIconPath()
		{
			for (int i = 0; i < _appInfo.Count; i++)
			{
				if (_appInfo[i].AppURI.Contains("clevofnkey"))
				{
					_appInfo[i].AppIconPath = powerModeIconPath;
				}
			}
			InitAppInfo(_appInfo);
		}

		private void ReadPowerModeInsydeBuffer()
		{
			int num = -1;
			int num2 = 1;
			byte[] array = new byte[num2];
			int offset = 1;
			int page = 1;
			int num3 = DCHU.ReadAppSettings(page, offset, num2, ref array[0]);
			num = array[0];
			switch (num)
			{
			case 0:
				powerModeValue = 0;
				powerModeIconPath = "Image/ic_quite.png";
				break;
			case 1:
				powerModeValue = 1;
				powerModeIconPath = "Image/ic_power_saving.png";
				break;
			case 2:
				powerModeValue = 2;
				powerModeIconPath = "Image/ic_performance.png";
				break;
			case 3:
				powerModeValue = 3;
				powerModeIconPath = "Image/ic_entertainment.png";
				break;
			default:
				DebugLog.WriteDbgLog2Outlog("clovocc30, ReadPowerModeInsydeBuffer error, data=" + num);
				powerModeValue = 3;
				powerModeIconPath = "Image/ic_entertainment.png";
				break;
			}
		}

		private void Apps_FnKey_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
		{
			//IL_0004: Unknown result type (might be due to invalid IL or missing references)
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			point = ((MouseEventArgs)e).GetPosition((IInputElement)(object)this);
			if (point.Y < 100.0 && point.X > 213.0 && point.X < 864.0)
			{
				((Window)this).DragMove();
			}
		}

		private void RB_performance_Click(object sender, RoutedEventArgs e)
		{
			DebugLog.WriteDbgLog2Outlog("clevocc30^101^2");
			Mouse.OverrideCursor = Cursors.Wait;
			((UIElement)RB_Entertainment).IsEnabled = false;
			((UIElement)RB_performance).IsEnabled = false;
			((UIElement)RB_powerSaving).IsEnabled = false;
			((UIElement)RB_Quite).IsEnabled = false;
			LoadingTimer.Start();
		}

		private void RB_Entertainment_Click(object sender, RoutedEventArgs e)
		{
			DebugLog.WriteDbgLog2Outlog("clevocc30^101^3");
			Mouse.OverrideCursor = Cursors.Wait;
			((UIElement)RB_Entertainment).IsEnabled = false;
			((UIElement)RB_performance).IsEnabled = false;
			((UIElement)RB_powerSaving).IsEnabled = false;
			((UIElement)RB_Quite).IsEnabled = false;
			LoadingTimer.Start();
		}

		private void RB_powerSaving_Click(object sender, RoutedEventArgs e)
		{
			DebugLog.WriteDbgLog2Outlog("clevocc30^101^1");
			Mouse.OverrideCursor = Cursors.Wait;
			((UIElement)RB_Entertainment).IsEnabled = false;
			((UIElement)RB_performance).IsEnabled = false;
			((UIElement)RB_powerSaving).IsEnabled = false;
			((UIElement)RB_Quite).IsEnabled = false;
			LoadingTimer.Start();
		}

		private void RB_Quite_Click(object sender, RoutedEventArgs e)
		{
			DebugLog.WriteDbgLog2Outlog("clevocc30^101^0");
			Mouse.OverrideCursor = Cursors.Wait;
			((UIElement)RB_Entertainment).IsEnabled = false;
			((UIElement)RB_performance).IsEnabled = false;
			((UIElement)RB_powerSaving).IsEnabled = false;
			((UIElement)RB_Quite).IsEnabled = false;
			LoadingTimer.Start();
		}

		[DllImport("user32.dll")]
		[return: MarshalAs(UnmanagedType.Bool)]
		private static extern bool SetForegroundWindow(IntPtr hWnd);

		[DllImport("user32.dll")]
		private static extern IntPtr FindWindow(string lp1, string lp2);

		private void ChangeFocus(string windowName)
		{
			IntPtr zero = IntPtr.Zero;
			Thread.Sleep(1000);
			zero = FindWindow(null, windowName);
			SetForegroundWindow(zero);
		}

		private void BTN_back_Click(object sender, RoutedEventArgs e)
		{
			UpdateUI();
		}

		private void Window_Closing(object sender, CancelEventArgs e)
		{
			SetReadXTUInfo(0);
			SetCC30_APP_Launch(0);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
		public void InitializeComponent()
		{
			if (!_contentLoaded)
			{
				_contentLoaded = true;
				Uri uri = new Uri("/ControlCenter30;component/page_1app.xaml", UriKind.Relative);
				Application.LoadComponent((object)this, uri);
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
		[EditorBrowsable(EditorBrowsableState.Never)]
		void IComponentConnector.Connect(int connectionId, object target)
		{
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Expected Obj, but got Unknown
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Expected Obj, but got Unknown
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Expected Obj, but got Unknown
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Expected Obj, but got Unknown
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0109: Expected Obj, but got Unknown
			//IL_010f: Unknown result type (might be due to invalid IL or missing references)
			//IL_011b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0125: Expected Obj, but got Unknown
			//IL_012c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0138: Unknown result type (might be due to invalid IL or missing references)
			//IL_0142: Expected Obj, but got Unknown
			//IL_014a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0154: Expected Obj, but got Unknown
			//IL_015b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0165: Expected Obj, but got Unknown
			//IL_016c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0176: Expected Obj, but got Unknown
			//IL_017d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0187: Expected Obj, but got Unknown
			//IL_018e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0198: Expected Obj, but got Unknown
			//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01af: Expected Obj, but got Unknown
			//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c7: Expected Obj, but got Unknown
			//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01df: Expected Obj, but got Unknown
			//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f1: Expected Obj, but got Unknown
			//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0202: Expected Obj, but got Unknown
			//IL_020f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0219: Expected Obj, but got Unknown
			//IL_0221: Unknown result type (might be due to invalid IL or missing references)
			//IL_022b: Expected Obj, but got Unknown
			//IL_0238: Unknown result type (might be due to invalid IL or missing references)
			//IL_0242: Expected Obj, but got Unknown
			//IL_024a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0254: Expected Obj, but got Unknown
			//IL_0261: Unknown result type (might be due to invalid IL or missing references)
			//IL_026b: Expected Obj, but got Unknown
			//IL_0273: Unknown result type (might be due to invalid IL or missing references)
			//IL_027d: Expected Obj, but got Unknown
			//IL_0284: Unknown result type (might be due to invalid IL or missing references)
			//IL_028e: Expected Obj, but got Unknown
			//IL_0295: Unknown result type (might be due to invalid IL or missing references)
			//IL_029f: Expected Obj, but got Unknown
			//IL_02ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b6: Expected Obj, but got Unknown
			//IL_02be: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c8: Expected Obj, but got Unknown
			//IL_02d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_02df: Expected Obj, but got Unknown
			//IL_02e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f1: Expected Obj, but got Unknown
			//IL_02fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0308: Expected Obj, but got Unknown
			//IL_0310: Unknown result type (might be due to invalid IL or missing references)
			//IL_031a: Expected Obj, but got Unknown
			//IL_0327: Unknown result type (might be due to invalid IL or missing references)
			//IL_0331: Expected Obj, but got Unknown
			//IL_0339: Unknown result type (might be due to invalid IL or missing references)
			//IL_0343: Expected Obj, but got Unknown
			//IL_0347: Unknown result type (might be due to invalid IL or missing references)
			//IL_0351: Expected Obj, but got Unknown
			//IL_035e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0368: Expected Obj, but got Unknown
			//IL_036d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0377: Expected Obj, but got Unknown
			//IL_0384: Unknown result type (might be due to invalid IL or missing references)
			//IL_038e: Expected Obj, but got Unknown
			//IL_0393: Unknown result type (might be due to invalid IL or missing references)
			//IL_039d: Expected Obj, but got Unknown
			//IL_03aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_03b4: Expected Obj, but got Unknown
			switch (connectionId)
			{
			case 1:
				((Window)(Page_1App)target).ContentRendered += Window_ContentRendered;
				((Window)(Page_1App)target).Closing += Window_Closing;
				break;
			case 2:
				App_1 = (Canvas)target;
				((UIElement)App_1).MouseLeftButtonDown += Apps_1_MouseLeftButtonDown;
				((UIElement)App_1).MouseMove += Apps_1_MouseMove;
				break;
			case 3:
				App_1_bg = (ImageBrush)target;
				break;
			case 4:
				Title_name = (Image)target;
				break;
			case 5:
				((ButtonBase)(Button)target).Click += Button_Click_Close;
				break;
			case 6:
				((ButtonBase)(Button)target).Click += Button_Click_Minimize;
				break;
			case 7:
				App1_label = (TextBox)target;
				break;
			case 8:
				App1 = (Image)target;
				break;
			case 9:
				App1_frame_bg = (Image)target;
				break;
			case 10:
				App1_Description = (TextBox)target;
				break;
			case 11:
				App1_frame = (Image)target;
				((UIElement)App1_frame).MouseEnter += App1_frame_MouseEnter;
				((UIElement)App1_frame).MouseLeave += App1_frame_MouseLeave;
				((UIElement)App1_frame).MouseDown += App1_frame_MouseDown;
				break;
			case 12:
				App1_Tooltip = (TextBlock)target;
				break;
			case 13:
				BTN_close = (Button)target;
				((ButtonBase)BTN_close).Click += Button_Click_Close;
				break;
			case 14:
				BTN_min = (Button)target;
				((ButtonBase)BTN_min).Click += Button_Click_Minimize;
				break;
			case 15:
				Apps_FnKey = (Canvas)target;
				((UIElement)Apps_FnKey).MouseLeftButtonDown += Apps_FnKey_MouseLeftButtonDown;
				break;
			case 16:
				Apps_1_bg_powermode = (ImageBrush)target;
				break;
			case 17:
				bg_system_layer3 = (Image)target;
				break;
			case 18:
				RB_performance = (RadioButton)target;
				((ButtonBase)RB_performance).Click += RB_performance_Click;
				break;
			case 19:
				RB_Entertainment = (RadioButton)target;
				((ButtonBase)RB_Entertainment).Click += RB_Entertainment_Click;
				break;
			case 20:
				RB_powerSaving = (RadioButton)target;
				((ButtonBase)RB_powerSaving).Click += RB_powerSaving_Click;
				break;
			case 21:
				RB_Quite = (RadioButton)target;
				((ButtonBase)RB_Quite).Click += RB_Quite_Click;
				break;
			case 22:
				labelBack = (Label)target;
				break;
			case 23:
				BTN_close_Copy = (Button)target;
				((ButtonBase)BTN_close_Copy).Click += Button_Click_Close;
				break;
			case 24:
				BTN_min_Copy = (Button)target;
				((ButtonBase)BTN_min_Copy).Click += Button_Click_Minimize;
				break;
			case 25:
				BTN_back = (Button)target;
				((ButtonBase)BTN_back).Click += BTN_back_Click;
				break;
			default:
				_contentLoaded = true;
				break;
			}
		}
	}
	public class Page_3Apps : Window, IComponentConnector
	{
		private enum UWPDescriptDirection
		{
			Top = 1,
			Bottom,
			Left,
			Right
		}

		private ArrayList supportArray = new ArrayList();

		private List<AppInfo> _appInfo = new List<AppInfo>();

		private bool isFnKeyOn = false;

		private string powerModeIconPath = "Image/ic_Entertainment_disable.png";

		private int powerModeValue = 3;

		private EventLog inlog;

		private EventLog outlog;

		private DispatcherTimer LoadingTimer = new DispatcherTimer();

		private DispatcherTimer ClickTimer = new DispatcherTimer();

		public EventHandler CloseUI;

		public EventHandler ReadPowerFromInsydeBuffer;

		public EventHandler MultiLanguageUpdate;

		private language lang = language.Instance;

		private Point point;

		internal Canvas Apps_3;

		internal ImageBrush Apps_3_bg;

		internal Image Title_name;

		internal Image App1;

		internal Image App2;

		internal Image App3;

		internal TextBox App1_label;

		internal TextBox App2_label;

		internal TextBox App3_label;

		internal Image App1_frame_bg;

		internal Image App2_frame_bg;

		internal Image App3_frame_bg;

		internal TextBox App1_Description;

		internal TextBox App2_Description;

		internal TextBox App3_Description;

		internal Image App1_frame;

		internal TextBlock App1_Tooltip;

		internal Image App2_frame;

		internal TextBlock App2_Tooltip;

		internal Image App3_frame;

		internal TextBlock App3_Tooltip;

		internal Button BTN_close;

		internal Button BTN_min;

		internal Canvas Apps_FnKey;

		internal ImageBrush Apps_3_bg_powermode;

		internal Image bg_system_layer3;

		internal RadioButton RB_performance;

		internal RadioButton RB_Entertainment;

		internal RadioButton RB_powerSaving;

		internal RadioButton RB_Quite;

		internal Label labelBack;

		internal Button BTN_close_Copy;

		internal Button BTN_min_Copy;

		internal Button BTN_back;

		private bool _contentLoaded;

		[DllImport("kernel32", CharSet = CharSet.Unicode)]
		public static extern int GetPrivateProfileString(string section, string key, string def, StringBuilder retStr, int bufferSize, string filePath);

		public Page_3Apps(ArrayList _supportArray)
		{
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Expected Obj, but got Unknown
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Expected Obj, but got Unknown
			ReadPowerModeInsydeBuffer();
			supportArray = _supportArray;
			GetAllAppInfo(supportArray);
			InitializeComponent();
			LoadMultiLang();
			InitAppInfo(_appInfo);
			CenterWindowOnScreen();
			InitialEventLog();
			LoadingTimer.Interval = TimeSpan.FromMilliseconds(500.0);
			LoadingTimer.Tick += Loading_Tick;
			ClickTimer.Interval = TimeSpan.FromMilliseconds(300.0);
			ClickTimer.Tick += Click_Tick;
			CloseUI = (EventHandler)Delegate.Combine(CloseUI, new EventHandler(ClosingUIEvent));
			ReadPowerFromInsydeBuffer = (EventHandler)Delegate.Combine(ReadPowerFromInsydeBuffer, new EventHandler(ReadPowerModeInsydeBuffer));
			MultiLanguageUpdate = (EventHandler)Delegate.Combine(MultiLanguageUpdate, new EventHandler(UpdateMultiLanguageEvent));
			SetSkinColor();
			DisableTooltipsForEPSON();
		}

		private void DisableTooltipsForEPSON()
		{
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Expected Obj, but got Unknown
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Expected Obj, but got Unknown
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Expected Obj, but got Unknown
			byte[] wMIPackage = DCHU.GetWMIPackage(17);
			byte b = wMIPackage[2];
			if (b != 5)
			{
				return;
			}
			Style val = new Style(typeof(ToolTip));
			((Collection<SetterBase>)(object)val.Setters).Add((SetterBase)new Setter(UIElement.VisibilityProperty, (object)(Visibility)1));
			val.Seal();
			foreach (FrameworkElement child in ((Panel)Apps_3).Children)
			{
				FrameworkElement val2 = child;
				val2.Resources.Add((object)typeof(ToolTip), (object)val);
			}
		}

		private void SetSkinColor()
		{
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fe: Expected Obj, but got Unknown
			//IL_012c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0133: Expected Obj, but got Unknown
			//IL_0150: Unknown result type (might be due to invalid IL or missing references)
			//IL_0157: Expected Obj, but got Unknown
			byte[] wMIPackage = DCHU.GetWMIPackage(17);
			byte b = wMIPackage[3];
			byte b2 = wMIPackage[4];
			byte b3 = wMIPackage[5];
			if (b != 0 || b2 != 0 || b3 != 0)
			{
				CustomSkinColor.SetCustomSkinColor(b, b2, b3);
				Apps_3_bg.ImageSource = (ImageSource)(object)CustomSkinColor.SetImageName("bg_main_layer2.png");
				App1_frame_bg.Source = (ImageSource)(object)CustomSkinColor.SetImageName("btn_frame_long.png");
				App2_frame_bg.Source = (ImageSource)(object)CustomSkinColor.SetImageName("btn_frame_long.png");
				App3_frame_bg.Source = (ImageSource)(object)CustomSkinColor.SetImageName("btn_frame_big.png");
				App1_frame.Source = (ImageSource)(object)CustomSkinColor.SetImageName("btn_frame_long.png");
				App2_frame.Source = (ImageSource)(object)CustomSkinColor.SetImageName("btn_frame_long.png");
				App3_frame.Source = (ImageSource)(object)CustomSkinColor.SetImageName("btn_frame_big.png");
				Apps_3_bg_powermode.ImageSource = (ImageSource)(object)CustomSkinColor.SetImageName("bg_main_layer2.png");
				Color val = Color.FromArgb(byte.MaxValue, b, b2, b3);
				Brush background = (Brush)new SolidColorBrush(val);
				((Control)BTN_close).Background = background;
				SMBIOS sMBIOS = new SMBIOS();
				string family = sMBIOS.System.Family;
				BitmapImage source = new BitmapImage(new Uri("Image/title.png", UriKind.Relative));
				if (family.Contains("AORUS"))
				{
					source = new BitmapImage(new Uri("Image/title_AORUS.png", UriKind.Relative));
				}
				Title_name.Source = (ImageSource)(object)source;
			}
		}

		private void Click_Tick(object sender, EventArgs e)
		{
			((UIElement)App1_frame).IsEnabled = true;
			((UIElement)App2_frame).IsEnabled = true;
			((UIElement)App3_frame).IsEnabled = true;
			ClickTimer.Stop();
		}

		private void Loading_Tick(object sender, EventArgs e)
		{
			((UIElement)RB_Entertainment).IsEnabled = true;
			((UIElement)RB_performance).IsEnabled = true;
			((UIElement)RB_powerSaving).IsEnabled = true;
			((UIElement)RB_Quite).IsEnabled = true;
			Mouse.OverrideCursor = null;
			LoadingTimer.Stop();
		}

		private void LoadMultiLang()
		{
			((ContentControl)RB_performance).Content = lang.TranslationLanguage("_Performance");
			((ContentControl)RB_Entertainment).Content = lang.TranslationLanguage("_Entertainment");
			((ContentControl)RB_powerSaving).Content = lang.TranslationLanguage("_PowerSaving");
			((ContentControl)RB_Quite).Content = lang.TranslationLanguage("_Quiet");
			((ContentControl)labelBack).Content = lang.TranslationLanguage("_Back");
			((FrameworkElement)RB_performance).ToolTip = NewTextBlockForToolTip(lang.TranslationLanguage("_PerformanceSummary"), 300);
			((FrameworkElement)RB_Entertainment).ToolTip = NewTextBlockForToolTip(lang.TranslationLanguage("_EntertainmentSummary"), 300);
			((FrameworkElement)RB_powerSaving).ToolTip = NewTextBlockForToolTip(lang.TranslationLanguage("_PowerSavingSummary"), 0);
			((FrameworkElement)RB_Quite).ToolTip = NewTextBlockForToolTip(lang.TranslationLanguage("_QuiteSummary"), 300);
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
			if (((string)param).Contains("clevofnkey^202") || ((string)param).Contains("Set PowerMode:"))
			{
				DebugLog.WriteDbgLog2Outlog("CC3.0, Received 202");
				ReadPowerFromInsydeBuffer?.Invoke(null, null);
			}
			else if (((string)param).Contains("clevofnkey^204"))
			{
				CloseUI?.Invoke(null, null);
			}
			else if (((string)param).Contains("clevofnkey^102"))
			{
				MultiLanguageUpdate?.Invoke(null, null);
			}
		}

		private void UpdateMultiLanguageEvent(object sender, EventArgs e)
		{
			((DispatcherObject)this).Dispatcher.BeginInvoke((Delegate)(Action)(() =>
			{
				_appInfo.Clear();
				GetAllAppInfo(supportArray);
				InitAppInfo(_appInfo);
				LoadMultiLang();
			}), Array.Empty<object>());
		}

		public void ClosingUIEvent(object sender, EventArgs e)
		{
			((DispatcherObject)this).Dispatcher.BeginInvoke((Delegate)(Action)(() =>
			{
				SetReadXTUInfo(0);
				SetCC30_APP_Launch(0);
				Environment.Exit(Environment.ExitCode);
			}), Array.Empty<object>());
		}

		public void ReadPowerModeInsydeBuffer(object sender, EventArgs e)
		{
			((DispatcherObject)this).Dispatcher.BeginInvoke((Delegate)(Action)(() =>
			{
				ReadPowerModeInsydeBuffer();
				UpdatePowerModeIconPath();
				switch (powerModeValue)
				{
				case 0:
					((ToggleButton)RB_Quite).IsChecked = true;
					break;
				case 1:
					((ToggleButton)RB_powerSaving).IsChecked = true;
					break;
				case 2:
					((ToggleButton)RB_performance).IsChecked = true;
					break;
				case 3:
					((ToggleButton)RB_Entertainment).IsChecked = true;
					break;
				default:
					((ToggleButton)RB_Entertainment).IsChecked = true;
					break;
				}
			}), Array.Empty<object>());
		}

		private void UpdatePowerModeIconPath()
		{
			for (int i = 0; i < _appInfo.Count; i++)
			{
				if (_appInfo[i].AppURI.Contains("clevofnkey"))
				{
					_appInfo[i].AppIconPath = powerModeIconPath;
				}
			}
			InitAppInfo(_appInfo);
		}

		private void CenterWindowOnScreen()
		{
			double primaryScreenWidth = SystemParameters.PrimaryScreenWidth;
			double primaryScreenHeight = SystemParameters.PrimaryScreenHeight;
			double width = ((FrameworkElement)this).Width;
			double height = ((FrameworkElement)this).Height;
			((Window)this).Left = primaryScreenWidth / 2.0 - width / 2.0;
			((Window)this).Top = primaryScreenHeight / 2.0 - height / 2.0;
		}

		private void ReadPowerModeInsydeBuffer()
		{
			int num = -1;
			int num2 = 1;
			byte[] array = new byte[num2];
			int offset = 1;
			int page = 1;
			int num3 = DCHU.ReadAppSettings(page, offset, num2, ref array[0]);
			num = array[0];
			switch (num)
			{
			case 0:
				powerModeValue = 0;
				powerModeIconPath = "Image/ic_quite.png";
				break;
			case 1:
				powerModeValue = 1;
				powerModeIconPath = "Image/ic_power_saving.png";
				break;
			case 2:
				powerModeValue = 2;
				powerModeIconPath = "Image/ic_performance.png";
				break;
			case 3:
				powerModeValue = 3;
				powerModeIconPath = "Image/ic_entertainment.png";
				break;
			default:
				DebugLog.WriteDbgLog2Outlog("clovocc30, ReadPowerModeInsydeBuffer error, data=" + num);
				powerModeValue = 3;
				powerModeIconPath = "Image/ic_entertainment.png";
				break;
			}
		}

		private void GetAllAppInfo(ArrayList supportArray)
		{
			int num = 0;
			for (int i = 0; i < supportArray.Count; i++)
			{
				if (supportArray[i].Equals(1))
				{
					string[] strAppInfo = new string[5] { "", "", "", "", "" };
					AllApp(i, ref strAppInfo);
					num++;
					AppInfo appInfo = new AppInfo();
					appInfo.AppInfoIndex = num;
					appInfo.AppLabel = strAppInfo[0];
					appInfo.AppIconPath = strAppInfo[1];
					appInfo.AppDescription = strAppInfo[2];
					appInfo.AppURI = strAppInfo[3];
					appInfo.WindowName = strAppInfo[4];
					_appInfo.Add(appInfo);
				}
			}
		}

		private void AllApp(int appArrayPos, ref string[] strAppInfo)
		{
			switch (appArrayPos)
			{
			case 0:
				strAppInfo[0] = "Power Modes";
				strAppInfo[1] = powerModeIconPath;
				strAppInfo[2] = lang.TranslationLanguage("_PowerModesSummary");
				strAppInfo[3] = "clevofnkey:";
				strAppInfo[4] = "";
				break;
			case 1:
				strAppInfo[0] = "Flexikey";
				strAppInfo[1] = "Image/ic_flexikey.png";
				strAppInfo[2] = lang.TranslationLanguage("_FlexikeySummary");
				strAppInfo[3] = "clevoflexikey:";
				strAppInfo[4] = "ControlCenter";
				break;
			case 2:
				strAppInfo[0] = "Flexiaccess";
				strAppInfo[1] = "Image/ic_flexiaccess.png";
				strAppInfo[2] = lang.TranslationLanguage("_FA20Summary");
				strAppInfo[3] = "clevofa:";
				strAppInfo[4] = "FlexiAccess";
				break;
			case 3:
				strAppInfo[0] = "LED Keyboard";
				strAppInfo[1] = "Image/ic_led.png";
				strAppInfo[2] = lang.TranslationLanguage("_LEDKeyboardSummary");
				strAppInfo[3] = "clevoperkey:";
				strAppInfo[4] = "LED Keyboard Setting";
				break;
			case 4:
				strAppInfo[0] = "LED Keyboard";
				strAppInfo[1] = "Image/ic_led.png";
				strAppInfo[2] = lang.TranslationLanguage("_LEDKeyboardSummary");
				strAppInfo[3] = "clevokeyboard:";
				strAppInfo[4] = "LED Keyboard Setting";
				break;
			case 5:
				strAppInfo[0] = "GPU Overclocking";
				strAppInfo[1] = "Image/ic_gpu.png";
				strAppInfo[2] = lang.TranslationLanguage("_GPUSummary");
				strAppInfo[3] = "clevogpu:";
				strAppInfo[4] = "GPU Overclocking";
				break;
			case 6:
				strAppInfo[0] = "CPU Overclocking";
				strAppInfo[1] = "Image/ic_cpu.png";
				strAppInfo[2] = lang.TranslationLanguage("_CPUSummary");
				strAppInfo[3] = "clevocpu:";
				strAppInfo[4] = "CPU OverClocking";
				break;
			case 7:
				strAppInfo[0] = "FAN Speed Control";
				strAppInfo[1] = "Image/ic_fan.png";
				strAppInfo[2] = lang.TranslationLanguage("_FANSummary");
				strAppInfo[3] = "clevofan:";
				strAppInfo[4] = "Fan Speed Setting";
				break;
			case 8:
				strAppInfo[0] = "Energy Save";
				strAppInfo[1] = "Image/ic_energy_save_utility_300x300.png";
				strAppInfo[2] = lang.TranslationLanguage("_EnergySaveSummary");
				strAppInfo[3] = "clevoenergy:";
				strAppInfo[4] = "Energy Save";
				break;
			case 9:
				strAppInfo[0] = "Battery Utility";
				strAppInfo[1] = "Image/ic_battery_utility_300x300.png";
				strAppInfo[2] = lang.TranslationLanguage("_BatteryUtilitySummary");
				strAppInfo[3] = "clevobattery:";
				strAppInfo[4] = "Battery Utility";
				break;
			default:
				strAppInfo = null;
				break;
			}
		}

		private void InitAppInfo(List<AppInfo> _appInfo)
		{
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Expected Obj, but got Unknown
			for (int i = 0; i < _appInfo.Count; i++)
			{
				BitmapImage source = new BitmapImage(new Uri(_appInfo[i].AppIconPath, UriKind.Relative));
				switch (i)
				{
				case 0:
					((UIElement)App1_frame).IsEnabled = true;
					App1.Source = (ImageSource)(object)source;
					App1_Description.Text = _appInfo[i].AppDescription;
					App1_label.Text = _appInfo[i].AppLabel;
					App1_Tooltip.Text = _appInfo[i].AppDescription;
					break;
				case 1:
					((UIElement)App2_frame).IsEnabled = true;
					App2.Source = (ImageSource)(object)source;
					App2_Description.Text = _appInfo[i].AppDescription;
					App2_label.Text = _appInfo[i].AppLabel;
					App2_Tooltip.Text = _appInfo[i].AppDescription;
					break;
				case 2:
					((UIElement)App3_frame).IsEnabled = true;
					App3.Source = (ImageSource)(object)source;
					App3_Description.Text = _appInfo[i].AppDescription;
					App3_label.Text = _appInfo[i].AppLabel;
					App3_Tooltip.Text = _appInfo[i].AppDescription;
					break;
				}
			}
		}

		private void UpdateUI()
		{
			if (!isFnKeyOn)
			{
				((UIElement)Apps_3).Visibility = (Visibility)1;
				((UIElement)Apps_3).IsEnabled = false;
				((UIElement)Apps_FnKey).Visibility = (Visibility)0;
				((UIElement)Apps_FnKey).IsEnabled = true;
				ReadPowerModeInsydeBuffer();
				switch (powerModeValue)
				{
				case 0:
					((ToggleButton)RB_Quite).IsChecked = true;
					break;
				case 1:
					((ToggleButton)RB_powerSaving).IsChecked = true;
					break;
				case 2:
					((ToggleButton)RB_performance).IsChecked = true;
					break;
				case 3:
					((ToggleButton)RB_Entertainment).IsChecked = true;
					break;
				default:
					((ToggleButton)RB_Entertainment).IsChecked = true;
					break;
				}
				isFnKeyOn = true;
			}
			else
			{
				((UIElement)Apps_3).Visibility = (Visibility)0;
				((UIElement)Apps_3).IsEnabled = true;
				((UIElement)Apps_FnKey).Visibility = (Visibility)1;
				((UIElement)Apps_FnKey).IsEnabled = false;
				ReadPowerModeInsydeBuffer();
				UpdatePowerModeIconPath();
				isFnKeyOn = false;
			}
		}

		private void App1_frame_MouseDown(object sender, MouseButtonEventArgs e)
		{
			((UIElement)App1_frame).IsEnabled = false;
			ClickTimer.Start();
			frame_MouseDown(1);
		}

		private void App1_frame_MouseEnter(object sender, MouseEventArgs e)
		{
		}

		private void App1_frame_MouseLeave(object sender, MouseEventArgs e)
		{
		}

		private void App2_frame_MouseDown(object sender, MouseButtonEventArgs e)
		{
			((UIElement)App2_frame).IsEnabled = false;
			ClickTimer.Start();
			frame_MouseDown(2);
		}

		private void App2_frame_MouseEnter(object sender, MouseEventArgs e)
		{
		}

		private void App2_frame_MouseLeave(object sender, MouseEventArgs e)
		{
		}

		private void App3_frame_MouseDown(object sender, MouseButtonEventArgs e)
		{
			((UIElement)App3_frame).IsEnabled = false;
			ClickTimer.Start();
			frame_MouseDown(3);
		}

		private void App3_frame_MouseEnter(object sender, MouseEventArgs e)
		{
		}

		private void App3_frame_MouseLeave(object sender, MouseEventArgs e)
		{
		}

		private void Apps_3_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
		{
			//IL_0004: Unknown result type (might be due to invalid IL or missing references)
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			point = ((MouseEventArgs)e).GetPosition((IInputElement)(object)this);
			if (point.Y < 100.0 && point.X > 213.0 && point.X < 864.0)
			{
				((Window)this).DragMove();
			}
		}

		private void Button_Click_Close(object sender, RoutedEventArgs e)
		{
			SetReadXTUInfo(0);
			SetCC30_APP_Launch(0);
			((Window)this).Close();
		}

		private void SetReadXTUInfo(int v)
		{
			byte[] bytes = BitConverter.GetBytes(v);
			DCHU.WriteAppSettings(6, 253, 1, bytes);
		}

		private void Button_Click_Minimize(object sender, RoutedEventArgs e)
		{
			((Window)this).WindowState = (WindowState)1;
		}

		private void Apps_FnKey_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
		{
			//IL_0004: Unknown result type (might be due to invalid IL or missing references)
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			point = ((MouseEventArgs)e).GetPosition((IInputElement)(object)this);
			if (point.Y < 100.0 && point.X > 213.0 && point.X < 864.0)
			{
				((Window)this).DragMove();
			}
		}

		private void RB_performance_Click(object sender, RoutedEventArgs e)
		{
			DebugLog.WriteDbgLog2Outlog("clevocc30^101^2");
			Mouse.OverrideCursor = Cursors.Wait;
			((UIElement)RB_Entertainment).IsEnabled = false;
			((UIElement)RB_performance).IsEnabled = false;
			((UIElement)RB_powerSaving).IsEnabled = false;
			((UIElement)RB_Quite).IsEnabled = false;
			LoadingTimer.Start();
		}

		private void RB_Entertainment_Click(object sender, RoutedEventArgs e)
		{
			DebugLog.WriteDbgLog2Outlog("clevocc30^101^3");
			Mouse.OverrideCursor = Cursors.Wait;
			((UIElement)RB_Entertainment).IsEnabled = false;
			((UIElement)RB_performance).IsEnabled = false;
			((UIElement)RB_powerSaving).IsEnabled = false;
			((UIElement)RB_Quite).IsEnabled = false;
			LoadingTimer.Start();
		}

		private void RB_powerSaving_Click(object sender, RoutedEventArgs e)
		{
			DebugLog.WriteDbgLog2Outlog("clevocc30^101^1");
			Mouse.OverrideCursor = Cursors.Wait;
			((UIElement)RB_Entertainment).IsEnabled = false;
			((UIElement)RB_performance).IsEnabled = false;
			((UIElement)RB_powerSaving).IsEnabled = false;
			((UIElement)RB_Quite).IsEnabled = false;
			LoadingTimer.Start();
		}

		private void RB_Quite_Click(object sender, RoutedEventArgs e)
		{
			DebugLog.WriteDbgLog2Outlog("clevocc30^101^0");
			Mouse.OverrideCursor = Cursors.Wait;
			((UIElement)RB_Entertainment).IsEnabled = false;
			((UIElement)RB_performance).IsEnabled = false;
			((UIElement)RB_powerSaving).IsEnabled = false;
			((UIElement)RB_Quite).IsEnabled = false;
			LoadingTimer.Start();
		}

		public int SetCC30_APP_Launch(int value)
		{
			int page = 1;
			int offset = 7;
			byte[] bytes = BitConverter.GetBytes(value);
			int length = 1;
			DCHU.WriteAppSettings(page, offset, length, bytes);
			return 1;
		}

		private void Apps_3_MouseMove(object sender, MouseEventArgs e)
		{
			//IL_0004: Unknown result type (might be due to invalid IL or missing references)
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			point = e.GetPosition((IInputElement)(object)this);
			if (point.Y < 100.0 && point.X > 213.0 && point.X < 864.0)
			{
				Mouse.OverrideCursor = Cursors.SizeAll;
			}
			else
			{
				Mouse.OverrideCursor = null;
			}
		}

		private async void frame_MouseDown(int v)
		{
			int arrayPosition = v - 1;
			if (_appInfo[arrayPosition].AppURI.Contains("clevofnkey"))
			{
				UpdateUI();
			}
			else if (_appInfo[arrayPosition].AppURI.Contains("clevocpu"))
			{
				byte[] buffer = BitConverter.GetBytes(1);
				DCHU.WriteAppSettings(6, 253, 1, buffer);
				Uri uri = new Uri(_appInfo[arrayPosition].AppURI);
				await Launcher.LaunchUriAsync(uri);
				ChangeFocus(_appInfo[v - 1].WindowName);
			}
			else
			{
				Uri uri2 = new Uri(_appInfo[arrayPosition].AppURI);
				await Launcher.LaunchUriAsync(uri2);
				ChangeFocus(_appInfo[v - 1].WindowName);
			}
		}

		private void Window_ContentRendered(object sender, EventArgs e)
		{
			((Window)this).Topmost = false;
		}

		private TextBlock NewTextBlockForToolTip(string text, int width)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Expected Obj, but got Unknown
			TextBlock val = new TextBlock();
			val.Text = text;
			val.FontSize = 19.0;
			val.FontFamily = new FontFamily("Arial");
			val.TextWrapping = (TextWrapping)2;
			val.Foreground = (Brush)(object)Brushes.Black;
			((FrameworkElement)val).HorizontalAlignment = (HorizontalAlignment)0;
			if (width != 0)
			{
				((FrameworkElement)val).Width = width;
			}
			return val;
		}

		[DllImport("user32.dll")]
		[return: MarshalAs(UnmanagedType.Bool)]
		private static extern bool SetForegroundWindow(IntPtr hWnd);

		[DllImport("user32.dll")]
		private static extern IntPtr FindWindow(string lp1, string lp2);

		private void ChangeFocus(string windowName)
		{
			IntPtr zero = IntPtr.Zero;
			Thread.Sleep(1000);
			zero = FindWindow(null, windowName);
			SetForegroundWindow(zero);
		}

		private void BTN_back_Click(object sender, RoutedEventArgs e)
		{
			UpdateUI();
		}

		private void Window_Closing(object sender, CancelEventArgs e)
		{
			SetReadXTUInfo(0);
			SetCC30_APP_Launch(0);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
		public void InitializeComponent()
		{
			if (!_contentLoaded)
			{
				_contentLoaded = true;
				Uri uri = new Uri("/ControlCenter30;component/page_3apps.xaml", UriKind.Relative);
				Application.LoadComponent((object)this, uri);
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
		[EditorBrowsable(EditorBrowsableState.Never)]
		void IComponentConnector.Connect(int connectionId, object target)
		{
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Expected Obj, but got Unknown
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fe: Expected Obj, but got Unknown
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0116: Expected Obj, but got Unknown
			//IL_011e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0128: Expected Obj, but got Unknown
			//IL_012f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0139: Expected Obj, but got Unknown
			//IL_013f: Unknown result type (might be due to invalid IL or missing references)
			//IL_014b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0155: Expected Obj, but got Unknown
			//IL_015c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0168: Unknown result type (might be due to invalid IL or missing references)
			//IL_0172: Expected Obj, but got Unknown
			//IL_017a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0184: Expected Obj, but got Unknown
			//IL_018b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0195: Expected Obj, but got Unknown
			//IL_019c: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a6: Expected Obj, but got Unknown
			//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b7: Expected Obj, but got Unknown
			//IL_01be: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c8: Expected Obj, but got Unknown
			//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d9: Expected Obj, but got Unknown
			//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ea: Expected Obj, but got Unknown
			//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fb: Expected Obj, but got Unknown
			//IL_0202: Unknown result type (might be due to invalid IL or missing references)
			//IL_020c: Expected Obj, but got Unknown
			//IL_0213: Unknown result type (might be due to invalid IL or missing references)
			//IL_021d: Expected Obj, but got Unknown
			//IL_0224: Unknown result type (might be due to invalid IL or missing references)
			//IL_022e: Expected Obj, but got Unknown
			//IL_0235: Unknown result type (might be due to invalid IL or missing references)
			//IL_023f: Expected Obj, but got Unknown
			//IL_0246: Unknown result type (might be due to invalid IL or missing references)
			//IL_0250: Expected Obj, but got Unknown
			//IL_025d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0267: Expected Obj, but got Unknown
			//IL_0275: Unknown result type (might be due to invalid IL or missing references)
			//IL_027f: Expected Obj, but got Unknown
			//IL_028d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0297: Expected Obj, but got Unknown
			//IL_029f: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a9: Expected Obj, but got Unknown
			//IL_02b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ba: Expected Obj, but got Unknown
			//IL_02c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d1: Expected Obj, but got Unknown
			//IL_02df: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e9: Expected Obj, but got Unknown
			//IL_02f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0301: Expected Obj, but got Unknown
			//IL_0309: Unknown result type (might be due to invalid IL or missing references)
			//IL_0313: Expected Obj, but got Unknown
			//IL_031a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0324: Expected Obj, but got Unknown
			//IL_0331: Unknown result type (might be due to invalid IL or missing references)
			//IL_033b: Expected Obj, but got Unknown
			//IL_0349: Unknown result type (might be due to invalid IL or missing references)
			//IL_0353: Expected Obj, but got Unknown
			//IL_0361: Unknown result type (might be due to invalid IL or missing references)
			//IL_036b: Expected Obj, but got Unknown
			//IL_0373: Unknown result type (might be due to invalid IL or missing references)
			//IL_037d: Expected Obj, but got Unknown
			//IL_0384: Unknown result type (might be due to invalid IL or missing references)
			//IL_038e: Expected Obj, but got Unknown
			//IL_039b: Unknown result type (might be due to invalid IL or missing references)
			//IL_03a5: Expected Obj, but got Unknown
			//IL_03ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_03b7: Expected Obj, but got Unknown
			//IL_03c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_03ce: Expected Obj, but got Unknown
			//IL_03d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_03e0: Expected Obj, but got Unknown
			//IL_03ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_03f7: Expected Obj, but got Unknown
			//IL_03ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0409: Expected Obj, but got Unknown
			//IL_0410: Unknown result type (might be due to invalid IL or missing references)
			//IL_041a: Expected Obj, but got Unknown
			//IL_0421: Unknown result type (might be due to invalid IL or missing references)
			//IL_042b: Expected Obj, but got Unknown
			//IL_0438: Unknown result type (might be due to invalid IL or missing references)
			//IL_0442: Expected Obj, but got Unknown
			//IL_044a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0454: Expected Obj, but got Unknown
			//IL_0461: Unknown result type (might be due to invalid IL or missing references)
			//IL_046b: Expected Obj, but got Unknown
			//IL_0473: Unknown result type (might be due to invalid IL or missing references)
			//IL_047d: Expected Obj, but got Unknown
			//IL_048a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0494: Expected Obj, but got Unknown
			//IL_049c: Unknown result type (might be due to invalid IL or missing references)
			//IL_04a6: Expected Obj, but got Unknown
			//IL_04b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_04bd: Expected Obj, but got Unknown
			//IL_04c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_04cf: Expected Obj, but got Unknown
			//IL_04d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_04dd: Expected Obj, but got Unknown
			//IL_04ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_04f4: Expected Obj, but got Unknown
			//IL_04f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0503: Expected Obj, but got Unknown
			//IL_0510: Unknown result type (might be due to invalid IL or missing references)
			//IL_051a: Expected Obj, but got Unknown
			//IL_051f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0529: Expected Obj, but got Unknown
			//IL_0536: Unknown result type (might be due to invalid IL or missing references)
			//IL_0540: Expected Obj, but got Unknown
			switch (connectionId)
			{
			case 1:
				((Window)(Page_3Apps)target).ContentRendered += Window_ContentRendered;
				((Window)(Page_3Apps)target).Closing += Window_Closing;
				break;
			case 2:
				Apps_3 = (Canvas)target;
				((UIElement)Apps_3).MouseLeftButtonDown += Apps_3_MouseLeftButtonDown;
				((UIElement)Apps_3).MouseMove += Apps_3_MouseMove;
				break;
			case 3:
				Apps_3_bg = (ImageBrush)target;
				break;
			case 4:
				Title_name = (Image)target;
				break;
			case 5:
				((ButtonBase)(Button)target).Click += Button_Click_Close;
				break;
			case 6:
				((ButtonBase)(Button)target).Click += Button_Click_Minimize;
				break;
			case 7:
				App1 = (Image)target;
				break;
			case 8:
				App2 = (Image)target;
				break;
			case 9:
				App3 = (Image)target;
				break;
			case 10:
				App1_label = (TextBox)target;
				break;
			case 11:
				App2_label = (TextBox)target;
				break;
			case 12:
				App3_label = (TextBox)target;
				break;
			case 13:
				App1_frame_bg = (Image)target;
				break;
			case 14:
				App2_frame_bg = (Image)target;
				break;
			case 15:
				App3_frame_bg = (Image)target;
				break;
			case 16:
				App1_Description = (TextBox)target;
				break;
			case 17:
				App2_Description = (TextBox)target;
				break;
			case 18:
				App3_Description = (TextBox)target;
				break;
			case 19:
				App1_frame = (Image)target;
				((UIElement)App1_frame).MouseEnter += App1_frame_MouseEnter;
				((UIElement)App1_frame).MouseLeave += App1_frame_MouseLeave;
				((UIElement)App1_frame).MouseDown += App1_frame_MouseDown;
				break;
			case 20:
				App1_Tooltip = (TextBlock)target;
				break;
			case 21:
				App2_frame = (Image)target;
				((UIElement)App2_frame).MouseEnter += App2_frame_MouseEnter;
				((UIElement)App2_frame).MouseLeave += App2_frame_MouseLeave;
				((UIElement)App2_frame).MouseDown += App2_frame_MouseDown;
				break;
			case 22:
				App2_Tooltip = (TextBlock)target;
				break;
			case 23:
				App3_frame = (Image)target;
				((UIElement)App3_frame).MouseEnter += App3_frame_MouseEnter;
				((UIElement)App3_frame).MouseLeave += App3_frame_MouseLeave;
				((UIElement)App3_frame).MouseDown += App3_frame_MouseDown;
				break;
			case 24:
				App3_Tooltip = (TextBlock)target;
				break;
			case 25:
				BTN_close = (Button)target;
				((ButtonBase)BTN_close).Click += Button_Click_Close;
				break;
			case 26:
				BTN_min = (Button)target;
				((ButtonBase)BTN_min).Click += Button_Click_Minimize;
				break;
			case 27:
				Apps_FnKey = (Canvas)target;
				((UIElement)Apps_FnKey).MouseLeftButtonDown += Apps_FnKey_MouseLeftButtonDown;
				break;
			case 28:
				Apps_3_bg_powermode = (ImageBrush)target;
				break;
			case 29:
				bg_system_layer3 = (Image)target;
				break;
			case 30:
				RB_performance = (RadioButton)target;
				((ButtonBase)RB_performance).Click += RB_performance_Click;
				break;
			case 31:
				RB_Entertainment = (RadioButton)target;
				((ButtonBase)RB_Entertainment).Click += RB_Entertainment_Click;
				break;
			case 32:
				RB_powerSaving = (RadioButton)target;
				((ButtonBase)RB_powerSaving).Click += RB_powerSaving_Click;
				break;
			case 33:
				RB_Quite = (RadioButton)target;
				((ButtonBase)RB_Quite).Click += RB_Quite_Click;
				break;
			case 34:
				labelBack = (Label)target;
				break;
			case 35:
				BTN_close_Copy = (Button)target;
				((ButtonBase)BTN_close_Copy).Click += Button_Click_Close;
				break;
			case 36:
				BTN_min_Copy = (Button)target;
				((ButtonBase)BTN_min_Copy).Click += Button_Click_Minimize;
				break;
			case 37:
				BTN_back = (Button)target;
				((ButtonBase)BTN_back).Click += BTN_back_Click;
				break;
			default:
				_contentLoaded = true;
				break;
			}
		}
	}
	public class Page_4Apps : Window, IComponentConnector
	{
		private enum UWPDescriptDirection
		{
			Top = 1,
			Bottom,
			Left,
			Right
		}

		private ArrayList supportArray = new ArrayList();

		private List<AppInfo> _appInfo = new List<AppInfo>();

		private bool isFnKeyOn = false;

		private string powerModeIconPath = "Image/ic_Entertainment_disable.png";

		private int powerModeValue = 3;

		private EventLog inlog;

		private EventLog outlog;

		private DispatcherTimer LoadingTimer = new DispatcherTimer();

		private DispatcherTimer ClickTimer = new DispatcherTimer();

		public EventHandler CloseUI;

		public EventHandler ReadPowerFromInsydeBuffer;

		public EventHandler MultiLanguageUpdate;

		private language lang = language.Instance;

		private Point point;

		internal Canvas Apps_4;

		internal ImageBrush Apps_4_bg;

		internal Image Title_name;

		internal Image App1;

		internal Image App2;

		internal Image App3;

		internal Image App4;

		internal TextBox App1_label;

		internal TextBox App2_label;

		internal TextBox App3_label;

		internal TextBox App4_label;

		internal Image App1_frame_bg;

		internal Image App2_frame_bg;

		internal Image App3_frame_bg;

		internal Image App4_frame_bg;

		internal TextBox App1_Description;

		internal TextBox App2_Description;

		internal TextBox App3_Description;

		internal TextBox App4_Description;

		internal Image App1_frame;

		internal TextBlock App1_Tooltip;

		internal Image App2_frame;

		internal TextBlock App2_Tooltip;

		internal Image App3_frame;

		internal TextBlock App3_Tooltip;

		internal Image App4_frame;

		internal TextBlock App4_Tooltip;

		internal Button BTN_close;

		internal Button BTN_min;

		internal Canvas Apps_FnKey;

		internal ImageBrush Apps_4_bg_powermode;

		internal Image bg_system_layer3;

		internal RadioButton RB_performance;

		internal RadioButton RB_Entertainment;

		internal RadioButton RB_powerSaving;

		internal RadioButton RB_Quite;

		internal Label labelBack;

		internal Button BTN_close_Copy;

		internal Button BTN_min_Copy;

		internal Button BTN_back;

		private bool _contentLoaded;

		[DllImport("kernel32", CharSet = CharSet.Unicode)]
		public static extern int GetPrivateProfileString(string section, string key, string def, StringBuilder retStr, int bufferSize, string filePath);

		public Page_4Apps(ArrayList _supportArray)
		{
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Expected Obj, but got Unknown
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Expected Obj, but got Unknown
			ReadPowerModeInsydeBuffer();
			supportArray = _supportArray;
			GetAllAppInfo(supportArray);
			InitializeComponent();
			LoadMultiLang();
			InitAppInfo(_appInfo);
			CenterWindowOnScreen();
			InitialEventLog();
			LoadingTimer.Interval = TimeSpan.FromMilliseconds(500.0);
			LoadingTimer.Tick += Loading_Tick;
			ClickTimer.Interval = TimeSpan.FromMilliseconds(300.0);
			ClickTimer.Tick += Click_Tick;
			CloseUI = (EventHandler)Delegate.Combine(CloseUI, new EventHandler(ClosingUIEvent));
			ReadPowerFromInsydeBuffer = (EventHandler)Delegate.Combine(ReadPowerFromInsydeBuffer, new EventHandler(ReadPowerModeInsydeBuffer));
			MultiLanguageUpdate = (EventHandler)Delegate.Combine(MultiLanguageUpdate, new EventHandler(UpdateMultiLanguageEvent));
			SetSkinColor();
			DisableTooltipsForEPSON();
		}

		private void DisableTooltipsForEPSON()
		{
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Expected Obj, but got Unknown
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Expected Obj, but got Unknown
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Expected Obj, but got Unknown
			byte[] wMIPackage = DCHU.GetWMIPackage(17);
			byte b = wMIPackage[2];
			if (b != 5)
			{
				return;
			}
			Style val = new Style(typeof(ToolTip));
			((Collection<SetterBase>)(object)val.Setters).Add((SetterBase)new Setter(UIElement.VisibilityProperty, (object)(Visibility)1));
			val.Seal();
			foreach (FrameworkElement child in ((Panel)Apps_4).Children)
			{
				FrameworkElement val2 = child;
				val2.Resources.Add((object)typeof(ToolTip), (object)val);
			}
		}

		private void SetSkinColor()
		{
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			//IL_011f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0121: Unknown result type (might be due to invalid IL or missing references)
			//IL_0123: Unknown result type (might be due to invalid IL or missing references)
			//IL_012a: Expected Obj, but got Unknown
			//IL_0158: Unknown result type (might be due to invalid IL or missing references)
			//IL_015f: Expected Obj, but got Unknown
			//IL_017c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0183: Expected Obj, but got Unknown
			byte[] wMIPackage = DCHU.GetWMIPackage(17);
			byte b = wMIPackage[3];
			byte b2 = wMIPackage[4];
			byte b3 = wMIPackage[5];
			if (b != 0 || b2 != 0 || b3 != 0)
			{
				CustomSkinColor.SetCustomSkinColor(b, b2, b3);
				Apps_4_bg.ImageSource = (ImageSource)(object)CustomSkinColor.SetImageName("bg_main_layer2.png");
				App1_frame_bg.Source = (ImageSource)(object)CustomSkinColor.SetImageName("btn_frame_long.png");
				App2_frame_bg.Source = (ImageSource)(object)CustomSkinColor.SetImageName("btn_frame_long.png");
				App3_frame_bg.Source = (ImageSource)(object)CustomSkinColor.SetImageName("btn_frame_long.png");
				App4_frame_bg.Source = (ImageSource)(object)CustomSkinColor.SetImageName("btn_frame_long.png");
				App1_frame.Source = (ImageSource)(object)CustomSkinColor.SetImageName("btn_frame_long.png");
				App2_frame.Source = (ImageSource)(object)CustomSkinColor.SetImageName("btn_frame_long.png");
				App3_frame.Source = (ImageSource)(object)CustomSkinColor.SetImageName("btn_frame_long.png");
				App4_frame.Source = (ImageSource)(object)CustomSkinColor.SetImageName("btn_frame_long.png");
				Apps_4_bg_powermode.ImageSource = (ImageSource)(object)CustomSkinColor.SetImageName("bg_main_layer2.png");
				Color val = Color.FromArgb(byte.MaxValue, b, b2, b3);
				Brush background = (Brush)new SolidColorBrush(val);
				((Control)BTN_close).Background = background;
				SMBIOS sMBIOS = new SMBIOS();
				string family = sMBIOS.System.Family;
				BitmapImage source = new BitmapImage(new Uri("Image/title.png", UriKind.Relative));
				if (family.Contains("AORUS"))
				{
					source = new BitmapImage(new Uri("Image/title_AORUS.png", UriKind.Relative));
				}
				Title_name.Source = (ImageSource)(object)source;
			}
		}

		private void Click_Tick(object sender, EventArgs e)
		{
			((UIElement)App1_frame).IsEnabled = true;
			((UIElement)App2_frame).IsEnabled = true;
			((UIElement)App3_frame).IsEnabled = true;
			((UIElement)App4_frame).IsEnabled = true;
			ClickTimer.Stop();
		}

		private void Loading_Tick(object sender, EventArgs e)
		{
			((UIElement)RB_Entertainment).IsEnabled = true;
			((UIElement)RB_performance).IsEnabled = true;
			((UIElement)RB_powerSaving).IsEnabled = true;
			((UIElement)RB_Quite).IsEnabled = true;
			Mouse.OverrideCursor = null;
			LoadingTimer.Stop();
		}

		private void LoadMultiLang()
		{
			((ContentControl)RB_performance).Content = lang.TranslationLanguage("_Performance");
			((ContentControl)RB_Entertainment).Content = lang.TranslationLanguage("_Entertainment");
			((ContentControl)RB_powerSaving).Content = lang.TranslationLanguage("_PowerSaving");
			((ContentControl)RB_Quite).Content = lang.TranslationLanguage("_Quiet");
			((ContentControl)labelBack).Content = lang.TranslationLanguage("_Back");
			((FrameworkElement)RB_performance).ToolTip = NewTextBlockForToolTip(lang.TranslationLanguage("_PerformanceSummary"), 300);
			((FrameworkElement)RB_Entertainment).ToolTip = NewTextBlockForToolTip(lang.TranslationLanguage("_EntertainmentSummary"), 300);
			((FrameworkElement)RB_powerSaving).ToolTip = NewTextBlockForToolTip(lang.TranslationLanguage("_PowerSavingSummary"), 0);
			((FrameworkElement)RB_Quite).ToolTip = NewTextBlockForToolTip(lang.TranslationLanguage("_QuiteSummary"), 300);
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
			if (((string)param).Contains("clevofnkey^202") || ((string)param).Contains("Set PowerMode:"))
			{
				DebugLog.WriteDbgLog2Outlog("CC3.0, Received 202");
				ReadPowerFromInsydeBuffer?.Invoke(null, null);
			}
			else if (((string)param).Contains("clevofnkey^204"))
			{
				CloseUI?.Invoke(null, null);
			}
			else if (((string)param).Contains("clevofnkey^102"))
			{
				MultiLanguageUpdate?.Invoke(null, null);
			}
		}

		private void UpdateMultiLanguageEvent(object sender, EventArgs e)
		{
			((DispatcherObject)this).Dispatcher.BeginInvoke((Delegate)(Action)(() =>
			{
				_appInfo.Clear();
				GetAllAppInfo(supportArray);
				InitAppInfo(_appInfo);
				LoadMultiLang();
			}), Array.Empty<object>());
		}

		public void ClosingUIEvent(object sender, EventArgs e)
		{
			((DispatcherObject)this).Dispatcher.BeginInvoke((Delegate)(Action)(() =>
			{
				SetReadXTUInfo(0);
				SetCC30_APP_Launch(0);
				Environment.Exit(Environment.ExitCode);
			}), Array.Empty<object>());
		}

		public void ReadPowerModeInsydeBuffer(object sender, EventArgs e)
		{
			((DispatcherObject)this).Dispatcher.BeginInvoke((Delegate)(Action)(() =>
			{
				ReadPowerModeInsydeBuffer();
				UpdatePowerModeIconPath();
				switch (powerModeValue)
				{
				case 0:
					((ToggleButton)RB_Quite).IsChecked = true;
					break;
				case 1:
					((ToggleButton)RB_powerSaving).IsChecked = true;
					break;
				case 2:
					((ToggleButton)RB_performance).IsChecked = true;
					break;
				case 3:
					((ToggleButton)RB_Entertainment).IsChecked = true;
					break;
				default:
					((ToggleButton)RB_Entertainment).IsChecked = true;
					break;
				}
			}), Array.Empty<object>());
		}

		private void CenterWindowOnScreen()
		{
			double primaryScreenWidth = SystemParameters.PrimaryScreenWidth;
			double primaryScreenHeight = SystemParameters.PrimaryScreenHeight;
			double width = ((FrameworkElement)this).Width;
			double height = ((FrameworkElement)this).Height;
			((Window)this).Left = primaryScreenWidth / 2.0 - width / 2.0;
			((Window)this).Top = primaryScreenHeight / 2.0 - height / 2.0;
		}

		private void GetAllAppInfo(ArrayList supportArray)
		{
			int num = 0;
			for (int i = 0; i < supportArray.Count; i++)
			{
				if (supportArray[i].Equals(1))
				{
					string[] strAppInfo = new string[5] { "", "", "", "", "" };
					AllApp(i, ref strAppInfo);
					num++;
					AppInfo appInfo = new AppInfo();
					appInfo.AppInfoIndex = num;
					appInfo.AppLabel = strAppInfo[0];
					appInfo.AppIconPath = strAppInfo[1];
					appInfo.AppDescription = strAppInfo[2];
					appInfo.AppURI = strAppInfo[3];
					appInfo.WindowName = strAppInfo[4];
					_appInfo.Add(appInfo);
				}
			}
		}

		private void AllApp(int appArrayPos, ref string[] strAppInfo)
		{
			switch (appArrayPos)
			{
			case 0:
				strAppInfo[0] = "Power Modes";
				strAppInfo[1] = powerModeIconPath;
				strAppInfo[2] = lang.TranslationLanguage("_PowerModesSummary");
				strAppInfo[3] = "clevofnkey:";
				strAppInfo[4] = "";
				break;
			case 1:
				strAppInfo[0] = "Flexikey";
				strAppInfo[1] = "Image/ic_flexikey.png";
				strAppInfo[2] = lang.TranslationLanguage("_FlexikeySummary");
				strAppInfo[3] = "clevoflexikey:";
				strAppInfo[4] = "ControlCenter";
				break;
			case 2:
				strAppInfo[0] = "Flexiaccess";
				strAppInfo[1] = "Image/ic_flexiaccess.png";
				strAppInfo[2] = lang.TranslationLanguage("_FA20Summary");
				strAppInfo[3] = "clevofa:";
				strAppInfo[4] = "FlexiAccess";
				break;
			case 3:
				strAppInfo[0] = "LED Keyboard";
				strAppInfo[1] = "Image/ic_led.png";
				strAppInfo[2] = lang.TranslationLanguage("_LEDKeyboardSummary");
				strAppInfo[3] = "clevoperkey:";
				strAppInfo[4] = "LED Keyboard Setting";
				break;
			case 4:
				strAppInfo[0] = "LED Keyboard";
				strAppInfo[1] = "Image/ic_led.png";
				strAppInfo[2] = lang.TranslationLanguage("_LEDKeyboardSummary");
				strAppInfo[3] = "clevokeyboard:";
				strAppInfo[4] = "LED Keyboard Setting";
				break;
			case 5:
				strAppInfo[0] = "GPU Overclocking";
				strAppInfo[1] = "Image/ic_gpu.png";
				strAppInfo[2] = lang.TranslationLanguage("_GPUSummary");
				strAppInfo[3] = "clevogpu:";
				strAppInfo[4] = "GPU Overclocking";
				break;
			case 6:
				strAppInfo[0] = "CPU Overclocking";
				strAppInfo[1] = "Image/ic_cpu.png";
				strAppInfo[2] = lang.TranslationLanguage("_CPUSummary");
				strAppInfo[3] = "clevocpu:";
				strAppInfo[4] = "CPU OverClocking";
				break;
			case 7:
				strAppInfo[0] = "FAN Speed Control";
				strAppInfo[1] = "Image/ic_fan.png";
				strAppInfo[2] = lang.TranslationLanguage("_FANSummary");
				strAppInfo[3] = "clevofan:";
				strAppInfo[4] = "Fan Speed Setting";
				break;
			case 8:
				strAppInfo[0] = "Energy Save";
				strAppInfo[1] = "Image/ic_energy_save_utility_300x300.png";
				strAppInfo[2] = lang.TranslationLanguage("_EnergySaveSummary");
				strAppInfo[3] = "clevoenergy:";
				strAppInfo[4] = "Energy Save";
				break;
			case 9:
				strAppInfo[0] = "Battery Utility";
				strAppInfo[1] = "Image/ic_battery_utility_300x300.png";
				strAppInfo[2] = lang.TranslationLanguage("_BatteryUtilitySummary");
				strAppInfo[3] = "clevobattery:";
				strAppInfo[4] = "Battery Utility";
				break;
			default:
				strAppInfo = null;
				break;
			}
		}

		private void InitAppInfo(List<AppInfo> _appInfo)
		{
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Expected Obj, but got Unknown
			for (int i = 0; i < _appInfo.Count; i++)
			{
				BitmapImage source = new BitmapImage(new Uri(_appInfo[i].AppIconPath, UriKind.Relative));
				switch (i)
				{
				case 0:
					((UIElement)App1_frame).IsEnabled = true;
					App1.Source = (ImageSource)(object)source;
					App1_Description.Text = _appInfo[i].AppDescription;
					App1_label.Text = _appInfo[i].AppLabel;
					App1_Tooltip.Text = _appInfo[i].AppDescription;
					break;
				case 1:
					((UIElement)App2_frame).IsEnabled = true;
					App2.Source = (ImageSource)(object)source;
					App2_Description.Text = _appInfo[i].AppDescription;
					App2_label.Text = _appInfo[i].AppLabel;
					App2_Tooltip.Text = _appInfo[i].AppDescription;
					break;
				case 2:
					((UIElement)App3_frame).IsEnabled = true;
					App3.Source = (ImageSource)(object)source;
					App3_Description.Text = _appInfo[i].AppDescription;
					App3_label.Text = _appInfo[i].AppLabel;
					App3_Tooltip.Text = _appInfo[i].AppDescription;
					break;
				case 3:
					((UIElement)App4_frame).IsEnabled = true;
					App4.Source = (ImageSource)(object)source;
					App4_Description.Text = _appInfo[i].AppDescription;
					App4_label.Text = _appInfo[i].AppLabel;
					App4_Tooltip.Text = _appInfo[i].AppDescription;
					break;
				}
			}
		}

		private void Button_Click_Close(object sender, RoutedEventArgs e)
		{
			SetReadXTUInfo(0);
			SetCC30_APP_Launch(0);
			((Window)this).Close();
		}

		private void SetReadXTUInfo(int v)
		{
			byte[] bytes = BitConverter.GetBytes(v);
			DCHU.WriteAppSettings(6, 253, 1, bytes);
		}

		private void Button_Click_Minimize(object sender, RoutedEventArgs e)
		{
			((Window)this).WindowState = (WindowState)1;
		}

		private void Apps4_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
		{
			//IL_0004: Unknown result type (might be due to invalid IL or missing references)
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			point = ((MouseEventArgs)e).GetPosition((IInputElement)(object)this);
			if (point.Y < 100.0 && point.X > 213.0 && point.X < 864.0)
			{
				((Window)this).DragMove();
			}
		}

		private void App1_frame_MouseEnter(object sender, MouseEventArgs e)
		{
		}

		private void App1_frame_MouseLeave(object sender, MouseEventArgs e)
		{
		}

		private void App1_frame_MouseDown(object sender, MouseButtonEventArgs e)
		{
			((UIElement)App1_frame).IsEnabled = false;
			ClickTimer.Start();
			frame_MouseDown(1);
		}

		private void App2_frame_MouseEnter(object sender, MouseEventArgs e)
		{
		}

		private void App2_frame_MouseLeave(object sender, MouseEventArgs e)
		{
		}

		private void App2_frame_MouseDown(object sender, MouseButtonEventArgs e)
		{
			((UIElement)App2_frame).IsEnabled = false;
			ClickTimer.Start();
			frame_MouseDown(2);
		}

		private void App3_frame_MouseEnter(object sender, MouseEventArgs e)
		{
		}

		private void App3_frame_MouseLeave(object sender, MouseEventArgs e)
		{
		}

		private void App3_frame_MouseDown(object sender, MouseButtonEventArgs e)
		{
			((UIElement)App3_frame).IsEnabled = false;
			ClickTimer.Start();
			frame_MouseDown(3);
		}

		private void App4_frame_MouseEnter(object sender, MouseEventArgs e)
		{
		}

		private void App4_frame_MouseLeave(object sender, MouseEventArgs e)
		{
		}

		private void App4_frame_MouseDown(object sender, MouseButtonEventArgs e)
		{
			((UIElement)App4_frame).IsEnabled = false;
			ClickTimer.Start();
			frame_MouseDown(4);
		}

		private void Apps_FnKey_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
		{
			//IL_0004: Unknown result type (might be due to invalid IL or missing references)
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			point = ((MouseEventArgs)e).GetPosition((IInputElement)(object)this);
			if (point.Y < 100.0 && point.X > 213.0 && point.X < 864.0)
			{
				((Window)this).DragMove();
			}
		}

		private void UpdateUI()
		{
			if (!isFnKeyOn)
			{
				((UIElement)Apps_4).Visibility = (Visibility)1;
				((UIElement)Apps_4).IsEnabled = false;
				((UIElement)Apps_FnKey).Visibility = (Visibility)0;
				((UIElement)Apps_FnKey).IsEnabled = true;
				ReadPowerModeInsydeBuffer();
				switch (powerModeValue)
				{
				case 0:
					((ToggleButton)RB_Quite).IsChecked = true;
					break;
				case 1:
					((ToggleButton)RB_powerSaving).IsChecked = true;
					break;
				case 2:
					((ToggleButton)RB_performance).IsChecked = true;
					break;
				case 3:
					((ToggleButton)RB_Entertainment).IsChecked = true;
					break;
				default:
					((ToggleButton)RB_Entertainment).IsChecked = true;
					break;
				}
				isFnKeyOn = true;
			}
			else
			{
				((UIElement)Apps_4).Visibility = (Visibility)0;
				((UIElement)Apps_4).IsEnabled = true;
				((UIElement)Apps_FnKey).Visibility = (Visibility)1;
				((UIElement)Apps_FnKey).IsEnabled = false;
				ReadPowerModeInsydeBuffer();
				UpdatePowerModeIconPath();
				isFnKeyOn = false;
			}
		}

		private void RB_performance_Click(object sender, RoutedEventArgs e)
		{
			DebugLog.WriteDbgLog2Outlog("clevocc30^101^2");
			Mouse.OverrideCursor = Cursors.Wait;
			((UIElement)RB_Entertainment).IsEnabled = false;
			((UIElement)RB_performance).IsEnabled = false;
			((UIElement)RB_powerSaving).IsEnabled = false;
			((UIElement)RB_Quite).IsEnabled = false;
			LoadingTimer.Start();
		}

		private void RB_Entertainment_Click(object sender, RoutedEventArgs e)
		{
			DebugLog.WriteDbgLog2Outlog("clevocc30^101^3");
			Mouse.OverrideCursor = Cursors.Wait;
			((UIElement)RB_Entertainment).IsEnabled = false;
			((UIElement)RB_performance).IsEnabled = false;
			((UIElement)RB_powerSaving).IsEnabled = false;
			((UIElement)RB_Quite).IsEnabled = false;
			LoadingTimer.Start();
		}

		private void RB_powerSaving_Click(object sender, RoutedEventArgs e)
		{
			DebugLog.WriteDbgLog2Outlog("clevocc30^101^1");
			Mouse.OverrideCursor = Cursors.Wait;
			((UIElement)RB_Entertainment).IsEnabled = false;
			((UIElement)RB_performance).IsEnabled = false;
			((UIElement)RB_powerSaving).IsEnabled = false;
			((UIElement)RB_Quite).IsEnabled = false;
			LoadingTimer.Start();
		}

		private void RB_Quite_Click(object sender, RoutedEventArgs e)
		{
			DebugLog.WriteDbgLog2Outlog("clevocc30^101^0");
			Mouse.OverrideCursor = Cursors.Wait;
			((UIElement)RB_Entertainment).IsEnabled = false;
			((UIElement)RB_performance).IsEnabled = false;
			((UIElement)RB_powerSaving).IsEnabled = false;
			((UIElement)RB_Quite).IsEnabled = false;
			LoadingTimer.Start();
		}

		private void ReadPowerModeInsydeBuffer()
		{
			int num = -1;
			int num2 = 1;
			byte[] array = new byte[num2];
			int offset = 1;
			int page = 1;
			int num3 = DCHU.ReadAppSettings(page, offset, num2, ref array[0]);
			num = array[0];
			switch (num)
			{
			case 0:
				powerModeValue = 0;
				powerModeIconPath = "Image/ic_quite.png";
				break;
			case 1:
				powerModeValue = 1;
				powerModeIconPath = "Image/ic_power_saving.png";
				break;
			case 2:
				powerModeValue = 2;
				powerModeIconPath = "Image/ic_performance.png";
				break;
			case 3:
				powerModeValue = 3;
				powerModeIconPath = "Image/ic_entertainment.png";
				break;
			default:
				DebugLog.WriteDbgLog2Outlog("clovocc30, ReadPowerModeInsydeBuffer error, data=" + num);
				powerModeValue = 3;
				powerModeIconPath = "Image/ic_entertainment.png";
				break;
			}
		}

		private void UpdatePowerModeIconPath()
		{
			for (int i = 0; i < _appInfo.Count; i++)
			{
				if (_appInfo[i].AppURI.Contains("clevofnkey"))
				{
					_appInfo[i].AppIconPath = powerModeIconPath;
				}
			}
			InitAppInfo(_appInfo);
		}

		public int SetCC30_APP_Launch(int value)
		{
			int page = 1;
			int offset = 7;
			byte[] bytes = BitConverter.GetBytes(value);
			int length = 1;
			DCHU.WriteAppSettings(page, offset, length, bytes);
			return 1;
		}

		private void Apps_4_MouseMove(object sender, MouseEventArgs e)
		{
			//IL_0004: Unknown result type (might be due to invalid IL or missing references)
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			point = e.GetPosition((IInputElement)(object)this);
			if (point.Y < 100.0 && point.X > 213.0 && point.X < 864.0)
			{
				Mouse.OverrideCursor = Cursors.SizeAll;
			}
			else
			{
				Mouse.OverrideCursor = null;
			}
		}

		private async void frame_MouseDown(int v)
		{
			int arrayPosition = v - 1;
			if (_appInfo[arrayPosition].AppURI.Contains("clevofnkey"))
			{
				UpdateUI();
			}
			else if (_appInfo[arrayPosition].AppURI.Contains("clevocpu"))
			{
				byte[] buffer = BitConverter.GetBytes(1);
				DCHU.WriteAppSettings(6, 253, 1, buffer);
				Uri uri = new Uri(_appInfo[arrayPosition].AppURI);
				await Launcher.LaunchUriAsync(uri);
				ChangeFocus(_appInfo[v - 1].WindowName);
			}
			else
			{
				Uri uri2 = new Uri(_appInfo[arrayPosition].AppURI);
				await Launcher.LaunchUriAsync(uri2);
				ChangeFocus(_appInfo[v - 1].WindowName);
			}
		}

		private void Window_ContentRendered(object sender, EventArgs e)
		{
			((Window)this).Topmost = false;
		}

		private TextBlock NewTextBlockForToolTip(string text, int width)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Expected Obj, but got Unknown
			TextBlock val = new TextBlock();
			val.Text = text;
			val.FontSize = 19.0;
			val.FontFamily = new FontFamily("Arial");
			val.TextWrapping = (TextWrapping)2;
			val.Foreground = (Brush)(object)Brushes.Black;
			((FrameworkElement)val).HorizontalAlignment = (HorizontalAlignment)0;
			if (width != 0)
			{
				((FrameworkElement)val).Width = width;
			}
			return val;
		}

		[DllImport("user32.dll")]
		[return: MarshalAs(UnmanagedType.Bool)]
		private static extern bool SetForegroundWindow(IntPtr hWnd);

		[DllImport("user32.dll")]
		private static extern IntPtr FindWindow(string lp1, string lp2);

		private void ChangeFocus(string windowName)
		{
			IntPtr zero = IntPtr.Zero;
			Thread.Sleep(1000);
			zero = FindWindow(null, windowName);
			SetForegroundWindow(zero);
		}

		private void BTN_back_Click(object sender, RoutedEventArgs e)
		{
			UpdateUI();
		}

		private void Window_Closing(object sender, CancelEventArgs e)
		{
			SetReadXTUInfo(0);
			SetCC30_APP_Launch(0);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
		public void InitializeComponent()
		{
			if (!_contentLoaded)
			{
				_contentLoaded = true;
				Uri uri = new Uri("/ControlCenter30;component/page_4apps.xaml", UriKind.Relative);
				Application.LoadComponent((object)this, uri);
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
		[EditorBrowsable(EditorBrowsableState.Never)]
		void IComponentConnector.Connect(int connectionId, object target)
		{
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f7: Expected Obj, but got Unknown
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_010e: Expected Obj, but got Unknown
			//IL_011c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0126: Expected Obj, but got Unknown
			//IL_012e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0138: Expected Obj, but got Unknown
			//IL_013f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0149: Expected Obj, but got Unknown
			//IL_0150: Unknown result type (might be due to invalid IL or missing references)
			//IL_015a: Expected Obj, but got Unknown
			//IL_0161: Unknown result type (might be due to invalid IL or missing references)
			//IL_016b: Expected Obj, but got Unknown
			//IL_0172: Unknown result type (might be due to invalid IL or missing references)
			//IL_017c: Expected Obj, but got Unknown
			//IL_0183: Unknown result type (might be due to invalid IL or missing references)
			//IL_018d: Expected Obj, but got Unknown
			//IL_0194: Unknown result type (might be due to invalid IL or missing references)
			//IL_019e: Expected Obj, but got Unknown
			//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01af: Expected Obj, but got Unknown
			//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c0: Expected Obj, but got Unknown
			//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d1: Expected Obj, but got Unknown
			//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e2: Expected Obj, but got Unknown
			//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f3: Expected Obj, but got Unknown
			//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_0204: Expected Obj, but got Unknown
			//IL_020b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0215: Expected Obj, but got Unknown
			//IL_021c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0226: Expected Obj, but got Unknown
			//IL_022d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0237: Expected Obj, but got Unknown
			//IL_023e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0248: Expected Obj, but got Unknown
			//IL_024f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0259: Expected Obj, but got Unknown
			//IL_0260: Unknown result type (might be due to invalid IL or missing references)
			//IL_026a: Expected Obj, but got Unknown
			//IL_0277: Unknown result type (might be due to invalid IL or missing references)
			//IL_0281: Expected Obj, but got Unknown
			//IL_028f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0299: Expected Obj, but got Unknown
			//IL_02a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b1: Expected Obj, but got Unknown
			//IL_02b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c3: Expected Obj, but got Unknown
			//IL_02ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d4: Expected Obj, but got Unknown
			//IL_02e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_02eb: Expected Obj, but got Unknown
			//IL_02f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0303: Expected Obj, but got Unknown
			//IL_0311: Unknown result type (might be due to invalid IL or missing references)
			//IL_031b: Expected Obj, but got Unknown
			//IL_0323: Unknown result type (might be due to invalid IL or missing references)
			//IL_032d: Expected Obj, but got Unknown
			//IL_0334: Unknown result type (might be due to invalid IL or missing references)
			//IL_033e: Expected Obj, but got Unknown
			//IL_034b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0355: Expected Obj, but got Unknown
			//IL_0363: Unknown result type (might be due to invalid IL or missing references)
			//IL_036d: Expected Obj, but got Unknown
			//IL_037b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0385: Expected Obj, but got Unknown
			//IL_038d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0397: Expected Obj, but got Unknown
			//IL_039e: Unknown result type (might be due to invalid IL or missing references)
			//IL_03a8: Expected Obj, but got Unknown
			//IL_03b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_03bf: Expected Obj, but got Unknown
			//IL_03cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_03d7: Expected Obj, but got Unknown
			//IL_03e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_03ef: Expected Obj, but got Unknown
			//IL_03f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0401: Expected Obj, but got Unknown
			//IL_0408: Unknown result type (might be due to invalid IL or missing references)
			//IL_0412: Expected Obj, but got Unknown
			//IL_041f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0429: Expected Obj, but got Unknown
			//IL_0431: Unknown result type (might be due to invalid IL or missing references)
			//IL_043b: Expected Obj, but got Unknown
			//IL_0448: Unknown result type (might be due to invalid IL or missing references)
			//IL_0452: Expected Obj, but got Unknown
			//IL_045a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0464: Expected Obj, but got Unknown
			//IL_0471: Unknown result type (might be due to invalid IL or missing references)
			//IL_047b: Expected Obj, but got Unknown
			//IL_0483: Unknown result type (might be due to invalid IL or missing references)
			//IL_048d: Expected Obj, but got Unknown
			//IL_0494: Unknown result type (might be due to invalid IL or missing references)
			//IL_049e: Expected Obj, but got Unknown
			//IL_04a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_04af: Expected Obj, but got Unknown
			//IL_04bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_04c6: Expected Obj, but got Unknown
			//IL_04ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_04d8: Expected Obj, but got Unknown
			//IL_04e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_04ef: Expected Obj, but got Unknown
			//IL_04f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0501: Expected Obj, but got Unknown
			//IL_050e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0518: Expected Obj, but got Unknown
			//IL_0520: Unknown result type (might be due to invalid IL or missing references)
			//IL_052a: Expected Obj, but got Unknown
			//IL_0537: Unknown result type (might be due to invalid IL or missing references)
			//IL_0541: Expected Obj, but got Unknown
			//IL_0549: Unknown result type (might be due to invalid IL or missing references)
			//IL_0553: Expected Obj, but got Unknown
			//IL_0557: Unknown result type (might be due to invalid IL or missing references)
			//IL_0561: Expected Obj, but got Unknown
			//IL_056e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0578: Expected Obj, but got Unknown
			//IL_057d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0587: Expected Obj, but got Unknown
			//IL_0594: Unknown result type (might be due to invalid IL or missing references)
			//IL_059e: Expected Obj, but got Unknown
			//IL_05a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_05ad: Expected Obj, but got Unknown
			//IL_05ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_05c4: Expected Obj, but got Unknown
			switch (connectionId)
			{
			case 1:
				((Window)(Page_4Apps)target).ContentRendered += Window_ContentRendered;
				((Window)(Page_4Apps)target).Closing += Window_Closing;
				break;
			case 2:
				Apps_4 = (Canvas)target;
				((UIElement)Apps_4).MouseLeftButtonDown += Apps4_MouseLeftButtonDown;
				((UIElement)Apps_4).MouseMove += Apps_4_MouseMove;
				break;
			case 3:
				Apps_4_bg = (ImageBrush)target;
				break;
			case 4:
				Title_name = (Image)target;
				break;
			case 5:
				App1 = (Image)target;
				break;
			case 6:
				App2 = (Image)target;
				break;
			case 7:
				App3 = (Image)target;
				break;
			case 8:
				App4 = (Image)target;
				break;
			case 9:
				App1_label = (TextBox)target;
				break;
			case 10:
				App2_label = (TextBox)target;
				break;
			case 11:
				App3_label = (TextBox)target;
				break;
			case 12:
				App4_label = (TextBox)target;
				break;
			case 13:
				App1_frame_bg = (Image)target;
				break;
			case 14:
				App2_frame_bg = (Image)target;
				break;
			case 15:
				App3_frame_bg = (Image)target;
				break;
			case 16:
				App4_frame_bg = (Image)target;
				break;
			case 17:
				App1_Description = (TextBox)target;
				break;
			case 18:
				App2_Description = (TextBox)target;
				break;
			case 19:
				App3_Description = (TextBox)target;
				break;
			case 20:
				App4_Description = (TextBox)target;
				break;
			case 21:
				App1_frame = (Image)target;
				((UIElement)App1_frame).MouseEnter += App1_frame_MouseEnter;
				((UIElement)App1_frame).MouseLeave += App1_frame_MouseLeave;
				((UIElement)App1_frame).MouseDown += App1_frame_MouseDown;
				break;
			case 22:
				App1_Tooltip = (TextBlock)target;
				break;
			case 23:
				App2_frame = (Image)target;
				((UIElement)App2_frame).MouseEnter += App2_frame_MouseEnter;
				((UIElement)App2_frame).MouseLeave += App2_frame_MouseLeave;
				((UIElement)App2_frame).MouseDown += App2_frame_MouseDown;
				break;
			case 24:
				App2_Tooltip = (TextBlock)target;
				break;
			case 25:
				App3_frame = (Image)target;
				((UIElement)App3_frame).MouseEnter += App3_frame_MouseEnter;
				((UIElement)App3_frame).MouseLeave += App3_frame_MouseLeave;
				((UIElement)App3_frame).MouseDown += App3_frame_MouseDown;
				break;
			case 26:
				App3_Tooltip = (TextBlock)target;
				break;
			case 27:
				App4_frame = (Image)target;
				((UIElement)App4_frame).MouseEnter += App4_frame_MouseEnter;
				((UIElement)App4_frame).MouseLeave += App4_frame_MouseLeave;
				((UIElement)App4_frame).MouseDown += App4_frame_MouseDown;
				break;
			case 28:
				App4_Tooltip = (TextBlock)target;
				break;
			case 29:
				BTN_close = (Button)target;
				((ButtonBase)BTN_close).Click += Button_Click_Close;
				break;
			case 30:
				BTN_min = (Button)target;
				((ButtonBase)BTN_min).Click += Button_Click_Minimize;
				break;
			case 31:
				Apps_FnKey = (Canvas)target;
				((UIElement)Apps_FnKey).MouseLeftButtonDown += Apps_FnKey_MouseLeftButtonDown;
				break;
			case 32:
				Apps_4_bg_powermode = (ImageBrush)target;
				break;
			case 33:
				bg_system_layer3 = (Image)target;
				break;
			case 34:
				RB_performance = (RadioButton)target;
				((ButtonBase)RB_performance).Click += RB_performance_Click;
				break;
			case 35:
				RB_Entertainment = (RadioButton)target;
				((ButtonBase)RB_Entertainment).Click += RB_Entertainment_Click;
				break;
			case 36:
				RB_powerSaving = (RadioButton)target;
				((ButtonBase)RB_powerSaving).Click += RB_powerSaving_Click;
				break;
			case 37:
				RB_Quite = (RadioButton)target;
				((ButtonBase)RB_Quite).Click += RB_Quite_Click;
				break;
			case 38:
				labelBack = (Label)target;
				break;
			case 39:
				BTN_close_Copy = (Button)target;
				((ButtonBase)BTN_close_Copy).Click += Button_Click_Close;
				break;
			case 40:
				BTN_min_Copy = (Button)target;
				((ButtonBase)BTN_min_Copy).Click += Button_Click_Minimize;
				break;
			case 41:
				BTN_back = (Button)target;
				((ButtonBase)BTN_back).Click += BTN_back_Click;
				break;
			default:
				_contentLoaded = true;
				break;
			}
		}
	}
	public class Page_6Apps : Window, IComponentConnector
	{
		private enum UWPDescriptDirection
		{
			Top = 1,
			Bottom,
			Left,
			Right
		}

		private ArrayList supportArray = new ArrayList();

		private List<AppInfo> _appInfo = new List<AppInfo>();

		private bool isFnKeyOn = false;

		private string powerModeIconPath = "Image/ic_Entertainment_disable.png";

		private int powerModeValue = 3;

		private EventLog inlog;

		private EventLog outlog;

		private DispatcherTimer LoadingTimer = new DispatcherTimer();

		private DispatcherTimer ClickTimer = new DispatcherTimer();

		public EventHandler CloseUI;

		public EventHandler ReadPowerFromInsydeBuffer;

		public EventHandler MultiLanguageUpdate;

		private language lang = language.Instance;

		private Point point;

		internal Canvas Apps_6;

		internal ImageBrush Apps_6_bg;

		internal Image Title_name;

		internal Image App1;

		internal Image App2;

		internal Image App3;

		internal Image App4;

		internal Image App5;

		internal Image App6;

		internal TextBox App1_label;

		internal TextBox App2_label;

		internal TextBox App3_label;

		internal TextBox App4_label;

		internal TextBox App5_label;

		internal TextBox App6_label;

		internal Image App1_frame_bg;

		internal Image App2_frame_bg;

		internal Image App3_frame_bg;

		internal Image App4_frame_bg;

		internal Image App5_frame_bg;

		internal Image App6_frame_bg;

		internal TextBox App1_Description;

		internal TextBox App2_Description;

		internal TextBox App3_Description;

		internal TextBox App4_Description;

		internal TextBox App5_Description;

		internal TextBox App6_Description;

		internal Image App1_frame;

		internal TextBlock App1_Tooltip;

		internal Image App2_frame;

		internal TextBlock App2_Tooltip;

		internal Image App3_frame;

		internal TextBlock App3_Tooltip;

		internal Image App4_frame;

		internal TextBlock App4_Tooltip;

		internal Image App5_frame;

		internal TextBlock App5_Tooltip;

		internal Image App6_frame;

		internal TextBlock App6_Tooltip;

		internal Button BTN_close;

		internal Button BTN_min;

		internal Canvas Apps_FnKey;

		internal ImageBrush Apps_6_bg_powermode;

		internal Image bg_system_layer3;

		internal RadioButton RB_performance;

		internal RadioButton RB_Entertainment;

		internal RadioButton RB_powerSaving;

		internal RadioButton RB_Quite;

		internal Label labelBack;

		internal Button BTN_close_Copy;

		internal Button BTN_min_Copy;

		internal Button BTN_back;

		private bool _contentLoaded;

		[DllImport("kernel32", CharSet = CharSet.Unicode)]
		public static extern int GetPrivateProfileString(string section, string key, string def, StringBuilder retStr, int bufferSize, string filePath);

		public Page_6Apps(ArrayList _supportArray)
		{
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Expected Obj, but got Unknown
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Expected Obj, but got Unknown
			ReadPowerModeInsydeBuffer();
			supportArray = _supportArray;
			GetAllAppInfo(supportArray);
			InitializeComponent();
			LoadMultiLang();
			InitAppInfo(_appInfo);
			CenterWindowOnScreen();
			InitialEventLog();
			LoadingTimer.Interval = TimeSpan.FromMilliseconds(500.0);
			LoadingTimer.Tick += Loading_Tick;
			ClickTimer.Interval = TimeSpan.FromMilliseconds(300.0);
			ClickTimer.Tick += Click_Tick;
			CloseUI = (EventHandler)Delegate.Combine(CloseUI, new EventHandler(ClosingUIEvent));
			ReadPowerFromInsydeBuffer = (EventHandler)Delegate.Combine(ReadPowerFromInsydeBuffer, new EventHandler(ReadPowerModeInsydeBuffer));
			MultiLanguageUpdate = (EventHandler)Delegate.Combine(MultiLanguageUpdate, new EventHandler(UpdateMultiLanguageEvent));
			SetSkinColor();
			DisableTooltipsForEPSON();
		}

		private void DisableTooltipsForEPSON()
		{
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Expected Obj, but got Unknown
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Expected Obj, but got Unknown
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Expected Obj, but got Unknown
			byte[] wMIPackage = DCHU.GetWMIPackage(17);
			byte b = wMIPackage[2];
			if (b != 5)
			{
				return;
			}
			Style val = new Style(typeof(ToolTip));
			((Collection<SetterBase>)(object)val.Setters).Add((SetterBase)new Setter(UIElement.VisibilityProperty, (object)(Visibility)1));
			val.Seal();
			foreach (FrameworkElement child in ((Panel)Apps_6).Children)
			{
				FrameworkElement val2 = child;
				val2.Resources.Add((object)typeof(ToolTip), (object)val);
			}
		}

		private void SetSkinColor()
		{
			//IL_0172: Unknown result type (might be due to invalid IL or missing references)
			//IL_0177: Unknown result type (might be due to invalid IL or missing references)
			//IL_0179: Unknown result type (might be due to invalid IL or missing references)
			//IL_017b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0182: Expected Obj, but got Unknown
			//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b7: Expected Obj, but got Unknown
			//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01db: Expected Obj, but got Unknown
			byte[] wMIPackage = DCHU.GetWMIPackage(17);
			byte b = wMIPackage[3];
			byte b2 = wMIPackage[4];
			byte b3 = wMIPackage[5];
			if (b != 0 || b2 != 0 || b3 != 0)
			{
				CustomSkinColor.SetCustomSkinColor(b, b2, b3);
				Apps_6_bg.ImageSource = (ImageSource)(object)CustomSkinColor.SetImageName("bg_main_layer2.png");
				App1_frame_bg.Source = (ImageSource)(object)CustomSkinColor.SetImageName("btn_frame_small.png");
				App2_frame_bg.Source = (ImageSource)(object)CustomSkinColor.SetImageName("btn_frame_small.png");
				App3_frame_bg.Source = (ImageSource)(object)CustomSkinColor.SetImageName("btn_frame_small.png");
				App4_frame_bg.Source = (ImageSource)(object)CustomSkinColor.SetImageName("btn_frame_long.png");
				App5_frame_bg.Source = (ImageSource)(object)CustomSkinColor.SetImageName("btn_frame_long.png");
				App6_frame_bg.Source = (ImageSource)(object)CustomSkinColor.SetImageName("btn_frame_small.png");
				App1_frame.Source = (ImageSource)(object)CustomSkinColor.SetImageName("btn_frame_small.png");
				App2_frame.Source = (ImageSource)(object)CustomSkinColor.SetImageName("btn_frame_small.png");
				App3_frame.Source = (ImageSource)(object)CustomSkinColor.SetImageName("btn_frame_small.png");
				App4_frame.Source = (ImageSource)(object)CustomSkinColor.SetImageName("btn_frame_long.png");
				App5_frame.Source = (ImageSource)(object)CustomSkinColor.SetImageName("btn_frame_long.png");
				App6_frame.Source = (ImageSource)(object)CustomSkinColor.SetImageName("btn_frame_small.png");
				Apps_6_bg_powermode.ImageSource = (ImageSource)(object)CustomSkinColor.SetImageName("bg_main_layer2.png");
				Color val = Color.FromArgb(byte.MaxValue, b, b2, b3);
				Brush background = (Brush)new SolidColorBrush(val);
				((Control)BTN_close).Background = background;
				SMBIOS sMBIOS = new SMBIOS();
				string family = sMBIOS.System.Family;
				BitmapImage source = new BitmapImage(new Uri("Image/title.png", UriKind.Relative));
				if (family.Contains("AORUS"))
				{
					source = new BitmapImage(new Uri("Image/title_AORUS.png", UriKind.Relative));
				}
				Title_name.Source = (ImageSource)(object)source;
			}
		}

		private void Click_Tick(object sender, EventArgs e)
		{
			((UIElement)App1_frame).IsEnabled = true;
			((UIElement)App2_frame).IsEnabled = true;
			((UIElement)App3_frame).IsEnabled = true;
			((UIElement)App4_frame).IsEnabled = true;
			((UIElement)App5_frame).IsEnabled = true;
			((UIElement)App6_frame).IsEnabled = true;
			ClickTimer.Stop();
		}

		private void Loading_Tick(object sender, EventArgs e)
		{
			((UIElement)RB_Entertainment).IsEnabled = true;
			((UIElement)RB_performance).IsEnabled = true;
			((UIElement)RB_powerSaving).IsEnabled = true;
			((UIElement)RB_Quite).IsEnabled = true;
			Mouse.OverrideCursor = null;
			LoadingTimer.Stop();
		}

		private void LoadMultiLang()
		{
			((ContentControl)RB_performance).Content = lang.TranslationLanguage("_Performance");
			((ContentControl)RB_Entertainment).Content = lang.TranslationLanguage("_Entertainment");
			((ContentControl)RB_powerSaving).Content = lang.TranslationLanguage("_PowerSaving");
			((ContentControl)RB_Quite).Content = lang.TranslationLanguage("_Quiet");
			((ContentControl)labelBack).Content = lang.TranslationLanguage("_Back");
			((FrameworkElement)RB_performance).ToolTip = NewTextBlockForToolTip(lang.TranslationLanguage("_PerformanceSummary"), 300);
			((FrameworkElement)RB_Entertainment).ToolTip = NewTextBlockForToolTip(lang.TranslationLanguage("_EntertainmentSummary"), 300);
			((FrameworkElement)RB_powerSaving).ToolTip = NewTextBlockForToolTip(lang.TranslationLanguage("_PowerSavingSummary"), 0);
			((FrameworkElement)RB_Quite).ToolTip = NewTextBlockForToolTip(lang.TranslationLanguage("_QuiteSummary"), 300);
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
			if (((string)param).Contains("clevofnkey^202") || ((string)param).Contains("Set PowerMode:"))
			{
				DebugLog.WriteDbgLog2Outlog("CC3.0, Received 202");
				ReadPowerFromInsydeBuffer?.Invoke(null, null);
			}
			else if (((string)param).Contains("clevofnkey^204"))
			{
				CloseUI?.Invoke(null, null);
			}
			else if (((string)param).Contains("clevofnkey^102"))
			{
				MultiLanguageUpdate?.Invoke(null, null);
			}
		}

		private void UpdateMultiLanguageEvent(object sender, EventArgs e)
		{
			((DispatcherObject)this).Dispatcher.BeginInvoke((Delegate)(Action)(() =>
			{
				_appInfo.Clear();
				GetAllAppInfo(supportArray);
				InitAppInfo(_appInfo);
				LoadMultiLang();
			}), Array.Empty<object>());
		}

		public void ClosingUIEvent(object sender, EventArgs e)
		{
			((DispatcherObject)this).Dispatcher.BeginInvoke((Delegate)(Action)(() =>
			{
				SetReadXTUInfo(0);
				SetCC30_APP_Launch(0);
				Environment.Exit(Environment.ExitCode);
			}), Array.Empty<object>());
		}

		public void ReadPowerModeInsydeBuffer(object sender, EventArgs e)
		{
			((DispatcherObject)this).Dispatcher.BeginInvoke((Delegate)(Action)(() =>
			{
				ReadPowerModeInsydeBuffer();
				UpdatePowerModeIconPath();
				switch (powerModeValue)
				{
				case 0:
					((ToggleButton)RB_Quite).IsChecked = true;
					break;
				case 1:
					((ToggleButton)RB_powerSaving).IsChecked = true;
					break;
				case 2:
					((ToggleButton)RB_performance).IsChecked = true;
					break;
				case 3:
					((ToggleButton)RB_Entertainment).IsChecked = true;
					break;
				default:
					((ToggleButton)RB_Entertainment).IsChecked = true;
					break;
				}
			}), Array.Empty<object>());
		}

		private void CenterWindowOnScreen()
		{
			double primaryScreenWidth = SystemParameters.PrimaryScreenWidth;
			double primaryScreenHeight = SystemParameters.PrimaryScreenHeight;
			double width = ((FrameworkElement)this).Width;
			double height = ((FrameworkElement)this).Height;
			((Window)this).Left = primaryScreenWidth / 2.0 - width / 2.0;
			((Window)this).Top = primaryScreenHeight / 2.0 - height / 2.0;
		}

		private void GetAllAppInfo(ArrayList supportArray)
		{
			int num = 0;
			for (int i = 0; i < supportArray.Count; i++)
			{
				if (supportArray[i].Equals(1))
				{
					string[] strAppInfo = new string[5] { "", "", "", "", "" };
					AllApp(i, ref strAppInfo);
					num++;
					AppInfo appInfo = new AppInfo();
					appInfo.AppInfoIndex = num;
					appInfo.AppLabel = strAppInfo[0];
					appInfo.AppIconPath = strAppInfo[1];
					appInfo.AppDescription = strAppInfo[2];
					appInfo.AppURI = strAppInfo[3];
					appInfo.WindowName = strAppInfo[4];
					_appInfo.Add(appInfo);
				}
			}
		}

		private void AllApp(int appArrayPos, ref string[] strAppInfo)
		{
			switch (appArrayPos)
			{
			case 0:
				strAppInfo[0] = "Power Modes";
				strAppInfo[1] = powerModeIconPath;
				strAppInfo[2] = lang.TranslationLanguage("_PowerModesSummary");
				strAppInfo[3] = "clevofnkey:";
				strAppInfo[4] = "";
				break;
			case 1:
				strAppInfo[0] = "Flexikey";
				strAppInfo[1] = "Image/ic_flexikey.png";
				strAppInfo[2] = lang.TranslationLanguage("_FlexikeySummary");
				strAppInfo[3] = "clevoflexikey:";
				strAppInfo[4] = "ControlCenter";
				break;
			case 2:
				strAppInfo[0] = "Flexiaccess";
				strAppInfo[1] = "Image/ic_flexiaccess.png";
				strAppInfo[2] = lang.TranslationLanguage("_FA20Summary");
				strAppInfo[3] = "clevofa:";
				strAppInfo[4] = "FlexiAccess";
				break;
			case 3:
				strAppInfo[0] = "LED Keyboard";
				strAppInfo[1] = "Image/ic_led.png";
				strAppInfo[2] = lang.TranslationLanguage("_LEDKeyboardSummary");
				strAppInfo[3] = "clevoperkey:";
				strAppInfo[4] = "LED Keyboard Setting";
				break;
			case 4:
				strAppInfo[0] = "LED Keyboard";
				strAppInfo[1] = "Image/ic_led.png";
				strAppInfo[2] = lang.TranslationLanguage("_LEDKeyboardSummary");
				strAppInfo[3] = "clevokeyboard:";
				strAppInfo[4] = "LED Keyboard Setting";
				break;
			case 5:
				strAppInfo[0] = "GPU Overclocking";
				strAppInfo[1] = "Image/ic_gpu.png";
				strAppInfo[2] = lang.TranslationLanguage("_GPUSummary");
				strAppInfo[3] = "clevogpu:";
				strAppInfo[4] = "GPU Overclocking";
				break;
			case 6:
				strAppInfo[0] = "CPU Overclocking";
				strAppInfo[1] = "Image/ic_cpu.png";
				strAppInfo[2] = lang.TranslationLanguage("_CPUSummary");
				strAppInfo[3] = "clevocpu:";
				strAppInfo[4] = "CPU OverClocking";
				break;
			case 7:
				strAppInfo[0] = "FAN Speed Control";
				strAppInfo[1] = "Image/ic_fan.png";
				strAppInfo[2] = lang.TranslationLanguage("_FANSummary");
				strAppInfo[3] = "clevofan:";
				strAppInfo[4] = "Fan Speed Setting";
				break;
			case 8:
				strAppInfo[0] = "Energy Save";
				strAppInfo[1] = "Image/ic_energy_save_utility_300x300.png";
				strAppInfo[2] = lang.TranslationLanguage("_EnergySaveSummary");
				strAppInfo[3] = "clevoenergy:";
				strAppInfo[4] = "Energy Save";
				break;
			case 9:
				strAppInfo[0] = "Battery Utility";
				strAppInfo[1] = "Image/ic_battery_utility_300x300.png";
				strAppInfo[2] = lang.TranslationLanguage("_BatteryUtilitySummary");
				strAppInfo[3] = "clevobattery:";
				strAppInfo[4] = "Battery Utility";
				break;
			default:
				strAppInfo = null;
				break;
			}
		}

		private void InitAppInfo(List<AppInfo> _appInfo)
		{
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Expected Obj, but got Unknown
			for (int i = 0; i < _appInfo.Count; i++)
			{
				BitmapImage source = new BitmapImage(new Uri(_appInfo[i].AppIconPath, UriKind.Relative));
				switch (i)
				{
				case 0:
					((UIElement)App1_frame).IsEnabled = true;
					App1.Source = (ImageSource)(object)source;
					App1_Description.Text = _appInfo[i].AppDescription;
					App1_label.Text = _appInfo[i].AppLabel;
					App1_Tooltip.Text = _appInfo[i].AppDescription;
					break;
				case 1:
					((UIElement)App2_frame).IsEnabled = true;
					App2.Source = (ImageSource)(object)source;
					App2_Description.Text = _appInfo[i].AppDescription;
					App2_label.Text = _appInfo[i].AppLabel;
					App2_Tooltip.Text = _appInfo[i].AppDescription;
					break;
				case 2:
					((UIElement)App3_frame).IsEnabled = true;
					App3.Source = (ImageSource)(object)source;
					App3_Description.Text = _appInfo[i].AppDescription;
					App3_label.Text = _appInfo[i].AppLabel;
					App3_Tooltip.Text = _appInfo[i].AppDescription;
					break;
				case 3:
					((UIElement)App4_frame).IsEnabled = true;
					App4.Source = (ImageSource)(object)source;
					App4_Description.Text = _appInfo[i].AppDescription;
					App4_label.Text = _appInfo[i].AppLabel;
					App4_Tooltip.Text = _appInfo[i].AppDescription;
					break;
				case 4:
					((UIElement)App5_frame).IsEnabled = true;
					App5.Source = (ImageSource)(object)source;
					App5_Description.Text = _appInfo[i].AppDescription;
					App5_label.Text = _appInfo[i].AppLabel;
					App5_Tooltip.Text = _appInfo[i].AppDescription;
					break;
				case 5:
					((UIElement)App6_frame).IsEnabled = true;
					App6.Source = (ImageSource)(object)source;
					App6_Description.Text = _appInfo[i].AppDescription;
					App6_label.Text = _appInfo[i].AppLabel;
					App6_Tooltip.Text = _appInfo[i].AppDescription;
					break;
				}
			}
		}

		private void Button_Click_Close(object sender, RoutedEventArgs e)
		{
			SetReadXTUInfo(0);
			SetCC30_APP_Launch(0);
			((Window)this).Close();
		}

		private void SetReadXTUInfo(int v)
		{
			byte[] bytes = BitConverter.GetBytes(v);
			DCHU.WriteAppSettings(6, 253, 1, bytes);
		}

		private void Button_Click_Minimize(object sender, RoutedEventArgs e)
		{
			((Window)this).WindowState = (WindowState)1;
		}

		private void Apps_6_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
		{
			//IL_0004: Unknown result type (might be due to invalid IL or missing references)
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			point = ((MouseEventArgs)e).GetPosition((IInputElement)(object)this);
			if (point.Y < 100.0 && point.X > 213.0 && point.X < 864.0)
			{
				((Window)this).DragMove();
			}
		}

		private void App1_frame_MouseEnter(object sender, MouseEventArgs e)
		{
		}

		private void App1_frame_MouseLeave(object sender, MouseEventArgs e)
		{
		}

		private void App1_frame_MouseDown(object sender, MouseButtonEventArgs e)
		{
			((UIElement)App1_frame).IsEnabled = false;
			ClickTimer.Start();
			frame_MouseDown(1);
		}

		private void App2_frame_MouseEnter(object sender, MouseEventArgs e)
		{
		}

		private void App2_frame_MouseLeave(object sender, MouseEventArgs e)
		{
		}

		private void App2_frame_MouseDown(object sender, MouseButtonEventArgs e)
		{
			((UIElement)App2_frame).IsEnabled = false;
			ClickTimer.Start();
			frame_MouseDown(2);
		}

		private void App3_frame_MouseEnter(object sender, MouseEventArgs e)
		{
		}

		private void App3_frame_MouseLeave(object sender, MouseEventArgs e)
		{
		}

		private void App3_frame_MouseDown(object sender, MouseButtonEventArgs e)
		{
			((UIElement)App3_frame).IsEnabled = false;
			ClickTimer.Start();
			frame_MouseDown(3);
		}

		private void App4_frame_MouseEnter(object sender, MouseEventArgs e)
		{
		}

		private void App4_frame_MouseLeave(object sender, MouseEventArgs e)
		{
		}

		private void App4_frame_MouseDown(object sender, MouseButtonEventArgs e)
		{
			((UIElement)App4_frame).IsEnabled = false;
			ClickTimer.Start();
			frame_MouseDown(4);
		}

		private void App5_frame_MouseEnter(object sender, MouseEventArgs e)
		{
		}

		private void App5_frame_MouseLeave(object sender, MouseEventArgs e)
		{
		}

		private void App5_frame_MouseDown(object sender, MouseButtonEventArgs e)
		{
			((UIElement)App5_frame).IsEnabled = false;
			ClickTimer.Start();
			frame_MouseDown(5);
		}

		private void App6_frame_MouseEnter(object sender, MouseEventArgs e)
		{
		}

		private void App6_frame_MouseLeave(object sender, MouseEventArgs e)
		{
		}

		private void App6_frame_MouseDown(object sender, MouseButtonEventArgs e)
		{
			((UIElement)App6_frame).IsEnabled = false;
			ClickTimer.Start();
			frame_MouseDown(6);
		}

		private void Apps_FnKey_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
		{
			//IL_0004: Unknown result type (might be due to invalid IL or missing references)
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			point = ((MouseEventArgs)e).GetPosition((IInputElement)(object)this);
			if (point.Y < 100.0 && point.X > 213.0 && point.X < 864.0)
			{
				((Window)this).DragMove();
			}
		}

		private void UpdateUI()
		{
			if (!isFnKeyOn)
			{
				((UIElement)Apps_6).Visibility = (Visibility)1;
				((UIElement)Apps_6).IsEnabled = false;
				((UIElement)Apps_FnKey).Visibility = (Visibility)0;
				((UIElement)Apps_FnKey).IsEnabled = true;
				ReadPowerModeInsydeBuffer();
				switch (powerModeValue)
				{
				case 0:
					((ToggleButton)RB_Quite).IsChecked = true;
					break;
				case 1:
					((ToggleButton)RB_powerSaving).IsChecked = true;
					break;
				case 2:
					((ToggleButton)RB_performance).IsChecked = true;
					break;
				case 3:
					((ToggleButton)RB_Entertainment).IsChecked = true;
					break;
				default:
					((ToggleButton)RB_Entertainment).IsChecked = true;
					break;
				}
				isFnKeyOn = true;
			}
			else
			{
				((UIElement)Apps_6).Visibility = (Visibility)0;
				((UIElement)Apps_6).IsEnabled = true;
				((UIElement)Apps_FnKey).Visibility = (Visibility)1;
				((UIElement)Apps_FnKey).IsEnabled = false;
				ReadPowerModeInsydeBuffer();
				UpdatePowerModeIconPath();
				isFnKeyOn = false;
			}
		}

		private void RB_performance_Click(object sender, RoutedEventArgs e)
		{
			DebugLog.WriteDbgLog2Outlog("clevocc30^101^2");
			Mouse.OverrideCursor = Cursors.Wait;
			((UIElement)RB_Entertainment).IsEnabled = false;
			((UIElement)RB_performance).IsEnabled = false;
			((UIElement)RB_powerSaving).IsEnabled = false;
			((UIElement)RB_Quite).IsEnabled = false;
			LoadingTimer.Start();
		}

		private void RB_Entertainment_Click(object sender, RoutedEventArgs e)
		{
			DebugLog.WriteDbgLog2Outlog("clevocc30^101^3");
			Mouse.OverrideCursor = Cursors.Wait;
			((UIElement)RB_Entertainment).IsEnabled = false;
			((UIElement)RB_performance).IsEnabled = false;
			((UIElement)RB_powerSaving).IsEnabled = false;
			((UIElement)RB_Quite).IsEnabled = false;
			LoadingTimer.Start();
		}

		private void RB_powerSaving_Click(object sender, RoutedEventArgs e)
		{
			DebugLog.WriteDbgLog2Outlog("clevocc30^101^1");
			Mouse.OverrideCursor = Cursors.Wait;
			((UIElement)RB_Entertainment).IsEnabled = false;
			((UIElement)RB_performance).IsEnabled = false;
			((UIElement)RB_powerSaving).IsEnabled = false;
			((UIElement)RB_Quite).IsEnabled = false;
			LoadingTimer.Start();
		}

		private void RB_Quite_Click(object sender, RoutedEventArgs e)
		{
			DebugLog.WriteDbgLog2Outlog("clevocc30^101^0");
			Mouse.OverrideCursor = Cursors.Wait;
			((UIElement)RB_Entertainment).IsEnabled = false;
			((UIElement)RB_performance).IsEnabled = false;
			((UIElement)RB_powerSaving).IsEnabled = false;
			((UIElement)RB_Quite).IsEnabled = false;
			LoadingTimer.Start();
		}

		private void ReadPowerModeInsydeBuffer()
		{
			int num = -1;
			int num2 = 1;
			byte[] array = new byte[num2];
			int offset = 1;
			int page = 1;
			int num3 = DCHU.ReadAppSettings(page, offset, num2, ref array[0]);
			num = array[0];
			switch (num)
			{
			case 0:
				powerModeValue = 0;
				powerModeIconPath = "Image/ic_quite.png";
				break;
			case 1:
				powerModeValue = 1;
				powerModeIconPath = "Image/ic_power_saving.png";
				break;
			case 2:
				powerModeValue = 2;
				powerModeIconPath = "Image/ic_performance.png";
				break;
			case 3:
				powerModeValue = 3;
				powerModeIconPath = "Image/ic_entertainment.png";
				break;
			default:
				DebugLog.WriteDbgLog2Outlog("clovocc30, ReadPowerModeInsydeBuffer error, data=" + num);
				powerModeValue = 3;
				powerModeIconPath = "Image/ic_entertainment.png";
				break;
			}
		}

		private void UpdatePowerModeIconPath()
		{
			for (int i = 0; i < _appInfo.Count; i++)
			{
				if (_appInfo[i].AppURI.Contains("clevofnkey"))
				{
					_appInfo[i].AppIconPath = powerModeIconPath;
				}
			}
			InitAppInfo(_appInfo);
		}

		public int SetCC30_APP_Launch(int value)
		{
			int page = 1;
			int offset = 7;
			byte[] bytes = BitConverter.GetBytes(value);
			int length = 1;
			DCHU.WriteAppSettings(page, offset, length, bytes);
			return 1;
		}

		private void Apps_6_MouseMove(object sender, MouseEventArgs e)
		{
			//IL_0004: Unknown result type (might be due to invalid IL or missing references)
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			point = e.GetPosition((IInputElement)(object)this);
			if (point.Y < 100.0 && point.X > 213.0 && point.X < 864.0)
			{
				Mouse.OverrideCursor = Cursors.SizeAll;
			}
			else
			{
				Mouse.OverrideCursor = null;
			}
		}

		private async void frame_MouseDown(int v)
		{
			int arrayPosition = v - 1;
			if (_appInfo[arrayPosition].AppURI.Contains("clevofnkey"))
			{
				UpdateUI();
			}
			else if (_appInfo[arrayPosition].AppURI.Contains("clevocpu"))
			{
				byte[] buffer = BitConverter.GetBytes(1);
				DCHU.WriteAppSettings(6, 253, 1, buffer);
				Uri uri = new Uri(_appInfo[arrayPosition].AppURI);
				await Launcher.LaunchUriAsync(uri);
				ChangeFocus(_appInfo[v - 1].WindowName);
			}
			else
			{
				Uri uri2 = new Uri(_appInfo[arrayPosition].AppURI);
				await Launcher.LaunchUriAsync(uri2);
				ChangeFocus(_appInfo[v - 1].WindowName);
			}
		}

		private void Window_ContentRendered(object sender, EventArgs e)
		{
			((Window)this).Topmost = false;
		}

		private TextBlock NewTextBlockForToolTip(string text, int width)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Expected Obj, but got Unknown
			TextBlock val = new TextBlock();
			val.Text = text;
			val.FontSize = 19.0;
			val.FontFamily = new FontFamily("Arial");
			val.TextWrapping = (TextWrapping)2;
			val.Foreground = (Brush)(object)Brushes.Black;
			((FrameworkElement)val).HorizontalAlignment = (HorizontalAlignment)0;
			if (width != 0)
			{
				((FrameworkElement)val).Width = width;
			}
			return val;
		}

		[DllImport("user32.dll")]
		[return: MarshalAs(UnmanagedType.Bool)]
		private static extern bool SetForegroundWindow(IntPtr hWnd);

		[DllImport("user32.dll")]
		private static extern IntPtr FindWindow(string lp1, string lp2);

		private void ChangeFocus(string windowName)
		{
			IntPtr zero = IntPtr.Zero;
			Thread.Sleep(1000);
			zero = FindWindow(null, windowName);
			SetForegroundWindow(zero);
		}

		private void BTN_back_Click(object sender, RoutedEventArgs e)
		{
			UpdateUI();
		}

		private void Window_Closing(object sender, CancelEventArgs e)
		{
			SetReadXTUInfo(0);
			SetCC30_APP_Launch(0);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
		public void InitializeComponent()
		{
			if (!_contentLoaded)
			{
				_contentLoaded = true;
				Uri uri = new Uri("/ControlCenter30;component/page_6apps.xaml", UriKind.Relative);
				Application.LoadComponent((object)this, uri);
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
		[EditorBrowsable(EditorBrowsableState.Never)]
		void IComponentConnector.Connect(int connectionId, object target)
		{
			//IL_0125: Unknown result type (might be due to invalid IL or missing references)
			//IL_012f: Expected Obj, but got Unknown
			//IL_013c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0146: Expected Obj, but got Unknown
			//IL_0154: Unknown result type (might be due to invalid IL or missing references)
			//IL_015e: Expected Obj, but got Unknown
			//IL_0166: Unknown result type (might be due to invalid IL or missing references)
			//IL_0170: Expected Obj, but got Unknown
			//IL_0177: Unknown result type (might be due to invalid IL or missing references)
			//IL_0181: Expected Obj, but got Unknown
			//IL_0187: Unknown result type (might be due to invalid IL or missing references)
			//IL_0193: Unknown result type (might be due to invalid IL or missing references)
			//IL_019d: Expected Obj, but got Unknown
			//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ba: Expected Obj, but got Unknown
			//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cc: Expected Obj, but got Unknown
			//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01dd: Expected Obj, but got Unknown
			//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ee: Expected Obj, but got Unknown
			//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ff: Expected Obj, but got Unknown
			//IL_0206: Unknown result type (might be due to invalid IL or missing references)
			//IL_0210: Expected Obj, but got Unknown
			//IL_0217: Unknown result type (might be due to invalid IL or missing references)
			//IL_0221: Expected Obj, but got Unknown
			//IL_0228: Unknown result type (might be due to invalid IL or missing references)
			//IL_0232: Expected Obj, but got Unknown
			//IL_0239: Unknown result type (might be due to invalid IL or missing references)
			//IL_0243: Expected Obj, but got Unknown
			//IL_024a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0254: Expected Obj, but got Unknown
			//IL_025b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0265: Expected Obj, but got Unknown
			//IL_026c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0276: Expected Obj, but got Unknown
			//IL_027d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0287: Expected Obj, but got Unknown
			//IL_028e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0298: Expected Obj, but got Unknown
			//IL_029f: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a9: Expected Obj, but got Unknown
			//IL_02b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ba: Expected Obj, but got Unknown
			//IL_02c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_02cb: Expected Obj, but got Unknown
			//IL_02d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_02dc: Expected Obj, but got Unknown
			//IL_02e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ed: Expected Obj, but got Unknown
			//IL_02f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_02fe: Expected Obj, but got Unknown
			//IL_0305: Unknown result type (might be due to invalid IL or missing references)
			//IL_030f: Expected Obj, but got Unknown
			//IL_0316: Unknown result type (might be due to invalid IL or missing references)
			//IL_0320: Expected Obj, but got Unknown
			//IL_0327: Unknown result type (might be due to invalid IL or missing references)
			//IL_0331: Expected Obj, but got Unknown
			//IL_0338: Unknown result type (might be due to invalid IL or missing references)
			//IL_0342: Expected Obj, but got Unknown
			//IL_0349: Unknown result type (might be due to invalid IL or missing references)
			//IL_0353: Expected Obj, but got Unknown
			//IL_035a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0364: Expected Obj, but got Unknown
			//IL_0371: Unknown result type (might be due to invalid IL or missing references)
			//IL_037b: Expected Obj, but got Unknown
			//IL_0389: Unknown result type (might be due to invalid IL or missing references)
			//IL_0393: Expected Obj, but got Unknown
			//IL_03a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_03ab: Expected Obj, but got Unknown
			//IL_03b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_03bd: Expected Obj, but got Unknown
			//IL_03c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_03ce: Expected Obj, but got Unknown
			//IL_03db: Unknown result type (might be due to invalid IL or missing references)
			//IL_03e5: Expected Obj, but got Unknown
			//IL_03f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_03fd: Expected Obj, but got Unknown
			//IL_040b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0415: Expected Obj, but got Unknown
			//IL_041d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0427: Expected Obj, but got Unknown
			//IL_042e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0438: Expected Obj, but got Unknown
			//IL_0445: Unknown result type (might be due to invalid IL or missing references)
			//IL_044f: Expected Obj, but got Unknown
			//IL_045d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0467: Expected Obj, but got Unknown
			//IL_0475: Unknown result type (might be due to invalid IL or missing references)
			//IL_047f: Expected Obj, but got Unknown
			//IL_0487: Unknown result type (might be due to invalid IL or missing references)
			//IL_0491: Expected Obj, but got Unknown
			//IL_0498: Unknown result type (might be due to invalid IL or missing references)
			//IL_04a2: Expected Obj, but got Unknown
			//IL_04af: Unknown result type (might be due to invalid IL or missing references)
			//IL_04b9: Expected Obj, but got Unknown
			//IL_04c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_04d1: Expected Obj, but got Unknown
			//IL_04df: Unknown result type (might be due to invalid IL or missing references)
			//IL_04e9: Expected Obj, but got Unknown
			//IL_04f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_04fb: Expected Obj, but got Unknown
			//IL_0502: Unknown result type (might be due to invalid IL or missing references)
			//IL_050c: Expected Obj, but got Unknown
			//IL_0519: Unknown result type (might be due to invalid IL or missing references)
			//IL_0523: Expected Obj, but got Unknown
			//IL_0531: Unknown result type (might be due to invalid IL or missing references)
			//IL_053b: Expected Obj, but got Unknown
			//IL_0549: Unknown result type (might be due to invalid IL or missing references)
			//IL_0553: Expected Obj, but got Unknown
			//IL_055b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0565: Expected Obj, but got Unknown
			//IL_056c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0576: Expected Obj, but got Unknown
			//IL_0583: Unknown result type (might be due to invalid IL or missing references)
			//IL_058d: Expected Obj, but got Unknown
			//IL_059b: Unknown result type (might be due to invalid IL or missing references)
			//IL_05a5: Expected Obj, but got Unknown
			//IL_05b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_05bd: Expected Obj, but got Unknown
			//IL_05c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_05cf: Expected Obj, but got Unknown
			//IL_05d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_05e0: Expected Obj, but got Unknown
			//IL_05ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_05f7: Expected Obj, but got Unknown
			//IL_05ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0609: Expected Obj, but got Unknown
			//IL_0616: Unknown result type (might be due to invalid IL or missing references)
			//IL_0620: Expected Obj, but got Unknown
			//IL_0628: Unknown result type (might be due to invalid IL or missing references)
			//IL_0632: Expected Obj, but got Unknown
			//IL_063f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0649: Expected Obj, but got Unknown
			//IL_0651: Unknown result type (might be due to invalid IL or missing references)
			//IL_065b: Expected Obj, but got Unknown
			//IL_0662: Unknown result type (might be due to invalid IL or missing references)
			//IL_066c: Expected Obj, but got Unknown
			//IL_0673: Unknown result type (might be due to invalid IL or missing references)
			//IL_067d: Expected Obj, but got Unknown
			//IL_068a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0694: Expected Obj, but got Unknown
			//IL_069c: Unknown result type (might be due to invalid IL or missing references)
			//IL_06a6: Expected Obj, but got Unknown
			//IL_06b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_06bd: Expected Obj, but got Unknown
			//IL_06c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_06cf: Expected Obj, but got Unknown
			//IL_06dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_06e6: Expected Obj, but got Unknown
			//IL_06ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_06f8: Expected Obj, but got Unknown
			//IL_0705: Unknown result type (might be due to invalid IL or missing references)
			//IL_070f: Expected Obj, but got Unknown
			//IL_0717: Unknown result type (might be due to invalid IL or missing references)
			//IL_0721: Expected Obj, but got Unknown
			//IL_0725: Unknown result type (might be due to invalid IL or missing references)
			//IL_072f: Expected Obj, but got Unknown
			//IL_073c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0746: Expected Obj, but got Unknown
			//IL_074b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0755: Expected Obj, but got Unknown
			//IL_0762: Unknown result type (might be due to invalid IL or missing references)
			//IL_076c: Expected Obj, but got Unknown
			//IL_0771: Unknown result type (might be due to invalid IL or missing references)
			//IL_077b: Expected Obj, but got Unknown
			//IL_0788: Unknown result type (might be due to invalid IL or missing references)
			//IL_0792: Expected Obj, but got Unknown
			switch (connectionId)
			{
			case 1:
				((Window)(Page_6Apps)target).ContentRendered += Window_ContentRendered;
				((Window)(Page_6Apps)target).Closing += Window_Closing;
				break;
			case 2:
				Apps_6 = (Canvas)target;
				((UIElement)Apps_6).MouseLeftButtonDown += Apps_6_MouseLeftButtonDown;
				((UIElement)Apps_6).MouseMove += Apps_6_MouseMove;
				break;
			case 3:
				Apps_6_bg = (ImageBrush)target;
				break;
			case 4:
				Title_name = (Image)target;
				break;
			case 5:
				((ButtonBase)(Button)target).Click += Button_Click_Close;
				break;
			case 6:
				((ButtonBase)(Button)target).Click += Button_Click_Minimize;
				break;
			case 7:
				App1 = (Image)target;
				break;
			case 8:
				App2 = (Image)target;
				break;
			case 9:
				App3 = (Image)target;
				break;
			case 10:
				App4 = (Image)target;
				break;
			case 11:
				App5 = (Image)target;
				break;
			case 12:
				App6 = (Image)target;
				break;
			case 13:
				App1_label = (TextBox)target;
				break;
			case 14:
				App2_label = (TextBox)target;
				break;
			case 15:
				App3_label = (TextBox)target;
				break;
			case 16:
				App4_label = (TextBox)target;
				break;
			case 17:
				App5_label = (TextBox)target;
				break;
			case 18:
				App6_label = (TextBox)target;
				break;
			case 19:
				App1_frame_bg = (Image)target;
				break;
			case 20:
				App2_frame_bg = (Image)target;
				break;
			case 21:
				App3_frame_bg = (Image)target;
				break;
			case 22:
				App4_frame_bg = (Image)target;
				break;
			case 23:
				App5_frame_bg = (Image)target;
				break;
			case 24:
				App6_frame_bg = (Image)target;
				break;
			case 25:
				App1_Description = (TextBox)target;
				break;
			case 26:
				App2_Description = (TextBox)target;
				break;
			case 27:
				App3_Description = (TextBox)target;
				break;
			case 28:
				App4_Description = (TextBox)target;
				break;
			case 29:
				App5_Description = (TextBox)target;
				break;
			case 30:
				App6_Description = (TextBox)target;
				break;
			case 31:
				App1_frame = (Image)target;
				((UIElement)App1_frame).MouseEnter += App1_frame_MouseEnter;
				((UIElement)App1_frame).MouseLeave += App1_frame_MouseLeave;
				((UIElement)App1_frame).MouseDown += App1_frame_MouseDown;
				break;
			case 32:
				App1_Tooltip = (TextBlock)target;
				break;
			case 33:
				App2_frame = (Image)target;
				((UIElement)App2_frame).MouseEnter += App2_frame_MouseEnter;
				((UIElement)App2_frame).MouseLeave += App2_frame_MouseLeave;
				((UIElement)App2_frame).MouseDown += App2_frame_MouseDown;
				break;
			case 34:
				App2_Tooltip = (TextBlock)target;
				break;
			case 35:
				App3_frame = (Image)target;
				((UIElement)App3_frame).MouseEnter += App3_frame_MouseEnter;
				((UIElement)App3_frame).MouseLeave += App3_frame_MouseLeave;
				((UIElement)App3_frame).MouseDown += App3_frame_MouseDown;
				break;
			case 36:
				App3_Tooltip = (TextBlock)target;
				break;
			case 37:
				App4_frame = (Image)target;
				((UIElement)App4_frame).MouseEnter += App4_frame_MouseEnter;
				((UIElement)App4_frame).MouseLeave += App4_frame_MouseLeave;
				((UIElement)App4_frame).MouseDown += App4_frame_MouseDown;
				break;
			case 38:
				App4_Tooltip = (TextBlock)target;
				break;
			case 39:
				App5_frame = (Image)target;
				((UIElement)App5_frame).MouseEnter += App5_frame_MouseEnter;
				((UIElement)App5_frame).MouseLeave += App5_frame_MouseLeave;
				((UIElement)App5_frame).MouseDown += App5_frame_MouseDown;
				break;
			case 40:
				App5_Tooltip = (TextBlock)target;
				break;
			case 41:
				App6_frame = (Image)target;
				((UIElement)App6_frame).MouseEnter += App6_frame_MouseEnter;
				((UIElement)App6_frame).MouseLeave += App6_frame_MouseLeave;
				((UIElement)App6_frame).MouseDown += App6_frame_MouseDown;
				break;
			case 42:
				App6_Tooltip = (TextBlock)target;
				break;
			case 43:
				BTN_close = (Button)target;
				((ButtonBase)BTN_close).Click += Button_Click_Close;
				break;
			case 44:
				BTN_min = (Button)target;
				((ButtonBase)BTN_min).Click += Button_Click_Minimize;
				break;
			case 45:
				Apps_FnKey = (Canvas)target;
				((UIElement)Apps_FnKey).MouseLeftButtonDown += Apps_FnKey_MouseLeftButtonDown;
				break;
			case 46:
				Apps_6_bg_powermode = (ImageBrush)target;
				break;
			case 47:
				bg_system_layer3 = (Image)target;
				break;
			case 48:
				RB_performance = (RadioButton)target;
				((ButtonBase)RB_performance).Click += RB_performance_Click;
				break;
			case 49:
				RB_Entertainment = (RadioButton)target;
				((ButtonBase)RB_Entertainment).Click += RB_Entertainment_Click;
				break;
			case 50:
				RB_powerSaving = (RadioButton)target;
				((ButtonBase)RB_powerSaving).Click += RB_powerSaving_Click;
				break;
			case 51:
				RB_Quite = (RadioButton)target;
				((ButtonBase)RB_Quite).Click += RB_Quite_Click;
				break;
			case 52:
				labelBack = (Label)target;
				break;
			case 53:
				BTN_close_Copy = (Button)target;
				((ButtonBase)BTN_close_Copy).Click += Button_Click_Close;
				break;
			case 54:
				BTN_min_Copy = (Button)target;
				((ButtonBase)BTN_min_Copy).Click += Button_Click_Minimize;
				break;
			case 55:
				BTN_back = (Button)target;
				((ButtonBase)BTN_back).Click += BTN_back_Click;
				break;
			default:
				_contentLoaded = true;
				break;
			}
		}
	}
	public class Page_5Apps : Window, IComponentConnector
	{
		private enum UWPDescriptDirection
		{
			Top = 1,
			Bottom,
			Left,
			Right
		}

		private ArrayList supportArray = new ArrayList();

		private List<AppInfo> _appInfo = new List<AppInfo>();

		private bool isFnKeyOn = false;

		private string powerModeIconPath = "Image/ic_Entertainment_disable.png";

		private int powerModeValue = 3;

		private EventLog inlog;

		private EventLog outlog;

		private DispatcherTimer LoadingTimer = new DispatcherTimer();

		private DispatcherTimer ClickTimer = new DispatcherTimer();

		public EventHandler CloseUI;

		public EventHandler ReadPowerFromInsydeBuffer;

		public EventHandler MultiLanguageUpdate;

		private language lang = language.Instance;

		private Point point;

		internal Canvas Apps_5;

		internal ImageBrush Apps_5_bg;

		internal Image Title_name;

		internal Image App1;

		internal Image App2;

		internal Image App3;

		internal Image App5;

		internal Image App4;

		internal TextBox App1_label;

		internal TextBox App2_label;

		internal TextBox App3_label;

		internal TextBox App5_label;

		internal TextBox App4_label;

		internal Image App1_frame_bg;

		internal Image App2_frame_bg;

		internal Image App3_frame_bg;

		internal Image App5_frame_bg;

		internal Image App4_frame_bg;

		internal TextBox App1_Description;

		internal TextBox App2_Description;

		internal TextBox App3_Description;

		internal TextBox App5_Description;

		internal TextBox App4_Description;

		internal Image App1_frame;

		internal TextBlock App1_Tooltip;

		internal Image App2_frame;

		internal TextBlock App2_Tooltip;

		internal Image App3_frame;

		internal TextBlock App3_Tooltip;

		internal Image App5_frame;

		internal TextBlock App5_Tooltip;

		internal Image App4_frame;

		internal TextBlock App4_Tooltip;

		internal Button BTN_close;

		internal Button BTN_min;

		internal Canvas Apps_FnKey;

		internal ImageBrush Apps_5_bg_powermode;

		internal Image bg_system_layer3;

		internal RadioButton RB_performance;

		internal RadioButton RB_Entertainment;

		internal RadioButton RB_powerSaving;

		internal RadioButton RB_Quite;

		internal Label labelBack;

		internal Button BTN_close_Copy;

		internal Button BTN_min_Copy;

		internal Button BTN_back;

		private bool _contentLoaded;

		[DllImport("kernel32", CharSet = CharSet.Unicode)]
		public static extern int GetPrivateProfileString(string section, string key, string def, StringBuilder retStr, int bufferSize, string filePath);

		public Page_5Apps(ArrayList _supportArray)
		{
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Expected Obj, but got Unknown
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Expected Obj, but got Unknown
			ReadPowerModeInsydeBuffer();
			supportArray = _supportArray;
			GetAllAppInfo(supportArray);
			InitializeComponent();
			LoadMultiLang();
			InitAppInfo(_appInfo);
			CenterWindowOnScreen();
			InitialEventLog();
			LoadingTimer.Interval = TimeSpan.FromMilliseconds(500.0);
			LoadingTimer.Tick += Loading_Tick;
			ClickTimer.Interval = TimeSpan.FromMilliseconds(300.0);
			ClickTimer.Tick += Click_Tick;
			CloseUI = (EventHandler)Delegate.Combine(CloseUI, new EventHandler(ClosingUIEvent));
			ReadPowerFromInsydeBuffer = (EventHandler)Delegate.Combine(ReadPowerFromInsydeBuffer, new EventHandler(ReadPowerModeInsydeBuffer));
			MultiLanguageUpdate = (EventHandler)Delegate.Combine(MultiLanguageUpdate, new EventHandler(UpdateMultiLanguageEvent));
			SetSkinColor();
			DisableTooltipsForEPSON();
		}

		private void DisableTooltipsForEPSON()
		{
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Expected Obj, but got Unknown
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Expected Obj, but got Unknown
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Expected Obj, but got Unknown
			byte[] wMIPackage = DCHU.GetWMIPackage(17);
			byte b = wMIPackage[2];
			if (b != 5)
			{
				return;
			}
			Style val = new Style(typeof(ToolTip));
			((Collection<SetterBase>)(object)val.Setters).Add((SetterBase)new Setter(UIElement.VisibilityProperty, (object)(Visibility)1));
			val.Seal();
			foreach (FrameworkElement child in ((Panel)Apps_5).Children)
			{
				FrameworkElement val2 = child;
				val2.Resources.Add((object)typeof(ToolTip), (object)val);
			}
		}

		private void SetSkinColor()
		{
			//IL_0146: Unknown result type (might be due to invalid IL or missing references)
			//IL_014b: Unknown result type (might be due to invalid IL or missing references)
			//IL_014d: Unknown result type (might be due to invalid IL or missing references)
			//IL_014f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0156: Expected Obj, but got Unknown
			//IL_0184: Unknown result type (might be due to invalid IL or missing references)
			//IL_018b: Expected Obj, but got Unknown
			//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01af: Expected Obj, but got Unknown
			byte[] wMIPackage = DCHU.GetWMIPackage(17);
			byte b = wMIPackage[3];
			byte b2 = wMIPackage[4];
			byte b3 = wMIPackage[5];
			if (b != 0 || b2 != 0 || b3 != 0)
			{
				CustomSkinColor.SetCustomSkinColor(b, b2, b3);
				Apps_5_bg.ImageSource = (ImageSource)(object)CustomSkinColor.SetImageName("bg_main_layer2.png");
				App1_frame_bg.Source = (ImageSource)(object)CustomSkinColor.SetImageName("btn_frame_small.png");
				App2_frame_bg.Source = (ImageSource)(object)CustomSkinColor.SetImageName("btn_frame_long.png");
				App3_frame_bg.Source = (ImageSource)(object)CustomSkinColor.SetImageName("btn_frame_small.png");
				App4_frame_bg.Source = (ImageSource)(object)CustomSkinColor.SetImageName("btn_frame_long.png");
				App5_frame_bg.Source = (ImageSource)(object)CustomSkinColor.SetImageName("btn_frame_long.png");
				App1_frame.Source = (ImageSource)(object)CustomSkinColor.SetImageName("btn_frame_small.png");
				App2_frame.Source = (ImageSource)(object)CustomSkinColor.SetImageName("btn_frame_long.png");
				App3_frame.Source = (ImageSource)(object)CustomSkinColor.SetImageName("btn_frame_small.png");
				App4_frame.Source = (ImageSource)(object)CustomSkinColor.SetImageName("btn_frame_long.png");
				App5_frame.Source = (ImageSource)(object)CustomSkinColor.SetImageName("btn_frame_long.png");
				Apps_5_bg_powermode.ImageSource = (ImageSource)(object)CustomSkinColor.SetImageName("bg_main_layer2.png");
				Color val = Color.FromArgb(byte.MaxValue, b, b2, b3);
				Brush background = (Brush)new SolidColorBrush(val);
				((Control)BTN_close).Background = background;
				SMBIOS sMBIOS = new SMBIOS();
				string family = sMBIOS.System.Family;
				BitmapImage source = new BitmapImage(new Uri("Image/title.png", UriKind.Relative));
				if (family.Contains("AORUS"))
				{
					source = new BitmapImage(new Uri("Image/title_AORUS.png", UriKind.Relative));
				}
				Title_name.Source = (ImageSource)(object)source;
			}
		}

		private void Click_Tick(object sender, EventArgs e)
		{
			((UIElement)App1_frame).IsEnabled = true;
			((UIElement)App2_frame).IsEnabled = true;
			((UIElement)App3_frame).IsEnabled = true;
			((UIElement)App4_frame).IsEnabled = true;
			((UIElement)App5_frame).IsEnabled = true;
			ClickTimer.Stop();
		}

		private void Loading_Tick(object sender, EventArgs e)
		{
			((UIElement)RB_Entertainment).IsEnabled = true;
			((UIElement)RB_performance).IsEnabled = true;
			((UIElement)RB_powerSaving).IsEnabled = true;
			((UIElement)RB_Quite).IsEnabled = true;
			Mouse.OverrideCursor = null;
			LoadingTimer.Stop();
		}

		private void LoadMultiLang()
		{
			((ContentControl)RB_performance).Content = lang.TranslationLanguage("_Performance");
			((ContentControl)RB_Entertainment).Content = lang.TranslationLanguage("_Entertainment");
			((ContentControl)RB_powerSaving).Content = lang.TranslationLanguage("_PowerSaving");
			((ContentControl)RB_Quite).Content = lang.TranslationLanguage("_Quiet");
			((ContentControl)labelBack).Content = lang.TranslationLanguage("_Back");
			((FrameworkElement)RB_performance).ToolTip = NewTextBlockForToolTip(lang.TranslationLanguage("_PerformanceSummary"), 300);
			((FrameworkElement)RB_Entertainment).ToolTip = NewTextBlockForToolTip(lang.TranslationLanguage("_EntertainmentSummary"), 300);
			((FrameworkElement)RB_powerSaving).ToolTip = NewTextBlockForToolTip(lang.TranslationLanguage("_PowerSavingSummary"), 0);
			((FrameworkElement)RB_Quite).ToolTip = NewTextBlockForToolTip(lang.TranslationLanguage("_QuiteSummary"), 300);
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

		public void ClosingUIEvent(object sender, EventArgs e)
		{
			((DispatcherObject)this).Dispatcher.BeginInvoke((Delegate)(Action)(() =>
			{
				SetReadXTUInfo(0);
				SetCC30_APP_Launch(0);
				Environment.Exit(Environment.ExitCode);
			}), Array.Empty<object>());
		}

		private void UpdatePowerModeIconPath()
		{
			for (int i = 0; i < _appInfo.Count; i++)
			{
				if (_appInfo[i].AppURI.Contains("clevofnkey"))
				{
					_appInfo[i].AppIconPath = powerModeIconPath;
				}
			}
			InitAppInfo(_appInfo);
		}

		private void CenterWindowOnScreen()
		{
			double primaryScreenWidth = SystemParameters.PrimaryScreenWidth;
			double primaryScreenHeight = SystemParameters.PrimaryScreenHeight;
			double width = ((FrameworkElement)this).Width;
			double height = ((FrameworkElement)this).Height;
			((Window)this).Left = primaryScreenWidth / 2.0 - width / 2.0;
			((Window)this).Top = primaryScreenHeight / 2.0 - height / 2.0;
		}

		private void DoWork(object param)
		{
			if (((string)param).Contains("clevofnkey^202") || ((string)param).Contains("Set PowerMode:"))
			{
				DebugLog.WriteDbgLog2Outlog("CC3.0, Received 202");
				ReadPowerFromInsydeBuffer?.Invoke(null, null);
			}
			else if (((string)param).Contains("clevofnkey^204"))
			{
				CloseUI?.Invoke(null, null);
			}
			else if (((string)param).Contains("clevofnkey^102"))
			{
				MultiLanguageUpdate?.Invoke(null, null);
			}
		}

		private void UpdateMultiLanguageEvent(object sender, EventArgs e)
		{
			((DispatcherObject)this).Dispatcher.BeginInvoke((Delegate)(Action)(() =>
			{
				_appInfo.Clear();
				GetAllAppInfo(supportArray);
				InitAppInfo(_appInfo);
				LoadMultiLang();
			}), Array.Empty<object>());
		}

		public void ReadPowerModeInsydeBuffer(object sender, EventArgs e)
		{
			((DispatcherObject)this).Dispatcher.BeginInvoke((Delegate)(Action)(() =>
			{
				ReadPowerModeInsydeBuffer();
				UpdatePowerModeIconPath();
				switch (powerModeValue)
				{
				case 0:
					((ToggleButton)RB_Quite).IsChecked = true;
					break;
				case 1:
					((ToggleButton)RB_powerSaving).IsChecked = true;
					break;
				case 2:
					((ToggleButton)RB_performance).IsChecked = true;
					break;
				case 3:
					((ToggleButton)RB_Entertainment).IsChecked = true;
					break;
				default:
					((ToggleButton)RB_Entertainment).IsChecked = true;
					break;
				}
			}), Array.Empty<object>());
		}

		private void ReadPowerModeInsydeBuffer()
		{
			int num = -1;
			int num2 = 1;
			byte[] array = new byte[num2];
			int offset = 1;
			int page = 1;
			int num3 = DCHU.ReadAppSettings(page, offset, num2, ref array[0]);
			num = array[0];
			switch (num)
			{
			case 0:
				powerModeValue = 0;
				powerModeIconPath = "Image/ic_quite.png";
				break;
			case 1:
				powerModeValue = 1;
				powerModeIconPath = "Image/ic_power_saving.png";
				break;
			case 2:
				powerModeValue = 2;
				powerModeIconPath = "Image/ic_performance.png";
				break;
			case 3:
				powerModeValue = 3;
				powerModeIconPath = "Image/ic_entertainment.png";
				break;
			default:
				DebugLog.WriteDbgLog2Outlog("clovocc30, ReadPowerModeInsydeBuffer error, data=" + num);
				powerModeValue = 3;
				powerModeIconPath = "Image/ic_entertainment.png";
				break;
			}
		}

		private void GetAllAppInfo(ArrayList supportArray)
		{
			int num = 0;
			for (int i = 0; i < supportArray.Count; i++)
			{
				if (supportArray[i].Equals(1))
				{
					string[] strAppInfo = new string[5] { "", "", "", "", "" };
					AllApp(i, ref strAppInfo);
					num++;
					AppInfo appInfo = new AppInfo();
					appInfo.AppInfoIndex = num;
					appInfo.AppLabel = strAppInfo[0];
					appInfo.AppIconPath = strAppInfo[1];
					appInfo.AppDescription = strAppInfo[2];
					appInfo.AppURI = strAppInfo[3];
					appInfo.WindowName = strAppInfo[4];
					_appInfo.Add(appInfo);
				}
			}
		}

		private void AllApp(int appArrayPos, ref string[] strAppInfo)
		{
			switch (appArrayPos)
			{
			case 0:
				strAppInfo[0] = "Power Modes";
				strAppInfo[1] = powerModeIconPath;
				strAppInfo[2] = lang.TranslationLanguage("_PowerModesSummary");
				strAppInfo[3] = "clevofnkey:";
				strAppInfo[4] = "";
				break;
			case 1:
				strAppInfo[0] = "Flexikey";
				strAppInfo[1] = "Image/ic_flexikey.png";
				strAppInfo[2] = lang.TranslationLanguage("_FlexikeySummary");
				strAppInfo[3] = "clevoflexikey:";
				strAppInfo[4] = "ControlCenter";
				break;
			case 2:
				strAppInfo[0] = "Flexiaccess";
				strAppInfo[1] = "Image/ic_flexiaccess.png";
				strAppInfo[2] = lang.TranslationLanguage("_FA20Summary");
				strAppInfo[3] = "clevofa:";
				strAppInfo[4] = "FlexiAccess";
				break;
			case 3:
				strAppInfo[0] = "LED Keyboard";
				strAppInfo[1] = "Image/ic_led.png";
				strAppInfo[2] = lang.TranslationLanguage("_LEDKeyboardSummary");
				strAppInfo[3] = "clevoperkey:";
				strAppInfo[4] = "LED Keyboard Setting";
				break;
			case 4:
				strAppInfo[0] = "LED Keyboard";
				strAppInfo[1] = "Image/ic_led.png";
				strAppInfo[2] = lang.TranslationLanguage("_LEDKeyboardSummary");
				strAppInfo[3] = "clevokeyboard:";
				strAppInfo[4] = "LED Keyboard Setting";
				break;
			case 5:
				strAppInfo[0] = "GPU Overclocking";
				strAppInfo[1] = "Image/ic_gpu.png";
				strAppInfo[2] = lang.TranslationLanguage("_GPUSummary");
				strAppInfo[3] = "clevogpu:";
				strAppInfo[4] = "GPU Overclocking";
				break;
			case 6:
				strAppInfo[0] = "CPU Overclocking";
				strAppInfo[1] = "Image/ic_cpu.png";
				strAppInfo[2] = lang.TranslationLanguage("_CPUSummary");
				strAppInfo[3] = "clevocpu:";
				strAppInfo[4] = "CPU OverClocking";
				break;
			case 7:
				strAppInfo[0] = "FAN Speed Control";
				strAppInfo[1] = "Image/ic_fan.png";
				strAppInfo[2] = lang.TranslationLanguage("_FANSummary");
				strAppInfo[3] = "clevofan:";
				strAppInfo[4] = "Fan Speed Setting";
				break;
			case 8:
				strAppInfo[0] = "Energy Save";
				strAppInfo[1] = "Image/ic_energy_save_utility_300x300.png";
				strAppInfo[2] = lang.TranslationLanguage("_EnergySaveSummary");
				strAppInfo[3] = "clevoenergy:";
				strAppInfo[4] = "Energy Save";
				break;
			case 9:
				strAppInfo[0] = "Battery Utility";
				strAppInfo[1] = "Image/ic_battery_utility_300x300.png";
				strAppInfo[2] = lang.TranslationLanguage("_BatteryUtilitySummary");
				strAppInfo[3] = "clevobattery:";
				strAppInfo[4] = "Battery Utility";
				break;
			default:
				strAppInfo = null;
				break;
			}
		}

		private void InitAppInfo(List<AppInfo> _appInfo)
		{
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Expected Obj, but got Unknown
			for (int i = 0; i < _appInfo.Count; i++)
			{
				BitmapImage source = new BitmapImage(new Uri(_appInfo[i].AppIconPath, UriKind.Relative));
				switch (i)
				{
				case 0:
					((UIElement)App1_frame).IsEnabled = true;
					App1.Source = (ImageSource)(object)source;
					App1_Description.Text = _appInfo[i].AppDescription;
					App1_label.Text = _appInfo[i].AppLabel;
					App1_Tooltip.Text = _appInfo[i].AppDescription;
					break;
				case 1:
					((UIElement)App2_frame).IsEnabled = true;
					App2.Source = (ImageSource)(object)source;
					App2_Description.Text = _appInfo[i].AppDescription;
					App2_label.Text = _appInfo[i].AppLabel;
					App2_Tooltip.Text = _appInfo[i].AppDescription;
					break;
				case 2:
					((UIElement)App3_frame).IsEnabled = true;
					App3.Source = (ImageSource)(object)source;
					App3_Description.Text = _appInfo[i].AppDescription;
					App3_label.Text = _appInfo[i].AppLabel;
					App3_Tooltip.Text = _appInfo[i].AppDescription;
					break;
				case 3:
					((UIElement)App4_frame).IsEnabled = true;
					App4.Source = (ImageSource)(object)source;
					App4_Description.Text = _appInfo[i].AppDescription;
					App4_label.Text = _appInfo[i].AppLabel;
					App4_Tooltip.Text = _appInfo[i].AppDescription;
					break;
				case 4:
					((UIElement)App5_frame).IsEnabled = true;
					App5.Source = (ImageSource)(object)source;
					App5_Description.Text = _appInfo[i].AppDescription;
					App5_label.Text = _appInfo[i].AppLabel;
					App5_Tooltip.Text = _appInfo[i].AppDescription;
					break;
				}
			}
		}

		private void UpdateUI()
		{
			if (!isFnKeyOn)
			{
				((UIElement)Apps_5).Visibility = (Visibility)1;
				((UIElement)Apps_5).IsEnabled = false;
				((UIElement)Apps_FnKey).Visibility = (Visibility)0;
				((UIElement)Apps_FnKey).IsEnabled = true;
				ReadPowerModeInsydeBuffer();
				switch (powerModeValue)
				{
				case 0:
					((ToggleButton)RB_Quite).IsChecked = true;
					break;
				case 1:
					((ToggleButton)RB_powerSaving).IsChecked = true;
					break;
				case 2:
					((ToggleButton)RB_performance).IsChecked = true;
					break;
				case 3:
					((ToggleButton)RB_Entertainment).IsChecked = true;
					break;
				default:
					((ToggleButton)RB_Entertainment).IsChecked = true;
					break;
				}
				isFnKeyOn = true;
			}
			else
			{
				((UIElement)Apps_5).Visibility = (Visibility)0;
				((UIElement)Apps_5).IsEnabled = true;
				((UIElement)Apps_FnKey).Visibility = (Visibility)1;
				((UIElement)Apps_FnKey).IsEnabled = false;
				ReadPowerModeInsydeBuffer();
				UpdatePowerModeIconPath();
				isFnKeyOn = false;
			}
		}

		private void App1_frame_MouseDown(object sender, MouseButtonEventArgs e)
		{
			((UIElement)App1_frame).IsEnabled = false;
			ClickTimer.Start();
			frame_MouseDown(1);
		}

		private void App1_frame_MouseEnter(object sender, MouseEventArgs e)
		{
		}

		private void App1_frame_MouseLeave(object sender, MouseEventArgs e)
		{
		}

		private void App2_frame_MouseDown(object sender, MouseButtonEventArgs e)
		{
			((UIElement)App2_frame).IsEnabled = false;
			ClickTimer.Start();
			frame_MouseDown(2);
		}

		private void App2_frame_MouseEnter(object sender, MouseEventArgs e)
		{
		}

		private void App2_frame_MouseLeave(object sender, MouseEventArgs e)
		{
		}

		private void App3_frame_MouseDown(object sender, MouseButtonEventArgs e)
		{
			((UIElement)App3_frame).IsEnabled = false;
			ClickTimer.Start();
			frame_MouseDown(3);
		}

		private void App3_frame_MouseEnter(object sender, MouseEventArgs e)
		{
		}

		private void App3_frame_MouseLeave(object sender, MouseEventArgs e)
		{
		}

		private void App4_frame_MouseDown(object sender, MouseButtonEventArgs e)
		{
			((UIElement)App4_frame).IsEnabled = false;
			ClickTimer.Start();
			frame_MouseDown(4);
		}

		private void App4_frame_MouseEnter(object sender, MouseEventArgs e)
		{
		}

		private void App4_frame_MouseLeave(object sender, MouseEventArgs e)
		{
		}

		private void App5_frame_MouseDown(object sender, MouseButtonEventArgs e)
		{
			((UIElement)App5_frame).IsEnabled = false;
			ClickTimer.Start();
			frame_MouseDown(5);
		}

		private void App5_frame_MouseEnter(object sender, MouseEventArgs e)
		{
		}

		private void App5_frame_MouseLeave(object sender, MouseEventArgs e)
		{
		}

		private void Apps_5_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
		{
			//IL_0004: Unknown result type (might be due to invalid IL or missing references)
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			point = ((MouseEventArgs)e).GetPosition((IInputElement)(object)this);
			if (point.Y < 100.0 && point.X > 213.0 && point.X < 864.0)
			{
				((Window)this).DragMove();
			}
		}

		private void Button_Click_Close(object sender, RoutedEventArgs e)
		{
			SetReadXTUInfo(0);
			SetCC30_APP_Launch(0);
			((Window)this).Close();
		}

		private void SetReadXTUInfo(int v)
		{
			byte[] bytes = BitConverter.GetBytes(v);
			DCHU.WriteAppSettings(6, 253, 1, bytes);
		}

		private void Button_Click_Minimize(object sender, RoutedEventArgs e)
		{
			((Window)this).WindowState = (WindowState)1;
		}

		private void Apps_FnKey_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
		{
			//IL_0004: Unknown result type (might be due to invalid IL or missing references)
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			point = ((MouseEventArgs)e).GetPosition((IInputElement)(object)this);
			if (point.Y < 100.0 && point.X > 213.0 && point.X < 864.0)
			{
				((Window)this).DragMove();
			}
		}

		private void RB_performance_Click(object sender, RoutedEventArgs e)
		{
			DebugLog.WriteDbgLog2Outlog("clevocc30^101^2");
			Mouse.OverrideCursor = Cursors.Wait;
			((UIElement)RB_Entertainment).IsEnabled = false;
			((UIElement)RB_performance).IsEnabled = false;
			((UIElement)RB_powerSaving).IsEnabled = false;
			((UIElement)RB_Quite).IsEnabled = false;
			LoadingTimer.Start();
		}

		private void RB_Entertainment_Click(object sender, RoutedEventArgs e)
		{
			DebugLog.WriteDbgLog2Outlog("clevocc30^101^3");
			Mouse.OverrideCursor = Cursors.Wait;
			((UIElement)RB_Entertainment).IsEnabled = false;
			((UIElement)RB_performance).IsEnabled = false;
			((UIElement)RB_powerSaving).IsEnabled = false;
			((UIElement)RB_Quite).IsEnabled = false;
			LoadingTimer.Start();
		}

		private void RB_powerSaving_Click(object sender, RoutedEventArgs e)
		{
			DebugLog.WriteDbgLog2Outlog("clevocc30^101^1");
			Mouse.OverrideCursor = Cursors.Wait;
			((UIElement)RB_Entertainment).IsEnabled = false;
			((UIElement)RB_performance).IsEnabled = false;
			((UIElement)RB_powerSaving).IsEnabled = false;
			((UIElement)RB_Quite).IsEnabled = false;
			LoadingTimer.Start();
		}

		private void RB_Quite_Click(object sender, RoutedEventArgs e)
		{
			DebugLog.WriteDbgLog2Outlog("clevocc30^101^0");
			Mouse.OverrideCursor = Cursors.Wait;
			((UIElement)RB_Entertainment).IsEnabled = false;
			((UIElement)RB_performance).IsEnabled = false;
			((UIElement)RB_powerSaving).IsEnabled = false;
			((UIElement)RB_Quite).IsEnabled = false;
			LoadingTimer.Start();
		}

		public int SetCC30_APP_Launch(int value)
		{
			int page = 1;
			int offset = 7;
			byte[] bytes = BitConverter.GetBytes(value);
			int length = 1;
			DCHU.WriteAppSettings(page, offset, length, bytes);
			return 1;
		}

		private void Apps_5_MouseMove(object sender, MouseEventArgs e)
		{
			//IL_0004: Unknown result type (might be due to invalid IL or missing references)
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			point = e.GetPosition((IInputElement)(object)this);
			if (point.Y < 100.0 && point.X > 213.0 && point.X < 864.0)
			{
				Mouse.OverrideCursor = Cursors.SizeAll;
			}
			else
			{
				Mouse.OverrideCursor = null;
			}
		}

		private async void frame_MouseDown(int v)
		{
			int arrayPosition = v - 1;
			if (_appInfo[arrayPosition].AppURI.Contains("clevofnkey"))
			{
				UpdateUI();
			}
			else if (_appInfo[arrayPosition].AppURI.Contains("clevocpu"))
			{
				byte[] buffer = BitConverter.GetBytes(1);
				DCHU.WriteAppSettings(6, 253, 1, buffer);
				Uri uri = new Uri(_appInfo[arrayPosition].AppURI);
				await Launcher.LaunchUriAsync(uri);
				ChangeFocus(_appInfo[v - 1].WindowName);
			}
			else
			{
				Uri uri2 = new Uri(_appInfo[arrayPosition].AppURI);
				await Launcher.LaunchUriAsync(uri2);
				ChangeFocus(_appInfo[v - 1].WindowName);
			}
		}

		private void Window_ContentRendered(object sender, EventArgs e)
		{
			((Window)this).Topmost = false;
		}

		private TextBlock NewTextBlockForToolTip(string text, int width)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Expected Obj, but got Unknown
			TextBlock val = new TextBlock();
			val.Text = text;
			val.FontSize = 19.0;
			val.FontFamily = new FontFamily("Arial");
			val.TextWrapping = (TextWrapping)2;
			val.Foreground = (Brush)(object)Brushes.Black;
			((FrameworkElement)val).HorizontalAlignment = (HorizontalAlignment)0;
			if (width != 0)
			{
				((FrameworkElement)val).Width = width;
			}
			return val;
		}

		[DllImport("user32.dll")]
		[return: MarshalAs(UnmanagedType.Bool)]
		private static extern bool SetForegroundWindow(IntPtr hWnd);

		[DllImport("user32.dll")]
		private static extern IntPtr FindWindow(string lp1, string lp2);

		private void ChangeFocus(string windowName)
		{
			IntPtr zero = IntPtr.Zero;
			Thread.Sleep(1000);
			zero = FindWindow(null, windowName);
			SetForegroundWindow(zero);
		}

		private void BTN_back_Click(object sender, RoutedEventArgs e)
		{
			UpdateUI();
		}

		private void Window_Closing(object sender, CancelEventArgs e)
		{
			SetReadXTUInfo(0);
			SetCC30_APP_Launch(0);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
		public void InitializeComponent()
		{
			if (!_contentLoaded)
			{
				_contentLoaded = true;
				Uri uri = new Uri("/ControlCenter30;component/page_5apps.xaml", UriKind.Relative);
				Application.LoadComponent((object)this, uri);
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
		[EditorBrowsable(EditorBrowsableState.Never)]
		void IComponentConnector.Connect(int connectionId, object target)
		{
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0117: Expected Obj, but got Unknown
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			//IL_012e: Expected Obj, but got Unknown
			//IL_013c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0146: Expected Obj, but got Unknown
			//IL_014e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0158: Expected Obj, but got Unknown
			//IL_015f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0169: Expected Obj, but got Unknown
			//IL_016f: Unknown result type (might be due to invalid IL or missing references)
			//IL_017b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0185: Expected Obj, but got Unknown
			//IL_018c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0198: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a2: Expected Obj, but got Unknown
			//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b4: Expected Obj, but got Unknown
			//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c5: Expected Obj, but got Unknown
			//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d6: Expected Obj, but got Unknown
			//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e7: Expected Obj, but got Unknown
			//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f8: Expected Obj, but got Unknown
			//IL_01ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0209: Expected Obj, but got Unknown
			//IL_0210: Unknown result type (might be due to invalid IL or missing references)
			//IL_021a: Expected Obj, but got Unknown
			//IL_0221: Unknown result type (might be due to invalid IL or missing references)
			//IL_022b: Expected Obj, but got Unknown
			//IL_0232: Unknown result type (might be due to invalid IL or missing references)
			//IL_023c: Expected Obj, but got Unknown
			//IL_0243: Unknown result type (might be due to invalid IL or missing references)
			//IL_024d: Expected Obj, but got Unknown
			//IL_0254: Unknown result type (might be due to invalid IL or missing references)
			//IL_025e: Expected Obj, but got Unknown
			//IL_0265: Unknown result type (might be due to invalid IL or missing references)
			//IL_026f: Expected Obj, but got Unknown
			//IL_0276: Unknown result type (might be due to invalid IL or missing references)
			//IL_0280: Expected Obj, but got Unknown
			//IL_0287: Unknown result type (might be due to invalid IL or missing references)
			//IL_0291: Expected Obj, but got Unknown
			//IL_0298: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a2: Expected Obj, but got Unknown
			//IL_02a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b3: Expected Obj, but got Unknown
			//IL_02ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c4: Expected Obj, but got Unknown
			//IL_02cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d5: Expected Obj, but got Unknown
			//IL_02dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e6: Expected Obj, but got Unknown
			//IL_02ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f7: Expected Obj, but got Unknown
			//IL_02fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0308: Expected Obj, but got Unknown
			//IL_0315: Unknown result type (might be due to invalid IL or missing references)
			//IL_031f: Expected Obj, but got Unknown
			//IL_032d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0337: Expected Obj, but got Unknown
			//IL_0345: Unknown result type (might be due to invalid IL or missing references)
			//IL_034f: Expected Obj, but got Unknown
			//IL_0357: Unknown result type (might be due to invalid IL or missing references)
			//IL_0361: Expected Obj, but got Unknown
			//IL_0368: Unknown result type (might be due to invalid IL or missing references)
			//IL_0372: Expected Obj, but got Unknown
			//IL_037f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0389: Expected Obj, but got Unknown
			//IL_0397: Unknown result type (might be due to invalid IL or missing references)
			//IL_03a1: Expected Obj, but got Unknown
			//IL_03af: Unknown result type (might be due to invalid IL or missing references)
			//IL_03b9: Expected Obj, but got Unknown
			//IL_03c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_03cb: Expected Obj, but got Unknown
			//IL_03d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_03dc: Expected Obj, but got Unknown
			//IL_03e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_03f3: Expected Obj, but got Unknown
			//IL_0401: Unknown result type (might be due to invalid IL or missing references)
			//IL_040b: Expected Obj, but got Unknown
			//IL_0419: Unknown result type (might be due to invalid IL or missing references)
			//IL_0423: Expected Obj, but got Unknown
			//IL_042b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0435: Expected Obj, but got Unknown
			//IL_043c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0446: Expected Obj, but got Unknown
			//IL_0453: Unknown result type (might be due to invalid IL or missing references)
			//IL_045d: Expected Obj, but got Unknown
			//IL_046b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0475: Expected Obj, but got Unknown
			//IL_0483: Unknown result type (might be due to invalid IL or missing references)
			//IL_048d: Expected Obj, but got Unknown
			//IL_0495: Unknown result type (might be due to invalid IL or missing references)
			//IL_049f: Expected Obj, but got Unknown
			//IL_04a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_04b0: Expected Obj, but got Unknown
			//IL_04bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_04c7: Expected Obj, but got Unknown
			//IL_04d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_04df: Expected Obj, but got Unknown
			//IL_04ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_04f7: Expected Obj, but got Unknown
			//IL_04ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0509: Expected Obj, but got Unknown
			//IL_0510: Unknown result type (might be due to invalid IL or missing references)
			//IL_051a: Expected Obj, but got Unknown
			//IL_0527: Unknown result type (might be due to invalid IL or missing references)
			//IL_0531: Expected Obj, but got Unknown
			//IL_0539: Unknown result type (might be due to invalid IL or missing references)
			//IL_0543: Expected Obj, but got Unknown
			//IL_0550: Unknown result type (might be due to invalid IL or missing references)
			//IL_055a: Expected Obj, but got Unknown
			//IL_0562: Unknown result type (might be due to invalid IL or missing references)
			//IL_056c: Expected Obj, but got Unknown
			//IL_0579: Unknown result type (might be due to invalid IL or missing references)
			//IL_0583: Expected Obj, but got Unknown
			//IL_058b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0595: Expected Obj, but got Unknown
			//IL_059c: Unknown result type (might be due to invalid IL or missing references)
			//IL_05a6: Expected Obj, but got Unknown
			//IL_05ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_05b7: Expected Obj, but got Unknown
			//IL_05c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_05ce: Expected Obj, but got Unknown
			//IL_05d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_05e0: Expected Obj, but got Unknown
			//IL_05ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_05f7: Expected Obj, but got Unknown
			//IL_05ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0609: Expected Obj, but got Unknown
			//IL_0616: Unknown result type (might be due to invalid IL or missing references)
			//IL_0620: Expected Obj, but got Unknown
			//IL_0628: Unknown result type (might be due to invalid IL or missing references)
			//IL_0632: Expected Obj, but got Unknown
			//IL_063f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0649: Expected Obj, but got Unknown
			//IL_0651: Unknown result type (might be due to invalid IL or missing references)
			//IL_065b: Expected Obj, but got Unknown
			//IL_065f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0669: Expected Obj, but got Unknown
			//IL_0676: Unknown result type (might be due to invalid IL or missing references)
			//IL_0680: Expected Obj, but got Unknown
			//IL_0685: Unknown result type (might be due to invalid IL or missing references)
			//IL_068f: Expected Obj, but got Unknown
			//IL_069c: Unknown result type (might be due to invalid IL or missing references)
			//IL_06a6: Expected Obj, but got Unknown
			//IL_06ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_06b5: Expected Obj, but got Unknown
			//IL_06c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_06cc: Expected Obj, but got Unknown
			switch (connectionId)
			{
			case 1:
				((Window)(Page_5Apps)target).ContentRendered += Window_ContentRendered;
				((Window)(Page_5Apps)target).Closing += Window_Closing;
				break;
			case 2:
				Apps_5 = (Canvas)target;
				((UIElement)Apps_5).MouseLeftButtonDown += Apps_5_MouseLeftButtonDown;
				((UIElement)Apps_5).MouseMove += Apps_5_MouseMove;
				break;
			case 3:
				Apps_5_bg = (ImageBrush)target;
				break;
			case 4:
				Title_name = (Image)target;
				break;
			case 5:
				((ButtonBase)(Button)target).Click += Button_Click_Close;
				break;
			case 6:
				((ButtonBase)(Button)target).Click += Button_Click_Minimize;
				break;
			case 7:
				App1 = (Image)target;
				break;
			case 8:
				App2 = (Image)target;
				break;
			case 9:
				App3 = (Image)target;
				break;
			case 10:
				App5 = (Image)target;
				break;
			case 11:
				App4 = (Image)target;
				break;
			case 12:
				App1_label = (TextBox)target;
				break;
			case 13:
				App2_label = (TextBox)target;
				break;
			case 14:
				App3_label = (TextBox)target;
				break;
			case 15:
				App5_label = (TextBox)target;
				break;
			case 16:
				App4_label = (TextBox)target;
				break;
			case 17:
				App1_frame_bg = (Image)target;
				break;
			case 18:
				App2_frame_bg = (Image)target;
				break;
			case 19:
				App3_frame_bg = (Image)target;
				break;
			case 20:
				App5_frame_bg = (Image)target;
				break;
			case 21:
				App4_frame_bg = (Image)target;
				break;
			case 22:
				App1_Description = (TextBox)target;
				break;
			case 23:
				App2_Description = (TextBox)target;
				break;
			case 24:
				App3_Description = (TextBox)target;
				break;
			case 25:
				App5_Description = (TextBox)target;
				break;
			case 26:
				App4_Description = (TextBox)target;
				break;
			case 27:
				App1_frame = (Image)target;
				((UIElement)App1_frame).MouseEnter += App1_frame_MouseEnter;
				((UIElement)App1_frame).MouseLeave += App1_frame_MouseLeave;
				((UIElement)App1_frame).MouseDown += App1_frame_MouseDown;
				break;
			case 28:
				App1_Tooltip = (TextBlock)target;
				break;
			case 29:
				App2_frame = (Image)target;
				((UIElement)App2_frame).MouseEnter += App2_frame_MouseEnter;
				((UIElement)App2_frame).MouseLeave += App2_frame_MouseLeave;
				((UIElement)App2_frame).MouseDown += App2_frame_MouseDown;
				break;
			case 30:
				App2_Tooltip = (TextBlock)target;
				break;
			case 31:
				App3_frame = (Image)target;
				((UIElement)App3_frame).MouseEnter += App3_frame_MouseEnter;
				((UIElement)App3_frame).MouseLeave += App3_frame_MouseLeave;
				((UIElement)App3_frame).MouseDown += App3_frame_MouseDown;
				break;
			case 32:
				App3_Tooltip = (TextBlock)target;
				break;
			case 33:
				App5_frame = (Image)target;
				((UIElement)App5_frame).MouseEnter += App5_frame_MouseEnter;
				((UIElement)App5_frame).MouseLeave += App5_frame_MouseLeave;
				((UIElement)App5_frame).MouseDown += App5_frame_MouseDown;
				break;
			case 34:
				App5_Tooltip = (TextBlock)target;
				break;
			case 35:
				App4_frame = (Image)target;
				((UIElement)App4_frame).MouseEnter += App4_frame_MouseEnter;
				((UIElement)App4_frame).MouseLeave += App4_frame_MouseLeave;
				((UIElement)App4_frame).MouseDown += App4_frame_MouseDown;
				break;
			case 36:
				App4_Tooltip = (TextBlock)target;
				break;
			case 37:
				BTN_close = (Button)target;
				((ButtonBase)BTN_close).Click += Button_Click_Close;
				break;
			case 38:
				BTN_min = (Button)target;
				((ButtonBase)BTN_min).Click += Button_Click_Minimize;
				break;
			case 39:
				Apps_FnKey = (Canvas)target;
				((UIElement)Apps_FnKey).MouseLeftButtonDown += Apps_FnKey_MouseLeftButtonDown;
				break;
			case 40:
				Apps_5_bg_powermode = (ImageBrush)target;
				break;
			case 41:
				bg_system_layer3 = (Image)target;
				break;
			case 42:
				RB_performance = (RadioButton)target;
				((ButtonBase)RB_performance).Click += RB_performance_Click;
				break;
			case 43:
				RB_Entertainment = (RadioButton)target;
				((ButtonBase)RB_Entertainment).Click += RB_Entertainment_Click;
				break;
			case 44:
				RB_powerSaving = (RadioButton)target;
				((ButtonBase)RB_powerSaving).Click += RB_powerSaving_Click;
				break;
			case 45:
				RB_Quite = (RadioButton)target;
				((ButtonBase)RB_Quite).Click += RB_Quite_Click;
				break;
			case 46:
				labelBack = (Label)target;
				break;
			case 47:
				BTN_close_Copy = (Button)target;
				((ButtonBase)BTN_close_Copy).Click += Button_Click_Close;
				break;
			case 48:
				BTN_min_Copy = (Button)target;
				((ButtonBase)BTN_min_Copy).Click += Button_Click_Minimize;
				break;
			case 49:
				BTN_back = (Button)target;
				((ButtonBase)BTN_back).Click += BTN_back_Click;
				break;
			default:
				_contentLoaded = true;
				break;
			}
		}
	}
	public class Page_7Apps : Window, IComponentConnector
	{
		private enum UWPDescriptDirection
		{
			Top = 1,
			Bottom,
			Left,
			Right
		}

		private ArrayList supportArray = new ArrayList();

		private List<AppInfo> _appInfo = new List<AppInfo>();

		private bool isFnKeyOn = false;

		private string powerModeIconPath = "Image/ic_Entertainment_disable.png";

		private int powerModeValue = 3;

		private EventLog inlog;

		private EventLog outlog;

		private DispatcherTimer LoadingTimer = new DispatcherTimer();

		private DispatcherTimer ClickTimer = new DispatcherTimer();

		public EventHandler CloseUI;

		public EventHandler ReadPowerFromInsydeBuffer;

		public EventHandler MultiLanguageUpdate;

		private language lang = language.Instance;

		private Point point;

		internal Canvas Apps_7;

		internal ImageBrush Apps_7_bg;

		internal Image Title_name;

		internal TextBox App1_label;

		internal TextBox App2_label;

		internal TextBox App3_label;

		internal TextBox App4_label;

		internal TextBox App5_label;

		internal TextBox App7_label;

		internal TextBox App6_label;

		internal Image App1;

		internal Image App2;

		internal Image App3;

		internal Image App4;

		internal Image App5;

		internal Image App7;

		internal Image App6;

		internal Image App1_frame_bg;

		internal Image App2_frame_bg;

		internal Image App3_frame_bg;

		internal Image App4_frame_bg;

		internal Image App5_frame_bg;

		internal Image App7_frame_bg;

		internal Image App6_frame_bg;

		internal TextBox App1_Description;

		internal TextBox App2_Description;

		internal TextBox App3_Description;

		internal TextBox App4_Description;

		internal TextBox App5_Description;

		internal TextBox App7_Description;

		internal TextBox App6_Description;

		internal Image App1_frame;

		internal TextBlock App1_Tooltip;

		internal Image App2_frame;

		internal TextBlock App2_Tooltip;

		internal Image App3_frame;

		internal TextBlock App3_Tooltip;

		internal Image App4_frame;

		internal TextBlock App4_Tooltip;

		internal Image App5_frame;

		internal TextBlock App5_Tooltip;

		internal Image App7_frame;

		internal TextBlock App6_Tooltip;

		internal Image App6_frame;

		internal TextBlock App7_Tooltip;

		internal Button BTN_close;

		internal Button BTN_min;

		internal Canvas Apps_FnKey;

		internal ImageBrush Apps_7_bg_powermode;

		internal Image bg_system_layer3;

		internal RadioButton RB_performance;

		internal RadioButton RB_Entertainment;

		internal RadioButton RB_powerSaving;

		internal RadioButton RB_Quite;

		internal Label labelBack;

		internal Button BTN_close_Copy;

		internal Button BTN_min_Copy;

		internal Button BTN_back;

		private bool _contentLoaded;

		[DllImport("kernel32", CharSet = CharSet.Unicode)]
		public static extern int GetPrivateProfileString(string section, string key, string def, StringBuilder retStr, int bufferSize, string filePath);

		public Page_7Apps(ArrayList _supportArray)
		{
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Expected Obj, but got Unknown
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Expected Obj, but got Unknown
			ReadPowerModeInsydeBuffer();
			supportArray = _supportArray;
			GetAllAppInfo(supportArray);
			InitializeComponent();
			LoadMultiLang();
			InitAppInfo(_appInfo);
			CenterWindowOnScreen();
			InitialEventLog();
			LoadingTimer.Interval = TimeSpan.FromMilliseconds(500.0);
			LoadingTimer.Tick += Loading_Tick;
			ClickTimer.Interval = TimeSpan.FromMilliseconds(300.0);
			ClickTimer.Tick += Click_Tick;
			CloseUI = (EventHandler)Delegate.Combine(CloseUI, new EventHandler(ClosingUIEvent));
			ReadPowerFromInsydeBuffer = (EventHandler)Delegate.Combine(ReadPowerFromInsydeBuffer, new EventHandler(ReadPowerModeInsydeBuffer));
			MultiLanguageUpdate = (EventHandler)Delegate.Combine(MultiLanguageUpdate, new EventHandler(UpdateMultiLanguageEvent));
			SetSkinColor();
			DisableTooltipsForEPSON();
		}

		private void DisableTooltipsForEPSON()
		{
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Expected Obj, but got Unknown
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Expected Obj, but got Unknown
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Expected Obj, but got Unknown
			byte[] wMIPackage = DCHU.GetWMIPackage(17);
			byte b = wMIPackage[2];
			if (b != 5)
			{
				return;
			}
			Style val = new Style(typeof(ToolTip));
			((Collection<SetterBase>)(object)val.Setters).Add((SetterBase)new Setter(UIElement.VisibilityProperty, (object)(Visibility)1));
			val.Seal();
			foreach (FrameworkElement child in ((Panel)Apps_7).Children)
			{
				FrameworkElement val2 = child;
				val2.Resources.Add((object)typeof(ToolTip), (object)val);
			}
		}

		private void SetSkinColor()
		{
			//IL_019e: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ae: Expected Obj, but got Unknown
			//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e3: Expected Obj, but got Unknown
			//IL_0200: Unknown result type (might be due to invalid IL or missing references)
			//IL_0207: Expected Obj, but got Unknown
			byte[] wMIPackage = DCHU.GetWMIPackage(17);
			byte b = wMIPackage[3];
			byte b2 = wMIPackage[4];
			byte b3 = wMIPackage[5];
			if (b != 0 || b2 != 0 || b3 != 0)
			{
				CustomSkinColor.SetCustomSkinColor(b, b2, b3);
				Apps_7_bg.ImageSource = (ImageSource)(object)CustomSkinColor.SetImageName("bg_main_layer2.png");
				App1_frame_bg.Source = (ImageSource)(object)CustomSkinColor.SetImageName("btn_frame_small.png");
				App2_frame_bg.Source = (ImageSource)(object)CustomSkinColor.SetImageName("btn_frame_small.png");
				App3_frame_bg.Source = (ImageSource)(object)CustomSkinColor.SetImageName("btn_frame_small.png");
				App4_frame_bg.Source = (ImageSource)(object)CustomSkinColor.SetImageName("btn_frame_small.png");
				App5_frame_bg.Source = (ImageSource)(object)CustomSkinColor.SetImageName("btn_frame_small.png");
				App6_frame_bg.Source = (ImageSource)(object)CustomSkinColor.SetImageName("btn_frame_small.png");
				App7_frame_bg.Source = (ImageSource)(object)CustomSkinColor.SetImageName("btn_frame_long.png");
				App1_frame.Source = (ImageSource)(object)CustomSkinColor.SetImageName("btn_frame_small.png");
				App2_frame.Source = (ImageSource)(object)CustomSkinColor.SetImageName("btn_frame_small.png");
				App3_frame.Source = (ImageSource)(object)CustomSkinColor.SetImageName("btn_frame_small.png");
				App4_frame.Source = (ImageSource)(object)CustomSkinColor.SetImageName("btn_frame_small.png");
				App5_frame.Source = (ImageSource)(object)CustomSkinColor.SetImageName("btn_frame_small.png");
				App6_frame.Source = (ImageSource)(object)CustomSkinColor.SetImageName("btn_frame_small.png");
				App7_frame.Source = (ImageSource)(object)CustomSkinColor.SetImageName("btn_frame_long.png");
				Apps_7_bg_powermode.ImageSource = (ImageSource)(object)CustomSkinColor.SetImageName("bg_main_layer2.png");
				Color val = Color.FromArgb(byte.MaxValue, b, b2, b3);
				Brush background = (Brush)new SolidColorBrush(val);
				((Control)BTN_close).Background = background;
				SMBIOS sMBIOS = new SMBIOS();
				string family = sMBIOS.System.Family;
				BitmapImage source = new BitmapImage(new Uri("Image/title.png", UriKind.Relative));
				if (family.Contains("AORUS"))
				{
					source = new BitmapImage(new Uri("Image/title_AORUS.png", UriKind.Relative));
				}
				Title_name.Source = (ImageSource)(object)source;
			}
		}

		private void Click_Tick(object sender, EventArgs e)
		{
			((UIElement)App1_frame).IsEnabled = true;
			((UIElement)App2_frame).IsEnabled = true;
			((UIElement)App3_frame).IsEnabled = true;
			((UIElement)App4_frame).IsEnabled = true;
			((UIElement)App5_frame).IsEnabled = true;
			((UIElement)App6_frame).IsEnabled = true;
			((UIElement)App7_frame).IsEnabled = true;
			ClickTimer.Stop();
		}

		private void Loading_Tick(object sender, EventArgs e)
		{
			((UIElement)RB_Entertainment).IsEnabled = true;
			((UIElement)RB_performance).IsEnabled = true;
			((UIElement)RB_powerSaving).IsEnabled = true;
			((UIElement)RB_Quite).IsEnabled = true;
			Mouse.OverrideCursor = null;
		}

		private void LoadMultiLang()
		{
			((ContentControl)RB_performance).Content = lang.TranslationLanguage("_Performance");
			((ContentControl)RB_Entertainment).Content = lang.TranslationLanguage("_Entertainment");
			((ContentControl)RB_powerSaving).Content = lang.TranslationLanguage("_PowerSaving");
			((ContentControl)RB_Quite).Content = lang.TranslationLanguage("_Quiet");
			((ContentControl)labelBack).Content = lang.TranslationLanguage("_Back");
			((FrameworkElement)RB_performance).ToolTip = NewTextBlockForToolTip(lang.TranslationLanguage("_PerformanceSummary"), 300);
			((FrameworkElement)RB_Entertainment).ToolTip = NewTextBlockForToolTip(lang.TranslationLanguage("_EntertainmentSummary"), 300);
			((FrameworkElement)RB_powerSaving).ToolTip = NewTextBlockForToolTip(lang.TranslationLanguage("_PowerSavingSummary"), 0);
			((FrameworkElement)RB_Quite).ToolTip = NewTextBlockForToolTip(lang.TranslationLanguage("_QuiteSummary"), 300);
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
			if (((string)param).Contains("clevofnkey^202") || ((string)param).Contains("Set PowerMode:"))
			{
				DebugLog.WriteDbgLog2Outlog("CC3.0, Received 202");
				ReadPowerFromInsydeBuffer?.Invoke(null, null);
			}
			else if (((string)param).Contains("clevofnkey^204"))
			{
				CloseUI?.Invoke(null, null);
			}
			else if (((string)param).Contains("clevofnkey^102"))
			{
				MultiLanguageUpdate?.Invoke(null, null);
			}
		}

		private void UpdateMultiLanguageEvent(object sender, EventArgs e)
		{
			((DispatcherObject)this).Dispatcher.BeginInvoke((Delegate)(Action)(() =>
			{
				_appInfo.Clear();
				GetAllAppInfo(supportArray);
				InitAppInfo(_appInfo);
				LoadMultiLang();
			}), Array.Empty<object>());
		}

		public void ClosingUIEvent(object sender, EventArgs e)
		{
			((DispatcherObject)this).Dispatcher.BeginInvoke((Delegate)(Action)(() =>
			{
				SetReadXTUInfo(0);
				SetCC30_APP_Launch(0);
				Environment.Exit(Environment.ExitCode);
			}), Array.Empty<object>());
		}

		public void ReadPowerModeInsydeBuffer(object sender, EventArgs e)
		{
			((DispatcherObject)this).Dispatcher.BeginInvoke((Delegate)(Action)(() =>
			{
				ReadPowerModeInsydeBuffer();
				UpdatePowerModeIconPath();
				switch (powerModeValue)
				{
				case 0:
					((ToggleButton)RB_Quite).IsChecked = true;
					break;
				case 1:
					((ToggleButton)RB_powerSaving).IsChecked = true;
					break;
				case 2:
					((ToggleButton)RB_performance).IsChecked = true;
					break;
				case 3:
					((ToggleButton)RB_Entertainment).IsChecked = true;
					break;
				default:
					((ToggleButton)RB_Entertainment).IsChecked = true;
					break;
				}
			}), Array.Empty<object>());
		}

		private void UpdatePowerModeIconPath()
		{
			for (int i = 0; i < _appInfo.Count; i++)
			{
				if (_appInfo[i].AppURI.Contains("clevofnkey"))
				{
					_appInfo[i].AppIconPath = powerModeIconPath;
				}
			}
			InitAppInfo(_appInfo);
		}

		private void CenterWindowOnScreen()
		{
			double primaryScreenWidth = SystemParameters.PrimaryScreenWidth;
			double primaryScreenHeight = SystemParameters.PrimaryScreenHeight;
			double width = ((FrameworkElement)this).Width;
			double height = ((FrameworkElement)this).Height;
			((Window)this).Left = primaryScreenWidth / 2.0 - width / 2.0;
			((Window)this).Top = primaryScreenHeight / 2.0 - height / 2.0;
		}

		private void ReadPowerModeInsydeBuffer()
		{
			int num = -1;
			int num2 = 1;
			byte[] array = new byte[num2];
			int offset = 1;
			int page = 1;
			int num3 = DCHU.ReadAppSettings(page, offset, num2, ref array[0]);
			num = array[0];
			switch (num)
			{
			case 0:
				powerModeValue = 0;
				powerModeIconPath = "Image/ic_quite.png";
				break;
			case 1:
				powerModeValue = 1;
				powerModeIconPath = "Image/ic_power_saving.png";
				break;
			case 2:
				powerModeValue = 2;
				powerModeIconPath = "Image/ic_performance.png";
				break;
			case 3:
				powerModeValue = 3;
				powerModeIconPath = "Image/ic_entertainment.png";
				break;
			default:
				DebugLog.WriteDbgLog2Outlog("clovocc30, ReadPowerModeInsydeBuffer error, data=" + num);
				powerModeValue = 3;
				powerModeIconPath = "Image/ic_entertainment.png";
				break;
			}
		}

		private void GetAllAppInfo(ArrayList supportArray)
		{
			int num = 0;
			for (int i = 0; i < supportArray.Count; i++)
			{
				if (supportArray[i].Equals(1))
				{
					string[] strAppInfo = new string[5] { "", "", "", "", "" };
					AllApp(i, ref strAppInfo);
					num++;
					AppInfo appInfo = new AppInfo();
					appInfo.AppInfoIndex = num;
					appInfo.AppLabel = strAppInfo[0];
					appInfo.AppIconPath = strAppInfo[1];
					appInfo.AppDescription = strAppInfo[2];
					appInfo.AppURI = strAppInfo[3];
					appInfo.WindowName = strAppInfo[4];
					_appInfo.Add(appInfo);
				}
			}
		}

		private void AllApp(int appArrayPos, ref string[] strAppInfo)
		{
			switch (appArrayPos)
			{
			case 0:
				strAppInfo[0] = "Power Modes";
				strAppInfo[1] = powerModeIconPath;
				strAppInfo[2] = lang.TranslationLanguage("_PowerModesSummary");
				strAppInfo[3] = "clevofnkey:";
				strAppInfo[4] = "";
				break;
			case 1:
				strAppInfo[0] = "Flexikey";
				strAppInfo[1] = "Image/ic_flexikey.png";
				strAppInfo[2] = lang.TranslationLanguage("_FlexikeySummary");
				strAppInfo[3] = "clevoflexikey:";
				strAppInfo[4] = "ControlCenter";
				break;
			case 2:
				strAppInfo[0] = "Flexiaccess";
				strAppInfo[1] = "Image/ic_flexiaccess.png";
				strAppInfo[2] = lang.TranslationLanguage("_FA20Summary");
				strAppInfo[3] = "clevofa:";
				strAppInfo[4] = "FlexiAccess";
				break;
			case 3:
				strAppInfo[0] = "LED Keyboard";
				strAppInfo[1] = "Image/ic_led.png";
				strAppInfo[2] = lang.TranslationLanguage("_LEDKeyboardSummary");
				strAppInfo[3] = "clevoperkey:";
				strAppInfo[4] = "LED Keyboard Setting";
				break;
			case 4:
				strAppInfo[0] = "LED Keyboard";
				strAppInfo[1] = "Image/ic_led.png";
				strAppInfo[2] = lang.TranslationLanguage("_LEDKeyboardSummary");
				strAppInfo[3] = "clevokeyboard:";
				strAppInfo[4] = "LED Keyboard Setting";
				break;
			case 5:
				strAppInfo[0] = "GPU Overclocking";
				strAppInfo[1] = "Image/ic_gpu.png";
				strAppInfo[2] = lang.TranslationLanguage("_GPUSummary");
				strAppInfo[3] = "clevogpu:";
				strAppInfo[4] = "GPU Overclocking";
				break;
			case 6:
				strAppInfo[0] = "CPU Overclocking";
				strAppInfo[1] = "Image/ic_cpu.png";
				strAppInfo[2] = lang.TranslationLanguage("_CPUSummary");
				strAppInfo[3] = "clevocpu:";
				strAppInfo[4] = "CPU OverClocking";
				break;
			case 7:
				strAppInfo[0] = "FAN Speed Control";
				strAppInfo[1] = "Image/ic_fan.png";
				strAppInfo[2] = lang.TranslationLanguage("_FANSummary");
				strAppInfo[3] = "clevofan:";
				strAppInfo[4] = "Fan Speed Setting";
				break;
			case 8:
				strAppInfo[0] = "Energy Save";
				strAppInfo[1] = "Image/ic_energy_save_utility_300x300.png";
				strAppInfo[2] = lang.TranslationLanguage("_EnergySaveSummary");
				strAppInfo[3] = "clevoenergy:";
				strAppInfo[4] = "Energy Save";
				break;
			case 9:
				strAppInfo[0] = "Battery Utility";
				strAppInfo[1] = "Image/ic_battery_utility_300x300.png";
				strAppInfo[2] = lang.TranslationLanguage("_BatteryUtilitySummary");
				strAppInfo[3] = "clevobattery:";
				strAppInfo[4] = "Battery Utility";
				break;
			default:
				strAppInfo = null;
				break;
			}
		}

		private void InitAppInfo(List<AppInfo> _appInfo)
		{
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Expected Obj, but got Unknown
			for (int i = 0; i < _appInfo.Count; i++)
			{
				BitmapImage source = new BitmapImage(new Uri(_appInfo[i].AppIconPath, UriKind.Relative));
				switch (i)
				{
				case 0:
					((UIElement)App1_frame).IsEnabled = true;
					App1.Source = (ImageSource)(object)source;
					App1_Description.Text = _appInfo[i].AppDescription;
					App1_label.Text = _appInfo[i].AppLabel;
					App1_Tooltip.Text = _appInfo[i].AppDescription;
					break;
				case 1:
					((UIElement)App2_frame).IsEnabled = true;
					App2.Source = (ImageSource)(object)source;
					App2_Description.Text = _appInfo[i].AppDescription;
					App2_label.Text = _appInfo[i].AppLabel;
					App2_Tooltip.Text = _appInfo[i].AppDescription;
					break;
				case 2:
					((UIElement)App3_frame).IsEnabled = true;
					App3.Source = (ImageSource)(object)source;
					App3_Description.Text = _appInfo[i].AppDescription;
					App3_label.Text = _appInfo[i].AppLabel;
					App3_Tooltip.Text = _appInfo[i].AppDescription;
					break;
				case 3:
					((UIElement)App4_frame).IsEnabled = true;
					App4.Source = (ImageSource)(object)source;
					App4_Description.Text = _appInfo[i].AppDescription;
					App4_label.Text = _appInfo[i].AppLabel;
					App4_Tooltip.Text = _appInfo[i].AppDescription;
					break;
				case 4:
					((UIElement)App5_frame).IsEnabled = true;
					App5.Source = (ImageSource)(object)source;
					App5_Description.Text = _appInfo[i].AppDescription;
					App5_label.Text = _appInfo[i].AppLabel;
					App5_Tooltip.Text = _appInfo[i].AppDescription;
					break;
				case 5:
					((UIElement)App6_frame).IsEnabled = true;
					App6.Source = (ImageSource)(object)source;
					App6_Description.Text = _appInfo[i].AppDescription;
					App6_label.Text = _appInfo[i].AppLabel;
					App6_Tooltip.Text = _appInfo[i].AppDescription;
					break;
				case 6:
					((UIElement)App7_frame).IsEnabled = true;
					App7.Source = (ImageSource)(object)source;
					App7_Description.Text = _appInfo[i].AppDescription;
					App7_label.Text = _appInfo[i].AppLabel;
					App7_Tooltip.Text = _appInfo[i].AppDescription;
					break;
				}
			}
		}

		private void UpdateUI()
		{
			if (!isFnKeyOn)
			{
				((UIElement)Apps_7).Visibility = (Visibility)1;
				((UIElement)Apps_7).IsEnabled = false;
				((UIElement)Apps_FnKey).Visibility = (Visibility)0;
				((UIElement)Apps_FnKey).IsEnabled = true;
				ReadPowerModeInsydeBuffer();
				switch (powerModeValue)
				{
				case 0:
					((ToggleButton)RB_Quite).IsChecked = true;
					break;
				case 1:
					((ToggleButton)RB_powerSaving).IsChecked = true;
					break;
				case 2:
					((ToggleButton)RB_performance).IsChecked = true;
					break;
				case 3:
					((ToggleButton)RB_Entertainment).IsChecked = true;
					break;
				default:
					((ToggleButton)RB_Entertainment).IsChecked = true;
					break;
				}
				isFnKeyOn = true;
			}
			else
			{
				((UIElement)Apps_7).Visibility = (Visibility)0;
				((UIElement)Apps_7).IsEnabled = true;
				((UIElement)Apps_FnKey).Visibility = (Visibility)1;
				((UIElement)Apps_FnKey).IsEnabled = false;
				ReadPowerModeInsydeBuffer();
				UpdatePowerModeIconPath();
				isFnKeyOn = false;
			}
		}

		private void App1_frame_MouseDown(object sender, MouseButtonEventArgs e)
		{
			((UIElement)App1_frame).IsEnabled = false;
			ClickTimer.Start();
			frame_MouseDown(1);
		}

		private void App1_frame_MouseEnter(object sender, MouseEventArgs e)
		{
		}

		private void App1_frame_MouseLeave(object sender, MouseEventArgs e)
		{
		}

		private void App2_frame_MouseDown(object sender, MouseButtonEventArgs e)
		{
			((UIElement)App2_frame).IsEnabled = false;
			ClickTimer.Start();
			frame_MouseDown(2);
		}

		private void App2_frame_MouseEnter(object sender, MouseEventArgs e)
		{
		}

		private void App2_frame_MouseLeave(object sender, MouseEventArgs e)
		{
		}

		private void App3_frame_MouseDown(object sender, MouseButtonEventArgs e)
		{
			((UIElement)App3_frame).IsEnabled = false;
			ClickTimer.Start();
			frame_MouseDown(3);
		}

		private void App3_frame_MouseEnter(object sender, MouseEventArgs e)
		{
		}

		private void App3_frame_MouseLeave(object sender, MouseEventArgs e)
		{
		}

		private void App4_frame_MouseDown(object sender, MouseButtonEventArgs e)
		{
			((UIElement)App4_frame).IsEnabled = false;
			ClickTimer.Start();
			frame_MouseDown(4);
		}

		private void App4_frame_MouseEnter(object sender, MouseEventArgs e)
		{
		}

		private void App4_frame_MouseLeave(object sender, MouseEventArgs e)
		{
		}

		private void App5_frame_MouseDown(object sender, MouseButtonEventArgs e)
		{
			((UIElement)App5_frame).IsEnabled = false;
			ClickTimer.Start();
			frame_MouseDown(5);
		}

		private void App5_frame_MouseEnter(object sender, MouseEventArgs e)
		{
		}

		private void App5_frame_MouseLeave(object sender, MouseEventArgs e)
		{
		}

		private void App6_frame_MouseDown(object sender, MouseButtonEventArgs e)
		{
			((UIElement)App6_frame).IsEnabled = false;
			ClickTimer.Start();
			frame_MouseDown(6);
		}

		private void App6_frame_MouseEnter(object sender, MouseEventArgs e)
		{
		}

		private void App6_frame_MouseLeave(object sender, MouseEventArgs e)
		{
		}

		private void App7_frame_MouseDown(object sender, MouseButtonEventArgs e)
		{
			((UIElement)App7_frame).IsEnabled = false;
			ClickTimer.Start();
			frame_MouseDown(7);
		}

		private void App7_frame_MouseEnter(object sender, MouseEventArgs e)
		{
		}

		private void App7_frame_MouseLeave(object sender, MouseEventArgs e)
		{
		}

		private void Apps_7_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
		{
			//IL_0004: Unknown result type (might be due to invalid IL or missing references)
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			point = ((MouseEventArgs)e).GetPosition((IInputElement)(object)this);
			if (point.Y < 100.0 && point.X > 213.0 && point.X < 864.0)
			{
				((Window)this).DragMove();
			}
		}

		private void Button_Click_Close(object sender, RoutedEventArgs e)
		{
			SetReadXTUInfo(0);
			SetCC30_APP_Launch(0);
			((Window)this).Close();
		}

		private void SetReadXTUInfo(int v)
		{
			byte[] bytes = BitConverter.GetBytes(v);
			DCHU.WriteAppSettings(6, 253, 1, bytes);
		}

		private void Button_Click_Minimize(object sender, RoutedEventArgs e)
		{
			((Window)this).WindowState = (WindowState)1;
		}

		private void Apps_FnKey_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
		{
			//IL_0004: Unknown result type (might be due to invalid IL or missing references)
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			point = ((MouseEventArgs)e).GetPosition((IInputElement)(object)this);
			if (point.Y < 100.0 && point.X > 213.0 && point.X < 864.0)
			{
				((Window)this).DragMove();
			}
		}

		private void RB_performance_Click(object sender, RoutedEventArgs e)
		{
			DebugLog.WriteDbgLog2Outlog("clevocc30^101^2");
			Mouse.OverrideCursor = Cursors.Wait;
			((UIElement)RB_Entertainment).IsEnabled = false;
			((UIElement)RB_performance).IsEnabled = false;
			((UIElement)RB_powerSaving).IsEnabled = false;
			((UIElement)RB_Quite).IsEnabled = false;
			LoadingTimer.Start();
		}

		private void RB_Entertainment_Click(object sender, RoutedEventArgs e)
		{
			DebugLog.WriteDbgLog2Outlog("clevocc30^101^3");
			Mouse.OverrideCursor = Cursors.Wait;
			((UIElement)RB_Entertainment).IsEnabled = false;
			((UIElement)RB_performance).IsEnabled = false;
			((UIElement)RB_powerSaving).IsEnabled = false;
			((UIElement)RB_Quite).IsEnabled = false;
			LoadingTimer.Start();
		}

		private void RB_powerSaving_Click(object sender, RoutedEventArgs e)
		{
			DebugLog.WriteDbgLog2Outlog("clevocc30^101^1");
			Mouse.OverrideCursor = Cursors.Wait;
			((UIElement)RB_Entertainment).IsEnabled = false;
			((UIElement)RB_performance).IsEnabled = false;
			((UIElement)RB_powerSaving).IsEnabled = false;
			((UIElement)RB_Quite).IsEnabled = false;
			LoadingTimer.Start();
		}

		private void RB_Quite_Click(object sender, RoutedEventArgs e)
		{
			DebugLog.WriteDbgLog2Outlog("clevocc30^101^0");
			Mouse.OverrideCursor = Cursors.Wait;
			((UIElement)RB_Entertainment).IsEnabled = false;
			((UIElement)RB_performance).IsEnabled = false;
			((UIElement)RB_powerSaving).IsEnabled = false;
			((UIElement)RB_Quite).IsEnabled = false;
			LoadingTimer.Start();
		}

		public int SetCC30_APP_Launch(int value)
		{
			int page = 1;
			int offset = 7;
			byte[] bytes = BitConverter.GetBytes(value);
			int length = 1;
			DCHU.WriteAppSettings(page, offset, length, bytes);
			return 1;
		}

		private void Apps_7_MouseMove(object sender, MouseEventArgs e)
		{
			//IL_0004: Unknown result type (might be due to invalid IL or missing references)
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			point = e.GetPosition((IInputElement)(object)this);
			if (point.Y < 100.0 && point.X > 213.0 && point.X < 864.0)
			{
				Mouse.OverrideCursor = Cursors.SizeAll;
			}
			else
			{
				Mouse.OverrideCursor = null;
			}
		}

		private async void frame_MouseDown(int v)
		{
			int arrayPosition = v - 1;
			if (_appInfo[arrayPosition].AppURI.Contains("clevofnkey"))
			{
				UpdateUI();
			}
			else if (_appInfo[arrayPosition].AppURI.Contains("clevocpu"))
			{
				byte[] buffer = BitConverter.GetBytes(1);
				DCHU.WriteAppSettings(6, 253, 1, buffer);
				Uri uri = new Uri(_appInfo[arrayPosition].AppURI);
				await Launcher.LaunchUriAsync(uri);
				ChangeFocus(_appInfo[v - 1].WindowName);
			}
			else
			{
				Uri uri2 = new Uri(_appInfo[arrayPosition].AppURI);
				await Launcher.LaunchUriAsync(uri2);
				ChangeFocus(_appInfo[v - 1].WindowName);
			}
		}

		private void Window_ContentRendered(object sender, EventArgs e)
		{
			((Window)this).Topmost = false;
		}

		private TextBlock NewTextBlockForToolTip(string text, int width)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Expected Obj, but got Unknown
			TextBlock val = new TextBlock();
			val.Text = text;
			val.FontSize = 19.0;
			val.FontFamily = new FontFamily("Arial");
			val.TextWrapping = (TextWrapping)2;
			val.Foreground = (Brush)(object)Brushes.Black;
			((FrameworkElement)val).HorizontalAlignment = (HorizontalAlignment)0;
			if (width != 0)
			{
				((FrameworkElement)val).Width = width;
			}
			return val;
		}

		[DllImport("user32.dll")]
		[return: MarshalAs(UnmanagedType.Bool)]
		private static extern bool SetForegroundWindow(IntPtr hWnd);

		[DllImport("user32.dll")]
		private static extern IntPtr FindWindow(string lp1, string lp2);

		private void ChangeFocus(string windowName)
		{
			IntPtr zero = IntPtr.Zero;
			Thread.Sleep(1000);
			zero = FindWindow(null, windowName);
			SetForegroundWindow(zero);
		}

		private void BTN_back_Click(object sender, RoutedEventArgs e)
		{
			UpdateUI();
		}

		private void Window_Closing(object sender, CancelEventArgs e)
		{
			SetReadXTUInfo(0);
			SetCC30_APP_Launch(0);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
		public void InitializeComponent()
		{
			if (!_contentLoaded)
			{
				_contentLoaded = true;
				Uri uri = new Uri("/ControlCenter30;component/page_7apps.xaml", UriKind.Relative);
				Application.LoadComponent((object)this, uri);
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
		[EditorBrowsable(EditorBrowsableState.Never)]
		void IComponentConnector.Connect(int connectionId, object target)
		{
			//IL_013d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0147: Expected Obj, but got Unknown
			//IL_0154: Unknown result type (might be due to invalid IL or missing references)
			//IL_015e: Expected Obj, but got Unknown
			//IL_016c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0176: Expected Obj, but got Unknown
			//IL_017e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0188: Expected Obj, but got Unknown
			//IL_018f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0199: Expected Obj, but got Unknown
			//IL_019f: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b5: Expected Obj, but got Unknown
			//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d2: Expected Obj, but got Unknown
			//IL_01da: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e4: Expected Obj, but got Unknown
			//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f5: Expected Obj, but got Unknown
			//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0206: Expected Obj, but got Unknown
			//IL_020d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0217: Expected Obj, but got Unknown
			//IL_021e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0228: Expected Obj, but got Unknown
			//IL_022f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0239: Expected Obj, but got Unknown
			//IL_0240: Unknown result type (might be due to invalid IL or missing references)
			//IL_024a: Expected Obj, but got Unknown
			//IL_0251: Unknown result type (might be due to invalid IL or missing references)
			//IL_025b: Expected Obj, but got Unknown
			//IL_0262: Unknown result type (might be due to invalid IL or missing references)
			//IL_026c: Expected Obj, but got Unknown
			//IL_0273: Unknown result type (might be due to invalid IL or missing references)
			//IL_027d: Expected Obj, but got Unknown
			//IL_0284: Unknown result type (might be due to invalid IL or missing references)
			//IL_028e: Expected Obj, but got Unknown
			//IL_0295: Unknown result type (might be due to invalid IL or missing references)
			//IL_029f: Expected Obj, but got Unknown
			//IL_02a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b0: Expected Obj, but got Unknown
			//IL_02b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c1: Expected Obj, but got Unknown
			//IL_02c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d2: Expected Obj, but got Unknown
			//IL_02d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e3: Expected Obj, but got Unknown
			//IL_02ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f4: Expected Obj, but got Unknown
			//IL_02fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0305: Expected Obj, but got Unknown
			//IL_030c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0316: Expected Obj, but got Unknown
			//IL_031d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0327: Expected Obj, but got Unknown
			//IL_032e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0338: Expected Obj, but got Unknown
			//IL_033f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0349: Expected Obj, but got Unknown
			//IL_0350: Unknown result type (might be due to invalid IL or missing references)
			//IL_035a: Expected Obj, but got Unknown
			//IL_0361: Unknown result type (might be due to invalid IL or missing references)
			//IL_036b: Expected Obj, but got Unknown
			//IL_0372: Unknown result type (might be due to invalid IL or missing references)
			//IL_037c: Expected Obj, but got Unknown
			//IL_0383: Unknown result type (might be due to invalid IL or missing references)
			//IL_038d: Expected Obj, but got Unknown
			//IL_0394: Unknown result type (might be due to invalid IL or missing references)
			//IL_039e: Expected Obj, but got Unknown
			//IL_03a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_03af: Expected Obj, but got Unknown
			//IL_03b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_03c0: Expected Obj, but got Unknown
			//IL_03cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_03d7: Expected Obj, but got Unknown
			//IL_03e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_03ef: Expected Obj, but got Unknown
			//IL_03fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0407: Expected Obj, but got Unknown
			//IL_040f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0419: Expected Obj, but got Unknown
			//IL_0420: Unknown result type (might be due to invalid IL or missing references)
			//IL_042a: Expected Obj, but got Unknown
			//IL_0437: Unknown result type (might be due to invalid IL or missing references)
			//IL_0441: Expected Obj, but got Unknown
			//IL_044f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0459: Expected Obj, but got Unknown
			//IL_0467: Unknown result type (might be due to invalid IL or missing references)
			//IL_0471: Expected Obj, but got Unknown
			//IL_0479: Unknown result type (might be due to invalid IL or missing references)
			//IL_0483: Expected Obj, but got Unknown
			//IL_048a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0494: Expected Obj, but got Unknown
			//IL_04a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_04ab: Expected Obj, but got Unknown
			//IL_04b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_04c3: Expected Obj, but got Unknown
			//IL_04d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_04db: Expected Obj, but got Unknown
			//IL_04e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_04ed: Expected Obj, but got Unknown
			//IL_04f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_04fe: Expected Obj, but got Unknown
			//IL_050b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0515: Expected Obj, but got Unknown
			//IL_0523: Unknown result type (might be due to invalid IL or missing references)
			//IL_052d: Expected Obj, but got Unknown
			//IL_053b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0545: Expected Obj, but got Unknown
			//IL_054d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0557: Expected Obj, but got Unknown
			//IL_055e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0568: Expected Obj, but got Unknown
			//IL_0575: Unknown result type (might be due to invalid IL or missing references)
			//IL_057f: Expected Obj, but got Unknown
			//IL_058d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0597: Expected Obj, but got Unknown
			//IL_05a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_05af: Expected Obj, but got Unknown
			//IL_05b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_05c1: Expected Obj, but got Unknown
			//IL_05c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_05d2: Expected Obj, but got Unknown
			//IL_05df: Unknown result type (might be due to invalid IL or missing references)
			//IL_05e9: Expected Obj, but got Unknown
			//IL_05f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0601: Expected Obj, but got Unknown
			//IL_060f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0619: Expected Obj, but got Unknown
			//IL_0621: Unknown result type (might be due to invalid IL or missing references)
			//IL_062b: Expected Obj, but got Unknown
			//IL_0632: Unknown result type (might be due to invalid IL or missing references)
			//IL_063c: Expected Obj, but got Unknown
			//IL_0649: Unknown result type (might be due to invalid IL or missing references)
			//IL_0653: Expected Obj, but got Unknown
			//IL_0661: Unknown result type (might be due to invalid IL or missing references)
			//IL_066b: Expected Obj, but got Unknown
			//IL_0679: Unknown result type (might be due to invalid IL or missing references)
			//IL_0683: Expected Obj, but got Unknown
			//IL_068b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0695: Expected Obj, but got Unknown
			//IL_069c: Unknown result type (might be due to invalid IL or missing references)
			//IL_06a6: Expected Obj, but got Unknown
			//IL_06b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_06bd: Expected Obj, but got Unknown
			//IL_06c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_06cf: Expected Obj, but got Unknown
			//IL_06dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_06e6: Expected Obj, but got Unknown
			//IL_06ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_06f8: Expected Obj, but got Unknown
			//IL_0705: Unknown result type (might be due to invalid IL or missing references)
			//IL_070f: Expected Obj, but got Unknown
			//IL_0717: Unknown result type (might be due to invalid IL or missing references)
			//IL_0721: Expected Obj, but got Unknown
			//IL_0728: Unknown result type (might be due to invalid IL or missing references)
			//IL_0732: Expected Obj, but got Unknown
			//IL_0739: Unknown result type (might be due to invalid IL or missing references)
			//IL_0743: Expected Obj, but got Unknown
			//IL_0750: Unknown result type (might be due to invalid IL or missing references)
			//IL_075a: Expected Obj, but got Unknown
			//IL_0762: Unknown result type (might be due to invalid IL or missing references)
			//IL_076c: Expected Obj, but got Unknown
			//IL_0779: Unknown result type (might be due to invalid IL or missing references)
			//IL_0783: Expected Obj, but got Unknown
			//IL_078b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0795: Expected Obj, but got Unknown
			//IL_07a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_07ac: Expected Obj, but got Unknown
			//IL_07b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_07be: Expected Obj, but got Unknown
			//IL_07cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_07d5: Expected Obj, but got Unknown
			//IL_07dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_07e7: Expected Obj, but got Unknown
			//IL_07eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_07f5: Expected Obj, but got Unknown
			//IL_0802: Unknown result type (might be due to invalid IL or missing references)
			//IL_080c: Expected Obj, but got Unknown
			//IL_0811: Unknown result type (might be due to invalid IL or missing references)
			//IL_081b: Expected Obj, but got Unknown
			//IL_0828: Unknown result type (might be due to invalid IL or missing references)
			//IL_0832: Expected Obj, but got Unknown
			//IL_0837: Unknown result type (might be due to invalid IL or missing references)
			//IL_0841: Expected Obj, but got Unknown
			//IL_084e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0858: Expected Obj, but got Unknown
			switch (connectionId)
			{
			case 1:
				((Window)(Page_7Apps)target).ContentRendered += Window_ContentRendered;
				((Window)(Page_7Apps)target).Closing += Window_Closing;
				break;
			case 2:
				Apps_7 = (Canvas)target;
				((UIElement)Apps_7).MouseLeftButtonDown += Apps_7_MouseLeftButtonDown;
				((UIElement)Apps_7).MouseMove += Apps_7_MouseMove;
				break;
			case 3:
				Apps_7_bg = (ImageBrush)target;
				break;
			case 4:
				Title_name = (Image)target;
				break;
			case 5:
				((ButtonBase)(Button)target).Click += Button_Click_Close;
				break;
			case 6:
				((ButtonBase)(Button)target).Click += Button_Click_Minimize;
				break;
			case 7:
				App1_label = (TextBox)target;
				break;
			case 8:
				App2_label = (TextBox)target;
				break;
			case 9:
				App3_label = (TextBox)target;
				break;
			case 10:
				App4_label = (TextBox)target;
				break;
			case 11:
				App5_label = (TextBox)target;
				break;
			case 12:
				App7_label = (TextBox)target;
				break;
			case 13:
				App6_label = (TextBox)target;
				break;
			case 14:
				App1 = (Image)target;
				break;
			case 15:
				App2 = (Image)target;
				break;
			case 16:
				App3 = (Image)target;
				break;
			case 17:
				App4 = (Image)target;
				break;
			case 18:
				App5 = (Image)target;
				break;
			case 19:
				App7 = (Image)target;
				break;
			case 20:
				App6 = (Image)target;
				break;
			case 21:
				App1_frame_bg = (Image)target;
				break;
			case 22:
				App2_frame_bg = (Image)target;
				break;
			case 23:
				App3_frame_bg = (Image)target;
				break;
			case 24:
				App4_frame_bg = (Image)target;
				break;
			case 25:
				App5_frame_bg = (Image)target;
				break;
			case 26:
				App7_frame_bg = (Image)target;
				break;
			case 27:
				App6_frame_bg = (Image)target;
				break;
			case 28:
				App1_Description = (TextBox)target;
				break;
			case 29:
				App2_Description = (TextBox)target;
				break;
			case 30:
				App3_Description = (TextBox)target;
				break;
			case 31:
				App4_Description = (TextBox)target;
				break;
			case 32:
				App5_Description = (TextBox)target;
				break;
			case 33:
				App7_Description = (TextBox)target;
				break;
			case 34:
				App6_Description = (TextBox)target;
				break;
			case 35:
				App1_frame = (Image)target;
				((UIElement)App1_frame).MouseEnter += App1_frame_MouseEnter;
				((UIElement)App1_frame).MouseLeave += App1_frame_MouseLeave;
				((UIElement)App1_frame).MouseDown += App1_frame_MouseDown;
				break;
			case 36:
				App1_Tooltip = (TextBlock)target;
				break;
			case 37:
				App2_frame = (Image)target;
				((UIElement)App2_frame).MouseEnter += App2_frame_MouseEnter;
				((UIElement)App2_frame).MouseLeave += App2_frame_MouseLeave;
				((UIElement)App2_frame).MouseDown += App2_frame_MouseDown;
				break;
			case 38:
				App2_Tooltip = (TextBlock)target;
				break;
			case 39:
				App3_frame = (Image)target;
				((UIElement)App3_frame).MouseEnter += App3_frame_MouseEnter;
				((UIElement)App3_frame).MouseLeave += App3_frame_MouseLeave;
				((UIElement)App3_frame).MouseDown += App3_frame_MouseDown;
				break;
			case 40:
				App3_Tooltip = (TextBlock)target;
				break;
			case 41:
				App4_frame = (Image)target;
				((UIElement)App4_frame).MouseEnter += App4_frame_MouseEnter;
				((UIElement)App4_frame).MouseLeave += App4_frame_MouseLeave;
				((UIElement)App4_frame).MouseDown += App4_frame_MouseDown;
				break;
			case 42:
				App4_Tooltip = (TextBlock)target;
				break;
			case 43:
				App5_frame = (Image)target;
				((UIElement)App5_frame).MouseEnter += App5_frame_MouseEnter;
				((UIElement)App5_frame).MouseLeave += App5_frame_MouseLeave;
				((UIElement)App5_frame).MouseDown += App5_frame_MouseDown;
				break;
			case 44:
				App5_Tooltip = (TextBlock)target;
				break;
			case 45:
				App7_frame = (Image)target;
				((UIElement)App7_frame).MouseEnter += App7_frame_MouseEnter;
				((UIElement)App7_frame).MouseLeave += App7_frame_MouseLeave;
				((UIElement)App7_frame).MouseDown += App7_frame_MouseDown;
				break;
			case 46:
				App6_Tooltip = (TextBlock)target;
				break;
			case 47:
				App6_frame = (Image)target;
				((UIElement)App6_frame).MouseEnter += App6_frame_MouseEnter;
				((UIElement)App6_frame).MouseLeave += App6_frame_MouseLeave;
				((UIElement)App6_frame).MouseDown += App6_frame_MouseDown;
				break;
			case 48:
				App7_Tooltip = (TextBlock)target;
				break;
			case 49:
				BTN_close = (Button)target;
				((ButtonBase)BTN_close).Click += Button_Click_Close;
				break;
			case 50:
				BTN_min = (Button)target;
				((ButtonBase)BTN_min).Click += Button_Click_Minimize;
				break;
			case 51:
				Apps_FnKey = (Canvas)target;
				((UIElement)Apps_FnKey).MouseLeftButtonDown += Apps_FnKey_MouseLeftButtonDown;
				break;
			case 52:
				Apps_7_bg_powermode = (ImageBrush)target;
				break;
			case 53:
				bg_system_layer3 = (Image)target;
				break;
			case 54:
				RB_performance = (RadioButton)target;
				((ButtonBase)RB_performance).Click += RB_performance_Click;
				break;
			case 55:
				RB_Entertainment = (RadioButton)target;
				((ButtonBase)RB_Entertainment).Click += RB_Entertainment_Click;
				break;
			case 56:
				RB_powerSaving = (RadioButton)target;
				((ButtonBase)RB_powerSaving).Click += RB_powerSaving_Click;
				break;
			case 57:
				RB_Quite = (RadioButton)target;
				((ButtonBase)RB_Quite).Click += RB_Quite_Click;
				break;
			case 58:
				labelBack = (Label)target;
				break;
			case 59:
				BTN_close_Copy = (Button)target;
				((ButtonBase)BTN_close_Copy).Click += Button_Click_Close;
				break;
			case 60:
				BTN_min_Copy = (Button)target;
				((ButtonBase)BTN_min_Copy).Click += Button_Click_Minimize;
				break;
			case 61:
				BTN_back = (Button)target;
				((ButtonBase)BTN_back).Click += BTN_back_Click;
				break;
			default:
				_contentLoaded = true;
				break;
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
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Expected Obj, but got Unknown
			//IL_0135: Unknown result type (might be due to invalid IL or missing references)
			//IL_013c: Expected Obj, but got Unknown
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
				{
					oemInformation = new OEMInformation(b3, handle, array, list3.ToArray());
					list.Add(baseBoardInformation);
					string manufacture = oemInformation.Manufacture;
					break;
				}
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
	public class SupportBit
	{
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

		public bool CPUOC = false;

		public bool DTT = false;

		public bool AMD_ManualMode = false;

		public bool TurboFan = false;

		public bool PowerModeBit = false;

		public bool PowerModeBit_Quite = false;

		public bool PowerModeBit_PowerSaving = false;

		public bool PowerModeBit_Performance = false;

		public bool PowerModeBit_Entertainment = false;

		public int PowerModeUI_ID = 0;

		public bool MonitorLowRefreshRate = false;
	}
	public class UserControl_DialogBox2 : UserControl, IComponentConnector
	{
		public delegate void CancelHandler();

		public delegate void OKHandler();

		private language lang = language.Instance;

		internal UserControl_DialogBox2 UC_DialogBox;

		internal Grid DialogBox;

		internal Image Image_dialog_bg_dialog_png;

		internal Image Image_dialog_restart;

		internal Image Image_dialog_warning;

		internal Image Image_dialog_info;

		internal Button BTN_Cancel;

		internal TextBlock T_Dialog_info_Copy;

		internal TextBlock T_Dialog_info;

		internal Button BTN_OK;

		private bool _contentLoaded;

		public event CancelHandler CancelEvent;

		public event OKHandler OKEvent;

		public UserControl_DialogBox2()
		{
			InitializeComponent();
		}

		private void BTN_Cancel_Click(object sender, RoutedEventArgs e)
		{
			CancelEvent();
		}

		private void BackGroundOkEvetn()
		{
			Thread.Sleep(50);
			OKEvent();
		}

		private void BTN_OK_Click(object sender, RoutedEventArgs e)
		{
			((UIElement)UC_DialogBox).Visibility = (Visibility)1;
			Thread thread = new Thread(BackGroundOkEvetn);
			thread.Start();
		}

		public void Show(int icon, int msg)
		{
			((ContentControl)BTN_OK).Content = lang.TranslationLanguage("_OK");
			((ContentControl)BTN_Cancel).Content = lang.TranslationLanguage("_Cancel");
			switch (icon)
			{
			case 0:
				((UIElement)Image_dialog_restart).Visibility = (Visibility)1;
				((UIElement)Image_dialog_warning).Visibility = (Visibility)0;
				((UIElement)Image_dialog_info).Visibility = (Visibility)1;
				break;
			case 1:
				((UIElement)Image_dialog_restart).Visibility = (Visibility)0;
				((UIElement)Image_dialog_warning).Visibility = (Visibility)1;
				((UIElement)Image_dialog_info).Visibility = (Visibility)1;
				break;
			case 3:
				((UIElement)Image_dialog_restart).Visibility = (Visibility)1;
				((UIElement)Image_dialog_warning).Visibility = (Visibility)1;
				((UIElement)Image_dialog_info).Visibility = (Visibility)0;
				break;
			default:
				((UIElement)Image_dialog_restart).Visibility = (Visibility)1;
				((UIElement)Image_dialog_warning).Visibility = (Visibility)0;
				break;
			}
			switch (msg)
			{
			case 0:
				T_Dialog_info.Text = lang.TranslationLanguage("_MsgCPUOC");
				break;
			case 1:
				T_Dialog_info.Text = lang.TranslationLanguage("_MsgGPUOC");
				break;
			case 2:
				T_Dialog_info.Text = lang.TranslationLanguage("_MsgRestart");
				break;
			case 3:
				T_Dialog_info.Text = lang.TranslationLanguage("_MsgS3");
				break;
			case 4:
				T_Dialog_info.Text = lang.TranslationLanguage("_MsgS4");
				break;
			case 5:
				T_Dialog_info.Text = lang.TranslationLanguage("_MsgSignOut");
				break;
			case 6:
				T_Dialog_info.Text = lang.TranslationLanguage("_MsgACExit");
				((UIElement)BTN_Cancel).Visibility = (Visibility)1;
				((ContentControl)BTN_OK).Content = lang.TranslationLanguage("_Yes");
				break;
			case 7:
				T_Dialog_info.Text = lang.TranslationLanguage("_BCancel");
				((ContentControl)BTN_OK).Content = lang.TranslationLanguage("_Yes");
				((ContentControl)BTN_Cancel).Content = lang.TranslationLanguage("_No");
				break;
			case 8:
				T_Dialog_info.Text = lang.TranslationLanguage("_MsgACKeep");
				((UIElement)BTN_Cancel).Visibility = (Visibility)1;
				((ContentControl)BTN_OK).Content = lang.TranslationLanguage("_Yes");
				break;
			case 9:
				T_Dialog_info.Text = lang.TranslationLanguage("_BFinishExit");
				((ContentControl)BTN_OK).Content = lang.TranslationLanguage("_Yes");
				((ContentControl)BTN_Cancel).Content = lang.TranslationLanguage("_No");
				break;
			case 10:
				T_Dialog_info.Text = "This machine does not support.";
				((UIElement)BTN_Cancel).Visibility = (Visibility)1;
				((UIElement)BTN_OK).Visibility = (Visibility)1;
				break;
			case 11:
				T_Dialog_info.Text = "NVIDIA Device not ready.";
				((UIElement)BTN_Cancel).Visibility = (Visibility)1;
				((UIElement)BTN_OK).Visibility = (Visibility)1;
				break;
			case 12:
				T_Dialog_info_Copy.Text = "Are you sure ?";
				T_Dialog_info.Text = "Adjusting CPU voltage/frequency may reduce system stability, useful life of the system and affect system data integrity.";
				((UIElement)BTN_Cancel).Visibility = (Visibility)0;
				((UIElement)BTN_OK).Visibility = (Visibility)0;
				break;
			case 13:
				T_Dialog_info_Copy.Text = "";
				T_Dialog_info.Text = lang.TranslationLanguage("_LowRefreshRate_INFO") + "\n" + lang.TranslationLanguage("_LowRefreshRate_ON_INFO");
				((UIElement)BTN_Cancel).Visibility = (Visibility)0;
				((UIElement)BTN_OK).Visibility = (Visibility)0;
				break;
			case 14:
				T_Dialog_info_Copy.Text = "";
				T_Dialog_info.Text = lang.TranslationLanguage("_LowRefreshRate_INFO") + "\n" + lang.TranslationLanguage("_LowRefreshRate_OFF_INFO");
				((UIElement)BTN_Cancel).Visibility = (Visibility)0;
				((UIElement)BTN_OK).Visibility = (Visibility)0;
				break;
			}
			((UIElement)UC_DialogBox).Visibility = (Visibility)0;
		}

		private void UC_DialogBox_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_000d: Invalid comparison between Unknown and I4
			if ((int)((UIElement)UC_DialogBox).Visibility != 0)
			{
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
		public void InitializeComponent()
		{
			if (!_contentLoaded)
			{
				_contentLoaded = true;
				Uri uri = new Uri("/ControlCenter30;component/usercontrol_dialogbox2.xaml", UriKind.Relative);
				Application.LoadComponent((object)this, uri);
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
		[EditorBrowsable(EditorBrowsableState.Never)]
		void IComponentConnector.Connect(int connectionId, object target)
		{
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Expected Obj, but got Unknown
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Expected Obj, but got Unknown
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Expected Obj, but got Unknown
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Expected Obj, but got Unknown
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Expected Obj, but got Unknown
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Expected Obj, but got Unknown
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Expected Obj, but got Unknown
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Expected Obj, but got Unknown
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Expected Obj, but got Unknown
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Expected Obj, but got Unknown
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0100: Expected Obj, but got Unknown
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0117: Expected Obj, but got Unknown
			switch (connectionId)
			{
			case 1:
				UC_DialogBox = (UserControl_DialogBox2)target;
				((UIElement)UC_DialogBox).IsVisibleChanged += UC_DialogBox_IsVisibleChanged;
				break;
			case 2:
				DialogBox = (Grid)target;
				break;
			case 3:
				Image_dialog_bg_dialog_png = (Image)target;
				break;
			case 4:
				Image_dialog_restart = (Image)target;
				break;
			case 5:
				Image_dialog_warning = (Image)target;
				break;
			case 6:
				Image_dialog_info = (Image)target;
				break;
			case 7:
				BTN_Cancel = (Button)target;
				((ButtonBase)BTN_Cancel).Click += BTN_Cancel_Click;
				break;
			case 8:
				T_Dialog_info_Copy = (TextBlock)target;
				break;
			case 9:
				T_Dialog_info = (TextBlock)target;
				break;
			case 10:
				BTN_OK = (Button)target;
				((ButtonBase)BTN_OK).Click += BTN_OK_Click;
				break;
			default:
				_contentLoaded = true;
				break;
			}
		}
	}
	public class UserControl_DialogBox : UserControl, IComponentConnector
	{
		public delegate void CancelHandler();

		public delegate void OKHandler();

		private language lang = language.Instance;

		internal UserControl_DialogBox UC_DialogBox;

		internal Grid DialogBox;

		internal Image Image_dialog_bg_dialog_png;

		internal Image Image_dialog_restart;

		internal Image Image_dialog_warning;

		internal Button BTN_Cancel;

		internal TextBlock T_Dialog_info_Copy;

		internal TextBlock T_Dialog_info;

		internal Button BTN_OK;

		private bool _contentLoaded;

		public event CancelHandler CancelEvent;

		public event OKHandler OKEvent;

		public UserControl_DialogBox()
		{
			InitializeComponent();
		}

		private void BTN_Cancel_Click(object sender, RoutedEventArgs e)
		{
			CancelEvent();
		}

		private void BackGroundOkEvetn()
		{
			Thread.Sleep(50);
			OKEvent();
		}

		private void BTN_OK_Click(object sender, RoutedEventArgs e)
		{
			((UIElement)UC_DialogBox).Visibility = (Visibility)1;
			Thread thread = new Thread(BackGroundOkEvetn);
			thread.Start();
		}

		public void Show(int icon, int msg)
		{
			((ContentControl)BTN_OK).Content = lang.TranslationLanguage("_OK");
			((ContentControl)BTN_Cancel).Content = lang.TranslationLanguage("_Cancel");
			switch (icon)
			{
			case 0:
				((UIElement)Image_dialog_restart).Visibility = (Visibility)1;
				((UIElement)Image_dialog_warning).Visibility = (Visibility)0;
				break;
			case 1:
				((UIElement)Image_dialog_restart).Visibility = (Visibility)0;
				((UIElement)Image_dialog_warning).Visibility = (Visibility)1;
				break;
			default:
				((UIElement)Image_dialog_restart).Visibility = (Visibility)1;
				((UIElement)Image_dialog_warning).Visibility = (Visibility)0;
				break;
			}
			switch (msg)
			{
			case 0:
				T_Dialog_info.Text = lang.TranslationLanguage("_MsgCPUOC");
				break;
			case 1:
				T_Dialog_info.Text = lang.TranslationLanguage("_MsgGPUOC");
				break;
			case 2:
				T_Dialog_info.Text = lang.TranslationLanguage("_MsgRestart");
				break;
			case 3:
				T_Dialog_info.Text = lang.TranslationLanguage("_MsgS3");
				break;
			case 4:
				T_Dialog_info.Text = lang.TranslationLanguage("_MsgS4");
				break;
			case 5:
				T_Dialog_info.Text = lang.TranslationLanguage("_MsgSignOut");
				break;
			case 6:
				T_Dialog_info.Text = lang.TranslationLanguage("_MsgACExit");
				((UIElement)BTN_Cancel).Visibility = (Visibility)1;
				((ContentControl)BTN_OK).Content = lang.TranslationLanguage("_Yes");
				break;
			case 7:
				T_Dialog_info.Text = lang.TranslationLanguage("_BCancel");
				((ContentControl)BTN_OK).Content = lang.TranslationLanguage("_Yes");
				((ContentControl)BTN_Cancel).Content = lang.TranslationLanguage("_No");
				break;
			case 8:
				T_Dialog_info.Text = lang.TranslationLanguage("_MsgACKeep");
				((UIElement)BTN_Cancel).Visibility = (Visibility)1;
				((ContentControl)BTN_OK).Content = lang.TranslationLanguage("_Yes");
				break;
			case 9:
				T_Dialog_info.Text = lang.TranslationLanguage("_BFinishExit");
				((ContentControl)BTN_OK).Content = lang.TranslationLanguage("_Yes");
				((ContentControl)BTN_Cancel).Content = lang.TranslationLanguage("_No");
				break;
			case 10:
				T_Dialog_info.Text = "This machine does not support.";
				((UIElement)BTN_Cancel).Visibility = (Visibility)1;
				((UIElement)BTN_OK).Visibility = (Visibility)1;
				break;
			case 11:
				T_Dialog_info.Text = "NVIDIA Device not ready.";
				((UIElement)BTN_Cancel).Visibility = (Visibility)1;
				((UIElement)BTN_OK).Visibility = (Visibility)1;
				break;
			case 12:
				T_Dialog_info_Copy.Text = "Are you sure ?";
				T_Dialog_info.Text = "Adjusting CPU voltage/frequency may reduce system stability, useful life of the system and affect system data integrity.";
				((UIElement)BTN_Cancel).Visibility = (Visibility)0;
				((UIElement)BTN_OK).Visibility = (Visibility)0;
				break;
			case 13:
				T_Dialog_info_Copy.Text = "";
				T_Dialog_info.Text = lang.TranslationLanguage("_LowRefreshRate_INFO") + "\n" + lang.TranslationLanguage("_LowRefreshRate_ON_INFO");
				((UIElement)BTN_Cancel).Visibility = (Visibility)0;
				((UIElement)BTN_OK).Visibility = (Visibility)0;
				break;
			}
			((UIElement)UC_DialogBox).Visibility = (Visibility)0;
		}

		private void UC_DialogBox_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_000d: Invalid comparison between Unknown and I4
			if ((int)((UIElement)UC_DialogBox).Visibility != 0)
			{
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
		public void InitializeComponent()
		{
			if (!_contentLoaded)
			{
				_contentLoaded = true;
				Uri uri = new Uri("/ControlCenter30;component/usercontrol_dialogbox.xaml", UriKind.Relative);
				Application.LoadComponent((object)this, uri);
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
		[EditorBrowsable(EditorBrowsableState.Never)]
		void IComponentConnector.Connect(int connectionId, object target)
		{
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Expected Obj, but got Unknown
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Expected Obj, but got Unknown
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Expected Obj, but got Unknown
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Expected Obj, but got Unknown
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Expected Obj, but got Unknown
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Expected Obj, but got Unknown
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Expected Obj, but got Unknown
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Expected Obj, but got Unknown
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Expected Obj, but got Unknown
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Expected Obj, but got Unknown
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0102: Expected Obj, but got Unknown
			switch (connectionId)
			{
			case 1:
				UC_DialogBox = (UserControl_DialogBox)target;
				((UIElement)UC_DialogBox).IsVisibleChanged += UC_DialogBox_IsVisibleChanged;
				break;
			case 2:
				DialogBox = (Grid)target;
				break;
			case 3:
				Image_dialog_bg_dialog_png = (Image)target;
				break;
			case 4:
				Image_dialog_restart = (Image)target;
				break;
			case 5:
				Image_dialog_warning = (Image)target;
				break;
			case 6:
				BTN_Cancel = (Button)target;
				((ButtonBase)BTN_Cancel).Click += BTN_Cancel_Click;
				break;
			case 7:
				T_Dialog_info_Copy = (TextBlock)target;
				break;
			case 8:
				T_Dialog_info = (TextBlock)target;
				break;
			case 9:
				BTN_OK = (Button)target;
				((ButtonBase)BTN_OK).Click += BTN_OK_Click;
				break;
			default:
				_contentLoaded = true;
				break;
			}
		}
	}
	public class Window1 : Window, IComponentConnector
	{
		private enum UWPDescriptDirection
		{
			Top = 1,
			Bottom,
			Left,
			Right
		}

		private enum AMDMode
		{
			Auto,
			Manual
		}

		private enum AMDConvert
		{
			VoltageToIndex,
			IndexToVoltage,
			FrequencyToIndex,
			IndexToFrequency
		}

		public class AMD_CCX
		{
			public string ProcessorNameString { get; set; }

			public int TurboFrequency { get; set; }

			public int BaseFrequency { get; set; }
		}

		private ArrayList supportArray = new ArrayList();

		private List<AppInfo> _appInfo = new List<AppInfo>();

		private bool isFnKeyOn = false;

		private bool isAMDinitOK = false;

		private string powerModeIconPath = "Image/ic_Entertainment_disable.png";

		private int powerModeValue = 3;

		private byte CustomID = 0;

		private EventLog inlog;

		private EventLog outlog;

		private DispatcherTimer LoadingTimer = new DispatcherTimer();

		private DispatcherTimer ClickTimer = new DispatcherTimer();

		public EventHandler CloseUI;

		public EventHandler ReadPowerFromInsydeBuffer;

		public EventHandler MultiLanguageUpdate;

		public EventHandler ReloadUI;

		private language lang = language.Instance;

		private AMD_CCX ccx = null;

		private int Mode_From_BIOS = 0;

		private int Frequency_From_BIOS = 0;

		private float Voltage_From_BIOS = 0f;

		private double _dbRawWidth = 1068.0;

		private double _dbRawHeight = 692.0;

		private double maxW = 1068.0;

		private double maxH = 692.0;

		internal Viewbox VB_main;

		internal UniformGrid Grid_app;

		internal Button button_1;

		internal Button button_2;

		internal Button button_3;

		internal Button button_4;

		internal Button button_5;

		internal Button button_6;

		internal Button button_7;

		internal Button button_8;

		internal Canvas Apps_FnKey;

		internal Label labelBack;

		internal Button BTN_back;

		internal Grid Grid_Mode;

		internal Viewbox VB_mode;

		internal Image bg_system_layer3;

		internal RadioButton RB_performance;

		internal RadioButton RB_Entertainment;

		internal RadioButton RB_powerSaving;

		internal RadioButton RB_Quite;

		internal CheckBox CB_CPUDynamic;

		internal Grid grid_AMD_Mode;

		internal RadioButton Radio_AutoMode;

		internal RadioButton Radio_ManualMode;

		internal Grid grid_manalMode;

		internal TextBlock textBlock;

		internal Image Image_btn_cpu_voltage_selected_png;

		internal Image Image_btn_cache_ratio_override_selected_png;

		internal TextBlock textBlock_Copy;

		internal TextBlock textBlock_Copy1;

		internal TextBlock textBlock_Copy2;

		internal ComboBox ComboBox_SetVoltage;

		internal ComboBox ComboBox_SetFreq;

		internal Grid grid_DTT_TurboFan;

		internal RadioButton Radio_DTT_TurboFan;

		internal RadioButton Radio_TurboFanON;

		internal RadioButton Radio_TurboFanOFF;

		internal CheckBox CB_PanelLowRefreshRate;

		internal CheckBox CB_TurnOnTruboFan;

		internal UniformGrid Grid_NewMode;

		internal Grid Grid_NewMode_performance;

		internal RadioButton RB_performance_newUI;

		internal CheckBox CB_CPUDynamic_Copy;

		internal Grid Grid_NewMode_Entertainment;

		internal RadioButton RB_Entertainment_newUI;

		internal Grid Grid_NewMode_PowerSaving;

		internal RadioButton RB_powerSaving_newUI;

		internal CheckBox CB_PanelLowRefreshRate_new;

		internal Grid Grid_NewMode_Quiet;

		internal RadioButton RB_Quite_newUI;

		internal Image Title_name;

		internal Button BTN_close;

		internal Button BTN_min;

		internal Path title_move;

		internal UserControl_DialogBox UC_DialogBox;

		internal UserControl_DialogBox2 UC_DialogBox_panel;

		private bool _contentLoaded;

		[DllImport("kernel32", CharSet = CharSet.Unicode)]
		public static extern int GetPrivateProfileString(string section, string key, string def, StringBuilder retStr, int bufferSize, string filePath);

		public Window1()
		{
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Expected Obj, but got Unknown
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Expected Obj, but got Unknown
			ReadPowerModeInsydeBuffer();
			supportArray = App.SupportArray;
			GetAllAppInfo(supportArray);
			InitializeComponent();
			LoadMultiLang();
			InitAppInfo(_appInfo);
			CenterWindowOnScreen();
			InitialEventLog();
			LoadingTimer.Interval = TimeSpan.FromMilliseconds(500.0);
			LoadingTimer.Tick += Loading_Tick;
			ClickTimer.Interval = TimeSpan.FromMilliseconds(300.0);
			ClickTimer.Tick += Click_Tick;
			CloseUI = (EventHandler)Delegate.Combine(CloseUI, new EventHandler(ClosingUIEvent));
			ReadPowerFromInsydeBuffer = (EventHandler)Delegate.Combine(ReadPowerFromInsydeBuffer, new EventHandler(ReadPowerModeInsydeBuffer));
			MultiLanguageUpdate = (EventHandler)Delegate.Combine(MultiLanguageUpdate, new EventHandler(UpdateMultiLanguageEvent));
			ReloadUI = (EventHandler)Delegate.Combine(ReloadUI, new EventHandler(ReloadUIEvent));
			UC_DialogBox.CancelEvent += UC_DialogBox_CancelEvent;
			UC_DialogBox.OKEvent += UC_DialogBox_OKEvent;
			UC_DialogBox_panel.CancelEvent += UC_DialogBox_panel_CancelEvent;
			UC_DialogBox_panel.OKEvent += UC_DialogBox_panel_OKEvent;
			SetSkinColor();
			DisableTooltipsForEPSON();
			((UIElement)Apps_FnKey).Visibility = (Visibility)1;
			Update_PerformanceMode_UI();
			InitMode();
			Load_windowStyle();
			if (IsSupportAMD_Manual_Mode())
			{
				InitAMD();
			}
			else
			{
				SetAMDItemVisibility(isVisible: false);
			}
		}

		private void InitMode()
		{
			int num = 0;
			byte[] array = DCHU.ReadAppSettings(1, 27, 1);
			if (array[0] == 1)
			{
				Global.SupportBIT.MonitorLowRefreshRate = true;
			}
			((UIElement)Grid_NewMode_Quiet).Visibility = (Visibility)2;
			((UIElement)Grid_NewMode_PowerSaving).Visibility = (Visibility)2;
			((UIElement)Grid_NewMode_performance).Visibility = (Visibility)2;
			((UIElement)Grid_NewMode_Entertainment).Visibility = (Visibility)2;
			if (Global.SupportBIT.PowerModeBit_Quite)
			{
				((UIElement)Grid_NewMode_Quiet).Visibility = (Visibility)0;
				num++;
			}
			if (Global.SupportBIT.PowerModeBit_PowerSaving)
			{
				((UIElement)Grid_NewMode_PowerSaving).Visibility = (Visibility)0;
				num++;
				if (Global.SupportBIT.MonitorLowRefreshRate)
				{
					((UIElement)CB_PanelLowRefreshRate_new).Visibility = (Visibility)0;
				}
			}
			if (Global.SupportBIT.PowerModeBit_Performance)
			{
				((UIElement)Grid_NewMode_performance).Visibility = (Visibility)0;
				num++;
			}
			if (Global.SupportBIT.PowerModeBit_Entertainment)
			{
				((UIElement)Grid_NewMode_Entertainment).Visibility = (Visibility)0;
				num++;
			}
			if (num == 0)
			{
				((UIElement)Grid_NewMode).Visibility = (Visibility)1;
				if (Global.SupportBIT.DTT || Global.SupportBIT.TurboFan || Global.SupportBIT.MonitorLowRefreshRate)
				{
					((FrameworkElement)VB_mode).Height = 550.0;
				}
			}
			else
			{
				((UIElement)Grid_Mode).Visibility = (Visibility)1;
				((UIElement)Grid_NewMode).Visibility = (Visibility)0;
				Grid_NewMode.Columns = num;
			}
		}

		private void InitAMD()
		{
			isAMDinitOK = false;
			ReadAMDManualModeFromBIOS();
			SetAMDItemVisibility(isVisible: true);
			((ItemsControl)ComboBox_SetVoltage).Items.Clear();
			for (int i = 0; i < 1000; i++)
			{
				float num = 1550000 - i * 25000;
				((ItemsControl)ComboBox_SetVoltage).Items.Add((object)(num / 1000000f).ToString("0.000000"));
				if (num < 1000000f)
				{
					break;
				}
			}
			((ItemsControl)ComboBox_SetFreq).Items.Clear();
			int num2 = 0;
			while (true)
			{
				int num3 = 600 + num2 * 300;
				if (num3 >= ccx.TurboFrequency)
				{
					break;
				}
				((ItemsControl)ComboBox_SetFreq).Items.Insert(0, (object)num3.ToString());
				num2++;
			}
			if (!((CollectionView)((ItemsControl)ComboBox_SetFreq).Items).Contains((object)ccx.TurboFrequency.ToString()))
			{
				((ItemsControl)ComboBox_SetFreq).Items.Insert(0, (object)ccx.TurboFrequency.ToString());
			}
			if (Frequency_From_BIOS > ccx.TurboFrequency || Frequency_From_BIOS < 600)
			{
				((Selector)ComboBox_SetFreq).SelectedValue = "3600";
			}
			else
			{
				((Selector)ComboBox_SetFreq).SelectedValue = Frequency_From_BIOS.ToString();
			}
			if (Voltage_From_BIOS > 1.55f || Voltage_From_BIOS < 0.975f)
			{
				((Selector)ComboBox_SetVoltage).SelectedValue = "1.150000";
			}
			else
			{
				((Selector)ComboBox_SetVoltage).SelectedValue = Voltage_From_BIOS.ToString("#0.000000");
			}
			UpdateUI_AMDMode(Mode_From_BIOS);
			isAMDinitOK = true;
		}

		private void SetAMDItemVisibility(bool isVisible)
		{
			if (isVisible)
			{
				((FrameworkElement)VB_mode).Height = 530.0;
				((UIElement)grid_AMD_Mode).Visibility = (Visibility)0;
			}
			else
			{
				((UIElement)grid_AMD_Mode).Visibility = (Visibility)2;
			}
		}

		private void DisableTooltipsForEPSON()
		{
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Expected Obj, but got Unknown
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Expected Obj, but got Unknown
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Expected Obj, but got Unknown
			byte[] wMIPackage = DCHU.GetWMIPackage(17);
			CustomID = wMIPackage[2];
			if (CustomID != 5)
			{
				return;
			}
			Style val = new Style(typeof(ToolTip));
			((Collection<SetterBase>)(object)val.Setters).Add((SetterBase)new Setter(UIElement.VisibilityProperty, (object)(Visibility)1));
			val.Seal();
			foreach (FrameworkElement child in ((Panel)Grid_app).Children)
			{
				FrameworkElement val2 = child;
				val2.Resources.Add((object)typeof(ToolTip), (object)val);
			}
		}

		private void SetSkinColor()
		{
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Expected Obj, but got Unknown
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Expected Obj, but got Unknown
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Expected Obj, but got Unknown
			//IL_0103: Unknown result type (might be due to invalid IL or missing references)
			//IL_010a: Expected Obj, but got Unknown
			byte[] wMIPackage = DCHU.GetWMIPackage(17);
			byte b = wMIPackage[3];
			byte b2 = wMIPackage[4];
			byte b3 = wMIPackage[5];
			if (b != 0 || b2 != 0 || b3 != 0)
			{
				CustomSkinColor.SetCustomSkinColor(b, b2, b3);
				Color val = Color.FromArgb(byte.MaxValue, b, b2, b3);
				Brush background = (Brush)new SolidColorBrush(val);
				((Control)BTN_close).Background = background;
				SMBIOS sMBIOS = new SMBIOS();
				string family = sMBIOS.System.Family;
				BitmapImage source = new BitmapImage(new Uri("Image/title.png", UriKind.Relative));
				if (family.Contains("AORUS"))
				{
					source = new BitmapImage(new Uri("Image/title_AORUS.png", UriKind.Relative));
				}
				if (App.custom_id == 4 && (App.clevo_id == 20723 || App.clevo_id == 20722 || App.clevo_id == 20725 || App.clevo_id == 28914 || App.clevo_id == 28916))
				{
					source = new BitmapImage(new Uri("Image/GigaByteTitle.png", UriKind.Relative));
				}
				Title_name.Source = (ImageSource)(object)source;
			}
		}

		private void Click_Tick(object sender, EventArgs e)
		{
			((UIElement)button_1).IsEnabled = true;
			((UIElement)button_2).IsEnabled = true;
			((UIElement)button_3).IsEnabled = true;
			((UIElement)button_4).IsEnabled = true;
			((UIElement)button_5).IsEnabled = true;
			((UIElement)button_6).IsEnabled = true;
			((UIElement)button_7).IsEnabled = true;
			((UIElement)button_8).IsEnabled = true;
			ClickTimer.Stop();
		}

		private void Loading_Tick(object sender, EventArgs e)
		{
			((UIElement)RB_Entertainment).IsEnabled = true;
			((UIElement)RB_performance).IsEnabled = true;
			((UIElement)RB_powerSaving).IsEnabled = true;
			((UIElement)RB_Quite).IsEnabled = true;
			((UIElement)Grid_NewMode).IsEnabled = true;
			Mouse.OverrideCursor = null;
			LoadingTimer.Stop();
		}

		private void LoadMultiLang()
		{
			((ContentControl)RB_performance).Content = lang.TranslationLanguage("_Performance");
			if (Global.SupportBIT.PowerModeBit && Global.SupportBIT.PowerModeUI_ID == 1)
			{
				((ContentControl)RB_Entertainment).Content = lang.TranslationLanguage("_Balanced");
			}
			else
			{
				((ContentControl)RB_Entertainment).Content = lang.TranslationLanguage("_Entertainment");
			}
			((ContentControl)RB_powerSaving).Content = lang.TranslationLanguage("_PowerSaving");
			((ContentControl)RB_Quite).Content = lang.TranslationLanguage("_Quiet");
			((ContentControl)labelBack).Content = lang.TranslationLanguage("_Back");
			((FrameworkElement)RB_performance).ToolTip = NewTextBlockForToolTip(lang.TranslationLanguage("_PerformanceSummary"), 300);
			((FrameworkElement)RB_Entertainment).ToolTip = NewTextBlockForToolTip(lang.TranslationLanguage("_EntertainmentSummary"), 300);
			((FrameworkElement)RB_powerSaving).ToolTip = NewTextBlockForToolTip(lang.TranslationLanguage("_PowerSavingSummary"), 0);
			((FrameworkElement)RB_Quite).ToolTip = NewTextBlockForToolTip(lang.TranslationLanguage("_QuiteSummary"), 300);
			((ContentControl)CB_PanelLowRefreshRate).Content = lang.TranslationLanguage("_LowRefreshRate");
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
			if (((string)param).Contains("clevofnkey^202"))
			{
				DebugLog.WriteDbgLog2Outlog("CC3.0, Received 202");
				ReadPowerFromInsydeBuffer?.Invoke(null, null);
			}
			else if (((string)param).Contains("clevofnkey^204"))
			{
				CloseUI?.Invoke(null, null);
			}
			else if (((string)param).Contains("clevofnkey^102"))
			{
				MultiLanguageUpdate?.Invoke(null, null);
			}
			else if (((string)param).Contains("update") && ((string)param).Contains("cc30"))
			{
				ReloadUI?.Invoke(null, null);
			}
			else if (((string)param).Contains("clevofan^113"))
			{
				((DispatcherObject)this).Dispatcher.BeginInvoke((Delegate)(Action)(() =>
				{
					Update_PerformanceMode_UI();
				}), Array.Empty<object>());
			}
		}

		private void ReloadUIEvent(object sender, EventArgs e)
		{
			((DispatcherObject)this).Dispatcher.BeginInvoke((Delegate)(Action)(() =>
			{
				if (!isFnKeyOn)
				{
					supportArray.Clear();
					_appInfo.Clear();
					App.Init_WMI();
					supportArray = App.SupportArray;
					GetAllAppInfo(supportArray);
					InitAppInfo(_appInfo);
					DebugLog.WriteDbgLog2Outlog("CC30, Reload UI Done.");
				}
			}), Array.Empty<object>());
		}

		private void UpdateMultiLanguageEvent(object sender, EventArgs e)
		{
			((DispatcherObject)this).Dispatcher.BeginInvoke((Delegate)(Action)(() =>
			{
				_appInfo.Clear();
				GetAllAppInfo(supportArray);
				InitAppInfo(_appInfo);
				LoadMultiLang();
			}), Array.Empty<object>());
		}

		public void ClosingUIEvent(object sender, EventArgs e)
		{
			((DispatcherObject)this).Dispatcher.BeginInvoke((Delegate)(Action)(() =>
			{
				SetReadXTUInfo(0);
				SetCC30_APP_Launch(0);
				Environment.Exit(Environment.ExitCode);
			}), Array.Empty<object>());
		}

		public void ReadPowerModeInsydeBuffer(object sender, EventArgs e)
		{
			((DispatcherObject)this).Dispatcher.BeginInvoke((Delegate)(Action)(() =>
			{
				if (Mode_From_BIOS == 1 && IsSupportAMD_Manual_Mode())
				{
					InitAMD();
				}
				else
				{
					ReadPowerModeInsydeBuffer();
					UpdatePowerModeIconPath();
					((UIElement)CB_CPUDynamic).Visibility = (Visibility)1;
					((UIElement)grid_DTT_TurboFan).Visibility = (Visibility)1;
					((UIElement)CB_TurnOnTruboFan).Visibility = (Visibility)1;
					((UIElement)CB_PanelLowRefreshRate).Visibility = (Visibility)1;
					switch (powerModeValue)
					{
					case 0:
						((ToggleButton)RB_Quite).IsChecked = true;
						((ToggleButton)RB_Quite_newUI).IsChecked = true;
						Update_QuiteMode_UI();
						break;
					case 1:
						((ToggleButton)RB_powerSaving).IsChecked = true;
						((ToggleButton)RB_powerSaving_newUI).IsChecked = true;
						Update_PowerSvingMode_UI();
						break;
					case 2:
						((ToggleButton)RB_performance).IsChecked = true;
						((ToggleButton)RB_performance_newUI).IsChecked = true;
						Update_PerformanceMode_UI();
						break;
					case 3:
						((ToggleButton)RB_Entertainment).IsChecked = true;
						((ToggleButton)RB_Entertainment_newUI).IsChecked = true;
						break;
					default:
						((ToggleButton)RB_Entertainment).IsChecked = true;
						((ToggleButton)RB_Entertainment_newUI).IsChecked = true;
						break;
					}
				}
			}), Array.Empty<object>());
		}

		private void CenterWindowOnScreen()
		{
			double primaryScreenWidth = SystemParameters.PrimaryScreenWidth;
			double primaryScreenHeight = SystemParameters.PrimaryScreenHeight;
			double width = ((FrameworkElement)this).Width;
			double height = ((FrameworkElement)this).Height;
			((Window)this).Left = primaryScreenWidth / 2.0 - width / 2.0;
			((Window)this).Top = primaryScreenHeight / 2.0 - height / 2.0;
		}

		private void GetAllAppInfo(ArrayList supportArray)
		{
			int num = 0;
			for (int i = 0; i < supportArray.Count; i++)
			{
				if (supportArray[i].Equals(1))
				{
					string[] strAppInfo = new string[5] { "", "", "", "", "" };
					AllApp(i, ref strAppInfo);
					num++;
					AppInfo appInfo = new AppInfo();
					appInfo.AppInfoIndex = num;
					appInfo.AppLabel = strAppInfo[0];
					appInfo.AppIconPath = strAppInfo[1];
					appInfo.AppDescription = strAppInfo[2];
					appInfo.AppURI = strAppInfo[3];
					appInfo.WindowName = strAppInfo[4];
					_appInfo.Add(appInfo);
				}
			}
		}

		private void AllApp(int appArrayPos, ref string[] strAppInfo)
		{
			switch (appArrayPos)
			{
			case 0:
				strAppInfo[0] = "Power Modes";
				strAppInfo[1] = powerModeIconPath;
				strAppInfo[2] = lang.TranslationLanguage("_PowerModesSummary");
				strAppInfo[3] = "clevofnkey:";
				strAppInfo[4] = "";
				break;
			case 1:
				strAppInfo[0] = "Flexikey";
				strAppInfo[1] = "Image/ic_flexikey.png";
				strAppInfo[2] = lang.TranslationLanguage("_FlexikeySummary");
				strAppInfo[3] = "clevoflexikey:";
				strAppInfo[4] = "ControlCenter";
				break;
			case 2:
				strAppInfo[0] = "Flexiaccess";
				strAppInfo[1] = "Image/ic_flexiaccess.png";
				strAppInfo[2] = lang.TranslationLanguage("_FA20Summary");
				strAppInfo[3] = "clevofa:";
				strAppInfo[4] = "FlexiAccess";
				break;
			case 3:
				strAppInfo[0] = "LED Keyboard";
				strAppInfo[1] = "Image/ic_led.png";
				strAppInfo[2] = lang.TranslationLanguage("_LEDKeyboardSummary");
				strAppInfo[3] = "clevoperkey:";
				strAppInfo[4] = "LED Keyboard Setting";
				break;
			case 4:
				strAppInfo[0] = "LED Keyboard";
				strAppInfo[1] = "Image/ic_led.png";
				strAppInfo[2] = lang.TranslationLanguage("_LEDKeyboardSummary");
				strAppInfo[3] = "clevokeyboard:";
				strAppInfo[4] = "LED Keyboard Setting";
				break;
			case 5:
				strAppInfo[0] = "GPU Overclocking";
				strAppInfo[1] = "Image/ic_gpu.png";
				strAppInfo[2] = lang.TranslationLanguage("_GPUSummary");
				strAppInfo[3] = "clevogpu:";
				strAppInfo[4] = "GPU Overclocking";
				break;
			case 6:
				strAppInfo[0] = "CPU Overclocking";
				strAppInfo[1] = "Image/ic_cpu.png";
				strAppInfo[2] = lang.TranslationLanguage("_CPUSummary");
				strAppInfo[3] = "clevocpu:";
				strAppInfo[4] = "CPU OverClocking";
				break;
			case 7:
				strAppInfo[0] = "FAN Speed Control";
				strAppInfo[1] = "Image/ic_fan.png";
				strAppInfo[2] = lang.TranslationLanguage("_FANSummary");
				strAppInfo[3] = "clevofan:";
				strAppInfo[4] = "Fan Speed Setting";
				break;
			case 8:
				strAppInfo[0] = "Energy Save";
				strAppInfo[1] = "Image/ic_energy_save_utility_300x300.png";
				strAppInfo[2] = lang.TranslationLanguage("_EnergySaveSummary");
				strAppInfo[3] = "clevoenergy:";
				strAppInfo[4] = "Energy Save";
				break;
			case 9:
				strAppInfo[0] = "Battery Utility";
				strAppInfo[1] = "Image/ic_battery_utility_300x300.png";
				strAppInfo[2] = lang.TranslationLanguage("_BatteryUtilitySummary");
				strAppInfo[3] = "clevobattery:";
				strAppInfo[4] = "Battery Utility";
				break;
			default:
				strAppInfo = null;
				break;
			}
		}

		private void InitAppInfo(List<AppInfo> _appInfo)
		{
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Expected Obj, but got Unknown
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Expected Obj, but got Unknown
			//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_02cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_03d4: Unknown result type (might be due to invalid IL or missing references)
			for (int i = 0; i < _appInfo.Count; i++)
			{
				Image val = new Image();
				val.Source = (ImageSource)new BitmapImage(new Uri(_appInfo[i].AppIconPath, UriKind.Relative));
				switch (i)
				{
				case 0:
					((UIElement)button_1).IsEnabled = true;
					((ContentControl)button_1).Content = val;
					((ContentControl)button_1).ContentStringFormat = _appInfo[i].AppLabel;
					((FrameworkElement)button_1).ToolTip = _appInfo[i].AppDescription;
					((UIElement)button_1).Visibility = (Visibility)0;
					Grid_app.Columns = 1;
					break;
				case 1:
					((UIElement)button_2).IsEnabled = true;
					((ContentControl)button_2).Content = val;
					((ContentControl)button_2).ContentStringFormat = _appInfo[i].AppLabel;
					((FrameworkElement)button_2).ToolTip = _appInfo[i].AppDescription;
					((UIElement)button_2).Visibility = (Visibility)0;
					Grid_app.Columns = 2;
					break;
				case 2:
					((UIElement)button_3).IsEnabled = true;
					((ContentControl)button_3).Content = val;
					((ContentControl)button_3).ContentStringFormat = _appInfo[i].AppLabel;
					((FrameworkElement)button_3).ToolTip = _appInfo[i].AppDescription;
					((UIElement)button_3).Visibility = (Visibility)0;
					if (_appInfo.Count == 3)
					{
						((FrameworkElement)button_3).Margin = new Thickness(5.0, 5.0, -512.0, 5.0);
					}
					break;
				case 3:
					((UIElement)button_4).IsEnabled = true;
					((ContentControl)button_4).Content = val;
					((ContentControl)button_4).ContentStringFormat = _appInfo[i].AppLabel;
					((FrameworkElement)button_4).ToolTip = _appInfo[i].AppDescription;
					((UIElement)button_4).Visibility = (Visibility)0;
					break;
				case 4:
					((UIElement)button_5).IsEnabled = true;
					((ContentControl)button_5).Content = val;
					((ContentControl)button_5).ContentStringFormat = _appInfo[i].AppLabel;
					((FrameworkElement)button_5).ToolTip = _appInfo[i].AppDescription;
					((UIElement)button_5).Visibility = (Visibility)0;
					Grid_app.Columns = 3;
					if (_appInfo.Count == 5)
					{
						((FrameworkElement)button_5).Margin = new Thickness(5.0, 5.0, -339.6, 5.0);
					}
					break;
				case 5:
					((UIElement)button_6).IsEnabled = true;
					((ContentControl)button_6).Content = val;
					((ContentControl)button_6).ContentStringFormat = _appInfo[i].AppLabel;
					((FrameworkElement)button_6).ToolTip = _appInfo[i].AppDescription;
					((UIElement)button_6).Visibility = (Visibility)0;
					break;
				case 6:
					((UIElement)button_7).IsEnabled = true;
					((ContentControl)button_7).Content = val;
					((ContentControl)button_7).ContentStringFormat = _appInfo[i].AppLabel;
					((FrameworkElement)button_7).ToolTip = _appInfo[i].AppDescription;
					((UIElement)button_7).Visibility = (Visibility)0;
					Grid_app.Columns = 4;
					if (_appInfo.Count == 7)
					{
						((FrameworkElement)button_7).Margin = new Thickness(5.0, 5.0, -253.5, 5.0);
					}
					break;
				case 7:
					((UIElement)button_8).IsEnabled = true;
					((ContentControl)button_8).Content = val;
					((ContentControl)button_8).ContentStringFormat = _appInfo[i].AppLabel;
					((FrameworkElement)button_8).ToolTip = _appInfo[i].AppDescription;
					((UIElement)button_8).Visibility = (Visibility)0;
					break;
				}
			}
		}

		private void Button_Click_Close(object sender, RoutedEventArgs e)
		{
			SetReadXTUInfo(0);
			SetCC30_APP_Launch(0);
			((Window)this).Close();
		}

		private void SetReadXTUInfo(int v)
		{
			byte[] bytes = BitConverter.GetBytes(v);
			DCHU.WriteAppSettings(6, 253, 1, bytes);
		}

		private void Button_Click_Minimize(object sender, RoutedEventArgs e)
		{
			((Window)this).WindowState = (WindowState)1;
		}

		private void UpdateUI()
		{
			if (!isFnKeyOn)
			{
				((UIElement)Grid_app).Visibility = (Visibility)1;
				((UIElement)Grid_app).IsEnabled = false;
				((UIElement)Apps_FnKey).Visibility = (Visibility)0;
				((UIElement)Apps_FnKey).IsEnabled = true;
				((UIElement)CB_CPUDynamic).Visibility = (Visibility)1;
				((UIElement)grid_DTT_TurboFan).Visibility = (Visibility)1;
				((UIElement)CB_TurnOnTruboFan).Visibility = (Visibility)1;
				ReadPowerModeInsydeBuffer();
				switch (powerModeValue)
				{
				case 0:
					((ToggleButton)RB_Quite).IsChecked = true;
					((ToggleButton)RB_Quite_newUI).IsChecked = true;
					Update_QuiteMode_UI();
					break;
				case 1:
					((ToggleButton)RB_powerSaving).IsChecked = true;
					((ToggleButton)RB_powerSaving_newUI).IsChecked = true;
					Update_PowerSvingMode_UI();
					break;
				case 2:
					if (Mode_From_BIOS != 1)
					{
						((ToggleButton)RB_performance).IsChecked = true;
						((ToggleButton)RB_performance_newUI).IsChecked = true;
						Update_PerformanceMode_UI();
					}
					break;
				case 3:
					((ToggleButton)RB_Entertainment).IsChecked = true;
					((ToggleButton)RB_Entertainment_newUI).IsChecked = true;
					break;
				default:
					((ToggleButton)RB_Entertainment).IsChecked = true;
					((ToggleButton)RB_Entertainment_newUI).IsChecked = true;
					break;
				}
				isFnKeyOn = true;
			}
			else
			{
				((UIElement)Grid_app).Visibility = (Visibility)0;
				((UIElement)Grid_app).IsEnabled = true;
				((UIElement)Apps_FnKey).Visibility = (Visibility)1;
				((UIElement)Apps_FnKey).IsEnabled = false;
				ReadPowerModeInsydeBuffer();
				UpdatePowerModeIconPath();
				isFnKeyOn = false;
			}
		}

		private void RB_performance_Click(object sender, RoutedEventArgs e)
		{
			if (powerModeValue != 2)
			{
				DebugLog.WriteDbgLog2Outlog("clevocc30^101^2");
				Mouse.OverrideCursor = Cursors.Wait;
				((UIElement)RB_Entertainment).IsEnabled = false;
				((UIElement)RB_performance).IsEnabled = false;
				((UIElement)RB_powerSaving).IsEnabled = false;
				((UIElement)RB_Quite).IsEnabled = false;
				((UIElement)Grid_NewMode).IsEnabled = false;
				LoadingTimer.Start();
				((UIElement)CB_PanelLowRefreshRate).Visibility = (Visibility)1;
			}
		}

		private void RB_Entertainment_Click(object sender, RoutedEventArgs e)
		{
			if (powerModeValue != 3)
			{
				DebugLog.WriteDbgLog2Outlog("clevocc30^101^3");
				Mouse.OverrideCursor = Cursors.Wait;
				((UIElement)RB_Entertainment).IsEnabled = false;
				((UIElement)RB_performance).IsEnabled = false;
				((UIElement)RB_powerSaving).IsEnabled = false;
				((UIElement)RB_Quite).IsEnabled = false;
				((UIElement)Grid_NewMode).IsEnabled = false;
				LoadingTimer.Start();
				((UIElement)CB_CPUDynamic).Visibility = (Visibility)1;
				((UIElement)grid_DTT_TurboFan).Visibility = (Visibility)1;
				((UIElement)CB_PanelLowRefreshRate).Visibility = (Visibility)1;
				((UIElement)CB_TurnOnTruboFan).Visibility = (Visibility)1;
			}
		}

		private void RB_powerSaving_Click(object sender, RoutedEventArgs e)
		{
			if (powerModeValue != 1)
			{
				DebugLog.WriteDbgLog2Outlog("clevocc30^101^1");
				Mouse.OverrideCursor = Cursors.Wait;
				((UIElement)RB_Entertainment).IsEnabled = false;
				((UIElement)RB_performance).IsEnabled = false;
				((UIElement)RB_powerSaving).IsEnabled = false;
				((UIElement)RB_Quite).IsEnabled = false;
				((UIElement)Grid_NewMode).IsEnabled = false;
				LoadingTimer.Start();
				((UIElement)CB_CPUDynamic).Visibility = (Visibility)1;
				((UIElement)grid_DTT_TurboFan).Visibility = (Visibility)1;
				((UIElement)CB_TurnOnTruboFan).Visibility = (Visibility)1;
				((UIElement)CB_TurnOnTruboFan).Visibility = (Visibility)1;
				Update_PowerSvingMode_UI();
			}
		}

		private void RB_Quite_Click(object sender, RoutedEventArgs e)
		{
			if (powerModeValue != 0)
			{
				DebugLog.WriteDbgLog2Outlog("clevocc30^101^0");
				Mouse.OverrideCursor = Cursors.Wait;
				((UIElement)RB_Entertainment).IsEnabled = false;
				((UIElement)RB_performance).IsEnabled = false;
				((UIElement)RB_powerSaving).IsEnabled = false;
				((UIElement)RB_Quite).IsEnabled = false;
				((UIElement)Grid_NewMode).IsEnabled = false;
				LoadingTimer.Start();
				((UIElement)CB_CPUDynamic).Visibility = (Visibility)1;
				((UIElement)grid_DTT_TurboFan).Visibility = (Visibility)1;
				((UIElement)CB_PanelLowRefreshRate).Visibility = (Visibility)1;
				((UIElement)CB_TurnOnTruboFan).Visibility = (Visibility)1;
				Update_QuiteMode_UI();
			}
		}

		private void ReadPowerModeInsydeBuffer()
		{
			int num = -1;
			int num2 = 1;
			byte[] array = new byte[num2];
			int offset = 1;
			int page = 1;
			int num3 = DCHU.ReadAppSettings(page, offset, num2, ref array[0]);
			num = array[0];
			switch (num)
			{
			case 0:
				powerModeValue = 0;
				powerModeIconPath = "Image/ic_quite.png";
				break;
			case 1:
				powerModeValue = 1;
				powerModeIconPath = "Image/ic_power_saving.png";
				break;
			case 2:
				powerModeValue = 2;
				powerModeIconPath = "Image/ic_performance.png";
				break;
			case 3:
				powerModeValue = 3;
				powerModeIconPath = "Image/ic_entertainment.png";
				break;
			default:
				DebugLog.WriteDbgLog2Outlog("clovocc30, ReadPowerModeInsydeBuffer error, data=" + num);
				powerModeValue = 3;
				powerModeIconPath = "Image/ic_entertainment.png";
				break;
			}
		}

		private void UpdatePowerModeIconPath()
		{
			for (int i = 0; i < _appInfo.Count; i++)
			{
				if (_appInfo[i].AppURI.Contains("clevofnkey"))
				{
					_appInfo[i].AppIconPath = powerModeIconPath;
				}
			}
			InitAppInfo(_appInfo);
		}

		public int SetCC30_APP_Launch(int value)
		{
			int page = 1;
			int offset = 7;
			byte[] bytes = BitConverter.GetBytes(value);
			int length = 1;
			DCHU.WriteAppSettings(page, offset, length, bytes);
			return 1;
		}

		private async void frame_MouseDown(int v)
		{
			int arrayPosition = v - 1;
			if (_appInfo[arrayPosition].AppURI.Contains("clevofnkey"))
			{
				UpdateUI();
			}
			else if (_appInfo[arrayPosition].AppURI.Contains("clevocpu"))
			{
				byte[] buffer = BitConverter.GetBytes(1);
				DCHU.WriteAppSettings(6, 253, 1, buffer);
				LaunchApp("clevocpu");
				ChangeFocus(_appInfo[v - 1].WindowName);
			}
			else
			{
				LaunchApp(_appInfo[arrayPosition].AppURI);
				ChangeFocus(_appInfo[v - 1].WindowName);
			}
		}

		private async void LaunchApp(string appName)
		{
			string command = "";
			string processName = "";
			if (appName.ToLower().Contains("clevokeyboard") || appName.ToLower().Contains("clevoperkey"))
			{
				command = "w_arg253^launchapp^CLEVOCO.LedKeyboardSetting_6h6z29zh29qx0^no";
				processName = "LedKeyboardSetting";
			}
			else if (appName.ToLower().Contains("clevoflexikey"))
			{
				command = "w_arg253^launchapp^CLEVOCO.Flexikey_6h6z29zh29qx0^no";
				processName = "CC";
			}
			else if (appName.ToLower().Contains("clevofan"))
			{
				command = "w_arg253^launchapp^CLEVOCO.504814C03D814_6h6z29zh29qx0^no";
				processName = "FanSpeedSetting";
			}
			else if (appName.ToLower().Contains("clevofa"))
			{
				command = "w_arg253^launchapp^CLEVOCO.FlexiAccess_6h6z29zh29qx0^no";
				processName = "FA30";
			}
			else if (appName.ToLower().Contains("clevocpu"))
			{
				command = "w_arg253^launchapp^CLEVOCO.CPUOverclocking_6h6z29zh29qx0^no";
				processName = "CPUOC2.0";
			}
			else if (appName.ToLower().Contains("clevogpu"))
			{
				command = "w_arg253^launchapp^CLEVOCO.GPUOverclocking_6h6z29zh29qx0^no";
				processName = "GPUOverclocking";
			}
			else if (appName.ToLower().Contains("clevoenergy"))
			{
				command = "w_arg253^launchapp^CLEVOCO.EnergySaveUtility_6h6z29zh29qx0^no";
				processName = "DesktopBridge_EnergySave";
			}
			else if (appName.ToLower().Contains("clevobattery"))
			{
				command = "w_arg253^launchapp^CLEVOCO.BatteryPackUtility_6h6z29zh29qx0^no";
				processName = "BatteryPackUtility";
			}
			DebugLog.WriteLog2InLog(command);
			Thread.Sleep(1000);
			if (!IsProcessExist(processName))
			{
				Uri uri = new Uri(appName + ":");
				await Launcher.LaunchUriAsync(uri);
			}
		}

		private bool IsProcessExist(string processName)
		{
			string text = "";
			Process[] processes = Process.GetProcesses();
			Process[] array = processes;
			foreach (Process process in array)
			{
				if (process.ProcessName.ToString().Equals(processName))
				{
					return true;
				}
			}
			return false;
		}

		private void Window_ContentRendered(object sender, EventArgs e)
		{
			((Window)this).Topmost = false;
		}

		private TextBlock NewTextBlockForToolTip(string text, int width)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Expected Obj, but got Unknown
			TextBlock val = new TextBlock();
			val.Text = text;
			val.FontSize = 19.0;
			val.FontFamily = new FontFamily("Arial");
			val.TextWrapping = (TextWrapping)2;
			val.Foreground = (Brush)(object)Brushes.Black;
			((FrameworkElement)val).HorizontalAlignment = (HorizontalAlignment)0;
			if (width != 0)
			{
				((FrameworkElement)val).Width = width;
			}
			return val;
		}

		[DllImport("user32.dll")]
		[return: MarshalAs(UnmanagedType.Bool)]
		private static extern bool SetForegroundWindow(IntPtr hWnd);

		[DllImport("user32.dll")]
		private static extern IntPtr FindWindow(string lp1, string lp2);

		private void ChangeFocus(string windowName)
		{
			IntPtr zero = IntPtr.Zero;
			Thread.Sleep(2000);
			zero = FindWindow(null, windowName);
			SetForegroundWindow(zero);
		}

		private void BTN_back_Click(object sender, RoutedEventArgs e)
		{
			UpdateUI();
		}

		private void Window_Closing(object sender, CancelEventArgs e)
		{
			SetReadXTUInfo(0);
			SetCC30_APP_Launch(0);
		}

		private void title_move_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
		{
			((Window)this).DragMove();
		}

		private void button_1_Click(object sender, RoutedEventArgs e)
		{
			((UIElement)button_1).IsEnabled = false;
			ClickTimer.Start();
			frame_MouseDown(1);
		}

		private void button_2_Click(object sender, RoutedEventArgs e)
		{
			((UIElement)button_2).IsEnabled = false;
			ClickTimer.Start();
			frame_MouseDown(2);
		}

		private void button_3_Click(object sender, RoutedEventArgs e)
		{
			((UIElement)button_3).IsEnabled = false;
			ClickTimer.Start();
			frame_MouseDown(3);
		}

		private void button_4_Click(object sender, RoutedEventArgs e)
		{
			((UIElement)button_4).IsEnabled = false;
			ClickTimer.Start();
			frame_MouseDown(4);
		}

		private void button_5_Click(object sender, RoutedEventArgs e)
		{
			((UIElement)button_5).IsEnabled = false;
			ClickTimer.Start();
			frame_MouseDown(5);
		}

		private void button_6_Click(object sender, RoutedEventArgs e)
		{
			((UIElement)button_6).IsEnabled = false;
			ClickTimer.Start();
			frame_MouseDown(6);
		}

		private void button_7_Click(object sender, RoutedEventArgs e)
		{
			((UIElement)button_7).IsEnabled = false;
			ClickTimer.Start();
			frame_MouseDown(7);
		}

		private void button_8_Click(object sender, RoutedEventArgs e)
		{
			((UIElement)button_8).IsEnabled = false;
			ClickTimer.Start();
			frame_MouseDown(8);
		}

		private void Update_PerformanceMode_UI()
		{
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			((UIElement)CB_PanelLowRefreshRate).Visibility = (Visibility)1;
			if (Global.SupportBIT.DTT && Global.SupportBIT.TurboFan)
			{
				byte[] array = DCHU.ReadAppSettings(1, 32, 1);
				byte[] array2 = DCHU.ReadAppSettings(4, 8, 1);
				if (array[0] == 1)
				{
					((ToggleButton)Radio_DTT_TurboFan).IsChecked = true;
				}
				else if (array2[0] == 1)
				{
					((ToggleButton)Radio_TurboFanON).IsChecked = true;
				}
				else
				{
					((ToggleButton)Radio_TurboFanOFF).IsChecked = true;
				}
				if (((ToggleButton)RB_performance).IsChecked == true)
				{
					((UIElement)grid_DTT_TurboFan).Visibility = ((UIElement)this).Visibility;
				}
			}
			else if (Global.SupportBIT.DTT)
			{
				byte[] array3 = DCHU.ReadAppSettings(1, 32, 1);
				if (array3[0] == 1)
				{
					((ToggleButton)CB_CPUDynamic).IsChecked = true;
				}
				else
				{
					((ToggleButton)CB_CPUDynamic).IsChecked = false;
				}
				if (((ToggleButton)RB_performance).IsChecked == true)
				{
					((UIElement)CB_CPUDynamic).Visibility = (Visibility)0;
				}
				((UIElement)CB_CPUDynamic_Copy).Visibility = (Visibility)0;
			}
			else if (Global.SupportBIT.TurboFan)
			{
				((UIElement)CB_TurnOnTruboFan).Visibility = (Visibility)0;
				byte[] array4 = DCHU.ReadAppSettings(4, 8, 1);
				if (array4[0] == 1)
				{
					((ToggleButton)CB_TurnOnTruboFan).IsChecked = true;
				}
				else
				{
					((ToggleButton)CB_TurnOnTruboFan).IsChecked = false;
				}
			}
		}

		private void Update_PowerSvingMode_UI()
		{
			if (Global.SupportBIT.MonitorLowRefreshRate)
			{
				((UIElement)CB_PanelLowRefreshRate).Visibility = (Visibility)0;
				((UIElement)CB_PanelLowRefreshRate_new).Visibility = (Visibility)0;
				byte[] array = DCHU.ReadAppSettings(1, 28, 1);
				if (array[0] == 1)
				{
					((ToggleButton)CB_PanelLowRefreshRate).IsChecked = true;
				}
				else
				{
					((ToggleButton)CB_PanelLowRefreshRate).IsChecked = false;
				}
			}
		}

		private void Update_QuiteMode_UI()
		{
			if (Global.SupportBIT.MonitorLowRefreshRate && CustomID == 5)
			{
				((UIElement)CB_PanelLowRefreshRate).Visibility = (Visibility)0;
				byte[] array = DCHU.ReadAppSettings(1, 28, 1);
				if (array[0] == 1)
				{
					((ToggleButton)CB_PanelLowRefreshRate).IsChecked = true;
				}
				else
				{
					((ToggleButton)CB_PanelLowRefreshRate).IsChecked = false;
				}
			}
		}

		private void CB_CPUDynamic_Click(object sender, RoutedEventArgs e)
		{
			byte[] array = new byte[1];
			if (((ToggleButton)CB_CPUDynamic).IsChecked == true)
			{
				array[0] = 1;
				DCHU.WriteAppSettings(1, 32, 1, ref array[0]);
				DCHU.SetWMI(121, 25, 130u);
			}
			else
			{
				array[0] = 0;
				DCHU.WriteAppSettings(1, 32, 1, ref array[0]);
				DCHU.SetWMI(121, 25, 2u);
			}
		}

		private void Load_windowStyle()
		{
			double primaryScreenWidth = SystemParameters.PrimaryScreenWidth;
			double primaryScreenHeight = SystemParameters.PrimaryScreenHeight;
			float num = 1920f / (float)primaryScreenWidth;
			float num2 = 1080f / (float)primaryScreenHeight;
			maxW = Math.Round(_dbRawWidth / (double)num, 0);
			maxH = Math.Round(_dbRawHeight / (double)num2, 0);
			((FrameworkElement)this).MaxWidth = maxW;
			((FrameworkElement)this).MaxHeight = maxH;
			((FrameworkElement)VB_main).Width = ((FrameworkElement)this).MaxWidth;
			((FrameworkElement)VB_main).Height = ((FrameworkElement)this).MaxHeight;
			((FrameworkElement)this).Width = ((FrameworkElement)this).MaxWidth;
			((FrameworkElement)this).Height = ((FrameworkElement)this).MaxHeight;
		}

		private void Radio_ManualMode_Click(object sender, RoutedEventArgs e)
		{
			if (!((UIElement)grid_manalMode).IsEnabled)
			{
				UC_DialogBox.Show(0, 12);
			}
		}

		private void UC_DialogBox_CancelEvent()
		{
			UpdateUI_AMDMode(0);
			WriteAMDManualModeToBIOS(0);
			((UIElement)UC_DialogBox).Visibility = (Visibility)1;
			GC.Collect();
			GC.WaitForPendingFinalizers();
		}

		private void UC_DialogBox_OKEvent()
		{
			((DispatcherObject)this).Dispatcher.BeginInvoke((Delegate)(Action)(() =>
			{
				Console.WriteLine("get ok event");
				UpdateUI_AMDMode(1);
				WriteAMDManualModeToBIOS(1);
				int powerMode = App.GetPowerMode();
				App.SetPreviousPowerMode(powerMode);
				DebugLog.WriteDbgLog2Outlog("clevocc30^101^2");
				Thread.Sleep(500);
				DebugLog.WriteDbgLog2Outlog("clevocc30^10f^1");
				if (IsSupportAMD_Manual_Mode())
				{
					InitAMD();
				}
				((UIElement)UC_DialogBox).Visibility = (Visibility)1;
				GC.Collect();
				GC.WaitForPendingFinalizers();
			}), Array.Empty<object>());
		}

		private void UC_DialogBox_panel_CancelEvent()
		{
			((DispatcherObject)this).Dispatcher.BeginInvoke((Delegate)(Action)(() =>
			{
				if (((ToggleButton)CB_PanelLowRefreshRate).IsChecked == true)
				{
					((ToggleButton)CB_PanelLowRefreshRate).IsChecked = false;
				}
				else
				{
					((ToggleButton)CB_PanelLowRefreshRate).IsChecked = true;
				}
				((UIElement)UC_DialogBox_panel).Visibility = (Visibility)1;
				GC.Collect();
				GC.WaitForPendingFinalizers();
			}), Array.Empty<object>());
		}

		private void UC_DialogBox_panel_OKEvent()
		{
			((DispatcherObject)this).Dispatcher.BeginInvoke((Delegate)(Action)(() =>
			{
				byte[] array = new byte[1];
				if (((ToggleButton)CB_PanelLowRefreshRate).IsChecked == true)
				{
					array[0] = 1;
				}
				else
				{
					array[0] = 0;
				}
				DCHU.WriteAppSettings(1, 28, 1, array);
				DebugLog.WriteDbgLog2Outlog("clevocc30^114");
				((UIElement)UC_DialogBox_panel).Visibility = (Visibility)1;
				GC.Collect();
				GC.WaitForPendingFinalizers();
			}), Array.Empty<object>());
		}

		private void Radio_AutoMode_Click(object sender, RoutedEventArgs e)
		{
			UpdateUI_AMDMode(0);
			WriteAMDManualModeToBIOS(0);
			DebugLog.WriteDbgLog2Outlog("clevocc30^101^" + App.GetPreviousPowerMode());
			Thread.Sleep(500);
			DebugLog.WriteDbgLog2Outlog("clevocc30^10f^0");
			if (IsSupportAMD_Manual_Mode())
			{
				InitAMD();
			}
		}

		private void Button_SetVoltage_Click(object sender, RoutedEventArgs e)
		{
			WriteAMDManualModeToBIOS(1);
			DebugLog.WriteDbgLog2Outlog("clevocc30^101^2");
		}

		private void Button_SetFreq_Click(object sender, RoutedEventArgs e)
		{
			WriteAMDManualModeToBIOS(1);
			DebugLog.WriteDbgLog2Outlog("clevocc30^101^2");
		}

		private bool IsSupportAMD_Manual_Mode()
		{
			int num = 0;
			string text = (string)Registry.GetValue("HKEY_LOCAL_MACHINE\\HARDWARE\\DESCRIPTION\\System\\CentralProcessor\\0", "ProcessorNameString", "None");
			if (text.Contains("AMD") && Global.SupportBIT.AMD_ManualMode)
			{
				text = text.ToLower();
				if (ccx == null)
				{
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
				}
				return true;
			}
			return false;
		}

		private void ReadAMDManualModeFromBIOS()
		{
			byte[] array = new byte[256];
			array[0] = 7;
			array[1] = 0;
			byte[] o_buffer = new byte[256];
			DCHU.SetWMIPackageEx(4, array, ref o_buffer);
			Mode_From_BIOS = o_buffer[2];
			Frequency_From_BIOS = AMDConverTable(AMDConvert.IndexToFrequency, o_buffer[3]);
			Voltage_From_BIOS = (float)AMDConverTable(AMDConvert.IndexToVoltage, o_buffer[4]) / 1000f;
			DebugLog.WriteDbgLog2Outlog("CC3.0, Read AMD Manual Mode From BIOS, mode=" + Mode_From_BIOS + ", frequency=" + Frequency_From_BIOS + ", index=" + o_buffer[3] + ", voltage=" + Voltage_From_BIOS + ", index=" + o_buffer[4]);
		}

		private void WriteAMDManualModeToBIOS(int mode)
		{
			float num = Convert.ToSingle(((Selector)ComboBox_SetVoltage).SelectedValue);
			int input = (int)Convert.ToUInt32(((Selector)ComboBox_SetFreq).SelectedValue);
			byte[] array = new byte[256];
			array[0] = 7;
			array[1] = 1;
			array[2] = Convert.ToByte(mode);
			int value = AMDConverTable(AMDConvert.FrequencyToIndex, input);
			array[3] = Convert.ToByte(value);
			int value2 = AMDConverTable(AMDConvert.VoltageToIndex, (int)(num * 1000f));
			array[4] = Convert.ToByte(value2);
			byte[] o_buffer = new byte[256];
			DCHU.SetWMIPackageEx(4, array, ref o_buffer);
			DebugLog.WriteDbgLog2Outlog("CC3.0, Write AMD Manual Mode To BIOS, mode=" + mode + ", frequency=" + input + ", index=" + value + ", voltage=" + num + ", index=" + value2);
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
				DebugLog.WriteDbgLog2Outlog("CC3.0, AMDConverTable, error action=" + action);
				break;
			}
			return num;
		}

		private void UpdateUI_AMDMode(int mode)
		{
			if (mode == 1)
			{
				((ToggleButton)Radio_ManualMode).IsChecked = true;
				((ToggleButton)Radio_AutoMode).IsChecked = false;
				((UIElement)VB_mode).Opacity = 0.5;
				((UIElement)VB_mode).IsEnabled = false;
				((UIElement)grid_manalMode).Opacity = 1.0;
				((UIElement)grid_manalMode).IsEnabled = true;
				((ToggleButton)RB_performance).IsChecked = false;
				((ToggleButton)RB_Entertainment).IsChecked = false;
				((ToggleButton)RB_powerSaving).IsChecked = false;
				((ToggleButton)RB_Quite).IsChecked = false;
			}
			else
			{
				((ToggleButton)Radio_ManualMode).IsChecked = false;
				((ToggleButton)Radio_AutoMode).IsChecked = true;
				((UIElement)VB_mode).Opacity = 1.0;
				((UIElement)VB_mode).IsEnabled = true;
				((UIElement)grid_manalMode).Opacity = 0.5;
				((UIElement)grid_manalMode).IsEnabled = false;
			}
		}

		private void ComboBox_SetVoltage_SelectionChanged(object sender, SelectionChangedEventArgs e)
		{
			if (isAMDinitOK)
			{
				WriteAMDManualModeToBIOS(1);
				DebugLog.WriteDbgLog2Outlog("clevocc30^101^2");
			}
		}

		private void ComboBox_SetFreq_SelectionChanged(object sender, SelectionChangedEventArgs e)
		{
			if (isAMDinitOK)
			{
				WriteAMDManualModeToBIOS(1);
				DebugLog.WriteDbgLog2Outlog("clevocc30^101^2");
			}
		}

		private void Radio_DTT_TurboFan_Click(object sender, RoutedEventArgs e)
		{
			byte[] array = new byte[1];
			byte[] array2 = new byte[1];
			if (((ToggleButton)Radio_DTT_TurboFan).IsChecked == true)
			{
				array[0] = 1;
				array2[0] = 1;
				DCHU.SetWMI(121, 25, 132u);
			}
			else
			{
				array[0] = 0;
				array2[0] = 0;
				DCHU.SetWMI(121, 25, 2u);
			}
			DCHU.WriteAppSettings(1, 32, 1, ref array[0]);
			DCHU.WriteAppSettings(4, 8, 1, array2);
			DCHU.WriteAppSettings(4, 5, 1, new byte[1] { 0 });
			DebugLog.WriteDbgLog2Outlog("clevocc30^112");
		}

		private void Radio_TurboFanON_Click(object sender, RoutedEventArgs e)
		{
			if (((ToggleButton)Radio_TurboFanON).IsChecked == true)
			{
				byte[] array = new byte[1];
				byte[] array2 = new byte[1];
				array[0] = 0;
				array2[0] = 1;
				DCHU.WriteAppSettings(1, 32, 1, ref array[0]);
				DCHU.WriteAppSettings(4, 8, 1, array2);
				DCHU.SetWMI(121, 25, 4u);
				DCHU.WriteAppSettings(4, 5, 1, new byte[1] { 0 });
				DebugLog.WriteDbgLog2Outlog("clevocc30^112");
			}
		}

		private void Radio_TurboFanOFF_Click(object sender, RoutedEventArgs e)
		{
			if (((ToggleButton)Radio_TurboFanOFF).IsChecked == true)
			{
				byte[] array = new byte[1];
				byte[] array2 = new byte[1];
				array[0] = 0;
				array2[0] = 1;
				DCHU.WriteAppSettings(1, 32, 1, ref array[0]);
				DCHU.WriteAppSettings(4, 8, 1, array2);
				DCHU.SetWMI(121, 25, 2u);
				DCHU.WriteAppSettings(4, 5, 1, new byte[1] { 0 });
				DebugLog.WriteDbgLog2Outlog("clevocc30^112");
			}
		}

		public void SetFanMode(byte mode)
		{
			DCHU.SetWMI(121, 1, mode);
			if (mode == 7)
			{
				DCHU.WriteAppSettings(4, 8, 1, new byte[1] { 1 });
				return;
			}
			DCHU.WriteAppSettings(4, 5, 1, new byte[1] { mode });
			DCHU.WriteAppSettings(4, 8, 1, new byte[1] { 0 });
		}

		private void CB_PanelLowRefreshRate_Click(object sender, RoutedEventArgs e)
		{
			byte[] array = new byte[1];
			if (((ToggleButton)CB_PanelLowRefreshRate).IsChecked == true)
			{
				array[0] = 1;
				UC_DialogBox_panel.Show(3, 13);
			}
			else
			{
				array[0] = 0;
				UC_DialogBox_panel.Show(3, 14);
			}
		}

		private void CB_TurnOnTruboFan_Click(object sender, RoutedEventArgs e)
		{
			byte[] array = new byte[1];
			if (((ToggleButton)CB_TurnOnTruboFan).IsChecked == true)
			{
				DCHU.SetWMI(121, 25, 4u);
				array[0] = 1;
			}
			else
			{
				DCHU.SetWMI(121, 25, 2u);
				array[0] = 0;
			}
			DCHU.WriteAppSettings(4, 8, 1, array);
			DCHU.WriteAppSettings(4, 5, 1, new byte[1] { 0 });
			DebugLog.WriteDbgLog2Outlog("clevocc30^112");
		}

		[DebuggerNonUserCode]
		[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
		public void InitializeComponent()
		{
			if (!_contentLoaded)
			{
				_contentLoaded = true;
				Uri uri = new Uri("/ControlCenter30;component/window1.xaml", UriKind.Relative);
				Application.LoadComponent((object)this, uri);
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
		internal Delegate _CreateDelegate(Type delegateType, string handler)
		{
			return Delegate.CreateDelegate(delegateType, this, handler);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
		[EditorBrowsable(EditorBrowsableState.Never)]
		void IComponentConnector.Connect(int connectionId, object target)
		{
			//IL_012d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0137: Expected Obj, but got Unknown
			//IL_013e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0148: Expected Obj, but got Unknown
			//IL_014f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0159: Expected Obj, but got Unknown
			//IL_0166: Unknown result type (might be due to invalid IL or missing references)
			//IL_0170: Expected Obj, but got Unknown
			//IL_0178: Unknown result type (might be due to invalid IL or missing references)
			//IL_0182: Expected Obj, but got Unknown
			//IL_018f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0199: Expected Obj, but got Unknown
			//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ab: Expected Obj, but got Unknown
			//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c2: Expected Obj, but got Unknown
			//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d4: Expected Obj, but got Unknown
			//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01eb: Expected Obj, but got Unknown
			//IL_01f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fd: Expected Obj, but got Unknown
			//IL_020a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0214: Expected Obj, but got Unknown
			//IL_021c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0226: Expected Obj, but got Unknown
			//IL_0233: Unknown result type (might be due to invalid IL or missing references)
			//IL_023d: Expected Obj, but got Unknown
			//IL_0245: Unknown result type (might be due to invalid IL or missing references)
			//IL_024f: Expected Obj, but got Unknown
			//IL_025c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0266: Expected Obj, but got Unknown
			//IL_026e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0278: Expected Obj, but got Unknown
			//IL_0285: Unknown result type (might be due to invalid IL or missing references)
			//IL_028f: Expected Obj, but got Unknown
			//IL_0297: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a1: Expected Obj, but got Unknown
			//IL_02a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b2: Expected Obj, but got Unknown
			//IL_02b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c3: Expected Obj, but got Unknown
			//IL_02d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_02da: Expected Obj, but got Unknown
			//IL_02e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ec: Expected Obj, but got Unknown
			//IL_02f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_02fd: Expected Obj, but got Unknown
			//IL_0304: Unknown result type (might be due to invalid IL or missing references)
			//IL_030e: Expected Obj, but got Unknown
			//IL_0315: Unknown result type (might be due to invalid IL or missing references)
			//IL_031f: Expected Obj, but got Unknown
			//IL_032c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0336: Expected Obj, but got Unknown
			//IL_033e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0348: Expected Obj, but got Unknown
			//IL_0355: Unknown result type (might be due to invalid IL or missing references)
			//IL_035f: Expected Obj, but got Unknown
			//IL_0367: Unknown result type (might be due to invalid IL or missing references)
			//IL_0371: Expected Obj, but got Unknown
			//IL_037e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0388: Expected Obj, but got Unknown
			//IL_0390: Unknown result type (might be due to invalid IL or missing references)
			//IL_039a: Expected Obj, but got Unknown
			//IL_03a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_03b1: Expected Obj, but got Unknown
			//IL_03b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_03c3: Expected Obj, but got Unknown
			//IL_03d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_03da: Expected Obj, but got Unknown
			//IL_03e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_03ec: Expected Obj, but got Unknown
			//IL_03f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_03fd: Expected Obj, but got Unknown
			//IL_040a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0414: Expected Obj, but got Unknown
			//IL_041c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0426: Expected Obj, but got Unknown
			//IL_0433: Unknown result type (might be due to invalid IL or missing references)
			//IL_043d: Expected Obj, but got Unknown
			//IL_0445: Unknown result type (might be due to invalid IL or missing references)
			//IL_044f: Expected Obj, but got Unknown
			//IL_0456: Unknown result type (might be due to invalid IL or missing references)
			//IL_0460: Expected Obj, but got Unknown
			//IL_0467: Unknown result type (might be due to invalid IL or missing references)
			//IL_0471: Expected Obj, but got Unknown
			//IL_0478: Unknown result type (might be due to invalid IL or missing references)
			//IL_0482: Expected Obj, but got Unknown
			//IL_0489: Unknown result type (might be due to invalid IL or missing references)
			//IL_0493: Expected Obj, but got Unknown
			//IL_049a: Unknown result type (might be due to invalid IL or missing references)
			//IL_04a4: Expected Obj, but got Unknown
			//IL_04ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_04b5: Expected Obj, but got Unknown
			//IL_04bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_04c6: Expected Obj, but got Unknown
			//IL_04d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_04dd: Expected Obj, but got Unknown
			//IL_04e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_04ef: Expected Obj, but got Unknown
			//IL_04fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0506: Expected Obj, but got Unknown
			//IL_050e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0518: Expected Obj, but got Unknown
			//IL_051f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0529: Expected Obj, but got Unknown
			//IL_0536: Unknown result type (might be due to invalid IL or missing references)
			//IL_0540: Expected Obj, but got Unknown
			//IL_0548: Unknown result type (might be due to invalid IL or missing references)
			//IL_0552: Expected Obj, but got Unknown
			//IL_055f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0569: Expected Obj, but got Unknown
			//IL_0571: Unknown result type (might be due to invalid IL or missing references)
			//IL_057b: Expected Obj, but got Unknown
			//IL_0588: Unknown result type (might be due to invalid IL or missing references)
			//IL_0592: Expected Obj, but got Unknown
			//IL_059a: Unknown result type (might be due to invalid IL or missing references)
			//IL_05a4: Expected Obj, but got Unknown
			//IL_05b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_05bb: Expected Obj, but got Unknown
			//IL_05c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_05cd: Expected Obj, but got Unknown
			//IL_05da: Unknown result type (might be due to invalid IL or missing references)
			//IL_05e4: Expected Obj, but got Unknown
			//IL_05ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_05f6: Expected Obj, but got Unknown
			//IL_05fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0607: Expected Obj, but got Unknown
			//IL_060e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0618: Expected Obj, but got Unknown
			//IL_0625: Unknown result type (might be due to invalid IL or missing references)
			//IL_062f: Expected Obj, but got Unknown
			//IL_0637: Unknown result type (might be due to invalid IL or missing references)
			//IL_0641: Expected Obj, but got Unknown
			//IL_064e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0658: Expected Obj, but got Unknown
			//IL_0660: Unknown result type (might be due to invalid IL or missing references)
			//IL_066a: Expected Obj, but got Unknown
			//IL_0671: Unknown result type (might be due to invalid IL or missing references)
			//IL_067b: Expected Obj, but got Unknown
			//IL_0688: Unknown result type (might be due to invalid IL or missing references)
			//IL_0692: Expected Obj, but got Unknown
			//IL_069a: Unknown result type (might be due to invalid IL or missing references)
			//IL_06a4: Expected Obj, but got Unknown
			//IL_06ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_06b5: Expected Obj, but got Unknown
			//IL_06c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_06cc: Expected Obj, but got Unknown
			//IL_06d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_06de: Expected Obj, but got Unknown
			//IL_06eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_06f5: Expected Obj, but got Unknown
			//IL_06fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0707: Expected Obj, but got Unknown
			//IL_070e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0718: Expected Obj, but got Unknown
			//IL_0725: Unknown result type (might be due to invalid IL or missing references)
			//IL_072f: Expected Obj, but got Unknown
			//IL_0737: Unknown result type (might be due to invalid IL or missing references)
			//IL_0741: Expected Obj, but got Unknown
			//IL_0748: Unknown result type (might be due to invalid IL or missing references)
			//IL_0752: Expected Obj, but got Unknown
			//IL_075f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0769: Expected Obj, but got Unknown
			//IL_076e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0778: Expected Obj, but got Unknown
			//IL_0785: Unknown result type (might be due to invalid IL or missing references)
			//IL_078f: Expected Obj, but got Unknown
			//IL_0794: Unknown result type (might be due to invalid IL or missing references)
			//IL_079e: Expected Obj, but got Unknown
			//IL_07ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_07b5: Expected Obj, but got Unknown
			switch (connectionId)
			{
			case 1:
				((Window)(Window1)target).ContentRendered += Window_ContentRendered;
				((Window)(Window1)target).Closing += Window_Closing;
				break;
			case 2:
				VB_main = (Viewbox)target;
				break;
			case 3:
				Grid_app = (UniformGrid)target;
				break;
			case 4:
				button_1 = (Button)target;
				((ButtonBase)button_1).Click += button_1_Click;
				break;
			case 5:
				button_2 = (Button)target;
				((ButtonBase)button_2).Click += button_2_Click;
				break;
			case 6:
				button_3 = (Button)target;
				((ButtonBase)button_3).Click += button_3_Click;
				break;
			case 7:
				button_4 = (Button)target;
				((ButtonBase)button_4).Click += button_4_Click;
				break;
			case 8:
				button_5 = (Button)target;
				((ButtonBase)button_5).Click += button_5_Click;
				break;
			case 9:
				button_6 = (Button)target;
				((ButtonBase)button_6).Click += button_6_Click;
				break;
			case 10:
				button_7 = (Button)target;
				((ButtonBase)button_7).Click += button_7_Click;
				break;
			case 11:
				button_8 = (Button)target;
				((ButtonBase)button_8).Click += button_8_Click;
				break;
			case 12:
				Apps_FnKey = (Canvas)target;
				break;
			case 13:
				labelBack = (Label)target;
				break;
			case 14:
				BTN_back = (Button)target;
				((ButtonBase)BTN_back).Click += BTN_back_Click;
				break;
			case 15:
				Grid_Mode = (Grid)target;
				break;
			case 16:
				VB_mode = (Viewbox)target;
				break;
			case 17:
				bg_system_layer3 = (Image)target;
				break;
			case 18:
				RB_performance = (RadioButton)target;
				((ButtonBase)RB_performance).Click += RB_performance_Click;
				break;
			case 19:
				RB_Entertainment = (RadioButton)target;
				((ButtonBase)RB_Entertainment).Click += RB_Entertainment_Click;
				break;
			case 20:
				RB_powerSaving = (RadioButton)target;
				((ButtonBase)RB_powerSaving).Click += RB_powerSaving_Click;
				break;
			case 21:
				RB_Quite = (RadioButton)target;
				((ButtonBase)RB_Quite).Click += RB_Quite_Click;
				break;
			case 22:
				CB_CPUDynamic = (CheckBox)target;
				((ButtonBase)CB_CPUDynamic).Click += CB_CPUDynamic_Click;
				break;
			case 23:
				grid_AMD_Mode = (Grid)target;
				break;
			case 24:
				Radio_AutoMode = (RadioButton)target;
				((ButtonBase)Radio_AutoMode).Click += Radio_AutoMode_Click;
				break;
			case 25:
				Radio_ManualMode = (RadioButton)target;
				((ButtonBase)Radio_ManualMode).Click += Radio_ManualMode_Click;
				break;
			case 26:
				grid_manalMode = (Grid)target;
				break;
			case 27:
				textBlock = (TextBlock)target;
				break;
			case 28:
				Image_btn_cpu_voltage_selected_png = (Image)target;
				break;
			case 29:
				Image_btn_cache_ratio_override_selected_png = (Image)target;
				break;
			case 30:
				textBlock_Copy = (TextBlock)target;
				break;
			case 31:
				textBlock_Copy1 = (TextBlock)target;
				break;
			case 32:
				textBlock_Copy2 = (TextBlock)target;
				break;
			case 33:
				ComboBox_SetVoltage = (ComboBox)target;
				((Selector)ComboBox_SetVoltage).SelectionChanged += ComboBox_SetVoltage_SelectionChanged;
				break;
			case 34:
				ComboBox_SetFreq = (ComboBox)target;
				((Selector)ComboBox_SetFreq).SelectionChanged += ComboBox_SetFreq_SelectionChanged;
				break;
			case 35:
				grid_DTT_TurboFan = (Grid)target;
				break;
			case 36:
				Radio_DTT_TurboFan = (RadioButton)target;
				((ButtonBase)Radio_DTT_TurboFan).Click += Radio_DTT_TurboFan_Click;
				break;
			case 37:
				Radio_TurboFanON = (RadioButton)target;
				((ButtonBase)Radio_TurboFanON).Click += Radio_TurboFanON_Click;
				break;
			case 38:
				Radio_TurboFanOFF = (RadioButton)target;
				((ButtonBase)Radio_TurboFanOFF).Click += Radio_TurboFanOFF_Click;
				break;
			case 39:
				CB_PanelLowRefreshRate = (CheckBox)target;
				((ButtonBase)CB_PanelLowRefreshRate).Click += CB_PanelLowRefreshRate_Click;
				break;
			case 40:
				CB_TurnOnTruboFan = (CheckBox)target;
				((ButtonBase)CB_TurnOnTruboFan).Click += CB_TurnOnTruboFan_Click;
				break;
			case 41:
				Grid_NewMode = (UniformGrid)target;
				break;
			case 42:
				Grid_NewMode_performance = (Grid)target;
				break;
			case 43:
				RB_performance_newUI = (RadioButton)target;
				((ButtonBase)RB_performance_newUI).Click += RB_performance_Click;
				break;
			case 44:
				CB_CPUDynamic_Copy = (CheckBox)target;
				((ButtonBase)CB_CPUDynamic_Copy).Click += CB_CPUDynamic_Click;
				break;
			case 45:
				Grid_NewMode_Entertainment = (Grid)target;
				break;
			case 46:
				RB_Entertainment_newUI = (RadioButton)target;
				((ButtonBase)RB_Entertainment_newUI).Click += RB_Entertainment_Click;
				break;
			case 47:
				Grid_NewMode_PowerSaving = (Grid)target;
				break;
			case 48:
				RB_powerSaving_newUI = (RadioButton)target;
				((ButtonBase)RB_powerSaving_newUI).Click += RB_powerSaving_Click;
				break;
			case 49:
				CB_PanelLowRefreshRate_new = (CheckBox)target;
				((ButtonBase)CB_PanelLowRefreshRate_new).Click += CB_PanelLowRefreshRate_Click;
				break;
			case 50:
				Grid_NewMode_Quiet = (Grid)target;
				break;
			case 51:
				RB_Quite_newUI = (RadioButton)target;
				((ButtonBase)RB_Quite_newUI).Click += RB_Quite_Click;
				break;
			case 52:
				Title_name = (Image)target;
				break;
			case 53:
				BTN_close = (Button)target;
				((ButtonBase)BTN_close).Click += Button_Click_Close;
				break;
			case 54:
				BTN_min = (Button)target;
				((ButtonBase)BTN_min).Click += Button_Click_Minimize;
				break;
			case 55:
				title_move = (Path)target;
				((UIElement)title_move).MouseLeftButtonDown += title_move_MouseLeftButtonDown;
				break;
			case 56:
				UC_DialogBox = (UserControl_DialogBox)target;
				break;
			case 57:
				UC_DialogBox_panel = (UserControl_DialogBox2)target;
				break;
			default:
				_contentLoaded = true;
				break;
			}
		}
	}
	public class XmlRW
	{
		public static string ReadAppDescription(string filename, string strKey)
		{
			string result = "";
			try
			{
				XmlDocument xmlDocument = new XmlDocument();
				xmlDocument.Load(filename);
				XmlNodeList xmlNodeList = xmlDocument.SelectNodes("root");
				foreach (XmlNode childNode in xmlNodeList.Item(0).ChildNodes)
				{
					result = childNode.Attributes[strKey].Value;
				}
			}
			catch (NullReferenceException)
			{
				return "Read Error.";
			}
			return result;
		}

		internal static string ReadAppDescription(object xmlPath, string v)
		{
			throw new NotImplementedException();
		}
	}
	public class Global
	{
		public static SupportBit SupportBIT = new SupportBit();
	}
	public class App : Application
	{
		public static ArrayList SupportArray = new ArrayList();

		private static int AppCount = 0;

		private static int kb_type = 0;

		private static bool isFA30Installed = false;

		public static int custom_id = 0;

		public static int clevo_id = 0;

		private const int PAGE_SIZE = 256;

		private byte[] _wmi13 = null;

		[DllImport("GetProductdll.dll")]
		public static extern int GetProductID_PCI();

		private void App_Startup(object sender, StartupEventArgs e)
		{
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			CheckAppExistOrNot();
			CheckFA30Installed();
			GetWMIFlag(70, DCHU.GetWMI(70));
			kb_type = GetWmi13andReturnKBType();
			custom_id = GetWmi17andReturnCustomID();
			clevo_id = GetCLEVO_ID();
			Init_WMI();
			SetAppVersion();
			if (AppCount == 0)
			{
				MessageBox.Show("OSD Only");
				return;
			}
			Window1 window = new Window1();
			((Window)window).Show();
			((Window)window).Topmost = false;
			SetCC30_APP_Launch(1);
		}

		private bool CheckFA30Installed()
		{
			string[] directories = Directory.GetDirectories("C:\\Program Files\\WindowsApps");
			string[] array = directories;
			foreach (string text in array)
			{
				if (text.Contains("CLEVOCO.FlexiAccess"))
				{
					isFA30Installed = true;
				}
			}
			return isFA30Installed;
		}

		private void CheckAppExistOrNot()
		{
			string processName = Process.GetCurrentProcess().ProcessName;
			if (Process.GetProcessesByName(processName).GetUpperBound(0) > 0)
			{
				Environment.Exit(Environment.ExitCode);
			}
		}

		private void SetAppVersion()
		{
			int value = 1;
			int value2 = 7;
			int value3 = 0;
			int value4 = 0;
			byte[] bytes = BitConverter.GetBytes(value);
			DCHU.WriteAppSettings(0, 4, 1, ref bytes[0]);
			bytes = BitConverter.GetBytes(value2);
			DCHU.WriteAppSettings(0, 5, 1, ref bytes[0]);
			bytes = BitConverter.GetBytes(value3);
			DCHU.WriteAppSettings(0, 6, 1, ref bytes[0]);
			bytes = BitConverter.GetBytes(value4);
			DCHU.WriteAppSettings(0, 7, 1, ref bytes[0]);
		}

		public int SetCC30_APP_Launch(int value)
		{
			int page = 1;
			int offset = 7;
			byte[] bytes = BitConverter.GetBytes(value);
			int length = 1;
			DCHU.WriteAppSettings(page, offset, length, bytes);
			return 1;
		}

		private int GetWmi13andReturnKBType()
		{
			_wmi13 = new byte[256];
			DCHU.GetDCHU_Data(13, ref _wmi13[0]);
			return _wmi13[15] & 0xF;
		}

		private int GetWmi17andReturnCustomID()
		{
			byte[] wMIPackage = DCHU.GetWMIPackage(17);
			return wMIPackage[2];
		}

		private static int GetWmi122Bit23()
		{
			int data = 0;
			DCHU.GetDCHU_Data(122, ref data);
			if ((data & 0x800000) == 8388608)
			{
				return 1;
			}
			return 0;
		}

		public static void GetWMIFlag(int command, int WMI_Data)
		{
			switch (command)
			{
			case 16:
				SupportArray.Clear();
				if ((WMI_Data & 1) == 1)
				{
					SupportArray.Add(1);
					AppCount++;
				}
				else
				{
					SupportArray.Add(0);
				}
				if ((WMI_Data & 2) == 2)
				{
					SupportArray.Add(1);
					AppCount++;
				}
				else
				{
					SupportArray.Add(0);
				}
				if ((WMI_Data & 4) == 4 && isFA30Installed)
				{
					SupportArray.Add(1);
					AppCount++;
				}
				else
				{
					SupportArray.Add(0);
				}
				if ((WMI_Data & 8) == 8 || (WMI_Data & 0x10) == 16)
				{
					if (kb_type == 0 || kb_type == 4)
					{
						SupportArray.Add(0);
						SupportArray.Add(0);
					}
					else
					{
						SupportArray.Add(0);
						SupportArray.Add(1);
						AppCount++;
					}
				}
				else
				{
					SupportArray.Add(0);
					SupportArray.Add(0);
				}
				if ((WMI_Data & 0x20) == 32)
				{
					SupportArray.Add(1);
					AppCount++;
				}
				else
				{
					SupportArray.Add(0);
				}
				if ((WMI_Data & 0x40) == 64 && Global.SupportBIT.CPUOC)
				{
					SupportArray.Add(1);
					AppCount++;
				}
				else
				{
					SupportArray.Add(0);
				}
				if ((WMI_Data & 0x80) == 128)
				{
					SupportArray.Add(1);
					AppCount++;
				}
				else
				{
					SupportArray.Add(0);
				}
				if ((WMI_Data & 0x100) == 256)
				{
					SupportArray.Add(1);
					AppCount++;
				}
				else
				{
					SupportArray.Add(0);
				}
				if ((WMI_Data & 0x200) == 512)
				{
					SupportArray.Add(1);
					AppCount++;
				}
				else
				{
					SupportArray.Add(0);
				}
				break;
			case 122:
				if (((WMI_Data >> 23) & 1) == 1)
				{
					Global.SupportBIT.CPUOC = true;
				}
				break;
			case 96:
				if (((WMI_Data >> 12) & 1) == 1)
				{
					Global.SupportBIT.DTT = true;
				}
				if (((WMI_Data >> 13) & 1) == 1)
				{
					Global.SupportBIT.AMD_ManualMode = true;
				}
				break;
			}
		}

		public static int GetPowerMode()
		{
			int num = -1;
			int num2 = 1;
			byte[] array = new byte[num2];
			int offset = 1;
			int page = 1;
			int num3 = DCHU.ReadAppSettings(page, offset, num2, ref array[0]);
			return array[0];
		}

		public static void SetPreviousPowerMode(int mode)
		{
			byte[] bytes = BitConverter.GetBytes(mode);
			DCHU.WriteAppSettings(1, 30, 1, ref bytes[0]);
		}

		public static int GetPreviousPowerMode()
		{
			int num = -1;
			int num2 = 1;
			byte[] array = new byte[num2];
			int offset = 30;
			int page = 1;
			int num3 = DCHU.ReadAppSettings(page, offset, num2, ref array[0]);
			return array[0];
		}

		public static int GetCLEVO_ID()
		{
			int num = 0;
			int num2 = 2;
			byte[] array = new byte[num2];
			int offset = 0;
			int page = 0;
			int num3 = DCHU.ReadAppSettings(page, offset, num2, ref array[0]);
			return array[1] + (array[0] << 8);
		}

		public static void Init_WMI()
		{
			byte[] array = new byte[256];
			array = DCHU.ReadAppSettings(7, 0, 256);
			switch ((array[0] << 8) + array[1])
			{
			case 0:
				BIOSSpecialFeature_v0_0(array);
				break;
			case 256:
				BIOSSpecialFeature_v1_0(array);
				break;
			default:
				BIOSSpecialFeature_v0_0(array);
				break;
			}
		}

		private static void BIOSSpecialFeature_v0_0(byte[] offset)
		{
			GetWMIFlag(122, DCHU.GetWMI(122));
			GetWMIFlag(16, DCHU.GetWMI(16));
			GetWMIFlag(96, DCHU.GetWMI(96));
		}

		private static void BIOSSpecialFeature_v1_0(byte[] offset)
		{
			int num = (offset[5] << 24) + (offset[4] << 16) + (offset[3] << 8) + offset[2];
			int wMI_Data = (offset[9] << 24) + (offset[8] << 16) + (offset[7] << 8) + offset[6];
			int wMI_Data2 = (offset[11] << 8) + offset[10];
			int wMI_Data3 = (offset[14] << 8) + offset[13];
			GetWMIFlag(122, wMI_Data);
			GetWMIFlag(16, wMI_Data3);
			GetWMIFlag(96, wMI_Data2);
			if (((offset[16] >> 4) & 1) == 1)
			{
				Global.SupportBIT.TurboFan = true;
			}
			if ((offset[17] & 0xF) != 0)
			{
				Global.SupportBIT.PowerModeBit = true;
				if ((offset[17] & 1) == 1)
				{
					Global.SupportBIT.PowerModeBit_Quite = true;
				}
				if (((offset[17] >> 1) & 1) == 1)
				{
					Global.SupportBIT.PowerModeBit_PowerSaving = true;
				}
				if (((offset[17] >> 2) & 1) == 1)
				{
					Global.SupportBIT.PowerModeBit_Performance = true;
				}
				if (((offset[17] >> 3) & 1) == 1)
				{
					Global.SupportBIT.PowerModeBit_Entertainment = true;
				}
			}
			Global.SupportBIT.PowerModeUI_ID = (offset[17] >> 4) & 0xF;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
		public void InitializeComponent()
		{
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_0013: Expected Obj, but got Unknown
			((Application)this).Startup += App_Startup;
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

		[DllImport("InsydeDCHU.dll")]
		public static extern int SetDCHU_DataEx(int command, byte[] buffer, int length, ref byte OutputBuffer);

		public static int SetWMIPackageEx(int command, byte[] buffer, ref byte[] o_buffer)
		{
			int num = 0;
			try
			{
				num = SetDCHU_DataEx(command, buffer, 256, ref o_buffer[0]);
			}
			catch
			{
				return 0;
			}
			return num;
		}

		public static int GetDCHU_Data(int command, ref int data)
		{
			return GetDCHU_Data_Integer(Convert.ToInt32(command), ref data);
		}

		public static int GetWMI(int command)
		{
			int data = 0;
			GetDCHU_Data_Integer(command, ref data);
			DebugLog.WriteDbgLog2Outlog("CC3.0, GetWMI " + command + ", data=" + data);
			return data;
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

		public static bool IsXTUInfoRead()
		{
			byte[] array = new byte[4];
			ReadAppSettings(6, 253, 1, ref array[0]);
			if (BitConverter.ToInt32(array, 0) == 1)
			{
				return true;
			}
			return false;
		}

		public static void SetXTUInfoRead(int read)
		{
			byte[] bytes = BitConverter.GetBytes(read);
			WriteAppSettings(6, 253, 1, bytes);
		}

		public static void SetAMD_Auto_Manual_Mode(int mode)
		{
			byte[] bytes = BitConverter.GetBytes(mode);
			WriteAppSettings(1, 17, 1, bytes);
		}

		public static int ReadAMD_Auto_Manual_Mode()
		{
			byte[] array = new byte[4];
			ReadAppSettings(1, 17, 1, ref array[0]);
			return BitConverter.ToInt32(array, 0);
		}

		public static void WriteAMDFrequency(uint freq)
		{
			byte[] bytes = BitConverter.GetBytes(freq);
			WriteAppSettings(1, 18, 4, ref bytes[0]);
		}

		public static void WriteAMDVoltage(float voltage)
		{
			byte[] bytes = BitConverter.GetBytes(voltage);
			WriteAppSettings(1, 22, 4, ref bytes[0]);
		}

		public static int ReadAMDFrequency()
		{
			byte[] array = new byte[4];
			ReadAppSettings(1, 18, 4, ref array[0]);
			return BitConverter.ToInt32(array, 0);
		}

		public static float ReadAMDVoltage()
		{
			byte[] array = new byte[4];
			ReadAppSettings(1, 22, 4, ref array[0]);
			return BitConverter.ToSingle(array, 0);
		}
	}
	public class Page_2Apps : Window, IComponentConnector
	{
		private enum UWPDescriptDirection
		{
			Top = 1,
			Bottom,
			Left,
			Right
		}

		private ArrayList supportArray = new ArrayList();

		private List<AppInfo> _appInfo = new List<AppInfo>();

		private bool isFnKeyOn = false;

		private string powerModeIconPath = "Image/ic_Entertainment_disable.png";

		private int powerModeValue = 3;

		private EventLog inlog;

		private EventLog outlog;

		private DispatcherTimer LoadingTimer = new DispatcherTimer();

		private DispatcherTimer ClickTimer = new DispatcherTimer();

		public EventHandler CloseUI;

		public EventHandler ReadPowerFromInsydeBuffer;

		public EventHandler MultiLanguageUpdate;

		private language lang = language.Instance;

		private Point point;

		internal Canvas Apps_2;

		internal ImageBrush Apps_2_bg;

		internal Image Title_name;

		internal TextBox App1_label;

		internal TextBox App2_label;

		internal Image App1;

		internal Image App2;

		internal Image App1_frame_bg;

		internal Image App2_frame_bg;

		internal TextBox App1_Description;

		internal TextBox App2_Description;

		internal Image App1_frame;

		internal TextBlock App1_Tooltip;

		internal Image App2_frame;

		internal TextBlock App2_Tooltip;

		internal Button BTN_close;

		internal Button BTN_min;

		internal Canvas Apps_FnKey;

		internal ImageBrush Apps_2_bg_powermode;

		internal Image bg_system_layer3;

		internal RadioButton RB_performance;

		internal RadioButton RB_Entertainment;

		internal RadioButton RB_powerSaving;

		internal RadioButton RB_Quite;

		internal Label labelBack;

		internal Button BTN_close_Copy;

		internal Button BTN_min_Copy;

		internal Button BTN_back;

		private bool _contentLoaded;

		[DllImport("kernel32", CharSet = CharSet.Unicode)]
		public static extern int GetPrivateProfileString(string section, string key, string def, StringBuilder retStr, int bufferSize, string filePath);

		public Page_2Apps(ArrayList _supportArray)
		{
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Expected Obj, but got Unknown
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Expected Obj, but got Unknown
			ReadPowerModeInsydeBuffer();
			supportArray = _supportArray;
			GetAllAppInfo(supportArray);
			InitializeComponent();
			LoadMultiLang();
			InitAppInfo(_appInfo);
			CenterWindowOnScreen();
			InitialEventLog();
			LoadingTimer.Interval = TimeSpan.FromMilliseconds(500.0);
			LoadingTimer.Tick += Loading_Tick;
			ClickTimer.Interval = TimeSpan.FromMilliseconds(300.0);
			ClickTimer.Tick += Click_Tick;
			CloseUI = (EventHandler)Delegate.Combine(CloseUI, new EventHandler(ClosingUIEvent));
			ReadPowerFromInsydeBuffer = (EventHandler)Delegate.Combine(ReadPowerFromInsydeBuffer, new EventHandler(ReadPowerModeInsydeBuffer));
			MultiLanguageUpdate = (EventHandler)Delegate.Combine(MultiLanguageUpdate, new EventHandler(UpdateMultiLanguageEvent));
			SetSkinColor();
			DisableTooltipsForEPSON();
		}

		private void DisableTooltipsForEPSON()
		{
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Expected Obj, but got Unknown
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Expected Obj, but got Unknown
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Expected Obj, but got Unknown
			byte[] wMIPackage = DCHU.GetWMIPackage(17);
			byte b = wMIPackage[2];
			if (b != 5)
			{
				return;
			}
			Style val = new Style(typeof(ToolTip));
			((Collection<SetterBase>)(object)val.Setters).Add((SetterBase)new Setter(UIElement.VisibilityProperty, (object)(Visibility)1));
			val.Seal();
			foreach (FrameworkElement child in ((Panel)Apps_2).Children)
			{
				FrameworkElement val2 = child;
				val2.Resources.Add((object)typeof(ToolTip), (object)val);
			}
		}

		private void SetSkinColor()
		{
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Expected Obj, but got Unknown
			//IL_0100: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Expected Obj, but got Unknown
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			//IL_012b: Expected Obj, but got Unknown
			byte[] wMIPackage = DCHU.GetWMIPackage(17);
			byte b = wMIPackage[3];
			byte b2 = wMIPackage[4];
			byte b3 = wMIPackage[5];
			if (b != 0 || b2 != 0 || b3 != 0)
			{
				CustomSkinColor.SetCustomSkinColor(b, b2, b3);
				Apps_2_bg.ImageSource = (ImageSource)(object)CustomSkinColor.SetImageName("bg_main_layer2.png");
				App1_frame_bg.Source = (ImageSource)(object)CustomSkinColor.SetImageName("btn_frame_big.png");
				App2_frame_bg.Source = (ImageSource)(object)CustomSkinColor.SetImageName("btn_frame_big.png");
				App1_frame.Source = (ImageSource)(object)CustomSkinColor.SetImageName("btn_frame_big.png");
				App2_frame.Source = (ImageSource)(object)CustomSkinColor.SetImageName("btn_frame_big.png");
				Apps_2_bg_powermode.ImageSource = (ImageSource)(object)CustomSkinColor.SetImageName("bg_main_layer2.png");
				Color val = Color.FromArgb(byte.MaxValue, b, b2, b3);
				Brush background = (Brush)new SolidColorBrush(val);
				((Control)BTN_close).Background = background;
				SMBIOS sMBIOS = new SMBIOS();
				string family = sMBIOS.System.Family;
				BitmapImage source = new BitmapImage(new Uri("Image/title.png", UriKind.Relative));
				if (family.Contains("AORUS"))
				{
					source = new BitmapImage(new Uri("Image/title_AORUS.png", UriKind.Relative));
				}
				Title_name.Source = (ImageSource)(object)source;
			}
		}

		private void Click_Tick(object sender, EventArgs e)
		{
			((UIElement)App1_frame).IsEnabled = true;
			((UIElement)App2_frame).IsEnabled = true;
			ClickTimer.Stop();
		}

		private void Loading_Tick(object sender, EventArgs e)
		{
			((UIElement)RB_Entertainment).IsEnabled = true;
			((UIElement)RB_performance).IsEnabled = true;
			((UIElement)RB_powerSaving).IsEnabled = true;
			((UIElement)RB_Quite).IsEnabled = true;
			Mouse.OverrideCursor = null;
			LoadingTimer.Stop();
		}

		private void LoadMultiLang()
		{
			((ContentControl)RB_performance).Content = lang.TranslationLanguage("_Performance");
			((ContentControl)RB_Entertainment).Content = lang.TranslationLanguage("_Entertainment");
			((ContentControl)RB_powerSaving).Content = lang.TranslationLanguage("_PowerSaving");
			((ContentControl)RB_Quite).Content = lang.TranslationLanguage("_Quiet");
			((ContentControl)labelBack).Content = lang.TranslationLanguage("_Back");
			((FrameworkElement)RB_performance).ToolTip = NewTextBlockForToolTip(lang.TranslationLanguage("_PerformanceSummary"), 300);
			((FrameworkElement)RB_Entertainment).ToolTip = NewTextBlockForToolTip(lang.TranslationLanguage("_EntertainmentSummary"), 300);
			((FrameworkElement)RB_powerSaving).ToolTip = NewTextBlockForToolTip(lang.TranslationLanguage("_PowerSavingSummary"), 0);
			((FrameworkElement)RB_Quite).ToolTip = NewTextBlockForToolTip(lang.TranslationLanguage("_QuiteSummary"), 300);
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
			if (((string)param).Contains("clevofnkey^202") || ((string)param).Contains("Set PowerMode:"))
			{
				DebugLog.WriteDbgLog2Outlog("CC3.0, Received 202");
				ReadPowerFromInsydeBuffer?.Invoke(null, null);
			}
			else if (((string)param).Contains("clevofnkey^204"))
			{
				CloseUI?.Invoke(null, null);
			}
			else if (((string)param).Contains("clevofnkey^102"))
			{
				MultiLanguageUpdate?.Invoke(null, null);
			}
		}

		private void UpdateMultiLanguageEvent(object sender, EventArgs e)
		{
			((DispatcherObject)this).Dispatcher.BeginInvoke((Delegate)(Action)(() =>
			{
				_appInfo.Clear();
				GetAllAppInfo(supportArray);
				InitAppInfo(_appInfo);
				LoadMultiLang();
			}), Array.Empty<object>());
		}

		public void ClosingUIEvent(object sender, EventArgs e)
		{
			((DispatcherObject)this).Dispatcher.BeginInvoke((Delegate)(Action)(() =>
			{
				SetReadXTUInfo(0);
				SetCC30_APP_Launch(0);
				Environment.Exit(Environment.ExitCode);
			}), Array.Empty<object>());
		}

		public void ReadPowerModeInsydeBuffer(object sender, EventArgs e)
		{
			((DispatcherObject)this).Dispatcher.BeginInvoke((Delegate)(Action)(() =>
			{
				ReadPowerModeInsydeBuffer();
				UpdatePowerModeIconPath();
				switch (powerModeValue)
				{
				case 0:
					((ToggleButton)RB_Quite).IsChecked = true;
					break;
				case 1:
					((ToggleButton)RB_powerSaving).IsChecked = true;
					break;
				case 2:
					((ToggleButton)RB_performance).IsChecked = true;
					break;
				case 3:
					((ToggleButton)RB_Entertainment).IsChecked = true;
					break;
				default:
					((ToggleButton)RB_Entertainment).IsChecked = true;
					break;
				}
			}), Array.Empty<object>());
		}

		private void CenterWindowOnScreen()
		{
			double primaryScreenWidth = SystemParameters.PrimaryScreenWidth;
			double primaryScreenHeight = SystemParameters.PrimaryScreenHeight;
			double width = ((FrameworkElement)this).Width;
			double height = ((FrameworkElement)this).Height;
			((Window)this).Left = primaryScreenWidth / 2.0 - width / 2.0;
			((Window)this).Top = primaryScreenHeight / 2.0 - height / 2.0;
		}

		private void GetAllAppInfo(ArrayList supportArray)
		{
			int num = 0;
			for (int i = 0; i < supportArray.Count; i++)
			{
				if (supportArray[i].Equals(1))
				{
					string[] strAppInfo = new string[5] { "", "", "", "", "" };
					AllApp(i, ref strAppInfo);
					num++;
					AppInfo appInfo = new AppInfo();
					appInfo.AppInfoIndex = num;
					appInfo.AppLabel = strAppInfo[0];
					appInfo.AppIconPath = strAppInfo[1];
					appInfo.AppDescription = strAppInfo[2];
					appInfo.AppURI = strAppInfo[3];
					appInfo.WindowName = strAppInfo[4];
					_appInfo.Add(appInfo);
				}
			}
		}

		private void AllApp(int appArrayPos, ref string[] strAppInfo)
		{
			switch (appArrayPos)
			{
			case 0:
				strAppInfo[0] = "Power Modes";
				strAppInfo[1] = powerModeIconPath;
				strAppInfo[2] = lang.TranslationLanguage("_PowerModesSummary");
				strAppInfo[3] = "clevofnkey:";
				strAppInfo[4] = "";
				break;
			case 1:
				strAppInfo[0] = "Flexikey";
				strAppInfo[1] = "Image/ic_flexikey.png";
				strAppInfo[2] = lang.TranslationLanguage("_FlexikeySummary");
				strAppInfo[3] = "clevoflexikey:";
				strAppInfo[4] = "ControlCenter";
				break;
			case 2:
				strAppInfo[0] = "Flexiaccess";
				strAppInfo[1] = "Image/ic_flexiaccess.png";
				strAppInfo[2] = lang.TranslationLanguage("_FA20Summary");
				strAppInfo[3] = "clevofa:";
				strAppInfo[4] = "FlexiAccess";
				break;
			case 3:
				strAppInfo[0] = "LED Keyboard";
				strAppInfo[1] = "Image/ic_led.png";
				strAppInfo[2] = lang.TranslationLanguage("_LEDKeyboardSummary");
				strAppInfo[3] = "clevoperkey:";
				strAppInfo[4] = "LED Keyboard Setting";
				break;
			case 4:
				strAppInfo[0] = "LED Keyboard";
				strAppInfo[1] = "Image/ic_led.png";
				strAppInfo[2] = lang.TranslationLanguage("_LEDKeyboardSummary");
				strAppInfo[3] = "clevokeyboard:";
				strAppInfo[4] = "LED Keyboard Setting";
				break;
			case 5:
				strAppInfo[0] = "GPU Overclocking";
				strAppInfo[1] = "Image/ic_gpu.png";
				strAppInfo[2] = lang.TranslationLanguage("_GPUSummary");
				strAppInfo[3] = "clevogpu:";
				strAppInfo[4] = "GPU Overclocking";
				break;
			case 6:
				strAppInfo[0] = "CPU Overclocking";
				strAppInfo[1] = "Image/ic_cpu.png";
				strAppInfo[2] = lang.TranslationLanguage("_CPUSummary");
				strAppInfo[3] = "clevocpu:";
				strAppInfo[4] = "CPU OverClocking";
				break;
			case 7:
				strAppInfo[0] = "FAN Speed Control";
				strAppInfo[1] = "Image/ic_fan.png";
				strAppInfo[2] = lang.TranslationLanguage("_FANSummary");
				strAppInfo[3] = "clevofan:";
				strAppInfo[4] = "Fan Speed Setting";
				break;
			case 8:
				strAppInfo[0] = "Energy Save";
				strAppInfo[1] = "Image/ic_energy_save_utility_300x300.png";
				strAppInfo[2] = lang.TranslationLanguage("_EnergySaveSummary");
				strAppInfo[3] = "clevoenergy:";
				strAppInfo[4] = "Energy Save";
				break;
			case 9:
				strAppInfo[0] = "Battery Utility";
				strAppInfo[1] = "Image/ic_battery_utility_300x300.png";
				strAppInfo[2] = lang.TranslationLanguage("_BatteryUtilitySummary");
				strAppInfo[3] = "clevobattery:";
				strAppInfo[4] = "Battery Utility";
				break;
			default:
				strAppInfo = null;
				break;
			}
		}

		private void InitAppInfo(List<AppInfo> _appInfo)
		{
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Expected Obj, but got Unknown
			for (int i = 0; i < _appInfo.Count; i++)
			{
				BitmapImage source = new BitmapImage(new Uri(_appInfo[i].AppIconPath, UriKind.Relative));
				switch (i + 1)
				{
				case 1:
					((UIElement)App1_frame).IsEnabled = true;
					App1.Source = (ImageSource)(object)source;
					App1_Description.Text = _appInfo[i].AppDescription;
					App1_label.Text = _appInfo[i].AppLabel;
					App1_Tooltip.Text = _appInfo[i].AppDescription;
					break;
				case 2:
					((UIElement)App2_frame).IsEnabled = true;
					App2.Source = (ImageSource)(object)source;
					App2_Description.Text = _appInfo[i].AppDescription;
					App2_label.Text = _appInfo[i].AppLabel;
					App2_Tooltip.Text = _appInfo[i].AppDescription;
					break;
				}
			}
		}

		private void Button_Click_Close(object sender, RoutedEventArgs e)
		{
			SetReadXTUInfo(0);
			SetCC30_APP_Launch(0);
			((Window)this).Close();
		}

		private void SetReadXTUInfo(int v)
		{
			byte[] bytes = BitConverter.GetBytes(v);
			DCHU.WriteAppSettings(6, 253, 1, bytes);
		}

		private void Button_Click_Minimize(object sender, RoutedEventArgs e)
		{
			((Window)this).WindowState = (WindowState)1;
		}

		private void Apps_2_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
		{
			//IL_0004: Unknown result type (might be due to invalid IL or missing references)
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			point = ((MouseEventArgs)e).GetPosition((IInputElement)(object)this);
			if (point.Y < 100.0 && point.X > 213.0 && point.X < 864.0)
			{
				((Window)this).DragMove();
			}
		}

		private void App1_frame_MouseEnter(object sender, MouseEventArgs e)
		{
		}

		private void App1_frame_MouseLeave(object sender, MouseEventArgs e)
		{
		}

		private void App1_frame_MouseDown(object sender, MouseButtonEventArgs e)
		{
			((UIElement)App1_frame).IsEnabled = false;
			ClickTimer.Start();
			frame_MouseDown(1);
		}

		private void App2_frame_MouseEnter(object sender, MouseEventArgs e)
		{
		}

		private void App2_frame_MouseLeave(object sender, MouseEventArgs e)
		{
		}

		private void App2_frame_MouseDown(object sender, MouseButtonEventArgs e)
		{
			((UIElement)App2_frame).IsEnabled = false;
			ClickTimer.Start();
			frame_MouseDown(2);
		}

		private void Apps_FnKey_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
		{
			//IL_0004: Unknown result type (might be due to invalid IL or missing references)
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			point = ((MouseEventArgs)e).GetPosition((IInputElement)(object)this);
			if (point.Y < 100.0 && point.X > 213.0 && point.X < 864.0)
			{
				((Window)this).DragMove();
			}
		}

		private void UpdateUI()
		{
			if (!isFnKeyOn)
			{
				((UIElement)Apps_2).Visibility = (Visibility)1;
				((UIElement)Apps_2).IsEnabled = false;
				((UIElement)Apps_FnKey).Visibility = (Visibility)0;
				((UIElement)Apps_FnKey).IsEnabled = true;
				ReadPowerModeInsydeBuffer();
				switch (powerModeValue)
				{
				case 0:
					((ToggleButton)RB_Quite).IsChecked = true;
					break;
				case 1:
					((ToggleButton)RB_powerSaving).IsChecked = true;
					break;
				case 2:
					((ToggleButton)RB_performance).IsChecked = true;
					break;
				case 3:
					((ToggleButton)RB_Entertainment).IsChecked = true;
					break;
				default:
					((ToggleButton)RB_Entertainment).IsChecked = true;
					break;
				}
				isFnKeyOn = true;
			}
			else
			{
				((UIElement)Apps_2).Visibility = (Visibility)0;
				((UIElement)Apps_2).IsEnabled = true;
				((UIElement)Apps_FnKey).Visibility = (Visibility)1;
				((UIElement)Apps_FnKey).IsEnabled = false;
				ReadPowerModeInsydeBuffer();
				UpdatePowerModeIconPath();
				isFnKeyOn = false;
			}
		}

		private void RB_performance_Click(object sender, RoutedEventArgs e)
		{
			DebugLog.WriteDbgLog2Outlog("clevocc30^101^2");
			Mouse.OverrideCursor = Cursors.Wait;
			((UIElement)RB_Entertainment).IsEnabled = false;
			((UIElement)RB_performance).IsEnabled = false;
			((UIElement)RB_powerSaving).IsEnabled = false;
			((UIElement)RB_Quite).IsEnabled = false;
			LoadingTimer.Start();
		}

		private void RB_Entertainment_Click(object sender, RoutedEventArgs e)
		{
			DebugLog.WriteDbgLog2Outlog("clevocc30^101^3");
			Mouse.OverrideCursor = Cursors.Wait;
			((UIElement)RB_Entertainment).IsEnabled = false;
			((UIElement)RB_performance).IsEnabled = false;
			((UIElement)RB_powerSaving).IsEnabled = false;
			((UIElement)RB_Quite).IsEnabled = false;
			LoadingTimer.Start();
		}

		private void RB_powerSaving_Click(object sender, RoutedEventArgs e)
		{
			DebugLog.WriteDbgLog2Outlog("clevocc30^101^1");
			Mouse.OverrideCursor = Cursors.Wait;
			((UIElement)RB_Entertainment).IsEnabled = false;
			((UIElement)RB_performance).IsEnabled = false;
			((UIElement)RB_powerSaving).IsEnabled = false;
			((UIElement)RB_Quite).IsEnabled = false;
			LoadingTimer.Start();
		}

		private void RB_Quite_Click(object sender, RoutedEventArgs e)
		{
			DebugLog.WriteDbgLog2Outlog("clevocc30^101^0");
			Mouse.OverrideCursor = Cursors.Wait;
			((UIElement)RB_Entertainment).IsEnabled = false;
			((UIElement)RB_performance).IsEnabled = false;
			((UIElement)RB_powerSaving).IsEnabled = false;
			((UIElement)RB_Quite).IsEnabled = false;
			LoadingTimer.Start();
		}

		private void ReadPowerModeInsydeBuffer()
		{
			int num = -1;
			int num2 = 1;
			byte[] array = new byte[num2];
			int offset = 1;
			int page = 1;
			int num3 = DCHU.ReadAppSettings(page, offset, num2, ref array[0]);
			num = array[0];
			switch (num)
			{
			case 0:
				powerModeValue = 0;
				powerModeIconPath = "Image/ic_quite.png";
				break;
			case 1:
				powerModeValue = 1;
				powerModeIconPath = "Image/ic_power_saving.png";
				break;
			case 2:
				powerModeValue = 2;
				powerModeIconPath = "Image/ic_performance.png";
				break;
			case 3:
				powerModeValue = 3;
				powerModeIconPath = "Image/ic_entertainment.png";
				break;
			default:
				DebugLog.WriteDbgLog2Outlog("clovocc30, ReadPowerModeInsydeBuffer error, data=" + num);
				powerModeValue = 3;
				powerModeIconPath = "Image/ic_entertainment.png";
				break;
			}
		}

		private void UpdatePowerModeIconPath()
		{
			for (int i = 0; i < _appInfo.Count; i++)
			{
				if (_appInfo[i].AppURI.Contains("clevofnkey"))
				{
					_appInfo[i].AppIconPath = powerModeIconPath;
				}
			}
			InitAppInfo(_appInfo);
		}

		public int SetCC30_APP_Launch(int value)
		{
			int page = 1;
			int offset = 7;
			byte[] bytes = BitConverter.GetBytes(value);
			int length = 1;
			DCHU.WriteAppSettings(page, offset, length, bytes);
			return 1;
		}

		private void Apps_2_MouseMove(object sender, MouseEventArgs e)
		{
			//IL_0004: Unknown result type (might be due to invalid IL or missing references)
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			point = e.GetPosition((IInputElement)(object)this);
			if (point.Y < 100.0 && point.X > 213.0 && point.X < 864.0)
			{
				Mouse.OverrideCursor = Cursors.SizeAll;
			}
			else
			{
				Mouse.OverrideCursor = null;
			}
		}

		private async void frame_MouseDown(int v)
		{
			int arrayPosition = v - 1;
			if (_appInfo[arrayPosition].AppURI.Contains("clevofnkey"))
			{
				UpdateUI();
			}
			else if (_appInfo[arrayPosition].AppURI.Contains("clevocpu"))
			{
				byte[] buffer = BitConverter.GetBytes(1);
				DCHU.WriteAppSettings(6, 253, 1, buffer);
				Uri uri = new Uri(_appInfo[arrayPosition].AppURI);
				await Launcher.LaunchUriAsync(uri);
				ChangeFocus(_appInfo[v - 1].WindowName);
			}
			else
			{
				Uri uri2 = new Uri(_appInfo[arrayPosition].AppURI);
				await Launcher.LaunchUriAsync(uri2);
				ChangeFocus(_appInfo[v - 1].WindowName);
			}
		}

		private void Window_ContentRendered(object sender, EventArgs e)
		{
			((Window)this).Topmost = false;
		}

		private TextBlock NewTextBlockForToolTip(string text, int width)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Expected Obj, but got Unknown
			TextBlock val = new TextBlock();
			val.Text = text;
			val.FontSize = 19.0;
			val.FontFamily = new FontFamily("Arial");
			val.TextWrapping = (TextWrapping)2;
			val.Foreground = (Brush)(object)Brushes.Black;
			((FrameworkElement)val).HorizontalAlignment = (HorizontalAlignment)0;
			if (width != 0)
			{
				((FrameworkElement)val).Width = width;
			}
			return val;
		}

		[DllImport("user32.dll")]
		[return: MarshalAs(UnmanagedType.Bool)]
		private static extern bool SetForegroundWindow(IntPtr hWnd);

		[DllImport("user32.dll")]
		private static extern IntPtr FindWindow(string lp1, string lp2);

		private void ChangeFocus(string windowName)
		{
			IntPtr zero = IntPtr.Zero;
			Thread.Sleep(1000);
			zero = FindWindow(null, windowName);
			SetForegroundWindow(zero);
		}

		private void BTN_back_Click(object sender, RoutedEventArgs e)
		{
			UpdateUI();
		}

		private void Window_Closing(object sender, CancelEventArgs e)
		{
			SetReadXTUInfo(0);
			SetCC30_APP_Launch(0);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
		public void InitializeComponent()
		{
			if (!_contentLoaded)
			{
				_contentLoaded = true;
				Uri uri = new Uri("/ControlCenter30;component/page_2apps.xaml", UriKind.Relative);
				Application.LoadComponent((object)this, uri);
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
		[EditorBrowsable(EditorBrowsableState.Never)]
		void IComponentConnector.Connect(int connectionId, object target)
		{
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Expected Obj, but got Unknown
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Expected Obj, but got Unknown
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fe: Expected Obj, but got Unknown
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_0110: Expected Obj, but got Unknown
			//IL_0117: Unknown result type (might be due to invalid IL or missing references)
			//IL_0121: Expected Obj, but got Unknown
			//IL_0127: Unknown result type (might be due to invalid IL or missing references)
			//IL_0133: Unknown result type (might be due to invalid IL or missing references)
			//IL_013d: Expected Obj, but got Unknown
			//IL_0144: Unknown result type (might be due to invalid IL or missing references)
			//IL_0150: Unknown result type (might be due to invalid IL or missing references)
			//IL_015a: Expected Obj, but got Unknown
			//IL_0162: Unknown result type (might be due to invalid IL or missing references)
			//IL_016c: Expected Obj, but got Unknown
			//IL_0173: Unknown result type (might be due to invalid IL or missing references)
			//IL_017d: Expected Obj, but got Unknown
			//IL_0184: Unknown result type (might be due to invalid IL or missing references)
			//IL_018e: Expected Obj, but got Unknown
			//IL_0195: Unknown result type (might be due to invalid IL or missing references)
			//IL_019f: Expected Obj, but got Unknown
			//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b0: Expected Obj, but got Unknown
			//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c1: Expected Obj, but got Unknown
			//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d2: Expected Obj, but got Unknown
			//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e3: Expected Obj, but got Unknown
			//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f4: Expected Obj, but got Unknown
			//IL_0201: Unknown result type (might be due to invalid IL or missing references)
			//IL_020b: Expected Obj, but got Unknown
			//IL_0219: Unknown result type (might be due to invalid IL or missing references)
			//IL_0223: Expected Obj, but got Unknown
			//IL_0231: Unknown result type (might be due to invalid IL or missing references)
			//IL_023b: Expected Obj, but got Unknown
			//IL_0243: Unknown result type (might be due to invalid IL or missing references)
			//IL_024d: Expected Obj, but got Unknown
			//IL_0254: Unknown result type (might be due to invalid IL or missing references)
			//IL_025e: Expected Obj, but got Unknown
			//IL_026b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0275: Expected Obj, but got Unknown
			//IL_0283: Unknown result type (might be due to invalid IL or missing references)
			//IL_028d: Expected Obj, but got Unknown
			//IL_029b: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a5: Expected Obj, but got Unknown
			//IL_02ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b7: Expected Obj, but got Unknown
			//IL_02be: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c8: Expected Obj, but got Unknown
			//IL_02d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_02df: Expected Obj, but got Unknown
			//IL_02e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f1: Expected Obj, but got Unknown
			//IL_02fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0308: Expected Obj, but got Unknown
			//IL_0310: Unknown result type (might be due to invalid IL or missing references)
			//IL_031a: Expected Obj, but got Unknown
			//IL_0327: Unknown result type (might be due to invalid IL or missing references)
			//IL_0331: Expected Obj, but got Unknown
			//IL_0339: Unknown result type (might be due to invalid IL or missing references)
			//IL_0343: Expected Obj, but got Unknown
			//IL_034a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0354: Expected Obj, but got Unknown
			//IL_035b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0365: Expected Obj, but got Unknown
			//IL_0372: Unknown result type (might be due to invalid IL or missing references)
			//IL_037c: Expected Obj, but got Unknown
			//IL_0384: Unknown result type (might be due to invalid IL or missing references)
			//IL_038e: Expected Obj, but got Unknown
			//IL_039b: Unknown result type (might be due to invalid IL or missing references)
			//IL_03a5: Expected Obj, but got Unknown
			//IL_03ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_03b7: Expected Obj, but got Unknown
			//IL_03c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_03ce: Expected Obj, but got Unknown
			//IL_03d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_03e0: Expected Obj, but got Unknown
			//IL_03ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_03f7: Expected Obj, but got Unknown
			//IL_03ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0409: Expected Obj, but got Unknown
			//IL_040d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0417: Expected Obj, but got Unknown
			//IL_0424: Unknown result type (might be due to invalid IL or missing references)
			//IL_042e: Expected Obj, but got Unknown
			//IL_0433: Unknown result type (might be due to invalid IL or missing references)
			//IL_043d: Expected Obj, but got Unknown
			//IL_044a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0454: Expected Obj, but got Unknown
			//IL_0459: Unknown result type (might be due to invalid IL or missing references)
			//IL_0463: Expected Obj, but got Unknown
			//IL_0470: Unknown result type (might be due to invalid IL or missing references)
			//IL_047a: Expected Obj, but got Unknown
			switch (connectionId)
			{
			case 1:
				((Window)(Page_2Apps)target).ContentRendered += Window_ContentRendered;
				((Window)(Page_2Apps)target).Closing += Window_Closing;
				break;
			case 2:
				Apps_2 = (Canvas)target;
				((UIElement)Apps_2).MouseLeftButtonDown += Apps_2_MouseLeftButtonDown;
				((UIElement)Apps_2).MouseMove += Apps_2_MouseMove;
				break;
			case 3:
				Apps_2_bg = (ImageBrush)target;
				break;
			case 4:
				Title_name = (Image)target;
				break;
			case 5:
				((ButtonBase)(Button)target).Click += Button_Click_Close;
				break;
			case 6:
				((ButtonBase)(Button)target).Click += Button_Click_Minimize;
				break;
			case 7:
				App1_label = (TextBox)target;
				break;
			case 8:
				App2_label = (TextBox)target;
				break;
			case 9:
				App1 = (Image)target;
				break;
			case 10:
				App2 = (Image)target;
				break;
			case 11:
				App1_frame_bg = (Image)target;
				break;
			case 12:
				App2_frame_bg = (Image)target;
				break;
			case 13:
				App1_Description = (TextBox)target;
				break;
			case 14:
				App2_Description = (TextBox)target;
				break;
			case 15:
				App1_frame = (Image)target;
				((UIElement)App1_frame).MouseEnter += App1_frame_MouseEnter;
				((UIElement)App1_frame).MouseLeave += App1_frame_MouseLeave;
				((UIElement)App1_frame).MouseDown += App1_frame_MouseDown;
				break;
			case 16:
				App1_Tooltip = (TextBlock)target;
				break;
			case 17:
				App2_frame = (Image)target;
				((UIElement)App2_frame).MouseEnter += App2_frame_MouseEnter;
				((UIElement)App2_frame).MouseLeave += App2_frame_MouseLeave;
				((UIElement)App2_frame).MouseDown += App2_frame_MouseDown;
				break;
			case 18:
				App2_Tooltip = (TextBlock)target;
				break;
			case 19:
				BTN_close = (Button)target;
				((ButtonBase)BTN_close).Click += Button_Click_Close;
				break;
			case 20:
				BTN_min = (Button)target;
				((ButtonBase)BTN_min).Click += Button_Click_Minimize;
				break;
			case 21:
				Apps_FnKey = (Canvas)target;
				((UIElement)Apps_FnKey).MouseLeftButtonDown += Apps_FnKey_MouseLeftButtonDown;
				break;
			case 22:
				Apps_2_bg_powermode = (ImageBrush)target;
				break;
			case 23:
				bg_system_layer3 = (Image)target;
				break;
			case 24:
				RB_performance = (RadioButton)target;
				((ButtonBase)RB_performance).Click += RB_performance_Click;
				break;
			case 25:
				RB_Entertainment = (RadioButton)target;
				((ButtonBase)RB_Entertainment).Click += RB_Entertainment_Click;
				break;
			case 26:
				RB_powerSaving = (RadioButton)target;
				((ButtonBase)RB_powerSaving).Click += RB_powerSaving_Click;
				break;
			case 27:
				RB_Quite = (RadioButton)target;
				((ButtonBase)RB_Quite).Click += RB_Quite_Click;
				break;
			case 28:
				labelBack = (Label)target;
				break;
			case 29:
				BTN_close_Copy = (Button)target;
				((ButtonBase)BTN_close_Copy).Click += Button_Click_Close;
				break;
			case 30:
				BTN_min_Copy = (Button)target;
				((ButtonBase)BTN_min_Copy).Click += Button_Click_Minimize;
				break;
			case 31:
				BTN_back = (Button)target;
				((ButtonBase)BTN_back).Click += BTN_back_Click;
				break;
			default:
				_contentLoaded = true;
				break;
			}
		}
	}
	public class Page_8Apps : Window, IComponentConnector
	{
		private enum UWPDescriptDirection
		{
			Top = 1,
			Bottom,
			Left,
			Right
		}

		private ArrayList supportArray = new ArrayList();

		private List<AppInfo> _appInfo = new List<AppInfo>();

		private bool isFnKeyOn = false;

		private string powerModeIconPath = "Image/ic_Entertainment_disable.png";

		private int powerModeValue = 3;

		private EventLog inlog;

		private EventLog outlog;

		private DispatcherTimer LoadingTimer = new DispatcherTimer();

		private DispatcherTimer ClickTimer = new DispatcherTimer();

		public EventHandler CloseUI;

		public EventHandler ReadPowerFromInsydeBuffer;

		public EventHandler MultiLanguageUpdate;

		private language lang = language.Instance;

		private Point point;

		internal Canvas Apps_8;

		internal ImageBrush Apps_8_bg;

		internal Image Title_name;

		internal TextBox App1_label;

		internal TextBox App2_label;

		internal TextBox App3_label;

		internal TextBox App4_label;

		internal TextBox App5_label;

		internal TextBox App6_label;

		internal TextBox App7_label;

		internal TextBox App8_label;

		internal Image App1;

		internal Image App2;

		internal Image App3;

		internal Image App4;

		internal Image App5;

		internal Image App6;

		internal Image App7;

		internal Image App8;

		internal Image App1_frame_bg;

		internal Image App2_frame_bg;

		internal Image App3_frame_bg;

		internal Image App4_frame_bg;

		internal Image App5_frame_bg;

		internal Image App6_frame_bg;

		internal Image App7_frame_bg;

		internal Image App8_frame_bg;

		internal TextBox App1_Description;

		internal TextBox App2_Description;

		internal TextBox App3_Description;

		internal TextBox App4_Description;

		internal TextBox App5_Description;

		internal TextBox App6_Description;

		internal TextBox App7_Description;

		internal TextBox App8_Description;

		internal Image App1_frame;

		internal TextBlock App1_Tooltip;

		internal Image App2_frame;

		internal TextBlock App2_Tooltip;

		internal Image App3_frame;

		internal TextBlock App3_Tooltip;

		internal Image App4_frame;

		internal TextBlock App4_Tooltip;

		internal Image App5_frame;

		internal TextBlock App5_Tooltip;

		internal Image App6_frame;

		internal TextBlock App6_Tooltip;

		internal Image App7_frame;

		internal TextBlock App7_Tooltip;

		internal Image App8_frame;

		internal TextBlock App8_Tooltip;

		internal Button BTN_close;

		internal Button BTN_min;

		internal Canvas Apps_FnKey;

		internal ImageBrush Apps_8_bg_powermode;

		internal Image bg_system_layer3;

		internal RadioButton RB_performance;

		internal RadioButton RB_Entertainment;

		internal RadioButton RB_powerSaving;

		internal RadioButton RB_Quite;

		internal Label labelBack;

		internal Button BTN_close_Copy;

		internal Button BTN_min_Copy;

		internal Button BTN_back;

		private bool _contentLoaded;

		[DllImport("kernel32", CharSet = CharSet.Unicode)]
		public static extern int GetPrivateProfileString(string section, string key, string def, StringBuilder retStr, int bufferSize, string filePath);

		public Page_8Apps(ArrayList _supportArray)
		{
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Expected Obj, but got Unknown
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Expected Obj, but got Unknown
			ReadPowerModeInsydeBuffer();
			supportArray = _supportArray;
			GetAllAppInfo(supportArray);
			InitializeComponent();
			LoadMultiLang();
			InitAppInfo(_appInfo);
			CenterWindowOnScreen();
			InitialEventLog();
			LoadingTimer.Interval = TimeSpan.FromMilliseconds(500.0);
			LoadingTimer.Tick += Loading_Tick;
			ClickTimer.Interval = TimeSpan.FromMilliseconds(300.0);
			ClickTimer.Tick += Click_Tick;
			CloseUI = (EventHandler)Delegate.Combine(CloseUI, new EventHandler(ClosingUIEvent));
			ReadPowerFromInsydeBuffer = (EventHandler)Delegate.Combine(ReadPowerFromInsydeBuffer, new EventHandler(ReadPowerModeInsydeBuffer));
			MultiLanguageUpdate = (EventHandler)Delegate.Combine(MultiLanguageUpdate, new EventHandler(UpdateMultiLanguageEvent));
			SetSkinColor();
			DisableTooltipsForEPSON();
		}

		private void DisableTooltipsForEPSON()
		{
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Expected Obj, but got Unknown
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Expected Obj, but got Unknown
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Expected Obj, but got Unknown
			byte[] wMIPackage = DCHU.GetWMIPackage(17);
			byte b = wMIPackage[2];
			if (b != 5)
			{
				return;
			}
			Style val = new Style(typeof(ToolTip));
			((Collection<SetterBase>)(object)val.Setters).Add((SetterBase)new Setter(UIElement.VisibilityProperty, (object)(Visibility)1));
			val.Seal();
			foreach (FrameworkElement child in ((Panel)Apps_8).Children)
			{
				FrameworkElement val2 = child;
				val2.Resources.Add((object)typeof(ToolTip), (object)val);
			}
		}

		private void SetSkinColor()
		{
			//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01da: Expected Obj, but got Unknown
			//IL_0208: Unknown result type (might be due to invalid IL or missing references)
			//IL_020f: Expected Obj, but got Unknown
			//IL_022c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0233: Expected Obj, but got Unknown
			byte[] wMIPackage = DCHU.GetWMIPackage(17);
			byte b = wMIPackage[3];
			byte b2 = wMIPackage[4];
			byte b3 = wMIPackage[5];
			if (b != 0 || b2 != 0 || b3 != 0)
			{
				CustomSkinColor.SetCustomSkinColor(b, b2, b3);
				Apps_8_bg.ImageSource = (ImageSource)(object)CustomSkinColor.SetImageName("bg_main_layer2.png");
				App1_frame_bg.Source = (ImageSource)(object)CustomSkinColor.SetImageName("btn_frame_small.png");
				App2_frame_bg.Source = (ImageSource)(object)CustomSkinColor.SetImageName("btn_frame_small.png");
				App3_frame_bg.Source = (ImageSource)(object)CustomSkinColor.SetImageName("btn_frame_small.png");
				App4_frame_bg.Source = (ImageSource)(object)CustomSkinColor.SetImageName("btn_frame_small.png");
				App5_frame_bg.Source = (ImageSource)(object)CustomSkinColor.SetImageName("btn_frame_small.png");
				App6_frame_bg.Source = (ImageSource)(object)CustomSkinColor.SetImageName("btn_frame_small.png");
				App7_frame_bg.Source = (ImageSource)(object)CustomSkinColor.SetImageName("btn_frame_small.png");
				App8_frame_bg.Source = (ImageSource)(object)CustomSkinColor.SetImageName("btn_frame_small.png");
				App1_frame.Source = (ImageSource)(object)CustomSkinColor.SetImageName("btn_frame_small.png");
				App2_frame.Source = (ImageSource)(object)CustomSkinColor.SetImageName("btn_frame_small.png");
				App3_frame.Source = (ImageSource)(object)CustomSkinColor.SetImageName("btn_frame_small.png");
				App4_frame.Source = (ImageSource)(object)CustomSkinColor.SetImageName("btn_frame_small.png");
				App5_frame.Source = (ImageSource)(object)CustomSkinColor.SetImageName("btn_frame_small.png");
				App6_frame.Source = (ImageSource)(object)CustomSkinColor.SetImageName("btn_frame_small.png");
				App7_frame.Source = (ImageSource)(object)CustomSkinColor.SetImageName("btn_frame_small.png");
				App8_frame.Source = (ImageSource)(object)CustomSkinColor.SetImageName("btn_frame_small.png");
				Apps_8_bg_powermode.ImageSource = (ImageSource)(object)CustomSkinColor.SetImageName("bg_main_layer2.png");
				Color val = Color.FromArgb(byte.MaxValue, b, b2, b3);
				Brush background = (Brush)new SolidColorBrush(val);
				((Control)BTN_close).Background = background;
				SMBIOS sMBIOS = new SMBIOS();
				string family = sMBIOS.System.Family;
				BitmapImage source = new BitmapImage(new Uri("Image/title.png", UriKind.Relative));
				if (family.Contains("AORUS"))
				{
					source = new BitmapImage(new Uri("Image/title_AORUS.png", UriKind.Relative));
				}
				Title_name.Source = (ImageSource)(object)source;
			}
		}

		private void Click_Tick(object sender, EventArgs e)
		{
			((UIElement)App1_frame).IsEnabled = true;
			((UIElement)App2_frame).IsEnabled = true;
			((UIElement)App3_frame).IsEnabled = true;
			((UIElement)App4_frame).IsEnabled = true;
			((UIElement)App5_frame).IsEnabled = true;
			((UIElement)App6_frame).IsEnabled = true;
			((UIElement)App7_frame).IsEnabled = true;
			((UIElement)App8_frame).IsEnabled = true;
			ClickTimer.Stop();
		}

		private void Loading_Tick(object sender, EventArgs e)
		{
			((UIElement)RB_Entertainment).IsEnabled = true;
			((UIElement)RB_performance).IsEnabled = true;
			((UIElement)RB_powerSaving).IsEnabled = true;
			((UIElement)RB_Quite).IsEnabled = true;
			Mouse.OverrideCursor = null;
			LoadingTimer.Stop();
		}

		private void LoadMultiLang()
		{
			((ContentControl)RB_performance).Content = lang.TranslationLanguage("_Performance");
			((ContentControl)RB_Entertainment).Content = lang.TranslationLanguage("_Entertainment");
			((ContentControl)RB_powerSaving).Content = lang.TranslationLanguage("_PowerSaving");
			((ContentControl)RB_Quite).Content = lang.TranslationLanguage("_Quiet");
			((ContentControl)labelBack).Content = lang.TranslationLanguage("_Back");
			((FrameworkElement)RB_performance).ToolTip = NewTextBlockForToolTip(lang.TranslationLanguage("_PerformanceSummary"), 300);
			((FrameworkElement)RB_Entertainment).ToolTip = NewTextBlockForToolTip(lang.TranslationLanguage("_EntertainmentSummary"), 300);
			((FrameworkElement)RB_powerSaving).ToolTip = NewTextBlockForToolTip(lang.TranslationLanguage("_PowerSavingSummary"), 0);
			((FrameworkElement)RB_Quite).ToolTip = NewTextBlockForToolTip(lang.TranslationLanguage("_QuiteSummary"), 300);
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
			if (((string)param).Contains("clevofnkey^202") || ((string)param).Contains("Set PowerMode:"))
			{
				DebugLog.WriteDbgLog2Outlog("CC3.0, Received 202");
				ReadPowerFromInsydeBuffer?.Invoke(null, null);
			}
			else if (((string)param).Contains("clevofnkey^204"))
			{
				CloseUI?.Invoke(null, null);
			}
			else if (((string)param).Contains("clevofnkey^102"))
			{
				MultiLanguageUpdate?.Invoke(null, null);
			}
		}

		private void UpdateMultiLanguageEvent(object sender, EventArgs e)
		{
			((DispatcherObject)this).Dispatcher.BeginInvoke((Delegate)(Action)(() =>
			{
				_appInfo.Clear();
				GetAllAppInfo(supportArray);
				InitAppInfo(_appInfo);
				LoadMultiLang();
			}), Array.Empty<object>());
		}

		public void ClosingUIEvent(object sender, EventArgs e)
		{
			((DispatcherObject)this).Dispatcher.BeginInvoke((Delegate)(Action)(() =>
			{
				SetReadXTUInfo(0);
				SetCC30_APP_Launch(0);
				Environment.Exit(Environment.ExitCode);
			}), Array.Empty<object>());
		}

		public void ReadPowerModeInsydeBuffer(object sender, EventArgs e)
		{
			((DispatcherObject)this).Dispatcher.BeginInvoke((Delegate)(Action)(() =>
			{
				ReadPowerModeInsydeBuffer();
				UpdatePowerModeIconPath();
				switch (powerModeValue)
				{
				case 0:
					((ToggleButton)RB_Quite).IsChecked = true;
					break;
				case 1:
					((ToggleButton)RB_powerSaving).IsChecked = true;
					break;
				case 2:
					((ToggleButton)RB_performance).IsChecked = true;
					break;
				case 3:
					((ToggleButton)RB_Entertainment).IsChecked = true;
					break;
				default:
					((ToggleButton)RB_Entertainment).IsChecked = true;
					break;
				}
			}), Array.Empty<object>());
		}

		private void CenterWindowOnScreen()
		{
			double primaryScreenWidth = SystemParameters.PrimaryScreenWidth;
			double primaryScreenHeight = SystemParameters.PrimaryScreenHeight;
			double width = ((FrameworkElement)this).Width;
			double height = ((FrameworkElement)this).Height;
			((Window)this).Left = primaryScreenWidth / 2.0 - width / 2.0;
			((Window)this).Top = primaryScreenHeight / 2.0 - height / 2.0;
		}

		private void GetAllAppInfo(ArrayList supportArray)
		{
			int num = 0;
			for (int i = 0; i < supportArray.Count; i++)
			{
				if (supportArray[i].Equals(1))
				{
					string[] strAppInfo = new string[5] { "", "", "", "", "" };
					AllApp(i, ref strAppInfo);
					num++;
					AppInfo appInfo = new AppInfo();
					appInfo.AppInfoIndex = num;
					appInfo.AppLabel = strAppInfo[0];
					appInfo.AppIconPath = strAppInfo[1];
					appInfo.AppDescription = strAppInfo[2];
					appInfo.AppURI = strAppInfo[3];
					appInfo.WindowName = strAppInfo[4];
					_appInfo.Add(appInfo);
				}
			}
		}

		private void AllApp(int appArrayPos, ref string[] strAppInfo)
		{
			switch (appArrayPos)
			{
			case 0:
				strAppInfo[0] = "Power Modes";
				strAppInfo[1] = powerModeIconPath;
				strAppInfo[2] = lang.TranslationLanguage("_PowerModesSummary");
				strAppInfo[3] = "clevofnkey:";
				strAppInfo[4] = "";
				break;
			case 1:
				strAppInfo[0] = "Flexikey";
				strAppInfo[1] = "Image/ic_flexikey.png";
				strAppInfo[2] = lang.TranslationLanguage("_FlexikeySummary");
				strAppInfo[3] = "clevoflexikey:";
				strAppInfo[4] = "ControlCenter";
				break;
			case 2:
				strAppInfo[0] = "Flexiaccess";
				strAppInfo[1] = "Image/ic_flexiaccess.png";
				strAppInfo[2] = lang.TranslationLanguage("_FA20Summary");
				strAppInfo[3] = "clevofa:";
				strAppInfo[4] = "FlexiAccess";
				break;
			case 3:
				strAppInfo[0] = "LED Keyboard";
				strAppInfo[1] = "Image/ic_led.png";
				strAppInfo[2] = lang.TranslationLanguage("_LEDKeyboardSummary");
				strAppInfo[3] = "clevoperkey:";
				strAppInfo[4] = "LED Keyboard Setting";
				break;
			case 4:
				strAppInfo[0] = "LED Keyboard";
				strAppInfo[1] = "Image/ic_led.png";
				strAppInfo[2] = lang.TranslationLanguage("_LEDKeyboardSummary");
				strAppInfo[3] = "clevokeyboard:";
				strAppInfo[4] = "LED Keyboard Setting";
				break;
			case 5:
				strAppInfo[0] = "GPU Overclocking";
				strAppInfo[1] = "Image/ic_gpu.png";
				strAppInfo[2] = lang.TranslationLanguage("_GPUSummary");
				strAppInfo[3] = "clevogpu:";
				strAppInfo[4] = "GPU Overclocking";
				break;
			case 6:
				strAppInfo[0] = "CPU Overclocking";
				strAppInfo[1] = "Image/ic_cpu.png";
				strAppInfo[2] = lang.TranslationLanguage("_CPUSummary");
				strAppInfo[3] = "clevocpu:";
				strAppInfo[4] = "CPU OverClocking";
				break;
			case 7:
				strAppInfo[0] = "FAN Speed Control";
				strAppInfo[1] = "Image/ic_fan.png";
				strAppInfo[2] = lang.TranslationLanguage("_FANSummary");
				strAppInfo[3] = "clevofan:";
				strAppInfo[4] = "Fan Speed Setting";
				break;
			case 8:
				strAppInfo[0] = "Energy Save";
				strAppInfo[1] = "Image/ic_energy_save_utility_300x300.png";
				strAppInfo[2] = lang.TranslationLanguage("_EnergySaveSummary");
				strAppInfo[3] = "clevoenergy:";
				strAppInfo[4] = "Energy Save";
				break;
			case 9:
				strAppInfo[0] = "Battery Utility";
				strAppInfo[1] = "Image/ic_battery_utility_300x300.png";
				strAppInfo[2] = lang.TranslationLanguage("_BatteryUtilitySummary");
				strAppInfo[3] = "clevobattery:";
				strAppInfo[4] = "Battery Utility";
				break;
			default:
				strAppInfo = null;
				break;
			}
		}

		private void InitAppInfo(List<AppInfo> _appInfo)
		{
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Expected Obj, but got Unknown
			for (int i = 0; i < _appInfo.Count; i++)
			{
				BitmapImage source = new BitmapImage(new Uri(_appInfo[i].AppIconPath, UriKind.Relative));
				switch (i)
				{
				case 0:
					((UIElement)App1_frame).IsEnabled = true;
					App1.Source = (ImageSource)(object)source;
					App1_Description.Text = _appInfo[i].AppDescription;
					App1_label.Text = _appInfo[i].AppLabel;
					App1_Tooltip.Text = _appInfo[i].AppDescription;
					break;
				case 1:
					((UIElement)App2_frame).IsEnabled = true;
					App2.Source = (ImageSource)(object)source;
					App2_Description.Text = _appInfo[i].AppDescription;
					App2_label.Text = _appInfo[i].AppLabel;
					App2_Tooltip.Text = _appInfo[i].AppDescription;
					break;
				case 2:
					((UIElement)App3_frame).IsEnabled = true;
					App3.Source = (ImageSource)(object)source;
					App3_Description.Text = _appInfo[i].AppDescription;
					App3_label.Text = _appInfo[i].AppLabel;
					App3_Tooltip.Text = _appInfo[i].AppDescription;
					break;
				case 3:
					((UIElement)App4_frame).IsEnabled = true;
					App4.Source = (ImageSource)(object)source;
					App4_Description.Text = _appInfo[i].AppDescription;
					App4_label.Text = _appInfo[i].AppLabel;
					App4_Tooltip.Text = _appInfo[i].AppDescription;
					break;
				case 4:
					((UIElement)App5_frame).IsEnabled = true;
					App5.Source = (ImageSource)(object)source;
					App5_Description.Text = _appInfo[i].AppDescription;
					App5_label.Text = _appInfo[i].AppLabel;
					App5_Tooltip.Text = _appInfo[i].AppDescription;
					break;
				case 5:
					((UIElement)App6_frame).IsEnabled = true;
					App6.Source = (ImageSource)(object)source;
					App6_Description.Text = _appInfo[i].AppDescription;
					App6_label.Text = _appInfo[i].AppLabel;
					App6_Tooltip.Text = _appInfo[i].AppDescription;
					break;
				case 6:
					((UIElement)App7_frame).IsEnabled = true;
					App7.Source = (ImageSource)(object)source;
					App7_Description.Text = _appInfo[i].AppDescription;
					App7_label.Text = _appInfo[i].AppLabel;
					App7_Tooltip.Text = _appInfo[i].AppDescription;
					break;
				case 7:
					((UIElement)App8_frame).IsEnabled = true;
					App8.Source = (ImageSource)(object)source;
					App8_Description.Text = _appInfo[i].AppDescription;
					App8_label.Text = _appInfo[i].AppLabel;
					App8_Tooltip.Text = _appInfo[i].AppDescription;
					break;
				}
			}
		}

		private void Button_Click_Close(object sender, RoutedEventArgs e)
		{
			SetReadXTUInfo(0);
			SetCC30_APP_Launch(0);
			((Window)this).Close();
		}

		private void SetReadXTUInfo(int v)
		{
			byte[] bytes = BitConverter.GetBytes(v);
			DCHU.WriteAppSettings(6, 253, 1, bytes);
		}

		private void Button_Click_Minimize(object sender, RoutedEventArgs e)
		{
			((Window)this).WindowState = (WindowState)1;
		}

		private void App1_frame_MouseEnter(object sender, MouseEventArgs e)
		{
		}

		private void App1_frame_MouseLeave(object sender, MouseEventArgs e)
		{
		}

		private void App1_frame_MouseDown(object sender, MouseButtonEventArgs e)
		{
			((UIElement)App1_frame).IsEnabled = false;
			ClickTimer.Start();
			frame_MouseDown(1);
		}

		private void App2_frame_MouseEnter(object sender, MouseEventArgs e)
		{
		}

		private void App2_frame_MouseLeave(object sender, MouseEventArgs e)
		{
		}

		private void App2_frame_MouseDown(object sender, MouseButtonEventArgs e)
		{
			((UIElement)App2_frame).IsEnabled = false;
			ClickTimer.Start();
			frame_MouseDown(2);
		}

		private void App3_frame_MouseEnter(object sender, MouseEventArgs e)
		{
		}

		private void App3_frame_MouseLeave(object sender, MouseEventArgs e)
		{
		}

		private void App3_frame_MouseDown(object sender, MouseButtonEventArgs e)
		{
			((UIElement)App3_frame).IsEnabled = false;
			ClickTimer.Start();
			frame_MouseDown(3);
		}

		private void App4_frame_MouseEnter(object sender, MouseEventArgs e)
		{
		}

		private void App4_frame_MouseLeave(object sender, MouseEventArgs e)
		{
		}

		private void App4_frame_MouseDown(object sender, MouseButtonEventArgs e)
		{
			((UIElement)App4_frame).IsEnabled = false;
			ClickTimer.Start();
			frame_MouseDown(4);
		}

		private void App5_frame_MouseEnter(object sender, MouseEventArgs e)
		{
		}

		private void App5_frame_MouseLeave(object sender, MouseEventArgs e)
		{
		}

		private void App5_frame_MouseDown(object sender, MouseButtonEventArgs e)
		{
			((UIElement)App5_frame).IsEnabled = false;
			ClickTimer.Start();
			frame_MouseDown(5);
		}

		private void App6_frame_MouseEnter(object sender, MouseEventArgs e)
		{
		}

		private void App6_frame_MouseLeave(object sender, MouseEventArgs e)
		{
		}

		private void App6_frame_MouseDown(object sender, MouseButtonEventArgs e)
		{
			((UIElement)App6_frame).IsEnabled = false;
			ClickTimer.Start();
			frame_MouseDown(6);
		}

		private void App7_frame_MouseEnter(object sender, MouseEventArgs e)
		{
		}

		private void App7_frame_MouseLeave(object sender, MouseEventArgs e)
		{
		}

		private void App7_frame_MouseDown(object sender, MouseButtonEventArgs e)
		{
			((UIElement)App7_frame).IsEnabled = false;
			ClickTimer.Start();
			frame_MouseDown(7);
		}

		private void App8_frame_MouseEnter(object sender, MouseEventArgs e)
		{
		}

		private void App8_frame_MouseLeave(object sender, MouseEventArgs e)
		{
		}

		private void App8_frame_MouseDown(object sender, MouseButtonEventArgs e)
		{
			((UIElement)App8_frame).IsEnabled = false;
			ClickTimer.Start();
			frame_MouseDown(8);
		}

		private void Apps_8_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
		{
			//IL_0004: Unknown result type (might be due to invalid IL or missing references)
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			point = ((MouseEventArgs)e).GetPosition((IInputElement)(object)this);
			if (point.Y < 100.0 && point.X > 213.0 && point.X < 864.0)
			{
				((Window)this).DragMove();
			}
		}

		private void Apps_FnKey_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
		{
			//IL_0004: Unknown result type (might be due to invalid IL or missing references)
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			point = ((MouseEventArgs)e).GetPosition((IInputElement)(object)this);
			if (point.Y < 100.0 && point.X > 213.0 && point.X < 864.0)
			{
				((Window)this).DragMove();
			}
		}

		private void UpdateUI()
		{
			if (!isFnKeyOn)
			{
				((UIElement)Apps_8).Visibility = (Visibility)1;
				((UIElement)Apps_8).IsEnabled = false;
				((UIElement)Apps_FnKey).Visibility = (Visibility)0;
				((UIElement)Apps_FnKey).IsEnabled = true;
				ReadPowerModeInsydeBuffer();
				switch (powerModeValue)
				{
				case 0:
					((ToggleButton)RB_Quite).IsChecked = true;
					break;
				case 1:
					((ToggleButton)RB_powerSaving).IsChecked = true;
					break;
				case 2:
					((ToggleButton)RB_performance).IsChecked = true;
					break;
				case 3:
					((ToggleButton)RB_Entertainment).IsChecked = true;
					break;
				default:
					((ToggleButton)RB_Entertainment).IsChecked = true;
					break;
				}
				isFnKeyOn = true;
			}
			else
			{
				((UIElement)Apps_8).Visibility = (Visibility)0;
				((UIElement)Apps_8).IsEnabled = true;
				((UIElement)Apps_FnKey).Visibility = (Visibility)1;
				((UIElement)Apps_FnKey).IsEnabled = false;
				ReadPowerModeInsydeBuffer();
				UpdatePowerModeIconPath();
				isFnKeyOn = false;
			}
		}

		private void RB_performance_Click(object sender, RoutedEventArgs e)
		{
			DebugLog.WriteDbgLog2Outlog("clevocc30^101^2");
			Mouse.OverrideCursor = Cursors.Wait;
			((UIElement)RB_Entertainment).IsEnabled = false;
			((UIElement)RB_performance).IsEnabled = false;
			((UIElement)RB_powerSaving).IsEnabled = false;
			((UIElement)RB_Quite).IsEnabled = false;
			LoadingTimer.Start();
		}

		private void RB_Entertainment_Click(object sender, RoutedEventArgs e)
		{
			DebugLog.WriteDbgLog2Outlog("clevocc30^101^3");
			Mouse.OverrideCursor = Cursors.Wait;
			((UIElement)RB_Entertainment).IsEnabled = false;
			((UIElement)RB_performance).IsEnabled = false;
			((UIElement)RB_powerSaving).IsEnabled = false;
			((UIElement)RB_Quite).IsEnabled = false;
			LoadingTimer.Start();
		}

		private void RB_powerSaving_Click(object sender, RoutedEventArgs e)
		{
			DebugLog.WriteDbgLog2Outlog("clevocc30^101^1");
			Mouse.OverrideCursor = Cursors.Wait;
			((UIElement)RB_Entertainment).IsEnabled = false;
			((UIElement)RB_performance).IsEnabled = false;
			((UIElement)RB_powerSaving).IsEnabled = false;
			((UIElement)RB_Quite).IsEnabled = false;
			LoadingTimer.Start();
		}

		private void RB_Quite_Click(object sender, RoutedEventArgs e)
		{
			DebugLog.WriteDbgLog2Outlog("clevocc30^101^0");
			Mouse.OverrideCursor = Cursors.Wait;
			((UIElement)RB_Entertainment).IsEnabled = false;
			((UIElement)RB_performance).IsEnabled = false;
			((UIElement)RB_powerSaving).IsEnabled = false;
			((UIElement)RB_Quite).IsEnabled = false;
			LoadingTimer.Start();
		}

		private void ReadPowerModeInsydeBuffer()
		{
			int num = -1;
			int num2 = 1;
			byte[] array = new byte[num2];
			int offset = 1;
			int page = 1;
			int num3 = DCHU.ReadAppSettings(page, offset, num2, ref array[0]);
			num = array[0];
			switch (num)
			{
			case 0:
				powerModeValue = 0;
				powerModeIconPath = "Image/ic_quite.png";
				break;
			case 1:
				powerModeValue = 1;
				powerModeIconPath = "Image/ic_power_saving.png";
				break;
			case 2:
				powerModeValue = 2;
				powerModeIconPath = "Image/ic_performance.png";
				break;
			case 3:
				powerModeValue = 3;
				powerModeIconPath = "Image/ic_entertainment.png";
				break;
			default:
				DebugLog.WriteDbgLog2Outlog("clovocc30, ReadPowerModeInsydeBuffer error, data=" + num);
				powerModeValue = 3;
				powerModeIconPath = "Image/ic_entertainment.png";
				break;
			}
		}

		private void UpdatePowerModeIconPath()
		{
			for (int i = 0; i < _appInfo.Count; i++)
			{
				if (_appInfo[i].AppURI.Contains("clevofnkey"))
				{
					_appInfo[i].AppIconPath = powerModeIconPath;
				}
			}
			InitAppInfo(_appInfo);
		}

		public int SetCC30_APP_Launch(int value)
		{
			int page = 1;
			int offset = 7;
			byte[] bytes = BitConverter.GetBytes(value);
			int length = 1;
			DCHU.WriteAppSettings(page, offset, length, bytes);
			return 1;
		}

		private void Apps_8_MouseMove(object sender, MouseEventArgs e)
		{
			//IL_0004: Unknown result type (might be due to invalid IL or missing references)
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			point = e.GetPosition((IInputElement)(object)this);
			if (point.Y < 100.0 && point.X > 213.0 && point.X < 864.0)
			{
				Mouse.OverrideCursor = Cursors.SizeAll;
			}
			else
			{
				Mouse.OverrideCursor = null;
			}
		}

		private async void frame_MouseDown(int v)
		{
			int arrayPosition = v - 1;
			if (_appInfo[arrayPosition].AppURI.Contains("clevofnkey"))
			{
				UpdateUI();
			}
			else if (_appInfo[arrayPosition].AppURI.Contains("clevocpu"))
			{
				byte[] buffer = BitConverter.GetBytes(1);
				DCHU.WriteAppSettings(6, 253, 1, buffer);
				Uri uri = new Uri(_appInfo[arrayPosition].AppURI);
				await Launcher.LaunchUriAsync(uri);
				ChangeFocus(_appInfo[v - 1].WindowName);
			}
			else
			{
				Uri uri2 = new Uri(_appInfo[arrayPosition].AppURI);
				await Launcher.LaunchUriAsync(uri2);
				ChangeFocus(_appInfo[v - 1].WindowName);
			}
		}

		private void Window_ContentRendered(object sender, EventArgs e)
		{
			((Window)this).Topmost = false;
		}

		private TextBlock NewTextBlockForToolTip(string text, int width)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Expected Obj, but got Unknown
			TextBlock val = new TextBlock();
			val.Text = text;
			val.FontSize = 19.0;
			val.FontFamily = new FontFamily("Arial");
			val.TextWrapping = (TextWrapping)2;
			val.Foreground = (Brush)(object)Brushes.Black;
			((FrameworkElement)val).HorizontalAlignment = (HorizontalAlignment)0;
			if (width != 0)
			{
				((FrameworkElement)val).Width = width;
			}
			return val;
		}

		[DllImport("user32.dll")]
		[return: MarshalAs(UnmanagedType.Bool)]
		private static extern bool SetForegroundWindow(IntPtr hWnd);

		[DllImport("user32.dll")]
		private static extern IntPtr FindWindow(string lp1, string lp2);

		private void ChangeFocus(string windowName)
		{
			IntPtr zero = IntPtr.Zero;
			Thread.Sleep(1000);
			zero = FindWindow(null, windowName);
			SetForegroundWindow(zero);
		}

		private void BTN_back_Click(object sender, RoutedEventArgs e)
		{
			UpdateUI();
		}

		private void Window_Closing(object sender, CancelEventArgs e)
		{
			SetReadXTUInfo(0);
			SetCC30_APP_Launch(0);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
		public void InitializeComponent()
		{
			if (!_contentLoaded)
			{
				_contentLoaded = true;
				Uri uri = new Uri("/ControlCenter30;component/page_8apps.xaml", UriKind.Relative);
				Application.LoadComponent((object)this, uri);
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
		[EditorBrowsable(EditorBrowsableState.Never)]
		void IComponentConnector.Connect(int connectionId, object target)
		{
			//IL_0155: Unknown result type (might be due to invalid IL or missing references)
			//IL_015f: Expected Obj, but got Unknown
			//IL_016c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0176: Expected Obj, but got Unknown
			//IL_0184: Unknown result type (might be due to invalid IL or missing references)
			//IL_018e: Expected Obj, but got Unknown
			//IL_0196: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a0: Expected Obj, but got Unknown
			//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b1: Expected Obj, but got Unknown
			//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cd: Expected Obj, but got Unknown
			//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ea: Expected Obj, but got Unknown
			//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fc: Expected Obj, but got Unknown
			//IL_0203: Unknown result type (might be due to invalid IL or missing references)
			//IL_020d: Expected Obj, but got Unknown
			//IL_0214: Unknown result type (might be due to invalid IL or missing references)
			//IL_021e: Expected Obj, but got Unknown
			//IL_0225: Unknown result type (might be due to invalid IL or missing references)
			//IL_022f: Expected Obj, but got Unknown
			//IL_0236: Unknown result type (might be due to invalid IL or missing references)
			//IL_0240: Expected Obj, but got Unknown
			//IL_0247: Unknown result type (might be due to invalid IL or missing references)
			//IL_0251: Expected Obj, but got Unknown
			//IL_0258: Unknown result type (might be due to invalid IL or missing references)
			//IL_0262: Expected Obj, but got Unknown
			//IL_0269: Unknown result type (might be due to invalid IL or missing references)
			//IL_0273: Expected Obj, but got Unknown
			//IL_027a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0284: Expected Obj, but got Unknown
			//IL_028b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0295: Expected Obj, but got Unknown
			//IL_029c: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a6: Expected Obj, but got Unknown
			//IL_02ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b7: Expected Obj, but got Unknown
			//IL_02be: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c8: Expected Obj, but got Unknown
			//IL_02cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d9: Expected Obj, but got Unknown
			//IL_02e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ea: Expected Obj, but got Unknown
			//IL_02f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_02fb: Expected Obj, but got Unknown
			//IL_0302: Unknown result type (might be due to invalid IL or missing references)
			//IL_030c: Expected Obj, but got Unknown
			//IL_0313: Unknown result type (might be due to invalid IL or missing references)
			//IL_031d: Expected Obj, but got Unknown
			//IL_0324: Unknown result type (might be due to invalid IL or missing references)
			//IL_032e: Expected Obj, but got Unknown
			//IL_0335: Unknown result type (might be due to invalid IL or missing references)
			//IL_033f: Expected Obj, but got Unknown
			//IL_0346: Unknown result type (might be due to invalid IL or missing references)
			//IL_0350: Expected Obj, but got Unknown
			//IL_0357: Unknown result type (might be due to invalid IL or missing references)
			//IL_0361: Expected Obj, but got Unknown
			//IL_0368: Unknown result type (might be due to invalid IL or missing references)
			//IL_0372: Expected Obj, but got Unknown
			//IL_0379: Unknown result type (might be due to invalid IL or missing references)
			//IL_0383: Expected Obj, but got Unknown
			//IL_038a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0394: Expected Obj, but got Unknown
			//IL_039b: Unknown result type (might be due to invalid IL or missing references)
			//IL_03a5: Expected Obj, but got Unknown
			//IL_03ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_03b6: Expected Obj, but got Unknown
			//IL_03bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_03c7: Expected Obj, but got Unknown
			//IL_03ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_03d8: Expected Obj, but got Unknown
			//IL_03df: Unknown result type (might be due to invalid IL or missing references)
			//IL_03e9: Expected Obj, but got Unknown
			//IL_03f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_03fa: Expected Obj, but got Unknown
			//IL_0401: Unknown result type (might be due to invalid IL or missing references)
			//IL_040b: Expected Obj, but got Unknown
			//IL_0412: Unknown result type (might be due to invalid IL or missing references)
			//IL_041c: Expected Obj, but got Unknown
			//IL_0429: Unknown result type (might be due to invalid IL or missing references)
			//IL_0433: Expected Obj, but got Unknown
			//IL_0441: Unknown result type (might be due to invalid IL or missing references)
			//IL_044b: Expected Obj, but got Unknown
			//IL_0459: Unknown result type (might be due to invalid IL or missing references)
			//IL_0463: Expected Obj, but got Unknown
			//IL_046b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0475: Expected Obj, but got Unknown
			//IL_047c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0486: Expected Obj, but got Unknown
			//IL_0493: Unknown result type (might be due to invalid IL or missing references)
			//IL_049d: Expected Obj, but got Unknown
			//IL_04ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_04b5: Expected Obj, but got Unknown
			//IL_04c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_04cd: Expected Obj, but got Unknown
			//IL_04d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_04df: Expected Obj, but got Unknown
			//IL_04e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_04f0: Expected Obj, but got Unknown
			//IL_04fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0507: Expected Obj, but got Unknown
			//IL_0515: Unknown result type (might be due to invalid IL or missing references)
			//IL_051f: Expected Obj, but got Unknown
			//IL_052d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0537: Expected Obj, but got Unknown
			//IL_053f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0549: Expected Obj, but got Unknown
			//IL_0550: Unknown result type (might be due to invalid IL or missing references)
			//IL_055a: Expected Obj, but got Unknown
			//IL_0567: Unknown result type (might be due to invalid IL or missing references)
			//IL_0571: Expected Obj, but got Unknown
			//IL_057f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0589: Expected Obj, but got Unknown
			//IL_0597: Unknown result type (might be due to invalid IL or missing references)
			//IL_05a1: Expected Obj, but got Unknown
			//IL_05a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_05b3: Expected Obj, but got Unknown
			//IL_05ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_05c4: Expected Obj, but got Unknown
			//IL_05d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_05db: Expected Obj, but got Unknown
			//IL_05e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_05f3: Expected Obj, but got Unknown
			//IL_0601: Unknown result type (might be due to invalid IL or missing references)
			//IL_060b: Expected Obj, but got Unknown
			//IL_0613: Unknown result type (might be due to invalid IL or missing references)
			//IL_061d: Expected Obj, but got Unknown
			//IL_0624: Unknown result type (might be due to invalid IL or missing references)
			//IL_062e: Expected Obj, but got Unknown
			//IL_063b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0645: Expected Obj, but got Unknown
			//IL_0653: Unknown result type (might be due to invalid IL or missing references)
			//IL_065d: Expected Obj, but got Unknown
			//IL_066b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0675: Expected Obj, but got Unknown
			//IL_067d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0687: Expected Obj, but got Unknown
			//IL_068e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0698: Expected Obj, but got Unknown
			//IL_06a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_06af: Expected Obj, but got Unknown
			//IL_06bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_06c7: Expected Obj, but got Unknown
			//IL_06d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_06df: Expected Obj, but got Unknown
			//IL_06e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_06f1: Expected Obj, but got Unknown
			//IL_06f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0702: Expected Obj, but got Unknown
			//IL_070f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0719: Expected Obj, but got Unknown
			//IL_0727: Unknown result type (might be due to invalid IL or missing references)
			//IL_0731: Expected Obj, but got Unknown
			//IL_073f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0749: Expected Obj, but got Unknown
			//IL_0751: Unknown result type (might be due to invalid IL or missing references)
			//IL_075b: Expected Obj, but got Unknown
			//IL_0762: Unknown result type (might be due to invalid IL or missing references)
			//IL_076c: Expected Obj, but got Unknown
			//IL_0779: Unknown result type (might be due to invalid IL or missing references)
			//IL_0783: Expected Obj, but got Unknown
			//IL_078b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0795: Expected Obj, but got Unknown
			//IL_07a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_07ac: Expected Obj, but got Unknown
			//IL_07b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_07be: Expected Obj, but got Unknown
			//IL_07cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_07d5: Expected Obj, but got Unknown
			//IL_07dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_07e7: Expected Obj, but got Unknown
			//IL_07ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_07f8: Expected Obj, but got Unknown
			//IL_07ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0809: Expected Obj, but got Unknown
			//IL_0816: Unknown result type (might be due to invalid IL or missing references)
			//IL_0820: Expected Obj, but got Unknown
			//IL_0828: Unknown result type (might be due to invalid IL or missing references)
			//IL_0832: Expected Obj, but got Unknown
			//IL_083f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0849: Expected Obj, but got Unknown
			//IL_0851: Unknown result type (might be due to invalid IL or missing references)
			//IL_085b: Expected Obj, but got Unknown
			//IL_0868: Unknown result type (might be due to invalid IL or missing references)
			//IL_0872: Expected Obj, but got Unknown
			//IL_087a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0884: Expected Obj, but got Unknown
			//IL_0891: Unknown result type (might be due to invalid IL or missing references)
			//IL_089b: Expected Obj, but got Unknown
			//IL_08a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_08ad: Expected Obj, but got Unknown
			//IL_08b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_08bb: Expected Obj, but got Unknown
			//IL_08c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_08d2: Expected Obj, but got Unknown
			//IL_08d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_08e1: Expected Obj, but got Unknown
			//IL_08ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_08f8: Expected Obj, but got Unknown
			//IL_08fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0907: Expected Obj, but got Unknown
			//IL_0914: Unknown result type (might be due to invalid IL or missing references)
			//IL_091e: Expected Obj, but got Unknown
			switch (connectionId)
			{
			case 1:
				((Window)(Page_8Apps)target).ContentRendered += Window_ContentRendered;
				((Window)(Page_8Apps)target).Closing += Window_Closing;
				break;
			case 2:
				Apps_8 = (Canvas)target;
				((UIElement)Apps_8).MouseLeftButtonDown += Apps_8_MouseLeftButtonDown;
				((UIElement)Apps_8).MouseMove += Apps_8_MouseMove;
				break;
			case 3:
				Apps_8_bg = (ImageBrush)target;
				break;
			case 4:
				Title_name = (Image)target;
				break;
			case 5:
				((ButtonBase)(Button)target).Click += Button_Click_Close;
				break;
			case 6:
				((ButtonBase)(Button)target).Click += Button_Click_Minimize;
				break;
			case 7:
				App1_label = (TextBox)target;
				break;
			case 8:
				App2_label = (TextBox)target;
				break;
			case 9:
				App3_label = (TextBox)target;
				break;
			case 10:
				App4_label = (TextBox)target;
				break;
			case 11:
				App5_label = (TextBox)target;
				break;
			case 12:
				App6_label = (TextBox)target;
				break;
			case 13:
				App7_label = (TextBox)target;
				break;
			case 14:
				App8_label = (TextBox)target;
				break;
			case 15:
				App1 = (Image)target;
				break;
			case 16:
				App2 = (Image)target;
				break;
			case 17:
				App3 = (Image)target;
				break;
			case 18:
				App4 = (Image)target;
				break;
			case 19:
				App5 = (Image)target;
				break;
			case 20:
				App6 = (Image)target;
				break;
			case 21:
				App7 = (Image)target;
				break;
			case 22:
				App8 = (Image)target;
				break;
			case 23:
				App1_frame_bg = (Image)target;
				break;
			case 24:
				App2_frame_bg = (Image)target;
				break;
			case 25:
				App3_frame_bg = (Image)target;
				break;
			case 26:
				App4_frame_bg = (Image)target;
				break;
			case 27:
				App5_frame_bg = (Image)target;
				break;
			case 28:
				App6_frame_bg = (Image)target;
				break;
			case 29:
				App7_frame_bg = (Image)target;
				break;
			case 30:
				App8_frame_bg = (Image)target;
				break;
			case 31:
				App1_Description = (TextBox)target;
				break;
			case 32:
				App2_Description = (TextBox)target;
				break;
			case 33:
				App3_Description = (TextBox)target;
				break;
			case 34:
				App4_Description = (TextBox)target;
				break;
			case 35:
				App5_Description = (TextBox)target;
				break;
			case 36:
				App6_Description = (TextBox)target;
				break;
			case 37:
				App7_Description = (TextBox)target;
				break;
			case 38:
				App8_Description = (TextBox)target;
				break;
			case 39:
				App1_frame = (Image)target;
				((UIElement)App1_frame).MouseEnter += App1_frame_MouseEnter;
				((UIElement)App1_frame).MouseLeave += App1_frame_MouseLeave;
				((UIElement)App1_frame).MouseDown += App1_frame_MouseDown;
				break;
			case 40:
				App1_Tooltip = (TextBlock)target;
				break;
			case 41:
				App2_frame = (Image)target;
				((UIElement)App2_frame).MouseEnter += App2_frame_MouseEnter;
				((UIElement)App2_frame).MouseLeave += App2_frame_MouseLeave;
				((UIElement)App2_frame).MouseDown += App2_frame_MouseDown;
				break;
			case 42:
				App2_Tooltip = (TextBlock)target;
				break;
			case 43:
				App3_frame = (Image)target;
				((UIElement)App3_frame).MouseEnter += App3_frame_MouseEnter;
				((UIElement)App3_frame).MouseLeave += App3_frame_MouseLeave;
				((UIElement)App3_frame).MouseDown += App3_frame_MouseDown;
				break;
			case 44:
				App3_Tooltip = (TextBlock)target;
				break;
			case 45:
				App4_frame = (Image)target;
				((UIElement)App4_frame).MouseEnter += App4_frame_MouseEnter;
				((UIElement)App4_frame).MouseLeave += App4_frame_MouseLeave;
				((UIElement)App4_frame).MouseDown += App4_frame_MouseDown;
				break;
			case 46:
				App4_Tooltip = (TextBlock)target;
				break;
			case 47:
				App5_frame = (Image)target;
				((UIElement)App5_frame).MouseEnter += App5_frame_MouseEnter;
				((UIElement)App5_frame).MouseLeave += App5_frame_MouseLeave;
				((UIElement)App5_frame).MouseDown += App5_frame_MouseDown;
				break;
			case 48:
				App5_Tooltip = (TextBlock)target;
				break;
			case 49:
				App6_frame = (Image)target;
				((UIElement)App6_frame).MouseEnter += App6_frame_MouseEnter;
				((UIElement)App6_frame).MouseLeave += App6_frame_MouseLeave;
				((UIElement)App6_frame).MouseDown += App6_frame_MouseDown;
				break;
			case 50:
				App6_Tooltip = (TextBlock)target;
				break;
			case 51:
				App7_frame = (Image)target;
				((UIElement)App7_frame).MouseEnter += App7_frame_MouseEnter;
				((UIElement)App7_frame).MouseLeave += App7_frame_MouseLeave;
				((UIElement)App7_frame).MouseDown += App7_frame_MouseDown;
				break;
			case 52:
				App7_Tooltip = (TextBlock)target;
				break;
			case 53:
				App8_frame = (Image)target;
				((UIElement)App8_frame).MouseEnter += App8_frame_MouseEnter;
				((UIElement)App8_frame).MouseLeave += App8_frame_MouseLeave;
				((UIElement)App8_frame).MouseDown += App8_frame_MouseDown;
				break;
			case 54:
				App8_Tooltip = (TextBlock)target;
				break;
			case 55:
				BTN_close = (Button)target;
				((ButtonBase)BTN_close).Click += Button_Click_Close;
				break;
			case 56:
				BTN_min = (Button)target;
				((ButtonBase)BTN_min).Click += Button_Click_Minimize;
				break;
			case 57:
				Apps_FnKey = (Canvas)target;
				((UIElement)Apps_FnKey).MouseLeftButtonDown += Apps_FnKey_MouseLeftButtonDown;
				break;
			case 58:
				Apps_8_bg_powermode = (ImageBrush)target;
				break;
			case 59:
				bg_system_layer3 = (Image)target;
				break;
			case 60:
				RB_performance = (RadioButton)target;
				((ButtonBase)RB_performance).Click += RB_performance_Click;
				break;
			case 61:
				RB_Entertainment = (RadioButton)target;
				((ButtonBase)RB_Entertainment).Click += RB_Entertainment_Click;
				break;
			case 62:
				RB_powerSaving = (RadioButton)target;
				((ButtonBase)RB_powerSaving).Click += RB_powerSaving_Click;
				break;
			case 63:
				RB_Quite = (RadioButton)target;
				((ButtonBase)RB_Quite).Click += RB_Quite_Click;
				break;
			case 64:
				labelBack = (Label)target;
				break;
			case 65:
				BTN_close_Copy = (Button)target;
				((ButtonBase)BTN_close_Copy).Click += Button_Click_Close;
				break;
			case 66:
				BTN_min_Copy = (Button)target;
				((ButtonBase)BTN_min_Copy).Click += Button_Click_Minimize;
				break;
			case 67:
				BTN_back = (Button)target;
				((ButtonBase)BTN_back).Click += BTN_back_Click;
				break;
			default:
				_contentLoaded = true;
				break;
			}
		}
	}
}
namespace ControlCenter30.Properties
{
	[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "15.0.0.0")]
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
					ResourceManager resourceManager = new ResourceManager("ControlCenter30.Properties.Resources", typeof(Resources).Assembly);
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
	[GeneratedCode("Microsoft.VisualStudio.Editors.SettingsDesigner.SettingsSingleFileGenerator", "15.9.0.0")]
	internal sealed class Settings : ApplicationSettingsBase
	{
		private static Settings defaultInstance = (Settings)(object)SettingsBase.Synchronized((SettingsBase)(object)new Settings());

		public static Settings Default => defaultInstance;
	}
}
