#include <iostream>
using namespace std;

int** createArray(int size) {
    int** array = new int* [size];
    for (int i = 0; i < size; ++i)
        array[i] = new int[size];
    for (int i = 0; i < size; i++) {
        for (int j = 0; j < size; j++) {
            cout << "¬ведите элемент массива [" << i << "][" << j << "]: "; cin >> array[i][j];
        }
    }
    return array;
}
void processArray(int** array, int size) {
    int sum = 0;
    for (int i = 0; i < size; ++i) {
        for (int j = 0; j < i; ++j) {
            sum += *(*(array + i) + j);
        }
    }
    cout << " " << sum << endl;
}

int main() {
    setlocale(LC_ALL, "Rus");
    int size1, size2;
    cout << "¬ведите размер первого масссива: "; cin >> size1;
    int** Array1 = createArray(size1);
    cout << endl << "—умма элементов ниже главной диагонали первого массива: ";
    processArray(Array1, size1);
    cout << endl;
    for (int i = 0; i < size1; ++i) {
        delete[] Array1[i];
    }
    delete[] Array1;
    cout << "¬ведите размер второго массива: "; cin >> size2;
    int** Array2 = createArray(size2);
    cout << "—умма элементов ниже главное диагонали второго массива: ";
    processArray(Array2, size2);
    for (int i = 0; i < size2; i++) {
        delete[] Array2[i];
    }
    delete[] Array2;
    return 0;
}
