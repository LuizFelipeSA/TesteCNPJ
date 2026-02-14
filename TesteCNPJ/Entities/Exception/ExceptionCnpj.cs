namespace TesteCNPJ.Entities.Exception
{
    [Serializable]
    public class ExceptionCnpj : ApplicationException
    {
        public ExceptionCnpj() : base() { }
        public ExceptionCnpj(string message) : base(message) { }
    }
}
