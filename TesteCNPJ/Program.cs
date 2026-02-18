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
            var qtn = 2;

                for (int i = 0; i < qtn; i++)
                {
                   if (i % 2 == 0)
                   {
                     listCnpj.Add(ger.CnpjGenerator(true));
                     continue;
                   }
                   listCnpj.Add(ger.CnpjGenerator(false));                    
                }

                 listCnpj.Add("111111111111111");
                 listCnpj.Add("22222222222222");
                 listCnpj.Add("33333333333333");
                 listCnpj.Add("44444444444444");
                 listCnpj.Add("32.046.711/0001-93");
                
                foreach (var item in listCnpj)
                {
                    try
                    {
                    Console.WriteLine(@$"CNPJ: {item}");
                    item.CnpjValidation();
                    }
                    catch(ExceptionCnpj e)
                    {
                        Console.WriteLine(e.Message);
                    }
                }
     
            }
        }
    }