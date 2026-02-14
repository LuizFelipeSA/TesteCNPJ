using System;
using TesteCNPJ.Entities;
using TesteCNPJ.Entities.Exception;

namespace TesteCNPJ
{
    public class Program
    {
        private static void Main(string[] args)
        {
            try
            {
                string cnpj = "V8.30D.BT9/0001-60";

                cnpj.ValidaCnpj();

            }
            catch (ExceptionCnpj e)
            {
                Console.WriteLine($"Error: {e.Message}"); ;
            }
        }
    }
}