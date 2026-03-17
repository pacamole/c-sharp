using System.Globalization;

class Program
{
    static string[] exercicios = {
       "\n1) Escrever um algoritmo que receba a altura e a largura de um retângulo e calcule a sua área.\n",
       "\n2) Crie um algoritmo que permita fazer três conversões monetárias. O algoritmo deve receber o valor em real (R$) e apresentar os valores convertidos em:\n- 1. Dólar (1 dólar = 5,17 reais)\n- 2. Euro (1 euro = 6,14 reais)\n- 3. Peso argentino (1 peso argentino = 0,05 reais)\n",
       "\n3) Receber dois números inteiros e informar qual valor lido é o menor e qual é o maior.\n",
       "\n4) Desenvolver um algoritmo para ler o valor inteiro da idade de uma pessoa e imprimir uma das mensagens:\n  se idade <= 13: Criança\n  se idade > 13 e <= 18: Adolescente\n  se idade > 18 e <= 60: Adulto\n  se idade > 60: Idoso\n",
       "\n5) Criar um algoritmo que receba um valor positivo inteiro e imprima a sequência Fibonacci até o valor lido.\nPor exemplo: caso o usuário insira o número 15, o programa deve imprimir na tela os números 0, 1, 1, 2, 3, 5, 8, 13..\n",
       "\n6) Desenvolver um algoritmo para receber 1000 valores automaticamente dentro de um vetor e ordenar do menor para o maior.\n- 1. Desenvolver o algoritmo de ordenação (Bubble Sort);\n- 2. Utilizar uma função em C# para ordenação.\n",
     };
    static string buildMenu()
    {
        const string boasVindas = """
     ! ! Bem-vindo a lista de exercícios de C# ! !
    Exercícios disponíveis (Digite "0" para sair):

    """;


        string menu = boasVindas;

        foreach (var exer in exercicios)
        {
            menu = menu + exer;
        }

        return menu;

    }

    static void finalizar()
    {
        Console.WriteLine("\n--- APERTE ENTER PARA CONCLUIR ---");
        Console.ReadLine();
        Console.Clear();
    }

    static bool executaExercicio(string exercicio)
    {
        switch (exercicio)
        {
            case "0":
                Console.WriteLine("Certo, vamos finalizar por aqui.\nAté mais!");
                return false;
            case "1":
                Console.Clear();
                Console.WriteLine(exercicios[0]);

                Console.WriteLine("Digite a altura:");
                string alturaStr = Console.ReadLine() ?? "";

                Console.WriteLine("Digite a largura:");
                string larguraStr = Console.ReadLine() ?? "";

                Ex01(alturaStr, larguraStr);
                finalizar();

                break;
            case "2":
                Console.Clear();
                Console.WriteLine(exercicios[1]);

                Console.WriteLine("Usando vírgula, digite o valor em Real para conversão:");
                string valorStr = Console.ReadLine() ?? "";

                Ex02(valorStr);
                finalizar();

                break;
            case "3":
                Console.Clear();
                Console.WriteLine(exercicios[2]);

                Console.WriteLine("Digite o primeiro número:");
                string primeiroStr = Console.ReadLine() ?? "";

                Console.WriteLine("Digite a segundo número:");
                string segundoStr = Console.ReadLine() ?? "";

                Ex03(primeiroStr, segundoStr);
                finalizar();

                break;
            case "4":
                Console.Clear();
                Console.WriteLine(exercicios[3]);

                Console.WriteLine("Digite uma idade:");
                string idadeStr = Console.ReadLine() ?? "";

                Ex04(idadeStr);
                finalizar();

                break;
            case "5":
                Console.Clear();
                Console.WriteLine(exercicios[4]);

                Console.WriteLine("Digite um número de limite pro Fibonacci:");
                string limiteFibonacciStr = Console.ReadLine() ?? "";

                Console.WriteLine();

                Ex05(limiteFibonacciStr);
                finalizar();

                break;
            case "6":
                Console.Clear();
                Console.WriteLine(exercicios[5]);

                Console.WriteLine("Digite o tipo de ordenação que deseja (1 ou 2)");
                string tipoOrdenacao = Console.ReadLine() ?? "";

                Console.WriteLine();

                if (tipoOrdenacao == "1")
                {
                    Ex06a();
                }
                else if (tipoOrdenacao == "2")
                {
                    Ex06b();
                }
                else
                {
                    Console.WriteLine("Escreva um valor correto");
                    break;
                }

                finalizar();

                break;
            default:
                Console.WriteLine("Hmmm, não entendi...\nPoderia dizer claramente qual você quer?");
                finalizar();

                break;
        }
        return true;
    }

