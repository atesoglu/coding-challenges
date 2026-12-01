//
// Created by kadir on 01-07-2026.
//

#include <cmath>
#include <cstdio>
#include <vector>
#include <iostream>
#include <algorithm>
using namespace std;


int main() {
    int numberOfArrays, numberOfQuestions;
    cin >> numberOfArrays >> numberOfQuestions;

    vector<vector<int>> arrays(numberOfArrays);

    for (int n = 0; n < numberOfArrays; n++) {
        int arraySize;
        cin >> arraySize;
        arrays[n].resize(arraySize);

        for (int a = 0; a < arraySize; a++) {
            cin >> arrays[n][a];
        }
    }

    for (int q = 0; q < numberOfQuestions; q++) {
        int question, index;

        cin >> question >> index;

        cout << arrays[question][index] << endl;
    }

    return 0;
}
