#include <iostream>
#include <cstdio>
#include <windows.h>
using namespace std;
void matrix();
void sent(char sentenc[99]);
int main() {
	SetConsoleCP(1251);
	SetConsoleOutputCP(1251);
	char sentence[99];
	int choice, counter = 0;
	bool fl = false;
	cout << "¬ыберите вариант работы (1 - работа с матрицей, 2 - работа с предложением, 3 - завершение.)" << endl;
	cin >> choice;
	cin.ignore();
	switch (choice)
	{
	case 1: matrix();
		break;
	case 2:
		puts("¬ведите предожение: ");
		gets_s(sentence);
		sent(sentence);
		break;
	}
	return 0;
}

// // // // // // // // // // // // // // // // // // // // // // // // // // // // // // //

void matrix(){
	int **mas, row, col, a, b, flag_a, flag_b, pointer;
	cout << "¬ведите число a "; cin >> a;
	cout << "¬ведите число b "; cin >> b;
	cout << "¬ведите количество строк( <= 12): "; cin >> row;
	cout << endl;
	cout << "¬ведите количество столбцов( <= 8): "; cin >> col;
	mas = new int*[row];
	for (int i = 0; i < row; i++) {
		mas[i] = new int[col];
	}
	for (int j = 0; j < row; j++){
		cout << "¬ведите элементы " << j + 1 << "-й строки" << endl;
		for (int k = 0; k < col; k++) {
			cout << "¬ведите " << k  + 1<< "-й элемент: "; cin >> *(*(mas + j) + k);
			if (*(*(mas + j) + k) == a) {
				flag_a = j;
			}
			if (*(*(mas + j) + k) == b) {
				flag_b = j;
			}
		}
	}
	for (int i = 0; i < col; i++) {
		pointer = *(*(mas + flag_a) + i);
		*(*(mas + flag_a) + i) = *(*(mas + flag_b) + i);
		*(*(mas + flag_b) + i) = pointer;
	}
	for (int i = 0; i < row; i++) {
		for (int j = 0; j < col; j++) {
			cout << *(*(mas + i) + j) << ' ';
		}
		cout << endl;
		delete mas[i];
	}
	delete[] mas;
}

// // // // // // // // // // // // // // // // // // // // // // // // // // // // // // //

void sent(char sentenc[99]) {
	//cout << sentenc;
	//cout << strlen(sentenc);
    int wordStart = 0;
	sentenc[strlen(sentenc)] = ' ';
    for (int i = 0; i < strlen(sentenc); i++) {
        if (sentenc[i] == ' ') {
            if (sentenc[i - 2] == 'а' && sentenc[i - 1] == '€') {
                for (int j = wordStart; j < i; j++) {
                    cout << sentenc[j];
                }
                cout << endl;
            }
            wordStart = i + 1;
        }
    }
}

