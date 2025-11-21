using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using System.Net.Mail;

namespace Chatbot.Geralda.Util;

public static class Validacoes
{
    public static bool IsNumber(string value)
    {
        // Verifica se todos os caracteres na string são dígitos
        return !string.IsNullOrEmpty(value) && value.All(char.IsDigit);
    }
    public static bool ValidarEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            return false;
        try
        {
            // Verificação básica inicial com regex mais completa
            var regex = new System.Text.RegularExpressions.Regex(
                @"^[a-zA-Z0-9.!#$%&'*+/=?^_`{|}~-]+@[a-zA-Z0-9](?:[a-zA-Z0-9-]{0,61}[a-zA-Z0-9])?(?:\.[a-zA-Z0-9](?:[a-zA-Z0-9-]{0,61}[a-zA-Z0-9])?)*$");

            if (!regex.IsMatch(email))
                return false;

            // Verificação adicional: tenta criar um objeto MailAddress que valida o email
            var mailAddress = new MailAddress(email);

            // Verifica se o endereço retornado corresponde ao input
            return mailAddress.Address == email;
        }
        catch
        {
            return false;
        }
    }
    public static bool JsonCompare(object obj, object another)
    {
        // Verificações iniciais para casos rápidos
        if (ReferenceEquals(obj, another)) return true;
        if (obj == null || another == null) return false;
        if (obj.GetType() != another.GetType()) return false;

        try
        {
            // Utiliza configurações consistentes para serialização
            var settings = new JsonSerializerSettings
            {
                ReferenceLoopHandling = ReferenceLoopHandling.Ignore,
                Formatting = Formatting.None,
                DateTimeZoneHandling = DateTimeZoneHandling.Utc,
                NullValueHandling = NullValueHandling.Include,
                // Ordena as propriedades para garantir comparação consistente
                ContractResolver = new OrderedContractResolver()
            };

            // Serializa ambos os objetos com as mesmas configurações
            var objJson = JsonConvert.SerializeObject(obj, settings);
            var anotherJson = JsonConvert.SerializeObject(another, settings);

            // Comparação direta das strings JSON
            return string.Equals(objJson, anotherJson);

            // Alternativa: Converter para JToken e usar DeepEquals para uma comparação mais robusta
            /*
            var objToken = JToken.Parse(objJson);
            var anotherToken = JToken.Parse(anotherJson);
            return JToken.DeepEquals(objToken, anotherToken);
            */
        }
        catch (Exception)
        {
            // Em caso de erro na serialização, os objetos são considerados diferentes
            return false;
        }
    }

    // Classe auxiliar para garantir ordem consistente das propriedades
    public class OrderedContractResolver : Newtonsoft.Json.Serialization.DefaultContractResolver
    {
        protected override IList<JsonProperty> CreateProperties(Type type, MemberSerialization memberSerialization)
        {
            return base.CreateProperties(type, memberSerialization)
                      .OrderBy(p => p.PropertyName)
                      .ToList();
        }
    }
    public static bool ValidarCPF(string numeroCpf)
    {
        // Validações básicas
        if (string.IsNullOrWhiteSpace(numeroCpf))
            return false;

        // Assumindo que Conversoes.OnlyNumbers extrai apenas os dígitos
        string cpf = Conversoes.OnlyNumbers(numeroCpf);

        // Verifica tamanho
        if (cpf.Length != 11)
            return false;

        // Verifica se todos os dígitos são iguais (CPFs inválidos conhecidos)
        if (IsDigitosRepetidos(cpf))
            return false;

        // Validação do primeiro dígito verificador
        if (!ValidarDigitoVerificadorCPF(cpf, 9, 10))
            return false;

        // Validação do segundo dígito verificador
        if (!ValidarDigitoVerificadorCPF(cpf, 10, 11))
            return false;

        return true;
    }

    /// <summary>
    /// Verifica se todos os dígitos do número são iguais
    /// </summary>
    private static bool IsDigitosRepetidos(string numero)
    {
        return numero.Distinct().Count() == 1;
    }

    // Valida um dígito verificador específico do CPF
    private static bool ValidarDigitoVerificadorCPF(string cpf, int posicao, int multiplicador)
    {
        int soma = 0;
        int limiteInicial = posicao - 9; // Para calcular primeiro ou segundo dígito

        // Calcula a soma ponderada
        for (int i = limiteInicial; i < posicao; i++)
        {
            soma += (cpf[i] - '0') * (multiplicador - i);
        }

        int resto = soma % 11;
        int digitoVerificador = resto < 2 ? 0 : 11 - resto;

        // Compara com o dígito verificador no CPF
        return cpf[posicao] - '0' == digitoVerificador;
    }
    public static bool ValidarDATA(string date)
    {
        if (string.IsNullOrEmpty(date))
            return false;
        if (date.Length != 10)
            return false;
        var ano = int.Parse(date.Substring(0, 4));
        var mes = int.Parse(date.Substring(5, 2));
        var dia = int.Parse(date.Substring(8, 2));
        if (dia < 1 || dia > 31)
            return false;
        if (mes < 1 || mes > 12)
            return false;
        if (ano < 1900 || ano > 2100)
            return false;
        return true;
    }
    /// <summary>
    /// Valida um número de Cartão Nacional de Saúde (CNS) brasileiro
    /// </summary>
    /// <param name="numeroCNS">O número do CNS a ser validado</param>
    /// <returns>True se o CNS for válido, False caso contrário</returns>
    public static bool ValidarCNS(string numeroCNS)
    {
        // Verificações básicas
        if (string.IsNullOrWhiteSpace(numeroCNS))
            return false;

        try
        {
            // Remove caracteres não numéricos
            numeroCNS = Conversoes.OnlyNumbers(numeroCNS);

            // Verifica o tamanho
            if (numeroCNS.Length != 15)
                return false;

            // Obtém o primeiro dígito para determinar o tipo de CNS
            char primeiroDigito = numeroCNS[0];

            // CNS Definitivo (começa com 1 ou 2)
            if (primeiroDigito == '1' || primeiroDigito == '2')
            {
                return ValidarCNSDefinitivo(numeroCNS);
            }
            // CNS Provisório (começa com 7, 8 ou 9)
            else if (primeiroDigito == '7' || primeiroDigito == '8' || primeiroDigito == '9')
            {
                return ValidarCNSProvisorio(numeroCNS);
            }
            // Números iniciais inválidos
            else
            {
                return false;
            }
        }
        catch
        {
            return false;
        }
    }

    /// <summary>
    /// Valida um CNS definitivo (começa com 1 ou 2)
    /// </summary>
    private static bool ValidarCNSDefinitivo(string numeroCNS)
    {
        long soma = 0;

        // Calcula a soma ponderada dos 11 primeiros dígitos
        for (int i = 0; i < 11; i++)
        {
            soma += (numeroCNS[i] - '0') * (15 - i);
        }

        // Calcula o resto da divisão por 11
        long resto = soma % 11;

        // O resto deve ser 0 para o CNS definitivo ser válido
        if (resto != 0)
            return false;

        // CORREÇÃO: Há um erro na condição original - estava verificando se o DV é diferente
        // A lógica correta é verificar se o DV calculado corresponde ao informado
        long dv = 11 - resto;
        if (dv == 11)
            dv = 0;

        // Verifica se o dígito verificador calculado corresponde ao informado
        return dv == (numeroCNS[14] - '0');
    }

    /// <summary>
    /// Valida um CNS provisório (começa com 7, 8 ou 9)
    /// </summary>
    private static bool ValidarCNSProvisorio(string numeroCNS)
    {
        long soma = 0;

        // Calcula a soma ponderada de todos os 15 dígitos
        for (int i = 0; i < 15; i++)
        {
            soma += (numeroCNS[i] - '0') * (15 - i);
        }

        // Para o CNS provisório ser válido, o resto da divisão por 11 deve ser 0
        return soma % 11 == 0;
    }

    /// <summary>
    /// Valida um número de CNPJ brasileiro
    /// </summary>
    /// <param name="cnpj">O CNPJ a ser validado</param>
    /// <returns>True se o CNPJ for válido, False caso contrário</returns>
    public static bool ValidarCNPJ(string cnpj)
    {
        // Verifica se a entrada é nula ou vazia
        if (string.IsNullOrWhiteSpace(cnpj))
            return false;

        try
        {
            // Remove caracteres não numéricos
            string numeroCnpj = new string(cnpj.Where(char.IsDigit).ToArray());

            // Verifica se o CNPJ possui 14 dígitos
            if (numeroCnpj.Length != 14)
                return false;

            // Verifica se todos os dígitos são iguais (CNPJs inválidos)
            if (IsDigitosRepetidos(numeroCnpj))
                return false;

            // Calcula o primeiro dígito verificador
            int digito1 = CalcularDigitoVerificadorCNPJ(numeroCnpj, 0, 12, new int[] { 5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2 });

            // Calcula o segundo dígito verificador
            int digito2 = CalcularDigitoVerificadorCNPJ(numeroCnpj, 0, 13, new int[] { 6, 5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2 });

            // Verifica se os dígitos calculados correspondem aos dígitos informados
            string digitosVerificadores = digito1.ToString() + digito2.ToString();
            return numeroCnpj.EndsWith(digitosVerificadores);
        }
        catch
        {
            // Em caso de erros durante a validação
            return false;
        }
    }

    /// <summary>
    /// Calcula um dígito verificador do CNPJ
    /// </summary>
    /// <param name="numero">O número do CNPJ</param>
    /// <param name="inicio">Posição inicial para o cálculo</param>
    /// <param name="tamanho">Tamanho da sequência a ser considerada</param>
    /// <param name="multiplicadores">Array de multiplicadores</param>
    /// <returns>O dígito verificador calculado</returns>
    private static int CalcularDigitoVerificadorCNPJ(string numero, int inicio, int tamanho, int[] multiplicadores)
    {
        int soma = 0;

        // Calcula a soma dos produtos dos dígitos pelos multiplicadores
        for (int i = 0; i < multiplicadores.Length; i++)
        {
            soma += (numero[inicio + i] - '0') * multiplicadores[i];
        }

        int resto = soma % 11;
        return resto < 2 ? 0 : 11 - resto;
    }
}