    static void Main(string[] args)
    {
        string menu = $"\n\n\n{buildMenu()}\n\n\n";

        bool ligado = true;
        string exercicio;

        while (ligado)
        {
            Console.Clear();
            Console.WriteLine(menu);
            exercicio = Console.ReadLine() ?? "";
            ligado = executaExercicio(exercicio);
        }
    }

    static unsafe void Ex01(string alturaStr, string larguraStr)
    // Escrever um algoritmo que receba a altura e a largura de um retângulo e calcule a sua área.
    {
        // PASSO A PASSO para resolução
        // 1 - Transformar o valor da altura para inteiro
        // 2 - Trasnformar o valor da largura para inteiro
        // 3 - Calcular e mostrar área

        int altura = 0;
        int largura = 0;

        string?[] respostas = [alturaStr, larguraStr];
        int*[] valores = [&altura, &largura];

        for (int i = 0; i < valores.Length; i++)
        {
            bool sucedido = int.TryParse(respostas[i], out *valores[i]);
            if (!sucedido)
            {
                Console.WriteLine("Os valores escritos não estão no formato correto. Escreva somente números inteiros");
                return;
            }
        }

        int area = altura * largura;
        Console.WriteLine($"Área do retângulo: {area}");

        return;
    }

    static void Ex02(string valorStr)
    // Crie um algoritmo que permita fazer três conversões monetárias. O algoritmo deve receber o valor em real (R$) e apresentar os valores convertidos em:
    // 1. Dólar (1 dólar = 5,17 reais)
    // 2. Euro (1 euro = 6,14 reais)
    // 3. Peso argentino (1 peso argentino = 0,05 reais)
    {
        // PASSO A PASSO para resolução
        // 1 - Transformar valor em inteiro
        // 2 - Definir variáveis do valor das outras moedas
        // 3 - Dividir o valor das outras moedas pelo valor em real
        // 4 - Apresentar conversão

        float valorReal;
        bool sucedido = float.TryParse(valorStr, out valorReal);
        if (!sucedido)
        {
            Console.WriteLine("Os valores escritos não estão no formato correto. Escreva somente números");
            return;
        }

        float dolar = 5.17f;
        float euro = 6.14f;
        float pesoArgentino = 0.05f;

        Console.WriteLine($"""
        Valores da coversão:
        Real: R$ {valorReal}
        Dólar: US$ {valorReal / dolar:F2}
        Euro: EU$ {valorReal / euro:F2}
        Peso Argentino: AR$ {valorReal / pesoArgentino:F2}
        """);
    }
    static unsafe void Ex03(string primeiroStr, string segundoStr)
    // Receber dois números inteiros e informar qual valor lido é o menor e qual é o maior.
    {
        int primeiro, segundo = 0;

        string[] numerosStr = [primeiroStr, segundoStr];
        int*[] valores = [&primeiro, &segundo];

        for (int i = 0; i < valores.Length; i++)
        {
            bool sucedido = int.TryParse(numerosStr[i], out *valores[i]);
            if (!sucedido)
            {
                Console.WriteLine("Os valores escritos não estão no formato correto. Escreva somente números inteiros");
                return;
            }
        }

        if (primeiro > segundo)
        {
            Console.WriteLine("O primeiro número é maior que o segundo");
        }
        else if (segundo > primeiro)
        {
            Console.WriteLine("O segundo número é maior que o primeiro");
        }
        else
        {
            Console.WriteLine("Os números são iguais");
        }

        return;
    }

