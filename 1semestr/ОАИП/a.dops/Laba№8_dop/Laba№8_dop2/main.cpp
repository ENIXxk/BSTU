#include <iostream>
using namespace std;
void main(){
    setlocale(LC_ALL, "RUS");
    int n = 8, x;
    int flag = -1;
    for (int i = 0; i < n; i++)
    {
        cout << "Введите число: ";
        cin >> x;
        if (x < 0) {
           flag  = i;

        }
    }
    if (flag != -1) {
        cout << "Последний отрицательный элемент: " << flag + 1 << endl;
    }
    else {
        cout << "В последовательности нет отрицательных элементов";
    }
   
}