#define _CRT_SECURE_NO_WARNINGS
#include <iostream>
#include <stdio.h>
using namespace std;
int main() {
	FILE* f1 = fopen("F1.txt", "w");
	if (f1 == nullptr) {
		cerr << "Unable to open file#1" << endl;
		return 1;
	}
	fprintf(f1, "HELLO WORLD!!!\n");
	fprintf(f1, "SOME TEXT...\n");
	fprintf(f1, "123 RIGHT ANSWER!!!\n");
	fprintf(f1, "I LOVE C++!!!\n");
	fprintf(f1, "6996 LINE STARTS WITH A DIGIT...\n");
	fclose(f1);
	FILE* f1_1 = fopen("F1.txt", "r");
	FILE* f2 = fopen("F2.txt", "w");
	if (f2 == nullptr || f1_1 == nullptr) {
		cout << "UNABLE TO OPEN FILES FOR READING/WRITING!!!";
		return 2;
	}
	char lines[256];
	while (fgets(lines, sizeof(lines), f1_1) != nullptr) {
		if (isdigit(lines[0])) {
			fprintf(f2, "%s", lines);
		}
	}
	fclose(f1_1);
	fclose(f2);
	cout << "ALL DONE!!!";
	return 0;
} 