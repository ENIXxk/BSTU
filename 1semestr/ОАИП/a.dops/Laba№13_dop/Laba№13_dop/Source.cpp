#include <iostream>
#include <stdio.h>
#include <windows.h>
#include <string.h>
using namespace std;
void task2() {
	char sentence[99];
	char wordlist[10][99];
	int wordStart = 0;
	int wordCount = 0;
	puts("Введите предложение: ");
	gets_s(sentence);
	sentence[strlen(sentence)] = ' ';
	for (int i = 0; i < strlen(sentence); i++) {
		if (sentence[i] == ' ') {
			int wordLength = i - wordStart;
			strncpy_s(wordlist[wordCount], &sentence[wordStart], wordLength);
			wordStart = i + 1;
			wordCount++;
		}
	}
	for (int i = 0; i < wordCount; i++) {
		bool flag = false;
		for (int j = 0; j < i; j++) {
			if (strcmp(wordlist[i], wordlist[j]) == 0) {
				flag = true;
				break;
			}
		}
		if (!flag) {
			cout <<  wordlist[i] << ' ';
		}
	}
	cout << endl;
}

//-----------------------------------------------------------------------------------------

void task3() {//4 DOP
	char A[] = "HOW DO YOU DO";
	int word = 0, letter = 0;
	char A1[25];
	for (int i = 0, letterNum = 0; i < strlen(A); i += letter + 1, letter = 0) {
		for (int j = i; ; j++) {
			letter++;
			if (A[j + 1] == ' ' || A[j + 1] == '\0') {
				word++;
				break;
			}
		}
		if (word % 2 == 1)
			continue;
		else
			for (int j = i + letter - 1; j >= i; j--, letterNum++) {
				A1[letterNum] = A[j];
				if (letter - 1 == letterNum)
					A1[++letterNum] = ' ';
			}
		if (word == 4) {
			A1[letterNum] = '\0';
		}
	}
	cout << A1;

}

//----------------------------------------------------------------------------------

void main() {
	SetConsoleCP(1251);
	SetConsoleOutputCP(1251);
	char sentence[99], ending[3];
	int flag = 0;
	puts("Введите предожение: ");
	gets_s(sentence);
	sentence[strlen(sentence)] = ' ';
	puts("Введите окончание(2 символа): ");
	gets_s(ending);
	for (int i = 0; i < strlen(sentence); i++) {
		if (sentence[i] == ' ') {
			if (sentence[i - 2] == ending[0] && sentence[i - 1] == ending[1]) {
				for (int j = flag; j < i; j++) {
					cout << sentence[j];
				}
				cout << " ";
			}
			flag = i + 1;
		}

	}
	cout << endl << "--------------------------------------------------------------" << endl;
	task3();
	cout << endl << "--------------------------------------------------------------" << endl;
	task2();
}
