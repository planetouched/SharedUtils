namespace SharedUtils.DI
{
    public class Field<T> where T : class
    {
        private T _value;

        public T Get()
        {
            if (_value == null)
            {
                _value = Locator.Resolve<T>();
            }

            return _value;
        }
    }
}