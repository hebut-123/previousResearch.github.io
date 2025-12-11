import numpy as np
from scipy import linalg

print("=" * 50)
print("问题1：矩阵分解")
print("=" * 50)

# 假设学号后两位为12
student_id_last_two = 12
np.random.seed(42)  # 设置随机种子以便结果可重现

# 生成10×15的高斯矩阵
A = np.random.normal(loc=student_id_last_two, scale=1, size=(10, 15))
print(f"生成的矩阵 A (10×15), 均值={student_id_last_two}, 方差=1:")
print(f"A的形状: {A.shape}")
print(f"A的实际均值: {np.mean(A):.4f}")
print(f"A的实际方差: {np.var(A):.4f}")
print("\n矩阵A的前5行前5列:")
print(A[:5, :5])

# LU分解 (对前10×10子矩阵进行，因为LU需要方阵)
A_square = A[:10, :10]  # 取前10×10子矩阵
P, L, U = linalg.lu(A_square)
print("\n" + "-" * 30)
print("LU分解结果:")
print(f"置换矩阵 P (10×10) 的前5行前5列:")
print(P[:5, :5])
print(f"\n下三角矩阵 L (10×10) 的前5行前5列:")
print(L[:5, :5])
print(f"\n上三角矩阵 U (10×10) 的前5行前5列:")
print(U[:5, :5])

# 验证LU分解
print(f"\nLU分解验证: ||PA - LU|| = {np.linalg.norm(P @ A_square - L @ U):.6e}")

# QR分解
Q, R = np.linalg.qr(A)
print("\n" + "-" * 30)
print("QR分解结果:")
print(f"正交矩阵 Q (10×10) 的前5行前5列:")
print(Q[:5, :5])
print(f"\n上三角矩阵 R (10×15) 的前5行前5列:")
print(R[:5, :5])

# 验证QR分解
print(f"\nQR分解验证: ||A - QR|| = {np.linalg.norm(A - Q @ R):.6e}")
print(f"Q的正交性验证: ||Q^TQ - I|| = {np.linalg.norm(Q.T @ Q - np.eye(10)):.6e}")

# 奇异值分解
U_svd, S, Vt = np.linalg.svd(A)
print("\n" + "-" * 30)
print("奇异值分解结果:")
print(f"左奇异向量 U (10×10) 的前5行前5列:")
print(U_svd[:5, :5])
print(f"\n奇异值 S (长度10):")
print(S)
print(f"\n右奇异向量 V转置 (15×15) 的前5行前5列:")
print(Vt[:5, :5])

# 验证SVD分解
Sigma = np.zeros((10, 15))
for i in range(len(S)):
    Sigma[i, i] = S[i]
print(f"\nSVD分解验证: ||A - UΣVᵀ|| = {np.linalg.norm(A - U_svd @ Sigma @ Vt):.6e}")