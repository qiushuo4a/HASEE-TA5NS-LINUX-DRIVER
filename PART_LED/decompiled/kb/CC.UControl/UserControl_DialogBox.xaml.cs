using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Markup;

namespace CC.UControl;

public partial class UserControl_DialogBox : UserControl, IComponentConnector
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
		new Thread(BackGroundOkEvetn).Start();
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
		}
		((UIElement)UC_DialogBox).Visibility = (Visibility)0;
	}

	private void UC_DialogBox_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		_ = ((UIElement)UC_DialogBox).Visibility;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	void IComponentConnector.Connect(int connectionId, object target)
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Expected Obj, but got Unknown
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Expected Obj, but got Unknown
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Expected Obj, but got Unknown
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Expected Obj, but got Unknown
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Expected Obj, but got Unknown
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Expected Obj, but got Unknown
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Expected Obj, but got Unknown
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Expected Obj, but got Unknown
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Expected Obj, but got Unknown
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Expected Obj, but got Unknown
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
