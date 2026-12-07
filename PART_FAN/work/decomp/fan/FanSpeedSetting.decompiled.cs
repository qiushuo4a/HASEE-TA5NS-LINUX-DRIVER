using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Diagnostics;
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
using System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Resources;
using System.Windows.Shapes;
using System.Windows.Threading;
using FanSpeedSetting.UControl;
using Microsoft.Win32;

[assembly: CompilationRelaxations(8)]
[assembly: RuntimeCompatibility(WrapNonExceptionThrows = true)]
[assembly: Debuggable(DebuggableAttribute.DebuggingModes.Default | DebuggableAttribute.DebuggingModes.DisableOptimizations | DebuggableAttribute.DebuggingModes.IgnoreSymbolStoreSequencePoints | DebuggableAttribute.DebuggingModes.EnableEditAndContinue)]
[assembly: AssemblyTitle("Fan Speed Setting")]
[assembly: AssemblyDescription("")]
[assembly: AssemblyConfiguration("")]
[assembly: AssemblyCompany("")]
[assembly: AssemblyProduct("Fan Speed Setting")]
[assembly: AssemblyCopyright("Copyright ©  2018")]
[assembly: AssemblyTrademark("")]
[assembly: ComVisible(false)]
[assembly: ThemeInfo(/*Could not decode attribute arguments.*/)]
[assembly: AssemblyFileVersion("3.52.0.0")]
[assembly: AssemblyAssociatedContentFile("insydedchu.dll")]
[assembly: TargetFramework(".NETFramework,Version=v4.6.1", FrameworkDisplayName = ".NET Framework 4.6.1")]
[assembly: AssemblyVersion("3.52.0.0")]
namespace XamlGeneratedNamespace
{
	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public sealed class GeneratedInternalTypeHelper : InternalTypeHelper
	{
		protected override object CreateInstance(Type type, CultureInfo culture)
		{
			return Activator.CreateInstance(type, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.CreateInstance, null, null, culture);
		}

		protected override object GetPropertyValue(PropertyInfo propertyInfo, object target, CultureInfo culture)
		{
			return propertyInfo.GetValue(target, BindingFlags.Default, null, null, culture);
		}

		protected override void SetPropertyValue(PropertyInfo propertyInfo, object target, object value, CultureInfo culture)
		{
			propertyInfo.SetValue(target, value, BindingFlags.Default, null, null, culture);
		}

		protected override Delegate CreateDelegate(Type delegateType, object target, string handler)
		{
			return (Delegate)target.GetType().InvokeMember("_CreateDelegate", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.InvokeMethod, null, target, new object[2] { delegateType, handler }, null);
		}

		protected override void AddEventHandler(EventInfo eventInfo, object target, Delegate handler)
		{
			eventInfo.AddEventHandler(target, handler);
		}
	}
}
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
			logo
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

		public enum LEDKB_Command
		{
			SendDataArray = 22,
			SetKBLEDSleepTimer,
			SetLEDKBOnOff,
			SetKbBrightness,
			SetKB_Mode,
			WriteToReg,
			LoadDefault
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
			RGBFakeWhile = 6,
			RGBFakeWhileCustom = 22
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
			BatteryFullDischarge = 273,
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

		public enum Customer
		{
			Standard,
			Tronic5,
			MCJ,
			Seager,
			Gigabyte,
			EPSON,
			Santech
		}
	}
}
namespace FanSpeedSetting
{
	internal class DebugLog
	{
		public static void WriteDbgLog2Outlog(string log)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Expected Obj, but got Unknown
			try
			{
				EventLog val = new EventLog();
				val.Source = "PowerBIOSServer_Out";
				val.Log = "OutLog";
				log = "DebugFan:" + log;
				val.WriteEntry(log);
			}
			catch
			{
			}
		}

