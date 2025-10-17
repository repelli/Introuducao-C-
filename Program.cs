using System.IO.Pipelines;
using System.Net.Mail;

namespace Introducao_C_;

class Program  //classe principal
{
    static void Main(string[] args)  //primeiro método a ser lido    //comando para executar -- dotnet run
    {

        Console.WriteLine("Bem vindo(a) ao sistema.");

        //Entrada de dados

        Console.Write("Digite o seu nome: ");
        string nome = Console.ReadLine();

        Console.Write("Digite sua idade: ");
        int idade = int.Parse(Console.ReadLine());


        Console.WriteLine($"\n Olá {nome}! Você tem {idade} anos. ");

        if (idade < 18)
        {
            Console.WriteLine("Voce ainda é menor de idade.");
        }
        else
        {
            Console.WriteLine("Você é maior de idade");
        }
        //Menu
        Console.WriteLine("\n Escolha uma opção: ");
        Console.WriteLine("1 - Ver a tabuada de um número: ");
        Console.WriteLine("2 - Contar até um número");
        Console.WriteLine("3 - Sair ");

        Console.Write("Digite a sua opção: ");
        int opcao = int.Parse(Console.ReadLine());


        switch (opcao)
        {

            case 1:
                Console.Write("Insira um número: ");
                int n = int.Parse(Console.ReadLine());
                for (int i = 0; i <= 10; i++)
                {

                    int resultado = n * i;

                    Console.WriteLine(n + " x " + i + " = " + resultado);
                }



                break;

            case 2:

                Console.Write("Insira um número: ");
                int x = int.Parse(Console.ReadLine());
                for(int y =0 ; y < x; y++){
                    Console.WriteLine(y + 1);
                }
             
                break;

            case 3:
                Console.WriteLine("Até logo !!");
                break;
        }

  // fribonacci

  int n1 = 0;
  int n2 = 1 ;
  Console.Write(n1 + ",");
  Console.Write(n2 + ",");

  while(n2 < 1000){
  int resul = n1 + n2;
  Console.Write(resul + ",");
  n1 = n2;
  n2 = resul;
  }

  Console.Write("...");


 

    }
}

