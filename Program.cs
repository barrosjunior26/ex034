using System;

namespace ex034
{
    class Program
    {
        static void Main(string[] args)
        {
            //Variáveis locais
            double num1, num2;

            //Limpa as informações da tela
            Console.Clear();
            //Exbibe uma mensagem na tela solicitando informações ao usuário
            Console.Write("Informe o primeiro valor: ");
            //Validação de entrada de dados
            while (!double.TryParse(Console.ReadLine(), out num1))
            {
                Console.Clear();
                Console.Write("Valor inválido!\nTente novamente.\nPor favor, informe o primeiro valor: ");
            }

            Console.Write("Informe o segundo valor: ");
            while (!double.TryParse(Console.ReadLine(), out num2))
            {
                Console.Clear();
                Console.Write("Valor inválido!\nTente novamente.\nPor favor, informe o segundo valor: ");
            }

            //Exibe o resultado da operação na tela para o usuário
            Console.Write($"O resultado é = {Math.Round(num1 + num2, 2)}");
        }
    }
}
