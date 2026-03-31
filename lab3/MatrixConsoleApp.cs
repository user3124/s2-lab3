using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab3 {
  public class MatrixConsoleApp {
    private SquareMatrix _matrixA;
    private SquareMatrix _matrixB;

    public void Run() {
      while (true) {
        Console.Clear();
        Console.WriteLine("  [ Матричный калькулятор ]");
        Console.WriteLine("[1] Создать матрицу A");
        Console.WriteLine("[2] Создать матрицу B");
        Console.WriteLine("[3] Показать матрицы");
        Console.WriteLine("[4] Операции");
        Console.WriteLine("[0] Выход");
        Console.Write("Выбор: ");

        string choice = Console.ReadLine();

        switch (choice) {
          case "1":
            _matrixA = CreateMatrix("A");
            break;

          case "2":
            _matrixB = CreateMatrix("B");
            break;

          case "3":
            ShowMatrices();
            break;

          case "4":
            if (_matrixA == null || _matrixB == null) {
              Console.WriteLine("Сначала создайте обе матрицы.");
              Console.ReadKey();
            } else {
              OperationsMenu();
            }
            break;

          case "0":
            return;

          default:
            Console.WriteLine("Неверный ввод");
            Console.ReadKey();
            break;
        }
      }
    }

    private SquareMatrix CreateMatrix(string name) {
      Console.Clear();
      Console.WriteLine($"Создание матрицы {name}");

      int dimension;
      while (true) {
        Console.Write("Введите размер: ");
        if (int.TryParse(Console.ReadLine(), out dimension) && dimension > 0) break;
        Console.WriteLine("Ошибка ввода.");
      }

      SquareMatrix matrix = new SquareMatrix(dimension, true);

      Console.WriteLine($"Матрица {name}:");
      Console.WriteLine(matrix);
      Console.ReadKey();

      return matrix;
    }

    private void ShowMatrices() {
      Console.Clear();

      Console.WriteLine("Matrix A:");
      Console.WriteLine(_matrixA == null ? "Не создана" : _matrixA.ToString());

      Console.WriteLine("Matrix B:");
      Console.WriteLine(_matrixB == null ? "Не создана" : _matrixB.ToString());

      Console.ReadKey();
    }

    private void OperationsMenu() {
      while (true) {
        Console.Clear();
        Console.WriteLine("  [ Операции ]");
        Console.WriteLine("[1] A + B");
        Console.WriteLine("[2] A * B");
        Console.WriteLine("[3] det(A)");
        Console.WriteLine("[4] det(B)");
        Console.WriteLine("[5] inv(A)");
        Console.WriteLine("[6] Сравнение");
        Console.WriteLine("[7] true/false");
        Console.WriteLine("[0] Назад");
        Console.Write("Выбор: ");

        string choice = Console.ReadLine();

        try {
          switch (choice) {
            case "1":
              Console.WriteLine(_matrixA + _matrixB);
              break;

            case "2":
              Console.WriteLine(_matrixA * _matrixB);
              break;

            case "3":
              Console.WriteLine((double)_matrixA);
              break;

            case "4":
              Console.WriteLine((double)_matrixB);
              break;

            case "5":
              Console.WriteLine(_matrixA.Inverse());
              break;

            case "6":
              if (_matrixA > _matrixB) Console.WriteLine("A > B");
              else if (_matrixA < _matrixB) Console.WriteLine("A < B");
              else Console.WriteLine("A == B");
              break;

            case "7":
              if (_matrixA) Console.WriteLine("A true");
              else Console.WriteLine("A false");
              break;

            case "0":
              return;

            default:
              Console.WriteLine("Неверный ввод");
              break;
          }
        } catch (MatrixException exception) {
          Console.WriteLine("Ошибка: " + exception.Message);
        }

        Console.WriteLine("Нажмите любую клавишу...");
        Console.ReadKey();
      }
    }
  }
}
