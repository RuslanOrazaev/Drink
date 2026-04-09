using Drink.Action;
using Drink.Actions;
using Drink.Classes;
using Drink.Ingredients;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Drink
{
    public class DrinkManager
    {
        private readonly List<Drink> _drinks = new List<Drink>();

        public void Run()
        {
            while (true)
            {
                Console.WriteLine("\n--- Меню ---");
                Console.WriteLine("1. Добавить напиток");
                Console.WriteLine("2. Показать все напитки");
                Console.WriteLine("3. Удалить напиток");
                Console.WriteLine("4. Показать рецепт напитка");
                Console.WriteLine("5. Сделать напиток");
                Console.WriteLine("6. Добавить ингредиент/действие в напиток");
                Console.WriteLine("7. Удалить ингредиент/действие из напитка");
                Console.WriteLine("0. Выход");
                Console.Write("Выберите действие: ");
                var choice = Console.ReadLine();

                switch (choice)
                {
                    case "1": CreateDrink(); break;
                    case "2": ListDrinks(); break;
                    case "3": DeleteDrink(); break;
                    case "4": ShowRecipe(); break;
                    case "5": MakeDrink(); break;
                    case "6": AddElementToDrink(); break;
                    case "7": RemoveElementFromDrink(); break;
                    case "0": return;
                    default: Console.WriteLine("Неверный выбор!"); break;
                }
            }
        }

        private void CreateDrink()
        {
            Console.Write("Введите название напитка: ");
            var name = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(name))
            {
                Console.WriteLine("Название не может быть пустым.");
                return;
            }
           // Console.WriteLine("Создаем корневое(последнее) действие (добавить/вскипятить/перемешать - для напитков " +
             //   "/высыпать/взбить - для мороженных):");
            var root = CreateAction();
            _drinks.Add(new Drink(name
                , root));
            Console.WriteLine($"Напиток {name} добавлен!");
        }

        private DrinkAction CreateAction()
        {
            Console.Write("Выберите действие (Добавить/Варить/Молоть/Перемешать/Высыпать/Взбить): ");
            var input = Console.ReadLine()?.ToLower().Trim() ?? "";

            DrinkAction action;
            switch (input)
            {
                case "добавить":
                    action = new AddIngredient();
                    break;
                case "варить":
                    action = new Boil();
                    break;
                case "молоть":
                    action = new Grind();
                    break;
                case "перемешать":
                    action = new Mix();
                    break;
                case "высыпать":
                    action = new Spill();
                    break;
                case "взбить":
                    action = new Whip();
                    break;
                default:
                    Console.WriteLine("Неверное действие!");
                    return CreateAction(); // retry
            }

            while (true)
            {
                Console.Write("Введите: ингредиент / действие / закончить: ");
                var elem = Console.ReadLine()?.ToLower().Trim() ?? "";

                if (elem == "ингредиент")
                {
                    Console.Write("Введите ингредиент (вода/молоко/сироп/лед/кофейные зерна): ");
                    var ingName = Console.ReadLine()?.ToLower().Trim() ?? "";

                    switch (ingName)
                    {
                        case "вода":
                            action.Add(new Water(100));
                            break;
                        case "молоко":
                            action.Add(new Milk(100));
                            break;
                        case "сироп":
                            action.Add(new Syrup(10));
                            break;
                        case "лед":
                            action.Add(new Ice(40));
                            break;
                        case "кофейные зерна":
                            action.Add(new CoffeeBean(20));
                            break;
                        default:
                            Console.WriteLine("Неверный ингредиент!");
                            break;
                    }
                }
                else if (elem == "действие")
                {
                    var subAction = CreateAction();
                    action.Add(subAction);
                }
                else if (elem == "закончить")
                {
                    return action; 
                }
                else
                {
                    Console.WriteLine("Неверный ввод.");
                }
            }
        }

        private void ListDrinks()
        {
            if (!_drinks.Any())
            {
                Console.WriteLine("Список напитков пуст.");
                return;
            }
            for (int i = 0; i < _drinks.Count; i++)
                Console.WriteLine($"{i + 1}. {_drinks[i].Name}");
        }

        private void DeleteDrink()
        {
            ListDrinks();
            Console.Write("Введите номер напитка для удаления: ");
            if (int.TryParse(Console.ReadLine(), out int num) && num > 0 && num <= _drinks.Count)
            {
                var removed = _drinks[num - 1];
                _drinks.RemoveAt(num - 1);
                Console.WriteLine($"Напиток {removed.Name} удален.");
            }
            else Console.WriteLine("Неверный номер.");
        }

        private void ShowRecipe()
        {
            ListDrinks();
            Console.Write("Введите номер напитка для показа рецепта: ");
            if (int.TryParse(Console.ReadLine(), out int num) && num > 0 && num <= _drinks.Count)
                _drinks[num - 1].ShowRecipe();
            else Console.WriteLine("Неверный номер.");
        }

        private void MakeDrink()
        {
            ListDrinks();
            Console.Write("Введите номер напитка для приготовления: ");
            if (int.TryParse(Console.ReadLine(), out int num) && num > 0 && num <= _drinks.Count)
                _drinks[num - 1].Make();
            else Console.WriteLine("Неверный номер.");
        }

        private void AddElementToDrink()
        {
            ListDrinks();
            Console.Write("Введите номер напитка: ");
            if (!int.TryParse(Console.ReadLine(), out int num) || num <= 0 || num > _drinks.Count)
            {
                Console.WriteLine("Неверный номер.");
                return;
            }
            var drink = _drinks[num - 1];
            //
            Console.Write("Введите: ингредиент / действие / закончить: ");
            var type = Console.ReadLine()?.ToLower().Trim() ?? "";

            if (type == "ингредиент")
            {

                Console.Write("Введите ингредиент (вода/молоко/сироп/лед/кофейные зерна): ");
                var name = Console.ReadLine()?.ToLower().Trim() ?? "";

                switch (name)
                {
                    case "вода":
                        drink.RootAction.Add(new Water(100));
                        break;
                    case "молоко":
                        drink.RootAction.Add(new Milk(100));
                        break;
                    case "сироп":
                        drink.RootAction.Add(new Syrup(10));
                        break;
                    case "лед":
                        drink.RootAction.Add(new Ice(50));
                        break;
                    case "кофейные зерна":
                        drink.RootAction.Add(new CoffeeBean(20));
                        break;
                    default:
                        Console.WriteLine("Неверный ингредиент!");
                        return; // или просто break, если внутри метода
                }

                Console.WriteLine($"Ингредиент {name} добавлен в {drink.Name}");
            }
            else if (type == "действие")
            {
                Console.Write("Введите действие (добавить/варить/молоть/перемешать/высыпать/взбить): ");
                var input = Console.ReadLine()?.ToLower().Trim() ?? "";

                DrinkAction action;
                switch (input)
                {
                    case "добавить":
                        action = new AddIngredient();
                        break;
                    case "варить":
                        action = new Boil();
                        break;
                    case "молоть":
                        action = new Grind();
                        break;
                    case "перемешать":
                        action = new Mix();
                        break;
                    case "высыпать":
                        action = new Spill();
                        break;
                    case "взбить":
                        action = new Whip();
                        break;
                    default:
                        Console.WriteLine("Неверное действие!");
                        return; // или break
                }

                drink.RootAction.Add(action);
                Console.WriteLine($"Действие {input} добавлено в {drink.Name}");
            }
            else if (type == "закончить")
                return;
            else
            {
                Console.WriteLine("Неверный выбор! Введите 'ингредиент' или 'действие'.");
            }
        }

        private void RemoveElementFromDrink()
        {
            ListDrinks();
            Console.Write("Введите номер напитка: ");
            if (!int.TryParse(Console.ReadLine(), out int num) || num <= 0 || num > _drinks.Count)
            {
                Console.WriteLine("Неверный номер.");
                return;
            }
            var drink = _drinks[num - 1];

            var ingredients = drink.RootAction.GetAllIngredients();
            if (!ingredients.Any())
            {
                Console.WriteLine("В напитке нет ингредиентов для удаления.");
                return;
            }

            Console.WriteLine("Ингредиенты:");
            for (int i = 0; i < ingredients.Count; i++)
            {
                if (ingredients[i] is DrinkIngredients ing)
                    Console.WriteLine($"{i + 1}. {ing.Name}");
            }

            Console.Write("Введите номер ингредиента для удаления: ");
            if (int.TryParse(Console.ReadLine(), out int ingNum) && ingNum > 0 && ingNum <= ingredients.Count)
            {
                if (ingredients[ingNum - 1] is DrinkIngredients toRemove)
                {
                    drink.RootAction.Remove(toRemove);
                    Console.WriteLine($"Ингредиент {toRemove.Name} удален из {drink.Name}");
                }
                else
                {
                    Console.WriteLine("Выбранный элемент не является ингредиентом.");
                }
            }
            else
            {
                Console.WriteLine("Неверный номер.");
            }
        }
    }
}
