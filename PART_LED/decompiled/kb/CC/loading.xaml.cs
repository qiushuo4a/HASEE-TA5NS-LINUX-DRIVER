using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Shapes;

namespace CC;

public partial class loading : Window, IComponentConnector
{
	private double _dbRawWidth;

	private double _dbRawHeight;

	internal Canvas canvas;

	internal Ellipse circle_1;

	internal Ellipse circle_2;

	internal Ellipse circle_3;

	internal Ellipse circle_4;

	internal Ellipse circle_5;

	internal Ellipse circle_6;

	internal Ellipse circle_7;

	internal Ellipse circle_8;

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
	[EditorBrowsable(EditorBrowsableState.Never)]
	void IComponentConnector.Connect(int connectionId, object target)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected Obj, but got Unknown
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Expected Obj, but got Unknown
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Expected Obj, but got Unknown
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Expected Obj, but got Unknown
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Expected Obj, but got Unknown
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Expected Obj, but got Unknown
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Expected Obj, but got Unknown
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Expected Obj, but got Unknown
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Expected Obj, but got Unknown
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
