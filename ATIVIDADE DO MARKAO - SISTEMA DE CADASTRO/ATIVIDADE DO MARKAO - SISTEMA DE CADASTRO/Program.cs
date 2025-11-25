using System;

namespace SistemaCadastroPOO
{
    class Program
    {
        static void Main(string[] args)
        {
            BancoDeDados db = new BancoDeDados();
            string opcao = "";

            while (opcao != "0")
            {
                Console.Clear();
                Console.WriteLine("--- ATIVIDADE DO MARKAO: SISTEMA DE CADASTRO ---");
                Console.WriteLine("1 - Cadastrar Usuario");
                Console.WriteLine("2 - Listar Usuarios");
                Console.WriteLine("0 - Sair");
                Console.Write("Escolha uma seção7: ");
                opcao = Console.ReadLine();

                switch (opcao)
                {
                    case "1":
                        Console.WriteLine("\n--- Novo Cadastro ---");
                        Console.Write("Digite o Nome: ");
                        string nome = Console.ReadLine();
                        Console.Write("Digite o Email: ");
                        string email = Console.ReadLine();

                        if (!string.IsNullOrWhiteSpace(nome) && !string.IsNullOrWhiteSpace(email))
                        {
                            db.SalvarUsuario(nome, email);
                            Console.WriteLine(">> Usuario salvo com sucesso!");
                        }
                        else
                        {
                            Console.WriteLine(">> Erro: Nome e Email sao obrigatorios.");
                        }

                        Console.WriteLine("Pressione qualquer tecla para continuar...");
                        Console.ReadKey();
                        break;

                    case "2":
                        Console.WriteLine("\n--- Lista de Usuarios Cadastrados ---");
                        var lista = db.BuscarTodos();

                        if (lista.Count == 0)
                        {
                            Console.WriteLine("Nenhum usuario cadastrado ainda.");
                        }
                        else
                        {
                            foreach (var user in lista)
                            {
                                Console.WriteLine(user);
                            }
                        }
                        Console.WriteLine("\nPressione qualquer tecla para voltar...");
                        Console.ReadKey();
                        break;
                }
            }
        }
    }
}