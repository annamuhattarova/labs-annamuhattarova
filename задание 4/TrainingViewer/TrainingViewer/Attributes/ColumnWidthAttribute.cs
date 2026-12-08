using System;

namespace TrainingViewer.Attributes
{
    [AttributeUsage(AttributeTargets.Property)]
    public sealed class ColumnWidthAttribute : Attribute
    {
        public int Value { get; private set; }

        public ColumnWidthAttribute(int value)
        {
            Value = value;
        }
    }
}
