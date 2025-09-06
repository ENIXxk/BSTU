#define _CRT_SECURE_NO_WARNINGS
#include <iostream>
#include <stdio.h>
using namespace std;

int main() {
	FILE* f1 = fopen("F1.txt", "w");
	if (f1 == nullptr) {
		cerr << "UNABLE TO OPEN FILE#1!!!" << endl;
		return 1;
	}
	fprintf(f1, "1HELLO WORLD!!!\n");
	fprintf(f1, "2HELLO WORLD!!!\n");
	fprintf(f1, "3HELLO WORLD!!!\n");
	fprintf(f1, "4HELLO WORLD!!!\n");
	fprintf(f1, "5HELLO WORLD!!!\n");
	fprintf(f1, "6HELLO WORLD!!!\n");
	fclose(f1);
	char lines[100];
	int counter = 0;
	FILE* f1_1 = fopen("F1.txt", "r");
	FILE* f2 = fopen("F2.txt", "w");
	while (fgets(lines, sizeof(lines), f1) != nullptr) {
		counter++;
		if (counter % 2 == 0) {
			fprintf(f2, lines);
		}
	}
	fclose(f1_1);
	fclose(f2);
	cout << "LINES WITH EVEN NUMBERS ARE WRITTEN TO FILE#2!!!";
	return 0;
}