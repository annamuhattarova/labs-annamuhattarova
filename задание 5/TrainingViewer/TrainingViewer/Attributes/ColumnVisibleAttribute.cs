using System;

namespace TrainingViewer.Attributes
{
    [AttributeUsage(AttributeTargets.Property)]
    public sealed class ColumnVisibleAttribute : Attribute
    {
        public bool Value { get; private set; }

        public ColumnVisibleAttribute(bool value)
        {
            Value = value;
        }
    }
}
