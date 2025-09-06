#include <iostream>
using namespace std;

int getHoarBorder(int A[], int sm, int em)
{
	int i = sm - 1, j = em + 1;
	int brd = A[sm], buf;
	while (i < j)
	{
		while (A[--j] < brd);
		while (A[++i] > brd);
		if (i < j)
		{
			buf = A[j];
			A[j] = A[i];
			A[i] = buf;
		};
	}
	return j;
}
int* sortHoar(int A[], int sm, int em)
{
	if (sm < em)
	{
		int hb = getHoarBorder(A, sm, em);
		sortHoar(A, sm, hb);
		sortHoar(A, hb + 1, em);
	}
	return A;
};


void bubbleSort(int a[], int n)
{
	int i, j, t;
	for (i = 1; i < n; i++)
		for (j = n - 1; j >= i; j--)
			if (a[j - 1] < a[j])
			{
				t = a[j - 1];
				a[j - 1] = a[j];
				a[j] = t;
			}
}

int main() {
	setlocale(LC_CTYPE, "Rus");
	int sizeA = 0, maxA = 0, indMax;
	cout << "Введите размер массива А: "; cin >> sizeA;
	int* A = new int[sizeA];
	for (int i = 0; i < sizeA; i++) {
		cout << "Введите " << i << "-й элемент массива А: "; cin >> A[i];
		if (A[i] > maxA) {
			maxA = A[i];
			indMax = i;
		}
	}
	int* B = new int[sizeA / 2];
	int sizeB = 0;
	for (int i = indMax + 1; i < sizeA; i++) {
		if (i % 2 == 0) {
			B[sizeB] = A[i];
			sizeB++;
		}
	}
	//bubbleSort(B, sizeB);
	sortHoar(B, 0, sizeB - 1);
	for (int i = 0; i < sizeB; i++) {
		cout << B[i] << ' ';
	}
	delete[] A;
	delete[] B;
	return 0;
}
