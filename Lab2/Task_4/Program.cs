using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== Prototype Pattern Demonstration ===\n");

        Virus grandParent = new Virus("Alpha", "Corona", 0.02, 5);
        Virus parent1 = new Virus("Beta", "Corona", 0.015, 3);
        Virus parent2 = new Virus("Gamma", "Corona", 0.017, 2);
        Virus child1 = new Virus("Delta", "Corona", 0.012, 1);
        Virus child2 = new Virus("Epsilon", "Corona", 0.011, 1);

        parent1.Children.Add(child1);
        parent2.Children.Add(child2);
        grandParent.Children.Add(parent1);
        grandParent.Children.Add(parent2);

        Console.WriteLine("Original virus family:");
        grandParent.Print();

        Virus clonedFamily = (Virus)grandParent.Clone();

        Console.WriteLine("\nCloned virus family:");
        clonedFamily.Print();

        Console.WriteLine("\n=== End of Demonstration ===");
    }
}
