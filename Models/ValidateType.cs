using System;
using System.Collections.Generic;
using System.Text;

namespace NexosMed.Models
{
    public static class ValidateType
    {
        public static void ValidarSomenteNumeros(string valor, string nomeCampo)
        {
            if (string.IsNullOrWhiteSpace(valor))
                throw new ArgumentException($"O {nomeCampo} é obrigatório.");

            foreach (char c in valor)
            {
                if (!char.IsDigit(c))
                    throw new ArgumentException($"'{c}' é uma entrada inválida para {nomeCampo}: somente números são permitidos.");
            }
        }
    }
}
