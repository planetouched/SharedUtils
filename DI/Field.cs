namespace SharedUtils.DI
{
    public class Field<T> where T : class
    {
        private T _value;
        private readonly bool _cached;

        public T Value => Get();

        public Field(bool cached)
        {
            _cached = cached;
        }
        
        private T Get()
        {
            if (!_cached || _value == null)
            {
                _value = Locator.Resolve<T>();
            }

            return _value;
        }
    }
}