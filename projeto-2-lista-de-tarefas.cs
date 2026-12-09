using System;
using System.Collections.Generic;

class Program
{
    // Lista que guarda as tarefas
    static List<string> tarefas = new List<string>();

    static void Main()
    {
        int opcao = -5; // Variável para armazenar a opção do menu

        // Enquanto a opção for diferente de zero, o programa continua
        while (opcao != 0)
        {
            Console.Clear();

            Console.WriteLine("================================");
            Console.WriteLine("       MINHA LISTA DE TAREFAS");
            Console.WriteLine("================================");

            Console.WriteLine("\n1 - Adicionar tarefa");
            Console.WriteLine("2 - Listar tarefas");
            Console.WriteLine("3 - Concluir tarefa");
            Console.WriteLine("4 - Remover tarefa");
            Console.WriteLine("0 - Sair");

            Console.Write("\nEscolha uma opção: ");

            // Recebe a opção digitada pelo usuário
            string entrada = Console.ReadLine() ?? "";

            // Verifica se a entrada é um número
            if (int.TryParse(entrada, out opcao))
            {
                switch (opcao)
                {
                    case 1:
                        AdicionarTarefa();
                        break;

                    case 2:
                        ListarTarefas();
                        break;

                    case 3:
                        ConcluirTarefa();
                        break;

                    case 4:
                        RemoverTarefa();
                        break;

                    case 0:
                        Console.WriteLine("\nEncerrando programa...");
                        break;

                    default:
                        Console.WriteLine("\nOpção inválida!");
                        break;
                }
            }
            else
            {
                Console.WriteLine("\nDigite apenas números!");
            }

            // Aguarda o usuário antes de voltar ao menu
            if (opcao != 0)
            {
                Console.WriteLine("\nPressione ENTER para continuar...");
                Console.ReadLine();
            }
        }
    }

    // ADICIONAR TAREFA
    static void AdicionarTarefa()
    {
        Console.Write("\nDigite uma tarefa: ");

        string tarefa = Console.ReadLine() ?? "";

        if (string.IsNullOrWhiteSpace(tarefa))
        {
            Console.WriteLine("A tarefa não pode ficar vazia!");
        }
        else
        {
            tarefas.Add(tarefa);

            Console.WriteLine("Tarefa adicionada com sucesso!");
        }
    }

    // LISTAR TAREFAS
    static void ListarTarefas()
    {
        Console.WriteLine("\n====== MINHAS TAREFAS ======");

        if (tarefas.Count == 0)
        {
            Console.WriteLine("Nenhuma tarefa cadastrada.");
        }
        else
        {
            for (int i = 0; i < tarefas.Count; i++)
            {
                Console.WriteLine($"{i + 1} - {tarefas[i]}");
            }
        }
    }

    // CONCLUIR TAREFA
    static void ConcluirTarefa()
    {
        ListarTarefas();

        if (tarefas.Count > 0)
        {
            Console.Write("\nDigite o número da tarefa concluída: ");

            string entrada = Console.ReadLine() ?? "";

            if (int.TryParse(entrada, out int numero))
            {
                int indice = numero - 1;

                if (indice >= 0 && indice < tarefas.Count)
                {
                    Console.WriteLine($"Tarefa '{tarefas[indice]}' concluída!");
                    tarefas.RemoveAt(indice);
                }
                else
                {
                    Console.WriteLine("Número de tarefa inválido!");
                }
            }
            else
            {
                Console.WriteLine("Digite um número válido!");
            }
        }
    }

    // REMOVER TAREFA
    static void RemoverTarefa()
    {
        ListarTarefas();

        if (tarefas.Count > 0)
        {
            Console.Write("\nDigite o número da tarefa que deseja remover: ");

            string entrada = Console.ReadLine() ?? "";

            if (int.TryParse(entrada, out int numero))
            {
                int indice = numero - 1;

                if (indice >= 0 && indice < tarefas.Count)
                {
                    tarefas.RemoveAt(indice);

                    Console.WriteLine("Tarefa removida com sucesso!");
                }
                else
                {
                    Console.WriteLine("Número de tarefa inválido!");
                }
            }
            else
            {
                Console.WriteLine("Digite um número válido!");
            }
        }
    }
}
