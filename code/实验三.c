#include <stdio.h>
#define MAX 100

int n; // 顶点数
int A[MAX][MAX]; // 初始邻接矩阵
int result[MAX][MAX]; // 用于保存 A^m 结果
int temp[MAX][MAX]; // 中间乘法使用

// 矩阵乘法：C = A * B
void multiply(int A[MAX][MAX], int B[MAX][MAX], int C[MAX][MAX]) {
    int i, j, k;
    int t[MAX][MAX] = {0}; // 存储中间结果，防止C被覆盖

    for(i = 0; i < n; i++)
        for(j = 0; j < n; j++) {
            t[i][j] = 0;
            for(k = 0; k < n; k++)
                t[i][j] += A[i][k] * B[k][j];
        }

    // 复制回C
    for(i = 0; i < n; i++)
        for(j = 0; j < n; j++)
            C[i][j] = t[i][j];
}

// 计算邻接矩阵的m次幂
void powerMatrix(int m) {
    int i, j;

    // 初始化result = A（m = 1 时）
    for(i = 0; i < n; i++)
        for(j = 0; j < n; j++)
            result[i][j] = A[i][j];

    for(int p = 1; p < m; p++) {
        multiply(result, A, result);
    }
}

int main() {
    int i, j, m;
    int isDirected;

    printf("请输入图的顶点数 n：");
    scanf("%d", &n);

    printf("图是有向图请输入1，无向图请输入0：");
    scanf("%d", &isDirected);

    printf("请输入邻接矩阵（%d x %d）：\n", n, n);
    for(i = 0; i < n; i++)
        for(j = 0; j < n; j++)
            scanf("%d", &A[i][j]);

    // 如果是无向图，确保矩阵对称
    if(!isDirected) {
        for(i = 0; i < n; i++)
            for(j = 0; j < n; j++)
                if(i != j && A[i][j] != A[j][i])
                    A[j][i] = A[i][j];
    }

    printf("请输入路径长度 m：");
    scanf("%d", &m);

    powerMatrix(m);

    printf("\n长度为 %d 的路径数矩阵 A^%d ：\n", m, m);
    for(i = 0; i < n; i++) {
        for(j = 0; j < n; j++)
            printf("%5d ", result[i][j]);
        printf("\n");
    }

    return 0;
}
