using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Laba4_DZ_Nazarenko
{
    internal class Program
    {
        static void Main(string[] args)
        {

            //Задание 1
            //string[] items = { "sword", "shield", "potion", "sword", "potion", "potion" };
            //Console.WriteLine("Массив предметов:");
            //foreach (var item in items)
            //{
            //    Console.WriteLine(item);
            //}
            ////zadanie2
            //int[] scores = { 10, 20, 15, 30, 25 };
            //int tot = 0;
            //foreach (int score in scores) {
            //    tot += score;
            //}
            //Console.WriteLine($"Общее количество очков: {tot}");
            ////zadanie3
            //int[] number = { 1, 3, 7, 2, 5 };
            //int max = number[0];
            //foreach (int num in number) {
            //    if (num > max)
            //        max = num;
            //}
            //Console.WriteLine($"Максимальный элемент: {max}");
            ////zadanie4
            //int[] a = { 1, 2, 3, 4, 5 };
            //int b = 0;
            //int c = 0;

            //foreach (int num in a) {
            //    if (num % 2 == 0)
            //        b++;
            //    else
            //        c++;
            //}
            //Console.WriteLine($"{b} четных и {c} нечетных");
            ////zadanie5
            //int[] times = { 120, 95, 110, 105, 100 };
            //int minTime = times[0];
            //foreach (int time in times) {
            //    if (time < minTime)
            //        minTime = time;
            //}
            //Console.WriteLine($"Самое быстрое время: {minTime} секунд");
            ////zadanie6
            //string[] results = { "win", "loss", "win", "win", "loss" };
            //int wins = 0;
            //int lose = 0;

            //foreach (string result in results) {
            //    if (result == "win")
            //        wins++;
            //    else if (result == "loss")
            //        lose++;
            //}
            //Console.WriteLine($"{wins} побед и {lose} поражений");
            ////zadanie7
            //int[] scor = { 15, 20, 25, 30, 10 };
            //int sum = 0;
            //foreach (int score in scor) {
            //    sum += score;
            //}
            //double g = (double)sum / scor.Length;
            //Console.WriteLine($"Среднее количество очков: {g}");
            ////zadanie8
            //string[] inventory = { "Меч", "Ласточка", "Бомба", "Зелье Гром", "Ласточка" };

            //for (int i = 0; i < inventory.Length; i++) {
            //    if (inventory[i] == "Ласточка")
            //        inventory[i] = "Кошка";
            //}

            //Console.WriteLine("Инвентарь после замены:");
            //foreach (var item in inventory) {
            //    Console.WriteLine(item);
            //}
            ////zadanie9
            //string[] companion = { "Garrus", "Tali", "Mordin", "Grunt", "Jack" };
            //string[] role = { "Лидер команды", "Техник", "Биотик", "Солдат", "Поддержка" };

            //for (int i = 0; i < companion.Length; i++) {
            //    Console.WriteLine($"{role[i]}: {companion[i]}");
            //}

            //Массивы

            // int[] nums2 = new int[4] { 1, 2, 3, 5 };
            // int[] nums3 = new int[] { 1, 2, 3, 5 };
            // int[] nums4 = new[] { 1, 2, 3, 5 };
            // int[] nums5 = { 1, 2, 3, 5 };
            // int[] nums6 = [1, 2, 3, 5];

            // int[] numbers1 = [1, 2, 3, 5];
            // foreach (int i in numbers1)
            // {
            //     Console.WriteLine(i);
            // }
            // for (int i = 0; i < numbers1.Length; i++)
            // {
            //     numbers1[i] = numbers1[i] * 2;
            //     Console.WriteLine(numbers1[i]);
            // }    
            //Многомерные массивы

            // object[] student = ["Иван", "Игорь", 4, 4.6, "с"];
            // student[4] = 4;
            // dynamic[] student2 = ["Иван", "Игорь", 4, 4.6, "с"];
            // student2[4] = 4;
            // Console.WriteLine(student[4].GetType());
            // Console.WriteLine(student2[4].GetType());

            //задачи на массивы
            // int[] numbe = [-1,-2,-3,4,5,-6,0,
            // 43,56,-34,12,45,-102,76,-45,96,
            // -4,-3,5,76,-6,-8,2,0,5,-9];
            // int result = 0;
            // foreach (int numbe in numbe)
            // {
            //     if (numbe > 0)
            //         result++;
            // }
            // Console.WriteLine($"Число элементов больше нуля: {result}");        
            // int[] number = [-1,-2,-3,4,5,-6,0,
            //  43,56,-34,12,45,-102,76,-45,96,
            //  -4,-3,5,76,-6,-8,2,0,5,-9];
            // int n = number.Length;
            // int k = n / 2;
            // int temp;
            // for (int i = 0; i < k; i++);
            // {
            //     temp = number[i];
            //     number[i] = number[n - i - 1];
            //     number[n - i - 1] = temp;
            // }
            // foreach (int i in number)
            // {
            //     Console.Write($"{i}\t");

            // }

            // List<string> student = ["Билли", "Игорь", "Степан"];
            // string firststudent = student[0];
            // Console.WriteLine(firststudent);
            // student[0] = "Богдан";
            // Console.WriteLine(student[0]);

            // List<string> student = ["Билли", "Игорь", "Степан"];
            // Console.WriteLine(student.Count);

            // List<string> student = ["Билли", "Игорь", "Степан"];
            // student.Add("Van");
            // student.AddRange(["Антон", "Денис"]);
            // student.Insert(1, "Кирилл");
            // student.InsertRange(1, ["Mike", "Kate"]);

            // student.Insert(7, "Михаил");
            // foreach (var person in student);
            // {
            //     Console.WriteLine(person);
            // }
            //var people = new List<string>() { "Eugene", "Mike", "Kate", "Tom", "Bob", "Sam", "Tom", "Alice" };
            //people.RemoveAt(1);
            //people.Remove("Tom");
            //people.RemoveRange(1, 2);
            //people.Clear();
        }
    }
}
