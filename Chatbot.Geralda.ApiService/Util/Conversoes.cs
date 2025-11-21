
using Newtonsoft.Json;
using System.ComponentModel;
using System.Globalization;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace Chatbot.Geralda.Util;

public static class Conversoes
{
    private static readonly char[] CharacteresValidos = { 'A', 'B', 'C', 'D', 'E', 'F', 'G', 'H', 'I', 'J', 'K', 'L', 'M', 'N', 'O', 'P', 'Q', 'R', 'S', 'T', 'U', 'V', 'W', 'X', 'Y', 'Z', ' ', '.' };

    public static string ToMD5Hash(string chave)
    {
        using (MD5 md5 = MD5.Create())
        {
            byte[] data = md5.ComputeHash(Encoding.ASCII.GetBytes(chave));

            var strBuilder = new StringBuilder();
            for (int i = 0; i < data.Length; i++)
            {
                strBuilder.Append(data[i].ToString("x2"));
            }

            return strBuilder.ToString();
        }
    }
    public static string SexoToString(string? sexo)
    {
        if (string.IsNullOrEmpty(sexo))
            return string.Empty;
        return sexo.ToUpper() switch
        {
            "M" => "Masculino",
            "F" => "Feminino",
            "O" => "Outros",
            _ => sexo
        };
    }
    public static decimal ToPercentual(decimal valor,decimal total)
    {
        return valor==0?0:valor * (decimal)100.00 / total;
    }
    public static DateTime StringToDate(string theDateInStringFormat)
    {
        DateTime result;
        if (DateTime.TryParse(theDateInStringFormat, out result))
        {
            return result;
        }

        return new DateTime();
    }
    public static string BoolToString(bool? valor)
    {
        if (valor == null)
            return string.Empty;
        return valor.Value ? "SIM" : "NÃO";
    }
    public static string LongToHorasMinutosSegundos(long? valor)
    {
        if (valor == null)
            return string.Empty;
        var ts = TimeSpan.FromSeconds(valor.Value);
        return $"{ts.Hours.ToString("00")}:{ts.Minutes.ToString("00")}:{ts.Seconds.ToString("00")}";
    }
    public static string StrDataNascimentoFromBirthDate(string? birthDate)
    {
        if (string.IsNullOrEmpty(birthDate))
            return string.Empty;
        var bd = birthDate.Split('-');
        return $"{bd[2]}/{bd[1]}/{bd[0]}";
    }
    public static string StrDateFromFhirDate(string? FhirDate)
    {
        if (string.IsNullOrEmpty(FhirDate))
            return string.Empty;
        var bd = FhirDate.Split('-');
        return $"{bd[2]}/{bd[1]}/{bd[0]}";
    }
    public static DateTime? DataNascimentoFromBirthDate(string? birthDate)
    {
        if (string.IsNullOrEmpty(birthDate))
            return null;
        var bd = birthDate.Split('-');
        if (bd.Length == 3 && bd[0].Length == 4 && bd[1].Length == 2 && bd[2].Length == 2)
            return new DateTime(int.Parse(bd[0]), int.Parse(bd[1]), int.Parse(bd[2]));
        return null;
    }
    public static DateTime? DateFromFhirDate(string? FhirDate)
    {
        if (string.IsNullOrEmpty(FhirDate))
            return null;
        var bd = FhirDate.Split('-');
        if (bd.Length == 3 && bd[0].Length == 4 && bd[1].Length == 2 && bd[2].Length == 2)
            return new DateTime(int.Parse(bd[0]), int.Parse(bd[1]), int.Parse(bd[2]));
        return null;
    }
    public static string OnlyNumbers(string? valor)
    {
        if (string.IsNullOrEmpty(valor))
            return string.Empty;
        return new string(valor.Where(c => char.IsDigit(c)).ToArray());
    }
    public static string TelefoneFormatado(string? ddd, string? telefone)
    {
        if (string.IsNullOrEmpty(ddd) ||ddd.Length!=2|| string.IsNullOrEmpty(telefone)||telefone.Length<8) return string.Empty;
        var tel = OnlyNumbers(telefone);
        if (tel.Length == 9)
            return $"({ddd}) {tel.Substring(0, 5)}-{tel.Substring(5, 4)}";
        return $"({ddd}) {tel.Substring(0, 4)}-{tel.Substring(4, 4)}";
    }
    public static string CepFormatado(string postalCode)
    {
        if (string.IsNullOrEmpty(postalCode))
            return string.Empty;
        var cep = OnlyNumbers(postalCode);
        if (cep.Length != 8)
            return cep;
        return $"{cep.Substring(0, 5)}-{cep.Substring(5, 3)}";
    }
    public static string RgFormatado(string dado)
    {
        if (string.IsNullOrEmpty(dado))
            return string.Empty;
        var rg = OnlyNumbers(dado);
        var l=dado.Substring(0,1);
        if(int.Parse(l)>0)
        {
            l = "";
        }
        else
        {
            l = l.ToUpper() + "-";
        }
        if(rg.Length > 6)
        {
            l=l+rg.Substring(0, rg.Length - 6)+".";
        }
        if (rg.Length < 6)
            return rg;
        return $"{l}{rg.Substring(rg.Length - 6, 3)}.{rg.Substring(rg.Length-3,3)}";
    }
    public static string CnsFormatado(string dado)
    {
        if (string.IsNullOrEmpty(dado))
            return string.Empty;
        var cns = OnlyNumbers(dado);
        if (cns.Length != 15)
            return cns;
        return $"{cns.Substring(0, 3)} {cns.Substring(3, 4)} {cns.Substring(7, 4)} {cns.Substring(11, 4)}";
    }
    public static string CnpjFormatado(string dado)
    {
        if (string.IsNullOrEmpty(dado))
            return string.Empty;
        var cnpj = OnlyNumbers(dado);
        if (cnpj.Length != 14)
            return cnpj;
        return $"{cnpj.Substring(0, 2)}.{cnpj.Substring(2, 3)}.{cnpj.Substring(5, 3)}/{cnpj.Substring(8, 4)}-{cnpj.Substring(12, 2)}";
    }
    public static string CpfFormatado(string dado)
    {
        if (string.IsNullOrEmpty(dado))
            return string.Empty;
        var cpf = OnlyNumbers(dado);
        if (cpf.Length != 11)
            return cpf;
        return $"{cpf.Substring(0, 3)}.{cpf.Substring(3, 3)}.{cpf.Substring(6, 3)}-{cpf.Substring(9, 2)}";
    }
    public static string ImagenBytesToBase64(byte[]? imagem)
    {
        if (imagem == null || imagem.Length == 0)
            return string.Empty;
        return Convert.ToBase64String(imagem);
    }
    public static long ConvertToUnixTimestamp(DateTime date)
    {
        DateTime epoch = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        return (long)(date.ToUniversalTime() - epoch).TotalSeconds;
    }
    public static DateTime UnixTimeStampToDateTime(double unixTimeStamp)
    {
        // Unix timestamp é em segundos
        System.DateTime dtDateTime = new DateTime(1970, 1, 1, 0, 0, 0, 0, System.DateTimeKind.Utc);
        dtDateTime = dtDateTime.AddMilliseconds(unixTimeStamp).ToLocalTime();
        return dtDateTime;
    }
    public static string AjustaEmail(string email)
    {
        // Verifica se o email é nulo ou vazio
        if (string.IsNullOrEmpty(email))
            return string.Empty;

        try
        {
            // Remove espaços em branco no início e no fim
            email = email.Trim();

            // Converte para minúsculas
            email = email.ToLowerInvariant();

            // PROBLEMA: A regex atual pode remover caracteres válidos em emails
            // SOLUÇÃO: Vamos apenas remover espaços e alguns caracteres problemáticos específicos
            email = Regex.Replace(email, @"\s", ""); // Remove todos os espaços

            // Se contiver múltiplos @ (erro comum), mantenha apenas o último
            if (email.Count(c => c == '@') > 1)
            {
                int lastAtIndex = email.LastIndexOf('@');
                string localPart = email.Substring(0, lastAtIndex).Replace("@", ".");
                string domainPart = email.Substring(lastAtIndex);
                email = localPart + domainPart;
            }

            // Remover pontos duplicados (erro comum)
            email = Regex.Replace(email, @"\.{2,}", ".");

            // Verificar se o email agora é válido
            if (!Validacoes.ValidarEmail(email))
                return string.Empty; // Ou pode retornar o original: return originalEmail;

            return email;
        }
        catch
        {
            // Em caso de qualquer erro, retorna vazio ou poderia retornar o original
            return string.Empty;
        }
    }
    /// <summary>
    /// Remove acentos de uma string
    /// </summary>
    public static string RemoverAcentos(string input)
    {
        if (string.IsNullOrEmpty(input))
            return string.Empty;

        // Normaliza para separar caracteres base de seus acentos
        var normalizedString = input.Normalize(NormalizationForm.FormD);
        var stringBuilder = new StringBuilder(normalizedString.Length);

        foreach (var c in normalizedString)
        {
            var category = CharUnicodeInfo.GetUnicodeCategory(c);
            if (category != UnicodeCategory.NonSpacingMark)
            {
                stringBuilder.Append(c);
            }
        }

        // Normaliza novamente para o formato canônico
        return stringBuilder.ToString().Normalize(NormalizationForm.FormC);
    }
    /// <summary>
    /// Normaliza espaços e substitui caracteres especiais
    /// </summary>
    public static string NormalizarEspacosECaracteres(string nome)
    {
        // Remove espaços duplicados e caracteres especiais
        nome = Regex.Replace(nome, @"\s+", " ").Trim();
        nome = Regex.Replace(nome, @"=", " ").Trim();
        nome = Regex.Replace(nome, @"&", "E");

        return nome;
    }

