using System;

namespace TrainingViewer.Attributes
{
    [AttributeUsage(AttributeTargets.Property)]
    public sealed class ColumnTitleAttribute : Attribute
    {
        public string Value { get; private set; }

        public ColumnTitleAttribute(string value)
        {
            Value = value;
        }
    }
}
