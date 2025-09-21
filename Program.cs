using System;
using System.IO;

class OrganizadorArquivos
{
    static void Main()
    {
        Console.WriteLine("=== Organizador de Arquivos ===");

        Console.Write("Digite o caminho da pasta que deseja organizar: ");
        string pasta = Console.ReadLine();

        if (!Directory.Exists(pasta))
        {
            Console.WriteLine("Pasta não encontrada!");
            return;
        }

        string[] arquivos = Directory.GetFiles(pasta);

        if (arquivos.Length == 0)
        {
            Console.WriteLine("Não há arquivos na pasta");
            return;
        }

        foreach (string arquivo in arquivos)
        {
            string extensao = Path.GetExtension(arquivo).TrimStart('.').ToLower();

            if (string.IsNullOrEmpty(extensao))
            {
                extensao = "SemExtensao";
            }

            string novaPasta = Path.Combine(pasta, extensao);

            if (!Directory.Exists(novaPasta))
            {
                Directory.CreateDirectory(novaPasta);
            }

            string nomeArquivo = Path.GetFileName(arquivo);
            string destino = Path.Combine(novaPasta, nomeArquivo);

            File.Move(arquivo, destino);
        }

        Console.WriteLine("\nArquivos organizados com sucesso!");
    }
}