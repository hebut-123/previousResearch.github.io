#include <stdio.h>
#include <string.h>

// 定义逻辑运算
int and_operation(int P, int Q) {
    return P && Q;
}

int or_operation(int P, int Q) {
    return P || Q;
}

int implies_operation(int P, int Q) {
    return !P || Q;
}

int iff_operation(int P, int Q) {
    return P != Q;
}

int not_operation(int P) {
    return !P;
}

// 计算公式的真值
int evaluate_formula(const char* formula, int P, int Q) {
    // 通过公式判断P和Q的关系
    if (strcmp(formula, "P∧Q") == 0) {
        return and_operation(P, Q);
    } else if (strcmp(formula, "P∨Q") == 0) {
        return or_operation(P, Q);
    } else if (strcmp(formula, "P→Q") == 0) {
        return implies_operation(P, Q);
    } else if (strcmp(formula, "P?Q") == 0) {
        return iff_operation(P, Q);
    } else if (strcmp(formula, "?P") == 0) {
        return not_operation(P);
    } else if (strcmp(formula, "?Q") == 0) {
        return not_operation(Q);
    }
    return -1;  // 返回一个无效值，表示公式无法识别
}

// 输出命题P和Q的合取式、析取式、条件式、双条件式的真值
void print_basic_truth_table(int P, int Q) {
    printf("命题P和Q的真值为：P=%d, Q=%d\n", P, Q);
    printf("P∧Q = %d\n", and_operation(P, Q));
    printf("P∨Q = %d\n", or_operation(P, Q));
    printf("P→Q = %d\n", implies_operation(P, Q));
    printf("P?Q = %d\n", iff_operation(P, Q));
}

// 输出真值表
void print_truth_table(const char* formula) {
    int P, Q;
    printf("P\tQ\t%s\n", formula);
    
    // 遍历所有可能的P和Q组合
    for (P = 0; P <= 1; P++) {
        for (Q = 0; Q <= 1; Q++) {
            printf("%d\t%d\t%d\n", P, Q, evaluate_formula(formula, P, Q));
        }
    }
}

int main() {
    int P, Q;
    char formula[100];

    // 输入P和Q的真值
    printf("请输入命题P和Q的真值（0或1）：\n");
    printf("P的真值：");
    scanf("%d", &P);
    printf("Q的真值：");
    scanf("%d", &Q);

    // 输出P和Q的合取式、析取式、条件式、双条件式的真值
    print_basic_truth_table(P, Q);

    // 输入命题公式
    printf("\n请输入命题公式（如P∧Q, P∨Q, P→Q, P?Q, ?P, ?Q等）：\n");
    scanf("%s", formula);

    // 输出该公式的真值表
    print_truth_table(formula);

    return 0;
}
