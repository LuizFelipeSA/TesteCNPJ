using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using TesteCNPJ.Entities;
using TesteCNPJ.Entities.Exception;

namespace TesteCNPJ
{
    public class Program
    {
        private static void Main(string[] args)
        {
            Generator ger = new();
            List<string> listCnpj = new();
            var qtn = 25;

            try
            {
                for (int i = 0; i < qtn; i++)
                {
                   listCnpj.Add(ger.CnpjGenerator());                    
                }
                
                foreach (var item in listCnpj)
                {
                    Console.WriteLine(@$"CNPJ: {item} - {item.ValidaCnpj()}");
                }
                 
            }
            catch (ExceptionCnpj e)
            {
                Console.WriteLine($"Error: {e.Message}"); ;
            }
        }
    }
}