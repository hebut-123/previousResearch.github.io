#include <stdio.h>
#include <limits.h>

#define N 5  // 假设有5个城市

// 城市之间的距离矩阵
int dist[N][N] = {
    {0, 10, 15, 20, 25},
    {10, 0, 35, 25, 30},
    {15, 35, 0, 30, 5},
    {20, 25, 30, 0, 15},
    {25, 30, 5, 15, 0}
};

// 存储最短路径长度
int minPathLength = INT_MAX;

// 当前路径的长度
int currentPathLength = 0;

// 当前路径的城市访问情况
int visited[N] = {0};

// 回溯法求解TSP
void backtrack(int currentCity, int count) {
    // 如果所有城市都已访问
    if (count == N) {
        // 返回起始城市
        currentPathLength += dist[currentCity][0];
        // 更新最短路径
        if (currentPathLength < minPathLength) {
            minPathLength = currentPathLength;
        }
        // 回溯
        currentPathLength -= dist[currentCity][0];
        return;
    }

    // 遍历所有城市
    for (int nextCity = 0; nextCity < N; nextCity++) {
        // 如果城市没有被访问过
        if (!visited[nextCity]) {
            // 选择该城市
            visited[nextCity] = 1;
            currentPathLength += dist[currentCity][nextCity];

            // 如果当前路径长度小于已找到的最短路径，则继续搜索
            if (currentPathLength < minPathLength) {
                backtrack(nextCity, count + 1);
            }
            // 回溯，撤销选择
            visited[nextCity] = 0;
            currentPathLength -= dist[currentCity][nextCity];

        }
    }
}

int main() {
    // 初始化
    visited[0] = 1;  // 假设从第一个城市出发
    backtrack(0, 1);  // 从城市0开始，已经访问了1个城市

    // 输出最短路径
    printf("最短路径长度：%d\n", minPathLength);
    return 0;
}
