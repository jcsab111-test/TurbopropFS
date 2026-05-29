namespace System.ComponentModel
{
	[TypeConverter(typeof(ComponentConverter))]
	[DesignerCategory("Component")]
	public class MarshalByValueComponent : IComponent, IDisposable, IServiceProvider
	{
		private static readonly object s_eventDisposed;

		private ISite _site;

		private EventHandlerList _events;

		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public virtual ISite Site => null;

		~MarshalByValueComponent()
		{
		}

		public void Dispose()
		{
		}

		protected virtual void Dispose(bool disposing)
		{
		}

		public virtual object GetService(Type service)
		{
			return null;
		}

		public override string ToString()
		{
			return null;
		}
	}
}
