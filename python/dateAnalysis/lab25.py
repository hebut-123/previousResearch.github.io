import numpy as np
import matplotlib.pyplot as plt

t = np.linspace(232049, 232079, 200)

x = np.sin(t) - t * np.cos(t)
y = np.cos(t) - t * np.sin(t)

plt.figure()
plt.step(x, y, where='mid')
plt.xlabel("x")
plt.ylabel("y")
plt.title("Step Plot")
plt.show()
