//6
#define _CRT_SECURE_NO_WARNINGS
#include <iostream>
#include <stdio.h>
using namespace std;

int main() {
	FILE *f1 = fopen("fA.txt", "r");
	if (f1 == nullptr) {
		cerr << "UNABLE TO OPEN FILE#1!!!" << endl;
		return 1;
	}

	double inputnum, closestnum, currentnum;	
	int  counter = 0;
	cout << "ENTER YOUR NUMBER: "; cin >> inputnum;

	while (fscanf(f1, "%lf", &currentnum) != EOF) {
		counter++;
		if (counter == 1 || abs(inputnum - currentnum) < abs(inputnum - closestnum)) {
			closestnum = currentnum;
		}
	}

	fclose(f1);
	cout << "THE CLOSEST NUMBER IN FILE IS " << closestnum;
	return 0;
}
