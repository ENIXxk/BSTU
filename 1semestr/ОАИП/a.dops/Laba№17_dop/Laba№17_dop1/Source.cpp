//6 var
#include <iostream>
using namespace std;

void Fill_Array(int* arr, int size) {
    srand(time(NULL));

    for (int i = 0; i < size; ++i) {
        arr[i] = rand() % 100 - 50;
    }
}

void Fill_Matrix(int** matrix, int matrixRows, int matrixCols) {
    srand(time(NULL) + 1);

    for (int i = 0; i < matrixRows; ++i) {
        for (int j = 0; j < matrixCols; ++j) {
            matrix[i][j] = (rand() % 11) - 3;
        }
    }
}

void MinMax_Sum(const int* arr, int size, int& minSum, int& maxSum) {
    if (size <= 0) {
        cout << "Массив пуст." << endl;
        return;
    }

    minSum = arr[0];
    maxSum = arr[0];

    for (int i = 1; i < size; ++i) {
        if (arr[i] < minSum) {
            minSum = arr[i];
        }
        else if (arr[i] > maxSum) {
            maxSum = arr[i];
        }
    }

    cout << "Сумма минимального и максимального элементов массива: " << minSum + maxSum << endl;
}

void processMatrix(int** matrix, int rows, int cols) {
    bool Zero_in_row = true;

    for (int i = 0; i < rows; ++i) {
        bool hasZero = false;

        for (int j = 0; j < cols; ++j) {
            if (matrix[i][j] == 0) {
                hasZero = true;
                break;
            }
        }

        if (!hasZero) {
            Zero_in_row = false;
            break;
        }
    }

    if (!Zero_in_row) {
        cout << "Не все строки матрицы содержат хотя бы один нулевой элемент." << endl;

        for (int i = 0; i < rows; ++i) {
            for (int j = 0; j < cols; ++j) {
                if (matrix[i][j] < 0) {
                    matrix[i][j] = 0;
                }
            }
        }
    }
    else {
        cout << "Все строки матрицы содержат хотя бы один нулевой элемент." << endl;
    }
}

int main() {
    setlocale(LC_ALL, "rus");
    const int arraySize = 10;
    int* array = new int[arraySize];
    cout << "Первое задание" << endl << endl;
    Fill_Array(array, arraySize);
    cout << "Исходный массив: ";
    for (int i = 0; i < arraySize; ++i) {
        cout << array[i] << " ";
    }
    cout << endl;
    int minSum, maxSum;
    MinMax_Sum(array, arraySize, minSum, maxSum);
    delete[] array;

    const int matrixRows = 4;
    const int matrixCols = 4;
    int** matrix = new int* [matrixRows];
    for (int i = 0; i < matrixRows; ++i) {
        matrix[i] = new int[matrixCols];
    }
    
    cout << endl << "Второе задание" << endl << endl;
    Fill_Matrix(matrix, matrixRows, matrixCols);
    cout << "Исходная матрица:" << endl;
    for (int i = 0; i < matrixRows; ++i) {
        for (int j = 0; j < matrixCols; ++j) {
            cout << matrix[i][j] << " ";
        }
        cout << endl;
    }

    processMatrix(matrix, matrixRows, matrixCols);

    cout << "Полученная матрица:" << endl;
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