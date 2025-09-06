#include<iostream>
using namespace std;

void main()
{
    setlocale(LC_ALL, "Rus");
    int counter = 0;
    int arr[20];
    for (int i = 0; i < 20; i++)
    {
        cout << "Введите " << i << "-тый" << " элемент массива"; cin >> arr[i];

    }
    for (int i = 0; i < 20; i++)
    {
        if ((arr[i] > 0) && (arr[i + 1] < 0) || (arr[i] < 0) && (arr[i + 1] > 0))
            counter++;
    }
    for (int i = 0; i < 20; i++)
    {
        cout << arr[i] << " ";
        if ((i + 1) % 5 == 0)
            cout << endl;
    }
    cout << "Количество чередований: " << counter;
}
