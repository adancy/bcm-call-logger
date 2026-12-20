using System;
using System.Linq;
using System.Windows.Forms;

using Xunit;

namespace BCMCallLogger.Tests {
    public class FormTests {
        public static TheoryData<Type> Forms() {
            TheoryData<Type> data = new TheoryData<Type>();
            foreach ( Type type in typeof( Program ).Assembly.GetTypes().Where( t => typeof( Form ).IsAssignableFrom( t ) && !t.IsAbstract ) )
                data.Add( type );
            return data;
        }

        /// <summary>Every form can be created: its designer code and embedded resources load.</summary>
        [Theory]
        [MemberData( nameof( Forms ) )]
        public void FormCanBeCreated( Type formType ) {
            using ( Form form = (Form)Activator.CreateInstance( formType ) ) {
                Assert.NotNull( form.Icon );
            }
        }
    }
}
