//7 var﻿
#include <iostream>
using namespace std;

void Fill_Array(int* arr, int size) {
    srand(time(NULL));

    for (int i = 0; i < size; ++i) {
        arr[i] = rand() % 20;
    }
}

void Fill_Matrix(int** matrix, int rows, int cols) {
    srand(time(NULL));

    for (int i = 0; i < rows; ++i) {
        for (int j = 0; j < cols; ++j) {
            matrix[i][j] = rand() % 200 - 100;
        }
    }
}

int Mult_Array(const int* arr, int startIdx, int endIdx) {
    int product = 1;

    for (int i = startIdx; i <= endIdx; ++i) {
        product *= arr[i];
    }

    return product;
}

double processMatrix(int** matrix, int rows, int cols) {
    bool Neg_Column = false;
    int flag_neg_col;
    double Neg_Column_Average = 0.0;

    for (int j = 0; j < cols; ++j) {
        bool allNegative = true;
        double columnSum = 0.0;
        int counter_of_neg = 0;

        for (int i = 0; i < rows; ++i) {
            if (matrix[i][j] >= 0) {
                allNegative = false;
                break;
            }
            else {
                columnSum += matrix[i][j];
                counter_of_neg++;
                flag_neg_col = j;
            }
        }

        if (allNegative) {
            Neg_Column = true;
            Neg_Column_Average = columnSum / counter_of_neg;
            break;
        }
    }

    if (Neg_Column) {
        cout << "Столбец, все элементы которого отрицательны: " << flag_neg_col + 1 << endl;
        cout << "Среднее арифметическое отрицательных элементов столбца: " << Neg_Column_Average << endl;
    }
    else {
        cout << "Нет столбца, все элементы которого отрицательны." << endl;
    }

    return Neg_Column_Average;
}

void subtractFromMatrix(int** matrix, int rows, int cols, double average) {
    for (int i = 0; i < rows; ++i) {
        for (int j = 0; j < cols; ++j) {
            matrix[i][j] -= abs(average);
        }
    }
}

int main() {
    setlocale(LC_ALL, "rus");
    const int arraySize = 15;
    int* array = new int[arraySize];

    Fill_Array(array, arraySize);
    cout << "Исходный массив: ";
    for (int i = 0; i < arraySize; ++i) {
        cout << array[i] << " ";
    }
    cout << endl;

    int product = Mult_Array(array, 2, 7);
    cout << "Произведение элементов массива с индексами от 2 до 7: " << product << endl;

    delete[] array;

    const int matrixRows = 4;
    const int matrixCols = 4;
    int** matrix = new int* [matrixRows];
    for (int i = 0; i < matrixRows; ++i) {
        matrix[i] = new int[matrixCols];
    }

    Fill_Matrix(matrix, matrixRows, matrixCols);

    cout << "Исходная матрица:" << endl;
    for (int i = 0; i < matrixRows; ++i) {
        for (int j = 0; j < matrixCols; ++j) {
            cout << matrix[i][j] << " ";
        }
        cout << endl;
    }

    double Neg_Column_Average = processMatrix(matrix, matrixRows, matrixCols);
    subtractFromMatrix(matrix, matrixRows, matrixCols, Neg_Column_Average);
    cout << "Полученная матрица после вычитания значения:" << endl;
    for (int i = 0; i < matrixRows; ++i) {
        for (int j = 0; j < matrixCols; ++j) {
            cout << matrix[i][j] << " ";
        }
        cout << endl;
    }

    for (int i = 0; i < matrixRows; ++i) {
        delete[] matrix[i];
    }
    delete[] matrix;

    return 0;
}