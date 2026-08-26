using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Markup;

namespace oscilloscope
{
    internal class EnumBindingSource : MarkupExtension
    {
        public Type EnumType { get; set; }

        public EnumBindingSource(Type enumType)
        {
            this.EnumType = enumType;
        }

        public override object ProvideValue(IServiceProvider serviceProvider)
        {
            return Enum.GetValues(EnumType);
        }

    }
}
