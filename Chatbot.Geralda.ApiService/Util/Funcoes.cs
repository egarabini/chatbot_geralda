using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Chatbot.Geralda.Util;

public static class Funcoes
{
    /// <summary>
    ///     Calcular o valor da TIR
    /// </summary>
    /// <param name="parcelas"></param>
    /// <param name="dias"></param>
    /// <param name="valorSolicitado"></param>
    /// <param name="estimativaInicial"></param>
    /// <param name="tol"></param>
    /// <param name="maxIter"></param>
    /// <returns></returns>
    public static double CalcularTIR(List<double> parcelas, List<double> dias, double valorSolicitado, double estimativaInicial = 0.1, double tol = 1e-6, int maxIter = 1000)
    {
        // Para calcular a TIR (Taxa Interna de Retorno) foi usado o método iterativo de Newton-Raphson
        var vs = valorSolicitado * (-1);
        double tir = estimativaInicial;
        for (int iter = 0; iter < maxIter; iter++)
        {
            double fVal = FuncObjetivo(tir, parcelas, dias, vs);
            double fPrime = (FuncObjetivo(tir + tol, parcelas, dias, vs) - fVal) / tol;

            double tirNovo = tir - fVal / fPrime;
            if (Math.Abs(tirNovo - tir) < tol)
                return tirNovo;

            tir = tirNovo;
        }
        return 0;
    } 
    /// <summary>
    /// Função para calcular o valor presente das parcelas
    /// </summary>
    /// <param name="parcela"></param>
    /// <param name="tir"></param>
    /// <param name="dias"></param>
    /// <returns></returns>
    public static double ValorPresente(double parcela, double tir, double dias)
    {
        return parcela / Math.Pow(1 + tir, dias / 30.0);
    }
    /// <summary>
    /// Função objetivo para encontrar a TIR que iguala os valores
    /// </summary>
    /// <param name="tir"></param>
    /// <param name="parcelas"></param>
    /// <param name="dias"></param>
    /// <param name="valorSolicitado"></param>
    /// <returns></returns>
    public static double FuncObjetivo(double tir, List<double> parcelas, List<double> dias, double valorSolicitado)
    {
        double valorPresenteTotal = 0.0;
        for (int i = 0; i < parcelas.Count; i++)
        {
            valorPresenteTotal += ValorPresente(parcelas[i], tir, dias[i]);
        }
        return valorPresenteTotal + valorSolicitado;
    }
    /// <summary>
    /// Normaliza um nome para o formato padrão
    /// </summary>
    public static string TransformarNome(string nomeProposto)
    {
        // Validação inicial
        if (string.IsNullOrWhiteSpace(nomeProposto))
            return string.Empty;

        try
        {
            // 1) Remover acentos e converter para maiúsculo
            string nome = Conversoes.RemoverAcentos(nomeProposto).ToUpperInvariant();

            // 2) Normalizar espaços e caracteres especiais
            nome = Conversoes.NormalizarEspacosECaracteres(nome);

            // 3) Remover caracteres triplicados
            nome = Conversoes.RemoverLetrasTriplicadas(nome);

            // 4) Substituir zeros e filtrar caracteres válidos
            nome = Conversoes.FiltrarCaracteresESubstituirZeros(nome);

            // 5) Remover números e espaços extras
            nome = Conversoes.RemoverNumerosEEspacosExtras(nome);

            // 6) Verificar se o resultado é válido
            return string.IsNullOrWhiteSpace(nome) ? string.Empty : nome;
        }
        catch (Exception)
        {
            return string.Empty;
        }
    }



    /// <summary>
    /// Função para Gerar Login a partir do nome
    /// </summary>
    /// <param name="nome"></param>
    /// <returns></returns>
    public static string GeraLogin(string nome)
    {
        var partes = nome.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (partes.Length >= 2)
        {
            return $"{partes[0]}.{partes[partes.Length - 1]}";
        }
        else
        {
            return "";
        }
    }
    /// <summary>
    /// Função para clonar um objeto
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="obj"></param>
    /// <returns></returns>
    public static T Clone<T>(T obj)
    {
        var json = JsonConvert.SerializeObject(obj);
        return JsonConvert.DeserializeObject<T>(json);
    }
}
