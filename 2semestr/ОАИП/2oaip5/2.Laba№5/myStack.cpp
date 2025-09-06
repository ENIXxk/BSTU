#include <iostream>
#include <fstream>
#include "StackMy.h"
using namespace std;
void push(int x, Stack*& myStk) //Добавление элемента х в стек
{
	Stack* e = new Stack;
	e->data = x;
	e->next = myStk;
	myStk = e; 
}

void clear(Stack*& myStk) {
	while (myStk != nullptr) {
		Stack* temp = myStk;
		myStk = myStk->next;
		delete temp;
	}
}

void toFile(Stack*& myStk) //Запись в файл
{
	Stack* e = myStk;
	ofstream frm("mStack.txt");
	if (frm.fail())
	{
		cout << "\n Ошибка открытия файла";
		exit(1);
	}
	while (e)
	{
		frm << e->data << " ";
		e = e->next;
	}
	frm.close();
	cout << "Стек записан в файл mStack.txt\n";
}

void fromFile(Stack*& myStk) //Считывание из файла
{
	int buf;
	ifstream frm("mStack.txt");
	if (frm.fail())
	{
		cout << "\n Ошибка открытия файла";
		exit(1);
	}
	while (frm >> buf)
	{
		push(buf, myStk);
	}
	frm.close();
	cout << "\nСтек считан из файла mStack.txt\n\n";
}



void show(Stack*& myStk) //Вывод стека с очисткой
{
	Stack* e = myStk;
	if (e == NULL)
		cout << "Стек пуст!" << endl;
	while (e != NULL) {
		cout << e->data << " ";
		e = e->next;
	}
	cout << endl;
}

int repeatedTimes(Stack*& myStk) {
	Stack* f = myStk;
	int counter = 0;
	while (f != NULL) {
		int temp = f->data;
		Stack* e = f->next;
		while (e != NULL) {
			if (temp == e->data){counter++;break;}
			e = e->next;
		}
		f = f->next;

	}
	return(counter);
}
