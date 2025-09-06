#define _CRT_SECURE_NO_WARNINGS
#include <iostream>
#include <stdio.h>
using namespace std;
int main() {
    FILE* fileF1 = fopen("F1.txt", "w");
    if (fileF1 == nullptr) {
        cerr << "Unable to create F1.txt" << endl;
        return 1;
    }

    fprintf(fileF1, "This is the first line.\n");
    fprintf(fileF1, "Second line is here.\n");
    fprintf(fileF1, "Short line.\n");
    fprintf(fileF1, "The last line in F1.\n");

    fclose(fileF1);

    FILE* fileF2 = fopen("F2.txt", "w");
    if (fileF2 == nullptr) {
        cerr << "Unable to create F2.txt" << endl;
        return 1;
    }

    int maxCharacters;

    cout << "Enter the minimum number of characters: ";
    cin >> maxCharacters;

    fileF1 = fopen("F1.txt", "r");
    if (fileF1 == nullptr) {
        cerr << "Unable to open F1.txt" << endl;
        fclose(fileF2);
        return 1;
    }

    char line[256];

    while (fgets(line, sizeof(line), fileF1) != nullptr) {
        if (strlen(line) > maxCharacters) {
            fprintf(fileF2, "%s", line);
        }
    }

    fclose(fileF1);
    fclose(fileF2);

    cout << "Lines with more than " << maxCharacters << " characters have been copied from F1 to F2." << endl;

    return 0;
}
