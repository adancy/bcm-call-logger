using System;

namespace BCMCallLogger.Data {
    /// <summary>A problem opening or using the call database, with a message suitable for the user.</summary>
    [Serializable]
    public class DatabaseException : Exception {
        public DatabaseException( string message ) : base( message ) { }

        public DatabaseException( string message, Exception inner ) : base( message, inner ) { }
    }
}
