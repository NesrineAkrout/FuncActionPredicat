using System;
using System.Collections.Generic;

namespace DemoDelegues
{
    // 1️⃣ Définition d’un délégué personnalisé
    public delegate int Operation(int x, int y);

    class Program
    {
        static void Main()
        {
            Console.WriteLine("=== DÉMONSTRATION DES DÉLÉGUÉS EN C# ===\n");

            // ──────────────────────────────────────────────────────────────
            // 1️⃣ Exemple : délégué personnalisé
            // ──────────────────────────────────────────────────────────────
            Console.WriteLine("1️⃣ Délégué personnalisé");

            // Un délégué est comme une variable qui peut stocker une méthode
            Operation addition = Addition;
            Operation multiplication = Multiplication;

            Console.WriteLine($"Addition(5, 3) = {addition(5, 3)}");           // 8
            Console.WriteLine($"Multiplication(5, 3) = {multiplication(5, 3)}"); // 15
            Console.WriteLine();

            // ──────────────────────────────────────────────────────────────
            // 2️⃣ Exemple : Func<T1, T2, TResult>
            // ──────────────────────────────────────────────────────────────
            Console.WriteLine("2️⃣ Func<T, TResult>");

            // Func représente une fonction qui retourne une valeur
            // Ici : deux entiers en entrée, un entier en sortie
            Func<int, int, int> soustraction = (a, b) => a - b;
            Console.WriteLine($"Soustraction(10, 4) = {soustraction(10, 4)}"); // 6

            // Exemple avec une chaîne de caractères
            Func<string, int> longueurTexte = s => s.Length;
            Console.WriteLine($"Longueur du mot 'Bonjour' = {longueurTexte("Bonjour")}");
            Console.WriteLine();

            // ──────────────────────────────────────────────────────────────
            // 3️⃣ Exemple : Action<T>
            // ──────────────────────────────────────────────────────────────
            Console.WriteLine("3️⃣ Action<T>");

            // Action exécute une méthode SANS valeur de retour (void)
            Action<string> afficherMessage = msg => Console.WriteLine("Message : " + msg);
            afficherMessage("Bienvenue les étudiants !");

            Action<int, int> afficherSomme = (a, b) =>
                Console.WriteLine($"Somme de {a} et {b} = {a + b}");
            afficherSomme(7, 5);
            Console.WriteLine();

            // ──────────────────────────────────────────────────────────────
            // 4️⃣ Exemple : Predicate<T>
            // ──────────────────────────────────────────────────────────────
            Console.WriteLine("4️⃣ Predicate<T>");

            // Predicate représente une fonction qui retourne un booléen
            Predicate<int> estPair = n => n % 2 == 0;
            Console.WriteLine($"4 est pair ? {estPair(4)}");  // true
            Console.WriteLine($"7 est pair ? {estPair(7)}");  // false

            // Exemple pratique avec une liste
            List<string> noms = new List<string> { "Ali", "Nesrine", "Mourad", "Amira" };
            Predicate<string> commenceParA = nom => nom.StartsWith("A");
            List<string> resultat = noms.FindAll(commenceParA);

            Console.WriteLine("\nNoms commençant par 'A' :");
            resultat.ForEach(Console.WriteLine);
            Console.WriteLine();

            // ──────────────────────────────────────────────────────────────
            // 5️⃣ Exemple combiné : utilisation ensemble
            // ──────────────────────────────────────────────────────────────
            Console.WriteLine("5️⃣ Exemple combiné : Func + Action + Predicate\n");

            // Liste de nombres
            List<int> nombres = new List<int> { -2, -1, 0, 3, 5, 8, 10 };

            // Func : calcule le carré d’un nombre
            Func<int, int> carre = n => n * n;

            // Predicate : teste si un nombre est positif
            Predicate<int> estPositif = n => n > 0;

            // Action : affiche un résultat
            Action<int> afficher = n => Console.WriteLine($"Nombre : {n}, Carré : {carre(n)}");

            // Utilisation combinée
            List<int> positifs = nombres.FindAll(estPositif);
            Console.WriteLine("Nombres positifs et leur carré :");
            positifs.ForEach(afficher);
        }

        // Méthodes utilisées pour le délégué personnalisé
        static int Addition(int a, int b) => a + b;
        static int Multiplication(int a, int b) => a * b;
    }
}
