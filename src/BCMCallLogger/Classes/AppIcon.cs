using System.Drawing;
using System.Windows.Forms;

namespace BCMCallLogger.Classes {
    /// <summary>The application icon (bcm-call-logger.ico), for use as a window icon.</summary>
    internal static class AppIcon {
        private static Icon mIcon;

        public static Icon Get() {
            if ( mIcon == null )
                mIcon = Icon.ExtractAssociatedIcon( Application.ExecutablePath );
            return mIcon;
        }
    }
}
