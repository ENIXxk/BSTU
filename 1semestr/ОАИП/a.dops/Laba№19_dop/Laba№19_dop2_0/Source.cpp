//9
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

    FILE* fileB = fopen("fileB.txt", "w");
    if (fileB == nullptr) {
        cerr << "Unable to create fileB.txt" << endl;
        fclose(fileA);
        return 1;
    }

    int number;
    int uniqueNumbers[100];

    while (fscanf(fileA, "%d", &number) != EOF) {
        bool isDuplicate = false;
        for (int i = 0; i < 1000; ++i) {
            if (uniqueNumbers[i] == number) {
                isDuplicate = true;
                break;
            }
            else if (uniqueNumbers[i] == 0) {
                uniqueNumbers[i] = number;
                break;
            }
        }

        if (!isDuplicate) {
            fprintf(fileB, "%d ", number);
        }
    }

    fclose(fileA);
    fclose(fileB);

    cout << "fileB have unique numbers from fileA!!!" << endl;

    return 0;
}

