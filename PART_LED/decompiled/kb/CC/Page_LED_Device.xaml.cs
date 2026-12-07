using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Windows.Threading;
using CC.Device;
using CC.other_Class;

namespace CC;

public partial class Page_LED_Device : UserControl, IComponentConnector, IStyleConnector
{
	private struct KeyBoardLocation
	{
		public string Name { get; set; }

		public double LeftPoint { get; set; }

		public double TopPoint { get; set; }

		public double RightPoint { get; set; }

		public double BottomPoint { get; set; }
	}

	private int KBType;

	private int PerKeyType;

	private int PerKeyLang;

	private bool txt_color_isKeyboardFocus;

	private bool sleep_timer_init;

	private const int MIN_KB_SLEEP_TIME = 5;

	private const int DEFAULT_SLEEP_TIME = 30;

	private LightBar_X170 X170LB = new LightBar_X170();

	private Point start_point;

	private Point end_point;

	private Rectangle myRect = new Rectangle();

	private List<KeyBoardLocation> kbl = new List<KeyBoardLocation>();

	private List<KeyBoardLocation> kbl_last_time = new List<KeyBoardLocation>();

	private List<KeyBoardLocation> kbl_keep = new List<KeyBoardLocation>();

	private bool is_mouse_trigger;

	private string System_ManufacturerName = "Notebook";

	private bool x170LightBar_InitStatus;

	internal Page_LED_Device userControl;

	internal Grid main;

	internal Image image_Copy;

	internal Grid grid_LED_Mode;

	internal Image image;

	internal TextBlock T_LedMode;

	internal Path PathLedModeLeftTop;

	internal Path PathLedModeMidTop;

	internal Path PathLedModeRightTop;

	internal ScrollViewer SV_LED_Mode;

	internal StackPanel SP_LED_Mode;

	internal StackPanel SP_RB_Keyboard_PerKey;

	internal RadioButton RB_LEDMode_Perkey_static;

	internal RadioButton RB_LEDMode_Perkey_Effect;

	internal StackPanel SP_RB_X170_Device;

	internal RadioButton RB_LEDMode_LightBarX170;

	internal StackPanel SP_RB_Keyboard_RGB;

	internal RadioButton RB_LEDMode_KB_ALL;

	internal RadioButton RB_LEDMode_KB_Partial;

	internal RadioButton RB_LEDMode_KB_Effect;

	internal StackPanel SP_RB_Keyboard_White;

	internal RadioButton RB_LEDMode_White;

	internal StackPanel SP_RB_Around_Device;

	internal RadioButton RB_LEDMode_LOGO;

	internal RadioButton RB_LEDMode_LightBar;

	internal Path PathLedModeLeftBottom;

	internal Path PathLedModeMidBottom;

	internal Path PathLedModeRightBottom;

	internal StackPanel ModeRectTop;

	internal Path PathLedEffectLeftTop;

	internal Path PathLedEffectMidTop;

	internal Path PathLedEffectRightTop;

	internal Rectangle ModeRect;

	internal StackPanel ModeRectBottom;

	internal Path PathLedEffectLeftBottom;

	internal Path PathLedEffectMidBottom;

	internal Path PathLedEffectRightBottom;

	internal Grid grid_KB_ALL;

	internal Grid grid_KB_Partial;

	internal RadioButton RB_KB_Partial_left;

	internal RadioButton RB_KB_Partial_Mid;

	internal RadioButton RB_KB_Partial_right;

	internal Canvas canvas_KB_layout;

	internal Canvas canvas_kb;

	internal CheckBox checkBox_key_21;

	internal CheckBox checkBox_key_22;

	internal CheckBox checkBox_key_23;

	internal CheckBox checkBox_key_24;

	internal CheckBox checkBox_key_25;

	internal CheckBox checkBox_key_26;

	internal CheckBox checkBox_key_27;

	internal CheckBox checkBox_key_28;

	internal CheckBox checkBox_key_29;

	internal CheckBox checkBox_key_2a;

	internal CheckBox checkBox_key_2b;

	internal CheckBox checkBox_key_2d;

	internal CheckBox checkBox_key_30;

	internal CheckBox checkBox_key_31;

	internal CheckBox checkBox_key_32;

	internal CheckBox checkBox_key_33;

	internal CheckBox checkBox_key_42;

	internal CheckBox checkBox_key_43;

	internal CheckBox checkBox_key_44;

	internal CheckBox checkBox_key_45;

	internal CheckBox checkBox_key_46;

	internal CheckBox checkBox_key_47;

	internal CheckBox checkBox_key_48;

	internal CheckBox checkBox_key_49;

	internal CheckBox checkBox_key_4a;

	internal CheckBox checkBox_key_4b;

	internal CheckBox checkBox_key_4c;

	internal CheckBox checkBox_key_50;

	internal CheckBox checkBox_key_51;

	internal CheckBox checkBox_key_52;

	internal CheckBox checkBox_key_62;

	internal CheckBox checkBox_key_63;

	internal CheckBox checkBox_key_64;

	internal CheckBox checkBox_key_65;

	internal CheckBox checkBox_key_66;

	internal CheckBox checkBox_key_67;

	internal CheckBox checkBox_key_68;

	internal CheckBox checkBox_key_69;

	internal CheckBox checkBox_key_6a;

	internal CheckBox checkBox_key_6b;

	internal CheckBox checkBox_key_6c;

	internal CheckBox checkBox_key_70;

	internal CheckBox checkBox_key_71;

	internal CheckBox checkBox_key_72;

	internal CheckBox checkBox_key_83;

	internal CheckBox checkBox_key_84;

	internal CheckBox checkBox_key_85;

	internal CheckBox checkBox_key_86;

	internal CheckBox checkBox_key_87;

	internal CheckBox checkBox_key_88;

	internal CheckBox checkBox_key_89;

	internal CheckBox checkBox_key_8a;

	internal CheckBox checkBox_key_8b;

	internal CheckBox checkBox_key_8c;

	internal CheckBox checkBox_key_8f;

	internal CheckBox checkBox_key_90;

	internal CheckBox checkBox_key_91;

	internal CheckBox checkBox_key_92;

	internal CheckBox checkBox_key_a2;

	internal CheckBox checkBox_key_a3;

	internal CheckBox checkBox_key_a4;

	internal CheckBox checkBox_key_ae;

	internal CheckBox checkBox_key_af;

	internal CheckBox checkBox_key_b0;

	internal CheckBox checkBox_key_b1;

	internal CheckBox checkBox_key_b2;

	internal CheckBox checkBox_key_6061;

	internal CheckBox checkBox_key_4041;

	internal CheckBox checkBox_key_20;

	internal CheckBox checkBox_key_8082;

	internal CheckBox checkBox_key_a0a1;

	internal CheckBox checkBox_key_5373;

	internal CheckBox checkBox_key_93b3;

	internal CheckBox checkBox_key_0;

	internal CheckBox checkBox_key_1;

	internal CheckBox checkBox_key_2;

	internal CheckBox checkBox_key_3;

	internal CheckBox checkBox_key_4;

	internal CheckBox checkBox_key_5;

	internal CheckBox checkBox_key_6;

	internal CheckBox checkBox_key_7;

	internal CheckBox checkBox_key_8;

	internal CheckBox checkBox_key_9;

	internal CheckBox checkBox_key_a;

	internal CheckBox checkBox_key_b;

	internal CheckBox checkBox_key_c;

	internal CheckBox checkBox_key_d;

	internal CheckBox checkBox_key_e;

	internal CheckBox checkBox_key_f;

	internal CheckBox checkBox_key_10;

	internal CheckBox checkBox_key_11;

	internal CheckBox checkBox_key_12;

	internal CheckBox checkBox_key_13;

	internal CheckBox checkBox_key_a5a9;

	internal CheckBox checkBox_key_aa;

	internal CheckBox checkBox_key_ab;

	internal CheckBox checkBox_key_acad;

	internal CheckBox checkBox_key_a5;

	internal CheckBox checkBox_key_a6a8;

	internal CheckBox checkBox_key_a9;

	internal CheckBox checkBox_key_aa1;

	internal CheckBox checkBox_key_ab1;

	internal CheckBox checkBox_key_ac;

	internal CheckBox checkBox_key_ad;

	internal CheckBox checkBox_key_8d8e;

	internal CheckBox checkBox_key_8d_JP;

	internal CheckBox checkBox_key_8e;

	internal CheckBox checkBox_key_6d6f;

	internal CheckBox checkBox_key_6f;

	internal CheckBox checkBox_key_4d;

	internal CheckBox checkBox_key_4e4f;

	internal CheckBox checkBox_key_6e;

	internal CheckBox checkBox_key_2e2f;

	internal CheckBox checkBox_key_2e;

	internal CheckBox checkBox_key_2f;

	internal CheckBox checkBox_key_82;

	internal CheckBox checkBox_key_80;

	internal CheckBox checkBox_key_8a_BR;

	internal CheckBox checkBox_key_8b_BR;

	internal CheckBox checkBox_key_8c_BR;

	internal CheckBox checkBox_key_8e_BR;

	internal CheckBox checkBox_key_8d_BR;

	internal CheckBox checkBox_key_53;

	internal CheckBox checkBox_key_73;

	internal CheckBox checkBox_key_10_JP3C;

	internal CheckBox checkBox_key_11_JP3C;

	internal CheckBox checkBox_key_12_JP3C;

	internal CheckBox checkBox_key_30_JP3C;

	internal CheckBox checkBox_key_31_JP3C;

	internal CheckBox checkBox_key_32_JP3C;

	internal CheckBox checkBox_key_b1_JP3C;

	internal CheckBox checkBox_key_b2_JP3C;

	internal CheckBox checkBox_key_b3_JP3C;

	internal CheckBox checkBox_key_8f_JP3C;

	internal CheckBox checkBox_key_ae_JP3C;

	internal CheckBox checkBox_key_af_JP3C;

	internal CheckBox checkBox_key_b0_JP3C;

	internal CheckBox checkBox_key_8d8e_JP3C;

	internal CheckBox checkBox_key_8f_14;

	internal CheckBox checkBox_key_ae_14;

	internal CheckBox checkBox_key_af_14;

	internal CheckBox checkBox_key_b0_14;

	internal CheckBox checkBox_key_acad_14;

	internal CheckBox checkBox_key_12_14;

	internal CheckBox checkBox_key_13_14;

	internal CheckBox checkBox_key_8d8e_14;

	internal CheckBox checkBox_key_d_14;

	internal CheckBox checkBox_key_e_14;

	internal CheckBox checkBox_key_f_14;

	internal CheckBox checkBox_key_12_1_14;

	internal Grid grid_perkey_static;

	internal Button BTN_Restore_PerKey_static;

	internal Canvas Canvas_KB_Effect;

	internal Rectangle rectangle1;

	internal Canvas canvas_KBEffect_text;

	internal Image Image_Page_LEDdevice_Per_Key_Effect_bg_per_key_effect_line_png4;

	internal TextBlock T_KB_Effect_mode;

	internal RadioButton RB_KB_Effect_wave;

	internal RadioButton RB_KB_Effect_Breath;

	internal RadioButton RB_KB_Effect_cycle;

	internal RadioButton RB_KB_Effect_random;

	internal RadioButton RB_KB_Effect_Flash;

	internal RadioButton RB_KB_Effect_Dance;

	internal RadioButton RB_KB_Effect_Tempo;

	internal Grid grid_LED_Speed;

	internal Image Image_Page_LEDdevice_LED_Speed_ic_led_speed_png;

	internal Label label_kb_LedSpeed;

	internal Path path_sw5_Copy5;

	internal Path path_sw_Copy3;

	internal Path path_sw5_Copy8;

	internal Grid brightness_tb_grid1;

	internal TextBlock KbSpeed_1_tb;

	internal TextBlock KbSpeed_2_tb;

	internal TextBlock KbSpeed_3_tb;

	internal Slider KbSpeedSlider;

	internal Path path_sw5_Copy7;

	internal Path path_sw_Copy2;

	internal Path path_sw5_Copy6;

	internal StackPanel SP_BR;

	internal StackPanel SP_BR_KB;

	internal Grid grid_KB_Brightness;

	internal Image Image_Page_LEDdevice_KB_Brightness_ic_kb_brightness_png;

	internal Label label_kb_brightness;

	internal Path path_sw5_Copy9;

	internal Path path_sw_Copy4;

	internal Path path_sw5_Copy10;

	internal Grid brightness_tb_grid;

	internal TextBlock brightness_0_tb;

	internal TextBlock brightness_1_tb;

	internal TextBlock brightness_2_tb;

	internal TextBlock brightness_3_tb;

	internal TextBlock brightness_4_tb;

	internal TextBlock brightness_5_tb;

	internal Slider KbBrightnessSlider;

	internal Path path_sw5_Copy11;

	internal Path path_sw_Copy5;

	internal Path path_sw5_Copy12;

	internal StackPanel SP_BR_X170LB;

	internal Grid grid_X170LB_Brightness;

	internal Image Image_Page_LEDdevice_KB_Brightness_ic_kb_brightness_png1;

	internal Label label_kb_brightness1;

	internal Path path_sw5_Copy1;

	internal Path path_sw_Copy1;

	internal Path path_sw5_Copy2;

	internal Grid brightness_tb_grid2;

	internal TextBlock brightness_0_tb1;

	internal TextBlock brightness_1_tb1;

	internal TextBlock brightness_2_tb1;

	internal TextBlock brightness_3_tb1;

	internal TextBlock brightness_4_tb1;

	internal Slider X170LB_BrightnessSlider;

	internal Path path_sw5_Copy3;

	internal Path path_sw_Copy6;

	internal Path path_sw5_Copy4;

	internal Canvas Canvas_Perkey_Effect;

	internal Canvas canvas_perkey_Wave;

	internal Image Image_Page_LEDdevice_Per_Key_Effect_bg_per_key_effect_line_png;

	internal TextBlock textBlock_WSS;

	internal Canvas canvas_perkey_Ripple;

	internal RadioButton RB_Perkey_Ripple_Ripple;

	internal RadioButton RB_Perkey_Ripple_Reactive;

	internal RadioButton RB_Perkey_Ripple_custom;

	internal RadioButton RB_Perkey_Ripple_random;

	internal Canvas canvas_perkey_Breath;

	internal RadioButton RB_Perkey_Breath_custom;

	internal RadioButton RB_Perkey_Breath_random;

	internal Canvas canvas_perkey_Scan;

	internal Image Image_Page_LEDdevice_Per_Key_Effect_bg_per_key_effect_line_png1;

	internal TextBlock textBlock_WSS1;

	internal Canvas canvas_perkey_Snake;

	internal Image Image_Page_LEDdevice_Per_Key_Effect_bg_per_key_effect_line_png2;

	internal TextBlock textBlock_WSS2;

	internal Canvas canvas_perkey_Random;

	internal Image Image_Page_LEDdevice_Per_Key_Effect_bg_per_key_effect_line_png3;

	internal TextBlock textBlock_WSS3;

	internal Canvas canvas_perkey_Blink;

	internal RadioButton RB_Perkey_Blink_custom;

	internal RadioButton RB_Perkey_Blink_random;

	internal Canvas canvas_perkey_Wave_V1p19;

	internal RadioButton RB_Perkey_Wave_Arrow4;

	internal RadioButton RB_Perkey_Wave_Arrow6;

	internal RadioButton RB_Perkey_Wave_Arrow3;

	internal RadioButton RB_Perkey_Wave_Arrow7;

	internal RadioButton RB_Perkey_Wave_Arrow1;

	internal RadioButton RB_Perkey_Wave_Arrow5;

	internal RadioButton RB_Perkey_Wave_Arrow2;

	internal RadioButton RB_Perkey_Wave_Arrow8;

	internal RadioButton RB_Wave_Custom;

	internal RadioButton RB_Wave_Default;

	internal Canvas canvas_perkey_Scan_V1p19;

	internal RadioButton RB_Perkey_Scan_Random;

	internal RadioButton RB_Perkey_Scan_Custom;

	internal Canvas canvas_perkey_Scan_Color_V1p19;

	internal RadioButton RB_Perkey_Scan_Color2;

	internal RadioButton RB_Perkey_Scan_Color1;

	internal Canvas canvas_perkey_Random_V1p19;

	internal RadioButton RB_Perkey_Random_custom;

	internal RadioButton RB_Perkey_Random_random;

	internal Canvas canvas_perkey_Snake_V1p19;

	internal RadioButton RB_Perkey_Snake_Arrow1;

	internal RadioButton RB_Perkey_Snake_Arrow2;

	internal RadioButton RB_Perkey_Snake_Arrow4;

	internal RadioButton RB_Perkey_Snake_Arrow3;

	internal RadioButton RB_Snake_Custom;

	internal RadioButton RB_Snake_Random;

	internal Canvas canvas_perkey_Fn;

	internal ScrollViewer SV_EffectMode;

	internal RadioButton RB_PerKey_Effect_wave;

	internal RadioButton RB_PerKey_Effect_ripple;

	internal RadioButton RB_PerKey_Effect_Scan;

	internal RadioButton RB_PerKey_Effect_Snake;

	internal RadioButton RB_PerKey_Effect_Random;

	internal RadioButton RB_PerKey_Effect_Breath;

	internal RadioButton RB_PerKey_Effect_Blink;

	internal RadioButton RB_PerKey_Effect_Fn;

	internal Viewbox GridLightBar_X170;

	internal Grid GridLightBar_X170_;

	internal Rectangle Show_LightBar_x170;

	internal Canvas Canvas_X170LightBar_Effect;

	internal Canvas canvas_x170_Static;

	internal Image Image_Page_LEDdevice_Per_Key_Effect_bg_per_key_effect_line_png5;

	internal TextBlock T_Effect_name_Static;

	internal Canvas canvas_x170_Breath;

	internal RadioButton RB_X170_Breath_custom;

	internal RadioButton RB_X170_Breath_random;

	internal Canvas canvas_x170_Blink;

	internal RadioButton RB_X170_Blink_custom;

	internal RadioButton RB_X170_Blink_random;

	internal Canvas canvas_x170_ColorCycle;

	internal Image Image_Page_LEDdevice_Per_Key_Effect_bg_per_key_effect_line_png7;

	internal TextBlock T_Effect_name_ColorCycle;

	internal Canvas canvas_x170_Meteor;

	internal RadioButton RB_X170_Meteor_custom;

	internal RadioButton RB_X170_Meteor_random;

	internal Canvas canvas_x170_Wave;

	internal Image Image_Page_LEDdevice_Per_Key_Effect_bg_per_key_effect_line_png9_Copy;

	internal TextBlock T_Effect_name_Wave;

	internal Canvas canvas_x170_Ripple;

	internal Image Image_Page_LEDdevice_Per_Key_Effect_bg_per_key_effect_line_png9;

	internal TextBlock T_Effect_name_Ripple;

	internal Canvas canvas_x170_Random;

	internal Image Image_Page_LEDdevice_Per_Key_Effect_bg_per_key_effect_line_png8;

	internal TextBlock T_Effect_name_Random;

	internal ScrollViewer SV_EffectMode1;

	internal RadioButton RB_x170_Effect_Static;

	internal RadioButton RB_x170_Effect_Breath;

	internal RadioButton RB_x170_Effect_Blink;

	internal RadioButton RB_x170_Effect_ColorCycle;

	internal RadioButton RB_x170_Effect_Meteor;

	internal RadioButton RB_x170_Effect_wave;

	internal RadioButton RB_x170_Effect_ripple;

	internal RadioButton RB_x170_Effect_Random;

	internal Grid grid_KB_Sleep_Timer;

	internal Image Image_Page_LEDdevice_KB_Sleep_Timer_ic_kb_sleep_timer_png;

	internal Label label_kb_sleep_timer;

	internal Path PathSleepTimerLeftTop;

	internal Path PathSleepTimerMidTop;

	internal Path PathSleepTimerRightTop;

	internal Path PathSleepTimerLeftBottom;

	internal Path PathSleepTimerMidBottom;

	internal Path PathSleepTimerRightBottom;

	internal RadioButton RB_KBSleepTimer_OFF;

	internal RadioButton RB_KBSleepTimer_ON;

	internal Canvas Canvas_sleep_timer_btn;

	internal ComboBox SleepTimerSecCustom;

	internal ComboBox SleepTimerMinCustom;

	internal ComboBox SleepTimerHourCustom;

	internal Grid grid_color;

	internal Grid grid_color_text;

	internal Canvas canvas_color__picker_text;

	internal ComboBox txt_color_red;

	internal ComboBox txt_color_green;

	internal ComboBox txt_color_blue;

	internal TextBlock T_Read;

	internal TextBlock T_Green;

	internal TextBlock T_Blue;

	internal Grid grid_color_picker;

	internal Image Image_Page_LEDdevice_Color_Picker_ic_color_picker_png;

	internal Image image_color_picker;

	internal Button BTN_color_picker;

	internal Grid grud_10_color_picker;

	internal Button BTN_color_plate_red;

	internal Button BTN_color_plate_orange;

	internal Button BTN_color_plate_yellow;

	internal Button BTN_color_plate_green;

	internal Button BTN_color_plate_sky_blue;

	internal Button BTN_color_plate_bule;

	internal Button BTN_color_plate_purple;

	internal Button BTN_color_plate_pink;

	internal Button BTN_color_plate_white;

	internal Button BTN_color_plate_black;

	internal Rectangle R_color_plate_layer;

	internal Grid grid_color_picker_Whole;

	internal Image Image_Page_LEDdevice_Color_Picker_ic_color_picker_png_Copy;

	internal Image image_color_picker_whole;

	internal Button BTN_color_picker_whole;

	internal Grid grud_9_color_picker;

	internal Grid grid_color_picker_Copy;

	internal Image Image_Page_LEDdevice_Color_Picker_ic_color_picker_png1;

	internal Image image_color_picker1;

	internal Button BTN_color_picker1;

	internal Rectangle R_color_plate_layer_9;

	internal Button BTN_color_plate_red1;

	internal Button BTN_color_plate_orange1;

	internal Button BTN_color_plate_yellow1;

	internal Button BTN_color_plate_green1;

	internal Button BTN_color_plate_sky_blue1;

	internal Button BTN_color_plate_bule1;

	internal Button BTN_color_plate_purple1;

	internal Button BTN_color_plate_pink1;

	internal Button BTN_color_plate_9;

	internal Grid GridLogo;

	internal Path ShowLogoColor;

	internal Rectangle LogoImage;

	internal Grid GridLightBar;

	internal Rectangle LightBarImage;

	internal Rectangle ShowLightBar;

	internal CheckBox ChkKBSelectBootEffect;

	[DllImport("perkey_api.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern IntPtr InitPerkeyIo();

	[DllImport("perkey_api.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern void SetLEDStatus(byte cmd, byte data0, byte data1, byte data2, byte data3);

	[DllImport("perkey_api.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern int GetLedData(byte cmd, byte type, byte[] arr, byte size);

	public Page_LED_Device()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected Obj, but got Unknown
		InitializeComponent();
	}

	public void Open_UI()
	{
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Expected Obj, but got Unknown
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Expected Obj, but got Unknown
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		((UIElement)main).Visibility = (Visibility)0;
		Color val;
		if (KBType != 0)
		{
			UpdateBrightnessUI();
			UpdateSleepTimerUI();
			sleep_timer_init = true;
			if (KBType == 2)
			{
				InitRgbStackPanel();
			}
			if (KBType == 3)
			{
				UpdateSpeedUI();
				UpdateRGBText();
			}
			if (KBType == 6)
			{
				val = Global.KB.GetRGBLeftColor();
				string r = ((int)val.R).ToString();
				val = Global.KB.GetRGBLeftColor();
				string g = ((int)val.G).ToString();
				val = Global.KB.GetRGBLeftColor();
				SetRGBText(r, g, ((int)val.B).ToString());
				UpdateAllKBUI();
			}
			UpdateGridColor(Global.KB.GetBrightness());
		}
		if (Global.KB.SupportLogo())
		{
			Path showLogoColor = ShowLogoColor;
			val = Global.KB.GetRGBLogoColor();
			byte r2 = val.R;
			val = Global.KB.GetRGBLogoColor();
			byte g2 = val.G;
			val = Global.KB.GetRGBLogoColor();
			((Shape)showLogoColor).Fill = (Brush)new SolidColorBrush(Color.FromRgb(r2, g2, val.B));
		}
		if (Global.KB.SupportLightbar())
		{
			Rectangle showLightBar = ShowLightBar;
			val = Global.KB.GetRGBLightBarColor();
			byte r3 = val.R;
			val = Global.KB.GetRGBLightBarColor();
			byte g3 = val.G;
			val = Global.KB.GetRGBLightBarColor();
			((Shape)showLightBar).Fill = (Brush)new SolidColorBrush(Color.FromRgb(r3, g3, val.B));
		}
		if (Global.KB.SupportOverrideBootEffect())
		{
			if (Global.KB.OverrideBootEffect != 0)
			{
				((ToggleButton)ChkKBSelectBootEffect).IsChecked = true;
			}
			else
			{
				((ToggleButton)ChkKBSelectBootEffect).IsChecked = false;
			}
		}
	}

	public void Close_UI()
	{
		Global.KB.Closing();
		((UIElement)main).Visibility = (Visibility)1;
		GC.Collect();
		GC.WaitForPendingFinalizers();
	}

	public void ClosingUIEvent(object sender, EventArgs e)
	{
		((DispatcherObject)this).Dispatcher.BeginInvoke((Delegate)(Action)(() =>
		{
			Global.KB.Closing();
			Environment.Exit(Environment.ExitCode);
		}), Array.Empty<object>());
	}

	public void UpdateToggleRGBEvent(object sender, EventArgs e)
	{
		((DispatcherObject)this).Dispatcher.BeginInvoke((Delegate)(Action)(() =>
		{
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			Global.KB.SetRGBAllColor(InsydeAcpiProt.ReadAcpiAllColor());
			UpdateAllKBUI();
		}), Array.Empty<object>());
	}

	public void Arg001_GetEventHandler(object sender, int Event, int E_Data)
	{
		((DispatcherObject)this).Dispatcher.BeginInvoke((Delegate)(Action)(() =>
		{
			_ = Event;
			_ = 93;
		}), Array.Empty<object>());
	}

	private void UpdateKBLayout(int value)
	{
		switch (value)
		{
		case 0:
			((FrameworkElement)checkBox_key_20).Tag = string.Empty;
			((FrameworkElement)checkBox_key_2b).Tag = string.Empty;
			((FrameworkElement)checkBox_key_2d).Tag = string.Empty;
			((UIElement)checkBox_key_2e2f).Visibility = (Visibility)0;
			((FrameworkElement)checkBox_key_4c).Tag = string.Empty;
			((FrameworkElement)checkBox_key_4d).Tag = string.Empty;
			((UIElement)checkBox_key_4e4f).Visibility = (Visibility)0;
			((UIElement)checkBox_key_5373).Visibility = (Visibility)0;
			((FrameworkElement)checkBox_key_6061).Tag = "Caps Lock";
			((FrameworkElement)checkBox_key_6b).Tag = string.Empty;
			((FrameworkElement)checkBox_key_6c).Tag = "US";
			((UIElement)checkBox_key_6d6f).Visibility = (Visibility)0;
			((UIElement)checkBox_key_8082).Visibility = (Visibility)0;
			((UIElement)checkBox_key_8a).Visibility = (Visibility)0;
			((UIElement)checkBox_key_8b).Visibility = (Visibility)0;
			((UIElement)checkBox_key_8c).Visibility = (Visibility)0;
			((UIElement)checkBox_key_8d8e).Visibility = (Visibility)0;
			((FrameworkElement)checkBox_key_8d8e).Tag = "US";
			((UIElement)checkBox_key_a5a9).Visibility = (Visibility)0;
			((FrameworkElement)checkBox_key_aa).Tag = "Alt";
			((UIElement)checkBox_key_ab).Visibility = (Visibility)0;
			((FrameworkElement)checkBox_key_ab).Tag = null;
			((UIElement)checkBox_key_53).Visibility = (Visibility)1;
			((UIElement)checkBox_key_73).Visibility = (Visibility)1;
			((UIElement)checkBox_key_6e).Visibility = (Visibility)1;
			((UIElement)checkBox_key_6f).Visibility = (Visibility)1;
			((UIElement)checkBox_key_82).Visibility = (Visibility)1;
			((UIElement)checkBox_key_ab1).Visibility = (Visibility)1;
			((UIElement)checkBox_key_a5).Visibility = (Visibility)1;
			((UIElement)checkBox_key_80).Visibility = (Visibility)1;
			((UIElement)checkBox_key_8a_BR).Visibility = (Visibility)1;
			if (Global.KB.IsCustom3ColKB())
			{
				((UIElement)checkBox_key_10_JP3C).Visibility = (Visibility)1;
				((UIElement)checkBox_key_11_JP3C).Visibility = (Visibility)1;
				((UIElement)checkBox_key_12_JP3C).Visibility = (Visibility)1;
				((UIElement)checkBox_key_30_JP3C).Visibility = (Visibility)1;
				((UIElement)checkBox_key_31_JP3C).Visibility = (Visibility)1;
				((UIElement)checkBox_key_32_JP3C).Visibility = (Visibility)1;
				((UIElement)checkBox_key_b1_JP3C).Visibility = (Visibility)1;
				((UIElement)checkBox_key_b2_JP3C).Visibility = (Visibility)1;
				((UIElement)checkBox_key_b3_JP3C).Visibility = (Visibility)1;
				((UIElement)checkBox_key_8f_JP3C).Visibility = (Visibility)1;
				((UIElement)checkBox_key_ae_JP3C).Visibility = (Visibility)1;
				((UIElement)checkBox_key_af_JP3C).Visibility = (Visibility)1;
				((UIElement)checkBox_key_b0_JP3C).Visibility = (Visibility)1;
				((UIElement)checkBox_key_8d8e_JP3C).Visibility = (Visibility)1;
				((UIElement)checkBox_key_8f).Visibility = (Visibility)0;
				((UIElement)checkBox_key_ae).Visibility = (Visibility)0;
				((UIElement)checkBox_key_af).Visibility = (Visibility)0;
				((UIElement)checkBox_key_b0).Visibility = (Visibility)0;
				((UIElement)checkBox_key_b1).Visibility = (Visibility)0;
				((UIElement)checkBox_key_b2).Visibility = (Visibility)0;
				((UIElement)checkBox_key_10).Visibility = (Visibility)0;
				((UIElement)checkBox_key_11).Visibility = (Visibility)0;
				((UIElement)checkBox_key_12).Visibility = (Visibility)0;
				((UIElement)checkBox_key_13).Visibility = (Visibility)0;
				((UIElement)checkBox_key_30).Visibility = (Visibility)0;
				((UIElement)checkBox_key_31).Visibility = (Visibility)0;
				((UIElement)checkBox_key_32).Visibility = (Visibility)0;
				((UIElement)checkBox_key_33).Visibility = (Visibility)0;
				((UIElement)checkBox_key_93b3).Visibility = (Visibility)0;
				((FrameworkElement)grid_KB_ALL).Width = 1380.0;
				((FrameworkElement)RB_KB_Partial_right).Width = 460.0;
			}
			else if (InsydeAcpiProt.Read_PanelSize() < 15.0)
			{
				((UIElement)checkBox_key_8f).Visibility = (Visibility)1;
				((UIElement)checkBox_key_ab).Visibility = (Visibility)1;
				((UIElement)checkBox_key_ae).Visibility = (Visibility)1;
				((UIElement)checkBox_key_af).Visibility = (Visibility)1;
				((UIElement)checkBox_key_b0).Visibility = (Visibility)1;
				((UIElement)checkBox_key_acad).Visibility = (Visibility)1;
				((UIElement)checkBox_key_10).Visibility = (Visibility)1;
				((UIElement)checkBox_key_11).Visibility = (Visibility)1;
				((UIElement)checkBox_key_12).Visibility = (Visibility)1;
				((UIElement)checkBox_key_13).Visibility = (Visibility)1;
				((UIElement)checkBox_key_30).Visibility = (Visibility)1;
				((UIElement)checkBox_key_31).Visibility = (Visibility)1;
				((UIElement)checkBox_key_32).Visibility = (Visibility)1;
				((UIElement)checkBox_key_33).Visibility = (Visibility)1;
				((UIElement)checkBox_key_50).Visibility = (Visibility)1;
				((UIElement)checkBox_key_51).Visibility = (Visibility)1;
				((UIElement)checkBox_key_52).Visibility = (Visibility)1;
				((UIElement)checkBox_key_5373).Visibility = (Visibility)1;
				((UIElement)checkBox_key_70).Visibility = (Visibility)1;
				((UIElement)checkBox_key_71).Visibility = (Visibility)1;
				((UIElement)checkBox_key_72).Visibility = (Visibility)1;
				((UIElement)checkBox_key_90).Visibility = (Visibility)1;
				((UIElement)checkBox_key_91).Visibility = (Visibility)1;
				((UIElement)checkBox_key_92).Visibility = (Visibility)1;
				((UIElement)checkBox_key_93b3).Visibility = (Visibility)1;
				((UIElement)checkBox_key_b1).Visibility = (Visibility)1;
				((UIElement)checkBox_key_b2).Visibility = (Visibility)1;
				((UIElement)checkBox_key_8d8e).Visibility = (Visibility)1;
				((UIElement)checkBox_key_d).Visibility = (Visibility)1;
				((UIElement)checkBox_key_e).Visibility = (Visibility)1;
				((UIElement)checkBox_key_f).Visibility = (Visibility)1;
				((UIElement)checkBox_key_10_JP3C).Visibility = (Visibility)1;
				((UIElement)checkBox_key_11_JP3C).Visibility = (Visibility)1;
				((UIElement)checkBox_key_12_JP3C).Visibility = (Visibility)1;
				((UIElement)checkBox_key_30_JP3C).Visibility = (Visibility)1;
				((UIElement)checkBox_key_31_JP3C).Visibility = (Visibility)1;
				((UIElement)checkBox_key_32_JP3C).Visibility = (Visibility)1;
				((UIElement)checkBox_key_b1_JP3C).Visibility = (Visibility)1;
				((UIElement)checkBox_key_b2_JP3C).Visibility = (Visibility)1;
				((UIElement)checkBox_key_b3_JP3C).Visibility = (Visibility)1;
				((UIElement)checkBox_key_8f_JP3C).Visibility = (Visibility)1;
				((UIElement)checkBox_key_ae_JP3C).Visibility = (Visibility)1;
				((UIElement)checkBox_key_af_JP3C).Visibility = (Visibility)1;
				((UIElement)checkBox_key_b0_JP3C).Visibility = (Visibility)1;
				((UIElement)checkBox_key_8d8e_JP3C).Visibility = (Visibility)1;
				((UIElement)checkBox_key_8f_14).Visibility = (Visibility)0;
				((UIElement)checkBox_key_ae_14).Visibility = (Visibility)0;
				((UIElement)checkBox_key_af_14).Visibility = (Visibility)0;
				((UIElement)checkBox_key_b0_14).Visibility = (Visibility)0;
				((UIElement)checkBox_key_acad_14).Visibility = (Visibility)0;
				((UIElement)checkBox_key_12_14).Visibility = (Visibility)0;
				((UIElement)checkBox_key_13_14).Visibility = (Visibility)0;
				((UIElement)checkBox_key_8d8e_14).Visibility = (Visibility)0;
				((UIElement)checkBox_key_d_14).Visibility = (Visibility)0;
				((UIElement)checkBox_key_e_14).Visibility = (Visibility)0;
				((UIElement)checkBox_key_f_14).Visibility = (Visibility)0;
				((UIElement)checkBox_key_12_1_14).Visibility = (Visibility)0;
				((FrameworkElement)grid_KB_ALL).Width = 1087.0;
			}
			else
			{
				((UIElement)checkBox_key_32_JP3C).Visibility = (Visibility)1;
				((UIElement)checkBox_key_32).Visibility = (Visibility)0;
			}
			break;
		case 1:
			((FrameworkElement)checkBox_key_20).Tag = string.Empty;
			((FrameworkElement)checkBox_key_2b).Tag = string.Empty;
			((FrameworkElement)checkBox_key_2d).Tag = string.Empty;
			((UIElement)checkBox_key_2e2f).Visibility = (Visibility)0;
			((FrameworkElement)checkBox_key_4c).Tag = string.Empty;
			((FrameworkElement)checkBox_key_4d).Tag = string.Empty;
			((UIElement)checkBox_key_5373).Visibility = (Visibility)0;
			((FrameworkElement)checkBox_key_6061).Tag = "Caps Lock";
			((FrameworkElement)checkBox_key_6b).Tag = string.Empty;
			((FrameworkElement)checkBox_key_6c).Tag = "UK";
			((UIElement)checkBox_key_6e).Visibility = (Visibility)0;
			((FrameworkElement)checkBox_key_6e).Tag = "UK";
			((UIElement)checkBox_key_6f).Visibility = (Visibility)0;
			((UIElement)checkBox_key_80).Visibility = (Visibility)0;
			((UIElement)checkBox_key_82).Visibility = (Visibility)0;
			((UIElement)checkBox_key_8a).Visibility = (Visibility)0;
			((UIElement)checkBox_key_8b).Visibility = (Visibility)0;
			((UIElement)checkBox_key_8c).Visibility = (Visibility)0;
			((UIElement)checkBox_key_8d8e).Visibility = (Visibility)0;
			((FrameworkElement)checkBox_key_8d8e).Tag = "UK";
			((UIElement)checkBox_key_a5a9).Visibility = (Visibility)0;
			((FrameworkElement)checkBox_key_aa).Tag = "Alt Gr";
			((FrameworkElement)checkBox_key_ab).Tag = null;
			((UIElement)checkBox_key_4e4f).Visibility = (Visibility)1;
			((UIElement)checkBox_key_53).Visibility = (Visibility)1;
			((UIElement)checkBox_key_73).Visibility = (Visibility)1;
			((UIElement)checkBox_key_6d6f).Visibility = (Visibility)1;
			((UIElement)checkBox_key_a5).Visibility = (Visibility)1;
			((UIElement)checkBox_key_8082).Visibility = (Visibility)1;
			((UIElement)checkBox_key_8a_BR).Visibility = (Visibility)1;
			if (Global.KB.IsCustom3ColKB())
			{
				((UIElement)checkBox_key_10_JP3C).Visibility = (Visibility)1;
				((UIElement)checkBox_key_11_JP3C).Visibility = (Visibility)1;
				((UIElement)checkBox_key_12_JP3C).Visibility = (Visibility)1;
				((UIElement)checkBox_key_30_JP3C).Visibility = (Visibility)1;
				((UIElement)checkBox_key_31_JP3C).Visibility = (Visibility)1;
				((UIElement)checkBox_key_32_JP3C).Visibility = (Visibility)1;
				((UIElement)checkBox_key_b1_JP3C).Visibility = (Visibility)1;
				((UIElement)checkBox_key_b2_JP3C).Visibility = (Visibility)1;
				((UIElement)checkBox_key_b3_JP3C).Visibility = (Visibility)1;
				((UIElement)checkBox_key_8f_JP3C).Visibility = (Visibility)1;
				((UIElement)checkBox_key_ae_JP3C).Visibility = (Visibility)1;
				((UIElement)checkBox_key_af_JP3C).Visibility = (Visibility)1;
				((UIElement)checkBox_key_b0_JP3C).Visibility = (Visibility)1;
				((UIElement)checkBox_key_8d8e_JP3C).Visibility = (Visibility)1;
				((UIElement)checkBox_key_8f).Visibility = (Visibility)0;
				((UIElement)checkBox_key_ae).Visibility = (Visibility)0;
				((UIElement)checkBox_key_af).Visibility = (Visibility)0;
				((UIElement)checkBox_key_b0).Visibility = (Visibility)0;
				((UIElement)checkBox_key_b1).Visibility = (Visibility)0;
				((UIElement)checkBox_key_b2).Visibility = (Visibility)0;
				((UIElement)checkBox_key_10).Visibility = (Visibility)0;
				((UIElement)checkBox_key_11).Visibility = (Visibility)0;
				((UIElement)checkBox_key_12).Visibility = (Visibility)0;
				((UIElement)checkBox_key_13).Visibility = (Visibility)0;
				((UIElement)checkBox_key_30).Visibility = (Visibility)0;
				((UIElement)checkBox_key_31).Visibility = (Visibility)0;
				((UIElement)checkBox_key_32).Visibility = (Visibility)0;
				((UIElement)checkBox_key_33).Visibility = (Visibility)0;
				((UIElement)checkBox_key_93b3).Visibility = (Visibility)0;
				((FrameworkElement)grid_KB_ALL).Width = 1380.0;
				((FrameworkElement)RB_KB_Partial_right).Width = 460.0;
			}
			if (InsydeAcpiProt.Read_PanelSize() < 15.0)
			{
				UpdateKBLayout(0);
				break;
			}
			((UIElement)checkBox_key_32_JP3C).Visibility = (Visibility)1;
			((UIElement)checkBox_key_32).Visibility = (Visibility)0;
			break;
		case 2:
			((FrameworkElement)checkBox_key_20).Tag = "JB";
			((FrameworkElement)checkBox_key_2b).Tag = "JB";
			((FrameworkElement)checkBox_key_2d).Tag = "JB";
			((FrameworkElement)checkBox_key_2e).Tag = "JB";
			((FrameworkElement)checkBox_key_4c).Tag = "JB";
			((FrameworkElement)checkBox_key_4d).Tag = "JB";
			((UIElement)checkBox_key_5373).Visibility = (Visibility)0;
			((FrameworkElement)checkBox_key_6061).Tag = "Caps Lock";
			((FrameworkElement)checkBox_key_6b).Tag = "JB";
			((FrameworkElement)checkBox_key_6c).Tag = "JB";
			((UIElement)checkBox_key_6e).Visibility = (Visibility)0;
			((FrameworkElement)checkBox_key_6e).Tag = "JB";
			((ContentControl)checkBox_key_6e).Content = "6e";
			((UIElement)checkBox_key_6f).Visibility = (Visibility)0;
			((UIElement)checkBox_key_8082).Visibility = (Visibility)0;
			((UIElement)checkBox_key_8a).Visibility = (Visibility)0;
			((UIElement)checkBox_key_8b).Visibility = (Visibility)0;
			((UIElement)checkBox_key_8c).Visibility = (Visibility)0;
			((FrameworkElement)checkBox_key_8d_JP).Tag = "JB";
			((UIElement)checkBox_key_a5).Visibility = (Visibility)0;
			((FrameworkElement)checkBox_key_aa).Tag = "JB";
			((FrameworkElement)checkBox_key_ab).Tag = "Alt";
			((FrameworkElement)checkBox_key_ac).Tag = "JB";
			((UIElement)checkBox_key_2e2f).Visibility = (Visibility)1;
			((UIElement)checkBox_key_4e4f).Visibility = (Visibility)1;
			((UIElement)checkBox_key_53).Visibility = (Visibility)1;
			((UIElement)checkBox_key_73).Visibility = (Visibility)1;
			((UIElement)checkBox_key_6d6f).Visibility = (Visibility)1;
			((UIElement)checkBox_key_80).Visibility = (Visibility)1;
			((UIElement)checkBox_key_82).Visibility = (Visibility)1;
			((UIElement)checkBox_key_8d8e).Visibility = (Visibility)1;
			((UIElement)checkBox_key_a5a9).Visibility = (Visibility)1;
			((UIElement)checkBox_key_8a_BR).Visibility = (Visibility)1;
			if (Global.KB.IsCustom3ColKB())
			{
				((UIElement)checkBox_key_8e).Visibility = (Visibility)1;
				((UIElement)checkBox_key_8f).Visibility = (Visibility)1;
				((UIElement)checkBox_key_ae).Visibility = (Visibility)1;
				((UIElement)checkBox_key_af).Visibility = (Visibility)1;
				((UIElement)checkBox_key_b0).Visibility = (Visibility)1;
				((UIElement)checkBox_key_b1).Visibility = (Visibility)1;
				((UIElement)checkBox_key_b2).Visibility = (Visibility)1;
				((UIElement)checkBox_key_10).Visibility = (Visibility)1;
				((UIElement)checkBox_key_11).Visibility = (Visibility)1;
				((UIElement)checkBox_key_12).Visibility = (Visibility)1;
				((UIElement)checkBox_key_13).Visibility = (Visibility)1;
				((UIElement)checkBox_key_30).Visibility = (Visibility)1;
				((UIElement)checkBox_key_31).Visibility = (Visibility)1;
				((UIElement)checkBox_key_32).Visibility = (Visibility)1;
				((UIElement)checkBox_key_33).Visibility = (Visibility)1;
				((UIElement)checkBox_key_5373).Visibility = (Visibility)1;
				((UIElement)checkBox_key_93b3).Visibility = (Visibility)1;
				((UIElement)checkBox_key_10_JP3C).Visibility = (Visibility)0;
				((UIElement)checkBox_key_11_JP3C).Visibility = (Visibility)0;
				((UIElement)checkBox_key_12_JP3C).Visibility = (Visibility)0;
				((UIElement)checkBox_key_30_JP3C).Visibility = (Visibility)0;
				((UIElement)checkBox_key_31_JP3C).Visibility = (Visibility)0;
				((UIElement)checkBox_key_32_JP3C).Visibility = (Visibility)0;
				((UIElement)checkBox_key_b1_JP3C).Visibility = (Visibility)0;
				((UIElement)checkBox_key_b2_JP3C).Visibility = (Visibility)0;
				((UIElement)checkBox_key_b3_JP3C).Visibility = (Visibility)0;
				((UIElement)checkBox_key_8f_JP3C).Visibility = (Visibility)0;
				((UIElement)checkBox_key_ae_JP3C).Visibility = (Visibility)0;
				((UIElement)checkBox_key_af_JP3C).Visibility = (Visibility)0;
				((UIElement)checkBox_key_b0_JP3C).Visibility = (Visibility)0;
				((UIElement)checkBox_key_8d8e_JP3C).Visibility = (Visibility)0;
				((FrameworkElement)grid_KB_ALL).Width = 1320.0;
				((FrameworkElement)RB_KB_Partial_right).Width = 400.0;
			}
			if (InsydeAcpiProt.Read_PanelSize() < 15.0)
			{
				UpdateKBLayout(0);
				break;
			}
			((UIElement)checkBox_key_32_JP3C).Visibility = (Visibility)1;
			((UIElement)checkBox_key_32).Visibility = (Visibility)0;
			break;
		case 3:
			((FrameworkElement)checkBox_key_20).Tag = string.Empty;
			((FrameworkElement)checkBox_key_2b).Tag = string.Empty;
			((FrameworkElement)checkBox_key_2d).Tag = string.Empty;
			((UIElement)checkBox_key_2e2f).Visibility = (Visibility)0;
			((FrameworkElement)checkBox_key_4c).Tag = "BR";
			((FrameworkElement)checkBox_key_4d).Tag = "BR";
			((FrameworkElement)checkBox_key_6061).Tag = "BR";
			((FrameworkElement)checkBox_key_6b).Tag = "BR";
			((FrameworkElement)checkBox_key_6c).Tag = "BR";
			((UIElement)checkBox_key_6e).Visibility = (Visibility)0;
			((FrameworkElement)checkBox_key_6e).Tag = "BR";
			((UIElement)checkBox_key_6f).Visibility = (Visibility)0;
			((UIElement)checkBox_key_80).Visibility = (Visibility)0;
			((UIElement)checkBox_key_82).Visibility = (Visibility)0;
			((UIElement)checkBox_key_8a_BR).Visibility = (Visibility)0;
			((FrameworkElement)checkBox_key_8d_BR).Tag = "BR";
			((UIElement)checkBox_key_a5a9).Visibility = (Visibility)0;
			((FrameworkElement)checkBox_key_aa).Tag = "Alt Gr";
			((FrameworkElement)checkBox_key_ab).Tag = null;
			((UIElement)checkBox_key_53).Visibility = (Visibility)0;
			((UIElement)checkBox_key_73).Visibility = (Visibility)0;
			((UIElement)checkBox_key_4e4f).Visibility = (Visibility)1;
			((UIElement)checkBox_key_6d6f).Visibility = (Visibility)1;
			((UIElement)checkBox_key_8082).Visibility = (Visibility)1;
			((UIElement)checkBox_key_8a).Visibility = (Visibility)1;
			((UIElement)checkBox_key_8b).Visibility = (Visibility)1;
			((UIElement)checkBox_key_8c).Visibility = (Visibility)1;
			((UIElement)checkBox_key_8d8e).Visibility = (Visibility)1;
			((FrameworkElement)checkBox_key_8d8e).Tag = "UK";
			((UIElement)checkBox_key_a5).Visibility = (Visibility)1;
			((UIElement)checkBox_key_5373).Visibility = (Visibility)1;
			if (Global.KB.IsCustom3ColKB())
			{
				((UIElement)checkBox_key_10_JP3C).Visibility = (Visibility)1;
				((UIElement)checkBox_key_11_JP3C).Visibility = (Visibility)1;
				((UIElement)checkBox_key_12_JP3C).Visibility = (Visibility)1;
				((UIElement)checkBox_key_30_JP3C).Visibility = (Visibility)1;
				((UIElement)checkBox_key_31_JP3C).Visibility = (Visibility)1;
				((UIElement)checkBox_key_32_JP3C).Visibility = (Visibility)1;
				((UIElement)checkBox_key_b1_JP3C).Visibility = (Visibility)1;
				((UIElement)checkBox_key_b2_JP3C).Visibility = (Visibility)1;
				((UIElement)checkBox_key_b3_JP3C).Visibility = (Visibility)1;
				((UIElement)checkBox_key_8f_JP3C).Visibility = (Visibility)1;
				((UIElement)checkBox_key_ae_JP3C).Visibility = (Visibility)1;
				((UIElement)checkBox_key_af_JP3C).Visibility = (Visibility)1;
				((UIElement)checkBox_key_b0_JP3C).Visibility = (Visibility)1;
				((UIElement)checkBox_key_8d8e_JP3C).Visibility = (Visibility)1;
				((UIElement)checkBox_key_8f).Visibility = (Visibility)0;
				((UIElement)checkBox_key_ae).Visibility = (Visibility)0;
				((UIElement)checkBox_key_af).Visibility = (Visibility)0;
				((UIElement)checkBox_key_b0).Visibility = (Visibility)0;
				((UIElement)checkBox_key_b1).Visibility = (Visibility)0;
				((UIElement)checkBox_key_b2).Visibility = (Visibility)0;
				((UIElement)checkBox_key_10).Visibility = (Visibility)0;
				((UIElement)checkBox_key_11).Visibility = (Visibility)0;
				((UIElement)checkBox_key_12).Visibility = (Visibility)0;
				((UIElement)checkBox_key_13).Visibility = (Visibility)0;
				((UIElement)checkBox_key_30).Visibility = (Visibility)0;
				((UIElement)checkBox_key_31).Visibility = (Visibility)0;
				((UIElement)checkBox_key_32).Visibility = (Visibility)0;
				((UIElement)checkBox_key_33).Visibility = (Visibility)0;
				((UIElement)checkBox_key_93b3).Visibility = (Visibility)0;
				((FrameworkElement)grid_KB_ALL).Width = 1380.0;
				((FrameworkElement)RB_KB_Partial_right).Width = 460.0;
			}
			if (InsydeAcpiProt.Read_PanelSize() < 15.0)
			{
				UpdateKBLayout(0);
				break;
			}
			((UIElement)checkBox_key_32_JP3C).Visibility = (Visibility)1;
			((UIElement)checkBox_key_32).Visibility = (Visibility)0;
			break;
		}
	}

	public void Init_UI()
	{
		//IL_0609: Unknown result type (might be due to invalid IL or missing references)
		//IL_060e: Unknown result type (might be due to invalid IL or missing references)
		//IL_064a: Unknown result type (might be due to invalid IL or missing references)
		//IL_064f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0659: Expected Obj, but got Unknown
		//IL_0343: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d6: Expected Obj, but got Unknown
		//IL_06d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_06dd: Expected Obj, but got Unknown
		KBType = Global.KB.GetKBType();
		int flexikey_LED_Language = Global.Flexikey_LED_Language;
		switch (KBType)
		{
		case 0:
			((Panel)SP_LED_Mode).Children.Remove((UIElement)(object)SP_RB_Keyboard_PerKey);
			((Panel)SP_LED_Mode).Children.Remove((UIElement)(object)SP_RB_Keyboard_RGB);
			((Panel)SP_LED_Mode).Children.Remove((UIElement)(object)SP_RB_Keyboard_White);
			((ToggleButton)RB_LEDMode_Perkey_Effect).IsChecked = false;
			break;
		case 1:
		{
			Show_UI_KB_ALL(show: true);
			Show_UI_Perkey(0);
			((Panel)SP_LED_Mode).Children.Remove((UIElement)(object)SP_RB_Keyboard_PerKey);
			((Panel)SP_LED_Mode).Children.Remove((UIElement)(object)SP_RB_Keyboard_RGB);
			((UIElement)grid_LED_Speed).Visibility = (Visibility)1;
			((UIElement)Canvas_Perkey_Effect).Visibility = (Visibility)1;
			((UIElement)grid_color).Visibility = (Visibility)1;
			((ToggleButton)RB_LEDMode_Perkey_Effect).IsChecked = false;
			((ToggleButton)RB_LEDMode_White).IsChecked = true;
			if (!Global.KB.SupportWhiteKB6Level())
			{
				InitBrightnessUI(2);
			}
			if (Global.RW_REG.IsFirstRun.Equals(1) || Global.KB.GetCurrentAppVersion().Equals("0.0.0.0"))
			{
				Global.KB.FirstRun();
				Global.RW_REG.IsFirstRun = 0;
			}
			Global.KB.Init();
			UpdateKBLayout(flexikey_LED_Language);
			Color val = default;
			val.R = byte.MaxValue;
			val.G = byte.MaxValue;
			val.B = byte.MaxValue;
			val.A = byte.MaxValue;
			((Panel)grid_KB_ALL).Background = (Brush)new SolidColorBrush(val);
			break;
		}
		case 2:
			Show_UI_Perkey(0);
			Show_UI_KB_ALL(show: true);
			((ToggleButton)RB_LEDMode_KB_ALL).IsChecked = true;
			((Panel)SP_LED_Mode).Children.Remove((UIElement)(object)SP_RB_Keyboard_PerKey);
			((Panel)SP_LED_Mode).Children.Remove((UIElement)(object)SP_RB_Keyboard_White);
			InitBrightnessUI(4);
			UpdateKBLayout(flexikey_LED_Language);
			if (Global.RW_REG.IsFirstRun.Equals(1) || Global.KB.GetCurrentAppVersion().Equals("0.0.0.0"))
			{
				Global.KB.FirstRun();
				Global.RW_REG.IsFirstRun = 0;
			}
			Global.KB.Init();
			break;
		case 3:
			Show_UI_KB_ALL(show: false);
			Show_UI_KB_Partial(show: false);
			Show_UI_KB_Effect(show: false);
			((Panel)SP_LED_Mode).Children.Remove((UIElement)(object)SP_RB_Keyboard_RGB);
			((Panel)SP_LED_Mode).Children.Remove((UIElement)(object)SP_RB_Keyboard_White);
			InitBrightnessUI(4);
			InitPerkeyIo();
			GetPerkeyLayoutInfo(ref PerKeyType, ref PerKeyLang);
			UpdateKBLayout(PerKeyLang);
			if (Global.RW_REG.IsFirstRun.Equals(1) || Global.KB.GetCurrentAppVersion().Equals("0.0.0.0"))
			{
				Global.KB.FirstRun();
				Global.RW_REG.IsFirstRun = 0;
				if (Global.KB.SupportPerkeyCustomStatic())
				{
					PerkeyFirstRunStaticColor(Global.KB.PerkeyCustomDefaultStaticColor());
				}
			}
			Global.KB.Init();
			if (Global.KB.SupportPerkeyNewEffect())
			{
				((UIElement)canvas_perkey_Wave).Visibility = (Visibility)1;
				((UIElement)canvas_perkey_Scan).Visibility = (Visibility)1;
				((UIElement)canvas_perkey_Random).Visibility = (Visibility)1;
				((UIElement)canvas_perkey_Snake).Visibility = (Visibility)1;
			}
			else
			{
				((UIElement)canvas_perkey_Wave_V1p19).Visibility = (Visibility)1;
				((UIElement)canvas_perkey_Scan_V1p19).Visibility = (Visibility)1;
				((UIElement)canvas_perkey_Random_V1p19).Visibility = (Visibility)1;
				((UIElement)canvas_perkey_Snake_V1p19).Visibility = (Visibility)1;
			}
			if (Global.KB.StaticStatus.Equals(1))
			{
				Show_UI_Perkey(1);
			}
			else
			{
				Show_UI_Perkey(2);
			}
			break;
		case 6:
			Show_UI_KB_ALL(show: true);
			Show_UI_Perkey(0);
			((Panel)SP_LED_Mode).Children.Remove((UIElement)(object)SP_RB_Keyboard_PerKey);
			((Panel)SP_LED_Mode).Children.Remove((UIElement)(object)SP_RB_Keyboard_RGB);
			((UIElement)grid_LED_Speed).Visibility = (Visibility)1;
			((UIElement)Canvas_Perkey_Effect).Visibility = (Visibility)1;
			((UIElement)BTN_color_picker).IsEnabled = false;
			((ToggleButton)RB_LEDMode_White).IsChecked = true;
			InitBrightnessUI(4);
			((UIElement)grid_color_picker).Visibility = (Visibility)1;
			((UIElement)grud_10_color_picker).Visibility = (Visibility)1;
			((UIElement)grid_color_picker_Whole).Visibility = (Visibility)0;
			((UIElement)canvas_color__picker_text).Visibility = (Visibility)1;
			((UIElement)ModeRectTop).Visibility = (Visibility)1;
			((UIElement)ModeRect).Visibility = (Visibility)1;
			((UIElement)ModeRectBottom).Visibility = (Visibility)1;
			UpdateKBLayout(flexikey_LED_Language);
			((ToggleButton)RB_LEDMode_Perkey_Effect).IsChecked = false;
			((ToggleButton)RB_LEDMode_White).IsChecked = true;
			if (Global.RW_REG.IsFirstRun.Equals(1) || Global.KB.GetCurrentAppVersion().Equals("0.0.0.0"))
			{
				Global.KB.FirstRun();
				Global.RW_REG.IsFirstRun = 0;
			}
			Global.KB.Init();
			Init_UI_RGB15Color();
			break;
		case 22:
			Show_UI_KB_ALL(show: true);
			Show_UI_Perkey(0);
			((Panel)SP_LED_Mode).Children.Remove((UIElement)(object)SP_RB_Keyboard_PerKey);
			((Panel)SP_LED_Mode).Children.Remove((UIElement)(object)SP_RB_Keyboard_RGB);
			((UIElement)grid_LED_Speed).Visibility = (Visibility)1;
			((UIElement)Canvas_Perkey_Effect).Visibility = (Visibility)1;
			((UIElement)grid_color).Visibility = (Visibility)1;
			((ToggleButton)RB_LEDMode_White).IsChecked = true;
			InitBrightnessUI(4);
			UpdateKBLayout(flexikey_LED_Language);
			if (Global.RW_REG.IsFirstRun.Equals(1) || Global.KB.GetCurrentAppVersion().Equals("0.0.0.0"))
			{
				Global.KB.FirstRun();
				Global.RW_REG.IsFirstRun = 0;
			}
			Global.KB.Init();
			break;
		}
		Color val2 = Global.KB.CustomMainSkin();
		if (val2.R != 0 || val2.G != 0 || val2.B != 0)
		{
			((Control)userControl).BorderBrush = (Brush)new SolidColorBrush(Color.FromArgb(byte.MaxValue, val2.R, val2.G, val2.B));
		}
		Color[] color = new Color[10];
		Global.KB.GetPalette(ref color);
		for (int i = 0; i < 10; i++)
		{
			if (color[i].R != 0 || color[i].G != 0 || color[i].B != 0)
			{
				Brush borderBrush = (Brush)new SolidColorBrush(Color.FromArgb(byte.MaxValue, color[i].R, color[i].G, color[i].B));
				if (i.Equals(0))
				{
					((Control)BTN_color_plate_pink).BorderBrush = borderBrush;
				}
				else if (i.Equals(1))
				{
					((Control)BTN_color_plate_purple).BorderBrush = borderBrush;
				}
				else if (i.Equals(2))
				{
					((Control)BTN_color_plate_bule).BorderBrush = borderBrush;
				}
				else if (i.Equals(3))
				{
					((Control)BTN_color_plate_sky_blue).BorderBrush = borderBrush;
				}
				else if (i.Equals(4))
				{
					((Control)BTN_color_plate_green).BorderBrush = borderBrush;
				}
				else if (i.Equals(5))
				{
					((Control)BTN_color_plate_yellow).BorderBrush = borderBrush;
				}
				else if (i.Equals(6))
				{
					((Control)BTN_color_plate_orange).BorderBrush = borderBrush;
				}
				else if (i.Equals(7))
				{
					((Control)BTN_color_plate_red).BorderBrush = borderBrush;
				}
				else if (i.Equals(8))
				{
					((Control)BTN_color_plate_white).BorderBrush = borderBrush;
				}
				else if (i.Equals(9))
				{
					((Control)BTN_color_plate_black).BorderBrush = borderBrush;
				}
			}
		}
		if (Global.KB.SupportLogo())
		{
			((UIElement)SP_RB_Around_Device).Visibility = (Visibility)0;
		}
		else
		{
			((Panel)SP_RB_Around_Device).Children.Remove((UIElement)(object)RB_LEDMode_LOGO);
		}
		if (Global.KB.SupportLightbar())
		{
			((UIElement)SP_RB_Around_Device).Visibility = (Visibility)0;
		}
		else
		{
			((Panel)SP_RB_Around_Device).Children.Remove((UIElement)(object)RB_LEDMode_LightBar);
		}
		if (!Global.KB.SupportLogo() && !Global.KB.SupportLightbar())
		{
			((Panel)SP_LED_Mode).Children.Remove((UIElement)(object)SP_RB_Around_Device);
		}
		if (Global.KB.SupportOverrideBootEffect())
		{
			((UIElement)ChkKBSelectBootEffect).Visibility = (Visibility)0;
		}
		else
		{
			((UIElement)ChkKBSelectBootEffect).Visibility = (Visibility)1;
		}
		List<int> list = new List<int>();
		for (int j = 0; j < 256; j++)
		{
			list.Add(j);
		}
		((ItemsControl)txt_color_red).ItemsSource = list;
		((ItemsControl)txt_color_green).ItemsSource = list;
		((ItemsControl)txt_color_blue).ItemsSource = list;
		if (KBType == 3)
		{
			kbl = GetAllKeyLocation();
		}
		List<int> list2 = new List<int>();
		for (int k = 0; k < 60; k++)
		{
			list2.Add(k);
		}
		((ItemsControl)SleepTimerSecCustom).ItemsSource = list2;
		((ItemsControl)SleepTimerMinCustom).ItemsSource = list2;
		list2 = new List<int>();
		for (int l = 0; l < 2; l++)
		{
			list2.Add(l);
		}
		((ItemsControl)SleepTimerHourCustom).ItemsSource = list2;
		if (KBType != 0)
		{
			LoadKBSleepTimer();
		}
		LoadMultiLang();
		KBModule kB = Global.KB;
		kB.UpdateBrightness = (EventHandler)Delegate.Combine(kB.UpdateBrightness, new EventHandler(UpdateBrightnessEvent));
		KBModule kB2 = Global.KB;
		kB2.UpdateUILanguage = (EventHandler)Delegate.Combine(kB2.UpdateUILanguage, new EventHandler(UpdateUILanguageEvent));
		KBModule kB3 = Global.KB;
		kB3.CloseUI = (EventHandler)Delegate.Combine(kB3.CloseUI, new EventHandler(ClosingUIEvent));
		KBModule kB4 = Global.KB;
		kB4.UpdateToggleRGB = (EventHandler)Delegate.Combine(kB4.UpdateToggleRGB, new EventHandler(UpdateToggleRGBEvent));
		Global.KB.Arg001_GetEvent += Arg001_GetEventHandler;
		if (Global.KB.SupportLightbar_x170())
		{
			if (X170LB.Init())
			{
				x170LightBar_InitStatus = true;
			}
			else
			{
				((Panel)SP_LED_Mode).Children.Remove((UIElement)(object)SP_RB_X170_Device);
			}
		}
		else
		{
			((Panel)SP_LED_Mode).Children.Remove((UIElement)(object)SP_RB_X170_Device);
		}
	}

	private void Init_UI_RGB15Color()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		BitmapImage val = new BitmapImage();
		val.BeginInit();
		int num = 0;
		if (Global.KB.CustomID() == 0)
		{
			if (System_ManufacturerName.Contains("MONSTER"))
			{
				num = 6;
			}
		}
		else
		{
			num = Global.KB.CustomID();
		}
		switch (num)
		{
		case 1:
			val.UriSource = new Uri("Image/Page_LEDdevice/Color_Picker/15color_plate_custom1.png", UriKind.Relative);
			break;
		case 5:
			val.UriSource = new Uri("Image/Page_LEDdevice/Color_Picker/15color_plate_custom5.png", UriKind.Relative);
			break;
		case 6:
			val.UriSource = new Uri("Image/Page_LEDdevice/Color_Picker/16color_plate_layer4.png", UriKind.Relative);
			break;
		default:
			val.UriSource = new Uri("Image/Page_LEDdevice/Color_Picker/15color_plate_layer4.png", UriKind.Relative);
			break;
		}
		val.EndInit();
		image_color_picker_whole.Source = (ImageSource)(object)val;
	}

	private void InitBrightnessUI(int level)
	{
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		if (level.Equals(2))
		{
			((RangeBase)KbBrightnessSlider).Maximum = level;
			((UIElement)brightness_5_tb).Visibility = (Visibility)2;
			((UIElement)brightness_4_tb).Visibility = (Visibility)2;
			((UIElement)brightness_3_tb).Visibility = (Visibility)2;
			((FrameworkElement)brightness_2_tb).Margin = new Thickness(0.0, 29.75, 10.0, 0.0);
			((FrameworkElement)brightness_1_tb).Margin = new Thickness(0.0, 187.0, 10.0, 0.0);
		}
		else if (level.Equals(4))
		{
			((RangeBase)KbBrightnessSlider).Maximum = level;
			((UIElement)brightness_5_tb).Visibility = (Visibility)2;
			((FrameworkElement)brightness_4_tb).Margin = new Thickness(0.0, 29.75, 10.0, 0.0);
			((FrameworkElement)brightness_3_tb).Margin = new Thickness(0.0, 108.5, 10.0, 0.0);
			((FrameworkElement)brightness_2_tb).Margin = new Thickness(0.0, 187.0, 10.0, 0.0);
			((FrameworkElement)brightness_1_tb).Margin = new Thickness(0.0, 265.0, 10.0, 0.0);
		}
	}

	private void GetPerkeyLayoutInfo(ref int _perkey_type, ref int _perkey_language)
	{
		byte[] array = new byte[1];
		GetLedData(17, 1, array, Convert.ToByte(array.Length));
		_perkey_language = array[0] & 0xF;
		_perkey_type = (array[0] >> 4) & 0xF;
	}

	private List<KeyBoardLocation> GetAllKeyLocation()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected Obj, but got Unknown
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		List<KeyBoardLocation> list = new List<KeyBoardLocation>();
		foreach (CheckBox child in ((Panel)canvas_kb).Children)
		{
			CheckBox val = child;
			if ((int)((UIElement)val).Visibility == 0)
			{
				Thickness margin = ((FrameworkElement)canvas_KB_layout).Margin;
				double left = margin.Left;
				margin = ((FrameworkElement)canvas_KB_layout).Margin;
				double top = margin.Top;
				object value = ((DependencyObject)val).GetValue(Canvas.LeftProperty);
				object value2 = ((DependencyObject)val).GetValue(Canvas.TopProperty);
				KeyBoardLocation item = new KeyBoardLocation
				{
					Name = ((FrameworkElement)val).Name,
					LeftPoint = (double)value + left,
					TopPoint = (double)value2 + top,
					RightPoint = (double)value + left + ((FrameworkElement)val).Width,
					BottomPoint = (double)value2 + top + ((FrameworkElement)val).Height
				};
				list.Add(item);
			}
		}
		return list;
	}

	private void LoadMultiLang()
	{
		T_LedMode.Text = Global.MultiLang.Translation("_LEDMode");
		((ContentControl)RB_LEDMode_Perkey_static).Content = Global.MultiLang.Translation("_Keyboard");
		((ContentControl)RB_LEDMode_Perkey_Effect).Content = Global.MultiLang.Translation("_KeyboardEffect");
		((ContentControl)RB_LEDMode_KB_ALL).Content = Global.MultiLang.Translation("_KeyboardAll");
		((ContentControl)RB_LEDMode_KB_Partial).Content = Global.MultiLang.Translation("_KeyboardPartial");
		((ContentControl)RB_LEDMode_KB_Effect).Content = ((ContentControl)RB_LEDMode_Perkey_Effect).Content;
		((ContentControl)RB_LEDMode_White).Content = ((ContentControl)RB_LEDMode_Perkey_static).Content;
		((ContentControl)RB_LEDMode_LOGO).Content = Global.MultiLang.Translation("_LOGOLed");
		((ContentControl)RB_LEDMode_LightBar).Content = Global.MultiLang.Translation("_LightBar");
		((ContentControl)RB_LEDMode_LightBarX170).Content = Global.MultiLang.Translation("_LightBar");
		((ContentControl)label_kb_LedSpeed).Content = Global.MultiLang.Translation("_LEDSpeed");
		((ContentControl)label_kb_brightness).Content = Global.MultiLang.Translation("_Brightness");
		((FrameworkElement)SleepTimerHourCustom).Tag = Global.MultiLang.Translation("_H");
		((FrameworkElement)SleepTimerMinCustom).Tag = Global.MultiLang.Translation("_M");
		((FrameworkElement)SleepTimerSecCustom).Tag = Global.MultiLang.Translation("_S");
		((ContentControl)label_kb_sleep_timer).Content = Global.MultiLang.Translation("_KeyboardSleepTimer");
		((ContentControl)RB_KBSleepTimer_OFF).Content = Global.MultiLang.Translation("_DISABLE");
		((ContentControl)RB_KBSleepTimer_ON).Content = Global.MultiLang.Translation("_Enable");
		T_Blue.Text = Global.MultiLang.Translation("_Blue") + ":";
		T_Green.Text = Global.MultiLang.Translation("_Green") + ":";
		T_Read.Text = Global.MultiLang.Translation("_Red") + ":";
		((ContentControl)BTN_Restore_PerKey_static).Content = Global.MultiLang.Translation("_Restore");
		((FrameworkElement)RB_PerKey_Effect_wave).ToolTip = Global.MultiLang.Translation("_WaveMode");
		((FrameworkElement)RB_PerKey_Effect_Breath).ToolTip = Global.MultiLang.Translation("_BreatheMode");
		((FrameworkElement)RB_PerKey_Effect_Scan).ToolTip = Global.MultiLang.Translation("_ScanMode");
		((FrameworkElement)RB_PerKey_Effect_Blink).ToolTip = Global.MultiLang.Translation("_BlinkMode");
		((FrameworkElement)RB_PerKey_Effect_Random).ToolTip = Global.MultiLang.Translation("_RandomMode");
		((FrameworkElement)RB_PerKey_Effect_ripple).ToolTip = Global.MultiLang.Translation("_RippleMode");
		((FrameworkElement)RB_PerKey_Effect_Snake).ToolTip = Global.MultiLang.Translation("_SnakeMode");
		textBlock_WSS.Text = ((FrameworkElement)RB_PerKey_Effect_wave).ToolTip.ToString();
		textBlock_WSS1.Text = ((FrameworkElement)RB_PerKey_Effect_Scan).ToolTip.ToString();
		textBlock_WSS3.Text = ((FrameworkElement)RB_PerKey_Effect_Random).ToolTip.ToString();
		textBlock_WSS2.Text = ((FrameworkElement)RB_PerKey_Effect_Snake).ToolTip.ToString();
		((ContentControl)RB_Perkey_Breath_random).Content = Global.MultiLang.Translation("_Random");
		((ContentControl)RB_Perkey_Breath_custom).Content = Global.MultiLang.Translation("_Custom");
		((ContentControl)RB_Perkey_Scan_Random).Content = ((ContentControl)RB_Perkey_Breath_random).Content;
		((ContentControl)RB_Perkey_Scan_Custom).Content = ((ContentControl)RB_Perkey_Breath_custom).Content;
		((ContentControl)RB_Perkey_Scan_Color1).Content = "Color1";
		((ContentControl)RB_Perkey_Scan_Color2).Content = "Color2";
		((ContentControl)RB_Perkey_Blink_random).Content = ((ContentControl)RB_Perkey_Breath_random).Content;
		((ContentControl)RB_Perkey_Blink_custom).Content = ((ContentControl)RB_Perkey_Breath_custom).Content;
		((ContentControl)RB_Perkey_Random_random).Content = ((ContentControl)RB_Perkey_Breath_random).Content;
		((ContentControl)RB_Perkey_Random_custom).Content = ((ContentControl)RB_Perkey_Breath_custom).Content;
		((ContentControl)RB_Perkey_Ripple_random).Content = ((ContentControl)RB_Perkey_Breath_random).Content;
		((ContentControl)RB_Perkey_Ripple_custom).Content = ((ContentControl)RB_Perkey_Breath_custom).Content;
		((ContentControl)RB_Perkey_Ripple_Ripple).Content = Global.MultiLang.Translation("_Ripple");
		((ContentControl)RB_Perkey_Ripple_Reactive).Content = Global.MultiLang.Translation("_Reactive");
		((ContentControl)RB_Wave_Default).Content = Global.MultiLang.Translation("_Default");
		((ContentControl)RB_Wave_Custom).Content = ((ContentControl)RB_Perkey_Breath_custom).Content;
		((ContentControl)RB_Snake_Random).Content = ((ContentControl)RB_Perkey_Breath_random).Content;
		((ContentControl)RB_Snake_Custom).Content = ((ContentControl)RB_Perkey_Breath_custom).Content;
		((FrameworkElement)RB_KB_Effect_wave).ToolTip = Global.MultiLang.Translation("_WaveMode");
		((FrameworkElement)RB_KB_Effect_Breath).ToolTip = Global.MultiLang.Translation("_BreatheMode");
		((FrameworkElement)RB_KB_Effect_cycle).ToolTip = Global.MultiLang.Translation("_CycleMode");
		((FrameworkElement)RB_KB_Effect_random).ToolTip = Global.MultiLang.Translation("_RandomMode");
		((FrameworkElement)RB_KB_Effect_Flash).ToolTip = Global.MultiLang.Translation("_FlashMode");
		((FrameworkElement)RB_KB_Effect_Dance).ToolTip = Global.MultiLang.Translation("_DanceMode");
		((FrameworkElement)RB_KB_Effect_Tempo).ToolTip = Global.MultiLang.Translation("_TempoMode");
		((ContentControl)RB_KB_Partial_left).Content = Global.MultiLang.Translation("_Left");
		((ContentControl)RB_KB_Partial_Mid).Content = Global.MultiLang.Translation("_Mid");
		((ContentControl)RB_KB_Partial_right).Content = Global.MultiLang.Translation("_Right");
		((ContentControl)ChkKBSelectBootEffect).Content = Global.MultiLang.Translation("_SelectBootEffect");
		((FrameworkElement)RB_x170_Effect_Static).ToolTip = Global.MultiLang.Translation("_Static");
		((FrameworkElement)RB_x170_Effect_Breath).ToolTip = Global.MultiLang.Translation("_BreatheMode");
		((FrameworkElement)RB_x170_Effect_Blink).ToolTip = Global.MultiLang.Translation("_BlinkMode");
		((FrameworkElement)RB_x170_Effect_ColorCycle).ToolTip = Global.MultiLang.Translation("_CycleMode");
		((FrameworkElement)RB_x170_Effect_Meteor).ToolTip = Global.MultiLang.Translation("_Meteor");
		((FrameworkElement)RB_x170_Effect_wave).ToolTip = Global.MultiLang.Translation("_WaveMode");
		((FrameworkElement)RB_x170_Effect_ripple).ToolTip = Global.MultiLang.Translation("_RippleMode");
		((FrameworkElement)RB_x170_Effect_Random).ToolTip = Global.MultiLang.Translation("_RandomMode");
		T_Effect_name_Static.Text = ((FrameworkElement)RB_x170_Effect_Static).ToolTip.ToString();
		T_Effect_name_ColorCycle.Text = ((FrameworkElement)RB_x170_Effect_ColorCycle).ToolTip.ToString();
		T_Effect_name_Wave.Text = ((FrameworkElement)RB_x170_Effect_wave).ToolTip.ToString();
		T_Effect_name_Ripple.Text = ((FrameworkElement)RB_x170_Effect_ripple).ToolTip.ToString();
		T_Effect_name_Random.Text = ((FrameworkElement)RB_x170_Effect_Random).ToolTip.ToString();
		((ContentControl)RB_X170_Breath_random).Content = Global.MultiLang.Translation("_Random");
		((ContentControl)RB_X170_Breath_custom).Content = Global.MultiLang.Translation("_Custom");
		((ContentControl)RB_X170_Blink_random).Content = Global.MultiLang.Translation("_Random");
		((ContentControl)RB_X170_Blink_custom).Content = Global.MultiLang.Translation("_Custom");
		((ContentControl)RB_X170_Meteor_random).Content = Global.MultiLang.Translation("_Random");
		((ContentControl)RB_X170_Meteor_custom).Content = Global.MultiLang.Translation("_Custom");
	}

	private void RB_LEDMode_Perkey_static_Click(object sender, RoutedEventArgs e)
	{
		Show_UI_Perkey(1);
		UpdateRGBText();
		Global.KB.StaticStatus = 1;
		EnableLightBar();
		if (Global.KB.SupportOverrideBootEffect())
		{
			((UIElement)ChkKBSelectBootEffect).IsEnabled = true;
		}
	}

	private void RB_LEDMode_Perkey_Effect_Click(object sender, RoutedEventArgs e)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		foreach (CheckBox child in ((Panel)canvas_kb).Children)
		{
			((ToggleButton)child).IsChecked = false;
		}
		Show_UI_Perkey(2);
		UpdateRGBText();
		DisableLightBar();
		if (Global.KB.SupportOverrideBootEffect())
		{
			((UIElement)ChkKBSelectBootEffect).IsEnabled = true;
		}
	}

	private void RB_LEDMode_KB_ALL_Click(object sender, RoutedEventArgs e)
	{
		Show_UI_KB_ALL(show: true);
		UpdateRGBText();
		Set_color();
		EnableLightBar();
	}

	private void RB_LEDMode_KB_Partial_Click(object sender, RoutedEventArgs e)
	{
		Show_UI_KB_Partial(show: true);
		UpdateRGBText();
		Set_color();
		EnableLightBar();
	}

	private void RB_LEDMode_KB_Effect_Click(object sender, RoutedEventArgs e)
	{
		Show_UI_KB_Effect(show: true);
		InitKeyboardEffect();
		DisableLightBar();
	}

	private void UpdatePartialKBUI()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected Obj, but got Unknown
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected Obj, but got Unknown
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Expected Obj, but got Unknown
		((Control)RB_KB_Partial_left).Background = (Brush)new SolidColorBrush(Global.KB.GetRGBLeftColor());
		((Control)RB_KB_Partial_Mid).Background = (Brush)new SolidColorBrush(Global.KB.GetRGBMidColor());
		((Control)RB_KB_Partial_right).Background = (Brush)new SolidColorBrush(Global.KB.GetRGBRightColor());
	}

	private void UpdateAllKBUI()
	{
		((DispatcherObject)this).Dispatcher.BeginInvoke((Delegate)(Action)(() =>
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Expected Obj, but got Unknown
			string[] array = new string[6] { "UpdateAllKBUI R=", null, null, null, null, null };
			Color rGBAllColor = Global.KB.GetRGBAllColor();
			array[1] = rGBAllColor.R.ToString();
			array[2] = " G=";
			rGBAllColor = Global.KB.GetRGBAllColor();
			array[3] = rGBAllColor.G.ToString();
			array[4] = " B=";
			rGBAllColor = Global.KB.GetRGBAllColor();
			array[5] = rGBAllColor.B.ToString();
			ClevoLog.Write(string.Concat(array));
			((Panel)grid_KB_ALL).Background = (Brush)new SolidColorBrush(Global.KB.GetRGBAllColor());
		}), Array.Empty<object>());
	}

	private void InitRgbStackPanel()
	{
		if (Global.KB.Mode == 8)
		{
			Show_UI_KB_Partial(show: false);
			Show_UI_KB_ALL(show: true);
			((ToggleButton)RB_LEDMode_KB_Partial).IsChecked = false;
			((ToggleButton)RB_LEDMode_KB_Effect).IsChecked = false;
			((ToggleButton)RB_LEDMode_KB_ALL).IsChecked = true;
			UpdateRGBText();
			UpdateAllKBUI();
		}
		else if (Global.KB.Mode == 1)
		{
			Show_UI_KB_Partial(show: true);
			((ToggleButton)RB_LEDMode_KB_ALL).IsChecked = false;
			((ToggleButton)RB_LEDMode_KB_Effect).IsChecked = false;
			((ToggleButton)RB_LEDMode_KB_Partial).IsChecked = true;
			UpdateRGBText();
			UpdatePartialKBUI();
		}
		else
		{
			Show_UI_KB_Effect(show: true);
			((ToggleButton)RB_LEDMode_KB_ALL).IsChecked = false;
			((ToggleButton)RB_LEDMode_KB_Partial).IsChecked = false;
			((ToggleButton)RB_LEDMode_KB_Effect).IsChecked = true;
			InitKeyboardEffect();
			DisableLightBar();
		}
	}

	private void Show_UI_KB_ALL(bool show)
	{
		if (show)
		{
			((UIElement)grid_KB_ALL).Visibility = (Visibility)0;
			if (Global.KB.Status.Equals(0))
			{
				((UIElement)grid_color).IsEnabled = false;
			}
			else
			{
				((UIElement)grid_color).IsEnabled = true;
			}
			Show_UI_KB_Partial(show: false);
			Show_UI_KB_Effect(show: false);
		}
		else
		{
			((UIElement)grid_KB_ALL).Visibility = (Visibility)1;
		}
	}

	private void Show_UI_KB_Partial(bool show)
	{
		if (show)
		{
			((UIElement)grid_KB_Partial).Visibility = (Visibility)0;
			((UIElement)canvas_KB_layout).IsEnabled = false;
			((UIElement)canvas_KB_layout).IsHitTestVisible = false;
			if (Global.KB.Status.Equals(0))
			{
				((UIElement)grid_color).IsEnabled = false;
			}
			else
			{
				((UIElement)grid_color).IsEnabled = true;
			}
			Show_UI_KB_ALL(show: false);
			Show_UI_KB_Effect(show: false);
		}
		else
		{
			((UIElement)grid_KB_Partial).Visibility = (Visibility)1;
		}
	}

	private void Show_UI_KB_Effect(bool show)
	{
		if (show)
		{
			((UIElement)canvas_KB_layout).IsEnabled = false;
			((UIElement)canvas_KB_layout).IsHitTestVisible = false;
			((UIElement)grid_color).IsEnabled = false;
			((UIElement)Canvas_KB_Effect).Visibility = (Visibility)0;
			Show_UI_KB_ALL(show: false);
			Show_UI_KB_Partial(show: false);
		}
		else
		{
			((UIElement)Canvas_KB_Effect).Visibility = (Visibility)1;
		}
	}

	private void DisableAllKBEffectChecked()
	{
		((ToggleButton)RB_KB_Effect_random).IsChecked = false;
		((ToggleButton)RB_KB_Effect_Breath).IsChecked = false;
		((ToggleButton)RB_KB_Effect_cycle).IsChecked = false;
		((ToggleButton)RB_KB_Effect_wave).IsChecked = false;
		((ToggleButton)RB_KB_Effect_Dance).IsChecked = false;
		((ToggleButton)RB_KB_Effect_Tempo).IsChecked = false;
		((ToggleButton)RB_KB_Effect_Flash).IsChecked = false;
	}

	private void InitKeyboardEffect()
	{
		DisableAllKBEffectChecked();
		switch (Global.KB.Mode)
		{
		case 0:
			((ToggleButton)RB_KB_Effect_random).IsChecked = true;
			T_KB_Effect_mode.Text = ((FrameworkElement)RB_KB_Effect_random).ToolTip.ToString();
			return;
		case 2:
			((ToggleButton)RB_KB_Effect_Breath).IsChecked = true;
			T_KB_Effect_mode.Text = ((FrameworkElement)RB_KB_Effect_Breath).ToolTip.ToString();
			return;
		case 3:
			((ToggleButton)RB_KB_Effect_cycle).IsChecked = true;
			T_KB_Effect_mode.Text = ((FrameworkElement)RB_KB_Effect_cycle).ToolTip.ToString();
			return;
		case 4:
			((ToggleButton)RB_KB_Effect_wave).IsChecked = true;
			T_KB_Effect_mode.Text = ((FrameworkElement)RB_KB_Effect_wave).ToolTip.ToString();
			return;
		case 5:
			((ToggleButton)RB_KB_Effect_Dance).IsChecked = true;
			T_KB_Effect_mode.Text = ((FrameworkElement)RB_KB_Effect_Dance).ToolTip.ToString();
			return;
		case 6:
			((ToggleButton)RB_KB_Effect_Tempo).IsChecked = true;
			T_KB_Effect_mode.Text = ((FrameworkElement)RB_KB_Effect_Tempo).ToolTip.ToString();
			return;
		case 7:
			((ToggleButton)RB_KB_Effect_Flash).IsChecked = true;
			T_KB_Effect_mode.Text = ((FrameworkElement)RB_KB_Effect_Flash).ToolTip.ToString();
			return;
		}
		Global.KB.Mode = 4;
		Global.KB.SetRGB3ParStatusOn();
		Global.KB.SetMode();
		((ToggleButton)RB_KB_Effect_wave).IsChecked = true;
		T_KB_Effect_mode.Text = ((FrameworkElement)RB_KB_Effect_wave).ToolTip.ToString();
	}

	private void UpdateRGBText()
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0849: Unknown result type (might be due to invalid IL or missing references)
		//IL_084e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0863: Unknown result type (might be due to invalid IL or missing references)
		//IL_0868: Unknown result type (might be due to invalid IL or missing references)
		//IL_087d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0882: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_08c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_08cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_08e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_08e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_08fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0901: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0202: Unknown result type (might be due to invalid IL or missing references)
		//IL_0217: Unknown result type (might be due to invalid IL or missing references)
		//IL_021c: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02de: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_098c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0993: Expected Obj, but got Unknown
		//IL_09b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0495: Unknown result type (might be due to invalid IL or missing references)
		//IL_049a: Unknown result type (might be due to invalid IL or missing references)
		//IL_04af: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0403: Unknown result type (might be due to invalid IL or missing references)
		//IL_0408: Unknown result type (might be due to invalid IL or missing references)
		//IL_041d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0422: Unknown result type (might be due to invalid IL or missing references)
		//IL_0394: Unknown result type (might be due to invalid IL or missing references)
		//IL_0399: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_09d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_09de: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a0a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a0f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a3b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a40: Unknown result type (might be due to invalid IL or missing references)
		//IL_0541: Unknown result type (might be due to invalid IL or missing references)
		//IL_0546: Unknown result type (might be due to invalid IL or missing references)
		//IL_055b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0560: Unknown result type (might be due to invalid IL or missing references)
		//IL_0575: Unknown result type (might be due to invalid IL or missing references)
		//IL_057a: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0607: Unknown result type (might be due to invalid IL or missing references)
		//IL_060c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0621: Unknown result type (might be due to invalid IL or missing references)
		//IL_0626: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_07cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_07e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_07e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_07fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0803: Unknown result type (might be due to invalid IL or missing references)
		//IL_0699: Unknown result type (might be due to invalid IL or missing references)
		//IL_069e: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_06cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0745: Unknown result type (might be due to invalid IL or missing references)
		//IL_074a: Unknown result type (might be due to invalid IL or missing references)
		//IL_075f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0764: Unknown result type (might be due to invalid IL or missing references)
		//IL_0779: Unknown result type (might be due to invalid IL or missing references)
		//IL_077e: Unknown result type (might be due to invalid IL or missing references)
		Color val;
		if (((ToggleButton)RB_LEDMode_KB_ALL).IsChecked.HasValue && ((ToggleButton)RB_LEDMode_KB_ALL).IsChecked.Value)
		{
			val = Global.KB.GetRGBAllColor();
			string r = ((int)val.R).ToString();
			val = Global.KB.GetRGBAllColor();
			string g = ((int)val.G).ToString();
			val = Global.KB.GetRGBAllColor();
			SetRGBText(r, g, ((int)val.B).ToString());
			return;
		}
		if (((ToggleButton)RB_LEDMode_KB_Partial).IsChecked.HasValue && ((ToggleButton)RB_LEDMode_KB_Partial).IsChecked.Value)
		{
			if (((ToggleButton)RB_KB_Partial_left).IsChecked.HasValue && ((ToggleButton)RB_KB_Partial_left).IsChecked.Value)
			{
				val = Global.KB.GetRGBLeftColor();
				string r2 = ((int)val.R).ToString();
				val = Global.KB.GetRGBLeftColor();
				string g2 = ((int)val.G).ToString();
				val = Global.KB.GetRGBLeftColor();
				SetRGBText(r2, g2, ((int)val.B).ToString());
			}
			else if (((ToggleButton)RB_KB_Partial_Mid).IsChecked.HasValue && ((ToggleButton)RB_KB_Partial_Mid).IsChecked.Value)
			{
				val = Global.KB.GetRGBMidColor();
				string r3 = ((int)val.R).ToString();
				val = Global.KB.GetRGBMidColor();
				string g3 = ((int)val.G).ToString();
				val = Global.KB.GetRGBMidColor();
				SetRGBText(r3, g3, ((int)val.B).ToString());
			}
			else if (((ToggleButton)RB_KB_Partial_right).IsChecked.HasValue && ((ToggleButton)RB_KB_Partial_right).IsChecked.Value)
			{
				val = Global.KB.GetRGBRightColor();
				string r4 = ((int)val.R).ToString();
				val = Global.KB.GetRGBRightColor();
				string g4 = ((int)val.G).ToString();
				val = Global.KB.GetRGBRightColor();
				SetRGBText(r4, g4, ((int)val.B).ToString());
			}
			return;
		}
		if (((ToggleButton)RB_LEDMode_Perkey_Effect).IsChecked.HasValue && ((ToggleButton)RB_LEDMode_Perkey_Effect).IsChecked.Value)
		{
			if (((ToggleButton)RB_PerKey_Effect_Breath).IsChecked.HasValue && ((ToggleButton)RB_PerKey_Effect_Breath).IsChecked.Value && ((ToggleButton)RB_Perkey_Breath_custom).IsChecked.HasValue && ((ToggleButton)RB_Perkey_Breath_custom).IsChecked.Value)
			{
				val = Global.KB.GetPerkeyBreathColor();
				string r5 = val.R.ToString();
				val = Global.KB.GetPerkeyBreathColor();
				string g5 = val.G.ToString();
				val = Global.KB.GetPerkeyBreathColor();
				SetRGBText(r5, g5, val.B.ToString());
			}
			if (((ToggleButton)RB_PerKey_Effect_Scan).IsChecked.HasValue && ((ToggleButton)RB_PerKey_Effect_Scan).IsChecked.Value && ((ToggleButton)RB_Perkey_Scan_Custom).IsChecked.HasValue && ((ToggleButton)RB_Perkey_Scan_Custom).IsChecked.Value)
			{
				if (((ToggleButton)RB_Perkey_Scan_Color2).IsChecked.Equals(true))
				{
					val = Global.KB.GetPerkeyScanColor2();
					string r6 = val.R.ToString();
					val = Global.KB.GetPerkeyScanColor2();
					string g6 = val.G.ToString();
					val = Global.KB.GetPerkeyScanColor2();
					SetRGBText(r6, g6, val.B.ToString());
				}
				else
				{
					val = Global.KB.GetPerkeyScanColor1();
					string r7 = val.R.ToString();
					val = Global.KB.GetPerkeyScanColor1();
					string g7 = val.G.ToString();
					val = Global.KB.GetPerkeyScanColor1();
					SetRGBText(r7, g7, val.B.ToString());
				}
			}
			else if (((ToggleButton)RB_PerKey_Effect_Blink).IsChecked.HasValue && ((ToggleButton)RB_PerKey_Effect_Blink).IsChecked.Value && ((ToggleButton)RB_Perkey_Blink_custom).IsChecked.HasValue && ((ToggleButton)RB_Perkey_Blink_custom).IsChecked.Value)
			{
				val = Global.KB.GetPerkeyBlinkColor();
				string r8 = val.R.ToString();
				val = Global.KB.GetPerkeyBlinkColor();
				string g8 = val.G.ToString();
				val = Global.KB.GetPerkeyBlinkColor();
				SetRGBText(r8, g8, val.B.ToString());
			}
			else if (((ToggleButton)RB_PerKey_Effect_Random).IsChecked.HasValue && ((ToggleButton)RB_PerKey_Effect_Random).IsChecked.Value && ((ToggleButton)RB_Perkey_Random_custom).IsChecked.HasValue && ((ToggleButton)RB_Perkey_Random_custom).IsChecked.Value)
			{
				val = Global.KB.GetPerkeyRandomColor();
				string r9 = val.R.ToString();
				val = Global.KB.GetPerkeyRandomColor();
				string g9 = val.G.ToString();
				val = Global.KB.GetPerkeyRandomColor();
				SetRGBText(r9, g9, val.B.ToString());
			}
			else if (((ToggleButton)RB_PerKey_Effect_ripple).IsChecked.HasValue && ((ToggleButton)RB_PerKey_Effect_ripple).IsChecked.Value && ((ToggleButton)RB_Perkey_Ripple_custom).IsChecked.HasValue && ((ToggleButton)RB_Perkey_Ripple_custom).IsChecked.Value)
			{
				val = Global.KB.GetPerkeyRippleColor();
				string r10 = val.R.ToString();
				val = Global.KB.GetPerkeyRippleColor();
				string g10 = val.G.ToString();
				val = Global.KB.GetPerkeyRippleColor();
				SetRGBText(r10, g10, val.B.ToString());
			}
			else if (((ToggleButton)RB_PerKey_Effect_wave).IsChecked.HasValue && ((ToggleButton)RB_PerKey_Effect_wave).IsChecked.Value && ((ToggleButton)RB_Wave_Custom).IsChecked.HasValue && ((ToggleButton)RB_Wave_Custom).IsChecked.Value)
			{
				val = Global.KB.GetPerkeyWaveColor();
				string r11 = val.R.ToString();
				val = Global.KB.GetPerkeyWaveColor();
				string g11 = val.G.ToString();
				val = Global.KB.GetPerkeyWaveColor();
				SetRGBText(r11, g11, val.B.ToString());
			}
			else if (((ToggleButton)RB_PerKey_Effect_Snake).IsChecked.HasValue && ((ToggleButton)RB_PerKey_Effect_Snake).IsChecked.Value && ((ToggleButton)RB_Snake_Custom).IsChecked.HasValue && ((ToggleButton)RB_Snake_Custom).IsChecked.Value)
			{
				val = Global.KB.GetPerkeySnakeColor();
				string r12 = val.R.ToString();
				val = Global.KB.GetPerkeySnakeColor();
				string g12 = val.G.ToString();
				val = Global.KB.GetPerkeySnakeColor();
				SetRGBText(r12, g12, val.B.ToString());
			}
			else if (((ToggleButton)RB_PerKey_Effect_Fn).IsChecked.HasValue && ((ToggleButton)RB_PerKey_Effect_Fn).IsChecked.Value)
			{
				val = Global.KB.GetPerkeyFnColor();
				string r13 = val.R.ToString();
				val = Global.KB.GetPerkeyFnColor();
				string g13 = val.G.ToString();
				val = Global.KB.GetPerkeyFnColor();
				SetRGBText(r13, g13, val.B.ToString());
			}
			return;
		}
		if (((ToggleButton)RB_LEDMode_LOGO).IsChecked.HasValue && ((ToggleButton)RB_LEDMode_LOGO).IsChecked.Value)
		{
			val = Global.KB.GetRGBLogoColor();
			string r14 = val.R.ToString();
			val = Global.KB.GetRGBLogoColor();
			string g14 = val.G.ToString();
			val = Global.KB.GetRGBLogoColor();
			SetRGBText(r14, g14, val.B.ToString());
			return;
		}
		if (((ToggleButton)RB_LEDMode_LightBar).IsChecked.HasValue && ((ToggleButton)RB_LEDMode_LightBar).IsChecked.Value)
		{
			val = Global.KB.GetRGBLightBarColor();
			string r15 = val.R.ToString();
			val = Global.KB.GetRGBLightBarColor();
			string g15 = val.G.ToString();
			val = Global.KB.GetRGBLightBarColor();
			SetRGBText(r15, g15, val.B.ToString());
			return;
		}
		if (((ToggleButton)RB_LEDMode_Perkey_static).IsChecked == true)
		{
			txt_color_red.Text = "";
			txt_color_green.Text = "";
			txt_color_blue.Text = "";
			{
				foreach (CheckBox child in ((Panel)canvas_kb).Children)
				{
					CheckBox val2 = child;
					if (((ToggleButton)val2).IsChecked == true && (int)((UIElement)val2).Visibility == 0)
					{
						ComboBox val3 = txt_color_red;
						val = (Color)((DependencyObject)((Control)val2).BorderBrush).GetValue(SolidColorBrush.ColorProperty);
						val3.Text = val.R.ToString();
						ComboBox val4 = txt_color_green;
						val = (Color)((DependencyObject)((Control)val2).BorderBrush).GetValue(SolidColorBrush.ColorProperty);
						val4.Text = val.G.ToString();
						ComboBox val5 = txt_color_blue;
						val = (Color)((DependencyObject)((Control)val2).BorderBrush).GetValue(SolidColorBrush.ColorProperty);
						val5.Text = val.B.ToString();
					}
				}
				return;
			}
		}
		if (((ToggleButton)RB_LEDMode_LightBarX170).IsChecked == true)
		{
			if (((ToggleButton)RB_x170_Effect_Static).IsChecked == true)
			{
				SetRGBText(X170LB.Static_R.ToString(), X170LB.Static_G.ToString(), X170LB.Static_B.ToString());
			}
			else if (((ToggleButton)RB_x170_Effect_Breath).IsChecked == true)
			{
				SetRGBText(X170LB.Breath_R.ToString(), X170LB.Breath_G.ToString(), X170LB.Breath_B.ToString());
			}
			else if (((ToggleButton)RB_x170_Effect_Blink).IsChecked == true)
			{
				SetRGBText(X170LB.Blink_R.ToString(), X170LB.Blink_G.ToString(), X170LB.Blink_B.ToString());
			}
			else if (((ToggleButton)RB_x170_Effect_Meteor).IsChecked == true)
			{
				SetRGBText(X170LB.Meteor_R.ToString(), X170LB.Meteor_G.ToString(), X170LB.Meteor_B.ToString());
			}
		}
	}

	private void SetRGBText(string R, string G, string B)
	{
		txt_color_red.Text = R;
		txt_color_green.Text = G;
		txt_color_blue.Text = B;
	}

	private void Show_Color_KBLayout_UI(bool ColorUI, bool KBUI)
	{
		if (ColorUI)
		{
			if (Global.KB.Status == 0)
			{
				((UIElement)grid_color).IsEnabled = false;
			}
			else
			{
				((UIElement)grid_color).IsEnabled = true;
			}
		}
		else
		{
			((UIElement)grid_color).IsEnabled = false;
		}
		if (KBUI)
		{
			((UIElement)canvas_KB_layout).IsEnabled = true;
		}
		else
		{
			((UIElement)canvas_KB_layout).IsEnabled = false;
		}
	}

	private void BTN_color_picker_MouseMove(object sender, MouseEventArgs e)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		txt_color_isKeyboardFocus = false;
		ImageSource source = image_color_picker.Source;
		BitmapSource val = (BitmapSource)(object)((source is BitmapSource) ? source : null);
		Point position = e.GetPosition((IInputElement)(object)image_color_picker);
		int num = (int)(position.X / ((FrameworkElement)image_color_picker).ActualWidth * (double)val.PixelWidth);
		int num2 = (int)(position.Y / ((FrameworkElement)image_color_picker).ActualHeight * (double)val.PixelHeight);
		CroppedBitmap val2 = new CroppedBitmap(val, new Int32Rect(num, num2, 1, 1));
		byte[] array = new byte[4];
		((BitmapSource)val2).CopyPixels((Array)array, 4, 0);
		txt_color_red.Text = Convert.ToString(array[2]);
		txt_color_green.Text = Convert.ToString(array[1]);
		txt_color_blue.Text = Convert.ToString(array[0]);
	}

	private void BTN_color_picker_whole_MouseMove(object sender, MouseEventArgs e)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		txt_color_isKeyboardFocus = false;
		ImageSource source = image_color_picker_whole.Source;
		BitmapSource val = (BitmapSource)(object)((source is BitmapSource) ? source : null);
		Point position = e.GetPosition((IInputElement)(object)image_color_picker_whole);
		int num = (int)(position.X / ((FrameworkElement)image_color_picker_whole).ActualWidth * (double)val.PixelWidth);
		int num2 = (int)(position.Y / ((FrameworkElement)image_color_picker_whole).ActualHeight * (double)val.PixelHeight);
		CroppedBitmap val2 = new CroppedBitmap(val, new Int32Rect(num, num2, 1, 1));
		byte[] array = new byte[4];
		((BitmapSource)val2).CopyPixels((Array)array, 4, 0);
		txt_color_red.Text = Convert.ToString(array[2]);
		txt_color_green.Text = Convert.ToString(array[1]);
		txt_color_blue.Text = Convert.ToString(array[0]);
	}

	private void BTN_color_picker_Click(object sender, RoutedEventArgs e)
	{
		Set_color();
	}

	private void BTN_color_plate_red_Click(object sender, RoutedEventArgs e)
	{
		Set_color();
	}

	private void BTN_color_plate_red_MouseMove(object sender, MouseEventArgs e)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		txt_color_isKeyboardFocus = false;
		ComboBox val = txt_color_red;
		Color val2 = (Color)((DependencyObject)((Control)BTN_color_plate_red).BorderBrush).GetValue(SolidColorBrush.ColorProperty);
		val.Text = val2.R.ToString();
		ComboBox val3 = txt_color_green;
		val2 = (Color)((DependencyObject)((Control)BTN_color_plate_red).BorderBrush).GetValue(SolidColorBrush.ColorProperty);
		val3.Text = val2.G.ToString();
		ComboBox val4 = txt_color_blue;
		val2 = (Color)((DependencyObject)((Control)BTN_color_plate_red).BorderBrush).GetValue(SolidColorBrush.ColorProperty);
		val4.Text = val2.B.ToString();
	}

	private void BTN_color_plate_pink_MouseMove(object sender, MouseEventArgs e)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		txt_color_isKeyboardFocus = false;
		ComboBox val = txt_color_red;
		Color val2 = (Color)((DependencyObject)((Control)BTN_color_plate_pink).BorderBrush).GetValue(SolidColorBrush.ColorProperty);
		val.Text = val2.R.ToString();
		ComboBox val3 = txt_color_green;
		val2 = (Color)((DependencyObject)((Control)BTN_color_plate_pink).BorderBrush).GetValue(SolidColorBrush.ColorProperty);
		val3.Text = val2.G.ToString();
		ComboBox val4 = txt_color_blue;
		val2 = (Color)((DependencyObject)((Control)BTN_color_plate_pink).BorderBrush).GetValue(SolidColorBrush.ColorProperty);
		val4.Text = val2.B.ToString();
	}

	private void BTN_color_plate_purple_MouseMove(object sender, MouseEventArgs e)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		txt_color_isKeyboardFocus = false;
		ComboBox val = txt_color_red;
		Color val2 = (Color)((DependencyObject)((Control)BTN_color_plate_purple).BorderBrush).GetValue(SolidColorBrush.ColorProperty);
		val.Text = val2.R.ToString();
		ComboBox val3 = txt_color_green;
		val2 = (Color)((DependencyObject)((Control)BTN_color_plate_purple).BorderBrush).GetValue(SolidColorBrush.ColorProperty);
		val3.Text = val2.G.ToString();
		ComboBox val4 = txt_color_blue;
		val2 = (Color)((DependencyObject)((Control)BTN_color_plate_purple).BorderBrush).GetValue(SolidColorBrush.ColorProperty);
		val4.Text = val2.B.ToString();
	}

	private void BTN_color_plate_bule_MouseMove(object sender, MouseEventArgs e)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		txt_color_isKeyboardFocus = false;
		ComboBox val = txt_color_red;
		Color val2 = (Color)((DependencyObject)((Control)BTN_color_plate_bule).BorderBrush).GetValue(SolidColorBrush.ColorProperty);
		val.Text = val2.R.ToString();
		ComboBox val3 = txt_color_green;
		val2 = (Color)((DependencyObject)((Control)BTN_color_plate_bule).BorderBrush).GetValue(SolidColorBrush.ColorProperty);
		val3.Text = val2.G.ToString();
		ComboBox val4 = txt_color_blue;
		val2 = (Color)((DependencyObject)((Control)BTN_color_plate_bule).BorderBrush).GetValue(SolidColorBrush.ColorProperty);
		val4.Text = val2.B.ToString();
	}

	private void BTN_color_plate_sky_blue_MouseMove(object sender, MouseEventArgs e)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		txt_color_isKeyboardFocus = false;
		ComboBox val = txt_color_red;
		Color val2 = (Color)((DependencyObject)((Control)BTN_color_plate_sky_blue).BorderBrush).GetValue(SolidColorBrush.ColorProperty);
		val.Text = val2.R.ToString();
		ComboBox val3 = txt_color_green;
		val2 = (Color)((DependencyObject)((Control)BTN_color_plate_sky_blue).BorderBrush).GetValue(SolidColorBrush.ColorProperty);
		val3.Text = val2.G.ToString();
		ComboBox val4 = txt_color_blue;
		val2 = (Color)((DependencyObject)((Control)BTN_color_plate_sky_blue).BorderBrush).GetValue(SolidColorBrush.ColorProperty);
		val4.Text = val2.B.ToString();
	}

	private void BTN_color_plate_green_MouseMove(object sender, MouseEventArgs e)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		txt_color_isKeyboardFocus = false;
		ComboBox val = txt_color_red;
		Color val2 = (Color)((DependencyObject)((Control)BTN_color_plate_green).BorderBrush).GetValue(SolidColorBrush.ColorProperty);
		val.Text = val2.R.ToString();
		ComboBox val3 = txt_color_green;
		val2 = (Color)((DependencyObject)((Control)BTN_color_plate_green).BorderBrush).GetValue(SolidColorBrush.ColorProperty);
		val3.Text = val2.G.ToString();
		ComboBox val4 = txt_color_blue;
		val2 = (Color)((DependencyObject)((Control)BTN_color_plate_green).BorderBrush).GetValue(SolidColorBrush.ColorProperty);
		val4.Text = val2.B.ToString();
	}

	private void BTN_color_plate_yellow_MouseMove(object sender, MouseEventArgs e)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		txt_color_isKeyboardFocus = false;
		ComboBox val = txt_color_red;
		Color val2 = (Color)((DependencyObject)((Control)BTN_color_plate_yellow).BorderBrush).GetValue(SolidColorBrush.ColorProperty);
		val.Text = val2.R.ToString();
		ComboBox val3 = txt_color_green;
		val2 = (Color)((DependencyObject)((Control)BTN_color_plate_yellow).BorderBrush).GetValue(SolidColorBrush.ColorProperty);
		val3.Text = val2.G.ToString();
		ComboBox val4 = txt_color_blue;
		val2 = (Color)((DependencyObject)((Control)BTN_color_plate_yellow).BorderBrush).GetValue(SolidColorBrush.ColorProperty);
		val4.Text = val2.B.ToString();
	}

	private void BTN_color_plate_orange_MouseMove(object sender, MouseEventArgs e)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		txt_color_isKeyboardFocus = false;
		ComboBox val = txt_color_red;
		Color val2 = (Color)((DependencyObject)((Control)BTN_color_plate_orange).BorderBrush).GetValue(SolidColorBrush.ColorProperty);
		val.Text = val2.R.ToString();
		ComboBox val3 = txt_color_green;
		val2 = (Color)((DependencyObject)((Control)BTN_color_plate_orange).BorderBrush).GetValue(SolidColorBrush.ColorProperty);
		val3.Text = val2.G.ToString();
		ComboBox val4 = txt_color_blue;
		val2 = (Color)((DependencyObject)((Control)BTN_color_plate_orange).BorderBrush).GetValue(SolidColorBrush.ColorProperty);
		val4.Text = val2.B.ToString();
	}

	private void BTN_color_plate_white_MouseMove(object sender, MouseEventArgs e)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		txt_color_isKeyboardFocus = false;
		ComboBox val = txt_color_red;
		Color val2 = (Color)((DependencyObject)((Control)BTN_color_plate_white).BorderBrush).GetValue(SolidColorBrush.ColorProperty);
		val.Text = val2.R.ToString();
		ComboBox val3 = txt_color_green;
		val2 = (Color)((DependencyObject)((Control)BTN_color_plate_white).BorderBrush).GetValue(SolidColorBrush.ColorProperty);
		val3.Text = val2.G.ToString();
		ComboBox val4 = txt_color_blue;
		val2 = (Color)((DependencyObject)((Control)BTN_color_plate_white).BorderBrush).GetValue(SolidColorBrush.ColorProperty);
		val4.Text = val2.B.ToString();
	}

	private void BTN_color_plate_black_MouseMove(object sender, MouseEventArgs e)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		txt_color_isKeyboardFocus = false;
		ComboBox val = txt_color_red;
		Color val2 = (Color)((DependencyObject)((Control)BTN_color_plate_black).BorderBrush).GetValue(SolidColorBrush.ColorProperty);
		val.Text = val2.R.ToString();
		ComboBox val3 = txt_color_green;
		val2 = (Color)((DependencyObject)((Control)BTN_color_plate_black).BorderBrush).GetValue(SolidColorBrush.ColorProperty);
		val3.Text = val2.G.ToString();
		ComboBox val4 = txt_color_blue;
		val2 = (Color)((DependencyObject)((Control)BTN_color_plate_black).BorderBrush).GetValue(SolidColorBrush.ColorProperty);
		val4.Text = val2.B.ToString();
	}

	private void BTN_color_plate_MouseMove(object sender, MouseEventArgs e)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Expected Obj, but got Unknown
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		txt_color_isKeyboardFocus = false;
		Button val = (Button)sender;
		ComboBox val2 = txt_color_red;
		Color val3 = (Color)((DependencyObject)((Control)val).BorderBrush).GetValue(SolidColorBrush.ColorProperty);
		val2.Text = val3.R.ToString();
		ComboBox val4 = txt_color_green;
		val3 = (Color)((DependencyObject)((Control)val).BorderBrush).GetValue(SolidColorBrush.ColorProperty);
		val4.Text = val3.G.ToString();
		ComboBox val5 = txt_color_blue;
		val3 = (Color)((DependencyObject)((Control)val).BorderBrush).GetValue(SolidColorBrush.ColorProperty);
		val5.Text = val3.B.ToString();
	}

	private void txt_color_selectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (txt_color_isKeyboardFocus)
		{
			Set_color();
		}
	}

	private void txt_color_EnterKeyDown(object sender, KeyEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Invalid comparison between Unknown and I4
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Invalid comparison between Unknown and I4
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Invalid comparison between Unknown and I4
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Invalid comparison between Unknown and I4
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Invalid comparison between Unknown and I4
		if (((int)e.Key > 34 && (int)e.Key < 43) || ((int)e.Key > 74 && (int)e.Key < 83) || (int)e.Key == 6)
		{
			Set_color();
		}
	}

	private void txt_color_GotKeyboardFocus(object sender, KeyboardFocusChangedEventArgs e)
	{
		txt_color_isKeyboardFocus = true;
	}

	private void Set_color()
	{
		//IL_0641: Unknown result type (might be due to invalid IL or missing references)
		//IL_0649: Unknown result type (might be due to invalid IL or missing references)
		//IL_065e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Expected Obj, but got Unknown
		//IL_0794: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_07c0: Expected Obj, but got Unknown
		//IL_06e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_039a: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_080a: Unknown result type (might be due to invalid IL or missing references)
		//IL_080f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0819: Expected Obj, but got Unknown
		//IL_0743: Unknown result type (might be due to invalid IL or missing references)
		//IL_0724: Unknown result type (might be due to invalid IL or missing references)
		//IL_044c: Unknown result type (might be due to invalid IL or missing references)
		//IL_03db: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_085c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0864: Unknown result type (might be due to invalid IL or missing references)
		//IL_0879: Unknown result type (might be due to invalid IL or missing references)
		//IL_0228: Unknown result type (might be due to invalid IL or missing references)
		//IL_023c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_099f: Unknown result type (might be due to invalid IL or missing references)
		//IL_09a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_09ae: Expected Obj, but got Unknown
		//IL_055a: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bb: Expected Obj, but got Unknown
		//IL_05fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0291: Unknown result type (might be due to invalid IL or missing references)
		//IL_0296: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a0: Expected Obj, but got Unknown
		byte b = Convert.ToByte(((Selector)txt_color_red).SelectedValue);
		byte b2 = Convert.ToByte(((Selector)txt_color_green).SelectedValue);
		byte b3 = Convert.ToByte(((Selector)txt_color_blue).SelectedValue);
		if (((ToggleButton)RB_LEDMode_Perkey_static).IsChecked == true)
		{
			string text = "[Color] Red: " + b + ", Green: " + b2 + ", Blue: " + b3 + "\n";
			foreach (CheckBox child in ((Panel)canvas_kb).Children)
			{
				CheckBox val = child;
				if (((ToggleButton)val).IsChecked == true && (int)((UIElement)val).Visibility == 0)
				{
					short num = Convert.ToInt16(((ContentControl)val).Content.ToString(), 16);
					byte b4 = (byte)(num >> 8);
					byte key = (byte)(num & 0xFF);
					Global.KB.SetPerkeyStaticColorWithReg(key, Color.FromRgb(b, b2, b3));
					text = text + "Key " + key + ", ";
					if (b4 > 0)
					{
						Global.KB.SetPerkeyStaticColorWithReg(b4, Color.FromRgb(b, b2, b3));
						text = text + "Key " + b4 + ", ";
					}
					if (PerKeyType == 1 && ((ContentControl)val).Content.Equals("a5a9"))
					{
						Global.KB.SetPerkeyStaticColorWithReg(166, Color.FromRgb(b, b2, b3));
						Global.KB.SetPerkeyStaticColorWithReg(168, Color.FromRgb(b, b2, b3));
						text = text + "Key " + 166 + ", ";
						text = text + "Key " + 168 + ", ";
					}
					if (((ContentControl)val).Content.Equals("6f"))
					{
						Global.KB.SetPerkeyStaticColorWithReg(78, Color.FromRgb(b, b2, b3));
						Global.KB.SetPerkeyStaticColorWithReg(79, Color.FromRgb(b, b2, b3));
						text = text + "Key " + 78 + ", ";
						text = text + "Key " + 79 + ", ";
					}
					if (b == 0 && b2 == 0 && b3 == 0)
					{
						((Control)val).BorderBrush = (Brush)new SolidColorBrush(Color.FromArgb((byte)0, b, b2, b3));
					}
					else
					{
						((Control)val).BorderBrush = (Brush)new SolidColorBrush(Color.FromArgb((byte)200, b, b2, b3));
					}
				}
			}
			Global.KB.WriteLog(text, "Perkey_Message");
			SetSleepTimer();
		}
		else if (((ToggleButton)RB_LEDMode_Perkey_Effect).IsChecked == true)
		{
			if (((ToggleButton)RB_PerKey_Effect_Breath).IsChecked == true)
			{
				Perkey_SetBreathWithColor(b, b2, b3);
			}
			if (((ToggleButton)RB_PerKey_Effect_Scan).IsChecked == true)
			{
				if (((ToggleButton)RB_Perkey_Scan_Color1).IsChecked.Equals(true))
				{
					Global.KB.SetPerkeyScanColorMode(Color.FromRgb(b, b2, b3), Global.KB.GetPerkeyScanColor2());
				}
				else if (((ToggleButton)RB_Perkey_Scan_Color2).IsChecked.Equals(true))
				{
					Global.KB.SetPerkeyScanColorMode(Global.KB.GetPerkeyScanColor1(), Color.FromRgb(b, b2, b3));
				}
				SetSleepTimer();
			}
			if (((ToggleButton)RB_PerKey_Effect_Blink).IsChecked == true)
			{
				Perkey_SetBlinkWithColor(b, b2, b3);
			}
			if (((ToggleButton)RB_PerKey_Effect_Random).IsChecked == true)
			{
				Global.KB.SetPerkeyRandomColorMode(Color.FromRgb(b, b2, b3));
				SetSleepTimer();
			}
			if (((ToggleButton)RB_PerKey_Effect_ripple).IsChecked == true && ((ToggleButton)RB_Perkey_Ripple_Ripple).IsChecked == true)
			{
				Perkey_SetRipponColor(b, b2, b3);
			}
			if (((ToggleButton)RB_PerKey_Effect_ripple).IsChecked == true && ((ToggleButton)RB_Perkey_Ripple_Reactive).IsChecked == true)
			{
				Perkey_SetReactiveColor(b, b2, b3);
			}
			if (((ToggleButton)RB_PerKey_Effect_wave).IsChecked == true && ((ToggleButton)RB_Wave_Custom).IsChecked == true)
			{
				int wave_mode = GetWaveVector() + 8;
				Global.KB.SetPerkeyWaveColorMode(wave_mode, Color.FromRgb(b, b2, b3));
				SetSleepTimer();
			}
			if (((ToggleButton)RB_PerKey_Effect_Snake).IsChecked.Equals(true) && ((ToggleButton)RB_Snake_Custom).IsChecked.Equals(true))
			{
				int snakeMode = GetSnakeVector() + 4;
				Global.KB.SetPerkeySnakeColorMode(snakeMode, Color.FromRgb(b, b2, b3));
				SetSleepTimer();
			}
			if (((ToggleButton)RB_PerKey_Effect_Fn).IsChecked.Equals(true))
			{
				Global.KB.SetPerkeyFnColorMode(Color.FromRgb(b, b2, b3));
				SetSleepTimer();
			}
		}
		else if (((ToggleButton)RB_LEDMode_KB_ALL).IsChecked == true)
		{
			Global.KB.Mode = 8;
			if (!(Global.KB.GetRGBAllColor() == Color.FromRgb(b, b2, b3)))
			{
				Global.KB.SetRGBAllColor(Color.FromRgb(b, b2, b3));
				Global.KB.SetRGB3ParStatusOn();
				Global.KB.SetMode();
				UpdateAllKBUI();
			}
		}
		else if (((ToggleButton)RB_LEDMode_KB_Partial).IsChecked == true)
		{
			if (((ToggleButton)RB_KB_Partial_left).IsChecked == true)
			{
				Global.KB.Mode = 1;
				Global.KB.SetRGBLeftColor(Color.FromRgb(b, b2, b3));
			}
			else if (((ToggleButton)RB_KB_Partial_Mid).IsChecked == true)
			{
				Global.KB.Mode = 1;
				Global.KB.SetRGBMidColor(Color.FromRgb(b, b2, b3));
			}
			else
			{
				Global.KB.Mode = 1;
				Global.KB.SetRGBRightColor(Color.FromRgb(b, b2, b3));
			}
			Global.KB.SetRGB3ParStatusOn();
			Global.KB.SetMode();
			UpdatePartialKBUI();
		}
		else if (((ToggleButton)RB_LEDMode_LOGO).IsChecked == true)
		{
			Global.KB.SetRGBLogoColor(Color.FromRgb(b, b2, b3));
			Global.KB.SetMode();
			((Shape)ShowLogoColor).Fill = (Brush)new SolidColorBrush(Color.FromRgb(b, b2, b3));
		}
		else if (((ToggleButton)RB_LEDMode_LightBar).IsChecked == true)
		{
			Global.KB.SetRGBLightBarColor(Color.FromRgb(b, b2, b3));
			Global.KB.SetMode();
			((Shape)ShowLightBar).Fill = (Brush)new SolidColorBrush(Color.FromRgb(b, b2, b3));
		}
		else if (((ToggleButton)RB_LEDMode_White).IsChecked == true && KBType.Equals(6))
		{
			Global.KB.Mode = 8;
			if (!(Global.KB.GetRGBAllColor() == Color.FromRgb(b, b2, b3)))
			{
				Global.KB.SetRGBAllColor(Color.FromRgb(b, b2, b3));
				Global.KB.SetRGB3ParStatusOn();
				Global.KB.SetMode();
				UpdateAllKBUI();
			}
		}
		else if (((ToggleButton)RB_LEDMode_LightBarX170).IsChecked == true)
		{
			if (((ToggleButton)RB_x170_Effect_Static).IsChecked == true)
			{
				Update_LightBar_UI(176, b, b2, b3);
			}
			else if (((ToggleButton)RB_x170_Effect_Breath).IsChecked == true)
			{
				Update_LightBar_UI(178, b, b2, b3);
			}
			else if (((ToggleButton)RB_x170_Effect_Blink).IsChecked == true)
			{
				Update_LightBar_UI(179, b, b2, b3);
			}
			else if (((ToggleButton)RB_x170_Effect_Meteor).IsChecked == true)
			{
				Update_LightBar_UI(181, b, b2, b3);
			}
			((Shape)Show_LightBar_x170).Fill = (Brush)new SolidColorBrush(Color.FromRgb(b, b2, b3));
		}
	}

	private void Show_UI_Perkey(int page)
	{
		switch (page)
		{
		case 1:
			Show_Color_KBLayout_UI(ColorUI: true, KBUI: true);
			((UIElement)grid_LED_Speed).Visibility = (Visibility)1;
			((UIElement)Canvas_Perkey_Effect).Visibility = (Visibility)1;
			Global.KB.StaticStatus = 1;
			((ToggleButton)RB_LEDMode_Perkey_static).IsChecked = true;
			((UIElement)grid_perkey_static).Visibility = (Visibility)0;
			Global.KB.PerkeyClearColor();
			PerkeyLoadStatic();
			break;
		case 2:
			((UIElement)grid_LED_Speed).Visibility = (Visibility)0;
			((UIElement)Canvas_Perkey_Effect).Visibility = (Visibility)0;
			((UIElement)grid_perkey_static).Visibility = (Visibility)1;
			((ToggleButton)RB_LEDMode_Perkey_Effect).IsChecked = true;
			Load_PerKey_Effet(Global.KB.Mode);
			break;
		default:
			Show_Color_KBLayout_UI(ColorUI: false, KBUI: false);
			((UIElement)grid_LED_Speed).Visibility = (Visibility)1;
			((UIElement)Canvas_Perkey_Effect).Visibility = (Visibility)1;
			((UIElement)grid_perkey_static).Visibility = (Visibility)1;
			break;
		}
	}

	private void PerkeyLoadStatic()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected Obj, but got Unknown
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Invalid comparison between Unknown and I4
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Expected Obj, but got Unknown
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Expected Obj, but got Unknown
		foreach (CheckBox child in ((Panel)canvas_kb).Children)
		{
			CheckBox val = child;
			try
			{
				if ((int)((UIElement)val).Visibility != 1)
				{
					short num = Convert.ToInt16(((ContentControl)val).Content.ToString(), 16);
					byte b = (byte)(num >> 8);
					byte b2 = (byte)(num & 0xFF);
					int row = (b2 >> 5) & 7;
					int col = b2 & 0x1F;
					Color perkeyStaticColor = Global.KB.GetPerkeyStaticColor(row, col);
					if (((ContentControl)val).Content.Equals("a5a9") && PerKeyType == 1)
					{
						Global.KB.SetPerkeyStaticColor(166, perkeyStaticColor);
						Global.KB.SetPerkeyStaticColor(168, perkeyStaticColor);
					}
					if (((ContentControl)val).Content.Equals("6f"))
					{
						Global.KB.SetPerkeyStaticColor(78, perkeyStaticColor);
						Global.KB.SetPerkeyStaticColor(79, perkeyStaticColor);
					}
					Global.KB.SetPerkeyStaticColor(b2, perkeyStaticColor);
					if (b > 0)
					{
						Global.KB.SetPerkeyStaticColor(b, perkeyStaticColor);
					}
					if (perkeyStaticColor.Equals(Color.FromRgb((byte)0, (byte)0, (byte)0)))
					{
						((Control)val).BorderBrush = (Brush)new SolidColorBrush(Color.FromArgb((byte)0, (byte)0, (byte)0, (byte)0));
					}
					else
					{
						((Control)val).BorderBrush = (Brush)new SolidColorBrush(Color.FromArgb((byte)200, perkeyStaticColor.R, perkeyStaticColor.G, perkeyStaticColor.B));
					}
				}
			}
			catch
			{
			}
		}
		Global.KB.SetStatus();
		if (Global.KB.SleepTimerTrigger.Equals(1))
		{
			Global.KB.SetSleepTimerTrigger(Global.KB.SleepTimer);
		}
		else
		{
			Global.KB.SetSleepTimerTriggerOff();
		}
	}

	private void PerkeyFirstRunStaticColor(Color color)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected Obj, but got Unknown
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Invalid comparison between Unknown and I4
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		InsydeAcpiProt.WriteAcpiStaticStatus(1);
		foreach (CheckBox child in ((Panel)canvas_kb).Children)
		{
			CheckBox val = child;
			try
			{
				if ((int)((UIElement)val).Visibility != 1)
				{
					short num = Convert.ToInt16(((ContentControl)val).Content.ToString(), 16);
					byte b = (byte)(num >> 8);
					byte key = (byte)(num & 0xFF);
					if (((ContentControl)val).Content.Equals("a5a9") && PerKeyType == 1)
					{
						Global.KB.SetPerkeyStaticColorOnlyReg(166, color);
						Global.KB.SetPerkeyStaticColorOnlyReg(168, color);
					}
					if (((ContentControl)val).Content.Equals("6f"))
					{
						Global.KB.SetPerkeyStaticColorOnlyReg(78, color);
						Global.KB.SetPerkeyStaticColorOnlyReg(79, color);
					}
					Global.KB.SetPerkeyStaticColorOnlyReg(key, color);
					if (b > 0)
					{
						Global.KB.SetPerkeyStaticColorOnlyReg(b, color);
					}
				}
			}
			catch
			{
			}
		}
	}

	private void BTN_Restore_PerKey_static_Click(object sender, RoutedEventArgs e)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Expected Obj, but got Unknown
		foreach (CheckBox child in ((Panel)canvas_kb).Children)
		{
			((ToggleButton)child).IsChecked = false;
			txt_color_red.Text = "";
			txt_color_green.Text = "";
			txt_color_blue.Text = "";
			((Control)child).BorderBrush = (Brush)new SolidColorBrush(Color.FromArgb((byte)0, (byte)0, (byte)0, (byte)0));
		}
		Global.KB.PerkeyStaticDefault();
		Global.KB.WriteLog("Static Restore", "Perkey_Message");
	}

	private void Load_PerKey_Effet(int mode)
	{
		int num = 0;
		Show_Color_KBLayout_UI(ColorUI: false, KBUI: false);
		Global.KB.Mode = mode;
		Global.KB.StaticStatus = 0;
		switch (mode)
		{
		case 0:
			((ToggleButton)RB_PerKey_Effect_wave).IsChecked = true;
			break;
		case 1:
			((ToggleButton)RB_PerKey_Effect_Breath).IsChecked = true;
			if (Global.KB.GetPerkeyBreathStatus() == 0)
			{
				((ToggleButton)RB_Perkey_Breath_random).IsChecked = true;
				break;
			}
			((ToggleButton)RB_Perkey_Breath_custom).IsChecked = true;
			Show_Color_KBLayout_UI(ColorUI: true, KBUI: false);
			break;
		case 2:
			((ToggleButton)RB_PerKey_Effect_Blink).IsChecked = true;
			if (Global.KB.GetPerkeyBlinkStatus() == 0)
			{
				((ToggleButton)RB_Perkey_Blink_random).IsChecked = true;
				break;
			}
			((ToggleButton)RB_Perkey_Blink_custom).IsChecked = true;
			Show_Color_KBLayout_UI(ColorUI: true, KBUI: false);
			break;
		case 3:
			((ToggleButton)RB_PerKey_Effect_Random).IsChecked = true;
			break;
		case 4:
			((ToggleButton)RB_PerKey_Effect_Scan).IsChecked = true;
			break;
		case 5:
			((ToggleButton)RB_PerKey_Effect_ripple).IsChecked = true;
			switch (Global.KB.GetPerkeyRippleStatus())
			{
			case 0:
				((ToggleButton)RB_Perkey_Ripple_Ripple).IsChecked = true;
				((ToggleButton)RB_Perkey_Ripple_random).IsChecked = true;
				break;
			case 1:
				((ToggleButton)RB_Perkey_Ripple_Ripple).IsChecked = true;
				((ToggleButton)RB_Perkey_Ripple_custom).IsChecked = true;
				Show_Color_KBLayout_UI(ColorUI: true, KBUI: false);
				break;
			case 2:
				((ToggleButton)RB_Perkey_Ripple_Reactive).IsChecked = true;
				((ToggleButton)RB_Perkey_Ripple_random).IsChecked = true;
				break;
			default:
				((ToggleButton)RB_Perkey_Ripple_Reactive).IsChecked = true;
				((ToggleButton)RB_Perkey_Ripple_custom).IsChecked = true;
				Show_Color_KBLayout_UI(ColorUI: true, KBUI: false);
				break;
			}
			break;
		case 6:
			((ToggleButton)RB_PerKey_Effect_Snake).IsChecked = true;
			break;
		case 7:
			((ToggleButton)RB_PerKey_Effect_wave).IsChecked = true;
			switch (Global.KB.GetPerkeyWaveStatus())
			{
			case 0:
				((ToggleButton)RB_Perkey_Wave_Arrow1).IsChecked = true;
				((ToggleButton)RB_Wave_Default).IsChecked = true;
				break;
			case 1:
				((ToggleButton)RB_Perkey_Wave_Arrow2).IsChecked = true;
				((ToggleButton)RB_Wave_Default).IsChecked = true;
				break;
			case 2:
				((ToggleButton)RB_Perkey_Wave_Arrow3).IsChecked = true;
				((ToggleButton)RB_Wave_Default).IsChecked = true;
				break;
			case 3:
				((ToggleButton)RB_Perkey_Wave_Arrow4).IsChecked = true;
				((ToggleButton)RB_Wave_Default).IsChecked = true;
				break;
			case 4:
				((ToggleButton)RB_Perkey_Wave_Arrow5).IsChecked = true;
				((ToggleButton)RB_Wave_Default).IsChecked = true;
				break;
			case 5:
				((ToggleButton)RB_Perkey_Wave_Arrow6).IsChecked = true;
				((ToggleButton)RB_Wave_Default).IsChecked = true;
				break;
			case 6:
				((ToggleButton)RB_Perkey_Wave_Arrow7).IsChecked = true;
				((ToggleButton)RB_Wave_Default).IsChecked = true;
				break;
			case 7:
				((ToggleButton)RB_Perkey_Wave_Arrow8).IsChecked = true;
				((ToggleButton)RB_Wave_Default).IsChecked = true;
				break;
			case 8:
				((ToggleButton)RB_Perkey_Wave_Arrow1).IsChecked = true;
				((ToggleButton)RB_Wave_Custom).IsChecked = true;
				Show_Color_KBLayout_UI(ColorUI: true, KBUI: false);
				break;
			case 9:
				((ToggleButton)RB_Perkey_Wave_Arrow2).IsChecked = true;
				((ToggleButton)RB_Wave_Custom).IsChecked = true;
				Show_Color_KBLayout_UI(ColorUI: true, KBUI: false);
				break;
			case 10:
				((ToggleButton)RB_Perkey_Wave_Arrow3).IsChecked = true;
				((ToggleButton)RB_Wave_Custom).IsChecked = true;
				Show_Color_KBLayout_UI(ColorUI: true, KBUI: false);
				break;
			case 11:
				((ToggleButton)RB_Perkey_Wave_Arrow4).IsChecked = true;
				((ToggleButton)RB_Wave_Custom).IsChecked = true;
				Show_Color_KBLayout_UI(ColorUI: true, KBUI: false);
				break;
			case 12:
				((ToggleButton)RB_Perkey_Wave_Arrow5).IsChecked = true;
				((ToggleButton)RB_Wave_Custom).IsChecked = true;
				Show_Color_KBLayout_UI(ColorUI: true, KBUI: false);
				break;
			case 13:
				((ToggleButton)RB_Perkey_Wave_Arrow6).IsChecked = true;
				((ToggleButton)RB_Wave_Custom).IsChecked = true;
				Show_Color_KBLayout_UI(ColorUI: true, KBUI: false);
				break;
			case 14:
				((ToggleButton)RB_Perkey_Wave_Arrow7).IsChecked = true;
				((ToggleButton)RB_Wave_Custom).IsChecked = true;
				Show_Color_KBLayout_UI(ColorUI: true, KBUI: false);
				break;
			case 15:
				((ToggleButton)RB_Perkey_Wave_Arrow8).IsChecked = true;
				((ToggleButton)RB_Wave_Custom).IsChecked = true;
				Show_Color_KBLayout_UI(ColorUI: true, KBUI: false);
				break;
			}
			break;
		case 8:
			((ToggleButton)RB_PerKey_Effect_Scan).IsChecked = true;
			if (Global.KB.GetPerkeyScanStatus() == 0)
			{
				((ToggleButton)RB_Perkey_Scan_Random).IsChecked = true;
				break;
			}
			((ToggleButton)RB_Perkey_Scan_Custom).IsChecked = true;
			((ToggleButton)RB_Perkey_Scan_Color1).IsChecked = true;
			Show_Color_KBLayout_UI(ColorUI: true, KBUI: false);
			break;
		case 9:
			((ToggleButton)RB_PerKey_Effect_Random).IsChecked = true;
			if (Global.KB.GetPerkeyRandomStatus() == 0)
			{
				((ToggleButton)RB_Perkey_Random_random).IsChecked = true;
				break;
			}
			((ToggleButton)RB_Perkey_Random_custom).IsChecked = true;
			Show_Color_KBLayout_UI(ColorUI: true, KBUI: false);
			break;
		case 10:
			((ToggleButton)RB_PerKey_Effect_Snake).IsChecked = true;
			switch (Global.KB.GetPerkeySnakeStatus())
			{
			case 0:
				((ToggleButton)RB_Perkey_Snake_Arrow1).IsChecked = true;
				((ToggleButton)RB_Snake_Random).IsChecked = true;
				break;
			case 1:
				((ToggleButton)RB_Perkey_Snake_Arrow2).IsChecked = true;
				((ToggleButton)RB_Snake_Random).IsChecked = true;
				break;
			case 2:
				((ToggleButton)RB_Perkey_Snake_Arrow3).IsChecked = true;
				((ToggleButton)RB_Snake_Random).IsChecked = true;
				break;
			case 3:
				((ToggleButton)RB_Perkey_Snake_Arrow4).IsChecked = true;
				((ToggleButton)RB_Snake_Random).IsChecked = true;
				break;
			case 4:
				((ToggleButton)RB_Perkey_Snake_Arrow1).IsChecked = true;
				((ToggleButton)RB_Snake_Custom).IsChecked = true;
				Show_Color_KBLayout_UI(ColorUI: true, KBUI: false);
				break;
			case 5:
				((ToggleButton)RB_Perkey_Snake_Arrow2).IsChecked = true;
				((ToggleButton)RB_Snake_Custom).IsChecked = true;
				Show_Color_KBLayout_UI(ColorUI: true, KBUI: false);
				break;
			case 6:
				((ToggleButton)RB_Perkey_Snake_Arrow3).IsChecked = true;
				((ToggleButton)RB_Snake_Custom).IsChecked = true;
				Show_Color_KBLayout_UI(ColorUI: true, KBUI: false);
				break;
			case 7:
				((ToggleButton)RB_Perkey_Snake_Arrow4).IsChecked = true;
				((ToggleButton)RB_Snake_Custom).IsChecked = true;
				Show_Color_KBLayout_UI(ColorUI: true, KBUI: false);
				break;
			}
			break;
		case 11:
			((ToggleButton)RB_PerKey_Effect_Fn).IsChecked = true;
			Show_Color_KBLayout_UI(ColorUI: true, KBUI: false);
			break;
		}
		Global.KB.SetMode();
		if (Global.KB.SleepTimerTrigger.Equals(1))
		{
			Global.KB.SetSleepTimerTrigger(Global.KB.SleepTimer);
		}
		else
		{
			Global.KB.SetSleepTimerTriggerOff();
		}
	}

	private void RB_PerKey_Effect_wave_Click(object sender, RoutedEventArgs e)
	{
		if (Global.KB.SupportPerkeyNewEffect())
		{
			Load_PerKey_Effet(7);
			UpdateRGBText();
		}
		else
		{
			Load_PerKey_Effet(0);
		}
	}

	private void RB_Wave_Default_Click(object sender, RoutedEventArgs e)
	{
		Show_Color_KBLayout_UI(ColorUI: false, KBUI: false);
		int waveVector = GetWaveVector();
		Global.KB.SetPerkeyWaveDefaultMode(waveVector);
		SetSleepTimer();
	}

	private void RB_Wave_Custom_Click(object sender, RoutedEventArgs e)
	{
		Show_Color_KBLayout_UI(ColorUI: true, KBUI: false);
		int perkeyWaveColorMode = GetWaveVector() + 8;
		Global.KB.SetPerkeyWaveColorMode(perkeyWaveColorMode);
		SetSleepTimer();
		UpdateRGBText();
	}

	private int GetWaveVector()
	{
		int result = 0;
		if (((ToggleButton)RB_Perkey_Wave_Arrow1).IsChecked.Equals(true))
		{
			result = 0;
		}
		else if (((ToggleButton)RB_Perkey_Wave_Arrow2).IsChecked.Equals(true))
		{
			result = 1;
		}
		else if (((ToggleButton)RB_Perkey_Wave_Arrow3).IsChecked.Equals(true))
		{
			result = 2;
		}
		else if (((ToggleButton)RB_Perkey_Wave_Arrow4).IsChecked.Equals(true))
		{
			result = 3;
		}
		else if (((ToggleButton)RB_Perkey_Wave_Arrow5).IsChecked.Equals(true))
		{
			result = 4;
		}
		else if (((ToggleButton)RB_Perkey_Wave_Arrow6).IsChecked.Equals(true))
		{
			result = 5;
		}
		else if (((ToggleButton)RB_Perkey_Wave_Arrow7).IsChecked.Equals(true))
		{
			result = 6;
		}
		else if (((ToggleButton)RB_Perkey_Wave_Arrow8).IsChecked.Equals(true))
		{
			result = 7;
		}
		return result;
	}

	private void RB_Perkey_Wave_Arrow_Click(object sender, RoutedEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		RadioButton val = (RadioButton)sender;
		if (((FrameworkElement)val).Name.Contains("1"))
		{
			if (((ToggleButton)RB_Wave_Custom).IsChecked.Equals(true))
			{
				Global.KB.SetPerkeyWaveColorMode(8);
			}
			else
			{
				Global.KB.SetPerkeyWaveDefaultMode(0);
			}
		}
		else if (((FrameworkElement)val).Name.Contains("2"))
		{
			if (((ToggleButton)RB_Wave_Custom).IsChecked.Equals(true))
			{
				Global.KB.SetPerkeyWaveColorMode(9);
			}
			else
			{
				Global.KB.SetPerkeyWaveDefaultMode(1);
			}
		}
		else if (((FrameworkElement)val).Name.Contains("3"))
		{
			if (((ToggleButton)RB_Wave_Custom).IsChecked.Equals(true))
			{
				Global.KB.SetPerkeyWaveColorMode(10);
			}
			else
			{
				Global.KB.SetPerkeyWaveDefaultMode(2);
			}
		}
		else if (((FrameworkElement)val).Name.Contains("4"))
		{
			if (((ToggleButton)RB_Wave_Custom).IsChecked.Equals(true))
			{
				Global.KB.SetPerkeyWaveColorMode(11);
			}
			else
			{
				Global.KB.SetPerkeyWaveDefaultMode(3);
			}
		}
		else if (((FrameworkElement)val).Name.Contains("5"))
		{
			if (((ToggleButton)RB_Wave_Custom).IsChecked.Equals(true))
			{
				Global.KB.SetPerkeyWaveColorMode(12);
			}
			else
			{
				Global.KB.SetPerkeyWaveDefaultMode(4);
			}
		}
		else if (((FrameworkElement)val).Name.Contains("6"))
		{
			if (((ToggleButton)RB_Wave_Custom).IsChecked.Equals(true))
			{
				Global.KB.SetPerkeyWaveColorMode(13);
			}
			else
			{
				Global.KB.SetPerkeyWaveDefaultMode(5);
			}
		}
		else if (((FrameworkElement)val).Name.Contains("7"))
		{
			if (((ToggleButton)RB_Wave_Custom).IsChecked.Equals(true))
			{
				Global.KB.SetPerkeyWaveColorMode(14);
			}
			else
			{
				Global.KB.SetPerkeyWaveDefaultMode(6);
			}
		}
		else if (((FrameworkElement)val).Name.Contains("8"))
		{
			if (((ToggleButton)RB_Wave_Custom).IsChecked.Equals(true))
			{
				Global.KB.SetPerkeyWaveColorMode(15);
			}
			else
			{
				Global.KB.SetPerkeyWaveDefaultMode(7);
			}
		}
		SetSleepTimer();
	}

	private void RB_PerKey_Effect_breath_Click(object sender, RoutedEventArgs e)
	{
		Load_PerKey_Effet(1);
		UpdateRGBText();
	}

	private void RB_PerKey_Effect_Blink_Click(object sender, RoutedEventArgs e)
	{
		Load_PerKey_Effet(2);
		UpdateRGBText();
	}

	private void RB_PerKey_Effect_Random_Click(object sender, RoutedEventArgs e)
	{
		if (Global.KB.SupportPerkeyNewEffect())
		{
			Load_PerKey_Effet(9);
			UpdateRGBText();
		}
		else
		{
			Load_PerKey_Effet(3);
		}
	}

	private void RB_Perkey_Random_random_Click(object sender, RoutedEventArgs e)
	{
		Show_Color_KBLayout_UI(ColorUI: false, KBUI: false);
		Global.KB.SetPerkeyRandomRandomMode();
		SetSleepTimer();
	}

	private void RB_Perkey_Random_custom_Click(object sender, RoutedEventArgs e)
	{
		Show_Color_KBLayout_UI(ColorUI: true, KBUI: false);
		Global.KB.SetPerkeyRandomColorMode();
		SetSleepTimer();
		UpdateRGBText();
	}

	private void RB_PerKey_Effect_Scan_Click(object sender, RoutedEventArgs e)
	{
		if (Global.KB.SupportPerkeyNewEffect())
		{
			Load_PerKey_Effet(8);
			UpdateRGBText();
		}
		else
		{
			Load_PerKey_Effet(4);
		}
	}

	private void RB_PerKey_Effect_ripple_Click(object sender, RoutedEventArgs e)
	{
		Load_PerKey_Effet(5);
		UpdateRGBText();
	}

	private void RB_PerKey_Effect_Snake_Click(object sender, RoutedEventArgs e)
	{
		if (Global.KB.SupportPerkeyNewEffect())
		{
			Load_PerKey_Effet(10);
			UpdateRGBText();
		}
		else
		{
			Load_PerKey_Effet(6);
		}
	}

	private void RB_Snake_Random_Click(object sender, RoutedEventArgs e)
	{
		Show_Color_KBLayout_UI(ColorUI: false, KBUI: false);
		int snakeVector = GetSnakeVector();
		Global.KB.SetPerkeySnakeRandomMode(snakeVector);
		SetSleepTimer();
	}

	private void RB_Snake_Custom_Click(object sender, RoutedEventArgs e)
	{
		Show_Color_KBLayout_UI(ColorUI: true, KBUI: false);
		int perkeySnakeColorMode = GetSnakeVector() + 4;
		Global.KB.SetPerkeySnakeColorMode(perkeySnakeColorMode);
		SetSleepTimer();
		UpdateRGBText();
	}

	private int GetSnakeVector()
	{
		int result = 0;
		if (((ToggleButton)RB_Perkey_Snake_Arrow1).IsChecked.Equals(true))
		{
			result = 0;
		}
		else if (((ToggleButton)RB_Perkey_Snake_Arrow2).IsChecked.Equals(true))
		{
			result = 1;
		}
		else if (((ToggleButton)RB_Perkey_Snake_Arrow3).IsChecked.Equals(true))
		{
			result = 2;
		}
		else if (((ToggleButton)RB_Perkey_Snake_Arrow4).IsChecked.Equals(true))
		{
			result = 3;
		}
		return result;
	}

	private void RB_Perkey_Snake_Arrow_Click(object sender, RoutedEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		RadioButton val = (RadioButton)sender;
		if (((FrameworkElement)val).Name.Contains("1"))
		{
			if (((ToggleButton)RB_Snake_Custom).IsChecked.Equals(true))
			{
				Global.KB.SetPerkeySnakeColorMode(4);
			}
			else
			{
				Global.KB.SetPerkeySnakeRandomMode(0);
			}
		}
		else if (((FrameworkElement)val).Name.Contains("2"))
		{
			if (((ToggleButton)RB_Snake_Custom).IsChecked.Equals(true))
			{
				Global.KB.SetPerkeySnakeColorMode(5);
			}
			else
			{
				Global.KB.SetPerkeySnakeRandomMode(1);
			}
		}
		else if (((FrameworkElement)val).Name.Contains("3"))
		{
			if (((ToggleButton)RB_Snake_Custom).IsChecked.Equals(true))
			{
				Global.KB.SetPerkeySnakeColorMode(6);
			}
			else
			{
				Global.KB.SetPerkeySnakeRandomMode(2);
			}
		}
		else if (((FrameworkElement)val).Name.Contains("4"))
		{
			if (((ToggleButton)RB_Snake_Custom).IsChecked.Equals(true))
			{
				Global.KB.SetPerkeySnakeColorMode(7);
			}
			else
			{
				Global.KB.SetPerkeySnakeRandomMode(3);
			}
		}
		SetSleepTimer();
	}

	private void RB_Perkey_Breath_random_Click(object sender, RoutedEventArgs e)
	{
		Show_Color_KBLayout_UI(ColorUI: false, KBUI: false);
		Perkey_SetBreathRandomColor();
	}

	private void RB_Perkey_Breath_custom_Click(object sender, RoutedEventArgs e)
	{
		Show_Color_KBLayout_UI(ColorUI: true, KBUI: false);
		Global.KB.SetPerkeyBreathColorMode();
		SetSleepTimer();
		UpdateRGBText();
	}

	private void RB_Perkey_Scan_Random_Click(object sender, RoutedEventArgs e)
	{
		Show_Color_KBLayout_UI(ColorUI: false, KBUI: false);
		Global.KB.SetPerkeyScanRandomMode();
	}

	private void RB_Perkey_Scan_Custom_Click(object sender, RoutedEventArgs e)
	{
		Show_Color_KBLayout_UI(ColorUI: true, KBUI: false);
		Global.KB.SetPerkeyScanColorMode();
		SetSleepTimer();
		UpdateRGBText();
		if (!((ToggleButton)RB_Perkey_Scan_Color1).IsChecked.Equals(true) && !((ToggleButton)RB_Perkey_Scan_Color2).IsChecked.Equals(true))
		{
			((ToggleButton)RB_Perkey_Scan_Color1).IsChecked = true;
		}
	}

	private void RB_Perkey_Scan_Color1_Click(object sender, RoutedEventArgs e)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		Color perkeyScanColor = Global.KB.GetPerkeyScanColor1();
		SetRGBText(perkeyScanColor.R.ToString(), perkeyScanColor.G.ToString(), perkeyScanColor.B.ToString());
	}

	private void RB_Perkey_Scan_Color2_Click(object sender, RoutedEventArgs e)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		Color perkeyScanColor = Global.KB.GetPerkeyScanColor2();
		SetRGBText(perkeyScanColor.R.ToString(), perkeyScanColor.G.ToString(), perkeyScanColor.B.ToString());
	}

	private void RB_Perkey_Blink_random_Click(object sender, RoutedEventArgs e)
	{
		Show_Color_KBLayout_UI(ColorUI: false, KBUI: false);
		Perkey_SetBlinkRandomColor();
	}

	private void RB_Perkey_Blink_custom_Click(object sender, RoutedEventArgs e)
	{
		Show_Color_KBLayout_UI(ColorUI: true, KBUI: false);
		Global.KB.SetPerkeyBlinkColorMode();
		SetSleepTimer();
		UpdateRGBText();
	}

	private void RB_Perkey_Ripple_random_Click(object sender, RoutedEventArgs e)
	{
		Show_Color_KBLayout_UI(ColorUI: false, KBUI: false);
		if (((ToggleButton)RB_Perkey_Ripple_Ripple).IsChecked == true)
		{
			Perkey_SetRippon();
		}
		else
		{
			Perkey_SetReactive();
		}
	}

	private void RB_Perkey_Ripple_custom_Click(object sender, RoutedEventArgs e)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		Show_Color_KBLayout_UI(ColorUI: true, KBUI: false);
		Color perkeyRippleColor = Global.KB.GetPerkeyRippleColor();
		byte r = perkeyRippleColor.R;
		perkeyRippleColor = Global.KB.GetPerkeyRippleColor();
		byte g = perkeyRippleColor.G;
		perkeyRippleColor = Global.KB.GetPerkeyRippleColor();
		byte b = perkeyRippleColor.B;
		if (((ToggleButton)RB_Perkey_Ripple_Ripple).IsChecked == true)
		{
			Perkey_SetRipponColor(r, g, b);
		}
		else
		{
			Perkey_SetReactiveColor(r, g, b);
		}
		UpdateRGBText();
	}

	private void RB_Perkey_Ripple_Ripple_Click(object sender, RoutedEventArgs e)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		if (((ToggleButton)RB_Perkey_Ripple_custom).IsChecked == true)
		{
			Show_Color_KBLayout_UI(ColorUI: true, KBUI: false);
			Color perkeyRippleColor = Global.KB.GetPerkeyRippleColor();
			byte r = perkeyRippleColor.R;
			perkeyRippleColor = Global.KB.GetPerkeyRippleColor();
			byte g = perkeyRippleColor.G;
			perkeyRippleColor = Global.KB.GetPerkeyRippleColor();
			byte b = perkeyRippleColor.B;
			Perkey_SetRipponColor(r, g, b);
			UpdateRGBText();
		}
		else
		{
			Show_Color_KBLayout_UI(ColorUI: false, KBUI: false);
			Perkey_SetRippon();
		}
	}

	private void RB_Perkey_Ripple_Reactive_Click(object sender, RoutedEventArgs e)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		if (((ToggleButton)RB_Perkey_Ripple_custom).IsChecked == true)
		{
			Show_Color_KBLayout_UI(ColorUI: true, KBUI: false);
			Color perkeyRippleColor = Global.KB.GetPerkeyRippleColor();
			byte r = perkeyRippleColor.R;
			perkeyRippleColor = Global.KB.GetPerkeyRippleColor();
			byte g = perkeyRippleColor.G;
			perkeyRippleColor = Global.KB.GetPerkeyRippleColor();
			byte b = perkeyRippleColor.B;
			Perkey_SetReactiveColor(r, g, b);
			UpdateRGBText();
		}
		else
		{
			Show_Color_KBLayout_UI(ColorUI: false, KBUI: false);
			Perkey_SetReactive();
		}
	}

	private void RB_PerKey_Effect_Fn_Click(object sender, RoutedEventArgs e)
	{
		Load_PerKey_Effet(11);
		UpdateRGBText();
	}

	private void KbSpeedSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		if (((ToggleButton)RB_LEDMode_LightBarX170).IsChecked == true)
		{
			X170LB.SetSpeed((byte)((RangeBase)(Slider)sender).Value);
			return;
		}
		Global.KB.Speed = (int)((RangeBase)(Slider)sender).Value;
		Global.KB.SetStatus();
		if (Global.KB.SleepTimerTrigger.Equals(1))
		{
			Global.KB.SetSleepTimerTrigger(Global.KB.SleepTimer);
		}
		else
		{
			Global.KB.SetSleepTimerTriggerOff();
		}
	}

	private void Perkey_SetClearAll()
	{
		Global.KB.PerkeyClearColor();
	}

	private void Perkey_SetBreathRandomColor()
	{
		Global.KB.SetPerkeyBreathRandomMode();
		SetSleepTimer();
	}

	private void Perkey_SetBreathWithColor(byte red, byte green, byte blue)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		Global.KB.SetPerkeyBreathColorMode(Color.FromRgb(red, green, blue));
		SetSleepTimer();
	}

	private void Perkey_SetWave()
	{
		Global.KB.SetPerkeyWaveMode();
		SetSleepTimer();
	}

	private void Perkey_SetBlinkRandomColor()
	{
		Global.KB.SetPerkeyBlinkRandomMode();
		SetSleepTimer();
	}

	private void Perkey_SetBlinkWithColor(byte red, byte green, byte blue)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		Global.KB.SetPerkeyBlinkColorMode(Color.FromRgb(red, green, blue));
		SetSleepTimer();
	}

	private void Perkey_SetStaticKeyRGB(byte key, byte red, byte green, byte blue)
	{
		byte data = (byte)Math.Round(200.0 / 255.0 * (double)(int)blue, 0);
		SetLEDStatus(1, key, red, green, data);
	}

	private void Perkey_SetRippon()
	{
		Global.KB.SetPerkeyRippleRandomMode();
		SetSleepTimer();
	}

	private void Perkey_SetRipponColor(byte red, byte green, byte blue)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		if (red == 0 && green == 0 && blue == 0)
		{
			red = byte.MaxValue;
		}
		Global.KB.SetPerkeyRippleColorMode(Color.FromRgb(red, green, blue));
		SetSleepTimer();
	}

	private void Perkey_SetReactive()
	{
		Global.KB.SetPerkeyFIAORandomMode();
		SetSleepTimer();
	}

	private void Perkey_SetReactiveColor(byte red, byte green, byte blue)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		if (red == 0 && green == 0 && blue == 0)
		{
			red = byte.MaxValue;
		}
		Global.KB.SetPerkeyFIAOColorMode(Color.FromRgb(red, green, blue));
		SetSleepTimer();
	}

	private void Perkey_SetScan()
	{
		Global.KB.SetPerkeyScanMode();
		SetSleepTimer();
	}

	private void Perkey_SetSnake()
	{
		Global.KB.SetPerkeySnakeMode();
		SetSleepTimer();
	}

	private void Perkey_SetRandom()
	{
		Global.KB.SetPerkeyRandomMode();
		SetSleepTimer();
	}

	private void RB_KB_Effect_wave_Click(object sender, RoutedEventArgs e)
	{
		Global.KB.Mode = 4;
		Global.KB.SetRGB3ParStatusOn();
		Global.KB.SetMode();
		T_KB_Effect_mode.Text = ((FrameworkElement)RB_KB_Effect_wave).ToolTip.ToString();
	}

	private void RB_KB_Effect_Breath_Click(object sender, RoutedEventArgs e)
	{
		Global.KB.Mode = 2;
		Global.KB.SetRGB3ParStatusOn();
		Global.KB.SetMode();
		T_KB_Effect_mode.Text = ((FrameworkElement)RB_KB_Effect_Breath).ToolTip.ToString();
	}

	private void RB_KB_Effect_cycle_Click(object sender, RoutedEventArgs e)
	{
		Global.KB.Mode = 3;
		Global.KB.SetRGB3ParStatusOn();
		Global.KB.SetMode();
		T_KB_Effect_mode.Text = ((FrameworkElement)RB_KB_Effect_cycle).ToolTip.ToString();
	}

	private void RB_KB_Effect_random_Click(object sender, RoutedEventArgs e)
	{
		Global.KB.Mode = 0;
		Global.KB.SetRGB3ParStatusOn();
		Global.KB.SetMode();
		T_KB_Effect_mode.Text = ((FrameworkElement)RB_KB_Effect_random).ToolTip.ToString();
	}

	private void RB_KB_Effect_Flash_Click(object sender, RoutedEventArgs e)
	{
		Global.KB.Mode = 7;
		Global.KB.SetRGB3ParStatusOn();
		Global.KB.SetMode();
		T_KB_Effect_mode.Text = ((FrameworkElement)RB_KB_Effect_Flash).ToolTip.ToString();
	}

	private void RB_KB_Effect_Dance_Click(object sender, RoutedEventArgs e)
	{
		Global.KB.Mode = 5;
		Global.KB.SetRGB3ParStatusOn();
		Global.KB.SetMode();
		T_KB_Effect_mode.Text = ((FrameworkElement)RB_KB_Effect_Dance).ToolTip.ToString();
	}

	private void RB_KB_Effect_Tempo_Click(object sender, RoutedEventArgs e)
	{
		Global.KB.Mode = 6;
		Global.KB.SetRGB3ParStatusOn();
		Global.KB.SetMode();
		T_KB_Effect_mode.Text = ((FrameworkElement)RB_KB_Effect_Tempo).ToolTip.ToString();
	}

	private void KbBrightnessSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		int num = (int)((RangeBase)(Slider)sender).Value;
		if (KBType == 1)
		{
			Global.KB.SetBrightnessLevel(num);
		}
		else if (KBType == 2 || KBType == 6 || KBType == 22)
		{
			if (num == 0)
			{
				Global.KB.SetRGB3ParStatusOn();
				Global.KB.Status = 0;
				Global.KB.SetBrightnessLevel(num);
			}
			else
			{
				Global.KB.SetRGB3ParStatusOn();
				Global.KB.Status = 1;
				Global.KB.SetBrightnessLevel(num);
			}
		}
		else if (KBType == 3)
		{
			Global.KB.SetBrightnessLevel(num);
		}
		((UIElement)grid_KB_ALL).Opacity = 1.0 / ((RangeBase)KbBrightnessSlider).Maximum * (double)num;
		UpdateGridColor(num);
	}

	private void UpdateGridColor(int br)
	{
		if (KBType == 1)
		{
			return;
		}
		if (KBType == 2 || KBType == 6)
		{
			if (!((ToggleButton)RB_LEDMode_KB_Effect).IsChecked.HasValue || !((ToggleButton)RB_LEDMode_KB_Effect).IsChecked.Value)
			{
				if (br.Equals(0) || Global.KB.Status.Equals(0))
				{
					((UIElement)grid_color).IsEnabled = false;
					((UIElement)grid_KB_ALL).Opacity = 0.0;
				}
				else
				{
					((UIElement)grid_color).IsEnabled = true;
				}
			}
		}
		else
		{
			if (KBType != 3)
			{
				return;
			}
			if (((ToggleButton)RB_LEDMode_Perkey_static).IsChecked.HasValue && ((ToggleButton)RB_LEDMode_Perkey_static).IsChecked.Value)
			{
				if (br.Equals(0) || Global.KB.Status.Equals(0))
				{
					((UIElement)grid_color).IsEnabled = false;
				}
				else
				{
					((UIElement)grid_color).IsEnabled = true;
				}
				return;
			}
			if (((ToggleButton)RB_PerKey_Effect_wave).IsChecked.HasValue && ((ToggleButton)RB_PerKey_Effect_wave).IsChecked.Value && ((ToggleButton)RB_Wave_Custom).IsChecked.HasValue && ((ToggleButton)RB_Wave_Custom).IsChecked.Value && Global.KB.SupportPerkeyNewEffect())
			{
				if (br.Equals(0) || Global.KB.Status.Equals(0))
				{
					((UIElement)grid_color).IsEnabled = false;
				}
				else
				{
					((UIElement)grid_color).IsEnabled = true;
				}
			}
			if (((ToggleButton)RB_PerKey_Effect_Breath).IsChecked.HasValue && ((ToggleButton)RB_PerKey_Effect_Breath).IsChecked.Value && ((ToggleButton)RB_Perkey_Breath_custom).IsChecked.HasValue && ((ToggleButton)RB_Perkey_Breath_custom).IsChecked.Value)
			{
				if (br.Equals(0) || Global.KB.Status.Equals(0))
				{
					((UIElement)grid_color).IsEnabled = false;
				}
				else
				{
					((UIElement)grid_color).IsEnabled = true;
				}
			}
			if (((ToggleButton)RB_PerKey_Effect_Scan).IsChecked.HasValue && ((ToggleButton)RB_PerKey_Effect_Scan).IsChecked.Value && ((ToggleButton)RB_Perkey_Scan_Custom).IsChecked.HasValue && ((ToggleButton)RB_Perkey_Scan_Custom).IsChecked.Value && Global.KB.SupportPerkeyNewEffect())
			{
				if (br.Equals(0) || Global.KB.Status.Equals(0))
				{
					((UIElement)grid_color).IsEnabled = false;
				}
				else
				{
					((UIElement)grid_color).IsEnabled = true;
				}
			}
			if (((ToggleButton)RB_PerKey_Effect_Blink).IsChecked.HasValue && ((ToggleButton)RB_PerKey_Effect_Blink).IsChecked.Value && ((ToggleButton)RB_Perkey_Blink_custom).IsChecked.HasValue && ((ToggleButton)RB_Perkey_Blink_custom).IsChecked.Value)
			{
				if (br.Equals(0) || Global.KB.Status.Equals(0))
				{
					((UIElement)grid_color).IsEnabled = false;
				}
				else
				{
					((UIElement)grid_color).IsEnabled = true;
				}
			}
			if (((ToggleButton)RB_PerKey_Effect_Random).IsChecked.HasValue && ((ToggleButton)RB_PerKey_Effect_Random).IsChecked.Value && ((ToggleButton)RB_Perkey_Random_custom).IsChecked.HasValue && ((ToggleButton)RB_Perkey_Random_custom).IsChecked.Value && Global.KB.SupportPerkeyNewEffect())
			{
				if (br.Equals(0) || Global.KB.Status.Equals(0))
				{
					((UIElement)grid_color).IsEnabled = false;
				}
				else
				{
					((UIElement)grid_color).IsEnabled = true;
				}
			}
			if (((ToggleButton)RB_PerKey_Effect_ripple).IsChecked.HasValue && ((ToggleButton)RB_PerKey_Effect_ripple).IsChecked.Value && ((ToggleButton)RB_Perkey_Ripple_custom).IsChecked.HasValue && ((ToggleButton)RB_Perkey_Ripple_custom).IsChecked.Value)
			{
				if (br.Equals(0) || Global.KB.Status.Equals(0))
				{
					((UIElement)grid_color).IsEnabled = false;
				}
				else
				{
					((UIElement)grid_color).IsEnabled = true;
				}
			}
			if (((ToggleButton)RB_PerKey_Effect_Snake).IsChecked.HasValue && ((ToggleButton)RB_PerKey_Effect_Snake).IsChecked.Value && ((ToggleButton)RB_Snake_Custom).IsChecked.HasValue && ((ToggleButton)RB_Snake_Custom).IsChecked.Value && Global.KB.SupportPerkeyNewEffect())
			{
				if (br.Equals(0) || Global.KB.Status.Equals(0))
				{
					((UIElement)grid_color).IsEnabled = false;
				}
				else
				{
					((UIElement)grid_color).IsEnabled = true;
				}
			}
			if (((ToggleButton)RB_PerKey_Effect_Fn).IsChecked.HasValue && ((ToggleButton)RB_PerKey_Effect_Fn).IsChecked.Value)
			{
				if (br.Equals(0) || Global.KB.Status.Equals(0))
				{
					((UIElement)grid_color).IsEnabled = false;
				}
				else
				{
					((UIElement)grid_color).IsEnabled = true;
				}
			}
		}
	}

	public void UpdateKbStatus(int status)
	{
		if (status == 0)
		{
			if (KBType == 2 || KBType == 6 || KBType == 22)
			{
				Global.KB.Status = 0;
			}
			((RangeBase)KbBrightnessSlider).Value = 0.0;
			((UIElement)grid_color).IsEnabled = false;
			return;
		}
		Global.KB.Status = 1;
		status = Global.KB.UpdateCurrentBrightness();
		((RangeBase)KbBrightnessSlider).Value = status;
		if (status == 0 || ((ToggleButton)RB_LEDMode_Perkey_Effect).IsChecked == true || ((ToggleButton)RB_LEDMode_KB_Effect).IsChecked == true)
		{
			((UIElement)grid_color).IsEnabled = false;
		}
		if (((ToggleButton)RB_LEDMode_Perkey_Effect).IsChecked == true)
		{
			Show_UI_Perkey(2);
		}
		else
		{
			((UIElement)grid_color).IsEnabled = true;
		}
	}

	public void UpdateSpeedUI()
	{
		if (((ToggleButton)RB_LEDMode_LightBarX170).IsChecked == true)
		{
			((RangeBase)KbSpeedSlider).Value = (int)X170LB.Speed;
		}
		else
		{
			((RangeBase)KbSpeedSlider).Value = Global.KB.Speed;
		}
	}

	public void UpdateBrightnessEvent(object sender, EventArgs e)
	{
		((DispatcherObject)this).Dispatcher.BeginInvoke((Delegate)(Action)(() =>
		{
			Global.KB.UpdateCurrentBrightness();
			Global.KB.UpdateCurrentStatus();
			UpdateBrightnessUI();
		}), Array.Empty<object>());
	}

	public void UpdateUILanguageEvent(object sender, EventArgs e)
	{
		((DispatcherObject)this).Dispatcher.BeginInvoke((Delegate)(Action)(() =>
		{
			Global.MultiLang.Update_lang();
			LoadMultiLang();
			UpdateUIModeText();
			int flexikey_LED_Language = Global.Flexikey_LED_Language;
			switch (KBType)
			{
			case 1:
				UpdateKBLayout(flexikey_LED_Language);
				break;
			case 2:
				UpdateKBLayout(flexikey_LED_Language);
				break;
			case 6:
				UpdateKBLayout(flexikey_LED_Language);
				break;
			case 22:
				UpdateKBLayout(flexikey_LED_Language);
				break;
			}
			((UIElement)grid_KB_ALL).InvalidateVisual();
		}), Array.Empty<object>());
	}

	private void UpdateUIModeText()
	{
		switch (Global.KB.Mode)
		{
		case 0:
			T_KB_Effect_mode.Text = ((FrameworkElement)RB_KB_Effect_random).ToolTip.ToString();
			break;
		case 2:
			T_KB_Effect_mode.Text = ((FrameworkElement)RB_KB_Effect_Breath).ToolTip.ToString();
			break;
		case 3:
			T_KB_Effect_mode.Text = ((FrameworkElement)RB_KB_Effect_cycle).ToolTip.ToString();
			break;
		case 4:
			T_KB_Effect_mode.Text = ((FrameworkElement)RB_KB_Effect_wave).ToolTip.ToString();
			break;
		case 5:
			T_KB_Effect_mode.Text = ((FrameworkElement)RB_KB_Effect_Dance).ToolTip.ToString();
			break;
		case 6:
			T_KB_Effect_mode.Text = ((FrameworkElement)RB_KB_Effect_Tempo).ToolTip.ToString();
			break;
		case 7:
			T_KB_Effect_mode.Text = ((FrameworkElement)RB_KB_Effect_Flash).ToolTip.ToString();
			break;
		case 1:
			break;
		}
	}

	public void UpdateBrightnessUI()
	{
		int num = Global.KB.Status;
		int brightness = Global.KB.GetBrightness();
		if (KBType == 1)
		{
			num = 1;
		}
		if (num.Equals(0))
		{
			((RangeBase)KbBrightnessSlider).Value = 0.0;
		}
		else
		{
			((RangeBase)KbBrightnessSlider).Value = brightness;
		}
		if (((ToggleButton)RB_LEDMode_Perkey_Effect).IsChecked == true)
		{
			if ((((ToggleButton)RB_PerKey_Effect_Blink).IsChecked == true && ((ToggleButton)RB_Perkey_Blink_custom).IsChecked == true) || (((ToggleButton)RB_PerKey_Effect_Breath).IsChecked == true && ((ToggleButton)RB_Perkey_Breath_custom).IsChecked == true) || (((ToggleButton)RB_PerKey_Effect_ripple).IsChecked == true && ((ToggleButton)RB_Perkey_Ripple_custom).IsChecked == true))
			{
				if (num.Equals(0))
				{
					((UIElement)grid_color).IsEnabled = false;
				}
				else
				{
					((UIElement)grid_color).IsEnabled = true;
				}
			}
			else if (((ToggleButton)RB_PerKey_Effect_wave).IsChecked.Equals(true) && ((ToggleButton)RB_Wave_Custom).IsChecked.Equals(true))
			{
				if (Global.KB.SupportPerkeyNewEffect())
				{
					if (num.Equals(0))
					{
						((UIElement)grid_color).IsEnabled = false;
					}
					else
					{
						((UIElement)grid_color).IsEnabled = true;
					}
				}
			}
			else if (((ToggleButton)RB_PerKey_Effect_Scan).IsChecked.Equals(true) && ((ToggleButton)RB_Perkey_Scan_Custom).IsChecked.Equals(true))
			{
				if (Global.KB.SupportPerkeyNewEffect())
				{
					if (num.Equals(0))
					{
						((UIElement)grid_color).IsEnabled = false;
					}
					else
					{
						((UIElement)grid_color).IsEnabled = true;
					}
				}
			}
			else if (((ToggleButton)RB_PerKey_Effect_Random).IsChecked.Equals(true) && ((ToggleButton)RB_Perkey_Random_custom).IsChecked.Equals(true))
			{
				if (Global.KB.SupportPerkeyNewEffect())
				{
					if (num.Equals(0))
					{
						((UIElement)grid_color).IsEnabled = false;
					}
					else
					{
						((UIElement)grid_color).IsEnabled = true;
					}
				}
			}
			else if (((ToggleButton)RB_PerKey_Effect_Snake).IsChecked.Equals(true) && ((ToggleButton)RB_Snake_Custom).IsChecked.Equals(true))
			{
				if (Global.KB.SupportPerkeyNewEffect())
				{
					if (num.Equals(0))
					{
						((UIElement)grid_color).IsEnabled = false;
					}
					else
					{
						((UIElement)grid_color).IsEnabled = true;
					}
				}
			}
			else if (((ToggleButton)RB_PerKey_Effect_Fn).IsChecked.HasValue && ((ToggleButton)RB_PerKey_Effect_Fn).IsChecked.Value)
			{
				if (num.Equals(0))
				{
					((UIElement)grid_color).IsEnabled = false;
				}
				else
				{
					((UIElement)grid_color).IsEnabled = true;
				}
			}
			else
			{
				((UIElement)grid_color).IsEnabled = false;
			}
		}
		else if (((ToggleButton)RB_LEDMode_Perkey_static).IsChecked == true)
		{
			if (num.Equals(0))
			{
				((UIElement)grid_color).IsEnabled = false;
			}
			else
			{
				((UIElement)grid_color).IsEnabled = true;
			}
		}
		else if (num.Equals(0) || ((ToggleButton)RB_LEDMode_KB_Effect).IsChecked == true)
		{
			((UIElement)grid_color).IsEnabled = false;
		}
		else
		{
			((UIElement)grid_color).IsEnabled = true;
		}
	}

	public void UpdateBrightnessStatus(int status)
	{
		if (KBType == 3)
		{
			if (Global.KB.Status == 0)
			{
				status = 0;
			}
			((RangeBase)KbBrightnessSlider).Value = status;
		}
		else if (KBType == 2 || KBType == 6 || KBType == 22)
		{
			if (Global.KB.Status == 0)
			{
				status = 0;
			}
			switch (status)
			{
			case 0:
				Global.KB.Status = 0;
				((RangeBase)KbBrightnessSlider).Value = 0.0;
				break;
			case 1:
				Global.KB.Status = 1;
				Global.KB.SetBrightnessLevel(1);
				((RangeBase)KbBrightnessSlider).Value = 1.0;
				break;
			case 2:
				Global.KB.Status = 1;
				Global.KB.SetBrightnessLevel(2);
				((RangeBase)KbBrightnessSlider).Value = 2.0;
				break;
			case 3:
				Global.KB.Status = 1;
				Global.KB.SetBrightnessLevel(3);
				((RangeBase)KbBrightnessSlider).Value = 3.0;
				break;
			case 4:
				Global.KB.Status = 1;
				Global.KB.SetBrightnessLevel(4);
				((RangeBase)KbBrightnessSlider).Value = 4.0;
				break;
			}
		}
		else
		{
			((RangeBase)KbBrightnessSlider).Value = status;
		}
		if (((ToggleButton)RB_LEDMode_Perkey_Effect).IsChecked == true)
		{
			if ((((ToggleButton)RB_PerKey_Effect_Blink).IsChecked == true && ((ToggleButton)RB_Perkey_Blink_custom).IsChecked == true) || (((ToggleButton)RB_PerKey_Effect_Breath).IsChecked == true && ((ToggleButton)RB_Perkey_Breath_custom).IsChecked == true) || (((ToggleButton)RB_PerKey_Effect_ripple).IsChecked == true && ((ToggleButton)RB_Perkey_Ripple_custom).IsChecked == true))
			{
				if (status.Equals(0))
				{
					((UIElement)grid_color).IsEnabled = false;
				}
				else
				{
					((UIElement)grid_color).IsEnabled = true;
				}
			}
			else
			{
				((UIElement)grid_color).IsEnabled = false;
			}
		}
		else if (((ToggleButton)RB_LEDMode_Perkey_static).IsChecked == true)
		{
			if (status.Equals(0))
			{
				((UIElement)grid_color).IsEnabled = false;
			}
			else
			{
				((UIElement)grid_color).IsEnabled = true;
			}
		}
		else if (status.Equals(0) || ((ToggleButton)RB_LEDMode_KB_Effect).IsChecked == true)
		{
			((UIElement)grid_color).IsEnabled = false;
		}
		else
		{
			((UIElement)grid_color).IsEnabled = true;
		}
	}

	public void LoadKBSleepTimer()
	{
		UpdateSleepTimerUI();
	}

	public void UpdateSleepTimerUI()
	{
		if (Global.KB.SleepTimerTrigger == 0)
		{
			UpdateSleepStatus(0);
		}
		else
		{
			UpdateSleepStatus(Global.KB.SleepTimer);
		}
	}

	private void UpdateSleepStatus(int kb_sleep_timer)
	{
		if (kb_sleep_timer.Equals(0))
		{
			((ToggleButton)RB_KBSleepTimer_OFF).IsChecked = true;
			((UIElement)Canvas_sleep_timer_btn).Visibility = (Visibility)1;
		}
		else if (kb_sleep_timer < 7200)
		{
			((ToggleButton)RB_KBSleepTimer_ON).IsChecked = true;
			((UIElement)Canvas_sleep_timer_btn).Visibility = (Visibility)0;
			SetUISleepTimer(kb_sleep_timer / 60 / 60, kb_sleep_timer / 60 % 60, kb_sleep_timer % 60);
			UpdateSleepSecCbo();
		}
		else
		{
			((ToggleButton)RB_KBSleepTimer_ON).IsChecked = true;
			((UIElement)Canvas_sleep_timer_btn).Visibility = (Visibility)0;
			SetUISleepTimer(0, 0, 30);
			UpdateSleepSecCbo();
		}
	}

	private void SetUISleepTimer(int hh, int mm, int ss)
	{
		sleep_timer_init = false;
		if (hh.Equals(0) && mm.Equals(0) && ss < 5)
		{
			Global.KB.SleepTimer = 5;
			SetUISleepTimer(0, 0, 5);
		}
		else
		{
			((Selector)SleepTimerHourCustom).SelectedItem = hh;
			((Selector)SleepTimerMinCustom).SelectedItem = mm;
			((Selector)SleepTimerSecCustom).SelectedItem = ss;
		}
		sleep_timer_init = true;
	}

	private void RB_KBSleepTimer_OFF_Click(object sender, RoutedEventArgs e)
	{
		Global.KB.SleepTimerTrigger = 0;
		((UIElement)Canvas_sleep_timer_btn).Visibility = (Visibility)1;
		Global.KB.SetSleepTimerTriggerOff();
	}

	private void RB_KBSleepTimer_ON_Click(object sender, RoutedEventArgs e)
	{
		Global.KB.SleepTimerTrigger = 1;
		((UIElement)Canvas_sleep_timer_btn).Visibility = (Visibility)0;
		SetUISleepTimer(Global.KB.SleepTimer / 60 / 60, Global.KB.SleepTimer / 60 % 60, Global.KB.SleepTimer % 60);
		Global.KB.SetSleepTimerTrigger(Global.KB.SleepTimer);
	}

	private void SleepTimerCustom_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (!sleep_timer_init)
		{
			return;
		}
		_ = (Func<int, byte>)((int x) => (byte)(x / 256));
		_ = (Func<int, byte>)((int x) => (byte)(x % 256));
		if (!((Selector)SleepTimerSecCustom).SelectedIndex.Equals(-1) && !((Selector)SleepTimerMinCustom).SelectedIndex.Equals(-1) && !((Selector)SleepTimerHourCustom).SelectedIndex.Equals(-1))
		{
			int num = (int)((Selector)SleepTimerHourCustom).SelectedItem;
			int num2 = (int)((Selector)SleepTimerMinCustom).SelectedItem;
			int num3 = (int)((Selector)SleepTimerSecCustom).SelectedItem;
			if (num.Equals(0) && num2.Equals(0) && num3 < 5)
			{
				((Selector)SleepTimerSecCustom).SelectedItem = 5;
			}
			else
			{
				int sleepTimer = Convert.ToInt32(num3 + num2 * 60 + num * 3600);
				Global.KB.SleepTimer = sleepTimer;
				Global.KB.SetSleepTimerTrigger(Global.KB.SleepTimer);
			}
			UpdateSleepSecCbo();
		}
	}

	private void SetSleepTimer()
	{
		_ = (Func<int, byte>)((int x) => (byte)(x / 256));
		_ = (Func<int, byte>)((int x) => (byte)(x % 256));
		if (!((Selector)SleepTimerSecCustom).SelectedIndex.Equals(-1) && !((Selector)SleepTimerMinCustom).SelectedIndex.Equals(-1) && !((Selector)SleepTimerHourCustom).SelectedIndex.Equals(-1) && ((ToggleButton)RB_KBSleepTimer_OFF).IsChecked != true)
		{
			int num = (int)((Selector)SleepTimerHourCustom).SelectedItem;
			int num2 = (int)((Selector)SleepTimerMinCustom).SelectedItem;
			int num3 = (int)((Selector)SleepTimerSecCustom).SelectedItem;
			if (num.Equals(0) && num2.Equals(0) && num3 < 5)
			{
				((Selector)SleepTimerSecCustom).SelectedItem = 5;
				return;
			}
			int sleepTimer = Convert.ToInt32(num3 + num2 * 60 + num * 3600);
			Global.KB.SleepTimer = sleepTimer;
			Global.KB.SetSleepTimerTrigger(Global.KB.SleepTimer);
		}
	}

	private void UpdateSleepSecCbo()
	{
		if (KBType == 0)
		{
			return;
		}
		sleep_timer_init = false;
		if (((int)((Selector)SleepTimerHourCustom).SelectedValue).Equals(0) && ((int)((Selector)SleepTimerMinCustom).SelectedValue).Equals(0) && ((CollectionView)((ItemsControl)SleepTimerSecCustom).Items).Count > 55)
		{
			object selectedItem = ((Selector)SleepTimerSecCustom).SelectedItem;
			((ItemsControl)SleepTimerSecCustom).ItemsSource = null;
			List<int> list = new List<int>();
			for (int i = 5; i < 60; i++)
			{
				list.Add(i);
			}
			((ItemsControl)SleepTimerSecCustom).ItemsSource = list;
			((Selector)SleepTimerSecCustom).SelectedItem = selectedItem;
		}
		else if (((int)((Selector)SleepTimerHourCustom).SelectedValue != 0 || (int)((Selector)SleepTimerMinCustom).SelectedValue != 0) && ((CollectionView)((ItemsControl)SleepTimerSecCustom).Items).Count < 60)
		{
			object selectedItem2 = ((Selector)SleepTimerSecCustom).SelectedItem;
			((ItemsControl)SleepTimerSecCustom).ItemsSource = null;
			List<int> list2 = new List<int>();
			for (int j = 0; j < 60; j++)
			{
				list2.Add(j);
			}
			((ItemsControl)SleepTimerSecCustom).ItemsSource = list2;
			((Selector)SleepTimerSecCustom).SelectedItem = selectedItem2;
		}
		sleep_timer_init = true;
	}

	private void RB_KB_Partial_left_Click(object sender, RoutedEventArgs e)
	{
		UpdateRGBText();
	}

	private void RB_KB_Partial_Mid_Click(object sender, RoutedEventArgs e)
	{
		UpdateRGBText();
	}

	private void RB_KB_Partial_right_Click(object sender, RoutedEventArgs e)
	{
		UpdateRGBText();
	}

	private void BTN_color_picker_MouseLeave(object sender, MouseEventArgs e)
	{
		UpdateRGBText();
	}

	private void RB_KB_Partial_MouseLeave(object sender, MouseEventArgs e)
	{
		((UIElement)grid_KB_ALL).InvalidateVisual();
	}

	private void RB_KB_Partial_MouseEnter(object sender, MouseEventArgs e)
	{
		((UIElement)grid_KB_ALL).InvalidateVisual();
	}

	private void main_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Expected Obj, but got Unknown
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_022e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0238: Expected Obj, but got Unknown
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Expected Obj, but got Unknown
		if (KBType != 3 || ((ToggleButton)RB_LEDMode_Perkey_static).IsChecked == false)
		{
			return;
		}
		start_point = ((MouseEventArgs)e).GetPosition((IInputElement)(object)this);
		((Shape)myRect).Stroke = (Brush)(object)Brushes.White;
		Rectangle val = myRect;
		DoubleCollection val2 = new DoubleCollection();
		val2.Add(2.0);
		((Shape)val).StrokeDashArray = val2;
		((Shape)myRect).Fill = (Brush)(object)Brushes.Transparent;
		((FrameworkElement)myRect).HorizontalAlignment = (HorizontalAlignment)0;
		((FrameworkElement)myRect).VerticalAlignment = (VerticalAlignment)0;
		((FrameworkElement)myRect).Margin = new Thickness(start_point.X, start_point.Y, 0.0, 0.0);
		((FrameworkElement)myRect).Height = 0.0;
		((FrameworkElement)myRect).Width = 0.0;
		if (!((Panel)main).Children.Contains((UIElement)(object)myRect))
		{
			((Panel)main).Children.Add((UIElement)(object)myRect);
		}
		if (!Keyboard.IsKeyDown((Key)118) && !Keyboard.IsKeyDown((Key)119))
		{
			IEnumerable<KeyBoardLocation> source = kbl.Where((KeyBoardLocation tmp) =>
			{
				KeyBoardLocation keyBoardLocation = tmp;
				if (keyBoardLocation.LeftPoint < start_point.X)
				{
					keyBoardLocation = tmp;
					if (keyBoardLocation.RightPoint > start_point.X)
					{
						keyBoardLocation = tmp;
						if (keyBoardLocation.TopPoint < start_point.Y)
						{
							keyBoardLocation = tmp;
							return keyBoardLocation.BottomPoint > start_point.Y;
						}
						return false;
					}
				}
				return false;
			});
			if (source.Count() != 0)
			{
				foreach (CheckBox child in ((Panel)canvas_kb).Children)
				{
					CheckBox val3 = child;
					if (!source.First().Name.Equals(((FrameworkElement)val3).Name))
					{
						((ToggleButton)val3).IsChecked = false;
					}
				}
			}
			else
			{
				foreach (CheckBox child2 in ((Panel)canvas_kb).Children)
				{
					((ToggleButton)child2).IsChecked = false;
				}
			}
		}
		else
		{
			foreach (CheckBox child3 in ((Panel)canvas_kb).Children)
			{
				CheckBox cb = child3;
				if (((ToggleButton)cb).IsChecked == true)
				{
					int num = kbl.FindIndex((KeyBoardLocation x) => x.Name.Equals(((FrameworkElement)cb).Name));
					if (num != -1)
					{
						kbl_keep.Add(kbl[num]);
					}
				}
			}
		}
		is_mouse_trigger = true;
		((UIElement)main).CaptureMouse();
	}

	private void main_MouseMove(object sender, MouseEventArgs e)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0210: Unknown result type (might be due to invalid IL or missing references)
		//IL_024e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0253: Unknown result type (might be due to invalid IL or missing references)
		//IL_025a: Unknown result type (might be due to invalid IL or missing references)
		//IL_025f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0323: Unknown result type (might be due to invalid IL or missing references)
		//IL_0328: Unknown result type (might be due to invalid IL or missing references)
		//IL_032f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0334: Unknown result type (might be due to invalid IL or missing references)
		//IL_0298: Unknown result type (might be due to invalid IL or missing references)
		//IL_029d: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02be: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0315: Unknown result type (might be due to invalid IL or missing references)
		//IL_031a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0399: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a0: Expected Obj, but got Unknown
		//IL_044e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0455: Expected Obj, but got Unknown
		//IL_0549: Unknown result type (might be due to invalid IL or missing references)
		//IL_0550: Expected Obj, but got Unknown
		if (KBType != 3 || ((ToggleButton)RB_LEDMode_Perkey_static).IsChecked == false || (int)e.LeftButton == 0 || !is_mouse_trigger)
		{
			return;
		}
		end_point = e.GetPosition((IInputElement)(object)this);
		double num = end_point.X - start_point.X;
		double num2 = end_point.Y - start_point.Y;
		if (num >= 0.0 && num2 >= 0.0)
		{
			((FrameworkElement)myRect).Margin = new Thickness(start_point.X, start_point.Y, 0.0, 0.0);
			((FrameworkElement)myRect).Width = num;
			((FrameworkElement)myRect).Height = num2;
		}
		else if (num >= 0.0 && num2 < 0.0)
		{
			((FrameworkElement)myRect).Margin = new Thickness(start_point.X, end_point.Y, 0.0, 0.0);
			((FrameworkElement)myRect).Width = num;
			((FrameworkElement)myRect).Height = 0.0 - num2;
		}
		else if (num < 0.0 && num2 >= 0.0)
		{
			((FrameworkElement)myRect).Margin = new Thickness(end_point.X, start_point.Y, 0.0, 0.0);
			((FrameworkElement)myRect).Width = 0.0 - num;
			((FrameworkElement)myRect).Height = num2;
		}
		else if (num < 0.0 && num2 < 0.0)
		{
			((FrameworkElement)myRect).Margin = new Thickness(end_point.X, end_point.Y, 0.0, 0.0);
			((FrameworkElement)myRect).Width = 0.0 - num;
			((FrameworkElement)myRect).Height = 0.0 - num2;
		}
		Point tmp_left_top;
		Point tmp_right_bottom;
		if (num >= 0.0 && num2 >= 0.0)
		{
			tmp_left_top = start_point;
			tmp_right_bottom = end_point;
		}
		else if (num >= 0.0 && num2 < 0.0)
		{
			tmp_left_top = new Point(start_point.X, end_point.Y);
			tmp_right_bottom = new Point(end_point.X, start_point.Y);
		}
		else if (num < 0.0 && num2 >= 0.0)
		{
			tmp_left_top = new Point(end_point.X, start_point.Y);
			tmp_right_bottom = new Point(start_point.X, end_point.Y);
		}
		else
		{
			tmp_left_top = end_point;
			tmp_right_bottom = start_point;
		}
		IEnumerable<KeyBoardLocation> enumerable = kbl.Where((KeyBoardLocation tmp) =>
		{
			KeyBoardLocation keyBoardLocation = tmp;
			int num3;
			if (keyBoardLocation.LeftPoint < tmp_left_top.X)
			{
				keyBoardLocation = tmp;
				num3 = ((keyBoardLocation.RightPoint < tmp_left_top.X) ? 1 : 0);
			}
			else
			{
				num3 = 0;
			}
			keyBoardLocation = tmp;
			int num4;
			if (keyBoardLocation.LeftPoint > tmp_right_bottom.X)
			{
				keyBoardLocation = tmp;
				num4 = ((keyBoardLocation.RightPoint > tmp_right_bottom.X) ? 1 : 0);
			}
			else
			{
				num4 = 0;
			}
			int num5 = num3 | num4;
			keyBoardLocation = tmp;
			int num6;
			if (keyBoardLocation.TopPoint < tmp_left_top.Y)
			{
				keyBoardLocation = tmp;
				num6 = ((keyBoardLocation.BottomPoint < tmp_left_top.Y) ? 1 : 0);
			}
			else
			{
				num6 = 0;
			}
			int num7 = num5 | num6;
			keyBoardLocation = tmp;
			int num8;
			if (keyBoardLocation.TopPoint > tmp_right_bottom.Y)
			{
				keyBoardLocation = tmp;
				num8 = ((keyBoardLocation.BottomPoint > tmp_right_bottom.Y) ? 1 : 0);
			}
			else
			{
				num8 = 0;
			}
			return (num7 | num8) == 0;
		});
		if (kbl_last_time.Count.Equals(0))
		{
			foreach (KeyBoardLocation item in enumerable)
			{
				foreach (CheckBox child in ((Panel)canvas_kb).Children)
				{
					CheckBox val = child;
					if (item.Name.Equals(((FrameworkElement)val).Name))
					{
						((ToggleButton)val).IsChecked = true;
						break;
					}
				}
			}
		}
		else
		{
			foreach (KeyBoardLocation item2 in enumerable)
			{
				if (kbl_last_time.Contains(item2))
				{
					kbl_last_time.Remove(item2);
					continue;
				}
				foreach (CheckBox child2 in ((Panel)canvas_kb).Children)
				{
					CheckBox val2 = child2;
					if (item2.Name.Equals(((FrameworkElement)val2).Name))
					{
						((ToggleButton)val2).IsChecked = true;
						break;
					}
				}
			}
			if (kbl_last_time.Count != 0)
			{
				foreach (KeyBoardLocation item3 in kbl_last_time)
				{
					bool flag = false;
					foreach (KeyBoardLocation item4 in kbl_keep)
					{
						if (item4.Name.Equals(item3.Name))
						{
							flag = true;
						}
					}
					if (flag)
					{
						continue;
					}
					foreach (CheckBox child3 in ((Panel)canvas_kb).Children)
					{
						CheckBox val3 = child3;
						if (item3.Name.Equals(((FrameworkElement)val3).Name))
						{
							((ToggleButton)val3).IsChecked = false;
							break;
						}
					}
				}
			}
		}
		kbl_last_time.Clear();
		foreach (KeyBoardLocation item5 in enumerable)
		{
			kbl_last_time.Add(item5);
		}
	}

	private void main_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
	{
		if (KBType == 3 && ((ToggleButton)RB_LEDMode_Perkey_static).IsChecked != false)
		{
			if (((Panel)main).Children.Contains((UIElement)(object)myRect))
			{
				((Panel)main).Children.Remove((UIElement)(object)myRect);
			}
			((UIElement)grid_KB_ALL).InvalidateVisual();
			is_mouse_trigger = false;
			kbl_last_time.Clear();
			kbl_keep.Clear();
			((UIElement)main).ReleaseMouseCapture();
		}
	}

	private void templateRoot_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		main_MouseLeftButtonDown(sender, e);
	}

	private void RB_LEDMode_LOGO_Click(object sender, RoutedEventArgs e)
	{
		switch (KBType)
		{
		case 2:
			((UIElement)grid_KB_ALL).Visibility = (Visibility)1;
			((UIElement)grid_KB_Partial).Visibility = (Visibility)1;
			((UIElement)Canvas_KB_Effect).Visibility = (Visibility)1;
			break;
		case 3:
			Show_Color_KBLayout_UI(ColorUI: true, KBUI: false);
			((UIElement)grid_LED_Speed).Visibility = (Visibility)1;
			((UIElement)Canvas_Perkey_Effect).Visibility = (Visibility)1;
			break;
		}
		((UIElement)grid_KB_Brightness).Visibility = (Visibility)1;
		((UIElement)grid_KB_Sleep_Timer).Visibility = (Visibility)1;
		((UIElement)grid_color).IsEnabled = true;
		((UIElement)BTN_color_picker).IsEnabled = false;
		((UIElement)canvas_KB_layout).Visibility = (Visibility)1;
		((UIElement)grid_perkey_static).Visibility = (Visibility)1;
		((UIElement)GridLogo).Visibility = (Visibility)0;
		if (Global.KB.SupportOverrideBootEffect())
		{
			((UIElement)ChkKBSelectBootEffect).Visibility = (Visibility)1;
		}
		UpdateRGBText();
	}

	private void RB_LEDMode_LOGO_Unchecked(object sender, RoutedEventArgs e)
	{
		((UIElement)grid_KB_Brightness).Visibility = (Visibility)0;
		((UIElement)grid_KB_Sleep_Timer).Visibility = (Visibility)0;
		((UIElement)BTN_color_picker).IsEnabled = true;
		if (Global.KB.SupportOverrideBootEffect())
		{
			((UIElement)ChkKBSelectBootEffect).Visibility = (Visibility)0;
		}
		((UIElement)GridLogo).Visibility = (Visibility)1;
		((UIElement)canvas_KB_layout).Visibility = (Visibility)0;
	}

	private void RB_LEDMode_LightBar_Click(object sender, RoutedEventArgs e)
	{
		switch (KBType)
		{
		case 2:
			((UIElement)grid_KB_ALL).Visibility = (Visibility)1;
			((UIElement)grid_KB_Partial).Visibility = (Visibility)1;
			((UIElement)Canvas_KB_Effect).Visibility = (Visibility)1;
			break;
		case 3:
			Show_Color_KBLayout_UI(ColorUI: true, KBUI: false);
			((UIElement)grid_LED_Speed).Visibility = (Visibility)1;
			((UIElement)Canvas_Perkey_Effect).Visibility = (Visibility)1;
			break;
		}
		((UIElement)grid_KB_Brightness).Visibility = (Visibility)1;
		((UIElement)grid_KB_Sleep_Timer).Visibility = (Visibility)1;
		((UIElement)grid_color).IsEnabled = true;
		((UIElement)canvas_KB_layout).Visibility = (Visibility)1;
		((UIElement)grid_perkey_static).Visibility = (Visibility)1;
		((UIElement)GridLightBar).Visibility = (Visibility)0;
		if (Global.KB.SupportOverrideBootEffect())
		{
			((UIElement)ChkKBSelectBootEffect).Visibility = (Visibility)1;
		}
		UpdateRGBText();
	}

	private void RB_LEDMode_LightBar_Unchecked(object sender, RoutedEventArgs e)
	{
		((UIElement)grid_KB_Brightness).Visibility = (Visibility)0;
		((UIElement)grid_KB_Sleep_Timer).Visibility = (Visibility)0;
		if (Global.KB.SupportOverrideBootEffect())
		{
			((UIElement)ChkKBSelectBootEffect).Visibility = (Visibility)0;
		}
		((UIElement)GridLightBar).Visibility = (Visibility)1;
		((UIElement)canvas_KB_layout).Visibility = (Visibility)0;
	}

	private void DisableLightBar()
	{
		if (Global.KB.SupportLightbar())
		{
			((UIElement)RB_LEDMode_LightBar).Opacity = 0.3;
			((UIElement)RB_LEDMode_LightBar).IsEnabled = false;
		}
	}

	private void EnableLightBar()
	{
		if (Global.KB.SupportLightbar())
		{
			((UIElement)RB_LEDMode_LightBar).Opacity = 1.0;
			((UIElement)RB_LEDMode_LightBar).IsEnabled = true;
		}
	}

	private void ChkKBSelectBootEffect_Click(object sender, RoutedEventArgs e)
	{
		if (((ToggleButton)ChkKBSelectBootEffect).IsChecked == true)
		{
			Global.KB.SetOverrideBootEffect(1);
		}
		else
		{
			Global.KB.SetOverrideBootEffect(0);
		}
	}

	private void main_Loaded(object sender, RoutedEventArgs e)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected Obj, but got Unknown
		((Control)userControl).BorderBrush = (Brush)new SolidColorBrush(Color.FromArgb(byte.MaxValue, byte.MaxValue, (byte)0, (byte)210));
		SMBIOS sMBIOS = new SMBIOS();
		System_ManufacturerName = sMBIOS.System.ManufacturerName;
		Init_UI();
		Open_UI();
	}

	private void RB_LEDMode_Perkey_static_Checked(object sender, RoutedEventArgs e)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected Obj, but got Unknown
		try
		{
			((Control)BTN_color_plate_black).BorderBrush = (Brush)new SolidColorBrush(Color.FromArgb(byte.MaxValue, (byte)0, (byte)0, (byte)0));
		}
		catch
		{
		}
	}

	private void RB_LEDMode_Perkey_static_Unchecked(object sender, RoutedEventArgs e)
	{
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Expected Obj, but got Unknown
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Expected Obj, but got Unknown
		try
		{
			Color[] color = new Color[10];
			Global.KB.GetPalette(ref color);
			if (color[9].R != 0 && color[9].G != 0 && color[9].B != 0)
			{
				((Control)BTN_color_plate_black).BorderBrush = (Brush)new SolidColorBrush(Color.FromArgb(byte.MaxValue, color[9].R, color[9].G, color[9].B));
			}
			else
			{
				((Control)BTN_color_plate_black).BorderBrush = (Brush)new SolidColorBrush(Color.FromArgb(byte.MaxValue, (byte)192, (byte)192, (byte)192));
			}
		}
		catch
		{
		}
	}

	private void RB_LEDMode_LightBarX170_Click(object sender, RoutedEventArgs e)
	{
		switch (KBType)
		{
		case 2:
			((UIElement)grid_KB_ALL).Visibility = (Visibility)1;
			((UIElement)grid_KB_Partial).Visibility = (Visibility)1;
			((UIElement)Canvas_KB_Effect).Visibility = (Visibility)1;
			break;
		case 3:
			Show_Color_KBLayout_UI(ColorUI: true, KBUI: false);
			((UIElement)Canvas_Perkey_Effect).Visibility = (Visibility)1;
			break;
		}
		((UIElement)grid_LED_Speed).Visibility = (Visibility)0;
		((Panel)SP_BR).Children.Clear();
		((Panel)SP_BR).Children.Add((UIElement)(object)SP_BR_X170LB);
		((UIElement)grid_KB_Sleep_Timer).Visibility = (Visibility)1;
		((UIElement)canvas_KB_layout).Visibility = (Visibility)1;
		((UIElement)grid_perkey_static).Visibility = (Visibility)1;
		((UIElement)GridLightBar_X170).Visibility = (Visibility)0;
		((UIElement)ChkKBSelectBootEffect).Visibility = (Visibility)1;
		((UIElement)Canvas_X170LightBar_Effect).Visibility = (Visibility)0;
		((UIElement)grid_color).IsEnabled = false;
		switch (X170LB.Mode)
		{
		case 176:
			((ToggleButton)RB_x170_Effect_Static).IsChecked = true;
			Update_LightBar_UI(176, X170LB.Static_R, X170LB.Static_G, X170LB.Static_B);
			break;
		case 178:
			((ToggleButton)RB_x170_Effect_Breath).IsChecked = true;
			if (X170LB.BreathMode == 0)
			{
				((ToggleButton)RB_X170_Breath_random).IsChecked = true;
				Update_LightBar_UI_OFF(178);
			}
			else
			{
				((ToggleButton)RB_X170_Breath_custom).IsChecked = true;
				Update_LightBar_UI(178, X170LB.Breath_R, X170LB.Breath_G, X170LB.Breath_B);
			}
			break;
		case 179:
			((ToggleButton)RB_x170_Effect_Blink).IsChecked = true;
			if (X170LB.BlinkMode == 0)
			{
				((ToggleButton)RB_X170_Blink_random).IsChecked = true;
				Update_LightBar_UI_OFF(179);
			}
			else
			{
				((ToggleButton)RB_X170_Blink_custom).IsChecked = true;
				Update_LightBar_UI(179, X170LB.Blink_R, X170LB.Blink_G, X170LB.Blink_B);
			}
			break;
		case 180:
			((ToggleButton)RB_x170_Effect_ColorCycle).IsChecked = true;
			break;
		case 181:
			((ToggleButton)RB_x170_Effect_Meteor).IsChecked = true;
			if (X170LB.MeteorMode == 0)
			{
				((ToggleButton)RB_X170_Meteor_random).IsChecked = true;
				Update_LightBar_UI_OFF(181);
			}
			else
			{
				((ToggleButton)RB_X170_Meteor_custom).IsChecked = true;
				Update_LightBar_UI(181, X170LB.Meteor_R, X170LB.Meteor_G, X170LB.Meteor_B);
			}
			break;
		case 182:
			((ToggleButton)RB_x170_Effect_wave).IsChecked = true;
			break;
		case 183:
			((ToggleButton)RB_x170_Effect_ripple).IsChecked = true;
			break;
		case 184:
			((ToggleButton)RB_x170_Effect_Random).IsChecked = true;
			break;
		default:
			((ToggleButton)RB_x170_Effect_Meteor).IsChecked = true;
			break;
		}
		UpdateSpeedUI();
		if (X170LB.LED_ON == 0)
		{
			((RangeBase)X170LB_BrightnessSlider).Value = 0.0;
		}
		else
		{
			((RangeBase)X170LB_BrightnessSlider).Value = (int)X170LB.Brightness;
		}
		((UIElement)R_color_plate_layer).Visibility = (Visibility)1;
		((UIElement)BTN_color_plate_black).Visibility = (Visibility)1;
		((UIElement)BTN_color_plate_white).Visibility = (Visibility)1;
		((UIElement)grud_9_color_picker).Visibility = (Visibility)0;
		((UIElement)grud_10_color_picker).Visibility = (Visibility)1;
		((UIElement)grid_color_picker).Visibility = (Visibility)1;
		((UIElement)grid_color_text).Visibility = (Visibility)1;
	}

	private void RB_LEDMode_LightBarX170_Unchecked(object sender, RoutedEventArgs e)
	{
		((Panel)SP_BR).Children.Clear();
		((Panel)SP_BR).Children.Add((UIElement)(object)SP_BR_KB);
		((UIElement)grid_KB_Sleep_Timer).Visibility = (Visibility)0;
		if (Global.KB.SupportOverrideBootEffect())
		{
			((UIElement)ChkKBSelectBootEffect).Visibility = (Visibility)0;
		}
		((UIElement)GridLightBar_X170).Visibility = (Visibility)1;
		((UIElement)canvas_KB_layout).Visibility = (Visibility)0;
		((UIElement)Canvas_X170LightBar_Effect).Visibility = (Visibility)1;
		((UIElement)R_color_plate_layer).Visibility = (Visibility)0;
		((UIElement)BTN_color_plate_black).Visibility = (Visibility)0;
		((UIElement)BTN_color_plate_white).Visibility = (Visibility)0;
		((UIElement)grud_9_color_picker).Visibility = (Visibility)1;
		((UIElement)grud_10_color_picker).Visibility = (Visibility)0;
		((UIElement)grid_color_picker).Visibility = (Visibility)0;
		((UIElement)grid_color_text).Visibility = (Visibility)0;
		UpdateSpeedUI();
	}

	private void RB_x170_Effect_Static_Checked(object sender, RoutedEventArgs e)
	{
		if (x170LightBar_InitStatus)
		{
			Update_LightBar_UI(176, X170LB.Static_R, X170LB.Static_G, X170LB.Static_B);
		}
	}

	private void RB_x170_Effect_Breath_Checked(object sender, RoutedEventArgs e)
	{
		if (x170LightBar_InitStatus)
		{
			if (X170LB.BreathMode == 0)
			{
				((ToggleButton)RB_X170_Breath_random).IsChecked = true;
				Update_LightBar_UI_OFF(178);
			}
			else
			{
				((ToggleButton)RB_X170_Breath_custom).IsChecked = true;
				Update_LightBar_UI(178, X170LB.Breath_R, X170LB.Breath_G, X170LB.Breath_B);
			}
		}
	}

	private void RB_x170_Effect_Blink_Checked(object sender, RoutedEventArgs e)
	{
		if (x170LightBar_InitStatus)
		{
			if (X170LB.BlinkMode == 0)
			{
				((ToggleButton)RB_X170_Blink_random).IsChecked = true;
				Update_LightBar_UI_OFF(179);
			}
			else
			{
				((ToggleButton)RB_X170_Blink_custom).IsChecked = true;
				Update_LightBar_UI(179, X170LB.Blink_R, X170LB.Blink_G, X170LB.Blink_B);
			}
		}
	}

	private void RB_x170_Effect_ColorCycle_Checked(object sender, RoutedEventArgs e)
	{
		if (x170LightBar_InitStatus)
		{
			Update_LightBar_UI_OFF(180);
		}
	}

	private void RB_x170_Effect_Meteor_Checked(object sender, RoutedEventArgs e)
	{
		if (x170LightBar_InitStatus)
		{
			if (X170LB.MeteorMode == 0)
			{
				((ToggleButton)RB_X170_Meteor_random).IsChecked = true;
				Update_LightBar_UI_OFF(181);
			}
			else
			{
				((ToggleButton)RB_X170_Meteor_custom).IsChecked = true;
				Update_LightBar_UI(181, X170LB.Meteor_R, X170LB.Meteor_G, X170LB.Meteor_B);
			}
		}
	}

	private void RB_x170_Effect_wave_Checked(object sender, RoutedEventArgs e)
	{
		if (x170LightBar_InitStatus)
		{
			Update_LightBar_UI_OFF(182);
		}
	}

	private void RB_x170_Effect_ripple_Checked(object sender, RoutedEventArgs e)
	{
		if (x170LightBar_InitStatus)
		{
			Update_LightBar_UI_OFF(183);
		}
	}

	private void RB_x170_Effect_Random_Checked(object sender, RoutedEventArgs e)
	{
		if (x170LightBar_InitStatus)
		{
			Update_LightBar_UI_OFF(184);
		}
	}

	private void RB_X170_Breath_custom_Checked(object sender, RoutedEventArgs e)
	{
		Update_LightBar_UI(178, X170LB.Breath_R, X170LB.Breath_G, X170LB.Breath_B);
	}

	private void RB_X170_Breath_random_Checked(object sender, RoutedEventArgs e)
	{
		Update_LightBar_UI_OFF(178);
	}

	private void RB_X170_Blink_custom_Checked(object sender, RoutedEventArgs e)
	{
		Update_LightBar_UI(179, X170LB.Blink_R, X170LB.Blink_G, X170LB.Blink_B);
	}

	private void RB_X170_Blink_random_Checked(object sender, RoutedEventArgs e)
	{
		Update_LightBar_UI_OFF(179);
	}

	private void RB_X170_Meteor_custom_Checked(object sender, RoutedEventArgs e)
	{
		Update_LightBar_UI(181, X170LB.Meteor_R, X170LB.Meteor_G, X170LB.Meteor_B);
	}

	private void RB_X170_Meteor_random_Checked(object sender, RoutedEventArgs e)
	{
		Update_LightBar_UI_OFF(181);
	}

	private void X170LB_BrightnessSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		if (!x170LightBar_InitStatus)
		{
			return;
		}
		byte b = (byte)((RangeBase)(Slider)sender).Value;
		if (b == 0)
		{
			X170LB.SetLED_OFF();
			((UIElement)Canvas_X170LightBar_Effect).IsEnabled = false;
			((UIElement)Canvas_X170LightBar_Effect).Opacity = 0.3;
			((UIElement)grid_color).IsEnabled = false;
			return;
		}
		X170LB.SetBrightness(b);
		((UIElement)Canvas_X170LightBar_Effect).IsEnabled = true;
		((UIElement)Canvas_X170LightBar_Effect).Opacity = 1.0;
		if (((ToggleButton)RB_x170_Effect_Static).IsChecked == true || (((ToggleButton)RB_x170_Effect_Meteor).IsChecked == true && ((ToggleButton)RB_X170_Meteor_custom).IsChecked == true) || (((ToggleButton)RB_x170_Effect_Breath).IsChecked == true && ((ToggleButton)RB_X170_Breath_custom).IsChecked == true) || (((ToggleButton)RB_x170_Effect_Blink).IsChecked == true && ((ToggleButton)RB_X170_Blink_custom).IsChecked == true))
		{
			((UIElement)grid_color).IsEnabled = true;
		}
	}

	private void Update_LightBar_UI(byte cmd, byte R, byte G, byte B)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Expected Obj, but got Unknown
		((UIElement)grid_color).IsEnabled = true;
		UpdateRGBText();
		X170LB.Set_CustomRGB(cmd, R, G, B);
		((Shape)Show_LightBar_x170).Fill = (Brush)new SolidColorBrush(Color.FromRgb(R, G, B));
	}

	private void Update_LightBar_UI_OFF(byte cmd)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
		((UIElement)grid_color).IsEnabled = false;
		X170LB.Set_Mode(cmd);
		((Shape)Show_LightBar_x170).Fill = (Brush)new SolidColorBrush(Color.FromRgb((byte)0, (byte)0, (byte)0));
	}

	private void BTN_color_plate_sky_blue1_MouseMove(object sender, MouseEventArgs e)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		txt_color_isKeyboardFocus = false;
		ComboBox val = txt_color_red;
		Color val2 = (Color)((DependencyObject)((Control)BTN_color_plate_sky_blue1).BorderBrush).GetValue(SolidColorBrush.ColorProperty);
		val.Text = val2.R.ToString();
		ComboBox val3 = txt_color_green;
		val2 = (Color)((DependencyObject)((Control)BTN_color_plate_sky_blue1).BorderBrush).GetValue(SolidColorBrush.ColorProperty);
		val3.Text = val2.G.ToString();
		ComboBox val4 = txt_color_blue;
		val2 = (Color)((DependencyObject)((Control)BTN_color_plate_sky_blue1).BorderBrush).GetValue(SolidColorBrush.ColorProperty);
		val4.Text = val2.B.ToString();
	}

	private void BTN_color_plate_bule1_MouseMove(object sender, MouseEventArgs e)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		txt_color_isKeyboardFocus = false;
		ComboBox val = txt_color_red;
		Color val2 = (Color)((DependencyObject)((Control)BTN_color_plate_bule1).BorderBrush).GetValue(SolidColorBrush.ColorProperty);
		val.Text = val2.R.ToString();
		ComboBox val3 = txt_color_green;
		val2 = (Color)((DependencyObject)((Control)BTN_color_plate_bule1).BorderBrush).GetValue(SolidColorBrush.ColorProperty);
		val3.Text = val2.G.ToString();
		ComboBox val4 = txt_color_blue;
		val2 = (Color)((DependencyObject)((Control)BTN_color_plate_bule1).BorderBrush).GetValue(SolidColorBrush.ColorProperty);
		val4.Text = val2.B.ToString();
	}

	private void BTN_color_plate_purple1_MouseMove(object sender, MouseEventArgs e)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		txt_color_isKeyboardFocus = false;
		ComboBox val = txt_color_red;
		Color val2 = (Color)((DependencyObject)((Control)BTN_color_plate_purple1).BorderBrush).GetValue(SolidColorBrush.ColorProperty);
		val.Text = val2.R.ToString();
		ComboBox val3 = txt_color_green;
		val2 = (Color)((DependencyObject)((Control)BTN_color_plate_purple1).BorderBrush).GetValue(SolidColorBrush.ColorProperty);
		val3.Text = val2.G.ToString();
		ComboBox val4 = txt_color_blue;
		val2 = (Color)((DependencyObject)((Control)BTN_color_plate_purple1).BorderBrush).GetValue(SolidColorBrush.ColorProperty);
		val4.Text = val2.B.ToString();
	}

	private void BTN_color_plate_pink1_MouseMove(object sender, MouseEventArgs e)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		txt_color_isKeyboardFocus = false;
		ComboBox val = txt_color_red;
		Color val2 = (Color)((DependencyObject)((Control)BTN_color_plate_pink1).BorderBrush).GetValue(SolidColorBrush.ColorProperty);
		val.Text = val2.R.ToString();
		ComboBox val3 = txt_color_green;
		val2 = (Color)((DependencyObject)((Control)BTN_color_plate_pink1).BorderBrush).GetValue(SolidColorBrush.ColorProperty);
		val3.Text = val2.G.ToString();
		ComboBox val4 = txt_color_blue;
		val2 = (Color)((DependencyObject)((Control)BTN_color_plate_pink1).BorderBrush).GetValue(SolidColorBrush.ColorProperty);
		val4.Text = val2.B.ToString();
	}

	private void BTN_color_plate_9_MouseMove(object sender, MouseEventArgs e)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		txt_color_isKeyboardFocus = false;
		ComboBox val = txt_color_red;
		Color val2 = (Color)((DependencyObject)((Control)BTN_color_plate_9).BorderBrush).GetValue(SolidColorBrush.ColorProperty);
		val.Text = val2.R.ToString();
		ComboBox val3 = txt_color_green;
		val2 = (Color)((DependencyObject)((Control)BTN_color_plate_9).BorderBrush).GetValue(SolidColorBrush.ColorProperty);
		val3.Text = val2.G.ToString();
		ComboBox val4 = txt_color_blue;
		val2 = (Color)((DependencyObject)((Control)BTN_color_plate_9).BorderBrush).GetValue(SolidColorBrush.ColorProperty);
		val4.Text = val2.B.ToString();
	}

	private void ListView_SelectionChanged()
	{
	}

	private void Get_PanelSize()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	void IComponentConnector.Connect(int connectionId, object target)
	{
		//IL_06b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c2: Expected Obj, but got Unknown
		//IL_06cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d9: Expected Obj, but got Unknown
		//IL_06e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f0: Expected Obj, but got Unknown
		//IL_06fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0707: Expected Obj, but got Unknown
		//IL_0714: Unknown result type (might be due to invalid IL or missing references)
		//IL_071e: Expected Obj, but got Unknown
		//IL_0721: Unknown result type (might be due to invalid IL or missing references)
		//IL_072b: Expected Obj, but got Unknown
		//IL_072e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0738: Expected Obj, but got Unknown
		//IL_073b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0745: Expected Obj, but got Unknown
		//IL_0748: Unknown result type (might be due to invalid IL or missing references)
		//IL_0752: Expected Obj, but got Unknown
		//IL_0755: Unknown result type (might be due to invalid IL or missing references)
		//IL_075f: Expected Obj, but got Unknown
		//IL_0762: Unknown result type (might be due to invalid IL or missing references)
		//IL_076c: Expected Obj, but got Unknown
		//IL_076f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0779: Expected Obj, but got Unknown
		//IL_077c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0786: Expected Obj, but got Unknown
		//IL_0789: Unknown result type (might be due to invalid IL or missing references)
		//IL_0793: Expected Obj, but got Unknown
		//IL_0796: Unknown result type (might be due to invalid IL or missing references)
		//IL_07a0: Expected Obj, but got Unknown
		//IL_07a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ad: Expected Obj, but got Unknown
		//IL_07ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_07c4: Expected Obj, but got Unknown
		//IL_07d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_07db: Expected Obj, but got Unknown
		//IL_07e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f2: Expected Obj, but got Unknown
		//IL_07f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ff: Expected Obj, but got Unknown
		//IL_080c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0816: Expected Obj, but got Unknown
		//IL_0819: Unknown result type (might be due to invalid IL or missing references)
		//IL_0823: Expected Obj, but got Unknown
		//IL_0826: Unknown result type (might be due to invalid IL or missing references)
		//IL_0830: Expected Obj, but got Unknown
		//IL_083d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0847: Expected Obj, but got Unknown
		//IL_0854: Unknown result type (might be due to invalid IL or missing references)
		//IL_085e: Expected Obj, but got Unknown
		//IL_0861: Unknown result type (might be due to invalid IL or missing references)
		//IL_086b: Expected Obj, but got Unknown
		//IL_086e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0878: Expected Obj, but got Unknown
		//IL_0885: Unknown result type (might be due to invalid IL or missing references)
		//IL_088f: Expected Obj, but got Unknown
		//IL_0892: Unknown result type (might be due to invalid IL or missing references)
		//IL_089c: Expected Obj, but got Unknown
		//IL_08a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_08b3: Expected Obj, but got Unknown
		//IL_08b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_08c0: Expected Obj, but got Unknown
		//IL_08cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_08d7: Expected Obj, but got Unknown
		//IL_08da: Unknown result type (might be due to invalid IL or missing references)
		//IL_08e4: Expected Obj, but got Unknown
		//IL_08e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_08f1: Expected Obj, but got Unknown
		//IL_08f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_08fe: Expected Obj, but got Unknown
		//IL_0901: Unknown result type (might be due to invalid IL or missing references)
		//IL_090b: Expected Obj, but got Unknown
		//IL_0918: Unknown result type (might be due to invalid IL or missing references)
		//IL_0922: Expected Obj, but got Unknown
		//IL_092f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0939: Expected Obj, but got Unknown
		//IL_093c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0946: Expected Obj, but got Unknown
		//IL_0953: Unknown result type (might be due to invalid IL or missing references)
		//IL_095d: Expected Obj, but got Unknown
		//IL_096a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0974: Expected Obj, but got Unknown
		//IL_0977: Unknown result type (might be due to invalid IL or missing references)
		//IL_0981: Expected Obj, but got Unknown
		//IL_0984: Unknown result type (might be due to invalid IL or missing references)
		//IL_098e: Expected Obj, but got Unknown
		//IL_0991: Unknown result type (might be due to invalid IL or missing references)
		//IL_099b: Expected Obj, but got Unknown
		//IL_099e: Unknown result type (might be due to invalid IL or missing references)
		//IL_09a8: Expected Obj, but got Unknown
		//IL_09ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_09b5: Expected Obj, but got Unknown
		//IL_09b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_09c2: Expected Obj, but got Unknown
		//IL_09c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_09cf: Expected Obj, but got Unknown
		//IL_09d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_09dc: Expected Obj, but got Unknown
		//IL_09df: Unknown result type (might be due to invalid IL or missing references)
		//IL_09e9: Expected Obj, but got Unknown
		//IL_09ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_09f6: Expected Obj, but got Unknown
		//IL_09f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a03: Expected Obj, but got Unknown
		//IL_0a06: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a10: Expected Obj, but got Unknown
		//IL_0a13: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a1d: Expected Obj, but got Unknown
		//IL_0a20: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a2a: Expected Obj, but got Unknown
		//IL_0a2d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a37: Expected Obj, but got Unknown
		//IL_0a44: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a4e: Expected Obj, but got Unknown
		//IL_0a5b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a65: Expected Obj, but got Unknown
		//IL_0a72: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a7c: Expected Obj, but got Unknown
		//IL_0a7f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a89: Expected Obj, but got Unknown
		//IL_0a96: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aa0: Expected Obj, but got Unknown
		//IL_0aad: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ab7: Expected Obj, but got Unknown
		//IL_0ac4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ace: Expected Obj, but got Unknown
		//IL_0ad1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0adb: Expected Obj, but got Unknown
		//IL_0ae8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0af2: Expected Obj, but got Unknown
		//IL_0aff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b09: Expected Obj, but got Unknown
		//IL_0b16: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b20: Expected Obj, but got Unknown
		//IL_0b23: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b2d: Expected Obj, but got Unknown
		//IL_0b30: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b3a: Expected Obj, but got Unknown
		//IL_0b3d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b47: Expected Obj, but got Unknown
		//IL_0b4a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b54: Expected Obj, but got Unknown
		//IL_0b57: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b61: Expected Obj, but got Unknown
		//IL_0b64: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b6e: Expected Obj, but got Unknown
		//IL_0b71: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b7b: Expected Obj, but got Unknown
		//IL_0b7e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b88: Expected Obj, but got Unknown
		//IL_0b8b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b95: Expected Obj, but got Unknown
		//IL_0b98: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ba2: Expected Obj, but got Unknown
		//IL_0ba5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0baf: Expected Obj, but got Unknown
		//IL_0bb2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bbc: Expected Obj, but got Unknown
		//IL_0bbf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bc9: Expected Obj, but got Unknown
		//IL_0bcc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bd6: Expected Obj, but got Unknown
		//IL_0bd9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0be3: Expected Obj, but got Unknown
		//IL_0be6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bf0: Expected Obj, but got Unknown
		//IL_0bf3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bfd: Expected Obj, but got Unknown
		//IL_0c00: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c0a: Expected Obj, but got Unknown
		//IL_0c0d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c17: Expected Obj, but got Unknown
		//IL_0c1a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c24: Expected Obj, but got Unknown
		//IL_0c27: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c31: Expected Obj, but got Unknown
		//IL_0c34: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c3e: Expected Obj, but got Unknown
		//IL_0c41: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c4b: Expected Obj, but got Unknown
		//IL_0c4e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c58: Expected Obj, but got Unknown
		//IL_0c5b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c65: Expected Obj, but got Unknown
		//IL_0c68: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c72: Expected Obj, but got Unknown
		//IL_0c75: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c7f: Expected Obj, but got Unknown
		//IL_0c82: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c8c: Expected Obj, but got Unknown
		//IL_0c8f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c99: Expected Obj, but got Unknown
		//IL_0c9c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ca6: Expected Obj, but got Unknown
		//IL_0ca9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cb3: Expected Obj, but got Unknown
		//IL_0cb6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cc0: Expected Obj, but got Unknown
		//IL_0cc3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ccd: Expected Obj, but got Unknown
		//IL_0cd0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cda: Expected Obj, but got Unknown
		//IL_0cdd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ce7: Expected Obj, but got Unknown
		//IL_0cea: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cf4: Expected Obj, but got Unknown
		//IL_0cf7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d01: Expected Obj, but got Unknown
		//IL_0d04: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d0e: Expected Obj, but got Unknown
		//IL_0d11: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d1b: Expected Obj, but got Unknown
		//IL_0d1e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d28: Expected Obj, but got Unknown
		//IL_0d2b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d35: Expected Obj, but got Unknown
		//IL_0d38: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d42: Expected Obj, but got Unknown
		//IL_0d45: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d4f: Expected Obj, but got Unknown
		//IL_0d52: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d5c: Expected Obj, but got Unknown
		//IL_0d5f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d69: Expected Obj, but got Unknown
		//IL_0d6c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d76: Expected Obj, but got Unknown
		//IL_0d79: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d83: Expected Obj, but got Unknown
		//IL_0d86: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d90: Expected Obj, but got Unknown
		//IL_0d93: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d9d: Expected Obj, but got Unknown
		//IL_0da0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0daa: Expected Obj, but got Unknown
		//IL_0dad: Unknown result type (might be due to invalid IL or missing references)
		//IL_0db7: Expected Obj, but got Unknown
		//IL_0dba: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dc4: Expected Obj, but got Unknown
		//IL_0dc7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dd1: Expected Obj, but got Unknown
		//IL_0dd4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dde: Expected Obj, but got Unknown
		//IL_0de1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0deb: Expected Obj, but got Unknown
		//IL_0dee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0df8: Expected Obj, but got Unknown
		//IL_0dfb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e05: Expected Obj, but got Unknown
		//IL_0e08: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e12: Expected Obj, but got Unknown
		//IL_0e15: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e1f: Expected Obj, but got Unknown
		//IL_0e22: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e2c: Expected Obj, but got Unknown
		//IL_0e2f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e39: Expected Obj, but got Unknown
		//IL_0e3c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e46: Expected Obj, but got Unknown
		//IL_0e49: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e53: Expected Obj, but got Unknown
		//IL_0e56: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e60: Expected Obj, but got Unknown
		//IL_0e63: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e6d: Expected Obj, but got Unknown
		//IL_0e70: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e7a: Expected Obj, but got Unknown
		//IL_0e7d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e87: Expected Obj, but got Unknown
		//IL_0e8a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e94: Expected Obj, but got Unknown
		//IL_0e97: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ea1: Expected Obj, but got Unknown
		//IL_0ea4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0eae: Expected Obj, but got Unknown
		//IL_0eb1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ebb: Expected Obj, but got Unknown
		//IL_0ebe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ec8: Expected Obj, but got Unknown
		//IL_0ecb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ed5: Expected Obj, but got Unknown
		//IL_0ed8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ee2: Expected Obj, but got Unknown
		//IL_0ee5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0eef: Expected Obj, but got Unknown
		//IL_0ef2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0efc: Expected Obj, but got Unknown
		//IL_0eff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f09: Expected Obj, but got Unknown
		//IL_0f0c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f16: Expected Obj, but got Unknown
		//IL_0f19: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f23: Expected Obj, but got Unknown
		//IL_0f26: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f30: Expected Obj, but got Unknown
		//IL_0f33: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f3d: Expected Obj, but got Unknown
		//IL_0f40: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f4a: Expected Obj, but got Unknown
		//IL_0f4d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f57: Expected Obj, but got Unknown
		//IL_0f5a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f64: Expected Obj, but got Unknown
		//IL_0f67: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f71: Expected Obj, but got Unknown
		//IL_0f74: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f7e: Expected Obj, but got Unknown
		//IL_0f81: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f8b: Expected Obj, but got Unknown
		//IL_0f8e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f98: Expected Obj, but got Unknown
		//IL_0f9b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fa5: Expected Obj, but got Unknown
		//IL_0fa8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fb2: Expected Obj, but got Unknown
		//IL_0fb5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fbf: Expected Obj, but got Unknown
		//IL_0fc2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fcc: Expected Obj, but got Unknown
		//IL_0fcf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fd9: Expected Obj, but got Unknown
		//IL_0fdc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fe6: Expected Obj, but got Unknown
		//IL_0fe9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ff3: Expected Obj, but got Unknown
		//IL_0ff6: Unknown result type (might be due to invalid IL or missing references)
		//IL_1000: Expected Obj, but got Unknown
		//IL_1003: Unknown result type (might be due to invalid IL or missing references)
		//IL_100d: Expected Obj, but got Unknown
		//IL_1010: Unknown result type (might be due to invalid IL or missing references)
		//IL_101a: Expected Obj, but got Unknown
		//IL_101d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1027: Expected Obj, but got Unknown
		//IL_102a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1034: Expected Obj, but got Unknown
		//IL_1037: Unknown result type (might be due to invalid IL or missing references)
		//IL_1041: Expected Obj, but got Unknown
		//IL_1044: Unknown result type (might be due to invalid IL or missing references)
		//IL_104e: Expected Obj, but got Unknown
		//IL_1051: Unknown result type (might be due to invalid IL or missing references)
		//IL_105b: Expected Obj, but got Unknown
		//IL_105e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1068: Expected Obj, but got Unknown
		//IL_106b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1075: Expected Obj, but got Unknown
		//IL_1078: Unknown result type (might be due to invalid IL or missing references)
		//IL_1082: Expected Obj, but got Unknown
		//IL_1085: Unknown result type (might be due to invalid IL or missing references)
		//IL_108f: Expected Obj, but got Unknown
		//IL_1092: Unknown result type (might be due to invalid IL or missing references)
		//IL_109c: Expected Obj, but got Unknown
		//IL_109f: Unknown result type (might be due to invalid IL or missing references)
		//IL_10a9: Expected Obj, but got Unknown
		//IL_10ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_10b6: Expected Obj, but got Unknown
		//IL_10b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_10c3: Expected Obj, but got Unknown
		//IL_10c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_10d0: Expected Obj, but got Unknown
		//IL_10d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_10dd: Expected Obj, but got Unknown
		//IL_10e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_10ea: Expected Obj, but got Unknown
		//IL_10ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_10f7: Expected Obj, but got Unknown
		//IL_10fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_1104: Expected Obj, but got Unknown
		//IL_1107: Unknown result type (might be due to invalid IL or missing references)
		//IL_1111: Expected Obj, but got Unknown
		//IL_1114: Unknown result type (might be due to invalid IL or missing references)
		//IL_111e: Expected Obj, but got Unknown
		//IL_1121: Unknown result type (might be due to invalid IL or missing references)
		//IL_112b: Expected Obj, but got Unknown
		//IL_112e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1138: Expected Obj, but got Unknown
		//IL_113b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1145: Expected Obj, but got Unknown
		//IL_1148: Unknown result type (might be due to invalid IL or missing references)
		//IL_1152: Expected Obj, but got Unknown
		//IL_1155: Unknown result type (might be due to invalid IL or missing references)
		//IL_115f: Expected Obj, but got Unknown
		//IL_1162: Unknown result type (might be due to invalid IL or missing references)
		//IL_116c: Expected Obj, but got Unknown
		//IL_116f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1179: Expected Obj, but got Unknown
		//IL_117c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1186: Expected Obj, but got Unknown
		//IL_1189: Unknown result type (might be due to invalid IL or missing references)
		//IL_1193: Expected Obj, but got Unknown
		//IL_1196: Unknown result type (might be due to invalid IL or missing references)
		//IL_11a0: Expected Obj, but got Unknown
		//IL_11a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_11ad: Expected Obj, but got Unknown
		//IL_11b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_11ba: Expected Obj, but got Unknown
		//IL_11bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_11c7: Expected Obj, but got Unknown
		//IL_11ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_11d4: Expected Obj, but got Unknown
		//IL_11d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_11e1: Expected Obj, but got Unknown
		//IL_11e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_11ee: Expected Obj, but got Unknown
		//IL_11f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_11fb: Expected Obj, but got Unknown
		//IL_11fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_1208: Expected Obj, but got Unknown
		//IL_120b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1215: Expected Obj, but got Unknown
		//IL_1218: Unknown result type (might be due to invalid IL or missing references)
		//IL_1222: Expected Obj, but got Unknown
		//IL_1225: Unknown result type (might be due to invalid IL or missing references)
		//IL_122f: Expected Obj, but got Unknown
		//IL_1232: Unknown result type (might be due to invalid IL or missing references)
		//IL_123c: Expected Obj, but got Unknown
		//IL_123f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1249: Expected Obj, but got Unknown
		//IL_124c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1256: Expected Obj, but got Unknown
		//IL_1259: Unknown result type (might be due to invalid IL or missing references)
		//IL_1263: Expected Obj, but got Unknown
		//IL_1266: Unknown result type (might be due to invalid IL or missing references)
		//IL_1270: Expected Obj, but got Unknown
		//IL_1273: Unknown result type (might be due to invalid IL or missing references)
		//IL_127d: Expected Obj, but got Unknown
		//IL_1280: Unknown result type (might be due to invalid IL or missing references)
		//IL_128a: Expected Obj, but got Unknown
		//IL_128d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1297: Expected Obj, but got Unknown
		//IL_129a: Unknown result type (might be due to invalid IL or missing references)
		//IL_12a4: Expected Obj, but got Unknown
		//IL_12a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_12b1: Expected Obj, but got Unknown
		//IL_12b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_12be: Expected Obj, but got Unknown
		//IL_12c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_12cb: Expected Obj, but got Unknown
		//IL_12ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_12d8: Expected Obj, but got Unknown
		//IL_12db: Unknown result type (might be due to invalid IL or missing references)
		//IL_12e5: Expected Obj, but got Unknown
		//IL_12e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_12f2: Expected Obj, but got Unknown
		//IL_12ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_1309: Expected Obj, but got Unknown
		//IL_130c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1316: Expected Obj, but got Unknown
		//IL_1319: Unknown result type (might be due to invalid IL or missing references)
		//IL_1323: Expected Obj, but got Unknown
		//IL_1326: Unknown result type (might be due to invalid IL or missing references)
		//IL_1330: Expected Obj, but got Unknown
		//IL_1333: Unknown result type (might be due to invalid IL or missing references)
		//IL_133d: Expected Obj, but got Unknown
		//IL_1340: Unknown result type (might be due to invalid IL or missing references)
		//IL_134a: Expected Obj, but got Unknown
		//IL_134d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1357: Expected Obj, but got Unknown
		//IL_1364: Unknown result type (might be due to invalid IL or missing references)
		//IL_136e: Expected Obj, but got Unknown
		//IL_1371: Unknown result type (might be due to invalid IL or missing references)
		//IL_137b: Expected Obj, but got Unknown
		//IL_1388: Unknown result type (might be due to invalid IL or missing references)
		//IL_1392: Expected Obj, but got Unknown
		//IL_1395: Unknown result type (might be due to invalid IL or missing references)
		//IL_139f: Expected Obj, but got Unknown
		//IL_13ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_13b6: Expected Obj, but got Unknown
		//IL_13b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_13c3: Expected Obj, but got Unknown
		//IL_13d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_13da: Expected Obj, but got Unknown
		//IL_13dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_13e7: Expected Obj, but got Unknown
		//IL_13f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_13fe: Expected Obj, but got Unknown
		//IL_1401: Unknown result type (might be due to invalid IL or missing references)
		//IL_140b: Expected Obj, but got Unknown
		//IL_1418: Unknown result type (might be due to invalid IL or missing references)
		//IL_1422: Expected Obj, but got Unknown
		//IL_1425: Unknown result type (might be due to invalid IL or missing references)
		//IL_142f: Expected Obj, but got Unknown
		//IL_143c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1446: Expected Obj, but got Unknown
		//IL_1449: Unknown result type (might be due to invalid IL or missing references)
		//IL_1453: Expected Obj, but got Unknown
		//IL_1456: Unknown result type (might be due to invalid IL or missing references)
		//IL_1460: Expected Obj, but got Unknown
		//IL_1463: Unknown result type (might be due to invalid IL or missing references)
		//IL_146d: Expected Obj, but got Unknown
		//IL_1470: Unknown result type (might be due to invalid IL or missing references)
		//IL_147a: Expected Obj, but got Unknown
		//IL_147d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1487: Expected Obj, but got Unknown
		//IL_148a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1494: Expected Obj, but got Unknown
		//IL_1497: Unknown result type (might be due to invalid IL or missing references)
		//IL_14a1: Expected Obj, but got Unknown
		//IL_14a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_14ae: Expected Obj, but got Unknown
		//IL_14b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_14bb: Expected Obj, but got Unknown
		//IL_14be: Unknown result type (might be due to invalid IL or missing references)
		//IL_14c8: Expected Obj, but got Unknown
		//IL_14cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_14d5: Expected Obj, but got Unknown
		//IL_14ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_14f9: Expected Obj, but got Unknown
		//IL_14fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_1506: Expected Obj, but got Unknown
		//IL_1509: Unknown result type (might be due to invalid IL or missing references)
		//IL_1513: Expected Obj, but got Unknown
		//IL_1516: Unknown result type (might be due to invalid IL or missing references)
		//IL_1520: Expected Obj, but got Unknown
		//IL_1523: Unknown result type (might be due to invalid IL or missing references)
		//IL_152d: Expected Obj, but got Unknown
		//IL_1530: Unknown result type (might be due to invalid IL or missing references)
		//IL_153a: Expected Obj, but got Unknown
		//IL_153d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1547: Expected Obj, but got Unknown
		//IL_154a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1554: Expected Obj, but got Unknown
		//IL_1557: Unknown result type (might be due to invalid IL or missing references)
		//IL_1561: Expected Obj, but got Unknown
		//IL_1564: Unknown result type (might be due to invalid IL or missing references)
		//IL_156e: Expected Obj, but got Unknown
		//IL_1571: Unknown result type (might be due to invalid IL or missing references)
		//IL_157b: Expected Obj, but got Unknown
		//IL_157e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1588: Expected Obj, but got Unknown
		//IL_158b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1595: Expected Obj, but got Unknown
		//IL_1598: Unknown result type (might be due to invalid IL or missing references)
		//IL_15a2: Expected Obj, but got Unknown
		//IL_15a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_15af: Expected Obj, but got Unknown
		//IL_15b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_15bc: Expected Obj, but got Unknown
		//IL_15bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_15c9: Expected Obj, but got Unknown
		//IL_15cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_15d6: Expected Obj, but got Unknown
		//IL_15d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_15e3: Expected Obj, but got Unknown
		//IL_15fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_1607: Expected Obj, but got Unknown
		//IL_160a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1614: Expected Obj, but got Unknown
		//IL_1617: Unknown result type (might be due to invalid IL or missing references)
		//IL_1621: Expected Obj, but got Unknown
		//IL_1624: Unknown result type (might be due to invalid IL or missing references)
		//IL_162e: Expected Obj, but got Unknown
		//IL_1631: Unknown result type (might be due to invalid IL or missing references)
		//IL_163b: Expected Obj, but got Unknown
		//IL_163e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1648: Expected Obj, but got Unknown
		//IL_164b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1655: Expected Obj, but got Unknown
		//IL_1658: Unknown result type (might be due to invalid IL or missing references)
		//IL_1662: Expected Obj, but got Unknown
		//IL_1665: Unknown result type (might be due to invalid IL or missing references)
		//IL_166f: Expected Obj, but got Unknown
		//IL_1672: Unknown result type (might be due to invalid IL or missing references)
		//IL_167c: Expected Obj, but got Unknown
		//IL_167f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1689: Expected Obj, but got Unknown
		//IL_168c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1696: Expected Obj, but got Unknown
		//IL_1699: Unknown result type (might be due to invalid IL or missing references)
		//IL_16a3: Expected Obj, but got Unknown
		//IL_16a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_16b0: Expected Obj, but got Unknown
		//IL_16b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_16bd: Expected Obj, but got Unknown
		//IL_16c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_16ca: Expected Obj, but got Unknown
		//IL_16cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_16d7: Expected Obj, but got Unknown
		//IL_16f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_16fb: Expected Obj, but got Unknown
		//IL_16fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_1708: Expected Obj, but got Unknown
		//IL_170b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1715: Expected Obj, but got Unknown
		//IL_1718: Unknown result type (might be due to invalid IL or missing references)
		//IL_1722: Expected Obj, but got Unknown
		//IL_1725: Unknown result type (might be due to invalid IL or missing references)
		//IL_172f: Expected Obj, but got Unknown
		//IL_1732: Unknown result type (might be due to invalid IL or missing references)
		//IL_173c: Expected Obj, but got Unknown
		//IL_173f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1749: Expected Obj, but got Unknown
		//IL_174c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1756: Expected Obj, but got Unknown
		//IL_1759: Unknown result type (might be due to invalid IL or missing references)
		//IL_1763: Expected Obj, but got Unknown
		//IL_1770: Unknown result type (might be due to invalid IL or missing references)
		//IL_177a: Expected Obj, but got Unknown
		//IL_177d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1787: Expected Obj, but got Unknown
		//IL_1794: Unknown result type (might be due to invalid IL or missing references)
		//IL_179e: Expected Obj, but got Unknown
		//IL_17a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_17ab: Expected Obj, but got Unknown
		//IL_17b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_17c2: Expected Obj, but got Unknown
		//IL_17c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_17cf: Expected Obj, but got Unknown
		//IL_17dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_17e6: Expected Obj, but got Unknown
		//IL_17e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_17f3: Expected Obj, but got Unknown
		//IL_17f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_1800: Expected Obj, but got Unknown
		//IL_180d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1817: Expected Obj, but got Unknown
		//IL_181a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1824: Expected Obj, but got Unknown
		//IL_1831: Unknown result type (might be due to invalid IL or missing references)
		//IL_183b: Expected Obj, but got Unknown
		//IL_183e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1848: Expected Obj, but got Unknown
		//IL_184b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1855: Expected Obj, but got Unknown
		//IL_1858: Unknown result type (might be due to invalid IL or missing references)
		//IL_1862: Expected Obj, but got Unknown
		//IL_1865: Unknown result type (might be due to invalid IL or missing references)
		//IL_186f: Expected Obj, but got Unknown
		//IL_1872: Unknown result type (might be due to invalid IL or missing references)
		//IL_187c: Expected Obj, but got Unknown
		//IL_187f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1889: Expected Obj, but got Unknown
		//IL_188c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1896: Expected Obj, but got Unknown
		//IL_1899: Unknown result type (might be due to invalid IL or missing references)
		//IL_18a3: Expected Obj, but got Unknown
		//IL_18a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_18b0: Expected Obj, but got Unknown
		//IL_18b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_18bd: Expected Obj, but got Unknown
		//IL_18c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_18ca: Expected Obj, but got Unknown
		//IL_18d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_18e1: Expected Obj, but got Unknown
		//IL_18e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_18ee: Expected Obj, but got Unknown
		//IL_18fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_1905: Expected Obj, but got Unknown
		//IL_1908: Unknown result type (might be due to invalid IL or missing references)
		//IL_1912: Expected Obj, but got Unknown
		//IL_1915: Unknown result type (might be due to invalid IL or missing references)
		//IL_191f: Expected Obj, but got Unknown
		//IL_192c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1936: Expected Obj, but got Unknown
		//IL_1939: Unknown result type (might be due to invalid IL or missing references)
		//IL_1943: Expected Obj, but got Unknown
		//IL_1950: Unknown result type (might be due to invalid IL or missing references)
		//IL_195a: Expected Obj, but got Unknown
		//IL_195d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1967: Expected Obj, but got Unknown
		//IL_1974: Unknown result type (might be due to invalid IL or missing references)
		//IL_197e: Expected Obj, but got Unknown
		//IL_1981: Unknown result type (might be due to invalid IL or missing references)
		//IL_198b: Expected Obj, but got Unknown
		//IL_1998: Unknown result type (might be due to invalid IL or missing references)
		//IL_19a2: Expected Obj, but got Unknown
		//IL_19a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_19af: Expected Obj, but got Unknown
		//IL_19bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_19c6: Expected Obj, but got Unknown
		//IL_19c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_19d3: Expected Obj, but got Unknown
		//IL_19e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_19ea: Expected Obj, but got Unknown
		//IL_19ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_19f7: Expected Obj, but got Unknown
		//IL_1a04: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a0e: Expected Obj, but got Unknown
		//IL_1a11: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a1b: Expected Obj, but got Unknown
		//IL_1a28: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a32: Expected Obj, but got Unknown
		//IL_1a35: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a3f: Expected Obj, but got Unknown
		//IL_1a4c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a56: Expected Obj, but got Unknown
		//IL_1a59: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a63: Expected Obj, but got Unknown
		//IL_1a70: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a7a: Expected Obj, but got Unknown
		//IL_1a7d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a87: Expected Obj, but got Unknown
		//IL_1a8a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a94: Expected Obj, but got Unknown
		//IL_1aa1: Unknown result type (might be due to invalid IL or missing references)
		//IL_1aab: Expected Obj, but got Unknown
		//IL_1aae: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ab8: Expected Obj, but got Unknown
		//IL_1ac5: Unknown result type (might be due to invalid IL or missing references)
		//IL_1acf: Expected Obj, but got Unknown
		//IL_1ad2: Unknown result type (might be due to invalid IL or missing references)
		//IL_1adc: Expected Obj, but got Unknown
		//IL_1adf: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ae9: Expected Obj, but got Unknown
		//IL_1af6: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b00: Expected Obj, but got Unknown
		//IL_1b03: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b0d: Expected Obj, but got Unknown
		//IL_1b1a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b24: Expected Obj, but got Unknown
		//IL_1b27: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b31: Expected Obj, but got Unknown
		//IL_1b34: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b3e: Expected Obj, but got Unknown
		//IL_1b4b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b55: Expected Obj, but got Unknown
		//IL_1b58: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b62: Expected Obj, but got Unknown
		//IL_1b6f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b79: Expected Obj, but got Unknown
		//IL_1b7c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b86: Expected Obj, but got Unknown
		//IL_1b89: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b93: Expected Obj, but got Unknown
		//IL_1ba0: Unknown result type (might be due to invalid IL or missing references)
		//IL_1baa: Expected Obj, but got Unknown
		//IL_1bad: Unknown result type (might be due to invalid IL or missing references)
		//IL_1bb7: Expected Obj, but got Unknown
		//IL_1bc4: Unknown result type (might be due to invalid IL or missing references)
		//IL_1bce: Expected Obj, but got Unknown
		//IL_1bd1: Unknown result type (might be due to invalid IL or missing references)
		//IL_1bdb: Expected Obj, but got Unknown
		//IL_1be8: Unknown result type (might be due to invalid IL or missing references)
		//IL_1bf2: Expected Obj, but got Unknown
		//IL_1bf5: Unknown result type (might be due to invalid IL or missing references)
		//IL_1bff: Expected Obj, but got Unknown
		//IL_1c0c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c16: Expected Obj, but got Unknown
		//IL_1c19: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c23: Expected Obj, but got Unknown
		//IL_1c30: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c3a: Expected Obj, but got Unknown
		//IL_1c3d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c47: Expected Obj, but got Unknown
		//IL_1c54: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c5e: Expected Obj, but got Unknown
		//IL_1c61: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c6b: Expected Obj, but got Unknown
		//IL_1c6e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c78: Expected Obj, but got Unknown
		//IL_1c7b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c85: Expected Obj, but got Unknown
		//IL_1c92: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c9c: Expected Obj, but got Unknown
		//IL_1c9f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ca9: Expected Obj, but got Unknown
		//IL_1cb6: Unknown result type (might be due to invalid IL or missing references)
		//IL_1cc0: Expected Obj, but got Unknown
		//IL_1cc3: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ccd: Expected Obj, but got Unknown
		//IL_1cda: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ce4: Expected Obj, but got Unknown
		//IL_1ce7: Unknown result type (might be due to invalid IL or missing references)
		//IL_1cf1: Expected Obj, but got Unknown
		//IL_1cfe: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d08: Expected Obj, but got Unknown
		//IL_1d0b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d15: Expected Obj, but got Unknown
		//IL_1d22: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d2c: Expected Obj, but got Unknown
		//IL_1d2f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d39: Expected Obj, but got Unknown
		//IL_1d46: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d50: Expected Obj, but got Unknown
		//IL_1d53: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d5d: Expected Obj, but got Unknown
		//IL_1d6a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d74: Expected Obj, but got Unknown
		//IL_1d77: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d81: Expected Obj, but got Unknown
		//IL_1d8e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d98: Expected Obj, but got Unknown
		//IL_1d9b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1da5: Expected Obj, but got Unknown
		//IL_1da8: Unknown result type (might be due to invalid IL or missing references)
		//IL_1db2: Expected Obj, but got Unknown
		//IL_1db5: Unknown result type (might be due to invalid IL or missing references)
		//IL_1dbf: Expected Obj, but got Unknown
		//IL_1dc2: Unknown result type (might be due to invalid IL or missing references)
		//IL_1dcc: Expected Obj, but got Unknown
		//IL_1dcf: Unknown result type (might be due to invalid IL or missing references)
		//IL_1dd9: Expected Obj, but got Unknown
		//IL_1ddc: Unknown result type (might be due to invalid IL or missing references)
		//IL_1de6: Expected Obj, but got Unknown
		//IL_1de9: Unknown result type (might be due to invalid IL or missing references)
		//IL_1df3: Expected Obj, but got Unknown
		//IL_1df6: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e00: Expected Obj, but got Unknown
		//IL_1e03: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e0d: Expected Obj, but got Unknown
		//IL_1e1a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e24: Expected Obj, but got Unknown
		//IL_1e27: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e31: Expected Obj, but got Unknown
		//IL_1e3e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e48: Expected Obj, but got Unknown
		//IL_1e4b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e55: Expected Obj, but got Unknown
		//IL_1e58: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e62: Expected Obj, but got Unknown
		//IL_1e6f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e79: Expected Obj, but got Unknown
		//IL_1e7c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e86: Expected Obj, but got Unknown
		//IL_1e93: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e9d: Expected Obj, but got Unknown
		//IL_1ea0: Unknown result type (might be due to invalid IL or missing references)
		//IL_1eaa: Expected Obj, but got Unknown
		//IL_1ead: Unknown result type (might be due to invalid IL or missing references)
		//IL_1eb7: Expected Obj, but got Unknown
		//IL_1eba: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ec4: Expected Obj, but got Unknown
		//IL_1ec7: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ed1: Expected Obj, but got Unknown
		//IL_1ed4: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ede: Expected Obj, but got Unknown
		//IL_1eeb: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ef5: Expected Obj, but got Unknown
		//IL_1ef8: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f02: Expected Obj, but got Unknown
		//IL_1f0f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f19: Expected Obj, but got Unknown
		//IL_1f1c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f26: Expected Obj, but got Unknown
		//IL_1f29: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f33: Expected Obj, but got Unknown
		//IL_1f36: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f40: Expected Obj, but got Unknown
		//IL_1f43: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f4d: Expected Obj, but got Unknown
		//IL_1f50: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f5a: Expected Obj, but got Unknown
		//IL_1f5d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f67: Expected Obj, but got Unknown
		//IL_1f6a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f74: Expected Obj, but got Unknown
		//IL_1f77: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f81: Expected Obj, but got Unknown
		//IL_1f84: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f8e: Expected Obj, but got Unknown
		//IL_1f91: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f9b: Expected Obj, but got Unknown
		//IL_1f9e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1fa8: Expected Obj, but got Unknown
		//IL_1fb5: Unknown result type (might be due to invalid IL or missing references)
		//IL_1fbf: Expected Obj, but got Unknown
		//IL_1fc2: Unknown result type (might be due to invalid IL or missing references)
		//IL_1fcc: Expected Obj, but got Unknown
		//IL_1fd9: Unknown result type (might be due to invalid IL or missing references)
		//IL_1fe3: Expected Obj, but got Unknown
		//IL_1fe6: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ff0: Expected Obj, but got Unknown
		//IL_1ffd: Unknown result type (might be due to invalid IL or missing references)
		//IL_2007: Expected Obj, but got Unknown
		//IL_200a: Unknown result type (might be due to invalid IL or missing references)
		//IL_2014: Expected Obj, but got Unknown
		//IL_2021: Unknown result type (might be due to invalid IL or missing references)
		//IL_202b: Expected Obj, but got Unknown
		//IL_202e: Unknown result type (might be due to invalid IL or missing references)
		//IL_2038: Expected Obj, but got Unknown
		//IL_2045: Unknown result type (might be due to invalid IL or missing references)
		//IL_204f: Expected Obj, but got Unknown
		//IL_2052: Unknown result type (might be due to invalid IL or missing references)
		//IL_205c: Expected Obj, but got Unknown
		//IL_2069: Unknown result type (might be due to invalid IL or missing references)
		//IL_2073: Expected Obj, but got Unknown
		//IL_2076: Unknown result type (might be due to invalid IL or missing references)
		//IL_2080: Expected Obj, but got Unknown
		//IL_208d: Unknown result type (might be due to invalid IL or missing references)
		//IL_2097: Expected Obj, but got Unknown
		//IL_209a: Unknown result type (might be due to invalid IL or missing references)
		//IL_20a4: Expected Obj, but got Unknown
		//IL_20b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_20bb: Expected Obj, but got Unknown
		//IL_20be: Unknown result type (might be due to invalid IL or missing references)
		//IL_20c8: Expected Obj, but got Unknown
		//IL_20cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_20d5: Expected Obj, but got Unknown
		//IL_20d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_20e2: Expected Obj, but got Unknown
		//IL_20e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_20ef: Expected Obj, but got Unknown
		//IL_20f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_20fc: Expected Obj, but got Unknown
		//IL_20ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_2109: Expected Obj, but got Unknown
		//IL_210c: Unknown result type (might be due to invalid IL or missing references)
		//IL_2116: Expected Obj, but got Unknown
		//IL_2119: Unknown result type (might be due to invalid IL or missing references)
		//IL_2123: Expected Obj, but got Unknown
		//IL_2126: Unknown result type (might be due to invalid IL or missing references)
		//IL_2130: Expected Obj, but got Unknown
		//IL_2133: Unknown result type (might be due to invalid IL or missing references)
		//IL_213d: Expected Obj, but got Unknown
		//IL_214a: Unknown result type (might be due to invalid IL or missing references)
		//IL_2154: Expected Obj, but got Unknown
		//IL_2157: Unknown result type (might be due to invalid IL or missing references)
		//IL_2161: Expected Obj, but got Unknown
		//IL_216e: Unknown result type (might be due to invalid IL or missing references)
		//IL_2178: Expected Obj, but got Unknown
		//IL_217b: Unknown result type (might be due to invalid IL or missing references)
		//IL_2185: Expected Obj, but got Unknown
		//IL_2188: Unknown result type (might be due to invalid IL or missing references)
		//IL_2192: Expected Obj, but got Unknown
		//IL_219f: Unknown result type (might be due to invalid IL or missing references)
		//IL_21a9: Expected Obj, but got Unknown
		//IL_21ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_21b6: Expected Obj, but got Unknown
		//IL_21c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_21cd: Expected Obj, but got Unknown
		//IL_21d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_21da: Expected Obj, but got Unknown
		//IL_21e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_21f1: Expected Obj, but got Unknown
		//IL_21f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_21fe: Expected Obj, but got Unknown
		//IL_2201: Unknown result type (might be due to invalid IL or missing references)
		//IL_220b: Expected Obj, but got Unknown
		//IL_220e: Unknown result type (might be due to invalid IL or missing references)
		//IL_2218: Expected Obj, but got Unknown
		//IL_221b: Unknown result type (might be due to invalid IL or missing references)
		//IL_2225: Expected Obj, but got Unknown
		//IL_2232: Unknown result type (might be due to invalid IL or missing references)
		//IL_223c: Expected Obj, but got Unknown
		//IL_2249: Unknown result type (might be due to invalid IL or missing references)
		//IL_2253: Expected Obj, but got Unknown
		//IL_2260: Unknown result type (might be due to invalid IL or missing references)
		//IL_226a: Expected Obj, but got Unknown
		//IL_226d: Unknown result type (might be due to invalid IL or missing references)
		//IL_2277: Expected Obj, but got Unknown
		//IL_2284: Unknown result type (might be due to invalid IL or missing references)
		//IL_228e: Expected Obj, but got Unknown
		//IL_229b: Unknown result type (might be due to invalid IL or missing references)
		//IL_22a5: Expected Obj, but got Unknown
		//IL_22b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_22bc: Expected Obj, but got Unknown
		//IL_22bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_22c9: Expected Obj, but got Unknown
		//IL_22d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_22e0: Expected Obj, but got Unknown
		//IL_22ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_22f7: Expected Obj, but got Unknown
		//IL_2304: Unknown result type (might be due to invalid IL or missing references)
		//IL_230e: Expected Obj, but got Unknown
		//IL_2311: Unknown result type (might be due to invalid IL or missing references)
		//IL_231b: Expected Obj, but got Unknown
		//IL_231e: Unknown result type (might be due to invalid IL or missing references)
		//IL_2328: Expected Obj, but got Unknown
		//IL_232b: Unknown result type (might be due to invalid IL or missing references)
		//IL_2335: Expected Obj, but got Unknown
		//IL_2338: Unknown result type (might be due to invalid IL or missing references)
		//IL_2342: Expected Obj, but got Unknown
		//IL_2345: Unknown result type (might be due to invalid IL or missing references)
		//IL_234f: Expected Obj, but got Unknown
		//IL_2352: Unknown result type (might be due to invalid IL or missing references)
		//IL_235c: Expected Obj, but got Unknown
		//IL_235f: Unknown result type (might be due to invalid IL or missing references)
		//IL_2369: Expected Obj, but got Unknown
		//IL_2376: Unknown result type (might be due to invalid IL or missing references)
		//IL_2380: Expected Obj, but got Unknown
		//IL_238d: Unknown result type (might be due to invalid IL or missing references)
		//IL_2397: Expected Obj, but got Unknown
		//IL_23a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_23ae: Expected Obj, but got Unknown
		//IL_23b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_23bb: Expected Obj, but got Unknown
		//IL_23be: Unknown result type (might be due to invalid IL or missing references)
		//IL_23c8: Expected Obj, but got Unknown
		//IL_23d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_23df: Expected Obj, but got Unknown
		//IL_23ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_23f6: Expected Obj, but got Unknown
		//IL_2403: Unknown result type (might be due to invalid IL or missing references)
		//IL_240d: Expected Obj, but got Unknown
		//IL_2410: Unknown result type (might be due to invalid IL or missing references)
		//IL_241a: Expected Obj, but got Unknown
		//IL_2427: Unknown result type (might be due to invalid IL or missing references)
		//IL_2431: Expected Obj, but got Unknown
		//IL_243e: Unknown result type (might be due to invalid IL or missing references)
		//IL_2448: Expected Obj, but got Unknown
		//IL_2455: Unknown result type (might be due to invalid IL or missing references)
		//IL_245f: Expected Obj, but got Unknown
		//IL_2462: Unknown result type (might be due to invalid IL or missing references)
		//IL_246c: Expected Obj, but got Unknown
		//IL_2479: Unknown result type (might be due to invalid IL or missing references)
		//IL_2483: Expected Obj, but got Unknown
		//IL_2490: Unknown result type (might be due to invalid IL or missing references)
		//IL_249a: Expected Obj, but got Unknown
		//IL_24a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_24b1: Expected Obj, but got Unknown
		//IL_24b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_24be: Expected Obj, but got Unknown
		//IL_24cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_24d5: Expected Obj, but got Unknown
		//IL_24e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_24ec: Expected Obj, but got Unknown
		//IL_24f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_2503: Expected Obj, but got Unknown
		//IL_2506: Unknown result type (might be due to invalid IL or missing references)
		//IL_2510: Expected Obj, but got Unknown
		//IL_251d: Unknown result type (might be due to invalid IL or missing references)
		//IL_2527: Expected Obj, but got Unknown
		//IL_2534: Unknown result type (might be due to invalid IL or missing references)
		//IL_253e: Expected Obj, but got Unknown
		//IL_254b: Unknown result type (might be due to invalid IL or missing references)
		//IL_2555: Expected Obj, but got Unknown
		//IL_2558: Unknown result type (might be due to invalid IL or missing references)
		//IL_2562: Expected Obj, but got Unknown
		//IL_256f: Unknown result type (might be due to invalid IL or missing references)
		//IL_2579: Expected Obj, but got Unknown
		//IL_2586: Unknown result type (might be due to invalid IL or missing references)
		//IL_2590: Expected Obj, but got Unknown
		//IL_259d: Unknown result type (might be due to invalid IL or missing references)
		//IL_25a7: Expected Obj, but got Unknown
		//IL_25aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_25b4: Expected Obj, but got Unknown
		//IL_25c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_25cb: Expected Obj, but got Unknown
		//IL_25d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_25e2: Expected Obj, but got Unknown
		//IL_25ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_25f9: Expected Obj, but got Unknown
		//IL_25fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_2606: Expected Obj, but got Unknown
		//IL_2613: Unknown result type (might be due to invalid IL or missing references)
		//IL_261d: Expected Obj, but got Unknown
		//IL_262a: Unknown result type (might be due to invalid IL or missing references)
		//IL_2634: Expected Obj, but got Unknown
		//IL_2641: Unknown result type (might be due to invalid IL or missing references)
		//IL_264b: Expected Obj, but got Unknown
		//IL_264e: Unknown result type (might be due to invalid IL or missing references)
		//IL_2658: Expected Obj, but got Unknown
		//IL_2665: Unknown result type (might be due to invalid IL or missing references)
		//IL_266f: Expected Obj, but got Unknown
		//IL_267c: Unknown result type (might be due to invalid IL or missing references)
		//IL_2686: Expected Obj, but got Unknown
		//IL_2693: Unknown result type (might be due to invalid IL or missing references)
		//IL_269d: Expected Obj, but got Unknown
		//IL_26a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_26aa: Expected Obj, but got Unknown
		//IL_26b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_26c1: Expected Obj, but got Unknown
		//IL_26ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_26d8: Expected Obj, but got Unknown
		//IL_26e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_26ef: Expected Obj, but got Unknown
		//IL_26f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_26fc: Expected Obj, but got Unknown
		//IL_26ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_2709: Expected Obj, but got Unknown
		//IL_270c: Unknown result type (might be due to invalid IL or missing references)
		//IL_2716: Expected Obj, but got Unknown
		//IL_2719: Unknown result type (might be due to invalid IL or missing references)
		//IL_2723: Expected Obj, but got Unknown
		//IL_2726: Unknown result type (might be due to invalid IL or missing references)
		//IL_2730: Expected Obj, but got Unknown
		//IL_273d: Unknown result type (might be due to invalid IL or missing references)
		//IL_2747: Expected Obj, but got Unknown
		//IL_2754: Unknown result type (might be due to invalid IL or missing references)
		//IL_275e: Expected Obj, but got Unknown
		//IL_276b: Unknown result type (might be due to invalid IL or missing references)
		//IL_2775: Expected Obj, but got Unknown
		//IL_2778: Unknown result type (might be due to invalid IL or missing references)
		//IL_2782: Expected Obj, but got Unknown
		//IL_2785: Unknown result type (might be due to invalid IL or missing references)
		//IL_278f: Expected Obj, but got Unknown
		//IL_2792: Unknown result type (might be due to invalid IL or missing references)
		//IL_279c: Expected Obj, but got Unknown
		//IL_279f: Unknown result type (might be due to invalid IL or missing references)
		//IL_27a9: Expected Obj, but got Unknown
		//IL_27ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_27b6: Expected Obj, but got Unknown
		//IL_27c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_27cd: Expected Obj, but got Unknown
		//IL_27da: Unknown result type (might be due to invalid IL or missing references)
		//IL_27e4: Expected Obj, but got Unknown
		//IL_27f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_27fb: Expected Obj, but got Unknown
		//IL_27fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_2808: Expected Obj, but got Unknown
		//IL_280b: Unknown result type (might be due to invalid IL or missing references)
		//IL_2815: Expected Obj, but got Unknown
		//IL_2822: Unknown result type (might be due to invalid IL or missing references)
		//IL_282c: Expected Obj, but got Unknown
		//IL_2839: Unknown result type (might be due to invalid IL or missing references)
		//IL_2843: Expected Obj, but got Unknown
		//IL_2850: Unknown result type (might be due to invalid IL or missing references)
		//IL_285a: Expected Obj, but got Unknown
		//IL_285d: Unknown result type (might be due to invalid IL or missing references)
		//IL_2867: Expected Obj, but got Unknown
		//IL_2874: Unknown result type (might be due to invalid IL or missing references)
		//IL_287e: Expected Obj, but got Unknown
		//IL_288b: Unknown result type (might be due to invalid IL or missing references)
		//IL_2895: Expected Obj, but got Unknown
		//IL_28a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_28ac: Expected Obj, but got Unknown
		//IL_28af: Unknown result type (might be due to invalid IL or missing references)
		//IL_28b9: Expected Obj, but got Unknown
		//IL_28c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_28d0: Expected Obj, but got Unknown
		//IL_28dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_28e7: Expected Obj, but got Unknown
		//IL_28f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_28fe: Expected Obj, but got Unknown
		//IL_2901: Unknown result type (might be due to invalid IL or missing references)
		//IL_290b: Expected Obj, but got Unknown
		//IL_2918: Unknown result type (might be due to invalid IL or missing references)
		//IL_2922: Expected Obj, but got Unknown
		//IL_292f: Unknown result type (might be due to invalid IL or missing references)
		//IL_2939: Expected Obj, but got Unknown
		//IL_2946: Unknown result type (might be due to invalid IL or missing references)
		//IL_2950: Expected Obj, but got Unknown
		//IL_2953: Unknown result type (might be due to invalid IL or missing references)
		//IL_295d: Expected Obj, but got Unknown
		//IL_296a: Unknown result type (might be due to invalid IL or missing references)
		//IL_2974: Expected Obj, but got Unknown
		//IL_2981: Unknown result type (might be due to invalid IL or missing references)
		//IL_298b: Expected Obj, but got Unknown
		//IL_2998: Unknown result type (might be due to invalid IL or missing references)
		//IL_29a2: Expected Obj, but got Unknown
		//IL_29a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_29af: Expected Obj, but got Unknown
		//IL_29bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_29c6: Expected Obj, but got Unknown
		//IL_29d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_29dd: Expected Obj, but got Unknown
		//IL_29ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_29f4: Expected Obj, but got Unknown
		//IL_29f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_2a01: Expected Obj, but got Unknown
		//IL_2a0e: Unknown result type (might be due to invalid IL or missing references)
		//IL_2a18: Expected Obj, but got Unknown
		//IL_2a25: Unknown result type (might be due to invalid IL or missing references)
		//IL_2a2f: Expected Obj, but got Unknown
		//IL_2a3c: Unknown result type (might be due to invalid IL or missing references)
		//IL_2a46: Expected Obj, but got Unknown
		//IL_2a49: Unknown result type (might be due to invalid IL or missing references)
		//IL_2a53: Expected Obj, but got Unknown
		//IL_2a60: Unknown result type (might be due to invalid IL or missing references)
		//IL_2a6a: Expected Obj, but got Unknown
		//IL_2a77: Unknown result type (might be due to invalid IL or missing references)
		//IL_2a81: Expected Obj, but got Unknown
		//IL_2a8e: Unknown result type (might be due to invalid IL or missing references)
		//IL_2a98: Expected Obj, but got Unknown
		//IL_2a9b: Unknown result type (might be due to invalid IL or missing references)
		//IL_2aa5: Expected Obj, but got Unknown
		//IL_2ab2: Unknown result type (might be due to invalid IL or missing references)
		//IL_2abc: Expected Obj, but got Unknown
		//IL_2ac9: Unknown result type (might be due to invalid IL or missing references)
		//IL_2ad3: Expected Obj, but got Unknown
		//IL_2ae0: Unknown result type (might be due to invalid IL or missing references)
		//IL_2aea: Expected Obj, but got Unknown
		//IL_2aed: Unknown result type (might be due to invalid IL or missing references)
		//IL_2af7: Expected Obj, but got Unknown
		//IL_2afa: Unknown result type (might be due to invalid IL or missing references)
		//IL_2b04: Expected Obj, but got Unknown
		//IL_2b07: Unknown result type (might be due to invalid IL or missing references)
		//IL_2b11: Expected Obj, but got Unknown
		//IL_2b14: Unknown result type (might be due to invalid IL or missing references)
		//IL_2b1e: Expected Obj, but got Unknown
		//IL_2b21: Unknown result type (might be due to invalid IL or missing references)
		//IL_2b2b: Expected Obj, but got Unknown
		//IL_2b2e: Unknown result type (might be due to invalid IL or missing references)
		//IL_2b38: Expected Obj, but got Unknown
		//IL_2b3b: Unknown result type (might be due to invalid IL or missing references)
		//IL_2b45: Expected Obj, but got Unknown
		//IL_2b52: Unknown result type (might be due to invalid IL or missing references)
		//IL_2b5c: Expected Obj, but got Unknown
		switch (connectionId)
		{
		case 1:
			userControl = (Page_LED_Device)target;
			break;
		case 3:
			main = (Grid)target;
			((UIElement)main).MouseLeftButtonDown += main_MouseLeftButtonDown;
			((UIElement)main).MouseMove += main_MouseMove;
			((UIElement)main).PreviewMouseLeftButtonUp += main_PreviewMouseLeftButtonUp;
			((FrameworkElement)main).Loaded += main_Loaded;
			break;
		case 4:
			image_Copy = (Image)target;
			break;
		case 5:
			grid_LED_Mode = (Grid)target;
			break;
		case 6:
			image = (Image)target;
			break;
		case 7:
			T_LedMode = (TextBlock)target;
			break;
		case 8:
			PathLedModeLeftTop = (Path)target;
			break;
		case 9:
			PathLedModeMidTop = (Path)target;
			break;
		case 10:
			PathLedModeRightTop = (Path)target;
			break;
		case 11:
			SV_LED_Mode = (ScrollViewer)target;
			break;
		case 12:
			SP_LED_Mode = (StackPanel)target;
			break;
		case 13:
			SP_RB_Keyboard_PerKey = (StackPanel)target;
			break;
		case 14:
			RB_LEDMode_Perkey_static = (RadioButton)target;
			((ButtonBase)RB_LEDMode_Perkey_static).Click += RB_LEDMode_Perkey_static_Click;
			((ToggleButton)RB_LEDMode_Perkey_static).Checked += RB_LEDMode_Perkey_static_Checked;
			((ToggleButton)RB_LEDMode_Perkey_static).Unchecked += RB_LEDMode_Perkey_static_Unchecked;
			break;
		case 15:
			RB_LEDMode_Perkey_Effect = (RadioButton)target;
			((ButtonBase)RB_LEDMode_Perkey_Effect).Click += RB_LEDMode_Perkey_Effect_Click;
			break;
		case 16:
			SP_RB_X170_Device = (StackPanel)target;
			break;
		case 17:
			RB_LEDMode_LightBarX170 = (RadioButton)target;
			((ButtonBase)RB_LEDMode_LightBarX170).Click += RB_LEDMode_LightBarX170_Click;
			((ToggleButton)RB_LEDMode_LightBarX170).Unchecked += RB_LEDMode_LightBarX170_Unchecked;
			break;
		case 18:
			SP_RB_Keyboard_RGB = (StackPanel)target;
			break;
		case 19:
			RB_LEDMode_KB_ALL = (RadioButton)target;
			((ButtonBase)RB_LEDMode_KB_ALL).Click += RB_LEDMode_KB_ALL_Click;
			break;
		case 20:
			RB_LEDMode_KB_Partial = (RadioButton)target;
			((ButtonBase)RB_LEDMode_KB_Partial).Click += RB_LEDMode_KB_Partial_Click;
			break;
		case 21:
			RB_LEDMode_KB_Effect = (RadioButton)target;
			((ButtonBase)RB_LEDMode_KB_Effect).Click += RB_LEDMode_KB_Effect_Click;
			break;
		case 22:
			SP_RB_Keyboard_White = (StackPanel)target;
			break;
		case 23:
			RB_LEDMode_White = (RadioButton)target;
			break;
		case 24:
			SP_RB_Around_Device = (StackPanel)target;
			break;
		case 25:
			RB_LEDMode_LOGO = (RadioButton)target;
			((ButtonBase)RB_LEDMode_LOGO).Click += RB_LEDMode_LOGO_Click;
			((ToggleButton)RB_LEDMode_LOGO).Unchecked += RB_LEDMode_LOGO_Unchecked;
			break;
		case 26:
			RB_LEDMode_LightBar = (RadioButton)target;
			((ButtonBase)RB_LEDMode_LightBar).Click += RB_LEDMode_LightBar_Click;
			((ToggleButton)RB_LEDMode_LightBar).Unchecked += RB_LEDMode_LightBar_Unchecked;
			break;
		case 27:
			PathLedModeLeftBottom = (Path)target;
			break;
		case 28:
			PathLedModeMidBottom = (Path)target;
			break;
		case 29:
			PathLedModeRightBottom = (Path)target;
			break;
		case 30:
			ModeRectTop = (StackPanel)target;
			break;
		case 31:
			PathLedEffectLeftTop = (Path)target;
			break;
		case 32:
			PathLedEffectMidTop = (Path)target;
			break;
		case 33:
			PathLedEffectRightTop = (Path)target;
			break;
		case 34:
			ModeRect = (Rectangle)target;
			break;
		case 35:
			ModeRectBottom = (StackPanel)target;
			break;
		case 36:
			PathLedEffectLeftBottom = (Path)target;
			break;
		case 37:
			PathLedEffectMidBottom = (Path)target;
			break;
		case 38:
			PathLedEffectRightBottom = (Path)target;
			break;
		case 39:
			grid_KB_ALL = (Grid)target;
			break;
		case 40:
			grid_KB_Partial = (Grid)target;
			break;
		case 41:
			RB_KB_Partial_left = (RadioButton)target;
			((ButtonBase)RB_KB_Partial_left).Click += RB_KB_Partial_left_Click;
			((UIElement)RB_KB_Partial_left).MouseLeave += RB_KB_Partial_MouseLeave;
			((UIElement)RB_KB_Partial_left).MouseEnter += RB_KB_Partial_MouseEnter;
			break;
		case 42:
			RB_KB_Partial_Mid = (RadioButton)target;
			((ButtonBase)RB_KB_Partial_Mid).Click += RB_KB_Partial_Mid_Click;
			((UIElement)RB_KB_Partial_Mid).MouseLeave += RB_KB_Partial_MouseLeave;
			((UIElement)RB_KB_Partial_Mid).MouseEnter += RB_KB_Partial_MouseEnter;
			break;
		case 43:
			RB_KB_Partial_right = (RadioButton)target;
			((ButtonBase)RB_KB_Partial_right).Click += RB_KB_Partial_right_Click;
			((UIElement)RB_KB_Partial_right).MouseLeave += RB_KB_Partial_MouseLeave;
			((UIElement)RB_KB_Partial_right).MouseEnter += RB_KB_Partial_MouseEnter;
			break;
		case 44:
			canvas_KB_layout = (Canvas)target;
			break;
		case 45:
			canvas_kb = (Canvas)target;
			break;
		case 46:
			checkBox_key_21 = (CheckBox)target;
			break;
		case 47:
			checkBox_key_22 = (CheckBox)target;
			break;
		case 48:
			checkBox_key_23 = (CheckBox)target;
			break;
		case 49:
			checkBox_key_24 = (CheckBox)target;
			break;
		case 50:
			checkBox_key_25 = (CheckBox)target;
			break;
		case 51:
			checkBox_key_26 = (CheckBox)target;
			break;
		case 52:
			checkBox_key_27 = (CheckBox)target;
			break;
		case 53:
			checkBox_key_28 = (CheckBox)target;
			break;
		case 54:
			checkBox_key_29 = (CheckBox)target;
			break;
		case 55:
			checkBox_key_2a = (CheckBox)target;
			break;
		case 56:
			checkBox_key_2b = (CheckBox)target;
			break;
		case 57:
			checkBox_key_2d = (CheckBox)target;
			break;
		case 58:
			checkBox_key_30 = (CheckBox)target;
			break;
		case 59:
			checkBox_key_31 = (CheckBox)target;
			break;
		case 60:
			checkBox_key_32 = (CheckBox)target;
			break;
		case 61:
			checkBox_key_33 = (CheckBox)target;
			break;
		case 62:
			checkBox_key_42 = (CheckBox)target;
			break;
		case 63:
			checkBox_key_43 = (CheckBox)target;
			break;
		case 64:
			checkBox_key_44 = (CheckBox)target;
			break;
		case 65:
			checkBox_key_45 = (CheckBox)target;
			break;
		case 66:
			checkBox_key_46 = (CheckBox)target;
			break;
		case 67:
			checkBox_key_47 = (CheckBox)target;
			break;
		case 68:
			checkBox_key_48 = (CheckBox)target;
			break;
		case 69:
			checkBox_key_49 = (CheckBox)target;
			break;
		case 70:
			checkBox_key_4a = (CheckBox)target;
			break;
		case 71:
			checkBox_key_4b = (CheckBox)target;
			break;
		case 72:
			checkBox_key_4c = (CheckBox)target;
			break;
		case 73:
			checkBox_key_50 = (CheckBox)target;
			break;
		case 74:
			checkBox_key_51 = (CheckBox)target;
			break;
		case 75:
			checkBox_key_52 = (CheckBox)target;
			break;
		case 76:
			checkBox_key_62 = (CheckBox)target;
			break;
		case 77:
			checkBox_key_63 = (CheckBox)target;
			break;
		case 78:
			checkBox_key_64 = (CheckBox)target;
			break;
		case 79:
			checkBox_key_65 = (CheckBox)target;
			break;
		case 80:
			checkBox_key_66 = (CheckBox)target;
			break;
		case 81:
			checkBox_key_67 = (CheckBox)target;
			break;
		case 82:
			checkBox_key_68 = (CheckBox)target;
			break;
		case 83:
			checkBox_key_69 = (CheckBox)target;
			break;
		case 84:
			checkBox_key_6a = (CheckBox)target;
			break;
		case 85:
			checkBox_key_6b = (CheckBox)target;
			break;
		case 86:
			checkBox_key_6c = (CheckBox)target;
			break;
		case 87:
			checkBox_key_70 = (CheckBox)target;
			break;
		case 88:
			checkBox_key_71 = (CheckBox)target;
			break;
		case 89:
			checkBox_key_72 = (CheckBox)target;
			break;
		case 90:
			checkBox_key_83 = (CheckBox)target;
			break;
		case 91:
			checkBox_key_84 = (CheckBox)target;
			break;
		case 92:
			checkBox_key_85 = (CheckBox)target;
			break;
		case 93:
			checkBox_key_86 = (CheckBox)target;
			break;
		case 94:
			checkBox_key_87 = (CheckBox)target;
			break;
		case 95:
			checkBox_key_88 = (CheckBox)target;
			break;
		case 96:
			checkBox_key_89 = (CheckBox)target;
			break;
		case 97:
			checkBox_key_8a = (CheckBox)target;
			break;
		case 98:
			checkBox_key_8b = (CheckBox)target;
			break;
		case 99:
			checkBox_key_8c = (CheckBox)target;
			break;
		case 100:
			checkBox_key_8f = (CheckBox)target;
			break;
		case 101:
			checkBox_key_90 = (CheckBox)target;
			break;
		case 102:
			checkBox_key_91 = (CheckBox)target;
			break;
		case 103:
			checkBox_key_92 = (CheckBox)target;
			break;
		case 104:
			checkBox_key_a2 = (CheckBox)target;
			break;
		case 105:
			checkBox_key_a3 = (CheckBox)target;
			break;
		case 106:
			checkBox_key_a4 = (CheckBox)target;
			break;
		case 107:
			checkBox_key_ae = (CheckBox)target;
			break;
		case 108:
			checkBox_key_af = (CheckBox)target;
			break;
		case 109:
			checkBox_key_b0 = (CheckBox)target;
			break;
		case 110:
			checkBox_key_b1 = (CheckBox)target;
			break;
		case 111:
			checkBox_key_b2 = (CheckBox)target;
			break;
		case 112:
			checkBox_key_6061 = (CheckBox)target;
			break;
		case 113:
			checkBox_key_4041 = (CheckBox)target;
			break;
		case 114:
			checkBox_key_20 = (CheckBox)target;
			break;
		case 115:
			checkBox_key_8082 = (CheckBox)target;
			break;
		case 116:
			checkBox_key_a0a1 = (CheckBox)target;
			break;
		case 117:
			checkBox_key_5373 = (CheckBox)target;
			break;
		case 118:
			checkBox_key_93b3 = (CheckBox)target;
			break;
		case 119:
			checkBox_key_0 = (CheckBox)target;
			break;
		case 120:
			checkBox_key_1 = (CheckBox)target;
			break;
		case 121:
			checkBox_key_2 = (CheckBox)target;
			break;
		case 122:
			checkBox_key_3 = (CheckBox)target;
			break;
		case 123:
			checkBox_key_4 = (CheckBox)target;
			break;
		case 124:
			checkBox_key_5 = (CheckBox)target;
			break;
		case 125:
			checkBox_key_6 = (CheckBox)target;
			break;
		case 126:
			checkBox_key_7 = (CheckBox)target;
			break;
		case 127:
			checkBox_key_8 = (CheckBox)target;
			break;
		case 128:
			checkBox_key_9 = (CheckBox)target;
			break;
		case 129:
			checkBox_key_a = (CheckBox)target;
			break;
		case 130:
			checkBox_key_b = (CheckBox)target;
			break;
		case 131:
			checkBox_key_c = (CheckBox)target;
			break;
		case 132:
			checkBox_key_d = (CheckBox)target;
			break;
		case 133:
			checkBox_key_e = (CheckBox)target;
			break;
		case 134:
			checkBox_key_f = (CheckBox)target;
			break;
		case 135:
			checkBox_key_10 = (CheckBox)target;
			break;
		case 136:
			checkBox_key_11 = (CheckBox)target;
			break;
		case 137:
			checkBox_key_12 = (CheckBox)target;
			break;
		case 138:
			checkBox_key_13 = (CheckBox)target;
			break;
		case 139:
			checkBox_key_a5a9 = (CheckBox)target;
			break;
		case 140:
			checkBox_key_aa = (CheckBox)target;
			break;
		case 141:
			checkBox_key_ab = (CheckBox)target;
			break;
		case 142:
			checkBox_key_acad = (CheckBox)target;
			break;
		case 143:
			checkBox_key_a5 = (CheckBox)target;
			break;
		case 144:
			checkBox_key_a6a8 = (CheckBox)target;
			break;
		case 145:
			checkBox_key_a9 = (CheckBox)target;
			break;
		case 146:
			checkBox_key_aa1 = (CheckBox)target;
			break;
		case 147:
			checkBox_key_ab1 = (CheckBox)target;
			break;
		case 148:
			checkBox_key_ac = (CheckBox)target;
			break;
		case 149:
			checkBox_key_ad = (CheckBox)target;
			break;
		case 150:
			checkBox_key_8d8e = (CheckBox)target;
			break;
		case 151:
			checkBox_key_8d_JP = (CheckBox)target;
			break;
		case 152:
			checkBox_key_8e = (CheckBox)target;
			break;
		case 153:
			checkBox_key_6d6f = (CheckBox)target;
			break;
		case 154:
			checkBox_key_6f = (CheckBox)target;
			break;
		case 155:
			checkBox_key_4d = (CheckBox)target;
			break;
		case 156:
			checkBox_key_4e4f = (CheckBox)target;
			break;
		case 157:
			checkBox_key_6e = (CheckBox)target;
			break;
		case 158:
			checkBox_key_2e2f = (CheckBox)target;
			break;
		case 159:
			checkBox_key_2e = (CheckBox)target;
			break;
		case 160:
			checkBox_key_2f = (CheckBox)target;
			break;
		case 161:
			checkBox_key_82 = (CheckBox)target;
			break;
		case 162:
			checkBox_key_80 = (CheckBox)target;
			break;
		case 163:
			checkBox_key_8a_BR = (CheckBox)target;
			break;
		case 164:
			checkBox_key_8b_BR = (CheckBox)target;
			break;
		case 165:
			checkBox_key_8c_BR = (CheckBox)target;
			break;
		case 166:
			checkBox_key_8e_BR = (CheckBox)target;
			break;
		case 167:
			checkBox_key_8d_BR = (CheckBox)target;
			break;
		case 168:
			checkBox_key_53 = (CheckBox)target;
			break;
		case 169:
			checkBox_key_73 = (CheckBox)target;
			break;
		case 170:
			checkBox_key_10_JP3C = (CheckBox)target;
			break;
		case 171:
			checkBox_key_11_JP3C = (CheckBox)target;
			break;
		case 172:
			checkBox_key_12_JP3C = (CheckBox)target;
			break;
		case 173:
			checkBox_key_30_JP3C = (CheckBox)target;
			break;
		case 174:
			checkBox_key_31_JP3C = (CheckBox)target;
			break;
		case 175:
			checkBox_key_32_JP3C = (CheckBox)target;
			break;
		case 176:
			checkBox_key_b1_JP3C = (CheckBox)target;
			break;
		case 177:
			checkBox_key_b2_JP3C = (CheckBox)target;
			break;
		case 178:
			checkBox_key_b3_JP3C = (CheckBox)target;
			break;
		case 179:
			checkBox_key_8f_JP3C = (CheckBox)target;
			break;
		case 180:
			checkBox_key_ae_JP3C = (CheckBox)target;
			break;
		case 181:
			checkBox_key_af_JP3C = (CheckBox)target;
			break;
		case 182:
			checkBox_key_b0_JP3C = (CheckBox)target;
			break;
		case 183:
			checkBox_key_8d8e_JP3C = (CheckBox)target;
			break;
		case 184:
			checkBox_key_8f_14 = (CheckBox)target;
			break;
		case 185:
			checkBox_key_ae_14 = (CheckBox)target;
			break;
		case 186:
			checkBox_key_af_14 = (CheckBox)target;
			break;
		case 187:
			checkBox_key_b0_14 = (CheckBox)target;
			break;
		case 188:
			checkBox_key_acad_14 = (CheckBox)target;
			break;
		case 189:
			checkBox_key_12_14 = (CheckBox)target;
			break;
		case 190:
			checkBox_key_13_14 = (CheckBox)target;
			break;
		case 191:
			checkBox_key_8d8e_14 = (CheckBox)target;
			break;
		case 192:
			checkBox_key_d_14 = (CheckBox)target;
			break;
		case 193:
			checkBox_key_e_14 = (CheckBox)target;
			break;
		case 194:
			checkBox_key_f_14 = (CheckBox)target;
			break;
		case 195:
			checkBox_key_12_1_14 = (CheckBox)target;
			break;
		case 196:
			grid_perkey_static = (Grid)target;
			break;
		case 197:
			BTN_Restore_PerKey_static = (Button)target;
			((ButtonBase)BTN_Restore_PerKey_static).Click += BTN_Restore_PerKey_static_Click;
			break;
		case 198:
			Canvas_KB_Effect = (Canvas)target;
			break;
		case 199:
			rectangle1 = (Rectangle)target;
			break;
		case 200:
			canvas_KBEffect_text = (Canvas)target;
			break;
		case 201:
			Image_Page_LEDdevice_Per_Key_Effect_bg_per_key_effect_line_png4 = (Image)target;
			break;
		case 202:
			T_KB_Effect_mode = (TextBlock)target;
			break;
		case 203:
			RB_KB_Effect_wave = (RadioButton)target;
			((ButtonBase)RB_KB_Effect_wave).Click += RB_KB_Effect_wave_Click;
			break;
		case 204:
			RB_KB_Effect_Breath = (RadioButton)target;
			((ButtonBase)RB_KB_Effect_Breath).Click += RB_KB_Effect_Breath_Click;
			break;
		case 205:
			RB_KB_Effect_cycle = (RadioButton)target;
			((ButtonBase)RB_KB_Effect_cycle).Click += RB_KB_Effect_cycle_Click;
			break;
		case 206:
			RB_KB_Effect_random = (RadioButton)target;
			((ButtonBase)RB_KB_Effect_random).Click += RB_KB_Effect_random_Click;
			break;
		case 207:
			RB_KB_Effect_Flash = (RadioButton)target;
			((ButtonBase)RB_KB_Effect_Flash).Click += RB_KB_Effect_Flash_Click;
			break;
		case 208:
			RB_KB_Effect_Dance = (RadioButton)target;
			((ButtonBase)RB_KB_Effect_Dance).Click += RB_KB_Effect_Dance_Click;
			break;
		case 209:
			RB_KB_Effect_Tempo = (RadioButton)target;
			((ButtonBase)RB_KB_Effect_Tempo).Click += RB_KB_Effect_Tempo_Click;
			break;
		case 210:
			grid_LED_Speed = (Grid)target;
			break;
		case 211:
			Image_Page_LEDdevice_LED_Speed_ic_led_speed_png = (Image)target;
			break;
		case 212:
			label_kb_LedSpeed = (Label)target;
			break;
		case 213:
			path_sw5_Copy5 = (Path)target;
			break;
		case 214:
			path_sw_Copy3 = (Path)target;
			break;
		case 215:
			path_sw5_Copy8 = (Path)target;
			break;
		case 216:
			brightness_tb_grid1 = (Grid)target;
			break;
		case 217:
			KbSpeed_1_tb = (TextBlock)target;
			break;
		case 218:
			KbSpeed_2_tb = (TextBlock)target;
			break;
		case 219:
			KbSpeed_3_tb = (TextBlock)target;
			break;
		case 220:
			KbSpeedSlider = (Slider)target;
			((RangeBase)KbSpeedSlider).ValueChanged += KbSpeedSlider_ValueChanged;
			break;
		case 221:
			path_sw5_Copy7 = (Path)target;
			break;
		case 222:
			path_sw_Copy2 = (Path)target;
			break;
		case 223:
			path_sw5_Copy6 = (Path)target;
			break;
		case 224:
			SP_BR = (StackPanel)target;
			break;
		case 225:
			SP_BR_KB = (StackPanel)target;
			break;
		case 226:
			grid_KB_Brightness = (Grid)target;
			break;
		case 227:
			Image_Page_LEDdevice_KB_Brightness_ic_kb_brightness_png = (Image)target;
			break;
		case 228:
			label_kb_brightness = (Label)target;
			break;
		case 229:
			path_sw5_Copy9 = (Path)target;
			break;
		case 230:
			path_sw_Copy4 = (Path)target;
			break;
		case 231:
			path_sw5_Copy10 = (Path)target;
			break;
		case 232:
			brightness_tb_grid = (Grid)target;
			break;
		case 233:
			brightness_0_tb = (TextBlock)target;
			break;
		case 234:
			brightness_1_tb = (TextBlock)target;
			break;
		case 235:
			brightness_2_tb = (TextBlock)target;
			break;
		case 236:
			brightness_3_tb = (TextBlock)target;
			break;
		case 237:
			brightness_4_tb = (TextBlock)target;
			break;
		case 238:
			brightness_5_tb = (TextBlock)target;
			break;
		case 239:
			KbBrightnessSlider = (Slider)target;
			((RangeBase)KbBrightnessSlider).ValueChanged += KbBrightnessSlider_ValueChanged;
			break;
		case 240:
			path_sw5_Copy11 = (Path)target;
			break;
		case 241:
			path_sw_Copy5 = (Path)target;
			break;
		case 242:
			path_sw5_Copy12 = (Path)target;
			break;
		case 243:
			SP_BR_X170LB = (StackPanel)target;
			break;
		case 244:
			grid_X170LB_Brightness = (Grid)target;
			break;
		case 245:
			Image_Page_LEDdevice_KB_Brightness_ic_kb_brightness_png1 = (Image)target;
			break;
		case 246:
			label_kb_brightness1 = (Label)target;
			break;
		case 247:
			path_sw5_Copy1 = (Path)target;
			break;
		case 248:
			path_sw_Copy1 = (Path)target;
			break;
		case 249:
			path_sw5_Copy2 = (Path)target;
			break;
		case 250:
			brightness_tb_grid2 = (Grid)target;
			break;
		case 251:
			brightness_0_tb1 = (TextBlock)target;
			break;
		case 252:
			brightness_1_tb1 = (TextBlock)target;
			break;
		case 253:
			brightness_2_tb1 = (TextBlock)target;
			break;
		case 254:
			brightness_3_tb1 = (TextBlock)target;
			break;
		case 255:
			brightness_4_tb1 = (TextBlock)target;
			break;
		case 256:
			X170LB_BrightnessSlider = (Slider)target;
			((RangeBase)X170LB_BrightnessSlider).ValueChanged += X170LB_BrightnessSlider_ValueChanged;
			break;
		case 257:
			path_sw5_Copy3 = (Path)target;
			break;
		case 258:
			path_sw_Copy6 = (Path)target;
			break;
		case 259:
			path_sw5_Copy4 = (Path)target;
			break;
		case 260:
			Canvas_Perkey_Effect = (Canvas)target;
			break;
		case 261:
			canvas_perkey_Wave = (Canvas)target;
			break;
		case 262:
			Image_Page_LEDdevice_Per_Key_Effect_bg_per_key_effect_line_png = (Image)target;
			break;
		case 263:
			textBlock_WSS = (TextBlock)target;
			break;
		case 264:
			canvas_perkey_Ripple = (Canvas)target;
			break;
		case 265:
			RB_Perkey_Ripple_Ripple = (RadioButton)target;
			((ButtonBase)RB_Perkey_Ripple_Ripple).Click += RB_Perkey_Ripple_Ripple_Click;
			break;
		case 266:
			RB_Perkey_Ripple_Reactive = (RadioButton)target;
			((ButtonBase)RB_Perkey_Ripple_Reactive).Click += RB_Perkey_Ripple_Reactive_Click;
			break;
		case 267:
			RB_Perkey_Ripple_custom = (RadioButton)target;
			((ButtonBase)RB_Perkey_Ripple_custom).Click += RB_Perkey_Ripple_custom_Click;
			break;
		case 268:
			RB_Perkey_Ripple_random = (RadioButton)target;
			((ButtonBase)RB_Perkey_Ripple_random).Click += RB_Perkey_Ripple_random_Click;
			break;
		case 269:
			canvas_perkey_Breath = (Canvas)target;
			break;
		case 270:
			RB_Perkey_Breath_custom = (RadioButton)target;
			((ButtonBase)RB_Perkey_Breath_custom).Click += RB_Perkey_Breath_custom_Click;
			break;
		case 271:
			RB_Perkey_Breath_random = (RadioButton)target;
			((ButtonBase)RB_Perkey_Breath_random).Click += RB_Perkey_Breath_random_Click;
			break;
		case 272:
			canvas_perkey_Scan = (Canvas)target;
			break;
		case 273:
			Image_Page_LEDdevice_Per_Key_Effect_bg_per_key_effect_line_png1 = (Image)target;
			break;
		case 274:
			textBlock_WSS1 = (TextBlock)target;
			break;
		case 275:
			canvas_perkey_Snake = (Canvas)target;
			break;
		case 276:
			Image_Page_LEDdevice_Per_Key_Effect_bg_per_key_effect_line_png2 = (Image)target;
			break;
		case 277:
			textBlock_WSS2 = (TextBlock)target;
			break;
		case 278:
			canvas_perkey_Random = (Canvas)target;
			break;
		case 279:
			Image_Page_LEDdevice_Per_Key_Effect_bg_per_key_effect_line_png3 = (Image)target;
			break;
		case 280:
			textBlock_WSS3 = (TextBlock)target;
			break;
		case 281:
			canvas_perkey_Blink = (Canvas)target;
			break;
		case 282:
			RB_Perkey_Blink_custom = (RadioButton)target;
			((ButtonBase)RB_Perkey_Blink_custom).Click += RB_Perkey_Blink_custom_Click;
			break;
		case 283:
			RB_Perkey_Blink_random = (RadioButton)target;
			((ButtonBase)RB_Perkey_Blink_random).Click += RB_Perkey_Blink_random_Click;
			break;
		case 284:
			canvas_perkey_Wave_V1p19 = (Canvas)target;
			break;
		case 285:
			RB_Perkey_Wave_Arrow4 = (RadioButton)target;
			((ButtonBase)RB_Perkey_Wave_Arrow4).Click += RB_Perkey_Wave_Arrow_Click;
			break;
		case 286:
			RB_Perkey_Wave_Arrow6 = (RadioButton)target;
			((ButtonBase)RB_Perkey_Wave_Arrow6).Click += RB_Perkey_Wave_Arrow_Click;
			break;
		case 287:
			RB_Perkey_Wave_Arrow3 = (RadioButton)target;
			((ButtonBase)RB_Perkey_Wave_Arrow3).Click += RB_Perkey_Wave_Arrow_Click;
			break;
		case 288:
			RB_Perkey_Wave_Arrow7 = (RadioButton)target;
			((ButtonBase)RB_Perkey_Wave_Arrow7).Click += RB_Perkey_Wave_Arrow_Click;
			break;
		case 289:
			RB_Perkey_Wave_Arrow1 = (RadioButton)target;
			((ButtonBase)RB_Perkey_Wave_Arrow1).Click += RB_Perkey_Wave_Arrow_Click;
			break;
		case 290:
			RB_Perkey_Wave_Arrow5 = (RadioButton)target;
			((ButtonBase)RB_Perkey_Wave_Arrow5).Click += RB_Perkey_Wave_Arrow_Click;
			break;
		case 291:
			RB_Perkey_Wave_Arrow2 = (RadioButton)target;
			((ButtonBase)RB_Perkey_Wave_Arrow2).Click += RB_Perkey_Wave_Arrow_Click;
			break;
		case 292:
			RB_Perkey_Wave_Arrow8 = (RadioButton)target;
			((ButtonBase)RB_Perkey_Wave_Arrow8).Click += RB_Perkey_Wave_Arrow_Click;
			break;
		case 293:
			RB_Wave_Custom = (RadioButton)target;
			((ButtonBase)RB_Wave_Custom).Click += RB_Wave_Custom_Click;
			break;
		case 294:
			RB_Wave_Default = (RadioButton)target;
			((ButtonBase)RB_Wave_Default).Click += RB_Wave_Default_Click;
			break;
		case 295:
			canvas_perkey_Scan_V1p19 = (Canvas)target;
			break;
		case 296:
			RB_Perkey_Scan_Random = (RadioButton)target;
			((ButtonBase)RB_Perkey_Scan_Random).Click += RB_Perkey_Scan_Random_Click;
			break;
		case 297:
			RB_Perkey_Scan_Custom = (RadioButton)target;
			((ButtonBase)RB_Perkey_Scan_Custom).Click += RB_Perkey_Scan_Custom_Click;
			break;
		case 298:
			canvas_perkey_Scan_Color_V1p19 = (Canvas)target;
			break;
		case 299:
			RB_Perkey_Scan_Color2 = (RadioButton)target;
			((ButtonBase)RB_Perkey_Scan_Color2).Click += RB_Perkey_Scan_Color2_Click;
			break;
		case 300:
			RB_Perkey_Scan_Color1 = (RadioButton)target;
			((ButtonBase)RB_Perkey_Scan_Color1).Click += RB_Perkey_Scan_Color1_Click;
			break;
		case 301:
			canvas_perkey_Random_V1p19 = (Canvas)target;
			break;
		case 302:
			RB_Perkey_Random_custom = (RadioButton)target;
			((ButtonBase)RB_Perkey_Random_custom).Click += RB_Perkey_Random_custom_Click;
			break;
		case 303:
			RB_Perkey_Random_random = (RadioButton)target;
			((ButtonBase)RB_Perkey_Random_random).Click += RB_Perkey_Random_random_Click;
			break;
		case 304:
			canvas_perkey_Snake_V1p19 = (Canvas)target;
			break;
		case 305:
			RB_Perkey_Snake_Arrow1 = (RadioButton)target;
			((ButtonBase)RB_Perkey_Snake_Arrow1).Click += RB_Perkey_Snake_Arrow_Click;
			break;
		case 306:
			RB_Perkey_Snake_Arrow2 = (RadioButton)target;
			((ButtonBase)RB_Perkey_Snake_Arrow2).Click += RB_Perkey_Snake_Arrow_Click;
			break;
		case 307:
			RB_Perkey_Snake_Arrow4 = (RadioButton)target;
			((ButtonBase)RB_Perkey_Snake_Arrow4).Click += RB_Perkey_Snake_Arrow_Click;
			break;
		case 308:
			RB_Perkey_Snake_Arrow3 = (RadioButton)target;
			((ButtonBase)RB_Perkey_Snake_Arrow3).Click += RB_Perkey_Snake_Arrow_Click;
			break;
		case 309:
			RB_Snake_Custom = (RadioButton)target;
			((ButtonBase)RB_Snake_Custom).Click += RB_Snake_Custom_Click;
			break;
		case 310:
			RB_Snake_Random = (RadioButton)target;
			((ButtonBase)RB_Snake_Random).Click += RB_Snake_Random_Click;
			break;
		case 311:
			canvas_perkey_Fn = (Canvas)target;
			break;
		case 312:
			SV_EffectMode = (ScrollViewer)target;
			break;
		case 313:
			RB_PerKey_Effect_wave = (RadioButton)target;
			((ButtonBase)RB_PerKey_Effect_wave).Click += RB_PerKey_Effect_wave_Click;
			break;
		case 314:
			RB_PerKey_Effect_ripple = (RadioButton)target;
			((ButtonBase)RB_PerKey_Effect_ripple).Click += RB_PerKey_Effect_ripple_Click;
			break;
		case 315:
			RB_PerKey_Effect_Scan = (RadioButton)target;
			((ButtonBase)RB_PerKey_Effect_Scan).Click += RB_PerKey_Effect_Scan_Click;
			break;
		case 316:
			RB_PerKey_Effect_Snake = (RadioButton)target;
			((ButtonBase)RB_PerKey_Effect_Snake).Click += RB_PerKey_Effect_Snake_Click;
			break;
		case 317:
			RB_PerKey_Effect_Random = (RadioButton)target;
			((ButtonBase)RB_PerKey_Effect_Random).Click += RB_PerKey_Effect_Random_Click;
			break;
		case 318:
			RB_PerKey_Effect_Breath = (RadioButton)target;
			((ButtonBase)RB_PerKey_Effect_Breath).Click += RB_PerKey_Effect_breath_Click;
			break;
		case 319:
			RB_PerKey_Effect_Blink = (RadioButton)target;
			((ButtonBase)RB_PerKey_Effect_Blink).Click += RB_PerKey_Effect_Blink_Click;
			break;
		case 320:
			RB_PerKey_Effect_Fn = (RadioButton)target;
			((ButtonBase)RB_PerKey_Effect_Fn).Click += RB_PerKey_Effect_Fn_Click;
			break;
		case 321:
			GridLightBar_X170 = (Viewbox)target;
			break;
		case 322:
			GridLightBar_X170_ = (Grid)target;
			break;
		case 323:
			Show_LightBar_x170 = (Rectangle)target;
			break;
		case 324:
			Canvas_X170LightBar_Effect = (Canvas)target;
			break;
		case 325:
			canvas_x170_Static = (Canvas)target;
			break;
		case 326:
			Image_Page_LEDdevice_Per_Key_Effect_bg_per_key_effect_line_png5 = (Image)target;
			break;
		case 327:
			T_Effect_name_Static = (TextBlock)target;
			break;
		case 328:
			canvas_x170_Breath = (Canvas)target;
			break;
		case 329:
			RB_X170_Breath_custom = (RadioButton)target;
			((ToggleButton)RB_X170_Breath_custom).Checked += RB_X170_Breath_custom_Checked;
			break;
		case 330:
			RB_X170_Breath_random = (RadioButton)target;
			((ToggleButton)RB_X170_Breath_random).Checked += RB_X170_Breath_random_Checked;
			break;
		case 331:
			canvas_x170_Blink = (Canvas)target;
			break;
		case 332:
			RB_X170_Blink_custom = (RadioButton)target;
			((ToggleButton)RB_X170_Blink_custom).Checked += RB_X170_Blink_custom_Checked;
			break;
		case 333:
			RB_X170_Blink_random = (RadioButton)target;
			((ToggleButton)RB_X170_Blink_random).Checked += RB_X170_Blink_random_Checked;
			break;
		case 334:
			canvas_x170_ColorCycle = (Canvas)target;
			break;
		case 335:
			Image_Page_LEDdevice_Per_Key_Effect_bg_per_key_effect_line_png7 = (Image)target;
			break;
		case 336:
			T_Effect_name_ColorCycle = (TextBlock)target;
			break;
		case 337:
			canvas_x170_Meteor = (Canvas)target;
			break;
		case 338:
			RB_X170_Meteor_custom = (RadioButton)target;
			((ToggleButton)RB_X170_Meteor_custom).Checked += RB_X170_Meteor_custom_Checked;
			break;
		case 339:
			RB_X170_Meteor_random = (RadioButton)target;
			((ToggleButton)RB_X170_Meteor_random).Checked += RB_X170_Meteor_random_Checked;
			break;
		case 340:
			canvas_x170_Wave = (Canvas)target;
			break;
		case 341:
			Image_Page_LEDdevice_Per_Key_Effect_bg_per_key_effect_line_png9_Copy = (Image)target;
			break;
		case 342:
			T_Effect_name_Wave = (TextBlock)target;
			break;
		case 343:
			canvas_x170_Ripple = (Canvas)target;
			break;
		case 344:
			Image_Page_LEDdevice_Per_Key_Effect_bg_per_key_effect_line_png9 = (Image)target;
			break;
		case 345:
			T_Effect_name_Ripple = (TextBlock)target;
			break;
		case 346:
			canvas_x170_Random = (Canvas)target;
			break;
		case 347:
			Image_Page_LEDdevice_Per_Key_Effect_bg_per_key_effect_line_png8 = (Image)target;
			break;
		case 348:
			T_Effect_name_Random = (TextBlock)target;
			break;
		case 349:
			SV_EffectMode1 = (ScrollViewer)target;
			break;
		case 350:
			RB_x170_Effect_Static = (RadioButton)target;
			((ToggleButton)RB_x170_Effect_Static).Checked += RB_x170_Effect_Static_Checked;
			break;
		case 351:
			RB_x170_Effect_Breath = (RadioButton)target;
			((ToggleButton)RB_x170_Effect_Breath).Checked += RB_x170_Effect_Breath_Checked;
			break;
		case 352:
			RB_x170_Effect_Blink = (RadioButton)target;
			((ToggleButton)RB_x170_Effect_Blink).Checked += RB_x170_Effect_Blink_Checked;
			break;
		case 353:
			RB_x170_Effect_ColorCycle = (RadioButton)target;
			((ToggleButton)RB_x170_Effect_ColorCycle).Checked += RB_x170_Effect_ColorCycle_Checked;
			break;
		case 354:
			RB_x170_Effect_Meteor = (RadioButton)target;
			((ToggleButton)RB_x170_Effect_Meteor).Checked += RB_x170_Effect_Meteor_Checked;
			break;
		case 355:
			RB_x170_Effect_wave = (RadioButton)target;
			((ToggleButton)RB_x170_Effect_wave).Checked += RB_x170_Effect_wave_Checked;
			break;
		case 356:
			RB_x170_Effect_ripple = (RadioButton)target;
			((ToggleButton)RB_x170_Effect_ripple).Checked += RB_x170_Effect_ripple_Checked;
			break;
		case 357:
			RB_x170_Effect_Random = (RadioButton)target;
			((ToggleButton)RB_x170_Effect_Random).Checked += RB_x170_Effect_Random_Checked;
			break;
		case 358:
			grid_KB_Sleep_Timer = (Grid)target;
			break;
		case 359:
			Image_Page_LEDdevice_KB_Sleep_Timer_ic_kb_sleep_timer_png = (Image)target;
			break;
		case 360:
			label_kb_sleep_timer = (Label)target;
			break;
		case 361:
			PathSleepTimerLeftTop = (Path)target;
			break;
		case 362:
			PathSleepTimerMidTop = (Path)target;
			break;
		case 363:
			PathSleepTimerRightTop = (Path)target;
			break;
		case 364:
			PathSleepTimerLeftBottom = (Path)target;
			break;
		case 365:
			PathSleepTimerMidBottom = (Path)target;
			break;
		case 366:
			PathSleepTimerRightBottom = (Path)target;
			break;
		case 367:
			RB_KBSleepTimer_OFF = (RadioButton)target;
			((ButtonBase)RB_KBSleepTimer_OFF).Click += RB_KBSleepTimer_OFF_Click;
			break;
		case 368:
			RB_KBSleepTimer_ON = (RadioButton)target;
			((ButtonBase)RB_KBSleepTimer_ON).Click += RB_KBSleepTimer_ON_Click;
			break;
		case 369:
			Canvas_sleep_timer_btn = (Canvas)target;
			break;
		case 370:
			SleepTimerSecCustom = (ComboBox)target;
			((Selector)SleepTimerSecCustom).SelectionChanged += SleepTimerCustom_SelectionChanged;
			break;
		case 371:
			SleepTimerMinCustom = (ComboBox)target;
			((Selector)SleepTimerMinCustom).SelectionChanged += SleepTimerCustom_SelectionChanged;
			break;
		case 372:
			SleepTimerHourCustom = (ComboBox)target;
			((Selector)SleepTimerHourCustom).SelectionChanged += SleepTimerCustom_SelectionChanged;
			break;
		case 373:
			grid_color = (Grid)target;
			break;
		case 374:
			grid_color_text = (Grid)target;
			break;
		case 375:
			canvas_color__picker_text = (Canvas)target;
			break;
		case 376:
			txt_color_red = (ComboBox)target;
			((Selector)txt_color_red).SelectionChanged += txt_color_selectionChanged;
			((UIElement)txt_color_red).KeyDown += txt_color_EnterKeyDown;
			((UIElement)txt_color_red).GotKeyboardFocus += txt_color_GotKeyboardFocus;
			break;
		case 377:
			txt_color_green = (ComboBox)target;
			((Selector)txt_color_green).SelectionChanged += txt_color_selectionChanged;
			((UIElement)txt_color_green).KeyDown += txt_color_EnterKeyDown;
			((UIElement)txt_color_green).GotKeyboardFocus += txt_color_GotKeyboardFocus;
			break;
		case 378:
			txt_color_blue = (ComboBox)target;
			((Selector)txt_color_blue).SelectionChanged += txt_color_selectionChanged;
			((UIElement)txt_color_blue).KeyDown += txt_color_EnterKeyDown;
			((UIElement)txt_color_blue).GotKeyboardFocus += txt_color_GotKeyboardFocus;
			break;
		case 379:
			T_Read = (TextBlock)target;
			break;
		case 380:
			T_Green = (TextBlock)target;
			break;
		case 381:
			T_Blue = (TextBlock)target;
			break;
		case 382:
			grid_color_picker = (Grid)target;
			break;
		case 383:
			Image_Page_LEDdevice_Color_Picker_ic_color_picker_png = (Image)target;
			break;
		case 384:
			image_color_picker = (Image)target;
			break;
		case 385:
			BTN_color_picker = (Button)target;
			((UIElement)BTN_color_picker).MouseMove += BTN_color_picker_MouseMove;
			((ButtonBase)BTN_color_picker).Click += BTN_color_picker_Click;
			((UIElement)BTN_color_picker).MouseLeave += BTN_color_picker_MouseLeave;
			break;
		case 386:
			grud_10_color_picker = (Grid)target;
			break;
		case 387:
			BTN_color_plate_red = (Button)target;
			((ButtonBase)BTN_color_plate_red).Click += BTN_color_plate_red_Click;
			((UIElement)BTN_color_plate_red).MouseMove += BTN_color_plate_red_MouseMove;
			((UIElement)BTN_color_plate_red).MouseLeave += BTN_color_picker_MouseLeave;
			break;
		case 388:
			BTN_color_plate_orange = (Button)target;
			((ButtonBase)BTN_color_plate_orange).Click += BTN_color_plate_red_Click;
			((UIElement)BTN_color_plate_orange).MouseMove += BTN_color_plate_orange_MouseMove;
			((UIElement)BTN_color_plate_orange).MouseLeave += BTN_color_picker_MouseLeave;
			break;
		case 389:
			BTN_color_plate_yellow = (Button)target;
			((ButtonBase)BTN_color_plate_yellow).Click += BTN_color_plate_red_Click;
			((UIElement)BTN_color_plate_yellow).MouseMove += BTN_color_plate_yellow_MouseMove;
			((UIElement)BTN_color_plate_yellow).MouseLeave += BTN_color_picker_MouseLeave;
			break;
		case 390:
			BTN_color_plate_green = (Button)target;
			((ButtonBase)BTN_color_plate_green).Click += BTN_color_plate_red_Click;
			((UIElement)BTN_color_plate_green).MouseMove += BTN_color_plate_green_MouseMove;
			((UIElement)BTN_color_plate_green).MouseLeave += BTN_color_picker_MouseLeave;
			break;
		case 391:
			BTN_color_plate_sky_blue = (Button)target;
			((ButtonBase)BTN_color_plate_sky_blue).Click += BTN_color_plate_red_Click;
			((UIElement)BTN_color_plate_sky_blue).MouseMove += BTN_color_plate_sky_blue_MouseMove;
			((UIElement)BTN_color_plate_sky_blue).MouseLeave += BTN_color_picker_MouseLeave;
			break;
		case 392:
			BTN_color_plate_bule = (Button)target;
			((ButtonBase)BTN_color_plate_bule).Click += BTN_color_plate_red_Click;
			((UIElement)BTN_color_plate_bule).MouseMove += BTN_color_plate_bule_MouseMove;
			((UIElement)BTN_color_plate_bule).MouseLeave += BTN_color_picker_MouseLeave;
			break;
		case 393:
			BTN_color_plate_purple = (Button)target;
			((ButtonBase)BTN_color_plate_purple).Click += BTN_color_plate_red_Click;
			((UIElement)BTN_color_plate_purple).MouseMove += BTN_color_plate_purple_MouseMove;
			((UIElement)BTN_color_plate_purple).MouseLeave += BTN_color_picker_MouseLeave;
			break;
		case 394:
			BTN_color_plate_pink = (Button)target;
			((ButtonBase)BTN_color_plate_pink).Click += BTN_color_plate_red_Click;
			((UIElement)BTN_color_plate_pink).MouseMove += BTN_color_plate_pink_MouseMove;
			((UIElement)BTN_color_plate_pink).MouseLeave += BTN_color_picker_MouseLeave;
			break;
		case 395:
			BTN_color_plate_white = (Button)target;
			((ButtonBase)BTN_color_plate_white).Click += BTN_color_plate_red_Click;
			((UIElement)BTN_color_plate_white).MouseMove += BTN_color_plate_white_MouseMove;
			((UIElement)BTN_color_plate_white).MouseLeave += BTN_color_picker_MouseLeave;
			break;
		case 396:
			BTN_color_plate_black = (Button)target;
			((ButtonBase)BTN_color_plate_black).Click += BTN_color_plate_red_Click;
			((UIElement)BTN_color_plate_black).MouseMove += BTN_color_plate_black_MouseMove;
			((UIElement)BTN_color_plate_black).MouseLeave += BTN_color_picker_MouseLeave;
			break;
		case 397:
			R_color_plate_layer = (Rectangle)target;
			break;
		case 398:
			grid_color_picker_Whole = (Grid)target;
			break;
		case 399:
			Image_Page_LEDdevice_Color_Picker_ic_color_picker_png_Copy = (Image)target;
			break;
		case 400:
			image_color_picker_whole = (Image)target;
			break;
		case 401:
			BTN_color_picker_whole = (Button)target;
			((UIElement)BTN_color_picker_whole).MouseMove += BTN_color_picker_whole_MouseMove;
			((ButtonBase)BTN_color_picker_whole).Click += BTN_color_picker_Click;
			((UIElement)BTN_color_picker_whole).MouseLeave += BTN_color_picker_MouseLeave;
			break;
		case 402:
			grud_9_color_picker = (Grid)target;
			break;
		case 403:
			grid_color_picker_Copy = (Grid)target;
			break;
		case 404:
			Image_Page_LEDdevice_Color_Picker_ic_color_picker_png1 = (Image)target;
			break;
		case 405:
			image_color_picker1 = (Image)target;
			break;
		case 406:
			BTN_color_picker1 = (Button)target;
			((UIElement)BTN_color_picker1).MouseMove += BTN_color_picker_MouseMove;
			((ButtonBase)BTN_color_picker1).Click += BTN_color_picker_Click;
			((UIElement)BTN_color_picker1).MouseLeave += BTN_color_picker_MouseLeave;
			break;
		case 407:
			R_color_plate_layer_9 = (Rectangle)target;
			break;
		case 408:
			BTN_color_plate_red1 = (Button)target;
			((ButtonBase)BTN_color_plate_red1).Click += BTN_color_plate_red_Click;
			((UIElement)BTN_color_plate_red1).MouseMove += BTN_color_plate_red_MouseMove;
			((UIElement)BTN_color_plate_red1).MouseLeave += BTN_color_picker_MouseLeave;
			break;
		case 409:
			BTN_color_plate_orange1 = (Button)target;
			((ButtonBase)BTN_color_plate_orange1).Click += BTN_color_plate_red_Click;
			((UIElement)BTN_color_plate_orange1).MouseMove += BTN_color_plate_orange_MouseMove;
			((UIElement)BTN_color_plate_orange1).MouseLeave += BTN_color_picker_MouseLeave;
			break;
		case 410:
			BTN_color_plate_yellow1 = (Button)target;
			((ButtonBase)BTN_color_plate_yellow1).Click += BTN_color_plate_red_Click;
			((UIElement)BTN_color_plate_yellow1).MouseMove += BTN_color_plate_yellow_MouseMove;
			((UIElement)BTN_color_plate_yellow1).MouseLeave += BTN_color_picker_MouseLeave;
			break;
		case 411:
			BTN_color_plate_green1 = (Button)target;
			((ButtonBase)BTN_color_plate_green1).Click += BTN_color_plate_red_Click;
			((UIElement)BTN_color_plate_green1).MouseMove += BTN_color_plate_green_MouseMove;
			((UIElement)BTN_color_plate_green1).MouseLeave += BTN_color_picker_MouseLeave;
			break;
		case 412:
			BTN_color_plate_sky_blue1 = (Button)target;
			((ButtonBase)BTN_color_plate_sky_blue1).Click += BTN_color_plate_red_Click;
			((UIElement)BTN_color_plate_sky_blue1).MouseMove += BTN_color_plate_sky_blue1_MouseMove;
			((UIElement)BTN_color_plate_sky_blue1).MouseLeave += BTN_color_picker_MouseLeave;
			break;
		case 413:
			BTN_color_plate_bule1 = (Button)target;
			((ButtonBase)BTN_color_plate_bule1).Click += BTN_color_plate_red_Click;
			((UIElement)BTN_color_plate_bule1).MouseMove += BTN_color_plate_bule1_MouseMove;
			((UIElement)BTN_color_plate_bule1).MouseLeave += BTN_color_picker_MouseLeave;
			break;
		case 414:
			BTN_color_plate_purple1 = (Button)target;
			((ButtonBase)BTN_color_plate_purple1).Click += BTN_color_plate_red_Click;
			((UIElement)BTN_color_plate_purple1).MouseMove += BTN_color_plate_purple1_MouseMove;
			((UIElement)BTN_color_plate_purple1).MouseLeave += BTN_color_picker_MouseLeave;
			break;
		case 415:
			BTN_color_plate_pink1 = (Button)target;
			((ButtonBase)BTN_color_plate_pink1).Click += BTN_color_plate_red_Click;
			((UIElement)BTN_color_plate_pink1).MouseMove += BTN_color_plate_pink1_MouseMove;
			((UIElement)BTN_color_plate_pink1).MouseLeave += BTN_color_picker_MouseLeave;
			break;
		case 416:
			BTN_color_plate_9 = (Button)target;
			((ButtonBase)BTN_color_plate_9).Click += BTN_color_plate_red_Click;
			((UIElement)BTN_color_plate_9).MouseMove += BTN_color_plate_9_MouseMove;
			((UIElement)BTN_color_plate_9).MouseLeave += BTN_color_picker_MouseLeave;
			break;
		case 417:
			GridLogo = (Grid)target;
			break;
		case 418:
			ShowLogoColor = (Path)target;
			break;
		case 419:
			LogoImage = (Rectangle)target;
			break;
		case 420:
			GridLightBar = (Grid)target;
			break;
		case 421:
			LightBarImage = (Rectangle)target;
			break;
		case 422:
			ShowLightBar = (Rectangle)target;
			break;
		case 423:
			ChkKBSelectBootEffect = (CheckBox)target;
			((ButtonBase)ChkKBSelectBootEffect).Click += ChkKBSelectBootEffect_Click;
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
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected Obj, but got Unknown
		if (connectionId == 2)
		{
			((UIElement)(Grid)target).PreviewMouseLeftButtonDown += templateRoot_PreviewMouseLeftButtonDown;
		}
	}
}
