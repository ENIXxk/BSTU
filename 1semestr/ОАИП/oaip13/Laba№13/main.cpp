#include <iostream>
#include <stdio.h>
#include <windows.h>
using namespace std;
void main()
{
	SetConsoleCP(1251);
	SetConsoleOutputCP(1251);
	int counter = 0, i1 = 0, i2 = 0;
	char sentence[99], sentence_res[99];
	cout << "Введите предложение: ";
	gets_s(sentence);
	for (int i = 0; i < strlen(sentence) + 1; i++) {
		if ((counter % 2 == 0 || counter == 0) && (sentence[i] == ' ' || sentence[i] == '\0')) {
			counter++;
			i1 = i + 1;
		}
		else if ((counter % 2 != 0 || counter < 2) && (sentence[i] == ' ' || sentence[i] == '\0')) {
			i2 = i;
			for (int j = i1; j < i2; j++) {
				sentence[j] = '-';
			}
			counter++;
		}
	}
	for (int j = 0; j < strlen(sentence); j++) {
		if (sentence[j] != '-') {
			cout << sentence[j];
		}
	}
	//cout << sentence;
}
