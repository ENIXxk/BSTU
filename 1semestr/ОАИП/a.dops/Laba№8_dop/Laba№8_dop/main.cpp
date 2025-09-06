#include <iostream>
using namespace std;
int main()
{
	setlocale(LC_ALL, "RUS");
	int n, x, summa = 0;
	cout << "Размер последовательности: "; cin >> n;
	for (int a = 0; a < n; a++)
	{
		cout << "Введите x = ";
		cin >> x;
		if (x % 2 == 0)
		{
			summa += x;
		}
	}
	cout << "Сумма чётных элементов = " << summa;
	return (0);
}