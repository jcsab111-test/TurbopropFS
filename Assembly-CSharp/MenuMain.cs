public abstract class MenuMain : MenuBaseMain
{
	public UICheckbox MenuCheckbox;

	public override UICheckbox GetMenuCheckbox()
	{
		return null;
	}

	public abstract void OneTimeInit(UIManager manager);
}
