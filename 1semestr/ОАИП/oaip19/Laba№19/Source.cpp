#define _CRT_SECURE_NO_WARNINGS
#include <iostream>
#include <stdio.h>
using namespace std;
int main() {
    FILE* fileA = fopen("fileA.txt", "r");
    if (fileA == nullptr) {
        cerr << "Unable to open fileA.txt" << endl;
        return 1;
    }

    int numberCount[100] = {0};
    bool already_in_fileB[100] = { false };

    int number;
    while (fscanf(fileA, "%d", &number) != EOF) {
        numberCount[number]++;
    }

    fclose(fileA);

    FILE* fileB = fopen("fileB.txt", "w");
    if (fileB == nullptr) {
        cerr << "Unable to create fileB.txt" << endl;
        return 1;
    }

    fileA = fopen("fileA.txt", "r");

    while (fscanf(fileA, "%d", &number) != EOF) {
        if (numberCount[number] > 2 && !already_in_fileB[number]) {
            fprintf(fileB, "%d ", number);
            already_in_fileB[number] = true;
        }
    }

    fclose(fileA);
    fclose(fileB);

    cout << "FileB has been created with numbers that appear more than two times." << endl;

    return 0;
}
