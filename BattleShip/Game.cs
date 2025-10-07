using System.Net.Quic;
using System.Xml.Linq;

namespace BattleShip;

public sealed class Game
{

    private  Board _playerBoard;
    private Board _machineBoard;
    public void Start()
    {
        GameState userChoice;
        do
        {
            PrintMenu();
            userChoice = ValidateInput();
            switch (userChoice)
            {
                case GameState.Quit:
                    Quit();
                    break;
                case GameState.New:
                    New();
                    break;
                case GameState.Load:
                    Load();
                    break;
                case GameState.Save:
                    Save();
                    break;
                default:
                    Menu();
                    break;
            }
        } while (userChoice == GameState.Menu);
    }

    public void Quit()
    {
        Console.WriteLine("Выход");
    }

    public void New()
    {
        _playerBoard = new Board(false);
        _machineBoard = new Board(true);
        PrintBoard();
    }

    private void PrintBoard()
    {
        Console.WriteLine("Ваша доска");
        _playerBoard.Print();
        Console.WriteLine("Доска вашего компьютера");
        _machineBoard.Print();
    }

    public void Save()
    {
        Console.WriteLine("Save");
    }
    public void Load()
    {
        Console.WriteLine("Load");
    }

    public void Menu()
    {
        Console.WriteLine("Menu");
    }
    

    private GameState ValidateInput()
    {
        string userInput = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(userInput)
            || !int.TryParse(userInput, out int userChoice)
            || userChoice < (int)GameState.Quit
            || userChoice > (int)GameState.Save)
        {
            Console.WriteLine("Неправильный ввод! Введите число от 0 до 3.");
            return GameState.Menu;
        }

        Console.WriteLine("Вы молодец!");
        return (GameState)userChoice;
    }
    private void PrintMenu()
    {
        Console.WriteLine("1. Новая игра");
        Console.WriteLine("2. Загрузить игру");
        Console.WriteLine("3. Сохранить игру");
        Console.WriteLine("0. Выход");
        Console.WriteLine("Ваш выбор");
    }

}