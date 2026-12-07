using System.Windows;

namespace CC;

public partial class App : Application
{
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
}
