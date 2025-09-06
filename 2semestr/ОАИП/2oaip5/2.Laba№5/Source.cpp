#include <iostream>
#include "StackMy.h"
using namespace std;

int main() {
	setlocale(LC_ALL, "rus");
	int choice;
	Stack* firstStack = new Stack;
	firstStack = NULL;
	do {
		cout << "Выберите команду:" << endl;
		cout << "1 - Добавление элемента в стек" << endl;
		cout << "2 - Запись в файл" << endl;
		cout << "3 - Чтение из файла" << endl;
		cout << "4 - Вывод стека" << endl;
		cout << "5 - Количество повторяющихя элементов" << endl;
		cout << "6 - Очистка стека" << endl;
		cout << "7 - Выход" << endl;
		cin >> choice;
		switch (choice)
		{
		case 1: {
			int x;
			cout << "Введите элемент: " << endl;
			cin >> x;
			push(x, firstStack);
			break; }
		case 2: { toFile(firstStack);
			break; }
		case 3:{ fromFile(firstStack);
			break;
		}
		case 4: { cout << "Весь стек: " << endl;
			show(firstStack); break; }
		case 5: {cout << "Результат: " << repeatedTimes(firstStack) << endl;
			break;  }
		case 6: {clear(firstStack);
			cout << "Очищено." << endl;
			break;
		}
		case 7: { return 0;
			break; }
		}
	} while (choice != 7);

}