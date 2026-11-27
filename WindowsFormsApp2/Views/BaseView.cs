using System.Windows.Forms;

namespace WindowsFormsApp2.Views
{
    /// <summary>Base class of every screen (UserControl) shown in the main window.</summary>
    public class BaseView : UserControl
    {
        /// <summary>Called each time the screen is displayed: reload data from the database.</summary>
        public virtual void Reload() { }
    }
}
