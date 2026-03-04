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
    
    Console.ReadLine ();

    Console.Write("Digite uma opção válida: ");
    string operacaoSelecionada = Console.ReadLine();

    Console.WriteLine("Digite o primeiro número:");
    string strnumero1 = Console.ReadLine();

    Console.WriteLine("Digite o segundo número:");
    string strnumero2 = Console.ReadLine();

    int numero1 = Convert.ToInt32(strnumero1);
    int numero2 = Convert.ToInt32(strnumero2);

    int resultado = 0;

    if (operacaoSelecionada == "1")
    {
        resultado = numero1 + numero2;
        Console.WriteLine("O resultado da soma é: " + resultado);
    }
    else if (operacaoSelecionada == "2")
    {
        resultado = numero1 - numero2;
        Console.WriteLine("O resultado da subtração é: " + resultado);
    }
    else if (operacaoSelecionada == "3")
    {
        resultado = numero1 * numero2;
        Console.WriteLine("O resultado da multiplicação é: " + resultado);
    }
    else if (operacaoSelecionada == "4")
    {
        if (numero2 == 0)
        {
            Console.WriteLine("Não é possível dividir por zero");
        }
        else
        {
            resultado = numero1 / numero2;
            Console.WriteLine("O resultado da divisão é: " + resultado);
        }
    }
    else
    {
        Console.WriteLine("Operação inválida!");
    }

    Console.WriteLine(" Deseja continuar? (s/N)");
    string resposta = Console.ReadLine();
    if (resposta == "N")
    {
        deveContinuar = false;
    }
}