//11
#define _CRT_SECURE_NO_WARNINGS
#include <iostream>
#include <cstdio>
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

    int currentNumber;
    int uniqueNumbers[100];
    bool hasDuplicates[100] = {false};

    fileA = fopen("fileA.txt", "r");
    if (fileA == nullptr) {
        cerr << "Unable to open fileA.txt" << endl;
        fclose(fileB);
        return 1;
    }

    while (fscanf(fileA, "%d", &currentNumber) != EOF) {
        bool isDuplicate = false;
        for (int i = 0; i < 1000; i++) {
            if (uniqueNumbers[i] == currentNumber) {
                isDuplicate = true;
                hasDuplicates[i] = true;
                break;
            }
            else if (uniqueNumbers[i] == 0) {
                uniqueNumbers[i] = currentNumber;
                break;
            }
        }
    }
    fclose(fileA);



    while (fscanf(fileA, "%ls", &currentNumber) != EOF) {
        bool isDuplicate = false;
        for (int i = 0; i < 100; i++) {
            if (uniqueNumbers[i] == currentNumber && hasDuplicates[i]) {
                isDuplicate = true;
                break;
            }
        }

        if (isDuplicate) {
            fprintf(fileB, "%d ", currentNumber);
        }
    }

    fclose(fileA);
    fclose(fileB);

    cout << "there is no dublicates from fileA in fileB!!!" << endl;

    return 0;
}

