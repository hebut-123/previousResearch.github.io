import numpy as np
import matplotlib.pyplot as plt
from mpl_toolkits.mplot3d import Axes3D
student_id = 2024001
I = [student_id - 15, student_id + 15]

# 第二题：三维图形
plt.figure(figsize=(10, 8))
ax = plt.axes(projection='3d')

t = np.linspace(I[0], I[1], 1000)
x = np.sin(t) - t * np.cos(t)
y = np.cos(t) - t * np.sin(t)
z = t

ax.plot(x, y, z, 'purple', linewidth=2)
ax.set_xlabel('X')
ax.set_ylabel('Y')
ax.set_zlabel('Z')
ax.set_zscale('log')  # z轴取对数分布
ax.set_title('三维螺旋线 (z轴对数分布)')
ax.grid(True)  # 三个轴都加网格线

plt.tight_layout()
plt.show()