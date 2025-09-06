
#include "stdafx.h"
#include <iostream>
#include <iomanip> 
#include "Salesman.h"
#define N 5
#define n 14

using namespace std;


int main()
{
	setlocale(LC_ALL, "rus");

	int d[N][N] = { // 1    2     3     4     5        
					{ INF,  2*n,    21+n,   INF,  n },		//  1
					{ n,    INF,  15+n,   68-n,   84-n },		//  2
					{ 2+n,    3*n,    INF,  86,   49+n },		//  3 
					{ 17+n,   58-n,   4*n,   INF,  3*n },		//  4
					{ 93-n,   66+n,   52,   13+n,   INF } };	//  5

	int r[N];   /// результат 
	int s = salesman(
		N,          /// [in]  кол-во городов 
		(int*)d,    /// [in]  массив [n*n] расстояний 
		r           /// [out] массив [n] маршрут 0 x x x x  

	);

	cout << "\n-- Задача коммивояжера -- ";
	cout << "\n-- количество  городов: " << N;
	cout << "\n-- матрица расстояний : ";

	for (int i = 0; i < N; i++)
	{
		cout << "\n";
		for (int j = 0; j < N; j++)

			if (d[i][j] != INF) cout << setw(3) << d[i][j] << " ";

			else cout << setw(3) << "INF" << " ";
	}

	cout << "\n-- оптимальный маршрут: ";
	for (int i = 0; i < N; i++)
		cout << r[i] + 1 << "-->";

	cout << 1;
	cout << "\n-- длина маршрута     : " << s << "\n";
	system("pause");
	return 0;

}

