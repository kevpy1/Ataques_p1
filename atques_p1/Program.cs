using System;
using System.Diagnostics;
using System.Linq;
using System.Timers;

namespace CShp_ForcaBruta
{
    public class Cracker
    {
        public static char[] caracteresPermitidos;
        public static int tamanhoSenha = 8;
        public static long tentativas = 0;
        public static bool concluido = false;
        public static string password = "abc";
        public static bool tempoExcedido = false;
        public static Stopwatch timerTotal = new Stopwatch();
        private static Timer timerProgresso;

        public static void InicializarCaracteres()
        {
            // Inclui letras minúsculas, maiúsculas, números e caracteres especiais
            string chars = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789!@#$%^&*()_-+=[]{}|;:,.<>?/";
            caracteresPermitidos = chars.ToCharArray();
        }

        public static void IniciarTimerProgresso(int intervaloMs)
        {
            timerProgresso = new Timer(intervaloMs);
            timerProgresso.Elapsed += MostrarProgresso;
            timerProgresso.AutoReset = true;
            timerProgresso.Enabled = true;
        }

        public static void PararTimerProgresso()
        {
            timerProgresso?.Stop();
            timerProgresso?.Dispose();
        }

        private static void MostrarProgresso(object source, ElapsedEventArgs e)
        {
            if (!concluido && !tempoExcedido)
            {
                Console.WriteLine($"Tempo decorrido: {timerTotal.Elapsed.TotalSeconds:F1}s | Tentativas: {tentativas:N0}");
            }
        }

        public static void QuebraSenha(string chaves)
        {
            // Verifica se o tempo máximo foi excedido (4 minutos)
            if (timerTotal.Elapsed.TotalMinutes >= 4)
            {
                tempoExcedido = true;
                PararTimerProgresso();
                return;
            }

            if (chaves == password)
            {
                concluido = true;
                PararTimerProgresso();
                return;
            }

            if (chaves.Length == tamanhoSenha || concluido || tempoExcedido)
            {
                return;
            }

            foreach (char c in caracteresPermitidos)
            {
                if (concluido || tempoExcedido) break;

                tentativas++;
                QuebraSenha(chaves + c);
            }
        }
    }

    public class ChecaSenha
    {
        public static bool Verifica(string senha)
        {
            //min 6 e max 15 caracteres
            if (senha.Length < 6 || senha.Length > 15)
                return false;

            //Sem espaços em branco
            if (senha.Contains(" "))
                return false;

            //Pelo menos um caracter caixa alta
            if (!senha.Any(char.IsUpper))
                return false;

            //Pelo menos um caracter caixa baixa
            if (!senha.Any(char.IsLower))
                return false;

            //Não permite dois caracteres iguais sequencialmente
            for (int i = 0; i < senha.Length - 1; i++)
            {
                if (senha[i] == senha[i + 1])
                    return false;
            }

            //Pelo menos um caractere especial
            string specialCharacters = @"%!@#$%^&*()?/>.<,:;'\|}]{[_~`+=-""";
            char[] specialCharactersArray = specialCharacters.ToCharArray();
            foreach (char c in specialCharactersArray)
            {
                if (senha.Contains(c))
                    return true;
            }

            return false;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // Inicializar caracteres permitidos
            Cracker.InicializarCaracteres();

            Console.WriteLine("Teste de Força Bruta");
            Console.Write("\nInforme uma senha > ");

            Cracker.password = Convert.ToString(Console.ReadLine());

            // Verifica se a senha é forte
            if (!ChecaSenha.Verifica(Cracker.password))
            {
                Console.WriteLine("AVISO: Esta senha não atende aos critérios de segurança!");
                Console.WriteLine("Recomendações:");
                Console.WriteLine("- Mínimo 6 e máximo 15 caracteres");
                Console.WriteLine("- Pelo menos uma letra maiúscula e uma minúscula");
                Console.WriteLine("- Pelo menos um caractere especial");
                Console.WriteLine("- Sem caracteres repetidos em sequência");
                Console.WriteLine("\nDeseja continuar mesmo assim? (s/n)");

                var resposta = Console.ReadLine();
                if (resposta?.ToLower() != "s")
                {
                    Console.WriteLine("Operação cancelada.");
                    Console.ReadKey();
                    return;
                }
            }

            Console.WriteLine("\nQuebrando a senha...");
            Console.WriteLine("Atualizações a cada 20 segundos...");
            Console.WriteLine("Tempo máximo de execução: 4 minutos");
            Console.WriteLine("----------------------------------");

            // Resetar variáveis antes de iniciar
            Cracker.tentativas = 0;
            Cracker.concluido = false;
            Cracker.tempoExcedido = false;
            Cracker.tamanhoSenha = Cracker.password.Length;

            // Inicia o timer total
            Cracker.timerTotal.Reset();
            Cracker.timerTotal.Start();

            // Inicia o timer de progresso (20 segundos)
            Cracker.IniciarTimerProgresso(20000);

            Cracker.QuebraSenha(string.Empty);

            Cracker.timerTotal.Stop();
            double tempoGasto = Cracker.timerTotal.Elapsed.TotalSeconds;

            // Parar o timer de progresso
            Cracker.PararTimerProgresso();

            Console.WriteLine("\n\nResultado:");
            Console.WriteLine("----------------------------------");

            if (Cracker.concluido)
            {
                Console.WriteLine("✅ SENHA QUEBRADA COM SUCESSO!");
                Console.WriteLine($"Senha: {Cracker.password}");
                Console.WriteLine($"Tamanho: {Cracker.tamanhoSenha} caracteres");
                Console.WriteLine($"Tentativas: {Cracker.tentativas:N0}");
                Console.WriteLine($"Tempo total: {tempoGasto:F2} segundos");

                if (tempoGasto > 0)
                {
                    Console.WriteLine($"Senhas por segundo: {Cracker.tentativas / tempoGasto:N0}");
                }
            }
            else if (Cracker.tempoExcedido)
            {
                Console.WriteLine("⏰ TEMPO EXCEDIDO - Senha não quebrada em 4 minutos");
                Console.WriteLine($"Tentativas realizadas: {Cracker.tentativas:N0}");
                Console.WriteLine($"Tempo decorrido: {Cracker.timerTotal.Elapsed.TotalMinutes:F0} minutos");
                Console.WriteLine("A senha parece ser mais segura!");
            }
            else
            {
                Console.WriteLine("❌ SENHA NÃO QUEBRADA");
                Console.WriteLine($"Tentativas: {Cracker.tentativas:N0}");
                Console.WriteLine($"Tempo: {tempoGasto:F2} segundos");

                // Informação adicional para debug
                if (Cracker.password.Length == 1)
                {
                    Console.WriteLine($"A senha '{Cracker.password}' não foi encontrada nos caracteres permitidos.");
                }
            }

            Console.ReadKey();
        }
    }
}