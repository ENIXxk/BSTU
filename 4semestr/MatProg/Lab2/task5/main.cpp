#include <iostream>
#include "Combi.h"
#include "Knapsack.h"

int main() {
    setlocale(LC_ALL, "rus");

    int V = 300;
    int v[] = { 25, 300, 150, 200 }; // размеры предметов  
    int c[] = { 25, 10, 45, 30 };    // стоимости предметов
    const int NN = sizeof(v) / sizeof(v[0]); // Количество предметов

    short m[NN] = { 0 };  // массив для хранения решения

    int maxcc = knapsack_s(V, NN, v, c, m);

    std::cout << "\n-------- Задача о рюкзаке --------- ";
    std::cout << "\n- количество предметов : " << NN;
    std::cout << "\n- вместимость рюкзака  : " << V;
    std::cout << "\n- размеры предметов    : ";
    for (int i = 0; i < NN; i++) std::cout << v[i] << " ";
    std::cout << "\n- стоимости предметов  : ";
    for (int i = 0; i < NN; i++) std::cout << c[i] << " ";
    std::cout << "\n- оптимальная стоимость рюкзака: " << maxcc;

    int s = 0;
    for (int i = 0; i < NN; i++) s += m[i] * v[i];
    std::cout << "\n- вес рюкзака: " << s;

    std::cout << "\n- выбраны предметы: ";
    for (int i = 0; i < NN; i++) std::cout << " " << m[i];
    std::cout << "\n\n";

    system("pause");
    return 0;
}