    static void Ex04(string idadeStr)
    // "Desenvolver um algoritmo para ler o valor inteiro da idade de uma pessoa e imprimir uma das mensagens:
    // se idade <= 13: Criança
    // se idade > 13 e <= 18: Adolescente
    // se idade > 18 e <= 60: Adulto
    // se idade > 60: Idoso",
    {
        int idade;

        bool sucedido = int.TryParse(idadeStr, out idade);
        if (!sucedido)
        {
            Console.WriteLine("Os valores escritos não estão no formato correto. Escreva somente números inteiros");
            return;
        }
        if (idade < 0)
        {
            Console.WriteLine("A idade não pode ser negativa");
            return;
        }

        if (idade <= 60)
        {
            if (idade <= 18)
            {
                if (idade <= 13)
                {
                    Console.WriteLine("É a idade de uma criança");
                    return;
                }

                Console.WriteLine("É a idade de um adolescente");
                return;
            }
            Console.WriteLine("É a idade de um adulto");
            return;
        }
        else
        {
            Console.WriteLine("É a idade de um idoso");
        }

        return;
    }

    static void Ex05(string limiteFibonacciStr)
    // Criar um algoritmo que receba um valor positivo inteiro e imprima a sequência Fibonacci até o valor lido.
    // Por exemplo: caso o usuário insira o número 15, o programa deve imprimir na tela os números 0, 1, 1, 2, 3, 5, 8, 13.
    {
        // PASSO A PASSO para solução

        int anterior = 0;
        int atual = 1;
        int proximo = 0;

        int limiteFibonacci;
        bool sucedido = int.TryParse(limiteFibonacciStr, out limiteFibonacci);
        if (!sucedido)
        {
            Console.WriteLine("Os valores escritos não estão no formato correto. Escreva somente números inteiros");
            return;
        }

        for (int i = 0; atual < limiteFibonacci; i++)
        {
            if (i == 0)
            {
                proximo = anterior;
            }
            else if (i == 1)
            {
                proximo = atual;
            }
            else
            {
                proximo = anterior + atual;
                anterior = atual;
                atual = proximo;
            }

            Console.WriteLine($"{proximo}");
            if (atual + anterior >= limiteFibonacci)
            {
                break;
            }
        }

        return;
    }


    static void Ex06a()
    // Desenvolver um algoritmo para receber 1000 valores automaticamente dentro de um vetor e ordenar do menor para o maior.
    // 1. Desenvolver o algoritmo de ordenação (Bubble Sort);

    {
        // PASSO A PASSO para resolução
        // 1 - Criar um vetor de valores inteiros com N posições

        int[] vetor = new int[50];

        for (int i = 0; i < vetor.Length; i++)
        {
            vetor[i] = new Random().Next(1000);
        }


        bool troca = false;
        do
        {
            troca = false;
            for (int i = 0; i < vetor.Length - 1; i++)
            {
                int atual = vetor[i];
                int proximo = vetor[i + 1];

                if (atual > proximo)
                {
                    troca = true;
                    // proximo = atual;
                    // atual = proximo;
                    // 
                    // i | atual | proximo
                    // 1 |   16  |   14
                    // 2 |   16  |   16

                    int auxiliar = atual;
                    vetor[i] = proximo;
                    vetor[i + 1] = auxiliar;

                    // i | atual | proximo | auxiliar
                    // 1 |  16   |   14    |   16
                    // 2 |  14   |   16    |   16
                }
            }
        } while (troca == true);

        foreach (var valor in vetor)
        {
            Console.WriteLine($"- {valor}");
        }
    }

    static void Ex06b()
    // Desenvolver um algoritmo para receber 1000 valores automaticamente dentro de um vetor e ordenar do menor para o maior.
    // 2. Utilizar uma função em C# para ordenação;
    {
        int[] vetor = new int[50];

        for (int i = 0; i < vetor.Length; i++)
        {
            vetor[i] = new Random().Next(1000);
        }

        Array.Sort(vetor);
        foreach (var valor in vetor)
        {
            Console.WriteLine($"-- {valor}");
        }
    }
}


