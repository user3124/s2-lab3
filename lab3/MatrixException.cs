using System;

namespace lab3 {
  // Базовое исключение
  public class MatrixException : Exception {
    public MatrixException(string message) : base(message) { }
  }

  // Несовпадение размеров матриц
  public class MatrixSizeMismatchException : MatrixException {
    public MatrixSizeMismatchException(string message) : base(message) { }
  }

  // Матрица необратима
  public class MatrixNotInvertibleException : MatrixException {
    public MatrixNotInvertibleException(string message) : base(message) { }
  }
}
