#include <stdio.h>

int gcd(int a, int b) {
    while (b) {
        int temp = b;
        b = a % b;
        a = temp;
    }
    return a;
}

int max(int a, int b) {
    return a > b ? a : b;
}

int main() {
    int t;
    scanf("%d", &t);

    while (t--) {
        int n, a[200005];
        int last_pos[1001] = {0}; // 记录每个值的最大下标（1-based）

        scanf("%d", &n);
        for (int i = 1; i <= n; ++i) {
            scanf("%d", &a[i]);
            last_pos[a[i]] = i; // 更新该数出现的最大下标
        }

        int ans = -1;
        for (int i = 1; i <= 1000; ++i) {
            if (last_pos[i] == 0) continue; // i 没出现
            for (int j = 1; j <= 1000; ++j) {
                if (last_pos[j] == 0) continue; // j 没出现
                if (gcd(i, j) == 1) {
                    ans = max(ans, last_pos[i] + last_pos[j]);
                }
            }
        }

        printf("%d\n", ans);
    }

    return 0;
}
