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

    fprintf(fileF1, "Line ending with a\n");
    fprintf(fileF1, "Not ending with 'a'\n");
    fprintf(fileF1, "Another line without 'a'\n");
    fprintf(fileF1, "Ending with a\n");
    fprintf(fileF1, "This line does not end with 'a'\n");
    fprintf(fileF1, "Ending with a as well\n");

    fclose(fileF1);

    FILE* fileF2 = fopen("F2.txt", "w");
    if (fileF2 == nullptr) {
        cerr << "Unable to create F2.txt" << endl;
        fclose(fileF1);
        return 1;
    }

    fileF1 = fopen("F1.txt", "r");
    if (fileF1 == nullptr) {
        cerr << "Unable to open F1.txt" << endl;
        fclose(fileF2);
        return 1;
    }

    char line[256];

    while (fgets(line, sizeof(line), fileF1) != nullptr) {
        int length = strlen(line);
        if (length > 0 && line[length - 2] == 'a') {
            fprintf(fileF2, "%s", line);
        }
    }

    fclose(fileF1);
    fclose(fileF2);

    cout << "ALL DONE!!!" << endl;
    cout << "In fileB lines ending with 'a' from fileA." << endl;

    return 0;
}
