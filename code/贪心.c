#include <stdio.h>
#include <limits.h> 

#define MAX_VERTICES 10 // 最大顶点数

int graph[MAX_VERTICES][MAX_VERTICES];

void initialize_graph(int vertices) {
    for (int i = 0; i < vertices; i++) {
        for (int j = 0; j < vertices; j++) {
            if (i == j)
                graph[i][j] = 0; 
            else
                graph[i][j] = INT_MAX; // 初始化为最大值，表示没有直接边
        }
    }
}

void dijkstra(int vertices, int start) {
    int dist[MAX_VERTICES]; 
    int visited[MAX_VERTICES] = {0}; 

    for (int i = 0; i < vertices; i++) {
        dist[i] = graph[start][i] != INT_MAX ? graph[start][i] : INT_MAX;
    }

    dist[start] = 0;

    for (int i = 0; i < vertices - 1; i++) {
        int u = -1;
        // 找到当前未访问的节点中，距离起点最近的节点
        for (int j = 0; j < vertices; j++) {
            if (!visited[j] && (u == -1 || dist[j] < dist[u])) {
                u = j;
            }
        }

        // 标记该节点已访问
        visited[u] = 1;

        // 更新距离
        for (int v = 0; v < vertices; v++) {
            if (!visited[v] && graph[u][v] != INT_MAX && dist[u] != INT_MAX && 
                dist[u] + graph[u][v] < dist[v]) {
                dist[v] = dist[u] + graph[u][v];
            }
        }
    }

    printf("起点到各点的最短距离：\n");
    for (int i = 0; i < vertices; i++) {
        if (dist[i] == INT_MAX)
            printf("从 %d 到 %d 没有路径\n", start, i);
        else
            printf("从 %d 到 %d 的最短路径长度为 %d\n", start, i, dist[i]);
    }
}

int main() {
    int vertices = 5; 
    initialize_graph(vertices);

    graph[0][1] = 10;
    graph[0][2] = 5;
    graph[1][2] = 2;
    graph[2][1] = 3;
    graph[2][3] = 3;
    graph[3][4] = 2;
    graph[4][0] = 7;
    graph[4][3] = 9;

    int start_vertex = 0; 
    dijkstra(vertices, start_vertex);

    return 0;
}
