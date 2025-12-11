#include <stdio.h>

#define MAX_N 100    // 最大物品数
#define MAX_W 1000   // 最大背包容量

int max(int a, int b) {
    return a > b ? a : b;
}

int main() {
    int n, C;              // n是物品数，C是背包容量
    int w[MAX_N], v[MAX_N]; // w为重量，v为价值
    int dp[MAX_W + 1] = {0}; // 一维动态规划数组（空间优化）

    // 输入物品数和背包容量
    printf("请输入物品数量和背包容量（用空格隔开）：");
    scanf("%d %d", &n, &C);

    // 输入每个物品的重量和价值
    printf("请输入每个物品的重量和价值：\n");
    for (int i = 0; i < n; i++) {
        scanf("%d %d", &w[i], &v[i]);
    }

    // 动态规划求解
    for (int i = 0; i < n; i++) {
        for (int j = C; j >= w[i]; j--) {
            dp[j] = max(dp[j], dp[j - w[i]] + v[i]);
        }
    }

    // 输出最大价值
    printf("最大可获得的价值是：%d\n", dp[C]);

    return 0;
}
