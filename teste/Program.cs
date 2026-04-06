using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        List<string> list = new List<string>();
        string opcao;

        Console.WriteLine("----Lista de itens----"); 

        do
        {
            Console.WriteLine("---------------------------");
            Console.WriteLine("Escolha uma das opções abaixo: ");
            Console.WriteLine("1 - Adicionar item");
            Console.WriteLine("2 - Listar item");
            Console.WriteLine("3 - remover item");
            Console.WriteLine("0 - Sair");
            Console.Write("Opção: ");
            opcao = Console.ReadLine()?.Trim();

            switch (opcao)
            {
                case "1":
                    Console.Write("Informe um item para adicionar: ");
                    string NewItem = Console.ReadLine()?.Trim();
                    if (!string.IsNullOrEmpty(NewItem))
                    {
                        list.Add(NewItem);
                        Console.WriteLine("Item Adicionado");
                    }
                    break;
                case "2":
                    if (list.Count == 0)
                    {
                        Console.WriteLine("A lista está vazia");
                    }
                    else
                    {
                        Console.WriteLine("Itens na lista: ");
                        for (int i = 0; i < list.Count; i++)
                        {
                            Console.WriteLine($"{i + 1} - {list[i]}");
                        }
                    }
                    break;
                case "3":
                    Console.Write("Informe o item para remover: ");
                    string itemRemover = Console.ReadLine()?.Trim();
                    if (list.Remove(itemRemover))
                    {
                        Console.WriteLine("Item removido");
                    }
                    else
                    {
                        Console.WriteLine("Item não encontrado.");
                    }
                    break;
                case "0":
                    Console.WriteLine("Encerrando programa.");
                    break;
                default:
                    Console.WriteLine("Opção invalida");
                    break;
            }
        } while (opcao != "0");
    }
}