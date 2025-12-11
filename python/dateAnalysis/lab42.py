import numpy as np
import matplotlib.pyplot as plt
from sklearn.datasets import load_wine
from sklearn.decomposition import PCA
from sklearn.preprocessing import StandardScaler
import pandas as pd
# 防止中文乱码
plt.rcParams['font.sans-serif'] = ['SimHei']  # 中文字体
plt.rcParams['axes.unicode_minus'] = False    # 负号正常显示
print("=== 第2题：Wine数据集的PCA降维分析 ===\n")

def pca_wine_analysis():
    # 加载wine数据集
    wine = load_wine()
    X = wine.data  # 13个属性
    y = wine.target  # 类别标签
    feature_names = wine.feature_names
    
    print("数据集信息:")
    print(f"样本数量: {X.shape[0]}")
    print(f"特征维度: {X.shape[1]}")
    print(f"特征名称: {feature_names}")
    print(f"类别分布: {np.bincount(y)}")
    print(f"类别名称: {wine.target_names}")
    
    # 数据标准化
    print("\n正在进行数据标准化...")
    scaler = StandardScaler()
    X_scaled = scaler.fit_transform(X)
    
    # PCA分析
    print("进行PCA分析...")
    pca = PCA()
    X_pca = pca.fit_transform(X_scaled)
    
    # 计算累计贡献率
    cumulative_variance = np.cumsum(pca.explained_variance_ratio_)
    
    print("\n各主成分的贡献率:")
    for i, (var, cum_var) in enumerate(zip(pca.explained_variance_ratio_, cumulative_variance)):
        print(f"PC{i+1}: {var:.4f} ({cum_var:.4f})")
    
    # 找到累计贡献率大于90%的成分数量
    n_components = np.argmax(cumulative_variance >= 0.9) + 1
    print(f"\n累计贡献率大于90%需要的主成分数量: {n_components}")
    
    # 使用选定的主成分重新进行PCA
    pca_selected = PCA(n_components=n_components)
    X_new = pca_selected.fit_transform(X_scaled)
    
    print(f"降维后的数据形状: {X_new.shape}")
    print(f"保留的信息量: {np.sum(pca_selected.explained_variance_ratio_):.4f}")
    
    # 创建降维后的DataFrame
    new_columns = [f'PC{i+1}' for i in range(n_components)]
    df_new = pd.DataFrame(X_new, columns=new_columns)
    df_new['Class'] = y
    
    print("\n降维后的数据前5行:")
    print(df_new.head())
    
    # 可视化结果
    plt.figure(figsize=(15, 10))
    
    # 1. 贡献率图
    plt.subplot(2, 2, 1)
    plt.bar(range(1, len(pca.explained_variance_ratio_) + 1), 
            pca.explained_variance_ratio_, alpha=0.6, color='skyblue', label='单个贡献率')
    plt.plot(range(1, len(cumulative_variance) + 1), cumulative_variance, 
             'ro-', linewidth=2, markersize=6, label='累计贡献率')
    plt.axhline(y=0.9, color='r', linestyle='--', alpha=0.7, label='90%阈值')
    plt.xlabel('主成分')
    plt.ylabel('贡献率')
    plt.title('主成分分析 - 贡献率')
    plt.legend()
    plt.grid(True, alpha=0.3)
    
    # 2. 降维后的数据散点图（前两个主成分）
    plt.subplot(2, 2, 2)
    scatter = plt.scatter(X_pca[:, 0], X_pca[:, 1], c=y, cmap='viridis', alpha=0.7)
    plt.xlabel(f'PC1 ({pca.explained_variance_ratio_[0]:.2%})')
    plt.ylabel(f'PC2 ({pca.explained_variance_ratio_[1]:.2%})')
    plt.title('PCA降维结果 - 前两个主成分')
    plt.colorbar(scatter)
    plt.grid(True, alpha=0.3)
    
    # 3. 特征在主成分中的权重（前两个主成分）
    plt.subplot(2, 2, 3)
    feature_importance = np.abs(pca.components_[:2, :])
    im = plt.imshow(feature_importance, cmap='YlOrRd', aspect='auto')
    plt.xticks(range(len(feature_names)), feature_names, rotation=45, ha='right')
    plt.yticks([0, 1], ['PC1', 'PC2'])
    plt.title('特征在主成分中的权重')
    plt.colorbar(im)
    
    # 4. 3D散点图（前三个主成分）
    ax = plt.subplot(2, 2, 4, projection='3d')
    scatter_3d = ax.scatter(X_pca[:, 0], X_pca[:, 1], X_pca[:, 2], c=y, cmap='viridis', alpha=0.7)
    ax.set_xlabel(f'PC1 ({pca.explained_variance_ratio_[0]:.2%})')
    ax.set_ylabel(f'PC2 ({pca.explained_variance_ratio_[1]:.2%})')
    ax.set_zlabel(f'PC3 ({pca.explained_variance_ratio_[2]:.2%})')
    ax.set_title('PCA降维结果 - 前三个主成分')
    
    plt.tight_layout()
    plt.show()
    
    # 显示特征权重分析
    print("\n特征权重分析（前两个主成分）:")
    for i, feature in enumerate(feature_names):
        print(f"{feature:20} PC1权重: {pca.components_[0, i]:.4f}  PC2权重: {pca.components_[1, i]:.4f}")
    
    return X_new, pca_selected

# 执行第2题
if __name__ == "__main__":
    X_new, pca_model = pca_wine_analysis()
    print(f"\n第2题完成！成功将13维数据降维到{X_new.shape[1]}维，保留信息量: {np.sum(pca_model.explained_variance_ratio_):.4f}")