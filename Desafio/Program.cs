using System;

namespace Desafio
{
    internal class Program
    {
        private static string personagem1 =  "Homem de Ferro";
        private static string personagem2 = "Homem Aranha";
        private static string origem1 = "Marvel";
        private static string origem2 = "Marvel";
        private static string jogador1 = "Ryan";
        private static string jogador2 = "João Lucas";
        private static int forca_homemdeferro = 80;
        private static int forca_homemaranha = 90;
        private static int agilidade_homemdeferro = 75;
        private static int agilidade_homemaranha = 85;
        private static int inteligencia_homemdeferro = 90;
        private static int inteligencia_homemaranha = 80;
        private static int vida_homemdeferro = 100;
        private static int vida_homemaranha = 100;
        private static string campeao = "";

        private static void Main()
        {
            Console.WriteLine("Bem-vindo ao jogo de luta entre personagens! ");
            Console.WriteLine("A regra escolhida foi Ofensiva, onde o personagem com a maior soma de força e agilidade vence.");
            ExibirDados();
            Regra();
        }

        private static void Regra()
        {
            int regrapersonagem1 = forca_homemdeferro + agilidade_homemdeferro;
            int regrapersonagem2 = forca_homemaranha + agilidade_homemaranha;
            if (regrapersonagem1 > regrapersonagem2)
            {
                Console.WriteLine($"{jogador1} venceu com {personagem1}");
                campeao = jogador1;
            }
            else if (regrapersonagem2 > regrapersonagem1)
            {
                Console.WriteLine($"{jogador2} venceu com {personagem2}");
                campeao = jogador2; 
            }
        }

        private static void ExibirDados()
        {
            Console.WriteLine("Dados do primeiro personagem:");
            Console.WriteLine($"Nome: {personagem1}");
            Console.WriteLine($"Origem: {origem1}");
            Console.WriteLine($"Jogador: {jogador1}");
            Console.WriteLine($"Força: {forca_homemdeferro}");
            Console.WriteLine($"Agilidade: {agilidade_homemdeferro}");
            Console.WriteLine($"Inteligência: {inteligencia_homemdeferro}");
            Console.WriteLine($"Vida: {vida_homemdeferro}");
            Console.WriteLine();
            Console.WriteLine("Dados do segundo personagem:");
            Console.WriteLine($"Nome: {personagem2}");
            Console.WriteLine($"Origem: {origem2}");
            Console.WriteLine($"Jogador: {jogador2}");
            Console.WriteLine($"Força: {forca_homemaranha}");
            Console.WriteLine($"Agilidade: {agilidade_homemaranha}");
            Console.WriteLine($"Inteligência: {inteligencia_homemaranha}");
            Console.WriteLine($"Vida: {vida_homemaranha}");
        }
    }
}

