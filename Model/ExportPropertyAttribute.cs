namespace TAHDCO.CustomeAttribute
{
    [AttributeUsage(AttributeTargets.Property, Inherited = false, AllowMultiple = false)]
    public class ExportPropertyAttribute : Attribute
    {
        private string _keyFieldName;
        public ExportPropertyAttribute(string propertyDisplayName = "")
        {
            _keyFieldName = propertyDisplayName;
        }
        public virtual string FieldDisplayName
        {
            get { return _keyFieldName; }
        }
    }
}
