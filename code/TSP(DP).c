#include <stdio.h>
#include <limits.h>

#define MAX_N 16  // 最大城市数
#define INF INT_MAX

int dist[MAX_N][MAX_N];  // 城市之间的距离
int dp[1 << MAX_N][MAX_N];  // 动态规划表：dp[mask][i]表示访问了mask中的城市且最后一个城市是i的最短路径

// 递归初始化dp数组
void tsp(int n) {
    // 初始化dp数组
    for (int i = 0; i < (1 << n); i++) {
        for (int j = 0; j < n; j++) {
            dp[i][j] = INF;
        }
    }

    // 初始状态：从城市0开始
    dp[1][0] = 0;  // 只访问城市0时，路径长度为0

    // 遍历所有可能的访问状态
    for (int mask = 1; mask < (1 << n); mask++) {
        for (int last = 0; last < n; last++) {
            // 如果mask中的城市last没有访问过，跳过
            if ((mask & (1 << last)) == 0) continue;

            // 尝试从所有可能的上一个城市跳到last城市
            for (int prev = 0; prev < n; prev++) {
                if (prev == last || (mask & (1 << prev)) == 0) continue;
                dp[mask][last] = (dp[mask][last] < dp[mask ^ (1 << last)][prev] + dist[prev][last]) ?
                                  dp[mask][last] : dp[mask ^ (1 << last)][prev] + dist[prev][last];
            }
        }
    }
}

int main() {
    int n;
    printf("请输入城市数：");
    scanf("%d", &n);

    printf("请输入城市间的距离矩阵：\n");
    for (int i = 0; i < n; i++) {
        for (int j = 0; j < n; j++) {
            scanf("%d", &dist[i][j]);
        }
    }

    tsp(n);

    int result = INF;
    // 最后返回起点城市（假设起点城市为0）
    for (int i = 1; i < n; i++) {
        result = (result < dp[(1 << n) - 1][i] + dist[i][0]) ? 
        result : dp[(1 << n) - 1][i] + dist[i][0];
    }

    printf("最短路径长度为：%d\n", result);

    return 0;
}
