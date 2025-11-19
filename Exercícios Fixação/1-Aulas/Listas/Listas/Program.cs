using System;
using System.Collections.Generic;
internal class Program
{
    private static void Main(string[] args)
    {
        //Inserir elemento na lista Add, Insert
        //Tamanho da lista: Count
        //Encontrar primeiro ou último elementos da lista que satisfaça um predicado: list.Find, list.FindLast
        //Encontrar primeira ou última posição de elemento da lista que satisfaça um predicado: list.FindIndex, list.FindLastIndex
        //Filtrar a lista com base em um predicado: list.FindAll
        //Remover elementos da lista: Remove, RemoveAll, RemoveAt, RemoveRange
        List<string> list = new List<string>();

        list.Add("Maria");
        list.Add("Alex");
        list.Add("Anna");
        list.Add("Harley");
        list.Add("Charlotte <3"); //Add sequential

        list.Insert(2, "Marco"); //Insert into poition
        Console.WriteLine("---List------------------");

        foreach (string item in list)
        {
            Console.WriteLine(item);
        }
        Console.WriteLine("List count: " +  list.Count);

        string s1 = list.Find(x => x[0] == 'H');
        string s2 = list.FindLast(x => x[0] == 'C');

        Console.WriteLine();
        Console.WriteLine("---FirstH----------------");
        Console.WriteLine("First 'H': " + s1);
        Console.WriteLine("---LastC-----------------");
        Console.WriteLine("Last 'C': " + s2);


        Console.WriteLine();
        Console.WriteLine("---FindPosition----------");
        int pos1 = list.FindIndex(x => x[0] == 'M');
        int pos2 = list.FindLastIndex(x => x[0] == 'M');
        Console.WriteLine("First Position " + pos1);
        Console.WriteLine("Last Position " + pos2);

        Console.WriteLine();
        List<string> list2 = list.FindAll(x => x.Length == 5);
        Console.WriteLine("---FindAll-L5------------");
        foreach (string item in list2) {
            Console.WriteLine(item);
        }

        list.Remove("Alex");
        Console.WriteLine();
        Console.WriteLine("---Remove----------------");
        foreach (string item in list) 
        {
            Console.WriteLine(item);
        }

        list.RemoveAll(x => x[0] == 'M');
        Console.WriteLine("---RemoveAll-------------");
        foreach (string item in list)
        {
            Console.WriteLine(item);
        } 
    }
}