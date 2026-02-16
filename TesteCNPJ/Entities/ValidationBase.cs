using System.Linq.Expressions;
using System.Text.RegularExpressions;
using TesteCNPJ.Entities.Exception;

namespace TesteCNPJ.Entities
{
    public static class Validation
    {

        public static string Alfanumerico(this string _cpnj)
        {
            var regex = new Regex(@"[^A-Z0-9]", RegexOptions.IgnoreCase);
            var cnpj = regex.Replace(_cpnj, "");

            return cnpj;
        }
        public static void ValidaCnpj(this string _cnpj)
        {
            try{
            int[] multiplicadores1 = [5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2];
            int[] multiplicadores2 = [6, 5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2];
            int resto = 0;
            int soma = 0;

            var cnpjAlfa = _cnpj.Trim();
            cnpjAlfa = cnpjAlfa.Alfanumerico();

            if(cnpjAlfa.All(c => c == cnpjAlfa[0]))
                throw new ExceptionCnpj("Formato de CNPJ inválido.");

            var tempCnpj = cnpjAlfa;

            if (tempCnpj.Length != 14)
                throw new ExceptionCnpj("Quantidade de caracteres diferente de 14");

            tempCnpj = tempCnpj.Substring(0, 13);

            for (int i = 0; i < multiplicadores1.Length; i++)
            {
                soma += (Convert.ToInt32(tempCnpj[i]) - 48) * multiplicadores1[i];
            }

            resto = soma % 11;

            var dv1 = (resto < 2) ? 0 : resto - 11;

            soma = 0;

            tempCnpj = cnpjAlfa;
            tempCnpj = tempCnpj.Substring(0, 13);

            for (int i = 0; i < multiplicadores2.Length; i++)
            {
                soma += (Convert.ToInt32(tempCnpj[i]) - 48) * multiplicadores2[i];
            }

            resto = soma % 11;

            var dv2 = (resto < 2) ? 0 : resto - 11;

            string digito = dv1.ToString().Alfanumerico() + dv2.ToString().Alfanumerico();

            tempCnpj = cnpjAlfa;
            tempCnpj = tempCnpj.Substring(12);

            if (tempCnpj != digito)
            {
                throw new ExceptionCnpj("CNPJ inválido");
            }
            }
            catch(ExceptionCnpj e)
            {
                throw new ExceptionCnpj(e.Message);
            }
        }
    }
}