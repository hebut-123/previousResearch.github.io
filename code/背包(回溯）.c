#include <stdio.h>

#define MAX_ITEMS 100

// 物品的价值和重量
int values[MAX_ITEMS];
int weights[MAX_ITEMS];
int n; // 物品数量
int W; // 背包的容量

// 记录当前最优解的最大价值
int max_value = 0;

// 回溯法求解0-1背包问题
void knapsack(int i, int current_weight, int current_value) {
    // 如果已经检查完所有物品，更新最优解
    if (i == n) {
        if (current_value > max_value) {
            max_value = current_value;
        }
        return;
    }

    // 选择不放第i个物品
    knapsack(i + 1, current_weight, current_value);

    // 如果放第i个物品不超重，则选择放第i个物品
    if (current_weight + weights[i] <= W) {
        knapsack(i + 1, current_weight + weights[i], current_value + values[i]);
    }
}

int main() {
    printf("请输入物品数量：");
    scanf("%d", &n);

    printf("请输入背包容量：");
    scanf("%d", &W);

    printf("请输入每个物品的重量和价值：\n");
    for (int i = 0; i < n; i++) {
        printf("物品%d的重量:", i + 1);
        scanf("%d", &weights[i]);
        printf("物品%d的价值:", i + 1);
        scanf("%d", &values[i]);
    }

    // 从第0个物品开始递归
    knapsack(0, 0, 0);

    printf("最大价值：%d\n", max_value);

    return 0;
}
