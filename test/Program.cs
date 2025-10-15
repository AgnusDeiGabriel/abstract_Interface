using System;
abstract class Machin
{
    public string Nom { get; set; }
    public Machin(string nom)
    {
        Nom = nom;
    }
    public abstract void Deplase();
}
interface IFegaz
{
    void Fegaz();
}
class Voiture : Machin, IFegaz
{
    public Voiture(string nom) : base(nom) { }
    public override void Deplase()
    {
        System.Console.WriteLine($"{Nom} ap deplase");
    }
    public void Fegaz()
    {
        System.Console.WriteLine($"{Nom} tap fe gaz nan ponp lan.");
    }

}
class Avion : Machin, IFegaz
{
    public Avion(string nom) : base(nom) { }
    public override void Deplase()
    {
        System.Console.WriteLine($"{Nom} ap pran vol.");
    }
    public void Fegaz()
    {
        System.Console.WriteLine($"{Nom} bliye fe gaz");
    }

}
class Program
{
    static void Main()
    {
        Voiture v1 = new Voiture("TOYOTA");
        Avion a1 = new Avion("Emirates Fly");
        v1.Deplase();
        v1.Fegaz();
        a1.Deplase();
        a1.Fegaz();
        System.Console.WriteLine("Avion an pral fe crash paskel bliye fe gaz.");
    }
}