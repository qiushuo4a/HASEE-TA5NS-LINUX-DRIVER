using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Windows.Threading;
using CC.other_Class;
using Microsoft.Win32;

namespace CC;

public partial class MainWindow : Window, IComponentConnector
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

	private loading loadingWindwos = new loading();

	private double _dbRawWidth = 1920.0;

	private double _dbRawHeight = 1080.0;

	private double maxW = 1920.0;

	private double maxH = 1080.0;

	private int cc_WParam;

	private int Clevo_WMI_Command;

	private string CC_Path = "";

	internal MainWindow window;

	internal Viewbox VB_main;

	internal Grid _base;

	internal Grid grid_backgroundImage;

	internal Image bg_system_layer3;

	internal Rectangle rectangle;

	internal StackPanel SP_page_led_device;

	internal Page_LED_Device page_led_device;

	internal Grid main_menu;

	internal Image Image_main_menu;

	internal Grid main_title_icon;

	internal Rectangle title_icon;

	internal Image Image_title;

	internal Image Image_logo;

	internal Path title_move;

	internal Rectangle title_icon_Copy;

	internal Viewbox VB_Style;

	internal Grid main_windowStyle;

	internal Path title_move_Copy;

	internal CheckBox Check_FullSrceen;

	internal Button BTN_min;

	internal Button BTN_close;

	[DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
	private static extern int RegisterWindowMessage(string lpString);

	[DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
	private static extern bool RtlMoveMemory(byte[] byteArray, uint lpvSource, int cbCopy);

	[DllImport("User32.dll", EntryPoint = "SendMessage")]
	private static extern int SendMessageData(int hWnd, int Msg, int wParam, ref COPYDATASTRUCT lParam);

	[DllImport("user32.dll")]
	private static extern int ShowWindow(int hwnd, int command);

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
		InitializeComponent();
		CheckAppExistOrNot();
		Thread thread = new Thread(ThreadStartingPoint);
		thread.SetApartmentState(ApartmentState.STA);
		thread.IsBackground = true;
		thread.Start();
	}

	private void CheckAppExistOrNot()
	{
		if (Process.GetProcessesByName(Process.GetCurrentProcess().ProcessName).GetUpperBound(0) > 0)
		{
			Environment.Exit(Environment.ExitCode);
		}
	}

	private void Window_Loaded(object sender, RoutedEventArgs e)
	{
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Expected Obj, but got Unknown
		((UIElement)this).Visibility = (Visibility)1;
		Global.RW_REG = new RWReg();
		string subkey = "Software\\ControlCenter2.0\\UI";
		Registry.CurrentUser.CreateSubKey(subkey);
		subkey = "Software\\ControlCenter2.0\\LED\\PKB";
		Registry.CurrentUser.CreateSubKey(subkey);
		CC_Path = Application.StartupPath;
		Global.MultiLang = new language();
		Global.KB = new KBModule();
		if (Global.KB.GetKBType().Equals(0))
		{
			MessageBox.Show("No support this module!!!");
			Application.Current.Shutdown();
		}
		Color val = Global.KB.CustomMainSkin();
		if (val.R != 0 || val.G != 0 || val.B != 0)
		{
			((Shape)title_icon).Fill = (Brush)new SolidColorBrush(Color.FromArgb(byte.MaxValue, val.R, val.G, val.B));
		}
		((DispatcherObject)this).Dispatcher.BeginInvoke((Delegate)(Action)(() =>
		{
			CloseWindowSafe((Window)(object)loadingWindwos);
		}), Array.Empty<object>());
	}

	private void window_ContentRendered(object sender, EventArgs e)
	{
		Load_windowStyle();
		((UIElement)this).Visibility = (Visibility)0;
		Init_Main_UI();
		((Window)this).Topmost = false;
	}

	private void LoadCustomIcon()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected Obj, but got Unknown
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Expected Obj, but got Unknown
		string text = CC_Path + "\\image\\logo.png";
		if (File.Exists(text))
		{
			BitmapImage val = new BitmapImage();
			val.BeginInit();
			val.UriSource = new Uri(text, UriKind.RelativeOrAbsolute);
			val.EndInit();
			Image_logo.Source = (ImageSource)(object)val;
		}
		text = CC_Path + "\\image\\title.png";
		if (File.Exists(text))
		{
			BitmapImage val2 = new BitmapImage();
			val2.BeginInit();
			val2.UriSource = new Uri(text, UriKind.RelativeOrAbsolute);
			val2.EndInit();
			Image_title.Source = (ImageSource)(object)val2;
		}
	}

	protected override void OnSourceInitialized(EventArgs e)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Expected Obj, but got Unknown
		((Window)this).OnSourceInitialized(e);
		PresentationSource val = PresentationSource.FromVisual((Visual)(object)this);
		((HwndSource)((val is HwndSource) ? val : null)).AddHook((HwndSourceHook)WndProc);
	}

	private IntPtr WndProc(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
	{
		try
		{
			if (!int.TryParse(wParam.ToString(), out cc_WParam))
			{
				return IntPtr.Zero;
			}
			if (msg == 74)
			{
				default(COPYDATASTRUCT).GetType();
				COPYDATASTRUCT cOPYDATASTRUCT = (COPYDATASTRUCT)Marshal.PtrToStructure(lParam, typeof(COPYDATASTRUCT));
				byte[] array = new byte[cOPYDATASTRUCT.cbData];
				RtlMoveMemory(array, cOPYDATASTRUCT.lpData, cOPYDATASTRUCT.cbData);
				Clevo_WMI_Command = cOPYDATASTRUCT.dwData;
				new Thread(ExecMessageCommand).Start(array);
			}
		}
		catch (Exception ex)
		{
			ClevoLog.Write("Fail WndProc: " + wParam);
			throw ex;
		}
		return IntPtr.Zero;
	}

	public void ExecMessageCommand(object a)
	{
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
		else if (cc_WParam != 3 && cc_WParam != 4)
		{
			_ = cc_WParam;
			_ = 5;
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
		((DispatcherObject)this).Dispatcher.BeginInvoke((Delegate)(Action)(() =>
		{
			switch (case_index)
			{
			case 515:
				page_led_device.UpdateBrightnessStatus(value1);
				break;
			case 517:
				page_led_device.UpdateKbStatus(value1);
				break;
			case 518:
				page_led_device.UpdateBrightnessStatus(value1);
				break;
			case 516:
				page_led_device.UpdateBrightnessStatus(value1);
				break;
			}
		}), Array.Empty<object>());
	}

	private void Init_Main_UI()
	{
		GC.Collect();
		GC.WaitForPendingFinalizers();
	}

	private void BTN_close_Click(object sender, RoutedEventArgs e)
	{
		page_led_device.Close_UI();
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
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Invalid comparison between Unknown and I4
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
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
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
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Invalid comparison between Unknown and I4
		if ((int)e.LeftButton == 1 && (int)((Window)this).WindowState == 2)
		{
			WindowFitSize();
		}
	}

	private void window_Closed(object sender, EventArgs e)
	{
		page_led_device.Close_UI();
		((DispatcherObject)this).Dispatcher.InvokeShutdown();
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
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Expected Obj, but got Unknown
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Expected Obj, but got Unknown
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Expected Obj, but got Unknown
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Expected Obj, but got Unknown
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Expected Obj, but got Unknown
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Expected Obj, but got Unknown
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Expected Obj, but got Unknown
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Expected Obj, but got Unknown
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Expected Obj, but got Unknown
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Expected Obj, but got Unknown
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Expected Obj, but got Unknown
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Expected Obj, but got Unknown
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Expected Obj, but got Unknown
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Expected Obj, but got Unknown
		//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Expected Obj, but got Unknown
		//IL_01be: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Expected Obj, but got Unknown
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d5: Expected Obj, but got Unknown
		//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e2: Expected Obj, but got Unknown
		//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ef: Expected Obj, but got Unknown
		//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fc: Expected Obj, but got Unknown
		//IL_0209: Unknown result type (might be due to invalid IL or missing references)
		//IL_0213: Expected Obj, but got Unknown
		//IL_0220: Unknown result type (might be due to invalid IL or missing references)
		//IL_022a: Expected Obj, but got Unknown
		//IL_022d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0237: Expected Obj, but got Unknown
		//IL_0244: Unknown result type (might be due to invalid IL or missing references)
		//IL_024e: Expected Obj, but got Unknown
		//IL_0251: Unknown result type (might be due to invalid IL or missing references)
		//IL_025b: Expected Obj, but got Unknown
		//IL_0268: Unknown result type (might be due to invalid IL or missing references)
		//IL_0272: Expected Obj, but got Unknown
		//IL_0275: Unknown result type (might be due to invalid IL or missing references)
		//IL_027f: Expected Obj, but got Unknown
		//IL_028c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0296: Expected Obj, but got Unknown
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
			grid_backgroundImage = (Grid)target;
			break;
		case 5:
			bg_system_layer3 = (Image)target;
			break;
		case 6:
			rectangle = (Rectangle)target;
			break;
		case 7:
			SP_page_led_device = (StackPanel)target;
			break;
		case 8:
			page_led_device = (Page_LED_Device)target;
			break;
		case 9:
			main_menu = (Grid)target;
			break;
		case 10:
			Image_main_menu = (Image)target;
			break;
		case 11:
			main_title_icon = (Grid)target;
			break;
		case 12:
			title_icon = (Rectangle)target;
			break;
		case 13:
			Image_title = (Image)target;
			break;
		case 14:
			Image_logo = (Image)target;
			break;
		case 15:
			title_move = (Path)target;
			((UIElement)title_move).MouseLeftButtonDown += title_move_MouseLeftButtonDown;
			((UIElement)title_move).MouseMove += title_move_MouseMove;
			break;
		case 16:
			title_icon_Copy = (Rectangle)target;
			break;
		case 17:
			VB_Style = (Viewbox)target;
			break;
		case 18:
			main_windowStyle = (Grid)target;
			break;
		case 19:
			title_move_Copy = (Path)target;
			((UIElement)title_move_Copy).MouseLeftButtonDown += title_move_MouseLeftButtonDown;
			((UIElement)title_move_Copy).MouseMove += title_move_MouseMove;
			break;
		case 20:
			Check_FullSrceen = (CheckBox)target;
			((ButtonBase)Check_FullSrceen).Click += Check_FullSrceen_Click;
			break;
		case 21:
			BTN_min = (Button)target;
			((ButtonBase)BTN_min).Click += BTN_min_Click;
			break;
		case 22:
			BTN_close = (Button)target;
			((ButtonBase)BTN_close).Click += BTN_close_Click;
			break;
		default:
			_contentLoaded = true;
			break;
		}
	}
}
