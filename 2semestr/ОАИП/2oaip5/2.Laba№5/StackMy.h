#pragma once
struct Stack {
	int data;
	Stack* next;
};
void push(int x, Stack*& myStk);
void show(Stack*& myStk);
void clear(Stack*& myStk);
void toFile(Stack*& myStk);
void fromFile(Stack*& myStk);
int repeatedTimes(Stack*& myStk);
