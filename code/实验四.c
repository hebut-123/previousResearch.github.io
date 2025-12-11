#include <stdio.h>
#include <stdlib.h>

#define MAX 100
#define INF 999999

typedef struct {
    int u, v, weight;
} Edge;

int parent[MAX];
int n; // 顶点个数

int find(int x) {
    if (parent[x] != x)
        parent[x] = find(parent[x]);
    return parent[x];
}

void unionSet(int x, int y) {
    int root1 = find(x);
    int root2 = find(y);
    if (root1 != root2)
        parent[root2] = root1;
}

int compare(const void *a, const void *b) {
    return ((Edge *)a)->weight - ((Edge *)b)->weight;
}

int main() {
    int adj[MAX][MAX];
    Edge edges[MAX * MAX];
    int edgeCount = 0, mstWeight = 0;

    printf("请输入图的顶点数：");
    scanf("%d", &n);

    printf("请输入邻接矩阵（若无边则输入0）：\n");
    for (int i = 0; i < n; i++)
        for (int j = 0; j < n; j++) {
            scanf("%d", &adj[i][j]);
            if (i < j && adj[i][j] != 0) {  
                edges[edgeCount].u = i;
                edges[edgeCount].v = j;
                edges[edgeCount].weight = adj[i][j];
                edgeCount++;
            }
        }

    for (int i = 0; i < n; i++)
        parent[i] = i;

    qsort(edges, edgeCount, sizeof(Edge), compare);

    printf("\n最小生成树的边如下：\n");
    int count = 0;
    for (int i = 0; i < edgeCount && count < n - 1; i++) {
        int u = edges[i].u;
        int v = edges[i].v;

        if (find(u) != find(v)) {
            printf("边 (%d, %d), 权重: %d\n", u, v, edges[i].weight);
            mstWeight += edges[i].weight;
            unionSet(u, v);
            count++;
        }
    }

    printf("最小生成树的总权重为：%d\n", mstWeight);

    return 0;
}
