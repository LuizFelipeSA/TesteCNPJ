using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using TesteCNPJ.Entities.Exception;

namespace TesteCNPJ.Entities
{
    public class Generator
    {
        public Generator()
        {
        }
        public static char GerarCaractereRandomico(bool permiteAlfanumerico = true)
        {
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
            const string numericChars = "0123456789";
            char radonChar;
            Random random = new Random();

            if (!permiteAlfanumerico)
            {
                radonChar = numericChars[random.Next(numericChars.Length)];
                return radonChar;
            }
            
            radonChar = chars[random.Next(chars.Length)];
            return radonChar;
        }
        public static string AplicarMascaraCnpj(string cnpj)
        {
            if (cnpj == null || cnpj.Length != 14)
                throw new ArgumentException("CNPJ deve conter 14 dígitos.");

            return $"{cnpj.Substring(0, 2)}.{cnpj.Substring(2, 3)}.{cnpj.Substring(5, 3)}/{cnpj.Substring(8, 4)}-{cnpj.Substring(12, 2)}";
        }
        public string CnpjGenerator(bool permiteAlfanumerico = true)
        {
            int[] multiplicadores1 = [5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2];
            int[] multiplicadores2 = [6, 5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2];
            int resto = 0;
            int soma = 0;
            char[] newCnpj = new char[14];

            for (int i = 0; i < newCnpj.Length - 2 ; i++)
            {
                if ((!permiteAlfanumerico) && i is > 7 and < 11)
                {
                    newCnpj[i] = '0';
                    continue;
                }
                newCnpj[i] = GerarCaractereRandomico(permiteAlfanumerico);
            }

            string returnCnpj = "";

            foreach (var chars in newCnpj)
            {
              returnCnpj += chars;   
            }

            var tempCnpj = returnCnpj.Alfanumerico();

            for (int i = 0; i < multiplicadores1.Length; i++)
            {
                soma += (Convert.ToInt32(tempCnpj[i]) - 48) * multiplicadores1[i];
            }

            resto = soma % 11;

            var dv1 = (resto < 2) ? 0 : resto - 11;

            returnCnpj += dv1.ToString();

            soma = 0;

            tempCnpj = returnCnpj.Alfanumerico();

            for (int i = 0; i < multiplicadores2.Length; i++)
            {
                soma += (Convert.ToInt32(tempCnpj[i]) - 48) * multiplicadores2[i];
            }

            resto = soma % 11;

            var dv2 = (resto < 2) ? 0 : resto - 11;

            returnCnpj += dv2.ToString();

            return AplicarMascaraCnpj(returnCnpj.Alfanumerico());
        }
    }
}