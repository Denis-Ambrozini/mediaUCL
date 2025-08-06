using System;

class Nota
{
    private double trabalho;
    private double prova;

    public double Trabalho
    {
        get { return trabalho; }
        set { trabalho = value; }
    }

    public double Prova
    {
        get { return prova; }
        set { prova = value; }
    }

    public double Media
    {
        get { return (trabalho * 0.3) + (prova * 0.7); }
    }
}

class Aluno
{
    public Nota N1 { get; set; } = new Nota();
    public Nota N2 { get; set; } = new Nota();

    public double MediaFinal
    {
        get { return (N1.Media + N2.Media) / 2; }
    }

    public string VerificarSituacao(double notaRecuperacao)
    {
        double media = MediaFinal;

        if (media >= 7)
        {
            return "Aprovado direto";
        }
        else if (media >= 3)
        {
            double novaMedia = (media + notaRecuperacao) / 2;
            return novaMedia >= 5 ? "Aprovado na recuperação" : "Reprovado após recuperação";
        }
        else
        {
            return "Reprovado direto";
        }
    }
}

class Program
{
    static void Main(string[] args)
    {
        Aluno aluno = new Aluno();

        Console.Write("Nota do trabalho 1 (T1): ");
        aluno.N1.Trabalho = double.Parse(Console.ReadLine());

        Console.Write("Nota da prova 1 (P1): ");
        aluno.N1.Prova = double.Parse(Console.ReadLine());

        Console.Write("Nota do trabalho 2 (T2): ");
        aluno.N2.Trabalho = double.Parse(Console.ReadLine());

        Console.Write("Nota da prova 2 (P2): ");
        aluno.N2.Prova = double.Parse(Console.ReadLine());

        Console.WriteLine($"\nMédia N1: {aluno.N1.Media:F2}");
        Console.WriteLine($"Média N2: {aluno.N2.Media:F2}");
        Console.WriteLine($"Média Final: {aluno.MediaFinal:F2}");

        string situacao;

        if (aluno.MediaFinal >= 7 || aluno.MediaFinal < 3)
        {
            situacao = aluno.VerificarSituacao(0);
        }
        else
        {
            Console.Write("\nNota da prova final (recuperação): ");
            double notaRec = double.Parse(Console.ReadLine());
            situacao = aluno.VerificarSituacao(notaRec);
        }

        Console.WriteLine($"\nSituação do aluno: {situacao}");
    }
}