    /// <summary>
    /// Remove sequências de três ou mais caracteres repetidos
    /// </summary>
    public static string RemoverLetrasTriplicadas(string str)
    {
        if (string.IsNullOrEmpty(str))
            return string.Empty;

        // Substitui sequências de 3 ou mais caracteres iguais por apenas 2
        return Regex.Replace(str, @"(.)\1{2,}", "$1$1");
    }

    /// <summary>
    /// Substitui zeros por 'O' quando não estão entre dígitos
    /// </summary>
    public static string FiltrarCaracteresESubstituirZeros(string nome)
    {
        if (string.IsNullOrEmpty(nome))
            return string.Empty;

        var sb = new StringBuilder(nome.Length);
        char[] charAround = { ' ', ',', '-', '.' };

        for (int i = 0; i < nome.Length; i++)
        {
            char c = nome[i];

            if (c == '0')
            {
                // Verifica contexto do zero (se está em um número ou isolado)
                bool leftIsDigitOrSpecial = i > 0 && (char.IsDigit(nome[i - 1]) || charAround.Contains(nome[i - 1]));
                bool rightIsDigitOrSpecial = i < nome.Length - 1 && (char.IsDigit(nome[i + 1]) || charAround.Contains(nome[i + 1]));
                bool keepAsZero = (leftIsDigitOrSpecial && rightIsDigitOrSpecial) ||
                                  (i == 0 && rightIsDigitOrSpecial) ||
                                  (i == nome.Length - 1 && leftIsDigitOrSpecial);

                sb.Append(keepAsZero ? '0' : 'O');
            }
            else if (char.IsDigit(c) || CharacteresValidos.Contains(c))
            {
                // Mantém dígitos e caracteres válidos
                sb.Append(c);
            }
            // Outros caracteres são ignorados
        }

        return sb.ToString();
    }

    /// <summary>
    /// Remove números e normaliza espaços extras
    /// </summary>
    public static string RemoverNumerosEEspacosExtras(string nome)
    {
        if (string.IsNullOrEmpty(nome))
            return string.Empty;

        // Remove números e normaliza espaços
        nome = Regex.Replace(nome, @"\d+", string.Empty);
        nome = Regex.Replace(nome, @"\s+", " ").Trim();

        return nome;
    }

    /// <summary>
    /// Substitui zeros isolados por 'O'
    /// </summary>
    public static string ReplaceZerosInNames(string nome)
    {
        if (string.IsNullOrEmpty(nome))
            return string.Empty;

        // Substitui zeros que não estão entre dígitos
        return Regex.Replace(nome, @"(?<!\d)0(?!\d)", "O");
    }
}