		public static void SendOutlog_Event(string log)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Expected Obj, but got Unknown
			try
			{
				EventLog val = new EventLog();
				val.Source = "PowerBIOSServer_Out";
				val.Log = "OutLog";
				log = "clevofan^" + log;
				val.WriteEntry(log);
			}
			catch
			{
			}
		}
	}
	public class FAN
	{
		public Global.FanArgs Fan_CPU = new Global.FanArgs();

		public Global.FanArgs Fan_GPU1 = new Global.FanArgs();

		public Global.FanArgs Fan_GPU2 = new Global.FanArgs();

		public int FanCount = 0;

		public int InitFanMode = 0;

		public int FanMode = 0;

		public int FanOffset = 0;

		public int TurboFanStatus = 0;

		public int FanAPPVersion_Major = 0;

		public int FanAPPVersion_Minor = 0;

		public int FanAPPVersion_Revision = 0;

		public int FanAPPVersion_Build = 0;

		public int AntiDust_RunStatus = 0;

		public int AntiDust_Scheduler_status = 0;

		public int AntiDust_S_Day = 255;

		public int AntiDust_S_Resume = 1;

		public int AntiDust_S_Hour = 0;

		public int CurrentSituationalMode = 3;

		public bool Support_MaxQ = false;

		public bool FanRusume = false;

		public bool SupportCustomFan = true;

		public bool LoadStorm = true;

		public void Read_FanSpeed()
		{
			byte[] array = new byte[256];
			array = Global.insyde.GetWMIPackage(12);
			Fan_CPU.rpm = array[3] + (array[2] << 8);
			Fan_CPU.duty = array[16];
			Fan_GPU1.rpm = array[5] + (array[4] << 8);
			Fan_GPU1.duty = array[19];
			Fan_GPU2.rpm = array[7] + (array[6] << 8);
			Fan_GPU2.duty = array[22];
			Fan_CPU.remote = Global.RW_REG.CalCPUTemp(Global.RW_REG.GetTDP(), array[18]);
			Fan_GPU1.remote = array[21];
			Fan_GPU2.remote = array[24];
		}

		public void Read_WMI13()
		{
			byte[] array = new byte[256];
			array = Global.insyde.GetWMIPackage(13);
			FanCount = array[12];
			InitFanMode = array[14];
			if (InitFanMode == 5)
			{
				Global.support_bit.MaxQ = true;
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
			DebugLog.WriteDbgLog2Outlog("Get WMI 13 \nFan_CPU.T1=" + Fan_CPU.T1 + "\nFan_CPU.T2=" + Fan_CPU.T2 + "\nFan_CPU.T3=" + Fan_CPU.T3 + "\nFan_CPU.T4=" + Fan_CPU.T4 + "\nFan_CPU.T2_Default=" + Fan_CPU.T2_Default + "\nFan_CPU.T3_Default=" + Fan_CPU.T3_Default + "\nFan_CPU.D1=" + Fan_CPU.D1 + "\nFan_CPU.D2=" + Fan_CPU.D2 + "\nFan_CPU.D3=" + Fan_CPU.D3 + "\nFan_CPU.D4=" + Fan_CPU.D4 + "\nFan_CPU.D2_Default=" + Fan_CPU.D2_Default + "\nFan_CPU.D3_Default=" + Fan_CPU.D3_Default + "\n-------------------------------------------------\nFan_GPU1.T1=" + Fan_GPU1.T1 + "\nFan_GPU1.T2=" + Fan_GPU1.T2 + "\nFan_GPU1.T3=" + Fan_GPU1.T3 + "\nFan_GPU1.T4=" + Fan_GPU1.T4 + "\nFan_GPU1.T2_Default=" + Fan_GPU1.T2_Default + "\nFan_GPU1.T3_Default=" + Fan_GPU1.T3_Default + "\nFan_GPU1.D1=" + Fan_GPU1.D1 + "\nFan_GPU1.D2=" + Fan_GPU1.D2 + "\nFan_GPU1.D3=" + Fan_GPU1.D3 + "\nFan_GPU1.D4=" + Fan_GPU1.D4 + "\nFan_GPU1.D2_Default=" + Fan_GPU1.D2_Default + "\n Fan_GPU1.D3_Default=" + Fan_GPU1.D3_Default + "\n-------------------------------------------------\nFan_GPU2.T1=" + Fan_GPU2.T1 + "\nFan_GPU2.T2=" + Fan_GPU2.T2 + "\nFan_GPU2.T3=" + Fan_GPU2.T3 + "\nFan_GPU2.T4=" + Fan_GPU2.T4 + "\nFan_GPU2.T2_Default=" + Fan_GPU2.T2_Default + "\nFan_GPU2.T3_Default=" + Fan_GPU2.T3_Default + "\nFan_GPU2.D1=" + Fan_GPU2.D1 + "\nFan_GPU2.D2=" + Fan_GPU2.D2 + "\nFan_GPU2.D3=" + Fan_GPU2.D3 + "\nFan_GPU2.D4=" + Fan_GPU2.D4 + "\nFan_GPU2.D2_Default=" + Fan_GPU2.D2_Default + "\n Fan_GPU2.D3_Default=" + Fan_GPU2.D3_Default);
		}

		public void Write_WMI14()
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
			Global.insyde.SetWMIPackage(14, array);
			Global.fan.FanMode = 6;
			SetFanInfo();
		}

		public void Read_FanInfo()
		{
			byte[] array = new byte[256];
			array = Global.insyde.GetAPPData(4, 0, 256);
			InitFanMode = array[4];
			if (InitFanMode == 5)
			{
				Global.support_bit.MaxQ = true;
			}
			FanMode = array[5];
			FanOffset = array[7];
			byte[] array2 = new byte[256];
			array2 = Global.insyde.GetWMIPackage(13);
			FanCount = array2[12];
			byte b = array2[43];
			if (FanCount <= 1 || ((b >> 1) & 1) == 1)
			{
				SupportCustomFan = false;
			}
			if (SupportCustomFan)
			{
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
				DebugLog.WriteDbgLog2Outlog("Get Reg APP Data \nFan_CPU.T1=" + Fan_CPU.T1 + "\nFan_CPU.T2=" + Fan_CPU.T2 + "\nFan_CPU.T3=" + Fan_CPU.T3 + "\nFan_CPU.T4=" + Fan_CPU.T4 + "\nFan_CPU.T2_Default=" + Fan_CPU.T2_Default + "\nFan_CPU.T3_Default=" + Fan_CPU.T3_Default + "\nFan_CPU.D1=" + Fan_CPU.D1 + "\nFan_CPU.D2=" + Fan_CPU.D2 + "\nFan_CPU.D3=" + Fan_CPU.D3 + "\nFan_CPU.D4=" + Fan_CPU.D4 + "\nFan_CPU.D2_Default=" + Fan_CPU.D2_Default + "\nFan_CPU.D3_Default=" + Fan_CPU.D3_Default + "\n-------------------------------------------------\nFan_GPU1.T1=" + Fan_GPU1.T1 + "\nFan_GPU1.T2=" + Fan_GPU1.T2 + "\nFan_GPU1.T3=" + Fan_GPU1.T3 + "\nFan_GPU1.T4=" + Fan_GPU1.T4 + "\nFan_GPU1.T2_Default=" + Fan_GPU1.T2_Default + "\nFan_GPU1.T3_Default=" + Fan_GPU1.T3_Default + "\nFan_GPU1.D1=" + Fan_GPU1.D1 + "\nFan_GPU1.D2=" + Fan_GPU1.D2 + "\nFan_GPU1.D3=" + Fan_GPU1.D3 + "\nFan_GPU1.D4=" + Fan_GPU1.D4 + "\nFan_GPU1.D2_Default=" + Fan_GPU1.D2_Default + "\n Fan_GPU1.D3_Default=" + Fan_GPU1.D3_Default + "\n-------------------------------------------------\nFan_GPU2.T1=" + Fan_GPU2.T1 + "\nFan_GPU2.T2=" + Fan_GPU2.T2 + "\nFan_GPU2.T3=" + Fan_GPU2.T3 + "\nFan_GPU2.T4=" + Fan_GPU2.T4 + "\nFan_GPU2.T2_Default=" + Fan_GPU2.T2_Default + "\nFan_GPU2.T3_Default=" + Fan_GPU2.T3_Default + "\nFan_GPU2.D1=" + Fan_GPU2.D1 + "\nFan_GPU2.D2=" + Fan_GPU2.D2 + "\nFan_GPU2.D3=" + Fan_GPU2.D3 + "\nFan_GPU2.D4=" + Fan_GPU2.D4 + "\nFan_GPU2.D2_Default=" + Fan_GPU2.D2_Default + "\n Fan_GPU2.D3_Default=" + Fan_GPU2.D3_Default);
			}
			if (Global.support_bit.AntiDust_Fan)
			{
				UpdateSystemTime();
				Read_AntiDust_Status();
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
			Global.insyde.SetAPPData(4, 0, 256, array);
			DebugLog.WriteDbgLog2Outlog("Set APP Data \nFan_CPU.T1=" + Fan_CPU.T1 + "\nFan_CPU.T2=" + Fan_CPU.T2 + "\nFan_CPU.T3=" + Fan_CPU.T3 + "\nFan_CPU.T4=" + Fan_CPU.T4 + "\nFan_CPU.T2_Default=" + Fan_CPU.T2_Default + "\nFan_CPU.T3_Default=" + Fan_CPU.T3_Default + "\nFan_CPU.D1=" + Fan_CPU.D1 + "\nFan_CPU.D2=" + Fan_CPU.D2 + "\nFan_CPU.D3=" + Fan_CPU.D3 + "\nFan_CPU.D4=" + Fan_CPU.D4 + "\nFan_CPU.D2_Default=" + Fan_CPU.D2_Default + "\nFan_CPU.D3_Default=" + Fan_CPU.D3_Default + "\n-------------------------------------------------\nFan_GPU1.T1=" + Fan_GPU1.T1 + "\nFan_GPU1.T2=" + Fan_GPU1.T2 + "\nFan_GPU1.T3=" + Fan_GPU1.T3 + "\nFan_GPU1.T4=" + Fan_GPU1.T4 + "\nFan_GPU1.T2_Default=" + Fan_GPU1.T2_Default + "\nFan_GPU1.T3_Default=" + Fan_GPU1.T3_Default + "\nFan_GPU1.D1=" + Fan_GPU1.D1 + "\nFan_GPU1.D2=" + Fan_GPU1.D2 + "\nFan_GPU1.D3=" + Fan_GPU1.D3 + "\nFan_GPU1.D4=" + Fan_GPU1.D4 + "\nFan_GPU1.D2_Default=" + Fan_GPU1.D2_Default + "\n Fan_GPU1.D3_Default=" + Fan_GPU1.D3_Default + "\n-------------------------------------------------\nFan_GPU2.T1=" + Fan_GPU2.T1 + "\nFan_GPU2.T2=" + Fan_GPU2.T2 + "\nFan_GPU2.T3=" + Fan_GPU2.T3 + "\nFan_GPU2.T4=" + Fan_GPU2.T4 + "\nFan_GPU2.T2_Default=" + Fan_GPU2.T2_Default + "\nFan_GPU2.T3_Default=" + Fan_GPU2.T3_Default + "\nFan_GPU2.D1=" + Fan_GPU2.D1 + "\nFan_GPU2.D2=" + Fan_GPU2.D2 + "\nFan_GPU2.D3=" + Fan_GPU2.D3 + "\nFan_GPU2.D4=" + Fan_GPU2.D4 + "\nFan_GPU2.D2_Default=" + Fan_GPU2.D2_Default + "\n Fan_GPU2.D3_Default=" + Fan_GPU2.D3_Default);
		}

		public void SetFanMode(byte mode)
		{
			Global.insyde.SetWMI(121, 1, mode);
			if (mode == 7)
			{
				byte[] data = new byte[1] { 1 };
				Global.insyde.SetAPPData(4, 8, 1, data);
				DebugLog.SendOutlog_Event("113");
			}
			else
			{
				byte[] data2 = new byte[1] { mode };
				Global.insyde.SetAPPData(4, 5, 1, data2);
			}
		}

		public void SetFanOffset(byte offset)
		{
			int data = (int)Math.Round(255.0 * ((double)(int)offset / 100.0), 0);
			Global.insyde.SetWMI(121, 14, (uint)data);
			byte[] data2 = new byte[1] { offset };
			Global.insyde.SetAPPData(4, 7, 1, data2);
		}

		public void WMI13_LoadDefault()
		{
			Global.insyde.SetWMI(121, 34, 1u);
		}

		public void RunAntiDustMode()
		{
			Global.insyde.SetWMI(121, 41, 1u);
			AntiDust_Now();
		}

		public void AntiDust_Now()
		{
			AntiDust_RunStatus = 1;
			byte[] data = new byte[1] { 1 };
			Global.insyde.SetAPPData(4, 80, 1, data);
		}

		public void AntiDust_Done()
		{
			AntiDust_RunStatus = 0;
			byte[] data = new byte[1] { 0 };
			Global.insyde.SetAPPData(4, 80, 1, data);
		}

		public void SetAntiDust_Scheduler(int Resume, int Day, int Hour)
		{
			int data = Day + (Resume << 7) + (Hour << 8);
			Global.insyde.SetWMI(121, 40, (uint)data);
			AntiDust_S_Day = Day;
			AntiDust_S_Resume = Resume;
			AntiDust_S_Hour = Hour;
			byte[] data2 = new byte[5]
			{
				1,
				(byte)(Day + (Resume << 7)),
				(byte)Hour,
				0,
				0
			};
			Global.insyde.SetAPPData(4, 81, 5, data2);
		}

		public void UpdateSystemTime()
		{
			int dayOfWeek = (int)DateTime.Now.DayOfWeek;
			int data = DateTime.Now.Second + (DateTime.Now.Minute << 6) + (DateTime.Now.Hour << 12) + (dayOfWeek << 17);
			Global.insyde.SetWMI(118, 1, (uint)data);
		}

		public void Read_ThermalStatus()
		{
			int num = 0;
			byte[] array = new byte[256];
			byte[] o_buffer = new byte[256];
			array[0] = 1;
			array[1] = 9;
			array[2] = 0;
			array[3] = 0;
			array[4] = 0;
			array[5] = 0;
			array[6] = 192;
			int num2 = Global.insyde.SetWMIPackageEx(4, array, ref o_buffer);
			num = o_buffer[2];
			if (((num >> 4) & 1) == 1)
			{
				LoadStorm = true;
			}
			else
			{
				LoadStorm = false;
			}
		}

		public void Read_AntiDust_Status()
		{
			byte[] array = new byte[256];
			byte[] o_buffer = new byte[256];
			array[0] = 1;
			array[1] = 163;
			array[2] = 0;
			array[3] = 0;
			array[4] = 0;
			array[5] = 0;
			array[6] = 184;
			int num = Global.insyde.SetWMIPackageEx(4, array, ref o_buffer);
			AntiDust_RunStatus = o_buffer[1];
			DebugLog.WriteDbgLog2Outlog("AntiDust_RunStatus=" + AntiDust_RunStatus + " byte0=" + o_buffer[0] + " byte2=" + o_buffer[2] + " byte3=" + o_buffer[3]);
			byte[] data = new byte[1];
			array[0] = (byte)AntiDust_RunStatus;
			Global.insyde.SetAPPData(4, 80, 1, data);
		}
	}
	public class InsydeDriver
	{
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

		public int SetWMI(int command, uint data)
		{
			byte[] array = new byte[4];
			array = BitConverter.GetBytes(data);
			int result = SetDCHU_Data(command, array, 4);
			DebugLog.WriteDbgLog2Outlog("SetWMI CMD=" + command + " Data=" + data);
			return result;
		}

		public int SetWMI(int command, int SubCommand, uint data)
		{
			byte[] array = new byte[4];
			array = BitConverter.GetBytes(data);
			array[3] = Convert.ToByte(SubCommand);
			int result = SetDCHU_Data(command, array, 4);
			DebugLog.WriteDbgLog2Outlog("SetWMI CMD=" + command + " SubCMD=" + SubCommand + " Data=" + data);
			return result;
		}

		public int SetWMIPackage(int command, byte[] buffer)
		{
			int result = SetDCHU_Data(command, buffer, 256);
			DebugLog.WriteDbgLog2Outlog("SetWMI Package CMD=" + command);
			return result;
		}

		public int SetWMIPackageEx(int command, byte[] buffer, ref byte[] o_buffer)
		{
			int num = 0;
			try
			{
				byte[] array = new byte[256];
				num = SetDCHU_DataEx(command, buffer, 256, ref o_buffer[0]);
			}
			catch
			{
				return 0;
			}
			return num;
		}

		public int GetWMI(int command)
		{
			int data = 0;
			GetDCHU_Data_Integer(command, ref data);
			DebugLog.WriteDbgLog2Outlog("GetWMI CMD=" + command + " Data=" + data);
			return data;
		}

		public byte[] GetWMIPackage(int command)
		{
			byte[] array = new byte[256];
			int dCHU_Data_Buffer = GetDCHU_Data_Buffer(command, ref array[0]);
			return array;
		}

		public byte[] GetAPPData(int page, int Index, int length)
		{
			byte[] array = new byte[length];
			int num = ReadAppSettings(page, Index, length, ref array[0]);
			return array;
		}

		public int SetAPPData(int page, int Index, int length, byte[] Data)
		{
			return WriteAppSettings(page, Index, length, ref Data[0]);
		}

		public void Init_WMI()
		{
			int wMI = GetWMI(70);
			byte[] array = new byte[256];
			array = Global.insyde.GetAPPData(7, 0, 256);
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

		private void BIOSSpecialFeature_v0_0(byte[] offset)
		{
			int wMI = GetWMI(16);
			if ((wMI & 1) == 1)
			{
				Global.support_bit.UWP_PowerMode = true;
			}
			if ((wMI & 2) == 2)
			{
				Global.support_bit.UWP_Flexikey = true;
			}
			if ((wMI & 4) == 4)
			{
				Global.support_bit.UWP_FlexiAccess = true;
			}
			if ((wMI & 8) == 8)
			{
				Global.support_bit.UWP_PerkeyKB = true;
			}
			if ((wMI & 0x10) == 16)
			{
				Global.support_bit.UWP_RGBKB = true;
			}
			if ((wMI & 0x20) == 32)
			{
				Global.support_bit.UWP_GPUOC = true;
			}
			if ((wMI & 0x40) == 64)
			{
				Global.support_bit.UWP_CPUOC = true;
			}
			if ((wMI & 0x80) == 128)
			{
				Global.support_bit.UWP_FanSetting = true;
			}
			int wMI2 = GetWMI(122);
			if (((wMI2 >> 15) & 1) == 1)
			{
				Global.support_bit.FanLess = true;
			}
			int wMI3 = GetWMI(96);
			if (((wMI3 >> 7) & 1) == 1)
			{
				Global.support_bit.AntiDust_Fan = true;
			}
			if (((wMI3 >> 10) & 1) == 1)
			{
				Global.support_bit.FanOffset = false;
			}
		}

		private void BIOSSpecialFeature_v1_0(byte[] offset)
		{
			int num = (offset[5] << 24) + (offset[4] << 16) + (offset[3] << 8) + offset[2];
			int num2 = (offset[9] << 24) + (offset[8] << 16) + (offset[7] << 8) + offset[6];
			int num3 = (offset[11] << 8) + offset[10];
			int num4 = (offset[14] << 8) + offset[13];
			if ((num4 & 1) == 1)
			{
				Global.support_bit.UWP_PowerMode = true;
			}
			if ((num4 & 2) == 2)
			{
				Global.support_bit.UWP_Flexikey = true;
			}
			if ((num4 & 4) == 4)
			{
				Global.support_bit.UWP_FlexiAccess = true;
			}
			if ((num4 & 8) == 8)
			{
				Global.support_bit.UWP_PerkeyKB = true;
			}
			if ((num4 & 0x10) == 16)
			{
				Global.support_bit.UWP_RGBKB = true;
			}
			if ((num4 & 0x20) == 32)
			{
				Global.support_bit.UWP_GPUOC = true;
			}
			if ((num4 & 0x40) == 64)
			{
				Global.support_bit.UWP_CPUOC = true;
			}
			if ((num4 & 0x80) == 128)
			{
				Global.support_bit.UWP_FanSetting = true;
			}
			if (((num2 >> 15) & 1) == 1)
			{
				Global.support_bit.FanLess = true;
			}
			if (((num3 >> 7) & 1) == 1)
			{
				Global.support_bit.AntiDust_Fan = true;
			}
			if (((num3 >> 10) & 1) == 1)
			{
				Global.support_bit.FanOffset = false;
			}
			if (((num3 >> 12) & 1) == 1)
			{
				Global.support_bit.DTT = true;
			}
			if (((offset[16] >> 4) & 1) == 1)
			{
				Global.support_bit.TurboFan = true;
			}
		}

		public string GetECVersion()
		{
			byte[] array = new byte[256];
			byte[] o_buffer = new byte[256];
			byte[] array2 = new byte[24];
			string text = "1.";
			array[0] = 1;
			array[1] = 0;
			array[2] = 0;
			array[3] = 0;
			array[4] = 0;
			array[5] = 0;
			array[6] = 222;
			int num = SetWMIPackageEx(4, array, ref o_buffer);
			array[0] = 1;
			array[1] = 1;
			array[2] = 0;
			array[3] = 0;
			array[4] = 0;
			array[5] = 0;
			array[6] = 222;
			num = SetWMIPackageEx(4, array, ref o_buffer);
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
			num = SetWMIPackageEx(4, array, ref o_buffer);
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
			num = SetWMIPackageEx(4, array, ref o_buffer);
			array2[10] = o_buffer[1];
			array2[11] = o_buffer[2];
			array2[12] = o_buffer[3];
			array2[13] = o_buffer[4];
			array2[14] = o_buffer[5];
			text += Encoding.ASCII.GetString(array2);
			string[] array3 = text.Split(new char[1] { '$' });
			return array3[0].Trim(new char[1]);
		}
	}
	public class language
	{
		private string path;

		private StringBuilder outStr = new StringBuilder(255);

		private string Default = "null";

		private int Size = 255;

		private string lang = "en-US";

		[DllImport("kernel32", CharSet = CharSet.Unicode)]
		public static extern int GetPrivateProfileString(string section, string key, string def, StringBuilder retStr, int bufferSize, string filePath);

		[DllImport("kernel32")]
		private static extern long WritePrivateProfileString(string section, string key, string val, string filePath);

		public language()
		{
			path = Path.GetDirectoryName(Process.GetCurrentProcess().MainModule.FileName) + "\\mtlanguage.ini";
		}

		public string Translation(string Text)
		{
			GetPrivateProfileString(lang, Text, Default, outStr, Size, path);
			return outStr.ToString();
		}

		public void Load_language()
		{
			lang = Check_language();
		}

		public string Check_language()
		{
			string text = "";
			byte[] aPPData = Global.insyde.GetAPPData(1, 2, 1);
			if (aPPData[0] == 1)
			{
				return "en-us";
			}
			if (aPPData[0] == 3)
			{
				return "es";
			}
			if (aPPData[0] == 4)
			{
				return "de";
			}
			if (aPPData[0] == 5)
			{
				return "it";
			}
			if (aPPData[0] == 6)
			{
				if (Global.support_bit.CustomerID == 5)
				{
					return "ja-ep";
				}
				return "ja";
			}
			if (aPPData[0] == 7)
			{
				return "ko";
			}
			if (aPPData[0] == 8)
			{
				return "zh-cn";
			}
			if (aPPData[0] == 9)
			{
				return "zh-tw";
			}
			if (aPPData[0] == 10)
			{
				return "fr-fr";
			}
			if (aPPData[0] == 11)
			{
				return "fr-ca";
			}
			if (aPPData[0] == 12)
			{
				return "pt-br";
			}
			if (aPPData[0] == 13)
			{
				return "pt-pt";
			}
			if (aPPData[0] == 14)
			{
				return "tr-tr";
			}
			if (aPPData[0] == 15)
			{
				return "th-th";
			}
			if (aPPData[0] == 16)
			{
				return "vi-vn";
			}
			if (aPPData[0] == 17)
			{
				return "ru";
			}
			if (aPPData[0] == 18)
			{
				return "ja-ep";
			}
			return "en-us";
		}
	}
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
			COPYDATASTRUCT lParam = new COPYDATASTRUCT
			{
				cbData = Global.kled_kb_array.GetUpperBound(0) + 1,
				lpData = DataAddress(Marshal.UnsafeAddrOfPinnedArrayElement(Global.kled_kb_array, 0))
			};
			int hWnd = (int)FindWindow(null, "HkeyTray");
			SendMessageData(hWnd, 74, 3, ref lParam);
		}

		public void SendToHKTray(int cmd)
		{
			byte dwData = (byte)((cmd >> 8) & 0xFF);
			COPYDATASTRUCT lParam = default;
			int hWnd = (int)FindWindow(null, "HkeyTray");
			byte[] array = new byte[5]
			{
				(byte)(cmd & 0xFF),
				0,
				0,
				0,
				0
			};
			lParam.dwData = dwData;
			lParam.cbData = array.GetUpperBound(0) + 1;
			lParam.lpData = DataAddress(Marshal.UnsafeAddrOfPinnedArrayElement(array, 0));
			SendMessageData(hWnd, 74, 2, ref lParam);
		}

		public void SendToHKTray(int cmd, byte arr1)
		{
			byte dwData = (byte)((cmd >> 8) & 0xFF);
			COPYDATASTRUCT lParam = default;
			int hWnd = (int)FindWindow(null, "HkeyTray");
			byte[] array = new byte[5]
			{
				(byte)(cmd & 0xFF),
				arr1,
				0,
				0,
				0
			};
			lParam.dwData = dwData;
			lParam.cbData = array.GetUpperBound(0) + 1;
			lParam.lpData = DataAddress(Marshal.UnsafeAddrOfPinnedArrayElement(array, 0));
			SendMessageData(hWnd, 74, 2, ref lParam);
		}

		public void SendToHKTray(int cmd, byte arr1, byte arr2)
		{
			byte dwData = (byte)((cmd >> 8) & 0xFF);
			COPYDATASTRUCT lParam = default;
			int hWnd = (int)FindWindow(null, "HkeyTray");
			byte[] array = new byte[5]
			{
				(byte)(cmd & 0xFF),
				arr1,
				arr2,
				0,
				0
			};
			lParam.dwData = dwData;
			lParam.cbData = array.GetUpperBound(0) + 1;
			lParam.lpData = DataAddress(Marshal.UnsafeAddrOfPinnedArrayElement(array, 0));
			SendMessageData(hWnd, 74, 2, ref lParam);
		}

		public void SendToHKTray(int cmd, byte arr1, byte arr2, byte arr3)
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
				0
			};
			lParam.dwData = dwData;
			lParam.cbData = array.GetUpperBound(0) + 1;
			lParam.lpData = DataAddress(Marshal.UnsafeAddrOfPinnedArrayElement(array, 0));
			SendMessageData(hWnd, 74, 2, ref lParam);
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
	public class loading : Window, IComponentConnector
	{
		private double _dbRawWidth = 0.0;

		private double _dbRawHeight = 0.0;

		internal Canvas canvas;

		internal Ellipse circle_1;

		internal Ellipse circle_2;

		internal Ellipse circle_3;

		internal Ellipse circle_4;

		internal Ellipse circle_5;

		internal Ellipse circle_6;

		internal Ellipse circle_7;

		internal Ellipse circle_8;

		private bool _contentLoaded;

		public loading()
		{
			InitializeComponent();
			_dbRawWidth = ((FrameworkElement)this).Width;
			_dbRawHeight = ((FrameworkElement)this).Height;
			FitWindowSize();
		}

		private void FitWindowSize()
		{
			double primaryScreenWidth = SystemParameters.PrimaryScreenWidth;
			double primaryScreenHeight = SystemParameters.PrimaryScreenHeight;
			double num = 1920.0 / primaryScreenWidth * 1.2;
			double num2 = 1080.0 / primaryScreenHeight * 1.2;
			((FrameworkElement)this).Width = _dbRawWidth / num;
			((FrameworkElement)this).Height = _dbRawHeight / num2;
			((Window)this).WindowStartupLocation = (WindowStartupLocation)1;
			((UIElement)this).InvalidateVisual();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
		public void InitializeComponent()
		{
			if (!_contentLoaded)
			{
				_contentLoaded = true;
				Uri uri = new Uri("/FanSpeedSetting;component/loading.xaml", UriKind.Relative);
				Application.LoadComponent((object)this, uri);
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
		[EditorBrowsable(EditorBrowsableState.Never)]
		void IComponentConnector.Connect(int connectionId, object target)
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected Obj, but got Unknown
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Expected Obj, but got Unknown
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Expected Obj, but got Unknown
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Expected Obj, but got Unknown
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Expected Obj, but got Unknown
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Expected Obj, but got Unknown
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Expected Obj, but got Unknown
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Expected Obj, but got Unknown
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Expected Obj, but got Unknown
			switch (connectionId)
			{
			case 1:
				canvas = (Canvas)target;
				break;
			case 2:
				circle_1 = (Ellipse)target;
				break;
			case 3:
				circle_2 = (Ellipse)target;
				break;
			case 4:
				circle_3 = (Ellipse)target;
				break;
			case 5:
				circle_4 = (Ellipse)target;
				break;
			case 6:
				circle_5 = (Ellipse)target;
				break;
			case 7:
				circle_6 = (Ellipse)target;
				break;
			case 8:
				circle_7 = (Ellipse)target;
				break;
			case 9:
				circle_8 = (Ellipse)target;
				break;
			default:
				_contentLoaded = true;
				break;
			}
		}
	}
	public class Page_system_monitor : UserControl, IComponentConnector
	{
		private DispatcherTimer SystemMonitor_timer = new DispatcherTimer();

		private int SystemMonitor_Readcount = 0;

		private bool SL_Fan_Init = false;

		private double TurboFan_MaxDuty = 255.0;

		private bool Change_CPUSkinColor = false;

		internal Page_system_monitor userControl;

		internal Grid page_system_monitor;

		internal Rectangle r_layer2;

		internal Grid info_FAN_CPU;

		internal Rectangle system_temperature_layer6_turbofan;

		internal Rectangle system_temperature_layer5;

		internal Rectangle system_temperature_layer6;

		internal Image Image_Page_SystemMonitor_system_gpu_temperature_layer3_png2;

		internal TextBlock T_7;

		internal TextBlock T_8;

		internal TextBlock T_9;

		internal TextBlock T_10;

		internal TextBlock T_11;

		internal TextBlock T_12;

		internal TextBlock T_FanSpeed;

		internal Rectangle CPUFAN_needle_layer3;

		internal Rectangle CPUFAN_needle_layer4;

		internal TextBlock T_unit2;

		internal TextBlock CPUFan_value1;

		internal TextBlock F_RPM_Copy;

		internal TextBlock T_GPUFan_RPM_value_Copy;

		internal Image Image_turbofan;

		internal Viewbox VB_temp;

		internal Viewbox VB_GPU_Temp;

		internal Grid info_temp_fan_gpu;

		internal Rectangle system_temperature_layer1;

		internal Rectangle system_temperature_layer2;

		internal Image Image_Page_SystemMonitor_system_gpu_temperature_layer3_png;

		internal TextBlock T_100;

		internal TextBlock T_80;

		internal TextBlock T_60;

		internal TextBlock T_40;

		internal TextBlock T_20;

		internal TextBlock T_0;

		internal TextBlock T_temp;

		internal Rectangle GPUTemp_needle_layer1;

		internal Rectangle GPUTemp_needle_layer2;

		internal TextBlock T_unit;

		internal TextBlock GPUTemp_value;

		internal TextBlock info_GPU;

		internal RadioButton RBTN_GPU1;

		internal RadioButton RBTN_GPU2;

		internal Viewbox VB_CPU_Temp;

		internal Grid info_temp_fan_cpu;

		internal Rectangle system_temperature_layer3;

		internal Rectangle system_temperature_layer4;

		internal Image Image_Page_SystemMonitor_system_gpu_temperature_layer3_png1;

		internal TextBlock T_1;

		internal TextBlock T_2;

		internal TextBlock T_3;

		internal TextBlock T_4;

		internal TextBlock T_5;

		internal TextBlock T_6;

		internal TextBlock T_cpu_temp_value;

		internal TextBlock T_unit1;

		internal TextBlock T_temp1;

		internal Rectangle CPUTemp_needle_layer1;

		internal Rectangle CPUTemp_needle_layer2;

		internal Grid Setting;

		internal Grid grid_fan_AntiDust;

		internal Rectangle rectangle;

		internal TextBlock T_AntiDustScheduler;

		internal CheckBox CB_Resume;

		internal CheckBox CB_Week;

		internal CheckBox CB_0;

		internal CheckBox CB_1;

		internal CheckBox CB_2;

		internal CheckBox CB_3;

		internal CheckBox CB_4;

		internal CheckBox CB_5;

		internal CheckBox CB_6;

		internal TextBlock T_time;

		internal ComboBox CB_AM;

		internal ComboBox CB_H;

		internal Button BTN_AntiDustNow;

		internal Grid grid_btn_AntiDustSetting;

		internal Button BTN_AntiDustSetting;

		internal Grid Setting_FAN;

		internal Grid Grid_save_reset_fan;

		internal WrapPanel WP_save_reset_fan;

		internal Button BTN_Reset_Fan;

		internal Button BTN_SAVE_Fan;

		internal Image Image_Page_SystemMonitor_CPUGPUSetting_ic_gpu_setting_png_Copy;

		internal TextBlock T_FANSET;

		internal Grid grid_fan_auto;

		internal Rectangle R_slider_fan_auto_offset;

		internal TextBlock T_FanAuto_;

		internal TextBlock T_FanAutoOffset;

		internal TextBlock T_FanAutoMin;

		internal TextBlock T_FanAutoMax;

		internal Slider slider_FAN_AutoOffset;

		internal ComboBox comboBox_FanAutoOffset;

		internal Grid grid_fan_custom;

		internal StackPanel SP_customFan3;

		internal StackPanel SP_FanTable_GPU2;

		internal UserControl_FanTable2 UC_FanTable_GPU2;

		internal StackPanel SP_customFan2;

		internal StackPanel SP_FanTable_GPU1;

		internal UserControl_FanTable2 UC_FanTable_GPU1;

		internal StackPanel SP_customFan1;

		internal StackPanel SP_FanTable_CPU;

		internal UserControl_FanTable2 UC_FanTable_CPU;

		internal RadioButton RB_customFanCPU;

		internal RadioButton RB_customFanGPU1;

		internal RadioButton RB_customFanGPU2;

		internal Viewbox VB_GPUFan;

		internal Grid grid_GPUfan;

		internal UserControl_FAN UC_FAN_GPU;

		internal TextBlock F_speed;

		internal TextBlock F_RPM;

		internal TextBlock F_unit;

		internal TextBlock T_GPUFan_percent_value;

		internal TextBlock T_GPUFan_RPM_value;

		internal Rectangle UI_TurboFan_GPU1;

		internal Rectangle UI_TurboFan_GPU2;

		internal Rectangle UI_TurboFan_GPU1_Copy;

		internal Viewbox VB_CPUFan;

		internal Grid grid_CPUfan;

		internal UserControl_FAN UC_FAN_CPU;

		internal TextBlock F_speed2;

		internal TextBlock F_RPM2;

		internal TextBlock F_unit2;

		internal TextBlock T_CPUFan_percent_value;

		internal TextBlock T_CPUFan_RPM_value;

		internal Rectangle UI_TurboFan_CPU2;

		internal Rectangle UI_TurboFan_CPU1;

		internal StackPanel SP_FANBTN;

		internal StackPanel SP_Auto;

		internal RadioButton RB_FAN_auto;

		internal StackPanel SP_Max;

		internal RadioButton RB_FAN_max;

		internal StackPanel SP_MaxQ;

		internal RadioButton RB_FAN_Maxq;

		internal StackPanel SP_Silent;

		internal RadioButton RB_FAN_Silent;

		internal StackPanel SP_Custom;

		internal RadioButton RB_FAN_custom;

		internal StackPanel SP_Turbo_Fan;

		internal RadioButton RB_FAN_turbo;

		internal UserControl_DialogBox UC_DialogBox;

		private bool _contentLoaded;

		[DllImport("NVGPU_DLL.dll")]
		public static extern int InitGPU_API();

		[DllImport("NVGPU_DLL.dll")]
		public static extern int Get_GPU_Pstate();

		[DllImport("NVGPU_DLL.dll")]
		public static extern int Get_GPU_LF();

		[DllImport("NVGPU_DLL.dll")]
		public static extern int Get_GPU_setF();

		[DllImport("NVGPU_DLL.dll")]
		public static extern int Get_GPU_Volt();

		[DllImport("NVGPU_DLL.dll")]
		public static extern int Get_GPU_Temp();

		[DllImport("NVGPU_DLL.dll")]
		public static extern bool CheckGPU_Thermal();

		[DllImport("NVGPU_DLL.dll")]
		public static extern int Get_GPU_defaultMaxTemp();

		[DllImport("NVGPU_DLL.dll")]
		public static extern int Get_GPU_Graphics_Clock();

		[DllImport("NVGPU_DLL.dll")]
		public static extern int Get_GPU_Memory_Clock();

		[DllImport("NVGPU_DLL.dll")]
		public static extern int Get_GPU_Processor_Clock();

		[DllImport("NVGPU_DLL.dll")]
		public static extern int Set_GPU_OVERCLOCK(bool E_Over, int OC_GPU, int OC_M, int OC_V);

		[DllImport("NVGPU_DLL.dll")]
		public static extern void Get_GPU_Max_Clock();

		[DllImport("NVGPU_DLL.dll")]
		public static extern int Get_GPU_Boost_Clock();

		[DllImport("NVGPU_DLL.dll")]
		public static extern int Get_GPU_Base_Clock();

		[DllImport("NVGPU_DLL.dll")]
		public static extern bool Get_GPU_ALLInfo();

		[DllImport("NVGPU_DLL.dll")]
		public static extern int Get_GPU_Pstate_Freq(int LevelIndex, int modeIndex);

		[DllImport("NVGPU_DLL.dll")]
		public static extern int Get_GPU_Overclock_range();

		[DllImport("NVGPU_DLL.dll")]
		public static extern int Get_GPU_Overclock_Max();

		[DllImport("NVGPU_DLL.dll")]
		public static extern int Get_GPU_Overclock_rangeMax();

		[DllImport("NVGPU_DLL.dll")]
		public static extern int Get_GPU_Overclock_rangeMin();

		[DllImport("NVGPU_DLL.dll")]
		public static extern int Get_Memory_range();

		[DllImport("NVGPU_DLL.dll")]
		public static extern int Get_Memory_range_max();

		[DllImport("NVGPU_DLL.dll")]
		public static extern int Get_Memory_range_min();

		[DllImport("NVGPU_DLL.dll")]
		public static extern int Get_Memory_OC_max();

		[DllImport("NVGPU_DLL.dll")]
		public static extern int Get_GPU_Memory_boost();

		[DllImport("NVGPU_DLL.dll")]
		public static extern int Get_GPU_Memory_base();

		[DllImport("NVGPU_DLL.dll")]
		public static extern int Get_Volt_range();

		[DllImport("NVGPU_DLL.dll")]
		public static extern IntPtr Get_GPU_name();

		[DllImport("NVGPU_DLL.dll")]
		public static extern IntPtr Get_GPU_name2();

		[DllImport("NVGPU_DLL.dll")]
		public static extern void CloseGPU_API();

		[DllImport("NVGPU_DLL.dll")]
		public static extern bool run_ReadOCinfo();

		[DllImport("NVGPU_DLL.dll")]
		public static extern int Set_GPU_Number(int number);

		[DllImport("NVGPU_DLL.dll")]
		public static extern int Get_GPU_TotalNumber();

		[DllImport("NVGPU_DLL.dll")]
		public static extern IntPtr Get_VFPointFile(string file_path);

		[DllImport("NVGPU_DLL.dll")]
		public static extern int Get_NVDeviceID(int number);

		[DllImport("NVGPU_DLL.dll")]
		public static extern int Set_VFOffset(int number, int vfPointIdx, int freqOffsetkHz);

		[DllImport("NVGPU_DLL.dll")]
		public static extern int Set_ManualMode(int number);

		[DllImport("NVGPU_DLL.dll")]
		public static extern int Set_LinearMode(int number);

		[DllImport("NVGPU_DLL.dll")]
		public static extern int Get_GPU_Util();

		[DllImport("NVGPU_DLL.dll")]
		public static extern int Set_CoreOC(int index, int offset);

		[DllImport("NVGPU_DLL.dll")]
		public static extern int Set_MEMOC(int index, int offset);

		[DllImport("NVGPU_DLL.dll")]
		public static extern bool Check_GPU_VRAM_Clock();

		[DllImport("kernel32", CharSet = CharSet.Unicode)]
		public static extern int GetPrivateProfileString(string section, string key, string def, StringBuilder retStr, int bufferSize, string filePath);

		[DllImport("kernel32")]
		private static extern long WritePrivateProfileString(string section, string key, string val, string filePath);

		[DllImport("InsydeDCHU.dll")]
		public static extern int GetDCHU_Data_Integer(int command, ref int data);

		[DllImport("InsydeDCHU.dll")]
		public static extern int SetDCHU_Data(int command, byte[] buffer);

		[DllImport("InsydeDCHU.dll")]
		public static extern int GetDCHU_Data_Buffer(int command, ref byte buffer);

		[DllImport("InsydeDCHU.dll")]
		public static extern int ReadAppSettings(int page, int offset, int length, ref byte buffer);

		[DllImport("InsydeDCHU.dll")]
		public static extern int WriteAppSettings(int page, int offset, int length, ref byte buffer);

		public Page_system_monitor()
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Expected Obj, but got Unknown
			InitializeComponent();
		}

		public void Init_SystemMonitor_UI()
		{
			SystemMonitor_timer.Interval = TimeSpan.FromMilliseconds(1000.0);
			SystemMonitor_timer.Tick += SystemMonitor_timer_Tick;
			UC_DialogBox.CancelEvent += UC_DialogBox_CancelEvent;
			UC_DialogBox.OKEvent += UC_DialogBox_OKEvent;
			GetCustomerID();
			string eCVersion = Global.RW_REG.ECVersion;
			string eCVersion2 = Global.insyde.GetECVersion();
			if (eCVersion != eCVersion2)
			{
				Global.RW_REG.ECVersion = eCVersion2;
				Global.support_bit.ECUpdate = true;
			}
			Init_Fan_Set_UI();
			SL_Fan_Init = true;
			LoadMultiLang();
			LoadGPUSkinColor();
			LoadCPUSkinColor();
			ReadSituationalMode();
			Open_UI();
		}

		public void GetCustomerID()
		{
			byte[] array = new byte[256];
			array = Global.insyde.GetWMIPackage(17);
			Global.support_bit.CustomerID = array[2];
		}

		private void LoadGPUSkinColor()
		{
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Expected Obj, but got Unknown
			try
			{
				byte b = Convert.ToByte(Global.RW_ini.Read_OEM("CustomSkinColor", "GPUSkinColorR"));
				byte b2 = Convert.ToByte(Global.RW_ini.Read_OEM("CustomSkinColor", "GPUSkinColorG"));
				byte b3 = Convert.ToByte(Global.RW_ini.Read_OEM("CustomSkinColor", "GPUSkinColorB"));
				Color val = Color.FromArgb(byte.MaxValue, b, b2, b3);
				Brush foreground = (Brush)new SolidColorBrush(val);
				info_GPU.Foreground = foreground;
			}
			catch
			{
			}
		}

		private void LoadCPUSkinColor()
		{
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Expected Obj, but got Unknown
			try
			{
				byte b = Convert.ToByte(Global.RW_ini.Read_OEM("CustomSkinColor", "CPUSkinColorR"));
				byte b2 = Convert.ToByte(Global.RW_ini.Read_OEM("CustomSkinColor", "CPUSkinColorG"));
				byte b3 = Convert.ToByte(Global.RW_ini.Read_OEM("CustomSkinColor", "CPUSkinColorB"));
				Color val = Color.FromArgb(byte.MaxValue, b, b2, b3);
				Brush val2 = (Brush)new SolidColorBrush(val);
			}
			catch
			{
				Change_CPUSkinColor = true;
			}
		}

		public void LoadMultiLang()
		{
			Global.MultiLang.Load_language();
			T_temp.Text = Global.MultiLang.Translation("_Temperature");
			F_speed.Text = Global.MultiLang.Translation("_FanSpeed");
			T_temp1.Text = Global.MultiLang.Translation("_Temperature");
			F_speed2.Text = Global.MultiLang.Translation("_FanSpeed");
			T_FANSET.Text = Global.MultiLang.Translation("_FanSpeedSetting");
			((ContentControl)RB_FAN_auto).Content = Global.MultiLang.Translation("_AUTOMATIC");
			((ContentControl)RB_FAN_max).Content = Global.MultiLang.Translation("_MAXIMUM");
			((ContentControl)RB_FAN_custom).Content = Global.MultiLang.Translation("_Custom");
			((ContentControl)BTN_Reset_Fan).Content = Global.MultiLang.Translation("_Default");
			((ContentControl)BTN_SAVE_Fan).Content = Global.MultiLang.Translation("_Save");
			((ContentControl)RB_customFanCPU).Content = Global.MultiLang.Translation("_CPUFan");
			((ContentControl)RB_customFanGPU1).Content = Global.MultiLang.Translation("_GPUFan");
			((ContentControl)RB_customFanGPU2).Content = Global.MultiLang.Translation("_GPUFan2");
			T_FanAutoOffset.Text = Global.MultiLang.Translation("_Offset");
			((ContentControl)RB_FAN_Silent).Content = Global.MultiLang.Translation("_Silent");
			((ContentControl)BTN_AntiDustSetting).Content = Global.MultiLang.Translation("_AntiDustSetting");
			((ContentControl)BTN_AntiDustNow).Content = Global.MultiLang.Translation("_AntiDustNow");
			T_AntiDustScheduler.Text = Global.MultiLang.Translation("_AntiDustScheduler");
			((ContentControl)CB_Resume).Content = Global.MultiLang.Translation("_AntiDustResume");
			((ContentControl)CB_Week).Content = Global.MultiLang.Translation("_WeekSpecified");
			((ContentControl)CB_0).Content = Global.MultiLang.Translation("_Sun");
			((ContentControl)CB_1).Content = Global.MultiLang.Translation("_Mon");
			((ContentControl)CB_2).Content = Global.MultiLang.Translation("_Tue");
			((ContentControl)CB_3).Content = Global.MultiLang.Translation("_Wed");
			((ContentControl)CB_4).Content = Global.MultiLang.Translation("_Thu");
			((ContentControl)CB_5).Content = Global.MultiLang.Translation("_Fri");
			((ContentControl)CB_6).Content = Global.MultiLang.Translation("_Sat");
			T_time.Text = Global.MultiLang.Translation("_Time");
			int selectedIndex = ((Selector)CB_AM).SelectedIndex;
			((ItemsControl)CB_AM).Items.Clear();
			((ItemsControl)CB_AM).Items.Add((object)Global.MultiLang.Translation("_AM"));
			((ItemsControl)CB_AM).Items.Add((object)Global.MultiLang.Translation("_PM"));
			((Selector)CB_AM).SelectedIndex = selectedIndex;
			if (Global.fan.AntiDust_S_Hour >= 12)
			{
				((Selector)CB_H).SelectedIndex = Global.fan.AntiDust_S_Hour - 12;
				((Selector)CB_AM).SelectedIndex = 1;
			}
			else
			{
				((Selector)CB_H).SelectedIndex = Global.fan.AntiDust_S_Hour;
				((Selector)CB_AM).SelectedIndex = 0;
			}
		}

		public void Open_UI()
		{
			SystemMonitor_timer.Start();
			((UIElement)page_system_monitor).Visibility = (Visibility)0;
			Global.RW_REG.barkup_VB_CPUFan_H = ((FrameworkElement)VB_CPUFan).Height;
			Global.RW_REG.barkup_VB_CPUFan_W = ((FrameworkElement)VB_CPUFan).Width;
			Global.RW_REG.barkup_VB_CPU_Temp_W = ((FrameworkElement)VB_temp).Width;
			Global.RW_REG.barkup_VB_CPU_Temp_H = ((FrameworkElement)VB_temp).Height;
			if (Global.support_bit.AntiDust_Fan)
			{
				if (Global.fan.AntiDust_RunStatus == 1)
				{
					Show_AntDustSetting_UI();
				}
				else
				{
					((UIElement)grid_fan_AntiDust).Visibility = (Visibility)1;
				}
			}
			else
			{
				((UIElement)grid_fan_AntiDust).Visibility = (Visibility)1;
			}
		}

		public void Close_UI()
		{
			SystemMonitor_timer.Stop();
			((UIElement)page_system_monitor).Visibility = (Visibility)1;
			UC_FAN_GPU.Value = 0;
			UC_FAN_CPU.Value = 0;
			GC.Collect();
			GC.WaitForPendingFinalizers();
		}

		public void UpdateUI_ModeV2()
		{
		}

		private void RBTN_GPU_Checked(object sender, RoutedEventArgs e)
		{
		}

		private void RBTN_FAN_Checked(object sender, RoutedEventArgs e)
		{
		}

		private void RBTN_MEM_Checked(object sender, RoutedEventArgs e)
		{
		}

		private void RBTN_CPU_Checked(object sender, RoutedEventArgs e)
		{
		}

		private void SystemMonitor_timer_Tick(object sender, EventArgs e)
		{
			((DispatcherObject)this).Dispatcher.BeginInvoke((Delegate)(Action)(() =>
			{
				if (SystemMonitor_Readcount != 0 && SystemMonitor_Readcount == 1)
				{
					Thread thread = new Thread(Thread_Read_FanSpeed);
					thread.Start();
					Read_FAN_Data();
				}
			}), Array.Empty<object>());
			if (SystemMonitor_Readcount == 1)
			{
				SystemMonitor_Readcount = 0;
			}
			else
			{
				SystemMonitor_Readcount++;
			}
			GC.Collect();
			GC.WaitForPendingFinalizers();
		}

		private void XTU_timer_Tick(object sender, EventArgs e)
		{
		}

		private void Read_FAN_Data()
		{
			((DispatcherObject)this).Dispatcher.BeginInvoke((Delegate)(Action)(() =>
			{
				//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
				//IL_00b3: Invalid comparison between Unknown and I4
				UpdateUI_GPUFan();
				UpdateUI_CPUFan();
				UpdateUI_CPUTemp(Global.fan.Fan_CPU.remote);
				if (((ToggleButton)RBTN_GPU1).IsChecked == true)
				{
					UpdateUI_GPUTemp(Global.fan.Fan_GPU1.remote);
				}
				else if (((ToggleButton)RBTN_GPU2).IsChecked == true)
				{
					UpdateUI_GPUTemp(Global.fan.Fan_GPU2.remote);
				}
				if (Global.support_bit.AntiDust_Fan && (int)((UIElement)grid_fan_AntiDust).Visibility == 0)
				{
					if (Global.fan.AntiDust_RunStatus == 1)
					{
						UpdatUI_AntiDust_Runing();
					}
					else
					{
						int num = Convert.ToInt16(T_CPUFan_percent_value.Text);
						int num2 = Convert.ToInt16(T_GPUFan_percent_value.Text);
						if (num > 50 || num2 > 50)
						{
							UpdatUI_AntiDust_Lock();
						}
						else
						{
							UpdatUI_AntiDust_Done();
						}
					}
				}
			}), Array.Empty<object>());
		}

		private void Thread_Read_FanSpeed()
		{
			Global.fan.Read_FanSpeed();
		}

		private void UpdateUI_GPUFan()
		{
			//IL_020b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0210: Unknown result type (might be due to invalid IL or missing references)
			//IL_0212: Unknown result type (might be due to invalid IL or missing references)
			//IL_0214: Unknown result type (might be due to invalid IL or missing references)
			//IL_021b: Expected Obj, but got Unknown
			//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01da: Unknown result type (might be due to invalid IL or missing references)
			//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_01de: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e5: Expected Obj, but got Unknown
			double num = 0.0;
			if (((ToggleButton)RBTN_GPU1).IsChecked == true)
			{
				num = Global.fan.Fan_GPU1.rpm;
			}
			else if (((ToggleButton)RBTN_GPU2).IsChecked == true)
			{
				num = Global.fan.Fan_GPU2.rpm;
			}
			if (num != 0.0)
			{
				num = 60.0 / (5.565217391304348E-05 * num);
				num *= 2.0;
				num = Math.Round(num, 0);
				num = Math.Round(num, 0);
			}
			T_GPUFan_RPM_value.Text = num.ToString();
			int num2 = 0;
			if (((ToggleButton)RBTN_GPU1).IsChecked == true)
			{
				num2 = (int)Math.Round((double)(int)Global.fan.Fan_GPU1.duty / 255.0 * 100.0, 0);
			}
			else if (((ToggleButton)RBTN_GPU2).IsChecked == true)
			{
				num2 = (int)Math.Round((double)(int)Global.fan.Fan_GPU2.duty / 255.0 * 100.0, 0);
			}
			T_GPUFan_percent_value.Text = num2.ToString();
			if (num2 > 10000)
			{
				T_GPUFan_percent_value.Text = "Turbo";
				((UIElement)F_unit).Visibility = (Visibility)1;
				Color val = Color.FromArgb(byte.MaxValue, byte.MaxValue, byte.MaxValue, (byte)0);
				Brush foreground = (Brush)new SolidColorBrush(val);
				T_GPUFan_percent_value.Foreground = foreground;
			}
			else
			{
				Color val2 = Color.FromArgb(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue);
				Brush foreground2 = (Brush)new SolidColorBrush(val2);
				T_GPUFan_percent_value.Foreground = foreground2;
				((UIElement)F_unit).Visibility = (Visibility)0;
			}
			UC_FAN_GPU.Value = num2 / 2;
		}

		private void UpdateUI_CPUFan()
		{
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			//IL_0115: Unknown result type (might be due to invalid IL or missing references)
			//IL_0117: Unknown result type (might be due to invalid IL or missing references)
			//IL_011e: Expected Obj, but got Unknown
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Expected Obj, but got Unknown
			double num = Global.fan.Fan_CPU.rpm;
			if (num != 0.0)
			{
				num = 60.0 / (5.565217391304348E-05 * num);
				num *= 2.0;
				num = Math.Round(num, 0);
			}
			T_CPUFan_RPM_value.Text = num.ToString();
			int num2 = (int)Math.Round((double)(int)Global.fan.Fan_CPU.duty / TurboFan_MaxDuty * 100.0, 0);
			T_CPUFan_percent_value.Text = num2.ToString();
			if (num2 > 100)
			{
				T_CPUFan_percent_value.Text = "Turbo";
				Color val = Color.FromArgb(byte.MaxValue, byte.MaxValue, byte.MaxValue, (byte)0);
				Brush foreground = (Brush)new SolidColorBrush(val);
				T_CPUFan_percent_value.Foreground = foreground;
				((UIElement)F_unit2).Visibility = (Visibility)1;
			}
			else
			{
				Color val2 = Color.FromArgb(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue);
				Brush foreground2 = (Brush)new SolidColorBrush(val2);
				T_CPUFan_percent_value.Foreground = foreground2;
				((UIElement)F_unit2).Visibility = (Visibility)0;
			}
			UC_FAN_CPU.Value = num2 / 2;
			UpdateUI_CPUFan(num2);
		}

		private void UpdateUI_CPUTemp(int CPU_Temp_new)
		{
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Expected Obj, but got Unknown
			double num = (double)CPU_Temp_new * 1.8 + 225.0;
			RotateTransform renderTransform = new RotateTransform(num);
			((UIElement)CPUTemp_needle_layer1).RenderTransform = (Transform)(object)renderTransform;
			((UIElement)CPUTemp_needle_layer2).RenderTransform = (Transform)(object)renderTransform;
			T_cpu_temp_value.Text = CPU_Temp_new.ToString();
		}

		private void UpdateUI_GPUTemp(int GPU_Temp_new)
		{
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Expected Obj, but got Unknown
			if (!(GPUTemp_value.Text == GPU_Temp_new.ToString()))
			{
				if (GPU_Temp_new == 20)
				{
					GPU_Temp_new = 0;
					GPUTemp_value.Text = "OFF";
				}
				else
				{
					GPUTemp_value.Text = GPU_Temp_new.ToString();
				}
				double num = (double)GPU_Temp_new * 1.8 + 225.0;
				RotateTransform renderTransform = new RotateTransform(num);
				((UIElement)GPUTemp_needle_layer1).RenderTransform = (Transform)(object)renderTransform;
				((UIElement)GPUTemp_needle_layer2).RenderTransform = (Transform)(object)renderTransform;
			}
		}

		private void UpdateUI_CPUFan(int percent)
		{
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Expected Obj, but got Unknown
			if (!(GPUTemp_value.Text == percent.ToString()))
			{
				bool flag = percent == 20;
				if (percent > 100)
				{
					percent = 110;
				}
				double num = (double)percent * 1.8 + 225.0;
				RotateTransform renderTransform = new RotateTransform(num);
				((UIElement)CPUFAN_needle_layer3).RenderTransform = (Transform)(object)renderTransform;
				((UIElement)CPUFAN_needle_layer4).RenderTransform = (Transform)(object)renderTransform;
				if (percent > 100)
				{
					CPUFan_value1.Text = "Turbo";
					((UIElement)T_unit2).Visibility = (Visibility)1;
				}
				else
				{
					CPUFan_value1.Text = percent.ToString();
					((UIElement)T_unit2).Visibility = (Visibility)0;
				}
			}
		}

		public void Init_Fan_Set_UI()
		{
			Global.fan.Read_FanInfo();
			if (Global.support_bit.ACPIBridge_Load_Default || Global.RW_REG.First_run == 0 || Global.support_bit.ECUpdate)
			{
				DebugLog.WriteDbgLog2Outlog("First_run");
				Global.fan.WMI13_LoadDefault();
				Global.fan.Read_WMI13();
				if (Global.fan.SupportCustomFan)
				{
					Global.fan.Write_WMI14();
				}
				Global.fan.SetFanMode(0);
				Global.fan.SetFanOffset(0);
				Global.RW_REG.First_run = 1;
			}
			if (Global.fan.FanMode == 1)
			{
				((ToggleButton)RB_FAN_max).IsChecked = true;
			}
			else if (Global.fan.FanMode == 5)
			{
				((ToggleButton)RB_FAN_Maxq).IsChecked = true;
			}
			else if (Global.fan.FanMode == 6)
			{
				((ToggleButton)RB_FAN_custom).IsChecked = true;
			}
			else if (Global.fan.FanMode == 7)
			{
				((ToggleButton)RB_FAN_turbo).IsChecked = true;
			}
			else
			{
				((ToggleButton)RB_FAN_auto).IsChecked = true;
			}
			if (!Global.support_bit.FanOffset)
			{
				((UIElement)grid_fan_auto).Visibility = (Visibility)1;
				if (Global.fan.FanOffset != 0)
				{
					Global.fan.FanOffset = 0;
					Global.fan.SetFanOffset(0);
				}
			}
			int num = 100;
			List<decimal> list = new List<decimal>();
			for (int i = 0; i <= num; i++)
			{
				list.Add(i);
			}
			((RangeBase)slider_FAN_AutoOffset).Maximum = list.Count - 1;
			T_FanAutoMin.Text = list[0].ToString();
			T_FanAutoMax.Text = list[list.Count - 1].ToString();
			((ItemsControl)comboBox_FanAutoOffset).ItemsSource = list;
			comboBox_FanAutoOffset.Text = Global.fan.FanOffset.ToString();
			if (!Global.support_bit.MaxQ)
			{
				((Panel)SP_FANBTN).Children.Remove((UIElement)(object)SP_MaxQ);
			}
			if (!Global.support_bit.FanLess)
			{
				((Panel)SP_FANBTN).Children.Remove((UIElement)(object)SP_Silent);
			}
			if (Global.support_bit.TurboFan)
			{
				GetTurboFanOffMaxDuty();
			}
			((Panel)SP_FANBTN).Children.Remove((UIElement)(object)SP_Turbo_Fan);
			((ToggleButton)RBTN_GPU1).IsChecked = true;
			((ToggleButton)RBTN_GPU2).IsChecked = false;
			if (Global.fan.FanCount == 2)
			{
				((UIElement)RBTN_GPU1).Visibility = (Visibility)1;
				((UIElement)RBTN_GPU2).Visibility = (Visibility)1;
				if (Global.fan.SupportCustomFan)
				{
					UC_FanTable_CPU.Init(Global.fan.Fan_CPU);
					UC_FanTable_GPU1.Init(Global.fan.Fan_GPU1);
					((UIElement)UC_FanTable_GPU2).Visibility = (Visibility)1;
					((UIElement)RB_customFanGPU2).Visibility = (Visibility)1;
					UC_FanTable_CPU.FocusFanTableEvent += UC_FanTable_CPU_FocusFanTableEvent;
					UC_FanTable_GPU1.FocusFanTableEvent += UC_FanTable_GPU1_FocusFanTableEvent;
				}
				else
				{
					((Panel)SP_FANBTN).Children.Remove((UIElement)(object)SP_Custom);
				}
			}
			else if (Global.fan.FanCount == 3)
			{
				((UIElement)RBTN_GPU1).Visibility = (Visibility)0;
				((UIElement)RBTN_GPU2).Visibility = (Visibility)0;
				if (Global.fan.SupportCustomFan)
				{
					UC_FanTable_CPU.Init(Global.fan.Fan_CPU);
					UC_FanTable_GPU1.Init(Global.fan.Fan_GPU1);
					UC_FanTable_GPU2.Init(Global.fan.Fan_GPU2);
					UC_FanTable_GPU1.FocusFanTableEvent += UC_FanTable_GPU1_FocusFanTableEvent;
					UC_FanTable_GPU2.FocusFanTableEvent += UC_FanTable_GPU2_FocusFanTableEvent;
				}
				else
				{
					((Panel)SP_FANBTN).Children.Remove((UIElement)(object)SP_Custom);
				}
			}
			else
			{
				((UIElement)RBTN_GPU1).Visibility = (Visibility)1;
				((UIElement)RBTN_GPU2).Visibility = (Visibility)1;
				((Panel)SP_FANBTN).Children.Remove((UIElement)(object)SP_Custom);
				((UIElement)info_FAN_CPU).Visibility = (Visibility)0;
				((UIElement)grid_GPUfan).Visibility = (Visibility)1;
				((UIElement)grid_CPUfan).Visibility = (Visibility)1;
				((UIElement)info_temp_fan_gpu).Visibility = (Visibility)1;
			}
			if (Global.support_bit.AntiDust_Fan)
			{
				if (Global.fan.AntiDust_S_Resume == 1)
				{
					((ToggleButton)CB_Resume).IsChecked = true;
				}
				else
				{
					((ToggleButton)CB_Resume).IsChecked = false;
				}
				if (Global.fan.AntiDust_S_Day == 0)
				{
					((ToggleButton)CB_Week).IsChecked = false;
				}
				else
				{
					if ((Global.fan.AntiDust_S_Day & 1) == 1)
					{
						((ToggleButton)CB_0).IsChecked = true;
					}
					else
					{
						((ToggleButton)CB_0).IsChecked = false;
					}
					if ((Global.fan.AntiDust_S_Day & 2) == 2)
					{
						((ToggleButton)CB_1).IsChecked = true;
					}
					else
					{
						((ToggleButton)CB_1).IsChecked = false;
					}
					if ((Global.fan.AntiDust_S_Day & 4) == 4)
					{
						((ToggleButton)CB_2).IsChecked = true;
					}
					else
					{
						((ToggleButton)CB_2).IsChecked = false;
					}
					if ((Global.fan.AntiDust_S_Day & 8) == 8)
					{
						((ToggleButton)CB_3).IsChecked = true;
					}
					else
					{
						((ToggleButton)CB_3).IsChecked = false;
					}
					if ((Global.fan.AntiDust_S_Day & 0x10) == 16)
					{
						((ToggleButton)CB_4).IsChecked = true;
					}
					else
					{
						((ToggleButton)CB_4).IsChecked = false;
					}
					if ((Global.fan.AntiDust_S_Day & 0x20) == 32)
					{
						((ToggleButton)CB_5).IsChecked = true;
					}
					else
					{
						((ToggleButton)CB_5).IsChecked = false;
					}
					if ((Global.fan.AntiDust_S_Day & 0x40) == 64)
					{
						((ToggleButton)CB_6).IsChecked = true;
					}
					else
					{
						((ToggleButton)CB_6).IsChecked = false;
					}
				}
				if (Global.fan.AntiDust_S_Hour >= 12)
				{
					((Selector)CB_H).SelectedIndex = Global.fan.AntiDust_S_Hour - 12;
					((Selector)CB_AM).SelectedIndex = 1;
				}
				else
				{
					((Selector)CB_H).SelectedIndex = Global.fan.AntiDust_S_Hour;
					((Selector)CB_AM).SelectedIndex = 0;
				}
			}
			else
			{
				((UIElement)grid_btn_AntiDustSetting).Visibility = (Visibility)1;
			}
		}

		public void ReadSituationalMode()
		{
			byte[] aPPData = Global.insyde.GetAPPData(1, 1, 1);
			Global.fan.CurrentSituationalMode = aPPData[0];
			((UIElement)RB_FAN_auto).IsEnabled = true;
			((UIElement)RB_FAN_max).IsEnabled = true;
			((UIElement)RB_FAN_custom).IsEnabled = true;
			if (aPPData[0] == 0)
			{
				((ContentControl)RB_FAN_auto).Content = Global.MultiLang.Translation("_Silent");
				((UIElement)RB_FAN_turbo).Visibility = (Visibility)1;
				byte[] aPPData2 = Global.insyde.GetAPPData(4, 5, 1);
				Global.fan.FanMode = aPPData2[0];
				if (Global.fan.FanMode == 1)
				{
					((ToggleButton)RB_FAN_max).IsChecked = true;
				}
				else if (Global.fan.FanMode == 5)
				{
					((ToggleButton)RB_FAN_Maxq).IsChecked = true;
				}
				else if (Global.fan.FanMode == 6)
				{
					((ToggleButton)RB_FAN_custom).IsChecked = true;
				}
				else
				{
					((ToggleButton)RB_FAN_auto).IsChecked = true;
				}
				((UIElement)system_temperature_layer6_turbofan).Visibility = (Visibility)1;
				((UIElement)Image_turbofan).Visibility = (Visibility)1;
			}
			else if (aPPData[0] == 2)
			{
				((ContentControl)RB_FAN_auto).Content = Global.MultiLang.Translation("_AUTOMATIC");
				if (Global.support_bit.TurboFan)
				{
					byte[] aPPData3 = Global.insyde.GetAPPData(4, 8, 1);
					if (aPPData3[0] == 1)
					{
						((UIElement)system_temperature_layer6_turbofan).Visibility = (Visibility)0;
						((UIElement)Image_turbofan).Visibility = (Visibility)0;
					}
					else
					{
						((UIElement)system_temperature_layer6_turbofan).Visibility = (Visibility)1;
						((UIElement)Image_turbofan).Visibility = (Visibility)1;
					}
				}
				((UIElement)RB_FAN_turbo).Visibility = (Visibility)1;
				byte[] aPPData4 = Global.insyde.GetAPPData(4, 5, 1);
				Global.fan.FanMode = aPPData4[0];
				if (Global.fan.FanMode == 1)
				{
					((ToggleButton)RB_FAN_max).IsChecked = true;
				}
				else if (Global.fan.FanMode == 5)
				{
					((ToggleButton)RB_FAN_Maxq).IsChecked = true;
				}
				else if (Global.fan.FanMode == 6)
				{
					((ToggleButton)RB_FAN_custom).IsChecked = true;
				}
				else
				{
					((ToggleButton)RB_FAN_auto).IsChecked = true;
				}
			}
			else
			{
				((ContentControl)RB_FAN_auto).Content = Global.MultiLang.Translation("_AUTOMATIC");
				((UIElement)RB_FAN_turbo).Visibility = (Visibility)1;
				byte[] aPPData5 = Global.insyde.GetAPPData(4, 5, 1);
				Global.fan.FanMode = aPPData5[0];
				if (Global.fan.FanMode == 1)
				{
					((ToggleButton)RB_FAN_max).IsChecked = true;
				}
				else if (Global.fan.FanMode == 5)
				{
					((ToggleButton)RB_FAN_Maxq).IsChecked = true;
				}
				else if (Global.fan.FanMode == 6)
				{
					((ToggleButton)RB_FAN_custom).IsChecked = true;
				}
				else
				{
					((ToggleButton)RB_FAN_auto).IsChecked = true;
				}
				((UIElement)system_temperature_layer6_turbofan).Visibility = (Visibility)1;
				((UIElement)Image_turbofan).Visibility = (Visibility)1;
			}
		}

		private void comboBox_FanAutoOffset_SelectionChanged(object sender, SelectionChangedEventArgs e)
		{
			try
			{
				((RangeBase)slider_FAN_AutoOffset).Value = ((Selector)comboBox_FanAutoOffset).SelectedIndex;
			}
			catch
			{
			}
		}

		private void slider_FAN_AutoOffset_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
		{
			((Selector)comboBox_FanAutoOffset).SelectedIndex = (int)((RangeBase)slider_FAN_AutoOffset).Value;
			if (SL_Fan_Init)
			{
				byte fanOffset = Convert.ToByte(((Selector)comboBox_FanAutoOffset).SelectedValue);
				Global.fan.SetFanOffset(fanOffset);
			}
		}

		private void RB_FAN_auto_Checked(object sender, RoutedEventArgs e)
		{
			((UIElement)grid_fan_custom).Visibility = (Visibility)1;
			if (SL_Fan_Init && Global.support_bit.FanOffset)
			{
				((UIElement)grid_fan_auto).Visibility = (Visibility)0;
			}
			((UIElement)Grid_save_reset_fan).Visibility = (Visibility)1;
			((UIElement)UI_TurboFan_CPU1).Visibility = (Visibility)1;
			((UIElement)UI_TurboFan_CPU2).Visibility = (Visibility)1;
			((UIElement)UI_TurboFan_GPU1).Visibility = (Visibility)1;
			((UIElement)UI_TurboFan_GPU2).Visibility = (Visibility)1;
		}

		private void RB_FAN_auto_Click(object sender, RoutedEventArgs e)
		{
			if (((ToggleButton)RB_FAN_auto).IsChecked == true)
			{
				Global.fan.SetFanMode(0);
			}
		}

		private void RB_FAN_max_Checked(object sender, RoutedEventArgs e)
		{
			((UIElement)grid_fan_custom).Visibility = (Visibility)1;
			((UIElement)grid_fan_auto).Visibility = (Visibility)1;
			((UIElement)Grid_save_reset_fan).Visibility = (Visibility)1;
			((UIElement)UI_TurboFan_CPU1).Visibility = (Visibility)1;
			((UIElement)UI_TurboFan_CPU2).Visibility = (Visibility)1;
			((UIElement)UI_TurboFan_GPU1).Visibility = (Visibility)1;
			((UIElement)UI_TurboFan_GPU2).Visibility = (Visibility)1;
		}

		private void RB_FAN_max_Click(object sender, RoutedEventArgs e)
		{
			if (((ToggleButton)RB_FAN_max).IsChecked == true)
			{
				Global.fan.SetFanMode(1);
			}
		}

		private void RB_FAN_Maxq_Checked(object sender, RoutedEventArgs e)
		{
			((UIElement)grid_fan_custom).Visibility = (Visibility)1;
			((UIElement)grid_fan_auto).Visibility = (Visibility)1;
			((UIElement)Grid_save_reset_fan).Visibility = (Visibility)1;
		}

		private void RB_FAN_Maxq_Click(object sender, RoutedEventArgs e)
		{
			if (((ToggleButton)RB_FAN_Maxq).IsChecked == true)
			{
				Global.fan.SetFanMode(5);
			}
		}

		private void RB_FAN_Silent_Checked(object sender, RoutedEventArgs e)
		{
			((UIElement)grid_fan_custom).Visibility = (Visibility)1;
			((UIElement)grid_fan_auto).Visibility = (Visibility)1;
			((UIElement)Grid_save_reset_fan).Visibility = (Visibility)1;
		}

		private void RB_FAN_Silent_Click(object sender, RoutedEventArgs e)
		{
			if (((ToggleButton)RB_FAN_Silent).IsChecked == true)
			{
				Global.fan.SetFanMode(3);
			}
		}

		private void RB_FAN_turbo_Checked(object sender, RoutedEventArgs e)
		{
			((UIElement)grid_fan_custom).Visibility = (Visibility)1;
			((UIElement)grid_fan_auto).Visibility = (Visibility)1;
			((UIElement)Grid_save_reset_fan).Visibility = (Visibility)1;
			((UIElement)UI_TurboFan_CPU1).Visibility = (Visibility)0;
			((UIElement)UI_TurboFan_CPU2).Visibility = (Visibility)0;
			((UIElement)UI_TurboFan_GPU1).Visibility = (Visibility)0;
			((UIElement)UI_TurboFan_GPU2).Visibility = (Visibility)0;
		}

		private void RB_FAN_turbo_Click(object sender, RoutedEventArgs e)
		{
			if (((ToggleButton)RB_FAN_turbo).IsChecked == true)
			{
				Global.fan.SetFanMode(7);
			}
		}

		private void RB_FAN_custom_Checked(object sender, RoutedEventArgs e)
		{
			((UIElement)grid_fan_custom).Visibility = (Visibility)0;
			((UIElement)grid_fan_auto).Visibility = (Visibility)1;
			((UIElement)Grid_save_reset_fan).Visibility = (Visibility)0;
			((UIElement)UI_TurboFan_CPU1).Visibility = (Visibility)1;
			((UIElement)UI_TurboFan_CPU2).Visibility = (Visibility)1;
			((UIElement)UI_TurboFan_GPU1).Visibility = (Visibility)1;
			((UIElement)UI_TurboFan_GPU2).Visibility = (Visibility)1;
		}

		private void RB_FAN_custom_Click(object sender, RoutedEventArgs e)
		{
			if (((ToggleButton)RB_FAN_custom).IsChecked == true)
			{
				Global.fan.SetFanMode(6);
			}
		}

		private void BTN_SAVE_Fan_Click(object sender, RoutedEventArgs e)
		{
			((UIElement)SP_customFan1).IsEnabled = false;
			UC_FanTable_CPU.Save_FanTable(1);
			UC_FanTable_GPU1.Save_FanTable(2);
			UC_FanTable_GPU2.Save_FanTable(3);
			Global.fan.Write_WMI14();
			((UIElement)BTN_SAVE_Fan).IsEnabled = false;
			((UIElement)SP_customFan1).IsEnabled = true;
		}

		private void BTN_Reset_Fan_Click(object sender, RoutedEventArgs e)
		{
			switch (Global.fan.FanCount)
			{
			case 1:
				UC_FanTable_CPU.Set_defult_FanTable(1);
				UC_FanTable_CPU.change_select_T(0);
				break;
			case 2:
				UC_FanTable_CPU.Set_defult_FanTable(1);
				UC_FanTable_GPU1.Set_defult_FanTable(2);
				UC_FanTable_CPU.change_select_T(0);
				UC_FanTable_GPU1.change_select_T(0);
				break;
			default:
				UC_FanTable_CPU.Set_defult_FanTable(1);
				UC_FanTable_GPU1.Set_defult_FanTable(2);
				UC_FanTable_GPU2.Set_defult_FanTable(3);
				UC_FanTable_CPU.change_select_T(0);
				UC_FanTable_GPU1.change_select_T(0);
				UC_FanTable_GPU2.change_select_T(0);
				break;
			}
			Global.fan.Write_WMI14();
			((UIElement)BTN_SAVE_Fan).IsEnabled = false;
		}

		private void UC_FanTable_MouseMove(object sender, MouseEventArgs e)
		{
			object tag = ((FrameworkElement)UC_FanTable_CPU).Tag;
			object tag2 = ((FrameworkElement)UC_FanTable_GPU1).Tag;
			object tag3 = ((FrameworkElement)UC_FanTable_GPU2).Tag;
			if (tag.ToString() == "1" || tag2.ToString() == "1" || tag3.ToString() == "1")
			{
				((UIElement)BTN_SAVE_Fan).IsEnabled = true;
			}
		}

		private void RB_customFanCPU_Checked(object sender, RoutedEventArgs e)
		{
			((Panel)SP_customFan1).Children.RemoveAt(0);
			((Panel)SP_customFan2).Children.RemoveAt(0);
			((Panel)SP_customFan3).Children.RemoveAt(0);
			((Panel)SP_customFan1).Children.Add((UIElement)(object)SP_FanTable_CPU);
			((Panel)SP_customFan2).Children.Add((UIElement)(object)SP_FanTable_GPU1);
			((Panel)SP_customFan3).Children.Add((UIElement)(object)SP_FanTable_GPU2);
			UC_FanTable_GPU1.change_select_T(0);
		}

		private void RB_customFanGPU1_Checked(object sender, RoutedEventArgs e)
		{
			((Panel)SP_customFan1).Children.RemoveAt(0);
			((Panel)SP_customFan2).Children.RemoveAt(0);
			((Panel)SP_customFan3).Children.RemoveAt(0);
			((Panel)SP_customFan1).Children.Add((UIElement)(object)SP_FanTable_GPU1);
			((Panel)SP_customFan2).Children.Add((UIElement)(object)SP_FanTable_CPU);
			((Panel)SP_customFan3).Children.Add((UIElement)(object)SP_FanTable_GPU2);
			UC_FanTable_CPU.change_select_T(0);
			UC_FanTable_GPU2.change_select_T(0);
		}

		private void RB_customFanGPU2_Checked(object sender, RoutedEventArgs e)
		{
			((Panel)SP_customFan1).Children.RemoveAt(0);
			((Panel)SP_customFan2).Children.RemoveAt(0);
			((Panel)SP_customFan3).Children.RemoveAt(0);
			((Panel)SP_customFan1).Children.Add((UIElement)(object)SP_FanTable_GPU2);
			((Panel)SP_customFan2).Children.Add((UIElement)(object)SP_FanTable_GPU1);
			((Panel)SP_customFan3).Children.Add((UIElement)(object)SP_FanTable_CPU);
			UC_FanTable_CPU.change_select_T(0);
			UC_FanTable_GPU1.change_select_T(0);
		}

		private void UC_FanTable_CPU_FocusFanTableEvent()
		{
			if (((ToggleButton)RB_customFanCPU).IsChecked != true)
			{
				((Panel)SP_customFan1).Children.RemoveAt(0);
				((Panel)SP_customFan2).Children.RemoveAt(0);
				((Panel)SP_customFan3).Children.RemoveAt(0);
				((Panel)SP_customFan1).Children.Add((UIElement)(object)SP_FanTable_CPU);
				((Panel)SP_customFan2).Children.Add((UIElement)(object)SP_FanTable_GPU1);
				((Panel)SP_customFan3).Children.Add((UIElement)(object)SP_FanTable_GPU2);
				UC_FanTable_GPU1.change_select_T(0);
				((ToggleButton)RB_customFanCPU).IsChecked = true;
			}
		}

		private void UC_FanTable_GPU1_FocusFanTableEvent()
		{
			if (((ToggleButton)RB_customFanGPU1).IsChecked != true)
			{
				((Panel)SP_customFan1).Children.RemoveAt(0);
				((Panel)SP_customFan2).Children.RemoveAt(0);
				((Panel)SP_customFan3).Children.RemoveAt(0);
				((Panel)SP_customFan1).Children.Add((UIElement)(object)SP_FanTable_GPU1);
				((Panel)SP_customFan2).Children.Add((UIElement)(object)SP_FanTable_CPU);
				((Panel)SP_customFan3).Children.Add((UIElement)(object)SP_FanTable_GPU2);
				UC_FanTable_CPU.change_select_T(0);
				UC_FanTable_GPU2.change_select_T(0);
				((ToggleButton)RB_customFanGPU1).IsChecked = true;
			}
		}

		private void UC_FanTable_GPU2_FocusFanTableEvent()
		{
			((Panel)SP_customFan1).Children.RemoveAt(0);
			((Panel)SP_customFan2).Children.RemoveAt(0);
			((Panel)SP_customFan3).Children.RemoveAt(0);
			((Panel)SP_customFan1).Children.Add((UIElement)(object)SP_FanTable_GPU2);
			((Panel)SP_customFan2).Children.Add((UIElement)(object)SP_FanTable_GPU1);
			((Panel)SP_customFan3).Children.Add((UIElement)(object)SP_FanTable_CPU);
			UC_FanTable_CPU.change_select_T(0);
			UC_FanTable_GPU1.change_select_T(0);
			((ToggleButton)RB_customFanGPU2).IsChecked = true;
		}

		private void UC_DialogBox_OKEvent()
		{
			((DispatcherObject)this).Dispatcher.BeginInvoke((Delegate)(Action)(() =>
			{
			}), Array.Empty<object>());
		}

		private void UC_DialogBox_CancelEvent()
		{
		}

		private void RBTN_GPU1_Checked(object sender, RoutedEventArgs e)
		{
		}

		private void RBTN_GPU2_Checked(object sender, RoutedEventArgs e)
		{
		}

		private void BTN_AntiDustSetting_Click(object sender, RoutedEventArgs e)
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_000d: Invalid comparison between Unknown and I4
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Expected Obj, but got Unknown
			if ((int)((UIElement)grid_fan_AntiDust).Visibility == 0)
			{
				((UIElement)grid_fan_AntiDust).Visibility = (Visibility)1;
				((UIElement)Setting_FAN).Visibility = (Visibility)0;
				((UIElement)SP_FANBTN).Visibility = (Visibility)0;
				Color val = Color.FromArgb(byte.MaxValue, (byte)39, (byte)39, (byte)39);
				Brush background = (Brush)new SolidColorBrush(val);
				((Control)BTN_AntiDustSetting).Background = background;
				((FrameworkElement)VB_CPUFan).Height = Global.RW_REG.barkup_VB_CPUFan_H;
				((FrameworkElement)VB_CPUFan).Width = Global.RW_REG.barkup_VB_CPUFan_W;
				((FrameworkElement)VB_GPUFan).Height = Global.RW_REG.barkup_VB_CPUFan_H;
				((FrameworkElement)VB_GPUFan).Width = Global.RW_REG.barkup_VB_CPUFan_W;
				((FrameworkElement)VB_temp).Width = Global.RW_REG.barkup_VB_CPU_Temp_W;
				((FrameworkElement)VB_temp).Height = Global.RW_REG.barkup_VB_CPU_Temp_H;
			}
			else
			{
				Show_AntDustSetting_UI();
			}
		}

		private void Show_AntDustSetting_UI()
		{
			((UIElement)grid_fan_AntiDust).Visibility = (Visibility)0;
			((UIElement)Setting_FAN).Visibility = (Visibility)1;
			((UIElement)SP_FANBTN).Visibility = (Visibility)1;
			((Control)BTN_AntiDustSetting).Background = ((Shape)r_layer2).Fill;
			((FrameworkElement)VB_CPUFan).Height = Global.RW_REG.barkup_VB_CPUFan_H * 1.45;
			((FrameworkElement)VB_CPUFan).Width = Global.RW_REG.barkup_VB_CPUFan_W * 1.45;
			((FrameworkElement)VB_GPUFan).Height = Global.RW_REG.barkup_VB_CPUFan_H * 1.45;
			((FrameworkElement)VB_GPUFan).Width = Global.RW_REG.barkup_VB_CPUFan_W * 1.45;
			((FrameworkElement)VB_temp).Width = Global.RW_REG.barkup_VB_CPU_Temp_W * 0.8;
			((FrameworkElement)VB_temp).Height = Global.RW_REG.barkup_VB_CPU_Temp_H * 0.8;
			Global.fan.Read_AntiDust_Status();
			UpdateUI_AntiDust_Status();
		}

		private void BTN_AntiDustNow_Click(object sender, RoutedEventArgs e)
		{
			if (Global.fan.AntiDust_RunStatus == 0)
			{
				UpdatUI_AntiDust_Runing();
				Global.fan.RunAntiDustMode();
			}
			else
			{
				UpdatUI_AntiDust_Done();
				Global.fan.AntiDust_Done();
			}
		}

		public void UpdatUI_AntiDust_Runing()
		{
			if (!UC_FAN_CPU.AntiDustMode)
			{
				UC_FAN_CPU.AntiDustMode = true;
				UC_FAN_GPU.AntiDustMode = true;
			}
			((ContentControl)BTN_AntiDustNow).Content = Global.MultiLang.Translation("_AntiDustRuning");
			((UIElement)BTN_AntiDustNow).IsEnabled = false;
			((UIElement)BTN_AntiDustSetting).Visibility = (Visibility)1;
		}

		public void UpdateUI_AntiDust_Status()
		{
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Invalid comparison between Unknown and I4
			if (Global.fan.AntiDust_RunStatus == 1)
			{
				UpdatUI_AntiDust_Runing();
				if ((int)((UIElement)grid_fan_AntiDust).Visibility == 1)
				{
					Show_AntDustSetting_UI();
				}
				return;
			}
			int num = Convert.ToInt16(T_CPUFan_percent_value.Text);
			int num2 = Convert.ToInt16(T_GPUFan_percent_value.Text);
			if (num > 50 || num2 > 50 || Global.fan.FanMode == 1)
			{
				UpdatUI_AntiDust_Lock();
			}
			else
			{
				UpdatUI_AntiDust_Done();
			}
		}

		public void UpdatUI_AntiDust_Done()
		{
			if (UC_FAN_CPU.AntiDustMode)
			{
				UC_FAN_CPU.AntiDustMode = false;
				UC_FAN_GPU.AntiDustMode = false;
			}
			((UIElement)BTN_AntiDustNow).IsEnabled = true;
			((ContentControl)BTN_AntiDustNow).Content = Global.MultiLang.Translation("_AntiDustNow");
			((UIElement)BTN_AntiDustSetting).Visibility = (Visibility)0;
		}

		public void UpdatUI_AntiDust_Lock()
		{
			((ContentControl)BTN_AntiDustNow).Content = Global.MultiLang.Translation("_AntiDustNote");
			((UIElement)BTN_AntiDustNow).IsEnabled = false;
			((UIElement)BTN_AntiDustSetting).Visibility = (Visibility)0;
		}

		private void Set_AntiDustFan_Scheduler()
		{
			int num = 0;
			int hour = 0;
			if (((ToggleButton)CB_Week).IsChecked == true)
			{
				hour = ((((Selector)CB_AM).SelectedIndex != 1) ? ((Selector)CB_H).SelectedIndex : (((Selector)CB_H).SelectedIndex + 12));
				if (((ToggleButton)CB_0).IsChecked == true)
				{
					num |= 1;
				}
				if (((ToggleButton)CB_1).IsChecked == true)
				{
					num |= 2;
				}
				if (((ToggleButton)CB_2).IsChecked == true)
				{
					num |= 4;
				}
				if (((ToggleButton)CB_3).IsChecked == true)
				{
					num |= 8;
				}
				if (((ToggleButton)CB_4).IsChecked == true)
				{
					num |= 0x10;
				}
				if (((ToggleButton)CB_5).IsChecked == true)
				{
					num |= 0x20;
				}
				if (((ToggleButton)CB_6).IsChecked == true)
				{
					num |= 0x40;
				}
				if (num == 0)
				{
					((ToggleButton)CB_Week).IsChecked = false;
					((ToggleButton)CB_0).IsChecked = true;
					((ToggleButton)CB_1).IsChecked = true;
					((ToggleButton)CB_2).IsChecked = true;
					((ToggleButton)CB_3).IsChecked = true;
					((ToggleButton)CB_4).IsChecked = true;
					((ToggleButton)CB_5).IsChecked = true;
					((ToggleButton)CB_6).IsChecked = true;
				}
			}
			if (((ToggleButton)CB_Resume).IsChecked == true)
			{
				Global.fan.SetAntiDust_Scheduler(1, num, hour);
			}
			else
			{
				Global.fan.SetAntiDust_Scheduler(0, num, hour);
			}
		}

		private void Scheduler_Click(object sender, RoutedEventArgs e)
		{
			Set_AntiDustFan_Scheduler();
		}

		private void Scheduler_SelectionChanged(object sender, SelectionChangedEventArgs e)
		{
			if (SL_Fan_Init)
			{
				Set_AntiDustFan_Scheduler();
			}
		}

		public void GetTurboFanOffMaxDuty()
		{
			byte[] array = new byte[256];
			byte[] o_buffer = new byte[256];
			byte[] array2 = new byte[24];
			array[0] = 1;
			array[1] = 11;
			array[2] = 0;
			array[3] = 0;
			array[4] = 0;
			array[5] = 0;
			array[6] = 192;
			int num = Global.insyde.SetWMIPackageEx(4, array, ref o_buffer);
			DebugLog.WriteDbgLog2Outlog("turbo fan max=" + o_buffer[2]);
			TurboFan_MaxDuty = (int)o_buffer[2];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
		public void InitializeComponent()
		{
			if (!_contentLoaded)
			{
				_contentLoaded = true;
				Uri uri = new Uri("/FanSpeedSetting;component/page_system_monitor.xaml", UriKind.Relative);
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
			//IL_0255: Unknown result type (might be due to invalid IL or missing references)
			//IL_025f: Expected Obj, but got Unknown
			//IL_0266: Unknown result type (might be due to invalid IL or missing references)
			//IL_0270: Expected Obj, but got Unknown
			//IL_0277: Unknown result type (might be due to invalid IL or missing references)
			//IL_0281: Expected Obj, but got Unknown
			//IL_0288: Unknown result type (might be due to invalid IL or missing references)
			//IL_0292: Expected Obj, but got Unknown
			//IL_0299: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a3: Expected Obj, but got Unknown
			//IL_02aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b4: Expected Obj, but got Unknown
			//IL_02bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c5: Expected Obj, but got Unknown
			//IL_02cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d6: Expected Obj, but got Unknown
			//IL_02dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e7: Expected Obj, but got Unknown
			//IL_02ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f8: Expected Obj, but got Unknown
			//IL_02ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0309: Expected Obj, but got Unknown
			//IL_0310: Unknown result type (might be due to invalid IL or missing references)
			//IL_031a: Expected Obj, but got Unknown
			//IL_0321: Unknown result type (might be due to invalid IL or missing references)
			//IL_032b: Expected Obj, but got Unknown
			//IL_0332: Unknown result type (might be due to invalid IL or missing references)
			//IL_033c: Expected Obj, but got Unknown
			//IL_0343: Unknown result type (might be due to invalid IL or missing references)
			//IL_034d: Expected Obj, but got Unknown
			//IL_0354: Unknown result type (might be due to invalid IL or missing references)
			//IL_035e: Expected Obj, but got Unknown
			//IL_0365: Unknown result type (might be due to invalid IL or missing references)
			//IL_036f: Expected Obj, but got Unknown
			//IL_0376: Unknown result type (might be due to invalid IL or missing references)
			//IL_0380: Expected Obj, but got Unknown
			//IL_0387: Unknown result type (might be due to invalid IL or missing references)
			//IL_0391: Expected Obj, but got Unknown
			//IL_0398: Unknown result type (might be due to invalid IL or missing references)
			//IL_03a2: Expected Obj, but got Unknown
			//IL_03a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_03b3: Expected Obj, but got Unknown
			//IL_03ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_03c4: Expected Obj, but got Unknown
			//IL_03cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_03d5: Expected Obj, but got Unknown
			//IL_03dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_03e6: Expected Obj, but got Unknown
			//IL_03ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_03f7: Expected Obj, but got Unknown
			//IL_03fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0408: Expected Obj, but got Unknown
			//IL_040f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0419: Expected Obj, but got Unknown
			//IL_0420: Unknown result type (might be due to invalid IL or missing references)
			//IL_042a: Expected Obj, but got Unknown
			//IL_0431: Unknown result type (might be due to invalid IL or missing references)
			//IL_043b: Expected Obj, but got Unknown
			//IL_0442: Unknown result type (might be due to invalid IL or missing references)
			//IL_044c: Expected Obj, but got Unknown
			//IL_0453: Unknown result type (might be due to invalid IL or missing references)
			//IL_045d: Expected Obj, but got Unknown
			//IL_0464: Unknown result type (might be due to invalid IL or missing references)
			//IL_046e: Expected Obj, but got Unknown
			//IL_0475: Unknown result type (might be due to invalid IL or missing references)
			//IL_047f: Expected Obj, but got Unknown
			//IL_0486: Unknown result type (might be due to invalid IL or missing references)
			//IL_0490: Expected Obj, but got Unknown
			//IL_0497: Unknown result type (might be due to invalid IL or missing references)
			//IL_04a1: Expected Obj, but got Unknown
			//IL_04a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_04b2: Expected Obj, but got Unknown
			//IL_04b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_04c3: Expected Obj, but got Unknown
			//IL_04ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_04d4: Expected Obj, but got Unknown
			//IL_04db: Unknown result type (might be due to invalid IL or missing references)
			//IL_04e5: Expected Obj, but got Unknown
			//IL_04ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_04f6: Expected Obj, but got Unknown
			//IL_0503: Unknown result type (might be due to invalid IL or missing references)
			//IL_050d: Expected Obj, but got Unknown
			//IL_0515: Unknown result type (might be due to invalid IL or missing references)
			//IL_051f: Expected Obj, but got Unknown
			//IL_052c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0536: Expected Obj, but got Unknown
			//IL_053e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0548: Expected Obj, but got Unknown
			//IL_054f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0559: Expected Obj, but got Unknown
			//IL_0560: Unknown result type (might be due to invalid IL or missing references)
			//IL_056a: Expected Obj, but got Unknown
			//IL_0571: Unknown result type (might be due to invalid IL or missing references)
			//IL_057b: Expected Obj, but got Unknown
			//IL_0582: Unknown result type (might be due to invalid IL or missing references)
			//IL_058c: Expected Obj, but got Unknown
			//IL_0593: Unknown result type (might be due to invalid IL or missing references)
			//IL_059d: Expected Obj, but got Unknown
			//IL_05a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_05ae: Expected Obj, but got Unknown
			//IL_05b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_05bf: Expected Obj, but got Unknown
			//IL_05c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_05d0: Expected Obj, but got Unknown
			//IL_05d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_05e1: Expected Obj, but got Unknown
			//IL_05e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_05f2: Expected Obj, but got Unknown
			//IL_05f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0603: Expected Obj, but got Unknown
			//IL_060a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0614: Expected Obj, but got Unknown
			//IL_061b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0625: Expected Obj, but got Unknown
			//IL_062c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0636: Expected Obj, but got Unknown
			//IL_063d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0647: Expected Obj, but got Unknown
			//IL_064e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0658: Expected Obj, but got Unknown
			//IL_065f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0669: Expected Obj, but got Unknown
			//IL_0670: Unknown result type (might be due to invalid IL or missing references)
			//IL_067a: Expected Obj, but got Unknown
			//IL_0681: Unknown result type (might be due to invalid IL or missing references)
			//IL_068b: Expected Obj, but got Unknown
			//IL_0692: Unknown result type (might be due to invalid IL or missing references)
			//IL_069c: Expected Obj, but got Unknown
			//IL_06a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_06b3: Expected Obj, but got Unknown
			//IL_06bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_06c5: Expected Obj, but got Unknown
			//IL_06d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_06dc: Expected Obj, but got Unknown
			//IL_06e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_06ee: Expected Obj, but got Unknown
			//IL_06fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0705: Expected Obj, but got Unknown
			//IL_070d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0717: Expected Obj, but got Unknown
			//IL_0724: Unknown result type (might be due to invalid IL or missing references)
			//IL_072e: Expected Obj, but got Unknown
			//IL_0736: Unknown result type (might be due to invalid IL or missing references)
			//IL_0740: Expected Obj, but got Unknown
			//IL_074d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0757: Expected Obj, but got Unknown
			//IL_075f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0769: Expected Obj, but got Unknown
			//IL_0776: Unknown result type (might be due to invalid IL or missing references)
			//IL_0780: Expected Obj, but got Unknown
			//IL_0788: Unknown result type (might be due to invalid IL or missing references)
			//IL_0792: Expected Obj, but got Unknown
			//IL_079f: Unknown result type (might be due to invalid IL or missing references)
			//IL_07a9: Expected Obj, but got Unknown
			//IL_07b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_07bb: Expected Obj, but got Unknown
			//IL_07c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_07d2: Expected Obj, but got Unknown
			//IL_07da: Unknown result type (might be due to invalid IL or missing references)
			//IL_07e4: Expected Obj, but got Unknown
			//IL_07f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_07fb: Expected Obj, but got Unknown
			//IL_0803: Unknown result type (might be due to invalid IL or missing references)
			//IL_080d: Expected Obj, but got Unknown
			//IL_0814: Unknown result type (might be due to invalid IL or missing references)
			//IL_081e: Expected Obj, but got Unknown
			//IL_082b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0835: Expected Obj, but got Unknown
			//IL_083d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0847: Expected Obj, but got Unknown
			//IL_0854: Unknown result type (might be due to invalid IL or missing references)
			//IL_085e: Expected Obj, but got Unknown
			//IL_0866: Unknown result type (might be due to invalid IL or missing references)
			//IL_0870: Expected Obj, but got Unknown
			//IL_087d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0887: Expected Obj, but got Unknown
			//IL_088f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0899: Expected Obj, but got Unknown
			//IL_08a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_08aa: Expected Obj, but got Unknown
			//IL_08b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_08c1: Expected Obj, but got Unknown
			//IL_08c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_08d3: Expected Obj, but got Unknown
			//IL_08da: Unknown result type (might be due to invalid IL or missing references)
			//IL_08e4: Expected Obj, but got Unknown
			//IL_08eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_08f5: Expected Obj, but got Unknown
			//IL_08fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0906: Expected Obj, but got Unknown
			//IL_0913: Unknown result type (might be due to invalid IL or missing references)
			//IL_091d: Expected Obj, but got Unknown
			//IL_0925: Unknown result type (might be due to invalid IL or missing references)
			//IL_092f: Expected Obj, but got Unknown
			//IL_093c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0946: Expected Obj, but got Unknown
			//IL_094e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0958: Expected Obj, but got Unknown
			//IL_095f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0969: Expected Obj, but got Unknown
			//IL_0970: Unknown result type (might be due to invalid IL or missing references)
			//IL_097a: Expected Obj, but got Unknown
			//IL_0981: Unknown result type (might be due to invalid IL or missing references)
			//IL_098b: Expected Obj, but got Unknown
			//IL_0992: Unknown result type (might be due to invalid IL or missing references)
			//IL_099c: Expected Obj, but got Unknown
			//IL_09a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_09ad: Expected Obj, but got Unknown
			//IL_09b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_09be: Expected Obj, but got Unknown
			//IL_09c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_09cf: Expected Obj, but got Unknown
			//IL_09d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_09e0: Expected Obj, but got Unknown
			//IL_09ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0a09: Expected Obj, but got Unknown
			//IL_0a16: Unknown result type (might be due to invalid IL or missing references)
			//IL_0a20: Expected Obj, but got Unknown
			//IL_0a28: Unknown result type (might be due to invalid IL or missing references)
			//IL_0a32: Expected Obj, but got Unknown
			//IL_0a39: Unknown result type (might be due to invalid IL or missing references)
			//IL_0a43: Expected Obj, but got Unknown
			//IL_0a4a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0a54: Expected Obj, but got Unknown
			//IL_0a6c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0a76: Expected Obj, but got Unknown
			//IL_0a7d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0a87: Expected Obj, but got Unknown
			//IL_0a9f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0aa9: Expected Obj, but got Unknown
			//IL_0ab0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0aba: Expected Obj, but got Unknown
			//IL_0ad2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0adc: Expected Obj, but got Unknown
			//IL_0ae9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0af3: Expected Obj, but got Unknown
			//IL_0afb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0b05: Expected Obj, but got Unknown
			//IL_0b12: Unknown result type (might be due to invalid IL or missing references)
			//IL_0b1c: Expected Obj, but got Unknown
			//IL_0b24: Unknown result type (might be due to invalid IL or missing references)
			//IL_0b2e: Expected Obj, but got Unknown
			//IL_0b3b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0b45: Expected Obj, but got Unknown
			//IL_0b4d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0b57: Expected Obj, but got Unknown
			//IL_0b5e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0b68: Expected Obj, but got Unknown
			//IL_0b80: Unknown result type (might be due to invalid IL or missing references)
			//IL_0b8a: Expected Obj, but got Unknown
			//IL_0b91: Unknown result type (might be due to invalid IL or missing references)
			//IL_0b9b: Expected Obj, but got Unknown
			//IL_0ba2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0bac: Expected Obj, but got Unknown
			//IL_0bb3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0bbd: Expected Obj, but got Unknown
			//IL_0bc4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0bce: Expected Obj, but got Unknown
			//IL_0bd5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0bdf: Expected Obj, but got Unknown
			//IL_0be6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0bf0: Expected Obj, but got Unknown
			//IL_0bf7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0c01: Expected Obj, but got Unknown
			//IL_0c08: Unknown result type (might be due to invalid IL or missing references)
			//IL_0c12: Expected Obj, but got Unknown
			//IL_0c19: Unknown result type (might be due to invalid IL or missing references)
			//IL_0c23: Expected Obj, but got Unknown
			//IL_0c3b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0c45: Expected Obj, but got Unknown
			//IL_0c4c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0c56: Expected Obj, but got Unknown
			//IL_0c5d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0c67: Expected Obj, but got Unknown
			//IL_0c6e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0c78: Expected Obj, but got Unknown
			//IL_0c7f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0c89: Expected Obj, but got Unknown
			//IL_0c90: Unknown result type (might be due to invalid IL or missing references)
			//IL_0c9a: Expected Obj, but got Unknown
			//IL_0ca1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0cab: Expected Obj, but got Unknown
			//IL_0cb2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0cbc: Expected Obj, but got Unknown
			//IL_0cc3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0ccd: Expected Obj, but got Unknown
			//IL_0cd4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0cde: Expected Obj, but got Unknown
			//IL_0ceb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0cf5: Expected Obj, but got Unknown
			//IL_0d03: Unknown result type (might be due to invalid IL or missing references)
			//IL_0d0d: Expected Obj, but got Unknown
			//IL_0d15: Unknown result type (might be due to invalid IL or missing references)
			//IL_0d1f: Expected Obj, but got Unknown
			//IL_0d26: Unknown result type (might be due to invalid IL or missing references)
			//IL_0d30: Expected Obj, but got Unknown
			//IL_0d3d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0d47: Expected Obj, but got Unknown
			//IL_0d55: Unknown result type (might be due to invalid IL or missing references)
			//IL_0d5f: Expected Obj, but got Unknown
			//IL_0d67: Unknown result type (might be due to invalid IL or missing references)
			//IL_0d71: Expected Obj, but got Unknown
			//IL_0d78: Unknown result type (might be due to invalid IL or missing references)
			//IL_0d82: Expected Obj, but got Unknown
			//IL_0d8f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0d99: Expected Obj, but got Unknown
			//IL_0da7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0db1: Expected Obj, but got Unknown
			//IL_0db9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0dc3: Expected Obj, but got Unknown
			//IL_0dca: Unknown result type (might be due to invalid IL or missing references)
			//IL_0dd4: Expected Obj, but got Unknown
			//IL_0de1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0deb: Expected Obj, but got Unknown
			//IL_0df9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0e03: Expected Obj, but got Unknown
			//IL_0e0b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0e15: Expected Obj, but got Unknown
			//IL_0e1c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0e26: Expected Obj, but got Unknown
			//IL_0e33: Unknown result type (might be due to invalid IL or missing references)
			//IL_0e3d: Expected Obj, but got Unknown
			//IL_0e4b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0e55: Expected Obj, but got Unknown
			//IL_0e5a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0e64: Expected Obj, but got Unknown
			//IL_0e68: Unknown result type (might be due to invalid IL or missing references)
			//IL_0e72: Expected Obj, but got Unknown
			//IL_0e7f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0e89: Expected Obj, but got Unknown
			//IL_0e97: Unknown result type (might be due to invalid IL or missing references)
			//IL_0ea1: Expected Obj, but got Unknown
			switch (connectionId)
			{
			case 1:
				userControl = (Page_system_monitor)target;
				break;
			case 2:
				page_system_monitor = (Grid)target;
				break;
			case 3:
				r_layer2 = (Rectangle)target;
				break;
			case 4:
				info_FAN_CPU = (Grid)target;
				break;
			case 5:
				system_temperature_layer6_turbofan = (Rectangle)target;
				break;
			case 6:
				system_temperature_layer5 = (Rectangle)target;
				break;
			case 7:
				system_temperature_layer6 = (Rectangle)target;
				break;
			case 8:
				Image_Page_SystemMonitor_system_gpu_temperature_layer3_png2 = (Image)target;
				break;
			case 9:
				T_7 = (TextBlock)target;
				break;
			case 10:
				T_8 = (TextBlock)target;
				break;
			case 11:
				T_9 = (TextBlock)target;
				break;
			case 12:
				T_10 = (TextBlock)target;
				break;
			case 13:
				T_11 = (TextBlock)target;
				break;
			case 14:
				T_12 = (TextBlock)target;
				break;
			case 15:
				T_FanSpeed = (TextBlock)target;
				break;
			case 16:
				CPUFAN_needle_layer3 = (Rectangle)target;
				break;
			case 17:
				CPUFAN_needle_layer4 = (Rectangle)target;
				break;
			case 18:
				T_unit2 = (TextBlock)target;
				break;
			case 19:
				CPUFan_value1 = (TextBlock)target;
				break;
			case 20:
				F_RPM_Copy = (TextBlock)target;
				break;
			case 21:
				T_GPUFan_RPM_value_Copy = (TextBlock)target;
				break;
			case 22:
				Image_turbofan = (Image)target;
				break;
			case 23:
				VB_temp = (Viewbox)target;
				break;
			case 24:
				VB_GPU_Temp = (Viewbox)target;
				break;
			case 25:
				info_temp_fan_gpu = (Grid)target;
				break;
			case 26:
				system_temperature_layer1 = (Rectangle)target;
				break;
			case 27:
				system_temperature_layer2 = (Rectangle)target;
				break;
			case 28:
				Image_Page_SystemMonitor_system_gpu_temperature_layer3_png = (Image)target;
				break;
			case 29:
				T_100 = (TextBlock)target;
				break;
			case 30:
				T_80 = (TextBlock)target;
				break;
			case 31:
				T_60 = (TextBlock)target;
				break;
			case 32:
				T_40 = (TextBlock)target;
				break;
			case 33:
				T_20 = (TextBlock)target;
				break;
			case 34:
				T_0 = (TextBlock)target;
				break;
			case 35:
				T_temp = (TextBlock)target;
				break;
			case 36:
				GPUTemp_needle_layer1 = (Rectangle)target;
				break;
			case 37:
				GPUTemp_needle_layer2 = (Rectangle)target;
				break;
			case 38:
				T_unit = (TextBlock)target;
				break;
			case 39:
				GPUTemp_value = (TextBlock)target;
				break;
			case 40:
				info_GPU = (TextBlock)target;
				break;
			case 41:
				RBTN_GPU1 = (RadioButton)target;
				((ToggleButton)RBTN_GPU1).Checked += RBTN_GPU1_Checked;
				break;
			case 42:
				RBTN_GPU2 = (RadioButton)target;
				((ToggleButton)RBTN_GPU2).Checked += RBTN_GPU2_Checked;
				break;
			case 43:
				VB_CPU_Temp = (Viewbox)target;
				break;
			case 44:
				info_temp_fan_cpu = (Grid)target;
				break;
			case 45:
				system_temperature_layer3 = (Rectangle)target;
				break;
			case 46:
				system_temperature_layer4 = (Rectangle)target;
				break;
			case 47:
				Image_Page_SystemMonitor_system_gpu_temperature_layer3_png1 = (Image)target;
				break;
			case 48:
				T_1 = (TextBlock)target;
				break;
			case 49:
				T_2 = (TextBlock)target;
				break;
			case 50:
				T_3 = (TextBlock)target;
				break;
			case 51:
				T_4 = (TextBlock)target;
				break;
			case 52:
				T_5 = (TextBlock)target;
				break;
			case 53:
				T_6 = (TextBlock)target;
				break;
			case 54:
				T_cpu_temp_value = (TextBlock)target;
				break;
			case 55:
				T_unit1 = (TextBlock)target;
				break;
			case 56:
				T_temp1 = (TextBlock)target;
				break;
			case 57:
				CPUTemp_needle_layer1 = (Rectangle)target;
				break;
			case 58:
				CPUTemp_needle_layer2 = (Rectangle)target;
				break;
			case 59:
				Setting = (Grid)target;
				break;
			case 60:
				grid_fan_AntiDust = (Grid)target;
				break;
			case 61:
				rectangle = (Rectangle)target;
				break;
			case 62:
				T_AntiDustScheduler = (TextBlock)target;
				break;
			case 63:
				CB_Resume = (CheckBox)target;
				((ButtonBase)CB_Resume).Click += Scheduler_Click;
				break;
			case 64:
				CB_Week = (CheckBox)target;
				((ButtonBase)CB_Week).Click += Scheduler_Click;
				break;
			case 65:
				CB_0 = (CheckBox)target;
				((ButtonBase)CB_0).Click += Scheduler_Click;
				break;
			case 66:
				CB_1 = (CheckBox)target;
				((ButtonBase)CB_1).Click += Scheduler_Click;
				break;
			case 67:
				CB_2 = (CheckBox)target;
				((ButtonBase)CB_2).Click += Scheduler_Click;
				break;
			case 68:
				CB_3 = (CheckBox)target;
				((ButtonBase)CB_3).Click += Scheduler_Click;
				break;
			case 69:
				CB_4 = (CheckBox)target;
				((ButtonBase)CB_4).Click += Scheduler_Click;
				break;
			case 70:
				CB_5 = (CheckBox)target;
				((ButtonBase)CB_5).Click += Scheduler_Click;
				break;
			case 71:
				CB_6 = (CheckBox)target;
				((ButtonBase)CB_6).Click += Scheduler_Click;
				break;
			case 72:
				T_time = (TextBlock)target;
				break;
			case 73:
				CB_AM = (ComboBox)target;
				((Selector)CB_AM).SelectionChanged += Scheduler_SelectionChanged;
				break;
			case 74:
				CB_H = (ComboBox)target;
				((Selector)CB_H).SelectionChanged += Scheduler_SelectionChanged;
				break;
			case 75:
				BTN_AntiDustNow = (Button)target;
				((ButtonBase)BTN_AntiDustNow).Click += BTN_AntiDustNow_Click;
				break;
			case 76:
				grid_btn_AntiDustSetting = (Grid)target;
				break;
			case 77:
				BTN_AntiDustSetting = (Button)target;
				((ButtonBase)BTN_AntiDustSetting).Click += BTN_AntiDustSetting_Click;
				break;
			case 78:
				Setting_FAN = (Grid)target;
				break;
			case 79:
				Grid_save_reset_fan = (Grid)target;
				break;
			case 80:
				WP_save_reset_fan = (WrapPanel)target;
				break;
			case 81:
				BTN_Reset_Fan = (Button)target;
				((ButtonBase)BTN_Reset_Fan).Click += BTN_Reset_Fan_Click;
				break;
			case 82:
				BTN_SAVE_Fan = (Button)target;
				((ButtonBase)BTN_SAVE_Fan).Click += BTN_SAVE_Fan_Click;
				break;
			case 83:
				Image_Page_SystemMonitor_CPUGPUSetting_ic_gpu_setting_png_Copy = (Image)target;
				break;
			case 84:
				T_FANSET = (TextBlock)target;
				break;
			case 85:
				grid_fan_auto = (Grid)target;
				break;
			case 86:
				R_slider_fan_auto_offset = (Rectangle)target;
				break;
			case 87:
				T_FanAuto_ = (TextBlock)target;
				break;
			case 88:
				T_FanAutoOffset = (TextBlock)target;
				break;
			case 89:
				T_FanAutoMin = (TextBlock)target;
				break;
			case 90:
				T_FanAutoMax = (TextBlock)target;
				break;
			case 91:
				slider_FAN_AutoOffset = (Slider)target;
				((RangeBase)slider_FAN_AutoOffset).ValueChanged += slider_FAN_AutoOffset_ValueChanged;
				break;
			case 92:
				comboBox_FanAutoOffset = (ComboBox)target;
				((Selector)comboBox_FanAutoOffset).SelectionChanged += comboBox_FanAutoOffset_SelectionChanged;
				break;
			case 93:
				grid_fan_custom = (Grid)target;
				break;
			case 94:
				SP_customFan3 = (StackPanel)target;
				break;
			case 95:
				SP_FanTable_GPU2 = (StackPanel)target;
				break;
			case 96:
				UC_FanTable_GPU2 = (UserControl_FanTable2)target;
				break;
			case 97:
				SP_customFan2 = (StackPanel)target;
				break;
			case 98:
				SP_FanTable_GPU1 = (StackPanel)target;
				break;
			case 99:
				UC_FanTable_GPU1 = (UserControl_FanTable2)target;
				break;
			case 100:
				SP_customFan1 = (StackPanel)target;
				break;
			case 101:
				SP_FanTable_CPU = (StackPanel)target;
				break;
			case 102:
				UC_FanTable_CPU = (UserControl_FanTable2)target;
				break;
			case 103:
				RB_customFanCPU = (RadioButton)target;
				((ToggleButton)RB_customFanCPU).Checked += RB_customFanCPU_Checked;
				break;
			case 104:
				RB_customFanGPU1 = (RadioButton)target;
				((ToggleButton)RB_customFanGPU1).Checked += RB_customFanGPU1_Checked;
				break;
			case 105:
				RB_customFanGPU2 = (RadioButton)target;
				((ToggleButton)RB_customFanGPU2).Checked += RB_customFanGPU2_Checked;
				break;
			case 106:
				VB_GPUFan = (Viewbox)target;
				break;
			case 107:
				grid_GPUfan = (Grid)target;
				break;
			case 108:
				UC_FAN_GPU = (UserControl_FAN)target;
				break;
			case 109:
				F_speed = (TextBlock)target;
				break;
			case 110:
				F_RPM = (TextBlock)target;
				break;
			case 111:
				F_unit = (TextBlock)target;
				break;
			case 112:
				T_GPUFan_percent_value = (TextBlock)target;
				break;
			case 113:
				T_GPUFan_RPM_value = (TextBlock)target;
				break;
			case 114:
				UI_TurboFan_GPU1 = (Rectangle)target;
				break;
			case 115:
				UI_TurboFan_GPU2 = (Rectangle)target;
				break;
			case 116:
				UI_TurboFan_GPU1_Copy = (Rectangle)target;
				break;
			case 117:
				VB_CPUFan = (Viewbox)target;
				break;
			case 118:
				grid_CPUfan = (Grid)target;
				break;
			case 119:
				UC_FAN_CPU = (UserControl_FAN)target;
				break;
			case 120:
				F_speed2 = (TextBlock)target;
				break;
			case 121:
				F_RPM2 = (TextBlock)target;
				break;
			case 122:
				F_unit2 = (TextBlock)target;
				break;
			case 123:
				T_CPUFan_percent_value = (TextBlock)target;
				break;
			case 124:
				T_CPUFan_RPM_value = (TextBlock)target;
				break;
			case 125:
				UI_TurboFan_CPU2 = (Rectangle)target;
				break;
			case 126:
				UI_TurboFan_CPU1 = (Rectangle)target;
				break;
			case 127:
				SP_FANBTN = (StackPanel)target;
				break;
			case 128:
				SP_Auto = (StackPanel)target;
				break;
			case 129:
				RB_FAN_auto = (RadioButton)target;
				((ToggleButton)RB_FAN_auto).Checked += RB_FAN_auto_Checked;
				((ButtonBase)RB_FAN_auto).Click += RB_FAN_auto_Click;
				break;
			case 130:
				SP_Max = (StackPanel)target;
				break;
			case 131:
				RB_FAN_max = (RadioButton)target;
				((ToggleButton)RB_FAN_max).Checked += RB_FAN_max_Checked;
				((ButtonBase)RB_FAN_max).Click += RB_FAN_max_Click;
				break;
			case 132:
				SP_MaxQ = (StackPanel)target;
				break;
			case 133:
				RB_FAN_Maxq = (RadioButton)target;
				((ToggleButton)RB_FAN_Maxq).Checked += RB_FAN_Maxq_Checked;
				((ButtonBase)RB_FAN_Maxq).Click += RB_FAN_Maxq_Click;
				break;
			case 134:
				SP_Silent = (StackPanel)target;
				break;
			case 135:
				RB_FAN_Silent = (RadioButton)target;
				((ToggleButton)RB_FAN_Silent).Checked += RB_FAN_Silent_Checked;
				((ButtonBase)RB_FAN_Silent).Click += RB_FAN_Silent_Click;
				break;
			case 136:
				SP_Custom = (StackPanel)target;
				break;
			case 137:
				RB_FAN_custom = (RadioButton)target;
				((ToggleButton)RB_FAN_custom).Checked += RB_FAN_custom_Checked;
				((ButtonBase)RB_FAN_custom).Click += RB_FAN_custom_Click;
				break;
			case 138:
				SP_Turbo_Fan = (StackPanel)target;
				break;
			case 139:
				RB_FAN_turbo = (RadioButton)target;
				((ToggleButton)RB_FAN_turbo).Checked += RB_FAN_turbo_Checked;
				((ButtonBase)RB_FAN_turbo).Click += RB_FAN_turbo_Click;
				break;
			case 140:
				UC_DialogBox = (UserControl_DialogBox)target;
				break;
			default:
				_contentLoaded = true;
				break;
			}
		}
	}
	public class RWIni
	{
		private string path;

		private StringBuilder outStr = new StringBuilder(255);

		private string Default = "null";

		private int Size = 255;

		private string lang = "en-US";

		[DllImport("kernel32", CharSet = CharSet.Unicode)]
		public static extern int GetPrivateProfileString(string section, string key, string def, StringBuilder retStr, int bufferSize, string filePath);

		[DllImport("kernel32")]
		private static extern long WritePrivateProfileString(string section, string key, string val, string filePath);

		[DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
		private static extern int GetPrivateProfileSection(string lpAppName, byte[] lpszReturnBuffer, int bufferSize, string filePath);

		public RWIni()
		{
			path = Path.GetDirectoryName(Process.GetCurrentProcess().MainModule.FileName);
			lang = Global.RW_REG.Check_language();
		}

		public string Translation(string Text)
		{
			GetPrivateProfileString(lang, Text, Default, outStr, Size, path + "\\mtlanguage.ini");
			return outStr.ToString();
		}

		public string Read_OEM(string section, string key)
		{
			GetPrivateProfileString(section, key, Default, outStr, Size, path + "\\oem.ini");
			return outStr.ToString();
		}

		public string Read_Custom(string section, string key)
		{
			GetPrivateProfileString(section, key, Default, outStr, Size, path + "\\Custom.ini");
			return outStr.ToString();
		}

		public string Read_Batery(string section, string key)
		{
			GetPrivateProfileString(section, key, Default, outStr, Size, path + "\\Battery.ini");
			return outStr.ToString();
		}

		public List<string> Read_OEM_list(string section)
		{
			byte[] array = new byte[128];
			GetPrivateProfileSection(section, array, 128, path + "\\oem.ini");
			string[] array2 = Encoding.Unicode.GetString(array).Trim(new char[1]).Split(new char[1]);
			if (array2.Length == 0)
			{
				return null;
			}
			if (array2.Length == 1 && array2[0] == "")
			{
				return null;
			}
			List<string> list = new List<string>();
			string[] array3 = array2;
			foreach (string text in array3)
			{
				list.Add(text.Substring(0, text.IndexOf("=")));
			}
			return list;
		}
	}
	public class RWReg
	{
		public string UI_language = "en-US";

		private const int CPU_REMOTE = 18;

		private const int GPU1_REMOTE = 21;

		private const int GPU2_REMOTE = 24;

		private int cpu_temp;

		private int gpu1_temp;

		private int gpu2_temp;

		public double barkup_VB_CPUFan_H;

		public double barkup_VB_CPUFan_W;

		public double barkup_VB_CPU_Temp_W;

		public double barkup_VB_CPU_Temp_H;

		public string CurrentMode;

		public string CurrentMode2;

		public int AirplaneMode;

		public int TouchPad;

		public int CCD;

		public int WhiteLedKB_Brightness;

		public int HeadPhone;

		public int KBSleepTimer;

		public int KBSleepTimerOn;

		public bool SupportNewMode = false;

		public int window_FullSrceen
		{
			get
			{
				string text = Convert.ToString(Registry.GetValue("HKEY_CURRENT_USER\\Software\\ControlCenter3.0\\Fan\\", "window_FullSrceen", "null"));
				if (text == "null")
				{
					return 1;
				}
				return Convert.ToInt16(text);
			}
			set
			{
				Registry.SetValue("HKEY_CURRENT_USER\\Software\\ControlCenter3.0\\Fan\\", "window_FullSrceen", value.ToString());
			}
		}

		public int window_Color
		{
			get
			{
				string text = Registry.GetValue("HKEY_CURRENT_USER\\Software\\ControlCenter2.0\\UI\\", "window_Color", "null").ToString();
				if (text == "null")
				{
					return 10617087;
				}
				return Convert.ToInt32(text);
			}
			set
			{
				Registry.SetValue("HKEY_CURRENT_USER\\Software\\ControlCenter2.0\\UI\\", "window_Color", value.ToString());
			}
		}

		public int First_run
		{
			get
			{
				return Convert.ToInt16(Registry.GetValue("HKEY_CURRENT_USER\\Software\\ControlCenter3.0\\Fan\\", "First_run", 0));
			}
			set
			{
				Registry.SetValue("HKEY_CURRENT_USER\\Software\\ControlCenter3.0\\Fan\\", "First_run", value, RegistryValueKind.DWord);
			}
		}

		public string ECVersion
		{
			get
			{
				return Convert.ToString(Registry.GetValue("HKEY_CURRENT_USER\\Software\\ControlCenter3.0\\", "ECVersion", "1."));
			}
			set
			{
				Registry.SetValue("HKEY_CURRENT_USER\\Software\\ControlCenter3.0\\", "ECVersion", value, RegistryValueKind.String);
			}
		}

		public int window_Width
		{
			get
			{
				return Convert.ToInt16(Registry.GetValue("HKEY_CURRENT_USER\\Software\\ControlCenter3.0\\Fan\\", "window_Width", 0));
			}
			set
			{
				Registry.SetValue("HKEY_CURRENT_USER\\Software\\ControlCenter3.0\\Fan\\", "window_Width", value, RegistryValueKind.DWord);
			}
		}

		public int window_Height
		{
			get
			{
				return Convert.ToInt16(Registry.GetValue("HKEY_CURRENT_USER\\Software\\ControlCenter3.0\\Fan\\", "window_Height", 0));
			}
			set
			{
				Registry.SetValue("HKEY_CURRENT_USER\\Software\\ControlCenter3.0\\Fan\\", "window_Height", value, RegistryValueKind.DWord);
			}
		}

		public int UAC_Behavior
		{
			get
			{
				string text = Registry.GetValue("HKEY_LOCAL_MACHINE\\SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Policies\\System", "ConsentPromptBehaviorAdmin", "5").ToString();
				if (text == "null")
				{
					return 5;
				}
				return Convert.ToInt32(text);
			}
			set
			{
				Registry.SetValue("HKEY_LOCAL_MACHINE\\SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Policies\\System", "ConsentPromptBehaviorAdmin", value, RegistryValueKind.DWord);
			}
		}

		public int GPUOC_Freq
		{
			get
			{
				return Convert.ToInt16(Registry.GetValue("HKEY_CURRENT_USER\\Software\\ControlCenter2.0\\GPU", "GPUOC_Freq", "0"));
			}
			set
			{
				Registry.SetValue("HKEY_CURRENT_USER\\Software\\ControlCenter2.0\\GPU", "GPUOC_Freq", value, RegistryValueKind.DWord);
			}
		}

		public int GPUOC2_Freq
		{
			get
			{
				return Convert.ToInt16(Registry.GetValue("HKEY_CURRENT_USER\\Software\\ControlCenter2.0\\GPU", "GPUOC2_Freq", "0"));
			}
			set
			{
				Registry.SetValue("HKEY_CURRENT_USER\\Software\\ControlCenter2.0\\GPU", "GPUOC2_Freq", value, RegistryValueKind.DWord);
			}
		}

		public int GPUMOC_Freq
		{
			get
			{
				return Convert.ToInt16(Registry.GetValue("HKEY_CURRENT_USER\\Software\\ControlCenter2.0\\GPU", "GPUMOC_Freq", "0"));
			}
			set
			{
				Registry.SetValue("HKEY_CURRENT_USER\\Software\\ControlCenter2.0\\GPU", "GPUMOC_Freq", value, RegistryValueKind.DWord);
			}
		}

		public int GPUMOC2_Freq
		{
			get
			{
				return Convert.ToInt16(Registry.GetValue("HKEY_CURRENT_USER\\Software\\ControlCenter2.0\\GPU", "GPUMOC2_Freq", "0"));
			}
			set
			{
				Registry.SetValue("HKEY_CURRENT_USER\\Software\\ControlCenter2.0\\GPU", "GPUMOC2_Freq", value, RegistryValueKind.DWord);
			}
		}

		public byte FanOCMode
		{
			get
			{
				return Convert.ToByte(Registry.GetValue("HKEY_CURRENT_USER\\Software\\ControlCenter2.0\\EC", "FanOCMode", "0"));
			}
			set
			{
				Registry.SetValue("HKEY_CURRENT_USER\\Software\\ControlCenter2.0\\EC", "FanOCMode", value, RegistryValueKind.DWord);
			}
		}

		public bool SupportFanLess
		{
			get
			{
				return Convert.ToBoolean(Registry.GetValue("HKEY_CURRENT_USER\\Software\\ControlCenter2.0", "SupportFanLess", null));
			}
			set
			{
				Registry.SetValue("HKEY_CURRENT_USER\\Software\\ControlCenter2.0", "SupportFanLess", value);
			}
		}

		public bool SupportMaxqFan => Convert.ToBoolean(Registry.GetValue("HKEY_CURRENT_USER\\Software\\ControlCenter2.0\\EC\\", "SupportMaxQ_FAN", null));

		public int PerkeySpeed
		{
			get
			{
				return Convert.ToInt16(Registry.GetValue("HKEY_CURRENT_USER\\Software\\ControlCenter2.0\\LED", "KBSpeed", "0"));
			}
			set
			{
				Registry.SetValue("HKEY_CURRENT_USER\\Software\\ControlCenter2.0\\LED", "KBSpeed", value, RegistryValueKind.DWord);
			}
		}

		public int KBStatus
		{
			get
			{
				return Convert.ToInt16(Registry.GetValue("HKEY_CURRENT_USER\\Software\\ControlCenter2.0\\LED", "KBStatus", "0"));
			}
			set
			{
				Registry.SetValue("HKEY_CURRENT_USER\\Software\\ControlCenter2.0\\LED", "KBStatus", value, RegistryValueKind.DWord);
			}
		}

		public int KBbrightness
		{
			get
			{
				return Convert.ToInt16(Registry.GetValue("HKEY_CURRENT_USER\\Software\\ControlCenter2.0\\LED", "KBbrightness", "3"));
			}
			set
			{
				Registry.SetValue("HKEY_CURRENT_USER\\Software\\ControlCenter2.0\\LED", "KBbrightness", value, RegistryValueKind.DWord);
			}
		}

		public int KB_RGB_Mode
		{
			get
			{
				return Convert.ToInt16(Registry.GetValue("HKEY_CURRENT_USER\\Software\\ControlCenter2.0\\LED", "KB_RGB_Mode", "0"));
			}
			set
			{
				Registry.SetValue("HKEY_CURRENT_USER\\Software\\ControlCenter2.0\\LED", "KB_RGB_Mode", value, RegistryValueKind.DWord);
			}
		}

		public int Perkey_EffectMode
		{
			get
			{
				return Convert.ToInt32(Registry.GetValue("HKEY_CURRENT_USER\\Software\\ControlCenter2.0\\LED\\PKB\\", "EffectMode", "0"));
			}
			set
			{
				Registry.SetValue("HKEY_CURRENT_USER\\Software\\ControlCenter2.0\\LED\\PKB\\", "EffectMode", value, RegistryValueKind.DWord);
			}
		}

		public int Perkey_BlinkStatus
		{
			get
			{
				return Convert.ToInt32(Registry.GetValue("HKEY_CURRENT_USER\\Software\\ControlCenter2.0\\LED\\PKB\\", "BlinkStatus", "0"));
			}
			set
			{
				Registry.SetValue("HKEY_CURRENT_USER\\Software\\ControlCenter2.0\\LED\\PKB\\", "BlinkStatus", value, RegistryValueKind.DWord);
			}
		}

		public byte Blink_R
		{
			get
			{
				return Convert.ToByte(Registry.GetValue("HKEY_CURRENT_USER\\Software\\ControlCenter2.0\\LED\\PKB\\", "Blink_R", "0"));
			}
			set
			{
				Registry.SetValue("HKEY_CURRENT_USER\\Software\\ControlCenter2.0\\LED\\PKB\\", "Blink_R", value, RegistryValueKind.DWord);
			}
		}

		public byte Blink_G
		{
			get
			{
				return Convert.ToByte(Registry.GetValue("HKEY_CURRENT_USER\\Software\\ControlCenter2.0\\LED\\PKB\\", "Blink_G", "0"));
			}
			set
			{
				Registry.SetValue("HKEY_CURRENT_USER\\Software\\ControlCenter2.0\\LED\\PKB\\", "Blink_G", value, RegistryValueKind.DWord);
			}
		}

		public byte Blink_B
		{
			get
			{
				return Convert.ToByte(Registry.GetValue("HKEY_CURRENT_USER\\Software\\ControlCenter2.0\\LED\\PKB\\", "Blink_B", "0"));
			}
			set
			{
				Registry.SetValue("HKEY_CURRENT_USER\\Software\\ControlCenter2.0\\LED\\PKB\\", "Blink_B", value, RegistryValueKind.DWord);
			}
		}

		public int Perkey_BreathStatus
		{
			get
			{
				return Convert.ToInt32(Registry.GetValue("HKEY_CURRENT_USER\\Software\\ControlCenter2.0\\LED\\PKB\\", "BreathStatus", "0"));
			}
			set
			{
				Registry.SetValue("HKEY_CURRENT_USER\\Software\\ControlCenter2.0\\LED\\PKB\\", "BreathStatus", value, RegistryValueKind.DWord);
			}
		}

		public byte Breath_R
		{
			get
			{
				return Convert.ToByte(Registry.GetValue("HKEY_CURRENT_USER\\Software\\ControlCenter2.0\\LED\\PKB\\", "Breath_R", "0"));
			}
			set
			{
				Registry.SetValue("HKEY_CURRENT_USER\\Software\\ControlCenter2.0\\LED\\PKB\\", "Breath_R", value, RegistryValueKind.DWord);
			}
		}

		public byte Breath_G
		{
			get
			{
				return Convert.ToByte(Registry.GetValue("HKEY_CURRENT_USER\\Software\\ControlCenter2.0\\LED\\PKB\\", "Breath_G", "0"));
			}
			set
			{
				Registry.SetValue("HKEY_CURRENT_USER\\Software\\ControlCenter2.0\\LED\\PKB\\", "Breath_G", value, RegistryValueKind.DWord);
			}
		}

		public byte Breath_B
		{
			get
			{
				return Convert.ToByte(Registry.GetValue("HKEY_CURRENT_USER\\Software\\ControlCenter2.0\\LED\\PKB\\", "Breath_B", "0"));
			}
			set
			{
				Registry.SetValue("HKEY_CURRENT_USER\\Software\\ControlCenter2.0\\LED\\PKB\\", "Breath_B", value, RegistryValueKind.DWord);
			}
		}

		public int Perkey_RippleStatus
		{
			get
			{
				return Convert.ToInt32(Registry.GetValue("HKEY_CURRENT_USER\\Software\\ControlCenter2.0\\LED\\PKB\\", "RippleStatus", "0"));
			}
			set
			{
				Registry.SetValue("HKEY_CURRENT_USER\\Software\\ControlCenter2.0\\LED\\PKB\\", "RippleStatus", value, RegistryValueKind.DWord);
			}
		}

		public byte Ripple_R
		{
			get
			{
				return Convert.ToByte(Registry.GetValue("HKEY_CURRENT_USER\\Software\\ControlCenter2.0\\LED\\PKB\\", "Ripple_R", "0"));
			}
			set
			{
				Registry.SetValue("HKEY_CURRENT_USER\\Software\\ControlCenter2.0\\LED\\PKB\\", "Ripple_R", value, RegistryValueKind.DWord);
			}
		}

		public byte Ripple_G
		{
			get
			{
				return Convert.ToByte(Registry.GetValue("HKEY_CURRENT_USER\\Software\\ControlCenter2.0\\LED\\PKB\\", "Ripple_G", "0"));
			}
			set
			{
				Registry.SetValue("HKEY_CURRENT_USER\\Software\\ControlCenter2.0\\LED\\PKB\\", "Ripple_G", value, RegistryValueKind.DWord);
			}
		}

		public byte Ripple_B
		{
			get
			{
				return Convert.ToByte(Registry.GetValue("HKEY_CURRENT_USER\\Software\\ControlCenter2.0\\LED\\PKB\\", "Ripple_B", "0"));
			}
			set
			{
				Registry.SetValue("HKEY_CURRENT_USER\\Software\\ControlCenter2.0\\LED\\PKB\\", "Ripple_B", value, RegistryValueKind.DWord);
			}
		}

		public int Perkey_StaticStatus
		{
			get
			{
				return Convert.ToInt32(Registry.GetValue("HKEY_CURRENT_USER\\Software\\ControlCenter2.0\\LED\\PKB\\", "StaticStatus", "0"));
			}
			set
			{
				Registry.SetValue("HKEY_CURRENT_USER\\Software\\ControlCenter2.0\\LED\\PKB\\", "StaticStatus", value, RegistryValueKind.DWord);
			}
		}

		public int FlexiKey_KB_Enable
		{
			get
			{
				return Convert.ToInt32(Registry.GetValue("HKEY_CURRENT_USER\\Software\\ComboKey\\", "KBEnable", "0"));
			}
			set
			{
				Registry.SetValue("HKEY_CURRENT_USER\\Software\\ComboKey", "KBEnable", value.ToString());
			}
		}

		public int FlexiKey_Mouse_Enable
		{
			get
			{
				return Convert.ToInt32(Registry.GetValue("HKEY_CURRENT_USER\\Software\\ComboKey\\", "MouseEnable", "0"));
			}
			set
			{
				Registry.SetValue("HKEY_CURRENT_USER\\Software\\ComboKey", "MouseEnable", value.ToString());
			}
		}

		public int FlexiAccessStatus
		{
			get
			{
				return Convert.ToInt32(Registry.GetValue("HKEY_CURRENT_USER\\Software\\ControlCenter2.0\\FA", "FlexiAccessStatus", "0"));
			}
			set
			{
				Registry.SetValue("HKEY_CURRENT_USER\\Software\\ControlCenter2.0\\FA", "FlexiAccessStatus", value, RegistryValueKind.DWord);
			}
		}

		public string FA_ClientName
		{
			get
			{
				return Convert.ToString(Registry.GetValue("HKEY_CURRENT_USER\\Software\\ControlCenter2.0\\FA", "ClientName", ""));
			}
			set
			{
				Registry.SetValue("HKEY_CURRENT_USER\\Software\\ControlCenter2.0\\FA", "ClientName", value, RegistryValueKind.String);
			}
		}

		public string FA_Port
		{
			get
			{
				return Convert.ToString(Registry.GetValue("HKEY_CURRENT_USER\\Software\\ControlCenter2.0\\FA", "Port", ""));
			}
			set
			{
				Registry.SetValue("HKEY_CURRENT_USER\\Software\\ControlCenter2.0\\FA", "Port", value, RegistryValueKind.String);
			}
		}

		public string FA_IP
		{
			get
			{
				return Convert.ToString(Registry.GetValue("HKEY_CURRENT_USER\\Software\\ControlCenter2.0\\FA", "IP", ""));
			}
			set
			{
				Registry.SetValue("HKEY_CURRENT_USER\\Software\\ControlCenter2.0\\FA", "IP", value, RegistryValueKind.String);
			}
		}

		public string last_RefreshDate
		{
			get
			{
				return Convert.ToString(Registry.GetValue("HKEY_CURRENT_USER\\Software\\ControlCenter2.0\\BatteryUtility", "RefreshDate", "null"));
			}
			set
			{
				Registry.SetValue("HKEY_CURRENT_USER\\Software\\ControlCenter2.0\\BatteryUtility", "RefreshDate", value, RegistryValueKind.String);
			}
		}

		public int OngoingStatus
		{
			get
			{
				return Convert.ToInt16(Registry.GetValue("HKEY_CURRENT_USER\\Software\\ControlCenter2.0\\BatteryUtility", "OngoingStatus", "0"));
			}
			set
			{
				Registry.SetValue("HKEY_CURRENT_USER\\Software\\ControlCenter2.0\\BatteryUtility", "OngoingStatus", value, RegistryValueKind.DWord);
			}
		}

		public int Refresh_ElapsedTime_ss
		{
			get
			{
				return Convert.ToInt16(Registry.GetValue("HKEY_CURRENT_USER\\Software\\ControlCenter2.0\\BatteryUtility", "Refresh_ElapsedTime_ss", "0"));
			}
			set
			{
				Registry.SetValue("HKEY_CURRENT_USER\\Software\\ControlCenter2.0\\BatteryUtility", "Refresh_ElapsedTime_ss", value, RegistryValueKind.DWord);
			}
		}

		public int Refresh_ElapsedTime_mm
		{
			get
			{
				return Convert.ToInt16(Registry.GetValue("HKEY_CURRENT_USER\\Software\\ControlCenter2.0\\BatteryUtility", "Refresh_ElapsedTime_mm", "0"));
			}
			set
			{
				Registry.SetValue("HKEY_CURRENT_USER\\Software\\ControlCenter2.0\\BatteryUtility", "Refresh_ElapsedTime_mm", value, RegistryValueKind.DWord);
			}
		}

		public int Refresh_ElapsedTime_hh
		{
			get
			{
				return Convert.ToInt16(Registry.GetValue("HKEY_CURRENT_USER\\Software\\ControlCenter2.0\\BatteryUtility", "Refresh_ElapsedTime_hh", "0"));
			}
			set
			{
				Registry.SetValue("HKEY_CURRENT_USER\\Software\\ControlCenter2.0\\BatteryUtility", "Refresh_ElapsedTime_hh", value, RegistryValueKind.DWord);
			}
		}

		public int BAT_log_count
		{
			get
			{
				return Convert.ToInt16(Registry.GetValue("HKEY_CURRENT_USER\\Software\\ControlCenter2.0\\BatteryUtility", "BAT_log_count", "0"));
			}
			set
			{
				Registry.SetValue("HKEY_CURRENT_USER\\Software\\ControlCenter2.0\\BatteryUtility", "BAT_log_count", value, RegistryValueKind.DWord);
			}
		}

		[DllImport("kernel32.dll")]
		private static extern int GetPrivateProfileSection(string lpAppName, byte[] lpszReturnBuffer, int nSize, string lpFileName);

		public void Init()
		{
		}

		public int Support_Page_SystemMonitor()
		{
			return Convert.ToInt32(Registry.GetValue("HKEY_CURRENT_USER\\Software\\ControlCenter2.0\\UI\\", "Support_Page_SystemMonitor", "0"));
		}

		public int Support_Page_LEDDevice()
		{
			return Convert.ToInt32(Registry.GetValue("HKEY_CURRENT_USER\\Software\\ControlCenter2.0\\UI\\", "Support_Page_LEDDevice", "0"));
		}

		public string Check_language()
		{
			string text = "";
			text = Convert.ToString(Registry.GetValue("HKEY_CURRENT_USER\\Software\\ControlCenter3.0\\Fan\\", "language", ""));
			if (text == "")
			{
				text = CultureInfo.CurrentCulture.Name.ToLower();
				WriteLanguage(text);
			}
			if (text.Contains("en"))
			{
				if (text == "en-us")
				{
					Global.Flexikey_LED_Language = 0;
				}
				else
				{
					Global.Flexikey_LED_Language = 1;
				}
				text = "en-us";
			}
			else if (text.Contains("es"))
			{
				text = "es";
				Global.Flexikey_LED_Language = 1;
			}
			else if (text.Contains("de"))
			{
				text = "de";
				Global.Flexikey_LED_Language = 1;
			}
			else if (text.Contains("it"))
			{
				text = "it";
				Global.Flexikey_LED_Language = 1;
			}
			else if (text.Contains("ja"))
			{
				text = "ja";
				Global.Flexikey_LED_Language = 2;
			}
			else if (text.Contains("ko"))
			{
				text = "ko";
				Global.Flexikey_LED_Language = 0;
			}
			else if (text.Contains("zh-cn"))
			{
				text = "zh-cn";
				Global.Flexikey_LED_Language = 0;
			}
			else if (text.Contains("zh-tw"))
			{
				text = "zh-tw";
				Global.Flexikey_LED_Language = 0;
			}
			else if (text.Contains("fr-fr") || text.Contains("zh-fr"))
			{
				text = "fr-fr";
				Global.Flexikey_LED_Language = 1;
			}
			else if (text.Contains("fr-ca") || text.Contains("zh-ca"))
			{
				text = "fr-ca";
				Global.Flexikey_LED_Language = 1;
			}
			else if (text.Contains("pt-br") || text.Contains("zh-br"))
			{
				text = "pt-br";
				Global.Flexikey_LED_Language = 3;
			}
			else if (text.Contains("pt-pt") || text.Contains("zh-pt"))
			{
				text = "pt-pt";
				Global.Flexikey_LED_Language = 1;
			}
			else if (text.Contains("tr-tr") || text.Contains("zh-tr"))
			{
				text = "tr-tr";
				Global.Flexikey_LED_Language = 1;
			}
			else if (text.Contains("th-th") || text.Contains("zh-th"))
			{
				text = "th-th";
				Global.Flexikey_LED_Language = 0;
			}
			else if (text.Contains("vi-vn") || text.Contains("zh-vn"))
			{
				text = "vi-vn";
				Global.Flexikey_LED_Language = 0;
			}
			else if (text.Contains("ru"))
			{
				text = "ru";
				Global.Flexikey_LED_Language = 1;
			}
			else
			{
				text = "en-us";
				Global.Flexikey_LED_Language = 0;
			}
			return text;
		}

		public int KB_language()
		{
			return Convert.ToInt32(Registry.GetValue("HKEY_CURRENT_USER\\Software\\ControlCenter2.0\\UI\\", "KB_language", "0"));
		}

		private void WriteLanguage(string strLang)
		{
			Registry.SetValue("HKEY_CURRENT_USER\\Software\\ControlCenter3.0\\Fan\\", "language", strLang);
		}

		public int GPU_CoreINC_MAX()
		{
			return Convert.ToInt16(Registry.GetValue("HKEY_CURRENT_USER\\Software\\ControlCenter2.0\\GPU", "GPUOCMax", "0"));
		}

		public int GPU_CoreINC_MIN()
		{
			return Convert.ToInt16(Registry.GetValue("HKEY_CURRENT_USER\\Software\\ControlCenter2.0\\GPU", "GPUOCMin", "0"));
		}

		public int GPU_VRAMINC_MAX()
		{
			return Convert.ToInt16(Registry.GetValue("HKEY_CURRENT_USER\\Software\\ControlCenter2.0\\GPU", "MEMOCMax", "0"));
		}

		public int GPU_VRAMINC_MIN()
		{
			return Convert.ToInt16(Registry.GetValue("HKEY_CURRENT_USER\\Software\\ControlCenter2.0\\GPU", "MEMOCMin", "0"));
		}

		public int WMI_6()
		{
			string value = Registry.GetValue("HKEY_CURRENT_USER\\Software\\ControlCenter2.0\\WMI\\", "WMI_6", "0").ToString();
			return Convert.ToInt32(value);
		}

		public int WMI_8()
		{
			string value = Registry.GetValue("HKEY_CURRENT_USER\\Software\\ControlCenter2.0\\WMI\\", "WMI_8", "0").ToString();
			return Convert.ToInt32(value);
		}

		public int WMI_69()
		{
			string value = Registry.GetValue("HKEY_CURRENT_USER\\Software\\ControlCenter2.0\\WMI\\", "WMI_69", "0").ToString();
			return Convert.ToInt32(value);
		}

		public int WMI_70()
		{
			string value = Registry.GetValue("HKEY_CURRENT_USER\\Software\\ControlCenter2.0\\WMI\\", "WMI_70", "0").ToString();
			return Convert.ToInt32(value);
		}

		public int WMI_122()
		{
			string value = Registry.GetValue("HKEY_CURRENT_USER\\Software\\ControlCenter2.0\\WMI\\", "WMI_122", "0").ToString();
			return Convert.ToInt32(value);
		}

		public int Get_GPUSwitchStatus()
		{
			string value = Registry.GetValue("HKEY_CURRENT_USER\\Software\\ControlCenter2.0\\WMI\\", "WMI_84", "0").ToString();
			return Convert.ToInt16(value);
		}

		public int Get_TP()
		{
			string value = Registry.GetValue("HKEY_CURRENT_USER\\Software\\ControlCenter2.0\\WMI\\", "WMI_42", "0").ToString();
			return Convert.ToInt16(value);
		}

		public int Get_CCD()
		{
			string value = Registry.GetValue("HKEY_CURRENT_USER\\Software\\ControlCenter2.0\\WMI\\", "WMI_34", "0").ToString();
			return Convert.ToInt16(value);
		}

		public int Get_LeftWinKey()
		{
			string value = Registry.GetValue("HKEY_CURRENT_USER\\Software\\ControlCenter2.0", "LeftWinKey", "1").ToString();
			return Convert.ToInt32(value);
		}

		public bool Get_DisableAirplane()
		{
			return Convert.ToBoolean(Registry.GetValue("HKEY_CURRENT_USER\\Software\\ControlCenter2.0", "Disable_Airplane", null));
		}

		public bool Get_SupportDocking()
		{
			return Convert.ToBoolean(Registry.GetValue("HKEY_CURRENT_USER\\Software\\ControlCenter2.0", "SupportDocking", null));
		}

		public int Get_DockingStatus()
		{
			string value = Registry.GetValue("HKEY_CURRENT_USER\\Software\\ControlCenter2.0", "DockingStatus", "0").ToString();
			return Convert.ToInt32(value);
		}

		public int Get_Fan_Table_duty(int FanIndex, int DutyIndex)
		{
			string text = Registry.GetValue("HKEY_CURRENT_USER\\Software\\ControlCenter2.0\\EC\\Fan" + FanIndex, "D" + DutyIndex, "null").ToString();
			if (text == "null")
			{
				return 0;
			}
			return Convert.ToInt32(text);
		}

		public void Set_Fan_Table_duty(int FanIndex, int DutyIndex, int value)
		{
			Registry.SetValue("HKEY_CURRENT_USER\\Software\\ControlCenter2.0\\EC\\Fan" + FanIndex, "D" + DutyIndex, value, RegistryValueKind.DWord);
		}

		public int Get_Fan_Table_temp(int FanIndex, int TempIndex)
		{
			string text = Registry.GetValue("HKEY_CURRENT_USER\\Software\\ControlCenter2.0\\EC\\Fan" + FanIndex, "T" + TempIndex, "null").ToString();
			if (text == "null")
			{
				return 0;
			}
			return Convert.ToInt32(text);
		}

		public void Set_Fan_Table_temp(int FanIndex, int TempIndex, int value)
		{
			Registry.SetValue("HKEY_CURRENT_USER\\Software\\ControlCenter2.0\\EC\\Fan" + FanIndex, "T" + TempIndex, value, RegistryValueKind.DWord);
		}

		public int Get_Fan_Table_duty_default(int FanIndex, int DutyIndex)
		{
			string text = Registry.GetValue("HKEY_CURRENT_USER\\Software\\ControlCenter2.0\\EC\\Fan" + FanIndex, "Default_D" + DutyIndex, "null").ToString();
			if (text == "null")
			{
				return 0;
			}
			return Convert.ToInt32(text);
		}

		public int Get_Fan_Table_temp_default(int FanIndex, int TempIndex)
		{
			string text = Registry.GetValue("HKEY_CURRENT_USER\\Software\\ControlCenter2.0\\EC\\Fan" + FanIndex, "Default_T" + TempIndex, "null").ToString();
			if (text == "null")
			{
				return 0;
			}
			return Convert.ToInt32(text);
		}

		public int CPUFan_duty()
		{
			string text = Registry.GetValue("HKEY_CURRENT_USER\\Software\\ControlCenter2.0\\EC\\Fan1", "duty", "0").ToString();
			if (text == "null")
			{
				return 0;
			}
			return Convert.ToInt32(text);
		}

		public int GPUFan_duty()
		{
			string text = Registry.GetValue("HKEY_CURRENT_USER\\Software\\ControlCenter2.0\\EC\\Fan2", "duty", "0").ToString();
			if (text == "null")
			{
				return 0;
			}
			return Convert.ToInt32(text);
		}

		public int GPUFan2_duty()
		{
			string text = Registry.GetValue("HKEY_CURRENT_USER\\Software\\ControlCenter2.0\\EC\\Fan3", "duty", "0").ToString();
			if (text == "null")
			{
				return 0;
			}
			return Convert.ToInt32(text);
		}

		public int CPUFan_rpm()
		{
			string text = Registry.GetValue("HKEY_CURRENT_USER\\Software\\ControlCenter2.0\\EC\\Fan1", "rpm", "0").ToString();
			if (text == "null")
			{
				return 0;
			}
			return Convert.ToInt32(text);
		}

		public int GPUFan_rpm()
		{
			string text = Registry.GetValue("HKEY_CURRENT_USER\\Software\\ControlCenter2.0\\EC\\Fan2", "rpm", "0").ToString();
			if (text == "null")
			{
				return 0;
			}
			return Convert.ToInt32(text);
		}

		public int GPUFan2_rpm()
		{
			string text = Registry.GetValue("HKEY_CURRENT_USER\\Software\\ControlCenter2.0\\EC\\Fan3", "rpm", "0").ToString();
			if (text == "null")
			{
				return 0;
			}
			return Convert.ToInt32(text);
		}

		public int FanMode()
		{
			string text = Registry.GetValue("HKEY_CURRENT_USER\\Software\\ControlCenter2.0\\EC", "FanMode", "0").ToString();
			if (text == "null")
			{
				return 0;
			}
			return Convert.ToInt32(text);
		}

		public int FanOffset()
		{
			string text = Registry.GetValue("HKEY_CURRENT_USER\\Software\\ControlCenter2.0\\EC", "FanOffset", "0").ToString();
			if (text == "null")
			{
				return 0;
			}
			return Convert.ToInt32(text);
		}

		public int FanCount()
		{
			string text = Registry.GetValue("HKEY_CURRENT_USER\\Software\\ControlCenter2.0\\EC", "FanCount", "0").ToString();
			if (text == "null")
			{
				return 0;
			}
			return Convert.ToInt32(text);
		}

		public void LoadCurrentMode()
		{
			int num = (int)Registry.GetValue("HKEY_CURRENT_USER\\Software\\ControlCenter2.0\\wmi", "WMI_96", null);
			if (((num >> 2) & 1) == 1)
			{
				SupportNewMode = true;
			}
			else
			{
				SupportNewMode = false;
			}
			if (SupportNewMode)
			{
				CurrentMode2 = Registry.GetValue("HKEY_CURRENT_USER\\Software\\ControlCenter2.0\\", "CurrentMode2", "entertainment").ToString();
			}
			CurrentMode = Registry.GetValue("HKEY_CURRENT_USER\\Software\\ControlCenter2.0\\", "CurrentMode", "entertainment").ToString();
			RegistryKey registryKey = Registry.CurrentUser.OpenSubKey("Software\\ControlCenter2.0\\" + CurrentMode, writable: false);
			CCD = (int)registryKey.GetValue("CCD");
			TouchPad = (int)Registry.GetValue("HKEY_CURRENT_USER\\Software\\ControlCenter2.0", "TouchPad", null);
			AirplaneMode = (int)registryKey.GetValue("AirplaneMode");
			HeadPhone = (int)registryKey.GetValue("HeadPhone");
			KBSleepTimer = (int)registryKey.GetValue("KBSleepTimer");
			KBSleepTimerOn = ((KBSleepTimer & 0x80000000u).Equals(0L) ? 1 : 0);
			KBSleepTimer &= 268435455;
		}

		public int KBType()
		{
			return Convert.ToInt16(Registry.GetValue("HKEY_CURRENT_USER\\Software\\ControlCenter2.0\\LED", "KBType", "0"));
		}

		public bool SupportSelectBootEffect()
		{
			if (Convert.ToInt32(Registry.GetValue("HKEY_CURRENT_USER\\Software\\ControlCenter2.0\\LED\\", "SupportKBSelectBootEffect", "0")) == 0)
			{
				return false;
			}
			return true;
		}

		public int SelectBootEffect()
		{
			return Convert.ToInt32(Registry.GetValue("HKEY_CURRENT_USER\\Software\\ControlCenter2.0\\LED\\", "KBSelectBootEffect", "0"));
		}

		public void Set_KB_RGB(string part, int R, int G, int B)
		{
			Registry.SetValue("HKEY_CURRENT_USER\\Software\\ControlCenter2.0\\LED\\" + part, "R", R, RegistryValueKind.DWord);
			Registry.SetValue("HKEY_CURRENT_USER\\Software\\ControlCenter2.0\\LED\\" + part, "G", G, RegistryValueKind.DWord);
			Registry.SetValue("HKEY_CURRENT_USER\\Software\\ControlCenter2.0\\LED\\" + part, "B", B, RegistryValueKind.DWord);
		}

		public int Get_KB_R(string part)
		{
			string value = Registry.GetValue("HKEY_CURRENT_USER\\Software\\ControlCenter2.0\\LED" + part, "R", "0").ToString();
			return Convert.ToInt32(value);
		}

		public int Get_KB_G(string part)
		{
			string value = Registry.GetValue("HKEY_CURRENT_USER\\Software\\ControlCenter2.0\\LED" + part, "G", "0").ToString();
			return Convert.ToInt32(value);
		}

		public int Get_KB_B(string part)
		{
			string value = Registry.GetValue("HKEY_CURRENT_USER\\Software\\ControlCenter2.0\\LED" + part, "B", "0").ToString();
			return Convert.ToInt32(value);
		}

		public void Set_Perkey_Static_RGB(string id, byte R, byte G, byte B)
		{
			int num = (R << 16) + (G << 8) + B;
			Registry.SetValue("HKEY_CURRENT_USER\\Software\\ControlCenter2.0\\LED\\PKB\\Static", id, num, RegistryValueKind.DWord);
		}

		public int Get_Perkey_Static_RGB(string id)
		{
			string value = Registry.GetValue("HKEY_CURRENT_USER\\Software\\ControlCenter2.0\\LED\\PKB\\Static", id, "0").ToString();
			return Convert.ToInt32(value);
		}

		public int PerKey_Type()
		{
			return Convert.ToInt16(Registry.GetValue("HKEY_CURRENT_USER\\Software\\ControlCenter2.0\\LED", "PerKey_Type", "0"));
		}

		public string GetTDP()
		{
			return "0";
		}

		public int CalCPUTemp(string CPUTDP, int set_remote)
		{
			double num = 0.0;
			if (CPUTDP == "84W" || CPUTDP == "88W")
			{
				num = ((set_remote <= 60) ? ((double)(set_remote - 1)) : ((double)(set_remote - 12) * 0.33 + 44.0));
			}
			else
			{
				num = CPUTDP switch
				{
					"65W" => (set_remote <= 50) ? ((double)(set_remote - 1)) : ((double)(set_remote - 35) * 0.41 + 43.7), 
					"91W" => (set_remote <= 50) ? ((double)(set_remote - 5)) : ((double)(set_remote - 9) * 0.22 + 43.7), 
					"35W" => (set_remote <= 32) ? ((double)set_remote) : ((double)set_remote * 0.5 + 16.0), 
					"47W" => (set_remote <= 26) ? ((double)set_remote) : ((double)set_remote * 0.5 + 13.0), 
					_ => set_remote, 
				};
			}
			return (int)Math.Round(num, 0);
		}

		public void UpdateWMI12()
		{
			object value = Registry.GetValue("HKEY_CURRENT_USER\\Software\\ControlCenter2.0\\wmi", "WMI_12", "");
			byte[] array = (byte[])value;
			cpu_temp = CalCPUTemp(GetTDP(), array[18]);
			gpu1_temp = array[21];
			gpu2_temp = array[24];
		}

		public int CpuTemp()
		{
			return cpu_temp;
		}

		public int GpuTemp(int num)
		{
			return num switch
			{
				0 => gpu1_temp, 
				1 => gpu2_temp, 
				_ => 0, 
			};
		}
	}
	public class Support_BIT
	{
		public bool OC_CPU = false;

		public bool OC_MEM = false;

		public bool OC_GPU = false;

		public bool _3DHP = false;

		public bool ESS = false;

		public bool Switch_MSHybrid_DGPU = false;

		public bool LightBar = false;

		public bool LOGO = false;

		public bool FanLess = false;

		public bool UWP_PowerMode = false;

		public bool UWP_Flexikey = false;

		public bool UWP_FlexiAccess = false;

		public bool UWP_PerkeyKB = false;

		public bool UWP_RGBKB = false;

		public bool UWP_GPUOC = false;

		public bool UWP_CPUOC = false;

		public bool UWP_FanSetting = false;

		public bool MaxQ = false;

		public byte CustomerID = 0;

		public bool AntiDust_Fan = false;

		public bool FanOffset = true;

		public bool ACPIBridge_Load_Default = false;

		public bool ECUpdate = false;

		public bool TurboFan = false;

		public bool DTT = false;

		public void Init_WMI()
		{
		}
	}
	public class App : Application
	{
		private bool _contentLoaded;

		protected override void OnStartup(StartupEventArgs e)
		{
			if (e.Args != null && e.Args.Length != 0)
			{
				((Application)this).Properties["StartUpPage"] = e.Args[0];
			}
			else
			{
				((Application)this).Properties["StartUpPage"] = 0;
			}
			((Application)this).OnStartup(e);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
		public void InitializeComponent()
		{
			if (!_contentLoaded)
			{
				_contentLoaded = true;
				((Application)this).StartupUri = new Uri("MainWindow.xaml", UriKind.Relative);
				Uri uri = new Uri("/FanSpeedSetting;component/app.xaml", UriKind.Relative);
				Application.LoadComponent((object)this, uri);
			}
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
	public class Global
	{
		public class KB
		{
			public Color all = default;

			public Color left = default;

			public Color mid = default;

			public Color right = default;

			public Color TP = default;

			public Color LOGO = default;

			public Color LightBar = default;

			public int _iKbBrightness = 0;

			public int _iKbStatus = 0;

			public int _iKbMode = 0;

			public int _iKbLeft = 0;

			public int _iKbMid = 0;

			public int _iKbRight = 0;

			public int _iKbTp = 0;

			public int _iVolume = 0;

			public int _iKbLogo = 0;

			public int _iKbAutoLightBar = 0;

			public int _iKbSleepLEDTimer = 0;

			public KB()
			{
				//IL_0006: Unknown result type (might be due to invalid IL or missing references)
				//IL_0012: Unknown result type (might be due to invalid IL or missing references)
				//IL_001e: Unknown result type (might be due to invalid IL or missing references)
				//IL_002a: Unknown result type (might be due to invalid IL or missing references)
				//IL_0036: Unknown result type (might be due to invalid IL or missing references)
				//IL_0042: Unknown result type (might be due to invalid IL or missing references)
				//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			}
		}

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

		public static RWReg RW_REG;

		public static Support_BIT support_bit;

		public static Clevo_MSG clevo_msg;

		public static InsydeDriver insyde;

		public static FAN fan;

		public static byte[] kled_kb_array = new byte[255];

		public static KB kb_color = new KB();

		public static language MultiLang;

		public static RWIni RW_ini;

		public static int Flexikey_LED_Language;
	}
	public class MainWindow : Window, IComponentConnector
	{
		public struct COPYDATASTRUCT
		{
			public int dwData;

			public int cbData;

			public uint lpData;
		}

		public struct COPYDATASTRUCT1
		{
			public int dwData;

			public int cData;

			[MarshalAs(UnmanagedType.LPStr)]
			public string lpData;
		}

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

		private struct ACPI_EVAL_OUTPUT_BUFFER_V1
		{
			private int Signature;

			private int Length;

			private int Count;

			private ACPI_METHOD_ARGUMENT_V1[] Argument;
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

		public readonly BackgroundWorker backgroundWorker1 = new BackgroundWorker();

		private DispatcherTimer SystemMonitor_timer = new DispatcherTimer();

		private loading loadingWindwos = new loading();

		private double _dbRawWidth = 1920.0;

		private double _dbRawHeight = 1080.0;

		private double maxW = 1920.0;

		private double maxH = 1080.0;

		private bool Insyde_DCHU_Ready = true;

		private int cc_WParam;

		private int Clevo_WMI_Command;

		private EventLog outlog;

		private bool load_fail = false;

		internal MainWindow window;

		internal Viewbox VB_main;

		internal Grid _base;

		internal StackPanel SP_page_system_monitor;

		internal Page_system_monitor page_system_monitor;

		internal Grid main_title_icon;

		internal Path title_move2;

		internal Rectangle title_icon;

		internal Image Image_FanSpeedSetting_title_fan_png;

		internal Path title_move;

		internal Rectangle title_icon_Copy;

		internal UserControl_DialogBox UC_DialogBox;

		internal Viewbox VB_Style;

		internal Grid main_windowStyle;

		internal Path title_move_Copy;

		internal CheckBox Check_FullSrceen;

		internal Button BTN_min;

		internal Button BTN_close;

		private bool _contentLoaded;

		[DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
		private static extern bool RtlMoveMemory(byte[] byteArray, uint lpvSource, int cbCopy);

		[DllImport("User32.dll", EntryPoint = "SendMessage")]
		private static extern int SendMessageData(int hWnd, int Msg, int wParam, ref COPYDATASTRUCT lParam);

		[DllImport("user32.dll")]
		private static extern int ShowWindow(int hwnd, int command);

		[DllImport("user32.dll")]
		public static extern int FindWindow(string lpClassName, string lpWindowName);

		[DllImport("user32.dll")]
		public static extern IntPtr SetForegroundWindow(IntPtr hWnd);

		[DllImport("InsydeDCHU.dll")]
		public static extern int GetDCHU_Data_Integer(int command, ref int data);

		[DllImport("InsydeDCHU.dll")]
		public static extern int SetDCHU_Data(int command, byte[] buffer);

		[DllImport("InsydeDCHU.dll")]
		public static extern int GetDCHU_Data_Buffer(int command, ref byte buffer);

		[DllImport("InsydeDCHU.dll")]
		public static extern int ReadAppSettings(int page, int offset, int length, ref byte buffer);

		[DllImport("InsydeDCHU.dll")]
		public static extern int WriteAppSettings(int page, int offset, int length, ref byte buffer);

		[DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
		private static extern IntPtr CreateFile(string filename, FileAccess access, FileShare sharing, IntPtr SecurityAttributes, FileMode mode, FileOptions options, IntPtr template);

		[DllImport("kernel32.dll", SetLastError = true)]
		private static extern bool DeviceIoControl(IntPtr device, uint ctlcode, ref ACPI_HSA_INPUT HsaInput, int inbuffersize, ref ACPI_EVAL_OUTPUT_BUFFER_V1 outbuffer, uint outbufferSize, ref uint bytesreturned, IntPtr overlapped);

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
		private static extern IntPtr CreateEvent(IntPtr lpEventAttributes, bool bManualReset, bool bInitialState, string lpName);

		private void ThreadStartingPoint()
		{
			((DispatcherObject)this).Dispatcher.BeginInvoke((Delegate)(Action)(() =>
			{
				loadingWindwos = new loading();
				((Window)loadingWindwos).Show();
			}), Array.Empty<object>());
			Dispatcher.Run();
		}

		private void CloseWindowSafe(Window w)
		{
			if (((DispatcherObject)w).Dispatcher.CheckAccess())
			{
				w.Close();
			}
			else
			{
				((DispatcherObject)w).Dispatcher.Invoke((DispatcherPriority)9, (Delegate)new ThreadStart(w.Close));
			}
		}

		public MainWindow()
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Expected Obj, but got Unknown
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Expected Obj, but got Unknown
			InitializeComponent();
			Thread thread = new Thread(ThreadStartingPoint);
			thread.SetApartmentState(ApartmentState.STA);
			thread.IsBackground = true;
			thread.Start();
			outlog = new EventLog();
			try
			{
				if (EventLog.Exists("OutLog"))
				{
					outlog.Source = "PowerBIOSServer_Out";
					outlog.Log = "OutLog";
				}
				else
				{
					load_fail = true;
				}
			}
			catch (Exception ex)
			{
				outlog.WriteEntry(ex.Message);
				load_fail = true;
			}
		}

		private void Window_Loaded(object sender, RoutedEventArgs e)
		{
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Expected Obj, but got Unknown
			try
			{
				CheckAppExistOrNot();
				((UIElement)this).Visibility = (Visibility)1;
				Global.RW_REG = new RWReg();
				Global.RW_ini = new RWIni();
				Global.MultiLang = new language();
				LoadMultiLang();
				Global.support_bit = new Support_BIT();
				Global.insyde = new InsydeDriver();
				Global.fan = new FAN();
				outlog.EntryWritten += outlog_EntryWritten;
				outlog.EnableRaisingEvents = true;
				((DispatcherObject)this).Dispatcher.BeginInvoke((Delegate)(Action)(() =>
				{
					CloseWindowSafe((Window)(object)loadingWindwos);
				}), Array.Empty<object>());
			}
			catch
			{
				load_fail = true;
				UC_DialogBox.Show(0, 10);
				((UIElement)this).Visibility = (Visibility)0;
			}
		}

		private void CheckAppExistOrNot()
		{
			string processName = Process.GetCurrentProcess().ProcessName;
			if (Process.GetProcessesByName(processName).GetUpperBound(0) > 0)
			{
				Environment.Exit(Environment.ExitCode);
			}
		}

		private void outlog_EntryWritten(object sender, EntryWrittenEventArgs e)
		{
			((DispatcherObject)this).Dispatcher.BeginInvoke((Delegate)(Action)(() =>
			{
				string[] array = e.Entry.Message.Split(new char[1] { '^' });
				if (array.Length == 1)
				{
					if (array[0] == "OnReady" && Global.support_bit.AntiDust_Fan)
					{
						Global.fan.Read_AntiDust_Status();
						page_system_monitor.UpdateUI_AntiDust_Status();
					}
				}
				else if (array[0] == "Arg001")
				{
					string value = array[1];
					ExecEvent(Convert.ToInt32(value));
				}
				else if (array[0] == "clevofnkey")
				{
					string text = array[1];
					FnKeyEvent(text);
				}
				else if (array[0] == "clevocc30")
				{
					string text2 = array[1];
					CC30Event(text2);
				}
			}), Array.Empty<object>());
		}

		private void ExecEvent(int Event)
		{
			switch (Event)
			{
			case 94:
			case 95:
				Global.fan.Read_AntiDust_Status();
				page_system_monitor.UpdateUI_AntiDust_Status();
				break;
			case 106:
				((ToggleButton)page_system_monitor.RB_FAN_Maxq).IsChecked = true;
				break;
			case 107:
				((ToggleButton)page_system_monitor.RB_FAN_custom).IsChecked = true;
				break;
			case 112:
				((ToggleButton)page_system_monitor.RB_FAN_auto).IsChecked = true;
				break;
			case 143:
				((ToggleButton)page_system_monitor.RB_FAN_max).IsChecked = true;
				break;
			}
		}

		private void FnKeyEvent(string Event)
		{
			if (!(Event == "102"))
			{
				if (Event == "202")
				{
					page_system_monitor.ReadSituationalMode();
				}
			}
			else
			{
				page_system_monitor.LoadMultiLang();
				page_system_monitor.ReadSituationalMode();
				page_system_monitor.UC_FanTable_CPU.LoadMultiLang();
				page_system_monitor.UC_FanTable_GPU1.LoadMultiLang();
				page_system_monitor.UC_FanTable_GPU2.LoadMultiLang();
			}
		}

		private void CC30Event(string Event)
		{
			if (Event == "112")
			{
				page_system_monitor.ReadSituationalMode();
			}
		}

		private void window_ContentRendered(object sender, EventArgs e)
		{
			Load_windowStyle();
			((UIElement)this).Visibility = (Visibility)0;
			((Window)this).Topmost = false;
			if (load_fail)
			{
				CloseWindowSafe((Window)(object)loadingWindwos);
				UC_DialogBox.Show(0, 10);
				return;
			}
			Version version = Application.ResourceAssembly.GetName().Version;
			DebugLog.WriteDbgLog2Outlog("VER:" + version);
			Global.fan.FanAPPVersion_Major = version.Major;
			Global.fan.FanAPPVersion_Minor = version.Minor;
			Global.fan.FanAPPVersion_Build = version.Build;
			Global.fan.FanAPPVersion_Revision = version.Revision;
			if (!Insyde_DCHU_Ready)
			{
				UC_DialogBox.Show(0, 10);
				return;
			}
			Global.insyde.Init_WMI();
			if (!Global.support_bit.UWP_FanSetting)
			{
				UC_DialogBox.Show(0, 10);
				return;
			}
			byte[] array = new byte[4];
			array = Global.insyde.GetAPPData(0, 12, 4);
			if (array[0] == 0)
			{
				Global.support_bit.ACPIBridge_Load_Default = true;
			}
			if (version.Major != array[0] || version.Minor != array[1] || version.Build != array[2] || version.Revision != array[3])
			{
				byte[] data = new byte[4]
				{
					(byte)Global.fan.FanAPPVersion_Major,
					(byte)Global.fan.FanAPPVersion_Minor,
					(byte)Global.fan.FanAPPVersion_Build,
					(byte)Global.fan.FanAPPVersion_Revision
				};
				Global.insyde.SetAPPData(0, 12, 4, data);
			}
			Init_Main_UI();
			LoadSkinColor();
		}

		private void LoadSkinColor()
		{
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Expected Obj, but got Unknown
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Expected Obj, but got Unknown
			//IL_0169: Unknown result type (might be due to invalid IL or missing references)
			//IL_016e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0155: Unknown result type (might be due to invalid IL or missing references)
			//IL_015a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0170: Unknown result type (might be due to invalid IL or missing references)
			//IL_0172: Unknown result type (might be due to invalid IL or missing references)
			//IL_0179: Expected Obj, but got Unknown
			byte[] array = new byte[256];
			array = Global.insyde.GetWMIPackage(17);
			switch ((int)array[2])
			{
			}
			byte b = array[3];
			byte b2 = array[4];
			byte b3 = array[5];
			Color val = ((b != 0 || b2 != 0 || b3 != 0) ? Color.FromArgb(byte.MaxValue, b, b2, b3) : Color.FromArgb(byte.MaxValue, byte.MaxValue, (byte)0, (byte)210));
			Brush fill = (Brush)new SolidColorBrush(val);
			((Shape)title_icon).Fill = fill;
			byte b4 = array[6];
			byte b5 = array[7];
			byte b6 = array[8];
			val = ((b4 != 0 || b5 != 0 || b6 != 0) ? Color.FromArgb(byte.MaxValue, b4, b5, b6) : Color.FromArgb(byte.MaxValue, (byte)0, (byte)168, byte.MaxValue));
			fill = (Brush)new SolidColorBrush(val);
			page_system_monitor.info_GPU.Foreground = fill;
			byte b7 = array[6];
			byte b8 = array[7];
			byte b9 = array[8];
			val = ((b7 != 0 || b8 != 0 || b9 != 0) ? Color.FromArgb(byte.MaxValue, b7, b8, b9) : Color.FromArgb(byte.MaxValue, byte.MaxValue, (byte)0, (byte)210));
			fill = (Brush)new SolidColorBrush(val);
			((Shape)page_system_monitor.system_temperature_layer3).Fill = fill;
		}

		private void LoadMultiLang()
		{
		}

		private void LoadCustomIcon()
		{
		}

		protected override void OnSourceInitialized(EventArgs e)
		{
		}

		private IntPtr WndProc(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
		{
			cc_WParam = wParam.ToInt32();
			if (msg == 74)
			{
				Type type = default(COPYDATASTRUCT).GetType();
				COPYDATASTRUCT cOPYDATASTRUCT = (COPYDATASTRUCT)Marshal.PtrToStructure(lParam, typeof(COPYDATASTRUCT));
				byte[] array = new byte[cOPYDATASTRUCT.cbData];
				RtlMoveMemory(array, cOPYDATASTRUCT.lpData, cOPYDATASTRUCT.cbData);
				Clevo_WMI_Command = cOPYDATASTRUCT.dwData;
				Thread thread = new Thread(ExecMessageCommand);
				thread.Start(array);
			}
			return IntPtr.Zero;
		}

		public void ExecMessageCommand(object a)
		{
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_011c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0121: Unknown result type (might be due to invalid IL or missing references)
			//IL_0143: Unknown result type (might be due to invalid IL or missing references)
			//IL_0148: Unknown result type (might be due to invalid IL or missing references)
			//IL_016a: Unknown result type (might be due to invalid IL or missing references)
			//IL_016f: Unknown result type (might be due to invalid IL or missing references)
			byte[] array = (byte[])a;
			if (cc_WParam == 1)
			{
				return;
			}
			if (cc_WParam == 2)
			{
				if (array.Length < 5)
				{
					Get_Hotkey_Info(Clevo_WMI_Command, array);
				}
				else
				{
					ExecPackage(array);
				}
			}
			else if (cc_WParam == 3)
			{
				Global.kled_kb_array = array;
				Global.kb_color.all = Color.FromRgb(Global.kled_kb_array[30], Global.kled_kb_array[31], Global.kled_kb_array[32]);
				Global.kb_color.left = Color.FromRgb(Global.kled_kb_array[1], Global.kled_kb_array[2], Global.kled_kb_array[3]);
				Global.kb_color.mid = Color.FromRgb(Global.kled_kb_array[4], Global.kled_kb_array[5], Global.kled_kb_array[6]);
				Global.kb_color.right = Color.FromRgb(Global.kled_kb_array[7], Global.kled_kb_array[8], Global.kled_kb_array[9]);
				Global.kb_color.TP = Color.FromRgb(Global.kled_kb_array[10], Global.kled_kb_array[11], Global.kled_kb_array[12]);
				Global.kb_color.LOGO = Color.FromRgb(Global.kled_kb_array[13], Global.kled_kb_array[14], Global.kled_kb_array[15]);
				Global.kb_color.LightBar = Color.FromRgb(Global.kled_kb_array[16], Global.kled_kb_array[17], Global.kled_kb_array[18]);
				Global.kb_color._iKbLeft = Global.kled_kb_array[19];
				Global.kb_color._iKbMid = Global.kled_kb_array[20];
				Global.kb_color._iKbRight = Global.kled_kb_array[21];
				Global.kb_color._iKbTp = Global.kled_kb_array[22];
				Global.kb_color._iKbLogo = Global.kled_kb_array[23];
				Global.kb_color._iKbAutoLightBar = Global.kled_kb_array[24];
				Global.kb_color._iKbStatus = Global.kled_kb_array[25];
				Global.kb_color._iKbBrightness = Global.kled_kb_array[26];
				Global.kb_color._iKbMode = Global.kled_kb_array[27];
				Global.kb_color._iKbSleepLEDTimer = Global.kled_kb_array[28];
			}
			else if (cc_WParam != 4 && cc_WParam != 5)
			{
			}
		}

		public void ExecPackage(object a)
		{
			((DispatcherObject)this).Dispatcher.BeginInvoke((Delegate)(Action)(() =>
			{
				byte[] array = (byte[])a;
				for (int i = 0; i < array.Length; i++)
				{
				}
			}), Array.Empty<object>());
		}

		private void Get_Hotkey_Info(int FuncNumber, object FuncData)
		{
			byte[] array = (byte[])FuncData;
			Update_Event((FuncNumber << 8) | array[0], array[1], array[2], array[3]);
		}

		private void Update_Event(int case_index, byte value1, byte value2, byte value3)
		{
		}

		private void Init_Main_UI()
		{
			page_system_monitor.Init_SystemMonitor_UI();
			Thread.Sleep(1);
			GC.Collect();
			GC.WaitForPendingFinalizers();
		}

		private void BTN_close_Click(object sender, RoutedEventArgs e)
		{
			((Window)this).Close();
		}

		private void BTN_min_Click(object sender, RoutedEventArgs e)
		{
			((Window)this).WindowState = (WindowState)1;
		}

		private void Check_FullSrceen_Click(object sender, RoutedEventArgs e)
		{
			if (((ToggleButton)Check_FullSrceen).IsChecked == true)
			{
				WindowFullSrceen();
			}
			else
			{
				WindowFitSize();
			}
		}

		private void Load_windowStyle()
		{
			double primaryScreenWidth = SystemParameters.PrimaryScreenWidth;
			double primaryScreenHeight = SystemParameters.PrimaryScreenHeight;
			float num = 2560f / (float)primaryScreenWidth;
			float num2 = 1440f / (float)primaryScreenHeight;
			maxW = Math.Round(_dbRawWidth / (double)num, 0);
			maxH = Math.Round(_dbRawHeight / (double)num2, 0);
			((FrameworkElement)this).MaxWidth = maxW;
			((FrameworkElement)this).MaxHeight = maxH;
			((FrameworkElement)VB_main).Width = ((FrameworkElement)this).MaxWidth;
			((FrameworkElement)VB_main).Height = ((FrameworkElement)this).MaxHeight;
			if (Global.RW_REG.window_Width == 0)
			{
				((FrameworkElement)this).Width = ((FrameworkElement)this).MaxWidth;
				((FrameworkElement)this).Height = ((FrameworkElement)this).MaxHeight;
				Global.RW_REG.window_Width = (int)((FrameworkElement)this).Width;
				Global.RW_REG.window_Height = (int)((FrameworkElement)this).Height;
			}
			else
			{
				((FrameworkElement)this).Width = Global.RW_REG.window_Width;
				((FrameworkElement)this).Height = Global.RW_REG.window_Height;
			}
			((FrameworkElement)VB_Style).Width = 500f / num;
			((FrameworkElement)VB_Style).Height = 77f / num2;
			((FrameworkElement)this).MinWidth = ((FrameworkElement)VB_Style).Width;
			((FrameworkElement)this).MinHeight = ((FrameworkElement)VB_Style).Height + 200.0;
			((ToggleButton)Check_FullSrceen).IsChecked = false;
			if (Global.RW_REG.window_FullSrceen == 1)
			{
				((FrameworkElement)this).MaxWidth = double.PositiveInfinity;
				((FrameworkElement)this).MaxHeight = double.PositiveInfinity;
				((FrameworkElement)this).Width = double.NaN;
				((FrameworkElement)this).Height = double.NaN;
				((Window)this).WindowState = (WindowState)2;
				((ToggleButton)Check_FullSrceen).IsChecked = true;
				((FrameworkElement)VB_main).Width = ((FrameworkElement)this).Width;
				((FrameworkElement)VB_main).Height = ((FrameworkElement)this).Height;
			}
			else
			{
				((Window)this).Topmost = false;
			}
			((Window)window).Left = (primaryScreenWidth - ((FrameworkElement)this).Width) / 2.0;
			((Window)window).Top = (primaryScreenHeight - ((FrameworkElement)this).Height) / 2.0;
			if (((Window)window).Left < 0.0)
			{
				((Window)window).Left = 0.0;
			}
			if (((Window)window).Top < 0.0)
			{
				((Window)window).Top = 0.0;
			}
		}

		private void WindowFitSize()
		{
			double primaryScreenWidth = SystemParameters.PrimaryScreenWidth;
			double primaryScreenHeight = SystemParameters.PrimaryScreenHeight;
			float num = 2560f / (float)primaryScreenWidth;
			float num2 = 1440f / (float)primaryScreenHeight;
			((Window)this).WindowState = (WindowState)0;
			((FrameworkElement)this).MaxWidth = maxW;
			((FrameworkElement)this).MaxHeight = maxH;
			((FrameworkElement)VB_main).Width = ((FrameworkElement)this).MaxWidth;
			((FrameworkElement)VB_main).Height = ((FrameworkElement)this).MaxHeight;
			((FrameworkElement)this).Width = Global.RW_REG.window_Width;
			((FrameworkElement)this).Height = Global.RW_REG.window_Height;
			((FrameworkElement)VB_Style).Width = 500f / num;
			((FrameworkElement)VB_Style).Height = 77f / num2;
			((FrameworkElement)this).MinWidth = ((FrameworkElement)VB_Style).Width;
			((FrameworkElement)this).MinHeight = ((FrameworkElement)VB_Style).Height + 200.0;
			if (((Window)window).Left < 0.0)
			{
				((Window)window).Left = 0.0;
			}
			if (((Window)window).Top < 0.0)
			{
				((Window)window).Top = 0.0;
			}
			((ToggleButton)Check_FullSrceen).IsChecked = false;
			Global.RW_REG.window_FullSrceen = 0;
			((Window)this).Topmost = false;
		}

		private void WindowFullSrceen()
		{
			((UIElement)this).Visibility = (Visibility)1;
			((Window)this).WindowState = (WindowState)0;
			((FrameworkElement)this).MaxWidth = double.PositiveInfinity;
			((FrameworkElement)this).MaxHeight = double.PositiveInfinity;
			((Window)this).WindowState = (WindowState)2;
			((UIElement)this).Visibility = (Visibility)0;
			((FrameworkElement)VB_main).Width = ((FrameworkElement)this).Width;
			((FrameworkElement)VB_main).Height = ((FrameworkElement)this).Height;
			((ToggleButton)Check_FullSrceen).IsChecked = true;
			Global.RW_REG.window_FullSrceen = 1;
		}

		private void window_SizeChanged(object sender, SizeChangedEventArgs e)
		{
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Invalid comparison between Unknown and I4
			if (((ToggleButton)Check_FullSrceen).IsChecked != true)
			{
				if ((int)((Window)this).WindowState == 2)
				{
					WindowFullSrceen();
					return;
				}
				Global.RW_REG.window_Width = (int)((FrameworkElement)this).Width;
				Global.RW_REG.window_Height = (int)((FrameworkElement)this).Height;
			}
		}

		private void window_StateChanged(object sender, EventArgs e)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Invalid comparison between Unknown and I4
			if ((int)((Window)this).WindowState == 2)
			{
				Global.RW_REG.window_FullSrceen = 1;
			}
			else
			{
				Global.RW_REG.window_FullSrceen = 0;
			}
		}

		private void title_move_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
		{
			if (((FrameworkElement)this).Width >= maxW - 1.0)
			{
				((FrameworkElement)this).Width = ((FrameworkElement)this).Width - 0.5;
				((FrameworkElement)this).Height = ((FrameworkElement)this).Height - 0.5;
			}
			((Window)this).DragMove();
		}

		private void title_move_MouseMove(object sender, MouseEventArgs e)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Invalid comparison between Unknown and I4
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Invalid comparison between Unknown and I4
			if ((int)e.LeftButton == 1 && (int)((Window)this).WindowState == 2)
			{
				WindowFitSize();
			}
		}

		private void window_Closed(object sender, EventArgs e)
		{
			((DispatcherObject)this).Dispatcher.InvokeShutdown();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
		public void InitializeComponent()
		{
			if (!_contentLoaded)
			{
				_contentLoaded = true;
				Uri uri = new Uri("/FanSpeedSetting;component/mainwindow.xaml", UriKind.Relative);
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
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Expected Obj, but got Unknown
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Expected Obj, but got Unknown
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Expected Obj, but got Unknown
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0100: Expected Obj, but got Unknown
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_0111: Expected Obj, but got Unknown
			//IL_0129: Unknown result type (might be due to invalid IL or missing references)
			//IL_0133: Expected Obj, but got Unknown
			//IL_013a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0144: Expected Obj, but got Unknown
			//IL_0151: Unknown result type (might be due to invalid IL or missing references)
			//IL_015b: Expected Obj, but got Unknown
			//IL_0169: Unknown result type (might be due to invalid IL or missing references)
			//IL_0173: Expected Obj, but got Unknown
			//IL_017b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0185: Expected Obj, but got Unknown
			//IL_018c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0196: Expected Obj, but got Unknown
			//IL_019d: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a7: Expected Obj, but got Unknown
			//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01be: Expected Obj, but got Unknown
			//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d6: Expected Obj, but got Unknown
			//IL_01de: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e8: Expected Obj, but got Unknown
			//IL_0200: Unknown result type (might be due to invalid IL or missing references)
			//IL_020a: Expected Obj, but got Unknown
			//IL_0211: Unknown result type (might be due to invalid IL or missing references)
			//IL_021b: Expected Obj, but got Unknown
			//IL_0222: Unknown result type (might be due to invalid IL or missing references)
			//IL_022c: Expected Obj, but got Unknown
			//IL_0239: Unknown result type (might be due to invalid IL or missing references)
			//IL_0243: Expected Obj, but got Unknown
			//IL_0251: Unknown result type (might be due to invalid IL or missing references)
			//IL_025b: Expected Obj, but got Unknown
			//IL_0260: Unknown result type (might be due to invalid IL or missing references)
			//IL_026a: Expected Obj, but got Unknown
			//IL_0277: Unknown result type (might be due to invalid IL or missing references)
			//IL_0281: Expected Obj, but got Unknown
			//IL_0286: Unknown result type (might be due to invalid IL or missing references)
			//IL_0290: Expected Obj, but got Unknown
			//IL_029d: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a7: Expected Obj, but got Unknown
			//IL_02ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b6: Expected Obj, but got Unknown
			//IL_02c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_02cd: Expected Obj, but got Unknown
			switch (connectionId)
			{
			case 1:
				window = (MainWindow)target;
				((FrameworkElement)window).Loaded += Window_Loaded;
				((Window)window).ContentRendered += window_ContentRendered;
				((Window)window).Closed += window_Closed;
				((FrameworkElement)window).SizeChanged += window_SizeChanged;
				((Window)window).StateChanged += window_StateChanged;
				break;
			case 2:
				VB_main = (Viewbox)target;
				break;
			case 3:
				_base = (Grid)target;
				break;
			case 4:
				SP_page_system_monitor = (StackPanel)target;
				break;
			case 5:
				page_system_monitor = (Page_system_monitor)target;
				break;
			case 6:
				main_title_icon = (Grid)target;
				break;
			case 7:
				title_move2 = (Path)target;
				((UIElement)title_move2).MouseLeftButtonDown += title_move_MouseLeftButtonDown;
				((UIElement)title_move2).MouseMove += title_move_MouseMove;
				break;
			case 8:
				title_icon = (Rectangle)target;
				break;
			case 9:
				Image_FanSpeedSetting_title_fan_png = (Image)target;
				break;
			case 10:
				title_move = (Path)target;
				((UIElement)title_move).MouseLeftButtonDown += title_move_MouseLeftButtonDown;
				((UIElement)title_move).MouseMove += title_move_MouseMove;
				break;
			case 11:
				title_icon_Copy = (Rectangle)target;
				break;
			case 12:
				UC_DialogBox = (UserControl_DialogBox)target;
				break;
			case 13:
				VB_Style = (Viewbox)target;
				break;
			case 14:
				main_windowStyle = (Grid)target;
				break;
			case 15:
				title_move_Copy = (Path)target;
				((UIElement)title_move_Copy).MouseLeftButtonDown += title_move_MouseLeftButtonDown;
				((UIElement)title_move_Copy).MouseMove += title_move_MouseMove;
				break;
			case 16:
				Check_FullSrceen = (CheckBox)target;
				((ButtonBase)Check_FullSrceen).Click += Check_FullSrceen_Click;
				break;
			case 17:
				BTN_min = (Button)target;
				((ButtonBase)BTN_min).Click += BTN_min_Click;
				break;
			case 18:
				BTN_close = (Button)target;
				((ButtonBase)BTN_close).Click += BTN_close_Click;
				break;
			default:
				_contentLoaded = true;
				break;
			}
		}
	}
}
namespace FanSpeedSetting.Properties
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
					ResourceManager resourceManager = new ResourceManager("FanSpeedSetting.Properties.Resources", typeof(Resources).Assembly);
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
	[GeneratedCode("Microsoft.VisualStudio.Editors.SettingsDesigner.SettingsSingleFileGenerator", "15.8.0.0")]
	internal sealed class Settings : ApplicationSettingsBase
	{
		private static Settings defaultInstance = (Settings)(object)SettingsBase.Synchronized((SettingsBase)(object)new Settings());

		public static Settings Default => defaultInstance;
	}
}
namespace FanSpeedSetting.UControl
{
	public class UserControl_DialogBox : UserControl, IComponentConnector
	{
		public delegate void CancelHandler();

		public delegate void OKHandler();

		internal UserControl_DialogBox UC_DialogBox;

		internal Grid DialogBox;

		internal Image Image_dialog_bg_dialog_png;

		internal Image Image_dialog_restart;

		internal Image Image_dialog_warning;

		internal Button BTN_Cancel;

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
			((ContentControl)BTN_OK).Content = Global.MultiLang.Translation("_OK");
			((ContentControl)BTN_Cancel).Content = Global.MultiLang.Translation("_Cancel");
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
				T_Dialog_info.Text = Global.MultiLang.Translation("_MsgCPUOC");
				break;
			case 1:
				T_Dialog_info.Text = Global.MultiLang.Translation("_MsgGPUOC");
				break;
			case 2:
				T_Dialog_info.Text = Global.MultiLang.Translation("_MsgRestart");
				break;
			case 3:
				T_Dialog_info.Text = Global.MultiLang.Translation("_MsgS3");
				break;
			case 4:
				T_Dialog_info.Text = Global.MultiLang.Translation("_MsgS4");
				break;
			case 5:
				T_Dialog_info.Text = Global.MultiLang.Translation("_MsgSignOut");
				break;
			case 6:
				T_Dialog_info.Text = Global.MultiLang.Translation("_MsgACExit");
				((UIElement)BTN_Cancel).Visibility = (Visibility)1;
				((ContentControl)BTN_OK).Content = Global.MultiLang.Translation("_Yes");
				break;
			case 7:
				T_Dialog_info.Text = Global.MultiLang.Translation("_BCancel");
				((ContentControl)BTN_OK).Content = Global.MultiLang.Translation("_Yes");
				((ContentControl)BTN_Cancel).Content = Global.MultiLang.Translation("_No");
				break;
			case 8:
				T_Dialog_info.Text = Global.MultiLang.Translation("_MsgACKeep");
				((UIElement)BTN_Cancel).Visibility = (Visibility)1;
				((ContentControl)BTN_OK).Content = Global.MultiLang.Translation("_Yes");
				break;
			case 9:
				T_Dialog_info.Text = Global.MultiLang.Translation("_BFinishExit");
				((ContentControl)BTN_OK).Content = Global.MultiLang.Translation("_Yes");
				((ContentControl)BTN_Cancel).Content = Global.MultiLang.Translation("_No");
				break;
			case 10:
				T_Dialog_info.Text = "This machine does not support.";
				((UIElement)BTN_Cancel).Visibility = (Visibility)1;
				((UIElement)BTN_OK).Visibility = (Visibility)1;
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
				Uri uri = new Uri("/FanSpeedSetting;component/ucontrol/usercontrol_dialogbox.xaml", UriKind.Relative);
				Application.LoadComponent((object)this, uri);
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
		[EditorBrowsable(EditorBrowsableState.Never)]
		void IComponentConnector.Connect(int connectionId, object target)
		{
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Expected Obj, but got Unknown
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Expected Obj, but got Unknown
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Expected Obj, but got Unknown
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Expected Obj, but got Unknown
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Expected Obj, but got Unknown
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Expected Obj, but got Unknown
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Expected Obj, but got Unknown
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Expected Obj, but got Unknown
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Expected Obj, but got Unknown
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Expected Obj, but got Unknown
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
				T_Dialog_info = (TextBlock)target;
				break;
			case 8:
				BTN_OK = (Button)target;
				((ButtonBase)BTN_OK).Click += BTN_OK_Click;
				break;
			default:
				_contentLoaded = true;
				break;
			}
		}
	}
	public class UserControl_FAN : UserControl, IComponentConnector
	{
		private int _value = 0;

		private bool _AntiDustMode = false;

		private Timer FanAngle_timer = new Timer();

		private int angle = 0;

		private int now_angle_lange = 360;

		private double angle_antidust = 360.0;

		private double now_angle_lange_antidust = 0.0;

		private int p = 0;

		internal UserControl_FAN userControl;

		internal Rectangle R_FanLayer2;

		internal Rectangle R_FanLayer3;

		internal Rectangle R_FanLayer2_AntiDustMode2;

		private bool _contentLoaded;

		public int Value
		{
			get
			{
				return _value;
			}
			set
			{
				if (_value != value)
				{
					_value = value;
					Fanpercent(value);
				}
			}
		}

		public bool AntiDustMode
		{
			get
			{
				return _AntiDustMode;
			}
			set
			{
				_AntiDustMode = value;
				if (_AntiDustMode)
				{
					((Control)this).FontSize = 360.0;
					angle = 0;
					angle_antidust = 360.0;
					((UIElement)R_FanLayer2).Visibility = (Visibility)1;
					((UIElement)R_FanLayer2_AntiDustMode2).Visibility = (Visibility)0;
				}
				else
				{
					((UIElement)R_FanLayer2).Visibility = (Visibility)0;
					((UIElement)R_FanLayer2_AntiDustMode2).Visibility = (Visibility)1;
					((Shape)R_FanLayer3).StrokeDashOffset = 360.0;
				}
			}
		}

		private void UserControl_Loaded(object sender, RoutedEventArgs e)
		{
			AntiDustMode = false;
		}

		public UserControl_FAN()
		{
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Expected Obj, but got Unknown
			InitializeComponent();
			FanAngle_timer.Interval = 50;
			FanAngle_timer.Tick += FanAngle_timer_Tick;
			((Control)this).FontSize = 360.0;
		}

		private void FanAngle_timer_Tick(object sender, EventArgs e)
		{
			((DispatcherObject)this).Dispatcher.BeginInvoke((Delegate)(Action)(() =>
			{
				if (!AntiDustMode)
				{
					angle += now_angle_lange;
					((Control)this).FontSize = angle;
					if (angle >= 360)
					{
						angle = now_angle_lange;
					}
				}
				else
				{
					angle_antidust -= now_angle_lange;
					((Shape)R_FanLayer3).StrokeDashOffset = angle_antidust;
					if (angle_antidust <= 0.0)
					{
						angle_antidust = 360.0 - angle_antidust;
					}
				}
			}), Array.Empty<object>());
		}

		public void Fanpercent(int percent)
		{
			p = percent / 2;
			if (percent == 0)
			{
				FanAngle_timer.Stop();
				return;
			}
			FanAngle_timer.Start();
			if (percent > 1 && (double)percent <= 12.5)
			{
				now_angle_lange = 2;
			}
			else if ((double)percent > 12.5 && percent <= 25)
			{
				now_angle_lange = 10;
			}
			else if (percent > 25 && (double)percent <= 37.5)
			{
				now_angle_lange = 18;
			}
			else if ((double)percent > 37.5 && percent <= 50)
			{
				now_angle_lange = 36;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
		public void InitializeComponent()
		{
			if (!_contentLoaded)
			{
				_contentLoaded = true;
				Uri uri = new Uri("/FanSpeedSetting;component/ucontrol/usercontrol_fan.xaml", UriKind.Relative);
				Application.LoadComponent((object)this, uri);
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
		[EditorBrowsable(EditorBrowsableState.Never)]
		void IComponentConnector.Connect(int connectionId, object target)
		{
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Expected Obj, but got Unknown
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Expected Obj, but got Unknown
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Expected Obj, but got Unknown
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Expected Obj, but got Unknown
			switch (connectionId)
			{
			case 1:
				userControl = (UserControl_FAN)target;
				((FrameworkElement)userControl).Loaded += UserControl_Loaded;
				break;
			case 2:
				R_FanLayer2 = (Rectangle)target;
				break;
			case 3:
				R_FanLayer3 = (Rectangle)target;
				break;
			case 4:
				R_FanLayer2_AntiDustMode2 = (Rectangle)target;
				break;
			default:
				_contentLoaded = true;
				break;
			}
		}
	}
	public class UserControl_FanTable2 : UserControl, IComponentConnector
	{
		public delegate void FocusHandler();

		public struct FanArgs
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

		private bool T2_move = false;

		private bool T3_move = false;

		private int select_T = 0;

		private FanArgs Currentfan = default;

		internal UserControl_FanTable2 userControl;

		internal TextBlock textBlock;

		internal TextBlock textBlock_Copy;

		internal TextBlock textBlock_Copy1;

		internal TextBlock textBlock_Copy2;

		internal TextBlock textBlock_Copy3;

		internal TextBlock textBlock_Copy4;

		internal TextBlock textBlock_Copy5;

		internal TextBlock textBlock_Copy6;

		internal TextBlock textBlock_Copy7;

		internal TextBlock textBlock_Copy8;

		internal TextBlock textBlock_Copy9;

		internal TextBlock textBlock_Copy10;

		internal TextBlock textBlock_Copy11;

		internal TextBlock textBlock_Copy12;

		internal TextBlock textBlock_Copy13;

		internal TextBlock textBlock_Copy14;

		internal TextBlock textBlock_Copy15;

		internal TextBlock textBlock_Copy16;

		internal TextBlock textBlock_Copy17;

		internal TextBlock textBlock_Copy18;

		internal TextBlock textBlock_Copy19;

		internal TextBlock textBlock_Copy20;

		internal TextBlock textBlock_Copy21;

		internal Path R12;

		internal Path R23;

		internal Path R34;

		internal Rectangle R_layer;

		internal Grid T1_point;

		internal Ellipse T1;

		internal Grid T4_point;

		internal Ellipse T4;

		internal Grid T2_point;

		internal Ellipse T2;

		internal Grid T3_point;

		internal Ellipse T3;

		internal StackPanel SP_Text;

		internal TextBlock T_fan_Copy;

		internal TextBlock T_fan;

		internal TextBlock T_fan_Copy1;

		internal TextBlock T_temp_Copy1;

		internal TextBlock T_temp;

		internal TextBlock T_temp_Copy2;

		private bool _contentLoaded;

		public event FocusHandler FocusFanTableEvent;

		public UserControl_FanTable2()
		{
			InitializeComponent();
		}

		private void UserControl_Loaded(object sender, RoutedEventArgs e)
		{
			LoadMultiLang();
		}

		public void LoadMultiLang()
		{
			Global.MultiLang.Load_language();
			T_fan_Copy.Text = Global.MultiLang.Translation("_Fan");
			textBlock_Copy18.Text = Global.MultiLang.Translation("_Fan");
			T_temp_Copy1.Text = Global.MultiLang.Translation("_Temperature");
			textBlock_Copy19.Text = Global.MultiLang.Translation("_Temperature") + "(°C)";
			((FrameworkElement)T1).ToolTip = T_fan_Copy.Text + " = " + Currentfan.D1 + "%\n" + T_temp_Copy1.Text + " = " + Currentfan.T1 + " °C";
			((FrameworkElement)T2).ToolTip = T_fan_Copy.Text + " = " + Currentfan.D2 + "%\n" + T_temp_Copy1.Text + " = " + Currentfan.T2 + " °C";
			((FrameworkElement)T3).ToolTip = T_fan_Copy.Text + " = " + Currentfan.D3 + "%\n" + T_temp_Copy1.Text + " = " + Currentfan.T3 + " °C";
			((FrameworkElement)T4).ToolTip = T_fan_Copy.Text + " = " + Currentfan.D4 + "%\n" + T_temp_Copy1.Text + " = " + Currentfan.T4 + " °C";
		}

		public void Init(Global.FanArgs FanTable)
		{
			string text = string.Empty;
			int num = FanTable.D1;
			int num2 = FanTable.T1;
			int num3 = FanTable.D2;
			int num4 = FanTable.T2;
			int num5 = FanTable.D3;
			int num6 = FanTable.T3;
			int num7 = FanTable.D4;
			int num8 = FanTable.T4;
			if (0 >= num || num >= num3 || num3 >= num5 || num5 >= num7 || num7 > 100)
			{
				text += $"The Fan{FanTable} duty value ERROR!\n";
			}
			if (0 >= num2 || num2 >= num4 || num4 >= num6 || num6 >= num8 || num8 > 100)
			{
				text += $"The Fan{FanTable} temp value ERROR!";
			}
			if (text != string.Empty)
			{
				text += "\n";
				text += "Control Center will set the legal value!";
				num = 50;
				num3 = 60;
				num5 = 70;
				num7 = 100;
				num2 = 40;
				num4 = 60;
				num6 = 80;
				num8 = 100;
			}
			Update_T1_UI(num, num2);
			Update_T2_UI(num3, num4);
			Update_T3_UI(num5, num6);
			Update_T4_UI(num7, num8);
		}

		private void R_layer_MouseMove(object sender, MouseEventArgs e)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Invalid comparison between Unknown and I4
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0267: Unknown result type (might be due to invalid IL or missing references)
			//IL_026c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_02be: Unknown result type (might be due to invalid IL or missing references)
			//IL_0292: Unknown result type (might be due to invalid IL or missing references)
			//IL_0297: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			//IL_012c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0131: Unknown result type (might be due to invalid IL or missing references)
			//IL_02da: Unknown result type (might be due to invalid IL or missing references)
			//IL_02df: Unknown result type (might be due to invalid IL or missing references)
			//IL_030a: Unknown result type (might be due to invalid IL or missing references)
			//IL_030f: Unknown result type (might be due to invalid IL or missing references)
			//IL_017e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0183: Unknown result type (might be due to invalid IL or missing references)
			//IL_0157: Unknown result type (might be due to invalid IL or missing references)
			//IL_015c: Unknown result type (might be due to invalid IL or missing references)
			//IL_035c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0361: Unknown result type (might be due to invalid IL or missing references)
			//IL_0335: Unknown result type (might be due to invalid IL or missing references)
			//IL_033a: Unknown result type (might be due to invalid IL or missing references)
			//IL_019f: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_037d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0382: Unknown result type (might be due to invalid IL or missing references)
			if ((int)e.LeftButton == 0)
			{
				T2_move = false;
				T3_move = false;
				return;
			}
			Point position = e.GetPosition((IInputElement)(object)R_layer);
			double num = Math.Floor(position.X);
			position = e.GetPosition((IInputElement)(object)R_layer);
			double num2 = Math.Floor(position.Y);
			Thickness val = default;
			val.Left = num;
			val.Top = num2;
			Thickness margin;
			if (T2_move)
			{
				margin = ((FrameworkElement)T3_point).Margin;
				if (num >= margin.Left - 7.0)
				{
					margin = ((FrameworkElement)T3_point).Margin;
					val.Left = margin.Left - 7.0;
				}
				else
				{
					margin = ((FrameworkElement)T1_point).Margin;
					if (num <= margin.Left)
					{
						margin = ((FrameworkElement)T1_point).Margin;
						val.Left = margin.Left + 7.0;
					}
					else
					{
						val.Left = num;
					}
				}
				margin = ((FrameworkElement)T3_point).Margin;
				if (num2 >= margin.Top - 3.0)
				{
					margin = ((FrameworkElement)T3_point).Margin;
					val.Top = margin.Top - 3.0;
				}
				else
				{
					margin = ((FrameworkElement)T1_point).Margin;
					if (num2 <= margin.Top)
					{
						margin = ((FrameworkElement)T1_point).Margin;
						val.Top = margin.Top + 3.0;
					}
					else
					{
						val.Top = num2;
					}
				}
				T_temp.Text = (Math.Ceiling(val.Left / 7.0) + 35.0).ToString();
				T_fan.Text = Math.Ceiling(val.Top / 3.0).ToString();
				Update_T2_UI(Convert.ToInt16(T_fan.Text), Convert.ToInt16(T_temp.Text));
			}
			if (!T3_move)
			{
				return;
			}
			margin = ((FrameworkElement)T4_point).Margin;
			if (num >= margin.Left - 7.0)
			{
				margin = ((FrameworkElement)T4_point).Margin;
				val.Left = margin.Left - 7.0;
			}
			else
			{
				margin = ((FrameworkElement)T2_point).Margin;
				if (num <= margin.Left)
				{
					margin = ((FrameworkElement)T2_point).Margin;
					val.Left = margin.Left + 7.0;
				}
				else
				{
					val.Left = num;
				}
			}
			margin = ((FrameworkElement)T4_point).Margin;
			if (num2 >= margin.Top - 3.0)
			{
				margin = ((FrameworkElement)T4_point).Margin;
				val.Top = margin.Top - 6.0;
			}
			else
			{
				margin = ((FrameworkElement)T2_point).Margin;
				if (num2 <= margin.Top)
				{
					margin = ((FrameworkElement)T2_point).Margin;
					val.Top = margin.Top + 3.0;
				}
				else
				{
					val.Top = num2;
				}
			}
			T_temp.Text = (Math.Ceiling(val.Left / 7.0) + 35.0).ToString();
			T_fan.Text = Math.Ceiling(val.Top / 3.0).ToString();
			Update_T3_UI(Convert.ToInt16(T_fan.Text), Convert.ToInt16(T_temp.Text));
		}

		private void Update_T1_UI(int Fan, int temp)
		{
			//IL_0003: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_0115: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			Thickness margin = default;
			Currentfan.D1 = (byte)Fan;
			Currentfan.T1 = (byte)temp;
			((FrameworkElement)T1).ToolTip = T_fan_Copy.Text + " = " + Fan + "%\n" + T_temp_Copy1.Text + " = " + temp + " °C";
			margin.Left = (temp - 35) * 7;
			margin.Top = Fan * 3;
			margin.Bottom = -20.0;
			margin.Right = -20.0;
			((FrameworkElement)T1_point).Margin = margin;
			Thickness margin2 = ((FrameworkElement)T2_point).Margin;
			double left = margin2.Left;
			margin2 = ((FrameworkElement)T1_point).Margin;
			double width = left - margin2.Left;
			margin2 = ((FrameworkElement)T2_point).Margin;
			double top = margin2.Top;
			margin2 = ((FrameworkElement)T1_point).Margin;
			double height = top - margin2.Top;
			((FrameworkElement)R12).Width = width;
			((FrameworkElement)R12).Height = height;
		}

		private void Update_T2_UI(int Fan, int temp)
		{
			//IL_0003: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_0115: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0144: Unknown result type (might be due to invalid IL or missing references)
			//IL_0149: Unknown result type (might be due to invalid IL or missing references)
			//IL_0157: Unknown result type (might be due to invalid IL or missing references)
			//IL_015c: Unknown result type (might be due to invalid IL or missing references)
			//IL_016c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0171: Unknown result type (might be due to invalid IL or missing references)
			//IL_017f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0184: Unknown result type (might be due to invalid IL or missing references)
			Thickness margin = default;
			Currentfan.D2 = (byte)Fan;
			Currentfan.T2 = (byte)temp;
			((FrameworkElement)T2).ToolTip = T_fan_Copy.Text + " = " + Fan + "%\n" + T_temp_Copy1.Text + " = " + temp + " °C";
			margin.Left = (temp - 35) * 7;
			margin.Top = Fan * 3;
			margin.Bottom = -20.0;
			margin.Right = -20.0;
			((FrameworkElement)T2_point).Margin = margin;
			Thickness margin2 = ((FrameworkElement)T2_point).Margin;
			double left = margin2.Left;
			margin2 = ((FrameworkElement)T1_point).Margin;
			double width = left - margin2.Left;
			margin2 = ((FrameworkElement)T2_point).Margin;
			double top = margin2.Top;
			margin2 = ((FrameworkElement)T1_point).Margin;
			double height = top - margin2.Top;
			((FrameworkElement)R12).Width = width;
			((FrameworkElement)R12).Height = height;
			margin2 = ((FrameworkElement)T3_point).Margin;
			double left2 = margin2.Left;
			margin2 = ((FrameworkElement)T2_point).Margin;
			width = left2 - margin2.Left;
			margin2 = ((FrameworkElement)T3_point).Margin;
			double top2 = margin2.Top;
			margin2 = ((FrameworkElement)T2_point).Margin;
			height = top2 - margin2.Top;
			((FrameworkElement)R23).Width = width;
			((FrameworkElement)R23).Height = height;
		}

		private void Update_T3_UI(int Fan, int temp)
		{
			//IL_0003: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_0115: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0144: Unknown result type (might be due to invalid IL or missing references)
			//IL_0149: Unknown result type (might be due to invalid IL or missing references)
			//IL_0157: Unknown result type (might be due to invalid IL or missing references)
			//IL_015c: Unknown result type (might be due to invalid IL or missing references)
			//IL_016c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0171: Unknown result type (might be due to invalid IL or missing references)
			//IL_017f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0184: Unknown result type (might be due to invalid IL or missing references)
			Thickness margin = default;
			Currentfan.D3 = (byte)Fan;
			Currentfan.T3 = (byte)temp;
			((FrameworkElement)T3).ToolTip = T_fan_Copy.Text + " = " + Fan + "%\n" + T_temp_Copy1.Text + " = " + temp + " °C";
			margin.Left = (temp - 35) * 7;
			margin.Top = Fan * 3;
			margin.Bottom = -20.0;
			margin.Right = -20.0;
			((FrameworkElement)T3_point).Margin = margin;
			Thickness margin2 = ((FrameworkElement)T3_point).Margin;
			double left = margin2.Left;
			margin2 = ((FrameworkElement)T2_point).Margin;
			double width = left - margin2.Left;
			margin2 = ((FrameworkElement)T3_point).Margin;
			double top = margin2.Top;
			margin2 = ((FrameworkElement)T2_point).Margin;
			double height = top - margin2.Top;
			((FrameworkElement)R23).Width = width;
			((FrameworkElement)R23).Height = height;
			margin2 = ((FrameworkElement)T4_point).Margin;
			double left2 = margin2.Left;
			margin2 = ((FrameworkElement)T3_point).Margin;
			width = left2 - margin2.Left;
			margin2 = ((FrameworkElement)T4_point).Margin;
			double top2 = margin2.Top;
			margin2 = ((FrameworkElement)T3_point).Margin;
			height = top2 - margin2.Top;
			((FrameworkElement)R34).Width = width;
			((FrameworkElement)R34).Height = height;
		}

		private void Update_T4_UI(int Fan, int temp)
		{
			//IL_0003: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_0115: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			Thickness margin = default;
			Currentfan.D4 = (byte)Fan;
			Currentfan.T4 = (byte)temp;
			((FrameworkElement)T4).ToolTip = T_fan_Copy.Text + " = " + Fan + "%\n" + T_temp_Copy1.Text + " = " + temp + " °C";
			margin.Left = (temp - 35) * 7;
			margin.Top = Fan * 3;
			margin.Bottom = -20.0;
			margin.Right = -20.0;
			((FrameworkElement)T4_point).Margin = margin;
			Thickness margin2 = ((FrameworkElement)T4_point).Margin;
			double left = margin2.Left;
			margin2 = ((FrameworkElement)T3_point).Margin;
			double width = left - margin2.Left;
			margin2 = ((FrameworkElement)T4_point).Margin;
			double top = margin2.Top;
			margin2 = ((FrameworkElement)T3_point).Margin;
			double height = top - margin2.Top;
			((FrameworkElement)R34).Width = width;
			((FrameworkElement)R34).Height = height;
		}

		private void Update_Default_UI(int Duty2, int Duty3, int Temp2, int Temp3)
		{
			//IL_0003: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_019a: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0211: Unknown result type (might be due to invalid IL or missing references)
			//IL_0216: Unknown result type (might be due to invalid IL or missing references)
			//IL_0224: Unknown result type (might be due to invalid IL or missing references)
			//IL_0229: Unknown result type (might be due to invalid IL or missing references)
			//IL_0239: Unknown result type (might be due to invalid IL or missing references)
			//IL_023e: Unknown result type (might be due to invalid IL or missing references)
			//IL_024c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0251: Unknown result type (might be due to invalid IL or missing references)
			//IL_027b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0280: Unknown result type (might be due to invalid IL or missing references)
			//IL_028e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0293: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_02bb: Unknown result type (might be due to invalid IL or missing references)
			Thickness margin = default;
			Currentfan.D2 = (byte)Duty2;
			Currentfan.T2 = (byte)Temp2;
			((FrameworkElement)T2).ToolTip = T_fan_Copy.Text + " = " + Duty2 + "%\n" + T_temp_Copy1.Text + " = " + Temp2 + " °C";
			margin.Left = (Temp2 - 35) * 7;
			margin.Top = Duty2 * 3;
			margin.Bottom = -20.0;
			margin.Right = -20.0;
			((FrameworkElement)T2_point).Margin = margin;
			Currentfan.D3 = (byte)Duty3;
			Currentfan.T3 = (byte)Temp3;
			((FrameworkElement)T3).ToolTip = T_fan_Copy.Text + " = " + Duty3 + "%\n" + T_temp_Copy1.Text + " = " + Temp3 + " °C";
			margin.Left = (Temp3 - 35) * 7;
			margin.Top = Duty3 * 3;
			margin.Bottom = -20.0;
			margin.Right = -20.0;
			((FrameworkElement)T3_point).Margin = margin;
			Thickness margin2 = ((FrameworkElement)T2_point).Margin;
			double left = margin2.Left;
			margin2 = ((FrameworkElement)T1_point).Margin;
			double width = left - margin2.Left;
			margin2 = ((FrameworkElement)T2_point).Margin;
			double top = margin2.Top;
			margin2 = ((FrameworkElement)T1_point).Margin;
			double height = top - margin2.Top;
			((FrameworkElement)R12).Width = width;
			((FrameworkElement)R12).Height = height;
			margin2 = ((FrameworkElement)T3_point).Margin;
			double left2 = margin2.Left;
			margin2 = ((FrameworkElement)T2_point).Margin;
			width = left2 - margin2.Left;
			margin2 = ((FrameworkElement)T3_point).Margin;
			double top2 = margin2.Top;
			margin2 = ((FrameworkElement)T2_point).Margin;
			height = top2 - margin2.Top;
			((FrameworkElement)R23).Width = width;
			((FrameworkElement)R23).Height = height;
			margin2 = ((FrameworkElement)T4_point).Margin;
			double left3 = margin2.Left;
			margin2 = ((FrameworkElement)T3_point).Margin;
			width = left3 - margin2.Left;
			margin2 = ((FrameworkElement)T4_point).Margin;
			double top3 = margin2.Top;
			margin2 = ((FrameworkElement)T3_point).Margin;
			height = top3 - margin2.Top;
			((FrameworkElement)R34).Width = width;
			((FrameworkElement)R34).Height = height;
		}

		private void T2_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
		{
			FocusFanTableEvent();
			T2_move = true;
			T3_move = false;
			change_select_T(2);
			((FrameworkElement)userControl).Tag = "1";
		}

		private void T3_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
		{
			FocusFanTableEvent();
			T2_move = false;
			T3_move = true;
			change_select_T(3);
			((FrameworkElement)userControl).Tag = "1";
		}

		public void change_select_T(int T)
		{
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Expected Obj, but got Unknown
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Expected Obj, but got Unknown
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0120: Unknown result type (might be due to invalid IL or missing references)
			//IL_0125: Unknown result type (might be due to invalid IL or missing references)
			//IL_0183: Unknown result type (might be due to invalid IL or missing references)
			//IL_0188: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
			select_T = T;
			Color val = Color.FromArgb(byte.MaxValue, (byte)160, (byte)160, (byte)160);
			Brush stroke = (Brush)new SolidColorBrush(val);
			((Shape)T2).Stroke = stroke;
			((Shape)T3).Stroke = stroke;
			((Shape)T2).StrokeThickness = 2.0;
			((Shape)T3).StrokeThickness = 2.0;
			T_temp.Text = "";
			T_fan.Text = "";
			val = Color.FromArgb(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue);
			stroke = (Brush)new SolidColorBrush(val);
			Thickness margin;
			if (T == 2)
			{
				((Shape)T2).Stroke = stroke;
				((Shape)T2).StrokeThickness = 4.0;
				margin = ((FrameworkElement)T2_point).Margin;
				double num = margin.Left / 7.0 + 35.0;
				T_temp.Text = num.ToString();
				margin = ((FrameworkElement)T2_point).Margin;
				num = margin.Top / 3.0;
				T_fan.Text = num.ToString();
			}
			if (T == 3)
			{
				((Shape)T3).Stroke = stroke;
				((Shape)T3).StrokeThickness = 4.0;
				margin = ((FrameworkElement)T3_point).Margin;
				double num2 = margin.Left / 7.0 + 35.0;
				T_temp.Text = num2.ToString();
				margin = ((FrameworkElement)T3_point).Margin;
				num2 = margin.Top / 3.0;
				T_fan.Text = num2.ToString();
			}
		}

		private void userControl_IsEnabledChanged(object sender, DependencyPropertyChangedEventArgs e)
		{
			if (((UIElement)userControl).IsEnabled)
			{
				((Shape)R12).StrokeThickness = 6.0;
				((Shape)R23).StrokeThickness = 6.0;
				((Shape)R34).StrokeThickness = 6.0;
			}
			else
			{
				((Shape)R12).StrokeThickness = 3.0;
				((Shape)R23).StrokeThickness = 3.0;
				((Shape)R34).StrokeThickness = 3.0;
			}
		}

		public void Save_FanTable(int FanTableIndex)
		{
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			((FrameworkElement)userControl).Tag = "0";
			Thickness margin = ((FrameworkElement)T2_point).Margin;
			double num = margin.Top / 3.0;
			margin = ((FrameworkElement)T3_point).Margin;
			double num2 = margin.Top / 3.0;
			margin = ((FrameworkElement)T2_point).Margin;
			double num3 = margin.Left / 7.0 + 35.0;
			margin = ((FrameworkElement)T3_point).Margin;
			double num4 = margin.Left / 7.0 + 35.0;
			switch (FanTableIndex)
			{
			case 1:
				Global.fan.Fan_CPU.D2 = (byte)num;
				Global.fan.Fan_CPU.D3 = (byte)num2;
				Global.fan.Fan_CPU.T2 = (byte)num3;
				Global.fan.Fan_CPU.T3 = (byte)num4;
				break;
			case 2:
				Global.fan.Fan_GPU1.D2 = (byte)num;
				Global.fan.Fan_GPU1.D3 = (byte)num2;
				Global.fan.Fan_GPU1.T2 = (byte)num3;
				Global.fan.Fan_GPU1.T3 = (byte)num4;
				break;
			case 3:
				Global.fan.Fan_GPU2.D2 = (byte)num;
				Global.fan.Fan_GPU2.D3 = (byte)num2;
				Global.fan.Fan_GPU2.T2 = (byte)num3;
				Global.fan.Fan_GPU2.T3 = (byte)num4;
				break;
			}
		}

		public void Set_defult_FanTable(int FanTableIndex)
		{
			((FrameworkElement)userControl).Tag = "0";
			switch (FanTableIndex)
			{
			case 1:
				Global.fan.Fan_CPU.D2 = Global.fan.Fan_CPU.D2_Default;
				Global.fan.Fan_CPU.D3 = Global.fan.Fan_CPU.D3_Default;
				Global.fan.Fan_CPU.T2 = Global.fan.Fan_CPU.T2_Default;
				Global.fan.Fan_CPU.T3 = Global.fan.Fan_CPU.T3_Default;
				Update_Default_UI(Global.fan.Fan_CPU.D2, Global.fan.Fan_CPU.D3, Global.fan.Fan_CPU.T2, Global.fan.Fan_CPU.T3);
				break;
			case 2:
				Global.fan.Fan_GPU1.D2 = Global.fan.Fan_GPU1.D2_Default;
				Global.fan.Fan_GPU1.D3 = Global.fan.Fan_GPU1.D3_Default;
				Global.fan.Fan_GPU1.T2 = Global.fan.Fan_GPU1.T2_Default;
				Global.fan.Fan_GPU1.T3 = Global.fan.Fan_GPU1.T3_Default;
				Update_Default_UI(Global.fan.Fan_GPU1.D2, Global.fan.Fan_GPU1.D3, Global.fan.Fan_GPU1.T2, Global.fan.Fan_GPU1.T3);
				break;
			case 3:
				Global.fan.Fan_GPU2.D2 = Global.fan.Fan_GPU2.D2_Default;
				Global.fan.Fan_GPU2.D3 = Global.fan.Fan_GPU2.D3_Default;
				Global.fan.Fan_GPU2.T2 = Global.fan.Fan_GPU2.T2_Default;
				Global.fan.Fan_GPU2.T3 = Global.fan.Fan_GPU2.T3_Default;
				Update_Default_UI(Global.fan.Fan_GPU2.D2, Global.fan.Fan_GPU2.D3, Global.fan.Fan_GPU2.T2, Global.fan.Fan_GPU2.T3);
				break;
			}
		}

		private void T2_MouseEnter(object sender, MouseEventArgs e)
		{
			((UIElement)R_layer).Visibility = (Visibility)0;
		}

		private void T2_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			((UIElement)R_layer).Visibility = (Visibility)1;
		}

		private void R_layer_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			((UIElement)R_layer).Visibility = (Visibility)1;
		}

		private void T3_MouseEnter(object sender, MouseEventArgs e)
		{
			((UIElement)R_layer).Visibility = (Visibility)0;
		}

		private void T3_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			((UIElement)R_layer).Visibility = (Visibility)1;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
		public void InitializeComponent()
		{
			if (!_contentLoaded)
			{
				_contentLoaded = true;
				Uri uri = new Uri("/FanSpeedSetting;component/ucontrol/usercontrol_fantable2.xaml", UriKind.Relative);
				Application.LoadComponent((object)this, uri);
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
		[EditorBrowsable(EditorBrowsableState.Never)]
		void IComponentConnector.Connect(int connectionId, object target)
		{
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Expected Obj, but got Unknown
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f9: Expected Obj, but got Unknown
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			//IL_010b: Expected Obj, but got Unknown
			//IL_0112: Unknown result type (might be due to invalid IL or missing references)
			//IL_011c: Expected Obj, but got Unknown
			//IL_0123: Unknown result type (might be due to invalid IL or missing references)
			//IL_012d: Expected Obj, but got Unknown
			//IL_0134: Unknown result type (might be due to invalid IL or missing references)
			//IL_013e: Expected Obj, but got Unknown
			//IL_0145: Unknown result type (might be due to invalid IL or missing references)
			//IL_014f: Expected Obj, but got Unknown
			//IL_0156: Unknown result type (might be due to invalid IL or missing references)
			//IL_0160: Expected Obj, but got Unknown
			//IL_0167: Unknown result type (might be due to invalid IL or missing references)
			//IL_0171: Expected Obj, but got Unknown
			//IL_0178: Unknown result type (might be due to invalid IL or missing references)
			//IL_0182: Expected Obj, but got Unknown
			//IL_0189: Unknown result type (might be due to invalid IL or missing references)
			//IL_0193: Expected Obj, but got Unknown
			//IL_019a: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a4: Expected Obj, but got Unknown
			//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b5: Expected Obj, but got Unknown
			//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c6: Expected Obj, but got Unknown
			//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d7: Expected Obj, but got Unknown
			//IL_01de: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e8: Expected Obj, but got Unknown
			//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f9: Expected Obj, but got Unknown
			//IL_0200: Unknown result type (might be due to invalid IL or missing references)
			//IL_020a: Expected Obj, but got Unknown
			//IL_0211: Unknown result type (might be due to invalid IL or missing references)
			//IL_021b: Expected Obj, but got Unknown
			//IL_0222: Unknown result type (might be due to invalid IL or missing references)
			//IL_022c: Expected Obj, but got Unknown
			//IL_0233: Unknown result type (might be due to invalid IL or missing references)
			//IL_023d: Expected Obj, but got Unknown
			//IL_0244: Unknown result type (might be due to invalid IL or missing references)
			//IL_024e: Expected Obj, but got Unknown
			//IL_0255: Unknown result type (might be due to invalid IL or missing references)
			//IL_025f: Expected Obj, but got Unknown
			//IL_0266: Unknown result type (might be due to invalid IL or missing references)
			//IL_0270: Expected Obj, but got Unknown
			//IL_0277: Unknown result type (might be due to invalid IL or missing references)
			//IL_0281: Expected Obj, but got Unknown
			//IL_0288: Unknown result type (might be due to invalid IL or missing references)
			//IL_0292: Expected Obj, but got Unknown
			//IL_0299: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a3: Expected Obj, but got Unknown
			//IL_02aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b4: Expected Obj, but got Unknown
			//IL_02bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c5: Expected Obj, but got Unknown
			//IL_02d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_02dc: Expected Obj, but got Unknown
			//IL_02ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f4: Expected Obj, but got Unknown
			//IL_02fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0306: Expected Obj, but got Unknown
			//IL_030d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0317: Expected Obj, but got Unknown
			//IL_031e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0328: Expected Obj, but got Unknown
			//IL_032f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0339: Expected Obj, but got Unknown
			//IL_0340: Unknown result type (might be due to invalid IL or missing references)
			//IL_034a: Expected Obj, but got Unknown
			//IL_0351: Unknown result type (might be due to invalid IL or missing references)
			//IL_035b: Expected Obj, but got Unknown
			//IL_0368: Unknown result type (might be due to invalid IL or missing references)
			//IL_0372: Expected Obj, but got Unknown
			//IL_0380: Unknown result type (might be due to invalid IL or missing references)
			//IL_038a: Expected Obj, but got Unknown
			//IL_0398: Unknown result type (might be due to invalid IL or missing references)
			//IL_03a2: Expected Obj, but got Unknown
			//IL_03aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_03b4: Expected Obj, but got Unknown
			//IL_03bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_03c5: Expected Obj, but got Unknown
			//IL_03d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_03dc: Expected Obj, but got Unknown
			//IL_03ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_03f4: Expected Obj, but got Unknown
			//IL_0402: Unknown result type (might be due to invalid IL or missing references)
			//IL_040c: Expected Obj, but got Unknown
			//IL_0411: Unknown result type (might be due to invalid IL or missing references)
			//IL_041b: Expected Obj, but got Unknown
			//IL_041f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0429: Expected Obj, but got Unknown
			//IL_042d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0437: Expected Obj, but got Unknown
			//IL_043b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0445: Expected Obj, but got Unknown
			//IL_0449: Unknown result type (might be due to invalid IL or missing references)
			//IL_0453: Expected Obj, but got Unknown
			//IL_0457: Unknown result type (might be due to invalid IL or missing references)
			//IL_0461: Expected Obj, but got Unknown
			//IL_0465: Unknown result type (might be due to invalid IL or missing references)
			//IL_046f: Expected Obj, but got Unknown
			switch (connectionId)
			{
			case 1:
				userControl = (UserControl_FanTable2)target;
				((UIElement)userControl).IsEnabledChanged += userControl_IsEnabledChanged;
				((FrameworkElement)userControl).Loaded += UserControl_Loaded;
				break;
			case 2:
				textBlock = (TextBlock)target;
				break;
			case 3:
				textBlock_Copy = (TextBlock)target;
				break;
			case 4:
				textBlock_Copy1 = (TextBlock)target;
				break;
			case 5:
				textBlock_Copy2 = (TextBlock)target;
				break;
			case 6:
				textBlock_Copy3 = (TextBlock)target;
				break;
			case 7:
				textBlock_Copy4 = (TextBlock)target;
				break;
			case 8:
				textBlock_Copy5 = (TextBlock)target;
				break;
			case 9:
				textBlock_Copy6 = (TextBlock)target;
				break;
			case 10:
				textBlock_Copy7 = (TextBlock)target;
				break;
			case 11:
				textBlock_Copy8 = (TextBlock)target;
				break;
			case 12:
				textBlock_Copy9 = (TextBlock)target;
				break;
			case 13:
				textBlock_Copy10 = (TextBlock)target;
				break;
			case 14:
				textBlock_Copy11 = (TextBlock)target;
				break;
			case 15:
				textBlock_Copy12 = (TextBlock)target;
				break;
			case 16:
				textBlock_Copy13 = (TextBlock)target;
				break;
			case 17:
				textBlock_Copy14 = (TextBlock)target;
				break;
			case 18:
				textBlock_Copy15 = (TextBlock)target;
				break;
			case 19:
				textBlock_Copy16 = (TextBlock)target;
				break;
			case 20:
				textBlock_Copy17 = (TextBlock)target;
				break;
			case 21:
				textBlock_Copy18 = (TextBlock)target;
				break;
			case 22:
				textBlock_Copy19 = (TextBlock)target;
				break;
			case 23:
				textBlock_Copy20 = (TextBlock)target;
				break;
			case 24:
				textBlock_Copy21 = (TextBlock)target;
				break;
			case 25:
				R12 = (Path)target;
				break;
			case 26:
				R23 = (Path)target;
				break;
			case 27:
				R34 = (Path)target;
				break;
			case 28:
				R_layer = (Rectangle)target;
				((UIElement)R_layer).MouseMove += R_layer_MouseMove;
				((UIElement)R_layer).MouseLeftButtonUp += R_layer_MouseLeftButtonUp;
				break;
			case 29:
				T1_point = (Grid)target;
				break;
			case 30:
				T1 = (Ellipse)target;
				break;
			case 31:
				T4_point = (Grid)target;
				break;
			case 32:
				T4 = (Ellipse)target;
				break;
			case 33:
				T2_point = (Grid)target;
				break;
			case 34:
				T2 = (Ellipse)target;
				((UIElement)T2).MouseLeftButtonDown += T2_MouseLeftButtonDown;
				((UIElement)T2).MouseEnter += T2_MouseEnter;
				((UIElement)T2).MouseLeftButtonUp += T2_MouseLeftButtonUp;
				break;
			case 35:
				T3_point = (Grid)target;
				break;
			case 36:
				T3 = (Ellipse)target;
				((UIElement)T3).MouseLeftButtonDown += T3_MouseLeftButtonDown;
				((UIElement)T3).MouseEnter += T3_MouseEnter;
				((UIElement)T3).MouseLeftButtonUp += T3_MouseLeftButtonUp;
				break;
			case 37:
				SP_Text = (StackPanel)target;
				break;
			case 38:
				T_fan_Copy = (TextBlock)target;
				break;
			case 39:
				T_fan = (TextBlock)target;
				break;
			case 40:
				T_fan_Copy1 = (TextBlock)target;
				break;
			case 41:
				T_temp_Copy1 = (TextBlock)target;
				break;
			case 42:
				T_temp = (TextBlock)target;
				break;
			case 43:
				T_temp_Copy2 = (TextBlock)target;
				break;
			default:
				_contentLoaded = true;
				break;
			}
		}
	}
}
