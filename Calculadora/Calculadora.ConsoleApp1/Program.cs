string [] historicodeOperacoes = new string [100];
int contadorOperacoes = 0;

bool deveContinuar = true;

while (deveContinuar == true)
{
    Console.Clear();
    Console.WriteLine("------------------------------");
    Console.WriteLine("Calculadora 2026");
    Console.WriteLine("------------------------------");

    Console.WriteLine("Digite 1 - Soma");
    Console.WriteLine("Digite 2 - Subtração");
    Console.WriteLine("Digite 3 - Multiplicação");
    Console.WriteLine("Digite 4 - Divisão");
    Console.WriteLine("Digite 5 - Tabuada ");
    Console.WriteLine("Digite 6 - Historico de Operações");
    Console.WriteLine("Digite S - Para Sair");
    
    Console.WriteLine();
 
    Console.Write("Digite uma opção válida: ");
    string? operacaoSelecionada = Console.ReadLine();

    if (operacaoSelecionada == "S" || operacaoSelecionada == "s")
    {
        deveContinuar = false;

        continue;
    }

    else if (operacaoSelecionada == "6")
    {
        Console.WriteLine("Historico de Operações");
    
     for (int contador = 0; contador < contadorOperacoes; contador++)
        {
            Console.WriteLine(historicodeOperacoes[contador]);

        }

        Console.ReadLine();
    }


    if (operacaoSelecionada == "5")
    {
        Console.WriteLine ("Digite o numero que deseja gerar a tabuada: ");


        int numeroTabuada = Convert.ToInt32(Console.ReadLine());

        for (int contador = 1; contador <=10; contador = contador + 1)
        {
            int resultadoTabuada = numeroTabuada * contador;
            
            string linhaTabuada = numeroTabuada + " x " + contador + " = " + resultadoTabuada;

            Console.WriteLine(linhaTabuada);

        }

        Console.ReadLine();

        continue;
    }

    Console.WriteLine("Digite o primeiro número:");
    string? strnumero1 = Console.ReadLine();

    Console.WriteLine("Digite o segundo número:");
    string? strnumero2 = Console.ReadLine();

    Console.WriteLine();

    Console.WriteLine("o primeiro numero digitado foi: " + strnumero1);
    Console.WriteLine("o segundo numero digitado foi: " + strnumero2);

    Console.WriteLine();

    bool numero1vazio = String.IsNullOrEmpty(strnumero1);
    bool numero2vazio = String.IsNullOrEmpty(strnumero2);

    if (numero1vazio == true || numero2vazio == true)
    {
        Console.WriteLine("digite um numero valido");
        Console.ReadLine();

        continue;
    }

    decimal numero1 = Convert.ToDecimal(strnumero1);
    decimal numero2 = Convert.ToDecimal(strnumero2);

    decimal resultado = 0;

    string textoOperacao;

    switch (operacaoSelecionada)
    {
       case "1":
            resultado = numero1 + numero2;
            textoOperacao = $"{numero1} + {numero2} = {resultado}";
            break;

        case "2":
            resultado = numero1 - numero2;
            textoOperacao = $"{numero1} - {numero2} = {resultado}";
            break;

        case "3":
            resultado = numero1 * numero2;
            textoOperacao = $"{numero1} * {numero2} = {resultado}";
            break;

        case "4":
            if (numero2 == 0)
            {
                Console.WriteLine("Não é possível fazer uma divisão por zero. Tente novamente.");

                Console.ReadLine();
                continue;
            }

            resultado = numero1 / numero2;
            textoOperacao = $"{numero1} / {numero2} = {resultado}";
            break;

        default:
            Console.WriteLine("Opção inválida. Digite uma opção válida.");
            Console.ReadLine();
            continue;
        }

     if (contadorOperacoes < historicodeOperacoes.Length)
    {
        historicodeOperacoes[contadorOperacoes] = textoOperacao;
        
        contadorOperacoes = contadorOperacoes + 1;
    }

        Console.WriteLine("A operação dos dois números resulta em: " + resultado);
        Console.ReadLine();
    }
